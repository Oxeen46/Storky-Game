"""Storky · Uzak vekil (HLOD): Unity'nin yazdığı bölge OBJ'lerini sadeleştirip Models/Vekil için OBJ üretir (Oturum 41).
Çalıştırma: blender -b --factory-startup -P UzakVekil.py -- [i/n]   (i/n: dosyaları n işe bölüp i. payı yapar)
            blender -b --factory-startup -P UzakVekil.py -- i/n sade   (ağır modellerin orta mesafe hâli)
Girdi: Others/Storky-Others/Vekil/Girdi/<Sahne>.obj, çıktı: Vekil/Cikti/<Sahne>.obj. Çıktı Unity'ye Unity içinden kopyalanır.
Sade: Vekil/SadeGirdi/<Ad>@<mesafe>.obj -> Vekil/SadeCikti/<Ad>.obj (Unity'de Models/Sade).
Palet rengi yüzün malzeme numarasında taşınır; sadeleşme rengi karıştıramaz, çıktı uv'si hep palet hücresinin ortasıdır."""
import bpy, bmesh, glob, os, sys
from mathutils import Vector
KL = r"C:\Users\SafaMaras\Documents\Others\Storky-Others\Vekil"
ORAN, TAVAN, PARCA_PAYI, PALET = 0.45, 30000, 9, 16                         # girdinin en çok bu oranı, bölge başına üçgen tavanı, parça başına en az üçgen

arg = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
pay, toplam = (int(x) for x in arg[0].split("/")) if arg else (0, 1)
SADE = "sade" in arg
GIRDI, CIKTI = (KL + r"\SadeGirdi", KL + r"\SadeCikti") if SADE else (KL + r"\Girdi", KL + r"\Cikti")
os.makedirs(CIKTI, exist_ok=True)
YALNIZ = next((a[3:].split(",") for a in arg if a.startswith("ad=")), None)                 # ad=Sahne1,Sahne2: yalnız değişen bölgeler (Oturum 46)
dosyalar = [f for f in sorted(glob.glob(GIRDI + r"\*.obj"), key=os.path.getsize, reverse=True) if not YALNIZ or os.path.basename(f)[:-4] in YALNIZ][pay::toplam]


def bagli_parcalar(bm):
    gorulen, parcalar = set(), []
    for ilk_yuz in bm.faces:
        if ilk_yuz in gorulen:
            continue
        gorulen.add(ilk_yuz)
        yigin, parca = [ilk_yuz], []
        while yigin:
            f = yigin.pop()
            parca.append(f)
            for e in f.edges:
                for g in e.link_faces:
                    if g not in gorulen:
                        gorulen.add(g)
                        yigin.append(g)
        parcalar.append(parca)
    return parcalar


def en_uzun(parca):
    nokta = [v.co for f in parca for v in f.verts]
    return max(max(c[i] for c in nokta) - min(c[i] for c in nokta) for i in range(3))


def ufak_parcalar(bm):
    """Bölge vekilinde atılacak parçalar (pencere çerçevesi, tutamak, saksı). Parça en az 4 üçgene iner, yok olmaz: bir evdeki 200 ufak
    parça bütün üçgen payını yer ve çatı bozulur. 450 m'de bir piksel yarım metredir; yüzeyi küçük olan atılır, sığmazsa eşik büyür."""
    parcalar = [(sum(f.calc_area() for f in p), p) for p in bagli_parcalar(bm)]
    esik = 1.0
    while esik < 4 and sum(min(len(p), 14) for alan, p in parcalar if alan >= esik) > TAVAN:
        esik *= 1.4
    kalan = sum(1 for alan, p in parcalar if alan >= esik)
    print("  esik", round(esik, 1), "m2, parca", len(parcalar), "->", kalan)
    return [f for alan, p in parcalar if alan < esik for f in p], max(TAVAN, kalan * PARCA_PAYI)


def sade_ayikla(bm, mesafe):
    """Tek modelin orta mesafe hâli: 2,5 pikselden küçük parça atılır; tek yüzlü yaprakların yarısı kalır ve yüzeyi korunacak kadar büyür."""
    piksel = mesafe * 1.1547 / 1080
    atilan, tekler = [], []
    for p in bagli_parcalar(bm):
        if en_uzun(p) < 2.5 * piksel:
            atilan += p
        elif len(p) <= 2:
            tekler.append(p)
    if len(tekler) > 10:
        for i, p in enumerate(tekler):
            if i % 2:
                atilan += p
                continue
            koseler = {v for f in p for v in f.verts}
            orta = sum((v.co for v in koseler), Vector()) / len(koseler)
            for v in koseler:
                v.co = orta + (v.co - orta) * 1.41
    return atilan


def azalt(o, oran):
    m = o.modifiers.new("Sade", 'DECIMATE')
    m.ratio = oran
    m.use_collapse_triangulate = True
    bpy.context.view_layer.objects.active = o
    bpy.ops.object.modifier_apply(modifier=m.name)


def azalt_ayri(o):
    """Ufak parçalar (meyve) ve büyük parçalar (gövde, tepe) ayrı sadeleşir; yoksa önce meyveler yok olur."""
    bm = bmesh.new()
    bm.from_mesh(o.data)
    for p in bagli_parcalar(bm):
        ufak = en_uzun(p) < 0.8
        for f in p:
            f.select = ufak
    for ufak in (True, False):
        yeni = bm.copy()
        bmesh.ops.delete(yeni, geom=[f for f in yeni.faces if f.select != ufak], context='FACES')
        if ufak:
            ek = bpy.data.objects.new("Ufak", o.data.copy())
            bpy.context.collection.objects.link(ek)
        yeni.to_mesh(ek.data if ufak else o.data)
        yeni.free()
    bm.free()
    for x, oran in ((ek, 0.4), (o, 0.5)):
        if len(x.data.polygons) > 8:
            azalt(x, oran)
    bpy.ops.object.select_all(action='DESELECT')
    ek.select_set(True)
    o.select_set(True)
    bpy.context.view_layer.objects.active = o
    bpy.ops.object.join()


def kisalt(yol):
    """Koordinatı santimetreye yuvarlar; dosya yarıya iner."""
    with open(yol, encoding="utf8") as d:
        satirlar = d.read().split("\n")
    for i, s in enumerate(satirlar):
        if s.startswith("v "):
            satirlar[i] = "v " + " ".join(f"{float(x):.2f}" for x in s.split()[1:4])
        elif s.startswith("vt "):
            satirlar[i] = "vt " + " ".join(f"{float(x):.5f}" for x in s.split()[1:3])
    with open(yol, "w", encoding="utf8", newline="\n") as d:
        d.write("\n".join(satirlar))


for yol in dosyalar:
    ad, _, mesafe = os.path.splitext(os.path.basename(yol))[0].partition("@")
    bpy.ops.wm.read_homefile(use_factory_startup=True, use_empty=True)
    # malzeme numarası = palet hücresi
    malzemeler = [bpy.data.materials.new(f"h{i}") for i in range(PALET * PALET)]
    bpy.ops.wm.obj_import(filepath=yol, forward_axis='NEGATIVE_Z', up_axis='Y')
    parcalar = [o for o in bpy.context.selected_objects if o.type == 'MESH']
    bpy.context.view_layer.objects.active = o = parcalar[0]
    bpy.ops.object.join()
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    me = o.data
    me.materials.clear()
    for m in malzemeler:
        me.materials.append(m)

    bm = bmesh.new()
    bm.from_mesh(me)
    uv = bm.loops.layers.uv.active
    for f in bm.faces:
        u = f.loops[0][uv].uv
        f.material_index = min(PALET - 1, int(u.y * PALET)) * PALET + min(PALET - 1, int(u.x * PALET))
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.002)                # OBJ'de her yüzün köşesi ayrı; birleşmeden sadeleşme delik açar
    ilk = len(bm.faces)
    if SADE:
        ufak = sade_ayikla(bm, float(mesafe))
    else:
        ufak, tavan = ufak_parcalar(bm)
    bmesh.ops.delete(bm, geom=ufak, context='FACES')
    kalan = len(bm.faces)
    bm.to_mesh(me)
    bm.free()

    if SADE:
        azalt_ayri(o)
    else:
        azalt(o, min(1.0, ORAN, tavan / kalan))

    bm = bmesh.new()
    bm.from_mesh(me)
    uv = bm.loops.layers.uv.active
    bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.calc_area() < (0.0001 if SADE else 0.01)], context='FACES')   # ekranda iz bırakmayan kırıntı
    for f in bm.faces:
        h = f.material_index
        for l in f.loops:
            l[uv].uv = ((h % PALET + 0.5) / PALET, (h // PALET + 0.5) / PALET)
        f.material_index = 0
    son = len(bm.faces)
    bm.to_mesh(me)
    bm.free()
    me.materials.clear()
    cikti = rf"{CIKTI}\{ad}.obj"
    bpy.ops.wm.obj_export(filepath=cikti, export_selected_objects=True, export_materials=False, export_normals=False,
                          forward_axis='NEGATIVE_Z', up_axis='Y', export_triangulated_mesh=True)
    kisalt(cikti)
    print("VEKIL", ad, ilk, "->", kalan, "->", son, mesafe, [round(x, 1) for x in o.dimensions], os.path.getsize(cikti) // 1024, "KB", flush=True)
