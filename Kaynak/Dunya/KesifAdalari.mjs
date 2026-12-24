// Keşif adalarının tasarımı (Oturum 40): Twisty Canyon ve Sunny Lagoon elle dizilir, Rookstone Fort'a müzik köşesi eklenir,
// Windmill Knoll'un bahçesi, yolları ve ağaçları düzeltilir.
// Zincirin son adımıdır: PlanCiz → VillaPlaniUygula → BolgePlaniUygula → PropAyikla → EsyaKurallari → MeydanPark → KesifAdalari
// Tek başına yeniden çalıştırılabilir: Twisty ile Sunny'yi baştan yazar, Rookstone ile Windmill'de yalnız kendi eklediğini yeniler;
// ana adalara ve adacıklara dokunmaz.
// Koordinatlar ada merkezine göre metredir (x doğu, z kuzey); yaw 0 kuzey, 90 doğu. Kanyonun ve lagünün biçimi AraziUret.py'dedir.
// Arazi değişirse önce: YukseklikHaritasi.py -- "Twisty Canyon,Sunny Lagoon,Windmill Knoll". Çalıştırma: node KesifAdalari.mjs

import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { katalog } from "./evBilgi.mjs";
import { yukseklikOku, uzak, ara, yerel, yonu, yawu, kutuKose } from "./Koyucu.mjs";

const kok = path.dirname(fileURLToPath(import.meta.url));
const oku = (ad) => JSON.parse(fs.readFileSync(path.join(kok, ad), "utf8"));
const plan = oku("Yerlestirme.json"), yer = oku("Yerlesim_Uretilen.json");
const rapor = [], uyari = [];

// ==================== Geometri ====================

const birim = (a, b) => { const l = uzak(a, b) || 1; return [(b[0] - a[0]) / l, (b[1] - a[1]) / l]; };
const cember = (m, r, aci) => [m[0] + Math.cos((aci * Math.PI) / 180) * r, m[1] + Math.sin((aci * Math.PI) / 180) * r];   // 0 doğu, 90 kuzey
const karma = (x, z) => { const s = Math.sin(x * 12.9898 + z * 78.233) * 43758.5453; return s - Math.floor(s); };
const bakis = (a, b) => yawu(birim(a, b));   // a'daki modelin önü b'ye bakar
function icinde(p, P) {
  let ic = false;
  for (let i = 0, j = P.length - 1; i < P.length; j = i++) if (P[i][1] > p[1] !== P[j][1] > p[1] && p[0] < ((P[j][0] - P[i][0]) * (p[1] - P[i][1])) / (P[j][1] - P[i][1]) + P[i][0]) ic = !ic;
  return ic;
}
function parcaUzak(p, a, b) { const dx = b[0] - a[0], dz = b[1] - a[1], L = dx * dx + dz * dz, t = L ? Math.max(0, Math.min(1, ((p[0] - a[0]) * dx + (p[1] - a[1]) * dz) / L)) : 0; return uzak(p, [a[0] + dx * t, a[1] + dz * t]); }
const cizgiUzak = (p, N) => { let m = 1e9; for (let i = 0; i < N.length - 1; i++) m = Math.min(m, parcaUzak(p, N[i], N[i + 1])); return m; };
function cokgenUzak(A, B) {
  if (A.some((p) => icinde(p, B)) || B.some((p) => icinde(p, A))) return 0;
  let m = 1e9; for (const [P, Q] of [[A, B], [B, A]]) for (const p of P) for (let i = 0; i < Q.length; i++) m = Math.min(m, parcaUzak(p, Q[i], Q[(i + 1) % Q.length])); return m;
}
const zikzak = (N, adim = 4) => {   // köşeleri yumuşatılmış çizgi
  const P = [];
  for (let i = 0; i < N.length - 1; i++) {
    const a = N[i - 1] || N[i], b = N[i], c = N[i + 1], d = N[i + 2] || c, n = Math.max(2, Math.round(uzak(b, c) / adim));
    for (let k = 0; k < n; k++) { const t = k / n, f = (j) => 0.5 * (2 * b[j] + (c[j] - a[j]) * t + (2 * a[j] - 5 * b[j] + 4 * c[j] - d[j]) * t * t + (3 * b[j] - a[j] - 3 * c[j] + d[j]) * t * t * t); P.push([f(0), f(1)]); }
  }
  P.push(N[N.length - 1]); return P;
};

// ==================== Ada: bir keşif adasının dizilimi ====================

// yan yana durması doğal olan takımlar: aralarında sıkışma aranmaz
const TAKIM = [/^(HasirSemsiye|Sezlong|PiknikSepeti)/, /^(KampAtesi|Tabure|DevrikKutuk)/, /^(PlajBari|Tabure)/, /^(Battaniye|NotaSehpasi|Fici|Tabure|AdacikFeneri)/, /^(Fici|EskiSandik|Bavul)/];
const YUMUSAK = /^(KuruCali|Agav|Cali0|CicekObek|KanyonKayasi04|KucukKaya04|Palmiye|Kamis|Battaniye|PiknikSepeti|Kova|KumKalesi)/;   // içinden geçilir, üstünden adımlanır ya da ince gövdeli

const DIK_GOMULUR = /^(Yaprak|KanyonKayasi|Kaktus|KuruAgac|Palmiye|LonePalm|TasYigini|KucukKaya|KiyiTasi)/;
const EGIM_YATAR = /^(KuruCali|Agav|Cali0|CicekObek|KanyonKayasi0[14]|KucukKaya|KiyiTasi|TasObegi|DevrikKutuk|KirikSutun)/;

class Ada {
  constructor(ad, merkez) { Object.assign(this, { ad, m: merkez, R: [], bos: [], yollar: [], H: yukseklikOku(ad), Y: yer.adalar.find((q) => q.ad === ad) }); }
  d(p) { return [p[0] + this.m[0], p[1] + this.m[1]]; }
  y(p) { return this.H.y(...this.d(p)); }
  egim(p, r = 1.5) { return this.H.egim(...this.d(p), r); }
  // boş kalacak daire: termik, konma yeri, toplanabilir ve görev yeri
  bosluk(p, r, neden) { this.bos.push({ p, r, neden }); }
  koy(tur, model, p, yaw = 0, a = {}) {
    if (!katalog[model]) throw new Error("Katalogda yok: " + model);
    // yamaçtaki küçük kaya ve çalı yamaca yatar: altı havada kalmaz
    if (!a.kural && EGIM_YATAR.test(model) && this.egim(p, 1.2) > 7 && this.egim(p, 1.6) < (model === "KanyonKayasi01" ? 22 : 38)) a = { ...a, kural: "yatik" };
    const o = a.olcek ?? 1, K = katalog[model];
    if (!a.kural && DIK_GOMULUR.test(model)) {   // yamaçta dik duran kaya, kaktüs ve ağaç: alçak yanı havada kalmasın diye gömülür
      const acik = this.y(p) - Math.min(...kutuKose(p, yaw, K.taban, o * 0.85).map((c) => this.y(c))) + K.y[0] * o;
      if (acik > 0.04) a = { ...a, ek: { ...(a.ek || {}), gom: +Math.min(acik + 0.06, 0.5 * K.y[1] * o).toFixed(2) } };
    }
    const w = this.d(p), r = [model, +w[0].toFixed(2), +(a.y ?? this.y(p)).toFixed(2), +w[1].toFixed(2), +(((yaw % 360) + 360) % 360).toFixed(1), +(a.olcek ?? 1).toFixed(2), a.kural || "zemin", { ...(a.ek || {}), tasarim: a.tasarim || this.ad }];
    this.R.push({ r, tur, p, serbest: a.serbest, obek: a.obek, k: kutuKose(p, yaw, tur === "Agaclar" ? katalog[model].taban : katalog[model].kutu, r[5]) }); return r;
  }
  patika(ad, N, genislik = 2.2) {
    const P = zikzak(N); this.yollar.push({ ad, P, genislik });
    return { ad, sinif: "patika", genislik, kaldirim: 0, sivri: true, noktalar: P.map((p) => this.d(p).map((v) => +v.toFixed(1))) };
  }
  // öbek: parçalar tek tek yazılır: [model, sağ, ileri, ölçek, yaw?]; öbek bir bütün olarak döner
  // öbeğin büyük kayaları ya birbirine yaslanır ya da arasından leylek geçer: 1 m'den dar aralık kapanır; kaktüs ve ağaç kayadan en az 1,1 m açılır
  obek(tur, p, yaw, L, buyut = 1) {
    const kayalar = [], dar = /Lagoon/.test(this.ad) ? 0.68 : 0.95;   // yuvarlak kaya kutusunu doldurmaz: yaslanma kutunun içinden ölçülür
    for (let [model, a, b, olcek = 1, y = karma(p[0] + a * 7, p[1] + b * 3) * 360] of L) {
      a *= buyut; b *= buyut; olcek *= /Kaya|Tas/.test(model) ? buyut : 1 + (buyut - 1) * 0.3;
      const t = /^(Kaktus|Agav|KuruCali|Cali|CicekObek)/.test(model) ? "Bitki" : /^(KuruAgac|Palmiye|LonePalm)/.test(model) ? "Agaclar" : tur;
      let q = yerel(p, yaw, a, b); const kati = !YUMUSAK.test(model);
      const kaya = t === "Kaya", kose = (o) => kutuKose(q, yaw + y, katalog[model].kutu, olcek * o);
      if (kati) for (let i = 0; i < 16; i++) {   // tam kutuyla ölçülen aralık 1,1 m'den darsa: kaya yaslanır (iç kutular değer), ötekiler uzaklaşır
        const tam = kose(1), ic = kose(dar), e = kayalar.map((v) => ({ v, u: cokgenUzak(v.tam, tam), i: cokgenUzak(v.ic, ic) })).filter((v) => v.u < 1.1 && (!kaya || v.i > 0)).sort((c, d) => c.u - d.u)[0];
        if (!e) break;
        const d = birim(q, e.v.p), adim = kaya ? Math.min(e.i, 0.5) + 0.05 : -Math.max(0.25, 1.15 - e.u); q = [q[0] + d[0] * adim, q[1] + d[1] * adim];
      }
      this.koy(t, model, q, yaw + y, { olcek, obek: p });
      if (kati) kayalar.push({ p: q, tam: kose(1), ic: kose(dar) });
    }
  }
  // palmiye korusu: gövdeler arası en az 2,8 m, düzensiz; dibinde bir iki çalı ve çiçek
  koru(p, adet, tohum) {
    let s = tohum * 7919 + 13; const r = () => { s = (s * 16807) % 2147483647; return s / 2147483647; }, G = [];
    for (let i = 0; i < 200 && G.length < adet; i++) {
      const a = r() * 6.283, d = Math.sqrt(r()) * (2.4 + adet * 1.25), q = [p[0] + Math.cos(a) * d, p[1] + Math.sin(a) * d * 0.75];
      if (G.some((g) => uzak(g, q) < 2.8) || this.egim(q, 2) > 16 || this.y(q) < 1.4 || !this.uyar("Palmiye01", q)) continue;
      G.push(q); this.koy("Agaclar", r() < 0.12 ? "Palmiye04" : ["Palmiye01", "Palmiye02", "Palmiye03"][Math.floor(r() * 3)], q, r() * 360, { olcek: 0.85 + r() * 0.3 });
    }
    for (let i = 0, k = 0; i < 40 && k < 1 + adet / 3; i++) {
      const a = r() * 6.283, d = 2 + r() * (2 + adet), q = [p[0] + Math.cos(a) * d, p[1] + Math.sin(a) * d], t = r(), m = t < 0.4 ? "Cali01" : t < 0.7 ? "Cali02" : ["CicekObekSari01", "CicekObekKirmizi01", "CicekObekMor01"][Math.floor(r() * 3)];
      if (this.y(q) < 2 || !this.uyar(m, q, 1, 0.5)) continue;
      this.koy("Bitki", m, q, r() * 360, { olcek: 0.8 + r() * 0.4 }); k++;
    }
  }
  // seyrek serpinti: gürültünün yüksek olduğu yerde 2-4'lü küçük kümeler; düzenli aralık oluşmaz
  serp(P, adet, tohum, uygun, sec) {
    let s = tohum, n = 0; const r = () => { s = (s * 16807) % 2147483647; return s / 2147483647; };
    const x = P.map((p) => p[0]), z = P.map((p) => p[1]), kume = [];
    for (let i = 0; i < 4000 && n < adet; i++) {
      const c = [Math.min(...x) + r() * (Math.max(...x) - Math.min(...x)), Math.min(...z) + r() * (Math.max(...z) - Math.min(...z))];
      if (!icinde(c, P) || kume.some((q) => uzak(q, c) < 9 + 17 * karma(...q)) || !uygun(c)) continue;
      let k = 1 + Math.floor(r() * 3.6), kondu = 0;
      for (let j = 0; j < k * 3 && kondu < k; j++) {
        const p = j ? [c[0] + (r() - 0.5) * 7, c[1] + (r() - 0.5) * 7] : c, [tur, model, o] = sec(r(), kondu);
        if (!uygun(p) || !this.uyar(model, p, o)) continue;
        this.koy(tur, model, p, r() * 360, { olcek: o }); kondu++; n++;
      }
      if (kondu) kume.push(c);
    }
    return n;
  }
  uyar(model, p, o = 1, pay = 1.05) {
    const k = kutuKose(p, 0, katalog[model].taban, o);
    return !this.bos.some((b) => uzak(b.p, p) < b.r + 1) && !this.yollar.some((w) => cizgiUzak(p, w.P) < w.genislik / 2 + 1.6) && !this.R.some((q) => uzak(q.p, p) < 14 && cokgenUzak(q.k, k) < pay);
  }
  denetle() {
    const kati = this.R.filter((q) => q.r[6] !== "ustunde" && q.r[6] !== "deniz");
    for (let i = 0; i < kati.length; i++) for (let j = i + 1; j < kati.length; j++) {
      const a = kati[i], b = kati[j]; if (uzak(a.p, b.p) > 45 || TAKIM.some((t) => t.test(a.r[0]) && t.test(b.r[0]))) continue;
      const u = cokgenUzak(a.k, b.k), yum = YUMUSAK.test(a.r[0]) || YUMUSAK.test(b.r[0]);
      if ((a.serbest && a.serbest === b.serbest) || (u === 0 && a.obek && a.obek === b.obek && a.tur === "Kaya" && b.tur === "Kaya")) continue;   // birbirine yaslanan kayalar
      if (u === 0 && !(yum && a.tur !== "Sokak" && b.tur !== "Sokak")) uyari.push(`${this.ad}: ${a.r[0]} ${a.p.map((v) => v.toFixed(1))} İÇ İÇE ${b.r[0]} ${b.p.map((v) => v.toFixed(1))}`);
      else if (!yum && u > 0.15 && u < 1) uyari.push(`${this.ad}: ${a.r[0]} ${a.p.map((v) => v.toFixed(1))} ↔ ${b.r[0]} ${b.p.map((v) => v.toFixed(1))} ${u.toFixed(2)} m`);
    }
    for (const q of kati) {
      if (["sabit", "bina"].includes(q.r[6])) continue;
      if (DIK_GOMULUR.test(q.r[0]) && q.r[6] === "zemin") {   // dik duran kaya: alçak yanı yere değer, yüksek yanı duvara gömülebilir
        const dip = q.k.map((c) => [q.p[0] + (c[0] - q.p[0]) * 0.85, q.p[1] + (c[1] - q.p[1]) * 0.85]).map((c) => this.y(c)), acik = this.y(q.p) - (q.r[7].gom || 0) + katalog[q.r[0]].y[0] * q.r[5] - Math.min(...dip);
        if (acik > 0.1) uyari.push(`${this.ad}: ${q.r[0]} ${q.p.map((v) => v.toFixed(1))} alçak yanı ${acik.toFixed(2)} m havada`);
        if (this.y(q.p) + katalog[q.r[0]].y[1] * q.r[5] < Math.max(...dip) - 6) uyari.push(`${this.ad}: ${q.r[0]} ${q.p.map((v) => v.toFixed(1))} duvara çok gömülü`);
        for (const w of this.yollar) if (cizgiUzak(q.p, w.P) < w.genislik / 2 + (/KanyonKayasi0[123]|Yigin/.test(q.r[0]) ? 2.5 : 0.7)) uyari.push(`${this.ad}: ${q.r[0]} ${q.p.map((v) => v.toFixed(1))} yolun dibinde (${w.ad})`);
        for (const b of this.bos) if (uzak(q.p, b.p) < b.r) uyari.push(`${this.ad}: ${q.r[0]} ${q.p.map((v) => v.toFixed(1))} boş kalacak yerde (${b.neden})`);
        continue;
      }
      const Y = q.k.map((c) => this.y(c)), fark = Math.max(...Y) - Math.min(...Y), en = Math.max(uzak(q.k[0], q.k[1]), uzak(q.k[1], q.k[2]));
      const pay = /Kaya|Tas|Kaktus/.test(q.r[0]) ? 0.55 * en : q.r[6] === "yatik" ? 0.62 * en : q.tur === "Bitki" ? 0.45 * en : /Semsiye|YonDirek|Tunek|CopKutusu/.test(q.r[0]) ? 9 : 0.35;
      if (fark > pay && !q.serbest) uyari.push(`${this.ad}: ${q.r[0]} ${q.p.map((v) => v.toFixed(1))} eğimli yerde, köşeler arası ${fark.toFixed(2)} m`);
      for (const w of this.yollar) if (cizgiUzak(q.p, w.P) < w.genislik / 2 + 0.3) uyari.push(`${this.ad}: ${q.r[0]} ${q.p.map((v) => v.toFixed(1))} yolda (${w.ad})`);
      for (const b of this.bos) if (uzak(q.p, b.p) < b.r) uyari.push(`${this.ad}: ${q.r[0]} ${q.p.map((v) => v.toFixed(1))} boş kalacak yerde (${b.neden})`);
    }
  }
  yaz(sil) {
    const G = plan.adalar[this.ad]; sil(G); let u = 0;
    for (const { r, tur } of this.R) { (G[`Ada/${tur}`] ??= []).push(r); u += katalog[r[0]].ucgen; }
    for (const g of Object.keys(G)) if (!G[g].length) delete G[g];
    this.denetle(); const say = {}; for (const { tur } of this.R) say[tur] = (say[tur] || 0) + 1;
    rapor.push(`${this.ad}: ${this.R.length} parça, ${(u / 1000).toFixed(0)} bin üçgen ${JSON.stringify(say)}`);
  }
}
const hepsiniSil = (G) => { for (const g of Object.keys(G)) delete G[g]; };

// ==================== Twisty Canyon ====================

{
  const A = new Ada("Twisty Canyon", [-3130, -1190]), Y = A.Y;
  const kz = (x) => 76 * Math.sin(x / 84) + 24 * Math.sin(x / 34), CIZGI = []; for (let x = -345; x <= 345; x += 3) CIZGI.push([x, kz(x)]);
  // kanyonun orta çizgisinden yana uzaklık: K(x, +kuzey / -güney, ileri)
  const K = (x, u, ileri = 0) => { const t = birim([x - 2, kz(x - 2)], [x + 2, kz(x + 2)]); return [x - t[1] * u + t[0] * ileri, kz(x) + t[0] * u + t[1] * ileri]; };
  // duvarın başladığı yer: tabandan 1,4 m yükselen ilk nokta (orta çizgiden uzaklık)
  const dip = (x, yan) => { for (let u = 9; u < 44; u += 0.25) if (A.y(K(x, yan * u)) > 4.4) return u; return 44; };
  const akis = (x) => yawu(birim([x - 2, kz(x - 2)], [x + 2, kz(x + 2)]));

  // ---------- düz yerler, simgeler, patikalar ----------
  const kamp = [-112, -6], yikinti = [98, 176], E1 = [-190, 138], E2 = [142, 160], E3 = [172, -130];
  Y.duzler = [[kamp, 13, 9], [yikinti, 13, 17], [E1, 10, 20], [E2, 10, 20], [E3, 10, 20]].map(([p, r, sev]) => { const w = A.d(p); return { x: w[0], z: w[1], r, sev }; });   // sev: düzlükten yamaca geçiş boyu
  const kemerYaw = akis(0);
  A.koy("Yapilar", "ArchRock01", [0, 0], kemerYaw, { kural: "sabit", y: A.y([0, 0]) - 0.35, ek: { ad: "Arch Rock" }, serbest: "kemer" });
  for (const [m, p, yaw] of [["EchoRock01", E1, 350], ["EchoRock02", E2, 20], ["EchoRock01", E3, 330]]) { A.koy("Yapilar", m, p, yaw, { kural: "bina", ek: { ad: "Echo Rock" } }); }
  Y.yapilar = [["Arch Rock", "kemer", "ArchRock01", [0, 0], kemerYaw, 54, 25], ["Echo Rock", "kaya", "EchoRock01", E1, 350, 16, 12], ["Echo Rock", "kaya", "EchoRock02", E2, 20, 15, 12], ["Echo Rock", "kaya", "EchoRock01", E3, 330, 16, 12]]
    .map(([ad, tur, model, p, yaw, w, d]) => ({ ad, tur, model, x: A.d(p)[0], z: A.d(p)[1], yaw: +yaw.toFixed(1), w, d, oneri: false }));
  Y.yollar = [A.patika("Rim Trail", [[-103, -3], [-84, 6], [-62, 22], [-44, 48], [-24, 84], [6, 116], [44, 134], [74, 150], [89, 165]]), A.patika("Echo Trail", [[-118, 2], [-131, 28], [-150, 62], [-164, 98], [-180, 126]])];
  const NOKTA = { "Mesa termiği": [-60, 140], "Canyon Rally": [-288, 8], "Echo Rocks 1": E1, "Echo Rocks 2": E2, "Echo Rocks 3": E3, "Kemer kaya": K(-24, -9), "Kanyon ağzı": K(-268, 12), "Mesa": [118, -66] };
  for (const n of Y.noktalar) if (NOKTA[n.ad]) { const w = A.d(NOKTA[n.ad]); n.x = +w[0].toFixed(1); n.z = +w[1].toFixed(1); }
  Y.alanlar.find((q) => q.tur === "kanyon").noktalar = [...CIZGI.map((p, i) => K(p[0], 20)), ...CIZGI.map((p) => K(p[0], -20)).reverse()].map((p) => A.d(p).map((v) => +v.toFixed(1)));
  A.bosluk([-60, 140], 25, "termik"); A.bosluk([-288, 8], 8, "batı ağzında konma yeri"); A.bosluk(K(-24, -9), 2.5, "kartpostal"); A.bosluk(K(-268, 12), 2, "kartpostal"); A.bosluk([118, -66], 8, "mesa tepesinde konma yeri");
  for (const x of [-196, -92, -34, 128, 212]) A.bosluk(K(x, { "-196": 26, "-92": -26, "-34": 26, 128: 26, 212: -26 }[x]), 3.2, "konma rafı");

  // ---------- kanyonun içi: kayalar hep duvar dibinde, ortada en az 20 m boş uçuş hattı ----------
  const k1 = "KanyonKayasi01", k2 = "KanyonKayasi02", k3 = "KanyonKayasi03", k4 = "KanyonKayasi04", c1 = "KuruCali01", c2 = "KuruCali02", ag = "Agav01", ka = "Kaktus01";
  // batı ağzı: iki kapı kayası, yön direği
  A.obek("Kaya", [-285, 40], 321, [[k3, 0, 0, 1.5, 20], [k2, 0.8, -8, 1.3, 80], [k4, -5.6, -3.4, 1.2], [k1, -0.4, 7.4, 1.1, 60], [c1, -5, 3.6, 1.1]]);
  A.obek("Kaya", [-280, -33], 118, [[k2, 0, 0, 1.7, 130], [k1, -0.6, 7.2, 1.3, 200], [k4, -5.2, 4.2, 1.3], [k4, -4.9, -2.6, 0.9], [ag, -5.4, 1, 1.1]]);
  A.koy("Sokak", "YonDirek01", [-301, -8], 80);
  // duvar dibi öbekleri: x, yan (+ kuzey), parçalar (sağ: duvara doğru)
  const DIP = [
    [-250, -1, [[k3, 0.8, 0, 1.0], [k4, -3.2, 3.2, 1.1], [c2, -1.2, -4.6, 1.2]]],
    [-222, 1, [[k2, 0.6, 0, 1.0], [k1, -0.4, 5.6, 0.9], [k4, -4.4, 0.4, 1], [ag, -2.4, 2.8, 1.1]]],
    [-168, 1, [[k1, 0.4, 0, 1.35], [k4, -2.6, 3.4, 0.9], [ka, -2, -3.8, 1.1]]],
    [-146, -1, [[k3, 1, 0, 0.9], [k1, 0.4, 6, 0.8], [c1, -2.6, 3, 1]]],
    [-112, 1, [[ag, 0, 0, 1.2], [ag, -1.6, 1.7, 0.8], [k4, -1, -2.4, 1.2]]],
    [-74, 1, [[k2, 0.8, 0, 1.25], [k1, 0, -6.4, 1.1], [k4, -3.4, 2.8, 1.1], [c2, -2.4, -3.4, 1]]],
    [-58, -1, [[k1, 0.6, 0, 1], [c1, -1.8, 2.8, 1.2], [k4, -1.4, -3, 0.9]]],
    [33, 1, [[k1, 0.6, 0, 1.2], [k4, -2.4, -3, 1.2], [ag, -1.6, 3.2, 1]]],
    [48, -1, [[k3, 1.2, 0, 1.05], [k2, 1.4, 7, 0.9], [k4, -2.6, 3.8, 1]]],
    [146, -1, [[k1, 0.8, 0, 1.4], [k4, -2, 4, 1.1], [ka, -1.6, -4, 1], [ag, -2.6, 1.2, 0.9]]],
    [168, 1, [[k3, 1, 0, 0.95], [k4, -3, -3.4, 1.2], [c2, -1.6, 4.4, 1.1]]],
    [196, -1, [[c1, 0, 0, 1.2], [ag, -1.4, 2, 1], [k4, 0.2, -2.6, 1]]],
    [240, 1, [[k2, 0.8, 0, 1.15], [k1, 0.2, 6, 1], [k4, -2.8, -3, 1.1]]],
    [262, -1, [[k1, 0.6, 0, 1.2], [k4, -2.2, -3.2, 1], [c2, -1.6, 3.6, 1.2]]],
    [-236, 1, [[c1, 0, 0, 1.2], [k4, -2.6, 2.4, 1.3], [ag, -1.4, -1.8, 1]]],
    [-198, -1, [[k1, 0.6, 0, 1.1], [ag, -2, 2.6, 1.2], [k4, -1.6, -3, 1]]],
    [-128, -1, [[c2, 0, 0, 1.3], [k4, -1.4, -2.2, 1.2]]],
    [-94, 1, [[k3, 1, 0, 0.8], [c1, -2.6, 3.4, 1.1], [k4, -2.4, -3, 1]]],
    [-30, -1, [[k2, 0.8, 0, 0.9], [k4, -2.4, 2.4, 1.1], [ag, -1.8, -2.6, 1]]],
    [118, -1, [[c1, 0, 0, 1.2], [ag, -3, 2.4, 1.1], [k4, 0.6, -2.4, 1.1]]],
    [148, 1, [[k1, 0.6, 0, 0.9], [ag, -1.8, 2.4, 1.1]]],
    [186, 1, [[k2, 0.8, 0, 1.0], [k4, -2.4, -2.6, 1.2], [c1, -1.6, 3, 1]]],
    [222, 1, [[ag, 0, 0, 1.3], [ag, -1.2, 1.9, 0.9], [k4, 0.4, -2.2, 1.2]]],
    [240, -1, [[k3, 1, 0, 0.85], [k4, -2.6, 2.8, 1], [ka, -2, -4.6, 1.1]]],
  ];
  for (const [x, yan, L] of DIP) A.obek("Kaya", K(x, yan * (dip(x, yan) - 1.8)), akis(x) + (yan > 0 ? 180 : 0), L, 1.25);
  // doğu ağzı
  A.obek("Kaya", [270, 41], 324, [[k3, 0, 0, 1.3], [k4, -4.6, 3, 1.2], [k1, 0.4, 7.6, 1.1], [ag, -4.2, -2.6, 1]]);
  A.obek("Kaya", [277, -27], 146, [[k2, 0, 0, 1.4], [k4, -4, 3.4, 1.1], [c1, -3.6, -3, 1.1]]);
  // geniş viraj: kuru göl; kıyısında devrik kütük, kuru ağaç ve kaktüsler, ortası boş
  A.koy("Kaya", "DevrikKutuk01", K(86, 13.6), akis(86) + 100, {});
  A.koy("Agaclar", "KuruAgac01", K(104, 17.5), 40, { olcek: 1.1 });
  A.obek("Kaya", K(108, -(dip(108, -1) - 4.4)), akis(108), [[ka, 0, 0, 1.25], [ka, -0.8, 3.8, 0.9], [k4, 1.8, -2.4, 1.2], [ag, -3.6, 0.6, 1]]);
  A.obek("Kaya", K(74, dip(74, 1) - 2), akis(74) + 180, [[k1, 0.6, 0, 1], [k4, -2.4, 2.6, 0.9], [c2, -1.6, -2.8, 1]]);
  // konma raflarının dibinde küçük bir işaret, önü boş
  for (const [x, u, L] of [[-196, 29.5, [[k4, -7, 0, 1.1], [c2, 6.4, 0.4, 0.9]]], [-92, 29.5, [[ag, -8, 0, 0.9], [k4, 8.6, 0.4, 1.2]]], [-34, 29.2, [[k4, 5.6, 0, 1]]], [128, 29.5, [[c1, -8, 0, 0.9], [k4, 7.4, 0.2, 1.1]]], [212, 29.3, [[ag, 7, 0, 0.9]]]]) {
    const yan = { "-196": 1, "-92": -1, "-34": 1, 128: 1, 212: -1 }[x], o = K(x, yan * u);
    for (const [m, ileri, geri, olcek] of L) { const p = K(x, yan * (u + geri), ileri); A.koy(m === k4 ? "Kaya" : "Bitki", m, p, karma(...p) * 360, { olcek, serbest: "raf" + x }); }
  }

  // ---------- Hoopla'nın kampı: kanyonun kuzey kenarında, çadır ve dürbün kanyona bakar ----------
  {
    const c = kamp, v = K(-112, 0), g = birim(c, v), sag = [-g[1], g[0]], P = (a, b) => [c[0] + sag[0] * a + g[0] * b, c[1] + sag[1] * a + g[1] * b];   // a: yana, b: kanyona doğru
    A.koy("Sokak", "KampAtesi01", P(0, 0), 25);
    A.koy("Sokak", "KampCadiri01", P(-4.6, -4.4), bakis(P(-4.6, -4.4), P(0.4, 1.6)), { kural: "yatik" });
    A.koy("Sokak", "DevrikKutuk01", P(4.3, -1.2), bakis(P(4.3, -1.2), P(0, 0)), { olcek: 0.8, kural: "yatik" });
    A.koy("Sokak", "Tabure01", P(-1.4, 1.9), 30); A.koy("Sokak", "Tabure01", P(0.9, 2), 200);
    A.koy("Sokak", "Durbun01", P(1.5, 9.2), yawu(g));
    A.koy("Sokak", "EskiSandik01", P(-8.4, -3.2), bakis(P(-8.4, -3.2), P(0, 0))); A.koy("Sokak", "Fici01", P(-8.7, -2.2), 0); A.koy("Sokak", "Bavul01", P(-8.1, -4.1), 70);
    A.koy("Sokak", "YonDirek01", P(9.4, -6.2), 60);
    A.obek("Kaya", P(2.5, -12.5), yawu(g), [[k3, 0, 0, 1.15], [k1, 6, -1.4, 1.2], [k4, 4.2, 1.8, 1.1], [c1, -5, -1.6, 1.2], [ka, -7.6, -0.6, 1.2], [ag, -10.4, 1.6, 1.1]]);
  }

  // ---------- eski gözetleme yıkıntısı: köşe, iki duvar, iki sütun, sandık ----------
  {
    const c = yikinti, q = 24, P = (a, b) => yerel(c, q, a, b);
    A.koy("Harabe", "KumtasiKose01", P(-7, -6), q, { serbest: "yikinti" }); A.koy("Harabe", "KumtasiDuvar01", P(1.6, -6), q, { serbest: "yikinti" }); A.koy("Harabe", "KumtasiDuvar01", P(-7, 2.8), q + 90, { serbest: "yikinti" });
    A.koy("Harabe", "KumtasiSutun01", P(5.6, 5.4), 40); A.koy("Harabe", "KumtasiSutun01", P(-1.2, 7), 190);
    A.koy("Harabe", "EskiSandik01", P(-0.6, -1.4), q + 20, {}); A.koy("Kaya", k4, P(8.6, -3.4), 70, { olcek: 1.3 }); A.koy("Kaya", k4, P(9.4, -1.6), 200, { olcek: 0.9 });
    A.obek("Bitki", P(3.6, 9.4), q, [[ag, 0, 0, 1.1], [c1, 2.6, 0.8, 1.1]]); A.obek("Bitki", P(-10.6, 7.4), q, [[ka, 0, 0, 1.2], [ag, 1.4, 1.8, 0.9]]);
  }

  // ---------- düzlükteki kaya adaları ----------
  const OBEK = [
    // kuzey yanı
    [[-238, 66], 30, [[k3, 0, 0, 1.7], [k2, 7.4, 3.6, 1.3], [k1, -6.6, 4.4, 1.2], [k4, 3.4, -6.2, 1.3], [k4, -5.2, -4.4, 1], [ka, 9.4, -2.8, 1.2], [c1, -8.6, -1.4, 1.2], [ag, 1.6, 7.6, 1.1]]],
    [[-112, 190], 110, [[k2, 0, 0, 1.55], [k1, 5.8, -2.6, 1.3], [k4, -3.8, -3.6, 1.2], [ag, 3, 4.4, 1.2], [ag, 5, 3.6, 0.8], [c2, -4.8, 2, 1.1]]],
    [[14, 172], 200, [[k1, 0, 0, 1.6], [k4, 4, 2, 1.2], [k4, -3.8, -1.8, 0.9], ["KuruAgac02", -1.4, 4.6, 1.1], [c1, 3.2, -3.4, 1]]],
    [[-214, 8], 65, [[k1, 0, 0, 1.3], [ka, 3.8, 2.4, 1.3], [ka, 5, -1.6, 0.9], [k4, -3.4, 1.8, 1.1], [c2, 0.8, 3.4, 1.2]]],
    [[206, 126], 150, [[k1, 0, 0, 1.45], [k4, 3.8, -1.6, 1.2], [k4, -2, 3.6, 1], [ag, -3.6, 0.8, 1.1]]],
    [[62, 122], 20, [[k3, 0, 0, 1.0], [k4, 4.4, 1.6, 1.1], [c1, -4.2, 1.6, 1.1], [ag, -3.4, -2.6, 1]]],
    [[-36, 106], 290, [[k2, 0, 0, 1.2], [k4, 3.2, 2.2, 1.1], [c2, -3, 1.6, 1]]],
    [[-236, 118], 0, [[k1, 0, 0, 1.1], [ag, 2.6, 2.2, 1.1], [c1, -2.6, 1.6, 1]]],
    // güney yanı: ana kaya adası, kaktüslük, mesa dipleri
    [[26, -132], 340, [[k3, 0, 0, 1.8], [k2, 8.6, 2.4, 1.6], [k2, 7.4, 10.4, 0.95], [k1, -7.6, 3.2, 1.3], [k4, -3.4, -7, 1.3], [k4, 4.6, -6.6, 1.1], [ka, -8.4, -2.6, 1.3], [ka, 12.8, -2.4, 1.1], [c1, -3.2, 7.4, 1.2], [ag, 1.2, 8, 1.1]]],
    [[-56, -158], 80, [[k1, 0, 0, 1.6], [k4, 3.8, 2.6, 1], [c1, -3.6, 2.4, 1.2], [c2, -2.6, -3.2, 1.1], [ag, 1.8, -3.6, 1.2]]],
    [[-114, -138], 10, [[k2, 0, 0, 1.1], [k4, 2.8, 2.4, 1], [ka, -4.6, 1.4, 1.2]]],
    [[-226, -112], 220, [[k1, 0, 0, 1.25], [k4, -3.2, 2, 1.2], [ag, 2.8, 2.2, 1.1], [c1, 0.4, -3.4, 1.1]]],
    [[84, -42], 45, [[k1, 0, 0, 1.5], [k4, -3.8, -1.6, 1.3], [k4, 1.4, 3.6, 0.9], [c2, -2.4, 3, 1.1]]],
    [[214, -44], 130, [[k2, 0, 0, 1.65], [k1, -6, 2, 1.2], [k4, 3.8, -3, 1.2], [ka, -2, 6.6, 1.2], [c1, 4.4, 2.6, 1.1]]],
    [[74, 12], 300, [["KuruAgac01", 0, 0, 1.15], [k4, 2.6, 1.6, 1.2], [ag, -2, 2.4, 1], [c2, -2.6, -1.6, 1]]],
    [[254, -92], 15, [[k3, 0, 0, 1.1], [k4, -4.4, 2.2, 1.1], [ag, 4.2, 1.8, 1.2]]],
    [[-162, -118], 260, [[k4, 0, 0, 1.3], [k1, 3.6, 1.2, 1.1], [ag, -2.4, 1.2, 1]]],
    // yalının üstündeki alçak basamaklar
    [[36, -222], 175, [["KuruAgac02", 0, 0, 1.0], [k1, 5, 0.6, 1.2], [k4, 2.4, -2.4, 1], [ag, -2.4, 1.6, 1.2], [ag, -3.8, -0.4, 0.8]]],
    [[82, -216], 160, [[k2, 0, 0, 1.0], [k4, 2.8, 1.6, 1.1], [ka, -4.4, 1, 1.1]]],
    [[-24, 214], 0, [[k1, 0, 0, 1.15], [ag, 2.8, -1.4, 1.1], [c1, -2.8, 0.6, 1.1]]],
  ];
  for (const [p, yaw, L] of OBEK) A.obek("Kaya", p, yaw, L, 1.45);
  // iri kaya kuleleri: uzaktan yer belli eden, üstüne konulan dört küme
  for (const [p, yaw, L] of [
    [[-222, 92], 15, [[k2, 0, 0, 2.6], [k2, 9.6, 2.4, 1.7], [k3, -2.4, 8.6, 1.4], [k4, 5.2, 6.4, 1.6], [ka, 8, -5.2, 1.3], [c1, -7.4, 1.8, 1.3], [ag, 3, -7.4, 1.2]]],
    [[-28, -112], 200, [[k2, 0, 0, 2.3], [k1, 7.6, -1.6, 1.8], [k2, -6.8, 4.6, 1.4], [k4, 3.4, 6.2, 1.5], [ka, -4.2, -6.6, 1.2], [ag, 6.6, 5.2, 1.2]]],
    [[196, -84], 120, [[k2, 0, 0, 2.4], [k3, 9, 1.6, 1.5], [k4, -5.4, 3.4, 1.5], [k4, 3.2, -6.8, 1.2], [c2, 5.4, 7.2, 1.3], [ag, -4.6, -4.4, 1.2]]],
    [[-14, 178], 70, [[k2, 0, 0, 2.1], [k1, -6.6, 2, 1.6], [k4, 4.6, 3.4, 1.5], [ka, 2, -6, 1.2], [c1, -3.4, -5.2, 1.2]]],
  ]) A.obek("Kaya", p, yaw, L);
  // küçük topluluklar: her biri iki kaya, bir kuru ağaç ya da kaktüs ve çalıları
  for (const [i, p] of [[-92, 62], [-166, 34], [-206, 40], [-148, 158], [-74, 180], [36, 152], [118, 122], [178, 176], [206, 150], [-30, 66], [-196, -84], [-138, -100], [-88, -130], [-88, -184], [-8, -176], [62, -92], [62, -158], [100, -120], [142, -112], [158, -40], [156, 2], [206, -8], [236, -44], [214, -106], [92, -8], [136, 6], [-68, -186], [52, -188]].entries()) {
    const t = i % 5, y = karma(...p) * 360, b = 0.9 + karma(p[1], p[0]) * 0.7;
    A.obek("Kaya", p, y, t === 0 ? [[k1, 0, 0, 1.2 * b], [k4, 3.4, 1.6, 1.2], [ka, -3.6, 1.4, 1.2], [c1, 1.2, -3.2, 1.2], [ag, -2.6, -2.8, 1.1]]
      : t === 1 ? [["KuruAgac02", 0, 0, 0.9 * b], [k4, 2.6, 1.4, 1.3], [c2, -2.4, 1.6, 1.2], [c1, -1.2, -2.8, 1], [ag, 2, -2.2, 1.2]]
      : t === 2 ? [[ka, 0, 0, 1.4], [ka, 3.4, 1.8, 1], [ka, -2.6, 3, 1.15], [ag, 1.6, -2.4, 1.2], [k4, -2.8, -1.6, 1.3], [c1, 4.4, -1.8, 1]]
      : t === 3 ? [[k3, 0, 0, 0.9 * b], [k1, 5, 1.4, 0.9], [k4, -4, -1.8, 1.2], [c1, 3.2, -4, 1.2], [c2, -3.2, 3.2, 1.1]]
      : [[ag, 0, 0, 1.4], [ag, 1.8, 1.2, 1], [ag, -1.4, 1.6, 0.8], [c1, 3, -1.4, 1.2], [k4, -2.6, -1.4, 1.4]]);
  }
  // mesaların üstü: kenarda birer kaya ve kuru ağaç, ortası konmak için boş
  A.obek("Kaya", [130, -76], 40, [[k1, 0, 0, 1.2], [ag, -2.8, 1.4, 1.1], [k4, 1, 3.2, 1]]); A.obek("Kaya", [104, -56], 200, [[c1, 0, 0, 1.2], [k4, 1.8, 1, 1.1]]);
  A.obek("Kaya", [-178, -156], 10, [["KuruAgac01", 0, 0, 1.05], [k4, 2.6, -1.4, 1.2], [ag, -2.2, 1.4, 1]]); A.obek("Kaya", [237, 108], 90, [[k1, 0, 0, 1.1], [c2, -2.8, 1, 1.1]]);
  // kaktüslük: güneydoğu düzlüğünde
  A.obek("Bitki", [128, -166], 25, [[ka, 0, 0, 1.4], [ka, 3.6, 2.4, 1.1], [ka, -4.2, 1.6, 1.25], [ka, 1.2, -4.6, 1], [ka, -3.4, -4, 1.3], [ka, 6.6, -2, 1.2], [ag, 2, 5.2, 1.2], [ag, -6.6, -1.6, 1], [c1, 4.8, 6.2, 1.1], [k4, -1.8, 4.8, 1.2]]);
  // Echo Rock'ların 8 m açığında birkaç küçük taş
  for (const [p, a] of [[E1, 200], [E2, 80], [E3, 300]]) { A.koy("Kaya", k4, cember(p, 13.4, a), a, { olcek: 1.2 }); A.koy("Kaya", k4, cember(p, 14.6, a + 13), a * 2, { olcek: 0.8 }); A.koy("Bitki", ag, cember(p, 14, a + 150), a, { olcek: 1.1 }); }

  // ---------- serpinti: yalnız düzlükte, uçurum kenarından ve kanyondan uzak ----------
  // uçuş hattı: orta çizginin 10 m yakınına, kemer dışında, hiçbir katı parça girmez
  for (const q of A.R) if (q.r[0] !== "ArchRock01" && !YUMUSAK.test(q.r[0])) { const u = Math.min(...q.k.map((p) => cizgiUzak(p, CIZGI))); if (u < 10 && A.y(q.p) < 12) uyari.push(`Twisty Canyon: ${q.r[0]} ${q.p.map((v) => v.toFixed(1))} uçuş hattında, ortaya ${u.toFixed(1)} m`); }
  const n = A.serp([[-300, -240], [300, -240], [300, 240], [-300, 240]], 330, 4021, (p) => A.y(p) > 16 && A.egim(p, 4) < 11 && cizgiUzak(p, CIZGI) > 42 && karma(Math.floor(p[0] / 70), Math.floor(p[1] / 60)) > 0.16,
    (r, i) => (r < 0.34 ? ["Bitki", c1, 0.9 + r] : r < 0.6 ? ["Bitki", c2, 0.7 + r] : r < 0.78 ? ["Bitki", ag, 0.35 + r] : r < 0.93 ? ["Kaya", k4, 0.2 + r] : ["Bitki", ka, 0.2 + r]));
  rapor.push(`  serpinti ${n}`);
  A.yaz(hepsiniSil);
  Y.agaclar = A.R.filter((q) => q.tur === "Agaclar").map((q) => ({ tur: "kuru", model: q.r[0], x: q.r[1], z: q.r[3] }));
}

// ==================== Sunny Lagoon ====================

{
  const A = new Ada("Sunny Lagoon", [620, -800]), Y = A.Y, kusO = 0.75;   // şezlong ve benzeri insan eşyası kuşlara göre küçülür
  // lagün kıyısı: x'te kuzeyden güneye inerken yüksekliğin h'ye düştüğü z
  const kiyiZ = (x, h, bas = 125) => { for (let z = bas; z > 40; z -= 0.25) if (A.y([x, z]) < h) return z; return null; };
  const suya = (p) => { const e = 3, g = [A.y([p[0] + e, p[1]]) - A.y([p[0] - e, p[1]]), A.y([p[0], p[1] + e]) - A.y([p[0], p[1] - e])]; return yawu(birim([0, 0], [-g[0], -g[1]])); };   // yokuş aşağı

  // ---------- iskele: güvertesi (1,30 m; korkuluğu 1,86 m) kumla aynı yükseklikte başlar ----------
  const ix = -20, iz = kiyiZ(ix, 1.34), iskele = [ix, iz];
  A.koy("Yapilar", "Iskele40x5", iskele, 180, { kural: "deniz", y: 0, ek: { ad: "Lagoon Pier" }, serbest: "iskele" });
  const tepe = [176, -40];
  A.koy("Agaclar", "LonePalm01", tepe, 25, { ek: { ad: "Lone Palm" } });
  Y.yapilar = [{ ad: "Lone Palm", tur: "agacSimge", model: "LonePalm01", x: A.d(tepe)[0], z: A.d(tepe)[1], yaw: 25, w: 8, d: 8, oneri: false }, { ad: "Lagoon Pier", tur: "iskele", model: "Iskele40x5", x: A.d(iskele)[0], z: +(A.d(iskele)[1] - 20).toFixed(1), yaw: 90, w: 40, d: 5, oneri: false },
    { ad: "Old Wreck", tur: "batik", model: "BatikTekne01", x: A.d([-226, -44])[0], z: A.d([-226, -44])[1], yaw: 118, w: 7, d: 3, oneri: false }];
  const sise = [-222, -18];
  const NOKTA = { "Kumsal termiği": [178, 40], "Balloon Bonanza": [ix, iz + 7], "Message in a Bottle": sise, "Harita 1": [-150, 120], "Harita 2": [160, 105], "Harita 3": [120, -140], "Tek palmiye": [tepe[0] - 9, tepe[1] + 12], "İskele": [ix, iz - 36], "Lagün ağzı": [66, -158] };
  for (const n of Y.noktalar) if (NOKTA[n.ad]) { const w = A.d(NOKTA[n.ad]); n.x = +w[0].toFixed(1); n.z = +w[1].toFixed(1); }
  A.bosluk([178, 40], 25, "termik"); A.bosluk(sise, 4, "şişenin yeri"); A.bosluk([ix, iz + 5], 4.5, "iskelenin başı");
  Y.duzler = []; Y.alanlar = Y.alanlar.filter((q) => q.tur !== "koru");

  // ---------- patikalar ----------
  Y.yollar = [
    A.patika("Dune Path", [[14, 121], [34, 128], [66, 126], [104, 108], [134, 78], [146, 44], [152, 8], [161, -22], [170, -33]], 2.4),
    A.patika("Wreck Path", [[14, 121], [-12, 123.5], [-38, 122.5], [-62, 121], [-88, 122], [-122, 108], [-152, 78], [-174, 40], [-196, 4], [-214, -26], [-220.5, -37]], 2.4),
  ];

  // ---------- kuş plajı ----------
  const bar = [4, 113.5], barY = 205;
  A.koy("Kiyi", "PlajBari01", bar, barY, { kural: "yatik" });
  for (const a of [-1.2, -0.4, 0.4, 1.2]) A.koy("Kiyi", "Tabure01", yerel(bar, barY, a, 2), barY + 180 + a * 20);
  const araba = [-47, 115]; A.koy("Kiyi", "DondurmaArabasi01", araba, 195, { kural: "yatik", olcek: 0.8 });
  // şemsiyeler: kıyıya paralel iki gevşek sıra, aralıklar eşit değil; her şemsiyenin altında suya bakan iki şezlong
  const SEM = [[-76, 7], [-66.5, 12.6], [-57, 6.6], [-38, 8.2], [-3.5, 7.6], [7.5, 10.6], [18, 6.8], [28.5, 10]];
  for (const [i, [x, ic]] of SEM.entries()) {
    const z0 = kiyiZ(x, 0.25); if (z0 === null) { uyari.push("plajda kıyı yok: " + x); continue; }
    const p = [x, z0 + ic], yaw = suya(p) + (karma(x, i) - 0.5) * 14;
    if (uzak(p, bar) < 5.5) { uyari.push(`şemsiye bara yakın ${p}`); }
    A.koy("Kiyi", "HasirSemsiye01", p, i * 53);
    for (const s of [-1, 1]) A.koy("Kiyi", "Sezlong01", yerel(p, yaw, s * 0.62, 0.35), yaw + s * -3, { kural: "yatik", olcek: kusO });
  }
  const kum = (x, ic) => [x, kiyiZ(x, 0.25) + ic];
  A.koy("Kiyi", "KumKalesi02", kum(-49, 3.6), 20); A.koy("Kiyi", "KumKalesi01", kum(-47.2, 4.6), 70); A.koy("Kiyi", "Kova01", kum(-50.6, 4.6), 0, { olcek: 0.7 }); A.koy("Kiyi", "KumKalesi01", kum(12.6, 3.2), 10);
  A.koy("Kiyi", "PiknikSepeti01", kum(-71.5, 9.6), 30, { olcek: 0.8 }); A.koy("Kiyi", "PiknikSepeti02", kum(23.4, 10.6), 120, { olcek: 0.8 });
  A.koy("Kiyi", "CopKutusu01", [10.4, 117.6], 0, { olcek: 0.8 }); A.koy("Kiyi", "YonDirek01", [18.4, 119], 200, { olcek: 0.85 }); A.koy("Kiyi", "TunekDiregi01", [-59, 116.4], 20); A.koy("Kiyi", "TunekDiregi01", [-30, 117], 140);
  // iki sandal kumda, biri iskelede bağlı; lagünde bir yelkenli ve yüzen sal
  A.koy("Kiyi", "Kayik01", kum(-88, 2.4), 205, { kural: "yatik" }); A.koy("Kiyi", "Kayik01", kum(-91.8, 3), 222, { kural: "yatik" });
  A.koy("Tekneler", "SandalKus01", [ix + 4.8, iz - 27], 176, { kural: "deniz", y: 0 }); A.koy("Tekneler", "YelkenliKus01", [52, 6], 232, { kural: "deniz", y: 0 });
  A.koy("Kiyi", "YuzenSal01", [-4, -18], 24, { kural: "deniz", y: 0 });

  // ---------- Lone Palm: tek palmiye, altında denize bakan tek bank ----------
  { const p = [tepe[0] + 3.4, tepe[1] - 3]; A.koy("Sokak", "KusBank01", p, bakis(p, [260, -110])); }
  
  // ---------- batı kıyısı ıssız: eski tekne, kütükler ----------
  A.koy("Kiyi", "BatikTekne01", [-226, -44], 118, { ek: { gom: 0.55 } });   // karnına kadar kuma gömülü
  A.koy("Kiyi", "DevrikKutuk01", [-214, -62], 40, { olcek: 0.8 }); A.koy("Kiyi", "DevrikKutuk01", [-203, -92], 160, { olcek: 0.7 }); A.koy("Kiyi", "EskiSandik01", [-219.6, -47.6], 80);

  // ---------- kanalın ağzı: iki yanda taş yığınları ve şamandıra ----------
  const t1 = "TasYigini01", t2 = "TasObegi01", kk1 = "KucukKaya01", kk2 = "KucukKaya02", kk3 = "KucukKaya03", kk5 = "KucukKaya05", s1 = "KiyiTasi01", s3 = "KiyiTasi03";
  A.obek("Kaya", [-16, -156], 10, [[t1, 0, 0, 1.3], [t2, -4.6, -2.6, 1], [kk3, 1.4, -4.4, 1.2], [kk2, 3.4, 2.4, 1.1], [s1, -1.4, 4, 1]]);
  A.obek("Kaya", [62, -168], 200, [[t1, 0, 0, 1.15], [kk3, 4.6, 2, 1.4], [kk5, -5, 3.4, 1.2], [kk2, 1.6, -4.8, 1]]);
  A.koy("Kiyi", "Samandira01", [8, -238], 0, { kural: "deniz", y: 0 }); A.koy("Kiyi", "Samandira01", [44, -240], 30, { kural: "deniz", y: 0 });

  // ---------- palmiyeler: elle seçilen korular, küme içinde 2-6 ağaç; plaj ve doğu kıyısı açık ----------
  const p1 = "Palmiye01", p2 = "Palmiye02", p3 = "Palmiye03", p4 = "Palmiye04", y1 = "Cali01", y2 = "Cali02", cs = "CicekObekSari01", ck = "CicekObekKirmizi01", cm = "CicekObekMor01";
  const KORU = [
    // kuzeybatı korusu: hamak burada
    [[-104, 132], 15, [[p3, 0, 0, 1.05, 200], [p1, 3.4, 2.8, 1, 60], [p2, -3.6, 1.8, 1, 300], [p4, 1.4, -4, 1, 120], [y1, 4.8, -1.6, 0.9], [cs, -1.6, 3.4, 1], [cs, -0.8, 4.2, 0.8]]],
    [[-128, 134], 80, [[p1, 0, 0, 1.1, 20], [p3, 4.2, -1.4, 0.95, 150], [p2, 1.6, 4.4, 1.05, 260], [y2, -2.6, 2, 1], [kk1, 3.4, 2.2, 1]]],
    [[-146, 100], 200, [[p3, 0, 0, 1, 40], [p2, 3, 2.4, 0.95, 190], [p1, -3.2, 3.2, 1.05, 280], [p4, -1, -3.8, 1, 0], [y1, 2.8, -2.4, 0.9], [ck, -2.6, -0.8, 1]]],
    [[-112, 98], 130, [[p2, 0, 0, 1.05, 30], [p1, 2.6, -2.6, 0.95, 210], [y2, -2.2, 1.6, 1.1]]],
    [[-176, 66], 45, [[p1, 0, 0, 1, 100], [p3, 3.8, 1.6, 1.05, 330], [y1, -2.6, -1.8, 0.9], [kk3, 1.4, -3.6, 1]]],
    // plajın arkası ve kuzey sırtı
    [[-66, 142], 0, [[p3, 0, 0, 1.1, 170], [p2, 3.4, -1.8, 1, 60], [p1, -3, 2.6, 1, 250], [y1, 1.8, 2.6, 1], [cm, -1.8, -1.6, 1]]],
    [[-34, 138], 60, [[p1, 0, 0, 1.05, 90], [p2, 2.4, 3, 0.9, 310]]],
    [[2, 137], 20, [[p3, 0, 0, 1, 210], [p1, -3.8, 1, 0.95, 20], [p4, 2.6, 3.4, 1, 80], [y2, -1.4, -2.4, 1], [cs, 1.6, -1.8, 1]]],
    [[46, 146], 100, [[p2, 0, 0, 1.1, 140], [p3, 3, 2.2, 1, 320], [p1, -1.8, 4.4, 1.05, 40], [y1, 3.4, -1.8, 0.9]]],
    // kuzeydoğu korusu
    [[88, 134], 35, [[p3, 0, 0, 1.1, 10], [p1, 4, -1.2, 1, 130], [p2, -2.8, 3, 1, 230], [p4, 1.4, 4.2, 1, 300], [y2, -2.6, -1.6, 1.1], [ck, 2.4, 1.8, 1], [ck, 3.2, 2.6, 0.8]]],
    [[112, 122], 160, [[p1, 0, 0, 1, 70], [p2, 3.2, 2, 0.95, 180], [p3, -3.6, 2.2, 1.05, 350], [y1, 0.8, -2.8, 1]]],
    [[70, 104], 240, [[p2, 0, 0, 1, 200], [p1, -2.4, -3, 1.05, 100], [y2, 2, -1.2, 1]]],
    [[96, 86], 310, [[p3, 0, 0, 0.95, 60], [p4, 3.4, 1.4, 1, 240], [p1, -1.2, 4, 1, 150], [kk1, 2.4, -2.2, 1.1], [cm, -2, -1.2, 1]]],
    [[122, 56], 20, [[p1, 0, 0, 1.05, 330], [p2, 2.8, -2.2, 1, 90], [y1, -2.2, -1.8, 0.9]]],
    // doğu: tek palmiyeden uzak küçük kümeler
    [[132, 14], 70, [[p2, 0, 0, 1, 280], [p3, 2.6, 2.8, 0.95, 120], [y2, -2, 1.4, 1]]],
    [[112, -72], 110, [[p1, 0, 0, 1, 200], [p2, -3, 2, 1.05, 40], [p4, 2.4, 3, 1, 320], [y1, 1.8, -2.6, 0.9], [cs, -1.4, -2, 1]]],
    [[90, -118], 10, [[p3, 0, 0, 1.05, 100], [p1, 3.6, -1.6, 0.95, 260], [y2, -2.4, 1.2, 1], [kk3, 1.6, 3, 1.1]]],
    // güneybatı
    [[-116, -104], 25, [[p3, 0, 0, 1.1, 300], [p1, 3.8, 1.2, 1, 80], [p2, -2.6, 3.2, 0.95, 190], [p4, -1.6, -3.6, 1, 20], [y1, 2.8, -2.4, 1], [cm, -3, 0.2, 1]]],
    [[-84, -134], 140, [[p1, 0, 0, 1.05, 240], [p2, 3, 2.6, 1, 60], [y2, -2, -1.8, 1.1], [kk1, 2.6, -1.8, 1]]],
    [[-50, -140], 210, [[p2, 0, 0, 1, 110], [p3, -3.2, 1.4, 1, 350], [y1, 1.8, 2.2, 0.9]]],
    [[-146, -62], 330, [[p1, 0, 0, 1, 170], [p3, 2.6, 3.2, 1.05, 30], [y2, -2.2, 0.8, 1], [cs, 1.6, -2, 1]]],
    [[-134, -20], 50, [[p2, 0, 0, 1.05, 220], [y1, 2.4, 1.6, 0.9]]],
    [[-154, 24], 100, [[p3, 0, 0, 1, 140], [p1, 3.2, -2, 1, 310], [p2, -2.4, -2.8, 0.95, 60], [y2, 1.4, 2.4, 1]]],
    // kum adacığı
    [[-63, -33], 0, [[p1, 0, 0, 0.95, 60], [p2, 2.2, 1.8, 0.9, 200], [kk2, -2.6, 0.8, 1]]],
  ];
  for (const [p, yaw, L] of KORU) A.obek("Kaya", p, yaw, L);
  for (const [i, [x, z, n]] of [[140, 104, 5], [122, 92, 3], [70, 88, 3], [104, 62, 4], [156, 78, 3], [116, -14, 3], [100, -40, 2], [132, -88, 4], [84, -92, 4], [108, -108, 2], [-102, -80, 4], [-140, -100, 4], [-66, -108, 3], [-36, -116, 5], [-28, -94, 3], [-118, -134, 3], [-128, -56, 3], [-126, 12, 4], [-132, 46, 3], [-120, 72, 4], [-158, 58, 3], [-190, 74, 3], [26, 144, 4], [-14, 150, 3], [140, 128, 3], [170, 92, 2], [-172, 100, 3], [150, -112, 2], [-164, -92, 2], [64, -128, 3]].entries()) A.koru([x, z], n, i + 3);
  // dış kumsal: rüzgârla gelen kütükler ve taş kümeleri
  for (const [x, z, y, o] of [[222, 58, 70, 0.7], [190, -96, 20, 0.6], [30, 184, 100, 0.7], [-172, 134, 40, 0.6], [-104, -168, 110, 0.7], [104, -168, 60, 0.6]]) A.koy("Kiyi", "DevrikKutuk01", [x, z], y, { olcek: o, kural: "yatik" });
  A.koy("Sokak", "Hamak01", [-116, 122], 60, { olcek: kusO });
  // kıyı taşları ve çimdeki küçük kayalar
  for (const [x, z, q, L] of [[206, 96, 30, [[kk3, 0, 0, 1.2], [kk2, 2.8, 1.2, 1], [s3, -2.8, 1.4, 1]]], [226, -20, 80, [[kk1, 0, 0, 1.2], [s1, 2.8, -1.2, 1.1]]], [168, -128, 200, [[kk5, 0, 0, 1.3], [kk1, 2.6, 1, 1], [kk2, -2.2, 1.6, 0.9], [s1, 0.6, -3, 1]]], [-196, 112, 140, [[kk3, 0, 0, 1.3], [kk1, -2.8, 1.6, 1.1], [s3, 2.4, 2.4, 1]]], [-160, -138, 60, [[kk1, 0, 0, 1.3], [kk5, 2.6, 1.4, 1], [s1, -2.4, -1.4, 1]]], [118, 172, 10, [[kk3, 0, 0, 1.1], [kk2, -2.6, 0.8, 1.1]]], [-60, 186, 100, [[kk1, 0, 0, 1.1], [s3, 2.8, 0.6, 1]]]]) A.obek("Kaya", [x, z], q, L);
  // çimde alçak bitki kümeleri
  const cimde = (p) => A.y(p) > 3 && A.egim(p, 3) < 12 && uzak(p, tepe) > 34;
  const n = A.serp([[-250, -200], [250, -200], [250, 200], [-250, 200]], 150, 977, (p) => cimde(p) && karma(Math.floor(p[0] / 55), Math.floor(p[1] / 55) + 3) > 0.25,
    (r) => (r < 0.3 ? ["Bitki", y1, 0.7 + r] : r < 0.52 ? ["Bitki", y2, 0.6 + r] : r < 0.64 ? ["Bitki", cs, 0.4 + r] : r < 0.76 ? ["Bitki", ck, 0.3 + r] : r < 0.86 ? ["Bitki", cm, 0.2 + r] : ["Kaya", kk2, 0.1 + r]));
  rapor.push(`  serpinti ${n}, iskele başı z ${iz}`);
  A.yaz(hepsiniSil);
  Y.agaclar = A.R.filter((q) => /^Palmiye/.test(q.r[0])).map((q) => ({ tur: "palmiye", model: q.r[0], x: q.r[1], z: q.r[3] }));
  for (const q of A.R) if (/^Palmiye/.test(q.r[0]) && A.y(q.p) < (uzak(q.p, [-62, -34]) < 12 ? 0.7 : 1.3)) uyari.push(`Sunny Lagoon: ${q.r[0]} ${q.p.map((v) => v.toFixed(0))} alçakta, y ${A.y(q.p).toFixed(1)}`);
}

// ==================== Rookstone Fort: kulenin dibinde müzik köşesi ====================

{
  const A = new Ada("Rookstone Fort", [-1750, 1020]), T = "Fort Ghost köşesi", kule = [20, 25], e = { tasarim: T };
  const c = [32.5, 21], y = 100, P = (a, b) => yerel(c, y, a, b);   // kulenin doğu dibi: sırtı kuleye, yüzü denize
  A.koy("Harabe", "Battaniye01", P(0, 0), y + 90, { ...e, kural: "yatik" }); A.koy("Harabe", "NotaSehpasi01", P(0, 1.5), y + 180, e);
  A.koy("Harabe", "Fici01", P(-1.5, 0.1), 0, e); A.koy("Harabe", "Tabure01", P(1.4, 0.2), y, e); A.koy("Harabe", "MasaLambasi01", P(-1.5, 0.1), 40, { ...e, kural: "ustunde", ek: { ust: 0.92 }, y: A.y(P(-1.5, 0.1)) + 0.92 });
  A.yaz((G) => { for (const g of Object.keys(G)) G[g] = G[g].filter((r) => r[7]?.tasarim !== T); });
  // yıkık köşeye 0,6 m kalan sütun: arasından geçilsin diye batıya kayar
  for (const r of plan.adalar[A.ad]["Ada/Harabe"]) if (r[0] === "KirikSutun01" && uzak([r[1], r[3]], [-1694.55, 1006.55]) < 0.1) { r[1] = -1695.6; r[3] = 1006.2; r[2] = +A.H.y(r[1], r[3]).toFixed(2); }
  // iskeleden gelen yol dış kapının ayağına çarpmasın: kapıya dik girer, ortasından geçer
  // yol iskelenin ucunda başlar (hata notu 12, Oturum 44); yön direği yolun başındaki düz yerde durur
  const J = A.Y.yollar.find((q) => q.ad === "Jetty Path").noktalar; if (uzak(J[0], A.d([0, -154])) < 0.3) J.splice(0, 3, ...[[0, -156.2], [-0.2, -153.4], [-2, -151.2], [-5, -150.4], [-9, -149.6]].map((p) => A.d(p)));
  for (const r of plan.adalar[A.ad]["Ada/Sokak"]) if (r[0] === "YonDirek01" && uzak([r[1], r[3]], A.d([-2.4, -148])) < 1) { [r[1], r[3]] = A.d([3.4, -151.6]); r[2] = 1.4; }
  const i = J.findIndex((n) => uzak(n, A.d([-65.7, -105])) < 0.3);
  J.splice(i + 1, J.length, ...[[-63.6, -101.6], [-60, -100], [-55.6, -99.7], [-52.2, -98.9], [-49.4, -97], [-46.2, -93.8]].map((p) => A.d(p)));
  for (const L of Object.values(plan.adalar[A.ad])) for (const r of L) if (["zemin", "yatik", "bina"].includes(r[6]) && uzak([r[1], r[3]], A.d([-52, -97])) < 26) r[2] = +A.H.y(r[1], r[3]).toFixed(2);
}

// ==================== Windmill Knoll: değirmenci bahçesi, yol uçları, korular ====================

{
  const A = new Ada("Windmill Knoll", [2350, 1180]), Y = A.Y, T = "Windmill Knoll düzeni", e = { tasarim: T }, G = plan.adalar[A.ad];
  const ev = [-46, 0], ambar = [-40, -36], yaw = 80, B = (a, b) => yerel(ev, yaw, a, b);   // bahçe eve göre: a sağ (güney), b ileri (kapının önü, doğu)
  const p0 = (r) => [r[1] - A.m[0], r[3] - A.m[1]], yakin = (r, L, d = 1.5) => L.some((q) => uzak(p0(r), q) < d);

  // boşta duran tarla duvarları, kopuk bahçe çiti, seyir terasının dışında kalan banklar, ikinci yön direği ve düzenli aralıklı ağaçlar kalkar
  G["Ada/Citler"] = []; G["Ada/Agaclar"] = [];
  for (const g of Object.keys(G)) G[g] = G[g].filter((r) => r[7]?.tasarim !== T && r[0] !== "Merdiven01"   // merdiven yuvarlak gövdeye yaslanamıyor, boşlukta duruyordu
    && !(r[0] === "Bank01" && yakin(r, [[-30, 168], [14, 46], [-12, 48]])) && !(r[0] === "YonDirek01" && yakin(r, [[18, 38]]))
    && !(g === "Ada/Bahce" && /^(Masa01|Sandalye0|CamasirIpi|LahanaSirasi|DomatesSirasi)/.test(r[0]) && uzak(p0(r), ev) < 20));

  // evin ve ambarın düzlüğü yamaca yumuşak iner (sev: geçiş boyu); yollar kapıya kadar gelir
  for (const y of Y.yapilar) { if (y.ad === "Miller's House") y.sev = 27; if (y.ad === "Grain Shed") y.sev = 24; }
  const uc = (ad, p) => { const N = Y.yollar.find((q) => q.ad === ad).noktalar, w = A.d(p).map((v) => +v.toFixed(1)); if (uzak(N[N.length - 1], w) > 0.3) N.push(w); };
  uc("Mill Yard", B(0, 5.6)); uc("Shed Path", yerel(ambar, yaw, 0, 5.4));
  for (const y of Y.yollar) A.yollar.push({ ad: y.ad, P: y.noktalar.map((n) => [n[0] - A.m[0], n[1] - A.m[1]]), genislik: y.genislik });

  // bahçe: dört yanı kapalı çit, yolun girdiği yerde açıklık
  const cit = (a, b) => { const L = uzak(a, b), n = Math.max(1, Math.round(L / 4)), y = bakis(a, b) + 90, en = +(L / n / 4).toFixed(3); for (let i = 0; i < n; i++) A.koy("Citler", "CitAhsap01", ara(a, b, (i + 0.5) / n), y, { ...e, kural: "egik", ek: { en }, serbest: "cit" }); };
  const s = -11.5, g = 13, o = 9.5, k = -11;
  cit(B(-1.9, o), B(s, o)); cit(B(s, o), B(s, k)); cit(B(s, k), B(g, k)); cit(B(g, k), B(g, o)); cit(B(g, o), B(2.3, o));
  A.koy("Bahce", "CamasirIpi01", B(-3, -8), yaw, e);
  for (const [m, b] of [["LahanaSirasi01", -4], ["LahanaSirasi01", -5.9], ["DomatesSirasi01", -8]]) A.koy("Bahce", m, B(9.4, b), yaw, e);
  const masa = B(9.6, 3); A.koy("Bahce", "Masa01", masa, yaw, { ...e, serbest: "masa" });
  for (const t of [-1, 1]) A.koy("Bahce", "Sandalye01", yerel(masa, yaw, t * 0.85, 0), yaw - t * 90, { ...e, serbest: "masa" });

  // çimde kalan eşya: çitin ve yolun üstündeki çiçek ve taş kalkar; küçük kayalar hep aynı model olmaz
  const citler = A.R.filter((q) => q.tur === "Citler").map((q) => q.p);
  for (const g of ["Ada/Bitki", "Ada/Kaya"]) G[g] = G[g].filter((r) => !citler.some((q) => uzak(q, p0(r)) < 2.6) && !A.yollar.some((w) => cizgiUzak(p0(r), w.P) < w.genislik / 2 + 0.7));
  for (const r of G["Ada/Kaya"]) if (r[0] === "KucukKaya01") { const t = karma(r[1], r[3]); if (t > 0.45) r[0] = t > 0.8 ? "KucukKaya03" : t > 0.62 ? "KucukKaya02" : "KucukKaya05"; }

  // ---------- korular: sık küçük topluluklar, aralarında açık çayır; değirmenin rüzgârı, termik, bayraklar ve seyir terası açık ----------
  A.bosluk([0, 30], 40, "değirmen"); A.bosluk([-90, 100], 20, "tepe termiği"); A.bosluk([-40, 178], 16, "terasın manzarası"); A.bosluk([-150, 49], 7, "arı kovanları");
  for (const b of [[-160, -100], [140, 120], [170, -80], [10, 165]]) A.bosluk(b, 12, "bayrak");
  const engel = Object.entries(G).filter(([g]) => !/Bitki|Agaclar/.test(g)).flatMap(([, L]) => L).map((r) => ({ p: p0(r), k: kutuKose(p0(r), r[4], katalog[r[0]].kutu, r[5]) }));
  const tarla = Y.alanlar.filter((q) => q.tur === "tarla").map((q) => q.noktalar.map((n) => [n[0] - A.m[0], n[1] - A.m[1]]));
  const agacOlur = (m, p, o) => A.y(p) > 2.6 && A.uyar(m, p, o) && !tarla.some((P) => icinde(p, P) || cizgiUzak(p, [...P, P[0]]) < 5) && uzak(p, ev) > 19 && uzak(p, ambar) > 11
    && !engel.some((q) => uzak(q.p, p) < 14 && cokgenUzak(q.k, kutuKose(p, 0, katalog[m].taban, o)) < 1.1);
  const AGAC = [["Yaprak01", 0.36], ["Yaprak02", 0.72], ["Yaprak03", 0.86], ["Yaprak04", 1.01]], eksik = [];
  const agac = (p, m, o, y) => A.koy("Agaclar", m, p, y, { ...e, olcek: o });
  for (const [i, [x, z, n]] of [[-152, 102, 9], [-114, 136, 5], [-66, 140, 4], [-186, 66, 6], [-196, -8, 6], [-148, -24, 4], [-106, -42, 7], [-68, -52, 3], [-8, -64, 6], [6, -128, 4], [-66, 44, 5], [62, -32, 5], [172, 8, 8],
    [202, 54, 5], [146, 66, 6], [174, 98, 4], [102, 134, 7], [46, 112, 5], [32, 76, 2], [198, -50, 4], [148, -24, 3], [-108, 26, 3]].entries()) {
    let t = i * 7919 + 101; const r = () => { t = (t * 16807) % 2147483647; return t / 2147483647; }, K = []; r();
    for (let j = 0; j < 300 && K.length < n; j++) {
      const a = r() * 6.283, d = Math.sqrt(r()) * (3 + n * 1.55), p = [x + Math.cos(a) * d * 1.15, z + Math.sin(a) * d * 0.85], u = r(), [m] = AGAC.find((q) => u < q[1]), o = 0.85 + r() * 0.35;
      if (K.some((q) => uzak(q.p, p) < (m === "Yaprak03" || q.m === "Yaprak03" ? 6.6 : 4.8)) || !agacOlur(m, p, o)) continue;
      K.push({ p, m }); agac(p, m, +o.toFixed(2), r() * 360);
    }
    if (K.length < n) eksik.push(`${x},${z}: ${K.length}/${n}`);
  }
  for (const [x, z, m, o, y] of [[-76, -6, "Yaprak03", 1, 40], [36, 6, "Yaprak01", 1.1, 200], [90, 14, "Yaprak03", 0.95, 120], [-34, 92, "Yaprak02", 1.1, 300], [16, 128, "Yaprak03", 1, 10], [98, -8, "Yaprak01", 1, 80], [114, 88, "Yaprak02", 1.05, 160], [-54, 166, "Yaprak01", 1, 250], [-24, 172, "Yaprak02", 0.95, 30], [-206, 34, "Yaprak03", 0.9, 90]])
    if (agacOlur(m, [x, z], o)) agac([x, z], m, o, y); else eksik.push(`tek ${x},${z}`);
  // arı kovanlarının çevresinde çiçek
  for (const [i, m] of ["CicekObekMor01", "CicekObekSari01", "CicekObekBeyaz01", "CicekObekKirmizi01", "CicekObekMor01", "CicekObekSari01", "CicekObekMor01", "CicekObekBeyaz01", "CicekObekSari01"].entries()) A.koy("Bitki", m, cember([-150, 49.4], 2.6 + 3.2 * karma(i, 5), i * 40 + 22 * karma(i, 9)), i * 77, { ...e, olcek: 0.9 + 0.3 * karma(i, 2) });

  A.bos = []; A.yaz(() => {});
  for (const g of Object.keys(G)) for (const r of G[g]) if (["zemin", "egik", "yatik", "bina"].includes(r[6])) r[2] = +A.H.y(r[1], r[3]).toFixed(2);   // arazi değişti: yükseklikler yenilenir
  Y.agaclar = G["Ada/Agaclar"].map((r) => ({ tur: "yaprak", model: r[0], x: r[1], z: r[3] }));
  rapor.push(`  koru: ${Y.agaclar.length} ağaç${eksik.length ? ", eksik " + eksik.join(" | ") : ""}`);
}

// ==================== Yaz ====================

fs.writeFileSync(path.join(kok, "Yerlestirme.json"), JSON.stringify(plan).replace(/\],\[/g, "],\n["));
fs.writeFileSync(path.join(kok, "Yerlesim_Uretilen.json"), JSON.stringify(yer));
console.log(rapor.join("\n") + (uyari.length ? `\n\nBAK (${uyari.length}):\n` + [...new Set(uyari)].join("\n") : "\n\nSıkışma ve çakışma yok"));
