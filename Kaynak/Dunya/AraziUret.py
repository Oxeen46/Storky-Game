# Storky çıplak arazi üretici (Blender 5.x içinde çalışır).
# Girdi: DunyaPlani.json ve DunyaPlani_Kiyi.json (PlanCiz.mjs üretir).
# Çıktı: "Arazi" koleksiyonunda düz gölgeli, Palet_Dunya'ya UV'lenmiş arazi mesh'leri ve _Carpisma mesh'leri.
# Eksen: plan x (doğu) -> Blender X, plan z (kuzey) -> Blender Y, yükseklik -> Blender Z.
# Çalıştırma (Blender Python): exec(open(r"<repo>/Kaynak/Dunya/AraziUret.py", encoding="utf-8").read())

import bpy
import json
import math
import os
import numpy as np

# ---------- Ayarlar ----------

KOK = os.path.dirname(os.path.abspath(__file__)) if "__file__" in globals() else r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\Kaynak\Dunya"
PALET = os.path.join(KOK, "..", "..", "UnityProject", "Assets", "_Game", "Textures", "Palet_Dunya.png")
PARCA = 250.0          # ana ada parça boyu (m)
ADIM_ANA = 5.0         # ana ada üçgen ağı aralığı (m)
SIG_SINIR = -14.0      # bu derinliğin altında kalan üçgen atılır
CARPISMA_SINIR = -1.5  # çarpışmaya bu yüksekliğin üstüne çıkan üçgenler girer
OYNATMA = 1.2          # köşe noktalarının yatay rastgele kayması (faset görünümü)

plan = json.load(open(os.path.join(KOK, "DunyaPlani.json"), encoding="utf-8"))
kiyiVeri = json.load(open(os.path.join(KOK, "DunyaPlani_Kiyi.json"), encoding="utf-8"))
karaKiyi = {k["ad"]: np.array(k["kiyi"], dtype=np.float64) for k in kiyiVeri["karalar"]}
bolgeHaritasi = {b["ada"]: b for b in kiyiVeri["bolgeHaritalari"]}

# ---------- Matematik yardımcıları ----------

def yumusak(e0, e1, x):
    t = np.clip((x - e0) / (e1 - e0), 0.0, 1.0)
    return t * t * (3.0 - 2.0 * t)

def karistir(ix, iz, tohum):
    a = np.asarray(ix, dtype=np.int64).astype(np.uint64)
    b = np.asarray(iz, dtype=np.int64).astype(np.uint64)
    with np.errstate(over="ignore"):
        h = a * np.uint64(0x9E3779B97F4A7C15) ^ b * np.uint64(0xC2B2AE3D27D4EB4F) ^ np.uint64((tohum * 0x165667B1 + 7) & 0xFFFFFFFF)
        h ^= h >> np.uint64(29)
        h *= np.uint64(0xBF58476D1CE4E5B9)
        h ^= h >> np.uint64(32)
    return (h >> np.uint64(40)).astype(np.float64) / float(1 << 24)

def degerGurultu(x, z, hucre, tohum):
    gx, gz = x / hucre, z / hucre
    ix, iz = np.floor(gx), np.floor(gz)
    fx, fz = gx - ix, gz - iz
    u, v = fx * fx * (3 - 2 * fx), fz * fz * (3 - 2 * fz)
    a, b = karistir(ix, iz, tohum), karistir(ix + 1, iz, tohum)
    c, d = karistir(ix, iz + 1, tohum), karistir(ix + 1, iz + 1, tohum)
    return ((a + (b - a) * u) * (1 - v) + (c + (d - c) * u) * v) * 2.0 - 1.0

def fbm(x, z, hucre, tohum, kat=3):
    t, g, top = 0.0, 1.0, 0.0
    for k in range(kat):
        t = t + degerGurultu(x, z, hucre / (2 ** k), tohum + 17 * k) * g
        top += g
        g *= 0.5
    return t / top

def isaretliMesafe(px, pz, poly):
    """Kıyıya işaretli mesafe: kara içi +, deniz -."""
    d2 = np.full(px.shape, np.inf)
    ic = np.zeros(px.shape, dtype=bool)
    n = len(poly)
    for i in range(n):
        ax, az = poly[i]
        bx, bz = poly[(i + 1) % n]
        dx, dz = bx - ax, bz - az
        t = np.clip(((px - ax) * dx + (pz - az) * dz) / (dx * dx + dz * dz), 0.0, 1.0)
        qx, qz = ax + t * dx - px, az + t * dz - pz
        d2 = np.minimum(d2, qx * qx + qz * qz)
        kes = ((az > pz) != (bz > pz))
        with np.errstate(divide="ignore", invalid="ignore"):
            xk = (bx - ax) * (pz - az) / (bz - az) + ax
        ic ^= kes & (px < xk)
    d = np.sqrt(d2)
    return np.where(ic, d, -d)

def cizgiMesafe(px, pz, cizgi):
    d = np.full(px.shape, np.inf)
    for i in range(len(cizgi) - 1):
        ax, az = cizgi[i]
        bx, bz = cizgi[i + 1]
        dx, dz = bx - ax, bz - az
        t = np.clip(((px - ax) * dx + (pz - az) * dz) / (dx * dx + dz * dz), 0.0, 1.0)
        d = np.minimum(d, np.hypot(ax + t * dx - px, az + t * dz - pz))
    return d

def aciPenceresi(px, pz, merkez, yaylar):
    """Kıyı yayları (kumsal, uçurum) için 0..1 ağırlık."""
    if not yaylar:
        return np.zeros(px.shape)
    aci = np.degrees(np.arctan2(pz - merkez[1], px - merkez[0]))
    w = np.zeros(px.shape)
    for y in yaylar:
        fark = np.abs((aci - y["aci"] + 540.0) % 360.0 - 180.0)
        w = np.maximum(w, 1.0 - yumusak(y["genislik"] * 0.35, y["genislik"] * 0.5, fark))
    return w

def bulanik(a, r):
    """Ayrılabilir kutu bulanıklığı (yarıçap r hücre)."""
    def tek(b, eksen):
        b = np.moveaxis(b, eksen, 0)
        p = np.concatenate([np.repeat(b[:1], r, 0), b, np.repeat(b[-1:], r, 0)], 0)
        c = np.cumsum(np.concatenate([np.zeros((1,) + b.shape[1:]), p], 0), 0)
        out = (c[2 * r + 1:] - c[:-2 * r - 1]) / (2 * r + 1)
        return np.moveaxis(out, 0, eksen)
    return tek(tek(a, 0), 1)

# ---------- Bölge alanları (ana adalar) ----------

# Tepecikler (Oturum 28, Safa C görünüşünü seçti): bölge türüne göre yuvarlak tepelerin en büyük yüksekliği (m)
TEPE_GENLIK = {"doga": 9.0, "zeytinlik": 6.0, "yerlesim": 2.5, "simge": 1.0, "sazlik": 0.0, "liman": 0.0, "meydan": 0.0}
TEPE_HUCRE = 160.0     # tepelerin aralığı (m)
KESIF_TEPE = 3.5       # keşif adalarında hafif dalga (kanyon ve lagün hariç)
ACIK_TEPE = 8.0        # evden ve yoldan uzak açık alanda (park, çayır, koru) tepe yüksekliği (m)
ACIK_MESAFE = (18.0, 75.0)   # ev ya da yol kenarından bu aralıkta tepe sıfırdan ACIK_TEPE’ye büyür (m)
YOL_ORNEK = 2.5        # yol düzlemesi için orta çizgi örnek aralığı (m)
YOL_DUZ_PAY, YOL_DUZ_SEV = 1.5, 12.0   # yol kenarından sonra düz kalan pay ve araziye kavuşan şev (m)
EGIM_TOPRAK, EGIM_KAYA = 35.0, 46.0     # bu eğimden dik çim yüzü toprak / kaya olur (derece)

GURULTU_GENLIK = {"doga": 3.0, "sazlik": 0.35, "zeytinlik": 2.0, "yerlesim": 1.1, "liman": 0.3, "meydan": 0.15, "simge": 0.3}

class BolgeAlani:
    def __init__(self, ada):
        h = bolgeHaritasi[ada["ad"]]
        self.x0, self.z0, self.n, self.nx, self.nz = h["x0"], h["z0"], h["hucre"], h["nx"], h["nz"]
        iz = np.array(h["izgara"], dtype=np.int32).reshape(self.nz, self.nx)
        self.izgara = iz
        tipler = [b["tip"] for b in h["bolgeler"]]
        self.tipler = tipler
        genlik = np.ones(iz.shape)
        tepe = np.zeros(iz.shape)
        liman = np.zeros(iz.shape)
        sazlik = np.zeros(iz.shape)
        for bi, t in enumerate(tipler):
            genlik[iz == bi] = GURULTU_GENLIK.get(t, 1.0)
            tepe[iz == bi] = TEPE_GENLIK.get(t, 2.0)
            if t == "liman": liman[iz == bi] = 1.0
            if t == "sazlik": sazlik[iz == bi] = 1.0
        self.genlik = bulanik(genlik, 5)
        self.tepe = bulanik(tepe, 8)
        self.liman = bulanik(liman, 4)
        self.sazlik = bulanik(sazlik, 4)

    def ornekle(self, alan, px, pz):
        fx = np.clip((px - self.x0) / self.n - 0.5, 0, self.nx - 1.001)
        fz = np.clip((pz - self.z0) / self.n - 0.5, 0, self.nz - 1.001)
        i, j = np.floor(fx).astype(int), np.floor(fz).astype(int)
        u, v = fx - i, fz - j
        a = alan[j, i] * (1 - u) + alan[j, i + 1] * u
        b = alan[j + 1, i] * (1 - u) + alan[j + 1, i + 1] * u
        return a * (1 - v) + b * v

    def tip(self, px, pz):
        i = np.clip(((px - self.x0) // self.n).astype(int), 0, self.nx - 1)
        j = np.clip(((pz - self.z0) // self.n).astype(int), 0, self.nz - 1)
        r = self.izgara[j, i]
        out = np.full(px.shape, "", dtype=object)
        for bi, t in enumerate(self.tipler):
            out[r == bi] = t
        return out

# ---------- Tepeler ----------

def tepeYuksekligi(px, pz, merkez, tepeler):
    h = np.zeros(px.shape)
    for ti, t in enumerate(tepeler):
        # alan bükme: tepe kenarı daire değil, doğal kıvrımlı hat
        bukme = t["yaricap"] * 0.22
        wx = px + bukme * fbm(px, pz, t["yaricap"] * 0.6, 500 + ti)
        wz = pz + bukme * fbm(px, pz, t["yaricap"] * 0.6, 600 + ti)
        d = np.hypot(wx - (merkez[0] + t["konum"][0]), wz - (merkez[1] + t["konum"][1]))
        r, H = t["yaricap"], t["yukseklik"]
        if t.get("bicim", "kubbe") == "yayla":
            h += H * (1.0 - yumusak(0.55 * r, r, d))
        else:
            h += H * 0.5 * (1.0 + np.cos(np.pi * np.minimum(d / r, 1.0)))
    return h

# ---------- Kara profilleri ----------
# Her kara parçasının yükseklik ve renk davranışı.

ANA_TEPE_EKI = {
    "Featherby Isle": [{"konum": [-50, 40], "yukseklik": 9, "yaricap": 650, "bicim": "kubbe"}],
    "Villamar": [{"konum": [0, 0], "yukseklik": 16, "yaricap": 700, "bicim": "kubbe"}],
}
ANA_TEPE_BICIM = {"batı yaylası; batıda uçurum": "yayla"}
ANA_TEPE_YUKSEKLIK = {"Bell Tower Hill": 50}

def anaProfil(ada):
    tepeler = []
    for t in ada["tepeler"]:
        t2 = dict(t)
        t2["bicim"] = ANA_TEPE_BICIM.get(t.get("not", ""), "kubbe")
        if t.get("not") in ANA_TEPE_YUKSEKLIK: t2["yukseklik"] = ANA_TEPE_YUKSEKLIK[t["not"]]
        tepeler.append(t2)
    tepeler += ANA_TEPE_EKI.get(ada["ad"], [])
    pr = {
        "tur": "ana", "tepeler": tepeler, "kumsal": ada.get("kumsal", []), "ucurum": ada.get("ucurum", []),
        "nehir": [[ada["merkez"][0] + p[0], ada["merkez"][1] + p[1]] for p in ada["nehir"]],
        "bolge": BolgeAlani(ada), "rafGenislik": 150.0, "tepeKiyi": 70.0, "ucurumKiyi": 6.0,
        "kuru": ada["ad"] == "Villamar", "nehirProfil": None,
    }
    pr["nehirProfil"] = nehirProfili(ada, pr)
    return pr

def nehirOrnekle(cizgi, aralik=4.0):
    cizgi = np.array(cizgi, dtype=np.float64)
    noktalar = [cizgi[0]]
    for i in range(len(cizgi) - 1):
        a, b = cizgi[i], cizgi[i + 1]
        n = max(1, int(np.hypot(*(b - a)) / aralik))
        for k in range(1, n + 1):
            noktalar.append(a + (b - a) * k / n)
    return np.array(noktalar)

NEHIR_KAYNAK = 1.5     # kaynakta suyun yarı genişliği (m)
NEHIR_YARI = 8.0       # akarken yarı genişlik (m)
NEHIR_AGIZ = 6.0       # ağızda eklenen genişlik (m)
NEHIR_DENIZ = -0.25    # ağızda su seviyesi: deniz yüzeyinin hafif altı, deniz eklemi örter

def nehirProfili(ada, pr):
    """Nehir boyunca örnek noktalar, su seviyesi ve yarı genişlik.
    Kaynakta dar bir dere olarak başlar, akış boyunca genişler; ağızda genişleyip deniz seviyesinin altına iner.
    Su seviyesi oyulmamış arazinin 1,5 m altıdır ve akış yönünde hiç yükselmez."""
    poly = karaKiyi[ada["ad"]]
    cizgi = np.array(pr["nehir"], dtype=np.float64)
    # ağız denize ulaşmıyorsa son doğrultuda denize uzat
    yon = cizgi[-1] - cizgi[-2]
    yon /= np.linalg.norm(yon)
    for _ in range(40):
        s = isaretliMesafe(cizgi[-1:, 0], cizgi[-1:, 1], poly)[0]
        if s < -20.0:
            break
        cizgi = np.vstack([cizgi, cizgi[-1] + yon * 10.0])
    p = nehirOrnekle(cizgi)
    s = isaretliMesafe(p[:, 0], p[:, 1], poly)
    # denizde 25 m'den sonrası gereksiz
    son = np.argmax(s < -25.0) if (s < -25.0).any() else len(p)
    p, s = p[:son + 1], s[:son + 1]
    t = np.concatenate([[0.0], np.cumsum(np.hypot(*np.diff(p, axis=0).T))])

    yari = NEHIR_KAYNAK + (NEHIR_YARI - NEHIR_KAYNAK) * yumusak(0.0, 160.0, t) + NEHIR_AGIZ * (1.0 - yumusak(0.0, 60.0, s))
    # genişlik akış boyunca hafifçe dalgalanır: kıyı çizgisi cetvelle çizilmiş gibi durmaz
    yari = yari * (1.0 + 0.22 * fbm(t, np.zeros_like(t), 60.0, 7))

    # su seviyesi ortadaki ve iki yakadaki oyulmamış arazinin en alçağına göre: yamaçta su yana taşmaz
    pr["nehirProfil"] = None
    yon = np.gradient(p, axis=0)
    yon /= np.linalg.norm(yon, axis=1)[:, None]
    dik = np.stack([-yon[:, 1], yon[:, 0]], 1)
    hs = []
    for k in (0.0, 1.0, -1.0):
        q = p + dik * (yari + 6.0)[:, None] * k
        hs.append(yukseklik(q[:, 0], q[:, 1], poly, ada["merkez"], pr, 0)[0])
    su = np.minimum(hs[0] - 1.5, np.minimum(hs[1], hs[2]) - 0.8)
    # kıyıya yaklaşırken deniz seviyesine in (metre başına 4 cm eğim sınırı)
    su = np.minimum(su, NEHIR_DENIZ + 0.04 * np.maximum(s, 0.0))
    su = np.maximum(su, NEHIR_DENIZ)
    for i in range(1, len(su)):
        su[i] = min(su[i], su[i - 1])
    return p, su, yari

def nehirYakin(px, pz, profil):
    """Her nokta için nehrin en yakın örneğine uzaklık, oradaki su seviyesi ve yarı genişlik."""
    p, su, yari = profil
    dr = np.empty(px.shape)
    en = np.empty(px.shape, dtype=np.int64)
    for i in range(0, len(px), 4096):
        dx = px[i:i + 4096, None] - p[None, :, 0]
        dz = pz[i:i + 4096, None] - p[None, :, 1]
        d2 = dx * dx + dz * dz
        e = np.argmin(d2, axis=1)
        en[i:i + 4096] = e
        dr[i:i + 4096] = np.sqrt(d2[np.arange(len(e)), e])
    return dr, su[en], yari[en]

# Twisty Canyon'ın biçimi (Oturum 40). Koordinatlar ada merkezine göre (x doğu, z kuzey, m).
KANYON_YARI = 14.0      # kanyon tabanının yarı genişliği; uçuş hattı bundan dar olmaz (m)
KANYON_DUVAR = 21.0     # duvarın tabandan düzlüğe yatay boyu (m)
KANYON_TABAN = 3.0      # taban yüksekliği (m)
KANYON_X = np.arange(-345.0, 345.1, 3.0)
KANYON_CIZGI = np.stack([KANYON_X, 76.0 * np.sin(KANYON_X / 84.0) + 24.0 * np.sin(KANYON_X / 34.0)], axis=1)
KANYON_GENIS = [(-320, 45, 12.0), (95, 34, 9.0), (320, 45, 10.0)]   # orta çizgide x, etki yarıçapı, tabana eklenen genişlik: iki ağız ve geniş viraj
# konma rafları: orta çizgide x, yan (+1 kuzey, -1 güney), yükseklik, boy
KANYON_RAF = [(-196, 1, 20.0, 30.0), (-92, -1, 27.0, 34.0), (-34, 1, 15.0, 24.0), (128, 1, 24.0, 32.0), (212, -1, 17.0, 30.0)]
KANYON_MESA = [(118, -66, 25.0, 15.0), (-172, -152, 19.0, 11.0), (232, 104, 17.0, 10.0)]   # düz tepeli kaya: x, z, yarıçap, yükseklik
KANYON_OMUZ = [(281, 62, 40.0, 19.0), (97, 46, 34.0, 23.0)]   # yalının üstündeki alçak basamak: açı, açı genişliği, kıyıdan boy, yükseklik

def kanyonOlc(px, pz, merkez):
    """Kanyonun orta çizgisine gerçek uzaklık, en yakın noktanın x'i, yan (+1 kuzey) ve oradaki tabanın yarı genişliği."""
    lx, lz = px - merkez[0], pz - merkez[1]
    d, u, yan = np.full(px.shape, np.inf), np.zeros(px.shape), np.ones(px.shape)
    for (ax, az), (bx, bz) in zip(KANYON_CIZGI[:-1], KANYON_CIZGI[1:]):
        dx, dz = bx - ax, bz - az
        t = np.clip(((lx - ax) * dx + (lz - az) * dz) / (dx * dx + dz * dz), 0.0, 1.0)
        q = np.hypot(ax + t * dx - lx, az + t * dz - lz)
        m = q < d
        d[m], u[m], yan[m] = q[m], (ax + t * dx)[m], np.where(dx * (lz - az) - dz * (lx - ax) >= 0, 1.0, -1.0)[m]
    yari = np.full(px.shape, KANYON_YARI)
    for gx, r, ek in KANYON_GENIS:
        yari += ek * (1.0 - yumusak(0.2 * r, r, np.abs(u - gx)))
    # duvardaki girinti ve çıkıntılar: yalnız dışa doğru, uçuş hattı daralmaz
    yari += 6.0 * np.clip(fbm(px, pz, 34.0, 811, 2) * 1.6, 0.0, 1.0)
    return d, u, yan, yari

def kanyonDuzluk(px, pz, merkez, s, kara, tohum):
    """Kanyon oyulmadan önceki düzlük: güney yanı alçak, düz tepeli kayalar, yalının üstünde basamak."""
    lx, lz = px - merkez[0], pz - merkez[1]
    guney = 1.0 - yumusak(-14.0, 14.0, lz - np.interp(lx, KANYON_CIZGI[:, 0], KANYON_CIZGI[:, 1]))
    kara = 3.0 + (kara - 3.0) * (1.0 - 0.20 * guney)
    for i, (mx, mz, r, h) in enumerate(KANYON_MESA):
        d = np.hypot(lx - mx, lz - mz) + 7.0 * fbm(px, pz, 24.0, 830 + i, 2)
        etek = 1.0 - yumusak(r + 5.0, r + 17.0, d)
        govde = 1.0 - yumusak(r, r + 6.0, d)
        kara = kara + h * (0.26 * etek + 0.74 * govde)
    for i, (aci, genis, boy, h) in enumerate(KANYON_OMUZ):
        w = aciPenceresi(px, pz, merkez, [{"aci": aci, "genislik": genis}])
        ic = yumusak(boy - 9.0, boy, s + 7.0 * fbm(px, pz, 40.0, 850 + i, 2) + (1.0 - w) * (boy + 12.0))
        kara = np.where(w > 0.0, np.minimum(kara, h + 1.2 * fbm(px, pz, 30.0, 860 + i, 2) + np.maximum(kara - h, 0.0) * ic), kara)
    return kara

def kanyonOy(px, pz, merkez, kara):
    """Dar yarık: düz taban, dik duvar, seçilen yerlerde konulabilen düz raf."""
    d, u, yan, yari = kanyonOlc(px, pz, merkez)
    ust = np.maximum(kara - KANYON_TABAN, 0.0)
    e = d - yari
    duvar = ust * yumusak(0.0, KANYON_DUVAR, e)
    for rx, ry, h, boy in KANYON_RAF:
        i = int(np.argmin(np.abs(KANYON_CIZGI[:, 0] - rx)))
        yol = np.concatenate([[0.0], np.cumsum(np.hypot(*np.diff(KANYON_CIZGI, axis=0).T))])
        w = (1.0 - yumusak(boy / 2.0, boy / 2.0 + 7.0, np.abs(np.interp(u, KANYON_CIZGI[:, 0], yol) - yol[i]))) * (yan == ry)
        g = np.minimum(h - KANYON_TABAN, ust)
        rafli = g * yumusak(0.0, 7.0, e) + (ust - g) * yumusak(17.0, 28.0, e)
        duvar = duvar * (1.0 - w) + rafli * w
    return np.minimum(kara, KANYON_TABAN + duvar)

# Sunny Lagoon'un biçimi (Oturum 40)
LAGUN_KUMUL = [(176, -40, 46.0, 3.8), (-176, 62, 40.0, 3.0), (128, 118, 38.0, 2.6), (-122, -118, 36.0, 2.4)]   # kum tepesi: x, z, yarıçap, yükseklik
LAGUN_PLAJ = (-14, 106, 70.0, 25.0, 1.9)   # iskelenin başındaki kuş plajı: x, z, yarı en, yarı boy, düz kumun yüksekliği
LAGUN_ADACIK = (-62, -34, 13.0, 1.35)   # lagündeki kum adacığı: x, z, yarıçap, yükseklik

def lagunIci(px, pz, merkez, tohum):
    """1: lagün ve kanal suyu, 0: kara. İç kıyı yuvarlak değil, girintili koylardan oluşur."""
    lx, lz = px - merkez[0], pz - merkez[1]
    a = np.arctan2(lz, lx / 1.15)
    k = 1.0 + 0.10 * np.sin(2.0 * a + 2.4) + 0.075 * np.sin(3.0 * a + 0.9) + 0.045 * np.sin(5.0 * a + 1.7)
    dn = np.hypot(lx / 1.15, lz) / k + 9.0 * fbm(px, pz, 62.0, tohum + 71, 2) + 4.0 * fbm(px, pz, 26.0, tohum + 75, 2)
    ic = 1.0 - yumusak(80.0, 124.0, dn)
    agiz = (1.0 - yumusak(16.0, 32.0, np.abs(lx - 20.0 - 9.0 * np.sin(lz / 31.0)) + 5.0 * fbm(px, pz, 34.0, tohum + 73, 2))) * (lz < 0)
    return np.maximum(ic, agiz)

def kucukProfil(ada):
    R = max(ada["yaricap"])
    ad, H = ada["ad"], ada["yukseklik"]
    p = {"tur": ada["tur"], "kumsal": [], "ucurum": [], "nehir": None, "bolge": None, "kuru": False,
         "rafGenislik": 60.0, "sigSinir": -10.0, "tepeKiyi": 10.0, "ucurumKiyi": 6.0, "kanyon": False, "lagun": False, "kizil": False, "cicek": False}
    if ad == "Twisty Canyon":
        p.update(tepeler=[{"konum": [0, 0], "yukseklik": H, "yaricap": R * 1.25, "bicim": "yayla"}], tepeKiyi=7.0, kanyon=True, kizil=True)
    elif ad == "Sunny Lagoon":
        p.update(tepeler=[{"konum": [0, 0], "yukseklik": H, "yaricap": R * 0.95, "bicim": "kubbe"}], tepeKiyi=80.0, lagun=True, tumKumsal=True)
    elif ad == "Windmill Knoll":
        p.update(tepeler=[{"konum": [20, 10], "yukseklik": H, "yaricap": R * 1.05, "bicim": "kubbe"}], tepeKiyi=70.0, cicek=True)
    elif ad == "Rookstone Fort":
        p.update(tepeler=[{"konum": [0, 0], "yukseklik": H, "yaricap": R * 1.2, "bicim": "yayla"}], tepeKiyi=8.0)
    else:  # adacık
        p.update(tepeler=[{"konum": [0, 0], "yukseklik": H, "yaricap": R * 1.1, "bicim": "yayla"}], tepeKiyi=7.0, rafGenislik=40.0, sigSinir=-8.0)
    return p

def kayaProfil(k):
    return {"tur": "kaya", "kumsal": [], "ucurum": [], "nehir": None, "bolge": None, "kuru": False,
            "tepeler": [{"konum": [0, 0], "yukseklik": k["yukseklik"], "yaricap": k["yaricap"] * 1.15, "bicim": "kubbe"}],
            "rafGenislik": 14.0, "sigSinir": -4.0, "tepeKiyi": 3.0, "ucurumKiyi": 3.0,
            "duzTepe": 5.0 if k["tur"] == "buyuk" else 3.4}   # leylek konsun: tepede en az 4 x 4 m yatay yer (not 42, Oturum 38)

# ---------- Yükseklik ----------

def yukseklik(px, pz, poly, merkez, pr, tohum):
    s = isaretliMesafe(px, pz, poly)
    ucurum = aciPenceresi(px, pz, merkez, pr["ucurum"])
    kumsal = np.ones(px.shape) if pr.get("tumKumsal") else aciPenceresi(px, pz, merkez, pr["kumsal"])

    # deniz tarafı: kıyıdan açığa doğru yavaşça derinleşen sığlık
    raf = pr["rafGenislik"] * (1 - kumsal) * (1 - ucurum) + pr["rafGenislik"] * 1.5 * kumsal + 45.0 * ucurum
    deniz = -0.6 - 15.0 * yumusak(0.0, raf, -s) - 2.5 * ucurum * yumusak(0.0, 6.0, -s)

    # kara tarafı
    # kumsalın alçaklığı içeride söner: yay sınırı ada merkezine kadar çizgi bırakmasın
    alcak = kumsal * (1.0 - yumusak(50.0, 170.0, s)) if pr["tur"] == "ana" else kumsal
    yukselis = (1.0 + 2.5 * yumusak(0.0, 110.0, s)) * (1 - alcak) + (0.5 + 1.5 * yumusak(0.0, 90.0, s)) * alcak
    tepeK = pr["tepeKiyi"] * (1 - ucurum) + pr["ucurumKiyi"] * ucurum
    tepe = tepeYuksekligi(px, pz, merkez, pr["tepeler"]) * yumusak(0.0, tepeK, s)
    kara = yukselis + tepe

    genlik = np.full(px.shape, 4.0 if pr.get("kizil") else 1.6)
    if pr["bolge"] is not None:
        b = pr["bolge"]
        genlik = b.ornekle(b.genlik, px, pz)
        liman = b.ornekle(b.liman, px, pz)
        sazlik = b.ornekle(b.sazlik, px, pz)
        kara = kara + (1.6 - kara) * 0.85 * liman
        kara = kara + (0.7 - kara) * 0.8 * sazlik
    gurultu = (fbm(px, pz, 90.0, tohum) + 0.35 * fbm(px, pz, 22.0, tohum + 5)) * genlik * yumusak(0.0, 45.0, s)
    if pr["tur"] == "kaya":
        gurultu = fbm(px, pz, 7.0, tohum) * 1.5 * yumusak(0.0, 4.0, s)
    kara = kara + gurultu
    if pr.get("duzTepe"):
        rd = pr["duzTepe"]
        ust = 1.1 + tepeYuksekligi(np.array([merkez[0] + rd * 0.6]), np.array([merkez[1]]), merkez, pr["tepeler"])[0]
        w = 1.0 - yumusak(rd, rd + 2.0, np.hypot(px - merkez[0], pz - merkez[1]))
        kara = kara * (1 - w) + ust * w
    # tepecikler: kıyıdan içeri doğru başlayan yuvarlak tepeler
    tg = None
    if pr["bolge"] is not None:
        tg = b.ornekle(b.tepe, px, pz)
        if pr.get("acikAgac") is not None:
            agac, yari = pr["acikAgac"]
            d = np.empty(px.shape)
            for i in range(len(px)):
                _, j, uz = agac.find((float(px[i]), float(pz[i]), 0.0))
                d[i] = uz - yari[j]
            tg = np.maximum(tg, ACIK_TEPE * yumusak(ACIK_MESAFE[0], ACIK_MESAFE[1], d))
    elif pr["tur"] == "kesif" and not pr.get("kanyon") and not pr.get("lagun"):
        tg = np.full(px.shape, KESIF_TEPE)
    if tg is not None:
        t = yumusak(0.2, 0.85, 0.5 + 0.5 * fbm(px, pz, TEPE_HUCRE, tohum + 900, 2))
        kara = kara + t * tg * yumusak(15.0, 80.0, s)
    if pr["bolge"] is not None:  # içeride deniz seviyesinin altına inen çukur kalmasın
        taban = (1.2 - 0.8 * np.clip(sazlik, 0.0, 1.0)) * yumusak(6.0, 34.0, s)
        kara = np.where(s > 6.0, np.maximum(kara, taban), kara)
    if pr.get("kanyon"):
        kara = kanyonDuzluk(px, pz, merkez, s, kara, tohum)
    if pr.get("lagun"):
        kara = kara + 1.3 * fbm(px, pz, 38.0, tohum + 79, 2) * yumusak(8.0, 40.0, s)
        for kx, kz, r, h in LAGUN_KUMUL:
            kara = kara + h * (1.0 - yumusak(0.15 * r, r, np.hypot(px - merkez[0] - kx, (pz - merkez[1] - kz) * 1.25) + 0.24 * r * fbm(px, pz, 34.0, tohum + 81, 2))) * yumusak(4.0, 26.0, s)
        kara = kara + np.maximum(0.0, 0.55 - 0.75 * kara) * yumusak(4.0, 16.0, s)   # kumsalda dalganın çıkacağı çukur kalmaz
        bx, bz, bw, bd, bh = LAGUN_PLAJ
        g = 0.16 * fbm(px, pz, 28.0, tohum + 83, 2)   # iki uçta geçiş uzundur, su yanında düzlük suya kadar sürer: kıyı basamak yapmaz
        w = (1.0 - yumusak(0.45, 1.35, np.abs(px - merkez[0] - bx) / bw + g)) * (1.0 - yumusak(0.72, 1.2, np.maximum(pz - merkez[1] - bz, 0.0) / bd + g)) * yumusak(8.0, 52.0, pz - merkez[1])
        kara = kara + (bh + 0.012 * (pz - merkez[1] - bz) - kara) * w
    if pr.get("hamKara"):
        return kara, s, kumsal, ucurum

    # yollar: enine yatay; yükseklik yolun orta çizgisinden (boyunca yumuşatılmış) gelir
    if pr.get("yolAgac") is not None:
        agac, yh, yari = pr["yolAgac"]
        d, hh = np.empty(px.shape), np.empty(px.shape)
        for i in range(len(px)):
            _, j, uz = agac.find((float(px[i]), float(pz[i]), 0.0))
            d[i], hh[i] = uz - yari[j], yh[j]
        w = (1.0 - yumusak(YOL_DUZ_PAY, YOL_DUZ_SEV, d)) * (s > 0)
        kara = kara + (hh - kara) * w

    # yapı düzlükleri: eğimli yerde evin altı yatay, çevresi yumuşak şevle araziye kavuşur
    if pr.get("duzlukler"):
        agirlik, toplam, enBuyuk = np.zeros(px.shape), np.zeros(px.shape), np.zeros(px.shape)
        for dx0, dz0, yaw, en, boy, h0, pay, sev in pr["duzlukler"]:
            r = math.hypot(en, boy) / 2 + sev
            ix = np.nonzero((np.abs(px - dx0) < r) & (np.abs(pz - dz0) < r))[0]
            if not len(ix):
                continue
            dx, dz = px[ix] - dx0, pz[ix] - dz0
            a = np.abs(dx * math.cos(yaw) - dz * math.sin(yaw)) - en / 2
            b = np.abs(dx * math.sin(yaw) + dz * math.cos(yaw)) - boy / 2
            u = np.hypot(np.maximum(a, 0), np.maximum(b, 0)) + np.minimum(np.maximum(a, b), 0)
            w = 1.0 - yumusak(pay, sev, u)
            agirlik[ix] += w ** 3
            toplam[ix] += w ** 3 * h0
            enBuyuk[ix] = np.maximum(enBuyuk[ix], w)
        var = agirlik > 0
        kara[var] = kara[var] * (1 - enBuyuk[var]) + toplam[var] / agirlik[var] * enBuyuk[var]

    # rıhtım düz bir taş alandır; deniz kenarını RihtimDuz01 duvarı kapatır
    for rpts in pr.get("rihtimlar", []):
        du = np.where(alanIci(px, pz, rpts), 0.0, cizgiyeUzaklik(px, pz, np.vstack([rpts, rpts[:1]])))
        w = 1.0 - yumusak(1.0, 10.0, du)
        kara = kara * (1 - w) + RIHTIM_KOT * w

    # yamaç yolu: iskeleden platoya sabit eğimle çıkan oyma yol
    for rpts, h0, h1, duz in pr.get("rampalar", []):
        u, en, sYol = np.zeros(px.shape), np.full(px.shape, 1e9), np.zeros(px.shape)
        L, top = 0.0, np.hypot(*np.diff(rpts, axis=0).T).sum()
        sR = isaretliMesafe(rpts[:, 0], rpts[:, 1], poly)
        for k, (a, b) in enumerate(zip(rpts[:-1], rpts[1:])):
            v, l2 = b - a, float(((b - a) ** 2).sum())
            t = np.clip(((px - a[0]) * v[0] + (pz - a[1]) * v[1]) / l2, 0, 1)
            d = np.hypot(px - a[0] - t * v[0], pz - a[1] - t * v[1])
            u = np.where(d < en, (L + t * math.sqrt(l2)) / top, u)
            sYol = np.where(d < en, sR[k] + t * (sR[k + 1] - sR[k]), sYol)
            en = np.minimum(en, d)
            L += math.sqrt(l2)
        hr = h0 + (h1 - h0) * np.clip((u * top - duz) / (top - duz), 0.0, 1.0)
        # yolla deniz arasında kalan ince kaya yüzgeci alçalır: yol denize açık, yamaç tek parça görünür
        denizde = yumusak(0.0, 4.0, sYol - s) * (1.0 - yumusak(20.0, 30.0, en))
        kara = kara - denizde * np.maximum(0.0, kara - (hr + 0.7 + 0.12 * en))
        w = 1.0 - yumusak(4.6, 10.5, en)
        kara = kara * (1 - w) + hr * w

    # nehir yatağı: su seviyesinin altına oyulur; düz taban yarı genişliğin 1 m içinde biter,
    # şev suyun kenarından 7 m dışarıda araziye kavuşur. Su şeridi şevin içine gömülür, kenarı görünmez.
    if pr.get("nehirProfil") is not None:
        dr, su, yari = nehirYakin(px, pz, pr["nehirProfil"])
        yatak = su - 1.2 * np.clip(yari / 4.0, 0.35, 1.0)
        w = 1.0 - yumusak(yari - 1.0, yari + 7.0, dr)
        oyulmus = kara * (1 - w) + np.minimum(kara, yatak) * w
        # suyun kenarından dışarısı su yüzeyinin altına inmez (alçak kıyıda şerit kenarı açıkta kalmasın)
        kiyi = np.minimum(kara, su + 0.3)
        kara = np.where(dr > yari + 1.0, np.maximum(oyulmus, kiyi), oyulmus)

    # göl: plandaki gol alanı su seviyesinin altına oyulur, kıyısı suyun hafif üstünde kalır
    for gpts, sev in pr.get("goller", []):
        ic = alanIci(px, pz, gpts)
        du = cizgiyeUzaklik(px, pz, np.vstack([gpts, gpts[:1]]))
        icH = sev - 0.5 - 1.3 * yumusak(0.0, 12.0, du)
        kara = np.where(ic, np.minimum(kara, icH), kara)
        kiyiH = sev + 0.25 + (kara - sev - 0.25) * yumusak(0.0, 7.0, du)
        kara = np.where(~ic & (du < 7.0), np.minimum(kara, np.maximum(kiyiH, sev + 0.25)), kara)

    # kanyon: adayı kıvrılarak geçen dar yarık
    if pr.get("kanyon"):
        kara = kanyonOy(px, pz, merkez, kara)

    # lagün: içte deniz suyuyla dolan çukur, güneye açılan ağız
    if pr.get("lagun"):
        cukur = lagunIci(px, pz, merkez, tohum)
        kara = kara * (1 - cukur) + (-2.5) * cukur
        deniz = np.minimum(deniz, -0.6 - 1.9 * cukur)   # ağzın önünde sığ eşik kalmaz
        ax, az, ar, ah = LAGUN_ADACIK
        da = np.hypot(px - merkez[0] - ax, (pz - merkez[1] - az) * 1.35) + 3.0 * fbm(px, pz, 18.0, tohum + 77, 2)
        kara = np.maximum(kara, -2.5 + (ah + 2.5) * (1.0 - yumusak(ar * 0.45, ar * 1.9, da)))

    h = np.where(s > 0, kara, deniz)
    # rıhtım kıyının RIHTIM_KENAR açığına kadar düz uzar, sonra dik iner; kenarı duvar modelinin içinde kalır
    for rpts in pr.get("rihtimlar", []):
        ic = alanIci(px, pz, rpts) & (s <= 0.5)
        h = np.where(ic, np.where(s > -RIHTIM_KENAR - 0.4, RIHTIM_KOT, np.minimum(h, -5.0)), h)
    return h, s, kumsal, ucurum

# ---------- Renk (palet hücresi) ----------

def hucreUV(satir, sutun):
    return (sutun * 16 + 8) / 256.0, 1.0 - (satir * 16 + 8) / 256.0

def paletSatiri(v):
    """Doku koordinatından palet satırı."""
    return np.rint(((1.0 - v) * 256.0 - 8.0) / 16.0).astype(int)

def sec(secenekler, r):
    """secenekler: [(satir, sutun, agirlik)], r: 0..1 dizi -> (satir, sutun)."""
    w = np.array([s[2] for s in secenekler], dtype=np.float64)
    sinir = np.cumsum(w) / w.sum()
    idx = np.searchsorted(sinir, r, side="right").clip(0, len(secenekler) - 1)
    satir = np.array([s[0] for s in secenekler])[idx]
    sutun = np.array([s[1] for s in secenekler])[idx]
    return satir, sutun


# ---------- Yerleşim boyası (Yerlesim_Uretilen.json: yollar ve alanlar) ----------
# Alanlar zemine renk verir (meydan taş, tarla şeritli, çiçek tarlası benekli); yollar alanların üstüne çizilir.
# Hücreler Palet_Dunya (satır, sütun, ağırlık). Yol 5 m'lik üçgen ağında kesintisiz görünsün diye
# en az 2,6 m yarı genişlikle boyanır.

YERLESIM = json.load(open(os.path.join(KOK, "Yerlesim_Uretilen.json"), encoding="utf-8"))
YER_ADA = {a["ad"]: a for a in YERLESIM["adalar"]}
YERLESTIRME = json.load(open(os.path.join(KOK, "Yerlestirme.json"), encoding="utf-8"))["adalar"]

ALAN_RENK = {
    "meydan": [(6, 9, 1)],
    "avlu": [(6, 4, 1)],
    "rihtim": [(6, 3, 1)],
    "park": [(0, 10, 3), (0, 11, 1)],
    "orman": [(0, 6, 3), (0, 7, 1)],
    # koru ve meyve bahçesi boyanmaz: plandaki dikdörtgenler temsilî, görünüşü ağaçlar verir
    "cayir": [(0, 12, 2), (0, 13, 2), (0, 14, 1)],
    "gol": [(5, 2, 1)],
    "kumsal": [(5, 2, 3), (5, 3, 1)],
    "zeytinlik": [(0, 13, 4), (4, 4, 1)],
    "sazlik": [(1, 3, 1), (1, 2, 1)],
}
KESKIN_ALAN = ("meydan", "avlu", "rihtim", "tarla", "bahce", "gol")  # kenarı düz kalanlar; ötekiler gürültüyle yumuşar

CICEK = [(12, 0, 3), (12, 3, 2), (12, 5, 2), (12, 7, 2), (12, 2, 1)]
YOL_RENK = {
    "Featherby Isle": {"cadde": (6, 9), "sokak": (6, 8), "aralik": (6, 8), "patika": (4, 4)},
    "Villamar": {"cadde": (6, 4), "sokak": (6, 9), "aralik": (6, 9), "patika": (4, 4)},
}
YAYA_EK = 2.0   # dükkânlı yaya sokağının taşı yolun kenarından ev duvarına kadar uzanır (m)
YOL_VARSAYILAN = {"cadde": (6, 8), "sokak": (6, 8), "aralik": (4, 4), "patika": (4, 4)}

def cizgiyeUzaklik(px, pz, pts):
    """En yakın uzaklık: noktalar (px, pz) ile çoklu çizgi pts (n, 2)."""
    d = np.full(px.shape, 1e9)
    for (ax, az), (bx, bz) in zip(pts[:-1], pts[1:]):
        vx, vz = bx - ax, bz - az
        t = np.clip(((px - ax) * vx + (pz - az) * vz) / (vx * vx + vz * vz + 1e-9), 0, 1)
        d = np.minimum(d, np.hypot(px - ax - t * vx, pz - az - t * vz))
    return d

def alanIci(px, pz, pts):
    """Çokgen içi (çift-tek kuralı)."""
    ic = np.zeros(px.shape, dtype=bool)
    n = len(pts)
    for i in range(n):
        x1, z1 = pts[i]
        x2, z2 = pts[(i + 1) % n]
        ic ^= ((z1 > pz) != (z2 > pz)) & (px < (x2 - x1) * (pz - z1) / (z2 - z1 + 1e-12) + x1)
    return ic

def disarida(pts, cx, cz, pay):
    return (pts[:, 0].max() < cx.min() - pay or pts[:, 0].min() > cx.max() + pay or
            pts[:, 1].max() < cz.min() - pay or pts[:, 1].min() > cz.max() + pay)

# ---------- Mesh kurulumu ----------

def malzeme():
    m = bpy.data.materials.get("Dunya")
    if m is None:
        m = bpy.data.materials.new("Dunya")
        m.use_nodes = True
        nt = m.node_tree
        bsdf = next(n for n in nt.nodes if n.type == "BSDF_PRINCIPLED")
        tex = nt.nodes.new("ShaderNodeTexImage")
        img = bpy.data.images.load(os.path.abspath(PALET), check_existing=True)
        tex.image = img
        tex.interpolation = "Closest"
        nt.links.new(tex.outputs["Color"], bsdf.inputs["Base Color"])
        bsdf.inputs["Roughness"].default_value = 0.9
    return m

def koleksiyon(ad, ust=None):
    c = bpy.data.collections.get(ad)
    if c is None:
        c = bpy.data.collections.new(ad)
        (ust or bpy.context.scene.collection).children.link(c)
    return c

def nesneKur(ad, kol, verts, tris, uv, konum):
    eski = bpy.data.objects.get(ad)
    if eski is not None:
        me = eski.data
        bpy.data.objects.remove(eski)
        if me.users == 0: bpy.data.meshes.remove(me)
    me = bpy.data.meshes.new(ad)
    me.from_pydata(verts.tolist(), [], tris.tolist())
    me.update()
    if uv is not None:
        lay = me.uv_layers.new(name="UVMap")
        # her üçgenin 3 köşesi aynı hücre merkezine
        u, v = uv
        dizi = np.repeat(np.stack([u, v], 1), 3, axis=0).astype(np.float32).ravel()
        lay.data.foreach_set("uv", dizi)
        me.materials.append(malzeme())
    me.polygons.foreach_set("use_smooth", np.zeros(len(me.polygons), dtype=bool))
    me.update()
    o = bpy.data.objects.new(ad, me)
    o.location = (konum[0], konum[1], 0.0)
    kol.objects.link(o)
    return o

def izgaraMesh(xs, zs, poly, merkez, pr, tohum, kenarSabit):
    """xs, zs: 1B koordinat dizileri. Dönüş: köşe dizisi (N,3) dünya, üçgen dizisi, üçgen bilgileri."""
    X, Z = np.meshgrid(xs, zs)
    nx, nz = len(xs), len(zs)
    # faset görünümü için iç köşelere tohumlu yatay kayma
    gx = np.round(X / 0.5).astype(np.int64)
    gz = np.round(Z / 0.5).astype(np.int64)
    jx = (karistir(gx, gz, 11) - 0.5) * 2 * OYNATMA
    jz = (karistir(gx, gz, 23) - 0.5) * 2 * OYNATMA
    if kenarSabit:
        # parça kenarı düz kalır: Unity uzakta sadeleştirirken (Mesh LOD) düz kenar iki parçada aynı kalır, çatlak açılmaz
        kenarX = np.isclose(np.mod(X, PARCA), 0.0) | np.isclose(np.mod(X, PARCA), PARCA)
        kenarZ = np.isclose(np.mod(Z, PARCA), 0.0) | np.isclose(np.mod(Z, PARCA), PARCA)
        jx = np.where(kenarX | kenarZ, 0.0, jx)
        jz = np.where(kenarX | kenarZ, 0.0, jz)
    else:
        kenar = np.zeros(X.shape, dtype=bool)
        kenar[0, :] = kenar[-1, :] = True
        kenar[:, 0] = kenar[:, -1] = True
        jx = np.where(kenar, 0.0, jx)
        jz = np.where(kenar, 0.0, jz)
    if pr.get("duzTepe"):   # konma düzlüğünün köşeleri yerinde kalır
        tepe = np.hypot(X - merkez[0], Z - merkez[1]) < pr["duzTepe"]
        jx, jz = np.where(tepe, 0.0, jx), np.where(tepe, 0.0, jz)
    PX, PZ = (X + jx).ravel(), (Z + jz).ravel()
    for rpts in pr.get("rihtimlar", []):   # rıhtım kenarına yakın köşeler tam kenar çizgisine oturur
        ix = np.nonzero(alanIci(PX, PZ, rpts) & ((jx != 0) | (jz != 0)).ravel())[0]
        uz = lambda a, b: isaretliMesafe(a, b, poly)
        s0 = uz(PX[ix], PZ[ix])
        ix, s0 = ix[np.abs(s0 + RIHTIM_KENAR) < 2.7], s0[np.abs(s0 + RIHTIM_KENAR) < 2.7]
        gx, gz = uz(PX[ix] + 0.5, PZ[ix]) - uz(PX[ix] - 0.5, PZ[ix]), uz(PX[ix], PZ[ix] + 0.5) - uz(PX[ix], PZ[ix] - 0.5)
        l2 = gx * gx + gz * gz + 1e-9
        PX[ix] += (-RIHTIM_KENAR - s0) * gx / l2
        PZ[ix] += (-RIHTIM_KENAR - s0) * gz / l2
    H, S, KUM, UC = yukseklik(PX, PZ, poly, merkez, pr, tohum)
    verts = np.stack([PX, PZ, H], 1)

    idx = np.arange(nx * nz).reshape(nz, nx)
    a, b = idx[:-1, :-1].ravel(), idx[:-1, 1:].ravel()
    c, d = idx[1:, :-1].ravel(), idx[1:, 1:].ravel()
    # köşegen: yükseklik farkı küçük olanı seç (daha düzgün yüzey)
    k1 = np.abs(H[a] - H[d]) <= np.abs(H[b] - H[c])
    t1 = np.where(k1[:, None], np.stack([a, b, d], 1), np.stack([a, b, c], 1))
    t2 = np.where(k1[:, None], np.stack([a, d, c], 1), np.stack([b, d, c], 1))
    tris = np.concatenate([t1, t2], 0)
    return verts, tris, H, S, KUM

# ---------- Ana ada boyası: temiz kesilmiş renk sınırları ----------
# Safa'nın onayladığı örnek (Oturum 25, 2026-12-12_AraziBoya_Ornek): her renk bölgesi köşelerde bir "alan" değeridir;
# üçgenler alanın 0 çizgisi boyunca kesilir, sınırda üçgen dişi kalmaz. Yüzeyin biçimi değişmez, çarpışma kesilmemiş ağdır.
# Bütün ada tek ağ olarak kesilir, sonra 250 m'lik parçalara ayrılır: komşu parçalar aynı köşeleri paylaşır.

TON_SINIR = [-0.42, -0.14, 0.14, 0.42, 0.70]   # çim tonu basamakları: palet satır 0, sütun 8-13
KASABA_SET = ("E", "S")                        # sıra evli eski kasaba: bahçe yerine taş zemin
TAS_ZEMIN = ("meydan", "avlu", "rihtim")
KATMAN_BOY = 4.0                               # uçurumdaki kaya şeritlerinin kalınlığı (m)

def bol(V, T, K, F, ad, maske=None):
    """Üçgenleri F[ad] = 0 çizgisinden keser. K: her üçgenin kesilmemiş ağdaki sırası. maske verilirse yalnızca o üçgenlerin
    kenarları kesilir (aynı kenarı paylaşan komşu da bölünür, çatlak açılmaz)."""
    f = F[ad].copy()
    n = len(V)
    aday = T if maske is None else T[maske]
    if not len(aday):
        return V, T, K, F
    e = np.concatenate([aday[:, [0, 1]], aday[:, [1, 2]], aday[:, [2, 0]]])
    e = np.sort(e, axis=1)
    e = e[f[e[:, 0]] * f[e[:, 1]] < 0]
    e = np.unique(e, axis=0)
    if len(e):  # çizgiye çok yakın köşe: çizgi o köşeden geçsin (iğne üçgen çıkmasın)
        o = f[e[:, 0]] / (f[e[:, 0]] - f[e[:, 1]])
        f[e[o < 0.14, 0]] = 0.0
        f[e[o > 0.86, 1]] = 0.0
        e = e[f[e[:, 0]] * f[e[:, 1]] < 0]
    F[ad] = f
    if not len(e):
        return V, T, K, F
    o = (f[e[:, 0]] / (f[e[:, 0]] - f[e[:, 1]]))
    V = np.vstack([V, V[e[:, 0]] * (1 - o)[:, None] + V[e[:, 1]] * o[:, None]])
    for k in F:
        F[k] = np.concatenate([F[k], F[k][e[:, 0]] * (1 - o) + F[k][e[:, 1]] * o])
    F[ad][n:] = 0.0
    anahtar = e[:, 0].astype(np.int64) * n + e[:, 1]   # np.unique sıralı döndürür
    def orta(a, b):
        q = np.minimum(a, b).astype(np.int64) * n + np.maximum(a, b)
        i = np.clip(np.searchsorted(anahtar, q), 0, len(anahtar) - 1)
        return np.where(anahtar[i] == q, n + i, -1)
    M = np.stack([orta(T[:, 0], T[:, 1]), orta(T[:, 1], T[:, 2]), orta(T[:, 2], T[:, 0])], 1)
    say = (M >= 0).sum(1)
    kalan = say == 0
    yT, yK = [T[kalan]], [K[kalan]]
    for s in (1, 2):
        sec_ = say == s
        if not sec_.any():
            continue
        t, m, k = T[sec_], M[sec_], K[sec_]
        # tek kesik: kesik kenar ab olsun; çift kesik: kesilmeyen kenar bc olsun
        don = np.argmax(m >= 0, axis=1) if s == 1 else (np.argmax(m < 0, axis=1) + 2) % 3
        i = np.arange(len(t))
        a, b, c = t[i, don], t[i, (don + 1) % 3], t[i, (don + 2) % 3]
        ab, ca = m[i, don], m[i, (don + 2) % 3]
        if s == 1:
            yT += [np.stack([a, ab, c], 1), np.stack([ab, b, c], 1)]
            yK += [k, k]
        else:
            yT += [np.stack([a, ab, ca], 1), np.stack([ab, b, c], 1), np.stack([ab, c, ca], 1)]
            yK += [k, k, k]
    return V, np.concatenate(yT), np.concatenate(yK), F

def acikAgaci(ada):
    """Ev, yapı ve yol noktaları (KD ağacı) ve her noktanın yarı boyu: açık alanın ne kadar açık olduğunu ölçer."""
    from mathutils.kdtree import KDTree
    Y = YER_ADA[ada["ad"]]
    pts, yari = [], []
    for e in Y["evler"] + Y["yapilar"]:
        pts.append((e["x"], e["z"]))
        yari.append(math.hypot(e.get("w", 10.0), e.get("d", 10.0)) / 2)
    for y in Y["yollar"]:
        for q in nehirOrnekle(y["noktalar"], 5.0):
            pts.append((q[0], q[1]))
            yari.append(y["genislik"] / 2)
    agac = KDTree(len(pts))
    for i, (x, z) in enumerate(pts):
        agac.insert((x, z, 0.0), i)
    agac.balance()
    return agac, np.array(yari)

def yolAgaci(ada, poly, pr, tohum):
    """Yol orta çizgisi örnekleri (KD ağacı), her örneğin yol yüksekliği ve yarı genişliği."""
    from mathutils.kdtree import KDTree
    pts, yari, gruplar = [], [], []
    for y in YER_ADA[ada["ad"]]["yollar"]:
        p = nehirOrnekle(y["noktalar"], YOL_ORNEK)
        gruplar.append((len(pts), len(p)))
        pts += p.tolist()
        yari += [y["genislik"] / 2 + (YAYA_EK if y.get("yaya") else y.get("kaldirim", 0.0))] * len(p)
    if not pts:
        return None
    P = np.array(pts)
    ham = dict(pr, hamKara=True, yolAgac=None, duzlukler=None)
    yh = yukseklik(P[:, 0], P[:, 1], poly, ada["merkez"], ham, tohum)[0]
    # yol boyunca ~30 m pencereyle yumuşatılır: tümsek ve çukur yolun içinde kalmaz
    for a, n in gruplar:
        if n > 3:
            k = min(6, (n - 1) // 2)
            dolgu = np.concatenate([np.repeat(yh[a:a + 1], k), yh[a:a + n], np.repeat(yh[a + n - 1:a + n], k)])
            yh[a:a + n] = np.convolve(dolgu, np.ones(2 * k + 1) / (2 * k + 1), mode="valid")
    agac = KDTree(len(P))
    for i, (x, z) in enumerate(P):
        agac.insert((x, z, 0.0), i)
    agac.balance()
    return agac, np.maximum(yh, 0.4), np.array(yari)

def egimBoya(V, T, sat, sut, haric=None):
    """Dik çim yüzleri: önce toprak, daha dikse kaya. haric: dokunulmayacak üçgenler (nehir yamacı)."""
    v0, v1, v2 = V[T[:, 0]], V[T[:, 1]], V[T[:, 2]]
    n = np.cross(v1 - v0, v2 - v0)
    aci = np.degrees(np.arccos(np.clip(np.abs(n[:, 2]) / (np.linalg.norm(n, axis=1) + 1e-9), 0, 1)))
    cim = (sat == 0) if haric is None else (sat == 0) & ~haric
    sat[cim & (aci > EGIM_TOPRAK)], sut[cim & (aci > EGIM_TOPRAK)] = 4, 3
    sat[cim & (aci > EGIM_KAYA)], sut[cim & (aci > EGIM_KAYA)] = 6, 4

DUZLUK_TUR = ("simge", "yapi", "kule", "ozelEv", "harabe", "park", "havuz", "kulube", "heykel", "kemer")
DUZLUK_ESIK = 0.45     # taban köşeleri arasındaki fark bundan azsa arazi olduğu gibi kalır (m)
EV_ARKA_PAY = 2.5      # evin arkasında düz kalan ek derinlik: yamaç saçağa dayanmasın (Oturum 34 notu)
# Tabanı geniş bahçe eşyası da düz yere oturur (notlar 60, 76); ölçüsü: en, boy
DUZLUK_ESYA = {"BahceKulubesi01": (3.8, 3.4), "Havuz01": (6.9, 3.8), "Pergola01": (4.8, 3.4), "Cardak01": (3.2, 3.2), "DondurmaArabasi01": (1.4, 2.6),
               "PazarCardagi01": (4.7, 4.7), "MeydanCesmesi01": (4.8, 4.7), "TasKuyu01": (2.5, 2.5), "TasFirin01": (2.1, 2.1), "Salincak01": (4.1, 2.1), "Kaydirak01": (1.6, 4.7)}
DUZLUK_ESYA_ESIK = 0.25

def duzlukleriBul(ada, poly, pr, tohum):
    """Eğimli yere gelen ev ve yapıların altındaki düzlükler, köprü başlarının ortak yüksekliği.
    Dönüş: [(x, z, yaw, en, boy, yükseklik, düz pay, şev sonu)]."""
    Y = YER_ADA[ada["ad"]]
    sonuc = []
    def yuk(noktalar):
        q = np.array(noktalar, dtype=np.float64)
        return yukseklik(q[:, 0], q[:, 1], poly, ada["merkez"], pr, tohum)[0]
    def arkali(e):
        a = math.radians(e["yaw"])
        return dict(e, x=e["x"] - math.sin(a) * EV_ARKA_PAY / 2, z=e["z"] - math.cos(a) * EV_ARKA_PAY / 2, d=e["d"] + EV_ARKA_PAY)
    isler = [(arkali(e), 3.0, 9.0) for e in Y["evler"]] + [(e, 3.6, e.get("sev", 11.0)) for e in Y["yapilar"] if e["tur"] in DUZLUK_TUR and not e["ad"].startswith("Reed")]
    for e, pay, sev in isler:
        a = math.radians(e["yaw"])
        f, s = (math.sin(a), math.cos(a)), (math.cos(a), -math.sin(a))
        h = yuk([(e["x"] + s[0] * u * e["w"] + f[0] * v * e["d"], e["z"] + s[1] * u * e["w"] + f[1] * v * e["d"])
                 for u in (-0.5, 0.0, 0.5) for v in (-0.5, 0.0, 0.5)])
        if h.max() - h.min() > DUZLUK_ESIK and h.min() > 0.5:
            sonuc.append((e["x"], e["z"], a, e["w"], e["d"], float(h.mean()), pay, sev))
    # bahçe eşyası: evin ya da yolun düzlüğüne değmiyorsa kendi küçük düzlüğü
    for tur, satirlar in YERLESTIRME.get(ada["ad"], {}).items():
        for r in satirlar:
            if r[0] not in DUZLUK_ESYA or r[6] not in ("zemin", "yatik", "bina"):
                continue
            en, boy = (o * r[5] for o in DUZLUK_ESYA[r[0]])
            a = math.radians(r[4])
            h = yuk([(r[1] + math.cos(a) * u * en + math.sin(a) * v * boy, r[3] - math.sin(a) * u * en + math.cos(a) * v * boy) for u in (-0.5, 0.0, 0.5) for v in (-0.5, 0.0, 0.5)])
            if h.max() - h.min() > DUZLUK_ESYA_ESIK and h.min() > 0.5:
                sonuc.append((r[1], r[3], a, en, boy, float(h.mean()), 2.2, 7.5))
    for t in Y.get("teraslar", []):   # seyir terası: yolun sonundaki taş daire
        h = yuk([(t["x"], t["z"])] + [(t["x"] + math.cos(b) * t["r"] * 0.6, t["z"] + math.sin(b) * t["r"] * 0.6) for b in np.arange(8) * math.pi / 4])
        sonuc.append((t["x"], t["z"], 0.0, t["r"] * 1.7, t["r"] * 1.7, float(h.mean()), 2.5, 11.0))
    for t in Y.get("duzler", []):     # elle seçilen düz yer: kamp, yıkıntı, kaya altı (taş zemini yoktur)
        h = yuk([(t["x"], t["z"])] + [(t["x"] + math.cos(b) * t["r"] * 0.6, t["z"] + math.sin(b) * t["r"] * 0.6) for b in np.arange(8) * math.pi / 4])
        sonuc.append((t["x"], t["z"], 0.0, t["r"] * 1.7, t["r"] * 1.7, float(h.mean()), 2.0, t.get("sev", 9.0)))
    for k in Y["kopruler"]:
        a = math.radians(k["yaw"])
        uc = [(k["x"] + math.sin(a) * t, k["z"] + math.cos(a) * t) for t in (-k["uzunluk"] / 2 - 3.5, k["uzunluk"] / 2 + 3.5)]
        h = float(yuk(uc).mean())
        KOPRU_KOT[(ada["ad"], k["yol"])] = h
        sonuc += [(x, z, a, k["genislik"], 7.0, h, 1.0, 12.0) for x, z in uc]
    return sonuc

RIHTIM_KOT = 1.35    # rıhtım yüzeyi (m)
RIHTIM_KENAR = 2.5   # düz yüzeyin kıyıdan denize uzandığı pay; duvar modeli kıyının 1-5 m açığını kaplar
KOPRU_KOT = {}   # köprü yolunun yüksekliği (yerleştirmede köprünün Y'si)

class AdaAlanlari:
    """Ana adanın boya alanları; hepsi köşe ızgarasında hesaplanır (eksi = bölgenin içi)."""
    def __init__(self, ada, pr, xs, zs, V, T, H, S, KUM, tohum):
        self.ada, self.pr, self.tohum = ada, pr, tohum
        self.Y = YER_ADA[ada["ad"]]
        self.xs, self.zs = xs, zs
        self.x, self.z = V[:, 0], V[:, 1]
        self.F, self.sira, self.tarlalar = {}, [], []
        self.kur(V, T, H, S, KUM)

    # yardımcılar
    def pencere(self, x0, z0, x1, z1, pay):
        i0, i1 = np.searchsorted(self.xs, [x0 - pay, x1 + pay])
        j0, j1 = np.searchsorted(self.zs, [z0 - pay, z1 + pay])
        ix = (np.arange(j0, j1)[:, None] * len(self.xs) + np.arange(i0, i1)[None, :]).ravel()
        return ix

    def cokgen(self, pts, bukme=0.0):
        d = np.full(self.x.shape, 60.0)
        ix = self.pencere(pts[:, 0].min(), pts[:, 1].min(), pts[:, 0].max(), pts[:, 1].max(), 40.0)
        x, z = self.x[ix], self.z[ix]
        if bukme:
            x, z = x + bukme * fbm(x, z, 26.0, self.tohum + 5, 2), z + bukme * fbm(x, z, 26.0, self.tohum + 9, 2)
        u = cizgiyeUzaklik(x, z, np.vstack([pts, pts[:1]]))
        d[ix] = np.minimum(np.where(alanIci(x, z, pts), -u, u), 60.0)
        return d

    def birlesik(self, secici, bukme=0.0):
        d = np.full(self.x.shape, 60.0)
        for al in self.Y["alanlar"]:
            if secici(al):
                d = np.minimum(d, self.cokgen(np.array(al["noktalar"], dtype=np.float64), bukme))
        return d

    def avlular(self, secici, yan, on, yuvarlak):
        """Ev çevresindeki yuvarlatılmış dikdörtgenlerin birleşimi."""
        d = np.full(self.x.shape, 60.0)
        for e in self.Y["evler"]:
            if not secici(e):
                continue
            r = max(e["w"], e["d"]) / 2 + 22
            ix = self.pencere(e["x"], e["z"], e["x"], e["z"], r)
            a = math.radians(e["yaw"])
            dx, dz = self.x[ix] - e["x"], self.z[ix] - e["z"]
            f = dx * math.sin(a) + dz * math.cos(a) - on * 0.4
            s = dx * math.cos(a) - dz * math.sin(a)
            qx, qz = np.abs(s) - (e["w"] / 2 + yan), np.abs(f) - (e["d"] / 2 + on)
            u = np.hypot(np.maximum(qx, 0), np.maximum(qz, 0)) + np.minimum(np.maximum(qx, qz), 0) - yuvarlak
            d[ix] = np.minimum(d[ix], u)
        return d

    def agacSikligi(self):
        d = np.zeros(self.x.shape)
        for a in self.Y["agaclar"]:
            if a["tur"] in ("meyve", "zeytin"):
                continue
            ix = self.pencere(a["x"], a["z"], a["x"], a["z"], 27.0)
            d[ix] += np.exp(-((self.x[ix] - a["x"]) ** 2 + (self.z[ix] - a["z"]) ** 2) / 162.0)
        return d

    def egimBul(self, V, T):
        """Köşe eğimi (derece): komşu üçgen normallerinden, iki kez yumuşatılır."""
        nrm = np.cross(V[T[:, 1]] - V[T[:, 0]], V[T[:, 2]] - V[T[:, 0]])
        nrm *= np.sign(nrm[:, 2:3] + 1e-9)
        for _ in range(2):
            kose = np.zeros((len(V), 3))
            for k in range(3):
                np.add.at(kose, T[:, k], nrm)
            nrm = kose[T[:, 0]] + kose[T[:, 1]] + kose[T[:, 2]]
        return np.degrees(np.arccos(np.clip(kose[:, 2] / (np.linalg.norm(kose, axis=1) + 1e-9), 0, 1)))

    def ekle(self, ad, deger):
        self.F[ad] = deger
        self.sira.append(ad)

    def kur(self, V, T, H, S, KUM):
        x, z, t_, F = self.x, self.z, self.tohum, self.F
        F["H"], F["S"], F["K"] = H.copy(), S.copy(), KUM.copy()
        # deniz dibi, ıslak kum, kumsal, kumsaldan çime açık geçiş
        self.ekle("dip", H + 5.0)
        self.ekle("sig", H + 0.7)
        self.ekle("islak", H - 0.75)
        genis = 24 + 9 * fbm(x, z, 70.0, t_ + 51, 2)
        dar = 11 + 4 * fbm(x, z, 40.0, t_ + 51, 2)
        g = np.where(KUM > 0.4, np.maximum(S - genis, (H - 2.8) * 8), np.maximum(S - dar, (H - 3.6) * 5))
        g = np.minimum(g, np.maximum(self.birlesik(lambda al: al["tur"] == "kumsal", 5.0), (H - 6.5) * 5))   # plandaki plaj
        self.ekle("kum", g)
        self.ekle("gecis", g - 6)
        # plandaki alanlar
        yumusakAlan = lambda *tur: (lambda al: al["tur"] in tur)
        self.ekle("meyve", self.birlesik(yumusakAlan("meyve")))
        self.ekle("cayir", self.birlesik(yumusakAlan("cayir", "park"), 7.0))
        self.ekle("zeytin", self.birlesik(yumusakAlan("zeytinlik"), 9.0))
        self.ekle("sazlik", self.birlesik(yumusakAlan("sazlik"), 8.0))
        cicek = self.birlesik(lambda al: al["tur"] == "cicek" and "Sunflower" not in al["ad"], 8.0)
        self.ekle("cicek", np.minimum((0.30 - fbm(x + 300, z, 75.0, t_ + 143, 1)) * 40.0, cicek))
        self.ekle("koru", 0.62 - self.agacSikligi())
        # evler
        self.ekle("bahce", self.avlular(lambda e: e["set"] not in KASABA_SET and e["set"] != "KS" and not e.get("parsel"), 2.5, 4.5, 5.0))
        # parselli mahalle: komşu bahçeler üç yakın tonda, çit çizgisinden ayrılır
        for r in range(3):
            d = np.full(x.shape, 60.0)
            for i, p in enumerate(self.Y.get("parseller", [])):
                if (i * 2 + i // 5) % 3 == r:
                    d = np.minimum(d, self.cokgen(np.array(p["noktalar"], dtype=np.float64)))
            for i, p in enumerate(self.Y.get("arkaBahceler", [])):   # sıra evlerin arka bahçeleri
                if (i * 2 + i // 5) % 3 == r:
                    d = np.minimum(d, self.cokgen(np.array(p, dtype=np.float64)))
            self.ekle("parsel%d" % r, d)
        self.ekle("bahceSik", self.avlular(lambda e: e["set"] == "KS", 1.2, 3.4, 2.6))
        self.ekle("kasaba", self.avlular(lambda e: e["set"] in KASABA_SET, 2.2, 2.6, 3.4))
        # çim tonları
        kuru = 0.10 if self.pr["kuru"] else 0.0
        ton = fbm(x, z, 130.0, t_ + 41, 2) + 0.25 * fbm(x, z, 45.0, t_ + 43, 1) + kuru
        for i, q in enumerate(TON_SINIR):
            self.ekle("ton%d" % i, ton - q)
        egim = self.egimBul(V, T)
        self.ekle("dikCim", 27.0 - egim)
        self.ekle("yamac", 35.0 - egim)
        self.ekle("ucurum", 39.5 + 2.5 * fbm(x, z, 70.0, t_ + 47, 2) - egim)   # dik yamacın ortası katmanlı kaya, çevresi ince toprak
        # nehir ve göl
        if self.pr.get("nehirProfil") is not None:
            dr, _, yari = nehirYakin(x, z, self.pr["nehirProfil"])
            self.ekle("nehirKiyi", np.clip(dr - yari - 4.0, -40, 40))
            self.ekle("nehirDip", np.clip(dr - yari + 1.0, -40, 40))
        if self.pr.get("goller"):
            gol = np.full(x.shape, 60.0)
            for gpts, _ in self.pr["goller"]:
                gol = np.minimum(gol, self.cokgen(np.asarray(gpts, dtype=np.float64)))
            self.ekle("golKiyi", gol - 3.0)
            self.ekle("gol", gol)
        # taş zeminler ve ekili alanlar (kenarı düz)
        for tur in TAS_ZEMIN:
            self.ekle(tur, self.birlesik(lambda al, t=tur: al["tur"] == t))
            self.ekle(tur + "Ic", self.F[tur] + 2.6)   # içi: kenarda 2,6 m'lik koyu bordür kalır
        cesme = np.full(x.shape, 60.0)                 # çeşmenin çevresinde halka döşeme
        for y in self.Y["yapilar"]:
            if y.get("model") == "MeydanCesmesi01" and y["tur"] == "heykel":
                cesme = np.minimum(cesme, np.hypot(x - y["x"], z - y["z"]))
        for ad, r in (("halka0", 13.0), ("halka1", 11.2), ("halka2", 8.6)):
            self.ekle(ad, cesme - r)
        self.ekle("isPark", self.birlesik(lambda al: al["ad"] == "StorkWorks Garden"))
        for al in self.Y["alanlar"]:
            if al["tur"] in ("tarla", "bahce") or "Sunflower" in al["ad"]:
                pts = np.array(al["noktalar"], dtype=np.float64)
                ad = "ekili%d" % len(self.tarlalar)
                self.ekle(ad, self.cokgen(pts))
                kenar = np.diff(np.vstack([pts, pts[:1]]), axis=0)
                uz = kenar[np.argmax(np.hypot(kenar[:, 0], kenar[:, 1]))]
                self.tarlalar.append((ad, al, math.atan2(uz[0], -uz[1])))   # şeritler uzun kenara paralel
        self.F["dalga"] = H + 1.0 * fbm(x, z, 45.0, t_ + 61, 2)

def ekinRengi(al):
    """Ekili alanın iki şerit rengi; üstüne ekin modelleri gelir."""
    ad = al["ad"]
    if "Lavender" in ad: return (0, 10), (4, 3)
    if "Goat" in ad: return (4, 4), (4, 4)
    if "Vineyard" in ad: return (4, 3), (0, 12)
    if "Sunflower" in ad: return (0, 12), (4, 3)
    if al["tur"] == "bahce": return (0, 10), (4, 3)
    return (5, 9), (4, 4)

def anaBoya(alan, V, T, K):
    """Keser ve boyar. Dönüş: köşeler, üçgenler, kaynak üçgen sırası, satır, sütun."""
    F = alan.F
    for ad in alan.sira:
        V, T, K, F = bol(V, T, K, F, ad)
    ic = lambda ad: F[ad][T].sum(1) < 0
    # ekili alan şeritleri (4 m)
    for ad, al, aci in alan.tarlalar:
        if ekinRengi(al)[0] == ekinRengi(al)[1]:
            continue
        icinde = ic(ad)
        L = V[:, 0] * math.cos(aci) + V[:, 1] * math.sin(aci)
        if not icinde.any():
            continue
        v = L[T[icinde]]
        for s in np.arange(math.ceil(v.min() / 4.0) * 4.0, v.max(), 4.0):
            F["cizgi"] = V[:, 0] * math.cos(aci) + V[:, 1] * math.sin(aci) - s
            V, T, K, F = bol(V, T, K, F, "cizgi", ic(ad))
    # uçurumda yatay kaya şeritleri
    for s in np.arange(KATMAN_BOY, F["dalga"].max(), KATMAN_BOY):
        F["cizgi"] = F["dalga"] - s
        V, T, K, F = bol(V, T, K, F, "cizgi", ic("ucurum") & (F["H"][T].min(1) > -1.0))

    hc = F["H"][T].mean(1)
    cx, cz = V[T, 0].mean(1), V[T, 1].mean(1)
    sat, sut = np.zeros(len(T), dtype=int), np.full(len(T), 8)
    def koy(m, s, c):
        sat[m] = s if np.isscalar(s) else s[m]
        sut[m] = c if np.isscalar(c) else c[m]
    for i in range(len(TON_SINIR)):
        koy(~ic("ton%d" % i), 0, 9 + i)
    koy(ic("koru"), 0, 7)
    koy(ic("cicek"), 0, 14)
    koy(ic("cayir"), 0, 13)
    koy(ic("zeytin"), 0, 13)
    koy(ic("meyve"), 0, 14)
    koy(ic("sazlik"), 1, 4)
    koy(ic("bahceSik"), 0, 15)
    koy(ic("bahce"), 0, 15)
    koy(ic("parsel0"), 0, 15)
    koy(ic("parsel1"), 0, 13)
    koy(ic("parsel2"), 0, 11)
    koy(ic("kasaba"), 6, 8)
    koy(ic("gecis") & ~ic("bahce") & ~ic("bahceSik") & ~ic("kasaba") & ~ic("sazlik"), 0, 5)
    for ad, al, aci in alan.tarlalar:
        a, b = ekinRengi(al)
        cift = np.floor((cx * math.cos(aci) + cz * math.sin(aci)) / 4.0).astype(int) % 2 == 0
        koy(ic(ad) & cift, *a)
        koy(ic(ad) & ~cift, *b)
    koy(ic("kum"), 5, 4)
    koy(ic("islak"), 5, 2)
    koy(ic("sig"), 5, 1)
    koy(ic("dip"), 5, 0)
    koy(ic("dikCim") & (hc > 3.0) & ~ic("kum"), 0, 1)
    koy(ic("yamac") & (hc > 0.5), 4, 3)
    kat = np.floor(F["dalga"][T].mean(1) / KATMAN_BOY).astype(int) % 5
    koy(ic("ucurum") & (hc > -1.0), 6, np.array([3, 4, 3, 5, 4])[kat])
    for tur, kenar, orta in (("meydan", 7, 9), ("avlu", 3, 4), ("rihtim", 2, 3)):
        koy(ic(tur) & (hc > 0.6), 6, kenar)
        koy(ic(tur + "Ic") & (hc > 0.6), 6, orta)
    koy(ic("halka0") & ic("meydan"), 6, 7)
    koy(ic("halka1") & ic("meydan"), 6, 10)
    koy(ic("halka2") & ic("meydan"), 6, 8)
    koy(ic("isPark"), 0, 12)
    if "nehirDip" in F:
        koy(ic("nehirKiyi") & (hc > -1.0) & (hc < 60.0) & ~ic("ucurum"), 5, 3)
        koy(ic("nehirDip") & (hc > -1.0), 5, 2)
    if "gol" in F:
        koy(ic("golKiyi"), 5, 3)
        koy(ic("gol"), 5, 2)
    egimBoya(V, T, sat, sut, F["nehirKiyi"][T].mean(1) < 10.0 if "nehirKiyi" in F else None)
    return V, T, K, sat, sut

# ---------- Keşif adaları, adacıklar ve kayalıklar ----------
# Ana adalarla aynı yöntem (temiz kesilmiş sınır); her adanın kendi renk kimliği var.

GRI_KAYA = [(6, 4), (6, 3), (6, 4), (6, 5), (6, 3)]
KIZIL_KAYA = [(4, 8), (4, 7), (4, 9), (4, 8), (4, 6)]

def kucukHazirla(ada, poly, tohum):
    """Küçük adanın biçim ayarı; yapıların altı düzlenir."""
    pr = kucukProfil(ada)
    pr["adaAd"] = ada["ad"]
    if ada["ad"] in YER_ADA:
        pr["yolAgac"] = yolAgaci(ada, poly, pr, tohum)
        pr["duzlukler"] = duzlukleriBul(ada, poly, pr, tohum)
        for y in YER_ADA[ada["ad"]]["yollar"]:
            if y["ad"] == "Jetty Path":
                q = np.array(y["noktalar"], dtype=np.float64)
                h1 = float(yukseklik(q[-1:, 0], q[-1:, 1], poly, ada["merkez"], pr, tohum)[0][0])
                # yarık iskelenin altından başlar, yolun ilk dönüşüne kadar düzdür: iskeleyle yol arasında kaya kalmaz (hata notu 12, Oturum 44)
                deniz = q[0] + np.array([0.0, -17.0])
                pr["rampalar"] = [(np.vstack([deniz, q]), 1.2, h1, 24.0)]
    return pr

class KucukAlanlari(AdaAlanlari):
    """Her katman bir kural: (alan, palet satırı, sütunu, ek koşul). Sonraki kural öncekinin üstüne yazar."""
    def __init__(self, ada, pr, xs, zs, V, T, H, S, KUM, tohum):
        self.ada, self.pr, self.tohum = ada, pr, tohum
        self.Y = YER_ADA.get(ada["ad"]) or {"alanlar": [], "agaclar": [], "evler": [], "duvarlar": []}
        self.xs, self.zs = xs, zs
        self.x, self.z = V[:, 0], V[:, 1]
        self.F, self.sira, self.tarlalar, self.kurallar = {}, [], [], []
        self.zemin, self.bantlar, self.bantBoy = (0, 10), GRI_KAYA, KATMAN_BOY
        self.kur(V, T, H, S, KUM)

    def boya(self, ad, deger, renk, kosul=None):
        self.ekle(ad, deger)
        self.kurallar.append((ad, renk, kosul))

    def kur(self, V, T, H, S, KUM):
        x, z, t_, pr, F, boya = self.x, self.z, self.tohum, self.pr, self.F, self.boya
        F["H"], F["S"], F["K"] = H.copy(), S.copy(), KUM.copy()
        ad, tur = self.ada["ad"], pr["tur"]
        genis, dar = fbm(x, z, 80.0, t_ + 41, 2), fbm(x, z, 30.0, t_ + 43, 2)
        egim = self.egimBul(V, T)
        F["dalga"] = H + 1.0 * fbm(x, z, 45.0, t_ + 61, 2)
        dik = lambda hc, F_, T_: hc > 1.2

        if tur == "kaya":
            # koyu ıslak etek, yosun çizgisi, açık tepe; aradaki gövde yatay şeritli
            self.zemin, self.bantBoy = None, 2.2
            F["dalga"] = H + 0.5 * fbm(x, z, 14.0, t_ + 61, 2)
            boya("tepe", 0.74 * H.max() - H + 0.8 * dar, (6, 5))
            boya("yosun", H - 1.15 - 0.4 * dar, (1, 7))
            boya("islak", H - 0.55 - 0.2 * dar, (6, 1))
            boya("sig", H + 0.9, (5, 1))
            return

        if ad == "Twisty Canyon":
            self.zemin, self.bantlar = (4, 10), KIZIL_KAYA
            boya("ton0", 0.02 - genis, (4, 9))
            boya("kumlu", 0.30 - genis - 0.2 * dar, (4, 4))
            boya("kuruOt", 0.44 - dar, (4, 5))
            dk, ku, _, kyari = kanyonOlc(x, z, self.ada["merkez"])
            gol = 7.0 * (1.0 - yumusak(8.0, 30.0, np.abs(ku - 95.0)))   # geniş virajdaki kuru göl
            boya("taban", np.maximum(dk - kyari - 3.0 - 2 * dar, (H - 9.0) * 2), (4, 5))
            boya("yatak", np.maximum(dk - 5.5 - gol - 4 * dar, (H - 6.0) * 2), (7, 13))
            boya("kum", np.maximum(S - 13 - 5 * dar, (H - 4.0) * 5), (4, 5))
            boya("etek", 29.0 - egim, (4, 9), dik)
            boya("yamac", 35.0 - egim, (4, 8), dik)
        elif ad == "Sunny Lagoon":
            self.zemin = (5, 4)
            cim = np.maximum((2.55 + 0.5 * genis - H) * 8, 30 + 9 * dar - S)
            for kx, kz, r, _ in LAGUN_KUMUL[:1]:   # tek palmiyenin tepesi çıplak kum
                cim = np.maximum(cim, 0.62 * r + 7.0 * dar - np.hypot(x - self.ada["merkez"][0] - kx, (z - self.ada["merkez"][1] - kz) * 1.25))
            bx, bz, bw, bd, _ = LAGUN_PLAJ                # plajın kumu
            cim = np.maximum(cim, 26.0 * (0.98 + 0.2 * dar - np.hypot((x - self.ada["merkez"][0] - bx) / bw, (z - self.ada["merkez"][1] - bz) / bd)))
            boya("gecis", cim - 5.5, (5, 3))
            boya("seyrek", cim - 2.0, (1, 15))
            boya("cim0", cim, (0, 11))
            boya("cim1", np.maximum(cim + 6, 0.05 - dar), (0, 12))
            boya("cim2", np.maximum(cim + 12, 0.10 - genis), (0, 10))
            boya("koru", np.maximum(cim + 3, 0.62 - self.agacSikligi()), (0, 8))
            boya("yamac", 34.0 - egim, (5, 1), dik)
        else:
            rook, knoll = ad == "Rookstone Fort", ad == "Windmill Knoll"
            self.zemin = (0, 8) if rook else (0, 10)
            tonlar = [(-0.2, (0, 9)), (0.12, (0, 10)), (0.42, (0, 11))] if rook else [(-0.25, (0, 11)), (0.08, (0, 12)), (0.40, (0, 13))]
            for i, (q, renk) in enumerate(tonlar):
                boya("ton%d" % i, q - genis - 0.25 * dar, renk)
            if knoll:
                boya("cayir", self.birlesik(lambda al: al["tur"] == "cayir", 7.0), (0, 13))
                boya("cicek", self.birlesik(lambda al: al["tur"] == "cicek", 8.0), (0, 14))
                for al in self.Y["alanlar"]:
                    if al["tur"] == "tarla":
                        pts = np.array(al["noktalar"], dtype=np.float64)
                        self.ekle("ekili%d" % len(self.tarlalar), self.cokgen(pts))
                        kenar = np.diff(np.vstack([pts, pts[:1]]), axis=0)
                        uz = kenar[np.argmax(np.hypot(kenar[:, 0], kenar[:, 1]))]
                        self.tarlalar.append(("ekili%d" % len(self.tarlalar), al, math.atan2(uz[0], -uz[1])))
            if tur == "kesif":
                boya("koru", 0.62 - self.agacSikligi(), (0, 7))
            if rook and self.Y.get("duvarlar"):
                # sur içi: ayak izinden çıplak kalmış toprak, aralarında ot; surun dibinde taşlı şerit
                sur = self.cokgen(np.array(self.Y["duvarlar"][0]["noktalar"], dtype=np.float64))
                boya("avlu", np.maximum(sur + 1.0, 6.0 * (dar - 0.12)), (4, 5))
                boya("avluTas", np.maximum(sur + 14.0, 8.0 * (0.16 - genis)), (6, 8))
                boya("surDibi", np.abs(sur) - 3.4 - 1.6 * dar, (6, 8))
            if knoll:
                boya("kum", np.maximum(S - 9 - 5 * dar, (H - 2.6) * 5), (5, 4))
            else:
                bant = {"kesif": (12.0, 5.5)}.get(tur, (6.0, 3.0))
                boya("kiyiToprak", S - bant[0] - 2.5 - 4 * dar, (4, 4))
                boya("kiyiTas", S - bant[0] - 4 * dar, (6, 4))
                boya("kiyiTas2", S - bant[1] - 3 * dar, (6, 3))
            boya("etek", 27.0 - egim, (0, 6), dik)
            boya("yamac", 36.0 - egim, (4, 3), dik)
        boya("islak", H - 0.75, (5, 2) if ad in ("Sunny Lagoon", "Windmill Knoll", "Twisty Canyon") else (6, 2))
        boya("sig", H + 0.7, (5, 1))
        boya("dip", H + 5.0, (5, 0))
        self.ekle("ucurum", (44.0 if ad == "Twisty Canyon" else 46.0) - egim)

def kucukBoya(alan, V, T):
    """Keser ve boyar. Dönüş: köşeler, üçgenler, satır, sütun."""
    F, K = alan.F, np.arange(len(T))
    for ad in alan.sira:
        V, T, K, F = bol(V, T, K, F, ad)
    ic = lambda ad: F[ad][T].sum(1) < 0
    for ad, al, aci in alan.tarlalar:
        F["L"] = V[:, 0] * math.cos(aci) + V[:, 1] * math.sin(aci)
        v = F["L"][T[ic(ad)]]
        for s in np.arange(math.ceil(v.min() / 4.0) * 4.0, v.max(), 4.0) if len(v) else []:
            F["cizgi"] = F["L"] - s
            V, T, K, F = bol(V, T, K, F, "cizgi", ic(ad))
    kaya = alan.zemin is None
    for s in np.arange(alan.bantBoy, F["dalga"].max(), alan.bantBoy):
        F["cizgi"] = F["dalga"] - s
        V, T, K, F = bol(V, T, K, F, "cizgi", (np.ones(len(T), dtype=bool) if kaya else ic("ucurum")) & (F["H"][T].min(1) > -1.0))
    hc, cx, cz = F["H"][T].mean(1), V[T, 0].mean(1), V[T, 1].mean(1)
    sat, sut = np.zeros(len(T), dtype=int), np.zeros(len(T), dtype=int)
    def koy(m, renk):
        sat[m], sut[m] = renk
    def bant(m):
        kat = np.floor(F["dalga"][T].mean(1) / alan.bantBoy).astype(int) % 5
        for i, renk in enumerate(alan.bantlar):
            koy(m & (kat == i), renk)
    if kaya:
        bant(np.ones(len(T), dtype=bool))
    else:
        koy(np.ones(len(T), dtype=bool), alan.zemin)
    for ad, renk, kosul in alan.kurallar:
        koy(ic(ad) if kosul is None else ic(ad) & kosul(hc, F, T), renk)
        if ad == "koru" or (ad == "ton2" and "koru" not in alan.F):   # ekin şeritleri çim tonlarının üstüne
            for tad, al, aci in alan.tarlalar:
                a, b = ekinRengi(al)
                cift = np.floor((cx * math.cos(aci) + cz * math.sin(aci)) / 4.0).astype(int) % 2 == 0
                koy(ic(tad) & cift, a)
                koy(ic(tad) & ~cift, b)
    if not kaya:
        bant(ic("ucurum") & (hc > -1.0))
        egimBoya(V, T, sat, sut)
    return V, T, sat, sut

def kucukYaz(ad, kol, kolC, ada, pr, poly, adim, pay, tohum, konum):
    """Küçük adayı üretir: görünen kesilmiş ağ ve kesilmemiş çarpışma ağı."""
    # kayalıkta ızgara merkeze oturur: düz tepe tam karelere denk gelsin
    bas = [konum[i] - math.ceil((konum[i] - poly[:, i].min() + pay) / adim) * adim if pr.get("duzTepe") else poly[:, i].min() - pay for i in (0, 1)]
    xs = np.arange(bas[0], poly[:, 0].max() + pay + 0.01, adim)
    zs = np.arange(bas[1], poly[:, 1].max() + pay + 0.01, adim)
    V, T, H, S, KUM = izgaraMesh(xs, zs, poly, konum, pr, tohum, False)
    alan = KucukAlanlari(ada, pr, xs, zs, V, T, H, S, KUM, tohum)
    tut = H[T].max(1) > pr.get("sigSinir", SIG_SINIR)
    V2, T2, sat, sut = kucukBoya(alan, V, T[tut])

    def sikistir(verts, tr):
        kullan = np.unique(tr)
        yeni = np.full(len(verts), -1, dtype=np.int64)
        yeni[kullan] = np.arange(len(kullan))
        v = verts[kullan].copy()
        v[:, :2] -= konum
        return v, yeni[tr]

    v, t = sikistir(V2, T2)
    nesneKur(ad, kol, v, t, hucreUV(sat, sut), konum)
    ct = H[T].max(1) > CARPISMA_SINIR
    if ct.any():
        v, t = sikistir(V, T[ct])
        nesneKur(ad + "_Carpisma", kolC, v, t, None, konum).display_type = "WIRE"
    return f"{ad}: {len(T2)} üçgen (kesilmeden {int(tut.sum())})"

def anaUret(ada, poly, tohum, kok):
    """Ana adayı tek ağda üretir, boyar, parçalara ve çarpışma ağlarına ayırır."""
    adSade = ada["ad"].replace(" Isle", "").replace(" ", "")
    pr = anaProfil(ada)
    pr["adaAd"] = ada["ad"]
    pr["goller"] = golleriBul(ada, pr, tohum)
    GOL_KAYIT[ada["ad"]] = pr["goller"]
    pr["rihtimlar"] = [np.array(al["noktalar"], dtype=np.float64) for al in YER_ADA[ada["ad"]]["alanlar"] if al["tur"] == "rihtim"]
    pr["acikAgac"] = acikAgaci(ada)
    pr["yolAgac"] = yolAgaci(ada, poly, pr, tohum)
    pr["duzlukler"] = duzlukleriBul(ada, poly, pr, tohum)
    kol, kolC = koleksiyon("Arazi_" + adSade, kok), koleksiyon("Arazi_" + adSade + "_Carpisma", kok)
    for o in list(kol.objects) + list(kolC.objects):
        bpy.data.objects.remove(o)
    c0, c1 = int(math.floor((poly[:, 0].min() - 180) / PARCA)), int(math.ceil((poly[:, 0].max() + 180) / PARCA))
    r0, r1 = int(math.floor((poly[:, 1].min() - 180) / PARCA)), int(math.ceil((poly[:, 1].max() + 180) / PARCA))
    xs = np.arange(c0 * PARCA, c1 * PARCA + 0.01, ADIM_ANA)
    zs = np.arange(r0 * PARCA, r1 * PARCA + 0.01, ADIM_ANA)
    V, T, H, S, KUM = izgaraMesh(xs, zs, poly, ada["merkez"], pr, tohum, True)
    nx, nz = len(xs) - 1, len(zs) - 1
    hucre = np.concatenate([np.arange(nx * nz)] * 2)
    adim = int(round(PARCA / ADIM_ANA))
    parca = (hucre % nx) // adim * 1000 + (hucre // nx) // adim
    alan = AdaAlanlari(ada, pr, xs, zs, V, T, H, S, KUM, tohum)
    hmax = H[T].max(1)
    tut = np.nonzero(hmax > SIG_SINIR)[0]
    V2, T2, K2, sat, sut = anaBoya(alan, V, T[tut], tut)
    uv = hucreUV(sat, sut)

    def sikistir(verts, tr, konum):
        kullan = np.unique(tr)
        yeni = np.full(len(verts), -1, dtype=np.int64)
        yeni[kullan] = np.arange(len(kullan))
        v = verts[kullan].copy()
        v[:, :2] -= konum
        return v, yeni[tr]

    sayi = 0
    for p in np.unique(parca[tut]):
        ci, ri = int(p // 1000), int(p % 1000)
        konum = ((c0 + ci) * PARCA, (r0 + ri) * PARCA)
        m = parca[K2] == p
        ad = f"Arazi_{adSade}_{ci:02d}_{ri:02d}"
        v, t = sikistir(V2, T2[m], konum)
        nesneKur(ad, kol, v, t, (uv[0][m], uv[1][m]), konum)
        ct = (parca == p) & (hmax > CARPISMA_SINIR)
        if ct.any():
            v, t = sikistir(V, T[ct], konum)
            nesneKur(ad + "_Carpisma", kolC, v, t, None, konum).display_type = "WIRE"
        sayi += 1
    return f"{ada['ad']}: {sayi} parça, {len(T2)} üçgen (kesilmeden {len(tut)}), {len(pr['duzlukler'])} düzlük, köprü kotu " + ", ".join(f"{y} {h:.2f}" for (a, y), h in KOPRU_KOT.items() if a == ada["ad"])

# ---------- Ana akış ----------

def uret(sadece=None):
    kok = koleksiyon("Arazi")
    rapor = []
    tohum = 1
    for ada in plan["adalar"]:
        tohum += 1
        if sadece and ada["ad"] not in sadece:
            continue
        poly = karaKiyi[ada["ad"]]
        merkez = ada["merkez"]
        adSade = ada["ad"].replace(" Isle", "").replace(" ", "")
        if ada["tur"] == "ana":
            rapor.append(anaUret(ada, poly, tohum, kok))
        else:
            pr = kucukHazirla(ada, poly, tohum)
            rapor.append(kucukYaz("Arazi_" + adSade, koleksiyon("Arazi_Kucuk", kok), koleksiyon("Arazi_Kucuk_Carpisma", kok), ada, pr, poly,
                                  4.0 if ada["tur"] == "kesif" else 3.0, pr["rafGenislik"] + 10, tohum, merkez))
    for i, k in enumerate(plan["kayaliklar"]):
        if sadece and "Kayalik" not in sadece:
            continue
        ad = f"Arazi_Kayalik{ {'buyuk': 'Buyuk', 'orta': 'Orta'}.get(k['tur'], 'Kucuk')}{i + 1:02d}"
        kiyi = next(x for x in kiyiVeri["karalar"] if x["ad"].endswith(f" {i + 1}") and x["tur"].startswith("kaya"))
        poly = np.array(kiyi["kiyi"], dtype=np.float64)
        pr = kayaProfil(k)
        kol = koleksiyon("Arazi_Kucuk", kok)
        kolC = koleksiyon("Arazi_Kucuk_Carpisma", kok)
        rapor.append(kucukYaz(ad, kol, kolC, {"ad": ad, "merkez": k["konum"]}, pr, poly, 3.0 if k["tur"] == "buyuk" else 2.0, pr["rafGenislik"] + 6, 300 + i, k["konum"]))
    if not sadece or "Yol" in sadece:
        rapor += yolSeritleri()
    if not sadece or "Nehir" in sadece:
        for ada in plan["adalar"]:
            if ada["tur"] == "ana":
                rapor.append(nehirSuyu(ada, koleksiyon("Arazi_Su", kok)))
                rapor += golSulari(ada, koleksiyon("Arazi_Su", kok))
    return rapor


def nehirSuyu(ada, kol):
    """Nehir yatağının üstünde akan su şeridi; Unity'de su malzemesi alır."""
    pr = anaProfil(ada)
    p, su, yariSu = pr["nehirProfil"]
    yon = np.gradient(p, axis=0)
    yon /= np.linalg.norm(yon, axis=1)[:, None]
    dik = np.stack([-yon[:, 1], yon[:, 0]], 1)
    # şerit suyun görünen kenarından 4 m geniş: kenarları şevin içinde kalır, kıyı çizgisini arazi çizer
    # kaynakta pay küçük: dar derede şerit ucu yamaçtan dışarı taşmasın
    t = np.concatenate([[0.0], np.cumsum(np.hypot(*np.diff(p, axis=0).T))])
    yari = (yariSu + 1.0 + 3.0 * yumusak(0.0, 40.0, t))[:, None]
    sol, sag = p + dik * yari, p - dik * yari
    verts = []
    for i in range(len(p)):
        verts.append([sol[i, 0], sol[i, 1], su[i]])
        verts.append([sag[i, 0], sag[i, 1], su[i]])
    tris = []
    for i in range(len(p) - 1):
        a, b, c, d = 2 * i, 2 * i + 1, 2 * i + 2, 2 * i + 3
        tris += [[a, b, d], [a, d, c]]
    # kaynakta yuvarlak uç: yarım daire yelpaze (kare kesik görünmez)
    merkezI = len(verts)
    verts.append([p[0, 0], p[0, 1], su[0]])
    onceki = 0
    for k in range(1, 8):
        aci = math.pi * k / 8
        q = p[0] + (dik[0] * math.cos(aci) - yon[0] * math.sin(aci)) * yari[0, 0]
        verts.append([q[0], q[1], su[0]])
        tris.append([merkezI, onceki, len(verts) - 1])
        onceki = len(verts) - 1
    tris.append([merkezI, onceki, 1])
    verts = np.array(verts)
    tris = np.array(tris)
    # yüzler yukarı baksın
    v0, v1, v2 = verts[tris[:, 0]], verts[tris[:, 1]], verts[tris[:, 2]]
    ters = np.cross(v1 - v0, v2 - v0)[:, 2] < 0
    tris[ters] = tris[ters][:, [0, 2, 1]]
    adSade = ada["ad"].replace(" Isle", "").replace(" ", "")
    # köşeler dünya koordinatında, nesne konumu 0: tek nesnelik FBX'te Unity nesne konumunu atar
    nesneKur("Nehir_" + adSade, kol, verts, tris, None, [0.0, 0.0])
    return f"Nehir_{adSade}: {len(tris)} üçgen, su {su.max():.1f} -> {su.min():.1f} m"


# ---------- Göller ----------

def golleriBul(ada, pr, tohum):
    """Plandaki gol alanları: (köşeler, su seviyesi). Seviye, oyulmamış arazinin kıyıdaki en alçak yerinin biraz altı."""
    Y = YER_ADA.get(ada["ad"])
    if Y is None:
        return []
    poly = karaKiyi[ada["ad"]]
    sonuc = []
    for al in Y["alanlar"]:
        if al["tur"] != "gol":
            continue
        g = np.array(al["noktalar"], dtype=np.float64)
        h, _, _, _ = yukseklik(g[:, 0], g[:, 1], poly, ada["merkez"], pr, tohum)
        sonuc.append((g, max(float(np.median(h)) - 0.6, 0.35)))
    return sonuc

GOL_KAYIT = {}  # uret() içinde ada ada doldurulur: su yüzeyi oyulan seviyeyle aynı olsun

def golSulari(ada, kol):
    rapor = []
    for i, (g, sev) in enumerate(GOL_KAYIT.get(ada["ad"], [])):
        import bmesh
        m = g.mean(0)
        g2 = g + (g - m) / np.linalg.norm(g - m, axis=1)[:, None] * 2.0  # kenar kıyı şevinin içinde kalsın
        bm = bmesh.new()
        vs = [bm.verts.new((x, z, sev)) for x, z in g2]
        bm.faces.new(vs)
        bmesh.ops.triangulate(bm, faces=bm.faces[:], quad_method="BEAUTY", ngon_method="BEAUTY")
        verts = np.array([v.co[:] for v in bm.verts])
        tris = np.array([[v.index for v in f.verts] for f in bm.faces])
        bm.free()
        v0, v1, v2 = verts[tris[:, 0]], verts[tris[:, 1]], verts[tris[:, 2]]
        ters = np.cross(v1 - v0, v2 - v0)[:, 2] < 0
        tris[ters] = tris[ters][:, [0, 2, 1]]
        adSade = ada["ad"].replace(" Isle", "").replace(" ", "")
        nesneKur(f"Nehir_{adSade}Gol{i + 1}", kol, verts, tris, None, [0.0, 0.0])
        rapor.append(f"Nehir_{adSade}Gol{i + 1}: su {sev:.1f} m, {len(tris)} üçgen")
    return rapor

# ---------- Yol şeritleri ----------
# Yollar 5 m'lik arazi ağına boyanınca testere dişi görünür; bunun yerine araziye oturan ince şerit mesh.
# Köşe yükseklikleri arazi mesh'ine ışın atılarak bulunur, sınıfa göre biraz yukarıda (kesişen yollar titremesin).
# Nehir ve köprü üstünde (arazi suyun altındaysa) şerit kesilir; köprüler ayrı modeldir.
# Ana adalarda ayrıca: yol kenarında toprak şerit, kapıdan yola taş patika, meyve ve zeytin ağacının dibinde toprak.

YOL_YUKSEK = {"cadde": 0.16, "sokak": 0.13, "aralik": 0.12, "patika": 0.10}
YOL_ADIM = 2.0
KENAR_GENIS = 0.9      # toprak kenar (m)
KENAR_YUKSEK = 0.05
PATIKA_RENK = {"Featherby Isle": (6, 9), "Villamar": (6, 9)}

class SeritKur:
    """Araziye oturan şerit ve daireleri tek mesh'te toplar."""
    def __init__(self, agac, satirlar=None):
        from mathutils import Vector
        self.agac, self.Vector, self.satirlar = agac, Vector, satirlar
        self.verts, self.tris, self.us, self.vs, self.ofs = [], [], [], [], []

    def yuk(self, x, z):
        h = self.agac.ray_cast(self.Vector((x, z, 400.0)), self.Vector((0, 0, -1)))
        return None if h[0] is None else h[0].z

    def zeminSatiri(self, x, z):
        """Altındaki arazinin palet satırı (0 çim, 4 toprak, 5 kum, 6 taş)."""
        h = self.agac.ray_cast(self.Vector((x, z, 400.0)), self.Vector((0, 0, -1)))
        return -1 if h[2] is None or self.satirlar is None else int(self.satirlar[h[2]])

    def kose(self, x, z, ofs, enAz=0.15):
        h = self.yuk(x, z)
        if callable(ofs):
            ofs = ofs((x, z))
        if h is None or h < enAz:
            return -1
        self.verts.append([x, z, h + ofs])
        self.ofs.append(ofs)
        return len(self.verts) - 1

    def yuz(self, ucgenler, renk):
        u, v = hucreUV(*renk)
        for t in ucgenler:
            if min(t) >= 0:
                self.tris.append(t)
                self.us.append(u)
                self.vs.append(v)

    def serit(self, p, enler, ofs, renk, gecerli=None):
        """p: orta çizgi (n, 2); enler: her kesitteki yan uzaklıklar (sayı veya (n,) dizi)."""
        yon = np.gradient(p, axis=0)
        yon /= np.linalg.norm(yon, axis=1)[:, None] + 1e-9
        dik = np.stack([-yon[:, 1], yon[:, 0]], 1)
        onceki = None
        for i in range(len(p)):
            sira = []
            for e in enler:
                q = p[i] + dik[i] * (e if np.isscalar(e) else e[i])
                sira.append(self.kose(q[0], q[1], ofs) if gecerli is None or gecerli(q) else -1)
            if onceki:
                for k in range(len(enler) - 1):
                    a, b, c, d = onceki[k], onceki[k + 1], sira[k], sira[k + 1]
                    if min(a, b, c, d) >= 0:
                        self.yuz([[a, b, d], [a, d, c]], renk)
            onceki = sira

    def daire(self, x, z, r, ofs, renk, n=8, don=0.0):
        m = self.kose(x, z, ofs + 0.05)
        if m < 0:
            return
        k = [self.kose(x + math.cos(don + i * 2 * math.pi / n) * r, z + math.sin(don + i * 2 * math.pi / n) * r, ofs) for i in range(n)]
        self.yuz([[m, k[i], k[(i + 1) % n]] for i in range(n)], renk)

    def halka(self, x, z, yaricaplar, ofs, renk, n=20, delik=False):
        """İç içe çemberlerden daire (araziye oturur); delik: ortası boş halka."""
        nok = lambda r: [self.kose(x + math.cos(i * 2 * math.pi / n) * r, z + math.sin(i * 2 * math.pi / n) * r, ofs) for i in range(n)]
        onceki = None
        for r in yaricaplar:
            k = nok(r)
            if onceki:
                self.yuz([u for i in range(n) for j in [(i + 1) % n] for u in ([onceki[i], k[i], k[j]], [onceki[i], k[j], onceki[j]])], renk)
            elif not delik:
                m = self.kose(x, z, ofs)
                self.yuz([[m, k[i], k[(i + 1) % n]] for i in range(n)], renk)
            onceki = k

    def tarh(self, t):
        """Meydandaki çim tarh (MeydanPark.mjs): yay ya da düz şerit {c, w} veya yuvarlak {x, z, r}; kenarında taş bordür."""
        if "r" in t:
            self.halka(t["x"], t["z"], [t["r"] * 0.5, t["r"] - 0.1], 0.10, (0, 12), 16)
            return
        pts = np.array(t["c"], dtype=np.float64)
        L = np.concatenate([[0.0], np.cumsum(np.hypot(*np.diff(pts, axis=0).T))])
        s = np.linspace(0, L[-1], max(2, int(L[-1] / 1.6) + 1))
        p = np.stack([np.interp(s, L, pts[:, 0]), np.interp(s, L, pts[:, 1])], 1)
        w = t["w"]
        self.serit(p, [-w, -w / 2, 0.0, w / 2, w], 0.10, (0, 12))

    def tasmaGider(self, tur=3):
        """Tümsekte arazi yüzün ortasından yola taşmasın: o yüzün köşeleri gerektiği kadar yükselir (katman sırası korunur)."""
        for _ in range(tur):
            ek = {}
            for t in self.tris:
                p = [self.verts[i] for i in t]
                for ag in ((1, 1, 1), (1, 1, 0), (0, 1, 1), (1, 0, 1)):
                    n = sum(ag)
                    x, z, y = (sum(a * q[e] for a, q in zip(ag, p)) / n for e in (0, 1, 2))
                    h = self.yuk(x, z)
                    fark = 0.0 if h is None else h + 0.4 * self.ofs[t[0]] - y
                    if fark > 0.005:
                        for a, i in zip(ag, t):
                            if a:
                                ek[i] = max(ek.get(i, 0.0), min(fark, 0.4))
            for i, e in ek.items():
                self.verts[i][2] += e

    def nesne(self, ad, kol):
        self.tasmaGider()
        verts, tris = np.array(self.verts), np.array(self.tris)
        v0, v1, v2 = verts[tris[:, 0]], verts[tris[:, 1]], verts[tris[:, 2]]
        ters = np.cross(v1 - v0, v2 - v0)[:, 2] < 0
        tris[ters] = tris[ters][:, [0, 2, 1]]
        kullan = np.unique(tris)
        yeni = np.full(len(verts), -1, dtype=np.int64)
        yeni[kullan] = np.arange(len(kullan))
        nesneKur(ad, kol, verts[kullan], yeni[tris], (np.array(self.us), np.array(self.vs)), [0.0, 0.0])
        return len(tris)

def yolSeritleri(sadece=None):
    from mathutils.bvhtree import BVHTree
    kol = koleksiyon("Arazi_Yol", bpy.data.collections["Arazi"])
    bpy.context.view_layer.update()  # yeni kurulan parçaların matrix_world değeri güncellensin
    rapor = []
    for ada in plan["adalar"]:
        Y = YER_ADA.get(ada["ad"])
        if not Y or not Y["yollar"] or (sadece and ada["ad"] not in sadece):
            continue
        ana = ada["tur"] == "ana"
        adSade = ada["ad"].replace(" Isle", "").replace(" ", "")
        nes = list(bpy.data.collections["Arazi_" + adSade].objects) if ana else [bpy.data.objects["Arazi_" + adSade]]
        V, P, satirlar = [], [], []
        for o in nes:
            mw = o.matrix_world
            b = len(V)
            V += [mw @ v.co for v in o.data.vertices]
            P += [[b + i for i in p.vertices] for p in o.data.polygons]
            uv = np.empty(len(o.data.loops) * 2, dtype=np.float32)
            o.data.uv_layers.active.data.foreach_get("uv", uv)
            ilk = np.empty(len(o.data.polygons), dtype=np.int32)
            o.data.polygons.foreach_get("loop_start", ilk)
            satirlar.append(paletSatiri(uv[1::2][ilk]))
        S = SeritKur(BVHTree.FromPolygons(V, P), np.concatenate(satirlar))
        kopru = [(k["x"], k["z"], math.radians(k["yaw"]), k["uzunluk"] / 2 - 0.6, k["genislik"] / 2 + 2) for k in Y.get("kopruler", [])]
        tas = [np.array(al["noktalar"], dtype=np.float64) for al in Y["alanlar"] if al["tur"] in TAS_ZEMIN] if ana else []
        meydan = [np.array(al["noktalar"], dtype=np.float64) for al in Y["alanlar"] if al["tur"] == "meydan"] if ana else []
        renk = YOL_RENK.get(ada["ad"], YOL_VARSAYILAN)

        def kopruDisi(q):
            for kx, kz, ky, ku, kg in kopru:
                dx, dz = q[0] - kx, q[1] - kz
                if abs(dx * math.sin(ky) + dz * math.cos(ky)) < ku and abs(dx * math.cos(ky) - dz * math.sin(ky)) < kg:
                    return False
            return True
        def yolOlur(q):       # meydanın döşemesi bütündür, içinden geçen yol ayrıca çizilmez (Safa, Oturum 39)
            return kopruDisi(q) and not any(alanIci(q[None, 0], q[None, 1], t)[0] for t in meydan)
        def toprakOlur(q):    # taş boyalı zeminde (eski kentin döşemesi, kumsal) toprak kenar çizilmez (hata notu 38, Oturum 44)
            return kopruDisi(q) and not any(alanIci(q[None, 0], q[None, 1], t)[0] for t in tas) and S.zeminSatiri(q[0], q[1]) not in (5, 6)

        yariEn = lambda o: o["genislik"] / 2.0 + (YAYA_EK if o.get("yaya") else 0.0)
        banliyoMu = lambda o: ada["ad"] == "Villamar" and any(q["yol"] == o["ad"] for q in Y.get("parseller", []))
        renkOf = lambda o: (6, 4) if banliyoMu(o) else (6, 9) if o.get("yaya") else renk.get(o["sinif"], (6, 8))
        sira = {o["ad"]: i for i, o in enumerate(Y["yollar"])}
        oncelik = lambda o: ({"cadde": 3, "sokak": 2, "aralik": 1, "patika": 0}.get(o["sinif"], 1), bool(o.get("yaya")), o["genislik"], -sira[o["ad"]])
        cizgisi = {o["ad"]: np.array(o["noktalar"], dtype=np.float64) for o in Y["yollar"] if len(o["noktalar"]) > 1}
        disinda = lambda q, kom, pay: all(cizgiyeUzaklik(q[None, 0], q[None, 1], cizgisi[o["ad"]])[0] > yariEn(o) + pay for o in kom)
        yollar = []
        for y in Y["yollar"]:
            pts = np.array(y["noktalar"], dtype=np.float64)
            L = np.concatenate([[0.0], np.cumsum(np.hypot(*np.diff(pts, axis=0).T))])
            if L[-1] < 1.0:
                continue
            t = np.linspace(0, L[-1], max(2, int(L[-1] / YOL_ADIM) + 1))
            p = np.stack([np.interp(t, L, pts[:, 0]), np.interp(t, L, pts[:, 1])], 1)
            w = y["genislik"] / 2.0
            if y.get("yaya"):
                w += YAYA_EK
            enler = [-w, -w / 2, 0.0, w / 2, w] if w > 2.5 else [-w, 0.0, w]
            if y.get("sivri"):     # ayak izinden oluşan yol: iki ucu kesik durmasın, daralarak kaybolur
                dar = np.sqrt(np.clip(np.minimum(t, L[-1] - t) / 7.0, 0.012, 1.0))
                enler = [e * dar for e in enler]
            banliyo = ada["ad"] == "Villamar" and any(q["yol"] == y["ad"] for q in Y.get("parseller", []))
            yolRengi = (6, 4) if banliyo else (6, 9) if y.get("yaya") else renk.get(y["sinif"], (6, 8))   # yaya: dükkânlı sokak, taş döşeme
            # kesişmede öncelikli yol üstte kalır, öteki onun altına dalar: iki döşeme birbirine karışmaz (hata notu 38, Oturum 44)
            komsu = [o for o in Y["yollar"] if o is not y and o["ad"] in cizgisi and cizgiyeUzaklik(p[:, 0], p[:, 1], cizgisi[o["ad"]]).min() < yariEn(o) + w + 6.0]
            ustteki = [(cizgisi[o["ad"]], yariEn(o)) for o in komsu if renkOf(o) != yolRengi and oncelik(o) > oncelik(y)]
            taban = YOL_YUKSEK.get(y["sinif"], 0.12)
            S.serit(p, enler, (lambda q, u=ustteki, t0=taban: 0.03 if any(cizgiyeUzaklik(np.array([q[0]]), np.array([q[1]]), n)[0] < e - 0.3 for n, e in u) else t0) if ustteki else taban, yolRengi, yolOlur)
            yollar.append((y, p, w))
            if y.get("yaya"):       # masaların durduğu kenar şeridini ayıran koyu taş bant
                for yn in (-1, 1):
                    S.serit(p, sorted([yn * (w - 3.1), yn * (w - 2.8)]), YOL_YUKSEK["cadde"] + 0.03, (6, 7), lambda q: kopruDisi(q) and disinda(q, komsu, 0.2) and not any(alanIci(q[None, 0], q[None, 1], t)[0] for t in tas))
            elif banliyo:
                kd = lambda q: kopruDisi(q) and disinda(q, komsu, 0.3) \
                    and all(math.hypot(q[0] - d["x"], q[1] - d["z"]) > d["r"] + 0.2 for d in Y.get("donusler", []))
                for yn in (-1, 1):      # bordür ve kaldırım
                    sr = lambda a0, a1: sorted([yn * a0, yn * a1])
                    S.serit(p, sr(w - 0.02, w + 0.28), 0.2, (6, 10), kd)
                    S.serit(p, sr(w + 1.75, w + 3.35), 0.12, (6, 10), kd)
            elif ana and y.get("kaldirim"):
                kd = lambda q: kopruDisi(q) and disinda(q, komsu, 0.3)
                for yn in (-1, 1):
                    S.serit(p, sorted([yn * (w - 0.02), yn * (w + y["kaldirim"] + 0.4)]), 0.2, (6, 10), kd)
            elif ana and y["sinif"] != "patika":
                i = np.arange(len(p))
                dis = w + KENAR_GENIS + 0.16 * np.sin(i * 1.7) + 0.16 * np.sin(i * 0.63)
                S.serit(p, [w - 0.15, dis], KENAR_YUKSEK, (4, 4), toprakOlur)
                S.serit(p, [-dis, -w + 0.15], KENAR_YUKSEK, (4, 4), toprakOlur)
        for t in Y.get("teraslar", []):
            S.halka(t["x"], t["z"], [t["r"] * q for q in np.linspace(0, 1, max(3, int(t["r"] / 2.2)) + 1)[1:-1]] + [t["r"] - 0.35], 0.15, (6, 9), 20)
            S.halka(t["x"], t["z"], [t["r"] - 0.35, t["r"]], 0.18, (6, 10), 20, True)
        for t in Y.get("tarhlar", []):   # meydan ve avlulardaki çim tarhlar (Oturum 39)
            S.tarh(t)
        if ana:
            for d in Y.get("donusler", []):
                yakin = min(Y["yollar"], key=lambda y: cizgiyeUzaklik(np.array([d["x"]]), np.array([d["z"]]), np.array(y["noktalar"]))[0])
                asfalt = any(q["yol"] == yakin["ad"] for q in Y.get("parseller", []))
                S.daire(d["x"], d["z"], d["r"], 0.14, (6, 4) if asfalt else renk.get(yakin["sinif"], (6, 8)), 24)
            patika = daire = 0
            yolN = {y["ad"]: (p, w) for y, p, w in yollar}
            for e in Y["evler"]:
                if e["yol"] not in yolN:
                    continue
                p, w = yolN[e["yol"]]
                a = math.radians(e["yaw"])
                on = np.array([math.sin(a), math.cos(a)])
                bas = np.array([e["kapiX"], e["kapiZ"]]) + on * 0.6
                q = bas + on * np.arange(0.0, 18.0, 0.5)[:, None]
                yakin = cizgiyeUzaklik(q[:, 0], q[:, 1], p) < w
                if not yakin.any() or np.argmax(yakin) < 3:
                    continue
                boy = np.argmax(yakin) * 0.5 + 0.3
                t = np.linspace(0, boy, max(2, int(boy / 1.5) + 1))
                villa = e["set"] == "V"
                S.serit(bas + on * t[:, None], [-0.9, 0.0, 0.9] if villa else [-0.7, 0.0, 0.7], 0.13 if villa else 0.09, (6, 10) if villa else PATIKA_RENK[ada["ad"]])
                patika += 1
            for al in Y["alanlar"]:      # parktaki oyun alanının kumu (Seabreeze Park, Oturum 28)
                if al.get("kum"):
                    S.daire(al["kum"]["x"], al["kum"]["z"], al["kum"]["r"], 0.06, (5, 2), 20)
            for i, g in enumerate(Y["agaclar"]):
                if g["tur"] in ("meyve", "zeytin"):
                    S.daire(g["x"], g["z"], 1.5 if g["tur"] == "meyve" else 1.3, 0.05, (4, 3), 7, i * 1.3)
                    daire += 1
            ek = f", {patika} kapı yolu, {daire} ağaç dibi"
        else:
            ek = ""
        if not S.tris:
            continue
        rapor.append(f"Yol_{adSade}: {S.nesne('Yol_' + adSade, kol)} üçgen{ek}")
    return rapor


# ---------- Dışa aktarma ----------

FBX_HEDEF = os.path.join(KOK, "..", "..", "UnityProject", "Assets", "_Game", "Models", "Arazi")

def fbxYaz(nesneler, dosya):
    for o in bpy.context.view_layer.objects:
        o.select_set(False)
    for o in nesneler:
        o.select_set(True)
    bpy.context.view_layer.objects.active = nesneler[0]
    bpy.ops.export_scene.fbx(
        filepath=dosya, use_selection=True, object_types={"MESH"},
        apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=True,
        add_leaf_bones=False, mesh_smooth_type="FACE", use_mesh_modifiers=True,
        use_custom_props=False, path_mode="AUTO", embed_textures=False)

def disaAktar(hedef=None, sadece=None):
    """Model standardı bölüm 11: her FBX tek varlık ve onun çarpışma mesh'i.
    hedef verilmezse Unity klasörü; sadece: yalnızca adı geçen adalar (ör. ["Featherby Isle", "Stone 1"]), onların yolları
    ve suları; kayalıklar için listeye "Kayalik" yazılır."""
    hedef = os.path.abspath(hedef or FBX_HEDEF)
    os.makedirs(hedef, exist_ok=True)
    sade = lambda ad: ad.replace(" Isle", "").replace(" ", "")
    istenen = [a for a in plan["adalar"] if not sadece or a["ad"] in sadece]
    # dışlanmış koleksiyonlar seçilemez; hepsini görünür yap
    def ac(lc):
        lc.exclude = False
        lc.hide_viewport = False
        for c in lc.children:
            ac(c)
    ac(bpy.context.view_layer.layer_collection)
    nesne = lambda ad: [bpy.data.objects[n] for n in (ad, ad + "_Carpisma") if bpy.data.objects.get(n)]
    koleksiyon = lambda ad: list(bpy.data.collections[ad].objects) if bpy.data.collections.get(ad) else []
    isler = []
    for a in istenen:
        ad = "Arazi_" + sade(a["ad"])
        isler.append((koleksiyon(ad) + koleksiyon(ad + "_Carpisma") if a["tur"] == "ana" else nesne(ad), ad))
    if not sadece or "Kayalik" in sadece:
        isler += [(nesne(o.name), o.name) for o in koleksiyon("Arazi_Kucuk") if o.name.startswith("Arazi_Kayalik") and not o.name.endswith("_Carpisma")]
    for o in koleksiyon("Arazi_Yol") + koleksiyon("Arazi_Su"):
        if any(o.name.startswith((t + sade(a["ad"]))) for a in istenen for t in ("Yol_", "Nehir_")):
            isler.append(([o], o.name))
    for nes, ad in isler:
        if not nes:
            raise ValueError("Sahnede yok: " + ad)
        fbxYaz(nes, os.path.join(hedef, ad + ".fbx"))
    return [ad + ".fbx" for _, ad in isler]
