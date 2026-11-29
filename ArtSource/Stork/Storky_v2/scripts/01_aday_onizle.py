import bpy, sys
sys.path.insert(0, r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\ArtSource\Stork\Storky_v2\scripts")
import render_util as ru
ROOT = r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game"
OUT = ROOT + r"\ArtSource\Stork\Storky_v2\_ham"
for name in ("aday1_quad", "aday2_smart"):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=OUT + rf"\{name}.glb")
    ob = [o for o in bpy.data.objects if o.type == 'MESH'][0]
    # Boyuta göre kadraj
    dim = ob.dimensions; ctr = (0, 0, dim.z / 2)
    sc = ru.kur_sahne(700, 560); cam = ru.kamera(sc)
    m = max(dim) * 1.15
    ru.bak(sc, cam, ctr, (0, -1, 0.15), 3, OUT + rf"\{name}_on.png", ortho=m * 1.3)
    ru.bak(sc, cam, ctr, (1, 0, 0.15), 3, OUT + rf"\{name}_yan.png", ortho=m * 1.3)
    ru.bak(sc, cam, ctr, (0, 1, 0.9), 3, OUT + rf"\{name}_arka_ust.png", ortho=m * 1.3)
