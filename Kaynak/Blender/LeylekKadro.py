# Storky · Adlı leylekler (Omar, Simoné, Janice, müfettiş, rakip kurye, işçiler, Percy)
#
# Blender'da arka planda çalıştırılır (Kaynak/Blender klasöründen):
#   blender -b --factory-startup --python LeylekKadro.py -- uret Omar01 Simone01 ...   (ad yazılmazsa hepsi)
#   blender -b Storky.blend --python LeylekKadro.py -- klipler [suzulme ...]  (hikâye kliplerini Storky.blend'e ekler, ortak FBX'i yazar)
#   blender -b --factory-startup --python LeylekKadro.py -- ekklip  (EK_KLIPLER'i LeylekEk_Animasyonlar.fbx'e yazar)
# Gövde, iskelet ve ağırlıklar LeylekUret.py'den gelir. Percy dışındakiler Storky'nin ölçüsünü aynen kullanır ve
# Leylek_Animasyonlar.fbx'i paylaşır. Percy'nin ölçüsü farklıdır; klipleri Percy_Animasyonlar.fbx'tedir.
# Aksesuarlar gövde yüzeyine ışın atılarak oturtulur (havada kalmaz) ve gövdeyle tek mesh'te birleşir.

import bpy, bmesh, math, os, sys
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree
from mathutils.kdtree import KDTree

KLASOR = os.path.dirname(os.path.abspath(__file__))
# Kadro .blend'leri repoya girmez (Documents/Others/Storky-Others/KaynakBlend)
BLEND_KLASORU = os.path.normpath(os.path.join(KLASOR, "../../../../Others/Storky-Others/KaynakBlend"))
KARAKTERLER = os.path.normpath(os.path.join(KLASOR, "../../UnityProject/Assets/_Game/Models/Karakterler"))
PALET_YOLU = os.path.normpath(os.path.join(KLASOR, "../../UnityProject/Assets/_Game/Textures/Palet_Karakter.png"))


def _betik(ad, alan):
    exec(compile(open(os.path.join(KLASOR, ad), encoding="utf-8").read(), ad, "exec"), alan)


# İki betikte de govde ve kuyruk adı var: animasyonunkiler burada, model üretimi kendi alanında (_m) kalır
_betik("LeylekUret.py", globals())
_betik("LeylekAnimasyon.py", globals())
_m = {}
_betik("LeylekUret.py", _m)

# ---------------------------------------------------------------- Renkler (Palet_Karakter: satır, sütun)
RENK_ESYA.update({
    "siyah": (1, 1), "siyahAcik": (1, 3), "bordo": (9, 10), "kirmiziKoyu": (4, 2), "kirmiziAcik": (4, 3),
    "altinK": (11, 12), "altinKA": (11, 13), "baret": (11, 10), "baretKoyu": (4, 4), "turuncu": (9, 1), "turuncuKoyu": (14, 2),
    "isTuruncu": (11, 11), "kizil": (8, 9), "kizilKoyu": (8, 8), "kizilAcik": (8, 10),
    "beyaz": (9, 15), "beyazGolge": (10, 15),
    "mavi": (9, 6), "lacivert": (9, 7), "acikMavi": (10, 6), "kirmizi": (9, 0), "sari": (9, 2), "yesil": (9, 3), "yesilKoyu": (13, 7),
    "hasir": (11, 7), "hasirKoyu": (12, 2), "kahve": (9, 11), "deri": (11, 5), "deriKoyu": (11, 4),
    # Edna ve Alder (kreş görevlisi ve emekli kurye)
    "sal": (10, 9), "salKoyu": (9, 9), "onlukBeyaz": (9, 15), "onlukGolge": (13, 1), "onlukMavi": (10, 6), "goz": (10, 8),
    "solukMavi": (13, 10), "solukKoyu": (11, 1), "solukKum": (12, 14), "solukKahve": (11, 8), "solukHaki": (10, 4), "ak": (8, 13), "akGolge": (8, 12),
})

# ---------------------------------------------------------------- Yüzey ve biçim yardımcıları
class Yuzey:
    """Gövde yüzeyine ışınla oturtma."""

    def __init__(self, ob, O, parcalar=("govde",)):
        self.O = O
        me = ob.data
        adlar = list(me["parcaAdlari"])
        pa = me.attributes["parca"].data
        secili = [tuple(p.vertices) for p in me.polygons if adlar[pa[p.index].value] in parcalar]
        self.agac = BVHTree.FromPolygons([v.co.copy() for v in me.vertices], secili)
        self.eksen = spline_ornekle([Vector(r) for r in O["govde"]])

    def merkez(self, z):
        """Boyun ve başta, verilen yükseklikteki eksen noktası."""
        e = min((r for r in self.eksen if r[0] > self.O["govde"][4][0] - 0.05), key=lambda r: abs(r[1] - z))
        return Vector((0, e[0], z))

    def nokta(self, z, aci, ofset=0.0, yatiklik=0.0):
        """Eksenin çevresinde: aci 0 önde, 90 sağda (+X). yatiklik: önde alçak, arkada yüksek halka (m)."""
        a = math.radians(aci)
        d = Vector((math.sin(a), math.cos(a), 0))
        c = self.merkez(z)
        c.z -= yatiklik * math.cos(a)
        v, _, _, _ = self.agac.ray_cast(c + d * 0.5, -d)
        if v is None:
            return c + d * (0.04 + ofset)
        return v + d * ofset


def kapali_halkalar(y, halkalar, ad, renk):
    """Halka dizisini kendi üstüne kapatır (simit)."""
    hv = [[y.bm.verts.new(p) for p in h] for h in halkalar]
    n = len(hv[0])
    for i in range(len(hv)):
        h0, h1 = hv[i], hv[(i + 1) % len(hv)]
        for j in range(n):
            y.yuz((h0[j], h0[(j + 1) % n], h1[(j + 1) % n], h1[j]), ad, renk)


def tup(y, noktalar, r, ad, renk, n=6, kapali=False, uc=0.3):
    """Nokta listesini izleyen tüp. kapali: uçlar birleşir (çember)."""
    m = len(noktalar)
    rs = list(r) if isinstance(r, (list, tuple)) else [r] * m
    halkalar, ref = [], None
    for i, p in enumerate(noktalar):
        a = noktalar[(i - 1) % m] if kapali else noktalar[max(i - 1, 0)]
        b = noktalar[(i + 1) % m] if kapali else noktalar[min(i + 1, m - 1)]
        T = (b - a).normalized()
        if ref is None:
            ref = Vector((0, 0, 1)) if abs(T.z) < 0.8 else Vector((1, 0, 0))
        X = (ref - T * ref.dot(T)).normalized()
        if not kapali:
            ref = X
        N = T.cross(X)
        halkalar.append([p + X * (rs[i] * math.cos(2 * math.pi * j / n)) + N * (rs[i] * math.sin(2 * math.pi * j / n)) for j in range(n)])
    if kapali:
        kapali_halkalar(y, halkalar, ad, renk)
    else:
        y.loft(halkalar, ad, renk, noktalar[0] + (noktalar[0] - noktalar[1]).normalized() * rs[0] * uc,
               noktalar[-1] + (noktalar[-1] - noktalar[-2]).normalized() * rs[-1] * uc)


def cember_tup(y, merkez, eksen, r, kalin, ad, renk, n=16, k=6):
    """Çember biçimli tüp; kesit ekseni sabit, burulma yok. Merkez çizgisi noktalarını döner."""
    e = eksen.normalized()
    X = Vector((0, 0, 1)).cross(e).normalized()
    Y = e.cross(X)
    pts, halkalar = [], []
    for i in range(n):
        a = 2 * math.pi * i / n
        d = X * math.cos(a) + Y * math.sin(a)
        p = merkez + d * r
        pts.append(p)
        halkalar.append([p + d * (kalin * math.cos(2 * math.pi * j / k)) + e * (kalin * math.sin(2 * math.pi * j / k)) for j in range(k)])
    kapali_halkalar(y, halkalar, ad, renk)
    return pts


def serit(y, sol, sag, ustN, kalin, ad, renk):
    """İki kenar çizgisi arasında kalınlığı olan şerit (atkı ucu, kâkül, baret kaburgası)."""
    halkalar = [[a + n * kalin, b + n * kalin, b, a] for a, b, n in zip(sol, sag, ustN)]

    def orta(h):
        return (h[0] + h[1] + h[2] + h[3]) / 4
    y.loft(halkalar, ad, renk, orta(halkalar[0]), orta(halkalar[-1]))


class SapkaYeri:
    """Başın tepesine oturan şapkaların yerel ekseni (egim: ön yukarı +; yana: sağa yatık +)."""

    def __init__(self, O, dz=0.0, egim=0.0, yana=0.0):
        ks = O["govdeKutupSon"]
        self.t = Vector((0, ks[0] - 0.002, ks[1] - 0.038 + dz))
        self.m = Matrix.Rotation(math.radians(yana), 3, 'Y') @ Matrix.Rotation(math.radians(egim), 3, 'X')

    def p(self, x, yy, z):
        return self.t + self.m @ Vector((x, yy, z))

    def halka(self, z, rx, ry, n=20, siper=0.0, dz=0.0):
        """siper: önde ek uzunluk; dz: siperin ucunda alçalma."""
        h = []
        for i in range(n):
            a = 2 * math.pi * i / n
            on = max(0.0, math.sin(a)) ** 2
            h.append(self.p(rx * math.cos(a), ry * math.sin(a) + siper * on, z + dz * on))
        return h

# ---------------------------------------------------------------- Aksesuarlar (hepsi ortak yapıcıya ekler)
def baret(kabuk="baret", koyu="baretKoyu"):
    def ekle(y, O, yz):
        s = SapkaYeri(O, egim=4)
        h = [s.halka(-0.003, 0.090, 0.094, siper=0.034, dz=-0.004), s.halka(0.004, 0.091, 0.095, siper=0.035, dz=-0.004),
             s.halka(0.006, 0.084, 0.088), s.halka(0.028, 0.080, 0.084), s.halka(0.047, 0.066, 0.070), s.halka(0.060, 0.040, 0.043)]
        y.loft(h, "sapka", kabuk, s.p(0, 0, -0.002), s.p(0, 0, 0.066))
        # orta sırt ve iki yan kaburga
        for x0, en, r in ((0.0, 0.013, 1.0), (0.036, 0.006, 0.86), (-0.036, 0.006, 0.86)):
            sol, sag, ust = [], [], []
            for i in range(9):
                a = math.radians(14 + 152 * i / 8)
                yy, z = 0.087 * r * math.cos(a), 0.004 + 0.0625 * r * math.sin(a)
                sol.append(s.p(x0 - en, yy, z - 0.004))
                sag.append(s.p(x0 + en, yy, z - 0.004))
                ust.append(s.m @ Vector((0, math.cos(a) * 0.6, math.sin(a))).normalized())
            serit(y, sol, sag, ust, 0.0115, "sapka", koyu)
    return ekle


def silindir_sapka(y, O, yz):
    s = SapkaYeri(O, dz=0.001, egim=5, yana=3)
    y.loft([s.halka(-0.004, 0.120, 0.128), s.halka(0.004, 0.122, 0.130), s.halka(0.005, 0.079, 0.083), s.halka(0.036, 0.080, 0.084),
            s.halka(0.037, 0.076, 0.080), s.halka(0.150, 0.089, 0.093), s.halka(0.156, 0.085, 0.089)],
           "sapka", ["siyah", "siyah", "bordo", "bordo", "siyah", "siyahAcik"], s.p(0, 0, -0.003), s.p(0, 0, 0.154))


def _cerceve_yeri(O, yz, s):
    """Gözü çevreleyen çemberin merkezi, ekseni ve yarıçapı; çember başa gömülmeyecek kadar öne alınır."""
    gc, d = goz_konumu(O, s)
    hc = Vector(O["basMerkez"])
    e = (d + Vector((0, 0.35, 0))).normalized()
    r = O["gozYaricap"] * 1.1 + 0.0055
    X = Vector((0, 0, 1)).cross(e).normalized()
    Y = e.cross(X)
    of = 0.008
    while of < 0.04:
        ic = 0
        for i in range(16):
            a = 2 * math.pi * i / 16
            p = gc + e * of + X * (r * math.cos(a)) + Y * (r * math.sin(a))
            v = (p - hc).normalized()
            yuzey, _, _, _ = yz.agac.ray_cast(hc + v * 0.4, -v)
            if yuzey is not None and (p - hc).length < (yuzey - hc).length + 0.001:
                ic += 1
        if ic == 0:
            break
        of += 0.001
    return gc + e * of, e, r


def monokl(y, O, yz):
    m, e, r = _cerceve_yeri(O, yz, 1)
    c = cember_tup(y, m, e, r, 0.0042, "gozluk", "altinK")
    # zincir: halkanın dış alt noktasından yanağa, oradan boyna sarkar
    dis = max(c, key=lambda p: p.x - p.z * 0.6)
    pts = [dis, yz.nokta(0.960, 74, 0.008), yz.nokta(0.925, 84, 0.006), yz.nokta(0.890, 94, 0.006), yz.nokta(0.850, 98, 0.004),
           yz.nokta(0.815, 88, 0.004), yz.nokta(0.795, 66, 0.003)]
    tup(y, spline_ornekle(pts, 3), 0.0024, "zincir", "altinKA", n=4)


def gozluk(y, O, yz, renk="siyah"):
    ic = {}
    for s in (1, -1):
        m, e, r = _cerceve_yeri(O, yz, s)
        c = cember_tup(y, m, e, r, 0.0044, "gozluk", renk)
        ic[s] = min(c, key=lambda p: s * p.x)
        dis = max(c, key=lambda p: s * p.x)
        sap = [dis] + [yz.nokta(dis.z + dz, s * a, 0.003) for a, dz in ((72, 0.001), (90, 0.002), (108, 0.0), (122, -0.008))]
        tup(y, sap, 0.0036, "gozluk", renk, n=5)
    a, b = ic[-1], ic[1]
    ust = (a + b) / 2 + Vector((0, 0.004, 0.008))
    tup(y, [a, a.lerp(ust, 0.6), ust, b.lerp(ust, 0.6), b], 0.004, "gozluk", renk, n=5)


def boyun_bandi(y, yz, z, yatiklik, yari, kalin, ad, renk, gomme=0.004, n=18):
    """Boynu saran yassı halka; iç yüzü gövdeye gömülü."""
    halkalar = []
    for dz, of in ((-yari, -gomme), (-yari, kalin * 0.6), (0.0, kalin), (yari, kalin * 0.6), (yari, -gomme)):
        halkalar.append([yz.nokta(z + dz, 360 * i / n, of, yatiklik) for i in range(n)])
    kapali_halkalar(y, halkalar, ad, renk)


def papyon(y, O, yz):
    z, yat = 0.742, 0.012
    boyun_bandi(y, yz, z, yat, 0.007, 0.004, "papyon", "kirmiziKoyu")
    c = yz.nokta(z - yat, 0, 0.010)
    c.x = 0
    # kanatlar: düğümden dışa genişleyen, ucu ortadan içeri çökük prizmalar
    for s in (1, -1):
        h = []
        for x, yari, kal in ((0.004, 0.010, 0.008), (0.026, 0.020, 0.011), (0.050, 0.030, 0.010), (0.058, 0.029, 0.006)):
            h.append([c + Vector((s * x, yy, zz)) for yy, zz in ((kal, yari), (kal * 1.25, 0), (kal, -yari), (-kal, -yari), (-kal * 0.6, 0), (-kal, yari))])
        y.loft(h, "papyon", "kirmiziAcik", c, c + Vector((s * 0.049, 0.002, 0)))
    y.kure(c + Vector((0, 0.004, 0)), 0.0155, "papyon", "kirmiziKoyu", u=8, v=5)


def kasket(y, O, yz, renk="turuncu", koyu="turuncuKoyu"):
    """Kurye kasketi: kabarık, köşeli tepe, kısa siper (varsayılan renk Baby Basket'in)."""
    s = SapkaYeri(O, egim=2)
    y.loft([s.halka(-0.010, 0.083, 0.087), s.halka(0.008, 0.083, 0.087), s.halka(0.010, 0.092, 0.097), s.halka(0.036, 0.099, 0.106),
            s.halka(0.054, 0.076, 0.084)], "sapka", [koyu, renk, renk, renk], s.p(0, 0, -0.008), s.p(0, -0.004, 0.060))
    y.kure(s.p(0, -0.004, 0.060), 0.010, "sapka", koyu, basik=0.6, u=8, v=4)
    # siper
    n, ic, dis = 11, [], []
    for i in range(n):
        a = math.radians(22 + 136 * i / (n - 1))
        k = max(0.0, math.sin(math.pi * i / (n - 1))) ** 0.7
        ic.append((0.076 * math.cos(a), 0.080 * math.sin(a), 0.004))
        dis.append(((0.082 + 0.008 * k) * math.cos(a), 0.086 * math.sin(a) + 0.050 * k, 0.002 - 0.008 * k))
    sol = [s.p(a[0], a[1], a[2] - 0.006) for a in ic]
    sag = [s.p(b[0], b[1], b[2] - 0.006) for b in dis]
    serit(y, sol, sag, [s.m @ Vector((0, 0, 1))] * n, 0.006, "sapka", koyu)


def atki(y, O, yz, renk="turuncu", koyu="turuncuKoyu"):
    boyun_bandi(y, yz, 0.748, 0.016, 0.019, 0.016, "atki", renk)
    boyun_bandi(y, yz, 0.716, 0.026, 0.017, 0.015, "atki", koyu)
    # düğüm ve iki uç: göğüs yüzeyini izler
    aci0 = 24
    y.kure(yz.nokta(0.712, aci0, 0.014), 0.021, "atki", renk, basik=0.85, u=8, v=5)
    for aci, son, en, r in ((34, 0.565, 0.019, renk), (12, 0.605, 0.017, koyu)):
        sol, sag, ust = [], [], []
        for i in range(6):
            t = i / 5
            z = 0.705 + (son - 0.705) * t
            a = aci0 + (aci - aci0) * min(1, t * 1.6)
            uz = (yz.nokta(z, a, 0.003) - yz.merkez(z)).length
            da = math.degrees(en * (0.75 + 0.35 * t) / uz)
            sol.append(yz.nokta(z, a + da, 0.002))
            sag.append(yz.nokta(z, a - da, 0.002))
            ust.append(Vector((math.sin(math.radians(a)), math.cos(math.radians(a)), 0)))
        serit(y, sol, sag, ust, 0.011, "atki", r)


def hasir_sapka(y, O, yz, kurdele="mavi"):
    s = SapkaYeri(O, egim=6, yana=-3)
    y.loft([s.halka(-0.004, 0.142, 0.150, dz=-0.004), s.halka(0.004, 0.144, 0.152, dz=-0.004), s.halka(0.010, 0.084, 0.088), s.halka(0.034, 0.081, 0.085),
            s.halka(0.036, 0.077, 0.081), s.halka(0.066, 0.072, 0.076), s.halka(0.078, 0.056, 0.060)],
           "sapka", ["hasirKoyu", "hasir", kurdele, "hasir", "hasir", "hasir"], s.p(0, 0, 0.0), s.p(0, 0, 0.074))


def canta(y, O, yz, renk="deri", koyu="deriKoyu"):
    """Kurye çantası: boyun dibinden geçen kayış, göğsün önünde kapaklı torba (uçarken göğsün altında kalır)."""
    boyun_bandi(y, yz, 0.735, 0.060, 0.009, 0.006, "atki", koyu)
    n = Vector((0, 1, -0.30)).normalized()
    c = yz.nokta(0.640, 0, 0.0) + n * 0.024
    c.x = 0
    yuk = Vector((0, -n.z, n.y)).normalized()
    X = Vector((1, 0, 0))

    def kutu(ic, dis, en, ust, alt, renk):
        def h(k, o):
            return [c + X * (x * o) + yuk * (z * o) + n * k for x, z in ((-en, ust - .012), (-en + .012, ust), (en - .012, ust), (en, ust - .012), (en, alt + .016), (en - .016, alt), (-en + .016, alt), (-en, alt + .016))]
        y.loft([h(ic, 1), h(dis - .008, 1), h(dis, .90)], "atki", renk, c + n * ic, c + n * dis)
    kutu(-0.040, 0.026, 0.066, 0.040, -0.056, renk)
    kutu(-0.030, 0.034, 0.071, 0.046, -0.012, koyu)
    y.kure(c + n * 0.036 - yuk * 0.004, 0.010, "atki", "altinK", basik=0.7, u=8, v=4)
    for s in (1, -1):                       # kayışın çantaya inen iki ucu
        a = yz.nokta(0.735 - 0.050, s * 34, 0.003)
        tup(y, [a, a.lerp(c + X * (s * 0.056) + yuk * 0.040, 0.5) + n * 0.004, c + X * (s * 0.056) + yuk * 0.036], 0.0075, "atki", koyu, n=6)


def uzun_sac(y, O, yz):
    """Janice: baştan omuza dalgalı tek hacim; önde yana taranmış kâkül. Yüz açık kalır."""
    hc = Vector(O["basMerkez"]) + Vector((0, -0.004, 0))
    nd, ni = 22, 10          # dış ve iç yaydaki nokta sayısı
    # (z, açıklık yarım açısı, yarıçap, dalga) tepeden uca
    dilim = [(1.086, 4, 0.030, 0.0), (1.078, 8, 0.062, 0.0), (1.058, 30, 0.090, 0.002), (1.030, 58, 0.107, 0.004), (0.990, 70, 0.114, 0.006),
             (0.945, 73, 0.114, 0.009), (0.900, 70, 0.112, 0.012), (0.855, 74, 0.118, 0.013), (0.805, 84, 0.116, 0.013), (0.755, 96, 0.098, 0.009)]

    def yay(ac, t, r, z):
        a = math.radians(ac + (360 - 2 * ac) * t)
        return Vector((hc.x + r * math.sin(a), hc.y + r * 1.02 * math.cos(a), z))
    halkalar = []
    for i, (z, ac, r, w) in enumerate(dilim):
        son = i == len(dilim) - 1
        h = []
        for k in range(nd):
            t = k / (nd - 1)
            zik = (0.014 if k % 4 in (1, 2) else -0.014) if son else 0.0
            h.append(yay(ac, t, r + w * math.sin(6 * math.pi * t + i * 0.45), z + zik))
        ir = max(0.008, r - (0.022 if z < 0.93 else 0.034))
        h += [yay(ac + 3, 1 - k / (ni - 1), ir, z - (0.004 if i else 0.012)) for k in range(ni)]
        halkalar.append(h)
    hv = y.loft(halkalar, "sac", "kizil", Vector((hc.x, hc.y, 1.090)), None)
    # dalga çukurları koyu, sırtları açık: tutam tutam görünür
    koyu = y.renkAdlari.index("kizilKoyu")
    sira = {v: (i, k) for i, h in enumerate(hv) for k, v in enumerate(h)}
    for f in y.bm.faces:
        yer = [sira[v] for v in f.verts if v in sira]
        if len(yer) != 4:
            continue
        i = min(a for a, _ in yer)
        k = sum(b for _, b in yer) / 4
        if max(b for _, b in yer) >= nd or (i >= 2 and round(k - 0.5) % 7 in (3, 4)):
            f[y.renk] = koyu
    # alt uç kapağı: dış ve iç yay arası
    dis_, ic_ = hv[-1][:nd], list(reversed(hv[-1][nd:]))
    for k in range(nd - 1):
        i0, i1 = round(k * (ni - 1) / (nd - 1)), round((k + 1) * (ni - 1) / (nd - 1))
        y.yuz([dis_[k], dis_[k + 1], ic_[i1]] + ([ic_[i0]] if i0 != i1 else []), "sac", "kizilKoyu")
    # kâkül: sol üstteki ayrımdan iki yana inen tutamlar (açı, z, yüzeyden uzaklık)
    for yol, en, renk in (([(-28, 1.074, .012), (-4, 1.066, .013), (22, 1.056, .014), (46, 1.047, .014), (64, 1.026, .014), (76, 0.992, .011)],
                           (0.016, 0.021, 0.021, 0.018, 0.013, 0.006), "kizilAcik"),
                          ([(-24, 1.074, .011), (-42, 1.058, .013), (-58, 1.040, .013), (-70, 1.014, .013), (-78, 0.980, .010)],
                           (0.014, 0.018, 0.016, 0.012, 0.006), "kizilAcik")):
        sol, sag, ust = [], [], []
        pts = [yz.nokta(z, a, of) for a, z, of in yol]
        for i, p in enumerate(pts):
            n = (p - hc).normalized()
            T = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
            yan = T.cross(n).normalized()
            sol.append(p + yan * en[i] - n * 0.013)
            sag.append(p - yan * en[i] - n * 0.013)
            ust.append(n)
        serit(y, sol, sag, ust, 0.016, "kakul", renk)


def kirpik(y, O, yz):
    """Üst kapağın dış ucunda iki kısa kirpik; kapakla birlikte hareket eder."""
    ka = math.radians(O["gozKapakAcisi"])
    for s, ad in ((1, "R"), (-1, "L")):
        gc, d = goz_konumu(O, s)
        up = (Vector((0, 0, 1)) - d * d.z).normalized()
        lat = up.cross(d).normalized()
        if lat.x * s < 0:
            lat = -lat
        rk = O["gozYaricap"] * 1.1
        on = (d * math.cos(ka) + up * math.sin(ka)).normalized()
        for t, boy in ((38, 0.017), (60, 0.015)):
            a = math.radians(t)
            n = (on * math.cos(a) + lat * math.sin(a)).normalized()
            kok = gc + n * (rk - 0.002)
            uc = kok + (n + up * 0.5 + lat * 0.3).normalized() * boy
            tup(y, [kok, kok.lerp(uc, 0.6)], [0.0032, 0.0022], "kirpik" + ad, "siyah", n=4, uc=3.0)


def tuy_yaka(y, O, yz):
    """Percy'nin boyun dibindeki beyaz kabarık tüy yaka: iki kat, ucu zikzak."""
    g = [Vector((0, r[0], r[1])) for r in O["govde"]]
    n = 28
    T = ((g[6] - g[5]).normalized() + Vector((0, 0.35, 0))).normalized()
    X, N = cerceve(T)

    def disari(merkez, d, r, pay):
        """Nokta gövdenin içinde kalıyorsa yüzeyin dışına alınır."""
        v, _, _, _ = yz.agac.ray_cast(merkez + d * 0.4, -d)
        return merkez + d * max(r, (v - merkez).dot(d) + pay if v is not None else r)
    for t0, r0, boy, r1, renk, pay in ((0.10, 0.060, 0.085, 0.134, "beyazGolge", 0.008), (0.55, 0.054, 0.062, 0.108, "beyaz", 0.026)):
        c = g[5].lerp(g[6], t0)
        halkalar = []
        for u in (0.0, 0.5, 1.0):
            h = []
            for i in range(n):
                a = 2 * math.pi * i / n
                uu = u * (0.66 if u == 1.0 and i % 2 == 0 else 1.0)
                h.append(disari(c - T * (boy * uu * uu), X * math.cos(a) + N * math.sin(a), r0 + (r1 - r0) * math.sin(uu * math.pi / 2), pay if u else 0.002))
            halkalar.append(h)
        # iç yüz: gövdeye doğru kapanır
        halkalar.append([c + (X * math.cos(2 * math.pi * i / n) + N * math.sin(2 * math.pi * i / n)) * (r1 * 0.62) - T * (boy * 0.55) for i in range(n)])
        y.loft(halkalar, "yaka", renk, c + T * 0.012, c - T * (boy * 0.3))


def tepe_tuyleri(y, O, yz):
    ks = O["govdeKutupSon"]
    for a, e, boy in ((0, 12, 0.040), (70, 34, 0.034), (150, 38, 0.030), (215, 30, 0.036), (290, 40, 0.030)):
        ar, er = math.radians(a), math.radians(e)
        d = Vector((math.sin(ar) * math.sin(er), math.cos(ar) * math.sin(er), math.cos(er)))
        kok = Vector((d.x * 0.018, ks[0] + d.y * 0.018, ks[1] - 0.006))
        orta = kok + d * boy * 0.6
        tup(y, [kok, orta, orta + (d + Vector((d.x, d.y, 0)) * 0.9).normalized() * boy * 0.5], [0.003, 0.0026, 0.0012], "tepe", "beyaz", n=4, uc=1.0)

# ---------------------------------------------------------------- Edna (kreş görevlisi) ve Alder (emekli kurye)
def levha(y, D, I, ad, renk, kenar=None):
    """İki yüzü ve kenarları kapalı levha; D ve I aynı boyda nokta ızgarası [satır][sütun]."""
    a = [[y.bm.verts.new(p) for p in r] for r in D]
    b = [[y.bm.verts.new(p) for p in r] for r in I]
    m, n = len(a) - 1, len(a[0]) - 1
    k = kenar or renk
    for i in range(m):
        for j in range(n):
            y.yuz((a[i][j], a[i][j + 1], a[i + 1][j + 1], a[i + 1][j]), ad, k if i == m - 1 else renk)
            y.yuz((b[i][j], b[i + 1][j], b[i + 1][j + 1], b[i][j + 1]), ad, renk)
        for j in (0, n):
            y.yuz((a[i][j], a[i + 1][j], b[i + 1][j], b[i][j]), ad, k)
    for j in range(n):
        for i in (0, m):
            y.yuz((a[i][j], a[i][j + 1], b[i][j + 1], b[i][j]), ad, k)


def onluk_leylek(y, O, yz):
    """Göğse bağlı küçük beyaz önlük: fırfırlı etek ucu, mavi cep, altın çengelli iğne."""
    zs, yari = (0.690, 0.660, 0.625, 0.590, 0.555, 0.528), (19, 24, 30, 35, 38, 39)

    def izgara(of, dal=True):
        G = []
        for i, (z, w) in enumerate(zip(zs, yari)):
            son = i == len(zs) - 1
            G.append([yz.nokta(z - (0.010 if son and dal and j % 2 else 0), -w + 2 * w * j / 10, of + (0.004 if son and j % 2 == 0 else 0)) for j in range(11)])
        return G
    levha(y, izgara(0.012), izgara(0.001), "atki", "onlukBeyaz", "onlukMavi")
    cep = [(0.622, 6, 26), (0.592, 6, 27), (0.566, 7, 26)]
    levha(y, [[yz.nokta(z, a + (b - a) * j / 3, 0.017) for j in range(4)] for z, a, b in cep],
          [[yz.nokta(z, a + (b - a) * j / 3, 0.010) for j in range(4)] for z, a, b in cep], "atki", "onlukMavi")
    boyun_bandi(y, yz, 0.695, 0.030, 0.007, 0.006, "atki", "onlukMavi")
    # cebinden görünen küçük biberon
    a, b = yz.nokta(0.610, 15, 0.022), yz.nokta(0.655, 13, 0.028)
    tup(y, [a, a.lerp(b, 0.62)], 0.011, "atki", "solukKum", n=7)
    tup(y, [a.lerp(b, 0.62), a.lerp(b, 0.74)], 0.0122, "atki", "salKoyu", n=7)
    tup(y, [a.lerp(b, 0.74), b], [0.006, 0.0045], "atki", "solukKahve", n=6)


def sal_leylek(y, O, yz):
    """Omuzlara atılmış gül kurusu şal: boyun dibinde kalın kat, sırtta sivri iner, önde düğümlü."""
    boyun_bandi(y, yz, 0.742, 0.014, 0.020, 0.015, "atki", "sal")
    boyun_bandi(y, yz, 0.718, 0.022, 0.013, 0.017, "atki", "salKoyu")
    satir = [(0.735, 62), (0.690, 46), (0.645, 30), (0.600, 15), (0.565, 3)]

    def izgara(of):
        return [[yz.nokta(z, 180 - w + 2 * w * j / 8, of, 0.020) for j in range(9)] for z, w in satir]
    levha(y, izgara(0.020), izgara(0.004), "atki", "sal", "salKoyu")
    y.kure(yz.nokta(0.712, 0, 0.022), 0.018, "atki", "salKoyu", basik=0.85, u=8, v=5)
    for s in (1, -1):
        yol = [yz.nokta(z, s * a, of, 0.014) for z, a, of in ((0.718, 4, 0.024), (0.690, 14, 0.022), (0.662, 26, 0.022))]
        tup(y, yol, [0.010, 0.013, 0.006], "atki", "sal", n=6)


def yorgun_goz(y, O, yz):
    """Göz altı torbaları ve dışa düşen ak kaşlar (yarı inik kapak gövdede verilir)."""
    for s in (1, -1):
        gc, d = goz_konumu(O, s)
        up = (Vector((0, 0, 1)) - d * d.z).normalized()
        lat = up.cross(d).normalized()
        if lat.x * s < 0:
            lat = -lat
        r = O["gozYaricap"] * 1.1

        def nokta(a, b, pay):
            a, b = math.radians(a), math.radians(b)
            return gc + (d * (math.cos(a) * math.cos(b)) + lat * (math.sin(a) * math.cos(b)) + up * math.sin(b)) * (r + pay)
        tup(y, [nokta(a, b, 0.002) for a, b in ((-48, -40), (-18, -58), (18, -58), (48, -38))], [0.0022, 0.0042, 0.0042, 0.0022], "tepe", "goz", n=5)
        tup(y, [nokta(a, b, p) for a, b, p in ((-38, 58, 0.006), (-6, 62, 0.008), (26, 52, 0.009), (54, 26, 0.008))], [0.003, 0.0058, 0.0052, 0.0022], "tepe", "ak", n=6)


def ak_kaslar(y, O, yz):
    """Emekli kuryenin gür ak kaşları ve gaga dibindeki sarkık ak bıyığı."""
    for s in (1, -1):
        gc, d = goz_konumu(O, s)
        up = (Vector((0, 0, 1)) - d * d.z).normalized()
        lat = up.cross(d).normalized()
        if lat.x * s < 0:
            lat = -lat
        r = O["gozYaricap"] * 1.1

        def nokta(a, b, pay):
            a, b = math.radians(a), math.radians(b)
            return gc + (d * (math.cos(a) * math.cos(b)) + lat * (math.sin(a) * math.cos(b)) + up * math.sin(b)) * (r + pay)
        kas = [nokta(-42, 50, 0.006), nokta(-8, 58, 0.010), nokta(30, 52, 0.011), nokta(58, 34, 0.012)]
        tup(y, kas, [0.004, 0.0095, 0.0085, 0.003], "tepe", "ak", n=6)
        tup(y, [kas[2], kas[2].lerp(kas[3], 0.6) + up * 0.010, kas[3] + lat * 0.016 + up * 0.006], [0.0065, 0.004, 0.001], "tepe", "akGolge", n=5)
    ks = O["gaga"][0]
    for s in (1, -1):
        k = Vector((s * 0.030, O["gagaKok"] - 0.006, ks[4] - 0.012))
        tup(y, [k, k + Vector((s * 0.030, 0.004, -0.014)), k + Vector((s * 0.044, -0.014, -0.040)), k + Vector((s * 0.040, -0.028, -0.062))],
            [0.008, 0.010, 0.0065, 0.0012], "tepe", "ak", n=6)


def kurye_sapkasi(y, O, yz):
    """Solmuş kurye kasketi: yıpranmış yama, eski altın leylek rozeti ve sargı bezi bant."""
    kasket(y, O, yz, "solukMavi", "solukKoyu")
    s = SapkaYeri(O, egim=2)
    y.loft([s.halka(0.007, 0.0945, 0.0995), s.halka(0.016, 0.0960, 0.1015)], "sapka", "solukKum", s.p(0, 0, 0.008), s.p(0, 0, 0.015))
    n = s.m @ Vector((0, 1, 0.18)).normalized()
    c = s.p(0, 0.102, 0.027)
    tup(y, [c, c + n * 0.006], 0.014, "sapka", "altinK", n=10, uc=0.15)
    tup(y, [c + n * 0.007 + s.m @ Vector((-0.010, 0, -0.003)), c + n * 0.008, c + n * 0.007 + s.m @ Vector((0.010, 0, 0.004))], 0.0032, "sapka", "onlukBeyaz", n=4)
    # yama ve dikişleri
    def p(a, z, of=0.0):
        a = math.radians(a)
        return s.p((0.0985 + of) * math.cos(a), (0.105 + of) * math.sin(a), z)
    levha(y, [[p(a, z, 0.002) for a in (20, 30, 40)] for z in (0.042, 0.022)], [[p(a, z, -0.004) for a in (20, 30, 40)] for z in (0.042, 0.022)], "sapka", "solukKahve")
    for a, z in ((24, 0.042), (36, 0.042), (24, 0.022), (36, 0.022)):
        tup(y, [p(a - 2, z - 0.004, 0.004), p(a + 2, z + 0.004, 0.004)], 0.0016, "sapka", "siyah", n=3)


# ---------------------------------------------------------------- Boya: parçaya ve yere göre palet hücresi
def boya(ob, kural):
    """kural(parça adı, yüz merkezi, yüz normali, eski renk adı) → (satır, sütun) ya da None."""
    me = ob.data
    adlar, renkler = list(me["parcaAdlari"]), list(RENK.keys())
    pa, re = me.attributes["parca"].data, me.attributes["renk"].data
    uv = me.uv_layers.active.data
    for p in me.polygons:
        h = kural(adlar[pa[p.index].value], p.center, p.normal, renkler[re[p.index].value])
        if h:
            c = hucre_uv(*h)
            for li in p.loop_indices:
                uv[li].uv = c


def tuy_rengi(ana, kanat, kapak, uc, ikincil):
    def kural(parca, c, n, eski):
        if parca.startswith("gozKapak"):
            return kapak
        if parca.startswith("birincil"):
            return uc
        if parca.startswith("ikincil"):
            return ikincil
        if parca.startswith(("kanat", "kuyruk")):
            return kanat
        return ana if eski == "tuy" else None
    return kural


def percy_rengi(O):
    eksen = spline_ornekle([Vector(r) for r in O["govde"]], 40)
    sinir = 5 * 40 - 8          # boyun dibi: buradan sonrası tüysüz pembe deri

    def kural(parca, c, n, eski):
        if parca.startswith("gozKapak"):
            return (14, 6)
        if parca.startswith("gaga"):
            return (14, 9)
        if eski == "bacak":
            return (14, 4)
        if parca.startswith("bacak"):
            return (13, 0)
        if parca.startswith("birincil"):
            return (13, 5)
        if parca.startswith("ikincil"):
            return (13, 5)
        if parca.startswith(("kanat", "kuyruk")):
            return (13, 4)
        if parca == "govde":
            i = min(range(len(eksen)), key=lambda k: (eksen[k][0] - c.y) ** 2 + (eksen[k][1] - c.z) ** 2)
            if i > sinir:
                return (14, 5)
            a, b = eksen[max(i - 8, 0)], eksen[min(i + 8, len(eksen) - 1)]
            _, N = cerceve(Vector((0, b[0] - a[0], b[1] - a[1])))
            return (13, 4) if n.dot(N) < 0.32 else (13, 0)
        return None
    return kural

# ---------------------------------------------------------------- Percy: marabu ölçüleri
OLCU_PERCY = dict(_m["OLCU"])
OLCU_PERCY.update(
    govde=[
        (-0.270, 0.480, 0.035, 0.030), (-0.215, 0.520, 0.092, 0.074), (-0.135, 0.585, 0.132, 0.114), (-0.050, 0.655, 0.145, 0.132),
        (0.035, 0.730, 0.118, 0.112), (0.095, 0.795, 0.062, 0.062), (0.118, 0.845, 0.045, 0.045), (0.120, 0.890, 0.043, 0.043),
        (0.118, 0.935, 0.056, 0.056), (0.118, 0.980, 0.091, 0.095), (0.120, 1.040, 0.102, 0.104), (0.118, 1.102, 0.079, 0.081),
        (0.117, 1.130, 0.042, 0.045)],
    govdeKutupBas=(-0.290, 0.472), govdeKutupSon=(0.117, 1.145),
    gaga=[(0.190, 0.050, 0.050, 0.036, 0.985), (0.275, 0.043, 0.040, 0.030, 0.962), (0.350, 0.033, 0.030, 0.023, 0.936),
          (0.420, 0.021, 0.019, 0.015, 0.908), (0.465, 0.012, 0.011, 0.009, 0.890)],
    gagaUstUc=(0.505, 0.872), gagaAltUc=(0.485, 0.877), gagaKok=0.155,
    basMerkez=(0.0, 0.120, 1.040), gozUzaklik=0.086, gozYaricap=0.031, gozDikey=12.0, gozKapakAcisi=22.0,
    bacak=[(0.060, -0.010, 0.590, 0.034), (0.062, 0.000, 0.515, 0.026), (0.064, 0.000, 0.470, 0.016), (0.064, -0.005, 0.385, 0.0135),
           (0.064, -0.010, 0.295, 0.0125), (0.064, -0.012, 0.250, 0.0170), (0.064, -0.010, 0.210, 0.0120), (0.064, -0.004, 0.130, 0.0110),
           (0.064, 0.000, 0.065, 0.0115), (0.064, 0.000, 0.032, 0.0130)],
    bacakTuySiniri=0.490, parmakBoy=0.085,
    kanat=[(x, le - 0.085, tr - 0.085, t * 1.1) for (x, le, tr, t) in _m["OLCU"]["kanat"]], kanatZ=0.745,
    birincilKokBas=(0.60, -0.135), birincilKokSon=(0.73, -0.085),
    kuyrukKok=(-0.262, 0.492), kuyrukBoy=0.13, kuyrukEn=0.055,
)

# ---------------------------------------------------------------- Kadro
def renkli(parca, *renkler):
    """Aksesuarı verilen renklerle kurar."""
    return lambda y, O, yz: parca(y, O, yz, *renkler)


# tuy: (ana, kanat, göz kapağı, uç tüy, ikincil tüy) palet hücreleri
KADRO = {
    "Omar01": dict(tuy=((8, 3), (8, 2), (8, 2), (8, 1), (8, 1)), esya=[baret()]),
    "Simone01": dict(tuy=((0, 3), (0, 2), (0, 2), (1, 1), (1, 2)), esya=[silindir_sapka, monokl]),
    "Janice01": dict(tuy=((0, 9), (0, 8), (0, 7), (12, 4), (12, 13)), esya=[uzun_sac, kirpik]),
    "Mufettis01": dict(tuy=((0, 14), (0, 13), (0, 13), (1, 2), (1, 3)), esya=[gozluk, papyon]),
    "RakipKurye01": dict(tuy=((0, 4), (0, 3), (0, 3), (1, 1), (1, 2)), esya=[kasket, atki]),
    "LeylekIsci01": dict(tuy=((0, 12), (0, 11), (0, 11), (1, 1), (1, 2)), esya=[baret("isTuruncu", "turuncuKoyu")]),
    "LeylekIsci02": dict(tuy=((0, 4), (0, 3), (0, 2), (1, 1), (1, 2)), esya=[baret()]),
    "LeylekIsci03": dict(tuy=((0, 7), (0, 6), (12, 2), (12, 4), (12, 13)), esya=[baret("beyaz", "beyazGolge")]),
    # Kalabalık (Oturum 44): fabrika, sokak ve gökyüzü
    "LeylekIsci04": dict(tuy=((12, 3), (12, 4), (12, 13), (8, 1), (12, 13)), esya=[baret(), renkli(atki, "kirmizi", "bordo")]),
    "LeylekIsci05": dict(tuy=((0, 13), (0, 12), (0, 11), (1, 1), (1, 2)), esya=[baret("mavi", "lacivert"), gozluk]),
    "LeylekIsci06": dict(tuy=((12, 11), (12, 3), (12, 4), (12, 13), (12, 4)), esya=[baret("beyaz", "beyazGolge")]),
    "Kurye01": dict(tuy=((0, 5), (0, 4), (0, 2), (1, 1), (1, 2)), esya=[renkli(kasket, "mavi", "lacivert")]),
    "Kurye02": dict(tuy=((0, 12), (0, 11), (1, 5), (1, 1), (1, 3)), esya=[renkli(kasket, "acikMavi", "mavi"), renkli(atki, "sari", "altinK")]),
    "SivilLeylek01": dict(tuy=((0, 8), (0, 7), (0, 6), (12, 4), (12, 13)), esya=[renkli(gozluk, "kahve")]),
    "SivilLeylek02": dict(tuy=((0, 14), (0, 12), (1, 5), (1, 2), (1, 4)), esya=[renkli(atki, "kirmizi", "bordo")]),
    "SivilLeylek03": dict(tuy=((0, 4), (0, 10), (12, 2), (8, 1), (8, 2)), esya=[hasir_sapka]),
    "UcanLeylek01": dict(tuy=((0, 9), (0, 8), (0, 6), (12, 4), (12, 13)), esya=[renkli(atki, "yesil", "yesilKoyu")]),
    "UcanLeylek02": dict(tuy=((0, 13), (0, 14), (0, 11), (1, 2), (1, 3)), esya=[canta]),
    "Percy01": dict(olcu=OLCU_PERCY, esya=[tuy_yaka, tepe_tuyleri]),
    # Görev leylekleri. kapak: göz kapağının dinlenme duruşunda inik açısı (derece); hazir: hazır eşya modeli, başa takılır
    "Edna01": dict(tuy=((0, 2), (0, 1), (0, 1), (1, 3), (1, 4)), kapak=30, esya=[sal_leylek, onluk_leylek, yorgun_goz, kirpik],
                   hazir=["GeceBasligi01"]),
    "Alder01": dict(tuy=((0, 7), (0, 6), (12, 1), (12, 3), (12, 2)), kapak=14, esya=[kurye_sapkasi, ak_kaslar,
                    renkli(atki, "solukHaki", "solukKahve")]),
}


def _agirlik(ad, p, gv, agac):
    """Aksesuar noktasının kemik ağırlıkları: başa takılanlar Bas, boyna takılanlar altındaki yüzeyle aynı."""
    if ad.startswith("kirpik"):
        return [("GozKapagi_" + ad[-1], 1.0)]
    if ad in ("sapka", "gozluk", "kakul", "tepe"):
        return [("Bas", 1.0)]
    ws = gv[agac.find(p)[1]]
    if ad == "sac":
        # saç başla gider; uçlar boyna doğru yumuşar
        t = min(max((0.90 - p.z) / 0.14, 0.0), 1.0) * 0.45
        top = {"Bas": 1 - t}
        for k, w in ws:
            top[k] = top.get(k, 0) + w * t
        ws = sorted(top.items(), key=lambda x: -x[1])[:4]
        s = sum(w for _, w in ws)
        ws = [(k, w / s) for k, w in ws]
    return ws


def karakter_uret(ad):
    """Boş sahnede tek karakter: mesh (gövde + aksesuar) ve iskelet."""
    k = KADRO[ad]
    O = k.get("olcu") or OLCU_STORKY
    for g in (_m, globals()):
        g["OLCU"] = O
    ob = _m["uret"](ad, O, PALET_YOLU)
    ia = bpy.data.objects[ISKELET_ADI]
    boya(ob, tuy_rengi(*k["tuy"]) if "tuy" in k else percy_rengi(O))
    if k.get("kapak"):
        kapak_indir(ob, O, k["kapak"])
    yz = Yuzey(ob, O)

    # aksesuarlar
    y = _yapici_esya()
    for f in k["esya"]:
        f(y, O, yz)
    bm = y.bm
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    uv = bm.loops.layers.uv.new("UVMap")
    for f in bm.faces:
        c = hucre_uv(*RENK_ESYA[y.renkAdlari[f[y.renk]]])
        for l in f.loops:
            l[uv].uv = c
        f.smooth = True
    for e in bm.edges:
        if len(e.link_faces) == 2 and e.calc_face_angle(0) > math.radians(48):
            e.smooth = False
    bm.verts.index_update()
    parca_v = {v.index: y.parcaAdlari[v.link_faces[0][y.parca]] for v in bm.verts}
    em = bpy.data.meshes.new(ad + "_esya")
    bm.to_mesh(em)
    bm.free()
    em.materials.append(bpy.data.materials["Karakter"])
    eo = bpy.data.objects.new(ad + "_esya", em)
    bpy.context.scene.collection.objects.link(eo)

    # ağırlıklar
    me = ob.data
    adlar = list(me["parcaAdlari"])
    pa = me.attributes["parca"].data
    gi = sorted({vi for p in me.polygons if adlar[pa[p.index].value] == "govde" for vi in p.vertices})
    agac, gv = KDTree(len(gi)), {}
    for vi in gi:
        agac.insert(me.vertices[vi].co, vi)
        gv[vi] = [(ob.vertex_groups[g.group].name, g.weight) for g in me.vertices[vi].groups]
    agac.balance()
    for v in em.vertices:
        for kemik, w in _agirlik(parca_v[v.index], v.co, gv, agac):
            (eo.vertex_groups.get(kemik) or eo.vertex_groups.new(name=kemik)).add([v.index], w, 'REPLACE')

    # tek mesh
    for o in bpy.context.selected_objects:
        o.select_set(False)
    eo.select_set(True)
    ob.select_set(True)
    bpy.context.view_layer.objects.active = ob
    bpy.ops.object.join()
    for esya in k.get("hazir", []):
        hazir_tak(ob, esya)
    me = ob.data
    say = {}
    for p in me.polygons:
        for kenar in p.edge_keys:
            say[kenar] = say.get(kenar, 0) + 1
    print("KADRO", ad, "üçgen", sum(len(p.vertices) - 2 for p in me.polygons), "nokta", len(me.vertices),
          "en çok kemik", max(len(v.groups) for v in me.vertices), "ağırlıksız", sum(1 for v in me.vertices if not v.groups),
          "açık kenar", sum(1 for n in say.values() if n != 2), "boy %.3f" % max(v.co.z for v in me.vertices),
          "materyal", len(me.materials))
    return ob, ia


OLCU_STORKY = _m["OLCU"]

ESYA_KLASORU = os.path.normpath(os.path.join(KLASOR, "../../UnityProject/Assets/_Game/Models/Dekor/GorevEsya"))


def kapak_indir(ob, O, derece):
    """Göz kapaklarını dinlenme duruşunda biraz kapatır (yorgun bakış)."""
    me = ob.data
    adlar = list(me["parcaAdlari"])
    pa = me.attributes["parca"].data
    for s, ad in ((1, "R"), (-1, "L")):
        gc, d = goz_konumu(O, s)
        up = (Vector((0, 0, 1)) - d * d.z).normalized()
        rot = Matrix.Rotation(math.radians(derece), 3, up.cross(d).normalized())
        for vi in {vi for p in me.polygons if adlar[pa[p.index].value] == "gozKapak" + ad for vi in p.vertices}:
            me.vertices[vi].co = gc + rot @ (me.vertices[vi].co - gc)


def hazir_tak(ob, esya):
    """Storky'ye göre modellenmiş şapka eşyasını (pivotu SAPKA_TABAN) gövde mesh'ine katar; bütünü Bas kemiğine bağlanır."""
    once = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=os.path.join(ESYA_KLASORU, esya + ".fbx"))
    yeni = [o for o in bpy.data.objects if o not in once]
    e = next(o for o in yeni if o.type == 'MESH')
    e.data.transform(Matrix.Translation(Vector((0.0, 0.063, 1.045))) @ e.matrix_world.to_3x3().to_4x4())
    e.matrix_world = Matrix.Identity(4)
    eski = list(e.data.materials)
    e.data.materials.clear()
    e.data.materials.append(bpy.data.materials["Karakter"])
    for m in eski:
        if m and not m.users:
            bpy.data.materials.remove(m)
    e.data.uv_layers[0].name = "UVMap"
    e.vertex_groups.new(name="Bas").add(list(range(len(e.data.vertices))), 1.0, 'REPLACE')
    for o in bpy.context.selected_objects:
        o.select_set(False)
    e.select_set(True)
    ob.select_set(True)
    bpy.context.view_layer.objects.active = ob
    bpy.ops.object.join()

# ---------------------------------------------------------------- Percy: duruş
_katli_ortak = katli


def percy_katli(egim=34):
    """Kanatlar sırtın eğimini izler: katlı poz + omuzdan arkaya eğim."""
    return birlestir(iki("Omuz", ("X", egim)), _katli_ortak())


def percy_klipleri():
    """Ortak kliplerin hepsi Percy'nin iskeletinde yeniden üretilir; kanat duruşu ona özeldir."""
    globals()["katli"] = percy_katli
    try:
        hepsini_uret()
    finally:
        globals()["katli"] = _katli_ortak

# ---------------------------------------------------------------- Dışa aktarma
def fbx_yaz(yol, nesneler, animasyon=False):
    for o in bpy.context.selected_objects:
        o.select_set(False)
    for o in nesneler:
        o.hide_set(False)
        o.select_set(True)
    bpy.context.view_layer.objects.active = nesneler[0]
    bpy.ops.export_scene.fbx(filepath=yol, use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y',
                             bake_space_transform=True, add_leaf_bones=False, use_triangles=True, object_types={'ARMATURE', 'MESH', 'EMPTY'},
                             bake_anim=animasyon, bake_anim_use_all_actions=animasyon, bake_anim_use_nla_strips=False)


def animasyon_fbx(yol):
    """İskelet + bütün klipler. Boş AnimKok nesnesi olmadan Unity'de klip yolları Iskelet/ ile başlamaz."""
    kok = bpy.data.objects.new("AnimKok", None)
    bpy.context.scene.collection.objects.link(kok)
    fbx_yaz(yol, [bpy.data.objects[ISKELET_ADI], kok], True)
    bpy.data.objects.remove(kok)


def sahneyi_bosalt():
    for o in list(bpy.data.objects):
        bpy.data.objects.remove(o)
    for a in list(bpy.data.actions):
        bpy.data.actions.remove(a)
    bpy.data.orphans_purge(do_recursive=True)


def dinlenme(ia):
    if ia.animation_data:
        ia.animation_data.action = None
    for pb in ia.pose.bones:
        pb.rotation_mode = 'QUATERNION'
        pb.rotation_quaternion = Quaternion()
        pb.location = (0, 0, 0)


def _ana(args):
    if args[0] == "uret":
        for ad in args[1:] or KADRO:
            sahneyi_bosalt()
            ob, ia = karakter_uret(ad)
            if ad == "Percy01":
                percy_klipleri()
                dinlenme(ia)
                animasyon_fbx(os.path.join(KARAKTERLER, "Percy_Animasyonlar.fbx"))
            fbx_yaz(os.path.join(KARAKTERLER, ad + ".fbx"), [ob, ia])
            bpy.context.preferences.filepaths.save_version = 0
            bpy.ops.wm.save_as_mainfile(filepath=os.path.join(BLEND_KLASORU, ad + ".blend"), compress=True)
    elif args[0] == "ekklip":
        # Oturma, donakalma, uzanma, kundak alma: ortak klip dosyasına dokunmadan ayrı dosya (LeylekEk_Animasyonlar.fbx)
        sahneyi_bosalt()
        karakter_uret("Omar01")
        bpy.context.scene.render.fps = FPS
        for f in EK_KLIPLER:
            f()
        dinlenme(bpy.data.objects[ISKELET_ADI])
        animasyon_fbx(os.path.join(KARAKTERLER, "LeylekEk_Animasyonlar.fbx"))
    elif args[0] == "klipler":
        hikaye_klipleri()
        for ad in args[1:]:          # adı verilen oynanış klipleri de yenilenir (ör. suzulme)
            globals()[ad]()
        dinlenme(bpy.data.objects[ISKELET_ADI])
        animasyon_fbx(os.path.join(KARAKTERLER, "Leylek_Animasyonlar.fbx"))
        bpy.ops.wm.save_mainfile()


if __name__ == "__main__" and "--" in sys.argv and sys.argv[-1] != "--":
    _a = sys.argv[sys.argv.index("--") + 1:]
    if _a[0] in ("uret", "klipler", "ekklip"):
        _ana(_a)
