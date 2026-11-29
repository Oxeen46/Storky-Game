# Storky v2 · 24 animasyon + Carry katmanı tanımları (GDD_ONERILERI 8. bölüm).
# Her animasyon: kareler (1. kare 0'dır), döngü bayrağı, {kare: poz}. 30 fps.
# Döngülerde son kare ilk kareyle aynı pozdur (dikişsiz).
import math
from storky_anim import *

# ---------------------------------------------------------------- Temel pozlar
def dur(nefes=0.0, bas_yaw=0.0, bas=0.0):
    """Ayakta, katlı kanat, rahat boyun."""
    return birlestir(
        kanat_kat(1.0),
        boyun(6 + nefes, -4, 8, -6, 2 + bas, yaw=bas_yaw),
        govde(sp2=nefes * 0.6, z=0.003 * nefes),
        kuyruk(0, 0))

def ucus_temel(yukari=7, geri=8, yat=0.0):
    """Süzülme duruşu: açık kanat, toplu bacak, uzamış boyun."""
    return birlestir(
        kanat_acik(yukari, geri),
        bacak_toplu(1.0),
        boyun(18, 6, -4, -8, 10),
        govde(yat=yat),
        kuyruk(8, 0))

def sol_sag(sol_flap, sag_flap=None):
    sag_flap = sol_flap if sag_flap is None else sag_flap
    return birlestir(kanat(".L", sol_flap, (0, 0, 0, 0), (0, 0, 0, 0)), kanat(".R", sag_flap, (0, 0, 0, 0), (0, 0, 0, 0)))

def vurus(flap, geri=(8, 4, 0, 0), pitch=(0, 0, 0, 0)):
    return kanatlar(flap=flap, geri=geri, pitch=pitch)

# Yürüme/koşma ayak yörüngesi: stance'te sabit hızla geri (kaymaz), swing'te kalkıp öne
def ayak_anahtarlari(kare_sayisi, ofset, adim, stance_kare, kaldir, uyluk_k):
    """Dönen {kare: (dy, dz, uyluk)} sözlüğü (bir ayak için), anahtar kareleri."""
    N = kare_sayisi
    sw = N - stance_kare
    noktalar = {
        0: (-adim / 2, 0.0),
        stance_kare: (adim / 2, 0.0),
        stance_kare + sw // 2: (0.0, kaldir),
        N: (-adim / 2, 0.0),
    }
    sonuc = {}
    for k, (dy, dz) in noktalar.items():
        sonuc[(k + ofset) % N if k < N else N] = (dy, dz, uyluk_k * dy)
    return sonuc

def ayak_pozisyonu(N, f, ofset, adim, stance_kare, kaldir, uyluk_k):
    """Kare f'de bir ayağın (dy, dz, uyluk) değeri (ofsetli, doğrusal parça parça)."""
    t = (f - ofset) % N
    sw = N - stance_kare
    if t <= stance_kare:
        a = t / stance_kare
        dy = -adim / 2 + adim * a; dz = 0.0
    else:
        a = (t - stance_kare) / sw
        dy = adim / 2 - adim * a
        dz = kaldir * (1 - abs(2 * a - 1))
    return dy, dz, uyluk_k * dy

def yuru_kos(N, adim, stance_kare, kaldir, uyluk_k, govde_z, bob, sp1, kanat_poz, boyun_poz, ek_bas=3.0):
    kareler = {}
    anahtar = sorted(set([0, stance_kare % N, (stance_kare + (N - stance_kare) // 2) % N, N,
                          (N // 2) % N, (N // 2 + stance_kare) % N, (N // 2 + (N - stance_kare) // 2 + stance_kare) % N]))
    # Her iki ayağın anahtar karelerini birleştir
    anahtar_set = set()
    for ofs in (0, N // 2):
        for k in (0, stance_kare, stance_kare + (N - stance_kare) // 2, N):
            anahtar_set.add((k + ofs) % N if k < N else N)
            anahtar_set.add((k + ofs) % N)
    anahtar_set.add(N)
    for f in sorted(anahtar_set):
        dl = ayak_pozisyonu(N, f if f < N else N, 0, adim, stance_kare, kaldir, uyluk_k)
        dr = ayak_pozisyonu(N, f if f < N else N, N // 2, adim, stance_kare, kaldir, uyluk_k)
        # gövde yukarı-aşağı: çift destekte en alçak
        faz = 2 * math.pi * (f % (N // 2)) / (N // 2)
        z = govde_z + bob * (1 - math.cos(faz)) / 2
        bas = ek_bas * math.sin(2 * faz)
        p = birlestir(
            kanat_poz, boyun_poz,
            govde(sp1=sp1, z=z),
            {"Head": rot(x=boyun_poz["Head"]["rot"][0] + bas)},
            bacak(".L", dl[0], dl[1], 0, dl[2]), bacak(".R", dr[0], dr[1], 0, dr[2]))
        kareler[f] = p
    return kareler

# ---------------------------------------------------------------- Animasyon listesi
def animasyonlari_olustur():
    A = {}
    D = dur()

    # ---------------- Yerde (8)
    A["Idle"] = dict(kare=60, dongu=True, anahtar={
        0: dur(0.0, 0, 0), 15: dur(0.8, 5, 0), 30: dur(1.5, 0, 1), 45: dur(0.8, -5, 0), 60: dur(0.0, 0, 0)})

    A["Walk"] = dict(kare=30, dongu=True, anahtar=yuru_kos(
        N=30, adim=0.30, stance_kare=15, kaldir=0.10, uyluk_k=130, govde_z=-0.05, bob=0.016, sp1=0.0,
        kanat_poz=kanat_kat(1.0), boyun_poz=boyun(7, -4, 8, -6, 2)))

    A["Run"] = dict(kare=18, dongu=True, anahtar=yuru_kos(
        N=18, adim=0.50, stance_kare=7, kaldir=0.20, uyluk_k=120, govde_z=-0.10, bob=0.05, sp1=10.0,
        kanat_poz=kanat_kat(0.55), boyun_poz=boyun(-6, -4, 4, 2, -2), ek_bas=4.0))

    cokme = birlestir(
        kanat_kat(0.45),
        boyun(22, 6, -10, -12, 10), govde(sp1=6, z=-0.12), kuyruk(0, 0))
    A["Jump_Start"] = dict(kare=3, dongu=False, anahtar={0: D, 3: cokme})

    havada = birlestir(boyun(-4, 0, 4, 2, 0), govde(z=0.0), kuyruk(6, 0), bacaklar(dy=0.02, dz=0.12, uyluk=14, parmak=-20))
    A["Jump_Air"] = dict(kare=15, dongu=True, anahtar={
        0: birlestir(havada, kanatlar(flap=(18, 40, -20, 10), geri=(10, 0, 0, 0))),
        7: birlestir(havada, kanatlar(flap=(-6, 30, -30, 0), geri=(10, 0, 0, 0))),
        15: birlestir(havada, kanatlar(flap=(18, 40, -20, 10), geri=(10, 0, 0, 0)))})

    dusme = birlestir(boyun(-8, -2, 4, 6, -4), kuyruk(14, 6), bacaklar(dy=0.0, dz=0.0, uyluk=0, parmak=10))
    A["Jump_Fall"] = dict(kare=15, dongu=True, anahtar={
        0: birlestir(dusme, kanatlar(flap=(32, 38, 36, 28), geri=(22, 8, 16, 6))),
        7: birlestir(dusme, kanatlar(flap=(26, 30, 28, 20), geri=(22, 8, 16, 6))),
        15: birlestir(dusme, kanatlar(flap=(32, 38, 36, 28), geri=(22, 8, 16, 6)))})

    A["Land_Soft"] = dict(kare=9, dongu=False, anahtar={
        0: birlestir(dusme, kanatlar(flap=(30, 30, 26, 18), geri=(22, 8, 16, 6))),
        3: birlestir(kanat_kat(0.5), boyun(18, 5, -8, -10, 8), govde(sp1=5, z=-0.10)),
        6: birlestir(kanat_kat(0.8), boyun(10, -2, 4, -2, 4), govde(sp1=2, z=-0.04)),
        9: D})

    dal = lambda e, a: birlestir(D, boyun(6 + e * 0.1, -4 + e * 0.35, 8 + e * 0.25, -6 + e * 0.15, 2 + a, yaw=0), gaga(0))
    A["Interact"] = dict(kare=24, dongu=False, anahtar={
        0: D,
        6: birlestir(D, boyun(34, 14, 12, 8, 14), gaga(14), govde(sp1=4)),
        10: birlestir(D, boyun(34, 14, 12, 8, 14), gaga(2), govde(sp1=4)),
        14: birlestir(D, boyun(24, 8, 8, 2, 8), gaga(8), govde(sp1=2)),
        24: D})

    # ---------------- Kalkış ve uçuş (11)
    UP = lambda k=1.0: vurus((40 * k, 26 * k, 18 * k, 10 * k), geri=(0, -6, 0, 0))
    DOWN = lambda k=1.0: vurus((-28 * k, -22 * k, -14 * k, -4 * k), geri=(10, 6, 4, 0))
    govde_kalkis = lambda z, tuck: birlestir(govde(z=z), bacak_toplu(tuck), boyun(10 + 8 * tuck, 6, -2, -6, 6), kuyruk(10, 0))
    A["Takeoff"] = dict(kare=18, dongu=False, anahtar={
        0: birlestir(D, govde(z=-0.06), boyun(18, 6, -4, -8, 6)),
        3: birlestir(UP(), govde_kalkis(0.02, 0.0)),
        6: birlestir(DOWN(), govde_kalkis(0.12, 0.3)),
        9: birlestir(UP(), govde_kalkis(0.18, 0.55)),
        12: birlestir(DOWN(), govde_kalkis(0.30, 0.8)),
        15: birlestir(UP(0.7), govde_kalkis(0.36, 0.95)),
        18: ucus_temel(7, 8)})

    def suzulme(f0, f1, y0=0.0, y1=0.0):
        return {0: ucus_temel(7, 8, y0), 30: ucus_temel(f0 + 2, f1 + 2, y1), 60: ucus_temel(7, 8, y0)}
    A["Glide"] = dict(kare=60, dongu=True, anahtar={
        0: ucus_temel(7, 8, 0),
        15: birlestir(ucus_temel(9, 8, 2), kanatlar(flap=(9, 7, 5, 8), geri=(8, 5, 2, 0))),
        30: ucus_temel(7, 8, 0),
        45: birlestir(ucus_temel(9, 8, -2), kanatlar(flap=(9, 7, 5, 8), geri=(8, 5, 2, 0))),
        60: ucus_temel(7, 8, 0)})

    def egim(sp1, boyun_p, kuyruk_p, kanat_pitch, geri, bacak_k=1.0, fl=(4, 3)):
        taban = birlestir(kanatlar(flap=(8, 6, 5, 4), geri=geri, pitch=kanat_pitch), bacak_toplu(bacak_k),
                          boyun(*boyun_p), govde(sp1=sp1), kuyruk(*kuyruk_p))
        alt = birlestir(taban, kanatlar(flap=(8 + fl[0], 6 + fl[0], 5 + fl[1], 4 + fl[1]), geri=geri, pitch=kanat_pitch))
        return {0: taban, 15: alt, 30: taban}
    A["Glide_PitchUp"] = dict(kare=30, dongu=True, anahtar=egim(
        -22, (6, 0, -4, -6, 4), (26, -16), (-12, -12, -10, -8), (4, 2, 0, 0)))
    A["Glide_PitchDown"] = dict(kare=30, dongu=True, anahtar=egim(
        22, (26, 10, -8, -12, 16), (0, 18), (10, 10, 8, 6), (22, 16, 10, 4), 1.0))

    def egil(isaret):
        yat = 20.0 * isaret   # + sağa yat (sol kanat yukarı)
        taban = birlestir(ucus_temel(7, 8, yat),
                          kanat_fark(((6 * isaret + 7,) * 4, (0,) * 4, (0,) * 4), ((-6 * isaret + 7,) * 4, (0,) * 4, (0,) * 4)),
                          {"Head": rot(x=10, y=-yat * 0.6)})
        alt = birlestir(taban, {"WingTip.L": rot(x=4), "WingTip.R": rot(x=4)})
        return {0: taban, 15: alt, 30: taban}
    A["Lean_Left"] = dict(kare=30, dongu=True, anahtar=egil(-1))
    A["Lean_Right"] = dict(kare=30, dongu=True, anahtar=egil(1))

    # Flap: kuvvet karesi 10 (aşağı vuruşun ortası); gövde vuruştan sonra yükselir
    fb = lambda z, flap, geri, ek=None: birlestir(
        kanatlar(flap=flap, geri=geri), bacak_toplu(1.0), boyun(18, 6, -4, -8, 10), govde(z=z, sp1=0), kuyruk(10, 0), ek or {})
    A["Flap"] = dict(kare=27, dongu=True, anahtar={
        0: fb(-0.02, (40, 26, 18, 10), (0, -4, 0, 0)),
        10: fb(0.0, (6, 2, -4, -10), (8, 6, 3, 0), kuyruk(6, -8)),
        15: fb(0.03, (-26, -20, -14, -4), (10, 6, 4, 0), kuyruk(2, -14)),
        21: fb(0.02, (14, 4, 10, 18), (6, -20, 14, 6), kuyruk(8, -2)),
        27: fb(-0.02, (40, 26, 18, 10), (0, -4, 0, 0))})

    th = lambda flap, z: birlestir(kanatlar(flap=flap, geri=(10, 6, 2, 0)), bacak_toplu(1.0), boyun(24, 10, -6, -10, 14),
                                     govde(sp1=8, z=z), kuyruk(6, -4))
    A["Thrust"] = dict(kare=15, dongu=True, anahtar={
        0: th((26, 18, 14, 8), -0.01),
        7: th((-22, -16, -10, 0), 0.02),
        15: th((26, 18, 14, 8), -0.01)})

    br = lambda k: birlestir(
        kanatlar(flap=(35 + k, 30 + k, 20, 10), geri=(-15, -10, -5, 0), pitch=(-35, -35, -30, -20)),
        boyun(-24, -10, 10, 10, -6), govde(sp1=-35), kuyruk(38, -28),
        bacaklar(dy=-0.10, dz=0.28, uyluk=-40, parmak=20))
    A["Brake"] = dict(kare=20, dongu=True, anahtar={0: br(0), 10: br(4), 20: br(0)})

    pr = lambda k: birlestir(
        kanatlar(flap=(18 + k, 16 + k, 12, 8), geri=(0, 0, 0, 0), pitch=(-10, -10, -8, -6)),
        boyun(-10, -4, 6, 8, -4), govde(sp1=-55), kuyruk(40, -34),
        bacaklar(dy=-0.02, dz=0.37, uyluk=-8, parmak=15))
    A["Parachute"] = dict(kare=30, dongu=True, anahtar={0: pr(0), 15: pr(5), 30: pr(0)})

    acik_son = birlestir(kanat_acik(6, 6), boyun(8, 0, -2, -4, 2), bacaklar(dy=0.02, dz=0.10, uyluk=10, parmak=-15), kuyruk(14, 0))
    A["WingOpen"] = dict(kare=12, dongu=False, anahtar={
        0: birlestir(kanat_kat(1.0), boyun(6, -4, 8, -6, 2), bacaklar(dy=0.02, dz=0.10, uyluk=10, parmak=-15)),
        4: birlestir(kanat_acik(20, 0), boyun(4, 0, -2, -4, 0), bacaklar(dy=0.02, dz=0.10, uyluk=10, parmak=-15), kuyruk(18, 0)),
        8: birlestir(kanat_acik(2, 4), boyun(8, 0, -2, -4, 2), bacaklar(dy=0.02, dz=0.10, uyluk=10, parmak=-15), kuyruk(16, 0)),
        12: acik_son})

    # ---------------- İniş ve başarısızlık (3)
    zemine = bacaklar(dy=-0.10, dz=0.0, uyluk=-20, parmak=20)
    A["Land"] = dict(kare=15, dongu=False, anahtar={
        0: birlestir(kanatlar(flap=(18, 14, 10, 6), geri=(6, 4, 0, 0), pitch=(-10, -10, -8, -4)), govde(sp1=-30, z=0.12),
                     zemine, boyun(-6, 0, 4, 4, -2), kuyruk(34, -26)),
        4: birlestir(kanatlar(flap=(62, 56, 46, 30), geri=(-28, -24, -16, -6), pitch=(-30, -30, -26, -16)), govde(sp1=-32, z=0.08),
                     zemine, boyun(-8, 0, 4, 4, -2), kuyruk(38, -30)),
        8: birlestir(kanatlar(flap=(-30, -24, -14, 0), geri=(34, 26, 14, 4), pitch=(-18, -18, -14, -8)), govde(sp1=-18, z=0.03),
                     zemine, boyun(4, 0, 2, 2, 0), kuyruk(30, -20)),
        12: birlestir(kanat_kat(0.5), govde(sp1=-6, z=-0.02), boyun(6, -2, 6, -4, 2)),
        15: D})

    sk = lambda z, flap: birlestir(
        kanatlar(flap=flap, geri=(4, 3, 0, 0)), govde(sp1=-8, z=z), boyun(20, 12, -4, 2, 18), kuyruk(14, 0),
        bacaklar(dy=-0.20, dz=0.0, uyluk=-30, parmak=25))
    A["WaterSkim"] = dict(kare=12, dongu=False, anahtar={
        0: sk(-0.34, (0, 0, 0, 0)), 4: sk(-0.38, (8, 6, 4, 2)), 8: sk(-0.32, (-6, -4, -2, 0)), 12: sk(-0.30, (6, 4, 2, 0))})

    ucus_p = birlestir(kanat_acik(7, 8), bacak_toplu(1.0), boyun(18, 6, -4, -8, 10), kuyruk(8, 0))
    yassi = birlestir(kanat_acik(-4, 0), bacak_toplu(1.0), boyun(6, 0, -6, -10, 4), kuyruk(6, 0))
    A["Crash"] = dict(kare=30, dongu=False, anahtar={
        0: birlestir(ucus_p, {"Root": {"loc": (0, 0.9, 0)}}),
        8: birlestir(kanatlar(flap=(10, 6, 0, -4), geri=(30, 20, 10, 4)), bacak_toplu(1.0), boyun(24, 10, -8, -12, 14), kuyruk(0, 10),
                     {"Root": {"loc": (0, 0.45, 0.10), "rot": (35, 0, 0)}}),
        12: birlestir(yassi, boyun(30, 14, -4, -4, 18), {"Root": {"loc": (0, 0.03, 0.20), "rot": (78, 0, 0)}}),
        20: birlestir(kanatlar(flap=(40, 30, 20, 10), geri=(10, 6, 0, 0)), bacaklar(dy=0.0, dz=0.10, uyluk=30, parmak=-10),
                      boyun(40, 20, 10, 10, 20), kuyruk(30, 10), {"Root": {"loc": (0, 1.0, 0.30), "rot": (170, 0, 0)}}),
        26: birlestir(yassi, boyun(-6, 4, 10, 14, -4), {"Root": {"loc": (0, -0.2, 0.40), "rot": (300, 0, 0)}}),
        30: birlestir(yassi, boyun(14, 4, 6, 4, 10), gaga(6), {"Root": {"loc": (0, -0.6, 0.50), "rot": (360, 0, 0)}})})

    # ---------------- Ek (2)
    kp = lambda a, hy: birlestir(D, gaga(a), {"Head": rot(x=2 + hy)})
    A["Talk"] = dict(kare=18, dongu=True, anahtar={
        0: kp(0, 0), 3: kp(16, -4), 6: kp(2, 2), 9: kp(20, -5), 12: kp(2, 2), 15: kp(12, -3), 18: kp(0, 0)})

    pf = lambda yaw, ncur, a: birlestir(
        kanat_kat(1.0), boyun(6 + ncur * 0.8, -4 + ncur * 0.7, 8 + ncur * 0.4, -6 - ncur * 0.5, 2 + ncur * 0.4, yaw=yaw), gaga(a))
    A["Idle_Variant"] = dict(kare=90, dongu=True, anahtar={
        0: pf(0, 0, 0), 18: pf(30, 28, 0), 26: pf(38, 34, 10), 32: pf(38, 34, 1), 38: pf(38, 34, 10), 44: pf(38, 34, 1),
        58: pf(-30, 28, 0), 66: pf(-38, 34, 10), 72: pf(-38, 34, 1), 78: pf(-30, 28, 0), 90: pf(0, 0, 0)})

    # ---------------- Katman: Carry (yalnızca boyun, baş, gaga; diğer her şeyin üstüne biner)
    carry = birlestir(boyun(8, 6, 6, 4, 12), gaga(0))
    A["Carry"] = dict(kare=1, dongu=False, anahtar={0: carry, 1: carry}, katman=True)

    return A

ANIMASYON_SIRASI = [
    "Idle", "Walk", "Run", "Jump_Start", "Jump_Air", "Jump_Fall", "Land_Soft", "Interact",
    "Takeoff", "Glide", "Glide_PitchUp", "Glide_PitchDown", "Lean_Left", "Lean_Right", "Flap", "Thrust", "Brake", "Parachute", "WingOpen",
    "Land", "WaterSkim", "Crash", "Talk", "Idle_Variant"]
FLAP_KUVVET_KARESI = 10
