# Storky bulut üretici (Oturum 16).
# Bulutlar.blend (Others/Storky-Others/KaynakBlend) açıkken Blender'da çalıştırılır: uret() 8 bulutu yeniden yapar, disaAktar() FBX'leri yazar.
# Yöntem: metaball topları (alt halka, orta halka, tepe) -> mesh -> yalnızca en büyük parça
# -> alt %25 kesilip düz taban -> pivot taban ortası -> üçgen hedefine sadeleştirme -> düz gölge.

import bpy, bmesh, random, math, os
from mathutils import Vector

# Bulut listesi: ad, uzunluk, derinlik, yükseklik (m, kesimden önce), tohum, hedef üçgen, alt halka topu
BULUTLAR = [
    ("BulutKucuk01",    38,  30, 26, 11, 100,  5),
    ("BulutKucuk02",    32,  24, 22, 12, 100,  4),
    ("BulutOrta01",     75,  52, 44, 21, 160,  6),
    ("BulutOrta02",     68,  58, 40, 22, 160,  6),
    ("BulutBuyuk01",   130,  90, 64, 31, 240,  8),
    ("BulutBuyuk02",   120,  95, 60, 32, 240,  8),
    ("BulutCokBuyuk01", 230, 150, 92, 41, 320, 10),
    ("BulutCokBuyuk02", 210, 170, 85, 42, 320, 11),
]

UNITY_KLASORU = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if "__file__" in globals() else "",
                             "UnityProject", "Assets", "_Game", "Models", "Dogal")


# Tek bulut
def bulut_yap(ad, L, D, H, tohum, hedef, halka=7, kes=0.25, sert=3.0):
    sc = bpy.context.scene
    rnd = random.Random(tohum)
    mb = bpy.data.metaballs.new(ad + "_mb"); mb.resolution = L / 50; mb.threshold = 0.6
    ob = bpy.data.objects.new(ad + "_mb", mb); sc.collection.objects.link(ob)

    def top(x, y, z, r):
        e = mb.elements.new(); e.co = (x, y, z); e.radius = r; e.stiffness = sert

    R = H * 0.42
    for i in range(halka):  # alt halka (geniş)
        a = i / halka * 2 * math.pi + rnd.uniform(-0.25, 0.25)
        r = R * rnd.uniform(0.75, 1.0)
        top(math.cos(a) * (L / 2 - r * 0.9), math.sin(a) * (D / 2 - r * 0.9), r * 0.55, r)
    n2 = max(2, halka // 2)
    for i in range(n2):  # orta halka
        a = i / n2 * 2 * math.pi + rnd.uniform(-0.4, 0.4) + 0.5
        r = R * rnd.uniform(0.95, 1.2)
        top(math.cos(a) * L * 0.2, math.sin(a) * D * 0.2, r * 0.95, r)
    for i in range(rnd.randint(1, 2)):  # tepe
        r = R * rnd.uniform(0.9, 1.15)
        top(rnd.uniform(-0.12, 0.12) * L, rnd.uniform(-0.12, 0.12) * D, H - r, r)

    bpy.context.view_layer.update()
    dg = bpy.context.evaluated_depsgraph_get()
    me = bpy.data.meshes.new_from_object(ob.evaluated_get(dg))
    bpy.data.objects.remove(ob); bpy.data.metaballs.remove(mb)
    me.name = ad
    m = bpy.data.objects.new(ad, me); sc.collection.objects.link(m)

    bm = bmesh.new(); bm.from_mesh(me)
    # kopuk parçaları sil, en büyüğü kalsın
    kalan = set(bm.verts); parcalar = []
    while kalan:
        v0 = kalan.pop(); yigin = [v0]; p = {v0}
        while yigin:
            v = yigin.pop()
            for e in v.link_edges:
                w = e.other_vert(v)
                if w not in p: p.add(w); yigin.append(w)
        kalan -= p; parcalar.append(p)
    parcalar.sort(key=len)
    for p in parcalar[:-1]:
        bmesh.ops.delete(bm, geom=list(p), context='VERTS')
    # düz taban
    zs = [v.co.z for v in bm.verts]; z0 = min(zs); z1 = max(zs); kz = z0 + (z1 - z0) * kes
    r = bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:],
                               plane_co=(0, 0, kz), plane_no=(0, 0, 1), clear_inner=True)
    bmesh.ops.holes_fill(bm, edges=[e for e in r['geom_cut'] if isinstance(e, bmesh.types.BMEdge)], sides=0)
    # pivot taban ortası
    xs = [v.co.x for v in bm.verts]; ys = [v.co.y for v in bm.verts]
    off = Vector(((min(xs) + max(xs)) / 2, (min(ys) + max(ys)) / 2, kz))
    for v in bm.verts: v.co -= off
    bm.to_mesh(me); bm.free()

    # sadeleştirme
    md = m.modifiers.new("dec", "DECIMATE"); md.use_collapse_triangulate = True
    md.ratio = hedef / sum(len(p.vertices) - 2 for p in me.polygons)
    bpy.context.view_layer.objects.active = m
    with bpy.context.temp_override(object=m):
        bpy.ops.object.modifier_apply(modifier=md.name)
    bm = bmesh.new(); bm.from_mesh(me)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.01)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = False
    return m


# Hepsini üret (eski bulut nesneleri silinir), yan yana diz
def uret():
    for o in list(bpy.data.objects):
        if o.name.startswith("Bulut"): bpy.data.objects.remove(o)
    x = 0
    for ad, L, D, H, ts, h, k in BULUTLAR:
        m = bulut_yap(ad, L, D, H, ts, h, k)
        m.location = (x + m.dimensions.x / 2, 0, 0); x += m.dimensions.x + 30


# FBX dışa aktarma (MODEL_STANDARDI bölüm 11); konum geçici olarak sıfırlanır
def disaAktar(klasor):
    for ad, *_ in BULUTLAR:
        o = bpy.data.objects[ad]
        eski = o.location.copy(); o.location = (0, 0, 0)
        bpy.ops.object.select_all(action='DESELECT'); o.select_set(True)
        bpy.context.view_layer.objects.active = o
        bpy.ops.export_scene.fbx(filepath=os.path.join(klasor, ad + ".fbx"), use_selection=True,
                                 apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y',
                                 bake_space_transform=True, add_leaf_bones=False, object_types={'MESH'},
                                 use_mesh_modifiers=True, mesh_smooth_type='FACE')
        o.location = eski
