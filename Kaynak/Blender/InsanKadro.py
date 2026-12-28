# Storky · İnsan kadrosu (35 kişi). Liste ve yerler: Kaynak/Dunya/KarakterListesi.json
#
#   blender -b --factory-startup --python InsanKadro.py -- <çıktı klasörü> <Ad,Ad ya da *>
#
# Kişi = siluet + ten + saç ya da şapka + giysi + renk + boy. Birebir aynı görünen iki kişi olmaz (denetle()).
# Renkler Palet_Karakter hücresidir: (satır, sütun).

import math, os, sys
KLASOR = os.path.dirname(os.path.abspath(__file__))
if KLASOR not in sys.path: sys.path.insert(0, KLASOR)
import InsanUret as U
import InsanParca as P
from mathutils import Vector, Matrix
O_ = U.O

# ---------------------------------------------------------------- Renk adları
BEYAZ, KREM, SIYAH, GRI, LACIVERT = (9, 15), (10, 15), (9, 14), (9, 13), (9, 7)
KIRMIZI, TURUNCU, SARI, YESIL, HAKI, TURKUAZ, MAVI, MOR, PEMBE, BORDO, KAHVE, BEJ = [(9, i) for i in (0, 1, 2, 3, 4, 5, 6, 8, 9, 10, 11, 12)]
KOT, ACIK_KOT, KOYU_KOT, HARDAL, ALTIN, HASIR = (11, 1), (11, 2), (11, 0), (11, 12), (11, 12), (11, 7)
DERI, DERI_KOYU, DERI_ACIK = (11, 4), (11, 3), (11, 5)
SAC_SIYAH, SAC_KOYU, SAC_KAHVE, SAC_ACIK, SAC_SARI, SAC_KIZIL, SAC_TURUNCU, SAC_KOYUGRI, SAC_GRI, SAC_BEYAZ = [(8, i) for i in (0, 1, 2, 3, 5, 9, 10, 11, 12, 13)]
DUDAK_GUL, DUDAK_KIRMIZI = (7, 1), (4, 3)

pantolon = lambda renk, **k: dict(tur="pantolon", renk=renk, **k)
kadin = dict(siluet="kadin", kirpik=True, burun=(.84, .86), kas=(.62, .004, .004), agiz=(.92, 1.5, .004))
cocuk = dict(siluet="cocuk", burun=(.74, .92), kas=(.70, .002, .002), goz=1.08, agiz=(.95, 1.0, .006))
yasli = dict(siluet="yasli", burun=(1.08, 1.12), kas=(1.15, -.004, 0))


KULAK_ORTEN = ("bob_sac", "uzun_sac", "basortusu")


def kisi(temel=None, **k):
    r = dict(temel or dict(siluet="erkek")); r.update(k)
    r["kulaksiz"] = any((p[0] if isinstance(p, tuple) else p).__name__ in KULAK_ORTEN for p in r.get("parca", []))
    return r


# ---------------------------------------------------------------- Görev kişilerine özel parçalar (Lucia, Rossi, Timmy, görevli)
def _leke(y, nokta, ic, r, parca, renk, kose=9, tohum=0):
    """Yüzeye yapışık düzensiz leke ya da arma: nokta yüzeyde, ic yüzeyin altındaki nokta."""
    N = (nokta - ic).normalized(); W = N.cross(U.EZ).normalized(); V = W.cross(N)
    def halka(d, k):
        h = []
        for j in range(kose):
            a = 2 * math.pi * j / kose
            q = r * k * (1 + .38 * math.sin(3 * a + tohum) * math.cos(2 * a + tohum * 2.3)) if tohum else r * k
            h.append(nokta + W * (q * math.sin(a)) + V * (q * math.cos(a)) + N * d)
        return h
    y.loft([halka(0, 1.0), halka(.0028, .82)], parca, renk, nokta - N * .004, nokta + N * .004)


def beden_lekesi(y, K, z, a, r, renk, pay=.020, tohum=0, parca="kabuk"):
    yuzey = P.dis_yuzey(K)[0]
    _leke(y, yuzey(z, a, pay), yuzey(z, a, pay - .02), r, parca, renk, 10 if tohum else 9, tohum)


def cubuk(y, a, b, r, parca, renk, uc=.0, n=6, kopuk=None):
    T = (b - a).normalized(); W = T.cross(U.EY if abs(T.y) < .9 else U.EX).normalized(); N = W.cross(T)
    y.loft([U.cember(a, W, N, r, r, n), U.cember(b, W, N, r, r, n)], parca, renk, a - T * .002, b + T * max(uc, .002))


def ressam_beresi(y, K, renk=KIRMIZI, yana=14):
    """Yana yatık, geniş ve yassı bere; tepesinde sap."""
    once = len(y.bm.verts)
    k = [(1.00, 1.00, -.010), (1.07, 1.07, .010), (1.38, 1.36, .028), (1.36, 1.34, .050), (1.05, 1.05, .072), (.52, .52, .082)]
    M = P.donel_sapka(y, k, renk, (0, 0, .084), 1.696, 8, n=18, bas_z=.04)
    cubuk(y, M @ Vector((0, 0, .080)), M @ Vector((.006, -.006, .112)), .007, "sapka", renk)
    y.bm.verts.ensure_lookup_table()
    mer = Vector((0, .014, 1.70)); D = Matrix.Rotation(math.radians(yana), 3, 'Y')
    for v in list(y.bm.verts)[once:]: v.co = mer + D @ (v.co - mer)


def kalemli_topuz(y, K):
    """Ensede toplanmış saç, içinden geçen sarı kalem ve bir boya fırçası; yüzün iki yanında serbest tutam."""
    P.toplu_sac(y, K, on=1.702, hacim=1.1)
    y.kure(U.olcekle(U.tasi(0, -.132, 1.552), .072, .056, .064), "sac", "sac", 10, 7)
    for a, b, sap, uc in ((Vector((-.140, -.158, 1.470)), Vector((.165, -.140, 1.638)), (11, 10), (10, 9)), (Vector((.120, -.170, 1.480)), Vector((-.150, -.152, 1.625)), DERI_ACIK, (13, 11))):
        T = (b - a).normalized()
        cubuk(y, a, b, .0085, "sapka", sap)
        cubuk(y, a - T * .036, a, .0055, "sapka", (10, 15), n=5)
        cubuk(y, a - T * .050, a - T * .036, .0018, "sapka", SIYAH, n=4)
        cubuk(y, b, b + T * .012, .0095, "sapka", (13, 2))
        cubuk(y, b + T * .012, b + T * .040, .0100, "sapka", uc, uc=.006)
    P.tutamlar(y, [(d, 1.650, .140, .030, (.18, .05 if d > 0 else -.05, -1)) for d in (64, -66)], lambda a: .022)


def boya_lekeleri(y, K):
    """Önlükte, yanakta ve elde boya; önlük cebinde fırçalar."""
    for z, a, r, renk, t in ((1.115, -.30, .024, KIRMIZI, 1.3), (1.050, .34, .018, MAVI, 2.1), (.960, -.55, .027, SARI, .7), (.700, .28, .034, TURKUAZ, 2.9),
                             (.640, -.45, .026, MOR, 1.9), (.720, -.12, .016, KIRMIZI, .4), (.610, .62, .020, TURUNCU, 3.6), (1.000, .10, .010, YESIL, 4.4),
                             (.750, .70, .013, PEMBE, 5.1), (1.150, .22, .009, MOR, 2.4)):
        beden_lekesi(y, K, z, a, r, renk, pay=.0195, tohum=t)
    p = U.bas_noktasi(1.505, .60, .002)
    _leke(y, p, Vector((0, 0, 1.52)), .014, "sapka", MAVI, 9, 1.7)
    yuzey = P.dis_yuzey(K)[0]
    for a, boy, sap, kil in ((-.20, .085, (11, 10), KIRMIZI), (-.06, .110, DERI_ACIK, MAVI), (.10, .070, (10, 0), YESIL)):
        p0, p1 = yuzey(.880, a, .030), yuzey(.880 + boy, a * 1.35, .033)
        cubuk(y, p0, p1, .0055, "kabuk", sap, n=5)
        T = (p1 - p0).normalized()
        cubuk(y, p1, p1 + T * .014, .0070, "kabuk", (13, 2), n=5)
        cubuk(y, p1 + T * .014, p1 + T * .030, .0085, "kabuk", kil, uc=.012, n=5)


def pala_biyik(y, K, renk="sac"):
    """İki yana taşan, uçları yukarı kalkan iri bıyık."""
    yol = [(.002, 1.460), (.026, 1.458), (.052, 1.444), (.078, 1.437), (.098, 1.452), (.108, 1.478)]
    kal = (.018, .026, .024, .018, .011, .003)
    for s in (1, -1):
        N_ = []
        for i, ((x, z), r) in enumerate(zip(yol, kal)):
            a = math.asin(min(.96, x / .118))
            p = U.bas_noktasi(z, a, r * .55 + .004 * i)
            N_.append((Vector((s * p.x, p.y, p.z)), Vector((s * math.sin(a), math.cos(a), 0)), r))
        hs = []
        for i, (p, N, r) in enumerate(N_):
            T = (N_[min(i + 1, len(N_) - 1)][0] - N_[max(i - 1, 0)][0]).normalized(); V = T.cross(N).normalized()
            hs.append(U.cember(p, N, V, r * .75, r, 7))
        y.loft(hs, "biyik", renk, U.uc_disi(hs[0], hs[1], .002), U.uc_disi(hs[-1], hs[-2], .008))


def domates_arma(y, K, z=1.085, a=0.0):
    """Önlük göğsünde domates arması (yazı yerine sembol)."""
    beden_lekesi(y, K, z, a, .040, (14, 7), pay=.0175)
    yuzey = P.dis_yuzey(K)[0]
    for i in range(5):
        t = 2 * math.pi * i / 5
        p = yuzey(z + .032 + .012 * math.cos(t), a + .11 * math.sin(t), .024)
        _leke(y, p, yuzey(z + .032, a, 0), .0095, "kabuk", YESIL, 5)
    beden_lekesi(y, K, z + .032, a, .011, YESIL, pay=.026)
    beden_lekesi(y, K, z + .006, a - .09, .008, (10, 0), pay=.022)


def dagilmis_tutam(y, K):
    """Tepede dikilen haylaz tutamlar."""
    P.tutamlar(y, [(d, z, b, e, v) for d, z, b, e, v in ((-20, 1.772, .085, .040, (.15, -.35, 1)), (25, 1.776, .100, .042, (.35, .35, .9)),
                                                         (170, 1.770, .080, .040, (.5, 0, .9)), (-100, 1.720, .070, .036, (.8, -.2, .4)))], lambda a: .022)


def cil(y, K):
    for s in (1, -1):
        for x, z in ((.058, 1.512), (.074, 1.522), (.072, 1.500), (.090, 1.510)):
            a = s * math.asin(x / .124)
            _leke(y, U.bas_noktasi(z, a, .0006), Vector((0, 0, z)), .0042, "sapka", (6, 5), 6)


def yara_bandi(y, K, s=1):
    """Dizde çapraz yapıştırılmış yara bandı."""
    c = Vector((s * O_["bacakX"], .002, O_["dizZ"] - .012))
    for aci in (.6, -.6):
        d = Vector((math.cos(aci), 0, math.sin(aci))) * .030
        y.serit([c - d + U.EY * .032, c + U.EY * .0365, c + d + U.EY * .032], [U.EY] * 3, .017, .006 + .001 * (aci > 0), "bacak", (10, 1))


def boyun_karti(y, K, ip=MAVI, z=.985):
    """Boyundan askıyla sarkan görevli kartı."""
    yuzey = P.dis_yuzey(K)[0]
    for s in (1, -1):
        yol = [Vector((0, -.052, 1.296)), Vector((s * .066, .006, 1.298)), yuzey(1.240, s * .55, .019), yuzey(1.150, s * .34, .019), yuzey(z + .062, s * .04, .022)]
        y.serit(yol, [Vector((0, -.5, 1)), Vector((s * .5, 0, 1)), Vector((s * .3, 1, .6)), U.EY, U.EY], .016, .005, "kabuk", ip)
    c = yuzey(z, 0, .026)
    def levha(cx, cz, en, boy, d0, d1, renk):
        hs = [[c + Vector((cx + en * sx, d, cz + boy * sz)) for sx, sz in ((1, 1), (1, -1), (-1, -1), (-1, 1))] for d in (d0, d1)]
        y.loft(hs, "kabuk", renk, c + Vector((cx, d0 - .001, cz)), c + Vector((cx, d1 + .001, cz)))
    levha(0, 0, .046, .060, -.006, .006, (9, 15))
    levha(0, .042, .046, .016, .005, .009, KIRMIZI)
    levha(-.012, -.002, .020, .024, .005, .009, (10, 6))
    levha(-.012, .004, .009, .009, .008, .011, DERI)
    levha(.024, .006, .014, .004, .005, .009, GRI)
    levha(.024, -.012, .014, .004, .005, .009, GRI)
    levha(0, -.042, .034, .005, .005, .009, SIYAH)
    levha(0, .064, .012, .008, -.002, .010, (13, 2))


def telsiz(y, K, z=.905, a=-.95):
    yuzey = P.dis_yuzey(K)[0]
    p = yuzey(z, a, .030); N = (p - yuzey(z, a, 0)).normalized()
    W = N.cross(U.EZ).normalized()
    def kes(dz, k): return [p + U.EZ * dz + W * (.028 * sx * k) + N * (.018 * sy * k) for sx, sy in ((1, 1), (1, -1), (-1, -1), (-1, 1))]
    y.loft([kes(-.055, .85), kes(-.045, 1), kes(.045, 1), kes(.055, .85)], "kabuk", SIYAH, p - U.EZ * .058, p + U.EZ * .058)
    cubuk(y, p + U.EZ * .055 + W * .012, p + U.EZ * .120 + W * .014, .005, "kabuk", SIYAH)
    _leke(y, p + N * .019 + U.EZ * .022, p, .010, "kabuk", (13, 2))
    _leke(y, p + N * .019 - U.EZ * .012 + W * .010, p, .005, "kabuk", KIRMIZI)


def pano(y, K):
    """Sol elde kâğıtlı pano: T durusunda el yana uzanır, kol inince pano aşağı bakar."""
    s, ad = -1, "esya_L"
    x0, z0 = O_["bilekX"] + .075, O_["kolZ"] - .030
    def levha(xa, xb, en, da, db, renk):
        hs = [[Vector((s * x, sy * en, z0 + d)) for sy, d in ((1, db), (1, da), (-1, da), (-1, db))] for x in (xa, xb)]
        y.loft(hs, ad, renk, (s * (xa - .002), 0, z0 + (da + db) / 2), (s * (xb + .002), 0, z0 + (da + db) / 2))
    levha(x0, x0 + .250, .095, -.008, .008, DERI_ACIK)
    levha(x0 + .030, x0 + .232, .078, -.012, -.007, (9, 15))
    levha(x0 + .006, x0 + .036, .036, -.018, -.006, (13, 2))
    for i, x in enumerate((.068, .100, .132, .164, .196)):
        levha(x0 + x, x0 + x + .008, .058 - .012 * (i % 2), -.014, -.011, GRI)


def ter_damlasi(y, K):
    """Alnın kenarında ter damlası (telaş)."""
    a = .72
    p = U.bas_noktasi(1.668, a, .030)
    hs = [U.cember(p + U.EZ * dz, U.EX, U.EY, r, r * .8, 7) for dz, r in ((-.016, .007), (-.008, .012), (.002, .010), (.014, .004))]
    y.loft(hs, "sapka", (10, 5), p - U.EZ * .021, p + U.EZ * .026)


KADRO = {
    # ------------------------------------------------ Fountain Square
    "Meyveci01": kisi(kadin, ten=2, boy=1.0, renk=dict(sac=SAC_KOYU, ust=KREM, dudak=DUDAK_GUL), ust=dict(kol="siyrik"), alt=dict(tur="yok"), ayak=dict(tur="ayakkabi", renk=DERI),
        bukum=dict(kilo=1.12), parca=[(P.etek, dict(renk=DERI_ACIK, tur="uzun")), (P.toplu_sac, dict(tur="alcak")), (P.hasir, dict(kurdele=YESIL)), (P.onluk, dict(renk=YESIL, cep=(13, 8))), (P.gomlek_yaka, dict(renk="ust")), (P.kupe, {})]),
    "BalikSaticisi01": kisi(siluet="iri", ten=1, boy=1.0, renk=dict(sac=SAC_SIYAH, ust=BEYAZ, alt=GRI), kas=(1.35, -.004, -.002), ust=dict(cizgili=MAVI), alt=pantolon("alt", paca=.27), ayak=dict(tur="cizme", renk=SIYAH, taban=SIYAH),
        parca=[P.sapka_alti_sac, (P.kep, dict(renk=BEYAZ, siper=LACIVERT, dugme=False)), (P.biyik, dict(tur="kalin")), (P.onluk, dict(renk=LACIVERT, alt=.52))]),
    "Bianchi01": kisi(ten=1, boy=1.035, renk=dict(sac=SAC_SIYAH, ust=BEYAZ, alt=SIYAH), burun=(1.05, .85), kas=(.75, .012, .006), ust=dict(kol="uzun", manset=BEYAZ), alt=pantolon("alt"), ayak=dict(tur="ayakkabi", renk=SIYAH, taban=SIYAH),
        bukum=dict(kilo=.80, uzuv=.92, boyun=1.15, yuz=(.93, .92, 1.03)), parca=[P.yatik_sac, (P.biyik, dict(tur="ince")), P.gomlek_yaka, (P.acik_kabuk, dict(renk=SIYAH, alt=.862, pay=.021, kalin=.018, acik=((.84, .04), (1.06, .04), (1.29, .80)), uc=.030, dugme=(ALTIN, (.91, .98, 1.05)))), (P.papyon, dict(renk=SIYAH)), (P.onluk, dict(renk=BEYAZ, yarim=True, alt=.50, bel=.850))]),
    "KafeMusterisi01": kisi(kadin, ten=0, boy=1.0, renk=dict(sac=SAC_KIZIL, ust=MAVI, dudak=DUDAK_KIRMIZI), ust=dict(etek="diz", kusak=LACIVERT), alt=dict(tur="yok"), ayak=dict(tur="babet", renk=KIRMIZI, taban=DERI_KOYU),
        parca=[P.bob_sac, (P.inci, {}), (P.kupe, dict(renk=BEYAZ))]),
    "KafeMusterisi02": kisi(ten=3, boy=1.0, renk=dict(sac=SAC_KOYU, ust=(10, 0), alt=KOYU_KOT), ust=dict(kol="siyrik"), alt=pantolon("alt"), ayak=dict(tur="ayakkabi", renk=DERI),
        parca=[(P.kisa_sac, dict(percem="sol")), (P.sakal, dict(boy=.020)), (P.biyik, dict(tur="firca")), P.gomlek_yaka, (P.on_dugmeler, dict(renk=BEYAZ))]),
    "BankDede01": kisi(yasli, ten=1, boy=1.0, renk=dict(sac=SAC_BEYAZ, ust=BEYAZ, alt=KAHVE), ust=dict(kol="uzun"), alt=pantolon("alt"), ayak=dict(tur="ayakkabi", renk=DERI, taban=DERI_KOYU),
        parca=[P.sapka_alti_sac, (P.kasket, dict(renk=(13, 3))), (P.biyik, dict(tur="kalin")), P.gomlek_yaka, (P.acik_kabuk, dict(renk=HARDAL, alt=.782, acik=((.80, .04), (1.10, .04), (1.29, .75)), uc=.030, dugme=(DERI, (.88, .97, 1.06))))]),
    "Mandolinci01": kisi(ten=2, boy=1.01, renk=dict(sac=SAC_SIYAH, ust=BORDO, alt=SIYAH), ust=dict(kol="siyrik"), alt=pantolon("alt", ustte=True, kemer=DERI), ayak=dict(tur="bot", renk=DERI, taban=DERI_KOYU),
        bukum=dict(kilo=.88), parca=[P.uzun_sac, (P.sakal, dict(keci=True, boy=.022)), (P.biyik, dict(tur="ince")), (P.fular, dict(renk=KIRMIZI))]),
    "Yuruyen01": kisi(kadin, ten=4, boy=1.02, renk=dict(sac=SAC_SIYAH, ust=SARI, alt=KOT, dudak=(7, 2)), alt=pantolon("alt", ustte=True, kemer=DERI), ayak=dict(tur="spor", renk=BEYAZ, taban=(13, 1)),
        parca=[(P.toplu_sac, dict(tur="kuyruk", bant=SARI)), (P.kupe, dict(sarkik=True))]),
    "Yuruyen02": kisi(ten=5, boy=1.03, renk=dict(sac=SAC_SIYAH, ust=TURKUAZ, alt=BEJ), alt=pantolon("alt"), ayak=dict(tur="spor", renk=(13, 5), taban=BEYAZ), kas=(1.1, 0, 0),
        parca=[(P.sakal, dict(keci=True, boy=.012)), (P.biyik, dict(tur="firca"))]),
    "KizCocuk01": kisi(cocuk, ten=0, boy=.97, kirpik=True, renk=dict(sac=SAC_TURUNCU, ust=PEMBE, dudak=DUDAK_GUL), ust=dict(etek="diz"), alt=dict(tur="yok"), corap=(BEYAZ, 4), ayak=dict(tur="ayakkabi", renk=KIRMIZI, taban=DERI_KOYU),
        parca=[(P.toplu_sac, dict(tur="ikiz", bant=PEMBE, on=1.700)), (P.gomlek_yaka, dict(renk=BEYAZ))]),
    # ------------------------------------------------ Old Town
    "Firinci01": kisi(siluet="iri", ten=0, boy=.98, renk=dict(sac=SAC_ACIK, ust=(10, 6), alt=(10, 7)), ust=dict(kol="siyrik"), alt=pantolon("alt"), ayak=dict(tur="ayakkabi", renk=(13, 4), taban=SIYAH), bukum=dict(kilo=1.08),
        parca=[P.sapka_alti_sac, P.asci_sapkasi, (P.biyik, dict(tur="kivrik")), P.gomlek_yaka, (P.onluk, dict(renk=BEYAZ)), ]),
    "Supuren01": kisi(kadin, ten=1, boy=.97, renk=dict(sac=SAC_KAHVE, ust=MOR, dudak=DUDAK_GUL), kas=(.8, .002, .002), ust=dict(kol="siyrik"), alt=dict(tur="yok"), ayak=dict(tur="ayakkabi", renk=SIYAH), bukum=dict(kilo=1.25, uzuv=.94),
        parca=[(P.etek, dict(renk=(13, 13), tur="uzun")), P.basortusu, (P.onluk, dict(renk=(10, 12), yarim=True, alt=.46))]),
    "KafeMusterisi03": kisi(yasli, ten=0, boy=1.02, renk=dict(sac=SAC_BEYAZ, ust=BEYAZ, alt=(13, 3)), ust=dict(kol="uzun", kolRenk=(13, 3), manset=BEYAZ), alt=pantolon("alt"), ayak=dict(tur="ayakkabi", renk=SIYAH, taban=SIYAH),
        parca=[(P.kisa_sac, dict(on=1.728, tepe=-.010, percem="arka", hacim=.9)), P.gozluk, P.gomlek_yaka, (P.kravat, dict(renk=BORDO)), (P.acik_kabuk, dict(renk=(13, 3), alt=.70, acik=((.70, .30), (.95, .16), (1.29, .70)), pay=.015, klapa=(13, 4)))]),
    "KafeMusterisi04": kisi(ten=4, boy=1.0, renk=dict(sac=SAC_SIYAH, ust=(13, 7), alt=ACIK_KOT), ust=dict(kol="uzun", kolRenk=BEYAZ), alt=pantolon("alt", kivrik=(11, 15)), ayak=dict(tur="ayakkabi", renk=DERI_ACIK, taban=DERI_KOYU), bukum=dict(kilo=.92),
        parca=[P.kivircik_sac, P.v_yaka, (P.gomlek_yaka, dict(renk=BEYAZ))]),
    "Nonna01": kisi(yasli, ten=1, boy=.90, kirpik=True, burun=(.95, 1.0), kas=(.7, 0, 0), renk=dict(sac=SAC_GRI, ust=LACIVERT, dudak=DUDAK_GUL), agiz=(.9, 1.3, .004), ust=dict(kol="uzun", etek="uzun"), alt=dict(tur="yok"), corap=((13, 4), 3), ayak=dict(tur="ayakkabi", renk=SIYAH, taban=SIYAH), bukum=dict(kilo=1.12),
        parca=[(P.toplu_sac, dict(tur="topuz", bant=BORDO)), (P.sal, dict(renk=BORDO, kenar=HARDAL, cicek=(PEMBE, SARI, BEYAZ))), P.kupe]),
    "Yuruyen04": kisi(kadin, ten=1, boy=1.03, renk=dict(sac=SAC_SIYAH, ust=SIYAH, alt=(13, 4), dudak=DUDAK_KIRMIZI), ust=dict(kol="uzun", kolRenk=(12, 0)), alt=pantolon("alt"), ayak=dict(tur="babet", renk=SIYAH, taban=DERI_KOYU),
        parca=[P.pixie_sac, (P.acik_kabuk, dict(renk=(12, 0), alt=.72, acik=((.72, .34), (.98, .20), (1.29, .75)), klapa=(12, 1))), (P.kupe, dict(sarkik=True))]),
    "Yuruyen05": kisi(siluet="iri", ten=3, boy=1.02, renk=dict(sac=SAC_KOYUGRI, ust=(10, 15), alt=(12, 3)), ust=dict(kol="uzun"), alt=pantolon("alt", ustte=False), ayak=dict(tur="ayakkabi", renk=DERI, taban=DERI_KOYU), kas=(1.3, 0, 0),
        parca=[P.sapka_alti_sac, (P.fotr, dict(renk=(12, 4), kurdele=DERI_ACIK)), (P.sakal, dict(boy=.012, hacim=.8)), (P.biyik, dict(tur="kalin")), P.gomlek_yaka, (P.acik_kabuk, dict(renk=KAHVE, alt=.782, acik=((.80, .10), (1.08, .06), (1.29, .75)), uc=.030, dugme=(ALTIN, (.90, .98, 1.06))))]),
    "Yuruyen06": kisi(cocuk, ten=1, boy=1.02, renk=dict(sac=SAC_SARI, ust=BEYAZ, alt=KOT), ust=dict(cizgili=(13, 11)), alt=dict(paca=.47), corap=(BEYAZ, 4), ayak=dict(tur="spor", renk=(13, 11), taban=BEYAZ),
        parca=[(P.sapka_alti_sac, dict(tutam=[(-30, 1.700, .060, .040, (.5, .3, -.7)), (-8, 1.702, .062, .042, (.55, .4, -.6)), (70, 1.640, .055, .036, (.5, .2, -.8)), (-70, 1.640, .055, .036, (.5, -.2, -.8)), (150, 1.560, .080, .070, (.35, .1, -.9)), (210, 1.560, .080, .070, (.35, -.1, -.9)), (180, 1.555, .080, .070, (.35, 0, -.9))])),
               (P.kep, dict(renk=KIRMIZI, on=BEYAZ))]),
    # ------------------------------------------------ Villamar Harbor
    "Balikci01": kisi(yasli, ten=2, boy=1.02, renk=dict(sac=SAC_BEYAZ, ust=LACIVERT, alt=(11, 10)), ust=dict(kol="uzun"), alt=pantolon("alt", ustte=True, paca=.27), ayak=dict(tur="cizme", renk=(13, 7), taban=SIYAH, ust=(13, 8)),
        parca=[P.sapka_alti_sac, (P.bere, dict(renk=(9, 0), manset=(9, 0))), (P.sakal, dict(boy=.085, hacim=1.2)), (P.biyik, dict(tur="kalin")), (P.dik_yaka, {}), (P.tulum, dict(renk="alt", dugme=(11, 14)))]),
    "OltaciCocuk01": kisi(cocuk, ten=4, boy=1.0, renk=dict(sac=SAC_SIYAH, ust=(13, 8), alt=BEJ), alt=dict(paca=.49), ayak=dict(tur="cizme", renk=SARI, taban=(13, 4)),
        parca=[(P.sapka_alti_sac, dict(ense=1.480)), (P.kova_sapka, dict(renk=(14, 9), kenar=(12, 14)))]),
    "BalikSaticisi02": kisi(kadin, ten=3, boy=1.01, renk=dict(sac=SAC_KOYU, ust=BEYAZ, alt=(13, 4), dudak=(7, 2)), ust=dict(kol="siyrik", cizgili=LACIVERT), alt=pantolon("alt", paca=.27), ayak=dict(tur="cizme", renk=KIRMIZI, taban=SIYAH), bukum=dict(kilo=1.10, uzuv=1.0),
        parca=[(P.toplu_sac, dict(tur="kuyruk", hacim=.7, bant=SARI)), (P.bandana, dict(renk=SARI)), (P.onluk, dict(renk=(13, 11), alt=.50, bag=LACIVERT)), P.kupe]),
    "AgOnaran01": kisi(siluet="iri", ten=0, boy=1.03, renk=dict(sac=SAC_KIZIL, ust=(13, 6), alt=HAKI), kas=(1.4, 0, 0), ust=dict(kol="uzun"), alt=pantolon("alt", ustte=False), ayak=dict(tur="bot", renk=DERI, taban=DERI_KOYU), bukum=dict(kilo=.92),
        parca=[(P.dagink_sac, dict(cevir=True, uzun=.02)), (P.sakal, dict(boy=.050, hacim=1.3)), (P.biyik, dict(tur="kalin")), P.dik_yaka]),
    "BankDenizci01": kisi(ten=1, boy=.99, renk=dict(sac=SAC_SARI, ust=BEYAZ, alt=LACIVERT), burun=(.92, 1.0), ust=dict(kol="uzun", manset=LACIVERT), alt=pantolon("alt"), ayak=dict(tur="ayakkabi", renk=SIYAH, taban=SIYAH), bukum=dict(kilo=.86),
        parca=[(P.sapka_alti_sac, dict(tutam=[(-26, 1.704, .060, .046, (.5, .4, -.5)), (2, 1.706, .060, .046, (.5, .5, -.4))])), P.denizci_beresi, (P.dik_yaka, dict(renk=LACIVERT))]),
    "Yuruyen07": kisi(ten=3, boy=1.0, renk=dict(sac=SAC_KOYU, ust=(13, 2), alt=(13, 6)), ust=dict(kol="uzun"), alt=pantolon("alt"), ayak=dict(tur="bot", renk=(12, 2), taban=SIYAH),
        parca=[(P.kisa_sac, dict(percem="dik")), (P.biyik, dict(tur="firca")), (P.acik_kabuk, dict(renk=(11, 11), alt=.80, acik=((.80, .16), (1.05, .16), (1.29, .60)))), (P.reflektor, {})]),
    # ------------------------------------------------ South Beach
    "Cankurtaran01": kisi(ten=3, boy=1.04, renk=dict(sac=SAC_SARI, kas=(8, 4), ust=(14, 7), alt=(14, 7)), burun=(.95, 1.0), ust=dict(kol="yok"), ayak=dict(tur="terlik", renk=BEYAZ, taban=BEYAZ), bukum=dict(kilo=.80, uzuv=1.12, en=[(0, 1, 1, 0), (.735, 1.0, .96, 0), (.92, .96, .88, 0), (1.06, 1.10, 1.02, .004), (1.197, 1.18, 1.10, .004), (1.29, 1.10, 1.06, 0), (1.4, 1.08, 1.05, 0)]),
        parca=[(P.kisa_sac, dict(percem="dik", hacim=1.15)), (P.gozluk, dict(renk=SIYAH, tur="kare", cam=(3, 0))), P.duduk, (P.arti, dict(z=1.045))]),
    "SezlongKisi01": kisi(kadin, ten=2, boy=1.0, renk=dict(sac=SAC_KAHVE, ust=(13, 12), dudak=DUDAK_KIRMIZI), ust=dict(kol="yok", etek="diz"), alt=dict(tur="yok"), ayak=dict(tur=None),
        parca=[(P.bob_sac, dict(boy=1.415, hacim=.6, yarik=True)), (P.hasir, dict(renk=(11, 9), kurdele=(13, 12), kenar=2.05, dalga=.012, tepe=.100)), (P.gozluk, dict(renk=(9, 0), cam=(3, 0)))]),
    "SezlongKisi02": kisi(siluet="iri", ten=1, boy=.99, renk=dict(sac=SAC_KAHVE, ust=(6, 1), alt=(9, 2)), ust=dict(kol="yok"), alt=dict(ustte=True, paca=.50), ayak=dict(tur=None), bukum=dict(kilo=1.12),
        parca=[P.yan_sac, (P.gozluk, dict(renk=SIYAH, cam=(3, 0))), (P.biyik, dict(tur="firca"))]),
    "KumdaCocuk01": kisi(cocuk, ten=5, boy=.90, kirpik=True, renk=dict(sac=SAC_SIYAH, ust=(14, 1), alt=TURKUAZ), alt=dict(paca=.50), ayak=dict(tur=None),
        parca=[(P.toplu_sac, dict(tur="puf", bant=SARI, hacim=.7)), (P.kova_sapka, dict(renk=MOR, kenar=(10, 8)))]),
    # ------------------------------------------------ Parklar
    "ParkAnne01": kisi(kadin, ten=0, boy=1.01, renk=dict(sac=(8, 4), ust=(13, 8), dudak=DUDAK_GUL), ust=dict(etek="diz", kusak=KREM), alt=dict(tur="yok"), ayak=dict(tur="sandalet", renk=DERI_ACIK, taban=DERI),
        parca=[(P.toplu_sac, dict(tur="orgu", bant=(13, 8))), P.kupe]),
    "ParkDede01": kisi(yasli, ten=0, boy=1.0, renk=dict(sac=SAC_BEYAZ, ust=KIRMIZI, alt=KOT), ust=dict(kol="siyrik"), alt=pantolon("alt", ustte=True, kivrik=ACIK_KOT), ayak=dict(tur="bot", renk=(12, 5), taban=DERI_KOYU), bukum=dict(kilo=1.14),
        parca=[P.sapka_alti_sac, (P.hasir, dict(kurdele=KIRMIZI, kenar=1.55)), (P.biyik, dict(tur="firca")), (P.sakal, dict(boy=.004, hacim=.7)), P.gomlek_yaka, (P.tulum, {})]),
    "ParkCocuk01": kisi(cocuk, ten=1, boy=1.0, renk=dict(sac=SAC_KAHVE, ust=SARI, alt=LACIVERT), alt=dict(paca=.50), corap=(BEYAZ, 4), ayak=dict(tur="spor", renk=KIRMIZI, taban=BEYAZ),
        parca=[(P.dagink_sac, dict(cevir=True, on=1.690))]),
    "Yuruyen08": kisi(yasli, ten=3, boy=.94, kirpik=True, burun=(.92, .95), kas=(.65, .002, .002), renk=dict(sac=SAC_GRI, ust=BEYAZ, dudak=DUDAK_GUL), agiz=(.9, 1.3, .004), ust=dict(kol="uzun", kolRenk=(10, 9)), alt=dict(tur="yok"), corap=((12, 14), 3), ayak=dict(tur="ayakkabi", renk=DERI, taban=DERI_KOYU),
        parca=[(P.etek, dict(renk=(13, 9), tur="diz")), (P.bob_sac, dict(boy=1.475, hacim=1.25, on=1.690)), (P.gozluk, dict(renk=BORDO)), (P.acik_kabuk, dict(renk=(10, 9), alt=.80, acik=((.80, .20), (1.05, .14), (1.29, .55)))), (P.inci, dict(adet=13)), (P.el_cantasi, dict(renk=BORDO))]),
    # ------------------------------------------------ Mahalleler ve final
    "HamakBaba01": kisi(ten=1, kirliSakal=True, renk=dict(sac=SAC_ACIK, kas=(8, 2), ust=(10, 6), alt=(0, 6)), ayak=dict(tur="terlik", renk=KAHVE, taban=KAHVE), parca=[P.dagink_sac]),
    "Sulayan01": kisi(kadin, ten=3, boy=.99, renk=dict(sac=SAC_KOYU, ust=(10, 1), alt=KOT, dudak=(7, 2)), eldiven=(9, 2), alt=pantolon("alt", ustte=True, paca=.27), ayak=dict(tur="cizme", renk=(9, 3), taban=(13, 4)), bukum=dict(kilo=1.05),
        parca=[(P.bob_sac, dict(boy=1.445, hacim=.6)), (P.kova_sapka, dict(renk=(9, 3), kenar=(13, 8))), (P.tulum, {})]),
    "MayorRosa01": kisi(kadin, ten=2, boy=1.02, renk=dict(sac=(8, 12), ust=BEYAZ, dudak=DUDAK_KIRMIZI, kas=(8, 11)), burun=(.90, .95), ust=dict(kol="uzun", kolRenk=LACIVERT), alt=dict(tur="yok"), corap=((12, 14), 0), ayak=dict(tur="ayakkabi", renk=SIYAH, taban=SIYAH), bukum=dict(kilo=1.14),
        parca=[(P.etek, dict(renk=LACIVERT, tur="diz")), (P.kisa_sac, dict(percem="kabarik", hacim=1.7, ense=1.470, sakak=1.560, keskin=False)), (P.acik_kabuk, dict(renk=LACIVERT, alt=.74, acik=((.74, .16), (1.0, .06), (1.29, .62)), klapa=(13, 6), dugme=(ALTIN, (.90, .97)))), P.baskan_zinciri, P.kupe]),
    # ------------------------------------------------ Görev ve yan görev kişileri
    "Lucia01": kisi(kadin, ten=1, boy=1.0, renk=dict(sac=SAC_KOYU, ust=(13, 12), alt=(11, 0), dudak=DUDAK_KIRMIZI), goz=1.05, ust=dict(kol="siyrik"), alt=pantolon("alt", ustte=True, kemer=DERI, kivrik=(11, 2)), ayak=dict(tur="bot", renk=DERI, taban=DERI_KOYU), bukum=dict(kilo=.94),
        parca=[kalemli_topuz, ressam_beresi, (P.gomlek_yaka, dict(renk="ust")), (P.onluk, dict(renk=KREM, cep=DERI_ACIK, bag=DERI)), boya_lekeleri, (P.kupe, dict(renk=(9, 2), sarkik=True))]),
    "Rossi01": kisi(siluet="iri", ten=2, boy=.875, renk=dict(sac=SAC_SIYAH, ust=KIRMIZI, alt=(12, 4), dudak=DUDAK_GUL), burun=(1.18, 1.38), kas=(1.7, -.006, .002), agiz=(1.1, 1.1, .008), goz=.95,
        ust=dict(kol="siyrik"), alt=pantolon("alt"), ayak=dict(tur="ayakkabi", renk=DERI_KOYU, taban=SIYAH), bukum=dict(kilo=1.10, uzuv=1.30, boyun=.70, yuz=(1.10, 1.20, .93)),
        parca=[(P.yan_sac, dict(ust=1.668, hacim=1.3)), pala_biyik, (P.gomlek_yaka, dict(renk="ust")), (P.onluk, dict(renk=(10, 15), bag=(9, 3), alt=.55)), domates_arma]),
    "ErkekCocuk01": kisi(cocuk, ten=0, boy=1.03, renk=dict(sac=SAC_KAHVE, ust=KREM, alt=KOT, dudak=DUDAK_GUL), goz=1.12, ust=dict(cizgili=(9, 3)), alt=dict(paca=.50, kemer=DERI, toka=None, ustte=True), corap=(BEYAZ, 3), ayak=dict(tur="spor", renk=TURUNCU, taban=BEYAZ),
        parca=[(P.dagink_sac, dict(on=1.688)), dagilmis_tutam, cil, yara_bandi]),
    "Gorevli01": kisi(ten=2, boy=.985, renk=dict(sac=SAC_ACIK, ust=(10, 5), alt=(13, 4)), kas=(.95, -.008, .016), agiz=(.62, 2.7, -.004), goz=1.10, ust=dict(kol="siyrik"), alt=pantolon("alt", ustte=True, kemer=SIYAH), ayak=dict(tur="spor", renk=(13, 11), taban=BEYAZ), bukum=dict(kilo=.90),
        parca=[(P.dagink_sac, dict(cevir=True, on=1.695)), (P.gozluk, dict(renk=LACIVERT)), P.gomlek_yaka, (P.acik_kabuk, dict(renk=(11, 11), alt=.80, acik=((.80, .09), (1.05, .09), (1.29, .66)), pay=.014)),
               (P.reflektor, dict(renk=(11, 15), zler=(.985, .880), acik=.16)), boyun_karti, telsiz, pano, ter_damlasi]),
}


# ---------------------------------------------------------------- Denetim: iki kişi birbirinin aynısı olamaz
def denetle():
    def imza(k):
        baslik = tuple(sorted(p[0].__name__ if isinstance(p, tuple) else p.__name__ for p in k.get("parca", [])))
        r = k.get("renk", {})
        return dict(siluet=k.get("siluet"), ten=k.get("ten"), sac=r.get("sac"), ust=r.get("ust"), alt=r.get("alt", k.get("alt", {}).get("tur")), parca=baslik)
    I = {a: imza(k) for a, k in KADRO.items()}
    adlar = list(I)
    kotu = []
    for i, a in enumerate(adlar):
        for b in adlar[i + 1:]:
            fark = [x for x in I[a] if I[a][x] != I[b][x]]
            if len(fark) < 3: kotu.append((a, b, fark))
    print("DENETIM", len(adlar), "kişi; birbirine çok benzeyen çift:", kotu or "yok")
    return not kotu


if __name__ == "__main__" and "--" in sys.argv:
    a = sys.argv[sys.argv.index("--") + 1:]
    denetle()
    for ad in (KADRO if a[1] == "*" else a[1].split(",")):
        U.temizle()
        U.fbx_yaz(os.path.join(os.path.abspath(a[0]), ad + ".fbx"), list(U.uret(ad, KADRO[ad], P.giydir)))
