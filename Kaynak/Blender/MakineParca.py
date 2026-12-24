# Storky · Modellerin hareketli parçalarını ayrı nesne yapar (Oturum 44): makinelerin volanı, çarkı, kolu, bant yüzü ve kundakları;
# dış taşıma bandı (iki ucuna kapak, inen oluk ve kundak sandığı), ipe asılı bezler, fırının ateşi, kumanda panelinin ışıkları.
# Hareketi Unity verir: Scripts/EsyaHareketi.cs, BantYuku.cs; hız ve eksen tablosu Scripts/Editor/EsyaHareketKurucu.cs.
# Çalıştırma: blender -b --factory-startup -P MakineParca.py -- <kaynak klasör> <hedef klasör> [Ad ...]
# Kaynak, parçaları henüz ayrılmamış FBX'lerdir (git geçmişi, Oturum 43); kendi çıktısında ikinci kez çalıştırılmaz.
import bpy, bmesh, math, os, sys
from mathutils import Matrix, Vector

_y = os.path.join(os.path.dirname(os.path.abspath(__file__)), "HataOnar.py")
_g = {"__name__": "HataOnar", "__file__": _y}
exec(compile(open(_y, encoding="utf-8").read(), _y, "exec"), _g)
Mesh, oku, yaz, govde = _g["Mesh"], _g["oku"], _g["yaz"], _g["govde"]


# ---------------------------------------------------------------- Yardımcılar
def nesne(ad, pivot, mat=None):
    """Boş yeni parça: pivotu dünya konumunda."""
    me = bpy.data.meshes.new(ad); me.uv_layers.new(name="UVMap")
    o = bpy.data.objects.new(ad, me); o.location = Vector(pivot)
    if mat: me.materials.append(mat)
    bpy.context.scene.collection.objects.link(o); bpy.context.view_layer.update()
    return Mesh(o)


def tasi(m, adalar, h, M=Matrix()):
    """Adaları m'den h parçasına taşır; M dünya uzayında ek dönüşüm."""
    for a in adalar:
        k = {}
        for f in a.f:
            vs = []
            for v in f.verts:
                if v not in k: k[v] = h.bm.verts.new((M @ (v.co + m.p)) - h.p)
                vs.append(k[v])
            try: g = h.bm.faces.new(vs)
            except ValueError: continue
            for l, q in zip(g.loops, f.loops): l[h.uv].uv = q[m.uv].uv
        a.sil()


def silindir(m, a, b, r, h, kenar=8):
    a, b = Vector(a), Vector(b); d = (b - a).normalized()
    u = d.cross(Vector((0, 0, 1)) if abs(d.z) < .9 else Vector((1, 0, 0))).normalized(); w = d.cross(u)
    H = lambda c: [c + (u * math.cos(2 * math.pi * i / kenar) + w * math.sin(2 * math.pi * i / kenar)) * r for i in range(kenar)]
    A, B = H(a), H(b)
    for i in range(kenar):
        j = (i + 1) % kenar; m.yuzey([A[i], A[j], B[j], B[i]], h)
    m.yuzey(A[::-1], h); m.yuzey(B, h)


def ekle(yol):
    """Sahneyi silmeden ikinci bir FBX'in ilk mesh'ini alır."""
    once = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=yol); bpy.context.view_layer.update()
    o = next(q for q in bpy.data.objects if q not in once and q.type == "MESH" and "Carpisma" not in q.name)
    o.data.transform(o.matrix_world); o.parent = None; o.matrix_world = Matrix(); return Mesh(o)


def icinde(a, x=None, y=None, z=None, p=.012):
    return all(k is None or (k[0] - p <= a.mn[i] and a.mx[i] <= k[1] + p) for i, k in enumerate((x, y, z)))


def bitir(ob, *m):
    for q in m:
        q.bitir()
        if q.o not in ob: ob.append(q.o)


def serit_uv(m, boy):
    """Bant yüzü: uv.x bant boyunca metre; çizgiler Unity'de kayar."""
    for f in m.bm.faces:
        for l in f.loops: l[m.uv].uv = (l.vert.co.x + boy / 2, .5)


# ---------------------------------------------------------------- Makineler
def buhar_motoru(ob):
    """Volan, mil ve krank birlikte döner; biyel ve kızak onu izler. Krank ucu 0,18 m, biyel 0,5 m."""
    m = Mesh(govde(ob, "BuharMotoru01")); mat = m.o.data.materials[0] if m.o.data.materials else None
    A = m.adalar(); c = (.55, .55, 1.40)
    volan = [a for a in A if a.mn.y > .39 and a.mx.y < .71 and a.mn.x > -.36] + [a for a in A if icinde(a, (.25, .85), (.09, .15), (1.1, 1.7))]
    mil = next(a for a in A if a.n == 28 and icinde(a, (.46, .64), (-.4, 1.0)))
    eski = [mil] + [a for a in A if icinde(a, (.77, .87), (-.01, .13), (1.21, 1.31)) or icinde(a, (.16, .84), (-.24, .08), (1.22, 1.44))]
    kizak = [a for a in A if icinde(a, (.08, .28), (-.3, -.1), (1.29, 1.51))]; eski += [a for a in A if icinde(a, (-.3, .18), (-.26, -.14), (1.34, 1.46))]
    yatak = [a for a in A if icinde(a, (.3, .8), (-.57, -.23))]          # öndeki yatak krankla volanın arasına geçer
    v = nesne("BuharMotoru01_Volan", c, mat); tasi(m, volan, v)
    silindir(v, (.55, .10, 1.40), (.55, 1.0, 1.40), .09, (11, 11), 10)
    silindir(v, (.73, -.27, 1.40), (.73, .13, 1.40), .05, (11, 11))
    k = nesne("BuharMotoru01_Kizak", (.23, -.2, 1.40), mat); tasi(m, kizak, k, Matrix.Translation((.05, 0, 0)))
    silindir(k, (-.42, -.2, 1.40), (.2, -.2, 1.40), .055, (11, 11))
    b = nesne("BuharMotoru01_Biyel", (.73, -.2, 1.40), mat)
    silindir(b, (.73, -.2, 1.40), (.23, -.2, 1.40), .036, (11, 10), 6)
    for x, r in ((.73, .085), (.23, .06)): silindir(b, (x, -.245, 1.40), (x, -.155, 1.40), r, (11, 10))
    for a in yatak: a.kaydir(Matrix.Translation((0, .275, 0)) @ Matrix.Diagonal((1, .6, 1, 1)) @ Matrix.Translation((0, .40, 0)))
    for a in eski: a.sil()
    bitir(ob, m, v, k, b)


def disli_makine(ob):
    m = Mesh(govde(ob, "DisliMakine01")); mat = m.o.data.materials[0] if m.o.data.materials else None; A = m.adalar()
    for ad, c, kos in (("_Disli1", (-.135, .55, .85), lambda a: a.n in (144, 32) and a.mn.y > .5),
                       ("_Disli2", (.625, .56, .70), lambda a: a.n in (129, 28) and a.mn.y > .5 and a.renk == (13, 0)),
                       ("_Disli3", (-.76, -.105, .75), lambda a: a.renk == (13, 1) and a.mx.x < -.6 and a.n in (134, 28))):
        g = [a for a in A if kos(a)]; h = nesne("DisliMakine01" + ad, c, mat); tasi(m, g, h); bitir(ob, h); print("  ", ad, len(g))
    bitir(ob, m)


def sarma(ob):
    m = Mesh(govde(ob, "SarmaMakinesi01")); mat = m.o.data.materials[0] if m.o.data.materials else None
    g = [a for a in m.adalar() if a.mn.x > .9 and a.n in (144, 86, 24, 20) or a.n == 20 and icinde(a, (-.98, .98), (-.25, -.15))
         or a.n in (52, 220) and icinde(a, (-.72, .72), (-.68, .28), (.92, 1.88))]
    h = nesne("SarmaMakinesi01_Carki", (0, -.2, 1.40), mat); tasi(m, g, h); bitir(ob, h, m); print("   carki", len(g))


def besik(ob):
    """Bandın yüzü tek parça olur ve iki uçtaki makaraya sarılır; kundaklar ayrı model olur; çarklar ve kol dönebilir."""
    m = Mesh(govde(ob, "BesikMakinesi01")); mat = m.o.data.materials[0] if m.o.data.materials else None; A = m.adalar()
    d1 = nesne("BesikMakinesi01_Disli1", (-1.10, 1.18, 2.30), mat); d2 = nesne("BesikMakinesi01_Disli2", (1.10, 1.18, 2.75), mat)
    yan = [a for a in A if a.mn.y > .94 and a.mx.y < 1.31 and a.mn.z > 1.4 and a.renk != (13, 7)]
    tasi(m, [a for a in yan if a.renk == (11, 7) or a.mer.x < 0], d1); tasi(m, [a for a in yan if not (a.renk == (11, 7) or a.mer.x < 0)], d2)
    for a in A:
        if a.f[0].is_valid and a.renk == (11, 11) and a.mn.y > 1.26: a.sil()                      # eski kol ve pimler
    o = Vector((.3, 0, 0)); k = nesne("BesikMakinesi01_Kol", Vector((-1.10, 1.36, 2.30)) + o, mat)
    P, Q = Vector((-1.10, 1.36, 2.30)) + o, Vector((1.10, 1.36, 2.75)) + o
    silindir(k, P, Q, .045, (11, 11), 6)
    for q in (P, Q): silindir(k, q - Vector((0, .19, 0)), q + Vector((0, .07, 0)), .075, (11, 11))
    # Volan makara ekseninde, sağdaki kapağın önünde
    vol = [a for a in A if a.f[0].is_valid and a.mn.x > 2.5 and a.renk in ((11, 9), (11, 10), (11, 2)) and a.boy.x < .25]
    eks = [a for a in A if a.f[0].is_valid and icinde(a, (2.3, 2.7), (-.07, .07), (.81, .93))]
    D = Matrix.Translation((2.30, .80, .87)) @ Matrix.Rotation(math.pi / 2, 4, 'Z') @ Matrix.Translation((-2.62, 0, -.87))
    v = nesne("BesikMakinesi01_Volan", (2.30, .80, .87), mat); tasi(m, vol, v, D)
    for a in eks: a.sil()
    silindir(v, (2.30, .45, .87), (2.30, .88, .87), .06, (11, 4))
    # Kundaklar: bandın üstündekiler ayrı iki modele, huninin altındaki silinir
    kun = [a for a in A if a.f[0].is_valid and (a.renk in ((13, 9), (13, 11)) or a.renk in ((7, 2), (7, 3)) and a.mn.z > 1.1)]
    ayri = {}
    for ad, x0, x1 in (("BantKundagi01", .7, 1.4), ("BantKundagi02", 1.55, 2.25)):
        g = [a for a in kun if icinde(a, (x0, x1)) and a.mn.z < 1.25]; h = nesne(ad, (0, 0, 0), mat)
        z = min(a.mn.z for a in g); x = (min(a.mn.x for a in g) + max(a.mx.x for a in g)) / 2
        tasi(m, g, h, Matrix.Translation((-x, 0, -z))); h.bitir(); ayri[ad] = [h.o]; print("   ", ad, len(g))
    for a in kun:
        if a.f and a.f[0].is_valid: a.sil()
    # Bant yüzü: üst düzlük ve iki yarım makara; uv yol boyunca metre
    for a in A:
        if a.f and a.f[0].is_valid and (a.renk == (13, 12) or a.renk == (13, 1) and a.mx.z < 1.25): a.sil()
    s = nesne("BesikMakinesi01_Serit", (0, 0, .87), mat); R, x1, w = .30, 2.30, .46
    yol = [(x1 + R * math.sin(t), .87 + R * math.cos(t)) for t in [math.pi * i / 10 for i in range(11)]]
    yol = [(-x, z) for x, z in yol[::-1]] + yol
    u, L = [0], 0
    for p, q in zip(yol, yol[1:]): L += math.dist(p, q); u.append(L)
    for i in range(len(yol) - 1):
        (xa, za), (xb, zb) = yol[i], yol[i + 1]
        f = s.yuzey([(xa, -w, za), (xb, -w, zb), (xb, w, zb), (xa, w, za)], (0, 0))
        for l, t in zip(f.loops, (u[i], u[i + 1], u[i + 1], u[i])): l[s.uv].uv = (t, .5)
        f.normal_update()
        if f.normal.dot(Vector(((xa + xb) / 2 * (abs(xa + xb) > 4), 0, (za + zb) / 2 - .87))) < 0: f.normal_flip()
    bitir(ob, m, d1, d2, k, v, s)
    return ayri


def ic_bant(ob):
    s = Mesh(next(o for o in ob if o.name.startswith("IcBant01_Serit"))); s.bm.clear()
    s.uv = s.bm.loops.layers.uv.active or s.bm.loops.layers.uv.new("UVMap")
    s.yuzey([(-2, -.43, .72), (2, -.43, .72), (2, .43, .72), (-2, .43, .72)], (0, 0)); serit_uv(s, 4.0); s.bitir()


# ---------------------------------------------------------------- Dünyadaki eşyalar
def konveyor(ob):
    """Bant yüzü ve kundaklar ayrı parça. Kundak dizisi 6 m'de bir kendini yineler: dizi 6 m kayıp başa döner, uçları kapakların içindedir."""
    TURKUAZ, SARI, PIRINC, DEMIR, KARA, CATI = (13, 4), (13, 2), (11, 10), (11, 0), (13, 8), (11, 1)
    ad = "CradleConveyor01"; m = Mesh(govde(ob, ad)); mat = m.o.data.materials[0]
    for a in m.adalar():
        if a.renk == (5, 7) or a.renk[0] == 13: a.sil()                                             # eski kutular ve renkli bant
    s = nesne(ad + "_Serit", (0, 0, 0), mat)
    for i in range(-74, 70, 12):
        f = s.yuzey([(i, -1.2, 6.86), (i + 12, -1.2, 6.86), (i + 12, 1.2, 6.86), (i, 1.2, 6.86)], (0, 0))
        for l, t in zip(f.loops, (i, i + 12, i + 12, i)): l[s.uv].uv = (t + 74, .5)
    # Kundaklar
    y = nesne(ad + "_Yuk", (0, 0, 0), mat); kun = []
    for k in ("BantKundagi01", "BantKundagi02"):
        kun.append(ekle(os.path.join(A[0], k + ".fbx")))
    def kundak(h, i, M):
        q = kun[i % 2]
        for f in q.bm.faces:
            g = h.bm.faces.new([h.bm.verts.new(M @ v.co) for v in f.verts])
            for l, e in zip(g.loops, f.loops): l[h.uv].uv = e[q.uv].uv
    for i in range(47):
        kundak(y, i, Matrix.Translation((-73.5 + 3 * i, (.45, -.42)[i % 2], 6.87)) @ Matrix.Rotation((.12, -.17)[i % 2], 4, 'Z') @ Matrix.Scale(1.5, 4))
    # Kapaklar: kundaklar karanlık ağızdan çıkar, ötekine girer
    def kapak(x0, x1, on):
        """on: ağzın bulunduğu x (x0 ya da x1)."""
        e, z0, z1 = 2.05, 5.9, 9.3; yon = 1 if on == x1 else -1; ic = on - yon * .7
        for sy in (-1, 1): m.kutu(x0, x1, min(sy * e, sy * 1.62), max(sy * e, sy * 1.62), z0, z1, TURKUAZ)
        a, b = sorted((ic, on)); m.kutu(a, b, -1.62, 1.62, 8.6, z1, TURKUAZ)
        a, b = sorted((ic, ic - yon * .1)); m.kutu(a, b, -1.62, 1.62, 6.3, 8.6, KARA)
        a, b = sorted((on - yon * .7, on)); m.kutu(a, b, -1.62, 1.62, z0, 6.24, TURKUAZ)
        arka = x0 if on == x1 else x1; a, b = sorted((arka, arka + yon * .3)); m.kutu(a, b, -1.62, 1.62, z0, z1, TURKUAZ)
        a, b = sorted((arka, on)); m.kutu(a, b, -1.62, 1.62, z0 - .0, z0 + .25, TURKUAZ)
        # pirinç çerçeve
        a, b = sorted((on, on + yon * .12))
        for sy in (-1, 1): m.kutu(a, b, min(sy * 1.5, sy * 1.85), max(sy * 1.5, sy * 1.85), 6.2, 8.85, PIRINC)
        m.kutu(a, b, -1.5, 1.5, 8.5, 8.85, PIRINC)
        # beşik çatı
        c = e + .3; xa, xb = x0 - .3, x1 + .3
        m.kati([(xa, -c, z1), (xb, -c, z1), (xb, c, z1), (xa, c, z1)], [(xa, -.12, z1 + 1.15), (xb, -.12, z1 + 1.15), (xb, .12, z1 + 1.15), (xa, .12, z1 + 1.15)], CATI)
        # yan yüzlerde yuvarlak cam
        for sy in (-1, 1):
            q = (x0 + x1) / 2; silindir(m, (q, sy * (e - .05), 7.7), (q, sy * (e + .1), 7.7), .72, PIRINC, 10); silindir(m, (q, sy * (e + .02), 7.7), (q, sy * (e + .14), 7.7), .52, (13, 5), 10)
    kapak(-75.6, -65.0, -65.0); kapak(69.4, 76.6, 69.4)
    # Boşaltma kulesinin ayakları
    for sy in (-1, 1):
        m.kutu(75.7, 76.1, sy * 1.55 - .2, sy * 1.55 + .2, -1, 6, DEMIR)
        silindir(m, (72, sy * 1.1, .9), (75.9, sy * 1.55, 5.4), .09, DEMIR, 6)
    m.kutu(75.75, 76.05, -1.5, 1.5, 3.3, 3.6, DEMIR)
    # Oluk ve kundak sandığı (y=0'daki bayrak direğine değmez: direk x 82,5'te)
    P, Q = Vector((76.0, 0, 7.4)), Vector((79.0, 0, 2.3)); silindir(m, P, Q, .82, SARI, 8)
    for t in (.32, .62, .97): c = P.lerp(Q, t); u = (Q - P).normalized() * .11; silindir(m, c - u, c + u, .93, PIRINC, 8)
    u = (Q - P).normalized(); silindir(m, Q, Q + u * .06, .70, KARA, 8)
    x0, x1, e, z1 = 78.0, 81.2, 1.6, 1.15; T, K = (3, 2), (3, 0)
    for a, b, c, d in ((x0, x1, -e, -e + .14), (x0, x1, e - .14, e), (x0, x0 + .14, -e + .14, e - .14), (x1 - .14, x1, -e + .14, e - .14)): m.kutu(a, b, c, d, -.7, z1, T)
    m.kutu(x0 + .14, x1 - .14, -e + .14, e - .14, -.7, .55, K)
    for x in (x0, x1):
        for sy in (-1, 1): m.kutu(x - .1, x + .1, sy * e - .1, sy * e + .1, -.7, z1 + .1, PIRINC)
    for i, (x, yy, z, a) in enumerate(((78.8, -.8, .55, .3), (78.9, .75, .55, -.4), (80.2, -.75, .55, 1.4), (80.3, .7, .55, 1.0), (79.6, .0, .55, .1), (79.3, -.35, 1.02, .8), (80.1, .3, 1.02, -.5), (79.6, .75, 1.0, 2.0))):
        kundak(m, i, Matrix.Translation((x, yy, z)) @ Matrix.Rotation(a, 4, 'Z') @ Matrix.Scale(1.5, 4))
    for q in kun: bpy.data.objects.remove(q.o)
    bitir(ob, m, s, y)


def asili_bez(ob, ad, n):
    """Bezler ince ızgara olur; ipten uzaklık (0-0,8 m) palet hücresinin içindeki dikey yere yazılır, Dunya shader'ı (_ASILI) onunla sallar."""
    m = Mesh(govde(ob, ad)); h = nesne(ad + "_Bez", (0, 0, 0), m.o.data.materials[0]); say = 0
    for a in m.adalar():
        if a.renk[0] != 13 or a.boy.y > .06 or a.boy.z < .3: continue
        x0, x1, z0, z1 = a.mn.x, a.mx.x, a.mn.z, a.mx.z; ucgen = a.n == 5; r = a.renk; a.sil(); say += 1
        def nokta(i, j):
            t = j / n; x = i / n; yari = (x1 - x0) / 2 * (1 - t if ucgen else 1)
            return ((x0 + x1) / 2 + (2 * x - 1) * yari, z1 - t * (z1 - z0), t * (z1 - z0))
        for sy in (1, -1):
            for i in range(n):
                for j in range(n):
                    k = [nokta(i, j), nokta(i, j + 1), nokta(i + 1, j + 1), nokta(i + 1, j)]
                    if ucgen and j == n - 1: k = [k[0], k[1], k[3]]
                    if sy > 0: k = k[::-1]
                    f = h.yuzey([(x, sy * .008, z) for x, z, _ in k], r)
                    for l, (_, _, d) in zip(f.loops, k): l[h.uv].uv = ((r[1] + .5) / 16, 1 - (r[0] + .1 + .8 * min(d / .8, 1)) / 16)
    print("   bez", say); bitir(ob, m, h)


def tas_firin(ob):
    """Ağızdaki karanlık levhanın önüne kor ve alev; alev ayrı parça."""
    m = Mesh(govde(ob, "TasFirin01")); mat = m.o.data.materials[0]
    for x, b, r in ((-.3, .07, .3), (.02, .08, -.2), (.31, .065, .5)):
        c, s_ = math.cos(r) * .2, math.sin(r) * .05
        silindir(m, (x - c, .74 - s_, .43 + b), (x + c, .74 + s_, .43 + b), b, (3, 0), 6)
    h = nesne("TasFirin01_Ates", (0, .73, .45), mat)
    for x, y, g, z, r in ((-.27, .70, .13, .36, (13, 1)), (.0, .68, .17, .50, (13, 1)), (.26, .70, .13, .33, (13, 1)), (-.13, .74, .10, .27, (13, 0)), (.14, .74, .10, .25, (13, 0)),
                          (-.25, .75, .07, .20, (13, 2)), (.01, .75, .09, .30, (13, 2)), (.25, .75, .07, .18, (13, 2))):
        k = [(x + g * math.cos(2 * math.pi * i / 6), y + g * .35 * math.sin(2 * math.pi * i / 6)) for i in range(6)]
        alt, orta = [(*q, .47) for q in k], [(x + (q[0] - x) * 1.12, y + (q[1] - y) * 1.12, .47 + z * .33) for q in k]
        for i in range(6):
            j = (i + 1) % 6; h.yuzey([alt[i], alt[j], orta[j], orta[i]], r); h.yuzey([orta[i], orta[j], (x + .02, y, .47 + z)], r)
    for x in (-.36, -.2, -.05, .1, .25, .38): h.kutu(x - .06, x + .06, .67, .78, .43, .49, (13, 0))
    bitir(ob, m, h)


def kumanda(ob):
    """Altı lambanın yanan hâli: lambadan biraz büyük, ayrı parça; Unity sırayla yakıp söndürür."""
    m = Mesh(govde(ob, "KumandaPaneli01")); mat = m.o.data.materials[0]; i = 0
    for a in m.adalar():
        if a.renk[0] != 13 or a.n != 28 or not icinde(a, z=(1.43, 1.56)): continue
        i += 1; h = nesne("KumandaPaneli01_Isik%d" % i, a.mer, mat); B = Matrix.Translation(a.mer) @ Matrix.Scale(1.14, 4) @ Matrix.Translation(-a.mer)
        for f in a.f:
            g = h.bm.faces.new([h.bm.verts.new(B @ (v.co + m.p) - h.p) for v in f.verts])
            for l, q in zip(g.loops, f.loops): l[h.uv].uv = q[m.uv].uv
        bitir(ob, h)
    print("   isik", i); bitir(ob, m)


ISLER = {"CradleConveyor01": konveyor, "CamasirIpi01": lambda ob: asili_bez(ob, "CamasirIpi01", 4), "SusIpi01": lambda ob: asili_bez(ob, "SusIpi01", 3),
         "TasFirin01": tas_firin, "KumandaPaneli01": kumanda,
         "BuharMotoru01": buhar_motoru, "DisliMakine01": disli_makine, "SarmaMakinesi01": sarma, "BesikMakinesi01": besik, "IcBant01": ic_bant}

if __name__ == "__main__":
    A = sys.argv[sys.argv.index("--") + 1:]; os.makedirs(A[1], exist_ok=True)
    for ad, is_ in ISLER.items():
        if A[2:] and ad not in A[2:]: continue
        ob = oku(os.path.join(A[0], ad + ".fbx")); print("##", ad, sum(len(o.data.polygons) for o in ob if "Carpisma" not in o.name))
        ayri = is_(ob) or {}
        yaz(os.path.join(A[1], ad + ".fbx"), ob); print("  ->", {o.name: len(o.data.polygons) for o in ob})
        for k, g in ayri.items(): yaz(os.path.join(A[1], k + ".fbx"), g)
