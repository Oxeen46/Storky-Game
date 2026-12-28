# Storky · Leylek üretici (ortak leylek gövdesi)
#
# Blender'da çalıştırılır: exec(open(r"...\Kaynak\Blender\LeylekUret.py").read()); uret()
# Bütün adlı leylekler bu betikten, yalnızca OLCU sözlüğü değiştirilerek üretilir.
# Böylece hepsi aynı parça düzenini, kemik adlarını ve animasyonları paylaşır.
# Model +Y'ye bakar, ayakların ortası (0, 0, 0). Ölçüler metre.

import bpy, bmesh, math, os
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
# Paletin tamamı (6–15. satırlar: ten, yüz, saç, giysi, hayvan...) PaletUret.py'dedir.

RENK = {
    "tuy": (0, 4), "tuyGolge": (0, 3), "siyah": (1, 1),
    "gaga": (2, 3), "bacak": (2, 2),
    "gozaki": (3, 2), "bebek": (3, 0),
    "agiz": (9, 10), "dil": (4, 3),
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
        (0.04, 0.110, -0.020, 0.070),
        (0.11, 0.105, -0.080, 0.064),
        (0.20, 0.100, -0.100, 0.058),
        (0.33, 0.095, -0.095, 0.052),
        (0.46, 0.085, -0.085, 0.046),
        (0.58, 0.070, -0.070, 0.042),
        (0.66, 0.050, -0.050, 0.034),
        (0.74, 0.030, -0.025, 0.026),
    ],
    kanatZ=0.640, kanatDihedral=0.03,
    ikincilSayi=7, ikincilBas=0.12, ikincilSon=0.60, ikincilBoy=0.20, ikincilEn=0.090, ikincilKalin=0.011,
    birincilBoy=[0.24, 0.27, 0.30, 0.32, 0.33, 0.32, 0.29],
    birincilKokBas=(0.60, -0.05), birincilKokSon=(0.73, 0.0),
    birincilAciBas=-70.0, birincilAciSon=5.0, birincilEn=0.060, birincilKalin=0.020,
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
    # Ağız içi: üst yarısı üst gagaya, alt yarısı alt gagaya bağlıdır; gaga açılınca gerilip arkadaki boşluğu kapatır
    ic = []
    for (gy, w, hu, hd, mz) in (g0, gaga_kesit(O, g0[0] + 0.044)):
        x = 0.92 * w
        ic.append([Vector((-x, gy, mz + 0.35 * hu)), Vector((x, gy, mz + 0.35 * hu)), Vector((x * 0.8, gy, mz - 0.45 * hd)), Vector((-x * 0.8, gy, mz - 0.45 * hd))])
    y.loft(ic, "agiz", "agiz", (ic[0][0] + ic[0][2]) / 2, (ic[1][0] + ic[1][2]) / 2)
    # Dil: alt gaganın üstünde yatar, kapalıyken üst gaganın içinde kalır
    dil = []
    for t, k in ((0.0, 0.62), (0.3, 0.60), (0.62, 0.50), (0.86, 0.30)):
        gy, w, hu, hd, mz = gaga_kesit(O, g0[0] + 0.012 + t * (O["gaga"][-2][0] - g0[0]))
        dil.append([Vector((k * w * math.cos(2 * math.pi * i / 8), gy, mz + 0.001 + 0.16 * hu * math.sin(2 * math.pi * i / 8))) for i in range(8)])
    ort = lambda h: sum(h, Vector()) / len(h)
    y.loft(dil, "dil", "dil", ort(dil[0]), ort(dil[-1]) + Vector((0, 0.006, 0)))


def gaga_kesit(O, gy):
    """Gaganın verilen y'deki kesiti (ara değer)."""
    g = O["gaga"]
    for a, b in zip(g, g[1:]):
        if gy <= b[0]:
            t = (gy - a[0]) / (b[0] - a[0])
            return tuple(p + (q - p) * t for p, q in zip(a, b))
    return g[-1]


def gozler(y, O):
    hc = Vector(O["basMerkez"])
    ya, da = math.radians(O["gozYatay"]), math.radians(O["gozDikey"])
    for s, ad in ((1, "R"), (-1, "L")):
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
    for s, ad in ((1, "R"), (-1, "L")):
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
    for s, ad in ((1, "R"), (-1, "L")):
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
            prof = [(le, 0.0), (le - 0.15 * c, 0.5 * t), (le - 0.45 * c, 0.45 * t), (le - 0.8 * c, 0.25 * t),
                    (tr, -0.02 * t), (le - 0.8 * c, -0.18 * t), (le - 0.45 * c, -0.25 * t), (le - 0.15 * c, -0.40 * t)]
            h = [Vector((s * x, py, zc + max(abs(pz), 0.003) * (1 if pz >= 0 else -1))) for (py, pz) in prof]
            if s < 0:
                h.reverse()
            halkalar.append(h)
        ic, dis = st[0], st[-1]
        y.loft(halkalar, "kanat" + ad, "tuy",
               Vector((s * (ic[0] - 0.02), (ic[1] + ic[2]) / 2, z0(ic[0]))),
               Vector((s * (dis[0] + 0.02), (dis[1] + dis[2]) / 2, z0(dis[0]))))
        ust = Vector((0, 0, 1))
        # İkincil tüyler: iç kanadın arka kenarında tek siyah şerit; arka kenarı zikzak (tüy uçları).
        # Kanatla birlikte katlanır; ayrı kemik gerekmez.
        n = O["ikincilSayi"] * 2 + 1
        halk = []
        for i in range(n):
            x = O["ikincilBas"] + (O["ikincilSon"] - O["ikincilBas"]) * i / (n - 1)
            on = te(x) + 0.03
            boy = O["ikincilBoy"] * (1.0 if i % 2 else 0.78)
            zc = z0(x) - 0.003
            h = [Vector((s * x, on, zc + O["ikincilKalin"])), Vector((s * x, on - boy, zc + O["ikincilKalin"] * 0.5)),
                 Vector((s * x, on - boy, zc - O["ikincilKalin"] * 0.5)), Vector((s * x, on, zc - O["ikincilKalin"]))]
            if s < 0:
                h.reverse()
            halk.append(h)
        x0, x1 = O["ikincilBas"], O["ikincilSon"]
        y.loft(halk, "ikincil" + ad, "siyah",
               Vector((s * (x0 - 0.01), te(x0) - 0.04, z0(x0) - 0.003)),
               Vector((s * (x1 + 0.01), te(x1) - 0.04, z0(x1) - 0.003)))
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
            h, kb, ku = tuy_halkalari(kok, yon, ust, boylar[i], O["birincilEn"], O["birincilEn"] * 0.7, O["birincilKalin"])
            y.loft(h, "birincil" + str(i) + ad, "siyah", kb, ku)


def kuyruk(y, O):
    ky, kz = O["kuyrukKok"]
    n = O["kuyrukSayi"]
    for i in range(n):
        k = i - (n - 1) / 2
        a = math.radians(O["kuyrukAci"] * k)
        yon = Vector((math.sin(a), -math.cos(a), -0.25))
        kok = Vector((0.0, ky, kz + 0.002 * abs(k)))
        h, kb, ku = tuy_halkalari(kok, yon, Vector((0, 0, 1)), O["kuyrukBoy"], O["kuyrukEn"], O["kuyrukEn"] * 0.85, 0.012)
        ad = "kuyruk" if k == 0 else ("kuyrukR" if k > 0 else "kuyrukL")
        y.loft(h, ad, "tuy", kb, ku)

# ---------------------------------------------------------------- Palet dokusu ve materyal
def palet_dokusu(yol=None):
    # Dokunun tek kaynağı PaletUret.py. Dosya varsa yalnızca yüklenir; üzerine yazılmaz
    # (yoksa genişletilmiş palet bu betiğin 6 satırıyla ezilir).
    ad = "Palet_Karakter"
    if yol and os.path.exists(yol):
        img = bpy.data.images.get(ad)
        if img is None:
            img = bpy.data.images.load(yol, check_existing=True)
            img.name = ad
        else:
            img.filepath = yol
            img.reload()
        return img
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

# ---------------------------------------------------------------- İskelet
# Bütün leylekler aynı kemik adlarını ve hiyerarşiyi kullanır; konumlar ölçülerden türetilir.
# Karakter +Y'ye bakar; sağı +X'tir (_R), solu −X (_L).
ISKELET_ADI = "Iskelet"

# Kanat katlı poz (yerde): sağ kanat için XYZ Euler derece; sol kanatta Y ve Z işaret değiştirir.
# Oturum 17'de hedef yöne arama ile bulundu; animasyonlarda başlangıç pozu olarak kullanılır.
KATLI_KANAT = {
    "UstKol": (0, -90, -80),
    "OnKol": (0, 0, 170),
    "El": (0, 0, -150),
    "UcTuylerIc": (0, 0, 60),
    "UcTuylerDis": (0, 0, -20),
}


def katli_kanat_pozu(ia):
    for ad, (x, yy, z) in KATLI_KANAT.items():
        for s, k in (("R", 1), ("L", -1)):
            pb = ia.pose.bones[ad + "_" + s]
            pb.rotation_mode = 'XYZ'
            pb.rotation_euler = (math.radians(x), math.radians(yy * k), math.radians(z * k))


def kanat_z(O, x):
    st = O["kanat"]
    return O["kanatZ"] + O["kanatDihedral"] * (x - st[0][0])


def kanat_arka(O, x):
    st = O["kanat"]
    for i in range(len(st) - 1):
        if st[i][0] <= x <= st[i + 1][0]:
            t = (x - st[i][0]) / (st[i + 1][0] - st[i][0])
            return st[i][2] + (st[i + 1][2] - st[i][2]) * t
    return st[-1][2]


def goz_konumu(O, s):
    hc = Vector(O["basMerkez"])
    ya, da = math.radians(O["gozYatay"]), math.radians(O["gozDikey"])
    d = Vector((s * math.sin(ya) * math.cos(da), math.cos(ya) * math.cos(da), math.sin(da))).normalized()
    return hc + d * O["gozUzaklik"], d


def kemik_listesi(O):
    """(ad, baş, kuyruk, ebeveyn, deform) listesi."""
    def V(y, z, x=0.0):
        return Vector((x, y, z))
    g, ks = O["govde"], O["govdeKutupSon"]
    K = [("Kok", V(0, 0), V(0.12, 0), None, False)]
    # Gövde, boyun, baş
    zincir = ["Kalca", "Omurga1", "Omurga2", "Boyun1", "Boyun2", "Boyun3"]
    for i, ad in enumerate(zincir):
        K.append((ad, V(g[i + 2][0], g[i + 2][1]), V(g[i + 3][0], g[i + 3][1]), "Kok" if i == 0 else zincir[i - 1], True))
    K.append(("Bas", V(g[8][0], g[8][1]), V(ks[0], ks[1]), "Boyun3", True))
    # Gaga
    g0, uu, au = O["gaga"][0], O["gagaUstUc"], O["gagaAltUc"]
    K.append(("GagaUst", V(O["gagaKok"], g0[4] + 0.004), V(uu[0], uu[1]), "Bas", True))
    K.append(("GagaAlt", V(O["gagaKok"], g0[4] - 0.004), V(au[0], au[1]), "Bas", True))
    # Göz kapakları
    for s, ad in ((1, "R"), (-1, "L")):
        gc, d = goz_konumu(O, s)
        K.append(("GozKapagi_" + ad, gc, gc + d * 0.03, "Bas", True))
    # Kuyruk
    ky, kz = O["kuyrukKok"]
    K.append(("Kuyruk", V(ky + 0.03, kz + 0.005), V(ky - 0.07, kz - 0.015), "Kalca", True))
    a = math.radians(O["kuyrukAci"] * 1.5)
    for s, ad in ((1, "R"), (-1, "L")):
        yon = Vector((s * math.sin(a), -math.cos(a), -0.25)).normalized()
        K.append(("Kuyruk_" + ad, V(ky, kz), V(ky, kz) + yon * O["kuyrukBoy"] * 0.8, "Kuyruk", True))
    # Bacaklar
    for s, ad in ((1, "R"), (-1, "L")):
        p = [Vector((s * x, yy, z)) for (x, yy, z, r) in O["bacak"]]
        x = p[-1].x
        K.append(("Uyluk_" + ad, p[0], p[2], "Kalca", True))
        K.append(("Incik_" + ad, p[2], p[5], "Uyluk_" + ad, True))
        K.append(("Tarsus_" + ad, p[5], Vector((x, 0.0, 0.022)), "Incik_" + ad, True))
        K.append(("Parmak_" + ad, Vector((x, 0.0, 0.012)), Vector((x, O["parmakBoy"], 0.006)), "Tarsus_" + ad, True))
    # Kanatlar
    st = O["kanat"]
    for s, ad in ((1, "R"), (-1, "L")):
        def J(i):
            return Vector((s * st[i][0], st[i][1] - 0.03, kanat_z(O, st[i][0])))
        K.append(("Omuz_" + ad, Vector((s * 0.02, st[1][1] - 0.03, kanat_z(O, st[0][0]) - 0.01)), J(1), "Omurga2", True))
        K.append(("UstKol_" + ad, J(1), J(3), "Omuz_" + ad, True))
        K.append(("OnKol_" + ad, J(3), J(5), "UstKol_" + ad, True))
        K.append(("El_" + ad, J(5), J(7), "OnKol_" + ad, True))
        # Uç tüyler iki kemik: iç ve dış; aradaki tüyler ikisi arasında paylaşılır (yelpaze açılır, kapanır)
        k0, k1 = O["birincilKokBas"], O["birincilKokSon"]
        for kad, kok, aci, boy in (("UcTuylerIc_", k0, O["birincilAciBas"], O["birincilBoy"][0]),
                                   ("UcTuylerDis_", k1, O["birincilAciSon"], O["birincilBoy"][-1])):
            a = math.radians(aci)
            bas = Vector((s * kok[0], kok[1], kanat_z(O, kok[0])))
            K.append((kad + ad, bas, bas + Vector((s * math.cos(a), math.sin(a), 0)) * boy * 0.8, "El_" + ad, True))
    # Bağlantı noktaları (şapka ve altın tüy; kundak)
    K.append(("Soket_Bas", V(ks[0], ks[1] - 0.005), V(ks[0], ks[1] + 0.05), "Bas", False))
    gy = (O["gagaKok"] + uu[0]) / 2 + 0.03
    K.append(("Soket_Gaga", V(gy, g0[4] - 0.01), V(gy, g0[4] - 0.06), "GagaUst", False))
    return K


def iskelet_kur(ob, O):
    eski = bpy.data.objects.get(ISKELET_ADI)
    if eski:
        ad = eski.data
        bpy.data.objects.remove(eski, do_unlink=True)
        bpy.data.armatures.remove(ad)
    arm = bpy.data.armatures.new(ISKELET_ADI)
    ia = bpy.data.objects.new(ISKELET_ADI, arm)
    bpy.context.scene.collection.objects.link(ia)
    arm.display_type = 'STICK'
    ia.show_in_front = True
    onceki = bpy.context.view_layer.objects.active
    for o in bpy.context.selected_objects:
        o.select_set(False)
    bpy.context.view_layer.objects.active = ia
    bpy.ops.object.mode_set(mode='EDIT')
    for (ad, bas, kuy, ebe, deform) in kemik_listesi(O):
        eb = arm.edit_bones.new(ad)
        eb.head, eb.tail = bas, kuy
        eb.use_deform = deform
        yon = (kuy - bas).normalized()
        eb.align_roll(Vector((0, 1, 0)) if abs(yon.z) > 0.7 else Vector((0, 0, 1)))
        if ebe:
            eb.parent = arm.edit_bones[ebe]
            eb.use_connect = (eb.parent.tail - bas).length < 1e-4
    bpy.ops.object.mode_set(mode='OBJECT')
    ob.parent = ia
    ob.modifiers.clear()
    m = ob.modifiers.new("Iskelet", 'ARMATURE')
    m.object = ia
    agirlik_ver(ob, ia, O)
    if onceki:
        bpy.context.view_layer.objects.active = onceki
    return ia


def agirlik_ver(ob, ia, O):
    """Ağırlıklar parçaya göre: tüpler kemik segmentlerine uzaklıkla yumuşak, sert parçalar tek kemiğe."""
    from mathutils.geometry import intersect_point_line
    me = ob.data
    adlar = list(me["parcaAdlari"])
    pa = me.attributes["parca"].data
    parca = [None] * len(me.vertices)
    for p in me.polygons:
        for vi in p.vertices:
            parca[vi] = adlar[pa[p.index].value]
    kem = {b.name: (b.head_local.copy(), b.tail_local.copy()) for b in ia.data.bones}
    ob.vertex_groups.clear()
    gruplar = {b.name: ob.vertex_groups.new(name=b.name) for b in ia.data.bones if b.use_deform}

    def uzaklik(p, ad):
        a, b = kem[ad]
        c, t = intersect_point_line(p, a, b)
        t = min(max(t, 0.0), 1.0)
        return (p - a.lerp(b, t)).length

    def yumusak(p, adlar_, en_cok=3):
        w = sorted(((1.0 / (uzaklik(p, a) + 0.005) ** 4, a) for a in adlar_), reverse=True)[:en_cok]
        top = sum(x for x, _ in w)
        return [(a, x / top) for x, a in w if x / top > 0.02]

    omurga = ["Kalca", "Omurga1", "Omurga2", "Boyun1", "Boyun2", "Boyun3", "Bas"]
    for v in me.vertices:
        p, pr = v.co, parca[v.index]
        if pr is None:
            continue
        yan = pr[-1] if pr[-1] in "RL" and pr not in ("kuyruk",) else ""
        if pr == "govde":
            ws = yumusak(p, omurga)
        elif pr in ("gagaUst", "gagaAlt"):
            ws = [("GagaUst" if pr == "gagaUst" else "GagaAlt", 1.0)]
        elif pr == "agiz":
            ws = [("GagaUst" if p.z > gaga_kesit(O, p.y)[4] else "GagaAlt", 1.0)]
        elif pr == "dil":
            ws = [("GagaAlt", 1.0)]
        elif pr.startswith("gozKapak"):
            ws = [("GozKapagi_" + yan, 1.0)]
        elif pr.startswith("goz"):
            ws = [("Bas", 1.0)]
        elif pr.startswith("bacak"):
            ws = yumusak(p, ["Uyluk_" + yan, "Incik_" + yan, "Tarsus_" + yan], 2)
        elif pr.startswith("ayak"):
            yatay = Vector((p.x - kem["Tarsus_" + yan][1].x, p.y, 0)).length
            ws = [("Parmak_" + yan, 1.0)] if yatay > 0.016 else [("Tarsus_" + yan, 1.0)]
        elif pr.startswith("kanat"):
            ws = yumusak(p, ["Omuz_" + yan, "UstKol_" + yan, "OnKol_" + yan, "El_" + yan])
        elif pr.startswith("ikincil"):
            # şerit, aynı x'teki kanat arka kenarını izler
            q = Vector((p.x, kanat_arka(O, abs(p.x)), kanat_z(O, abs(p.x))))
            ws = yumusak(q, ["Omuz_" + yan, "UstKol_" + yan, "OnKol_" + yan, "El_" + yan])
        elif pr.startswith("birincil"):
            t = int(pr[len("birincil"):-1]) / (len(O["birincilBoy"]) - 1)
            ws = [(a, x) for a, x in (("UcTuylerIc_" + yan, 1 - t), ("UcTuylerDis_" + yan, t)) if x > 0.001]
        elif pr == "kuyruk":
            ws = [("Kuyruk", 1.0)]
        elif pr.startswith("kuyruk"):
            ws = [("Kuyruk_" + pr[-1], 1.0)]
        else:
            ws = [("Kalca", 1.0)]
        for a, x in ws:
            gruplar[a].add([v.index], x, 'REPLACE')

# ---------------------------------------------------------------- Eşyalar (şapka, altın tüy, kundak)
# Her biri ayrı nesnedir ve tek kemiğe tam bağlıdır; Unity'de görünürlüğü açılıp kapatılır.
def _esya_bitir(y, ad, kemik, ia):
    bm = y.bm
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    uv = bm.loops.layers.uv.new("UVMap")
    for f in bm.faces:
        c = hucre_uv(*RENK_ESYA[y.renkAdlari[f[y.renk]]])
        for l in f.loops:
            l[uv].uv = c
        f.smooth = True
    for e in bm.edges:
        if len(e.link_faces) == 2 and e.calc_face_angle(0) > math.radians(55):
            e.smooth = False
    me = bpy.data.meshes.get(ad) or bpy.data.meshes.new(ad)
    bm.to_mesh(me)
    bm.free()
    ob = bpy.data.objects.get(ad) or bpy.data.objects.new(ad, me)
    if ob.name not in bpy.context.scene.collection.objects:
        bpy.context.scene.collection.objects.link(ob)
    ob.data = me
    me.materials.clear()
    me.materials.append(bpy.data.materials["Karakter"])
    ob.parent = ia
    ob.modifiers.clear()
    m = ob.modifiers.new("Iskelet", 'ARMATURE')
    m.object = ia
    ob.vertex_groups.clear()
    ob.vertex_groups.new(name=kemik).add(list(range(len(me.vertices))), 1.0, 'REPLACE')
    print(ad, "üçgen", sum(len(p.vertices) - 2 for p in me.polygons))
    return ob


RENK_ESYA = {"vizor": (1, 1), "vizorKenar": (1, 3), "lacivert": (4, 0), "lacivertAcik": (4, 1), "kirmizi": (4, 2), "altin": (4, 4), "altinAcik": (4, 5),
             "kundak": (5, 1), "kundakKoyu": (5, 0), "kurdele": (5, 3)}


def _yapici_esya():
    y = Yapici()
    y.renkAdlari = list(RENK_ESYA.keys())
    return y


def ince_boru(y, noktalar, r, parca, renk, n=6):
    """Noktalar boyunca ince boru (şerit, ip, biye)."""
    halkalar = []
    for i, p in enumerate(noktalar):
        t = (noktalar[min(i + 1, len(noktalar) - 1)] - noktalar[max(i - 1, 0)]).normalized()
        a = t.cross(Vector((0, 0, 1)))
        a = a.normalized() if a.length > 0.05 else Vector((1, 0, 0))
        b = t.cross(a)
        halkalar.append([p + a * (r * math.cos(2 * math.pi * k / n)) + b * (r * math.sin(2 * math.pi * k / n)) for k in range(n)])
    y.loft(halkalar, parca, renk, noktalar[0], noktalar[-1])


def sapka(O, ia):
    """Şirket kasketi: kırmızı bant, kabarık ve önü kalkık tepe, parlak siper, altın kordon ve kanatlı leylek rozeti."""
    ks = O["govdeKutupSon"]
    taban = Vector((0, ks[0] - 0.004, ks[1] - 0.027))
    egim = Matrix.Rotation(math.radians(4), 3, 'X')
    y = _yapici_esya()
    n = 28
    def p(x, yy, z):
        return taban + egim @ Vector((x, yy, z))
    # tepe öne doğru yükselir; dikiş yerlerinde kumaş hafif çöker
    def halka(z, r, kalk=0.0, dikis=0.0):
        h = []
        for i in range(n):
            a = 2 * math.pi * i / n
            k = r * (1 - dikis * (i % 7 == 0))
            h.append(p(k * math.cos(a), k * 1.07 * math.sin(a), z + kalk * max(math.sin(a), -0.35)))
        return h
    # bant ve biyeleri
    y.loft([halka(-0.002, 0.0705), halka(0.000, 0.0730), halka(0.019, 0.0735), halka(0.021, 0.0715)], "sapka", ["kirmizi", "kirmizi", "kirmizi"],
           p(0, 0, -0.004), p(0, 0, 0.021))
    for z, r, renk in ((0.0015, 0.0735, "altin"), (0.0205, 0.0738, "altin")):
        h = halka(z, r)
        ince_boru(y, h + h[:1], 0.0016, "sapka", renk, 5)
    # tepe: banttan taşar, kenarında biye, üstü ortaya doğru çöker
    y.loft([halka(0.018, 0.0700), halka(0.027, 0.0780, 0.003), halka(0.040, 0.0900, 0.008, 0.012), halka(0.050, 0.0945, 0.013, 0.018),
            halka(0.057, 0.0915, 0.016, 0.015), halka(0.060, 0.0760, 0.015, 0.02), halka(0.0585, 0.0480, 0.010, 0.02)], "sapka",
           ["lacivert", "lacivert", "lacivert", "lacivertAcik", "lacivertAcik", "lacivertAcik"], p(0, 0, 0.018), p(0, 0.002, 0.058))
    h = halka(0.0535, 0.0945, 0.0145)
    ince_boru(y, h + h[:1], 0.0018, "sapka", "kirmizi", 5)
    y.kure(p(0, 0.002, 0.060), 0.0075, "sapka", "lacivert", basik=0.6, u=10, v=6)
    # siper: öne doğru kıvrılan kalın yay, kenarı açık renkli
    m = 14
    def siper(t, ust):
        h = []
        for i in range(m + 1):
            a = math.pi * (0.07 + 0.86 * i / m)
            o = math.sin(a) ** 0.8
            r = 0.0715 + 0.052 * t * o
            yan = abs(math.cos(a))
            h.append(p(r * math.cos(a), r * 1.07 * math.sin(a), 0.004 - (0.010 * t + 0.016 * t * t) * o - 0.012 * t * yan * yan + (0.0045 if ust else 0.0)))
        return h
    ts = (0.0, 0.35, 0.7, 1.0)
    bm = y.bm
    us, al = [[bm.verts.new(v) for v in siper(t, True)] for t in ts], [[bm.verts.new(v) for v in siper(t, False)] for t in ts]
    for k in range(len(ts) - 1):
        for i in range(m):
            y.yuz((us[k][i], us[k + 1][i], us[k + 1][i + 1], us[k][i + 1]), "sapka", "vizor")
            y.yuz((al[k][i], al[k][i + 1], al[k + 1][i + 1], al[k + 1][i]), "sapka", "vizorKenar")
        for i, ters in ((0, False), (m, True)):
            d = (us[k][i], al[k][i], al[k + 1][i], us[k + 1][i])
            y.yuz(d[::-1] if ters else d, "sapka", "vizor")
    for i in range(m):
        y.yuz((us[-1][i], al[-1][i], al[-1][i + 1], us[-1][i + 1]), "sapka", "vizor")
        y.yuz((us[0][i], us[0][i + 1], al[0][i + 1], al[0][i]), "sapka", "vizor")
    kenar = [(a + b) / 2 for a, b in zip(siper(1.0, True), siper(1.0, False))]
    ince_boru(y, kenar, 0.0030, "sapka", "vizorKenar", 6)
    # altın kordon ve yan düğmeler
    kordon = []
    for i in range(17):
        a = math.pi * (0.03 + 0.94 * i / 16)
        kordon.append(p(0.0775 * math.cos(a), 0.0775 * 1.07 * math.sin(a), 0.0085 - 0.003 * math.sin(a)))
    ince_boru(y, kordon, 0.0030, "sapka", "altin", 6)
    for s in (1, -1):
        y.kure(p(s * 0.0775, 0.006, 0.0095), 0.0062, "sapka", "altinAcik", eksen=egim @ Vector((s, 0, 0)), basik=0.55, u=10, v=6)
    # rozet: madalyon, iki kanat, ortasında kundak taşıyan leyleğin gagası
    on = egim @ Vector((0, 0.93, 0.36)).normalized()
    yukari = (egim @ Vector((0, 0, 1)) - on * on.dot(egim @ Vector((0, 0, 1)))).normalized()
    c = p(0, 0.0945, 0.0385)
    X = Vector((1, 0, 0))
    def levha(kose, kalin, renk, geri=0.004):
        on_h = [c + X * a + yukari * b + on * kalin for a, b in kose]
        ar_h = [c + X * a + yukari * b - on * geri for a, b in kose]
        o = sum((Vector(k).to_3d() for k in kose), Vector()) / len(kose)
        y.loft([ar_h, on_h], "sapka", renk, c + X * o.x + yukari * o.y - on * geri, c + X * o.x + yukari * o.y + on * (kalin + 0.0012))
    daire = lambda r: [(r * math.cos(2 * math.pi * i / 14), r * math.sin(2 * math.pi * i / 14)) for i in range(14)]
    for s in (1, -1):
        for k, (boy, kalk) in enumerate(((0.036, 0.011), (0.031, 0.003), (0.024, -0.004))):
            kose = [(s * 0.008, 0.006 - 0.005 * k), (s * boy * 0.7, 0.005 + kalk - 0.001 * k), (s * boy, kalk + 0.001), (s * boy * 0.72, kalk - 0.004), (s * 0.008, -0.001 - 0.005 * k)]
            levha(kose, 0.0032 - 0.0007 * k, "altinAcik" if k == 0 else "altin", geri=0.010)
    levha(daire(0.0140), 0.0050, "altin")
    levha(daire(0.0108), 0.0066, "lacivert")
    levha([(-0.0045, 0.0065), (0.0010, 0.0075), (0.0035, 0.0045), (0.0030, 0.0010), (-0.0010, -0.0060), (-0.0050, -0.0040)], 0.0082, "kundak")
    levha([(0.0030, 0.0050), (0.0095, 0.0010), (0.0030, 0.0022)], 0.0086, "kirmizi")
    return _esya_bitir(y, "Sapka", "Bas", ia)


def altin_tuy(O, ia):
    """Finalde şapkanın sağ yanına takılan altın tüy."""
    ks = O["govdeKutupSon"]
    kok = Vector((0.062, ks[0] - 0.02, ks[1] - 0.012))
    y = _yapici_esya()
    yon = Vector((0.25, -0.55, 1.0)).normalized()
    ust = Vector((1, 0, 0))
    halkalar = []
    for t, en in ((0.0, 0.006), (0.3, 0.028), (0.7, 0.026), (0.92, 0.012)):
        c = kok + yon * (0.13 * t) + Vector((0, -0.025 * t * t, 0))
        yan = yon.cross(ust).normalized()
        halkalar.append([c + yan * en, c + ust * 0.003, c - yan * en, c - ust * 0.003])
    y.loft(halkalar, "tuy", ["altin", "altinAcik", "altin"], kok - yon * 0.01, kok + yon * 0.14 + Vector((0, -0.03, 0)))
    return _esya_bitir(y, "AltinTuy", "Bas", ia)


def kundak(O, ia):
    """Kundak (bohça): gagadaki düğümden sarkan krem bez; yüz görünmez. Kökü gaga bağlantı noktası."""
    g0 = O["gaga"][0]
    gy = (O["gagaKok"] + O["gagaUstUc"][0]) / 2 + 0.03
    dugum = Vector((0, gy, g0[4] - 0.004))
    y = _yapici_esya()
    n = 12
    profil = [(-0.015, 0.016, "kundakKoyu"), (-0.050, 0.020, "kurdele"), (-0.070, 0.050, "kundak"), (-0.110, 0.095, "kundak"),
              (-0.170, 0.118, "kundak"), (-0.230, 0.115, "kundak"), (-0.280, 0.090, "kundak"), (-0.315, 0.050, "kundak")]
    halkalar, renkler = [], []
    for z, r, renk in profil:
        halkalar.append([dugum + Vector((r * 0.9 * math.cos(2 * math.pi * i / n), r * 1.15 * math.sin(2 * math.pi * i / n), z)) for i in range(n)])
        renkler.append(renk)
    y.loft(halkalar, "kundak", renkler[1:], dugum + Vector((0, 0, 0.005)), dugum + Vector((0, 0, -0.33)))
    # düğüm kulakları: iki küçük bez ucu
    for s in (1, -1):
        y.kure(dugum + Vector((s * 0.022, 0.0, -0.002)), 0.014, "kundak", "kundakKoyu", basik=0.6, u=6, v=4)
    return _esya_bitir(y, "Kundak", "GagaUst", ia)


def esyalari_uret(O=None):
    O = O or OLCU
    ia = bpy.data.objects[ISKELET_ADI]
    return [sapka(O, ia), altin_tuy(O, ia), kundak(O, ia)]

# ---------------------------------------------------------------- Üret
def uret(ad="Storky", O=None, paletYolu=None, iskelet=True):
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
    if iskelet:
        ia = iskelet_kur(ob, O)
        print("kemik", len(ia.data.bones), "deform", sum(1 for b in ia.data.bones if b.use_deform))
    ucgen = sum(len(p.vertices) - 2 for p in me.polygons)
    print(ad, "üçgen", ucgen, "vertex", len(me.vertices), "parça", len(y.parcaAdlari))
    return ob
