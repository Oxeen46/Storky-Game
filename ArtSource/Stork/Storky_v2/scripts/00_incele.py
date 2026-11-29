# Mevcut leylek ve Meshy adaylarını inceler (başsız Blender).
import bpy, sys
ROOT = r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game"

# Mevcut Hero Lite
bpy.ops.wm.open_mainfile(filepath=ROOT + r"\ArtSource\Stork\Stork_Hero_Lite.blend")
print("== HERO LITE ==")
for o in bpy.data.objects:
    extra = ""
    if o.type == 'MESH':
        extra = f"tris={sum(len(p.vertices)-2 for p in o.data.polygons)} dim={tuple(round(x,3) for x in o.dimensions)}"
    if o.type == 'ARMATURE':
        extra = f"bones={len(o.data.bones)}"
    print(o.name, o.type, tuple(round(x,3) for x in o.location), extra)
for o in bpy.data.objects:
    if o.type == 'ARMATURE':
        print([b.name for b in o.data.bones])
print("actions:", [a.name for a in bpy.data.actions])
print("materials:", [m.name for m in bpy.data.materials])

# Meshy adayları
for name in ("aday1_quad", "aday2_smart"):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=ROOT + rf"\ArtSource\Stork\Storky_v2\_ham\{name}.glb")
    print("==", name)
    for o in bpy.data.objects:
        if o.type == 'MESH':
            me = o.data
            tris = sum(len(p.vertices) - 2 for p in me.polygons)
            quads = sum(1 for p in me.polygons if len(p.vertices) == 4)
            print(o.name, "verts", len(me.vertices), "faces", len(me.polygons), "quads", quads, "tris", tris,
                  "dim", tuple(round(x, 3) for x in o.dimensions), "loc", tuple(round(x, 3) for x in o.location))
