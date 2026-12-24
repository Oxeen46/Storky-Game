# Storky · İnsan hareketleri: Meshy'den inen GLB'leri tek FBX'te birleştirir (yalnızca iskelet ve klipler).
#
#   blender -b --factory-startup --python InsanHareketleri.py -- <cikti.fbx> <GLB klasörü>
#
# Bütün GLB'ler aynı Meshy iskeletinden gelmelidir. Unity'de Humanoid olarak her insana uyarlanır (KarakterIceAktarici).
# Yeni hareket: GLB'yi klasöre koy, KLIPLER'e satır ekle, adı InsanNpc.Durus'a yaz; döngüyse KarakterIceAktarici'deki listeye de.

import bpy, math, os, sys
from mathutils import Matrix, Quaternion, Vector

# Unity adı: (dosya adının sonu, dosyadaki hareketin adı ya da None, döngüye çevrilsin mi)
KLIPLER = {
    "Bekleme": ("Hareketler", "Idle", False),
    "Yurume": ("Yurume", "walking_man", False),
    "Kosma": ("Kosma", "running", False),
    "Oturma": ("Hareketler", "Chair_Sit_Idle_F", False),
    "Yatma": ("Hareketler", "Lie_on_Chair_Sunbathe_and_Sleep", False),
    "Konusma": ("Kutuphane2", "Stand_and_Chat", False),
    "Anlatma": ("Kutuphane2", "Talk_with_Hands_Open", False),
    "Selam": ("Kutuphane2", "Wave_One_Hand", False),
    "EtrafaBakma": ("Kutuphane2", "Short_Breathe_and_Look_Around", False),
    "Tezgah": ("Kutuphane2", "Checkout_Gesture", False),
    "OturmaIcme": ("Kutuphane2", "Sit_and_Drink", False),
    "OturmaSohbet": ("Kutuphane2", "Sitting_Answering_Questions", False),
    "OturmaUyuklama": ("Kutuphane2", "Sit_and_Doze_Off", False),
    # Metinden üretilenler (meshy_text_to_motion): başı ve sonu aynı değildir, döngüye çevrilir
    "Saticilik": ("Satici", None, True),
    "Supurme": ("Supurme", None, True),
    "Sulama": ("Sulama", None, True),
    "BalikTutma": ("Olta", None, True),
    "Calgi": ("Mandolin", None, True),
    "AgOnarma": ("AgOnarma", None, True),
    "KumOynama": ("Kum", None, True),
    "Capalama": ("Capa", None, True),
    "Toplama": ("Toplama", None, True),
}
GECIS = 18      # döngüye çevrilen klipte sonun başa karıştığı kare sayısı

cikti, klasor = sys.argv[sys.argv.index("--") + 1:][:2]
bpy.ops.wm.read_factory_settings(use_empty=True)
sahne = bpy.context.scene
sahne.render.fps = 30


# ---------------------------------------------------------------- GLB'leri al, hareketleri adlandır
hareket = {}
iskeletler = []
for dosya in sorted({k[0] for k in KLIPLER.values()}):
    yol = next(os.path.join(klasor, d) for d in sorted(os.listdir(klasor)) if d.endswith("_" + dosya + ".glb"))
    once, onceO = set(bpy.data.actions), set(bpy.data.objects)
    bpy.ops.import_scene.gltf(filepath=yol)
    yeni = [a for a in bpy.data.actions if a not in once]
    iskeletler += [o for o in bpy.data.objects if o not in onceO and o.type == 'ARMATURE']
    for ad, (d, ham, _) in KLIPLER.items():
        if d == dosya: hareket[ad] = next(a for a in yeni if ham is None or ham in a.name.split("|"))
ana = iskeletler[0]
for o in list(bpy.data.objects):
    if o is not ana: bpy.data.objects.remove(o)
for a in list(bpy.data.actions):
    if a not in hareket.values(): bpy.data.actions.remove(a)
ana.name = "Iskelet"
ana.animation_data_create()
for iz in list(ana.animation_data.nla_tracks): ana.animation_data.nla_tracks.remove(iz)


def etkin(a):
    ana.animation_data.action = a
    if a is not None and len(a.slots): ana.animation_data.action_slot = a.slots[0]


# ---------------------------------------------------------------- Döngü: kalçanın kayması silinir, son kareler başa karışır
def dongu(ad, a):
    etkin(a)
    b, s = (round(x) for x in a.frame_range)
    poz = []
    for k in range(b, s + 1):
        sahne.frame_set(k)
        poz.append({pb.name: (pb.location.copy(), pb.rotation_quaternion.copy() if pb.rotation_mode == 'QUATERNION' else pb.rotation_euler.to_quaternion()) for pb in ana.pose.bones})
    n = len(poz) - 1
    kok = ana.pose.bones[0].name
    fark = poz[n][kok][0] - poz[0][kok][0]
    for i, p in enumerate(poz): p[kok] = (p[kok][0] - fark * (i / n), p[kok][1])
    uzun = n - GECIS
    y = bpy.data.actions.new(ad + "_dongu")
    ana.animation_data.action = y
    for pb in ana.pose.bones: pb.rotation_mode = 'QUATERNION'
    onceki = {}
    for k in range(uzun + 1):
        kk = k % uzun
        t = kk / GECIS if kk < GECIS else 1
        t = t * t * (3 - 2 * t)
        for pb in ana.pose.bones:
            l, q = poz[kk][pb.name]
            if t < 1:
                l0, q0 = poz[uzun + kk][pb.name]
                l, q = l0.lerp(l, t), q0.slerp(q, t)
            if pb.name in onceki and onceki[pb.name].dot(q) < 0: q = -q
            onceki[pb.name] = q
            pb.location, pb.rotation_quaternion = l, q
            pb.keyframe_insert("rotation_quaternion", frame=k)
            if pb.name == kok: pb.keyframe_insert("location", frame=k)
    return y


for ad, (_, _, d) in KLIPLER.items():
    a = hareket[ad]
    if d:
        y = dongu(ad, a)
        bpy.data.actions.remove(a)
        a = y
    a.name = ad
    a.use_fake_user = True
    print("HAREKET", ad, tuple(round(x) for x in a.frame_range))

# ---------------------------------------------------------------- Yön, T pozu, dışa aktarma
# Meshy iskeleti -Y'ye bakar; bizim insanlarımız +Y'ye (Unity'de +Z)
ana.matrix_world = Matrix.Rotation(math.pi, 4, 'Z') @ ana.matrix_world
# Dosyanın duruş pozu T pozu olmalı: Unity Humanoid eşlemesi referansı buradan alır. Dışa aktarıcı duruşu etkin
# hareketten yazdığı için T pozu kendi klibi (A_TPoz, alfabede ilk) olarak etkin bırakılır; Unity tarafında bu klip atlanır.
ana.animation_data.action = bpy.data.actions.new("A_TPoz")
for pb in ana.pose.bones:
    pb.matrix_basis.identity(); pb.rotation_mode = 'QUATERNION'
    for kanal in ("location", "rotation_quaternion", "scale"):
        for kare in (0, 1): pb.keyframe_insert(kanal, frame=kare)
sahne.frame_set(0)
ana.select_set(True); bpy.context.view_layer.objects.active = ana
bpy.ops.export_scene.fbx(filepath=cikti, use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y',
                         add_leaf_bones=False, object_types={'ARMATURE'}, bake_anim=True, bake_anim_use_all_actions=True,
                         bake_anim_use_nla_strips=False, bake_anim_force_startend_keying=True)
