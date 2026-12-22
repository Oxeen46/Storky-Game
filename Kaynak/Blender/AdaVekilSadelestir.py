"""Storky · Uzak ada vekili: Unity'nin yazdığı OBJ'yi sadeleştirip Models/Vekil için FBX üretir (Oturum 37).
Çalıştırma: blender -b --factory-startup -P AdaVekilSadelestir.py -- Featherby   (veya Villamar)
Girdi/çıktı: Others/Storky-Others/Vekil/<Ada>_Yapilar.obj -> .fbx ve _<Ada>.blend. FBX Unity'ye Unity içinden kopyalanır."""
import bpy, bmesh, sys
KL = r"C:\Users\SafaMaras\Documents\Others\Storky-Others\Vekil"
ORAN = 0.45
HEDEF = {"Featherby": 100000, "Villamar": 180000}                           # yapı vekilinin üçgen tavanı

for ad in sys.argv[sys.argv.index("--") + 1:]:
    bpy.ops.wm.read_homefile(use_factory_startup=True, use_empty=True)
    bpy.ops.wm.obj_import(filepath=rf"{KL}\{ad}_Yapilar.obj", forward_axis='NEGATIVE_Z', up_axis='Y')
    for b in bpy.context.selected_objects:                                  # buğday bloğundan yalnız dolu kütle kalır, başaklar atılır
        if b.name.startswith("TarlaBugday"):
            bm = bmesh.new()
            bm.from_mesh(b.data)
            bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.calc_area() < 0.5], context='FACES')
            bm.to_mesh(b.data)
            bm.free()
    o = bpy.context.selected_objects[0]
    bpy.context.view_layer.objects.active = o
    bpy.ops.object.join()                                                   # OBJ nesne nesne gelir
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    o.name = o.data.name = ad + "_Yapilar"
    ilk = sum(len(f.vertices) - 2 for f in o.data.polygons)
    m = o.modifiers.new("Sade", 'DECIMATE')
    m.ratio = min(ORAN, HEDEF[ad] / ilk)
    m.use_collapse_triangulate = True
    bpy.ops.object.modifier_apply(modifier=m.name)
    o.data.shade_flat()
    b = [round(x, 1) for x in o.dimensions]
    print("VEKIL", ad, ilk, "->", len(o.data.polygons), b, [round(x, 1) for x in o.bound_box[0]], tuple(round(x, 2) for x in o.rotation_euler))
    bpy.ops.export_scene.fbx(filepath=rf"{KL}\{ad}_Yapilar.fbx", use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z',
                             axis_up='Y', bake_space_transform=True, add_leaf_bones=False, mesh_smooth_type='FACE', path_mode='STRIP', object_types={'MESH'})
    bpy.ops.wm.save_as_mainfile(filepath=rf"{KL}\_{ad}.blend", compress=True)
