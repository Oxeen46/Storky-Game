# Storky · İnsan üretici (ortak insan gövdesi, B tarzı "Leylek kuzeni")
#
# Blender'da arka planda çalıştırılır:
#   blender -b --factory-startup --python InsanUret.py -- HamakBaba01 5000 <cikti.fbx> [onizleme klasörü]
# Bütün insanlar bu betikten, yalnızca OLCU ve KADRO değiştirilerek üretilir; hepsi aynı iskeleti paylaşır.
# Her giysi, saç, göz ayrı kapalı parçadır; renk parça kurulurken verilir, sonradan boya dağıtılmaz.
# Model +Y'ye bakar, sağı +X'tir (_R), ayakların ortası (0, 0, 0). Ölçüler metre.

import bpy, bmesh, math, os, sys
from mathutils import Vector, Matrix

KLASOR = os.path.dirname(os.path.abspath(__file__))
PALET_YOLU = os.path.normpath(os.path.join(KLASOR, "../../UnityProject/Assets/_Game/Textures/Palet_Karakter.png"))

# ---------------------------------------------------------------- Renkler (Palet_Karakter: satır, sütun)
RENK = {
    "ten": (6, 1), "tenGolge": (6, 9), "gozaki": (3, 2), "bebek": (3, 0), "dudak": (6, 10),
    "sac": (8, 3), "kas": (8, 2), "sakal": (10, 11),
    "ust": (10, 6), "alt": (0, 6), "terlik": (9, 11), "terlikBant": (9, 11),
}

# ---------------------------------------------------------------- Yoğunluk: aynı biçim, farklı üçgen
YOGUNLUK = {
    3000: dict(govde=12, kolDelik=2, bas=16, basSatir=9, uzuv=7, goz=(10, 7), bebek=(8, 3), kapak=10, burun=7, kulak=(8, 4),
               sacSatir=4, tutam=3, ayak=7, ara=0, basparmak=5, bant=3, kas=4),
    5000: dict(govde=16, kolDelik=4, bas=20, basSatir=11, uzuv=10, goz=(14, 8), bebek=(10, 4), kapak=12, burun=10, kulak=(10, 6),
               sacSatir=5, tutam=4, ayak=10, ara=1, basparmak=7, bant=4, kas=6),
}

# ---------------------------------------------------------------- Ölçüler (referans: HamakBaba01_Konsept_01)
OLCU = dict(
    # Baş kesitleri: z, yarı en, ön y, arka y
    bas=[(1.372, .045, .095, -.005), (1.390, .070, .115, -.030), (1.420, .093, .130, -.055), (1.460, .108, .138, -.075),
         (1.500, .118, .141, -.088), (1.550, .125, .142, -.095), (1.600, .127, .140, -.098), (1.650, .121, .130, -.095),
         (1.700, .103, .108, -.080), (1.740, .070, .075, -.052), (1.757, .038, .045, -.025)],
    basAlt=(.045, 1.361), basUst=(.010, 1.763),
    gozX=.066, gozY=.116, gozZ=1.590, gozR=.038, bebekR=.0125,
    boyun=[(1.215, .056, .010), (1.265, .050, .012), (1.310, .047, .016), (1.355, .046, .022), (1.410, .050, .026)],
    # Gövde (üst giysi): z, yarı en, yarı derinlik, y
    govde=[(1.290, .062, .056, .010), (1.280, .092, .066, .006), (1.255, .132, .084, .002), (1.197, .150, .102, .000), (1.136, .152, .112, .002),
           (1.060, .156, .122, .006), (.980, .165, .135, .010), (.900, .175, .150, .012), (.840, .183, .160, .012), (.795, .187, .165, .012)],
    kolZ=1.197, kolagzi=.290, kolR=.052, omuzX=.150, dirsekX=.405, bilekX=.570, elBoy=.180,
    # Alt giysi: z, yarı en, yarı derinlik, y
    kalca=[(.860, .150, .128, .010), (.800, .166, .148, .010), (.750, .168, .152, .008), (.700, .164, .142, .004)],
    agZ=.662, bacakX=.106, paca=.532, pacaR=.062, kalcaEklemZ=.735, dizZ=.440, bilekZ=.095,
)


# ---------------------------------------------------------------- Yardımcılar
def yumusak(a, b, x):
    t = min(1.0, max(0.0, (x - a) / (b - a)))
    return t * t * (3 - 2 * t)


def ara(tablo, z):
    """Tabloda (ilk sütun z) yumuşak ara değer (Catmull-Rom)."""
    t = sorted(tablo)
    if z <= t[0][0]: return t[0][1:]
    if z >= t[-1][0]: return t[-1][1:]
    i = max(k for k in range(len(t) - 1) if t[k][0] <= z)
    p = [t[max(0, i - 1)], t[i], t[i + 1], t[min(len(t) - 1, i + 2)]]
    u = (z - p[1][0]) / (p[2][0] - p[1][0])
    c = []
    for k in range(1, len(p[1])):
        m1 = (p[2][k] - p[0][k]) / max(1e-6, p[2][0] - p[0][0]) * (p[2][0] - p[1][0])
        m2 = (p[3][k] - p[1][k]) / max(1e-6, p[3][0] - p[1][0]) * (p[2][0] - p[1][0])
        c.append((2*u**3 - 3*u**2 + 1) * p[1][k] + (u**3 - 2*u**2 + u) * m1 + (-2*u**3 + 3*u**2) * p[2][k] + (u**3 - u**2) * m2)
    return c


class Yapici:
    """bmesh'e parça ekler; her yüze parça ve renk yazar. Her parça kendi başına kapalıdır."""

    def __init__(self):
        self.bm = bmesh.new()
        self.parca = self.bm.faces.layers.int.new("parca")
        self.renk = self.bm.faces.layers.int.new("renk")
        self.adlar, self.renkler, self.keskin = [], list(RENK), set()

    def yuz(self, vs, parca, renk):
        if parca not in self.adlar: self.adlar.append(parca)
        f = self.bm.faces.new(vs)
        f[self.parca], f[self.renk], f.smooth = self.adlar.index(parca), self.renkler.index(renk), True
        return f

    def halka(self, noktalar):
        return [self.bm.verts.new(p) for p in noktalar]

    def bagla(self, a, b, parca, renk):
        n = len(a)
        for j in range(n):
            self.yuz((a[j], a[(j + 1) % n], b[(j + 1) % n], b[j]), parca, renk(j) if callable(renk) else renk)

    def kapat(self, h, uc, parca, renk):
        k = self.bm.verts.new(uc)
        for j in range(len(h)):
            self.yuz((h[j], h[(j + 1) % len(h)], k), parca, renk(j) if callable(renk) else renk)

    def loft(self, halkalar, parca, renk, bas=None, son=None):
        hv = [self.halka(h) for h in halkalar]
        for a, b in zip(hv, hv[1:]): self.bagla(a, b, parca, renk)
        if bas is not None: self.kapat(hv[0], bas, parca, renk)
        if son is not None: self.kapat(hv[-1], son, parca, renk)
        return hv

    def kure(self, m, parca, renk, u, v):
        """Birim küreyi m dönüşümüyle ekler; kutup ekseni z."""
        hs = [[m @ Vector((math.sin(math.pi*i/v) * math.sin(2*math.pi*j/u), math.sin(math.pi*i/v) * math.cos(2*math.pi*j/u), math.cos(math.pi*i/v)))
               for j in range(u)] for i in range(1, v)]
        self.loft(hs, parca, renk, m @ Vector((0, 0, 1)), m @ Vector((0, 0, -1)))


def cember(c, X, Y, rx, ry, n, faz=0.0):
    return [c + X * (rx * math.sin(2*math.pi*j/n + faz)) + Y * (ry * math.cos(2*math.pi*j/n + faz)) for j in range(n)]


def olcekle(m, x, y, z):
    return m @ Matrix.Diagonal((x, y, z, 1))


EX, EY, EZ = Vector((1, 0, 0)), Vector((0, 1, 0)), Vector((0, 0, 1))


# ---------------------------------------------------------------- Baş
def bas_noktasi(O, z, aci, pay=0.0):
    rx, on, arka = ara(O["bas"], z)
    # Önü ve arkası farklı derin yumurta kesit; en geniş yer y = 0.02 çizgisi
    s, c = math.sin(aci), math.cos(aci)
    yc = min(.02, (on + arka) / 2) if z > 1.40 else (on + arka) / 2
    return Vector(((rx + pay) * s, yc + ((on - yc + pay) if c > 0 else (yc - arka + pay)) * c, z))


def bas(y, O, Y, K):
    n, m = Y["bas"], Y["basSatir"]
    alt, ust = O["bas"][0][0], O["bas"][-1][0]
    # Satırlar: sakal çizgisi tam bir satıra oturur ve yüzün çevresinde kıvrılır
    zs = sorted([alt + (ust - alt) * (0.5 - 0.5 * math.cos(math.pi * i / (m - 1))) * 1.0 for i in range(m)])
    ks = min(range(m), key=lambda i: abs(zs[i] - 1.487))
    zs[ks] = 1.487

    def cizgi(a):
        a = abs((a + math.pi) % (2 * math.pi) - math.pi)
        return -.014 * (1 - yumusak(.35, .75, a)) - .018 * (yumusak(.35, .7, a) - yumusak(.7, 1.15, a)) + .062 * yumusak(.8, 1.45, a)
    hv = []
    for z in zs:
        w = math.exp(-((z - zs[ks]) / .055) ** 2)
        hv.append(y.halka([bas_noktasi(O, z + w * cizgi(2*math.pi*j/n), 2*math.pi*j/n) for j in range(n)]))

    for i in range(m - 1):
        y.bagla(hv[i], hv[i + 1], "bas", "sakal" if K["sakal"] and i < ks else "ten")
    y.kapat(hv[0], (0, *O["basAlt"]), "bas", "sakal" if K["sakal"] else "ten")
    y.kapat(hv[-1], (0, *O["basUst"]), "bas", "ten")
    # Boyun: iki ucu gövdenin ve başın içinde
    b = O["boyun"]
    y.loft([cember(Vector((0, yy, z)), EX, EY, r, r * .92, Y["uzuv"]) for z, r, yy in b], "boyun", "ten",
           (0, b[0][2], b[0][0] - .01), (0, b[-1][2], b[-1][0] + .01))
    # Burun: kaşların arasından öne inen damla
    nb = Y["burun"]
    yol = [(.122, 1.612, .009, .009), (.139, 1.590, .014, .014), (.155, 1.562, .019, .018), (.170, 1.533, .025, .023), (.178, 1.507, .0285, .026),
           (.177, 1.488, .0235, .020), (.174, 1.476, .013, .011)]
    y.loft([cember(Vector((0, yy, z)), EX, (EY * .8 + EZ * .6 * (1 if i < 4 else .4)).normalized(), rx, ry, nb) for i, (yy, z, rx, ry) in enumerate(yol)],
           "burun", "tenGolge", (0, .112, 1.622), (0, .172, 1.471))
    # Kulak, kaş, ağız
    for s in (1, -1):
        m4 = Matrix.Translation((s * .131, .012, 1.553)) @ Matrix.Rotation(s * -.35, 4, 'Z') @ Matrix.Rotation(s * .12, 4, 'Y')
        y.kure(olcekle(m4, .016, .026, .038), "kulak", "ten", *Y["kulak"])
        kas = []
        for i in range(5):
            t = i / 4
            x = .032 + .062 * t
            p = bas_noktasi(O, 1.641 + .007 * math.sin(math.pi * t) - .004 * t, math.asin(min(.95, x / .122)), .004)
            p.x *= s
            r = .0095 * (.7 + .5 * math.sin(math.pi * (t * .8 + .12)))
            kas.append(cember(p, EY, EZ, .008, r, Y["kas"]))
        y.loft(kas, "kas", "kas", kas_uc(kas[0], kas[1]), kas_uc(kas[-1], kas[-2]))
    agiz = []
    for i in range(7):
        a = -.31 + .62 * i / 6
        p = bas_noktasi(O, 1.443 - .002 * (abs(i - 3) / 3) ** 2, a, .0005)
        agiz.append(cember(p, EY, EZ, .0035, .0045 if 0 < i < 6 else .003, 4))
    y.loft(agiz, "agiz", "dudak", kas_uc(agiz[0], agiz[1]), kas_uc(agiz[-1], agiz[-2]))


def kas_uc(a, b):
    ca, cb = sum(a, Vector()) / len(a), sum(b, Vector()) / len(b)
    return ca + (ca - cb).normalized() * .004


def gozler(y, O, Y):
    r = O["gozR"]
    for s, ad in ((1, "R"), (-1, "L")):
        c = Vector((s * O["gozX"], O["gozY"], O["gozZ"]))
        d = Vector((s * .30, 1, 0)).normalized()
        q = d.to_track_quat('Z', 'Y').to_matrix().to_4x4()
        y.kure(Matrix.Translation(c) @ q @ Matrix.Scale(r, 4), "goz" + ad, "gozaki", *Y["goz"])
        p = Vector((s * .06, 1, -.02)).normalized()
        q = p.to_track_quat('Z', 'Y').to_matrix().to_4x4()
        y.kure(olcekle(Matrix.Translation(c + p * (r * .93)) @ q, O["bebekR"], O["bebekR"], .0042), "bebek" + ad, "bebek", *Y["bebek"])
        # Kapak: gözün arkasında bekleyen yarım kubbe; kemik öne çevirince göz kapanır
        n, rk = Y["kapak"], r * 1.07
        yan = EX
        eks = (Matrix.Rotation(math.radians(62), 3, 'X') @ EZ)
        on = eks.cross(yan).normalized()
        hs = [cember(c + eks * (rk * math.sin(e)), yan, on, rk * math.cos(e), rk * math.cos(e), n) for e in (0, .5, 1.05)]
        y.loft(hs, "kapak" + ad, "tenGolge", c - eks * .001, c + eks * rk)


# ---------------------------------------------------------------- Saç
def dagink_sac(y, O, Y):
    """Tek kabuk + iri tutamlar; düz gölgeli."""
    n, m = Y["bas"], Y["sacSatir"]

    def alt_cizgi(a):
        a = abs((a + math.pi) % (2 * math.pi) - math.pi)
        z = 1.683 - .012 * yumusak(.2, .7, a)
        z += (1.590 - 1.671) * yumusak(.85, 1.12, a)          # şakak
        z += .020 * yumusak(1.45, 1.70, a)                    # kulak üstü
        return z + (1.428 - 1.610) * yumusak(1.75, 2.35, a)   # ense

    def pay(a):
        a = abs((a + math.pi) % (2 * math.pi) - math.pi)
        return .013 + .024 * yumusak(1.4, 2.6, a)
    hv = []
    for i in range(1, m + 1):
        t = i / m
        h = []
        for j in range(n):
            a = 2 * math.pi * j / n
            za = alt_cizgi(a) + (.009 if j % 2 else -.007)
            z = 1.757 - (1.757 - za) * t ** 1.45
            p = bas_noktasi(O, z, a, pay(a) * (.75 + .25 * math.sin(math.pi * t)))
            p.z += .030 * (1 - t) ** 1.2
            h.append(p)
        hv.append(y.halka(h))
    y.kapat(hv[0], (0, .002, 1.797), "sac", "sac")
    for a, b in zip(hv, hv[1:]): y.bagla(a, b, "sac", "sac")
    ic = y.halka([bas_noktasi(O, alt_cizgi(2*math.pi*j/n) + .012, 2*math.pi*j/n, -.006) for j in range(n)])
    y.bagla(hv[-1], ic, "sac", "sac")
    y.kapat(ic, (0, .01, 1.68), "sac", "sac")
    # Tutamlar: açı°, z, boy, en, yön (dışa, yana, yukarı)
    tut = [(-34, 1.708, .066, .040, (.5, .55, -.75)), (-14, 1.716, .066, .044, (.55, .6, -.70)), (8, 1.716, .064, .044, (.55, .65, -.62)),
           (28, 1.708, .056, .040, (.6, .7, -.45)), (50, 1.695, .058, .040, (.5, .5, -.8)), (-54, 1.692, .060, .040, (.45, .1, -.9)),
           (-78, 1.655, .062, .038, (.45, -.2, -.9)), (78, 1.655, .062, .038, (.45, .2, -.9)),
           (-20, 1.762, .058, .036, (.1, -.5, 1)), (35, 1.768, .066, .034, (.1, .35, 1)), (75, 1.762, .050, .032, (.35, .5, .8)),]
    # Arka: üst üste binen üç sıra geniş tutam
    for z, boy, en, dis, aci in ((1.715, .125, .085, .42, (105, 142, 180, 218, 255)), (1.640, .120, .085, .34, (122, 161, 199, 238)),
                                 (1.560, .110, .080, .26, (142, 180, 218)), (1.610, .085, .055, .40, (100, 260))):
        tut += [(a, z, boy, en, (dis, .10 if a < 180 else -.10 if a > 180 else 0, -1)) for a in aci]
    for der, z, boy, en, (dis, yan, yuk) in tut:
        a = math.radians(der)
        N = Vector((math.sin(a), math.cos(a), 0))
        S = Vector((math.cos(a), -math.sin(a), 0))
        z0 = min(z, 1.750)
        kok = bas_noktasi(O, z0, a, pay(a) - .010) + EZ * (z - z0)
        D = (N * dis + S * yan + EZ * yuk).normalized()
        W = D.cross(N if abs(D.dot(N)) < .9 else EZ).normalized()
        U = W.cross(D).normalized()
        if U.dot(N) < 0: U = -U
        k0 = kok - D * boy * .30
        k1 = kok + D * boy * .30 + U * .006
        h = [[k0 + W*en*.5, k0 + U*.017, k0 - W*en*.5, k0 - U*.012], [k1 + W*en*.42, k1 + U*.013, k1 - W*en*.42, k1 - U*.010]]
        h = [k[:Y["tutam"]] for k in h]
        y.loft(h, "sac", "sac", k0 - D * .004, kok + D * boy)
    y.keskin.add("sac")


# ---------------------------------------------------------------- Giysiler
def ust_giysi(y, O, Y):
    n, a = Y["govde"], Y["kolDelik"]
    satir = [r for r in O["govde"] if Y["ara"] or r[0] not in (.840,)]
    if Y["ara"]:
        ek = [(z, *ara(O["govde"], z)) for z in (1.098, 1.020)]
        satir = sorted(satir + ek, reverse=True)
    hv = [y.halka(cember(Vector((0, yy, z)), EX, EY, rx, ry, n)) for z, rx, ry, yy in satir]
    ust = next(i for i, r in enumerate(satir) if r[0] == 1.255)
    alt = next(i for i, r in enumerate(satir) if r[0] == 1.136)
    q = n // 4
    delik = {(i, (s * q + k) % n) for s in (1, 3) for k in range(-a // 2, a // 2) for i in range(ust, alt)}
    for i in range(len(hv) - 1):
        for j in range(n):
            if (i, j) in delik: continue
            y.yuz((hv[i][j], hv[i][(j + 1) % n], hv[i + 1][(j + 1) % n], hv[i + 1][j]), "ust", "ust")
    # Yaka ve etek: içeri kıvrılıp kapanır
    z, rx, ry, yy = satir[0]
    ic = y.halka(cember(Vector((0, yy, z - .004)), EX, EY, rx - .010, ry - .010, n))
    y.bagla(hv[0], ic, "ust", "ust"); y.kapat(ic, (0, yy, z - .03), "ust", "ust")
    z, rx, ry, yy = satir[-1]
    ic = y.halka(cember(Vector((0, yy, z + .002)), EX, EY, rx - .014, ry - .014, n))
    y.bagla(hv[-1], ic, "ust", "ust"); y.kapat(ic, (0, yy, z + .05), "ust", "ust")
    # Kollar: gövdedeki açıklığın kenarına kaynar
    for s, m in ((1, q), (-1, 3 * q)):
        yon = 1 if s > 0 else -1
        kenar = [hv[ust][(m - k * yon) % n] for k in range(0, a // 2 + 1)]
        kenar += [hv[i][(m - a // 2 * yon) % n] for i in range(ust + 1, alt)]
        kenar += [hv[alt][(m - k * yon) % n] for k in range(a // 2, -a // 2 - 1, -1)]
        kenar += [hv[i][(m + a // 2 * yon) % n] for i in range(alt - 1, ust, -1)]
        kenar += [hv[ust][(m + k * yon) % n] for k in range(a // 2, 0, -1)]
        N = len(kenar)
        onceki = kenar

        def hal(x, rz, ry):
            return [Vector((s * x, ry * math.sin(2*math.pi*j/N), O["kolZ"] + rz * math.cos(2*math.pi*j/N))) for j in range(N)]
        xs = [(.178, .056, .062), (.205, .054, .056), (.245, .052, .053), (O["kolagzi"], .053, .053)]
        if Y["ara"]: xs.insert(2, (.225, .053, .054))
        for x, rz, ry in xs:
            h = y.halka(hal(x, rz, ry)); y.bagla(onceki, h, "ust", "ust"); onceki = h
        h = y.halka(hal(O["kolagzi"] - .002, .042, .042)); y.bagla(onceki, h, "ust", "ust")
        y.kapat(h, (s * (O["kolagzi"] - .04), 0, O["kolZ"]), "ust", "ust")


def alt_giysi(y, O, Y):
    n = Y["govde"]
    satir = list(O["kalca"])
    if Y["ara"]: satir = sorted(satir + [(.725, *ara(O["kalca"], .725))], reverse=True)
    hv = [y.halka(cember(Vector((0, yy, z)), EX, EY, rx, ry, n)) for z, rx, ry, yy in satir]
    for a, b in zip(hv, hv[1:]): y.bagla(a, b, "alt", "alt")
    y.kapat(hv[0], (0, satir[0][3], satir[0][0] + .01), "alt", "alt")
    son, yar = hv[-1], n // 2
    ag = [y.bm.verts.new((0, yy, O["agZ"] + dz)) for yy, dz in ((.055, .004), (0, 0), (-.050, .004))]
    for s in (1, -1):
        # Bacak halkası: yarım kalça halkası + ağ çizgisi
        dis = [son[(s * k) % n] for k in range(yar + 1)]
        halka = dis + ag[::-1]
        N = len(halka)
        ac = [math.pi * k / yar * .86 for k in range(yar + 1)] + [math.pi * (.86 + 1.14 * k / 4) for k in (1, 2, 3)]
        ac = [t + .07 * math.pi for t in ac]
        onceki = halka
        zs = [.655, .610, O["paca"]] if not Y["ara"] else [.665, .630, .580, O["paca"]]
        for z in zs:
            t = (O["agZ"] - z) / (O["agZ"] - O["paca"])
            r = O["pacaR"] + .010 * (1 - t)
            c = Vector((s * (O["bacakX"] - .010 * (1 - max(0, t))), .002, z))
            h = y.halka([c + Vector((s * r * math.sin(t2), r * 1.08 * math.cos(t2), 0)) for t2 in ac])
            y.bagla(onceki, h, "alt", "alt"); onceki = h
        c = Vector((s * O["bacakX"], .002, O["paca"] + .002))
        h = y.halka([c + Vector((s * .046 * math.sin(t2), .050 * math.cos(t2), 0)) for t2 in ac])
        y.bagla(onceki, h, "alt", "alt"); y.kapat(h, c + EZ * .04, "alt", "alt")


# ---------------------------------------------------------------- Kol, el, bacak, ayak, terlik
def kollar(y, O, Y):
    n, z = Y["uzuv"], O["kolZ"]
    D, B = O["dirsekX"], O["bilekX"]
    for s in (1, -1):
        def hal(x, rz, ry, yy=0.0, dz=0.0): return [Vector((s * x, yy + ry * math.cos(2*math.pi*j/n), z + dz + rz * math.sin(2*math.pi*j/n))) for j in range(n)]
        k = [(.250, .034, .034), (D - .035, .031, .031), (D, .030, .031), (D + .035, .029, .029), (.505, .026, .026), (B - .02, .0235, .025), (B + .010, .023, .028)]
        if Y["ara"]: k.insert(1, (.325, .0325, .0325))
        # El: yassılaşan eldiven, avuç aşağı bakar
        e = O["elBoy"]
        k += [(B + e*.27, .021, .041, .003, -.002), (B + e*.62, .018, .041, .001, -.006), (B + e*.90, .013, .027, -.003, -.010)]
        y.loft([hal(*r) for r in k], "kol", "ten", (s * .22, 0, z), (s * (B + e), -.004, z - .012))
        # Başparmak: avucun önünden çıkan ayrı kapsül
        p0, p1 = Vector((s * (B + e*.20), .018, z - .003)), Vector((s * (B + e*.55), .068, z - .008))
        ek = (p1 - p0).normalized(); X = ek.cross(EZ).normalized(); Z = X.cross(ek)
        y.loft([cember(p0.lerp(p1, t), X, Z, r, r * .92, Y["basparmak"]) for t, r in ((0, .014), (.72, .0145), (.95, .009))],
               "kol", "ten", p0 - ek * .006, p1 + ek * .004)


def bacaklar(y, O, Y, K):
    n, na = Y["uzuv"], Y["ayak"]
    ac = .20
    for s in (1, -1):
        bx = s * (O["bacakX"] + .002)
        # Ayak yönü hafif dışa
        F = Vector((s * math.sin(ac), math.cos(ac), 0)); X = Vector((math.cos(ac), -s * math.sin(ac), 0))
        dz = O["dizZ"]
        k = [(.560, .040), (dz + .040, .0365), (dz, .0355), (dz - .040, .034), (.250, .0305), (O["bilekZ"] + .015, .0275)]
        hs = [cember(Vector((bx, .002, z)), EX, EY, r, r, n) for z, r in k]
        # Topuktan öne dönen ayak: aynı halka sayısı, kesintisiz yüzey
        c0 = Vector((bx, .002, 0))
        for (ile, z, egim, rx, ry) in ((.004, .078, 18, .031, .036), (.030, .054, 54, .037, .036), (.085, .042, 82, .041, .021), (.122, .038, 90, .038, .016), (.146, .035, 90, .028, .0115)):
            e = math.radians(egim)
            Yk = F * math.cos(e) + EZ * math.sin(e)
            hs.append(cember(c0 + F * ile + EZ * z, X, Yk, rx, ry, n))
        y.loft(hs, "bacak", "ten", (bx, .002, .61), c0 + F * .155 + EZ * .034)
        # Topuk
        m4 = Matrix.Translation(c0 - F * .010 + EZ * .050) @ Matrix.Rotation(-s * ac, 4, 'Z')
        y.kure(olcekle(m4, .0305, .033, .028), "bacak", "ten", na, 4 if not Y["ara"] else 5)
        if K["ayak"] == "terlik": terlik(y, Y, c0, F, X)


def terlik(y, Y, c0, F, X):
    n = Y["ayak"] + 4
    def iz(z, pay): # taban izi: önde geniş, topukta dar
        h = []
        for j in range(n):
            t = 2 * math.pi * j / n
            en = .043 + .008 * math.cos(t)
            h.append(c0 + F * (.047 + (.112 + pay) * math.cos(t)) + X * ((en + pay) * math.sin(t)) + EZ * z)
        return h
    y.loft([iz(.000, -.003), iz(.017, 0), iz(.024, -.004)], "terlik", "terlik", c0 + F * .047, c0 + F * .047 + EZ * .024)
    # Bant: parmak arasından iki yana inen iki kol
    uc = c0 + F * .110 + EZ * .060
    for s in (1, -1):
        yol = [c0 + F * .122 + EZ * .045, uc, c0 + F * .086 + X * s * .024 + EZ * .062, c0 + F * .058 + X * s * .041 + EZ * .049, c0 + F * .036 + X * s * .046 + EZ * .018]
        hs = []
        for i, p in enumerate(yol):
            T = (yol[min(i + 1, 4)] - yol[max(i - 1, 0)]).normalized()
            A = T.cross(EZ if abs(T.z) < .9 else F).normalized(); B = A.cross(T)
            hs.append(cember(p, A, B, .0080, .0060, Y["bant"]))
        y.loft(hs, "bant", "terlikBant", yol[0] - EZ * .002, yol[-1] - EZ * .002)


# ---------------------------------------------------------------- İskelet
# Bütün insanlarda aynı kemik adları; konumlar ölçüden gelir. Unity'de Humanoid (KarakterIceAktarici eşler).
def kemikler(O):
    kz = O["kolZ"]
    k = [("Kalca", None, (0, .005, .760), (0, .005, .860)), ("Omurga", "Kalca", (0, .005, .860), (0, .005, 1.020)),
         ("Gogus", "Omurga", (0, .005, 1.020), (0, .008, 1.235)), ("Boyun", "Gogus", (0, .010, 1.235), (0, .024, 1.385)),
         ("Bas", "Boyun", (0, .024, 1.385), (0, .024, 1.760))]
    for s, t in ((1, "_R"), (-1, "_L")):
        bx = s * (O["bacakX"] + .002)
        k += [("Omuz" + t, "Gogus", (s * .035, .005, kz + .012), (s * O["omuzX"], 0, kz)), ("UstKol" + t, "Omuz" + t, (s * O["omuzX"], 0, kz), (s * O["dirsekX"], -.002, kz)),
              ("AltKol" + t, "UstKol" + t, (s * O["dirsekX"], -.002, kz), (s * O["bilekX"], 0, kz)), ("El" + t, "AltKol" + t, (s * O["bilekX"], 0, kz), (s * (O["bilekX"] + .10), 0, kz)),
              ("Esya" + t, "El" + t, (s * (O["bilekX"] + .085), .010, kz - .025), (s * (O["bilekX"] + .085), .060, kz - .025)),
              ("UstBacak" + t, "Kalca", (bx * .92, .002, O["kalcaEklemZ"]), (bx, .006, O["dizZ"])), ("AltBacak" + t, "UstBacak" + t, (bx, .006, O["dizZ"]), (bx, .002, O["bilekZ"])),
              ("Ayak" + t, "AltBacak" + t, (bx, .002, O["bilekZ"]), (bx + s * .020, .100, .035)), ("Parmak" + t, "Ayak" + t, (bx + s * .020, .100, .035), (bx + s * .030, .150, .030)),
              ("GozKapak" + t, "Bas", (s * O["gozX"], O["gozY"], O["gozZ"]), (s * O["gozX"], O["gozY"] + .05, O["gozZ"]))]
    return k


def iskelet_kur(O):
    arm = bpy.data.armatures.new("Iskelet")
    ia = bpy.data.objects.new("Iskelet", arm)
    bpy.context.scene.collection.objects.link(ia)
    bpy.context.view_layer.objects.active = ia
    bpy.ops.object.mode_set(mode='EDIT')
    for ad, ust, a, b in kemikler(O):
        e = arm.edit_bones.new(ad); e.head, e.tail = a, b
        if ust: e.parent = arm.edit_bones[ust]
    bpy.ops.object.mode_set(mode='OBJECT')
    return ia


def agirlik(O, parca, p):
    """Parça ve konumdan kemik ağırlığı; en çok 3 kemik."""
    t = "_R" if p.x > 0 else "_L"
    x, z = abs(p.x), p.z
    if parca in ("bas", "burun", "kulak", "kas", "agiz", "sac") or parca[:3] in ("goz", "beb"): return {"Bas": 1}
    if parca[:5] == "kapak": return {"GozKapak_" + parca[-1]: 1}
    if parca == "boyun":
        b, g = yumusak(1.33, 1.40, z), 1 - yumusak(1.215, 1.275, z)
        return {"Bas": b, "Boyun": max(0, 1 - b - g), "Gogus": g}
    if parca == "kol":
        a, e = yumusak(O["dirsekX"] - .045, O["dirsekX"] + .045, x), yumusak(O["bilekX"] - .030, O["bilekX"] + .030, x)
        return {"UstKol" + t: 1 - a, "AltKol" + t: a * (1 - e), "El" + t: a * e}
    if parca in ("terlik", "bant"):
        w = yumusak(.085, .125, p.y); return {"Ayak" + t: 1 - w, "Parmak" + t: w}
    if parca == "bacak":
        d, b = 1 - yumusak(O["dizZ"] - .050, O["dizZ"] + .050, z), 1 - yumusak(O["bilekZ"] - .020, O["bilekZ"] + .035, z)
        u = yumusak(.085, .125, p.y) * b
        return {"UstBacak" + t: 1 - d, "AltBacak" + t: d * (1 - b), "Ayak" + t: d * b * (1 - u), "Parmak" + t: d * b * u}
    if parca == "ust":
        kol = yumusak(.105, .205, x) * yumusak(1.07, 1.15, z)
        g, k = yumusak(.970, 1.090, z), 1 - yumusak(.815, .930, z)
        return {"UstKol" + t: kol, "Gogus": g * (1 - kol), "Omurga": (1 - g) * (1 - k) * (1 - kol), "Kalca": k * (1 - g) * (1 - kol)}
    if parca == "alt":
        yan = yumusak(-.02, .05, x)
        b = (1 - yumusak(.640, .790, z)) * (.5 + .5 * yan)
        if x < .004: return {"Kalca": 1 - b * .8, "UstBacak_R": b * .4, "UstBacak_L": b * .4}
        return {"Kalca": 1 - b, "UstBacak" + t: b}
    raise KeyError(parca)


# ---------------------------------------------------------------- Üretim
KADRO = {
    "HamakBaba01": dict(sakal=True, sac=dagink_sac, ayak="terlik"),
}


def materyal():
    img = bpy.data.images.load(PALET_YOLU, check_existing=True)
    m = bpy.data.materials.new("Karakter"); m.use_nodes = True
    nt = m.node_tree
    b = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED')
    tx = nt.nodes.new('ShaderNodeTexImage'); tx.image, tx.interpolation = img, 'Closest'
    nt.links.new(tx.outputs[0], b.inputs[0]); b.inputs['Roughness'].default_value = .9
    return m


def uret(ad, ucgen, olcu=None):
    O, Y, K = dict(OLCU, **(olcu or {})), YOGUNLUK[ucgen], KADRO[ad]
    y = Yapici()
    bas(y, O, Y, K); gozler(y, O, Y); K["sac"](y, O, Y); ust_giysi(y, O, Y); alt_giysi(y, O, Y); kollar(y, O, Y); bacaklar(y, O, Y, K)
    bm = y.bm
    for v in [v for v in bm.verts if not v.link_faces]: bm.verts.remove(v)   # kol açıklığının ortası
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    uv = bm.loops.layers.uv.new("UVMap")
    for f in bm.faces:
        s, k = RENK[y.renkler[f[y.renk]]]
        for l in f.loops: l[uv].uv = ((k * 16 + 8) / 256, 1 - (s * 16 + 8) / 256)
    # Keskin kenar: renk sınırı değil biçim kırığı (kol ağzı, etek, taban) ve saç yüzeyleri. Sakal çizgisi yumuşak kalır.
    for e in bm.edges:
        if len(e.link_faces) != 2: continue
        esik = 14 if y.adlar[e.link_faces[0][y.parca]] in y.keskin else 52
        if e.calc_face_angle(0) > math.radians(esik): e.smooth = False
    # Denetim: açık kenar, dişli renk sınırı, parça başına üçgen
    acik = sum(1 for e in bm.edges if len(e.link_faces) != 2)
    disli = sum(1 for f in bm.faces if sum(1 for e in f.edges for g in e.link_faces if g is not f and g[y.renk] != f[y.renk]) >= 2)
    say = {}
    for f in bm.faces: say[y.adlar[f[y.parca]]] = say.get(y.adlar[f[y.parca]], 0) + len(f.verts) - 2
    bm.verts.index_update()
    parca = {v.index: y.adlar[v.link_faces[0][y.parca]] for v in bm.verts}
    me = bpy.data.meshes.new(ad); bm.to_mesh(me); bm.free()
    me.materials.append(materyal())
    ob = bpy.data.objects.new(ad, me); bpy.context.scene.collection.objects.link(ob)
    ia = iskelet_kur(O)
    for v in me.vertices:
        w = {k: a for k, a in agirlik(O, parca[v.index], v.co).items() if a > .004}
        top = sum(w.values())
        for k, a in w.items(): (ob.vertex_groups.get(k) or ob.vertex_groups.new(name=k)).add([v.index], a / top, 'REPLACE')
    ob.parent = ia
    ob.modifiers.new("Iskelet", 'ARMATURE').object = ia
    print("INSAN", ad, ucgen, "üçgen", sum(say.values()), "nokta", len(me.vertices), "açık kenar", acik, "dişli yüz", disli,
          "en çok kemik", max(len(v.groups) for v in me.vertices), "boy %.3f" % max(v.co.z for v in me.vertices))
    print("PARCA", sorted(say.items(), key=lambda t: -t[1]))
    return ob, ia


def fbx_yaz(yol, nesneler):
    for o in bpy.data.objects: o.select_set(o in nesneler)
    bpy.context.view_layer.objects.active = nesneler[0]
    bpy.ops.export_scene.fbx(filepath=yol, use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y',
                             bake_space_transform=True, add_leaf_bones=False, use_triangles=True, object_types={'ARMATURE', 'MESH'}, bake_anim=False)


def temizle():
    bpy.ops.wm.read_factory_settings(use_empty=True) if bpy.app.background else None


if __name__ == "__main__" and "--" in sys.argv:
    a = sys.argv[sys.argv.index("--") + 1:]
    temizle()
    nesneler = uret(a[0], int(a[1]))
    fbx_yaz(os.path.abspath(a[2]), list(nesneler))
