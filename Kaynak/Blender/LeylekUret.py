# Storky · Leylek üretici (ortak leylek gövdesi)
#
# Blender'da çalıştırılır: exec(open(r"...\Kaynak\Blender\LeylekUret.py").read()); uret()
# Bütün adlı leylekler bu betikten, yalnızca OLCU sözlüğü değiştirilerek üretilir.
# Böylece hepsi aynı parça düzenini, kemik adlarını ve animasyonları paylaşır.
# Model +Y'ye bakar, ayakların ortası (0, 0, 0). Ölçüler metre.

import bpy, bmesh, math
from mathutils import Vector, Matrix

# ---------------------------------------------------------------- Palet
# Palet_Karakter: 256 × 256 px, 16 × 16 px hücre; satır 0 en üstte.
PALET = [
    # 0 Tüy (beyaz leylek): koyu → açık
    ["8E8A86", "B3AEA8", "CFCAC2", "E4DFD7", "F4F0E8", "FFFDF8"],
    # 1 Siyah tüy
    ["141416", "1F1F23", "2B2B31", "3A3A42", "4C4C56", "62626E"],
    # 2 Gaga ve bacak (kırmızı-turuncu)
    ["8A2A16", "B23A1E", "CF4A26", "E2602E", "EE7A3C", "F59A5A"],
    # 3 Göz: bebek, iris, göz akı, parıltı
    ["121014", "4A3324", "FAF8F2", "FFFFFF"],
    # 4 Kumaş ve aksesuar: lacivert, lacivert açık, kırmızı, kırmızı açık, altın, altın açık
    ["1E2B55", "2E3F78", "B0242A", "D23A3A", "E8C547", "F4DC7A"],
    # 5 Kundak: koyu krem, krem, açık krem, mavi kurdele, pembe kurdele, beyaz
    ["C9B79A", "E3D5BC", "F5ECDD", "9FC7E8", "F2A8B8", "FFFFFF"],
]
# 6–15. satırlar diğer türlere ayrılmıştır (boş = magenta).

RENK = {
    "tuy": (0, 4), "tuyGolge": (0, 3), "siyah": (1, 1),
    "gaga": (2, 3), "bacak": (2, 2),
    "gozaki": (3, 2), "bebek": (3, 0),
}

def hucre_uv(satir, sutun):
    return ((sutun * 16 + 8) / 256, 1 - (satir * 16 + 8) / 256)

# ---------------------------------------------------------------- Ölçüler
OLCU = dict(
    # Gövde-boyun-baş tek tüp: (y, z, yarı genişlik, yarı derinlik), kuyruktan başa
    govde=[
        (-0.200, 0.470, 0.040, 0.035),
        (-0.150, 0.500, 0.100, 0.085),
        (-0.070, 0.535, 0.130, 0.120),
        ( 0.020, 0.565, 0.135, 0.125),
        ( 0.090, 0.615, 0.110, 0.100),
        ( 0.115, 0.690, 0.060, 0.060),
        ( 0.095, 0.760, 0.044, 0.044),
        ( 0.075, 0.820, 0.040, 0.040),
        ( 0.068, 0.875, 0.048, 0.048),
        ( 0.068, 0.925, 0.082, 0.088),
        ( 0.070, 0.980, 0.090, 0.094),
        ( 0.068, 1.035, 0.072, 0.075),
        ( 0.067, 1.062, 0.040, 0.042),
    ],
    govdeKutupBas=(-0.220, 0.465),
    govdeKutupSon=(0.067, 1.075),
    govdeHalkaAraligi=0.028,
    govdeHalkaNokta=20,
    # Gaga: (y, yarı genişlik, üst yükseklik, alt yükseklik, ağız çizgisi z)
    gaga=[
        (0.130, 0.040, 0.036, 0.026, 0.922),
        (0.185, 0.035, 0.030, 0.022, 0.917),
        (0.240, 0.028, 0.023, 0.018, 0.911),
        (0.295, 0.020, 0.016, 0.013, 0.905),
        (0.335, 0.012, 0.010, 0.008, 0.900),
    ],
    gagaUstUc=(0.372, 0.895),
    gagaAltUc=(0.355, 0.897),
    gagaKok=0.105,
    # Baş ve göz
    basMerkez=(0.0, 0.070, 0.980),
    gozYatay=40.0, gozDikey=15.0, gozUzaklik=0.075, gozYaricap=0.029,
    gozBebekYaricap=0.011, gozKapakAcisi=50.0,
    # Bacak: (x, y, z, yarıçap), kalçadan aşağı
    bacak=[
        (0.060,  0.000, 0.500, 0.030),
        (0.062,  0.005, 0.440, 0.024),
        (0.064,  0.000, 0.405, 0.016),
        (0.064, -0.005, 0.330, 0.0130),
        (0.064, -0.010, 0.255, 0.0120),
        (0.064, -0.012, 0.215, 0.0155),
        (0.064, -0.010, 0.180, 0.0115),
        (0.064, -0.004, 0.115, 0.0105),
        (0.064,  0.000, 0.060, 0.0110),
        (0.064,  0.000, 0.032, 0.0125),
    ],
    bacakTuySiniri=0.425,
    bacakUc=0.018,
    parmakBoy=0.075, parmakArkaBoy=0.030, parmakAci=28.0, parmakYaricap=0.0085,
    # Kanat: istasyonlar (x, ön kenar y, arka kenar y, kalınlık)
    kanat=[
        (0.04, 0.110, -0.020, 0.050),
        (0.11, 0.105, -0.080, 0.045),
        (0.20, 0.100, -0.100, 0.040),
        (0.33, 0.095, -0.095, 0.035),
        (0.46, 0.085, -0.085, 0.030),
        (0.58, 0.070, -0.070, 0.028),
        (0.66, 0.050, -0.050, 0.022),
        (0.74, 0.030, -0.025, 0.016),
    ],
    kanatZ=0.640, kanatDihedral=0.03,
    ikincilSayi=7, ikincilBas=0.12, ikincilSon=0.60, ikincilBoy=0.20, ikincilEn=0.090,
    birincilBoy=[0.24, 0.27, 0.30, 0.32, 0.33, 0.32, 0.29],
    birincilKokBas=(0.60, -0.05), birincilKokSon=(0.73, 0.0),
    birincilAciBas=-70.0, birincilAciSon=5.0, birincilEn=0.060,
    # Kuyruk
    kuyrukKok=(-0.190, 0.480), kuyrukSayi=5, kuyrukAci=14.0, kuyrukBoy=0.12, kuyrukEn=0.050,
)

# ---------------------------------------------------------------- Yardımcılar
class Yapici:
    """bmesh'e parça ekler; her yüze parça adı ve renk yazar."""

    def __init__(self):
        self.bm = bmesh.new()
        self.parca = self.bm.faces.layers.int.new("parca")
        self.renk = self.bm.faces.layers.int.new("renk")
        self.parcaAdlari = []
        self.renkAdlari = list(RENK.keys())

    def _parca_no(self, ad):
        if ad not in self.parcaAdlari:
            self.parcaAdlari.append(ad)
        return self.parcaAdlari.index(ad)

    def yuz(self, vs, parca, renk):
        f = self.bm.faces.new(vs)
        f[self.parca] = self._parca_no(parca)
        f[self.renk] = self.renkAdlari.index(renk)
        return f

    def loft(self, halkalar, parca, renkler, kutupBas=None, kutupSon=None):
        """halkalar: aynı sayıda noktalı kapalı halkalar. renkler: her halka arası için renk adı ya da tek ad."""
        bm = self.bm
        hv = [[bm.verts.new(p) for p in h] for h in halkalar]
        n = len(halkalar[0])
        if isinstance(renkler, str):
            renkler = [renkler] * (len(halkalar) - 1)
        for i in range(len(hv) - 1):
            for j in range(n):
                a, b = hv[i][j], hv[i][(j + 1) % n]
                c, d = hv[i + 1][(j + 1) % n], hv[i + 1][j]
                self.yuz((a, b, c, d), parca, renkler[i])
        if kutupBas is not None:
            k = bm.verts.new(kutupBas)
            for j in range(n):
                self.yuz((hv[0][(j + 1) % n], hv[0][j], k), parca, renkler[0])
        if kutupSon is not None:
            k = bm.verts.new(kutupSon)
            for j in range(n):
                self.yuz((hv[-1][j], hv[-1][(j + 1) % n], k), parca, renkler[-1])
        return hv

    def kure(self, merkez, yaricap, parca, renk, eksen=None, basik=1.0, u=10, v=6):
        m = Matrix.Translation(merkez)
        if eksen is not None:
            m = m @ eksen.to_track_quat('Z', 'Y').to_matrix().to_4x4()
        m = m @ Matrix.Diagonal((1, 1, basik, 1))
        r = bmesh.ops.create_uvsphere(self.bm, u_segments=u, v_segments=v, radius=yaricap, matrix=m)
        no, rn = self._parca_no(parca), self.renkAdlari.index(renk)
        fs = {f for vv in r["verts"] for f in vv.link_faces}
        for f in fs:
            f[self.parca] = no
            f[self.renk] = rn
        return r["verts"]


def catmull(p0, p1, p2, p3, t):
    t2, t3 = t * t, t * t * t
    return 0.5 * ((2 * p1) + (-p0 + p2) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t2 + (-p0 + 3 * p1 - 3 * p2 + p3) * t3)


def spline_ornekle(kontrol, adim=200):
    """kontrol: Vector listesi (herhangi boyut). Uçlar tekrarlanarak Catmull-Rom örneği döner."""
    k = [kontrol[0]] + list(kontrol) + [kontrol[-1]]
    out = []
    for i in range(1, len(k) - 2):
        for s in range(adim):
            out.append(catmull(k[i - 1], k[i], k[i + 1], k[i + 2], s / adim))
    out.append(kontrol[-1])
    return out


def cerceve(T, ref=Vector((1, 0, 0))):
    """T teğetine dik iki eksen: X (yana) ve N."""
    T = T.normalized()
    X = (ref - T * ref.dot(T)).normalized()
    N = T.cross(X).normalized()
    return X, N


def tuy_halkalari(kok, yon, ust, boy, en0, en1, kalin):
    """Dikdörtgen kesitli tüy bloğu: 3 halka (4 nokta) + uç kutbu + kök kutbu."""
    yon = yon.normalized()
    yan = yon.cross(ust).normalized()
    ust = yan.cross(yon).normalized()
    halkalar = []
    for t, en, kal in ((0.0, en0, kalin), (0.5, (en0 + en1) / 2, kalin), (0.85, en1, kalin * 0.8)):
        c = kok + yon * (boy * t)
        halkalar.append([c + yan * (sx * en / 2) + ust * (sz * kal / 2)
                         for sx, sz in ((1, 1), (-1, 1), (-1, -1), (1, -1))])
    return halkalar, kok - yon * (kalin * 0.5), kok + yon * boy


def tup_halkalari(noktalar, yaricaplar, n, ref=Vector((1, 0, 0))):
    halkalar = []
    for i, p in enumerate(noktalar):
        a = noktalar[max(i - 1, 0)]
        b = noktalar[min(i + 1, len(noktalar) - 1)]
        X, N = cerceve(b - a, ref)
        r = yaricaplar[i]
        halkalar.append([p + X * (r * math.cos(2 * math.pi * j / n)) + N * (r * math.sin(2 * math.pi * j / n)) for j in range(n)])
    return halkalar

# ---------------------------------------------------------------- Parçalar
def govde(y, O):
    kon = [Vector(r) for r in O["govde"]]          # (y, z, rx, rd)
    ornek = spline_ornekle(kon)
    # yay uzunluğuna göre eşit aralıklı halkalar
    uz = [0.0]
    for i in range(1, len(ornek)):
        uz.append(uz[-1] + (Vector((0, ornek[i][0], ornek[i][1])) - Vector((0, ornek[i - 1][0], ornek[i - 1][1]))).length)
    sayi = max(4, round(uz[-1] / O["govdeHalkaAraligi"]))
    n = O["govdeHalkaNokta"]
    halkalar = []
    j = 0
    for k in range(sayi + 1):
        hedef = uz[-1] * k / sayi
        while j < len(uz) - 2 and uz[j + 1] < hedef:
            j += 1
        p = ornek[j]
        a, b = ornek[max(j - 25, 0)], ornek[min(j + 25, len(ornek) - 1)]
        T = Vector((0, b[0] - a[0], b[1] - a[1]))
        X, N = cerceve(T)
        c = Vector((0, p[0], p[1]))
        halkalar.append([c + X * (p[2] * math.cos(2 * math.pi * i / n)) + N * (p[3] * math.sin(2 * math.pi * i / n)) for i in range(n)])
    kb, ks = O["govdeKutupBas"], O["govdeKutupSon"]
    y.loft(halkalar, "govde", "tuy", Vector((0, kb[0], kb[1])), Vector((0, ks[0], ks[1])))


def gaga(y, O):
    ust, alt = [], []
    for (gy, w, hu, hd, mz) in O["gaga"]:
        u = [Vector((w * math.cos(math.pi * i / 6), gy, mz + 0.001 + hu * math.sin(math.pi * i / 6))) for i in range(7)]
        u += [Vector((x * w, gy, mz + 0.001)) for x in (-0.5, 0.0, 0.5)]
        a = [Vector((-w * math.cos(math.pi * i / 6), gy, mz - 0.001 - hd * math.sin(math.pi * i / 6))) for i in range(7)]
        a += [Vector((x * w, gy, mz - 0.001)) for x in (0.5, 0.0, -0.5)]
        ust.append(u)
        alt.append(a)
    g0 = O["gaga"][0]
    kok = O["gagaKok"]
    uu, au = O["gagaUstUc"], O["gagaAltUc"]
    y.loft(ust, "gagaUst", "gaga", Vector((0, kok, g0[4] + g0[2] * 0.4)), Vector((0, uu[0], uu[1])))
    y.loft(alt, "gagaAlt", "gaga", Vector((0, kok, g0[4] - g0[3] * 0.4)), Vector((0, au[0], au[1])))


def gozler(y, O):
    hc = Vector(O["basMerkez"])
    ya, da = math.radians(O["gozYatay"]), math.radians(O["gozDikey"])
    for s, ad in ((1, "L"), (-1, "R")):
        d = Vector((s * math.sin(ya) * math.cos(da), math.cos(ya) * math.cos(da), math.sin(da))).normalized()
        gc = hc + d * O["gozUzaklik"]
        r = O["gozYaricap"]
        y.kure(gc, r, "goz" + ad, "gozaki", u=12, v=8)
        pd = (d + Vector((0, 0.8, 0))).normalized()
        y.kure(gc + pd * (r * 0.86), O["gozBebekYaricap"], "goz" + ad, "bebek", eksen=pd, basik=0.45, u=8, v=4)
        # Üst göz kapağı: kubbe, göze göre yukarıda; kapak açısı kadar geriye yatık
        up = (Vector((0, 0, 1)) - d * d.z).normalized()
        lat = up.cross(d).normalized()
        rot = Matrix.Rotation(-math.radians(O["gozKapakAcisi"]), 3, lat)
        rk = r * 1.1
        halkalar = []
        for enlem in (0, 30, 60):
            e = math.radians(enlem)
            h = []
            for i in range(12):
                a = 2 * math.pi * i / 12
                v = d * (math.cos(e) * math.cos(a) * rk) + lat * (math.cos(e) * math.sin(a) * rk) + up * (math.sin(e) * rk)
                h.append(gc + rot @ v)
            halkalar.append(h)
        y.loft(halkalar, "gozKapak" + ad, "tuyGolge", gc + rot @ (up * (-0.002)), gc + rot @ (up * rk))


def bacaklar(y, O):
    for s, ad in ((1, "L"), (-1, "R")):
        pts = [Vector((s * x, yy, z)) for (x, yy, z, r) in O["bacak"]]
        rs = [r for (x, yy, z, r) in O["bacak"]]
        halkalar = tup_halkalari(pts, rs, 8)
        renkler = ["tuy" if (pts[i].z + pts[i + 1].z) / 2 > O["bacakTuySiniri"] else "bacak" for i in range(len(pts) - 1)]
        son = pts[-1]
        # bacağın üst ucu gövdenin içinde kalır
        y.loft(halkalar, "bacak" + ad, renkler, pts[0] + Vector((0, 0, 0.01)), Vector((son.x, son.y, O["bacakUc"])))
        # Ayak tabanı ve parmaklar
        F = Vector((pts[-1].x, 0.0, 0.0))
        y.kure(F + Vector((0, 0, 0.013)), 0.014, "ayak" + ad, "bacak", basik=0.7, u=8, v=4)
        r0 = O["parmakYaricap"]
        for aci, boy in ((-O["parmakAci"], O["parmakBoy"]), (0.0, O["parmakBoy"] * 1.05), (O["parmakAci"], O["parmakBoy"]), (180.0, O["parmakArkaBoy"])):
            a = math.radians(aci) * s
            yon = Vector((math.sin(a), math.cos(a), 0.0))
            kok = F + Vector((0, 0, 0.010)) + yon * 0.006
            uc = F + Vector((0, 0, 0.005)) + yon * boy
            pts2 = [kok.lerp(uc, t) for t in (0.0, 0.4, 0.75)]
            rs2 = [r0, r0 * 0.8, r0 * 0.6]
            h2 = tup_halkalari(pts2, rs2, 6, ref=Vector((0, 0, 1)))
            y.loft(h2, "ayak" + ad, "bacak", kok - yon * 0.004, uc)


def kanatlar(y, O):
    st = O["kanat"]
    for s, ad in ((1, "L"), (-1, "R")):
        def z0(x):
            return O["kanatZ"] + O["kanatDihedral"] * (x - st[0][0])

        def te(x):
            for i in range(len(st) - 1):
                if st[i][0] <= x <= st[i + 1][0]:
                    t = (x - st[i][0]) / (st[i + 1][0] - st[i][0])
                    return st[i][2] + (st[i + 1][2] - st[i][2]) * t
            return st[-1][2]
        halkalar = []
        for (x, le, tr, t) in st:
            c = le - tr
            zc = z0(x)
            prof = [(le, 0.0), (le - 0.15 * c, 0.5 * t), (le - 0.45 * c, 0.45 * t), (le - 0.8 * c, 0.15 * t),
                    (tr, -0.05 * t), (le - 0.8 * c, -0.10 * t), (le - 0.45 * c, -0.25 * t), (le - 0.15 * c, -0.40 * t)]
            h = [Vector((s * x, py, zc + max(abs(pz), 0.003) * (1 if pz >= 0 else -1))) for (py, pz) in prof]
            if s < 0:
                h.reverse()
            halkalar.append(h)
        ic, dis = st[0], st[-1]
        y.loft(halkalar, "kanat" + ad, "tuy",
               Vector((s * (ic[0] - 0.02), (ic[1] + ic[2]) / 2, z0(ic[0]))),
               Vector((s * (dis[0] + 0.02), (dis[1] + dis[2]) / 2, z0(dis[0]))))
        ust = Vector((0, 0, 1))
        # İkincil tüyler (iç kanadın arka kenarı, siyah)
        n = O["ikincilSayi"]
        for i in range(n):
            x = O["ikincilBas"] + (O["ikincilSon"] - O["ikincilBas"]) * i / (n - 1)
            a = math.radians(3.0 * i) * s
            yon = Vector((math.sin(a), -math.cos(a), -0.05))
            kok = Vector((s * x, te(x) + 0.04, z0(x) - 0.002 - 0.0015 * i))
            h, kb, ku = tuy_halkalari(kok, yon, ust, O["ikincilBoy"], O["ikincilEn"], O["ikincilEn"] * 0.82, 0.008)
            y.loft(h, "ikincil" + ad, "siyah", kb, ku)
        # Birincil tüyler (el, siyah parmaklar)
        boylar = O["birincilBoy"]
        n = len(boylar)
        k0, k1 = O["birincilKokBas"], O["birincilKokSon"]
        for i in range(n):
            t = i / (n - 1)
            x = k0[0] + (k1[0] - k0[0]) * t
            yy = k0[1] + (k1[1] - k0[1]) * t
            a = math.radians(O["birincilAciBas"] + (O["birincilAciSon"] - O["birincilAciBas"]) * t)
            yon = Vector((s * math.cos(a), math.sin(a), 0.0))
            kok = Vector((s * x, yy, z0(x) + 0.002 * i))
            h, kb, ku = tuy_halkalari(kok, yon, ust, boylar[i], O["birincilEn"], O["birincilEn"] * 0.7, 0.009)
            y.loft(h, "birincil" + ad, "siyah", kb, ku)


def kuyruk(y, O):
    ky, kz = O["kuyrukKok"]
    n = O["kuyrukSayi"]
    for i in range(n):
        k = i - (n - 1) / 2
        a = math.radians(O["kuyrukAci"] * k)
        yon = Vector((math.sin(a), -math.cos(a), -0.25))
        kok = Vector((0.0, ky, kz + 0.002 * abs(k)))
        h, kb, ku = tuy_halkalari(kok, yon, Vector((0, 0, 1)), O["kuyrukBoy"], O["kuyrukEn"], O["kuyrukEn"] * 0.85, 0.012)
        ad = "kuyruk" if k == 0 else ("kuyrukL" if k > 0 else "kuyrukR")
        y.loft(h, ad, "tuy", kb, ku)

# ---------------------------------------------------------------- Palet dokusu ve materyal
def palet_dokusu(yol=None):
    ad = "Palet_Karakter"
    img = bpy.data.images.get(ad) or bpy.data.images.new(ad, 256, 256, alpha=False)
    px = [1.0, 0.0, 1.0, 1.0] * (256 * 256)
    for sat, satir in enumerate(PALET):
        for sut, hx in enumerate(satir):
            r, g, b = (int(hx[i:i + 2], 16) / 255 for i in (0, 2, 4))
            for yy in range(16):
                py = 255 - (sat * 16 + yy)
                for xx in range(16):
                    i = (py * 256 + sut * 16 + xx) * 4
                    px[i:i + 4] = [r, g, b, 1.0]
    img.pixels[:] = px
    if yol:
        img.filepath_raw = yol
        img.file_format = 'PNG'
        img.save()
    return img


def karakter_materyali(img):
    m = bpy.data.materials.get("Karakter") or bpy.data.materials.new("Karakter")
    m.use_nodes = True
    nt = m.node_tree
    bsdf = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED')
    tex = next((n for n in nt.nodes if n.type == 'TEX_IMAGE'), None) or nt.nodes.new('ShaderNodeTexImage')
    tex.image = img
    tex.interpolation = 'Closest'
    nt.links.new(tex.outputs[0], bsdf.inputs[0])
    bsdf.inputs['Roughness'].default_value = 0.8
    return m

# ---------------------------------------------------------------- Üret
def uret(ad="Storky", O=None, paletYolu=None):
    O = O or OLCU
    y = Yapici()
    govde(y, O)
    gaga(y, O)
    gozler(y, O)
    bacaklar(y, O)
    kanatlar(y, O)
    kuyruk(y, O)
    bm = y.bm
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    # UV: her yüz renginin hücre merkezine
    uv = bm.loops.layers.uv.new("UVMap")
    for f in bm.faces:
        c = hucre_uv(*RENK[y.renkAdlari[f[y.renk]]])
        for l in f.loops:
            l[uv].uv = c
    # yumuşak gölge; 55°'den keskin kenarlar sert
    for f in bm.faces:
        f.smooth = True
    for e in bm.edges:
        if len(e.link_faces) == 2 and e.calc_face_angle(0) > math.radians(55):
            e.smooth = False
    me = bpy.data.meshes.get(ad) or bpy.data.meshes.new(ad)
    bm.to_mesh(me)
    bm.free()
    me["parcaAdlari"] = y.parcaAdlari
    ob = bpy.data.objects.get(ad)
    if ob is None:
        ob = bpy.data.objects.new(ad, me)
        bpy.context.scene.collection.objects.link(ob)
    ob.data = me
    img = palet_dokusu(paletYolu)
    me.materials.clear()
    me.materials.append(karakter_materyali(img))
    ucgen = sum(len(p.vertices) - 2 for p in me.polygons)
    print(ad, "üçgen", ucgen, "vertex", len(me.vertices), "parça", len(y.parcaAdlari))
    return ob
