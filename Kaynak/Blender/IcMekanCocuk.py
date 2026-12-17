# Storky · Villamar çocuk odası (Oturum 31): insan ölçeğinde oda kabuğu ve eşyalar. Yalnızca çizgi roman panelleri için
# fotoğraf seti; oyuncu girmez. Plan: Others/Storky-Others/IcMekanPlani.md (bölüm 4.4, 6 Aşama 5).
#
# Çalıştırma (arka planda, canlı oturuma dokunmaz):
#   blender -b --factory-startup -P Kaynak/Blender/IcMekanCocuk.py -- [Ad1 Ad2 ...] [--onizlemesiz]
# Çıktı: Others/Storky-Others/Modeller/KararAlinmadi/2026-12-17/ (FBX + önizleme), .blend'ler _Blend/ içinde.
#
# Oda 3,8 x 3,4 m, tavan 2,7 m. Pencere arka (-Y) duvarda yatağın başının üstünde, kapı ön (+Y) duvarda sağda.
# Duvarlar tek yüzlü, içe bakar. Pivot zeminin ortası.

exec(open(r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\Kaynak\Blender\KaliteKiti.py", encoding="utf-8").read())

CIKTI = r"C:\Users\SafaMaras\Documents\Others\Storky-Others\Modeller\KararAlinmadi\2026-12-17"
TARIH = "2026-12-17"
BEGENDIM = r"C:\Users\SafaMaras\Documents\Others\Storky-Others\Modeller\Begendim"


# ---------------------------------------------------------------- Ölçüler ve renkler
GX, GY, YUK = 3.8, 3.4, 2.7
PENCERE = (-0.6, 0.95, 0.9, 1.15)      # x, eşik, genişlik, boy (arka duvar)
KAPI = (1.0, 0.9, 2.1)                 # x, genişlik, boy (ön duvar; yerel x = -dünya x)
SIVA, AHSAP, AHSAP_K, BEYAZ = "D7.2", "D3.4", "D3.2", "D7.4"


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


def supurgelik(n, a, b, bosluk=None):
    """Yerel x ekseni boyunca a'dan b'ye ahşap süpürgelik (+y odaya); bosluk=(x0, x1) kapı için kesilir."""
    parca = [(a, b)] if not bosluk else [(a, bosluk[0]), (bosluk[1], b)]
    for x0, x1 in parca:
        if x1 - x0 > 0.02:
            n.kutu(((x0 + x1) / 2, 0.012, 0.06), (x1 - x0, 0.024, 0.12), AHSAP_K, alt=False)


# ---------------------------------------------------------------- Oda kabuğu
@model
def CocukOdasiIc():
    n = Nesne("CocukOdasiIc", tohum=4)
    hx, hy = GX / 2, GY / 2
    # zemin: derz rengi taban üstünde pişmiş toprak karolar
    yuz(n, [(-hx, -hy, 0), (hx, -hy, 0), (hx, hy, 0), (-hx, hy, 0)], "D8.11", (0, 0, 1))
    K, d = 0.4, 0.012
    nx, ny = math.ceil(GX / K), math.ceil(GY / K)
    for i in range(nx):
        for j in range(ny):
            x0, y0 = -hx + i * K + d, -hy + j * K + d
            x1, y1 = min(x0 + K - 2 * d, hx), min(y0 + K - 2 * d, hy)
            renk = n.rng.choice(("D8.13", "D8.13", "D8.14", "D8.12"))
            yuz(n, [(x0, y0, 0.003), (x1, y0, 0.003), (x1, y1, 0.003), (x0, y1, 0.003)], renk, (0, 0, 1))
    px, pz, pw, ph = PENCERE
    kx, kw, kh = KAPI
    # duvarlar: yerel +y odaya bakar
    duvarlar = [((0, -hy, 0), 0, GX, [(px, pz, pw, ph, False)], None),          # arka, pencereli
                ((0, hy, 0), 180, GX, [(-kx, 0.0, kw, kh, False)], (-kx - kw / 2, -kx + kw / 2)),   # ön, kapılı
                ((-hx, 0, 0), -90, GY, [], None),                               # sol
                ((hx, 0, 0), 90, GY, [], None)]                                 # sağ
    for konum, aci, L, delik, bosluk in duvarlar:
        with n.yer(konum, (0, 0, aci)):
            n.duvar(-L / 2, L / 2, 0, YUK, delik, SIVA, derin=0.32, cam=None, pervaz=SIVA)
            supurgelik(n, -L / 2, L / 2, bosluk)
            n.kutu((0, 0.05, YUK - 0.09), (L, 0.1, 0.18), AHSAP_K)           # tavan kenarındaki kiriş kuşağı
    # pencere: kasa, orta kayıt, yatay kayıt, iç denizlik; cam ayrı parça
    with n.yer((0, -hy, 0), (0, 0, 0)):
        y = -0.22
        for s in (-1, 1):
            n.kutu((px + s * (pw / 2 - 0.035), y, pz + ph / 2), (0.07, 0.07, ph), BEYAZ)
            n.kutu((px, y, pz + (0.035 if s < 0 else ph - 0.035)), (pw, 0.07, 0.07), BEYAZ)
        n.kutu((px, y, pz + ph / 2), (0.05, 0.06, ph - 0.1), BEYAZ)
        for xx in (px - pw / 4, px + pw / 4):
            n.kutu((xx, y, pz + ph * 0.62), (pw / 2 - 0.06, 0.05, 0.04), BEYAZ)
        n.kutu((px, 0.03, pz - 0.025), (pw + 0.14, 0.4 - 0.08, 0.05), AHSAP)
        n.parca("CocukOdasiIc_Pencere")
        yuz(n, [(px - pw / 2, -0.25, pz), (px + pw / 2, -0.25, pz), (px + pw / 2, -0.25, pz + ph), (px - pw / 2, -0.25, pz + ph)],
            "D11.14", (0, 1, 0))
        n.govde()
    # kapı: tahta kanat (dört göğüs), kasa, kulp
    with n.yer((0, hy, 0), (0, 0, 180)):
        x = -kx
        yuz(n, [(x - kw / 2, -0.2, 0), (x + kw / 2, -0.2, 0), (x + kw / 2, -0.2, kh), (x - kw / 2, -0.2, kh)], AHSAP, (0, 1, 0))
        for zz in (0.45, 1.45):
            for s in (-1, 1):
                n.kutu((x + s * 0.2, -0.19, zz), (0.3, 0.02, 0.7 if zz < 1 else 0.85), AHSAP_K, pah=0.008)
        for s in (-1, 1):
            n.kutu((x + s * (kw / 2 + 0.04), 0.012, (kh + 0.08) / 2), (0.08, 0.024, kh + 0.08), AHSAP_K)
        n.kutu((x, 0.012, kh + 0.04), (kw + 0.16, 0.024, 0.08), AHSAP_K)
        n.kutu((x, -0.1, 0.01), (kw, 0.22, 0.02), AHSAP_K)               # eşik: duvar kalınlığını kapatır
        n.torna([(0.0, 0.0), (0.012, 0.0), (0.012, 0.03), (0.03, 0.045), (0.025, 0.07), (0.0, 0.075)], "D11.10",
                kenar=8, c=(x + kw / 2 - 0.1, -0.2, 1.0), don=(-90, 0, 0))
    # tavan ve kirişler
    yuz(n, [(-hx, -hy, YUK), (hx, -hy, YUK), (hx, hy, YUK), (-hx, hy, YUK)], "D7.3", (0, 0, -1))
    for x in (-1.1, 0.0, 1.1):
        n.kutu((x, 0, YUK - 0.09), (0.14, GY, 0.18), AHSAP_K, ust=AHSAP_K)
    # çarpışma
    n.c_kutu((0, 0, -0.1), (GX + 0.4, GY + 0.4, 0.2))
    for c, b in (((0, hy + 0.1, YUK / 2), (GX + 0.4, 0.2, YUK)), ((0, -hy - 0.1, YUK / 2), (GX + 0.4, 0.2, YUK)),
                 ((-hx - 0.1, 0, YUK / 2), (0.2, GY, YUK)), ((hx + 0.1, 0, YUK / 2), (0.2, GY, YUK)),
                 ((0, 0, YUK + 0.1), (GX + 0.4, GY + 0.4, 0.2))):
        n.c_kutu(c, b)
    n.bitir("", gorunus=[((0.6, 0.8, 1.0), 1.15), ((-0.7, -0.6, 1.0), 1.15), ((0.02, 0.03, 1), 1.05)],
            leylek=False, zemin=False)


# ---------------------------------------------------------------- Eşyalar
def yatak(ad, yama, tohum):
    """Tek kişilik ahşap çocuk yatağı (0,95 x 1,9 m): topuzlu dikmeler, çıtalı başlık, yamalı yorgan. Baş -Y, ayak +Y."""
    n = Nesne(ad, tohum=tohum)
    W, L = 0.95, 1.9
    hx, hy = W / 2, L / 2
    for y, boy in ((-hy + 0.03, 0.95), (hy - 0.03, 0.68)):           # dikmeler ve topuzlar
        for s in (-1, 1):
            n.kutu((s * (hx - 0.03), y, boy / 2), (0.06, 0.06, boy), AHSAP, pah=0.008)
            n.torna([(0.0, 0.0), (0.03, 0.0), (0.04, 0.03), (0.03, 0.06), (0.0, 0.07)], AHSAP, kenar=6, c=(s * (hx - 0.03), y, boy))
    for y, alt, ust in ((-hy + 0.03, 0.4, 0.88), (hy - 0.03, 0.36, 0.62)):  # başlık ve ayaklık
        n.kutu((0, y, ust), (W - 0.06, 0.05, 0.06), AHSAP, pah=0.008)
        n.kutu((0, y, alt), (W - 0.06, 0.04, 0.05), AHSAP)
        for k in range(5):
            x = -hx + 0.03 + (W - 0.06) * (k + 1) / 6
            n.kutu((x, y, (alt + ust) / 2), (0.035, 0.025, ust - alt), AHSAP_K)
    for s in (-1, 1):                                                 # yan kayıtlar
        n.kutu((s * (hx - 0.025), 0, 0.29), (0.04, L - 0.1, 0.12), AHSAP)
    n.kutu((0, 0, 0.36), (W - 0.1, L - 0.1, 0.16), "D13.7", pah=0.03)   # şilte (üstü 0,44)
    n.kutu((0, -hy + 0.3, 0.5), (0.6, 0.34, 0.13), "D5.13", pah=0.05)    # yastık
    # yamalı yorgan: şiltenin üstünde, kenarlardan yan kayıtların üstüne kadar sarkar
    xs = [-0.47, -0.45, -0.33, -0.2, -0.07, 0.07, 0.2, 0.33, 0.45, 0.47]
    NI = 10
    izgara = []
    for i in range(NI):
        y = -hy + 0.5 + (L - 0.52) * i / (NI - 1)
        s = []
        for j, x in enumerate(xs):
            kenar = j in (0, len(xs) - 1)
            z = 0.37 if kenar else 0.46 + 0.012 * math.sin(i * 1.3 + j * 2.1)
            if i == NI - 1:
                z = min(z, 0.44)
            s.append((x, y, z))
        izgara.append(s)
    son = izgara[-1]                                                  # ayak ucunda aşağı sarkan kenar
    izgara.append([(x, y + 0.03, 0.34) for x, y, z in son])
    r = n.rng
    tablo = {}

    def yorgan(i, j):
        if i == 0:
            return "D13.7"                                            # dönük çarşaf
        if (i, j) not in tablo:
            tablo[(i, j)] = r.choice(yama)
        return tablo[(i, j)]
    n.bez(izgara, yorgan, kal=0.02)
    n.c_kutu((0, 0, 0.25), (W, L, 0.5))
    n.c_kutu((0, -hy + 0.03, 0.5), (W, 0.08, 0.95))
    n.bitir("", gorunus=[((0.7, 0.8, 0.7), 1.0), ((-0.8, -0.5, 0.8), 1.0), ((0.05, 0.1, 1), 1.0)], leylek=False)


@model
def CocukYatagi01():
    """Kızın yatağı (açılış sahnesi): sıcak ve canlı renkli yamalar."""
    yatak("CocukYatagi01", ["D13.0", "D13.1", "D13.2", "D13.3", "D13.4", "D13.5", "D13.6", "D13.9", "D10.4", "D10.1"], 11)


@model
def CocukYatagi02():
    """Timmy'nin yatağı (M5 sonu): aynı yatak, mavi ve yeşil ağırlıklı yamalar; oda aynı set olduğu için ayırt edici."""
    yatak("CocukYatagi02", ["D13.3", "D13.4", "D13.5", "D13.10", "D13.11", "D13.12", "D9.4", "D9.9", "D13.2"], 12)


@model
def Gardirop02():
    """Gardirop01'in kapakları ahşap boyanmış hâli (çocuk odası, konsepteki gibi ahşap gardırop)."""
    n = Nesne("Gardirop02")
    n.fbx(os.path.join(BEGENDIM, "Gardirop01.fbx"), carpisma=False)
    hedef = hucre_uv("D3.4")
    for f in n.bm.faces:
        u = sum(l[n.uv].uv.x for l in f.loops) / len(f.loops)
        v = sum(l[n.uv].uv.y for l in f.loops) / len(f.loops)
        if (int((1 - v) * 16), int(u * 16)) == (10, 4):               # nane yeşili kapaklar
            for l in f.loops:
                l[n.uv].uv = hedef
    n.c_kutu((0, 0, 0.95), (1.27, 0.85, 1.9))
    n.bitir("", leylek=False)


@model
def OyuncakTekne01():
    """Tahta oyuncak yelkenli (~0,3 m), Timmy'nin odası için. Boyu X ekseninde, pivot tabanın ortası."""
    n = Nesne("OyuncakTekne01")
    T = [(-0.14, -0.05), (0.05, -0.055), (0.15, 0.0), (0.05, 0.055), (-0.14, 0.05)]
    P = [(x, y, 0.09) for x, y in T] + [(x * 0.8 + 0.01, y * 0.6, 0.0) for x, y in T]
    k = len(T)
    Y = [(i + k, (i + 1) % k + k, (i + 1) % k, i) for i in range(k)] + [tuple(range(2 * k - 1, k - 1, -1)), tuple(range(k))]
    n.ag(P, Y, lambda i: "D3.4" if i == k + 1 else ("D13.0" if i < k else "D13.12"))
    n.kutu((-0.02, 0, 0.1), (0.07, 0.07, 0.025), "D13.7")               # kamara
    n.silindir((-0.02, 0, 0.09), (-0.02, 0, 0.36), 0.008, "D3.2", kenar=5)
    n.yaprak([(-0.012, 0, 0.13), (-0.012, 0, 0.34), (0.11, 0, 0.13)], "D13.7")
    n.yaprak([(-0.028, 0, 0.14), (-0.028, 0, 0.3), (-0.12, 0, 0.14)], "D13.7")
    n.yaprak([(-0.02, 0, 0.36), (-0.02, 0, 0.33), (0.03, 0, 0.345)], "D13.2")
    n.bitir("", gorunus=[((0.4, 1, 0.4), 1.0), ((-0.8, 0.6, 0.5), 1.0), ((0, 1, 0.1), 1.0)], leylek=False)

@model
def Ayicik01():
    """Oturan oyuncak ayı (~0,34 m): gövde, baş, kulaklar, burun, kol ve bacaklar. Yüzü +Y."""
    n = Nesne("Ayicik01")
    TUY, ACIK, GOZ = "D3.5", "D5.4", "D13.8"
    n.kure((0, 0, 0.11), 0.095, TUY, bol=1, olcek=(1, 0.85, 1.1))
    n.kure((0, 0.03, 0.12), 0.06, ACIK, bol=1, olcek=(1, 0.6, 1.1))   # karın
    n.kure((0, 0.0, 0.26), 0.075, TUY, bol=1)
    n.kure((0, 0.065, 0.245), 0.032, ACIK, bol=1, olcek=(1, 0.8, 0.8))  # burun bölgesi
    n.kure((0, 0.093, 0.252), 0.011, GOZ, bol=0)
    for s in (-1, 1):
        n.kure((s * 0.028, 0.062, 0.285), 0.009, GOZ, bol=0)          # gözler
        n.torna([(0.0, 0.0), (0.03, 0.0), (0.03, 0.012), (0.0, 0.02)], [TUY, ACIK, ACIK], kenar=8,
                c=(s * 0.055, -0.005, 0.315), don=(80, 0, s * 30))      # kulaklar
        n.silindir((s * 0.07, 0.0, 0.17), (s * 0.1, 0.05, 0.08), 0.03, TUY, kenar=6, r2=0.026)   # kollar
        n.silindir((s * 0.05, 0.02, 0.04), (s * 0.06, 0.13, 0.035), 0.035, TUY, kenar=6)        # bacaklar
        n.torna([(0.0, 0.0), (0.034, 0.0), (0.0, 0.004)], ACIK, kenar=6, c=(s * 0.06, 0.13, 0.035), don=(-90, 0, 0))  # tabanlar
    n.bitir("", gorunus=[((0.4, 1, 0.3), 1.0), ((-0.7, 0.6, 0.4), 1.0), ((0, 1, 0.1), 1.0)], leylek=False)


@model
def Raf01():
    """Duvar rafı (0,7 m): tahta, iki konsol, kitaplar, küçük çerçeve ve bir vazo. Pivot duvar tarafı alt orta, yüz +Y."""
    n = Nesne("Raf01", tohum=3)
    n.kutu((0, 0.11, 0.22), (0.7, 0.22, 0.025), AHSAP, pah=0.005)
    for s in (-1, 1):
        n.kutu((s * 0.25, 0.012, 0.13), (0.03, 0.024, 0.2), AHSAP_K)
        n.boru([(s * 0.25, 0.02, 0.05), (s * 0.25, 0.18, 0.205)], 0.012, AHSAP_K, kenar=4)
    x = -0.3
    for k, (w, h, renk) in enumerate(((0.035, 0.18, "D13.5"), (0.03, 0.16, "D13.0"), (0.04, 0.19, "D13.3"), (0.03, 0.15, "D13.2"))):
        n.kutu((x + w / 2, 0.11, 0.2325 + h / 2), (w, 0.13, h), renk)
        x += w + 0.004
    n.kutu((x + 0.05, 0.1, 0.2325 + 0.07), (0.13, 0.12, 0.03), "D13.6", don=(0, 70, 0))   # devrik kitap
    with n.yer((0.13, 0.12, 0.2325), (-10, 0, -8)):                   # küçük çerçeve
        n.kutu((0, 0, 0.07), (0.12, 0.015, 0.14), AHSAP_K)
        n.kutu((0, 0.009, 0.07), (0.09, 0.004, 0.11), "D13.11")
        n.kutu((0, 0.012, 0.045), (0.09, 0.004, 0.05), "D0.3")
    n.torna([(0.0, 0.0), (0.03, 0.0), (0.04, 0.04), (0.025, 0.09), (0.03, 0.11), (0.0, 0.11)], "D8.13", kenar=8,
            c=(0.28, 0.11, 0.2325))
    n.bitir("", gorunus=[((0.3, 1, 0.3), 1.0), ((-0.6, 0.8, 0.5), 1.0), ((0, 1, 0.1), 1.0)], leylek=False)


calistir()
