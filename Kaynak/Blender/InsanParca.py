# Storky · İnsan parçaları: saç, şapka, sakal, gözlük, giysi, ayakkabı ve aksesuar
#
# Hepsi InsanUret.py'deki temel gövdeye göre kurulur; siluet ve boy farkı en sonda Bukum ile verilir.
# Her parça kapalıdır ve tek renktir (renk sınırı gerçek kenar halkasıdır). Parça adı ağırlığı belirler:
#   baş parçaları (sac, sapka, gozluk, biyik, sakalK, kupe) başa · ust, kabuk, etek gövde, kol ve bacaklara · alt bacaklara
#   yaka göğse · bacak, taban ayağa · esya_R / esya_L elin eşya kemiğine

import math
from mathutils import Vector, Matrix
from InsanUret import O, Y, EX, EY, EZ, yumusak, ara, acisal, cember, olcekle, tasi, uc_disi, bas_noktasi, beden_noktasi, ayak_ekseni

R = math.radians


def esit(n):
    return [2 * math.pi * j / n for j in range(n)]


def ayna(derece):
    """0–180 arası açı listesini öbür yana da kopyalar (derece alır, radyan döner)."""
    return [R(d) for d in derece] + [R(360 - d) for d in reversed(derece) if d not in (0, 180)]


# ================================================================ SAÇ
def sac_cizgisi(on=1.700, sakak=1.600, kulak=.018, ense=1.450, tepe=0.0):
    """Toplu ya da kısa saçın alt sınırı: alın, şakak, kulak üstü, ense."""
    def c(a):
        a = acisal(a)
        z = on + tepe * (1 - yumusak(0, .5, a)) - .012 * yumusak(.2, .7, a)
        z += (sakak - on + .012) * yumusak(.85, 1.15, a) + kulak * yumusak(1.45, 1.70, a)
        return z + (ense - sakak - kulak) * yumusak(1.78, 2.35, a)
    return c


def bas_normali(p):
    """Başın o noktadaki dışa bakan yönü (elips yaklaşımı)."""
    return Vector((p.x / .0161, (p.y - .020) / .0130, max(0.0, p.z - 1.570) / .0372)).normalized()


def sac_kabugu(y, cizgi, pay, acilar=None, m=4, tepe=.030, dis=0.0, sarkan=False, renk="sac", parca="sac", keskin=True, us=1.45, kenar=None, yuvarlak=True):
    """Başı örten tek kapalı kabuk. cizgi(a): alt sınır, pay(a): kalınlık; sarkan: çeneden aşağı düz iner.
    yuvarlak: kalınlık yüzeye dik verilir (pürüzsüz saç ve örtü); değilse tepesi kabarık durur (dağınık saç)."""
    acilar = acilar or esit(Y["bas"])
    zr = (lambda z: max(z, 1.55)) if sarkan else (lambda z: z)
    hv = []
    for i in range(1, m + 1):
        t = i / m
        h = []
        for j, a in enumerate(acilar):
            za = cizgi(a) + (dis if j % 2 else -dis)
            z = 1.757 - (1.757 - za) * t ** us
            if yuvarlak:
                p = bas_noktasi(zr(z), a); p.z = z
                k = pay(a) + (tepe - pay(a)) * yumusak(1.690, 1.755, z)
                p += bas_normali(p) * k * (.80 + .20 * math.sin(math.pi * min(1, t * .9 + .1)))
            else:
                p = bas_noktasi(zr(z), a, pay(a) * (.75 + .25 * math.sin(math.pi * t)))
                p.z = z + tepe * (1 - t) ** 1.2
            h.append(p)
        hv.append(y.halka(h))
    y.kapat(hv[0], (0, .008, 1.764 + tepe) if yuvarlak else (0, .002, 1.767 + tepe), parca, renk)
    for i, (a, b) in enumerate(zip(hv, hv[1:])): y.bagla(a, b, parca, kenar if kenar and i == m - 2 else renk)
    son = kenar or renk
    if sarkan:
        ic = y.halka([Vector((*bas_noktasi(zr(cizgi(a)), a, -.010)[:2], cizgi(a) + .010)) for a in acilar])
        ic2 = y.halka([bas_noktasi(1.62, a, -.014) for a in acilar])
        y.bagla(hv[-1], ic, parca, son); y.bagla(ic, ic2, parca, son); y.kapat(ic2, (0, .01, 1.68), parca, son)
    else:
        ic = y.halka([bas_noktasi(cizgi(a) + .012, a, -.006) for a in acilar])
        y.bagla(hv[-1], ic, parca, son); y.kapat(ic, (0, .01, 1.68), parca, son)
    if keskin: y.keskin.add(parca)


def tutamlar(y, liste, pay, renk="sac", parca="sac"):
    """İri tutamlar: açı°, z, boy, en, yön (dışa, yana, yukarı)."""
    for der, z, boy, en, (dis, yan, yuk) in liste:
        a = R(der)
        N, S = Vector((math.sin(a), math.cos(a), 0)), Vector((math.cos(a), -math.sin(a), 0))
        z0 = min(z, 1.750)
        kok = bas_noktasi(z0, a, pay(a) - .010) + EZ * (z - z0)
        D = (N * dis + S * yan + EZ * yuk).normalized()
        W = D.cross(N if abs(D.dot(N)) < .9 else EZ).normalized()
        U = W.cross(D).normalized()
        if U.dot(N) < 0: U = -U
        k0, k1 = kok - D * boy * .30, kok + D * boy * .30 + U * .006
        y.loft([[k0 + W*en*.5, k0 + U*.017, k0 - W*en*.5], [k1 + W*en*.42, k1 + U*.013, k1 - W*en*.42]], parca, renk, k0 - D * .004, kok + D * boy)
    y.keskin.add(parca)


def arka_tutam(siralar):
    t = []
    for z, boy, en, dis, aci in siralar: t += [(a, z, boy, en, (dis, .10 if a < 180 else -.10 if a > 180 else 0, -1)) for a in aci]
    return t


def dagink_sac(y, K, cevir=False, on=1.683, percem=None, uzun=0.0):
    """Tek kabuk + iri tutamlar; düz gölgeli. cevir: tutamları öbür yana yatırır."""
    c0 = sac_cizgisi(on, 1.590 + on - 1.683, .020, 1.428 - uzun)

    def pay(a): return .013 + .024 * yumusak(1.4, 2.6, acisal(a))
    sac_kabugu(y, c0, pay, dis=.008, yuvarlak=False)
    tut = percem or [(-34, 1.708, .066, .040, (.5, .55, -.75)), (-14, 1.716, .066, .044, (.55, .6, -.70)), (8, 1.716, .064, .044, (.55, .65, -.62)),
                     (28, 1.708, .056, .040, (.6, .7, -.45)), (50, 1.695, .058, .040, (.5, .5, -.8)), (-54, 1.692, .060, .040, (.45, .1, -.9)),
                     (-78, 1.655, .062, .038, (.45, -.2, -.9)), (78, 1.655, .062, .038, (.45, .2, -.9)),
                     (-20, 1.762, .058, .036, (.1, -.5, 1)), (35, 1.768, .066, .034, (.1, .35, 1)), (75, 1.762, .050, .032, (.35, .5, .8))]
    tut = list(tut) + arka_tutam(((1.715, .125, .085, .42, (105, 142, 180, 218, 255)), (1.640, .120, .085, .34, (122, 161, 199, 238)),
                                  (1.560, .110 + uzun, .080, .26, (142, 180, 218)), (1.610, .085, .055, .40, (100, 260))))
    if cevir: tut = [(-d, z, b, e, (p, -q, r)) for d, z, b, e, (p, q, r) in tut]
    tutamlar(y, tut, pay)


def kisa_sac(y, K, on=1.700, tepe=0.0, sakak=1.600, ense=1.455, hacim=1.0, percem="sol", keskin=True):
    """Kısa ve düzgün erkek saçı; percem: sol, sag, dik, arka ya da None."""
    def pay(a): return (.011 + .012 * yumusak(1.2, 2.6, acisal(a))) * hacim
    sac_kabugu(y, sac_cizgisi(on, sakak, .018, ense, tepe), pay, tepe=.024 * hacim, keskin=keskin)
    h = hacim
    L = {
        "sol": [(-40, on + .024, .075, .050, (.35, .9, .10)), (-18, on + .034, .085, .056, (.35, .95, .15)), (8, on + .036, .085, .056, (.35, .95, .10)), (32, on + .026, .070, .050, (.35, .85, -.15)),
                (-10, 1.768, .100, .062, (-.2, .9, .25)), (150, 1.765, .100, .070, (.5, .3, .1))],
        "dik": [(-36, on + .030, .060, .040, (.45, -.2, 1)), (-14, on + .038, .070, .044, (.40, -.1, 1)), (10, on + .038, .072, .044, (.40, .15, 1)), (34, on + .030, .060, .040, (.45, .3, 1)),
                (-60, 1.720, .050, .040, (.5, -.2, .8)), (60, 1.720, .050, .040, (.5, .2, .8)), (0, 1.775, .055, .045, (-.4, 0, 1)), (180, 1.755, .060, .060, (.5, 0, .5))],
        "arka": [(-32, on + .026, .130, .058, (-.75, -.1, .30)), (-10, on + .032, .150, .064, (-.8, 0, .30)), (14, on + .032, .150, .064, (-.8, .05, .30)), (36, on + .026, .130, .058, (-.75, .1, .30)),
                 (140, 1.735, .100, .070, (.35, .1, -.8)), (180, 1.735, .110, .080, (.35, 0, -.8)), (220, 1.735, .100, .070, (.35, -.1, -.8))],
    }
    L["kabarik"] = [(d, z, b * 1.1, e * 1.1, v) for d, z, b, e, v in L["sol"][:4]]
    L["sag"] = [(-d, z, b, e, (p, -q, r)) for d, z, b, e, (p, q, r) in L["sol"]]
    if percem: tutamlar(y, [(d, z, b * (.6 + .4 * h), e * h, v) for d, z, b, e, v in L[percem]], pay)


def yatik_sac(y, K):
    """Briyantinli, arkaya taranmış saç: pürüzsüz kabuk, ortadan ayrık yandan çizgi."""
    def pay(a): return .009 + .011 * yumusak(1.0, 2.6, acisal(a))
    c = sac_cizgisi(1.722, 1.592, .020, 1.455, -.014)
    sac_kabugu(y, c, pay, acilar=esit(20), m=5, tepe=.018, keskin=False)
    for der, en in ((-34, .040), (-12, .050), (12, .050), (34, .040)):   # tarak izleri: önden arkaya giden alçak sırtlar
        a = R(der)
        yol = [bas_noktasi(z, b, .010 + .010 * yumusak(0, .3, t)) + EZ * (.018 * math.sin(math.pi * min(1, t * 1.1))) for t, z, b in
               ((0, 1.722, a), (.25, 1.748, a), (.5, 1.757, a), (.75, 1.748, math.pi - a * .9), (1, 1.700, math.pi - a * .8))]
        hs = []
        for i, p in enumerate(yol):
            T = (yol[min(i + 1, 4)] - yol[max(i - 1, 0)]).normalized(); W = T.cross(EZ).normalized() if abs(T.z) < .95 else EX
            N = W.cross(T).normalized()
            if N.z < 0: N = -N
            k = (.35, .9, 1, .9, .4)[i]
            hs.append([p + W * en * .5 * k - N * .006, p + N * .008 * k, p - W * en * .5 * k - N * .006])
        y.loft(hs, "sac", "sac", uc_disi(hs[0], hs[1], .003), uc_disi(hs[-1], hs[-2], .003))


def yan_sac(y, K, ust=1.655, hacim=1.0):
    """Tepesi açık: kulak arkasından enseye dönen saç bandı."""
    A = [R(d) for d in (62, 76, 92, 110, 130, 155, 180, 205, 230, 250, 268, 284, 298)]
    alt = sac_cizgisi(1.700, 1.592, .020, 1.462)
    m = 4
    D, I = [], []
    for i in range(m + 1):
        t = i / m
        sd, si = [], []
        for j, a in enumerate(A):
            u, l = ust + .016 * yumusak(1.4, 2.6, acisal(a)) - .030 * (1 - yumusak(1.08, 1.5, acisal(a))), alt(a) - (.006 if j % 2 else 0)
            z = u + (l - u) * t
            sd.append(bas_noktasi(z, a, hacim * (.005 + .016 * math.sin(math.pi * (.15 + .75 * t))) * (.6 + .4 * yumusak(1.08, 1.6, acisal(a)))))
            si.append(bas_noktasi(z, a, -.008))
        D.append(sd); I.append(si)
    y.yama(D, I, "sac", "sac"); y.keskin.add("sac")


def bob_sac(y, K, boy=1.430, on=1.668, hacim=1.0, yarik=False):
    """Çene hizasında küt saç; ön perçemli ya da ortadan ayrık."""
    A = ayna([0, 18, 36, 50, 58, 72, 92, 115, 140, 162, 180])

    def c(a):
        a = acisal(a)
        z = (1.735 - .075 * yumusak(0, .85, a)) if yarik else on + .006 * math.cos(a * 6)
        return z + (boy - z) * yumusak(.80, 1.02, a) - .010 * yumusak(1.6, 3.1, a)

    def pay(a): return hacim * (.016 + .014 * yumusak(.5, 1.6, acisal(a)))
    sac_kabugu(y, c, pay, acilar=A, m=6, tepe=.026 * hacim, sarkan=True, keskin=False, us=1.6)


def uzun_sac(y, K, boy=1.255):
    """Omuza inen, ortadan ayrık saç."""
    A = ayna([0, 14, 30, 46, 56, 70, 90, 115, 140, 162, 180])

    def c(a):
        a = acisal(a)
        z = 1.740 - .085 * yumusak(0, .80, a)
        return z + (boy + .030 - z) * yumusak(.78, 1.05, a) - .030 * yumusak(1.4, 2.6, a)

    def pay(a): return .014 + .017 * yumusak(.6, 1.4, acisal(a))
    sac_kabugu(y, c, pay, acilar=A, m=7, tepe=.022, dis=.010, sarkan=True, us=1.75)
    tutamlar(y, [(d, z, b, e, (.04, q, -1)) for d, z, b, e, q in ((84, 1.420, .180, .080, 0), (-84, 1.420, .180, .080, 0), (120, 1.440, .200, .090, 0), (-120, 1.440, .200, .090, 0),
                                                                 (158, 1.430, .220, .090, 0), (202, 1.430, .220, .090, 0))], lambda a: .034)


def toplu_sac(y, K, tur=None, on=1.708, hacim=1.0, bant=(9, 0), seffaf=False):
    """Arkaya toplanmış pürüzsüz saç + topuz, alçak topuz, at kuyruğu ya da örgü."""
    def pay(a): return hacim * (.009 + .008 * yumusak(.8, 2.4, acisal(a)))
    sac_kabugu(y, sac_cizgisi(on, 1.582, .020, 1.470, .010), pay, m=5, tepe=.018 * hacim, keskin=False, us=1.7)
    if tur == "topuz":
        y.kure(olcekle(tasi(0, -.062, 1.800), .056, .054, .046), "sac", "sac", 9, 6)
        y.loft([cember(Vector((0, -.052, z)), EX, EY, r, r, 8) for z, r in ((1.757, .040), (1.766, .045), (1.775, .040))], "sac", bant, (0, -.05, 1.750), (0, -.055, 1.782))
    elif tur == "alcak":
        y.kure(olcekle(tasi(0, -.128, 1.545), .054, .040, .048), "sac", "sac", 9, 6)
    elif tur == "kuyruk":
        yol = [(-.092, 1.690, .017), (-.118, 1.700, .024), (-.158, 1.692, .036), (-.190, 1.640, .040), (-.196, 1.560, .036), (-.186, 1.480, .026), (-.180, 1.420, .012)]
        hs = []
        for i, (yy, z, r) in enumerate(yol):
            q = Vector((0, yol[min(i + 1, 6)][0] - yol[max(i - 1, 0)][0], yol[min(i + 1, 6)][1] - yol[max(i - 1, 0)][1])).normalized()
            hs.append(cember(Vector((0, yy, z)), EX, q.cross(EX), r, r * .85, 7))
        y.loft(hs, "sac", [bant] + ["sac"] * 5, (0, -.085, 1.688), (0, -.176, 1.390))
    elif tur == "orgu":     # omuzdan öne düşen tek örgü
        orgu(y, [(.040, -.112, 1.520), (.098, -.080, 1.445), (.118, -.020, 1.375), (.112, .050, 1.300), (.098, .092, 1.215)], .029, bant, 7)
    elif tur == "ikiz":     # iki yanda örgü
        for s in (1, -1): orgu(y, [(s*.120, -.020, 1.520), (s*.142, -.008, 1.455), (s*.150, .022, 1.390), (s*.146, .060, 1.325), (s*.136, .088, 1.265)], .026, bant, 6)
    elif tur == "puf":      # iki yanda kabarık top
        for s in (1, -1):
            y.kure(olcekle(tasi(s * .142, -.052, 1.520), .052, .050, .052), "sac", "sac", 7, 5)
            y.loft([cember(Vector((s * x, -.036, 1.535)), EY, EZ, r, r, 6) for x, r in ((.098, .020), (.106, .024), (.114, .020))], "sac", bant, (s*.090, -.036, 1.535), (s*.120, -.036, 1.535))
    y.keskin.discard("sac")


def orgu(y, yol, r, bant, adet):
    """Yol boyunca üst üste binen boncuklardan örgü; ucunda bant ve püskül."""
    P = [Vector(p) for p in yol]
    L = [0]
    for a, b in zip(P, P[1:]): L.append(L[-1] + (b - a).length)

    def nokta(s):
        for i in range(len(P) - 1):
            if s <= L[i + 1]: return P[i].lerp(P[i + 1], (s - L[i]) / (L[i + 1] - L[i]))
        return P[-1]
    ara_ = L[-1] / adet
    for i in range(adet):
        s = (i + .5) * ara_
        T = (nokta(min(L[-1], s + ara_ * .5)) - nokta(max(0, s - ara_ * .5))).normalized()
        W = T.cross(EY if abs(T.y) < .9 else EX).normalized(); N = W.cross(T)
        yan = .28 if i % 2 else -.28
        eks = (T + W * yan).normalized(); W2 = eks.cross(N).normalized()
        k = r * (1 - .30 * i / adet)
        M = Matrix((W2, N, eks)).transposed().to_4x4(); M.translation = nokta(s) + W * yan * k * .5
        y.kure(olcekle(M, k, k * .80, ara_ * .80), "sac", "sac", 6, 4)
    T = (P[-1] - P[-2]).normalized(); W = T.cross(EY if abs(T.y) < .9 else EX).normalized(); N = W.cross(T)
    k = r * .55
    y.loft([cember(P[-1] + T * d, W, N, q, q, 6) for d, q in ((-.004, k * .9), (.004, k * 1.25), (.012, k * .9))], "sac", bant, P[-1] - T * .010, P[-1] + T * .016)
    y.loft([cember(P[-1] + T * d, W, N, q, q * .8, 5) for d, q in ((.008, k * .7), (.030, k * 1.35))], "sac", "sac", P[-1] + T * .004, P[-1] + T * .062)


def kivircik_sac(y, K, r=.031, on=1.690):
    """Kabuk + iri bukleler."""
    def pay(a): return .012 + .010 * yumusak(1.2, 2.6, acisal(a))
    sac_kabugu(y, sac_cizgisi(on, 1.600, .016, 1.470), pay, m=3, tepe=.020)
    sira = [(1.782, (0,)), (1.762, (30, 90, 150, 210, 270, 330)), (1.712, (0, 38, 76, 112, 148, 184, 220, 256, 292, 328)), (1.648, (66, 98, 130, 163, 197, 230, 262, 294)), (1.580, (108, 140, 172, 205, 238, 254)), (1.512, (138, 168, 196, 224))]
    k = 0
    for z, A in sira:
        for d in A:
            k += 1
            p = bas_noktasi(min(z, 1.745), R(d), .012); p.z = z
            q = r * (.88 + .24 * ((k * 7) % 5) / 4)
            M = tasi(*p) @ Matrix.Rotation(k * 1.3, 4, 'Z') @ Matrix.Rotation(k * .7, 4, 'X')
            y.kure(olcekle(M, q, q, q * .92), "sac", "sac", 5, 4)
    y.keskin.discard("sac")


def pixie_sac(y, K):
    """Çok kısa, yana taranmış kadın saçı."""
    def c(a):
        b = (a + math.pi) % (2 * math.pi) - math.pi
        z = 1.678 + .034 * yumusak(-.75, .75, b)
        k = acisal(a)
        z += (1.520 - z) * yumusak(.85, 1.25, k) + .050 * yumusak(1.40, 1.75, k)
        return z + (1.445 - 1.570) * yumusak(1.85, 2.4, k)

    def pay(a): return .014 + .018 * yumusak(1.2, 2.6, acisal(a))
    sac_kabugu(y, c, pay, m=5, tepe=.034, dis=.004)
    tutamlar(y, [(-46, 1.700, .090, .056, (.40, -.45, -.75)), (-22, 1.716, .100, .060, (.42, -.80, -.55)), (6, 1.728, .110, .062, (.42, -.95, -.35)), (32, 1.728, .090, .056, (.42, -.95, -.05)),
                 (-74, 1.640, .085, .042, (.30, -.05, -1)), (74, 1.640, .085, .042, (.30, .05, -1)), (120, 1.700, .110, .080, (.40, .1, -.8)), (160, 1.710, .115, .085, (.42, .05, -.8)),
                 (200, 1.710, .115, .085, (.42, -.05, -.8)), (240, 1.700, .110, .080, (.40, -.1, -.8)), (180, 1.600, .110, .090, (.26, 0, -1))], pay)


def sapka_alti_sac(y, K, sakak=1.590, ense=1.452, on=1.720, tutam=None, hacim=1.0):
    """Şapkanın altından görünen saç: ince kabuk; tutam: önden ya da yandan taşan tutamlar."""
    def pay(a): return hacim * (.007 + .006 * yumusak(1.0, 2.4, acisal(a)))
    sac_kabugu(y, sac_cizgisi(on, sakak, .018, ense), pay, m=4, tepe=.004, dis=.004)
    if tutam: tutamlar(y, tutam, pay)


# ================================================================ SAKAL, BIYIK, GÖZLÜK, KÜPE
def biyik(y, K, tur="kalin", renk="sac"):
    yol, kal = {
        "ince": ([(.005, 1.462), (.024, 1.466), (.044, 1.462), (.062, 1.468)], (.0035, .0055, .0045, .0020)),
        "kalin": ([(.002, 1.461), (.024, 1.465), (.048, 1.455), (.070, 1.436)], (.012, .017, .014, .006)),
        "kivrik": ([(.002, 1.462), (.024, 1.465), (.049, 1.456), (.070, 1.460), (.080, 1.478)], (.010, .014, .011, .007, .003)),
        "firca": ([(.002, 1.460), (.020, 1.462), (.038, 1.458), (.050, 1.450)], (.011, .013, .012, .008)),
    }[tur]
    for s in (1, -1):
        P = []
        for (x, z), r in zip(yol, kal):
            a = math.asin(x / .112)
            p = bas_noktasi(z, a, r * .45); P.append((Vector((s * p.x, p.y, p.z)), Vector((s * math.sin(a), math.cos(a), 0)), r))
        hs = []
        for i, (p, N, r) in enumerate(P):
            T = (P[min(i + 1, len(P) - 1)][0] - P[max(i - 1, 0)][0]).normalized(); U = T.cross(N).normalized()
            hs.append(cember(p, N, U, r * .80, r, 6))
        y.loft(hs, "biyik", renk, uc_disi(hs[0], hs[1], .002), uc_disi(hs[-1], hs[-2], .006))


def sakal(y, K, boy=.030, renk="sac", hacim=1.0, keci=False):
    """Dolgun sakal: kulaktan kulağa çeneyi saran kapalı kabuk; ağzın altından başlar. keci: yalnızca çenede."""
    A = [R(d) for d in ((-27, -17, -8, 0, 8, 17, 27) if keci else (-102, -88, -72, -54, -38, -22, -8, 8, 22, 38, 54, 72, 88, 102))]

    def ust(a):
        a = acisal(a)
        return 1.429 + .052 * yumusak(.32, .60, a) + .026 * yumusak(.6, 1.1, a) + .085 * yumusak(1.1, 1.75, a)

    def alt(a):
        a = acisal(a)
        return (1.352 - boy) + (.040 + boy * .8) * yumusak(.15, 1.0, a) + .150 * yumusak(1.0, 1.75, a)

    def nokta(z, a, pay):
        if z >= 1.425: return bas_noktasi(z, a, pay)
        p = bas_noktasi(1.425, a, pay)
        k = max(.22, 1 - .78 * ((1.425 - z) / (.073 + boy)) ** 1.8)
        return Vector((p.x * k, .040 + (p.y - .040) * (.45 + .55 * k), z))
    m = 5
    D, I = [], []
    for i in range(m + 1):
        t = i / m
        sd, si = [], []
        for j, a in enumerate(A):
            u, l = ust(a), alt(a) + (.008 if j % 2 else -.004) * t
            if keci: u, l = 1.431 - .012 * yumusak(.2, .47, acisal(a)), 1.356 - boy + .045 * yumusak(.08, .47, acisal(a))
            z = u + (l - u) * t
            kal = hacim * ((.001 + .013 * math.sin(math.pi * min(1, .04 + t * .85))) if keci else (.006 + .017 * math.sin(math.pi * min(1, .18 + t * .75))))
            p = nokta(z, a, kal)
            q = nokta(z, a, -.010)
            q.y -= .018 * t; q.x *= 1 - .15 * t
            sd.append(p); si.append(q)
        D.append(sd); I.append(si)
    y.yama(D, I, "sakalK", renk); y.keskin.add("sakalK")


def gozluk(y, K, renk=(9, 14), tur="yuvarlak", cam=None):
    """tur: yuvarlak, kare; cam verilirse (güneş gözlüğü) cam dolu olur."""
    r, n = (.047, 12) if tur == "yuvarlak" else (.050, 8)
    faz = 0 if tur == "yuvarlak" else math.pi / 8
    yy = .164
    for s in (1, -1):
        c = Vector((s * .068, yy, 1.588))
        N = Vector((s * .22, 1, 0)).normalized(); W = EZ.cross(N).normalized()
        ry = r if tur == "yuvarlak" else r * .84
        hs = []
        for j in range(n):
            a = 2 * math.pi * j / n + faz
            q = c + W * (r * math.sin(a)) + EZ * (ry * math.cos(a))
            D = (q - c).normalized()
            hs.append([q + D * .0042, q + N * .0042, q - D * .0042, q - N * .0042])
        hv = [y.halka(h) for h in hs]
        for j in range(n): y.bagla(hv[j], hv[(j + 1) % n], "gozluk", renk)
        if cam:
            y.loft([[c + N * d + W * (r * .97 * math.sin(2*math.pi*j/n + faz)) + EZ * (ry * .97 * math.cos(2*math.pi*j/n + faz)) for j in range(n)] for d in (-.002, .003)],
                   "gozluk", cam, c - N * .002, c + N * .005)
        # Sap: çerçeveden kulağa
        a, b = c + W * (-s if W.x < 0 else s) * r * .98 + EZ * .010, Vector((s * .134, .020, 1.590))
        T = (b - a).normalized(); U = T.cross(EZ).normalized()
        y.loft([cember(p, U, EZ, .0032, .0046, 4) for p in (a, a.lerp(b, .5) + EX * s * .004, b)], "gozluk", renk, a - T * .002, b + T * .004)
    y.loft([cember(p, EY, EZ, .0040, .0040, 4) for p in (Vector((-.024, yy + .006, 1.600)), Vector((0, yy + .010, 1.606)), Vector((.024, yy + .006, 1.600)))],
           "gozluk", renk, Vector((-.028, yy + .004, 1.599)), Vector((.028, yy + .004, 1.599)))


def kupe(y, K, renk=(11, 12), r=.010, sarkik=False):
    for s in (1, -1):
        y.kure(olcekle(tasi(s * .139, .016, 1.508 - (.012 if sarkik else 0)), r, r, r * (1.8 if sarkik else 1)), "kupe", renk, 6, 4)


# ================================================================ ŞAPKA
def donel_sapka(y, kesit, renk, tepe, z0=1.668, egim=5, n=16, dz=None, oran=None, bas_z=.05, parca="sapka"):
    """Halka halka kurulan şapka. kesit: (en çarpanı, derinlik çarpanı, z, y); egim: önü yukarı kaldırır (derece)."""
    M = tasi(0, .014, z0) @ Matrix.Rotation(R(egim), 4, 'X')
    hs = []
    for i, k in enumerate(kesit):
        kx, ky, z, yy = (*k, 0)[:4]
        h = []
        for j in range(n):
            a = 2 * math.pi * j / n
            o = oran(i, j) if oran else 1
            h.append(M @ Vector((.140 * kx * o * math.sin(a), yy + .131 * ky * o * math.cos(a), z + (dz(i, a) if dz else 0))))
        hs.append(h)
    y.loft(hs, parca, renk, M @ Vector((0, 0, bas_z)), M @ Vector(tepe))
    return M


def siperlik(y, M, renk, boy=.088, genis=60, z=-.004, dus=.016, kivrim=.024):
    """Kep ve kasketin ön siperi."""
    D, I = [], []
    for u in (0, .5, 1):
        d, k = [], []
        for i in range(8):
            a = R(-genis + 2 * genis * i / 7)
            w = math.cos(a * 90 / genis / 1.12) ** .7
            p = Vector((.139 * math.sin(a) * (1 + .03 * u), .130 * math.cos(a) + boy * u * w, z - dus * u - kivrim * math.sin(a) ** 2 * u))
            d.append(M @ p); k.append(M @ (p - EZ * .007))
        D.append(d); I.append(k)
    y.yama(D, I, "sapka", renk)


def hasir(y, K, renk=(11, 7), kurdele=(9, 0), kenar=1.72, tepe=.112, dalga=0.0, egim=6, z0=1.674, sarkma=.020):
    def dz(i, a): return dalga * math.sin(a * 3 + .6) if i in (1, 2) else 0
    k = [(1.0, 1.0, -.004), (kenar, kenar, -sarkma - .008), (kenar, kenar, -sarkma), (1.03, 1.03, .006), (1.0, 1.0, .010), (.975, .975, .044), (.94, .94, tepe * .76), (.76, .76, tepe)]
    donel_sapka(y, k, [renk, renk, renk, renk, kurdele, renk, renk], (0, 0, tepe + .004), z0, egim, dz=dz)


def fotr(y, K, renk=(9, 11), kurdele=(9, 14), kenar=1.50, egim=5):
    def dz(i, a):
        if i in (1, 2): return .020 * math.sin(a) ** 2 - .006 * math.cos(a)
        if i == 7: return -.018 * yumusak(.55, 1, math.cos(a)) - .008 * yumusak(.6, 1, -math.cos(a))
        return 0
    k = [(1.0, 1.0, -.002), (kenar, kenar * 1.04, -.012), (kenar, kenar * 1.04, -.004), (1.02, 1.02, .006), (1.0, 1.0, .010), (.975, .985, .042), (.93, .97, .094), (.70, .86, .116)]
    donel_sapka(y, k, [renk, renk, renk, renk, kurdele, renk, renk], (0, 0, .096), 1.674, egim, dz=dz)


def kova_sapka(y, K, renk=(11, 9), kenar=None, egim=6):
    k = [(1.0, 1.0, -.002), (1.44, 1.44, -.046), (1.46, 1.46, -.037), (1.05, 1.05, .010), (1.02, 1.02, .018), (.97, .97, .058), (.86, .86, .098)]
    donel_sapka(y, k, [kenar or renk, kenar or renk, kenar or renk, renk, renk, renk], (0, 0, .104), 1.682, egim)


def kep(y, K, renk=(9, 0), siper=None, on=None, egim=4, dugme=True):
    k = [(1.02, 1.02, -.012), (1.045, 1.045, .006), (1.02, 1.02, .044), (.90, .92, .084), (.60, .62, .112), (.24, .25, .123)]
    ren = (lambda j: on if j in (15, 0, 1) else renk) if on else renk
    M = donel_sapka(y, k, [renk, ren, ren, ren if not on else renk, renk], (0, 0, .125), 1.674, egim)
    siperlik(y, M, siper or renk)
    if dugme: y.kure(olcekle(M @ tasi(0, 0, .125), .011, .011, .007), "sapka", siper or renk, 6, 4)


def kasket(y, K, renk=(9, 13), siper=None, egim=6):
    k = [(1.03, 1.03, -.008), (1.08, 1.10, .008, .004), (1.15, 1.20, .034, .012), (1.04, 1.10, .060, .012), (.66, .72, .077, .008)]
    M = donel_sapka(y, k, renk, (0, .008, .082), 1.676, egim)
    siperlik(y, M, siper or renk, boy=.052, genis=52, dus=.014, kivrim=.016)


def asci_sapkasi(y, K, renk=(9, 15)):
    k = [(1.04, 1.04, -.006), (1.05, 1.05, .056), (1.00, 1.00, .064), (1.24, 1.24, .100), (1.30, 1.30, .140), (1.14, 1.14, .176), (.64, .64, .194)]
    donel_sapka(y, k, renk, (0, 0, .190), 1.676, 6, oran=lambda i, j: 1 + (.045 if j % 2 else -.045) if i >= 3 else 1)
    y.keskin.add("sapka")


def bere(y, K, renk=(9, 7), manset=None, ponpon=None, egim=10):
    k = [(1.03, 1.03, -.032), (1.13, 1.13, -.024), (1.13, 1.13, .016), (1.05, 1.05, .024), (1.05, 1.06, .056), (.87, .89, .100), (.48, .50, .130)]
    m = manset or renk
    M = donel_sapka(y, k, [m, m, m, renk, renk, renk], (0, 0, .138), 1.676, egim)
    if ponpon: y.kure(olcekle(M @ tasi(0, 0, .150), .032, .032, .030), "sapka", ponpon, 8, 5)


def denizci_beresi(y, K, renk=(9, 15), bant=(9, 7), ponpon=(9, 0)):
    k = [(1.03, 1.03, -.016), (1.045, 1.045, .018), (1.10, 1.10, .026), (1.26, 1.26, .046), (1.22, 1.22, .064), (.72, .72, .075)]
    M = donel_sapka(y, k, [bant, renk, renk, renk, renk], (0, 0, .076), 1.680, 9)
    y.kure(olcekle(M @ tasi(0, 0, .084), .020, .020, .016), "sapka", ponpon, 7, 5)


def basortusu(y, K, renk=(9, 8), kenar=(10, 8)):
    """Çene altından bağlı başörtüsü; arkası üçgen iner."""
    def c(a):
        a = acisal(a)
        return 1.704 - .012 * yumusak(.2, .7, a) - .245 * yumusak(.78, 1.35, a) - .075 * yumusak(1.3, 2.0, a) - .075 * yumusak(2.3, 3.14, a)

    def pay(a): return .018 + .012 * yumusak(.8, 2.4, acisal(a))
    sac_kabugu(y, c, pay, acilar=ayna([0, 20, 38, 52, 64, 78, 95, 118, 142, 162, 180]), m=7, tepe=.026, sarkan=True, renk=renk, parca="sapka", keskin=False, us=1.7, kenar=kenar)
    for s in (1, -1):    # yanaktan çene altına inen uç
        yol = [Vector((s*.112, .040, 1.462)), Vector((s*.092, .078, 1.402)), Vector((s*.045, .100, 1.360)), Vector((0, .106, 1.348))]
        y.serit(yol, [Vector((s, .6, 0)), Vector((s * .8, .8, -.3)), Vector((s * .3, 1, -.5)), Vector((0, 1, -.5))], [.060, .050, .034, .024], .010, "sapka", renk)
        y.loft([cember(Vector((s*.010, .112, 1.346)), EY, EZ, .008, .010, 5), cember(Vector((s*.030, .118, 1.332)), EY, EZ, .007, .018, 5)], "sapka", kenar, (0, .112, 1.346), (s*.046, .116, 1.314))
    y.kure(olcekle(tasi(0, .114, 1.346), .013, .011, .012), "sapka", kenar, 6, 4)


def bandana(y, K, renk=(9, 2), kenar=None):
    """Alından enseye bağlanan bandana."""
    def c(a):
        a = acisal(a)
        return 1.690 - .040 * yumusak(.7, 1.6, a) - .050 * yumusak(1.6, 2.6, a)
    sac_kabugu(y, c, lambda a: .020, m=4, tepe=.022, renk=renk, parca="sapka", keskin=False, kenar=kenar)
    y.kure(olcekle(tasi(0, -.118, 1.600), .018, .014, .016), "sapka", renk, 6, 4)
    for s in (1, -1):
        yol = [Vector((s*.006, -.122, 1.598)), Vector((s*.030, -.142, 1.570)), Vector((s*.044, -.150, 1.520))]
        y.serit(yol, [Vector((0, -1, .2))] * 3, [.014, .034, .040], .006, "sapka", renk)


# ================================================================ ÜST GİYSİ
ETEK = {
    "diz": [(.900, .178, .152, .012), (.820, .196, .170, .010), (.735, .208, .180, .008), (.640, .218, .186, .006), (.540, .230, .194, .004)],
    "uzun": [(.900, .178, .152, .012), (.820, .192, .168, .010), (.735, .200, .176, .008), (.620, .206, .180, .004), (.500, .210, .180, .002), (.440, .212, .180, .002), (.380, .214, .180, .002), (.240, .224, .186, .000)],
}


def dis_yuzey(K):
    """Üstüne giyilen parçanın izleyeceği yüzey: gövde, altında etek varsa eteğin dış çizgisi."""
    et = next((p[1].get("tur", "diz") for p in K.get("parca", []) if isinstance(p, tuple) and p[0] is etek), None)

    def yuzey(z, a, pay):
        p = beden_noktasi(z, a, pay)
        if et and z < .96:
            rx, ry, yy = ara(ETEK[et], min(z, .90))
            q = Vector(((rx + pay) * math.sin(a), yy + (ry + pay) * math.cos(a), z))
            p = p.lerp(q, 1 - yumusak(.92, .96, z))
        return p
    return yuzey, et


def ust_giysi(y, K):
    """Gövde + kollar tek kapalı parça. kol: kisa, uzun, siyrik, yok. etek verilirse elbise olur."""
    G = dict(renk="ust", kolRenk=None, kol="kisa", alt=.795, etek=None, cizgili=None, manset=None, kusak=None)
    G.update(K.get("ust", {}))
    n, a = Y["govde"], Y["kolDelik"]
    satir = [r for r in O["govde"] if r[0] != .840 and r[0] > (.93 if G["etek"] else G["alt"] + .02)]
    satir += ETEK[G["etek"]] if G["etek"] else [(G["alt"], *ara(O["beden"], G["alt"]))]
    hv = [y.halka(cember(Vector((0, yy, z)), EX, EY, rx, ry, n)) for z, rx, ry, yy in satir]
    ust = next(i for i, r in enumerate(satir) if r[0] == 1.255)
    alt = next(i for i, r in enumerate(satir) if r[0] == 1.136)
    q = n // 4
    delik = {(i, (s * q + k) % n) for s in (1, 3) for k in range(-a // 2, a // 2) for i in range(ust, alt)}

    def renk(i):
        if G["kusak"] and G["etek"] and satir[i][0] == .980: return G["kusak"]
        return G["cizgili"] if G["cizgili"] and i >= 3 and i % 2 else G["renk"]
    for i in range(len(hv) - 1):
        for j in range(n):
            if (i, j) in delik: continue
            y.yuz((hv[i][j], hv[i][(j + 1) % n], hv[i + 1][(j + 1) % n], hv[i + 1][j]), "ust", renk(i))
    # Yaka ve etek: içeri kıvrılıp kapanır
    z, rx, ry, yy = satir[0]
    ic = y.halka(cember(Vector((0, yy, z - .004)), EX, EY, rx - .010, ry - .010, n))
    y.bagla(hv[0], ic, "ust", renk(0)); y.kapat(ic, (0, yy, z - .03), "ust", renk(0))
    z, rx, ry, yy = satir[-1]
    ic = y.halka(cember(Vector((0, yy, z + .002)), EX, EY, rx - .014, ry - .014, n))
    y.bagla(hv[-1], ic, "ust", renk(len(satir) - 2)); y.kapat(ic, (0, yy, z + .05), "ust", renk(len(satir) - 2))
    # Kollar: gövdedeki açıklığın kenarına kaynar
    D, Bi, kr = O["dirsekX"], O["bilekX"], G["kolRenk"] or G["renk"]
    xs = {"kisa": [(.178, .056, .062), (.205, .054, .056), (.245, .052, .053), (O["kolagzi"], .053, .053)],
          "yok": [(.172, .050, .054), (.200, .044, .046), (.235, .038, .038), (.275, .0335, .0335)],
          "siyrik": [(.178, .056, .062), (.225, .052, .054), (.285, .048, .049), (D - .075, .045, .045), (D - .070, .052, .052), (D - .038, .052, .052)],
          "uzun": [(.178, .056, .062), (.225, .052, .054), (.300, .046, .047), (D - .040, .042, .043), (D, .040, .043), (D + .040, .038, .039), (.505, .035, .036), (Bi - .024, .034, .035), (Bi - .020, .039, .040), (Bi + .006, .039, .040)]}[G["kol"]]
    kapa = {"kisa": .011, "yok": .004}.get(G["kol"], .010)
    for s, m in ((1, q), (-1, 3 * q)):
        yon = 1 if s > 0 else -1
        kenar = [hv[ust][(m - k * yon) % n] for k in range(0, a // 2 + 1)]
        kenar += [hv[i][(m - a // 2 * yon) % n] for i in range(ust + 1, alt)]
        kenar += [hv[alt][(m - k * yon) % n] for k in range(a // 2, -a // 2 - 1, -1)]
        kenar += [hv[i][(m + a // 2 * yon) % n] for i in range(alt - 1, ust, -1)]
        kenar += [hv[ust][(m + k * yon) % n] for k in range(a // 2, 0, -1)]
        N = len(kenar)

        def hal(x, rz, ry): return [Vector((s * x, ry * math.sin(2*math.pi*j/N), O["kolZ"] + rz * math.cos(2*math.pi*j/N))) for j in range(N)]

        def krenk(i):
            if G["manset"] and i >= len(xs) - (1 if G["kol"] != "kisa" else 1): return G["manset"]
            return G["cizgili"] if G["cizgili"] and i % 2 else kr
        onceki = kenar
        for i, (x, rz, ry) in enumerate(xs):
            h = y.halka(hal(x, rz, ry)); y.bagla(onceki, h, "ust", krenk(i) if G["kol"] != "yok" else (kr if G["kolRenk"] else "ten")); onceki = h
        x, rz, ry = xs[-1]
        son = krenk(len(xs) - 1) if G["kol"] != "yok" else (kr if G["kolRenk"] else "ten")
        h = y.halka(hal(x - .002, rz - kapa, ry - kapa)); y.bagla(onceki, h, "ust", son)
        y.kapat(h, (s * (x - .04), 0, O["kolZ"]), "ust", son)


def acik_kabuk(y, K, renk=(9, 11), alt=.780, acik=((.76, .10), (1.05, .10), (1.29, .85)), pay=.012, kalin=.010, uc=0.0, parca="kabuk", klapa=None, sutun=13, dugme=None):
    """Önü açık yelek, ceket ya da hırka. acik: (z, açıklığın yarı açısı) tablosu; uc: ön uçların aşağı sarkması."""
    ac = lambda z: ara(list(acik), z)[0]
    beden_noktasi = dis_yuzey(K)[0]
    zs = [z for z in (1.291, 1.279, 1.255, 1.197, 1.136, 1.060, .980, .900, .840, .780, .700, .620) if z > alt + .02] + [alt]
    D, I = [], []
    for z in zs:
        d, k = [], []
        for j in range(sutun + 1):
            a0 = ac(z); a = a0 + (2 * math.pi - 2 * a0) * j / sutun
            zz = z - uc * (1 - yumusak(.1, .7, acisal(a))) * (1 - yumusak(alt, alt + .14, z))
            d.append(beden_noktasi(zz, a, pay)); k.append(beden_noktasi(zz, a, pay - kalin))
        D.append(d); I.append(k)
    y.yama(D, I, parca, renk)
    if klapa:   # yaka devriği: açıklığın iki kenarında dışa dönen parça
        for s in (1, -1):
            d, k = [], []
            for z, w in ((1.294, .10), (1.270, .40), (1.215, .50), (1.150, .42), (1.085, .22), (1.035, .03)):
                a = ac(z)
                d.append([beden_noktasi(z, s * (a + w * t), pay + .008 + .003 * math.sin(math.pi * t)) for t in (-.12, .5, 1)])
                k.append([beden_noktasi(z, s * (a + w * t), pay - .002) for t in (-.12, .5, 1)])
            y.yama(d, k, parca, klapa)
    if dugme:
        for z in dugme[1]: dugme_koy(y, beden_noktasi(z, ac(z) + .075, pay), beden_noktasi(z, ac(z) + .075, pay + .02), dugme[0])


def dugme_koy(y, p, dis, renk, r=.0085, parca="kabuk"):
    N = (dis - p).normalized(); W = N.cross(EZ).normalized(); U = W.cross(N)
    y.loft([cember(p + N * .001, W, U, r, r, 6), cember(p + N * .005, W, U, r * .8, r * .8, 6)], parca, renk, p - N * .002, p + N * .006)


def on_dugmeler(y, K, renk=(9, 15), zler=(1.215, 1.140, 1.060, .980, .900), pay=.0005):
    for z in zler: dugme_koy(y, beden_noktasi(z, 0, pay), beden_noktasi(z, 0, pay + .02), renk, parca="ust")


def onluk(y, K, renk=(9, 3), alt=.580, gogus=1.160, bag=None, cep=None, yarim=False, bel=.916):
    """Önlük: göğüslük + etek tek levha, boyun askısı ve arkadan bağ. yarim: yalnızca belden aşağısı."""
    yuzey, et = dis_yuzey(K)      # altında etek varsa onu izler
    g = [(gogus, .56), (1.105, .60), (1.050, .66), (1.000, .95), (.955, 1.55), (.900, 1.62), (.820, 1.60), (.735, 1.52), (.650, 1.45), (alt, 1.40)]
    if yarim: g = [(bel, 1.50)] + [r for r in g if r[0] < bel - .02]
    D, I = [], []
    for z, w in g:
        # Belden aşağısı karnın ucundan düz iner
        d = [yuzey(z, w * (2 * j / 8 - 1), .008 if yarim and z == bel else .015) for j in range(9)]
        if z < .80 and not et:
            for p in d: p.y = max(p.y, p.y + (.012 if abs(p.x) < .12 else 0))
        D.append(d); I.append([Vector((p.x * .985, p.y - .009, p.z)) for p in d])
    y.yama(D, I, "kabuk", renk)
    b = bag or renk
    # Bel bağı: arkadan dolanır
    A = [R(82 + 196 * j / 9) for j in range(10)]
    zb = (bel, bel - .030) if yarim else (.962, .932)
    y.yama([[yuzey(z, a, .013) for a in A] for z in zb], [[yuzey(z, a, .003) for a in A] for z in zb], "kabuk", b)
    for s in (1, -1):    # arkadaki fiyonk
        p = yuzey(sum(zb) / 2, math.pi, .016)
        y.loft([cember(p + EX * s * .004, EY, EZ, .006, .008, 5), cember(p + EX * s * .040 - EY * .010, EY, EZ, .008, .024, 5)], "kabuk", b, p, p + EX * s * .056 - EY * .008)
    if not yarim:
        for s in (1, -1):
            yol = [beden_noktasi(gogus - .012, s * .50, .014), beden_noktasi(1.225, s * .62, .012), beden_noktasi(1.272, s * .95, .010), Vector((s * .078, .000, 1.300)), Vector((s * .050, -.058, 1.292)), Vector((0, -.066, 1.286))]
            y.serit(yol, [Vector((s * .4, 1, 0)), Vector((s * .5, .9, .4)), Vector((s * .4, .5, 1)), EZ, Vector((0, -.6, 1)), Vector((0, -.8, 1))], .026, .008, "kabuk", b)
    if cep:
        A = [-.46 + .92 * j / 4 for j in range(5)]
        Z = (.900, .830, .770)
        y.yama([[yuzey(z, a, .022) for a in A] for z in Z], [[yuzey(z, a, .012) for a in A] for z in Z], "kabuk", cep)


def tulum(y, K, renk="alt", dugme=(11, 12), gogus=1.140, cep=True):
    """Bahçıvan tulumunun göğüslüğü ve askıları; pantolonu alt_giysi(ustte=True) kurar."""
    def levha(zw, taraf, pay=.016):
        D, I = [], []
        for z, w in zw:
            A = [taraf + w * (2 * j / 6 - 1) for j in range(7)]
            D.append([beden_noktasi(z, a, pay) for a in A]); I.append([beden_noktasi(z, a, pay - .011) for a in A])
        y.yama(D, I, "kabuk", renk)
    levha([(gogus, .50), (1.075, .56), (1.000, .66), (.940, 1.05), (.880, 1.27)], 0)
    levha([(1.060, .42), (1.000, .62), (.940, 1.10), (.868, 1.32)], math.pi)
    for s in (1, -1):
        yol = [beden_noktasi(gogus - .025, s * .40, .017), beden_noktasi(1.215, s * .50, .015), beden_noktasi(1.268, s * .85, .011), Vector((s * .098, .000, 1.284)),
               beden_noktasi(1.262, s * 2.35, .013), beden_noktasi(1.180, s * 2.72, .014), beden_noktasi(1.050, s * 2.88, .016)]
        y.serit(yol, [Vector((s*.4, 1, 0)), Vector((s*.4, 1, .3)), Vector((s*.4, .5, 1)), EZ, Vector((s*.4, -.5, 1)), Vector((s*.3, -1, .3)), Vector((s*.2, -1, 0))], .034, .009, "kabuk", renk)
        p = beden_noktasi(gogus - .030, s * .40, .024)
        dugme_koy(y, p, beden_noktasi(gogus - .030, s * .40, .06), dugme, .013)
    if cep:
        A = [-.32 + .64 * j / 3 for j in range(4)]
        Z = (1.085, 1.035, .995)
        y.yama([[beden_noktasi(z, a, .023) for a in A] for z in Z], [[beden_noktasi(z, a, .014) for a in A] for z in Z], "kabuk", renk)


def sal(y, K, renk=(9, 2), alt=1.015, uc=.090, cicek=None, kenar=None):
    """Omuzlara atılmış şal: önde ve arkada sivri iner, kollar üstünde kısa pelerin gibi durur."""
    A = esit(16)

    def hz(a): return alt + uc * (1 - max(yumusak(.55, 1, math.cos(a)), yumusak(.55, 1, -math.cos(a))))
    zs = (1.296, 1.284, 1.258, 1.200, 1.140)
    D = [[beden_noktasi(z, a, .018) for a in A] for z in zs] + [[beden_noktasi(1.140 + (hz(a) - 1.140) * t, a, .020) for a in A] for t in (.55, 1)]
    I = [[beden_noktasi(z, a, .004) for a in A] for z in zs] + [[beden_noktasi(1.140 + (hz(a) - 1.140) * t, a, .006) for a in A] for t in (.55, 1)]
    y.boru(D, I, "kabuk", [renk] * 5 + [kenar or renk])
    for s in (1, -1):
        hs = [[Vector((s * x, ry * math.sin(2*math.pi*j/8), O["kolZ"] + dz + rz * math.cos(2*math.pi*j/8))) for j in range(8)]
              for x, rz, ry, dz in ((.130, .064, .078, 0), (.190, .066, .072, 0), (.245, .068, .070, -.002), (.300, .072, .074, -.004), (.318, .072, .074, -.004))]
        y.loft(hs, "kabuk", [renk, renk, renk, kenar or renk], (s * .10, 0, O["kolZ"]), (s * .29, 0, O["kolZ"]))
    y.kure(olcekle(tasi(*beden_noktasi(1.150, 0, .026)), .020, .014, .018), "kabuk", kenar or renk, 6, 4)
    if cicek:
        for i, (z, d) in enumerate(((1.215, 38), (1.215, -40), (1.120, 20), (1.115, -22), (1.150, 62), (1.150, -64), (1.225, 150), (1.225, 212), (1.130, 162), (1.135, 196), (1.070, 180))):
            p, q = beden_noktasi(z, R(d), .0205), beden_noktasi(z, R(d), .06)
            N = (q - p).normalized(); W = N.cross(EZ).normalized(); U = W.cross(N)
            c = cicek[i % len(cicek)]
            y.loft([[p + (W * math.sin(2*math.pi*j/10) + U * math.cos(2*math.pi*j/10)) * (.015 if j % 2 else .008) + N * .001 for j in range(10)]], "kabuk", c, p - N * .003, p + N * .005)


# ================================================================ YAKA, KRAVAT, KOLYE
def gomlek_yaka(y, K, renk="ust", acik=16, sivri=.030):
    """Devrik gömlek yakası; önü açık, uçları sivri."""
    A = [R(acik + (360 - 2 * acik) * j / 12) for j in range(13)]

    def nokta(rx, ry, z, a): return Vector((rx * math.sin(a), .011 + ry * math.cos(a), z))
    on = lambda a: 1 - yumusak(R(acik), R(acik + 45), acisal(a))
    D = [[nokta(.058, .056, 1.322 - .006 * on(a), a) for a in A], [nokta(.068, .064, 1.319 - .006 * on(a), a) for a in A],
         [nokta(.090 - .004 * on(a), .076 + .012 * on(a), 1.292 - sivri * on(a), a) for a in A]]
    I = [[nokta(.053, .051, 1.316 - .006 * on(a), a) for a in A], [nokta(.060, .057, 1.309 - .006 * on(a), a) for a in A],
         [nokta(.082 - .004 * on(a), .069 + .010 * on(a), 1.284 - sivri * on(a), a) for a in A]]
    y.yama(D, I, "yaka", renk)


def dik_yaka(y, K, renk="ust", boy=.040):
    """Kazak yakası: boynu saran kalın halka."""
    z0 = 1.284
    k = [(.066, z0), (.070, z0 + boy * .35), (.069, z0 + boy * .8), (.062, z0 + boy)]
    y.boru([cember(Vector((0, .013, z)), EX, EY, r, r * .95, 10) for r, z in k], [cember(Vector((0, .013, z)), EX, EY, r - .014, r * .95 - .014, 10) for r, z in k], "yaka", renk)


def v_yaka(y, K, renk=(9, 15), alt=1.165, genis=.50, kenar=None):
    """Kazağın V yakasından görünen gömlek: göğse yapışık üçgen parça."""
    Z = [(1.284, 1.0), (1.255, .80), (1.215, .48), (alt, .04)]
    D = [[beden_noktasi(z, genis * w * t, .0045) for t in (-1, -.5, 0, .5, 1)] for z, w in Z]
    I = [[beden_noktasi(z, genis * w * t, -.006) for t in (-1, -.5, 0, .5, 1)] for z, w in Z]
    y.yama(D, I, "ust", renk)


def reflektor(y, K, renk=(11, 10), zler=(1.000, .900), acik=.17):
    """İş yeleğinin parlak bantları."""
    for z in zler:
        A = [acik + (2 * math.pi - 2 * acik) * j / 13 for j in range(14)]
        y.yama([[beden_noktasi(z + d, a, .0155) for a in A] for d in (.016, -.016)], [[beden_noktasi(z + d, a, .006) for a in A] for d in (.016, -.016)], "kabuk", renk)


def arti(y, K, renk=(9, 15), z=1.130, b=.030, k=.011):
    """Göğüste artı işareti (cankurtaran)."""
    for w, h in ((b, k), (k, b)):
        N = [[beden_noktasi(z + h * v, u * w / .16, p) for u in (-1, 0, 1)] for v in (1, -1) for p in (.004,)]
        y.yama(N, [[beden_noktasi(z + h * v, u * w / .16, -.004) for u in (-1, 0, 1)] for v in (1, -1)], "ust", renk)


def duduk(y, K, ip=(9, 0), renk=(11, 14)):
    """Cankurtaran düdüğü: boyundan sarkan ip ve düdük."""
    for s in (1, -1):
        yol = [Vector((0, -.050, 1.294)), Vector((s * .062, .004, 1.296)), beden_noktasi(1.240, s * .42, .006), beden_noktasi(1.170, s * .20, .006), beden_noktasi(1.120, s * .02, .008)]
        y.serit(yol, [Vector((0, -.5, 1)), Vector((s * .5, 0, 1)), Vector((s * .3, 1, .6)), EY, EY], .010, .005, "kabuk", ip)
    p = beden_noktasi(1.106, 0, .016)
    y.loft([cember(p + EX * x, EY, EZ, .012, .014, 7) for x in (-.012, .014)], "kabuk", renk, p - EX * .014, p + EX * .016)


def papyon(y, K, renk=(9, 14), r=1.0):
    p = Vector((0, .080, 1.288))
    for s in (1, -1):
        y.loft([cember(p + EX * s * .005 * r, EY, EZ, .007, .008 * r, 6), cember(p + EX * s * .040 * r, EY, EZ, .010, .024 * r, 6)], "yaka", renk, p, p + EX * s * .044 * r)
    y.kure(olcekle(tasi(*(p + EY * .004)), .010, .010, .011), "yaka", renk, 6, 4)


def kravat(y, K, renk=(9, 10), alt=1.000):
    yol = [Vector((0, .076, 1.292))] + [beden_noktasi(z, 0, .003) for z in (1.262, 1.200, 1.120, 1.050, alt)]
    en = [.030, .022, .028, .036, .042, .030]
    y.serit(yol, [EY] * 6, en, .008, "kabuk", renk)


def fular(y, K, renk=(9, 0), uclu=True):
    """Boyna bağlı mendil."""
    k = [(.064, 1.276), (.074, 1.290), (.072, 1.306), (.058, 1.312)]
    y.boru([cember(Vector((0, .013, z)), EX, EY, r, r * .95, 10) for r, z in k], [cember(Vector((0, .013, z)), EX, EY, r - .012, r * .95 - .012, 10) for r, z in k], "yaka", renk)
    p = Vector((0, .086, 1.284))
    y.kure(olcekle(tasi(*p), .015, .012, .013), "yaka", renk, 6, 4)
    if uclu:
        for s in (1, -1):
            yol = [p, p + Vector((s * .020, .006, -.022)), p + Vector((s * .036, .012, -.062))]
            y.serit(yol, [EY] * 3, [.012, .030, .034], .007, "yaka", renk)


def inci(y, K, renk=(9, 15), adet=15, r=.0075, dus=.030):
    """Boyunda boncuk dizisi."""
    for j in range(adet):
        a = 2 * math.pi * j / adet
        y.kure(olcekle(tasi(.076 * math.sin(a), .012 + .070 * math.cos(a), 1.293 - dus * max(0, math.cos(a)) ** 2), r, r, r), "yaka", renk, 5, 3)


def baskan_zinciri(y, K, renk=(11, 12), renk2=(11, 13)):
    """Omuzlardan göğse inen altın başkan zinciri ve madalyon."""
    yol = [beden_noktasi(1.284, math.pi, .020)]
    for d, z in ((150, 1.288), (118, 1.290), (88, 1.284), (62, 1.268), (44, 1.232), (30, 1.185), (16, 1.140)): yol.append(beden_noktasi(z, R(d), .024))
    for s in (1, -1):
        for i, p in enumerate(yol):
            if s < 0 and i == 0: continue
            p = Vector((s * p.x, p.y, p.z)); k = .013 if i % 2 else .016
            y.kure(olcekle(tasi(*p), k, k * .7, k), "kabuk", renk if i % 2 else renk2, 6, 4)
    p = beden_noktasi(1.100, 0, .024)
    y.loft([cember(p + EY * d, EX, EZ, r, r, 10) for d, r in ((-.004, .030), (.004, .032), (.010, .026))], "kabuk", [renk, renk2], p - EY * .006, p + EY * .012)


# ================================================================ ALT GİYSİ
def alt_giysi(y, K):
    """Şort ya da pantolon; ustte: gömleğin dışından bağlanır (kemerli pantolon, tulum)."""
    A = dict(tur="sort", renk="alt", ustte=False, paca=None, genis=1.0, kivrik=None, kemer=None, toka=(11, 12))
    A.update(K.get("alt", {}))
    if A["tur"] == "yok": return
    n = Y["govde"]
    satir = O["kalcaDis"] if A["ustte"] else O["kalca"]
    hv = [y.halka(cember(Vector((0, yy, z)), EX, EY, rx, ry, n)) for z, rx, ry, yy in satir]
    for a, b in zip(hv, hv[1:]): y.bagla(a, b, "alt", A["renk"])
    y.kapat(hv[0], (0, satir[0][3], satir[0][0] + .006), "alt", A["renk"])
    son, yar = hv[-1], n // 2
    ag = [y.bm.verts.new((0, yy, O["agZ"] + dz)) for yy, dz in ((.055, .004), (0, 0), (-.050, .004))]
    uzun = A["tur"] == "pantolon"
    bot = K.get("ayak", {}).get("tur") == "bot"
    paca = A["paca"] or ((.140 if bot else .078) if uzun else O["paca"])
    dar = uzun and (bot or paca > .2)      # çizmenin içine giren paça
    if uzun:
        zs = [z for z in (.655, .600, .520, .480, .440, .400, .300, .190) if z > paca + .03] + [paca]
        yaricap = lambda z: ara([(.078, .054), (.300, .053), (.440, .058), (.560, .066), (.655, .072)], z)[0] * A["genis"] * (1 - .20 * (1 - yumusak(paca + .02, paca + .13, z)) if dar else 1)
    else:
        zs = [.655, .610, paca] if paca > .50 else [.655, .600, .540, paca]
        yaricap = lambda z: O["pacaR"] + .010 * (1 - min(1, (O["agZ"] - z) / (O["agZ"] - O["paca"])))
    for s in (1, -1):
        # Bacak halkası: yarım kalça halkası + ağ çizgisi
        halka = [son[(s * k) % n] for k in range(yar + 1)] + ag[::-1]
        ac = [math.pi * k / yar * .86 for k in range(yar + 1)] + [math.pi * (.86 + 1.14 * k / 4) for k in (1, 2, 3)]
        ac = [t + .07 * math.pi for t in ac]

        def hal(z, r):
            t = min(1, (O["agZ"] - z) / (O["agZ"] - O["paca"]))
            c = Vector((s * (O["bacakX"] - .010 * (1 - max(0, t))), .002, z))
            return [c + Vector((s * r * math.sin(t2), r * 1.08 * math.cos(t2), 0)) for t2 in ac]
        onceki = halka
        for z in zs:
            if A["kivrik"] and z == zs[-1]:     # kıvrık paça: kalın, ayrı renk
                for zz, r in ((z + .052, yaricap(z) + .001), (z + .050, yaricap(z) + .009)):
                    h = y.halka(hal(zz, r)); y.bagla(onceki, h, "alt", A["renk"]); onceki = h
                h = y.halka(hal(z, yaricap(z) + .009)); y.bagla(onceki, h, "alt", A["kivrik"]); onceki = h
                continue
            h = y.halka(hal(z, yaricap(z))); y.bagla(onceki, h, "alt", A["renk"]); onceki = h
        r = yaricap(zs[-1]) - .014
        h = y.halka(hal(paca + .002, r)); y.bagla(onceki, h, "alt", A["kivrik"] or A["renk"])
        y.kapat(h, Vector((s * O["bacakX"], .002, paca + .04)), "alt", A["kivrik"] or A["renk"])
    if A["kemer"]:
        z, rx, ry, yy = satir[0]
        k = [(z + .006, .002), (z - .002, .010), (z - .026, .013), (z - .032, .006)]
        y.boru([cember(Vector((0, yy, zz)), EX, EY, rx + p, ry + p, n) for zz, p in k], [cember(Vector((0, yy, zz)), EX, EY, rx + p - .012, ry + p - .012, n) for zz, p in k], "ust", A["kemer"])
        if A["toka"]:
            p = Vector((0, yy + ry + .012, z - .014))
            y.loft([[p + Vector((sx * .020, d, sz * .015)) for sx, sz in ((1, 1), (1, -1), (-1, -1), (-1, 1))] for d in (-.004, .006)], "ust", A["toka"], p - EY * .006, p + EY * .007)


def etek(y, K, renk="alt", tur="diz", bel=.940, kusak=None):
    """Bluzun dışından bağlanan ayrı etek."""
    b = ara(O["beden"], bel)
    satir = [(bel, b[0] + .007, b[1] + .007, b[2]), (bel - .030, b[0] + .012, b[1] + .013, b[2])] + [r for r in ETEK[tur] if r[0] < bel - .06]
    n = 14
    hv = y.loft([cember(Vector((0, yy, z)), EX, EY, rx, ry, n) for z, rx, ry, yy in satir], "etek", [kusak or renk] + [renk] * (len(satir) - 2), (0, b[2], bel + .004))
    z, rx, ry, yy = satir[-1]
    ic = y.halka(cember(Vector((0, yy, z + .002)), EX, EY, rx - .014, ry - .014, n))
    y.bagla(hv[-1], ic, "etek", renk); y.kapat(ic, (0, yy, z + .05), "etek", renk)


# ================================================================ AYAKKABI
def ayakkabi(y, K):
    """tur: ayakkabi, spor, babet, bot, cizme, terlik, sandalet; renk, taban."""
    A = dict(tur=None, renk=(11, 4), taban=(11, 3), ust=None)
    A.update(K.get("ayak", {}))
    t = A["tur"]
    if t is None: return
    for s in (1, -1):
        c0, F, X, ac = ayak_ekseni(s)
        if t in ("terlik", "sandalet"): terlik(y, A, c0, F, X, s, t == "sandalet"); continue
        # Taban: ayak izi biçiminde ince levha
        n, kal = 11, {"spor": .022, "bot": .022, "cizme": .020}.get(t, .015)

        def iz(z, pay):
            h = []
            for j in range(n):
                a = 2 * math.pi * j / n
                h.append(c0 + F * (.052 + (.114 + pay) * math.cos(a)) + X * ((.043 + .007 * math.cos(a) + pay) * math.sin(a)) + EZ * z)
            return h
        y.loft([iz(0, -.003), iz(kal, 0)], "taban", A["taban"], c0 + F * .05, c0 + F * .05 + EZ * kal)
        # Yüz: topuktan buruna kemer kesitler
        yuk = {"babet": .62, "spor": 1.02, "bot": 1.12, "cizme": 1.12}.get(t, 1.0)
        kes = [(-.056, .022, .050), (-.042, .035, .080), (-.004, .040, .096), (.034, .042, .086), (.072, .045, .066), (.108, .044, .052), (.140, .036, .042), (.160, .020, .030)]
        hs = []
        for f, w, h in kes:
            h = kal + (h * yuk - .010) if t != "babet" or f < 0 or f > .10 else kal + .018
            z0 = kal * .6
            u = [(-.86, 0), (.86, 0), (1.0, .32), (.80, .76), (.34, 1.0), (-.34, 1.0), (-.80, .76), (-1.0, .32)]
            hs.append([c0 + F * f + X * (w * a) + EZ * (z0 + (h - z0) * b) for a, b in u])
        y.loft(hs, "taban", A["renk"], c0 - F * .062 + EZ * (kal + .020), c0 + F * .167 + EZ * (kal + .010))
        if t in ("bot", "cizme"):      # konç
            u = .300 if t == "cizme" else .165
            k = [(.060, .043, .050), (.110, .043, .046), ((u + .11) / 2, .048, .050), (u - .020, .054, .056), (u - .018, .059, .061), (u, .059, .061)]
            hv = y.loft([cember(Vector((c0.x, .002, z)), EX, EY, a, b, 9) for z, a, b in k], "bacak", [A["renk"]] * 4 + [A["ust"] or A["renk"]], (c0.x, .002, .050))
            h = y.halka(cember(Vector((c0.x, .002, u - .002)), EX, EY, .048, .050, 9))
            y.bagla(hv[-1], h, "bacak", A["ust"] or A["renk"]); y.kapat(h, (c0.x, .002, u - .030), "bacak", A["ust"] or A["renk"])
        elif t == "spor":              # beyaz burun ve bağcık
            for f, h in ((.040, .086), (.060, .074), (.080, .064)):
                p = c0 + F * f + EZ * (kal + h * yuk - .010)
                y.loft([cember(p + X * x, F, EZ, .0045, .0045, 4) for x in (-.020, .020)], "taban", (9, 15), p - X * .022, p + X * .022)


def terlik(y, A, c0, F, X, s, sandalet):
    n = Y["ayak"] + 4

    def iz(z, pay):     # önde geniş, topukta dar
        h = []
        for j in range(n):
            t = 2 * math.pi * j / n
            h.append(c0 + F * (.047 + (.112 + pay) * math.cos(t)) + X * ((.043 + .008 * math.cos(t) + pay) * math.sin(t)) + EZ * z)
        return h
    y.loft([iz(.000, -.003), iz(.017, 0), iz(.024, -.004)], "taban", A["taban"], c0 + F * .047, c0 + F * .047 + EZ * .024)
    if sandalet:        # iki bant: parmak üstü ve bilek önü
        yollar = [[c0 + F * f + X * (w * math.sin(a)) + EZ * (.018 + h * math.cos(a)) for a in (R(-90), R(-50), 0, R(50), R(90))] for f, w, h in ((.102, .046, .036), (.048, .046, .060))]
        for yol in yollar:
            hs = [[p + F * .011, p + (p - (c0 + EZ * .018)).normalized() * .004 + EZ * .003, p - F * .011] for p in yol]
            y.loft(hs, "taban", A["renk"], yol[0] - EZ * .003, yol[-1] - EZ * .003)
        return
    # Bant: parmak arasından iki yana inen iki kol
    uc = c0 + F * .110 + EZ * .060
    for k in (1, -1):
        yol = [c0 + F * .122 + EZ * .045, uc, c0 + F * .086 + X * k * .024 + EZ * .062, c0 + F * .058 + X * k * .041 + EZ * .049, c0 + F * .036 + X * k * .046 + EZ * .018]
        hs = []
        for i, p in enumerate(yol):
            T = (yol[min(i + 1, 4)] - yol[max(i - 1, 0)]).normalized()
            B = T.cross(EZ if abs(T.z) < .9 else F).normalized(); C = B.cross(T)
            hs.append(cember(p, B, C, .0080, .0060, 3))
        y.loft(hs, "taban", A["renk"], yol[0] - EZ * .002, yol[-1] - EZ * .002)


# ================================================================ ELDE TAŞINAN
def el_cantasi(y, K, renk=(9, 10), kulp=(11, 4), taraf="L"):
    """Elden sarkan çanta. T pozunda el yana uzanır; kol inince çanta aşağı bakar."""
    s = -1 if taraf == "L" else 1
    ad = "esya_" + taraf
    x0, z0 = O["bilekX"] + .085, O["kolZ"] - .006
    hs = [[Vector((s * (x0 + x), sy * d * w, z0 + sz * e * w)) for sy, sz in ((1, 1), (1, -1), (-1, -1), (-1, 1))] for x, d, e, w in ((.095, .060, .020, .8), (.110, .072, .030, 1), (.200, .090, .040, 1), (.215, .086, .036, .92))]
    y.loft(hs, ad, renk, (s * (x0 + .092), 0, z0), (s * (x0 + .217), 0, z0))
    for sy in (1, -1):
        yol = [Vector((s * (x0 + x), sy * d, z0)) for x, d in ((.108, .046), (.050, .036), (.012, .020), (-.002, 0))]
        y.loft([cember(p, EY, EZ, .006, .006, 4) for p in yol], ad, kulp, yol[0] + EX * s * .004, yol[-1] - EY * sy * .004)


# ================================================================ KİŞİYİ GİYDİR
def giydir(y, K):
    """Önce giysi (ust, alt, ayak), sonra kişiye özel parçalar: K['parca'] = [(işlev, {ayar}), ...]."""
    if K.get("ust") is not False: ust_giysi(y, K)
    alt_giysi(y, K); ayakkabi(y, K)
    for p in K.get("parca", []):
        f, ayar = p if isinstance(p, tuple) else (p, {})
        f(y, K, **ayar)
