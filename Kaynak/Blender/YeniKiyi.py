# Storky · Yol, kıyı, park, fabrika ve harabe parçaları (Oturum 26).
# Çalıştırma: blender -b --factory-startup -P YeniKiyi.py -- [Ad1 Ad2 ...]
#
# Birleşen parçaların pivotu bağlantı ucundadır; her modelin açıklamasında yazar.
exec(open(r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\Kaynak\Blender\KaliteKiti.py", encoding="utf-8").read())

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


def yassi(n):
    """Kaide taşlarını duvarın 2 cm önünde düz renk levhası yapar."""
    n.tas = lambda x, y, z, w, h, c, renk, pah=0.04: yuz(n, [(x - w / 2, y + 0.022, z - h / 2), (x + w / 2, y + 0.022, z - h / 2), (x + w / 2, y + 0.022, z + h / 2), (x - w / 2, y + 0.022, z + h / 2)], renk, (0, 1, 0))


def gonca(n, o, r, renk, yon=(0, 0, 1), tek=False):
    """Uzaktan çiçek öbeği: iki ters üçgenden yıldız (4 üçgen); tek=True: tek üçgen (2 üçgen)."""
    o, d = Vector(o), Vector(yon).normalized()
    u = d.cross(Vector((0.3, 0.2, 1))).normalized()
    v = d.cross(u)
    for i, ilk in enumerate((0.3,) if tek else (0.3, 1.35)):
        n.yaprak([o + d * i * 0.008 + (u * math.cos(ilk + k * 2.094) + v * math.sin(ilk + k * 2.094)) * r for k in range(3)], renk, kal=0.006)


def uc_yaprak(n, a, yon, boy, gen, renk):
    """Tek üçgen yaprak (iki yüzlü, 2 üçgen)."""
    a, d = Vector(a), Vector(yon).normalized()
    s = d.cross(Vector((0, 0, 1)))
    s = s.normalized() if s.length > 1e-4 else Vector((1, 0, 0))
    u = a + d * boy - Vector((0, 0, boy * 0.35))
    o = a + d * boy * 0.55 + Vector((0, 0, gen * 0.2))
    n.yaprak([a, o - s * gen / 2, u + s * gen * 0.25], renk, kal=0.006)


def sarkan_az(n, c, boy, renk="D12.8", yon=(0, 1), gen=0.5):
    """Sarkan begonvil dalının hafif hali: az ama iri yaprak ve çiçek."""
    g = n.rng
    c = Vector(c)
    yon = Vector((yon[0], yon[1], 0)).normalized()
    yan = Vector((-yon.y, yon.x, 0))
    for kol in range(2 if gen > 0.4 else 1):
        s = g.uniform(-gen, gen) * (0.6 if gen > 0.4 else 0.3)
        P = [c + yan * s * 0.5]
        for i in range(3):
            P.append(P[-1] + Vector((0, 0, -boy * g.uniform(0.85, 1.1) / 3)) + yan * (s * 0.2 + g.uniform(-0.05, 0.05)) + yon * (0.1 if i < 1 else 0.01))
        n.boru(P, [0.02, 0.014, 0.01, 0.006], "D3.1", 3, kapak=False)
        for k, p in enumerate(P):
            for j in range(2 if k < 3 else 1):
                a = g.uniform(0, 6.28)
                d = yan * math.cos(a) + yon * g.uniform(0.25, 0.9) + Vector((0, 0, math.sin(a) * 0.7 - 0.15))
                uc_yaprak(n, p, d, g.uniform(0.17, 0.24), 0.14, g.choice(YAPRAK))
            for j in range(4 if k < 3 else 3):
                a = j * 1.7 + g.uniform(0, 1.0)
                d = (yan * math.cos(a) * 0.8 + yon * g.uniform(0.6, 1.2) + Vector((0, 0, math.sin(a) * 0.6))).normalized()
                z = Vector((0, 0, -boy * g.uniform(0, 0.28) if k < 3 else 0))
                gonca(n, p + d * g.uniform(0.09, 0.17) + z, g.uniform(0.09, 0.12), renk, d, True)


KUM = ["D6.8", "D6.9", "D6.10", "D6.8"]
TAS = ["D6.2", "D6.3", "D6.4"]
YAPRAK = ["D1.1", "D1.2", "D1.3"]
AHSAP = ["D3.3", "D3.4", "D3.5"]
GRI = ["D3.7", "D3.8", "D3.9"]
SAMAN = ["D5.7", "D5.8", "D5.8", "D5.9"]


# ---------------------------------------------------------------- Ortak yardımcılar
def doseme(n, x0, x1, y0, y1, z, boy, renk, cik=0.03, derz=0.03, bosluk=None, pah=0.02):
    """Yatay taş döşeme: sıralar X boyunca, taş boyları değişir."""
    g = n.rng
    sat = max(1, round((y1 - y0) / boy[1]))
    dy = (y1 - y0) / sat
    with n.yer((0, 0, z), (90, 0, 0)):
        for s in range(sat):
            x, ilk = x0, True
            cy = y0 + (s + 0.5) * dy
            while x < x1 - 1e-4:
                w = boy[0] * g.uniform(0.8, 1.25) * (0.55 if ilk and s % 2 else 1)
                ilk = False
                if x1 - (x + w) < boy[0] * 0.45:
                    w = x1 - x
                if not (bosluk and bosluk(x + w / 2, cy)):
                    n.tas(x + w / 2, 0, -cy, w - derz, dy - derz, cik * g.uniform(0.8, 1.2), g.choice(renk), pah)
                x += w


def yay_tas(n, r0, r1, a0, a1, z0, z1, renk, c=(0, 0), pay=0.015, k=3):
    """Halka dilimi biçiminde taş (açılar derece)."""
    a0, a1 = math.radians(a0), math.radians(a1)
    P = []
    for r, yon in ((r0, 1), (r1, -1)):
        e = pay / max(r, 0.15)
        for i in range(k + 1):
            t = i / k if yon > 0 else 1 - i / k
            a = a0 + e + (a1 - a0 - 2 * e) * t
            rr = r + (pay if yon > 0 else -pay)
            P.append((c[0] + math.cos(a) * rr, c[1] + math.sin(a) * rr))
    n.prizma(P[::-1] if False else P, z1 - z0, renk, 'z', (0, 0, (z0 + z1) / 2), pah=0.015)


def yuz(n, P, renk, yon):
    """Tek yüz; normali yon tarafına bakar."""
    fs = n.ag(P, [tuple(range(len(P)))], renk, kapali=False)
    a, b, c = (Vector(p) for p in P[:3])
    if (b - a).cross(c - b).dot(Vector(yon)) < 0:
        for f in fs:
            f.normal_flip()
    return fs


def ot(n, c, boy=0.3, adet=6, renk=("D0.1", "D0.3", "D0.4")):
    g = n.rng
    for _ in range(adet):
        a = g.uniform(0, 6.28)
        n.yaprak_dal(c, (math.cos(a) * 0.55, math.sin(a) * 0.55, 1), boy * g.uniform(0.7, 1.2), boy * 0.2, g.choice(renk), 0.2, 0.01)


def sarkan(n, c, boy, renk="D12.8", yon=(0, 1), gen=0.5, sik=1.0):
    """Duvardan ya da kirişten sarkan begonvil dalı: gövde, yapraklar, üç kanatlı çiçek öbekleri."""
    g = n.rng
    c = Vector(c)
    yon = Vector((yon[0], yon[1], 0)).normalized()
    yan = Vector((-yon.y, yon.x, 0))
    for kol in range(max(2, int(3 * gen / 0.5))):
        s = g.uniform(-gen, gen)
        P = [c + yan * s * 0.5]
        m = 6
        for i in range(m):
            P.append(P[-1] + Vector((0, 0, -boy * g.uniform(0.75, 1.1) / m)) + yan * (s * 0.12 + g.uniform(-0.04, 0.04)) + yon * (0.07 if i < 2 else g.uniform(-0.015, 0.02)))
        n.boru(P, [0.018 - 0.0022 * i for i in range(m + 1)], "D3.1", 4)
        for p in P[:1] + P[1:]:
            for _ in range(int(5 * sik)):
                a = g.uniform(0, 6.28)
                d = yan * math.cos(a) + yon * g.uniform(0.25, 0.9) + Vector((0, 0, math.sin(a) * 0.7 - 0.15))
                n.yaprak_dal(p + d * 0.03, d, g.uniform(0.11, 0.17), 0.085, g.choice(YAPRAK), 0.35, 0.008)
            for _ in range(int(4 * sik)):
                a = g.uniform(0, 6.28)
                d = (yan * math.cos(a) + yon * g.uniform(0.6, 1.2) + Vector((0, 0, math.sin(a) * 0.8))).normalized()
                o = p + d * g.uniform(0.09, 0.17)
                u = d.cross(Vector((0.3, 0.2, 1))).normalized()
                v = d.cross(u)
                for q in range(3):
                    b = q * 2.094 + a
                    e = u * math.cos(b) + v * math.sin(b)
                    f = u * math.cos(b + 0.6) + v * math.sin(b + 0.6)
                    h = u * math.cos(b - 0.6) + v * math.sin(b - 0.6)
                    n.yaprak([o, o + h * 0.045 + d * 0.015, o + e * 0.08 + d * 0.035, o + f * 0.045 + d * 0.015], renk, kal=0.006)


def fener_baslik(n, c, o=1.0, alt=False):
    """Küçük altıgen fener; c tabanının ortasıdır (alt=True: tepesinden asılır)."""
    c = Vector(c) + (Vector((0, 0, -0.52 * o)) if alt else Vector((0, 0, 0)))
    with n.yer(c, (0, 0, 0), o):
        n.torna([(0.09, 0), (0.13, 0.03), (0.13, 0.06)], "D11.1", 6)
        n.torna([(0.11, 0.06), (0.155, 0.32)], "D14.1", 6)
        for i in range(6):
            a = math.pi * i / 3
            n.boru([(math.cos(a) * 0.115, math.sin(a) * 0.115, 0.05), (math.cos(a) * 0.16, math.sin(a) * 0.16, 0.33)], 0.013, "D11.1", 4)
        n.torna([(0.2, 0.31), (0.2, 0.34), (0.09, 0.44), (0.04, 0.46), (0.03, 0.52), (0, 0.52)], "D11.1", 6)


def silindir_c(n, r, z0, z1, k=8):
    """Dik silindir çarpışması."""
    n.c_kabuk([(math.cos(a) * r, math.sin(a) * r, z) for a in [2 * math.pi * i / k for i in range(k)] for z in (z0, z1)])


# ---------------------------------------------------------------- Kaldırım
def kaldirim_tabani(n, L, rampa=False):
    g = n.rng
    h = 0.16
    if not rampa:
        n.kutu((1.12, L / 2, -0.1), (1.76, L, 0.5), "D6.2")

    def yuk(y):
        if not rampa:
            return h
        t = abs(y - L / 2)
        return 0.035 if t < 0.8 else h if t > 1.5 else 0.035 + (h - 0.035) * (t - 0.8) / 0.7
    m = round(L / 0.8)
    for i in range(m):                                                # bordür taşları
        y0, y1 = i * L / m + 0.008, (i + 1) * L / m - 0.008
        P = []
        for y in (y0, y1):
            z = yuk(y)
            P += [(0.0, y, -0.35), (0.0, y, z - 0.035), (0.04, y, z), (0.26, y, z), (0.26, y, -0.35)]
        n.ag(P, [tuple(range(5)), tuple(range(5, 10))] + [(j, (j + 1) % 5, (j + 1) % 5 + 5, j + 5) for j in range(5)], g.choice(["D6.3", "D6.4"]))
    return yuk


def kaldirim_bitir(n, L, gor=None):
    n.c_kutu((1.0, L / 2, -0.08), (2.0, L, 0.48))
    n.bitir("Yol", gor or [((-0.9, 0.75, 0.8), 1.1), ((0.8, -0.9, 0.9), 1.1), ((-1, 0.1, 0.25), 1.1)], True)


@model
def KaldirimDuz01():
    """4 x 2 m düz kaldırım. Pivot: bordürün yola bakan alt kenarı, başlangıç ucu. +Y boyunca uzar, kaldırım +X yanında."""
    n = Nesne("KaldirimDuz01", 3)
    kaldirim_tabani(n, 4.0)
    doseme(n, 0.27, 2.0, 0, 4.0, 0.14, (0.58, 0.5), KUM, 0.025, 0.025)
    kaldirim_bitir(n, 4.0)


@model
def KaldirimRampa01():
    """4 x 2 m, ortası yola inen rampalı kaldırım (yaya geçidi, garaj). Pivot KaldirimDuz01 ile aynı."""
    n = Nesne("KaldirimRampa01", 4)
    yuk = kaldirim_tabani(n, 4.0, True)
    g = n.rng
    for s in range(8):
        y0, y1 = s * 0.5, (s + 1) * 0.5
        x = 0.27
        kay = s % 2
        while x < 1.99:
            w = min((0.3 if kay else 0.58) * g.uniform(0.9, 1.15), 2.0 - x)
            kay = 0
            if 2.0 - x - w < 0.25:
                w = 2.0 - x

            def z(xx, yy):
                t = max(0, min(1, (xx - 0.27) / 1.2))
                return yuk(yy) * (1 - t) + 0.16 * t
            a, b = x + 0.012, x + w - 0.012
            P = [(a, y0 + .012, z(a, y0)), (b, y0 + .012, z(b, y0)), (b, y1 - .012, z(b, y1)), (a, y1 - .012, z(a, y1))]
            n.ag([(x, y0, z(x, y0) - 0.03), (x + w, y0, z(x + w, y0) - 0.03), (x + w, y1, z(x + w, y1) - 0.03), (x, y1, z(x, y1) - 0.03)], [(0, 1, 2, 3)], "D6.2", kapali=False)
            n.ag(P + [(p[0], p[1], -0.3) for p in P], [(0, 1, 2, 3), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)], g.choice(KUM))
            x += w
    n.sil([f for f in n.bm.faces if False])
    kaldirim_bitir(n, 4.0)


@model
def KaldirimKose01():
    """Çeyrek daire köşe kaldırımı (yarıçap 2 m). Pivot: dairenin merkezi (ev köşesi); kaldırım +X ve +Y arasında."""
    n = Nesne("KaldirimKose01", 5)
    g = n.rng
    yay_tas(n, 0.0, 1.9, 0, 90, -0.35, 0.13, "D6.2", pay=0.0, k=8)
    for i in range(4):
        yay_tas(n, 1.74, 2.0, i * 22.5, (i + 1) * 22.5, -0.35, 0.16, g.choice(["D6.3", "D6.4"]), pay=0.006)
    for r0, r1, m in ((0.02, 0.62, 1), (0.62, 1.2, 2), (1.2, 1.74, 4)):
        for i in range(m):
            yay_tas(n, r0, r1, i * 90 / m, (i + 1) * 90 / m, 0.05, 0.165, g.choice(KUM), pay=0.012, k=3)
    n.c_kabuk([(math.cos(a) * 2, math.sin(a) * 2, z) for a in [math.pi / 2 * i / 5 for i in range(6)] for z in (-0.3, 0.16)] + [(0, 0, -0.3), (0, 0, 0.16)])
    n.bitir("Yol", [((1, 0.7, 0.9), 1.15), ((-0.8, -1, 1), 1.15), ((1, 0.4, 0.2), 1.15)], True)


# ---------------------------------------------------------------- Basamak
def basamak(ad, tohum, W, adet, y=0.16, d=0.36, sahanlik=0.9, saksi=False):
    """Ön alt kenar pivotta; +Y'den çıkılır, -Y'ye yükselir."""
    n = Nesne(ad, tohum)
    g = n.rng
    H, L = adet * y, adet * d + sahanlik
    for i in range(adet):
        z1, y1 = (i + 1) * y, -i * d
        son = i == adet - 1
        der = sahanlik if son else d + 0.04
        blok(n, (0, y1 - der / 2 - 0.03, z1 - y / 2 - 0.045), (W, der, y - 0.02 if i else y + 0.3), "D6.7", at="z- x- x+")
        m = max(2, round(W / 1.25)) + (i % 2)
        ks = [0] + sorted(min(0.97, max(0.03, (k + g.uniform(-0.12, 0.12)) / m)) for k in range(1, m)) + [1]
        for a, b in zip(ks, ks[1:]):
            blok(n, (-W / 2 + (a + b) / 2 * W, y1 - der / 2, z1 - 0.035), ((b - a) * W - 0.015, der, 0.08), KUM, at="z-" if son else "z- y-")
    for s in (-1, 1):                                                  # yan duvarlar
        X = s * (W / 2 + 0.2)
        P = [(0.28, -0.35), (0.28, 0.42), (-(adet - 1) * d, H + 0.42), (-L, H + 0.42), (-L, -0.35)]
        n.prizma(P, 0.4, "D6.8", 'x', (X, 0, 0))
        with n.yer((s * (W / 2 + 0.4), 0, 0), (0, 0, -90 * s)):        # dış yüz taşları
            def bos(x, z, w, h, s=s):
                yy = -x * s
                ust = 0.42 + max(0, min(1, (0.28 - yy) / (0.28 + (adet - 1) * d))) * H
                return z + h / 2 > ust - 0.02
            a, b = (-0.28, L) if s > 0 else (-L, 0.28)
            n.tas_duvar(a, b, -0.1, H + 0.4, 0, ["D6.7", "D6.8", "D6.9"], (0.9, 0.42), 0.035, 0.03, tohum + s, bos, 0.04)
        kap = [(X, 0.34, 0.46), (X, 0.12, 0.46), (X, -(adet - 1) * d, H + 0.47), (X, -L, H + 0.47)]
        n.boru(kap, 1.0, "D6.10", kesit=[(-0.26, -0.05), (0.26, -0.05), (0.21, 0.06), (-0.21, 0.06)], yukari=(0, 0, 1))
        blok(n, (X, 0.2, 0.2), (0.56, 0.5, 1.0), "D6.8", at="z-")
        blok(n, (X, 0.2, 0.75), (0.64, 0.62, 0.12), "D6.10")
        if saksi:
            n.torna([(0.15, 0.81), (0.27, 1.12), (0.3, 1.21), (0.23, 1.19), (0, 1.18)], ["D8.12", "D8.13", "D8.13", "D4.0"], 8, (X, 0.2, 0), acik=True)
            for i in range(14):
                a = i * 2.4
                uc_yaprak(n, (X, 0.2, 1.17), (math.cos(a), math.sin(a), 1.5 - i * 0.07), 0.36, 0.18, g.choice(YAPRAK))
            for i in range(9):
                a, r = i * 2.4 + 1, 0.06 + 0.02 * i
                uc = (X + math.cos(a) * r, 0.2 + math.sin(a) * r, 1.52 - 0.02 * i)
                n.boru([(X, 0.2, 1.17), uc], 0.008, "D1.2", 3, kapak=False)
                gonca(n, uc, 0.09, ["D12.2", "D12.3", "D12.8"][i % 3] if s < 0 else ["D12.2", "D12.8", "D12.3"][i % 3], (math.cos(a) * 0.5, math.sin(a) * 0.5, 1))
        else:
            n.kure((X, 0.2, 0.97), 0.18, "D6.9", 1)
        n.c_kabuk([(X + dx, *p) for p in P for dx in (-0.22, 0.22)])
    n.c_kabuk([(x, *p) for x in (-W / 2, W / 2) for p in ((0, 0), (-(adet - 1) * d, H), (-L, H), (-L, 0))])
    n.bitir("Yol", [((0.8, 1, 0.7), 1.1), ((-1, -0.5, 0.9), 1.1), ((0.25, 1, 0.25), 1.1)], True)


@model
def Basamak01():
    basamak("Basamak01", 6, 2.4, 5)


@model
def Basamak02():
    basamak("Basamak02", 7, 4.0, 10, saksi=True)


# ---------------------------------------------------------------- İstinat duvarı
def istinat(ad, tohum, H, kal, cicek):
    """4 m'lik duvar; +X boyunca uzar, taş yüzü +Y. Pivot: başlangıç ucu, zemin. Arkası toprakla dolar."""
    n = Nesne(ad, tohum)
    g = n.rng
    L = 4.0
    blok(n, (L / 2, -kal / 2, (H - 0.6) / 2), (L, kal, H + 0.6), "D6.6", at="z-")
    n.tas_duvar(0, L, -0.2, H, 0, ["D6.7", "D6.8", "D6.9", "D6.8"], (1.0, 0.46) if H < 2 else (0.95, 0.45), 0.07, 0.04, tohum, None, 0.04)
    g2 = random.Random(tohum + 1)                                       # arka yüz: üstte tek sıra düz renk taş
    x = 0.0
    while x < L - 1e-3:
        w = min(g2.uniform(0.6, 1.0), L - x)
        if L - x - w < 0.35:
            w = L - x
        yuz(n, [(x + 0.02, -kal - 0.02, H - 0.55), (x + w - 0.02, -kal - 0.02, H - 0.55), (x + w - 0.02, -kal - 0.02, H - 0.03), (x + 0.02, -kal - 0.02, H - 0.03)], g2.choice(["D6.7", "D6.8"]), (0, -1, 0))
        x += w
    for i in range(5):
        blok(n, (L * (i + 0.5) / 5, -kal / 2 + 0.02, H + 0.07), (L / 5 - 0.015, kal + 0.2, 0.15), ["D6.9", "D6.10"])
    if H > 2:
        for x in (0.45, L - 0.45):                                     # payanda ve su çıkışı
            n.prizma([(0, -0.4), (0.62, -0.4), (0.5, 0.5), (0.14, H - 0.45), (0, H - 0.35)], 0.5, "D6.8", 'x', (x, 0, 0))
            blok(n, (x, 0.1, H - 0.36), (0.6, 0.3, 0.1), "D6.10")
            for zz in (0.35, 0.95):
                blok(n, (x, 0.36 - 0.12 * zz, zz), (0.56, 0.42, 0.06), "D6.7", at="y-")
    if H > 2 or True:
        n.torna([(0.11, 0), (0.11, 0.22), (0.075, 0.22), (0, 0.06)], ["D8.12", "D8.13", "D4.0"], 6, (L / 2, 0, 0.75), (-90, 0, 0), acik=True)
    for x, b in cicek:
        sarkan_az(n, (x, 0.12, H + 0.17), b, "D12.8", gen=0.55)
    for _ in range(6):
        c = (g.uniform(0.3, L - 0.3), g.uniform(0.1, 0.22), 0)
        for i in range(4):
            a = g.uniform(0, 6.28)
            uc_yaprak(n, c, (math.cos(a) * 0.55, math.sin(a) * 0.55, 1), 0.3 * g.uniform(0.8, 1.2), 0.08, g.choice(["D0.1", "D0.3", "D0.4"]))
    n.c_kutu((L / 2, -kal / 2, H / 2 - 0.2), (L, kal + 0.14, H + 0.7))
    n.bitir("Yol", [((0.7, 1, 0.5), 1.15), ((-0.8, -1, 0.9), 1.15), ((0.1, 1, 0.12), 1.15)], True)


@model
def IstinatDuvari01():
    istinat("IstinatDuvari01", 11, 1.2, 0.45, [(1.0, 0.7)])


@model
def IstinatDuvari02():
    istinat("IstinatDuvari02", 12, 2.5, 0.6, [(1.35, 1.3), (3.0, 0.8)])


# ---------------------------------------------------------------- Pergola
@model
def Pergola01():
    """4,4 x 3,2 m, begonvil sarılı pergola; altı boştur, bank ya da masa sığar."""
    n = Nesne("Pergola01", 14)
    g = n.rng
    X, Y, H = 1.8, 1.2, 2.45
    for sx in (-1, 1):
        for sy in (-1, 1):
            p = (sx * X, sy * Y)
            blok(n, (*p, 0.2), (0.56, 0.56, 0.9), "D6.8", at="z-")
            tas = n.tas
            yassi(n)
            for q in range(4):
                with n.yer((*p, 0), (0, 0, 90 * q)):
                    n.tas_duvar(-0.28, 0.28, 0.0, 0.62, 0.28, ["D6.8", "D6.9"], (0.46, 0.31), 0.025, 0.02, 3 + q, None, 0.018)
            n.tas = tas
            blok(n, (*p, 0.69), (0.68, 0.68, 0.1), "D6.10")
            blok(n, (*p, (0.74 + H) / 2), (0.19, 0.19, H - 0.74), "D3.3", at="z- z+")
            blok(n, (*p, 0.8), (0.27, 0.27, 0.14), "D3.2", at="z-")
            blok(n, (*p, H - 0.04), (0.27, 0.27, 0.1), "D3.2", at="z+")
            for d in ((-sx, 0), (0, -sy)):
                n.boru([(p[0] + d[0] * 0.06, p[1] + d[1] * 0.06, H - 0.6), (p[0] + d[0] * 0.55, p[1] + d[1] * 0.55, H + 0.02)], 1.0, "D3.3",
                       kesit=[(-0.045, -0.045), (0.045, -0.045), (0.045, 0.045), (-0.045, 0.045)], yukari=(d[1], d[0], 0.01), kapak=False)
    for sy in (-1, 1):                                                 # ana kirişler: uçları kavisli
        P = [(-2.25, 0.1), (-2.1, 0.0), (2.1, 0.0), (2.25, 0.1), (2.25, 0.2), (-2.25, 0.2)]
        n.prizma(P, 0.13, "D3.4", 'y', (0, sy * Y, H + 0.01))
    for i in range(9):
        x = -2.0 + i * 0.5
        P = [(-1.65, 0.07), (-1.52, 0), (1.52, 0), (1.65, 0.07), (1.65, 0.15), (-1.65, 0.15)]
        n.prizma(P, 0.08, ["D3.4", "D3.5"][i % 2], 'x', (x, 0, H + 0.19))
    for i in range(6):
        blok(n, (0, -1.3 + i * 0.52, H + 0.365), (4.3, 0.05, 0.045), ["D3.5", "D3.4"][i % 2])
    for (sx, sy) in ((-1, -1), (1, -1)):                              # sarılan gövdeler
        P = [(sx * (X - 0.45), sy * Y, 0), (sx * (X - 0.4), sy * Y, 0.45), (sx * (X - 0.2), sy * Y, 0.85)]
        for i in range(9):
            a = i * 1.7
            P.append((sx * X + math.cos(a) * 0.17, sy * Y + math.sin(a) * 0.17, 1.05 + i * (H + 0.3 - 1.05) / 8))
        n.boru(P, [0.05 - 0.0028 * i for i in range(len(P))], "D3.1", 4, kapak=False)
        for p in P[3:]:
            for _ in range(3):
                a = g.uniform(0, 6.28)
                uc_yaprak(n, p, (math.cos(a), math.sin(a), 0.4), 0.27, 0.19, g.choice(YAPRAK))
    for k in range(56):                                                # çatıdaki yapraklar ve çiçekler
        x = g.uniform(-2.1, 2.1)
        y = -1.5 + 2.6 * g.random() ** 1.35
        c = Vector((x, y, H + g.uniform(0.38, 0.5)))
        for j in range(3):
            a = g.uniform(0, 6.28) if j == 0 else a + 2.1
            d = Vector((math.cos(a), math.sin(a), 0))
            s = Vector((-d.y, d.x, 0))
            boy = g.uniform(0.3, 0.46)
            z = Vector((0, 0, g.uniform(-0.02, 0.12)))
            n.yaprak([c, c + d * boy * 0.55 - s * 0.15 + z, c + d * boy + z * 0.3, c + d * boy * 0.55 + s * 0.15 + z], g.choice(["D1.0", "D1.1", "D1.2", "D1.3"]), kal=0.008)
        if k % 2 == 0:
            for j in range(2):
                o = c + Vector((g.uniform(-0.16, 0.16), g.uniform(-0.16, 0.16), g.uniform(0.13, 0.2)))
                gonca(n, o, 0.14, ["D12.8", "D12.3"][j % 2 if k % 4 else 0], (g.uniform(-0.4, 0.4), g.uniform(-0.4, 0.4), 1))
    for x, b in ((-2.0, 0.7), (-0.9, 0.45), (0.5, 0.55), (1.9, 0.75)):
        sarkan_az(n, (x, -1.55, H + 0.4), b, yon=(0, -1), gen=0.35)
    for x, b in ((-2.15, 0.6), (2.15, 0.55)):
        sarkan_az(n, (x, -0.6, H + 0.4), b, yon=(1 if x > 0 else -1, 0), gen=0.35)
    sarkan_az(n, (-1.5, 1.5, H + 0.4), 0.45, gen=0.3)
    for sx in (-1, 1):
        for sy in (-1, 1):
            n.c_kutu((sx * X, sy * Y, H / 2), (0.45, 0.45, H))
    n.c_kutu((0, 0, H + 0.25), (4.5, 3.3, 0.35))
    n.bitir("Yol", [((0.75, 1, 0.4), 1.15), ((-0.9, -1, 0.55), 1.15), ((0.1, 1, 0.1), 1.15)], True)


# ---------------------------------------------------------------- Rıhtım
RIHTIM_TAS = ["D6.7", "D6.8", "D6.9", "D6.4"]


def rihtim_yuz(n, x0, x1, tohum, alt=-4.0, bosluk=None):
    """Denize bakan (+Y, y=0) iri taş yüz; su altına doğru koyulaşır."""
    n.ag([(x1, -0.02, alt), (x0, -0.02, alt), (x0, -0.02, -0.1), (x1, -0.02, -0.1)], [(0, 1, 2, 3)], "D6.6", kapali=False) if bosluk is None else None
    n.tas_duvar(x0, x1, alt, -2.0, -0.02, ["D6.1", "D6.2", "D6.6"], (2.3, 1.0), 0.1, 0.06, tohum, bosluk, 0.06)
    n.tas_duvar(x0, x1, -2.0, -1.4, -0.02, ["D6.2", "D6.6", "D6.1"], (1.8, 0.6), 0.1, 0.05, tohum + 1, bosluk, 0.06)
    n.tas_duvar(x0, x1, -1.4, -0.28, -0.02, RIHTIM_TAS, (1.6, 0.56), 0.1, 0.05, tohum + 2, bosluk, 0.06)


def rihtim_kapak(n, x0, x1, y=0.0):
    m = max(1, round((x1 - x0) / 1.33))
    for i in range(m):
        xc, w = x0 + (i + 0.5) * (x1 - x0) / m, (x1 - x0) / m - 0.02
        q = [(y - 0.72, -0.29), (y + 0.12, -0.29), (y + 0.12, -0.04), (y + 0.07, 0.01), (y - 0.72, 0.01)]      # deniz kenarı pahlı
        n.ag([(xc + s * w / 2, a, b) for s in (-1, 1) for a, b in q],
             [(0, 1, 2, 3, 4), (9, 8, 7, 6, 5)] + [(j, (j + 1) % 5, (j + 1) % 5 + 5, j + 5) for j in range(5)], n._renk(["D6.9", "D6.10"]))


def usturmaca(n, x):
    """Rıhtım yüzüne asılı ahşap dikme ve eski lastik."""
    blok(n, (x, 0.2, -1.5), (0.26, 0.22, 2.7), "D3.7")
    for z in (-0.45, -1.35):
        blok(n, (x, 0.2, z), (0.3, 0.26, 0.1), "D11.1", at="y-")


def halka_demir(n, x, z=-0.75):
    blok(n, (x, 0.08, z + 0.02), (0.22, 0.08, 0.22), "D11.1", at="y-")
    n.boru([(x + math.cos(a) * 0.15, 0.17, z - 0.14 + math.sin(a) * 0.15) for a in [math.pi * 2 * i / 8 for i in range(8)]], 0.028, "D11.12", 4, kapali=True)


def doseme_duz(n, x0, x1, y0, y1, z, boy, renk, derz=0.03):
    """Derz zemininin hemen üstünde düz renk levhaları: sıralar X boyunca."""
    g = n.rng
    sat = max(1, round((y1 - y0) / boy[1]))
    dy = (y1 - y0) / sat
    for s in range(sat):
        x, ilk = x0, True
        while x < x1 - 1e-4:
            w = boy[0] * g.uniform(0.8, 1.25) * (0.55 if ilk and s % 2 else 1)
            ilk = False
            if x1 - (x + w) < boy[0] * 0.45:
                w = x1 - x
            a, b = x + derz / 2, x + w - derz / 2
            c, d = y0 + s * dy + derz / 2, y0 + (s + 1) * dy - derz / 2
            n.ag([(a, c, z), (b, c, z), (b, d, z), (a, d, z)], [(0, 1, 2, 3)], g.choice(renk), kapali=False)
            x += w


@model
def RihtimDuz01():
    """8 x 4 m rıhtım. Pivot: üst yüzey seviyesi, denize bakan kenarın başlangıcı; +X boyunca uzar, deniz +Y."""
    n = Nesne("RihtimDuz01", 21)
    blok(n, (4, -2.05, -2.1), (8, 3.9, 3.8), "D6.6", at="z-")
    rihtim_yuz(n, 0, 8, 5)
    rihtim_kapak(n, 0, 8)
    doseme_duz(n, 0, 8, -4, -0.73, 0.0, (0.95, 0.65), ["D6.3", "D6.4", "D6.8", "D6.9"])
    blok(n, (4, -2.3, -0.11), (8, 3.3, 0.19), "D6.2", at="z-")
    for x in (1.0, 4.0, 7.0):
        usturmaca(n, x)
    for x in (2.5, 5.5):
        halka_demir(n, x)
    n.c_kutu((4, -2, -2.0), (8, 4.1, 4.0))
    n.bitir("Kiyi", [((0.6, 1, 0.5), 1.15), ((-0.8, -1, 0.8), 1.15), ((0.3, 1, 0.12), 1.15)], True, zemin=False)


@model
def RihtimDolgu01():
    """Rıhtımın arkasıyla yol arasındaki açıklığı kapatan taş zemin (Oturum 46): 8 x 2,6 m. Pivot RihtimDuz01 gibi: ön kenarın başı, üst yüzey."""
    n = Nesne("RihtimDolgu01", 24)
    blok(n, (4, -1.3, -1.32), (8, 2.6, 2.6), "D6.2", at="z-")
    doseme_duz(n, 0, 8, -2.6, 0, 0.0, (0.95, 0.65), ["D6.3", "D6.4", "D6.8", "D6.9"])
    n.c_kutu((4, -1.3, -1.3), (8, 2.6, 2.6))
    n.bitir("Kiyi", [((0.6, 1, 0.5), 1.15), ((-0.8, -1, 0.8), 1.15), ((0.3, 1, 0.12), 1.15)], None, zemin=False)


@model
def RihtimKose01():
    """4 x 4 m dış köşe. Pivot: RihtimDuz01'in bitiş ucuna oturur; deniz +Y ve +X."""
    n = Nesne("RihtimKose01", 22)
    blok(n, (1.95, -2.05, -2.1), (3.9, 3.9, 3.8), "D6.6", at="z-")
    rihtim_yuz(n, 0, 4, 8)
    with n.yer((4, 0, 0), (0, 0, -90)):
        rihtim_yuz(n, 0, 4, 14)
        usturmaca(n, 2.6)
    for j in range(8):                                                 # köşe taşları
        a, b = (1.1, 0.6) if j % 2 else (0.6, 1.1)
        blok(n, (4.12 - a / 2, 0.12 - b / 2, -3.75 + j * 0.47), (a, b, 0.44), ["D6.8", "D6.9"] if j > 4 else ["D6.2", "D6.7"])
    rihtim_kapak(n, 0, 3.2)
    with n.yer((4, 0, 0), (0, 0, -90)):
        rihtim_kapak(n, 0.8, 4)
    blok(n, (3.66, -0.34, -0.12), (0.92, 0.92, 0.34), "D6.10", at="z-")
    doseme_duz(n, 0, 3.2, -4, -0.73, 0.0, (0.95, 0.65), ["D6.3", "D6.4", "D6.8", "D6.9"])
    blok(n, (1.64, -2.3, -0.11), (3.28, 3.3, 0.19), "D6.2", at="z-")
    usturmaca(n, 1.4)
    n.c_kutu((2, -2, -2.0), (4.1, 4.1, 4.0))
    n.bitir("Kiyi", [((1, 0.8, 0.5), 1.15), ((-0.8, -1, 0.8), 1.15), ((0.6, 1, 0.12), 1.15)], True, zemin=False)


@model
def RihtimMerdiven01():
    """8 x 4 m; yüzüne paralel inen deniz merdiveni (suya kadar). Pivot RihtimDuz01 ile aynı."""
    n = Nesne("RihtimMerdiven01", 23)
    a, b, D = 1.4, 6.6, 1.5                                            # merdiven boşluğu
    blok(n, (4, -D - 1.27, -2.1), (8, 2.46, 3.8), "D6.6", at="z-")
    blok(n, (a / 2, -0.8, -2.1), (a, 1.5, 3.8), "D6.6", at="z-")
    blok(n, (8 - (8 - b) / 2, -0.8, -2.1), (8 - b, 1.5, 3.8), "D6.6", at="z-")
    rihtim_yuz(n, 0, a, 5)
    rihtim_yuz(n, b, 8, 6)
    with n.yer((0, -D, 0)):
        rihtim_yuz(n, a, b, 7)
        rihtim_kapak(n, a, b)
    for x, s in ((a, -90), (b, 90)):                                   # boşluğun yan yüzleri
        with n.yer((x, 0 if s < 0 else -D, 0), (0, 0, s)):
            n.tas_duvar(0, D, -2.0, -0.28, 0, RIHTIM_TAS, (1.4, 0.58), 0.04, 0.04, 9, None, 0.04)
    rihtim_kapak(n, 0, a)
    rihtim_kapak(n, b, 8)
    for x in (a, b):
        blok(n, (x - 0.42 if x == a else x + 0.42, -D / 2 - 0.35, -0.14), (0.84, D - 0.1, 0.3), "D6.10", at="z-")
    k = 11                                                             # basamaklar: a tarafından b'ye iner
    d, h = (b - a - 1.1) / k, 1.98 / k
    for i in range(k):
        z = -(i + 1) * h
        blok(n, (a + (i + 0.5) * d, -D / 2 - 0.02, z / 2 - 2.0), (d + 0.02, D - 0.06, 4.0 + z), "D6.7", at="z- z+ x-")
        blok(n, (a + (i + 0.5) * d + 0.02, -D / 2, z - 0.04), (d + 0.05, D, 0.1), ["D6.9", "D6.10"] if i < 8 else ["D6.2", "D6.3"], at="z-")
    def mbos(x, z, w, hh):                                             # merdivenin denize bakan yüzü
        return z + hh / 2 > max(-2.0, -((x + w / 2 - a) / d) * h - h * 0.8)
    n.tas_duvar(a, b - 1.1, -4.0, -0.2, -0.03, RIHTIM_TAS, (1.1, 0.4), 0.04, 0.04, 17, mbos, 0.03)
    blok(n, (b - 0.55, -D / 2, -3.0), (1.1, D, 1.96), "D6.2", at="z-")  # su seviyesindeki sahanlık
    P = [(a + 0.1, -D + 0.14, 0.85)] + [(a + i * d, -D + 0.14, -(i) * h + 0.85) for i in (3, 7, 11)] + [(b - 0.2, -D + 0.14, -1.98 + 0.85)]
    n.boru(P, 0.035, "D11.2", 4)                                       # korkuluk
    for p in P:
        n.boru([p, (p[0], p[1], p[2] - 0.88)], 0.028, "D11.2", 4, kapak=False)
    renk = ["D6.3", "D6.4", "D6.8", "D6.9"]
    doseme_duz(n, 0, 8, -4, -D - 0.73, 0.0, (0.95, 0.6), renk)
    doseme_duz(n, 0, a - 0.84, -D - 0.73, -0.73, 0.0, (0.6, 0.75), renk)
    doseme_duz(n, b + 0.84, 8, -D - 0.73, -0.73, 0.0, (0.6, 0.75), renk)
    blok(n, (4, -3.11, -0.11), (8, 1.77, 0.19), "D6.2", at="z-")
    blok(n, (0.28, -1.49, -0.11), (0.56, 1.47, 0.19), "D6.2", at="z- y-")
    blok(n, (7.72, -1.49, -0.11), (0.56, 1.47, 0.19), "D6.2", at="z- y-")
    usturmaca(n, 0.6)
    usturmaca(n, 7.4)
    n.c_kutu((4, -D - 1.25, -2), (8, 2.5, 4))
    n.c_kutu((a / 2, -D / 2, -2), (a, D, 4))
    n.c_kutu(((b + 8) / 2, -D / 2, -2), (8 - b, D, 4))
    n.c_kabuk([(x, y, z) for y in (0, -D) for x, z in ((a, -4), (b, -4), (a, -0.1), (b - 1.1, -2), (b, -2))])
    n.bitir("Kiyi", [((0.35, 1, 0.65), 1.15), ((1, 0.8, 0.9), 1.15), ((0.1, 1, 0.12), 1.15)], True, zemin=False)


@model
def BaglamaBabasi01():
    """Dökme demir bağlama babası, sarılı halatıyla."""
    n = Nesne("BaglamaBabasi01", 24)
    blok(n, (0, 0, 0.02), (0.62, 0.62, 0.06), "D11.1", at="z-")
    for sx in (-1, 1):
        for sy in (-1, 1):
            n.torna([(0.04, 0.05), (0, 0.09)], "D11.3", 4, (sx * 0.24, sy * 0.24, 0), acik=True)
    n.torna([(0.22, 0.05), (0.14, 0.2), (0.14, 0.4), (0.25, 0.5), (0.26, 0.56), (0.2, 0.62), (0, 0.65)],
            ["D11.1", "D11.1", "D11.1", "D11.2", "D11.2", "D11.2"], 8, acik=True)
    P = []
    for i in range(29):
        a = 2 * math.pi * i / 8
        P.append((math.cos(a) * 0.18, math.sin(a) * 0.18, 0.2 + i * 0.0063))
    P = [(0.35, -0.75, 0.03), (0.25, -0.4, 0.05), (0.21, -0.16, 0.16)] + P
    n.boru(P, 0.03, "D5.8", 3)
    Q = []                                                             # yerdeki kangal
    for i in range(25):
        a = 2 * math.pi * i / 8
        Q.append((0.62 + math.cos(a) * (0.2 - 0.0024 * i), -0.78 + math.sin(a) * (0.2 - 0.0024 * i), 0.03 + i * 0.00675))
    n.boru(Q, 0.03, "D5.8", 3)
    n.boru([(0.35, -0.75, 0.03), Q[4]], 0.03, "D5.8", 3, kapak=False)
    silindir_c(n, 0.26, 0, 0.65)
    n.bitir("Kiyi", [((0.8, 1, 0.7), 1.15), ((0.9, -1, 0.8), 1.15), ((0.3, 1, 0.2), 1.15)], True)


# ---------------------------------------------------------------- Reedmarsh yürüyüş yolu
ZY = 0.62                                                              # döşeme üstünün sudan yüksekliği
WY = 1.5


def kazik(n, x, y, ust, bas=True):
    g = n.rng
    e = g.uniform(-0.05, 0.05)
    n.silindir((x + e, y - e, -1.7), (x, y, ust), 0.085, ["D3.7", "D3.8", "D3.6"], 6, r2=0.075, kapak=(False, not bas))
    n.torna([(0.1, 0.05), (0.082, 0.17)], "D1.0", 6, (x + e * 0.4, y - e * 0.4, 0), acik=True)
    if bas:
        n.torna([(0.1, ust - 0.02), (0.1, ust + 0.03), (0, ust + 0.07)], "D3.9", 6, (x, y, 0))


def yol_tahta(n, L, W=WY, c=(0, 0), don=0, adim=0.25):
    g = n.rng
    with n.yer((*c, 0), (0, 0, don)):
        m = round(L / adim)
        for i in range(m):
            blok(n, (g.uniform(-0.04, 0.04), (i + 0.5) * L / m, ZY - 0.03), (W + g.uniform(-0.06, 0.1), L / m - 0.022, 0.06), ["D3.4", "D3.8", "D3.9", "D3.5", "D3.3"], (0, g.uniform(-0.6, 0.6), g.uniform(-1.2, 1.2)))
        for s in (-1, 1):
            blok(n, (s * (W / 2 - 0.2), L / 2, ZY - 0.12), (0.1, L, 0.13), "D3.2", at="z+")


def ip_korkuluk(n, P, z=ZY, h=0.62):
    for a, b in zip(P, P[1:]):
        L = [(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, z + h - 0.06 - 0.4 * t * (1 - t)) for t in (0, 0.25, 0.5, 0.75, 1)]
        n.boru(L, 0.02, "D5.8", 3, kapak=False)
    for p in P:
        n.torna([(0.098, z + h - 0.11), (0.105, z + h - 0.07), (0.098, z + h - 0.03)], "D5.7", 6, (p[0], p[1], 0), acik=True)


def saz(n, c, boy=1.5, adet=7):
    """Su kenarı sazı ve kamış başakları."""
    g = n.rng
    for i in range(adet):
        a = g.uniform(0, 6.28)
        d = (math.cos(a) * g.uniform(0.08, 0.28), math.sin(a) * g.uniform(0.08, 0.28))
        b = boy * g.uniform(0.65, 1.1)
        p = Vector((c[0] + d[0] * 0.5, c[1] + d[1] * 0.5, -0.4))
        u = Vector((c[0] + d[0] * 2.2, c[1] + d[1] * 2.2, b))
        o = p.lerp(u, 0.55) - Vector((d[0] * 0.25, d[1] * 0.25, 0))
        s = Vector((-math.sin(a), math.cos(a), 0)) * 0.035
        if i % 3 == 0:
            n.boru([p, o, u], 0.014, "D0.3", 3, kapak=False)
            n.silindir(u - Vector((0, 0, 0.02)), u + Vector((0, 0, 0.26)), 0.037, "D3.1", 5)
        else:
            n.yaprak([p - s, p + s, o + s * 0.9, o - s * 0.9], g.choice(["D0.1", "D0.3", "D0.4", "D0.2"]), kal=0.01)
            n.yaprak([o - s * 0.9, o + s * 0.9, u], g.choice(["D0.1", "D0.3", "D0.4"]), kal=0.01)


@model
def YuruyusYoluDuz01():
    """4 m bataklık yürüyüş yolu. Pivot: su seviyesi, başlangıç ucunun ortası; +Y boyunca uzar."""
    n = Nesne("YuruyusYoluDuz01", 31)
    yol_tahta(n, 4.0)
    for y in (0.35, 2.0, 3.65):
        for s in (-1, 1):
            kazik(n, s * (WY / 2 + 0.06), y, ZY + 0.62 if s < 0 else ZY + 0.02, s < 0)
        blok(n, (0, y, ZY - 0.24), (WY + 0.3, 0.12, 0.13), "D3.2")
    ip_korkuluk(n, [(-(WY / 2 + 0.06), y) for y in (0.35, 2.0, 3.65)])
    saz(n, (1.15, 1.1), 1.3)
    saz(n, (-1.25, 2.9), 1.5, 6)
    n.c_kutu((0, 2, ZY - 0.15), (WY, 4, 0.3))
    n.bitir("Kiyi", [((0.9, 0.8, 0.6), 1.1), ((-1, -0.8, 0.6), 1.1), ((1, 0.2, 0.12), 1.1)], True, zemin=(0.16, 0.30, 0.32, 1))


@model
def YuruyusYoluKose01():
    """90 derece dönüş. Pivot: giriş ucunun ortası (+Y'ye doğru girilir); çıkış +X'e, (2, 2) noktasından."""
    n = Nesne("YuruyusYoluKose01", 32)
    g = n.rng
    yol_tahta(n, 1.25)
    yol_tahta(n, 1.25, c=(0.75, 2.0), don=-90)
    m = 10                                                             # köşe: çaprazlanan tahtalar
    for i in range(m):
        a0, a1 = math.radians(180 - i * 9), math.radians(180 - (i + 1) * 9)

        def uc(a):
            dx, dy = math.cos(a), math.sin(a)
            t = 1.5 / max(abs(dx), abs(dy))
            return (0.75 + dx * t, 1.25 + dy * t)
        p, q = uc(a0), uc(a1)
        z = ZY - 0.0
        u = Vector((0.75, 1.25, 0))
        P0, P1 = Vector((*p, 0)), Vector((*q, 0))
        d = (P1 - P0).normalized() * 0.012
        A = [u + (P0 - u) * 0.04 + d, P0 + d, P1 - d, u + (P1 - u) * 0.04 - d]
        n.ag([(v.x, v.y, z) for v in A] + [(v.x, v.y, z - 0.06) for v in A], [(0, 1, 2, 3), (7, 6, 5, 4), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)],
             g.choice(["D3.4", "D3.8", "D3.9", "D3.5", "D3.3"]))
    for a in ((-0.55, 1.4, -0.55, 2.55), (-0.55, 2.55, 0.8, 2.55), (-0.4, 2.35, 0.75, 1.25)):
        n.boru([(a[0], a[1], ZY - 0.13), (a[2], a[3], ZY - 0.13)], 1.0, "D3.2", kesit=[(-0.05, -0.06), (0.05, -0.06), (0.05, 0.06), (-0.05, 0.06)], yukari=(0, 0, 1))
    K = [(-0.81, 0.35), (-0.81, 1.6), (-0.7, 2.7), (0.45, 2.81), (1.65, 2.81)]
    for p in K:
        kazik(n, *p, ZY + 0.62)
    ip_korkuluk(n, K)
    for p in ((0.81, 0.35), (1.65, 1.19)):
        kazik(n, *p, ZY + 0.02, False)
    blok(n, (0, 0.35, ZY - 0.24), (WY + 0.3, 0.12, 0.13), "D3.2")
    blok(n, (1.65, 2.0, ZY - 0.24), (0.12, WY + 0.3, 0.13), "D3.2")
    saz(n, (1.5, 0.45), 1.4, 9)
    n.c_kutu((0, 1.37, ZY - 0.15), (WY, 2.75, 0.3))
    n.c_kutu((1.37, 2.0, ZY - 0.15), (1.26, WY, 0.3))
    n.bitir("Kiyi", [((0.9, -0.8, 0.8), 1.1), ((-0.9, 0.9, 0.7), 1.1), ((1, -0.4, 0.15), 1.1)], True, zemin=(0.16, 0.30, 0.32, 1))


@model
def YuruyusYoluUc01():
    """Yolun sonu: 3 x 3 m iskele, fener, tünek ve suya inen merdiven. Pivot: giriş kenarının ortası; +Y yönünde biter."""
    n = Nesne("YuruyusYoluUc01", 33)
    yol_tahta(n, 3.0, 3.0)
    blok(n, (0, 1.5, ZY - 0.12), (0.1, 3.0, 0.13), "D3.2", at="z+")
    K = [(-1.56, 0.2), (-1.56, 1.55), (-1.56, 2.9), (1.56, 0.2), (1.56, 1.55), (1.56, 2.9)]
    for p in K:
        kazik(n, *p, ZY + 0.62 if p != (1.56, 2.9) else ZY + 1.75)
    for y in (0.2, 1.55, 2.9):
        blok(n, (0, y, ZY - 0.24), (3.3, 0.12, 0.13), "D3.2")
    for x in (-0.75, 0.75):
        kazik(n, x, 0.06, ZY + 0.75)
    ip_korkuluk(n, [(-0.75, 0.06), (-1.56, 0.2), (-1.56, 1.55), (-1.56, 2.9)])
    ip_korkuluk(n, [(0.75, 0.06), (1.56, 0.2), (1.56, 1.55), (1.56, 2.9)])
    n.boru([(1.56, 2.9, ZY + 1.55), (1.2, 2.75, ZY + 1.68)], 0.035, "D3.4", 6)      # fener kolu
    n.boru([(1.22, 2.76, ZY + 1.66), (1.22, 2.76, ZY + 1.55)], 0.012, "D11.1", 4)
    fener_baslik(n, (1.22, 2.76, ZY + 1.57), 0.8, True)
    n.silindir((-1.56, 2.9, ZY + 0.66), (-1.56, 2.9, ZY + 1.25), 0.07, "D3.8", 6, kapak=(False, False))      # tünek
    n.boru([(-1.95, 2.9, ZY + 1.28), (-1.1, 2.9, ZY + 1.28)], 0.05, "D3.4", 6)
    for s in (-1, 1):                                                   # merdiven
        n.boru([(s * 0.28, 2.98, ZY + 0.3), (s * 0.28, 3.12, ZY), (s * 0.28, 3.3, -0.9)], 0.035, "D3.3", 6)
    for i in range(5):
        t = (i + 0.5) / 5
        blok(n, (0, 3.12 + 0.18 * t, ZY - (ZY + 0.9) * t), (0.56, 0.1, 0.045), "D3.4")
    with n.yer((-0.95, 2.4, ZY), (0, 0, 20)):                           # sepet ve olta
        n.torna([(0.17, 0), (0.23, 0.24), (0.24, 0.28), (0.2, 0.28), (0.16, 0.05), (0, 0.05)], ["D5.7", "D5.8", "D5.6", "D5.6", "D5.6"], 8, acik=True)
        n.boru([(-0.2, 0, 0.26), (-0.15, 0, 0.5), (0, 0, 0.56), (0.15, 0, 0.5), (0.2, 0, 0.26)], 0.018, "D5.6", 3)
    n.boru([(1.3, 1.2, ZY), (1.52, 1.55, ZY + 0.65), (1.9, 2.15, ZY + 1.75)], [0.02, 0.016, 0.006], "D5.8", 3)
    saz(n, (-2.0, 0.9), 1.6, 10)
    saz(n, (2.0, 0.6), 1.2, 7)
    n.c_kutu((0, 1.5, ZY - 0.15), (3.1, 3.0, 0.3))
    n.bitir("Kiyi", [((0.9, 0.9, 0.55), 1.1), ((-1, -0.8, 0.6), 1.1), ((0.9, 0.5, 0.12), 1.1)], True, zemin=(0.16, 0.30, 0.32, 1))


# ---------------------------------------------------------------- Lucia'nın tablosu
@model
def LuciaTablosu01():
    """Şövalede bitmiş tablo: çan kulesi, evler, deniz ve yelkenli; hepsi palet renkli yüzeylerden. Yazı yok."""
    n = Nesne("LuciaTablosu01", 41)
    with n.yer((0, 0, 0), (0, 0, 0)):
        for s in (-1, 1):                                               # ön ayaklar
            n.boru([(s * 0.42, 0.16, 0.0), (s * 0.06, -0.12, 1.86)], 1.0, "D3.4", kesit=[(-0.028, -0.02), (0.028, -0.02), (0.028, 0.02), (-0.028, 0.02)], yukari=(0, 1, 0.1))
        n.boru([(0, -0.15, 1.75), (0, -0.72, 0.0)], 1.0, "D3.3", kesit=[(-0.028, -0.02), (0.028, -0.02), (0.028, 0.02), (-0.028, 0.02)], yukari=(0, 1, 0.1))
        n.kutu((0, 0.07, 0.42), (0.72, 0.035, 0.05), "D3.3", pah=0.008)
        n.kutu((0, 0.1, 0.75), (0.95, 0.12, 0.045), "D3.5", pah=0.01)
        n.kutu((0, 0.155, 0.785), (0.95, 0.02, 0.03), "D3.4")
        n.torna([(0.035, -0.04), (0.045, 0), (0.035, 0.04)], "D11.10", 8, (0, -0.1, 1.82), (90, 0, 0))
    W, H = 1.06, 0.8
    with n.yer((0, 0.085, 0.79), (8.5, 0, 0)):
        n.kutu((0, 0, H / 2), (W, 0.035, H), "D7.6", pah=0.006)
        for s in (-1, 1):                                               # çerçeve
            n.kutu((s * (W / 2 + 0.005), 0.012, H / 2), (0.07, 0.07, H + 0.07), "D11.10", pah=0.014)
            n.kutu((0, 0.012, H / 2 + s * (H / 2 + 0.005)), (W + 0.07, 0.07, 0.07), "D11.10", pah=0.014)
        a, b = -W / 2 + 0.03, W / 2 - 0.03
        kat = [0.019]

        def ciz(P, renk):
            kat[0] += 0.0011
            yuz(n, [(x, kat[0], z) for x, z in P], renk, (0, 1, 0))
        X = lambda t: b + (a - b) * t                                   # 0 sol, 1 sağ (önden bakana göre)

        def dikd(x0, x1, z0, z1, renk):
            ciz([(X(x0), z0), (X(x1), z0), (X(x1), z1), (X(x0), z1)], renk)
        dikd(0, 1, 0.60, 0.77, "D13.11")
        dikd(0, 1, 0.50, 0.61, "D9.14")
        dikd(0, 1, 0.42, 0.51, "D12.11")
        ciz([(X(0.74) + math.cos(t) * 0.055, 0.6 + math.sin(t) * 0.055) for t in [math.pi * 2 * i / 12 for i in range(12)]], "D12.0")
        for x, z, w in ((0.18, 0.68, 0.16), (0.5, 0.64, 0.12), (0.88, 0.71, 0.1)):
            ciz([(X(x) + w / 2, z), (X(x) + w * 0.3, z + 0.035), (X(x), z + 0.05), (X(x) - w * 0.32, z + 0.03), (X(x) - w / 2, z)], "D13.7")
        ciz([(X(0.5), 0.42), (X(0.62), 0.49), (X(0.75), 0.46), (X(0.88), 0.52), (X(1), 0.47), (X(1), 0.42)], "D9.2")
        dikd(0, 1, 0.03, 0.425, "D9.3")
        dikd(0, 1, 0.22, 0.32, "D9.12")
        for x, z, w in ((0.55, 0.36, 0.1), (0.75, 0.31, 0.14), (0.9, 0.37, 0.08), (0.6, 0.27, 0.12), (0.83, 0.25, 0.1)):
            ciz([(X(x) + w / 2, z), (X(x), z + 0.008), (X(x) - w / 2, z), (X(x), z - 0.008)], "D13.7")
        ciz([(X(0), 0.03), (X(0), 0.36), (X(0.2), 0.34), (X(0.42), 0.27), (X(0.6), 0.16), (X(0.8), 0.1), (X(1), 0.08), (X(1), 0.03)], "D0.3")
        ciz([(X(0), 0.03), (X(0), 0.16), (X(0.3), 0.15), (X(0.55), 0.08), (X(1), 0.045), (X(1), 0.03)], "D0.1")
        # çan kulesi
        dikd(0.135, 0.235, 0.24, 0.60, "D7.13")
        dikd(0.2, 0.235, 0.24, 0.60, "D7.11")
        dikd(0.12, 0.25, 0.585, 0.61, "D6.10")
        dikd(0.15, 0.22, 0.61, 0.68, "D7.13")
        ciz([(X(0.17), 0.615), (X(0.17), 0.655), (X(0.185), 0.668), (X(0.2), 0.655), (X(0.2), 0.615)], "D9.0")
        ciz([(X(0.135), 0.68), (X(0.185), 0.745), (X(0.235), 0.68)], "D8.2")
        for z in (0.33, 0.43, 0.52):
            dikd(0.16, 0.18, z, z + 0.045, "D9.0")
        for x, z, w, h, r in ((0.03, 0.21, 0.1, 0.12, "D10.1"), (0.27, 0.18, 0.11, 0.13, "D7.5"), (0.385, 0.15, 0.1, 0.1, "D10.0"), (0.31, 0.09, 0.13, 0.1, "D10.3"), (0.07, 0.09, 0.14, 0.12, "D7.13")):
            dikd(x, x + w, z, z + h, r)
            ciz([(X(x - 0.012), z + h), (X(x + w / 2), z + h + 0.05), (X(x + w + 0.012), z + h)], "D8.2")
            dikd(x + w * 0.2, x + w * 0.36, z + h * 0.4, z + h * 0.72, "D9.1")
            dikd(x + w * 0.62, x + w * 0.78, z + h * 0.4, z + h * 0.72, "D9.1")
        for x, z in ((0.49, 0.12), (0.235, 0.08), (0.55, 0.07), (0.02, 0.07)):    # serviler
            ciz([(X(x) + 0.016, z), (X(x) + 0.013, z + 0.08), (X(x), z + 0.14), (X(x) - 0.013, z + 0.08), (X(x) - 0.016, z)], "D2.1")
        ciz([(X(0.71), 0.275), (X(0.73), 0.255), (X(0.80), 0.255), (X(0.82), 0.275)], "D8.2")       # yelkenli
        ciz([(X(0.765), 0.28), (X(0.765), 0.4), (X(0.715), 0.285)], "D13.7")
        ciz([(X(0.775), 0.28), (X(0.775), 0.375), (X(0.815), 0.285)], "D12.1")
        for x, z, w in ((0.42, 0.56, 0.045), (0.5, 0.59, 0.035), (0.36, 0.6, 0.03)):              # uçan kuşlar
            ciz([(X(x) + w / 2, z + 0.012), (X(x), z), (X(x) - w / 2, z + 0.012), (X(x), z + 0.007)], "D13.8")
        g = n.rng
        for i in range(16):                                             # ön plandaki çiçekler
            x, z = g.uniform(0.02, 0.6), g.uniform(0.045, 0.085)
            ciz([(X(x) + math.cos(t) * 0.008, z + math.sin(t) * 0.008) for t in [math.pi * 2 * k / 5 for k in range(5)]], g.choice(["D12.2", "D12.0", "D12.5", "D12.8"]))
    with n.yer((0.62, 0.15, 0)):                                        # boya taburesi: palet, kavanoz, fırçalar
        for a in range(3):
            t = a * 2.094 + 0.5
            n.boru([(math.cos(t) * 0.17, math.sin(t) * 0.17, 0), (math.cos(t) * 0.1, math.sin(t) * 0.1, 0.44)], 0.018, "D3.3", 6)
        n.torna([(0.17, 0.43), (0.18, 0.45), (0.18, 0.475), (0.17, 0.485)], "D3.4", 12)
        n.torna([(0.045, 0.485), (0.05, 0.5), (0.05, 0.59), (0.044, 0.59), (0.042, 0.55), (0, 0.55)], ["D9.14", "D9.14", "D9.15", "D9.14", "D9.12"], 10, (-0.08, 0.06, 0), acik=True)
        for i, r in enumerate(("D13.0", "D13.2", "D9.2")):
            a = i * 2.1
            u = Vector((-0.08 + math.cos(a) * 0.06, 0.06 + math.sin(a) * 0.06, 0.76))
            n.boru([(-0.08 - math.cos(a) * 0.02, 0.06 - math.sin(a) * 0.02, 0.53), u], 0.007, "D3.5", 5)
            n.torna([(0.01, 0), (0.014, 0.02), (0, 0.055)], r, 6, u)
        n.torna([(0.115, 0.487), (0.115, 0.5), (0, 0.5)], "D3.5", 12, (0.07, -0.05, 0), olcek=(1, 0.75))
        for i, r in enumerate(("D13.0", "D13.2", "D9.2", "D0.3", "D13.7", "D13.1")):
            a = i * 0.75
            n.torna([(0.018, 0.5), (0.012, 0.51), (0, 0.513)], r, 7, (0.07 + math.cos(a) * 0.075, -0.05 + math.sin(a) * 0.05, 0))
    n.c_kutu((0, 0, 0.95), (1.1, 0.3, 1.9))
    n.bitir("Dekor", [((0.5, 1, 0.3), 1.1), ((-0.9, -1, 0.45), 1.1), ((0.0, 1, 0.05), 0.62, (0, 0, 1.2))], None)


# ---------------------------------------------------------------- StorkWorks boruları
RB, ZB = 0.45, 1.25                                                     # boru yarıçapı, eksen yüksekliği (BoruAyagi01)
BAKIR = "D11.7"


def flans(n, c, yon):
    """Boru ucu flanşı ve cıvataları; c eksen üstünde, yon dışa bakar."""
    M = Vector(yon).normalized().to_track_quat('Z', 'Y').to_euler()
    with n.yer(c, [math.degrees(v) for v in M]):
        n.torna([(RB - 0.02, -0.14), (RB + 0.13, -0.09), (RB + 0.13, 0.0), (RB - 0.1, 0.0), (0, -0.07)],
                ["D11.2", "D11.3", "D11.2", "D11.0"], 12, acik=True)
        for i in range(6):
            a = 2 * math.pi * i / 6
            n.torna([(0.036, 0), (0, 0.045)], "D11.4", 4, (math.cos(a) * (RB + 0.085), math.sin(a) * (RB + 0.085), -0.093), (180, 0, 0), acik=True)


def kelepce(n, y, x=0, z=0):
    n.torna([(RB - 0.01, -0.06), (RB + 0.045, -0.06), (RB + 0.045, 0.06), (RB - 0.01, 0.06)], "D11.8", 12, (x, y, z), (-90, 0, 0), acik=True)


@model
def BoruDuz01():
    """4 m düz boru. Pivot: başlangıç ucunda boru ekseni; +Y boyunca uzar. BoruAyagi01 ekseni yerden 1,25 m'ye kaldırır."""
    n = Nesne("BoruDuz01", 51)
    n.torna([(RB, 0.1), (RB, 1.34), (RB, 2.66), (RB, 3.9)], [BAKIR, "D11.8", BAKIR], 12, (0, 0, 0), (-90, 0, 0), acik=True)
    flans(n, (0, 0, 0), (0, -1, 0))
    flans(n, (0, 4, 0), (0, 1, 0))
    for y in (1.34, 2.66):
        kelepce(n, y)
        for i in range(8):
            a = 2 * math.pi * (i + 0.5) / 8
            with n.yer((math.cos(a) * (RB + 0.04), y, math.sin(a) * (RB + 0.04)), (0, 90 - math.degrees(a), 0)):
                n.torna([(0.028, 0), (0, 0.03)], "D11.8", 4, acik=True)
    n.torna([(0.11, 0), (0.11, 0.1), (0.14, 0.14), (0.12, 0.17)], ["D11.2", "D11.2", "D11.10"], 8, (0, 2.0, RB - 0.03), acik=True)     # gösterge
    n.torna([(0.12, 0.17), (0, 0.172)], "D7.5", 8, (0, 2.0, RB - 0.03), acik=True)
    blok(n, (0.02, 2.02, RB + 0.15), (0.012, 0.08, 0.012), "D13.0", (0, 0, 30), "z-")
    n.c_kutu((0, 2, 0), (2 * RB, 4, 2 * RB))
    n.bitir("StorkWorks", [((0.9, 0.8, 0.5), 1.1), ((-1, -0.6, 0.6), 1.1), ((1, 0.1, 0.1), 1.1)], None, zemin=False)


@model
def BuharHatti01():
    """Kazandan buhar motorunun silindirine üstten inen buhar hattı (Oturum 46). Pivot: kazan ucunda eksen; +Y boyunca 7,1 m gider, dirsekle 1,15 m iner."""
    n = Nesne("BuharHatti01", 54)
    r, L, D, q = 0.24, 7.1, 1.15, 0.55
    P = [(0, 0, 0), (0, 2.4, 0), (0, 4.8, 0)] + [(0, L - q + math.sin(a) * q, -q + math.cos(a) * q) for a in [math.pi / 2 * i / 5 for i in range(6)]] + [(0, L, -D)]
    n.boru(P, r, BAKIR, 10, kapak=False)
    def bilezik(c, don, R1, h, renk):
        n.torna([(r - 0.01, -h), (R1, -h), (R1, h), (r - 0.01, h)], renk, 10, c, don, acik=True)
    for y in (0.3, L - q - 0.12): bilezik((0, y, 0), (-90, 0, 0), r + 0.09, 0.05, "D11.3")          # flanşlar
    for y in (2.4, 4.8): bilezik((0, y, 0), (-90, 0, 0), r + 0.035, 0.05, "D11.10")
    bilezik((0, L, -D + 0.09), (0, 0, 0), r + 0.12, 0.06, "D11.3")                                   # silindire oturan taban
    n.torna([(0.13, 0), (0.13, 0.2), (0.17, 0.24), (0.05, 0.3), (0.035, 0.46)], ["D11.10", "D11.10", "D11.10", "D11.4"], 8, (0, 3.6, r - 0.03), kapak=(False, True))      # vana
    n.boru([(math.cos(a) * 0.2, 3.6 + math.sin(a) * 0.2, r + 0.4) for a in [2 * math.pi * i / 10 for i in range(10)]], 0.028, "D13.0", 5, kapali=True)
    for a in (0, 90): n.kutu((0, 3.6, r + 0.4), (0.38, 0.03, 0.03), "D13.0", (0, 0, a + 45))
    n.c_kutu((0, L / 2, 0), (2 * r, L, 2 * r))
    n.c_kutu((0, L, -D / 2), (2 * r, 2 * r, D))
    n.bitir("StorkWorks", [((0.9, 0.8, 0.5), 1.1), ((-1, -0.6, 0.6), 1.1), ((1, 0.1, 0.1), 1.1)], None, zemin=False)


@model
def BoruDirsek01():
    """90 derece dirsek. Pivot: giriş ucunda eksen (+Y'ye doğru); çıkış (1,2, 1,2) noktasında +X'e bakar."""
    n = Nesne("BoruDirsek01", 52)
    R_ = 0.9
    P = [(0, 0.12, 0)] + [(R_ - math.cos(a) * R_, 0.3 + math.sin(a) * R_, 0) for a in [math.pi / 2 * i / 6 for i in range(7)]] + [(1.08, 1.2, 0)]
    m = 12
    kes = [(math.cos(2 * math.pi * i / m) * RB, math.sin(2 * math.pi * i / m) * RB) for i in range(m)]
    n.boru(P, 1.0, BAKIR, kesit=kes, yukari=(0, 0, 1), kapak=False)
    flans(n, (0, 0, 0), (0, -1, 0))
    flans(n, (1.2, 1.2, 0), (1, 0, 0))
    for i in (2, 4, 5):                                                 # dilim kaynakları
        a = math.pi / 2 * (i - 0.5) / 6
        n.torna([(RB + 0.032, -0.035), (RB + 0.032, 0.035)], "D11.8", 12,
                (R_ - math.cos(a) * R_, 0.3 + math.sin(a) * R_, 0), (-90, 0, -math.degrees(a)), acik=True)
    n.c_kutu((0, 0.6, 0), (2 * RB, 1.2, 2 * RB))
    n.c_kutu((0.6, 1.2, 0), (1.2, 2 * RB, 2 * RB))
    n.bitir("StorkWorks", [((0.9, -0.9, 0.9), 1.1), ((-1, 0.8, 0.7), 1.1), ((1, -0.6, 0.15), 1.1)], None, zemin=False)


@model
def BoruVana01():
    """1,6 m vanalı boru parçası; kırmızı çark ayrı parça (Cark), kendi ekseninde döner. Pivot BoruDuz01 gibi."""
    n = Nesne("BoruVana01", 53)
    n.torna([(RB, 0.1), (RB, 0.42), (RB + 0.06, 0.5), (RB + 0.19, 0.7), (RB + 0.19, 0.93), (RB, 1.18), (RB, 1.5)],
            [BAKIR, "D11.8", "D11.2", "D11.2", "D11.2", BAKIR], 12, (0, 0, 0), (-90, 0, 0), acik=True)
    flans(n, (0, 0, 0), (0, -1, 0))
    flans(n, (0, 1.6, 0), (0, 1, 0))
    n.torna([(0.36, 0.5), (0.4, 0.69), (0.4, 0.77), (0.22, 0.82), (0.14, 1.03), (0.05, 1.22)],
            ["D11.3", "D11.3", "D11.3", "D11.2", "D11.4"], 8, (0, 0.8, 0), acik=True)
    n.parca("Cark", (0, 0.8, 1.2))
    n.boru([(math.cos(a) * 0.36, 0.8 + math.sin(a) * 0.36, 1.2) for a in [math.pi * 2 * i / 10 for i in range(10)]], 0.044, "D13.0", 4, kapali=True)
    for i in range(5):
        a = math.pi * 2 * i / 5
        n.boru([(math.cos(a) * 0.07, 0.8 + math.sin(a) * 0.07, 1.2), (math.cos(a) * 0.35, 0.8 + math.sin(a) * 0.35, 1.2)], [0.038, 0.028], "D13.0", 4, kapak=False)
    n.torna([(0.09, 1.15), (0.1, 1.21), (0, 1.28)], ["D13.0", "D11.10"], 6, (0, 0.8, 0))
    n.govde()
    n.c_kutu((0, 0.8, 0), (1.2, 1.6, 1.2))
    n.c_kutu((0, 0.8, 0.9), (0.8, 0.8, 0.8))
    n.bitir("StorkWorks", [((0.9, 0.8, 0.7), 1.1), ((-1, -0.6, 0.8), 1.1), ((1, 0.1, 0.15), 1.1)], None, zemin=False)


@model
def BoruAyagi01():
    """Boru ayağı: beton kaide üstünde çelik ayak ve yarım kelepçe. Pivot yerde, boru ekseni z = 1,25 ve Y yönünde."""
    n = Nesne("BoruAyagi01", 54)
    blok(n, (0, 0, 0.08), (1.25, 0.75, 0.34), "D6.4")
    for s in (-1, 1):
        n.prizma([(s * 0.52, 0.25), (s * 0.38, 0.25), (s * 0.30, ZB - 0.2), (s * 0.44, ZB - 0.08)], 0.3, "D11.2", 'y')
        blok(n, (s * 0.46, 0, 0.275), (0.3, 0.5, 0.05), "D11.1", at="z-")
        for t in (-1, 1):
            n.torna([(0.04, 0.3), (0, 0.345)], "D11.4", 4, (s * 0.53, t * 0.19, 0), acik=True)
        blok(n, (s * (RB + 0.08), 0, ZB), (0.16, 0.2, 0.09), "D11.2")
        n.torna([(0.036, 0), (0, 0.05)], "D11.4", 4, (s * (RB + 0.1), 0, ZB + 0.044), acik=True)
    n.boru([(-0.44, 0, 0.45), (0.36, 0, ZB - 0.45)], 0.04, "D11.3", 3, kapak=False)
    n.boru([(0.44, 0, 0.45), (-0.36, 0, ZB - 0.45)], 0.04, "D11.3", 3, kapak=False)
    k = 6                                                               # alt yarım kelepçe
    P, Y = [], []
    for i in range(k + 1):
        a = math.pi + math.pi * i / k
        for r in (RB + 0.01, RB + 0.07):
            for y in (-0.17, 0.17):
                P.append((math.cos(a) * r, y, ZB + math.sin(a) * r))
    for i in range(k):
        q = i * 4
        Y += [(q, q + 1, q + 5, q + 4), (q + 2, q + 6, q + 7, q + 3), (q, q + 4, q + 6, q + 2), (q + 1, q + 3, q + 7, q + 5)]
    Y += [(0, 2, 3, 1), (k * 4, k * 4 + 1, k * 4 + 3, k * 4 + 2)]
    n.ag(P, Y, "D11.3")
    n.boru([(math.cos(a) * (RB + 0.035), 0, ZB + math.sin(a) * (RB + 0.035)) for a in [math.pi * i / 6 for i in range(7)]], 0.035, "D11.3", 3, kapak=False)
    n.c_kutu((0, 0, 0.5), (1.2, 0.6, 1.0))
    n.bitir("StorkWorks", [((0.8, 1, 0.5), 1.15), ((-0.9, -1, 0.7), 1.15), ((0.1, 1, 0.1), 1.15)], True)


@model
def KucukBaca01():
    """4,8 m bakır çatı bacası. Duman ağzı z = 4,55 (Unity'de duman buradan çıkar)."""
    n = Nesne("KucukBaca01", 55)
    n.kutu((0, 0, 0.12), (1.5, 1.5, 0.5), "D8.7", pah=0.05)
    for q in range(4):
        with n.yer((0, 0, 0), (0, 0, 90 * q)):
            n.tas_duvar(-0.75, 0.75, 0.0, 0.36, 0.75, ["D8.7", "D8.8", "D8.9"], (0.3, 0.12), 0.02, 0.018, q, None, 0.01)
    n.kutu((0, 0, 0.42), (1.62, 1.62, 0.1), "D6.4", pah=0.03)
    n.torna([(0.62, 0.47), (0.62, 0.56), (0.5, 0.6), (0.48, 0.9), (0.4, 1.15), (0.4, 2.3), (0.4, 3.5), (0.4, 3.9), (0.52, 4.1), (0.56, 4.35), (0.56, 4.45), (0.45, 4.45), (0.4, 4.0), (0, 4.0)],
            ["D11.2", "D11.2", "D11.6", BAKIR, BAKIR, "D11.8", BAKIR, "D11.6", BAKIR, "D11.8", "D11.8", "D11.0", "D11.0"], 18, acik=True)
    for z in (1.18, 2.3, 3.5):
        n.halka(0.39, 0.455, z - 0.05, z + 0.05, "D11.2", 18)
        for i in range(10):
            a = math.pi * 2 * i / 10
            n.kure((math.cos(a) * 0.455, math.sin(a) * 0.455, z), 0.022, "D11.4", 1)
    for i in range(4):                                                   # yağmur şapkası
        a = math.pi / 2 * i + 0.78
        n.boru([(math.cos(a) * 0.5, math.sin(a) * 0.5, 4.4), (math.cos(a) * 0.46, math.sin(a) * 0.46, 4.78)], 0.022, "D11.2", 5)
    n.torna([(0.66, 4.74), (0.68, 4.78), (0.3, 5.0), (0.07, 5.06), (0.07, 5.14), (0, 5.17)], ["D11.8", BAKIR, "D11.6", "D11.10", "D11.10"], 18)
    for i in range(8):                                                   # tırmanma basamakları
        z = 0.95 + i * 0.38
        n.boru([(-0.13, 0.36, z), (-0.13, 0.56, z), (0.13, 0.56, z), (0.13, 0.36, z)], 0.018, "D11.2", 5)
    for a in (30, 150, 270):                                             # gergi halatları
        a = math.radians(a)
        n.boru([(math.cos(a) * 0.44, math.sin(a) * 0.44, 3.5), (math.cos(a) * 0.95, math.sin(a) * 0.95, 0.25)], 0.012, "D11.3", 4) if False else None
    silindir_c(n, 0.5, 0.4, 4.5)
    n.c_kutu((0, 0, 0.2), (1.6, 1.6, 0.55))
    n.bitir("StorkWorks", [((0.8, 1, 0.35), 1.1), ((-0.9, -1, 0.5), 1.1), ((0.1, 1, 0.08), 1.1)], True)


# ---------------------------------------------------------------- Park: salıncak ve kaydırak
@model
def Salincak01():
    """İki oturaklı çocuk salıncağı. Oturak1 ve Oturak2 ayrı parça; pivotları üst kirişte, X ekseni çevresinde sallanır."""
    n = Nesne("Salincak01", 61)
    H, W = 2.3, 1.75
    for s in (-1, 1):
        for t in (-1, 1):
            n.silindir((s * (W + 0.2), t * 0.95, -0.15), (s * W, t * 0.05, H + 0.02), 0.07, ["D13.4", "D13.4"], 7, r2=0.06, kapak=(False, True))
            n.torna([(0.13, -0.05), (0.13, 0.05), (0.08, 0.09)], "D6.4", 7, (s * (W + 0.19), t * 0.9, 0), acik=True)
        n.boru([(s * (W + 0.1), -0.5, 1.05), (s * (W + 0.1), 0.5, 1.05)], 0.042, "D13.2", 6, kapak=False)
        n.kure((s * (W + 0.0), 0, H), 0.13, "D13.2", 1)
    n.silindir((-W - 0.1, 0, H), (W + 0.1, 0, H), 0.075, "D13.0", 8)
    for i, x in enumerate((-0.82, 0.82)):
        n.govde()
        for s in (-1, 1):
            n.torna([(0.103, -0.035), (0.103, 0.035)], "D11.3", 8, (x + s * 0.24, 0, H), (0, 90, 0), acik=True)
        n.parca(f"Oturak{i + 1}", (x, 0, H))
        for s in (-1, 1):
            m = 12                                                       # zincir baklaları: sırayla iki yöne dönük
            for k in range(m):
                z0 = H - 0.1 - k * (H - 0.1 - 0.5) / m
                z1 = z0 - (H - 0.1 - 0.5) / m
                c, b = (z0 + z1) / 2, (z0 - z1) / 2 + 0.018
                e = Vector((1, 0, 0)) if k % 2 else Vector((0, 1, 0))
                m_ = Vector((x + s * 0.24, 0, c))
                dis = [m_ + Vector((0, 0, b)), m_ + e * 0.036, m_ - Vector((0, 0, b)), m_ - e * 0.036]
                ic = [m_ + (v - m_) * 0.5 for v in dis]
                yon = e.cross(Vector((0, 0, 1)))
                for q in range(4):                                       # boş ortalı bakla, iki yüzlü
                    Q = [dis[q], dis[(q + 1) % 4], ic[(q + 1) % 4], ic[q]]
                    yuz(n, Q, "D11.4", yon)
                    yuz(n, [v - yon * 0.004 for v in Q], "D11.4", -yon)
            blok(n, (x + s * 0.24, 0, 0.49), (0.03, 0.07, 0.07), "D11.3")
        with n.bicim(lambda p, x=x: Vector((p.x, p.y, p.z + 0.5 * (p.x - x) ** 2))):
            for q in range(3):
                for yarim in (-1, 1):                                    # iki parça: oturak kavisli kalsın
                    blok(n, (x + yarim * 0.13, -0.085 + q * 0.085, 0.455), (0.26, 0.078, 0.032), ["D3.4", "D3.5", "D3.4"][q], at="x-" if yarim > 0 else "x+")
    n.govde()
    n.c_kabuk([(s * (W + q), y, z) for s in (-1,) for q, y, z in ((0.25, -1, 0), (0.25, 1, 0), (-0.05, -0.1, H), (-0.05, 0.1, H), (0.05, -1, 0), (0.05, 1, 0))])
    n.c_kabuk([(s * (W + q), y, z) for s in (1,) for q, y, z in ((0.25, -1, 0), (0.25, 1, 0), (-0.05, -0.1, H), (-0.05, 0.1, H), (0.05, -1, 0), (0.05, 1, 0))])
    n.c_kutu((0, 0, H), (2 * W, 0.16, 0.16))
    n.bitir("Park", [((0.7, 1, 0.45), 1.1), ((-0.9, -1, 0.5), 1.1), ((0.2, 1, 0.1), 1.1)], True)


@model
def Kaydirak01():
    """Merdivenli, küçük çatılı çocuk kaydırağı. +Y'ye doğru kayılır."""
    n = Nesne("Kaydirak01", 62)
    H = 1.55
    for sx in (-1, 1):
        for sy in (-1, 1):
            n.kutu((sx * 0.48, -0.9 + sy * 0.45, 1.4), (0.11, 0.11, 3.0), "D13.4", pah=0.015)
            n.torna([(0.13, -0.05), (0.13, 0.04), (0.08, 0.08)], "D6.4", 8, (sx * 0.48, -0.9 + sy * 0.45, 0))
    for i in range(5):
        n.kutu((0, -1.3 + (i + 0.5) * 0.2 - 0.1, H), (1.02, 0.19, 0.06), AHSAP, pah=0.01)
    n.kutu((0, -0.9, H - 0.08), (1.1, 1.04, 0.09), "D13.1", pah=0.02)
    for sx in (-1, 1):                                                  # yan paneller
        for k in range(4):
            n.kutu((sx * 0.48, -1.2 + k * 0.2, H + 0.36), (0.05, 0.15, 0.56), ["D13.2", "D13.0"][k % 2], pah=0.015)
        for z in (H + 0.12, H + 0.62):
            n.kutu((sx * 0.48, -0.9, z), (0.07, 0.86, 0.07), "D13.4", pah=0.01)
    zt = 2.82                                                           # çatı
    for s in (-1, 1):
        for k in range(4):
            t0, t1 = k / 4, (k + 1.15) / 4
            x0, x1 = 0.74 * (1 - t0), max(0, 0.74 * (1 - t1))
            z0, z1 = zt + 0.46 * t0, zt + 0.46 * min(t1, 1)
            P = [(s * x0, y, z) for y in (-1.6, -0.2) for z in (z0, z0 + 0.06)] + [(s * x1, y, z) for y in (-1.6, -0.2) for z in (z1, z1 + 0.045)]
            n.ag(P, [(0, 1, 3, 2), (4, 6, 7, 5), (0, 2, 6, 4), (1, 5, 7, 3), (0, 4, 5, 1), (2, 3, 7, 6)], ["D13.0", "D7.5"][k % 2])
    n.silindir((0, -1.64, zt + 0.5), (0, -0.16, zt + 0.5), 0.06, "D13.2", 8)
    for sy in (-1, 1):
        n.prizma([(-0.62, 0), (0.62, 0), (0, 0.4)], 0.05, "D13.2", 'y', (0, -0.9 + sy * 0.45, zt))
    for s in (-1, 1):                                                   # merdiven (arkada)
        n.boru([(s * 0.3, -2.15, 0.0), (s * 0.3, -1.4, H), (s * 0.3, -1.33, H + 0.6), (s * 0.4, -1.33, H + 0.72)], 0.035, "D13.0", 7)
    for i in range(6):
        t = (i + 0.6) / 6.2
        n.kutu((0, -2.15 + 0.75 * t, H * t), (0.6, 0.15, 0.05), "D3.4", pah=0.012)
    Y0, Y1 = -0.42, 2.15                                                # kayma oluğu
    P = [(0, Y0 - 0.05, H + 0.02), (0, Y0 + 0.15, H + 0.0)]
    for i in range(1, 12):
        t = i / 11
        y = Y0 + 0.15 + (Y1 - Y0 - 0.15) * t
        z = 0.28 + (H - 0.28) * (1 - t) ** 1.25 + 0.05 * math.sin(math.pi * t * 2) * (1 - t)
        P.append((0, y, z))
    P.append((0, Y1 + 0.35, 0.27))
    U = [(-0.33, 0.2), (-0.3, 0.23), (-0.265, 0.2), (-0.235, 0.05), (-0.16, 0.0), (0.16, 0.0), (0.235, 0.05), (0.265, 0.2), (0.3, 0.23), (0.33, 0.2), (0.28, 0.0), (0.18, -0.05), (-0.18, -0.05), (-0.28, 0.0)]
    n.boru(P, 1.0, "D13.2", kesit=U, yukari=(0, 0, 1))
    for y in (0.95, 2.1):                                               # oluğun altına yaslanan travers ve iki ayağı (Oturum 46)
        z = next(a[2] + (b[2] - a[2]) * (y - a[1]) / (b[1] - a[1]) for a, b in zip(P, P[1:]) if a[1] <= y <= b[1]) - 0.05
        n.kutu((0, y, z - 0.015), (0.74, 0.055, 0.07), "D13.4", pah=0.01)
        for s in (-1, 1):
            n.boru([(s * 0.32, y, z), (s * 0.36, y, -0.05)], 0.032, "D13.4", 6)
    n.c_kutu((0, -0.9, H), (1.1, 1.05, 0.15))
    n.c_kutu((0, -0.9, 1.4), (1.0, 0.95, 2.8))
    n.c_kabuk([(x, y, z) for x in (-0.33, 0.33) for y, z in ((Y0, H + 0.2), (Y0, H - 0.1), (1.0, 0.85), (1.0, 0.5), (Y1 + 0.35, 0.45), (Y1 + 0.35, 0.2))])
    n.c_kabuk([(x, y, z) for x in (-0.34, 0.34) for y, z in ((-2.2, 0), (-2.0, 0), (-1.45, H), (-1.35, H))])
    n.bitir("Park", [((0.9, 0.9, 0.45), 1.1), ((-0.9, -1, 0.5), 1.1), ((1, 0.15, 0.1), 1.1)], True)


# ---------------------------------------------------------------- Villa bahçesi: havuz ve kulübe
@model
def Havuz01():
    """6 x 3,6 m, yerden 45 cm yüksek bahçe havuzu. Su ayrı parça (Su); Unity'de su materyali alır."""
    n = Nesne("Havuz01", 63)
    g = n.rng
    X, Y, r, h = 2.7, 1.5, 0.9, 0.44

    def cev(p, k=5):                                                    # köşeleri yuvarlak dikdörtgen; p dışa pay
        P = []
        for cx, cy, a0 in ((X - r, Y - r, 0), (-X + r, Y - r, 90), (-X + r, -Y + r, 180), (X - r, -Y + r, 270)):
            for i in range(k + 1):
                a = math.radians(a0 + 90 * i / k)
                P.append((cx + math.cos(a) * (r + p), cy + math.sin(a) * (r + p)))
        return P
    A, B_, C = cev(0.42), cev(0.0), cev(0.36)
    m = len(A)
    for i in range(m):                                                   # dış yüz, kapak taşları, iç çini
        j = (i + 1) % m
        a, b = Vector((*C[i], 0)), Vector((*C[j], 0))
        L = (b - a).length
        yon = math.degrees(math.atan2(b.y - a.y, b.x - a.x))
        n.ag([(*C[i], -0.3), (*C[j], -0.3), (*C[j], h), (*C[i], h)], [(0, 1, 2, 3)], "D6.7", kapali=False)
        with n.yer(b, (0, 0, yon + 180)):
            n.tas_duvar(0, L, 0, h, 0, ["D6.8", "D6.9", "D6.7"], (0.42 if L > 0.6 else L, 0.22), 0.03, 0.025, i + 2, None, 0.02)
        q = max(1, round(L / 0.62))
        for k in range(q):
            t0, t1 = k / q, (k + 1) / q
            o0, o1 = Vector((*A[i], 0)).lerp(Vector((*A[j], 0)), t0), Vector((*A[i], 0)).lerp(Vector((*A[j], 0)), t1)
            i0, i1 = Vector((*B_[i], 0)).lerp(Vector((*B_[j], 0)), t0), Vector((*B_[i], 0)).lerp(Vector((*B_[j], 0)), t1)
            e = (o1 - o0).normalized() * 0.007
            R4 = [i0 - (o0 - i0) * 0.08 + e, o0 + e, o1 - e, i1 - (o1 - i1) * 0.08 - e]
            R4u = [v + ((R4[0] + R4[2]) / 2 - v) * 0.05 for v in R4]
            n.ag([(v.x, v.y, h) for v in R4] + [(v.x, v.y, h + 0.055) for v in R4] + [(v.x, v.y, h + 0.075) for v in R4u],
                 [(0, 1, 2, 3)[::-1]] + [(s, (s + 1) % 4, (s + 1) % 4 + 4, s + 4) for s in range(4)] + [(s + 4, (s + 1) % 4 + 4, (s + 1) % 4 + 8, s + 8) for s in range(4)] + [(8, 9, 10, 11)], g.choice(["D6.9", "D6.10", "D6.10"]))
        for s, (z0, z1) in enumerate(((0.02, 0.2), (0.2, h + 0.01))):
            n.ag([(*B_[i], z0), (*B_[j], z0), (*B_[j], z1), (*B_[i], z1)], [(3, 2, 1, 0)], ["D9.12", "D9.2" if i % 2 else "D9.4"][s], kapali=False)
    n.ag([(*p, 0.03) for p in B_], [tuple(range(m))], "D9.13", kapali=False)
    for s in (-1, 1):                                                    # nikel merdiven
        n.boru([(X + 0.34, s * 0.22, h + 0.06), (X + 0.3, s * 0.22, h + 0.5), (X + 0.12, s * 0.22, h + 0.62), (X - 0.08, s * 0.22, h + 0.5), (X - 0.1, s * 0.22, 0.05)], 0.026, "D11.5", 7)
    for z in (0.15, 0.3):
        n.kutu((X - 0.1, 0, z), (0.1, 0.44, 0.03), "D11.5", pah=0.008)
    for i in range(2):                                                    # çıkış basamağı
        n.kutu((X + 0.62 + (1 - i) * 0.28, 0, 0.11 + i * 0.07), (0.3 if i == 0 else 0.36, 1.1, 0.3 if i == 0 else 0.3), ["D6.9", "D6.8"][i], pah=0.025)
    with n.yer((-0.9, 0.35, 0.36)):                                      # yüzen simit
        n.torna([(0.24, 0.0), (0.33, -0.08), (0.44, 0.0), (0.4, 0.09), (0.33, 0.12), (0.26, 0.08), (0.24, 0)], "D13.1", 20, acik=True)
        for k in range(5):
            with n.yer((0, 0, 0), (0, 0, k * 72)):
                yay_tas(n, 0.265, 0.425, 0, 26, 0.05, 0.128, "D13.7", k=3, pay=0)
    for (x, y) in ((-X - 0.18, Y + 0.18), ):
        pass
    n.parca("Su", (0, 0, 0.36))
    ic = cev(-0.002)
    n.ag([(*p, 0.36) for p in ic] + [(p[0] * 0.55, p[1] * 0.5, 0.36) for p in ic] + [(0, 0, 0.36)],
         [(i, (i + 1) % m, (i + 1) % m + m, i + m) for i in range(m)] + [(i + m, (i + 1) % m + m, 2 * m) for i in range(m)], "D9.13", kapali=False)
    n.govde()
    n.c_kutu((0, 0, 0.1), (2 * X + 0.7, 2 * Y + 0.7, 0.5))
    for s in (-1, 1):
        n.c_kutu((0, s * (Y + 0.2), 0.25), (2 * X + 0.8, 0.44, 0.54))
        n.c_kutu((s * (X + 0.2), 0, 0.25), (0.44, 2 * Y + 0.8, 0.54))
    n.bitir("Park", [((0.9, 1, 0.75), 1.1), ((-0.9, -1, 0.9), 1.1), ((1, 0.5, 0.2), 1.1)], True)


@model
def BahceKulubesi01():
    """3 x 2,4 m ahşap bahçe kulübesi: tahta duvar, kiremitli beşik çatı, çapraz kapı, çiçeklikli pencere, aletler."""
    n = Nesne("BahceKulubesi01", 64)
    g = n.rng
    W, D, H = 3.0, 2.4, 2.05
    for x in (-1.2, 0, 1.2):
        for y in (-0.95, 0.95):
            blok(n, (x, y, -0.02), (0.42, 0.42, 0.4), TAS, at="z- z+")
    blok(n, (0, 0, 0.23), (W + 0.12, D + 0.12, 0.14), "D3.2")
    z0 = 0.3
    blok(n, (0, 0, z0 + H / 2), (W - 0.1, D - 0.1, H), "D3.1", at="z- z+")
    eg = 0.72
    KAP, PEN = (-0.62, 1.0, 1.82), (0.72, 0.85, 0.7, 0.75)              # kapı (x, w, h), pencere (x, z, w, h)
    for q, (p, r, w) in enumerate((((0, D / 2), 0, W), ((W / 2, 0), -90, D), ((0, -D / 2), 180, W), ((-W / 2, 0), 90, D))):
        with n.yer((*p, z0), (0, 0, r)):                                  # dikey tahtalar
            m = round(w / 0.28)
            for i in range(m):
                x = -w / 2 + (i + 0.5) * w / m
                par = [(0.0, H)]
                if q == 0 and abs(x - KAP[0]) < KAP[1] / 2 + 0.02:
                    par = [(KAP[2], H)]
                if q == 0 and abs(x - PEN[0]) < PEN[2] / 2 + 0.02:
                    par = [(0.0, PEN[1]), (PEN[1] + PEN[3], H)]
                for (u, v) in par:
                    blok(n, (x, -0.015 + g.uniform(-0.006, 0.006), (u + v) / 2), (w / m - 0.012, 0.05, v - u), ["D9.7", "D9.8", "D9.7", "D9.6"], at="y- z- z+")
        with n.yer((*((W / 2, D / 2), (W / 2, -D / 2), (-W / 2, -D / 2), (-W / 2, D / 2))[q], z0 + H / 2)):
            blok(n, (0, 0, 0), (0.15, 0.15, H), "D7.5", at="z- z+")
    for s in (-1, 1):                                                     # alın duvarları (mahya X boyunca)
        with n.yer((s * W / 2, 0, z0 + H), (0, 0, -90 * s)):
            m = 10
            for i in range(m):
                y0, y1 = -D / 2 + i * D / m, -D / 2 + (i + 1) * D / m
                h0, h1 = (D / 2 - abs(y0)) * eg, (D / 2 - abs(y1)) * eg
                Q = [(y0, 0.01, -0.02), (y1, 0.01, -0.02)] + ([(y1, 0.01, h1)] if h1 > 1e-3 else []) + ([(y0, 0.01, h0)] if h0 > 1e-3 else [])
                yuz(n, Q, g.choice(["D9.7", "D9.8", "D9.6"]), (0, 1, 0))
            n.torna([(0.19, 0), (0.19, 0.05), (0.13, 0.06)], "D7.5", 7, (0, 0, D * 0.15), (-90, 0, 0), acik=True)
            n.torna([(0.14, 0.02), (0, 0.02)], "D11.13", 7, (0, 0, D * 0.15), (-90, 0, 0), acik=True)
            blok(n, (0, 0.03, D * 0.15), (0.3, 0.03, 0.03), "D7.5", at="y- x- x+")
            blok(n, (0, 0.03, D * 0.15), (0.03, 0.03, 0.3), "D7.5", at="y- z- z+")
    sx, sy = W / 2 + 0.28, D / 2 + 0.32
    zs, zt = z0 + H - 0.32 * eg + 0.03, z0 + H + D / 2 * eg + 0.03
    KR = ["D8.1", "D8.2", "D8.3", "D8.4"]
    n.kiremit((sx, sy, zs), (-sx, sy, zs), (-sx, 0, zt), (sx, 0, zt), 5, 0.7, KR, 0.05)
    n.kiremit((-sx, -sy, zs), (sx, -sy, zs), (sx, 0, zt), (-sx, 0, zt), 5, 0.7, KR, 0.05)
    for s in (-1, 1):
        n.ag([(sx, s * sy, zs - 0.01), (-sx, s * sy, zs - 0.01), (-sx, 0, zt - 0.01), (sx, 0, zt - 0.01)], [(3, 2, 1, 0) if s > 0 else (0, 1, 2, 3)], "D3.3", kapali=False)
        for t in (-1, 1):
            n.boru([(t * (sx - 0.02), s * (sy + 0.02), zs - 0.02), (t * (sx - 0.02), 0, zt - 0.02)], 1.0, "D7.5", kesit=[(-0.03, -0.1), (0.03, -0.1), (0.03, 0.05), (-0.03, 0.05)], yukari=(0, 0, 1))
        blok(n, (0, s * sy, zs - 0.03), (2 * sx, 0.04, 0.1), "D7.5", at="x- x+")
    n.mahya([(-sx, 0, zt + 0.03), (sx, 0, zt + 0.03)], 0.1, "D8.1", 0.9)
    with n.yer((0, D / 2, z0)):                                          # kapı ve pencere
        x, w, h = KAP
        blok(n, (x, 0.0, h / 2), (w, 0.06, h), "D3.4", at="y- z-")
        for i in range(5):
            blok(n, (x - w / 2 + (i + 0.5) * w / 5, 0.035, h / 2), (w / 5 - 0.012, 0.03, h - 0.03), AHSAP, at="y- z- z+")
        for zz in (0.2, h - 0.2):
            blok(n, (x, 0.062, zz), (w - 0.06, 0.03, 0.14), "D3.5", at="y-")
        n.boru([(x - w / 2 + 0.08, 0.062, 0.28), (x + w / 2 - 0.08, 0.062, h - 0.28)], 1.0, "D3.5", kesit=[(-0.06, -0.014), (0.06, -0.014), (0.06, 0.014), (-0.06, 0.014)], yukari=(0, 1, 0))
        for s in (-1, 1):
            blok(n, (x + s * (w / 2 + 0.05), 0.03, h / 2), (0.1, 0.1, h + 0.1), "D7.5", at="y- z-")
        blok(n, (x, 0.03, h + 0.06), (w + 0.24, 0.12, 0.12), "D7.5", at="y-")
        n.boru([(x + 0.36, 0.07, 0.85), (x + 0.36, 0.13, 0.87), (x + 0.36, 0.13, 1.03), (x + 0.36, 0.07, 1.05)], 0.016, "D11.2", 3, kapak=False)
        for zz in (0.2, h - 0.2):
            blok(n, (x - w / 2 + 0.14, 0.082, zz), (0.28, 0.012, 0.05), "D11.1", at="y-")
        x, z, w, h = PEN
        yuz(n, [(x - w / 2, -0.03, z), (x + w / 2, -0.03, z), (x + w / 2, -0.03, z + h), (x - w / 2, -0.03, z + h)], "D11.13", (0, 1, 0))
        for s in (-1, 1):
            blok(n, (x + s * (w / 2 + 0.03), 0.02, z + h / 2), (0.08, 0.1, h + 0.12), "D7.5", at="y-")
            blok(n, (x, 0.02, z + h / 2 + s * (h / 2 + 0.03)), (w + 0.14, 0.1, 0.08), "D7.5", at="y-")
        blok(n, (x, -0.005, z + h / 2), (0.04, 0.04, h), "D7.5", at="y- z- z+")
        blok(n, (x, -0.005, z + h / 2), (w, 0.04, 0.04), "D7.5", at="y- x- x+")
        blok(n, (x, 0.16, z - 0.13), (w + 0.14, 0.22, 0.17), "D8.12", at="z+")
        yuz(n, [(x - w / 2 - 0.07, 0.05, z - 0.045), (x + w / 2 + 0.07, 0.05, z - 0.045), (x + w / 2 + 0.07, 0.27, z - 0.045), (x - w / 2 - 0.07, 0.27, z - 0.045)], "D4.0", (0, 0, 1))
        for i in range(5):
            xx = x - w / 2 + (i + 0.5) * w / 5
            for a in (20, 140, 260):
                a = math.radians(a + i * 40)
                uc_yaprak(n, (xx, 0.16, z - 0.05), (math.cos(a), math.sin(a), 1.2), 0.21, 0.12, g.choice(YAPRAK))
            u = (xx, 0.19, z + 0.1 + 0.04 * (i % 2))
            n.boru([(xx, 0.16, z - 0.05), u], 0.008, "D1.2", 3, kapak=False)
            gonca(n, u, 0.08, ["D12.2", "D12.0", "D12.5"][i % 3], (0, 0.6, 1))
    blok(n, (KAP[0], D / 2 + 0.28, 0.08), (1.1, 0.5, 0.2), "D6.8", at="z-")
    # yaslanmış kürek ve tırmık, saksılar
    with n.yer((W / 2 + 0.03, 0.35, 0), (0, 0, -90)):
        n.boru([(0.0, 0.34, 0.28), (0.0, 0.07, 1.45)], 0.02, "D3.5", 3)
        n.boru([(-0.07, 0.065, 1.47), (0.07, 0.065, 1.47)], 0.02, "D3.3", 3)
        n.ag([(-0.1, 0.35, 0.3), (0.1, 0.35, 0.3), (0.1, 0.40, 0.08), (0, 0.42, 0.0), (-0.1, 0.40, 0.08), (-0.1, 0.33, 0.3), (0.1, 0.33, 0.3), (0.1, 0.38, 0.08), (0, 0.40, 0.0), (-0.1, 0.38, 0.08)],
             [(0, 1, 2, 3, 4), (9, 8, 7, 6, 5)] + [(i, (i + 1) % 5, (i + 1) % 5 + 5, i + 5) for i in range(5)], "D11.3")
        n.boru([(0.42, 0.36, 0.05), (0.46, 0.07, 1.6)], 0.018, "D3.4", 3)
        blok(n, (0.42, 0.36, 0.05), (0.4, 0.035, 0.03), "D11.2")
        for i in range(5):
            blok(n, (0.42 - 0.18 + i * 0.09, 0.4, 0.035), (0.016, 0.09, 0.014), "D11.2", at="y- z- z+")
    for (x, y, o, r) in ((1.28, D / 2 + 0.3, 1.0, "D12.3"), (1.0, D / 2 + 0.52, 0.72, "D12.0")):
        with n.yer((x, y, 0), (0, 0, 0), o):
            n.torna([(0.12, 0), (0.18, 0.2), (0.2, 0.27), (0.15, 0.25), (0, 0.24)], ["D8.12", "D8.13", "D8.13", "D4.0"], 6, acik=True)
            for i in range(9):
                a = i * 2.4
                uc_yaprak(n, (0, 0, 0.23), (math.cos(a), math.sin(a), 1.3), 0.3, 0.15, g.choice(YAPRAK))
            for i in range(5):
                a = i * 1.26
                uc = (math.cos(a) * 0.13, math.sin(a) * 0.13, 0.4 + 0.02 * (i % 2))
                gonca(n, uc, 0.085, r, (math.cos(a) * 0.5, math.sin(a) * 0.5, 1))
    n.c_kutu((0, 0, (z0 + H) / 2), (W + 0.1, D + 0.1, z0 + H))
    n.c_kabuk([(a * sx, b * sy, zs) for a in (-1, 1) for b in (-1, 1)] + [(a * sx, 0, zt + 0.1) for a in (-1, 1)])
    n.bitir("Park", [((0.7, 1, 0.45), 1.1), ((1, -0.9, 0.5), 1.1), ((0.05, 1, 0.1), 1.1)], True)


# ---------------------------------------------------------------- Rookstone harabeleri
KALE = ["D6.2", "D6.3", "D6.4", "D6.8"]


def kale_duvari(n, x0, x1, ust, kal=0.9, bosluk=None, tohum=1, h=0.46, boy=0.95, y=0.0, sus=True):
    """Gerçek bloklarla örülmüş, üstü kırık kalın duvar. ust(x): o noktadaki yükseklik."""
    g = random.Random(tohum)
    sat = 20
    alt = None                                                          # alt sıradaki dolu aralıklar: desteksiz taş konmaz
    for s in range(-1, sat):
        z0 = s * h
        dolu = []
        x = x0 - (boy * 0.5 if s % 2 else 0)
        while x < x1:
            w = boy * g.uniform(0.8, 1.2)
            a, b = max(x, x0), min(x + w, x1)
            x += w
            c = (a + b) / 2
            if bosluk and bosluk(c, z0 + h / 2, b - a, h):
                if z0 + h * 0.6 < ust(c):
                    dolu.append((a, b))
                continue
            if b - a < 0.2 or z0 + h * 0.6 > ust(c):
                continue
            if alt is not None and sum(max(0, min(b, q) - max(a, p)) for p, q in alt) < (b - a) * 0.62:
                continue
            dolu.append((a, b))
            en_ust = z0 + h * 1.6 > ust(c)
            n.kutu((c, y + g.uniform(-0.025, 0.025), z0 + h / 2), (b - a - 0.025, kal * g.uniform(0.94, 1.05), h - 0.025), KALE if s > 0 else ["D6.1", "D6.2", "D6.3"],
                   (g.uniform(-3, 3), g.uniform(-3, 3), g.uniform(-5, 5)) if en_ust else (0, 0, 0), pah=0.05)
            if sus and en_ust and g.random() < 0.3:
                yosun(n, (c, y, z0 + h - 0.01), 0.3)
        alt = dolu


def yosun(n, c, r):
    n.kure(c, r, ["D0.0", "D0.1", "D1.0"], 1, (1.1, 0.9, 0.22), bozul=0.25)


def moloz(n, adet, r0, r1, tohum, aci=(0, 6.28), boy=(0.3, 0.75), merkez=(0, 0)):
    g = random.Random(tohum)
    for k in range(adet):
        a, r = g.uniform(*aci), g.uniform(r0, r1)
        s = g.uniform(*boy)
        n.kutu((merkez[0] + math.cos(a) * r, merkez[1] + math.sin(a) * r, s * 0.2), (s * 1.25, s * 0.85, s * 0.62), KALE, (g.uniform(-22, 22), g.uniform(-22, 22), g.uniform(0, 180)), pah=0.05)


@model
def YikikDuvar01():
    """Yıkık sur parçası, 6 m; ortasında sağlam kalmış kemerli pencere."""
    n = Nesne("YikikDuvar01", 71)
    g = n.rng
    R_, zc, zp = 0.62, 1.95, 0.95

    def bos(c, z, w, h):
        for q in (c - w / 2 + 0.05, c, c + w / 2 - 0.05):
            if abs(q) < R_ + 0.3 and zp - 0.1 < z < zc or math.hypot(q, max(0, z - zc)) < R_ + 0.4 and z >= zc:
                return True
        return False
    kale_duvari(n, -3, 3, lambda x: 3.25 - 0.42 * (x + 0.4) ** 2 * (1 if x > 0 else 0.5) + 0.35 * math.sin(x * 5), bosluk=bos, tohum=4)
    for s in (-1, 1):                                                   # pencere sövesi ve kemeri
        for j in range(3):
            n.kutu((s * (R_ + 0.17 + 0.05 * (j % 2)), 0, zp + 0.17 + j * 0.34), (0.36 + 0.1 * (j % 2), 1.0, 0.33), "D6.8", pah=0.04)
    n.kutu((0, 0.02, zp - 0.1), (1.9, 1.12, 0.2), "D6.9", pah=0.04)
    for i in range(9):
        a0, a1 = math.pi * (i + 0.04) / 9, math.pi * (i + 0.96) / 9
        kk = R_ + (0.42 if i != 4 else 0.54)
        Q = [(-math.cos(a) * d, yy, zc + math.sin(a) * d) for yy in (-0.51, 0.51) for a, d in ((a0, R_), (a1, R_), (a1, kk), (a0, kk))]
        n.ag(Q, [(0, 1, 2, 3), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)], g.choice(["D6.8", "D6.9", "D6.7"]))
    moloz(n, 12, 0.5, 1.6, 8, (0.2, 2.9), merkez=(1.6, 0.5))
    moloz(n, 7, 0.4, 1.4, 9, (3.4, 6.0), merkez=(-1.4, -0.5))
    for _ in range(14):
        ot(n, (g.uniform(-3, 3), g.choice([-1, 1]) * g.uniform(0.5, 1.0), 0), 0.34, 5)
    n.c_kabuk([(x, y, z) for y in (-0.5, 0.5) for x, z in ((-3, 0), (-R_, 0), (-3, 1.0), (-R_, 3.2))])
    n.c_kabuk([(x, y, z) for y in (-0.5, 0.5) for x, z in ((3, 0), (R_, 0), (2.4, 1.2), (R_, 3.2))])
    n.c_kutu((0, 0, zp / 2), (1.4, 1.0, zp))
    n.c_kutu((0, 0, 3.05), (1.5, 1.0, 0.7))
    n.bitir("Harabe", [((0.6, 1, 0.45), 1.1), ((-0.8, -1, 0.5), 1.1), ((0.1, 1, 0.1), 1.1)], True)


@model
def YikikKose01():
    """Yıkık burç köşesi: iki duvar, devrilmiş sütun, mazgal dişleri."""
    n = Nesne("YikikKose01", 72)
    g = n.rng
    kale_duvari(n, -0.45, 3.4, lambda x: 4.1 - 0.95 * max(0, x) + 0.3 * math.sin(x * 4), tohum=5)
    with n.yer((0, 0, 0), (0, 0, 90)):
        kale_duvari(n, 0.5, 4.0, lambda x: 4.1 - 0.16 * x ** 2 - 0.3 * math.sin(x * 3), tohum=6)
    for x, y in ((-0.02, 0.0), (0.02, 1.35)):                          # kalan mazgal dişleri
        n.kutu((x, y, 4.3 if y == 0 else 3.95), (0.86, 0.86, 0.7), "D6.4", pah=0.06)
    with n.yer((2.4, 2.5, 0.42), (0, 0, 35)):                          # devrik sütun
        for k, (a, b, e) in enumerate(((-1.6, -0.5, 0), (-0.46, 0.6, 0.03), (0.75, 1.35, 0.1))):
            n.torna([(0.42, a), (0.44, a + 0.05), (0.43 - 0.02 * k, b - 0.05), (0.41 - 0.02 * k, b)], ["D6.8", "D6.9", "D6.8"], 14, (0, e, -0.02 * k), (0, 90, e * 60))
        n.kutu((-1.78, 0, 0.0), (0.3, 1.1, 1.1), "D6.9", (0, 0, 4), pah=0.05)
    moloz(n, 16, 0.6, 2.2, 12, (0.1, 1.5), merkez=(0.9, 0.9))
    moloz(n, 5, 0.3, 0.9, 13, merkez=(3.4, 0.4))
    for _ in range(16):
        ot(n, (g.uniform(0.5, 3.6), g.uniform(0.6, 3.6), 0), 0.34, 5)
    n.c_kabuk([(x, y, z) for y in (-0.48, 0.48) for x, z in ((-0.48, 0), (3.4, 0), (3.4, 0.9), (-0.48, 4.1))])
    n.c_kabuk([(x, y, z) for x in (-0.48, 0.48) for y, z in ((0.4, 0), (4, 0), (4, 1.7), (0.4, 4.1))])
    n.c_kutu((2.4, 2.5, 0.42), (3.3, 0.85, 0.85), (0, 0, 35))
    n.bitir("Harabe", [((0.8, 1, 0.55), 1.1), ((-1, -0.8, 0.5), 1.1), ((1, 0.5, 0.15), 1.1)], True)


@model
def TasObegi01():
    """Surdan dökülmüş iri taş öbeği; üstüne konulur."""
    n = Nesne("TasObegi01", 73)
    g = n.rng
    for k, (x, y, z, w, d, h, don) in enumerate(((0, 0, 0.35, 1.5, 1.2, 0.8, (4, -3, 12)), (1.15, 0.35, 0.28, 1.1, 0.9, 0.62, (-8, 10, 48)), (-1.1, 0.4, 0.3, 1.2, 0.9, 0.66, (6, 8, -25)),
                                               (0.2, 0.95, 0.24, 1.0, 0.75, 0.55, (-10, 4, 80)), (0.15, 0.1, 0.98, 1.1, 0.85, 0.55, (-5, 6, -18)), (-0.5, -0.95, 0.25, 1.1, 0.8, 0.55, (9, -6, 10)),
                                               (0.9, -0.75, 0.22, 0.85, 0.7, 0.5, (-6, -9, 60)), (0.05, 0.02, 1.45, 0.8, 0.65, 0.42, (4, -6, 33)))):
        n.kutu((x, y, z), (w, d, h), KALE, don, pah=0.09)
    n.torna([(0.36, 0), (0.38, 0.06), (0.37, 0.75), (0.35, 0.8)], ["D6.8", "D6.9", "D6.8"], 14, (-1.9, -0.5, 0.33), (84, 0, 60))
    moloz(n, 12, 1.5, 2.3, 21, boy=(0.2, 0.42))
    for p, r in (((0.1, 0.1, 1.24), 0.3), ((-1.1, 0.4, 0.64), 0.35), ((1.1, 0.35, 0.6), 0.28)):
        yosun(n, p, r)
    for _ in range(12):
        a = g.uniform(0, 6.28)
        ot(n, (math.cos(a) * 1.7, math.sin(a) * 1.5, 0), 0.36, 5)
    n.c_kutu((0, 0, 0.6), (1.5, 1.3, 1.25))
    n.c_kutu((0, 0.1, 0.3), (3.2, 2.2, 0.6))
    n.bitir("Harabe", [((0.8, 1, 0.6), 1.1), ((-0.9, -1, 0.7), 1.1), ((0.3, 1, 0.15), 1.1)], True)


@model
def EskiTop01():
    """Paslı kale topu, ahşap dört tekerlekli kundağı ve gülle yığını. Namlu +Y'ye bakar."""
    n = Nesne("EskiTop01", 74)
    with n.yer((0, 0.05, 0.92), (-84, 0, 0)):
        n.torna([(0, -1.12), (0.07, -1.1), (0.09, -1.04), (0.05, -0.98), (0.07, -0.95), (0.27, -0.9), (0.3, -0.84), (0.3, -0.76), (0.275, -0.74), (0.265, -0.2), (0.3, -0.18), (0.3, -0.1), (0.25, -0.08), (0.2, 0.95),
                 (0.235, 0.97), (0.235, 1.03), (0.2, 1.05), (0.21, 1.2), (0.26, 1.28), (0.26, 1.36), (0.22, 1.4), (0.13, 1.4), (0.12, 0.9), (0, 0.9)],
                ["D11.1"] * 5 + ["D11.2", "D11.2", "D11.1", "D11.1", "D11.1", "D11.2", "D11.1", "D11.1", "D11.2", "D11.2", "D11.1", "D11.1", "D11.2", "D11.2", "D11.2", "D11.12", "D11.0", "D11.0"], 18, acik=True)
        n.silindir((-0.44, 0, 0.0), (0.44, 0, 0.0), 0.075, "D11.2", 10)
    for s in (-1, 1):                                                    # kundak yanakları: basamaklı
        P = [(-1.15, 0.24), (0.62, 0.24), (0.62, 0.8), (0.14, 0.86), (0.1, 0.8), (-0.02, 0.8), (-0.06, 0.86), (-0.22, 0.84), (-0.22, 0.7), (-0.55, 0.7), (-0.55, 0.54), (-0.88, 0.54), (-0.88, 0.4), (-1.15, 0.4)]
        n.prizma(P, 0.14, "D3.3", 'x', (s * 0.36, 0, 0), pah=0.02)
        n.kutu((s * 0.36, 0.04, 0.885), (0.16, 0.34, 0.04), "D11.2", pah=0.01)
        for y in (-0.85, 0.36):
            n.torna([(0.23, -0.07), (0.25, -0.05), (0.25, 0.05), (0.23, 0.07)], ["D3.2", "D11.1", "D3.2"], 14, (s * 0.56, y, 0.25), (0, 90, 0))
            n.torna([(0.09, 0), (0.08, 0.05), (0, 0.06)], "D11.2", 10, (s * 0.63, y, 0.25), (0, 90 * s, 0))
        for y, z in ((0.42, 0.62), (-0.35, 0.45), (-1.0, 0.32)):
            n.kure((s * 0.435, y, z), 0.03, "D11.2", 1)
    for y in (-0.85, 0.36):
        n.silindir((-0.5, y, 0.25), (0.5, y, 0.25), 0.07, "D3.2", 8)
    n.kutu((0, -0.3, 0.32), (0.6, 1.5, 0.1), "D3.4", pah=0.015)
    n.prizma([(-0.95, 0.4), (-0.5, 0.4), (-0.95, 0.6)], 0.22, "D3.5", 'x', pah=0.01)
    for (x, y, z) in ((1.05, 0.2, 0.12), (1.29, 0.2, 0.12), (1.53, 0.2, 0.12), (1.17, 0.41, 0.12), (1.41, 0.41, 0.12), (1.29, 0.62, 0.12), (1.17, 0.27, 0.31), (1.41, 0.27, 0.31), (1.29, 0.48, 0.31), (1.29, 0.34, 0.5)):
        n.kure((x, y, z), 0.122, ["D11.1", "D11.0", "D11.12"], 2)
    n.boru([(-0.43, 0.62, 0.45), (-0.62, 0.75, 0.2), (-0.85, 0.72, 0.03), (-1.1, 0.5, 0.03), (-0.95, 0.2, 0.03), (-1.2, -0.1, 0.03)], 0.026, "D5.6", 6)
    n.kutu((0, -0.1, -0.02), (1.5, 2.4, 0.08), TAS, pah=0.02)
    for p in ((-0.8, 0.9, 0), (0.85, -1.1, 0), (-0.75, -1.2, 0), (1.5, 0.75, 0)):
        ot(n, p, 0.3, 7)
    n.c_kutu((0, -0.2, 0.45), (1.2, 1.9, 0.9))
    n.c_kutu((0, 0.2, 1.0), (0.55, 2.5, 0.5))
    n.c_kabuk([(1.29 + a * 0.36, 0.4 + b * 0.32, 0) for a in (-1, 1) for b in (-1, 1)] + [(1.29, 0.36, 0.6)])
    n.bitir("Harabe", [((0.8, 1, 0.5), 1.1), ((-0.9, -1, 0.6), 1.1), ((1, 0.2, 0.15), 1.1)], True)


# ---------------------------------------------------------------- Konma adacıkları
@model
def AdacikFeneri01():
    """4,6 m küçük taş fener; lamba gövdesi ayrı renk bölgesidir, gece Unity'de yanıp söner. Balkonuna konulur."""
    n = Nesne("AdacikFeneri01", 81)
    g = n.rng
    for i in range(9):
        a = i * 0.7
        n.kaya((math.cos(a) * 1.15, math.sin(a) * 1.15, -0.25), (g.uniform(0.7, 1.05), g.uniform(0.6, 0.9), g.uniform(0.5, 0.75)), TAS, i + 3, bol=2)
    n.torna([(1.15, -0.2), (1.15, 0.32), (1.02, 0.38), (0.95, 0.4)], ["D6.3", "D6.4", "D6.4"], 14)
    rr = lambda z: 0.82 - 0.085 * (z - 0.4)
    for i, (a, b, c) in enumerate(((0.4, 1.15, "D7.5"), (1.15, 1.85, "D13.0"), (1.85, 2.55, "D7.5"), (2.55, 3.1, "D13.0"))):
        n.torna([(rr(a), a), (rr(b), b)], c, 14, acik=True)
    for k in range(16):                                                  # dökülmüş sıvanın altındaki taşlar
        a, z = g.uniform(0, 6.28), g.uniform(0.6, 2.9)
        if abs(math.sin(a / 2 - math.pi / 4)) < 0.28:
            continue
        with n.yer((math.cos(a) * rr(z) * 0.972, math.sin(a) * rr(z) * 0.972, z), (0, 0, math.degrees(a) - 90)):
            n.tas(0, 0, 0, 0.3, 0.17, 0.035, g.choice(["D6.4", "D6.8", "D6.9"]), 0.025)
    n.torna([(rr(3.1), 3.05), (0.78, 3.2), (0.82, 3.26), (0.82, 3.34), (0.3, 3.34)], ["D7.4", "D7.4", "D7.5", "D6.4"], 14)
    for i in range(10):
        a = 2 * math.pi * i / 10
        n.boru([(math.cos(a) * 0.75, math.sin(a) * 0.75, 3.32), (math.cos(a) * 0.75, math.sin(a) * 0.75, 3.72)], 0.018, "D11.2", 5)
    for z in (3.53, 3.72):
        n.boru([(math.cos(a) * 0.75, math.sin(a) * 0.75, z) for a in [2 * math.pi * i / 20 for i in range(20)]], 0.02, "D11.2", 5, kapali=True)
    n.torna([(0.42, 3.34), (0.42, 3.48), (0.36, 3.5)], "D11.2", 8)
    n.torna([(0.36, 3.5), (0.36, 3.98)], "D14.1", 8, acik=True)
    for i in range(8):
        a = 2 * math.pi * i / 8
        n.boru([(math.cos(a) * 0.365, math.sin(a) * 0.365, 3.48), (math.cos(a) * 0.365, math.sin(a) * 0.365, 4.0)], 0.024, "D11.1", 4)
    n.torna([(0.5, 3.97), (0.52, 4.02), (0.36, 4.22), (0.12, 4.36), (0.1, 4.42), (0.13, 4.48), (0.08, 4.56), (0, 4.58)], ["D13.0", "D13.0", "D8.1", "D13.0", "D11.10", "D11.10", "D11.10"], 10)
    with n.yer((0, rr(1.0) - 0.03, 0.4)):                              # kapı, basamak, pencereler
        n.kutu((0, 0.02, 0.5), (0.5, 0.12, 1.0), "D3.3", pah=0.01)
        for i in range(3):
            n.kutu((-0.16 + i * 0.16, 0.085, 0.5), (0.15, 0.03, 0.96), AHSAP, pah=0.006)
        for s in (-1, 1):
            n.kutu((s * 0.3, 0.04, 0.5), (0.12, 0.2, 1.06), "D6.4", pah=0.02)
        n.kutu((0, 0.04, 1.08), (0.78, 0.22, 0.14), "D6.4", pah=0.025)
        n.kure((0.15, 0.12, 0.5), 0.025, "D11.10", 1)
        n.kutu((0, 0.3, -0.06), (0.8, 0.5, 0.14), "D6.4", pah=0.03)
        n.kutu((0, 0.52, -0.2), (0.95, 0.45, 0.16), "D6.3", pah=0.03)
    for a, z in ((90, 2.25), (-30, 1.6), (210, 2.3)):
        b = math.radians(a)
        with n.yer((math.cos(b) * rr(z) * 0.965, math.sin(b) * rr(z) * 0.965, z), (0, 0, a - 90)):
            n.kutu((0, 0, 0), (0.34, 0.1, 0.46), "D7.5" if z < 2 else "D6.10", pah=0.02)
            n.kutu((0, 0.03, 0), (0.2, 0.08, 0.32), "D11.13")
            n.kutu((0, 0.06, 0), (0.025, 0.04, 0.32), "D7.5")
    silindir_c(n, 1.15, -0.2, 0.4)
    silindir_c(n, 0.75, 0.3, 3.1)
    silindir_c(n, 0.82, 3.05, 3.35)
    silindir_c(n, 0.45, 3.3, 4.4)
    n.bitir("Adacik", [((0.6, 1, 0.35), 1.1), ((-0.9, -1, 0.5), 1.1), ((0.1, 1, 0.08), 1.1)], True)


@model
def TasYigini01():
    """Dengede duran taş yığını (cairn), 1,9 m."""
    n = Nesne("TasYigini01", 82)
    g = n.rng
    z = -0.06
    for i, (w, d, h) in enumerate(((1.5, 1.25, 0.46), (1.15, 1.0, 0.38), (1.22, 0.85, 0.28), (0.82, 0.74, 0.34), (0.66, 0.5, 0.2), (0.46, 0.42, 0.26), (0.26, 0.22, 0.2))):
        n.kure((g.uniform(-0.05, 0.05), g.uniform(-0.05, 0.05), z + h / 2), 0.5, ["D6.2", "D6.8", "D6.3", "D6.9", "D6.4", "D6.7", "D6.10"][i], 2, (w, d, h), (g.uniform(-5, 5), g.uniform(-5, 5), g.uniform(0, 180)), bozul=0.12)
        z += h * 0.93
    for k in range(9):
        a = k * 0.72
        s = g.uniform(0.2, 0.4)
        n.kure((math.cos(a) * g.uniform(0.95, 1.25), math.sin(a) * g.uniform(0.9, 1.15), s * 0.15), s / 2, TAS, 1, (1.2, 0.9, 0.65), (0, 0, g.uniform(0, 180)), bozul=0.2)
    for a in (0.5, 2.2, 4.1, 5.4):
        ot(n, (math.cos(a) * 0.85, math.sin(a) * 0.8, 0), 0.3, 6)
    n.c_kabuk([(math.cos(a) * r, math.sin(a) * r * 0.85, zz) for a in [2 * math.pi * i / 8 for i in range(8)] for r, zz in ((0.75, 0), (0.72, 0.4), (0.5, 1.1), (0.2, z))])
    n.bitir("Adacik", [((0.6, 1, 0.45), 1.15), ((-0.9, -1, 0.6), 1.15), ((0.3, 1, 0.12), 1.15)], True)


# ---------------------------------------------------------------- Featherby kuş eşyaları
K4 = lambda a, b: [(-a, -b), (a, -b), (a, b), (-a, b)]


@model
def KusBank01():
    """Kuş boyu bank, 1,5 m; kavisli sırtlık, kıvrık kolluk. +Y'ye bakar."""
    n = Nesne("KusBank01", 91)
    for s in (-1, 1):
        x = s * 0.68
        n.boru([(x, 0.2, 0), (x, 0.17, 0.16), (x, 0.17, 0.31)], 1.0, "D3.4", kesit=K4(0.05, 0.05), yukari=(0, 1, 0))
        n.boru([(x, -0.26, 0), (x, -0.19, 0.18), (x, -0.2, 0.34), (x, -0.27, 0.56), (x, -0.31, 0.8)], 1.0, "D3.4", kesit=K4(0.05, 0.055), yukari=(0, 1, 0))
        n.kutu((x, -0.315, 0.82), (0.13, 0.13, 0.06), "D3.5", (12, 0, 0), pah=0.02)
        n.boru([(x, -0.24, 0.53), (x, 0.08, 0.55), (x, 0.24, 0.54), (x, 0.28, 0.48)], 1.0, "D3.5", kesit=K4(0.055, 0.028), yukari=(0, 0, 1))
        n.boru([(x, 0.15, 0.32), (x, 0.17, 0.53)], 0.036, "D3.4", 7)
        n.kutu((x, -0.02, 0.28), (0.07, 0.44, 0.07), "D3.3", pah=0.01)
        n.kutu((x, -0.02, 0.1), (0.05, 0.42, 0.05), "D3.3", pah=0.01)
    n.kutu((0, -0.02, 0.1), (1.34, 0.05, 0.05), "D3.3", pah=0.01)
    for i in range(4):
        n.kutu((0, 0.2 - i * 0.117, 0.335), (1.5, 0.108, 0.045), AHSAP, (0, 0, 0), pah=0.014)
    for k, z in enumerate((0.46, 0.58)):
        n.kutu((0, -0.215 - (z - 0.34) * 0.22, z), (1.3, 0.035, 0.085), ["D3.4", "D3.5"][k], (12, 0, 0), pah=0.012)
    P = [(-0.65, 0)] + [(0.65 * t, 0.1 + 0.1 * math.cos(t * math.pi / 2)) for t in [-1 + i * 0.2 for i in range(11)]] + [(0.65, 0)]
    n.prizma(P, 0.04, "D3.5", 'y', (0, -0.275, 0.655), (12, 0, 0), pah=0.012)
    n.c_kutu((0, 0, 0.18), (1.5, 0.5, 0.36))
    n.c_kutu((0, -0.26, 0.55), (1.5, 0.12, 0.6))
    n.bitir("Featherby", [((0.75, 1, 0.5), 1.15), ((-0.9, -1, 0.6), 1.15), ((0.1, 1, 0.12), 1.15)], True)


@model
def KusLamba01():
    """Kuş evi biçimli fenerli ahşap sokak lambası, 2,7 m. Işık kaynağı: (0,62, 0, 1,72)."""
    n = Nesne("KusLamba01", 92)
    blok(n, (0, 0, 0.06), (0.42, 0.42, 0.2), "D3.2", at="z-")
    blok8(n, [(sx * 0.16 * k, sy * 0.16 * k, z) for z, k in ((0.125, 1.0), (0.675, 0.86)) for sy in (-1, 1) for sx in (-1, 1)], "D3.3", at="z- z+")
    blok(n, (0, 0, 0.7), (0.36, 0.36, 0.09), "D3.5")
    n.boru([(0, 0, 0.72), (0.015, 0, 1.3), (0, 0, 1.8), (0, 0, 2.62)], [1.1, 1.0, 0.95, 1.0], "D3.4", kesit=K4(0.1, 0.1), yukari=(0, 1, 0), kapak=False)
    blok(n, (0, 0, 2.66), (0.25, 0.25, 0.1), "D3.5")
    n.boru([(-0.24, 0, 2.36), (0.1, 0, 2.39), (0.82, 0, 2.43)], 1.0, "D3.5", kesit=K4(0.055, 0.07), yukari=(0, 0, 1))
    n.boru([(0.05, 0, 1.88), (0.14, 0, 2.12), (0.34, 0, 2.4)], 1.0, "D3.4", kesit=K4(0.045, 0.045), yukari=(0, 1, 0), kapak=False)
    n.boru([(0.62, 0, 2.4), (0.62, 0, 2.13)], 0.016, "D11.2", 3, kapak=False)     # askı
    blok(n, (0.62, 0, 2.27), (0.075, 0.03, 0.1), "D11.2")
    with n.yer((0.62, 0, 1.5)):                                         # kuş evi fener
        blok(n, (0, 0, 0.02), (0.46, 0.46, 0.06), "D3.5")
        n.torna([(0.09, 0.05), (0.14, 0.2), (0.09, 0.345)], "D14.1", 6, acik=True)
        for s in (-1, 1):
            for t in (-1, 1):
                blok(n, (s * 0.17, t * 0.17, 0.2), (0.05, 0.05, 0.3), "D3.4", at="z- z+")
        blok(n, (0, 0, 0.385), (0.42, 0.42, 0.07), "D3.4")
        for s in (-1, 1):                                                # alın ve yuva deliği
            yuz(n, [(-0.2, s * 0.2, 0.41), (0.2, s * 0.2, 0.41), (0, s * 0.2, 0.62)], "D3.5", (0, s, 0))
            n.torna([(0.047, 0), (0, 0.002)], "D3.0", 6, (0, s * 0.204, 0.49), (-90 * s, 0, 0), acik=True)
        for s in (-1, 1):                                                # kiremit şeritleri (üst üste binen üç sıra)
            for j, renk in enumerate(("D8.12", "D8.1", "D8.2")):
                x0, x1 = 0.29 * (1 - j / 3), 0.29 * (1 - (j + 1) / 3)
                z0, z1 = 0.36 + 0.305 * j / 3 + 0.028, 0.36 + 0.305 * (j + 1) / 3 + 0.006
                yuz(n, [(s * x0, -0.27, z0), (s * x0, 0.27, z0), (s * x1, 0.27, z1), (s * x1, -0.27, z1)], renk, (s, 0, 1))
                yuz(n, [(s * x0, -0.27, z0 - 0.03), (s * x0, 0.27, z0 - 0.03), (s * x0, 0.27, z0), (s * x0, -0.27, z0)], renk, (s, 0, 0))
            yuz(n, [(s * 0.29, -0.27, 0.358), (s * 0.29, 0.27, 0.358), (0, 0.27, 0.66), (0, -0.27, 0.66)], "D3.3", (-s, 0, -1))
        blok(n, (0, 0, 0.68), (0.08, 0.57, 0.05), "D3.4")
    n.c_kutu((0, 0, 1.3), (0.28, 0.28, 2.7))
    n.c_kutu((0.62, 0, 1.85), (0.5, 0.5, 0.75))
    n.bitir("Featherby", [((0.6, 1, 0.35), 1.1), ((-0.8, -1, 0.45), 1.1), ((0.3, 1, 0.08), 1.1)], True)


@model
def KusCit01():
    """2 m örme çit, 0,75 m boy. Pivot: baş direğin dibi; +X boyunca uzar, yan yana dizilir."""
    n = Nesne("KusCit01", 93)
    g = n.rng
    for x in (0, 2.0):
        blok(n, (x, 0, 0.4), (0.14, 0.14, 0.94), "D3.4", at="z- z+")
        blok(n, (x, 0, 0.885), (0.16, 0.16, 0.07), "D3.5", at="z-")
    ks = [0.33, 0.66, 1.0, 1.34, 1.67]
    for x in ks:
        n.silindir((x, 0, -0.02), (x + g.uniform(-0.015, 0.015), 0, 0.78 + g.uniform(-0.03, 0.04)), 0.036, "D3.3", 3, r2=0.03, kapak=(False, True))
    for j in range(4):                                                  # örgü: iki yüzlü geniş şeritler
        z = 0.17 + j * 0.155
        P = [(0.05, 0, z + g.uniform(-0.01, 0.01))]
        for i, x in enumerate(ks):
            P.append((x, 0.055 * (1 if (i + j) % 2 else -1), z + g.uniform(-0.012, 0.012)))
        P.append((1.95, 0, z + g.uniform(-0.01, 0.01)))
        h = 0.05 + 0.006 * (j % 2)
        renk = ["D3.4", "D3.5", "D3.3", "D3.4"][j]
        for a, b in zip(P, P[1:]):
            for yon in (-1, 1):
                yuz(n, [(a[0], a[1] + yon * 0.004, a[2] - h), (b[0], b[1] + yon * 0.004, b[2] - h), (b[0], b[1] + yon * 0.004, b[2] + h), (a[0], a[1] + yon * 0.004, a[2] + h)], renk, (0, yon, 0))
    n.c_kutu((1.0, 0, 0.42), (2.1, 0.14, 0.86))
    n.bitir("Featherby", [((0.6, 1, 0.45), 1.1), ((-0.8, -1, 0.5), 1.1), ((0.1, 1, 0.1), 1.1)], True)


@model
def KusBahceKapisi01():
    """Saz çatılı kuş bahçesi kapısı. KanatSol ve KanatSag ayrı parça, pivotları menteşede; geçiş 1,1 m."""
    n = Nesne("KusBahceKapisi01", 94)
    g = n.rng
    X, H = 0.72, 1.75
    for s in (-1, 1):
        n.kutu((s * X, 0, 0.06), (0.34, 0.34, 0.22), "D3.2", pah=0.04)
        n.boru([(s * X, 0, 0.1), (s * (X + 0.015), 0, 0.8), (s * X, 0, H)], [1.08, 0.95, 1.0], "D3.4", kesit=K4(0.11, 0.11), yukari=(0, 1, 0))
        for t in (-1, 1):
            n.boru([(s * X, t * 0.08, H - 0.4), (s * X, t * 0.4, H + 0.02)], 1.0, "D3.3", kesit=K4(0.035, 0.035), yukari=(1, 0, 0))
        n.kutu((s * X, 0, H), (0.13, 1.0, 0.11), "D3.3", pah=0.015)
        with n.yer((s * X, 0.16, 1.14)):                                 # küçük kuş evleri
            n.kutu((0, 0.0, 0), (0.19, 0.15, 0.19), "D3.5", pah=0.01)
            n.prizma([(-0.095, 0.09), (0.095, 0.09), (0, 0.19)], 0.15, "D3.5", 'y')
            n.torna([(0.04, 0), (0, 0.002)], "D3.0", 9, (0, 0.077, 0.02), (-90, 0, 0), acik=True)
            n.boru([(0, 0.07, -0.05), (0, 0.13, -0.05)], 0.01, "D3.3", 5)
            n.kutu((0, 0.03, -0.11), (0.25, 0.24, 0.03), "D3.4", pah=0.008)
            for q in (-1, 1):
                n.boru([(q * 0.15, 0.01, 0.06), (0, 0.01, 0.215)], 1.0, "D8.1", kesit=K4(0.115, 0.014), yukari=(0, 0, 1))
    P = []                                                               # kemer: düz ağızlı kavisli kiriş
    zk = 1.2
    k = 12
    for yy in (-0.06, 0.06):
        for r in (0.55, 0.67):
            for i in range(k + 1):
                a = math.pi * i / k
                P.append((-math.cos(a) * r, yy, zk + math.sin(a) * r * 0.9))
    Y = []
    m = k + 1
    for i in range(k):
        Y += [(i, i + 1, i + 1 + m, i + m), (i + 2 * m, i + 3 * m, i + 1 + 3 * m, i + 1 + 2 * m), (i, i + 2 * m, i + 1 + 2 * m, i + 1), (i + m, i + 1 + m, i + 1 + 3 * m, i + 3 * m)]
    Y += [(0, m, 3 * m, 2 * m), (k, k + 2 * m, k + 3 * m, k + m)]
    n.ag(P, Y, "D3.5")
    n.kutu((0, 0, H), (1.9, 0.14, 0.13), "D3.4", pah=0.02)
    zt, eg, d = H + 0.06, 0.78, 0.62                                     # saz çatı, mahya X boyunca
    for s in (-1, 1):
        for q in range(4):
            t0, t1 = q / 4, min(1, (q + 1.4) / 4)
            mm = 16
            for i in range(mm):
                x0 = -1.05 + i * 2.1 / mm
                x1 = x0 + 2.1 / mm - 0.008
                e = g.uniform(0, 0.07)
                y0, y1 = d * (1 - t0) + e, d * (1 - t1)
                z0, z1 = zt + d * eg * t0 - e * eg, zt + d * eg * t1
                P = []
                for xx in (x0, x1):
                    P += [(xx, s * y0, z0), (xx, s * (y0 + 0.02), z0 + 0.075), (xx, s * (y1 + 0.02), z1 + 0.045), (xx, s * y1, z1)]
                n.ag(P, [(0, 1, 2, 3), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)], g.choice(SAMAN))
    n.boru([(-1.15, 0, zt + d * eg + 0.1), (0, 0, zt + d * eg + 0.06), (1.15, 0, zt + d * eg + 0.1)], 1.0, "D3.4", kesit=K4(0.07, 0.06), yukari=(0, 0, 1))
    for x in (-0.6, 0.6):
        n.boru([(x, -0.2, zt + d * eg - 0.05), (x, -0.09, zt + d * eg + 0.11), (x, 0.09, zt + d * eg + 0.11), (x, 0.2, zt + d * eg - 0.05)], 1.0, "D3.2", kesit=K4(0.035, 0.018), yukari=(0, 0, 1))
    for s, ad in ((-1, "KanatSol"), (1, "KanatSag")):
        n.parca(ad, (s * 0.58, 0, 0.1))
        for i in range(4):
            x = s * (0.51 - i * 0.135)
            h = 0.66 + 0.07 * i
            n.kutu((x, 0, 0.12 + h / 2), (0.126, 0.04, h), AHSAP, pah=0.012)
        for z in (0.26, 0.6):
            n.kutu((s * 0.31, 0.032, z), (0.52, 0.028, 0.07), "D3.2", pah=0.008)
            n.kutu((s * 0.5, 0.05, z), (0.16, 0.012, 0.045), "D11.2", pah=0.004)
            for q in (0.46, 0.54):
                n.kure((s * q, 0.058, z), 0.011, "D11.4", 1)
        n.boru([(s * 0.09 + math.cos(a) * 0.035, 0.045, 0.46 + math.sin(a) * 0.035) for a in [math.pi * 2 * i / 8 for i in range(8)]], 0.009, "D11.2", 4, kapali=True)
    n.govde()
    for s in (-1, 1):
        n.c_kutu((s * X, 0, H / 2), (0.28, 0.28, H))
    n.c_kabuk([(a * 1.1, b * 0.68, zt - 0.03) for a in (-1, 1) for b in (-1, 1)] + [(a * 1.1, 0, zt + d * eg + 0.12) for a in (-1, 1)])
    n.bitir("Featherby", [((0.6, 1, 0.4), 1.1), ((-0.8, -1, 0.5), 1.1), ((0.1, 1, 0.08), 1.1)], True)


@model
def TunekDiregi01():
    """4,2 m tünek direği: sekizgen ahşap gövde, çubuk tünekler, tepede konma tablası."""
    n = Nesne("TunekDiregi01", 95)
    n.torna([(0.27, -0.1), (0.27, 0.62), (0.18, 0.7)], ["D3.2", "D3.3"], 8, acik=True)
    n.torna([(0.185, 0.68), (0.17, 2.0), (0.165, 3.56)], ["D3.4", "D3.3"], 8, acik=True)
    n.torna([(0.17, 1.98), (0.2, 2.02), (0.17, 2.06)], "D11.2", 8, acik=True)
    for i, (z, a, b) in enumerate(((1.15, 20, 0.6), (1.5, 130, 0.62), (1.85, 245, 0.58), (2.2, 0, 0.62), (2.5, 110, 0.58), (2.8, 215, 0.6), (3.1, 320, 0.55))):
        a = math.radians(a)
        d = Vector((math.cos(a), math.sin(a), 0.06))
        n.silindir(d * 0.14 + Vector((0, 0, z)), d * (0.17 + b) + Vector((0, 0, z)), 0.048, "D3.5", 4, r2=0.042, kapak=(False, True))
    for i in range(4):                                                   # tabla payandaları
        a = math.pi / 2 * i + math.pi / 8
        n.boru([(math.cos(a) * 0.14, math.sin(a) * 0.14, 3.2), (math.cos(a) * 0.42, math.sin(a) * 0.42, 3.57)], 1.0, "D3.3", kesit=K4(0.04, 0.04), yukari=(0, 0, 1), kapak=False)
    n.torna([(0.6, 3.56), (0.65, 3.66), (0.65, 3.74), (0.57, 3.74), (0.57, 3.68), (0, 3.68)], ["D3.4", "D3.5", "D3.4", "D3.4", "D3.5"], 8, kapak=(True, False))
    n.torna([(0.17, 3.68), (0.17, 3.95), (0.26, 4.06), (0.1, 4.2)], ["D3.3", "D3.5", "D3.4"], 8, kapak=(False, True))
    silindir_c(n, 0.25, 0, 4.2)
    silindir_c(n, 0.64, 3.5, 3.7)
    n.bitir("Featherby", [((0.6, 1, 0.4), 1.1), ((-0.8, -1, 0.5), 1.1), ((0.3, 1, 0.08), 1.1)], True)


calistir()
