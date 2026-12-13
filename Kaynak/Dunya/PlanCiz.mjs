// Storky dünya planı üretici.
// Girdi: DunyaPlani.json ve Yerlesim.json. Çıktı: Yerlesim_Uretilen.json (YerlesimUret.mjs), DunyaPlani_Kiyi.json (Blender'ın okuyacağı kıyı ve bölge verisi) ve DunyaPlani.html (Safa'nın bakacağı plan).
// Çalıştırma: node PlanCiz.mjs (repo: Kaynak/Dunya). Plan sayfası Others/Storky-Others/Konseptler/DunyaPlani altına yazılır.

import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { KATEGORI, modelKatmani, modelListesi, modelSayimi, CIZILMEZ } from "./PlanModel.mjs";
import { yerlesimKur, adaSembolu, etiketKatmani, desenler, noktaStil, renk as yRenk, kimlik } from "./YerlesimUret.mjs";

const klasor = path.dirname(fileURLToPath(import.meta.url));
const sayfaKlasoru = (() => { const o = path.resolve(klasor, "../../../../Others/Storky-Others/Konseptler/DunyaPlani"); return fs.existsSync(o) ? o : klasor; })();
const plan = JSON.parse(fs.readFileSync(path.join(klasor, "DunyaPlani.json"), "utf8"));

// ---------- Yardımcılar ----------

function tohumluRastgele(tohum) {
  let s = (tohum * 9301 + 49297) % 2147483647;
  if (s <= 0) s += 2147483646;
  return () => {
    s = (s * 16807) % 2147483647;
    return (s - 1) / 2147483646;
  };
}

const aciFarki = (a, b) => ((a - b + 540) % 360) - 180;

function sinirKutusu(pts) {
  let x0 = Infinity, z0 = Infinity, x1 = -Infinity, z1 = -Infinity;
  for (const [x, z] of pts) { if (x < x0) x0 = x; if (z < z0) z0 = z; if (x > x1) x1 = x; if (z > z1) z1 = z; }
  return [x0, z0, x1, z1];
}

function icindeMi(p, pts) {
  let ic = false;
  for (let i = 0, j = pts.length - 1; i < pts.length; j = i++) {
    const [xi, zi] = pts[i], [xj, zj] = pts[j];
    if ((zi > p[1]) !== (zj > p[1]) && p[0] < ((xj - xi) * (p[1] - zi)) / (zj - zi) + xi) ic = !ic;
  }
  return ic;
}

function cizgiyeUzaklik(p, cizgi) {
  let en = Infinity;
  for (let i = 0; i < cizgi.length - 1; i++) {
    const [ax, az] = cizgi[i], [bx, bz] = cizgi[i + 1];
    const dx = bx - ax, dz = bz - az;
    const t = Math.max(0, Math.min(1, ((p[0] - ax) * dx + (p[1] - az) * dz) / (dx * dx + dz * dz)));
    const d = Math.hypot(p[0] - (ax + t * dx), p[1] - (az + t * dz));
    if (d < en) en = d;
  }
  return en;
}

function cevre(pts) {
  let u = 0;
  for (let i = 0; i < pts.length; i++) { const a = pts[i], b = pts[(i + 1) % pts.length]; u += Math.hypot(b[0] - a[0], b[1] - a[1]); }
  return u;
}

// ---------- Kıyı üretimi ----------

function kiyiUret(ada, nokta) {
  const rnd = tohumluRastgele(ada.tohum);
  const harmonik = [];
  for (let k = 2; k <= 9; k++) harmonik.push({ k, a: (rnd() * 2 - 1) / Math.pow(k, 0.9), f: rnd() * Math.PI * 2 });
  const [rx, rz] = ada.yaricap;
  const pts = [];
  for (let i = 0; i < nokta; i++) {
    const derece = (i / nokta) * 360;
    const t = (derece * Math.PI) / 180;
    const elips = 1 / Math.sqrt(Math.pow(Math.cos(t) / rx, 2) + Math.pow(Math.sin(t) / rz, 2));
    let g = 0;
    for (const h of harmonik) g += h.a * Math.sin(h.k * t + h.f);
    let ozel = 0;
    for (const s of ada.sekil || []) { const d = aciFarki(derece, s.aci) / s.genislik; ozel += s.miktar * Math.exp(-d * d); }
    const r = elips * (1 + ada.dalga * g + ozel);
    pts.push([ada.merkez[0] + r * Math.cos(t), ada.merkez[1] + r * Math.sin(t)]);
  }
  return pts;
}

function kayaKiyi(k) {
  const pts = [];
  const rnd = tohumluRastgele((Math.abs(Math.round(k.konum[0] * 7 + k.konum[1] * 13)) % 65535) + 5);
  for (let i = 0; i < 20; i++) {
    const t = (i / 20) * Math.PI * 2;
    const r = k.yaricap * (0.85 + rnd() * 0.3);
    pts.push([k.konum[0] + r * Math.cos(t), k.konum[1] + r * Math.sin(t)]);
  }
  return pts;
}

// ---------- Kara parçaları ----------

const karalar = [];
for (const ada of plan.adalar) karalar.push({ ad: ada.ad, tr: ada.tr, tur: ada.tur, kiyi: kiyiUret(ada, ada.tur === "ana" ? 360 : 120), ada });
plan.kayaliklar.forEach((k, i) => karalar.push({ ad: ({ buyuk: "Büyük kayalık ", orta: "Orta kayalık ", kucuk: "Küçük kayalık " }[k.tur]) + (i + 1), tr: "", tur: "kaya_" + k.tur, kiyi: kayaKiyi(k), kaya: k }));

// ---------- Bölge haritası (ana adalar) ----------

const HUCRE = 8;
const yerlesimTipleri = new Set(["yerlesim", "liman", "meydan", "simge"]);

function bolgeHaritasi(kara) {
  const ada = kara.ada;
  const [x0, z0, x1, z1] = sinirKutusu(kara.kiyi);
  const nx = Math.ceil((x1 - x0) / HUCRE), nz = Math.ceil((z1 - z0) / HUCRE);
  const izgara = new Int16Array(nx * nz).fill(-1);
  const bolgeler = ada.bolgeler.map(b => ({ ...b, dunyaTohum: [ada.merkez[0] + b.tohum[0], ada.merkez[1] + b.tohum[1]], hucre: 0, sx: 0, sz: 0 }));
  for (let j = 0; j < nz; j++) for (let i = 0; i < nx; i++) {
    const p = [x0 + (i + 0.5) * HUCRE, z0 + (j + 0.5) * HUCRE];
    if (!icindeMi(p, kara.kiyi)) continue;
    // organik sınır: mesafeye hafif dalga
    const dalga = 1 + 0.07 * Math.sin(p[0] / 37 + p[1] / 53) + 0.05 * Math.cos(p[1] / 29 - p[0] / 61);
    let en = Infinity, ei = -1;
    bolgeler.forEach((b, bi) => {
      const d = (Math.hypot(p[0] - b.dunyaTohum[0], p[1] - b.dunyaTohum[1]) / b.agirlik) * dalga;
      if (d < en) { en = d; ei = bi; }
    });
    izgara[j * nx + i] = ei;
    const b = bolgeler[ei]; b.hucre++; b.sx += p[0]; b.sz += p[1];
  }
  for (const b of bolgeler) { b.alanHa = (b.hucre * HUCRE * HUCRE) / 10000; b.merkez = [b.sx / b.hucre, b.sz / b.hucre]; }
  const bolgeAt = p => {
    const i = Math.floor((p[0] - x0) / HUCRE), j = Math.floor((p[1] - z0) / HUCRE);
    if (i < 0 || j < 0 || i >= nx || j >= nz) return -1;
    return izgara[j * nx + i];
  };
  return { x0, z0, nx, nz, izgara, bolgeler, bolgeAt };
}

// ---------- Hesaplar ----------

const anaAdalar = karalar.filter(k => k.tur === "ana").map(k => {
  const harita = bolgeHaritasi(k);
  const karaHa = harita.bolgeler.reduce((t, b) => t + b.alanHa, 0);
  const yerlesimHa = harita.bolgeler.filter(b => yerlesimTipleri.has(b.tip)).reduce((t, b) => t + b.alanHa, 0);
  return { kara: k, harita, karaHa, yerlesimHa };
});

function enYakin(a, b) {
  let best = Infinity, pa = null, pb = null;
  for (const p of a.kiyi) for (const q of b.kiyi) { const d = Math.hypot(p[0] - q[0], p[1] - q[1]); if (d < best) { best = d; pa = p; pb = q; } }
  return { d: best, pa, pb };
}
const komsu = karalar.map(k => {
  let en = null;
  for (const o of karalar) { if (o === k) continue; const r = enYakin(k, o); if (!en || r.d < en.d) en = { ...r, komsu: o.ad }; }
  return { ad: k.ad, ...en };
});
const rotaAdlari = ["Featherby Isle", "Stone 1", "Stone 2", "Stone 3", "Stone 4", "Stone 5", "Villamar"];
const rota = [];
for (let i = 0; i < rotaAdlari.length - 1; i++) {
  const a = karalar.find(k => k.ad === rotaAdlari[i]), b = karalar.find(k => k.ad === rotaAdlari[i + 1]);
  rota.push({ a: a.ad, b: b.ad, ...enYakin(a, b) });
}
const kesifBag = karalar.filter(k => k.tur === "kesif").map(k => {
  let en = null;
  for (const o of karalar) { if (o === k) continue; const r = enYakin(k, o); if (!en || r.d < en.d) en = { a: k.ad, b: o.ad, ...r }; }
  return en;
});
const tumKutu = sinirKutusu(karalar.flatMap(k => k.kiyi));
const sis = plan.dunya.sisSiniri || [tumKutu[0] - plan.dunya.sisBasla, tumKutu[1] - plan.dunya.sisBasla, tumKutu[2] + plan.dunya.sisBasla, tumKutu[3] + plan.dunya.sisBasla];

// ---------- Yerleşim ----------

const Y = yerlesimKur({ klasor, plan, karalar, anaAdalar });

// ---------- Blender için çıktı ----------

const yuvarla = p => [Math.round(p[0] * 10) / 10, Math.round(p[1] * 10) / 10];
fs.writeFileSync(path.join(klasor, "DunyaPlani_Kiyi.json"), JSON.stringify({
  aciklama: "PlanCiz.mjs tarafından üretildi; elle düzenleme. Birim metre, x doğu, z kuzey. Kıyı noktaları saat yönünün tersine.",
  sisSiniri: sis.map(v => Math.round(v)),
  karalar: karalar.map(k => ({ ad: k.ad, tur: k.tur, kiyi: k.kiyi.map(yuvarla), cevre: Math.round(cevre(k.kiyi)), kutu: sinirKutusu(k.kiyi).map(v => Math.round(v)) })),
  bolgeHaritalari: anaAdalar.map(a => ({
    ada: a.kara.ad, hucre: HUCRE, x0: a.harita.x0, z0: a.harita.z0, nx: a.harita.nx, nz: a.harita.nz,
    bolgeler: a.harita.bolgeler.map(b => ({ ad: b.ad, tip: b.tip, yukseklik: b.yukseklik, alanHa: Math.round(b.alanHa * 10) / 10 })),
    izgara: Array.from(a.harita.izgara)
  }))
}));

// ---------- Renkler ----------

const renk = {
  denizDerin: "#2f7f9e", denizSig: "#5cc3c9", sig2: "#8fdcd3",
  kara: "#9cc46a", karaVillamar: "#b9c779", kum: "#ecd9a0", kaya: "#9a9187", ucurum: "#6b5444",
  adacik: "#a39a8c", kesif: "#c2b37c", nehir: "#4fa7d6", termik: "#ff8c3a", yazi: "#1f2a30"
};
const tipRenkleri = {
  yerlesim: ["#f4a261", "#f6bd60", "#e9a178", "#f28482", "#f7c59f", "#eeb17a", "#e5989b"],
  simge: ["#d65a5a", "#c44d6a", "#d9736a", "#b85450"],
  meydan: ["#ffd166"], liman: ["#7fb3d5"], sazlik: ["#8fbf9f"], zeytinlik: ["#a3b18a"], doga: ["#b9dc8f"]
};
function bolgeRengi(bolgeler) {
  const sayac = {};
  return bolgeler.map(b => { const liste = tipRenkleri[b.tip] || ["#bbb"]; const i = sayac[b.tip] = (sayac[b.tip] ?? -1) + 1; return liste[i % liste.length]; });
}
const adaZemin = a => a.ad === "Villamar" ? renk.karaVillamar : a.ana ? renk.kara : a.d.zemin === "kizil" ? "#d98a5f" : a.d.zemin === "kum" ? "#efdca8" : "#a8cc78";

// ---------- SVG ----------

const sx = x => x, sy = z => -z;
const poly = pts => pts.map(p => `${sx(p[0]).toFixed(1)},${sy(p[1]).toFixed(1)}`).join(" ");

function arcNoktalari(ada, kiyi, aci, genislik) {
  const n = kiyi.length, out = [];
  for (let i = 0; i < n; i++) { const derece = (i / n) * 360; if (Math.abs(aciFarki(derece, aci)) <= genislik / 2) out.push(kiyi[i]); }
  return out.sort((p, q) => {
    const ap = Math.atan2(p[1] - ada.merkez[1], p[0] - ada.merkez[0]) * 180 / Math.PI;
    const aq = Math.atan2(q[1] - ada.merkez[1], q[0] - ada.merkez[0]) * 180 / Math.PI;
    return aciFarki(ap, aci) - aciFarki(aq, aci);
  });
}

// Bölge renkleri ve sınırları (sembolün altına, soluk)
function bolgeKatmani(a) {
  const h = a.harita, renkler = bolgeRengi(h.bolgeler);
  let s = "";
  const gruplar = h.bolgeler.map(() => []);
  for (let j = 0; j < h.nz; j++) {
    let i = 0;
    while (i < h.nx) {
      const r = h.izgara[j * h.nx + i];
      if (r < 0) { i++; continue; }
      let k = i;
      while (k + 1 < h.nx && h.izgara[j * h.nx + k + 1] === r) k++;
      const x = h.x0 + i * HUCRE, z = h.z0 + (j + 1) * HUCRE;
      gruplar[r].push(`M${x},${-z}h${(k - i + 1) * HUCRE}v${HUCRE}h${-(k - i + 1) * HUCRE}z`);
      i = k + 1;
    }
  }
  gruplar.forEach((g, r) => { s += `<path d="${g.join("")}" fill="${renkler[r]}" fill-opacity="0.75" shape-rendering="crispEdges"/>`; });
  return s;
}

// Bölge sınır çizgileri; r verilirse yalnızca o bölgenin sınırı
function sinirCizgisi(a, r) {
  const h = a.harita;
  let d = "";
  for (let j = 0; j < h.nz; j++) for (let i = 0; i < h.nx; i++) {
    const c = h.izgara[j * h.nx + i];
    const x = h.x0 + i * HUCRE, z = h.z0 + j * HUCRE;
    const sag = i + 1 < h.nx ? h.izgara[j * h.nx + i + 1] : -1;
    const ust = j + 1 < h.nz ? h.izgara[(j + 1) * h.nx + i] : -1;
    if (r === undefined) {
      if (c >= 0 && sag >= 0 && sag !== c) d += `M${x + HUCRE},${-z}v${-HUCRE}`;
      if (c >= 0 && ust >= 0 && ust !== c) d += `M${x},${-(z + HUCRE)}h${HUCRE}`;
    } else {
      if ((c === r) !== (sag === r) && (c >= 0 || sag >= 0)) d += `M${x + HUCRE},${-z}v${-HUCRE}`;
      if ((c === r) !== (ust === r) && (c >= 0 || ust >= 0)) d += `M${x},${-(z + HUCRE)}h${HUCRE}`;
      if (i === 0 && c === r) d += `M${x},${-z}v${-HUCRE}`;
      if (j === 0 && c === r) d += `M${x},${-z}h${HUCRE}`;
    }
  }
  return d;
}

function bolgeMaskesi(a, r, kutu) {
  const h = a.harita;
  let d = `M${kutu[0] - 10},${-kutu[3] - 10}H${kutu[2] + 10}V${-kutu[1] + 10}H${kutu[0] - 10}Z`;
  for (let j = 0; j < h.nz; j++) {
    let i = 0;
    while (i < h.nx) {
      if (h.izgara[j * h.nx + i] !== r) { i++; continue; }
      let k = i; while (k + 1 < h.nx && h.izgara[j * h.nx + k + 1] === r) k++;
      d += `M${h.x0 + i * HUCRE},${-(h.z0 + (j + 1) * HUCRE)}h${(k - i + 1) * HUCRE}v${HUCRE}h${-(k - i + 1) * HUCRE}z`;
      i = k + 1;
    }
  }
  return `<path d="${d}" fill="#ffffff" fill-opacity="0.55" fill-rule="evenodd"/>`;
}

function termikCiz(x, z, h, f) {
  const r = 34 * f;
  return `<g><circle cx="${x}" cy="${-z}" r="${r}" fill="${renk.termik}" stroke="#ffffff" stroke-width="${6 * f}"/>` +
    `<path d="M${x - r * 0.45},${-z + r * 0.35} q${r * 0.45},${-r * 0.9} ${r * 0.9},${-r * 0.7}" fill="none" stroke="#ffffff" stroke-width="${6 * f}" stroke-linecap="round"/>` +
    `<text x="${x + r * 1.3}" y="${-z + r * 0.4}" font-size="${50 * f}" fill="#fff4e8" font-weight="700" paint-order="stroke" stroke="#7a3d10" stroke-width="${8 * f}">${h} m</text></g>`;
}

const kullan = a => `<use href="#ada${kimlik(a.ad)}"/>`;

// Bütün dünya
function genelCiz() {
  const [x0, z0, x1, z1] = [-plan.dunya.genislik / 2, -plan.dunya.derinlik / 2, plan.dunya.genislik / 2, plan.dunya.derinlik / 2];
  let s = `<svg viewBox="${x0} ${-z1} ${x1 - x0} ${z1 - z0}" xmlns="http://www.w3.org/2000/svg" font-family="Segoe UI, sans-serif">`;
  s += `<defs><radialGradient id="deniz0" cx="50%" cy="50%" r="70%"><stop offset="0" stop-color="${renk.denizSig}"/><stop offset="1" stop-color="${renk.denizDerin}"/></radialGradient>
    <pattern id="sisDesen" width="120" height="120" patternUnits="userSpaceOnUse" patternTransform="rotate(45)"><rect width="120" height="120" fill="#ffffff" fill-opacity="0.35"/><line x1="0" y1="0" x2="0" y2="120" stroke="#ffffff" stroke-width="30" stroke-opacity="0.5"/></pattern></defs>`;
  s += `<rect x="${x0}" y="${-z1}" width="${x1 - x0}" height="${z1 - z0}" fill="url(#deniz0)"/>`;
  for (let x = Math.ceil(x0 / 500) * 500; x <= x1; x += 500) s += `<line x1="${x}" y1="${-z1}" x2="${x}" y2="${-z0}" stroke="#ffffff" stroke-opacity="${x % 1000 === 0 ? 0.25 : 0.1}" stroke-width="${x % 1000 === 0 ? 6 : 3}"/>`;
  for (let z = Math.ceil(z0 / 500) * 500; z <= z1; z += 500) s += `<line x1="${x0}" y1="${-z}" x2="${x1}" y2="${-z}" stroke="#ffffff" stroke-opacity="${z % 1000 === 0 ? 0.25 : 0.1}" stroke-width="${z % 1000 === 0 ? 6 : 3}"/>`;
  s += `<path fill-rule="evenodd" fill="url(#sisDesen)" d="M${x0 - 10},${-z1 - 10} H${x1 + 10} V${-z0 + 10} H${x0 - 10} Z M${sis[0]},${-sis[3]} H${sis[2]} V${-sis[1]} H${sis[0]} Z"/>`;
  s += `<rect x="${sis[0]}" y="${-sis[3]}" width="${sis[2] - sis[0]}" height="${sis[3] - sis[1]}" fill="none" stroke="#ffffff" stroke-dasharray="60 40" stroke-width="10" rx="300"/>`;
  s += `<text x="${sis[0] + 80}" y="${-sis[3] - 60}" font-size="110" fill="#ffffff" font-weight="600">Sis sınırı · leylek nazikçe geri döner</text>`;
  for (const k of karalar) { const g = k.tur === "ana" ? 220 : k.tur.startsWith("kaya") ? 40 : 90; s += `<polygon points="${poly(k.kiyi)}" fill="${renk.sig2}" stroke="${renk.sig2}" stroke-width="${g}" stroke-linejoin="round" opacity="0.55"/>`; }
  for (const k of karalar) { const g = k.tur === "ana" ? 60 : k.tur.startsWith("kaya") ? 14 : 30; s += `<polygon points="${poly(k.kiyi)}" fill="#ffffff" stroke="#e9fbf7" stroke-width="${g}" stroke-linejoin="round" opacity="0.6"/>`; }
  for (const k of karalar.filter(k => k.tur === "adacik" || k.tur.startsWith("kaya"))) s += `<polygon points="${poly(k.kiyi)}" fill="${k.tur === "adacik" ? renk.adacik : renk.kaya}" stroke="#5d6b4a" stroke-width="4"/>`;
  for (const a of Y.adalar) s += kullan(a);
  for (const a of anaAdalar) {
    const ada = a.kara.ada;
    for (const b of a.harita.bolgeler) if (b.alanHa > 4) s += `<text x="${b.merkez[0]}" y="${-b.merkez[1]}" font-size="34" text-anchor="middle" fill="${renk.yazi}" font-weight="700" paint-order="stroke" stroke="#ffffff" stroke-width="7">${b.ad}</text>`;
    s += termikCiz(ada.merkez[0] + ada.termik.konum[0], ada.merkez[1] + ada.termik.konum[1], ada.termik.yukseklik, 1);
    const kutu = sinirKutusu(a.kara.kiyi);
    s += `<text x="${ada.merkez[0]}" y="${-kutu[3] - 90}" font-size="120" text-anchor="middle" fill="#ffffff" font-weight="800" paint-order="stroke" stroke="${renk.denizDerin}" stroke-width="18">${a.kara.ad} · ${a.kara.tr}</text>`;
  }
  for (const a of Y.adalar.filter(a => !a.ana)) { const t = a.noktalar.find(n => n.tur === "termik"); if (t) s += termikCiz(t.m[0], t.m[1], t.yukseklik, 0.8); }
  for (const k of karalar.filter(k => k.tur === "adacik" || k.tur === "kesif")) {
    const kutu = sinirKutusu(k.kiyi), fs1 = k.tur === "kesif" ? 70 : 55;
    s += `<text x="${k.ada.merkez[0]}" y="${-kutu[3] - 30}" font-size="${fs1}" text-anchor="middle" fill="#ffffff" font-weight="700" paint-order="stroke" stroke="${renk.denizDerin}" stroke-width="${fs1 * 0.2}">${k.ad}</text>`;
    const alt = k.tur === "kesif" ? `${k.ada.tr} · ${k.ada.simge} · ~${k.ada.yukseklik} m` : `${k.ada.tr} · ~${k.ada.yukseklik} m`;
    s += `<text x="${k.ada.merkez[0]}" y="${-kutu[1] + fs1 * 0.9}" font-size="${fs1 * 0.7}" text-anchor="middle" fill="#ffffff" paint-order="stroke" stroke="${renk.denizDerin}" stroke-width="${fs1 * 0.15}">${alt}</text>`;
  }
  for (const k of plan.kayaliklar.filter(k => k.tur === "buyuk")) s += termikCiz(k.konum[0], k.konum[1], k.termik, 0.6);
  for (const n of Y.deniz) { const [c, h] = noktaStil[n.tur]; s += `<circle cx="${n.m[0]}" cy="${-n.m[1]}" r="32" fill="${c}" stroke="#fff" stroke-width="6"/><text x="${n.m[0]}" y="${-n.m[1] + 13}" font-size="38" text-anchor="middle" fill="#fff" font-weight="800">${h}</text>`; }
  for (const r of [...rota, ...kesifBag]) {
    const mx = (r.pa[0] + r.pb[0]) / 2, mz = (r.pa[1] + r.pb[1]) / 2, fazla = r.d > 650;
    s += `<line x1="${r.pa[0]}" y1="${-r.pa[1]}" x2="${r.pb[0]}" y2="${-r.pb[1]}" stroke="${fazla ? "#ff4d4d" : "#ffffff"}" stroke-width="8" stroke-dasharray="30 20"/>`;
    s += `<text x="${mx}" y="${-mz - 25}" font-size="60" text-anchor="middle" fill="#ffffff" font-weight="700" paint-order="stroke" stroke="${renk.denizDerin}" stroke-width="12">${Math.round(r.d)} m</text>`;
  }
  const bx = x0 + 250, bz = z0 + 250;
  s += `<rect x="${bx}" y="${-bz - 40}" width="1000" height="40" fill="#ffffff"/><rect x="${bx}" y="${-bz - 40}" width="500" height="40" fill="${renk.yazi}"/>`;
  s += `<text x="${bx}" y="${-bz - 70}" font-size="90" fill="#ffffff" font-weight="700">0</text><text x="${bx + 1000}" y="${-bz - 70}" font-size="90" fill="#ffffff" font-weight="700" text-anchor="middle">1 km</text>`;
  const nx = x1 - 300, nz = z1 - 400;
  s += `<path d="M${nx},${-nz - 160} L${nx + 70},${-nz + 40} L${nx},${-nz} L${nx - 70},${-nz + 40} Z" fill="#ffffff"/><text x="${nx}" y="${-nz + 160}" font-size="110" text-anchor="middle" fill="#ffffff" font-weight="800">K</text>`;
  return s + `</svg>`;
}

// Yakın çizim: gorus = [x0, z0, x1, z1]
function yakinCiz(a, gorus, secenek = {}) {
  const [x0, z0, x1, z1] = gorus, w = x1 - x0, f = w / (secenek.bolge ? 42 : 62);
  let s = `<svg viewBox="${x0} ${-z1} ${w} ${z1 - z0}" xmlns="http://www.w3.org/2000/svg" font-family="Segoe UI, sans-serif">`;
  s += `<rect x="${x0}" y="${-z1}" width="${w}" height="${z1 - z0}" fill="#4aa7bd"/>`;
  s += `<polygon points="${poly(a.kara.kiyi)}" fill="${renk.sig2}" stroke="${renk.sig2}" stroke-width="${a.ana ? 90 : 40}" stroke-linejoin="round" opacity="0.6"/>`;
  for (const b of a.ada.kumsal || []) { const p = arcNoktalari(a.ada, a.kara.kiyi, b.aci, b.genislik); if (p.length) s += `<polyline points="${poly(p)}" fill="none" stroke="${renk.kum}" stroke-width="24" stroke-linecap="round" stroke-linejoin="round"/>`; }
  s += kullan(a);
  if (secenek.bolge) s += `<use href="#model${kimlik(a.ad)}"/>`;
  for (const u of a.ada.ucurum || []) { const p = arcNoktalari(a.ada, a.kara.kiyi, u.aci, u.genislik); if (p.length) s += `<polyline points="${poly(p)}" fill="none" stroke="${renk.ucurum}" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>`; }
  const adim = w > 900 ? 100 : 50;
  for (let x = Math.ceil(x0 / adim) * adim; x <= x1; x += adim) s += `<line x1="${x}" y1="${-z1}" x2="${x}" y2="${-z0}" stroke="#ffffff" stroke-opacity="0.18" stroke-width="${w / 900}"/>`;
  for (let z = Math.ceil(z0 / adim) * adim; z <= z1; z += adim) s += `<line x1="${x0}" y1="${-z}" x2="${x1}" y2="${-z}" stroke="#ffffff" stroke-opacity="0.18" stroke-width="${w / 900}"/>`;
  if (a.ana && secenek.bolgeNo === undefined) s += `<path d="${sinirCizgisi(a.ana)}" stroke="#3b2a20" stroke-width="${w / 700}" stroke-dasharray="${w / 150} ${w / 250}" fill="none" opacity="0.6"/>`;
  if (secenek.bolgeNo !== undefined) {
    s += bolgeMaskesi(a.ana, secenek.bolgeNo, gorus);
    s += `<path d="${sinirCizgisi(a.ana, secenek.bolgeNo)}" stroke="#3b2a20" stroke-width="${w / 300}" fill="none"/>`;
  }
  // bölge adları önce yer kaplar, diğer etiketler onlardan kaçar
  const dolu = [];
  if (a.ana && secenek.bolgeNo === undefined) for (const b of a.ana.harita.bolgeler) { const w = b.ad.length * f * 0.62 * 0.58; dolu.push([b.merkez[0] - w / 2, b.merkez[1] - f * 0.25, b.merkez[0] + w / 2, b.merkez[1] + f * 0.5]); }
  s += etiketKatmani(a, gorus, f, { ...secenek, dolu });
  if (a.ana && secenek.bolgeNo === undefined) for (const b of a.ana.harita.bolgeler) s += `<text x="${b.merkez[0]}" y="${-b.merkez[1]}" font-size="${f * 0.62}" text-anchor="middle" fill="#1f2a30" font-weight="800" opacity="0.75" paint-order="stroke" stroke="#ffffff" stroke-width="${f * 0.2}">${b.ad}</text>`;
  // ölçek
  const olcek = w > 900 ? 200 : w > 400 ? 100 : 50, bx = x0 + w * 0.03, bz = z0 + (z1 - z0) * 0.04;
  s += `<rect x="${bx}" y="${-bz - f * 0.3}" width="${olcek}" height="${f * 0.3}" fill="#ffffff"/><rect x="${bx}" y="${-bz - f * 0.3}" width="${olcek / 2}" height="${f * 0.3}" fill="${renk.yazi}"/>`;
  s += `<text x="${bx + olcek}" y="${-bz - f * 0.5}" font-size="${f * 0.55}" fill="#ffffff" font-weight="700" text-anchor="end">${olcek} m</text>`;
  return s + `</svg>`;
}

const pay = (k, p) => [k[0] - p, k[1] - p, k[2] + p, k[3] + p];
function oranla(k, oran) {
  let [x0, z0, x1, z1] = k; const w = x1 - x0, h = z1 - z0;
  if (w / h < oran) { const e = (h * oran - w) / 2; x0 -= e; x1 += e; } else { const e = (w / oran - h) / 2; z0 -= e; z1 += e; }
  return [x0, z0, x1, z1];
}
function bolgeKutusu(a, r) {
  const h = a.harita; let x0 = Infinity, z0 = Infinity, x1 = -Infinity, z1 = -Infinity;
  for (let j = 0; j < h.nz; j++) for (let i = 0; i < h.nx; i++) if (h.izgara[j * h.nx + i] === r) {
    x0 = Math.min(x0, h.x0 + i * HUCRE); x1 = Math.max(x1, h.x0 + (i + 1) * HUCRE); z0 = Math.min(z0, h.z0 + j * HUCRE); z1 = Math.max(z1, h.z0 + (j + 1) * HUCRE);
  }
  let k = pay([x0, z0, x1, z1], 30);
  const m = [(k[0] + k[2]) / 2, (k[1] + k[3]) / 2], en = 260;
  if (k[2] - k[0] < en) { k[0] = m[0] - en / 2; k[2] = m[0] + en / 2; }
  if (k[3] - k[1] < en * 0.7) { k[1] = m[1] - en * 0.35; k[3] = m[1] + en * 0.35; }
  return oranla(k, 1.35);
}

// ---------- Sayfa ----------

const tipAd = { yerlesim: "Yerleşim", simge: "Simge yapı", meydan: "Meydan", liman: "Liman", sazlik: "Sazlık", zeytinlik: "Zeytinlik", doga: "Doğa" };
const noktaAd = { gorev: "Görev noktası", karakter: "Karakter evi / önemli kişi", yanGorev: "Yan görev", miniOyun: "Mini oyun (Pip bayrağı)", kartpostal: "Kartpostal", teslimat: "Teslimat evi", seyir: "Seyir noktası", avci: "Avcı teknesi (M9)" };
const say = (a, f) => a.evler.filter(f).length;

function bolgeTablosu(a) {
  const renkler = bolgeRengi(a.ana.harita.bolgeler);
  const satirlar = a.ana.harita.bolgeler.map((b, i) => {
    const yap = a.yapilar.filter(y => a.ana.harita.bolgeAt(y.m) === i && ["simge", "kule", "ozelEv"].includes(y.tur)).map(y => y.ad).join(", ");
    return `<tr><td><i style="background:${renkler[i]}"></i>${b.ad}</td><td>${b.tr}</td><td>${tipAd[b.tip]}</td><td>${b.alanHa.toFixed(1)} ha</td><td>${a.bolgeEv[b.ad] || "—"}</td><td>${yap || "—"}</td></tr>`;
  }).join("");
  return `<table><tr><th>Bölge</th><th></th><th>Tür</th><th>Alan</th><th>Ev</th><th>Simge ve özel yapılar</th></tr>${satirlar}
  <tr class="toplam"><td>Toplam</td><td></td><td></td><td>${a.ana.karaHa.toFixed(0)} ha</td><td>${a.evler.length}</td><td>${a.yapilar.filter(y => ["simge", "kule", "ozelEv", "yapi"].includes(y.tur)).length} yapı · ${a.agaclar.length} ağaç</td></tr></table>`;
}

function evOzeti(a) {
  const setler = {};
  for (const e of a.evler) setler[e.set] = (setler[e.set] || 0) + 1;
  return Object.entries(setler).map(([k, v]) => `${Y.tasarim.evSetleri[k].ad}: <b>${v}</b>`).join(" · ");
}

function adaBolumu(a) {
  const k = oranla(pay(sinirKutusu(a.kara.kiyi), 50), 1.35);
  let s = `<div class="kart"><h2>${a.ad} · ${a.ada.tr} · yerleşim planı</h2>${yakinCiz(a, k)}
  <p class="not">${evOzeti(a)} · toplam <b>${a.evler.length}</b> ev. Ağaç: ${a.agaclar.length}. Izgara 100 m. Kesikli ince çizgiler bölge sınırı.</p>${bolgeTablosu(a)}${modelListesi(a.dekor.gruplar, g => g === "Ada").replace("Yerleştirilen modeller", "Bölgelere girmeyen eşya (deniz, kıyı, rıhtım)")}</div>`;
  s += `<h3 class="ara">${a.ad} · bölgeler yakından</h3><div class="iki">`;
  a.ana.harita.bolgeler.forEach((b, i) => {
    const kutu = bolgeKutusu(a.ana, i);
    const noktalar = a.noktalar.filter(n => a.ana.harita.bolgeAt(n.m) === i && n.tur !== "teslimat");
    const teslimat = a.noktalar.filter(n => a.ana.harita.bolgeAt(n.m) === i && n.tur === "teslimat").length;
    s += `<div class="kart"><h2>${b.ad} <span>· ${b.tr} · ${b.alanHa.toFixed(1)} ha · ${a.bolgeEv[b.ad] || 0} ev</span></h2>${yakinCiz(a, kutu, { bolge: true, bolgeNo: i })}
    <p class="not">${a.notlar[b.ad] || ""}${noktalar.length ? `<br><b>Oyun noktaları:</b> ${noktalar.map(n => n.ad + (n.oneri ? " (öneri)" : "")).join(" · ")}` : ""}${teslimat ? `<br><b>Teslimat evleri:</b> ${teslimat}` : ""}</p>${modelListesi(a.dekor.gruplar, g => g === b.ad)}</div>`;
  });
  return s + `</div>`;
}

function kesifKarti(a) {
  const k = oranla(pay(sinirKutusu(a.kara.kiyi), 40), 1.35);
  const nok = a.noktalar.filter(n => n.tur !== "termik");
  return `<div class="kart"><h2>${a.ad} <span>· ${a.ada.tr} · ~${a.ada.yukseklik} m</span></h2>${yakinCiz(a, k, { bolge: true })}
  <p class="not">${a.kesifNot}<br><b>Oyun noktaları:</b> ${nok.map(n => n.ad).join(" · ")}</p>${modelListesi(a.dekor.gruplar, () => true)}</div>`;
}

// Konma adacığı: kıyı, işaret ve bitkiler
function adacikKarti(k) {
  const g = oranla(pay(sinirKutusu(k.kiyi), 12), 1.35), [x0, z0, x1, z1] = g, w = x1 - x0;
  return `<div class="kart"><h2>${k.ad} <span>· ${k.ada.tr} · ~${k.ada.yukseklik} m</span></h2><svg viewBox="${x0} ${-z1} ${w} ${z1 - z0}" xmlns="http://www.w3.org/2000/svg" font-family="Segoe UI, sans-serif"><rect x="${x0}" y="${-z1}" width="${w}" height="${z1 - z0}" fill="#4aa7bd"/><polygon points="${poly(k.kiyi)}" fill="#a8cc78" stroke="${renk.ucurum}" stroke-width="2"/><use href="#modelDeniz"/><circle cx="${k.ada.merkez[0]}" cy="${-k.ada.merkez[1]}" r="8" fill="none" stroke="#fff" stroke-dasharray="2 1.5" stroke-width="0.5"/><rect x="${x0 + w * 0.03}" y="${-z0 - 4}" width="20" height="1" fill="#fff"/><text x="${x0 + w * 0.03}" y="${-z0 - 5}" font-size="4" fill="#fff" font-weight="700">20 m</text></svg>${modelListesi(Y.denizGruplar, b => b === k.ad)}</div>`;
}

function lejant() {
  const kutu = (c, t, ek = "") => `<span class="l"><i style="background:${c};${ek}"></i>${t}</span>`;
  const r = yRenk;
  return `<div class="kart lejant"><h2>Lejant</h2>
  <div>${kutu("#c96f4a", "Kuş evi (Featherby)")}${kutu("#c8553d", "Villa (Villamar)")}${kutu("#d8a24a", "Sıra ev (Old Town)")}${kutu("#c24f3d", "Dükkânlı ev")}${kutu("#5d8fb3", "Balıkçı evi")}<span class="l">Evlerin koyu kenarı ön cephe: kapı yola bakar.</span></div>
  <div>${kutu(r.simge, "Simge yapı")}${kutu(r.kule, "Kule")}${kutu(r.ozelEv, "Karakter evi")}${kutu(r.yapi, "Diğer yapı")}${kutu(r.iskele, "İskele")}${kutu("#ffffff", "Tekne", "border-color:#2d3b45")}${kutu(r.kopru, "Köprü")}${kutu(r.duvar, "Sur")}<span class="l">Kesikli kenar: öneri (belgede yeri tanımsız).</span></div>
  <div>${kutu(r.yol, "Cadde / sokak", "border-color:#b49a6a")}${kutu(r.aralik, "Dar sokak")}${kutu(r.patika, "Patika")}${kutu(r.meydan, "Meydan")}${kutu(r.avlu, "Avlu")}${kutu(r.rihtim, "Rıhtım")}${kutu(r.park, "Park")}${kutu(r.orman, "Orman")}${kutu(r.koru, "Koru (evler ağaç arasında)")}${kutu(r.cayir, "Çayır")}${kutu(r.cicek, "Çiçek tarlası")}${kutu(r.sazlik, "Sazlık")}${kutu(r.gol, "Göl / lagün")}${kutu(r.kumsal, "Kumsal")}${kutu(r.zeytinlik, "Zeytinlik")}${kutu(r.tarla, "Tarla")}${kutu(r.bahce, "Hobi bahçesi")}${kutu(r.meyve, "Meyve bahçesi")}${kutu(r.kanyon, "Kanyon")}</div>
  <div>${kutu(r.termik, "Termik (gerçek çap)", "border-radius:50%;opacity:.6")}${Object.entries(noktaStil).map(([k, [c, h]]) => `<span class="l"><b class="n" style="background:${c}">${h}</b>${noktaAd[k]}</span>`).join("")}${kutu(r.rota, "Parkur ve halkalar")}</div>
  <div><b>Eşya (yalnız bölge, keşif adası ve adacık çizimlerinde; gerçek boy ve yön):</b> ${Object.entries(KATEGORI).filter(([k]) => k !== "Doga" && !CIZILMEZ.includes(k)).map(([, [ad, c]]) => kutu(c, ad)).join("")}</div></div>`;
}

const fbA = Y.adalar.find(a => a.ad === "Featherby Isle"), vmA = Y.adalar.find(a => a.ad === "Villamar");
const rotaSatir = rota.map(r => `<li>${r.a} → ${r.b}: <b>${Math.round(r.d)} m</b>${r.d > 650 ? " ⚠️" : ""}</li>`).join("");
const kesifSatir = kesifBag.map(r => `<li>${r.a} ← ${r.b}: <b>${Math.round(r.d)} m</b>${r.d > 650 ? " ⚠️" : ""}</li>`).join("");
const uzak = komsu.filter(k => k.d > 650);
const termikSay = 2 + Y.adalar.filter(a => !a.ana && a.noktalar.some(n => n.tur === "termik")).length + plan.kayaliklar.filter(k => k.tur === "buyuk").length;

const gizliTanimlar = `<svg width="0" height="0" style="position:absolute"><defs>${desenler()}${Y.adalar.map(a => adaSembolu(a, a.ana ? bolgeKatmani(a.ana) : "", adaZemin(a)) + modelKatmani(a.dekor.gruplar, kimlik(a.ad))).join("")}${modelKatmani(Y.denizGruplar, "Deniz")}</defs></svg>`;

const html = `<!doctype html><html lang="tr"><head><meta charset="utf-8"><title>Storky · Dünya planı</title>
<style>
  body{margin:0;background:#f5f1e8;color:#1f2a30;font-family:"Segoe UI",sans-serif}
  header{padding:22px 32px 6px} h1{margin:0;font-size:26px} .alt{color:#5a6670;margin-top:4px}
  main{padding:10px 32px 40px;display:grid;gap:22px}
  .kart{background:#fff;border-radius:14px;box-shadow:0 2px 10px #0001;padding:16px}
  .kart h2{margin:0 0 10px;font-size:18px} .kart h2 span{font-weight:400;color:#5a6670;font-size:15px}
  h3.ara{margin:14px 0 -8px;font-size:20px}
  svg{width:100%;height:auto;display:block;border-radius:10px}
  .iki{display:grid;grid-template-columns:1fr 1fr;gap:22px}
  table{border-collapse:collapse;font-size:14px;width:100%} td,th{padding:4px 8px;border-bottom:1px solid #eee;text-align:left;vertical-align:top} th{color:#5a6670;font-weight:600}
  td i{display:inline-block;width:12px;height:12px;border-radius:3px;margin-right:8px;vertical-align:-1px;border:1px solid #0003}
  tr.toplam td{font-weight:700;border-top:2px solid #ccc}
  ul{margin:6px 0;padding-left:20px;font-size:14px;line-height:1.6}
  .not{font-size:14px;line-height:1.6;margin:10px 2px 4px}
  .lejant div{margin:4px 0;font-size:13px;line-height:2}
  .l{display:inline-block;margin-right:16px;white-space:nowrap} .l i{display:inline-block;width:14px;height:14px;border-radius:3px;margin-right:6px;vertical-align:-2px;border:1px solid #0003}
  .l b.n{display:inline-block;width:18px;height:18px;border-radius:50%;color:#fff;text-align:center;line-height:18px;font-size:11px;margin-right:6px}
  .kart>svg{cursor:zoom-in} details{font-size:13px;line-height:1.6;margin:6px 2px} summary{cursor:pointer;font-weight:600}
  #buyuk{position:fixed;inset:0;background:#1f2a30;display:none;z-index:9} #buyuk svg{width:100%;height:100%;border-radius:0;cursor:grab;touch-action:none}
  #buyuk p{position:absolute;left:16px;bottom:8px;margin:0;color:#fff;background:#0008;padding:4px 10px;border-radius:8px;font-size:13px}
  @media (max-width:1100px){.iki{grid-template-columns:1fr}}
</style></head><body>${gizliTanimlar}
<header><h1>Storky · Dünya ve yerleşim planı</h1><div class="alt">Ölçekli · kuzey yukarıda · bütün sayılar metre · Oturum 27: bütün modellerin yeri ve yönü · bir çizime tıklayınca büyür, tekerlekle yakınlaşır, sürükleyince kayar</div></header>
<main>
<div class="kart"><h2>Bütün dünya · 10 × 6 km · ${termikSay} termik</h2>${genelCiz()}</div>
${lejant()}
${adaBolumu(fbA)}
${adaBolumu(vmA)}
<h3 class="ara">Keşif adaları</h3>
<div class="iki">${Y.adalar.filter(a => !a.ana).map(kesifKarti).join("")}</div>
<h3 class="ara">Konma adacıkları</h3>
<div class="iki">${karalar.filter(k => k.tur === "adacik").map(adacikKarti).join("")}</div>
<div class="iki">
<div class="kart not"><h2>Kontrol: konma aralığı (en fazla ~650 m)</h2>
<b>Ana rota (kıyıdan kıyıya):</b><ul>${rotaSatir}</ul>
<b>Keşif adalarına en yakın konma yeri:</b><ul>${kesifSatir}</ul>
${uzak.length ? `<b>650 m'den uzak kalan parça:</b><ul>${uzak.map(u => `<li>${u.ad} (en yakını ${u.komsu}, ${Math.round(u.d)} m)</li>`).join("")}</ul>` : "<b>Her kara parçasının 650 m içinde bir komşusu var. ✓</b>"}
</div>
<div class="kart not"><h2>Hedeflerle karşılaştırma ve notlar</h2><ul>
<li><b>Featherby:</b> ${fbA.evler.length} kuş evi (hedef ~490).</li>
<li><b>Villamar:</b> ${vmA.evler.length} bina (hedef ~375): ${evOzeti(vmA)}.</li>
<li><b>M8 parkuru</b> ayrı sahnede olacağı için adada çizilmedi.</li>
<li><b>Termikler:</b> ana ada 120 m / ⌀60, keşif adası 90 m / ⌀45, büyük kayalık 60 m / ⌀30.</li>
<li><b>Deniz:</b> Stone 3'te yengeç; M9 avcı tekneleri adacıklar arasında.</li>
<li><b>Her modelin yeri, yönü ve ölçeği:</b> <code>Kaynak/Dunya/Yerlestirme.json</code>. Okuma kuralları: <code>docs/YERLESTIRME.md</code>.</li>
</ul></div>
</div>
</main><div id="buyuk"><p>Tekerlek: yakınlaş · sürükle: kaydır · Esc: kapat</p></div>
<script>
const B = document.getElementById("buyuk"); let c = null, v = null, bas = null;
const kur = () => c.setAttribute("viewBox", v.join(" ")), olc = () => Math.max(v[2] / c.clientWidth, v[3] / c.clientHeight);
document.querySelectorAll(".kart>svg").forEach(s => s.addEventListener("click", () => { c = s.cloneNode(true); v = s.getAttribute("viewBox").split(" ").map(Number); B.prepend(c); B.style.display = "block"; document.body.style.overflow = "hidden"; }));
const kapat = () => { if (c) c.remove(); c = null; B.style.display = "none"; document.body.style.overflow = ""; };
addEventListener("keydown", e => { if (e.key === "Escape") kapat(); });
B.addEventListener("wheel", e => { e.preventDefault(); const k = e.deltaY > 0 ? 1.25 : 0.8, o = olc(), x = v[0] + v[2] / 2 + (e.clientX - c.clientWidth / 2) * o, y = v[1] + v[3] / 2 + (e.clientY - c.clientHeight / 2) * o; v = [x - (x - v[0]) * k, y - (y - v[1]) * k, v[2] * k, v[3] * k]; kur(); }, { passive: false });
B.addEventListener("pointerdown", e => { bas = [e.clientX, e.clientY, v[0], v[1]]; });
addEventListener("pointermove", e => { if (!bas || !c) return; const o = olc(); v[0] = bas[2] - (e.clientX - bas[0]) * o; v[1] = bas[3] - (e.clientY - bas[1]) * o; kur(); });
addEventListener("pointerup", () => { bas = null; });
</script></body></html>`;

fs.writeFileSync(path.join(sayfaKlasoru, "DunyaPlani.html"), html);
// repodaki kopya (docs/DunyaPlani)
const repoKlasoru = path.resolve(klasor, "../../docs/DunyaPlani");
fs.mkdirSync(repoKlasoru, { recursive: true });
fs.writeFileSync(path.join(repoKlasoru, "DunyaPlani.html"), html);
fs.writeFileSync(path.join(repoKlasoru, "ModelSayim.md"), modelSayimi([...Y.adalar.map(a => [a.ad, a.dekor.gruplar]), ["Deniz", Y.denizGruplar]]));
console.log("Rota:", rota.map(r => `${Math.round(r.d)}`).join(" "), "| 650 üstü:", uzak.map(u => u.ad).join(",") || "yok");
for (const a of Y.adalar) {
  console.log(`${a.ad}: ev ${a.evler.length}, yapı ${a.yapilar.length}, ağaç ${a.agaclar.length}, köprü ${a.kopruler.length}`);
  if (a.ana) console.log("  " + a.ana.harita.bolgeler.map(b => `${b.ad} ${a.bolgeEv[b.ad] || 0}`).join(" | "));
}
