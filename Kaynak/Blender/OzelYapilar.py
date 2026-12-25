# Storky · Plandaki özel yapılar (Faz 3, 4, 6): StorkWorks kompleksi, limanlar ve iskeleler,
# Villamar özel evleri, keşif adası parçaları. Ölçüler Kaynak/Dunya/Yerlesim.json "yapilar"dan.
# Fabrika dili masalsı (KARARLAR "Fabrika"): tuğla, bakır ve pirinç, borular, bacalar, renkli bantlar.
#
# Arka planda:
#   blender -b --factory-startup -P OzelYapilar.py -- <cikti_kok> [ad_filtresi]

import sys, os, math, random
KOK = r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game"
exec(open(os.path.join(KOK, "Kaynak", "Blender", "YapiKiti.py"), encoding="utf-8").read())
exec(open(os.path.join(KOK, "Kaynak", "Blender", "EvKiti.py"), encoding="utf-8").read())
_kus = {}
exec(open(os.path.join(KOK, "Kaynak", "Blender", "KusEvleri.py"), encoding="utf-8").read().split("if __name__")[0], _kus)
from mathutils import Vector, Matrix

TARIH = "2026-12-11"

# ---------------------------------------------------------------- Ortak hücreler
TUGLA, TUGLA_A = "D8.7", "D8.8"
SILME = "D7.4"
METAL, METAL_K = "D11.2", "D11.0"
BAKIR, PIRINC = "D11.7", "D11.10"
AHSAP, AHSAP_GRI, AHSAP_GRI_K = "D3.2", "D3.8", "D3.6"
TAS, KUMTASI, KUMTASI_K = "D6.3", "D6.8", "D6.6"
CAM = "D11.13"
BANT = ["D13.0", "D13.2", "D13.4", "D13.9", "D13.3", "D13.1"]


def vrenk(duvar, kepenk, kapi, cicek="D12.2", cati="D8.3"):
    return {"duvar": duvar, "cati": cati, "cerceve": "D7.5", "kepenk": kepenk, "kapi": kapi,
            "taban": "D6.3", "silme": "D7.4", "cicek": cicek, "ahsap": "D3.2"}


def dikdortgen_pencereler(m, cx, cy, W, D, satirlar, gen, yuk, cerceve, aralik=3.5, atla_on=(), kenarlar="+y-y+x-x",
                          kepenk=None):
    for yon, a, c in (("+y", (cx - W / 2, cy + D / 2), (cx + W / 2, cy + D / 2)),
                      ("-y", (cx + W / 2, cy - D / 2), (cx - W / 2, cy - D / 2)),
                      ("+x", (cx + W / 2, cy + D / 2), (cx + W / 2, cy - D / 2)),
                      ("-x", (cx - W / 2, cy - D / 2), (cx - W / 2, cy + D / 2))):
        if yon not in kenarlar:
            continue
        L = math.dist(a, c)
        n = max(1, int(L / aralik))
        for z in satirlar:
            for i in range(n):
                t = (i + 0.5) / n
                x = a[0] + (c[0] - a[0]) * t
                y = a[1] + (c[1] - a[1]) * t
                if yon == "+y" and z < 3 and any(abs(x - k) < 2.2 for k in atla_on):
                    continue
                hafif_pencere(m, (x, y, z), yon, gen, yuk, cerceve, kepenk=kepenk)


def cati(m, cx, cy, W, D, z, tur, hucre, egim=0.22, yon="x", sacak=0.5, alin=None):
    O = Olcu(1.0)
    O.taban, O.kat = 0.0, z
    b = Blok(cx - W / 2, cy - D / 2, cx + W / 2, cy + D / 2, 1, cati=tur, yon=yon, egim=egim)
    return cati_kur(m, b, O, hucre, alin or hucre, sacak)


def blok(m, cx, cy, W, D, H, duvar, taban=TAS, ust=False):
    m.kutu((cx, cy, -0.4), (W + 0.3, D + 0.3, 1.2), taban)
    m.kutu((cx, cy, H / 2 + 0.1), (W, D, H - 0.2), duvar, ust=ust)
    m.carpisma_kutu((cx, cy, (H - 1.0) / 2), (W, D, H + 1.0))


def baca(m, x, y, z0, h, r=0.9, govde=TUGLA, bant=None, kenar=8):
    m.silindir((x, y, z0 + h / 2), r, h, govde, kenar=kenar, kapak=False)
    m.silindir((x, y, z0 + h + 0.25), r * 1.2, 0.5, METAL_K, kenar=kenar)
    if bant:
        m.silindir((x, y, z0 + h * 0.7), r * 1.05, 0.6, bant, kenar=kenar, kapak=False)
    m.carpisma_kutu((x, y, z0 + h / 2), (r * 1.6, r * 1.6, h))


def boru(m, p0, p1, r, hucre, kenar=8):
    p0, p1 = Vector(p0), Vector(p1)
    d = p1 - p0
    L = d.length
    orta = (p0 + p1) / 2
    yaw = math.atan2(d.y, d.x)
    pitch = math.atan2(d.z, math.hypot(d.x, d.y))
    m.silindir(tuple(orta), r, L, hucre, kenar=kenar, don_y=math.pi / 2 - pitch, don_z=yaw)


def buyuk_kapi(m, x, y, yon, gen, yuk, kanat=AHSAP, kasa=SILME, z=0.0):
    P, aci = _P((x, y, z), yon)
    m._kutu_r(P(0, 0.06, yuk / 2), (gen + 0.4, 0.12, yuk + 0.2), aci, kasa)
    m._levha(P(0, 0.14, yuk / 2), gen, yuk, aci, kanat)
    m._levha(P(0, 0.15, yuk / 2), 0.12, yuk, aci, kasa)


# ================================================================ Faz 3 · StorkWorks
def head_office(m):
    W, D, H = 30, 18, 9.0
    blok(m, 0, 0, W, D, H, TUGLA)
    m.kutu((0, 0, 3.1), (W + 0.2, D + 0.2, 0.25), SILME)
    m.kutu((0, 0, 6.1), (W + 0.2, D + 0.2, 0.25), SILME)
    cati(m, 0, 0, W, D, H, "kirma", "D11.6", egim=0.2)
    # orta giriş kulesi (saat yerine yuvarlak pencere)
    blok(m, 0, D / 2 + 1.5, 8, 3, 12.5, TUGLA_A)
    cati(m, 0, D / 2 + 1.5, 8, 3.6, 12.5, "piramit", BAKIR, egim=0.5, sacak=0.3)
    kapi_x = 0
    buyuk_kapi(m, 0, D / 2 + 3.0, "+y", 2.4, 3.2, kanat="D9.6", kasa=PIRINC)
    P, aci = _P((0, D / 2 + 3.0, 0), "+y")
    _kus["disk"](m, P, 1.3, 0.05, PIRINC, n=12, dz=9.0)
    _kus["disk"](m, P, 1.0, 0.08, "D7.5", n=12, dz=9.0)
    for k in range(12):                                   # saat çizgileri, merkezden çıkan akrep ve yelkovan
        a = k * math.pi / 6
        m._kutu_r(P(math.sin(a) * 0.84, 0.095, 9.0 + math.cos(a) * 0.84), (0.07, 0.03, 0.2 if k % 3 == 0 else 0.11), aci, METAL_K, don_y=a)
    for a, boy, en, dn in ((math.radians(305), 0.5, 0.13, 0.11), (math.radians(60), 0.78, 0.09, 0.14)):
        m._kutu_r(P(math.sin(a) * (boy / 2 - 0.08), dn, 9.0 + math.cos(a) * (boy / 2 - 0.08)), (en, 0.03, boy + 0.16), aci, METAL_K, don_y=a)
    _kus["disk"](m, P, 0.12, 0.165, PIRINC, n=8, dz=9.0)
    dikdortgen_pencereler(m, 0, 0, W, D, (1.0, 4.0, 7.0), 1.3, 1.8, PIRINC, aralik=3.4, atla_on=(-1, 0, 1, -4, 4))
    for x in (-11, 11):
        baca(m, x, -4, H, 4.0, 0.7, TUGLA_A, "D13.0")


def boiler_house(m):
    W, D, H = 34, 24, 10.0
    blok(m, 0, 0, W, D, H, TUGLA)
    m.kutu((0, 0, H - 0.4), (W + 0.3, D + 0.3, 0.5), SILME)
    cati(m, 0, 0, W, D, H, "bes", METAL, egim=0.25, yon="x", alin=TUGLA)
    for x in (-10, 0, 10):
        buyuk_kapi(m, x, D / 2, "+y", 4.0, 5.5, kanat="D9.7", kasa=SILME)
    dikdortgen_pencereler(m, 0, 0, W, D, (6.5,), 2.4, 2.6, METAL_K, aralik=4.0, kenarlar="+x-x-y")
    # arka çatıdaki üç baca (Steam Rings): renkli bantlı, kalın
    for i, x in enumerate((-10, 0, 10)):
        baca(m, x, -D / 2 + 3.0, H + 1.0, 14.0, 1.6, TUGLA_A, BANT[i], kenar=10)
    # yan borular
    for z in (3.0, 4.2):
        boru(m, (W / 2 + 0.8, -D / 2 + 2, z), (W / 2 + 0.8, D / 2 - 2, z), 0.35, BAKIR)
    for y in (-D / 2 + 2, D / 2 - 2):
        boru(m, (W / 2 + 0.8, y, 0), (W / 2 + 0.8, y, 4.4), 0.38, PIRINC)


def silo(m):
    m.silindir((0, 0, -0.5), 4.3, 1.0, TAS, kenar=12)
    m.silindir((0, 0, 7.5), 4.0, 15.0, BAKIR, kenar=12, kapak=False)
    for z in (4.0, 9.0, 14.0):
        m.silindir((0, 0, z), 4.08, 0.35, PIRINC, kenar=12, kapak=False)
    m.silindir((0, 0, 16.05), 4.2, 2.2, "D13.0", kenar=12, ust_yaricap=0.6)   # çatı gövdenin ağzına oturur (Oturum 40)
    m.silindir((0, 0, 17.45), 0.7, 0.6, METAL_K, kenar=8)
    # merdiven
    for x in (-0.35, 0.35):
        m.kutu((x, 4.25, 7.5), (0.08, 0.08, 15), METAL_K)
    m.carpisma_kabuk([(4.0 * math.cos(a), 4.0 * math.sin(a), z) for a in [i * math.pi / 6 for i in range(12)]
                      for z in (-1, 15)] + [(0, 0, 17.25)])


def swaddle_store(m):
    W, D, H = 36, 22, 8.0
    blok(m, 0, 0, W, D, H, TUGLA_A)
    m.kutu((0, 0, H - 0.3), (W + 0.3, D + 0.3, 0.4), SILME)
    cati(m, 0, 0, W, D, H, "bes", "D11.7", egim=0.22, yon="x", alin=TUGLA_A)
    for x in (-12, 0, 12):
        buyuk_kapi(m, x, D / 2, "+y", 4.5, 5.0, kanat=AHSAP, kasa=SILME)
    dikdortgen_pencereler(m, 0, 0, W, D, (5.8,), 1.6, 1.2, PIRINC, aralik=4.5, kenarlar="+x-x-y")
    # kundak yükleme rampası
    m.kutu((0, D / 2 + 2.5, 0.5), (30, 5, 1.0), TAS)
    m.carpisma_kutu((0, D / 2 + 2.5, 0.0), (30, 5, 2.0))


def staff_lounge(m):
    W, D = 20, 14
    tanim = dict(bloklar=[Blok(-10, -7, 4, 7, 1, ana=True), Blok(4, -7, 10, 2, 1, cati="bes", yon="y")], kapi=-3,
                 ekler=dict(pergola=(4, 2, 10, 7), baca=(-7, -3), kapi_saksi=(-1, 1)))
    ev_kur(m, tanim, vrenk(TUGLA, "D9.7", AHSAP, "D12.1", cati="D8.4"), olcek=0.8)


def depot_shed(m):
    W, D, H = 22, 12, 5.5
    # arka ve yan duvar, önü açık; direkler
    m.kutu((0, -D / 2 + 0.2, H / 2), (W, 0.4, H), AHSAP_GRI)
    for x in (-W / 2 + 0.2, W / 2 - 0.2):
        m.kutu((x, 0, H / 2), (0.4, D, H), AHSAP_GRI)
    for x in (-W / 2 + 0.3, -W / 6, W / 6, W / 2 - 0.3):
        m.kutu((x, D / 2 - 0.3, H / 2), (0.4, 0.4, H), AHSAP)
    cati(m, 0, 0, W, D, H, "bes", METAL, egim=0.18, yon="x", alin=AHSAP_GRI)
    # duvar çıtaları ve üst pencere şeridi (Oturum 37: dış duvarlar boş kalmasın)
    citalar(m, -W / 2 + 0.3, W / 2 - 0.3, -D / 2, 0.1, H - 0.1, "-y", AHSAP_GRI_K, 2.4)
    for i in range(6):
        m.pencere((-W / 2 + 2.35 + i * (W - 4.7) / 5 * 1.0, -D / 2, H - 1.9), "-y", 1.5, 0.9, cerceve="D11.2", denizlik=None)
    for yon, x in (("+x", W / 2), ("-x", -W / 2)):
        citalar(m, -D / 2 + 0.3, D / 2 - 0.3, x, 0.1, H - 0.1, yon, AHSAP_GRI_K, 2.3)
    # içerde kundak kasaları
    for i, x in enumerate((-7, -3, 2, 6)):
        m.kutu((x, -2, 0.6 + 0.0), (2.2, 1.6, 1.2), "D3.3")
        if i % 2 == 0:
            m.kutu((x, -2, 1.75), (1.8, 1.4, 1.1), "D5.7")
    m.carpisma_kutu((0, -D / 2 + 0.2, H / 2), (W, 0.4, H))
    for x in (-W / 2 + 0.2, W / 2 - 0.2):
        m.carpisma_kutu((x, 0, H / 2), (0.4, D, H))


def cradle_conveyor(m):
    """148 m'lik, ayaklar üstünde yükseltilmiş taşıma bandı; X ekseni boyunca (Unity'de plan açısıyla döner)."""
    L, Wb, h = 148.0, 3.0, 6.5
    m.kutu((0, 0, h), (L, Wb, 0.5), METAL, alt=True)
    n = 24
    for i in range(n):
        x0 = -L / 2 + L * i / n
        m.kutu((x0 + L / n / 2, 0, h + 0.3), (L / n - 0.05, Wb - 0.6, 0.1), BANT[i % len(BANT)], alt=False)
    for s in (-1, 1):
        m.kutu((0, s * (Wb / 2 - 0.1), h + 0.55), (L, 0.2, 0.6), PIRINC)
    for i in range(13):
        x = -L / 2 + 2 + (L - 4) * i / 12
        for s in (-1, 1):
            m.kutu((x, s * 1.1, h / 2 - 0.5), (0.4, 0.4, h + 1.0), METAL_K, ust=False)
        m.kutu((x, 0, h - 0.6), (0.4, 2.6, 0.4), METAL_K)
    # kundak yükleri
    for i in range(10):
        x = -L / 2 + 8 + i * 14
        m.kutu((x, 0, h + 0.75), (1.0, 0.8, 0.6), "D5.7")
    m.carpisma_kutu((0, 0, h + 0.3), (L, Wb, 1.1))


def pipe_bridge(m):
    L, h = 48.0, 7.0
    for k, (y, r, c) in enumerate(((-0.8, 0.5, BAKIR), (0.0, 0.4, PIRINC), (0.85, 0.45, "D13.0"))):
        boru(m, (-L / 2, y, h + r), (L / 2, y, h + r), r, c)
    for i in range(7):
        x = -L / 2 + 1 + (L - 2) * i / 6
        m.kutu((x, 0, h / 2), (0.5, 0.5, h + 1), METAL_K, ust=False)
        m.kutu((x, 0, h - 0.15), (0.5, 3.0, 0.3), METAL_K)
    for x in (-L / 2 + 6, 0, L / 2 - 6):
        m.silindir((x, 0, h + 0.5), 0.75, 0.25, PIRINC, kenar=8, don_y=math.pi / 2)
    m.carpisma_kutu((0, 0, h + 0.5), (L, 3.0, 1.2))


# ---------------------------------------------------------------- Featherby limanı
def fish_market(m, W=18, D=12, cati_hucre="D5.7", kus=True):
    """Açık pazar: direkler üstünde çatı, altında tezgâhlar ve çizgili tenteler."""
    H = 3.4 if kus else 4.2
    m.kutu((0, 0, 0.0), (W + 0.4, D + 0.4, 0.4), TAS)
    nx, ny = 4, 3
    for i in range(nx):
        for j in range(ny):
            x = -W / 2 + 0.4 + (W - 0.8) * i / (nx - 1)
            y = -D / 2 + 0.4 + (D - 0.8) * j / (ny - 1)
            if 0 < j < ny - 1 and 0 < i < nx - 1:
                continue
            m.kutu((x, y, H / 2 + 0.2), (0.45, 0.45, H), AHSAP, ust=False)
    m.kutu((0, 0, H + 0.3), (W, D, 0.3), AHSAP, alt=True, ust=False)
    cati(m, 0, 0, W, D, H + 0.45, "kirma", cati_hucre, egim=0.25, sacak=0.6)
    for i, x in enumerate((-W / 4, W / 4)):
        for y in (-D / 4, D / 4):
            m.kutu((x, y, 0.65), (W / 3, 1.2, 0.9), "D3.12")
            m.kutu((x, y, 1.15), (W / 3 - 0.3, 1.0, 0.12), "D13.11")   # üstündeki balıklar: EskiDuzelt.py hal_doldur
    m.carpisma_kutu((0, 0, H + 0.5), (W, D, 1.0))


def harbor_office(m):
    G = _kus["G"]
    _kus["kus_evi"](m, [G(_kus["elips"](12.0, 9.0, 14), 2, 3.0, True)], _kus["R"]["Nane"], ekler=dict(baca=[(3, -1.5)]))
    # bayrak direği
    m.silindir((-5.6, 3.2, 5.0), 0.1, 10.0, "D7.5", kenar=6)
    m.kutu((-5.0, 3.2, 9.2), (1.2, 0.05, 0.8), "D13.4")


def net_loft(m):
    W, D, H = 20, 12, 5.0
    blok(m, 0, 0, W, D, H, AHSAP_GRI)
    for x in range(-9, 10, 2):
        m.kutu((x, D / 2 + 0.02, H / 2), (0.15, 0.06, H - 0.4), AHSAP_GRI_K)
    cati(m, 0, 0, W, D, H, "bes", "D5.7", egim=0.42, yon="x", alin=AHSAP_GRI)
    buyuk_kapi(m, -4, D / 2, "+y", 3.0, 3.2, kanat=AHSAP, kasa=AHSAP_GRI_K)
    dikdortgen_pencereler(m, 0, 0, W, D, (2.2,), 1.0, 1.0, "D9.7", aralik=5, atla_on=(-4,), kenarlar="+y-y")
    # kurumaya asılmış ağlar
    for x in (3, 6.5):
        m.kutu((x, D / 2 + 1.0, 1.3), (0.12, 0.12, 2.6), AHSAP, ust=False)
    m.kutu((4.75, D / 2 + 1.0, 2.5), (3.8, 0.1, 0.1), AHSAP)
    m.kutu((4.75, D / 2 + 1.0, 1.7), (3.4, 0.04, 1.5), "D13.15")


def iskele(m, L, W, h=1.3, kazik=4.0):
    """Ahşap iskele, +Y boyunca uzanır (kara ucu -Y). Pivot kara ucunun ortası; güverte kara seviyesinde."""
    m.kutu((0, L / 2, h - 0.15), (W, L, 0.3), AHSAP_GRI, alt=True)
    for i in range(int(L / 1.2)):
        y = 0.6 + i * 1.2
        m.kutu((0, y, h + 0.02), (W + 0.1, 0.12, 0.04), AHSAP_GRI_K, ust=True)
    n = int(L / 6) + 1
    for i in range(n):
        y = 1 + (L - 2) * i / max(n - 1, 1)
        for s in (-1, 1):
            m.silindir((s * (W / 2 - 0.2), y, h - kazik / 2), 0.22, kazik + 0.6, AHSAP_GRI_K, kenar=6)
    for s in (-1, 1):
        m.kutu((s * (W / 2 - 0.1), L / 2, h + 0.5), (0.12, L, 0.12), AHSAP_GRI)
        for i in range(int(L / 4) + 1):
            m.kutu((s * (W / 2 - 0.1), i * 4 + 0.2, h + 0.25), (0.14, 0.14, 0.5), AHSAP_GRI)
    # bağlama babaları
    for y in (L * 0.35, L * 0.7, L - 1.0):
        for s in (-1, 1):
            m.silindir((s * (W / 2 - 0.5), y, h + 0.3), 0.18, 0.5, METAL_K, kenar=6)
    m.carpisma_kutu((0, L / 2, h - 0.3), (W, L, 0.6))


def samandira(m):
    m.silindir((0, 0, 0.6), 1.3, 1.2, "D13.0", kenar=10)
    m.silindir((0, 0, 1.3), 1.35, 0.3, "D13.7", kenar=10)
    m.silindir((0, 0, 2.4), 0.12, 2.0, METAL_K, kenar=6)
    m.silindir((0, 0, 3.6), 0.45, 0.6, "D14.9", kenar=8)
    m.carpisma_kutu((0, 0, 0.8), (2.6, 2.6, 1.8))


# ================================================================ Faz 4 · Villamar özel yapıları
def mayors_house(m):
    tanim = dict(bloklar=[Blok(-9, -6.5, 4, 6.5, 2, ana=True), Blok(4, -6.5, 9, 3, 2, cati="kirma"),
                          Blok(-3.5, -6.5, 1.5, -3, 3, cati="piramit", egim=0.35)], kapi=-1.5, kemerli_kapi=True,
                 ekler=dict(balkon=(-5.5, 1, 3.2), baca=(-7, -3), kapi_saksi=(-1, 1)))
    ev_kur(m, tanim, vrenk("D7.1", "D9.2", "D9.2", "D12.8"))   # mavi kapı (adres sembolü)


def timmys_house(m):
    tanim = dict(bloklar=[Blok(-7, -5.5, 2, 5.5, 2, ana=True), Blok(2, -5.5, 7, 1.5, 1, cati="bes", yon="y")], kapi=-2.5,
                 ekler=dict(pergola=(2, 1.5, 7, 5.5), baca=(-5, -3), balkon=(-2.5, 1, 2.6)))
    ev_kur(m, tanim, vrenk("D10.3", "D7.5", "D9.1", "D12.0", cati="D8.2"))


def hammock_house(m):
    tanim = dict(bloklar=[Blok(-7, -5.5, 3, 3, 1, ana=True), Blok(3, -5.5, 7, 0, 1, cati="bes", yon="y")], kapi=-2,
                 ekler=dict(baca=(-4, -2), kapi_saksi=(1,)))
    ev_kur(m, tanim, vrenk("D10.13", "D9.7", "D3.2", "D12.2"))
    # bahçedeki hamak ayrı modeldir (Hamak01): yerleştirmede (1.75, 4.6, 0) noktasına konur


def olive_farm(m):
    tanim = dict(bloklar=[Blok(-8, -5.5, 3, 5.5, 2, cati="bes", yon="x", ana=True), Blok(3, -5.5, 8, 2, 1, cati="bes", yon="y")],
                 kapi=-3, ekler=dict(pergola=(3, 2, 8, 5.5), baca=(-6, -2.5), merdiven=True))
    ev_kur(m, tanim, vrenk("D6.4", "D9.7", "D3.2", "D12.4", cati="D8.4"))


def balya(m, x, y, z, don=0.0, hucre="D5.8"):
    """İki ipli saman balyası (kapı önü kümeleri için)."""
    m.kutu((x, y, z + 0.24), (1.05, 0.55, 0.48), hucre, don_z=don, alt=True)
    for s in (-1, 1):
        c, k = math.cos(don), math.sin(don)
        m.kutu((x + c * 0.28 * s, y + k * 0.28 * s, z + 0.243), (0.05, 0.57, 0.5), "D3.4", don_z=don, alt=True)


def balya_kumesi(m, x, y, don=0.0):
    c, k = math.cos(don), math.sin(don)
    for dx, dy, dz, h in ((-0.55, 0, 0, "D5.8"), (0.55, 0.05, 0, "D5.7"), (0, 0, 0.48, "D5.9")):
        balya(m, x + c * dx - k * dy, y + k * dx + c * dy, dz, don + (0.12 if dz else 0), h)


def citalar(m, x0, x1, y, z0, z1, yon, hucre, ara=2.0):
    """Tahta duvarın dikey çıtaları; yon '+y' / '-y' cephesi için x boyunca, '+x' / '-x' için y boyunca dizilir."""
    n = max(1, round((x1 - x0) / ara))
    for i in range(n + 1):
        t = x0 + (x1 - x0) * i / n
        if yon in ("+y", "-y"):
            m.kutu((t, y + (0.03 if yon == "+y" else -0.03), (z0 + z1) / 2), (0.14, 0.08, z1 - z0), hucre)
        else:
            m.kutu((y + (0.03 if yon == "+x" else -0.03), t, (z0 + z1) / 2), (0.08, 0.14, z1 - z0), hucre)


def barn(m):
    W, D, H = 14, 9, 5.0
    blok(m, 0, 0, W, D, H, "D3.3")
    for x in range(-6, 7, 2):
        m.kutu((x, D / 2 + 0.02, H / 2), (0.12, 0.06, H - 0.4), "D3.1")
    cati(m, 0, 0, W, D, H, "bes", "D8.4", egim=0.38, yon="y", alin="D3.3")
    buyuk_kapi(m, 0, D / 2, "+y", 4.0, 3.8, kanat="D13.13", kasa="D7.5")
    balya_kumesi(m, 5.3, D / 2 + 1.1, 0.15)
    balya_kumesi(m, -5.4, D / 2 + 1.2, -0.3)
    # arka ve yan duvarlar: çıtalar, pencereler, küçük kapı, alınlıkta yükleme kapağı (Oturum 37)
    citalar(m, -W / 2 + 0.1, W / 2 - 0.1, -D / 2, 0.2, H - 0.1, "-y", "D3.1")
    for yon, x in (("+x", W / 2), ("-x", -W / 2)):
        citalar(m, -D / 2 + 0.1, D / 2 - 0.1, x, 0.2, H - 0.1, yon, "D3.1", 2.2)
        for y in (-2.2, 2.2):
            m.pencere((x, y, 1.9), yon, 1.3, 1.2, cerceve="D7.5", denizlik="D7.5")
    m.kapi((-3.0, -D / 2, 0.0), "-y", gen=1.3, yuk=2.3, kanat="D13.13", kasa="D7.5")
    for x in (0.9, 4.4):
        m.pencere((x, -D / 2, 1.9), "-y", 1.3, 1.2, cerceve="D7.5", denizlik="D7.5")
    buyuk_kapi(m, 0, -D / 2 - 0.5, "-y", 1.5, 1.5, kanat="D3.1", kasa="D7.5", z=H + 0.7)
    buyuk_kapi(m, 0, D / 2 + 0.5, "+y", 1.5, 1.5, kanat="D3.1", kasa="D7.5", z=H + 0.7)


def beach_kiosk(m):
    W, D, H = 8, 6, 3.2
    blok(m, 0, 0, W - 1, D - 1, H, "D7.1")
    m.kutu((0, (D - 1) / 2 + 0.3, 1.1), (W - 1.2, 0.6, 0.12), AHSAP)
    vitrin(m, (0, (D - 1) / 2, 1.2), "+y", 4.5, 1.7, "D9.2")
    tente(m, (0, (D - 1) / 2, H - 0.2), "+y", W, 1.3, 0.5, ["D13.4", "D13.7"], serit=6)
    cati(m, 0, 0, W - 1, D - 1, H, "duz", "D7.1")
    m.silindir((-2.5, (D - 1) / 2 + 1.8, 1.2), 0.06, 2.4, "D7.5", kenar=6)
    m.silindir((-2.5, (D - 1) / 2 + 1.8, 2.5), 1.4, 0.6, "D13.0", kenar=8, ust_yaricap=0.05)
    # arka ve yan duvarlar: turkuaz kuşak, servis kapısı, pencereler, kasa ve sörf tahtası (Oturum 37)
    x, y = (W - 1) / 2, (D - 1) / 2
    for yon, c, b in (("-y", (0, -y - 0.03, 0.75), (2 * x, 0.06, 0.3)), ("+x", (x + 0.03, 0, 0.75), (0.06, 2 * y, 0.3)), ("-x", (-x - 0.03, 0, 0.75), (0.06, 2 * y, 0.3))):
        m.kutu(c, b, "D9.12", alt=True)
    m.kapi((-1.9, -y - 0.061, 0.0), "-y", gen=1.1, yuk=2.2, kanat="D9.12", kasa="D7.5")
    m.pencere((1.4, -y, 1.3), "-y", 1.6, 1.1, cerceve="D9.2", denizlik="D7.5")
    for yon, s in (("+x", 1), ("-x", -1)):
        m.pencere((s * x, 0.2, 1.3), yon, 1.5, 1.1, cerceve="D9.2", denizlik="D7.5")
    m.kutu((2.7, -y - 0.5, 0.3), (0.9, 0.7, 0.6), "D3.4")
    m.kutu((2.6, -y - 0.5, 0.85), (0.7, 0.6, 0.5), "D3.5")
    m.cokgen_prizma([(x + 0.10, -1.95), (x + 0.18, -1.95), (x + 0.18, -1.45), (x + 0.10, -1.45)], 0.05, 1.95, "D13.1", alt=True)


def lifeguard_tower(m):
    # Merdiven standardı (Safa, Oturum 39): basamak 17 cm, eğim 34°, en 1,3 m. Pencere denize, merdiven karaya bakar.
    h, r, g = 3.1, 0.168, 0.25
    ust = h + 0.1
    for x in (-1.6, 1.6):
        for y in (-1.6, 1.6):
            m.kutu((x, y, h / 2 - 0.3), (0.2, 0.2, h + 0.6), "D7.5", ust=False)
    m.kutu((0, 0, h), (4.0, 4.0, 0.2), AHSAP, alt=True)
    m.kutu((0, -0.3, h + 1.2), (3.0, 2.6, 2.2), "D13.0")
    hafif_pencere(m, (0, -1.6, h + 0.9), "-y", 1.8, 0.9, "D7.5")
    m.kutu((0, 1.01, h + 1.05), (1.0, 0.08, 1.9), "D7.5")
    m.kutu((0, 1.04, h + 1.0), (0.8, 0.08, 1.8), "D13.2")
    m.kutu((0.28, 1.1, h + 1.0), (0.07, 0.07, 0.07), PIRINC, alt=True)
    cati(m, 0, -0.3, 3.0, 2.6, h + 2.3, "piramit", "D13.7", egim=0.35, sacak=0.4)
    n = 21
    for i in range(n):
        m.kutu((0, 2.0 + (i + 0.5) * g, ust - r * (i + 1) - 0.035), (1.32, g + 0.04, 0.07), AHSAP, alt=True)
    a, son_y, son_z = math.atan2(g, r), 2.0 + n * g, ust - r * n
    for s in (-1, 1):                                     # merdivenin yan kirişi ve korkuluğu
        bas, son = Vector((s * 0.7, 2.0, ust - 0.17)), Vector((s * 0.7, son_y, son_z - 0.17))
        m.kutu(tuple((bas + son) / 2), (0.08, 0.3, (son - bas).length), AHSAP_GRI_K, alt=True, don_x=a)
        for t in (0.0, 0.42, 0.84):
            m.kutu((s * 0.7, 2.0 + n * g * t + 0.05, ust - r * n * t + 0.35), (0.08, 0.08, 1.1), "D7.5")
        for yk in (0.45, 0.88):
            b0, b1 = Vector((s * 0.7, 2.05, ust + yk)), Vector((s * 0.7, 2.05 + n * g * 0.84, ust - r * n * 0.84 + yk))
            m.kutu(tuple((b0 + b1) / 2), (0.07, 0.07, (b1 - b0).length + 0.05), "D7.5", alt=True, don_x=a)
        m.carpisma_kabuk([(s * 0.7 + dx, y, z + dz) for dx in (-0.04, 0.04) for y, z in ((2.0, ust), (2.0 + n * g * 0.86, ust - r * n * 0.86)) for dz in (-0.3, 0.92)])
        for yk in (0.45, 0.9):                            # platform korkuluğu
            m.kutu((s * 1.93, 0, h + 0.1 + yk), (0.07, 3.9, 0.07), "D7.5", alt=True)
            m.kutu((s * 1.32, 1.93, h + 0.1 + yk), (1.2, 0.07, 0.07), "D7.5", alt=True)
            if s > 0:
                m.kutu((0, -1.93, h + 0.1 + yk), (3.86, 0.07, 0.07), "D7.5", alt=True)
        for px, py in ((1.93, 1.93), (1.93, 0), (1.93, -1.93)):
            m.kutu((s * px, py, h + 0.55), (0.08, 0.08, 1.0), "D7.5")
    m.carpisma_kabuk([(s * 0.65, y, z) for s in (-1, 1) for y, z in ((2.0, ust), (2.0, ust - 0.3), (son_y, son_z), (son_y - 0.1, son_z - 0.2))])
    m.carpisma_kutu((0, 0, h), (4.0, 4.0, 0.2))
    m.carpisma_kutu((0, -0.3, h + 1.2), (3.0, 2.6, 2.8))


def harbor_master(m):
    tanim = dict(bloklar=[Blok(-6, -5, 2, 5, 2, ana=True), Blok(2, -5, 6, 1, 1, cati="bes", yon="x")], kapi=-2,
                 ekler=dict(baca=(-4, -2), balkon=(-2, 1, 2.6)))
    ev_kur(m, tanim, vrenk("D7.1", "D9.2", "D9.1", "D12.8"))
    m.silindir((5.0, 3.5, 5.0), 0.1, 10.0, "D7.5", kenar=6)
    m.kutu((5.6, 3.5, 9.2), (1.2, 0.05, 0.8), "D13.5")


def fish_hall(m):
    fish_market(m, 20, 12, cati_hucre="D8.3", kus=False)


# ================================================================ Faz 6 · Keşif adaları
def bastion(m, tohum=1):
    """Yıkık burç: kumtaşı sekizgen gövde, kırık mazgallar, bir yanı çökmüş."""
    random.seed(tohum)
    r, H = 6.8, 7.0
    n = 8
    m.silindir((0, 0, -0.42), r + 0.6, 1.16, KUMTASI_K, kenar=n)          # kaide: üstü toprağın 16 cm üstünde (Oturum 46)
    for i in range(n):
        a0 = 2 * math.pi * i / n
        a1 = 2 * math.pi * (i + 1) / n
        h = H * (0.45 if i in (2, 3) else 1.0) * random.uniform(0.85, 1.05)
        cx, cy = (r - 0.6) * math.cos((a0 + a1) / 2), (r - 0.6) * math.sin((a0 + a1) / 2)
        L = 2 * r * math.sin(math.pi / n)
        m.kutu((cx, cy, h / 2), (L + 0.2, 1.4, h), KUMTASI, don_z=(a0 + a1) / 2 + math.pi / 2)
        m.carpisma_kutu((cx, cy, h / 2), (L + 0.2, 1.4, h), (a0 + a1) / 2 + math.pi / 2)
        if h > H * 0.7:
            for k in (-1, 1):
                if random.random() < 0.75:
                    ox, oy = cx + k * L / 4 * math.cos((a0 + a1) / 2 + math.pi / 2), cy + k * L / 4 * math.sin((a0 + a1) / 2 + math.pi / 2)
                    m.kutu((ox, oy, h + 0.5), (L / 3, 1.4, 1.0), KUMTASI_K, don_z=(a0 + a1) / 2 + math.pi / 2)
    # zemin (Oturum 46): duvarların içine kadar halka halka taş döşeme; taşlar arasında derz, alttaki kaide görünür
    g = random.Random(tohum + 40)
    def kose(q, i, k):                                    # k eşit parçalı sekizgen halkanın i. köşesi, köşe yarıçapı q
        a, u = divmod(i, k // n) if k > n else (i, 0)
        p0, p1 = [Vector((math.cos(2 * math.pi * j / n), math.sin(2 * math.pi * j / n))) * q for j in (a, a + 1)]
        return p0.lerp(p1, u / (k // n) if k > n else 0)
    for q0, q1, k in ((0.0, 1.5, 1), (1.5, 3.05, 8), (3.05, 4.6, 16), (4.6, 6.1, 24)):
        for i in range(k):
            P = [kose(q1, j, n) for j in range(n)] if k == 1 else [kose(q0, i, k), kose(q1, i, k), kose(q1, i + 1, k), kose(q0, i + 1, k)]
            c = sum(P, Vector((0, 0))) / len(P)
            P = [c + (p - c) * (1 - 0.045 / max(0.3, (p - c).length)) for p in P]
            m.cokgen_prizma([tuple(p) for p in P], 0.1, 0.2 + g.uniform(-0.012, 0.014), g.choice(["D6.6", "D6.7", "D6.7", "D6.8"]))
    # moloz: çöken iki duvarın dibine yaslanmış, birbirine girmeyen eğik bloklar
    for ac, q, b, don, eg in ((112, 4.5, (1.5, 1.0, 0.9), 20, 14), (136, 4.7, (1.2, 0.9, 1.2), 48, -10), (160, 4.4, (1.6, 1.0, 0.8), 74, 12),
                              (124, 3.0, (0.9, 0.7, 0.6), 65, -8), (150, 2.9, (0.8, 0.8, 0.5), 10, 9), (176, 3.2, (0.6, 0.5, 0.4), 40, 0), (138, 1.9, (0.5, 0.4, 0.3), 25, 0)):
        a = math.radians(ac)
        c = (q * math.cos(a), q * math.sin(a), 0.2 + b[2] / 2 - 0.05 - abs(math.sin(math.radians(eg))) * b[1] / 4)
        m.kutu(c, b, g.choice([KUMTASI_K, "D6.7", "D6.7"]), don_z=math.radians(don), don_x=math.radians(eg))
        if b[2] > 0.55: m.carpisma_kutu(c, b, math.radians(don))
    for i in range(4):                                    # döşemenin çarpışması: dört dikdörtgen sekizgeni kaplar
        m.carpisma_kutu((0, 0, 0.0), (11.2, 4.7, 0.4), math.pi / 4 * i + math.pi / 8)


def sur_duvari(m, L=12.0, H=5.0, yikik=False, tohum=2):
    random.seed(tohum)
    m.kutu((0, 0, -0.5), (L + 0.4, 2.4, 1.0), KUMTASI_K)
    if yikik:
        n = 4
        for i in range(n):
            x = -L / 2 + L * (i + 0.5) / n
            h = H * random.uniform(0.35, 1.0)
            m.kutu((x, 0, h / 2), (L / n + 0.05, 1.8, h), KUMTASI)
            m.carpisma_kutu((x, 0, h / 2), (L / n, 1.8, h))
    else:
        m.kutu((0, 0, H / 2), (L, 1.8, H), KUMTASI)
        m.carpisma_kutu((0, 0, H / 2), (L, 1.8, H))
        for i in range(int(L / 2)):
            m.kutu((-L / 2 + 1 + i * 2, 0, H + 0.4), (1.0, 1.8, 0.8), KUMTASI_K)


def inner_arch(m):
    W, H, t = 12.0, 9.0, 3.0
    ac = 5.0                     # açıklık (leylek geçer; Arch Dash)
    for s in (-1, 1):
        m.kutu((s * (W / 2 - (W - ac) / 4), 0, H / 2 - 0.5), ((W - ac) / 2, t, H + 1.0), KUMTASI)
        m.carpisma_kutu((s * (W / 2 - (W - ac) / 4), 0, H / 2 - 0.5), ((W - ac) / 2, t, H + 1.0))
    n = 6
    r = ac / 2
    zt = H - 3.2
    for i in range(n):
        a = math.pi * (i + 0.5) / n
        m.kutu((-math.cos(a) * (r + 0.4), 0, zt + math.sin(a) * (r + 0.4)), (1.0, t + 0.1, 0.9), KUMTASI_K, don_z=0)
    m.kutu((0, 0, H + 0.2), (W, t, 1.2), KUMTASI)
    m.carpisma_kutu((0, 0, H + 0.2), (W, t, 1.2))
    for i in range(5):
        m.kutu((-W / 2 + 1.2 + i * 2.4, 0, H + 1.2), (1.2, t, 0.8), KUMTASI_K)


def echo_rock(m, tohum=3):
    """Yankı kayası: kızıl kanyon taşından iri fasetli blok (16 × 12)."""
    random.seed(tohum)
    yz = m.kure((0, 0, 4.0), 1.0, "D4.8", bolum=2, olcek=(8.0, 6.0, 5.5))
    for f in yz:
        pass
    bm = m.bm
    for v in bm.verts:
        v.co.x *= random.uniform(0.9, 1.1)
        v.co.y *= random.uniform(0.9, 1.1)
        v.co.z = max(v.co.z, -0.5) * random.uniform(0.92, 1.05)
    for f in bm.faces:
        z = sum(v.co.z for v in f.verts) / len(f.verts)
        m._boya([f], "D4.7" if z < 2.5 else ("D4.8" if z < 5.5 else "D4.9"))
    m.carpisma_kabuk([tuple(v.co) for v in bm.verts])


def lone_palm(m):
    """Simge palmiye: kavisli gövde (halka halka) ve 8 düşük yaprak."""
    p = Vector((0, 0, 0))
    yon = Vector((0.18, 0.05, 1)).normalized()
    for i in range(7):
        h = 1.7
        r0, r1 = 0.5 - i * 0.04, 0.46 - i * 0.04
        q = p + yon * h
        orta = (p + q) / 2
        m.silindir(tuple(orta), r0, h, "D3.3" if i % 2 else "D3.4", kenar=6, ust_yaricap=r1,
                   don_y=math.asin(max(-1, min(1, yon.x))), don_x=-math.asin(max(-1, min(1, yon.y))))
        p = q
        yon = (yon + Vector((0.07, 0.0, 0))).normalized()
    tepe = p
    for k in range(8):
        a = 2 * math.pi * k / 8
        d = Vector((math.cos(a), math.sin(a), 0))
        pts = [tepe, tepe + d * 2.2 + Vector((0, 0, 0.6)), tepe + d * 4.2 + Vector((0, 0, -0.6))]
        yan = Vector((-d.y, d.x, 0)) * 0.55
        renk = "D2.7" if k % 2 else "D2.8"
        m.ince_levha([pts[0], pts[1] + yan, pts[1] - yan], renk, "D2.6", kalinlik=0.05)
        m.ince_levha([pts[1] + yan, pts[2], pts[1] - yan], renk, "D2.6", kalinlik=0.05)
    for k in range(3):
        a = k * 2.1
        m.kure(tuple(tepe + Vector((0.4 * math.cos(a), 0.4 * math.sin(a), -0.4))), 0.28, "D3.1", bolum=1)
    m.carpisma_kutu((0.6, 0, 5.5), (0.9, 0.9, 11.0))


def sise(m):
    """Kumda yan yatmış, mantarlı şişe (şişede mesaj); düz cam (saydamlık yok)."""
    m.silindir((0, 0, 0.18), 0.22, 0.75, "D11.14", kenar=8, don_y=math.pi / 2)
    m.silindir((0.5, 0, 0.18), 0.22, 0.25, "D11.14", kenar=8, don_y=math.pi / 2, ust_yaricap=0.09)
    m.silindir((0.72, 0, 0.18), 0.08, 0.2, "D11.14", kenar=6, don_y=math.pi / 2)
    m.silindir((0.86, 0, 0.18), 0.085, 0.12, "D3.3", kenar=6, don_y=math.pi / 2)
    m.kutu((-0.05, 0, 0.18), (0.45, 0.12, 0.12), "D5.13")
    m.kutu((0, 0, 0.02), (1.6, 1.0, 0.06), "D5.3")


def degirmen_kanatlari(m):
    """Great Windmill'in dönen kanatları (Mill Run engeli): pivot göbekte, kanatlar XZ düzleminde, +Y öne."""
    m.silindir((0, 0.4, 0), 0.6, 0.8, "D3.1", kenar=8, don_x=math.pi / 2)
    m.silindir((0, 1.0, 0), 0.35, 0.5, PIRINC, kenar=8, don_x=math.pi / 2)
    for k in range(4):
        a = math.pi / 4 + k * math.pi / 2
        d = Vector((math.cos(a), 0, math.sin(a)))
        yan = Vector((-d.z, 0, d.x))
        orta = d * 4.6
        m._kutu_r(tuple(orta + Vector((0, 0.35, 0))), (0.25, 0.25, 9.0), 0.0, "D3.2", don_y=-(a - math.pi / 2))
        for j in range(5):
            p = d * (1.8 + j * 1.45) + yan * 0.9 + Vector((0, 0.3, 0))
            m._kutu_r(tuple(p), (1.6, 0.06, 1.3), 0.0, "D13.7" if j % 2 else "D13.15", don_y=-(a - math.pi / 2))
    m.carpisma_kutu((0, 0.4, 0), (1.2, 0.8, 1.2))


def millers_house(m):
    G = _kus["G"]
    _kus["kus_evi"](m, [G(_kus["elips"](8.6, 9.0, 12, cx=-1.6), 2, 2.8, True),
                        G(_kus["elips"](3.6, 4.4, 10, cx=4.1, cy=-1.4), 1, 1.8)],
                    _kus["R"]["AcikSari"], ekler=dict(baca=[(-3.2, -1.5)], saksi=[(-0.5, 4.9)]))


def grain_shed(m):
    W, D, H = 10, 7, 3.8
    blok(m, 0, 0, W, D, H, AHSAP_GRI)
    cati(m, 0, 0, W, D, H, "bes", "D5.7", egim=0.45, yon="x", alin=AHSAP_GRI)
    buyuk_kapi(m, 0, D / 2, "+y", 2.6, 2.6, kanat="D3.3", kasa=AHSAP_GRI_K)
    balya_kumesi(m, -3.5, D / 2 + 0.8, 0.1)
    balya_kumesi(m, 3.6, D / 2 + 0.85, -0.15)
    # duvar çıtaları, havalandırma pencereleri ve arka kapı (Oturum 37)
    citalar(m, -W / 2 + 0.1, W / 2 - 0.1, -D / 2, 0.2, H - 0.1, "-y", AHSAP_GRI_K, 1.6)
    for yon, x in (("+x", W / 2), ("-x", -W / 2)):
        citalar(m, -D / 2 + 0.1, D / 2 - 0.1, x, 0.2, H - 0.1, yon, AHSAP_GRI_K, 1.7)
        m.pencere((x + (0.5 if x > 0 else -0.5), 0, H + 0.35), yon, 1.0, 0.9, cerceve="D3.3", denizlik=None)
    m.kapi((2.4, -D / 2, 0.0), "-y", gen=1.1, yuk=2.1, kanat="D3.3", kasa=AHSAP_GRI_K)
    for x in (-3.2, -0.8):
        m.pencere((x, -D / 2, 1.8), "-y", 1.0, 0.8, cerceve="D3.3", denizlik=None)
    balya_kumesi(m, -2.0, -D / 2 - 0.7, 0.05)


# ---------------------------------------------------------------- Liste
YAPILAR = {
    # Faz 3
    "HeadOffice01": ("Binalar", head_office), "BoilerHouse01": ("Binalar", boiler_house), "Silo01": ("Binalar", silo),
    "SwaddleStore01": ("Binalar", swaddle_store), "StaffLounge01": ("Binalar", staff_lounge),
    "DepotShed01": ("Binalar", depot_shed), "CradleConveyor01": ("Binalar", cradle_conveyor),
    "PipeBridge01": ("Binalar", pipe_bridge), "FishMarket01": ("Binalar", fish_market),
    "HarborOffice01": ("Binalar", harbor_office), "NetLoft01": ("Binalar", net_loft),
    "Iskele52x5": ("Dekor", lambda m: iskele(m, 52, 5)), "Iskele42x5": ("Dekor", lambda m: iskele(m, 42, 5)),
    "Iskele60x6": ("Dekor", lambda m: iskele(m, 60, 6)), "Iskele34x5": ("Dekor", lambda m: iskele(m, 34, 5)),
    "Iskele40x5": ("Dekor", lambda m: iskele(m, 40, 5)), "Samandira01": ("Dekor", samandira),
    # Faz 4
    "MayorsHouse01": ("Binalar", mayors_house), "TimmysHouse01": ("Binalar", timmys_house),
    "HammockHouse01": ("Binalar", hammock_house), "OliveFarm01": ("Binalar", olive_farm), "Barn01": ("Binalar", barn),
    "BeachKiosk01": ("Binalar", beach_kiosk), "LifeguardTower01": ("Binalar", lifeguard_tower),
    "HarborMaster01": ("Binalar", harbor_master), "FishHall01": ("Binalar", fish_hall),
    # Faz 6
    "Bastion01": ("Binalar", lambda m: bastion(m, 1)), "Bastion02": ("Binalar", lambda m: bastion(m, 7)),
    "SurDuvari01": ("Binalar", lambda m: sur_duvari(m)), "SurDuvari02_Yikik": ("Binalar", lambda m: sur_duvari(m, yikik=True)),
    "InnerArch01": ("Binalar", inner_arch), "EchoRock01": ("Dogal", lambda m: echo_rock(m, 3)),
    "EchoRock02": ("Dogal", lambda m: echo_rock(m, 11)), "LonePalm01": ("Dogal", lone_palm), "Sise01": ("Dekor", sise),
    "DegirmenKanat01": ("Binalar", degirmen_kanatlari), "MillersHouse01": ("Binalar", millers_house),
    "GrainShed01": ("Binalar", grain_shed),
}


def uret_hepsi(cikti_kok, filtre=""):
    say = 0
    for ad, (tur, f) in YAPILAR.items():
        if filtre and not ad.startswith(filtre):
            continue
        m = Model(ad, palet="dunya")
        f(m)
        m.bitir(os.path.join(cikti_kok, ad), TARIH)
        say += 1
    print("BITTI", say)


if __name__ == "__main__":
    arg = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    uret_hepsi(arg[0] if arg else r"C:\Users\SafaMaras\Documents\Others\Storky-Others\Varliklar",
               arg[1] if len(arg) > 1 else "")
