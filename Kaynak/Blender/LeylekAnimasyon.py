# Storky · Leylek animasyonları (A grubu: oynanış, B grubu: hikâye ve NPC)
#
# Blender'da, LeylekUret.py ile kurulmuş "Iskelet" açıkken çalıştırılır:
#   exec(open(r"...\Kaynak\Blender\LeylekUret.py").read())
#   exec(open(r"...\Kaynak\Blender\LeylekAnimasyon.py").read()); hepsini_uret()
# Her klip ayrı bir Action'dır; 30 kare/sn, root motion yok (hareketi oyun kodu sürer).
# Pozlar dünya eksenleriyle yazılır (kemiğin dinlenme duruşuna göre):
#   X: burun yukarı / öne eğilme (−), Y: sağ kanat ucu aşağı (+), Z: sola dönme (+).
# Sağ (_R) için yazılan dönüş, sol (_L) kemiğe aynalanarak uygulanır.

import bpy, math
from mathutils import Vector, Quaternion, Euler, Matrix

FPS = 30

# ---------------------------------------------------------------- Poz yardımcıları
def _ia():
    return bpy.data.objects[ISKELET_ADI]


def _yerel_eksen(kemik, eksen):
    R = _ia().data.bones[kemik].matrix_local.to_3x3()
    return (R.transposed() @ Vector(eksen)).normalized()


def q(kemik, *donusler):
    """Dünya eksenli dönüşleri (eksen, derece) kemiğin yerel quaternion'una çevirir."""
    sonuc = Quaternion()
    for eksen, derece in donusler:
        e = {"X": (1, 0, 0), "Y": (0, 1, 0), "Z": (0, 0, 1)}[eksen] if isinstance(eksen, str) else eksen
        e = Vector(e)
        if kemik.endswith("_L"):
            e = Vector((e.x, -e.y, -e.z))
        sonuc = sonuc @ Quaternion(_yerel_eksen(kemik, e), math.radians(derece))
    return sonuc


def iki(ad, *donusler):
    """Sağ ve sol kemik için aynalı dönüş."""
    return {ad + "_R": q(ad + "_R", *donusler), ad + "_L": q(ad + "_L", *donusler)}


def katli():
    p = {}
    for ad, (x, yy, z) in KATLI_KANAT.items():
        for s, k in (("R", 1), ("L", -1)):
            p[ad + "_" + s] = Euler((math.radians(x), math.radians(yy * k), math.radians(z * k)), 'XYZ').to_quaternion()
    return p


def karistir(a, b, t):
    """İki pozu (kemik → quaternion) t oranında karıştırır."""
    p = {}
    for k in set(a) | set(b):
        qa, qb = a.get(k, Quaternion()), b.get(k, Quaternion())
        p[k] = qa.slerp(qb, t)
    return p


def birlestir(*pozlar):
    """Pozları üst üste koyar; aynı kemikte dönüşler çarpılır."""
    p = {}
    for poz in pozlar:
        for k, v in poz.items():
            if k.startswith("@"):
                p[k] = v
            else:
                p[k] = p.get(k, Quaternion()) @ v
    return p


def konum(dz=0.0, dy=0.0):
    """Kalça konum kayması (dünya ekseninde metre)."""
    return {"@Kalca": Vector((0, dy, dz))}

# ---------------------------------------------------------------- Temel pozlar
def boyun_ucus():
    return {
        "Omurga2": q("Omurga2", ("X", -25)),
        "Boyun1": q("Boyun1", ("X", -35)),
        "Boyun2": q("Boyun2", ("X", -20)),
        "Boyun3": q("Boyun3", ("X", -5)),
        "Bas": q("Bas", ("X", 75)),
    }


def bacak_geride():
    p = {}
    p.update(iki("Uyluk", ("X", -78)))
    p.update(iki("Tarsus", ("X", 8)))
    p.update(iki("Parmak", ("X", -40)))
    return p


def ucus():
    return birlestir(boyun_ucus(), bacak_geride())


def kanat(asagi=0.0, ileri=0.0, burgu=0.0, dirsek=0.0, bilek=0.0, uc=0.0, yelpaze=0.0):
    """Açık kanat ayarı. asagi: uç aşağı (+); ileri: süpürme öne (+); burgu: ön kenar yukarı (+);
    dirsek / bilek: dış parçanın ek aşağı açısı; uc: uç tüyler aşağı; yelpaze: uç tüyleri aç (+) / topla (−)."""
    p = {}
    p.update(iki("UstKol", ("Y", asagi), ("Z", ileri), ("X", burgu)))
    p.update(iki("OnKol", ("Y", dirsek)))
    p.update(iki("El", ("Y", bilek)))
    p.update(iki("UcTuylerIc", ("Y", uc), ("Z", yelpaze)))
    p.update(iki("UcTuylerDis", ("Y", uc), ("Z", -yelpaze * 0.4)))
    return p


def yari_acik(t=0.4):
    return karistir(katli(), {}, t)


def kuyruk(asagi=0.0, yelpaze=0.0):
    p = {"Kuyruk": q("Kuyruk", ("X", asagi))}
    p.update({"Kuyruk_R": q("Kuyruk_R", ("Z", yelpaze)), "Kuyruk_L": q("Kuyruk_L", ("Z", yelpaze))})
    return p


def bacak(s, uyluk=0.0, incik=0.0, tarsus=0.0, parmak=0.0):
    return {
        "Uyluk_" + s: q("Uyluk_" + s, ("X", uyluk)),
        "Incik_" + s: q("Incik_" + s, ("X", incik)),
        "Tarsus_" + s: q("Tarsus_" + s, ("X", tarsus)),
        "Parmak_" + s: q("Parmak_" + s, ("X", parmak)),
    }


def govde(egilme=0.0, boyun=0.0, bas=0.0, yana=0.0):
    """egilme: gövde burnu yukarı (+); boyun: öne eğilme (−); bas: baş burnu yukarı (+); yana: baş yana dönme."""
    return {
        "Kalca": q("Kalca", ("X", egilme)),
        "Boyun1": q("Boyun1", ("X", boyun)),
        "Boyun2": q("Boyun2", ("X", boyun * 0.6)),
        "Bas": q("Bas", ("X", bas), ("Z", yana)),
    }

# ---------------------------------------------------------------- Klip yazımı
def klip(ad, kareler, dongu=False):
    """kareler: [(kare, poz), ...]. Poz, kemik → quaternion (+ "@Kalca" konumu)."""
    ia = _ia()
    act = bpy.data.actions.get(ad)
    if act:
        bpy.data.actions.remove(act)
    act = bpy.data.actions.new(ad)
    act.use_fake_user = True
    ia.animation_data_create()
    ia.animation_data.action = act
    kemikler = [b.name for b in ia.data.bones]
    onceki = {}
    for kare, poz in kareler:
        for pb in ia.pose.bones:
            pb.rotation_mode = 'QUATERNION'
            qq = poz.get(pb.name, Quaternion()).normalized()
            # quaternion yön sürekliliği
            if pb.name in onceki and onceki[pb.name].dot(qq) < 0:
                qq = -qq
            onceki[pb.name] = qq
            pb.rotation_quaternion = qq
            pb.location = (0, 0, 0)
            pb.scale = (1, 1, 1)
            if pb.name == "Kalca" and "@Kalca" in poz:
                R = ia.data.bones["Kalca"].matrix_local.to_3x3()
                pb.location = R.transposed() @ poz["@Kalca"]
            pb.keyframe_insert("rotation_quaternion", frame=kare, group=pb.name)
            pb.keyframe_insert("location", frame=kare, group=pb.name)
    act.frame_range = (kareler[0][0], kareler[-1][0])
    act.use_frame_range = True
    act.use_cyclic = dongu
    act["dongu"] = dongu
    return act


def dongu_ekle(kareler, son):
    """Döngünün son karesi ilk kareyle birebir aynı."""
    return kareler + [(son, kareler[0][1])]

# ---------------------------------------------------------------- Klipler
def bekleme():
    k = []
    for f, s in ((0, 0.0), (15, 1.0), (30, 0.0), (45, -1.0)):
        k.append((f, birlestir(katli(), govde(egilme=1.5 * s, bas=-2 * s, yana=5 * s), konum(dz=0.004 * s),
                               kuyruk(asagi=2 * s))))
    return klip("Bekleme", dongu_ekle(k, 60), True)


# ---------------------------------------------------------------- Adım klipleri (IK ile, kaymasız)
# Ayak yolu tasarlanır: yerdeyken sabit hızla geriye, havadayken kavisle öne. Incik ve Tarsus IK ile çözülür,
# kemik dönüşleri her kareye yazılır, sonra IK kaldırılır. Klibin "doğal hızı" (m/sn, oynatma hızı 1'de)
# = adim / (durus * kare / FPS). Unity'de LeylekModel adım hızını gerçek hıza böler; ayak yere sabit kalır.
ADIM = {
    # kare: döngü uzunluğu; adim: yerdeyken ayağın geri kaydığı yol (m); durus: döngünün yerde geçen oranı;
    # kaldir: havadaki ayağın en yüksek kalkışı (m); cokme: kalçanın inişi (m); sekme: adım başına kalça sekmesi (m)
    "Yurume": dict(kare=24, adim=0.56, durus=0.36, kaldir=0.09, cokme=0.10, sekme=0.012, uyluk=0.60),
    "Kosma": dict(kare=24, adim=0.56, durus=0.16, kaldir=0.15, cokme=0.08, sekme=0.035, uyluk=0.50),
}


def dogal_hiz(ad):
    a = ADIM[ad]
    return a["adim"] / (a["durus"] * a["kare"] / FPS)


def katli_oran(t):
    """Katlı kanat pozunun t oranı (Euler ölçekli; t=0 açık, 1 katlı)."""
    p = {}
    for ad, (x, yy, z) in KATLI_KANAT.items():
        for s, k in (("R", 1), ("L", -1)):
            p[ad + "_" + s] = Euler((math.radians(x * t), math.radians(yy * k * t), math.radians(z * k * t)), 'XYZ').to_quaternion()
    return p


def _ayak(a, u):
    """u: döngü evresi (0–1, 0'da ayak önde yere basar). Dönüş: (y, z kalkış, yerde mi, salınım ilerlemesi)."""
    d, s = a["adim"], a["durus"]
    if u < s:
        return d / 2 - d * u / s, 0.0, True, 0.0
    p = (u - s) / (1 - s)
    e = p * p * (3 - 2 * p)
    return -d / 2 + d * e, a["kaldir"] * math.sin(math.pi * p), False, p


def adim_klibi(ad, ust):
    """ust(f, u): bacak dışındaki poz (kanat, gövde, kuyruk; konum verilmez)."""
    a = ADIM[ad]
    n = a["kare"]
    ia = _ia()
    sahne = bpy.context.scene
    # kalça sekmesi: her ayak basışında en alçak (iki kez / döngü)
    def kalca_z(u):
        return -a["cokme"] - a["sekme"] * 0.5 * (1 + math.cos(4 * math.pi * (u - a["durus"] * 0.5)))
    kareler = []
    for f in range(n + 1):
        u = f / n
        p = ust(f, u)
        for s, faz in (("R", 0.0), ("L", 0.5)):
            yy, _, _, _ = _ayak(a, (u + faz) % 1.0)
            p = birlestir(p, {"Uyluk_" + s: q("Uyluk_" + s, ("X", math.degrees(math.asin(max(-1, min(1, yy * a["uyluk"] / 0.095))))))})
        p["@Kalca"] = Vector((0, 0, kalca_z(u)))
        kareler.append((f, p))
    act = klip(ad, kareler, True)

    # IK hedefleri
    hedefler, kisitlar = {}, []
    for s, x in (("R", 1), ("L", -1)):
        h = bpy.data.objects.new("IKHedef_" + s, None)
        sahne.collection.objects.link(h)
        kut = bpy.data.objects.new("IKKutup_" + s, None)
        sahne.collection.objects.link(kut)
        kut.location = (x * 0.064, -0.6, 0.25)          # topuk (incik-tarsus eklemi) geriye bükülür
        c = ia.pose.bones["Tarsus_" + s].constraints.new('IK')
        c.target, c.pole_target, c.chain_count, c.pole_angle = h, kut, 2, math.radians(-90)
        hedefler[s] = h
        kisitlar.append((s, c, h, kut))

    ayak_z = ia.data.bones["Tarsus_R"].tail_local.z
    sonuc = {}
    for f in range(n + 1):
        sahne.frame_set(f)
        u = f / n
        bilgi = {}
        for s, x in (("R", 1), ("L", -1)):
            faz = 0.0 if s == "R" else 0.5
            yy, zz, yerde, p = _ayak(a, (u + faz) % 1.0)
            hedefler[s].location = (x * 0.064, yy, ayak_z + zz)
            bilgi[s] = (yerde, p)
        bpy.context.view_layer.update()
        kare = {}
        for s in ("R", "L"):
            for k in ("Incik_", "Tarsus_"):
                pb = ia.pose.bones[k + s]
                kare[pb.name] = ia.convert_space(pose_bone=pb, matrix=pb.matrix, from_space='POSE', to_space='LOCAL').to_quaternion()
        sonuc[f] = (kare, bilgi)
    for s, c, h, kut in kisitlar:
        ia.pose.bones["Tarsus_" + s].constraints.remove(c)
        bpy.data.objects.remove(h)
        bpy.data.objects.remove(kut)

    # çözülen açıları yaz; parmaklar yerdeyken düz, havada kıvrık
    onceki = {}
    for f in range(n + 1):
        kare, bilgi = sonuc[f]
        for ad_k, qq in kare.items():
            pb = ia.pose.bones[ad_k]
            if ad_k in onceki and onceki[ad_k].dot(qq) < 0:
                qq = -qq
            onceki[ad_k] = qq
            pb.rotation_quaternion = qq
            pb.keyframe_insert("rotation_quaternion", frame=f, group=ad_k)
        sahne.frame_set(f)
        bpy.context.view_layer.update()
        for s in ("R", "L"):
            pb = ia.pose.bones["Parmak_" + s]
            yerde, p = bilgi[s]
            # dünyada düz: dinlenme yönü; havada kıvrık
            M = Matrix.Translation(pb.head) @ ia.data.bones[pb.name].matrix_local.to_3x3().to_4x4()
            qq = ia.convert_space(pose_bone=pb, matrix=M, from_space='POSE', to_space='LOCAL').to_quaternion()
            if not yerde:
                qq = qq @ q(pb.name, ("X", -45 * math.sin(math.pi * p)))
            pb.rotation_quaternion = qq
            pb.keyframe_insert("rotation_quaternion", frame=f, group=pb.name)
    act["dogalHiz"] = dogal_hiz(ad)
    return act


def yurume():
    # Sağ ayak 0'da önde yere basar; kanatlar katlı, boyun döngüde bir kez hafifçe sallanır
    def ust(f, u):
        s = math.sin(2 * math.pi * u)
        return birlestir(katli(), govde(egilme=-4, boyun=-6 - 2.5 * s, bas=6 + 2.5 * s), kuyruk(asagi=1.5 * s))
    return adim_klibi("Yurume", ust)


def kosma():
    # Kanatlar yarı açık ve her döngüde bir kez çırpar (iç kanat önde, uç gecikmeli); gövde öne eğik
    def ust(f, u):
        c = math.cos(2 * math.pi * u)
        c2 = math.cos(2 * math.pi * (u - 0.06))
        return birlestir(katli_oran(0.35),
                         kanat(asagi=26 * c, ileri=4 * c, dirsek=-10 * c2, bilek=-12 * c2, uc=-10 * c2, yelpaze=6 * c),
                         govde(egilme=-14, boyun=-18 - 4 * c, bas=20 + 4 * c), kuyruk(asagi=4 * c, yelpaze=10))
    return adim_klibi("Kosma", ust)


def zipla():
    comel = birlestir(katli(), bacak("R", uyluk=20, incik=45, tarsus=-70), bacak("L", uyluk=20, incik=45, tarsus=-70),
                      govde(egilme=-8, boyun=-10, bas=10), konum(dz=-0.07))
    uzan = birlestir(yari_acik(0.5), bacak("R", uyluk=-12, tarsus=10, parmak=20), bacak("L", uyluk=-12, tarsus=10, parmak=20),
                     govde(egilme=5, boyun=-4, bas=4), kanat(asagi=-15))
    havada = birlestir(yari_acik(0.6), bacak("R", uyluk=-5), bacak("L", uyluk=-5), kanat(asagi=10))
    return klip("Zipla", [(0, comel), (4, uzan), (10, havada)])


def havada_dusme():
    k = []
    for f, s in ((0, 1.0), (5, 0.0), (10, -1.0), (15, 0.0)):
        k.append((f, birlestir(yari_acik(0.75), kanat(asagi=18 * s, dirsek=8 * s, bilek=8 * s),
                               bacak("R", uyluk=12, incik=8), bacak("L", uyluk=12, incik=8),
                               govde(egilme=6, boyun=-5, bas=-3))))
    return klip("HavadaDusme", dongu_ekle(k, 20), True)


def yere_inis():
    a = birlestir(yari_acik(0.7), kanat(asagi=-20), bacak("R", uyluk=18), bacak("L", uyluk=18), govde(egilme=8))
    b = birlestir(yari_acik(0.4), bacak("R", uyluk=22, incik=40, tarsus=-62), bacak("L", uyluk=22, incik=40, tarsus=-62),
                  govde(egilme=-10, boyun=-12, bas=12), konum(dz=-0.06))
    c = birlestir(katli(), govde(egilme=-2), konum(dz=-0.01))
    return klip("YereInis", [(0, a), (3, b), (12, c)])


def suzulme():
    """2,5 sn'lik nefes gibi süzülme (Oturum 45'te belirginleştirildi): dalga omuzdan kanat ucuna gecikerek yayılır,
    gövde kanadın tersine hafifçe yükselip alçalır, bacaklar ve ayaklar ayrı evrelerde salınır."""
    k = []
    for f in range(0, 75, 5):
        a = 2 * math.pi * f / 75
        dalga = lambda gecikme, kat=1: math.sin(a * kat - gecikme)
        denge = 1.6 * dalga(0.4, 2)          # iki kanat hiç birebir aynı olmasın
        k.append((f, birlestir(
            ucus(),
            kanat(asagi=-3.5 + 5.5 * dalga(0), burgu=2.5 * dalga(0.5), ileri=1.5 * dalga(0.9), dirsek=3.5 * dalga(0.7),
                  bilek=5 * dalga(1.3), uc=5 * dalga(1.9), yelpaze=2 + 4 * dalga(1.0)),
            {"UstKol_R": q("UstKol_R", ("Y", denge)), "UstKol_L": q("UstKol_L", ("Y", -denge))},
            bacak("R", uyluk=6 * dalga(1.1), incik=4 * dalga(1.7), tarsus=6 * dalga(2.3), parmak=13 * dalga(2.9)),
            bacak("L", uyluk=6 * dalga(1.7), incik=4 * dalga(2.3), tarsus=6 * dalga(2.9), parmak=13 * dalga(3.5)),
            kuyruk(asagi=3 * dalga(1.4), yelpaze=4 + 4 * dalga(0.8)),
            {"Boyun2": q("Boyun2", ("X", 2 * dalga(0.6))), "Bas": q("Bas", ("X", -2 * dalga(0.6)))},
            konum(dz=0.022 * dalga(0.2)))))
    return klip("Suzulme", dongu_ekle(k, 75), True)


def kanat_vurus_karesi(evre, genlik=1.0):
    """evre: 0 başlangıç, 'yukari', 'asagi'. Dış parçalar gecikmeli izler."""
    if evre == "yukari":
        return kanat(asagi=-42 * genlik, ileri=-6, burgu=-6, dirsek=18 * genlik, bilek=22 * genlik, uc=15, yelpaze=-10)
    if evre == "asagi":
        return kanat(asagi=48 * genlik, ileri=10, burgu=8, dirsek=-12 * genlik, bilek=-14 * genlik, uc=-12, yelpaze=12)
    return kanat()


def kanat_vurus():
    # 0,55 sn ≈ 17 kare: hazırlık (yukarı), güçlü aşağı vuruş (yükselişin en hızlı anı ~0,35 sn), dönüş
    k = [(0, birlestir(ucus(), kanat_vurus_karesi(0))),
         (4, birlestir(ucus(), kanat_vurus_karesi("yukari"))),
         (11, birlestir(ucus(), kanat_vurus_karesi("asagi"), kuyruk(yelpaze=10))),
         (17, birlestir(ucus(), kanat_vurus_karesi(0)))]
    return klip("KanatVurus", k)


def itme():
    k = [(0, birlestir(ucus(), kanat(ileri=-10, asagi=-18, dirsek=10, bilek=12, uc=8, yelpaze=-8))),
         (5, birlestir(ucus(), kanat(ileri=-10, asagi=26, dirsek=-8, bilek=-8, uc=-8, yelpaze=-4)))]
    return klip("Itme", dongu_ekle(k, 10), True)


def fren_pozu(cirp=0.0, yukseklik=0.0):
    return birlestir(
        kanat(asagi=-15 - yukseklik + 10 * cirp, ileri=28, burgu=22, dirsek=12, bilek=15, uc=18 + 5 * cirp, yelpaze=14),
        kuyruk(asagi=25, yelpaze=28),
        bacak("R", uyluk=15, incik=12, tarsus=-10, parmak=10), bacak("L", uyluk=15, incik=12, tarsus=-10, parmak=10),
        {"Omurga2": q("Omurga2", ("X", -15)), "Boyun1": q("Boyun1", ("X", -30)), "Boyun2": q("Boyun2", ("X", -15)),
         "Bas": q("Bas", ("X", -10))})


def fren():
    k = [(0, fren_pozu(-1)), (5, fren_pozu(1)), (10, fren_pozu(-1)), (15, fren_pozu(1)), (20, fren_pozu(-1)), (25, fren_pozu(1))]
    return klip("Fren", dongu_ekle(k, 30), True)


def parasut():
    # Fren'de hız sıfırken ve termikte L2 ile: kanatlar yukarıda, hızlı tutunma çırpması
    k = [(0, fren_pozu(-1.5, 22)), (4, fren_pozu(1.5, 22))]
    return klip("Parasut", dongu_ekle(k, 8), True)


def kanat_acma():
    a = birlestir(katli(), bacak("R", uyluk=-5), bacak("L", uyluk=-5))
    b = birlestir(yari_acik(0.85), kanat(asagi=-25), bacak("R", uyluk=-20), bacak("L", uyluk=-20))
    c = birlestir(ucus(), kanat(asagi=15))
    return klip("KanatAcma", [(0, a), (4, b), (8, c)])


def kalkis():
    # 1 sn = 30 kare, 3 güçlü vuruş; bacaklar sarkıktan geriye, boyun yavaşça öne
    k = []
    for i in range(3):
        f = i * 10
        t = i / 2.0
        govde_t = karistir(birlestir(bacak("R", uyluk=10), bacak("L", uyluk=10), govde(egilme=10)), ucus(), t)
        k.append((f, birlestir(govde_t, kanat_vurus_karesi("yukari", 1.15))))
        k.append((f + 5, birlestir(govde_t, kanat_vurus_karesi("asagi", 1.2), kuyruk(asagi=10, yelpaze=18))))
    k.append((30, birlestir(ucus(), kanat())))
    return klip("Kalkis", k)


def konma():
    a = birlestir(fren_pozu(0), govde(egilme=0))
    b = birlestir(yari_acik(0.6), kanat(asagi=-25, ileri=15), bacak("R", uyluk=25, incik=45, tarsus=-70),
                  bacak("L", uyluk=25, incik=45, tarsus=-70), govde(egilme=-12, boyun=-15, bas=15), konum(dz=-0.07), kuyruk(asagi=15, yelpaze=15))
    c = birlestir(yari_acik(0.25), govde(egilme=-3), konum(dz=-0.01))
    d = birlestir(katli())
    return klip("Konma", [(0, a), (5, b), (12, c), (18, d)])


def kapaklanma():
    # Takla atarken çırpınma (döngü). Taklayı LeylekModel kodla yapar; yere değince fizik (ragdoll) devralır.
    k = []
    for f, s in ((0, 1), (4, -1), (8, 1), (12, -1), (16, 1), (20, -1)):
        k.append((f, birlestir(kanat(asagi=55 * s, ileri=20 * s, dirsek=-25 * s, bilek=30 * s),
                               bacak("R", uyluk=40 * s, incik=30, tarsus=-40), bacak("L", uyluk=-40 * s, incik=30, tarsus=-40),
                               govde(boyun=-20 * s, bas=25 * s, yana=20 * s), kuyruk(yelpaze=25),
                               {"GagaAlt": q("GagaAlt", ("X", -22))})))
    return klip("Kapaklanma", dongu_ekle(k, 24), True)


def batma():
    k = []
    for f, s in ((0, 1), (3, -1)):
        k.append((f, birlestir(kanat(asagi=-50 * s, dirsek=20 * s, bilek=25 * s, ileri=10),
                               govde(egilme=15, boyun=10, bas=30, yana=8 * s),
                               {"GagaAlt": q("GagaAlt", ("X", -25))})))
    return klip("Batma", dongu_ekle(k, 6), True)


def pozlar():
    # Tek pozluk klipler (Unity'de süzülmeyle karıştırılır)
    def tek(ad, p):
        return klip(ad, [(0, p), (1, p)], True)
    tek("BurunYukari", birlestir(ucus(), kanat(ileri=10, burgu=10, uc=10, yelpaze=10), kuyruk(asagi=20, yelpaze=20),
                                 bacak("R", uyluk=-55), bacak("L", uyluk=-55)))
    tek("BurunAsagi", birlestir(ucus(), kanat(ileri=-12, asagi=-6, uc=-6, yelpaze=-10), kuyruk(asagi=-10)))
    tek("HizliSuzulme", birlestir(ucus(), kanat(ileri=-22, asagi=-4, dirsek=6, bilek=10, uc=-4, yelpaze=-25),
                                  kuyruk(yelpaze=-5)))


def tasima():
    # Kundak taşıma katmanı (Unity'de boyun-baş-gaga maskesiyle): gaga kapalı, baş hafif yukarı, boyun biraz geride
    p = {"Boyun1": q("Boyun1", ("X", 6)), "Boyun2": q("Boyun2", ("X", 4)), "Boyun3": q("Boyun3", ("X", 2)),
         "Bas": q("Bas", ("X", 8)), "GagaAlt": q("GagaAlt", ("X", 1))}
    return klip("Tasima", [(0, p), (1, p)], True)


def goz_kirpma():
    # Göz kapakları kendi yan ekseninde öne-aşağı kapanır (Unity'de göz maskesiyle, kod rastgele tetikler)
    kapali = {}
    for s, k in (("R", 1), ("L", -1)):
        gc, d = goz_konumu(OLCU, k)
        up = (Vector((0, 0, 1)) - d * d.z).normalized()
        lat = up.cross(d).normalized()
        ad = "GozKapagi_" + s
        R = _ia().data.bones[ad].matrix_local.to_3x3()
        kapali[ad] = Quaternion((R.transposed() @ lat).normalized(), math.radians(OLCU["gozKapakAcisi"] + 45))
    return klip("GozKirpma", [(0, {}), (2, kapali), (3, kapali), (6, {})])


# ---------------------------------------------------------------- B grubu: hikâye ve NPC klipleri
# Hepsi yerde, kanatlar katlıyken başlar ve biter; Bekleme'ye pürüzsüz bağlanır.
def gaga_ac(a):
    return {"GagaAlt": q("GagaAlt", ("X", -a))}


def egil(e):
    """Gövde öne (−) ya da arkaya (+) eğilir, bacaklar dik kalır."""
    return birlestir({"Kalca": q("Kalca", ("X", e))}, iki("Uyluk", ("X", -e)))


def bas_boyun(boyun=0.0, bas=0.0, yana=0.0, yatir=0.0):
    """boyun: öne (−) / arkaya (+), üç boyun kemiğine dağılır; bas: burun yukarı (+); yana: sola dönme (+); yatir: başı yana eğme."""
    return {
        "Boyun1": q("Boyun1", ("X", boyun * 0.45), ("Z", yana * 0.2)),
        "Boyun2": q("Boyun2", ("X", boyun * 0.35), ("Z", yana * 0.2)),
        "Boyun3": q("Boyun3", ("X", boyun * 0.20), ("Z", yana * 0.2)),
        "Bas": q("Bas", ("X", bas), ("Z", yana * 0.4), ("Y", yatir)),
    }


def tek_kanat(s, t, **ayar):
    """Yalnızca bir kanat t oranında açılır (0 katlı, 1 açık), üstüne kanat() ayarı eklenir; öbürü katlı kalır."""
    k = katli()
    p = {a: v for a, v in k.items() if not a.endswith("_" + s)}
    acik = karistir({a: v for a, v in k.items() if a.endswith("_" + s)}, {}, t)
    ek = {a: v for a, v in kanat(**ayar).items() if a.endswith("_" + s)}
    p.update(birlestir(ek, acik))
    return p


def konusma():
    # 2 sn döngü: baş sallama, iki yana bakma, ortada küçük kanat hareketi. Gaga da oynar; kod isterse üstüne yazar.
    baslar = [0, -7, 3, -9, 2, -5, 6, -8, 3, -6, 2, -3]
    yanlar = [0, 3, 9, 11, 8, 0, -6, -11, -9, -4, 0, 0]
    gagalar = [2, 17, 5, 19, 6, 14, 2, 18, 5, 18, 4, 11]
    kanatlar = [0, 0, 0, 0.03, 0.07, 0.08, 0.07, 0.03, 0, 0, 0, 0]
    k = []
    for i in range(12):
        k.append((i * 5, birlestir(karistir(katli(), {}, kanatlar[i]), egil(-1.5 + 1.5 * math.cos(math.pi * i / 3)),
                                   bas_boyun(boyun=-4 + baslar[i] * 0.5, bas=4 + baslar[i], yana=yanlar[i], yatir=yanlar[i] * 0.4),
                                   gaga_ac(gagalar[i]), kuyruk(asagi=2 * math.sin(math.pi * i / 3)))))
    return klip("Konusma", dongu_ekle(k, 60), True)


def selam():
    # 1,6 sn: sağ kanat yana-yukarı açılır, iki kez sallanır, kapanır
    def sallama(s):
        return birlestir(tek_kanat("R", 0.92, asagi=-38 - 6 * s, dirsek=-12 - 14 * s, bilek=-10 - 16 * s, uc=-6 * s, yelpaze=6),
                         egil(2), bas_boyun(boyun=2, bas=6, yana=-6, yatir=-7), gaga_ac(8))
    bos = katli()
    return klip("Selam", [(0, bos), (4, birlestir(tek_kanat("R", 0.35), egil(-3), bas_boyun(boyun=-6, bas=4))), (11, sallama(-1)),
                          (17, sallama(1)), (23, sallama(-1)), (29, sallama(1)), (34, sallama(-0.6)),
                          (42, birlestir(tek_kanat("R", 0.3), egil(-2), bas_boyun(boyun=-5, bas=3))), (48, bos)])


def sevinc():
    # 0,8 sn döngü: çömel, kanat çırparak zıpla, kon
    ayak = dict(uyluk=20, incik=45, tarsus=-70)
    sark = dict(uyluk=-14, incik=6, tarsus=10, parmak=-25)
    comel = birlestir(yari_acik(0.45), kanat(asagi=20), bacak("R", **ayak), bacak("L", **ayak), bas_boyun(boyun=-14, bas=12), konum(dz=-0.07))
    yukari = birlestir(yari_acik(0.8), kanat(asagi=34, dirsek=-8, bilek=-10), bacak("R", **sark), bacak("L", **sark),
                       bas_boyun(boyun=6, bas=14), gaga_ac(20), kuyruk(asagi=8, yelpaze=14), konum(dz=0.13))
    tepe = birlestir(yari_acik(0.85), kanat(asagi=-46, dirsek=10, bilek=12, yelpaze=10), bacak("R", **sark), bacak("L", **sark),
                     bas_boyun(boyun=4, bas=18), gaga_ac(24), kuyruk(asagi=4, yelpaze=18), konum(dz=0.21))
    inis = birlestir(yari_acik(0.75), kanat(asagi=10), bacak("R", uyluk=-4), bacak("L", uyluk=-4), bas_boyun(boyun=0, bas=10),
                     gaga_ac(14), konum(dz=0.06))
    return klip("Sevinc", dongu_ekle([(0, comel), (6, yukari), (12, tepe), (18, inis)], 24), True)


def tuy_duzeltme():
    # 3 sn: baş sağ kanada döner, gagayla tüyleri didikler, geri gelir
    def didik(s, g):
        return birlestir(tek_kanat("R", 0.10), egil(1), {
            "Boyun1": q("Boyun1", ("Z", -38), ("X", 6)), "Boyun2": q("Boyun2", ("Z", -40), ("X", -4)),
            "Boyun3": q("Boyun3", ("Z", -38), ("X", -8)), "Bas": q("Bas", ("Z", -34), ("X", -34 + 7 * s)),
        }, gaga_ac(g))
    donus = birlestir(tek_kanat("R", 0.04), bas_boyun(boyun=4, bas=-4, yana=-70))
    k = [(0, katli()), (9, donus), (18, didik(1, 0))]
    for i in range(8):
        k.append((22 + i * 5, didik(-1 if i % 2 == 0 else 1, 9 if i % 2 == 0 else 1)))
    k += [(66, didik(1, 0)), (76, donus), (86, birlestir(katli(), bas_boyun(boyun=-5, bas=4))), (90, katli())]
    return klip("TuyDuzeltme", k)


def gaga_takirdatma():
    # 2,5 sn: leyleklerin selamı; baş geriye atılır, gaga hızla açılıp kapanır
    def geri(t, g=0.0):
        return birlestir(katli(), egil(4 * t), bas_boyun(boyun=42 * t, bas=44 * t), gaga_ac(g), kuyruk(asagi=-8 * t, yelpaze=10 * t))
    k = [(0, katli()), (8, birlestir(katli(), egil(-4), bas_boyun(boyun=-18, bas=8))), (18, geri(1.0))]
    for i in range(16):
        k.append((20 + i * 2, geri(1.0 - 0.05 * (i % 4 > 1), 20 if i % 2 == 0 else 0)))
    k += [(54, geri(0.96)), (66, birlestir(katli(), egil(-2), bas_boyun(boyun=-10, bas=6))), (75, katli())]
    return klip("GagaTakirdatma", k)


def calisma():
    # 2 sn döngü: öndeki panele eğilir, iki kez gagasıyla basar, sonra iki yanını kontrol eder
    def is_pozu(boyun=-16, bas=4, yana=0, g=0, kol=0.0):
        return birlestir(tek_kanat("R", kol, asagi=6), egil(-7), bas_boyun(boyun=boyun, bas=bas, yana=yana), gaga_ac(g))
    k = [(0, is_pozu()), (6, is_pozu(-8, 10)), (10, is_pozu(-34, -14)), (14, is_pozu(-14, 6)), (18, is_pozu(-36, -16)), (24, is_pozu(-12, 8)),
         (31, is_pozu(-12, 2, 34)), (38, is_pozu(-13, 0, 32, 4)), (46, is_pozu(-12, 2, -34, 0, 0.14)), (53, is_pozu(-13, 0, -30, 4, 0.10))]
    return klip("Calisma", dongu_ekle(k, 60), True)


HIKAYE_KLIPLERI = [konusma, selam, sevinc, tuy_duzeltme, gaga_takirdatma, calisma]


def oturma():
    """Sandalyede: gövde dik, bacaklar öne uzanıp dizden sarkar; arada bakınır (LeylekKadro.py ekklip)."""
    k = []
    baslar = {0: (0, 0), 12: (0, 0), 16: (26, 0), 38: (26, 0), 42: (8, -7), 62: (8, -7), 66: (-30, 0), 92: (-30, 0), 96: (-10, 4), 112: (-10, 4), 117: (0, 0)}
    for f in sorted(set(range(0, 120, 6)) | set(baslar)):
        a = 2 * math.pi * f / 120
        n = math.sin(a * 2)
        onceki = max(x for x in baslar if x <= f); sonraki = min((x for x in baslar if x >= f), default=onceki)
        t = 0 if sonraki == onceki else (f - onceki) / (sonraki - onceki)
        yana, dik = (baslar[onceki][i] + (baslar[sonraki][i] - baslar[onceki][i]) * t for i in (0, 1))
        sr, sl = math.sin(a * 2), math.sin(a * 2 + 2.2)
        k.append((round(f * 1.25), birlestir(katli(), govde(egilme=24 + .8 * n, boyun=-9 - .8 * n, bas=-8 + dik, yana=yana), konum(dz=.002 * n), kuyruk(asagi=26),
                               bacak("R", 62, -30 + 4 * sr, -34 + 7 * sr, -6), bacak("L", 60, -26 + 4 * sl, -36 + 7 * sl, -6))))
    return klip("Oturma", dongu_ekle(k, 150), True)      # 5 sn


def _tek_ayak(dx=0.055, kalkik=1.0):
    """Sağ ayak üstünde: kalça basan ayağın üstüne kayar, basan ayak yerinde kalır; sol bacak karna çekilir."""
    aci = math.degrees(math.atan(dx / 0.40))
    p = birlestir({"Uyluk_R": q("Uyluk_R", ("Y", aci)), "Parmak_R": q("Parmak_R", ("Y", -aci))},
                  bacak("L", uyluk=34 * kalkik, incik=66 * kalkik, tarsus=-96 * kalkik, parmak=-38 * kalkik))
    p["@Kalca"] = Vector((dx, -0.035, -0.008))
    return p


def donakalma():
    # 3 sn döngü: tek ayak üstünde donup kalır (M3); yalnızca dengesini korurken belli belirsiz titrer, gözüyle yanı yoklar
    k = []
    for i in range(15):
        a = 2 * math.pi * i / 15
        t, y = math.sin(a * 5), (0, 0, 0, 8, 12, 12, 12, 8, 0, -8, -12, -12, -10, -4, 0)[i]
        p = birlestir(karistir(katli(), {}, 0.10 + 0.012 * t), _tek_ayak(), {"Kalca": q("Kalca", ("X", 4 + 0.5 * t), ("Y", 0.7 * math.sin(a * 2)))},
                      bas_boyun(boyun=9, bas=3, yana=y, yatir=0.6 * t), kuyruk(asagi=-9 + t, yelpaze=9))
        k.append((i * 6, p))
    return klip("Donakalma", dongu_ekle(k, 90), True)


def uzanma():
    # 0,9 sn: boynunu öne uzatıp gagasıyla kapıya, panoya ya da eşyaya dokunur (değme 0,33. sn)
    kur = birlestir(katli(), egil(3), bas_boyun(boyun=9, bas=2))
    uzan = birlestir(karistir(katli(), {}, 0.05), egil(-15), bas_boyun(boyun=-46, bas=60), gaga_ac(3), kuyruk(asagi=7), konum(dz=0.017, dy=0.012))
    dokun = birlestir(karistir(katli(), {}, 0.05), egil(-18), bas_boyun(boyun=-52, bas=68), kuyruk(asagi=9), konum(dz=0.021, dy=0.016))
    geri = birlestir(katli(), egil(-5), bas_boyun(boyun=-10, bas=10))
    return klip("Uzanma", [(0, katli()), (4, kur), (8, uzan), (10, dokun), (14, dokun), (21, geri), (27, katli())])


KUNDAK_TUTMA = 22      # kundağın gagaya geçtiği kare (LeylekModel.kundakTutmaAni ile aynı)


def kundak_alma():
    # 1,8 sn: eğilir, gagasını açıp kundağın düğümünü tutar, ağırlığını tartar gibi kaldırır
    def comel(egim, boyun, bas, g=0.0, kan=0.0, diz=0.0):
        # eğilince kalça ekseni ayağı aşağı ve geri iter; konum bunu geri alır, ayak yerinde kalır
        dz, dy = 0.043 * min(1, -egim / 50) if egim < 0 else 0, 0.053 * min(1, -egim / 50) if egim < 0 else 0
        return birlestir(karistir(katli(), {}, kan), egil(egim), bas_boyun(boyun=boyun, bas=bas), gaga_ac(g), kuyruk(asagi=-egim * 0.5), konum(dz=dz - 0.085 * diz * diz, dy=dy),
                         *(bacak(s, incik=40 * diz, tarsus=-78 * diz, parmak=38 * diz) for s in "RL"))
    k = [(0, katli()), (7, comel(-14, -30, 18)), (15, comel(-46, -76, 100, 18, kan=0.05, diz=0.8)), (19, comel(-50, -86, 116, 16, kan=0.05, diz=1)),
         (KUNDAK_TUTMA, comel(-50, -86, 116, 0, kan=0.05, diz=1)), (26, comel(-48, -78, 112, 0, kan=0.08, diz=0.9)), (36, comel(-16, -26, 42, 0, kan=0.12, diz=0.25)),
         (43, comel(3, 8, 10, 0, kan=0.04)), (54, birlestir(katli(), bas_boyun(boyun=5, bas=4)))]
    return klip("KundakAlma", k)


EK_KLIPLER = [oturma, donakalma, uzanma, kundak_alma]      # LeylekEk_Animasyonlar.fbx


def hikaye_klipleri():
    for f in HIKAYE_KLIPLERI:
        f()


KLIPLER = [tasima, goz_kirpma, bekleme, yurume, kosma, zipla, havada_dusme, yere_inis, kalkis, konma, suzulme, kanat_vurus, itme,
           fren, parasut, kanat_acma, kapaklanma, batma, pozlar] + HIKAYE_KLIPLERI


def hepsini_uret():
    for f in KLIPLER:
        f()
    ia = _ia()
    ia.animation_data.action = None
    for pb in ia.pose.bones:
        pb.rotation_quaternion = Quaternion()
        pb.location = (0, 0, 0)
    print("klip", len([a for a in bpy.data.actions if a.use_fake_user]))
