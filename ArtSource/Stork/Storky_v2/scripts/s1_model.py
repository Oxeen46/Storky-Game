# Storky v2 · Aşama 1: model + palet + UV + kemik ağırlıkları (başsız Blender).
# Çalıştırma: blender -b --factory-startup --python s1_model.py
import bpy, bmesh, math, sys
from mathutils import Vector as V
sys.path.insert(0, r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\ArtSource\Stork\Storky_v2\scripts")
from storky_ortak import *

bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
sc.render.fps = FPS

# ---------------------------------------------------------------- Palet
def palet_yap():
    img = bpy.data.images.new("Storky_v2_Palette", PALET_GEN, PALET_YUK, alpha=False)
    px = [0.0] * (PALET_GEN * PALET_YUK * 4)
    def lin(h):
        c = [int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)]
        return [((x + 0.055) / 1.055) ** 2.4 if x > 0.04045 else x / 12.92 for x in c]
    for r, tonlar in enumerate(PALET_SATIRLAR):
        for t, hx in enumerate(tonlar):
            rgb = lin(hx)
            for y in range(HUCRE):
                for x in range(HUCRE):
                    X = t * HUCRE + x; Y = (len(PALET_SATIRLAR) - 1 - r) * HUCRE + y
                    i = (Y * PALET_GEN + X) * 4
                    px[i:i + 4] = [rgb[0], rgb[1], rgb[2], 1.0]
    img.pixels = px
    img.filepath_raw = KAYNAK + r"\Storky_v2_Palette.png"
    img.file_format = 'PNG'
    img.save()
    return img

img = palet_yap()
mat = bpy.data.materials.new("Storky_v2_Mat")
mat.use_nodes = True
nt = mat.node_tree
bsdf = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED')
tex = nt.nodes.new("ShaderNodeTexImage"); tex.image = img; tex.interpolation = 'Closest'
nt.links.new(tex.outputs["Color"], bsdf.inputs["Base Color"])
bsdf.inputs["Roughness"].default_value = 1.0
if "Specular IOR Level" in bsdf.inputs:
    bsdf.inputs["Specular IOR Level"].default_value = 0.0

# ---------------------------------------------------------------- Yardımcılar
bm = bmesh.new()
KOL = bm.faces.layers.int.new("renk")
DV = bm.verts.layers.deform.verify()
GRUPLAR = {ad: i for i, ad in enumerate(DEFORM_SIRASI)}

def agirlik_ver(v, w):
    toplam = sum(w.values()) or 1.0
    for ad, deger in w.items():
        if deger > 0:
            v[DV][GRUPLAR[ad]] = deger / toplam

def halka_noktalari(c, T, a_axis, ra, rb, n):
    T = T.normalized()
    a = a_axis - T * a_axis.dot(T)
    a.normalize()
    b = T.cross(a)
    return [c + a * (ra * math.cos(2 * math.pi * i / n)) + b * (rb * math.sin(2 * math.pi * i / n)) for i in range(n)]

def loft(halkalar, n, renk, agirliklar, a_axis, ucu_sivri=None, basi_sivri=None):
    """halkalar: [(c, ra, rb)], agirliklar: halka başına dict. Kapak: düz n-gen ya da sivri uç."""
    sonuc = []
    cs = [h[0] for h in halkalar]
    for i, (c, ra, rb) in enumerate(halkalar):
        if i == 0: T = cs[1] - cs[0]
        elif i == len(cs) - 1: T = cs[-1] - cs[-2]
        else: T = cs[i + 1] - cs[i - 1]
        pts = halka_noktalari(c, T, a_axis, ra, rb, n)
        vs = [bm.verts.new(p) for p in pts]
        for v in vs: agirlik_ver(v, agirliklar[i])
        sonuc.append(vs)
    yuzler = []
    for i in range(len(sonuc) - 1):
        for j in range(n):
            f = bm.faces.new((sonuc[i][j], sonuc[i][(j + 1) % n], sonuc[i + 1][(j + 1) % n], sonuc[i + 1][j]))
            yuzler.append(f)
    def kapak(vs, tepe, ters):
        if tepe is None:
            f = bm.faces.new(vs[::-1] if ters else vs); yuzler.append(f)
        else:
            ap = bm.verts.new(tepe); agirlik_ver(ap, agirliklar[0 if ters else -1])
            for j in range(n):
                a, b = vs[j], vs[(j + 1) % n]
                f = bm.faces.new((ap, b, a) if ters else (ap, a, b)); yuzler.append(f)
    kapak(sonuc[0], basi_sivri, True)
    kapak(sonuc[-1], ucu_sivri, False)
    for f in yuzler: f[KOL] = renk
    return sonuc

def bicak(taban, yon, uzunluk, genislik, kalinlik, renk, w, z_kayma=0.0):
    """Tüy bıçağı: 5 köşeli, kalınlıklı düz levha (16 üçgen)."""
    yon = yon.normalized()
    yan = yon.cross(V((0, 0, 1))).normalized()
    plan = [(0.0, -0.40), (0.5, -0.5), (1.0, 0.0), (0.5, 0.5), (0.0, 0.40)]
    ust, alt = [], []
    for u, v_ in plan:
        p = taban + yon * (u * uzunluk) + yan * (v_ * genislik) + V((0, 0, z_kayma))
        a = bm.verts.new(p + V((0, 0, kalinlik / 2))); agirlik_ver(a, w); ust.append(a)
        b = bm.verts.new(p - V((0, 0, kalinlik / 2))); agirlik_ver(b, w); alt.append(b)
    fs = [bm.faces.new(ust), bm.faces.new(alt[::-1])]
    for i in range(5):
        fs.append(bm.faces.new((ust[i], alt[i], alt[(i + 1) % 5], ust[(i + 1) % 5])))
    for f in fs: f[KOL] = renk

def sivri_sar(pts, ts):
    """Catmull-Rom (merkezli) örnekleme; ts: aralık başına örnek."""
    out = []
    P = [pts[0]] + pts + [pts[-1]]
    for i in range(1, len(P) - 2):
        for k in range(ts):
            t = k / ts
            p0, p1, p2, p3 = P[i - 1], P[i], P[i + 1], P[i + 2]
            out.append(0.5 * ((2 * p1) + (-p0 + p2) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t * t + (-p0 + 3 * p1 - 3 * p2 + p3) * t ** 3))
    out.append(pts[-1])
    return out

def sapma(a, b, t):
    return a + (b - a) * t

def sapma_hat(merkezler, ad_listesi, s):
    """Doğrusal şapka ağırlıkları: merkezler artan s değerleri."""
    if s <= merkezler[0]: return {ad_listesi[0]: 1.0}
    if s >= merkezler[-1]: return {ad_listesi[-1]: 1.0}
    for i in range(len(merkezler) - 1):
        if merkezler[i] <= s <= merkezler[i + 1]:
            t = (s - merkezler[i]) / (merkezler[i + 1] - merkezler[i])
            return {ad_listesi[i]: 1 - t, ad_listesi[i + 1]: t}

KEM = kemik_tanimlari()
def orta(ad): return (KEM[ad][0] + KEM[ad][1]) / 2

# ---------------------------------------------------------------- Gövde + boyun + baş
yol_noktalari = [g[0] for g in GOVDE_YOLU]
ra_pts = [g[1] for g in GOVDE_YOLU]
rb_pts = [g[2] for g in GOVDE_YOLU]
ORNEK = 2
konum = sivri_sar(yol_noktalari, ORNEK)
ra = sivri_sar([V((a, 0, 0)) for a in ra_pts], ORNEK)
rb = sivri_sar([V((b, 0, 0)) for b in rb_pts], ORNEK)
halkalar = [(konum[i], ra[i].x, rb[i].x) for i in range(len(konum))]
# yol boyunca birikimli uzaklık
s_list = [0.0]
for i in range(1, len(konum)): s_list.append(s_list[-1] + (konum[i] - konum[i - 1]).length)
gov_kemik = ["Spine_01", "Spine_02", "Neck_01", "Neck_02", "Neck_03", "Neck_04", "Head"]
def en_yakin_s(p):
    i = min(range(len(konum)), key=lambda k: (konum[k] - p).length)
    return s_list[i]
merk = [en_yakin_s(orta(a)) for a in gov_kemik]
agr = [sapma_hat(merk, gov_kemik, s) for s in s_list]
loft(halkalar, 10, SATIR_BEYAZ, agr, V((1, 0, 0)))

# ---------------------------------------------------------------- Gaga (üst: Head, alt: Beak)
bas = V((0, -0.41, 1.217))
yon = V((0, -1, -0.07)).normalized()
def gaga_halkalar(ofset_z, olcek, uz):
    d = [(0.0, 0.034, 0.030), (0.09, 0.028, 0.026), (0.20, 0.019, 0.018), (uz, 0.0035, 0.0035)]
    return [(bas + yon * t + V((0, 0, ofset_z)), a * olcek, b * olcek) for t, a, b in d]
loft(gaga_halkalar(0.012, 1.0, 0.31), 6, SATIR_KIRMIZI, [{"Head": 1.0}] * 4, V((1, 0, 0)), ucu_sivri=bas + yon * 0.315 + V((0, 0, 0.012)))
loft(gaga_halkalar(-0.012, 0.72, 0.29), 6, SATIR_KIRMIZI, [{"Beak": 1.0}] * 4, V((1, 0, 0)), ucu_sivri=bas + yon * 0.295 + V((0, 0, -0.012)))

# ---------------------------------------------------------------- Gözler (siyah)
for s in (1, -1):
    c0 = V((s * 0.044, -0.375, 1.234))
    c1 = V((s * 0.058, -0.375, 1.234))
    loft([(c0, 0.014, 0.014), (c1, 0.012, 0.012)], 6, SATIR_GOZ, [{"Head": 1.0}] * 2, V((0, 1, 0)))

# ---------------------------------------------------------------- Kuyruk yelpazesi (3 kemik)
kok = V((0, 0.37, 0.775))
acilar = [-27, -18, -9, 0, 9, 18, 27]
for i, a in enumerate(acilar):
    r = math.radians(a)
    yon_t = V((math.sin(r), math.cos(r), -0.12))
    uz = 0.27 - 0.015 * abs(i - 3)
    w = {"Tail_C": 1.0} if abs(a) <= 9 else ({"Tail_L": 1.0} if a < 0 else {"Tail_R": 1.0})
    bicak(kok + V((0, 0, 0.004 * ((i % 2) * 2 - 1))), yon_t, uz, 0.075, 0.012, SATIR_BEYAZ, w)

# ---------------------------------------------------------------- Kanatlar
def kanat_yap(s):
    kz = KANAT[s]
    def arm_z(x):
        xs_ = [abs(kz["sh"].x), abs(kz["el"].x), abs(kz["wr"].x), abs(kz["hd"].x), abs(kz["tp"].x)]
        zs_ = [kz["sh"].z, kz["el"].z, kz["wr"].z, kz["hd"].z, kz["tp"].z]
        for i in range(4):
            if xs_[i] <= x <= xs_[i + 1]:
                return sapma(zs_[i], zs_[i + 1], (x - xs_[i]) / (xs_[i + 1] - xs_[i]))
        return zs_[-1] if x > xs_[-1] else zs_[0]
    sfx = ".L" if s == 1 else ".R"
    k = KANAT[s]
    ust, on, el_, tut = "WingUpper" + sfx, "WingFore" + sfx, "WingHand" + sfx, "WingTip" + sfx
    # Kol (beyaz örtü tüyü hacmi): omuz -> dirsek -> bilek -> el ucu, yassı elips halkalar
    kol_pts = [k["sh"], sapma(k["sh"], k["el"], 0.5), k["el"], sapma(k["el"], k["wr"], 0.5), k["wr"], k["hd"]]
    yar_kord = [0.150, 0.155, 0.150, 0.135, 0.105, 0.060]
    yar_kal = [0.046, 0.036, 0.030, 0.026, 0.020, 0.012]
    xs = [abs(p.x) for p in kol_pts]
    merk_x = [abs(orta(ust).x), abs(orta(on).x), abs(orta(el_).x)]
    agrs = [sapma_hat(merk_x, [ust, on, el_], x) for x in xs]
    halk = [(kol_pts[i], yar_kord[i], yar_kal[i]) for i in range(len(kol_pts))]
    loft(halk, 8, SATIR_BEYAZ, agrs, V((0, 1, 0)), ucu_sivri=k["hd"] + V((s * 0.03, 0.0, 0)))
    # İkincil tüyler (siyah, arka kenar): 12 adet, birbirine bindirmeli
    for i in range(12):
        x = 0.18 + 0.0605 * i
        t = (x - 0.15) / 0.73
        y = sapma(0.03, 0.0, t) + 0.100
        z = arm_z(x) - 0.004 * ((i % 2) * 2 - 1)
        taban = V((s * x, y - 0.02, z))
        yon_b = V((s * 0.18, 1.0, 0.10))
        uz = 0.27 + 0.10 * math.sin(math.pi * min(1.0, (i + 0.5) / 12) * 0.95)
        w = sapma_hat(merk_x, [ust, on, el_], x)
        bicak(taban, yon_b, uz, 0.118, 0.014, SATIR_SIYAH, w)
    # Birincil tüyler (siyah, uç): 7 adet, yelpaze
    uzunluklar = [0.27, 0.30, 0.315, 0.31, 0.29, 0.26, 0.22]
    for i in range(7):
        phi = math.radians(-10 + i * (44 / 6))
        taban = V((s * (0.82 + 0.016 * i), -0.03 + 0.017 * i, arm_z(0.84 + 0.016 * i) + 0.004 * ((i % 2) * 2 - 1)))
        yon_b = V((s * math.cos(phi), math.sin(phi), 0.12))
        w = {el_: [1.0, 0.75, 0.45, 0.2, 0.0, 0.0, 0.0][i], tut: [0.0, 0.25, 0.55, 0.8, 1.0, 1.0, 1.0][i]}
        w = {a: b for a, b in w.items() if b > 0}
        bicak(taban, yon_b, uzunluklar[i], 0.066, 0.013, SATIR_SIYAH, w)

kanat_yap(1); kanat_yap(-1)

# ---------------------------------------------------------------- Bacaklar
def bacak_yap(s):
    sfx = ".L" if s == 1 else ".R"
    b = KOKLER[s]
    ths, shn, trs, toe = "Thigh" + sfx, "Shin" + sfx, "Tarsus" + sfx, "Toe" + sfx
    # Uyluk (beyaz, tüylü, kalın) kalçadan dize
    yol_u = [b["hp"] + V((0, 0, 0.03)), sapma(b["hp"], b["kn"], 0.5), b["kn"]]
    loft([(yol_u[0], 0.050, 0.050), (yol_u[1], 0.042, 0.042), (yol_u[2], 0.030, 0.030)], 6, SATIR_BEYAZ,
         [{ths: 1.0}, {ths: 1.0}, {ths: 0.6, shn: 0.4}], V((1, 0, 0)))
    # İnik + tarsus (kırmızı): diz -> bilek -> ayak, halka sıklığı eklem çevresinde
    pts = [b["kn"], sapma(b["kn"], b["an"], 0.45), sapma(b["kn"], b["an"], 0.9), b["an"],
           sapma(b["an"], b["ft"], 0.1), sapma(b["an"], b["ft"], 0.55), b["ft"]]
    rr = [0.022, 0.020, 0.018, 0.022, 0.017, 0.014, 0.015]
    merk3 = [0.0, 1.0, 2.0]
    merk_s = [ (orta(ths) - orta(ths)).length, 0.0, 0.0 ]
    def d_agr(i):
        # i: 0..2 inik bölgesi, 3 bilek, 4..6 tarsus
        if i <= 1: return {shn: 1.0}
        if i == 2: return {shn: 0.75, trs: 0.25}
        if i == 3: return {shn: 0.5, trs: 0.5}
        if i == 4: return {shn: 0.2, trs: 0.8}
        return {trs: 1.0}
    loft([(pts[i], rr[i], rr[i] * 0.95) for i in range(len(pts))], 6, SATIR_KIRMIZI, [d_agr(i) for i in range(len(pts))], V((1, 0, 0)))
    # Parmaklar: 3 ön + 1 arka
    ayak = b["ft"]
    for ang, uz in ((-24, 0.115), (0, 0.13), (24, 0.115)):
        r = math.radians(ang)
        yon_p = V((s * math.sin(r) * 0.55, -math.cos(r), -0.06 + 0.0))
        uc = ayak + yon_p.normalized() * uz
        loft([(ayak, 0.013, 0.010), (sapma(ayak, uc, 0.5), 0.011, 0.008), (uc, 0.004, 0.003)], 4, SATIR_KIRMIZI, [{toe: 1.0}] * 3, V((1, 0, 0)),
             ucu_sivri=uc + yon_p.normalized() * 0.01)
    arka = ayak + V((0, 0.07, -0.005))
    loft([(ayak, 0.011, 0.009), (arka, 0.004, 0.004)], 4, SATIR_KIRMIZI, [{toe: 1.0}] * 2, V((1, 0, 0)), ucu_sivri=arka + V((0, 0.01, 0)))

bacak_yap(1); bacak_yap(-1)

# ---------------------------------------------------------------- Temizlik + normaller + üçgenleme
bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0005)
bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
bmesh.ops.triangulate(bm, faces=bm.faces[:], quad_method='BEAUTY', ngon_method='BEAUTY')

# ---------------------------------------------------------------- UV: her yüzü paletteki hücreye
uvl = bm.loops.layers.uv.verify()
ISIK = V((-0.3, -0.4, 0.85)).normalized()
for f in bm.faces:
    f.smooth = False
    d = f.normal.dot(ISIK)
    ton = 0 if d > 0.5 else 1 if d > 0.1 else 2 if d > -0.35 else 3
    u = (ton + 0.5) * HUCRE / PALET_GEN
    v = 1.0 - (f[KOL] + 0.5) * HUCRE / PALET_YUK
    for l in f.loops:
        l[uvl].uv = (u, v)

me = bpy.data.meshes.new("Storky_v2_Mesh")
bm.to_mesh(me)
bm.free()
ob = bpy.data.objects.new("Storky_v2_Mesh", me)
sc.collection.objects.link(ob)
for ad in DEFORM_SIRASI: ob.vertex_groups.new(name=ad)
me.materials.append(mat)
for p in me.polygons: p.material_index = 0

# ---------------------------------------------------------------- Taban hizası: orijin ayak tabanı, yüksekliği ölç
zs = [v.co.z for v in me.vertices]
print("MODEL z", round(min(zs), 4), round(max(zs), 4), "boy", round(max(zs) - min(zs), 4))
print("MODEL x", round(min(v.co.x for v in me.vertices), 3), round(max(v.co.x for v in me.vertices), 3))
print("MODEL y", round(min(v.co.y for v in me.vertices), 3), round(max(v.co.y for v in me.vertices), 3))
print("MODEL verts", len(me.vertices), "tris", len(me.polygons))
bpy.ops.wm.save_as_mainfile(filepath=BLEND)
