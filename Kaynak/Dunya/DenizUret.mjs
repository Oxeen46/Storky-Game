// Adaların dışındaki modeller: beş konma adacığının işareti ve bitkisi, M9 avcı tekneleri, balıkçının çizmesi.
// Adacığın ortasında en az 8 m'lik açık çim kalır: konma ve kontrol noktasıdır.

import { katalog } from "./evBilgi.mjs";
import { yukseklikOku, uzak, gorevKapali } from "./Koyucu.mjs";

const CICEK = ["CicekObekBeyaz01", "CicekObekSari01", "CicekObekMor01", "CicekObekKirmizi01"];
// her adacığın kendi havası: [model, kıyıdan içeri en az, adet, ölçek]
const ADACIK = {
  "Stone 1": { kenar: [["Cali01", 3], ["KucukKaya04", 5], ["Bank01", 1]], cicek: 0 },
  "Stone 2": { kenar: [["Palmiye01", 2], ["Palmiye02", 2], ["Palmiye04", 1], ["Cali02", 3], ["EskiSandik01", 1], ["KucukKaya04", 3]], cicek: 1 },
  "Stone 3": { kenar: [["KucukKaya05", 4], ["Cali01", 2], ["DenizKabugu02", 6], ["Fici01", 2], ["HalatRulosu02", 1], ["IstakozKapani01", 2]], cicek: 0 },
  "Stone 4": { kenar: [["TasObegi01", 3], ["Cam01", 3], ["Cam02", 2], ["KucukKaya04", 5], ["Cali01", 2]], cicek: 2 },
  "Stone 5": { kenar: [["KuruAgac02", 2], ["KuruCali01", 5], ["TasObegi01", 2], ["KucukKaya05", 4], ["DevrikKutuk01", 1]], cicek: 3 }
};
const CIZME_KAYASI = 38; // balıkçının "dev balığı": limandan görünen kayalık

export function denizKur({ deniz, adaciklar, kayaliklar, rnd }) {
  const gruplar = {}, olmadi = [];
  const yaz = (g, model, p, yaw, y, kural, olcek = 1, ek) => {
    if (gorevKapali(g, model)) return;
    if (!katalog[model]) throw new Error("Katalogda yok: " + model);
    const s = [model, +p[0].toFixed(2), +y.toFixed(2), +p[1].toFixed(2), +(((yaw % 360) + 360) % 360).toFixed(1), +olcek.toFixed(2), kural]; if (ek) s.push(ek);
    (gruplar[g] ||= []).push(s);
  };
  for (const a of adaciklar) {
    const h = yukseklikOku(a.ad), [cx, cz] = a.merkez, [rx, rz] = a.yaricap, dolu = [], tema = ADACIK[a.ad];
    for (const n of deniz.filter(n => n.ad.startsWith(a.ad))) {
      if (n.tur !== "adacik") { dolu.push([n.m, 3]); continue; }
      const model = { Palmiye: "Palmiye03" }[n.model] || n.model, k = katalog[model].taban;
      yaz(`${a.ad}/Isaret`, model, n.m, n.yaw || 0, h.y(...n.m), model === "BatikTekne01" ? "yatik" : "zemin", 1, { ad: n.ad }); dolu.push([n.m, Math.max(...k.map(Math.abs)) + 0.8]);
    }
    const bos = (p, r) => uzak(p, [cx, cz]) > 8 + r && h.y(...p) > 2.5 && h.egim(p[0], p[1], 2) < 24 && dolu.every(([q, s]) => uzak(p, q) > r + s);
    const dene = (model, r, t0, t1) => {
      for (let i = 0; i < 80; i++) { const t = rnd() * 6.2832, u = t0 + rnd() * (t1 - t0), p = [cx + Math.cos(t) * rx * u, cz + Math.sin(t) * rz * u]; if (bos(p, r)) { dolu.push([p, r]); return p; } }
      olmadi.push(`${model} @ ${a.ad}`);
    };
    for (const [m, adet] of tema.kenar) for (let i = 0; i < adet; i++) { const k = katalog[m].taban, p = dene(m, Math.max(...k.map(Math.abs)) + 0.3, 0.35, 0.86); if (p) yaz(`${a.ad}/Doga`, m, p, rnd() * 360, h.y(...p), /Kaya|Kutuk|Tas/.test(m) ? "yatik" : "zemin", 0.85 + rnd() * 0.3); }
    for (let i = 0; i < 26; i++) { const p = dene("ot", 0.4, 0.28, 0.85); if (!p) continue; for (let j = 0; j < 3; j++) { const q = [p[0] + (rnd() - 0.5) * 3, p[1] + (rnd() - 0.5) * 3]; if (h.y(...q) > 2.5) yaz(`${a.ad}/Doga`, i % 4 === 0 ? CICEK[tema.cicek] : `CimenObek0${1 + (i % 2)}`, q, rnd() * 360, h.y(...q), "zemin", 0.85 + rnd() * 0.4); } }
  }
  for (const n of deniz.filter(n => n.tur === "avci")) yaz("Deniz/M9", "AvciTekne01", n.m, n.m[1] > 0 ? 160 : 20, 0, "deniz", 1, { ad: n.ad, yalniz: "M9" });
  const c = kayaliklar[CIZME_KAYASI - 1]; yaz("Deniz/Gorev", "EskiCizme01", c.konum, 35, c.yukseklik, "zemin", 1, { ad: "Balıkçının dev balığı (çizme)" });
  return { gruplar, olmadi };
}
