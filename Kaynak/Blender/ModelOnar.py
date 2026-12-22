# Storky · Model onarımı: ModelTara'nın bulduğu görünür kusurları FBX üzerinde düzeltir, parçaları ve pivotları korur.
#   1. Yalnızca arkasından görülen yüz öbeği (ters cam, ters duvar) çevrilir.
#   2. İki yanından da görülen tek yüzlü ince yüzeye (bez, yaprak, kapak) arka yüz eklenir.
#   3. Aynı düzlemde üst üste binen farklı renkli yüzlerden küçük olanı 1,2 cm öne alınır (titreme).
# Çalıştırma: blender -b --factory-startup -P ModelOnar.py -- <parca/toplam> <kaynak klasör> <hedef klasör> Ad1 Ad2 ...
# Çıktı: <hedef>/<Ad>.fbx (aynı dışa aktarma ayarları). Önizleme ayrı alınır.
import os, sys
_arg = sys.argv[sys.argv.index("--") + 1:]
sys.argv = sys.argv[:sys.argv.index("--")] + ["--", "-", *_arg[:1]]
exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "ModelTara.py"), encoding="utf-8").read().split('if __name__ == "__main__":')[0])
KAYNAK, HEDEF, ISTEK = _arg[1], _arg[2], _arg[3:]
SIK = 84


def sahne_oku(yol):
    """Her mesh nesnesini dünya uzayında, pivotu korunmuş ve üçgenlenmiş hâle getirir."""
    for o in list(bpy.data.objects): bpy.data.objects.remove(o, do_unlink=True)
    for m in list(bpy.data.meshes): bpy.data.meshes.remove(m)
    bpy.ops.import_scene.fbx(filepath=yol)
    bpy.context.view_layer.update()
    ob = [o for o in bpy.data.objects if o.type == "MESH"]
    dunya = {o: o.matrix_world.copy() for o in ob}
    for o in ob:
        M = dunya[o]; p = M.translation.copy()
        o.parent = None
        bm = bmesh.new(); bm.from_mesh(o.data)
        bmesh.ops.transform(bm, matrix=Matrix.Translation(-p) @ M, verts=bm.verts)
        if M.determinant() < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
        bmesh.ops.triangulate(bm, faces=bm.faces)
        o.data = o.data.copy() if o.data.users > 1 else o.data
        bm.to_mesh(o.data); bm.free()
        o.matrix_world = Matrix.Translation(p)
    return ob


def topla(ob):
    V, F, H, S = [], [], [], []
    for o in ob:
        if "Carpisma" in o.name: continue
        n0, me = len(V), o.data
        V += [v.co + o.location for v in me.vertices]
        uv = me.uv_layers.active
        for f in me.polygons:
            F.append([n0 + i for i in f.vertices]); H.append(hucre(uv.data[f.loop_start].uv)); S.append((o, f.index))
    return V, F, H, S


def gorunurluk(V, F, ad):
    N = []
    for f in F:
        c = (V[f[1]] - V[f[0]]).cross(V[f[2]] - V[f[0]]); N.append(c.normalized() if c.length > 1e-12 else Vector((0, 0, 0)))
    mn = Vector([min(v[i] for v in V) for i in range(3)]); mx = Vector([max(v[i] for v in V) for i in range(3)])
    mer, R = (mn + mx) / 2, max((mx - mn).length / 2, 0.05)
    zemin = None if ad.startswith(ASILI) else max(0.0, mn.z)
    bvh = BVHTree.FromPolygons(V, F, all_triangles=True)
    on, ark = Counter(), Counter()
    yon = [(math.cos(a), math.sin(a), z) for z, k in ((0.03, 12), (0.35, 8), (0.9, 8), (-0.25, 8), (-0.8, 4)) for a in (2 * math.pi * (i + 0.27) / k for i in range(k))] + [(0.05, 0.03, 1)]
    for d in yon:
        d = Vector(d).normalized(); q = d.to_track_quat('Z', 'Y').to_matrix()
        ux, uy = q @ Vector((1, 0, 0)), q @ Vector((0, 1, 0))
        a = [(v - mer).dot(ux) for v in V]; b = [(v - mer).dot(uy) for v in V]
        x0, x1, y0, y1 = min(a), max(a), min(b), max(b)
        for i in range(SIK):
            for j in range(SIK):
                bas = mer + ux * (x0 + (x1 - x0) * (i + .5) / SIK) + uy * (y0 + (y1 - y0) * (j + .5) / SIK) + d * R * 2.2
                p, _, k, _ = bvh.ray_cast(bas, -d)
                if k is None or (zemin is not None and p.z < 0) or yeralti(p, d, mn, mx, zemin): continue
                (on if N[k].dot(d) > 0 else ark)[k] += abs(N[k].dot(d)) > 0.03
    return N, on, ark


def obekle(V, F, N, H, aci):
    """Kenar paylaşan (konumca), aynı hücreli ve yönü yakın üçgen öbekleri."""
    kenar = defaultdict(list); yer = {}
    I = [yer.setdefault((round(v.x, 4), round(v.y, 4), round(v.z, 4)), len(yer)) for v in V]
    for t, f in enumerate(F):
        for i in range(3): kenar[frozenset((I[f[i]], I[f[(i + 1) % 3]]))].append(t)
    es = [-1] * len(F); G = []
    for t in range(len(F)):
        if es[t] >= 0: continue
        es[t] = len(G); y, g = [t], []
        while y:
            a = y.pop(); g.append(a); f = F[a]
            for i in range(3):
                for b in kenar[frozenset((I[f[i]], I[f[(i + 1) % 3]]))]:
                    if es[b] < 0 and (H is None or H[a] == H[b]) and N[a].dot(N[b]) > aci: es[b] = len(G); y.append(b)
        G.append(g)
    return G


def onar(ad, ob):
    V, F, H, S = topla(ob)
    N, on, ark = gorunurluk(V, F, ad)
    cevir, cift, ote = set(), set(), {}
    for g in obekle(V, F, N, H, 0.86):
        o, a = sum(on[t] for t in g), sum(ark[t] for t in g)
        if a == 0: continue
        if o <= a * 0.02: cevir |= set(g)
        elif a >= 2: cift |= {t for t in g if ark[t]} if len(g) > 60 else set(g)
    # çakışık yüzler
    A = [((V[f[1]] - V[f[0]]).cross(V[f[2]] - V[f[0]])).length / 2 for f in F]
    duz = obekle(V, F, N, H, 0.9999)
    no = {t: i for i, g in enumerate(duz) for t in g}; al = [sum(A[t] for t in g) for g in duz]
    grup = defaultdict(list)
    for i, n in enumerate(N):
        if A[i] < 1e-4: continue
        u = n.dot(V[F[i][0]]); k = (round(n.x, 2), round(n.y, 2), round(n.z, 2))
        for w in {round(u / 0.006), round(u / 0.006 + 0.5) - 0.5}: grup[(k, w)].append(i)
    yedek = set()
    ust = defaultdict(set)                                               # öbek -> üstünde durduğu daha büyük öbekler
    for g in grup.values():
        if len(g) < 2: continue
        g = g[:4000]
        kut = {i: [(min(V[q][e] for q in F[i]), max(V[q][e] for q in F[i])) for e in range(3)] for i in g}
        for i in g:
            f = F[i]
            for j in g:
                if H[i] == H[j] or no[i] == no[j]: continue
                buyuk = al[no[i]] > al[no[j]] or (al[no[i]] == al[no[j]] and no[i] < no[j])
                if any(kut[i][e][0] > kut[j][e][1] + 1e-3 or kut[j][e][0] > kut[i][e][1] + 1e-3 for e in range(3)): continue
                a, b, c = (V[x] for x in F[j]); n = N[j]
                if abs((V[f[0]] - a).dot(n)) > 0.0018: continue
                P = [(V[f[0]] + V[f[1]] + V[f[2]]) / 3] + [V[f[q]] * 0.8 + (V[f[(q + 1) % 3]] + V[f[(q + 2) % 3]]) * 0.1 for q in range(3)]
                if any(all((q - p).cross(m - p).dot(n) > 1e-7 for p, q in ((a, b), (b, c), (c, a))) for m in P): (yedek.add((no[i], no[j])) if buyuk else ust[no[i]].add(no[j]))
    for a, b in sorted(yedek):                                           # büyük parça küçüğün üstüne biniyorsa ve tersi yoksa büyük kalkar
        if a not in ust and b not in ust: ust[a].add(b)
    kat = {}                                                             # üst üste binen katların sırası: en büyük yüz yerinde kalır

    def katman(g):
        if g not in kat: kat[g] = 0; kat[g] = 1 + max((katman(b) for b in ust[g]), default=0) if g in ust else 0
        return kat[g]
    boy = max(max(v[i] for v in V) - min(v[i] for v in V) for i in range(3))
    adim = float(os.environ.get("ADIM", 0)) or (0.012 if boy > 3 else 0.004 if boy < 1.3 else 0.007)
    for g in list(ust):
        for t in duz[g]: ote[t] = N[t] * adim * katman(g)
    if not (cevir or cift or ote): return (0, 0, 0)
    isler = defaultdict(lambda: ([], [], []))
    for t in cevir: isler[S[t][0]][0].append(S[t][1])
    for t in cift - cevir: isler[S[t][0]][1].append(S[t][1])
    for t in ote: isler[S[t][0]][2].append((S[t][1], ote[t]))
    for o, (cv, cf, ot) in isler.items():
        bm = bmesh.new(); bm.from_mesh(o.data); bm.faces.ensure_lookup_table()
        fs = list(bm.faces)
        if ot:
            grp = defaultdict(list)
            for i, d in ot: grp[tuple(round(x, 5) for x in d)].append(fs[i])
            for d, y in grp.items():
                r = bmesh.ops.split(bm, geom=y)
                bmesh.ops.translate(bm, vec=Vector(d), verts=[v for v in r["geom"] if isinstance(v, bmesh.types.BMVert)])
        fs = [f for f in fs]
        if ot: bm.faces.ensure_lookup_table()
        gec = [f for f in (fs[i] for i in cf) if f.is_valid]
        if gec:
            r = bmesh.ops.duplicate(bm, geom=gec)
            yeni = [f for f in r["geom"] if isinstance(f, bmesh.types.BMFace)]
            bm.normal_update()
            for v in {v for f in yeni for v in f.verts}:
                n = sum((f.normal for f in v.link_faces), Vector((0, 0, 0)))
                if n.length > 1e-6: v.co -= n.normalized() * 0.006
            bmesh.ops.reverse_faces(bm, faces=yeni)
        tr = [f for f in (fs[i] for i in cv) if f.is_valid]
        if tr:
            r = bmesh.ops.split(bm, geom=tr)
            bmesh.ops.reverse_faces(bm, faces=[f for f in r["geom"] if isinstance(f, bmesh.types.BMFace)])
        bm.to_mesh(o.data); bm.free()
        o.data.polygons.foreach_set("use_smooth", [False] * len(o.data.polygons))
    return len(cevir), len(cift - cevir), len(ote)


from mathutils import Matrix
os.makedirs(HEDEF, exist_ok=True)
for sira, ad in enumerate(ISTEK):
    if sira % TOPLAM != PARCA: continue
    ob = sahne_oku(os.path.join(KAYNAK, ad + ".fbx"))
    s1 = onar(ad, ob); s2 = onar(ad, ob) if any(s1) else (0, 0, 0)
    for o in ob: o.name = re.sub(r"\.\d+$", "", o.name)
    for o in bpy.context.scene.objects: o.select_set(o in ob)
    bpy.ops.export_scene.fbx(filepath=os.path.join(HEDEF, ad + ".fbx"), use_selection=True, apply_scale_options='FBX_SCALE_ALL',
                             axis_forward='-Z', axis_up='Y', bake_space_transform=True, add_leaf_bones=False,
                             mesh_smooth_type='FACE', use_triangles=True, path_mode='STRIP', object_types={'MESH'})
    print("ONARILDI", ad, "cevrilen/ciftlenen/otelenen:", s1, s2)
