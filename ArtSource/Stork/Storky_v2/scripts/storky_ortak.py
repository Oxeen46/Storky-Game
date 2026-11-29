# Storky v2 · ortak sabitler (model, iskelet ve animasyon betikleri bunu paylaşır).
# Birim: 1 = 1 m. Öne bakış: -Y. Yukarı: +Z. Sol (.L) = +X.
from mathutils import Vector as V

ROOT = r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game"
KAYNAK = ROOT + r"\ArtSource\Stork\Storky_v2"
BLEND = KAYNAK + r"\Storky_v2.blend"
UNITY_KLASOR = ROOT + r"\UnityProject\Assets\_Game\Art\Stork\v2"
TESLIM = ROOT + r"\.orkestra\dalga-02\teslim"
FPS = 30

# Hero Lite ile aynı boy: tabandan baş tepesine 1,275 m; kanat açıklığı ~2,33 m.
BOY = 1.275

# ---- Palet (renk geçişi): 4 ton sütunu x satırlar; hücre 16 px ----
HUCRE = 16
TONLAR = 4
PALET_SATIRLAR = [
    # 0 beyaz gövde
    ["F9F6EF", "EEE9DE", "D6D1C9", "B9B4B1"],
    # 1 siyah kanat ucu ve kenar tüyleri
    ["3B393F", "27252B", "1C1B20", "131217"],
    # 2 turuncu-kırmızı gaga ve bacak
    ["F2663F", "DE4A2B", "BA3820", "8F2A18"],
    # 3 siyah göz
    ["15151A", "0C0C10", "0A0A0D", "060608"],
]
SATIR_BEYAZ, SATIR_SIYAH, SATIR_KIRMIZI, SATIR_GOZ = 0, 1, 2, 3
PALET_GEN = HUCRE * TONLAR
PALET_YUK = HUCRE * len(PALET_SATIRLAR)

# ---- Gövde / boyun / baş yolu: (konum, yarı genişlik x, yarı yükseklik) ----
GOVDE_YOLU = [
    (V((0, 0.40, 0.76)), 0.020, 0.025),   # kuyruk kökü ucu
    (V((0, 0.33, 0.79)), 0.085, 0.085),
    (V((0, 0.22, 0.82)), 0.140, 0.130),
    (V((0, 0.08, 0.84)), 0.165, 0.160),   # karın en geniş
    (V((0, -0.06, 0.86)), 0.165, 0.165),
    (V((0, -0.17, 0.90)), 0.135, 0.150),  # göğüs
    (V((0, -0.24, 0.98)), 0.085, 0.100),  # boyun tabanı
    (V((0, -0.28, 1.05)), 0.050, 0.055),
    (V((0, -0.31, 1.12)), 0.045, 0.050),
    (V((0, -0.32, 1.175)), 0.042, 0.048),  # boyun üstü
    (V((0, -0.335, 1.205)), 0.050, 0.052),  # baş
    (V((0, -0.37, 1.222)), 0.054, 0.054),
    (V((0, -0.41, 1.217)), 0.042, 0.042),  # gaga bağlantısı
]

# ---- Kemikler: ad -> (baş, kuyruk, ebeveyn, eksen ipucu türü, deform) ----
# 'x' ipucu: yerel X = dünya X. 'z' ipucu: yerel Z = yukarı (kanat kemikleri).
def _s(p, s):
    return V((p[0] * s, p[1], p[2]))

def _kanat(s):
    return {
        "sh": _s((0.15, -0.02, 0.92), s), "el": _s((0.55, 0.04, 0.98), s),
        "wr": _s((0.88, -0.02, 1.05), s), "hd": _s((0.98, -0.05, 1.08), s),
        "tp": _s((1.16, -0.03, 1.14), s),
    }

KANAT = {1: _kanat(1), -1: _kanat(-1)}
KOKLER = {  # bacak: kalça, diz, bilek (ayak bileği), ayak, parmak ucu
    1: {"hp": V((0.085, 0.06, 0.66)), "kn": V((0.085, 0.03, 0.53)),
        "an": V((0.09, 0.11, 0.29)), "ft": V((0.09, 0.05, 0.012)), "to": V((0.09, -0.06, 0.012))},
    -1: {"hp": V((-0.085, 0.06, 0.66)), "kn": V((-0.085, 0.03, 0.53)),
         "an": V((-0.09, 0.11, 0.29)), "ft": V((-0.09, 0.05, 0.012)), "to": V((-0.09, -0.06, 0.012))},
}

def kemik_tanimlari():
    k = {}
    k["Root"] = (V((0, 0, 0)), V((0, 0, 0.12)), None, "x", False)
    k["Spine_01"] = (V((0, 0.26, 0.80)), V((0, 0.02, 0.85)), "Root", "x", True)
    k["Spine_02"] = (V((0, 0.02, 0.85)), V((0, -0.20, 0.93)), "Spine_01", "x", True)
    k["Neck_01"] = (V((0, -0.20, 0.93)), V((0, -0.26, 1.02)), "Spine_02", "x", True)
    k["Neck_02"] = (V((0, -0.26, 1.02)), V((0, -0.29, 1.09)), "Neck_01", "x", True)
    k["Neck_03"] = (V((0, -0.29, 1.09)), V((0, -0.315, 1.15)), "Neck_02", "x", True)
    k["Neck_04"] = (V((0, -0.315, 1.15)), V((0, -0.32, 1.185)), "Neck_03", "x", True)
    k["Head"] = (V((0, -0.32, 1.185)), V((0, -0.40, 1.217)), "Neck_04", "x", True)
    k["Beak"] = (V((0, -0.385, 1.197)), V((0, -0.68, 1.172)), "Head", "x", True)
    k["Tail_C"] = (V((0, 0.34, 0.79)), V((0, 0.62, 0.74)), "Spine_01", "x", True)
    k["Tail_L"] = (V((0.02, 0.34, 0.79)), V((0.17, 0.60, 0.74)), "Spine_01", "x", True)
    k["Tail_R"] = (V((-0.02, 0.34, 0.79)), V((-0.17, 0.60, 0.74)), "Spine_01", "x", True)
    for s, sfx in ((1, ".L"), (-1, ".R")):
        w = KANAT[s]
        k["WingUpper" + sfx] = (w["sh"], w["el"], "Spine_02", "z", True)
        k["WingFore" + sfx] = (w["el"], w["wr"], "WingUpper" + sfx, "z", True)
        k["WingHand" + sfx] = (w["wr"], w["hd"], "WingFore" + sfx, "z", True)
        k["WingTip" + sfx] = (w["hd"], w["tp"], "WingHand" + sfx, "z", True)
        b = KOKLER[s]
        k["Thigh" + sfx] = (b["hp"], b["kn"], "Spine_01", "x", True)
        k["Shin" + sfx] = (b["kn"], b["an"], "Thigh" + sfx, "x", True)
        k["Tarsus" + sfx] = (b["an"], b["ft"], "Shin" + sfx, "x", True)
        k["Toe" + sfx] = (b["ft"], b["to"], "Tarsus" + sfx, "x", True)
    return k

# Kontrol kemikleri (deform değil): IK hedefleri ve diz/bilek kutup noktaları
def kontrol_tanimlari():
    c = {}
    for s, sfx in ((1, ".L"), (-1, ".R")):
        b = KOKLER[s]
        c["Foot_IK" + sfx] = V((b["ft"].x, b["ft"].y, b["ft"].z))
        c["Leg_Pole" + sfx] = V((b["an"].x, b["an"].y + 0.55, b["an"].z))
    return c

DEFORM_SIRASI = [a for a, v in kemik_tanimlari().items() if v[4]]
