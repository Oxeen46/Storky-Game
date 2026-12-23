"""Storky · Uzak vekil (HLOD): Unity'nin yazdığı bölge OBJ'lerini sadeleştirip Models/Vekil için OBJ üretir (Oturum 41).
Çalıştırma: blender -b --factory-startup -P UzakVekil.py -- [i/n]   (i/n: dosyaları n işe bölüp i. payı yapar)
Girdi: Others/Storky-Others/Vekil/Girdi/<Sahne>.obj, çıktı: Vekil/Cikti/<Sahne>.obj. Çıktı Unity'ye Unity içinden kopyalanır.
Palet rengi yüzün malzeme numarasında taşınır; sadeleşme rengi karıştıramaz, çıktı uv'si hep palet hücresinin ortasıdır."""
import bpy, bmesh, glob, os, sys
KL = r"C:\Users\SafaMaras\Documents\Others\Storky-Others\Vekil"
ORAN, TAVAN, PARCA_PAYI, PALET = 0.45, 30000, 9, 16                         # girdinin en çok bu oranı, bölge başına üçgen tavanı, parça başına en az üçgen

arg = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
pay, toplam = (int(x) for x in arg[0].split("/")) if arg else (0, 1)
os.makedirs(KL + r"\Cikti", exist_ok=True)
dosyalar = sorted(glob.glob(KL + r"\Girdi\*.obj"), key=os.path.getsize, reverse=True)[pay::toplam]


def ufak_parcalar(bm):
    """Atılacak bağlı parçalar (pencere çerçevesi, tutamak, saksı). Parça en az 4 üçgene iner, yok olmaz: bir evdeki 200 ufak parça
    bütün üçgen payını yer ve çatı bozulur. 450 m'de bir piksel yarım metredir; yüzeyi küçük olan atılır, sığmazsa eşik büyür."""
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
        parcalar.append((sum(f.calc_area() for f in parca), parca))
    esik = 1.0
    while esik < 4 and sum(min(len(p), 14) for alan, p in parcalar if alan >= esik) > TAVAN:
        esik *= 1.4
    kalan = sum(1 for alan, p in parcalar if alan >= esik)
    print("  esik", round(esik, 1), "m2, parca", len(parcalar), "->", kalan)
    return [f for alan, p in parcalar if alan < esik for f in p], max(TAVAN, kalan * PARCA_PAYI)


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
    ad = os.path.splitext(os.path.basename(yol))[0]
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
    ufak, tavan = ufak_parcalar(bm)
    bmesh.ops.delete(bm, geom=ufak, context='FACES')
    kalan = len(bm.faces)
    bm.to_mesh(me)
    bm.free()

    m = o.modifiers.new("Sade", 'DECIMATE')
    m.ratio = min(1.0, ORAN, tavan / kalan)
    m.use_collapse_triangulate = True
    bpy.ops.object.modifier_apply(modifier=m.name)

    bm = bmesh.new()
    bm.from_mesh(me)
    uv = bm.loops.layers.uv.active
    bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.calc_area() < 0.01], context='FACES')   # ekranda iz bırakmayan kırıntı
    for f in bm.faces:
        h = f.material_index
        for l in f.loops:
            l[uv].uv = ((h % PALET + 0.5) / PALET, (h // PALET + 0.5) / PALET)
        f.material_index = 0
    son = len(bm.faces)
    bm.to_mesh(me)
    bm.free()
    me.materials.clear()
    cikti = rf"{KL}\Cikti\{ad}.obj"
    bpy.ops.wm.obj_export(filepath=cikti, export_selected_objects=True, export_materials=False, export_normals=False,
                          forward_axis='NEGATIVE_Z', up_axis='Y', export_triangulated_mesh=True)
    kisalt(cikti)
    print("VEKIL", ad, ilk, "->", kalan, "->", son, [round(x, 1) for x in o.dimensions], os.path.getsize(cikti) // 1024, "KB", flush=True)
