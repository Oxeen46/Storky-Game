# Storky · Kuş üretici (üç gövde: Kucuk, Orta, Su; B tarzı "Leylek kuzeni")
#
# Bu dosya gövdeyi, yüzü, kanadı, iskeleti ve üretimi kurar. Şapka, atkı, ibik gibi ekler KusParca.py'de, kuşlar
# KusKadro.py'de, klipler KusHareketleri.py'dedir. Blender'da arka planda çalıştırılır (KusKadro.py'nin başına bak).
#
# Gövde, boyun ve baş tek kapalı tüptür: yandan görünüş, karın ve sırt noktası çiftleriyle çizilir (GOVDE["yan"]).
# Aynı gövdeyi paylaşan kuşların bacağı ve kalça yüksekliği aynıdır; bütün kuşlarda kemiklerin dinlenme yönü de
# aynıdır. Bu yüzden klipler bir gövdenin bütün kuşlarına uyar; boy farkı Unity'de kök ölçeğiyle verilir.
# Yerdeki kuşta katlı kanat (kol gibi oynar), uçan kuşta açık kanat kurulur.
# Model +Y'ye bakar, sağı +X'tir (_R), ayakların ortası (0, 0, 0). Ölçüler metre. t: tüp boyunca yer (0 kuyruk, 15 tepe).

import bpy, bmesh, math
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree
from mathutils.kdtree import KDTree
import InsanUret as U
from InsanUret import Yapici, cember, olcekle, tasi, yumusak, EX, EY, EZ

R = math.radians
N, YARI, HB = 18, 9, 4          # tüpün çevre noktası, yarısı, karın çizgisinin sırası

# ---------------------------------------------------------------- Gövdeler
# yan: (karın y, karın z, sırt y, sırt z, yarı en), kuyruktan tepeye · bacak: (x, y, z, yarıçap) kalçadan ayağa
# kanat: (y, z, yarı yükseklik, yarı kalınlık) omuzdan uca
GOVDE = {
    "Kucuk": dict(
        yan=[(-.150, .236, -.146, .268, .022), (-.112, .194, -.126, .302, .060), (-.060, .163, -.088, .330, .090), (.000, .152, -.042, .352, .104),
             (.058, .163, -.004, .368, .105), (.104, .198, .016, .381, .097), (.126, .250, .025, .388, .079), (.116, .308, .026, .396, .057),
             (.098, .352, .021, .410, .042), (.090, .386, .016, .426, .036), (.099, .412, -.002, .443, .049), (.126, .440, -.018, .467, .070),
             (.137, .474, -.021, .495, .079), (.132, .510, -.013, .523, .075), (.110, .540, .010, .547, .056), (.084, .556, .036, .559, .030)],
        tepe=(.060, .565), son=(-.160, .252),
        bacak=[(.040, .000, .198, .022), (.041, .002, .166, .018), (.042, .002, .146, .0095), (.0425, .000, .116, .0068), (.043, -.005, .084, .0068),
               (.043, -.006, .074, .0092), (.043, -.005, .063, .0068), (.043, -.001, .032, .0066), (.043, .000, .016, .0080)],
        tuyBacak=2, kalca=(-.004, .205), parmak=(.052, .026, .0068),
        kanat=[(.076, .344, .018, .012), (.060, .338, .042, .021), (.030, .326, .062, .028), (-.010, .309, .071, .030), (-.054, .289, .066, .028),
               (-.095, .269, .050, .023), (-.128, .252, .031, .016), (-.152, .240, .013, .009)],
        kanatBas=(.085, .347), kanatUc=(-.166, .233), kanatUcX=.036, tuySayi=3, tuy=(.105, .036, .010), kuyruk=(-.138, .262)),
    "Orta": dict(
        yan=[(-.195, .322, -.190, .368, .028), (-.150, .270, -.167, .406, .078), (-.085, .229, -.120, .440, .116), (-.010, .213, -.062, .470, .134),
             (.070, .229, -.010, .494, .136), (.134, .275, .022, .514, .126), (.165, .342, .035, .526, .106), (.154, .416, .037, .540, .080),
             (.133, .484, .034, .562, .058), (.121, .542, .030, .588, .047), (.126, .588, .021, .621, .053), (.147, .622, .000, .650, .074),
             (.162, .660, -.009, .690, .086), (.159, .702, -.004, .722, .084), (.138, .738, .016, .748, .065), (.107, .758, .046, .762, .035)],
        tepe=(.078, .769), son=(-.207, .345),
        bacak=[(.052, .000, .275, .030), (.054, .003, .228, .025), (.056, .003, .200, .0135), (.057, .000, .160, .0100), (.058, -.007, .118, .0100),
               (.058, -.009, .104, .0138), (.058, -.007, .090, .0098), (.058, -.002, .046, .0096), (.058, .000, .022, .0115)],
        tuyBacak=2, kalca=(-.004, .285), parmak=(.074, .036, .0096),
        kanat=[(.118, .452, .022, .015), (.098, .444, .054, .026), (.058, .430, .078, .034), (.004, .409, .089, .037), (-.056, .384, .083, .034),
               (-.112, .360, .063, .028), (-.160, .340, .040, .020), (-.196, .326, .018, .012)],
        kanatBas=(.130, .456), kanatUc=(-.214, .318), kanatUcX=.046, tuySayi=3, tuy=(.150, .044, .013), kuyruk=(-.180, .352)),
    "Su": dict(
        yan=[(-.215, .338, -.210, .380, .028), (-.165, .286, -.182, .420, .080), (-.095, .244, -.130, .457, .120), (-.015, .227, -.068, .489, .138),
             (.068, .243, -.014, .514, .140), (.135, .290, .020, .535, .130), (.166, .359, .034, .548, .108), (.155, .436, .037, .564, .081),
             (.133, .506, .034, .588, .059), (.122, .567, .030, .616, .048), (.128, .616, .019, .650, .055), (.149, .652, -.002, .680, .076),
             (.163, .692, -.010, .718, .086), (.159, .734, -.006, .750, .084), (.138, .768, .016, .776, .064), (.106, .786, .046, .789, .035)],
        tepe=(.076, .796), son=(-.227, .358),
        bacak=[(.054, .000, .290, .031), (.056, .003, .242, .026), (.058, .003, .212, .0140), (.059, .000, .170, .0102), (.060, -.007, .124, .0102),
               (.060, -.009, .109, .0142), (.060, -.007, .094, .0100), (.060, -.002, .048, .0098), (.060, .000, .022, .0118)],
        tuyBacak=2, kalca=(-.004, .300), parmak=(.084, .018, .0098),
        kanat=[(.118, .470, .022, .015), (.098, .462, .055, .027), (.058, .448, .080, .035), (.002, .427, .092, .038), (-.060, .401, .086, .035),
               (-.120, .376, .066, .029), (-.172, .355, .042, .021), (-.212, .340, .019, .012)],
        kanatBas=(.130, .474), kanatUc=(-.232, .331), kanatUcX=.048, tuySayi=3, tuy=(.160, .045, .013), kuyruk=(-.200, .362)),
}


# ---------------------------------------------------------------- Biçim: gövde tablosu + kuşun farkları
class Sekil:
    """Kuşun yandan çizgisi. boyun: (ileri, yukarı) uzama · boyunKalin: boyun kalınlığı · bas: baş büyüklüğü ·
    en: gövde genişliği · karin: gövde derinliği · uzun: gövde boyu · basEn: başın yanlara genişliği."""

    def __init__(self, govde, boyun=(0, 0), boyunKalin=1.0, bas=1.0, basEn=1.0, en=1.0, karin=1.0, uzun=1.0, gogus=0.0):
        self.G = G = GOVDE[govde]
        self.ad = govde
        hy, hz = (G["yan"][12][0] + G["yan"][12][2]) / 2, (G["yan"][12][1] + G["yan"][12][3]) / 2
        self.kontrol = []
        for i, (vy, vz, dy, dz, rx) in enumerate(G["yan"]):
            V, D = Vector((0, vy, vz)), Vector((0, dy, dz))
            c = (V + D) / 2
            if i <= 7:
                k = 1 + (karin - 1) * (1 - yumusak(5, 7.5, i))
                V, D = c + (V - c) * k, c + (D - c) * k
                rx *= 1 + (en - 1) * (1 - yumusak(5.5, 8, i))
                if 3 < i < 8: V.y += gogus * math.sin(math.pi * (i - 3) / 5)
                if i <= 3:
                    d = (uzun - 1) * .16 * (1 - i / 3.5)
                    V.y -= d; D.y -= d
            if 8 <= i <= 10:
                k = 1 + (boyunKalin - 1) * (1 if i == 9 else .6)
                V, D, rx = c + (V - c) * k, c + (D - c) * k, rx * k
            if i >= 10:
                k = 1 + (bas - 1) * (.5 if i == 10 else 1)
                h = Vector((0, hy, hz))
                V, D, rx = h + (V - h) * k, h + (D - h) * k, rx * k * (1 + (basEn - 1) * yumusak(10, 11.5, i))
                if i == 10: V.z, D.z = vz, dz
            o = (0, 0, 0, 0, 0, 0, 0, .06, .28, .62)[i] if i < 10 else 1
            kay = Vector((0, boyun[0] * o, boyun[1] * o + (bas - 1) * .055 * (i >= 11)))
            self.kontrol.append((V + kay, D + kay, rx))
        kay = Vector((0, boyun[0], boyun[1] + (bas - 1) * .055))
        t = Vector((0, *G["tepe"]))
        h = Vector((0, hy, hz))
        self.tepe = h + (t - h) * bas + kay
        self.son = Vector((0, *G["son"])) - EY * ((uzun - 1) * .16)
        self.kuyrukKok = Vector((0, *G["kuyruk"])) - EY * ((uzun - 1) * .15)
        V, D, rx = self.kontrol[12]
        self.bas, self.basR, self.basX = (V + D) / 2, (V - D).length / 2, rx
        self.agac = None

    def kesit(self, t):
        """t yerindeki karın noktası, sırt noktası ve yarı en (yumuşak ara değer)."""
        k = self.kontrol
        i = min(len(k) - 2, max(0, int(t)))
        u = t - i
        p = [k[max(0, i - 1)], k[i], k[i + 1], k[min(len(k) - 1, i + 2)]]

        def ara(a, b, c, d):
            return b * (2*u**3 - 3*u**2 + 1) + (c - a) * (.5 * (u**3 - 2*u**2 + u)) + c * (3*u**2 - 2*u**3) + (d - b) * (.5 * (u**3 - u**2))
        return tuple(ara(p[0][m], p[1][m], p[2][m], p[3][m]) for m in range(3))

    def merkez(self, t):
        V, D, _ = self.kesit(t)
        return (V + D) / 2

    def nokta(self, t, a, pay=0.0):
        """Yüzey noktası: a 0 karın (ön), pi sırt, + sağ."""
        V, D, rx = self.kesit(t)
        c, n = (V + D) / 2, (V - D) / 2
        return c + n * ((1 + pay / max(n.length, 1e-4)) * math.cos(a)) + EX * ((rx + pay) * math.sin(a))

    def isin(self, p, yon):
        """p'den yon'a giden ışının gövdeye değdiği yer ve oradaki normal; değmezse (None, None)."""
        v, n, _, _ = self.agac.ray_cast(p, yon)
        return v, n

    def bas_yuzeyi(self, d, pay=0.0):
        """Başın merkezinden d yönündeki yüzey noktası."""
        d = d.normalized()
        v, _ = self.isin(self.bas + d * .5, -d)
        return (v if v is not None else self.bas + d * self.basR) + d * pay


# ---------------------------------------------------------------- Yardımcılar
def yol_halkalari(noktalar, r, n, ref=EX, basik=1.0):
    """Nokta dizisini izleyen tüpün halkaları; r sayı ya da nokta başına liste. basik: ref'e dik yöndeki yassılık."""
    hs = []
    for i, p in enumerate(noktalar):
        T = (noktalar[min(i + 1, len(noktalar) - 1)] - noktalar[max(i - 1, 0)]).normalized()
        X = (ref - T * ref.dot(T)).normalized()
        q = r[i] if isinstance(r, (list, tuple)) else r
        hs.append(cember(p, X, T.cross(X), q, q * basik, n))
    return hs


def tuy(y, kok, yon, ust, boy, en, kalin, parca, renk, uc=None, sivri=.62):
    """Yassı, ucu yuvarlak sivrilen tek tüy; uc verilirse ucu ayrı renktir."""
    yon = yon.normalized(); yan = yon.cross(ust).normalized(); ust = yan.cross(yon)
    hs = []
    for t, e, k in ((0, .72, 1), (.45, 1, 1), (.78, sivri + .2, .8), (.93, sivri * .6, .55)):
        c = kok + yon * (boy * t)
        hs.append([c + yan * (sx * en / 2 * e) + ust * (sz * kalin / 2 * k) for sx, sz in ((1, -.4), (1, .4), (.35, 1), (-.35, 1), (-1, .4), (-1, -.4))])
    r = [renk, renk, uc or renk] if uc else renk
    return y.loft(hs, parca, r, kok - yon * (kalin * .3), kok + yon * boy)


# ---------------------------------------------------------------- Gövde tüpü
def govde(y, S, K):
    """K["sinir"]: karın renginin bittiği açı, [(t, derece)]. K["boya"]: [(t0, t1, j0, j1, renk)], sonraki öncekini örter;
    j karından sırta çevre dilimi (0–9), 4 karın çizgisidir. Boya sınırları gerçek halka kenarına denk gelir."""
    kural = K.get("boya", [])
    sinir = sorted(K.get("sinir", [(0, 82)]))

    def aci(t, j):
        b = R(sinir[0][1] if t <= sinir[0][0] else sinir[-1][1] if t >= sinir[-1][0] else
              next(a1 + (a2 - a1) * yumusak(0, 1, (t - t1) / (t2 - t1)) for (t1, a1), (t2, a2) in zip(sinir, sinir[1:]) if t1 <= t <= t2))
        return b * j / HB if j <= HB else b + (math.pi - b) * (j - HB) / (YARI - HB)
    # Halkalar: her kontrol noktası; aralık uzunsa (uzun boyun) bölünür; boya sınırları eklenir, yakınındaki halka düşer
    ts = []
    for i in range(len(S.kontrol) - 1):
        n = max(1, round((S.merkez(i + 1) - S.merkez(i)).length / (.062 if S.ad != "Kucuk" else .050)))
        ts += [i + k / n for k in range(n)]
    ts.append(len(S.kontrol) - 1)
    zorunlu = sorted({t for k in kural for t in k[:2] if 0 < t < len(S.kontrol) - 1})
    ts = sorted([t for t in ts if all(abs(t - z) > .42 for z in zorunlu)] + zorunlu)

    def renk(t):
        def f(j):
            jj = j if j < YARI else N - 1 - j
            r = "sirt" if jj >= HB else "karin"
            for t0, t1, j0, j1, ad in kural:
                if t0 <= t <= t1 and j0 <= jj < j1: r = ad
            return r
        return f
    hs = []
    for t in ts:
        a = [aci(t, j) for j in range(YARI + 1)]
        hs.append(y.halka([S.nokta(t, x) for x in a] + [S.nokta(t, -x) for x in a[-2:0:-1]]))
    for i in range(len(ts) - 1): y.bagla(hs[i], hs[i + 1], "govde", renk((ts[i] + ts[i + 1]) / 2))
    y.kapat(hs[0], S.son, "govde", renk(-.1)); y.kapat(hs[-1], S.tepe, "govde", renk(len(S.kontrol)))
    y.yer = {v: t for t, h in zip(ts, hs) for v in h}
    for f in y.bm.faces:
        for v in f.verts:
            if v not in y.yer: y.yer[v] = 0 if v.co.z < .5 * S.tepe.z else 15
    y.bm.verts.index_update(); y.bm.verts.ensure_lookup_table()
    S.agac = BVHTree.FromPolygons([v.co.copy() for v in y.bm.verts], [[v.index for v in f.verts] for f in y.bm.faces])


# ---------------------------------------------------------------- Yüz
def goz_yeri(S, K, s):
    g = K.get("goz", {})
    ya, d = R(g.get("yan", 46)), R(g.get("dikey", 8))
    d = Vector((s * math.sin(ya) * math.cos(d), math.cos(ya) * math.cos(d), math.sin(d)))
    r = S.basR * g.get("r", .36)
    return S.bas_yuzeyi(d) - d * (r * g.get("gomme", .16)), d, r


def gozler(y, S, K):
    g = K.get("goz", {})
    for s, ad in ((1, "R"), (-1, "L")):
        c, d, r = goz_yeri(S, K, s)
        m = Matrix.Translation(c) @ d.to_track_quat('Z', 'Y').to_matrix().to_4x4()
        y.kure(m @ Matrix.Scale(r, 4), "goz" + ad, "gozaki", 10, 7)
        p = (d + EY * g.get("bakis", .45) + EZ * g.get("bakisZ", -.04)).normalized()
        rb = r * g.get("bebek", .36)
        y.kure(olcekle(Matrix.Translation(c + p * (r * .93)) @ p.to_track_quat('Z', 'Y').to_matrix().to_4x4(), rb, rb, r * .12), "goz" + ad, "bebek", 8, 3)
        # Üst kapak: ön kenarı bakışın biraz üstünde duran kubbe (uykulu bakış); kemik öne çevirince göz kapanır
        ust = (EZ - d * d.z).normalized(); yan = ust.cross(d).normalized()
        q = Matrix.Rotation(-R(g.get("kapak", 6)), 3, yan)
        rk = r * 1.09
        hs = [[c + q @ (d * (math.cos(e) * math.cos(a) * rk) + yan * (math.cos(e) * math.sin(a) * rk) + ust * (math.sin(e) * rk))
               for a in (2 * math.pi * i / 10 for i in range(10))] for e in (0, .55, 1.08)]
        y.loft(hs, "kapak" + ad, "kapak", c - q @ (ust * .001), c + q @ (ust * rk))


# Gagalar: kesit (ileri, yarı en, üst yükseklik, alt yükseklik, eksen z), hepsi baş yarıçapının katı; uc: üst ve alt uç
GAGA = {
    "serce": dict(z=-.10, kesit=[(-.20, .34, .30, .20, 0), (.12, .31, .25, .17, -.02), (.34, .19, .15, .10, -.06), (.50, .08, .06, .05, -.10)], uc=(.58, -.13), alt=(.52, -.13)),
    "ince": dict(z=-.08, kesit=[(-.20, .19, .16, .11, 0), (.14, .16, .13, .09, 0), (.42, .10, .08, .06, -.03), (.64, .045, .035, .03, -.07)], uc=(.74, -.10), alt=(.68, -.10)),
    "guvercin": dict(z=-.10, kesit=[(-.20, .24, .22, .15, 0), (.16, .23, .19, .14, .01), (.40, .19, .17, .11, 0), (.62, .15, .14, .06, -.04), (.76, .09, .10, .02, -.11)], uc=(.83, -.24), alt=(.70, -.10)),
    "marti": dict(z=-.10, kesit=[(-.20, .30, .30, .20, 0), (.22, .28, .26, .18, 0), (.58, .24, .22, .16, -.02), (.90, .21, .22, .15, -.05), (1.10, .13, .16, .05, -.13)], uc=(1.20, -.32), alt=(1.02, -.18)),
    "ordek": dict(z=-.16, kesit=[(-.20, .36, .30, .16, .04), (.20, .36, .22, .12, .02), (.60, .40, .13, .10, .00), (.92, .42, .10, .08, .01), (1.12, .33, .08, .06, .02)], uc=(1.20, .02), alt=(1.16, .01)),
    "kaz": dict(z=-.12, kesit=[(-.20, .36, .40, .20, .02), (.18, .35, .34, .18, .02), (.52, .32, .22, .14, .00), (.80, .28, .14, .10, -.02), (.98, .19, .09, .07, -.04)], uc=(1.06, -.06), alt=(1.02, -.06)),
    "karabatak": dict(z=-.10, kesit=[(-.20, .24, .22, .16, 0), (.30, .21, .17, .14, 0), (.75, .16, .13, .11, .00), (1.10, .13, .13, .07, .00), (1.24, .09, .11, .02, -.06)], uc=(1.28, -.26), alt=(1.16, -.06)),
    "kuzgun": dict(z=-.10, kesit=[(-.20, .32, .36, .20, 0), (.24, .29, .34, .18, .01), (.58, .22, .27, .13, -.02), (.88, .13, .17, .08, -.08), (1.02, .06, .08, .04, -.15)], uc=(1.10, -.23), alt=(1.02, -.18)),
    "baykus": dict(z=-.12, kesit=[(-.20, .18, .20, .16, .04), (.10, .17, .18, .15, .00), (.24, .13, .13, .12, -.10), (.30, .07, .07, .06, -.22)], uc=(.27, -.34), alt=(.20, -.24)),
    "horoz": dict(z=-.10, kesit=[(-.20, .26, .27, .18, 0), (.16, .24, .24, .16, 0), (.42, .17, .18, .11, -.03), (.62, .09, .10, .05, -.09)], uc=(.71, -.18), alt=(.62, -.14)),
    "ibibik": dict(z=-.10, kesit=[(-.20, .16, .15, .12, 0), (.30, .13, .11, .10, -.01), (.85, .10, .08, .08, -.07), (1.40, .07, .06, .055, -.21), (1.80, .035, .035, .03, -.38)], uc=(1.95, -.46), alt=(1.88, -.44)),
    "yalicapkini": dict(z=-.10, kesit=[(-.20, .24, .22, .18, 0), (.30, .21, .18, .15, 0), (.90, .15, .13, .11, -.01), (1.35, .08, .07, .06, -.02)], uc=(1.62, -.03), alt=(1.58, -.03)),
    "kirlangic": dict(z=-.12, kesit=[(-.20, .24, .16, .13, 0), (.10, .22, .13, .10, 0), (.26, .13, .08, .06, -.02)], uc=(.38, -.06), alt=(.34, -.06)),
}


def gaga(y, S, K):
    g = GAGA[K["gaga"]]
    b, q = S.basR, K.get("gagaBoy", 1.0)
    z = S.bas.z + g["z"] * b
    y0 = S.bas_yuzeyi(Vector((0, 1, g["z"]))).y
    S.gagaKok = Vector((0, y0 - .06 * b, z))
    ust, alt = [], []
    for f, w, hu, hd, dz in g["kesit"]:
        yy, zz = y0 + (f * q if f > 0 else f) * b, z + dz * b
        c = [(math.cos(math.pi * i / 5), math.sin(math.pi * i / 5)) for i in range(6)]
        ust.append([Vector((w * b * x, yy, zz + .0006 + hu * b * h)) for x, h in c] + [Vector((w * b * x, yy, zz + .0006)) for x in (-.4, .4)])
        alt.append([Vector((-w * b * x, yy, zz - .0006 - hd * b * h)) for x, h in c] + [Vector((w * b * x, yy, zz - .0006)) for x in (.4, -.4)])
    k = g["kesit"][0]
    y.loft(ust, "gagaUst", "gaga", Vector((0, y0 - .3 * b, z + k[2] * b * .4)), Vector((0, y0 + g["uc"][0] * q * b, z + g["uc"][1] * b)))
    y.loft(alt, "gagaAlt", "gagaAlt", Vector((0, y0 - .3 * b, z - k[3] * b * .4)), Vector((0, y0 + g["alt"][0] * q * b, z + g["alt"][1] * b)))
    S.gagaUcu = Vector((0, y0 + g["uc"][0] * q * b, z + g["uc"][1] * b))
    if K["gaga"] == "guvercin":     # gaga dibindeki beyaz kabarıklık
        y.kure(olcekle(tasi(0, y0 + .10 * b, z + .17 * b), .20 * b, .17 * b, .11 * b), "gagaUst", "cere", 8, 4)


# ---------------------------------------------------------------- Bacak ve ayak
def bacaklar(y, S, K):
    G = S.G
    boy, arka, r0 = G["parmak"]
    for s, ad in ((1, "R"), (-1, "L")):
        ps = [Vector((s * x, yy, z)) for x, yy, z, _ in G["bacak"]]
        rs = [r for *_, r in G["bacak"]]
        renk = ["bacakTuy" if i < G["tuyBacak"] else "bacak" for i in range(len(ps) - 1)]
        F = Vector((ps[-1].x, 0, 0))
        y.loft(yol_halkalari(ps, rs, 7), "bacak" + ad, renk, ps[0] + EZ * .01, F + EZ * .008)
        if K.get("perde", S.ad == "Su"):
            # Perdeli ayak: üç parmak sırtı ve aralarındaki alçak perde tek kapalı yüzey
            def yonde(aci, u, z): return F + Vector((math.sin(R(aci) * s) * u, math.cos(R(aci) * s) * u, z))
            cevre = [(180, arka, .010), (105, boy * .22, .008), (32, boy * .55, .010), (30, boy * .98, .006), (15, boy * .78, .005), (2, boy * 1.10, .006),
                     (-13, boy * .78, .005), (-28, boy * .98, .006), (-32, boy * .55, .010), (-105, boy * .22, .008)]
            u = y.halka([yonde(*c) for c in cevre]); a = y.halka([yonde(c, m, 0) for c, m, _ in cevre])
            y.kapat(u, F + EZ * (r0 * 2.2), "ayak" + ad, "bacak"); y.bagla(u, a, "ayak" + ad, "bacak"); y.kapat(a, F, "ayak" + ad, "bacak")
        else:
            for aci, b in ((-30, boy), (0, boy * 1.08), (30, boy), (180, arka)):
                d = Vector((math.sin(R(aci)) * s, math.cos(R(aci)), 0))
                k, u = F + EZ * r0 * .95, F + d * b + EZ * r0 * .45
                y.loft(yol_halkalari([k + d * .002, k.lerp(u, .55), k.lerp(u, .86)], [r0, r0 * .86, r0 * .6], 5, EZ), "ayak" + ad, "bacak", k - d * .004, u)


# ---------------------------------------------------------------- Kanatlar
def kanat_yolu(S, K, s):
    """Katlı kanadın durakları: gövdenin yanına oturan merkez, dışa bakan yön, yarı yükseklik, yarı kalınlık."""
    G, k = S.G, K.get("kanat", {})
    b, e = k.get("boy", 1.0), k.get("en", .94)
    bas = Vector((0, G["kanat"][0][0], G["kanat"][0][1]))
    out, sonX = [], None
    ham = G["kanat"] + [(*G["kanatUc"], 0, 0)]
    for i, (yy, z, h, kl) in enumerate(ham):
        yy = bas.y + (yy - bas.y) * b
        v, n = S.isin(Vector((1, yy, z)), -EX)
        out.append([v.x if v is not None else None, yy, z, n if n is not None else Vector((1, 0, .12)).normalized(), h * e, kl])
    ucX = G["kanatUcX"] * K.get("bicim", {}).get("en", 1.0)
    son = max(i for i, o in enumerate(out) if o[0] is not None)
    for i, o in enumerate(out):
        if o[0] is None: o[0] = out[son][0] + (ucX - out[son][0]) * (i - son) / (len(out) - 1 - son)
        o[0] = max(o[0], ucX)
    return [(Vector((s * (x - kl * .30), yy, z)), Vector((s * n.x, n.y, n.z)), h, kl) for x, yy, z, n, h, kl in out]


def katli_kanat(y, S, K):
    G, k = S.G, K.get("kanat", {})
    renk = k.get("renkler") or "kanat"
    for s, ad in ((1, "R"), (-1, "L")):
        yol = kanat_yolu(S, K, s)
        hs = []
        for i, (c, n, h, kl) in enumerate(yol[:-1]):
            T = (yol[i + 1][0] - yol[max(0, i - 1)][0]).normalized()
            W = (n - T * n.dot(T)).normalized(); H = T.cross(W) * (1 if T.cross(W).z > 0 else -1)
            hs.append([c + W * (kl * math.cos(a)) + H * (h * math.sin(a)) for a in (2 * math.pi * j / 10 for j in range(10))])
        c0 = yol[0]
        bas = Vector((c0[0].x, G["kanatBas"][0], G["kanatBas"][1]))
        hv = y.loft(hs, "kanat" + ad, renk, bas, yol[-1][0])
        for i, h in enumerate(hv):
            for v in h: y.yer[v] = i / (len(hv) - 1)
        # Uç tüyler: kabuğun altından çıkıp kuyruğa doğru uzanan yelpaze
        boy, en, kal = G["tuy"]
        boy *= k.get("tuyBoy", 1.0)
        a, b = yol[4][0], yol[-1][0]
        eks = (b - a).normalized()
        dis = Vector((s, 0, .10)).normalized()
        for m in range(G["tuySayi"]):
            f = m / max(1, G["tuySayi"] - 1)
            kok = a.lerp(b, .30 + .10 * f) + EZ * (G["kanat"][4][2] * (-.46 + .50 * f)) + EX * (s * (.004 + .004 * (1 - f)))
            yon = (eks + EZ * (-.10 + .16 * f)).normalized()
            tuy(y, kok, yon, dis, boy * (.86 + .22 * f), en * (1 - .10 * f), kal, "kanatUc" + ad, "ucTuy", k.get("ucRenk"))


# Açık kanat: (x, ön kenar y, arka kenar y, kalınlık) kökten uca; uc: uç noktası; tirtik: arka kenardaki tüy uçları
ACIK = {
    "serce": dict(yer=[(.050, .070, -.050, .040), (.110, .082, -.075, .034), (.175, .086, -.092, .028), (.240, .076, -.100, .022), (.300, .048, -.104, .016), (.350, .004, -.100, .011)], uc=(.378, -.066), tirtik=.022),
    "marti": dict(yer=[(.070, .100, -.060, .056), (.170, .122, -.082, .048), (.290, .140, -.072, .038), (.410, .126, -.060, .030), (.520, .082, -.062, .022), (.620, .024, -.072, .015), (.700, -.040, -.090, .010)], uc=(.755, -.104), tirtik=.014),
    "kirlangic": dict(yer=[(.045, .066, -.050, .034), (.100, .086, -.056, .028), (.170, .090, -.048, .022), (.240, .060, -.054, .017), (.310, .008, -.080, .012), (.380, -.062, -.118, .008)], uc=(.440, -.142), tirtik=.012),
}


def acik_kanat(y, S, K):
    k = K.get("kanat", {})
    A, siyah = ACIK[k["acik"]], k.get("siyahBas", 99)
    z = S.kesit(6)[1].z - .030
    y0 = S.merkez(5).y - .045
    S.acik = (A, y0, z)
    for s, ad in ((1, "R"), (-1, "L")):
        hs = []
        ham = []
        for i, st in enumerate(A["yer"]):       # arka kenar tüy tüy: ara durak eklenir
            ham.append((*st, 0))
            if i + 1 < len(A["yer"]):
                ham.append((*[(p + q) / 2 for p, q in zip(st, A["yer"][i + 1])], 1))
        for x, on, ar, kl, ek in ham:
            ar -= A["tirtik"] * ek
            c = on - ar
            zc = z + .05 * (x - A["yer"][0][0])
            kesit = [(on, 0), (on - .22 * c, .55 * kl), (on - .60 * c, .34 * kl), (ar, .0012), (ar, -.0012), (on - .60 * c, -.14 * kl), (on - .22 * c, -.36 * kl)]
            hs.append([Vector((s * x, y0 + yy, zc + dz)) for yy, dz in kesit])
        def renk(i):
            def f(j):
                if i >= siyah: return "ucTuy"
                if j in (2, 3) and k.get("arkaKenar"): return k["arkaKenar"]
                return "kanat" if j < 3 else "kanatAlt"
            return f
        hv = [y.halka(h) for h in hs]
        for i, (a, b) in enumerate(zip(hv, hv[1:])): y.bagla(a, b, "acik" + ad, renk(i))
        x0 = A["yer"][0][0]
        y.kapat(hv[0], Vector((s * (x0 - .03), y0 + .01, z)), "acik" + ad, renk(0))
        y.kapat(hv[-1], Vector((s * A["uc"][0], y0 + A["uc"][1], z + .05 * (A["uc"][0] - x0))), "acik" + ad, renk(len(hv)))


# ---------------------------------------------------------------- Kuyruk
def kuyruk(y, S, K):
    k = K.get("kuyruk", {})
    n, boy, en = k.get("adet", 3), k.get("boy", .12), k.get("en", .050)
    kok, kalk, aci = S.kuyrukKok + EY * .020, R(k.get("kalk", -14)), k.get("aci", 12)
    for i in sorted(range(n), key=lambda i: -abs(i - (n - 1) / 2)):
        m = i - (n - 1) / 2
        a = R(aci * m)
        b = boy * (1 + k.get("catal", 0) * abs(m) / max(1, (n - 1) / 2) - k.get("yuvar", .10) * abs(m) / max(1, (n - 1) / 2))
        yon = Vector((math.sin(a) * math.cos(kalk), -math.cos(a) * math.cos(kalk), math.sin(kalk)))
        ust = Vector((0, math.sin(kalk), math.cos(kalk)))
        tuy(y, kok + ust * (.0035 * (1.5 - abs(m))), yon, ust, b, en, k.get("kalin", .012), "kuyruk", "kuyruk", k.get("uc"), k.get("sivri", .62))


# ---------------------------------------------------------------- İskelet
# Yönler sabittir (kuşun biçimine bağlı değil); böylece ortak klipler bütün kuşlarda aynı görünür.
def kemikler(S, K, hepsi=False):
    """hepsi: klip iskeletinde katlı ve açık kanat kemikleri birlikte bulunur."""
    G = S.G
    P = [("Kok", Vector(), EY * .08, None, False),
         ("Kalca", Vector((0, *G["kalca"])), EZ * .05, "Kok", True),
         ("Omurga", S.merkez(4.0), EZ * .05, "Kalca", True),
         ("Boyun1", S.merkez(7.2), EZ * .05, "Omurga", True),
         ("Boyun2", S.merkez(8.9), EZ * .05, "Boyun1", True),
         ("Bas", S.merkez(10.3), EZ * .05, "Boyun2", True),
         ("AltGaga", S.gagaKok, EY * .04, "Bas", True),
         ("Kuyruk", S.kuyrukKok + EY * .02, -EY * .05, "Kalca", True)]
    for s, ad in ((1, "R"), (-1, "L")):
        c, d, _ = goz_yeri(S, K, s)
        P.append(("GozKapak_" + ad, c, d * .03, "Bas", True))
        b = [Vector((s * x, yy, z)) for x, yy, z, _ in G["bacak"]]
        F = Vector((b[-1].x, 0, G["parmak"][2]))
        P += [("Uyluk_" + ad, b[0], b[2] - b[0], "Kalca", True), ("Incik_" + ad, b[2], b[5] - b[2], "Uyluk_" + ad, True),
              ("Tarsus_" + ad, b[5], F - b[5], "Incik_" + ad, True), ("Parmak_" + ad, F, EY * .04, "Tarsus_" + ad, True)]
        if K.get("ucar") or hepsi:
            A, y0, z = S.acik
            x = [A["yer"][0][0], A["yer"][2][0], A["yer"][-2][0]]
            for i, (ad2, usta) in enumerate((("UstKol_", "Omurga"), ("OnKol_", "UstKol_" + ad), ("El_", "OnKol_" + ad))):
                on = [q for q in A["yer"] if q[0] == x[i]][0]
                P.append((ad2 + ad, Vector((s * x[i], y0 + on[1] - .02, z + .05 * (x[i] - x[0]))), EX * (s * .05), usta, True))
        if not K.get("ucar") or hepsi:
            yol = kanat_yolu(S, K, s)
            P += [("Kanat_" + ad, yol[1][0].copy(), -EY * .05, "Omurga", True), ("KanatUc_" + ad, yol[4][0].copy(), -EY * .05, "Kanat_" + ad, True)]
    P += [("Soket_Bas", S.tepe, EZ * .04, "Bas", False), ("Soket_Gaga", S.gagaUcu, EY * .04, "Bas", False),
          ("Soket_Gogus", S.nokta(5, 0), EY * .04, "Omurga", False)]
    return P


def iskelet_kur(liste):
    a = bpy.data.armatures.new("Iskelet"); ia = bpy.data.objects.new("Iskelet", a)
    bpy.context.scene.collection.objects.link(ia)
    bpy.context.view_layer.objects.active = ia
    bpy.ops.object.mode_set(mode='EDIT')
    for ad, bas, yon, usta, deform in liste:
        e = a.edit_bones.new(ad); e.head, e.tail = bas, bas + yon; e.use_deform = deform
        e.align_roll(EY if abs(yon.normalized().z) > .7 else EZ)
        if usta: e.parent = a.edit_bones[usta]
    bpy.ops.object.mode_set(mode='OBJECT')
    return ia


# ---------------------------------------------------------------- Ağırlık
OMURGA = [("Kalca", 3.4, .9), ("Omurga", 6.4, .8), ("Boyun1", 8.3, .7), ("Boyun2", 10.0, .6), ("Bas", None, None)]


def tup_agirligi(t):
    w, kalan = {}, 1.0
    for ad, son, yari in OMURGA:
        g = 1 - yumusak(son - yari, son + yari, t) if son else 1
        w[ad] = kalan * g; kalan *= 1 - g
    return {a: x for a, x in w.items() if x > .004}


def agirlik(parca, v, y, S, yakin):
    p, s = v.co, parca[-1]
    if parca == "govde": return tup_agirligi(y.yer[v])
    if parca == "gagaAlt": return {"AltGaga": 1}
    if parca.startswith("kapak"): return {"GozKapak_" + s: 1}
    if parca.startswith("goz") and s in "RL" or parca in ("gagaUst", "sapka", "gozluk", "ibik", "bas"): return {"Bas": 1}
    if parca.startswith("bacak"):
        b = S.G["bacak"]
        d1, d2 = b[2][2], b[5][2]
        u = yumusak(d1 - .014, d1 + .014, p.z); t = 1 - yumusak(d2 - .009, d2 + .009, p.z)
        return {"Uyluk_" + s: u, "Incik_" + s: (1 - u) * (1 - t), "Tarsus_" + s: t}
    if parca.startswith("ayak"):
        k = yumusak(.006, .020, math.hypot(p.x - (1 if s == "R" else -1) * S.G["bacak"][-1][0], p.y))
        return {"Tarsus_" + s: 1 - k, "Parmak_" + s: k}
    if parca.startswith("kanatUc"): return {"KanatUc_" + s: 1}
    if parca.startswith("kanat"):
        u = yumusak(.42, .78, y.yer.get(v, 0 if p.y > 0 else 1))
        return {"Kanat_" + s: 1 - u, "KanatUc_" + s: u}
    if parca.startswith("acik"):
        A = S.acik[0]["yer"]
        x1, x2, x = A[2][0], A[-2][0], abs(p.x)
        a, b = yumusak(x1 - .04, x1 + .04, x), yumusak(x2 - .04, x2 + .04, x)
        o = 1 - yumusak(A[0][0] - .02, A[0][0] + .03, x)
        return {"Omurga": o, "UstKol_" + s: (1 - o) * (1 - a), "OnKol_" + s: a * (1 - b), "El_" + s: b}
    if parca == "kuyruk": return {"Kuyruk": 1}
    return yakin(p)          # atkı, fular, önlük: altındaki gövdeyle aynı


# ---------------------------------------------------------------- Üretim
def uret(ad, K):
    """Kuşu kurar: gövde, yüz, bacak, kanat, kuyruk ve K["parca"]'daki ekler (KusParca)."""
    S = Sekil(K["govde"], **K.get("bicim", {}))
    renk = dict(gozaki=(3, 2), bebek=(3, 0), cere=(0, 4), gaga=(9, 13), bacak=(14, 1), karin=(0, 8), sirt=(9, 11), kanat=(8, 3), ucTuy=(8, 2), kuyruk=(8, 2))
    renk.update(K.get("renk", {}))
    for a, b in (("gagaAlt", "gaga"), ("bacakTuy", "karin"), ("kapak", "sirt"), ("kanatAlt", "karin")): renk.setdefault(a, renk[b])
    y = Yapici(renk)
    govde(y, S, K); gozler(y, S, K); gaga(y, S, K); bacaklar(y, S, K)
    (acik_kanat if K.get("ucar") else katli_kanat)(y, S, K)
    if K.get("kuyruk", {}) is not None: kuyruk(y, S, K)
    for p in K.get("parca", []):
        f, ayar = p if isinstance(p, tuple) else (p, {})
        f(y, S, K, **ayar)
    bm = y.bm
    # Ağırlık
    parca = {v: y.adlar[v.link_faces[0][y.parca]] for v in bm.verts}
    gv = [v for v in bm.verts if parca[v] == "govde"]
    kd = KDTree(len(gv))
    for i, v in enumerate(gv): kd.insert(v.co, i)
    kd.balance()
    agr = {v: agirlik(parca[v], v, y, S, lambda p: tup_agirligi(y.yer[gv[kd.find(p)[1]]])) for v in bm.verts}
    bm.verts.index_update()
    agr = {v.index: w for v, w in agr.items()}
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    uv = bm.loops.layers.uv.new("UVMap")
    for f in bm.faces:
        s, k = y.renkler[f[y.renk]]
        for l in f.loops: l[uv].uv = ((k * 16 + 8) / 256, 1 - (s * 16 + 8) / 256)
    for e in bm.edges:
        if len(e.link_faces) != 2: continue
        esik = 14 if y.adlar[e.link_faces[0][y.parca]] in y.keskin else 48
        if e.calc_face_angle(0) > R(esik): e.smooth = False
    acik = sum(1 for e in bm.edges if len(e.link_faces) != 2)
    say = {}
    for f in bm.faces: say[y.adlar[f[y.parca]]] = say.get(y.adlar[f[y.parca]], 0) + len(f.verts) - 2
    liste = kemikler(S, K)
    me = bpy.data.meshes.new(ad); bm.to_mesh(me); bm.free()
    me.materials.append(U.materyal())
    ob = bpy.data.objects.new(ad, me); bpy.context.scene.collection.objects.link(ob)
    ia = iskelet_kur(liste)
    for v in me.vertices:
        w = {k: a for k, a in agr[v.index].items() if a > .004}
        top = sum(w.values())
        for k, a in w.items(): (ob.vertex_groups.get(k) or ob.vertex_groups.new(name=k)).add([v.index], a / top, 'REPLACE')
    ob.parent = ia
    ob.modifiers.new("Iskelet", 'ARMATURE').object = ia
    print("KUS", ad, K["govde"], "üçgen", sum(say.values()), "nokta", len(me.vertices), "açık", acik, "kemik", max(len(v.groups) for v in me.vertices),
          "boy %.2f" % max(v.co.z for v in me.vertices), "alt %.3f" % min(v.co.z for v in me.vertices),
          " ".join("%s:%d" % t for t in sorted(say.items(), key=lambda t: -t[1])[:9]))
    return ob, ia
