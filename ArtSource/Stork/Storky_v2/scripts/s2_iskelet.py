# Storky v2 · Aşama 2: iskelet, IK kontrolleri, ağırlıkların bağlanması.
import bpy, math, sys
from mathutils import Vector as V, Matrix
sys.path.insert(0, r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\ArtSource\Stork\Storky_v2\scripts")
from storky_ortak import *

bpy.ops.wm.open_mainfile(filepath=BLEND)
sc = bpy.context.scene
mesh = bpy.data.objects["Storky_v2_Mesh"]

# ---------------------------------------------------------------- Armatür nesnesi
ad = bpy.data.armatures.new("Storky_Rig")
rig = bpy.data.objects.new("Storky_Rig", ad)
sc.collection.objects.link(rig)
bpy.context.view_layer.objects.active = rig
rig.select_set(True)
ad.display_type = 'STICK'
rig.show_in_front = True

def eksen_matrisi(bas, kuyruk, tur):
    Y = (kuyruk - bas).normalized()
    if tur == "x":
        X = V((1, 0, 0)) - Y * Y.x
        X.normalize(); Z = X.cross(Y)
    else:  # kanat: yerel Z yukarı
        Z = V((0, 0, 1)) - Y * Y.z
        Z.normalize(); X = Y.cross(Z)
    m = Matrix((X, Y, Z)).transposed().to_4x4()
    m.translation = bas
    return m

bpy.ops.object.mode_set(mode='EDIT')
tanim = kemik_tanimlari()
for adi, (bas, kuyruk, ebeveyn, tur, deform) in tanim.items():
    eb = ad.edit_bones.new(adi)
    eb.head = bas; eb.tail = kuyruk
    eb.matrix = eksen_matrisi(bas, kuyruk, tur)
    eb.length = (kuyruk - bas).length
    eb.use_deform = deform
for adi, (bas, kuyruk, ebeveyn, tur, deform) in tanim.items():
    if ebeveyn:
        ad.edit_bones[adi].parent = ad.edit_bones[ebeveyn]

# Kontrol kemikleri: dünya eksenli, -Y'ye bakan (Rx 180) -> ayak parmağı kemiğiyle aynı duruş
for adi, konum in kontrol_tanimlari().items():
    eb = ad.edit_bones.new(adi)
    eb.head = konum; eb.tail = konum + V((0, -0.06, 0))
    m = Matrix(((1, 0, 0), (0, -1, 0), (0, 0, -1))).transposed().to_4x4()
    m.translation = konum
    eb.matrix = m
    eb.length = 0.06
    eb.use_deform = False
    eb.parent = ad.edit_bones["Root"]
bpy.ops.object.mode_set(mode='OBJECT')

# ---------------------------------------------------------------- Toe duruşu: kontrolle aynı eksen olsun (düz taban)
bpy.ops.object.mode_set(mode='EDIT')
for sfx in (".L", ".R"):
    toe = ad.edit_bones["Toe" + sfx]
    bas = toe.head.copy()
    toe.tail = V((bas.x, bas.y - 0.14, bas.z))
    m = Matrix(((1, 0, 0), (0, -1, 0), (0, 0, -1))).transposed().to_4x4()
    m.translation = bas
    toe.matrix = m
    toe.length = 0.14
bpy.ops.object.mode_set(mode='OBJECT')

# ---------------------------------------------------------------- Kısıtlar: IK (Shin+Tarsus), toe düz taban
bpy.ops.object.mode_set(mode='POSE')
for pb in rig.pose.bones:
    pb.rotation_mode = 'XYZ'
for sfx in (".L", ".R"):
    t = rig.pose.bones["Tarsus" + sfx]
    ik = t.constraints.new('IK')
    ik.target = rig; ik.subtarget = "Foot_IK" + sfx
    ik.pole_target = rig; ik.pole_subtarget = "Leg_Pole" + sfx
    ik.chain_count = 2
    ik.use_stretch = False
    toe = rig.pose.bones["Toe" + sfx]
    cr = toe.constraints.new('COPY_ROTATION')
    cr.target = rig; cr.subtarget = "Foot_IK" + sfx
    cr.target_space = 'WORLD'; cr.owner_space = 'WORLD'
    cr.mix_mode = 'REPLACE'
bpy.ops.object.mode_set(mode='OBJECT')

# ---------------------------------------------------------------- Pole açısı: dinlenme duruşunu koruyan değeri seç
bpy.context.view_layer.update()
rest_bilek = {sfx: KOKLER[1 if sfx == ".L" else -1]["an"].copy() for sfx in (".L", ".R")}
for sfx in (".L", ".R"):
    ik = rig.pose.bones["Tarsus" + sfx].constraints["IK"]
    en_iyi = None
    for derece in (0, 90, 180, -90):
        ik.pole_angle = math.radians(derece)
        bpy.context.view_layer.update()
        p = rig.matrix_world @ rig.pose.bones["Tarsus" + sfx].head
        h = (p - rest_bilek[sfx]).length
        print("pole", sfx, derece, "sapma", round(h, 4))
        if en_iyi is None or h < en_iyi[0]: en_iyi = (h, derece)
    ik.pole_angle = math.radians(en_iyi[1])
    print("pole secilen", sfx, en_iyi)

# ---------------------------------------------------------------- Mesh'i bağla
mesh.parent = rig
mod = mesh.modifiers.new("Armature", 'ARMATURE')
mod.object = rig
mod.use_vertex_groups = True

# ---------------------------------------------------------------- Doğrulama: vertex başına etki sayısı
m = mesh.data
maks = 0; bos = 0
for v in m.vertices:
    n = sum(1 for g in v.groups if g.weight > 0.0001)
    maks = max(maks, n)
    if n == 0: bos += 1
print("AGIRLIK maks etki", maks, "agirliksiz vertex", bos)
print("KEMIK sayisi", len(ad.bones), "deform", sum(1 for b in ad.bones if b.use_deform))
bpy.ops.wm.save_as_mainfile(filepath=BLEND)
