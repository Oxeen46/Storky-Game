# Storky · Sokak ve bahçe eşyası: yeniden yapılanlar, düzeltmeler ve yeni ekler (Oturum 26).
# Çalıştırma: blender -b --factory-startup -P YeniDekor.py -- [Ad1 Ad2 ...]
exec(open(r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\Kaynak\Blender\KaliteKiti.py", encoding="utf-8").read())

AHSAP = aile(3, 2, 5)
GRI = aile(3, 6, 10)
KIZIL = aile(3, 11, 15)
TEPE = [((0.8, 1, 0.55), 1), ((-1, -0.75, 1.2), 1), ((0.1, 1, 0.1), 1)]


# ---------------------------------------------------------------- Fıçı
def fici(n, H=0.92, R0=0.29, R1=0.37, N=14, ahsap=("D3.3", "D3.4", "D3.3", "D3.2"), su=True):
    prof = [(R0 + (R1 - R0) * math.sin(math.pi * t), H * t) for t in (0, 0.18, 0.5, 0.82, 1)]
    ic = 0.045
    for i in range(N):                      # çıtalar: her biri ayrı tahta, arası ince derz
        a0, a1 = 2 * math.pi * (i + 0.04) / N, 2 * math.pi * (i + 0.96) / N
        P, Y = [], []
        for r, z in prof:
            for a, rr in ((a0, r), (a1, r), (a1, r - ic), (a0, r - ic)):
                P.append((math.cos(a) * rr, math.sin(a) * rr, z))
        for k in range(len(prof) - 1):
            b = k * 4
            for j in range(4):
                Y.append((b + j, b + (j + 1) % 4, b + 4 + (j + 1) % 4, b + 4 + j))
        Y += [(3, 2, 1, 0), tuple(len(P) - 4 + j for j in range(4))]
        n.ag(P, Y, list(ahsap))

    def r(t):
        return R0 + (R1 - R0) * math.sin(math.pi * t)
    for t in (0.07, 0.27, 0.73, 0.93):      # demir çemberler
        w = 0.026
        n.torna([(r(t - w), H * (t - w)), (r(t - w) + 0.013, H * (t - w)), (r(t + w) + 0.013, H * (t + w)),
                 (r(t + w), H * (t + w))], "D11.2", 28, acik=True)
        n.kure((0, r(t) + 0.016, H * t), 0.016, "D11.4", bol=1)
    n.torna([(r(0.05) - 0.03, H * 0.05), (0, H * 0.05)], "D3.1", N, acik=True)
    if su:
        n.torna([(r(0.75) - 0.04, H * 0.76), (0, H * 0.76)], "D9.4", N, acik=True)


@model
def Fici01():
    n = Nesne("Fici01", 3)
    fici(n)
    n.c_silindir((0, 0, 0), 0.37, 0.92)
    n.bitir("Dekor", TEPE)


# ---------------------------------------------------------------- Koli
@model
def Koli01():
    n = Nesne("Koli01", 5)
    g, d, h = 0.56, 0.42, 0.38
    n.kutu((0, 0, h / 2), (g, d, h), "D5.8", pah=0.012)
    for s in (-1, 1):                        # üst kapaklar: ortada birleşen iki kanat
        n.kutu((0, s * d / 4, h + 0.006), (g - 0.006, d / 2 - 0.006, 0.012), "D5.9", pah=0.004)
    b = 0.075                                # bant: üstten geçip iki yana iner, ucu tırtıklı
    n.kutu((0, 0, h + 0.015), (g + 0.004, b, 0.006), "D5.4")
    for s in (-1, 1):
        z0, z1 = h * 0.62, h + 0.017
        uc = [(-b / 2, z1), (-b / 2, z0)] + \
             [(-b / 2 + b * (k + 0.5) / 4, z0 + (0.014 if k % 2 == 0 else 0)) for k in range(4)] + \
             [(b / 2, z0), (b / 2, z1)]
        n.prizma(uc, 0.006, "D5.4", 'x', (s * (g / 2 + 0.003), 0, 0))
    for s in (-1, 1):                        # tutma deliği
        uc = [(math.cos(a) * 0.02 + (0.04 if math.cos(a) > 0 else -0.04), math.sin(a) * 0.02)
              for a in [2 * math.pi * (k + 0.5) / 10 for k in range(10)]]
        n.prizma(uc, 0.004, "D3.1", 'y', (0, s * (d / 2 + 0.001), h * 0.68))
    with n.yer((0.18, d / 2 + 0.002, 0.11)):     # kırılır eşya işareti: kadeh (yazısız)
        n.prizma([(-0.028, 0.05), (-0.02, 0.018), (-0.004, 0.006), (-0.004, -0.022), (-0.018, -0.03), (0.018, -0.03),
                  (0.004, -0.022), (0.004, 0.006), (0.02, 0.018), (0.028, 0.05)], 0.003, "D13.13", 'y')
    n.c_kutu((0, 0, h / 2), (g, d, h))
    n.bitir("Dekor")


# ---------------------------------------------------------------- Kova
@model
def Kova01():
    n = Nesne("Kova01", 2)
    H, r0, r1, t = 0.36, 0.135, 0.185, 0.012
    n.torna([(r0, 0), (r0, 0.02), (r0 + 0.004, 0.03), ((r0 + r1) / 2, H * 0.5), (r1, H), (r1 + 0.012, H + 0.004),
             (r1 + 0.012, H + 0.018), (r1 - t, H + 0.018), (r0 - t + 0.004, 0.035), (0, 0.035)],
            ["D11.3", "D11.3", "D11.4", "D11.4", "D11.5", "D11.5", "D11.5", "D11.2", "D11.2"], 16)
    for z in (0.11, 0.25):
        r = r0 + (r1 - r0) * z / H
        n.torna([(r, z - 0.012), (r + 0.008, z - 0.006), (r + 0.008, z + 0.006), (r, z + 0.012)], "D11.3", 16, acik=True)
    for s in (-1, 1):                        # kulak ve perçin
        n.kutu((s * (r1 + 0.008), 0, H - 0.015), (0.016, 0.055, 0.06), "D11.3", pah=0.006)
        n.silindir((s * (r1 + 0.01), 0, H - 0.01), (s * (r1 + 0.03), 0, H - 0.01), 0.012, "D11.5", 6)
    R0, e = r1 + 0.022, math.radians(52)     # kulp: kulaktan kulağa tel yay, ortasında ahşap tutamak
    P = [(-R0 * math.cos(a), math.sin(a) * R0 * math.cos(e), H - 0.01 + math.sin(a) * R0 * math.sin(e))
         for a in [math.pi * k / 12 for k in range(13)]]
    n.boru(P, 0.007, "D11.2", 5)
    n.boru(P[5:8], 0.017, "D3.4", 7)
    n.bitir("Dekor", TEPE)


# ---------------------------------------------------------------- Palet (yük tahtası)
@model
def Palet01():
    n = Nesne("Palet01", 4)
    for x in (-0.53, 0, 0.53):               # alt kızak ve takozlar
        n.kutu((x, 0, 0.011), (0.1, 1.0, 0.022), GRI[1:4], pah=0.004)
        for y in (-0.43, 0, 0.43):
            n.kutu((x, y, 0.065), (0.1, 0.14, 0.085), AHSAP[1:3], pah=0.006)
    for y in (-0.43, 0, 0.43):
        n.kutu((0, y, 0.12), (1.2, 0.1, 0.022), GRI[1:4], pah=0.004)
    for k in range(7):                       # üst tahtalar; biri kısa kırık
        y = -0.44 + k * 0.1467
        kisa = 0.16 if k == 4 else 0
        n.kutu((-kisa / 2, y, 0.143), (1.2 - kisa, 0.112, 0.022), ["D3.8", "D3.9", "D3.10", "D3.5", "D3.4"],
               pah=0.004, don=(0, 0, n.rng.uniform(-0.6, 0.6)))
        for x in (-0.53, 0, 0.53):
            if x + 0.06 < 0.6 - kisa:
                for s in (-0.025, 0.025):
                    n.torna([(0.007, 0), (0.005, 0.004)], "D11.1", 5, (x + s, y, 0.153), kapak=(False, True))
    n.c_kutu((0, 0, 0.077), (1.2, 1.0, 0.154))
    n.bitir("Dekor")


# ---------------------------------------------------------------- Çöp kutusu
@model
def CopKutusu01():
    """Demir çemberli, yeşil çıtalı sokak çöp kutusu; ağzı açık, torbası ve çöpü görünür."""
    n = Nesne("CopKutusu01", 6)
    H, r = 0.86, 0.27
    n.torna([(0.30, 0), (0.30, 0.05), (0.26, 0.07)], "D11.2", 16)
    n.torna([(r - 0.03, 0.06), (r - 0.03, H - 0.02)], "D11.1", 16, acik=True)
    for i in range(16):
        with n.yer((0, 0, 0), (0, 0, 360 * i / 16)):
            n.kutu((0, r, H / 2 + 0.03), (0.088, 0.026, H - 0.12), "D9.7" if i % 2 else "D9.8", pah=0.008)
    for z in (0.17, H - 0.12):
        n.halka(r + 0.008, r + 0.026, z - 0.025, z + 0.025, "D11.2", 20)
    n.torna([(r - 0.03, H - 0.04), (r + 0.03, H - 0.04), (r + 0.045, H), (r + 0.03, H + 0.03), (r - 0.05, H + 0.03)],
            "D11.3", 20, acik=True)
    n.torna([(r - 0.05, H + 0.03), (r - 0.075, 0.5), (0, 0.5)], "D7.2", 20, acik=True)      # torbanın içi
    k = 20                                                                       # torbanın dışa kıvrılan ağzı
    c = [(math.cos(2 * math.pi * i / k), math.sin(2 * math.pi * i / k)) for i in range(k)]
    ust = [(x * (r + 0.034), y * (r + 0.034), H + 0.04) for x, y in c]
    ic = [(x * (r - 0.052), y * (r - 0.052), H + 0.034) for x, y in c]
    alt = [(x * (r + 0.056), y * (r + 0.056), H - 0.05 - (0.03 if i % 2 else 0)) for i, (x, y) in enumerate(c)]
    n.ag(ust + alt, [(i + k, (i + 1) % k + k, (i + 1) % k, i) for i in range(k)], "D7.4", kapali=False)
    n.ag(ust + ic, [(i, (i + 1) % k, (i + 1) % k + k, i + k) for i in range(k)], "D7.5", kapali=False)
    n.kure((0.07, 0.05, 0.64), 0.11, "D7.9", 1, bozul=0.5)                       # buruşuk kâğıtlar
    n.kure((-0.1, 0.0, 0.62), 0.10, "D5.9", 1, bozul=0.5)
    n.kure((0.0, -0.11, 0.63), 0.10, "D13.11", 1, bozul=0.6)
    n.silindir((-0.02, 0.08, 0.62), (-0.1, 0.14, 0.86), 0.032, "D9.8", 8)        # şişe
    n.silindir((-0.1, 0.14, 0.86), (-0.122, 0.157, 0.93), 0.014, "D9.9", 8)
    for a in (20, 140, 260):                                                     # muz kabuğu
        with n.yer((0.11, -0.03, 0.76), (0, 0, a)):
            n.boru([(0, 0, 0.02), (0.05, 0, 0.02), (0.09, 0, -0.03)], [0.016, 0.018, 0.006], "D15.5", 4)
    n.c_silindir((0, 0, 0), 0.31, H)
    n.bitir("Dekor", TEPE)


# ---------------------------------------------------------------- Bank
def bank_yap(n, gen=1.7, ahsap=None, demir="D11.2"):
    ahsap = ahsap or AHSAP[1:]
    for s in (-1, 1):                        # döküm yan ayak: oturağı ve sırtlığı birlikte taşır
        x = s * (gen / 2 - 0.16)
        n.boru([(x, 0.24, 0), (x, 0.20, 0.22), (x, 0.22, 0.40)], 0.026, demir, 6)
        n.boru([(x, 0.235, 0.405), (x, 0, 0.395), (x, -0.20, 0.375), (x, -0.255, 0.60), (x, -0.31, 0.88)], 0.026, demir, 6)
        n.boru([(x, -0.20, 0.375), (x, -0.22, 0.2), (x, -0.30, 0)], 0.026, demir, 6)
        n.boru([(x, -0.24, 0.14), (x, 0, 0.2), (x, 0.205, 0.14)], 0.018, demir, 5)
        for y in (0.24, -0.30):
            n.kutu((x, y, 0.012), (0.09, 0.07, 0.024), demir, pah=0.008)
        n.boru([(x, -0.265, 0.63), (x, -0.05, 0.645), (x, 0.16, 0.64), (x, 0.235, 0.61), (x, 0.235, 0.565),
                (x, 0.195, 0.55)], 0.022, demir, 6)
        n.boru([(x, 0.17, 0.638), (x, 0.205, 0.5), (x, 0.222, 0.41)], 0.018, demir, 5)
    for i, y in enumerate((0.19, 0.095, 0.0, -0.095)):       # oturak çıtaları
        n.kutu((0, y, 0.440 - i * 0.004), (gen, 0.082, 0.034), ahsap, pah=0.009, don=(1.5, 0, 0))
    for t in (0.25, 0.55, 0.85):                             # sırtlık çıtaları, ayağa yapışık
        n.kutu((0, -0.168 - 0.11 * t, 0.40 + 0.5 * t), (gen, 0.032, 0.10), ahsap, pah=0.009, don=(13, 0, 0))


@model
def Bank01():
    n = Nesne("Bank01", 8)
    bank_yap(n)
    n.c_kutu((0, 0, 0.23), (1.7, 0.5, 0.46))
    n.c_kutu((0, -0.25, 0.66), (1.7, 0.1, 0.46), (13, 0, 0))
    n.bitir("Dekor")


if "SADECE_TANIM" not in globals():
    calistir()
