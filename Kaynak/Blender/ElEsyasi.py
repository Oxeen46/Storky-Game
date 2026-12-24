# Storky · Kişilerin elindeki eşyalar: süpürge, olta, misina, olta mantarı, fincan, tepsi, onarılan ağ (Oturum 44).
# Çalıştırma: blender -b --factory-startup -P ElEsyasi.py -- [Ad1 Ad2 ...]
# Merkezler tutma yerindedir (süpürgede yerdeki uç, misinada üst uç, tepside alt orta). Kişiye KoyluKurucu bağlar.
import os
exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "KaliteKiti.py"), encoding="utf-8").read())


@model
def Supurge01():
    n = Nesne("Supurge01", 3)
    n.torna([(0.120, 0), (0.104, 0.10), (0.094, 0.125), (0.066, 0.20), (0.058, 0.222), (0.020, 0.31)],
            ["D5.8", "D13.0", "D5.9", "D13.0", "D5.7"], 12, olcek=(1.0, 0.42), kapak=(True, True))
    for i, x in enumerate((-0.095, -0.05, 0.0, 0.05, 0.095)):          # uçtaki ot tutamları
        n.torna([(0.020, 0.03), (0.024, 0.0), (0.012, -0.016)], ["D5.7", "D5.9", "D5.8"][i % 3], 5, (x, 0, 0), kapak=(True, True))
    n.silindir((0, 0, 0.28), (0, 0, 1.44), 0.0135, ["D3.3"], 7, 0.0125)
    n.kure((0, 0, 1.44), 0.018, "D13.0", 1)
    n.bitir("Dekor")


@model
def Capa01():
    """Bahçe çapası: merkez yerdeki ağız, sap yukarı uzanır, ağız öne (+Y) bakar."""
    n = Nesne("Capa01", 10)
    n.silindir((0, -0.02, 0.10), (0, 0, 1.30), 0.0155, ["D3.3"], 7, 0.0135)
    n.kure((0, 0, 1.30), 0.019, "D5.2", 1)
    n.silindir((0, -0.024, 0.085), (0, -0.018, 0.165), 0.024, "D11.4", 8)
    n.boru([(0, -0.02, 0.125), (0, 0.045, 0.135), (0, 0.090, 0.105)], [0.013, 0.012, 0.011], "D11.4", 6)
    U = [Vector((x * w, y, z)) for (y, z, w) in ((0.082, 0.115, 0.060), (0.122, 0.0, 0.085)) for x in (-1, 1)]
    k = Vector((0, 0.011, 0.004))
    P = U + [v + k for v in U]
    n.ag(P, [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)], "D11.5")
    n.bitir("Dekor")


@model
def Olta01():
    n = Nesne("Olta01", 4)
    n.silindir((0, 0, -0.34), (0, 0, 0.10), 0.015, "D5.2", 8)
    n.silindir((0, 0, -0.36), (0, 0, -0.33), 0.018, "D13.8", 8)
    P = [(0, 0, 0.10), (0, 0.004, 0.55), (0, 0.022, 1.05), (0, 0.062, 1.50), (0, 0.130, 1.88)]
    n.boru(P, [0.0115, 0.009, 0.007, 0.0052, 0.0036], "D3.1", 6)
    n.silindir((0, 0, 0.10), (0, 0, 0.125), 0.0155, "D11.10", 8)
    with n.yer((0, 0.045, 0.02)):                                       # makara: elin önünde, sapın altında
        n.silindir((0, -0.035, 0), (0, 0.0, 0), 0.007, "D11.2", 6)
        n.silindir((-0.022, 0.014, 0), (0.022, 0.014, 0), 0.030, "D11.4", 10)
        n.silindir((-0.027, 0.014, 0), (-0.022, 0.014, 0), 0.036, "D13.0", 10)
        n.silindir((0.022, 0.014, 0), (0.027, 0.014, 0), 0.036, "D13.0", 10)
        n.boru([(0.027, 0.014, 0), (0.046, 0.014, 0), (0.046, 0.040, 0.010)], 0.004, "D11.1", 5)
        n.kure((0.050, 0.044, 0.012), 0.009, "D13.8", 1)
    for z, y in ((0.62, 0.007), (1.10, 0.026), (1.52, 0.065)):         # halkalar
        n.halka(0.007, 0.0105, -0.0025, 0.0025, "D11.4", 8, (0, y + 0.017, z), (8, 0, 0))
    n.bitir("Dekor")


@model
def Misina01():
    n = Nesne("Misina01", 5)                                           # 1 m; Unity'de suya kadar uzatılır
    n.silindir((0, 0, -1.0), (0, 0, 0.0), 0.0028, "D13.7", 3)
    n.bitir("Dekor")


@model
def OltaMantari01():
    n = Nesne("OltaMantari01", 6)
    n.torna([(0.0, -0.040), (0.030, -0.022), (0.038, 0.0), (0.030, 0.024), (0.008, 0.044)], ["D13.7", "D13.7", "D13.0", "D13.0"], 10, kapak=(False, True))
    n.silindir((0, 0, 0.04), (0, 0, 0.095), 0.0045, "D13.8", 5)
    n.bitir("Dekor")


def _fincan(n, renk, kenar, k=12):
    n.torna([(0.024, -0.030), (0.034, -0.014), (0.037, 0.018), (0.038, 0.034)], [renk, renk, kenar], k, kapak=(True, False))
    n.torna([(0.038, 0.034), (0.033, 0.034), (0.032, 0.020), (0.0, 0.020)], [kenar, renk, "D3.0"], k, acik=True)


@model
def Fincan01():
    n = Nesne("Fincan01", 7)                                           # tutma yeri kulp; gövde kulbun solunda (sağ elle tutulur)
    with n.yer((-0.056, 0, 0)):
        _fincan(n, "D13.7", "D9.2")
        n.boru([(0.036, 0, 0.022), (0.058, 0, 0.020), (0.062, 0, -0.002), (0.034, 0, -0.012)], 0.0055, "D13.7", 5)
    n.bitir("Dekor")


@model
def Tepsi01():
    n = Nesne("Tepsi01", 8)
    n.torna([(0.150, 0), (0.172, 0.014), (0.178, 0.026), (0.172, 0.026), (0.150, 0.010), (0, 0.010)], ["D11.3", "D11.4", "D11.5", "D11.4", "D11.4"], 16, kapak=(True, False))
    for x, y, a in ((-0.070, 0.030, 40), (0.050, 0.065, -30)):
        with n.yer((x, y, 0.046), (0, 0, a)):
            n.torna([(0.054, -0.036), (0.054, -0.030)], "D13.7", 8, kapak=(False, True))
            _fincan(n, "D13.7", "D9.2", 8)
            n.boru([(0.036, 0, 0.022), (0.056, 0, 0.018), (0.034, 0, -0.012)], 0.0055, "D13.7", 4)
    n.torna([(0.030, 0.010), (0.032, 0.080), (0.014, 0.115), (0.014, 0.150), (0.017, 0.156)], ["D9.8", "D9.8", "D9.7", "D5.2"], 8, (0.030, -0.075, 0), kapak=(True, True))
    n.bitir("Dekor")


@model
def KucakAgi01():
    """Oturan balıkçının kucağından yere dökülen ağ: baklava örgü, üst kenarda ip ve mantarlar."""
    n = Nesne("KucakAgi01", 9)
    M, N = 11, 15
    ort = [(0.31, 0.80), (0.345, 0.67), (0.375, 0.57), (0.455, 0.545), (0.525, 0.46), (0.560, 0.30), (0.590, 0.12), (0.655, -0.02), (0.80, -0.085), (0.95, -0.09)]

    def yuzey(u, v):
        t = v * (len(ort) - 1)
        i = min(int(t), len(ort) - 2)
        f = t - i
        y, z = (ort[i][k] + (ort[i + 1][k] - ort[i][k]) * f for k in (0, 1))
        en = 0.23 + 0.20 * v
        w = min(1, v * 2.5)
        y += w * (0.030 * math.sin(u * 7.0 + v * 2) + 0.020 * math.sin(u * 13 + 1)) - 0.10 * abs(u) ** 2 * (1 - v)
        z += -0.10 * abs(u) ** 2.4 * (1 - abs(v - .5) * 1.2) + (0.03 * abs(u) if v < .1 else 0)
        return Vector((u * en, y, max(z, -0.092 + 0.012 * (1 + math.sin(u * 9 + v * 20)))))
    D = [[yuzey(-1 + 2 * i / (M - 1), j / (N - 1)) for i in range(M)] for j in range(N)]

    def ip(a, b, w=0.0042):
        t = (b - a).normalized()
        k = t.cross(Vector((0, -0.8, 0.6))).normalized() * w
        ust = k.cross(t).normalized() * w * 0.7
        P = [a + k, a - k, a + ust, b + k, b - k, b + ust]
        n.ag(P, [(0, 1, 4, 3), (1, 2, 5, 4), (2, 0, 3, 5)], "D9.13", kapali=False)
    for j in range(N - 1):
        for i in range(M - 1):
            if (i + j) % 2: ip(D[j][i], D[j + 1][i + 1])
            else: ip(D[j][i + 1], D[j + 1][i])
    n.boru(D[0], 0.008, "D5.2", 5)
    n.boru([D[j][0] for j in range(N)], 0.007, "D5.3", 4)
    n.boru([D[j][M - 1] for j in range(N)], 0.007, "D5.3", 4)
    for j in (6, 9, 12):
        for i in (0, M - 1): n.kure(D[j][i], 0.026, "D13.1", 1, (1, 1, 1.3))
    n.bitir("Dekor")


calistir()
