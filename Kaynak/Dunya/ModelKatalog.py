# Storky model kataloğu: oyunda kullanılacak her modelin dosyası ve gerçek ölçüsü -> ModelKatalog.json
# Çalıştırma: blender -b --factory-startup -P ModelKatalog.py [-- Ad1,Ad2: yalnız bu modeller yenilenir]
# Ölçüler Unity eksenindedir: x sağ, y yukarı, z ön (Blender X, Z, Y). "taban" yalnızca yerden 2,2 m'ye kadar olan kısımdır.
# Kullanılacak her modelin tek sürümü Others/Storky-Others/Modeller/Begendim/<Ad>.fbx dosyasındadır; kararlar Others/Storky-Others/Modeller/MODEL_TAKIP.md'de.

import bpy, glob, json, os, re, sys

KOK = os.path.dirname(os.path.abspath(__file__))
O = os.path.join(os.path.expanduser("~"), "Documents", "Others", "Storky-Others").replace("\\", "/") + "/"
try:
    ONCEKI = json.load(open(os.path.join(KOK, "ModelKatalog.json"), encoding="utf-8"))   # "kaynak" alanı korunur
except OSError:
    ONCEKI = {}

dosya = {}
for f in sorted(glob.glob(O + "Modeller/Begendim/*.fbx")):
    ad = os.path.splitext(os.path.basename(f))[0]
    if not re.match(r"\d{4}-", ad):   # tarihli olanlar Storky'nin kendisi
        dosya[ad] = f.replace("\\", "/")

SADECE = [a for a in ",".join(sys.argv[sys.argv.index("--") + 1:]).split(",") if a] if "--" in sys.argv else []
katalog = {ad: k for ad, k in ONCEKI.items() if ad in dosya} if SADECE else {}
for ad, f in sorted(dosya.items()):
    if SADECE and ad not in SADECE: continue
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
    k = {"dosya": f.replace(O, ""), "kaynak": ONCEKI.get(ad, {}).get("kaynak", ""), "kutu": kutu(P), "taban": kutu(alt), "y": [r(min(p.z for p in P)), r(max(p.z for p in P))], "ucgen": ucgen}
    if len(parca) > 1: k["parca"] = parca[:12]
    if carp: k["carpisma"] = True
    if ONCEKI.get(ad, {}).get("kullanilmaz"): k["kullanilmaz"] = ONCEKI[ad]["kullanilmaz"]   # dünyaya konmaz; dosya Begendim'de kalır
    katalog[ad] = k
with open(os.path.join(KOK, "ModelKatalog.json"), "w", encoding="utf-8", newline="\n") as h:
    h.write("{\n" + ",\n".join('"%s": %s' % (a, json.dumps(k, ensure_ascii=False)) for a, k in sorted(katalog.items())) + "\n}\n")
print("KATALOG", len(katalog))
