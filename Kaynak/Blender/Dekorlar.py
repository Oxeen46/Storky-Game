# Storky · Kıyı, sokak dekoru, tekneler (Faz 7) ve oynanış nesneleri (Faz 8).
# Bütçe 12–250 üçgen (tekne ve köprü biraz üstü); çoğu çarpışmasız veya tek kutu (MODEL_STANDARDI bölüm 10).
# Parlayanlar 14. satır hücreleri (Unity'de Dunya_Parlak). Model +Y'ye bakar, pivot taban ortası.
#
# Arka planda:
#   blender -b --factory-startup -P Dekorlar.py -- <cikti_kok> [ad_filtresi]

import sys, os, math, random
KOK = r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game"
exec(open(os.path.join(KOK, "Kaynak", "Blender", "YapiKiti.py"), encoding="utf-8").read())
from mathutils import Vector, Matrix

TARIH = "2026-12-11"

AHSAP, AHSAP_K, AHSAP_A = "D3.2", "D3.1", "D3.3"
GRI_AHSAP, GRI_AHSAP_K = "D3.8", "D3.6"
KIZIL = "D3.12"
TAS, TAS_A, KUMTASI = "D6.2", "D6.3", "D6.8"
METAL, METAL_K, PIRINC = "D11.2", "D11.0", "D11.10"
BEYAZ = "D7.1"
ISIK = "D14.1"


# ---------------------------------------------------------------- Yardımcılar
def dal(m, p0, p1, r0, r1, hucre, kenar=6):
    p0, p1 = Vector(p0), Vector(p1)
    d = p1 - p0
    yuz = m.silindir((0, 0, 0), r0, d.length, hucre, kenar=kenar, ust_yaricap=r1, kapak=True)
    vs = list({v for f in yuz for v in f.verts})
    q = Vector((0, 0, 1)).rotation_difference(d.normalized())
    for v in vs:
        v.co = q @ (v.co + Vector((0, 0, d.length / 2))) + p0
    return yuz


def simit(m, c, R, r, hucre, n=16, k=6, eksen="y", hucre_ic=None):
    """Halka (torus). eksen: halkanın baktığı yön ('y' dik, 'z' yatay)."""
    bm = m.bm
    hal = []
    for i in range(n):
        a = 2 * math.pi * i / n
        sat = []
        for j in range(k):
            b = 2 * math.pi * j / k
            rr = R + r * math.cos(b)
            p = Vector((rr * math.cos(a), rr * math.sin(a), r * math.sin(b)))   # XY düzleminde, eksen Z
            if eksen == "y":
                p = Vector((p.x, p.z, p.y))
            sat.append(bm.verts.new(p + Vector(c)))
        hal.append(sat)
    yuzler = []
    for i in range(n):
        for j in range(k):
            a, b = hal[i][j], hal[(i + 1) % n][j]
            c2, d = hal[(i + 1) % n][(j + 1) % k], hal[i][(j + 1) % k]
            yuzler.append(bm.faces.new([a, b, c2, d]))
    m._boya(yuzler, hucre)
    if hucre_ic:
        merkez = Vector(c)
        for f in yuzler:
            orta = f.calc_center_median()
            if (orta - merkez).length < R:
                m._boya([f], hucre_ic)
    return yuzler


def tekne_govde(m, L, W, H, govde, bant, guverte, alt="D13.0", kic_gen=0.8, burun_kalk=0.5):
    """Basit tekne gövdesi: +Y burun. Pivot su hattı ortası değil, omurga altı ortası."""
    bm = m.bm
    kesit = [(-L / 2, kic_gen, 0.0), (-L / 4, 0.95, 0.0), (0.0, 1.0, 0.0), (L / 4, 0.85, 0.08),
             (L / 2 - 0.4, 0.4, burun_kalk * 0.6), (L / 2, 0.04, burun_kalk)]
    halkalar = []
    for y, g, dz in kesit:
        w = W / 2 * g
        pts = [(-w, H + dz), (-w * 0.85, H * 0.35 + dz * 0.5), (0, dz * 0.3), (w * 0.85, H * 0.35 + dz * 0.5), (w, H + dz)]
        halkalar.append([bm.verts.new((x, y, z)) for x, z in pts])
    yuzler = []
    for a, b in zip(halkalar, halkalar[1:]):
        for i in range(4):
            yuzler.append(bm.faces.new([a[i], a[i + 1], b[i + 1], b[i]]))
    kic = bm.faces.new(list(reversed(halkalar[0])))
    guv = bm.faces.new([h[0] for h in halkalar] + [h[4] for h in reversed(halkalar)])
    for f in yuzler:
        z = f.calc_center_median().z
        m._boya([f], alt if z < H * 0.3 else (bant if z > H * 0.82 else govde))
    m._boya([kic], govde)
    m._boya([guv], guverte)
    m.carpisma_kutu((0, 0, H / 2), (W, L * 0.9, H))
    return H


def bayrak(m, x, y, z, gen, yuk, renk, direk=True, h=2.0):
    if direk:
        m.silindir((x, y, z + h / 2), 0.05, h, "D7.5", kenar=5)
    m.kutu((x + gen / 2 + 0.03, y, z + h - yuk / 2), (gen, 0.03, yuk), renk)


# ================================================================ Faz 7 · Tekneler
def sandal(m, renk="D13.5"):
    H = tekne_govde(m, 4.4, 1.6, 0.7, renk, BEYAZ, GRI_AHSAP)
    for y in (-0.6, 0.6):
        m.kutu((0, y, H - 0.15), (1.4, 0.3, 0.06), AHSAP)
    for s in (-1, 1):
        m.kutu((s * 0.95, 0.2, H + 0.05), (0.06, 2.2, 0.06), AHSAP_K, don_z=s * 0.15)


def yelkenli(m, renk="D9.2", yelken="D13.7"):
    H = tekne_govde(m, 7.0, 2.4, 1.0, renk, BEYAZ, GRI_AHSAP)
    m.silindir((0, 0.8, H + 3.5), 0.09, 7.0, AHSAP_K, kenar=6)
    m.kutu((0, -0.4, H + 1.0), (0.08, 2.4, 0.08), AHSAP_K)
    m.ince_levha([(0, 0.75, H + 1.1), (0, 0.75, H + 6.6), (0, -1.6, H + 1.1)], yelken, kalinlik=0.04)
    bayrak(m, 0, 0.8, H + 7.0, 0.7, 0.45, "D13.0", direk=False, h=0.0)
    # Flag Check halkası direk tepesinde (oyunda tetik)
    simit(m, (0, 0.8, H + 7.6), 0.9, 0.06, "D13.2", n=12, k=4)


def balikci_tekne(m, renk="D13.0", kabin="D7.1", cati="D9.2", L=9.0, W=3.0):
    H = tekne_govde(m, L, W, 1.2, renk, BEYAZ, GRI_AHSAP)
    m.kutu((0, -L * 0.18, H + 1.0), (W * 0.62, L * 0.28, 2.0), kabin)
    m.kutu((0, -L * 0.18, H + 2.1), (W * 0.72, L * 0.32, 0.2), cati)
    for s in (-1, 1):
        m.kutu((s * W * 0.31, -L * 0.18, H + 1.3), (0.03, 1.0, 0.6), "D11.13")
    m.kutu((0, -L * 0.18 + L * 0.14, H + 1.3), (1.4, 0.03, 0.6), "D11.13")
    m.silindir((0, L * 0.12, H + 2.2), 0.08, 4.4, AHSAP_K, kenar=6)
    m.kutu((0, L * 0.12 + 1.0, H + 3.2), (0.06, 2.0, 0.06), AHSAP_K, don_z=0)
    m.kutu((0.7, L * 0.25, H + 0.3), (0.9, 0.8, 0.6), "D13.15")    # ağ yığını
    bayrak(m, 0, -L / 2 + 0.3, H, 0.6, 0.4, "D13.4", h=1.6)
    simit(m, (0, L * 0.12, H + 4.8), 0.8, 0.06, "D13.2", n=12, k=4)


def mavna(m):
    H = tekne_govde(m, 8.0, 3.2, 0.9, GRI_AHSAP, "D13.2", GRI_AHSAP_K, kic_gen=0.95, burun_kalk=0.2)
    for x, y in ((-0.6, -1.5), (0.6, -1.5), (0, 0.2)):
        m.kutu((x, y, H + 0.4), (1.0, 1.0, 0.8), "D5.7")
    m.silindir((0, 2.4, H + 1.0), 0.07, 2.0, AHSAP_K, kenar=5)
    simit(m, (0, 2.4, H + 2.4), 0.8, 0.06, "D13.2", n=12, k=4)


def daisy(m):
    """The Daisy: balıkçı teknesi kılığında StorkWorks teknesi (Villamar limanı, hareket etmez)."""
    balikci_tekne(m, renk="D9.2", kabin="D7.1", cati="D13.0", L=14.0, W=4.2)
    for i, x in enumerate((-1.0, 0.0, 1.0)):
        m.kutu((x, 3.2, 1.2 + 0.35), (0.8, 0.6, 0.5), "D7.1")       # kundak sandıkları
        m.kutu((x, 3.2, 1.2 + 0.62), (0.82, 0.62, 0.06), "D13.9")


def avci_tekne(m):
    """M9 avcı teknesi: koyu, kaba motorbot; kıçta büyük projektör (göğe bakar)."""
    H = tekne_govde(m, 10.0, 3.2, 1.3, "D13.12", "D13.8", GRI_AHSAP_K, kic_gen=0.9, burun_kalk=0.6)
    m.kutu((0, 0.6, H + 0.9), (2.2, 2.6, 1.8), "D11.1")
    m.kutu((0, 1.95, H + 1.2), (1.8, 0.04, 0.6), "D11.13")
    m.kutu((0, 0.6, H + 1.9), (2.4, 2.9, 0.2), "D11.0")
    m.silindir((0, -3.2, H + 0.5), 0.5, 1.0, METAL_K, kenar=8)
    # projektör: pivot gövdenin üstü, gövde göğe 70° bakar
    m.silindir((0, -3.2, H + 1.5), 0.85, 1.2, "D11.1", kenar=10, don_x=math.radians(20))
    m.silindir((0, -3.0, H + 2.05), 0.75, 0.1, "D14.5", kenar=10, don_x=math.radians(20))
    m.kutu((0, -4.7, H + 0.8), (0.8, 0.6, 1.2), METAL_K)            # motor


def projektor_konisi(m):
    """Göğü tarayan yarı saydam ışık konisi (Unity'de saydam materyal). Tepe pivotta, +Z yönünde 40 m."""
    m.silindir((0, 0, 20.0), 0.6, 40.0, "D14.5", kenar=12, ust_yaricap=7.0, kapak=False)


# ================================================================ Faz 7 · Köprü, çit, duvar
def tas_kopru(m, L=16.0, W=8.0):
    """Taş kemer köprü: X boyunca nehri geçer (yol X ekseninde)."""
    h = 2.6
    m.kutu((0, 0, h), (L, W, 0.6), TAS_A)
    for s in (-1, 1):
        m.kutu((0, s * (W / 2 - 0.25), h + 0.55), (L, 0.5, 0.5), KUMTASI)
        m.kutu((s * (L / 2 - 1.2), 0, h / 2 - 0.5), (2.4, W, h + 1.0), TAS)
    # kemer: yarım sekizgen halkası (üst kısmı)
    n = 6
    for i in range(n):
        a = math.pi * (i + 0.5) / n
        x, z = -math.cos(a) * (L / 2 - 2.4), math.sin(a) * (h - 0.4) - 0.2
        m.kutu((x, 0, z + 0.3), (2.0, W - 0.2, 0.7), TAS, don_z=0)
    m.carpisma_kutu((0, 0, h + 0.1), (L, W, 1.4))


def ahsap_kopru(m, L=14.0, W=5.0):
    h = 1.8
    m.kutu((0, 0, h), (L, W, 0.3), GRI_AHSAP)
    for i in range(int(L / 1.0)):
        m.kutu((-L / 2 + 0.5 + i, 0, h + 0.17), (0.08, W, 0.04), GRI_AHSAP_K)
    for x in (-L / 2 + 0.5, 0, L / 2 - 0.5):
        for s in (-1, 1):
            m.silindir((x, s * (W / 2 - 0.2), h / 2 - 0.5), 0.22, h + 1.0, GRI_AHSAP_K, kenar=6)
    for s in (-1, 1):
        m.kutu((0, s * (W / 2 - 0.1), h + 1.0), (L, 0.12, 0.12), AHSAP)
        for i in range(8):
            m.kutu((-L / 2 + 0.3 + i * (L - 0.6) / 7, s * (W / 2 - 0.1), h + 0.55), (0.12, 0.12, 0.9), AHSAP)
    m.carpisma_kutu((0, 0, h), (L, W, 0.6))


def cit_ahsap(m, L=4.0, renk=AHSAP):
    for x in (-L / 2 + 0.1, 0, L / 2 - 0.1):
        m.kutu((x, 0, 0.55), (0.12, 0.12, 1.1), renk)
    for z in (0.4, 0.85):
        m.kutu((0, 0, z), (L, 0.06, 0.12), renk)
    m.carpisma_kutu((0, 0, 0.55), (L, 0.2, 1.1))


def cit_beyaz(m, L=4.0):
    m.kutu((0, 0, 0.35), (L, 0.05, 0.1), BEYAZ)
    m.kutu((0, 0, 0.75), (L, 0.05, 0.1), BEYAZ)
    for i in range(int(L / 0.25)):
        x = -L / 2 + 0.125 + i * 0.25
        m.kutu((x, 0.03, 0.5), (0.1, 0.04, 1.0), BEYAZ)
    m.carpisma_kutu((0, 0, 0.5), (L, 0.15, 1.0))


def tas_duvar(m, L=4.0, H=1.1):
    m.kutu((0, 0, H / 2), (L, 0.6, H), TAS)
    m.kutu((0, 0, H + 0.06), (L + 0.1, 0.7, 0.12), TAS_A)
    m.carpisma_kutu((0, 0, H / 2), (L, 0.6, H))


def bahce_kapisi(m):
    for x in (-1.0, 1.0):
        m.kutu((x, 0, 0.7), (0.2, 0.2, 1.4), BEYAZ)
        m.kutu((x, 0, 1.45), (0.26, 0.26, 0.1), BEYAZ)
    for z in (0.35, 0.95):
        m.kutu((0, 0, z), (1.8, 0.05, 0.08), "D9.2")
    for i in range(7):
        m.kutu((-0.75 + i * 0.25, 0, 0.65), (0.06, 0.04, 0.9), "D9.2")
    m.carpisma_kutu((0, 0, 0.7), (2.2, 0.3, 1.4))


def cardak(m):
    for x in (-1.5, 1.5):
        for y in (-1.5, 1.5):
            m.kutu((x, y, 1.2), (0.16, 0.16, 2.4), AHSAP)
    for i in range(7):
        m.kutu((0, -1.5 + i * 0.5, 2.45), (3.4, 0.08, 0.1), AHSAP_A)
    for s in (-1, 1):
        m.kutu((s * 1.5, 0, 2.35), (0.12, 3.4, 0.14), AHSAP)
    for k in range(6):
        a = k * 1.05
        m.kure((math.cos(a) * 1.3, math.sin(a) * 1.3, 2.55), 0.45, "D1.2", bolum=1, olcek=(1, 1, 0.5))
    m.carpisma_kutu((0, 0, 2.45), (3.4, 3.4, 0.3))


# ================================================================ Faz 7 · Sokak eşyaları
def bank(m):
    for x in (-0.7, 0.7):
        m.kutu((x, 0, 0.22), (0.08, 0.45, 0.44), METAL_K)
    m.kutu((0, 0, 0.46), (1.7, 0.45, 0.05), AHSAP)
    m.kutu((0, -0.22, 0.75), (1.7, 0.05, 0.35), AHSAP, don_z=0)
    m.carpisma_kutu((0, 0, 0.4), (1.7, 0.5, 0.8))


def sokak_lambasi(m):
    m.silindir((0, 0, 0.2), 0.16, 0.4, METAL_K, kenar=6)
    m.silindir((0, 0, 1.8), 0.06, 3.2, METAL_K, kenar=6)
    m.silindir((0, 0, 3.55), 0.22, 0.4, ISIK, kenar=6, ust_yaricap=0.18)
    m.silindir((0, 0, 3.85), 0.28, 0.25, METAL_K, kenar=6, ust_yaricap=0.05)
    m.carpisma_kutu((0, 0, 2.0), (0.3, 0.3, 4.0))


def duvar_feneri(m):
    m.kutu((0, -0.05, 0.0), (0.18, 0.1, 0.25), METAL_K)
    m.kutu((0, 0.15, 0.1), (0.04, 0.3, 0.04), METAL_K)
    m.silindir((0, 0.3, -0.05), 0.12, 0.28, ISIK, kenar=6)
    m.silindir((0, 0.3, 0.14), 0.16, 0.1, METAL_K, kenar=6, ust_yaricap=0.03)


def cop_kutusu(m):
    m.silindir((0, 0, 0.45), 0.28, 0.9, "D9.7", kenar=8)
    m.silindir((0, 0, 0.92), 0.31, 0.06, METAL_K, kenar=8)


def tabela(m):
    m.kutu((0, 0, 1.0), (0.1, 0.1, 2.0), AHSAP_K)
    m.kutu((0, 0.08, 1.75), (1.0, 0.06, 0.5), AHSAP_A)
    m.kutu((0, 0.115, 1.75), (0.7, 0.02, 0.22), "D13.5")


def yon_direk(m):
    m.kutu((0, 0, 1.2), (0.12, 0.12, 2.4), AHSAP_K)
    for i, (a, renk) in enumerate(((0.3, "D13.0"), (-0.9, "D13.5"), (2.0, "D13.2"))):
        c, s = math.cos(a), math.sin(a)
        m.kutu((c * 0.45, s * 0.45, 2.1 - i * 0.32), (0.9, 0.05, 0.22), renk, don_z=a)


def fici(m):
    m.silindir((0, 0, 0.45), 0.34, 0.9, AHSAP_A, kenar=8)
    for z in (0.15, 0.75):
        m.silindir((0, 0, z), 0.36, 0.06, METAL_K, kenar=8, kapak=False)
    m.carpisma_kutu((0, 0, 0.45), (0.7, 0.7, 0.9))


def sandik(m):
    m.kutu((0, 0, 0.35), (0.8, 0.6, 0.7), AHSAP_A)
    for z in (0.1, 0.6):
        m.kutu((0, 0, z), (0.84, 0.64, 0.08), AHSAP_K)
    m.carpisma_kutu((0, 0, 0.35), (0.8, 0.6, 0.7))


def koli(m):
    m.kutu((0, 0, 0.2), (0.5, 0.4, 0.4), "D5.7")
    m.kutu((0, 0, 0.41), (0.5, 0.08, 0.02), "D5.3")


def palet(m):
    m.kutu((0, 0, 0.13), (1.2, 1.0, 0.04), GRI_AHSAP)
    for x in (-0.5, 0, 0.5):
        m.kutu((x, 0, 0.055), (0.12, 1.0, 0.11), GRI_AHSAP_K)


def cicek_kasasi(m, renk="D12.2"):
    m.kutu((0, 0, 0.15), (0.9, 0.3, 0.3), "D8.12")
    for i in range(5):
        m.kutu((-0.36 + i * 0.18, 0, 0.36), (0.14, 0.14, 0.12), renk if i % 2 == 0 else "D1.3", don_z=i * 0.4)


def masa(m):
    m.silindir((0, 0, 0.74), 0.45, 0.05, BEYAZ, kenar=8)
    m.silindir((0, 0, 0.37), 0.05, 0.72, METAL_K, kenar=5)
    m.silindir((0, 0, 0.02), 0.25, 0.04, METAL_K, kenar=6)


def sandalye(m):
    for x in (-0.18, 0.18):
        for y in (-0.18, 0.18):
            m.kutu((x, y, 0.22), (0.04, 0.04, 0.44), KIZIL)
    m.kutu((0, 0, 0.46), (0.42, 0.42, 0.04), KIZIL)
    m.kutu((0, -0.19, 0.72), (0.42, 0.04, 0.48), KIZIL)


def semsiye(m, renk1="D13.0", renk2="D13.7"):
    m.silindir((0, 0, 1.15), 0.04, 2.3, BEYAZ, kenar=5)
    yuz = m.silindir((0, 0, 2.15), 1.4, 0.45, renk1, kenar=8, ust_yaricap=0.05, kapak=True)
    for i, f in enumerate(sorted([f for f in yuz if f.normal.z > 0.1 and len(f.verts) == 4],
                                 key=lambda f: math.atan2(f.calc_center_median().y, f.calc_center_median().x))):
        if i % 2:
            m._boya([f], renk2)


def merdiven(m):
    for x in (-0.25, 0.25):
        m.kutu((x, 0, 1.25), (0.06, 0.06, 2.5), AHSAP, don_z=0)
    for i in range(7):
        m.kutu((0, 0, 0.3 + i * 0.32), (0.5, 0.05, 0.05), AHSAP)


def kova(m):
    m.silindir((0, 0, 0.17), 0.15, 0.34, METAL, kenar=8, ust_yaricap=0.18)
    m.kutu((0, 0, 0.4), (0.34, 0.02, 0.02), METAL_K)


# ================================================================ Faz 7 · İnce ve hareketli
def ip_hatti(m, L, sarkma, z, nesneler):
    n = 8
    noktalar = [Vector((-L / 2 + L * i / n, 0, z - sarkma * (1 - (2 * i / n - 1) ** 2))) for i in range(n + 1)]
    for a, b in zip(noktalar, noktalar[1:]):
        dal(m, a, b, 0.015, 0.015, "D7.5", kenar=3)
    for x in (-L / 2, L / 2):
        m.kutu((x, 0, z / 2), (0.1, 0.1, z), AHSAP_K)
    for i, (renk, gen, yuk) in enumerate(nesneler):
        t = (i + 1) / (len(nesneler) + 1)
        x = -L / 2 + L * t
        zz = z - sarkma * (1 - (2 * t - 1) ** 2)
        yield x, zz, renk, gen, yuk


def camasir_ipi(m):
    renkler = [("D13.7", 0.5, 0.6), ("D13.11", 0.4, 0.7), ("D13.9", 0.6, 0.4), ("D13.2", 0.5, 0.5), ("D13.7", 0.7, 0.5)]
    for x, z, renk, gen, yuk in ip_hatti(m, 6.0, 0.35, 2.4, renkler):
        m.kutu((x, 0, z - yuk / 2), (gen, 0.02, yuk), renk)


def sus_ipi(m):
    renk = ["D13.0", "D13.2", "D13.5", "D13.3", "D13.9", "D13.1"]
    nes = [(renk[i % 6], 0.35, 0.45) for i in range(12)]
    for x, z, r, gen, yuk in ip_hatti(m, 12.0, 0.8, 6.0, nes):
        m.ince_levha([(x - gen / 2, 0, z), (x + gen / 2, 0, z), (x, 0, z - yuk)], r, kalinlik=0.02)


def bayrak_direk(m, renk="D13.0"):
    m.silindir((0, 0, 3.0), 0.06, 6.0, BEYAZ, kenar=6)
    m.kure((0, 0, 6.05), 0.1, PIRINC, bolum=1)
    m.kutu((0.65, 0, 5.4), (1.2, 0.03, 0.8), renk)
    m.carpisma_kutu((0, 0, 3.0), (0.15, 0.15, 6.0))


def tente(m, renk1="D13.0", renk2="D13.7", gen=4.0):
    for i in range(8):
        x = -gen / 2 + gen * (i + 0.5) / 8
        m.ince_levha([(x - gen / 16, 0, 0), (x + gen / 16, 0, 0), (x + gen / 16, 1.3, -0.5), (x - gen / 16, 1.3, -0.5)],
                     renk1 if i % 2 else renk2, kalinlik=0.03)
    for x in (-gen / 2, gen / 2):
        m.kutu((x, 0.65, -0.25), (0.03, 1.4, 0.03), METAL_K, don_z=0)


def bisiklet(m, renk="D13.5"):
    for y in (-0.5, 0.5):
        simit(m, (0, y, 0.33), 0.3, 0.03, "D13.8", n=10, k=3)
    dal(m, (0, -0.5, 0.33), (0, 0.0, 0.75), 0.025, 0.025, renk, kenar=4)
    dal(m, (0, 0.0, 0.75), (0, 0.45, 0.8), 0.025, 0.025, renk, kenar=4)
    dal(m, (0, 0.5, 0.33), (0, 0.45, 0.9), 0.025, 0.025, renk, kenar=4)
    dal(m, (0, -0.5, 0.33), (0, 0.0, 0.33), 0.025, 0.025, renk, kenar=4)
    dal(m, (0, 0.0, 0.33), (0, 0.0, 0.75), 0.025, 0.025, renk, kenar=4)
    m.kutu((0, -0.05, 0.82), (0.12, 0.25, 0.05), "D13.8")
    m.kutu((0, 0.45, 0.92), (0.45, 0.03, 0.03), METAL_K)
    m.kutu((0, 0.62, 0.65), (0.3, 0.22, 0.18), "D5.7")    # sepet


def hamak(m):
    for x in (-1.6, 1.6):
        m.kutu((x, 0, 0.9), (0.14, 0.14, 1.8), AHSAP)
    yuz = []
    for i in range(6):
        x0, x1 = -1.4 + i * 2.8 / 6, -1.4 + (i + 1) * 2.8 / 6
        z0 = 1.4 - 0.7 * (1 - (x0 / 1.4) ** 2)
        z1 = 1.4 - 0.7 * (1 - (x1 / 1.4) ** 2)
        m.ince_levha([(x0, -0.4, z0), (x1, -0.4, z1), (x1, 0.4, z1), (x0, 0.4, z0)], "D13.1" if i % 2 else "D13.2",
                      kalinlik=0.03)


def ucurtma(m, renk1="D13.0", renk2="D13.2"):
    m.ince_levha([(0, 0, 0.9), (0.5, 0, 0.2), (0, 0, 0)], renk1, kalinlik=0.02)
    m.ince_levha([(0, 0, 0.9), (0, 0, 0), (-0.5, 0, 0.2)], renk2, kalinlik=0.02)
    dal(m, (0, 0, 0), (0.1, 0, -1.6), 0.01, 0.01, "D7.5", kenar=3)
    for i in range(3):
        m.kutu((0.05 + i * 0.02, 0, -0.4 - i * 0.4), (0.15, 0.02, 0.08), (renk1, renk2)[i % 2], don_z=0.6)


# ================================================================ Faz 8 · Oynanış nesneleri
def konma_halkasi(m):
    """Teslim noktası: kapı önünde yere yatık parlak halka (konma)."""
    simit(m, (0, 0, 0.06), 1.5, 0.08, "D14.2", n=20, k=4, eksen="z")
    for i in range(4):
        a = i * math.pi / 2
        m.kutu((math.cos(a) * 1.5, math.sin(a) * 1.5, 0.1), (0.25, 0.25, 0.05), "D14.0", don_z=a)


def gecis_halkasi(m, renk="D14.2"):
    simit(m, (0, 0, 3.4), 3.0, 0.22, renk, n=20, k=6, eksen="y")


def buhar_halkasi(m):
    simit(m, (0, 0, 0), 4.0, 0.9, "D7.0", n=16, k=6, eksen="z")
    for i in range(6):
        a = i * math.pi / 3
        m.kure((math.cos(a) * 4.0, math.sin(a) * 4.0, 0.5), 0.8, "D7.1", bolum=1, olcek=(1, 1, 0.7))


def balon(m, renk="D13.0"):
    yuz = m.kure((0, 0, 1.6), 0.45, renk, bolum=2, olcek=(1, 1, 1.2))
    m.silindir((0, 0, 1.05), 0.07, 0.1, renk, kenar=5, ust_yaricap=0.02)
    dal(m, (0, 0, 1.0), (0.08, 0, 0.0), 0.008, 0.008, "D7.5", kenar=3)


def pip_bayragi(m):
    m.silindir((0, 0, 0.9), 0.03, 1.8, AHSAP_K, kenar=5)
    m.ince_levha([(0, 0, 1.75), (0.7, 0, 1.55), (0, 0, 1.35)], "D13.0", kalinlik=0.02)
    yildiz = []
    for i in range(10):
        a = math.pi / 2 + i * math.pi / 5
        r = 0.11 if i % 2 == 0 else 0.045
        yildiz.append((0.25 + math.cos(a) * r, 0.02, 1.55 + math.sin(a) * r))
    for i in range(0, 10, 2):
        m.ince_levha([yildiz[i - 1], yildiz[i], yildiz[(i + 1) % 10]], "D14.0", kalinlik=0.015)
    m.ince_levha([yildiz[1], yildiz[3], yildiz[5], yildiz[7], yildiz[9]], "D14.0", kalinlik=0.015)


def kartpostal(m):
    m.kutu((0, 0, 0.0), (0.6, 0.02, 0.4), "D14.3")
    m.kutu((-0.12, 0.012, 0.0), (0.3, 0.01, 0.28), "D13.4")
    m.kutu((0.2, 0.012, 0.11), (0.1, 0.01, 0.12), "D13.0")


def can(m):
    """Adres eşyası: kapı yanında asılı pirinç çan."""
    m.kutu((0, -0.05, 0.3), (0.06, 0.1, 0.6), AHSAP_K)
    m.kutu((0, 0.2, 0.55), (0.05, 0.5, 0.05), METAL_K)
    m.silindir((0, 0.38, 0.32), 0.17, 0.3, PIRINC, kenar=8, ust_yaricap=0.08)
    m.kure((0, 0.38, 0.16), 0.04, PIRINC, bolum=1)


def balik_tabela(m):
    """Adres eşyası: asılı balık biçimli tabela."""
    m.kutu((0, 0.3, 0.6), (0.05, 0.6, 0.05), METAL_K)
    govde = [(0, 0.55, 0.35), (0.0, 0.25, 0.48), (0, -0.05, 0.35), (0, 0.25, 0.22)]
    m.ince_levha([(p[1] - 0.3, 0, p[2]) for p in govde], "D13.4", kalinlik=0.04)
    m.ince_levha([(-0.32, 0, 0.35), (-0.5, 0, 0.47), (-0.5, 0, 0.23)], "D13.11", kalinlik=0.04)


def buyuk_saksi(m, renk="D12.8"):
    m.silindir((0, 0, 0.35), 0.38, 0.7, "D8.12", kenar=8, ust_yaricap=0.48)
    m.silindir((0, 0, 0.72), 0.5, 0.08, "D8.13", kenar=8)
    for k in range(5):
        a = k * 1.25
        m.kure((math.cos(a) * 0.25, math.sin(a) * 0.25, 0.95), 0.25, "D1.2", bolum=1)
        m.kutu((math.cos(a) * 0.32, math.sin(a) * 0.32, 1.15), (0.12, 0.12, 0.1), renk)
    m.carpisma_kutu((0, 0, 0.5), (0.9, 0.9, 1.0))


def mektup(m):
    m.kutu((0, 0, 0.01), (0.32, 0.22, 0.02), BEYAZ)
    m.ince_levha([(-0.16, 0.11, 0.022), (0.16, 0.11, 0.022), (0, -0.02, 0.022)], "D7.2", kalinlik=0.005)
    m.kutu((0, -0.02, 0.026), (0.05, 0.05, 0.01), "D13.0")


def mantar_pano(m):
    for x in (-0.9, 0.9):
        m.kutu((x, 0, 0.9), (0.1, 0.1, 1.8), AHSAP_K)
    m.kutu((0, 0, 1.3), (1.8, 0.08, 1.0), "D3.4")
    m.kutu((0, 0, 1.3), (1.9, 0.06, 1.1), AHSAP_K)
    for i, (x, z, r) in enumerate(((-0.5, 1.5, "D7.1"), (0.1, 1.4, "D13.2"), (0.55, 1.55, "D13.11"), (-0.2, 1.05, "D13.9"),
                                   (0.5, 1.1, "D7.1"))):
        m.kutu((x, 0.05, z), (0.3, 0.02, 0.24), r, don_z=0)
        m.kutu((x, 0.065, z + 0.09), (0.04, 0.01, 0.04), "D13.0")
    m.carpisma_kutu((0, 0, 0.9), (2.0, 0.2, 1.8))


def teslimat_panosu(m):
    """Cargo Yard teslimat panosu: büyük kara tahta, bölmeli, sembol kartları."""
    for x in (-1.6, 1.6):
        m.kutu((x, 0, 1.2), (0.14, 0.14, 2.4), AHSAP_K)
    m.kutu((0, 0, 1.6), (3.2, 0.1, 1.5), "D13.12")
    m.kutu((0, 0, 1.6), (3.3, 0.08, 1.6), AHSAP)
    for i in range(3):
        for j in range(2):
            m.kutu((-1.0 + i * 1.0, 0.06, 1.95 - j * 0.65), (0.7, 0.02, 0.45), ("D7.1", "D13.2", "D13.11")[(i + j) % 3])
    m.kutu((0, 0, 2.55), (3.4, 0.4, 0.12), "D8.3")
    m.carpisma_kutu((0, 0, 1.2), (3.4, 0.3, 2.6))


def dalga(m):
    """Engel dalgası: 20 m genişlik, kıvrık tepeli fasetli su duvarı (+Y'ye ilerler)."""
    bm = m.bm
    W = 20.0
    kesit = [(-3.0, 0.0), (-1.5, 2.0), (0.0, 4.2), (1.2, 5.8), (2.6, 6.2), (3.4, 5.4), (3.0, 4.5)]
    n = 8
    sira = []
    for i in range(n + 1):
        x = -W / 2 + W * i / n
        k = 1 - 0.55 * abs(2 * i / n - 1) ** 2
        sira.append([bm.verts.new((x, y, z * k)) for y, z in kesit])
    yuzler = []
    for a, b in zip(sira, sira[1:]):
        for j in range(len(kesit) - 1):
            yuzler.append(bm.faces.new([a[j], b[j], b[j + 1], a[j + 1]]))
    for f in yuzler:
        z = f.calc_center_median().z
        m._boya([f], "D9.12" if z < 2.0 else ("D9.13" if z < 4.6 else "D7.0"))
    m.carpisma_kabuk([v.co for s in sira for v in s])


# ---------------------------------------------------------------- Liste
D = {
    # Faz 7 · tekneler
    "SandalKus01": sandal, "SandalKus02": lambda m: sandal(m, "D13.3"),
    "YelkenliKus01": yelkenli, "BalikciTekne01": balikci_tekne,
    "BalikciTekne02": lambda m: balikci_tekne(m, "D9.2", "D7.13", "D13.0"), "MavnaKus01": mavna,
    "TheDaisy01": daisy, "AvciTekne01": avci_tekne, "ProjektorKonisi01": projektor_konisi,
    # köprü, çit, duvar
    "TasKopru01": tas_kopru, "AhsapKopru01": ahsap_kopru, "CitAhsap01": cit_ahsap, "CitBeyaz01": cit_beyaz,
    "TasDuvar01": tas_duvar, "BahceKapisi01": bahce_kapisi, "Cardak01": cardak,
    # sokak
    "Bank01": bank, "SokakLambasi01": sokak_lambasi, "DuvarFeneri01": duvar_feneri, "CopKutusu01": cop_kutusu,
    "Tabela01": tabela, "YonDirek01": yon_direk, "Fici01": fici, "Sandik01": sandik, "Koli01": koli,
    "Palet01": palet, "CicekKasasi01": cicek_kasasi, "Masa01": masa, "Sandalye01": sandalye,
    "Semsiye01": semsiye, "Merdiven01": merdiven, "Kova01": kova,
    # ince ve hareketli
    "CamasirIpi01": camasir_ipi, "SusIpi01": sus_ipi, "BayrakDirek01": bayrak_direk, "Tente01": tente,
    "Bisiklet01": bisiklet, "Hamak01": hamak, "Ucurtma01": ucurtma,
    # Faz 8 · oynanış
    "KonmaHalkasi01": konma_halkasi, "GecisHalkasi01": gecis_halkasi, "BuharHalkasi01": buhar_halkasi,
    "BalonKirmizi01": balon, "BalonSari01": lambda m: balon(m, "D13.2"), "BalonMavi01": lambda m: balon(m, "D13.5"),
    "PipBayragi01": pip_bayragi, "Kartpostal01": kartpostal, "AdresCan01": can, "AdresBalik01": balik_tabela,
    "AdresSaksi01": buyuk_saksi, "Mektup01": mektup, "MantarPano01": mantar_pano,
    "TeslimatPanosu01": teslimat_panosu, "Dalga01": dalga,
}


def uret_hepsi(cikti_kok, filtre=""):
    say = 0
    for ad, f in D.items():
        if filtre and not ad.startswith(filtre):
            continue
        try:
            m = Model(ad, palet="dunya")
            f(m)
            m.bitir(os.path.join(cikti_kok, ad), TARIH)
            say += 1
        except Exception as e:
            import traceback
            print("HATA", ad, e)
            traceback.print_exc()
    print("BITTI", say)


if __name__ == "__main__":
    arg = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    uret_hepsi(arg[0] if arg else r"C:\Users\SafaMaras\Documents\Others\Storky-Others\Varliklar",
               arg[1] if len(arg) > 1 else "")
