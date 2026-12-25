# Storky · Fabrika içi (Cradle Line salonu) ve Simoné'nin ofisi (Oturum 31).
# Plan: Others/Storky-Others/IcMekanPlani.md (bölüm 4.2, 4.3, 6 Aşama 3, 7 ölçüler).
#
# Çalıştırma (arka planda, canlı oturuma dokunmaz):
#   blender -b --factory-startup -P Kaynak/Blender/IcMekanFabrika.py -- [Ad1 Ad2 ...]
# Çıktı: Others/Storky-Others/Modeller/KararAlinmadi/2026-12-17/ (FBX + önizleme), .blend'ler _Blend/ içinde.
#
# Salon 44 x 26 m, duvar 9 m. Dış modelle (BuyukYapilar.py, FabrikaAnaBina01) aynı düzen, küçük ölçüde (Oturum 42):
# 6 bölmeli testere dişi çatı (eğik yüz kapalı, yalnızca +X'e bakan dik yüz cam; tepe 12 m), tuğla alınlıklar,
# tek kapı ön (+Y) duvarın ortasında (kemerli, çift kanat), pencereler yüksekte. Ofisin arkasındaki 3 pencere yok. Arka duvar boyunca sağda asma kat (taban 2,8 m),
# ucunda Simoné'nin ofisi (kapısız geçit, salona bakan açık pencereli duvar). Pivot zeminin ortası.
# Duvarlar ve çatı tek yüzlü, içe bakar (kamera hep içeride).

exec(open(r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\Kaynak\Blender\KaliteKiti.py", encoding="utf-8").read())

CIKTI = r"C:\Users\SafaMaras\Documents\Others\Storky-Others\Modeller\KararAlinmadi\2026-12-24"
TARIH = "2026-12-24"
BEGENDIM = r"C:\Users\SafaMaras\Documents\Others\Storky-Others\Modeller\Begendim"


# ---------------------------------------------------------------- Ölçüler
GX, GY = 44.0, 26.0              # salon iç ölçüsü
DUVAR = 9.0                      # duvar yüksekliği
TEPE = 12.0                      # testere dişinin tepesi
BOLME = 6
DERIN = 0.45                     # pencere ve kapı açıklığının duvardaki derinliği
TUGLA, TUGLA_KOYU, KREM, TAS = "D8.8", "D8.7", "D7.2", "D6.8"
PENCERE = (2.1, 4.3, 3.25)       # genişlik, kemer tepesine kadar boy, eşik (dıştaki gibi kapıdan yüksekte)
KAPI = (2.9, 3.75)               # dıştaki kapıyla aynı ölçü
ASMA_Z = 2.8                     # asma kat tabanı
ASMA = (2.0, GX / 2, -GY / 2, -7.5)          # x0, x1, y0, y1
OFIS = (15.5, GX / 2 - 0.3, -GY / 2 + 0.3, -8.0)   # x0, x1, y0, y1 (salon duvar ayaklarının önünde)
OFIS_YUK = 2.8
MERDIVEN = (-6.4, 2.0, -GY / 2 + 0.3, -11.4)       # x0 (alt), x1 (üst), y0, y1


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


def kemer_cev(x, z, w, h):
    r = w / 2
    K = [(x - math.cos(math.pi * i / 10) * r, z + h - r + math.sin(math.pi * i / 10) * r) for i in range(11)]
    return [(x - r, z)] + K + [(x + r, z)]


def cubuk(n, a, b, h, r=0.09):
    """Kare kesitli çelik ya da ahşap çubuk (a'dan b'ye)."""
    return n.silindir(a, b, r, h, kenar=4)


def pano(n, x0, x1, z0, z1, y, h, yon):
    """Yerel XZ düzleminde dikdörtgen yüz (y konumunda)."""
    return yuz(n, [(x0, y, z0), (x1, y, z0), (x1, y, z1), (x0, y, z1)], h, yon)


# ---------------------------------------------------------------- Duvar parçaları (yerel çerçeve: x duvar boyunca, +y salona)
def pencere(n, x, z, w, h, cam_parca):
    """Kemerli pencere: kasa ve kayıtlar, denizlik; cam ayrı parçada."""
    r = w / 2
    for d in (-w / 6, w / 6):                           # dikey kayıtlar
        ust = z + h - r + math.sqrt(r * r - d * d)
        n.kutu((x + d, -0.2, (z + ust) / 2), (0.07, 0.06, ust - z), KREM)
    for k in (1, 2, 3):                                 # yatay kayıtlar
        n.kutu((x, -0.2, z + (h - r) * k / 3), (w, 0.06, 0.07), KREM)
    for s in (-1, 1):                                   # kasa
        n.kutu((x + s * (r - 0.04), -0.2, z + (h - r) / 2), (0.08, 0.08, h - r), KREM)
    n.kutu((x, 0.08, z - 0.06), (w + 0.3, 0.2, 0.12), KREM)   # denizlik
    n.parca(cam_parca)
    yuz(n, [(a, -0.28, b) for a, b in kemer_cev(x, z, w, h)], "D11.14", (0, 1, 0))
    n.govde()


def kemer_cerceve(n, x, z, w, h, t, d, renk, k=10):
    """Kemerli açıklığın duvardan d kadar çıkan kalın çerçevesi (dış modeldeki gibi)."""
    I = kemer_cev(x, z, w, h)
    D = kemer_cev(x, z, w + 2 * t, h + t)
    m = len(I)
    P = [(a, d, b) for a, b in I] + [(a, d, b) for a, b in D] + [(a, 0, b) for a, b in I] + [(a, 0, b) for a, b in D]
    F = []
    for i in range(m - 1):
        j = i + 1
        F += [(m + i, m + j, j, i), (i, j, 2 * m + j, 2 * m + i), (3 * m + i, 3 * m + j, m + j, m + i)]
    n.ag(P, F, renk, kapali=False)


def kapi(n, x, w, h, cam_parca):
    """Dıştaki kapının iç yüzü (açılmaz): kemerli, çift kanat, kanatlarda küçük camlar, üstte yelpaze cam."""
    y, r = -0.3, w / 2
    zc = h - r                                                        # kemerin başladığı yer: kanatların üstü
    kw = r - 0.03                                                     # kanat genişliği
    for s in (-1, 1):
        c = x + s * (0.015 + kw / 2)
        z0, z1, a = 1.2, zc - 0.28, kw / 2 - 0.22                     # cam boşluğu
        n.kutu((c, y, z0 / 2 + 0.01), (kw, 0.1, z0 - 0.02), "D3.3", alt=False)
        n.kutu((c, y, (z1 + zc) / 2), (kw, 0.1, zc - z1), "D3.3")
        for q in (-1, 1):
            n.kutu((c + q * (a + 0.11), y, (z0 + z1) / 2), (0.22, 0.1, z1 - z0), "D3.3", alt=False)
        n.kutu((c, y, (z0 + z1) / 2), (0.07, 0.08, z1 - z0), "D3.2", alt=False)
        n.kutu((c, y + 0.07, 0.62), (kw - 0.36, 0.05, 0.72), "D3.2")  # tabla
        for zz in (0.14, z0 - 0.08):
            n.kutu((c, y + 0.065, zz), (kw - 0.04, 0.04, 0.09), "D11.1")
        n.silindir((x + s * 0.14, y + 0.13, 0.95), (x + s * 0.14, y + 0.13, 1.4), 0.035, "D11.10", 6)
        for zz in (1.0, 1.35):
            n.kutu((x + s * 0.14, y + 0.09, zz), (0.04, 0.1, 0.04), "D11.9")
    n.kutu((x, -0.19, 0.015), (w, 0.46, 0.03), TAS, alt=False)         # taş eşik: kapıyla salon zemini arasındaki boşluğu kapatır (Oturum 46)
    n.kutu((x, y + 0.02, zc + 0.06), (w, 0.16, 0.14), KREM)
    for i in (1, 2, 3):                                               # yelpaze kayıtları
        q = math.pi * i / 4
        cubuk(n, (x, y, zc + 0.1), (x + math.cos(q) * r, y, zc + math.sin(q) * r), KREM, 0.045)
    kemer_cerceve(n, x, 0, w, h, 0.24, 0.12, KREM)
    n.parca(cam_parca)
    yuz(n, [(a, y - 0.02, b) for a, b in kemer_cev(x, 0.02, w, h - 0.02)], "D11.14", (0, 1, 0))
    n.govde()


def duvar_kur(n, L, delikler, kapilar, bantlar=True, ust=DUVAR, cam_parca=""):
    """delikler: [(x, z, w, h)] kemerli pencereler; kapilar: [(x, w, h)]."""
    hepsi = [(x, z, w, h, True) for x, z, w, h in delikler] + [(x, 0.0, w, h, True) for x, w, h in kapilar]
    n.duvar(-L / 2, L / 2, 0, ust, hepsi, TUGLA, derin=DERIN, cam=None, pervaz=TUGLA_KOYU)
    for x, z, w, h in delikler:
        pencere(n, x, z, w, h, cam_parca)
    for x, w, h in kapilar:
        kapi(n, x, w, h, cam_parca)
    # ayaklar (pilastr): açıklıkların arasına ve köşelere
    acik = sorted([(x, w / 2) for x, z, w, h in delikler] + [(x, w / 2) for x, w, h in kapilar])
    yerler = [-L / 2 + 0.35, L / 2 - 0.35]
    for (a, ra), (b, rb) in zip(acik, acik[1:]):
        if (b - rb) - (a + ra) > 1.2:
            yerler.append(((a + ra) + (b - rb)) / 2)
    if acik:
        if acik[0][0] - acik[0][1] - (-L / 2) > 2.0:
            yerler.append((-L / 2 + acik[0][0] - acik[0][1]) / 2)
        if L / 2 - (acik[-1][0] + acik[-1][1]) > 2.0:
            yerler.append((L / 2 + acik[-1][0] + acik[-1][1]) / 2)
    for x in yerler:
        n.kutu((x, 0.14, ust / 2), (0.7, 0.28, ust), TUGLA_KOYU, alt=False)
    if not bantlar:
        return
    bosluk = sorted([(x - w / 2 - 0.24, x + w / 2 + 0.24) for x, w, h in kapilar])
    parcalar, bas = [], -L / 2
    for a, b in bosluk:
        parcalar.append((bas, a))
        bas = b
    parcalar.append((bas, L / 2))
    for a, b in parcalar:
        if b - a < 0.05:
            continue
        n.kutu(((a + b) / 2, 0.05, 0.225), (b - a, 0.1, 0.45), TAS, alt=False)       # taş süpürgelik
        n.kutu(((a + b) / 2, 0.06, PENCERE[2] - 0.17), (b - a, 0.12, 0.1), KREM, alt=False)       # eşik kuşağı
    n.kutu((0, 0.16, ust - 0.2), (L, 0.32, 0.4), KREM)                               # üst korniş


# ---------------------------------------------------------------- Salon
@model
def FabrikaIc():
    n = Nesne("FabrikaIc", tohum=5)
    cam = "FabrikaIc_Pencere"
    hx, hy = GX / 2, GY / 2
    # zemin tahtaları (önden arkaya)
    x, i = -hx, 0
    while x < hx - 1e-6:
        pano_x1 = min(x + 0.5, hx)
        yuz(n, [(x, -hy, 0), (pano_x1, -hy, 0), (pano_x1, hy, 0), (x, hy, 0)], ("D3.3", "D3.4")[i % 2], (0, 0, 1))
        x, i = pano_x1, i + 1
    w, h, z = PENCERE
    # ön duvar: tek giriş kapısı ortada, iki yanında 5'er pencere; yerel x = -dünya x
    with n.yer((0, hy, 0), (0, 0, 180)):
        duvar_kur(n, GX, [(s * (4.3 + 3.8 * k), z, w, h) for k in range(5) for s in (-1, 1)], [(0.0, *KAPI)], cam_parca=cam)
    # arka duvar: dışta 11 pencere; en sağdaki ikisi ofisin arkasında kalır
    with n.yer((0, -hy, 0), (0, 0, 0)):
        duvar_kur(n, GX, [(3.8 * k, z, w, h) for k in range(-5, 4)], [], cam_parca=cam)
    # sol duvar: 5 pencere; yerel x = -dünya y
    with n.yer((-hx, 0, 0), (0, 0, -90)):
        duvar_kur(n, GY, [(4.8 * k, z, w, h) for k in range(-2, 3)], [], cam_parca=cam)
    # sağ duvar: arkadaki pencere ofisin arkasında kalır; yerel x = dünya y
    with n.yer((hx, 0, 0), (0, 0, 90)):
        duvar_kur(n, GY, [(4.8 * k, z, w, h) for k in range(-1, 3)], [], cam_parca=cam)
    cati(n, cam)
    asma_kat(n)
    ofis(n)
    # çarpışma
    n.c_kutu((0, 0, -0.25), (GX + 2, GY + 2, 0.5))
    for c, b in (((0, hy + 0.5, 7), (GX + 2, 1, 14)), ((0, -hy - 0.5, 7), (GX + 2, 1, 14)),
                 ((-hx - 0.5, 0, 7), (1, GY + 2, 14)), ((hx + 0.5, 0, 7), (1, GY + 2, 14)),
                 ((0, 0, TEPE + 0.5), (GX + 2, GY + 2, 1))):
        n.c_kutu(c, b)
    n.bitir("", gorunus=[((0.35, 0.75, 1.0), 1.1), ((-0.45, -0.7, 1.0), 1.1), ((0.02, 0.03, 1), 1.0)],
            leylek=False, zemin=False)


def cati(n, cam):
    """Testere dişi çatının içi: her bölmede sırttan (x1) dereye (x0) inen tahta kaplı kapalı yüz, x1'de dik cam."""
    hx, hy, G = GX / 2, GY / 2, GX / BOLME
    egim = (TEPE - DUVAR) / G
    zc0, zc1 = DUVAR + 0.45, TEPE - 0.3                                # camın altı ve üstü
    for k in range(BOLME):
        x0, x1 = -hx + G * k, -hx + G * (k + 1)
        asagi = Vector((egim, 0, -1)).normalized()

        def E(x):
            return DUVAR + (x - x0) * egim
        for i in range(8):                                             # kaplama tahtaları (önden arkaya)
            a, b = x0 + G * i / 8, x0 + G * (i + 1) / 8
            yuz(n, [(a, -hy, E(a)), (b, -hy, E(b)), (b, hy, E(b)), (a, hy, E(a))], ("D3.5", "D3.4")[i % 2], tuple(asagi))
        for y in (hy, -hy):                                            # tuğla alınlıklar
            yuz(n, [(x0, y, DUVAR), (x1, y, DUVAR), (x1, y, TEPE)], TUGLA, (0, -math.copysign(1, y), 0))
        # dik cam: alt ve üst kiriş, kayıtlar
        n.kutu((x1 - 0.06, 0, (DUVAR + zc0) / 2), (0.24, GY, zc0 - DUVAR), KREM)
        n.kutu((x1 - 0.06, 0, (zc1 + TEPE) / 2), (0.24, GY, TEPE - zc1), KREM)
        n.kutu((x1 - 0.04, 0, (zc0 + zc1) / 2), (0.08, GY, 0.09), KREM)
        for i in range(12):
            y = -hy + GY * i / 11
            n.kutu((x1 - 0.05, max(-hy + 0.06, min(hy - 0.06, y)), (zc0 + zc1) / 2), (0.12, 0.12, zc1 - zc0), KREM, alt=False)
        n.parca(cam)
        yuz(n, [(x1, -hy, zc0), (x1, hy, zc0), (x1, hy, zc1), (x1, -hy, zc1)], "D11.15", (-1, 0, 0))
        n.govde()
        n.kutu((x0 + (0.25 if k == 0 else 0), 0, DUVAR - 0.05), (0.5, GY, 0.3), "D11.1")    # dere kirişi
        for y in (-8.7, -2.9, 2.9, 8.7):                               # çelik makas
            zb = DUVAR - 0.15
            ust = lambda x: (x, y, E(x) - 0.14)
            cubuk(n, (x0, y, zb), (x1, y, zb), "D11.2", 0.1)
            cubuk(n, ust(x0 + 0.1), ust(x1 - 0.2), "D11.2", 0.1)
            cubuk(n, (x1 - 0.25, y, zb), (x1 - 0.25, y, TEPE - 0.2), "D11.2", 0.09)
            for t in (1 / 3, 2 / 3):
                cubuk(n, (x0 + G * t, y, zb), ust(x0 + G * t), "D11.2", 0.055)
                cubuk(n, (x0 + G * t, y, zb), ust(x0 + G * (t + 1 / 3) - 0.25), "D11.2", 0.05)
    n.kutu((hx - 0.25, 0, DUVAR - 0.05), (0.5, GY, 0.3), "D11.1")
    for y in (-8.7, -2.9, 2.9, 8.7):                                   # duvara oturan dökme ayaklar
        for s in (-1, 1):
            n.kutu((s * (hx - 0.25), y, DUVAR - 0.4), (0.5, 0.45, 0.45), "D11.1")


def asma_kat(n):
    x0, x1, y0, y1 = ASMA
    z = ASMA_Z
    # taban: üstte tahtalar, altta kirişler
    yy, i = y0, 0
    while yy < y1 - 1e-6:
        y2 = min(yy + 0.5, y1)
        yuz(n, [(x0, yy, z), (x1, yy, z), (x1, y2, z), (x0, y2, z)], ("D3.3", "D3.4")[i % 2], (0, 0, 1))
        yy, i = y2, i + 1
    yuz(n, [(x0, y0, z - 0.3), (x1, y0, z - 0.3), (x1, y1, z - 0.3), (x0, y1, z - 0.3)], "D3.2", (0, 0, -1))
    pano(n, x0, x1, z - 0.3, z, y1, "D3.12", (0, 1, 0))
    yuz(n, [(x0, y0, z - 0.3), (x0, y1, z - 0.3), (x0, y1, z), (x0, y0, z)], "D3.12", (-1, 0, 0))
    for xx in [x0 + 0.5 + k * 2.5 for k in range(int((x1 - x0 - 1) / 2.5) + 1)]:   # alt kirişler
        n.kutu((xx, (y0 + y1) / 2, z - 0.42), (0.2, y1 - y0, 0.24), "D3.12", alt=True)
    n.kutu(((x0 + x1) / 2, y1 - 0.15, z - 0.45), (x1 - x0, 0.3, 0.3), "D3.12")    # ön ana kiriş
    for xx in (x0 + 0.2, 6.5, 11.0, OFIS[0], 19.8):                                # direkler ve payandalar
        n.kutu((xx, y1 - 0.15, (z - 0.6) / 2), (0.3, 0.3, z - 0.6), "D3.12", alt=False)
        for s in (-1, 1):
            if x0 < xx + s * 0.8 < x1:
                cubuk(n, (xx, y1 - 0.15, z - 1.4), (xx + s * 0.8, y1 - 0.15, z - 0.6), "D3.12", 0.07)
        n.c_kutu((xx, y1 - 0.15, z / 2), (0.32, 0.32, z))
    # korkuluk: ön kenar (ofise kadar) ve sol kenar (merdiven ağzına kadar)
    korkuluk(n, [(x0, y1 - 0.06), (x1 - 0.3, y1 - 0.06)])
    korkuluk(n, [(x0 + 0.06, MERDIVEN[3]), (x0 + 0.06, y1 - 0.06)])
    kb = 1.1                                                          # çarpışma korkuluk boyunda: yürürken durdurur, zıplayınca aşılır (Oturum 37)
    n.c_kutu(((x0 + x1) / 2, y1 - 0.06, z + kb / 2), (x1 - x0, 0.14, kb))
    n.c_kutu((x0 + 0.06, (MERDIVEN[3] + y1) / 2, z + kb / 2), (0.14, y1 - MERDIVEN[3], kb))
    n.c_kutu(((x0 + x1) / 2, (y0 + y1) / 2, z - 0.15), (x1 - x0, y1 - y0, 0.3))
    merdiven(n)


def korkuluk(n, yol, z=ASMA_Z, boy=1.05, aralik=0.28):
    a, b = Vector((*yol[0], z)), Vector((*yol[1], z))
    L = (b - a).length
    u = (b - a).normalized()
    cubuk(n, tuple(a + Vector((0, 0, boy))), tuple(b + Vector((0, 0, boy))), "D3.13", 0.05)
    cubuk(n, tuple(a + Vector((0, 0, 0.12))), tuple(b + Vector((0, 0, 0.12))), "D3.12", 0.035)
    m = max(1, round(L / aralik))
    for i in range(m + 1):
        p = a + u * (L * i / m)
        k = i % round(1.6 / aralik) == 0 or i == m
        if k:
            n.kutu(tuple(p + Vector((0, 0, (boy + 0.08) / 2))), (0.1, 0.1, boy + 0.08), "D3.12", alt=False)
        else:
            cubuk(n, tuple(p + Vector((0, 0, 0.12))), tuple(p + Vector((0, 0, boy))), "D3.12", 0.022)


def merdiven(n):
    x0, x1, y0, y1 = MERDIVEN
    adim = 24                                                         # basamak 11,7 cm: kuş boyu merdiven standardı (Oturum 39)
    rise, run = ASMA_Z / adim, (x1 - x0) / adim
    for i in range(adim):
        xa = x0 + run * i
        n.kutu((xa + run / 2, (y0 + y1) / 2, rise * (i + 1) - 0.03), (run + 0.04, y1 - y0, 0.06), ("D3.3", "D3.4")[i % 2])
        n.kutu((xa + 0.03, (y0 + y1) / 2, rise * i + rise / 2), (0.05, y1 - y0 - 0.1, rise), "D3.12")   # rıht
    for y in (y0 + 0.08, y1 - 0.08):                                   # yan kirişler
        n.boru([(x0 - 0.1, y, 0.3), (x1, y, ASMA_Z + 0.05)], 1.0, "D3.12", kesit=[(-0.05, -0.3), (0.05, -0.3), (0.05, 0.05), (-0.05, 0.05)],
               yukari=(-ASMA_Z, 0, x1 - x0))
    # açık taraftaki korkuluk: eğik tırabzan ve her basamakta bir dikme
    boy = 1.0
    cubuk(n, (x0, y1 - 0.06, boy), (x1, y1 - 0.06, ASMA_Z + boy), "D3.13", 0.05)
    for i in range(0, adim + 1, 2):
        xa = x0 + run * i
        za = rise * i
        cubuk(n, (xa, y1 - 0.06, za), (xa, y1 - 0.06, za + boy), "D3.12", 0.025 if i % 4 else 0.05)
    # korkuluğun çarpışması: tırabzan boyunca eğik ince levha (Oturum 37)
    n.c_kabuk([(x, y, z) for x, zt in ((x0, 0.0), (x1, ASMA_Z)) for y in (y1 - 0.12, y1) for z in (zt, zt + boy + 0.05)])
    # görünmez rampa: basamak kalınlığında eğik levha; altı boş, merdivenin altına girilir (hata notu 8, Oturum 44)
    n.c_kabuk([(x, y, z - d) for x, z in ((x0 - 0.2, 0.0), (x1, ASMA_Z)) for y in (y0, y1) for d in (0.0, 0.32)])


def ofis(n):
    """Kapalı oda: kalın duvarlar (dışı tuğla, içi lambri ve sıva), sol duvarda kapısız geçit, salona bakan camlı pencere."""
    x0, x1, y0, y1 = OFIS
    z0, z1 = ASMA_Z, ASMA_Z + OFIS_YUK
    t, lam, e = 0.2, 0.9, 0.01
    xd, yd = GX / 2, -GY / 2                                          # salon duvarları: arka ve sağ gövde bunlara dayanır
    gy0, gy1, gz = -11.3, -9.7, z0 + 2.3                               # geçit
    pz = z0 + 1.0                                                     # pencere eşiği

    def blok(xa, xb, ya, yb, za, zb, alt=False):
        n.kutu(((xa + xb) / 2, (ya + yb) / 2, (za + zb) / 2), (xb - xa, yb - ya, zb - za), TUGLA, alt=alt)
        n.c_kutu(((xa + xb) / 2, (ya + yb) / 2, (za + zb) / 2), (xb - xa, yb - ya, zb - za))

    def ic(P0, P1, za, zb, yon):                                      # iç yüz: altta lambri, üstte sıva, arada pervaz
        for a, b, h in ((za, min(zb, z0 + lam), "D3.12"), (max(za, z0 + lam), zb, KREM)):
            if b - a > 1e-3:
                yuz(n, [(P0[0], P0[1], a), (P1[0], P1[1], a), (P1[0], P1[1], b), (P0[0], P0[1], b)], h, yon)
        if za < z0 + lam < zb:
            d = Vector(yon) * 0.03
            n.boru([(P0[0] + d.x, P0[1] + d.y, z0 + lam), (P1[0] + d.x, P1[1] + d.y, z0 + lam)], 1.0, "D3.13",
                   kesit=[(-0.03, -0.03), (0.03, -0.03), (0.03, 0.03), (-0.03, 0.03)], kapak=False)
    xl = x0 + t / 2                                                   # sol duvarın iç yüzü
    yf = y1 - t / 2                                                   # ön duvarın iç yüzü
    blok(x0 - t / 2, xd, yd, y0, z0, z1)                              # arka
    blok(x1, xd, y0, y1 + t / 2, z0, z1)                              # sağ
    blok(x0 - t / 2, xl, y0, gy0, z0, z1)                             # sol: geçidin iki yanı ve üstü
    blok(x0 - t / 2, xl, gy1, y1 + t / 2, z0, z1)
    blok(x0 - t / 2, xl, gy0, gy1, gz, z1)
    blok(xl, x1, yf, y1 + t / 2, z0, pz)                              # ön: pencere altı ve üstü
    blok(xl, x1, yf, y1 + t / 2, z1 - 0.3, z1, alt=True)                 # pencere üstü: alt yüzü gerekli (Oturum 34)
    ic((xl, y0 + e), (x1, y0 + e), z0, z1, (0, 1, 0))
    ic((x1 - e, y0), (x1 - e, yf), z0, z1, (-1, 0, 0))
    ic((xl + e, y0), (xl + e, gy0), z0, z1, (1, 0, 0))
    ic((xl + e, gy1), (xl + e, yf), z0, z1, (1, 0, 0))
    ic((xl + e, gy0), (xl + e, gy1), gz, z1, (1, 0, 0))
    ic((xl, yf - e), (x1, yf - e), z0, pz, (0, -1, 0))
    ic((xl, yf - e), (x1, yf - e), z1 - 0.3, z1, (0, -1, 0))
    # geçidin ahşap kasası
    for yy, s in ((gy0, 1), (gy1, -1)):
        n.kutu((x0, yy + s * 0.05, (z0 + gz) / 2), (t + 0.1, 0.1, gz - z0), "D3.13")
    n.kutu((x0, (gy0 + gy1) / 2, gz + 0.05), (t + 0.1, gy1 - gy0 + 0.2, 0.1), "D3.13")
    # pencere: kayıtlar, denizlik, cam (iki yüzlü, ayrı parça; saydam, salonu gösterir. Kenarları 2 cm yuvaya girer)
    m = 5
    for i in range(m + 1):
        xx = xl + 0.05 + (x1 - xl - 0.1) * i / m
        n.kutu((xx, y1, (pz + z1 - 0.3) / 2), (0.1 if i in (0, m) else 0.07, t, z1 - 0.3 - pz), KREM)
    n.kutu(((xl + x1) / 2, y1, pz + (z1 - 0.3 - pz) * 0.62), (x1 - xl, t * 0.8, 0.07), KREM)
    n.kutu(((xl + x1) / 2, y1, pz + 0.03), (x1 - xl, t + 0.14, 0.06), KREM)
    n.c_kutu(((xl + x1) / 2, y1, (pz + z1 - 0.3) / 2), (x1 - xl, 0.12, z1 - 0.3 - pz))       # camın çarpışması (hata notu 9, Oturum 44)
    n.parca("FabrikaIc_OfisCami")
    g = 0.02
    for yon in ((0, 1, 0), (0, -1, 0)):
        yuz(n, [(xl - g, y1, pz - g), (x1 + g, y1, pz - g), (x1 + g, y1, z1 - 0.3 + g), (xl - g, y1, z1 - 0.3 + g)], "D11.14", yon)
    n.govde()
    # tavan: salon duvarlarına kadar uzanan kalın döşeme, içte korniş
    n.kutu(((x0 - t / 2 + xd) / 2, (yd + y1 + t / 2) / 2, z1 + 0.12), (xd - x0 + t / 2, y1 + t / 2 - yd, 0.24), "D7.2")
    n.c_kutu(((x0 - t / 2 + xd) / 2, (yd + y1 + t / 2) / 2, z1 + 0.12), (xd - x0 + t / 2, y1 + t / 2 - yd, 0.24))
    for P in (((x1, y0 + 0.04), (xl, y0 + 0.04)), ((x1 - 0.04, yf), (x1 - 0.04, y0))):
        n.boru([(P[0][0], P[0][1], z1 - 0.06), (P[1][0], P[1][1], z1 - 0.06)], 1.0, "D3.13",
               kesit=[(-0.05, -0.05), (0.05, -0.05), (0.05, 0.05), (-0.05, 0.05)], kapak=False)

# ---------------------------------------------------------------- Eşyalar
@model
def IcBant01():
    """4 m'lik modüler alçak taşıma bandı; bant yüzü ayrı parça (Unity'de kayar). Ön +Y, bant X boyunca."""
    n = Nesne("IcBant01")
    L, W, z = 4.0, 0.86, 0.72
    for x in (-1.5, 1.5):                                             # ayaklar
        for y in (-0.42, 0.42):
            n.kutu((x, y, 0.33), (0.08, 0.08, 0.66), "D11.2", alt=False)
            n.kutu((x, y, 0.02), (0.16, 0.16, 0.04), "D11.1")
        n.kutu((x, 0, 0.25), (0.06, 0.84, 0.06), "D11.2")
    for y in (-0.47, 0.47):                                           # yan kasalar ve makara uçları
        n.kutu((0, y, 0.69), (L, 0.06, 0.18), "D11.2")
        n.kutu((0, y, 0.79), (L, 0.1, 0.03), "D13.2")                 # sarı kenar şeridi
        for k in range(8):
            n.torna([(0.035, 0), (0.0, 0.0)], "D11.10", kenar=6, c=(-L / 2 + 0.25 + 0.5 * k, y + math.copysign(0.031, y), 0.68),
                    don=(-90 if y > 0 else 90, 0, 0), acik=True)
    n.kutu((0, 0, z - 0.05), (L, W, 0.06), "D11.0")                  # bandın altı
    n.parca("IcBant01_Serit")
    for k in range(16):                                               # bant yüzü: çıtalar
        x = -L / 2 + L * k / 16
        yuz(n, [(x, -W / 2, z), (x + L / 16, -W / 2, z), (x + L / 16, W / 2, z), (x, W / 2, z)], ("D11.0", "D11.1")[k % 2], (0, 0, 1))
    n.govde()
    n.c_kutu((0, 0, 0.4), (L, 1.0, 0.8))
    n.bitir("", leylek=True)


@model
def BantKapagi01():
    """Bandın girip çıktığı makine gövdesi (1,9 x 1,3 x 1,75 m): iki ucunda lastik perdeli ağız. Kundaklar burada kaybolur,
    bant yüksekliği burada değişir (0,72 m ve 1,17 m). Ön +Y, bant X boyunca."""
    n = Nesne("BantKapagi01", tohum=4)
    L, W, H = 1.9, 1.3, 1.75
    n.kutu((0, 0, 0.12 + (H - 0.12) / 2), (L, W, H - 0.12), "D13.4", pah=0.05)
    n.kutu((0, 0, 0.07), (L - 0.12, W - 0.12, 0.14), "D11.1")
    n.kutu((0, 0, H + 0.03), (L * 0.55, W * 0.5, 0.1), "D11.3", pah=0.02)                    # üstte havalandırma
    for i in range(5):
        n.kutu((-L * 0.2 + L * 0.1 * i, 0, H + 0.1), (0.05, W * 0.42, 0.05), "D11.1")
    a0, a1, aw = 0.62, 1.6, 1.0                                       # ağız: alt, üst, genişlik
    for s in (-1, 1):
        x = s * L / 2
        n.kutu((x + s * 0.012, 0, (a0 + a1) / 2), (0.03, aw, a1 - a0), "D11.0")
        for y in (-aw / 2 - 0.035, aw / 2 + 0.035):
            n.kutu((x + s * 0.03, y, (a0 + a1) / 2), (0.09, 0.07, a1 - a0 + 0.14), "D13.2", alt=False)
        n.kutu((x + s * 0.03, 0, a1 + 0.035), (0.09, aw, 0.07), "D13.2")
        for i in range(7):                                            # lastik perde şeritleri
            y = -aw / 2 + aw * (i + 0.5) / 7
            n.kutu((x + s * 0.05, y, (a1 + 0.82) / 2), (0.014, aw / 7 - 0.012, a1 - 0.82), ("D11.1", "D11.2")[i % 2],
                   don=(0, s * n.rng.uniform(-3.5, -1.0), 0))
    y = W / 2
    n.kutu((0, y + 0.01, 0.42), (L - 0.16, 0.03, 0.1), "D13.2")       # sarı kuşak
    n.torna([(0.27, 0.0), (0.27, 0.05), (0.21, 0.07), (0.0, 0.07)], ["D11.10", "D11.10", "D11.14"], kenar=12, c=(-0.38, y, 1.12), don=(-90, 0, 0))   # gözetleme camı
    n.kutu((0.42, y + 0.02, 1.1), (0.5, 0.05, 0.42), "D11.3", pah=0.015)
    for i, h in enumerate(("D13.0", "D13.2", "D9.7")):                # gösterge ışıkları
        n.torna([(0.05, 0.0), (0.05, 0.03), (0.03, 0.05), (0.0, 0.05)], h, kenar=8, c=(0.27 + 0.15 * i, y + 0.04, 1.2), don=(-90, 0, 0))
    n.kutu((0.42, y + 0.05, 1.0), (0.36, 0.02, 0.07), "D11.1")
    for sx in (-1, 1):                                                # köşe cıvataları
        for z in (0.3, H - 0.14):
            n.torna([(0.035, 0.0), (0.025, 0.025), (0.0, 0.025)], "D11.5", kenar=6, c=(sx * (L / 2 - 0.12), y, z), don=(-90, 0, 0))
    n.c_kutu((0, 0, H / 2), (L, W, H))
    n.bitir("", leylek=True)


def resim(n, W, H, y0, z0):
    """Tuvale katman katman çizim: nokta (u, v) 0-1; yüz +Y."""
    st = [y0]

    def ciz(P, renk):
        st[0] += 0.0015
        yuz(n, [((u - 0.5) * W, st[0], z0 + v * H) for u, v in P], renk, (0, 1, 0))
    return ciz


@model
def LeylekTablosu01():
    """Duvar tablosu: gökte uçan leylek, bulutlar, deniz ve tepeler (1,1 x 0,8 m). Pivot arka alt orta, yüz +Y."""
    n = Nesne("LeylekTablosu01")
    W, H, d = 1.1, 0.8, 0.06
    c = 0.07
    for (x, z, w, h) in ((0, c / 2, W, c), (0, H - c / 2, W, c), (-W / 2 + c / 2, H / 2, c, H), (W / 2 - c / 2, H / 2, c, H)):
        n.kutu((x, d / 2, z), (w, d, h), "D3.12", pah=0.012)
    n.kutu((0, 0.012, H / 2), (W - 2 * c, 0.024, H - 2 * c), "D11.10")  # altın iç pervaz
    iW, iH = W - 2 * c - 0.04, H - 2 * c - 0.04
    ciz = resim(n, iW, iH, 0.026, c + 0.02)
    ciz([(0, 0), (1, 0), (1, 1), (0, 1)], "D13.11")                   # gök
    ciz([(0, 0), (1, 0), (1, 0.2), (0, 0.24)], "D13.4")               # deniz
    ciz([(0, 0.2), (0.12, 0.3), (0.3, 0.33), (0.45, 0.26), (0.45, 0.2), (0, 0.2)], "D0.3")   # tepe
    ciz([(0.6, 0.2), (0.75, 0.29), (0.92, 0.31), (1, 0.27), (1, 0.2)], "D0.2")
    for (u, v, s) in ((0.2, 0.78, 0.14), (0.78, 0.86, 0.1), (0.62, 0.6, 0.08)):                # bulutlar
        ciz([(u - s, v), (u - s * 0.6, v + s * 0.45), (u, v + s * 0.65), (u + s * 0.6, v + s * 0.4), (u + s, v)], "D13.7")
    # uçan leylek (sağa bakar): gövde, boyun, baş, gaga, kanatlar, bacaklar
    ciz([(0.28, 0.5), (0.38, 0.58), (0.5, 0.6), (0.58, 0.55), (0.5, 0.5), (0.36, 0.48)], "D13.7")        # gövde
    ciz([(0.56, 0.56), (0.7, 0.6), (0.72, 0.58), (0.58, 0.53)], "D13.7")                                    # boyun
    ciz([(0.7, 0.57), (0.74, 0.61), (0.77, 0.59), (0.75, 0.56)], "D13.7")                                   # baş
    ciz([(0.76, 0.59), (0.88, 0.565), (0.76, 0.565)], "D13.0")                                               # gaga
    ciz([(0.38, 0.57), (0.3, 0.8), (0.4, 0.84), (0.5, 0.59)], "D13.7")                                      # üst kanat
    ciz([(0.3, 0.8), (0.24, 0.9), (0.34, 0.92), (0.4, 0.84)], "D13.8")                                      # kanat ucu
    ciz([(0.36, 0.5), (0.26, 0.3), (0.36, 0.28), (0.46, 0.5)], "D13.7")                                     # alt kanat
    ciz([(0.26, 0.3), (0.2, 0.2), (0.3, 0.19), (0.36, 0.28)], "D13.8")
    ciz([(0.29, 0.51), (0.12, 0.47), (0.12, 0.455), (0.3, 0.495)], "D13.0")                                 # bacaklar
    n.c_kutu((0, d / 2, H / 2), (W, d, H))
    n.bitir("", gorunus=[((0.15, 1, 0.1), 1), ((0.6, 1, 0.3), 1), ((0, 1, 0.05), 1.6, (0.1, 0, 0.45))], leylek=False)


@model
def Askilik01():
    """Ayaklı portmanto (1,55 m): üç ayak, gövde, tepede pirinç askılar."""
    n = Nesne("Askilik01")
    Hh = 1.55
    for k in range(3):
        a = 2 * math.pi * k / 3 + 0.5
        d = Vector((math.cos(a), math.sin(a), 0))
        n.boru([(0, 0, 0.18), tuple(d * 0.18 + Vector((0, 0, 0.08))), tuple(d * 0.3 + Vector((0, 0, 0.022)))], 0.022, "D3.12", kenar=5)
    n.torna([(0.03, 0.0), (0.03, 0.2), (0.022, 0.25), (0.022, Hh - 0.08), (0.04, Hh - 0.04), (0.0, Hh + 0.02)],
            ["D3.12", "D3.13", "D3.12", "D3.13", "D3.13"], kenar=8)
    n.halka(0.022, 0.04, 0.95, 1.0, "D3.13", kenar=8)
    for k in range(4):
        a = 2 * math.pi * k / 4
        d = Vector((math.cos(a), math.sin(a), 0))
        b = Vector((0, 0, Hh - 0.16))
        n.boru([tuple(b), tuple(b + d * 0.12 + Vector((0, 0, -0.03))), tuple(b + d * 0.17 + Vector((0, 0, 0.05)))], 0.01, "D11.10", kenar=5)
        n.kure(tuple(b + d * 0.17 + Vector((0, 0, 0.06))), 0.016, "D11.10", bol=1)
    n.c_kutu((0, 0, Hh / 2), (0.25, 0.25, Hh))
    n.bitir("", leylek=True)


@model
def Hali02():
    """Dikdörtgen desenli halı (2,6 x 1,7 m): kenar şeridi, baklava motifleri, saçaklar. Ofis ve çocuk odası."""
    n = Nesne("Hali02")
    W, D = 2.6, 1.7
    z = [0.0]

    def kat(P, h):
        z[0] += 0.002
        yuz(n, [(x, y, z[0] + 0.008) for x, y in P], h, (0, 0, 1))
    n.kutu((0, 0, 0.005), (W, D, 0.01), "D8.12")
    kat([(-W / 2 + 0.08, -D / 2 + 0.08), (W / 2 - 0.08, -D / 2 + 0.08), (W / 2 - 0.08, D / 2 - 0.08), (-W / 2 + 0.08, D / 2 - 0.08)], "D5.13")
    kat([(-W / 2 + 0.16, -D / 2 + 0.16), (W / 2 - 0.16, -D / 2 + 0.16), (W / 2 - 0.16, D / 2 - 0.16), (-W / 2 + 0.16, D / 2 - 0.16)], "D8.3")
    for s, r, h in ((1.0, 0.62, "D5.8"), (1.0, 0.45, "D8.13"), (1.0, 0.26, "D5.13"), (1.0, 0.1, "D8.2")):   # orta madalyon
        kat([(-r * 1.6, 0), (0, -r), (r * 1.6, 0), (0, r)], h)
    for sx in (-1, 1):                                                # kenar baklavaları
        for sy in (-1, 1):
            cx, cy, r = sx * 0.88, sy * 0.48, 0.13
            kat([(cx - r, cy), (cx, cy - r), (cx + r, cy), (cx, cy + r)], "D5.8")
    for sx in (-1, 1):                                                # saçaklar
        for k in range(14):
            y = -D / 2 + 0.08 + (D - 0.16) * k / 13
            x = sx * W / 2
            yuz(n, [(x, y - 0.015, 0.006), (x + sx * 0.09, y - 0.012, 0.004), (x + sx * 0.09, y + 0.012, 0.004), (x, y + 0.015, 0.006)],
                "D5.13", (0, 0, 1))
    n.bitir("", leylek=True)


def paket(n, c, b, renk, kurdele, don=0, fiyonk=True):
    """Kurdeleli hediye kutusu: kutu, iki çapraz kurdele şeridi, üstte fiyonk."""
    x, y, z = c
    with n.yer((x, y, z), (0, 0, don)):
        n.kutu((0, 0, b[2] / 2), b, renk, alt=False)
        n.kutu((0, 0, b[2] / 2 + 0.004), (b[0] + 0.01, 0.05, b[2] + 0.01), kurdele, alt=False)
        n.kutu((0, 0, b[2] / 2 + 0.004), (0.05, b[1] + 0.01, b[2] + 0.01), kurdele, alt=False)
        for s in ((-1, 1) if fiyonk else ()):
            n.kutu((s * 0.05, 0, b[2] + 0.03), (0.09, 0.03, 0.05), kurdele, don=(0, s * 25, 0))


# ---------------------------------------------------------------- Bebek eşyaları (z: oturduğu yüzey)
def battaniye(n, c, b, renkler, kurdele, don=0):
    """Katlanmış battaniye yığını, çevresinde ince kurdele."""
    with n.yer(c, (0, 0, don)):
        for i, r in enumerate(renkler):
            n.kutu((0.006 * (-1) ** i, 0, 0.03 + i * 0.06), (b[0] - 0.02 * (i % 2), b[1] - 0.015 * (i % 2), 0.062), r, pah=0.018)
        h = 0.06 * len(renkler)
        n.kutu((0, 0, h / 2 + 0.004), (0.045, b[1] + 0.014, h + 0.008), kurdele)


def battaniye_rulo(n, x, y, z, renkler):
    """Raf gözünde üst üste üç rulo battaniye; uçları öne bakar."""
    r = 0.072
    for (dx, dz), h in zip(((-r - 0.002, r), (r + 0.002, r), (0, r + r * 1.74)), renkler):
        n.silindir((x + dx, y - 0.15, z + dz), (x + dx, y + 0.15, z + dz), r, h, 9)
        n.silindir((x + dx, y + 0.148, z + dz), (x + dx, y + 0.155, z + dz), r * 0.55, "D13.7" if h != "D13.7" else "D10.13", 9)


def bez_yigini(n, x, y, z, kat, olcek=1.0):
    """Bebek bezi: kabarık beyaz bezler, ikişerli yığın."""
    with n.yer((x, y, z), (0, 0, 0), olcek):
        for s in (-1, 1):
            for i in range(kat):
                n.kutu((s * 0.095, 0, 0.032 + i * 0.064), (0.18, 0.25, 0.066), "D13.7", pah=0.024)
                n.kutu((s * 0.095, 0.118, 0.034 + i * 0.064), (0.12, 0.022, 0.03), ("D10.3", "D10.2")[i % 2], pah=0.004)


def biberon(n, x, y, z, renk):
    n.torna([(0.045, 0), (0.05, 0.015), (0.05, 0.08), (0.05, 0.115), (0.036, 0.135)], ["D13.7", "D13.7", "D13.11", "D13.11"], 10, (x, y, z), kapak=(True, True))
    n.torna([(0.043, 0.133), (0.043, 0.162), (0.03, 0.168)], renk, 10, (x, y, z), kapak=(True, True))
    n.torna([(0.024, 0.167), (0.012, 0.185), (0.014, 0.202), (0.0, 0.21)], "D12.11", 8, (x, y, z), kapak=(True, False))


def patik(n, x, y, z, renk, don=0):
    """Bir çift örgü patik; burunları öne bakar."""
    with n.yer((x, y, z), (0, 0, don)):
        for s in (-1, 1):
            n.kure((s * 0.055, 0.035, 0.034), 0.045, renk, 1, (0.9, 1.3, 0.76))
            n.torna([(0.037, 0.02), (0.036, 0.085), (0.044, 0.088), (0.044, 0.11), (0.03, 0.11), (0.028, 0.08), (0, 0.08)], [renk, "D13.7", "D13.7", "D13.7", "D13.7", "D13.7"], 9, (s * 0.055, -0.012, 0))


def cingirak(n, x, y, z, don=0):
    """Yatık çıngırak: iki renkli top, sap, halka."""
    with n.yer((x, y, z), (0, 0, don)):
        n.kure((0, 0.11, 0.055), 0.055, "D13.2", 2)
        n.torna([(0.058, -0.012), (0.058, 0.012)], "D13.0", 12, (0, 0.11, 0.055), (90, 0, 0))
        n.silindir((0, 0.06, 0.05), (0, -0.07, 0.022), 0.012, "D13.7", 6)
        n.boru([(math.cos(a) * 0.032, -0.1 + math.sin(a) * 0.032, 0.014) for a in [2 * math.pi * i / 10 for i in range(10)]], 0.011, "D13.4", 5, kapali=True)


def ayicik(n, x, y, z, boy):
    """Oturan küçük oyuncak ayı; boy: oturur yüksekliği."""
    with n.yer((x, y, z), (0, 0, 0), boy / 0.3):
        K, A, S = "D12.11", "D12.13", "D13.8"
        n.kure((0, 0, 0.082), 0.082, K, 2, (1, 0.9, 1)); n.kure((0, 0.03, 0.08), 0.058, A, 1, (1, 0.95, 1.05)); n.kure((0, 0.005, 0.215), 0.074, K, 2, (1.06, 0.95, 0.95))
        n.kure((0, 0.066, 0.2), 0.03, A, 1, (1.1, 0.8, 0.85)); n.kure((0, 0.09, 0.207), 0.009, S, 1)
        for s in (-1, 1):
            n.kure((s * 0.058, 0, 0.275), 0.026, K, 1, (1, 0.6, 1)); n.kure((s * 0.028, 0.068, 0.232), 0.008, S, 1)
            n.kure((s * 0.058, 0.085, 0.032), 0.032, K, 1, (0.95, 1.5, 0.98)); n.kure((s * 0.085, 0.03, 0.115), 0.026, K, 1, (0.8, 0.9, 1.9), (0, s * -28, 0))


def kundak(n, x, y, z, don=0):
    """Tablada hazırlanan kundak: yatık bohça, iki renkli bez, çapraz kurdele; yüz görünmez."""
    with n.yer((x, y, z), (0, 0, don)):
        n.kutu((0, 0, 0.006), (0.74, 0.5, 0.012), "D10.3")
        n.kure((0, 0, 0.125), 0.13, "D7.5", 2, (2.05, 1.0, 0.92))
        n.kure((0.19, 0, 0.13), 0.115, "D13.7", 2, (1.05, 1.02, 1.0))
        for u in (-0.1, 0.05):
            r = 0.13 * math.sqrt(max(0, 1 - (u / 0.2665) ** 2)) + 0.004
            n.torna([(r, -0.016), (r + 0.004, 0), (r, 0.016)], "D13.5", 14, (u, 0, 0.125), (0, 90, 0), olcek=(0.92, 1))
        for s in (-1, 1):
            n.kutu((0.05 + s * 0.045, 0, 0.262), (0.09, 0.035, 0.035), "D13.5", (0, s * -24, 0), pah=0.008)


@model
def DagitimMasasi01():
    """Paket dağıtım tezgâhı (yenisi, Safa Oturum 31: eskisi küçük ve rafları dayanaksızdı). 3,4 x 1,4 m, tabla 0,85 m;
    arkasında tablaya oturan güvercinlikli raf (2,25 m), altta boydan boya ikinci raf. Ön +Y."""
    n = Nesne("DagitimMasasi01", tohum=7)
    W, D, H = 3.4, 1.4, 0.85
    AH, AY = "D3.13", "D3.12"                                         # ahşap açık, koyu
    n.kutu((0, 0, H - 0.04), (W, D, 0.08), "D3.4", pah=0.02)           # tabla
    n.kutu((0, D / 2 - 0.05, H - 0.13), (W - 0.2, 0.04, 0.12), AY)     # ön kuşak
    for x in (-W / 2 + 0.1, 0, W / 2 - 0.1):                          # ayaklar ve alt raf kuşakları
        for y in (-D / 2 + 0.1, D / 2 - 0.1):
            n.kutu((x, y, (H - 0.08) / 2), (0.12, 0.12, H - 0.08), AY, alt=False)
        n.kutu((x, 0, 0.2), (0.08, D - 0.2, 0.08), AY)
    for y in (-D / 2 + 0.1, D / 2 - 0.1):
        n.kutu((0, y, 0.2), (W - 0.2, 0.08, 0.08), AY)
    n.kutu((0, 0, 0.26), (W - 0.24, D - 0.24, 0.04), "D3.3")           # alt raf
    # güvercinlikli raf: yan panolar ve arkalık tablaya oturur
    rz0, rz1, rd = H, 2.25, 0.42
    ry = -D / 2 + rd / 2
    for x in (-W / 2 + 0.05, W / 2 - 0.05):
        n.kutu((x, ry, (rz0 + rz1) / 2), (0.1, rd, rz1 - rz0), AH)
    n.kutu((0, -D / 2 + 0.02, (rz0 + rz1) / 2), (W - 0.1, 0.04, rz1 - rz0), AY)
    n.kutu((0, ry + 0.03, rz1 + 0.05), (W + 0.08, rd + 0.1, 0.1), AH, pah=0.02)   # taç
    raflar = [rz0 + 0.3, rz0 + 0.65, rz0 + 1.0]
    for z in raflar:
        n.kutu((0, ry, z), (W - 0.2, rd, 0.04), AH)
    for k in range(1, 6):                                             # bölmeler
        x = -W / 2 + 0.1 + (W - 0.2) * k / 6
        n.kutu((x, ry, (raflar[0] + rz1) / 2), (0.035, rd, rz1 - raflar[0]), AH)
    # bebek eşyaları (Oturum 46): raf gözlerinde, tablada ve alt rafta; her şey bir yüzeye oturur
    gx = lambda k: -W / 2 + 0.1 + (W - 0.2) * (k + 0.5) / 6
    PEMBE, MAVI, NANE, SARI, LILA, KR = "D10.2", "D10.3", "D10.4", "D10.13", "D10.5", "D13.7"
    z = raflar[0] + 0.02
    battaniye_rulo(n, gx(0), ry + 0.03, z, [PEMBE, KR, MAVI]); bez_yigini(n, gx(1), ry + 0.03, z, 3); biberon(n, gx(2) - 0.1, ry + 0.05, z, MAVI)
    biberon(n, gx(2) + 0.08, ry + 0.02, z, PEMBE); battaniye(n, (gx(3), ry + 0.02, z), (0.38, 0.3), [SARI, KR, NANE], "D13.0")
    patik(n, gx(4), ry + 0.06, z, PEMBE); battaniye_rulo(n, gx(5), ry + 0.03, z, [NANE, SARI, KR])
    z = raflar[1] + 0.02
    battaniye(n, (gx(0), ry + 0.02, z), (0.38, 0.3), [MAVI, KR, LILA], "D13.5"); patik(n, gx(1), ry + 0.06, z, MAVI); battaniye_rulo(n, gx(2), ry + 0.03, z, [LILA, PEMBE, KR])
    bez_yigini(n, gx(3), ry + 0.03, z, 2); ayicik(n, gx(4), ry + 0.02, z, 0.22); biberon(n, gx(5) - 0.09, ry + 0.02, z, NANE); biberon(n, gx(5) + 0.09, ry + 0.05, z, SARI)
    z = raflar[2] + 0.02
    bez_yigini(n, gx(0), ry + 0.03, z, 3); battaniye_rulo(n, gx(1), ry + 0.03, z, [KR, SARI, PEMBE]); battaniye(n, (gx(2), ry + 0.02, z), (0.38, 0.3), [NANE, KR, PEMBE], "D13.2")
    biberon(n, gx(3), ry + 0.04, z, PEMBE); battaniye_rulo(n, gx(4), ry + 0.03, z, [MAVI, KR, NANE]); patik(n, gx(5), ry + 0.06, z, SARI)
    # tabla: hazırlanan kundak, katlı battaniye, biberonlar, çıngırak, bir kurdeleli kutu
    kundak(n, -1.05, 0.2, H, 12); battaniye(n, (0.62, 0.24, H), (0.46, 0.36), [PEMBE, KR, MAVI, KR], "D13.0", 8); ayicik(n, 1.38, 0.2, H, 0.3)
    biberon(n, 0.98, 0.34, H, MAVI); biberon(n, 1.1, 0.24, H, SARI); cingirak(n, -0.42, 0.32, H, 35); patik(n, 0.26, 0.14, H, NANE, 20)
    # alt raf: bez yığınları ve büyük kutular
    bez_yigini(n, -1.15, 0.02, 0.28, 2, 1.45); bez_yigini(n, -0.68, 0.06, 0.28, 2, 1.45); bez_yigini(n, 1.18, 0.0, 0.28, 2, 1.45)
    paket(n, (0.42, 0.02, 0.28), (0.5, 0.4, 0.3), SARI, "D13.5", 6, False); battaniye(n, (-0.2, 0.05, 0.28), (0.4, 0.34), [LILA, KR, MAVI], "D13.7")
    # kurdele makarası ve etiket kâğıtları
    n.torna([(0.0, 0.0), (0.1, 0.0), (0.1, 0.02), (0.07, 0.02), (0.07, 0.1), (0.1, 0.1), (0.1, 0.12), (0.0, 0.12)],
            ["D3.13", "D3.13", "D13.0", "D13.0", "D13.0", "D3.13", "D3.13"], kenar=8, c=(-0.1, 0.35, H + 0.1), don=(90, 0, 0))
    for i in range(3):
        n.kutu((0.05 + i * 0.03, 0.45 - i * 0.02, H + 0.003 + i * 0.002), (0.18, 0.12, 0.004), "D13.7", don=(0, 0, 8 * i - 8))
    n.c_kutu((0, 0, H / 2), (W, D, H))
    n.c_kutu((0, ry, (rz0 + rz1) / 2 + 0.05), (W, rd, rz1 - rz0 + 0.1))
    n.bitir("", gorunus=[((0.45, 1, 0.5), 1.1), ((-0.8, 0.7, 0.6), 1.1), ((0, 1, 0.3), 1.0)], leylek=True)


@model
def KumandaPaneli01():
    """Eski model 1,4 ölçekte (2,17 x 1,25 x 1,99 m; Safa Oturum 31: biraz büyüsün)."""
    n = Nesne("KumandaPaneli01")
    with n.yer((0, 0, 0), (0, 0, 0), 1.4):
        n.fbx(os.path.join(BEGENDIM, "KumandaPaneli01.fbx"), carpisma=False)
    n.c_kutu((0, 0, 1.0), (2.17, 1.25, 2.0))
    n.bitir("", leylek=True)


# kabloların bağlandığı makine yerleri (salon düzeniyle birlikte; pivot salonun ortası)
# Kablolar: (başlangıç, ara noktalar, bitiş, yarıçap, renk). Uç, ("Makine", salondaki yakın nokta) ise makinenin yüzeyine takılı
# bir prizden çıkar (hata notu 10, Oturum 44); sayı ise KUTULAR'daki duvar kutusudur. Ara noktalar yerdedir.
KABLOLAR = [
    (("KumandaPaneli01", (-0.6, 3.6, 0.45)), [(-1.0, 3.2)], ("BantKapagi01@-3.6", (-2.9, 2.3, 0.4)), 0.04, "D13.8"),
    (("KumandaPaneli01", (-0.6, 3.9, 0.7)), [(-0.75, 4.1)], ("DisliMakine01", (-0.9, 3.7, 0.6)), 0.05, "D11.0"),
    (("KumandaPaneli01", (0.4, 2.4, 0.4)), [(-0.6, 2.4), (-3.6, 2.75)], ("BesikMakinesi01", (-5.6, 2.2, 0.85)), 0.035, "D13.0"),
    (("KumandaPaneli01", (1.3, 5.0, 0.4)), [(1.7, 6.0), (2.4, 10.0)], 0, 0.05, "D11.0"),
    (("KumandaPaneli01", (2.6, 3.8, 0.6)), [(2.6, 5.8), (2.95, 9.8)], 0, 0.04, "D13.2"),
    (("BesikMakinesi01", (-8.0, -0.4, 0.85)), [(-8.6, -2.6), (-9.6, -7.0)], 2, 0.06, "D11.0"),
    (("BesikMakinesi01", (-8.6, -0.4, 0.85)), [(-9.4, -2.4), (-10.6, -6.0)], ("BuharMotoru01", (-12.45, -8.0, 0.7)), 0.05, "D13.8"),
    (("BantKapagi01@-3.6", (-3.2, -0.6, 0.5)), [(-3.0, -3.0), (-2.6, -9.0)], 1, 0.05, "D13.8"),
    (("BuharMotoru01", (-15.2, -9.5, 1.3)), [(-15.3, -9.2)], ("BuharKazani01", (-16.2, -9.0, 0.9)), 0.06, "D11.0"),
    (("BantKapagi01@13.4", (13.4, -0.6, 0.5)), [(14.4, -0.8), (18.0, 0.9)], 3, 0.05, "D13.8"),
    (("BantKapagi01@13.4", (13.0, 2.6, 0.45)), [(11.0, 2.7), (6.0, 3.2)], ("KumandaPaneli01", (2.6, 3.3, 0.35)), 0.045, "D11.0"),
    (("BuharKazani01", (-20.6, -8.1, 3.2)), None, 4, 0.05, "D13.8"),
    (("BesikMakinesi01", (-7.2, -0.6, 4.3)), None, 5, 0.045, "D11.0"),
]
KUTULAR = [(2.9, 13.0, 3.95, 180), (-2.5, -13.0, 4.55, 0), (-10.1, -13.0, 4.55, 0), (22.0, 1.3, 4.55, 90),
           (-22.0, -8.3, 4.65, -90), (-8.9, -13.0, 6.85, 0)]


def yerlesim_agaci():
    """IcMekanYerlesim.json'daki makinelerin salondaki yüzeyleri: {ad: BVHTree}; aynı model birden çoksa ad@x."""
    import json
    from mathutils.bvhtree import BVHTree
    J = json.load(open(os.path.join(KOK, "Kaynak", "Dunya", "IcMekanYerlesim.json"), encoding="utf-8"))["FabrikaIc"]["Ortak"]
    ist = {(u[0].split("@") + [""])[0] for k in KABLOLAR for u in (k[0], k[2]) if not isinstance(u, int)}
    agac = {}
    for s in J:
        if s["ad"] not in ist:
            continue
        yol = next(y for y in (os.path.join(k, s["ad"] + ".fbx") for k in KAYNAKLAR) if os.path.exists(y))
        M = Matrix.Translation(s["yer"]) @ Matrix.Rotation(math.radians(s["aci"]), 4, 'Z')
        P, Y = [], []
        for ad, (p, y, _) in fbx_oku(yol).items():
            if ad.endswith("_Carpisma") or "_" in ad:                 # dönen parçaya priz takılmaz
                continue
            k = len(P)
            P += [M @ Vector(q) for q in p]
            Y += [tuple(i + k for i in f) for f in y]
        a = BVHTree.FromPolygons(P, Y)
        agac.setdefault(s["ad"], a)
        agac["%s@%g" % (s["ad"], s["yer"][0])] = a
    return agac


KAYNAKLAR = [CIKTI, os.path.join(os.path.dirname(CIKTI), "..", "Begendim")]


def egri(P, adim=0.6):
    """Catmull-Rom: noktalardan yumuşak yol; düz uzun parçalar az noktayla geçer."""
    P = [Vector(p) for p in P]
    Q = [P[0]]
    for i in range(len(P) - 1):
        a, b = P[max(i - 1, 0)], P[i]
        c, d = P[i + 1], P[min(i + 2, len(P) - 1)]
        k = max(1, min(6, round((c - b).length / adim)))
        if (c - b).length > 3:
            k = 3
        for j in range(1, k + 1):
            t = j / k
            Q.append(0.5 * ((2 * b) + (-a + c) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (-a + 3 * b - 3 * c + d) * t ** 3))
    return Q


@model
def FabrikaKablolari01():
    """Makinelerden yere, oradan duvara ve duvardaki dağıtım kutularına giden kablolar. Pivot salonun ortası
    (FabrikaIc ile aynı yere konur); makinelerin salondaki yerine göre çekilmiştir."""
    n = Nesne("FabrikaKablolari01")
    agac = yerlesim_agaci()

    def uc(u, r, renk):
        """Kablonun ucu: makine yüzeyindeki priz ya da duvar kutusunun altı. [uçtan dışa noktalar]"""
        if isinstance(u, int):
            x, y, z, d = KUTULAR[u]
            ic = Vector((math.cos(math.radians(d + 90)), math.sin(math.radians(d + 90)), 0))
            k = Vector((x, y, z - 0.29)) + ic * 0.12
            if k.z > 6 or u == 4:
                return [k, k - Vector((0, 0, 0.35)) + ic * 0.15]
            for zz in (1.0, 2.2, 3.2):                                 # duvara tırmanan kısım: kelepçeler
                n.kutu((k.x - ic.x * 0.05, k.y - ic.y * 0.05, zz), (0.16, 0.14, 0.06) if abs(ic.y) > 0.5 else (0.14, 0.16, 0.06), "D11.3")
            return [k, Vector((k.x, k.y, 0.35)), Vector((k.x, k.y, 0.12)) + ic * 0.12]
        yer, nrm, _, uzak = agac[u[0]].find_nearest(Vector(u[1]))
        if (Vector(u[1]) - yer).dot(nrm) < 0:
            nrm = -nrm
        print("  priz %-20s %s uzaklik %.2f" % (u[0], tuple(round(c, 2) for c in yer), uzak))
        q = nrm.to_track_quat('Z', 'Y').to_euler()
        don = tuple(math.degrees(c) for c in q)
        n.kutu(tuple(yer + nrm * 0.02), (0.2, 0.2, 0.07), "D11.4", don=don, pah=0.015)       # priz kutusu yüzeye gömülü
        n.silindir(tuple(yer + nrm * 0.03), tuple(yer + nrm * 0.12), r * 1.6, "D11.10", 6)
        return [yer + nrm * 0.05, yer + nrm * 0.26]
    for a, ara, b, r, h in KABLOLAR:
        A, B = uc(a, r, h), uc(b, r, h)
        if ara is None:                                               # havadan giden kablo: ortası hafif sarkar
            o = (A[-1] + B[-1]) / 2 - Vector((0, 0, 0.25))
            P = A + [o] + B[::-1]
        else:
            P = A + [Vector((x, y, r)) for x, y in ara] + B[::-1]
        Q = egri(P)
        for q in Q:                                                   # yerdekiler yere değsin
            q.z = max(q.z, r)
        n.boru([tuple(q) for q in Q], r, h, kenar=5)
    for x, y, z, d in KUTULAR:                                        # duvardaki dağıtım kutuları
        with n.yer((x, y, z), (0, 0, d)):
            n.kutu((0, 0.09, 0), (0.5, 0.18, 0.6), "D11.3", pah=0.02)
            n.kutu((0, 0.185, 0.05), (0.4, 0.02, 0.4), "D11.4")
            n.kutu((0.12, 0.2, -0.18), (0.05, 0.03, 0.08), "D11.10")
    n.bitir("", gorunus=[((0.3, 0.7, 0.8), 1.0), ((-0.5, -0.6, 0.8), 1.0), ((0, 0.01, 1), 1.0)], leylek=False)


# ---------------------------------------------------------------- Düzeltilen modeller
@model
def MudurMasasi01():
    """Eski model; oturulan (çekmeceli, +Y) tarafta diz boşluğunu kapatan panel silindi. Boşluğun yanları, tavanı ve
    karşıdaki ziyaretçi paneli modelde zaten var."""
    n = Nesne("MudurMasasi01")
    n.fbx(os.path.join(BEGENDIM, "MudurMasasi01.fbx"))
    def panel(f):                                                     # çekmeceli (+Y) taraftaki dolu panel ve içindeki tabla
        P = [v.co for v in f.verts]
        xs = max(abs(p.x) for p in P)
        return all(0.37 <= p.y <= 0.451 and 0.06 <= p.z <= 0.651 for p in P) and xs <= 0.41 and abs(xs - 0.35) > 0.01
    n.sil([f for f in n.bm.faces if panel(f)])
    tek = [v for v in n.bm.verts if not v.link_faces]
    bmesh.ops.delete(n.bm, geom=tek, context='VERTS')
    n.bitir("", gorunus=[((0.3, 1, 0.35), 1), ((-0.8, 0.6, 0.6), 1), ((0.6, -1, 0.45), 1)], leylek=True)


@model
def Caydanlik01():
    """Eski model; tel gibi ince kulp kalın bir kulpla değiştirildi."""
    n = Nesne("Caydanlik01")
    n.fbx(os.path.join(BEGENDIM, "Caydanlik01.fbx"))
    uvk = n.uv
    kulp = []
    for f in n.bm.faces:
        u = sum(l[uvk].uv.x for l in f.loops) / len(f.loops)
        v = sum(l[uvk].uv.y for l in f.loops) / len(f.loops)
        if int((1 - v) * 16) == 11 and f.calc_center_median().z > 0.2:
            kulp.append(f)
    P = [v.co.copy() for f in kulp for v in f.verts]
    renk_uv = kulp[0].loops[0][uvk].uv.copy() if kulp else None
    xa, xb = min(p.x for p in P), max(p.x for p in P)
    za, zb = min(p.z for p in P), max(p.z for p in P)
    ym = sum(p.y for p in P) / len(P)
    n.sil(kulp)
    tek = [v for v in n.bm.verts if not v.link_faces]
    bmesh.ops.delete(n.bm, geom=tek, context='VERTS')
    yol = []
    for i in range(7):
        t = math.pi * i / 6
        yol.append(((xa + xb) / 2 - math.cos(t) * (xb - xa) / 2, ym, za + math.sin(t) * (zb - za)))
    yol[0] = (yol[0][0], yol[0][1], yol[0][2] - 0.012)
    yol[-1] = (yol[-1][0], yol[-1][1], yol[-1][2] - 0.012)
    fs = n.boru(yol, 0.012, "D11.2", kenar=5)
    if renk_uv:
        for f in fs:
            for l in f.loops:
                l[uvk].uv = renk_uv
    print("KULP", len(kulp), round(xa, 3), round(xb, 3), round(za, 3), round(zb, 3))
    n.bitir("", leylek=False)


calistir()
