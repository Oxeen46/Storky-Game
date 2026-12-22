# Storky · Kalite kiti (Oturum 26): ayrıntılı eşya, doğa, yapı ve tekne modelleri için yardımcılar.
#
# Arka planda kullanılır (canlı Blender oturumuna dokunmaz):
#   blender -b --factory-startup -P <betik.py> -- [model adları]
# Betik:
#   exec(open(r"...\Kaynak\Blender\KaliteKiti.py", encoding="utf-8").read())
#   n = Nesne("Fici01")
#   n.torna([(0.3, 0), (0.36, 0.45), (0.3, 0.9)], "D3.3")
#   n.bitir("Dekor")
#
# Kurallar: renk yalnızca paletten ("D3.3" = Palet_Dunya satır 3 sütun 3; liste verilirse tohumlu
# rastgele seçilir). Model +Y'ye bakar, pivot tabanın ortası. Her parça kendi yönünü kendisi doğru
# kurar; bitişte topluca normal hesaplanmaz (eski kitte ters dönen camların sebebi buydu).
# Hareket edecek parça n.parca("Ad", pivot) ile ayrı nesne olur; pivotu dönme noktasıdır.

import bpy, bmesh, math, os, random, sys, traceback
from mathutils import Vector, Matrix, Euler, noise

KOK = r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game"
DOKU = os.path.join(KOK, "UnityProject", "Assets", "_Game", "Textures")
CIKTI = r"C:\Users\SafaMaras\Documents\Others\Storky-Others\YeniVarliklar"
TARIH = "2026-12-22"
ONIZLE = "--onizlemesiz" not in sys.argv


# ---------------------------------------------------------------- Palet
def hucre_uv(ad):
    sat, sut = ad[1:].split(".")
    return ((int(sut) * 16 + 8) / 256.0, 1.0 - (int(sat) * 16 + 8) / 256.0)


def palet_materyali(dosya="Palet_Dunya.png", ad="Dunya"):
    mat = bpy.data.materials.get(ad)
    if mat:
        return mat
    mat = bpy.data.materials.new(ad)
    mat.use_nodes = True
    nt = mat.node_tree
    nt.nodes.clear()
    out = nt.nodes.new("ShaderNodeOutputMaterial")
    b = nt.nodes.new("ShaderNodeBsdfPrincipled")
    t = nt.nodes.new("ShaderNodeTexImage")
    t.image = bpy.data.images.load(os.path.join(DOKU, dosya), check_existing=True)
    t.interpolation = 'Closest'
    nt.links.new(t.outputs[0], b.inputs["Base Color"])
    nt.links.new(b.outputs[0], out.inputs[0])
    b.inputs["Roughness"].default_value = 0.9
    mat.use_backface_culling = True      # ters yüz önizlemede delik görünür (Unity'deki gibi)
    return mat


def aile(sat, a, b):
    return [f"D{sat}.{i}" for i in range(a, b + 1)]


def R(x=0, y=0, z=0):
    return Euler((math.radians(x), math.radians(y), math.radians(z))).to_matrix().to_4x4()


# ---------------------------------------------------------------- Nesne
class Nesne:
    def __init__(self, ad, tohum=1):
        bpy.ops.wm.read_homefile(use_empty=True, use_factory_startup=True)
        self.ad = ad
        self.rng = random.Random(tohum)
        self.parcalar = {}
        self.sira = []
        self.T = Matrix.Identity(4)
        self.yigin = []
        self.carp = []
        self.parca(ad, (0, 0, 0))

    # ---------------------------------------------- parça ve yer
    def parca(self, ad, pivot=(0, 0, 0)):
        """Bundan sonraki geometri bu parçaya gider. Koordinatlar yine model uzayındadır."""
        if ad not in self.parcalar:
            bm = bmesh.new()
            bm.loops.layers.uv.new("UVMap")
            self.parcalar[ad] = (bm, Vector(pivot))
            self.sira.append(ad)
        self.bm = self.parcalar[ad][0]
        self.uv = self.bm.loops.layers.uv.active
        return self

    def govde(self):
        return self.parca(self.ad)

    def yer(self, konum=(0, 0, 0), don=(0, 0, 0), olcek=1.0):
        """with n.yer((x,y,z), (rx,ry,rz)): içindeki her şey bu yere kurulur."""
        n = self
        S = Matrix.Diagonal((*((olcek,) * 3 if isinstance(olcek, (int, float)) else olcek), 1))
        M = Matrix.Translation(Vector(konum)) @ R(*don) @ S

        class _Y:
            def __enter__(s):
                n.yigin.append(n.T.copy())
                n.T = n.T @ M
                return n

            def __exit__(s, *a):
                n.T = n.yigin.pop()
        return _Y()

    # ---------------------------------------------- iç
    def _renk(self, h):
        return self.rng.choice(h) if isinstance(h, (list, tuple)) else h

    def boya(self, yuzler, h):
        uv = hucre_uv(self._renk(h))
        for f in yuzler:
            for l in f.loops:
                l[self.uv].uv = uv

    def _koy(self, vs, yuzler, M=None):
        M = self.T if M is None else self.T @ M
        for v in vs:
            v.co = M @ v.co
        if M.determinant() < 0:
            bmesh.ops.reverse_faces(self.bm, faces=yuzler)
        for f in yuzler:
            f.normal_update()
        return yuzler

    # ---------------------------------------------- temel biçimler
    def ag(self, noktalar, yuzler, h, M=None, kapali=True):
        """Serbest mesh. kapali=True ise normaller dışa hesaplanır; değilse sıra korunur (CCW dışa).
        h: renk, rastgele liste (bütün parça tek renk) ya da f(yüz no) -> renk."""
        vs = [self.bm.verts.new(p) for p in noktalar]
        fs = []
        renk = None if callable(h) else self._renk(h)
        for i, y in enumerate(yuzler):
            f = self.bm.faces.new([vs[k] for k in y])
            self.boya([f], h(i) if renk is None else renk)
            fs.append(f)
        if kapali:
            bmesh.ops.recalc_face_normals(self.bm, faces=fs)
        return self._koy(vs, fs, M)

    def kutu(self, c, b, h, don=(0, 0, 0), pah=0.0, ust=None, alt=True, konik=None):
        """Merkezi c, boyutu b olan kutu. pah: kenar kırma (m). ust: üst yüz rengi.
        konik=(sx, sy): üst yüzün alta oranı. alt=False: alt yüz silinir."""
        r = bmesh.ops.create_cube(self.bm, size=1.0)
        vs = r["verts"]
        for v in vs:
            s = konik if (konik and v.co.z > 0) else (1, 1)
            v.co = Vector((v.co.x * b[0] * s[0], v.co.y * b[1] * s[1], v.co.z * b[2]))
        if pah > 0:
            kenar = list({e for v in vs for e in v.link_edges})
            q = bmesh.ops.bevel(self.bm, geom=kenar, offset=min(pah, min(b) * 0.45), segments=1,
                                affect='EDGES', profile=0.5)
            vs = list({v for f in q["faces"] for v in f.verts} | {v for v in vs if v.is_valid})
        fs = list({f for v in vs for f in v.link_faces})
        for f in fs:
            f.normal_update()
        self.boya(fs, self._renk(h))
        if ust:
            self.boya([f for f in fs if f.normal.z > 0.9], ust)
        if not alt:
            sil = [f for f in fs if f.normal.z < -0.5]
            bmesh.ops.delete(self.bm, geom=sil, context='FACES_ONLY')
            fs = [f for f in fs if f.is_valid]
        return self._koy(vs, fs, Matrix.Translation(Vector(c)) @ R(*don))

    def torna(self, profil, h, kenar=12, c=(0, 0, 0), don=(0, 0, 0), kapak=(True, True), olcek=(1, 1),
              faz=0.0, acik=False, ic=False):
        """Profil [(yarıçap, z), ...] z ekseni çevresinde döner. h: tek renk ya da dilim başına liste
        (len = len(profil)-1). Aşağıdan yukarı giden profil dışa bakar; yukarıdan aşağı giden içe bakar.
        acik=True: uçlarda kapak yok."""
        hal = []
        yeni = []
        for r, z in profil:
            if r < 1e-5:
                v = self.bm.verts.new((0, 0, z))
                hal.append([v])
                yeni.append(v)
            else:
                k = []
                for i in range(kenar):
                    a = 2 * math.pi * (i + faz) / kenar
                    v = self.bm.verts.new((math.cos(a) * r * olcek[0], math.sin(a) * r * olcek[1], z))
                    k.append(v)
                    yeni.append(v)
                hal.append(k)
        fs = []
        dilim = isinstance(h, list) and len(h) == len(profil) - 1 and len(h) > 0
        tek = None if dilim else self._renk(h)
        for j in range(len(hal) - 1):
            A, B = hal[j], hal[j + 1]
            renk = h[j] if dilim else tek
            for i in range(kenar):
                i2 = (i + 1) % kenar
                if len(A) == 1 and len(B) == 1:
                    break
                if len(A) == 1:
                    f = self.bm.faces.new((A[0], B[i2], B[i]))
                elif len(B) == 1:
                    f = self.bm.faces.new((A[i], A[i2], B[0]))
                else:
                    f = self.bm.faces.new((A[i], A[i2], B[i2], B[i]))
                self.boya([f], renk)
                fs.append(f)
        if not acik:
            ilk, son = (h[0], h[-1]) if dilim else (tek, tek)
            if kapak[0] and len(hal[0]) > 1:
                f = self.bm.faces.new(list(reversed(hal[0])))
                self.boya([f], ilk)
                fs.append(f)
            if kapak[1] and len(hal[-1]) > 1:
                f = self.bm.faces.new(hal[-1])
                self.boya([f], son)
                fs.append(f)
        return self._koy(yeni, fs, Matrix.Translation(Vector(c)) @ R(*don))

    def halka(self, r0, r1, z0, z1, h, kenar=16, c=(0, 0, 0), don=(0, 0, 0)):
        """Dikdörtgen kesitli kapalı halka (çember, jant)."""
        return self.torna([(r0, z1), (r0, z0), (r1, z0), (r1, z1), (r0, z1)], h, kenar, c, don, acik=True)

    def silindir(self, a, b, r, h, kenar=8, r2=None, kapak=(True, True)):
        """a noktasından b noktasına silindir / kesik koni."""
        a, b = Vector(a), Vector(b)
        d = b - a
        M = Matrix.Translation(a) @ d.to_track_quat('Z', 'Y').to_matrix().to_4x4()
        eski = self.T
        self.T = self.T @ M
        fs = self.torna([(r, 0), (r if r2 is None else r2, d.length)], h, kenar, kapak=kapak)
        self.T = eski
        return fs

    def boru(self, noktalar, r, h, kenar=6, kapali=False, kapak=True, kesit=None, yukari=None):
        """Noktalar boyunca süpürülen boru. r: sayı ya da nokta başına liste.
        kesit: [(u, v), ...] verilirse yuvarlak yerine bu kesit süpürülür (u yatay, v yukarı)."""
        P = [Vector(p) for p in noktalar]
        n = len(P)
        rs = r if isinstance(r, (list, tuple)) else [r] * n
        hal, yeni = [], []
        onceki = None
        for i in range(n):
            if kapali:
                t = (P[(i + 1) % n] - P[i - 1]).normalized()
            else:
                t = (P[min(i + 1, n - 1)] - P[max(i - 1, 0)]).normalized()
            if onceki is None or yukari:
                yu = Vector(yukari) if yukari else (Vector((0, 0, 1)) if abs(t.z) < 0.95 else Vector((0, 1, 0)))
                v = (yu - t * yu.dot(t)).normalized()
            else:
                v = (onceki - t * onceki.dot(t)).normalized()
            onceki = v
            u = t.cross(v).normalized()
            k = []
            if kesit:
                for (ku, kv) in kesit:
                    k.append(self.bm.verts.new(P[i] + u * ku * rs[i] + v * kv * rs[i]))
            else:
                for j in range(kenar):
                    a = 2 * math.pi * (j + 0.5) / kenar
                    k.append(self.bm.verts.new(P[i] + (u * math.cos(a) + v * math.sin(a)) * rs[i]))
            hal.append(k)
            yeni += k
        m = len(hal[0])
        fs = []
        for i in range(n if kapali else n - 1):
            A, B = hal[i], hal[(i + 1) % n]
            for j in range(m):
                j2 = (j + 1) % m
                fs.append(self.bm.faces.new((A[j], A[j2], B[j2], B[j])))
        if not kapali and kapak:
            fs.append(self.bm.faces.new(list(reversed(hal[0]))))
            fs.append(self.bm.faces.new(hal[-1]))
        bmesh.ops.recalc_face_normals(self.bm, faces=fs)
        self.boya(fs, h)
        return self._koy(yeni, fs)

    def prizma(self, cokgen, d, h, eksen='z', c=(0, 0, 0), don=(0, 0, 0), yan=None, pah=0.0):
        """2B çokgeni d kalınlığında uzatır. eksen 'z': çokgen XY; 'y': çokgen XZ; 'x': çokgen YZ.
        Kalınlık merkezlenir. yan: kenar rengi."""
        if eksen == 'z':
            E = Matrix.Identity(4)
        elif eksen == 'y':
            E = Matrix(((1, 0, 0, 0), (0, 0, 1, 0), (0, 1, 0, 0), (0, 0, 0, 1)))
        else:
            E = Matrix(((0, 0, 1, 0), (1, 0, 0, 0), (0, 1, 0, 0), (0, 0, 0, 1)))
        al = [self.bm.verts.new(E @ Vector((x, y, -d / 2))) for x, y in cokgen]
        us = [self.bm.verts.new(E @ Vector((x, y, d / 2))) for x, y in cokgen]
        k = len(cokgen)
        A = self.bm.faces.new(list(reversed(al)))
        U = self.bm.faces.new(us)
        Y = [self.bm.faces.new((al[i], al[(i + 1) % k], us[(i + 1) % k], us[i])) for i in range(k)]
        fs = [A, U] + Y
        bmesh.ops.recalc_face_normals(self.bm, faces=fs)
        self.boya([A, U], self._renk(h))
        self.boya(Y, yan or h)
        vs = al + us
        if pah > 0:
            kenar = list(set(A.edges) | set(U.edges))
            q = bmesh.ops.bevel(self.bm, geom=kenar, offset=pah, segments=1, affect='EDGES', profile=0.5)
            vs = list({v for v in vs if v.is_valid} | {v for f in q["faces"] for v in f.verts})
            fs = list({f for v in vs for f in v.link_faces})
        return self._koy(vs, fs, Matrix.Translation(Vector(c)) @ R(*don))

    def kure(self, c, r, h, bol=2, olcek=(1, 1, 1), don=(0, 0, 0), bozul=0.0):
        q = bmesh.ops.create_icosphere(self.bm, subdivisions=bol, radius=1.0)
        vs = q["verts"]
        fs = list({f for v in vs for f in v.link_faces})
        o = Vector((self.rng.random() * 50, self.rng.random() * 50, 0))
        for v in vs:
            k = 1 + (noise.noise(v.co * 1.7 + o) * bozul if bozul else 0)
            v.co = Vector((v.co.x * r * olcek[0], v.co.y * r * olcek[1], v.co.z * r * olcek[2])) * k
        self.boya(fs, h)
        return self._koy(vs, fs, Matrix.Translation(Vector(c)) @ R(*don))

    def yaprak(self, P, h, alt=None, kal=0.012):
        """İnce, iki yüzü de görünen katı levha (yaprak, bez). P: çokgen noktaları."""
        P = [Vector(p) for p in P]
        n = Vector((0, 0, 0))
        for i in range(len(P)):
            n += P[i].cross(P[(i + 1) % len(P)])
        if n.length < 1e-9:
            return []
        n.normalize()
        if kal <= 0.012:
            kal = 0.003
        us = [self.bm.verts.new(p + n * kal / 2) for p in P]
        al = [self.bm.verts.new(p - n * kal / 2) for p in P]
        k = len(P)
        U = self.bm.faces.new(us)
        A = self.bm.faces.new(list(reversed(al)))
        # küçük yaprağın kenar kalınlığı görünmez; kenar yüzleri konmaz (üçgen sayısı dörtte bire iner)
        Y = [] if kal <= 0.012 else [self.bm.faces.new((al[i], al[(i + 1) % k], us[(i + 1) % k], us[i])) for i in range(k)]
        fs = [U, A] + Y
        renk = self._renk(h)
        self.boya(fs, renk)
        if alt:
            self.boya([A], alt)
        return self._koy(us + al, fs)

    def bez(self, izgara, h, kal=0.02):
        """Izgara [[nokta, ...], ...] üzerinden iki yüzlü bez. h: renk ya da f(i, j) -> renk."""
        ni, nj = len(izgara), len(izgara[0])
        G = [[Vector(p) for p in s] for s in izgara]
        N = [[None] * nj for _ in range(ni)]
        for i in range(ni):
            for j in range(nj):
                a = G[min(i + 1, ni - 1)][j] - G[max(i - 1, 0)][j]
                b = G[i][min(j + 1, nj - 1)] - G[i][max(j - 1, 0)]
                n = a.cross(b)
                N[i][j] = n.normalized() if n.length > 1e-9 else Vector((0, 0, 1))
        us = [[self.bm.verts.new(G[i][j] + N[i][j] * kal / 2) for j in range(nj)] for i in range(ni)]
        al = [[self.bm.verts.new(G[i][j] - N[i][j] * kal / 2) for j in range(nj)] for i in range(ni)]
        fs = []
        tek = None if callable(h) else self._renk(h)

        def ekle(vs, i, j):
            f = self.bm.faces.new(vs)
            self.boya([f], h(i, j) if tek is None else tek)
            fs.append(f)
        for i in range(ni - 1):
            for j in range(nj - 1):
                ekle([us[i][j], us[i + 1][j], us[i + 1][j + 1], us[i][j + 1]], i, j)
                ekle([al[i][j], al[i][j + 1], al[i + 1][j + 1], al[i + 1][j]], i, j)
        for i in range(ni - 1):
            ekle([us[i][0], al[i][0], al[i + 1][0], us[i + 1][0]], i, 0)
            ekle([us[i][-1], us[i + 1][-1], al[i + 1][-1], al[i][-1]], i, nj - 2)
        for j in range(nj - 1):
            ekle([us[0][j], us[0][j + 1], al[0][j + 1], al[0][j]], 0, j)
            ekle([us[-1][j], al[-1][j], al[-1][j + 1], us[-1][j + 1]], ni - 2, j)
        bmesh.ops.recalc_face_normals(self.bm, faces=fs)
        return self._koy([v for s in us + al for v in s], fs)

    def kaya(self, c, boyut, h, tohum=0, kes=7, bol=3, alt_duz=True, don=(0, 0, 0), katman=0, kesik=(0.60, 0.86)):
        """İri fasetli kaya: kürenin rastgele düzlemlerle yontulması. h: koyudan açığa renk listesi
        (alt koyu, üst açık). katman>0: renk yatay katmanlarla değişir (katman sayısı)."""
        g = random.Random(tohum)
        q = bmesh.ops.create_icosphere(self.bm, subdivisions=bol, radius=1.0)
        vs = q["verts"]
        duz = [(Vector((g.uniform(-1, 1), g.uniform(-1, 1), g.uniform(-0.5, 1))).normalized(), g.uniform(*kesik))
               for _ in range(kes)]
        for v in vs:
            for n, d in duz:
                k = v.co.dot(n)
                if k > d:
                    v.co -= n * (k - d)
            if alt_duz and v.co.z < -0.35:
                v.co.z = -0.35
        fs = list({f for v in vs for f in v.link_faces})
        ed = list({e for f in fs for e in f.edges})
        bmesh.ops.dissolve_limit(self.bm, angle_limit=math.radians(9), verts=vs, edges=ed)
        vs = [v for v in vs if v.is_valid]
        fs = list({f for v in vs for f in v.link_faces})
        zmin, zmax = min(v.co.z for v in vs), max(v.co.z for v in vs)
        for v in vs:
            v.co = Vector((v.co.x * boyut[0] / 1.6, v.co.y * boyut[1] / 1.6,
                           (v.co.z - zmin) / (zmax - zmin) * boyut[2]))
        for f in fs:
            f.normal_update()
            z = f.calc_center_median().z / boyut[2]
            k = z * 0.5 + max(f.normal.z, 0) * 0.5 + g.uniform(-0.06, 0.06)
            if katman:
                k = (z * katman + g.uniform(-0.04, 0.04)) % 1.0
            self.boya([f], h[max(0, min(len(h) - 1, int(k * len(h))))] if isinstance(h, list) else h)
        if alt_duz:
            sil = [f for f in fs if f.normal.z < -0.95]
            bmesh.ops.delete(self.bm, geom=sil, context='FACES_ONLY')
            fs = [f for f in fs if f.is_valid]
        return self._koy(vs, fs, Matrix.Translation(Vector(c)) @ R(*don))

    # ---------------------------------------------- sık kullanılan parçalar
    def bicim(self, f):
        """with n.bicim(lambda p: ...): blok içinde eklenen her köşenin yeri sonradan f ile değiştirilir
        (daralan kule, düz duvarı yuvarlak kuleye bükme, kemerli köprü...)."""
        n = self

        class _B:
            def __enter__(s):
                s.bm = n.bm
                s.once = set(n.bm.verts)
                return n

            def __exit__(s, *a):
                for v in s.bm.verts:
                    if v not in s.once:
                        v.co = f(v.co.copy())
        return _B()

    def tas(self, x, y, z, w, h, c, renk, pah=0.04):
        """Duvar yüzünden (XZ düzlemi, dışı +Y) c kadar çıkan tek taş: ön yüz ve dört eğik kenar (10 üçgen)."""
        a, b = w / 2, h / 2
        p = min(pah, a * 0.5, b * 0.5)
        P = [(x - a, y, z - b), (x + a, y, z - b), (x + a, y, z + b), (x - a, y, z + b),
             (x - a + p, y + c, z - b + p), (x + a - p, y + c, z - b + p), (x + a - p, y + c, z + b - p), (x - a + p, y + c, z + b - p)]
        return self.ag(P, [(5, 4, 7, 6), (1, 0, 4, 5), (2, 1, 5, 6), (3, 2, 6, 7), (0, 3, 7, 4)], renk, kapali=False)

    def tas_duvar(self, x0, x1, z0, z1, y, h, tas=(0.6, 0.3), cikinti=0.05, derz=0.03, tohum=1, bosluk=None,
                  pah=0.035, seyrek=1.0):
        """XZ düzleminde (dış yüz +Y, y konumunda) sıra sıra taşlar. bosluk(x, z, w, h) True ise o taş konmaz.
        Taşların arkasında derz rengini veren düz duvar olmalı."""
        g = random.Random(tohum)
        sat = max(1, round((z1 - z0) / tas[1]))
        dz = (z1 - z0) / sat
        for s in range(sat):
            x = x0
            ilk = True
            while x < x1 - 1e-4:
                w = tas[0] * g.uniform(0.7, 1.35)
                if ilk and s % 2:
                    w *= 0.5
                ilk = False
                if x1 - (x + w) < tas[0] * 0.45:
                    w = x1 - x
                cx, cz = x + w / 2, z0 + (s + 0.5) * dz
                if not (bosluk and bosluk(cx, cz, w, dz)) and g.random() <= seyrek:
                    self.tas(cx, y, cz, w - derz, dz - derz, cikinti * g.uniform(0.7, 1.3), self._renk(h), pah)
                x += w

    def duvar(self, x0, x1, z0, z1, delikler, renk, derin=0.3, cam="D11.13", ic=None, y=0.0, pervaz=None):
        """Delikli duvar yüzü (XZ düzlemi, dışı +Y). delikler: [(x, z, w, h, kemerli), ...]; x merkez, z alt.
        Kemerli delikte h kemerin tepesine kadardır. Deliğin içi derin kadar içeri döner, dibinde cam yüzeyi olur
        (cam=None: açık kalır). Böylece pencereler gerçekten gömülü durur."""
        pervaz = pervaz or renk
        xs = sorted({x0, x1} | {round(v, 5) for d in delikler for v in (d[0] - d[2] / 2, d[0] + d[2] / 2)})
        zs = sorted({z0, z1} | {round(v, 5) for d in delikler for v in (d[1], d[1] + d[3])})
        xs = [v for v in xs if x0 - 1e-6 <= v <= x1 + 1e-6]
        zs = [v for v in zs if z0 - 1e-6 <= v <= z1 + 1e-6]
        P, Y = [], []
        ix = {}

        def v(a, b):
            if (a, b) not in ix:
                ix[(a, b)] = len(P)
                P.append((xs[a], y, zs[b]))
            return ix[(a, b)]
        for a in range(len(xs) - 1):
            for b in range(len(zs) - 1):
                cx, cz = (xs[a] + xs[a + 1]) / 2, (zs[b] + zs[b + 1]) / 2
                if any(abs(cx - d[0]) < d[2] / 2 and d[1] < cz < d[1] + d[3] for d in delikler):
                    continue
                Y.append((v(a + 1, b), v(a, b), v(a, b + 1), v(a + 1, b + 1)))
        self.ag(P, Y, renk, kapali=False)
        for d in delikler:
            x, z, w, h = d[:4]
            kemer = len(d) > 4 and d[4]
            r = w / 2
            if kemer:
                K = [(x - math.cos(math.pi * i / 10) * r, z + h - r + math.sin(math.pi * i / 10) * r) for i in range(11)]
                cev = [(x - r, z)] + K + [(x + r, z)]
                # kemer üstündeki köşe dolguları
                for s in (0, 1):
                    kk = K[:6] if s == 0 else K[5:]
                    kose = (x - r, z + h) if s == 0 else (x + r, z + h)
                    Q = [(kose[0], y, kose[1])] + [(a, y, b) for a, b in kk]
                    for i in range(1, len(Q) - 1):
                        self.ag([Q[0], Q[i], Q[i + 1]], [(2, 1, 0)], renk, kapali=False)
            else:
                cev = [(x - r, z), (x - r, z + h), (x + r, z + h), (x + r, z)]
            k = len(cev)
            Q = [(a, y, b) for a, b in cev] + [(a, y - derin, b) for a, b in cev]
            self.ag(Q, [(i, (i + 1) % k, (i + 1) % k + k, i + k) for i in range(k if cam or z > z0 + 0.01 else k - 1)],
                    pervaz, kapali=False)
            if cam:
                c = cam(x, z) if callable(cam) else cam
                self.ag([(a, y - derin, b) for a, b in cev], [tuple(range(k))], c, kapali=False)

    def kiremit(self, A, B, C, D, sira, gen, h, e=0.07, dalga=0.0):
        """Kiremit kaplı çatı yüzü. A, B: saçak (soldan sağa, dışarıdan bakınca); D, C: A ve B'nin üstündeki
        mahya uçları. Her sıra bir öncekinin üstüne e kadar biner; kiremitler gen genişliğinde, tonları değişir."""
        A, B, C, D = (Vector(p) for p in (A, B, C, D))
        u = (B - A).normalized()
        nrm = (B - A).cross(D - A).normalized()
        g = self.rng
        P, Y, K = [], [], []

        def L(t):
            return A.lerp(D, t), B.lerp(C, t)
        for j in range(sira):
            a0, b0 = L(j / sira)
            a1, b1 = L(min(1.0, (j + 1.06) / sira))
            s0, s1 = (a0 - A).dot(u), (b0 - A).dot(u)
            t0, t1 = (a1 - A).dot(u), (b1 - A).dot(u)
            v0 = a0 - u * s0
            v1 = a1 - u * t0
            m = max(1, round((s1 - s0) / gen))
            kenar = [s0 + (s1 - s0) * (i + (0.5 if j % 2 else 0)) / m for i in range(m + (0 if j % 2 else 1))]
            if j % 2:
                kenar = [s0] + kenar + [s1]
            for i in range(len(kenar) - 1):
                x0, x1 = kenar[i], kenar[i + 1]
                if x1 - x0 < 1e-3:
                    continue
                y0, y1 = min(max(x0, t0), t1), min(max(x1, t0), t1)
                q = len(P)
                P += [v0 + u * x0, v0 + u * x1, v0 + u * x0 + nrm * e, v0 + u * x1 + nrm * e, v1 + u * y1 + nrm * 0.005, v1 + u * y0 + nrm * 0.005]
                c = g.choice(h)
                Y.append((q, q + 1, q + 3, q + 2))
                K.append(c)
                Y.append((q + 2, q + 3, q + 4, q + 5) if y1 - y0 > 1e-4 else (q + 2, q + 3, q + 4))
                K.append(c)
        return self.ag(P, Y, lambda i: K[i], kapali=False)

    def mahya(self, noktalar, r, h, adim=0.5):
        """Mahya ve köşe kiremitleri: çizgi boyunca dizilen yarım yuvarlak parçalar."""
        for a, b in zip(noktalar, noktalar[1:]):
            a, b = Vector(a), Vector(b)
            m = max(1, round((b - a).length / adim))
            for i in range(m):
                p, q = a.lerp(b, i / m), a.lerp(b, min(1, (i + 1.12) / m))
                self.silindir(p, q, r * 1.08, h, 6, r2=r * 0.9)

    def kirma_kiremit(self, W, D, z, egim, h, sacak=0.6, gen=0.55, boy=0.6, c=(0, 0), mahya=None, e=0.07):
        """W x D gövdeye dört yana eğimli kiremit çatı; saçak altı ve mahya kiremitleriyle. Mahya yüksekliğini döner."""
        w, d = W / 2 + sacak, D / 2 + sacak
        m = min(w, d)
        zt = z + m * egim
        rx, ry = w - m, d - m
        X, Y = c
        K = [(X + w, Y + d, z), (X - w, Y + d, z), (X - w, Y - d, z), (X + w, Y - d, z)]
        T = [(X + rx, Y + ry, zt), (X - rx, Y + ry, zt), (X - rx, Y - ry, zt), (X + rx, Y - ry, zt)]
        sira = max(2, round(m * math.sqrt(1 + egim * egim) / boy))
        for i in range(4):
            self.kiremit(K[i], K[(i + 1) % 4], T[(i + 1) % 4], T[i], sira, gen, h, e)
        self.ag(K, [(3, 2, 1, 0)], "D7.2", kapali=False)
        mh = mahya or h[0]
        for i in range(4):
            a, b = Vector(K[i]), Vector(T[i])
            self.mahya([a + Vector((0, 0, e * 0.7)), b + Vector((0, 0, e * 0.7))], 0.11, mh, boy)
        if rx > 0.05:
            self.mahya([T[0], T[1]], 0.13, mh, boy)
        if ry > 0.05:
            self.mahya([T[0], T[3]], 0.13, mh, boy)
        return zt

    def cicek(self, c, r, tac, gobek="D12.0", yaprak=5, don=(0, 0, 0), kat=1):
        """Taç yapraklı çiçek; yukarı bakar, don ile eğilir."""
        with self.yer(c, don):
            for k in range(kat):
                rr = r * (1 - 0.35 * k)
                for i in range(yaprak):
                    a = 2 * math.pi * (i + 0.5 * k) / yaprak
                    d, s = Vector((math.cos(a), math.sin(a), 0)), Vector((-math.sin(a), math.cos(a), 0))
                    z = r * 0.12 * k
                    w = rr * math.sin(math.pi / yaprak) * 1.05
                    self.yaprak([d * rr * 0.15 + Vector((0, 0, z)), d * rr * 0.6 - s * w + Vector((0, 0, z + r * 0.16)),
                                 d * rr + Vector((0, 0, z + r * 0.22)), d * rr * 0.6 + s * w + Vector((0, 0, z + r * 0.16))],
                                tac, kal=r * 0.07)
            self.kure((0, 0, r * 0.14 + r * 0.1 * kat), r * 0.26, gobek, bol=1, olcek=(1, 1, 0.7))

    def yaprak_dal(self, a, yon, boy, gen, h, egim=0.35, kal=0.012):
        """Gövdeden çıkan, ucu sarkan tek yaprak (iki dilim, ortadan katlı)."""
        a, d = Vector(a), Vector(yon).normalized()
        s = d.cross(Vector((0, 0, 1)))
        s = s.normalized() if s.length > 1e-4 else Vector((1, 0, 0))
        o = a + d * boy * 0.5
        u = a + d * boy - Vector((0, 0, boy * egim))
        up = Vector((0, 0, gen * 0.28))
        self.yaprak([a, o - s * gen / 2 + up, u], h, kal=kal)
        self.yaprak([a, u, o + s * gen / 2 + up], h, kal=kal)

    # ---------------------------------------------- hazır modeller
    def mesh_ekle(self, pl, M=None):
        """_mesh_oku çıktısını (noktalar, yüzler, uv'ler) bu parçaya koyar; boyası korunur."""
        P, Y, U = pl
        vs = [self.bm.verts.new(p) for p in P]
        fs = []
        for y, u in zip(Y, U):
            try:
                f = self.bm.faces.new([vs[k] for k in y])
            except ValueError:
                continue
            for l, q in zip(f.loops, u):
                l[self.uv].uv = q
            fs.append(f)
        return self._koy(vs, fs, M)

    def esya(self, ad, konum=(0, 0, 0), don=(0, 0, 0), olcek=1.0):
        """Ortak meyve-sebze setinden bir parça (Domates, KirmiziElma, Portakal...). Pivot tabanın ortası."""
        if not SET:
            for k, (P, Y, U) in fbx_oku(MEYVE_SETI).items():
                mx = [(min(p[i] for p in P) + max(p[i] for p in P)) / 2 for i in (0, 1)]
                z = min(p[2] for p in P)
                SET[k] = ([(p[0] - mx[0], p[1] - mx[1], p[2] - z) for p in P], Y, U)
        with self.yer(konum, don, olcek):
            return self.mesh_ekle(SET[ad])

    def fbx(self, yol, carpisma=True, atla=()):
        """Eski bir modeli bu nesneye yükler (çarpışma mesh'i de gelir). Düzeltme işlerinde kullanılır."""
        for ad, pl in fbx_oku(yol).items():
            if ad.endswith("_Carpisma"):
                if carpisma:
                    self.carp.append(("m", pl))
            elif ad not in atla:
                self.mesh_ekle(pl)
        return self

    def adalar(self):
        """Parçadaki birbirine bağlı yüz öbekleri: [(yüzler, alt köşe, üst köşe), ...]"""
        kalan = set(self.bm.faces)
        cik = []
        while kalan:
            ilk = kalan.pop()
            o, y = [ilk], [ilk]
            while y:
                f = y.pop()
                for e in f.edges:
                    for g in e.link_faces:
                        if g in kalan:
                            kalan.discard(g)
                            o.append(g)
                            y.append(g)
            P = [v.co for f in o for v in f.verts]
            cik.append((o, Vector([min(p[i] for p in P) for i in range(3)]), Vector([max(p[i] for p in P) for i in range(3)])))
        return cik

    def kes(self, co, no):
        """Bu parçanın tamamını düzlem boyunca keser; renk sınırı üçgen dişi bırakmadan temiz olur."""
        bm = self.bm
        bmesh.ops.bisect_plane(bm, geom=list(bm.verts) + list(bm.edges) + list(bm.faces), plane_co=Vector(co),
                               plane_no=Vector(no), dist=1e-4)

    def sil(self, yuzler):
        bmesh.ops.delete(self.bm, geom=list(yuzler), context='FACES')

    # ---------------------------------------------- çarpışma
    def c_kutu(self, c, b, don=(0, 0, 0)):
        self.carp.append(("k", Vector(c), Vector(b), don))

    def c_kabuk(self, P):
        self.carp.append(("h", [Vector(p) for p in P]))

    def c_silindir(self, c, r, z, kenar=8):
        """Tabanı c'de, z yükseklikte dışbükey silindir."""
        c = Vector(c)
        self.c_kabuk([c + Vector((math.cos(2 * math.pi * i / kenar) * r, math.sin(2 * math.pi * i / kenar) * r, k))
                      for i in range(kenar) for k in (0, z)])

    # ---------------------------------------------- bitiş
    def bitir(self, grup, gorunus=None, leylek=None, zemin=True):
        objs = []
        mat = palet_materyali()
        tri = 0
        for ad in self.sira:
            bm, pivot = self.parcalar[ad]
            bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
            bad = [f for f in bm.faces if f.calc_area() < 2e-8 or min(e.calc_length() for e in f.edges) < 1e-5]
            if bad:
                bmesh.ops.delete(bm, geom=bad, context='FACES')
            tek = [v for v in bm.verts if not v.link_faces]
            if tek:
                bmesh.ops.delete(bm, geom=tek, context='VERTS')
            bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
            bmesh.ops.translate(bm, vec=-pivot, verts=bm.verts)
            me = bpy.data.meshes.new(ad)
            bm.to_mesh(me)
            bm.free()
            me.materials.append(mat)
            me.polygons.foreach_set("use_smooth", [False] * len(me.polygons))
            o = bpy.data.objects.new(ad, me)
            o.location = pivot
            bpy.context.scene.collection.objects.link(o)
            me.calc_loop_triangles()
            tri += len(me.loop_triangles)
            objs.append(o)
        bpy.context.view_layer.update()
        if self.carp:
            objs.append(carpisma_kur(self.ad, self.carp))
        return teslim(self.ad, objs, grup, tri, gorunus, leylek, zemin)


MEYVE_SETI = os.path.join(os.path.dirname(CIKTI), "Varliklar", "MeyveSebzeSeti", "2026-12-09_MeyveSebzeSeti_Elle.fbx")
SET = {}


def fbx_oku(yol):
    """FBX'teki mesh'ler: {ad: (noktalar, yüzler, yüz başına uv listesi)}; koordinatlar dünya uzayında."""
    once = set(bpy.data.objects)
    mat0 = {m.name for m in bpy.data.materials}
    bpy.ops.import_scene.fbx(filepath=yol)
    bpy.context.view_layer.update()
    yeni = [o for o in bpy.data.objects if o not in once]
    cik = {}
    for o in yeni:
        if o.type != 'MESH':
            continue
        me = o.data
        uv = me.uv_layers.active.data if me.uv_layers else None
        P = [tuple(o.matrix_world @ v.co) for v in me.vertices]
        cik[o.name.split(".")[0]] = (P, [tuple(f.vertices) for f in me.polygons],
                                     [[tuple(uv[i].uv) if uv else (0, 0) for i in f.loop_indices] for f in me.polygons])
    for o in yeni:
        bpy.data.objects.remove(o, do_unlink=True)
    for m in list(bpy.data.materials):       # FBX'in dokusuz "Dunya" materyali bizimkinin yerine geçmesin
        if m.name not in mat0:
            bpy.data.materials.remove(m)
    return cik


def carpisma_kur(ad, carp):
    cb = bmesh.new()
    for c in carp:
        if c[0] == "m":
            vs = [cb.verts.new(p) for p in c[1][0]]
            for y in c[1][1]:
                try:
                    cb.faces.new([vs[k] for k in y])
                except ValueError:
                    pass
        elif c[0] == "k":
            q = bmesh.ops.create_cube(cb, size=1.0)
            M = Matrix.Translation(c[1]) @ R(*c[3]) @ Matrix.Diagonal((*c[2], 1))
            bmesh.ops.transform(cb, matrix=M, verts=q["verts"])
        else:
            vs = [cb.verts.new(p) for p in c[1]]
            bmesh.ops.convex_hull(cb, input=vs)
            bos = [v for v in vs if v.is_valid and not v.link_faces]
            bmesh.ops.delete(cb, geom=bos, context='VERTS')
    cm = bpy.data.meshes.new(ad + "_Carpisma")
    cb.to_mesh(cm)
    cb.free()
    co = bpy.data.objects.new(ad + "_Carpisma", cm)
    bpy.context.scene.collection.objects.link(co)
    co.display_type = 'WIRE'
    co.hide_render = True
    return co


# ---------------------------------------------------------------- Teslim ve önizleme
YUKARI_ISIK = False                                                       # True: ince bitki yüzleri yukarı bakıyormuş gibi ışık alır


def yukari_isiklandir(objs):
    """Yan yüzlerin normali yukarı yatırılır: güneşi arkadan alan başaklar gri-yeşile dönmez (Oturum 37)."""
    for o in objs:
        if o.name.endswith("_Carpisma"):
            continue
        me = o.data
        N = [None] * len(me.loops)
        for f in me.polygons:
            v = Vector((f.normal.x * 0.3, f.normal.y * 0.3, 1.0)).normalized()
            for i in f.loop_indices:
                N[i] = v
        me.normals_split_custom_set(N)


def teslim(ad, objs, grup, tri, gorunus=None, leylek=None, zemin=True):
    kl = os.path.join(CIKTI, grup)
    os.makedirs(kl, exist_ok=True)
    os.makedirs(os.path.join(CIKTI, "_Blend"), exist_ok=True)
    taban = os.path.join(kl, f"{TARIH}_{ad}")
    bpy.context.preferences.filepaths.save_version = 0
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(CIKTI, "_Blend", f"{TARIH}_{ad}.blend"), compress=True)
    if YUKARI_ISIK:
        yukari_isiklandir(objs)
    for o in bpy.context.scene.objects:
        o.select_set(o in objs)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.export_scene.fbx(filepath=taban + ".fbx", use_selection=True, apply_scale_options='FBX_SCALE_ALL',
                             axis_forward='-Z', axis_up='Y', bake_space_transform=True, add_leaf_bones=False,
                             mesh_smooth_type='FACE', use_triangles=True, path_mode='STRIP', object_types={'MESH'})
    P = [o.matrix_world @ Vector(c) for o in objs if not o.name.endswith("_Carpisma") for c in o.bound_box]
    mn = Vector([min(p[i] for p in P) for i in range(3)])
    mx = Vector([max(p[i] for p in P) for i in range(3)])
    b = mx - mn
    print(f"SONUC {grup}/{ad}: ucgen={tri} boyut={b.x:.2f}x{b.y:.2f}x{b.z:.2f} taban={mn.z:.2f} parca={len(objs)}")
    if ONIZLE:
        onizle(taban + "_Onizleme.png", mn, mx, gorunus, leylek, zemin)
    return objs


def _leylek(konum):
    yol = os.path.join(KOK, "UnityProject", "Assets", "_Game", "Models", "Karakterler", "Storky.fbx")
    once = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=yol)
    yeni = [o for o in bpy.data.objects if o not in once]
    mat = palet_materyali("Palet_Karakter.png", "Karakter")
    for o in yeni:
        if o.type == 'MESH':
            if any(k in o.name for k in ("Kundak", "Sapka", "Tuy")):
                o.hide_render = True
            o.data.materials.clear()
            o.data.materials.append(mat)
        if o.parent is None:
            o.matrix_world = Matrix.Translation(Vector(konum)) @ R(z=90) @ o.matrix_world
    return yeni


def onizle(yol, mn, mx, gorunus=None, leylek=None, zemin=True, boy=560):
    """Üç açı yan yana: ön köşe, arka köşe, ön. gorunus: [(yön, yakınlık[, hedef]), ...]"""
    import numpy as np
    sc = bpy.context.scene
    for motor in ('BLENDER_EEVEE', 'BLENDER_EEVEE_NEXT'):
        try:
            sc.render.engine = motor
            break
        except TypeError:
            pass
    sc.render.resolution_x = boy
    sc.render.resolution_y = boy
    sc.view_settings.view_transform = 'Standard'
    try:
        sc.eevee.taa_render_samples = 24
        sc.eevee.use_raytracing = True
    except Exception:
        pass
    w = bpy.data.worlds.new("W")
    sc.world = w
    w.use_nodes = True
    bg = next(n for n in w.node_tree.nodes if n.type == "BACKGROUND")
    bg.inputs[0].default_value = (0.66, 0.78, 0.92, 1)
    bg.inputs[1].default_value = 0.75
    L = bpy.data.lights.new("Gunes", 'SUN')
    L.energy = 3.4
    L.color = (1, 0.95, 0.86)
    L.angle = math.radians(2)
    gun = bpy.data.objects.new("Gunes", L)
    sc.collection.objects.link(gun)
    gun.rotation_euler = (math.radians(48), 0, math.radians(150))
    mer, r = (mn + mx) / 2, (mx - mn).length / 2
    if zemin:
        bpy.ops.mesh.primitive_plane_add(size=r * 60, location=(mer.x, mer.y, (0 if mn.z < 0 else mn.z) - 0.002))
        z = bpy.context.object
        zm = bpy.data.materials.new("Zemin")
        zm.use_nodes = True
        bs = next(n for n in zm.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
        bs.inputs["Base Color"].default_value = (0.30, 0.42, 0.22, 1) if zemin is True else zemin
        bs.inputs["Roughness"].default_value = 1
        z.data.materials.append(zm)
    b = mx - mn
    if leylek is None:
        leylek = max(b) < 14
    kus = []
    if leylek:                           # boy kıyası için yalnızca son karede görünür
        kus = _leylek((mx.x + 0.35 + max(b) * 0.06, mer.y, 0))
        gizli = {o.name for o in kus if o.hide_render}
        for o in kus:
            o.hide_render = True
    cd = bpy.data.cameras.new("Kam")
    cd.lens = 60
    cd.clip_end = 8000
    cam = bpy.data.objects.new("Kam", cd)
    sc.collection.objects.link(cam)
    sc.camera = cam
    gorunus = gorunus or [((0.8, 1, 0.45), 1), ((-1, -0.75, 0.6), 1), ((0.15, 1, 0.12), 1)]
    A = []
    for i, g in enumerate(gorunus):
        d = Vector(g[0]).normalized()
        if kus and i == len(gorunus) - 1:
            for o in kus:
                o.hide_render = o.name in gizli
            mer = (mn + Vector((mx.x + 0.8, mx.y, max(mx.z, 1.1)))) / 2
            r = max(r, (Vector((mx.x + 0.8, mx.y, max(mx.z, 1.1))) - mn).length / 2)
        hedef = Vector(g[2]) if len(g) > 2 else mer
        cam.location = hedef + d * r * 3.45 / g[1]
        cam.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler()
        p = yol.replace(".png", f"_{i}.png")
        sc.render.filepath = p
        bpy.ops.render.render(write_still=True)
        im = bpy.data.images.load(p)
        A.append(np.array(im.pixels[:], np.float32).reshape(boy, boy, 4))
        os.remove(p)
    K = np.concatenate(A, 1)
    out = bpy.data.images.new("K", K.shape[1], boy)
    out.pixels.foreach_set(K.ravel())
    out.filepath_raw = yol
    out.file_format = 'PNG'
    out.save()


def kolaj(dosyalar, cikti, sutun=2, gen=840, yuk=280):
    """Önizlemeleri tek kontrol resminde toplar (soldan sağa, yukarıdan aşağı)."""
    import numpy as np
    sat = -(-len(dosyalar) // sutun)
    C = np.ones((sat * yuk, sutun * gen, 4), np.float32)
    for i, d in enumerate(dosyalar):
        im = bpy.data.images.load(d)
        w, h = im.size
        s = min(gen / w, yuk / h)
        im.scale(int(w * s), int(h * s))
        w, h = im.size
        a = np.array(im.pixels[:], np.float32).reshape(h, w, 4)
        x, y = i % sutun * gen, (sat - 1 - i // sutun) * yuk
        C[y:y + h, x:x + w] = a
    r = bpy.data.images.new("r", C.shape[1], C.shape[0])
    r.pixels.foreach_set(C.ravel())
    r.filepath_raw = cikti
    r.file_format = 'PNG'
    r.save()


# ---------------------------------------------------------------- Betik düzeni
URET = {}


def model(f):
    """@model ile işaretlenen her fonksiyon bir model üretir; adı modelin adıdır."""
    URET[f.__name__] = f
    return f


def calistir():
    ist = [a for a in (sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []) if not a.startswith("--")]
    for ad, f in URET.items():
        if not ist or ad in ist:
            try:
                f()
            except Exception:
                print("HATA", ad)
                traceback.print_exc()
