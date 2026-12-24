# Storky · İnsan üretici (ortak insan gövdesi, B tarzı "Leylek kuzeni")
#
# Bu dosya gövdeyi, yüzü, iskeleti ve üretimi kurar; saç, şapka, giysi ve aksesuar InsanParca.py'dedir,
# kişiler InsanKadro.py'dedir. Blender'da arka planda çalıştırılır (InsanKadro.py'nin başına bak).
#
# Bütün parçalar tek "temel gövde" ölçüsünde kurulur; siluet (erkek, kadın, iri, çocuk, yaşlı) ve boy farkı en sonda
# Bukum ile verilir. Böylece her saç ve giysi her siluete oturur, bütün insanlar aynı iskeleti paylaşır.
# Her giysi, saç, göz ayrı kapalı parçadır; renk parça kurulurken verilir, sonradan boya dağıtılmaz.
# Model +Y'ye bakar, sağı +X'tir (_R), ayakların ortası (0, 0, 0). Ölçüler metre. Açı: 0 ön, +90° kişinin sağı.

import bpy, bmesh, math, os
from mathutils import Vector, Matrix

KLASOR = os.path.dirname(os.path.abspath(__file__))
PALET_YOLU = os.path.normpath(os.path.join(KLASOR, "../../UnityProject/Assets/_Game/Textures/Palet_Karakter.png"))

# ---------------------------------------------------------------- Yoğunluk (yatay bölme sayıları)
Y = dict(govde=12, kolDelik=2, bas=16, basSatir=9, uzuv=7, goz=(10, 7), bebek=(8, 3), kapak=10, burun=7, kulak=(8, 4), ayak=7, basparmak=5, kas=4)

# ---------------------------------------------------------------- Temel ölçüler (referans: HamakBaba01_Konsept_01)
O = dict(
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
    # Gövdenin altında önlük, ceket eteği gibi sarkan parçaların izlediği dış çizgi
    sarkan=[(.740, .184, .164, .010), (.660, .180, .160, .006), (.560, .178, .152, .004), (.480, .178, .146, .003)],
    kolZ=1.197, kolagzi=.290, omuzX=.150, dirsekX=.405, bilekX=.570, elBoy=.180,
    # Alt giysi: z, yarı en, yarı derinlik, y
    kalca=[(.860, .150, .128, .010), (.800, .166, .148, .010), (.750, .168, .152, .008), (.700, .164, .142, .004)],
    # Üst giysinin dışından bağlanan pantolon ve tulum
    kalcaDis=[(.915, .178, .154, .012), (.860, .187, .166, .012), (.800, .190, .170, .010), (.750, .184, .164, .008), (.700, .172, .148, .004)],
    agZ=.662, bacakX=.106, paca=.532, pacaR=.062, kalcaEklemZ=.735, dizZ=.440, bilekZ=.095,
)
O["beden"] = O["govde"] + O["sarkan"]
EX, EY, EZ = Vector((1, 0, 0)), Vector((0, 1, 0)), Vector((0, 0, 1))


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


def acisal(a):
    """Açıyı önden uzaklığa çevirir: 0 ön, pi arka."""
    return abs((a + math.pi) % (2 * math.pi) - math.pi)


class Yapici:
    """bmesh'e parça ekler; her yüze parça ve renk yazar. Her parça kendi başına kapalıdır."""

    def __init__(self, tablo):
        self.bm = bmesh.new()
        self.parca = self.bm.faces.layers.int.new("parca")
        self.renk = self.bm.faces.layers.int.new("renk")
        self.tablo, self.adlar, self.renkler, self.keskin = dict(tablo), [], [], set()

    def hucre(self, r):
        """Renk adı ya da doğrudan (satır, sütun)."""
        h = self.tablo[r] if isinstance(r, str) else tuple(r)
        if h not in self.renkler: self.renkler.append(h)
        return self.renkler.index(h)

    def yuz(self, vs, parca, renk):
        if parca not in self.adlar: self.adlar.append(parca)
        f = self.bm.faces.new(vs)
        f[self.parca], f[self.renk], f.smooth = self.adlar.index(parca), self.hucre(renk), True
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
        """Halkaları birbirine bağlar; renk liste ise her halka aralığının rengi ayrıdır."""
        hv = [self.halka(h) for h in halkalar]
        R = (lambda i: renk[min(i, len(renk) - 1)]) if isinstance(renk, list) else (lambda i: renk)
        for i, (a, b) in enumerate(zip(hv, hv[1:])): self.bagla(a, b, parca, R(i))
        if bas is not None: self.kapat(hv[0], bas, parca, R(0))
        if son is not None: self.kapat(hv[-1], son, parca, R(len(hv) - 2))
        return hv

    def boru(self, dis, ic, parca, renk):
        """Kalınlığı olan açık uçlu halka (yaka, şal, bant): dış ve iç halkalar iki uçta birleşir."""
        a, b = [self.halka(h) for h in dis], [self.halka(h) for h in ic]
        R = (lambda i: renk[min(i, len(renk) - 1)]) if isinstance(renk, list) else (lambda i: renk)
        for i in range(len(a) - 1):
            self.bagla(a[i], a[i + 1], parca, R(i)); self.bagla(b[i], b[i + 1], parca, R(i))
        self.bagla(a[0], b[0], parca, R(0)); self.bagla(a[-1], b[-1], parca, R(len(a) - 2))

    def yama(self, dis, ic, parca, renk):
        """İki yüzü ve dört kenarı kapalı levha: dis ve ic aynı boyda nokta ızgarası [satır][sütun]."""
        a, b = [self.halka(s) for s in dis], [self.halka(s) for s in ic]
        R = renk if callable(renk) else (lambda i, j: renk)
        m, n = len(a) - 1, len(a[0]) - 1
        for i in range(m):
            for j in range(n):
                self.yuz((a[i][j], a[i][j + 1], a[i + 1][j + 1], a[i + 1][j]), parca, R(i, j))
                self.yuz((b[i][j], b[i + 1][j], b[i + 1][j + 1], b[i][j + 1]), parca, R(i, j))
            for j, k in ((0, 0), (n, n - 1)): self.yuz((a[i][j], a[i + 1][j], b[i + 1][j], b[i][j]), parca, R(i, k))
        for j in range(n):
            for i, k in ((0, 0), (m, m - 1)): self.yuz((a[i][j], a[i][j + 1], b[i][j + 1], b[i][j]), parca, R(k, j))

    def kure(self, m, parca, renk, u, v):
        """Birim küreyi m dönüşümüyle ekler; kutup ekseni z."""
        hs = [[m @ Vector((math.sin(math.pi*i/v) * math.sin(2*math.pi*j/u), math.sin(math.pi*i/v) * math.cos(2*math.pi*j/u), math.cos(math.pi*i/v)))
               for j in range(u)] for i in range(1, v)]
        self.loft(hs, parca, renk, m @ Vector((0, 0, 1)), m @ Vector((0, 0, -1)))

    def serit(self, yol, normaller, en, kalin, parca, renk):
        """Yol boyunca giden yassı şerit (askı, kravat, bağ); en sayı ya da nokta başına liste."""
        hs = []
        for i, p in enumerate(yol):
            T = (yol[min(i + 1, len(yol) - 1)] - yol[max(i - 1, 0)]).normalized()
            N = normaller[i].normalized(); W = T.cross(N).normalized(); N = W.cross(T)
            e = (en[i] if isinstance(en, (list, tuple)) else en) / 2
            hs.append([p + W*e, p + W*e + N*kalin, p - W*e + N*kalin, p - W*e])
        self.loft(hs, parca, renk, sum(hs[0], Vector()) / 4, sum(hs[-1], Vector()) / 4)


def cember(c, X, Yk, rx, ry, n, faz=0.0):
    return [c + X * (rx * math.sin(2*math.pi*j/n + faz)) + Yk * (ry * math.cos(2*math.pi*j/n + faz)) for j in range(n)]


def olcekle(m, x, y, z):
    return m @ Matrix.Diagonal((x, y, z, 1))


def tasi(x, y, z):
    return Matrix.Translation((x, y, z))


def uc_disi(a, b, pay=.004):
    """a halkasının b'den uzağa bakan uç noktası."""
    ca, cb = sum(a, Vector()) / len(a), sum(b, Vector()) / len(b)
    return ca + (ca - cb).normalized() * pay


def bas_noktasi(z, a, pay=0.0):
    """Başın yüzeyindeki nokta: önü ve arkası farklı derin yumurta kesit; en geniş yer y = 0.02 çizgisi."""
    rx, on, arka = ara(O["bas"], z)
    s, c = math.sin(a), math.cos(a)
    yc = min(.02, (on + arka) / 2) if z > 1.40 else (on + arka) / 2
    return Vector(((rx + pay) * s, yc + ((on - yc + pay) if c > 0 else (yc - arka + pay)) * c, z))


def beden_noktasi(z, a, pay=0.0):
    """Gövdenin (ve altında sarkan parçaların) yüzeyindeki nokta."""
    rx, ry, yy = ara(O["beden"], z)
    return Vector(((rx + pay) * math.sin(a), yy + (ry + pay) * math.cos(a), z))


# ---------------------------------------------------------------- Yüz
def bas(y, K):
    n, m = Y["bas"], Y["basSatir"]
    alt, ust = O["bas"][0][0], O["bas"][-1][0]
    # Satırlar: sakal çizgisi tam bir satıra oturur ve yüzün çevresinde kıvrılır
    zs = sorted([alt + (ust - alt) * (0.5 - 0.5 * math.cos(math.pi * i / (m - 1))) for i in range(m)])
    ks = min(range(m), key=lambda i: abs(zs[i] - 1.487))
    zs[ks] = 1.487

    def cizgi(a):
        a = acisal(a)
        return -.014 * (1 - yumusak(.35, .75, a)) - .018 * (yumusak(.35, .7, a) - yumusak(.7, 1.15, a)) + .062 * yumusak(.8, 1.45, a)
    hv = []
    for z in zs:
        w = math.exp(-((z - zs[ks]) / .055) ** 2)
        hv.append(y.halka([bas_noktasi(z + w * cizgi(2*math.pi*j/n), 2*math.pi*j/n) for j in range(n)]))
    kirli = K.get("kirliSakal")
    for i in range(m - 1): y.bagla(hv[i], hv[i + 1], "bas", "sakal" if kirli and i < ks else "ten")
    y.kapat(hv[0], (0, *O["basAlt"]), "bas", "sakal" if kirli else "ten")
    y.kapat(hv[-1], (0, *O["basUst"]), "bas", "ten")
    # Boyun: iki ucu gövdenin ve başın içinde
    b = O["boyun"]
    y.loft([cember(Vector((0, yy, z)), EX, EY, r, r * .92, Y["uzuv"]) for z, r, yy in b], "boyun", "ten",
           (0, b[0][2], b[0][0] - .01), (0, b[-1][2], b[-1][0] + .01))
    # Burun: kaşların arasından öne inen damla. burun = (uzunluk, kalınlık)
    bu, bk = K.get("burun", (1, 1))
    yol = [(.122, 1.612, .009, .009), (.139, 1.590, .014, .014), (.155, 1.562, .019, .018), (.170, 1.533, .025, .023), (.178, 1.507, .0285, .026),
           (.177, 1.488, .0235, .020), (.174, 1.476, .013, .011)]
    kk = Vector((0, .125, 1.600))
    cek = lambda p: kk + (p - kk) * bu
    y.loft([cember(cek(Vector((0, yy, z))), EX, (EY * .8 + EZ * .6 * (1 if i < 4 else .4)).normalized(), rx * bu * bk, ry * bu * bk, Y["burun"])
            for i, (yy, z, rx, ry) in enumerate(yol)], "burun", "tenGolge", cek(Vector((0, .112, 1.622))), cek(Vector((0, .172, 1.471))))
    # Kulak (saç ya da örtü bütünüyle kapatıyorsa kurulmaz)
    for s in (() if K.get("kulaksiz") else (1, -1)):
        m4 = tasi(s * .131, .012, 1.553) @ Matrix.Rotation(s * -.35, 4, 'Z') @ Matrix.Rotation(s * .12, 4, 'Y')
        y.kure(olcekle(m4, .016, .026, .038), "kulak", "ten", *Y["kulak"])
    # Kaş. kas = (kalınlık, dış ucun yüksekliği, yükselme)
    kal, egim, yuk = K.get("kas", (1, 0, 0))
    for s in (1, -1):
        kas = []
        for i in range(5):
            t = i / 4
            x = .032 + .062 * t
            p = bas_noktasi(1.641 + yuk + .007 * math.sin(math.pi * t) + (egim - .004) * t, math.asin(min(.95, x / .122)), .004)
            p.x *= s
            r = .0095 * kal * (.7 + .5 * math.sin(math.pi * (t * .8 + .12)))
            kas.append(cember(p, EY, EZ, .008, r, Y["kas"]))
        y.loft(kas, "kas", "kas", uc_disi(kas[0], kas[1]), uc_disi(kas[-1], kas[-2]))
    # Ağız: ince çizgi; Agiz kemiği dikeyde büyütünce açılır. agiz = (en, kalınlık, gülümseme)
    en, kal, gul = K.get("agiz", (1, 1, 0))
    agiz = []
    for i in range(7):
        a, u = (-.31 + .62 * i / 6) * en, abs(i - 3) / 3
        p = bas_noktasi(1.443 - .002 * u ** 2 + gul * u ** 2, a, .0005)
        agiz.append(cember(p, EY, EZ, .0035, .0045 * (kal * (1 - .35 * u ** 2) if 0 < i < 6 else .67), 4))
    y.loft(agiz, "agiz", "dudak", uc_disi(agiz[0], agiz[1]), uc_disi(agiz[-1], agiz[-2]))


def gozler(y, K):
    r = O["gozR"] * K.get("goz", 1)
    for s, ad in ((1, "R"), (-1, "L")):
        c = Vector((s * O["gozX"], O["gozY"], O["gozZ"]))
        q = Vector((s * .30, 1, 0)).normalized().to_track_quat('Z', 'Y').to_matrix().to_4x4()
        y.kure(Matrix.Translation(c) @ q @ Matrix.Scale(r, 4), "goz" + ad, "gozaki", *Y["goz"])
        p = Vector((s * .06, 1, -.02)).normalized()
        q = p.to_track_quat('Z', 'Y').to_matrix().to_4x4()
        rb = O["bebekR"] * K.get("goz", 1)
        y.kure(olcekle(Matrix.Translation(c + p * (r * .93)) @ q, rb, rb, .0042), "bebek" + ad, "bebek", *Y["bebek"])
        # Kapak: gözün arkasında bekleyen yarım kubbe; kemik öne çevirince göz kapanır
        n, rk = Y["kapak"], r * 1.07
        eks = Matrix.Rotation(math.radians(62), 3, 'X') @ EZ
        on = eks.cross(EX).normalized()
        hs = [cember(c + eks * (rk * math.sin(e)), EX, on, rk * math.cos(e), rk * math.cos(e), n) for e in (0, .5, 1.05)]
        y.loft(hs, "kapak" + ad, "tenGolge", c - eks * .001, c + eks * rk)
        # Kirpik: gözün üst dış kenarında ucu dışa kalkan ince yay
        if K.get("kirpik"):
            hs = []
            for i in range(5):
                t = i / 4
                e = math.radians(100 - 92 * t)          # tepeden dış köşeye
                yon = Vector((s * math.cos(e) * .96, .55, math.sin(e) * .92)).normalized()
                q2 = c + yon * (r * (1.03 + .22 * yumusak(.62, 1, t))) + EZ * (.006 * yumusak(.6, 1, t))
                k = .0035 * (.55 + .75 * math.sin(math.pi * min(1, t * .85 + .1)))
                hs.append(cember(q2, yon, EX.cross(yon).normalized(), k, k, 4))
            y.loft(hs, "kirpik", "kirpik", uc_disi(hs[0], hs[1], .002), uc_disi(hs[-1], hs[-2], .005))


# ---------------------------------------------------------------- Kol ve bacak
def kollar(y, K):
    n, z, D, B = Y["uzuv"], O["kolZ"], O["dirsekX"], O["bilekX"]
    bas_x = {"uzun": .500, "siyrik": D - .055}.get(K.get("ust", {}).get("kol", "kisa"), .250)
    el = K.get("eldiven") or "ten"
    for s in (1, -1):
        def hal(x, rz, ry, yy=0.0, dz=0.0): return [Vector((s * x, yy + ry * math.cos(2*math.pi*j/n), z + dz + rz * math.sin(2*math.pi*j/n))) for j in range(n)]
        k = [(.250, .034, .034), (D - .035, .031, .031), (D, .030, .031), (D + .035, .029, .029), (.505, .026, .026), (B - .02, .0235, .025), (B + .010, .023, .028)]
        k = [r for r in k if r[0] >= bas_x - 1e-6]
        # El: yassılaşan eldiven, avuç aşağı bakar
        e = O["elBoy"]
        bilek = len(k) - 2
        k += [(B + e*.27, .021, .041, .003, -.002), (B + e*.62, .018, .041, .001, -.006), (B + e*.90, .013, .027, -.003, -.010)]
        if K.get("eldiven"): k = [(r[0], r[1] * 1.12, r[2] * 1.10, *r[3:]) if i >= bilek else r for i, r in enumerate(k)]
        y.loft([hal(*r) for r in k], "kol", ["ten" if i < bilek else el for i in range(len(k) - 1)], (s * (k[0][0] - .03), 0, z), (s * (B + e), -.004, z - .012))
        # Başparmak: avucun önünden çıkan ayrı kapsül
        p0, p1 = Vector((s * (B + e*.20), .018, z - .003)), Vector((s * (B + e*.55), .068, z - .008))
        ek = (p1 - p0).normalized(); X = ek.cross(EZ).normalized(); Z = X.cross(ek)
        y.loft([cember(p0.lerp(p1, t), X, Z, r, r * .92, Y["basparmak"]) for t, r in ((0, .014), (.72, .0145), (.95, .009))],
               "kol", el, p0 - ek * .006, p1 + ek * .004)


def ayak_ekseni(s):
    """Ayağın merkezi, ileri ve yan yönü (hafif dışa döner)."""
    ac = .20
    return Vector((s * (O["bacakX"] + .002), .002, 0)), Vector((s * math.sin(ac), math.cos(ac), 0)), Vector((math.cos(ac), -s * math.sin(ac), 0)), ac


def bacaklar(y, K):
    """Çıplak bacak ve (ayakkabı yoksa) ayak. corap = (renk, halka sırası): bilekten yukarı renk."""
    n, dz = Y["uzuv"], O["dizZ"]
    ayakli = K.get("ayak", {}).get("tur") in (None, "terlik", "babet", "sandalet")
    if K.get("alt", {}).get("tur") == "pantolon" and not ayakli: return
    corap = K.get("corap")
    for s in (1, -1):
        c0, F, X, ac = ayak_ekseni(s)
        bx = c0.x
        k = [(.560, .040), (dz + .040, .0365), (dz, .0355), (dz - .040, .034), (.250, .0305), (O["bilekZ"] + .015, .0275)]
        hs = [cember(Vector((bx, .002, z)), EX, EY, r, r, n) for z, r in k]
        if ayakli:
            # Topuktan öne dönen ayak: aynı halka sayısı, kesintisiz yüzey
            for ile, z, egim, rx, ry in ((.004, .078, 18, .031, .036), (.030, .054, 54, .037, .036), (.085, .042, 82, .041, .021), (.122, .038, 90, .038, .016), (.146, .035, 90, .028, .0115)):
                e = math.radians(egim)
                hs.append(cember(c0 + F * ile + EZ * z, X, F * math.cos(e) + EZ * math.sin(e), rx, ry, n))
            son = c0 + F * .155 + EZ * .034
        else:
            hs.append(cember(Vector((bx, .002, .050)), EX, EY, .028, .028, n)); son = c0 + EZ * .040
        renk = ["ten"] * (len(hs) - 1)
        if corap:
            for i in range(corap[1], len(renk)): renk[i] = corap[0]
        y.loft(hs, "bacak", renk, (bx, .002, .61), son)
        if ayakli:
            m4 = Matrix.Translation(c0 - F * .010 + EZ * .050) @ Matrix.Rotation(-s * ac, 4, 'Z')
            y.kure(olcekle(m4, .0305, .033, .028), "bacak", renk[-1], Y["ayak"], 4)


# ---------------------------------------------------------------- Siluet: temel gövdeyi kişinin ölçüsüne büker
SILUET = {
    "erkek": dict(),
    "kadin": dict(ayak=.88, bacak=.97, govde=.90, boyun=1.10, bas=.93, kol=.90, uzuv=.86, yuz=(.97, .86, 1.0),
                  en=[(0, .88, .88, 0), (.45, .90, .90, 0), (.735, .95, .88, 0), (.82, .95, .86, -.004), (.90, .86, .80, -.006), (.98, .76, .74, -.004),
                      (1.06, .80, .82, .002), (1.136, .84, .92, .008), (1.197, .83, .88, .002), (1.255, .82, .86, 0), (1.29, .86, .88, 0), (1.40, .88, .88, 0)]),
    "iri": dict(ayak=1.06, bacak=.95, govde=1.03, boyun=.80, bas=1.02, kol=1.0, uzuv=1.24, yuz=(1.06, 1.14, 1.0),
                en=[(0, 1.08, 1.06, 0), (.45, 1.14, 1.16, 0), (.735, 1.24, 1.18, .004), (.82, 1.36, 1.34, .014), (.92, 1.42, 1.42, .020), (1.02, 1.40, 1.38, .014),
                    (1.136, 1.32, 1.24, .002), (1.197, 1.26, 1.18, 0), (1.255, 1.20, 1.14, 0), (1.29, 1.18, 1.16, 0), (1.40, 1.18, 1.16, 0)]),
    "cocuk": dict(ayak=.76, bacak=.60, govde=.60, boyun=.66, bas=.82, kol=.60, uzuv=.74, yuz=(1.03, 1.08, .97),
                  en=[(0, .74, .74, 0), (.45, .72, .74, 0), (.735, .69, .69, 0), (.90, .67, .69, .003), (1.06, .66, .70, .002), (1.197, .64, .70, 0), (1.29, .70, .72, 0), (1.40, .74, .74, 0)]),
    "yasli": dict(ayak=.95, bacak=.89, govde=.90, boyun=.78, bas=.97, kol=.92, uzuv=.88, kambur=.055, yuz=(.98, .95, 1.02),
                  en=[(0, .94, .94, 0), (.45, .92, .92, 0), (.735, .98, .96, 0), (.86, 1.0, 1.0, .004), (1.0, .98, 1.0, .002), (1.136, .92, 1.0, -.006), (1.197, .90, 1.0, -.012),
                      (1.29, .92, .94, -.004), (1.40, .92, .92, 0)]),
}
BAS_KOKU = Vector((0, .024, 1.385))
BAS_PARCALARI = ("bas", "burun", "kulak", "kas", "agiz", "sac", "sapka", "gozluk", "biyik", "sakalK", "kirpik", "kupe", "goz", "bebek", "kapak")


def bas_parcasi(parca):
    return any(parca == b or (b in ("goz", "bebek", "kapak") and parca[:-1] == b) for b in BAS_PARCALARI)


class Bukum:
    """Temel gövdedeki noktayı kişinin gövdesine taşır; kemikler de aynı yoldan geçer."""

    def __init__(self, siluet, boy=1.0, **ek):
        v = dict(ayak=1, bacak=1, govde=1, boyun=1, bas=1, kol=1, uzuv=1, kambur=0, yuz=(1, 1, 1), en=[(0, 1, 1, 0), (1.4, 1, 1, 0)], kilo=1)
        v.update(SILUET[siluet]); v.update(ek)
        self.v, self.boy = v, boy
        za = .095 * v["ayak"]; zh = za + (.735 - .095) * v["bacak"]; zt = zh + (1.28 - .735) * v["govde"]; zn = zt + (1.385 - 1.28) * v["boyun"]
        self.basamak = [(0, 0), (.095, za), (.735, zh), (1.28, zt), (1.385, zn), (1.80, zn + .415 * v["boyun"])]
        self.kok = self.govde(BAS_KOKU)

    def z(self, z):
        b = self.basamak
        for (a0, b0), (a1, b1) in zip(b, b[1:]):
            if z <= a1: return b0 + (b1 - b0) * (z - a0) / (a1 - a0)
        return b[-1][1]

    def govde(self, p):
        fx, fy, oy = ara(self.v["en"], p.z)
        k = self.v["kilo"]
        if k != 1:   # kilo yalnızca karında
            w = math.exp(-((p.z - .92) / .16) ** 2); fx *= 1 + (k - 1) * w; fy *= 1 + (k - 1) * w * 1.15
        return Vector((p.x * fx, p.y * fy + oy + self.v["kambur"] * yumusak(.95, 1.385, p.z), self.z(p.z)))

    def kol(self, p):
        X0, kz = O["omuzX"], O["kolZ"]
        o = self.govde(Vector((X0, 0, kz)))
        u = self.v["uzuv"]
        return Vector((math.copysign(o.x + (abs(p.x) - X0) * self.v["kol"], p.x), o.y + p.y * u, o.z + (p.z - kz) * u))

    def bas(self, p):
        en, cene, boy = self.v["yuz"]
        q = p - BAS_KOKU
        f = en * (cene + (1 - cene) * yumusak(1.40, 1.55, p.z))
        return self.kok + Vector((q.x * f, q.y, q.z * boy)) * self.v["bas"]

    def __call__(self, parca, p):
        if bas_parcasi(parca): r = self.bas(p)
        elif parca == "kol": r = self.kol(p)
        elif parca == "boyun":
            r = self.govde(p).lerp(self.bas(p), yumusak(1.31, 1.385, p.z))
        else:
            w = yumusak(.152, .205, abs(p.x)) if p.z > 1.03 else 0
            r = self.govde(p)
            if w > 0: r = r.lerp(self.kol(p), w)
        return r * self.boy


# ---------------------------------------------------------------- İskelet
# Bütün insanlarda aynı kemik adları; konumlar ölçüden gelir. Unity'de Humanoid (KarakterIceAktarici eşler).
def kemikler(B):
    kz = O["kolZ"]
    g, k_, b = "ust", "kol", "bas"
    k = [("Kalca", None, g, (0, .005, .760), (0, .005, .860)), ("Omurga", "Kalca", g, (0, .005, .860), (0, .005, 1.020)),
         ("Gogus", "Omurga", g, (0, .005, 1.020), (0, .008, 1.235)), ("Boyun", "Gogus", g, (0, .010, 1.235), (0, .024, 1.385)),
         ("Bas", "Boyun", b, (0, .024, 1.385), (0, .024, 1.760)), ("Agiz", "Bas", b, (0, .138, 1.443), (0, .188, 1.443))]
    for s, t in ((1, "_R"), (-1, "_L")):
        bx = s * (O["bacakX"] + .002)
        k += [("Omuz" + t, "Gogus", g, (s * .035, .005, kz + .012), (s * O["omuzX"], 0, kz)), ("UstKol" + t, "Omuz" + t, k_, (s * O["omuzX"], 0, kz), (s * O["dirsekX"], -.002, kz)),
              ("AltKol" + t, "UstKol" + t, k_, (s * O["dirsekX"], -.002, kz), (s * O["bilekX"], 0, kz)), ("El" + t, "AltKol" + t, k_, (s * O["bilekX"], 0, kz), (s * (O["bilekX"] + .10), 0, kz)),
              ("Esya" + t, "El" + t, k_, (s * (O["bilekX"] + .085), .010, kz - .025), (s * (O["bilekX"] + .085), .060, kz - .025)),
              ("UstBacak" + t, "Kalca", g, (bx * .92, .002, O["kalcaEklemZ"]), (bx, .006, O["dizZ"])), ("AltBacak" + t, "UstBacak" + t, g, (bx, .006, O["dizZ"]), (bx, .002, O["bilekZ"])),
              ("Ayak" + t, "AltBacak" + t, g, (bx, .002, O["bilekZ"]), (bx + s * .020, .100, .035)), ("Parmak" + t, "Ayak" + t, g, (bx + s * .020, .100, .035), (bx + s * .030, .150, .030)),
              ("GozKapak" + t, "Bas", b, (s * O["gozX"], O["gozY"], O["gozZ"]), (s * O["gozX"], O["gozY"] + .05, O["gozZ"]))]
    sonuc = []
    for ad, ust, tur, a, c in k:
        A, C = B(tur, Vector(a)), B(tur, Vector(c))
        if ad == "Boyun": C = B("bas", Vector(c))
        if ad[:4] == "Omuz": C = B("kol", Vector(c))
        sonuc.append((ad, ust, A, C))
    return sonuc


def iskelet_kur(B):
    arm = bpy.data.armatures.new("Iskelet")
    ia = bpy.data.objects.new("Iskelet", arm)
    bpy.context.scene.collection.objects.link(ia)
    bpy.context.view_layer.objects.active = ia
    bpy.ops.object.mode_set(mode='EDIT')
    for ad, ust, a, b in kemikler(B):
        e = arm.edit_bones.new(ad); e.head, e.tail = a, b
        if ust: e.parent = arm.edit_bones[ust]
    bpy.ops.object.mode_set(mode='OBJECT')
    return ia


def agirlik(parca, p):
    """Parça ve temel gövdedeki konumdan kemik ağırlığı; en çok 4 kemik."""
    t = "_R" if p.x > 0 else "_L"
    x, z = abs(p.x), p.z
    if parca == "agiz": return {"Agiz": 1}
    if parca[:5] == "kapak": return {"GozKapak_" + parca[-1]: 1}
    if bas_parcasi(parca): return {"Bas": 1}
    if parca == "boyun":
        b, g = yumusak(1.33, 1.40, z), 1 - yumusak(1.215, 1.275, z)
        return {"Bas": b, "Boyun": max(0, 1 - b - g), "Gogus": g}
    if parca == "yaka": return {"Gogus": 1}
    if parca in ("esya_R", "esya_L"): return {"Esya" + parca[-2:]: 1}
    if parca == "kol":
        a, e = yumusak(O["dirsekX"] - .045, O["dirsekX"] + .045, x), yumusak(O["bilekX"] - .030, O["bilekX"] + .030, x)
        return {"UstKol" + t: 1 - a, "AltKol" + t: a * (1 - e), "El" + t: a * e}
    if parca == "taban":
        w = yumusak(.085, .125, p.y); return {"Ayak" + t: 1 - w, "Parmak" + t: w}
    if parca == "bacak":
        d, b = 1 - yumusak(O["dizZ"] - .050, O["dizZ"] + .050, z), 1 - yumusak(O["bilekZ"] - .020, O["bilekZ"] + .035, z)
        u = yumusak(.085, .125, p.y) * b
        return {"UstBacak" + t: 1 - d, "AltBacak" + t: d * (1 - b), "Ayak" + t: d * b * (1 - u), "Parmak" + t: d * b * u}
    if parca == "alt":
        # Pantolon ve şort: kalçadan bacağa, dizden aşağıya
        yan = yumusak(-.02, .05, x)
        b = (1 - yumusak(.640, .790, z)) * (.5 + .5 * yan)
        if x < .004: return {"Kalca": 1 - b * .8, "UstBacak_R": b * .4, "UstBacak_L": b * .4}
        d = 1 - yumusak(O["dizZ"] - .050, O["dizZ"] + .050, z)
        return {"Kalca": 1 - b, "UstBacak" + t: b * (1 - d), "AltBacak" + t: b * d}
    if parca in ("ust", "kabuk", "etek"):
        if z < .80:
            # Etek, önlük ve ceket ucu: iki bacağın arasında yumuşak geçer, dizden aşağısı alt bacağa bağlanır
            b = 1 - yumusak(.640, .790, z)      # pantolonla aynı: oturunca altındaki dışarı taşmaz
            r = yumusak(-.11, .11, p.x)
            d = (1 - yumusak(O["dizZ"] - .06, O["dizZ"] + .06, z)) * .9
            if d > .02: return {"UstBacak_R": r * (1 - d), "UstBacak_L": (1 - r) * (1 - d), "AltBacak_R": r * d, "AltBacak_L": (1 - r) * d}
            return {"Kalca": 1 - b, "UstBacak_R": b * r, "UstBacak_L": b * (1 - r)}
        kol = yumusak(.105, .205, x) * max(yumusak(1.07, 1.15, z), yumusak(.175, .215, x) if z > 1.03 else 0)
        a = yumusak(O["dirsekX"] - .045, O["dirsekX"] + .045, x)
        g, k = yumusak(.970, 1.090, z), 1 - yumusak(.815, .930, z)
        if a > .004: return {"UstKol" + t: kol * (1 - a), "AltKol" + t: kol * a}
        return {"UstKol" + t: kol, "Gogus": g * (1 - kol), "Omurga": (1 - g) * (1 - k) * (1 - kol), "Kalca": k * (1 - g) * (1 - kol)}
    raise KeyError(parca)


# ---------------------------------------------------------------- Üretim
def renk_tablosu(K):
    t = K.get("ten", 1)
    r = {"ten": (6, t), "tenGolge": (6, 8 + t), "dudak": (6, min(15, 9 + t)), "gozaki": (3, 2), "bebek": (3, 0), "kirpik": (3, 0),
         "sac": (8, 3), "sakal": (10, 11), "ust": (10, 6), "alt": (0, 6)}
    r.update(K.get("renk", {}))
    r.setdefault("kas", r["sac"])
    return r


def materyal():
    m = bpy.data.materials.get("Karakter")
    if m: return m
    img = bpy.data.images.load(PALET_YOLU, check_existing=True)
    m = bpy.data.materials.new("Karakter"); m.use_nodes = True
    nt = m.node_tree
    b = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED')
    tx = nt.nodes.new('ShaderNodeTexImage'); tx.image, tx.interpolation = img, 'Closest'
    nt.links.new(tx.outputs[0], b.inputs[0]); b.inputs['Roughness'].default_value = .9
    return m


def uret(ad, K, giydir):
    """Kişiyi kurar. giydir(y, K): saç, şapka, giysi ve aksesuar parçalarını ekler (InsanParca.giydir)."""
    y = Yapici(renk_tablosu(K))
    bas(y, K); gozler(y, K); giydir(y, K); kollar(y, K); bacaklar(y, K)
    bm = y.bm
    for v in [v for v in bm.verts if not v.link_faces]: bm.verts.remove(v)   # kol açıklığının ortası
    # Ağırlık temel gövdede hesaplanır, sonra nokta kişinin gövdesine taşınır
    B = Bukum(K.get("siluet", "erkek"), K.get("boy", 1.0), **K.get("bukum", {}))
    bm.verts.index_update()
    parca = {v.index: y.adlar[v.link_faces[0][y.parca]] for v in bm.verts}
    agr = {v.index: agirlik(parca[v.index], v.co) for v in bm.verts}
    for v in bm.verts: v.co = B(parca[v.index], v.co)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    uv = bm.loops.layers.uv.new("UVMap")
    for f in bm.faces:
        s, k = y.renkler[f[y.renk]]
        for l in f.loops: l[uv].uv = ((k * 16 + 8) / 256, 1 - (s * 16 + 8) / 256)
    # Keskin kenar: renk sınırı değil biçim kırığı (kol ağzı, etek, taban) ve saç yüzeyleri. Sakal çizgisi yumuşak kalır.
    for e in bm.edges:
        if len(e.link_faces) != 2: continue
        esik = 14 if y.adlar[e.link_faces[0][y.parca]] in y.keskin else 52
        if e.calc_face_angle(0) > math.radians(esik): e.smooth = False
    # Denetim: açık kenar, dişli renk sınırı, parça başına üçgen
    acik = sum(1 for e in bm.edges if len(e.link_faces) != 2)
    disli = sum(1 for f in bm.faces if sum(1 for e in f.edges for g in e.link_faces if g is not f and g[y.renk] != f[y.renk]) >= 2 and len(f.verts) == 3)
    say = {}
    for f in bm.faces: say[y.adlar[f[y.parca]]] = say.get(y.adlar[f[y.parca]], 0) + len(f.verts) - 2
    me = bpy.data.meshes.new(ad); bm.to_mesh(me); bm.free()
    me.materials.append(materyal())
    ob = bpy.data.objects.new(ad, me); bpy.context.scene.collection.objects.link(ob)
    ia = iskelet_kur(B)
    for v in me.vertices:
        w = {k: a for k, a in agr[v.index].items() if a > .004}
        top = sum(w.values())
        for k, a in w.items(): (ob.vertex_groups.get(k) or ob.vertex_groups.new(name=k)).add([v.index], a / top, 'REPLACE')
    ob.parent = ia
    ob.modifiers.new("Iskelet", 'ARMATURE').object = ia
    print("INSAN", ad, "üçgen", sum(say.values()), "nokta", len(me.vertices), "açık", acik, "dişli", disli,
          "kemik", max(len(v.groups) for v in me.vertices), "boy %.2f" % max(v.co.z for v in me.vertices), "alt %.3f" % min(v.co.z for v in me.vertices),
          " ".join("%s:%d" % t for t in sorted(say.items(), key=lambda t: -t[1])[:7]))
    return ob, ia


def fbx_yaz(yol, nesneler):
    for o in bpy.data.objects: o.select_set(o in nesneler)
    bpy.context.view_layer.objects.active = nesneler[0]
    bpy.ops.export_scene.fbx(filepath=yol, use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y',
                             bake_space_transform=True, add_leaf_bones=False, use_triangles=True, object_types={'ARMATURE', 'MESH'}, bake_anim=False)


def temizle():
    if bpy.app.background: bpy.ops.wm.read_factory_settings(use_empty=True)
