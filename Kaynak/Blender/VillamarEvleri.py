# Storky · Villamar (İnsan Adası) ev tipleri: V villa (12), E sıra ev (4), S dükkânlı ev (3), B balıkçı evi (3).
# Tabanlar Kaynak/Dunya/Yerlesim.json "evSetleri"nden. Her tip 2-3 renk sürümü (UV'si başka hücreye
# kaydırılmış ayrı mesh; MODEL_STANDARDI bölüm 7). Görünüş KARARLAR "İnsan Adası": basık, 1-2 katlı,
# kiremit çatı, taş ve sıva, Ege-Akdeniz; ada kimliği kiremit-krem-mavi.
#
# Arka planda:
#   blender -b --factory-startup -P VillamarEvleri.py -- <cikti_kok> [tip_filtresi]

import sys, os
KOK = r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game"
exec(open(os.path.join(KOK, "Kaynak", "Blender", "YapiKiti.py"), encoding="utf-8").read())
exec(open(os.path.join(KOK, "Kaynak", "Blender", "EvKiti.py"), encoding="utf-8").read())

TARIH = "2026-12-11"

# ---------------------------------------------------------------- Renk sürümleri
def renk(duvar, kepenk, kapi, cicek="D12.2", cati="D8.3"):
    return {"duvar": duvar, "cati": cati, "cerceve": "D7.5", "kepenk": kepenk, "kapi": kapi,
            "taban": "D6.3", "silme": "D7.4", "cicek": cicek, "ahsap": "D3.2"}

R = {
    "Beyaz":     renk("D7.1", "D9.2", "D9.1"),
    "Krem":      renk("D7.3", "D9.7", "D3.2", "D12.8"),
    "Seftali":   renk("D10.1", "D9.2", "D9.1", "D12.2"),
    "AcikSari":  renk("D10.13", "D9.3", "D3.3", "D12.2"),
    "AcikMavi":  renk("D10.3", "D7.5", "D9.1", "D12.8", "D8.2"),
    "Pembe":     renk("D10.2", "D9.7", "D3.2", "D12.5"),
    "Terrakota": renk("D10.12", "D9.8", "D9.1", "D12.0", "D8.4"),
    "EskiSari":  renk("D7.12", "D9.2", "D3.1", "D12.2", "D8.2"),
    "Nane":      renk("D10.4", "D7.5", "D3.2", "D12.3"),
    "Hardal":    renk("D10.0", "D9.2", "D9.1", "D12.8", "D8.4"),
}

B_ = Blok

# ---------------------------------------------------------------- V · Villa
def v_tipleri():
    T = {}
    # 1 · 14×11 iki katlı kutu, balkon, baca
    W, D = 14, 11
    T["VillaEv01"] = (dict(bloklar=[B_(-7, -5.5, 7, 5.5, 2, ana=True)], kapi=-2.5,
                           ekler=dict(balkon=(2.5, 1, 3.0), baca=(4.5, -2), kapi_saksi=(-1, 1))),
                      ["Beyaz", "Seftali", "AcikSari"])
    # 2 · 12×9 tek katlı, önünde pergola
    T["VillaEv02"] = (dict(bloklar=[B_(-6, -4.5, 6, 2.2, 1, ana=True)], kapi=-2,
                           ekler=dict(pergola=(-0.5, 2.2, 5.5, 4.5), baca=(-3.5, -1.5))),
                      ["Beyaz", "Krem", "Pembe"])
    # 3 · 15×11 L: iki katlı ana + tek katlı kanat
    T["VillaEv03"] = (dict(bloklar=[B_(-7.5, -5.5, 1.8, 5.5, 2, ana=True),
                                     B_(1.8, -5.5, 7.5, 1.5, 1, cati="bes", yon="y")], kapi=-3,
                           ekler=dict(pergola=(1.8, 1.5, 7.5, 5.5), baca=(-6, -3), kapi_saksi=(1,))),
                      ["Krem", "AcikMavi", "Beyaz"])
    # 4 · 13×10 ikiz: iki katlı sol, geride tek katlı sağ (beşik çatılar)
    T["VillaEv04"] = (dict(bloklar=[B_(-6.5, -5, 0, 5, 2, cati="bes", yon="y", ana=True),
                                     B_(0, -5, 6.5, 3.5, 1, cati="bes", yon="x")], kapi=-3.2,
                           ekler=dict(balkon=(-3.2, 1, 2.6), kapi_saksi=(1,))),
                      ["Beyaz", "Terrakota", "Nane"])
    # 5 · 16×12 T: iki katlı ön + arkada tek katlı kanat
    T["VillaEv05"] = (dict(bloklar=[B_(-8, -1.5, 8, 6, 2, ana=True),
                                     B_(-3.5, -6, 3.5, -1.5, 1, cati="bes", yon="y")], kapi=0,
                           ekler=dict(balkon=(-4.5, 1, 3.0), baca=(5.5, 2), kapi_saksi=(-1, 1))),
                      ["Beyaz", "Seftali", "Hardal"])
    # 6 · 12,5×10 kuleli: tek katlı gövde + köşede iki katlı kule (piramit çatı)
    T["VillaEv06"] = (dict(bloklar=[B_(-6.25, -5, 2.5, 5, 1, ana=True),
                                     B_(2.5, -1.5, 6.25, 2.5, 2, cati="piramit", egim=0.35)], kapi=-2,
                           ekler=dict(baca=(-4.5, -2.5), kapi_saksi=(-1, 1))),
                      ["Krem", "Beyaz", "AcikSari"])
    # 7 · 14,5×10,5 iki katlı beşik çatı, dış merdiven ve balkon
    T["VillaEv07"] = (dict(bloklar=[B_(-6.25, -5.25, 7.25, 5.25, 2, cati="bes", yon="x", ana=True)], kapi=0,
                           ekler=dict(merdiven=True, balkon=(3.5, 1, 2.8), kapi_saksi=(1,))),
                      ["Beyaz", "AcikMavi", "Pembe"])
    # 8 · 13,5×11,5 ters L (kanat solda) + pergola
    T["VillaEv08"] = (dict(bloklar=[B_(-1.5, -5.75, 6.75, 5.75, 2, ana=True),
                                     B_(-6.75, -5.75, -1.5, 1.5, 1, cati="bes", yon="y")], kapi=2.5,
                           ekler=dict(pergola=(-6.75, 1.5, -1.5, 5.75), baca=(5, -3.5), balkon=(4.2, 1, 2.6))),
                      ["Seftali", "Beyaz", "Krem"])
    # 9 · 15,5×10 ters ikiz: tek katlı sol geride, iki katlı sağ
    T["VillaEv09"] = (dict(bloklar=[B_(0, -5, 7.75, 5, 2, cati="kirma", ana=True),
                                     B_(-7.75, -5, 0, 3, 1, cati="kirma")], kapi=3.5,
                           ekler=dict(baca=(6, -2.5), kapi_saksi=(-1,))),
                      ["Beyaz", "Hardal", "Nane"])
    # 10 · 12×11 bungalov: tek katlı ön + tek katlı arka kanat, pergola
    T["VillaEv10"] = (dict(bloklar=[B_(-6, -1, 6, 3.5, 1, ana=True),
                                     B_(-6, -5.5, 0.5, -1, 1, cati="bes", yon="y")], kapi=1.5,
                           ekler=dict(pergola=(0.5, -5.5, 6, -1), baca=(-4, 1), kapi_saksi=(-1, 1))),
                      ["Beyaz", "Krem", "AcikMavi"])
    # 11 · 16×11 uzun L: iki katlı ana (merdivenli) + tek katlı kanat
    T["VillaEv11"] = (dict(bloklar=[B_(-7, -5.5, 3, 5.5, 2, cati="bes", yon="x", ana=True),
                                     B_(3, -5.5, 8, 2.5, 1, cati="kirma")], kapi=-1.5,
                           ekler=dict(merdiven=True, baca=(1.5, -3))),
                      ["Krem", "Terrakota", "Beyaz"])
    # 12 · 13×9,5 kuleli ters: kule solda
    T["VillaEv12"] = (dict(bloklar=[B_(-2.5, -4.75, 6.5, 4.75, 1, ana=True),
                                     B_(-6.5, -1.5, -2.5, 2.5, 2, cati="piramit", egim=0.35)], kapi=2,
                           ekler=dict(kapi_saksi=(-1, 1), baca=(4.5, -2))),
                      ["Beyaz", "Pembe", "AcikSari"])
    return T


# ---------------------------------------------------------------- E · Sıra ev (Old Town)
def e_tipleri():
    T = {}
    T["SiraEv01"] = (dict(bloklar=[B_(-4, -5, 4, 5, 2, cati="bes", yon="y", egim=0.3, ana=True)], kapi=-1.8,
                          ekler=dict(balkon=(1.2, 1, 2.6), kapi_saksi=(1,))),
                     ["EskiSari", "Beyaz", "Terrakota"])
    T["SiraEv02"] = (dict(bloklar=[B_(-4.5, -5.5, 4.5, 5.5, 3, cati="kirma", ana=True)], kapi=0,
                          ekler=dict(balkon=(0, 1, 3.4), baca=(2.5, -3))),
                     ["Krem", "EskiSari", "Seftali"])
    T["SiraEv03"] = (dict(bloklar=[B_(-3.75, -5, 3.75, 5, 2, cati="bes", yon="x", ana=True)], kapi=1.5,
                          ekler=dict(baca=(-2, -2.5), kapi_saksi=(-1,))),
                     ["Terrakota", "Beyaz", "AcikSari"])
    T["SiraEv04"] = (dict(bloklar=[B_(-5, -5.5, 5, 5.5, 2, cati="kirma", ana=True)], kapi=0, kemerli_kapi=True,
                          ekler=dict(balkon=(-2.8, 1, 2.6), kapi_saksi=(-1, 1))),
                     ["Beyaz", "EskiSari", "Krem"])
    return T


# ---------------------------------------------------------------- S · Dükkânlı ev (Market Street)
TENTE = {"Kirmizi": ["D13.0", "D13.7"], "Mavi": ["D13.5", "D13.7"], "Yesil": ["D13.3", "D13.7"],
         "Turuncu": ["D13.1", "D13.7"]}

def s_tipleri():
    T = {}
    T["DukkanliEv01"] = (dict(bloklar=[B_(-5, -6, 5, 6, 2, cati="kirma", ana=True)], kapi=0,
                              ekler=dict(dukkan=dict(vitrin=[-2.8, 2.8], tente=(9.0, TENTE["Kirmizi"])),
                                         balkon=(0, 1, 3.0))),
                         ["Krem", "Beyaz"])
    T["DukkanliEv02"] = (dict(bloklar=[B_(-4.5, -6, 4.5, 6, 2, cati="bes", yon="y", egim=0.28, ana=True)], kapi=-2.6,
                              ekler=dict(dukkan=dict(vitrin=[1.2], tente=(8.0, TENTE["Mavi"])), baca=(2, -3))),
                         ["EskiSari", "Seftali"])
    T["DukkanliEv03"] = (dict(bloklar=[B_(-5.5, -6, 5.5, 6, 2, cati="kirma", ana=True)], kapi=0,
                              ekler=dict(dukkan=dict(vitrin=[-3.1, 3.1], tente=(10.0, TENTE["Yesil"])),
                                         balkon=(0, 1, 3.4), baca=(-3.5, -3))),
                         ["Beyaz", "Terrakota"])
    return T


# ---------------------------------------------------------------- B · Balıkçı evi (liman)
def b_tipleri():
    T = {}
    T["BalikciEvi01"] = (dict(bloklar=[B_(-4.5, -5, 1.5, 5, 1, cati="bes", yon="y", ana=True),
                                        B_(1.5, -5, 4.5, 1, 1, cati="bes", yon="x", egim=0.18)], kapi=-1.5,
                              ekler=dict(baca=(-3, -2), kapi_saksi=(1,))),
                         ["Beyaz", "AcikMavi"])
    T["BalikciEvi02"] = (dict(bloklar=[B_(-5, -4.5, 5, 1.8, 1, cati="bes", yon="x", ana=True)], kapi=-2,
                              ekler=dict(pergola=(-1, 1.8, 5, 4.5))),
                         ["Beyaz", "Nane"])
    T["BalikciEvi03"] = (dict(bloklar=[B_(-4.25, -4.75, 4.25, 4.75, 1, cati="kirma", ana=True)], kapi=0,
                              ekler=dict(baca=(2.5, -2), kapi_saksi=(-1, 1))),
                         ["AcikMavi", "Beyaz"])
    return T


# ---------------------------------------------------------------- Üret
def uret_hepsi(cikti_kok, filtre=""):
    tipler = {}
    for f in (v_tipleri, e_tipleri, s_tipleri, b_tipleri):
        tipler.update(f())
    sonuc = []
    for tip, (tanim, renkler) in tipler.items():
        if filtre and not tip.startswith(filtre):
            continue
        for rn in renkler:
            ad = f"{tip}_{rn}"
            m = Model(ad, palet="dunya")
            ev_kur(m, tanim, R[rn])
            ob = m.bitir(os.path.join(cikti_kok, tip), TARIH)
            sonuc.append(ad)
    print("BITTI", len(sonuc))


if __name__ == "__main__":
    arg = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    uret_hepsi(arg[0] if arg else r"C:\Users\SafaMaras\Documents\Others\Storky-Others\Varliklar",
               arg[1] if len(arg) > 1 else "")
