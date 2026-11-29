# Storky v2 · Aşama 4: dışa aktarım kopyası hazırla (kısıtsız, yalnızca pişirilmiş aksiyonlar) ve FBX yaz.
import bpy, sys, os, shutil
sys.path.insert(0, r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\ArtSource\Stork\Storky_v2\scripts")
from storky_ortak import *

bpy.ops.wm.open_mainfile(filepath=BLEND)
rig = bpy.data.objects["Storky_Rig"]; mesh = bpy.data.objects["Storky_v2_Mesh"]
# Kaynak aksiyonları (Src_*) at, kısıtları kaldır, kontrol kemikleri deform olmadığı için dışlanır
for a in list(bpy.data.actions):
    if a.name.startswith("Src_"):
        bpy.data.actions.remove(a)
bpy.context.view_layer.objects.active = rig
bpy.ops.object.mode_set(mode='POSE')
for pb in rig.pose.bones:
    for c in list(pb.constraints): pb.constraints.remove(c)
bpy.ops.object.mode_set(mode='OBJECT')
rig.animation_data.action = bpy.data.actions["Idle"]

# Seçim: yalnızca iskelet + mesh
bpy.ops.object.select_all(action='DESELECT')
rig.select_set(True); mesh.select_set(True)
os.makedirs(UNITY_KLASOR, exist_ok=True)
yol = UNITY_KLASOR + r"\Storky_v2.fbx"
bpy.ops.export_scene.fbx(
    filepath=yol, use_selection=True, object_types={'ARMATURE', 'MESH'},
    axis_forward='-Z', axis_up='Y', apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL',
    bake_space_transform=True, use_armature_deform_only=True, add_leaf_bones=False,
    primary_bone_axis='Y', secondary_bone_axis='X', armature_nodetype='NULL',
    mesh_smooth_type='FACE', use_mesh_modifiers=True, use_tspace=False,
    bake_anim=True, bake_anim_use_all_actions=True, bake_anim_use_nla_strips=False,
    bake_anim_simplify_factor=0.0, bake_anim_step=1.0, bake_anim_force_startend_keying=True,
    path_mode='AUTO', embed_textures=False)
print("FBX", yol, os.path.getsize(yol))
# Palet kopyası
shutil.copyfile(KAYNAK + r"\Storky_v2_Palette.png", UNITY_KLASOR + r"\Storky_v2_Palette.png")
print("PALET kopyalandi")
