# Storky · Kuş kadrosu (leylek olmayan kuşlar)
#
# Blender'da arka planda, Kaynak/Blender klasöründen:
#   blender -b --factory-startup --python KusKadro.py -- <çıktı klasörü> <Ad,Ad ya da *>
# Her kuş bir sözlüktür: gövde tipi, biçim farkları (KusUret.Sekil), gaga, göz, renkler, boya sınırları, ekler (KusParca).
# olcek: Unity'de kök ölçeği (gövdenin bütün kuşları aynı klipleri kullansın diye boy farkı böyle verilir).

import json, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import InsanUret as U
import InsanParca as P
import KusUret as K
import KusParca as Q

# ---------------------------------------------------------------- Renkler (Palet_Karakter: satır, sütun)
KIRMIZI, TURUNCU, SARI, YESIL, MAVI, LACIVERT, SIYAH, BEYAZ = (9, 0), (9, 1), (9, 2), (9, 3), (9, 6), (9, 7), (9, 14), (9, 15)
KAHVE, KOYU_KAHVE, KREM = (9, 11), (8, 2), (12, 1)
HASIR = (11, 7)

ORDEK = dict(boyun=(0, -.030), boyunKalin=1.08, bas=.95, uzun=1.35, en=1.04, gogus=.010)

KADRO = {
    # ------------------------------------------------ Küçük kuşlar
    "Pip01": dict(govde="Kucuk", gaga="serce", renk=dict(sirt=KAHVE, karin=KREM, kapak=(12, 3), kanat=(8, 3), ucTuy=KOYU_KAHVE, kuyruk=KOYU_KAHVE, gaga=(10, 14), bacak=(14, 1)),
        sinir=[(0, 96), (4, 78), (8, 74), (10.5, 100), (12, 92)], boya=[(11.7, 99, 0, 9, "sirt")], parca=[(Q.sapka, dict(tur=P.kep, renk=KIRMIZI, egim=2))]),
    "PipKuzen01": dict(govde="Kucuk", gaga="serce", bicim=dict(karin=1.06, en=1.06), renk=dict(sirt=(13, 3), karin=(13, 1), kapak=(13, 2), kanat=(13, 4), ucTuy=(13, 5), kuyruk=(13, 5), gaga=(14, 1), bacak=(14, 1)),
        sinir=[(0, 96), (4, 78), (8, 74), (10.5, 100), (12, 92)], boya=[(11.7, 99, 0, 9, "sirt")], parca=[(Q.sapka, dict(tur=P.kep, renk=SARI, siper=SIYAH, egim=8, yana=8))]),
    "Serce01": dict(govde="Kucuk", gaga="serce", bicim=dict(bas=.97, boyun=(0, .008)), renk=dict(sirt=(12, 5), karin=(13, 14), kapak=(12, 5), kanat=(12, 5), ucTuy=(12, 13), kuyruk=(12, 13), gaga=(1, 2), bacak=(12, 15), tepe=(13, 2), yanak=(13, 1), onluk=(1, 2), cizgi=(13, 0)),
        kanat=dict(renkler=["kanat", "kanat", "cizgi", "kanat"]), sinir=[(0, 96), (4, 80), (8, 78), (10.5, 104), (12, 104)],
        boya=[(10.4, 12.2, 0, 5, "yanak"), (8.4, 11.6, 0, 2, "onluk"), (12.9, 99, 0, 9, "tepe")], parca=[(Q.atki, dict(renk=MAVI, koyu=LACIVERT))]),
    "Calikusu01": dict(govde="Kucuk", gaga="ince", bicim=dict(en=1.08, karin=1.08, boyun=(0, -.016), boyunKalin=1.08), renk=dict(sirt=(12, 12), karin=(12, 0), kapak=(12, 3), kanat=(12, 5), ucTuy=(12, 4), kuyruk=(12, 4), gaga=(12, 13), bacak=(12, 2), kas=(12, 0), cizgi=(12, 11)),
        kanat=dict(renkler=["kanat", "kanat", "kanat", "cizgi", "kanat", "cizgi", "kanat"]), sinir=[(0, 90), (4, 84), (8, 82), (12, 86)], boya=[(11.7, 99, 0, 9, "sirt"), (12.7, 13.3, 2, 7, "kas")],
        kuyruk=dict(kalk=66, boy=.085, en=.040, adet=3, aci=14), parca=[(Q.atki, dict(renk=YESIL, koyu=(13, 7)))]),
    "Yalicapkini01": dict(govde="Kucuk", gaga="yalicapkini", bicim=dict(bas=1.14, boyun=(0, -.012), boyunKalin=1.15), renk=dict(sirt=(13, 11), karin=(12, 7), kapak=(13, 11), kanat=(9, 6), ucTuy=(9, 7), kuyruk=(9, 6), gaga=(1, 2), gagaAlt=(14, 2), bacak=(14, 7), beyaz=(13, 0), benek=(13, 12)),
        kanat=dict(renkler=["kanat", "benek", "kanat", "benek", "kanat"]), sinir=[(0, 100), (4, 88), (8, 84), (10.5, 92), (12, 96)],
        boya=[(9.4, 11.3, 0, 3, "beyaz"), (9.4, 11.6, 5, 7, "beyaz"), (12.6, 99, 0, 9, "sirt")], kuyruk=dict(boy=.075, en=.040), parca=[(Q.ense_tepesi, dict(renk="sirt", boy=.62))]),
    "Kizilgerdan01": dict(govde="Kucuk", gaga="ince", bicim=dict(en=1.03, karin=1.03), renk=dict(sirt=(14, 10), karin=(0, 9), kapak=(14, 13), kanat=(12, 4), ucTuy=(12, 13), kuyruk=(12, 4), gaga=(1, 2), bacak=(12, 5), turuncu=(14, 13)),
        sinir=[(0, 92), (4, 86), (8, 84), (12, 92)], boya=[(5.0, 12.9, 0, 5, "turuncu"), (12.9, 99, 0, 9, "sirt")]),
    # ------------------------------------------------ Orta boy kuşlar
    "Guvercin01": dict(govde="Orta", gaga="guvercin", renk=dict(sirt=(13, 10), karin=(13, 10), kapak=(13, 2), kanat=(13, 3), ucTuy=(13, 4), kuyruk=(13, 4), gaga=(13, 4), bacak=(12, 6), halka=(13, 8), cizgi=(13, 5)), kanat=dict(renkler=["kanat"] * 4 + ["cizgi", "kanat", "cizgi"]),
        boya=[(7.5, 8.2, 0, 9, "halka")], parca=[(Q.sapka, dict(tur=P.hasir, renk=HASIR, kurdele=(12, 3), kenar=1.55, egim=0))]),
    "Kuzgun01": dict(govde="Orta", olcek=1.05, gaga="kuzgun", bicim=dict(boyun=(.008, .015), en=.96), renk=dict(sirt=(1, 2), karin=(1, 2), kapak=(1, 4), kanat=(13, 6), ucTuy=(1, 0), kuyruk=(1, 0), gaga=(1, 1), bacak=(1, 3)),
        kuyruk=dict(boy=.17, en=.056), parca=[(Q.gozluk, dict(renk=(11, 12)))]),
    "Baykus01": dict(govde="Orta", olcek=.92, gaga="baykus", bicim=dict(boyun=(0, -.066), boyunKalin=1.42, bas=1.24, basEn=1.10, en=1.02), goz=dict(yan=27, dikey=3, r=.37, bebek=.50, bakis=.25, kapak=22, gomme=.10),
        renk=dict(sirt=(12, 3), karin=(12, 1), kapak=(12, 3), kanat=(12, 4), ucTuy=(12, 13), kuyruk=(12, 4), gaga=(14, 0), bacak=(14, 0), cizgi=(12, 2)), kanat=dict(renkler=["kanat", "kanat", "cizgi", "kanat", "cizgi", "kanat"]),
        sinir=[(0, 100), (4, 86), (8, 76)], boya=[(8.4, 99, 0, 9, "sirt")], kuyruk=dict(boy=.09, en=.05), parca=[(Q.yuz_halkasi, dict(renk=(12, 0), kenar=(12, 2))), Q.kulak_tuyu, (Q.sapka, dict(tur=P.bere, renk=YESIL, manset=(13, 7), egim=-2, olcek=.96, yukari=.012))]),
    "Horoz01": dict(govde="Orta", olcek=1.10, gaga="horoz", bicim=dict(boyun=(0, .035), gogus=.012, bas=.94), renk=dict(sirt=(12, 6), karin=(12, 5), kapak=(14, 8), kanat=(12, 5), ucTuy=(13, 7), kuyruk=(13, 7), gaga=(14, 0), bacak=(14, 0), yuz=(14, 7), cizgi=(11, 12)),
        kanat=dict(renkler=["kanat", "kanat", "cizgi", "kanat"]), boya=[(9.6, 99, 0, 9, (11, 12)), (10.7, 13.0, 0, 5, "yuz")], kuyruk=None,
        parca=[Q.yele, Q.orak_kuyruk, (Q.sapka, dict(tur=P.hasir, renk=HASIR, kurdele=YESIL, kenar=1.62, egim=-4, geri=.004)), (Q.ibik, dict(z=.050, boy=.85))]),
    "Ibibik01": dict(govde="Orta", olcek=.94, gaga="ibibik", bicim=dict(boyunKalin=.92, bas=.92, en=.94), renk=dict(sirt=(12, 15), karin=(12, 8), kapak=(12, 7), kanat=(1, 1), ucTuy=(1, 1), kuyruk=(1, 1), gaga=(14, 3), bacak=(14, 4), beyaz=(13, 0)),
        kanat=dict(renkler=["sirt", "kanat", "beyaz", "kanat", "beyaz", "kanat", "beyaz"]), kuyruk=dict(uc="beyaz", boy=.13), parca=[(Q.tepelik, dict(renk=(12, 7), uc=(1, 1)))]),
    # ------------------------------------------------ Su kuşları
    "Marti01": dict(govde="Su", gaga="marti", renk=dict(sirt=(13, 0), karin=(13, 0), kapak=(13, 1), kanat=(13, 2), ucTuy=(13, 5), kuyruk=(13, 0), gaga=(14, 0), bacak=(14, 0)),
        parca=[(Q.sapka, dict(tur=P.kasket, renk=LACIVERT, siper=SIYAH, egim=2))]),
    "Marti02": dict(govde="Su", olcek=.94, gaga="marti", gagaBoy=.9, bicim=dict(en=1.06, karin=1.05, boyun=(0, -.02)), renk=dict(sirt=(13, 0), karin=(13, 0), kapak=(10, 9), kanat=(10, 6), ucTuy=(13, 3), kuyruk=(13, 0), gaga=(14, 13), bacak=(14, 5)),
        parca=[Q.kayik_sapka, (Q.papyon, dict(renk=(14, 15), orta=(9, 15)))]),
    "Kaz01": dict(govde="Su", olcek=.90, gaga="kaz", bicim=dict(boyun=(.012, .150), boyunKalin=.98, uzun=1.35, en=1.05, bas=.96), renk=dict(sirt=(13, 0), karin=(13, 0), kapak=(13, 1), kanat=(13, 1), ucTuy=(13, 2), kuyruk=(13, 0), gaga=(14, 13), bacak=(14, 13)),
        kuyruk=dict(kalk=8, boy=.09), parca=[(Q.gozluk, dict(renk=(9, 11)))]),
    "Ordek01": dict(govde="Su", olcek=.90, gaga="ordek", bicim=ORDEK, renk=dict(sirt=(12, 3), karin=(12, 1), kapak=(12, 2), kanat=(12, 3), ucTuy=(12, 4), kuyruk=(12, 4), gaga=(14, 2), bacak=(14, 2), ayna=(13, 11), cizgi=(12, 2)), kanat=dict(renkler=["kanat", "cizgi", "kanat", "cizgi", "ayna", "kanat"]),
        sinir=[(0, 88), (4, 80), (8, 80), (12, 84)], boya=[(11.7, 99, 0, 9, "sirt")], kuyruk=dict(kalk=14, boy=.075, en=.055), parca=[(Q.ortu, dict(renk=(9, 0), kenar=(10, 0)))]),
    "Ordek02": dict(govde="Su", olcek=.93, gaga="ordek", bicim=ORDEK, renk=dict(sirt=(13, 14), karin=(13, 1), kapak=(13, 8), kanat=(14, 4), ucTuy=(12, 4), kuyruk=(13, 0), gaga=(14, 0), bacak=(14, 13), bas=(13, 7), halka=(13, 0), gogus=(12, 5), ayna=(9, 6)), kanat=dict(renkler=["kanat", "kanat", "kanat", "kanat", "ayna", "kanat"]),
        boya=[(5.4, 8.2, 0, 9, "gogus"), (8.2, 8.9, 0, 9, "halka"), (8.9, 99, 0, 9, "bas")], kuyruk=dict(kalk=10, boy=.075, en=.055), parca=[Q.kivrik_kuyruk, (Q.sapka, dict(tur=P.hasir, renk=HASIR, kurdele=KIRMIZI, kenar=1.7, egim=0))]),
    "Ordek03": dict(govde="Su", olcek=.86, gaga="ordek", bicim=dict(ORDEK, boyun=(0, -.045), en=1.08), renk=dict(sirt=(12, 2), karin=(12, 0), kapak=(12, 14), kanat=(12, 11), ucTuy=(12, 3), kuyruk=(12, 11), gaga=(14, 12), bacak=(14, 12), cizgi=(12, 14)), kanat=dict(renkler=["kanat", "kanat", "cizgi", "kanat"]),
        sinir=[(0, 88), (4, 74), (8, 70), (12, 84)], boya=[(11.7, 99, 0, 9, "sirt")], kuyruk=dict(kalk=16, boy=.075, en=.055), parca=[(Q.sapka, dict(tur=P.bere, renk=SARI, manset=(12, 7), ponpon=BEYAZ, egim=-2))]),
    "Karabatak01": dict(govde="Su", gaga="karabatak", bicim=dict(boyun=(.015, .070), boyunKalin=.95, en=.95, uzun=1.15), renk=dict(sirt=(13, 5), karin=(13, 5), kapak=(1, 4), kanat=(1, 3), ucTuy=(1, 0), kuyruk=(1, 0), gaga=(14, 9), bacak=(1, 3), bogaz=(14, 0)),
        boya=[(10.2, 11.7, 0, 3, "bogaz")], kuyruk=dict(boy=.17, kalk=-24, en=.052), parca=[(Q.sapka, dict(tur=P.bere, renk=KIRMIZI, manset=BEYAZ, ponpon=BEYAZ, egim=-2))]),
    # ------------------------------------------------ Gökyüzü
    "Marti03": dict(govde="Su", ucar=True, gaga="marti", kanat=dict(acik="marti", siyahBas=9, arkaKenar=(13, 0)), renk=dict(sirt=(13, 0), karin=(13, 0), kapak=(13, 1), kanat=(13, 4), kanatAlt=(13, 1), ucTuy=(13, 5), kuyruk=(13, 0), gaga=(14, 0), bacak=(14, 0))),
    "Marti04": dict(govde="Su", olcek=.92, ucar=True, gaga="marti", kanat=dict(acik="marti", siyahBas=9), renk=dict(sirt=(12, 1), karin=(12, 0), kapak=(12, 2), kanat=(12, 3), kanatAlt=(12, 1), ucTuy=(12, 4), kuyruk=(12, 3), gaga=(14, 3), bacak=(14, 5)),
        sinir=[(0, 86)]),
    "Kirlangic01": dict(govde="Kucuk", olcek=.9, ucar=True, gaga="kirlangic", bicim=dict(bas=.94, boyun=(0, -.030), boyunKalin=1.15, en=.90, uzun=1.15), kanat=dict(acik="kirlangic"), renk=dict(sirt=(13, 6), karin=(0, 9), kapak=(13, 6), kanat=(9, 7), kanatAlt=(13, 4), ucTuy=(1, 1), kuyruk=(9, 7), gaga=(1, 1), bacak=(1, 3), yuz=(12, 6)),
        sinir=[(0, 88), (12, 92)], boya=[(9.3, 12.2, 0, 4, "yuz"), (12.2, 99, 0, 9, "sirt")], kuyruk=dict(boy=.09, en=.036, adet=3), parca=[Q.catal_kuyruk]),
    "Serce02": dict(govde="Kucuk", ucar=True, gaga="serce", kanat=dict(acik="serce"), renk=dict(sirt=(8, 3), karin=(12, 0), kapak=(12, 3), kanat=(12, 5), kanatAlt=(12, 1), ucTuy=KOYU_KAHVE, kuyruk=KOYU_KAHVE, gaga=(10, 14), bacak=(14, 1)),
        sinir=[(0, 96), (4, 78), (8, 74), (10.5, 100), (12, 92)], boya=[(11.7, 99, 0, 9, "sirt")]),
}

# ---------------------------------------------------------------- Denetim ve yazım
def denetle():
    """Birbirine çok benzeyen kuşları bulur: en az üç özellikleri ayrı olmalı."""
    def imza(k):
        r = k["renk"]
        return dict(govde=k["govde"], gaga=k["gaga"], sirt=r["sirt"], karin=r["karin"], kanat=r["kanat"], kapak=r["kapak"], bacak=r["bacak"], ucar=k.get("ucar"),
                    parca=tuple(sorted((p[0].__name__ + str(p[1].get("renk", ""))) if isinstance(p, tuple) else p.__name__ for p in k.get("parca", []))))
    I = {a: imza(k) for a, k in KADRO.items()}
    adlar = list(I)
    kotu = [(a, b) for i, a in enumerate(adlar) for b in adlar[i + 1:] if sum(I[a][x] != I[b][x] for x in I[a]) < 3]
    print("DENETIM", len(adlar), "kuş; birbirine çok benzeyen çift:", kotu or "yok")
    return not kotu


def tablo_yaz(klasor):
    """Unity'deki KoyluKurucu'nun okuduğu tablo: gövde, yürüyüş klibinin hızı, kök ölçeği."""
    import KusHareketleri as H
    import KusKalabalik
    liste = [dict(ad=a, govde=k["govde"], klipHizi=round(H.klip_hizi(k["govde"]), 4), olcek=k.get("olcek", 1.0), ucar=bool(k.get("ucar"))) for a, k in {**KADRO, **KusKalabalik.kur()}.items()]
    with open(os.path.join(klasor, "KusGovdeleri.json"), "w", encoding="utf-8", newline="\n") as f:
        f.write('{"kuslar": [\n' + ",\n".join("  " + json.dumps(x) for x in liste) + "\n]}\n")


if __name__ == "__main__" and "--" in sys.argv:
    a = sys.argv[sys.argv.index("--") + 1:]
    denetle()
    tablo_yaz(os.path.abspath(a[0]))
    for ad in (KADRO if a[1] == "*" else a[1].split(",")):
        U.temizle()
        U.fbx_yaz(os.path.join(os.path.abspath(a[0]), ad + ".fbx"), list(K.uret(ad, KADRO[ad])))
