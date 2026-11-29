# Teslim render'ları: otomatik kadraj, oyun kamerası (arkadan + hafif yukarıdan), ön, yan, uç pozlar.
import bpy, sys, math, mathutils
sys.path.insert(0, r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\ArtSource\Stork\Storky_v2\scripts")
from storky_ortak import *
import render_util as ru
import storky_anim as A

CIKTI = TESLIM + r"\render"
import os; os.makedirs(CIKTI, exist_ok=True)
rig = bpy.data.objects["Storky_Rig"]; mesh = bpy.data.objects["Storky_v2_Mesh"]
sc = bpy.context.scene
for pb in rig.pose.bones:
    for c in pb.constraints: c.mute = True
rig.animation_data_create()
sc_ = ru.kur_sahne(640, 640); cam = ru.kamera(sc_)

def sinirlar():
    dg = bpy.context.evaluated_depsgraph_get()
    ev = mesh.evaluated_get(dg)
    me = ev.to_mesh()
    pts = [mesh.matrix_world @ v.co for v in me.vertices]
    ev.to_mesh_clear()
    mn = mathutils.Vector((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts)))
    mx = mathutils.Vector((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts)))
    return mn, mx

def poz(aksiyon, kare):
    rig.animation_data.action = bpy.data.actions[aksiyon]
    sc.frame_set(kare)
    bpy.context.view_layer.update()

def carry_katmani():
    # Carry aksiyonundaki boyun/baş/gaga değerlerini mevcut pozun üstüne bindir
    degerler = {}
    rig.animation_data.action = bpy.data.actions["Carry"]
    sc.frame_set(0); bpy.context.view_layer.update()
    for pb in rig.pose.bones:
        if pb.name.startswith("Neck") or pb.name in ("Head", "Beak"):
            degerler[pb.name] = tuple(pb.rotation_euler)
    return degerler

def kadrajla(ad, yon, ortho=True, lens=35):
    mn, mx = sinirlar()
    ctr = (mn + mx) / 2
    ext = max(mx.x - mn.x, mx.y - mn.y, mx.z - mn.z)
    if ortho:
        ru.bak(sc_, cam, ctr, yon, 20, f"{CIKTI}\{ad}.png", ortho=ext * 1.25)
    else:
        cam.data.sensor_width = 36
        fov = 2 * math.atan(18 / lens)
        mesafe = (ext * 0.6) / math.tan(fov / 2) * 1.35
        ru.bak(sc_, cam, ctr, yon, mesafe, f"{CIKTI}\{ad}.png", lens=lens)

OYUN = (0, 1, 0.5)      # arkadan ve hafif yukarıdan
ON = (0, -1, 0.12); YAN = (-1, 0, 0.08); UCQ = (-0.9, -0.7, 0.35)

# Dinlenme (kanatlar açık) önden ve yandan
rig.animation_data.action = None
A.sifirla(rig); bpy.context.view_layer.update()
kadrajla("dinlenme_on", ON); kadrajla("dinlenme_yan", YAN); kadrajla("dinlenme_arka_ust", OYUN, False)

KARELER = [  # (ad, aksiyon, kare)
    ("Idle", "Idle", 0), ("Walk", "Walk", 4), ("Run", "Run", 3), ("Takeoff", "Takeoff", 6),
    ("Glide", "Glide", 0), ("Flap_0", "Flap", 0), ("Flap_10", "Flap", 10), ("Flap_15", "Flap", 15),
    ("Brake", "Brake", 0), ("Parachute", "Parachute", 0), ("Crash_8", "Crash", 8), ("Crash_12", "Crash", 12),
    ("Crash_20", "Crash", 20), ("Crash_30", "Crash", 30), ("Glide_PitchUp", "Glide_PitchUp", 0), ("Glide_PitchDown", "Glide_PitchDown", 0),
    ("Lean_Left", "Lean_Left", 0), ("Lean_Right", "Lean_Right", 0), ("WingOpen", "WingOpen", 5), ("Land", "Land", 4),
]
for ad, ak, f in KARELER:
    poz(ak, f)
    kadrajla(ad + "_oyun", OYUN, False)
    kadrajla(ad + "_3q", UCQ)
for ad in ("Idle", "Glide", "Flap_10", "Brake", "Parachute"):
    ak, f = [(a, k) for n, a, k in KARELER if n == ad][0]
    poz(ak, f)
    kadrajla(ad + "_yan", YAN)
    kadrajla(ad + "_on", ON)

# Carry: Idle üzerine katman + sembolik bohça (yalnızca render'da)
poz("Idle", 0)
d = carry_katmani()
poz("Idle", 0)
rig.animation_data.action = None
for k, v in d.items(): rig.pose.bones[k].rotation_euler = v
bpy.context.view_layer.update()
uc = rig.matrix_world @ rig.pose.bones["Beak"].tail
bpy.ops.mesh.primitive_ico_sphere_add(radius=0.07, location=(uc.x, uc.y, uc.z - 0.07), subdivisions=1)
bohca = bpy.context.active_object
m = bpy.data.materials.new("bohca"); m.diffuse_color = (0.95, 0.9, 0.78, 1)
bohca.data.materials.append(m)
kadrajla("Carry_3q", UCQ); kadrajla("Carry_yan", YAN); kadrajla("Carry_oyun", OYUN, False)
print("TESLIM render tamam")
