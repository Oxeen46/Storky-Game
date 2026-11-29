# .blend (kısıtlar sessiz) ile FBX'i aynı karelerde karşılaştırır.
import bpy, sys
sys.path.insert(0, r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\ArtSource\Stork\Storky_v2\scripts")
from storky_ortak import *
TEST = [("Walk", 8), ("Flap", 10), ("Run", 5), ("Crash", 20), ("Glide", 30), ("Land", 4)]
KEMIK = ["Spine_02", "Neck_04", "Head", "Beak", "WingFore.L", "WingHand.L", "WingTip.L", "WingTip.R", "Tail_L", "Tail_R", "Shin.L", "Tarsus.L", "Toe.L", "Tarsus.R", "Toe.R"]

def konumlar(rig, ad_eslestir):
    sc = bpy.context.scene
    out = {}
    for ad, f in TEST:
        act = [a for a in bpy.data.actions if a.name.endswith("|" + ad) or a.name == ad][0]
        rig.animation_data.action = act
        # FBX içe aktarımı kare 1'den başlar, .blend 0'dan
        sc.frame_set(f + ad_eslestir)
        bpy.context.view_layer.update()
        out[(ad, f)] = {k: tuple((rig.matrix_world @ rig.pose.bones[k].head)) for k in KEMIK}
    return out

bpy.ops.wm.open_mainfile(filepath=BLEND)
rig = bpy.data.objects["Storky_Rig"]
for pb in rig.pose.bones:
    for c in pb.constraints: c.mute = True
A = konumlar(rig, 0)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=UNITY_KLASOR + r"\Storky_v2.fbx", automatic_bone_orientation=False)
rig2 = [o for o in bpy.data.objects if o.type == 'ARMATURE'][0]
B = konumlar(rig2, 1)
maks = 0
for k in A:
    for kem in KEMIK:
        d = sum((a - b) ** 2 for a, b in zip(A[k][kem], B[k][kem])) ** 0.5
        maks = max(maks, d)
        if d > 0.01: print("FARK", k, kem, round(d, 4))
print("KARSILASTIR maks sapma (m):", round(maks, 5))
