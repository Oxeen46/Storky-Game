import bpy, sys
sys.path.insert(0, r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\ArtSource\Stork\Storky_v2\scripts")
from storky_ortak import *
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=UNITY_KLASOR + r"\Storky_v2.fbx", automatic_bone_orientation=False)
rig = [o for o in bpy.data.objects if o.type == 'ARMATURE'][0]
sc = bpy.context.scene
for ad, N, stance, sfx in (("Walk", 30, 15, ".L"), ("Run", 18, 7, ".L")):
    act = [a for a in bpy.data.actions if a.name.endswith("|" + ad)][0]
    rig.animation_data_create(); rig.animation_data.action = act
    ys = []; zs = []
    for f in range(0, N + 1):
        sc.frame_set(f + 1); bpy.context.view_layer.update()
        p = rig.matrix_world @ rig.pose.bones["Toe" + sfx].head
        ys.append(p.y); zs.append(p.z)
    hizlar = [ (ys[i+1]-ys[i]) * FPS for i in range(stance) ]
    print("KAYMA", ad, "stance yer hizi (m/s) min/max:", round(min(hizlar), 3), round(max(hizlar), 3),
          "| stance z sapmasi (m):", round(max(zs[:stance+1]) - min(zs[:stance+1]), 4),
          "| swing max yukseklik (m):", round(max(zs) - min(zs), 3))
