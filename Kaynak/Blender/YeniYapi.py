# Storky · Büyük yapılar: köprüler, liman kemeri, belediye, çan kulesi, yıkık değirmen, kazıklı evler (Oturum 26).
# Çalıştırma: blender -b --factory-startup -P YeniYapi.py -- [Ad1 Ad2 ...]
#
# Köprüler +Y boyunca uzanır (plandaki yaw yol yönüdür). Pivot: yol ucunun seviyesi (z = 0), köprünün ortası.
# Ölçülen su seviyesi: East Road -1,4 · Garden Lane -2,5 · Feather Street -1,2 · Beach Promenade -3,4 m.
exec(open(r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\Kaynak\Blender\KaliteKiti.py", encoding="utf-8").read())

KUMTASI = ["D6.7", "D6.8", "D6.9"]
SICAK = ["D7.12", "D7.13", "D6.8", "D6.9"]
TAS = ["D6.2", "D6.3", "D6.4"]
MERMER = ["D7.7", "D7.8", "D7.9"]
KIREMIT = ["D8.1", "D8.2", "D8.3", "D8.4"]
AHSAP = aile(3, 2, 5)
GRI = aile(3, 6, 10)
SAMAN = ["D5.6", "D5.7", "D5.8", "D5.9"]
YAPRAK = ["D1.1", "D1.2", "D1.3"]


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


def bant(n, x, z, ic, dis, y0, y1, m, renk, kilit=0.0):
    """Kemer taşları: ön yüz ile dış ve iç kenar (dilim başına 6 üçgen). ic, dis: (yatay, düşey) yarıçap."""
    for i in range(m):
        a0, a1 = math.pi * i / m, math.pi * (i + 1) / m
        k = kilit if i == m // 2 else 0.0
        d, on = (dis[0] + k, dis[1] + k), y1 + (0.07 if k else 0)

        def P(a, r, y):
            return (x - math.cos(a) * r[0], y, z + math.sin(a) * r[1])
        n.ag([P(a0, ic, on), P(a0, d, on), P(a1, d, on), P(a1, ic, on), P(a0, d, y0), P(a1, d, y0), P(a1, d, on), P(a0, d, on),
              P(a0, ic, on), P(a1, ic, on), P(a1, ic, y0), P(a0, ic, y0)], [(0, 1, 2, 3), (4, 5, 6, 7), (8, 9, 10, 11)],
             renk[i % len(renk)] if isinstance(renk, list) else renk, kapali=False)


def yassi(n):
    """Duvar taşlarını kabartma yerine duvarın 2-4 cm önünde düz renk levhası yapar."""
    n.tas = lambda x, y, z, w, h, c, renk, pah=0.04: duz(n, x, y + max(c * 0.6, 0.02), z, w, h, renk)


def mahya_hafif(n):
    """Mahya kiremitleri: ters V kesitli, az parçalı."""
    def mahya(noktalar, r, h, adim=0.5):
        for a, b in zip(noktalar, noktalar[1:]):
            a, b = Vector(a), Vector(b)
            m = max(1, round((b - a).length / (adim * 1.7)))
            for i in range(m):
                p, q = a.lerp(b, i / m), a.lerp(b, (i + 1) / m)
                d = (q - p).normalized()
                s = d.cross(Vector((0, 0, 1))).normalized() * r * 1.1
                up = Vector((0, 0, r * 1.05))
                p2 = p + Vector((0, 0, 0.025))          # her parça bir öncekinin üstüne biner
                al = Vector((0, 0, -r * 0.9))                   # etekler iki yandaki çatı yüzüne oturur
                n.ag([p2 + s + al, q + s + al, q + up, p2 + up, p2 + up, q + up, q - s + al, p2 - s + al, p2 + s + al, p2 + up, p2 - s + al],
                     [(0, 1, 2, 3), (4, 5, 6, 7), (8, 9, 10)], n._renk(h), kapali=False)
    n.mahya = mahya


# ---------------------------------------------------------------- Taş köprü
def tas_kopru(ad, L, W, orta, kemerler, taslar, derz, kemer_renk, doseme, kapak, alt=-4.5, korkuluk=0.85, tohum=1,
              tas=(1.0, 0.46), fener=False, leylek=True):
    """kemerler: [(y merkez, yarı açıklık, üzengi z, tepe z), ...]. Gerçekten delik: altından uçulur."""
    n = Nesne(ad, tohum)
    yassi(n)
    g = random.Random(tohum)

    def yol(y):                                   # kambur yol çizgisi
        t = max(-1, min(1, y / (L / 2)))
        return orta * (0.5 + 0.5 * math.cos(math.pi * t)) ** 1.1

    def egim(y):
        return (yol(y + 0.05) - yol(y - 0.05)) / 0.1

    def ic(y):                                    # kemer karnı: o noktada boşluğun tavanı (yoksa None)
        for c, r, z0, z1 in kemerler:
            if abs(y - c) < r:
                return z0 + (z1 - z0) * math.sqrt(max(0, 1 - ((y - c) / r) ** 2))
        return None
    # yan yüzler, kemer karnı ve yol yüzeyi: kemer kenarlarına oturan dilimler
    ys = {-L / 2, L / 2}
    for c, r, _, _ in kemerler:
        ys |= {c - math.cos(math.pi * i / 10) * r for i in range(11)}
    ys |= {-L / 2 + i * 2.0 for i in range(int(L / 2) + 1) if all(abs(-L / 2 + i * 2 - y) > 0.5 for y in ys)}
    ys = sorted(ys)
    for a, b in zip(ys, ys[1:]):
        o = (a + b) / 2
        ki = next((k for k in kemerler if abs(o - k[0]) < k[1]), None)

        def tavan(y):
            c, r, z0, z1 = ki
            return z0 + (z1 - z0) * math.sqrt(max(0, 1 - ((y - c) / r) ** 2))
        za, zb = (tavan(a), tavan(b)) if ki else (alt, alt)
        for s in (-1, 1):
            x = s * W / 2
            P = [(x, a, za), (x, b, zb), (x, b, yol(b)), (x, a, yol(a))]
            n.ag(P, [(0, 1, 2, 3) if s > 0 else (3, 2, 1, 0)], derz, kapali=False)
        if ki:
            n.ag([(-W / 2, a, za), (W / 2, a, za), (W / 2, b, zb), (-W / 2, b, zb)], [(3, 2, 1, 0)], kemer_renk[0], kapali=False)
    for c, r, z0, z1 in kemerler:                 # ayakların su içindeki yan yüzleri
        for s in (-1, 1):
            y = c + s * r
            n.ag([(-W / 2, y, alt), (W / 2, y, alt), (W / 2, y, z0), (-W / 2, y, z0)], [(3, 2, 1, 0) if s < 0 else (0, 1, 2, 3)], taslar[0], kapali=False)
            for k in range(int(W / 2.0)):         # kemer içindeki iri taş sıraları
                xx = -W / 2 + (k + 0.5) * W / int(W / 2.0)
                for zz in (z0 - 0.45, z0 - 1.5):
                    with n.yer((0, y, 0), (0, 0, 0 if s < 0 else 180)):
                        n.tas(xx + (0.3 if zz < z0 - 1 else 0), 0, zz, W / int(W / 2.0) - 0.7, 0.8, 0.05, g.choice(taslar))
    for s in (-1, 1):                             # uç yüzleri (toprağa gömülü)
        y = s * L / 2
        n.ag([(-W / 2, y, alt), (W / 2, y, alt), (W / 2, y, 0), (-W / 2, y, 0)], [(3, 2, 1, 0) if s > 0 else (0, 1, 2, 3)], derz, kapali=False)
    # yan yüz taşları
    for s in (-1, 1):
        with n.yer((s * W / 2, 0, 0), (0, 0, -90 * s)):
            def bos(x, z, w, h, s=s):
                y = -x * s
                for q in (y - w / 2, y, y + w / 2):
                    if z + h / 2 > yol(q) - 0.1:
                        return True
                    for c, r, z0, z1 in kemerler:
                        if abs(q - c) < r + 0.42 and (z - h / 2 < z0 and abs(q - c) < r + 0.05 or
                                                      z - h / 2 < z0 + (z1 - z0 + 0.5) * math.sqrt(max(0, 1 - ((q - c) / (r + 0.5)) ** 2))):
                            return True
                return False
            n.tas_duvar(-L / 2, L / 2, alt + 0.2, orta, 0, taslar, (tas[0] * 1.55, tas[1] * 1.5), 0.06, 0.07, tohum + s, bos, 0.05, seyrek=0.7)
            for c, r, z0, z1 in kemerler:         # kemer taşları (üzengiden tepeye, arada kilit taşı)
                m = max(7, int(math.pi * (r + z1 - z0) / 2 / 0.8)) | 1
                bant(n, -s * c, z0, (r, z1 - z0), (r + 0.62, z1 - z0 + 0.62), -0.01, 0.12, m, kemer_renk, 0.23)
    # sivri selyaranlar: kemer aralarında
    for (c, r, z0, z1), (c2, r2, _, _) in zip(kemerler, kemerler[1:]):
        y0, y1 = c + r, c2 - r2
        ym, hw = (y0 + y1) / 2, (y1 - y0) / 2
        tepe = yol(ym) - 0.55
        for s in (-1, 1):
            X = s * W / 2
            u = hw * 1.25
            P = [(X, ym - hw, alt), (X + s * u, ym, alt), (X, ym + hw, alt), (X, ym - hw, tepe - 1.2), (X + s * u, ym, tepe - 1.2), (X, ym + hw, tepe - 1.2), (X, ym, tepe)]
            n.ag(P, [(0, 1, 4, 3), (1, 2, 5, 4), (3, 4, 6), (4, 5, 6)], taslar[1], kapali=True)
            P2 = [(X, ym - hw - 0.1, tepe - 1.35), (X + s * (u + 0.14), ym, tepe - 1.35), (X, ym + hw + 0.1, tepe - 1.35)]
            n.ag(P2 + [(p[0], p[1], p[2] + 0.22) for p in P2], [(0, 1, 4, 3), (1, 2, 5, 4), (3, 4, 5), (2, 1, 0)], kapak[0], kapali=True)
    # yol döşemesi: sıra sıra, tonu değişen taşlar
    kw = W - 1.1
    m = max(4, round(kw / 1.35))
    adim = 1.1
    for i in range(int(L / adim)):
        y0, y1 = -L / 2 + i * adim, min(L / 2, -L / 2 + (i + 1) * adim)
        kay = 0.5 if i % 2 else 0
        xs = [-kw / 2] + [-kw / 2 + (k + kay) * kw / m for k in range(1 if not kay else 0, m)] + [kw / 2]
        for x0, x1 in zip(xs, xs[1:]):
            d = 0.02
            z = 0.05 + g.uniform(0, 0.03)
            n.ag([(x0 + d, y0 + d, yol(y0) + z), (x1 - d, y0 + d, yol(y0) + z), (x1 - d, y1 - d, yol(y1) + z), (x0 + d, y1 - d, yol(y1) + z)],
                 [(0, 1, 2, 3)], g.choice(doseme), kapali=False)
        n.ag([(-kw / 2 - 0.1, y0, yol(y0) + 0.02), (kw / 2 + 0.1, y0, yol(y0) + 0.02), (kw / 2 + 0.1, y1, yol(y1) + 0.02), (-kw / 2 - 0.1, y1, yol(y1) + 0.02)],
             [(0, 1, 2, 3)], derz, kapali=False)
    # korkuluk duvarı, harpuşta taşları, uç babaları
    adim = 2.0
    m = round(L / adim)
    for s in (-1, 1):
        X = s * (W / 2 - 0.2)
        xa, xb = sorted((X - 0.2 * s, X + 0.24 * s))
        for i in range(m):
            y0, y1 = -L / 2 + i * L / m, -L / 2 + (i + 1) * L / m
            c = g.choice(taslar)
            a, b = yol(y0), yol(y1)
            P = [(x, y, z + dz) for dz in (-0.1, korkuluk) for y, z in ((y0, a), (y1, b)) for x in (xa, xb)]
            blok8(n, P, c, "z- z+" + (" y-" if i else "") + (" y+" if i < m - 1 else ""))
            Q = []
            for y, z in ((y0 + 0.02, a), (y1 - 0.02, b)):
                for dx, dz in ((-0.28, korkuluk), (0.32, korkuluk), (0.2, korkuluk + 0.2), (-0.16, korkuluk + 0.2)):
                    Q.append((X + dx * s, y, z + dz))
            n.ag(Q, [(0, 1, 2, 3), (4, 5, 6, 7)] + [(j, (j + 1) % 4, (j + 1) % 4 + 4, j + 4) for j in range(4)], g.choice(kapak))
        n.boru([(s * W / 2, -L / 2 + i * L / 14, yol(-L / 2 + i * L / 14) - 0.12) for i in range(15)], 1.0, kapak[0],
               kesit=[(-0.15, -0.1), (0.15, -0.1), (0.15, 0.1), (-0.15, 0.1)], yukari=(0, 0, 1), kapak=False)
        for e in (-1, 1):
            c = (X, e * (L / 2 - 0.35), 0)
            n.kutu((c[0], c[1], 0.45), (0.78, 0.78, 1.5), taslar[1], pah=0.05)
            n.kutu((c[0], c[1], 1.28), (0.95, 0.95, 0.18), kapak[0], pah=0.05)
            n.kutu((c[0], c[1], 1.5), (0.72, 0.72, 0.28), kapak[-1], pah=0.04, konik=(0.3, 0.3))
            if fener:
                n.torna([(0.05, 1.55), (0.05, 1.8), (0.16, 1.84), (0.2, 2.14), (0.05, 2.26), (0, 2.36)], ["D11.1", "D11.1", "D14.1", "D11.1", "D11.1"], 6, c, acik=True)
    # çarpışma: yol dilimleri, korkuluklar, ayaklar
    for i in range(8):
        y0, y1 = -L / 2 + i * L / 8, -L / 2 + (i + 1) * L / 8
        n.c_kabuk([(x, y, yol(y) + dz) for y in (y0, y1) for x in (-W / 2, W / 2) for dz in (0.05, -0.45)])
        for s in (-1, 1):
            n.c_kabuk([(s * (W / 2 - dx), y, yol(y) + dz) for y in (y0, y1) for dx in (-0.05, 0.4) for dz in (0.0, korkuluk + 0.2)])
    kat = sorted([(c - r, c + r) for c, r, _, _ in kemerler])
    uc = [-L / 2] + [v for k in kat for v in k] + [L / 2]
    for a, b in zip(uc[::2], uc[1::2]):
        n.c_kutu((0, (a + b) / 2, (alt + min(yol(a), yol(b))) / 2), (W, b - a, min(yol(a), yol(b)) - alt))
    for c, r, z0, z1 in kemerler:                 # kemer omuzları
        for s in (-1, 1):
            n.c_kabuk([(x, c + s * y, z) for x in (-W / 2, W / 2) for y, z in ((r, z0), (r * 0.78, z0 + (z1 - z0) * 0.63), (r, yol(c + s * r) - 0.1), (r * 0.5, z0 + (z1 - z0) * 0.87), (r * 0.5, yol(c + s * r * 0.5) - 0.3))])
    n.bitir("Yapilar", [((1, 0.35, 0.28), 1.25), ((0.5, -1, 0.75), 1.25), ((1, 0.02, -0.0), 1.3)], leylek, zemin=False)


@model
def TasKopru02():
    tas_kopru("TasKopru02", 28, 12, 2.7, [(-8.6, 1.9, -1.4, 0.3), (0, 5.2, -1.2, 2.0), (8.6, 1.9, -1.4, 0.3)], ["D6.7", "D6.8", "D6.9", "D6.8"], "D6.6",
              ["D8.11", "D8.12", "D6.6"], ["D6.3", "D6.4", "D6.8", "D6.9"], ["D6.9", "D6.10"], tohum=3, fener=True)


@model
def KusTasKopru01():
    tas_kopru("KusTasKopru01", 28, 8, 2.3, [(-7.2, 1.9, -1.9, -0.1), (0, 4.2, -1.4, 1.6), (7.2, 1.9, -1.9, -0.1)], ["D7.12", "D7.13", "D7.14", "D6.8"], "D7.11",
              ["D8.2", "D8.3", "D8.1"], ["D6.8", "D6.9", "D7.13", "D7.14"], ["D8.12", "D8.13"], korkuluk=0.55, tohum=8, tas=(0.75, 0.36))


# ---------------------------------------------------------------- Ahşap köprü
@model
def AhsapKopru02():
    """Beach Promenade: kazıklı ahşap yaya köprüsü, hafif bombeli güverte, ip bağlı korkuluk."""
    n = Nesne("AhsapKopru02", 6)
    g = random.Random(6)
    L, W = 28.0, 5.0

    def yol(y):
        return 0.75 * math.cos(math.pi / 2 * max(-1, min(1, y / (L / 2)))) ** 1.2
    m = 56
    for i in range(m):                              # güverte tahtaları
        y = -L / 2 + (i + 0.5) * L / m
        e = math.degrees(math.atan((yol(y + .1) - yol(y - .1)) / .2))
        blok(n, (g.uniform(-0.05, 0.05), y, yol(y) + 0.02), (W + g.uniform(-0.1, 0.12), L / m - 0.04, 0.09), ["D3.4", "D3.4", "D3.3", "D3.5"],
             (e, 0, g.uniform(-0.4, 0.4)))
    for x in (-W / 2 + 0.35, 0, W / 2 - 0.35):      # boyuna kirişler
        n.boru([(x, -L / 2 + i * L / 14, yol(-L / 2 + i * L / 14) - 0.2) for i in range(15)], 1.0, "D3.2", kesit=[(-0.13, -0.16), (0.13, -0.16), (0.13, 0.16), (-0.13, 0.16)], yukari=(0, 0, 1))
    ay = [-11.2, -5.6, 5.6, 11.2]                   # kazık çerçeveleri: ortada 11 m açıklık
    for y in ay:
        zt = yol(y) - 0.36
        for s in (-1, 1):
            n.silindir((s * (W / 2 + 0.05), y, -7.6), (s * (W / 2 - 0.3), y, zt), 0.2, "D3.7", 6, r2=0.17)      # dere tabanına girer
            n.torna([(0.21, -2.6), (0.21, -2.45), (0.14, -2.45)], "D11.1", 6, (s * (W / 2 - 0.12), y, 0), acik=True)
        n.kutu((0, y, zt - 0.12), (W + 0.5, 0.28, 0.3), "D3.2", pah=0.03)
        blok(n, (0, y + 0.16, -1.5), (W * 1.18, 0.1, 0.18), "D3.3", (0, 28, 0))
        blok(n, (0, y - 0.16, -1.5), (W * 1.18, 0.1, 0.18), "D3.3", (0, -28, 0))
    for s in (-1, 1):                               # orta açıklık payandaları
        for x in (-W / 2 + 0.35, W / 2 - 0.35):
            n.boru([(x, s * 5.5, -1.3), (x, s * 2.6, yol(2.6) - 0.36)], 0.11, "D3.2", 4, kapak=False)
    k = 10
    for s in (-1, 1):                               # korkuluk
        X = s * (W / 2 - 0.12)
        P = []
        for i in range(k + 1):
            y = -L / 2 + 0.2 + i * (L - 0.4) / k
            z = yol(y)
            uc = i in (0, k)
            blok(n, (X, y, z + (0.58 if uc else 0.46)), (0.2 if uc else 0.14, 0.2 if uc else 0.14, 1.3 if uc else 1.08), "D3.3", at="z- z+")
            blok(n, (X, y, z + (1.28 if uc else 1.03)), (0.28 if uc else 0.2, 0.28 if uc else 0.2, 0.07), "D3.5", at="z-")
            P.append((X, y, z))
        for a, b in zip(P, P[1:]):
            a, b = Vector(a), Vector(b)
            for zz, kes in ((0.92, [(-0.05, -0.035), (0.05, -0.035), (0.05, 0.035), (-0.05, 0.035)]), (0.5, [(-0.03, -0.045), (0.03, -0.045), (0.03, 0.045), (-0.03, 0.045)])):
                n.boru([a + Vector((0, 0, zz)), b + Vector((0, 0, zz))], 1.0, "D3.4", kesit=kes, yukari=(0, 0, 1), kapak=False)
            n.boru([a + Vector((0, 0.07, 0.14)), b + Vector((0, -0.07, 0.86))], 0.035, "D3.3", 4, kapak=False)
            n.boru([a + Vector((0, 0.07, 0.86)), b + Vector((0, -0.07, 0.14))], 0.035, "D3.3", 4, kapak=False)
        for i in (0, k):                            # ip sargıları
            p = P[i]
            n.torna([(0.165, p[2] + 0.98), (0.165, p[2] + 1.12), (0.1, p[2] + 1.12)], "D5.8", 6, (p[0], p[1], 0), acik=True)
    for i in range(6):
        y0, y1 = -L / 2 + i * L / 6, -L / 2 + (i + 1) * L / 6
        n.c_kabuk([(x, y, yol(y) + dz) for y in (y0, y1) for x in (-W / 2, W / 2) for dz in (0.06, -0.35)])
        for s in (-1, 1):
            n.c_kabuk([(s * (W / 2 - dx), y, yol(y) + dz) for y in (y0, y1) for dx in (0.04, 0.2) for dz in (0.0, 1.0)])
    for s in (-1, 1):                               # iki uçta yola inen taş ayak ve tahta rampa (Oturum 46)
        E, y0, y1, z0, z1 = W / 2 + 0.2, L / 2 - 0.1, L / 2 + 2.3, 0.0, -0.32
        Q = [(x, s * y, z) for y, z in ((y0, z0), (y1, z1)) for x in (-E, E)]
        U = [(x, y, -2.4) for x, y, z in Q]
        n.ag(Q + U, [(0, 1, 3, 2), (4, 6, 7, 5), (0, 2, 6, 4), (1, 5, 7, 3), (0, 4, 5, 1), (2, 3, 7, 6)], "D6.8")
        e = math.degrees(math.atan((z1 - z0) / (y1 - y0)))
        for i in range(5):
            t = (i + 0.5) / 5
            blok(n, (g.uniform(-0.04, 0.04), s * (y0 + 0.1 + (y1 - y0 - 0.1) * t), z0 + (z1 - z0) * t + 0.03), (W + g.uniform(-0.1, 0.12), (y1 - y0 - 0.1) / 5 - 0.04, 0.09),
                 ["D3.4", "D3.3", "D3.5"][i % 3], (s * e, 0, g.uniform(-0.4, 0.4)))
        n.c_kabuk([(x, s * y, z) for y, z in ((y0, z0 + 0.07), (y1, z1 + 0.07)) for x in (-E, E)] + U)
    for y in ay:
        n.c_kutu((0, y, -3.8), (W + 0.4, 0.45, 7.4))
    n.bitir("Yapilar", [((1, 0.5, 0.35), 1.25), ((0.6, -1, 0.9), 1.25), ((1, 0.05, 0.02), 1.3)], True, zemin=False)


# ---------------------------------------------------------------- Ortak cephe parçaları (yerel duvar: dış yüz +Y, y = 0)
def pencere(n, x, z, w, h, kemer=False, kepenk=None, kasa="D6.10", dograma="D7.5", derin=0.3, denizlik=True, saksi=False, alinlik=False):
    """Gömülü pencerenin süsü: taş söve, denizlik, doğrama, panjur. Delik duvar() ile açılmış olmalı."""
    r = w / 2
    s = 0.16
    ust = z + h - (r if kemer else 0)
    for k in (-1, 1):
        blok(n, (x + k * (r + s / 2 - 0.01), 0.0, (z + ust) / 2), (s, 0.14, ust - z), kasa, at="y- z- z+")
    if kemer:
        bant(n, x, ust, (r, r), (r + s, r + s), -0.07, 0.08, 5, kasa, 0.1)
    else:
        blok(n, (x, 0.04, z + h + s / 2 + 0.015), (w + 2 * s + 0.16, 0.22, s + 0.06), kasa, at="y-")
        if alinlik:
            n.prizma([(x - r - 0.3, z + h + s + 0.04), (x + r + 0.3, z + h + s + 0.04), (x, z + h + s + 0.5)], 0.24, kasa, 'y', (0, 0.04, 0))
    if denizlik:
        blok(n, (x, 0.07, z - 0.04), (w + 2 * s + 0.14, 0.3, 0.11), kasa, at="y-")
    d = -derin + 0.09                                # doğrama: camın önünde düz çıtalar
    for k in (-1, 1):
        duz(n, x + k * (r - 0.04), d, (z + ust) / 2, 0.08, ust - z, dograma)
    duz(n, x, d, (z + ust + (r * 0.9 if kemer else 0)) / 2, 0.09, ust - z + (r * 0.9 if kemer else 0), dograma)
    for zz, kal in ((z + 0.04, 0.08), (ust - 0.04, 0.08), (z + (ust - z) * 0.5, 0.05)):
        duz(n, x, d, zz, w, kal, dograma)
    if kepenk:
        for k in (-1, 1):
            kw = r * 0.98
            cx = x + k * (r + s + kw / 2 + 0.02)
            kh = ust - z + (0 if kemer else 0.06)
            blok(n, (cx, 0.05, z + kh / 2), (kw, 0.05, kh), kepenk[0], at="y-")
            for zz in (0.08, kh * 0.35, kh * 0.65, kh - 0.08):
                duz(n, cx, 0.095, z + zz, kw - 0.1, 0.11, kepenk[1])
    if saksi:
        saksi_kasa(n, x, 0.24, z - 0.02, w + 0.1)


def saksi_kasa(n, x, y, z, w, renkler=("D12.2", "D12.3", "D12.5")):
    """Pencere önü çiçekliği."""
    blok(n, (x, y, z + 0.1), (w, 0.22, 0.2), "D8.12", at="y-")
    duz(n, x, y + 0.13, z + 0.19, w - 0.06, 0.03, "D4.0")
    m = max(3, int(w / 0.45))
    for i in range(m):
        xx = x - w / 2 + (i + 0.5) * w / m
        for a in (200, 340):
            d = Vector((math.cos(math.radians(a)), -math.sin(math.radians(a)), 1.1))
            n.yaprak_dal((xx, y, z + 0.2), d, 0.3, 0.18, YAPRAK, 0.4, 0.01)
        n.cicek((xx, y + 0.04, z + 0.36 + 0.04 * (i % 2)), 0.14, renkler[i % len(renkler)], "D12.0", 5, (-30, 0, 0))


def kose_taslari(n, z0, z1, renk, u=0.75, k=0.42, h=0.5, cik=0.07):
    """Duvar köşesine dönüşümlü uzun-kısa taşlar; yerel köşe (0, 0), duvarlar -X ve -Y yönünde uzanır."""
    m = max(2, round((z1 - z0) / (h * 1.65)))
    dz = (z1 - z0) / m
    for i in range(m):
        a, b = (u, k) if i % 2 else (k, u)
        blok(n, (cik - a / 2, cik - b / 2, z0 + (i + 0.5) * dz), (a, b, dz - 0.05), renk)


def korkuluk(n, a, b, h=0.95, renk="D6.10", aralik=0.34, babalar=True):
    """Taş korkuluk: torna babalar, alt ve üst başlık."""
    a, b = Vector(a), Vector(b)
    L = (b - a).length
    yon = math.degrees(math.atan2(b.y - a.y, b.x - a.x))
    with n.yer(a, (0, 0, yon)):
        blok(n, (L / 2, 0, 0.07), (L, 0.3, 0.14), renk, at="z- x- x+")
        blok(n, (L / 2, 0, h - 0.07), (L, 0.34, 0.14), renk, at="x- x+")
        m = max(1, int(L / (aralik * 1.8)))
        for i in range(m):
            x = (i + 0.5) * L / m
            blok(n, (x, 0, h / 2), (0.18, 0.18, h - 0.28), renk, at="z- z+")
        if babalar:
            for x in (0, L):
                blok(n, (x, 0, h / 2), (0.42, 0.42, h), renk, at="z-")
                blok(n, (x, 0, h + 0.04), (0.54, 0.54, 0.12), renk)
                n.kure((x, 0, h + 0.25), 0.16, renk, 1)


def sacak(n, W, D, z, renk, c=(0, 0), dis=True, aralik=0.5):
    """Kat silmesi ve diş sırası: gövdeyi dolanan taş korniş."""
    X, Y = c
    n.kutu((X, Y, z - 0.16), (W + 0.22, D + 0.22, 0.2), renk, pah=0.03)
    n.kutu((X, Y, z + 0.06), (W + 0.6, D + 0.6, 0.22), renk, pah=0.05)
    if dis:
        aralik *= 1.8
        for s in (-1, 1):
            for i in range(int(W / aralik)):
                blok(n, (X - W / 2 + (i + 0.5) * W / int(W / aralik), Y + s * (D / 2 + 0.15), z - 0.1), (0.3, 0.22, 0.18), renk, at="z+ " + ("y-" if s > 0 else "y+"))
            for i in range(int(D / aralik)):
                blok(n, (X + s * (W / 2 + 0.15), Y - D / 2 + (i + 0.5) * D / int(D / aralik), z - 0.1), (0.22, 0.3, 0.18), renk, at="z+ " + ("x-" if s > 0 else "x+"))


def feneri(n, c, yon=0, o=1.0):
    """Duvar feneri: konsol ve camlı fener."""
    with n.yer(c, (0, 0, yon), o):
        blok(n, (0, 0.03, 0), (0.12, 0.06, 0.3), "D11.1", at="y-")
        n.boru([(0, 0.03, 0.08), (0, 0.25, 0.2), (0, 0.4, 0.12)], 0.022, "D11.1", 4, kapak=False)
        n.torna([(0.05, -0.36), (0.09, -0.32), (0.15, 0.0), (0.2, 0.02), (0.05, 0.14), (0, 0.16)], ["D11.1", "D14.1", "D11.1", "D11.1", "D11.1"], 6, (0, 0.4, 0), acik=True)
        for i in range(3):
            a = math.pi * 2 * i / 3 + 0.5
            n.boru([(math.cos(a) * 0.092, 0.4 + math.sin(a) * 0.092, -0.32), (math.cos(a) * 0.152, 0.4 + math.sin(a) * 0.152, 0.0)], 0.012, "D11.1", 3, kapak=False)


def cephe(W, D, c=(0, 0)):
    """Dört cephe: (konum, dönüş, genişlik). Yerel +Y dışa bakar."""
    X, Y = c
    return [((X, Y + D / 2, 0), (0, 0, 0), W), ((X + W / 2, Y, 0), (0, 0, -90), D), ((X, Y - D / 2, 0), (0, 0, 180), W), ((X - W / 2, Y, 0), (0, 0, 90), D)]


def koseler(W, D, c=(0, 0)):
    X, Y = c
    return [((X + W / 2, Y + D / 2, 0), 0), ((X - W / 2, Y + D / 2, 0), 90), ((X - W / 2, Y - D / 2, 0), 180), ((X + W / 2, Y - D / 2, 0), 270)]


def kolon(n, x, y, z0, z1, r, renk, baslik=None):
    b = baslik or renk
    blok(n, (x, y, z0 + 0.09), (r * 2.8, r * 2.8, 0.18), b, at="z-")
    n.torna([(r * 1.33, z0 + 0.18), (r * 1.0, z0 + 0.4), (r * 0.86, z1 - 0.42), (r * 0.95, z1 - 0.3), (r * 1.35, z1 - 0.16)],
            renk, 8, (x, y, 0), acik=True)
    blok(n, (x, y, z1 - 0.08), (r * 3.0, r * 3.0, 0.16), b)


# ---------------------------------------------------------------- Belediye binası
@model
def BelediyeBinasi02():
    """30 x 20 m belediye: üç kemerli sütunlu giriş, balkon, alınlık, gömülü pencereler, saat kulesi. Çatısına konulur."""
    n = Nesne("BelediyeBinasi02", 4)
    yassi(n)
    mahya_hafif(n)
    W, D, H1, H = 30.0, 17.0, 4.6, 9.2
    cy = -1.5
    SIVA, KASA, KEP = "D7.14", "D6.10", ("D9.1", "D9.2")
    with_c = (0, cy)
    # subasman
    for (p, r, w) in cephe(W, D, with_c):
        with n.yer(p, r):
            n.kutu((0, 0.06, 0.15), (w + 0.3, 0.2, 1.5), "D6.8", pah=0.03)
            n.tas_duvar(-w / 2, w / 2, 0.0, 0.85, 0.16, ["D6.8", "D6.9"], (2.4, 0.42), 0.05, 0.06, 5)
    orta = 5.6                                                  # giriş çıkmasının yarı genişliği
    KP, KZ1, KH1, KZ2, KH2, PW = 2.9, 1.35, 2.3, 5.5, 2.35, 1.25
    for k, (p, r, w) in enumerate(cephe(W, D, with_c)):
        with n.yer(p, r):
            m = 4 if w > 20 else 3
            if k == 0:
                xs = [s * (orta + (i + 0.5) * (w / 2 - orta) / 3) for s in (-1, 1) for i in range(3)]
            else:
                a = w / (9 if k == 2 else 5)
                xs = [-w / 2 + (i + 0.5) * a for i in range(9 if k == 2 else 5)]
            D1 = [(x, KZ1, PW, KH1, False) for x in xs] + [(x, KZ2, PW, KH2, False) for x in xs]
            if k == 0:
                D1 += [(0, 0.9, 1.7, 3.1, True), (-3.2, 1.35, 1.2, 2.5, True), (3.2, 1.35, 1.2, 2.5, True)]
            n.duvar(-w / 2, w / 2, 0.8, H, D1, SIVA, 0.32, cam=lambda x, z: "D3.2" if abs(x) < 0.1 and z < 1 else "D11.13", pervaz="D6.9")
            for x in xs:
                pencere(n, x, KZ1, PW, KH1, kepenk=KEP, saksi=False)
                pencere(n, x, KZ2, PW, KH2, kepenk=KEP, alinlik=(k == 0), saksi=(k == 0 and abs(x) > 8))
            if k == 0:                                          # ana kapı ve yan kapı pencereleri
                pencere(n, -3.2, 1.35, 1.2, 2.5, True)
                pencere(n, 3.2, 1.35, 1.2, 2.5, True)
                for s in (-1, 1):
                    blok(n, (s * 0.43, -0.27, 2.1), (0.8, 0.1, 2.35), "D3.12", at="y-")
                    for zz in (1.45, 2.4):
                        duz(n, s * 0.43, -0.2, zz + 0.1, 0.5, 0.75, "D3.13")
                    n.kure((s * 0.12, -0.16, 2.05), 0.055, "D11.10", 1)
                    blok(n, (s * 0.97, 0.03, 2.05), (0.24, 0.16, 2.3), KASA, at="y- z-")
                bant(n, 0, 3.15, (0.85, 0.85), (1.12, 1.12), -0.07, 0.11, 7, KASA)
    for (p, r) in koseler(W, D, with_c):
        with n.yer(p, (0, 0, r)):
            kose_taslari(n, 0.85, H1 - 0.2, ["D6.10", "D6.9"])
            kose_taslari(n, H1 + 0.3, H - 0.3, ["D6.10", "D6.9"])
    # kat silmesi ve saçak
    n.kutu((0, cy, H1 + 0.05), (W + 0.3, D + 0.3, 0.32), KASA, pah=0.05)
    n.kutu((0, cy, H1 + 0.25), (W + 0.5, D + 0.5, 0.12), KASA, pah=0.03)
    sacak(n, W, D, H, KASA, with_c, aralik=0.62)
    zt = n.kirma_kiremit(W, D, H + 0.17, 0.42, KIREMIT, 0.75, 1.25, 1.4, with_c)
    # revak: dört sütun, üç kemer, üstünde balkon
    y0, y1 = cy + D / 2, cy + D / 2 + 3.2
    n.kutu((0, (y0 + y1) / 2 + 0.1, 0.42), (orta * 2 + 0.6, y1 - y0 + 0.5, 0.86), "D6.9", pah=0.04)
    for i in range(5):                                          # geniş basamaklar
        blok(n, (0, y1 + 0.3 + i * 0.36, 0.43 - i * 0.085), (orta * 2 + 1.0 + i * 0.5, 0.9, 0.86 - i * 0.17), ["D6.9", "D6.10"][i % 2], at="z-")
    for s in (-1, 1):
        n.kutu((s * (orta + 0.75), y1 + 0.9, 0.5), (0.7, 2.2, 1.0), "D6.8", pah=0.05)
        n.kutu((s * (orta + 0.75), y1 + 0.9, 1.04), (0.86, 2.36, 0.12), "D6.10", pah=0.04)
        n.torna([(0.24, 1.1), (0.44, 1.5), (0.38, 1.62), (0.3, 1.55), (0, 1.55)], ["D8.12", "D8.13", "D8.13", "D4.0"], 8, (s * (orta + 0.75), y1 + 1.4, 0), acik=True)
        n.kure((s * (orta + 0.75), y1 + 1.4, 2.0), 0.5, "D1.2", 2, (1, 1, 1.05), bozul=0.3)
    xk = [-5.1, -1.75, 1.75, 5.1]
    zk = 3.3
    for x in xk:
        kolon(n, x, y1 - 0.45, 0.85, zk, 0.27, "D6.10", "D6.9")
        blok(n, (x, y0 - 0.02, (0.85 + zk) / 2), (0.5, 0.2, zk - 0.85), KASA, at="y- z-")
    Hb = 4.95                                                   # balkon döşeme altı
    with n.yer((0, y1 - 0.45, 0)):
        for yy, don in ((0.3, 0), (-0.3, 180)):
            with n.yer((0, yy, 0), (0, 0, don)):
                n.duvar(-orta, orta, zk, Hb, [((a + b) / 2, zk - 1e-4, b - a - 0.64, (b - a - 0.64) / 2, True) for a, b in zip(xk, xk[1:])], "D6.10", 0.6 if don == 0 else 0.01, cam=None, pervaz="D6.9")
        for a, b in zip(xk, xk[1:]):                            # kemer silmeleri
            rr, xm = (b - a - 0.64) / 2, (a + b) / 2
            bant(n, xm, zk, (rr, rr), (rr + 0.26, rr + 0.26), 0.28, 0.4, 7, ["D6.10", "D6.9"], 0.14)
        n.ag([(x, y, zk) for x in (-orta, orta) for y in (-0.3, 0.3)] + [(x, y, Hb) for x in (-orta, orta) for y in (-0.3, 0.3)], [(0, 1, 5, 4), (3, 2, 6, 7)], "D7.5")
    for s in (-1, 1):                                           # revak yan kemerleri
        with n.yer((s * (orta - 0.02), (y0 + y1) / 2 - 0.2, 0), (0, 0, -90 * s)):
            n.duvar(-1.55, 1.5, zk, Hb, [(0, zk - 1e-4, 2.1, 1.05, True)], "D6.10", 0.5, cam=None, pervaz="D6.9")
    n.kutu((0, (y0 + y1) / 2 + 0.05, Hb + 0.14), (orta * 2 + 0.7, y1 - y0 + 0.5, 0.3), KASA, pah=0.06)
    n.kutu((0, (y0 + y1) / 2 - 0.2, Hb - 0.06), (orta * 2 - 0.1, y1 - y0 - 0.6, 0.12), "D7.3")
    zb = Hb + 0.29
    korkuluk(n, (-orta, y1 - 0.05, zb), (orta, y1 - 0.05, zb), 0.95)
    korkuluk(n, (-orta, y0 + 0.25, zb), (-orta, y1 - 0.05, zb), 0.95, babalar=False)
    korkuluk(n, (orta, y0 + 0.25, zb), (orta, y1 - 0.05, zb), 0.95, babalar=False)
    for x in (-1.75, 1.75):
        blok(n, (x, y1 - 0.05, zb + 0.5), (0.4, 0.42, 1.0), KASA, at="z-")
    # orta çıkma: üst kat, üç balkon kapısı, alınlık
    co = 0.9
    with n.yer((0, y0 + co, 0)):
        kap = [(-3.3, 5.3, 1.3, 2.75, True), (0, 5.3, 1.5, 2.95, True), (3.3, 5.3, 1.3, 2.75, True)]
        n.duvar(-orta + 0.2, orta - 0.2, zb - 0.1, H + 0.25, kap, SIVA, 0.35, pervaz="D6.9")
        for q in kap:
            pencere(n, q[0], q[1], q[2], q[3], True, denizlik=False, derin=0.35)
        for x in (-5.05, -1.65, 1.65, 5.05):                    # gömme ayaklar
            blok(n, (x, 0.06, (zb + H) / 2), (0.46, 0.2, H - zb), KASA, at="y- z- z+")
            blok(n, (x, 0.1, H - 0.1), (0.62, 0.3, 0.24), KASA, at="y-")
            blok(n, (x, 0.1, zb + 0.16), (0.62, 0.3, 0.32), KASA, at="y- z-")
    for s in (-1, 1):
        n.ag([(s * (orta - 0.2), y0, zb), (s * (orta - 0.2), y0 + co, zb), (s * (orta - 0.2), y0 + co, H + 0.25), (s * (orta - 0.2), y0, H + 0.25)], [(1, 0, 3, 2) if s < 0 else (0, 1, 2, 3)], SIVA, kapali=False)
    yk = y0 + co
    n.kutu((0, y0 + co / 2 + 0.1, H + 0.3), (orta * 2 + 0.5, co + 0.6, 0.3), KASA, pah=0.05)
    al = [(-orta - 0.35, H + 0.45), (orta + 0.35, H + 0.45), (0, H + 2.75)]
    ic = [(-orta + 1.15, H + 0.72), (orta - 1.15, H + 0.72), (0, H + 2.28)]
    n.prizma([(-orta + 0.2, H + 0.4), (orta - 0.2, H + 0.4), (0, H + 2.5)], 5.2, SIVA, 'y', (0, yk - 2.6, 0))
    for (a, b) in ((al[0], al[2]), (al[2], al[1])):
        P0, P1 = Vector((a[0], yk + 0.12, a[1])), Vector((b[0], yk + 0.12, b[1]))
        n.boru([P0, P1], 1.0, KASA, kesit=[(-0.36, -0.14), (0.36, -0.14), (0.36, 0.14), (-0.36, 0.14)], yukari=(0, 0, 1))
    n.halka(0.46, 0.62, -0.05, 0.14, KASA, 12, (0, yk, H + 1.3), (-90, 0, 0))
    n.torna([(0.47, 0.02), (0, 0.05)], "D11.13", 12, (0, yk, H + 1.3), (-90, 0, 0), acik=True)
    for a in (0, 45, 90, 135):
        n.kutu((0, yk + 0.06, H + 1.3), (0.95, 0.05, 0.05), "D7.5", (0, a, 0))
    e = (H + 2.75 - H - 0.45) / (orta + 0.35)                    # alınlık arkası kiremit
    for s in (-1, 1):
        zz = lambda x: H + 2.75 - abs(x) * e + 0.12
        yb = yk - 5.4
        if s > 0:
            n.kiremit((orta + 0.3, yb, zz(orta + 0.3)), (orta + 0.3, yk - 0.2, zz(orta + 0.3)), (0, yk - 0.2, zz(0)), (0, yb, zz(0)), 5, 1.2, KIREMIT)
        else:
            n.kiremit((-orta - 0.3, yk - 0.2, zz(orta + 0.3)), (-orta - 0.3, yb, zz(orta + 0.3)), (0, yb, zz(0)), (0, yk - 0.2, zz(0)), 5, 1.2, KIREMIT)
    n.mahya([(0, yk - 0.1, H + 2.95), (0, yb, H + 2.95)], 0.13, "D8.1", 0.7)
    # saat kulesi
    zs = zt - 0.6
    ks = 2.7
    n.kutu((0, cy, zs + 0.5), (ks + 0.5, ks + 0.5, 1.3), KASA, pah=0.06)
    for k, (p, r, w) in enumerate(cephe(ks, ks, with_c)):
        with n.yer(p, r):
            n.duvar(-w / 2, w / 2, zs + 1.1, zs + 3.9, [(0, zs + 1.5, 1.2, 1.9, True)] if k % 2 else [], "D7.14", 0.3, cam="D11.13")
            if k % 2:
                pencere(n, 0, zs + 1.5, 1.2, 1.9, True)
            else:
                z0 = zs + 2.45
                n.torna([(1.06, -0.02), (1.06, 0.12), (0.92, 0.14)], "D7.4", 14, (0, 0, z0), (-90, 0, 0), acik=True)
                n.torna([(0.93, 0.09), (0, 0.09)], "D7.5", 14, (0, 0, z0), (-90, 0, 0), acik=True)
                for i in range(12):
                    a = math.radians(i * 30)
                    blok(n, (math.sin(a) * 0.79, 0.105, z0 + math.cos(a) * 0.79), (0.05 if i % 3 else 0.08, 0.03, 0.13 if i % 3 else 0.2), "D11.0", (0, math.degrees(a), 0), "y- x- x+ z- z+")
                for boy, aci, gen in ((0.5, 305, 0.09), (0.72, 60, 0.065)):      # akrep ve yelkovan tam merkezden çıkar
                    a = math.radians(aci)
                    n.kutu((math.sin(a) * boy / 2, 0.135, z0 + math.cos(a) * boy / 2), (gen, 0.03, boy), "D11.0", (0, aci, 0))
                n.torna([(0.07, 0.09), (0.07, 0.17), (0, 0.18)], "D11.10", 8, (0, 0, z0), (-90, 0, 0), acik=True)
    for (p, r) in koseler(ks, ks, with_c):
        with n.yer(p, (0, 0, r)):
            blok(n, (-0.12, -0.12, zs + 2.5), (0.4, 0.4, 2.8), KASA, at="z- z+")
    sacak(n, ks, ks, zs + 4.0, KASA, with_c, aralik=0.45)
    n.torna([(1.5, zs + 4.15), (1.5, zs + 4.4), (1.38, zs + 4.95), (1.05, zs + 5.45), (0.55, zs + 5.8), (0.16, zs + 5.92)], ["D7.4", "D8.2", "D8.3", "D8.2", "D8.3"], 12, (0, cy, 0))
    n.torna([(0.16, zs + 5.9), (0.2, zs + 6.05), (0.08, zs + 6.15), (0.2, zs + 6.35), (0.12, zs + 6.55), (0.03, zs + 6.6), (0.02, zs + 7.3), (0, zs + 7.32)], "D11.10", 8, (0, cy, 0), acik=True)
    for s in (-1, 1):
        feneri(n, (s * 1.35, y0, 2.9), 0, 1.1)
        blok(n, (s * 9.5, cy - 4, zt - 0.9), (1.0, 1.0, 2.6), "D7.13", at="z-")
        blok(n, (s * 9.5, cy - 4, zt + 0.45), (1.25, 1.25, 0.2), KASA)
        for q in (-0.25, 0.25):
            n.torna([(0.16, 0), (0.13, 0.4)], "D8.12", 8, (s * 9.5 + q, cy - 4, zt + 0.55))
    # çarpışma
    n.c_kutu((0, cy, H / 2), (W + 0.4, D + 0.4, H + 0.3))
    w, d = W / 2 + 0.75, D / 2 + 0.75
    n.c_kabuk([(x, cy + y, H + 0.15) for x in (-w, w) for y in (-d, d)] + [(s * (w - d), cy, zt + 0.05) for s in (-1, 1)])
    n.c_kutu((0, cy, zs + 2.2), (3.2, 3.2, 4.4))
    n.c_kabuk([(x, cy + y, zs + 4.2) for x in (-1.5, 1.5) for y in (-1.5, 1.5)] + [(0, cy, zs + 6.2)])
    n.c_kutu((0, (y0 + y1) / 2 + 0.05, Hb + 0.15), (orta * 2 + 0.7, y1 - y0 + 0.5, 0.35))
    n.c_kutu((0, y1 - 0.05, zb + 0.5), (orta * 2 + 0.4, 0.35, 1.0))
    n.c_kutu((0, y1 - 0.45, (zk + Hb) / 2 + 0.5), (orta * 2, 0.6, Hb - zk - 0.8))
    for x in xk:
        n.c_kutu((x, y1 - 0.45, 2.1), (0.6, 0.6, 2.6))
    n.c_kutu((0, y0 + co / 2, (zb + H) / 2), (orta * 2 - 0.4, co, H - zb + 0.6))
    n.c_kabuk([(x, y, z) for y in (yk + 0.4, yk - 5.2) for x, z in ((-orta - 0.4, H + 0.3), (orta + 0.4, H + 0.3), (0, H + 2.95))])
    n.c_kabuk([(x, y, z) for x in (-orta - 0.5, orta + 0.5) for y, z in ((y0, 0), (y0, 0.86), (y1 + 0.3, 0.86), (y1 + 2.2, 0.0))])
    n.bitir("Yapilar", [((0.75, 1, 0.5), 1.15), ((-0.8, -1, 0.7), 1.15), ((0, 1, 0.12), 2.0, (0, 9, 5.5))], False)


# ---------------------------------------------------------------- Çan kulesi
@model
def CanKulesi02():
    """9 x 9 m oturumlu, 27 m çan kulesi. Çan ayrı parça (Can), askı milinden sallanır. Çanlığın dört yanı açıktır."""
    n = Nesne("CanKulesi02", 9)
    yassi(n)
    mahya_hafif(n)
    KASA, SIVA = ["D6.10", "D6.9"], "D7.12"
    for i in range(6):                                           # merdiven standardı: 17 cm basamak, 25 cm derinlik; üst üste, aynı düzlemde taban yok
        w, z0, z1 = 9.9 - i * 0.5, -1.5 if i == 0 else i * 0.1725, (i + 1) * 0.1725
        n.kutu((0, 0, (z0 + z1) / 2), (w, w, z1 - z0), ["D6.8", "D6.9", "D6.10"][i % 3], pah=0.03, alt=(i == 0))
    ALT, UST, w0 = 1.05, 17.2, 6.4
    k = 0.17

    def daral(p):
        t = max(0, min(1, (p.z - ALT) / (UST - ALT)))
        s = 1 - k * t
        return Vector((p.x * s, p.y * s, p.z))
    with n.bicim(daral):
        for j, (p, r, w) in enumerate(cephe(w0, w0)):           # kaide: kapının önünde açık
            with n.yer(p, r):
                for a, b in (((-w / 2 - 0.25, -1.2), (1.2, w / 2 + 0.25)) if j == 0 else ((-w / 2 - 0.25, w / 2 + 0.25),)):
                    blok(n, ((a + b) / 2, 0, ALT + 0.45), (b - a, 0.5, 0.9), "D6.8", at="z-")
                    blok(n, ((a + b) / 2, 0, ALT + 0.98), (b - a, 0.34, 0.16), "D6.10")
        kat = [(ALT + 1.06, 6.9), (6.9, 12.0), (12.0, UST)]
        for j, (p, r, w) in enumerate(cephe(w0, w0)):
            with n.yer(p, r):
                D1 = [(0, z0 + 1.7, 0.72, 2.3, True) for z0, _ in kat]
                if j == 0:
                    D1[0] = (0, ALT + 0.0, 1.7, 3.1, True)
                n.duvar(-w / 2, w / 2, ALT, UST, D1, SIVA, 0.45, cam=lambda x, z: "D3.2" if z < ALT + 0.1 else "D11.13", pervaz="D6.9")
                for q in (D1[1:] if j == 0 else D1):
                    pencere(n, q[0], q[1], q[2], q[3], True, derin=0.45)
                if j == 0:                                       # kapı
                    for s in (-1, 1):
                        blok(n, (s * 0.43, -0.36, ALT + 1.15), (0.82, 0.12, 2.3), "D3.12", at="y- z-")
                        for zz in (0.35, 1.1, 1.85):
                            duz(n, s * 0.43, -0.28, ALT + zz, 0.78, 0.09, "D11.1")
                        blok(n, (s * 1.02, 0.1, ALT + 1.13), (0.36, 0.6, 2.26), "D6.10", at="y- z-")
                    n.kure((0.14, -0.25, ALT + 1.2), 0.06, "D11.10", 1)
                    bant(n, 0, ALT + 2.25, (0.85, 0.85), (1.2, 1.2), -0.07, 0.34, 7, KASA, 0.15)
                # sıvası dökülmüş taşlar
                g = random.Random(j + 3)
                konan = []                               # üst üste binen taş titrer: ikincisi konmaz
                for _ in range(9):
                    x, z = g.uniform(-w / 2 + 1.1, w / 2 - 1.1), g.uniform(3.5, UST - 0.8)
                    if abs(x) > 0.9:
                        for q in range(g.randint(1, 3)):
                            tx, tz, tc = x + q * 0.2 - 0.2, z + q * 0.33, g.choice(["D6.8", "D6.7", "D6.9"])
                            if not any(abs(tx - a) < 0.63 and abs(tz - b) < 0.31 for a, b in konan):
                                konan.append((tx, tz))
                                n.tas(tx, 0, tz, 0.62, 0.3, 0.045, tc)
        for (p, r) in koseler(w0, w0):
            with n.yer(p, (0, 0, r)):
                kose_taslari(n, ALT + 1.06, UST - 0.1, KASA, 1.05, 0.62, 0.55, 0.1)
        for z in (6.9, 12.0):
            blok(n, (0, 0, z), (w0 + 0.3, w0 + 0.3, 0.2), "D6.10")
            n.kutu((0, 0, z + 0.16), (w0 + 0.5, w0 + 0.5, 0.14), "D6.10", pah=0.04)
    wb = w0 * (1 - k)
    # seyir balkonu
    sacak(n, wb + 0.2, wb + 0.2, UST + 0.15, "D6.10", aralik=0.6)
    n.kutu((0, 0, UST + 0.42), (wb + 1.3, wb + 1.3, 0.3), "D6.10", pah=0.06)
    zb = UST + 0.57
    b = (wb + 1.0) / 2
    for a, c in (((b, b), (-b, b)), ((-b, b), (-b, -b)), ((-b, -b), (b, -b)), ((b, -b), (b, b))):
        korkuluk(n, (*a, zb), (*c, zb), 0.9, aralik=0.42)
    # çanlık: dört yana açık geniş kemer
    wc, zc = 4.3, zb + 5.0
    for (p, r, w) in cephe(wc, wc):
        with n.yer(p, r):
            dl = [(0, zb, 2.5, 4.05, True)]
            n.duvar(-w / 2, w / 2, zb, zc, dl, SIVA, 0.535, cam=None, pervaz="D6.9")
            with n.yer((0, -0.55, 0), (0, 0, 180)):
                n.duvar(-w / 2 + 0.55, w / 2 - 0.55, zb, zc, dl, "D7.13", 0.01, cam=None)
            zt = zb + 4.05 - 1.25
            bant(n, 0, zt, (1.25, 1.25), (1.5, 1.5), -0.05, 0.1, 9, KASA, 0.18)
            for s in (-1, 1):
                blok(n, (s * 1.38, 0.02, (zb + zt) / 2), (0.28, 0.16, zt - zb), "D6.10", at="y- z- z+")
                blok(n, (s * 1.42, 0.05, zt - 0.02), (0.46, 0.26, 0.2), "D6.10", at="y-")
    for (p, r) in koseler(wc, wc):
        with n.yer(p, (0, 0, r)):
            n.kutu((-0.2, -0.2, (zb + zc) / 2), (0.55, 0.55, zc - zb), "D6.10", pah=0.05)
    n.ag([(-wc / 2 + .3, -wc / 2 + .3, zc - 0.05), (wc / 2 - .3, -wc / 2 + .3, zc - 0.05), (wc / 2 - .3, wc / 2 - .3, zc - 0.05), (-wc / 2 + .3, wc / 2 - .3, zc - 0.05)], [(3, 2, 1, 0)], "D3.1", kapali=False)
    sacak(n, wc, wc, zc + 0.1, "D6.10", aralik=0.5)
    zt = n.kirma_kiremit(wc, wc, zc + 0.24, 0.62, KIREMIT, 0.55, 0.85, 0.85)
    n.torna([(0.3, zt - 0.15), (0.34, zt + 0.1), (0.16, zt + 0.22), (0.3, zt + 0.5), (0.2, zt + 0.8), (0, zt + 1.15)], "D6.10", 8, acik=True)
    # çan kirişi ve çan
    zk = zb + 3.45
    n.kutu((0, 0, zk), (wc - 0.5, 0.32, 0.32), "D3.2", pah=0.04)
    for s in (-1, 1):
        blok(n, (s * 1.25, 0, zk), (0.1, 0.38, 0.38), "D11.1")
    n.parca("Can", (0, 0, zk - 0.16))
    n.kutu((0, 0, zk - 0.26), (0.5, 0.3, 0.24), "D3.1", pah=0.03)
    for s in (-1, 1):
        n.boru([(s * 0.16, 0, zk - 0.36), (s * 0.2, 0, zk - 0.5), (s * 0.08, 0, zk - 0.62)], 0.045, "D11.7", 6)
    c = zk - 2.1
    n.torna([(0.80, c), (0.84, c + 0.06), (0.76, c + 0.2), (0.62, c + 0.45), (0.52, c + 0.85), (0.47, c + 1.15), (0.36, c + 1.38), (0.16, c + 1.5), (0, c + 1.52)],
            ["D11.9", "D11.10", "D11.10", "D11.9", "D11.10", "D11.10", "D11.9", "D11.9"], 12, acik=True)
    n.torna([(0, c + 1.4), (0.3, c + 1.28), (0.42, c + 0.85), (0.54, c + 0.4), (0.74, c), (0.80, c)], "D11.6", 12, acik=True)
    for z, r in ((0.3, 0.71), (1.05, 0.50)):
        n.torna([(r + 0.015, c + z - 0.03), (r + 0.03, c + z), (r - 0.02, c + z + 0.03)], "D11.11", 12, acik=True)
    n.boru([(0, 0, c + 1.4), (0, 0, c + 0.12)], 0.035, "D11.1", 6)
    n.kure((0, 0, c + 0.02), 0.14, "D11.2", 1)
    n.govde()
    # çarpışma (çanlık geçilebilir: yalnızca köşe ayakları)
    n.c_kutu((0, 0, -0.4), (9, 9, 1.5))
    n.c_kutu((0, 0, 0.5), (7.5, 7.5, 1.1))
    n.c_kabuk([(s * w / 2, t * w / 2, z) for s in (-1, 1) for t in (-1, 1) for w, z in ((w0 + 0.2, ALT), (wb + 0.2, UST))])
    n.c_kutu((0, 0, UST + 0.3), (wb + 1.3, wb + 1.3, 0.55))
    for s in (-1, 1):
        n.c_kutu((0, s * b, zb + 0.5), (2 * b + 0.3, 0.3, 1.0))
        n.c_kutu((s * b, 0, zb + 0.5), (0.3, 2 * b + 0.3, 1.0))
        for t in (-1, 1):
            n.c_kutu((s * 1.75, t * 1.75, (zb + zc) / 2), (0.95, 0.95, zc - zb))
    n.c_kutu((0, 0, zc - 0.35), (wc, wc, 0.9))
    w = wc / 2 + 0.55
    n.c_kabuk([(s * w, t * w, zc + 0.2) for s in (-1, 1) for t in (-1, 1)] + [(0, 0, zt + 0.1)])
    n.bitir("Yapilar", [((0.8, 1, 0.35), 1.1), ((-1, -0.7, 0.25), 2.6, (0, 0, 20.5)), ((0.1, 1, 0.12), 1.1)], True)


# ---------------------------------------------------------------- Liman kemeri
@model
def LimanKemeri02():
    """16 m'lik liman kapısı; ortadaki açıklık 10 m, altından cadde geçer ve uçulur. +Y kasaba yönü."""
    n = Nesne("LimanKemeri02", 5)
    yassi(n)
    mahya_hafif(n)
    g = random.Random(5)
    D, r, zu = 3.0, 5.05, 2.6
    H = zu + r + 2.35
    tas = ["D6.8", "D6.9", "D7.12", "D7.13"]
    for don in (0, 180):
        with n.yer((0, 0, 0), (0, 0, don)):
            with n.yer((0, D / 2 - 0.25, 0)):
                once = set(n.bm.faces)
                n.duvar(-5.4, 5.4, 0, H, [(0, 0, 2 * r, zu + r, True)], "D7.14", D / 2 - 0.25, cam=None, pervaz="D6.8")
                n.sil([f for f in n.bm.faces if f not in once and any(all(abs(v.co.x - e) < 1e-4 for v in f.verts) for e in (-r, r))])   # kule yüzüyle çakışan söve
                def bos(x, z, w, h):
                    for q in (x - w / 2, x + w / 2):
                        if math.hypot(q, max(0, z - h / 2 - zu)) < r + 0.75:
                            return True
                    return abs(x) < 0.95 and z > H - 1.75
                n.tas_duvar(-5.4, 5.4, 0.2, H - 0.1, 0, tas, (0.85, 0.42), 0.05, 0.05, 11 + don, bos, 0.045, seyrek=0.42)
                bant(n, 0, zu, (r - 0.02, r - 0.02), (r + 0.72, r + 0.72), -0.1, 0.16, 15, ["D6.7", "D6.8", "D7.12"], 0.28)   # kemer taşları
                n.kutu((0, 0.02, H + 0.02), (10.4, 0.4, 0.24), "D6.9", pah=0.05)
                n.kutu((0, 0.06, H - 0.3), (10.4, 0.24, 0.2), "D6.8", pah=0.04)
                for s in (-1, 1):
                    feneri(n, (s * 3.9, 0.1, 6.1), 0, 1.25)
                if don == 0:                                                  # çapa kabartması
                    with n.yer((0, 0.1, H - 0.98), (0, 0, 0), 0.78):
                        n.boru([(0, 0, 0.52), (0, 0, -0.62)], 0.085, "D6.3", 6)
                        n.boru([(-0.36, 0, 0.3), (0.36, 0, 0.3)], 0.07, "D6.3", 6)
                        n.boru([(-0.62, 0, -0.14), (-0.5, 0, -0.45), (0, 0, -0.68), (0.5, 0, -0.45), (0.62, 0, -0.14)], [0.04, 0.09, 0.1, 0.09, 0.04], "D6.3", 6)
                        n.boru([(math.cos(a) * 0.15, 0, 0.66 + math.sin(a) * 0.15) for a in [math.pi * 2 * i / 10 for i in range(10)]], 0.05, "D6.3", 5, kapali=True)
                        for s in (-1, 1):
                            n.prizma([(s * 0.72, 0.02), (s * 0.42, -0.1), (s * 0.66, -0.3)], 0.1, "D6.3", 'y')
    n.kutu((0, 0, H + 0.2), (10.4, D - 0.5, 0.3), "D6.9", pah=0.06)
    for i in range(9):                                                        # üst korkuluk taşları
        blok(n, (-4.6 + i * 1.15, 0, H + 0.48), (1.05, 0.7, 0.36), tas, at="z-")
    Wk, Dk, Hk = 2.95, 3.7, 11.4
    for s in (-1, 1):
        c = (s * (r + Wk / 2 - 0.0), 0)
        n.kutu((c[0], 0, 0.3), (Wk + 0.4, Dk + 0.4, 1.7), "D6.7", pah=0.06)
        for j, (p, q, w) in enumerate(cephe(Wk, Dk, c)):
            with n.yer(p, q):
                dl = [(0, 4.2, 0.75, 1.9, True), (0, 7.6, 0.75, 1.6, True)] if j % 2 == 0 else ([(0, 7.6, 0.75, 1.6, True)] if (j == 1) == (s > 0) else [])
                ust = Hk
                n.duvar(-w / 2, w / 2, 0.9, ust, dl, "D7.14", 0.4, cam="D11.13", pervaz="D6.8")
                for d in dl:
                    pencere(n, d[0], d[1], d[2], d[3], True, kasa="D6.8", derin=0.4, dograma="D3.2")
                n.tas_duvar(-w / 2 + 0.6, w / 2 - 0.6, 1.2, ust - 0.2, 0, tas, (0.95, 0.5), 0.05, 0.05, 31 + j, lambda x, z, ww, h, dl=dl: any(abs(x - d[0]) < d[2] / 2 + 0.6 and d[1] - 0.5 < z < d[1] + d[3] + 0.5 for d in dl), 0.045, seyrek=0.22)
                n.tas_duvar(-w / 2 - 0.1, w / 2 + 0.1, 0.0, 1.1, 0.2, ["D6.7", "D6.8"], (0.9, 0.5), 0.06, 0.05, 41 + j)
        for (p, q) in koseler(Wk, Dk, c):
            with n.yer(p, (0, 0, q)):
                kose_taslari(n, 1.15, Hk - 0.1, ["D6.8", "D6.7", "D6.9"], 0.72, 0.44, 0.46, 0.08)
        sacak(n, Wk, Dk, Hk + 0.05, "D6.9", c, aralik=0.48)
        zt = n.kirma_kiremit(Wk, Dk, Hk + 0.2, 0.62, KIREMIT, 0.5, 0.75, 0.72, c)
        n.kure((c[0], 0, zt + 0.25), 0.2, "D6.9", 1)
        n.c_kutu((c[0], 0, Hk / 2), (Wk + 0.2, Dk + 0.2, Hk + 0.4))
        n.c_kabuk([(c[0] + a * (Wk / 2 + 0.5), b * (Dk / 2 + 0.5), Hk + 0.15) for a in (-1, 1) for b in (-1, 1)] + [(c[0], 0, zt + 0.2)])
    for i in range(8):                                                        # kemer çarpışması: ince dilimler
        a0, a1 = math.pi * i / 8, math.pi * (i + 1) / 8
        n.c_kabuk([(x, y, z) for y in (-D / 2 + .25, D / 2 - .25) for x, z in ((-math.cos(a0) * r, zu + math.sin(a0) * r), (-math.cos(a1) * r, zu + math.sin(a1) * r), (-math.cos(a0) * r, H + 0.6), (-math.cos(a1) * r, H + 0.6))])
    n.bitir("Yapilar", [((0.5, 1, 0.3), 1.2), ((-0.8, -1, 0.6), 1.2), ((0.0, 1, 0.05), 1.2)], True)


# ---------------------------------------------------------------- Yıkık değirmen
@model
def YikikDegirmen01():
    """Old Mill Meadow: üst yarısı yıkılmış yuvarlak taş değirmen, kırık kanat kolları, sarmaşık ve dağılmış taşlar."""
    n = Nesne("YikikDegirmen01", 7)
    g = random.Random(7)
    NS = 26                                               # çevredeki taş sütunu sayısı
    kabartma = n.tas

    def levha(x, y, z, w, h, c, renk, pah=0.04):          # taşların çoğu düz renk, üçte biri kabartma
        if g.random() < 0.3:
            return kabartma(x, y, z, w, h, c, renk, pah)
        return duz(n, x, y + max(c * 0.6, 0.02), z, w, h, renk)
    R0, cev = 3.6, 2 * math.pi * 3.6
    TASLAR = ["D6.8", "D6.9", "D7.2", "D7.3", "D6.4"]

    def ust(x):                                           # yıkık üst kenar (çevre boyunca, taş sırasına yuvarlanır)
        a = x / R0
        h = 6.3 + 1.1 * math.cos(a - 2.6) + 0.7 * math.sin(2 * a + 0.5)
        h -= 3.0 * math.exp(-((a - 0.95) / 0.5) ** 2)
        return h

    def buk(p):
        a = p.x / R0
        r = (R0 + p.y) * (1 - 0.018 * p.z)
        return Vector((math.sin(a) * r, math.cos(a) * r, p.z))
    ds, kat = cev / NS, 0.6
    KAPI = (0, 0.1, 1.5, 2.7)

    def kapida(x, z, pay=0.0):
        r = KAPI[2] / 2 + pay
        return abs(x) < r and z < KAPI[1] + KAPI[3] - KAPI[2] / 2 or math.hypot(x, z - (KAPI[1] + KAPI[3] - KAPI[2] / 2)) < r
    pen = [(-1.95 * 1.1, 3.7, 0.75, 0.95), (6.6, 2.6, 0.75, 0.95)]
    with n.bicim(buk):
        for i in range(NS):                               # gövde: sıvalı dış yüz, taş iç yüz, basamaklı kırık üst
            x0, x1 = -cev / 2 + i * ds, -cev / 2 + (i + 1) * ds
            xm = (x0 + x1) / 2
            zt = round(ust(xm) / kat) * kat
            kom = [round(ust(((i + s) % NS + 0.5) * ds - cev / 2) / kat) * kat for s in (-1, 1)]
            sat = int(round(zt / kat))
            for j in range(-2, sat):
                z0, z1 = max(j * kat, -0.92), (j + 1) * kat
                zm = (z0 + z1) / 2
                if kapida(xm, zm) or any(abs(xm - p[0]) < p[2] / 2 + 0.05 and p[1] < zm < p[1] + p[3] for p in pen):
                    continue
                siva = j < sat - 2 and zm > 0.6 and g.random() > 0.12
                n.ag([(x1, 0, z0), (x0, 0, z0), (x0, 0, z1), (x1, 0, z1)], [(0, 1, 2, 3)], "D7.4" if siva else "D7.2", kapali=False)
                n.ag([(x0, -0.75, z0), (x1, -0.75, z0), (x1, -0.75, z1), (x0, -0.75, z1)], [(0, 1, 2, 3)], "D6.2", kapali=False)
                if not siva:
                    levha(xm, 0, zm, ds - 0.06, kat - 0.06, 0.08, g.choice(TASLAR), 0.06)
                with n.yer((0, -0.75, 0), (0, 0, 180)):
                    if g.random() < 0.4:
                        duz(n, -xm, 0.03, zm, ds - 0.08, kat - 0.08, g.choice(["D6.3", "D6.4", "D6.8"]))
            n.ag([(x0, 0, zt), (x0, -0.75, zt), (x1, -0.75, zt), (x1, 0, zt)], [(0, 1, 2, 3)], "D6.4", kapali=False)
            for s, zk in ((0, kom[0]), (1, kom[1])):      # yan komşudan yüksek kalan kırık kenarlar
                if zk < zt:
                    x = x0 if s == 0 else x1
                    n.ag([(x, 0, zk), (x, -0.75, zk), (x, -0.75, zt), (x, 0, zt)], [(0, 1, 2, 3) if s == 0 else (3, 2, 1, 0)], "D6.3", kapali=False)
            if g.random() < 0.85:                         # en üstte tek tek duran taşlar
                blok(n, (xm, -0.36, zt + 0.16), (ds * g.uniform(0.7, 1.0), g.uniform(0.5, 0.72), 0.34), TASLAR, (0, g.uniform(-5, 5), g.uniform(-10, 10)))
        for p in pen:                                     # kırık pencere boşlukları: iç yüzler ve söveler
            x, z, w, h = p
            xi = [xm for xm in [-cev / 2 + (i + 0.5) * ds for i in range(NS)] if abs(xm - x) < w / 2 + 0.05]
            a, b = min(xi) - ds / 2, max(xi) + ds / 2
            z0 = math.ceil((z - kat / 2) / kat) * kat
            z1 = z0 + math.ceil(h / kat) * kat
            zs = [j * kat for j in range(0, 20) if z < (j + 0.5) * kat < z + h]
            z0, z1 = min(zs), max(zs) + kat
            za, zc_ = z0 + 0.016, z1 - 0.016                 # iç yüzler deliğin içine bakar, kırık üstle çakışmaz
            n.ag([(a, 0, za), (b, 0, za), (b, 0, zc_), (a, 0, zc_), (a, -0.75, za), (b, -0.75, za), (b, -0.75, zc_), (a, -0.75, zc_)],
                 [(4, 5, 1, 0), (5, 6, 2, 1), (6, 7, 3, 2), (7, 4, 0, 3)], "D6.3", kapali=False)
            blok(n, ((a + b) / 2, 0.05, z0 - 0.08), (b - a + 0.4, 0.3, 0.2), "D6.9")
            blok(n, ((a + b) / 2, 0.05, z1 + 0.12), (b - a + 0.5, 0.3, 0.26), "D6.8")
            for s in (a - 0.1, b + 0.1):
                blok(n, (s, 0.04, (z0 + z1) / 2), (0.22, 0.2, z1 - z0), "D6.9", at="z- z+")
        # kapı: taş söve, kemer, çakılmış tahtalar
        zk = KAPI[1] + KAPI[3] - 0.75
        n.ag([(x, -0.35, z) for x, z in ((-1.1, 0), (1.1, 0), (1.1, 3.4), (-1.1, 3.4))], [(3, 2, 1, 0)][0:1], "D3.0", kapali=False)
        for s in (-1, 1):
            for j in range(5):
                blok(n, (s * (0.95 + 0.06 * (j % 2)), -0.1, 0.2 + j * 0.42), (0.5 + 0.12 * (j % 2), 0.62, 0.4), TASLAR[:4])
        bant(n, 0, zk, (0.72, 0.72), (1.2, 1.2), -0.42, 0.16, 7, ["D6.8", "D7.3", "D6.4"])
        for i in range(5):
            x = -0.6 + i * 0.3
            h = zk + math.sqrt(max(0, 0.72 ** 2 - x * x)) - 0.02
            blok(n, (x, -0.28, h / 2 + 0.02), (0.27, 0.06, h), ["D3.2", "D3.3", "D3.7"], at="y- z-")
        blok(n, (0, -0.2, 1.2), (1.55, 0.06, 0.2), "D3.4", (0, 14, 0), "y-")
        blok(n, (0.02, -0.19, 1.95), (1.5, 0.06, 0.2), "D3.8", (0, -18, 0), "y-")
        n.tas_duvar(-cev / 2, cev / 2, -0.4, 0.75, 0.04, ["D6.7", "D6.8", "D6.4"], (1.25, 0.56), 0.14, 0.05, 3, lambda x, z, w, h: abs(x) < 1.35, 0.06)
        # sarmaşık
        for (xs, zs, kol) in ((4.0, 0, 5), (5.6, 0, 4), (-7.5, 0, 4)):
            for k in range(kol):
                P = [Vector((xs, 0.1, 0))]
                yon = g.uniform(-0.5, 0.5)
                boy = g.uniform(3, 5.4)
                for i in range(9):
                    yon += g.uniform(-0.35, 0.35)
                    P.append(P[-1] + Vector((yon * boy / 12, 0, boy / 9)))
                P = [p for p in P if p.z < ust(p.x) - 0.2]
                P = P[::2]
                if len(P) < 3:
                    continue
                n.boru(P, [0.045 * (1 - 0.8 * i / len(P)) + 0.008 for i in range(len(P))], "D3.1", 3, kapak=False)
                for i, p in enumerate(P):
                    for q in range(3 if i else 6):
                        a = g.uniform(0, 6.28)
                        b = g.uniform(0.38, 0.6)
                        o = p + Vector((g.uniform(-0.3, 0.3), g.uniform(0.07, 0.18), g.uniform(-0.3, 0.3)))
                        d = Vector((math.cos(a) * 0.6, 0.25, -0.7)).normalized()
                        y = d.cross(Vector((0, 1, 0))).normalized()
                        n.yaprak([o - y * b * 0.45, o + d * b, o + y * b * 0.45], g.choice(["D1.0", "D1.1", "D1.2", "D1.3"]), kal=0.02)
    # iç zemin ve çökmüş kirişler
    n.torna([(2.9, 0.12), (0, 0.12)], "D4.1", 20, acik=True)
    n.silindir((-3.1, 1.2, 5.4), (3.2, -0.9, 5.9), 0.17, "D3.2", 8)
    n.silindir((-2.9, -1.2, 5.6), (2.6, -2.1, 5.3), 0.15, "D3.3", 8)
    n.silindir((-2.3, 1.9, 4.6), (1.4, -1.3, 0.5), 0.16, "D3.3", 8)
    n.silindir((-0.4, -2.6, 3.4), (1.7, 1.6, 0.3), 0.13, "D3.7", 8)
    for k in range(9):
        n.kaya((g.uniform(-1.8, 1.8), g.uniform(-1.9, 1.5), 0.05), (g.uniform(0.5, 0.9), g.uniform(0.4, 0.7), g.uniform(0.3, 0.5)), ["D6.3", "D6.4", "D6.8", "D6.9"], k, bol=1)
    # ana mil ve kırık kanat kolları (+Y'ye bakar)
    n.silindir((0.2, -1.2, 5.75), (0.0, 4.6, 5.2), 0.27, "D3.2", 10, r2=0.23)
    for y in (3.3, 4.05):
        t = (y + 1.2) / 5.8
        n.halka(0.2, 0.3, -0.05, 0.05, "D11.1", 10, (0.2 - 0.2 * t, y, 5.75 - 0.55 * t), (-95, 0, 0))
    g2 = Vector((0.0, 4.45, 5.22))
    for aci, boy, kirik in ((28, 5.4, False), (208, 4.6, False), (118, 2.1, True), (298, 3.0, True)):
        with n.yer(g2, (-5, aci, 0)):
            n.kutu((0, 0, boy / 2), (0.2, 0.17, boy), "D3.3", pah=0.02)
            if kirik:
                n.prizma([(-0.1, 0), (0.1, 0), (0.07, 0.35), (0.0, 0.1), (-0.06, 0.28)], 0.15, "D3.4", 'y', (0, 0, boy - 0.02))
            for k in range(1, int(boy / 1.1) + 1):
                if g.random() < 0.85:
                    n.kutu((g.uniform(-0.15, 0.2), 0.09, k * 1.1), (g.uniform(0.9, 1.5), 0.08, 0.1), ["D3.4", "D3.8"], (0, g.uniform(-9, 9), 0), pah=0.01)
            if boy > 4:
                n.kutu((0.62, 0.09, boy * 0.6), (0.08, 0.07, boy * 0.55), "D3.8", (0, 2, 0), pah=0.01)
    # çevreye dağılmış taşlar, tahtalar, otlar
    for k in range(30):
        a = g.gauss(0.9, 0.8) if k < 20 else g.uniform(0, 6.28)
        r = g.uniform(4.0, 6.6) if k < 20 else g.uniform(4.0, 5.0)
        x, y = max(-5.4, min(5.4, math.sin(a) * r)), max(-4.9, min(4.9, math.cos(a) * r))
        if abs(x) < 1.4 and y > 0:
            continue
        s = g.uniform(0.35, 0.85)
        if k % 3:
            blok(n, (x, y, s * 0.24), (s, s * 0.7, s * 0.52), TASLAR, (g.uniform(-18, 18), g.uniform(-18, 18), g.uniform(0, 180)))
        else:
            n.kaya((x, y, -0.05), (s * 1.2, s, s * 0.75), ["D6.2", "D6.3", "D6.4"], k + 60, bol=2)
    for (x, y, d, b) in ((-4.6, 2.6, 25, 2.6), (-4.9, 3.2, -30, 2.0), (5.2, 2.2, 70, 2.4)):
        blok(n, (x, y, 0.12), (b, 0.2, 0.12), ["D3.3", "D3.8"], (0, 4, d))
    for k in range(34):
        a = g.uniform(0, 6.28)
        r = g.uniform(3.8, 5.6)
        if abs(math.sin(a) * r) < 1.2 and math.cos(a) > 0:
            continue
        for j in range(4):
            b = g.uniform(0, 6.28)
            o = Vector((math.sin(a) * r, math.cos(a) * r, 0))
            u = o + Vector((math.cos(b) * 0.5, math.sin(b) * 0.5, 1)).normalized() * g.uniform(0.35, 0.65)
            s = Vector((-math.sin(b), math.cos(b), 0)) * 0.07
            n.yaprak([o - s, o + s, u], ["D0.1", "D0.3", "D0.4"])
    for k in range(12):                                   # çarpışma: halka duvar
        a = 2 * math.pi * k / 12
        if math.cos(a) > 0.95:
            continue
        h = ust(((a + math.pi) % (2 * math.pi) - math.pi) * R0) - 0.2
        n.c_kabuk([(math.sin(a + q) * r, math.cos(a + q) * r, z) for q in (-0.262, 0.262) for r in (2.8, 3.7) for z in (0, h)])
    n.c_kutu((0, 3.3, 1.4), (1.9, 0.8, 2.8))
    n.bitir("Yapilar", [((0.55, 1, 0.55), 1.1), ((-1, -0.75, 0.8), 1.1), ((0.1, 1, 0.12), 1.1)], True)


# ---------------------------------------------------------------- Kazıklı kuş evi (Reedmarsh)
def saz_cati(n, W, D, z, egim, sacak=0.5, kat=6, c=(0, 0), renk=("D5.7", "D5.8", "D5.8", "D5.9")):
    """Beşik saz çatı: üst üste binen saz katmanları, saçaklı uçlar, örgülü mahya. Mahya Y boyunca."""
    X, Y = c
    w, d = W / 2 + sacak, D / 2 + sacak * 0.8
    g = n.rng
    nr = Vector((egim, 0, 1)).normalized()
    for s in (-1, 1):
        for k in range(kat):
            t0, t1 = k / kat, min(1.0, (k + 1.3) / kat)
            dk = d + 0.018 * (kat - 1 - k) + (0.009 if s < 0 else 0)      # uç yüzleri üst üste binmez
            m = int(2 * dk / 0.34)
            onceki = None
            for i in range(m):
                y0, y1 = Y - dk + i * 2 * dk / m, Y - dk + (i + 1) * 2 * dk / m
                sark = g.uniform(0.0, 0.1) + (0.05 if k == 0 else 0)
                a = Vector((w * (1 - t0) + sark, 0, z + w * egim * t0 - sark * egim))
                b = Vector((w * (1 - t1), 0, z + w * egim * t1))
                e = 0.14
                P = []
                for yy in (y0, y1):
                    P += [(X + s * a.x, yy, a.z), (X + s * (a.x + nr.x * e * 0.9), yy, a.z + nr.z * e), (X + s * (b.x + nr.x * 0.05), yy, b.z + 0.05), (X + s * b.x, yy, b.z)]
                Y_ = [(0, 4, 5, 1), (1, 5, 6, 2)]              # saçak ucu ve üst yüz
                if i == 0:
                    Y_.append((0, 1, 2, 3))
                if i == m - 1:
                    Y_.append((7, 6, 5, 4))
                if k == kat - 1:                                # mahyadaki üst uç
                    Y_.append((6, 7, 3, 2))
                if s < 0:
                    Y_ = [f[::-1] for f in Y_]
                n.ag(P, Y_, g.choice(renk), kapali=False)
    zt = z + w * egim
    for s in (-1, 1):                                     # çatı altı
        P = [(X + s * w, Y - d, z - 0.01), (X, Y - d, zt - 0.01), (X, Y + d, zt - 0.01), (X + s * w, Y + d, z - 0.01)]
        n.ag(P, [(0, 1, 2, 3) if s > 0 else (3, 2, 1, 0)], "D5.6", kapali=False)
    m = int(2 * d / 0.6)
    for i in range(m):                                    # mahya örgüsü
        y = Y - d + (i + 0.5) * 2 * d / m
        P = [(X + dx * k_, y + dy, zt + 0.1 + dz) for dz, k_ in ((-0.1, 0.25), (0.1, 0.13)) for dy in (-d / m + 0.02, d / m - 0.02) for dx in (-1, 1)]
        blok8(n, P, [renk[0], renk[1]], "z-")
    for s in (-1, 1):
        n.boru([(X + s * 0.24, Y - d - 0.05, zt + 0.08), (X + s * 0.24, Y + d + 0.05, zt + 0.08)], 0.035, "D3.2", 4, kapak=False)
    for e in (-1, 1):                                     # alın tahtaları
        for s in (-1, 1):
            n.boru([(X + s * (w + 0.05), Y + e * d, z - 0.03), (X, Y + e * d, zt - 0.0)], 1.0, "D3.2", kesit=[(-0.05, -0.09), (0.05, -0.09), (0.05, 0.09), (-0.05, 0.09)], yukari=(0, 0, 1))
    return zt


def kazikli_ev(ad, tohum, W, D, siva, kepenk, kapi, yuk=1.9, ikinci=False):
    """Kuş boyu (0,63) kazıklı ev: saz çatı, veranda, merdiven, ağ ve sepetler. Pivot su/çamur seviyesi; +Y giriş."""
    n = Nesne(ad, tohum)
    g = random.Random(tohum)
    PW, PD = W + 1.3, D + 2.6                              # platform
    py = 0.65
    for x in (-PW / 2 + 0.3, 0, PW / 2 - 0.3):            # kazıklar
        for y in (py - PD / 2 + 0.3, py, py + PD / 2 - 0.3):
            e = g.uniform(-0.08, 0.08)
            n.silindir((x + e, y - e, -1.8), (x, y, yuk - 0.2), 0.14, ["D3.7", "D3.6", "D3.8"], 6, r2=0.12, kapak=(False, False))
            n.torna([(0.14, 0.22), (0.14, 0.34)], "D1.0", 6, (x + e * 0.5, y - e * 0.5, 0), acik=True)
    for y in (py - PD / 2 + 0.3, py, py + PD / 2 - 0.3):
        blok(n, (0, y, yuk - 0.28), (PW + 0.2, 0.18, 0.2), "D3.2")
        for s in (-1, 1):
            n.boru([(s * (PW / 2 - 0.3), y, yuk - 1.1), (s * (PW / 2 - 1.1), y, yuk - 0.36)], 0.06, "D3.3", 4, kapak=False)
    m = int(PD / 0.45)
    for i in range(m):
        y = py - PD / 2 + (i + 0.5) * PD / m
        blok(n, (g.uniform(-0.04, 0.04), y, yuk - 0.1), (PW + g.uniform(0, 0.14), PD / m - 0.03, 0.09), ["D3.4", "D3.5", "D3.9", "D3.3"])
    zf = yuk - 0.055
    H = 1.75
    kw, kh = 0.62, 1.3
    for j, (p, r, w) in enumerate(cephe(W, D)):            # gövde: sıvalı duvar, ahşap dikmeler, gömülü pencereler
        with n.yer((p[0], p[1], zf), r):
            dl = [(-W * 0.17 if ikinci else 0, 0.016, kw, kh - 0.016, True), (W * 0.28, 0.62, 0.5, 0.6, True)] + ([(-W * 0.34 if not ikinci else -W * 0.40, 0.62, 0.42, 0.6, True)] if not ikinci else []) if j == 0 else [(0, 0.62, 0.55, 0.6, True)]
            n.duvar(-w / 2, w / 2, 0, H, dl, siva, 0.14, cam=lambda x, z: kapi if z < 0.1 else "D11.13", pervaz="D3.3")
            for d in dl:
                x, z, ww, h = d[:4]
                r0 = ww / 2
                bant(n, x, z + h - r0, (r0 - 0.015, r0 - 0.015), (r0 + 0.08, r0 + 0.08), -0.04, 0.06, 4, "D3.4")
                for s in (-1, 1):
                    blok(n, (x + s * (r0 + 0.025), 0.01, z + (h - r0) / 2), (0.08, 0.1, h - r0), "D3.4", at="y- z- z+")
                if z > 0.1:
                    blok(n, (x, 0.04, z - 0.045), (ww + 0.24, 0.18, 0.06), "D3.5", at="y-")
                    duz(n, x, -0.08, z + h / 2 - 0.03, 0.045, h - 0.06, "D3.5")
                    duz(n, x, -0.08, z + h * 0.45, ww, 0.045, "D3.5")
                    for s in (-1, 1):
                        blok(n, (x + s * (ww * 0.78 + 0.07), 0.035, z + h * 0.42), (ww * 0.48, 0.035, h * 0.84), kepenk, at="y-")
                        duz(n, x + s * (ww * 0.78 + 0.07), 0.07, z + h * 0.42, ww * 0.48, 0.07, "D3.5")
                else:
                    for q in (-0.2, 0, 0.2):
                        blok(n, (x + q, -0.1, 0.5), (0.18, 0.04, 1.0), kapi, at="y- z-")
                    for zz in (0.25, 0.8):
                        duz(n, x, -0.06, zz, 0.56, 0.08, "D3.1")
                    n.kure((x + 0.2, -0.05, 0.55), 0.03, "D11.10", 1)
    for (p, r) in koseler(W, D):
        with n.yer((p[0], p[1], zf), (0, 0, r)):
            blok(n, (-0.03, -0.03, H / 2), (0.17, 0.17, H), "D3.2", at="z- z+")
    blok(n, (0, 0, zf + H + 0.03), (W + 0.2, D + 0.2, 0.12), "D3.2")
    eg = 0.95
    z0 = zf + H - 0.32
    zt = saz_cati(n, W, D, z0, eg, 0.5, 4)
    for e in (-1, 1):                                      # üçgen alın duvarı
        hh = zt - 0.08
        with n.yer((0, e * D / 2, 0), (0, 0, 0 if e > 0 else 180)):
            n.ag([(W / 2, 0, zf + H), (-W / 2, 0, zf + H), (0, 0, zf + H + W / 2 * eg + 0.1)], [(0, 1, 2)], siva, kapali=False)
            n.torna([(0.2, 0.0), (0.2, 0.06), (0.13, 0.07)], "D3.4", 8, (0, 0, zf + H + W * 0.17), (-90, 0, 0), acik=True)
            n.torna([(0.14, 0.03), (0, 0.03)], "D11.13", 8, (0, 0, zf + H + W * 0.17), (-90, 0, 0), acik=True)
    # veranda: ince direkler, ayrı küçük saçak, korkuluk
    yv = D / 2 + 1.35
    for s in (-1, 1):
        n.silindir((s * (W / 2 - 0.05), yv, zf), (s * (W / 2 - 0.05), yv, zf + 1.5), 0.06, "D3.3", 5, kapak=(False, False))
    n.boru([(-W / 2 - 0.25, yv, zf + 1.5), (W / 2 + 0.25, yv, zf + 1.5)], 0.06, "D3.3", 4)
    mm = int((W + 0.5) / 0.55)
    for i in range(mm):
        x = -W / 2 - 0.25 + (i + 0.5) * (W + 0.5) / mm
        for k in range(3):
            y0, y1 = yv + 0.32 - k * 0.6 + g.uniform(-0.05, 0.05), yv - 0.5 - k * 0.6
            z0k, z1k = zf + 1.47 + k * 0.17, zf + 1.47 + k * 0.17 + 0.25
            blok(n, (x, (y0 + y1) / 2, (z0k + z1k) / 2 + 0.05), ((W + 0.5) / mm - 0.02, math.hypot(y0 - y1, 0.25), 0.07), SAMAN, (-16, 0, 0))
    X, Yo = PW / 2 - 0.12, py + PD / 2 - 0.12
    mer = -PW / 2 + 0.95 if not ikinci else PW / 2 - 0.95  # merdiven boşluğu
    ips = [((-X, Yo), (mer - 0.58, Yo)), ((mer + 0.58, Yo), (X, Yo)), ((X, Yo), (X, D / 2 + 0.2)), ((-X, Yo), (-X, D / 2 + 0.2))]
    for a, b in ips:
        L = math.dist(a, b)
        if L < 0.3:
            continue
        kk = max(1, round(L / 1.1))
        for i in range(kk + 1):
            q = (a[0] + (b[0] - a[0]) * i / kk, a[1] + (b[1] - a[1]) * i / kk)
            n.silindir((*q, zf), (*q, zf + 0.62), 0.045, "D3.3", 4, kapak=(False, True))
        # ip korkuluk çarpışmada katıdır: ince duvar (Oturum 40; CarpismaUretici "fbxEkli")
        # yan kutu biraz kısadır: köşesi ön kutuyla çakışırsa Unity ikisini tek parça sayıp verandayı görünmez blokla doldurur
        yan = 0.02 if a[0] == b[0] else 0
        n.c_kutu(((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, zf + 0.33), (abs(a[0] - b[0]) + 0.09 - yan, abs(a[1] - b[1]) + 0.09 - yan, 0.66 - yan))
        for zz, sark in ((0.56, 0.05), (0.3, 0.05)):
            for i in range(kk):
                P = [(a[0] + (b[0] - a[0]) * (i + t) / kk, a[1] + (b[1] - a[1]) * (i + t) / kk, zf + zz - sark * 4 * t * (1 - t)) for t in (0, 0.5, 1)]
                n.boru(P, 0.018, "D5.8", 3, kapak=False)
    # merdiven: platformun önünde sahanlık, sonra ön kenar boyunca yana iner. Basamak ~11,5 cm, eğim ~28 derece,
    # genişlik 1,2 m: kuş boyu merdiven standardı (Safa, Oturum 39)
    yan = 1 if not ikinci else -1                          # iniş yönü
    MG, YK = 1.2, py + PD / 2
    ym = YK + MG / 2 + 0.02
    blok(n, (mer, ym, zf - 0.045), (1.24, MG, 0.09), "D3.4")
    for q in (-0.52, 0.52):
        n.silindir((mer - yan * 0.5, ym + q, -1.8), (mer - yan * 0.5, ym + q, zf - 0.08), 0.09, "D3.7", 6, kapak=(False, False))
        n.silindir((mer + yan * 0.5, ym + q, -1.8), (mer + yan * 0.5, ym + q, zf - 0.08), 0.09, "D3.6", 6, kapak=(False, False))
    inis = zf + 0.7
    adet = round(inis / 0.115)
    yuks, der = inis / adet, 0.215
    xb = mer + yan * 0.62
    for i in range(adet):
        blok(n, (xb + yan * der * (i + 0.5), ym, zf - yuks * (i + 1) - 0.025), (der + 0.03, MG - 0.1, 0.05), ("D3.4", "D3.5", "D3.9")[i % 3])
    xe, ze = xb + yan * der * adet, zf - inis
    for q in (-MG / 2 + 0.05, MG / 2 - 0.05):              # limon kirişi
        n.boru([(xb - yan * 0.02, ym + q, zf - 0.13), (xe, ym + q, ze - 0.13)], 1.0, "D3.3", kesit=[(-0.04, -0.11), (0.04, -0.11), (0.04, 0.09), (-0.04, 0.09)], yukari=(0, 0, 1))
    orta = adet // 2
    for q in (-MG / 2 + 0.1, MG / 2 - 0.1):
        n.silindir((xb + yan * der * orta, ym + q, -1.8), (xb + yan * der * orta, ym + q, zf - yuks * orta - 0.12), 0.07, "D3.7", 6, kapak=(False, False))
    # dış yanda ve sahanlığın ucunda korkuluk
    yd = ym + MG / 2 - 0.05
    noktalar = [(mer - yan * 0.57, YK + 0.08, zf), (mer - yan * 0.57, yd, zf), (xb, yd, zf)]
    noktalar += [(xb + yan * der * adet * t, yd, zf - inis * t) for t in (0.33, 0.66, 0.97)]
    for q in noktalar:
        n.silindir(q, (q[0], q[1], q[2] + 0.62), 0.045, "D3.3", 4, kapak=(False, True))
    for zz in (0.58, 0.32):
        n.boru([(q[0], q[1], q[2] + zz) for q in noktalar], 0.03 if zz > 0.5 else 0.02, "D3.4", 4)
    # yaşam izleri: fener, balık sepeti, saksılar
    n.boru([(W / 2 - 0.05, yv, zf + 1.35), (W / 2 - 0.05, yv + 0.3, zf + 1.42)], 0.02, "D11.1", 5)
    n.torna([(0.03, -0.22), (0.07, -0.19), (0.085, -0.03), (0.1, -0.01), (0.02, 0.05), (0, 0.06)], ["D11.1", "D14.1", "D11.1", "D11.1", "D11.1"], 6, (W / 2 - 0.05, yv + 0.3, zf + 1.38), acik=True)
    sx = -PW / 2 + 0.42 if ikinci else PW / 2 - 0.42
    n.torna([(0.15, 0), (0.2, 0.2), (0.2, 0.24), (0.17, 0.24), (0.14, 0.05), (0, 0.05)], ["D5.7", "D5.8", "D5.8", "D5.6", "D5.6"], 10, (sx, D / 2 + 0.9, zf), acik=True)
    for i in range(4):
        a = i * 1.57
        with n.yer((sx + math.cos(a) * 0.08, D / 2 + 0.9 + math.sin(a) * 0.08, zf + 0.16), (50, 0, math.degrees(a))):
            n.kure((0, 0, 0.06), 0.06, ["D9.3", "D11.4", "D9.13"], 1, (0.5, 0.8, 1.7))
            n.prizma([(-0.05, 0), (0.05, 0), (0, -0.07)], 0.02, "D9.2", 'y', (0, 0, 0.2), (0, 180, 0))
    for s, x in ((1, W / 2 + 0.28), (-1, -W / 2 - 0.28)):
        n.torna([(0.11, 0), (0.19, 0.23), (0.15, 0.26), (0, 0.21)], ["D8.12", "D8.13", "D4.0"], 8, (x, D / 2 - 0.1, zf), acik=True)
        for i in range(5):
            a = i * 1.26
            n.yaprak_dal((x, D / 2 - 0.1, zf + 0.22), (math.cos(a), math.sin(a), 1.3), 0.3, 0.13, YAPRAK, 0.4, 0.01)
        for i in range(3):
            a = i * 2.1 + 0.4
            uc = (x + math.cos(a) * 0.1, D / 2 - 0.1 + math.sin(a) * 0.1, zf + 0.42 + 0.03 * i)
            n.cicek(uc, 0.09, "D12.2" if s > 0 else "D12.0", "D12.1", 4, (25, 0, math.degrees(a) + 90))
    n.torna([(0.12, 0), (0.1, 0.6), (0.14, 0.58), (0.14, 0.68), (0.07, 0.68)], ["D8.12", "D8.13", "D8.13", "D8.13"], 6, (W * 0.22, -D * 0.22, zt - 0.6), acik=True)
    if ikinci:                                             # ikinci tip: yanda küçük kiler ve tünek
        with n.yer((-W / 2 - 0.02, -D * 0.1, zf), (0, 0, 90)):
            blok(n, (0, 0.28, 0.5), (1.1, 0.56, 1.0), "D3.4", at="y- z-")
            for i in range(5):
                duz(n, -0.44 + i * 0.22, 0.58, 0.5, 0.2, 0.96, ["D3.3", "D3.4", "D3.5"])
            blok(n, (0, 0.3, 1.1), (1.3, 0.85, 0.09), "D5.7", (-18, 0, 0))
        n.silindir((PW / 2 - 0.2, py - PD / 2 + 0.2, zf), (PW / 2 - 0.2, py - PD / 2 + 0.2, zf + 2.1), 0.055, "D3.3", 7)
        n.boru([(PW / 2 - 0.65, py - PD / 2 + 0.2, zf + 2.0), (PW / 2 + 0.25, py - PD / 2 + 0.2, zf + 2.0)], 0.04, "D3.4", 6)
    n.c_kutu((0, py, zf - 0.05), (PW, PD, 0.1))              # tahta aralığı bırakmayan düz döşeme; gövde ve çatı görünüşten gelir
    n.bitir("Yapilar", [((0.75, 1, 0.5), 1.1), ((-1, -0.7, 0.5), 1.1), ((0.1, 1, 0.1), 1.1)], True, zemin=(0.16, 0.30, 0.32, 1))


@model
def KazikliKusEvi01():
    kazikli_ev("KazikliKusEvi01", 11, 3.4, 3.0, "D7.5", "D9.7", "D3.12")


@model
def KazikliKusEvi02():
    kazikli_ev("KazikliKusEvi02", 12, 3.0, 3.6, "D10.0", "D9.12", "D9.2", yuk=2.3, ikinci=True)


calistir()
