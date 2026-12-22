# Storky · Model taraması: Begendim'deki modellerde oyunda görünen kusurları arar.
# Çalıştırma: blender -b --factory-startup -P ModelTara.py -- <cikti.json> [parca/toplam] [@klasör] [ad ad ...]
#
# Ölçtükleri (model başına):
#   arka     dışarıdan bakan ışınların yüzde kaçı önce bir yüzün ARKASINA çarpıyor (Unity'de o yüz çizilmez,
#            arkası görünür: ters cam, kâğıt gibi tek yüzlü gölgelik, eksik kapak). Hücre ve yer örnekleriyle.
#   cakisik  aynı düzlemde, aynı yöne bakan ve üst üste binen iki yüz (titreme); alan (m²)
#   camTers  cam hücreli (D11.13-15) yüzlerden dışarıdan hiç görünmeyenler / toplam
#   ucgen, vertex, sıfır alanlı yüz, magenta (boş hücre) yüz
import bpy, bmesh, glob, json, math, os, re, sys
from collections import Counter, defaultdict
from mathutils import Vector
from mathutils.bvhtree import BVHTree

ARG = sys.argv[sys.argv.index("--") + 1:]
CIKTI = ARG[0]
PARCA, TOPLAM = (int(x) for x in ARG[1].split("/")) if len(ARG) > 1 and "/" in ARG[1] else (0, 1)
ADLAR = [a for a in ARG[1:] if "/" not in a and not a.startswith("@")]
O = next((a[1:] for a in ARG if a.startswith("@")), None) or os.path.join(os.path.expanduser("~"), "Documents", "Others", "Storky-Others", "Modeller", "Begendim")
IZGARA = 56
ASILI = ("DuvarFeneri", "SusIpi", "Kartpostal", "PipeBridge", "DegirmenKanat", "Balon", "AdresBalik", "AdresCan", "Tabela", "MantarPano")   # altı da görünür


def yeralti(p, d, mn, mx, zemin):
    """Alttan bakan ışın yere (zemin düzlemine) modelin altında çarpıyorsa oyunda o bakış yoktur."""
    if d.z >= 0 or zemin is None: return False
    if p.z <= zemin: return True
    q = p + d * ((zemin - p.z) / d.z)
    return mn.x - 0.3 < q.x < mx.x + 0.3 and mn.y - 0.3 < q.y < mx.y + 0.3


def hucre(uv):
    return f"D{min(15, int((1 - uv[1]) * 16))}.{min(15, int(uv[0] * 16))}"


def yukle(yol):
    for o in list(bpy.data.objects): bpy.data.objects.remove(o, do_unlink=True)
    for m in list(bpy.data.meshes): bpy.data.meshes.remove(m)
    bpy.ops.import_scene.fbx(filepath=yol)
    bpy.context.view_layer.update()
    V, F, H = [], [], []
    for o in bpy.data.objects:
        if o.type != "MESH" or "Carpisma" in o.name: continue
        me, M = o.data, o.matrix_world
        n0 = len(V)
        V += [M @ v.co for v in me.vertices]
        uv = me.uv_layers.active
        ters = M.determinant() < 0
        me.calc_loop_triangles()
        for t in me.loop_triangles:
            f = [n0 + i for i in t.vertices]
            F.append(f[::-1] if ters else f)
            H.append(hucre(uv.data[t.loops[0]].uv) if uv else "?")
    return V, F, H


def tara(V, F, H, ad=""):
    r = {"ucgen": len(F), "vertex": len(V)}
    N, A = [], []
    for f in F:
        c = (V[f[1]] - V[f[0]]).cross(V[f[2]] - V[f[0]])
        A.append(c.length / 2)
        N.append(c.normalized() if c.length > 1e-12 else Vector((0, 0, 0)))
    r["sifirAlan"] = sum(a < 1e-8 for a in A)
    mn = Vector([min(v[i] for v in V) for i in range(3)]); mx = Vector([max(v[i] for v in V) for i in range(3)])
    mer, R = (mn + mx) / 2, max((mx - mn).length / 2, 0.05)
    zemin = None if ad.startswith(ASILI) else max(0.0, mn.z)
    r["boyut"] = [round(x, 2) for x in mx - mn]
    bvh = BVHTree.FromPolygons(V, F, all_triangles=True)
    # görünürlük: 8 yan, 8 üst çapraz, 4 hafif alttan, tepe
    yon = [(math.cos(a), math.sin(a), z) for z, k in ((0.08, 8), (0.8, 8), (-0.35, 4)) for a in (2 * math.pi * (i + 0.27) / k for i in range(k))] + [(0.05, 0.03, 1)]
    vur = toplam = 0
    arka, ornek, gorunen = Counter(), defaultdict(list), set()
    for d in yon:
        d = Vector(d).normalized()
        q = d.to_track_quat('Z', 'Y').to_matrix()
        ux, uy = q @ Vector((1, 0, 0)), q @ Vector((0, 1, 0))
        ps = [(((v - mer).dot(ux)), ((v - mer).dot(uy))) for v in V]
        x0, x1 = min(p[0] for p in ps), max(p[0] for p in ps); y0, y1 = min(p[1] for p in ps), max(p[1] for p in ps)
        for i in range(IZGARA):
            for j in range(IZGARA):
                bas = mer + ux * (x0 + (x1 - x0) * (i + .5) / IZGARA) + uy * (y0 + (y1 - y0) * (j + .5) / IZGARA) + d * R * 2.2
                p, _, k, _ = bvh.ray_cast(bas, -d)
                if k is None: continue
                toplam += 1
                if N[k].dot(d) < -0.02:
                    if p.z < 0 and zemin is not None or yeralti(p, d, mn, mx, zemin): continue      # yerin altı ve yere oturan açık taban
                    vur += 1; arka[H[k]] += 1
                    if len(ornek[H[k]]) < 3: ornek[H[k]].append([round(c, 2) for c in p])
                else: gorunen.add(k)
    r["arka"] = round(100 * vur / max(1, toplam), 2)
    r["arkaHucre"] = {h: [round(100 * n / max(1, toplam), 2), ornek[h]] for h, n in arka.most_common(5)}
    # çakışık yüzler: aynı düzlem + aynı yön + merkez diğerinin içinde
    grup = defaultdict(list)
    for i, n in enumerate(N):
        if A[i] < 1e-4: continue
        d = n.dot(V[F[i][0]])
        grup[(round(n.x, 2), round(n.y, 2), round(n.z, 2), round(d / 0.004))].append(i)
    cak, yer = 0.0, []
    for g in grup.values():
        if len(g) < 2 or len(g) > 400: continue
        for i in g:
            f = F[i]; m = (V[f[0]] + V[f[1]] + V[f[2]]) / 3
            for j in g:
                if i == j or H[i] == H[j]: continue
                a, b, c = (V[x] for x in F[j]); n = N[j]
                if abs((m - a).dot(n)) > 0.0018: continue                # 2 mm ve üstü ara titremez
                if all((q - p).cross(m - p).dot(n) > 1e-6 for p, q in ((a, b), (b, c), (c, a))):
                    cak += A[i]
                    if len(yer) < 3: yer.append([H[i], H[j]] + [round(x, 2) for x in m])
                    break
    r["cakisik"] = round(cak, 3); r["cakisikYer"] = yer
    cam = [i for i, h in enumerate(H) if h in ("D11.13", "D11.14", "D11.15")]
    # ters cam: hemen önünden (15 cm) bakınca kendisi arka yüz mü
    ters = 0
    for i in cam:
        f = F[i]; m = (V[f[0]] + V[f[1]] + V[f[2]]) / 3
        p, _, k, _ = bvh.ray_cast(m + N[i] * 0.004, N[i], 0.45)
        if k is not None: ters += 1
    r["cam"] = len(cam); r["camTers"] = ters
    r["hucre"] = dict(Counter(H).most_common(14))
    return r


if __name__ == "__main__":
    dosyalar = sorted(f for f in glob.glob(O + "/*.fbx") if not re.match(r"\d{4}-", os.path.basename(f)))
    if ADLAR: dosyalar = [f for f in dosyalar if os.path.splitext(os.path.basename(f))[0] in ADLAR]
    sonuc = {}
    for i, f in enumerate(dosyalar):
        if i % TOPLAM != PARCA: continue
        ad = os.path.splitext(os.path.basename(f))[0]
        if ad.startswith(("Arazi_", "Yol_", "Nehir_")): continue
        try:
            sonuc[ad] = tara(*yukle(f), ad)
        except Exception as e:
            sonuc[ad] = {"hata": repr(e)}
    json.dump(sonuc, open(CIKTI, "w", encoding="utf-8"), ensure_ascii=False)
    print("TARANDI", len(sonuc))
