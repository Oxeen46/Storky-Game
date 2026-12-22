# Storky · Ev kiti (YapiKiti.py üstüne): bloklardan ev tipi kurar.
#
# Kullanım (arka planda, canlı oturuma dokunmaz):
#   exec(open(r"...\Kaynak\Blender\YapiKiti.py", encoding="utf-8").read())
#   exec(open(r"...\Kaynak\Blender\EvKiti.py", encoding="utf-8").read())
#   ev_kur(Model("VillaEv01_Krem"), tanim, renk) ; m.bitir(klasor, tarih)
#
# Tanım: {"bloklar": [Blok...], "kapi": x, "ekler": {...}}. Model +Y'ye (yola) bakar,
# pivot tabanın ortası. Ölçüler metre; Kuş Adası için olcek=0.63 ile kat, kapı ve pencere küçülür
# (MODEL_STANDARDI bölüm 3). Pencereler hafif: çerçeve bloğu + gömük görünen cam + düz kepenk
# (~16 üçgen), çünkü bir evde 10-20 pencere var ve ev bütçesi 300-1.200 üçgen (bölüm 4).

import math
from mathutils import Vector, Matrix


# ---------------------------------------------------------------- Ölçüler
class Olcu:
    def __init__(self, olcek=1.0):
        self.o = olcek
        self.kat = 3.0 * olcek          # kat yüksekliği
        self.taban = 0.3 * olcek        # zemin kat döşemesi
        self.pen_gen = 1.0 * olcek
        self.pen_yuk = 1.3 * olcek
        self.pen_z = 0.9 * olcek        # pencere altı, kat döşemesinden
        self.pen_aralik = 4.0 * olcek
        self.kapi_gen = 1.0 * olcek if olcek < 0.9 else 1.1
        self.kapi_yuk = 2.1 * olcek if olcek < 0.9 else 2.2


# ---------------------------------------------------------------- Blok
class Blok:
    """Eksen hizalı ev bloğu. cati: 'kirma', 'bes', 'piramit', 'duz'. yon: beşik mahyası ('x'/'y')."""
    def __init__(self, x0, y0, x1, y1, kat=1, cati="kirma", yon="x", egim=0.22, ana=False):
        self.x0, self.y0, self.x1, self.y1 = x0, y0, x1, y1
        self.kat, self.cati, self.yon, self.egim, self.ana = kat, cati, yon, egim, ana

    @property
    def gen(self): return self.x1 - self.x0
    @property
    def der(self): return self.y1 - self.y0
    @property
    def cx(self): return (self.x0 + self.x1) / 2
    @property
    def cy(self): return (self.y0 + self.y1) / 2

    def ust(self, O): return O.taban + self.kat * O.kat

    def icinde(self, x, y, z, O):
        return self.x0 < x < self.x1 and self.y0 < y < self.y1 and -1 < z < self.ust(O)


# ---------------------------------------------------------------- Parçalar
YON_ACI = {"+y": 0.0, "-y": math.pi, "+x": -math.pi / 2, "-x": math.pi / 2}


def _P(nokta, yon):
    R = Matrix.Rotation(YON_ACI[yon], 3, 'Z')
    base = Vector(nokta)
    return (lambda dx, dn, dz: base + R @ Vector((dx, dn, dz))), YON_ACI[yon]


def hafif_pencere(m, nokta, yon, gen, yuk, cerceve, cam="D11.13", kepenk=None):
    P, aci = _P(nokta, yon)
    c = 0.06
    m._kutu_r(P(0, c / 2, yuk / 2), (gen, c, yuk + 0.1), aci, cerceve)
    m._levha(P(0, c + 0.012, yuk / 2), gen - 0.22, yuk - 0.22, aci, cam)
    if kepenk:
        kg = gen * 0.48
        for s in (-1, 1):
            m._levha(P(s * (gen / 2 + kg / 2 + 0.04), 0.04, yuk / 2), kg, yuk, aci, kepenk)


def vitrin(m, nokta, yon, gen, yuk, cerceve, cam="D11.13"):
    """Dükkân camı: kalın çerçeve, iki bölmeli cam."""
    P, aci = _P(nokta, yon)
    c = 0.08
    m._kutu_r(P(0, c / 2, yuk / 2), (gen, c, yuk), aci, cerceve)
    yg = (gen - 0.3) / 2
    for s in (-1, 1):
        m._levha(P(s * (yg / 2 + 0.05), c + 0.012, yuk / 2 + 0.05), yg, yuk - 0.35, aci, cam)


def tente(m, nokta, yon, gen, cikis, dusus, renkler, serit=5):
    """Duvardan eğimli çıkan çizgili tente: 8 cm kalın kumaş, önde sarkan dilimli etek, iki yanda metal kol (Oturum 37).
    nokta: tentenin duvardaki üst-orta noktası."""
    P, aci = _P(nokta, yon)
    kal, etek = 0.08, 0.3
    on = lambda x, dn, dz: P(x, cikis + dn, -dusus + dz)
    for i in range(serit):
        a, b = -gen / 2 + gen * i / serit, -gen / 2 + gen * (i + 1) / serit
        h = renkler[i % len(renkler)]
        m.kalin_levha([P(a, 0, 0), P(b, 0, 0), on(b, 0, 0), on(a, 0, 0)], kal, h, h)
        # etek: ortası daha uzun üç köşeli dilim, 6 cm kalın
        c = (a + b) / 2
        cev = [(a, 0.0), (a, -etek * 0.72), (c, -etek), (b, -etek * 0.72), (b, 0.0)]
        dis = [m.bm.verts.new(on(x, 0.002, z)) for x, z in cev]
        ic = [m.bm.verts.new(on(x, -0.06, z)) for x, z in cev]
        yon_v = P(0, 1, 0) - P(0, 0, 0)
        f = m.bm.faces.new(dis)
        f.normal_update()
        ters = f.normal.dot(yon_v) < 0
        g = m.bm.faces.new(list(reversed(ic)))
        y = [m.bm.faces.new((dis[(k + 1) % 5], dis[k], ic[k], ic[(k + 1) % 5])) for k in range(5)]
        if ters:
            for q in [f, g] + y:
                q.normal_flip()
        m._boya([f, g] + y, h)
    for s in (-1, 1):                                       # taşıyıcı kollar
        p, q = P(s * (gen / 2 - 0.12), 0.0, -dusus - 0.25), P(s * (gen / 2 - 0.12), cikis - 0.08, -dusus - 0.1)
        d = q - p
        r = bmesh.ops.create_cone(m.bm, cap_ends=False, segments=5, radius1=0.035, radius2=0.035, depth=d.length)
        bmesh.ops.transform(m.bm, matrix=Matrix.Translation((p + q) / 2) @ d.to_track_quat('Z', 'Y').to_matrix().to_4x4(), verts=r["verts"])
        m._boya(list({f for v in r["verts"] for f in v.link_faces}), "D11.2")


def saksi(m, x, y, z, cicek, olcek=1.0):
    gercek_saksi(m, x, y, z, cicek, olcek)


def cati_kur(m, b, O, hucre, alin, sacak):
    z = b.ust(O)
    if b.cati == "duz":
        m.kutu((b.cx, b.cy, z + 0.25), (b.gen + 0.2, b.der + 0.2, 0.5), alin)   # parapet bloğu
        m.carpisma_kutu((b.cx, b.cy, (z - 1.0 + z + 0.5) / 2), (b.gen + 0.2, b.der + 0.2, z + 1.5))
        return z + 0.5
    if b.cati == "bes":
        aciklik = b.der if b.yon == "x" else b.gen
        yuk = aciklik * b.egim + 0.3
        m.bes_cati((b.cx, b.cy, z), b.gen, b.der, yuk, hucre, sacak=sacak, yon=b.yon, alin_hucre=alin)
        L = (b.gen if b.yon == "x" else b.der) / 2 + sacak
        W = (b.der if b.yon == "x" else b.gen) / 2 + sacak
        if b.yon == "x":
            pts = [(b.cx + s * L, b.cy + t * W, z) for s in (-1, 1) for t in (-1, 1)] + \
                  [(b.cx + s * L, b.cy, z + yuk) for s in (-1, 1)]
        else:
            pts = [(b.cx + t * W, b.cy + s * L, z) for s in (-1, 1) for t in (-1, 1)] + \
                  [(b.cx, b.cy + s * L, z + yuk) for s in (-1, 1)]
        m.carpisma_kabuk(pts)
        return z + yuk
    # kırma ve piramit
    yuk = min(b.gen, b.der) * b.egim + 0.3
    if b.cati == "piramit" or abs(b.gen - b.der) < 0.05:
        gen = b.der + 0.002
        m.kirma_cati((b.cx, b.cy, z), gen, b.der, yuk, hucre, sacak=sacak)
        sir = [(b.cx, b.cy, z + yuk)]
        g, d = gen / 2 + sacak, b.der / 2 + sacak
    else:
        m.kirma_cati((b.cx, b.cy, z), b.gen, b.der, yuk, hucre, sacak=sacak)
        g, d = b.gen / 2 + sacak, b.der / 2 + sacak
        if b.gen >= b.der:
            mx = max(g - d, 0.0)
            sir = [(b.cx - mx, b.cy, z + yuk), (b.cx + mx, b.cy, z + yuk)]
        else:
            my = max(d - g, 0.0)
            sir = [(b.cx, b.cy - my, z + yuk), (b.cx, b.cy + my, z + yuk)]
    pts = [(b.cx + s * g, b.cy + t * d, z) for s in (-1, 1) for t in (-1, 1)] + sir
    m.carpisma_kabuk(pts)
    return z + yuk


def _duvar_kenarlari(b):
    """(yon, başlangıç, bitiş) dış yüz çizgileri."""
    return [("+y", (b.x0, b.y1), (b.x1, b.y1)), ("-y", (b.x1, b.y0), (b.x0, b.y0)),
            ("+x", (b.x1, b.y1), (b.x1, b.y0)), ("-x", (b.x0, b.y0), (b.x0, b.y1))]


NORMAL = {"+y": (0, 1), "-y": (0, -1), "+x": (1, 0), "-x": (-1, 0)}


def pencereler(m, bloklar, b, O, renk, atla):
    """Bloğun açık yüzlerine kat kat pencere dizer. atla(yon, x, y, kat) True ise o yer boş kalır."""
    for yon, a, c in _duvar_kenarlari(b):
        L = math.dist(a, c)
        n = max(1, int(L / O.pen_aralik + 0.5)) if L > 2.2 * O.o else 0
        nx, ny = NORMAL[yon]
        for f in range(b.kat):
            z = O.taban + f * O.kat + O.pen_z
            for i in range(n):
                t = (i + 0.5) / n
                x = a[0] + (c[0] - a[0]) * t
                y = a[1] + (c[1] - a[1]) * t
                qx, qy, qz = x + nx * 0.4, y + ny * 0.4, z + 0.5
                if any(o is not b and o.icinde(qx, qy, qz, O) for o in bloklar):
                    continue
                if atla(yon, x, y, f):
                    continue
                hafif_pencere(m, (x, y, z), yon, O.pen_gen, O.pen_yuk, renk["cerceve"],
                              kepenk=renk.get("kepenk"))


# ---------------------------------------------------------------- Ev
def ev_kur(m, tanim, renk, olcek=1.0):
    """tanim: bloklar, kapi (x, ana bloğun önünde), ekler. renk: duvar, cati, cerceve, kepenk, kapi, taban."""
    O = Olcu(olcek)
    bloklar = tanim["bloklar"]
    ana = next((b for b in bloklar if b.ana), bloklar[0])
    ek = tanim.get("ekler", {})
    sacak = 0.45 * olcek

    # taban (yamaçta gömülür) ve duvarlar
    for b in bloklar:
        m.kutu((b.cx, b.cy, (O.taban - 1.0) / 2), (b.gen + 0.24, b.der + 0.24, O.taban + 1.0),
               renk["taban"], ust=True)
        z1 = b.ust(O)
        m.kutu((b.cx, b.cy, (O.taban + z1) / 2), (b.gen, b.der, z1 - O.taban), renk["duvar"],
               ust=(b.cati == "duz"))
        m.carpisma_kutu((b.cx, b.cy, (z1 - 1.0) / 2), (b.gen, b.der, z1 + 1.0))
        # katlar arası ince silme (iki katlılarda)
        if b.kat >= 2:
            m.kutu((b.cx, b.cy, O.taban + O.kat), (b.gen + 0.12, b.der + 0.12, 0.16 * olcek),
                   renk.get("silme", renk["taban"]))

    # çatılar
    tepe = {}
    for b in bloklar:
        tepe[id(b)] = cati_kur(m, b, O, renk["cati"], renk["duvar"], sacak)

    # kapı ve basamak
    kx = tanim.get("kapi", ana.cx)
    m.kapi((kx, ana.y1, O.taban), "+y", gen=O.kapi_gen, yuk=O.kapi_yuk, kanat=renk["kapi"],
           kasa=renk["cerceve"], kemer=tanim.get("kemerli_kapi", False))
    m.kutu((kx, ana.y1 + 0.45 * olcek, O.taban / 2), (O.kapi_gen + 0.7, 0.9 * olcek, O.taban), renk["taban"])

    # balkon
    blk = ek.get("balkon")          # (x, kat, gen)
    if blk and ana.kat > blk[1]:
        bx, bk, bg = blk
        bz = O.taban + bk * O.kat
        m.kutu((bx, ana.y1 + 0.6, bz - 0.09), (bg, 1.2, 0.18), renk["taban"], alt=True)
        m.kutu((bx, ana.y1 + 1.14, bz + 0.45), (bg, 0.12, 0.9), renk.get("silme", renk["duvar"]))
        for s in (-1, 1):
            m.kutu((bx + s * (bg / 2 - 0.06), ana.y1 + 0.6, bz + 0.45), (0.12, 0.96, 0.9), renk.get("silme", renk["duvar"]))
        hafif_pencere(m, (bx, ana.y1, bz + 0.14), "+y", 1.0, 2.0, renk["cerceve"], kepenk=renk.get("kepenk"))
        kg = min(1.1, bg / 2 - 0.35)
        for s in (-1, 1):
            balkon_kasasi(m, bx + s * (bg / 2 - kg / 2 - 0.15), ana.y1 + 1.2, bz + 0.55, kg, renk.get("cicek", "D12.2"))
        m.carpisma_kutu((bx, ana.y1 + 0.6, bz + 0.36), (bg, 1.2, 0.9))

    # dış merdiven (Ege): ana bloğun -x yüzü boyunca, önden arkaya yükselir
    mer = ek.get("merdiven")
    if mer and ana.kat >= 2:
        adim = 6
        en = 1.0 * olcek
        boy = (ana.der - 1.2) / (adim + 1)
        x = ana.x0 - en / 2
        for i in range(adim):
            y = ana.y1 - 0.4 - boy * (i + 0.5)
            h = O.taban + O.kat * (i + 1) / adim
            m.kutu((x, y, (h - 0.6) / 2), (en, boy + 0.01, h + 0.6), renk["duvar"])
        sah_y = ana.y1 - 0.4 - boy * adim - boy / 2
        h = O.taban + O.kat
        m.kutu((x, sah_y, (h - 0.6) / 2), (en, boy, h + 0.6), renk["duvar"])
        m.kapi((ana.x0, sah_y, h), "-x", gen=O.kapi_gen * 0.9, yuk=O.kapi_yuk * 0.95,
               kanat=renk["kapi"], kasa=renk["cerceve"])
        ust_y, alt_y = ana.y1 - 0.4, sah_y - boy / 2
        m.carpisma_kabuk([(ana.x0 - en, ust_y, -0.6), (ana.x0, ust_y, -0.6), (ana.x0 - en, alt_y, -0.6),
                          (ana.x0, alt_y, -0.6), (ana.x0 - en, ust_y, O.taban + 0.3), (ana.x0, ust_y, O.taban + 0.3),
                          (ana.x0 - en, alt_y, h), (ana.x0, alt_y, h)])

    # pergola (ahşap)
    per = ek.get("pergola")         # (x0, y0, x1, y1)
    if per:
        px0, py0, px1, py1 = per
        h = 2.5 * olcek
        ah = renk.get("ahsap", "D3.2")
        for x in (px0 + 0.1, px1 - 0.1):
            for y in (py0 + 0.1, py1 - 0.1):
                m.kutu((x, y, h / 2), (0.18, 0.18, h), ah, ust=False)
        for y in (py0 + 0.1, py1 - 0.1):
            m.kutu(((px0 + px1) / 2, y, h + 0.1), (px1 - px0 + 0.3, 0.16, 0.2), ah, alt=True)
        n = max(3, int((px1 - px0) / 0.8))
        for i in range(n):
            x = px0 + (px1 - px0) * (i + 0.5) / n
            m.kutu((x, (py0 + py1) / 2, h + 0.25), (0.1, py1 - py0 + 0.3, 0.1), ah, alt=True)
        m.carpisma_kutu(((px0 + px1) / 2, (py0 + py1) / 2, h + 0.15), (px1 - px0 + 0.3, py1 - py0 + 0.3, 0.3))

    # baca
    bac = ek.get("baca")            # (x, y) ana blok üstünde
    if bac:
        bx, by = bac
        z0 = ana.ust(O)
        h = (tepe[id(ana)] - z0) + 0.8 * olcek
        m.kutu((bx, by, z0 + h / 2), (0.7 * olcek, 0.7 * olcek, h), renk["duvar"], ust=False)
        m.kutu((bx, by, z0 + h + 0.08), (0.9 * olcek, 0.9 * olcek, 0.16), renk["taban"], alt=True)

    # tente ve vitrin (dükkânlı ev)
    dk = ek.get("dukkan")           # {"vitrin": [x...], "tente": (gen, renkler)}
    vit_x = []
    if dk:
        for vx in dk["vitrin"]:
            vitrin(m, (vx, ana.y1, O.taban + 0.15), "+y", 2.4, 2.2, renk["cerceve"])
            vit_x.append(vx)
        tg, tr = dk["tente"]
        tente(m, (ana.cx, ana.y1, O.taban + 2.75), "+y", tg, 1.5, 0.55, tr)

    # saksılar kapı yanında
    for s in ek.get("kapi_saksi", ()):
        saksi(m, kx + s * (O.kapi_gen / 2 + 0.45), ana.y1 + 0.45, 0.0, renk.get("cicek", "D12.2"), olcek)

    # pencereler (kapı, balkon, vitrin ve merdiven yerleri boş kalır)
    def atla(yon, x, y, kat):
        if yon == "+y" and kat == 0 and abs(x - kx) < 1.4 * olcek:
            return True
        if yon == "+y" and kat == 0 and any(abs(x - v) < 1.9 for v in vit_x):
            return True
        if blk and yon == "+y" and kat == blk[1] and abs(x - blk[0]) < blk[2] / 2 + 0.6:
            return True
        if mer and yon == "-x" and abs(x - ana.x0) < 0.01:      # merdivenin yaslandığı yüz: yalnızca üst katta, kapıdan uzakta (not 57)
            return kat == 0 or y < sah_y + 1.3 * olcek
        return False

    for b in bloklar:
        pencereler(m, bloklar, b, O, renk, atla)
    return m
