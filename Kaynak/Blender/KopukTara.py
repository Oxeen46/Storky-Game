# Storky · Kopuk parça taraması: modelin yere bağlı gövdesine değmeyen (havada duran) parçalarını bulur.
# Çalıştırma: blender -b --factory-startup -P KopukTara.py -- <fbx ya da klasör> [...]
# Çıktı: "KOPUK <model> bosluk=<cm> yuz=<sayı> merkez=<x,y,z> boy=<cm>"; sorun yoksa "TAMAM <model>".
import bpy, glob, os, sys
from mathutils import Vector
from mathutils.bvhtree import BVHTree

ESIK = 0.004   # bundan büyük boşluk kopuk sayılır (m)


def adalar(o):
    """Aynı yerdeki köşeleri birleştirip bağlı yüz öbeklerini (köşeler, yüzler) olarak döndürür."""
    M, no, V, kok = o.matrix_world, {}, [], []
    def bul(i):
        while kok[i] != i:
            kok[i] = kok[kok[i]]; i = kok[i]
        return i
    es = []
    for v in o.data.vertices:
        p = M @ v.co; k = (round(p.x, 4), round(p.y, 4), round(p.z, 4))
        if k not in no:
            no[k] = len(V); V.append(p); kok.append(len(kok))
        es.append(no[k])
    F = [[es[i] for i in f.vertices] for f in o.data.polygons]
    for f in F:
        for i in f[1:]: kok[bul(i)] = bul(f[0])
    G = {}
    for f in F: G.setdefault(bul(f[0]), []).append(f)
    for fs in G.values():
        ys = {i: n for n, i in enumerate(sorted({i for f in fs for i in f}))}
        yield [V[i] for i in ys], [[ys[i] for i in f] for f in fs]


def icinde(agac, p):
    n, yon = 0, Vector((0.137, 0.271, 0.953)).normalized()
    while n < 60:
        h = agac.ray_cast(p, yon)
        if h[0] is None: break
        n += 1; p = h[0] + yon * 1e-5
    return n % 2 == 1


def uzaklik(a, b):
    if a["t"].overlap(b["t"]): return 0.0
    if icinde(a["t"], b["V"][0]) or icinde(b["t"], a["V"][0]): return 0.0
    return min(min(y["t"].find_nearest(v)[3] for v in x["V"]) for x, y in ((a, b), (b, a)))


def kutu_uzak(a, b):
    return max(max(a["mn"][i] - b["mx"][i], b["mn"][i] - a["mx"][i]) for i in range(3))


def tara(yol):
    ad = os.path.basename(yol)[:-4]
    for o in list(bpy.data.objects): bpy.data.objects.remove(o, do_unlink=True)
    for m in list(bpy.data.meshes): bpy.data.meshes.remove(m)
    bpy.ops.import_scene.fbx(filepath=yol)
    bpy.context.view_layer.update()
    P = []
    for o in bpy.data.objects:
        if o.type != "MESH" or "arpisma" in o.name: continue
        for V, F in adalar(o):
            P.append(dict(V=V, F=F, t=BVHTree.FromPolygons(V, F), mn=[min(v[i] for v in V) for i in range(3)], mx=[max(v[i] for v in V) for i in range(3)]))
    if not P: return
    if len(P) > 1500: print("ATLANDI", ad, len(P)); return
    zemin = min(p["mn"][2] for p in P)
    bagli = [p for p in P if p["mn"][2] < zemin + 0.05]
    kalan = [p for p in P if p["mn"][2] >= zemin + 0.05]
    sira = list(bagli)
    while sira:
        a = sira.pop()
        yeni = [b for b in kalan if kutu_uzak(a, b) <= ESIK and uzaklik(a, b) <= ESIK]
        for b in yeni: kalan.remove(b)
        bagli += yeni; sira += yeni
    if not kalan: print("TAMAM", ad); return
    for k in kalan:
        d = min((uzaklik(k, b) for b in bagli if kutu_uzak(k, b) < 1.0), default=9.99)
        m = [(k["mn"][i] + k["mx"][i]) / 2 for i in range(3)]
        print(f"KOPUK {ad} bosluk={d * 100:.1f} yuz={len(k['F'])} merkez={m[0]:.2f},{m[1]:.2f},{m[2]:.2f} boy={max(k['mx'][i] - k['mn'][i] for i in range(3)) * 100:.0f}")


for g in sys.argv[sys.argv.index("--") + 1:]:
    for yol in sorted(glob.glob(os.path.join(g, "**", "*.fbx"), recursive=True)) if os.path.isdir(g) else [g]:
        tara(yol)
