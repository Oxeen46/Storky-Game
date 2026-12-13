# Storky · Featherby (Kuş Adası) evleri: K kuş evi (9 tip), KS kuş sıra evi (5 tip) ve karakter evleri.
# Kuşa özgü mimari (KARARLAR "Kuş Adası evleri"): yuvarlak hatlar, saz çatı, yuvarlak pencere, tünek,
# kuş evi esintisi. Ölçek 0,63 (MODEL_STANDARDI bölüm 3): kat ~1,9 m, kapı ~1,3 × 0,6 m.
# Ada kimliği sıcak turuncu-yeşil. Tabanlar Kaynak/Dunya/Yerlesim.json "evSetleri" ve "ozelEv".
#
# Arka planda:
#   blender -b --factory-startup -P KusEvleri.py -- <cikti_kok> [tip_filtresi]

import sys, os, math
KOK = r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game"
exec(open(os.path.join(KOK, "Kaynak", "Blender", "YapiKiti.py"), encoding="utf-8").read())
from mathutils import Vector, Matrix

TARIH = "2026-12-11"
KAT = 1.9
TABAN = 0.2


# ---------------------------------------------------------------- Taban çizgileri
def elips(W, D, n=12, cx=0.0, cy=0.0):
    """Ön (+Y) yüzü tek düz parça olacak biçimde elips noktaları (saat yönü tersine)."""
    a0 = math.pi / 2 - math.pi / n
    return [(cx + W / 2 * math.cos(a0 + 2 * math.pi * i / n), cy + D / 2 * math.sin(a0 + 2 * math.pi * i / n))
            for i in range(n)]


def yuvarlak_dik(W, D, r, k=2, cx=0.0, cy=0.0):
    """Köşeleri yuvarlatılmış dikdörtgen (köşe başına k kırık), ön kenar düz."""
    pts = []
    for (sx, sy, a) in ((1, 1, 0), (-1, 1, 90), (-1, -1, 180), (1, -1, 270)):
        ox, oy = cx + sx * (W / 2 - r), cy + sy * (D / 2 - r)
        for j in range(k + 1):
            t = math.radians(a + 90 * j / k)
            pts.append((ox + r * math.cos(t), oy + r * math.sin(t)))
    return pts


def olcekle(pts, sx, sy, cx, cy):
    return [(cx + (x - cx) * sx, cy + (y - cy) * sy) for x, y in pts]


def icinde(pts, x, y):
    ic = False
    n = len(pts)
    for i in range(n):
        x1, y1 = pts[i]
        x2, y2 = pts[(i + 1) % n]
        if (y1 > y) != (y2 > y) and x < (x2 - x1) * (y - y1) / (y2 - y1) + x1:
            ic = not ic
    return ic


# ---------------------------------------------------------------- Geometri
def bant(m, alt, ust, z0, z1, hucre):
    """İki halka arasında dış yüzlü bant. alt/ust: aynı sayıda nokta (None ise tepe noktası)."""
    bm = m.bm
    a = [bm.verts.new((x, y, z0)) for x, y in alt]
    yuz = []
    if isinstance(ust, tuple):
        t = bm.verts.new((ust[0], ust[1], z1))
        for i in range(len(a)):
            yuz.append(bm.faces.new((a[i], a[(i + 1) % len(a)], t)))
    else:
        b = [bm.verts.new((x, y, z1)) for x, y in ust]
        for i in range(len(a)):
            j = (i + 1) % len(a)
            yuz.append(bm.faces.new((a[i], a[j], b[j], b[i])))
    m._boya(yuz, hucre)
    return yuz


def kapak(m, pts, z, hucre, asagi=True):
    f = m.bm.faces.new([m.bm.verts.new((x, y, z)) for x, y in pts])
    f.normal_update()
    if (f.normal.z > 0) == asagi:
        f.normal_flip()
    m._boya([f], hucre)
    return f


def disk(m, P, r, dn, hucre, n=8, dz=0.0, aci=0.0):
    f = m.bm.faces.new([m.bm.verts.new(P(r * math.cos(2 * math.pi * i / n + math.pi / n), dn,
                                          dz + r * math.sin(2 * math.pi * i / n + math.pi / n)))
                        for i in range(n)])
    f.normal_update()
    if f.normal.dot(P(0, 1, 0) - P(0, 0, 0)) < 0:
        f.normal_flip()
    m._boya([f], hucre)


def kemerli(m, P, w, h, dn, hucre, n=4):
    pts = [(-w / 2, 0), (w / 2, 0), (w / 2, h - w / 2)]
    for i in range(1, n):
        t = math.pi * i / n
        pts.append((w / 2 * math.cos(t), h - w / 2 + w / 2 * math.sin(t)))
    pts.append((-w / 2, h - w / 2))
    f = m.bm.faces.new([m.bm.verts.new(P(x, dn, z)) for x, z in pts])
    f.normal_update()
    if f.normal.dot(P(0, 1, 0) - P(0, 0, 0)) < 0:
        f.normal_flip()
    m._boya([f], hucre)


def yuz_cercevesi(c, n):
    """Duvar yüzü merkezi c ve dış normali n için yerel (yanal, dışa, yukarı) dönüşümü."""
    aci = math.atan2(-n[0], n[1])
    R = Matrix.Rotation(aci, 3, 'Z')
    base = Vector((c[0], c[1], 0))
    return (lambda dx, dn, dz: base + R @ Vector((dx, dn, dz))), aci


def yuzler(pts):
    """Her duvar yüzünün (orta, normal, uzunluk)."""
    out = []
    n = len(pts)
    for i in range(n):
        x1, y1 = pts[i]
        x2, y2 = pts[(i + 1) % n]
        L = math.hypot(x2 - x1, y2 - y1)
        out.append((((x1 + x2) / 2, (y1 + y2) / 2), ((y2 - y1) / L, -(x2 - x1) / L), L))
    return out


# ---------------------------------------------------------------- Parçalar
def govde(m, pts, kat, renk):
    """Taban (gömülü) + duvar halkası + kat silmesi. Döndürür: duvar üstü z."""
    cx = sum(p[0] for p in pts) / len(pts)
    cy = sum(p[1] for p in pts) / len(pts)
    disari = olcekle(pts, 1.03, 1.03, cx, cy)
    bant(m, disari, disari, -0.8, TABAN, renk["taban"])
    kapak(m, disari, TABAN, renk["taban"], asagi=False)
    z1 = TABAN + kat * KAT + 0.35   # saçak altında diz duvarı: pencere saçağa yapışmasın
    bant(m, pts, pts, TABAN, z1, renk["duvar"])
    m.carpisma_kabuk([(x, y, -0.8) for x, y in pts] + [(x, y, z1) for x, y in pts])
    return z1


def sazcati(m, pts, z, yuk, renk, tasma=0.18, sirt=None):
    """Saz çatı: kalın saçak + şişkin profil + tepe (koni) ya da sırt (sirt=(sx, sy))."""
    cx = sum(p[0] for p in pts) / len(pts)
    cy = sum(p[1] for p in pts) / len(pts)
    W = max(p[0] for p in pts) - min(p[0] for p in pts)
    s0 = 1 + tasma * 2.5 / max(W / 2, 1.0)
    r0 = olcekle(pts, s0, s0, cx, cy)
    kapak(m, r0, z - 0.3, renk["saz_koyu"], asagi=True)
    bant(m, r0, r0, z - 0.3, z, renk["saz_koyu"])
    if sirt:
        r1 = olcekle(pts, s0 * (0.55 + 0.45 * sirt[0]), s0 * (0.55 + 0.45 * sirt[1]), cx, cy)
        r2 = olcekle(pts, sirt[0], sirt[1], cx, cy)
        bant(m, r0, r1, z, z + yuk * 0.55, renk["saz"])
        bant(m, r1, r2, z + yuk * 0.55, z + yuk, renk["saz_acik"])
        kapak(m, r2, z + yuk, renk["saz_acik"], asagi=False)
        tepe = [(x, y, z + yuk) for x, y in r2]
    else:
        r1 = olcekle(pts, s0 * 0.62, s0 * 0.62, cx, cy)
        bant(m, r0, r1, z, z + yuk * 0.5, renk["saz"])
        bant(m, r1, (cx, cy), z + yuk * 0.5, z + yuk, renk["saz_acik"])
        tepe = [(cx, cy, z + yuk)]
    m.carpisma_kabuk([(x, y, z - 0.3) for x, y in r0] + [(x, y, z + yuk * 0.5) for x, y in r1] + tepe)
    return z + yuk


def pencere_yuvarlak(m, c, n, z, renk, r=0.5):
    P, aci = yuz_cercevesi(c, n)
    disk(m, P, r, 0.03, renk["cerceve"], n=8, dz=z)
    disk(m, P, r * 0.7, 0.06, "D11.13", n=8, dz=z)
    # parıltı
    m._levha(P(-r * 0.22, 0.065, z + r * 0.25), r * 0.22, r * 0.22, aci, "D11.14")


def kapi_kus(m, c, n, renk, w=0.75, h=1.4, sacak=True):
    P, aci = yuz_cercevesi(c, n)
    kemerli(m, P, w + 0.24, h + 0.12, 0.03, renk["cerceve"])
    kemerli(m, P, w, h, 0.06, renk["kapi"])
    m._kutu_r(P(w * 0.25, 0.1, TABAN + h * 0.45 - TABAN), (0.08, 0.08, 0.08), aci, "D11.10")
    m._kutu_r(P(0, 0.35, TABAN / 2), (w + 0.6, 0.7, TABAN), aci, renk["taban"])
    if sacak:
        # küçük saz saçak (kapı üstü)
        z = h + 0.35
        v = [P(-w / 2 - 0.35, 0.0, z + 0.25), P(w / 2 + 0.35, 0.0, z + 0.25),
             P(w / 2 + 0.35, 0.75, z - 0.15), P(-w / 2 - 0.35, 0.75, z - 0.15)]
        f = m.bm.faces.new([m.bm.verts.new(p) for p in v])
        f.normal_update()
        if f.normal.z < 0:
            f.normal_flip()
        m._boya([f], renk["saz"])
        v2 = [P(-w / 2 - 0.35, 0.75, z - 0.15), P(w / 2 + 0.35, 0.75, z - 0.15),
              P(w / 2 + 0.35, 0.75, z - 0.35), P(-w / 2 - 0.35, 0.75, z - 0.35)]
        f2 = m.bm.faces.new([m.bm.verts.new(p) for p in v2])
        f2.normal_update()
        if f2.normal.dot(P(0, 1, 0) - P(0, 0, 0)) < 0:
            f2.normal_flip()
        m._boya([f2], renk["saz_koyu"])


def kus_deligi(m, c, n, z, renk):
    """Kuş evi esintisi: koyu yuvarlak delik ve altında tünek çubuğu."""
    P, aci = yuz_cercevesi(c, n)
    disk(m, P, 0.55, 0.03, renk["cerceve"], n=10, dz=z)
    disk(m, P, 0.42, 0.06, "D3.0", n=10, dz=z)
    tc = P(0, 0.4, z - 0.75)
    m.silindir(tuple(tc), 0.06, 0.8, "D3.2", kenar=6, don_x=math.pi / 2, don_z=aci)


def baca_kus(m, x, y, z0, z1):
    m.silindir((x, y, (z0 + z1) / 2), 0.32, z1 - z0, "D6.2", kenar=6, ust_hucre="D6.0")


# ---------------------------------------------------------------- Ev
def kus_evi(m, govdeler, renk, kapi_yuzu=None, ekler=None):
    """govdeler: [{"pts":..., "kat":k, "yuk":catı yüksekliği, "sirt":None|(sx,sy), "ana":bool}]."""
    ekler = ekler or {}
    ust = {}
    for g in govdeler:
        z1 = govde(m, g["pts"], g["kat"], renk)
        ust[id(g)] = (z1, sazcati(m, g["pts"], z1, g["yuk"] * 0.85, renk, sirt=g.get("sirt"),
                                  tasma=g.get("tasma", 0.18)))
    ana = next(g for g in govdeler if g.get("ana"))
    yz = yuzler(ana["pts"])
    on = max(range(len(yz)), key=lambda i: yz[i][1][1])
    kapi_kus(m, yz[on][0], yz[on][1], renk, sacak=ekler.get("kapi_sacak", True))
    for g in govdeler:
        for i, (c, n, L) in enumerate(yuzler(g["pts"])):
            if L < 1.3:
                continue
            for k in range(g["kat"]):
                z = TABAN + k * KAT + 1.05
                q = (c[0] + n[0] * 0.5, c[1] + n[1] * 0.5)
                if any(o is not g and icinde(o["pts"], *q) and z < TABAN + o["kat"] * KAT for o in govdeler):
                    continue
                if g is ana and i == on and k == 0:
                    continue
                if g is ana and i == on and k == 1 and ekler.get("delik", True):
                    kus_deligi(m, c, n, z + 0.1, renk)
                    continue
                if (i + k) % 2 == 1 and L < 2.6:
                    continue
                pencere_yuvarlak(m, c, n, z, renk)
    for (x, y) in ekler.get("baca", ()):
        g = ana
        z1, tepe = ust[id(g)]
        baca_kus(m, x, y, z1, tepe - 0.15)
    for (x, y) in ekler.get("saksi", ()):
        gercek_saksi(m, x, y, 0.0, renk.get("cicek", "D12.1"), 0.85)
    return m


# ---------------------------------------------------------------- Renkler
def renk(duvar, cerceve, kapi, cicek="D12.1", saz=("D5.6", "D5.7", "D5.8"), taban="D6.3"):
    return {"duvar": duvar, "cerceve": cerceve, "kapi": kapi, "cicek": cicek, "taban": taban,
            "silme": "D3.2", "saz_koyu": saz[0], "saz": saz[1], "saz_acik": saz[2]}

R = {
    "Krem":      renk("D7.2", "D9.7", "D3.2", "D12.2"),
    "Seftali":   renk("D10.1", "D3.3", "D9.6", "D12.0"),
    "Hardal":    renk("D10.0", "D9.7", "D3.1", "D12.4"),
    "Nane":      renk("D10.4", "D3.3", "D13.0", "D12.1"),
    "Terrakota": renk("D10.12", "D7.4", "D9.7", "D12.0", ("D5.6", "D5.7", "D5.8")),
    "AcikSari":  renk("D10.13", "D9.6", "D3.2", "D12.3"),
    "Tas":       renk("D6.4", "D9.7", "D3.2", "D12.2", taban="D6.2"),
    "Mermer":    renk("D7.7", "D9.2", "D9.1", "D12.3", ("D5.7", "D5.8", "D5.9")),
}


def G(pts, kat, yuk, ana=False, sirt=None, tasma=0.18):
    return {"pts": pts, "kat": kat, "yuk": yuk, "ana": ana, "sirt": sirt, "tasma": tasma}


def k_tipleri():
    T = {}
    T["KusEvi01"] = (lambda: [G(elips(8.8, 6.9), 1, 2.6, True)], dict(baca=[(1.6, -0.8)]), ["Krem", "Seftali", "Nane"])
    T["KusEvi02"] = (lambda: [G(elips(8.0, 6.5), 2, 2.4, True)], {}, ["Hardal", "Krem", "AcikSari"])
    T["KusEvi03"] = (lambda: [G(elips(6.6, 7.0, cx=-1.5), 1, 2.6, True), G(elips(3.4, 3.4, 10, cx=3.0, cy=1.0), 1, 1.8)],
                     dict(baca=[(-2.6, -1.0)]), ["Seftali", "Terrakota", "Krem"])
    T["KusEvi04"] = (lambda: [G(elips(7.6, 6.4), 1, 2.3, True)], dict(baca=[(-1.4, -0.6)], saksi=[(-1.2, 3.5), (1.2, 3.5)]),
                     ["Nane", "AcikSari", "Hardal"])
    T["KusEvi05"] = (lambda: [G(elips(6.6, 7.6, cx=-1.8), 2, 2.6, True), G(elips(3.8, 4.4, 10, cx=3.2, cy=-0.8), 1, 1.9)],
                     dict(baca=[(-3.0, -1.2)]), ["Krem", "Hardal", "Seftali"])
    T["KusEvi06"] = (lambda: [G(elips(8.0, 8.0, 12), 2, 3.6, True, tasma=0.22)], {}, ["Terrakota", "Krem", "Nane"])
    T["KusEvi07"] = (lambda: [G(elips(9.0, 6.2, 14), 1, 2.2, True, sirt=(0.35, 0.08))], dict(baca=[(2.6, -0.5)]),
                     ["AcikSari", "Seftali", "Krem"])
    T["KusEvi08"] = (lambda: [G(elips(6.2, 5.6, 10), 1, 3.0, True, tasma=0.32)], dict(saksi=[(1.0, 3.2)]),
                     ["Hardal", "Nane", "Terrakota"])
    T["KusEvi09"] = (lambda: [G(elips(8.0, 8.0, 12, cx=-1.4), 2, 2.8, True), G(elips(3.2, 3.2, 8, cx=3.8, cy=-2.2), 3, 2.2)],
                     dict(baca=[(-2.8, -1.6)]), ["Krem", "Seftali", "AcikSari"])
    return T


def ks_tipleri():
    T = {}
    T["KusSiraEv01"] = (lambda: [G(yuvarlak_dik(7.0, 8.0, 1.6), 2, 2.6, True, sirt=(0.55, 0.08))], dict(delik=True),
                        ["Krem", "Terrakota", "Hardal"])
    T["KusSiraEv02"] = (lambda: [G(yuvarlak_dik(8.0, 8.5, 2.0), 2, 2.8, True, sirt=(0.5, 0.08))], dict(baca=[(2.0, -2.0)]),
                        ["Seftali", "Nane", "Krem"])
    T["KusSiraEv03"] = (lambda: [G(yuvarlak_dik(6.6, 8.0, 1.4), 2, 2.4, True, sirt=(0.08, 0.55))],
                        dict(saksi=[(-1.3, 4.3), (1.3, 4.3)]), ["AcikSari", "Krem", "Terrakota"])
    T["KusSiraEv04"] = (lambda: [G(yuvarlak_dik(7.6, 9.0, 1.8), 3, 2.6, True, sirt=(0.5, 0.08))], dict(baca=[(-2.0, -2.5)]),
                        ["Hardal", "Seftali", "Nane"])
    T["KusSiraEv05"] = (lambda: [G(yuvarlak_dik(8.4, 8.2, 2.4, 3), 2, 3.0, True)], {}, ["Krem", "AcikSari", "Seftali"])
    return T


def karakter_evleri():
    T = {}
    # Storky'nin evi (The Grove): sade tek katlı, baca, çatı penceresi yerine delik ve tünek önde
    T["StorkyEvi"] = (lambda: [G(elips(7.2, 7.6, 12, cx=-1.2), 1, 2.8, True), G(elips(2.8, 3.0, 8, cx=3.4, cy=-1.6), 1, 1.6)],
                      dict(baca=[(-2.4, -1.4)], saksi=[(0.0, 4.4)]), ["Krem"])
    # Simoné'nin villası (Cliffside burnu): mermer, iki katlı gövde + üç katlı kule + kanat
    T["SimoneVilla"] = (lambda: [G(elips(8.0, 9.0, 14, cx=-1.0), 2, 3.0, True), G(elips(3.6, 3.6, 10, cx=4.6, cy=2.2), 3, 2.6),
                                 G(elips(3.6, 4.6, 10, cx=4.2, cy=-2.0), 1, 1.8)],
                        dict(baca=[(-2.8, -2.0)], saksi=[(-2.0, 4.9), (0.0, 4.9)]), ["Mermer"])
    T["OmarEvi"] = (lambda: [G(elips(6.4, 7.0, 12, cx=-1.3), 1, 2.6, True), G(yuvarlak_dik(2.8, 4.0, 0.6, 1, cx=3.1, cy=-1.4), 1, 1.4, sirt=(0.06, 0.5))],
                    dict(baca=[(-2.4, -1.2), (3.0, -1.6)]), ["Hardal"])
    T["JaniceEvi"] = (lambda: [G(yuvarlak_dik(9.0, 7.0, 1.8), 2, 2.6, True, sirt=(0.5, 0.08))],
                      dict(saksi=[(-1.5, 3.8), (1.5, 3.8), (-3.0, 3.6)]), ["Seftali"])
    T["PercyEvi"] = (lambda: [G(elips(9.0, 7.0, 12), 2, 2.6, True)], dict(baca=[(2.2, -1.0)]), ["AcikSari"])
    T["BekciKulubesi"] = (lambda: [G(elips(7.0, 7.0, 10, cx=-1.0), 1, 2.6, True), G(elips(2.8, 3.2, 8, cx=3.0, cy=-1.4), 1, 1.6)],
                          dict(baca=[(-2.2, -1.0)]), ["Tas"])
    return T


def uret_hepsi(cikti_kok, filtre=""):
    tipler = {}
    for f in (k_tipleri, ks_tipleri, karakter_evleri):
        tipler.update(f())
    say = 0
    for tip, (gfn, ek, renkler) in tipler.items():
        if filtre and not tip.startswith(filtre):
            continue
        for rn in renkler:
            ad = f"{tip}_{rn}" if len(renkler) > 1 else tip
            m = Model(ad, palet="dunya")
            kus_evi(m, gfn(), R[rn], ekler=ek)
            m.bitir(os.path.join(cikti_kok, tip), TARIH)
            say += 1
    print("BITTI", say)


if __name__ == "__main__":
    arg = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    uret_hepsi(arg[0] if arg else r"C:\Users\SafaMaras\Documents\Others\Storky-Others\Varliklar",
               arg[1] if len(arg) > 1 else "")
