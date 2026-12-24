# Storky · Kalabalık leylekler (Oturum 45): Leylek001… LeylekKadro'daki tüy renkleri ve eşyalar kurala göre karıştırılır.
#
#   blender -b --factory-startup --python LeylekKalabalik.py -- <çıktı klasörü> <Ad,Ad ya da *> [parça/toplam]

import os, random, sys
KLASOR = os.path.dirname(os.path.abspath(__file__))
if KLASOR not in sys.path: sys.path.insert(0, KLASOR)
import LeylekKadro as L

# rol → sayı (sıra önemli; yalnızca sondan artırılır)
SIRA = [("sivil", 12), ("isci", 8), ("ucan", 10), ("sivil", 18), ("isci", 10)]
TUY = [k["tuy"] for k in L.KADRO.values() if "tuy" in k]
CIFT = [("kirmizi", "bordo"), ("sari", "altinK"), ("yesil", "yesilKoyu"), ("mavi", "lacivert"), ("acikMavi", "mavi"), ("beyaz", "beyazGolge"), ("turuncu", "turuncuKoyu"), ("kahve", "deriKoyu"), ("bordo", "siyah")]


def kur():
    cikti, var, no = {}, set(), 0
    for rol, n in SIRA:
        for _ in range(n):
            no += 1
            r = random.Random("storky-leylek-%d" % no)
            while True:
                t = r.randrange(len(TUY)); a, b = r.sample(CIFT, 2)
                atki, kasket, hasir, baret, gozluk = (L.atki, a), (L.kasket, b), (L.hasir_sapka, a[:1]), (L.baret, r.choice([(), ("beyaz", "beyazGolge"), ("mavi", "lacivert"), ("isTuruncu", "turuncuKoyu")])), (L.gozluk, r.choice([("siyah",), ("kahve",), ("bordo",)]))
                e = {"sivil": [[atki], [kasket], [hasir], [gozluk], [hasir, atki], [kasket, gozluk], [atki, gozluk], [(L.papyon, ())], [(L.uzun_sac, ()), atki]],
                     "isci": [[baret], [baret, atki], [baret, gozluk]], "ucan": [[(L.canta, ())], [atki], [kasket, (L.canta, ())], [atki, gozluk], []]}[rol]
                e = r.choice(e)
                i = (t, tuple((f.__name__, c) for f, c in e))
                if i not in var: break
            var.add(i)
            cikti["Leylek%03d" % no] = dict(rol=rol, tuy=TUY[t], esya=[f(*c) if f is L.baret else L.renkli(f, *c) for f, c in e])
    return cikti


if __name__ == "__main__" and "--" in sys.argv:
    a = sys.argv[sys.argv.index("--") + 1:]
    K = kur(); L.KADRO.update(K)
    adlar = list(K) if a[1] == "*" else a[1].split(",")
    if len(a) > 2: i, n = map(int, a[2].split("/")); adlar = adlar[i::n]
    for ad in adlar:
        L.sahneyi_bosalt()
        L.fbx_yaz(os.path.join(os.path.abspath(a[0]), ad + ".fbx"), list(L.karakter_uret(ad)))
        print("LEYLEK", ad, flush=True)
