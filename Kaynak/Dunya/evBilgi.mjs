// Ev ve yapı modellerinin kapı yeri (model ekseninde: x sağ, z ön) ve plandaki setlerin model adları.
// Kaynak: Kaynak/Blender/VillamarEvleri.py, KusEvleri.py, OzelYapilar.py
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

export const katalog = JSON.parse(fs.readFileSync(path.join(path.dirname(fileURLToPath(import.meta.url)), "ModelKatalog.json"), "utf8"));

export const SET_MODEL = { V: "VillaEv", K: "KusEvi", KS: "KusSiraEv", E: "SiraEv", S: "DukkanliEv", B: "BalikciEvi" };

export const KAPI = {
  VillaEv01: [-2.5, 5.5], VillaEv02: [-2, 2.2], VillaEv03: [-3, 5.5], VillaEv04: [-3.2, 5], VillaEv05: [0, 6], VillaEv06: [-2, 5],
  VillaEv07: [0, 5.25], VillaEv08: [2.5, 5.75], VillaEv09: [3.5, 5], VillaEv10: [1.5, 3.5], VillaEv11: [-1.5, 5.5], VillaEv12: [2, 4.75],
  SiraEv01: [-1.8, 5], SiraEv02: [0, 5.5], SiraEv03: [1.5, 5], SiraEv04: [0, 5.5],
  DukkanliEv01: [0, 6], DukkanliEv02: [-2.6, 6], DukkanliEv03: [0, 6],
  BalikciEvi01: [-1.5, 5], BalikciEvi02: [-2, 1.8], BalikciEvi03: [0, 4.75],
  KusEvi01: [0, 3.45], KusEvi02: [0, 3.25], KusEvi03: [-1.5, 3.5], KusEvi04: [0, 3.2], KusEvi05: [-1.8, 3.8], KusEvi06: [0, 4],
  KusEvi07: [0, 3.1], KusEvi08: [0, 2.8], KusEvi09: [-1.4, 4],
  KusSiraEv01: [0, 4], KusSiraEv02: [0, 4.25], KusSiraEv03: [0, 4], KusSiraEv04: [0, 4.5], KusSiraEv05: [0, 4.1],
  StorkyEvi: [-1.2, 3.8], SimoneVilla: [-1, 4.5], OmarEvi: [-1.3, 3.5], JaniceEvi: [0, 3.5], PercyEvi: [0, 3.5], BekciKulubesi: [-1, 3.5],
  TimmysHouse01: [-2.5, 5.5], MayorsHouse01: [-1.5, 6.5], HammockHouse01: [-2, 3], OliveFarm01: [-3, 5.5], MillersHouse01: [-2, 5],
  KazikliKusEvi01: [0, 2.6], KazikliKusEvi02: [0, 2.6]
};
export const kapiYeri = model => KAPI[model.replace(/_.*$/, "")] || null;

// Renk sürümleri: "VillaEv01" -> ["VillaEv01_Beyaz", ...]
const renkler = {};
for (const ad of Object.keys(katalog)) { const m = ad.match(/^(VillaEv|KusEvi|KusSiraEv|SiraEv|DukkanliEv|BalikciEvi)\d\d(?=_)/); if (m) (renkler[m[0]] ||= []).push(ad); }
export const renkSurumleri = (set, tip) => renkler[SET_MODEL[set] + String(tip + 1).padStart(2, "0")];

// Ağaç türü -> modeller (plandaki tür adı)
export const AGAC_MODEL = {
  cam: ["Cam01", "Cam02", "Cam03", "Cam02"], yaprak: ["Yaprak01", "Yaprak02", "Yaprak03", "Yaprak04", "Yaprak01", "Yaprak02"],
  zeytin: ["Zeytin01", "Zeytin02", "Zeytin03"], palmiye: ["Palmiye01", "Palmiye02", "Palmiye03", "Palmiye04"], selvi: ["Selvi01", "Selvi03", "Selvi01", "Selvi02"],
  fistik: ["FistikCami01", "FistikCami02"], buyuk: ["BuyukAgac01", "BuyukAgac02"], cali: ["KuruCali01", "KuruCali02", "KuruCali01"],
  limon: ["Limon01"], portakal: ["Portakal01"], elma: ["Elma01"], kiraz: ["Kiraz01", "Elma01"], incir: ["Incir01", "Nar01"]
};
export const MEYVE_TUR = new Set(["limon", "portakal", "elma", "kiraz", "incir", "meyve"]);
export const tacYaricap = m => { const k = katalog[m].kutu; return Math.max(k[2] - k[0], k[3] - k[1]) / 2; };
