# Storky · Kalabalık kuşlar (Oturum 45): Kus001… KusKadro'daki türler, tüy renkleri ve giysiler kurala göre karıştırılır.
#
#   blender -b --factory-startup --python KusKalabalik.py -- <çıktı klasörü> <Ad,Ad ya da *> [parça/toplam]
#
# Seçim sabit tohumludur; sayı yalnızca sondan artırılır. KusGovdeleri.json'u KusKadro.tablo_yaz yazar (kalabalık dahil).

import copy, os, random, sys
KLASOR = os.path.dirname(os.path.abspath(__file__))
if KLASOR not in sys.path: sys.path.insert(0, KLASOR)
import InsanUret as U
import InsanParca as P
import KusUret as K
import KusParca as Q
import KusKadro as N

SAYI = 176
TURLER = ["Pip01", "Serce01", "Kizilgerdan01", "Calikusu01", "Yalicapkini01", "Pip01", "Serce01", "Guvercin01", "Guvercin01", "Kuzgun01", "Ibibik01", "Baykus01", "Horoz01", "Marti01", "Kaz01", "Ordek01", "Ordek02", "Ordek03", "Karabatak01"]
# sırt, karın, kapak, kanat, uç tüy, kuyruk
TUY = [((8, 3), (12, 0), (12, 3), (12, 5), (8, 2), (8, 2)), ((13, 3), (13, 1), (13, 2), (13, 4), (13, 5), (13, 5)), ((12, 3), (12, 1), (12, 2), (12, 4), (12, 13), (12, 4)), ((13, 11), (0, 9), (13, 11), (9, 7), (13, 6), (9, 7)),
       ((12, 6), (12, 1), (12, 7), (12, 5), (12, 13), (12, 13)), ((13, 8), (12, 0), (13, 7), (13, 7), (12, 13), (12, 13)), ((12, 12), (12, 0), (12, 3), (12, 5), (12, 4), (12, 4)), ((13, 6), (13, 1), (13, 5), (13, 5), (1, 1), (1, 1)),
       ((12, 2), (13, 0), (12, 14), (12, 11), (12, 3), (12, 11)), ((14, 4), (12, 1), (14, 8), (12, 5), (12, 13), (12, 4)), ((9, 6), (13, 0), (13, 11), (13, 12), (9, 7), (9, 7)), ((12, 7), (12, 0), (12, 6), (12, 5), (1, 1), (1, 1))]
SABIT = {"Marti01", "Kaz01", "Karabatak01", "Kuzgun01", "Horoz01"}     # kendi tüyüyle tanınan türler; yalnız kanadı değişir
BEDEN = {Q.ense_tepesi, Q.yuz_halkasi, Q.kulak_tuyu, Q.tepelik, Q.yele, Q.orak_kuyruk, Q.ibik, Q.kivrik_kuyruk}
RENK = [(9, 0), (9, 1), (9, 2), (9, 3), (9, 6), (9, 7), (9, 10), (9, 11), (9, 15), (13, 7), (10, 9), (13, 12), (14, 1)]


def giysi(r, tur):
    """Şapka, atkı, papyon, gözlük ya da örtü; ibikli ve tepelikliye yalnız boyun eşyası."""
    a, b = r.sample(RENK, 2)
    boyun = [[(Q.atki, dict(renk=a, koyu=b))], [(Q.papyon, dict(renk=a, orta=b))], [(Q.gozluk, dict(renk=r.choice([(9, 11), (9, 14), (11, 12), (9, 0)])))]]
    if tur in ("Ibibik01", "Horoz01"): return r.choice(boyun)
    buyuk = 1.0 if tur != "Baykus01" else .96
    bas = [[(Q.sapka, dict(tur=P.kep, renk=a, siper=b, egim=2, yana=r.choice([0, 6]), olcek=buyuk))], [(Q.sapka, dict(tur=P.kasket, renk=a, siper=b, egim=2, olcek=buyuk))], [(Q.sapka, dict(tur=P.hasir, renk=N.HASIR, kurdele=a, kenar=r.choice([1.5, 1.6, 1.7]), egim=0, olcek=buyuk))],
           [(Q.sapka, dict(tur=P.bere, renk=a, manset=b, ponpon=r.choice([None, (9, 15)]), egim=-2, olcek=buyuk))]]
    if tur.startswith("Ordek") or tur == "Kaz01": bas.append([(Q.ortu, dict(renk=a, kenar=b))])
    z = r.random()
    return r.choice(boyun) if z < .30 else r.choice(bas) if z < .80 else r.choice(bas)[:1] + r.choice(boyun[:2]) if z < .92 else []


def imza(k):
    r = k["renk"]
    return (k["gaga"], r["sirt"], r["karin"], r["kanat"], r["kapak"], tuple(sorted((p[0].__name__ + str(p[1].get("renk", "")) + str(p[1].get("kurdele", ""))) if isinstance(p, tuple) else p.__name__ for p in k.get("parca", []))))


def kur():
    var, cikti = [imza(k) for k in N.KADRO.values()], {}
    for no in range(1, SAYI + 1):
        r = random.Random("storky-kus-%d" % no)
        for deneme in range(900):
            tur = TURLER[(no * 7 + r.randrange(3)) % len(TURLER)] if deneme < 500 else r.choice(TURLER)
            k = copy.copy(N.KADRO[tur]); k["renk"] = dict(k["renk"])
            t = r.choice(TUY)
            if tur in SABIT: k["renk"].update(kanat=r.choice([k["renk"]["kanat"], t[3]]), kapak=r.choice([k["renk"]["kapak"], t[2]]))
            else: k["renk"].update(zip(("sirt", "karin", "kapak", "kanat", "ucTuy", "kuyruk"), t))
            k["olcek"] = round(k.get("olcek", 1.0) * r.uniform(.92, 1.08), 3)
            k["parca"] = [p for p in k.get("parca", []) if (p[0] if isinstance(p, tuple) else p) in BEDEN] + giysi(r, tur)
            k["parca"] = [(Q.ibik, {**p[1], "z": 0.004, "boy": 1.5}) if isinstance(p, tuple) and p[0] is Q.ibik else p for p in k["parca"]]     # şapka yok: ibik başın üstüne oturur (Oturum 46)
            i = imza(k)
            if all(sum(a != b for a, b in zip(i, v)) >= (1 if tur in SABIT else 2) for v in var): break
        else: raise RuntimeError("benzersiz kuş bulunamadı")
        var.append(i); cikti["Kus%03d" % no] = k
    return cikti


if __name__ == "__main__" and "--" in sys.argv:
    a = sys.argv[sys.argv.index("--") + 1:]
    KUSLAR = kur()
    adlar = list(KUSLAR) if a[1] == "*" else a[1].split(",")
    if len(a) > 2: i, n = map(int, a[2].split("/")); adlar = adlar[i::n]
    for ad in adlar:
        U.temizle()
        U.fbx_yaz(os.path.join(os.path.abspath(a[0]), ad + ".fbx"), list(K.uret(ad, KUSLAR[ad])))
        print("KUS", ad, flush=True)
