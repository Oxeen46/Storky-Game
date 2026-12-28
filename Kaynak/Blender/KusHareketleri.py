# Storky · Kuş hareketleri (üç gövde ayrı ayrı: KusKucuk, KusOrta, KusSu)
#
# Blender'da arka planda, Kaynak/Blender klasöründen:
#   blender -b --factory-startup --python KusHareketleri.py -- <çıktı klasörü> [Kucuk,Orta,Su]
# Her klip bir işlevdir: kare → duruş. 30 kare/sn, yerinde, döngünün başı ve sonu aynı. Duruş dünya eksenleriyle yazılır:
#   x: burun yukarı (+), y: sağa yatma (+), z: sola dönme (+). Sağ kanat ve bacak için yazılan, sola aynalanır.
# Bacaklar iki parçalı çözümle yere basar; gövde eğilince ayak kaymaz. Göz ve gaga oyunda kodla oynar (Koylu).

import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, math
from mathutils import Vector, Matrix, Quaternion
import InsanUret as U
import KusUret as K
from KusUret import R, yumusak, EX, EY, EZ

BIRIM = Matrix.Identity(3)
AYNA = Matrix.Diagonal((-1, 1, 1))

# Yürüyüş: kare döngü uzunluğu, adim yerdeyken geri kayan yol (m), durus yerde geçen oran, kaldir ayak yüksekliği, cokme kalça inişi
YURU = {
    "Kucuk": dict(kare=12, adim=.150, durus=.54, kaldir=.040, cokme=.018, sekme=.012),
    "Orta": dict(kare=16, adim=.215, durus=.56, kaldir=.055, cokme=.026, sekme=.012),
    "Su": dict(kare=18, adim=.200, durus=.58, kaldir=.046, cokme=.024, sekme=.010),
}


def klip_hizi(g):
    a = YURU[g]
    return a["adim"] / (a["durus"] * a["kare"] / 30)


# ---------------------------------------------------------------- Yardımcılar
def don(x=0, y=0, z=0):
    return Matrix.Rotation(R(z), 3, 'Z') @ Matrix.Rotation(R(y), 3, 'Y') @ Matrix.Rotation(R(x), 3, 'X')


def an(f, *k):
    """Anahtarlar arasında yumuşak geçen değer: (kare, değer)."""
    if f <= k[0][0]: return k[0][1]
    for (a, u), (b, v) in zip(k, k[1:]):
        if f <= b: return u + (v - u) * yumusak(a, b, f)
    return k[-1][1]


def tepe(f, a, b, c, d):
    """a'dan b'ye çıkar, c'ye kadar durur, d'de iner (0–1)."""
    return yumusak(a, b, f) * (1 - yumusak(c, d, f))


def dal(f, n, faz=0.0, kat=1):
    return math.sin(2 * math.pi * (kat * f / n + faz))


def cerceve(a, n):
    a = a.normalized(); n = (n - a * n.dot(a)).normalized()
    return Matrix((a, n, a.cross(n))).transposed()


class Durus:
    """Tek karenin duruşu. bagil: üst kemiğe göre dönüş; mutlak: dünyaya göre; kay: kalça kayması (m)."""

    def __init__(self, I):
        self.I, self.bagil, self.mutlak, self.kay = I, {}, {}, Vector()

    def don(self, kemik, x=0, y=0, z=0):
        self.bagil[kemik] = self.bagil.get(kemik, BIRIM) @ don(x, y, z)
        return self

    def govde(self, x=0, y=0, z=0, dx=0, dy=0, dz=0):
        """Gövdeyi kalçadan eğer; ayaklar yerinde kalır."""
        self.don("Kalca", x, y, z); self.kay += Vector((dx, dy, dz))
        return self

    def boyun(self, x=0, y=0, z=0):
        """Boyna ve başa dağıtılan dönüş."""
        self.don("Boyun1", x * .45, y * .3, z * .25); self.don("Boyun2", x * .55, y * .3, z * .25); self.don("Bas", 0, y * .4, z * .5)
        return self

    def bas(self, x=0, y=0, z=0): return self.don("Bas", x, y, z)

    def kanat(self, s, yon, dis, oran=1.0, uc=0, kivrim=0):
        """Katlı kanadı kol gibi uzatır. yon: ucun baktığı yön, dis: kanadın dış yüzünün baktığı yön (sağ kanada göre); oran 0 kapalı."""
        W = cerceve(Vector(yon), Vector(dis)) @ self.I.kanat0.transposed()
        q = Quaternion().slerp(W.to_quaternion(), oran).to_matrix()
        u = Matrix.Rotation(R(kivrim), 3, self.I.kanat0.col[2]) @ Matrix.Rotation(R(uc), 3, 'X')
        if s == "L": q, u = AYNA @ q @ AYNA, AYNA @ u @ AYNA
        self.bagil["Kanat_" + s] = q; self.bagil["KanatUc_" + s] = u
        return self

    def silk(self, a):
        """İki kanadı omuzdan hafifçe açar."""
        for s, k in (("R", 1), ("L", -1)): self.don("Kanat_" + s, 0, -a * k, 0)
        return self

    def bacak(self, s, x=0, incik=0, tarsus=0, parmak=0, yana=0):
        """Bacağı serbest bırakır (oturma, uçuş): kalçadan aşağı zincir dönüşleri."""
        k = 1 if s == "R" else -1
        for ad, m in (("Uyluk_", don(x, -yana * k)), ("Incik_", don(incik)), ("Tarsus_", don(tarsus)), ("Parmak_", don(parmak))): self.bagil[ad + s] = m
        self.mutlak.pop("Uyluk_" + s, None); self.serbest = getattr(self, "serbest", set()) | {s}
        return self

    def coz(self, ayak=None):
        """Kemiklerin yerel dönüşleri. ayak: {"R": (dy, dz, parmak eğimi)} adım; verilmezse ayak dinlenme yerinde."""
        I, W, sonuc = self.I, {}, {}
        ser = getattr(self, "serbest", set())
        WK = self.bagil.get("Kalca", BIRIM)
        for s in "RL":
            if s in ser: continue
            dy, dz, egim = (ayak or {}).get(s, (0, 0, 0))
            for ad, m in I.bacak_coz(s, WK, self.kay, dy, dz).items(): self.mutlak[ad] = m
            self.mutlak["Parmak_" + s] = don(egim)
        for ad, usta in I.sira:
            Wu = W.get(usta, BIRIM)
            W[ad] = self.mutlak[ad] if ad in self.mutlak else Wu @ self.bagil.get(ad, BIRIM)
            r = I.dinlenme[ad]
            sonuc[ad] = (r.transposed() @ Wu.transposed() @ W[ad] @ r).to_quaternion()
        return sonuc


class Iskelet:
    """Bir gövdenin klip iskeleti."""

    def __init__(self, g):
        self.g = g
        tur = {"Kucuk": "serce", "Orta": "serce", "Su": "marti"}[g]
        D = dict(govde=g, gaga="serce" if g == "Kucuk" else "guvercin" if g == "Orta" else "marti", kanat=dict(acik=tur))
        S = K.Sekil(g)
        y = K.Yapici(dict(sirt=(0, 0), karin=(0, 0), gaga=(0, 0), gagaAlt=(0, 0), cere=(0, 0), kanat=(0, 0), kanatAlt=(0, 0), ucTuy=(0, 0)))
        K.govde(y, S, D); K.gaga(y, S, D); K.acik_kanat(y, S, D); y.bm.free()
        liste = K.kemikler(S, D, hepsi=True)
        self.ia = K.iskelet_kur(liste)
        b = self.ia.data.bones
        self.sira = [(k.name, k.parent.name if k.parent else None) for k in b]
        self.dinlenme = {k.name: k.matrix_local.to_3x3() for k in b}
        self.yer = {k.name: k.head_local.copy() for k in b}
        G = S.G
        self.kanat0 = cerceve(Vector((0, G["kanatUc"][0] - G["kanat"][1][0], G["kanatUc"][1] - G["kanat"][1][1])), EX)
        self.olcu = G["bacak"][0][2]

    def bacak_coz(self, s, WK, kay, dy, dz):
        """Uyluk, incik ve tarsusun dünya dönüşleri: ayak bileği hedefe gider, eklem geriye bükülür."""
        P = self.yer
        kalca, uy, ek, to, ay = (P[a] for a in ("Kalca", "Uyluk_" + s, "Incik_" + s, "Tarsus_" + s, "Parmak_" + s))
        H = kalca + kay + WK @ (uy - kalca)
        A = ay + Vector((0, dy, dz))
        u0 = ek - uy
        egim = max(-32, min(32, math.degrees(math.atan2(A.y - H.y, H.z - A.z)) * .9))
        u1 = Matrix.Rotation(R(egim), 3, 'X') @ u0
        D = H + u1
        l1, l2 = (to - ek).length, (ay - to).length
        v = A - D
        m = min(v.length, (l1 + l2) * .9995)
        yon = v.normalized()
        a = (l1 * l1 - l2 * l2 + m * m) / (2 * m)
        h = math.sqrt(max(0, l1 * l1 - a * a))
        geri = (-EY - yon * (-EY).dot(yon)).normalized()
        J = D + yon * a + geri * h
        def w(a0, a1): return a0.rotation_difference(a1).to_matrix()
        return {"Uyluk_" + s: w(u0, u1), "Incik_" + s: w(to - ek, J - D), "Tarsus_" + s: w(ay - to, A - J)}


# ---------------------------------------------------------------- Duruşlar
EL_SALLA = ((.72, .22, .66), (-.10, -1, .15))
ACIK_EL = ((.62, .62, -.22), (.45, -.45, .75))
TEZGAH = ((.24, .92, -.22), (.80, -.20, .55))
YANA = ((.92, .10, -.10), (0, -.25, 1))
SARILMA = ((-.34, .88, -.12), (.86, .34, .30))


def nefes(p, f, n, k=1.0):
    p.don("Omurga", .9 * k * dal(f, n, 0, 2)); p.boyun(-.8 * k * dal(f, n, .08, 2))
    return p


# Kuş başı kesik kesik döner: hızlı dön, dur
def bakinma(p, f, n, tablo):
    """tablo: [(kare, z, x, y)]; her durakta 4 karede döner."""
    z = x = y = 0
    for i, (k, zz, xx, yy) in enumerate(tablo):
        u = yumusak(k, k + 4, f)
        z, x, y = z + (zz - z) * u, x + (xx - x) * u, y + (yy - y) * u
    u = yumusak(n - 6, n - 1, f)
    p.don("Boyun2", x * .4 * (1 - u), 0, z * .35 * (1 - u)); p.bas(x * .6 * (1 - u), y * (1 - u), z * .65 * (1 - u))
    return p


def bekleme(I, f, n):
    p = nefes(Durus(I), f, n)
    bakinma(p, f, n, [(16, 30, 0, 0), (44, -24, -6, 0), (70, -8, 4, 14), (98, 14, 0, -5)])
    p.silk(7 * tepe(f, 82, 85, 86, 90) + 5 * tepe(f, 90, 93, 94, 99))
    p.don("Kuyruk", 9 * tepe(f, 82, 86, 88, 96) + 1.5 * dal(f, n, 0, 2), 0, 7 * dal(f, n, 0, 6) * tepe(f, 82, 86, 96, 104))
    return p


def etrafa_bakma(I, f, n):
    p = nefes(Durus(I), f, n)
    bakinma(p, f, n, [(6, 46, 0, 0), (24, 30, 8, 10), (36, -44, 0, 0), (54, -30, -8, -10)])
    p.govde(z=an(f, (0, 0), (12, 5), (32, 5), (44, -5), (60, -5), (n, 0)))
    return p


def konusma_ustu(p, f, n):
    """96 karelik konuşma: başla vurgu, sırayla iki kanat."""
    p.bas(an(f, (0, 0), (8, -7), (14, 3), (22, -5), (30, 4), (44, -4), (52, 4), (60, -7), (70, 2), (82, -4), (n, 0)),
          an(f, (0, 0), (10, 6), (40, 6), (50, -6), (84, -6), (n, 0)), an(f, (0, 0), (12, 10), (40, 8), (48, -10), (82, -8), (n, 0)))
    p.boyun(an(f, (0, 0), (10, -4), (24, 2), (40, 0), (54, -4), (70, 2), (n, 0)))
    a, b = tepe(f, 8, 17, 32, 42), tepe(f, 50, 59, 74, 84)
    p.kanat("R", *ACIK_EL, oran=.82 * a, uc=16 * a * dal(f, 12), kivrim=-10 * a)
    p.kanat("L", *ACIK_EL, oran=.82 * b, uc=16 * b * dal(f, 12), kivrim=-10 * b)
    p.don("Kuyruk", 4 * dal(f, n, 0, 3))
    return p


def konusma(I, f, n):
    p = Durus(I).govde(x=an(f, (0, 0), (14, -4), (36, -3), (46, 1), (58, -4), (78, -3), (n, 0)))
    return konusma_ustu(p, f, n)


def selam(I, f, n):
    a = tepe(f, 0, 9, 50, 63)
    p = Durus(I).govde(x=3 * a, y=-3 * a)
    p.bas(5 * a, -9 * a, -6 * a); p.boyun(2 * a)
    p.kanat("R", *EL_SALLA, oran=a, uc=24 * a * dal(f - 9, 14), kivrim=-6 * a)
    p.kanat("L", *YANA, oran=.10 * a)
    p.don("Kuyruk", 6 * a, 0, 9 * a * dal(f, 14))
    return p


def gagalama(I, f, n):
    """Yere eğilir, üç kez gagalar, kalkıp bakınır."""
    e = tepe(f, 4, 20, 76, 92)
    g = sum(tepe(f, k, k + 3, k + 4, k + 8) for k in (24, 36, 48, 62))
    p = Durus(I).govde(x=-56 * e - 7 * g, dy=-.030 * e, dz=-.085 * e * I.olcu / .275)
    p.boyun((-74 - 12 * g) * e); p.bas((22 + 8 * g) * e, 0, 12 * tepe(f, 52, 55, 60, 63))
    p.don("Kuyruk", 20 * e - 6 * g)
    p.silk(4 * e)
    u = tepe(f, 94, 98, n - 7, n - 1)
    p.bas(3 * u, 6 * u, an(f, (94, 0), (98, 26), (106, 26), (110, -20), (n - 7, -20), (n - 1, 0)))
    return p


def saticilik(I, f, n):
    """Tezgâhtaki malı gösterir, iki kanadını açıp çağırır, öbür kanadıyla gösterir."""
    a, b, c = tepe(f, 2, 12, 36, 46), tepe(f, 46, 55, 66, 76), tepe(f, 78, 88, 108, 118)
    p = Durus(I).govde(x=-7 * a + 4 * b - 7 * c, z=5 * a - 5 * c)
    p.boyun(-6 * a + 6 * b - 6 * c)
    p.bas(-10 * tepe(f, 6, 12, 22, 27) + 5 * tepe(f, 24, 28, 38, 44) + 12 * b - 10 * tepe(f, 82, 88, 98, 103) + 5 * tepe(f, 100, 104, 110, 116), 0,
          -14 * tepe(f, 6, 12, 22, 27) + 14 * tepe(f, 82, 88, 98, 103) + 10 * dal(f, 20) * b)
    p.kanat("R", *TEZGAH, oran=max(a, 0) if a >= b else 0, uc=14 * a * dal(f, 11)) if a > .001 else p.kanat("R", *YANA, oran=.72 * b, uc=18 * b * dal(f, 10), kivrim=-14 * b)
    p.kanat("L", *TEZGAH, oran=c, uc=14 * c * dal(f, 11)) if c > .001 else p.kanat("L", *YANA, oran=.72 * b, uc=18 * b * dal(f, 10), kivrim=-14 * b)
    p.don("Kuyruk", 7 * b + 3 * dal(f, n, 0, 4))
    return p


# Oturma: gövde yerinde kalır (oturduğu yer karnının altıdır), bacaklar öne uzanıp dizden sarkar
def oturus(I, f, n, sallan=1.0):
    p = Durus(I).govde(x=9)
    for s, faz in (("R", 0), ("L", .5)):
        w = 9 * sallan * dal(f, n, faz, 2)
        p.bacak(s, x=66, incik=-34 + w * .5, tarsus=-28 + w, parmak=-8 - w * .4, yana=5)
    return p


def oturma(I, f, n):
    p = nefes(oturus(I, f, n), f, n)
    p.boyun(-6)
    bakinma(p, f, n, [(14, 34, 0, 0), (46, 10, -8, 8), (72, -36, 0, 0), (100, -14, 4, -6)])
    p.don("Kuyruk", 22)
    return p


def oturma_konusma(I, f, n):
    p = oturus(I, f, n, .4)
    p.boyun(-6); p.don("Kuyruk", 18)
    return konusma_ustu(p, f, n)


def yerde_oturma(I, f, n):
    """Yerde, bacaklar öne uzanık."""
    p = Durus(I).govde(x=12)
    for s, faz in (("R", 0), ("L", .4)):
        w = 10 * dal(f, n, faz, 3)
        p.bacak(s, x=74, incik=6, tarsus=4, parmak=-2 + w, yana=12)
    nefes(p, f, n); p.boyun(-8)
    bakinma(p, f, n, [(16, -30, 0, 0), (50, -6, -12, 6), (80, 32, 0, 0), (102, 12, 4, -8)])
    p.don("Kuyruk", 26)
    return p


def calgi(I, f, n):
    """Tuba: her vuruşta çöker, vuruşta bir ayağıyla tempo tutar; kanatlar tubaya sarılı."""
    v = abs(math.sin(math.pi * 4 * f / n))
    p = Durus(I).govde(x=4 - 3 * v, y=4 * dal(f, n, 0, 1), dz=-.010 * v * I.olcu / .198)
    p.boyun(-3 + 3 * v); p.bas(2 - 4 * v, 3 * dal(f, n, 0, 1))
    p.kanat("R", *SARILMA, oran=1, uc=8 * dal(f, n, 0, 4)); p.kanat("L", *SARILMA, oran=1, uc=-8 * dal(f, n, 0, 4))
    p.don("Kuyruk", 6 * v, 0, 8 * dal(f, n, 0, 2))
    p.ayak = {"R": (0, 0, 0), "L": (0, 0, 0)}
    p.ayak["R"] = (0, 0, 17 * abs(math.sin(math.pi * 2 * f / n + math.pi / 4)) ** 2)
    return p


def yurume(I, f, n):
    a = YURU[I.g]
    u = f / n
    ayak = {}
    for s, faz in (("R", 0), ("L", .5)):
        t = (u + faz) % 1
        if t < a["durus"]: ayak[s] = (a["adim"] / 2 - a["adim"] * t / a["durus"], 0, 0)
        else:
            q = (t - a["durus"]) / (1 - a["durus"])
            ayak[s] = (-a["adim"] / 2 + a["adim"] * yumusak(0, 1, q), a["kaldir"] * math.sin(math.pi * q), -46 * math.sin(math.pi * q) * (1 - q * .6))
    vur = math.cos(4 * math.pi * (u - a["durus"] * .5))       # +1 ayak altındayken
    p = Durus(I)
    if I.g == "Su":          # paytak: yana yata yata, kuyruk ters yana
        r = dal(f, n, .02)
        p.govde(x=-3, y=6.5 * r, z=-5 * r, dx=.012 * r, dz=-a["cokme"] + a["sekme"] * vur * .5)
        p.boyun(-2 + 1.5 * vur, -5 * r, 4 * r); p.bas(2, -4 * r); p.don("Kuyruk", 3, 0, 13 * r); p.silk(2.5 + 2 * vur)
    else:                    # güvercin yürüyüşü: baş öne atılır, sonra gövde ona yetişir
        t = (2 * u + .10) % 1
        ileri = yumusak(0, .30, t) * (1 - yumusak(.30, 1, t))
        g = 1.0 if I.g == "Orta" else .75
        p.govde(x=-6 * g, y=2.2 * dal(f, n, .02), dz=-a["cokme"] + a["sekme"] * vur * .5)
        p.don("Boyun1", (6 - 26 * ileri) * g); p.don("Boyun2", (2 - 10 * ileri) * g); p.bas((-2 + 36 * ileri) * g)
        p.don("Kuyruk", 3 + 4 * ileri); p.silk(1.5)
    p.ayak = ayak
    return p


# Uçuş: gövde yatay, boyun öne, bacaklar geride; kanat kökten uca gecikerek çırpar
def ucus_govdesi(I, x=0.0):
    e = -30 if I.g == "Su" else -36
    p = Durus(I).govde(x=e + x)
    p.don("Boyun1", -24); p.don("Boyun2", -14); p.bas(-e + 36 - x * .6)
    for s in "RL": p.bacak(s, x=-74, incik=6, tarsus=4, parmak=-50)
    p.don("Kuyruk", 26)
    return p


def acik(p, kok, orta, uc, ileri=0.0, burgu=0.0, uc_ileri=0.0):
    """Açık kanat: uç aşağı (+) dereceleri; ileri: ucu öne (+)."""
    for s in "RL":
        W = [don(burgu, kok, ileri), don(burgu, kok + orta, ileri * .6), don(burgu, kok + orta + uc, uc_ileri)]
        if s == "L": W = [AYNA @ m @ AYNA for m in W]
        for ad, m in zip(("UstKol_", "OnKol_", "El_"), W): p.mutlak[ad + s] = m
    return p


def kanat_cirpma(I, f, n):
    c = lambda faz: math.cos(2 * math.pi * (f / n - faz))      # +1 yukarıda
    p = ucus_govdesi(I, 3 * c(.25)); p.kay.z += .030 * c(.55) * I.olcu / .29
    g = 1.0 if I.g == "Su" else 1.25
    return acik(p, (-8 - 30 * c(0)) * g, (4 - 14 * c(.10)) * g, (4 - 16 * c(.18)) * g, 5 * c(.25), 8 * c(.75), -10 + 8 * c(.2))


def suzulme(I, f, n):
    s = dal(f, n)
    p = ucus_govdesi(I, 1.5 * s); p.kay.z += .008 * s
    return acik(p, -9 - 1.5 * s, 9, 5 + 2 * s, 2, 1.5 * s, -8)


KLIPLER = [("Bekleme", bekleme, 120), ("Yurume", yurume, None), ("Konusma", konusma, 96), ("Selam", selam, 64), ("EtrafaBakma", etrafa_bakma, 74), ("Gagalama", gagalama, 126),
           ("Saticilik", saticilik, 120), ("Oturma", oturma, 128), ("OturmaKonusma", oturma_konusma, 96), ("YerdeOturma", yerde_oturma, 128)]
OZEL = {"Kucuk": [("Calgi", calgi, 64), ("KanatCirpma", kanat_cirpma, 9), ("Suzulme", suzulme, 60)], "Orta": [("KanatCirpma", kanat_cirpma, 10), ("Suzulme", suzulme, 60)], "Su": [("KanatCirpma", kanat_cirpma, 17), ("Suzulme", suzulme, 72)]}


# ---------------------------------------------------------------- Yazım
def klip_yaz(I, ad, islev, n):
    act = bpy.data.actions.new(ad); act.use_fake_user = True
    ia = I.ia
    ia.animation_data_create(); ia.animation_data.action = act
    once = {}
    for f in range(n + 1):
        p = islev(I, f if f < n else 0, n) if ad not in ("Selam", "EtrafaBakma") else islev(I, f, n)
        q = p.coz(getattr(p, "ayak", None))
        for pb in ia.pose.bones:
            qq = q[pb.name]
            if pb.name in once and once[pb.name].dot(qq) < 0: qq = -qq
            once[pb.name] = qq
            pb.rotation_mode = 'QUATERNION'; pb.rotation_quaternion = qq
            pb.keyframe_insert("rotation_quaternion", frame=f, group=pb.name)
            if pb.name == "Kalca":
                pb.location = I.dinlenme["Kalca"].transposed() @ p.kay
                pb.keyframe_insert("location", frame=f, group=pb.name)
    act.frame_range = (0, n); act.use_frame_range = True
    return act


def kur(g):
    I = Iskelet(g)
    for ad, islev, n in KLIPLER + OZEL[g]: klip_yaz(I, ad, islev, n or YURU[g]["kare"])
    return I


def yaz(g, klasor):
    I = kur(g)
    I.ia.animation_data.action = None
    for pb in I.ia.pose.bones: pb.rotation_quaternion = Quaternion(); pb.location = (0, 0, 0)
    kok = bpy.data.objects.new("AnimKok", None); bpy.context.scene.collection.objects.link(kok)     # yollar "Iskelet/" ile başlasın
    for o in bpy.data.objects: o.select_set(o in (I.ia, kok))
    bpy.context.view_layer.objects.active = I.ia
    bpy.context.scene.render.fps = 30
    bpy.ops.export_scene.fbx(filepath=os.path.join(klasor, "Kus%s_Animasyonlar.fbx" % g), use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y',
                             bake_space_transform=True, add_leaf_bones=False, object_types={'ARMATURE', 'EMPTY'}, bake_anim=True, bake_anim_use_all_actions=True,
                             bake_anim_use_nla_strips=False, bake_anim_simplify_factor=.2)
    print("KLIP", g, "hiz %.3f" % klip_hizi(g), len(bpy.data.actions), "klip")


if __name__ == "__main__" and "--" in sys.argv:
    a = sys.argv[sys.argv.index("--") + 1:]
    for g in (a[1].split(",") if len(a) > 1 else YURU):
        U.temizle(); yaz(g, os.path.abspath(a[0]))
