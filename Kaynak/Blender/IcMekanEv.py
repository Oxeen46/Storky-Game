# Storky · Storky'nin evi iç mekânı (Oturum 31): oda kabuğu ve kuş ölçeğinde eşyalar.
# Plan: Others/Storky-Others/IcMekanPlani.md (bölüm 4.1, 6 Aşama 2, 7 ölçüler).
#
# Çalıştırma (arka planda, canlı oturuma dokunmaz):
#   blender -b --factory-startup -P Kaynak/Blender/IcMekanEv.py -- [Ad1 Ad2 ...]
# Çıktı: Others/Storky-Others/Modeller/KararAlinmadi/2026-12-17/ (FBX + önizleme), .blend'ler _Blend/ içinde.
#
# Oda dış evin 1,2 katı (ana gövde; ek kule içeriye girmez). Model +Y'ye bakar: kapı önde (+Y),
# pivot zeminin ortası. Pencereler dışarıdakiyle aynı açılarda (merkezden, +X = 0°).
# Duvarlar ve çatı tek yüzlü, içe bakar; dışarıdan bakınca oda kesit gibi görünür (kamera hep içeride).

exec(open(r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\Kaynak\Blender\KaliteKiti.py", encoding="utf-8").read())

CIKTI = r"C:\Users\SafaMaras\Documents\Others\Storky-Others\Modeller\KararAlinmadi\2026-12-17"
TARIH = "2026-12-17"
BEGENDIM = r"C:\Users\SafaMaras\Documents\Others\Storky-Others\Modeller\Begendim"
KUS = 0.63                       # kuş ölçeği (MODEL_STANDARDI bölüm 3)


# ---------------------------------------------------------------- Oda ölçüleri
KENAR = 12                       # 12 köşeli yuvarlak gövde
YARICAP = 4.45                   # iç köşe yarıçapı (dış ~3,7 x 1,2)
DUVAR_KAL = 0.2
YUK = 2.7                        # zeminden saçağa
TEPE = 5.55                      # çatı içi tepesi
KAPI = (0.9, 1.7)                # genişlik, kemer tepesine kadar boy
KAPI_ACI = 90
PENCERE_ACILARI = (30, 150, 210, 270)
PENCERE_CAM = 0.77               # sekizgen camın boyu (karşılıklı kenarlar arası)
PENCERE_Z = 1.26                 # cam ortasının zeminden yüksekliği

APOTEM = YARICAP * math.cos(math.pi / KENAR)
YUZ_BOY = 2 * YARICAP * math.sin(math.pi / KENAR)


def koseler(r=YARICAP, z=0.0):
    """Köşeler 15° + 30° k açılarında; duvar yüzlerinin ortası 0°, 30°, 60°... açılarına düşer."""
    return [Vector((r * math.cos(math.radians(15 + 30 * k)), r * math.sin(math.radians(15 + 30 * k)), z))
            for k in range(KENAR)]


def cati_z(r):
    return YUK + (1 - r / YARICAP) * (TEPE - YUK)


# ---------------------------------------------------------------- Yardımcılar
def yuz(n, P, h, yon):
    """Tek yüz; normali yon tarafına bakar (yer dönüşümünden önceki yerel eksende)."""
    vs = [n.bm.verts.new(p) for p in P]
    f = n.bm.faces.new(vs)
    f.normal_update()
    if f.normal.dot(Vector(yon)) < 0:
        f.normal_flip()
    n.boya([f], h)
    return n._koy(vs, [f])


def yuz_yeri(aci, r=APOTEM):
    """Duvar yüzünün yerel çerçevesi: x duvar boyunca, +y odanın içine, z yukarı."""
    a = math.radians(aci)
    return (r * math.cos(a), r * math.sin(a), 0), (0, 0, aci + 90)


def serit_kes(P, x0, x1):
    """Dışbükey çokgeni (XY) x0 <= x <= x1 bandına kırpar."""
    def kirp(Q, k, ic):
        cik = []
        for i in range(len(Q)):
            a, b = Q[i], Q[(i + 1) % len(Q)]
            ia, ib = ic(a), ic(b)
            if ia:
                cik.append(a)
            if ia != ib:
                t = (k - a[0]) / (b[0] - a[0])
                cik.append((k, a[1] + (b[1] - a[1]) * t))
        return cik
    Q = kirp(P, x0, lambda p: p[0] >= x0)
    return kirp(Q, x1, lambda p: p[0] <= x1) if Q else []


def sekizgen(r, zc, faz=22.5):
    rc = r / math.cos(math.radians(22.5))
    return [(rc * math.cos(math.radians(faz + 45 * i)), zc + rc * math.sin(math.radians(faz + 45 * i))) for i in range(8)]


# ---------------------------------------------------------------- Oda parçaları
def sekizgen_pencere(n, x0, x1, renk):
    """Duvar yüzü (yerel XZ, içi +Y) ortasında sekizgen pencere: kasa, gömülü kenar, cam (ayrı parça)."""
    a = PENCERE_CAM / 2
    zc = PENCERE_Z
    n.duvar(x0, x1, 0, YUK, [(0, zc - a, 2 * a, 2 * a)], renk, derin=0.0, cam=None)
    S = sekizgen(a, zc)
    kose = [(a, zc + a), (-a, zc + a), (-a, zc - a), (a, zc - a)]
    for i, k in enumerate(kose):            # kare delikle sekizgen arasındaki köşe üçgenleri
        p, q = S[2 * i], S[2 * i + 1]
        yuz(n, [(k[0], 0, k[1]), (p[0], 0, p[1]), (q[0], 0, q[1])], renk, (0, 1, 0))
    d = DUVAR_KAL
    for i in range(8):                      # duvar kalınlığı boyunca dönen kenar
        p, q = S[i], S[(i + 1) % 8]
        m = ((p[0] + q[0]) / 2, (p[1] + q[1]) / 2 - zc)
        yuz(n, [(p[0], 0, p[1]), (q[0], 0, q[1]), (q[0], -d, q[1]), (p[0], -d, p[1])], "D7.1", (-m[0], 0, -m[1]))
    Sd = sekizgen(a + 0.09, zc)            # Ege yeşili kasa: içe 0,04 m çıkan sekizgen halka
    for i in range(8):
        p, q, P2, Q2 = S[i], S[(i + 1) % 8], Sd[i], Sd[(i + 1) % 8]
        m = ((p[0] + q[0]) / 2, (p[1] + q[1]) / 2 - zc)
        yuz(n, [(p[0], 0.04, p[1]), (q[0], 0.04, q[1]), (Q2[0], 0.04, Q2[1]), (P2[0], 0.04, P2[1])], "D9.7", (0, 1, 0))
        yuz(n, [(P2[0], 0, P2[1]), (Q2[0], 0, Q2[1]), (Q2[0], 0.04, Q2[1]), (P2[0], 0.04, P2[1])], "D9.7", (m[0], 0, m[1]))
        yuz(n, [(p[0], 0, p[1]), (q[0], 0, q[1]), (q[0], 0.04, q[1]), (p[0], 0.04, p[1])], "D9.6", (-m[0], 0, -m[1]))
    for i in (0, 2):                        # orta kayıtlar (artı biçiminde)
        b = (0.04, 0.03, 2 * a) if i == 0 else (2 * a, 0.03, 0.04)
        n.kutu((0, -0.12, zc), b, "D9.7")
    n.parca(n.ad + "_Pencere")              # cam ayrı parça: Unity'de pencere görüntüsü buna bağlanır
    yuz(n, [(x, -0.14, z) for x, z in S], "D11.13", (0, 1, 0))
    n.govde()


def kapi(n, x0, x1, renk):
    w, h = KAPI
    r = w / 2
    n.duvar(x0, x1, 0, YUK, [(0, 0, w, h, True)], renk, derin=0.16, cam="D3.2", pervaz="D3.1")
    for i, x in enumerate((-0.29, 0.0, 0.29)):          # tahtalar
        n.kutu((x, -0.145, 0.05 + (h - r - 0.08) / 2), (0.27, 0.02, h - r - 0.08), ("D3.2", "D3.3", "D3.2")[i])
    for z in (0.35, 1.0):                                # demir kuşaklar
        n.kutu((0, -0.125, z), (w - 0.04, 0.02, 0.06), "D11.1")
    n.kure((0.27, -0.1, 0.82), 0.035, "D11.10", bol=1)   # tokmak
    yol = [(-r - 0.05, 0, 0)] + [(-(r + 0.05) * math.cos(math.pi * i / 8), 0, h - r + (r + 0.05) * math.sin(math.pi * i / 8))
                                 for i in range(9)] + [(r + 0.05, 0, 0)]
    n.boru(yol, 1.0, "D9.7", kesit=[(-0.05, 0), (0.05, 0), (0.05, 0.04), (-0.05, 0.04)], yukari=(0, 1, 0))
    n.kutu((0, -0.08, 0.012), (w, 0.16, 0.024), "D3.1")  # eşik


@model
def StorkyEviIc():
    n = Nesne("StorkyEviIc")
    renk = "D7.2"
    K = koseler()
    # zemin: önden arkaya uzanan tahtalar, iki yakın ton
    taban = [(p.x * 1.02, p.y * 1.02) for p in koseler()]
    gen = 0.34
    x = -YARICAP * 1.02
    i = 0
    while x < YARICAP * 1.02:
        Q = serit_kes(taban, x, x + gen)
        if len(Q) >= 3:
            yuz(n, [(a, b, 0) for a, b in Q], ("D3.3", "D3.4")[i % 2], (0, 0, 1))
        x += gen
        i += 1
    # duvarlar
    for k in range(KENAR):
        aci = 30 * k
        c, don = yuz_yeri(aci)
        with n.yer(c, don):
            if aci == KAPI_ACI:
                kapi(n, -YUZ_BOY / 2, YUZ_BOY / 2, renk)
            elif aci in PENCERE_ACILARI:
                sekizgen_pencere(n, -YUZ_BOY / 2, YUZ_BOY / 2, renk)
            else:
                n.duvar(-YUZ_BOY / 2, YUZ_BOY / 2, 0, YUK, [], renk)
        n.c_kutu(Vector(c) * ((APOTEM + 0.15) / APOTEM) + Vector((0, 0, 2.0)), (YUZ_BOY + 0.4, 0.3, 4.0), (0, 0, aci - 90))
    # süpürgelik (kapı açıklığında kesik) ve duvar üstü kuşak
    w = KAPI[0] / 2 + 0.11
    kb = Vector((w, APOTEM, 0))
    kk = Vector((-w, APOTEM, 0))
    ilk = 3                                             # kapı yüzü 75°..105° köşeleri arasında; 105° köşesinden başla
    yol = [kk] + [K[(ilk + j) % KENAR] for j in range(KENAR)] + [kb]
    n.boru([tuple(p) for p in yol], 1.0, "D3.1", kesit=[(0.01, 0), (-0.03, 0), (-0.03, 0.11), (0.01, 0.11)], kapak=True)
    n.boru([tuple(p + Vector((0, 0, YUK))) for p in K], 1.0, "D3.1", kapali=True,
           kesit=[(0.02, -0.2), (-0.1, -0.2), (-0.1, 0.0), (0.02, 0.0)])
    # çatı içi: saz bantları (yukarıdan aşağı profil içe bakar)
    adim = 6
    profil = [(0, TEPE)] + [(YARICAP * t / adim, cati_z(YARICAP * t / adim)) for t in range(1, adim + 1)]
    n.torna(profil, ["D5.8", "D5.7", "D5.8", "D5.7", "D5.8", "D5.7"], kenar=KENAR, faz=0.5, acik=True)
    # kirişler: köşelerden tepeye
    for p in K:
        d = Vector((p.x, p.y, 0)).normalized()
        nrm = (d * (TEPE - YUK) + Vector((0, 0, YARICAP))).normalized()
        a = p + Vector((0, 0, YUK)) - d * 0.05
        n.boru([tuple(a), (0, 0, TEPE)], 1.0, "D3.1", kesit=[(-0.06, -0.17), (0.06, -0.17), (0.06, 0.0), (-0.06, 0.0)],
               yukari=tuple(nrm))
    # aşıklar: iki halka
    for t in (0.36, 0.68):
        r = YARICAP * (1 - t)
        z = cati_z(r) - 0.02
        n.boru([tuple(p) for p in koseler(r, z)], 1.0, "D3.2", kapali=True,
               kesit=[(0.0, -0.1), (-0.09, -0.1), (-0.09, 0.0), (0.0, 0.0)])
    n.torna([(0.0, TEPE - 0.35), (0.16, TEPE - 0.3), (0.16, TEPE - 0.05)], "D3.1", kenar=12, acik=True)
    # çarpışma: zemin ve 12 çatı dilimi (zıplayınca çatıdan çıkılmasın)
    n.c_kutu((0, 0, -0.1), (2 * YARICAP + 1, 2 * YARICAP + 1, 0.2))
    for i in range(KENAR):
        A, B = K[i] * 1.06, K[(i + 1) % KENAR] * 1.06
        P = [A + Vector((0, 0, YUK)), B + Vector((0, 0, YUK)), Vector((0, 0, TEPE))]
        n.c_kabuk(P + [p + Vector((0, 0, 0.35)) for p in P])
    n.bitir("", gorunus=[((0.45, 0.8, 1.2), 1.25), ((-0.5, -0.8, 1.1), 1.25), ((0.02, 0.05, 1), 1.15)],
            leylek=False, zemin=False)


# ---------------------------------------------------------------- Eşyalar
@model
def KusYuvaYatak01():
    """Saman yuva yatak (~2,4 m çap): iki iplikli örgü kenar, dolgun şilte, iki yastık,
    kenarı sarkan çizgili yorgan, dışa taşan saman ve çubuklar. Yastıklar arkada (-Y)."""
    n = Nesne("KusYuvaYatak01", tohum=3)
    g = n.rng
    RR, ZR = 1.06, 0.3                                                 # örgü halkasının yarıçapı ve yüksekliği
    n.torna([(0.9, 0.0), (1.12, 0.05), (1.2, 0.2), (1.12, 0.36), (0.98, 0.38), (0.9, 0.3)],
            ["D5.6", "D5.7", "D5.7", "D5.6", "D5.6"], kenar=18, kapak=(False, False))
    for s in range(2):                                                 # örgü: halka boyunca birbirine sarılan iki saman demeti
        P = []
        for i in range(64):
            t = 2 * math.pi * i / 64
            psi = 13 * t + math.pi * s
            d = Vector((math.cos(t), math.sin(t), 0))
            p = d * (RR + math.cos(psi) * 0.06) + Vector((0, 0, ZR + math.sin(psi) * 0.06))
            P.append(tuple(p))
        n.boru(P, 0.082, ("D5.8", "D5.9")[s], kenar=6, kapali=True)
    n.torna([(0.0, 0.06), (0.88, 0.06), (0.95, 0.16), (0.95, 0.3), (0.9, 0.4), (0.78, 0.44), (0.0, 0.45)],
            ["D13.7", "D13.7", "D13.7", "D13.7", "D13.7", "D13.7"], kenar=18, acik=True)   # şilte
    for x, don in ((-0.34, 6), (0.34, -8)):                            # yastıklar
        n.kutu((x, -0.55, 0.5), (0.58, 0.34, 0.15), ("D5.13", "D13.7")[x > 0], don=(4, 0, don), pah=0.06)
    izgara = []                                                        # yorgan: önde, kenarları yuvanın içine sarkar
    NI, NJ = 8, 9

    def silte(r):                                                     # şilte yüzeyinin yüksekliği
        if r < 0.78:
            return 0.45 - 0.01 * r / 0.78
        if r < 0.9:
            return 0.44 - 0.04 * (r - 0.78) / 0.12
        return 0.4 - 0.2 * (r - 0.9) / 0.05
    for i in range(NI):
        y = -0.3 + 1.12 * i / (NI - 1)
        s = []
        for j in range(NJ):
            x = -0.86 + 1.72 * j / (NJ - 1)
            r = math.hypot(x, y)
            if r > 0.93:                                              # şiltenin kenarını aşmasın
                x, y2, r = x * 0.93 / r, y * 0.93 / r, 0.93
            else:
                y2 = y
            kat = 0.02 * (1 + math.sin(j * 1.7 + i * 0.9)) + (0.04 if i == 1 else 0)   # kıvrımlar ve dönük kenar
            s.append((x, y2, silte(r) + 0.045 + kat))
        izgara.append(s)

    def yorgan(i, j):
        if i == 0:
            return "D13.7"                                             # dönük çarşaf kenarı
        if j in (0, NJ - 2) or i == NI - 2:
            return "D8.2"                                              # koyu kenar şeridi
        return ("D8.3", "D8.4")[(i + j) % 2]                           # yumuşak kareli desen
    n.bez(izgara, yorgan, kal=0.025)
    for i in range(26):                                                # dışa taşan saman çöpleri
        a = 2 * math.pi * i / 26 + g.uniform(-0.1, 0.1)
        d = Vector((math.cos(a), math.sin(a), 0))
        s = Vector((-d.y, d.x, 0))
        b = d * 1.12 + Vector((0, 0, g.uniform(0.18, 0.38)))
        u = b + d * g.uniform(0.14, 0.24) + s * g.uniform(-0.1, 0.1) + Vector((0, 0, g.uniform(-0.05, 0.07)))
        n.yaprak([b - s * 0.016, b + s * 0.016, u], ["D5.9", "D5.10", "D5.8"], kal=0.012)
    for i in range(7):                                                 # örgüden çıkan ince çubuklar
        a = 2 * math.pi * (i + 0.3) / 7
        d = Vector((math.cos(a), math.sin(a), 0))
        s = Vector((-d.y, d.x, 0))
        b = d * 1.05 + Vector((0, 0, 0.28))
        n.silindir(tuple(b), tuple(b + d * 0.28 + s * g.uniform(-0.2, 0.2) + Vector((0, 0, g.uniform(-0.02, 0.1)))),
                   0.012, "D3.1", kenar=4, r2=0.006)
    n.c_silindir((0, 0, 0), 1.18, 0.42, 10)
    n.bitir("", leylek=True)


def komodin(n, s=1.0):
    with n.yer((0, 0, 0), (0, 0, 0), s):
        for x in (-0.19, 0.19):
            for y in (-0.14, 0.14):
                n.kutu((x, y, 0.04), (0.04, 0.04, 0.08), "D3.11")
        n.kutu((0, 0, 0.255), (0.44, 0.34, 0.35), "D3.12", pah=0.01)
        n.kutu((0, 0, 0.448), (0.48, 0.38, 0.035), "D3.13", pah=0.01)
        n.kutu((0, 0.172, 0.3), (0.38, 0.012, 0.16), "D3.11", pah=0.006)
        n.kutu((0, 0.172, 0.145), (0.38, 0.012, 0.12), "D3.11", pah=0.006)
        for z in (0.3, 0.145):
            topuz(n, (0, 0.178, z), 0.016, "D11.10")
    n.c_kutu((0, 0, 0.233 * s), (0.48 * s, 0.38 * s, 0.466 * s))


@model
def KusKomodin01():
    """Komodin, yatağa uysun diye 1,35 ölçekte (0,65 x 0,51 x 0,63 m)."""
    n = Nesne("KusKomodin01")
    komodin(n, 1.35)
    n.bitir("", leylek=True)


@model
def Komodin01():
    """Aynı komodin insan boyunda (çocuk odası)."""
    n = Nesne("Komodin01")
    komodin(n, 1 / KUS)
    n.bitir("", leylek=False)


@model
def CalarSaat01():
    """İki zilli çalar saat, kollar 8:52, rakamsız (~0,2 m)."""
    n = Nesne("CalarSaat01")
    zc = 0.105
    n.torna([(0.075, -0.025), (0.075, 0.025)], "D11.3", kenar=10, c=(0, 0, zc), don=(90, 0, 0))
    n.torna([(0.064, 0.0), (0.0, 0.0)], "D7.0", kenar=10, c=(0, 0.027, zc), don=(-90, 0, 0), acik=True)
    n.torna([(0.077, 0.0), (0.077, 0.01), (0.062, 0.01)], "D11.10", kenar=10, c=(0, 0.024, zc), don=(-90, 0, 0), acik=True)
    for k in range(4):                                     # 12, 3, 6, 9 çentikleri (tek yüz)
        a = math.radians(90 * k)
        x, z = -math.sin(a) * 0.052, zc + math.cos(a) * 0.052
        yuz(n, [(x - 0.004, 0.0285, z - 0.004), (x + 0.004, 0.0285, z - 0.004), (x + 0.004, 0.0285, z + 0.004),
                (x - 0.004, 0.0285, z + 0.004)], "D13.8", (0, 1, 0))
    for aci, boy, kal, y in ((266.0, 0.034, 0.008, 0.03), (312.0, 0.05, 0.005, 0.031)):   # akrep 8:52, yelkovan 52
        a = math.radians(aci)
        d = Vector((-math.sin(a), 0, math.cos(a)))
        s = Vector((d.z, 0, -d.x)) * kal / 2
        uc = d * boy
        yuz(n, [(-s.x, y, zc - s.z), (s.x, y, zc + s.z), (uc.x + s.x, y, zc + uc.z + s.z), (uc.x - s.x, y, zc + uc.z - s.z)],
            "D13.8", (0, 1, 0))
    topuz(n, (0, 0.033, zc), 0.006, "D11.10")
    for s in (-1, 1):                                       # ziller, tokmak, ayaklar
        a = math.radians(38 * s)
        c = Vector((math.sin(a) * 0.075, 0, zc + math.cos(a) * 0.075))
        n.torna([(0.0, 0.0), (0.035, 0.004), (0.036, 0.022), (0.0, 0.04)], "D11.10", kenar=7, c=tuple(c), don=(0, 38 * s, 0))
        n.silindir((s * 0.045, 0, zc - 0.05), (s * 0.06, 0, 0.012), 0.007, "D11.2", kenar=5)
        topuz(n, (s * 0.06, 0, 0.0), 0.012, "D11.2", yon=(0, 0, 1))
    n.silindir((0, 0, zc + 0.075), (0, 0, zc + 0.11), 0.004, "D11.2", kenar=4)
    topuz(n, (0, 0, zc + 0.105), 0.009, "D11.10", yon=(0, 0, 1))
    n.silindir((-0.03, 0, zc + 0.09), (0.03, 0, zc + 0.09), 0.004, "D11.2", kenar=4)
    n.bitir("", leylek=False)


def hazir(n, ad, olcek):
    with n.yer((0, 0, 0), (0, 0, 0), olcek):
        n.fbx(os.path.join(BEGENDIM, ad + ".fbx"), carpisma=False)


@model
def KusGardirop01():
    """Gardirop01, 0,9 ölçekte (1,13 x 0,76 x 1,71 m; Safa, Oturum 31: 0,63 küçük kaldı)."""
    n = Nesne("KusGardirop01")
    hazir(n, "Gardirop01", 0.9)
    n.c_kutu((0, 0, 0.855), (1.13, 0.76, 1.71))
    n.bitir("", leylek=True)


def topuz(n, c, r, h, yon=(0, 1, 0)):
    """Küçük kulp ve top (6 kenarlı, ~20 üçgen); yon tarafına bakar."""
    d = Vector(yon)
    don = (-90, 0, 0) if d.y > 0.5 else (0, 0, 0)
    n.torna([(r, 0.0), (r * 0.75, r * 0.9), (0.0, r * 1.2)], h, kenar=6, c=c, don=don, kapak=(False, False))


@model
def KusMasa01():
    """Yazı masası, üstündekilerle birlikte 1,3 ölçekte (Safa, Oturum 31): 1,3 x 0,65 m, yüzey 0,78 m;
    çekmece, kâğıtlar, hokka ve tüy kalem. Ön (+Y) odaya, arkası duvara. Yanına Sandalye01 aynen konur."""
    n = Nesne("KusMasa01")
    with n.yer((0, 0, 0), (0, 0, 0), 1.3):
        masa(n)
    n.c_kutu((0, 0, 0.39), (1.3, 0.65, 0.78))
    n.bitir("", leylek=True)


def masa(n):
    z = 0.6
    n.kutu((0, 0, z - 0.02), (1.0, 0.5, 0.04), "D3.13", pah=0.012)
    n.kutu((0, 0, z - 0.08), (0.9, 0.42, 0.08), "D3.12")
    for x in (-0.42, 0.42):
        for y in (-0.18, 0.18):
            n.kutu((x, y, (z - 0.04) / 2), (0.05, 0.05, z - 0.04), "D3.12", konik=(0.8, 0.8))
    n.kutu((0.18, 0.212, z - 0.08), (0.3, 0.01, 0.06), "D3.11", pah=0.004)
    topuz(n, (0.18, 0.217, z - 0.08), 0.014, "D11.10")
    n.kutu((-0.1, -0.03, z + 0.002), (0.21, 0.29, 0.004), "D7.0", don=(0, 0, 8))
    n.kutu((-0.05, 0.0, z + 0.006), (0.21, 0.29, 0.004), "D13.7", don=(0, 0, -5))
    n.torna([(0.03, 0.0), (0.034, 0.03), (0.016, 0.05), (0.016, 0.06)], "D13.8", kenar=8, c=(0.32, -0.12, z))
    n.yaprak([(0.32, -0.12, z + 0.05), (0.29, -0.08, z + 0.16), (0.26, -0.04, z + 0.26), (0.31, -0.07, z + 0.18)],
             "D13.7", kal=0.012)


@model
def SobaBorusu01():
    """Sobanın (Soba01, 1,4 m) üstünden çatıya çıkan boru; pivot alt ucun ortası."""
    n = Nesne("SobaBorusu01")
    L = 1.85
    n.torna([(0.075, 0.0), (0.075, L)], "D11.1", kenar=10, kapak=(False, False))
    n.torna([(0.09, 0.0), (0.09, 0.07)], "D11.2", kenar=10, kapak=(False, True))
    for z in (0.62, 1.24):
        n.halka(0.075, 0.085, z, z + 0.04, "D11.2", kenar=10)
    n.torna([(0.075, L - 0.12), (0.2, L - 0.06), (0.2, L - 0.03), (0.075, L)], "D11.3", kenar=10, acik=True)
    n.bitir("", leylek=False)


@model
def Hali01():
    """Yuvarlak halı, iç içe halkalar (~2,2 m çap)."""
    n = Nesne("Hali01")
    R = 1.1
    p = [(R, 0.0), (R, 0.014)] + [(R * t, 0.014) for t in (0.86, 0.68, 0.42, 0.0)]
    n.torna(p, ["D13.3", "D13.3", "D8.3", "D5.8", "D1.4"], kenar=24, acik=True)
    n.bitir("", leylek=True)


calistir()
