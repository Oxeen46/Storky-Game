# Storky · Ağaç ve bitki kiti (Faz 5). Plandaki ağaç türleri (Yerlesim_Uretilen.json "agaclar"):
# yaprak, cam, zeytin, meyve, bahceK, bahceV, selvi, cali, palmiye, buyuk; ayrıca küçük süs bitkileri.
# Biçim (MODEL_STANDARDI bölüm 2): yapraklı ağaç fasetli top kümesi, çam üst üste koniler; düz gölge.
# Boy (bölüm 3): küçük 4–6, orta 7–10, büyük 11–14 m. Çarpışma (bölüm 10): yalnızca gövde.
#
# Arka planda:
#   blender -b --factory-startup -P AgacKiti.py -- <cikti_kok> [ad_filtresi]

import sys, os, math, random
KOK = r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game"
exec(open(os.path.join(KOK, "Kaynak", "Blender", "YapiKiti.py"), encoding="utf-8").read())
from mathutils import Vector

TARIH = "2026-12-11"

# ---------------------------------------------------------------- Ton setleri (koyu, orta, açık)
YAPRAK = [("D1.0", "D1.1", "D1.2"), ("D1.1", "D1.2", "D1.3"), ("D1.2", "D1.3", "D1.4"), ("D1.3", "D1.4", "D1.5")]
ZEYTIN = ("D1.6", "D1.7", "D1.9")
CAM = [("D2.0", "D2.1", "D2.2"), ("D2.1", "D2.2", "D2.3"), ("D2.2", "D2.3", "D2.4")]
PALMIYE = ("D2.6", "D2.7", "D2.8")
KURU = ("D1.14", "D1.15", "D5.8")
KAKTUS = ("D1.11", "D1.12", "D1.13")
GOVDE, GOVDE_K, GOVDE_A = "D3.1", "D3.0", "D3.2"
GOVDE_GRI = "D3.7"


# ---------------------------------------------------------------- Yardımcılar
def dal(m, p0, p1, r0, r1, hucre, kenar=6):
    """p0'dan p1'e daralan gövde/dal parçası."""
    p0, p1 = Vector(p0), Vector(p1)
    d = p1 - p0
    yuz = m.silindir((0, 0, 0), r0, d.length, hucre, kenar=kenar, ust_yaricap=r1, kapak=False)
    vs = list({v for f in yuz for v in f.verts})
    for v in vs:
        v.co.z += d.length / 2
    q = Vector((0, 0, 1)).rotation_difference(d.normalized())
    for v in vs:
        v.co = q @ v.co + p0
    return yuz


def tonla(yuzler, ton, esik=(-0.25, 0.45)):
    """Yüz normaline göre koyu/orta/açık hücre: alt koyu, üst açık (fasetli ışık)."""
    for f in yuzler:
        f.normal_update()
        n = f.normal.z
        m_ = ton[0] if n < esik[0] else (ton[2] if n > esik[1] else ton[1])
        MODEL._boya([f], m_)


def top(m, c, r, ton, olcek=(1, 1, 1), bolum=1, oynat=0.12, rnd=None):
    rnd = rnd or random
    yuz = m.kure(tuple(c), r, ton[1], bolum=bolum, olcek=olcek)
    vs = list({v for f in yuz for v in f.verts})
    for v in vs:
        k = 1 + rnd.uniform(-oynat, oynat)
        v.co = Vector(c) + (v.co - Vector(c)) * k
    tonla(yuz, ton)
    return yuz


def govde_carp(m, h, r):
    m.carpisma_kutu((0, 0, h / 2), (r * 2.2, r * 2.2, h))


# ================================================================ Yapraklı
def yaprakli(m, tohum, boy, gen, govde_h, ton, kume=5, r_ana=None, olcek_z=0.85, govde_r=0.32, dal_sayi=2):
    rnd = random.Random(tohum)
    tepe = Vector((0, 0, govde_h))
    dal(m, (0, 0, -0.3), tepe, govde_r, govde_r * 0.7, GOVDE)
    ana = r_ana or gen * 0.38
    merkez = Vector((0, 0, govde_h + ana * 0.8))
    for i in range(dal_sayi):
        a = rnd.uniform(0, 2 * math.pi)
        uc = merkez + Vector((math.cos(a) * gen * 0.22, math.sin(a) * gen * 0.22, rnd.uniform(-0.3, 0.5)))
        dal(m, tepe + Vector((0, 0, -0.4)), uc, govde_r * 0.55, govde_r * 0.3, GOVDE, kenar=5)
    top(m, merkez, ana, ton, olcek=(1, 1, olcek_z), bolum=2, oynat=0.08, rnd=rnd)
    for i in range(kume - 1):
        a = 2 * math.pi * i / (kume - 1) + rnd.uniform(-0.4, 0.4)
        rr = ana * rnd.uniform(0.5, 0.7)
        c = merkez + Vector((math.cos(a) * ana * 0.75, math.sin(a) * ana * 0.75,
                             rnd.uniform(-0.35, 0.45) * ana))
        top(m, c, rr, ton, olcek=(1, 1, olcek_z), bolum=1, oynat=0.12, rnd=rnd)
    govde_carp(m, govde_h + 0.5, govde_r)


# ================================================================ Çam ve selvi
def cam(m, tohum, boy, kat=4, gen=4.2, ton=CAM[0]):
    rnd = random.Random(tohum)
    govde_h = boy * 0.18
    dal(m, (0, 0, -0.3), (0, 0, boy * 0.55), 0.3, 0.18, GOVDE_K)
    z = govde_h
    yuk = (boy - govde_h) / kat * 1.45
    for i in range(kat):
        r = gen / 2 * (1 - i / (kat + 0.6)) * rnd.uniform(0.95, 1.05)
        yuz = m.silindir((0, 0, z + yuk / 2), r, yuk, ton[1], kenar=8, ust_yaricap=0.05, kapak=True)
        vs = list({v for f in yuz for v in f.verts})
        for v in vs:
            if v.co.z < z + 0.1:
                v.co.x *= rnd.uniform(0.92, 1.08)
                v.co.y *= rnd.uniform(0.92, 1.08)
        tonla(yuz, ton, esik=(-0.5, 0.75))
        z += yuk * 0.62
    govde_carp(m, govde_h + 1, 0.3)


def fistik_cami(m, tohum, boy, gen, ton=CAM[1]):
    """Fıstık (şemsiye) çamı: çıplak, hafif eğri gövde; tepede yassı geniş taç."""
    rnd = random.Random(tohum)
    p = Vector((0, 0, -0.3))
    yon = Vector((rnd.uniform(-0.15, 0.15), rnd.uniform(-0.15, 0.15), 1)).normalized()
    h = boy * 0.72
    q = p + yon * h * 0.55
    dal(m, p, q, 0.38, 0.3, GOVDE_K)
    q2 = q + (yon + Vector((rnd.uniform(-0.2, 0.2), rnd.uniform(-0.2, 0.2), 0))).normalized() * h * 0.45
    dal(m, q, q2, 0.3, 0.2, GOVDE_K)
    for k in range(3):
        a = k * 2.1 + rnd.uniform(0, 0.5)
        uc = q2 + Vector((math.cos(a) * gen * 0.25, math.sin(a) * gen * 0.25, 0.6))
        dal(m, q2, uc, 0.16, 0.08, GOVDE_K, kenar=5)
    c = q2 + Vector((0, 0, 1.0))
    top(m, c, gen * 0.5, ton, olcek=(1, 1, 0.33), bolum=2, oynat=0.06, rnd=rnd)
    for k in range(4):
        a = k * math.pi / 2 + rnd.uniform(-0.3, 0.3)
        top(m, c + Vector((math.cos(a) * gen * 0.3, math.sin(a) * gen * 0.3, rnd.uniform(-0.2, 0.4))),
            gen * 0.26, ton, olcek=(1, 1, 0.45), rnd=rnd)
    m.carpisma_kutu((q2.x / 2, q2.y / 2, (q2.z - 0.3) / 2), (0.8 + abs(q2.x), 0.8 + abs(q2.y), q2.z + 0.3))


def selvi(m, tohum, boy, gen=2.2, ton=CAM[0]):
    rnd = random.Random(tohum)
    dal(m, (0, 0, -0.3), (0, 0, 1.2), 0.22, 0.18, GOVDE_K)
    yuz = m.kure((0, 0, boy * 0.5 + 0.4), 1.0, ton[1], bolum=2, olcek=(gen / 2, gen / 2, boy * 0.5))
    vs = list({v for f in yuz for v in f.verts})
    for v in vs:
        t = (v.co.z - 0.4) / boy
        # üst sivri, alt dolgun
        k = (1.0 - max(0.0, t - 0.55) * 1.4) * rnd.uniform(0.92, 1.06)
        v.co.x *= k
        v.co.y *= k
        if t > 0.97:
            v.co.z += boy * 0.04
    tonla(yuz, ton)
    govde_carp(m, 1.5, 0.22)


# ================================================================ Zeytin
def zeytin(m, tohum, boy=5.0, gen=5.5):
    rnd = random.Random(tohum)
    # boğumlu, ikiye ayrılan gövde
    a = rnd.uniform(0, 2 * math.pi)
    p1 = Vector((math.cos(a) * 0.3, math.sin(a) * 0.3, 1.3))
    dal(m, (0, 0, -0.3), p1, 0.45, 0.32, GOVDE_GRI)
    uclar = []
    for k in range(3):
        b = a + k * 2.1 + rnd.uniform(-0.3, 0.3)
        uc = p1 + Vector((math.cos(b) * gen * 0.25, math.sin(b) * gen * 0.25, boy * 0.35))
        dal(m, p1, uc, 0.24, 0.12, GOVDE_GRI, kenar=5)
        uclar.append(uc)
    for uc in uclar:
        top(m, uc + Vector((0, 0, 0.6)), gen * 0.26, ZEYTIN, olcek=(1, 1, 0.62), rnd=rnd)
    top(m, Vector((p1.x, p1.y, boy * 0.72)), gen * 0.3, ZEYTIN, olcek=(1, 1, 0.6), rnd=rnd)
    govde_carp(m, 1.8, 0.45)


# ================================================================ Meyve ve bahçe
def meyveli(m, tohum, boy, gen, ton, meyve, adet=9, cicek=False):
    rnd = random.Random(tohum)
    govde_h = boy * 0.35
    yaprakli(m, tohum, boy, gen, govde_h, ton, kume=4, r_ana=gen * 0.36, olcek_z=0.8, govde_r=0.2, dal_sayi=2)
    if not meyve:
        return
    merkez = Vector((0, 0, govde_h + gen * 0.36 * 0.8))
    for i in range(adet):
        a = rnd.uniform(0, 2 * math.pi)
        e = rnd.uniform(-0.5, 0.7)
        r = gen * 0.42
        p = merkez + Vector((math.cos(a) * r * math.cos(e), math.sin(a) * r * math.cos(e), math.sin(e) * r * 0.8))
        s = 0.42 if cicek else 0.3
        m.kutu(tuple(p), (s, s, s), meyve, don_z=rnd.uniform(0, 1.5))


def incir(m, tohum):
    yaprakli(m, tohum, 4.5, 5.0, 1.4, YAPRAK[0], kume=5, r_ana=1.7, olcek_z=0.75, govde_r=0.2, dal_sayi=3)


def begonvil(m, tohum):
    """Begonvil çalısı: yeşil öbek üstünde begonvil rengi çiçek topları."""
    rnd = random.Random(tohum)
    for k in range(4):
        a = k * math.pi / 2 + rnd.uniform(-0.3, 0.3)
        top(m, Vector((math.cos(a) * 0.9, math.sin(a) * 0.9, 1.0)), 0.9, YAPRAK[1], olcek=(1, 1, 0.9), rnd=rnd)
    for k in range(6):
        a = rnd.uniform(0, 2 * math.pi)
        c = Vector((math.cos(a) * 1.1, math.sin(a) * 1.1, rnd.uniform(1.0, 2.1)))
        top(m, c, 0.5, ("D12.9", "D12.8", "D12.3"), rnd=rnd)
    m.carpisma_kutu((0, 0, 0.9), (2.8, 2.8, 1.8))


def ayicegi(m, tohum):
    rnd = random.Random(tohum)
    for k in range(4):
        x, y = rnd.uniform(-0.6, 0.6), rnd.uniform(-0.6, 0.6)
        h = rnd.uniform(1.4, 2.0)
        dal(m, (x, y, 0), (x, y, h), 0.05, 0.04, "D1.2", kenar=4)
        m.silindir((x, y + 0.05, h), 0.32, 0.08, "D12.0", kenar=8, don_x=math.pi / 2 - 0.3)
        m.silindir((x, y + 0.1, h), 0.14, 0.08, "D12.14", kenar=6, don_x=math.pi / 2 - 0.3)
        m.kutu((x + 0.12, y, h * 0.5), (0.25, 0.04, 0.14), "D1.3", don_z=rnd.uniform(0, 3))


def yuvarlak_cali(m, tohum, gen=2.0, ton=YAPRAK[1], carp=True):
    rnd = random.Random(tohum)
    top(m, Vector((0, 0, gen * 0.35)), gen * 0.5, ton, olcek=(1, 1, 0.75), bolum=2, oynat=0.07, rnd=rnd)
    for k in range(3):
        a = k * 2.1 + rnd.uniform(-0.3, 0.3)
        top(m, Vector((math.cos(a) * gen * 0.35, math.sin(a) * gen * 0.35, gen * 0.25)), gen * 0.3, ton,
            olcek=(1, 1, 0.8), rnd=rnd)
    if carp:
        m.carpisma_kutu((0, 0, gen * 0.35), (gen, gen, gen * 0.7))


# ================================================================ Kanyon bitkileri
def kuru_cali(m, tohum, gen=2.0):
    rnd = random.Random(tohum)
    for k in range(6):
        a = rnd.uniform(0, 2 * math.pi)
        uc = Vector((math.cos(a) * gen * 0.45, math.sin(a) * gen * 0.45, rnd.uniform(0.6, 1.2)))
        dal(m, (0, 0, 0), uc, 0.06, 0.02, GOVDE_GRI, kenar=4)
    for k in range(3):
        a = k * 2.1 + rnd.uniform(-0.4, 0.4)
        top(m, Vector((math.cos(a) * gen * 0.25, math.sin(a) * gen * 0.25, 0.75)), gen * 0.3, KURU,
            olcek=(1, 1, 0.6), oynat=0.2, rnd=rnd)


def kaktus(m, tohum):
    """Frenk inciri: yassı kürek parçaları üst üste, birkaç pembe meyve."""
    rnd = random.Random(tohum)
    def kurek(c, r, aci, egim):
        yuz = m.kure(tuple(c), r, KAKTUS[1], bolum=1, olcek=(1, 0.28, 1.25))
        vs = list({v for f in yuz for v in f.verts})
        from mathutils import Matrix
        R = Matrix.Rotation(aci, 3, "Z") @ Matrix.Rotation(egim, 3, "Y")
        for v in vs:
            v.co = Vector(c) + R @ (v.co - Vector(c))
        tonla(yuz, KAKTUS, esik=(-0.3, 0.6))
    kurek((0, 0, 0.6), 0.5, 0.0, 0.0)
    for k in range(3):
        a = k * 2.1 + rnd.uniform(-0.3, 0.3)
        c = (math.cos(a) * 0.45, math.sin(a) * 0.45, 1.3 + rnd.uniform(0, 0.25))
        kurek(c, 0.4, a + math.pi / 2, rnd.uniform(-0.5, 0.5))
        m.kutu((c[0], c[1], c[2] + 0.55), (0.14, 0.14, 0.16), "D12.3")
    m.carpisma_kutu((0, 0, 0.9), (1.6, 1.6, 1.8))


def agav(m, tohum):
    rnd = random.Random(tohum)
    bm = m.bm
    for k in range(11):
        a = 2 * math.pi * k / 11 + rnd.uniform(-0.15, 0.15)
        d = Vector((math.cos(a), math.sin(a), 0))
        yan = Vector((-d.y, d.x, 0)) * 0.16
        L = rnd.uniform(1.0, 1.5)
        dik = rnd.uniform(0.6, 1.2)
        uc = d * L * 0.7 + Vector((0, 0, dik))
        m.ince_levha([yan, uc, -yan], KAKTUS[2] if k % 2 else KAKTUS[1], KAKTUS[0], kalinlik=0.06)


# ================================================================ Palmiye
def palmiye(m, tohum, boy=9.0, egim=0.12, yaprak=8):
    rnd = random.Random(tohum)
    p = Vector((0, 0, -0.3))
    a = rnd.uniform(0, 2 * math.pi)
    yon = Vector((math.cos(a) * egim, math.sin(a) * egim, 1)).normalized()
    n = 6
    for i in range(n):
        h = boy / n
        q = p + yon * h
        dal(m, p, q, 0.36 - i * 0.03, 0.33 - i * 0.03, "D3.3" if i % 2 else "D3.4")
        p = q
        yon = (yon + Vector((math.cos(a), math.sin(a), 0)) * 0.05).normalized()
    tepe = p
    bm = m.bm
    for k in range(yaprak):
        b = 2 * math.pi * k / yaprak + rnd.uniform(-0.2, 0.2)
        d = Vector((math.cos(b), math.sin(b), 0))
        L = rnd.uniform(3.2, 4.2)
        pts = [tepe, tepe + d * L * 0.5 + Vector((0, 0, 0.6)), tepe + d * L + Vector((0, 0, -rnd.uniform(0.6, 1.4)))]
        yan = Vector((-d.y, d.x, 0)) * 0.5
        renk = PALMIYE[2] if k % 2 else PALMIYE[1]
        m.ince_levha([pts[0], pts[1] + yan, pts[1] - yan], renk, PALMIYE[0], kalinlik=0.05)
        m.ince_levha([pts[1] + yan, pts[2], pts[1] - yan], renk, PALMIYE[0], kalinlik=0.05)
    for k in range(3):
        b = k * 2.1
        m.kure(tuple(tepe + Vector((0.35 * math.cos(b), 0.35 * math.sin(b), -0.35))), 0.25, "D3.1", bolum=1)
    m.carpisma_kutu((tepe.x / 2, tepe.y / 2, boy / 2), (0.8 + abs(tepe.x), 0.8 + abs(tepe.y), boy))


# ================================================================ Büyük (simge) ağaç
def buyuk_agac(m, tohum, boy=13.5, gen=14.0, ton=YAPRAK[0]):
    rnd = random.Random(tohum)
    govde_h = 4.5
    dal(m, (0, 0, -0.5), (0, 0, govde_h), 0.9, 0.7, GOVDE)
    # kök çıkıntıları
    for k in range(5):
        a = 2 * math.pi * k / 5 + rnd.uniform(-0.2, 0.2)
        dal(m, (math.cos(a) * 1.4, math.sin(a) * 1.4, -0.2), (math.cos(a) * 0.4, math.sin(a) * 0.4, 1.4), 0.35, 0.3,
            GOVDE, kenar=5)
    uclar = []
    for k in range(4):
        a = k * math.pi / 2 + rnd.uniform(-0.3, 0.3)
        uc = Vector((math.cos(a) * gen * 0.28, math.sin(a) * gen * 0.28, govde_h + rnd.uniform(2.5, 4.0)))
        dal(m, (0, 0, govde_h - 0.5), uc, 0.55, 0.3, GOVDE)
        uclar.append(uc)
    top(m, Vector((0, 0, boy - gen * 0.22)), gen * 0.3, ton, olcek=(1, 1, 0.7), bolum=2, oynat=0.06, rnd=rnd)
    for uc in uclar:
        top(m, uc + Vector((0, 0, 1.2)), gen * 0.24, ton, olcek=(1, 1, 0.72), bolum=2, oynat=0.07, rnd=rnd)
    for k in range(4):
        a = k * math.pi / 2 + math.pi / 4 + rnd.uniform(-0.2, 0.2)
        top(m, Vector((math.cos(a) * gen * 0.32, math.sin(a) * gen * 0.32, govde_h + 2.2)), gen * 0.17, ton,
            olcek=(1, 1, 0.75), rnd=rnd)
    govde_carp(m, govde_h + 1, 0.9)
    for uc in uclar:  # kalın dallara konulabilir
        m.carpisma_kutu(tuple((Vector((0, 0, govde_h - 0.5)) + uc) / 2), (1.0, 1.0, 1.0))


# ================================================================ Süs bitkileri
def cimen_obek(m, tohum, n=9, h=0.6, ton=("D0.1", "D0.3", "D0.4")):
    rnd = random.Random(tohum)
    bm = m.bm
    for k in range(n):
        a = rnd.uniform(0, 2 * math.pi)
        r = rnd.uniform(0, 0.3)
        b = Vector((math.cos(a) * r, math.sin(a) * r, 0))
        d = Vector((math.cos(a), math.sin(a), 0))
        yan = Vector((-d.y, d.x, 0)) * 0.06
        uc = b + d * rnd.uniform(0.1, 0.3) + Vector((0, 0, h * rnd.uniform(0.7, 1.2)))
        m.ince_levha([b + yan, uc, b - yan], ton[k % 3], ton[0], kalinlik=0.03)


def cicek_obek(m, tohum, renk, n=7):
    rnd = random.Random(tohum)
    top(m, Vector((0, 0, 0.18)), 0.42, YAPRAK[2], olcek=(1, 1, 0.55), rnd=rnd)
    for k in range(n):
        a = rnd.uniform(0, 2 * math.pi)
        r = rnd.uniform(0.1, 0.4)
        m.kutu((math.cos(a) * r, math.sin(a) * r, 0.36 + rnd.uniform(0, 0.12)), (0.14, 0.14, 0.1), renk,
               don_z=rnd.uniform(0, 1.5))


def lavanta(m, tohum, adet=5):
    rnd = random.Random(tohum)
    for i in range(adet):
        x = -1.6 + i * 0.8
        top(m, Vector((x, 0, 0.3)), 0.4, ("D1.6", "D1.7", "D1.8"), olcek=(1, 1, 0.7), rnd=rnd)
        for k in range(5):
            a = rnd.uniform(0, 2 * math.pi)
            m.kutu((x + math.cos(a) * 0.25, math.sin(a) * 0.25, 0.68), (0.08, 0.08, 0.26), "D12.7")


def kamis(m, tohum, n=12):
    rnd = random.Random(tohum)
    for k in range(n):
        x, y = rnd.uniform(-0.8, 0.8), rnd.uniform(-0.8, 0.8)
        h = rnd.uniform(1.2, 2.0)
        dal(m, (x, y, -0.1), (x + rnd.uniform(-0.15, 0.15), y + rnd.uniform(-0.15, 0.15), h), 0.04, 0.03, "D5.8", kenar=3)
        if k % 3 == 0:
            m.silindir((x, y, h + 0.15), 0.06, 0.3, "D3.0", kenar=5)


def nilufer(m, tohum):
    rnd = random.Random(tohum)
    for k in range(3):
        a = k * 2.1 + rnd.uniform(0, 0.5)
        c = (math.cos(a) * 0.55, math.sin(a) * 0.55, 0.02)
        m.silindir(c, rnd.uniform(0.35, 0.5), 0.04, "D1.3", kenar=8, kapak=True)
    m.silindir((0, 0, 0.12), 0.18, 0.18, "D12.12", kenar=6, ust_yaricap=0.24)
    m.silindir((0, 0, 0.22), 0.07, 0.06, "D12.0", kenar=5)


# ---------------------------------------------------------------- Liste
B = {
    # yapraklı (orta 7–10, büyük 11–13)
    "Yaprak01": lambda m: yaprakli(m, 1, 8, 6.5, 2.6, YAPRAK[1], kume=5),
    "Yaprak02": lambda m: yaprakli(m, 2, 9, 5.0, 3.0, YAPRAK[2], kume=4, olcek_z=1.25),
    "Yaprak03": lambda m: yaprakli(m, 3, 11.5, 9.0, 3.4, YAPRAK[0], kume=6, govde_r=0.45, dal_sayi=3),
    "Yaprak04": lambda m: yaprakli(m, 4, 5.5, 4.0, 1.8, YAPRAK[3], kume=4, govde_r=0.2),
    # çam (orta–büyük) ve fıstık çamı
    "Cam01": lambda m: cam(m, 5, 9, kat=4, gen=4.2, ton=CAM[0]),
    "Cam02": lambda m: cam(m, 6, 11.5, kat=5, gen=4.8, ton=CAM[1]),
    "Cam03": lambda m: cam(m, 7, 7, kat=3, gen=3.6, ton=CAM[2]),
    "FistikCami01": lambda m: fistik_cami(m, 8, 10, 8.0, CAM[1]),
    "FistikCami02": lambda m: fistik_cami(m, 9, 8, 6.5, CAM[0]),
    # selvi (büyük)
    "Selvi01": lambda m: selvi(m, 10, 11, 2.2, CAM[0]),
    "Selvi02": lambda m: selvi(m, 11, 13, 2.5, CAM[1]),
    "Selvi03": lambda m: selvi(m, 12, 8.5, 1.9, CAM[0]),
    # zeytin (küçük)
    "Zeytin01": lambda m: zeytin(m, 13, 5.0, 5.5),
    "Zeytin02": lambda m: zeytin(m, 14, 4.5, 4.8),
    "Zeytin03": lambda m: zeytin(m, 15, 5.5, 6.0),
    # meyve (küçük)
    "Elma01": lambda m: meyveli(m, 16, 5, 4.2, YAPRAK[1], "D15.1"),
    "Portakal01": lambda m: meyveli(m, 17, 4.5, 3.8, YAPRAK[0], "D15.3"),
    "Limon01": lambda m: meyveli(m, 18, 4.5, 3.8, YAPRAK[2], "D15.4"),
    "Kiraz01": lambda m: meyveli(m, 19, 5, 4.4, ("D12.12", "D12.3", "D12.12"), "D12.5", adet=10, cicek=True),
    # bahçe (Featherby küçük, Villamar)
    "KucukAgac01": lambda m: yaprakli(m, 20, 3.8, 2.8, 1.3, YAPRAK[2], kume=3, govde_r=0.14),
    "Aycicegi01": lambda m: ayicegi(m, 21),
    "BahceCali01": lambda m: yuvarlak_cali(m, 22, 1.6, YAPRAK[1]),
    "Incir01": lambda m: incir(m, 23),
    "Begonvil01": lambda m: begonvil(m, 24),
    "Nar01": lambda m: meyveli(m, 25, 4, 3.4, YAPRAK[0], "D15.0", adet=7),
    # kanyon
    "KuruCali01": lambda m: kuru_cali(m, 26, 2.0),
    "KuruCali02": lambda m: kuru_cali(m, 27, 1.4),
    "Kaktus01": lambda m: kaktus(m, 28),
    "Agav01": lambda m: agav(m, 29),
    # palmiye
    "Palmiye01": lambda m: palmiye(m, 30, 9, 0.12, 8),
    "Palmiye02": lambda m: palmiye(m, 31, 7, 0.22, 7),
    "Palmiye03": lambda m: palmiye(m, 32, 11, 0.06, 9),
    # büyük simge ağaç
    "BuyukAgac01": lambda m: buyuk_agac(m, 33, 13.5, 14.0, YAPRAK[0]),
    "BuyukAgac02": lambda m: buyuk_agac(m, 34, 12.5, 12.0, YAPRAK[1]),
    # süs bitkileri
    "Cali01": lambda m: yuvarlak_cali(m, 35, 2.2, YAPRAK[0]),
    "Cali02": lambda m: yuvarlak_cali(m, 36, 1.3, YAPRAK[2], carp=False),
    "CimenObek01": lambda m: cimen_obek(m, 37),
    "CimenObek02": lambda m: cimen_obek(m, 38, n=12, h=0.9, ton=("D0.0", "D0.2", "D0.3")),
    "CicekObekKirmizi01": lambda m: cicek_obek(m, 39, "D12.2"),
    "CicekObekSari01": lambda m: cicek_obek(m, 40, "D12.0"),
    "CicekObekMor01": lambda m: cicek_obek(m, 41, "D12.4"),
    "CicekObekBeyaz01": lambda m: cicek_obek(m, 42, "D12.5"),
    "Lavanta01": lambda m: lavanta(m, 43),
    "Kamis01": lambda m: kamis(m, 44),
    "Nilufer01": lambda m: nilufer(m, 45),
}


def uret_hepsi(cikti_kok, filtre=""):
    global MODEL
    say = 0
    for ad, f in B.items():
        if filtre and not ad.startswith(filtre):
            continue
        MODEL = Model(ad, palet="dunya")
        f(MODEL)
        MODEL.bitir(os.path.join(cikti_kok, ad), TARIH)
        say += 1
    print("BITTI", say)


if __name__ == "__main__":
    arg = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    uret_hepsi(arg[0] if arg else r"C:\Users\SafaMaras\Documents\Others\Storky-Others\Varliklar",
               arg[1] if len(arg) > 1 else "")
