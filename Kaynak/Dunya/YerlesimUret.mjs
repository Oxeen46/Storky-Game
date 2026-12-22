// Storky yerleşim üretici (Oturum 22).
// Girdi: Yerlesim.json (elle yazılan tasarım) + PlanCiz.mjs'in kıyı ve bölge verisi.
// Yaptığı: yolları yumuşatır, evleri sokak cephelerine dizer (yola bakar), ağaçları alanlara serper,
// köprüleri bulur; Yerlesim_Uretilen.json'u (Unity yerleştirmesi için) yazar ve plan sayfası için SVG katmanları üretir.

import fs from "node:fs";
import path from "node:path";
import { parseller } from "./parsel.mjs";
import { dekorKur } from "./DekorUret.mjs";
import { denizKur } from "./DenizUret.mjs";
import { yukseklikOku } from "./Koyucu.mjs";
import { katalog, kapiYeri, renkSurumleri, AGAC_MODEL, tacYaricap } from "./evBilgi.mjs";

// ---------- Yardımcılar ----------

function tohumluRastgele(tohum) {
  let s = (tohum * 9301 + 49297) % 2147483647;
  if (s <= 0) s += 2147483646;
  return () => { s = (s * 16807) % 2147483647; return (s - 1) / 2147483646; };
}

const metinTohum = t => { let h = 7; for (const c of t) h = (h * 31 + c.charCodeAt(0)) % 100000; return h + 1; };

function icindeMi(p, pts) {
  let ic = false;
  for (let i = 0, j = pts.length - 1; i < pts.length; j = i++) {
    const [xi, zi] = pts[i], [xj, zj] = pts[j];
    if ((zi > p[1]) !== (zj > p[1]) && p[0] < ((xj - xi) * (p[1] - zi)) / (zj - zi) + xi) ic = !ic;
  }
  return ic;
}

function sinirKutusu(pts) {
  let x0 = Infinity, z0 = Infinity, x1 = -Infinity, z1 = -Infinity;
  for (const [x, z] of pts) { if (x < x0) x0 = x; if (z < z0) z0 = z; if (x > x1) x1 = x; if (z > z1) z1 = z; }
  return [x0, z0, x1, z1];
}

function parcaUzaklik(p, a, b) {
  const dx = b[0] - a[0], dz = b[1] - a[1];
  const l = dx * dx + dz * dz;
  const t = l ? Math.max(0, Math.min(1, ((p[0] - a[0]) * dx + (p[1] - a[1]) * dz) / l)) : 0;
  return Math.hypot(p[0] - a[0] - t * dx, p[1] - a[1] - t * dz);
}

function cizgiUzaklik(p, c) { let en = Infinity; for (let i = 0; i < c.length - 1; i++) en = Math.min(en, parcaUzaklik(p, c[i], c[i + 1])); return en; }

// Catmull-Rom ile yumuşatma (~3 m aralık)
function yumusat(pts) {
  if (pts.length < 3) return pts.map(p => [...p]);
  const out = [];
  for (let i = 0; i < pts.length - 1; i++) {
    const p0 = pts[Math.max(0, i - 1)], p1 = pts[i], p2 = pts[i + 1], p3 = pts[Math.min(pts.length - 1, i + 2)];
    const n = Math.max(2, Math.ceil(Math.hypot(p2[0] - p1[0], p2[1] - p1[1]) / 3));
    for (let k = 0; k < n; k++) {
      const t = k / n, t2 = t * t, t3 = t2 * t;
      const f = (a, b, c, d) => 0.5 * (2 * b + (-a + c) * t + (2 * a - 5 * b + 4 * c - d) * t2 + (-a + 3 * b - 3 * c + d) * t3);
      out.push([f(p0[0], p1[0], p2[0], p3[0]), f(p0[1], p1[1], p2[1], p3[1])]);
    }
  }
  out.push([...pts[pts.length - 1]]);
  return out;
}

// Kapalı çokgen için yumuşatma
function yumusatKapali(pts) {
  const n = pts.length, out = [];
  for (let i = 0; i < n; i++) {
    const p0 = pts[(i - 1 + n) % n], p1 = pts[i], p2 = pts[(i + 1) % n], p3 = pts[(i + 2) % n];
    const adim = Math.max(2, Math.ceil(Math.hypot(p2[0] - p1[0], p2[1] - p1[1]) / 4));
    for (let k = 0; k < adim; k++) {
      const t = k / adim, t2 = t * t, t3 = t2 * t;
      const f = (a, b, c, d) => 0.5 * (2 * b + (-a + c) * t + (2 * a - 5 * b + 4 * c - d) * t2 + (-a + 3 * b - 3 * c + d) * t3);
      out.push([f(p0[0], p1[0], p2[0], p3[0]), f(p0[1], p1[1], p2[1], p3[1])]);
    }
  }
  return out;
}

// Yay uzunluğuna göre konum ve yön
function yolOlcer(pts) {
  const L = [0];
  for (let i = 1; i < pts.length; i++) L.push(L[i - 1] + Math.hypot(pts[i][0] - pts[i - 1][0], pts[i][1] - pts[i - 1][1]));
  const toplam = L[L.length - 1];
  const at = s => {
    let i = 1; while (i < L.length - 1 && L[i] < s) i++;
    const a = pts[i - 1], b = pts[i], l = L[i] - L[i - 1] || 1, t = Math.max(0, Math.min(1, (s - L[i - 1]) / l));
    const tx = (b[0] - a[0]) / l, tz = (b[1] - a[1]) / l;
    return { p: [a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t], t: [tx, tz] };
  };
  return { toplam, at };
}

// Dönük dikdörtgen: merkez, genişlik (yön ekseni), derinlik, yön birim vektörü
function dikdortgen(m, w, d, u) {
  const v = [-u[1], u[0]];
  const k = [[-w / 2, -d / 2], [w / 2, -d / 2], [w / 2, d / 2], [-w / 2, d / 2]];
  return k.map(([a, b]) => [m[0] + u[0] * a + v[0] * b, m[1] + u[1] * a + v[1] * b]);
}

function cakisir(A, B, pay) {
  // SAT; pay kadar şişirilmiş kabul edilir
  for (const P of [A, B]) for (let i = 0; i < 4; i++) {
    const a = P[i], b = P[(i + 1) % 4];
    const n = [-(b[1] - a[1]), b[0] - a[0]], l = Math.hypot(n[0], n[1]); n[0] /= l; n[1] /= l;
    let amin = Infinity, amax = -Infinity, bmin = Infinity, bmax = -Infinity;
    for (const q of A) { const t = q[0] * n[0] + q[1] * n[1]; amin = Math.min(amin, t); amax = Math.max(amax, t); }
    for (const q of B) { const t = q[0] * n[0] + q[1] * n[1]; bmin = Math.min(bmin, t); bmax = Math.max(bmax, t); }
    if (amax + pay <= bmin || bmax + pay <= amin) return false;
  }
  return true;
}

// Basit ızgara dizini
class Izgara {
  constructor(h) { this.h = h; this.m = new Map(); }
  anahtar(i, j) { return i * 100003 + j; }
  ekle(kutu, nesne) {
    const h = this.h;
    for (let i = Math.floor(kutu[0] / h); i <= Math.floor(kutu[2] / h); i++)
      for (let j = Math.floor(kutu[1] / h); j <= Math.floor(kutu[3] / h); j++) {
        const k = this.anahtar(i, j); if (!this.m.has(k)) this.m.set(k, []); this.m.get(k).push(nesne);
      }
  }
  sorgu(kutu) {
    const h = this.h, out = new Set();
    for (let i = Math.floor(kutu[0] / h); i <= Math.floor(kutu[2] / h); i++)
      for (let j = Math.floor(kutu[1] / h); j <= Math.floor(kutu[3] / h); j++) { const l = this.m.get(this.anahtar(i, j)); if (l) for (const o of l) out.add(o); }
    return out;
  }
}

// Çitli alan mı (tarla, hobi bahçesi, ayçiçeği) ve çitinin köşeleri: yumuşatılmamış çokgen, neredeyse düz (<30°) köşeler
// kenara sayılır; her kenarın ortasında bir kapı boşluğu kalır (Safa, Oturum 38). Dönen: kenar başına nokta dizisi.
export const citliMi = a => ["tarla", "bahce"].includes(a.tur) || /Sunflower/.test(a.ad);
function citKenarlari(ham) {
  const n = ham.length, kose = ham.map((p, i) => {
    const a = ham[(i - 1 + n) % n], b = ham[(i + 1) % n], u = [p[0] - a[0], p[1] - a[1]], v = [b[0] - p[0], b[1] - p[1]];
    return (Math.abs(Math.atan2(u[0] * v[1] - u[1] * v[0], u[0] * v[0] + u[1] * v[1])) * 180) / Math.PI >= 30;
  }), bas = Math.max(0, kose.indexOf(true)), out = [];
  for (let i = 0; i < n; i++) { const k = (bas + i) % n; if (kose[k] || !out.length) out.push([ham[k]]); else out[out.length - 1].push(ham[k]); }
  return out.map((L, i) => [...L, out[(i + 1) % out.length][0]]);
}

// ---------- Sabitler ----------

const ENGEL_ALANLAR = new Set(["meydan", "avlu", "rihtim", "park", "orman", "cayir", "cicek", "sazlik", "gol", "kumsal", "zeytinlik", "tarla", "bahce", "meyve", "kanyon", "lagun"]);
const DOGAL_ALANLAR = new Set(["orman", "cayir", "cicek", "sazlik", "gol", "kumsal", "lagun", "park", "zeytinlik"]);
const NEHIR_YARI = 11;
const KIYI_PAYI = 6;
// cadde ağacı: ada -> yol adı -> tür (yoksa varsayılan)
const CADDE_AGAC = { Villamar: { "North Avenue": "selvi", "South Road": "fistik", "Harbor Road": "fistik", "East Road": "yaprak", varsayilan: null }, "Featherby Isle": { varsayilan: "yaprak" } };

// ---------- Kurulum ----------

export function yerlesimKur({ klasor, plan, karalar, anaAdalar }) {
  const tasarim = JSON.parse(fs.readFileSync(path.join(klasor, "Yerlesim.json"), "utf8"));
  const sonuc = [];
  for (const [adAd, d] of Object.entries(tasarim.adalar)) {
    const kara = karalar.find(k => k.ad === adAd);
    const ada = kara.ada;
    const [mx, mz] = ada.merkez;
    const W = p => [p[0] + mx, p[1] + mz];
    const ana = anaAdalar.find(a => a.kara.ad === adAd);
    const genislik = tasarim.yolGenislikleri[adAd] || tasarim.yolGenislikleri.kesif;
    const rnd = tohumluRastgele(metinTohum(adAd));

    // yollar
    const yolKur = y => ({ ...y, gen: genislik[y.sinif], pts: yumusat(y.noktalar.map(W)) });
    const yollar = (d.yollar || []).filter(y => !y.sonradan).map(yolKur);
    const yolIzgara = new Izgara(20);
    const teraslar = (d.teraslar || []).map(t => ({ ...t, m: W(t.konum) }));
    const yolIzgaraKur = () => {
      yolIzgara.m.clear();
      for (const y of yollar) for (let i = 0; i < y.pts.length - 1; i++) {
        const a = y.pts[i], b = y.pts[i + 1];
        yolIzgara.ekle([Math.min(a[0], b[0]), Math.min(a[1], b[1]), Math.max(a[0], b[0]), Math.max(a[1], b[1])], { a, b, yari: y.gen / 2, yol: y });
      }
    };
    yolIzgaraKur();
    const yolaUzaklik = (p, r = 20) => {
      let en = Infinity, enYari = 0;
      for (const s of yolIzgara.sorgu([p[0] - r, p[1] - r, p[0] + r, p[1] + r])) { const dd = parcaUzaklik(p, s.a, s.b) - s.yari; if (dd < en) { en = dd; enYari = s.yari; } }
      return en;
    };

    // nehir
    const nehir = ada.nehir ? ada.nehir.map(W) : null;

    // kıyı
    const kiyi = kara.kiyi;
    const kiyiIzgara = new Izgara(25);
    for (let i = 0; i < kiyi.length; i++) { const a = kiyi[i], b = kiyi[(i + 1) % kiyi.length]; kiyiIzgara.ekle([Math.min(a[0], b[0]), Math.min(a[1], b[1]), Math.max(a[0], b[0]), Math.max(a[1], b[1])], { a, b }); }
    const karadaMi = (p, pay) => {
      if (!icindeMi(p, kiyi)) return false;
      for (const s of kiyiIzgara.sorgu([p[0] - pay, p[1] - pay, p[0] + pay, p[1] + pay])) if (parcaUzaklik(p, s.a, s.b) < pay) return false;
      return true;
    };

    // alanlar
    const alanlar = (d.alanlar || []).map(a => {
      if (a.cizgi) {
        const c = yumusat(a.cizgi.map(W));
        return { ...a, cizgiW: c, kutu: sinirKutusu(c).map((v, i) => v + (i < 2 ? -a.genislik : a.genislik)), icinde: p => cizgiUzaklik(p, c) < a.genislik / 2 };
      }
      const ham = a.noktalar.map(W);
      const pts = DOGAL_ALANLAR.has(a.tur) && !a.duz ? yumusatKapali(ham) : ham;
      return { ...a, pts, cit: citliMi(a) ? citKenarlari(ham) : null, kutu: sinirKutusu(pts), icinde: p => icindeMi(p, pts) };
    });
    const engelAlan = p => alanlar.some(a => ENGEL_ALANLAR.has(a.tur) && !a.alta && p[0] >= a.kutu[0] && p[0] <= a.kutu[2] && p[1] >= a.kutu[1] && p[1] <= a.kutu[3] && a.icinde(p));

    // rıhtımın deniz kenarı: kıyının 5 m açığı, 8 m aralıklı noktalar; gidiş yönünün solu deniz
    const rihtimKenari = [];
    for (const al of alanlar.filter(a => a.tur === "rihtim")) {
      const n = kiyi.length, ic = kiyi.map(p => al.icinde(p)), bas = ic.findIndex((v, i) => v && !ic[(i - 1 + n) % n]); if (bas < 0) continue;
      const L = []; for (let i = 0; i < n && ic[(bas + i) % n]; i++) { const j = (bas + i) % n, a = kiyi[(j - 1 + n) % n], b = kiyi[(j + 1) % n], l = Math.hypot(b[0] - a[0], b[1] - a[1]); L.push([kiyi[j][0] + ((b[1] - a[1]) / l) * 5, kiyi[j][1] - ((b[0] - a[0]) / l) * 5]); }
      L.reverse(); const o = yolOlcer(yumusat(L)), m = Math.max(1, Math.round(o.toplam / 8));
      rihtimKenari.push(Array.from({ length: m + 1 }, (_, i) => o.at((o.toplam * i) / m).p));
    }

    // yapılar
    const yapilar = (d.yapilar || []).map(y => {
      const r = (y.aci * Math.PI) / 180, u = [Math.cos(r), Math.sin(r)], m = W(y.konum);
      return { ...y, m, u, koseler: dikdortgen(m, y.boyut[0], y.boyut[1], u) };
    });
    const doluIzgara = new Izgara(25);
    for (const y of yapilar) if (!["tekne", "samandira", "isaret", "bant"].includes(y.tur)) doluIzgara.ekle(sinirKutusu(y.koseler), y.koseler);

    // duvarlar (sur)
    const duvarlar = (d.duvarlar || []).map(dv => ({ ...dv, pts: dv.noktalar.map(W) }));

    // bölge sorgusu
    const bolgeAt = p => (ana ? ana.harita.bolgeAt(p) : -1);
    const bolgeTip = i => (ana && i >= 0 ? ana.harita.bolgeler[i].tip : null);

    // ---------- Evler ----------
    const evler = [], parselAlan = [];
    for (const y of yollar) if (y.cephe?.duzen === "parsel") {
      const setAd = y.cephe.set || d.evSeti, set = tasarim.evSetleri[setAd], olc = yolOlcer(y.pts), KK = setAd === "V" ? 1 : 0.5;
      for (const yan of y.cephe.yan === "sol" ? [1] : y.cephe.yan === "sag" ? [-1] : [1, -1]) {
        const L = parseller({ yol: y, olc, yan, tipler: set.tipler, rnd, uygun: P => {
          const k = dikdortgen(P.ev, P.w + 2 * KK, P.d + 3 * KK, P.u), kose = [...P.on, ...P.ar, ...k];
          for (const q of kose) { if (!karadaMi(q, KIYI_PAYI)) return false; if (nehir && cizgiUzaklik(q, nehir) < NEHIR_YARI + 4) return false; }
          for (const q of [...k, P.ev, ...P.ar]) { if (yolaUzaklik(q) < 1.5 * KK) return false; if (engelAlan(q)) return false; }
          const tam = [P.on[0], P.on[1], P.ar[1], P.ar[0]];
          for (const o of doluIzgara.sorgu(sinirKutusu(tam))) if (!o.parsel && cakisir(tam, o, 1)) return false;
          if (parselAlan.some(a => [P.ev, ...k].some(q => icindeMi(q, a.pts)) || a.ornek.some(q => icindeMi(q, tam)))) return false;
          return true; } });
        for (const P of L) {
          const e = { set: setAd, tip: P.ti, m: P.ev, u: P.u, w: P.w, d: P.d, on: [-P.nm[0], -P.nm[1]], yol: y.ad, bolge: bolgeAt(P.ev), parsel: true };
          e.koseler = dikdortgen(P.ev, P.w, P.d, P.u); e.koseler.parsel = true; e.koseler.bosluk = 1; evler.push(e);
          const tam = [P.on[0], P.on[1], P.ar[1], P.ar[0]]; tam.parsel = true; doluIzgara.ekle(sinirKutusu(tam), tam);
          parselAlan.push({ pts: tam, ornek: e.koseler, P });
        }
      }
    }
        // Sıra evler uç uca dizilir: komşu duvarlar arası 1 m (saçaklar değmez, leylek sığar). Her birkaç evde bir bahçe geçidi açık kalır.
    for (const y of yollar) {
      if (!y.cephe || y.cephe.duzen === "parsel") continue;
      const C = y.cephe, setAd = C.set || d.evSeti, set = tasarim.evSetleri[setAd], olc = yolOlcer(y.pts);
      const bosluk = set.bosluk ?? 2, [sMin, sMax] = C.sira || [1, 1], [gMin, gMax] = C.gecit || [Math.max(2, (C.adim || 12) - 9), Math.max(3, (C.adim || 12) - 7)];
      for (const yan of C.yan === "sol" ? [1] : C.yan === "sag" ? [-1] : [1, -1]) {
        let onceki = -1, kalan = sMin + Math.floor(rnd() * (sMax - sMin + 1)), s = (C.bas ?? 1);
        const son = olc.toplam - (C.son ?? 1);
        while (s < son - 6) {
          let ti = Math.floor(rnd() * set.tipler.length); if (ti === onceki) ti = (ti + 1) % set.tipler.length;
          const [w, dd] = set.tipler[ti], orta = s + w / 2;
          if (s + w > son + 1) break;
          const acik = (C.acik || []).find(([a, b]) => s < b && s + w > a); // bilerek açık bırakılan yer (süs ipi, geçit)
          if (acik) { s = acik[1]; continue; }
          const { p } = olc.at(orta), A = olc.at(s).p, B = olc.at(s + w).p, tl = Math.hypot(B[0] - A[0], B[1] - A[1]) || 1, t = [(B[0] - A[0]) / tl, (B[1] - A[1]) / tl];
          const n = [-t[1] * yan, t[0] * yan], uzak = y.gen / 2 + C.geri + dd / 2 + 0.75;
          const m = [p[0] + n[0] * uzak, p[1] + n[1] * uzak], u = t, k = dikdortgen(m, w, dd, u);
          const ornek = [m, ...k, [(k[0][0] + k[1][0]) / 2, (k[0][1] + k[1][1]) / 2], [(k[2][0] + k[3][0]) / 2, (k[2][1] + k[3][1]) / 2], [(k[1][0] + k[2][0]) / 2, (k[1][1] + k[2][1]) / 2], [(k[3][0] + k[0][0]) / 2, (k[3][1] + k[0][1]) / 2]];
          let tamam = ornek.every(q => karadaMi(q, KIYI_PAYI) && yolaUzaklik(q) >= 0.5 && !(nehir && cizgiUzaklik(q, nehir) < NEHIR_YARI + 2) && !engelAlan(q));
          if (tamam && ana) { const b = ana.harita.bolgeler[bolgeAt(m)]; if (!b || !b.yogunluk) tamam = false; }
          if (tamam) for (const o of doluIzgara.sorgu(sinirKutusu(dikdortgen(m, w + 4, dd + 4, u)))) if (cakisir(k, o, Math.min(o.bosluk ?? bosluk, bosluk) - 0.05)) { tamam = false; break; }
          if (!tamam) { s += 1; continue; }
          k.bosluk = bosluk;
          doluIzgara.ekle(sinirKutusu(k), k);
          evler.push({ set: setAd, tip: ti, m, u, w, d: dd, koseler: k, on: [-n[0], -n[1]], yol: y.ad, bolge: bolgeAt(m) });
          onceki = ti; kalan--;
          if (kalan > 0) s += w + bosluk;
          else { s += w + gMin + rnd() * (gMax - gMin); kalan = sMin + Math.floor(rnd() * (sMax - sMin + 1)); }
        }
      }
    }
    // her eve renk sürümü: yakındaki aynı tipte evle aynı renk olmaz, renkler eşit kullanılır
    const renkSay = {};
    for (const e of evler) {
      const L = renkSurumleri(e.set, e.tip), yakin = evler.filter(o => o !== e && o.model && Math.hypot(o.m[0] - e.m[0], o.m[1] - e.m[1]) < 32);
      const puan = ad => yakin.filter(o => o.model === ad).length * 100 + yakin.filter(o => o.model.split("_")[1] === ad.split("_")[1]).length * 4 + (renkSay[ad] || 0) * 0.5;
      e.model = [...L].sort((a, b) => puan(a) - puan(b))[0];
      renkSay[e.model] = (renkSay[e.model] || 0) + 1;
      const [kx, ky] = kapiYeri(e.model), sag = [e.on[1], -e.on[0]]; // sağ = modelin +x'i
      e.kapi = [e.m[0] + sag[0] * kx + e.on[0] * ky, e.m[1] + sag[1] * kx + e.on[1] * ky];
    }

    // sıra evlerin arka bahçeleri: ev genişliğinde şeritler, komşuya ya da yola değmeyecek derinlikte
    const arkaBahce = [], abIzgara = new Izgara(25);
    for (const e of evler) {
      const en = { E: 11, KS: 9.5, S: 10, B: 9 }[e.set]; if (!en) continue;
      for (let der = en; der >= 4.4; der -= 1.6) {
        const c = [e.m[0] - e.on[0] * (e.d / 2 + der / 2), e.m[1] - e.on[1] * (e.d / 2 + der / 2)], k = dikdortgen(c, e.w + (e.set === "B" ? 2 : 1), der, e.u), iz = dikdortgen(c, e.w - 0.6, der - 0.6, e.u);
        if ([c, ...k].some(q => !karadaMi(q, 3) || yolaUzaklik(q) < 1.2 || engelAlan(q) || (nehir && cizgiUzaklik(q, nehir) < NEHIR_YARI + 3))) continue;
        if ([...doluIzgara.sorgu(sinirKutusu(k))].some(o => o !== e.koseler && cakisir(iz, o, 0)) || [...abIzgara.sorgu(sinirKutusu(k))].some(o => cakisir(iz, o, -0.4))) continue;
        arkaBahce.push({ e, pts: k }); abIzgara.ekle(sinirKutusu(k), k); break;
      }
    }

    // ---------- Yolların son hâli ----------
    // Evler ilk çizgiye göre dizildi (ev tipleri ve teslimat numaraları kaymasın); uçlar şimdi kırpılır, uzatılır, bağlanır (Oturum 38)
    for (const y of yollar) {
      if (y.cizimTam) { const c = y.cizimTam.map(W); y.pts = [c[0]]; for (let i = 1; i < c.length; i++) { const n = Math.ceil(Math.hypot(c[i][0] - c[i - 1][0], c[i][1] - c[i - 1][1]) / 4); for (let j = 1; j <= n; j++) y.pts.push([c[i - 1][0] + (c[i][0] - c[i - 1][0]) * j / n, c[i - 1][1] + (c[i][1] - c[i - 1][1]) * j / n]); } }
      const uc = (pts, kirp, ek) => { // pts'nin sonunu işler
        if (kirp) { const q = W(kirp); let en = Infinity, k = 0; pts.forEach((p, i) => { const u = Math.hypot(p[0] - q[0], p[1] - q[1]); if (u < en) { en = u; k = i; } }); pts = [...pts.slice(0, Math.max(k, 1)), q]; }
        if (!ek) return pts;
        const son = pts[pts.length - 1], geri = pts[Math.max(0, pts.length - 4)], c = yumusat([geri, son, ...ek.map(W)]);
        return [...pts, ...c.slice(c.findIndex(p => p[0] === son[0] && p[1] === son[1]) + 1)];
      };
      y.pts = uc(y.pts, y.kirpSon, y.ekSon);
      y.pts = uc([...y.pts].reverse(), y.kirpBas, y.ekBas && [...y.ekBas].reverse()).reverse();
    }
    yollar.push(...(d.yollar || []).filter(y => y.sonradan).map(yolKur));
    yolIzgaraKur();
    for (const t of teraslar) yolIzgara.ekle([t.m[0] - t.r, t.m[1] - t.r, t.m[0] + t.r, t.m[1] + t.r], { a: t.m, b: t.m, yari: t.r, yol: t });
    for (const a of alanlar) for (const k of a.cit || []) for (let i = 1; i < k.length; i++) { const p = k[i - 1], q = k[i]; yolIzgara.ekle([Math.min(p[0], q[0]), Math.min(p[1], q[1]), Math.max(p[0], q[0]), Math.max(p[1], q[1])], { a: p, b: q, yari: 0.2, yol: a }); }
    // son yeri ayrı yazılan yapı (Harbor Arch: evler eski yerine göre dizildi)
    for (const y of yapilar) if (y.sonKonum) { const r = (y.sonAci * Math.PI) / 180; y.m = W(y.sonKonum); y.u = [Math.cos(r), Math.sin(r)]; y.koseler = dikdortgen(y.m, y.boyut[0], y.boyut[1], y.u); doluIzgara.ekle(sinirKutusu(y.koseler), y.koseler); }

    // ---------- Ağaçlar ----------
    const agaclar = [];
    const evKutu = new Izgara(25); // saçaklarıyla birlikte binalar: ağaç tacı duvara girmesin
    const modelKose = (m, on, model) => { const k = katalog[model].kutu, sag = [on[1], -on[0]]; return [[k[0], k[1]], [k[2], k[1]], [k[2], k[3]], [k[0], k[3]]].map(([a, b]) => [m[0] + sag[0] * a + on[0] * b, m[1] + sag[1] * a + on[1] * b]); };
    for (const e of evler) { e.sacak = modelKose(e.m, e.on, e.model); evKutu.ekle(sinirKutusu(e.sacak), e.sacak); }
    for (const y of yapilar) if (y.model && katalog[y.model] && !["tekne", "samandira", "isaret", "iskele"].includes(y.tur)) { y.sacak = modelKose(y.m, [-y.u[1], y.u[0]], y.model); evKutu.ekle(sinirKutusu(y.sacak), y.sacak); }
    const tacSigar = (p, r) => { for (const o of evKutu.sorgu([p[0] - r, p[1] - r, p[0] + r, p[1] + r])) if (icindeMi(p, o) || Math.min(...o.map((a, i) => parcaUzaklik(p, a, o[(i + 1) % 4]))) < r) return false; return true; };
    const arazi = yukseklikOku(adAd);
    const agacModel = { r: tohumluRastgele(metinTohum(adAd + "tur")) };
    const agacUygun = (p, yolPay, tac = 2.4) => {
      if (!tacSigar(p, tac) || arazi.y(p[0], p[1]) < 0.9 || arazi.egim(p[0], p[1], 2.5) > 30) return false;
      if ((d.noktalar || []).some(n => n.tur !== "termik" && Math.hypot(p[0] - n.konum[0] - mx, p[1] - n.konum[1] - mz) < 5)) return false;
      if (!karadaMi(p, 3)) return false;
      if (yolaUzaklik(p) < yolPay) return false;
      if (nehir && cizgiUzaklik(p, nehir) < NEHIR_YARI + 1) return false;
      const kutu = [p[0] - 3, p[1] - 3, p[0] + 3, p[1] + 3];
      for (const o of doluIzgara.sorgu(kutu)) { const kk = dikdortgen(p, 4, 4, [1, 0]); if (cakisir(kk, o, 1.5)) return false; }
      return true;
    };
    const sonModel = {};
    const turdenModel = tur => { const L = AGAC_MODEL[tur] || AGAC_MODEL.yaprak; let i = Math.floor(agacModel.r() * L.length); if (L.length > 1 && L[i] === sonModel[tur]) i = (i + 1) % L.length; return (sonModel[tur] = L[i]); };
    const agacEkle = (p, tur, cins) => { const model = turdenModel(cins || tur); agaclar.push({ m: p, tur, model, yaw: Math.floor(agacModel.r() * 360), olcek: +(0.88 + agacModel.r() * 0.24).toFixed(2) }); doluIzgara.ekle([p[0] - 1, p[1] - 1, p[0] + 1, p[1] + 1], dikdortgen(p, 2, 2, [1, 0])); };
    // bahçe ağaçları: evin arka bahçesine
    const br = tohumluRastgele(metinTohum(adAd + "bahce"));
    for (const e of evler) {
      const deneme = e.parsel ? 0 : { V: 2, K: 1, KS: 1 }[e.set] || 0;
      for (let i = 0; i < deneme; i++) {
        if (e.set !== "V" && br() < 0.45) continue;
        const geri = e.d / 2 + (e.set === "V" ? 5 + br() * 7 : 2.5 + br() * 3), yanal = (br() - 0.5) * e.w * 1.2;
        const p = [e.m[0] - e.on[0] * geri + e.u[0] * yanal, e.m[1] - e.on[1] * geri + e.u[1] * yanal];
        if (!engelAlan(p) && agacUygun(p, 2)) agacEkle(p, "bahceK", "yaprak");
      }
    }
    const kumeTohum = metinTohum(adAd + "kume"), kr = (i, j) => { const v = Math.sin(i * 127.1 + j * 311.7 + kumeTohum) * 43758.5453; return v - Math.floor(v); };
    const kumeDeger = p => { const g = 58, x = p[0] / g, z = p[1] / g, i = Math.floor(x), j = Math.floor(z), f = v => v * v * (3 - 2 * v), u = f(x - i), v = f(z - j); return (kr(i, j) * (1 - u) + kr(i + 1, j) * u) * (1 - v) + (kr(i, j + 1) * (1 - u) + kr(i + 1, j + 1) * u) * v; };
    const baskaAlan = (p, kendisi) => alanlar.some(a => a !== kendisi && !a.alta && ENGEL_ALANLAR.has(a.tur) && !["orman", "park", "meyve", "zeytinlik"].includes(a.tur) && a.icinde(p));
    for (const a of alanlar) {
      const ayar = { orman: [9, "cam"], koru: [20, a.agac || "yaprak"], park: [15, "yaprak"], meyve: [8, "meyve"], zeytinlik: [9, "zeytin"] }[a.tur];
      if (!ayar) continue;
      const [ara0, tur] = ayar; const ara = a.ara || ara0;
      const ar = tohumluRastgele(metinTohum(a.ad));
      const rr = ((a.aci || 0) * Math.PI) / 180, cu = Math.cos(rr), su = Math.sin(rr);
      const [x0, z0, x1, z1] = a.kutu;
      const cx = (x0 + x1) / 2, cz = (z0 + z1) / 2, R = Math.hypot(x1 - x0, z1 - z0) / 2 + ara;
      for (let v = -R; v <= R; v += ara) for (let uu = -R; uu <= R; uu += ara) {
        const duzen = a.tur === "zeytinlik" || a.tur === "meyve";
        const j = duzen ? 0.12 : 0.45;
        const lu = uu + (ar() - 0.5) * ara * j, lv = v + (ar() - 0.5) * ara * j;
        const p = [cx + lu * cu - lv * su, cz + lu * su + lv * cu];
        if (!a.icinde(p) || baskaAlan(p, a)) continue;
        if (a.tur === "koru" && !a.kume && ar() < 0.25) continue;
        // kümeli koru: ağaçlar adaya eşit serpilmez, öbek öbek toplanır; arası açık çayır kalır
        if (a.kume && (kumeDeger(p) < 0.6 || ar() < 0.3)) continue;
        const cins = a.agac || (a.tur === "meyve" ? "elma" : tur), kat = a.tur === "koru" || a.tur === "park" ? 3 : 2.2;
        if (agacUygun(p, a.tur === "orman" ? 2 : 2.5, kat)) agacEkle(p, a.tur === "koru" && a.agac ? a.agac : tur, cins);
      }
    }
    // cadde ağaçları
    for (const y of yollar.filter(y => y.sinif === "cadde")) {
      const cins = CADDE_AGAC[adAd]?.[y.ad] ?? CADDE_AGAC[adAd]?.varsayilan; if (!cins || y.agacsiz) continue;
      const ara = adAd === "Villamar" ? 17 : 14;
      const olc = yolOlcer(y.pts);
      for (const yan of [1, -1]) for (let s = ara / 2; s < olc.toplam; s += ara) {
        const { p, t } = olc.at(s), n = [-t[1] * yan, t[0] * yan], uz = y.gen / 2 + (adAd === "Villamar" ? 2.5 : 1.6);
        const q = [p[0] + n[0] * uz, p[1] + n[1] * uz];
        if (engelAlan(q)) continue;
        if (agacUygun(q, 1.2, cins === "selvi" ? 1.6 : 3.2)) agacEkle(q, cins === "selvi" ? "selvi" : "yaprak", cins);
      }
    }
    for (const t of d.agaclar || []) agaclar.push({ m: W(t.konum), tur: "buyuk", ad: t.ad, model: t.model || "BuyukAgac01", yaw: 0, olcek: 1 });

    // ---------- Köprüler ----------
    const kopruler = [];
    if (nehir) for (const y of yollar) for (let i = 0; i < y.pts.length - 1; i++) for (let j = 0; j < nehir.length - 1; j++) {
      const a = y.pts[i], b = y.pts[i + 1], c = nehir[j], e = nehir[j + 1];
      const den = (b[0] - a[0]) * (e[1] - c[1]) - (b[1] - a[1]) * (e[0] - c[0]);
      if (!den) continue;
      const t = ((c[0] - a[0]) * (e[1] - c[1]) - (c[1] - a[1]) * (e[0] - c[0])) / den;
      const u = ((c[0] - a[0]) * (b[1] - a[1]) - (c[1] - a[1]) * (b[0] - a[0])) / den;
      if (t < 0 || t > 1 || u < 0 || u > 1) continue;
      const l = Math.hypot(b[0] - a[0], b[1] - a[1]);
      kopruler.push({ m: [a[0] + t * (b[0] - a[0]), a[1] + t * (b[1] - a[1])], u: [(b[0] - a[0]) / l, (b[1] - a[1]) / l], uzunluk: NEHIR_YARI * 2 + 6, gen: y.gen + 2, yol: y.ad });
    }

    // ---------- Çıkmaz sokak dönüşü: yalnız tasarımda istenen sokağın sonunda (ucu bir yere varan yer) ----------
    const donusler = yollar.filter(y => y.donus).map(y => ({ m: y.pts[y.pts.length - 1], r: y.gen * 1.3 }));

    // ---------- Noktalar ----------
    const noktalar = (d.noktalar || []).map(n => ({ ...n, m: W(n.konum) }));
    if (d.teslimatSayisi) {
      // banliyö evlerinden eşit dağılmış teslimat noktaları
      const aday = evler.filter(e => e.set === "V" || e.set === "E");
      const secilen = [];
      const sr = tohumluRastgele(42);
      for (let i = 0; i < d.teslimatSayisi; i++) {
        let en = null;
        for (let c = 0; c < 40; c++) {
          const e = aday[Math.floor(sr() * aday.length)];
          let m = Infinity; for (const s of secilen) m = Math.min(m, Math.hypot(e.m[0] - s.m[0], e.m[1] - s.m[1]));
          if (!en || m > en.uz) en = { e, uz: m };
        }
        secilen.push(en.e);
      }
      secilen.forEach((e, i) => { e.teslimat = i + 1; const kapi = [e.kapi[0] + e.on[0] * 2.6, e.kapi[1] + e.on[1] * 2.6]; noktalar.push({ tur: "teslimat", ad: `Teslimat ${i + 1}`, m: kapi }); });
    }
    const rotalar = (d.rotalar || []).map(r => ({ ...r, pts: r.noktalar.map(W) }));
    const balonlar = (d.balonlar || []).map(W);

    // bölge ev sayıları
    const bolgeEv = {};
    if (ana) for (const e of evler) { const b = ana.harita.bolgeler[e.bolge]; if (b) bolgeEv[b.ad] = (bolgeEv[b.ad] || 0) + 1; }

    const balonYeri = balonlar;
    const dekor = dekorKur({ rihtimKenari, adAd, W, d, kara, ana, yollar, kopruler, donusler, teraslar, alanlar, duvarlar, yapilar, evler, agaclar, noktalar, rotalar, balonlar: balonYeri, nehir, kiyi, parselAlan, karadaMi, yolaUzaklik, bolgeAt,
      rnd: tohumluRastgele(metinTohum(adAd + "dekor")), arac: { icindeMi, sinirKutusu, parcaUzaklik, cizgiUzaklik, yolOlcer, dikdortgen, Izgara } });
    sonuc.push({ arkaBahce, rihtimKenari, dekor, parselAlan, ad: adAd, kara, ada, ana, d, yollar, kopruler, donusler, teraslar, alanlar, duvarlar, yapilar, evler, agaclar, noktalar, rotalar, balonlar, nehir, bolgeEv, notlar: (tasarim.bolgeNotlari[adAd] || {}), kesifNot: tasarim.bolgeNotlari.kesif[adAd] });
  }
  const deniz = tasarim.deniz.noktalar.map(n => ({ ...n, m: n.konum }));
  const denizDekor = denizKur({ deniz, adaciklar: plan.adalar.filter(a => a.tur === "adacik"), kayaliklar: plan.kayaliklar, rnd: tohumluRastgele(metinTohum("deniz")) });

  // ---------- Unity için çıktı ----------
  const r1 = v => Math.round(v * 10) / 10;
  const yaw = v => Math.round(((Math.atan2(v[0], v[1]) * 180) / Math.PI + 360) % 360);
  const cikti = {
    aciklama: "YerlesimUret.mjs tarafından üretildi; elle düzenleme (tasarım Yerlesim.json'da). Dünya koordinatı metre: x doğu, z kuzey (Unity X, Z). yaw: Unity Y dönüşü derece (model +Z'ye bakar; ev önü yola bakar). Yükseklik araziden ışınla bulunur.",
    adalar: sonuc.map(a => ({
      ad: a.ad,
      evler: a.evler.map(e => ({ model: e.model, kapiX: r1(e.kapi[0]), kapiZ: r1(e.kapi[1]), set: e.set, tip: e.tip + 1, x: r1(e.m[0]), z: r1(e.m[1]), yaw: yaw(e.on), w: e.w, d: e.d, bolge: a.ana?.harita.bolgeler[e.bolge]?.ad ?? null, yol: e.yol, parsel: !!e.parsel, teslimat: e.teslimat ?? null })),
      yapilar: a.yapilar.map(y => ({ ad: y.ad, tur: y.tur, model: y.model ?? null, x: r1(y.m[0]), z: r1(y.m[1]), yaw: yaw([-y.u[1], y.u[0]]), w: y.boyut[0], d: y.boyut[1], oneri: !!y.oneri })),
      yollar: a.yollar.map(y => ({ ad: y.ad, sinif: y.sinif, genislik: y.gen, kaldirim: y.kaldirim ?? 0, ...(y.yaya ? { yaya: true } : {}), noktalar: y.pts.filter((_, i) => i % 2 === 0 || i === y.pts.length - 1).map(p => [r1(p[0]), r1(p[1])]) })),
      kopruler: a.kopruler.map(k => ({ yol: k.yol, x: r1(k.m[0]), z: r1(k.m[1]), yaw: yaw(k.u), uzunluk: k.uzunluk, genislik: k.gen })),
      agaclar: a.agaclar.map(t => ({ tur: t.tur, model: t.model, x: r1(t.m[0]), z: r1(t.m[1]) })),
      rihtimKenari: a.rihtimKenari.map(L => L.map(p => [+p[0].toFixed(2), +p[1].toFixed(2)])),
      donusler: a.donusler.map(k => ({ x: r1(k.m[0]), z: r1(k.m[1]), r: +k.r.toFixed(1) })),
      teraslar: a.teraslar.map(t => ({ ad: t.ad, x: r1(t.m[0]), z: r1(t.m[1]), r: t.r })),
      ...(a.duvarlar.length ? { duvarlar: a.duvarlar.map(d => ({ ad: d.ad, noktalar: d.pts.map(p => [r1(p[0]), r1(p[1])]), bosluklar: d.bosluklar })) } : {}),
      arkaBahceler: a.arkaBahce.map(l => l.pts.map(p => [+p[0].toFixed(2), +p[1].toFixed(2)])),
      parseller: a.parselAlan.map(l => ({ yol: l.P.yol, noktalar: l.pts.map(p => [+p[0].toFixed(2), +p[1].toFixed(2)]) })),
      alanlar: a.alanlar.map(l => ({ ad: l.ad, tur: l.tur, noktalar: (l.pts || l.cizgiW).map(p => [r1(p[0]), r1(p[1])]), genislik: l.genislik ?? null })),
      noktalar: a.noktalar.map(n => ({ tur: n.tur, ad: n.ad, x: r1(n.m[0]), z: r1(n.m[1]), yukseklik: n.yukseklik ?? null, cap: n.cap ?? null, oneri: !!n.oneri }))
    })),
    deniz: deniz.map(n => ({ tur: n.tur, ad: n.ad, model: n.model ?? null, yaw: n.yaw ?? 0, x: n.m[0], z: n.m[1], oneri: !!n.oneri }))
  };
  fs.writeFileSync(path.join(klasor, "Yerlesim_Uretilen.json"), JSON.stringify(cikti));
  // her modelin yeri: ada -> bölge -> satırlar [model, x, z, yaw, ölçek, kural, ek]
  const yer = { aciklama: "Her modelin yeri (YerlesimUret.mjs + DekorUret.mjs üretir; elle düzenlenmez). Satır: [model, x, y, z, yaw, olcek, kural, ek]. Kurallar ve sütunlar docs/YERLESTIRME.md'de.", adalar: {} };
  for (const a of sonuc) yer.adalar[a.ad] = a.dekor.gruplar;
  yer.adalar.Deniz = denizDekor.gruplar; for (const q of denizDekor.olmadi) console.log("  YER YOK " + q);
  for (const a of sonuc) { const say = Object.values(a.dekor.gruplar).reduce((t, l) => t + l.length, 0); console.log("YERLEŞTİRME " + a.ad + ": " + say + " model | elenen " + JSON.stringify(a.dekor.red)); for (const q of a.dekor.olmadi) console.log("  YER YOK " + q); }
  fs.writeFileSync(path.join(klasor, "Yerlestirme.json"), JSON.stringify(yer).replace(/\],\[/g, "],\n["));
  return { adalar: sonuc, deniz, tasarim, denizGruplar: denizDekor.gruplar };
}

// ---------- Çizim ----------

const P = pts => pts.map(p => `${p[0].toFixed(1)},${(-p[1]).toFixed(1)}`).join(" ");
const kimlik = ad => ad.replace(/[^A-Za-z0-9]/g, "");

export const renk = {
  meydan: "#ead8b0", avlu: "#d8d0c0", rihtim: "#cbbfa9", park: "#b2dc8a", orman: "#5e9a52", koru: "#c6e3a0", cayir: "#cfe6a0", cicek: "#d7eba2",
  sazlik: "#9fc68c", gol: "#56b0d8", kumsal: "#f0dca6", zeytinlik: "#c9d29c", tarla: "#e8d27a", bahce: "#c4d98a", meyve: "#bcd88f", kanyon: "#7d3420", lagun: "#63c7d4",
  yolKenar: "#b49a6a", yol: "#fff3d6", aralik: "#f4e5c4", patika: "#b89468", kopru: "#9b8060", nehir: "#4fa7d6",
  simge: "#d65a5a", yapi: "#9c7a5c", kule: "#5c4a8f", ozelEv: "#e8579a", heykel: "#7fa3b0", iskele: "#9a744c", tekne: "#ffffff", bant: "#555555", kemer: "#b8834f", harabe: "#9a9187", kaya: "#8a4a2e", agacSimge: "#2f7d32", isaret: "#ffffff", samandira: "#ff5a3c", havuz: "#3fb8d8", kulube: "#a9744a",
  duvar: "#8f877c", termik: "#ff8c3a", rota: "#7b3fa0"
};
const evRenkleri = {
  K: ["#c96f4a", "#d99a55", "#b5563f", "#e0b04f", "#8f6a4a", "#c27c5c", "#a95f3f", "#d4874a", "#9d4f3a"],
  V: ["#c8553d", "#d9734e", "#b9472f", "#e08a5a", "#c96a46", "#a84634", "#d6624a", "#bf5b3a", "#e39a6b", "#b34e3c", "#cc6f52", "#a9513b"],
  KS: ["#d97b4f", "#c9663f", "#e39a5a", "#b8573c", "#d48a45"],
  E: ["#d8a24a", "#c9864a", "#e0b35c", "#b9773f"], S: ["#c24f3d", "#d06a45", "#b84634"], B: ["#5d8fb3", "#7fa9c9", "#4f7fa3"]
};
const agacRenk = { cam: ["#2f6b3a", 2.6], yaprak: ["#4f9a45", 3.4], meyve: ["#6aa84f", 2.2], zeytin: ["#7f9a5a", 2.3], palmiye: ["#3f9a5a", 2.8], selvi: ["#2e6a40", 1.8], buyuk: ["#2e7d32", 6], bahceV: ["#5fae4e", 3], bahceK: ["#68b552", 1.9], cali: ["#8a9a4a", 2.2] };
export const noktaStil = {
  gorev: ["#1d6fd8", "G"], karakter: ["#e8579a", "★"], yanGorev: ["#f2a900", "!"], miniOyun: ["#8e44ad", "M"], kartpostal: ["#00a884", "K"],
  teslimat: ["#ff6b35", "T"], seyir: ["#546e7a", "S"], avci: ["#c0392b", "A"], adacik: ["#6d5a44", "İ"]
};

export function desenler() {
  return `<pattern id="dCicek" width="14" height="14" patternUnits="userSpaceOnUse"><rect width="14" height="14" fill="${renk.cicek}"/><circle cx="3" cy="4" r="1.3" fill="#f7d54a"/><circle cx="10" cy="9" r="1.3" fill="#ef7fa8"/><circle cx="6" cy="12" r="1.1" fill="#ffffff"/><circle cx="12" cy="2" r="1" fill="#b38be0"/></pattern>
  <pattern id="dSazlik" width="8" height="8" patternUnits="userSpaceOnUse"><rect width="8" height="8" fill="${renk.sazlik}"/><path d="M1 7 L2 2 M4 7 L4.5 1.5 M6.5 7 L6 3" stroke="#5f8a4f" stroke-width="0.7"/></pattern>
  <pattern id="dTarla" width="6" height="6" patternUnits="userSpaceOnUse" patternTransform="rotate(10)"><rect width="6" height="6" fill="${renk.tarla}"/><rect width="6" height="1.6" fill="#d4b955"/></pattern>
  <pattern id="dBahce" width="7" height="7" patternUnits="userSpaceOnUse"><rect width="7" height="7" fill="${renk.bahce}"/><rect width="7" height="2" fill="#8fb35e"/></pattern>
  <pattern id="dKanyon" width="10" height="10" patternUnits="userSpaceOnUse"><rect width="10" height="10" fill="${renk.kanyon}"/><path d="M0 5 H10" stroke="#5e2416" stroke-width="1.2"/></pattern>`;
}

const alanDolgu = t => ({ cicek: "url(#dCicek)", sazlik: "url(#dSazlik)", tarla: "url(#dTarla)", bahce: "url(#dBahce)", kanyon: "url(#dKanyon)" }[t] || renk[t]);

// Ada sembolü: etiketsiz bütün katmanlar (dünya koordinatı)
export function adaSembolu(a, bolgeKatmani, adaRengi) {
  const id = kimlik(a.ad);
  let s = `<clipPath id="kirp${id}"><polygon points="${P(a.kara.kiyi)}"/></clipPath><g id="ada${id}">`;
  s += `<polygon points="${P(a.kara.kiyi)}" fill="${adaRengi}"/>`;
  if (bolgeKatmani) s += `<g opacity="0.35">${bolgeKatmani}</g>`;
  s += `<g clip-path="url(#kirp${id})">`;
  for (const l of [...a.alanlar].sort((x, y) => (y.alta ? 1 : 0) - (x.alta ? 1 : 0))) {
    if (l.tur === "koru") { s += `<polygon points="${P(l.pts)}" fill="${renk.koru}" fill-opacity="0.55"/>`; continue; }
    if (l.cizgiW) { s += `<polyline points="${P(l.cizgiW)}" fill="none" stroke="${alanDolgu(l.tur)}" stroke-width="${l.genislik}" stroke-linecap="round" stroke-linejoin="round"/>`; continue; }
    if (["rihtim", "gol", "lagun"].includes(l.tur)) continue;
    s += `<polygon points="${P(l.pts)}" fill="${alanDolgu(l.tur)}" stroke="${l.tur === "meydan" ? "#c9b48a" : "none"}" stroke-width="1"/>`;
  }
  s += `</g>`;
  // parsel bahçeleri ve sıra evlerin arka bahçeleri
  if (a.parselAlan.length + a.arkaBahce.length) s += `<g fill="#d3e9a8" stroke="#9dbb6c" stroke-width="0.35">${[...a.parselAlan, ...a.arkaBahce].map(l => `<polygon points="${P(l.pts)}"/>`).join("")}</g>`;
  // rıhtım, göl, lagün (kıyı dışına taşabilir)
  for (const l of a.alanlar.filter(l => ["rihtim", "gol", "lagun"].includes(l.tur))) s += `<polygon points="${P(l.pts)}" fill="${renk[l.tur]}" stroke="${l.tur === "rihtim" ? "#9d927f" : "none"}" stroke-width="0.8"/>`;
  // kıyı çizgisi
  s += `<polygon points="${P(a.kara.kiyi)}" fill="none" stroke="#4d5a3a" stroke-width="2"/>`;
  // nehir
  if (a.nehir) s += `<polyline points="${P(a.nehir)}" fill="none" stroke="${renk.nehir}" stroke-width="${NEHIR_YARI * 2 - 4}" stroke-linecap="round" stroke-linejoin="round"/>`;
  // yollar
  const sirali = [...a.yollar].sort((x, y) => x.gen - y.gen);
  for (const y of sirali.filter(y => y.sinif !== "patika")) s += `<polyline points="${P(y.pts)}" fill="none" stroke="${renk.yolKenar}" stroke-width="${y.gen + 1.6}" stroke-linecap="round" stroke-linejoin="round"/>`;
  for (const t of a.donusler) s += `<circle cx="${t.m[0]}" cy="${-t.m[1]}" r="${t.r + 0.8}" fill="${renk.yolKenar}"/>`;
  for (const y of sirali.filter(y => y.sinif !== "patika")) s += `<polyline points="${P(y.pts)}" fill="none" stroke="${y.sinif === "aralik" ? renk.aralik : renk.yol}" stroke-width="${y.gen}" stroke-linecap="round" stroke-linejoin="round"/>`;
  for (const t of a.donusler) s += `<circle cx="${t.m[0]}" cy="${-t.m[1]}" r="${t.r}" fill="${renk.yol}"/>`;
  for (const t of a.teraslar) s += `<circle cx="${t.m[0]}" cy="${-t.m[1]}" r="${t.r}" fill="${renk.meydan}" stroke="#bfa985" stroke-width="0.8"/>`;
  for (const y of a.yollar.filter(y => y.sinif === "patika")) s += `<polyline points="${P(y.pts)}" fill="none" stroke="${renk.patika}" stroke-width="${y.gen}" stroke-dasharray="${y.gen * 1.6} ${y.gen}" stroke-linecap="round" stroke-linejoin="round"/>`;
  for (const k of a.kopruler) { const kk = dikdortgen(k.m, k.uzunluk, k.gen, k.u); s += `<polygon points="${P(kk)}" fill="${renk.kopru}" stroke="#5e4a33" stroke-width="0.8"/>`; }
  // meydanları yolların üstüne yeniden boya
  for (const l of a.alanlar.filter(l => l.tur === "meydan" || l.tur === "avlu")) s += `<polygon points="${P(l.pts)}" fill="${renk[l.tur]}" stroke="#bfa985" stroke-width="0.8"/>`;
  // surlar
  for (const dv of a.duvarlar) {
    const pts = dv.kapali ? [...dv.pts, dv.pts[0]] : dv.pts;
    const olc = yolOlcer(pts);
    let d = "";
    const bos = dv.bosluklar || [];
    for (let s0 = 0; s0 < olc.toplam; s0 += 2) {
      const f = s0 / olc.toplam; if (bos.some(([b0, b1]) => f >= b0 && f <= b1)) continue;
      const q = olc.at(s0).p; if (a.rotalar.some(r => cizgiUzaklik(q, r.pts) < 7)) continue;
      const a1 = olc.at(s0).p, a2 = olc.at(Math.min(olc.toplam, s0 + 2)).p; d += `M${a1[0].toFixed(1)},${(-a1[1]).toFixed(1)}L${a2[0].toFixed(1)},${(-a2[1]).toFixed(1)}`;
    }
    s += `<path d="${d}" stroke="${renk.duvar}" stroke-width="${dv.kalinlik}" stroke-linecap="square"/>`;
  }
  // yapılar
  for (const y of a.yapilar) {
    if (y.tur === "samandira") { s += `<circle cx="${y.m[0]}" cy="${-y.m[1]}" r="2.2" fill="${renk.samandira}" stroke="#fff" stroke-width="0.6"/>`; continue; }
    if (y.tur === "tekne") {
      const k = y.koseler, v = [-y.u[1], y.u[0]], burun = [y.m[0] + v[0] * y.boyut[1] * 0.62, y.m[1] + v[1] * y.boyut[1] * 0.62];
      s += `<polygon points="${P([k[0], k[1], k[2], burun, k[3]])}" fill="${y.ad === "The Daisy" ? "#ffd84a" : renk.tekne}" stroke="#2d3b45" stroke-width="0.7"/>`; continue;
    }
    if (y.tur === "agacSimge") { s += `<circle cx="${y.m[0]}" cy="${-y.m[1]}" r="6" fill="${renk.agacSimge}" stroke="#fff" stroke-width="1"/>`; continue; }
    if (y.tur === "isaret") { s += `<circle cx="${y.m[0]}" cy="${-y.m[1]}" r="2.5" fill="#fff" stroke="#333" stroke-width="0.6"/>`; continue; }
    s += `<polygon points="${P(y.koseler)}" fill="${renk[y.tur] || "#999"}" stroke="#2a1d15" stroke-width="${y.tur === "iskele" || y.tur === "bant" ? 0.4 : 0.9}"${y.oneri ? ` stroke-dasharray="2 1.2"` : ""}/>`;
    if (/Windmill/.test(y.ad)) s += `<path d="M${y.m[0] - 13},${-y.m[1] - 13}L${y.m[0] + 13},${-y.m[1] + 13}M${y.m[0] - 13},${-y.m[1] + 13}L${y.m[0] + 13},${-y.m[1] - 13}" stroke="#f4efe2" stroke-width="2.4" stroke-linecap="round"/>`;
    if (y.ad === "Boiler House") for (const dx of [-10, 0, 10]) s += `<circle cx="${y.m[0] + dx}" cy="${-(y.m[1] + 6)}" r="2.6" fill="#3d3d3d" stroke="#fff" stroke-width="0.5"/>`;
  }
  // evler
  let ev = "", on = "";
  for (const e of a.evler) {
    ev += `<polygon points="${P(e.koseler)}" fill="${evRenkleri[e.set][e.tip % evRenkleri[e.set].length]}"/>`;
    const k = e.koseler; // ön kenar: yola bakan
    const ilk = (k[0][0] - e.m[0]) * e.on[0] + (k[0][1] - e.m[1]) * e.on[1] > 0;
    const [p1, p2] = ilk ? [k[0], k[1]] : [k[2], k[3]];
    on += `M${p1[0].toFixed(1)},${(-p1[1]).toFixed(1)}L${p2[0].toFixed(1)},${(-p2[1]).toFixed(1)}`;
  }
  s += `<g stroke="#3b2a20" stroke-width="0.35">${ev}</g><path d="${on}" stroke="#2a1d15" stroke-width="0.9"/>`;
  // ağaçlar
  const gruplar = {};
  for (const t of a.agaclar) (gruplar[t.tur] ||= []).push(t);
  for (const [tur, l] of Object.entries(gruplar)) {
    const [r, rad] = agacRenk[tur] || agacRenk.yaprak;
    s += `<g fill="${r}" stroke="#1f3a1c" stroke-width="0.3">${l.map(t => `<circle cx="${t.m[0].toFixed(1)}" cy="${(-t.m[1]).toFixed(1)}" r="${rad}"/>`).join("")}</g>`;
  }
  // tepeler, uçurum
  for (const t of a.ada.tepeler || []) {
    const cx = a.ada.merkez[0] + t.konum[0], cz = a.ada.merkez[1] + t.konum[1];
    s += `<path d="M${cx - 9},${-cz + 6} L${cx},${-cz - 9} L${cx + 9},${-cz + 6} Z" fill="#3e4f2a" stroke="#fff" stroke-width="1.2"/>`;
  }
  // termikler (gerçek çap)
  for (const n of a.noktalar.filter(n => n.tur === "termik")) s += `<circle cx="${n.m[0]}" cy="${-n.m[1]}" r="${n.cap / 2}" fill="${renk.termik}" fill-opacity="0.22" stroke="${renk.termik}" stroke-width="1.6" stroke-dasharray="5 3"/>`;
  // balonlar
  a.balonlar.forEach((b, i) => { s += `<circle cx="${b[0] + (i % 3) * 7 - 7}" cy="${-(b[1] + Math.floor(i / 3) * 5)}" r="3" fill="${["#ff5a5f", "#ffd23f", "#3bceac", "#4d96ff"][i % 4]}" stroke="#fff" stroke-width="0.5"/>`; });
  // rotalar
  for (const r of a.rotalar) {
    s += `<polyline points="${P(r.pts)}" fill="none" stroke="${renk.rota}" stroke-width="2" stroke-dasharray="8 5"${r.oneri ? ` opacity="0.7"` : ""}/>`;
    for (const k of r.kapilar || []) { const p = r.pts[k]; if (p) s += `<circle cx="${p[0]}" cy="${-p[1]}" r="5" fill="none" stroke="${renk.rota}" stroke-width="2"/>`; }
  }
  return s + `</g>`;
}

// Etiket katmanı: f = yazı boyu (metre)
export function etiketKatmani(a, gorus, f, secenek = {}) {
  const [x0, z0, x1, z1] = gorus;
  const icinde = p => p[0] >= x0 && p[0] <= x1 && p[1] >= z0 && p[1] <= z1;

  // çakışma denetimi: yerleşen etiketlerin kutuları (dünya koordinatı)
  const dolu = secenek.dolu || [];
  const kutu = (x, z, t, boy, capa) => {
    const w = String(t).length * boy * 0.56, h = boy * 1.05;
    const xa = capa === "middle" ? x - w / 2 : capa === "end" ? x - w : x;
    return [xa, z - h * 0.3, xa + w, z + h * 0.75];
  };
  const bosMu = k => !dolu.some(d => k[0] < d[2] && k[2] > d[0] && k[1] < d[3] && k[3] > d[1]);
  const yerlestir = k => { if (!bosMu(k)) return false; dolu.push(k); return true; };
  const yazi = (x, z, t, boy, ek = "", capa = "start", zorunlu = false) => {
    const k = kutu(x, z, t, boy, capa);
    if (!yerlestir(k) && !zorunlu) return "";
    if (zorunlu && !dolu.includes(k)) dolu.push(k);
    return `<text x="${x.toFixed(1)}" y="${(-z).toFixed(1)}" font-size="${boy.toFixed(1)}" text-anchor="${capa}" ${ek} paint-order="stroke" stroke="#ffffff" stroke-width="${(boy * 0.22).toFixed(2)}" stroke-linejoin="round">${t}</text>`;
  };
  let s = "";
  const r = f * 0.34;

  // oyun noktası simgeleri önce yer kaplar
  for (const n of a.noktalar) {
    if (n.tur === "termik" || !icinde(n.m)) continue;
    if (n.tur === "teslimat" && !secenek.bolge && !secenek.teslimat) { s += `<circle cx="${n.m[0]}" cy="${-n.m[1]}" r="${r * 0.6}" fill="${noktaStil.teslimat[0]}" stroke="#fff" stroke-width="${r * 0.15}"/>`; continue; }
    const [c, harf] = noktaStil[n.tur] || ["#333", "?"];
    dolu.push([n.m[0] - r, n.m[1] - r, n.m[0] + r, n.m[1] + r]);
    s += `<g><circle cx="${n.m[0]}" cy="${-n.m[1]}" r="${r}" fill="${c}" stroke="#fff" stroke-width="${r * 0.18}"${n.oneri ? ` stroke-dasharray="${r * 0.4} ${r * 0.25}"` : ""}/>`;
    s += `<text x="${n.m[0]}" y="${-n.m[1] + r * 0.38}" font-size="${(r * 1.1).toFixed(1)}" text-anchor="middle" fill="#fff" font-weight="800">${harf}</text></g>`;
  }

  // termik
  for (const n of a.noktalar.filter(n => n.tur === "termik")) if (icinde(n.m)) s += yazi(n.m[0], n.m[1] - n.cap / 2 - f * 0.55, `termik ${n.yukseklik} m · ⌀${n.cap} m`, f * 0.45, `font-weight="700" fill="#b4520f"`, "middle", true);

  // yapı adları
  for (const y of a.yapilar) {
    if (!["simge", "kule", "ozelEv", "kemer", "agacSimge"].includes(y.tur) && !(secenek.bolge && ["yapi", "iskele", "tekne"].includes(y.tur) && y.ad !== "Boat" && !y.ad.startsWith("Pier"))) continue;
    if (y.ad === "Bastion" && !secenek.bolge) continue;
    if (!icinde(y.m)) continue;
    const ad = y.ad + (y.oneri ? " (öneri)" : ""), boy = f * 0.48, ek = `font-weight="700" fill="${y.tur === "ozelEv" ? "#a3175a" : "#3a2418"}"`;
    const yari = Math.max(y.boyut[0], y.boyut[1]) / 2;
    s += yazi(y.m[0], y.m[1] + yari + f * 0.25, ad, boy, ek, "middle") || yazi(y.m[0], y.m[1] - yari - f * 0.6, ad, boy, ek, "middle");
  }

  // oyun noktası adları
  for (const n of a.noktalar) {
    if (n.tur === "termik" || !icinde(n.m)) continue;
    if (n.tur === "teslimat" && !secenek.bolge && !secenek.teslimat) continue;
    if (!(secenek.bolge || ["gorev", "karakter", "miniOyun"].includes(n.tur))) continue;
    const [c] = noktaStil[n.tur] || ["#333"], boy = f * 0.36, ek = `fill="${c}" font-weight="700"`;
    s += yazi(n.m[0] + r * 1.3, n.m[1] - r * 0.35, n.ad, boy, ek) || yazi(n.m[0] - r * 1.3, n.m[1] - r * 0.35, n.ad, boy, ek, "end") || yazi(n.m[0], n.m[1] - r * 2.6, n.ad, boy, ek, "middle");
  }

  // tepe yükseklikleri
  for (const t of a.ada.tepeler || []) { const c = [a.ada.merkez[0] + t.konum[0], a.ada.merkez[1] + t.konum[1]]; if (icinde(c)) s += yazi(c[0] + 11, c[1] - 3, `${t.yukseklik} m`, f * 0.45, `fill="#2a3618" font-weight="700"`); }

  // rota adları
  for (const ro of a.rotalar) { const p = ro.pts[Math.floor(ro.pts.length / 2)]; if (icinde(p)) s += yazi(p[0], p[1] + f * 0.5, ro.ad + (ro.oneri ? " (öneri)" : ""), f * 0.4, `fill="${renk.rota}" font-weight="700"`, "middle"); }

  // alan adları
  for (const l of a.alanlar) {
    if ((l.tur === "koru" || l.tur === "cayir") && !secenek.bolge) continue;
    if (l.tur === "koru" && (l.pts[2][0] - l.pts[0][0]) > 300) continue;
    const pts = l.pts || l.cizgiW; const k = sinirKutusu(pts); const c = [(k[0] + k[2]) / 2, (k[1] + k[3]) / 2];
    if (l.alta || !icinde(c)) continue;
    if ((k[2] - k[0]) < f * 2.2 && !secenek.bolge) continue;
    s += yazi(c[0], c[1], l.ad, f * 0.55, `font-style="italic" fill="#3c4a2a"`, "middle");
  }

  // yol adları (döndürülmüş; ortadaki küçük kutuyla denetlenir)
  for (const y of a.yollar) {
    if (y.sinif === "patika" && !secenek.bolge) continue;
    const olc = yolOlcer(y.pts); if (olc.toplam < f * 5) continue;
    const { p, t } = olc.at(olc.toplam * 0.5); if (!icinde(p)) continue;
    const b = f * 0.42, kk = [p[0] - b * 1.5, p[1] - b * 0.6, p[0] + b * 1.5, p[1] + b * 0.6];
    if (!yerlestir(kk)) continue;
    let ang = (Math.atan2(-t[1], t[0]) * 180) / Math.PI; if (ang > 90) ang -= 180; if (ang < -90) ang += 180;
    s += `<text x="${p[0].toFixed(1)}" y="${(-p[1]).toFixed(1)}" font-size="${b.toFixed(1)}" text-anchor="middle" dominant-baseline="central" transform="rotate(${ang.toFixed(1)} ${p[0].toFixed(1)} ${(-p[1]).toFixed(1)})" fill="#6a5434" font-weight="600" paint-order="stroke" stroke="#fff8e8" stroke-width="${(f * 0.1).toFixed(2)}">${y.ad}</text>`;
  }
  return s;
}

export { sinirKutusu, kimlik, yolOlcer };
