# Storky · Doğa ve tarla: meyveli ağaçlar, çiçekler, kaktüs, kayalar, buğday, bağ ve bostan (Oturum 26).
# Çalıştırma: blender -b --factory-startup -P YeniDoga.py -- [Ad1 Ad2 ...]
exec(open(r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\Kaynak\Blender\KaliteKiti.py", encoding="utf-8").read())
from mathutils.bvhtree import BVHTree

Y0, Y1, Y2, Y3 = ["D1.0", "D1.1", "D1.2"], ["D1.1", "D1.2", "D1.3"], ["D1.2", "D1.3", "D1.4"], ["D1.3", "D1.4", "D1.5"]
GOVDE = ["D3.0", "D3.1", "D3.2"]


# ---------------------------------------------------------------- Yardımcılar
def yuzey(merkez, r, olcek, a, e):
    """Küme yüzeyinde nokta ve dışa yön (a: çevre, e: yükseklik açısı)."""
    d = Vector((math.cos(a) * math.cos(e), math.sin(a) * math.cos(e), math.sin(e)))
    return Vector(merkez) + Vector((d.x * r * olcek[0], d.y * r * olcek[1], d.z * r * olcek[2])), d


def tac_kumesi(n, c, r, ton, olcek, oynat, tohum, kenar=8):
    """Az üçgenli iri fasetli yaprak topu (48 üçgen): alt koyu, üst açık. Yüzey ağacı (BVH) döner."""
    g = random.Random(tohum)
    c = Vector(c)
    P = [(0, 0, -1.0)]
    for k, e in enumerate((-0.72, 0.02, 0.76)):
        for i in range(kenar):
            a = 2 * math.pi * (i + 0.5 * (k % 2)) / kenar + g.uniform(-0.1, 0.1)
            P.append((math.cos(a) * math.cos(e), math.sin(a) * math.cos(e), math.sin(e)))
    P.append((0, 0, 1.0))
    Q = []
    for p in P:
        s = 1.04 * (1 + g.uniform(-oynat, oynat))
        Q.append(c + Vector((p[0] * r * olcek[0] * s, p[1] * r * olcek[1] * s, p[2] * r * olcek[2] * s)))
    Y = []
    son = len(Q) - 1
    for i in range(kenar):
        j = (i + 1) % kenar
        a0, b0, c0 = 1, 1 + kenar, 1 + 2 * kenar
        Y += [(0, a0 + j, a0 + i), (a0 + i, a0 + j, b0 + i), (a0 + j, b0 + j, b0 + i),
              (b0 + i, b0 + j, c0 + j), (b0 + i, c0 + j, c0 + i), (c0 + i, c0 + j, son)]
    fs = n.ag(Q, Y, ton[1])
    for f in fs:
        f.normal_update()
        k = f.normal.z + g.uniform(-0.15, 0.15)
        n.boya([f], ton[0] if k < -0.25 else ton[2] if k > 0.45 else ton[1])
    return BVHTree.FromPolygons(Q, Y)


def yildiz(n, r, p, renk, alt=None, ic=0.55, cukur=0.16):
    """Tek parça çiçek tacı (4p üçgen): +Z'ye bakan sığ çanak, arkası da kapalı. n.yer içinde kullanılır."""
    P = []
    for i in range(2 * p):
        a = math.pi * i / p
        rr, z = (r, r * cukur) if i % 2 == 0 else (r * ic, r * cukur * 0.55)
        P.append((math.cos(a) * rr, math.sin(a) * rr, z))
    on, arka = len(P), len(P) + 1
    P += [(0, 0, 0), (0, 0, -r * 0.18)]
    Y = [(i, (i + 1) % (2 * p), on) for i in range(2 * p)] + [((i + 1) % (2 * p), i, arka) for i in range(2 * p)]
    u, a = n._renk(renk), alt
    n.ag(P, Y, lambda i: u if i < 2 * p or a is None else a)


def gobek_konisi(n, r, h, renk, kenar=4, z=0.0):
    """Çiçek göbeği: tabanı taca gömülü küçük piramit."""
    P = [(math.cos(2 * math.pi * i / kenar) * r, math.sin(2 * math.pi * i / kenar) * r, z) for i in range(kenar)]
    P.append((0, 0, z + h))
    n.ag(P, [(i, (i + 1) % kenar, kenar) for i in range(kenar)], renk, kapali=False)


def bak(yon):
    """+Z'yi yon'a çeviren açılar (derece)."""
    return tuple(math.degrees(v) for v in Vector(yon).normalized().to_track_quat('Z', 'Y').to_euler())


def serit(n, a, b, gen, renk):
    """İnce sap: tabanda gen genişliğinde, iki yüzlü tek üçgen."""
    a, b = Vector(a), Vector(b)
    s = Vector((-(b.y), b.x, 0))
    s = s.normalized() if s.length > 1e-4 else Vector((1, 0, 0))
    n.yaprak([a - s * gen / 2, a + s * gen / 2, b], renk, kal=0.01)


def sekizyuz(n, c, r, renk, uzun=1.15, don=0.0):
    """Sekiz yüzlü tane (8 üçgen)."""
    c = Vector(c)
    co, si = math.cos(don), math.sin(don)
    P = [c + Vector((co * r, si * r, 0)), c + Vector((-si * r, co * r, 0)), c + Vector((-co * r, -si * r, 0)),
         c + Vector((si * r, -co * r, 0)), c + Vector((0, 0, r * uzun)), c - Vector((0, 0, r * uzun))]
    n.ag(P, [(0, 1, 4), (1, 2, 4), (2, 3, 4), (3, 0, 4), (1, 0, 5), (2, 1, 5), (3, 2, 5), (0, 3, 5)], renk)


# ---------------------------------------------------------------- Meyve ağaçları
def meyve_agaci(ad, tohum, boy, gen, ton, meyve, adet, cicek=0, kume=6, aralik=0.55):
    """Çatallı gövde, iri fasetli kümelerden taç; meyveler taç yüzeyinde dışarıdan görünür."""
    n = Nesne(ad, tohum)
    g = random.Random(tohum)
    gh = boy * 0.32
    egri = g.uniform(-0.12, 0.12)
    n.boru([(0, 0, -0.3), (0, 0, 0.0), (egri * 0.6, 0.03, gh * 0.5), (egri, 0.0, gh)], [0.30, 0.25, 0.17, 0.15], GOVDE[1], 6)
    for k in range(5):                                   # kök çıkıntıları
        a = 2 * math.pi * k / 5 + g.uniform(-0.3, 0.3)
        d = Vector((math.cos(a), math.sin(a), 0))
        n.boru([d * 0.12 + Vector((0, 0, 0.28)), d * 0.26 + Vector((0, 0, 0.06)), d * 0.42 + Vector((0, 0, -0.1))],
               [0.11, 0.095, 0.05], GOVDE[0], 3, kapak=False)
    kumeler = []
    R0 = gen * 0.30
    merkez = Vector((egri, 0, gh + R0 * 1.05))
    kumeler.append((merkez + Vector((0, 0, R0 * 0.45)), R0))
    for i in range(kume - 1):
        a = 2 * math.pi * i / (kume - 1) + g.uniform(-0.25, 0.25)
        rr = R0 * g.uniform(0.66, 0.85)
        c = merkez + Vector((math.cos(a) * (gen / 2 - rr), math.sin(a) * (gen / 2 - rr), g.uniform(-0.25, 0.25) * R0))
        n.boru([(egri * 0.8, 0, gh * 0.8), Vector((egri, 0, gh * 1.02)) * 0.4 + c * 0.6, c], [0.12, 0.085, 0.05], GOVDE[1], 4,
               kapak=False)
        kumeler.append((c, rr))
    ol = (1, 1, 0.82)
    yuzeyler = [tac_kumesi(n, c, r, ton, ol, 0.07, tohum * 31 + k) for k, (c, r) in enumerate(kumeler)]

    def icinde(p, haric):
        return any(Vector(((p.x - c.x) / r, (p.y - c.y) / r, (p.z - c.z) / (r * 0.82))).length < 1.02
                   for i, (c, r) in enumerate(kumeler) if i != haric)

    kon = []

    def yer_bul(ara, e0, e1):
        for _ in range(4000):
            i = g.randrange(len(kumeler))
            c, r = kumeler[i]
            _, d = yuzey(c, r, ol, g.uniform(0, 6.28), g.uniform(e0, e1))
            hit = yuzeyler[i].ray_cast(c + d * r * 3, -d)
            if hit[0] is None or icinde(hit[0], i) or any((hit[0] - q).length < ara for q in kon):
                continue
            kon.append(hit[0])
            no = hit[1] if hit[1].dot(d) > 0 else -hit[1]
            return hit[0], no
        return None, None

    for _ in range(cicek):                              # tacın üstüne yapışık tek parça çiçekler
        p, no = yer_bul(aralik, -0.5, 1.0)
        if p is None:
            break
        with n.yer(p + no * 0.07, bak(no)):
            yildiz(n, 0.19, 5, "D12.5", ic=0.5, cukur=-0.3)
            gobek_konisi(n, 0.055, 0.06, "D12.0", 3, -0.02)
    for _ in range(adet):
        p, no = yer_bul(aralik, *(( -0.55, 0.3) if meyve is kiraz else (-0.8, 0.5)))
        if p is None:
            break
        meyve(n, p, no, g)
    n.c_kutu((0, 0, gh / 2 + 0.2), (0.45, 0.45, gh + 0.4))
    n.bitir("Doga", [((0.8, 1, 0.25), 1.12), ((-0.5, 1, -0.02), 2.4, (gen * 0.18, gen * 0.3, gh + R0 * 0.8)), ((0.1, 1, 0.12), 1)])


def yuvarlak_meyve(renk, r, olcek=(1, 1, 0.95), tac=None):
    def f(n, p, no, g):
        c = p + no * r * 0.7 - Vector((0, 0, r * 0.25))
        rk = renk[g.randrange(len(renk))]
        n.kure(c, r, rk, 1, olcek, (g.uniform(-15, 15), g.uniform(-15, 15), g.uniform(0, 360)))
        if tac:                                        # narın aşağı bakan tacı
            alt = c - Vector((0, 0, r * olcek[2] * 0.75))
            with n.yer(alt, (180, 0, 0)):
                P = [(math.cos(i * 2.094) * r * 0.45, math.sin(i * 2.094) * r * 0.45, r * 0.55) for i in range(3)]
                P.append((0, 0, 0))
                n.ag(P, [(0, 1, 2), (1, 0, 3), (2, 1, 3), (0, 2, 3)], tac)
    return f


def kiraz(n, p, no, g):
    """Sapıyla sallanan iri kiraz."""
    c = p + no * 0.14 - Vector((0, 0, 0.1))
    serit(n, c + Vector((0, 0, 0.06)), p + Vector((0, 0, 0.14)) - no * 0.04, 0.022, "D1.3")
    n.kure(c, 0.11, "D13.0" if g.random() < 0.5 else "D12.9", 1)


@model
def Elma01():
    meyve_agaci("Elma01", 16, 5.0, 4.2, Y1, yuvarlak_meyve(["D15.1", "D15.1", "D15.1", "D15.2"], 0.175), 17)


@model
def Portakal01():
    meyve_agaci("Portakal01", 17, 4.6, 3.8, Y0, yuvarlak_meyve(["D15.3"], 0.17, (1, 1, 1)), 18)


@model
def Limon01():
    meyve_agaci("Limon01", 18, 4.5, 3.8, Y2, yuvarlak_meyve(["D15.4"], 0.14, (0.95, 0.95, 1.4)), 18)


@model
def Kiraz01():
    meyve_agaci("Kiraz01", 19, 5.0, 4.4, ["D12.3", "D12.12", "D12.12"], kiraz, 18, cicek=5, aralik=0.42)


@model
def Nar01():
    meyve_agaci("Nar01", 25, 4.0, 3.4, Y0, yuvarlak_meyve(["D12.2"], 0.18, (1, 1, 0.95), "D12.9"), 14, aralik=0.5)


# ---------------------------------------------------------------- Çiçekler
def cicek_obegi(ad, tohum, renkler, gobek, tac, ic, adet):
    """Çiçek öbeği: dipte uzun yapraklar, ince saplarda tek parça taçlı çiçekler."""
    n = Nesne(ad, tohum)
    g = random.Random(tohum)
    for k in range(8):
        a = 2 * math.pi * k / 8 + g.uniform(-0.3, 0.3)
        r = g.uniform(0.04, 0.17)
        d = Vector((math.cos(a), math.sin(a), g.uniform(0.6, 1.2)))
        n.yaprak_dal((math.cos(a) * r, math.sin(a) * r, 0), d, g.uniform(0.36, 0.48), 0.14, ["D1.1", "D1.2", "D1.3"], 0.25, 0.01)
    for k in range(adet):
        a = 2.4 * k
        r = 0.32 * math.sqrt((k + 0.25) / adet)
        h = g.uniform(0.36, 0.5) * (1.12 - r * 0.8)
        uc = Vector((math.cos(a) * r, math.sin(a) * r, h))
        serit(n, (uc.x * 0.4, uc.y * 0.4, 0), uc - Vector((0, 0, 0.01)), 0.035, "D1.2")
        R = g.uniform(0.11, 0.13)
        with n.yer(uc, (r * 100, 0, math.degrees(a) + 90)):
            yildiz(n, R, tac, renkler, ic=ic)
            gobek_konisi(n, R * 0.3, R * 0.28, gobek, 4, R * 0.015)
    n.bitir("Doga", TEPE)


TEPE = [((0.7, 1, 0.6), 1.05), ((-1, -0.6, 1.3), 1.05), ((0.1, 1, 0.12), 1)]


@model
def CicekObekKirmizi01():
    cicek_obegi("CicekObekKirmizi01", 39, ["D12.2", "D13.0"], "D12.14", 5, 0.74, 7)


@model
def CicekObekSari01():
    cicek_obegi("CicekObekSari01", 40, ["D12.0", "D12.10"], "D12.1", 6, 0.5, 6)


@model
def CicekObekMor01():
    cicek_obegi("CicekObekMor01", 41, ["D12.4", "D12.7"], "D12.0", 5, 0.55, 7)


@model
def CicekObekBeyaz01():
    cicek_obegi("CicekObekBeyaz01", 42, ["D12.5"], "D12.0", 6, 0.6, 6)


@model
def Lavanta01():
    """4 m'lik lavanta sırası: gri yeşil öbekler ve yelpaze gibi açılan mor başaklar."""
    n = Nesne("Lavanta01", 43)
    g = random.Random(43)
    for i in range(6):
        x = -1.65 + i * 0.66
        y0 = g.uniform(-0.04, 0.04)
        for k in range(18):                               # gri yeşil yaprak öbeği
            a = 2.4 * k + g.uniform(-0.3, 0.3)
            p = Vector((x + math.cos(a) * 0.12, y0 + math.sin(a) * 0.12, 0.02))
            yay = 0.08 + 0.17 * ((k * 5) % 18) / 17
            uc = p + Vector((math.cos(a) * yay, math.sin(a) * yay, g.uniform(0.22, 0.36) + (0.25 - yay) * 0.6))
            serit(n, p, uc, 0.12, ["D1.7", "D1.8", "D1.9"])
        for k in range(12):
            a, e = 2.4 * k, 0.8 * math.sqrt((k + 0.4) / 12)
            d = Vector((math.cos(a) * math.sin(e), math.sin(a) * math.sin(e), math.cos(e)))
            p = Vector((x, y0, 0.14)) + Vector((d.x * 0.12, d.y * 0.12, 0))
            L = g.uniform(0.5, 0.64)
            serit(n, p, p + d * (L - 0.04), 0.022, "D1.8")
            n.torna([(0, -0.04), (0.068, 0.08), (0, 0.29)], g.choice(["D12.7", "D12.4", "D12.7"]), 3,
                    p + d * (L - 0.1), bak(d))
    n.bitir("Doga", [((0.5, 1, 0.5), 1.1), ((-1, -0.6, 0.9), 1.3), ((0.3, 1, 0.2), 2.6, (0.8, 0, 0.35))])


@model
def Kaktus01():
    """Frenk inciri: üst üste yassı kürekler, diken noktaları, pembe-kırmızı meyveler ve sarı çiçek."""
    n = Nesne("Kaktus01", 28)
    g = random.Random(28)

    def kurek(dip, boy, gen, egim, yon, derinlik):
        with n.yer(dip, (0, 0, yon)):
            with n.yer((0, 0, 0), (0, egim, 0)):
                prof = [(0.00, 0.18), (0.2, 0.41), (0.55, 0.52), (0.85, 0.36)]
                kal = 0.15 * boy
                P, Y = [], []
                for z, w in prof:
                    for s in (1, -1):
                        P += [(w * gen * s, 0, z * boy), (w * gen * 0.62 * s, kal * 0.5 * s * min(1, w * 2.4), z * boy),
                              (-w * gen * 0.62 * s, kal * 0.5 * s * min(1, w * 2.4), z * boy)]
                for k in range(len(prof) - 1):
                    for j in range(6):
                        Y.append((k * 6 + j, k * 6 + (j + 1) % 6, k * 6 + 6 + (j + 1) % 6, k * 6 + 6 + j))
                tepe_i = len(P)
                P.append((0, 0, boy * 1.01))
                son = (len(prof) - 1) * 6
                Y += [(son + j, son + (j + 1) % 6, tepe_i) for j in range(6)]
                Y.append(tuple(range(5, -1, -1)))
                fs = n.ag(P, Y, "D1.12")
                for f in fs:
                    k = f.normal.z + f.normal.y * 0.4
                    n.boya([f], "D1.11" if k < -0.15 else "D1.13" if k > 0.35 else "D1.12")
                for s in (1, -1):                                # diken noktaları
                    for xx, zz in ((-0.16, 0.38), (0.15, 0.66)) if derinlik >= 0.5 else ((0.0, 0.52),):
                        y = s * (kal * 0.5 + 0.004)
                        x, z, q = xx * gen, zz * boy, 0.04
                        Q = [(x, y, z + q), (x - q * 0.87, y, z - q * 0.5), (x + q * 0.87, y, z - q * 0.5), (x, y + s * 0.018, z)]
                        yz = [(0, 1, 3), (1, 2, 3), (2, 0, 3)]
                        n.ag(Q, yz if s > 0 else [t[::-1] for t in yz], "D12.13", kapali=False)
                M = n.T.copy()
                if derinlik >= 1:
                    for t in (-0.5, 0.0, 0.5):
                        if g.random() < 0.42:
                            x, z = math.sin(t) * gen * 0.42, boy * (0.60 + 0.4 * math.cos(t * 1.15))
                            with n.yer((x, 0, z - 0.035), (0, math.degrees(t) * 1.2, 0)):
                                n.torna([(0.035, 0), (0.062, 0.08), (0.0, 0.15)], "D12.9" if g.random() < 0.5 else "D12.3", 5,
                                        kapak=(False, False))
                                if t == 0.0 and g.random() < 0.25:
                                    with n.yer((0, 0, 0.17)):
                                        yildiz(n, 0.1, 5, "D12.0")
                                        gobek_konisi(n, 0.035, 0.035, "D12.1", 3)
        return M
    n0 = kurek((0, 0, -0.05), 0.95, 0.72, 4, 20, 0)
    tepe = [(0.22, 30, 20, 0.72), (-0.2, -32, 20, 0.66), (0.02, 4, 95, 0.7)]
    for i, (x, e, y, b) in enumerate(tepe):
        p = n0 @ Vector((x, 0, 0.86 if abs(x) > 0.1 else 0.93))
        m1 = kurek(p, b, b * 0.8, e, y, 1 if i == 2 else 0.5)
        for s in ((-1, 1) if i < 2 else (1,)):
            q = m1 @ Vector((s * b * 0.18, 0, b * 0.90))
            kurek(q, 0.5, 0.42, e * 0.5 + s * 28, y + s * 25, 1)
    kurek((0.35, 0.25, -0.04), 0.6, 0.5, 24, 60, 1)
    kurek((-0.4, 0.1, -0.04), 0.55, 0.46, -22, -20, 1)
    for k in range(2):
        a = k * 2.6 + 0.4
        n.kaya((math.cos(a) * 0.5, math.sin(a) * 0.42, -0.02), (0.26, 0.22, 0.12), ["D6.6", "D6.7", "D6.8"], k, bol=1)
    n.c_kutu((0, 0, 0.9), (0.9, 0.6, 1.8))
    n.bitir("Doga")


@model
def CicekKasasi01():
    """Pencere önü ve meydan çiçek kasası: çıtalı ahşap kasa, toprak, sardunyalar ve sarkan yeşillik."""
    n = Nesne("CicekKasasi01", 12)
    g = random.Random(12)
    G, D, H = 1.1, 0.36, 0.34
    for z in (0.07, 0.17, 0.27):
        for s in (-1, 1):
            n.kutu((0, s * (D / 2 - 0.014), z), (G - 0.05, 0.028, 0.088), ["D3.3", "D3.4"])
            n.kutu((s * (G / 2 - 0.014), 0, z), (0.028, D - 0.05, 0.088), ["D3.3", "D3.4"])
    for x in (-1, 1):
        for y in (-1, 1):
            n.kutu((x * (G / 2 - 0.02), y * (D / 2 - 0.02), 0.175), (0.06, 0.06, 0.35), "D3.2")
    for s in (-1, 1):
        n.kutu((0, s * (D / 2 - 0.005), H + 0.005), (G + 0.05, 0.06, 0.024), "D3.5")
        n.kutu((s * (G / 2 - 0.005), 0, H + 0.005), (0.06, D - 0.07, 0.024), "D3.5")
    n.kutu((0, 0, 0.16), (G - 0.06, D - 0.06, 0.25), "D4.0")
    for k in range(17):
        x, y = -0.46 + 0.92 * k / 16, (0.08 if k % 2 else -0.08) + g.uniform(-0.04, 0.04)
        a = math.atan2(y * 4, x * 0.6)
        d = Vector((math.cos(a), math.sin(a), g.uniform(0.6, 1.6)))
        n.yaprak_dal((x, y, 0.27), d, g.uniform(0.2, 0.28), 0.14, Y1, 0.3, 0.01)
    for k in range(9):
        x = -0.45 + 0.9 * k / 8
        y = 0.09 * math.sin(k * 2.2)
        h = g.uniform(0.46, 0.6)
        uc = Vector((x + g.uniform(-0.03, 0.03), y * 1.5, h))
        serit(n, (x, y, 0.27), uc, 0.024, "D1.2")
        renk = ["D12.2", "D12.3", "D12.5"][k % 3]
        with n.yer(uc, (y * 220, 0, 0 if y < 0 else 180)):
            yildiz(n, 0.083, 5, renk, ic=0.74)
            gobek_konisi(n, 0.028, 0.025, "D12.0", 4, 0.001)
    for k in range(6):                                  # önden sarkan sarmaşık
        x = -0.44 + k * 0.176
        s = 1 if k % 2 else -1
        P = [Vector((x, s * 0.14, 0.31)), Vector((x, s * 0.215, 0.36)), Vector((x + 0.02, s * 0.235, 0.26)),
             Vector((x - 0.01, s * 0.225, 0.14))]
        yan = Vector((0.008, 0, 0))
        for a, b in zip(P, P[1:]):
            n.yaprak([a - yan, a + yan, b + yan, b - yan], "D1.1", kal=0.01)
        for j in (1, 2, 3):
            n.yaprak_dal(P[j], (g.uniform(-1, 1), s * 0.9, 0.2), 0.09, 0.08, Y2, 0.5, 0.008)
    n.c_kutu((0, 0, 0.18), (G, D, 0.36))
    n.bitir("Doga", TEPE)


# ---------------------------------------------------------------- Kayalar
GRIK = ["D6.1", "D6.2", "D6.3", "D6.4", "D6.5"]
KUM = ["D6.6", "D6.7", "D6.8", "D6.9", "D6.10"]
KIZIL = ["D4.6", "D4.7", "D4.8", "D4.9", "D4.10"]


def kaya_model(ad, parcalar, renk, yosun=False, katman=0, carp=True):
    """parcalar: [(x, y, gen, der, yuk, tohum, dönüş), ...]; büyük olan çarpışma alır."""
    n = Nesne(ad, 5)
    for (x, y, g, d, h, t, r) in parcalar:
        n.kaya((x, y, -0.06 * h), (g, d, h * 1.06), renk, t, kes=9, bol=3, don=(0, 0, r), katman=katman, kesik=(0.55, 0.82))
        if carp and h > 0.55:
            a = math.radians(r)
            n.c_silindir((x, y, 0), min(g, d) * 0.46, h * 0.85, 7)
    if yosun:
        g0 = random.Random(len(parcalar))
        for k in range(7):
            a = k * 0.9 + g0.uniform(0, 0.4)
            P = parcalar[0]
            for j in range(3):
                n.yaprak_dal((P[0] + math.cos(a) * P[2] * 0.52, P[1] + math.sin(a) * P[3] * 0.52, 0),
                             (math.cos(a + j - 1) * 0.5, math.sin(a + j - 1) * 0.5, 1), g0.uniform(0.14, 0.26), 0.05, ["D0.1", "D0.3"], 0.2, 0.01)
    n.bitir("Doga")


@model
def KucukKaya01():
    kaya_model("KucukKaya01", [(0, 0, 1.5, 1.2, 0.95, 3, 0), (0.85, 0.25, 0.6, 0.5, 0.36, 8, 40), (-0.75, 0.5, 0.35, 0.3, 0.2, 11, 10)], GRIK, True)


@model
def KucukKaya02():
    kaya_model("KucukKaya02", [(0, 0, 1.0, 0.85, 0.62, 21, 15), (-0.62, 0.15, 0.42, 0.36, 0.24, 22, 70)], GRIK, True)


@model
def KucukKaya03():
    kaya_model("KucukKaya03", [(0, 0, 2.0, 1.4, 0.8, 31, 5), (0.5, 0.15, 1.1, 1.0, 1.35, 32, 60), (-1.1, 0.4, 0.5, 0.45, 0.3, 33, 0)], GRIK, True)


@model
def KucukKaya04():
    kaya_model("KucukKaya04", [(0, 0, 0.55, 0.45, 0.3, 41, 0), (0.42, 0.2, 0.3, 0.26, 0.17, 42, 30), (-0.3, 0.32, 0.24, 0.2, 0.13, 43, 80),
                               (0.1, -0.4, 0.2, 0.18, 0.1, 44, 10)], GRIK, True)


@model
def KucukKaya05():
    kaya_model("KucukKaya05", [(0, 0, 1.1, 0.9, 1.7, 51, 10), (0.6, 0.35, 0.65, 0.55, 0.6, 52, 40), (-0.55, 0.3, 0.5, 0.42, 0.4, 53, 0)], GRIK, True)


def kiyi_tasi(ad, tohum, adet, yay, b):
    """Denizin yuvarladığı yassı çakıl ve taşlar; alt kısımları ıslak koyu."""
    n = Nesne(ad, tohum)
    g = random.Random(tohum)
    kon = []
    for k in range(adet):
        for _ in range(60):
            s = b * (1.0 if k == 0 else g.uniform(0.28, 0.75))
            x, y = (0, 0) if k == 0 else (g.gauss(0, yay), g.gauss(0, yay * 0.7))
            if all(math.hypot(x - a, y - c) > (s + t) * 0.46 for a, c, t in kon):
                break
        kon.append((x, y, s))
        h = s * g.uniform(0.34, 0.5)
        ton = g.choice([["D6.2", "D6.3", "D6.4"], ["D7.2", "D7.3", "D7.4"], ["D6.7", "D6.8", "D6.9"], ["D6.12", "D6.13", "D6.14"]])
        fs = n.kure((x, y, h * 0.32), s / 2, ton[1], 2, (1, g.uniform(0.7, 0.9), h / s), (g.uniform(-6, 6), g.uniform(-6, 6), g.uniform(0, 180)), 0.22)
        for f in fs:
            z = f.calc_center_median().z
            n.boya([f], "D6.1" if z < h * 0.2 else ton[0] if f.normal.z < 0.1 else ton[2] if f.normal.z > 0.75 else ton[1])
    if b > 0.7:
        n.c_silindir((0, 0, 0), b * 0.4, b * 0.36, 7)
    n.bitir("Doga")


@model
def KiyiTasi01():
    kiyi_tasi("KiyiTasi01", 5, 17, 0.42, 0.95)


@model
def KiyiTasi02():
    kiyi_tasi("KiyiTasi02", 9, 34, 0.38, 0.42)


@model
def KiyiTasi03():
    """Yosunlu kıyı kayası: gelgit çizgisi koyu, üstünde midye ve yosun."""
    n = Nesne("KiyiTasi03", 3)
    g = random.Random(3)
    for (x, y, a, b, h, t) in ((0, 0, 1.9, 1.5, 0.9, 61), (1.1, 0.5, 0.8, 0.7, 0.45, 62), (-1.0, 0.45, 0.6, 0.6, 0.3, 63)):
        n.kaya((x, y, -0.1), (a, b, h), GRIK, t, kes=8, bol=3, kesik=(0.6, 0.85))
    for co, no in (((0, 0, 0.16), (0.05, 0.02, 1)), ((0, 0, 0.27), (-0.04, 0.06, 1))):
        n.kes(co, no)                                     # gelgit çizgileri düz ve temiz
    for f in list(n.bm.faces):
        c = f.calc_center_median()
        if c.z + c.x * 0.05 + c.y * 0.02 < 0.16:
            n.boya([f], "D1.0")
        elif c.z - c.x * 0.04 + c.y * 0.06 < 0.27:
            n.boya([f], "D6.1")
    for k in range(16):
        a = g.uniform(0, 6.28)
        p = Vector((math.cos(a) * 0.86, math.sin(a) * 0.66, g.uniform(0.05, 0.25)))
        n.kure(p, 0.05, g.choice(["D9.0", "D13.12", "D6.11"]), 1, (0.55, 0.9, 1.4), (20, 10, math.degrees(a)))
    n.c_silindir((0, 0, 0), 0.75, 0.72, 8)
    n.bitir("Doga")


@model
def KanyonKayasi01():
    kaya_model("KanyonKayasi01", [(0, 0, 2.6, 2.1, 1.6, 71, 0), (1.6, 0.5, 1.0, 0.9, 0.65, 72, 30), (-1.3, 0.8, 0.6, 0.6, 0.35, 73, 0)], KIZIL)


def katmanli_kule(ad, tohum, taban, boy, kat, incel=0.62, sapka=1.12):
    """Yatay tabakalı kızıl kaya: her tabaka ayrı çıkıntılı, renkleri değişir."""
    n = Nesne(ad, tohum)
    g = random.Random(tohum)
    kenar = 11
    aci = [2 * math.pi * k / kenar + g.uniform(-0.2, 0.2) for k in range(kenar)]
    bic = [g.uniform(0.82, 1.12) for _ in range(kenar)]
    z, halka = -0.2, []
    RK = ["D4.7", "D4.8", "D4.6", "D4.9", "D4.7", "D6.8", "D4.8", "D4.9"]
    bic2 = [g.uniform(0.80, 1.16) for _ in range(kenar)]
    for k in range(kat):
        t = k / (kat - 1)
        dz = (boy + 0.2) / kat * g.uniform(0.75, 1.25)
        r = taban / 2 * (1 - (1 - incel) * t ** 0.8) * (g.uniform(0.9, 1.06) if k % 2 else g.uniform(1.0, 1.1))
        if k == kat - 1:
            r = taban / 2 * incel * sapka
        ic = r * 0.94
        kx, ky = g.uniform(-0.04, 0.04) * taban, g.uniform(-0.04, 0.04) * taban
        kb = [(b * (1 - t) + c * t) * g.uniform(0.94, 1.06) for b, c in zip(bic, bic2)]
        for zz, rr in ((z, ic if k else r * 1.02), (z + dz * 0.2, r), (z + dz * 0.75, r * 0.97), (z + dz, ic * 0.98)):
            halka.append(([(kx + math.cos(a) * rr * b, ky + math.sin(a) * rr * b, zz) for a, b in zip(aci, kb)], RK[k % len(RK)]))
        z += dz
    P = [p for h, _ in halka for p in h]
    Y, C = [], []
    for k in range(len(halka) - 1):
        for j in range(kenar):
            Y.append((k * kenar + j, k * kenar + (j + 1) % kenar, (k + 1) * kenar + (j + 1) % kenar, (k + 1) * kenar + j))
            C.append(halka[k + 1][1] if k % 4 == 3 else halka[k][1])
    Y.append(tuple(range(len(P) - kenar, len(P))))
    C.append("D4.10")
    n.ag(P, Y, lambda i: C[i], kapali=False)
    n.kaya((0.05 * taban, 0, z - 0.12), (taban * incel * 0.62, taban * incel * 0.55, taban * 0.13), KIZIL, tohum + 5, bol=2)
    for k in range(7):
        a = k * 0.9 + g.uniform(0, 0.5)
        s = g.uniform(0.35, 0.9) * taban / 4
        d = taban / 2 * g.uniform(1.02, 1.25)
        n.kaya((math.cos(a) * d, math.sin(a) * d, -0.08), (s, s * 0.85, s * 0.6), KIZIL, tohum * 7 + k, bol=2)
    n.c_silindir((0, 0, 0), taban / 2 * 0.92, boy * 0.55, 8)
    n.c_kabuk([(math.cos(i * 0.785) * taban / 2 * incel * rr, math.sin(i * 0.785) * taban / 2 * incel * rr, zz)
               for i in range(8) for zz, rr in ((boy * 0.5, 1.25), (z, sapka))])
    n.bitir("Doga", leylek=True)


@model
def KanyonKayasi02():
    katmanli_kule("KanyonKayasi02", 81, 3.2, 4.2, 6)


@model
def KanyonKayasi03():
    katmanli_kule("KanyonKayasi03", 84, 4.4, 2.6, 4, 0.8, 1.05)


@model
def KanyonKayasi04():
    kaya_model("KanyonKayasi04", [(0, 0, 0.9, 0.75, 0.5, 91, 0), (0.75, 0.3, 0.45, 0.4, 0.26, 92, 20), (-0.55, 0.4, 0.35, 0.3, 0.2, 93, 50),
                                  (0.2, -0.55, 0.28, 0.24, 0.14, 94, 0), (-0.4, -0.45, 0.2, 0.18, 0.1, 95, 0)], KIZIL)


@model
def ArchRock01():
    """Kids' Dare kemer kayası, 54 m. Biçim Meshy'den; katman boyası, ölçek, alt açıklık ve çarpışma burada."""
    n = Nesne("ArchRock01", 1)
    bpy.ops.import_scene.gltf(filepath=os.path.join(CIKTI, "_Konsept", "2026-12-13_ArchRock01_Ham.glb"))
    o = next(o for o in bpy.data.objects if o.type == 'MESH')
    d = o.modifiers.new("Sade", 'DECIMATE')                # 54 m'lik kayada küçük pürüz görünmez: üçgenin üçte biri yeter
    d.ratio = 0.3
    bpy.context.view_layer.update()
    e = o.evaluated_get(bpy.context.evaluated_depsgraph_get())
    o.data = bpy.data.meshes.new_from_object(e)
    o.modifiers.clear()
    P = [o.matrix_world @ v.co for v in o.data.vertices]
    F = [tuple(p.vertices) for p in o.data.polygons]
    bpy.data.objects.remove(o, do_unlink=True)
    z0 = min(p.z for p in P)
    s = 54 / (max(p.x for p in P) - min(p.x for p in P))
    M = Matrix.Diagonal((s, s * 0.6, s * 1.05, 1)) @ Matrix.Translation((0, 0, -z0))
    n.mesh_ekle((P, F, [[(0, 0)] * len(f) for f in F]), M)
    n.bm.transform(Matrix.Translation((0, 0, -ALT)))
    ust = max(v.co.z for v in n.bm.verts)
    g = random.Random(4)
    sinir, z = [], -ALT + 1.6                             # yatay katmanlar: kalınlığı ve hafif eğimi değişir
    while z < ust - 1.0:
        sinir.append((z, g.uniform(-0.02, 0.02), g.uniform(-0.03, 0.03)))
        z += g.uniform(0.7, 2.4)
    for zz, a, b in sinir:
        n.kes((0, 0, zz), (a, b, 1))
    RK = ["D4.7", "D4.8", "D6.8", "D4.6", "D4.9", "D4.7", "D4.8", "D4.10", "D4.6", "D4.8", "D4.7", "D6.9"]
    for f in n.bm.faces:
        f.normal_update()
        c = f.calc_center_median()
        k = sum(1 for zz, a, b in sinir if c.z + c.x * a + c.y * b > zz)
        if f.normal.z > 0.75:
            n.boya([f], "D4.9" if g.random() < 0.6 else "D4.10")
        else:
            n.boya([f], RK[k % len(RK)])
    for k in range(9):                                     # ayak diplerinde kuru otlar
        sx = -1 if k % 2 else 1
        o, d = n.bm, Vector((0, 0, -1))
        x, y = sx * g.uniform(17, 25), g.uniform(-8, 8)
        from mathutils.bvhtree import BVHTree
        tr = BVHTree.FromBMesh(o)
        v = tr.ray_cast(Vector((x, y, 60)), d)
        if v[0] and v[1].z > 0.7:
            for j in range(12):
                a = j * 2.4
                n.yaprak_dal(v[0] - Vector((0, 0, 0.1)), (math.cos(a), math.sin(a), 0.9), g.uniform(0.8, 1.4), 0.13, ["D1.14", "D1.15", "D1.7"], 0.3, 0.03)
    P2 = [tuple(v.co) for v in n.bm.verts]
    n.carp.append(("m", ([tuple(v.co) for v in _idx(n.bm)], [tuple(v.index for v in f.verts) for f in n.bm.faces if f.calc_area() > 0.2])))
    n.bitir("Doga", leylek=False, gorunus=[((0, 1, 0.08), 1.25), ((0.9, 0.8, 0.5), 1.2), ((-0.5, -1, 0.9), 1.2)])


ALT = 1.0


def _idx(bm):
    bm.verts.index_update()
    bm.verts.ensure_lookup_table()
    return bm.verts


# ---------------------------------------------------------------- Tarla
def bugday(ad, tohum, w, d, adet, h):
    """Buğday öbeği: kıvrık saplar, yaprak ve taneli başaklar. Yan yana tekrar edilebilir."""
    n = Nesne(ad, tohum)
    g = random.Random(tohum)
    for k in range(adet):
        x, y = g.uniform(-w / 2, w / 2), g.uniform(-d / 2, d / 2)
        hh = h * g.uniform(0.85, 1.12)
        a = g.gauss(0.3, 0.9)
        e = g.uniform(0.03, 0.12)
        u = Vector((math.cos(a) * e, math.sin(a) * e, 0))
        sap = g.choice(["D5.6", "D5.7", "D5.8"])
        P = [Vector((x, y, 0)), Vector((x, y, hh * 0.6)) + u * 0.4, Vector((x, y, hh)) + u * 1.3]
        n.boru(P, 0.011, sap, 3, kapak=False)
        yon = (P[2] - P[1]).normalized() + u * 2.5
        yon.normalize()
        bas = P[2]
        q = yon.to_track_quat('Z', 'Y').to_euler()
        don = tuple(math.degrees(v) for v in q)
        renk = g.choice(["D5.8", "D5.9", "D5.9", "D12.0"])
        n.torna([(0.0, -0.015), (0.034, 0.04), (0.025, 0.08), (0.037, 0.13), (0, 0.24)], renk, 4, bas, don)
        if k % 2 == 0:
            b = g.uniform(0, 6.28)
            n.yaprak_dal((x, y, hh * 0.35), (math.cos(b), math.sin(b), 1.1), 0.34, 0.035, ["D5.7", "D5.9"], 0.5, 0.008)
    n.bitir("Doga", [((0.6, 1, 0.5), 1), ((-1, -0.6, 0.9), 1.1), ((0.1, 1, 0.12), 1)])


@model
def Bugday01():
    bugday("Bugday01", 101, 1.6, 1.6, 64, 0.85)


@model
def Bugday02():
    bugday("Bugday02", 102, 2.4, 0.8, 58, 0.95)


def asma(ad, tohum, L, uzum):
    """Bağ sırası: direkler, teller, kıvrık kütükler, yaprak kütlesi ve salkımlar. Uç uca eklenir (pivot sol ucun direği)."""
    n = Nesne(ad, tohum)
    g = random.Random(tohum)
    for x in (0, L / 2):
        n.kutu((x, 0, 0.8), (0.09, 0.09, 1.6), "D3.7", ust="D3.9")
    for z in (0.75, 1.2, 1.5):
        n.boru([(0, 0, z), (L, 0, z)], 0.01, "D11.3", 3, kapak=False)
    kok = int(L / 1.0)
    for i in range(kok):
        x = (i + 0.5) * L / kok
        n.boru([(x, 0, -0.1), (x + 0.06, 0.03, 0.32), (x, 0, 0.77)], [0.075, 0.055, 0.045], "D3.1", 4, kapak=False)
        for s in (-1, 1):
            n.boru([(x, 0, 0.72), (x + s * 0.2, 0.02, 0.81), (x + s * 0.48, 0, 0.79)], [0.04, 0.032, 0.02], "D3.1", 3, kapak=False)
    for k in range(8):                                   # içteki yaprak öbekleri
        x = (k + 0.5) * L / 8
        n.kure((x, g.uniform(-0.03, 0.03), 1.22 + (0.14 if k % 2 else -0.05) + g.uniform(-0.04, 0.04)), 0.3,
               g.choice(["D1.1", "D1.2"]), 1, (1.05, 0.42, 1.05), (0, g.uniform(-30, 30), 0), 0.2)
    for k in range(26):                                  # dıştaki iri asma yaprakları
        s = 1 if k % 2 else -1
        x = 0.17 + (L - 0.34) * ((k // 2) + g.uniform(0.2, 0.8)) / 13
        z = (1.48, 1.14, 1.34)[(k // 2) % 3] + g.uniform(-0.1, 0.12)
        b = g.uniform(0.37, 0.47)
        p = Vector((x, s * g.uniform(0.13, 0.17), z + b * 0.45))
        d = Vector((g.uniform(-0.6, 0.6), s * g.uniform(0.1, 0.45), -1)).normalized()
        y = d.cross(Vector((0, s, 0.25))).normalized()
        if k % 4 > 1:
            y = -y
        n.yaprak([p, p + d * b * 0.32 - y * b * 0.62, p + d * b * 0.55 - y * b * 0.2, p + d * b * 1.05,
                  p + d * b * 0.4 + y * b * 0.58], g.choice(Y1 + ["D1.3"]), kal=0.01)
    for k in range(int(L * 2.2)):
        x = (k + 0.5) / 2.2 + g.uniform(-0.1, 0.1)
        s = 1 if k % 2 else -1
        c = Vector((x, s * 0.25, g.uniform(0.98, 1.08)))
        for j, (dx, dz) in enumerate(((-0.068, 0.0), (0.072, -0.015), (-0.01, -0.11), (0.02, -0.225))):
            sekizyuz(n, c + Vector((dx, s * (0.02 if j == 2 else 0.0), dz)), 0.09 if j < 3 else 0.072, uzum, 1.2, g.uniform(0, 1.5))
    n.c_kutu((L / 2, 0, 0.8), (L, 0.3, 1.6))
    n.bitir("Doga", [((0.4, 1, 0.35), 1.1), ((-1, -0.6, 0.5), 1.1), ((0.1, 1, 0.1), 2.6, (L * 0.3, 0, 1.0))])


@model
def AsmaSirasi01():
    asma("AsmaSirasi01", 111, 4.0, ["D15.6", "D15.6", "D13.6"])


@model
def AsmaSirasi02():
    asma("AsmaSirasi02", 112, 4.0, ["D15.12", "D1.5", "D13.10"])


def tarh(n, L, W, h=0.14):
    """Sürülmüş toprak sırası: kabarık, uçları alçalan."""
    k = [(-W / 2, -0.02), (-W * 0.3, h), (W * 0.3, h), (W / 2, -0.02)]
    g = n.rng
    xs = [-L / 2, -L / 2 + 0.25, 0.0, L / 2 - 0.25, L / 2]
    P, Y, C = [], [], []
    for i, x in enumerate(xs):
        uc = i in (0, len(xs) - 1)
        for (y, z) in k:
            P.append((x, y * (0.7 if uc else 1), z * 0.15 if uc else z))
    for i in range(len(xs) - 1):
        for j in range(3):
            Y.append((i * 4 + j, i * 4 + 4 + j, i * 4 + 5 + j, i * 4 + 1 + j))
            C.append(g.choice(["D4.1", "D4.2"]) if j == 1 else "D4.0")
    n.ag(P, Y, lambda i: C[i], kapali=False)


def kat_yaprak(n, a, s, orta, uc, gen, renk, kalk=0.04):
    """Ortadan katlı iri yaprak (8 üçgen). a: dip, orta/uc: orta damar, s: yan yön."""
    a, orta, uc = Vector(a), Vector(orta), Vector(uc)
    for q in (-1, 1):
        n.yaprak([a, orta, uc, orta + s * q * gen + Vector((0, 0, kalk))], renk, kal=0.01)


@model
def LahanaSirasi01():
    """Bostan sırası: dört iri lahana; dış yapraklar açılır, göbek sıkı sarılıdır."""
    n = Nesne("LahanaSirasi01", 121)
    g = random.Random(121)
    tarh(n, 2.6, 0.7)
    for i in range(4):
        x = -0.96 + i * 0.64
        with n.yer((x, 0, 0.13), (0, 0, g.uniform(0, 60)), g.uniform(0.92, 1.08)):
            tac_kumesi(n, (0, 0, 0.15), 0.14, ["D1.5", "D15.12", "D15.12"], (1, 1, 0.95), 0.08, 1210 + i)
            for kat, (ad, r, h, c) in enumerate(((5, 0.21, 0.23, ["D1.4", "D1.5"]), (6, 0.33, 0.1, ["D1.2", "D1.3"]))):
                for k in range(ad):
                    a = 2 * math.pi * (k + kat * 0.5) / ad
                    d, s = Vector((math.cos(a), math.sin(a), 0)), Vector((-math.sin(a), math.cos(a), 0))
                    up = Vector((0, 0, 1))
                    kat_yaprak(n, d * 0.06 + up * 0.02, s, d * r * 0.72 + up * h * 0.55, d * r + up * h, r * 0.62,
                               g.choice(c), h * 0.3 + 0.02)
    n.bitir("Doga")


@model
def DomatesSirasi01():
    """Sırıkta domates: çatılı sırıklar, saplar, iri yapraklar ve farklı olgunlukta domatesler."""
    n = Nesne("DomatesSirasi01", 131)
    g = random.Random(131)
    tarh(n, 2.8, 0.7)
    for i in range(4):
        x = -1.05 + i * 0.7
        for s in (-1, 1):
            n.boru([(x, s * 0.28, 0), (x, -s * 0.03, 1.55)], 0.022, "D5.8", 3)
        for s in (-1, 1):
            P = [Vector((x + 0.02, s * 0.25, 0.1)), Vector((x - 0.04, s * 0.18, 0.62)), Vector((x, s * 0.05, 1.36))]
            n.boru(P, [0.02, 0.016, 0.01], "D1.2", 3, kapak=False)
            for k in range(8):
                t = 0.12 + 0.88 * k / 7
                p = P[0].lerp(P[1], t * 2) if t < 0.5 else P[1].lerp(P[2], t * 2 - 1)
                a = k * 2.4 + s
                d = Vector((math.cos(a), math.sin(a) * 0.6 + s * 0.35, 0.2)).normalized()
                n.yaprak_dal(p, d, g.uniform(0.27, 0.35) * (1.1 - t * 0.25), 0.19, Y1, 0.35, 0.008)
            for j, (t, dx) in enumerate(((0.28, 0.09), (0.62, -0.09))):
                p = P[0].lerp(P[1], t * 2) if t < 0.5 else P[1].lerp(P[2], t * 2 - 1)
                q = p + Vector((dx * s, s * 0.09, -0.02 + g.uniform(-0.04, 0.04)))
                yesil = j == 1 and (i + (s > 0)) % 3 == 0
                n.kure(q, 0.055 if yesil else 0.075, "D15.2" if yesil else "D15.0", 1, (1, 1, 0.9))
    n.c_kutu((0, 0, 0.75), (2.5, 0.4, 1.5))
    n.bitir("Doga", [((0.5, 1, 0.35), 1.1), ((-1, -0.6, 0.5), 1.1), ((0.1, 1, 0.1), 2.2, (0.3, 0, 0.8))])


def bal_kabagi(n, c, s, don):
    """Dilimli turuncu kabak ve sapı."""
    with n.yer(c, don, s):
        kenar = 10
        halka = ((0.09, 0.0), (0.155, 0.075), (0.105, 0.16))
        P = []
        for r, z in halka:
            for i in range(kenar):
                rr = r * (1.0 if i % 2 == 0 else 0.8)
                P.append((math.cos(2 * math.pi * i / kenar) * rr, math.sin(2 * math.pi * i / kenar) * rr, z))
        ust = len(P)
        P.append((0, 0, 0.14))
        Y = []
        for j in range(2):
            for i in range(kenar):
                Y.append((j * kenar + i, j * kenar + (i + 1) % kenar, (j + 1) * kenar + (i + 1) % kenar, (j + 1) * kenar + i))
        Y += [(2 * kenar + i, 2 * kenar + (i + 1) % kenar, ust) for i in range(kenar)]
        fs = n.ag(P, Y, "D12.1", kapali=False)
        for k, f in enumerate(fs):
            n.boya([f], "D12.1" if (k % kenar) % 4 < 2 else "D13.1")
        n.boru([(0, 0, 0.13), (0.025, 0.0, 0.215)], [0.026, 0.016], "D1.1", 3)


@model
def KabakSirasi01():
    """Yerde yayılan kabak bitkisi: kalın sürgünler, geniş yapraklar, sarı çiçek ve iri kabaklar."""
    n = Nesne("KabakSirasi01", 141)
    g = random.Random(141)
    tarh(n, 2.8, 1.0, 0.1)
    kabaklar = [(-0.95, 0.1, 1.5), (-0.2, -0.18, 1.9), (0.62, 0.16, 1.7), (1.1, -0.22, 1.1)]
    for x, y, s in kabaklar:
        bal_kabagi(n, (x, y, 0.07), s, (g.uniform(-8, 8), g.uniform(-8, 8), g.uniform(0, 360)))
    for j, y0 in enumerate((-0.05, 0.05)):
        P = [(-1.35 + i * 0.45, y0 + 0.28 * math.sin(i * 1.9 + j * 3), 0.13 + 0.03 * math.sin(i * 2)) for i in range(7)]
        n.boru(P, 0.022, "D1.2", 3)
    say = 0
    for i in range(8):
        for s in (-1, 1):
            p = Vector((-1.3 + i * 0.365, s * 0.12 + g.uniform(-0.06, 0.06), 0.12))
            if any(math.hypot(p.x - a, p.y + s * 0.2 - b) < 0.15 * k for a, b, k in kabaklar):
                continue
            d = Vector((g.uniform(-0.4, 0.4), s * g.uniform(0.6, 1.0), 0))
            u = p + d * 0.24 + Vector((0, 0, g.uniform(0.18, 0.32)))
            serit(n, p, u, 0.03, "D1.3")
            r = g.uniform(0.17, 0.23)
            ex, ey, a0 = g.uniform(-0.25, 0.25), g.uniform(-0.25, 0.25), g.uniform(0, 1)
            K = [u + Vector((math.cos(a0 + k * 1.047) * r, math.sin(a0 + k * 1.047) * r,
                             0.03 + math.cos(a0 + k * 1.047) * r * ex + math.sin(a0 + k * 1.047) * r * ey)) for k in range(6)]
            renk, alt = g.choice(Y2), g.choice(Y1)
            for k in range(6):                                  # ortası çukur geniş yaprak
                n.yaprak([u, K[k], K[(k + 1) % 6]], alt if k % 2 else renk, kal=0.01)
            say += 1
    for (x, y) in ((-0.6, 0.36), (0.25, 0.42), (-1.2, -0.34)):
        serit(n, (x, y, 0.06), (x, y, 0.25), 0.03, "D1.3")
        with n.yer((x, y, 0.25), (g.uniform(-25, 25), g.uniform(-25, 25), 0)):
            yildiz(n, 0.11, 5, "D12.1", ic=0.62, cukur=0.45)
            gobek_konisi(n, 0.03, 0.035, "D12.0", 3, 0.005)
    n.bitir("Doga")


# ---------------------------------------------------------------- Tarla blokları
# Buğday blokları (TarlaBugday01-03) MeydanEsya.py dosyasındadır.
def aycicegi_sirasi(ad, tohum, adet):
    """1,7 m aralıklı ayçiçeği sırası; hepsi +Y'ye bakar."""
    n = Nesne(ad, tohum)
    g = random.Random(tohum)
    for i in range(adet):
        x = (i - (adet - 1) / 2) * 1.7
        h = g.uniform(1.74, 1.9)
        uc = Vector((x + g.uniform(-0.06, 0.06), 0.0, h))
        n.boru([(x, 0, -0.1), (x + g.uniform(-0.05, 0.05), -0.07, h * 0.55), uc - Vector((0, 0.04, 0))], [0.05, 0.042, 0.03],
               "D1.2", 3, kapak=False)
        with n.yer(uc + Vector((0, 0.04, 0)), (-74 + g.uniform(-6, 6), 0, g.uniform(-12, 12))):
            yildiz(n, 0.34, 12, "D12.0", "D1.3", ic=0.66, cukur=0.14)
            K = [(math.cos(k * math.pi / 4) * 0.16, math.sin(k * math.pi / 4) * 0.16, 0.008) for k in range(8)]
            K.append((0, 0, 0.085))
            n.ag(K, [(k, (k + 1) % 8, 8) for k in range(8)], "D12.14", kapali=False)
        for k, z in enumerate((0.45, 0.75, 1.05, 1.35, 1.6)):
            yon = -1 if (k + i) % 2 else 1
            d = Vector((yon * 1.0, g.uniform(-0.85, 0.85), 0)).normalized()
            s = Vector((-d.y, d.x, 0))
            p = Vector((x, -0.05, z))
            L = g.uniform(0.82, 0.92) * (1.05 - k * 0.07)
            kat_yaprak(n, p, s, p + d * L * 0.55 + Vector((0, 0, 0.1)), p + d * L + Vector((0, 0, -0.08)), L * 0.4,
                       g.choice(["D1.1", "D1.2", "D1.3"]), 0.02)
    n.bitir("Doga", [((0.5, 1, 0.3), 1.2), ((-1, -0.75, 0.6), 1.1), ((0.1, 1, 0.12), 1.2)])


@model
def TarlaAycicegi01():
    """6,8 m'lik ayçiçeği sırası: dört bitki."""
    aycicegi_sirasi("TarlaAycicegi01", 211, 4)


@model
def TarlaAycicegi02():
    """Tek ayçiçeği: sıraya sığmayan yerler için."""
    aycicegi_sirasi("TarlaAycicegi02", 212, 1)

calistir()
