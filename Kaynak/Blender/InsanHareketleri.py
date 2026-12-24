# Storky · İnsan hareketleri: Meshy kütüphanesinden inen GLB'leri tek FBX'te birleştirir (yalnızca iskelet ve klipler).
#
#   blender -b --factory-startup --python InsanHareketleri.py -- <cikti.fbx> <dosya.glb> [<dosya.glb> ...]
# Bütün GLB'ler aynı Meshy iskeletinden gelmelidir. Unity'de Humanoid olarak her insana uyarlanır (KarakterIceAktarici).
# Yeni hareket eklerken adı AD sözlüğüne, döngüyse KarakterIceAktarici'deki listeye de yazılır.

import bpy, math, sys
from mathutils import Matrix

AD = {"Idle": "Bekleme", "walking_man": "Yurume", "Chair_Sit_Idle_F": "Oturma", "Lie_on_Chair_Sunbathe_and_Sleep": "Yatma"}

cikti, *dosyalar = sys.argv[sys.argv.index("--") + 1:]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.scene.render.fps = 30
for y in dosyalar: bpy.ops.import_scene.gltf(filepath=y)

iskeletler = [o for o in bpy.data.objects if o.type == 'ARMATURE']
ana = iskeletler[0]
for o in list(bpy.data.objects):
    if o is not ana: bpy.data.objects.remove(o)
for a in list(bpy.data.actions):
    ham = next((p for p in a.name.split("|") if p in AD), None)
    if ham is None: bpy.data.actions.remove(a); continue
    a.name = AD[ham]; a.use_fake_user = True
    print("HAREKET", a.name, tuple(a.frame_range))
ana.name = "Iskelet"
# Meshy iskeleti -Y'ye bakar; bizim insanlarımız +Y'ye (Unity'de +Z)
ana.matrix_world = Matrix.Rotation(math.pi, 4, 'Z') @ ana.matrix_world
ana.animation_data_create()
for iz in list(ana.animation_data.nla_tracks): ana.animation_data.nla_tracks.remove(iz)
# Dosyanın duruş pozu T pozu olmalı: Unity Humanoid eşlemesi referansı buradan alır. Dışa aktarıcı duruşu etkin
# hareketten yazdığı için T pozu kendi klibi (A_TPoz, alfabede ilk) olarak etkin bırakılır; Unity tarafında bu klip atlanır.
ana.animation_data.action = bpy.data.actions.new("A_TPoz")
for pb in ana.pose.bones:
    pb.matrix_basis.identity(); pb.rotation_mode = 'QUATERNION'
    for kanal in ("location", "rotation_quaternion", "scale"):
        for kare in (0, 1): pb.keyframe_insert(kanal, frame=kare)
bpy.context.scene.frame_set(0)
ana.select_set(True); bpy.context.view_layer.objects.active = ana
bpy.ops.export_scene.fbx(filepath=cikti, use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y',
                         add_leaf_bones=False, object_types={'ARMATURE'}, bake_anim=True, bake_anim_use_all_actions=True,
                         bake_anim_use_nla_strips=False, bake_anim_force_startend_keying=True)
