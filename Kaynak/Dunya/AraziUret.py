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
        liman = np.zeros(iz.shape)
        sazlik = np.zeros(iz.shape)
        for bi, t in enumerate(tipler):
            genlik[iz == bi] = GURULTU_GENLIK.get(t, 1.0)
            if t == "liman": liman[iz == bi] = 1.0
            if t == "sazlik": sazlik[iz == bi] = 1.0
        self.genlik = bulanik(genlik, 5)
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
            "rafGenislik": 14.0, "sigSinir": -4.0, "tepeKiyi": 3.0, "ucurumKiyi": 3.0}

# ---------- Yükseklik ----------

def yukseklik(px, pz, poly, merkez, pr, tohum):
    s = isaretliMesafe(px, pz, poly)
    ucurum = aciPenceresi(px, pz, merkez, pr["ucurum"])
    kumsal = np.ones(px.shape) if pr.get("tumKumsal") else aciPenceresi(px, pz, merkez, pr["kumsal"])

    # deniz tarafı: kıyıdan açığa doğru yavaşça derinleşen sığlık
    raf = pr["rafGenislik"] * (1 - kumsal) * (1 - ucurum) + pr["rafGenislik"] * 1.5 * kumsal + 45.0 * ucurum
    deniz = -0.6 - 15.0 * yumusak(0.0, raf, -s) - 2.5 * ucurum * yumusak(0.0, 6.0, -s)

    # kara tarafı
    yukselis = (1.0 + 2.5 * yumusak(0.0, 110.0, s)) * (1 - kumsal) + (0.5 + 1.5 * yumusak(0.0, 90.0, s)) * kumsal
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
        lx, lz = px - merkez[0], pz - merkez[1]
        kz = 76.0 * np.sin(lx / 84.0) + 24.0 * np.sin(lx / 34.0)
        dk = np.abs(lz - kz)
        kara = np.minimum(kara, 3.0 + (kara - 3.0) * yumusak(14.0, 36.0, dk))

    # lagün: içte deniz suyuyla dolan çukur, güneye açılan ağız
    if pr.get("lagun"):
        lx, lz = px - merkez[0], pz - merkez[1]
        dn = np.hypot(lx / 1.15, lz)
        ic = 1.0 - yumusak(80.0, 124.0, dn)
        agiz = (1.0 - yumusak(16.0, 32.0, np.abs(lx - 20.0))) * (lz < 0)
        cukur = np.maximum(ic, agiz)
        kara = kara * (1 - cukur) + (-2.5) * cukur

    h = np.where(s > 0, kara, deniz)
    return h, s, kumsal, ucurum

# ---------- Renk (palet hücresi) ----------

def hucreUV(satir, sutun):
    return (sutun * 16 + 8) / 256.0, 1.0 - (satir * 16 + 8) / 256.0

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

def yerlesimAlanBoya(adaAd, cx, cz, tohum, koy):
    ada = YER_ADA.get(adaAd)
    if ada is None:
        return
    ix, iz = np.round(cx * 3).astype(np.int64), np.round(cz * 3).astype(np.int64)
    r = karistir(ix, iz, tohum + 77)
    for al in ada["alanlar"]:
        pts = np.array(al["noktalar"], dtype=np.float64)
        if disarida(pts, cx, cz, 5.0):
            continue
        tur = al["tur"]
        qx, qz = cx, cz
        if tur not in KESKIN_ALAN:
            qx = cx + 7.0 * fbm(cx, cz, 22.0, tohum + 5, 2)
            qz = cz + 7.0 * fbm(cx, cz, 22.0, tohum + 9, 2)
        m = cizgiyeUzaklik(qx, qz, pts) < al["genislik"] / 2 if al.get("genislik") else alanIci(qx, qz, pts)
        if not m.any():
            continue
        if tur in ("tarla", "bahce"):
            # alana göre sabit yönlü 3 m'lik şeritler: ekin ve toprak
            ac = (sum(map(ord, al["ad"])) % 180) * math.pi / 180.0
            serit = np.floor((cx * math.cos(ac) + cz * math.sin(ac)) / 3.0).astype(int) % 2 == 0
            if "Vineyard" in al["ad"]:
                a, b = (0, 1), (4, 2)
            elif "Goat" in al["ad"]:
                a, b = (4, 4), (4, 3)
            elif tur == "bahce":
                a, b = (0, 3), (4, 2)
            else:
                a, b = (5, 9), (4, 3)
            koy(m & serit, *a)
            koy(m & ~serit, *b)
        elif tur == "cicek":
            koy(m, 0, 4)
            if "Sunflower" in al["ad"]:
                s, c = np.full(r.shape, 12), np.where(r < 0.8, 0, 14)
            else:
                s, c = sec(CICEK, r)
            # çiçekler öbek öbek: geniş gürültünün yüksek yerlerinde sık, arada seyrek
            obek = fbm(cx, cz, 16.0, tohum + 93, 2)
            tane = m & (karistir(ix, iz, tohum + 91) < np.clip(0.1 + 0.6 * obek, 0.03, 0.55))
            koy(tane, s, c)
        elif tur in ALAN_RENK:
            # ton geçişi üçgen üçgen değil, geniş lekeler hâlinde
            s, c = sec(ALAN_RENK[tur], np.clip(0.5 + 0.9 * fbm(cx, cz, 35.0, tohum + 97, 2), 0, 0.999))
            koy(m, s, c)

def yerlesimYolBoya(adaAd, cx, cz, hc, koy):
    ada = YER_ADA.get(adaAd)
    if ada is None:
        return
    renk = YOL_RENK.get(adaAd, YOL_VARSAYILAN)
    for y in ada["yollar"]:
        pts = np.array(y["noktalar"], dtype=np.float64)
        w = max(y["genislik"] / 2.0, 2.6)
        if disarida(pts, cx, cz, w):
            continue
        koy((cizgiyeUzaklik(cx, cz, pts) < w) & (hc > 0.3), *renk.get(y["sinif"], (6, 8)))

CIM_RAMPA = 6       # Palet_Dunya satır 0, sütun 6-15: birbirine çok yakın 10 çim tonu (koyu -> açık)
CIM_RAMPA_ADET = 10

def renkle(pr, hc, egim, sc, kumsal, tip, drn, cx, cz, tohum):
    """Renk rastgele üçgen üçgen değil, geniş ve yumuşak alanlarla verilir; şekli ışık gösterir.
    Çim: yakın tonlu rampadan, geniş alan + yükseklik + eğime göre. Yamaç: toprak. Uçurum: yatay kaya katmanları."""
    n = hc.shape[0]
    satir = np.zeros(n, dtype=int)
    sutun = np.zeros(n, dtype=int)

    def koy(maske, s, c):
        satir[maske] = s if np.isscalar(s) else s[maske]
        sutun[maske] = c if np.isscalar(c) else c[maske]

    # çim tonu: çok geniş alanlar (260 m) + hafif orta ölçek (80 m), tepelere doğru biraz açık, eğimde biraz koyu
    alan = fbm(cx, cz, 260.0, tohum + 41, 2)
    orta = fbm(cx, cz, 80.0, tohum + 43, 2)
    t = 0.48 + 0.30 * alan + 0.08 * orta + np.clip(hc, 0.0, 60.0) * 0.003 - 0.22 * yumusak(10.0, 30.0, egim)
    if pr["kuru"]:
        t = t + 0.22
    if pr.get("cicek"):
        t = t + 0.12
    rampa = CIM_RAMPA + np.clip(np.round(t * (CIM_RAMPA_ADET - 1)), 0, CIM_RAMPA_ADET - 1).astype(int)
    koy(np.ones(n, dtype=bool), 0, rampa)
    if tip is not None:
        koy(tip == "sazlik", 1, np.where(alan > 0, 3, 2))
    if pr.get("adaAd"):
        yerlesimAlanBoya(pr["adaAd"], cx, cz, tohum, lambda m, s_, c_: koy(m & (hc > 0.6), s_, c_))

    # kıyı ve deniz tabanı: derinliğe göre sabit tonlar, kumsal sınırı kıvrımlı
    kenar = 25.0 + 10.0 * fbm(cx, cz, 60.0, tohum + 51, 2)
    koy((kumsal > 0.4) & (sc < kenar) & (hc < 2.5), 5, 4)
    koy((hc < 0.9) & (hc >= -0.6), 5, 3)
    koy((hc < -0.6) & (hc >= -5.0), 5, 2)
    koy(hc < -5.0, 5, 1)

    # eğim: çimden toprağa, topraktan kayaya temiz geçiş
    kizil = pr.get("kizil")
    yamac = (egim > 28) & (egim <= 48) & (hc > 0.3)
    ucurumM = (egim > 48) & (hc > -1.0)
    # kaya katmanları: yüksekliğe göre yatay şeritler, hafif dalgalı
    katman = np.floor((hc + 1.2 * fbm(cx, cz, 45.0, tohum + 61, 2)) / 3.5).astype(int) % 5
    if kizil:
        koy(yamac, 8, 2)
        koy(ucurumM, 8, np.array([2, 1, 2, 3, 1])[katman])
        ust = (egim <= 28) & (hc > 8)
        koy(ust, 4, np.where(alan > -0.3, 4, 3))
    else:
        koy(yamac, 4, 3)
        koy(ucurumM, 6, np.array([4, 3, 4, 5, 3])[katman])

    if pr["tur"] == "kaya":
        koy(hc > -1.0, 6, np.array([4, 3, 4, 5, 3])[katman])
    if (pr["tur"] == "adacik" or pr["tur"] == "kesif") and not kizil:
        # kıyı kayalık bant
        koy((sc < 9) & (hc > 0.5) & ~(kumsal > 0.4), 6, 3)

    # nehir yatağı en son: yatak ıslak kum, kenar kum, oyulmuş şev açık toprak (yamaç kuralının üstüne yazar)
    # drn: su kenarına göre uzaklık (eksi = suyun altı)
    if drn is not None:
        koy((drn < 7.0) & (hc > -1.0), 4, 4)
        koy((drn < 3.0) & (hc > -1.0), 5, 3)
        koy((drn < -1.5) & (hc > -1.0), 5, 2)

    return hucreUV(satir, sutun)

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
    PX, PZ = (X + jx).ravel(), (Z + jz).ravel()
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

def ucgenBilgi(verts, tris, H, S, KUM, pr):
    p0, p1, p2 = verts[tris[:, 0]], verts[tris[:, 1]], verts[tris[:, 2]]
    nrm = np.cross(p1 - p0, p2 - p0)
    nrm = nrm * np.sign(nrm[:, 2:3] + 1e-9)
    # eğim, komşu üçgenlerle yumuşatılmış normalden: renk bölgeleri üçgen üçgen titremez
    kose = np.zeros((len(verts), 3))
    for _ in range(2):
        kose[:] = 0.0
        for k in range(3):
            np.add.at(kose, tris[:, k], nrm)
        nrm = kose[tris[:, 0]] + kose[tris[:, 1]] + kose[tris[:, 2]]
    egim = np.degrees(np.arccos(np.clip(np.abs(nrm[:, 2]) / np.linalg.norm(nrm, axis=1), 0, 1)))
    hc = (H[tris[:, 0]] + H[tris[:, 1]] + H[tris[:, 2]]) / 3.0
    hmax = np.maximum(np.maximum(H[tris[:, 0]], H[tris[:, 1]]), H[tris[:, 2]])
    sc = (S[tris[:, 0]] + S[tris[:, 1]] + S[tris[:, 2]]) / 3.0
    kc = (KUM[tris[:, 0]] + KUM[tris[:, 1]] + KUM[tris[:, 2]]) / 3.0
    cx = (p0[:, 0] + p1[:, 0] + p2[:, 0]) / 3.0
    cz = (p0[:, 1] + p1[:, 1] + p2[:, 1]) / 3.0
    return egim, hc, hmax, sc, kc, cx, cz

def parcaYaz(ad, kol, kolC, verts, tris, H, S, KUM, pr, tohum, konum):
    egim, hc, hmax, sc, kc, cx, cz = ucgenBilgi(verts, tris, H, S, KUM, pr)
    tut = hmax > pr.get("sigSinir", SIG_SINIR)
    if not tut.any():
        return 0
    tip = pr["bolge"].tip(cx, cz) if pr["bolge"] is not None else None
    drn = None
    if pr.get("nehirProfil") is not None:
        dr, _, yari = nehirYakin(cx, cz, pr["nehirProfil"])
        drn = dr - yari
    uv = renkle(pr, hc, egim, sc, kc, tip, drn, cx, cz, tohum)

    def sikistir(maske):
        tr = tris[maske]
        kullan = np.unique(tr)
        yeni = np.full(len(verts), -1, dtype=np.int64)
        yeni[kullan] = np.arange(len(kullan))
        v = verts[kullan].copy()
        v[:, 0] -= konum[0]
        v[:, 1] -= konum[1]
        return v, yeni[tr]

    v, t = sikistir(tut)
    nesneKur(ad, kol, v, t, (uv[0][tut], uv[1][tut]), konum)
    ct = hmax > CARPISMA_SINIR
    if ct.any():
        v2, t2 = sikistir(ct)
        o = nesneKur(ad + "_Carpisma", kolC, v2, t2, None, konum)
        o.display_type = "WIRE"
    return int(tut.sum())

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
            pr = anaProfil(ada)
            pr["adaAd"] = ada["ad"]
            pr["goller"] = golleriBul(ada, pr, tohum)
            GOL_KAYIT[ada["ad"]] = pr["goller"]
            kol = koleksiyon("Arazi_" + adSade, kok)
            kolC = koleksiyon("Arazi_" + adSade + "_Carpisma", kok)
            x0, z0, x1, z1 = poly[:, 0].min() - 180, poly[:, 1].min() - 180, poly[:, 0].max() + 180, poly[:, 1].max() + 180
            c0, c1 = int(math.floor(x0 / PARCA)), int(math.ceil(x1 / PARCA))
            r0, r1 = int(math.floor(z0 / PARCA)), int(math.ceil(z1 / PARCA))
            toplam, sayi = 0, 0
            for ci in range(c0, c1):
                for ri in range(r0, r1):
                    xs = ci * PARCA + np.arange(0, PARCA + 0.01, ADIM_ANA)
                    zs = ri * PARCA + np.arange(0, PARCA + 0.01, ADIM_ANA)
                    verts, tris, H, S, KUM = izgaraMesh(xs, zs, poly, merkez, pr, tohum, True)
                    ad = f"Arazi_{adSade}_{ci - c0:02d}_{ri - r0:02d}"
                    n = parcaYaz(ad, kol, kolC, verts, tris, H, S, KUM, pr, tohum, (ci * PARCA, ri * PARCA))
                    if n:
                        toplam += n
                        sayi += 1
            rapor.append(f"{ada['ad']}: {sayi} parça, {toplam} üçgen")
        else:
            pr = kucukProfil(ada)
            pr["adaAd"] = ada["ad"]
            kol = koleksiyon("Arazi_Kucuk", kok)
            kolC = koleksiyon("Arazi_Kucuk_Carpisma", kok)
            adim = 5.0 if ada["tur"] == "kesif" else 4.0
            pay = pr["rafGenislik"] + 10
            x0, z0, x1, z1 = poly[:, 0].min() - pay, poly[:, 1].min() - pay, poly[:, 0].max() + pay, poly[:, 1].max() + pay
            xs = np.arange(x0, x1 + 0.01, adim)
            zs = np.arange(z0, z1 + 0.01, adim)
            verts, tris, H, S, KUM = izgaraMesh(xs, zs, poly, merkez, pr, tohum, False)
            n = parcaYaz("Arazi_" + adSade, kol, kolC, verts, tris, H, S, KUM, pr, tohum, merkez)
            rapor.append(f"{ada['ad']}: {n} üçgen")
    for i, k in enumerate(plan["kayaliklar"]):
        if sadece and "Kayalik" not in sadece:
            continue
        ad = f"Arazi_Kayalik{ {'buyuk': 'Buyuk', 'orta': 'Orta'}.get(k['tur'], 'Kucuk')}{i + 1:02d}"
        kiyi = next(x for x in kiyiVeri["karalar"] if x["ad"].endswith(f" {i + 1}") and x["tur"].startswith("kaya"))
        poly = np.array(kiyi["kiyi"], dtype=np.float64)
        pr = kayaProfil(k)
        kol = koleksiyon("Arazi_Kucuk", kok)
        kolC = koleksiyon("Arazi_Kucuk_Carpisma", kok)
        pay = pr["rafGenislik"] + 6
        adim = 4.0 if k["tur"] == "buyuk" else 3.0
        xs = np.arange(poly[:, 0].min() - pay, poly[:, 0].max() + pay + 0.01, adim)
        zs = np.arange(poly[:, 1].min() - pay, poly[:, 1].max() + pay + 0.01, adim)
        verts, tris, H, S, KUM = izgaraMesh(xs, zs, poly, k["konum"], pr, 300 + i, False)
        n = parcaYaz(ad, kol, kolC, verts, tris, H, S, KUM, pr, 300 + i, k["konum"])
        rapor.append(f"{ad}: {n} üçgen")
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
# Nehir ve köprü üstünde (arazi suyun altındaysa) şerit kesilir; köprüler ayrı model olacak.

YOL_YUKSEK = {"cadde": 0.16, "sokak": 0.13, "aralik": 0.12, "patika": 0.10}
YOL_ADIM = 2.0

def yolSeritleri():
    from mathutils.bvhtree import BVHTree
    from mathutils import Vector
    kol = koleksiyon("Arazi_Yol", bpy.data.collections["Arazi"])
    bpy.context.view_layer.update()  # yeni kurulan parçaların matrix_world değeri güncellensin
    rapor = []
    for ada in plan["adalar"]:
        Y = YER_ADA.get(ada["ad"])
        if not Y or not Y["yollar"]:
            continue
        adSade = ada["ad"].replace(" Isle", "").replace(" ", "")
        if ada["tur"] == "ana":
            nes = list(bpy.data.collections["Arazi_" + adSade].objects)
        else:
            nes = [bpy.data.objects["Arazi_" + adSade]]
        V, P = [], []
        for o in nes:
            mw = o.matrix_world
            b = len(V)
            V += [mw @ v.co for v in o.data.vertices]
            P += [[b + i for i in p.vertices] for p in o.data.polygons]
        agac = BVHTree.FromPolygons(V, P)
        kopru = [(k["x"], k["z"], math.radians(k["yaw"]), k["uzunluk"] / 2 + 3, k["genislik"] / 2 + 2) for k in Y.get("kopruler", [])]
        renk = YOL_RENK.get(ada["ad"], YOL_VARSAYILAN)
        verts, tris, us, vs = [], [], [], []
        for y in Y["yollar"]:
            pts = np.array(y["noktalar"], dtype=np.float64)
            L = np.concatenate([[0.0], np.cumsum(np.hypot(*np.diff(pts, axis=0).T))])
            if L[-1] < 1.0:
                continue
            t = np.linspace(0, L[-1], max(2, int(L[-1] / YOL_ADIM) + 1))
            p = np.stack([np.interp(t, L, pts[:, 0]), np.interp(t, L, pts[:, 1])], 1)
            yon = np.gradient(p, axis=0)
            yon /= np.linalg.norm(yon, axis=1)[:, None] + 1e-9
            dik = np.stack([-yon[:, 1], yon[:, 0]], 1)
            w = y["genislik"] / 2.0
            ofs = YOL_YUKSEK.get(y["sinif"], 0.12)
            u, v = hucreUV(*renk.get(y["sinif"], (6, 8)))
            enler = (-w, 0.0, w)
            sira = []
            for i in range(len(p)):
                satir = []
                for e in enler:
                    x, z = p[i] + dik[i] * e
                    gecerli = True
                    for kx, kz, ky, ku, kg in kopru:
                        dx, dz = x - kx, z - kz
                        boy = dx * math.sin(ky) + dz * math.cos(ky)
                        en = dx * math.cos(ky) - dz * math.sin(ky)
                        if abs(boy) < ku and abs(en) < kg:
                            gecerli = False
                    hit = agac.ray_cast(Vector((x, z, 400.0)), Vector((0, 0, -1)))
                    if hit[0] is None or hit[0].z < 0.15:
                        gecerli = False
                    satir.append(len(verts) if gecerli else -1)
                    if gecerli:
                        verts.append([x, z, hit[0].z + ofs])
                sira.append(satir)
            for i in range(len(p) - 1):
                for k in range(2):
                    a, b, c, d = sira[i][k], sira[i][k + 1], sira[i + 1][k], sira[i + 1][k + 1]
                    if min(a, b, c, d) < 0:
                        continue
                    tris += [[a, b, d], [a, d, c]]
                    us += [u, u]
                    vs += [v, v]
        if not tris:
            continue
        verts = np.array(verts)
        tris = np.array(tris)
        v0, v1, v2 = verts[tris[:, 0]], verts[tris[:, 1]], verts[tris[:, 2]]
        ters = np.cross(v1 - v0, v2 - v0)[:, 2] < 0
        tris[ters] = tris[ters][:, [0, 2, 1]]
        nesneKur("Yol_" + adSade, kol, verts, tris, (np.array(us), np.array(vs)), [0.0, 0.0])
        rapor.append(f"Yol_{adSade}: {len(tris)} üçgen")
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

def disaAktar():
    """Model standardı bölüm 11: her FBX tek varlık ve onun çarpışma mesh'i."""
    hedef = os.path.abspath(FBX_HEDEF)
    os.makedirs(hedef, exist_ok=True)
    # dışlanmış koleksiyonlar seçilemez; hepsini görünür yap
    def ac(lc):
        lc.exclude = False
        lc.hide_viewport = False
        for c in lc.children:
            ac(c)
    ac(bpy.context.view_layer.layer_collection.children["Arazi"])
    yazilan = []
    for ada in plan["adalar"]:
        adSade = ada["ad"].replace(" Isle", "").replace(" ", "")
        if ada["tur"] == "ana":
            nes = list(bpy.data.collections["Arazi_" + adSade].objects) + list(bpy.data.collections["Arazi_" + adSade + "_Carpisma"].objects)
            dosya = os.path.join(hedef, f"Arazi_{adSade}.fbx")
        else:
            ana = bpy.data.objects["Arazi_" + adSade]
            nes = [ana] + ([bpy.data.objects[ana.name + "_Carpisma"]] if bpy.data.objects.get(ana.name + "_Carpisma") else [])
            dosya = os.path.join(hedef, f"Arazi_{adSade}.fbx")
        fbxYaz(nes, dosya)
        yazilan.append(os.path.basename(dosya))
    for o in bpy.data.collections["Arazi_Kucuk"].objects:
        if not o.name.startswith("Arazi_Kayalik"):
            continue
        nes = [o] + ([bpy.data.objects[o.name + "_Carpisma"]] if bpy.data.objects.get(o.name + "_Carpisma") else [])
        fbxYaz(nes, os.path.join(hedef, o.name + ".fbx"))
        yazilan.append(o.name + ".fbx")
    for o in list(bpy.data.collections["Arazi_Yol"].objects) if bpy.data.collections.get("Arazi_Yol") else []:
        fbxYaz([o], os.path.join(hedef, o.name + ".fbx"))
        yazilan.append(o.name + ".fbx")
    for o in bpy.data.collections["Arazi_Su"].objects:
        fbxYaz([o], os.path.join(hedef, o.name + ".fbx"))
        yazilan.append(o.name + ".fbx")
    return yazilan
