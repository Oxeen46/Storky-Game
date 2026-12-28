# Storky · Görev, yan görev ve mini oyun eşyaları: emzik, paraşüt, kundak, dart tahtası, kale, patron şapkası ve aksesuarları,
# kanyon engelleri, bebek balonu, şamandıra ve diğerleri.
# Canlı oturumda: exec(open(r"...\Kaynak\Blender\GorevEsya.py", encoding="utf-8").read()); uret(["Emzik01"])  (boş liste: hepsi)
# Arka planda:    blender -b --factory-startup -P Kaynak/Blender/GorevEsya.py -- [Ad1 Ad2 ...]
# Sahne sıfırlanmaz; yalnızca "GorevEsya" koleksiyonu kullanılır. FBX: Models/Dekor/GorevEsya/<Ad>.fbx
import os, sys
_KOK = r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game"
exec(open(os.path.join(_KOK, "Kaynak", "Blender", "KaliteKiti.py"), encoding="utf-8").read())
from mathutils.geometry import delaunay_2d_cdt

HEDEF = os.path.join(_KOK, "UnityProject", "Assets", "_Game", "Models", "Dekor", "GorevEsya")
KOLEKSIYON = "GorevEsya"
RAPOR = {}
TAU = 2 * math.pi

# Storky.fbx'teki "Sapka" nesnesinin taban ortası (model kökü, ayak = 0) ve X ekseninde eğimi
SAPKA_TABAN = Vector((0.0, 0.063, 1.045))
SAPKA_EGIM = -10.0


# ---------------------------------------------------------------- Kiti canlı oturuma uyarlama
def gorev_materyali(karakter):
    ad, dosya = ("Karakter", "Palet_Karakter.png") if karakter else ("Dunya", "Palet_Dunya.png")
    mat = bpy.data.materials.get(ad)
    if mat and mat.use_nodes and any(x.type == "TEX_IMAGE" and x.image and x.image.name.startswith(dosya[:-4]) for x in mat.node_tree.nodes):
        return mat
    return palet_materyali(dosya, ad)


def koleksiyon():
    c = bpy.data.collections.get(KOLEKSIYON)
    if not c:
        c = bpy.data.collections.new(KOLEKSIYON)
        bpy.context.scene.collection.children.link(c)
    return c


class Esya(Nesne):
    def __init__(self, ad, tohum=1):                      # Nesne.__init__ sahneyi sıfırlar; burada çağrılmaz
        self.ad, self.rng = ad, random.Random(tohum)
        self.parcalar, self.sira, self.carp, self.yigin = {}, [], [], []
        self.T = Matrix.Identity(4)
        self.parca(ad, (0, 0, 0))

    def yuz(self, vs, h):
        f = self.bm.faces.new(vs)
        self.boya([f], h)
        return f

    def nokta(self, p):
        return self.bm.verts.new(self.T @ Vector(p))

    def don_yuz(self, profil, kenar, renk, faz=0.0, olcek=(1, 1), bicim=None, M=None):
        """Dönel yüzey: profil [(r, z)] aşağıdan yukarı. renk(j, i) -> hücre. bicim(j, i, a, r, z) -> (r, z)."""
        V, hal = [], []
        for j, (r, z) in enumerate(profil):
            if r < 1e-6:
                hal.append([len(V)])
                V.append((0, 0, z))
                continue
            k = []
            for i in range(kenar):
                a = TAU * (i + faz) / kenar
                r2, z2 = bicim(j, i, a, r, z) if bicim else (r, z)
                k.append(len(V))
                V.append((math.cos(a) * r2 * olcek[0], math.sin(a) * r2 * olcek[1], z2))
            hal.append(k)
        F, C = [], []
        for j in range(len(hal) - 1):
            A, B = hal[j], hal[j + 1]
            for i in range(kenar):
                i2 = (i + 1) % kenar
                if len(A) == 1 and len(B) == 1:
                    break
                F.append((A[0], B[i2], B[i]) if len(A) == 1 else ((A[i], A[i2], B[0]) if len(B) == 1 else (A[i], A[i2], B[i2], B[i])))
                C.append(renk(j, i) if callable(renk) else (renk[j] if isinstance(renk, list) else renk))
        return self.ag(V, F, lambda i: C[i], M=M, kapali=False)

    def levha(self, dis, delikler, kal, pah, renk, yan=None, delik_renk=None, kenar_renk=None, arka=None):
        """XY düzleminde delikli, pahlı levha (kalınlık Z'de). dis ve delikler: 2B nokta halkaları."""
        def ice(h, d):
            n = len(h)
            alan = sum(h[i - 1][0] * h[i][1] - h[i][0] * h[i - 1][1] for i in range(n))
            s = 1 if alan > 0 else -1
            out = []
            for i in range(n):
                p, a, b = Vector(h[i]), Vector(h[i - 1]), Vector(h[(i + 1) % n])
                e1, e2 = (p - a).normalized(), (b - p).normalized()
                n1, n2 = Vector((-e1.y, e1.x)) * s, Vector((-e2.y, e2.x)) * s
                m = (n1 + n2).normalized()
                out.append(p + m * d / max(0.45, m.dot(n1)))
            return out
        halkalar = [dis] + delikler
        icler = [ice(dis, pah)] + [ice(h, -pah) for h in delikler]
        P, K = [], []
        for h in icler:
            k = len(P)
            P += [Vector(p) for p in h]
            K += [(k + i, k + (i + 1) % len(h)) for i in range(len(h))]
        V, _, F, orig, *_ = delaunay_2d_cdt(P, K, [], 0, 1e-6)

        def icinde(p, h):
            c = False
            for i in range(len(h)):
                (x1, y1), (x2, y2) = h[i], h[i - 1]
                if (y1 > p.y) != (y2 > p.y) and p.x < (x2 - x1) * (p.y - y1) / (y2 - y1) + x1:
                    c = not c
            return c
        sec = []
        for f in F:
            m = (V[f[0]] + V[f[1]] + V[f[2]]) / 3
            if icinde(m, icler[0]) and not any(icinde(m, h) for h in icler[1:]):
                sec.append([orig[i][0] for i in f])
        h2 = kal / 2
        fs = []
        ust = [self.bm.verts.new((p.x, p.y, h2)) for p in P]
        alt = [self.bm.verts.new((p.x, p.y, -h2)) for p in P]
        yeni = ust + alt
        for t in sec:
            fs.append(self.yuz([ust[i] for i in t], renk))
            fs.append(self.yuz([alt[i] for i in reversed(t)], arka or renk))
        k = 0
        for no, h in enumerate(halkalar):
            n = len(h)
            a = [self.bm.verts.new((p[0], p[1], -h2 + pah)) for p in h]
            b = [self.bm.verts.new((p[0], p[1], h2 - pah)) for p in h]
            yeni += a + b
            for i in range(n):
                j = (i + 1) % n
                r_y = (yan or renk) if no == 0 else (delik_renk or yan or renk)
                r_p = (kenar_renk or r_y) if no == 0 else r_y
                fs.append(self.yuz((alt[k + i], alt[k + j], a[j], a[i]), r_p))
                fs.append(self.yuz((a[i], a[j], b[j], b[i]), r_y))
                fs.append(self.yuz((b[i], b[j], ust[k + j], ust[k + i]), r_p))
            k += n
        bmesh.ops.recalc_face_normals(self.bm, faces=fs)
        return self._koy(yeni, fs)

    def cerceve(self, W, H, kesit, renk):
        """XZ düzleminde gönye köşeli çerçeve. kesit: [(içeri d, y)] kapalı halka; renk: dilim başına liste."""
        V, F, C = [], [], []
        for d, y in kesit:
            w, h = W / 2 - d, H / 2 - d
            V += [(w, y, -h), (w, y, h), (-w, y, h), (-w, y, -h)]
        m = len(kesit)
        for j in range(m):
            k = (j + 1) % m
            for i in range(4):
                F.append((4 * j + i, 4 * j + (i + 1) % 4, 4 * k + (i + 1) % 4, 4 * k + i))
                C.append(renk[j])
        return self.ag(V, F, lambda i: C[i])

    def bitir_esya(self, pivot=(0, 0, 0), karakter=False, olcu=None, boy_z=None, en_buyuk=None, yumusak=None, butce=0):
        bm = self.parcalar[self.ad][0]
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-6)
        bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.calc_area() < 1e-9], context='FACES')
        bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS')
        bmesh.ops.triangulate(bm, faces=bm.faces)

        def kutu():
            return [Vector([f(v.co[i] for v in bm.verts) for i in range(3)]) for f in (min, max)]
        mn, mx = kutu()
        o = [1.0, 1.0, 1.0]
        if olcu:
            o = [olcu[i] / (mx - mn)[i] if olcu[i] else 1.0 for i in range(3)]
        if boy_z:
            o = [boy_z / (mx.z - mn.z)] * 3
        if en_buyuk:
            o = [en_buyuk / max(mx - mn)] * 3
        if o != [1.0, 1.0, 1.0]:
            mer = (mn + mx) / 2
            for v in bm.verts:
                v.co = Vector([mer[i] + (v.co[i] - mer[i]) * o[i] for i in range(3)])
            mn, mx = kutu()
        mer = (mn + mx) / 2
        if pivot == "merkez":
            pivot = mer
        elif pivot == "arka":
            pivot = Vector((mer.x, mn.y, mer.z))
        elif pivot == "taban":
            pivot = Vector((mer.x, mer.y, mn.z))
        bmesh.ops.translate(bm, vec=-Vector(pivot), verts=bm.verts)
        acik = sum(1 for e in bm.edges if not e.is_manifold)
        eski = bpy.data.objects.get(self.ad)
        if eski and eski.name in koleksiyon().objects:
            bpy.data.meshes.remove(eski.data)
        me = bpy.data.meshes.new(self.ad)
        bm.to_mesh(me)
        bm.free()
        me.materials.append(gorev_materyali(karakter))
        me.polygons.foreach_set("use_smooth", [yumusak is not None] * len(me.polygons))
        if yumusak is not None:
            me.set_sharp_from_angle(angle=math.radians(yumusak))
        ob = bpy.data.objects.new(self.ad, me)
        koleksiyon().objects.link(ob)
        vl = bpy.context.view_layer
        for x in vl.objects:
            x.select_set(False)
        ob.select_set(True)
        vl.objects.active = ob
        os.makedirs(HEDEF, exist_ok=True)
        bpy.ops.export_scene.fbx(filepath=os.path.join(HEDEF, self.ad + ".fbx"), use_selection=True, apply_scale_options='FBX_SCALE_ALL',
                                 axis_forward='-Z', axis_up='Y', bake_space_transform=True, add_leaf_bones=False,
                                 mesh_smooth_type='FACE', use_triangles=True, path_mode='STRIP', object_types={'MESH'})
        P = [v.co for v in me.vertices]
        a = [min(p[i] for p in P) for i in range(3)]
        b = [max(p[i] for p in P) for i in range(3)]
        tri = len(me.polygons)
        RAPOR[self.ad] = (tri, [round(b[i] - a[i], 3) for i in range(3)], me.materials[0].name)
        print(f"{self.ad}: ucgen={tri}/{butce}{' ASIM' if butce and tri > butce else ''} boyut={b[0]-a[0]:.3f}x{b[1]-a[1]:.3f}x{b[2]-a[2]:.3f}"
              f" min={[round(x, 3) for x in a]} acik_kenar={acik} mat={me.materials[0].name}")
        return ob


def halka2(cx, cy, rx, ry, k, faz=0.0):
    return [(cx + math.cos(TAU * (i + faz) / k) * rx, cy + math.sin(TAU * (i + faz) / k) * ry) for i in range(k)]


def bak(yon):
    """+Z'si yon'a bakan Euler (derece)."""
    e = Vector(yon).normalized().to_track_quat('Z', 'Y').to_euler()
    return tuple(math.degrees(x) for x in e)


# ---------------------------------------------------------------- Emzik
def emzik(ad, kalkan, kalkan2, halka, uc, detay=True, egim=45, **bitis):
    """Eksen yerel +Z (uç), kalkan XY'de kelebek/fasulye; sonra X çevresinde eğilir: uç yukarı arkaya, halka öne."""
    n = Esya(ad)
    with n.yer((0, 0, 0), (egim, 0, 0)):
        k = 24 if detay else 14
        dis = []
        for i in range(k):
            a = TAU * i / k
            c, s = math.cos(a), math.sin(a)
            r = 1.0 - 0.30 * math.exp(-((a - math.pi / 2) / 0.36) ** 2) - 0.12 * math.exp(-((a - 3 * math.pi / 2) / 0.45) ** 2)
            dis.append((c * r * 0.80, s * r * 0.55 + abs(c) * 0.05))
        d = 8 if detay else 5
        delik = [halka2(x, 0.05, 0.11, 0.11, d, 0.5) for x in (-0.50, 0.50)]
        n.levha(dis, delik, 0.17, 0.05, kalkan, yan=kalkan, delik_renk=kalkan2, kenar_renk=kalkan2)
        m = 12 if detay else 7
        # uç tarafı: yaka ve emzik
        n.don_yuz([(0.40, 0.05), (0.36, 0.17), (0.22, 0.17), (0.165, 0.36), (0.29, 0.52), (0.31, 0.68), (0.22, 0.85), (0, 0.91)], m,
                  [kalkan2, kalkan2, uc, uc, uc, uc, uc], faz=0.5)
        # ön göbek ve halka tutamak
        n.don_yuz([(0, -0.26), (0.29, -0.22), (0.33, -0.05)] if detay else [(0, -0.26), (0.3, -0.2), (0.33, -0.05)], m, kalkan2, faz=0.5)
        hk, hs = (14, 6) if detay else (10, 4)
        n.boru([(math.sin(TAU * i / hk) * 0.37, 0, -0.56 + math.cos(TAU * i / hk) * 0.37) for i in range(hk)], 0.09, halka, hs,
               kapali=True, yukari=(0, 1, 0))
    return n.bitir_esya(**bitis)


@model
def Emzik01():
    emzik("Emzik01", "D13.9", "D13.7", "D12.12", "D5.13", boy_z=2.0, pivot="merkez", butce=700)


@model
def Emzik02():
    emzik("Emzik02", "D13.11", "D13.2", "D13.2", "D5.13", boy_z=2.0, pivot="merkez", butce=700)


@model
def Emzik03():
    emzik("Emzik03", "D10.4", "D13.1", "D13.1", "D5.13", boy_z=2.0, pivot="merkez", butce=700)


@model
def AltinEmzik01():
    emzik("AltinEmzik01", "K4.4", "K4.5", "K11.13", "K4.5", detay=False, egim=40, boy_z=0.16, pivot="arka", karakter=True, butce=400)


# ---------------------------------------------------------------- Paraşüt
@model
def Parasut01():
    n = Esya("Parasut01")
    D, ALT, R, H, TEPE = 8, 3, 1.66, 1.30, 0
    k = D * ALT
    S = [0.0, 0.3, 0.6, 0.85]
    zr = 2.35

    def nok(j, i, ic):
        s = S[j]
        a = TAU * i / k
        orta = 0.0 if i % ALT == 0 else 1.0
        r = R * math.cos(s * math.pi / 2) ** 0.75 * (1 + 0.045 * orta)
        z = zr + H * math.sin(s * math.pi / 2) + orta * 0.17 * max(0, 1 - s * 3.2)
        if ic:
            r, z = r * 0.975, z - 0.035
        return (math.cos(a) * r, math.sin(a) * r, z)
    V, F, C = [], [], []
    for ic in (0, 1):
        b = len(V)
        for j in range(len(S)):
            V += [nok(j, i, ic) for i in range(k)]
        V.append((0, 0, zr + H - 0.035 * ic))
        for i in range(k):
            g = i // ALT
            h = ("D13.13", "D7.2")[g % 2] if ic else ("D13.0", "D13.7")[g % 2]
            i2 = (i + 1) % k
            for j in range(len(S) - 1):
                q = (b + j * k + i, b + j * k + i2, b + (j + 1) * k + i2, b + (j + 1) * k + i)
                F.append(q[::-1] if ic else q)
                C.append(h)
            t = (b + 3 * k + i, b + 3 * k + i2, b + 4 * k)
            F.append(t[::-1] if ic else t)
            C.append(h)
    ic0 = len(S) * k + 1
    for i in range(k):
        i2 = (i + 1) % k
        F.append((i, ic0 + i, ic0 + i2, i2))
        C.append("D13.2")
    n.ag(V, F, lambda i: C[i], kapali=False)
    n.don_yuz([(0.30, zr + H - 0.06), (0.27, zr + H + 0.02), (0.10, zr + H + 0.08), (0, zr + H + 0.09)], 8, "D13.2", faz=0.5)
    n.don_yuz([(0.12, zr + H + 0.02), (0.07, zr + H + 0.2), (0, zr + H + 0.21)], 6, "D13.0")
    for g in range(D):                                                        # ipler: dikiş uçlarından düğüme
        p = Vector(nok(0, g * ALT, 0)) * 0.99
        p.z = zr + 0.015
        n.boru([p, (p.x * 0.03, p.y * 0.03, 0.10)], 0.022, "D7.2", 3)
    n.don_yuz([(0, 0.0), (0.09, 0.05), (0.11, 0.13), (0.06, 0.2), (0, 0.21)], 8, ["D11.10", "D11.11", "D11.10", "D11.10"])
    for s in (-1, 1):                                                          # pembe fiyonk
        n.boru([(0, 0.09, 0.14), (s * 0.19, 0.11, 0.25), (s * 0.21, 0.11, 0.07), (0, 0.09, 0.12)], 0.03, "D13.9", 4)
    n.bitir_esya(pivot=(0, 0, 0), butce=700)


# ---------------------------------------------------------------- Kundak
@model
def BuyukKundak01():
    n = Esya("BuyukKundak01", 4)
    zc = 0.459
    X = R(y=90)
    T = Matrix.Translation((0, 0, zc)) @ X                                  # yerel z -> model +X

    def govde_renk(j, i):
        if j in (0, 9):
            return "D7.2"
        if (i + j) % 12 in (7, 8):                                          # çapraz sarılan kat
            return "D7.4"
        return ("D7.3", "D7.3", "D7.2")[(i // 2) % 3]
    n.don_yuz([(0, -0.60), (0.17, -0.66), (0.29, -0.55), (0.405, -0.36), (0.445, -0.13), (0.452, 0.10), (0.44, 0.33),
               (0.39, 0.53), (0.27, 0.66), (0.12, 0.71), (0, 0.72)], 12, govde_renk, faz=0.5, M=T)
    for x, r in ((-0.44, 0.418), (0.02, 0.462), (0.45, 0.418)):             # mavi kurdele bantları
        n.don_yuz([(r - 0.04, x - 0.075), (r + 0.012, x - 0.055), (r + 0.012, x + 0.055), (r - 0.04, x + 0.075)], 12,
                  ["D13.11", "D13.11", "D13.11"], faz=0.5, M=T)
    tz = zc + 0.455
    for s in (-1, 1):                                                        # üstte fiyonk
        n.boru([(0.02, 0, tz), (0.02 + s * 0.20, 0.03, tz + 0.13), (0.02 + s * 0.25, -0.02, tz + 0.02), (0.02, 0, tz - 0.01)], 0.035, "D13.11", 4)
        n.boru([(0.02, 0, tz), (0.02 + s * 0.14, s * 0.15, tz - 0.015)], [0.035, 0.022], "D13.5", 4)
    n.kure((0.02, 0, tz + 0.012), 0.055, "D13.5", 1)
    for s in (-1, 1):                                                        # spor ayakkabı burunları (ayak ucu -X)
        with n.yer((-0.63, s * 0.17, 0.165), (0, -10, -s * 16), 1.35):
            n.kutu((-0.07, 0, -0.045), (0.34, 0.19, 0.06), "D13.7", pah=0.022)
            n.kutu((-0.04, 0, 0.035), (0.29, 0.175, 0.12), "D13.0", pah=0.055)
            n.kure((-0.175, 0, 0.0), 0.085, "D13.7", 1, (0.95, 1.0, 0.72))
            for x in (-0.085, -0.02):
                n.kutu((x, 0, 0.10), (0.028, 0.10, 0.018), "D13.7")
    n.bitir_esya(pivot=(0, 0, 0), butce=900)


# ---------------------------------------------------------------- Dart tahtası
@model
def DartTahtasi01():
    n = Esya("DartTahtasi01")
    k = 40
    prof = [(0, 0.0), (10.14, 0.0), (10.3, 0.12), (10.3, 0.38), (10.18, 0.5), (10.0, 0.5), (5.5, 0.5), (2.0, 0.5), (0.75, 0.5), (0, 0.5)]

    def renk(j, i):
        s = i // 2
        return ["D3.1", "D3.2", "D3.3" if s % 2 else "D3.4", "D3.5", "D3.4" if s % 2 else "D3.5",
                "D13.12" if s % 2 == 0 else "D7.3", "D13.3" if s % 2 else "D7.2", "D13.0", "D12.9"][j]
    n.don_yuz(prof, k, renk)
    n.bitir_esya(pivot=(0, 0, 0), butce=900)


# ---------------------------------------------------------------- Plaj topu
@model
def DevTop01():
    n = Esya("DevTop01")
    lat = [-90, -76, -60, -40, -20, 0, 20, 40, 60, 76, 90]
    r = 1.7
    prof = [(r * math.cos(math.radians(a)), r * math.sin(math.radians(a))) for a in lat]
    prof[0], prof[-1] = (0, -r), (0, r)
    dil = ["D13.0", "D13.2", "D13.5", "D13.3", "D13.1", "D13.9"]
    n.don_yuz(prof, 24, lambda j, i: "D13.7" if j in (0, 9) else dil[i // 4])
    n.don_yuz([(r * 0.30, r * 0.96), (r * 0.26, r * 1.012), (0, r * 1.012)], 12, "D13.7")          # kapak daireleri
    n.don_yuz([(0, -r * 1.012), (r * 0.26, -r * 1.012), (r * 0.30, -r * 0.96)], 12, "D13.7")
    n.don_yuz([(0.09, r * 1.0), (0.07, r * 1.045), (0, r * 1.045)], 6, "D13.12")
    n.bitir_esya(pivot=(0, 0, 0), olcu=(3.4, 3.4, 3.4), butce=600)


# ---------------------------------------------------------------- Kale
@model
def Kale01():
    n = Esya("Kale01")
    W, H, r = 7.22, 7.22, 0.22
    n.don_yuz([(0, 0)] + [(r, H * i / 7) for i in range(8)] + [(0, H)], 8,
              lambda j, i: "D13.0" if (j - 1) % 2 else "D13.7", M=Matrix.Translation((W, 0, 0)))
    n.don_yuz([(0, 0)] + [(r, H * i / 7) for i in range(8)] + [(0, H)], 8,
              lambda j, i: "D13.0" if (j - 1) % 2 else "D13.7", M=Matrix.Translation((-W, 0, 0)))
    n.don_yuz([(0, -W)] + [(r, -W + 2 * W * i / 13) for i in range(14)] + [(0, W)], 8,
              lambda j, i: "D13.0" if (j - 1) % 2 else "D13.7", M=Matrix.Translation((0, 0, H)) @ R(y=90))
    arka_y, ust_y = -2.9, -1.8
    for s in (-1, 1):
        x = s * W
        n.kure((x, 0, H), 0.34, "D13.0", 1)
        n.don_yuz([(0.40, 0.0), (0.34, 0.18), (0.2, 0.3)], 8, "D13.15", M=Matrix.Translation((x, 0, 0)))
        for a, b in (((x, 0, 0.1), (x, arka_y, 0.1)), ((x, 0, H), (x, ust_y, H)), ((x, ust_y, H), (x, arka_y, 0.1))):
            n.boru([a, b], 0.09, "D13.7", 6)
    for a, b in (((-W, ust_y, H), (W, ust_y, H)), ((-W, arka_y, 0.1), (W, arka_y, 0.1))):
        n.boru([a, b], 0.09, "D13.7", 6)

    def file(a, b):
        n.boru([a, b], 0.032, "D7.3", 3)
    nx, nz = 14, 7
    for i in range(1, nx):                                                    # arka ve üst
        x = -W + 2 * W * i / nx
        file((x, arka_y, 0.1), (x, ust_y, H))
        file((x, ust_y, H), (x, 0, H))
    for j in range(1, nz):
        t = j / nz
        y, z = arka_y + (ust_y - arka_y) * t, 0.1 + (H - 0.1) * t
        file((-W, y, z), (W, y, z))
    file((-W, ust_y / 2, H), (W, ust_y / 2, H))
    for s in (-1, 1):                                                         # yanlar
        x = s * W
        for j in range(1, nz):
            t = j / nz
            file((x, 0, H * t), (x, arka_y + (ust_y - arka_y) * t, 0.1 + (H - 0.1) * t))
        for f in (0.34, 0.67):
            y = ust_y * f
            file((x, y, 0.1), (x, y, H))
        file((x, -2.3, 0.1), (x, -2.3, H * (1 - (2.3 - 1.8) / 1.1)))
    n.bitir_esya(pivot=(0, 0, 0), butce=1500)


# ---------------------------------------------------------------- Dev elma
@model
def DevElma01():
    n = Esya("DevElma01", 6)
    prof = [(0, -0.64), (0.26, -0.76), (0.55, -0.73), (0.79, -0.52), (0.915, -0.17), (0.92, 0.19), (0.83, 0.52), (0.62, 0.73),
            (0.35, 0.78), (0.14, 0.69), (0, 0.63)]
    isik = Vector((0.45, 0.72, 0.52)).normalized()

    def renk(j, i):
        a = TAU * (i + 0.5) / 16
        z = (prof[j][1] + prof[j + 1][1]) / 2
        r = (prof[j][0] + prof[j + 1][0]) / 2
        d = Vector((math.cos(a) * r, math.sin(a) * r, z)).normalized().dot(isik)
        if d > 0.965:
            return "D12.3"
        if d > 0.93:
            return "D12.2"
        return "D15.1" if j < 3 else "D13.0"
    n.don_yuz(prof, 16, renk, bicim=lambda j, i, a, r, z: (r * (1 + (0.05 if j < 4 else 0.02) * math.cos(5 * a)), z))
    n.boru([(0, 0, 0.6), (0.03, 0, 0.88), (0.12, -0.02, 1.08)], [0.075, 0.06, 0.07], "D3.1", 6)
    yp = [(0.04, 0, 0.82), (0.24, -0.2, 0.98), (0.55, -0.2, 1.03), (0.80, 0.0, 0.96), (0.52, 0.2, 1.02), (0.22, 0.17, 0.97)]
    n.yaprak(yp, "D1.3", alt="D1.2", kal=0.04)
    n.boru([(0.04, 0, 0.855), (0.42, 0, 1.035), (0.76, 0, 0.985)], [0.022, 0.018, 0.006], "D15.13", 4)
    n.bitir_esya(pivot="merkez", boy_z=1.8, butce=400)


# ---------------------------------------------------------------- Kanyon engelleri
def cali_kuru(n, c, boy, tohum):
    g = random.Random(tohum)
    c = Vector(c)
    for i in range(5):
        a = TAU * i / 5 + g.uniform(-0.3, 0.3)
        u = c + Vector((math.cos(a) * boy * g.uniform(0.6, 1.0), math.sin(a) * boy * g.uniform(0.6, 1.0), boy * g.uniform(0.45, 1.0)))
        o = c.lerp(u, 0.55) + Vector((0, 0, boy * 0.22))
        n.boru([c, o, u], [boy * 0.09, boy * 0.06, boy * 0.02], "D3.8", 3)
        if i % 2 == 0:
            n.kure(u, boy * 0.24, ("D1.14", "D1.15", "D1.14")[i // 2], 1, (1, 1, 0.7), bozul=0.4)


@model
def KanyonKayaEngel01():
    n = Esya("KanyonKayaEngel01", 9)
    g = random.Random(17)
    zs = [(-3.45, 0.42), (-2.6, 0.82), (-1.55, 0.95), (-0.55, 0.90), (0.5, 1.0), (1.45, 0.91), (2.35, 0.74), (3.0, 0.42)]
    K = 9
    kay = [g.uniform(0.86, 1.06) for _ in range(K)]
    prof, jit = [(0, -3.5)], [None]
    for i in range(len(zs) - 1):
        (z0, r0), (z1, r1) = zs[i], zs[i + 1]
        u = [g.uniform(0.9, 1.08) for _ in range(K)]
        prof += [(3.55 * max(r0, r1 * 0.9), z0), (3.55 * (r0 + r1) / 2 * 0.98, z1 - 0.14)]
        jit += [u, u]
    prof += [(3.55 * 0.36, 3.05), (0, 3.15)]
    jit += [None, None]
    tonlar = ["D4.6", "D4.8", "D8.11", "D4.9", "D6.6", "D4.7", "D8.12", "D4.9"]

    def renk(j, i):
        if j == 0:
            return "D4.6"
        kat = (j - 1) // 2
        if kat >= 7:
            return "D4.10"
        return tonlar[kat] if (j - 1) % 2 == 0 else "D4.10"
    n.don_yuz(prof, K, renk, bicim=lambda j, i, a, r, z: (r * kay[i] * (jit[j][i] if jit[j] else 1), z + (0.30 * math.sin(a * 2 + j * 0.55) if jit[j] else 0)))
    cali_kuru(n, (0.3, -0.2, 2.95), 1.05, 5)
    n.bitir_esya(pivot="merkez", olcu=(7, 7, 7), butce=400)


@model
def KanyonKemerEngel01():
    n = Esya("KanyonKemerEngel01", 21)
    g = random.Random(31)
    xs = [-7, -5.55, -5.15, -3.4, -1.75, -1.35, 1.35, 1.75, 3.4, 5.15, 5.55, 7]
    zs = [0, 2.0, 4.0, 5.8, 7.3, 7.9, 9.6, 10.8, 12.0]
    nx, nz = len(xs), len(zs)

    def derin(x, z):
        ax = abs(x)
        if ax <= 1.4:
            return 2.0
        if z >= 7.8:
            return 1.92
        if ax >= 5.5:
            return 1.85
        if (ax == 3.4 and z <= 7.4) or z <= 5.9:
            return 0.85
        return 1.9
    V = []
    ix = {}
    for yuz in (1, -1):
        for j, z in enumerate(zs):
            for i, x in enumerate(xs):
                px = x + (g.uniform(-0.12, 0.12) if 0 < i < nx - 1 else (g.uniform(-0.35, 0.35) if 0 < j < nz - 1 else 0))
                pz = z + (g.uniform(-0.18, 0.18) if 0 < j < nz - 1 else 0)
                if j == nz - 1:
                    pz -= (0.0, 0.7, 0.2, 0.9, 0.3, 0.0, 0.5, 0.1, 0.8, 0.2, 0.6, 0.35)[i]
                d = derin(x, z)
                ix[(yuz, i, j)] = len(V)
                V.append((px, yuz * (d + (g.uniform(-0.2, 0.0) if d > 1 else g.uniform(-0.12, 0.12))), pz))
    ton = ["D4.6", "D4.8", "D4.9", "D8.12", "D6.6", "D4.7", "D4.9", "D8.13"]
    F, C = [], []
    for yuz in (1, -1):
        for j in range(nz - 1):
            for i in range(nx - 1):
                F.append((ix[(yuz, i, j)], ix[(yuz, i + 1, j)], ix[(yuz, i + 1, j + 1)], ix[(yuz, i, j + 1)]))
                xm, zm = (xs[i] + xs[i + 1]) / 2, zs[j]
                oyuk = 1.75 < abs(xm) < 5.15 and derin((-1 if xm < 0 else 1) * 3.4, zs[j + 1]) < 1
                C.append(("D4.6" if j % 2 else "D8.11") if oyuk else ton[j])
    for j in range(nz - 1):
        for i in (0, nx - 1):
            F.append((ix[(1, i, j)], ix[(1, i, j + 1)], ix[(-1, i, j + 1)], ix[(-1, i, j)]))
            C.append(ton[j])
    for i in range(nx - 1):
        for j, h in ((0, "D4.6"), (nz - 1, "D4.10")):
            F.append((ix[(1, i, j)], ix[(1, i + 1, j)], ix[(-1, i + 1, j)], ix[(-1, i, j)]))
            C.append(h)
    n.ag(V, F, lambda i: C[i])
    n.bitir_esya(pivot="merkez", olcu=(14, 4, 12), butce=500)


# ---------------------------------------------------------------- Sıcak hava balonu
@model
def SicakBalonEngel01():
    n = Esya("SicakBalonEngel01")
    prof = [(0, 2.12), (0.55, 1.95), (0.74, 2.15), (1.55, 2.8), (2.3, 3.75), (2.62, 4.6), (2.65, 4.95), (2.45, 5.85), (1.85, 6.55), (0.95, 6.9), (0, 7.0)]
    dil = ["D13.0", "D13.2", "D13.4", "D13.1"]
    n.don_yuz(prof, 16, lambda j, i: "D11.1" if j == 0 else ("D13.7" if j == 5 else ("D13.12" if j == 1 else dil[(i // 2) % 4])))
    n.don_yuz([(0.55, 6.86), (0.45, 7.02), (0, 7.04)], 8, "D13.7")
    for s in (-1, 1):
        for t in (-1, 1):
            n.boru([(s * 0.50, t * 0.50, 0.86), (s * 0.43, t * 0.43, 2.05)], 0.028, "D3.1", 4)
    n.kutu((0, 0, 0.42), (1.12, 1.12, 0.78), "D5.8", pah=0.08, konik=(1.1, 1.1))
    n.kutu((0, 0, 0.83), (1.34, 1.34, 0.13), "D5.6", pah=0.045)
    n.kutu((0, 0, 0.08), (1.2, 1.2, 0.1), "D5.6", pah=0.03)
    for i in (-1, 0, 1):
        for d in (0, 90, 180, 270):
            with n.yer((0, 0, 0), (0, 0, d)):
                n.kutu((i * 0.33, 0.590, 0.45), (0.11, 0.05, 0.62), "D5.7")
    n.kutu((0, 0, 1.55), (0.34, 0.34, 0.16), "D11.2", pah=0.03)
    n.don_yuz([(0, 1.62), (0.14, 1.72), (0.09, 1.9), (0, 2.08)], 6, ["D14.10", "D14.9", "D14.1"])
    for s in (-1, 1):
        n.boru([(s * 0.47, 0.47, 1.55), (s * 0.47, -0.47, 1.55)], 0.022, "D11.2", 3)
        n.boru([(-0.47, s * 0.47, 1.55), (0.47, s * 0.47, 1.55)], 0.022, "D11.2", 3)
    for d in (0, 90, 180):                                                   # sepette kum torbaları
        with n.yer((0, 0, 0), (0, 0, d + 45)):
            n.don_yuz([(0, 0.2), (0.13, 0.3), (0.1, 0.48), (0.03, 0.55), (0.03, 0.8)], 6, "D5.2", M=Matrix.Translation((0.86, 0, 0)))
    n.bitir_esya(pivot="merkez", olcu=(None, None, 7.0), butce=900)


# ---------------------------------------------------------------- Patron şapkası (yerel: taban z = 0, +Y ön)
ORAN = 1.057                                                                  # Sapka'nın ry / rx oranı


def bant_nokta(a_derece, z, cikinti=0.0):
    a = math.radians(a_derece)
    r = 0.0778 - (z - 0.008) * 0.05 + cikinti
    return Vector((math.cos(a) * r, math.sin(a) * r * ORAN, z))


def sapka_yeri(n):
    return n.yer(SAPKA_TABAN, (SAPKA_EGIM, 0, 0))


def siper_z(a):
    return 0.020 * math.cos(a) ** 2 + 0.004 * max(0, math.sin(a))


@model
def PatronSapkasi01():
    n = Esya("PatronSapkasi01")
    K = 18
    with sapka_yeri(n):
        prof = [(0, -0.004), (0.0735, 0.002), (0.0735, 0.008), (0.0782, 0.008), (0.0780, 0.013), (0.0762, 0.047),
                (0.0715, 0.049), (0.0712, 0.068), (0.0742, 0.112), (0.0800, 0.148), (0.0772, 0.157), (0.056, 0.161), (0, 0.159)]
        h = ["K1.1", "K4.0", "K4.4", "K4.4", "K9.10", "K4.4", "K4.0", "K4.0", "K4.1", "K4.1", "K4.0", "K4.0"]
        n.don_yuz(prof, K, h, olcek=(1, ORAN))
        V, F, C = [], [], []                                                 # kıvrık siper
        kesit = [(0.070, 0.0, 0.0085), (0.098, 0.4, 0.0065), (0.116, 0.92, 0.0075), (0.1215, 1.0, 0.0035), (0.117, 1.0, -0.001),
                 (0.070, 0.0, -0.001)]
        renk = ["K4.0", "K4.0", "K4.1", "K4.1", "K1.1", "K1.1"]
        m = len(kesit)
        for i in range(K):
            a = TAU * i / K
            for r, kz, dz in kesit:
                V.append((math.cos(a) * r, math.sin(a) * r * ORAN, siper_z(a) * kz + dz))
        for i in range(K):
            j = (i + 1) % K
            for s in range(m):
                t = (s + 1) % m
                F.append((i * m + s, j * m + s, j * m + t, i * m + t))
                C.append(renk[s])
        n.ag(V, F, lambda i: C[i])
        with n.yer(bant_nokta(180, 0.028, 0.002), (0, 0, 90)):               # solda altın toka
            for dz in (-0.015, 0.015):
                n.kutu((0, 0, dz), (0.036, 0.008, 0.007), "K4.5")
            for dx in (-0.015, 0.015):
                n.kutu((dx, 0, 0), (0.007, 0.008, 0.037), "K4.5")
    n.bitir_esya(pivot=SAPKA_TABAN, karakter=True, yumusak=38, butce=700)


def tuy(n, kok, yon, boy, en, ic, dis, uc, yan_yon=(0.85, 0.65, 0), dilim=5):
    """Ortadan hafif katlı tek tüy: sap ve iki yanda çentikli yaprak."""
    kok, yon = Vector(kok), Vector(yon).normalized()
    s = Vector(yan_yon)
    s = (s - yon * s.dot(yon)).normalized()
    nr = yon.cross(s).normalized()
    T = [0.16 + 0.84 * i / dilim for i in range(dilim + 1)]
    W = [0.34, 0.82, 1.0, 0.92, 0.66, 0.0] if dilim == 5 else [0.4, 1.0, 0.78, 0.0]
    sap = [kok + yon * boy * t - Vector((0, 0.10 * boy * t * t, 0)) for t in T]
    for yan in (-1, 1):
        V, F, C = [], [], []
        for i in range(dilim + 1):
            w = en * W[i] * (0.82 if (i == 2 and yan > 0) or (i == 3 and yan < 0) else 1.0)
            k = sap[i] + s * yan * w - yon * boy * 0.05 + nr * 0.004 * W[i]
            o = s * yan * 0.0002
            V += [sap[i] + o + nr * 0.0025, k, sap[i] + o - nr * 0.0025]
        for i in range(dilim):
            a, b = 3 * i, 3 * i + 3
            h = uc if i >= dilim - 2 else dis
            F += [(a, a + 1, b + 1, b), (a + 1, a + 2, b + 2, b + 1), (a + 2, a, b, b + 2)]
            C += [h if i % 2 == 0 or i >= dilim - 2 else ic, h, h]
        F += [(0, 2, 1), (3 * dilim, 3 * dilim + 1, 3 * dilim + 2)]
        C += [ic, uc]
        n.ag(V, F, lambda i: C[i])
    n.boru([kok] + sap[:-1], [0.0035] + [0.0032 - 0.0022 * i / dilim for i in range(dilim)], ic, 4)


@model
def SapkaAltinTuy01():
    n = Esya("SapkaAltinTuy01")
    with sapka_yeri(n):
        kok = bant_nokta(14, 0.022, 0.006)
        tuy(n, kok, (0.30, -0.34, 1.0), 0.222, 0.047, "K4.4", "K4.4", "K4.5")
        n.kure(kok, 0.012, "K11.13", 2, (0.6, 1, 1))
        n.kure(kok + Vector((0.008, 0, 0)), 0.0055, "K9.10", 1)
    n.bitir_esya(pivot=SAPKA_TABAN, karakter=True, butce=300)


@model
def SapkaUcTuy01():
    n = Esya("SapkaUcTuy01")
    with sapka_yeri(n):
        kok = bant_nokta(14, 0.022, 0.006)
        for yon, boy, dis, uc, k in (((0.55, 0.32, 0.85), 0.155, "K9.0", "K10.0", 0.008), ((0.42, -0.14, 1.0), 0.182, "K9.6", "K10.6", 0.0),
                                     ((0.22, -0.68, 0.80), 0.160, "K9.2", "K10.2", -0.008)):
            tuy(n, kok + Vector((0.001, k, 0)), yon, boy, 0.034, dis, dis, uc, dilim=3)
        n.kure(kok, 0.0135, "K4.4", 1, (0.7, 1, 1))
    n.bitir_esya(pivot=SAPKA_TABAN, karakter=True, butce=300)


@model
def SapkaKagitLeylek01():
    n = Esya("SapkaKagitLeylek01")
    with sapka_yeri(n):
        with n.yer(bant_nokta(30, 0.064, 0.022), (0, 0, -38)):
            def dilim(P, h, kal=0.0028):
                P = [Vector(p) for p in P]
                nr = (P[1] - P[0]).cross(P[2] - P[0]).normalized() * kal / 2
                k = len(P)
                V = [p + nr for p in P] + [p - nr for p in P]
                F = [tuple(range(k)), tuple(reversed(range(k, 2 * k)))] + [(i, i + k, (i + 1) % k + k, (i + 1) % k) for i in range(k)]
                n.ag(V, F, h)
            # gövde: sivri baklava (katlanmış kâğıt)
            V = [(0, 0.034, 0.004), (0, -0.036, 0.008), (0.014, -0.002, 0.004), (0, -0.002, 0.020), (-0.014, -0.002, 0.004), (0, -0.002, -0.018)]
            F = [(0, 2, 3), (0, 3, 4), (0, 4, 5), (0, 5, 2), (1, 3, 2), (1, 4, 3), (1, 5, 4), (1, 2, 5)]
            C = ["K9.0", "K10.0", "K9.10", "K9.0", "K10.0", "K9.0", "K9.10", "K9.0"]
            n.ag(V, F, lambda i: C[i])
            dilim([(0.004, 0.022, 0.010), (0.004, -0.022, 0.012), (0.042, -0.040, 0.046), (0.034, -0.006, 0.052)], "K10.0")     # sağ kanat
            dilim([(-0.004, -0.022, 0.012), (-0.004, 0.022, 0.010), (-0.034, -0.006, 0.052), (-0.042, -0.040, 0.046)], "K9.0")   # sol kanat
            dilim([(0, 0.016, 0.006), (0, 0.034, 0.004), (0, 0.052, 0.046), (0, 0.043, 0.048)], "K9.0")    # boyun
            dilim([(0, 0.042, 0.048), (0, 0.052, 0.046), (0, 0.071, 0.030)], "K9.10")                      # baş ve gaga
            dilim([(0, -0.022, 0.010), (0, -0.040, 0.008), (0, -0.059, 0.040)], "K10.0")                   # kuyruk
            for s in (-1, 1):
                n.boru([(s * 0.005, 0.0, -0.012), (s * 0.008, -0.014, -0.040)], 0.0018, "K9.10", 3)
        n.kure(bant_nokta(30, 0.040, 0.004), 0.007, "K4.4", 1)
    n.bitir_esya(pivot=SAPKA_TABAN, karakter=True, butce=300)


@model
def SapkaMonokl01():
    n = Esya("SapkaMonokl01")
    # sağ gözün önü (Storky göz merkezi yaklaşık 0.056, 0.128, 1.002)
    mer = Vector((0.072, 0.157, 1.000))
    yon = Vector((0.48, 0.88, 0.0)).normalized()
    u = yon.cross(Vector((0, 0, 1))).normalized()
    if u.x < 0:
        u = -u
    v = Vector((0, 0, 1))
    r = 0.031
    n.boru([mer + (u * math.cos(TAU * i / 14) + v * math.sin(TAU * i / 14)) * r for i in range(14)], 0.0042, "K4.4", 4, kapali=True, yukari=tuple(yon))
    for a in (0.6, 0.78):                                                    # cam parıltısı
        p = mer + (u * math.cos(TAU * a / 2 + 1.2) + v * math.sin(TAU * a / 2 + 1.2)) * r * 0.62
        n.boru([p, p + (u - v).normalized() * 0.008], 0.0014, "K3.3", 3)
    M = Matrix.Translation(SAPKA_TABAN) @ R(x=SAPKA_EGIM)
    bas = M @ bant_nokta(42, 0.022, 0.004)
    a = math.radians(30)
    kenar = M @ Vector((math.cos(a) * 0.126, math.sin(a) * 0.126 * ORAN, siper_z(a) + 0.006))
    son = mer + u * (r + 0.003) - v * 0.004
    yol = [bas, bas.lerp(kenar, 0.55) + Vector((0, 0, 0.004)), kenar, kenar + Vector((0.006, 0.006, -0.040)),
           kenar.lerp(son, 0.5) + Vector((0.020, 0.008, -0.070)), son + Vector((0.012, 0.004, -0.032)), son]
    boncuk = []
    uz = [(b - a_).length for a_, b in zip(yol, yol[1:])]
    top, adet = sum(uz), 14
    for i in range(adet):                                                    # zincir: iri halka boncuklar
        d = top * (i + 0.5) / adet
        for (p, q), l in zip(zip(yol, yol[1:]), uz):
            if d <= l:
                boncuk.append(p.lerp(q, d / l))
                break
            d -= l
    n.boru(yol, 0.0016, "K11.12", 3)
    for p in boncuk:
        V = [p + Vector(x) * 0.0052 for x in ((1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1.3), (0, 0, -1.3))]
        n.ag(V, [(0, 2, 4), (2, 1, 4), (1, 3, 4), (3, 0, 4), (2, 0, 5), (1, 2, 5), (3, 1, 5), (0, 3, 5)], "K4.5")
    n.kure(bas, 0.009, "K4.4", 1)
    n.bitir_esya(pivot=SAPKA_TABAN, karakter=True, butce=300)


# ---------------------------------------------------------------- Gece başlığı
@model
def GeceBasligi01():
    n = Esya("GeceBasligi01")
    with sapka_yeri(n):
        yol = [(0, 0, 0.004), (0, -0.006, 0.050), (-0.014, -0.018, 0.092), (-0.052, -0.032, 0.122), (-0.100, -0.044, 0.120),
               (-0.138, -0.050, 0.092), (-0.158, -0.053, 0.048), (-0.163, -0.054, 0.014)]
        rr = [0.079, 0.073, 0.058, 0.043, 0.032, 0.023, 0.015, 0.009]
        fs = n.boru(yol, rr, "K9.8", 12)
        for i in range(len(yol) - 1):
            n.boya(fs[i * 12:(i + 1) * 12], "K9.8" if i % 2 == 0 else "K9.15")
        n.boru([(math.cos(TAU * i / 11) * 0.079, math.sin(TAU * i / 11) * 0.079 * ORAN, 0.008) for i in range(11)], 0.012, "K10.8", 4, kapali=True)
        n.kure((-0.164, -0.054, -0.006), 0.027, "K9.15", 1)
    n.bitir_esya(pivot=SAPKA_TABAN, karakter=True, yumusak=45, butce=300)


# ---------------------------------------------------------------- İlan, tabela, posta kutusu
def xz(n, P, y0, y1, h, yan=None):
    """XZ düzleminde düz şekil: y0..y1 arası prizma. P: (x, z)."""
    return n.prizma(P, y1 - y0, h, eksen='y', c=(0, (y0 + y1) / 2, 0), yan=yan)


@model
def IsIlani01():
    n = Esya("IsIlani01")
    # izleyicinin sağı = -X
    xz(n, [(0.45, -0.60), (0.45, 0.60), (-0.45, 0.60), (-0.45, -0.42), (-0.27, -0.60)], 0.0, 0.014, "D5.13", yan="D5.3")
    n.ag([(-0.45, 0.014, -0.42), (-0.27, 0.014, -0.60), (-0.27, 0.055, -0.43), (-0.45, 0.0, -0.42), (-0.27, 0.0, -0.60)],
         [(0, 1, 2), (1, 0, 3, 4), (0, 2, 3), (2, 1, 4), (3, 2, 4)], "D5.5")
    xz(n, [(-0.45, 0.32), (0.45, 0.32), (0.45, 0.47), (-0.45, 0.47)], 0.012, 0.022, "D13.0", yan="D13.13")
    xz(n, [(-0.14, -0.11), (0.14, -0.11), (0.21, 0.09), (-0.21, 0.09)], 0.012, 0.024, "D5.8", yan="D5.6")      # sepet
    xz(n, [(-0.24, 0.085), (0.24, 0.085), (0.24, 0.13), (-0.24, 0.13)], 0.012, 0.030, "D5.7")
    n.boru([(0.17, 0.020, 0.12), (0.11, 0.020, 0.24), (-0.11, 0.020, 0.24), (-0.17, 0.020, 0.12)], 0.018, "D3.2", 4)
    for x in (-0.07, 0.07):
        xz(n, [(x - 0.015, -0.08), (x + 0.015, -0.08), (x + 0.018, 0.06), (x - 0.018, 0.06)], 0.022, 0.028, "D5.6")
    xz(n, [(0.22, -0.27), (-0.08, -0.27), (-0.08, -0.21), (-0.24, -0.33), (-0.08, -0.45), (-0.08, -0.39), (0.22, -0.39)], 0.012, 0.022, "D13.5")
    for x in (-0.37, 0.37):                                                    # raptiyeler
        n.kure((x, 0.035, 0.535), 0.035, "D13.2", 1, (1, 0.7, 1))
        n.silindir((x, 0.01, 0.535), (x, 0.035, 0.535), 0.012, "D11.3", 4)
    n.bitir_esya(pivot=(0, 0, 0), butce=200)


@model
def KlinikTabelasi01():
    n = Esya("KlinikTabelasi01")
    xz(n, [(-1.2, -0.56), (1.2, -0.56), (1.2, 0.56), (-1.2, 0.56)], 0.0, 0.07, "D10.3")
    n.cerceve(2.6, 1.3, [(0.0, 0.0), (0.0, 0.11), (0.04, 0.135), (0.115, 0.135), (0.14, 0.095), (0.14, 0.0)],
              ["D3.2", "D3.4", "D3.5", "D3.4", "D3.2", "D3.1"])
    # biberon (izleyicinin solu = +X)
    xz(n, [(0.76, -0.40), (0.40, -0.40), (0.35, -0.33), (0.35, 0.05), (0.42, 0.13), (0.74, 0.13), (0.81, 0.05), (0.81, -0.33)], 0.07, 0.10, "D13.7", yan="D7.2")
    xz(n, [(0.77, 0.13), (0.39, 0.13), (0.39, 0.23), (0.77, 0.23)], 0.07, 0.115, "D13.9")
    xz(n, [(0.68, 0.23), (0.48, 0.23), (0.54, 0.31), (0.51, 0.41), (0.56, 0.46), (0.60, 0.46), (0.65, 0.41), (0.62, 0.31)], 0.07, 0.105, "D5.12")
    for z in (-0.24, -0.08):
        xz(n, [(0.81, z), (0.63, z), (0.63, z + 0.04), (0.81, z + 0.04)], 0.10, 0.108, "D13.5")
    a, b = 0.12, 0.38
    arti = [(a, b), (-a, b), (-a, a), (-b, a), (-b, -a), (-a, -a), (-a, -b), (a, -b), (a, -a), (b, -a), (b, a), (a, a)]
    xz(n, [(x - 0.50, z) for x, z in arti], 0.07, 0.11, "D13.7", yan="D7.2")
    xz(n, [(x * 0.62 - 0.50, z * 0.62) for x, z in arti], 0.11, 0.125, "D13.0")
    for x, z, r in ((0.05, 0.22, 0.06),):
        xz(n, halka2(x, z, r, r, 6), 0.07, 0.092, "D13.9")
    for x in (-0.85, 0.85):                                                    # demir askılar
        n.kutu((x, 0.06, 0.67), (0.12, 0.09, 0.07), "D11.1")
        n.boru([(x, 0.06, 0.69), (x + 0.07, 0.06, 0.80), (x, 0.06, 0.90), (x - 0.07, 0.06, 0.80)], 0.022, "D11.0", 4, kapali=True, yukari=(0, 1, 0))
    n.bitir_esya(pivot=(0, 0, 0), butce=350)


@model
def KlinikPostaKutusu01():
    n = Esya("KlinikPostaKutusu01")
    n.don_yuz([(0, 0), (0.17, 0), (0.17, 0.05), (0.055, 0.12)], 8, ["D6.3", "D6.3", "D6.4"], faz=0.5)
    n.don_yuz([(0.055, 0.12), (0.045, 0.68), (0.075, 0.70), (0.075, 0.735), (0, 0.735)], 8, ["D13.7", "D13.11", "D13.11", "D13.11"], faz=0.5)
    n.kutu((0, 0, 0.90), (0.54, 0.36, 0.34), "D10.3", pah=0.025)
    n.kutu((0, 0, 0.76), (0.57, 0.39, 0.05), "D13.7", pah=0.012)
    k = 5
    kapak = [(-0.29, 1.085)] + [(-math.cos(math.pi * i / k) * 0.29, 1.085 + math.sin(math.pi * i / k) * 0.135) for i in range(1, k)] + [(0.29, 1.085)]
    with n.yer((0, -0.175, 1.064), (13, 0, 0)):                              # aralık kapak, arka kenardaki menteşeden döner
        with n.yer((0, 0.175, -1.085)):
            xz(n, kapak, -0.175, 0.215, "D13.11", yan="D9.4")
    n.kutu((0, 0.182, 0.985), (0.30, 0.012, 0.035), "D11.0")                   # ağız
    a, b = 0.028, 0.085
    arti = [(a, b), (-a, b), (-a, a), (-b, a), (-b, -a), (-a, -a), (-a, -b), (a, -b), (a, -a), (b, -a), (b, a), (a, a)]
    xz(n, halka2(0, 0.865, 0.11, 0.11, 8), 0.18, 0.19, "D13.7")
    xz(n, [(x, z * 1.0 + 0.865) for x, z in arti], 0.19, 0.198, "D13.0")
    for x, z, aci, y in ((-0.13, 1.11, 16, 0.05), (0.05, 1.135, -7, -0.01), (0.15, 1.09, -24, 0.09)):   # taşan zarflar
        with n.yer((x, y, z), (0, aci, 0)):
            n.kutu((0, 0, 0), (0.20, 0.018, 0.14), "D7.5")
            n.ag([(-0.095, 0.011, 0.066), (0, 0.011, 0.0), (0.095, 0.011, 0.066)], [(0, 1, 2)], "D5.4", kapali=False)
            n.kutu((0.058, 0.013, -0.033), (0.038, 0.006, 0.045), "D13.0")
    n.kutu((0.285, 0.02, 0.98), (0.02, 0.035, 0.19), "D11.3")                  # bayrakçık
    n.kutu((0.292, 0.075, 1.05), (0.016, 0.11, 0.07), "D13.0")
    n.bitir_esya(pivot=(0, 0, 0), olcu=(None, None, 1.3), butce=400)


# ---------------------------------------------------------------- Bebek reklam balonu
@model
def BebekBalonu01():
    n = Esya("BebekBalonu01", 12)
    R0 = 3.5
    K = 22
    lat = [-90, -74, -60, -46, -32, -18, -5, 8, 21, 34, 47, 60, 74, 90]
    prof = [(R0 * math.cos(math.radians(a)), R0 * math.sin(math.radians(a))) for a in lat]
    prof[0], prof[-1] = (0, -R0), (0, R0)

    def cilt(j, i):
        a = TAU * (i + 0.5) / K
        la = math.radians((lat[j] + lat[j + 1]) / 2)
        p = Vector((math.cos(a) * math.cos(la), math.sin(a) * math.cos(la), math.sin(la)))
        g = noise.noise(p * 1.25 + Vector((3.1, 8.4, 2.2))) - 0.30 * p.z - (0.45 if p.y > 0.45 else 0)
        for yer, r_ in (((0.55, 0.70, 0.46), 0.975), ((-0.72, 0.62, -0.30), 0.97)):       # önden de görünen iki yosun lekesi
            if p.dot(Vector(yer).normalized()) > r_:
                return "D1.10"
        if g > 0.42:
            return "D1.9"
        if g > 0.30:
            return "D1.10"
        return "D5.12" if g < 0.18 else "D10.1"
    n.don_yuz(prof, K, cilt)

    def yuzey(az, el, ic=0.0):
        a, e = math.radians(90 - az), math.radians(el)                        # az > 0: +X'e doğru
        d = Vector((math.cos(a) * math.cos(e), math.sin(a) * math.cos(e), math.sin(e)))
        return d * (R0 - ic), d

    def kubbe(az, el, rx, ry, yuk, h, ic=0.12, k=10):
        p, d = yuzey(az, el, ic)
        with n.yer(p, bak(d)):
            n.don_yuz([(1.0, 0.0), (0.82, yuk * 0.7), (0, yuk)], k, h, olcek=(rx, ry))
    for s in (-1, 1):
        kubbe(s * 23, 11, 0.62, 0.72, 0.30, "D13.7", ic=0.16)
        kubbe(s * 21.5, 10, 0.34, 0.40, 0.20, "D9.1", ic=-0.06, k=10)
        kubbe(s * 21, 10, 0.19, 0.23, 0.13, "D13.8", ic=-0.21, k=8)
        kubbe(s * 18.5, 13.5, 0.09, 0.10, 0.08, "D13.7", ic=-0.33, k=6)
        kubbe(s * 41, -13, 0.60, 0.42, 0.14, "D12.3", ic=0.07)
        pts = [yuzey(s * az, el, -0.05)[0] for az, el in ((12, 27), (22, 32), (33, 27))]
        n.boru(pts, [0.07, 0.13, 0.06], "D3.4", 5)                            # kaşlar
        p, d = yuzey(s * 93, 2, 0.15)                                          # kulaklar
        with n.yer(p, (0, 0, -s * 8)):
            n.kure((s * 0.14, 0, 0), 0.72, "D5.12", 2, (0.42, 0.72, 1.0))
            n.kure((s * 0.40, 0.08, 0), 0.40, "D12.11", 1, (0.3, 0.75, 1.0))
    p, d = yuzey(0, -4, 0.12)
    n.kure(p, 0.34, "D10.1", 2, (1.1, 0.85, 0.85))                             # burun
    # emzik
    p, d = yuzey(0, -26, 0.05)
    with n.yer(p, bak(d)):
        n.don_yuz([(1.0, 0.0), (1.0, 0.22), (0.86, 0.36), (0, 0.40)], 12, ["D13.0", "D13.11", "D13.11"], olcek=(1.05, 0.68))
        n.don_yuz([(0.36, 0.34), (0.32, 0.62), (0, 0.70)], 10, ["D13.2", "D13.2"])
        n.boru([(math.sin(TAU * i / 10) * 0.46, -0.30 + math.cos(TAU * i / 10) * 0.46, 0.66) for i in range(10)], 0.11, "D13.2", 5,
               kapali=True, yukari=(0, 0, 1))
    # tek tutam saç
    def alin(az, el, d=0.16):                                                 # alna düşen tek kıvrık tutam
        return yuzey(az, el, -d)[0]
    yol = [alin(0, 82, -0.1), alin(0, 68, 0.35), alin(10, 55, 0.40), alin(26, 46), alin(32, 53), alin(22, 60), alin(14, 55, 0.30)]
    n.boru(yol, [0.42, 0.34, 0.27, 0.21, 0.16, 0.10, 0.03], "D3.2", 4)
    n.boru([alin(0, 80, 0.0), alin(-24, 66), alin(-38, 58, 0.24)], [0.24, 0.14, 0.03], "D3.2", 4)
    # ip halkası
    zh = -4.55
    n.boru([(math.cos(TAU * i / 12) * 1.55, math.sin(TAU * i / 12) * 1.55, zh) for i in range(12)], 0.14, "D5.7", 4, kapali=True)
    for i in range(4):
        a = TAU * i / 4 + TAU / 8
        n.boru([(math.cos(a) * 1.55, math.sin(a) * 1.55, zh), (math.cos(a) * 1.9, math.sin(a) * 1.9, -2.85)], 0.06, "D5.6", 3)
        n.kure((math.cos(a) * 1.55, math.sin(a) * 1.55, zh), 0.22, "D5.6", 1)
    n.bitir_esya(pivot=(0, 0, 0), butce=1600)


# ---------------------------------------------------------------- Şamandıralar
def samandira(ad, ana, koyu, isaret):
    n = Esya(ad)
    prof = [(0, -0.6), (0.36, -0.57), (0.66, -0.2), (0.72, 0.04), (0.72, 0.2), (0.60, 0.28), (0.47, 0.75), (0.25, 1.55), (0.29, 1.58),
            (0.29, 1.68), (0, 1.70)]
    h = [koyu, koyu, koyu, "D11.1", ana, ana, "D13.7", koyu, koyu, koyu]
    n.don_yuz(prof, 10, h)
    n.silindir((0, 0, 1.68), (0, 0, 1.76), 0.045, "D11.2", 5)
    if isaret == "top":
        n.don_yuz([(0, 1.72), (0.11, 1.75), (0.16, 1.86), (0.11, 1.97), (0, 2.0)], 8, ana)
    else:
        for a in (45, -45):
            with n.yer((0, 0, 1.86), (0, a, 0)):
                n.kutu((0, 0, 0), (0.09, 0.09, 0.40), ana)
    n.bitir_esya(pivot=(0, 0, 0), butce=250)


@model
def SamandiraKirmizi01():
    samandira("SamandiraKirmizi01", "D13.0", "D13.13", "top")


@model
def SamandiraSari01():
    samandira("SamandiraSari01", "D13.2", "D13.1", "carpi")


# ---------------------------------------------------------------- Ördek yavrusu
@model
def OrdekYavrusu01():
    n = Esya("OrdekYavrusu01", 2)
    A, B = "K12.9", "K12.10"
    n.don_yuz([(0, 0.045), (0.062, 0.055), (0.088, 0.085), (0.086, 0.118), (0.062, 0.145), (0, 0.158)], 9,
              lambda j, i: B if j < 2 and i in (1, 2, 3) else A, olcek=(0.95, 1.12))
    n.don_yuz([(0, 0.135), (0.048, 0.146), (0.068, 0.180), (0.062, 0.218), (0.036, 0.242), (0, 0.250)], 9, A, M=Matrix.Translation((0, 0.050, 0)))
    n.boru([(0, -0.07, 0.11), (0, -0.108, 0.135), (0, -0.128, 0.165)], [0.038, 0.020, 0.003], A, 4)    # kuyruk
    n.ag([(-0.030, 0.108, 0.188), (0.030, 0.108, 0.188), (0, 0.108, 0.208), (0, 0.108, 0.168), (-0.018, 0.158, 0.182), (0.018, 0.158, 0.182),
          (0, 0.155, 0.190), (0, 0.150, 0.172)],
         [(0, 2, 6, 4), (2, 1, 5, 6), (1, 3, 7, 5), (3, 0, 4, 7), (4, 6, 5, 7), (0, 3, 1, 2)], "K14.1")
    for s in (-1, 1):
        n.kure((s * 0.042, 0.098, 0.207), 0.0115, "K3.0", 1)
        g = Vector((s * 0.045, 0.108, 0.212))
        n.ag([g + Vector(p) * 0.005 for p in ((1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1))],
             [(0, 2, 4), (2, 1, 4), (1, 3, 4), (3, 0, 4), (2, 0, 5), (1, 2, 5), (3, 1, 5), (0, 3, 5)], "K3.3")
        with n.yer((s * 0.082, -0.008, 0.112), (10, 0, s * 8)):                # kanat
            n.kure((0, 0, 0), 0.047, B, 1, (0.34, 1.2, 0.72))
        xs = s * 0.040
        n.boru([(xs, 0.01, 0.06), (xs, 0.012, 0.012)], 0.012, "K14.2", 4)
        n.prizma([(xs - 0.008, 0.0), (xs - 0.036, 0.062), (xs, 0.070), (xs + 0.036, 0.062), (xs + 0.008, 0.0)],
                 0.014, "K14.1", c=(0, 0, 0.007))
    n.boru([(0, 0.05, 0.245), (0.004, 0.038, 0.272), (0.008, 0.052, 0.283)], [0.011, 0.007, 0.002], A, 4)
    n.bitir_esya(pivot="taban", karakter=True, boy_z=0.28, yumusak=50, butce=350)


# ---------------------------------------------------------------- Tablo çerçevesi, kemer kapağı, X, harita
@model
def TabloCercevesi01():
    n = Esya("TabloCercevesi01")
    n.cerceve(3.0, 2.0, [(0.0, -0.07), (0.0, 0.07), (0.05, 0.11), (0.15, 0.06), (0.19, 0.085), (0.23, 0.055), (0.23, -0.07)],
              ["D3.2", "D3.4", "D3.3", "D11.10", "D11.11", "D3.2", "D3.1"])
    for x in (-1, 1):
        for z in (-1, 1):
            c = Vector((x * 1.40, 0.08, z * 0.90))
            V = [c + Vector(p) for p in ((0.13, 0, 0), (0, 0, 0.13), (-0.13, 0, 0), (0, 0, -0.13), (0, 0.09, 0), (0, -0.02, 0))]
            n.ag(V, [(i, (i + 1) % 4, 4) for i in range(4)] + [((i + 1) % 4, i, 5) for i in range(4)], "D11.11")
    for c, d in (((0, 0.09, 0.91), (0.2, 0.06)), ((0, 0.09, -0.91), (0.2, 0.06))):
        V = [Vector(c) + Vector(p) for p in ((d[0], 0, 0), (0, 0, d[1]), (-d[0], 0, 0), (0, 0, -d[1]), (0, 0.06, 0), (0, -0.02, 0))]
        n.ag(V, [(i, (i + 1) % 4, 4) for i in range(4)] + [((i + 1) % 4, i, 5) for i in range(4)], "D11.10")
    n.bitir_esya(pivot=(0, 0, 0), butce=200)


@model
def KemerKapagi01():
    n = Esya("KemerKapagi01", 3)
    k = 10
    dis = [(-3, 0), (3, 0)] + [(3 * math.cos(math.pi * i / k), 4 + 3 * math.sin(math.pi * i / k)) for i in range(k + 1)]
    with n.yer((0, 0, 0), (90, 0, 0)):                                        # yerel y -> model z, yerel z -> model -y
        n.levha(dis, [], 0.66, 0.1, "D6.7", yan="D6.6", kenar_renk="D6.8")
    ic = [(2.55, 0.5)] + [(2.55 * math.cos(math.pi * i / 7), 4 + 2.55 * math.sin(math.pi * i / 7)) for i in range(8)] + [(-2.55, 0.5)]
    n.boru([(x, 0.34, z) for x, z in ic], 1.0, "D6.9", kesit=[(-0.17, -0.06), (-0.1, 0.06), (0.1, 0.06), (0.17, -0.06)], yukari=(0, 1, 0))
    n.boru([(-2.6, 0.34, 0.5), (2.6, 0.34, 0.5)], 1.0, "D6.9", kesit=[(-0.17, -0.06), (-0.1, 0.06), (0.1, 0.06), (0.17, -0.06)], yukari=(0, 1, 0))
    # nota: iki sekizlik, izleyicinin soldan sağa = +X'ten -X'e
    for x, z in ((0.80, 2.35), (-0.75, 2.75)):
        P = []
        for i in range(10):
            a = TAU * i / 10
            px, pz = math.cos(a) * 0.55, math.sin(a) * 0.40
            P.append((x + px * 0.92 + pz * 0.39, z - px * 0.39 + pz * 0.92))
        n.prizma(P, 0.16, "D11.10", eksen='y', c=(0, 0.40, 0), yan="D11.9")
        xz(n, [(x - 0.52, z + 0.05), (x - 0.30, z + 0.05), (x - 0.30, z + 2.15), (x - 0.52, z + 2.15)], 0.33, 0.47, "D11.10", yan="D11.9")
    xz(n, [(0.50, 4.20), (0.50, 4.66), (-1.27, 5.12), (-1.27, 4.66)], 0.33, 0.49, "D11.11", yan="D11.9")
    n.bitir_esya(pivot=(0, 0, 0), olcu=(6, None, 7), butce=300)


@model
def BuyukX01():
    n = Esya("BuyukX01", 8)
    g = random.Random(44)
    w = 0.62
    # X'in dış hattı: 4 kol, her kenarda ara noktalar
    a, L = math.radians(45), 3.2
    P = []
    for q in range(4):
        d = Vector((math.cos(a + q * math.pi / 2), math.sin(a + q * math.pi / 2)))
        s = Vector((-d.y, d.x))
        P += [d * w - s * w, d * (L * 0.55) - s * w * 0.95, d * (L * 0.84) - s * w * 1.05, d * L - s * w * 0.55, d * (L * 1.05), d * L + s * w * 0.62,
              d * (L * 0.80) + s * w * 0.95, d * (L * 0.52) + s * w * 1.02]
    P = [(p.x + g.uniform(-0.10, 0.10), p.y + g.uniform(-0.10, 0.10)) for p in P]
    k = len(P)
    m = max(abs(c) for p in P for c in p)
    P = [(x * 2.5 / m, y * 2.5 / m) for x, y in P]
    V = [(x, y, 0.0) for x, y in P] + [(x * 0.975, y * 0.975, 0.12 + g.uniform(-0.015, 0.0)) for x, y in P]
    F = [(i, (i + 1) % k, (i + 1) % k + k, i + k) for i in range(k)] + [tuple(range(k, 2 * k))]
    n.ag(V, F, lambda i: ("D13.0", "D12.9", "D13.0")[i % 3] if i < k else "D13.0", kapali=False)
    n.bitir_esya(pivot=(0, 0, 0), olcu=(5, 5, 0.12), butce=120)


@model
def HaritaParcasi01():
    n = Esya("HaritaParcasi01", 5)
    dis = [(0.80, -0.52), (0.72, -0.16), (0.80, 0.18), (0.70, 0.55), (0.36, 0.48), (0.04, 0.60), (-0.34, 0.50), (-0.72, 0.58),
           (-0.66, 0.20), (-0.80, -0.08), (-0.70, -0.55), (-0.24, -0.47), (0.12, -0.60), (0.48, -0.50)]
    k = len(dis)

    def y_(x, z):                                                             # kâğıdın dalgası ve kıvrık köşeler
        return 0.05 * math.sin(x * 3.2) + 0.20 * max(0, abs(x) + abs(z) - 0.95) ** 1.3
    ic = [(x * 0.87, z * 0.84) for x, z in dis]
    V, F, C = [], [], []
    for yuz, t in ((1, 0.012), (-1, -0.012)):
        b = len(V)
        V += [(x, y_(x, z) + t, z) for x, z in dis] + [(x, y_(x, z) + t, z) for x, z in ic] + [(0, t + y_(0, 0), 0)]
        for i in range(k):
            j = (i + 1) % k
            F.append((b + i, b + j, b + k + j, b + k + i))
            C.append("D3.1" if i % 3 == 0 else "D4.2")
            F.append((b + k + i, b + k + j, b + 2 * k))
            C.append(("D5.3" if i % 4 else "D5.2") if yuz > 0 else "D5.2")
    for i in range(k):
        j = (i + 1) % k
        F.append((i, 2 * k + 1 + i, 2 * k + 1 + j, j))
        C.append("D3.0")
    n.ag(V, F, lambda i: C[i])

    def cizgi(a, b, w, h):
        a, b = Vector(a), Vector(b)
        d = (b - a).normalized()
        s = Vector((-d.y, d.x)) * w / 2
        P = [a - s, b - s, b + s, a + s]
        n.ag([(p.x, y_(p.x, p.y) + 0.034, p.y) for p in P], [(0, 3, 2, 1)], h, kapali=False)
    yol = [(0.56, -0.32), (0.34, -0.12), (0.10, -0.16), (-0.08, 0.05), (-0.12, 0.24), (-0.30, 0.25)]
    for a, b in zip(yol, yol[1:]):
        a, b = Vector(a), Vector(b)
        cizgi(a.lerp(b, 0.12), a.lerp(b, 0.72), 0.055, "D3.1")
    for s in (-1, 1):
        cizgi((-0.46 - 0.12, 0.22 - s * 0.12), (-0.46 + 0.12, 0.22 + s * 0.12), 0.07, "D13.0")
    xz(n, [(0.38, 0.14), (0.22, 0.14), (0.30, 0.34)], y_(0.3, 0.2) + 0.008, y_(0.3, 0.2) + 0.03, "D1.2")
    n.bitir_esya(pivot="merkez", olcu=(1.6, None, None), butce=150)


def uret(adlar=()):
    for ad, f in URET.items():
        if not adlar or ad in adlar:
            try:
                f()
            except Exception:
                print("HATA", ad)
                traceback.print_exc()


if "--" in sys.argv:
    uret([a for a in sys.argv[sys.argv.index("--") + 1:] if not a.startswith("--")])
