import bpy, sys
sys.path.insert(0, r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\ArtSource\Stork\Storky_v2\scripts")
from storky_ortak import *
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=UNITY_KLASOR + r"\Storky_v2.fbx", automatic_bone_orientation=False)
for o in bpy.data.objects:
    if o.type == 'MESH':
        tris = sum(len(p.vertices) - 2 for p in o.data.polygons)
        zs = [(o.matrix_world @ v.co).z for v in o.data.vertices]
        xs = [(o.matrix_world @ v.co).x for v in o.data.vertices]
        print("FBXMESH", o.name, "verts", len(o.data.vertices), "tris", tris, "mat", len(o.data.materials),
              "boy", round(max(zs) - min(zs), 3), "zmin", round(min(zs), 3), "aciklik", round(max(xs) - min(xs), 3), "scale", tuple(round(s, 3) for s in o.scale))
        print("FBXMESH uv", len(o.data.uv_layers), "groups", len(o.vertex_groups))
    if o.type == 'ARMATURE':
        print("FBXRIG", o.name, "bones", len(o.data.bones), "scale", tuple(round(s, 3) for s in o.scale), "rot", tuple(round(s, 3) for s in o.rotation_euler))
        print("FBXBONES", [b.name for b in o.data.bones])
print("FBXACT", len(bpy.data.actions))
for a in sorted(bpy.data.actions, key=lambda a: a.name):
    print("FBXACT", a.name, tuple(round(x) for x in a.frame_range))
