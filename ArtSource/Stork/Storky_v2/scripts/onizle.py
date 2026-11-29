# Kullanım: blender -b <blend> --python onizle.py -- <cikti_oneki>
import bpy, sys
sys.path.insert(0, r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\ArtSource\Stork\Storky_v2\scripts")
import render_util as ru
onek = sys.argv[sys.argv.index("--") + 1]
sc = ru.kur_sahne(640, 640); cam = ru.kamera(sc)
ctr = (0, 0.0, 0.65)
ru.bak(sc, cam, ctr, (0, -1, 0.1), 6, onek + "_on.png", ortho=2.7)
ru.bak(sc, cam, ctr, (-1, 0, 0.1), 6, onek + "_yan.png", ortho=2.0)
ru.bak(sc, cam, (0, 0.1, 0.9), (0, 1, 0.55), 6, onek + "_arka_ust.png", ortho=2.7)
ru.bak(sc, cam, ctr, (-0.8, -0.8, 0.45), 6, onek + "_3q.png", ortho=2.6)
