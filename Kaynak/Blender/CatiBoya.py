# Storky · Çatı uçlarını boyar: duvardan dışa taşan çatı kütlesinin dik ucu duvar rengindeyse çatı rengine çevirir.
# Duvarla aynı düzlemde olan gerçek kalkan duvarlara dokunmaz.
# Çalıştırma: blender -b --factory-startup -P CatiBoya.py -- <parca/toplam> <kaynak klasör> <hedef klasör> [Ad ...]
# Yalnızca değişen model yazılır; parça adları ve pivotlar korunur.
import bpy, bmesh, glob, os, re, sys
from collections import Counter, defaultdict
from mathutils import Matrix, Vector


def hucre(uv): return (min(15, int((1 - uv[1]) * 16)), min(15, int(uv[0] * 16)))


def oku(yol):
    for o in list(bpy.data.objects): bpy.data.objects.remove(o, do_unlink=True)
    for m in list(bpy.data.meshes): bpy.data.meshes.remove(m)
    bpy.ops.import_scene.fbx(filepath=yol); bpy.context.view_layer.update()
    ob = [o for o in bpy.data.objects if o.type == "MESH"]
    dunya = {o: o.matrix_world.copy() for o in ob}
    for o in ob:
        M = dunya[o]; p = M.translation.copy(); o.parent = None
        bm = bmesh.new(); bm.from_mesh(o.data)
        bmesh.ops.transform(bm, matrix=Matrix.Translation(-p) @ M, verts=bm.verts)
        if M.determinant() < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
        if o.data.users > 1: o.data = o.data.copy()
        bm.to_mesh(o.data); bm.free(); o.matrix_world = Matrix.Translation(p)
    return ob


def yaz(yol, ob):
    for o in ob: o.name = re.sub(r"\.\d+$", "", o.name)
    for o in bpy.context.scene.objects: o.select_set(o in ob)
    bpy.ops.export_scene.fbx(filepath=yol, use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y',
                             bake_space_transform=True, add_leaf_bones=False, mesh_smooth_type='FACE', use_triangles=True, path_mode='STRIP', object_types={'MESH'})


def boya(ob):
    """Dik yüz öbeği, eğik kenarından çatı yüzüne bağlıysa ve tamamı saçak hizasının üstündeyse çatı rengini alır."""
    toplam = 0.0
    for o in ob:
        if "Carpisma" in o.name or not o.data.uv_layers: continue
        me = o.data; uv = me.uv_layers.active
        F = []
        egim = Counter()
        for f in me.polygons:
            h = hucre(uv.data[f.loop_start].uv); F.append(h)
            if .2 < f.normal.z < .97: egim[h] += f.area
        if not egim: continue
        yer = lambda i: tuple(round(c, 3) for c in me.vertices[i].co)
        kenar = defaultdict(list)
        for f in me.polygons:
            v = [yer(i) for i in f.vertices]
            for a, b in zip(v, v[1:] + v[:1]): kenar[frozenset((a, b))].append(f.index)
        # Büyük eğik yüzler: çatı
        cati = {f.index for f in me.polygons if .2 < f.normal.z < .97 and f.area > .35 and egim[F[f.index]] > .08 * sum(egim.values())}
        gez = set()
        for f in me.polygons:
            if f.index in gez or abs(f.normal.z) > .05 or f.area < .15: continue
            y, g = [f.index], []
            gez.add(f.index)
            while y:
                a = y.pop(); g.append(a); v = [yer(i) for i in me.polygons[a].vertices]
                for p, q in zip(v, v[1:] + v[:1]):
                    for b in kenar[frozenset((p, q))]:
                        if b not in gez and F[b] == F[a] and me.polygons[b].normal.dot(f.normal) > .999: gez.add(b); y.append(b)
            komsu = Counter(); sacak = []
            for a in g:
                v = [yer(i) for i in me.polygons[a].vertices]
                for p, q in zip(v, v[1:] + v[:1]):
                    if abs(p[2] - q[2]) < .15 or (Vector(p) - Vector(q)).xy.length < .15: continue      # yalnızca eğik kenar
                    for b in kenar[frozenset((p, q))]:
                        if b in cati and F[b] != F[a]: komsu[F[b]] += (Vector(p) - Vector(q)).length; sacak.append(min(yer(i)[2] for i in me.polygons[b].vertices))
            if not komsu: continue
            alt = min(yer(i)[2] for a in g for i in me.polygons[a].vertices)
            alan = sum(me.polygons[a].area for a in g)
            if alan < .5 or alt < min(sacak) - .25: continue
            r = komsu.most_common(1)[0][0]
            for a in g:
                for l in me.polygons[a].loop_indices: uv.data[l].uv = ((r[1] * 16 + 8) / 256, 1 - (r[0] * 16 + 8) / 256)
            toplam += alan
    return toplam


if __name__ == "__main__":
    A = sys.argv[sys.argv.index("--") + 1:]
    P, T = map(int, A[0].split("/"))
    os.makedirs(A[2], exist_ok=True)
    for i, y in enumerate(sorted(glob.glob(A[1] + "/*.fbx"))):
        ad = os.path.basename(y)[:-4]
        if i % T != P or (A[3:] and ad not in A[3:]): continue
        ob = oku(y); n = boya(ob)
        if n: yaz(os.path.join(A[2], ad + ".fbx"), ob); print("BOYANDI", ad, round(n, 1), "m2")
