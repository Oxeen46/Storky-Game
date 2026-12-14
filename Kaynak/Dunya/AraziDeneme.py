"""Arazi görünüş denemesi (Oturum 28): South Villas'ın 250 x 250 m'lik bir karesi üç hâliyle.
Blender'da (MCP ile, boş sahnede) çalıştırılır: uret() sonra disaAktar().
Duz: oyundaki arazinin aynısı. Tepeli: aynı kare, yükseltisi artırılmış; yollar ve ev tabanları düz kalır.
Çıktı yerel koordinattadır: karenin ortası (0, 0)."""
import bpy, bmesh, json, os, math
import numpy as np

KOK = r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game"
FBX = os.path.join(KOK, "UnityProject", "Assets", "_Game", "Models", "Arazi")
HEDEF = os.path.join(KOK, "UnityProject", "Assets", "_Game", "Models", "AraziDeneme")
X0, Z0, BOY = 2250.0, -500.0, 250.0
KAYNAK = "Arazi_Villamar_02_02"
DIK_TOPRAK, DIK_KAYA = 35.0, 46.0      # bu eğimden (derece) sonra çim yerine toprak / kaya
ETEK = -3.0                            # karenin kenarı bu yüksekliğe kadar iner

# Veri
yer = next(a for a in json.load(open(os.path.join(KOK, "Kaynak", "Dunya", "Yerlesim_Uretilen.json"), encoding="utf-8"))["adalar"] if a["ad"] == "Villamar")
parca = json.load(open(os.path.join(KOK, "Kaynak", "Dunya", "Yerlestirme.json"), encoding="utf-8"))["adalar"]["Villamar"]
EVLER = np.array([[r[1], r[3]] for r in parca["South Villas/Evler"]], dtype=float)
YOLLAR = [y for y in yer["yollar"] if any(X0 - 40 < p[0] < X0 + BOY + 40 and Z0 - 40 < p[1] < Z0 + BOY + 40 for p in y["noktalar"])]

def yumusak(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)

def tepe(x, z, cx, cz, r, h, ic=0.25):
    d = np.hypot(x - X0 - cx, z - Z0 - cz) / r
    return h * (1 - yumusak(ic, 1.0, d))

def ham(x, z):
    u, v = x - X0, z - Z0
    h = 4.5 * yumusak(40, 210, u)                                          # mahalle doğuya doğru yükselir
    h = h + 2.4 * yumusak(134, 148, v + 5 * np.sin(u / 31.0))             # evlerin arkasındaki set
    h = h + 8.0 * yumusak(218, 250, v + 4 * np.sin(u / 23.0))             # kuzey sırtı
    h = h + tepe(x, z, 60, 106, 62, 10, 0.1) + tepe(x, z, 96, 88, 40, 3.5, 0.1)       # tarlanın yanındaki tepe
    h = h + tepe(x, z, 214, 30, 46, 6.5, 0.2)                              # güneydoğu tümseği
    h = h + 0.7 * np.sin(u / 13.0 + 1.3) * np.sin(v / 11.0)
    return np.maximum(h, 0.0)

def ekYukselti(x, z):
    x, z = np.asarray(x, float), np.asarray(z, float)
    h = ham(x, z)
    # yol boyunca yükselti orta çizgiden alınır: yol yana yatmaz
    enAz = np.full(x.shape, 1e9); yh = np.zeros(x.shape)
    for y in YOLLAR:
        p = np.array(y["noktalar"], float)
        for a, b in zip(p[:-1], p[1:]):
            d = b - a; L = d @ d + 1e-9
            t = np.clip(((x - a[0]) * d[0] + (z - a[1]) * d[1]) / L, 0, 1)
            qx, qz = a[0] + t * d[0], a[1] + t * d[1]
            m = np.hypot(x - qx, z - qz) - y["genislik"] / 2
            k = m < enAz
            enAz = np.where(k, m, enAz); yh = np.where(k, ham(qx, qz), yh)
    h = yh + (h - yh) * yumusak(2.5, 12.0, enAz)
    # ev tabanı düz kalır
    agirlik = np.zeros(x.shape); toplam = np.zeros(x.shape); enB = np.zeros(x.shape)
    evh = evYukseklik()
    for (ex, ez), eh in zip(EVLER, evh):
        w = 1 - yumusak(9.5, 17.0, np.hypot(x - ex, z - ez))
        agirlik += w; toplam += w * eh; enB = np.maximum(enB, w)
    ort = np.where(agirlik > 1e-6, toplam / np.maximum(agirlik, 1e-6), 0)
    return h + (ort - h) * enB

_ev = None
def evYukseklik():
    global _ev
    if _ev is None:
        # ev, önündeki yolun yüksekliğine yakın durur
        u = EVLER.copy(); sonuc = []
        for ex, ez in u:
            en = (1e9, 0.0)
            for y in YOLLAR:
                p = np.array(y["noktalar"], float)
                i = np.argmin(np.hypot(p[:, 0] - ex, p[:, 1] - ez)); d = math.hypot(*(p[i] - [ex, ez]))
                if d < en[0]: en = (d, float(ham(np.array(p[i][0]), np.array(p[i][1]))))
            kendi = float(ham(np.array(ex), np.array(ez)))
            sonuc.append(np.clip(kendi, en[1] - 0.5, en[1] + 1.2) if en[0] < 30 else kendi)
        _ev = np.array(sonuc)
    return _ev

def hucreUV(s, c):
    return ((c * 16 + 8) / 256.0, 1.0 - (s * 16 + 8) / 256.0)

# Nesneler
def kirp(kaynakAd, ad):
    """Kaynak mesh'i dünya koordinatında kopyalar ve kareye kırpar."""
    o = bpy.data.objects[kaynakAd]
    bm = bmesh.new(); bm.from_mesh(o.data); bm.transform(o.matrix_world)
    if not kaynakAd.startswith("Arazi"):
        for yon, sinir in (((1, 0, 0), X0 + BOY), ((-1, 0, 0), -X0), ((0, 1, 0), Z0 + BOY), ((0, -1, 0), -Z0)):
            n = np.array(yon, float)
            bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=tuple(n * sinir), plane_no=yon, clear_outer=True)
    bmesh.ops.triangulate(bm, faces=bm.faces[:])
    return bm

def bitir(bm, ad):
    for f in bm.faces: f.smooth = False
    for v in bm.verts:
        v.co.x -= X0 + BOY / 2; v.co.y -= Z0 + BOY / 2
    if ad in bpy.data.objects: bpy.data.objects.remove(bpy.data.objects[ad])
    me = bpy.data.meshes.new(ad); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(ad, me); bpy.context.scene.collection.objects.link(o)
    me.materials.append(bpy.data.materials.get("Dunya") or bpy.data.materials.new("Dunya"))
    return o

def kaldir(bm):
    c = np.array([v.co for v in bm.verts]); e = ekYukselti(c[:, 0], c[:, 1])
    for v, d in zip(bm.verts, e): v.co.z += d

def sikilastir(bm):
    """Yeni şevlerin geçtiği yerde üçgenleri küçültür, geri kalanı aynı bırakır."""
    ken = bm.edges[:]
    m = np.array([(e.verts[0].co + e.verts[1].co) / 2 for e in ken])
    g = 1.5
    gx = (ekYukselti(m[:, 0] + g, m[:, 1]) - ekYukselti(m[:, 0] - g, m[:, 1])) / (2 * g)
    gz = (ekYukselti(m[:, 0], m[:, 1] + g) - ekYukselti(m[:, 0], m[:, 1] - g)) / (2 * g)
    uz = np.array([e.calc_length() for e in ken])
    sec = [e for e, a, b, l in zip(ken, gx, gz, uz) if math.hypot(a, b) > 0.28 and l > 3.2]
    bmesh.ops.subdivide_edges(bm, edges=sec, cuts=1)
    bmesh.ops.triangulate(bm, faces=bm.faces[:])

def sevBoya(bm):
    uv = bm.loops.layers.uv.active; n = 0
    bm.normal_update()
    for f in bm.faces:
        u0, v0 = f.loops[0][uv].uv
        satir = int((1 - v0) * 16)
        if satir != 0: continue
        a = math.degrees(math.acos(max(-1, min(1, abs(f.normal.z)))))
        if a < DIK_TOPRAK: continue
        c = f.calc_center_median()
        k = hucreUV(6, 8 if math.sin(c.z * 1.7) > 0 else 7) if a > DIK_KAYA else hucreUV(4, 3)
        for l in f.loops: l[uv].uv = k
        n += 1
    return n

def etek(bm):
    """Kare denizde duvarsız görünmesin: kenarlar aşağı iner."""
    uv = bm.loops.layers.uv.active
    ken = []
    for e in bm.edges:
        if not e.is_boundary: continue
        a, b = e.verts[0].co, e.verts[1].co
        if any(abs(a[i] - s) < 0.02 and abs(b[i] - s) < 0.02 for i, s in ((0, X0), (0, X0 + BOY), (1, Z0), (1, Z0 + BOY))): ken.append(e)
    r = bmesh.ops.extrude_edge_only(bm, edges=ken)
    for g in r["geom"]:
        if isinstance(g, bmesh.types.BMVert): g.co.z = ETEK
    yuz = [g for g in r["geom"] if isinstance(g, bmesh.types.BMFace)]
    cx, cz = X0 + BOY / 2, Z0 + BOY / 2
    for f in yuz:
        f.normal_update(); c = f.calc_center_median()
        if f.normal.x * (c.x - cx) + f.normal.y * (c.y - cz) < 0: f.normal_flip()
        for l in f.loops: l[uv].uv = hucreUV(6, 2)
    bmesh.ops.triangulate(bm, faces=yuz)

def cizgiler(ad, agacBm):
    """Sokağın ortasındaki kesik çizgi; yolun üstüne ışınla oturur."""
    from mathutils.bvhtree import BVHTree
    from mathutils import Vector
    agac = BVHTree.FromBMesh(agacBm)
    bm = bmesh.new(); uv = bm.loops.layers.uv.new("UVMap")
    for y in YOLLAR:
        if y["genislik"] < 6: continue
        p = np.array(y["noktalar"], float)
        s = np.concatenate([[0], np.cumsum(np.hypot(*(np.diff(p, axis=0).T)))])
        nokta = lambda t: np.array([np.interp(t, s, p[:, 0]), np.interp(t, s, p[:, 1])])
        for t in np.arange(2, s[-1] - 3, 6.0):
            kes = []
            for q in (t, t + 1.25, t + 2.5):
                m = nokta(q); d = nokta(q + 0.2) - nokta(q - 0.2); d /= np.hypot(*d) + 1e-9
                for yan in (-0.08, 0.08):
                    c = m + np.array([-d[1], d[0]]) * yan
                    h = agac.ray_cast(Vector((c[0], c[1], 300)), Vector((0, 0, -1)))[0]
                    kes.append(None if h is None or not (X0 < c[0] < X0 + BOY and Z0 < c[1] < Z0 + BOY) else bm.verts.new((c[0], c[1], h.z + 0.02)))
            if any(k is None for k in kes): continue
            for i in (0, 2):
                f = bm.faces.new((kes[i], kes[i + 1], kes[i + 3], kes[i + 2])); f.normal_update()
                if f.normal.z < 0: f.normal_flip()
                for l in f.loops: l[uv].uv = hucreUV(7, 4)
    bmesh.ops.triangulate(bm, faces=bm.faces[:])
    return bitir(bm, ad)

def uret():
    for ek, tepeli in (("Duz", False), ("Tepeli", True)):
        a = kirp(KAYNAK, "x")
        y = kirp("Yol_Villamar", "x")
        boyali = 0
        if tepeli:
            from mathutils.bvhtree import BVHTree
            from mathutils import Vector
            bmesh.ops.subdivide_edges(y, edges=[e for e in y.edges if e.calc_length() > 2.5], cuts=1)
            bmesh.ops.triangulate(y, faces=y.faces[:])
            yuk = lambda ag, v: ag.ray_cast(Vector((v.co.x, v.co.y, 300)), Vector((0, 0, -1)))[0]
            # yolun zeminden payı aynı kalır: eski payı ölç, yeni zemine aynı payla oturt
            ag = BVHTree.FromBMesh(a)
            pay = [(v.co.z - h.z) if (h := yuk(ag, v)) is not None else 0.13 for v in y.verts]
            sikilastir(a); kaldir(a); boyali = sevBoya(a)
            ag = BVHTree.FromBMesh(a)
            for v, o in zip(y.verts, pay):
                h = yuk(ag, v)
                if h is not None: v.co.z = h.z + max(0.05, min(o, 0.18))
        c = cizgiler("Cizgi_" + ek, y)
        etek(a)
        oa, oy = bitir(a, "AraziDeneme_" + ek), bitir(y, "YolDeneme_" + ek)
        z = [v.co.z for v in oa.data.vertices if v.co.z > ETEK + 0.1]
        print(ek, "arazi", len(oa.data.polygons), "yol", len(oy.data.polygons), "çizgi", len(c.data.polygons), "y", round(min(z), 1), round(max(z), 1), "şev", boyali)

def disaAktar():
    os.makedirs(HEDEF, exist_ok=True)
    for ek in ("Duz", "Tepeli"):
        bpy.ops.object.select_all(action="DESELECT")
        for n in ("AraziDeneme_", "YolDeneme_", "Cizgi_"): bpy.data.objects[n + ek].select_set(True)
        bpy.ops.export_scene.fbx(filepath=os.path.join(HEDEF, "AraziDeneme_" + ek + ".fbx"), use_selection=True, apply_scale_options="FBX_SCALE_ALL",
                                 axis_forward="-Z", axis_up="Y", bake_space_transform=True, mesh_smooth_type="FACE", use_tspace=False, add_leaf_bones=False, bake_anim=False)
