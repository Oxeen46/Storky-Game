# Storky · Baştan yapılan büyük yapılar (Oturum 37): Featherby deniz feneri ve Cradle Line fabrikasının dışı.
# Çalıştırma: blender -b --factory-startup -P BuyukYapilar.py -- [DenizFeneri01 FabrikaAnaBina01]
exec(open(r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\Kaynak\Blender\KaliteKiti.py", encoding="utf-8").read())


# ---------------------------------------------------------------- Ortak parçalar (yüz +Y'ye bakar)
def kemer(w, h, k=6):
    """Alt ortası (0, 0) olan kemerli açıklığın çevresi: XZ noktaları, sağ alttan saat yönünün tersine."""
    r = w / 2
    return [(r, 0)] + [(math.cos(math.pi * i / k) * r, h - r + math.sin(math.pi * i / k) * r) for i in range(k + 1)] + [(-r, 0)]


def levha(n, P, y, h):
    """XZ çokgeninden +Y'ye bakan tek yüz."""
    return n.ag([(a, y, b) for a, b in P], [tuple(reversed(range(len(P))))], h, kapali=False)


def kemer_cerceve(n, x, z, w, h, t, d, renk, y=0.0, k=6):
    """Kemerli pencere/kapı çerçevesi: önü ve iki yanı olan kalın halka (duvardan d kadar çıkar)."""
    I = [(x + a, z + b) for a, b in kemer(w, h, k)]
    D = [(x + a, z + b) for a, b in kemer(w + 2 * t, h + t, k)]
    m = len(I)
    P = [(a, y + d, b) for a, b in I] + [(a, y + d, b) for a, b in D] + [(a, y, b) for a, b in I] + [(a, y, b) for a, b in D]
    F = []
    for i in range(m - 1):
        j = i + 1
        F += [(m + i, i, j, m + j), (i, 2 * m + i, 2 * m + j, j), (3 * m + i, m + i, m + j, 3 * m + j)]
    n.ag(P, F, renk, kapali=False)


def kemerli_pencere(n, x, z, w, h, y=0.0, t=0.3, d=0.26, renk="D7.5", dik=1, yatay=2, k=6, esik=True, cita=None):
    """Çerçeve, tek parça cam ve kayıtlar. Cam duvarın 3 cm önünde, çerçevenin içinde gömük görünür."""
    kemer_cerceve(n, x, z, w, h, t, d, renk, y, k)
    levha(n, [(x + a, z + b) for a, b in kemer(w, h, k)], y + 0.03, "D11.13")
    c = cita or max(0.05, w * 0.03)                                       # çıtanın yarı kalınlığı
    for i in range(dik):
        xx = x - w / 2 + w * (i + 1) / (dik + 1)
        u = h - w / 2 + math.sqrt(max(0, (w / 2) ** 2 - (xx - x) ** 2))
        n.kutu((xx, y + 0.07, z + u / 2), (c * 2, 0.1, u), renk, alt=False)
    for i in range(yatay):
        n.kutu((x, y + 0.065, z + (h - w / 2) * (i + 1) / yatay), (w, 0.08, c * 2), renk)
    if esik:
        n.kutu((x, y + d * 0.75, z - 0.09), (w + 2 * t + 0.25, d * 1.5, 0.18), renk)


def leylek_armasi(n, x, y, z, r):
    """Fabrikanın arması: mavi yuvarlak zemin, pirinç çember, bohça taşıyan uçan leylek. Katlar arasında en az 3 cm."""
    with n.yer((x, y, z), (-90, 0, 0), (r, r, 1)):                       # yerel XY = arma düzlemi, +Z = dışarı
        with n.yer((0, 0, 0), (0, 0, 0)):
            n.torna([(1.12, 0.0), (1.12, 0.2), (0.98, 0.24), (0.98, 0.1), (0, 0.1)], ["D11.9", "D11.10", "D11.9", "D9.2"], 20, acik=True)

        def p(P, h, a, b):                                               # katman: a..b yüksekliği
            n.prizma([(-u, -v) for u, v in P], b - a, h, c=(0, 0, (a + b) / 2))
        # P: x sağa, y yukarı (arma karşıdan görüldüğü gibi)
        p([(-0.34, -0.02), (-0.16, -0.14), (0.1, -0.13), (0.27, 0.0), (0.24, 0.12), (0.02, 0.13), (-0.2, 0.09)], "D7.5", 0.1, 0.17)
        p([(0.2, 0.0), (0.3, -0.01), (0.55, 0.14), (0.52, 0.22), (0.18, 0.13)], "D7.5", 0.1, 0.16)
        p([(0.52 + math.cos(a) * 0.085, 0.19 + math.sin(a) * 0.075) for a in [math.pi / 4 * i for i in range(8)]], "D7.5", 0.1, 0.19)
        p([(0.585, 0.155), (0.86, 0.1), (0.59, 0.225)], "D13.1", 0.1, 0.16)
        # kanat: beyaz iç, siyah uç tüyleri
        p([(0.1, 0.06), (-0.16, 0.05), (-0.32, 0.34), (-0.2, 0.44), (-0.02, 0.4)], "D7.5", 0.12, 0.2)
        p([(-0.2, 0.44), (-0.32, 0.34), (-0.56, 0.52), (-0.42, 0.56), (-0.44, 0.7), (-0.28, 0.62), (-0.24, 0.76), (-0.12, 0.62), (-0.02, 0.4)], "D13.8", 0.1, 0.185)
        p([(-0.32, -0.03), (-0.5, -0.1), (-0.52, -0.02), (-0.34, 0.04)], "D13.8", 0.1, 0.165)
        for dy in (0.0, 0.055):
            p([(-0.18, -0.1 + dy), (-0.72, -0.2 + dy), (-0.72, -0.225 + dy), (-0.16, -0.13 + dy)], "D13.1", 0.1, 0.145)
        # gagadan sarkan bohça
        p([(0.77, 0.12), (0.8, 0.12), (0.72, -0.16), (0.69, -0.16)], "D12.0", 0.1, 0.14)
        p([(0.62, -0.14), (0.705, -0.2), (0.79, -0.13), (0.74, -0.24), (0.67, -0.24)], "D12.0", 0.1, 0.18)
        p([(0.7 + math.cos(a) * 0.15, -0.36 + math.sin(a) * 0.14) for a in [math.pi / 5 * i for i in range(10)]], "D12.0", 0.1, 0.17)


# ---------------------------------------------------------------- Deniz feneri
@model
def DenizFeneri01():
    """Featherby feneri: taş teraslı, on altı yüzlü, incelerek yükselen kırmızı beyaz kule; konsollu balkon, açık
    fener odasında yanan mercek, kırmızı kubbe ve leylek rüzgâr gülü. ~20 m."""
    n = Nesne("DenizFeneri01", 37)
    K, Z0, Z1 = 16, 1.5, 12.7
    ap = math.cos(math.pi / K)                                           # yüz ortasının merkeze oranı

    def r(z):
        t = min(1, max(0, (z - Z0) / (Z1 - Z0)))
        return 1.72 + 1.0 * (1 - t) ** 1.8

    # kayalık ve taş teras
    for a, u, b, s in ((35, 3.5, (2.6, 2.0, 1.5), 3), (100, 0, None, 0), (150, 3.6, (2.4, 2.2, 1.2), 5), (205, 3.5, (2.9, 2.0, 1.7), 8),
                       (255, 3.7, (2.2, 1.8, 1.0), 11), (310, 3.5, (2.7, 2.2, 1.5), 14), (0, 3.7, (2.0, 1.7, 0.95), 17)):
        if b:
            c = (math.cos(math.radians(a)) * u, math.sin(math.radians(a)) * u, -0.9)
            n.kaya(c, (b[0], b[1], b[2] + 0.9), ["D6.1", "D6.2", "D6.3", "D6.4"], tohum=s, kes=6, bol=2, don=(0, 0, a))
    n.torna([(3.62, -1.0), (3.55, 1.2), (3.72, 1.2), (3.72, 1.5), (3.4, 1.5), (0, 1.5)], ["D6.3", "D6.9", "D6.10", "D6.10", "D6.9"], K, faz=0.5, acik=True)
    g = random.Random(4)
    for i in range(K):                                                   # duvarda dağınık iri taşlar
        with n.yer((0, 0, 0), (0, 0, 360 * i / K)):
            if i in (15, 0, 1): continue
            for z in (0.2, 0.55, 0.9):
                if g.random() < 0.6:
                    n.tas(g.uniform(-0.3, 0.3), 3.56 * ap, z, g.uniform(0.45, 0.75), 0.28, 0.05, ["D6.2", "D6.4", "D6.5"], 0.04)
    # merdiven
    # basamak 11,5 cm, genişliği 25 cm, eğim ~25 derece: kuş boyu merdiven standardı (Safa, Oturum 39)
    B, YB, YS = 1.5 / 13, 0.25, 3.55
    for i in range(13):
        ust = 1.5 - B * i
        n.kutu((0, YS + YB * i, (ust - 1.0) / 2), (1.7, YB + 0.02, ust + 1.0), ("D6.9", "D6.10")[i % 2], alt=False)
    yson = YS + YB * 13
    for s in (-1, 1):
        n.ag([(s * 0.85, 3.4, -1), (s * 1.1, 3.4, -1), (s * 1.1, yson, -1), (s * 0.85, yson, -1),
              (s * 0.85, 3.4, 1.66), (s * 1.1, 3.4, 1.66), (s * 1.1, yson, 0.14), (s * 0.85, yson, 0.14)],
             [(0, 1, 2, 3), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)], "D6.10")
        n.torna([(0.17, -0.6), (0.17, 0.34), (0.2, 0.38), (0.12, 0.52), (0, 0.56)], "D7.5", 8, (s * 0.975, yson - 0.1, 0), acik=True)
    # teras kenarı: beyaz babalar ve halat
    aci = sorted((a + 360) % 360 for a in (57, 28, 0, -30, -60, -90, -120, -150, 180, 152, 123))
    pts = [Vector((math.cos(math.radians(a)) * 3.45, math.sin(math.radians(a)) * 3.45, 0)) for a in aci]
    for p in pts:
        n.torna([(0.09, 1.5), (0.07, 2.05), (0.11, 2.1), (0, 2.2)], "D7.5", 6, (p.x, p.y, 0), acik=True)
    for i, p in enumerate(pts):                                          # merdiven ağzı (57°-123°) açık kalır
        q = pts[(i + 1) % len(pts)]
        if {aci[i], aci[(i + 1) % len(pts)]} == {57, 123}: continue
        n.boru([p + Vector((0, 0, 1.98)), (p + q) / 2 + Vector((0, 0, 1.8)), q + Vector((0, 0, 1.98))], 0.03, "D5.8", 4, kapak=False)

    # gövde: taş etek, beş geniş şerit
    n.torna([(r(1.5) + 0.2, 1.5), (r(1.5) + 0.2, 1.85), (r(2.0) + 0.02, 2.0)], ["D6.10", "D6.9"], K, faz=0.5, acik=True)
    sinir = [1.9, 4.1, 6.3, 8.5, 10.6, 12.7]
    prof, renk = [], []
    for i in range(5):
        zs = [sinir[i], (sinir[i] + sinir[i + 1]) / 2]
        for z in zs:
            prof.append((r(z), z)); renk.append(("D7.5", "D13.0")[i % 2])
    prof.append((r(12.7), 12.7))
    n.torna(prof, renk, K, faz=0.5, acik=True)

    def duvar(z):                                                        # çizilen duvarın yarıçapı (halkalar arası düz)
        for (r0, z0), (r1, z1) in zip(prof, prof[1:]):
            if z <= z1:
                return r0 + (r1 - r0) * (z - z0) / (z1 - z0)
        return prof[-1][0]

    def yuzde(aci_, z, boy=0.95):                                        # kule yüzüne yaslanan yer: yerel +Y dışarı
        r0, r1 = duvar(z), duvar(z + boy)
        e = math.degrees(math.atan2((r0 - r1) * ap, boy))
        return n.yer((-math.sin(math.radians(aci_)) * r0 * ap, math.cos(math.radians(aci_)) * r0 * ap, z), (e, 0, aci_))
    # pencereler: merdiveni izleyerek döner
    for a, z in ((0, 5.1), (90, 5.7), (180, 7.0), (270, 8.3), (0, 9.2), (90, 10.0), (180, 10.9)):
        with yuzde(a, z):
            kemerli_pencere(n, 0, 0, 0.44, 0.92, 0.02, t=0.09, d=0.13, renk="D9.2", dik=1, yatay=1, k=4)
    # giriş: beşik çatılı taş portal, kemerli mavi kapı
    yk = r(1.5) * ap
    n.kutu((0, yk + 0.12, 1.5 + 0.98), (1.5, 0.85, 1.96), "D7.4", alt=False)
    n.prizma([(-0.92, 3.4), (0.92, 3.4), (0, 4.02)], 1.12, "D7.4", eksen='y', c=(0, yk + 0.12, 0))
    for s in (-1, 1):                                                    # portal çatısı
        u = Vector((0.98, 0, -0.66)).normalized()
        n.ag([(0, yk - 0.45, 4.2), (0, yk + 0.78, 4.2), (s * 1.02, yk + 0.78, 3.51), (s * 1.02, yk - 0.45, 3.51),
              (0, yk - 0.45, 4.06), (0, yk + 0.78, 4.06), (s * 1.02, yk + 0.78, 3.37), (s * 1.02, yk - 0.45, 3.37)],
             [(0, 1, 2, 3), (4, 5, 6, 7), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7), (0, 1, 5, 4)], "D8.2")
    yf = yk + 0.545
    kemer_cerceve(n, 0, 1.5, 0.78, 1.5, 0.14, 0.1, "D6.10", yf)
    levha(n, [(a, 1.5 + b) for a, b in kemer(0.78, 1.5)], yf + 0.03, "D9.1")
    n.kutu((0, yf + 0.05, 2.1), (0.035, 0.03, 1.2), "D9.0")
    for z in (1.85, 2.45):
        n.kutu((0, yf + 0.05, z), (0.7, 0.035, 0.06), "D11.2")
    n.kure((0.2, yf + 0.065, 2.15), 0.05, "D11.10", 1)
    n.kutu((0, yf + 0.14, 3.22), (0.05, 0.3, 0.05), "D11.1")             # kapı feneri
    n.torna([(0.05, 2.9), (0.1, 2.95), (0.12, 3.12), (0.02, 3.22)], ["D11.1", "D14.2", "D11.1"], 6, (0, yf + 0.26, 0))
    # cankurtaran simidi
    with n.yer((0.74, yf - 0.24, 2.6), (0, 0, -90)):
        n.torna([(0.17, 0.0), (0.24, 0.05), (0.24, 0.1), (0.17, 0.14), (0.11, 0.1), (0.11, 0.05), (0.17, 0.0)], "D13.0", 12, (0, 0.0, 0), (-90, 0, 0), acik=True)

    # balkon: konsollar, döşeme, korkuluk
    n.torna([(1.72, 12.7), (1.86, 12.78), (1.86, 12.95), (1.74, 13.0), (1.74, 13.35)], ["D6.10", "D6.10", "D6.10", "D7.5"], K, faz=0.5, acik=True)
    for i in range(K):
        with n.yer((0, 0, 0), (0, 0, 360 * i / K)):
            n.ag([(-0.09, 1.68, 12.9), (0.09, 1.68, 12.9), (-0.09, 1.68, 13.4), (0.09, 1.68, 13.4), (-0.09, 2.5, 13.4), (0.09, 2.5, 13.4), (-0.09, 2.5, 13.25), (0.09, 2.5, 13.25)],
                 [(0, 1, 7, 6), (6, 7, 5, 4), (0, 6, 4, 2), (1, 3, 5, 7)], "D6.10")
    n.torna([(1.6, 13.38), (2.72, 13.38), (2.78, 13.44), (2.78, 13.58), (0, 13.58)], ["D6.9", "D6.10", "D6.10", "D6.9"], K, faz=0.5, acik=True)
    for i in range(K):
        a = 2 * math.pi * (i + 0.5) / K
        n.silindir((math.cos(a) * 2.62, math.sin(a) * 2.62, 13.58), (math.cos(a) * 2.62, math.sin(a) * 2.62, 14.5), 0.035, "D11.1", 4)
    for z, q in ((14.5, 0.05), (14.05, 0.025)):
        n.boru([(math.cos(2 * math.pi * (i + 0.5) / K) * 2.62, math.sin(2 * math.pi * (i + 0.5) / K) * 2.62, z) for i in range(K)], q, "D11.1", 4, kapali=True)
    # nöbet odası
    n.torna([(1.5, 13.58), (1.42, 13.7), (1.42, 14.75), (1.62, 14.85), (1.62, 15.0), (0, 15.0)], ["D6.10", "D13.0", "D7.5", "D7.5", "D11.1"], 12, faz=0.5, acik=True)
    y12 = 1.42 * math.cos(math.pi / 12)
    n.kutu((0, y12 + 0.03, 13.58 + 0.52), (0.62, 0.1, 1.04), "D7.5", alt=False)
    n.kutu((0, y12 + 0.06, 13.58 + 0.47), (0.46, 0.1, 0.92), "D9.1", alt=False)
    # fener odası: açık direkler, yanan mercek
    for i in range(8):
        a = 2 * math.pi * (i + 0.5) / 8
        n.silindir((math.cos(a) * 1.36, math.sin(a) * 1.36, 15.0), (math.cos(a) * 1.36, math.sin(a) * 1.36, 17.0), 0.055, "D11.1", 5, kapak=(False, False))
    for z in (15.62, 16.3):
        n.boru([(math.cos(2 * math.pi * (i + 0.5) / 8) * 1.36, math.sin(2 * math.pi * (i + 0.5) / 8) * 1.36, z) for i in range(8)], 0.03, "D11.1", 4, kapali=True)
    n.torna([(0.5, 15.0), (0.5, 15.15), (0.34, 15.2), (0.34, 15.3), (0.62, 15.35), (0.74, 15.7), (0.8, 15.74), (0.86, 15.95), (0.8, 16.16), (0.74, 16.2), (0.62, 16.55), (0.3, 16.7), (0.3, 17.0)],
            ["D11.9", "D11.9", "D11.9", "D11.10", "D14.2", "D11.10", "D14.1", "D14.1", "D11.10", "D14.2", "D11.10", "D11.9"], 10, acik=True)
    # kubbe ve rüzgâr gülü
    n.torna([(0, 16.98), (1.5, 16.98), (1.74, 17.05), (1.76, 17.18), (1.6, 17.42), (1.3, 17.8), (0.86, 18.16), (0.42, 18.4), (0.24, 18.62), (0.3, 18.74), (0.22, 18.9), (0, 18.95)],
            ["D11.1", "D7.5", "D7.5", "D8.2", "D8.2", "D8.3", "D8.3", "D8.2", "D11.10", "D11.10", "D11.10"], K, faz=0.5, acik=True)
    n.silindir((0, 0, 18.9), (0, 0, 20.15), 0.035, "D11.1", 5)
    n.kure((0, 0, 19.2), 0.1, "D11.10", 1)
    n.boru([(-0.75, 0, 19.55), (0.75, 0, 19.55)], 0.025, "D11.1", 4)
    n.prizma([(0.75, 19.42), (1.0, 19.55), (0.75, 19.68)], 0.05, "D11.1", eksen='y')
    n.prizma([(-0.75, 19.45), (-1.0, 19.4), (-0.92, 19.55), (-1.0, 19.7), (-0.75, 19.65)], 0.05, "D11.1", eksen='y')
    n.prizma([(-0.45, 20.12), (-0.15, 19.98), (0.18, 20.0), (0.3, 20.12), (0.42, 20.3), (0.78, 20.27), (0.45, 20.4), (0.34, 20.36), (0.2, 20.2), (-0.1, 20.25)], 0.06, "D11.10", eksen='y')
    n.bitir("Yapilar", [((0.75, 1, 0.35), 1.05), ((-1, -0.7, 0.55), 1.05), ((0.12, 1, 0.12), 1.0)], True)


# ---------------------------------------------------------------- Kalkış kulesi
@model
def KalkisKulesi01():
    """Launch Tower: taş kaideli, sekiz yüzlü, kırmızı beyaz şeritli kule; tepede çepeçevre ahşap kalkış platformu,
    +Y yönünde kalkış rampası. Kapı ve pencereler yüzlerin tam ortasında, üst üste sıralıdır. Kuş boyu. Bayrak ayrı
    modeldir (BayrakDirek02), platformun arka kenarına dünya planından konur. Platform üstü z = 15,4 m."""
    n = Nesne("KalkisKulesi01", 39)
    K = 8
    ap = math.cos(math.pi / K)
    Z0, Z1, PZ = 0.9, 13.2, 15.4

    def r(z):
        t = min(1, max(0, (z - Z0) / (Z1 - Z0)))
        return 2.05 + 0.85 * (1 - t) ** 1.5

    # kaide: iki kademeli taş, önde alçak basamaklar
    n.torna([(4.0, -1.2), (3.95, 0.42), (4.05, 0.45), (4.05, 0.55), (3.55, 0.55)], ["D6.3", "D6.9", "D6.10", "D6.9"], K, faz=0.5, acik=True)
    n.torna([(3.45, 0.5), (3.4, 0.8), (3.5, 0.82), (3.5, 0.92), (0, 0.92)], ["D6.4", "D6.9", "D6.10", "D6.9"], K, faz=0.5, acik=True)
    g = random.Random(6)
    for i in range(K):
        with n.yer((0, 0, 0), (0, 0, 360 * i / K)):
            if i == 0: continue
            for x in (-1.0, -0.35, 0.4, 1.05):
                if g.random() < 0.65:
                    n.tas(x + g.uniform(-0.1, 0.1), 3.96 * ap, g.uniform(0.02, 0.2), g.uniform(0.4, 0.6), 0.22, 0.05, ["D6.2", "D6.4", "D6.5"], 0.04)
    B, YB, YS = 0.92 / 8, 0.25, 3.5 * ap
    for i in range(8):
        ust = 0.92 - B * (i + 1) + B
        n.kutu((0, YS + YB * (i + 0.5), (ust - 1.2) / 2), (1.9, YB + 0.02, ust + 1.2), ("D6.9", "D6.10")[i % 2], alt=False)
    yson = YS + YB * 8
    for s in (-1, 1):
        n.ag([(s * 0.95, YS - 0.1, -1.2), (s * 1.2, YS - 0.1, -1.2), (s * 1.2, yson, -1.2), (s * 0.95, yson, -1.2),
              (s * 0.95, YS - 0.1, 1.08), (s * 1.2, YS - 0.1, 1.08), (s * 1.2, yson, 0.2), (s * 0.95, yson, 0.2)],
             [(0, 1, 2, 3), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)], "D6.10")

    # gövde: yedi şerit, beyazla başlar beyazla biter
    n.torna([(r(0.9) + 0.18, 0.9), (r(0.9) + 0.18, 1.2), (r(1.3) + 0.02, 1.32)], ["D6.10", "D6.9"], K, faz=0.5, acik=True)
    sinir = [1.2, 3.75, 5.0, 6.9, 8.15, 10.05, 11.3, 13.2]
    prof, renk = [], []
    for i in range(7):
        for z in ([sinir[i], (sinir[i] + sinir[i + 1]) / 2] if i % 2 == 0 else [sinir[i]]):
            prof.append((r(z), z)); renk.append(("D7.5", "D13.0")[i % 2])
    prof.append((r(13.2), 13.2))
    n.torna(prof, renk, K, faz=0.5, acik=True)

    def duvar(z):
        for (r0, z0), (r1, z1) in zip(prof, prof[1:]):
            if z <= z1:
                return r0 + (r1 - r0) * (z - z0) / (z1 - z0)
        return prof[-1][0]

    def yuzde(a, z, boy):
        r0, r1 = duvar(z), duvar(z + boy)
        e = math.degrees(math.atan2((r0 - r1) * ap, boy))
        return n.yer((-math.sin(math.radians(a)) * r0 * ap, math.cos(math.radians(a)) * r0 * ap, z), (e, 0, a))
    # pencereler yalnız beyaz şeritlerde, dört ana yüzde aynı hizada; önde altta kapı var
    for a in (0, 90, 180, 270):
        for z in (5.35, 8.5, 11.65):
            if a == 0 and z == 5.35: z = 5.4
            with yuzde(a, z, 1.3):
                kemerli_pencere(n, 0, 0, 0.95, 1.38, 0.02, t=0.09, d=0.12, renk="D9.2", dik=1, yatay=1, k=6, cita=0.025)
    for a in (90, 180, 270):
        with yuzde(a, 1.95, 1.3):
            kemerli_pencere(n, 0, 0, 0.95, 1.38, 0.02, t=0.09, d=0.12, renk="D9.2", dik=1, yatay=1, k=6, cita=0.025)

    # giriş: taş portal, beşik çatı, kemerli mavi çift kanat kapı
    yk = r(0.92) * ap
    n.kutu((0, yk + 0.05, 0.92 + 1.02), (1.62, 0.9, 2.04), "D7.4", alt=False)
    n.prizma([(-0.98, 2.92), (0.98, 2.92), (0, 3.5)], 1.12, "D7.4", eksen='y', c=(0, yk + 0.05, 0))
    for s in (-1, 1):
        n.ag([(0, yk - 0.55, 3.7), (0, yk + 0.75, 3.7), (s * 1.12, yk + 0.75, 3.02), (s * 1.12, yk - 0.55, 3.02),
              (0, yk - 0.55, 3.56), (0, yk + 0.75, 3.56), (s * 1.12, yk + 0.75, 2.88), (s * 1.12, yk - 0.55, 2.88)],
             [(0, 1, 2, 3), (4, 5, 6, 7), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7), (0, 1, 5, 4)], "D8.2")
    yf = yk + 0.5
    kemer_cerceve(n, 0, 0.92, 0.9, 1.6, 0.14, 0.1, "D6.10", yf)
    levha(n, [(a, 0.92 + b) for a, b in kemer(0.9, 1.6)], yf + 0.03, "D9.1")
    n.kutu((0, yf + 0.05, 1.6), (0.035, 0.03, 1.32), "D9.0")
    for z in (1.25, 1.95):
        n.kutu((0, yf + 0.05, z), (0.8, 0.035, 0.06), "D11.2")
    for s in (-1, 1):
        n.kure((s * 0.1, yf + 0.07, 1.6), 0.045, "D11.10", 1)
        n.kutu((s * 0.66, yf + 0.1, 2.35), (0.05, 0.22, 0.05), "D11.1")  # kapı fenerleri
        n.torna([(0.05, 2.02), (0.1, 2.07), (0.12, 2.24), (0.02, 2.34)], ["D11.1", "D14.2", "D11.1"], 6, (s * 0.66, yf + 0.2, 0))
    with n.yer((0, yk + 0.63, 3.13), (0, 0, 0)):                         # alınlıkta pirinç kanat arması
        n.kure((0, 0, 0), 0.1, "D11.10", 1, (1, 0.5, 1))
        for s in (-1, 1):
            n.prizma([(s * 0.06, -0.05), (s * 0.42, 0.1), (s * 0.3, -0.04), (s * 0.06, 0.07)][::s], 0.05, "D11.10", eksen='y')

    # boyun ve taş silme
    n.torna([(r(13.2), 13.2), (r(13.2) + 0.2, 13.28), (r(13.2) + 0.2, 13.46), (r(13.2) - 0.05, 13.52), (r(13.2) - 0.05, 14.95)], ["D6.10", "D6.10", "D6.10", "D9.10"], K, faz=0.5, acik=True)
    # eliböğründeler ve platform
    PR = 5.2
    for i in range(K):
        with n.yer((0, 0, 0), (0, 0, 360 * (i + 0.5) / K)):
            n.boru([(0, 1.95, 13.5), (0, 3.2, 14.35), (0, 4.75, 14.95)], 1.0, "D3.2", kesit=[(-0.11, -0.13), (0.11, -0.13), (0.11, 0.13), (-0.11, 0.13)], yukari=(0, 0, 1))
            n.kutu((0, 3.35, 14.98), (0.2, 3.4, 0.2), "D3.3")
    n.torna([(1.6, 15.05), (PR, 15.05), (PR + 0.06, 15.1), (PR + 0.06, 15.36), (PR - 0.02, 15.4)], ["D3.2", "D3.3", "D3.3", "D3.4"], K, faz=0.5, acik=True)
    # döşeme tahtaları (x boyunca), sekizgene kırpılır
    ap5 = PR * ap
    m = 17
    for i in range(m):
        y0, y1 = -ap5 + 2 * ap5 * i / m, -ap5 + 2 * ap5 * (i + 1) / m
        def yarim(y):
            return min(ap5, ap5 * math.sqrt(2) - abs(y))
        a0, a1 = yarim(y0), yarim(y1)
        n.ag([(-a0, y0 + 0.015, 15.4), (a0, y0 + 0.015, 15.4), (a1, y1 - 0.015, 15.4), (-a1, y1 - 0.015, 15.4)], [(0, 1, 2, 3)], ("D3.4", "D3.5", "D3.9")[i * 7 % 3], kapali=False)
    n.torna([(PR - 0.02, 15.385), (0, 15.385)], "D3.2", K, faz=0.5, acik=True)
    # kalkış hedefi: beyaz halka ve ortada ok
    n.halka(1.55, 1.8, 15.39, 15.41, "D7.5", 24)
    n.ag([(-0.7, -0.45, 15.412), (0, 0.15, 15.412), (0.7, -0.45, 15.412), (0.7, 0.05, 15.412), (0, 0.75, 15.412), (-0.7, 0.05, 15.412)], [(0, 1, 4, 5), (1, 2, 3, 4)], "D13.0", kapali=False)
    # kalkış rampası: önde, hafif yukarı
    yr = ap5 - 0.02
    n.ag([(-0.85, yr, 15.22), (0.85, yr, 15.22), (0.7, yr + 2.2, 15.52), (-0.7, yr + 2.2, 15.52),
          (-0.85, yr, 15.4), (0.85, yr, 15.4), (0.7, yr + 2.2, 15.68), (-0.7, yr + 2.2, 15.68)],
         [(3, 2, 1, 0), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)], "D3.9")
    n.ag([(-0.68, yr + 1.95, 15.66), (0.68, yr + 1.95, 15.66), (0.67, yr + 2.15, 15.69), (-0.67, yr + 2.15, 15.69)], [(0, 1, 2, 3)], "D13.0", kapali=False)
    n.boru([(0, yr - 0.6, 14.5), (0, yr + 1.6, 15.48)], 1.0, "D3.2", kesit=[(-0.09, -0.09), (0.09, -0.09), (0.09, 0.09), (-0.09, 0.09)], yukari=(0, 0, 1))
    # korkuluk: önde rampa ağzı açık
    KR = PR - 0.18
    kose = [Vector((math.cos(2 * math.pi * (i + 0.5) / K) * KR, math.sin(2 * math.pi * (i + 0.5) / K) * KR, 0)) for i in range(K)]
    for i in range(K):
        a, b = kose[i], kose[(i + 1) % K]
        on = (a + b).y / 2 > KR * 0.9
        parcalar = [(a, b)] if not on else [(a, a + (b - a) * 0.26), (b, b + (a - b) * 0.26)]
        for p, q in parcalar:
            adet = 4 if not on else 1
            for j in range(adet + 1):
                if j == adet and not on: continue
                k = p + (q - p) * j / adet
                n.kutu((k.x, k.y, 15.4 + 0.42), (0.1, 0.1, 0.84), ("D7.5" if j == 0 or on else "D3.3"), alt=False)
                if j == 0 or on: n.kure((k.x, k.y, 15.4 + 0.9), 0.085, "D13.0", 1)
            for zz, rr in ((0.76, 0.045), (0.42, 0.03)):
                n.boru([p + Vector((0, 0, 15.4 + zz)), q + Vector((0, 0, 15.4 + zz))], rr, "D3.4", 4)
    # bayrak direğinin oturduğu taş yuva (arka kenar)
    n.torna([(0.34, 15.4), (0.34, 15.62), (0.26, 15.7), (0, 15.7)], ["D6.9", "D6.10", "D6.9"], 8, (0, -ap5 + 0.75, 0), acik=True)
    n.bitir("Yapilar", [((0.75, 1, 0.3), 1.05), ((-1, -0.7, 0.45), 1.05), ((0.05, 1, 0.75), 1.0)], True)


# ---------------------------------------------------------------- Fabrika dışı
@model
def FabrikaAnaBina01():
    """Cradle Line Hall: tuğla gövde, ayaklar arasında kemerli büyük pencereler, camlı testere dişi çatı, iki baca.
    Kapı yerde (z=0), leylek boyuna göre; üstünde leylekli arma. Dış ölçü eskisiyle aynı: 84 x 38 m."""
    n = Nesne("FabrikaAnaBina01", 38)
    X, Y, H = 42.0, 19.0, 12.4
    TUGLA, KOYU, TAS, BEYAZ, CATI = "D8.8", "D8.7", "D6.10", "D7.5", "D6.12"
    n.kutu((0, 0, (H - 1) / 2), (2 * X, 2 * Y, H + 1), TUGLA, alt=False)

    def cephe(i):                                                        # 0: ön +Y, 1: -X, 2: arka, 3: +X; yerel y=0 duvar yüzü
        a = 90 * i
        d = Y if i % 2 == 0 else X
        return n.yer((-math.sin(math.radians(a)) * d, math.cos(math.radians(a)) * d, 0), (0, 0, a))

    # duvar ayakları, pencereler
    for i in range(4):
        L = X if i % 2 == 0 else Y
        adim = 7.0 if i % 2 == 0 else 6.2
        sayi = 5 if i % 2 == 0 else 2
        with cephe(i):
            for k in range(-sayi, sayi + 2):                             # ayaklar pencerelerin arasında
                x = (k - 0.5) * adim
                n.kutu((x, 0.2, (H - 1) / 2), (0.9, 0.4, H + 1), KOYU, alt=False)
            for s in (-1, 1):                                            # köşe ayakları
                n.kutu((s * (L - 0.45), 0.2, (H - 1) / 2), (0.9 + (0.8 if i % 2 == 0 else 0), 0.4, H + 1), KOYU, alt=False)
            for k in range(-sayi, sayi + 1):
                if i == 0 and k == 0: continue
                kemerli_pencere(n, k * adim, 3.1, 3.4, 6.6, 0.0, t=0.34, d=0.3, renk=BEYAZ, dik=2, yatay=3)
                n.kutu((k * adim, 0.36, 10.08), (0.5, 0.2, 0.75), TAS)   # kilit taşı
    # kuşaklar: temel (kapıda kesik), alt kuşak, saçak kornişi
    for x0, x1 in ((-X - 0.55, -2.9), (2.9, X + 0.55)):
        n.kutu(((x0 + x1) / 2, Y - 0.5, -0.1), (x1 - x0, 2.1, 1.4), "D6.9", alt=False)
    n.kutu((0, -Y + 0.5, -0.1), (2 * X + 1.1, 2.1, 1.4), "D6.9", alt=False)
    for s in (-1, 1):
        n.kutu((s * (X - 0.5), 0, -0.1), (2.1, 2 * Y - 1.0, 1.4), "D6.9", alt=False)
    n.kutu((0, 0, H - 0.75), (2 * X + 0.98, 2 * Y + 0.98, 0.4), BEYAZ)
    n.kutu((0, 0, H + 0.1), (2 * X + 1.3, 2 * Y + 1.3, 0.5), TAS)

    # testere dişi çatı: camlı dik yüz +X'e bakar
    ZA, ZT, ADET = H + 0.35, 17.6, 6
    G = 2 * X / ADET
    for b in range(ADET):
        x1 = X - G * b - 0.1
        x0 = X - G * (b + 1) + 0.1
        yy = Y - 0.25
        for s in (-1, 1):                                                # tuğla alınlık
            P = [(x1, s * yy, ZA), (x1, s * yy, ZT), (x0, s * yy, ZA)]
            n.ag(P, [(0, 1, 2) if s < 0 else (0, 2, 1)], TUGLA, kapali=False)
        # kiremitsiz metal çatı levhası ve dikiş çıtaları
        d = Vector((x0 - x1, 0, ZA - ZT)); nn = Vector((-d.z, 0, d.x)); nn = (nn if nn.z > 0 else -nn).normalized()
        a, c = Vector((x1 + 0.35, 0, ZT + 0.12)), Vector((x0 - 0.05, 0, ZA + 0.02))
        W = Vector((0, Y + 0.35, 0))
        U = [a - W + nn * 0.2, a + W + nn * 0.2, c + W + nn * 0.2, c - W + nn * 0.2]
        n.ag([tuple(p) for p in U] + [tuple(p - nn * 0.25) for p in U], [(0, 1, 2, 3), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)], CATI)
        for k in range(7):
            y = -Y + 2 * Y * k / 6
            m0, m1 = a + nn * 0.24, c + nn * 0.24
            n.boru([(m0.x, y, m0.z), (m1.x, y, m1.z)], 1.0, "D6.11", kesit=[(-0.09, -0.06), (0.09, -0.06), (0.09, 0.06), (-0.09, 0.06)], kapak=True)
        # cam yüz: arkası düz duvar, 11 bölme, her bölmede tek cam
        with n.yer((x1, 0, 0), (0, 0, -90)):
            zc0, zc1 = ZA + 0.55, ZT - 0.35
            levha(n, [(yy, ZA), (yy, ZT), (-yy, ZT), (-yy, ZA)], 0.0, KOYU)
            n.kutu((0, 0.12, (ZA + zc0) / 2), (2 * yy, 0.24, zc0 - ZA), BEYAZ)
            n.kutu((0, 0.12, (ZT + zc1) / 2), (2 * yy, 0.24, ZT - zc1), BEYAZ)
            m = 11
            for k in range(m + 1):
                n.kutu((-yy + 2 * yy * k / m, 0.11, (zc0 + zc1) / 2), (0.22, 0.22, zc1 - zc0), BEYAZ)
            for k in range(m):
                a0, a1 = -yy + 2 * yy * k / m + 0.11, -yy + 2 * yy * (k + 1) / m - 0.11
                levha(n, [(a1, zc0), (a1, zc1), (a0, zc1), (a0, zc0)], 0.05, "D11.13")
            n.kutu((0, 0.09, (zc0 + zc1) / 2), (2 * yy, 0.1, 0.12), BEYAZ)

    # giriş: taş portal, yere inen çift kanatlı kapı, arma
    with cephe(0):
        n.kutu((0, 0.35, 1.9), (5.4, 0.7, 5.8), TAS, alt=False)
        n.kutu((0, 0.45, 4.95), (6.0, 1.1, 0.34), BEYAZ)
        n.prizma([(-2.9, 5.12), (2.9, 5.12), (0, 6.0)], 0.8, TAS, eksen='y', c=(0, 0.4, 0))
        for s in (-1, 1):
            n.kutu((s * 2.2, 0.8, 2.3), (0.55, 0.26, 4.95), BEYAZ, alt=False)
        kemer_cerceve(n, 0, 0.02, 2.9, 3.75, 0.24, 0.22, BEYAZ, 0.7, 8)
        levha(n, [(a, 0.02 + b) for a, b in kemer(2.9, 3.75, 8)], 0.73, "D3.1")
        for s in (-1, 1):                                                # kanatlar: tahta aynalar ve küçük camlar
            n.kutu((s * 0.71, 0.77, 1.16), (1.3, 0.1, 2.24), "D3.3", alt=False)
            for z, b in ((0.55, 0.75),):
                n.kutu((s * 0.71, 0.84, z), (0.96, 0.06, b), "D3.2")
            kemer_y = 0.825
            levha(n, [(s * 0.71 + 0.46, 1.2), (s * 0.71 + 0.46, 2.02), (s * 0.71 - 0.46, 2.02), (s * 0.71 - 0.46, 1.2)], kemer_y, "D11.13")
            n.kutu((s * 0.71, 0.84, 1.61), (0.07, 0.05, 0.82), "D3.2")
            n.silindir((s * 0.14, 0.9, 0.95), (s * 0.14, 0.9, 1.4), 0.035, "D11.10", 6)
            for z in (1.0, 1.35):                                        # kolu kapıya bağlayan ayaklar
                n.kutu((s * 0.14, 0.855, z), (0.04, 0.09, 0.04), "D11.9")
            # kapı fenerleri
            n.kutu((s * 2.2, 1.1, 3.55), (0.08, 0.4, 0.08), "D11.1")
            n.torna([(0.1, 2.95), (0.2, 3.02), (0.24, 3.36), (0.05, 3.55)], ["D11.1", "D14.2", "D11.1"], 6, (s * 2.2, 1.24, 0))
        R0, zc = 1.3, 0.02 + 3.75 - 1.45
        for i in range(4):
            a0, a1 = math.pi * i / 4 + 0.05, math.pi * (i + 1) / 4 - 0.05
            am = (a0 + a1) / 2
            P = [(math.cos(q) * R0, zc + 0.08 + math.sin(q) * R0 * 0.93) for q in (a0, am, a1)] + [(math.cos(q) * 0.3, zc + 0.08 + math.sin(q) * 0.3) for q in (a1, a0)]
            n.prizma(P, 0.05, "D11.13", eksen='y', c=(0, 0.75, 0))
        n.kutu((0, 0.79, zc), (2.86, 0.14, 0.14), BEYAZ)
        leylek_armasi(n, 0, -0.03, 8.35, 1.75)
        n.kutu((0, 1.5, -0.45), (5.4, 1.7, 1.0), "D6.9", alt=False)      # eşik döşemesi: zeminle neredeyse sıfır
    # +X yanında bakır borular ve basınç göstergesi
    with cephe(3):
        for z, rr in ((11.0, 0.22), (10.4, 0.15)):
            n.boru([(-9 + (11 - z), 0.75, z), (15.6 + (z - 11), 0.75, z), (15.6 + (z - 11), 0.75, 1.0 + (11 - z))], rr, ("D11.7", "D11.6")[z < 11], 7)
        for x in (-8, -3, 3.1, 9.2, 14.2):
            n.kutu((x, 0.5, 10.7), (0.18, 0.7, 1.2), "D11.1")
        n.silindir((15.6, 0.4, 1.0), (15.6, 1.1, 1.0), 0.45, "D11.7", 8)
        n.torna([(0.72, 0), (0.72, 0.3), (0.6, 0.34), (0.6, 0.28), (0, 0.28)], ["D11.10", "D11.10", "D11.9", "D7.5"], 14, (15.6, 0.95, 5.4), (-90, 0, 0), acik=True)
        n.kutu((15.7, 1.245, 5.55), (0.06, 0.04, 0.55), "D13.0", don=(0, 35, 0))
    # bacalar
    for s in (-1, 1):
        c = (s * 37, -14, 0)
        n.torna([(1.75, 12.6), (1.75, 15.0), (1.55, 15.3), (1.2, 25.4), (1.45, 25.7), (1.45, 26.1), (1.25, 26.3), (1.25, 27.1), (1.45, 27.4), (1.0, 27.4), (0.95, 26.4), (0, 26.4)],
                [KOYU, TAS, KOYU, TAS, BEYAZ, TAS, KOYU, TAS, TAS, "D11.0", "D11.0"], 10, c, acik=True)
        for z in (18.3, 21.8):
            t = (z - 15.3) / 10.1
            q = 1.55 - 0.35 * t
            n.torna([(q, z - 0.02), (q + 0.1, z), (q + 0.1, z + 0.3), (q - 0.01, z + 0.32)], "D11.1", 10, c, acik=True)
    n.bitir("Yapilar", [((0.55, 1, 0.5), 1.0), ((-1, -0.75, 0.6), 1.0), ((0.1, 1, 0.08), 7.0, (0, 19, 5.2))], True)


if __name__ == "__main__":
    calistir()
