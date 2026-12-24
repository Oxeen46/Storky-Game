# Storky · Kuş ekleri: şapka, gözlük, atkı, başörtüsü, ibik, tepelik, yüz halkası
#
# KusUret.uret çağırır. Her işlev (y, S, K, ...) alır; y: Yapici, S: kuşun biçimi (KusUret.Sekil).
# Şapkalar InsanParca'dakilerdir: insan başı ölçüsünde kurulur, sonra kuşun başına taşınıp küçültülür.

import math
from mathutils import Vector, Matrix
import InsanParca as P
from InsanUret import cember, olcekle, tasi, yumusak, EX, EY, EZ
from KusUret import R, goz_yeri, yol_halkalari, tuy

INSAN_ALIN, INSAN_YARI = Vector((0, .014, 1.674)), .134     # insan şapkalarının oturduğu yer ve oradaki baş yarıçapı


# ---------------------------------------------------------------- Şapka
def sapka(y, S, K, tur=None, olcek=1.0, egim=0, yana=0, geri=0.0, yukari=0.0, **ayar):
    """InsanParca'dan bir şapkayı başın üstüne oturtur. egim: önü yukarı, yana: sağa yatık (derece)."""
    n = len(y.bm.verts)
    tur(y, K, **ayar)
    y.bm.verts.ensure_lookup_table()
    k = S.basR * .93 / INSAN_YARI * olcek
    yer = S.bas + Vector((0, -geri, S.basR * .50 + yukari))
    M = Matrix.Translation(yer) @ Matrix.Rotation(R(yana), 4, 'Y') @ Matrix.Rotation(R(egim), 4, 'X') @ olcekle(Matrix(), k * 1.03, k * 1.12, k) @ Matrix.Translation(-INSAN_ALIN)
    for v in list(y.bm.verts)[n:]: v.co = M @ v.co


def kayik_sapka(y, S, K, renk=(10, 9), bant=(9, 15), egim=4):
    """Dondurmacının kâğıt şapkası: önü ve arkası sivrilen kayık."""
    r = S.basR
    M = Matrix.Translation(S.bas + EZ * (r * .52)) @ Matrix.Rotation(R(egim), 4, 'X')
    hs = []
    for en, boy, z, uc in ((.86, .98, -.02, 0), (.88, 1.02, .22, .02), (.86, 1.02, .24, .02), (.62, 1.02, .62, .16), (.40, .92, .60, .14), (.20, .80, .46, .10)):
        hs.append([M @ Vector((r * en * math.sin(a) * (1 - .25 * abs(math.cos(a)) ** 3), r * boy * math.cos(a), r * (z + uc * math.cos(a) ** 4)))
                   for a in (2 * math.pi * j / 14 for j in range(14))])
    y.loft(hs, "sapka", [bant, bant, renk, renk, renk], M @ Vector((0, 0, r * .1)), M @ Vector((0, 0, r * .42)))


def ortu(y, S, K, renk=(9, 0), kenar=(10, 0), aci=66, bag=True):
    """Başörtüsü: yüzü açık bırakan başlık, çene altında düğüm ve iki uç."""
    F = Vector((0, .98, -.20)).normalized()
    X, H = EX, EX.cross(F).normalized()
    r = S.basR
    hs, renkler = [], []
    for a, k, c in ((aci - 7, .96, kenar), (aci - 6, 1.10, kenar), (aci + 5, 1.13, kenar), (aci + 7, 1.10, renk), (aci + 32, 1.10, renk), (aci + 58, 1.11, renk), (aci + 82, 1.14, renk)):
        h = []
        for j in range(16):
            b = 2 * math.pi * j / 16
            d = F * math.cos(R(a)) + (X * math.sin(b) + H * math.cos(b)) * math.sin(R(a))
            alt = yumusak(.25, .95, -math.cos(b))       # çene altında boyna girer
            h.append(S.bas + Vector((d.x * S.basX / r, d.y, d.z)) * r * (k * (1 - .10 * alt)))
        hs.append(h); renkler.append(c)
    y.loft(hs, "sapka", renkler[1:], S.bas + F * (r * .30), S.bas - F * (r * 1.16) - EZ * (r * .10))
    if bag:
        d = S.isin(S.bas + Vector((0, r * 3, -r * 1.02)), -EY)[0] + EY * (r * .07)
        y.kure(olcekle(tasi(*d), r * .17, r * .14, r * .14), "sapka", kenar, 7, 5)
        for s in (1, -1):        # yanaktan düğüme inen bağ
            yol = []
            for f in (0, .35, .7, 1):
                v = Vector((s * .74, .46, -.40)).lerp(d - S.bas, f)
                yol.append(S.bas_yuzeyi(v, r * .05) if f < 1 else d)
            y.serit(yol, [(p - S.bas).normalized() for p in yol], r * .30, r * .08, "sapka", kenar)
            u = Vector((s * .55, .30, -.80)).normalized()
            tuy(y, d + u * .004, u, EY, r * .62, r * .30, r * .09, "sapka", renk)


# ---------------------------------------------------------------- Gözlük
def gozluk(y, S, K, renk=(9, 14), kalin=.085, buyuk=1.22):
    uc = {}
    for s in (1, -1):
        c, d, r = goz_yeri(S, K, s)
        e = (d + EY * .42).normalized()
        X = EZ.cross(e).normalized(); H = e.cross(X)
        m, q, k = c + e * (r * .52), r * buyuk, r * kalin
        n, hs = 14, []
        for i in range(n):
            a = 2 * math.pi * i / n
            yon = X * math.cos(a) + H * math.sin(a)
            hs.append([m + yon * (q + k * math.cos(b)) + e * (k * math.sin(b)) for b in (2 * math.pi * j / 5 for j in range(5))])
        hv = [y.halka(h) for h in hs]
        for i in range(n): y.bagla(hv[i], hv[(i + 1) % n], "gozluk", renk)
        ic, dis = m - Vector((s * X.x * q, X.y * q * s, 0)) * (1 if X.x * s > 0 else -1), m + X * (q * (1 if X.x * s > 0 else -1))
        uc[s] = ic
        # Sap: çemberin dışından başın arkasına, yüzeyi izleyerek
        yol = [dis]
        for a in (84, 104, 124):
            v = Vector((s * math.sin(R(a)), math.cos(R(a)), .10))
            yol.append(S.bas_yuzeyi(v, .004))
        y.loft(yol_halkalari(yol, k * .85, 5, EZ), "gozluk", renk, yol[0], yol[-1])
    a, b = uc[-1], uc[1]
    o = (a + b) / 2 + Vector((0, .004, r * .28))
    yol = [a, a.lerp(o, .7), b.lerp(o, .7), b]
    y.loft(yol_halkalari(yol, r * kalin, 5, EZ), "gozluk", renk, a, b)


# ---------------------------------------------------------------- Boyun
def atki(y, S, K, renk=(9, 0), koyu=None, t=8.6, kalin=.016, yari=.020, uc=34, uclar=((.115, .040), (.085, .034))):
    """Boynu saran kabarık halka ve göğse inen iki uç."""
    koyu = koyu or renk
    n = 16
    for dt, kk, c in ((-.62, 1.10, koyu), (0, 1.0, renk)):
        V, D, rx = S.kesit(t + dt)
        c0, nn = (V + D) / 2, (V - D) / 2
        eks = EX.cross(nn).normalized() * -1
        hs = []
        for a in range(n):
            f = 2 * math.pi * a / n
            p = S.nokta(t + dt, f)
            dis = (p - c0).normalized()
            hs.append([p + dis * (kalin * kk * (.42 + .72 * math.cos(b))) + eks * (yari * kk * math.sin(b)) for b in (2 * math.pi * j / 6 for j in range(6))])
        hv = [y.halka(h) for h in hs]
        for i in range(n): y.bagla(hv[i], hv[(i + 1) % n], "atki", c)
    kok = S.nokta(t - .85, R(uc), kalin * 1.1)
    y.kure(olcekle(Matrix.Translation(kok), kalin * 1.35, kalin * 1.2, kalin * 1.35), "atki", renk, 7, 5)
    for i, (boy, en) in enumerate(uclar):
        yol, nr = [], []
        for u in range(5):
            tt = t - .85 - (boy / .048) * u / 4 * (.76 if S.ad != "Kucuk" else 1)
            a = R(uc + (14 if i == 0 else -20) * min(1, u / 2))
            yol.append(S.nokta(max(2.6, tt), a, .003 + .003 * i)); nr.append((yol[-1] - S.merkez(max(2.6, tt))).normalized())
        y.serit(yol, nr, [en * (.62 + .38 * min(1, u / 2)) for u in range(5)], .008, "atki", renk if i == 0 else koyu)


def papyon(y, S, K, renk=(9, 0), orta=None, t=8.0, r=1.0):
    p = S.nokta(t, 0, .004)
    for s in (1, -1):
        hs = [cember(p + EX * (s * x * r) + EY * .002, EY, EZ, .007 * r, h * r, 6) for x, h in ((.004, .008), (.022, .017), (.038, .022))]
        y.loft(hs, "atki", renk, p, p + EX * (s * .034 * r) + EY * .002)
    y.kure(olcekle(Matrix.Translation(p + EY * .003), .010 * r, .010 * r, .011 * r), "atki", orta or renk, 6, 4)


# ---------------------------------------------------------------- Türlerin kendine özgü parçaları
def ibik(y, S, K, renk=(9, 0), sakal=True, boy=1.0, z=0.0, geri=0.0):
    """Horoz ibiği (testere sırt) ve gaga altındaki iki sarkık."""
    r = S.basR
    ust = [(.62, .18), (.46, .62), (.30, .40), (.10, .86), (-.10, .52), (-.32, .84), (-.46, .44), (-.66, .52), (-.74, .06)]
    h = []
    for k in (1, -1):
        h.append([S.bas + Vector((k * .055 * r * (1 if 0 < i < len(ust) - 1 else .6), a * r - geri, r * (.80 - .22 * a * a) + (b * boy) * r * .62 + z)) for i, (a, b) in enumerate(ust)])
        h.append([S.bas + Vector((k * .085 * r, a * r * .92 - geri, r * (.62 - .30 * a * a) + z)) for a, b in ust])
    # Dış halka: sağ üst, sağ alt; sol tarafıyla kapanır
    y.yama([h[0], h[1]], [h[2], h[3]], "ibik", renk)
    if sakal:
        for s in (1, -1):
            p = S.gagaKok + Vector((s * .10 * r, .14 * r, -.30 * r))
            y.loft([cember(p + Vector((s * u * .04 * r, -u * .02 * r, -u * .62 * r)), EX, EY, q * r * .8, q * r, 6) for u, q in ((0, .08), (.4, .16), (.8, .20), (1.0, .13))],
                   "ibik", renk, p + EZ * (.05 * r), p + Vector((s * .04 * r, 0, -.72 * r)))


def tepelik(y, S, K, renk=(12, 7), uc=(1, 1), adet=7, boy=1.45, ac=(-16, 118)):
    """İbibik tepeliği: başın üstünde önden arkaya açılan yelpaze, uçları koyu."""
    r = S.basR
    for i in range(adet):
        f = i / (adet - 1)
        a = R(ac[0] + (ac[1] - ac[0]) * f)       # 0 yukarı, + arkaya
        d = Vector((0, -math.sin(a), math.cos(a)))
        k = S.bas_yuzeyi(d, -.012)
        b = r * boy * (.78 + .34 * math.sin(math.pi * min(1, f * 1.15)))
        tuy(y, k, d, EX, b, r * .54, r * .13, "ibik", renk, uc)


def ense_tepesi(y, S, K, renk="sirt", adet=3, boy=.55):
    r = S.basR
    for i in range(adet):
        a = R(62 + 22 * i)
        d = Vector((0, -math.sin(a), math.cos(a)))
        tuy(y, S.bas_yuzeyi(d, -.010), (d + Vector((0, -.5, .35))).normalized(), EX, r * boy * (1 - .12 * i), r * .36, r * .13, "bas", renk)


def yuz_halkasi(y, S, K, renk=(0, 8), kenar=None, buyuk=1.62):
    """Baykuşun göz çevresindeki iki yassı halka."""
    for s in (1, -1):
        c, d, r = goz_yeri(S, K, s)
        e = (d + EY * .10).normalized()
        X = EZ.cross(e).normalized(); H = e.cross(X)
        m = c - e * (r * .16)
        hs = [[m + e * (r * z) + (X * math.cos(a) + H * math.sin(a)) * (r * q) for a in (2 * math.pi * j / 14 for j in range(14))]
              for q, z in ((buyuk * .94, -.46), (buyuk, -.12), (buyuk * .90, .10), (1.02, .16), (.80, -.10))]
        k = kenar or renk
        y.loft(hs, "bas", [k, k, renk, renk], m - e * (r * .55), m - e * (r * .20))


def kulak_tuyu(y, S, K, renk="sirt", boy=.62):
    r = S.basR
    for s in (1, -1):
        d = Vector((s * .93, .16, .34)).normalized()
        tuy(y, S.bas_yuzeyi(d, -.014), (d + EZ * .30 + EX * s * .25).normalized(), Vector((0, 1, 0)), r * boy, r * .42, r * .18, "bas", renk, sivri=.5)


def yele(y, S, K, renk=(11, 12), uc=(9, 1), t0=10.2, t1=6.2, n=16):
    """Horozun boyun tüyleri: boyundan göğse açılan, alt kenarı tırtıklı pelerin."""
    dis, ic = [], []
    for k, (t, pay) in enumerate(((t0, .002), ((t0 * 2 + t1) / 3, .011), ((t0 + t1 * 2) / 3, .014), (t1, .012))):
        a, b = [], []
        for j in range(n):
            f = 2 * math.pi * j / n
            tt = t - (.50 if k == 3 and j % 2 else 0)
            a.append(S.nokta(tt, f, pay)); b.append(S.nokta(tt, f, -.012))
        dis.append(a); ic.append(b)
    y.boru(dis, ic, "atki", [renk, renk, uc])


def orak_kuyruk(y, S, K, renk=(13, 7), acik=(13, 8)):
    """Horozun yukarı kıvrılan uzun kuyruk tüyleri."""
    kok = S.kuyrukKok + Vector((0, .030, .010))
    for i, (yana, kalk, boy, en, c) in enumerate(((0, 74, .34, .052, renk), (-9, 60, .33, .050, acik), (9, 60, .33, .050, acik), (-14, 42, .28, .046, renk), (14, 42, .28, .046, renk),
                                                  (-7, 26, .22, .044, acik), (7, 26, .22, .044, acik))):
        yol, nr = [], []
        p, a = kok.copy(), R(kalk)
        for u in range(6):
            d = Vector((math.sin(R(yana)) * math.cos(a), -math.cos(a) * math.cos(R(yana)), math.sin(a)))
            yol.append(p.copy()); nr.append(Vector((1, .25 * math.sin(R(yana)) * 4, 0)))
            p = p + d * (boy / 5); a -= R(27) * (.6 + u * .28)
        y.serit(yol, nr, [en * q for q in (.55, .95, 1.15, 1.05, .78, .30)], .011, "kuyruk", c)


def kivrik_kuyruk(y, S, K, renk=(1, 2)):
    """Yeşilbaş ördeğin kuyruk üstündeki kıvrık tüyü."""
    p = S.kuyrukKok + Vector((0, -.020, .010))
    yol = [p, p + Vector((0, -.028, .012))]
    m, q = p + Vector((0, -.036, .040)), .028
    for i in range(9):
        a = R(-60 - 40 * i)
        yol.append(m + Vector((0, math.cos(a), math.sin(a))) * (q * (1 - .055 * i)))
    y.loft(yol_halkalari(yol, [.010, .011, .011, .011, .010, .009, .009, .008, .007, .006, .004], 5), "kuyruk", renk, yol[0], yol[-1])


def catal_kuyruk(y, S, K, renk="kuyruk", boy=.23, en=.034):
    """Kırlangıcın iki uzun dış kuyruk tüyü."""
    for s in (1, -1):
        tuy(y, S.kuyrukKok + Vector((s * .010, .02, 0)), Vector((s * .26, -1, -.08)), EZ, boy, en, .010, "kuyruk", renk, sivri=.35)
