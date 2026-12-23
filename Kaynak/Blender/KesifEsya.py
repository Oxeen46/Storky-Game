# Storky · Keşif adalarının eşyaları: kanyon kampı, kuş plajı, kale dibindeki müzik köşesi (Oturum 40).
# Çalıştırma: blender -b --factory-startup -P KesifEsya.py -- [ad ...] [--onizlemesiz]
# Hepsi kuş ölçeğindedir (leylek 1,1 m). Model +Y'ye bakar, pivot tabanın ortasındadır.
exec(open(r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\Kaynak\Blender\KaliteKiti.py", encoding="utf-8").read())
TARIH = "2026-12-23"

KOSE = [((0.75, 1, 0.45), 1.1), ((-1, -0.75, 0.6), 1.1), ((0.1, 1, 0.12), 1.0)]


# ---------------------------------------------------------------- Yardımcılar
def hasir_kat(n, r0, z0, r1, z1, dilim, renk, sark=0.16, kal=0.05, tohum=1, c=(0, 0)):
    """Kuru ot çatının bir katı: tepeden (r0, z0) saçağa (r1, z1) iner; saçak ucu düzensiz, altı kapalı."""
    g = random.Random(tohum)
    ust, alt, ic, P, F = [], [], [], [], []
    for i in range(dilim):
        a = 2 * math.pi * i / dilim
        uzun = g.uniform(0.0, sark) if i % 2 else -g.uniform(0.0, sark * 0.3)
        k = (r1 + uzun * 0.55) / math.hypot(r1, 0.001)
        P.append((c[0] + math.cos(a) * r0, c[1] + math.sin(a) * r0, z0))
        P.append((c[0] + math.cos(a) * r1 * k, c[1] + math.sin(a) * r1 * k, z1 - uzun))
        P.append((c[0] + math.cos(a) * r1 * k, c[1] + math.sin(a) * r1 * k, z1 - uzun - kal))
        P.append((c[0] + math.cos(a) * max(r0 - 0.02, 0.03), c[1] + math.sin(a) * max(r0 - 0.02, 0.03), z0 - kal * 1.6))
    for i in range(dilim):
        a, b = i * 4, ((i + 1) % dilim) * 4
        F += [(a, a + 1, b + 1, b), (a + 1, a + 2, b + 2, b + 1), (a + 2, a + 3, b + 3, b + 2), (a + 3, a, b, b + 3)]
    n.ag(P, F, lambda i: renk[0] if i % 4 in (1, 2) else renk[1 + (i // 4) % (len(renk) - 1)])


def halat(n, a, b, sark=0.0, r=0.009, renk="D5.8", adim=4):
    A, B = Vector(a), Vector(b)
    n.boru([A.lerp(B, i / adim) - Vector((0, 0, sark * 4 * (i / adim) * (1 - i / adim))) for i in range(adim + 1)], r, renk, 4)


# ---------------------------------------------------------------- Kanyon kampı
@model
def KampCadiri01():
    """Çatkılı bez çadır: önü açık, kanatları yana bağlı, içinde yatak rulosu. 2,1 x 2,9 m, yükseklik 1,6 m."""
    n = Nesne("KampCadiri01", 11)
    W, L, H, bez_, serit = 1.0, 1.15, 1.42, "D7.1", "D8.12"
    # yer örtüsü
    n.kutu((0, 0, 0.02), (2 * W - 0.1, 2 * L + 0.1, 0.05), "D3.7")
    # iki yan bez: ortada hafif çöker, eteğe doğru açılır
    for s in (-1, 1):
        G = []
        for i in range(7):
            y = L - 2 * L * i / 6
            cok = 0.05 * math.sin(math.pi * i / 6)
            G.append([(s * 0.015, y, H - cok * 0.8), (s * (W * 0.34 - cok), y, H * 0.64 - cok), (s * (W * 0.72 - cok), y, H * 0.27), (s * (W + 0.05), y, 0.03)])
        n.bez(G, lambda i, j: serit if i in (1, 4) else ("D7.2" if j == 0 else bez_), 0.026)
    # arka yüz
    n.bez([[(-W * 0.98, -L + 0.03, 0.03), (0, -L + 0.03, 0.03), (W * 0.98, -L + 0.03, 0.03)], [(-W * 0.5, -L + 0.03, H * 0.48), (0, -L + 0.0, H * 0.48), (W * 0.5, -L + 0.03, H * 0.48)], [(-0.02, -L + 0.03, H - 0.02), (0, -L + 0.03, H - 0.01), (0.02, -L + 0.03, H - 0.02)]], "D7.0", 0.024)
    # ön kanatlar: iki yana toplanıp bağlanmış
    for s in (-1, 1):
        n.bez([[(s * (W + 0.03), L, 0.04), (s * W * 0.70, L + 0.05, H * 0.29), (s * W * 0.36, L + 0.03, H * 0.63), (s * 0.03, L, H - 0.03)],
               [(s * (W - 0.17), L + 0.10, 0.05), (s * W * 0.56, L + 0.12, H * 0.31), (s * W * 0.25, L + 0.05, H * 0.66), (s * 0.02, L + 0.01, H - 0.04)]], "D7.2", 0.024)
        n.halka(0.075, 0.1, -0.02, 0.02, serit, 8, (s * W * 0.60, L + 0.075, H * 0.33), (0, s * 50, 0))
    # çatkı: iki uçta çapraz sırık, tepede mahya
    for y in (L + 0.02, -L - 0.03):
        for s in (-1, 1):
            n.boru([(s * (W + 0.1), y, 0.0), (-s * 0.13, y + s * 0.025, H + 0.2)], 0.027, "D3.3", 5)
    n.boru([(0, L + 0.22, H + 0.035), (0, -L - 0.2, H + 0.035)], 0.03, "D3.4", 6)
    for y in (L + 0.02, -L - 0.03):
        n.boru([(0.07, y - 0.05, H + 0.02), (-0.07, y + 0.05, H + 0.09)], 0.036, "D5.8", 5)
    # germe ipleri ve kazıklar
    for y, d, yan in ((L + 0.2, 1, (-0.85, 0.85)), (-L - 0.18, -1, (0.0,))):   # önde iki yana: giriş açık kalır
        for x in yan:
            halat(n, (0, y, H + 0.04), (x, y + d * 0.5, 0.1), 0.02)
            n.boru([(x * 1.05, y + d * 0.55, 0.0), (x * 0.99, y + d * 0.48, 0.17)], [0.018, 0.026], "D3.2", 5)
    # yatak rulosu ve yastık
    n.kutu((0.0, -0.18, 0.085), (0.72, 1.5, 0.09), "D13.13", pah=0.03)
    n.kutu((0.0, 0.28, 0.12), (0.76, 0.5, 0.05), "D13.2", pah=0.02)
    n.kutu((0.0, -0.76, 0.17), (0.52, 0.26, 0.11), "D7.1", pah=0.04)
    n.c_kabuk([(s * (W + 0.05), y, 0) for s in (-1, 1) for y in (-L, L)] + [(0, y, H + 0.06) for y in (-L - 0.05, L + 0.05)])
    n.bitir("Esya", KOSE, True)


@model
def KampAtesi01():
    """Taş çevrili kamp ateşi yeri: kül, yarı yanmış odunlar, üç ayakta asılı isli çaydanlık. Alev yok."""
    n = Nesne("KampAtesi01", 12)
    n.torna([(0.0, 0.05), (0.30, 0.045), (0.46, 0.0)][::-1], ["D11.0", "D6.13"], 12, acik=True)
    for i in range(10):
        a = 2 * math.pi * (i + 0.2) / 10
        r = 0.53 + n.rng.uniform(-0.02, 0.03)
        n.kaya((math.cos(a) * r, math.sin(a) * r, -0.01), (n.rng.uniform(0.27, 0.34), n.rng.uniform(0.2, 0.25), n.rng.uniform(0.17, 0.24)), ["D4.7", "D4.8", "D4.9"], 100 + i, 5, 1, don=(0, 0, math.degrees(a) + 90))
    for i in range(5):
        a = 2 * math.pi * i / 5 + 0.3
        c, s = math.cos(a), math.sin(a)
        n.boru([(c * 0.33, s * 0.33, 0.06), (c * 0.14, s * 0.14, 0.2), (-c * 0.03, -s * 0.03, 0.31 + i * 0.012)], [0.042, 0.04, 0.03], ["D3.0", "D3.1"][i % 2], 6)
        n.boru([(c * 0.05, s * 0.05, 0.255), (-c * 0.035, -s * 0.035, 0.32 + i * 0.012)], [0.044, 0.034], "D6.11", 6)
    # üç ayak
    T = (0, 0, 1.18)
    for i in range(3):
        a = 2 * math.pi * i / 3 + math.pi / 2 + 0.5
        n.boru([(math.cos(a) * 0.74, math.sin(a) * 0.74, 0.0), (-math.cos(a) * 0.05, -math.sin(a) * 0.05, T[2] + 0.1)], 0.021, "D3.2", 5)
    n.torna([(0.05, T[2] - 0.035), (0.062, T[2]), (0.05, T[2] + 0.035)], "D5.8", 7)
    n.boru([(0, 0, T[2]), (0, 0, 0.82)], 0.007, "D11.1", 4)
    # çaydanlık
    z = 0.46
    n.torna([(0.0, z), (0.12, z), (0.155, z + 0.06), (0.14, z + 0.15), (0.075, z + 0.2), (0.07, z + 0.215), (0.02, z + 0.235), (0.025, z + 0.26), (0, z + 0.27)], ["D6.11", "D6.11", "D11.1", "D11.1", "D11.2", "D11.2", "D11.0", "D11.0"], 10)
    n.boru([(0.12, 0, z + 0.07), (0.2, 0, z + 0.12), (0.235, 0, z + 0.2)], [0.032, 0.022, 0.017], "D11.1", 5)
    n.boru([(0.135 * math.cos(t), 0, z + 0.14 + 0.225 * math.sin(t)) for t in [math.pi * i / 6 for i in range(7)]], 0.01, "D11.0", 4)
    n.c_silindir((0, 0, 0), 0.62, 0.3, 8)
    n.bitir("Esya", KOSE, True)


@model
def Durbun01():
    """Üç ayaklı pirinç gözetleme dürbünü. Büyük mercek +Y'ye bakar; göz ucu leyleğin göz hizasında (0,95 m)."""
    n = Nesne("Durbun01", 13)
    for i in range(3):
        a = 2 * math.pi * i / 3 + math.pi / 2
        c, s = math.cos(a), math.sin(a)
        n.boru([(c * 0.4, s * 0.4, 0.0), (c * 0.055, s * 0.055, 0.78)], 1.0, "D3.4", kesit=[(-0.02, -0.013), (0.02, -0.013), (0.02, 0.013), (-0.02, 0.013)])
        n.boru([(c * 0.415, s * 0.415, 0.0), (c * 0.345, s * 0.345, 0.15)], 0.026, "D11.9", 5)
        n.boru([(c * 0.25, s * 0.25, 0.34), (0, 0, 0.3)], 0.01, "D11.9", 4)
    n.torna([(0.02, 0.27), (0.035, 0.3), (0.02, 0.33)], "D11.10", 7)
    n.torna([(0.05, 0.72), (0.075, 0.75), (0.075, 0.79), (0.04, 0.82), (0.04, 0.87)], ["D11.9", "D11.10", "D11.9", "D11.10"], 9)
    n.kutu((0, 0, 0.885), (0.1, 0.16, 0.035), "D11.9")
    with n.yer((0, 0, 0.95), (-82, 0, 0)):                       # yerel Z tüpün boyunca; ön uç hafif yukarıda
        n.torna([(0.0, -0.43), (0.036, -0.43), (0.043, -0.41), (0.043, -0.37), (0.03, -0.36), (0.03, -0.2), (0.042, -0.195), (0.042, -0.02), (0.055, -0.015), (0.055, 0.28), (0.066, 0.285), (0.074, 0.4), (0.074, 0.42), (0.058, 0.42), (0.056, 0.39), (0.0, 0.395)],
                ["D6.11", "D6.12", "D6.12", "D6.12", "D11.10", "D11.9", "D3.12", "D11.9", "D3.12", "D11.10", "D11.10", "D11.11", "D11.10", "D11.9", "D11.15"], 10, acik=True)
        for z in (0.0, 0.18):
            n.halka(0.05, 0.063, z - 0.012, z + 0.012, "D11.11", 10)
    n.c_kutu((0, 0, 0.5), (0.3, 0.3, 1.0))
    n.bitir("Esya", KOSE, True)


# ---------------------------------------------------------------- Kuş plajı
@model
def HasirSemsiye01():
    """Sazdan plaj şemsiyesi: eğri palmiye gövdesinden direk, iki katlı düzensiz saçak. Çapı 2,6 m, yükseklik 2,15 m."""
    n = Nesne("HasirSemsiye01", 14)
    n.boru([(0, 0, -0.25), (0.012, 0.0, 0.5), (0.0, 0.01, 1.2), (0, 0, 2.0)], [0.062, 0.055, 0.05, 0.042], "D3.4", 7)
    for z in (0.35, 0.8, 1.25):
        n.torna([(0.052, z - 0.02), (0.063, z), (0.052, z + 0.02)], "D3.2", 7)
    n.torna([(0.16, -0.05), (0.14, 0.05), (0.06, 0.1)], "D5.3", 8, kapak=(False, True))
    for i in range(8):                                            # taşıyıcı çubuklar
        a = 2 * math.pi * (i + 0.5) / 8
        n.boru([(math.cos(a) * 0.03, math.sin(a) * 0.03, 1.97), (math.cos(a) * 1.1, math.sin(a) * 1.1, 1.545)], 0.015, "D3.3", 4)
        n.boru([(math.cos(a) * 0.045, math.sin(a) * 0.045, 1.42), (math.cos(a) * 0.62, math.sin(a) * 0.62, 1.725)], 0.013, "D3.3", 4)
    hasir_kat(n, 0.3, 1.93, 1.22, 1.56, 22, ("D5.6", "D5.7", "D5.8", "D5.7", "D5.9"), 0.15, 0.05, 3)
    hasir_kat(n, 0.045, 2.13, 0.72, 1.84, 16, ("D5.6", "D5.8", "D5.9", "D5.8"), 0.12, 0.05, 5)
    n.torna([(0.085, 2.06), (0.075, 2.13), (0.03, 2.19), (0, 2.2)], ["D5.6", "D5.7", "D5.7"], 7, kapak=(True, False))
    n.c_kutu((0, 0, 0.8), (0.13, 0.13, 1.6))
    n.bitir("Esya", KOSE, True)


@model
def PlajBari01():
    """Sazdan çatılı plaj barı: önde (+Y) tezgâh, arkada raf. 3,6 x 2,7 m, yükseklik 2,75 m."""
    n = Nesne("PlajBari01", 15)
    X, Y, ZT = 1.5, 0.95, 1.78
    # döşeme
    n.kutu((0, 0, 0.04), (2 * X + 0.3, 2 * Y + 0.3, 0.12), "D3.6")
    for i in range(9):
        n.kutu((-1.48 + i * 0.37, 0, 0.12), (0.35, 2 * Y + 0.36, 0.045), ("D3.8", "D3.9", "D3.8", "D3.7")[i % 4], alt=False)
    # bambu direkler
    for sx in (-1, 1):
        for sy in (-1, 1):
            n.boru([(sx * X, sy * Y, 0.05), (sx * X, sy * Y, ZT + 0.05)], 0.052, "D5.8", 7)
            for z in (0.55, 1.0, 1.42):
                n.torna([(0.052, z - 0.018), (0.062, z), (0.052, z + 0.018)], "D5.6", 7, (sx * X, sy * Y, 0))
    for sy in (-1, 1):
        n.boru([(-X - 0.16, sy * Y, ZT), (X + 0.16, sy * Y, ZT)], 0.045, "D5.7", 6)
    for sx in (-1, 1):
        n.boru([(sx * X, -Y - 0.14, ZT + 0.06), (sx * X, Y + 0.14, ZT + 0.06)], 0.04, "D5.7", 6)
    # tezgâh: bambu çubuklu ön yüz, kalın ahşap tabla
    zt = 0.82
    n.kutu((0, Y - 0.06, 0.14 + (zt - 0.14) / 2), (2 * X - 0.12, 0.2, zt - 0.14), "D3.2")
    for i in range(17):
        x = -X + 0.17 + i * (2 * X - 0.34) / 16
        n.boru([(x, Y + 0.07, 0.14), (x, Y + 0.07, zt)], 0.075, ("D5.8", "D5.7", "D5.9")[i % 3], 6, kapak=False)
    for z in (0.3, 0.66):
        n.kutu((0, Y + 0.145, z), (2 * X - 0.1, 0.03, 0.045), "D3.3")
    n.kutu((0, Y + 0.02, zt + 0.035), (2 * X + 0.16, 0.56, 0.07), "D3.13", pah=0.02)
    # yan tezgâhlar
    for sx in (-1, 1):
        n.kutu((sx * (X - 0.05), 0.12, 0.14 + (zt - 0.14) / 2), (0.1, 1.2, zt - 0.14), "D3.3")
        n.kutu((sx * (X - 0.05), 0.1, zt + 0.03), (0.3, 1.26, 0.06), "D3.12")
    # arka raf
    n.kutu((0, -Y + 0.02, 0.95), (2 * X - 0.1, 0.05, 1.62), "D3.3")
    for z in (0.62, 1.05, 1.42):
        n.kutu((0, -Y + 0.17, z), (2 * X - 0.24, 0.28, 0.04), "D3.4")
    for k, z in enumerate((0.64, 1.07)):                          # kavanoz ve şişeler
        for i in range(9):
            x = -1.2 + i * 0.3 + (0.08 if k else 0)
            r = ("D13.4", "D13.1", "D13.10", "D13.0", "D13.2")[(i * 2 + k) % 5]
            if (i + k) % 3 == 0:
                n.torna([(0.07, z), (0.075, z + 0.12), (0.055, z + 0.14), (0.06, z + 0.17)], [r, "D7.3", "D3.3"], 7, (x, -Y + 0.18, 0))
            else:
                n.torna([(0.04, z), (0.04, z + 0.14), (0.015, z + 0.19), (0.015, z + 0.25)], r, 6, (x, -Y + 0.18, 0))
    # çatı: dört yana eğimli iki kat saz
    def cati(x0, y0, z0, x1, y1, z1, renk, tohum, dx, dy):
        g = random.Random(tohum)
        ust = [(-x0, -y0), (x0, -y0), (x0, y0), (-x0, y0)]
        alt = [(-x1, -y1), (x1, -y1), (x1, y1), (-x1, y1)]
        for k in range(4):
            a, b, c, d = Vector((*ust[k], 0)), Vector((*ust[(k + 1) % 4], 0)), Vector((*alt[k], 0)), Vector((*alt[(k + 1) % 4], 0))
            m = dx if k % 2 == 0 else dy
            P, F = [], []
            for i in range(m + 1):
                t = i / m
                u, s = a.lerp(b, t), c.lerp(d, t)
                kose = i in (0, m)
                sar = 0.06 if kose else (g.uniform(0.02, 0.17) if i % 2 else 0.0)
                y = (s - u).normalized() if (s - u).length > 1e-6 else Vector((0, 0, 0))
                s2 = s if kose else s + y * sar * 0.5
                P += [(u.x, u.y, z0), (s2.x, s2.y, z1 - sar), (s2.x, s2.y, z1 - sar - 0.07), (u.x, u.y, z0 - 0.1)]
            for i in range(m):
                p, q = i * 4, i * 4 + 4
                F += [(p, p + 1, q + 1, q), (p + 1, p + 2, q + 2, q + 1), (p + 2, p + 3, q + 3, q + 2)]
            F += [(3, 2, 1, 0), (m * 4, m * 4 + 1, m * 4 + 2, m * 4 + 3)]
            # yön: üst yüz yukarı bakmalı
            n1 = (Vector(P[1]) - Vector(P[0])).cross(Vector(P[4]) - Vector(P[0]))
            if n1.z < 0:
                F = [tuple(reversed(f)) for f in F]
            n.ag(P, F, lambda i: renk[0] if i % 3 != 0 or i >= 3 * m else renk[1 + (i // 3) % (len(renk) - 1)], kapali=False)
    cati(0.62, 0.26, 2.36, X + 0.42, Y + 0.46, 1.78, ("D5.6", "D5.7", "D5.8", "D5.7", "D5.9"), 21, 14, 10)
    cati(0.5, 0.03, 2.66, 0.98, 0.56, 2.24, ("D5.6", "D5.8", "D5.9", "D5.8"), 22, 10, 6)
    n.boru([(-0.6, 0, 2.66), (0.6, 0, 2.66)], 0.075, "D5.7", 7)
    for x in (-0.4, 0.0, 0.4):
        n.boru([(x - 0.03, -0.13, 2.6), (x, 0, 2.76), (x + 0.03, 0.13, 2.6)], 0.022, "D3.3", 4)
    # tabela tezgâhın önünde: boyalı güneş ve kadeh, yazı yok
    n.kutu((0, Y + 0.18, 0.49), (0.92, 0.05, 0.4), "D13.4", pah=0.015)
    n.kutu((0, Y + 0.208, 0.49), (0.8, 0.012, 0.29), "D7.2")
    n.torna([(0.1, 0.0), (0, 0.012)], "D13.2", 10, (-0.18, Y + 0.214, 0.49), (-90, 0, 0), acik=True)
    n.prizma([(-0.095, 0.095), (-0.014, -0.02), (-0.014, -0.08), (-0.06, -0.1), (0.06, -0.1), (0.014, -0.08), (0.014, -0.02), (0.095, 0.095)][::-1], 0.014, "D13.1", 'y', (0.18, Y + 0.217, 0.495))
    # tezgâhın üstü: iki hindistan cevizi bardağı, meyve kâsesi
    zu = zt + 0.07
    for x, r in ((-0.95, "D13.0"), (-0.7, "D13.2")):
        n.torna([(0.03, zu), (0.07, zu + 0.03), (0.082, zu + 0.08), (0.068, zu + 0.12), (0.058, zu + 0.12), (0.0, zu + 0.1)], ["D3.1", "D3.1", "D3.2", "D7.3", "D7.4"], 8, (x, Y + 0.1, 0), kapak=(True, False))
        n.boru([(x + 0.01, Y + 0.1, zu + 0.09), (x + 0.05, Y + 0.12, zu + 0.24)], 0.008, r, 4)
    n.torna([(0.07, zu), (0.16, zu + 0.07), (0.17, zu + 0.1), (0.15, zu + 0.09), (0.0, zu + 0.05)], ["D3.13", "D3.14", "D3.14", "D3.12"], 9, (0.85, Y + 0.06, 0), kapak=(True, False))
    for dx, dy, dz, r in ((-0.06, 0.03, 0.12, "D15.3"), (0.06, 0.04, 0.12, "D15.4"), (0.0, -0.06, 0.12, "D15.1"), (0.01, 0.01, 0.2, "D15.3")):
        n.kure((0.85 + dx, Y + 0.06 + dy, zu + dz), 0.06, r, 1)
    n.c_kutu((0, 0, 0.07), (3.3, 2.2, 0.14))
    n.c_kutu((0, Y, 0.45), (3.1, 0.5, 0.88))
    for sx in (-1, 1):
        n.c_kutu((sx * 1.45, 0.1, 0.45), (0.3, 1.3, 0.88))
    n.c_kutu((0, -Y + 0.1, 0.9), (3.0, 0.4, 1.8))
    n.c_kabuk([(sx * 1.9, sy * 1.4, 1.72) for sx in (-1, 1) for sy in (-1, 1)] + [(sx * 0.6, 0, 2.72) for sx in (-1, 1)])
    n.bitir("Esya", KOSE, True)


@model
def YuzenSal01():
    """Lagünün ortasındaki yüzen sal: dört fıçı üstünde ahşap güverte, direkte flama. Pivot su çizgisinde; güverte 0,42 m."""
    n = Nesne("YuzenSal01", 16)
    for sx in (-1, 1):
        for y in (-0.72, 0.72):
            with n.yer((sx * 1.12, y, 0.02), (90, 0, 0)):
                n.torna([(0.24, -0.5), (0.27, -0.44), (0.3, -0.18), (0.3, 0.18), (0.27, 0.44), (0.24, 0.5)], ["D11.1", "D9.12", "D9.13", "D9.12", "D11.1"], 10)
    for y in (-1.05, 0.0, 1.05):
        n.kutu((0, y, 0.33), (3.1, 0.13, 0.12), "D3.2")
    for i in range(12):
        x = -1.485 + i * 0.27
        n.kutu((x, n.rng.uniform(-0.03, 0.03), 0.4), (0.25, 2.55 + n.rng.uniform(-0.05, 0.05), 0.055), ("D3.8", "D3.9", "D3.7", "D3.9", "D3.8")[i % 5])
    # köşe babaları ve halat
    for sx in (-1, 1):
        for sy in (-1, 1):
            n.torna([(0.055, 0.42), (0.055, 0.6), (0.075, 0.62), (0.075, 0.67), (0.03, 0.69)], ["D3.3", "D3.3", "D3.4", "D3.4"], 7, (sx * 1.45, sy * 1.12, 0))
    # direk ve flama
    n.boru([(-1.3, 0, 0.42), (-1.3, 0, 2.15)], [0.035, 0.024], "D3.4", 6)
    n.kure((-1.3, 0, 2.17), 0.045, "D13.2", 1)
    n.torna([(0.09, 0.42), (0.06, 0.5), (0.04, 0.52)], "D3.2", 7, (-1.3, 0, 0))
    n.bez([[(-1.29, 0, 2.08), (-1.29, 0, 1.72)], [(-1.02, 0.05, 2.02), (-1.02, 0.05, 1.77)], [(-0.76, -0.02, 1.98), (-0.76, -0.02, 1.82)], [(-0.5, 0.03, 1.915), (-0.5, 0.03, 1.885)]], lambda i, j: ("D13.0", "D13.7", "D13.0")[i], 0.014)
    # halat rulosu ve can simidi
    for k in range(3):
        r = 0.2 - k * 0.01
        n.boru([(1.0 + math.cos(2 * math.pi * i / 10) * r, -0.7 + math.sin(2 * math.pi * i / 10) * r, 0.443 + k * 0.036) for i in range(10)], 0.026, ("D5.8", "D5.9", "D5.8")[k], 5, kapali=True)
    N = 12
    for i in range(N):
        a0, a1 = 2 * math.pi * i / N, 2 * math.pi * (i + 1) / N
        n.boru([(-0.55 + math.cos(a) * 0.24, 0.78 + math.sin(a) * 0.24, 0.49) for a in (a0, a1)], 0.065, "D13.0" if i % 3 == 0 else "D13.7", 6, kapak=False)
    n.c_kutu((0, 0, 0.3), (3.24, 2.56, 0.26))
    n.bitir("Kiyi", KOSE, True, zemin=False)


# ---------------------------------------------------------------- Kale dibindeki müzik köşesi
@model
def NotaSehpasi01():
    """Ahşap nota sehpası, üstünde açık nota defteri. Nota yüzü +Y'ye bakar. Yükseklik 1,05 m."""
    n = Nesne("NotaSehpasi01", 17)
    for i in range(3):
        a = 2 * math.pi * i / 3 - math.pi / 2
        n.boru([(math.cos(a) * 0.24, math.sin(a) * 0.24, 0.0), (math.cos(a) * 0.12, math.sin(a) * 0.12, 0.06), (0, 0, 0.2)], 0.018, "D3.12", 5)
    n.torna([(0.026, 0.14), (0.02, 0.3), (0.032, 0.34), (0.02, 0.38), (0.018, 0.72), (0.03, 0.75), (0.015, 0.78)], ["D3.13", "D3.14", "D3.14", "D3.13", "D3.14", "D3.13"], 8)
    with n.yer((0, 0.0, 0.84), (18, 0, 0)):                      # tabla geriye yatık
        n.kutu((0, -0.012, 0.03), (0.5, 0.022, 0.36), "D3.13", pah=0.006)
        n.kutu((0, -0.028, -0.08), (0.1, 0.02, 0.16), "D3.12")
        n.kutu((0, 0.022, -0.145), (0.52, 0.07, 0.022), "D3.14")
        n.kutu((0, 0.052, -0.128), (0.52, 0.012, 0.03), "D3.14")
        for s in (-1, 1):                                        # iki sayfa
            n.kutu((s * 0.108, 0.011, 0.022), (0.21, 0.018, 0.29), "D7.3", (0, 0, s * 4))
            for k in range(4):
                z = 0.125 - k * 0.062
                for e in (0, 0.014):
                    n.kutu((s * 0.108, 0.0215 + 0.0, z - e), (0.165, 0.002, 0.003), "D6.12", (0, 0, s * 4), alt=False)
                for j in range(3):
                    x = 0.045 + ((j * 0.057 + k * 0.021) % 0.14)
                    n.kutu((s * x, 0.0225 + (x - 0.108) * 0.07, z - 0.007), (0.012, 0.004, 0.012), "D6.11", (0, 0, s * 4), alt=False)
    n.bitir("Esya", KOSE, True)


@model
def Battaniye01():
    """Yere serili yamalı battaniye, bir köşesi katlı; üstünde minder. 1,5 x 1,1 m."""
    n = Nesne("Battaniye01", 18)
    A, B, ni, nj = 1.5, 1.1, 8, 6
    def z(x, y): return 0.03 + 0.012 * math.sin(x * 5.1 + y * 2.3) + 0.008 * math.sin(y * 7.7)
    G = [[(-A / 2 + A * i / ni, -B / 2 + B * j / nj, z(-A / 2 + A * i / ni, -B / 2 + B * j / nj)) for j in range(nj + 1)] for i in range(ni + 1)]
    T = ("D9.2", "D7.2", "D10.0", "D10.12", "D7.1", "D9.12")
    n.bez(G, lambda i, j: "D13.13" if i in (0, ni - 1) or j in (0, nj - 1) else T[(i * 2 + j * 3) % 6], 0.03)
    for s in (-1, 1):                                            # püskül
        for j in range(9):
            y = -B / 2 + 0.06 + j * (B - 0.12) / 8
            n.kutu((s * (A / 2 + 0.03), y, 0.03), (0.08, 0.02, 0.014), "D7.1", (0, 0, s * n.rng.uniform(-14, 14)), alt=False)
    n.kutu((-0.42, -0.2, 0.115), (0.42, 0.4, 0.15), "D9.12", (0, 0, 14), pah=0.06)
    n.kutu((-0.42, -0.2, 0.196), (0.06, 0.06, 0.012), "D13.2", (0, 0, 14))
    n.bitir("Esya", KOSE, True)


# ---------------------------------------------------------------- Kumtaşı yıkıntı (Twisty Canyon)
# Rookstone yıkıntılarının aynısı, taşı kanyonun kızılından, kemeri ve başlıkları kumtaşından: gri taş kızıl adada yabancı duruyordu.
KUMTASI = {(6, 1): "D4.7", (6, 2): "D4.8", (6, 3): "D4.9", (6, 4): "D4.10", (6, 5): "D6.9", (6, 8): "D6.8", (6, 9): "D6.9",
           (7, 6): "D4.8", (7, 7): "D4.9", (7, 8): "D4.9", (7, 9): "D4.10", (7, 10): "D6.9"}


def kumtasi(kaynak, ad):
    for o in list(bpy.data.objects):
        bpy.data.objects.remove(o, do_unlink=True)
    M = fbx_oku(os.path.join(os.path.dirname(CIKTI), "Modeller", "Begendim", kaynak + ".fbx"))
    objs = []
    for n, (P, Y, UV) in M.items():
        yeni = n.replace(kaynak, ad)
        me = bpy.data.meshes.new(yeni)
        me.from_pydata(P, [], Y)
        o = bpy.data.objects.new(yeni, me)
        bpy.context.scene.collection.objects.link(o)
        if n.endswith("_Carpisma"):
            o.display_type, o.hide_render = 'WIRE', True
        else:
            me.materials.append(palet_materyali())
            uv = me.uv_layers.new(name="UVMap").data
            for p, U in zip(me.polygons, UV):
                u, v = sum(a[0] for a in U) / len(U), sum(a[1] for a in U) / len(U)
                h = (int((1 - v) * 16), int(u * 16))
                yer = hucre_uv(KUMTASI.get(h, f"D{h[0]}.{h[1]}"))
                for i in p.loop_indices:
                    uv[i].uv = yer
        objs.append(o)
    objs.sort(key=lambda o: o.name.endswith("_Carpisma"))
    teslim(ad, objs, "Harabe", len(objs[0].data.polygons), KOSE, None)


@model
def KumtasiDuvar01():
    kumtasi("YikikDuvar01", "KumtasiDuvar01")


@model
def KumtasiKose01():
    kumtasi("YikikKose01", "KumtasiKose01")


@model
def KumtasiSutun01():
    kumtasi("KirikSutun01", "KumtasiSutun01")


calistir()
