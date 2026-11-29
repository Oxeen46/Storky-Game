import bpy, mathutils
bpy.ops.wm.open_mainfile(filepath=r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\ArtSource\Stork\Stork_Hero_Lite.blend")
rig = bpy.data.objects["Stork_Rig"]; me = bpy.data.objects["Stork_Mesh"]
print("rig action:", rig.animation_data.action.name if rig.animation_data and rig.animation_data.action else None)
dg = bpy.context.evaluated_depsgraph_get()
ev = me.evaluated_get(dg)
vs = [me.matrix_world @ v.co for v in ev.to_mesh().vertices]
for ax,n in enumerate("xyz"):
    print(n, round(min(v[ax] for v in vs),3), round(max(v[ax] for v in vs),3))
for b in rig.data.bones:
    print(b.name, tuple(round(x,3) for x in b.head_local), tuple(round(x,3) for x in b.tail_local))
print("fps", bpy.context.scene.render.fps, [ (a.name, tuple(round(x) for x in a.frame_range)) for a in bpy.data.actions])
