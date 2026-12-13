# Storky · Doğa ve tarla: meyveli ağaçlar, çiçekler, kaktüs, kayalar, buğday, bağ ve bostan (Oturum 26).
# Çalıştırma: blender -b --factory-startup -P YeniDoga.py -- [Ad1 Ad2 ...]
exec(open(r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\Kaynak\Blender\KaliteKiti.py", encoding="utf-8").read())

Y0, Y1, Y2, Y3 = ["D1.0", "D1.1", "D1.2"], ["D1.1", "D1.2", "D1.3"], ["D1.2", "D1.3", "D1.4"], ["D1.3", "D1.4", "D1.5"]
GOVDE = ["D3.0", "D3.1", "D3.2"]


# ---------------------------------------------------------------- Yardımcılar
def top(n, c, r, ton, olcek=(1, 1, 0.85), bol=2, oynat=0.1, tohum=0):
    """Fasetli yaprak kümesi: alt koyu, üst açık."""
    g = random.Random(tohum)
    fs = n.kure(c, r, ton[1], bol, olcek)
    vs = list({v for f in fs for v in f.verts})
    c = Vector(c)
    for v in vs:
        v.co = c + (v.co - c) * (1 + g.uniform(-oynat, oynat))
    for f in fs:
        f.normal_update()
        k = f.normal.z + g.uniform(-0.15, 0.15)
        n.boya([f], ton[0] if k < -0.25 else ton[2] if k > 0.45 else ton[1])
    return fs


def yuzey(merkez, r, olcek, a, e):
    """Küme yüzeyinde nokta ve dışa yön (a: çevre, e: yükseklik açısı)."""
    d = Vector((math.cos(a) * math.cos(e), math.sin(a) * math.cos(e), math.sin(e)))
    return Vector(merkez) + Vector((d.x * r * olcek[0], d.y * r * olcek[1], d.z * r * olcek[2])), d


# ---------------------------------------------------------------- Meyve ağaçları
def meyve_agaci(ad, tohum, boy, gen, ton, meyve, olcek, adet, cicek=None, kume=6):
    """Çatallı gövde, kümelerden taç; meyveler ortak setten, dala sapıyla asılı durur."""
    n = Nesne(ad, tohum)
    g = random.Random(tohum)
    gh = boy * 0.32
    egri = g.uniform(-0.12, 0.12)
    n.boru([(0, 0, -0.3), (0, 0, 0.0), (egri * 0.6, 0.03, gh * 0.5), (egri, 0.0, gh)], [0.30, 0.25, 0.17, 0.15], GOVDE[1], 8)
    for k in range(5):                                   # kök çıkıntıları
        a = 2 * math.pi * k / 5 + g.uniform(-0.3, 0.3)
        d = Vector((math.cos(a), math.sin(a), 0))
        n.boru([d * 0.12 + Vector((0, 0, 0.28)), d * 0.26 + Vector((0, 0, 0.06)), d * 0.42 + Vector((0, 0, -0.1))],
               [0.09, 0.08, 0.04], GOVDE[0], 5)
    kumeler = []
    R0 = gen * 0.30
    merkez = Vector((egri, 0, gh + R0 * 1.05))
    kumeler.append((merkez + Vector((0, 0, R0 * 0.45)), R0))
    for i in range(kume - 1):
        a = 2 * math.pi * i / (kume - 1) + g.uniform(-0.25, 0.25)
        rr = R0 * g.uniform(0.66, 0.85)
        c = merkez + Vector((math.cos(a) * (gen / 2 - rr), math.sin(a) * (gen / 2 - rr), g.uniform(-0.25, 0.25) * R0))
        n.boru([(egri * 0.8, 0, gh * 0.8), Vector((egri, 0, gh * 1.02)) * 0.4 + c * 0.6, c], [0.11, 0.075, 0.04], GOVDE[1], 6)
        kumeler.append((c, rr))
    ol = (1, 1, 0.82)
    for k, (c, r) in enumerate(kumeler):
        top(n, c, r, ton, ol, 2, 0.09, tohum * 31 + k)

    def icinde(p, haric):
        return any(Vector(((p.x - c.x) / r, (p.y - c.y) / r, (p.z - c.z) / (r * 0.82))).length < 1.0
                   for i, (c, r) in enumerate(kumeler) if i != haric)
    kon, dene = [], 0
    while len(kon) < adet and dene < 4000:
        dene += 1
        i = g.randrange(len(kumeler))
        c, r = kumeler[i]
        a, e = g.uniform(0, 6.28), g.uniform(-0.75, 0.55)
        p, d = yuzey(c, r * 1.0, ol, a, e)
        if icinde(p, i) or any((p - q).length < 0.42 for q in kon):
            continue
        kon.append(p)
        if cicek:
            n.cicek(p + d * 0.03, 0.17, cicek, "D12.0", 5,
                    don=(math.degrees(math.acos(max(-1, min(1, d.z)))) * 0.8, 0, math.degrees(math.atan2(d.y, d.x)) + 90))
        if meyve:
            m = meyve[g.randrange(len(meyve))]
            asili = p + d * 0.1 - Vector((0, 0, 0.1 * olcek))
            n.boru([p - d * 0.06, p + d * 0.07 + Vector((0, 0, 0.02)), asili + Vector((0, 0, 0.075 * olcek))], 0.011, GOVDE[0], 4)
            if callable(m):
                m(n, asili, olcek)
            else:
                n.esya(m, asili, (g.uniform(-12, 12), g.uniform(-12, 12), g.uniform(0, 360)), olcek)
            n.yaprak_dal(asili + Vector((0, 0, 0.08 * olcek)), Vector((d.y, -d.x, 0.3)), 0.26, 0.13, ton[2], 0.3, 0.012)
    n.c_kutu((0, 0, gh / 2 + 0.2), (0.45, 0.45, gh + 0.4))
    n.bitir("Doga", [((0.8, 1, 0.25), 1.12), ((-0.5, 1, -0.02), 2.4, (gen * 0.18, gen * 0.3, gh + R0 * 0.8)), ((0.1, 1, 0.12), 1)])


def nar(n, p, s):
    """Nar: hafif köşeli küre ve tepesinde taç."""
    p = Vector(p)
    n.torna([(0, 0), (0.03, 0.006), (0.046, 0.032), (0.044, 0.062), (0.022, 0.084), (0.012, 0.088)],
            ["D15.0", "D12.2", "D12.2", "D12.2", "D12.9"], 9, p, olcek=(s, s)) if s == 1 else None
    if s != 1:
        with n.yer(p, (180, 0, 0), s):           # taç aşağı bakar, dalda olduğu gibi
            n.torna([(0, -0.085), (0.026, -0.078), (0.047, -0.05), (0.045, -0.022), (0.02, -0.002), (0.013, 0.004), (0.02, 0.022)],
                    ["D12.2", "D12.2", "D12.2", "D15.0", "D12.9", "D12.9"], 10, kapak=(True, True))


def kiraz(n, p, s):
    """İkili kiraz: ortak sapta iki yuvarlak."""
    p = Vector(p)
    tepe = p + Vector((0, 0, 0.085 * s))
    for k in (-1, 1):
        q = p + Vector((k * 0.04 * s, 0.01 * k * s, -0.02 * s * (k + 1)))
        n.boru([tepe, (tepe + q) / 2 + Vector((k * 0.012 * s, 0, 0.01 * s)), q + Vector((0, 0, 0.028 * s))], 0.004 * s, "D1.3", 4)
        n.kure(q, 0.034 * s, "D13.0" if k < 0 else "D12.9", 1)


@model
def Elma01():
    meyve_agaci("Elma01", 16, 5.0, 4.2, Y1, ["KirmiziElma", "KirmiziElma", "KirmiziElma", "YesilElma"], 2.6, 22)


@model
def Portakal01():
    meyve_agaci("Portakal01", 17, 4.6, 3.8, Y0, ["Portakal"], 2.6, 24)


@model
def Limon01():
    def limon(n, p, s):
        n.esya("Limon", Vector(p) + Vector((0, 0, 0.05 * s)), (n.rng.uniform(60, 100), 0, n.rng.uniform(0, 360)), s)
    meyve_agaci("Limon01", 18, 4.5, 3.8, Y2, [limon], 2.7, 24)


@model
def Kiraz01():
    meyve_agaci("Kiraz01", 19, 5.0, 4.4, ["D12.3", "D12.12", "D12.12"], [kiraz], 2.8, 34, cicek="D12.5")


@model
def Nar01():
    meyve_agaci("Nar01", 25, 4.0, 3.4, Y0, [nar], 3.0, 15)


# ---------------------------------------------------------------- Çiçekler
def cicek_obegi(ad, tohum, renkler, gobek, tac=6, kat=1, adet=11):
    """Gerçek çiçek öbeği: dipte uzun yapraklar, ayrı saplarda taç yapraklı çiçekler ve birkaç tomurcuk."""
    n = Nesne(ad, tohum)
    g = random.Random(tohum)
    for k in range(26):
        a, r = g.uniform(0, 6.28), g.uniform(0.02, 0.26)
        d = Vector((math.cos(a), math.sin(a), g.uniform(0.7, 1.7)))
        n.yaprak_dal((math.cos(a) * r, math.sin(a) * r, 0), d, g.uniform(0.26, 0.44), 0.09, ["D1.1", "D1.2", "D1.3"], 0.25, 0.01)
    for k in range(adet):
        a = 2.4 * k
        r = 0.31 * math.sqrt((k + 0.3) / adet)
        e = r * 60
        h = g.uniform(0.34, 0.5) * (1.12 - r * 0.8)
        alt = Vector((math.cos(a) * r * 0.45, math.sin(a) * r * 0.45, 0))
        uc = Vector((math.cos(a) * r, math.sin(a) * r, h))
        n.boru([alt, (alt + uc) / 2 + Vector((0, 0, 0.03)), uc], 0.009, "D1.2", 4)
        don = (e * 1.1, 0, math.degrees(a) + 90)
        if k % 5 == 4:                                       # tomurcuk
            n.kure(uc + Vector((0, 0, 0.02)), 0.03, renkler, 1, (1, 1, 1.3))
            n.torna([(0.008, -0.012), (0.03, 0.01)], "D1.2", 5, uc, acik=True)
        else:
            n.cicek(uc, g.uniform(0.085, 0.11), renkler, gobek, tac, don, kat)
    n.bitir("Doga", TEPE)


TEPE = [((0.7, 1, 0.6), 1.05), ((-1, -0.6, 1.3), 1.05), ((0.1, 1, 0.12), 1)]


@model
def CicekObekKirmizi01():
    cicek_obegi("CicekObekKirmizi01", 39, ["D12.2", "D13.0"], "D12.14", 5, 2)


@model
def CicekObekSari01():
    cicek_obegi("CicekObekSari01", 40, ["D12.0", "D12.10"], "D12.1", 7, 1)


@model
def CicekObekMor01():
    cicek_obegi("CicekObekMor01", 41, ["D12.4", "D12.7"], "D12.0", 6, 1)


@model
def CicekObekBeyaz01():
    cicek_obegi("CicekObekBeyaz01", 42, ["D12.5"], "D12.0", 8, 1)


@model
def Lavanta01():
    """4 m'lik lavanta sırası: gri yeşil öbekler, her başakta üst üste küçük çiçek halkaları."""
    n = Nesne("Lavanta01", 43)
    g = random.Random(43)
    for i in range(6):
        x = -1.65 + i * 0.66
        y0 = g.uniform(-0.04, 0.04)
        n.kure((x, y0, 0.1), 0.22, "D1.6", 1, (1, 1, 0.6))
        for k in range(34):                               # ince, dik gri yeşil yapraklar
            a, e = 2.4 * k, 1.25 * math.sqrt((k + 0.5) / 34)
            d = Vector((math.cos(a) * math.sin(e), math.sin(a) * math.sin(e), math.cos(e)))
            p = Vector((x, y0, 0.04)) + Vector((d.x * 0.13, d.y * 0.13, 0))
            n.yaprak_dal(p, d, g.uniform(0.32, 0.44), 0.07, ["D1.7", "D1.8", "D1.9", "D1.8"], 0.12, 0.008)
        for k in range(21):
            a, e = 2.4 * k, 1.0 * math.sqrt((k + 0.4) / 21)
            d = Vector((math.cos(a) * math.sin(e), math.sin(a) * math.sin(e), math.cos(e)))
            p = Vector((x, y0, 0.1)) + Vector((d.x * 0.16, d.y * 0.16, 0.1))
            L = g.uniform(0.42, 0.55)
            n.boru([p, p + d * L], 0.008, "D1.8", 3)
            q = d.to_track_quat('Z', 'Y').to_euler()
            don = tuple(math.degrees(v) for v in q)
            renk = g.choice(["D12.7", "D12.4", "D12.7"])
            n.torna([(0, -0.03), (0.036, 0.025), (0.024, 0.06), (0.036, 0.11), (0, 0.21)],
                    renk, 4, p + d * (L - 0.04), don)
    n.bitir("Doga", [((0.5, 1, 0.5), 1.1), ((-1, -0.6, 0.9), 1.3), ((0.3, 1, 0.2), 2.6, (0.8, 0, 0.35))])


@model
def Kaktus01():
    """Frenk inciri: üst üste yassı kürekler, diken noktaları, pembe-kırmızı meyveler ve sarı çiçek."""
    n = Nesne("Kaktus01", 28)
    g = random.Random(28)

    def kurek(dip, boy, gen, egim, yon, derinlik):
        with n.yer(dip, (0, 0, yon)):
            with n.yer((0, 0, 0), (0, egim, 0)):
                prof = [(0.00, 0.16), (0.14, 0.30), (0.34, 0.46), (0.58, 0.5), (0.78, 0.42), (0.92, 0.26), (1.0, 0.08)]
                kal = 0.15 * boy
                P, Y = [], []
                for z, w in prof:
                    for s in (1, -1):
                        P += [(w * gen * s, 0, z * boy), (w * gen * 0.62 * s, kal * 0.5 * s * min(1, w * 2.4), z * boy),
                              (-w * gen * 0.62 * s, kal * 0.5 * s * min(1, w * 2.4), z * boy)]
                for k in range(len(prof) - 1):
                    for j in range(6):
                        Y.append((k * 6 + j, k * 6 + (j + 1) % 6, k * 6 + 6 + (j + 1) % 6, k * 6 + 6 + j))
                Y += [tuple(range(5, -1, -1)), tuple(len(P) - 6 + j for j in range(6))]
                fs = n.ag(P, Y, "D1.12")
                for f in fs:
                    k = f.normal.z + f.normal.y * 0.4
                    n.boya([f], "D1.11" if k < -0.15 else "D1.13" if k > 0.35 else "D1.12")
                for s in (1, -1):                                # diken demetleri
                    for zz in (0.3, 0.5, 0.7):
                        for xx in (-0.22, 0, 0.22):
                            if abs(xx) < 0.2 or zz != 0.3:
                                y0 = kal * 0.5 * (1.0 if abs(xx) < 0.1 else 0.92)
                                n.kure((xx * gen * 1.2, s * y0, zz * boy + (0.04 if xx else 0)), 0.018, "D12.13", 1)
                M = n.T.copy()
                meyveli = derinlik >= 1
                if meyveli:
                    for t in (-0.5, 0.0, 0.5):
                        if g.random() < 0.8:
                            x, z = math.sin(t) * gen * 0.42, boy * (0.60 + 0.4 * math.cos(t * 1.15))
                            with n.yer((x, 0, z - 0.02), (0, math.degrees(t) * 1.2, 0)):
                                n.torna([(0.03, 0), (0.052, 0.05), (0.05, 0.10), (0.032, 0.125)], "D12.9" if g.random() < 0.5 else "D12.3", 7)
                                if g.random() < 0.45:
                                    n.cicek((0, 0, 0.12), 0.085, "D12.0", "D12.1", 6)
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
    for k in range(5):
        a = k * 1.26
        n.kaya((math.cos(a) * 0.5, math.sin(a) * 0.42, -0.02), (0.22, 0.18, 0.11), ["D6.6", "D6.7", "D6.8"], k, bol=2)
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
            n.kutu((0, s * (D / 2 - 0.014), z), (G - 0.05, 0.028, 0.088), ["D3.3", "D3.4"], pah=0.006)
            n.kutu((s * (G / 2 - 0.014), 0, z), (0.028, D - 0.05, 0.088), ["D3.3", "D3.4"], pah=0.006)
    for x in (-1, 1):
        for y in (-1, 1):
            n.kutu((x * (G / 2 - 0.02), y * (D / 2 - 0.02), 0.175), (0.06, 0.06, 0.35), "D3.2", pah=0.008)
    for s in (-1, 1):
        n.kutu((0, s * (D / 2 - 0.005), H + 0.005), (G + 0.05, 0.06, 0.024), "D3.5", pah=0.006)
        n.kutu((s * (G / 2 - 0.005), 0, H + 0.005), (0.06, D - 0.05, 0.024), "D3.5", pah=0.006)
    n.kutu((0, 0, 0.16), (G - 0.06, D - 0.06, 0.25), "D4.0")
    for k in range(34):
        x, y = g.uniform(-0.48, 0.48), g.uniform(-0.12, 0.12)
        a = math.atan2(y * 4, x * 0.6)
        d = Vector((math.cos(a), math.sin(a), g.uniform(0.6, 1.6)))
        n.yaprak_dal((x, y, 0.27), d, g.uniform(0.16, 0.26), 0.1, Y1, 0.3, 0.01)
    for k in range(13):
        x = -0.46 + 0.92 * k / 12
        y = 0.09 * math.sin(k * 2.2)
        h = g.uniform(0.46, 0.6)
        uc = Vector((x + g.uniform(-0.03, 0.03), y * 1.5, h))
        n.boru([(x, y, 0.27), uc], 0.007, "D1.2", 4)
        renk = ["D12.2", "D12.3", "D12.5"][k % 3]
        n.cicek(uc, 0.07, renk, "D12.0", 5, (y * 220, 0, 0 if y < 0 else 180), 2 if k % 2 else 1)
    for k in range(6):                                  # önden sarkan sarmaşık
        x = -0.44 + k * 0.176
        s = 1 if k % 2 else -1
        P = [(x, s * 0.14, 0.31), (x, s * 0.215, 0.36), (x + 0.02, s * 0.235, 0.26), (x - 0.01, s * 0.225, 0.14)]
        n.boru(P, 0.006, "D1.1", 4)
        for j in (1, 2, 3):
            n.yaprak_dal(P[j], (g.uniform(-1, 1), s * 0.9, 0.2), 0.08, 0.07, Y2, 0.5, 0.008)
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
    bpy.context.view_layer.update()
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
    """Bağ sırası: direkler, iki sıra tel, kıvrık kütükler, yapraklar ve salkımlar. Uç uca eklenir (pivot sol ucun direği)."""
    n = Nesne(ad, tohum)
    g = random.Random(tohum)
    for x in (0, L / 2):
        n.kutu((x, 0, 0.8), (0.09, 0.09, 1.6), "D3.7", pah=0.012)
        n.kutu((x, 0, 1.61), (0.07, 0.07, 0.04), "D3.9", pah=0.01)
    for z in (0.75, 1.2, 1.5):
        n.boru([(0, 0, z), (L / 4, 0, z - 0.02), (L / 2, 0, z), (L * 3 / 4, 0, z - 0.02), (L, 0, z)], 0.008, "D11.3", 4)
    kok = int(L / 1.0)
    for i in range(kok):
        x = (i + 0.5) * L / kok
        n.boru([(x, 0, -0.1), (x + 0.05, 0.03, 0.25), (x - 0.04, -0.02, 0.5), (x, 0, 0.76)], [0.07, 0.055, 0.045, 0.04], "D3.1", 6)
        for s in (-1, 1):
            n.boru([(x, 0, 0.72), (x + s * 0.2, 0.02, 0.8), (x + s * 0.48, 0, 0.78)], [0.035, 0.028, 0.018], "D3.1", 5)
            n.boru([(x + s * 0.25, 0, 0.8), (x + s * 0.28, 0.03, 1.15), (x + s * 0.2, 0, 1.5)], [0.018, 0.013, 0.008], "D3.2", 4)
    for k in range(int(L * 40)):
        x, z = g.uniform(0.05, L - 0.05), 0.72 + 0.95 * g.betavariate(1.6, 1.4)
        s = g.choice((-1, 1))
        b = g.uniform(0.21, 0.30)
        p = Vector((x, s * g.uniform(0.02, 0.1), z + 0.1))
        d = Vector((g.uniform(-0.6, 0.6), s * g.uniform(0.2, 0.75), -1)).normalized()     # ucu aşağı, yüzü dışa
        y = d.cross(Vector((0, s, 0.25))).normalized()
        a = p + d * b
        c = g.choice(Y1 + ["D1.3"])
        dus = Vector((0, -s * b * 0.12, 0))
        # asma yaprağı: beş dilimli yıldızımsı levha
        n.yaprak([p, p + d * b * 0.25 - y * b * 0.55, p + d * b * 0.5 - y * b * 0.3 + dus * 0.3, p + d * b * 0.75 - y * b * 0.5 + dus * 0.6, a + dus,
                  p + d * b * 0.75 + y * b * 0.5 + dus * 0.6, p + d * b * 0.5 + y * b * 0.3 + dus * 0.3, p + d * b * 0.25 + y * b * 0.55], c, kal=0.01)
    for k in range(int(L * 2.2)):
        x = (k + 0.5) / 2.2 + g.uniform(-0.1, 0.1)
        s = 1 if k % 2 else -1
        c = Vector((x, s * 0.17, g.uniform(0.82, 1.0)))
        n.boru([c + Vector((0, -s * 0.1, 0.12)), c + Vector((0, 0, 0.05))], 0.007, "D1.3", 4)
        for j in range(11):
            t = j / 11
            r = 0.07 * (1 - t * 0.75)
            a = j * 2.4
            n.kure(c + Vector((math.cos(a) * r, math.sin(a) * r + s * 0.06, 0.03 - t * 0.24)), 0.042, uzum, 1)
    n.c_kutu((L / 2, 0, 0.8), (L, 0.3, 1.6))
    n.bitir("Doga", [((0.4, 1, 0.35), 1.1), ((-1, -0.6, 0.5), 1.1), ((0.1, 1, 0.1), 2.6, (L * 0.3, 0, 1.0))])


@model
def AsmaSirasi01():
    asma("AsmaSirasi01", 111, 4.0, ["D15.6", "D15.6", "D13.6"])


@model
def AsmaSirasi02():
    asma("AsmaSirasi02", 112, 4.0, ["D15.12", "D1.5", "D13.10"])


def tarh(n, L, W, h=0.14):
    """Sürülmüş toprak sırası: kabarık, uçları yuvarlanmış."""
    k = [(-W / 2, -0.02), (-W * 0.36, h * 0.7), (-W * 0.14, h), (W * 0.14, h), (W * 0.36, h * 0.7), (W / 2, -0.02)]
    g = n.rng
    m = int(L / 0.28)
    P, Y, C = [], [], []
    for i in range(m + 1):
        s = 1 if 0 < i < m else 0.7
        for (y, z) in k:
            P.append((-L / 2 + L * i / m, y * s, (z * s + (g.uniform(-0.02, 0.02) if z > 0 else 0)) if s == 1 else z * 0.15))
    for i in range(m):
        for j in range(5):
            Y.append((i * 6 + j, i * 6 + 6 + j, i * 6 + 7 + j, i * 6 + 1 + j))
            C.append(g.choice(["D4.1", "D4.2"]) if j in (1, 2, 3) else "D4.0")
    n.ag(P, Y, lambda i: C[i], kapali=False)


@model
def LahanaSirasi01():
    """Bostan sırası: dört iri lahana; dış yapraklar açılır, göbek sıkı sarılıdır."""
    n = Nesne("LahanaSirasi01", 121)
    g = random.Random(121)
    tarh(n, 2.6, 0.7)
    for i in range(4):
        x = -0.96 + i * 0.64
        with n.yer((x, 0, 0.13), (0, 0, g.uniform(0, 60)), g.uniform(0.92, 1.08)):
            fs = n.kure((0, 0, 0.14), 0.135, "D1.5", 2, (1, 1, 0.92), bozul=0.15)
            for f in fs:
                n.boya([f], "D15.12" if f.normal.z > 0.5 else g.choice(["D1.4", "D1.5"]))
            for kat, (ad, r, h, c) in enumerate(((6, 0.19, 0.2, ["D1.4", "D1.5"]), (7, 0.27, 0.15, ["D1.3", "D1.4"]), (7, 0.34, 0.06, ["D1.2", "D1.3"]))):
                for k in range(ad):
                    a = 2 * math.pi * (k + kat * 0.5) / ad
                    d, s = Vector((math.cos(a), math.sin(a), 0)), Vector((-math.sin(a), math.cos(a), 0))
                    w = r * 0.62
                    up = Vector((0, 0, 1))
                    renk = g.choice(c)
                    orta = [d * 0.07 + up * 0.02, d * r * 0.66 + up * h * 0.62, d * r + up * h]
                    for q in (-1, 1):
                        n.yaprak([orta[0], orta[1], d * r * 0.62 + s * q * w + up * (h * 0.9 + 0.03), d * r * 0.2 + s * q * w * 0.5 + up * (h * 0.4 + 0.02)], renk, kal=0.012)
                        n.yaprak([orta[1], orta[2], d * r * 0.95 + s * q * w * 0.55 + up * (h + 0.045), d * r * 0.62 + s * q * w + up * (h * 0.9 + 0.03)], renk, kal=0.012)
                    n.boru([orta[0] + up * 0.008, orta[1] + up * 0.01, orta[2] + up * 0.006], [0.012, 0.009, 0.004], "D7.5", 3)
    n.bitir("Doga")


@model
def DomatesSirasi01():
    """Sırıkta domates: çatılı sırıklar, bağlanmış saplar, farklı olgunlukta domatesler (ortak set)."""
    n = Nesne("DomatesSirasi01", 131)
    g = random.Random(131)
    tarh(n, 2.8, 0.7)
    for i in range(4):
        x = -1.05 + i * 0.7
        for s in (-1, 1):
            n.boru([(x, s * 0.28, 0), (x, -s * 0.03, 1.55)], 0.016, "D5.8", 5)
        n.halka(0.018, 0.04, 1.43, 1.48, "D5.6", 6, (x, 0, 0))
        for s in (-1, 1):
            P = [Vector((x + 0.02, s * 0.25, 0.1)), Vector((x - 0.04, s * 0.19, 0.5)), Vector((x + 0.05, s * 0.11, 0.95)), Vector((x, s * 0.05, 1.38))]
            n.boru(P, [0.016, 0.014, 0.011, 0.007], "D1.2", 5)
            for k in range(11):
                t = 0.1 + 0.9 * k / 10
                j = min(2, int(t * 3))
                p = P[j].lerp(P[j + 1], t * 3 - j)
                a = k * 2.4 + s
                d = Vector((math.cos(a), math.sin(a) * 0.8 + s * 0.5, 0.35)).normalized()
                for (o, b) in ((0.1, 0.13), (0.18, 0.15), (0.26, 0.14)):           # bileşik yaprak
                    y = d.cross(Vector((0, 0, 1))).normalized()
                    q = p + d * o
                    if b == 0.14:
                        n.yaprak_dal(q, d, b, 0.08, Y1, 0.5, 0.008)
                    else:
                        n.yaprak_dal(q, y + d * 0.6, b, 0.07, Y1, 0.4, 0.008)
                        n.yaprak_dal(q, -y + d * 0.6, b, 0.07, Y1, 0.4, 0.008)
                n.boru([p, p + d * 0.28], 0.006, "D1.2", 3)
                if k in (1, 3, 5, 7):
                    for c in range(2):
                        e = a + 1.2 + c * 0.9
                        q = p + Vector((math.cos(e) * 0.07, math.sin(e) * 0.05 + s * 0.06, -0.09 - c * 0.05))
                        n.boru([p, q + Vector((0, 0, 0.07))], 0.005, "D1.3", 3)
                        if k == 7:
                            n.kure(q + Vector((0, 0, 0.035)), 0.034, "D15.2", 1)
                        else:
                            n.esya("Domates", q, (0, 0, g.uniform(0, 360)), 1.35)
    n.c_kutu((0, 0, 0.75), (2.5, 0.4, 1.5))
    n.bitir("Doga", [((0.5, 1, 0.35), 1.1), ((-1, -0.6, 0.5), 1.1), ((0.1, 1, 0.1), 2.2, (0.3, 0, 0.8))])


@model
def KabakSirasi01():
    """Yerde yayılan kabak bitkisi: kalın sürgünler, geniş yapraklar, sarı çiçek ve iri kabaklar."""
    n = Nesne("KabakSirasi01", 141)
    g = random.Random(141)
    tarh(n, 2.8, 1.0, 0.1)
    kabaklar = [(-0.95, 0.1, 1.5), (-0.2, -0.18, 1.9), (0.62, 0.16, 1.7), (1.1, -0.22, 1.1)]
    for x, y, s in kabaklar:
        n.esya("Kabak", (x, y, 0.06), (g.uniform(-8, 8), g.uniform(-8, 8), g.uniform(0, 360)), s)
    for j, y0 in enumerate((-0.05, 0.05)):
        P = [(-1.35 + i * 0.3, y0 + 0.3 * math.sin(i * 1.3 + j * 3), 0.13 + 0.03 * math.sin(i * 2)) for i in range(10)]
        n.boru(P, 0.02, "D1.2", 5)
        for i in range(1, 10):
            for s in (-1, 1):
                p = Vector(P[i])
                if any(math.hypot(p.x - a, p.y + s * 0.15 - b) < 0.16 * k for a, b, k in kabaklar):
                    continue
                d = Vector((g.uniform(-0.5, 0.5), s * g.uniform(0.6, 1.0), 0))
                u = p + d * 0.25 + Vector((0, 0, g.uniform(0.18, 0.32)))
                n.boru([p, (p + u) / 2 + Vector((0, 0, 0.04)), u], 0.01, "D1.3", 4)
                r = g.uniform(0.15, 0.22)
                n.torna([(0, -0.03), (r * 0.55, 0.0), (r, 0.015)], g.choice(Y1), 7, u, (g.uniform(-15, 15), g.uniform(-15, 15), 0), acik=True)
                n.torna([(r, 0.018), (r * 0.55, 0.008), (0, -0.018)], g.choice(Y2), 7, u, (g.uniform(-15, 15), g.uniform(-15, 15), 0), acik=True)
    for (x, y) in ((-0.6, 0.32), (0.25, 0.36), (0.95, 0.3), (-1.2, -0.3)):
        n.boru([(x, y, 0.08), (x, y, 0.26)], 0.01, "D1.3", 4)
        n.cicek((x, y, 0.25), 0.11, "D12.1", "D12.0", 5, (g.uniform(-25, 25), g.uniform(-25, 25), 0))
    n.bitir("Doga")


calistir()
