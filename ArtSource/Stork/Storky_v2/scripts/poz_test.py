# Kullanım: blender -b Storky_v2.blend --python poz_test.py -- <poz_adi,...> <cikti_klasoru>
import bpy, sys, math
sys.path.insert(0, r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\ArtSource\Stork\Storky_v2\scripts")
import render_util as ru
import storky_anim as A
adlar = sys.argv[sys.argv.index("--") + 1].split(",")
cikti = sys.argv[sys.argv.index("--") + 2]
rig = bpy.data.objects["Storky_Rig"]
sc = ru.kur_sahne(520, 520); cam = ru.kamera(sc)
rig.data.pose_position = 'POSE'
for ad in adlar:
    poz = A.TEST_POZLARI[ad]
    A.uygula(rig, poz)
    bpy.context.view_layer.update()
    ru.bak(sc, cam, (0, 0.1, 0.65), (-0.9, -0.7, 0.35), 6, f"{cikti}\{ad}_3q.png", ortho=2.8)
    ru.bak(sc, cam, (0, 0.1, 0.65), (-1, 0, 0.05), 6, f"{cikti}\{ad}_yan.png", ortho=2.8)
    ru.bak(sc, cam, (0, 0.1, 0.8), (0, 1, 0.5), 6, f"{cikti}\{ad}_arka.png", ortho=2.8)
