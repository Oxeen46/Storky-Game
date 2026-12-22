# Storky · Yapı kiti (elle modellenen bina, makine ve dekor için ortak yardımcılar)
#
# Arka planda kullanım (canlı oturuma dokunmaz):
#   blender -b --factory-startup -P <model_betigi.py>
# Model betiği başta şunu yapar:
#   exec(open(r"...\Kaynak\Blender\YapiKiti.py", encoding="utf-8").read())
#   m = Model("BelediyeBinasi01", palet="dunya")
#   m.kutu((0, 0, 3), (30, 20, 6), "D7.3")      # merkez, boyut (m), hücre
#   ...
#   m.bitir(klasor, tarih)                        # .blend, .fbx, önizleme PNG
# Hücre adı: "D7.3" = Palet_Dunya satır 7 sütun 3; "K6.2" = Palet_Karakter.
# Renk yalnızca paletten gelir (MODEL_STANDARDI bölüm 7). Model +Y'ye bakar (ön yüz +Y),
# pivot tabanın ortasında (bölüm 3). Bütün parçalar tek mesh'te birleşir, düz gölgeli.

import bpy, bmesh, math, os
from mathutils import Vector, Matrix

KIT_KOK = r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game"
KIT_DOKU = os.path.join(KIT_KOK, "UnityProject", "Assets", "_Game", "Textures")


# ---------------------------------------------------------------- Hücre ve UV
def hucre_uv(ad):
    """'D7.3' -> (palet harfi, (u, v)) hücre merkezi."""
    p = ad[0]
    sat, sut = ad[1:].split(".")
    sat, sut = int(sat), int(sut)
    return p, ((sut * 16 + 8) / 256.0, 1.0 - (sat * 16 + 8) / 256.0)


# ---------------------------------------------------------------- Sahne
def sahne_temizle():
    for o in list(bpy.data.objects):
        bpy.data.objects.remove(o, do_unlink=True)
    for m in list(bpy.data.meshes):
        bpy.data.meshes.remove(m)
    sc = bpy.context.scene
    sc.unit_settings.system = 'METRIC'
    sc.unit_settings.scale_length = 1.0


def palet_materyali(palet):
    ad = "Dunya" if palet == "dunya" else "Karakter"
    dosya = "Palet_Dunya.png" if palet == "dunya" else "Palet_Karakter.png"
    mat = bpy.data.materials.get(ad) or bpy.data.materials.new(ad)
    mat.use_nodes = True
    nt = mat.node_tree
    for n in list(nt.nodes):
        nt.nodes.remove(n)
    out = nt.nodes.new("ShaderNodeOutputMaterial")
    bsdf = nt.nodes.new("ShaderNodeBsdfPrincipled")
    tex = nt.nodes.new("ShaderNodeTexImage")
    tex.image = bpy.data.images.load(os.path.join(KIT_DOKU, dosya), check_existing=True)
    tex.interpolation = 'Closest'
    nt.links.new(tex.outputs[0], bsdf.inputs[0])
    nt.links.new(bsdf.outputs[0], out.inputs[0])
    for i in bsdf.inputs:
        if i.name == "Roughness":
            i.default_value = 0.9
    return mat


# ---------------------------------------------------------------- Model
class Model:
    def __init__(self, ad, palet="dunya"):
        sahne_temizle()
        self.ad = ad
        self.palet = palet
        self.bm = bmesh.new()
        self.uv = self.bm.loops.layers.uv.new("UVMap")
        self.carp = []          # çarpışma kutuları: (merkez, boyut, dönüş_z)

    # -------------------------------------------------- iç yardımcılar
    def _boya(self, yuzler, hucre):
        _, (u, v) = hucre_uv(hucre)
        for f in yuzler:
            for l in f.loops:
                l[self.uv].uv = (u, v)

    def _donustur(self, geom_v, merkez, don_z=0.0, don_x=0.0, don_y=0.0):
        M = (Matrix.Translation(Vector(merkez)) @ Matrix.Rotation(don_z, 4, 'Z')
             @ Matrix.Rotation(don_y, 4, 'Y') @ Matrix.Rotation(don_x, 4, 'X'))
        bmesh.ops.transform(self.bm, matrix=M, verts=geom_v)

    def _yeni_yuzler(self, once):
        return [f for f in self.bm.faces if f.index == -1 or f not in once]

    # -------------------------------------------------- temel parçalar
    def kutu(self, merkez, boyut, hucre, don_z=0.0, alt=False, ust=True, hucreler=None, don_x=0.0):
        """Eksen hizalı kutu (don_z ile döner). alt=False ise zemindeki alt yüz silinir.
        hucreler: {'ust': h, 'yan': h, 'on': h} gibi yüze göre farklı hücre."""
        r = bmesh.ops.create_cube(self.bm, size=1.0)
        vs = r["verts"]
        bmesh.ops.scale(self.bm, vec=Vector(boyut), verts=vs)
        yuzler = list({f for v in vs for f in v.link_faces})
        silinecek = []
        for f in yuzler:
            n = f.normal
            if n.z < -0.9 and not alt:
                silinecek.append(f)
            elif n.z > 0.9 and not ust:
                silinecek.append(f)
        kalan = [f for f in yuzler if f not in silinecek]
        bmesh.ops.delete(self.bm, geom=silinecek, context='FACES_ONLY')
        self._boya(kalan, hucre)
        if hucreler:
            for f in kalan:
                n = f.normal
                if "ust" in hucreler and n.z > 0.9:
                    self._boya([f], hucreler["ust"])
                elif "on" in hucreler and n.y > 0.9:
                    self._boya([f], hucreler["on"])
                elif "yan" in hucreler and abs(n.z) < 0.1:
                    self._boya([f], hucreler["yan"])
        self._donustur(vs, merkez, don_z, don_x)
        return kalan

    def silindir(self, merkez, yaricap, yukseklik, hucre, kenar=8, don_x=0.0, don_y=0.0,
                 don_z=0.0, ust_yaricap=None, kapak=True, ust_hucre=None):
        """Merkez tabanın ortası değil, silindirin ortası. ust_yaricap ile koni/kesik koni."""
        r2 = yaricap if ust_yaricap is None else ust_yaricap
        r = bmesh.ops.create_cone(self.bm, cap_ends=kapak, cap_tris=False, segments=kenar,
                                  radius1=yaricap, radius2=max(r2, 0.0001), depth=yukseklik)
        vs = r["verts"]
        yuzler = list({f for v in vs for f in v.link_faces})
        self._boya(yuzler, hucre)
        if ust_hucre:
            self._boya([f for f in yuzler if f.normal.z > 0.9], ust_hucre)
        self._donustur(vs, merkez, don_z, don_x, don_y)
        return yuzler

    def kure(self, merkez, yaricap, hucre, bolum=1, olcek=(1, 1, 1)):
        r = bmesh.ops.create_icosphere(self.bm, subdivisions=bolum, radius=yaricap)
        vs = r["verts"]
        bmesh.ops.scale(self.bm, vec=Vector(olcek), verts=vs)
        yuzler = list({f for v in vs for f in v.link_faces})
        self._boya(yuzler, hucre)
        self._donustur(vs, merkez)
        return yuzler

    def cokgen_prizma(self, noktalar, z0, z1, hucre, ust_hucre=None, alt=False):
        """XY düzleminde dışbükey/içbükey çokgeni z0..z1 arası yükseltir (saat yönü tersine)."""
        alt_v = [self.bm.verts.new((x, y, z0)) for x, y in noktalar]
        ust_v = [self.bm.verts.new((x, y, z1)) for x, y in noktalar]
        yuzler = []
        n = len(noktalar)
        for i in range(n):
            j = (i + 1) % n
            yuzler.append(self.bm.faces.new((alt_v[i], alt_v[j], ust_v[j], ust_v[i])))
        yuzler.append(self.bm.faces.new(ust_v))
        if alt:
            yuzler.append(self.bm.faces.new(list(reversed(alt_v))))
        self._boya(yuzler, hucre)
        if ust_hucre:
            self._boya([yuzler[n]], ust_hucre)
        return yuzler

    # -------------------------------------------------- çatılar
    def kirma_cati(self, merkez, gen, der, yuk, hucre, sacak=0.6, mahya_orani=0.35):
        """Dört yöne eğimli kırma çatı. merkez: çatının taban ortası (saçak seviyesi)."""
        cx, cy, cz = merkez
        g, d = gen / 2 + sacak, der / 2 + sacak
        if gen >= der:
            mx, my = g - d * (1 - mahya_orani * 0) , 0
            mx = max(g - d, 0.0)
            ust = [self.bm.verts.new((cx - mx, cy, cz + yuk)), self.bm.verts.new((cx + mx, cy, cz + yuk))]
        else:
            my = max(d - g, 0.0)
            ust = [self.bm.verts.new((cx, cy - my, cz + yuk)), self.bm.verts.new((cx, cy + my, cz + yuk))]
        a = [self.bm.verts.new((cx - g, cy - d, cz)), self.bm.verts.new((cx + g, cy - d, cz)),
             self.bm.verts.new((cx + g, cy + d, cz)), self.bm.verts.new((cx - g, cy + d, cz))]
        y = []
        if gen >= der:
            y.append(self.bm.faces.new((a[0], a[1], ust[1], ust[0])))
            y.append(self.bm.faces.new((a[2], a[3], ust[0], ust[1])))
            y.append(self.bm.faces.new((a[1], a[2], ust[1])))
            y.append(self.bm.faces.new((a[3], a[0], ust[0])))
        else:
            y.append(self.bm.faces.new((a[1], a[2], ust[1], ust[0])))
            y.append(self.bm.faces.new((a[3], a[0], ust[0], ust[1])))
            y.append(self.bm.faces.new((a[0], a[1], ust[0])))
            y.append(self.bm.faces.new((a[2], a[3], ust[1])))
        y.append(self.bm.faces.new(list(reversed(a))))   # saçak altı
        self._boya(y, hucre)
        bmesh.ops.recalc_face_normals(self.bm, faces=y)
        return y

    def bes_cati(self, merkez, gen, der, yuk, hucre, sacak=0.5, yon="x", alin_hucre=None,
                 alin_derinlik=0.0):
        """Beşik (iki yöne eğimli) çatı; mahya yon eksenine paralel. Alınlıklar kapalı."""
        cx, cy, cz = merkez
        if yon == "x":
            L, W = gen / 2 + sacak, der / 2 + sacak
            p = lambda s, t, h: (cx + s, cy + t, cz + h)
        else:
            L, W = der / 2 + sacak, gen / 2 + sacak
            p = lambda s, t, h: (cx + t, cy + s, cz + h)
        v = [self.bm.verts.new(p(-L, -W, 0)), self.bm.verts.new(p(L, -W, 0)),
             self.bm.verts.new(p(L, W, 0)), self.bm.verts.new(p(-L, W, 0)),
             self.bm.verts.new(p(-L, 0, yuk)), self.bm.verts.new(p(L, 0, yuk))]
        y = [self.bm.faces.new((v[0], v[1], v[5], v[4])), self.bm.faces.new((v[2], v[3], v[4], v[5])),
             self.bm.faces.new((v[1], v[2], v[5])), self.bm.faces.new((v[3], v[0], v[4])),
             self.bm.faces.new((v[3], v[2], v[1], v[0]))]
        bmesh.ops.recalc_face_normals(self.bm, faces=y)
        self._boya(y, hucre)
        if alin_hucre:
            self._boya(y[2:4], alin_hucre)
        return y

    def piramit_cati(self, merkez, gen, der, yuk, hucre, sacak=0.4):
        return self.kirma_cati(merkez, min(gen, der) + 0.0001, min(gen, der), yuk, hucre, sacak) \
            if abs(gen - der) < 1e-3 else self.kirma_cati(merkez, gen, der, yuk, hucre, sacak)

    # -------------------------------------------------- pencere ve kapı (ortak kit)
    def pencere(self, duvar_nokta, yon, gen, yuk, cerceve="D9.2", cam="D11.13",
                kemer=False, kepenk=None, denizlik="D7.4", ayrac=None, parilti=None, cita=False):
        """Duvar yüzeyine opak pencere: dışa çıkan çerçeve, hafif geride koyu cam,
        orta kayıt, denizlik; istenirse iki kanat kepenk. yon: duvarın dış normali
        ('+x','-x','+y','-y'). duvar_nokta: pencerenin duvar yüzeyindeki alt-orta noktası.
        Camın arkası duvardır; içerisi hiçbir açıdan görünmez."""
        x, y, z = duvar_nokta
        aci = {"+y": 0.0, "-y": math.pi, "+x": -math.pi / 2, "-x": math.pi / 2}[yon]
        R = Matrix.Rotation(aci, 3, 'Z')
        def P(dx, dn, dz):  # dx: duvar boyunca, dn: dışa, dz: yukarı
            return Vector((x, y, z)) + R @ Vector((dx, dn, dz))
        t = 0.12            # çerçeve kalınlığı
        c = 0.10            # çerçevenin duvardan çıkışı
        # cam: duvardan 0.03 önde, çerçevenin içinde -> içe gömük görünür
        self._levha(P(0, 0.03, yuk / 2), gen - t, yuk - t, aci, cam)
        if ayrac is None:
            ayrac = not kepenk
        if ayrac:
            self._kutu_r(P(0, c / 2, yuk / 2), (0.06, c, yuk - t), aci, cerceve)
            self._kutu_r(P(0, c / 2, yuk * 0.62), (gen - t, c, 0.06), aci, cerceve)
        # parıltıyı Dunya.shader çizer (Oturum 37); istenirse sol üst köşeye açık leke konur
        if parilti:
            self._levha(P(-gen * 0.22, 0.035, yuk * 0.80), gen * 0.16, yuk * 0.14, aci, parilti)
        # çerçeve
        self._kutu_r(P(0, c / 2, yuk - t / 2), (gen, c, t), aci, cerceve)
        self._kutu_r(P(-gen / 2 + t / 2, c / 2, yuk / 2), (t, c, yuk), aci, cerceve)
        self._kutu_r(P(gen / 2 - t / 2, c / 2, yuk / 2), (t, c, yuk), aci, cerceve)
        self._kutu_r(P(0, c / 2, t / 2), (gen, c, t), aci, cerceve)
        if kemer:
            # yarım daire başlık: 5 parçalı kemer çerçeve + koyu dolgu
            n = 4
            r = gen / 2
            for i in range(n):
                a0 = math.pi * i / n
                a1 = math.pi * (i + 1) / n
                am = (a0 + a1) / 2
                px = -math.cos(am) * (r - t / 2)
                pz = yuk + math.sin(am) * (r - t / 2)
                uz = 2 * r * math.sin(math.pi / n / 2) + 0.02
                self._kutu_r(P(px, c / 2, pz), (uz, c, t), aci, cerceve, don_y=(am - math.pi / 2))
            nokt = [(-(r - t) * math.cos(math.pi * i / n), yuk + (r - t) * math.sin(math.pi * i / n))
                    for i in range(n + 1)]
            vs = [self.bm.verts.new(P(px, 0.03, pz)) for px, pz in nokt]
            f = self.bm.faces.new(vs if True else vs)
            f.normal_update()
            if f.normal.dot(R @ Vector((0, 1, 0))) < 0:
                f.normal_flip()
            self._boya([f], cam)
        if denizlik:
            self._kutu_r(P(0, 0.12, -0.06), (gen + 0.2, 0.24, 0.12), aci, denizlik)
        if kepenk:
            kg = gen / 2
            for s in (-1, 1):
                self._kutu_r(P(s * (gen / 2 + kg / 2 + 0.02), 0.05, yuk / 2), (kg, 0.08, yuk), aci, kepenk)
                for k in (range(3) if cita else ()):
                    self._kutu_r(P(s * (gen / 2 + kg / 2 + 0.02), 0.10, yuk * (0.25 + 0.25 * k)),
                                 (kg * 0.8, 0.03, 0.05), aci, cerceve)

    def kapi(self, duvar_nokta, yon, gen=1.0, yuk=2.1, kanat="D3.3", kasa="D9.1", kemer=False,
             cift=False, tokmak="D11.10"):
        x, y, z = duvar_nokta
        aci = {"+y": 0.0, "-y": math.pi, "+x": -math.pi / 2, "-x": math.pi / 2}[yon]
        R = Matrix.Rotation(aci, 3, 'Z')
        def P(dx, dn, dz):
            return Vector((x, y, z)) + R @ Vector((dx, dn, dz))
        t = 0.15
        self._kutu_r(P(0, 0.04, yuk / 2), (gen - 2 * t + 0.02, 0.08, yuk - t), aci, kanat)
        if cift:
            self._kutu_r(P(0, 0.09, yuk / 2), (0.05, 0.04, yuk - t), aci, kasa)
        self._kutu_r(P(0, 0.08, yuk - t / 2), (gen, 0.16, t), aci, kasa)
        self._kutu_r(P(-gen / 2 + t / 2, 0.08, yuk / 2), (t, 0.16, yuk), aci, kasa)
        self._kutu_r(P(gen / 2 - t / 2, 0.08, yuk / 2), (t, 0.16, yuk), aci, kasa)
        for s in ((-1, 1) if cift else (1,)):
            self._kutu_r(P(s * 0.12 if cift else gen * 0.28, 0.11, yuk * 0.48), (0.07, 0.06, 0.07), aci, tokmak)
        if kemer:
            n, r = 4, gen / 2
            for i in range(n):
                am = math.pi * (i + 0.5) / n
                uz = 2 * r * math.sin(math.pi / n / 2) + 0.02
                self._kutu_r(P(-math.cos(am) * (r - t / 2), 0.08, yuk + math.sin(am) * (r - t / 2)),
                             (uz, 0.16, t), aci, kasa, don_y=(am - math.pi / 2))
            nokt = [(-(r - t) * math.cos(math.pi * i / n), yuk + (r - t) * math.sin(math.pi * i / n))
                    for i in range(n + 1)]
            vs = [self.bm.verts.new(P(px, 0.04, pz)) for px, pz in nokt]
            f = self.bm.faces.new(vs)
            f.normal_update()
            if f.normal.dot(R @ Vector((0, 1, 0))) < 0:
                f.normal_flip()
            self._boya([f], kanat)

    def _kutu_r(self, merkez, boyut, aci, hucre, don_y=0.0):
        r = bmesh.ops.create_cube(self.bm, size=1.0)
        vs = r["verts"]
        bmesh.ops.scale(self.bm, vec=Vector(boyut), verts=vs)
        if don_y:
            bmesh.ops.rotate(self.bm, verts=vs, cent=(0, 0, 0), matrix=Matrix.Rotation(don_y, 3, 'Y'))
        bmesh.ops.rotate(self.bm, verts=vs, cent=(0, 0, 0), matrix=Matrix.Rotation(aci, 3, 'Z'))
        bmesh.ops.translate(self.bm, vec=Vector(merkez), verts=vs)
        yuzler = list({f for v in vs for f in v.link_faces})
        # duvara yapışan arka yüzü sil (görünmez)
        arka = R_arka = Matrix.Rotation(aci, 3, 'Z') @ Vector((0, -1, 0))
        sil = [f for f in yuzler if f.normal.dot(arka) > 0.99]
        bmesh.ops.delete(self.bm, geom=sil, context='FACES_ONLY')
        kalan = [f for f in yuzler if f not in sil]
        self._boya(kalan, hucre)
        return kalan

    def _levha(self, merkez, gen, yuk, aci, hucre):
        R = Matrix.Rotation(aci, 3, 'Z')
        c = Vector(merkez)
        pts = [c + R @ Vector(p) for p in ((-gen / 2, 0, -yuk / 2), (gen / 2, 0, -yuk / 2),
                                           (gen / 2, 0, yuk / 2), (-gen / 2, 0, yuk / 2))]
        f = self.bm.faces.new([self.bm.verts.new(p) for p in pts])
        f.normal_update()
        if f.normal.dot(R @ Vector((0, 1, 0))) < 0:
            f.normal_flip()
        self._boya([f], hucre)
        return f

    # -------------------------------------------------- tekrar eden düzen
    def pencere_sirasi(self, bas, bit, z, yon, adet, gen, yuk, **kw):
        """bas..bit arası (duvar boyunca, dünya koordinatı) eşit aralıklı pencere dizisi."""
        bas, bit = Vector(bas), Vector(bit)
        for i in range(adet):
            t = (i + 0.5) / adet
            p = bas.lerp(bit, t)
            self.pencere((p.x, p.y, z), yon, gen, yuk, **kw)

    # -------------------------------------------------- çarpışma
    def carpisma_kutu(self, merkez, boyut, don_z=0.0):
        self.carp.append((merkez, boyut, don_z))

    def ince_levha(self, noktalar, hucre, alt_hucre=None, kalinlik=0.03):
        """Yaprak, çimen gibi ince parçalar: kapalı, ince prizma (iki yüzlü görünür, bitir'de silinmez)."""
        P = [Vector(p) for p in noktalar]
        n = (P[1] - P[0]).cross(P[2] - P[0])
        if n.length < 1e-9:
            return []
        n.normalize()
        if n.z < 0:
            n = -n
            P = list(reversed(P))
        ust = [self.bm.verts.new(p + n * kalinlik / 2) for p in P]
        alt = [self.bm.verts.new(p - n * kalinlik / 2) for p in P]
        yuzler = [self.bm.faces.new(ust), self.bm.faces.new(list(reversed(alt)))]
        k = len(P)
        for i in range(k):
            j = (i + 1) % k
            yuzler.append(self.bm.faces.new([alt[i], alt[j], ust[j], ust[i]]))
        self._boya(yuzler, hucre)
        self._boya(yuzler[1:2], alt_hucre or hucre)
        return yuzler

    def kalin_levha(self, ust, kal, ust_h, yan_h, alt_h=None):
        """Kapalı kalın levha (gölgelik, saçak). ust: üst yüzün dört köşesi; kal kadar aşağı kalınlaşır."""
        U = [Vector(p) for p in ust]
        if (U[1] - U[0]).cross(U[2] - U[0]).z < 0:
            U = [U[0], U[3], U[2], U[1]]
        A = [p - Vector((0, 0, kal)) for p in U]
        u = [self.bm.verts.new(p) for p in U]
        a = [self.bm.verts.new(p) for p in A]
        self._boya([self.bm.faces.new(u)], ust_h)
        self._boya([self.bm.faces.new((a[i], a[(i + 1) % 4], u[(i + 1) % 4], u[i])) for i in range(4)], yan_h)
        self._boya([self.bm.faces.new(list(reversed(a)))], alt_h or yan_h)

    def carpisma_kabuk(self, noktalar):
        """Noktaların dışbükey kabuğu (çatı gibi eğimli konma yüzeyleri için)."""
        self.carp.append(("kabuk", [tuple(p) for p in noktalar], 0.0))

    # -------------------------------------------------- bitiş
    def bitir(self, klasor, tarih, onizle=True, ek_ad="Elle"):
        bm = self.bm
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0005)
        # Toplu normal hesabı yok: tek yüzlü camları rastgele ters çeviriyordu. Yönler parçada doğru kurulur.
        me = bpy.data.meshes.new(self.ad)
        bm.to_mesh(me)
        bm.free()
        for p in me.polygons:
            p.use_smooth = False
        ob = bpy.data.objects.new(self.ad, me)
        bpy.context.scene.collection.objects.link(ob)
        me.materials.append(palet_materyali(self.palet))
        objs = [ob]
        if self.carp:
            cb = bmesh.new()
            for merkez, boyut, dz in self.carp:
                if merkez == "kabuk":
                    vs = [cb.verts.new(p) for p in boyut]
                    bmesh.ops.convex_hull(cb, input=vs)
                    bos = [v for v in vs if v.is_valid and not v.link_faces]
                    if bos:
                        bmesh.ops.delete(cb, geom=bos, context='VERTS')
                    continue
                r = bmesh.ops.create_cube(cb, size=1.0)
                bmesh.ops.scale(cb, vec=Vector(boyut), verts=r["verts"])
                bmesh.ops.rotate(cb, verts=r["verts"], cent=(0, 0, 0), matrix=Matrix.Rotation(dz, 3, 'Z'))
                bmesh.ops.translate(cb, vec=Vector(merkez), verts=r["verts"])
            cm = bpy.data.meshes.new(self.ad + "_Carpisma")
            cb.to_mesh(cm)
            cb.free()
            co = bpy.data.objects.new(self.ad + "_Carpisma", cm)
            bpy.context.scene.collection.objects.link(co)
            co.display_type = 'WIRE'
            co.hide_render = True
            objs.append(co)
        # üçgen sayısı (dışa aktarılan, üçgenlenmiş)
        tri = sum(len(p.vertices) - 2 for p in me.polygons)
        os.makedirs(klasor, exist_ok=True)
        taban = os.path.join(klasor, f"{tarih}_{self.ad}_{ek_ad}")
        bpy.ops.wm.save_as_mainfile(filepath=taban + ".blend")
        for o in bpy.context.scene.objects:
            o.select_set(o in objs)
        bpy.context.view_layer.objects.active = ob
        bpy.ops.export_scene.fbx(filepath=taban + ".fbx", use_selection=True,
                                 apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y',
                                 bake_space_transform=True, add_leaf_bones=False,
                                 mesh_smooth_type='FACE', use_triangles=True, path_mode='STRIP',
                                 object_types={'MESH'})
        bb = [ob.matrix_world @ Vector(c) for c in ob.bound_box]
        boy = tuple(round(max(v[i] for v in bb) - min(v[i] for v in bb), 2) for i in range(3))
        print(f"SONUC {self.ad}: ucgen={tri} boyut={boy}")
        if onizle:
            onizleme(ob, taban + "_Onizleme.png")
        return ob


# ---------------------------------------------------------------- Saksı (Oturum 26)
def _halkalar(m, profil, hucreler, c, kenar, faz=0.0, R=None):
    """(yarıçap, z) profilinden kapalı dönel yüzey; yarıçapı 0 olan uç tek noktadır. Dışa bakar."""
    import itertools
    R = R or Matrix.Identity(3)
    H = []
    for r, z in profil:
        if r == 0:
            H.append([m.bm.verts.new(Vector(c) + R @ Vector((0, 0, z)))])
        else:
            H.append([m.bm.verts.new(Vector(c) + R @ Vector((r * math.cos(faz + 2 * math.pi * i / kenar), r * math.sin(faz + 2 * math.pi * i / kenar), z)))
                      for i in range(kenar)])
    for a, b, h in zip(H, H[1:], hucreler):
        y = []
        for i in range(kenar):
            j = (i + 1) % kenar
            k = [a[i % len(a)], a[j % len(a)], b[j % len(b)], b[i % len(b)]]
            k = [v for v, _ in itertools.groupby(k)]
            if k[0] is k[-1]:
                k.pop()
            y.append(m.bm.faces.new(k))
        m._boya(y, h)


def gercek_saksi(m, x, y, z, cicek, olcek=1.0):
    """Kapı ve balkon saksısı: kenarlı toprak saksı, toprak, sivri yapraklar, taç yapraklı çiçekler (~380 üçgen)."""
    import random
    g = random.Random(round(x * 71 + y * 131 + z * 17))
    s = olcek
    _halkalar(m, [(0.13 * s, 0), (0.19 * s, 0.25 * s), (0.225 * s, 0.26 * s), (0.225 * s, 0.33 * s), (0.18 * s, 0.33 * s), (0.17 * s, 0.28 * s), (0, 0.29 * s)],
              ["D8.12", "D8.11", "D8.13", "D8.13", "D8.12", "D4.1"], (x, y, z), 10)
    _bitki(m, x, y, z, cicek, s, g)


def balkon_kasasi(m, x, y, z, gen, cicek):
    """Balkon korkuluğunun dışına asılan çiçek kasası; y: korkuluğun dış yüzü, z: kasanın altı. +Y'ye çıkar."""
    import random
    g = random.Random(round(x * 37 + y * 91 + z * 13))
    m.kutu((x, y + 0.13, z + 0.12), (gen, 0.22, 0.24), "D8.12", alt=True, ust=False)
    for s in (-1, 1):
        m.kutu((x, y + 0.13 + s * 0.105, z + 0.23), (gen + 0.05, 0.05, 0.06), "D8.13", alt=True)
        m.kutu((x + s * (gen / 2), y + 0.13, z + 0.23), (0.05, 0.26, 0.06), "D8.13", alt=True)
    m.kutu((x, y + 0.13, z + 0.1), (gen - 0.02, 0.2, 0.22), "D4.1")
    n = max(2, round(gen / 0.42))
    for i in range(n):
        _bitki(m, x + gen * ((i + 0.5) / n - 0.5), y + 0.14, z - 0.02, cicek, 0.8, g, 7, 5)


def _bitki(m, x, y, z, cicek, s, g, k=9, adet=7):
    """Saksıdaki yaprak kümesi ve çiçekler; toprak yüzü z + 0.28 s."""
    for i in range(k):                                                   # yapraklar: ortadan katlı, dışa yatık
        a = 2 * math.pi * i / k + g.uniform(-0.15, 0.15)
        R = Matrix.Rotation(a, 3, 'Z')
        u, w, e = s * g.uniform(0.25, 0.33), 0.062 * s, g.uniform(0.75, 1.15)
        P = [(0.05 * s, 0, 0.28 * s), (0.05 * s + u * 0.5, -w, 0.28 * s + u * 0.5 * e), (0.05 * s + u, 0, 0.28 * s + u * 0.62 * e), (0.05 * s + u * 0.5, w, 0.28 * s + u * 0.5 * e),
             (0.05 * s + u * 0.5, 0, 0.28 * s + u * 0.42 * e)]
        V = [Vector((x, y, z)) + R @ Vector(p) for p in P]
        h = ["D1.1", "D1.2", "D1.3"][i % 3]
        ust = [m.bm.verts.new(p) for p in V]
        alt = [m.bm.verts.new(p) for p in V]
        m._boya([m.bm.faces.new([ust[q] for q in f]) for f in ((0, 1, 4), (1, 2, 4), (2, 3, 4), (3, 0, 4))], h)
        m._boya([m.bm.faces.new([alt[q] for q in f]) for f in ((1, 0, 4), (2, 1, 4), (3, 2, 4), (0, 3, 4))], "D1.0")
    for i in range(adet):                                                # çiçekler
        a, r = i * 2.4 + g.random(), (0.05 + 0.15 * math.sqrt(i / adet)) * s
        uc = Vector((x + math.cos(a) * r, y + math.sin(a) * r, z + (0.62 - r / s * 0.75 + g.uniform(-0.02, 0.02)) * s))
        eg = min(0.9, r / s * 4.2)
        R = Matrix.Rotation(a, 3, 'Z') @ Matrix.Rotation(eg, 3, 'Y')
        alt = Vector((x + math.cos(a) * r * 0.4, y + math.sin(a) * r * 0.4, z + 0.28 * s))
        yon = (uc - alt)
        Q = yon.to_track_quat('Z', 'Y').to_matrix()
        _halkalar(m, [(0.011 * s, 0), (0.009 * s, yon.length)], ["D1.2"], alt, 3, 0, Q)
        n, cr = 5, g.uniform(0.085, 0.1) * s
        ic = [m.bm.verts.new(uc + R @ Vector((0, 0, zz * s))) for zz in (0.004, -0.02)]
        d = [m.bm.verts.new(uc + R @ Vector((math.cos(math.pi * q / n) * (cr if q % 2 == 0 else cr * 0.5), math.sin(math.pi * q / n) * (cr if q % 2 == 0 else cr * 0.5),
                                             (0.022 if q % 2 == 0 else 0.004) * s))) for q in range(2 * n)]
        m._boya([m.bm.faces.new((ic[0], d[q], d[(q + 1) % (2 * n)])) for q in range(2 * n)] +
                [m.bm.faces.new((ic[1], d[(q + 1) % (2 * n)], d[q])) for q in range(2 * n)], cicek)
        _halkalar(m, [(0.026 * s, 0.004 * s), (0.02 * s, 0.026 * s), (0, 0.032 * s)], ["D12.0" if cicek != "D12.0" else "D12.14"] * 2, uc, 5, 0, R)


def onizleme(ob, yol, boyut=900, yonler=((1, 1, 0.75), (-1, -1, 0.6))):
    """EEVEE ile palet renkli, düz gölgeli iki açıdan önizleme (yan yana tek PNG).
    İlk görüntü ön (+Y) sağ köşeden, ikincisi arka sol köşeden."""
    sc = bpy.context.scene
    try:
        sc.render.engine = 'BLENDER_EEVEE'
    except TypeError:
        sc.render.engine = 'BLENDER_EEVEE_NEXT'
    sc.render.resolution_x = boyut
    sc.render.resolution_y = boyut
    sc.render.film_transparent = False
    sc.view_settings.view_transform = 'Standard'
    w = sc.world or bpy.data.worlds.new("W")
    sc.world = w
    w.use_nodes = True
    bg = next(n for n in w.node_tree.nodes if n.type == "BACKGROUND")
    bg.inputs[0].default_value = (0.72, 0.78, 0.85, 1)
    bg.inputs[1].default_value = 0.9
    gun_d = bpy.data.lights.get("OnizGunes") or bpy.data.lights.new("OnizGunes", 'SUN')
    gun_d.energy = 3.2
    gun_d.angle = math.radians(3)
    gun = bpy.data.objects.new("OnizGunes", gun_d)
    sc.collection.objects.link(gun)
    gun.rotation_euler = (math.radians(50), math.radians(10), math.radians(35))
    bb = [ob.matrix_world @ Vector(c) for c in ob.bound_box]
    mn = Vector([min(v[i] for v in bb) for i in range(3)])
    mx = Vector([max(v[i] for v in bb) for i in range(3)])
    mer = (mn + mx) / 2
    r = (mx - mn).length / 2
    cam_d = bpy.data.cameras.new("OnizKam")
    cam_d.lens = 50
    cam = bpy.data.objects.new("OnizKam", cam_d)
    sc.collection.objects.link(cam)
    sc.camera = cam
    parcalar = []
    for i, d in enumerate(yonler):
        d = Vector(d).normalized()
        cam.location = mer + d * r * 2.9
        cam.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler()
        p = yol.replace(".png", f"_{i}.png")
        sc.render.filepath = p
        bpy.ops.render.render(write_still=True)
        parcalar.append(p)
    # iki görüntüyü yan yana birleştir
    imgs = [bpy.data.images.load(p) for p in parcalar]
    w, h = imgs[0].size
    out = bpy.data.images.new("Oniz", w * len(imgs), h)
    import array
    piks = array.array('f', [0.0]) * (w * len(imgs) * h * 4)
    for k, im in enumerate(imgs):
        src = array.array('f', [0.0]) * (w * h * 4)
        im.pixels.foreach_get(src)
        for row in range(h):
            a = row * w * 4
            b = (row * w * len(imgs) + k * w) * 4
            piks[b:b + w * 4] = src[a:a + w * 4]
    out.pixels.foreach_set(piks)
    out.filepath_raw = yol
    out.file_format = 'PNG'
    out.save()
    for p in parcalar:
        try:
            os.remove(p)
        except OSError:
            pass
    bpy.data.objects.remove(cam, do_unlink=True)
    bpy.data.objects.remove(gun, do_unlink=True)
