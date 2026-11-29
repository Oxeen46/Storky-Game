# Kullanım: blender -b Storky_v2.blend --python s5_kare_render.py -- <cikti_klasoru> [3q|oyun|on|yan,...]
import bpy, sys, math
sys.path.insert(0, r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\ArtSource\Stork\Storky_v2\scripts")
import render_util as ru
import storky_anim as A
cikti = sys.argv[sys.argv.index("--") + 1]
gorunumler = sys.argv[sys.argv.index("--") + 2].split(",") if len(sys.argv) > sys.argv.index("--") + 2 else ["3q"]
rig = bpy.data.objects["Storky_Rig"]
sc = bpy.context.scene
for pb in rig.pose.bones:
    for c in pb.constraints: c.mute = True   # pişirilmiş aksiyonlar kısıtsız oynatılır (dışa aktarım durumu)
rig.animation_data_create()
KARELER = [  # (etiket, aksiyon, kare)
    ("Idle", "Idle", 0), ("Walk", "Walk", 4), ("Run", "Run", 3),
    ("Takeoff_6", "Takeoff", 6), ("Glide", "Glide", 0), ("Flap_0_yukari", "Flap", 0), ("Flap_10_kuvvet", "Flap", 10),
    ("Flap_15_asagi", "Flap", 15), ("Brake", "Brake", 0), ("Parachute", "Parachute", 0), ("Lean_Left", "Lean_Left", 0),
    ("Land_4", "Land", 4), ("WaterSkim", "WaterSkim", 4),
    ("Crash_8", "Crash", 8), ("Crash_12", "Crash", 12), ("Crash_20", "Crash", 20), ("Crash_30", "Crash", 30),
    ("Talk_9", "Talk", 9), ("Idle_Variant_26", "Idle_Variant", 26), ("Glide_PitchUp", "Glide_PitchUp", 0),
    ("Glide_PitchDown", "Glide_PitchDown", 0), ("Jump_Start", "Jump_Start", 3), ("Interact_6", "Interact", 6),
]
secim = [k for k in KARELER]
sc_ = ru.kur_sahne(480, 480); cam = ru.kamera(sc_)
for et, ad, f in secim:
    rig.animation_data.action = bpy.data.actions[ad]
    sc.frame_set(f)
    bpy.context.view_layer.update()
    for g in gorunumler:
        if g == "3q": ru.bak(sc_, cam, (0, 0.1, 0.85), (-0.9, -0.7, 0.35), 8, f"{cikti}\{et}_3q.png", ortho=3.2)
        if g == "oyun": ru.bak(sc_, cam, (0, 0.1, 0.9), (0, 1, 0.5), 6, f"{cikti}\{et}_oyun.png", lens=30)
        if g == "yan": ru.bak(sc_, cam, (0, 0.1, 0.85), (-1, 0, 0.05), 8, f"{cikti}\{et}_yan.png", ortho=3.2)
        if g == "on": ru.bak(sc_, cam, (0, 0.1, 0.85), (0, -1, 0.1), 8, f"{cikti}\{et}_on.png", ortho=3.2)
