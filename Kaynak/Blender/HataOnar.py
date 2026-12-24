# Storky · Hata notlarındaki model kusurlarının onarımı (part 2, Oturum 44). FBX üzerinde çalışır; parça adları ve pivotlar korunur.
# Genel:  çatı ucu boyası (CatiBoya), kapı basamağı ve çardak ayağı toprağın altına uzar, kapı kanadı eşiğe iner.
# Tek tek: köprü uçları, çan kulesi, değirmen pencereleri, belediye başkanının evi ve genel müdürlük çatısı, boru köprüsü, liman bayrağı.
# Çalıştırma: blender -b --factory-startup -P HataOnar.py -- <parca/toplam> <kaynak klasör> <hedef klasör> [Ad ...]
# Kendi çıktısının üstünde ikinci kez çalıştırılmaz (rampa ve kiriş iki kez eklenir).
import bpy, bmesh, glob, math, os, sys
from collections import defaultdict
from mathutils import Matrix, Vector

_y = os.path.join(os.path.dirname(os.path.abspath(__file__)), "CatiBoya.py")
_g = {"__name__": "CatiBoya", "__file__": _y}
exec(compile(open(_y, encoding="utf-8").read(), _y, "exec"), _g)
hucre, oku, yaz, boya = _g["hucre"], _g["oku"], _g["yaz"], _g["boya"]


# ---------------------------------------------------------------- Yardımcılar
class Mesh:
    """Bir nesnenin bmesh'i; ada (bağlı parça) listesi ve kutu ekleme."""

    def __init__(self, o):
        self.o, self.p = o, o.location.copy()
        self.bm = bmesh.new(); self.bm.from_mesh(o.data)
        self.uv = self.bm.loops.layers.uv.active

    def adalar(self):
        ata, k = {}, {}
        def bul(x):
            while ata[x] != x: ata[x] = ata[ata[x]]; x = ata[x]
            return x
        for v in self.bm.verts: k[v] = tuple(round(c, 3) for c in v.co); ata.setdefault(k[v], k[v])
        for f in self.bm.faces:
            a = bul(k[f.verts[0]])
            for v in f.verts[1:]: ata[bul(k[v])] = a
        g = defaultdict(list)
        for f in self.bm.faces: g[bul(k[f.verts[0]])].append(f)
        return [Ada(self, fs) for fs in g.values()]

    def yuzey(self, noktalar, h):
        f = self.bm.faces.new([self.bm.verts.new(Vector(q) - self.p) for q in noktalar])
        for l in f.loops: l[self.uv].uv = ((h[1] * 16 + 8) / 256, 1 - (h[0] * 16 + 8) / 256)
        return f

    def kati(self, alt, ust, h, hust=None):
        """Alt ve üst dörtgeni (aynı sıra, yukarıdan saat yönünün tersi) olan dolu kutu."""
        n = len(alt)
        yz = [self.yuzey(ust, hust or h), self.yuzey(alt[::-1], h)]
        for i in range(n): yz.append(self.yuzey([alt[i], alt[(i + 1) % n], ust[(i + 1) % n], ust[i]], h))
        return yz

    def kutu(self, x0, x1, y0, y1, z0, z1, h, hust=None):
        k = [(x0, y0), (x1, y0), (x1, y1), (x0, y1)]
        return self.kati([(*q, z0) for q in k], [(*q, z1) for q in k], h, hust)

    def bitir(self):
        self.bm.normal_update(); self.bm.to_mesh(self.o.data); self.bm.free()
        self.o.data.polygons.foreach_set("use_smooth", [False] * len(self.o.data.polygons))


class Ada:
    def __init__(self, m, yuzler):
        self.m, self.f = m, yuzler
        self.v = list({v for f in yuzler for v in f.verts})
        P = [v.co + m.p for v in self.v]
        self.mn, self.mx = Vector([min(q[i] for q in P) for i in range(3)]), Vector([max(q[i] for q in P) for i in range(3)])
        self.boy = self.mx - self.mn; self.mer = (self.mx + self.mn) / 2
        r = defaultdict(float)
        for f in yuzler: r[hucre(f.loops[0][m.uv].uv)] += f.calc_area()
        self.renk = max(r, key=r.get); self.n = len(yuzler)

    def indir(self, z, pay=.02):
        for v in self.v:
            if v.co.z + self.m.p.z < self.mn.z + pay: v.co.z = z - self.m.p.z

    def kaydir(self, M):
        for v in self.v: v.co = (M @ (v.co + self.m.p)) - self.m.p

    def sil(self):
        bmesh.ops.delete(self.m.bm, geom=[f for f in self.f if f.is_valid], context='FACES')


def govde(ob, ad): return next((o for o in ob if o.name.split(".")[0] == ad), None) or max((o for o in ob if "Carpisma" not in o.name), key=lambda o: len(o.data.polygons))


# ---------------------------------------------------------------- Genel: basamak, ayak, kapı
def kokle(m):
    """Temeli yerin 1 m altına inen binada zeminde biten basamak ve direkleri de toprağa indirir."""
    A = m.adalar(); zmin = min(a.mn.z for a in A); n = [0, 0, 0]
    if zmin > -.9: return n
    temel = {a.renk for a in A if a.mn.z < -.9}
    ust = min((a.mx.z for a in A if a.mn.z < -.9 and a.mx.z > .05), default=0)
    for a in A:
        if -.15 < a.mn.z < .06:
            if a.renk in temel and a.mx.z > .08: a.indir(-.9); n[0] += 1
            elif a.n <= 12 and max(a.boy.x, a.boy.y) < .45 and a.boy.z > 1.2: a.indir(-.9); n[1] += 1
            elif a.n >= 80 and a.boy.z < .6 and max(a.boy.x, a.boy.y) < .6:          # saksı: altına taş
                r = .36 * a.boy.x; m.kutu(a.mer.x - r, a.mer.x + r, a.mer.y - r, a.mer.y + r, -.9, a.mn.z + .012, sorted(temel)[0])
        # Kapı kanadı eşiğin 8 cm üstünde bitiyor
        if a.n == 10 and ust + .03 < a.mn.z < ust + .13 and a.boy.z > 1.2 and min(a.boy.x, a.boy.y) < .15 and max(a.boy.x, a.boy.y) < 3.2: a.indir(ust + .002); n[2] += 1
    return n


# ---------------------------------------------------------------- Tek tek onarımlar
def kopru(ob, ad, en, tas):
    """Uçtaki açıklığı kapatır, iki uca yola inen taş rampa ekler."""
    m = Mesh(govde(ob, ad)); boy = 14.0
    for s in (1, -1):
        def k(x0, x1, y0, y1): return [(x0, s * y0), (x1, s * y0), (x1, s * y1), (x0, s * y1)][::s]
        q = k(-en, en, 13.40, 14.02); m.kati([(*p, -1.2) for p in q], [(*p, .115 if abs(p[1]) < 13.9 else .10) for p in q], tas[0])
        # Rampa: üç sıra, sıra başına taşlar; uca doğru toprağa girer
        ys, zs = [14.02, 15.35, 16.70, 18.10], [.10, -.16, -.46, -.86]
        for i in range(3):
            adet = 5 if i % 2 else 4
            for j in range(adet):
                x0, x1 = -en + 2 * en * j / adet, -en + 2 * en * (j + 1) / adet
                q = k(x0, x1, ys[i], ys[i + 1]); z = lambda y: zs[i] if abs(abs(y) - ys[i]) < .01 else zs[i + 1]
                m.kati([(*p, -1.6) for p in q], [(*p, z(p[1])) for p in q], tas[(i * 2 + j + (s > 0)) % len(tas)])
        # Korkuluk babaları toprağa iner
    for a in m.adalar():
        if a.n == 44 and -.35 < a.mn.z < -.25: a.indir(-1.6, .05)
    m.bitir()


def kopru_kus(ob, ad): kopru(ob, ad, 3.46, [(7, 13), (7, 12), (6, 8), (7, 13)])
def kopru_insan(ob, ad): kopru(ob, ad, 5.46, [(6, 9), (6, 8), (6, 4), (6, 8)])


def can_kulesi(ob, ad):
    m = Mesh(govde(ob, ad))
    for a in m.adalar():
        if a.n >= 20 and 0 < a.mn.z < 1.1 and a.boy.x > 6 and a.boy.z < .5: a.indir(a.mn.z - .06)     # üst üste basamaklar arasındaki 3 cm
    # Çan kirişinin uçlarını taşıyan iki çapraz kiriş; köşe ayaklarına girer
    for s in (1, -1): m.kutu(s * 1.80 - .15, s * 1.80 + .15, -2.05, 2.05, 20.98, 21.30, (3, 2))
    m.bitir()


def degirmen(ob, ad):
    """Pencereleri en yakın duvar yüzünün ortasına, yüze yapışık ve yüzle aynı eğimde koyar."""
    m = Mesh(govde(ob, ad)); A = m.adalar()
    duvar = max((a for a in A if a.mn.z < 1.1 and a.mx.z > 12), key=lambda a: a.boy.z)
    Y = [(f.normal.copy(), f.calc_center_median() + m.p, f) for f in duvar.f if abs(f.normal.z) < .4 and f.calc_area() > 1.5]
    mer = Vector((duvar.mer.x, duvar.mer.y, 0))
    kume = defaultdict(list)
    for a in A:
        if a.renk in ((9, 2), (11, 13), (11, 14), (7, 4)) and a.mn.z > 5.5 and a.mx.z < 10.2 and a.boy.length < 3:
            d = a.mer - mer; kume[(round(math.atan2(d.y, d.x) / (math.pi / 2)) % 4, a.mer.z > 7.8)].append(a)
    for (yon, _), g in kume.items():
        c = Vector([(min(a.mn[i] for a in g) + max(a.mx[i] for a in g)) / 2 for i in range(3)])
        cam = max((f for a in g if a.renk == (11, 13) for f in a.f), key=lambda f: f.calc_area())
        n0 = cam.normal.copy(); az = math.atan2(c.y - mer.y, c.x - mer.x)
        en_iyi = min(Y, key=lambda t: (abs((math.atan2(t[0].y, t[0].x) - az + math.pi) % (2 * math.pi) - math.pi) > .6, -max(-9, t[0].xy.normalized().dot(Vector((math.cos(az), math.sin(az)))) if True else 0)))
        n1 = en_iyi[0]
        # Yüzün yatay ortası: o yükseklikte aynı yöne bakan yüzlerin köşe ortalaması
        kose = [v.co + m.p for t in Y if t[0].dot(n1) > .995 for v in t[2].verts]
        yan = Vector((-n1.y, n1.x, 0)).normalized(); s = [q.dot(yan) for q in kose]; orta = (min(s) + max(s)) / 2
        alt = [q for q in kose]; d = n1.dot(kose[0])
        # Hedef: p = orta*yan + t*dis, z = c.z, düzlem üstünde
        dis = Vector((n1.x, n1.y, 0)).normalized(); t = (d - n1.z * c.z) / n1.dot(dis); p1 = yan * orta + dis * t + Vector((0, 0, c.z))
        # Cam duvarın 1,5 cm önünde; çerçevenin arkası duvarın içinde
        R0 = Vector((-n0.y, n0.x, 0)).normalized(); U0 = n0.cross(R0); U1 = n1.cross(yan)
        B0 = Matrix((R0, U0, n0)).transposed(); B1 = Matrix((yan, U1, n1)).transposed(); R = B1 @ B0.inverted()
        ic = min((R @ (v.co + m.p - c)).dot(n1) for a in g if a.renk in ((11, 13), (11, 14)) for v in a.v)
        M = Matrix.Translation(p1 - n1 * (ic - .015)) @ R.to_4x4() @ Matrix.Translation(-c)
        for a in g: a.kaydir(M)
        print("  pencere", yon, "kaydi %.2f m" % ((M @ c) - c).length)
    m.bitir()


def cati_buyut(ob, ad, sec, x, y, dz=0):
    m = Mesh(govde(ob, ad))
    for a in m.adalar():
        if not sec(a): continue
        for v in a.v:
            q = v.co + m.p
            v.co = Vector((x[0] + (x[1] - x[0]) * (q.x - a.mn.x) / a.boy.x, y[0] + (y[1] - y[0]) * (q.y - a.mn.y) / a.boy.y, q.z + dz)) - m.p
        print("  çatı", ad, [round(c, 2) for c in (*a.mn, *a.mx)], "->", x, y)
    m.bitir()


def baskan_evi(ob, ad): cati_buyut(ob, ad, lambda a: a.n == 8 and 9.2 < a.mn.z < 9.4 and a.mx.z > 10.7, (-3.85, 1.85), (-6.85, -2.65), -.02)
def genel_mudurluk(ob, ad): cati_buyut(ob, ad, lambda a: a.n == 8 and 12.4 < a.mn.z < 12.6 and a.mx.z > 14, (-4.40, 4.40), (8.60, 12.45), -.02)


def liman_bayragi(ob, ad):
    m = Mesh(govde(ob, ad)); n = 0
    for a in m.adalar():
        if a.mer.xy.length > 4.5 and (a.mx.z > 9 or (a.boy.z > 6 and max(a.boy.x, a.boy.y) < .3)): a.sil(); n += 1
    print("  bayrak parçası silindi:", n); m.bitir()


def boru_koprusu(ob, ad):
    """Baştan kurulur: uçta yere inen borular, toprağa giren ayaklar."""
    o = govde(ob, ad); m = Mesh(o); bmesh.ops.delete(m.bm, geom=list(m.bm.verts), context='VERTS')
    siyah, bilezik = (11, 0), (11, 10); N = 12
    for i in range(7):
        x = -23 + 46 * i / 6; x = max(-22.2, min(22.2, x))
        m.kutu(x - .25, x + .25, -.25, .25, -4.5, 6.72, siyah); m.kutu(x - .22, x + .22, -1.5, 1.5, 6.70, 7.0, siyah)
        for s in (1, -1): m.kati([(x - .1, s * .2, 5.6), (x + .1, s * .2, 5.6), (x + .1, s * .2, 5.9), (x - .1, s * .2, 5.9)] if s > 0 else [(x + .1, s * .2, 5.6), (x - .1, s * .2, 5.6), (x - .1, s * .2, 5.9), (x + .1, s * .2, 5.9)],
                                  [(x - .1, s * 1.2, 6.60), (x + .1, s * 1.2, 6.60), (x + .1, s * 1.2, 6.90), (x - .1, s * 1.2, 6.90)] if s > 0 else [(x + .1, s * 1.2, 6.60), (x - .1, s * 1.2, 6.60), (x - .1, s * 1.2, 6.90), (x + .1, s * 1.2, 6.90)], siyah)

    def boru(y, r, h, xu):
        zc = 7.0 + r; R = .9
        yol = [(-xu, -4.5), (-xu, zc - R)] + [(-xu + R - R * math.cos(a), zc - R + R * math.sin(a)) for a in (math.pi / 6, math.pi / 3, math.pi / 2)]
        yol += [(-q[0], q[1]) for q in yol[::-1]]
        hs = []
        for i, (x, z) in enumerate(yol):
            a, b = yol[max(0, i - 1)], yol[min(len(yol) - 1, i + 1)]; T = Vector((b[0] - a[0], 0, b[1] - a[1])).normalized(); U = Vector((-T.z, 0, T.x)); W = Vector((0, 1, 0))
            hs.append([Vector((x, y, z)) + U * r * math.cos(2 * math.pi * j / N) + W * r * math.sin(2 * math.pi * j / N) for j in range(N)])
        for a, b in zip(hs, hs[1:]):
            for j in range(N): m.yuzey([a[j], b[j], b[(j + 1) % N], a[(j + 1) % N]], h)
        # Bilezikler
        for x in (-18, -6, 6, 18):
            for f0, f1, x0, x1 in ((r, r + .10, x - .12, x - .12), (r + .10, r + .10, x - .12, x + .12), (r + .10, r, x + .12, x + .12)):
                for j in range(N):
                    c = [(math.cos(2 * math.pi * t / N), math.sin(2 * math.pi * t / N)) for t in (j, j + 1)]
                    m.yuzey([(x0, y + f0 * c[0][1], zc + f0 * c[0][0]), (x1, y + f1 * c[0][1], zc + f1 * c[0][0]), (x1, y + f1 * c[1][1], zc + f1 * c[1][0]), (x0, y + f0 * c[1][1], zc + f0 * c[1][0])], bilezik)
    boru(-.85, .45, (11, 7), 23.9); boru(0.0, .30, (11, 10), 23.2); boru(.85, .42, (13, 0), 23.9)
    bmesh.ops.remove_doubles(m.bm, verts=m.bm.verts, dist=.0005)
    bmesh.ops.recalc_face_normals(m.bm, faces=m.bm.faces); m.bitir()


OZEL = {"KusTasKopru01": kopru_kus, "TasKopru02": kopru_insan, "CanKulesi02": can_kulesi, "DegirmenGovde01": degirmen, "MayorsHouse01": baskan_evi,
        "HeadOffice01": genel_mudurluk, "HarborMaster01": liman_bayragi, "PipeBridge01": boru_koprusu}

if __name__ == "__main__":
    A = sys.argv[sys.argv.index("--") + 1:]
    P, T = map(int, A[0].split("/")); os.makedirs(A[2], exist_ok=True)
    for i, y in enumerate(sorted(glob.glob(A[1] + "/*.fbx"))):
        ad = os.path.basename(y)[:-4]
        if i % T != P or ad.endswith("Ic") or (A[3:] and ad not in A[3:]): continue
        ob = oku(y); s = [round(boya(ob), 1)]
        if ad in OZEL: OZEL[ad](ob, ad); s.append("özel")
        if ad not in ("KusTasKopru01", "TasKopru02", "AhsapKopru02", "PipeBridge01", "CanKulesi02", "Bastion01", "Bastion02", "DegirmenKanat01", "YikikDegirmen01"):
            for o in ob:
                if "Carpisma" in o.name: continue
                m = Mesh(o); n = kokle(m); m.bitir()
                if any(n): s += n
        if any(s): yaz(os.path.join(A[2], ad + ".fbx"), ob); print("ONARILDI", ad, "boya m2 / basamak, direk, kapı:", s)
