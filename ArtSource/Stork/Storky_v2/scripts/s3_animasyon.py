# Storky v2 · Aşama 3: 24 animasyon + Carry. Kaynak aksiyonlar (Src_*) yazılır, sonra
# yalnızca deform kemiklere pişirilmiş (bake) nihai aksiyonlar üretilir (IK etkisi dahil).
import bpy, sys, math
from mathutils import Matrix, Euler
sys.path.insert(0, r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\ArtSource\Stork\Storky_v2\scripts")
from storky_ortak import *
import storky_anim as A
import storky_animlar as L

bpy.ops.wm.open_mainfile(filepath=BLEND)
sc = bpy.context.scene
sc.render.fps = FPS
rig = bpy.data.objects["Storky_Rig"]
bpy.context.view_layer.objects.active = rig
bpy.ops.object.mode_set(mode='POSE')
tercih = bpy.context.preferences.edit

# Eski aksiyonları temizle
rig.animation_data_create()
rig.animation_data.action = None
for a in list(bpy.data.actions):
    bpy.data.actions.remove(a)

tanimlar = L.animasyonlari_olustur()
BAKE_KEMIKLERI = ["Root"] + DEFORM_SIRASI
KONUM_KEMIKLERI = {"Root", "Spine_01"}
rapor = {}
uyarilar = []

def dogrusal_yap(act, onek="Foot_IK"):
    n = 0
    for kat in act.layers:
        for serit in kat.strips:
            for cb in serit.channelbags:
                for fc in cb.fcurves:
                    if onek in fc.data_path:
                        for kp in fc.keyframe_points:
                            kp.interpolation = "LINEAR"; n += 1
    return n

def kaynak_yaz(ad, tn):
    act = bpy.data.actions.new("Src_" + ad)
    rig.animation_data.action = act
    kareler = sorted(tn["anahtar"].keys())
    kullanilan = {}
    for f in kareler:
        for kemik, d in tn["anahtar"][f].items():
            u = kullanilan.setdefault(kemik, set())
            u.update(d.keys())
    for f in kareler:
        A.sifirla(rig)
        poz = tn["anahtar"][f]
        for kemik in kullanilan:
            pb = rig.pose.bones[kemik]
            d = poz.get(kemik, {})
            if "rot" in kullanilan[kemik]:
                pb.rotation_euler = tuple(math.radians(a) for a in d.get("rot", (0, 0, 0)))
            if "loc" in kullanilan[kemik]:
                pb.location = d.get("loc", (0, 0, 0))
        for kemik in kullanilan:
            pb = rig.pose.bones[kemik]
            dogrusal = kemik.startswith("Foot_IK")
            tercih.keyframe_new_interpolation_type = 'LINEAR' if dogrusal else 'BEZIER'
            if "rot" in kullanilan[kemik]:
                pb.keyframe_insert("rotation_euler", frame=f, group=kemik)
            if "loc" in kullanilan[kemik]:
                pb.keyframe_insert("location", frame=f, group=kemik)
    dogrusal_yap(act)
    return act

def pisir(ad, tn, katman):
    N = tn["kare"]
    # Faz 1: her karede deform kemiklerin yerel matrislerini oku (IK dahil)
    veri = {}
    src = bpy.data.actions["Src_" + ad]
    rig.animation_data.action = src
    on = {}
    for f in range(0, N + 1):
        sc.frame_set(f)
        bpy.context.view_layer.update()
        veri[f] = {}
        for kemik in BAKE_KEMIKLERI:
            pb = rig.pose.bones[kemik]
            if katman and not (kemik.startswith("Neck") or kemik in ("Head", "Beak")):
                continue
            m = rig.convert_space(pose_bone=pb, matrix=pb.matrix, from_space='POSE', to_space='LOCAL')
            e = m.to_euler('XYZ', on.get(kemik, Euler((0, 0, 0))))
            on[kemik] = e
            veri[f][kemik] = (tuple(e), tuple(m.to_translation()))
        # IK erişim kontrolü
        for sfx in (".L", ".R"):
            shin = rig.pose.bones["Shin" + sfx]
            hedef = rig.pose.bones["Foot_IK" + sfx]
            dist = ((rig.matrix_world @ shin.head) - (rig.matrix_world @ hedef.head)).length
            erisim = shin.bone.length + rig.pose.bones["Tarsus" + sfx].bone.length
            if dist > erisim - 0.002:
                uyarilar.append(f"{ad} kare {f} {sfx}: IK hedefi erişim sınırında ({dist:.3f} >= {erisim:.3f})")
    # Faz 2: yeni aksiyona yaz
    act = bpy.data.actions.new(ad)
    rig.animation_data.action = act
    A.sifirla(rig)
    tercih.keyframe_new_interpolation_type = 'BEZIER'
    for f in range(0, N + 1):
        for kemik, (e, t) in veri[f].items():
            pb = rig.pose.bones[kemik]
            pb.rotation_euler = e
            pb.keyframe_insert("rotation_euler", frame=f, group=kemik)
            if kemik in KONUM_KEMIKLERI:
                pb.location = t
                pb.keyframe_insert("location", frame=f, group=kemik)
    act.use_frame_range = True
    act.frame_start = 0; act.frame_end = max(1, N)
    act.use_cyclic = bool(tn["dongu"])
    return act

for ad in L.ANIMASYON_SIRASI + ["Carry"]:
    tn = tanimlar[ad]
    kaynak_yaz(ad, tn)
    pisir(ad, tn, tn.get("katman", False))
    rapor[ad] = (tn["kare"], tn["dongu"])
    print("ANIM", ad, "kare", tn["kare"], "sure", round(tn["kare"] / FPS, 3), "dongu", tn["dongu"])

# Fake user: dosyada kalsınlar
for a in bpy.data.actions:
    a.use_fake_user = True
rig.animation_data.action = bpy.data.actions["Idle"]
sc.frame_set(0)
A.sifirla(rig)
for u in uyarilar[:25]:
    print("UYARI", u)
print("UYARI toplam", len(uyarilar))
bpy.ops.object.mode_set(mode='OBJECT')
bpy.ops.wm.save_as_mainfile(filepath=BLEND)
