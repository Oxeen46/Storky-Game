# Storky · Daha önce kabul edilen modellerin düzeltilmiş sürümleri (Oturum 26).
# Evler ve özel yapılar kendi üreticilerinden (VillamarEvleri, KusEvleri, OzelYapilar) yeniden çıkar; camlar ve saksılar
# YapiKiti'nde düzeltildi. Küçük modeller (hamak, korkuluk, anıt...) aşağıda tek tek düzeltilir.
# Çalıştırma: blender -b --factory-startup -P EskiDuzelt.py -- [Ad1 Ad2 ... | Villamar | Featherby | Ozel]
exec(open(r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\Kaynak\Blender\KaliteKiti.py", encoding="utf-8").read())
BLENDER = os.path.join(KOK, "Kaynak", "Blender")
ESKI = os.path.join(os.path.dirname(CIKTI), "Varliklar")


# ---------------------------------------------------------------- Eski üreticilerle köprü
def ureticiler(dosya):
    k = {"__name__": "eski"}
    exec(open(os.path.join(BLENDER, dosya), encoding="utf-8").read(), k)
    return k


# ---------------------------------------------------------------- Balık hali (Oturum 40)
HAL = {"FishMarket01": (18, 12, 3.4), "FishHall01": (20, 12, 4.2)}      # W, D, H: OzelYapilar.fish_market ile aynı


def balik(n, L, en, sirt, karin, goz=True):
    """Yan yatmış balık: burnu +X, sırtı +Y. 12 üçgen gövde, kuyruk ve göz."""
    b, e = L * 0.08, L * en / 2
    P = [(L / 2, 0, b * 0.6), (L * 0.12, e, b * 0.5), (L * 0.12, -e * 0.35, b * 1.7), (L * 0.12, -e, b * 0.5), (-L * 0.32, 0, b * 0.7)]
    n.ag(P, [(0, 1, 2), (4, 2, 1)], sirt, kapali=False)
    n.ag(P, [(0, 2, 3), (4, 3, 2)], karin, kapali=False)
    n.ag([(-L * 0.28, 0, b * 0.9), (-L / 2, e * 1.05, b), (-L * 0.42, 0, b * 0.9), (-L / 2, -e * 1.05, b)], [(0, 1, 2), (0, 2, 3)], sirt, kapali=False)
    if goz:
        r = L * 0.022
        x, y, z = L * 0.33, e * 0.12, b * 1.28
        n.ag([(x - r, y - r, z), (x + r, y - r, z - b * 0.05), (x + r, y + r, z - b * 0.05), (x - r, y + r, z)], [(0, 1, 2, 3)], "D13.8", kapali=False)


def balik_kasasi(n, tur, en=1.18, der=0.82):
    """Buz dolu alçak ahşap kasa; içinde tek tür balık. Pivot tabanın ortası."""
    ahsap = ["D3.4", "D3.5", "D3.9"]
    for s in (-1, 1):
        n.kutu((0, s * (der / 2 - 0.02), 0.09), (en, 0.04, 0.18), ahsap, alt=False)
        n.kutu((s * (en / 2 - 0.02), 0, 0.09), (0.04, der - 0.08, 0.18), ahsap, alt=False)
    g, a, b, m, k = n.rng, en / 2 - 0.04, der / 2 - 0.04, 6, 4            # buz: hafif tümsekli yüzey
    Z = [[0.12 + (g.uniform(0.0, 0.045) if 0 < i < m and 0 < j < k else 0) for i in range(m + 1)] for j in range(k + 1)]
    n.ag([(-a + 2 * a * i / m, -b + 2 * b * j / k, Z[j][i]) for j in range(k + 1) for i in range(m + 1)],
         [(j * (m + 1) + i, j * (m + 1) + i + 1, (j + 1) * (m + 1) + i + 1, (j + 1) * (m + 1) + i) for j in range(k) for i in range(m)],
         lambda i: ("D7.5", "D13.7", "D11.15")[(i * 7 + i // 5) % 3], kapali=False)
    if tur == "sardalya":
        for j in range(2):
            for i in range(8):
                with n.yer((-0.44 + i * 0.125, -0.17 + j * 0.34, 0.15), (0, 0, 90 + g.uniform(-9, 9))):
                    balik(n, 0.32, 0.26, "D13.5", "D11.5", False)
    elif tur == "mercan":
        for i in range(5):
            with n.yer((-0.42 + i * 0.21, g.uniform(-0.03, 0.03), 0.155), (0, 0, 68 + g.uniform(-6, 6))):
                balik(n, 0.56, 0.42, "D12.2", "D12.11")
    elif tur == "levrek":
        for i in range(4):
            with n.yer((g.uniform(-0.03, 0.03), -0.27 + i * 0.18, 0.165), (0, 0, g.uniform(-2, 2))):
                balik(n, 0.84, 0.19, "D11.4", "D13.7")
    elif tur == "somon":
        for i in range(3):
            with n.yer((g.uniform(-0.04, 0.04), -0.24 + i * 0.24, 0.165), (0, 0, g.uniform(-2, 2))):
                balik(n, 0.94, 0.23, "D10.8", "D12.11")
    elif tur == "midye":
        for i in range(22):
            with n.yer((g.uniform(-0.44, 0.44), g.uniform(-0.27, 0.27), 0.16 + g.uniform(0, 0.04)), (g.uniform(-25, 25), 0, g.uniform(0, 360))):
                n.ag([(0.075, 0, 0), (0, 0.04, 0), (-0.06, 0, 0), (0, -0.04, 0), (0, 0, 0.04)], [(0, 1, 4), (1, 2, 4), (2, 3, 4), (3, 0, 4)], ["D13.12", "D11.0", "D6.12"], kapali=False)


def fiyat_levhasi(n, x, y, z, tavan, renk):
    """Kirişten iki iple asılı kara tahta: iki yüzünde balık simgesi ve fiyat çizgileri (yazı yok)."""
    for s in (-1, 1):
        n.boru([(x + s * 0.36, y, z + 0.24), (x + s * 0.36, y, tavan)], 0.014, "D5.7", 3, kapak=False)
    n.kutu((x, y, z), (0.96, 0.05, 0.56), "D3.3")
    for a in (0, 180):
        with n.yer((x, y, z), (0, 0, a)):
            n.kutu((0, 0.03, 0), (0.84, 0.012, 0.44), "D13.8")
            with n.yer((0, 0.037, 0.07), (-90, 0, 0)):
                balik(n, 0.5, 0.36, renk, renk, False)
            for i in range(3):
                n.kutu((-0.2 + i * 0.2, 0.04, -0.14), (0.12, 0.008, 0.035), "D7.5")


def terazi(n):
    """Tezgâh üstü terazi: dökme gövde, yuvarlak kadran, pirinç kefe."""
    n.kutu((0, 0, 0.05), (0.34, 0.3, 0.1), "D9.2", konik=(0.8, 0.8), alt=False)
    n.kutu((0, -0.04, 0.24), (0.1, 0.1, 0.3), "D9.2", konik=(0.8, 0.8), alt=False)
    n.silindir((0, -0.08, 0.5), (0, 0.02, 0.5), 0.17, "D11.10", 12)
    n.silindir((0, -0.1, 0.5), (0, 0.035, 0.5), 0.14, "D7.5", 12)
    for a in (0, 180):
        with n.yer((0, -0.032, 0.5), (0, 0, a)):
            n.kutu((0.03, 0.072, 0.03), (0.02, 0.008, 0.13), "D13.0", don=(0, 40, 0))
    n.torna([(0.05, 0.68), (0.09, 0.7), (0.24, 0.78), (0.22, 0.78), (0, 0.72)], "D11.10", 10, (0, -0.03, 0), acik=True)


def kova(n, balikli):
    n.torna([(0.17, 0), (0.22, 0.38), (0.235, 0.38), (0.235, 0.41), (0.205, 0.41), (0.19, 0.3), (0, 0.3)], ["D11.3", "D11.3", "D11.5", "D11.5", "D11.2", "D7.5" if balikli else "D13.11"], 10, acik=True)
    n.boru([(-0.225, 0, 0.39), (-0.17, 0.12, 0.34), (0, 0.24, 0.3), (0.17, 0.12, 0.34), (0.225, 0, 0.39)], 0.012, "D11.1", 4)
    if balikli:
        for i in range(3):
            with n.yer((-0.08 + i * 0.08, 0.02 * i, 0.4), (0, -62 + i * 9, 50 * i)):
                balik(n, 0.36, 0.3, "D13.5", "D11.5", False)


def hal_doldur(n, W, D, H):
    """Dört tezgâh: buzlu balık kasaları, terazi, asılı fiyat levhası, ön örtü; tezgâh ucunda kasa istifi ve kovalar."""
    L, z = W / 3, 1.21
    TUR = [["levrek", "sardalya", "midye", "mercan"], ["somon", "mercan", "sardalya", "levrek"],
           ["sardalya", "somon", "levrek", "midye"], ["mercan", "midye", "somon", "sardalya"]]
    no = 0
    for sx in (-1, 1):
        for sy in (-1, 1):
            with n.yer((sx * W / 4, sy * D / 4, 0), (0, 0, 0 if sy > 0 else 180)):   # yerel +Y: müşteri tarafı (dışarı)
                x0 = -L / 2 + 0.85
                for i, t in enumerate(TUR[no]):
                    with n.yer((x0 + i * 1.27, 0.03, z), (7, 0, 0)):                 # kasalar öne hafif eğik
                        with n.yer((0, 0, 0.045)):
                            balik_kasasi(n, t)
                with n.yer((L / 2 - 0.42, 0, z)):
                    terazi(n)
                fiyat_levhasi(n, x0 + 1.9, 0.35, min(H - 0.75, 2.75), H + 0.16, ("D13.4", "D13.2", "D13.1", "D13.11")[no])
                m = round(L / 0.36)                                                  # ön örtü: mavi beyaz dilimler
                for i in range(m):
                    a, b, h = -L / 2 + L * i / m, -L / 2 + L * (i + 1) / m, ("D13.5", "D7.5")[i % 2]
                    n.ag([(a, 0.625, 1.1), (b, 0.625, 1.1), (b, 0.635, 0.86), ((a + b) / 2, 0.64, 0.79), (a, 0.635, 0.86)], [(0, 1, 2, 3, 4)], h, kapali=False)
                u = -sx if sy > 0 else sx                                            # orta geçide bakan uç
                with n.yer((u * (L / 2 + 0.34), -0.12, 0.2), (0, 0, 90)):
                    for k in range(2 + no % 2):
                        with n.yer((0.03 * (k % 2), 0, 0.2 * k), (0, 0, (-4, 5, -2)[k])):
                            bos_kasa(n)
                for k, y in enumerate((0.55, 0.3)):
                    with n.yer((-u * (L / 2 + 0.3 + 0.02 * k), y - 0.55 * k, 0.2), (0, 0, 40 * k)):
                        kova(n, k == no % 2)
            no += 1


def bos_kasa(n):
    ahsap = ["D3.4", "D3.5", "D3.9", "D3.8"]
    n.kutu((0, 0, 0.025), (0.86, 0.52, 0.03), ahsap)
    for s in (-1, 1):
        for q in (0.06, 0.145):
            n.kutu((0, s * 0.25, q), (0.86, 0.025, 0.07), ahsap)
        n.kutu((s * 0.42, 0, 0.1), (0.03, 0.48, 0.17), ahsap)


def aktar(m, grup):
    """Eski Model nesnesini yeni teslim düzenine (YeniVarliklar, parça ve çarpışma adları) taşır."""
    bm = m.bm
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0005)
    bm.verts.index_update()
    pl = ([tuple(v.co) for v in bm.verts], [tuple(v.index for v in f.verts) for f in bm.faces],
          [[tuple(l[m.uv].uv) for l in f.loops] for f in bm.faces])
    n = Nesne(m.ad, 1)
    n.mesh_ekle(pl)
    for c, b, dz in m.carp:
        if c == "kabuk":
            n.c_kabuk(b)
        else:
            n.c_kutu(c, b, (0, 0, math.degrees(dz)))
    bm.free()
    if m.ad in HAL:
        hal_doldur(n, *HAL[m.ad])
    n.bitir(grup, [((0.8, 1, 0.5), 1.12), ((-1, -0.8, 0.6), 1.12), ((0.12, 1, 0.1), 1.05)])


def ev_listesi(istek):
    """Üretilecek (grup, ad, kurucu) üçlüleri."""
    L = []
    V = ureticiler("VillamarEvleri.py")
    for f in ("v_tipleri", "e_tipleri", "s_tipleri", "b_tipleri"):
        for tip, (tanim, renkler) in V[f]().items():
            for rn in renkler:
                L.append(("Villamar", f"{tip}_{rn}", lambda a, t=tanim, r=rn: (lambda m: (V["ev_kur"](m, t, V["R"][r]), m)[1])(V["Model"](a))))
    K = ureticiler("KusEvleri.py")
    for f in ("k_tipleri", "ks_tipleri", "karakter_evleri"):
        for tip, (g, ek, renkler) in K[f]().items():
            for rn in renkler:
                L.append(("Featherby", f"{tip}_{rn}" if len(renkler) > 1 else tip,
                          lambda a, g=g, e=ek, r=rn: (lambda m: (K["kus_evi"](m, g(), K["R"][r], ekler=e), m)[1])(K["Model"](a))))
    Z = ureticiler("OzelYapilar.py")
    for ad in ("HeadOffice01", "BoilerHouse01", "SwaddleStore01", "StaffLounge01", "HarborOffice01", "NetLoft01", "MayorsHouse01", "TimmysHouse01",
               "HammockHouse01", "OliveFarm01", "BeachKiosk01", "LifeguardTower01", "HarborMaster01", "MillersHouse01", "Barn01", "GrainShed01", "DepotShed01", "FishMarket01", "FishHall01"):
        L.append(("Ozel", ad, lambda a, f=Z["YAPILAR"][ad][1]: (lambda m: (f(m), m)[1])(Z["Model"](a))))
    return [t for t in L if not istek or t[0] in istek or t[1] in istek]


# ---------------------------------------------------------------- Küçük modeller
@model
def Hamak01():
    """İki direk arasında dokuma hamak: uçlardaki ipler halkada toplanıp direğe bağlanır. Pivot ortada."""
    n = Nesne("Hamak01", 41)
    H, X = 1.95, 1.95
    for s in (-1, 1):
        with n.yer((s * X, 0, 0), (0, s * 5, 0)):
            n.torna([(0.085, -0.25), (0.085, 0.0), (0.075, H), (0.06, H + 0.04), (0, H + 0.05)], ["D3.2", "D3.3", "D3.4", "D3.5"], 8, acik=True)
            for z in (1.50, 1.535, 1.57):
                n.halka(0.07, 0.095, z - 0.014, z + 0.014, "D5.8", 8)
        n.torna([(0.17, -0.05), (0.15, 0.05), (0.1, 0.09), (0, 0.09)], "D4.3", 8, (s * (X - 0.0), 0, 0), acik=True)
    xb, zu, zd = 1.18, 1.18, 0.66                                       # bezin ucu, uç ve dip yüksekliği

    def P(u, v):                                                         # u: -1..1 boy, v: -1..1 en
        en = 0.52 * (1 - 0.12 * u * u)
        z = zd + (zu - zd) * u * u + 0.17 * v * v * (1 - 0.35 * u * u)
        return (u * xb, v * en, z)
    m, k = 14, 6
    n.bez([[P(-1 + 2 * i / m, -1 + 2 * j / k) for i in range(m + 1)] for j in range(k + 1)],
          lambda i, j: ["D13.1", "D13.7", "D13.2", "D13.7", "D13.1", "D13.1", "D13.2"][(j if 0 <= j < 14 else i) % 7], 0.022)
    for s in (-1, 1):
        hx, hz = s * (X - 0.36), 1.45                                    # iplerin toplandığı halka
        n.boru([P(s, -1.08 + 2.16 * j / 8) for j in range(9)], 0.028, "D3.3", 7)
        n.boru([(hx + math.cos(a) * 0.032, 0, hz + math.sin(a) * 0.032) for a in [2 * math.pi * i / 8 for i in range(8)]], 0.011, "D11.2", 5, kapali=True)
        for j in range(7):
            p = Vector(P(s, -0.94 + 1.88 * j / 6))
            q = Vector((hx - s * 0.03, 0, hz))
            n.boru([p, p.lerp(q, 0.55) - Vector((0, 0, 0.03)), q], 0.009, "D5.8", 4)
        n.boru([(hx + s * 0.03, 0, hz), (s * (X + 0.09), 0, 1.535)], 0.016, "D5.8", 6)
        n.boru([(s * (X + 0.13), -0.085, 1.53), (s * (X + 0.11), -0.12, 1.42), (s * (X + 0.10), -0.115, 1.30)], [0.012, 0.011, 0.014], "D5.8", 5)
        for j in range(9):                                               # püsküller
            p = Vector(P(s, -0.96 + 1.92 * j / 8))
            n.boru([p - Vector((0, 0, 0.02)), p - Vector((-s * 0.01, 0, 0.13))], [0.012, 0.017], "D13.7", 4)
    with n.yer((-0.72, 0, 0.90), (0, 24, 0)):                            # yastık
        n.kure((0, 0, 0), 1.0, "D13.4", 2, (0.15, 0.27, 0.075))
    for s in (-1, 1):
        n.c_silindir((s * X, 0, 0), 0.1, H)
    for u0, u1 in ((-1, -0.45), (-0.45, 0.45), (0.45, 1)):
        n.c_kabuk([Vector(P(u, v)) + Vector((0, 0, dz)) for u in (u0, u1) for v in (-1, 0, 1) for dz in (0, -0.06)])
    n.bitir("Duzeltilen", [((0.5, 1, 0.4), 1.12), ((-0.7, 0.8, 1.0), 1.12), ((0.1, 1, 0.1), 1.05)], True)


@model
def Silo01():
    """Çatı ve tepe kapağı gövdenin ağzına indirildi: arada 50 cm boşluk vardı (Oturum 40)."""
    n = Nesne("Silo01", 44)
    n.fbx(os.path.join(os.path.dirname(CIKTI), "Modeller", "Begenmedim", "2026-12-22_OncekiSurumler_Oturum40", "Silo01.fbx"))
    for y, a, b in n.adalar():
        if a.z > 15.2:
            for v in {v for f in y for v in f.verts}:
                v.co.z -= 0.55
    n.bitir("Duzeltilen", [((0.5, 1, 0.2), 1.1), ((-0.8, -1, 0.3), 1.1), ((0.1, 1, 0.6), 1.0)], True)


@model
def Korkuluk01():
    """Şapka başa oturtuldu."""
    n = Nesne("Korkuluk01", 42)
    n.fbx(os.path.join(ESKI, "Korkuluk01", "2026-12-09_Korkuluk01_Duzeltilmis.fbx"))
    for y, a, b in n.adalar():
        if a.z > 2.0:
            for v in {v for f in y for v in f.verts}:
                v.co.z -= 0.14
    n.bitir("Duzeltilen", [((0.5, 1, 0.2), 1.1), ((-0.8, -1, 0.3), 1.1), ((0.1, 1, 0.05), 1.0)], True)


@model
def KusPostaKutusu01():
    """Havadaki mektup silindi."""
    n = Nesne("KusPostaKutusu01", 43)
    n.fbx(os.path.join(ESKI, "KusPostaKutusu01", "2026-12-09_KusPostaKutusu01_Duzeltilmis.fbx"))
    for y, a, b in n.adalar():
        if b.y > 0.3:
            n.sil(y)
    n.bitir("Duzeltilen", [((0.5, 1, 0.25), 1.1), ((-0.8, -1, 0.3), 1.1), ((0.1, 1, 0.05), 1.0)], True)


@model
def PeynirYigini01():
    """Aynı düzen: tahta üstünde üç teker ve bir dilim; tekerler düzgün, delikler yüzeye oturur. 0,9 m."""
    n = Nesne("PeynirYigini01", 44)
    n.prizma([(-0.45, -0.24), (-0.38, -0.31), (0.38, -0.31), (0.45, -0.24), (0.45, 0.24), (0.38, 0.31), (-0.38, 0.31), (-0.45, 0.24)], 0.05, "D3.4", 'x', (0, 0, 0.025), (0, 90, 90), pah=0.01)

    def teker(c, r, h, kabuk, ic, don):
        n.torna([(r - 0.025, 0), (r, 0.025), (r, h - 0.025), (r - 0.025, h), (0, h)], [kabuk, kabuk, kabuk, ic], 20, c, don)
    teker((-0.17, 0, 0.05), 0.25, 0.15, "D13.2", "D15.15", (0, 0, 0))
    teker((-0.16, 0.0, 0.20), 0.2, 0.13, "D12.13", "D7.3", (0, 0, 7))
    teker((-0.18, 0.01, 0.33), 0.155, 0.12, "D13.0", "D8.2", (0, 0, 3))
    for a in range(0, 360, 60):                                          # alt tekerin üst kenarındaki koyu çizgi yerine ip
        pass
    n.halka(0.152, 0.163, 0.38, 0.4, "D7.5", 20, (-0.18, 0.01, 0))
    # dilim: 70 derecelik kama
    k, R0, h, (cx, cy) = 7, 0.3, 0.15, (0.13, -0.14)
    A = [math.radians(8 + 66 * i / k) for i in range(k + 1)]
    Y = [(cx, cy)] + [(cx + math.cos(a) * R0, cy + math.sin(a) * R0) for a in A]
    m = len(Y)
    V = [(x, y, 0.05) for x, y in Y] + [(x, y, 0.05 + h) for x, y in Y]
    F = [tuple(range(m))[::-1], tuple(range(m, 2 * m))] + [(i, (i + 1) % m, m + (i + 1) % m, m + i) for i in range(m)]
    n.ag(V, F, lambda i: "D15.15" if i in (0, 1, 2, m + 1) else "D13.2")
    for x, y, r in ((0.23, -0.06, 0.02), (0.3, 0.0, 0.026), (0.24, 0.05, 0.016), (0.35, -0.06, 0.015)):
        n.torna([(r, 0), (0, 0.0015)], "D5.6", 9, (x, y, 0.2005), acik=True)
    d = A[0]
    for t, z, r in ((0.1, 0.09, 0.022), (0.18, 0.15, 0.028), (0.25, 0.085, 0.018), (0.07, 0.16, 0.013)):
        with n.yer((cx + math.cos(d) * t + math.sin(d) * 0.0006, cy + math.sin(d) * t - math.cos(d) * 0.0006, z), (0, 0, math.degrees(d) + 180)):
            n.torna([(r, 0), (0, 0.0015)], "D5.6", 9, (0, 0, 0), (-90, 0, 0), acik=True)
    with n.yer((0.1, 0.24, 0.058), (0, 0, 8)):                           # peynir bıçağı
        n.prizma([(0, -0.02), (0.15, -0.02), (0.18, 0.005), (0.16, 0.022), (0, 0.022)], 0.008, "D11.5", 'x', (0, 0, 0), (0, 90, 90))
        n.kutu((-0.06, 0, 0.004), (0.12, 0.034, 0.022), "D3.1", pah=0.006)
    n.c_kutu((0, 0, 0.03), (0.9, 0.62, 0.06))
    n.c_silindir((-0.17, 0, 0.05), 0.24, 0.4)
    n.c_kutu((0.25, -0.03, 0.12), (0.28, 0.28, 0.15))
    n.bitir("Duzeltilen", [((0.7, -1, 0.6), 1.15), ((-0.6, 1, 0.8), 1.15), ((0.9, -0.6, 0.35), 1.1)])


@model
def KusAniti01():
    """Featherby meydanındaki bronz leylek anıtı: kundak taşıyan leylek, basamaklı taş kaide. 3,5 m."""
    n = Nesne("KusAniti01", 45)
    BR, BA, BK, PA = "D11.6", "D11.7", "D3.1", "D9.7"                   # bronz, açık, koyu, yeşil pas
    # kaide
    n.kutu((0, 0, 0.1), (1.7, 1.7, 0.28), "D6.8", pah=0.05)
    n.kutu((0, 0, 0.32), (1.38, 1.38, 0.22), "D6.9", pah=0.04)
    n.kutu((0, 0, 0.82), (1.02, 1.02, 0.8), "D6.8", pah=0.03)
    for yon in range(4):                                                 # yüzlerde gömme pano, önde bronz yumurta kabartması
        with n.yer((0, 0, 0), (0, 0, 90 * yon)):
            for a, b, c, d in ((0, 0.505, 1.1, (0.86, 0.04, 0.08)), (0, 0.505, 0.54, (0.86, 0.04, 0.08)), (-0.39, 0.505, 0.82, (0.08, 0.04, 0.5)), (0.39, 0.505, 0.82, (0.08, 0.04, 0.5))):
                n.kutu((a, b, c), d, "D6.10", pah=0.01)
            if yon == 0:
                n.kure((0, 0.5, 0.82), 1.0, BA, 2, (0.13, 0.05, 0.17))
                for s in (-1, 1):
                    n.yaprak([(s * 0.02, 0.53, 0.64), (s * 0.16, 0.54, 0.63), (s * 0.23, 0.53, 0.78), (s * 0.13, 0.54, 0.73)], BR, kal=0.02)
                    n.yaprak([(s * 0.2, 0.53, 0.74), (s * 0.28, 0.54, 0.84), (s * 0.25, 0.53, 0.98), (s * 0.19, 0.54, 0.87)], BR, kal=0.02)
    n.kutu((0, 0, 1.27), (1.22, 1.22, 0.12), "D6.10", pah=0.035)
    n.torna([(0.46, 1.32), (0.44, 1.40), (0.36, 1.44), (0, 1.45)], [BK, BK, PA], 14, faz=0.2, acik=True)
    # gövde: yumurta kesitli loft, önü yukarı
    G = [(-0.62, 2.06, 0.06, 0.05), (-0.48, 2.10, 0.15, 0.13), (-0.28, 2.16, 0.24, 0.22), (-0.04, 2.25, 0.29, 0.27), (0.18, 2.36, 0.27, 0.26), (0.34, 2.48, 0.19, 0.2), (0.43, 2.58, 0.11, 0.12)]
    k = 12
    P = [(math.cos(2 * math.pi * j / k) * rx, y, z + math.sin(2 * math.pi * j / k) * rz) for y, z, rx, rz in G for j in range(k)]
    F = [(i * k + j, (i + 1) * k + j, (i + 1) * k + (j + 1) % k, i * k + (j + 1) % k) for i in range(len(G) - 1) for j in range(k)]
    F += [tuple(range(k)), tuple(range((len(G) - 1) * k, len(G) * k))[::-1]]
    n.ag(P, F, lambda i: BR if i % k in (0, 1, 2, 3, 4, 5) else BK)
    # boyun, baş, gaga
    B_ = [(0, 0.40, 2.54), (0, 0.52, 2.72), (0, 0.50, 2.92), (0, 0.42, 3.08), (0, 0.43, 3.22), (0, 0.50, 3.31)]
    n.boru(B_, [0.135, 0.105, 0.088, 0.08, 0.08, 0.085], BR, 10)
    n.kure((0, 0.53, 3.33), 1.0, BA, 2, (0.115, 0.15, 0.12))
    for s in (-1, 1):
        n.kure((s * 0.1, 0.575, 3.355), 0.02, BK, 1)
    n.boru([(0, 0.62, 3.32), (0, 0.86, 3.26), (0, 1.10, 3.18)], [0.05, 0.032, 0.01], BA, 6)
    n.boru([(0, 0.62, 3.285), (0, 0.84, 3.225), (0, 1.04, 3.165)], [0.04, 0.026, 0.01], BK, 6)
    for i in range(5):                                                   # göğüs tüyleri
        a = math.radians(-60 + 30 * i)
        n.yaprak([(math.sin(a) * 0.1, 0.47, 2.60), (math.sin(a) * 0.16 - 0.035, 0.49, 2.47), (math.sin(a) * 0.19, 0.46, 2.34), (math.sin(a) * 0.16 + 0.035, 0.49, 2.47)], BA, kal=0.022)
    # kanatlar: yana hafif açık, üst üste tüyler
    for s in (-1, 1):
        n.yaprak([(s * 0.20, 0.30, 2.56), (s * 0.33, 0.10, 2.55), (s * 0.40, -0.25, 2.34), (s * 0.31, -0.20, 2.18), (s * 0.29, 0.16, 2.26)], BR, kal=0.05)
        for i in range(7):
            t = i / 6
            a = Vector((s * (0.36 - 0.03 * t), 0.12 - 0.34 * t, 2.40 - 0.12 * t + 0.08 * (1 - t)))
            u = Vector((s * (0.14 + 0.07 * (1 - t)), -0.62 + 0.10 * t, -0.16 - 0.26 * (1 - t))) * (0.72 + 0.28 * t)
            yan = Vector((0, 0.055, 0.075))
            n.yaprak([a + yan * 0.6, a + u * 0.55 + yan, a + u, a + u * 0.6 - yan * 0.8, a - yan * 0.6], [BA, BR, BR][i % 3], kal=0.03)
    for i in range(5):                                                   # kuyruk
        a = math.radians(-34 + 17 * i)
        b = Vector((math.sin(a), -math.cos(a), -0.3))
        o = Vector((0, -0.52, 2.10))
        yy = Vector((math.cos(a), math.sin(a), 0)) * 0.06
        n.yaprak([o - yy * 0.5, o + b * 0.28 - yy, o + b * 0.46, o + b * 0.28 + yy, o + yy * 0.5], BR if i % 2 else BA, kal=0.028)
    # bacaklar: biri önde, biri geride
    for s, y in ((-1, 0.10), (1, -0.08)):
        x = s * 0.12
        n.boru([(x, 0.02, 2.16), (x, y - 0.04, 1.80), (x, y, 1.46)], [0.055, 0.036, 0.034], BR, 8)
        n.kure((x, y - 0.04, 1.80), 0.05, BA, 1)
        for a in (-28, 0, 28, 180):
            a = math.radians(a)
            L = 0.2 if abs(a) < 1 else 0.09
            n.boru([(x, y, 1.465), (x + math.sin(a) * L * 0.6, y + math.cos(a) * L * 0.6, 1.475), (x + math.sin(a) * L, y + math.cos(a) * L, 1.452)], [0.03, 0.024, 0.012], BR, 6)
    # gagadaki kundak
    n.boru([(0, 0.94, 3.20), (-0.03, 0.95, 3.08), (0, 0.95, 2.98)], [0.016, 0.026, 0.05], BA, 6)
    n.torna([(0, -0.17), (0.09, -0.15), (0.145, -0.07), (0.15, 0.0), (0.11, 0.08), (0.045, 0.14), (0, 0.15)], [BK, BR, BA, BA, BR, BR], 12, (0, 0.95, 2.86), olcek=(1, 1.1))
    for s in (-1, 1):
        n.yaprak([(0, 0.95, 3.17), (s * 0.1, 0.97, 3.25), (s * 0.13, 0.95, 3.14)], BA, kal=0.025)
    n.c_kutu((0, 0, 0.2), (1.7, 1.7, 0.46))
    n.c_kutu((0, 0, 0.86), (1.1, 1.1, 0.95))
    n.c_kabuk([(x, y, z) for x in (-0.33, 0.33) for y, z in ((-0.95, 1.9), (0.45, 2.1), (0.5, 2.7), (-0.5, 2.3))])
    n.c_kabuk([(x, y, z) for x in (-0.1, 0.1) for y, z in ((0.3, 2.5), (0.62, 2.6), (0.4, 3.42), (0.65, 3.44), (1.05, 3.2))])
    n.bitir("Duzeltilen", [((0.9, 0.8, 0.25), 1.1), ((-1, -0.6, 0.4), 1.1), ((1, 0.15, 0.06), 1.0)], True)


@model
def PipBayragi01():
    """Pip'in küçük kırmızı flaması: düz, sembolsüz. Kumaş ayrı parça (Kumas) ve dalgalanacak kadar bölünmüş."""
    n = Nesne("PipBayragi01", 46)
    n.torna([(0.032, -0.15), (0.03, 0.0), (0.024, 1.8), (0, 1.81)], ["D3.1", "D3.3", "D3.3"], 8, acik=True)
    n.kure((0, 0, 1.83), 0.045, "D11.10", 2)
    for z in (1.73, 1.36):
        n.halka(0.02, 0.036, z - 0.018, z + 0.018, "D5.8", 8)
    for a in range(5):                                                   # dibinde üç beş taş
        b = a * 1.26
        n.kaya((math.cos(b) * 0.1, math.sin(b) * 0.1, 0.02), 0.07, ["D6.3", "D6.4"][a % 2]) if False else n.kure((math.cos(b) * 0.1, math.sin(b) * 0.1, 0.015), 0.06, ["D6.3", "D6.4"][a % 2], 1, (1, 1, 0.7), bozul=0.2)
    n.parca("Kumas", (0, 0, 1.545))
    m, k = 12, 5
    G = []
    for j in range(k + 1):
        v = j / k
        G.append([(0.03 + 0.74 * i / m, 0.045 * math.sin(i / m * 7.5) * (i / m) ** 0.7, 1.545 + (v - 0.5) * 0.4 * (1 - 0.93 * i / m) - 0.05 * (i / m) ** 2) for i in range(m + 1)])
    n.bez(G, lambda i, j: "D13.0", 0.012)
    n.govde()
    n.c_silindir((0, 0, 0), 0.05, 1.85)
    n.bitir("Duzeltilen", [((0.3, 1, 0.2), 1.1), ((-0.4, -1, 0.3), 1.1), ((0.1, 1, 0.05), 1.0)], True)


# ---------------------------------------------------------------- Çalıştır
if __name__ == "__main__":
    ist = [a for a in (sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []) if not a.startswith("--")]
    for a in [a for a in sys.argv if a.startswith("--bolum=")]:          # --bolum=0/3: listeyi paralel çalışanlara böler
        bi, bn = map(int, a[8:].split("/"))
    if not ist or any(a in URET for a in ist):
        calistir()
    L = ev_listesi(ist)
    if "bi" in globals():
        L = L[bi::bn]
    if ist and all(a in URET for a in ist):
        L = []
    for grup, ad, kur in L:
        try:
            aktar(kur(ad), "Duzeltilen" if grup == "Ozel" else "Evler")
        except Exception:
            print("HATA", ad)
            traceback.print_exc()
