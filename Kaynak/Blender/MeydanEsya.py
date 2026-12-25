# Storky · Bahçe ve meydan eşyaları, yeni ağaçlar, bayraklar, buğday tarlası (Oturum 37, M2).
# Çalıştırma: blender -b --factory-startup -P MeydanEsya.py -- [ad ...] [--onizlemesiz]
exec(open(r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\Kaynak\Blender\KaliteKiti.py", encoding="utf-8").read())
from mathutils.geometry import delaunay_2d_cdt, intersect_point_tri_2d

KOSE = [((0.75, 1, 0.45), 1.1), ((-1, -0.75, 0.6), 1.1), ((0.1, 1, 0.12), 1.0)]


# ---------------------------------------------------------------- Yardımcılar
def tepe(n, c, r, ton, olcek=(1, 1, 1), bol=2, oynat=0.1, tohum=1):
    """Yaprak kümesi: alt yüzler koyu, üst yüzler açık. Altı düzleşir."""
    g = random.Random(tohum)
    vs, fs = [], []
    q = bmesh.new()
    bmesh.ops.create_icosphere(q, subdivisions=bol, radius=1.0)
    q.verts.ensure_lookup_table()
    for v in q.verts:
        k = r * (1 + g.uniform(-oynat, oynat))
        vs.append((c[0] + v.co.x * k * olcek[0], c[1] + v.co.y * k * olcek[1], c[2] + max(v.co.z, -0.62) * k * olcek[2]))
    fs = [[v.index for v in f.verts] for f in q.faces]
    q.free()

    def renk(i):
        a, b, d = (Vector(vs[k]) for k in fs[i])
        z = (b - a).cross(d - a).normalized().z
        return ton[0] if z < -0.2 else (ton[2] if z > 0.5 else ton[1])
    n.ag(vs, fs, renk, kapali=False)


def egri(p0, p1, p2, m):
    """İkinci derece eğri: gövdenin kırılmadan kıvrılması için."""
    A, K, Z = Vector(p0), Vector(p1), Vector(p2)
    return [A * (1 - t) ** 2 + K * 2 * t * (1 - t) + Z * t * t for t in (i / m for i in range(m + 1))]


def kup_cali(n, c, r, tohum, ton=("D1.1", "D1.2", "D1.3"), bol=2):
    tepe(n, c, r, ton, (1, 1, 0.92), bol, 0.07, tohum)


# ---------------------------------------------------------------- Şezlong
@model
def Sezlong01():
    """Ahşap çıtalı, arkalığı kalkık şezlong; mavi beyaz minder. Yüzü (ayak ucu) +Y. 1,95 x 0,66 m."""
    n = Nesne("Sezlong01", 51)
    W, T = 0.66, "D3.4"
    zt = 0.34
    bas = Vector((0, -0.30, zt))                                         # arkalık menteşesi
    for s in (-1, 1):
        n.kutu((s * (W / 2 - 0.03), 0.05, zt - 0.05), (0.06, 1.95, 0.09), "D3.3")
        for y in (0.88, -0.78):
            n.kutu((s * (W / 2 - 0.03), y, (zt - 0.09) / 2), (0.07, 0.08, zt - 0.09), "D3.2", alt=False)
    for i in range(8):
        n.kutu((0, 0.96 - i * 0.165, zt + 0.012), (W, 0.12, 0.03), (T, "D3.5")[i % 2])
    a = math.radians(38)
    e = Vector((0, -math.cos(a), math.sin(a)))
    with n.yer(bas, (-38, 0, 0)):                                        # arkalık: yerel -Y boyunca uzanır
        for s in (-1, 1):
            n.kutu((s * (W / 2 - 0.05), -0.36, 0.0), (0.05, 0.74, 0.05), "D3.3")
        for i in range(4):
            n.kutu((0, -0.07 - i * 0.19, 0.035), (W, 0.14, 0.03), (T, "D3.5")[i % 2])
        for i in range(5):                                               # minder şeritleri
            n.kutu((0, -0.075 - i * 0.142, 0.085), (W - 0.08, 0.142, 0.07), ("D13.5", "D13.7")[i % 2], alt=False)
        n.kutu((0, -0.62, 0.155), (0.44, 0.2, 0.08), "D13.7", pah=0.03)
    for i in range(9):
        n.kutu((0, 0.96 - i * 0.142, zt + 0.062), (W - 0.08, 0.142, 0.07), ("D13.7", "D13.5")[i % 2], alt=False)
    m = bas + e * 0.6
    for s in (-1, 1):                                                    # arkalık desteği
        n.boru([(s * 0.2, m.y, m.z - 0.02), (s * 0.2, m.y + 0.18, zt - 0.05)], 0.02, "D3.2", 4)
    n.bitir("Esya", KOSE, True)


# ---------------------------------------------------------------- Sandalye çeşitleri (Oturum 39)
# Hepsi leylek ve insan için ortak boy: oturma 0,45 m. Yüz +Y (oturan +Y'ye bakar), sırtlık -Y'de.
def bistro_sandalye(n, renk="D9.2", koyu="D9.1"):
    """Kıvrık demir ayaklı, delikli sırtlı kahve sandalyesi."""
    n.torna([(0.0, 0.435), (0.19, 0.435), (0.205, 0.45), (0.19, 0.468), (0, 0.472)], [koyu, renk, renk, renk], 10, acik=True)
    for sx in (-1, 1):
        n.boru([(sx * 0.13, 0.13, 0.44), (sx * 0.18, 0.2, 0.0)], 0.014, koyu, 4)
        n.boru([(sx * 0.19, -0.24, 0.0), (sx * 0.15, -0.15, 0.45), (sx * 0.165, -0.22, 0.78), (sx * 0.1, -0.245, 0.9), (0, -0.25, 0.935)], 0.015, koyu, 4)
    n.halka(0.135, 0.155, 0.2, 0.22, koyu, 10)
    for z, w in ((0.64, 0.155), (0.76, 0.16)):
        y = -0.15 - 0.07 * (z - 0.45) / 0.33
        n.kutu((0, y, z), (w * 2, 0.018, 0.055), renk)
    n.kutu((0, -0.215, 0.7), (0.05, 0.016, 0.34), renk)


def hasir_sandalye(n, cerceve="D3.4", hasir="D5.8"):
    """Yuvarlatılmış sırtlı, hasır oturaklı ahşap sandalye."""
    for sx in (-1, 1):
        n.boru([(sx * 0.185, 0.18, 0), (sx * 0.175, 0.17, 0.44)], 0.02, cerceve, 5)
        n.boru([(sx * 0.19, -0.21, 0), (sx * 0.175, -0.17, 0.44), (sx * 0.185, -0.22, 0.86)], 0.021, cerceve, 5)
        n.kutu((sx * 0.182, -0.01, 0.2), (0.022, 0.36, 0.022), cerceve)
    n.kutu((0, 0.176, 0.26), (0.35, 0.022, 0.022), cerceve)
    n.kutu((0, 0.0, 0.445), (0.41, 0.4, 0.05), cerceve, pah=0.015)
    for i, (a, b) in enumerate((((-0.17, -0.165), (0.17, -0.165)), ((0.17, -0.165), (0.17, 0.165)), ((0.17, 0.165), (-0.17, 0.165)), ((-0.17, 0.165), (-0.17, -0.165)))):
        n.ag([(*a, 0.474), (*b, 0.474), (0, 0, 0.462)], [(0, 1, 2)], (hasir, "D5.7")[i % 2], kapali=False)   # örgü dört üçgen
    for z, k in ((0.84, 0.03), (0.72, 0.024), (0.6, 0.02)):
        y = -0.17 - 0.05 * (z - 0.44) / 0.42
        n.boru([(-0.18, y, z), (-0.09, y - 0.03, z + 0.012), (0.09, y - 0.03, z + 0.012), (0.18, y, z)], 1.0, cerceve, kesit=[(-0.012, -k), (0.012, -k), (0.012, k), (-0.012, k)], yukari=(0, 0, 1))


@model
def Sandalye02():
    """Hasır oturaklı ahşap sandalye."""
    n = Nesne("Sandalye02", 61)
    hasir_sandalye(n)
    n.bitir("Esya", KOSE, True)


@model
def Sandalye03():
    """Mavi demir kahve sandalyesi."""
    n = Nesne("Sandalye03", 62)
    bistro_sandalye(n)
    n.bitir("Esya", KOSE, True)


@model
def Tabure01():
    """Üç ayaklı, minderli yuvarlak tabure."""
    n = Nesne("Tabure01", 63)
    for i in range(3):
        a = 2 * math.pi * i / 3 + 0.5
        n.boru([(math.cos(a) * 0.12, math.sin(a) * 0.12, 0.4), (math.cos(a) * 0.19, math.sin(a) * 0.19, 0)], 0.022, "D3.3", 5)
    n.halka(0.13, 0.15, 0.17, 0.19, "D3.2", 9)
    n.torna([(0, 0.39), (0.18, 0.39), (0.19, 0.43), (0.18, 0.44)], ["D3.2", "D3.4", "D3.5"], 10, acik=True)
    n.torna([(0.17, 0.435), (0.185, 0.47), (0.15, 0.5), (0, 0.505)], ["D13.2", "D13.0", "D13.2"], 10, acik=True)
    n.bitir("Esya", KOSE, True)


@model
def KafeMasasi02():
    """İki kişilik kahve masası: mermer tabla, demir ayak, birbirine bakan ama hafif dönük iki mavi sandalye. Şemsiyesiz."""
    n = Nesne("KafeMasasi02", 64)
    n.torna([(0, 0.7), (0.34, 0.7), (0.36, 0.715), (0.36, 0.735), (0.34, 0.75), (0, 0.75)], ["D11.1", "D7.5", "D7.5", "D7.6", "D7.5"], 12, acik=True)
    n.silindir((0, 0, 0.05), (0, 0, 0.7), 0.028, "D11.1", 6, kapak=(False, False))
    for i in range(3):
        a = 2 * math.pi * i / 3 + 0.3
        n.boru([(0, 0, 0.16), (math.cos(a) * 0.14, math.sin(a) * 0.14, 0.12), (math.cos(a) * 0.26, math.sin(a) * 0.26, 0.01)], 0.02, "D11.1", 4)
    for (x, y, d) in ((0.05, -0.66, 8), (-0.1, 0.7, 197)):
        with n.yer((x, y, 0), (0, 0, d)):
            bistro_sandalye(n)
    n.torna([(0.035, 0.75), (0.05, 0.83), (0.04, 0.83), (0, 0.78)], "D7.5", 8, (0.14, -0.1, 0), acik=True)
    n.torna([(0.05, 0.75), (0.035, 0.86), (0, 0.86)], ["D9.2", "D9.2"], 7, (-0.08, 0.12, 0), acik=True)
    for i in range(3):
        a = i * 2.1
        n.kure((-0.08 + math.cos(a) * 0.035, 0.12 + math.sin(a) * 0.035, 0.92), 0.036, ("D12.0", "D12.2", "D12.1")[i], 1)
    n.bitir("Esya", KOSE, True)


@model
def KafeMasasi03():
    """Dört kişilik meyhane masası: kareli örtülü ahşap masa, dört hasır sandalye; biri geri çekilmiş."""
    n = Nesne("KafeMasasi03", 65)
    for sx in (-1, 1):
        for sy in (-1, 1):
            n.kutu((sx * 0.4, sy * 0.4, 0.35), (0.06, 0.06, 0.7), "D3.3", alt=False)
    n.kutu((0, 0, 0.715), (0.94, 0.94, 0.04), "D3.4")
    for i in range(4):
        for j in range(4):
            n.kutu((-0.36 + 0.24 * i, -0.36 + 0.24 * j, 0.742), (0.24, 0.24, 0.014), ("D13.0", "D7.5")[(i + j) % 2], alt=False)
    for s, d in ((1, 0), (-1, 180), (1, 90), (-1, 270)):                  # örtünün sarkan kenarı
        with n.yer((0, 0, 0), (0, 0, d)):
            for i in range(4):
                n.kutu((-0.36 + 0.24 * i, 0.484, 0.655), (0.24, 0.012, 0.18), ("D7.5", "D13.0")[i % 2])
    for (x, y, d) in ((0.04, -0.74, -4), (-0.06, 0.92, 168), (-0.76, 0.03, -96), (0.78, -0.05, 84)):
        with n.yer((x, y, 0), (0, 0, d)):
            hasir_sandalye(n)
    n.torna([(0.05, 0.75), (0.06, 0.86), (0.028, 0.93), (0.028, 1.0), (0, 1.0)], "D1.1", 7, (0.1, 0.08, 0), acik=True)
    n.torna([(0.1, 0.75), (0.13, 0.775), (0, 0.765)], ["D7.5", "D7.6"], 9, (-0.2, -0.18, 0), acik=True)
    for (x, y) in ((0.22, -0.2), (-0.14, 0.26)):
        n.torna([(0.03, 0.75), (0.036, 0.83), (0, 0.8)], "D9.10", 6, (x, y, 0), acik=True)
    n.bitir("Esya", KOSE, True)


# ---------------------------------------------------------------- Direkli posta kutusu
@model
def PostaKutusu03():
    """Ev önü posta kutusu: ahşap direk üstünde yuvarlak sırtlı küçük kutu, sarı bayrakçık. Kapağı +Y."""
    n = Nesne("PostaKutusu03", 52)
    n.kutu((0, 0, 0.44), (0.085, 0.085, 1.08), "D3.3", alt=False)
    n.kutu((0, -0.01, 0.99), (0.16, 0.36, 0.04), "D3.4")
    n.boru([(0, 0.0, 0.74), (0, 0.13, 0.97)], 0.022, "D3.2", 4)
    w, h, k = 0.115, 0.13, 6
    P = [(w, 0), (w, h)] + [(math.cos(math.pi * i / k) * w, h + math.sin(math.pi * i / k) * w) for i in range(1, k)] + [(-w, h), (-w, 0)]
    n.prizma(P, 0.42, "D13.5", eksen='y', c=(0, -0.01, 1.01))
    B = [(a * 1.1, (b - 0.1) * 1.08 + 0.1) for a, b in P]
    n.prizma(B, 0.03, "D9.2", eksen='y', c=(0, 0.205, 1.01))
    n.kutu((0, 0.235, 1.17), (0.05, 0.035, 0.02), "D11.10")
    n.kutu((0.12, -0.02, 1.2), (0.015, 0.02, 0.2), "D11.1")              # bayrakçık
    n.kutu((0.12, -0.065, 1.27), (0.011, 0.11, 0.07), "D13.2")
    n.bitir("Esya", KOSE, True)


# ---------------------------------------------------------------- Demir çit ve giriş kemeri
def mizrak(n, x, z0, z1, r, h, uc=0.09, k=3):
    P = [(x + math.cos(2 * math.pi * i / k + math.pi / 2) * r, math.sin(2 * math.pi * i / k + math.pi / 2) * r) for i in range(k)]
    V = [(a, b, z0) for a, b in P] + [(a, b, z1) for a, b in P] + [(x, 0, z1 + uc)]
    F = [(i, (i + 1) % k, k + (i + 1) % k, k + i) for i in range(k)] + [(k + i, k + (i + 1) % k, 2 * k) for i in range(k)]
    n.ag(V, F, h, kapali=False)


@model
def DemirCit01():
    """Yüksek demir çit panosu: 4 m, 1,75 m. Direk başta (x=-2); panolar yan yana eklenir. Çok tekrarlandığı için sade."""
    n = Nesne("DemirCit01", 53)
    n.kutu((-1.97, 0, 0.88), (0.07, 0.07, 1.86), "D11.0", alt=False)
    n.ag([(-2.035, -0.065, 1.81), (-1.905, -0.065, 1.81), (-1.905, 0.065, 1.81), (-2.035, 0.065, 1.81), (-1.97, 0, 1.93)],
         [(0, 1, 4), (1, 2, 4), (2, 3, 4), (3, 0, 4), (3, 2, 1, 0)], "D11.9")
    for z in (0.22, 1.42):
        n.ag([(x, y, z + dz) for x in (-1.94, 2.0) for y, dz in ((-0.02, -0.025), (0.02, -0.025), (0.02, 0.025), (-0.02, 0.025))],
             [(0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], "D11.1")
    m = 13
    for i in range(m):
        mizrak(n, -1.97 + 4.0 * (i + 1) / (m + 1), 0.08, 1.62, 0.022, "D11.1")
    n.c_kutu((0, 0, 0.9), (4.0, 0.1, 1.8))
    n.bitir("Esya", KOSE, True)


@model
def GirisKemeri01():
    """Bahçe girişi: iki taş baba, üstünde hafif kavisli demir kemer ve isimlik levhası. Kapısızdır. Açıklık 1,5 m."""
    n = Nesne("GirisKemeri01", 54)
    for s in (-1, 1):
        x = s * 0.94
        n.kutu((x, 0, 0.02), (0.46, 0.46, 0.34), "D6.3", alt=False)
        n.kutu((x, 0, 1.0), (0.38, 0.38, 1.62), "D7.5", alt=False)
        n.kutu((x, 0, 1.86), (0.48, 0.48, 0.1), "D6.10")
        n.ag([(x - 0.2, -0.2, 1.91), (x + 0.2, -0.2, 1.91), (x + 0.2, 0.2, 1.91), (x - 0.2, 0.2, 1.91), (x, 0, 2.06)],
             [(0, 1, 4), (1, 2, 4), (2, 3, 4), (3, 0, 4), (3, 2, 1, 0)], "D6.10")
        n.kutu((x, 0.2, 1.42), (0.13, 0.05, 0.2), "D11.9")                # küçük fener plakası
    def yay(z0, yuk, r, m=8):
        n.boru([(-0.94 + 1.88 * i / m, 0, z0 + yuk * math.sin(math.pi * i / m)) for i in range(m + 1)], r, "D11.1", 4)
    yay(2.02, 0.46, 0.035)
    yay(1.94, 0.22, 0.025)
    for i in (1, 2, 6, 7):
        t = math.sin(math.pi * i / 8)
        x = -0.94 + 1.88 * i / 8
        n.kutu((x, 0, (2.02 + 0.46 * t + 1.94 + 0.22 * t) / 2), (0.03, 0.03, 0.08 + 0.24 * t), "D11.1")
    n.kutu((0, 0, 2.33), (0.74, 0.07, 0.24), "D9.2", pah=0.02)
    n.kutu((0, 0, 2.33), (0.62, 0.095, 0.14), "D7.5")
    n.kure((0, 0, 2.56), 0.06, "D11.10", 1)
    n.c_kutu((-0.94, 0, 0.95), (0.44, 0.44, 1.9))
    n.c_kutu((0.94, 0, 0.95), (0.44, 0.44, 1.9))
    n.bitir("Esya", KOSE, True)


# ---------------------------------------------------------------- Saksılar ve oturma duvarı
@model
def KapiSaksisi01():
    """Kapı önü saksısı: toprak saksıda yuvarlak şimşir. 0,46 x 0,9 m."""
    n = Nesne("KapiSaksisi01", 55)
    n.torna([(0.15, 0), (0.2, 0.3), (0.235, 0.3), (0.235, 0.38), (0.195, 0.38), (0.185, 0.33), (0, 0.33)],
            ["D8.1", "D8.2", "D8.2", "D8.2", "D8.0", "D4.1"], 8, acik=True)
    n.silindir((0, 0, 0.33), (0, 0, 0.6), 0.025, "D3.2", 4)
    kup_cali(n, (0, 0, 0.66), 0.235, 5)
    n.bitir("Esya", KOSE, True)


@model
def KapiSaksisi02():
    """Kapı önü saksısı: beyaz kare saksıda sardunya. 0,42 x 0,75 m."""
    n = Nesne("KapiSaksisi02", 56)
    n.kutu((0, 0, 0.17), (0.32, 0.32, 0.34), "D7.5", alt=False, konik=(1.15, 1.15))
    n.kutu((0, 0, 0.355), (0.42, 0.42, 0.06), "D7.5")
    n.kutu((0, 0, 0.375), (0.33, 0.33, 0.04), "D4.1")
    kup_cali(n, (0, 0, 0.48), 0.21, 8, bol=1)
    g = random.Random(3)
    for i in range(9):
        a, e = i * 2.4, 0.15 + 0.75 * (i / 9)
        p = Vector((math.cos(a) * math.cos(e), math.sin(a) * math.cos(e), math.sin(e) * 0.95))
        n.kure(Vector((0, 0, 0.48)) + p * 0.185, g.uniform(0.045, 0.06), ("D12.2", "D12.2", "D12.3")[i % 3], 1, (1, 1, 0.8))
    n.bitir("Esya", KOSE, True)


@model
def OturmaDuvari01():
    """Meydan oturma duvarı: taş örgü gövde, kalın krem kapak. 3 x 0,5 x 0,48 m; yan yana eklenir."""
    n = Nesne("OturmaDuvari01", 57)
    n.kutu((0, 0, 0.1), (2.9, 0.4, 0.6), "D6.3", alt=False)
    g = random.Random(9)
    for s in (0, 180):
        with n.yer((0, 0, 0), (0, 0, s)):
            for z, kay in ((0.09, 0), (0.28, 0.24)):
                x = -1.42 + kay
                while x < 1.2:
                    w = g.uniform(0.38, 0.62)
                    n.tas(x + w / 2, 0.2, z, w, 0.15, 0.03, ["D6.2", "D6.4", "D6.5", "D6.9"], 0.02)
                    x += w + g.uniform(0.12, 0.4)
    for i in range(3):
        n.kutu((-1.0 + i, 0, 0.435), (0.985, 0.52, 0.09), ("D6.10", "D6.9", "D6.10")[i], pah=0.018)
    n.bitir("Esya", KOSE, True)


@model
def BuyukSaksi01():
    """Meydan çiçekliği: 1,8 m sekizgen taş saksı, oturulabilir kenar, ortada küçük ağaççık, çevresinde çiçek."""
    n = Nesne("BuyukSaksi01", 58)
    n.torna([(0.82, -0.1), (0.8, 0.06), (0.72, 0.12), (0.76, 0.42), (0.92, 0.44), (0.92, 0.53), (0.68, 0.53), (0.66, 0.44), (0, 0.44)],
            ["D6.3", "D6.9", "D6.9", "D6.10", "D6.10", "D6.10", "D6.9", "D4.1"], 8, faz=0.5, acik=True)
    n.boru(egri((0, 0, 0.42), (0.05, 0, 0.95), (0.0, 0.02, 1.6), 3), [0.06, 0.05, 0.045, 0.04], "D3.1", 5)
    tepe(n, (0, 0, 1.75), 0.55, ("D1.1", "D1.2", "D1.3"), (1, 1, 0.9), 2, 0.08, 4)
    g = random.Random(12)
    for i in range(8):
        a = 2 * math.pi * (i + 0.5) / 8
        kup_cali(n, (math.cos(a) * 0.45, math.sin(a) * 0.45, 0.53), 0.19, i, bol=1)
        for k in range(3):
            b = a + (k - 1) * 0.28
            q, zc = 0.42 + 0.1 * (k % 2), 0.68 + 0.04 * (k % 2)
            c = Vector((math.cos(b) * q, math.sin(b) * q, zc))
            n.silindir(Vector((math.cos(a) * 0.45, math.sin(a) * 0.45, 0.56)), c + Vector((0, 0, 0.012)), 0.009, "D1.2", 3)      # sap: çalının içinden çiçeğe
            n.cicek(tuple(c), 0.075,
                    ("D12.2", "D12.0", "D12.5", "D12.3")[(i + k) % 4], "D12.1", 4, (g.uniform(-20, 20), g.uniform(-20, 20), 0))
    n.bitir("Esya", KOSE, True)


# ---------------------------------------------------------------- Bayraklar
def bayrak(ad, zemin_r, serit, simge, simge_r, W=1.8, H=1.1, z0=4.7, M=12, satir=(0.14, 0.86), catal=0.0, merkez=0.5, olcek=0.36):
    """6 m direk ve 1,8 x 1,1 m bez. Bez ayrı parça ('Kumas', pivot direkte), 12 dilimli; dalgayı Unity'de shader verir.
    Simge bezin içine kesilir: üst üste yüz yoktur. catal: uçtaki kırlangıç kuyruğu kesiğinin derinliği (m)."""
    n = Nesne(ad, 60)
    n.torna([(0.42, -0.1), (0.42, 0.14), (0.3, 0.14), (0.3, 0.3), (0.045, 0.37)], ["D6.9", "D6.10", "D6.9", "D6.10"], 8, faz=0.5, acik=True)
    n.torna([(0.06, 0.3), (0.045, 5.95), (0, 5.95)], "D7.5", 8, acik=True)
    n.torna([(0, 5.93), (0.1, 6.02), (0.1, 6.08), (0, 6.17)], "D11.10", 8, acik=True)
    x0, S = 0.04, len(satir) + 2
    P = [Vector((W * i / M, H * v)) for i in range(M + 1) for v in (0, *satir, 1)]
    K = [(S * i + a, S * i + a + 1) for i in range(M + 1) for a in range(S - 1)] + [(S * i + a, S * i + S + a) for i in range(M) for a in range(S)]
    if catal:
        P.append(Vector((W - catal, H / 2)))
        K += [(S * M, len(P) - 1), (len(P) - 1, S * M + S - 1)]
    sekil = []
    for s in simge:
        k = len(P)
        P += [Vector((W * merkez + a * H * olcek, H * 0.5 + b * H * olcek)) for a, b in s]
        K += [(k + i, k + (i + 1) % len(s)) for i in range(len(s))]
        sekil.append(s)
    V, _, F, *_ = delaunay_2d_cdt(P, K, [], 0, 1e-5)

    def icinde(p, s):
        x, y, c = (p.x - W * merkez) / (H * olcek), (p.y - H * 0.5) / (H * olcek), False
        for i in range(len(s)):
            (x1, y1), (x2, y2) = s[i], s[i - 1]
            if (y1 > y) != (y2 > y) and x < (x2 - x1) * (y - y1) / (y2 - y1) + x1:
                c = not c
        return c
    renk, yuzler = [], []
    for f in F:
        p = sum((V[i] for i in f), Vector((0, 0))) / len(f)
        if catal and p.x > W - catal * (1 - abs(2 * p.y / H - 1)): continue
        yuzler.append(f)
        r = serit if p.y < H * 0.14 or p.y > H * 0.86 else zemin_r
        for s, h in zip(sekil, simge_r):
            if icinde(p, s): r = h
        renk.append(r)
    n.parca("Kumas", (x0, 0, z0))
    for s in (-1, 1):
        n.ag([(x0 + v.x, s * 0.008, z0 + v.y) for v in V], [tuple(f) if s < 0 else tuple(reversed(f)) for f in yuzler], lambda i: renk[i], kapali=False)
    n.govde()
    n.c_silindir((0, 0, 0), 0.12, 6.0)
    n.bitir("Esya", KOSE, True)


def daire(x, y, r, k=14):
    return [(x + math.cos(2 * math.pi * i / k) * r, y + math.sin(2 * math.pi * i / k) * r) for i in range(k)]


@model
def BayrakDirek01():
    """Villamar bayrağı: mavi bez, beyaz şerit, beyaz yuvarlakta lacivert insan simgesi."""
    govde = [(-0.5, -0.55), (0.5, -0.55), (0.46, -0.2), (0.3, 0.0), (0.0, 0.06), (-0.3, 0.0), (-0.46, -0.2)]
    bayrak("BayrakDirek01", "D13.5", "D13.7", [daire(0, 0, 0.95, 18), govde, daire(0, 0.36, 0.25, 12)], ["D13.7", "D13.12", "D13.12"])


@model
def BayrakDirek02():
    """Featherby bayrağı (Oturum 46): 2,4 x 1,5 m kırlangıç kuyruklu yeşil bez, sarı şerit, uçan leylek: beyaz gövde, siyah kanat ucu,
    kırmızı gaga ve bacak."""
    bacak = [(-0.70, -0.06), (-1.42, -0.17), (-1.62, -0.30), (-1.36, -0.27), (-0.72, -0.17)]
    govde = [(1.06, 0.32), (0.96, 0.43), (0.80, 0.41), (0.56, 0.16), (0.42, 0.10), (-0.30, 0.03), (-0.62, 0.00), (-0.98, -0.10), (-0.60, -0.22),
             (0.02, -0.27), (0.46, -0.16), (0.74, 0.10), (0.92, 0.20), (1.04, 0.22)]
    kanat = [(0.42, 0.08), (0.34, 0.52), (0.02, 0.96), (-0.34, 0.70), (-0.36, 0.34), (-0.30, 0.02)]
    uc = [(0.02, 0.96), (-0.58, 1.20), (-0.60, 0.98), (-0.80, 0.90), (-0.72, 0.70), (-0.86, 0.56), (-0.68, 0.42), (-0.74, 0.24), (-0.46, 0.14), (-0.30, 0.02), (-0.14, 0.40), (-0.20, 0.72)]
    gaga = [(1.04, 0.35), (1.72, 0.20), (1.03, 0.22)]
    bayrak("BayrakDirek02", "D13.3", "D13.2", [bacak, govde, kanat, uc, gaga], ["D13.0", "D13.7", "D13.7", "D13.8", "D13.0"],
           W=2.4, H=1.5, z0=4.35, M=18, satir=(0.13, 0.32, 0.5, 0.68, 0.87), catal=0.55, merkez=0.45, olcek=0.27)


# ---------------------------------------------------------------- Kuş banyosu
def kus_banyosu(ad, koyu, acik):
    n = Nesne(ad, 62)
    n.torna([(0.42, -0.05), (0.4, 0.08), (0.24, 0.13), (0.13, 0.26), (0.12, 0.44), (0.2, 0.55), (0.52, 0.66), (0.63, 0.74), (0.63, 0.81), (0.54, 0.81), (0.5, 0.75)],
            [koyu, acik, koyu, koyu, koyu, acik, koyu, acik, acik, koyu], 12, acik=True)
    n.torna([(0.07, 0.7), (0.05, 0.86), (0.09, 0.9), (0, 0.94)], acik, 6, acik=True)       # ortadaki küçük topuz
    with n.yer((0.44, 0.36, 0.845), (0, 0, 40), 0.8):                     # kenarda taş serçe
        n.kure((0, 0, 0.02), 0.085, acik, 1, (0.85, 1.25, 0.9))
        n.kure((0, 0.09, 0.1), 0.058, acik, 1)
        n.prizma([(-0.015, 0.13), (0.015, 0.13), (0, 0.19)], 0.025, koyu, c=(0, 0, 0.1))
        n.ag([(-0.03, -0.08, 0.03), (0.03, -0.08, 0.03), (0.035, -0.22, 0.07), (-0.035, -0.22, 0.07), (0, -0.08, -0.01), (0, -0.21, 0.05)],
             [(0, 1, 2, 3), (0, 3, 5, 4), (1, 4, 5, 2), (3, 2, 5), (0, 4, 1)], koyu)
    # akan su (Oturum 44, hata notu 14): topuzdan altı kolla dökülür, kurnada halka halka yayılır
    n.parca(ad + "_Su")
    n.torna([(0.51, 0.765), (0.2, 0.765), (0, 0.765)], "D9.4", 12, acik=True)
    for i in range(6):                                                   # altı ince kol
        a = math.radians(60 * i + 15)
        n.boru([(r * math.cos(a), r * math.sin(a), z) for r, z in ((0.0, 0.92), (0.045, 1.01), (0.11, 1.05), (0.185, 1.01), (0.24, 0.9), (0.27, 0.755))],
               [0.028, 0.024, 0.021, 0.021, 0.024, 0.03], "D13.11", 5)
    n.bitir("Esya", KOSE, True)


@model
def KusBanyosu01():
    """Gri taş kuş banyosu: su kenara yakın ve belirgin."""
    kus_banyosu("KusBanyosu01", "D6.3", "D6.5")


@model
def KusBanyosu02():
    """Mermer kuş banyosu."""
    kus_banyosu("KusBanyosu02", "D7.7", "D7.8")


# ---------------------------------------------------------------- Ağaçlar
AK = [((0.6, 1, 0.3), 1.0), ((-1, -0.6, 0.35), 1.0), ((0.05, 1, 0.1), 1.0)]
CAMT = ("D2.1", "D2.2", "D2.3")


def govde_dal(n, noktalar, r, h, k=6):
    n.boru(noktalar, r, h, k)


def fistik_cami(ad, tohum, boy, gen, egim):
    """Fıstık çamı: tek yumuşak kavisle yükselen gövde, üstte üç ana dal, bulut gibi basık katmanlı taç."""
    n = Nesne(ad, tohum)
    g = random.Random(tohum)
    h = boy * 0.74
    G = egri((0, 0, -0.35), (egim * 0.15, 0, h * 0.55), (egim, egim * 0.2, h), 6)
    r0 = boy * 0.043
    govde_dal(n, G, [r0 * (1.45 if i == 0 else 1.0 - 0.4 * i / 6) for i in range(7)], "D3.1", 7)
    u = G[-1]
    for i in range(4):
        a = i * math.pi / 2 + 0.5
        s = Vector((math.cos(a), math.sin(a), 0))
        govde_dal(n, egri(u - Vector((0, 0, 0.25)), u + s * gen * 0.12 + Vector((0, 0, 0.25)), u + s * gen * 0.27 + Vector((0, 0, boy * 0.1)), 2),
                  [r0 * 0.55, r0 * 0.42, r0 * 0.28], "D3.1", 5)
    c = u + Vector((0, 0, boy * 0.13))
    tepe(n, c + Vector((0, 0, boy * 0.03)), gen * 0.36, CAMT, (1, 1, 0.42), 2, 0.07, tohum)
    for i in range(6):
        a = i * math.pi / 3 + g.uniform(-0.2, 0.2)
        tepe(n, c + Vector((math.cos(a) * gen * 0.31, math.sin(a) * gen * 0.31, g.uniform(-0.03, 0.02) * boy)), gen * g.uniform(0.19, 0.23), CAMT,
             (1, 1, 0.5), 1, 0.1, tohum + i)
    n.c_silindir((egim * 0.35, 0, 0), r0 * 1.3, h)
    n.bitir("Agac", AK, True)


@model
def FistikCami01():
    """Fıstık çamı: 9 m."""
    fistik_cami("FistikCami01", 71, 9.0, 8.6, 0.9)


@model
def FistikCami02():
    """Fıstık çamı: 7,5 m, ters yana hafif eğik."""
    fistik_cami("FistikCami02", 74, 7.5, 6.8, -0.6)


@model
def Cinar01():
    """Çınar: meydanın büyük gölge ağacı. Açık gri alacalı kalın gövde, geniş yuvarlak taç. ~11 m."""
    n = Nesne("Cinar01", 75)
    g = random.Random(75)
    G = egri((0, 0, -0.35), (0.12, 0, 1.6), (0.0, 0.05, 3.5), 4)
    n.boru(G, [0.78, 0.5, 0.45, 0.43, 0.42], "D3.8", 8)
    for i in range(7):                                                   # dökülen kabuk lekeleri: gövdeye yapışık kalın pul
        a, z = i * 2.3, 0.7 + i * 0.36
        with n.yer((math.cos(a) * 0.44 + 0.05, math.sin(a) * 0.44, z), (0, 0, math.degrees(a) - 90)):
            n.kutu((0, 0, 0), (0.26, 0.09, 0.34), ("D7.7", "D3.9")[i % 2], pah=0.03)
    u = G[-1]
    for i in range(5):
        a = 2 * math.pi * i / 5 + 0.3
        s = Vector((math.cos(a), math.sin(a), 0))
        n.boru(egri(u - Vector((0, 0, 0.35)), u + s * 0.9 + Vector((0, 0, 1.0)), u + s * 2.3 + Vector((0, 0, 2.2)), 3), [0.27, 0.22, 0.17, 0.1], "D3.8", 5)
    T = ("D1.2", "D1.3", "D1.4")
    tepe(n, (0, 0, 8.2), 2.9, T, (1, 1, 0.85), 2, 0.08, 1)
    for i in range(6):
        a = 2 * math.pi * i / 6 + 0.2
        tepe(n, (math.cos(a) * 2.9, math.sin(a) * 2.9, 6.5 + g.uniform(-0.4, 0.5)), g.uniform(1.9, 2.25), T, (1, 1, 0.85), 2 if i % 2 else 1, 0.09, i + 5)
    n.c_silindir((0, 0, 0), 0.55, 4.5)
    n.bitir("Agac", AK, True)


@model
def Sogut01():
    """Salkım söğüt: su kenarı ve park ağacı. Kubbe taçtan yere doğru uzun sarkan yaprak perdeleri. ~7,5 m."""
    n = Nesne("Sogut01", 76)
    g = random.Random(76)
    G = egri((0, 0, -0.35), (-0.25, 0, 1.5), (0.1, 0, 3.6), 4)
    n.boru(G, [0.55, 0.36, 0.32, 0.29, 0.26], "D3.7", 7)
    T = ("D1.3", "D1.4", "D1.5")
    for i in range(4):
        a = i * math.pi / 2 + 0.6
        s = Vector((math.cos(a), math.sin(a), 0))
        n.boru(egri(G[-1] - Vector((0, 0, 0.3)), G[-1] + s * 0.7 + Vector((0, 0, 1.0)), G[-1] + s * 1.6 + Vector((0, 0, 1.5)), 2), [0.18, 0.13, 0.07], "D3.7", 5)
    tepe(n, (0.1, 0, 5.7), 2.35, T, (1, 1, 0.75), 2, 0.07, 3)
    for kat, (R0, R1, z0, adet, boy) in enumerate(((1.9, 2.9, 5.9, 13, 3.9), (1.2, 2.1, 6.3, 9, 3.5))):
        for i in range(adet):                                            # sarkan perde: uca doğru daralan, dışa kavisli kalın dilim
            a = 2 * math.pi * (i + 0.5 * kat) / adet + g.uniform(-0.08, 0.08)
            s, t = Vector((math.cos(a), math.sin(a), 0)), Vector((-math.sin(a), math.cos(a), 0))
            b = boy * g.uniform(0.82, 1.08)
            w = 2 * math.pi * R1 / adet * 0.62
            K = [(R0, z0, 0.35), (R1 - 0.1, z0 - 0.7, 0.55), (R1 + 0.1, z0 - b * 0.55, 0.45), (R1, z0 - b, 0.0)]
            c0 = Vector((0.1, 0, 0))
            V, F = [], []
            for r_, z_, q in K[:-1]:
                p = c0 + s * r_ + Vector((0, 0, z_))
                V += [p - t * w * q * 1.6, p + s * 0.22, p + t * w * q * 1.6, p - s * 0.12]
            V.append(c0 + s * K[-1][0] + Vector((0, 0, max(0.5, K[-1][1]))))
            for j in range(2):
                F += [(4 * j + k, 4 * j + (k + 1) % 4, 4 * j + 4 + (k + 1) % 4, 4 * j + 4 + k) for k in range(4)]
            F += [(8 + k, 8 + (k + 1) % 4, 12) for k in range(4)] + [(3, 2, 1, 0)]
            n.ag(V, F, T[(i + kat) % 3])
    n.c_silindir((0, 0, 0), 0.4, 4.0)
    n.bitir("Agac", AK, True)


@model
def Hus01():
    """Huş: ince beyaz gövde, koyu çentikler, ince uzun açık yeşil taç. ~8,5 m."""
    n = Nesne("Hus01", 77)
    G = egri((0, 0, -0.35), (0.18, 0, 3.0), (-0.05, 0.05, 6.4), 5)
    RG = [0.27, 0.19, 0.17, 0.15, 0.12, 0.07]
    n.boru(G, RG, "D7.5", 6)
    for i in range(7):
        z, a = 0.6 + i * 0.42, i * 2.1
        k = next(j for j in range(5) if G[j + 1].z >= z)                 # gövdenin o yükseklikteki merkezi ve yarıçapı
        t = (z - G[k].z) / (G[k + 1].z - G[k].z)
        m, q = G[k].lerp(G[k + 1], t), (RG[k] + (RG[k + 1] - RG[k]) * t) * 0.88
        with n.yer((m.x + math.cos(a) * q, m.y + math.sin(a) * q, z), (0, 0, math.degrees(a) - 90)):
            n.kutu((0, 0, 0), (0.16, 0.06, 0.05), "D3.0")
    T = ("D1.3", "D1.4", "D1.5")
    for z, r, dx, b in ((4.6, 1.3, 0.25, 2), (6.0, 1.45, -0.2, 2), (7.3, 1.05, 0.1, 2), (5.1, 0.95, -0.75, 1), (5.7, 0.9, 0.85, 1)):
        tepe(n, (dx, dx * 0.5, z), r, T, (1, 1, 1.3), b, 0.07, int(z * 10))
    n.c_silindir((0, 0, 0), 0.24, 5.0)
    n.bitir("Agac", AK, True)


# ---------------------------------------------------------------- Buğday tarlası
def bugday(ad, tohum, TX=9.0, TY=6.0, SIRA=22, DIS=28, UC=20):
    """9 x 6 m buğday bloğu: 0,25 m'lik dolu alt kütle, üstünde sıra sıra eğik başak dilimleri (tepe 0,85-1,1 m).
    Leylek içinde görünür kalır. Yan yana bloklar aralıksız birleşir."""
    globals()["YUKARI_ISIK"] = True
    n = Nesne(ad, tohum)
    g = random.Random(tohum)
    TON = ["D5.9", "D12.15", "D12.0", "D5.10", "D12.15", "D5.9"]
    n.kutu((0, 0, -0.175), (TX, TY, 0.85), "D5.7", ust="D5.8", alt=False)

    def dilim(p, d, w, e, h):                                            # iki yüzlü üçgen: tabanı d boyunca, ucu e kadar yatık
        p, d = Vector(p), Vector(d)
        P = [p - d * w / 2, p + d * w / 2, p + Vector(e)]
        n.ag(P + P, [(0, 1, 2), (4, 3, 5)], h, kapali=False)
    for j in range(SIRA):
        y = -TY / 2 + TY * (j + 0.5) / SIRA
        for i in range(DIS):
            x = -TX / 2 + TX * (i + 0.5 * (j % 2) + 0.25) / DIS
            dilim((x, y, 0.22), (1, 0, 0), 0.36, (g.uniform(-0.1, 0.1), (-1) ** j * g.uniform(0.12, 0.28), g.uniform(0.58, 0.85)), TON[(j + g.randrange(2)) % 6])
    for s_ in (-1, 1):                                                   # uç kenarlar: dışa yatık başaklar
        for i in range(UC):
            y = -TY / 2 + TY * (i + 0.5) / UC
            dilim((s_ * (TX / 2 - 0.06), y, 0.22), (0, 1, 0), 0.36, (s_ * g.uniform(0.0, 0.08), g.uniform(-0.08, 0.08), g.uniform(0.55, 0.8)), TON[g.randrange(6)])
    n.bitir("Doga", [((0.5, 1, 0.35), 1.1), ((-1, -0.75, 0.9), 1.1), ((0.1, 1, 0.12), 2.0)], True)
    globals()["YUKARI_ISIK"] = False


@model
def TarlaBugday01():
    """Buğday tarlası bloğu 1."""
    bugday("TarlaBugday01", 201)


@model
def TarlaBugday02():
    """Buğday tarlası bloğu 2."""
    bugday("TarlaBugday02", 208)


@model
def TarlaBugday03():
    """Buğday tarlası kenar parçası: 2,25 x 3 m; bloğa sığmayan yerleri doldurur."""
    bugday("TarlaBugday03", 215, 2.25, 3.0, 11, 7, 10)


if __name__ == "__main__":
    calistir()
