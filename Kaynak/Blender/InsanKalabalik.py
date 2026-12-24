# Storky · Kalabalık insanlar (Oturum 45): Halk001… Kişiler InsanKadro'daki parçalardan kurala göre seçilir.
#
#   blender -b --factory-startup --python InsanKalabalik.py -- <çıktı klasörü> <Ad,Ad ya da *> [parça/toplam]
#
# Seçim sabit tohumludur: aynı sıra her zaman aynı kişileri verir; yeni kişi yalnızca SIRA'nın sonuna eklenir.
# Kimse ötekine ve InsanKadro'daki 35 kişiye benzemez (en az 3 özellik ayrı; seçenek tükenirse 2). Rol, kişinin dünyada ne yapacağını söyler;
# CanliKalabalik.mjs InsanKalabalik.json'dan okur.

import json, os, random, sys
KLASOR = os.path.dirname(os.path.abspath(__file__))
if KLASOR not in sys.path: sys.path.insert(0, KLASOR)
import InsanUret as U
import InsanParca as P
import InsanKadro as N
from InsanKadro import *

# rol → siluetler ve sayı (sıra önemli)
SIRA = [("halk", "kadin", 32), ("halk", "erkek", 28), ("halk", "iri", 10), ("halk", "yasli", 9), ("halk", "nine", 9), ("cocuk", "oglan", 10), ("cocuk", "kiz", 10),
        ("satici", "kadin", 7), ("satici", "erkek", 4), ("satici", "iri", 4), ("ciftci", "kadin", 8), ("ciftci", "erkek", 8), ("ciftci", "yasli", 3),
        ("balikci", "erkek", 4), ("balikci", "iri", 2), ("balikci", "yasli", 2), ("plaj", "kadin", 5), ("plaj", "erkek", 5),
        ("halk", "kadin", 14), ("halk", "erkek", 10), ("plaj", "kadin", 3), ("plaj", "erkek", 3),
        ("halk", "kadin", 22), ("halk", "erkek", 20), ("halk", "iri", 4), ("halk", "yasli", 4), ("halk", "nine", 2), ("cocuk", "oglan", 5), ("cocuk", "kiz", 5),
        ("halk", "kadin", 72), ("halk", "erkek", 68), ("halk", "iri", 26), ("halk", "yasli", 16), ("halk", "nine", 14), ("cocuk", "oglan", 24), ("cocuk", "kiz", 24)]

UST = [KIRMIZI, TURUNCU, SARI, YESIL, TURKUAZ, MAVI, MOR, PEMBE, BORDO, LACIVERT, BEYAZ, KREM, (10, 0), (10, 1), (10, 6), (10, 8), (10, 9), (10, 12), (13, 2), (13, 7), (13, 8), (13, 11), (13, 12), (14, 1), (14, 9), (12, 0)]
ALT = [KOT, ACIK_KOT, KOYU_KOT, BEJ, LACIVERT, KAHVE, GRI, HAKI, (13, 4), (12, 3), (13, 3), (10, 7)]
KABUK = [KAHVE, LACIVERT, (13, 3), HARDAL, (12, 0), BORDO, (13, 7), (10, 9), (13, 2), DERI, HAKI, (10, 1)]
SACLAR = [SAC_SIYAH, SAC_KOYU, SAC_KAHVE, SAC_ACIK, SAC_SARI, SAC_KIZIL, SAC_TURUNCU, SAC_SIYAH, SAC_KOYU, SAC_KAHVE]
AKSAC = [SAC_BEYAZ, SAC_GRI, SAC_KOYUGRI]
GOZLUK = [SIYAH, KAHVE, BORDO, LACIVERT, ALTIN]


def ceket(r, renk):
    if r.random() < .5: return (P.acik_kabuk, dict(renk=renk, alt=.782, acik=((.80, .06), (1.09, .05), (1.29, .75)), uc=.030, dugme=(r.choice([DERI, ALTIN, BEYAZ]), (.89, .97, 1.05))))
    return (P.acik_kabuk, dict(renk=renk, alt=r.choice([.72, .76, .80]), acik=((.72, .26), (1.02, .17), (1.29, .62))))


def ayir(r, havuz, *olmaz):
    return r.choice([h for h in havuz if h not in olmaz])


def erkek_basi(r, sac, sapka=None):
    """Saç ya da şapka, sakal, bıyık, gözlük."""
    p = []
    s = sapka or r.choice(["kisa"] * 5 + ["yatik", "dagink", "kivircik", "yan", "uzun", "kel", "kep", "kasket", "fotr", "bere", "hasir"])
    if s == "kisa": p.append((P.kisa_sac, dict(percem=r.choice(["sol", "dik", "arka", "kabarik"]), hacim=r.choice([.9, 1.0, 1.15]))))
    elif s in ("yatik", "dagink", "kivircik", "yan", "uzun"):
        f = dict(yatik=P.yatik_sac, dagink=P.dagink_sac, kivircik=P.kivircik_sac, yan=P.yan_sac, uzun=P.uzun_sac)[s]
        p.append((f, dict(cevir=r.random() < .5)) if s == "dagink" else f)
    elif s != "kel":
        p.append(P.sapka_alti_sac)
        renk = r.choice([KIRMIZI, LACIVERT, YESIL, KAHVE, GRI, HARDAL, TURKUAZ, BEJ, (13, 7), (12, 3)])
        p.append({"kep": (P.kep, dict(renk=renk, siper=r.choice([renk, SIYAH, BEYAZ]))), "kasket": (P.kasket, dict(renk=renk)), "fotr": (P.fotr, dict(renk=r.choice([KAHVE, (12, 4), GRI, BEJ]), kurdele=r.choice([SIYAH, BORDO, DERI_ACIK]))),
                  "bere": (P.bere, dict(renk=renk, manset=r.choice([renk, BEYAZ]))), "hasir": (P.hasir, dict(kurdele=renk, kenar=r.choice([1.5, 1.62, 1.72])))}[s])
    if r.random() < .30: p.append((P.sakal, dict(boy=r.choice([.012, .022, .040]), keci=r.random() < .3)))
    if r.random() < .45: p.append((P.biyik, dict(tur=r.choice(["ince", "kalin", "kivrik", "firca"]))))
    if r.random() < .22: p.append((P.gozluk, dict(renk=r.choice(GOZLUK), tur=r.choice(["yuvarlak", "kare"]))))
    return p


def kadin_basi(r, sapka=None):
    s = sapka or r.choice(["bob", "bob", "uzun", "uzun", "topuz", "alcak", "kuyruk", "kuyruk", "orgu", "pixie", "kivircik", "ortu", "hasir", "bandana"])
    renk = r.choice([KIRMIZI, SARI, TURKUAZ, PEMBE, MOR, YESIL, BEYAZ])
    p = []
    if s == "bob": p.append((P.bob_sac, dict(boy=r.choice([1.415, 1.440, 1.475]), yarik=r.random() < .5, hacim=r.choice([.8, 1.0, 1.2]))))
    elif s in ("uzun", "pixie", "kivircik"): p.append(dict(uzun=P.uzun_sac, pixie=P.pixie_sac, kivircik=P.kivircik_sac)[s])
    elif s in ("topuz", "alcak", "kuyruk", "orgu"): p.append((P.toplu_sac, dict(tur=s, bant=renk)))
    elif s == "ortu": p.append((P.basortusu, dict(renk=renk, kenar=r.choice([BEYAZ, HARDAL, LACIVERT]))))
    elif s == "hasir": p += [(P.toplu_sac, dict(tur="alcak")), (P.hasir, dict(kurdele=renk, kenar=r.choice([1.62, 1.8, 1.95])))]
    elif s == "kova": p += [(P.bob_sac, dict(boy=1.445, hacim=.6)), (P.kova_sapka, dict(renk=renk, kenar=r.choice([BEYAZ, renk])))]
    elif s == "bandana": p += [(P.toplu_sac, dict(tur="kuyruk", hacim=.7, bant=renk)), (P.bandana, dict(renk=renk))]
    if s != "ortu" and r.random() < .55: p.append((P.kupe, dict(sarkik=r.random() < .5)))
    if r.random() < .18: p.append((P.gozluk, dict(renk=r.choice(GOZLUK), tur=r.choice(["yuvarlak", "kare"]))))
    return p


def sec(r, rol, tip):
    """Bir kişi: siluet, ten, saç, giysi, renk, boy."""
    disi = tip in ("kadin", "nine", "kiz")
    yas = tip in ("yasli", "nine")
    sac = r.choice(AKSAC if yas else SACLAR)
    ust, ten = r.choice(UST), r.randrange(6)
    alt = ayir(r, ALT, ust)
    renk = dict(sac=sac, ust=ust, alt=alt)
    k = dict(ten=ten, renk=renk, boy=round(r.uniform(.96, 1.04), 3), ust=dict(kol=r.choice(["kisa", "siyrik", "uzun"])), alt=pantolon("alt"), parca=[])
    if r.random() < .22: k["ust"]["cizgili"] = ayir(r, [LACIVERT, BEYAZ, KIRMIZI, MAVI, (13, 11)], ust)
    k["ayak"] = dict(tur=r.choice(["ayakkabi", "spor", "bot"]), renk=r.choice([DERI, SIYAH, DERI_KOYU, BEYAZ, (13, 5)]), taban=r.choice([DERI_KOYU, SIYAH, BEYAZ]))
    k["bukum"] = dict(kilo=round(r.uniform(.84, 1.16), 2), uzuv=round(r.uniform(.94, 1.06), 2))
    p = k["parca"]
    temel = dict(kadin=kadin, nine=yasli, kiz=cocuk, oglan=cocuk, yasli=yasli, iri=dict(siluet="iri"), erkek=dict(siluet="erkek"))[tip]
    if disi:
        renk["dudak"] = DUDAK_GUL if tip != "kadin" else r.choice([DUDAK_GUL, DUDAK_KIRMIZI, (7, 2)])
        k["kirpik"] = True
    if tip == "nine": k.update(burun=(.94, .98), kas=(.68, .001, .001), agiz=(.9, 1.3, .004), boy=round(r.uniform(.89, .96), 3))

    # iş kıyafeti
    if rol in ("ciftci", "balikci"):
        k["alt"] = pantolon("alt", ustte=True, paca=.27)
        k["ayak"] = dict(tur="cizme", renk=r.choice([YESIL, DERI, SIYAH, (13, 7), KIRMIZI] if rol == "ciftci" else [SARI, (13, 7), LACIVERT]), taban=SIYAH)
        renk["alt"] = r.choice([KOT, KOYU_KOT, HAKI, KAHVE, (13, 4)] if rol == "ciftci" else [(11, 10), LACIVERT, (13, 7), KOYU_KOT])
        k["ust"]["kol"] = r.choice(["siyrik", "uzun"])
        s = r.choice(["hasir", "hasir", "kova", "bandana"] if disi else ["hasir", "hasir", "kep", "kasket"] if rol == "ciftci" else ["bere", "bere", "kasket", "kep"])
        p += kadin_basi(r, s) if disi else erkek_basi(r, sac, s)
        p.append((P.tulum, {}))
        return N.kisi(temel, **k)
    if rol == "satici":
        k["ust"]["kol"] = "siyrik"
        p += kadin_basi(r, r.choice(["ortu", "bandana", "alcak", "topuz", "hasir"])) if disi else erkek_basi(r, sac, r.choice(["kep", "kasket", "hasir", "kisa"]))
        if r.random() < .6: p.append(P.gomlek_yaka)
        p.append((P.onluk, dict(renk=ayir(r, [YESIL, LACIVERT, BEYAZ, BORDO, KAHVE, TURUNCU], ust), yarim=r.random() < .35, alt=.50)))
        return N.kisi(temel, **k)
    if rol == "plaj":
        k["ust"] = dict(kol="yok"); k["ayak"] = dict(tur=r.choice(["terlik", None]), renk=r.choice([SARI, TURKUAZ, KIRMIZI]), taban=BEYAZ)
        if disi: k["ust"]["etek"] = "diz"; k["alt"] = dict(tur="yok"); renk.pop("alt")
        else: k["alt"] = dict(ustte=True, paca=.50); renk["alt"] = ayir(r, [TURKUAZ, TURUNCU, KIRMIZI, SARI, MAVI], ust)
        p += kadin_basi(r, r.choice(["hasir", "bob", "kuyruk", "kova"])) if disi else erkek_basi(r, sac, r.choice(["hasir", "kisa", "dagink", "kep"]))
        k["parca"] = p = [x for x in p if not (isinstance(x, tuple) and x[0] is P.gozluk)]
        if r.random() < .6: p.append((P.gozluk, dict(renk=r.choice([SIYAH, KIRMIZI, BEYAZ]), cam=(3, 0))))
        return N.kisi(temel, **k)
    if rol == "cocuk":
        k["boy"] = round(r.uniform(.86, 1.06), 3); k["bukum"] = dict(kilo=round(r.uniform(.94, 1.08), 2))
        k["corap"] = (r.choice([BEYAZ, KREM, SARI]), 4); k["ayak"] = dict(tur=r.choice(["spor", "ayakkabi"]), renk=r.choice([KIRMIZI, MAVI, SARI, BEYAZ, YESIL]), taban=r.choice([BEYAZ, DERI_KOYU]))
        k["ust"]["kol"] = r.choice(["kisa", "uzun"])
        if tip == "kiz":
            if r.random() < .6: k["ust"]["etek"] = "diz"; k["alt"] = dict(tur="yok"); renk.pop("alt")
            else: k["alt"] = dict(paca=r.choice([.27, .49]))
            b = r.choice([KIRMIZI, SARI, PEMBE, TURKUAZ])
            s = r.choice(["ikiz", "kuyruk", "puf", "orgu", "bob", "kova"])
            p += [(P.bob_sac, dict(boy=1.440, hacim=.9))] if s == "bob" else [(P.bob_sac, dict(boy=1.445, hacim=.6)), (P.kova_sapka, dict(renk=b))] if s == "kova" else [(P.toplu_sac, dict(tur=s, bant=b, on=1.700))]
        else:
            k["alt"] = dict(paca=r.choice([.47, .50])) if r.random() < .7 else pantolon("alt")
            s = r.choice(["dagink", "kisa", "kivircik", "kep", "bere", "kisa"])
            p += {"dagink": [(P.dagink_sac, dict(cevir=r.random() < .5, on=1.690))], "kisa": [(P.kisa_sac, dict(percem=r.choice(["sol", "dik"])))], "kivircik": [P.kivircik_sac],
                  "kep": [P.sapka_alti_sac, (P.kep, dict(renk=r.choice([KIRMIZI, MAVI, YESIL, TURUNCU])))], "bere": [P.sapka_alti_sac, (P.bere, dict(renk=r.choice([KIRMIZI, SARI, MOR]), ponpon=BEYAZ))]}[s]
        return N.kisi(temel, **k)

    # sokak kıyafeti
    if disi:
        bicim = r.choice(["elbise", "elbise", "pantolon", "pantolon", "etek"]) if tip == "kadin" else r.choice(["elbise", "etek", "etek"])
        boy = "diz" if tip == "kadin" and r.random() < .7 else "uzun"
        k["ayak"] = dict(tur=r.choice(["babet", "ayakkabi", "sandalet"] if tip == "kadin" else ["ayakkabi"]), renk=r.choice([DERI, SIYAH, KIRMIZI, BEYAZ, DERI_ACIK]), taban=DERI_KOYU)
        if bicim == "elbise":
            k["ust"].pop("cizgili", None); k["ust"]["etek"] = boy; k["alt"] = dict(tur="yok"); renk.pop("alt")
            if r.random() < .5: k["ust"]["kusak"] = ayir(r, [BEYAZ, LACIVERT, HARDAL, BORDO, KREM], ust)
        elif bicim == "etek":
            k["alt"] = dict(tur="yok"); renk.pop("alt"); p.append((P.etek, dict(renk=alt, tur=boy)))
        if tip == "nine": k["corap"] = ((12, 14), 3)
        p += kadin_basi(r, None if tip == "kadin" else r.choice(["topuz", "topuz", "bob", "ortu", "alcak"]))
        if bicim != "elbise" or tip == "nine":
            z = r.random()
            if z < .35: p.append(ceket(r, ayir(r, KABUK, ust, alt)))
            elif z < .50 and tip == "nine": p.append((P.sal, dict(renk=ayir(r, [BORDO, MOR, YESIL, HARDAL], ust), kenar=HARDAL)))
        if r.random() < .25: p.append(P.gomlek_yaka)
        elif r.random() < .25: p.append((P.inci, {}))
    else:
        if r.random() < .2: k["alt"] = pantolon("alt", kivrik=ACIK_KOT)
        p += erkek_basi(r, sac, r.choice(["yan", "kisa", "kasket", "fotr", "hasir", "kel"]) if tip == "yasli" else None)
        z = r.random()
        if z < .55: p.append(P.gomlek_yaka)
        elif z < .72: p.append(P.dik_yaka); k["ust"]["kol"] = "uzun"
        if z < .55 and r.random() < .15: p.append((P.kravat, dict(renk=ayir(r, [BORDO, LACIVERT, YESIL], ust)))); k["ust"].pop("cizgili", None)
        if r.random() < .38: p.append(ceket(r, ayir(r, KABUK, ust, alt)))
        elif r.random() < .12: p.append((P.tulum, {})); k["alt"] = pantolon("alt", ustte=True)
    return N.kisi(temel, **k)


def UZUN(k):
    """Yere yakın inen etek: oturunca sandalyeye girer, bu kişiler oturtulmaz."""
    return k["ust"].get("etek") == "uzun" or any(isinstance(p, tuple) and p[0] is P.etek and p[1].get("tur") == "uzun" for p in k["parca"])


def ESYA(ad, rol):
    """Elindeki eşya (KoyluEsya.cs'deki iş adı): balıkçıda olta, çiftçinin yarısında çapa, öbürü eliyle toplar."""
    return "Balikci01" if rol == "balikci" else "Capa" if rol == "ciftci" and int(ad[4:]) % 2 else None


def kur():
    """Bütün kalabalık: ad → (rol, tip, kişi)."""
    def imza(k):
        r = k.get("renk", {})
        return (k.get("siluet"), k.get("ten"), r.get("sac"), r.get("ust"), r.get("alt", k.get("alt", {}).get("tur")), tuple(sorted(p[0].__name__ if isinstance(p, tuple) else p.__name__ for p in k.get("parca", []))))
    var = [imza(k) for k in N.KADRO.values()]
    cikti, no = {}, 0
    for rol, tip, n in SIRA:
        for _ in range(n):
            no += 1
            r = random.Random("storky-%d" % no)
            for deneme in range(1000):
                k = sec(r, rol, tip)
                i = imza(k)
                if all(sum(a != b for a, b in zip(i, v)) >= (3 if deneme < 500 else 2) for v in var): break
            else: raise RuntimeError("benzersiz kişi bulunamadı")
            var.append(i); cikti["Halk%03d" % no] = (rol, tip, k)
    return cikti


if __name__ == "__main__" and "--" in sys.argv:
    a = sys.argv[sys.argv.index("--") + 1:]
    HALK = kur()
    with open(os.path.join(KLASOR, "../Dunya/InsanKalabalik.json"), "w", encoding="utf-8", newline="\n") as f:
        f.write("[\n" + ",\n".join(json.dumps(dict(ad=x, rol=v[0], tip=v[1], **({"uzun": True} if UZUN(v[2]) else {}), **({"esya": e} if (e := ESYA(x, v[0])) else {}))) for x, v in HALK.items()) + "\n]\n")
    adlar = list(HALK) if a[1] == "*" else [x for x in a[1].split(",") if x in HALK]      # "-": yalnız tabloyu yazar
    if len(a) > 2: i, n = map(int, a[2].split("/")); adlar = adlar[i::n]
    for ad in adlar:
        U.temizle()
        U.fbx_yaz(os.path.join(os.path.abspath(a[0]), ad + ".fbx"), list(U.uret(ad, HALK[ad][2], P.giydir)))
        print("HALK", ad, flush=True)
