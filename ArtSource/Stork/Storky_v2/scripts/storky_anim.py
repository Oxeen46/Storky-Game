# Storky v2 · animasyon kütüphanesi: poz yardımcıları + 24 animasyon + Carry katmanı.
# Yerel eksen sözleşmesi (iskelet kurulumundan):
#   Gövde/boyun/baş/gaga/bacak/kuyruk: yerel X = dünya X.
#     Spine/Neck/Head: +X dönüş = öne/aşağı. Bacak kemikleri: +X = geriye savurma. Kuyruk: +X = yukarı.
#     Gaga (alt çene): +X = çene aşağı (ağız açılır). Y dönüşü (gövde): + = sağa yatış (sol taraf yukarı).
#   Kanat kemikleri: yerel Z yukarı. X dönüşü + = kanat ucu yukarı (iki tarafta aynı).
#     Z dönüşü: .L'de + = geriye süpürme, .R'de + = öne süpürme. Y: .L'de + = ön kenar aşağı, .R'de tersi.
#   Foot_IK / Leg_Pole kontrolleri: yerel konum = (dx, -dy, -dz) dünya farkı (Rx180 eksenleri).
import math

KOPYALA = lambda d: {k: dict(v) for k, v in d.items()}

def birlestir(*pozlar):
    sonuc = {}
    for p in pozlar:
        for kemik, deger in p.items():
            sonuc.setdefault(kemik, {}).update(deger)
    return sonuc

def rot(**kw):
    return {"rot": (kw.get("x", 0.0), kw.get("y", 0.0), kw.get("z", 0.0))}

def konum(x=0.0, y=0.0, z=0.0):
    return {"loc": (x, y, z)}

# ---------------------------------------------------------------- Kanat kurucu
def kanat(sfx, flap=(0, 0, 0, 0), geri=(0, 0, 0, 0), on_kenar_asagi=(0, 0, 0, 0)):
    """flap: 4 kemik için yukarı +derece; geri: geriye süpürme; on_kenar_asagi: pitch."""
    ad = ["WingUpper", "WingFore", "WingHand", "WingTip"]
    sol = (sfx == ".L")
    p = {}
    for i, a in enumerate(ad):
        z = geri[i] if sol else -geri[i]
        y = on_kenar_asagi[i] if sol else -on_kenar_asagi[i]
        p[a + sfx] = rot(x=flap[i], y=y, z=z)
    return p

def kanatlar(flap=(0, 0, 0, 0), geri=(0, 0, 0, 0), pitch=(0, 0, 0, 0)):
    return birlestir(kanat(".L", flap, geri, pitch), kanat(".R", flap, geri, pitch))

def kanat_fark(sol, sag):
    return birlestir(kanat(".L", *sol), kanat(".R", *sag))

# ---------------------------------------------------------------- Boyun, baş, gaga, gövde, kuyruk
def boyun(n1=0, n2=0, n3=0, n4=0, bas=0, yaw=0.0):
    p = {"Neck_01": rot(x=n1, y=yaw * 0.2), "Neck_02": rot(x=n2, y=yaw * 0.3),
         "Neck_03": rot(x=n3, y=yaw * 0.3), "Neck_04": rot(x=n4, y=yaw * 0.2), "Head": rot(x=bas)}
    return p

def gaga(acik=0.0):
    return {"Beak": rot(x=acik)}

def govde(sp1=0.0, sp2=0.0, yat=0.0, z=0.0, y=0.0):
    p = {"Spine_01": {"rot": (sp1, yat, 0.0), "loc": (0.0, 0.0, 0.0)}, "Spine_02": rot(x=sp2)}
    # Spine_01 yerel eksen: X dünya X, Y -Y yönü, Z aşağı -> konum yerelde (x, y_yerel, z_yerel)
    p["Spine_01"]["loc"] = (0.0, -y, -z)
    return p

def kuyruk(yelpaze=0.0, yukari=0.0):
    return {"Tail_C": rot(x=yukari), "Tail_L": rot(x=yukari, z=-yelpaze), "Tail_R": rot(x=yukari, z=yelpaze)}

# ---------------------------------------------------------------- Bacak kurucu (IK ayak hedefi + uyluk FK)
REST_AYAK = {".L": (0.09, 0.05, 0.012), ".R": (-0.09, 0.05, 0.012)}

def bacak(sfx, ayak_dy=0.0, ayak_dz=0.0, ayak_dx=0.0, uyluk=0.0, parmak=0.0, pole_dx=0.0):
    """ayak_dy: dünya +Y (geri) farkı; ayak_dz: yukarı; uyluk: + geriye."""
    return {
        "Thigh" + sfx: rot(x=uyluk),
        "Foot_IK" + sfx: {"loc": (ayak_dx, -ayak_dy, -ayak_dz), "rot": (parmak, 0.0, 0.0)},
        "Leg_Pole" + sfx: {"loc": (pole_dx, 0.0, 0.0)},
    }

def bacaklar(dy=0.0, dz=0.0, uyluk=0.0, parmak=0.0):
    return birlestir(bacak(".L", dy, dz, 0.0, uyluk, parmak), bacak(".R", dy, dz, 0.0, uyluk, parmak))

# ---------------------------------------------------------------- Ana pozlar
DURUS = {}  # dinlenme (kanatlar açık): her şey 0

# Katlı kanat: üst kol aşağı-geri, ön kol öne katlı, el geriye
def kanat_kat(k=1.0):
    return kanatlar(flap=(-80 * k, 155 * k, -150 * k, 40 * k), geri=(0, 0, 0, 0), pitch=(0, 0, 0, 0))

# Uçuş: bacaklar geriye toplu
def bacak_toplu(k=1.0):
    return bacaklar(dy=0.64 * k, dz=0.59 * k, uyluk=88 * k, parmak=-25 * k)

def kanat_acik(yukari=0.0, geri=0.0):
    """Süzülme açıklığı: hafif yukarı eğimli, uçlar rahat."""
    return kanatlar(flap=(yukari, yukari * 0.8, yukari * 0.6, yukari * 0.5), geri=(geri, geri * 0.6, geri * 0.3, 0))

# ---------------------------------------------------------------- Uygulama (Blender içinde)
def sifirla(rig):
    for pb in rig.pose.bones:
        pb.location = (0, 0, 0)
        pb.rotation_euler = (0, 0, 0)

def uygula(rig, poz):
    sifirla(rig)
    for ad, d in poz.items():
        pb = rig.pose.bones[ad]
        if "rot" in d:
            pb.rotation_euler = tuple(math.radians(a) for a in d["rot"])
        if "loc" in d:
            pb.location = d["loc"]

# Test pozları (hızlı görsel kontrol)
TEST_POZLARI = {
    "kat": birlestir(kanat_kat(1.0), boyun(8, -6, 10, -8, 4)),
    "suzul": birlestir(kanat_acik(6, 8), bacak_toplu(1.0), boyun(18, 6, -4, -8, 10)),
}

TEST_POZLARI["kat2"] = birlestir(kanatlar(flap=(-80, 155, -150, 40), geri=(0, 0, 0, 0)), boyun(6, -4, 8, -6, 2))
TEST_POZLARI["kat3"] = birlestir(kanatlar(flap=(-70, 150, -145, 45), geri=(14, 0, 0, 0), pitch=(0, 0, 0, 0)), boyun(6, -4, 8, -6, 2))
