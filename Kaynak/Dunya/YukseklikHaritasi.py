# Arazinin yükseklik haritası (2,5 m aralıklı): DekorUret.mjs eğimi, suyu ve kotu buradan okur.
# Çalıştırma: blender -b --factory-startup -P Kaynak/Dunya/YukseklikHaritasi.py
# Sıra: PlanCiz.mjs -> YukseklikHaritasi.py -> PlanCiz.mjs (eşyalar yeni yüksekliğe göre yeniden dizilir)
import base64
import json
import math
import os
import sys
import zlib
import numpy as np

KL = os.path.dirname(os.path.abspath(__file__))
A = {"__name__": "arazi", "__file__": os.path.join(KL, "AraziUret.py")}
exec(compile(open(A["__file__"], encoding="utf-8").read(), A["__file__"], "exec"), A)

ADIM = 2.5
# "-- Twisty Canyon,Sunny Lagoon" yazılırsa yalnız o adalar yenilenir, ötekilerin haritası olduğu gibi kalır
SADECE = [a for a in ",".join(sys.argv[sys.argv.index("--") + 1:]).split(",") if a] if "--" in sys.argv else []
sonuc = {"aciklama": "YukseklikHaritasi.py üretir. veri: zlib + base64, int16 santimetre, satır satır (z artar, x artar).", "adim": ADIM, "adalar": {}, "kopruler": {}}
if SADECE:
    sonuc = json.load(open(os.path.join(KL, "Yukseklik.json"), encoding="utf-8"))
tohum = 1
for ada in A["plan"]["adalar"]:
    tohum += 1
    if SADECE and ada["ad"] not in SADECE:
        continue
    poly = A["karaKiyi"][ada["ad"]]
    if ada["tur"] == "ana":
        pr = A["anaProfil"](ada)
        pr["adaAd"] = ada["ad"]
        pr["goller"] = A["golleriBul"](ada, pr, tohum)
        pr["rihtimlar"] = [np.array(al["noktalar"], dtype=np.float64) for al in A["YER_ADA"][ada["ad"]]["alanlar"] if al["tur"] == "rihtim"]
        pr["duzlukler"] = A["duzlukleriBul"](ada, poly, pr, tohum)
    else:
        pr = A["kucukHazirla"](ada, poly, tohum)
    x0, z0 = math.floor(poly[:, 0].min() / ADIM) * ADIM - 60, math.floor(poly[:, 1].min() / ADIM) * ADIM - 60
    nx, nz = int((poly[:, 0].max() + 60 - x0) / ADIM) + 1, int((poly[:, 1].max() + 60 - z0) / ADIM) + 1
    X, Z = np.meshgrid(x0 + np.arange(nx) * ADIM, z0 + np.arange(nz) * ADIM)
    H = A["yukseklik"](X.ravel(), Z.ravel(), poly, ada["merkez"], pr, tohum)[0]
    veri = base64.b64encode(zlib.compress(np.clip(np.round(H * 100), -32000, 32000).astype("<i2").tobytes(), 9)).decode()
    sonuc["adalar"][ada["ad"]] = {"x0": x0, "z0": z0, "nx": nx, "nz": nz, "goller": [round(float(s), 2) for _, s in pr.get("goller") or []], "veri": veri}
    print("HARITA", ada["ad"], nx, nz, round(float(H.min()), 1), round(float(H.max()), 1), len(veri))
sonuc["kopruler"].update({f"{a}/{y}": round(h, 2) for (a, y), h in A["KOPRU_KOT"].items()})
json.dump(sonuc, open(os.path.join(KL, "Yukseklik.json"), "w", encoding="utf-8"), ensure_ascii=False)
print("KOPRU", sonuc["kopruler"])
