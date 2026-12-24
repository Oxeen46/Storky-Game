# Storky · Küçük eşyalar: meyve tezgâhı, sulama kabı, teslimat panosu, kartpostallar, adres işaretleri, dalga (Oturum 26).
# Çalıştırma: blender -b --factory-startup -P YeniEsya.py -- [Ad1 Ad2 ...]
exec(open(r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\Kaynak\Blender\KaliteKiti.py", encoding="utf-8").read())

YAPRAK = ["D1.0", "D1.1", "D1.2", "D1.3"]


# ---------------------------------------------------------------- Ortak: renkli yüzeyden resim
class Resim:
    """Düz yüzeye katman katman renkli çokgen çizer (kartpostal, adres fişi). Yüz +Y'ye bakar (yon=-1: -Y).
    x: önden bakana göre 0 sol - 1 sağ; z: 0 alt - 1 üst."""

    def __init__(s, n, W, H, y=0.0, adim=0.0012, yon=1):
        s.n, s.W, s.H, s.y, s.adim, s.yon = n, W, H, y, adim, yon

    def ciz(s, P, renk):
        s.y += s.adim
        Q = [Vector(((0.5 - x) * s.W * s.yon, s.y * s.yon, (z - 0.5) * s.H)) for x, z in P]
        alan = sum(a.x * b.z - b.x * a.z for a, b in zip(Q, Q[1:] + Q[:1]))
        if alan * s.yon > 0:
            Q.reverse()
        s.n.ag(Q, [tuple(range(len(Q)))], renk, kapali=False)

    def dik(s, x0, x1, z0, z1, renk):
        s.ciz([(x0, z0), (x1, z0), (x1, z1), (x0, z1)], renk)

    def daire(s, x, z, r, renk, k=12, basik=1.0):
        o = s.H / s.W
        s.ciz([(x + math.cos(2 * math.pi * i / k) * r * o, z + math.sin(2 * math.pi * i / k) * r * basik) for i in range(k)], renk)

    def bulut(s, x, z, w, renk="D13.7"):
        s.ciz([(x - w / 2, z), (x - w * 0.3, z + w * 0.28), (x, z + w * 0.4), (x + w * 0.32, z + w * 0.24), (x + w / 2, z)], renk)

    def ev(s, x, z, w, h, duvar, cati="D8.2", pencere="D9.1"):
        s.dik(x, x + w, z, z + h, duvar)
        s.ciz([(x - w * 0.12, z + h), (x + w / 2, z + h + w * 0.75), (x + w * 1.12, z + h)], cati)
        s.dik(x + w * 0.2, x + w * 0.4, z + h * 0.35, z + h * 0.75, pencere)
        s.dik(x + w * 0.6, x + w * 0.8, z + h * 0.35, z + h * 0.75, pencere)


def yuvarlak(W, H, r, k=3):
    P = []
    for cx, cz, a0 in ((W / 2 - r, H / 2 - r, 0), (-W / 2 + r, H / 2 - r, 90), (-W / 2 + r, -H / 2 + r, 180), (W / 2 - r, -H / 2 + r, 270)):
        for i in range(k + 1):
            a = math.radians(a0 + 90 * i / k)
            P.append((cx + math.cos(a) * r, cz + math.sin(a) * r))
    return P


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


def iri(n, c, r, renk, boy=1.0, don=(0, 0, 0), kenar=6, uc=1.0):
    """İri, yuvarlak tek meyve (30 üçgen; kenar=5: 25). boy: yükseklik oranı, uc: üst halkanın genişliği."""
    z = r * boy
    n.torna([(r * 0.72, -z * 0.62), (r, z * 0.05), (r * 0.68 * uc, z * 0.68), (0, z * 0.9)], renk, kenar, c, don, acik=True)


# ---------------------------------------------------------------- Meyve tezgâhı
@model
def MeyveTezgahi01():
    """2,8 x 2,3 m pazar tezgâhı. Kasalarda üstte tek kat iri meyve, altı tek renk dolgu. Tente ayrı parça (Tente)."""
    n = Nesne("MeyveTezgahi01", 17)
    g = n.rng
    W = 2.6
    for sx in (-1, 1):                                                  # ayaklar ve tente direkleri
        blok(n, (sx * (W / 2 - 0.05), -0.45, 1.22), (0.09, 0.09, 2.44), "D3.3", at="z-")
        blok(n, (sx * (W / 2 - 0.05), 0.64, 1.09), (0.075, 0.075, 2.18), "D3.4", at="z-")
        blok(n, (sx * (W / 2 - 0.05), 0.05, 0.28), (0.06, 1.1, 0.08), "D3.3")
        n.boru([(sx * (W / 2 - 0.05), 0.68, 2.14), (sx * (W / 2 - 0.05), -0.5, 2.40)], 0.03, "D3.4", 4)
    blok(n, (0, 0.5, 0.28), (W, 0.05, 0.08), "D3.3", at="x- x+")
    for i in range(4):                                                  # alt raf
        blok(n, (0, -0.36 + i * 0.22, 0.34), (W - 0.06, 0.2, 0.035), ["D3.4", "D3.5"])
    eg = 20                                                             # eğimli tezgâh, iki sıra kasa

    def kasa(x, y, z, w, d, icerik):
        with n.yer((x, y, z), (-eg, 0, 0)):
            for s in (-1, 1):
                blok(n, (0, s * d / 2, 0.075), (w, 0.02, 0.13), ["D3.4", "D3.5"], at="z-")
                blok(n, (s * w / 2, 0, 0.075), (0.02, d, 0.13), ["D3.4", "D3.5"], at="z- y- y+")
            tur, renk, r, (nx, ny), dolgu = icerik
            blok(n, (0, 0, 0.056), (w - 0.03, d - 0.03, 0.09), dolgu, at="x- x+ y- y+")          # meyve altı dolgu ve taban
            for i in range(nx):
                for j in range(ny):
                    xx = (i - (nx - 1) / 2) * (w - 0.04) / nx + g.uniform(-0.006, 0.006)
                    yy = (j - (ny - 1) / 2) * (d - 0.03) / ny + g.uniform(-0.006, 0.006)
                    k = (g.uniform(-9, 9), g.uniform(-9, 9), g.uniform(0, 60))
                    if tur == "yuvarlak":
                        iri(n, (xx, yy, 0.145), r, renk, 1.0, k, 5)
                    elif tur == "limon":
                        iri(n, (xx, yy, 0.14), r, renk, 1.45, (90 + k[0], 0, k[2] - 30), 5, 0.75)
                    else:                                                      # uzun sebze: yatık, ucu incelen
                        uzun, uc = (d / 2 - 0.035, 0.75) if tur != "havuc" else (d / 2 - 0.03, 0.2)
                        n.silindir((xx, yy - uzun, 0.135), (xx + k[0] * 0.002, yy + uzun, 0.14), r, renk, 5, r2=r * uc, kapak=(tur != "patlican", True))
                        sap = "D15.13"
                        if tur != "biber":
                            n.torna([(r * 0.6, 0), (0, 0.05)], sap, 4, (xx, yy - uzun, 0.135), (90, 0, 0), acik=True)
    on = [("yuvarlak", "D15.1", 0.083, (3, 3), "D3.2"), ("yuvarlak", "D15.3", 0.083, (3, 3), "D3.2"),
          ("yuvarlak", "D15.2", 0.083, (3, 3), "D3.2"), ("yuvarlak", "D15.0", 0.08, (3, 3), "D3.2")]
    arka = [("limon", "D15.4", 0.058, (4, 3), "D3.2"), ("patlican", "D15.7", 0.06, (4, 1), "D3.2"),
            ("biber", "D15.11", 0.045, (5, 2), "D3.2"), ("havuc", "D15.10", 0.042, (6, 1), "D3.2")]
    for i in range(4):
        x = -0.945 + i * 0.63
        kasa(x, 0.36, 0.74, 0.61, 0.5, on[i])
        kasa(x, -0.13, 0.94, 0.61, 0.46, arka[i])
    for s in (-1, 1):                                                   # tezgâh yanları ve önü
        n.prizma([(0.62, 0.42), (0.62, 0.78), (-0.37, 1.14), (-0.42, 1.14), (-0.42, 0.42)], 0.035, "D3.4", 'x', (s * (W / 2 - 0.01), 0, 0))
    for i in range(3):
        blok(n, (0, 0.63, 0.48 + i * 0.115), (W + 0.04, 0.035, 0.105), ["D9.12", "D9.13", "D9.12"][i])
    blok(n, (0, 0.1, 0.62), (W - 0.06, 1.0, 0.04), "D3.2", at="x- x+")
    blok(n, (0, -0.40, 1.05), (W, 0.035, 0.22), "D3.4")
    blok(n, (0, 0.12, 2.2), (W, 0.05, 0.05), "D3.3")          # asılı muzlar ve terazi
    for x in (-0.95, -0.7, -0.45):
        n.boru([(x, 0.12, 2.18), (x, 0.12, 1.98)], 0.008, "D5.8", 3, kapak=False)
        for k in range(4):
            c, s_ = math.cos(k * 1.57), math.sin(k * 1.57)
            n.boru([(x + 0.015 * c, 0.12 + 0.015 * s_, 1.99), (x + 0.085 * c, 0.12 + 0.085 * s_, 1.92), (x + 0.075 * c, 0.12 + 0.075 * s_, 1.82)], [0.02, 0.038, 0.008], "D15.5", 3)
    n.boru([(0.75, 0.12, 2.18), (0.75, 0.12, 2.0)], 0.008, "D11.3", 3, kapak=False)
    n.torna([(0.12, -0.02), (0.13, 0), (0.12, 0.02)], "D13.0", 10, (0.75, 0.12, 1.88), (-90, 0, 0))
    n.torna([(0.1, 0.022), (0, 0.024)], "D7.5", 10, (0.75, 0.12, 1.88), (-90, 0, 0), acik=True)
    blok(n, (0.77, 0.148, 1.905), (0.012, 0.006, 0.08), "D11.0", (0, 30, 0), "y-")
    for a in (0, 120, 240):
        a = math.radians(a)
        n.boru([(0.75, 0.12, 1.76), (0.75 + math.cos(a) * 0.16, 0.12 + math.sin(a) * 0.16, 1.55)], 0.006, "D11.4", 3, kapak=False)
    n.torna([(0.06, 1.49), (0.14, 1.51), (0.18, 1.56), (0.17, 1.56), (0.13, 1.525), (0, 1.51)], "D11.5", 9, (0.75, 0.12, 0), acik=True)
    for k in range(3):
        iri(n, (0.75 + 0.06 * math.cos(k * 2.1), 0.12 + 0.06 * math.sin(k * 2.1), 1.575), 0.055, "D15.6", 1.0, (0, 0, k * 40), 5)
    for (x, y, d, ad) in ((-0.95, 1.0, 6, "Karpuz"), (0.92, 0.98, -8, "Kabak")):      # yerdeki kasalar
        with n.yer((x, y, 0), (0, 0, d)):
            w, dd, h = 0.72, 0.46, 0.22
            for z in (0.055, 0.165):
                for s in (-1, 1):
                    blok(n, (0, s * dd / 2, z), (w, 0.02, 0.09), ["D3.4", "D3.5"])
                    blok(n, (s * w / 2, 0, z), (0.02, dd, 0.09), ["D3.4", "D3.5"], at="y- y+")
            blok(n, (0, 0, 0.02), (w, dd, 0.02), "D3.2", at="z-")
            for i in range(2):                                            # karpuz (çizgili) ve kabak
                xx = (i - 0.5) * 0.33
                if ad == "Karpuz":
                    n.torna([(0.06, 0.03), (0.14, 0.09), (0.16, 0.18), (0.13, 0.27), (0, 0.32)], ["D15.8", "D15.8", "D15.8", "D15.8"], 8, (xx, 0, 0), (0, 0, g.uniform(0, 45)))
                    for k in range(3):
                        a = g.uniform(0, 1) + k * 2.1
                        with n.yer((xx, 0, 0), (0, 0, math.degrees(a))):
                            n.ag([(0.166, -0.02, 0.18), (0.135, 0.015, 0.275), (0.01, 0, 0.333), (0.135, -0.015, 0.275)], [(0, 1, 2, 3)], "D15.13", kapali=False)
                else:
                    n.torna([(0.09, 0.03), (0.16, 0.08), (0.155, 0.17), (0.08, 0.22), (0, 0.19)], "D15.10", 9, (xx, 0, 0), (g.uniform(-6, 6), 0, g.uniform(0, 45)))
                    n.silindir((xx, 0, 0.18), (xx + 0.02, 0, 0.27), 0.022, "D15.13", 4)
    # tente: çizgili, sarkık kumaş ve dilimli etek
    n.parca("Tente", (0, -0.5, 2.44))
    m, k = 10, 3
    G = []
    for j in range(k + 1):
        t = j / k
        G.append([(W / 2 + 0.12 - i * (W + 0.24) / (m * 2), -0.56 + 1.62 * t, 2.47 - 0.31 * t - 0.05 * math.sin(math.pi * t)) for i in range(0, m * 2 + 1, 2)])
    n.bez(G, lambda i, j: "D13.0" if j % 2 else "D7.5", 0.02)
    for i in range(m):
        x1, x0 = W / 2 + 0.12 - i * (W + 0.24) / m, W / 2 + 0.12 - (i + 1) * (W + 0.24) / m
        P = [(x0, 0), (x0, -0.12)] + [(x0 + (x1 - x0) * t, -0.12 - 0.07 * math.sin(math.pi * t)) for t in (0.3, 0.7)] + [(x1, -0.12), (x1, 0)]
        n.prizma(P, 0.02, "D13.0" if i % 2 else "D7.5", 'y', (0, 1.06, 2.165))
    n.govde()
    n.c_kutu((0, 0.1, 0.55), (W + 0.1, 1.1, 1.1))
    n.c_kabuk([(x, y, z) for x in (-W / 2 - 0.12, W / 2 + 0.12) for y, z in ((-0.56, 2.49), (-0.56, 2.4), (1.07, 2.17), (1.07, 2.0))])
    for s in (-1, 1):
        n.c_kutu((s * (W / 2 - 0.05), -0.45, 1.7), (0.1, 0.1, 1.5))
        n.c_kutu((s * (W / 2 - 0.05), 0.64, 1.6), (0.1, 0.1, 1.2))
    n.bitir("Dekor", [((0.5, 1, 0.4), 1.1), ((-0.9, -1, 0.5), 1.1), ((0.1, 1, 0.12), 0.95)], True)


# ---------------------------------------------------------------- Ekmek tezgâhı
@model
def EkmekTezgahi01():
    """2,0 x 1,0 m ekmek tezgâhı (Oturum 44): sepette baget, tepside yuvarlak ekmek ve kruvasan, arkada kalıp ekmekler."""
    n = Nesne("EkmekTezgahi01", 44)
    g = n.rng
    W, KABUK, IC = 2.0, "D15.14", "D15.15"
    for sx in (-1, 1):                                                  # direkler ve yan çerçeve
        blok(n, (sx * (W / 2 - 0.045), -0.44, 1.17), (0.08, 0.08, 2.34), "D3.3", at="z-")
        blok(n, (sx * (W / 2 - 0.045), 0.46, 1.04), (0.07, 0.07, 2.08), "D3.4", at="z-")
        n.boru([(sx * (W / 2 - 0.045), 0.50, 2.05), (sx * (W / 2 - 0.045), -0.48, 2.31)], 0.028, "D3.4", 4)
        for i in range(4):                                              # yan tahtalar
            blok(n, (sx * (W / 2 - 0.05), -0.30 + i * 0.205, 0.43), (0.03, 0.195, 0.66), ["D3.4", "D3.5"][i % 2], at="z-")
    for i in range(9):                                                  # ön tahtalar
        blok(n, (-W / 2 + 0.115 + i * (W - 0.23) / 8, 0.455, 0.43), ((W - 0.23) / 8 - 0.012, 0.03, 0.66), ["D3.5", "D3.4"][i % 2], at="z- y-")
    blok(n, (0, 0.475, 0.12), (W - 0.10, 0.03, 0.07), "D3.3", at="y-")
    blok(n, (0, 0.02, 0.785), (W + 0.10, 1.04, 0.05), "D3.4")           # tezgâh
    n.bez([[(W / 2 - 0.16 - i * (W - 0.32) / 8, y, z) for i in range(9)] for y, z in ((0.10, 0.813), (0.545, 0.813), (0.553, 0.62))],
          lambda i, j: "D13.7" if (i + j) % 2 else "D13.1", 0.008)      # örtü
    blok(n, (0.16, -0.20, 0.93), (1.50, 0.22, 0.03), "D3.5")            # arka raf
    for x in (-0.55, 0.16, 0.87):
        blok(n, (x, -0.20, 0.865), (0.05, 0.18, 0.11), "D3.3", at="z- z+")

    # Baget sepeti
    n.torna([(0.13, 0.81), (0.155, 0.92), (0.165, 1.08), (0.178, 1.10), (0.165, 1.12), (0.14, 1.06), (0, 1.05)], ["D5.6", "D5.7", "D5.9", "D5.9", "D5.6", "D5.6"], 12, (-0.76, -0.10, 0), acik=True)
    for i in range(7):
        a = i * 1.047 if i else 0
        r = 0.085 if i else 0
        with n.yer((-0.76 + r * math.cos(a), -0.10 + r * math.sin(a), 0.98), (math.degrees(-0.16 * math.sin(a)) if i else 3, math.degrees(0.16 * math.cos(a)) if i else 0, g.uniform(0, 60))):
            n.torna([(0.020, 0), (0.036, 0.05), (0.038, 0.38), (0.028, 0.46), (0, 0.49)], KABUK, 6, acik=True)
            for k in range(3):                                          # çizikler
                n.ag([(0.038, -0.012, 0.16 + k * 0.10), (0.0385, 0.014, 0.19 + k * 0.10), (0.038, 0.004, 0.215 + k * 0.10), (0.037, -0.018, 0.185 + k * 0.10)], [(0, 1, 2, 3)], IC, kapali=False)

    def tepsi(x, y, w, d):
        blok(n, (x, y, 0.830), (w, d, 0.018), "D3.1", at="z-")
        for s_ in (-1, 1):
            blok(n, (x, y + s_ * d / 2, 0.845), (w + 0.03, 0.022, 0.05), "D3.2", at="z-")
            blok(n, (x + s_ * w / 2, y, 0.845), (0.022, d - 0.022, 0.05), "D3.2", at="z- y- y+")
    tepsi(-0.10, 0.27, 0.66, 0.42)                                      # yuvarlak ekmekler
    for i in range(3):
        for j in range(2):
            x, y = -0.31 + i * 0.21, 0.17 + j * 0.20
            with n.yer((x, y, 0.838), (0, 0, g.uniform(0, 90))):
                n.torna([(0.075, 0), (0.096, 0.030), (0.078, 0.072), (0.035, 0.094), (0, 0.098)], KABUK, 9, acik=True)
                for d in (0, 90):
                    with n.yer((0, 0, 0), (0, 0, d)):
                        n.ag([(-0.055, 0, 0.089), (0, -0.011, 0.103), (0.055, 0, 0.089), (0, 0.011, 0.103)], [(0, 1, 2, 3)], IC, kapali=False)
    tepsi(0.62, 0.27, 0.58, 0.42)                                       # kruvasanlar
    for i in range(3):
        for j in range(2):
            with n.yer((0.44 + i * 0.18, 0.18 + j * 0.19, 0.868), (0, 0, g.uniform(-25, 25) + (180 if j else 0))):
                P = [(0.070 * math.sin(math.radians(a)), 0.055 - 0.070 * math.cos(math.radians(a)), 0) for a in (-92, -55, -18, 18, 55, 92)]
                n.boru(P, [0.009, 0.026, 0.038, 0.038, 0.026, 0.009], KABUK, 6)
                for a in (-37, 0, 37):
                    q = math.radians(a)
                    with n.yer((0.070 * math.sin(q), 0.055 - 0.070 * math.cos(q), 0), (0, 0, a)):
                        n.ag([(-0.006, -0.026, 0.022), (0.006, -0.026, 0.022), (0.006, 0.026, 0.027), (-0.006, 0.026, 0.027)], [(0, 1, 2, 3)], "D5.6", kapali=False)
    for i in range(6):                                                  # raftaki kalıp ekmekler
        x = -0.43 + i * 0.235
        P = [(0.068, 0), (0.076, 0.075), (0.066, 0.115), (0.030, 0.135), (-0.030, 0.135), (-0.066, 0.115), (-0.076, 0.075), (-0.068, 0)]
        n.prizma(P, 0.19, KABUK, 'y', (x, -0.20, 0.945), (0, 0, g.uniform(-4, 4)))
        n.ag([(x - 0.012, -0.12, 1.0815), (x + 0.012, -0.12, 1.0815), (x + 0.012, -0.28, 1.0815), (x - 0.012, -0.28, 1.0815)], [(0, 3, 2, 1)], IC, kapali=False)
    with n.yer((0, 0.50, 1.80)):                                        # ekmek biçimli tabela
        n.torna([(0.02, -0.21), (0.085, -0.15), (0.10, 0), (0.085, 0.15), (0.02, 0.21)], KABUK, 10, (0, 0, 0), (0, 90, 0), olcek=(1, 0.45))
        for x in (-0.10, 0, 0.10):
            n.ag([(x - 0.045, 0.047, -0.045), (x - 0.02, 0.049, -0.05), (x + 0.045, 0.047, 0.045), (x + 0.02, 0.049, 0.05)], [(0, 1, 2, 3)], IC, kapali=False)
        for x in (-0.14, 0.14):
            n.boru([(x, 0, 0.07), (x, 0, 0.25)], 0.006, "D11.2", 4, kapak=False)
    # tente: çizgili, sarkık kumaş ve dilimli etek
    n.parca("Tente", (0, -0.5, 2.34))
    m, k = 8, 3
    G = []
    for j in range(k + 1):
        t = j / k
        G.append([(W / 2 + 0.12 - i * (W + 0.24) / (m * 2), -0.56 + 1.36 * t, 2.38 - 0.34 * t - 0.05 * math.sin(math.pi * t)) for i in range(0, m * 2 + 1, 2)])
    n.bez(G, lambda i, j: "D13.1" if j % 2 else "D7.5", 0.02)
    for i in range(m):
        x1, x0 = W / 2 + 0.12 - i * (W + 0.24) / m, W / 2 + 0.12 - (i + 1) * (W + 0.24) / m
        P = [(x0, 0), (x0, -0.10)] + [(x0 + (x1 - x0) * t, -0.10 - 0.07 * math.sin(math.pi * t)) for t in (0.25, 0.5, 0.75)] + [(x1, -0.10), (x1, 0)]
        n.prizma(P, 0.02, "D13.1" if i % 2 else "D7.5", 'y', (0, 0.80, 2.045))
    n.govde()
    n.c_kutu((0, 0.02, 0.53), (W + 0.1, 1.04, 1.06))
    n.c_kabuk([(x, y, z) for x in (-W / 2 - 0.12, W / 2 + 0.12) for y, z in ((-0.56, 2.40), (-0.56, 2.31), (0.81, 2.05), (0.81, 1.90))])
    for s_ in (-1, 1):
        n.c_kutu((s_ * (W / 2 - 0.045), -0.44, 1.7), (0.1, 0.1, 1.3))
        n.c_kutu((s_ * (W / 2 - 0.045), 0.46, 1.55), (0.1, 0.1, 1.0))
    n.bitir("Dekor", [((0.5, 1, 0.4), 1.1), ((-0.9, -1, 0.5), 1.1), ((0.1, 1, 0.12), 0.95)], True)


# ---------------------------------------------------------------- Sulama kabı
def sulama(ad, tohum, govde, koyu, kulp, uzun=False):
    n = Nesne(ad, tohum)
    if not uzun:                                                         # basık, oval gövde, ağzının önü yarım kapaklı
        n.torna([(0.145, 0), (0.155, 0.012), (0.155, 0.04), (0.148, 0.05), (0.135, 0.25), (0.145, 0.262), (0.14, 0.275)], [koyu, koyu, koyu, govde, koyu, koyu], 18, olcek=(0.86, 1.12), kapak=(True, False))
        n.torna([(0.14, 0.275), (0.125, 0.27), (0.125, 0.08), (0, 0.08)], [koyu, "D11.1", "D9.12"], 18, olcek=(0.86, 1.12), acik=True)
        k = 8
        K = [(math.cos(math.pi * i / k) * 0.12, math.sin(math.pi * i / k) * 0.157, 0.272) for i in range(k + 1)]
        n.ag(K + [(0, 0.08, 0.335)], [(i, i + 1, k + 1) for i in range(k)] + [(k, 0, k + 1), tuple(range(k, -1, -1))], govde)
        n.boru([(0, 0.15, 0.07), (0, 0.27, 0.14), (0, 0.42, 0.36)], [0.04, 0.034, 0.024], govde, 10)
        uc, yon = Vector((0, 0.42, 0.36)), 35
        n.boru([(0, 0.155, 0.25), (0, 0.31, 0.22)], 0.01, koyu, 5)
        n.boru([(0, 0.08, 0.32), (0, 0.04, 0.42), (0, -0.05, 0.455), (0, -0.14, 0.42), (0, -0.16, 0.3), (0, -0.152, 0.262)], 0.019, kulp, 8)
        n.boru([(0, -0.155, 0.22), (0, -0.24, 0.235), (0, -0.27, 0.16), (0, -0.23, 0.08), (0, -0.16, 0.06)], 0.018, kulp, 8)
    else:                                                                # bombeli gövde, kuğu boyunlu ağız
        n.torna([(0.11, 0), (0.135, 0.015), (0.155, 0.08), (0.158, 0.14), (0.135, 0.21), (0.09, 0.255), (0.08, 0.28), (0.095, 0.31), (0.09, 0.316)], [koyu, govde, govde, govde, govde, koyu, koyu, koyu], 18, kapak=(True, False))
        n.torna([(0.09, 0.316), (0.07, 0.28), (0.07, 0.2), (0, 0.2)], [koyu, "D11.1", "D9.12"], 18, acik=True)
        n.halka(0.15, 0.163, 0.1, 0.118, koyu, 18)
        n.boru([(0, 0.13, 0.07), (0, 0.25, 0.1), (0, 0.33, 0.24), (0, 0.4, 0.42), (0, 0.47, 0.47)], [0.036, 0.03, 0.024, 0.02, 0.018], govde, 10)
        uc, yon = Vector((0, 0.47, 0.47)), 60
        n.boru([(0, 0.09, 0.29), (0, 0.34, 0.31)], 0.009, koyu, 5)
        n.boru([(0, 0.06, 0.31), (0, 0.04, 0.4), (0, -0.07, 0.45), (0, -0.19, 0.4), (0, -0.235, 0.27), (0, -0.2, 0.14), (0, -0.15, 0.1)], 0.018, kulp, 8)
    with n.yer(uc, (-yon, 0, 0)):                                        # süzgeç başı
        n.torna([(0.02, -0.02), (0.024, 0.02), (0.06, 0.075), (0.066, 0.085), (0.06, 0.092)], [koyu, govde, koyu, koyu], 14, acik=True)
        n.torna([(0.06, 0.09), (0.03, 0.102), (0, 0.105)], "D11.9" if uzun else "D11.4", 14, acik=True)
        for i in range(8):
            a = 2 * math.pi * i / 8
            n.kure((math.cos(a) * 0.036, math.sin(a) * 0.036, 0.1), 0.006, "D11.0", 1)
        n.kure((0, 0, 0.105), 0.006, "D11.0", 1)
    n.c_kutu((0, 0, 0.16), (0.3, 0.34, 0.32))
    n.bitir("Dekor", [((1, 0.5, 0.5), 1.1), ((-0.8, -0.9, 0.9), 1.1), ((1, 0.15, 0.15), 1.1)])


@model
def SulamaKabi01():
    sulama("SulamaKabi01", 18, "D9.8", "D9.7", "D3.4")


@model
def SulamaKabi02():
    sulama("SulamaKabi02", 19, "D11.7", "D11.9", "D11.10", True)


# ---------------------------------------------------------------- Teslimat panosu
@model
def TeslimatPanosu01():
    """Cargo Yard panosu, 3,5 m: çatılı ahşap çerçeve, mantar yüzey, iğnelenmiş resimli adres fişleri, paket rafı."""
    n = Nesne("TeslimatPanosu01", 20)
    X, zb, H, W = 1.45, 0.72, 1.35, 2.72
    for s in (-1, 1):
        n.kutu((s * X, 0, 0.1), (0.36, 0.42, 0.3), "D6.8", pah=0.04)
        n.kutu((s * X, 0, 1.28), (0.17, 0.17, 2.3), "D3.3", pah=0.025)
        n.kutu((s * X, 0, 0.3), (0.23, 0.23, 0.12), "D3.2", pah=0.02)
        for t in (-1, 1):
            n.boru([(s * X, t * 0.07, 2.0), (s * X, t * 0.36, 2.36)], 1.0, "D3.4", kesit=[(-0.035, -0.035), (0.035, -0.035), (0.035, 0.035), (-0.035, 0.035)], yukari=(1, 0, 0))
        n.kutu((s * X, 0, 2.4), (0.13, 0.9, 0.1), "D3.4", pah=0.015)
    n.kutu((0, 0, zb + H / 2), (W, 0.08, H), "D5.7")                     # mantar yüzey, arkası tahta
    for i in range(6):
        n.kutu((0, -0.05, zb + (i + 0.5) * H / 6), (W, 0.03, H / 6 - 0.012), ["D3.3", "D3.4", "D3.2"], pah=0.008)
    for z in (zb - 0.02, zb + H + 0.02):
        n.kutu((0, 0.02, z), (W + 0.02, 0.17, 0.13), "D3.4", pah=0.02)
    for s in (-1, 1):
        n.kutu((s * (W / 2 - 0.03), 0.02, zb + H / 2), (0.1, 0.15, H), "D3.4", pah=0.018)
    KR = ["D8.1", "D8.2", "D8.3"]                                        # çatı kirişlere oturur
    y0, z0, z1 = 0.56, 2.36, 2.80
    for s in (1, -1):
        n.kiremit((s * 1.75, s * y0, z0), (-s * 1.75, s * y0, z0), (-s * 1.75, 0, z1), (s * 1.75, 0, z1), 4, 0.27, KR, 0.04)
        n.ag([(s * 1.75, s * y0, z0 - 0.02), (-s * 1.75, s * y0, z0 - 0.02), (-s * 1.75, 0, z1 - 0.02), (s * 1.75, 0, z1 - 0.02)], [(3, 2, 1, 0)], "D3.3", kapali=False)
        n.kutu((0, s * y0, z0 - 0.02), (3.5, 0.04, 0.08), "D3.4", pah=0.01)
        n.prizma([(-y0 + 0.04, 0), (y0 - 0.04, 0), (0, z1 - z0 - 0.04)], 0.06, "D3.4", 'x', (s * X, 0, z0 - 0.02))
    n.mahya([(-1.78, 0, z1 + 0.03), (1.78, 0, z1 + 0.03)], 0.075, "D8.1", 0.3)
    # adres fişleri: ev resmi ve sembol, hepsi farklı (yazı yok)
    evler = [("D10.3", "D8.2", "D13.0"), ("D7.5", "D9.2", "D13.2"), ("D10.0", "D8.3", "D9.2"), ("D10.2", "D6.12", "D9.7"),
             ("D10.4", "D8.2", "D13.6"), ("D7.13", "D9.7", "D13.1"), ("D10.1", "D8.2", "D9.12"), ("D10.5", "D9.2", "D13.0")]
    yer = [(0.12, 0.72, -4), (0.29, 0.75, 3), (0.47, 0.72, -2), (0.65, 0.75, 4), (0.13, 0.28, 4), (0.31, 0.27, -5), (0.48, 0.29, 2), (0.66, 0.28, -3)]
    for i, ((u, v, d), (du, ca, ka)) in enumerate(zip(yer, evler)):
        x, z = W / 2 - u * W, zb + v * H
        with n.yer((x, 0.047 + 0.0015 * i, z), (0, d, 0)):
            w, h = 0.36, 0.50
            n.prizma(yuvarlak(w, h, 0.015, 1), 0.008, ["D7.4", "D12.13", "D7.5"][i % 3], 'y')
            r = Resim(n, w, h, 0.0045, 0.0012)
            r.dik(0.08, 0.92, 0.36, 0.86, "D13.11" if i % 2 else "D9.15")
            r.dik(0.08, 0.92, 0.36, 0.44, "D0.3")
            r.dik(0.28, 0.72, 0.40, 0.60, du)
            r.ciz([(0.20, 0.60), (0.5, 0.80), (0.80, 0.60)], ca)
            r.dik(0.44, 0.56, 0.40, 0.535, ka)
            r.dik(0.32, 0.40, 0.48, 0.55, "D9.1")
            r.dik(0.60, 0.68, 0.48, 0.55, "D9.1")
            cx, cz = 0.24, 0.2                                           # sembol: balık, çan, çiçek, güneş
            if i % 4 == 0:
                r.daire(cx, cz, 0.065, "D9.3", 8, 0.7)
                r.ciz([(cx + 0.08, cz), (cx + 0.16, cz + 0.05), (cx + 0.16, cz - 0.05)], "D9.2")
            elif i % 4 == 1:
                r.ciz([(cx - 0.1, cz - 0.06), (cx - 0.055, cz + 0.02), (cx, cz + 0.08), (cx + 0.055, cz + 0.02), (cx + 0.1, cz - 0.06)], "D11.10")
                r.daire(cx, cz - 0.07, 0.018, "D11.9", 6)
            elif i % 4 == 2:
                for q in range(5):
                    a = q * 1.2566 + 1.57
                    r.daire(cx + math.cos(a) * 0.065, cz + math.sin(a) * 0.045, 0.03, "D12.2", 7)
                r.daire(cx, cz, 0.026, "D12.0", 7)
            else:
                r.daire(cx, cz, 0.055, "D12.0", 10)
                r.daire(cx, cz, 0.034, "D12.1", 10)
            for q in range(3):
                r.dik(0.46, 0.88 - 0.12 * ((q + i) % 2), 0.255 - q * 0.065, 0.275 - q * 0.065, "D13.15")
        ig = "D13.0" if i % 3 else "D13.2"
        n.torna([(0.006, 0), (0.006, 0.02), (0.022, 0.024), (0.026, 0.036), (0.016, 0.046), (0, 0.048)], ["D11.4", ig, ig, ig, ig], 8, (x, 0.05, z + 0.215), (-90, 0, 0))
    with n.yer((W / 2 - 0.87 * W, 0.048, zb + 0.5 * H), (0, 2, 0)):      # sonuç çizelgesi: yeşil ve kırmızı pullar
        n.prizma(yuvarlak(0.42, 1.06, 0.015, 1), 0.01, "D7.4", 'y')
        r = Resim(n, 0.42, 1.06, 0.0055, 0.0012)
        r.dik(0.0, 1.0, 0.89, 1.0, "D9.2")
        r.daire(0.5, 0.945, 0.03, "D12.0", 10)
        for a in range(7):
            r.dik(0.06, 0.94, 0.80 - a * 0.115, 0.805 - a * 0.115, "D13.15")
            for q in range(3):
                if a * 3 + q < 17:
                    r.daire(0.2 + q * 0.3, 0.845 - a * 0.115, 0.034, "D0.2" if (a * 5 + q * 3) % 7 else "D13.0", 9)
    n.kutu((0, 0.2, zb - 0.1), (W, 0.3, 0.05), "D3.5", pah=0.012)         # paket rafı
    for s in (-1, 0, 1):
        n.prizma([(0.04, 0), (0.32, 0), (0.04, -0.24)], 0.05, "D3.3", 'x', (s * 1.15, 0, zb - 0.125))
    zr = zb - 0.075
    for (x, w, d, h, c, ip, don) in ((1.02, 0.34, 0.24, 0.2, "D5.8", "D13.0", 5), (0.66, 0.24, 0.22, 0.28, "D13.11", "D13.7", -6), (-0.98, 0.4, 0.24, 0.16, "D5.9", "D13.5", -4)):
        with n.yer((x, 0.22, zr), (0, 0, don)):
            n.kutu((0, 0, h / 2), (w, d, h), c, pah=0.01)
            n.kutu((0, 0, h / 2), (w + 0.01, 0.028, h + 0.01), ip)
            n.kutu((0, 0, h / 2), (0.028, d + 0.01, h + 0.01), ip)
            for a in (40, 140, 220, 320):
                q = Vector((math.cos(math.radians(a)), math.sin(math.radians(a)), 0.5)) * 0.06
                n.yaprak([(0, 0, h + 0.005), q + Vector((0.02, 0, h)), q + Vector((-0.02, 0.015, h))], ip, kal=0.01)
    n.torna([(0.05, 0), (0.06, 0.1), (0.055, 0.1), (0.05, 0.02), (0, 0.02)], ["D13.5", "D13.7", "D11.1", "D11.1"], 10, (-0.62, 0.22, zr), acik=True)
    for i, c in enumerate(("D12.0", "D13.0", "D9.2")):
        a = i * 2.1
        n.silindir((-0.62 - math.cos(a) * 0.02, 0.22 - math.sin(a) * 0.02, zr + 0.02), (-0.62 + math.cos(a) * 0.045, 0.22 + math.sin(a) * 0.045, zr + 0.2), 0.009, c, 6)
    for s in (-1, 1):                                                    # saçak altı fenerler
        with n.yer((s * 1.45, 0.44, 2.35)):
            n.boru([(0, 0, 0.03), (0, 0, -0.06)], 0.008, "D11.1", 4)
            n.torna([(0.05, -0.28), (0.075, -0.26), (0.095, -0.1), (0.11, -0.09), (0.03, -0.03), (0, -0.02)], ["D11.1", "D14.1", "D11.1", "D11.1", "D11.1"], 6)
            for i in range(6):
                a = math.pi * i / 3
                n.boru([(math.cos(a) * 0.076, math.sin(a) * 0.076, -0.26), (math.cos(a) * 0.097, math.sin(a) * 0.097, -0.1)], 0.007, "D11.1", 4)
    n.c_kutu((0, 0.04, 1.35), (3.1, 0.3, 1.7))
    for s in (-1, 1):
        n.c_kutu((s * X, 0, 1.2), (0.25, 0.3, 2.4))
    n.c_kabuk([(a * 1.78, b * 0.58, z0 - 0.05) for a in (-1, 1) for b in (-1, 1)] + [(a * 1.78, 0, z1 + 0.1) for a in (-1, 1)])
    n.bitir("Dekor", [((0.45, 1, 0.3), 1.12), ((-0.8, -1, 0.4), 1.12), ((0.0, 1, 0.05), 1.0)], True)


# ---------------------------------------------------------------- Kartpostallar (altı bölge)
def dilimle(n, eski, W, k=12):
    """Sonradan eklenen yüzeyleri dikey çizgilerle böler; kıvrılan karta gömülmesinler."""
    for i in range(1, k):
        fs = [f for f in n.bm.faces if f not in eski]
        g = list({v for f in fs for v in f.verts}) + list({e for f in fs for e in f.edges}) + fs
        bmesh.ops.bisect_plane(n.bm, geom=g, plane_co=(-W / 2 + i * W / k, 0, 0), plane_no=(1, 0, 0), clear_inner=False, clear_outer=False)


def kartpostal(ad, tohum, ciz, ana):
    """0,9 x 0,62 m toplanabilir kartpostal: önde bölgenin resmi, arkada pul ve çizgiler. Pivot ortada; Unity'de döner."""
    n = Nesne(ad, tohum)
    W, H = 0.9, 0.62
    m = 12
    kart = []
    for i in range(m):
        x0, x1 = -W / 2 + i * W / m, -W / 2 + (i + 1) * W / m
        P = [(x0, -H / 2 + (0.02 if i == 0 else 0)), (x1, -H / 2 + (0.02 if i == m - 1 else 0)), (x1, H / 2 - (0.02 if i == m - 1 else 0)), (x0, H / 2 - (0.02 if i == 0 else 0))]
        n.ag([(x, 0.01, z) for x, z in P], [(3, 2, 1, 0)], "D13.7", kapali=False)
        n.ag([(x, -0.01, z) for x, z in P], [(0, 1, 2, 3)], "D12.13", kapali=False)
        for a, b in [(0, 1), (2, 3)] + ([(3, 0)] if i == 0 else []) + ([(1, 2)] if i == m - 1 else []):
            (xa, za), (xb, zz) = P[a], P[b]
            n.ag([(xa, 0.01, za), (xb, 0.01, zz), (xb, -0.01, zz), (xa, -0.01, za)], [(3, 2, 1, 0)], ana, kapali=False)
    eski = set(n.bm.faces)
    r = Resim(n, W - 0.08, H - 0.08, 0.0115, 0.0008)
    ciz(r)
    dilimle(n, eski, W)
    eski = set(n.bm.faces)
    b = Resim(n, W, H, 0.0115, 0.0016, yon=-1)                           # arka yüz
    b.dik(0.495, 0.505, 0.12, 0.88, "D13.15")
    b.dik(0.78, 0.94, 0.62, 0.92, "D13.7")
    b.dik(0.80, 0.92, 0.65, 0.89, ana)
    b.daire(0.86, 0.77, 0.07, "D12.0", 10)
    for k in range(4):
        b.dik(0.56, 0.93 - 0.08 * (k == 3), 0.50 - k * 0.1, 0.512 - k * 0.1, "D13.15")
    for k in range(5):
        b.dik(0.07, 0.44 - 0.09 * (k % 3 == 2), 0.78 - k * 0.12, 0.792 - k * 0.12, "D13.15")
    for rr in (0.1, 0.075):                                              # damga halkası
        for q in range(14):
            a0, a1 = 2 * math.pi * q / 14, 2 * math.pi * (q + 1) / 14
            b.ciz([(0.72 + math.cos(a) * d * H / W, 0.80 + math.sin(a) * d) for a, d in ((a0, rr), (a1, rr), (a1, rr - 0.012), (a0, rr - 0.012))], "D12.12")
            b.y -= b.adim
    dilimle(n, eski, W)
    for v in n.bm.verts:                                                  # hafif kıvrım
        v.co.y += 0.16 * v.co.x ** 2 - 0.012
    n.bitir("Kartpostal", [((0.25, 1, 0.08), 1.15), ((-0.3, -1, 0.1), 1.15), ((0.2, 1, 0.05), 1.1)], None, zemin=False)


def gok(r, a="D13.11", b="D9.14", c="D12.10", gunes=(0.78, 0.80), g="D12.0"):
    r.dik(0, 1, 0, 1, a)
    r.dik(0, 1, 0, 0.72, b)
    r.dik(0, 1, 0, 0.56, c)
    if gunes:
        r.daire(*gunes, 0.095, "D12.10", 14)
        r.daire(*gunes, 0.075, g, 14)


def deniz(r, z=0.45, a="D9.2", b="D9.3", c="D9.12"):
    r.dik(0, 1, 0, z, a)
    r.dik(0, 1, 0, z * 0.72, b)
    r.dik(0, 1, 0, z * 0.4, c)
    for x, y, w in ((0.12, 0.86, 0.1), (0.5, 0.78, 0.14), (0.84, 0.88, 0.1), (0.3, 0.6, 0.12), (0.7, 0.55, 0.16), (0.5, 0.3, 0.14), (0.9, 0.3, 0.12)):
        r.ciz([(x - w / 2, y * z), (x, y * z + 0.01), (x + w / 2, y * z), (x, y * z - 0.01)], "D13.7")


def palmiye(r, x, z, h, e=0.06):
    r.ciz([(x - 0.014, z), (x + 0.014, z), (x + e + 0.01, z + h), (x + e - 0.008, z + h)], "D3.4")
    u, v = x + e, z + h
    for k, (a, b) in enumerate(((200, 0.17), (165, 0.19), (130, 0.16), (50, 0.16), (15, 0.19), (-20, 0.17), (90, 0.13))):
        a = math.radians(a)
        d, s = (math.cos(a) * b * 0.72, math.sin(a) * b), (-math.sin(a) * 0.02, math.cos(a) * 0.028)
        r.ciz([(u, v), (u + d[0] * 0.5 + s[0], v + d[1] * 0.5 + s[1] + 0.03), (u + d[0], v + d[1] - 0.03), (u + d[0] * 0.5 - s[0], v + d[1] * 0.5 - s[1])], ["D2.7", "D2.8", "D2.9"][k % 3])


@model
def KartpostalVillamar01():
    def c(r):
        gok(r, gunes=(0.80, 0.82))
        r.bulut(0.5, 0.82, 0.14)
        deniz(r, 0.48)
        r.ciz([(0, 0), (0, 0.62), (0.16, 0.60), (0.34, 0.46), (0.52, 0.26), (0.74, 0.12), (1, 0.08), (1, 0)], "D0.3")
        r.dik(0.12, 0.215, 0.44, 0.84, "D7.13")
        r.dik(0.185, 0.215, 0.44, 0.84, "D7.11")
        r.dik(0.105, 0.23, 0.82, 0.845, "D6.10")
        r.dik(0.13, 0.205, 0.845, 0.91, "D7.14")
        r.dik(0.152, 0.183, 0.85, 0.9, "D9.0")
        r.ciz([(0.11, 0.91), (0.1675, 0.975), (0.225, 0.91)], "D8.2")
        for z in (0.55, 0.66, 0.75):
            r.dik(0.145, 0.168, z, z + 0.05, "D9.0")
        for e in ((0.02, 0.38, 0.1, 0.12, "D10.1"), (0.24, 0.36, 0.1, 0.12, "D7.5"), (0.36, 0.28, 0.09, 0.11, "D10.0"), (0.12, 0.25, 0.11, 0.12, "D10.3"),
                  (0.27, 0.17, 0.12, 0.12, "D7.13"), (0.44, 0.12, 0.1, 0.1, "D10.2"), (0.03, 0.12, 0.12, 0.13, "D7.5")):
            r.ev(*e)
        r.ciz([(0.66, 0.30), (0.69, 0.26), (0.80, 0.26), (0.83, 0.30)], "D13.0")
        r.ciz([(0.745, 0.31), (0.745, 0.55), (0.675, 0.32)], "D13.7")
        r.ciz([(0.757, 0.31), (0.757, 0.50), (0.815, 0.32)], "D12.0")
    kartpostal("KartpostalVillamar01", 31, c, "D9.2")


@model
def KartpostalFeatherby01():
    def c(r):
        gok(r, "D9.14", "D9.15", "D12.11", (0.2, 0.82))
        r.bulut(0.42, 0.86, 0.12)
        r.ciz([(0, 0), (0, 0.5), (0.25, 0.6), (0.55, 0.5), (0.8, 0.58), (1, 0.5), (1, 0)], "D1.3")
        r.ciz([(0, 0), (0, 0.3), (0.3, 0.38), (0.6, 0.3), (1, 0.36), (1, 0)], "D0.3")
        r.dik(0.66, 0.92, 0.34, 0.6, "D8.8")                            # fabrika
        for k in range(3):
            x = 0.66 + k * 0.0867
            r.ciz([(x, 0.6), (x, 0.69), (x + 0.0867, 0.6)], "D9.7")
        r.dik(0.69, 0.725, 0.6, 0.86, "D11.7")
        r.dik(0.68, 0.735, 0.84, 0.87, "D11.8")
        r.bulut(0.73, 0.89, 0.12)
        r.dik(0.75, 0.81, 0.34, 0.45, "D3.2")
        for x in (0.69, 0.84):
            r.dik(x, x + 0.04, 0.47, 0.53, "D14.1")
        for x, z, w, d in ((0.06, 0.28, 0.15, "D7.13"), (0.28, 0.2, 0.16, "D10.0"), (0.47, 0.3, 0.12, "D7.5")):
            r.dik(x, x + w, z, z + w * 0.8, d)
            r.ciz([(x - w * 0.2, z + w * 0.75), (x + w / 2, z + w * 1.75), (x + w * 1.2, z + w * 0.75)], "D5.8")
            r.daire(x + w / 2, z + w * 0.35, w * 0.26, "D3.2", 10)
            r.daire(x + w / 2, z + w * 1.12, w * 0.12, "D9.1", 9)
        x, z = 0.42, 0.7                                                 # uçan leylek
        r.ciz([(x - 0.16, z + 0.09), (x - 0.02, z + 0.02), (x - 0.01, z - 0.012), (x - 0.1, z + 0.035)], "D13.7")
        r.ciz([(x + 0.14, z + 0.11), (x + 0.02, z + 0.02), (x + 0.0, z - 0.012), (x + 0.09, z + 0.045)], "D13.7")
        r.ciz([(x - 0.16, z + 0.09), (x - 0.09, z + 0.05), (x - 0.1, z + 0.03)], "D13.8")
        r.ciz([(x + 0.14, z + 0.11), (x + 0.08, z + 0.065), (x + 0.09, z + 0.045)], "D13.8")
        r.ciz([(x - 0.05, z), (x + 0.03, z + 0.018), (x + 0.085, z + 0.012), (x + 0.03, z - 0.022)], "D13.7")
        r.ciz([(x + 0.08, z + 0.02), (x + 0.13, z + 0.004), (x + 0.08, z + 0.004)], "D12.1")
    kartpostal("KartpostalFeatherby01", 32, c, "D0.2")


@model
def KartpostalRookstone01():
    def c(r):
        gok(r, "D9.2", "D9.4", "D12.11", (0.22, 0.66), "D12.1")
        r.bulut(0.62, 0.86, 0.16, "D12.12")
        deniz(r, 0.42, "D9.1", "D9.2", "D9.3")
        r.ciz([(0.3, 0), (0.34, 0.2), (0.42, 0.34), (0.95, 0.36), (1, 0.2), (1, 0)], "D6.2")
        r.ciz([(0.36, 0.2), (0.44, 0.34), (0.7, 0.36), (0.6, 0.2)], "D6.3")
        r.dik(0.46, 0.94, 0.34, 0.56, "D6.4")
        for k in range(6):
            r.dik(0.46 + k * 0.083, 0.505 + k * 0.083, 0.56, 0.6, "D6.4")
        r.dik(0.72, 0.86, 0.34, 0.8, "D6.3")
        for k in range(3):
            r.dik(0.71 + k * 0.06, 0.74 + k * 0.06, 0.8, 0.85, "D6.3")
        r.dik(0.71, 0.87, 0.775, 0.8, "D6.8")
        r.dik(0.775, 0.805, 0.62, 0.7, "D6.0")
        r.ciz([(0.54, 0.34), (0.54, 0.43), (0.565, 0.475), (0.59, 0.485), (0.615, 0.475), (0.64, 0.43), (0.64, 0.34)], "D6.0")
        r.ciz([(0.46, 0.605), (0.5, 0.605), (0.48, 0.52), (0.46, 0.47)], "D12.11")
        for x, z, w in ((0.3, 0.14, 0.1), (0.38, 0.06, 0.14), (0.2, 0.06, 0.08)):
            r.ciz([(x - w / 2, z), (x - w * 0.2, z + w * 0.5), (x + w * 0.2, z + w * 0.4), (x + w / 2, z)], "D6.1")
            r.ciz([(x - w * 0.6, z), (x, z + 0.015), (x + w * 0.6, z), (x, z - 0.015)], "D13.7")
        for x, z in ((0.4, 0.75), (0.48, 0.81), (0.33, 0.83)):
            r.ciz([(x - 0.03, z + 0.02), (x, z + 0.012), (x + 0.03, z + 0.02), (x, z)], "D13.8")
    kartpostal("KartpostalRookstone01", 33, c, "D6.2")


@model
def KartpostalTwistyCanyon01():
    def c(r):
        gok(r, "D9.3", "D9.14", "D12.10", (0.5, 0.74))
        r.ciz([(0.2, 0), (0.28, 0.45), (0.4, 0.52), (0.62, 0.5), (0.75, 0.42), (0.8, 0)], "D12.11")
        r.ciz([(0, 0), (0, 0.88), (0.13, 0.9), (0.2, 0.72), (0.3, 0.66), (0.33, 0.4), (0.42, 0.2), (0.44, 0)], "D4.8")
        r.ciz([(1, 0), (1, 0.94), (0.86, 0.92), (0.8, 0.74), (0.7, 0.68), (0.68, 0.42), (0.6, 0.22), (0.58, 0)], "D4.8")
        for z0, z1, w in ((0.72, 0.78, 0.17), (0.5, 0.58, 0.3), (0.28, 0.35, 0.34), (0.08, 0.14, 0.4)):
            r.ciz([(0, z0), (0, z1), (w, z1 - 0.01), (w + 0.02, z0)], "D4.9")
            r.ciz([(1, z0 + 0.03), (1, z1 + 0.03), (1 - w, z1 + 0.02), (1 - w - 0.02, z0 + 0.03)], "D4.9")
            r.ciz([(0, z0 - 0.03), (0, z0), (w, z0), (w - 0.01, z0 - 0.03)], "D4.6")
            r.ciz([(1, z0), (1, z0 + 0.03), (1 - w, z0 + 0.03), (1 - w + 0.01, z0)], "D4.6")
        P = [(0.31, 0.5), (0.33, 0.66), (0.42, 0.76), (0.55, 0.78), (0.67, 0.7), (0.70, 0.5)]       # kemer
        Q = [(0.62, 0.5), (0.6, 0.6), (0.53, 0.66), (0.44, 0.65), (0.38, 0.58), (0.37, 0.5)]
        for i in range(5):
            r.ciz([P[i], P[i + 1], Q[4 - i], Q[5 - i]], ["D4.8", "D4.9", "D4.10", "D4.9", "D4.8"][i])
            r.y -= r.adim
        r.y += r.adim
        r.ciz([(0.44, 0), (0.47, 0.14), (0.51, 0.24), (0.49, 0.34), (0.5, 0.42), (0.52, 0.42), (0.525, 0.34), (0.55, 0.24), (0.54, 0.14), (0.58, 0)], "D9.13")
        for x in (0.1, 0.9):
            r.dik(x - 0.018, x + 0.018, 0, 0.22, "D1.12")
            r.dik(x - 0.06, x - 0.02, 0.08, 0.11, "D1.12")
            r.dik(x - 0.06, x - 0.037, 0.08, 0.17, "D1.12")
            r.dik(x + 0.02, x + 0.06, 0.11, 0.14, "D1.12")
            r.dik(x + 0.037, x + 0.06, 0.11, 0.2, "D1.12")
    kartpostal("KartpostalTwistyCanyon01", 34, c, "D4.8")


@model
def KartpostalSunnyLagoon01():
    def c(r):
        gok(r, gunes=(0.5, 0.82))
        r.bulut(0.2, 0.84, 0.13)
        r.bulut(0.82, 0.76, 0.11)
        deniz(r, 0.56, "D9.2", "D9.12", "D9.14")
        r.ciz([(0.52, 0.56), (0.6, 0.63), (0.72, 0.65), (0.84, 0.6), (0.88, 0.56)], "D1.2")
        r.ciz([(0, 0), (0, 0.3), (0.2, 0.28), (0.42, 0.16), (0.62, 0.1), (0.8, 0.14), (1, 0.26), (1, 0)], "D5.4")
        r.ciz([(0, 0), (0, 0.24), (0.2, 0.22), (0.42, 0.11), (0.62, 0.05), (0.8, 0.09), (1, 0.2), (1, 0)], "D5.2")
        palmiye(r, 0.1, 0.18, 0.5)
        palmiye(r, 0.2, 0.16, 0.36, 0.05)
        palmiye(r, 0.92, 0.18, 0.46, -0.07)
        r.dik(0.696, 0.704, 0.05, 0.3, "D3.2")
        for k in range(4):                                               # şemsiye
            a0, a1 = math.pi * k / 4, math.pi * (k + 1) / 4
            r.ciz([(0.7, 0.23)] + [(0.7 - math.cos(a) * 0.085, 0.23 + math.sin(a) * 0.11) for a in (a0, (a0 + a1) / 2, a1)], "D13.7" if k % 2 else "D13.0")
            r.y -= r.adim
        r.y += r.adim
        r.ciz([(0.3, 0.46), (0.33, 0.42), (0.43, 0.42), (0.46, 0.46)], "D13.2")
        r.ciz([(0.375, 0.47), (0.375, 0.64), (0.315, 0.48)], "D13.7")
        for x, z in ((0.46, 0.07), (0.57, 0.035)):                       # denizyıldızı
            for q in range(5):
                a = q * 1.2566 + 1.57
                r.ciz([(x, z), (x + math.cos(a + 0.4) * 0.012, z + math.sin(a + 0.4) * 0.018), (x + math.cos(a) * 0.028, z + math.sin(a) * 0.04), (x + math.cos(a - 0.4) * 0.012, z + math.sin(a - 0.4) * 0.018)], "D12.1")
                r.y -= r.adim
            r.y += r.adim
    kartpostal("KartpostalSunnyLagoon01", 35, c, "D9.12")


@model
def KartpostalWindmillKnoll01():
    def c(r):
        gok(r, "D9.4", "D13.11", "D12.10", (0.16, 0.8))
        r.bulut(0.38, 0.85, 0.14)
        r.bulut(0.9, 0.72, 0.1)
        r.ciz([(0, 0), (0, 0.42), (0.22, 0.5), (0.5, 0.44), (0.8, 0.5), (1, 0.44), (1, 0)], "D0.4")
        r.ciz([(0, 0), (0, 0.22), (0.3, 0.34), (0.62, 0.46), (0.85, 0.4), (1, 0.3), (1, 0)], "D0.2")
        r.ciz([(0, 0), (0, 0.1), (0.25, 0.18), (0.6, 0.12), (1, 0.16), (1, 0)], "D5.9")
        r.ciz([(0, 0), (0, 0.05), (0.3, 0.1), (0.6, 0.05), (1, 0.08), (1, 0)], "D5.8")
        r.ciz([(0.55, 0.43), (0.58, 0.72), (0.70, 0.72), (0.73, 0.43)], "D7.5")                 # değirmen
        r.ciz([(0.685, 0.43), (0.67, 0.72), (0.70, 0.72), (0.73, 0.43)], "D7.3")
        r.ciz([(0.56, 0.72), (0.64, 0.83), (0.72, 0.72)], "D8.2")
        r.ciz([(0.615, 0.43), (0.615, 0.52), (0.64, 0.55), (0.665, 0.52), (0.665, 0.43)], "D9.2")
        r.dik(0.625, 0.655, 0.6, 0.65, "D9.1")
        o = 0.62 / 0.9
        for q in range(4):
            a = math.radians(25 + q * 90)
            d, s = (math.cos(a) * o, math.sin(a)), (-math.sin(a) * o, math.cos(a))

            def e(u, v):
                return (0.64 + d[0] * u + s[0] * v, 0.70 + d[1] * u + s[1] * v)
            r.ciz([e(0.07, 0.0), e(0.28, 0.0), e(0.28, 0.075), e(0.07, 0.06)], "D7.13")
            r.ciz([e(0.0, -0.007), e(0.29, -0.007), e(0.29, 0.007), e(0.0, 0.007)], "D3.2")
        r.daire(0.64, 0.70, 0.02, "D3.1", 8)
        for k in range(9):
            r.daire(0.06 + k * 0.055, 0.16 + 0.02 * math.sin(k * 2), 0.016, ["D12.2", "D12.0", "D12.4"][k % 3], 6)
        for x, z, h in ((0.86, 0.36, 0.2), (0.92, 0.33, 0.16), (0.4, 0.36, 0.14)):
            r.ciz([(x - 0.018, z), (x - 0.015, z + h * 0.6), (x, z + h), (x + 0.015, z + h * 0.6), (x + 0.018, z)], "D2.1")
    kartpostal("KartpostalWindmillKnoll01", 36, c, "D8.2")


# ---------------------------------------------------------------- Adres işaretleri (kapı yanı)
@model
def AdresCan01():
    """Kapı yanına asılan iri pirinç çan. Pivot duvar yüzeyi, ortası; duvardan +Y'ye çıkar."""
    n = Nesne("AdresCan01", 21)
    n.prizma(yuvarlak(0.34, 0.95, 0.12), 0.05, "D3.3", 'y', (0, 0.025, 0.05), pah=0.015)
    n.prizma(yuvarlak(0.25, 0.86, 0.1), 0.03, "D9.2", 'y', (0, 0.055, 0.05), pah=0.01)
    for z in (0.46, -0.32):
        n.torna([(0.028, 0), (0.024, 0.016), (0, 0.02)], "D11.10", 8, (0, 0.07, z), (-90, 0, 0))
    n.boru([(0, 0.06, 0.18), (0, 0.18, 0.2), (0, 0.34, 0.34), (0, 0.46, 0.42), (0, 0.545, 0.40), (0, 0.55, 0.335), (0, 0.50, 0.318)], [0.03, 0.028, 0.026, 0.024, 0.022, 0.02, 0.016], "D11.1", 7)
    n.boru([(0, 0.06, 0.4), (0, 0.2, 0.39), (0, 0.33, 0.345)], 0.018, "D11.1", 6)
    n.boru([(0, 0.2 + math.cos(i * 0.55) * (0.068 - 0.004 * i), 0.285 + math.sin(i * 0.55) * (0.047 - 0.0028 * i)) for i in range(15)], 0.011, "D11.1", 5)
    c = (0, 0.5, 0)
    n.boru([(0, 0.5 + math.cos(a) * 0.035, 0.28 + math.sin(a) * 0.05) for a in [math.pi * 2 * i / 10 for i in range(10)]], 0.014, "D11.10", 6, kapali=True)
    n.torna([(0.245, -0.22), (0.25, -0.19), (0.215, -0.13), (0.175, -0.02), (0.16, 0.09), (0.14, 0.16), (0.08, 0.21), (0.03, 0.225), (0.03, 0.25), (0, 0.255)],
            ["D11.9", "D11.10", "D11.10", "D11.10", "D11.10", "D11.10", "D11.9", "D11.9", "D11.9"], 18, c, acik=True)
    n.torna([(0, 0.19), (0.12, 0.13), (0.155, -0.02), (0.2, -0.13), (0.23, -0.2), (0.245, -0.22)], "D11.6", 18, c, acik=True)
    for z, r in ((-0.1, 0.203), (0.07, 0.164)):
        n.halka(r - 0.012, r + 0.012, z - 0.012, z + 0.012, "D11.11", 18, c)
    n.boru([(0, 0.5, 0.12), (0, 0.5, -0.2)], 0.012, "D11.1", 5)
    n.kure((0, 0.5, -0.235), 0.05, "D11.2", 2)
    n.boru([(0, 0.5, -0.28), (0.012, 0.5, -0.4), (0, 0.5, -0.52)], 0.012, "D13.0", 5)
    n.torna([(0.0, -0.12), (0.034, -0.11), (0.032, -0.05), (0.02, 0.0), (0, 0.01)], "D13.0", 8, (0, 0.5, -0.5))
    n.c_kutu((0, 0.3, 0), (0.45, 0.6, 1.0))
    n.bitir("Dekor", [((0.8, 1, 0.3), 1.15), ((-1, 0.5, -0.1), 1.15), ((0.2, 1, 0.05), 1.15)], None, zemin=False)


@model
def AdresBalik01():
    """Duvara asılı oyma ahşap balık, 1,1 m; halatla kancaya bağlı. Pivot duvar yüzeyi, balığın ortası."""
    n = Nesne("AdresBalik01", 22)
    G = [(-0.40, 0.035), (-0.34, 0.06), (-0.22, 0.125), (-0.06, 0.18), (0.1, 0.19), (0.24, 0.16), (0.36, 0.1), (0.43, 0.045), (0.45, 0.01)]
    P, Y, K = [], [], []
    m = 10
    for x, h in G:
        for j in range(m):
            a = 2 * math.pi * j / m
            P.append((x, 0.10 + math.cos(a) * h * 0.42, math.sin(a) * h + 0.02 * math.sin(x * 4)))
    for i in range(len(G) - 1):
        for j in range(m):
            a = 2 * math.pi * (j + 0.5) / m
            Y.append((i * m + j, i * m + (j + 1) % m, (i + 1) * m + (j + 1) % m, (i + 1) * m + j))
            K.append("D7.5" if math.sin(a) < -0.5 else "D9.14" if math.sin(a) < 0.3 else "D9.2")
    Y += [tuple(range(m))[::-1], tuple(range((len(G) - 1) * m, len(G) * m))]
    K += ["D9.2", "D9.2"]
    n.ag(P, Y, lambda i: K[i])
    for k, x in enumerate((-0.2, -0.08, 0.04)):                           # pul sıraları
        for j, z in enumerate((-0.05, 0.02, 0.09)):
            if k == 0 and j == 2:
                continue
            xx = x + 0.06 * (j % 2)
            yy = 0.10 + 0.42 * math.sqrt(max(0.001, (0.17 if k else 0.135) ** 2 - z ** 2))
            n.torna([(0.048, 0), (0.044, 0.012), (0, 0.016)], ["D9.12", "D9.3", "D9.13"][(k + j) % 3], 8, (xx, yy - 0.004, z), (-90, 0, 0), olcek=(0.8, 1), acik=True)
    with n.yer((0, 0.10, 0)):                                             # yüzgeçler, kuyruk, göz
        n.prizma([(-0.36, 0.0), (-0.40, 0.05), (-0.60, 0.22), (-0.64, 0.16), (-0.55, 0.0), (-0.64, -0.17), (-0.60, -0.22), (-0.40, -0.05)], 0.045, "D13.1", 'y', pah=0.01)
        n.prizma([(-0.14, 0.14), (-0.18, 0.26), (-0.04, 0.31), (0.10, 0.28), (0.2, 0.17)], 0.035, "D13.1", 'y', pah=0.01)
        n.prizma([(-0.1, -0.15), (-0.16, -0.25), (-0.04, -0.24), (0.06, -0.17)], 0.035, "D13.1", 'y', pah=0.01)
        n.prizma([(0.14, -0.02), (0.02, -0.11), (-0.02, -0.04), (0.06, 0.03)], 0.025, "D13.2", 'y', (0, 0.085, -0.01), (0, 0, -12), pah=0.008)
        n.torna([(0.038, 0), (0.034, 0.016), (0, 0.02)], "D7.5", 12, (0.31, 0.046, 0.05), (-90, 0, -12), acik=True)
        n.kure((0.315, 0.066, 0.05), 0.019, "D13.8", 1)
        n.boru([(0.235, 0.05, 0.13), (0.2, 0.072, 0.06), (0.2, 0.076, -0.02), (0.235, 0.056, -0.1)], 0.008, "D9.1", 4)
        n.boru([(0.44, 0.0, -0.005), (0.41, 0.024, -0.015), (0.37, 0.036, -0.01)], 0.007, "D9.0", 4)
    n.kutu((0, 0.02, 0.50), (0.12, 0.04, 0.12), "D3.2", pah=0.012)          # kanca ve halat
    n.boru([(0, 0.03, 0.5), (0, 0.1, 0.49), (0, 0.12, 0.53)], 0.014, "D11.1", 6)
    for x in (-0.22, 0.24):
        z = 0.10 if x < 0 else 0.15
        n.boru([(x, 0.10, z), (x * 0.5, 0.10, z + 0.18), (0, 0.10, 0.50)], 0.012, "D5.8", 5)
        n.torna([(0.02, 0), (0.02, 0.02)], "D11.10", 8, (x, 0.10, z + 0.015))
    n.kutu((0, 0.03, 0.0), (0.2, 0.06, 0.1), "D3.2")
    n.c_kutu((-0.08, 0.1, 0.02), (1.1, 0.2, 0.5))
    n.bitir("Dekor", [((0.5, 1, 0.2), 1.15), ((-0.8, 0.8, 0.5), 1.15), ((0.1, 1, 0.02), 1.15)], None, zemin=False)


@model
def AdresSaksi01():
    """Kapı önüne konan iri, bantlı saksı; havadan seçilen dev papatya ve sardunyalar, 1,5 m."""
    n = Nesne("AdresSaksi01", 23)
    g = n.rng
    n.torna([(0.27, 0), (0.29, 0.02), (0.33, 0.14), (0.37, 0.26), (0.41, 0.38), (0.44, 0.5), (0.5, 0.52), (0.52, 0.56), (0.52, 0.62), (0.5, 0.65), (0.44, 0.65), (0.42, 0.56), (0, 0.56)],
            ["D8.11", "D8.12", "D8.12", "D9.2", "D7.5", "D8.12", "D8.13", "D8.13", "D8.13", "D8.13", "D8.12", "D4.1"], 20, acik=True)
    for i in range(10):                                                  # bantta beyaz benekler
        a = 2 * math.pi * (i + 0.25) / 10
        with n.yer((math.cos(a) * 0.387, math.sin(a) * 0.387, 0.32), (0, 0, math.degrees(a) - 90)):
            n.torna([(0.036, 0), (0, 0.006)], "D7.5", 8, (0, 0.0, 0), (-108, 0, 0), acik=True)
    for k in range(34):
        a, r = k * 2.4, 0.36 * math.sqrt(k / 34)
        d = Vector((math.cos(a) * (0.35 + r * 2), math.sin(a) * (0.35 + r * 2), 1.15))
        n.yaprak_dal((math.cos(a) * r * 0.8, math.sin(a) * r * 0.8, 0.56), d, g.uniform(0.4, 0.58), 0.19, g.choice(YAPRAK), 0.42, 0.014)
    for k in range(13):
        a, r = k * 2.4 + 0.8, 0.07 + 0.36 * math.sqrt(k / 13)
        h = 1.38 - r * 0.95
        uc = Vector((math.cos(a) * r, math.sin(a) * r, h))
        n.boru([(uc.x * 0.4, uc.y * 0.4, 0.56), (uc.x * 0.6, uc.y * 0.6, 0.56 + (h - 0.56) * 0.6), uc], 0.013, "D1.2", 5)
        eg = min(48, r * 125)
        if k % 2 == 0:
            n.cicek(uc, 0.165, "D7.5", "D12.0", 8, (eg, 0, math.degrees(a) + 90))
        else:
            n.cicek(uc, 0.135, "D12.2" if k % 4 == 1 else "D12.3", "D12.0", 6, (eg, 0, math.degrees(a) + 90), kat=2)
    n.c_silindir((0, 0, 0), 0.5, 0.65)
    n.c_silindir((0, 0, 0.65), 0.42, 0.75)
    n.bitir("Dekor", [((0.6, 1, 0.5), 1.12), ((0.3, -0.6, 1.4), 1.12), ((0.3, 1, 0.1), 1.12)], True)


# ---------------------------------------------------------------- Dalga
@model
def Dalga01():
    """20 m'lik kırılan dalga; +Y'ye ilerler, tepesi ~5,6 m. Kopuk ayrı parçadır (Unity'de büyüyüp küçülür). Pivot su seviyesi."""
    n = Nesne("Dalga01", 24)
    g = random.Random(24)
    # kesit (y, z): arkadan öne; tepe öne kıvrılır, içi oyuktur
    KES = [(-6.2, -0.9), (-6.0, -0.05), (-4.8, 0.35), (-3.6, 1.05), (-2.5, 2.1), (-1.5, 3.4), (-0.6, 4.55), (0.3, 5.3), (1.2, 5.6), (2.0, 5.45), (2.65, 4.95), (2.95, 4.35), (2.85, 3.95),
           (2.45, 4.1), (1.8, 4.35), (1.1, 4.1), (0.6, 3.4), (0.45, 2.5), (0.7, 1.6), (1.3, 0.8), (2.2, 0.25), (3.2, 0.0), (3.4, -0.9)]
    RENK = ["D9.1", "D9.1", "D9.2", "D9.2", "D9.2", "D9.3", "D9.3", "D9.12", "D9.13", "D9.14", "D13.7", "D13.7", "D13.7", "D9.14", "D9.13", "D9.13", "D9.12", "D9.12", "D9.12", "D9.3", "D9.2", "D9.2"]
    m, k = 34, len(KES)
    P, Y, K = [], [], []

    def boy(u):                                                          # uçlara doğru alçalır
        return max(0.0, 1 - abs(u) ** 3.2) ** 0.75

    def egri(u):
        s = boy(u)
        kv = max(0.0, min(1.0, (s - 0.45) / 0.45))                       # kıvrılma yalnızca yüksek bölümde
        Q = []
        for i, (y, z) in enumerate(KES):
            t = i / (k - 1)
            dy = -6.2 + 9.6 * t
            dz = 2.9 * max(0.0, math.sin(math.pi * t)) ** 1.5 - (0.9 if i in (0, k - 1) else 0)
            yy, zz = dy + (y - dy) * kv, dz + (z - dz) * kv
            if i not in (0, k - 1):
                zz = max(-0.15, zz * (0.12 + 0.88 * s) - 0.25 * (1 - s))
            Q.append((yy * (0.55 + 0.45 * s) + 0.5 * math.sin(u * 2.2) * s, zz))
        return Q
    for j in range(m + 1):
        u = -1 + 2 * j / m
        for i, (y, z) in enumerate(egri(u)):
            e = 0.0 if i in (0, k - 1) or j in (0, m) else 1.0
            P.append((u * 10 + g.uniform(-0.12, 0.12) * e, y + g.uniform(-0.09, 0.09) * e, z + g.uniform(-0.09, 0.09) * e))
    for j in range(m):
        s = boy(-1 + 2 * (j + 0.5) / m)
        for i in range(k - 1):
            a = j * k + i
            q = (a, a + 1, a + k + 1, a + k)
            c = RENK[i]
            if i in (3, 4, 5, 6) and (j * 7 + i * 3) % 11 == 0:
                c = "D9.14"                                              # sırttaki köpük izleri
            if s < 0.5 and c in ("D13.7", "D9.14"):
                c = "D9.13"
            Y += [(q[0], q[1], q[2]), (q[0], q[2], q[3])] if (i + j) % 2 else [(q[0], q[1], q[3]), (q[1], q[2], q[3])]
            K += [c, c]
        Y.append((j * k + k - 1, j * k, (j + 1) * k, (j + 1) * k + k - 1))
        K.append("D9.1")
    Y += [tuple(range(k))[::-1], tuple(range(m * k, (m + 1) * k))]
    K += ["D9.2", "D9.2"]
    n.ag(P, Y, lambda i: K[i])
    n.parca("Kopuk", (0, 0, 0))
    for j in range(1, m * 2):                                            # kıvrım ucunda ve dipte köpük topları
        u = -1 + j / m
        s = boy(u)
        if s < 0.42:
            continue
        E = egri(u)
        yy, zz = E[11]
        r = 0.18 + 0.36 * s
        n.kure((u * 10 + g.uniform(-0.1, 0.1), yy + g.uniform(-0.08, 0.2), zz - 0.1 + g.uniform(-0.16, 0.14)), r * g.uniform(0.75, 1.15), ["D13.7", "D13.7", "D7.4"], 1, (1.15, 1.0, 0.85),
               (g.uniform(0, 90), 0, g.uniform(0, 90)), bozul=0.18)
        if j % 2:
            yy, zz = E[8]
            n.kure((u * 10, yy + g.uniform(-0.3, 0.5), zz - 0.02), r * g.uniform(0.35, 0.55), "D13.7", 1, (1.5, 1.2, 0.5), (0, 0, g.uniform(0, 90)), bozul=0.2)
        for q in range(2):
            n.kure((u * 10 + g.uniform(-0.3, 0.3), 2.7 * (0.55 + 0.45 * s) + 0.5 * math.sin(u * 2.2) * s + g.uniform(-0.7, 0.9), 0.02), g.uniform(0.25, 0.6) * (0.5 + 0.6 * s),
                   ["D13.7", "D7.4", "D9.15"], 1, (1.3, 1.1, 0.6), (0, 0, g.uniform(0, 90)), bozul=0.2)
        if g.random() < 0.5 * s:                                         # sıçrayan damlalar
            yy, zz = E[10]
            n.kure((u * 10 + g.uniform(-0.3, 0.3), yy + g.uniform(0.3, 1.1), zz + g.uniform(0.1, 0.9)), g.uniform(0.06, 0.14), "D13.7", 1)
    n.govde()
    for a, b in ((-0.95, -0.6), (-0.6, -0.2), (-0.2, 0.2), (0.2, 0.6), (0.6, 0.95)):
        n.c_kabuk([(u * 10, *egri(u)[i]) for u in (a, b) for i in (0, 3, 6, 8, 10, 11, 18, 21)])
    n.bitir("Dekor", [((0.75, 1, 0.35), 1.12), ((-0.7, -1, 0.5), 1.12), ((1, 0.35, 0.12), 1.05)], True, zemin=(0.10, 0.32, 0.45, 1))


calistir()
