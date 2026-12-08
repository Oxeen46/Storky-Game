// Storky dünya planı üretici.
// Girdi: DunyaPlani.json. Çıktı: DunyaPlani_Kiyi.json (Blender'ın okuyacağı kıyı ve bölge verisi) ve DunyaPlani.html (Safa'nın bakacağı plan).
// Çalıştırma: node PlanCiz.mjs (repo: Kaynak/Dunya). Plan sayfası Others/Storky-Others/Konseptler/DunyaPlani altına yazılır.

import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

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

// ---------- Ev taslağı ----------

function evleriYerlestir(kara, harita) {
  const ada = kara.ada;
  const [ew, ed] = plan.evOlcusu[ada.ad];
  const yolGen = ada.ad === "Villamar" ? 9 : 6;
  const yollar = ada.yollar.map(y => y.noktalar.map(p => [ada.merkez[0] + p[0], ada.merkez[1] + p[1]]));
  const nehir = ada.nehir.map(p => [ada.merkez[0] + p[0], ada.merkez[1] + p[1]]);
  const evler = [];
  harita.bolgeler.forEach((b, bi) => {
    b.ev = 0;
    if (!b.yogunluk) return;
    const s = 100 / Math.sqrt(b.yogunluk);
    const a = ((b.aci || 0) * Math.PI) / 180, ca = Math.cos(a), sa = Math.sin(a);
    const rnd = tohumluRastgele(bi * 131 + ada.tohum * 7 + 3);
    const yari = 1000;
    for (let v = -yari; v <= yari; v += s) for (let u = -yari; u <= yari; u += s) {
      const ju = (rnd() - 0.5) * s * 0.35, jv = (rnd() - 0.5) * s * 0.35;
      const lu = u + ju, lv = v + jv;
      const p = [b.dunyaTohum[0] + lu * ca - lv * sa, b.dunyaTohum[1] + lu * sa + lv * ca];
      if (harita.bolgeAt(p) !== bi) continue;
      // kıyıya çok yakın olmasın
      let kiyiYakin = false;
      for (const d of [[12, 0], [-12, 0], [0, 12], [0, -12]]) if (harita.bolgeAt([p[0] + d[0], p[1] + d[1]]) === -1) kiyiYakin = true;
      if (kiyiYakin) continue;
      if (cizgiyeUzaklik(p, nehir) < 22) continue;
      if (yollar.some(y => cizgiyeUzaklik(p, y) < yolGen / 2 + Math.max(ew, ed) * 0.7)) continue;
      evler.push({ p, a: b.aci || 0, w: ew, d: ed });
      b.ev++;
    }
  });
  return { evler, yollar, nehir, yolGen };
}

// ---------- Hesaplar ----------

const anaAdalar = karalar.filter(k => k.tur === "ana").map(k => {
  const harita = bolgeHaritasi(k);
  const evBilgi = evleriYerlestir(k, harita);
  const karaHa = harita.bolgeler.reduce((t, b) => t + b.alanHa, 0);
  const yerlesimHa = harita.bolgeler.filter(b => yerlesimTipleri.has(b.tip)).reduce((t, b) => t + b.alanHa, 0);
  return { kara: k, harita, ...evBilgi, karaHa, yerlesimHa };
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
  adacik: "#a39a8c", kesif: "#c2b37c", nehir: "#4fa7d6", termik: "#ff8c3a", yazi: "#1f2a30",
  ev: "#4b2e22", yol: "#fff3d6", yolKenar: "#b49a6a"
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

function bolgeKatmani(a, yakin) {
  const h = a.harita, renkler = bolgeRengi(h.bolgeler);
  let s = "";
  // satır satır birleşik dikdörtgenler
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
  gruplar.forEach((g, r) => {
    const b = h.bolgeler[r];
    const desen = b.tip === "simge" ? ` style="filter:none"` : "";
    s += `<path d="${g.join("")}" fill="${renkler[r]}" fill-opacity="${b.tip === "doga" ? 0.55 : 0.8}" shape-rendering="crispEdges"${desen}/>`;
  });
  // sınır çizgileri
  let d = "";
  for (let j = 0; j < h.nz; j++) for (let i = 0; i < h.nx; i++) {
    const r = h.izgara[j * h.nx + i];
    if (r < 0) continue;
    const x = h.x0 + i * HUCRE, z = h.z0 + j * HUCRE;
    if (i + 1 < h.nx) { const r2 = h.izgara[j * h.nx + i + 1]; if (r2 >= 0 && r2 !== r) d += `M${x + HUCRE},${-z}v${-HUCRE}`; }
    if (j + 1 < h.nz) { const r2 = h.izgara[(j + 1) * h.nx + i]; if (r2 >= 0 && r2 !== r) d += `M${x},${-(z + HUCRE)}h${HUCRE}`; }
  }
  s += `<path d="${d}" fill="none" stroke="#3b2a20" stroke-width="${yakin ? 3.2 : 9}" stroke-linecap="square" stroke-opacity="0.85"/>`;
  return s;
}

function adaAyrintisi(a, yakin) {
  const ada = a.kara.ada;
  let s = "";
  for (const b of ada.kumsal || []) { const p = arcNoktalari(ada, a.kara.kiyi, b.aci, b.genislik); if (p.length) s += `<polyline points="${poly(p)}" fill="none" stroke="${renk.kum}" stroke-width="40" stroke-linecap="round" stroke-linejoin="round"/>`; }
  s += `<polygon points="${poly(a.kara.kiyi)}" fill="${ada.ad === "Villamar" ? renk.karaVillamar : renk.kara}"/>`;
  s += bolgeKatmani(a, yakin);
  for (const u of ada.ucurum || []) { const p = arcNoktalari(ada, a.kara.kiyi, u.aci, u.genislik); if (p.length) s += `<polyline points="${poly(p)}" fill="none" stroke="${renk.ucurum}" stroke-width="${yakin ? 16 : 30}" stroke-linecap="round" stroke-linejoin="round"/>`; }
  s += `<polygon points="${poly(a.kara.kiyi)}" fill="none" stroke="#4d5a3a" stroke-width="${yakin ? 3 : 6}"/>`;
  s += `<polyline points="${poly(a.nehir)}" fill="none" stroke="${renk.nehir}" stroke-width="${yakin ? 18 : 26}" stroke-linecap="round" stroke-linejoin="round"/>`;
  // yollar
  for (const y of a.yollar) s += `<polyline points="${poly(y)}" fill="none" stroke="${renk.yolKenar}" stroke-width="${a.yolGen + (yakin ? 3 : 8)}" stroke-linecap="round" stroke-linejoin="round"/>`;
  for (const y of a.yollar) s += `<polyline points="${poly(y)}" fill="none" stroke="${renk.yol}" stroke-width="${yakin ? a.yolGen : a.yolGen + 4}" stroke-linecap="round" stroke-linejoin="round"/>`;
  // evler
  if (yakin) {
    let d = "";
    for (const e of a.evler) {
      const rad = (e.a * Math.PI) / 180, c = Math.cos(rad), sn = Math.sin(rad);
      const k = [[-e.w / 2, -e.d / 2], [e.w / 2, -e.d / 2], [e.w / 2, e.d / 2], [-e.w / 2, e.d / 2]].map(([u, v]) => [e.p[0] + u * c - v * sn, e.p[1] + u * sn + v * c]);
      d += `M${k.map(q => `${q[0].toFixed(1)},${(-q[1]).toFixed(1)}`).join("L")}Z`;
    }
    s += `<path d="${d}" fill="${renk.ev}"/>`;
  }
  // tepeler
  for (const t of ada.tepeler) {
    const cx = ada.merkez[0] + t.konum[0], cz = ada.merkez[1] + t.konum[1], f = yakin ? 0.6 : 1;
    s += `<path d="M${cx - 26 * f},${-cz + 18 * f} L${cx},${-cz - 26 * f} L${cx + 26 * f},${-cz + 18 * f} Z" fill="#3e4f2a" stroke="#fff" stroke-width="${3 * f}"/>`;
    s += `<text x="${cx + 32 * f}" y="${-cz + 12 * f}" font-size="${(yakin ? 26 : 50)}" fill="#2a3618" font-weight="700" paint-order="stroke" stroke="#ffffff" stroke-width="${yakin ? 5 : 9}">${t.yukseklik} m</text>`;
  }
  s += termikCiz(ada.merkez[0] + ada.termik.konum[0], ada.merkez[1] + ada.termik.konum[1], ada.termik.yukseklik, yakin ? 0.6 : 1, yakin);
  // bölge etiketleri
  for (const b of a.harita.bolgeler) {
    if (yakin) {
      const fs1 = 30, fs2 = 20;
      const alt = `${b.tr} · ${b.alanHa.toFixed(1)} ha${b.yogunluk ? ` · ${b.ev} ev` : ""}`;
      s += `<text x="${b.merkez[0]}" y="${-b.merkez[1]}" font-size="${fs1}" text-anchor="middle" fill="${renk.yazi}" font-weight="800" paint-order="stroke" stroke="#ffffff" stroke-width="6">${b.ad}</text>`;
      s += `<text x="${b.merkez[0]}" y="${-b.merkez[1] + fs1}" font-size="${fs2}" text-anchor="middle" fill="${renk.yazi}" paint-order="stroke" stroke="#ffffff" stroke-width="5">${alt}</text>`;
    } else if (b.alanHa > 4) {
      s += `<text x="${b.merkez[0]}" y="${-b.merkez[1]}" font-size="40" text-anchor="middle" fill="${renk.yazi}" font-weight="700" paint-order="stroke" stroke="#ffffff" stroke-width="8">${b.ad}</text>`;
    }
  }
  return s;
}

function termikCiz(x, z, h, f, yakin) {
  const r = 34 * f;
  return `<g><circle cx="${x}" cy="${-z}" r="${r}" fill="${renk.termik}" stroke="#ffffff" stroke-width="${6 * f}"/>` +
    `<path d="M${x - r * 0.45},${-z + r * 0.35} q${r * 0.45},${-r * 0.9} ${r * 0.9},${-r * 0.7}" fill="none" stroke="#ffffff" stroke-width="${6 * f}" stroke-linecap="round"/>` +
    `<text x="${x + r * 1.3}" y="${-z + r * 0.4}" font-size="${yakin ? 24 : 50 * f}" fill="#fff4e8" font-weight="700" paint-order="stroke" stroke="#7a3d10" stroke-width="${yakin ? 5 : 8 * f}">termik ${h} m</text></g>`;
}

function svgCiz(gorus, yakin) {
  const [x0, z0, x1, z1] = gorus;
  let s = `<svg viewBox="${x0} ${-z1} ${x1 - x0} ${z1 - z0}" xmlns="http://www.w3.org/2000/svg" font-family="Segoe UI, sans-serif">`;
  s += `<defs><radialGradient id="deniz${yakin ? 1 : 0}" cx="50%" cy="50%" r="70%"><stop offset="0" stop-color="${renk.denizSig}"/><stop offset="1" stop-color="${renk.denizDerin}"/></radialGradient>
    <pattern id="sisDesen" width="120" height="120" patternUnits="userSpaceOnUse" patternTransform="rotate(45)"><rect width="120" height="120" fill="#ffffff" fill-opacity="0.35"/><line x1="0" y1="0" x2="0" y2="120" stroke="#ffffff" stroke-width="30" stroke-opacity="0.5"/></pattern></defs>`;
  s += `<rect x="${x0}" y="${-z1}" width="${x1 - x0}" height="${z1 - z0}" fill="url(#deniz${yakin ? 1 : 0})"/>`;
  const adim = yakin ? 100 : 500;
  for (let x = Math.ceil(x0 / adim) * adim; x <= x1; x += adim) { const k = x % (yakin ? 500 : 1000) === 0; s += `<line x1="${x}" y1="${-z1}" x2="${x}" y2="${-z0}" stroke="#ffffff" stroke-opacity="${k ? 0.25 : 0.1}" stroke-width="${yakin ? (k ? 2.5 : 1.2) : (k ? 6 : 3)}"/>`; }
  for (let z = Math.ceil(z0 / adim) * adim; z <= z1; z += adim) { const k = z % (yakin ? 500 : 1000) === 0; s += `<line x1="${x0}" y1="${-z}" x2="${x1}" y2="${-z}" stroke="#ffffff" stroke-opacity="${k ? 0.25 : 0.1}" stroke-width="${yakin ? (k ? 2.5 : 1.2) : (k ? 6 : 3)}"/>`; }
  if (!yakin) {
    s += `<path fill-rule="evenodd" fill="url(#sisDesen)" d="M${x0 - 10},${-z1 - 10} H${x1 + 10} V${-z0 + 10} H${x0 - 10} Z M${sis[0]},${-sis[3]} H${sis[2]} V${-sis[1]} H${sis[0]} Z"/>`;
    s += `<rect x="${sis[0]}" y="${-sis[3]}" width="${sis[2] - sis[0]}" height="${sis[3] - sis[1]}" fill="none" stroke="#ffffff" stroke-dasharray="60 40" stroke-width="10" rx="300"/>`;
    s += `<text x="${sis[0] + 80}" y="${-sis[3] - 60}" font-size="110" fill="#ffffff" font-weight="600">Sis sınırı (karadan ~1 km) · leylek nazikçe geri döner</text>`;
  }
  for (const k of karalar) { const g = k.tur === "ana" ? 220 : k.tur.startsWith("kaya") ? 40 : 90; s += `<polygon points="${poly(k.kiyi)}" fill="${renk.sig2}" stroke="${renk.sig2}" stroke-width="${g}" stroke-linejoin="round" opacity="0.55"/>`; }
  for (const k of karalar) { const g = k.tur === "ana" ? 60 : k.tur.startsWith("kaya") ? 14 : 30; s += `<polygon points="${poly(k.kiyi)}" fill="#ffffff" stroke="#e9fbf7" stroke-width="${g}" stroke-linejoin="round" opacity="0.6"/>`; }
  for (const k of karalar.filter(k => k.tur !== "ana")) {
    const dolgu = k.tur === "adacik" ? renk.adacik : k.tur === "kesif" ? renk.kesif : renk.kaya;
    s += `<polygon points="${poly(k.kiyi)}" fill="${dolgu}" stroke="#5d6b4a" stroke-width="4"/>`;
  }
  for (const a of anaAdalar) s += adaAyrintisi(a, yakin);
  if (!yakin) {
    for (const a of anaAdalar) { const kutu = sinirKutusu(a.kara.kiyi); s += `<text x="${a.kara.ada.merkez[0]}" y="${-kutu[3] - 90}" font-size="120" text-anchor="middle" fill="#ffffff" font-weight="800" paint-order="stroke" stroke="${renk.denizDerin}" stroke-width="18">${a.kara.ad} · ${a.kara.tr}</text>`; }
    for (const k of karalar.filter(k => k.tur === "adacik" || k.tur === "kesif")) {
      const kutu = sinirKutusu(k.kiyi), fs1 = k.tur === "kesif" ? 70 : 55;
      s += `<text x="${k.ada.merkez[0]}" y="${-kutu[3] - 30}" font-size="${fs1}" text-anchor="middle" fill="#ffffff" font-weight="700" paint-order="stroke" stroke="${renk.denizDerin}" stroke-width="${fs1 * 0.2}">${k.ad}</text>`;
      const alt = k.tur === "kesif" ? `${k.ada.tr} · ${k.ada.simge} · ~${k.ada.yukseklik} m` : `${k.ada.tr} · ~${k.ada.yukseklik} m`;
      s += `<text x="${k.ada.merkez[0]}" y="${-kutu[1] + fs1 * 0.9}" font-size="${fs1 * 0.7}" text-anchor="middle" fill="#ffffff" paint-order="stroke" stroke="${renk.denizDerin}" stroke-width="${fs1 * 0.15}">${alt}</text>`;
      if (k.tur === "kesif") s += termikCiz(k.ada.merkez[0] + 25, k.ada.merkez[1] - 20, 50, 0.7, false);
    }
    for (const k of plan.kayaliklar.filter(k => k.tur === "buyuk")) s += termikCiz(k.konum[0], k.konum[1], k.termik, 0.8, false);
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
  } else {
    const bx = x0 + 60, bz = z0 + 60;
    s += `<rect x="${bx}" y="${-bz - 14}" width="200" height="14" fill="#ffffff"/><rect x="${bx}" y="${-bz - 14}" width="100" height="14" fill="${renk.yazi}"/>`;
    s += `<text x="${bx}" y="${-bz - 24}" font-size="26" fill="#ffffff" font-weight="700">0</text><text x="${bx + 200}" y="${-bz - 24}" font-size="26" fill="#ffffff" font-weight="700" text-anchor="middle">200 m</text>`;
  }
  return s + `</svg>`;
}

// ---------- Sayfa ----------

const W = plan.dunya.genislik, H = plan.dunya.derinlik;
const genel = svgCiz([-W / 2, -H / 2, W / 2, H / 2], false);
const yakinSvg = a => { const k = sinirKutusu(a.kara.kiyi); return svgCiz([k[0] - 90, k[1] - 90, k[2] + 90, k[3] + 90], true); };

const tipAd = { yerlesim: "Yerleşim", simge: "Simge yapı", meydan: "Meydan", liman: "Liman", sazlik: "Sazlık", zeytinlik: "Zeytinlik", doga: "Doğa" };
function bolgeTablosu(a) {
  const renkler = bolgeRengi(a.harita.bolgeler);
  const satirlar = a.harita.bolgeler.map((b, i) => `<tr><td><i style="background:${renkler[i]}"></i>${b.ad}</td><td>${b.tr}</td><td>${tipAd[b.tip]}</td><td>${b.alanHa.toFixed(1)} ha</td><td>${b.yogunluk ? b.yogunluk + " ev/ha" : "—"}</td><td>${b.yogunluk ? b.ev : "—"}</td></tr>`).join("");
  const toplamEv = a.harita.bolgeler.reduce((t, b) => t + (b.ev || 0), 0);
  return `<table><tr><th>Bölge</th><th></th><th>Tür</th><th>Alan</th><th>Yoğunluk</th><th>Ev</th></tr>${satirlar}
  <tr class="toplam"><td>Toplam</td><td></td><td></td><td>${a.karaHa.toFixed(0)} ha</td><td>yerleşik %${Math.round((a.yerlesimHa / a.karaHa) * 100)}</td><td>${toplamEv}</td></tr></table>`;
}

const fbA = anaAdalar[0], vmA = anaAdalar[1];
const evSay = a => a.harita.bolgeler.reduce((t, b) => t + (b.ev || 0), 0);
const rotaSatir = rota.map(r => `<li>${r.a} → ${r.b}: <b>${Math.round(r.d)} m</b>${r.d > 650 ? " ⚠️" : ""}</li>`).join("");
const kesifSatir = kesifBag.map(r => `<li>${r.a} ← ${r.b}: <b>${Math.round(r.d)} m</b>${r.d > 650 ? " ⚠️" : ""}</li>`).join("");
const uzak = komsu.filter(k => k.d > 650);

const html = `<!doctype html><html lang="tr"><head><meta charset="utf-8"><title>Storky · Dünya planı</title>
<style>
  body{margin:0;background:#f5f1e8;color:#1f2a30;font-family:"Segoe UI",sans-serif}
  header{padding:22px 32px 6px} h1{margin:0;font-size:26px} .alt{color:#5a6670;margin-top:4px}
  main{padding:10px 32px 40px;display:grid;gap:22px}
  .kart{background:#fff;border-radius:14px;box-shadow:0 2px 10px #0001;padding:16px}
  .kart h2{margin:0 0 10px;font-size:18px}
  svg{width:100%;height:auto;display:block;border-radius:10px}
  .iki{display:grid;grid-template-columns:1fr 1fr;gap:22px}
  table{border-collapse:collapse;font-size:14px;width:100%} td,th{padding:4px 8px;border-bottom:1px solid #eee;text-align:left} th{color:#5a6670;font-weight:600}
  td i{display:inline-block;width:12px;height:12px;border-radius:3px;margin-right:8px;vertical-align:-1px;border:1px solid #0003}
  tr.toplam td{font-weight:700;border-top:2px solid #ccc}
  ul{margin:6px 0;padding-left:20px;font-size:14px;line-height:1.6}
  .not{font-size:14px;line-height:1.6}
  @media (max-width:1100px){.iki{grid-template-columns:1fr}}
</style></head><body>
<header><h1>Storky · Dünya planı (taslak 2)</h1><div class="alt">Ölçekli · kuzey yukarıda · bütün sayılar metre · bölgeler adayı paylaşan alanlar, kalın çizgiler bölge sınırı</div></header>
<main>
<div class="kart"><h2>Bütün dünya · 10 × 6 km</h2>${genel}</div>
<div class="kart"><h2>Featherby Isle · Kuş Adası · yerleşim taslağı</h2>${yakinSvg(fbA)}
<p class="not">Kahverengi küçük kareler ev parseli (kuş evi ~6,5 × 5,5 m). Krem çizgiler ana yollar. Ara sokaklar ev dizerken eklenecek. Izgara 100 m.</p>${bolgeTablosu(fbA)}</div>
<div class="kart"><h2>Villamar · İnsan Adası · yerleşim taslağı</h2>${yakinSvg(vmA)}
<p class="not">Kahverengi küçük kareler ev parseli (insan evi ~11 × 9 m). Krem çizgiler ana caddeler; Market Street limandan meydana çıkar. Izgara 100 m.</p>${bolgeTablosu(vmA)}</div>
<div class="iki">
<div class="kart not"><h2>Kontrol: konma aralığı (en fazla ~650 m)</h2>
<b>Ana rota (kıyıdan kıyıya):</b><ul>${rotaSatir}</ul>
<b>Keşif adalarına en yakın konma yeri:</b><ul>${kesifSatir}</ul>
${uzak.length ? `<b>650 m'den uzak kalan parça:</b><ul>${uzak.map(u => `<li>${u.ad} (en yakını ${u.komsu}, ${Math.round(u.d)} m)</li>`).join("")}</ul>` : "<b>Her kara parçasının 650 m içinde bir komşusu var. ✓</b>"}
</div>
<div class="kart not"><h2>Hedeflerle karşılaştırma</h2><ul>
<li><b>Featherby:</b> ${evSay(fbA)} ev (hedef ~250–300), yerleşik alan %${Math.round((fbA.yerlesimHa / fbA.karaHa) * 100)} (hedef ~%60).</li>
<li><b>Villamar:</b> ${evSay(vmA)} ev (hedef ~250–300), yerleşik alan %${Math.round((vmA.yerlesimHa / vmA.karaHa) * 100)} (hedef ~%70).</li>
<li>Ev sayıları taslaktır; ev dizerken her ev elle veya araçla yeniden yerleşir. Taslak, bölgelerin büyüklüğünü ve yoğunluğunu göstermek için.</li>
</ul></div>
</div>
</main></body></html>`;

fs.writeFileSync(path.join(sayfaKlasoru, "DunyaPlani.html"), html);
console.log("Rota:", rota.map(r => `${Math.round(r.d)}`).join(" "), "| 650 üstü:", uzak.map(u => u.ad).join(",") || "yok");
for (const a of anaAdalar) {
  console.log(`${a.kara.ad}: kara ${a.karaHa.toFixed(0)} ha, yerleşik %${Math.round((a.yerlesimHa / a.karaHa) * 100)}, ev ${evSay(a)}`);
  console.log("  " + a.harita.bolgeler.map(b => `${b.ad} ${b.alanHa.toFixed(1)}ha/${b.ev ?? "-"}`).join(" | "));
}
