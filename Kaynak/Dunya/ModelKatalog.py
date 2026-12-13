# Storky model kataloğu: oyunda kullanılacak her modelin dosyası ve gerçek ölçüsü -> ModelKatalog.json
# Çalıştırma: blender -b --factory-startup -P ModelKatalog.py
# Ölçüler Unity eksenindedir: x sağ, y yukarı, z ön (Blender X, Z, Y). "taban" yalnızca yerden 2,2 m'ye kadar olan kısımdır.
# Sürüm seçimi DURUM.md "Modeller" başlığındaki kararlara göredir.

import bpy, glob, json, os, re, sys

KOK = os.path.dirname(os.path.abspath(__file__))
O = os.path.join(os.path.expanduser("~"), "Documents", "Others", "Storky-Others").replace("\\", "/") + "/"
ARSIV = O + "Arsiv/2026-12-07_Boyali_Eski/"

ESKI = """KabakYigini01 KabakYigini02 KarpuzYigini01 KarpuzYigini02 MeyveKasasi01 MeyveKasasi02 Palmiye04 PiknikSepeti01 SebzeSepeti01
Yelkenli01 DenizKabugu02 SamanBalyasi01 SamanBalyasi02 Tuba01 HalatRulosu01 HalatRulosu02 ZeytinKupu02 KaktusSaksisi01 KaktusSaksisi02
Gardirop01 DomatesSaksisi02 IstakozKapani01 IstakozKapani02 Yatak01 KuruAgac01 BatikTekne01 KusBanyosu01""".split()
IKISI = ["KuruAgac01", "BatikTekne01", "KusBanyosu01"]
KULLANILMAZ = """InnerArch01 TheDaisy01 BalikciTekne01 BalikciTekne02 Bisiklet01 Sandik01 DenizKabugu01 ZeytinSepeti01 ZeytinSepeti02
GecisHalkasi01 KonmaHalkasi01 ProjektorKonisi01 BuharHalkasi01 BelediyeBinasi01 CanKulesi01 Gramofon01 CalarSaat01 KemerKaya01 LimanKemeri01
DaisyTeknesi01 AhsapKopru01 TasKopru01 Kartpostal01 Storky Storky_Animasyonlar Baykus01 Ibibik01 InsanCocuk01 InsanErkek01 InsanKadin01
Keci01 Ordek01 OrdekYavrusu01 Serce01 Kaz01 Kedi01 Marti01 Yengec01 MeyveSebzeSeti""".split()

def ad_(f):
    n = re.sub(r"^\d{4}-\d\d-\d\d_|\.fbx$", "", os.path.basename(f))
    return re.sub(r"_(Elle|Boyali|Duzeltilmis)$", "", n)

dosya = {}
for f in sorted(glob.glob(O + "Modeller/Begendim/*.fbx")) + sorted(glob.glob(O + "Modeller/KararAlinmadi/*/*.fbx")) + sorted(glob.glob(O + "YeniVarliklar/*/*.fbx")):
    f = f.replace("\\", "/")
    if "_Iskeletli" in f or "/Arazi/" in f:
        continue
    dosya[ad_(f)] = f
for ad in ESKI:
    eski = next(iter(glob.glob(ARSIV + "*/2026-12-07_%s_Boyali.fbx" % ("Palmiye01" if ad == "Palmiye04" else ad))), "").replace("\\", "/")
    if not os.path.exists(eski):
        print("ESKI YOK", ad); continue
    if ad in IKISI:
        yeni = [f for f in glob.glob(O + "Modeller/*/**/*%s_*.fbx" % ad, recursive=True) if "Begenmedim" not in f]
        if yeni: dosya[ad[:-1] + "2"] = yeni[-1].replace("\\", "/")
    dosya[ad] = eski
for ad in KULLANILMAZ:
    dosya.pop(ad, None)

katalog = {}
for ad, f in sorted(dosya.items()):
    bpy.ops.wm.read_factory_settings(use_empty=True)   # arka planda, canlı oturum değil
    bpy.ops.import_scene.fbx(filepath=f)
    bpy.context.view_layer.update()
    P, ucgen, parca, carp = [], 0, [], False
    for o in bpy.data.objects:
        if o.type != "MESH": continue
        if "Carpisma" in o.name: carp = True; continue
        P += [o.matrix_world @ v.co for v in o.data.vertices]
        ucgen += sum(len(p.vertices) - 2 for p in o.data.polygons)
        parca.append(re.sub(r"\.\d+$", "", o.name))
    if not P: print("BOS", ad); continue
    r = lambda v: round(v, 2)
    kutu = lambda Q: [r(min(p.x for p in Q)), r(min(p.y for p in Q)), r(max(p.x for p in Q)), r(max(p.y for p in Q))]
    alt = [p for p in P if p.z < 2.2] or P
    k = {"dosya": f.replace(O, ""), "kutu": kutu(P), "taban": kutu(alt), "y": [r(min(p.z for p in P)), r(max(p.z for p in P))], "ucgen": ucgen}
    if len(parca) > 1: k["parca"] = parca[:12]
    if carp: k["carpisma"] = True
    katalog[ad] = k
with open(os.path.join(KOK, "ModelKatalog.json"), "w", encoding="utf-8", newline="\n") as h:
    h.write("{\n" + ",\n".join('"%s": %s' % (a, json.dumps(k, ensure_ascii=False)) for a, k in katalog.items()) + "\n}\n")
print("KATALOG", len(katalog))
