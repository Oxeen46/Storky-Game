# Storky · Tekneler: kuş sandalları, mavna, yelkenli, The Daisy, avcı teknesi (Oturum 26).
# Çalıştırma: blender -b --factory-startup -P YeniTekne.py -- [Ad1 Ad2 ...]
# Pivot su çizgisinin ortası (z = 0 su yüzeyi); pruva +Y. Suda sallanma Unity'de bütün nesneye verilir.
exec(open(r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\Kaynak\Blender\KaliteKiti.py", encoding="utf-8").read())

SU = (0.10, 0.32, 0.45, 1)


# ---------------------------------------------------------------- Hafif parçalar (bütçe: pahsız, görünmeyen yüzü olmayan)
YUZLER = {"z-": (0, 2, 3, 1), "z+": (4, 5, 7, 6), "y-": (0, 1, 5, 4), "y+": (2, 6, 7, 3), "x-": (0, 4, 6, 2), "x+": (1, 3, 7, 5)}


def blok8(n, P, h, at=""):
    """Sekiz köşeli (sıra: x | y << 1 | z << 2) katı; at: konmayacak yüzler, ör. "y- z-"."""
    return n.ag(P, [f for k, f in YUZLER.items() if k not in at], n._renk(h), kapali=False)


def blok(n, c, b, h, don=(0, 0, 0), at=""):
    """Pahsız kutu (12 üçgen, at ile daha az)."""
    M = Matrix.Translation(Vector(c)) @ R(*don)
    P = [M @ Vector((((i & 1) - 0.5) * b[0], (((i >> 1) & 1) - 0.5) * b[1], (((i >> 2) & 1) - 0.5) * b[2])) for i in range(8)]
    return blok8(n, P, h, at)


def duz(n, x, y, z, w, h, renk):
    """XZ düzleminde +Y'ye bakan düz levha (taş rengi, doğrama çıtası): 2 üçgen."""
    a, b = w / 2, h / 2
    return n.ag([(x - a, y, z - b), (x - a, y, z + b), (x + a, y, z + b), (x + a, y, z - b)], [(0, 1, 2, 3)], n._renk(renk), kapali=False)


class Govde:
    """Kaplama tahtaları üst üste binen, eğri kesitli tekne gövdesi."""

    def __init__(s, n, L, W, dip, bord, bas, kic, kicgen, renkler, ic_renk, K=6, kal=0.05, kupeste=("D3.4", 0.1, 0.07),
                 st=20, dolgun=0.62, posta=True, sivri=2.0, bindirme=0.018, burun=0.16, genis=0.45, sade=False):
        s.n, s.L, s.W, s.dip, s.bord, s.bas, s.kic, s.kicgen = n, L, W, dip, bord, bas, kic, kicgen
        s.dolgun, s.kal, s.sivri, s.burun, s.genis = dolgun, kal, sivri, burun, genis
        s.sade = sade          # az üçgenli gövde: içte az kaplama, bindirme yalnızca renk değişiminde
        T = [i / st for i in range(st + 1)]
        T = [t if t < 0.8 else 0.8 + (t - 0.8) for t in T]
        T[-1] = 0.995
        for yan in (-1, 1):
            for dis in (True, False):
                KK = min(K, 3) if sade and not dis else K
                for k in range(KK):
                    a, b = k / KK, (k + 1) / KK
                    P, Y = [], []
                    e = bindirme if dis and (not sade or k == 0 or renkler[k] != renkler[k - 1]) else 0
                    for t in T:
                        for q, pay in ((a, e), (b, 0)):
                            x, y, z = s.nokta(t, q, 0 if dis else kal)
                            P.append((yan * (x + pay), y, z - (e * 0.4 if pay else 0)))
                    for i in range(st):
                        f = (2 * i, 2 * i + 2, 2 * i + 3, 2 * i + 1)
                        Y.append(f if (yan > 0) == dis else f[::-1])
                    n.ag(P, Y, renkler[k] if dis else ic_renk, kapali=False)
                    if e and k:                                     # bindirme altı
                        P = []
                        for t in T:
                            x, y, z = s.nokta(t, a, 0)
                            P += [(yan * x, y, z), (yan * (x + bindirme), y, z - bindirme * 0.4)]
                        n.ag(P, [(2 * i, 2 * i + 2, 2 * i + 3, 2 * i + 1) if yan > 0 else (2 * i + 1, 2 * i + 3, 2 * i + 2, 2 * i) for i in range(st)], renkler[k], kapali=False)
        if kicgen > 0.05:                                           # kıç aynası
            for dis in (True, False):
                P = [s.nokta(0, k / K, 0) for k in range(K + 1)]
                y = P[0][1] + (0 if dis else kal)
                Q = [(x, y, z) for x, _, z in P] + [(-x, y, z) for x, _, z in reversed(P) if x > 1e-4]
                n.ag(Q, [tuple(range(len(Q)))[::-1] if not dis else tuple(range(len(Q)))], renkler[-2] if dis else ic_renk, kapali=False)
                f = n.bm.faces[-1] if False else None
            n.bm.faces.ensure_lookup_table()
            for f, ters in ((n.bm.faces[-2], -1), (n.bm.faces[-1], 1)):
                f.normal_update()
                if f.normal.y * ters < 0:
                    f.normal_flip()
        # küpeşte, omurga ve pruva direği
        kr, kw, kh = kupeste
        for yan in (-1, 1):
            n.boru([self_v(yan, s.nokta(t, 1, kal / 2)) for t in T], 1.0, kr, kesit=[(-kw / 2, -kh / 2), (kw / 2, -kh / 2), (kw / 2, kh / 2), (-kw / 2, kh / 2)], yukari=(0, 0, 1))
        if kicgen > 0.05:
            x, y, z = s.nokta(0, 1, 0)
            n.kutu((0, y + kal / 2, z), (2 * x + kw * 0.6, kw, kh), kr, pah=0.01)
        if posta:                                                   # içteki kaburgalar
            ara = 1.1 if sade else 0.55
            for i in range(1 if sade else 2, int(L / ara) - (0 if sade else 1)):
                t = i / int(L / ara)
                if t > 0.93:
                    break
                for yan in (-1, 1):
                    n.boru([self_v(yan, s.nokta(t, q, kal + 0.015)) for q in ((0.12, 0.5, 0.97) if sade else (0.12, 0.35, 0.6, 0.97))], 1.0, "D3.3",
                           kesit=[(-0.03, -0.025), (0.03, -0.025), (0.03, 0.025), (-0.03, 0.025)], kapak=False)

    def gen(s, t):
        if t < s.genis:
            return s.W / 2 * (s.kicgen + (1 - s.kicgen) * math.sin(math.pi / 2 * max(t, 0.0) / s.genis) ** 0.85)
        u = (t - s.genis) / (1 - s.genis)
        return s.W / 2 * max(0.012, (1 - u ** s.sivri) ** 0.8)

    def ust(s, t):
        return s.bord + (s.bas * ((t - 0.4) / 0.6) ** 2 if t > 0.4 else s.kic * ((0.4 - t) / 0.4) ** 2)

    def alt(s, t):
        k = max(0.0, (t - (1 - s.burun * 1.6)) / (s.burun * 1.6))
        return -s.dip + (s.ust(1) + s.dip) * 0.55 * k ** 2.2 + (s.dip * 0.5 * ((0.15 - t) / 0.15) ** 2 if t < 0.15 and s.kicgen < 0.95 else 0)

    def nokta(s, t, q, ic=0.0):
        """t: kıç 0 - baş 1, q: omurga 0 - küpeşte 1, ic: içeri pay."""
        w = max(0.0, s.gen(t) - ic)
        x = w * math.sin(q * math.pi / 2) ** s.dolgun
        za, zu = s.alt(t) + ic, s.ust(t)
        z = za + (zu - za) * (1 - math.cos(q * math.pi / 2)) ** 0.9
        one = s.burun * s.L * 0.45 * max(0, (t - 0.6) / 0.4) ** 2 * (q - 0.5)   # pruva öne yatık
        return (x, -s.L / 2 + t * s.L * 0.96 + one, z)

    def yari(s, y, z, ic=None):
        """Verilen y ve z'de iç yarı genişlik."""
        ic = s.kal if ic is None else ic
        t = max(0, min(1, (y + s.L / 2) / (s.L * 0.96)))
        za, zu = s.alt(t) + ic, s.ust(t)
        u = max(0.0, min(1.0, (z - za) / (zu - za)))
        q = math.acos(max(0, 1 - u ** (1 / 0.9))) / (math.pi / 2)
        return max(0.0, s.gen(t) - ic) * math.sin(q * math.pi / 2) ** s.dolgun

    def doseme(s, z, y0, y1, renk, tahta=0.16, boyuna=False, kal=0.04, alt="D3.2"):
        """Gövdenin içine oturan tahta döşeme."""
        n = s.n
        if boyuna:
            m = max(1, int(s.W / tahta))
            for i in range(m):
                x = -s.W / 2 + (i + 0.5) * s.W / m
                ys = [y0 + (y1 - y0) * k / 40 for k in range(41)]
                ic = [y for y in ys if s.yari(y, z) > abs(x) + s.W / m / 2 - 0.02]
                if len(ic) > 1 and ic[-1] - ic[0] > 0.2:
                    a = ic[0]                                       # uzun tahta parçalara bölünür
                    while a < ic[-1] - 0.05:
                        b = min(ic[-1], a + s.n.rng.uniform(1.6, 3.2) * (1.7 if s.sade else 1))
                        if ic[-1] - b < 0.5:
                            b = ic[-1]
                        if s.sade:                                  # yalnızca üst yüz (altında koyu düz taban var)
                            x0, x1, zz = x - s.W / m / 2 + 0.01, x + s.W / m / 2 - 0.01, z + kal / 2
                            n.ag([(x0, a, zz), (x1, a, zz), (x1, b - 0.02, zz), (x0, b - 0.02, zz)], [(0, 1, 2, 3)], n._renk(renk), kapali=False)
                        else:
                            n.kutu((x, (a + b) / 2, z), (s.W / m - 0.012, b - a - 0.015, kal), renk, pah=0.006)
                        a = b
            P = [(s.yari(y, z) + 0.01, y) for y in [y0 + (y1 - y0) * k / 24 for k in range(25)]]
            Q = [(x, y, z - 0.005) for x, y in P] + [(-x, y, z - 0.005) for x, y in reversed(P)]
            n.ag(Q, [tuple(range(len(Q)))], alt, kapali=False)
            n.bm.faces.ensure_lookup_table()
            n.bm.faces[-1].normal_update()
            if n.bm.faces[-1].normal.z < 0:
                n.bm.faces[-1].normal_flip()
        else:
            m = max(1, int((y1 - y0) / tahta))
            for i in range(m):
                a, b = y0 + i * (y1 - y0) / m, y0 + (i + 1) * (y1 - y0) / m
                w0, w1 = s.yari(a, z), s.yari(b, z)
                if min(w0, w1) < 0.04:
                    continue
                n.ag([(-w0, a, z - 0.02), (w0, a, z - 0.02), (w1, b, z - 0.02), (-w1, b, z - 0.02)], [(0, 1, 2, 3)], "D3.1", kapali=False)
                n.ag([(-w0, a + 0.008, z), (w0, a + 0.008, z), (w1, b - 0.008, z), (-w1, b - 0.008, z)], [(0, 1, 2, 3)], renk, kapali=False)
                n.ag([(-w0, a + 0.008, z), (w0, a + 0.008, z), (w0, a + 0.008, z - kal), (-w0, a + 0.008, z - kal)], [(3, 2, 1, 0)], "D3.1", kapali=False)

    def oturak(s, y, z, renk, gen=0.26, kal=0.045):
        w = s.yari(y, z) + 0.02
        s.n.kutu((0, y, z), (2 * w, gen, kal), renk, pah=0.012)
        for yan in (-1, 1):                                         # dirsek
            s.n.boru([(yan * (w - 0.05), y, z - 0.2), (yan * (w - 0.18), y, z - 0.03)], 0.02, "D3.2", 5)

    def carpisma(s, guverte=None):
        """Gövde dışbükey dilimler hâlinde; guverte verilirse içi o yüksekliğe kadar doludur."""
        for i in range(5):
            t0, t1 = i / 5, (i + 1) / 5 * 0.998
            P = []
            for t in (t0, t1):
                za = s.alt(t)
                zu = s.ust(t) if guverte is None else guverte
                for q in (0.02, 0.4, 1.0):
                    x, y, z = s.nokta(t, q)
                    P += [(x, y, min(z, zu)), (-x, y, min(z, zu))]
            s.n.c_kabuk(P)
        if guverte is not None:
            for i in range(5):
                t0, t1 = i / 5, (i + 1) / 5 * 0.998
                for yan in (-1, 1):
                    s.n.c_kabuk([(yan * (s.nokta(t, 1)[0] - d), s.nokta(t, 1)[1], z) for t in (t0, t1) for d in (-0.02, 0.15) for z in (guverte - 0.1, s.ust(t))])


def self_v(yan, p):
    return (yan * p[0], p[1], p[2])


def kus_boynu(n, g, boy, renk, kal=0.12):
    """Pruvada kuş boynu ve başı biçiminde oyma baş; kıvrımı omurgadan yükselir."""
    x, y, z = g.nokta(1, 1, 0)
    _, y0, z0 = g.nokta(0.9, 0.0, 0)
    P = [Vector((0, y0, z0 - 0.03)), Vector((0, g.nokta(0.97, 0.0)[1] + 0.05, g.nokta(0.97, 0)[2] - 0.02)),
         Vector((0, y + 0.06, z * 0.55 + g.alt(1) * 0.45)), Vector((0, y + 0.1, z + boy * 0.1)), Vector((0, y + 0.06, z + boy * 0.45)),
         Vector((0, y - 0.02, z + boy * 0.75)), Vector((0, y + 0.04, z + boy * 0.98)), Vector((0, y + boy * 0.22, z + boy * 1.06))]
    k = [0.8, 1.0, 1.1, 1.0, 0.82, 0.72, 0.82, 0.78]
    n.boru(P, [kal * v for v in k], renk, 7)
    u = P[-1]
    n.kure(u + Vector((0, 0.0, 0.0)), kal * 1.15, renk, 2, (0.9, 1.2, 0.95))
    n.torna([(kal * 0.62, 0), (kal * 0.5, boy * 0.16), (0.0, boy * 0.42)], "D12.1", 6, u + Vector((0, kal * 0.9, -0.02)), (-98, 0, 0), olcek=(1, 0.8))
    for s in (-1, 1):
        n.kure(u + Vector((s * kal * 0.92, kal * 0.35, kal * 0.3)), kal * 0.2, "D13.8", 1)


def kurek(n, a, b, renk="D3.4", pala="D3.5"):
    """a kabza ucu, b pala ucu."""
    a, b = Vector(a), Vector(b)
    d = (b - a).normalized()
    c = b - d * 0.55
    n.silindir(a, c, 0.024, renk, 7)
    n.silindir(a, a + d * 0.2, 0.03, "D3.2", 7)
    M = Matrix.Translation(c) @ d.to_track_quat('Y', 'Z').to_matrix().to_4x4()
    n.ag([M @ Vector(p) for p in [(-0.03, 0, 0.02), (0.03, 0, 0.02), (0.085, 0.2, 0.012), (0.09, 0.5, 0.008), (0.04, 0.56, 0.006), (-0.04, 0.56, 0.006), (-0.09, 0.5, 0.008), (-0.085, 0.2, 0.012),
                                  (-0.03, 0, -0.02), (0.03, 0, -0.02), (0.085, 0.2, -0.012), (0.09, 0.5, -0.008), (0.04, 0.56, -0.006), (-0.04, 0.56, -0.006), (-0.09, 0.5, -0.008), (-0.085, 0.2, -0.012)]],
         [tuple(range(8)), tuple(range(15, 7, -1))] + [(i, (i + 1) % 8, (i + 1) % 8 + 8, i + 8) for i in range(8)], pala)


def halat(n, c, r=0.16, tur=3, kal=0.028, renk="D5.8", sade=False):
    """Kangal halat."""
    P = []
    d = 8 if sade else 12
    tur = min(tur, 3) if sade else tur
    for i in range(tur * d + 1):
        a = 2 * math.pi * i / d
        rr = r - 0.004 * i / 3
        P.append((c[0] + math.cos(a) * rr, c[1] + math.sin(a) * rr, c[2] + kal + i / d * kal * (1.6 if sade else 1.2)))
    P.append((c[0] + r * 1.5, c[1] + r * 0.4, c[2] + kal))
    n.boru(P, kal, renk, 3 if sade else 5)


def bayrak_yuvasi(n, p, renk="D11.10"):
    """Flag Check bayrak direğinin oturacağı pirinç yuva."""
    n.torna([(0.07, -0.12), (0.07, 0.0), (0.055, 0.02), (0.035, 0.02), (0.035, -0.1), (0, -0.1)], [renk, renk, renk, "D11.1", "D11.1"], 10, p, acik=True)


# ---------------------------------------------------------------- Kuş sandalı
def sandal(ad, tohum, renk, serit, kupeste, bas_renk, kurekli=True):
    n = Nesne(ad, tohum)
    g = Govde(n, 4.2, 1.6, 0.22, 0.5, 0.42, 0.2, 0.52, [renk[0], renk[0], renk[1], renk[1], renk[2], serit], ["D3.4", "D3.5", "D3.3"], K=6, kupeste=(kupeste, 0.11, 0.07))
    g.doseme(0.1, -1.95, 1.5, ["D3.4", "D3.5", "D3.3"], 0.15)
    for y in (-1.5, -0.35, 0.75):
        g.oturak(y, 0.32, "D3.5", 0.28)
    g.doseme(0.40, 1.15, 1.75, ["D3.4", "D3.5"], 0.14)
    kus_boynu(n, g, 0.62, bas_renk, 0.085)
    for yan in (-1, 1):                                             # kürek ıskarmozu
        x = g.yari(0.1, g.ust(0.5), 0.0)
        z = g.ust(0.53)
        n.boru([(yan * x, 0.02, z), (yan * x, 0.02, z + 0.13)], 0.016, "D11.10", 5)
        n.boru([(yan * x, 0.14, z), (yan * x, 0.14, z + 0.13)], 0.016, "D11.10", 5)
        if kurekli:
            kurek(n, (yan * 0.28, 0.25, 0.62), (yan * 1.75, -0.35, 0.16))
        else:
            kurek(n, (yan * 0.22, -1.35, 0.375), (yan * 0.30, 1.0, 0.37))
    halat(n, (0.12, 1.42, 0.40), 0.13)
    n.silindir((0, 1.5, 0.4), (0, 1.5, 0.58), 0.035, "D3.2", 7)
    y = -4.2 / 2
    n.kutu((0, y - 0.03, 0.18), (0.05, 0.08, 0.75), "D3.2", pah=0.012)            # dümen
    n.prizma([(y - 0.05, 0.1), (y - 0.32, 0.02), (y - 0.34, -0.2), (y - 0.05, -0.2)], 0.045, "D3.4", 'x')
    n.boru([(0, y - 0.03, 0.56), (0, y + 0.18, 0.78), (0, y + 0.55, 0.8)], [0.028, 0.026, 0.02], "D3.4", 6)
    bayrak_yuvasi(n, (0.42, -1.9, 0.62))
    n.kutu((0.42, -1.93, 0.56), (0.18, 0.16, 0.05), "D3.3", pah=0.01)
    if not kurekli:                                                 # ikinci sandalda balık sepeti ve ağ
        n.torna([(0.17, -0.04), (0.23, 0.2), (0.24, 0.24), (0.2, 0.24), (0.16, 0.0), (0, 0.0)], ["D5.7", "D5.8", "D5.6", "D5.6", "D5.6"], 10, (-0.28, 0.2, 0.14), acik=True)
        for i in range(8):
            a = i * 0.8
            with n.yer((-0.28 + math.cos(a) * 0.09, 0.2 + math.sin(a) * 0.09, 0.31), (60, 0, math.degrees(a))):
                n.kure((0, 0, 0.05), 0.075, ["D9.3", "D11.4", "D9.13"], 1, (0.45, 0.75, 1.7))
                n.prizma([(-0.05, 0), (0.05, 0), (0, -0.07)], 0.02, "D9.2", 'y', (0, 0, 0.2), (0, 180, 0))
    g.carpisma()
    n.bitir("Tekneler", [((0.8, 1, 0.6), 1.1), ((-1, -0.75, 0.8), 1.1), ((1, 0.15, 0.1), 1.1)], zemin=SU)


@model
def SandalKus01():
    sandal("SandalKus01", 1, ("D8.2", "D13.1", "D13.1"), "D13.3", "D13.3", "D3.4")


@model
def SandalKus02():
    sandal("SandalKus02", 2, ("D9.6", "D9.8", "D9.8"), "D13.2", "D13.2", "D3.5", False)


# ---------------------------------------------------------------- Kuş mavnası
def paket(n, c, b, renk, ip, don=0):
    with n.yer(c, (0, 0, don)):
        n.kutu((0, 0, b[2] / 2), b, renk, pah=0.015)
        blok(n, (0, 0, b[2] / 2), (b[0] + 0.03, 0.035, b[2] + 0.03), ip, at="z-")
        blok(n, (0, 0, b[2] / 2), (0.035, b[1] + 0.03, b[2] + 0.03), ip, at="z-")
        for a in (40, 140, 220, 320):
            d = Vector((math.cos(math.radians(a)), math.sin(math.radians(a)), 0.5)) * 0.08
            n.yaprak([(0, 0, b[2] + 0.005), d + Vector((0.03, 0, b[2])), d + Vector((-0.03, 0.02, b[2]))], ip, kal=0.012)


def kucuk_fici(n, c, H, R, yatik=None):
    with n.yer(c, yatik or (0, 0, 0)):
        p = [(R * (0.8 + 0.2 * math.sin(math.pi * t)), H * t) for t in (0, 0.2, 0.5, 0.8, 1)]
        n.torna(p, ["D3.3", "D3.4", "D3.3", "D3.4"], 8)
        for t in (0.2, 0.8):
            r = R * (0.8 + 0.2 * math.sin(math.pi * t)) + 0.012
            n.torna([(r, H * t - 0.03), (r, H * t + 0.03)], "D11.2", 8, acik=True)
        n.torna([(R * 0.7, H + 0.016), (0, H + 0.016)], "D3.2", 8, acik=True)


@model
def MavnaKus01():
    """8 m kuş mavnası: yayvan gövde, saz gölgelik altında paket ve fıçılar; burnu açık (bayrak ve konma yeri)."""
    n = Nesne("MavnaKus01", 4)
    r = n.rng
    g = Govde(n, 7.8, 3.1, 0.3, 0.55, 0.5, 0.22, 0.78, ["D13.3", "D13.3", "D9.7", "D13.1", "D8.2", "D13.1"], ["D3.4", "D3.3"], K=6, kupeste=("D3.4", 0.15, 0.09), sivri=3.2, dolgun=0.45, genis=0.4, st=13, sade=True)
    g.doseme(0.18, -3.6, 3.1, ["D3.4", "D3.5", "D3.3"], 0.38, boyuna=True)
    kus_boynu(n, g, 0.95, "D3.4", 0.14)
    # gölgelik: altı direk, beşik saz çatı
    zc, w, y0, y1 = 2.1, 1.12, -2.3, 1.0
    for yan in (-1, 1):
        for y in (y0 + 0.2, (y0 + y1) / 2, y1 - 0.2):
            n.silindir((yan * w, y, 0.18), (yan * w, y, zc), 0.055, "D3.3", 7)
            n.boru([(yan * w, y, zc - 0.35), (yan * (w - 0.3), y, zc + 0.03)], 0.032, "D3.2", 5)
        n.boru([(yan * w, y0, zc), (yan * w, y1, zc)], 0.055, "D3.2", 6)
    for y in (y0 + 0.2, (y0 + y1) / 2, y1 - 0.2):
        n.boru([(-w, y, zc), (0, y, zc + 0.62), (w, y, zc)], 0.045, "D3.2", 6)
    for yan in (-1, 1):                                             # saz katmanları: üst yüz, saçak ucu, uçlar
        for k in range(3):
            t0, t1 = k / 3, min(1, (k + 1.3) / 3)
            pay = 0.018 * (2 - k) + (0.009 if yan < 0 else 0)       # uç yüzleri üst üste binmez
            y00, boy = y0 - 0.25 - pay, y1 - y0 + 0.5 + 2 * pay
            m = 10
            for i in range(m):
                ya, yb = y00 + i * boy / m, y00 + (i + 1) * boy / m
                sk = r.uniform(0, 0.09)
                a = (1.42 * (1 - t0) + sk, zc - 0.12 + 0.80 * t0 - sk * 0.5)
                b = (1.42 * (1 - t1), zc - 0.12 + 0.80 * t1)
                P = []
                for yy in (ya, yb):
                    P += [(yan * a[0], yy, a[1]), (yan * (a[0] + 0.05), yy, a[1] + 0.1), (yan * (b[0] + 0.02), yy, b[1] + 0.05), (yan * b[0], yy, b[1])]
                Y = [(0, 4, 5, 1), (1, 5, 6, 2)] + ([(0, 1, 2, 3)] if i == 0 else []) + ([(7, 6, 5, 4)] if i == m - 1 else []) + ([(6, 7, 3, 2)] if k == 2 else [])
                if yan < 0:
                    Y = [f[::-1] for f in Y]
                n.ag(P, Y, r.choice(["D5.7", "D5.8", "D5.8", "D5.9"]), kapali=False)
        P = [(yan * 1.42, y0 - 0.25, zc - 0.13), (0, y0 - 0.25, zc + 0.67), (0, y1 + 0.25, zc + 0.67), (yan * 1.42, y1 + 0.25, zc - 0.13)]
        n.ag(P, [(0, 1, 2, 3) if yan > 0 else (3, 2, 1, 0)], "D5.6", kapali=False)          # çatı altı
    for i in range(6):
        blok(n, (0, y0 - 0.2 + (i + 0.5) * (y1 - y0 + 0.4) / 6, zc + 0.72), (0.3, (y1 - y0 + 0.4) / 6 - 0.04, 0.14), ["D5.6", "D5.7"], (0, 0, r.uniform(-3, 3)), "z-")
    # yük: paketler, kundak sepeti, fıçılar (yan yana, havada değil)
    z = 0.205
    for (x, y, b, c, ip, d) in ((-0.68, -1.75, (0.62, 0.5, 0.42), "D5.8", "D13.0", 4), (-0.66, -1.1, (0.5, 0.55, 0.5), "D7.13", "D13.5", -6), (-0.05, -1.7, (0.5, 0.48, 0.36), "D13.11", "D13.7", 8),
                               (-0.66, -0.42, (0.6, 0.48, 0.34), "D5.8", "D13.3", 3)):
        paket(n, (x, y, z), b, c, ip, d)
    paket(n, (-0.68, -1.72, z + 0.43), (0.4, 0.34, 0.26), "D12.11", "D13.7", 14)
    paket(n, (-0.64, -0.42, z + 0.35), (0.36, 0.32, 0.24), "D5.9", "D13.0", -10)
    for (x, y) in ((0.72, -1.75), (0.75, -1.15), (0.72, 0.42)):
        kucuk_fici(n, (x, y, z), 0.62, 0.26)
    kucuk_fici(n, (0.42, -0.35, z + 0.25), 0.6, 0.25, (0, 90, 8))
    halat(n, (0.45, 2.2, 0.2), 0.2, 4, 0.032, sade=True)
    for yan in (-1, 1):                                             # bağlama kütükleri ve lastik yerine halat usturmaça
        n.silindir((yan * 0.55, 2.75, 0.18), (yan * 0.55, 2.75, 0.5), 0.07, "D3.2", 8)
        n.boru([(yan * 0.36, 2.75, 0.4), (yan * 0.74, 2.75, 0.4)], 0.035, "D11.2", 6)
        for y in (-2.6, -0.9, 0.9):
            x = g.yari(y, 0.4, -0.1)
            n.boru([(yan * (x - 0.06), y, g.ust(0.5) + 0.02), (yan * (x + 0.03), y, 0.42)], 0.014, "D5.6", 3, kapak=False)
            n.torna([(0.03, -0.26), (0.1, -0.16), (0.1, 0.16), (0.03, 0.26)], "D5.7", 6, (yan * (x + 0.05), y, 0.2))
    yk = -7.8 / 2
    n.prizma([(yk - 0.02, 0.55), (yk - 0.02, -0.28), (yk - 0.55, -0.28), (yk - 0.5, 0.12), (yk - 0.12, 0.3)], 0.07, "D3.3", 'x', pah=0.012)
    n.boru([(0, yk - 0.05, 0.55), (0, yk + 0.1, 0.95), (0, yk + 0.95, 1.08)], [0.05, 0.045, 0.032], "D3.4", 7)
    bayrak_yuvasi(n, (0, 2.95, 0.42))
    n.kutu((0, 2.95, 0.28), (0.26, 0.26, 0.2), "D3.2", pah=0.03)
    g.carpisma(0.18)
    n.c_kabuk([(a * 1.45, y, zc - 0.15) for a in (-1, 1) for y in (y0 - .2, y1 + .2)] + [(0, y, zc + 0.8) for y in (y0 - .2, y1 + .2)])
    n.bitir("Tekneler", [((0.8, 1, 0.55), 1.1), ((-1, -0.75, 0.6), 1.1), ((1, 0.1, 0.1), 1.1)], zemin=SU)


# ---------------------------------------------------------------- Kuş yelkenlisi
@model
def YelkenliKus01():
    """6,8 m tek direkli kuş yelkenlisi: şişmiş çizgili yelken (ayrı parça), çarmıhlar, baş kasara."""
    n = Nesne("YelkenliKus01", 5)
    g = Govde(n, 6.6, 2.1, 0.34, 0.62, 0.62, 0.34, 0.5, ["D8.2", "D8.3", "D13.1", "D13.1", "D13.2", "D13.3"], ["D3.4", "D3.3", "D3.5"], K=6, kupeste=("D13.2", 0.13, 0.08), st=13, sade=True)
    g.doseme(0.13, -3.0, 2.3, ["D3.4", "D3.5", "D3.3"], 0.32, boyuna=True)
    for y in (-2.2, -0.75):
        g.oturak(y, 0.48, "D3.5", 0.34)
    g.doseme(0.72, 1.55, 2.75, ["D3.4", "D3.5"], 0.16)
    n.kutu((0, 1.55, 0.4), (2 * g.yari(1.55, 0.4) - 0.02, 0.05, 0.66), "D3.4", pah=0.01)
    kus_boynu(n, g, 0.95, "D13.2", 0.115)
    ym, zt = 0.55, 7.6                                               # direk
    n.kutu((0, ym, 0.21), (0.42, 0.42, 0.2), "D3.2", pah=0.03)
    n.silindir((0, ym, 0.05), (0, ym, zt), 0.1, "D3.3", 9, r2=0.055)
    n.kure((0, ym, zt + 0.05), 0.085, "D11.10", 1)
    for z in (2.2, 4.6, 6.6):
        n.torna([(0.115 - 0.004 * z, z - 0.05), (0.115 - 0.004 * z, z + 0.05), (0.05, z + 0.05)], "D5.7", 7, (0, ym, 0), acik=True)
    for yan in (-1, 1):                                             # çarmıhlar
        for dy in (-0.75, -0.25, 0.35):
            t = (ym + dy + 3.3) / (6.6 * 0.96)
            x, y, z = g.nokta(t, 1, 0.02)
            n.boru([(yan * x, y, z), (yan * 0.04, ym, 6.5)], 0.014, "D5.6", 4)
            n.kure((yan * x * 0.975, y - 0.0, z + 0.17), 0.05, "D3.1", 1, (0.6, 1, 1))
    xb, yb, zb = g.nokta(1, 1)
    n.boru([(0, yb - 0.1, zb + 0.05), (0, ym, 7.3)], 0.014, "D5.6", 4)
    n.boru([(0, -3.05, 0.95), (0, ym, 7.3)], 0.014, "D5.6", 4)
    zs = 1.5                                                         # bumba
    n.parca("Yelken", (0, ym - 0.13, zs))
    n.silindir((0, ym - 0.1, zs), (0.0, -2.75, zs + 0.18), 0.06, "D3.4", 8, r2=0.042)
    zg = 6.85
    n.silindir((0, ym - 0.06, 4.9), (0, -1.1, zg + 0.2), 0.045, "D3.4", 7, r2=0.032)     # yarım seren
    G = []
    I, J = 8, 8
    for i in range(I + 1):                                           # yelken: rüzgârla yana şişer
        u = i / I
        s = []
        for j in range(J + 1):
            v = j / J
            a = Vector((0, ym - 0.16, zs + 0.12)).lerp(Vector((0, -2.6, zs + 0.28)), v)
            b = Vector((0, ym - 0.14, 4.85)).lerp(Vector((0, -1.05, zg + 0.08)), v)
            p = a.lerp(b, u)
            p.x += 0.62 * math.sin(math.pi * v) ** 0.8 * math.sin(math.pi * min(1, u * 0.92 + 0.06)) ** 0.8
            s.append(p)
        G.append(s)
    n.bez(G, lambda i, j: "D13.1" if i % 2 else "D7.5", 0.025)
    for i in range(1, I, 1):                                         # yelken halkaları
        p = G[i][0]
        n.torna([(0.12, p.z - 0.025), (0.12, p.z + 0.025), (0.085, p.z + 0.025)], "D5.7", 6, (0, ym, 0), acik=True)
    n.boru([(0, -2.5, zs + 0.12), (0, -2.6, 0.85)], 0.014, "D5.8", 4)
    n.govde()
    halat(n, (0.3, 2.05, 0.74), 0.16, 3, sade=True)
    paket(n, (-0.42, -1.45, 0.155), (0.5, 0.4, 0.3), "D5.8", "D13.0", 8)
    kucuk_fici(n, (0.45, -1.45, 0.155), 0.5, 0.21)
    yk = -3.3
    n.prizma([(yk - 0.02, 0.85), (yk - 0.02, -0.3), (yk - 0.5, -0.32), (yk - 0.46, 0.1), (yk - 0.1, 0.32)], 0.06, "D3.3", 'x', pah=0.01)
    n.boru([(0, yk - 0.04, 0.85), (0, yk + 0.12, 1.12), (0, yk + 0.85, 1.14)], [0.04, 0.036, 0.026], "D3.4", 7)
    bayrak_yuvasi(n, (0.62, -2.9, 0.92))
    n.kutu((0.62, -2.94, 0.84), (0.2, 0.2, 0.06), "D3.3", pah=0.012)
    g.carpisma()
    n.c_kutu((0, ym, 3.9), (0.25, 0.25, 7.6))
    n.bitir("Tekneler", [((1, 0.75, 0.3), 1.05), ((-1, -0.75, 0.35), 1.05), ((1, 0.05, 0.05), 1.05)], zemin=SU)


# ---------------------------------------------------------------- The Daisy
def kaptan_pencere(n, x, z, w, h, cam="D11.13", kasa="D7.5"):
    for s in (-1, 1):
        n.kutu((x + s * (w / 2 + 0.035), 0.02, z + h / 2), (0.07, 0.08, h + 0.14), kasa, pah=0.015)
    for zz in (z - 0.035, z + h + 0.035):
        n.kutu((x, 0.02, zz), (w + 0.14, 0.08, 0.07), kasa, pah=0.015)
    n.ag([(x - w / 2, 0.012, z), (x + w / 2, 0.012, z), (x + w / 2, 0.012, z + h), (x - w / 2, 0.012, z + h)], [(3, 2, 1, 0)][0:1], cam, kapali=False)
    n.bm.faces.ensure_lookup_table()


def lombar(n, c, don, r=0.2, kasa="D11.10", cam="D11.13"):
    """Yuvarlak gemi penceresi."""
    with n.yer(c, don):
        n.torna([(r + 0.05, -0.03), (r + 0.05, 0.04), (r - 0.015, 0.035)], kasa, 8, (0, 0, 0), (-90, 0, 0), acik=True)
        n.torna([(r, 0.025), (0, 0.025)], cam, 8, (0, 0, 0), (-90, 0, 0), acik=True)


@model
def DaisyTeknesi02():
    """The Daisy, 18 x 6 m: bağlı duran balıkçı teknesi (StorkWorks'ün kılık değiştirmiş teknesi). Ön güverte konmaya açık."""
    n = Nesne("DaisyTeknesi02", 6)
    r = n.rng
    L = 17.2
    g = Govde(n, L, 5.8, 1.15, 1.5, 1.15, 0.55, 0.62, ["D13.0", "D13.0", "D13.0", "D7.4", "D7.5", "D7.4", "D9.2", "D9.2", "D7.5", "D7.4"], ["D8.2", "D8.1"], K=10, kal=0.12,
              kupeste=("D7.5", 0.3, 0.14), st=16, posta=False, bindirme=0.03, dolgun=0.5, sivri=2.5, sade=True)
    zg = 0.85
    g.doseme(zg, -L / 2 + 0.2, L / 2 - 1.0, ["D3.4", "D3.5", "D3.3", "D3.4"], 0.45, boyuna=True, kal=0.06)
    for i in range(4, 29, 2):                                        # parampet babaları
        t = i / 31
        for yan in (-1, 1):
            x, y, z = g.nokta(t, 1, 0.14)
            blok(n, (yan * (g.yari(y, (zg + z) / 2) - 0.03), y, (zg + z) / 2 - 0.03), (0.16, 0.14, z - zg), "D7.4", at="z- z+")
    for yan in (-1, 1):                                              # borda altı usturmaça kuşağı, frengiler
        n.boru([self_v(yan, g.nokta(t / 26, 0.79, -0.07)) for t in list(range(0, 25, 2)) + [25]], 1.0, "D3.3", kesit=[(-0.07, -0.09), (0.07, -0.07), (0.07, 0.07), (-0.07, 0.09)], yukari=(0, 0, 1))
        for t in (0.3, 0.45, 0.6):
            x, y, z = g.nokta(t, 0.86, -0.02)
            blok(n, (yan * x, y, z), (0.06, 0.5, 0.12), "D11.0")
        x, y, z = g.nokta(0.9, 0.86, -0.02)                          # zincir deliği
        n.torna([(0.2, -0.06), (0.2, 0.08), (0.1, 0.08), (0, 0.04)], "D11.2", 7, (yan * (x + 0.02), y, z), (0, 90 * yan, -18 * yan), acik=True)
    # baş bodoslama
    P = [g.nokta(0.86, 0, 0), g.nokta(0.93, 0, 0), g.nokta(0.97, 0, 0), g.nokta(0.995, 0.35, 0), g.nokta(0.995, 0.7, 0), g.nokta(0.995, 1.0, 0)]
    P = [(0, p[1] + 0.06, p[2] - 0.02) for p in P] + [(0, g.nokta(0.995, 1)[1] + 0.12, g.ust(1) + 0.3)]
    n.boru(P, 1.0, "D7.5", kesit=[(-0.13, -0.14), (0.13, -0.14), (0.13, 0.14), (-0.13, 0.14)], yukari=(0, 1, 0.01))
    # papatya: pruvanın iki yanında boyalı kabartma
    for yan in (-1, 1):
        x, y, z = g.nokta(0.84, 0.9, -0.03)
        with n.yer((yan * x, y, z - 0.1), (0, 0, -90 * yan + (24 * yan))):
            with n.yer((0, 0.02, 0), (-78, 0, 0)):
                n.cicek((0, 0, 0), 0.42, "D7.5", "D12.0", 9)
    # dümen ve pervane
    yk = -L / 2
    n.prizma([(yk + 0.1, 0.35), (yk + 0.1, -1.1), (yk - 0.75, -1.1), (yk - 0.7, -0.1), (yk - 0.15, 0.35)], 0.14, "D13.0", 'x', pah=0.03)
    # kaptan köşkü (kıça yakın)
    K, D, H = 2.9, 3.5, 2.5
    yk0 = -4.6
    c = (0, yk0)
    n.kutu((0, yk0, zg + 0.09), (K + 0.16, D + 0.16, 0.22), "D9.1", pah=0.04)
    cep = [((0, yk0 + D / 2, zg), 0, K), ((K / 2, yk0, zg), -90, D), ((0, yk0 - D / 2, zg), 180, K), ((-K / 2, yk0, zg), 90, D)]
    for i, (p, a, w) in enumerate(cep):
        with n.yer(p, (0, 0, a)):
            dl = [(-0.92, 1.35, 0.72, 0.72), (0, 1.35, 0.82, 0.72), (0.92, 1.35, 0.72, 0.72)] if i == 0 else \
                 [(-0.95, 1.35, 0.85, 0.72), (0.15, 1.35, 0.85, 0.72)] if i == 1 else [(0.95, 1.35, 0.85, 0.72), (-0.15, 1.35, 0.85, 0.72)] if i == 3 else [(0.7, 1.35, 0.7, 0.72), (-0.55, 0.14, 0.82, 1.95)]
            n.duvar(-w / 2, w / 2, 0, H, dl, "D7.4", 0.12, cam=lambda x, z: "D9.2" if z < 0.3 else "D11.13", pervaz="D7.5")
            for (x, z, ww, h) in dl:
                for s in (-1, 1):
                    blok(n, (x + s * (ww / 2 + 0.04), 0.02, z + h / 2), (0.09, 0.09, h + 0.16), "D9.1", at="y- z- z+")
                for zz in (z - 0.04, z + h + 0.04):
                    blok(n, (x, 0.02, zz), (ww + 0.16, 0.1, 0.09), "D9.1", at="y-")
                if z < 0.3:
                    lombar(n, (x, -0.1, 1.55), (0, 0, 0), 0.17)
                    n.boru([(x + 0.3, -0.09, 1.0), (x + 0.3, 0.0, 1.0), (x + 0.3, 0.0, 1.2), (x + 0.3, -0.09, 1.2)], 0.02, "D11.10", 3, kapak=False)
            if i in (1, 3):
                lombar(n, (-0.95 if i == 1 else 0.95, 0.0, 0.72), (0, 0, 0), 0.2)
    zc = zg + H
    n.kutu((0, yk0 + 0.1, zc + 0.06), (K + 0.75, D + 0.95, 0.16), "D9.2", pah=0.05)
    n.kutu((0, yk0 + 0.1, zc + 0.17), (K + 0.45, D + 0.65, 0.1), "D9.3", pah=0.04)
    zc += 0.22
    n.torna([(0.17, 0), (0.17, 0.9), (0.2, 0.92), (0.2, 1.05), (0.15, 1.05), (0.15, 0.8), (0, 0.8)], ["D13.0", "D7.5", "D7.5", "D7.5", "D11.0", "D11.0"], 8, (-0.75, yk0 - 1.0, zc), acik=True)   # baca
    n.boru([(0.85, yk0 - 0.9, zc), (0.85, yk0 - 0.9, zc + 0.45), (0.85, yk0 - 0.65, zc + 0.62)], 0.09, "D7.5", 6, kapak=False)     # hava borusu
    n.torna([(0.09, 0), (0.18, 0.14), (0.16, 0.14), (0, 0.04)], ["D13.0", "D13.0", "D11.1"], 8, (0.85, yk0 - 0.68, zc + 0.6), (-60, 0, 0), acik=True)
    blok(n, (0, yk0 + 1.55, zc + 0.12), (0.14, 0.14, 0.24), "D11.2", at="z-")                                       # köşk feneri
    n.torna([(0.1, -0.1), (0.2, 0.08), (0.2, 0.13), (0.17, 0.14)], ["D11.3", "D11.3", "D11.2"], 8, (0, yk0 + 1.55, zc + 0.35), (-90, 0, 0), acik=True)
    n.torna([(0.17, 0.13), (0, 0.15)], "D14.1", 8, (0, yk0 + 1.55, zc + 0.35), (-90, 0, 0), acik=True)
    for s in (-1, 1):                                                # can simitleri
        n.torna([(0.22, -0.06), (0.36, -0.05), (0.36, 0.05), (0.22, 0.06), (0.22, -0.06)], "D13.0", 10, (s * (K / 2 + 0.09), yk0 - 1.15, zg + 1.05), (0, 90, 0), acik=True)
        for a in range(4):
            with n.yer((s * (K / 2 + 0.09), yk0 - 1.15, zg + 1.05), (0, 90, 0)):
                with n.yer((0, 0, 0), (0, 0, a * 90 + 45)):
                    blok(n, (0.295, 0, 0), (0.17, 0.13, 0.17), "D7.5")
    n.boru([(-1.5, yk0 + 2.0, zc + 0.3), (1.5, yk0 + 2.0, zc + 0.3)], 0.025, "D7.5", 3, kapak=False)
    n.boru([(s, yk0 + t, zc + 0.3) for s, t in ((1.5, 2.0), (1.5, -1.7), (-1.5, -1.7), (-1.5, 2.0))], 0.025, "D7.5", 3)
    for s in (-1, 1):
        for t in (2.0, 0.8, -0.5, -1.7):
            n.boru([(s * 1.5, yk0 + t, zc - 0.05), (s * 1.5, yk0 + t, zc + 0.3)], 0.022, "D7.5", 3, kapak=False)
    # ana direk, bumba, halatlar
    ym, zt = -0.6, 10.2
    n.kutu((0, ym, zg + 0.15), (0.8, 0.8, 0.34), "D3.2", pah=0.05)
    n.silindir((0, ym, zg), (0, ym, zt), 0.19, "D3.4", 8, r2=0.11)
    for z in (2.2, 4.4, 7.9, 9.6):
        n.torna([(0.235 - 0.009 * z, z - 0.09), (0.235 - 0.009 * z, z + 0.09), (0.1, z + 0.09)], "D11.2", 8, (0, ym, 0), acik=True)
    n.torna([(0.14, 0), (0.17, 0.08), (0.17, 0.24), (0.1, 0.3), (0, 0.34)], ["D11.2", "D14.1", "D11.2", "D11.2"], 6, (0, ym, zt))
    n.torna([(0.2, 8.15), (0.62, 8.2), (0.66, 8.26), (0.6, 8.3), (0.15, 8.3)], "D3.3", 8, (0, ym, 0), acik=True)   # gözcü yeri
    for i in range(8):
        a = math.pi * 2 * i / 8
        n.boru([(math.cos(a) * 0.6, ym + math.sin(a) * 0.6, 8.28), (math.cos(a) * 0.64, ym + math.sin(a) * 0.64, 8.95)], 0.025, "D11.3", 3, kapak=False)
    n.boru([(math.cos(a) * 0.64, ym + math.sin(a) * 0.64, 8.95) for a in [math.pi * 2 * i / 8 for i in range(8)]], 0.034, "D11.3", 3, kapali=True)
    u = Vector((0, ym + 5.0, 6.6))
    n.silindir((0, ym + 0.2, 2.9), u, 0.13, "D3.4", 7, r2=0.08)                        # yük bumbası
    n.kure(u, 0.12, "D11.2", 1)
    n.boru([u, (0, ym, 9.6)], 0.022, "D5.6", 3, kapak=False)
    n.boru([u + Vector((0, 0, -0.1)), u + Vector((0, 0, -2.6))], 0.022, "D5.6", 3, kapak=False)
    n.boru([u + Vector((0, 0, -2.6)), u + Vector((0, 0, -2.8)), u + Vector((0.12, 0, -2.95)), u + Vector((0.02, 0, -3.08)), u + Vector((-0.1, 0, -3.0))], [0.06, 0.045, 0.04, 0.035, 0.015], "D11.2", 4)
    blok(n, u + Vector((0, 0, -0.28)), (0.1, 0.22, 0.3), "D3.1")
    xb = g.nokta(0.97, 1)
    n.boru([(0, xb[1], xb[2] + 0.1), (0, ym, 9.7)], 0.022, "D5.6", 3, kapak=False)
    for yan in (-1, 1):                                              # ip merdivenli çarmıhlar
        kol = []
        for dy in (-0.75, 0.0, 0.75):
            x, y, z = g.nokta((ym - 0.3 + dy + L / 2) / (L * 0.96), 1, 0.1)
            a, b = Vector((yan * x, y, z)), Vector((yan * 0.1, ym + dy * 0.1, 8.1))
            n.boru([a, b], 0.022, "D5.6", 3, kapak=False)
            blok(n, a + Vector((0, 0, 0.12)), (0.08, 0.13, 0.26), "D11.2", at="z-")
            kol.append((a, b))
        for i in range(1, 13, 2):
            t = (i + 0.5) / 14
            n.boru([kol[0][0].lerp(kol[0][1], t), kol[1][0].lerp(kol[1][1], t), kol[2][0].lerp(kol[2][1], t)], 0.02, "D5.7", 3, kapak=False)
    # ırgat, ambar kapağı, kasalar, halatlar, çapa
    n.kutu((0, 1.15, zg + 0.2), (1.9, 1.5, 0.4), "D7.4", pah=0.05)
    for i in range(5):
        blok(n, (-0.768 + i * 0.384, 1.15, zg + 0.44), (0.36, 1.62, 0.08), ["D3.4", "D3.5", "D3.3"], at="z-")
    for y in (0.7, 1.6):
        blok(n, (0, y, zg + 0.5), (1.94, 0.1, 0.05), "D11.2", at="z-")
    with n.yer((1.75, -0.9, zg), (0, 0, 8)):
        for s in (-1, 1):
            n.prizma([(-0.28, 0), (0.28, 0), (0.12, 0.62), (-0.12, 0.62)], 0.07, "D11.2", 'x', (s * 0.38, 0, 0), pah=0.015)
        n.silindir((-0.36, 0, 0.45), (0.36, 0, 0.45), 0.17, "D5.7", 8, kapak=(False, False))
        for s in (-1, 1):
            n.silindir((s * 0.36, 0, 0.45), (s * 0.31, 0, 0.45), 0.25, "D11.3", 9)
            n.silindir((s * 0.42, 0, 0.45), (s * 0.66, 0, 0.45), 0.11, "D11.10", 6)

    def kasa(c, b, d, dolu=None):
        with n.yer(c, (0, 0, d)):
            w, dd, h = b
            for z in (0.24, 0.74):
                for k in (-1, 1):
                    blok(n, (0, k * dd / 2, h * z), (w, 0.035, h * 0.4), ["D3.4", "D3.5", "D3.3"], at="x- x+")
                    blok(n, (k * w / 2, 0, h * z), (0.035, dd, h * 0.4), ["D3.4", "D3.5", "D3.3"], at="y- y+")
            for k in (-1, 1):
                for t in (-1, 1):
                    blok(n, (k * (w / 2 - 0.04), t * (dd / 2 - 0.04), h / 2), (0.07, 0.07, h), "D3.2", at="z-")
            if dolu == "balik":
                blok(n, (0, 0, h * 0.4), (w - 0.05, dd - 0.05, h * 0.6), "D7.7", at="z-")
                for i in range(6):
                    with n.yer((r.uniform(-w * 0.28, w * 0.28), r.uniform(-dd * 0.28, dd * 0.28), h * 0.74 + 0.018 * i), (90, r.uniform(-12, 12), r.uniform(0, 360))):
                        n.kure((0, 0, 0), 0.115, ["D9.3", "D11.4", "D9.13"], 1, (0.4, 0.42, 2.0))
                        n.prizma([(-0.08, -0.11), (0.08, -0.11), (0, 0.03)], 0.02, "D9.2", 'y', (0, 0, -0.23))
            else:
                blok(n, (0, 0, 0.04), (w - 0.03, dd - 0.03, 0.05), "D3.2", at="z-")
                if dolu == "kapak":
                    for i in range(3):
                        blok(n, (0, -dd / 2 + (i + 0.5) * dd / 3, h + 0.02), (w + 0.04, dd / 3 - 0.02, 0.035), ["D3.4", "D3.5"])
    kasa((-1.55, -2.1, zg + 0.03), (0.95, 0.75, 0.6), 0, "kapak")
    kasa((-1.5, -2.05, zg + 0.69), (0.75, 0.6, 0.45), 14, "kapak")
    kasa((-1.6, -1.15, zg + 0.03), (0.9, 0.7, 0.48), -6, "balik")
    kasa((1.7, 1.5, zg + 0.03), (0.9, 0.7, 0.48), 82, "balik")
    halat(n, (1.0, 2.95, zg + 0.02), 0.34, 4, 0.05, sade=True)
    halat(n, (-1.3, 0.6, zg + 0.02), 0.3, 3, 0.045, sade=True)
    for yan in (-1, 1):
        for y in (5.3, -7.0):
            x = g.yari(y, zg + 0.1) - 0.45
            blok(n, (yan * x, y, zg + 0.04), (0.3, 0.55, 0.08), "D11.2", at="z-")
            for s in (-1, 1):
                n.torna([(0.07, 0), (0.07, 0.3), (0.11, 0.33), (0, 0.38)], "D11.2", 6, (yan * x, y + s * 0.16, zg + 0.06), acik=True)
    with n.yer((0.65, 5.4, zg + 0.1), (0, 78, 20)):                   # çapa güvertede yatar
        n.boru([(0, 0, 0), (0, 0, 1.15)], 0.055, "D11.2", 4)
        n.boru([(0, -0.38, 0.95), (0, 0.38, 0.95)], 0.045, "D11.2", 4)
        n.boru([(0, -0.48, 0.32), (0, -0.32, 0.05), (0, 0, -0.06), (0, 0.32, 0.05), (0, 0.48, 0.32)], [0.03, 0.06, 0.07, 0.06, 0.03], "D11.2", 4)
        n.boru([(0, math.cos(a) * 0.1, 1.26 + math.sin(a) * 0.1) for a in [math.pi * 2 * i / 6 for i in range(6)]], 0.03, "D11.2", 3, kapali=True)
    n.silindir((0, yk + 0.35, 1.9), (0, yk - 0.1, 3.9), 0.05, "D3.4", 7, r2=0.035)     # kıç gönderi
    n.bez([[(0, yk - 0.08 - 0.02 * 0 + 0.0 - 1.15 * v, 3.75 - 0.9 * u + 0.08 * math.sin(v * 5) + 0.0 * u) if False else (0.1 * math.sin(v * 5.0), yk - 0.06 + 0.2 * u - 1.2 * v, 3.75 - 0.8 * u - 0.12 * v) for v in [k / 5 for k in range(6)]] for u in [k / 3 for k in range(4)]],
          lambda i, j: ["D9.2", "D7.5", "D12.0"][i], 0.02)
    for s in (-1, 1):                                                # iskele tarafı usturmaçaları
        for t in (0.25, 0.42, 0.6):
            x, y, z = g.nokta(t, 1, 0)
            n.boru([(s * (x - 0.05), y, z + 0.08), (s * (x + 0.12), y, z - 0.2)], 0.024, "D5.6", 3, kapak=False)
            n.torna([(0.05, -0.5), (0.18, -0.36), (0.18, 0.36), (0.05, 0.5)], "D13.1" if t == 0.42 else "D7.4", 7, (s * (x + 0.16), y, z - 0.7))
    g.carpisma(zg)
    n.c_kutu((0, yk0, zg + H / 2), (K, D, H))
    n.c_kutu((0, yk0 + 0.1, zg + H + 0.1), (K + 0.75, D + 0.95, 0.3))
    n.c_kutu((0, ym, 5.5), (0.4, 0.4, 9.6))
    n.c_kutu((0, 1.15, zg + 0.25), (1.9, 1.6, 0.5))
    n.c_kutu((-1.55, -1.7, zg + 0.4), (1.0, 1.7, 0.8))
    n.bitir("Tekneler", [((0.9, 0.8, 0.4), 1.1), ((-1, -0.75, 0.5), 1.1), ((1, 0.05, 0.08), 1.1)], True, zemin=SU)


# ---------------------------------------------------------------- Avcı teknesi
@model
def AvciTekne01():
    """10 m karanlık devriye teknesi. Projektör iki parça: ProjektorAyak (sağa sola), ProjektorBas (yukarı aşağı)."""
    n = Nesne("AvciTekne01", 7)
    L = 9.6
    g = Govde(n, L, 3.15, 0.55, 1.0, 0.62, 0.0, 0.9, ["D13.13", "D13.13", "D9.0", "D9.0", "D13.12", "D13.12", "D11.1"], ["D11.1"], K=7, kal=0.09, kupeste=("D11.2", 0.18, 0.13),
              st=11, posta=False, bindirme=0.012, dolgun=0.52, sivri=2.6, burun=0.24, sade=True)
    zg = 0.62
    g.doseme(zg, -L / 2 + 0.1, 3.7, ["D11.2", "D11.2", "D11.1"], 0.52, boyuna=True, kal=0.04, alt="D11.1")
    for yan in (-1, 1):                                              # kalın borda lastiği
        n.boru([self_v(yan, g.nokta(t / 22, 0.86, -0.05)) for t in range(0, 23, 2)], 0.09, "D13.8", 4)
        for t in (0.14, 0.3, 0.46, 0.62):                           # lastik usturmaçalar
            x, y, z = g.nokta(t, 1, -0.02)
            with n.yer((yan * (x + 0.12), y, z - 0.42), (0, 90, 0)):
                n.torna([(0.18, -0.09), (0.34, -0.08), (0.34, 0.08), (0.18, 0.09), (0.18, -0.09)], "D13.8", 7, acik=True)
            n.boru([(yan * (x - 0.02), y, z + 0.06), (yan * (x + 0.13), y, z - 0.1)], 0.03, "D11.3", 3, kapak=False)
    # alçak başaltı
    with_ = [(y, g.yari(y, 1.0) * 0.8) for y in (1.1, 2.0, 2.9, 3.6)]
    P = []
    for i, (y, w) in enumerate(with_):
        h = [1.28, 1.26, 1.2, 1.05][i]
        P += [(-w, y, zg - 0.02), (-w * 0.82, y, h), (w * 0.82, y, h), (w, y, zg - 0.02)]
    Y = []
    for i in range(3):
        for j in range(3):
            Y.append((i * 4 + j, i * 4 + 4 + j, i * 4 + 5 + j, i * 4 + 1 + j))
    Y += [(0, 1, 2, 3), (15, 14, 13, 12)]
    n.ag(P, Y, "D11.2")                                           # alt yüz güvertede, görünmez
    blok(n, (0, 1.62, 1.3), (0.62, 0.62, 0.08), "D11.1", at="z-")
    # kabin: eğik camlı, köşeli
    zk = zg
    A = [(-1.02, 1.15, zk), (1.02, 1.15, zk), (1.1, -1.35, zk), (-1.1, -1.35, zk)]
    B_ = [(-0.98, 0.95, 1.55), (0.98, 0.95, 1.55), (1.08, -1.35, 1.6), (-1.08, -1.35, 1.6)]
    C = [(-0.80, 0.12, 2.45), (0.80, 0.12, 2.45), (0.92, -1.3, 2.5), (-0.92, -1.3, 2.5)]
    n.ag(A + B_, [(0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)], "D11.2")
    n.ag(B_ + C, [(0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7), (4, 5, 6, 7)], "D13.15")
    n.kutu((0, -0.6, 2.54), (2.1, 1.75, 0.13), "D11.2", (-2, 0, 0), pah=0.05)

    def eğik_cam(a, b, c, d, u0, u1, v0, v1):
        """Dört köşeli yüzeyin içine çerçeveli cam: u soldan sağa, v alttan üste."""
        a, b, c, d = (Vector(p) for p in (a, b, c, d))
        nr = (b - a).cross(d - a).normalized()

        def q(u, v, k):
            return a.lerp(b, u).lerp(d.lerp(c, u), v) + nr * k
        n.ag([q(u0, v0, 0.012), q(u1, v0, 0.012), q(u1, v1, 0.012), q(u0, v1, 0.012)], [(0, 1, 2, 3)], "D11.13", kapali=False)
        cev = [(u0, v0), (u1, v0), (u1, v1), (u0, v1)]
        n.boru([q(u, v, 0.012) for u, v in cev], 0.032, "D13.8", 4, kapali=True)
    f0, f1, f2, f3 = B_[1], B_[0], C[0], C[1]                         # ön cam (+Y), soldan sağa
    eğik_cam(f0, f1, f2, f3, 0.07, 0.48, 0.14, 0.88)
    eğik_cam(f0, f1, f2, f3, 0.52, 0.93, 0.14, 0.88)
    eğik_cam(B_[2], B_[1], C[1], C[2], 0.08, 0.46, 0.2, 0.84)
    eğik_cam(B_[2], B_[1], C[1], C[2], 0.53, 0.86, 0.2, 0.84)
    eğik_cam(B_[0], B_[3], C[3], C[0], 0.14, 0.47, 0.2, 0.84)
    eğik_cam(B_[0], B_[3], C[3], C[0], 0.54, 0.92, 0.2, 0.84)
    blok(n, (0.3, -1.38, 1.5), (0.78, 0.07, 1.7), "D11.1", at="y+ z-")  # arka kapı
    blok(n, (0.3, -1.42, 1.85), (0.5, 0.03, 0.5), "D11.13", at="y+")
    n.boru([(0.0, -1.42, 1.3), (0.0, -1.47, 1.3), (0.0, -1.47, 1.5), (0.0, -1.42, 1.5)], 0.018, "D11.4", 3, kapak=False)
    for s in (-1, 1):
        lombar(n, (s * 0.94, 0.55, 1.1) if False else (s * 1.045, 0.35, 1.08), (0, 0, -90 * s), 0.14, "D11.3")
    # çatı: kırmızı uyarı ışığı, siren, antenler, raylar
    n.torna([(0.13, 0), (0.13, 0.05), (0.1, 0.06), (0.1, 0.2), (0.05, 0.26), (0, 0.27)], ["D11.1", "D11.1", "D14.6", "D14.6", "D14.6"], 8, (0, -0.2, 2.6))
    for s in (-1, 1):
        n.torna([(0.05, 0), (0.08, 0.2), (0.15, 0.32), (0.12, 0.31), (0, 0.16)], ["D11.3", "D11.3", "D11.3", "D11.0"], 8, (s * 0.42, -0.25, 2.72), (-90, 0, -s * 10), acik=True)
        n.boru([(s * 0.42, -0.2, 2.58), (s * 0.42, -0.2, 2.72)], 0.03, "D11.1", 4, kapak=False)
        n.boru([(s * 0.75, -1.25, 2.55), (s * 0.78, -1.35, 4.0 + 0.5 * (s > 0))], [0.024, 0.01], "D11.1", 3)
        n.boru([(s * 0.95, 0.1, 2.6), (s * 0.95, 0.1, 2.74), (s * 0.97, -1.2, 2.74), (s * 0.97, -1.2, 2.6)], 0.022, "D11.3", 3, kapak=False)
    # baş korkuluğu
    for yan in (-1, 1):
        P = []
        for t in (0.62, 0.72, 0.81, 0.89, 0.955):
            x, y, z = g.nokta(t, 1, 0.05)
            P.append((yan * x, y, z + 0.48))
            n.boru([(yan * x, y, z), (yan * x, y, z + 0.48)], 0.022, "D11.3", 3, kapak=False)
        n.boru([(P[0][0], P[0][1] - 0.15, P[0][2] - 0.45)] + P + [(0, g.nokta(0.99, 1)[1], g.ust(1) + 0.5)], 0.028, "D11.3", 4)
        for y in (-3.9, 2.6):                                        # koçboynuzu
            x = g.yari(y, zg + 0.1) - 0.2
            blok(n, (yan * x, y, zg + 0.07), (0.08, 0.14, 0.12), "D11.3", at="z-")
            n.boru([(yan * x, y - 0.17, zg + 0.16), (yan * x, y + 0.17, zg + 0.16)], 0.032, "D11.3", 4)
    # kıç: motor kutusu ve iki dıştan takma motor, ağ topu, kanca
    n.kutu((0, -2.35, zg + 0.33), (1.5, 1.1, 0.66), "D11.1", pah=0.06, alt=False)
    for i in range(5):
        blok(n, (0, -2.65 + i * 0.15, zg + 0.68), (1.1, 0.06, 0.05), "D11.2", at="z-")
    yk = -L / 2
    for s in (-1, 1):
        with n.yer((s * 0.55, yk - 0.22, 1.12), (8, 0, 0)):
            n.kutu((0, 0, 0.18), (0.5, 0.66, 0.5), "D13.8", pah=0.1, konik=(0.82, 0.8))
            blok(n, (0, 0, -0.09), (0.46, 0.6, 0.1), "D13.0")
            blok(n, (0, 0.02, -0.7), (0.17, 0.32, 1.2), "D11.1")
            blok(n, (0, 0.3, -0.22), (0.3, 0.25, 0.32), "D11.2")
            blok(n, (0, -0.05, -1.15), (0.34, 0.55, 0.05), "D11.1")
            n.torna([(0, -0.2), (0.1, -0.05), (0.1, 0.25), (0.06, 0.35)], "D11.1", 6, (0, -0.1, -1.38), (90, 0, 0))
            for a in range(3):
                with n.yer((0, -0.38, -1.38), (0, a * 120, 0)):
                    blok(n, (0, 0, 0.15), (0.13, 0.03, 0.24), "D11.4", (0, 0, 28))
    with n.yer((-0.85, -3.5, zg), (0, 0, 0)):                          # toplanmış ağ
        n.kure((0, 0, 0.2), 0.36, "D13.14", 2, (1.1, 1, 0.65), bozul=0.35)
        for i in range(9):
            a = i * 2.4
            n.boru([(math.cos(a) * 0.4, math.sin(a) * 0.36, 0.06), (math.cos(a) * 0.3, math.sin(a) * 0.28, 0.36), (0, 0, 0.47)], 0.02, "D5.6", 3, kapak=False)
    halat(n, (0.85, -3.55, zg), 0.24, 4, 0.034, "D5.6", sade=True)
    # projektör
    yp, zp = 2.35, 1.23
    n.torna([(0.42, 0), (0.42, 0.06), (0.3, 0.12), (0.24, 0.4), (0.3, 0.46), (0.3, 0.52)], "D11.1", 9, (0, yp, zp))
    n.parca("ProjektorAyak", (0, yp, zp + 0.52))
    zb = zp + 1.28
    n.torna([(0.3, zp + 0.53), (0.3, zp + 0.6), (0.16, zp + 0.66)], "D11.2", 9, (0, yp, 0))
    n.boru([(-0.66, yp, zb + 0.05), (-0.66, yp, zb - 0.3), (-0.5, yp, zp + 0.68), (0, yp, zp + 0.62), (0.5, yp, zp + 0.68), (0.66, yp, zb - 0.3), (0.66, yp, zb + 0.05)], 1.0, "D11.2",
           kesit=[(-0.09, -0.035), (0.09, -0.035), (0.09, 0.035), (-0.09, 0.035)], yukari=(0, 1, 0))
    for s in (-1, 1):
        n.silindir((s * 0.60, yp, zb), (s * 0.74, yp, zb), 0.11, "D11.4", 8)
    n.parca("ProjektorBas", (0, yp, zb))
    n.torna([(0, -0.5), (0.2, -0.47), (0.36, -0.36), (0.46, -0.16), (0.52, 0.1), (0.54, 0.34), (0.6, 0.36), (0.6, 0.46), (0.53, 0.47), (0.51, 0.36)],
            ["D13.15", "D13.15", "D13.15", "D13.15", "D13.15", "D11.3", "D11.3", "D11.3", "D11.1"], 12, (0, yp, zb), (-90, 0, 0), acik=True)
    n.torna([(0.515, 0.37), (0.3, 0.41), (0, 0.43)], ["D14.5", "D14.5"], 12, (0, yp, zb), (-90, 0, 0), acik=True)
    n.torna([(0.17, 0.415), (0.15, 0.45), (0, 0.46)], "D14.0", 8, (0, yp, zb), (-90, 0, 0), acik=True)
    for a in (0, 90):
        blok(n, (0, yp + 0.47, zb), (1.06, 0.025, 0.035), "D11.1", (0, a, 0), "y-")
    for i in range(3):                                               # soğutma kanatları
        r0 = 0.5 - 0.09 * i
        n.torna([(r0 - 0.05, -0.025), (r0 + 0.035, -0.02), (r0 + 0.035, 0.02), (r0 - 0.05, 0.025)], "D11.2", 12, (0, yp - 0.09 - i * 0.14, zb), (-90, 0, 0), acik=True)
    n.boru([(-0.2, yp - 0.42, zb + 0.12), (-0.2, yp - 0.6, zb + 0.12), (0.2, yp - 0.6, zb + 0.12), (0.2, yp - 0.42, zb + 0.12)], 0.024, "D11.4", 3, kapak=False)
    n.govde()
    g.carpisma(zg)
    n.c_kabuk(A + C + [(p[0], p[1], p[2]) for p in B_])
    n.c_kutu((0, yp, zp + 0.7), (1.35, 1.0, 1.9))
    n.bitir("Tekneler", [((0.85, 1, 0.45), 1.12), ((-1, -0.75, 0.5), 1.12), ((1, 0.05, 0.08), 1.12)], zemin=SU)


calistir()
