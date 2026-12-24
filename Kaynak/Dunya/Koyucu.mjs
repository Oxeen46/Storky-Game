// Eşya koyucu: bir modeli plana koymadan önce çakışmayı, yolu, suyu, kıyıyı, eğimi ve boş kalması gereken yerleri denetler.
// Yön: yaw Unity Y derecesi; model +Z'ye (ön) bakar. Yerel koordinat: a = modelin sağı, b = modelin önü.
import fs from "node:fs";
import path from "node:path";
import zlib from "node:zlib";
import { fileURLToPath } from "node:url";
import { katalog } from "./evBilgi.mjs";

const KL = path.dirname(fileURLToPath(import.meta.url));

// ---------- Yön ve şekil ----------
export const yonu = yaw => { const r = (yaw * Math.PI) / 180; return [Math.sin(r), Math.cos(r)]; };
export const yawu = v => ((Math.atan2(v[0], v[1]) * 180) / Math.PI + 360) % 360;
export const yerel = (m, yaw, a, b) => { const [s, c] = yonu(yaw); return [m[0] + c * a + s * b, m[1] - s * a + c * b]; };
// Görev eşyaları şimdilik konmuyor; görevler yapılırken açılır (Safa, Oturum 35)
export const GOREV_KAPALI = new Set(["PipBayragi01", "AdresSaksi01", "AdresBalik01", "AdresCan01", "Sise01", "EskiCizme01", "LuciaTablosu01", "SusIpi01", "CamasirIpi01", "DomatesSaksisi01", "DomatesSaksisi02", "Ucurtma01", "BalonKirmizi01", "BalonSari01", "BalonMavi01"]);
export const gorevKapali = (kat, model) => /Gorev$/.test(kat) && GOREV_KAPALI.has(model);
// Katalogda "kullanilmaz" işaretli modeller dünyaya konmaz (prop ayıklama, Oturum 36)
// Tek tek buğday ve ayçiçeği öbekleri projeden çıktı ama tarlanın ham verisidir: zincirin sonunda TarlaBirlestir bloğa çevirir (Oturum 44)
export const tarlaHam = model => /^(Bugday0|Aycicegi01)/.test(model);
export const kullanilmaz = model => !!katalog[model]?.kullanilmaz && !tarlaHam(model);
export const uzak = (p, q) => Math.hypot(p[0] - q[0], p[1] - q[1]);
export const ara = (p, q, t) => [p[0] + (q[0] - p[0]) * t, p[1] + (q[1] - p[1]) * t];
export const kutuKose = (m, yaw, k, o = 1) => [[k[0], k[1]], [k[2], k[1]], [k[2], k[3]], [k[0], k[3]]].map(([a, b]) => yerel(m, yaw, a * o, b * o));

function ayrik(A, B, pay) {
  for (const P of [A, B]) for (let i = 0; i < P.length; i++) {
    const a = P[i], b = P[(i + 1) % P.length], n = [b[1] - a[1], a[0] - b[0]], l = Math.hypot(...n); if (l < 1e-6) continue;
    let a0 = 1e9, a1 = -1e9, b0 = 1e9, b1 = -1e9;
    for (const q of A) { const t = (q[0] * n[0] + q[1] * n[1]) / l; a0 = Math.min(a0, t); a1 = Math.max(a1, t); }
    for (const q of B) { const t = (q[0] * n[0] + q[1] * n[1]) / l; b0 = Math.min(b0, t); b1 = Math.max(b1, t); }
    if (a1 + pay <= b0 || b1 + pay <= a0) return true;
  }
  return false;
}

// ---------- Yükseklik haritası ----------
const YF = path.join(KL, "Yukseklik.json");
const harita = fs.existsSync(YF) ? JSON.parse(fs.readFileSync(YF, "utf8")) : null;
export const kopruKotu = ad => harita?.kopruler[ad] ?? 0;
export function yukseklikOku(adAd) {
  const h = harita?.adalar[adAd]; if (!h) return { y: () => 1, egim: () => 0, goller: [] };
  const b = zlib.inflateSync(Buffer.from(h.veri, "base64")), v = new Int16Array(b.buffer, b.byteOffset, b.length / 2), A = harita.adim;
  const y = (x, z) => {
    const i = Math.max(0, Math.min(h.nx - 2, (x - h.x0) / A)), j = Math.max(0, Math.min(h.nz - 2, (z - h.z0) / A)), a = Math.floor(i), c = Math.floor(j), u = i - a, w = j - c, k = c * h.nx + a;
    return ((v[k] * (1 - u) + v[k + 1] * u) * (1 - w) + (v[k + h.nx] * (1 - u) + v[k + h.nx + 1] * u) * w) / 100;
  };
  const egim = (x, z, r = 1.5) => (Math.atan(Math.hypot(y(x + r, z) - y(x - r, z), y(x, z + r) - y(x, z - r)) / (2 * r)) * 180) / Math.PI;
  return { y, egim, goller: h.goller };
}

// ---------- Koyucu ----------
export class Koyucu {
  constructor(G) {
    this.G = G; this.h = yukseklikOku(G.adAd); this.gruplar = {}; this.red = {}; this.olmadi = [];
    const { Izgara } = G.arac;
    this.kati = new Izgara(12); this.sacak = new Izgara(25); this.bos = new Izgara(25);
  }
  bolge(p) { const i = this.G.bolgeAt(p), b = this.G.ana?.harita.bolgeler[i]; return b ? b.ad : "Ada"; }
  kutu(pts, pay = 0) { const b = this.G.arac.sinirKutusu(pts); return [b[0] - pay, b[1] - pay, b[2] + pay, b[3] + pay]; }
  katiEkle(pts, ad) { pts.ad = ad; this.kati.ekle(this.kutu(pts), pts); }
  // boş kalacak yer: daire (görev noktası, kapı) ya da çokgen (kapı yolu); tur "alcak" ise yalnız yüksek eşya giremez
  bosDaire(p, r, tur = "hep") { const o = { p, r, tur }; this.bos.ekle([p[0] - r, p[1] - r, p[0] + r, p[1] + r], o); }
  bosCokgen(pts, tur = "hep") { this.bos.ekle(this.kutu(pts), { pts, tur }); }
  bosMu(pts, yuksek) {
    const { icindeMi, parcaUzaklik } = this.G.arac;
    for (const o of this.bos.sorgu(this.kutu(pts))) {
      if (o.tur === "alcak" && !yuksek) continue;
      if (o.pts ? !ayrik(pts, o.pts, 0) : icindeMi(o.p, pts) || pts.some((a, i) => parcaUzaklik(o.p, a, pts[(i + 1) % pts.length]) < o.r)) return false;
    }
    return true;
  }
  // kaydet: denetimsiz yaz
  yaz(kat, model, p, yaw, o = {}) {
    if (gorevKapali(kat, model) || kullanilmaz(model)) return null;
    if (!katalog[model]) throw new Error("Katalogda yok: " + model);
    const g = o.grup || this.bolge(p), ad = `${g}/${kat}`, kural = o.kural || "zemin";
    const y = o.y ?? (kural === "deniz" ? 0 : this.h.y(p[0], p[1]) + (o.ust || 0));
    const ek = { ...(o.ek || {}) }; if (o.ust) ek.ust = +o.ust.toFixed(2);
    const s = [model, +p[0].toFixed(2), +y.toFixed(2), +p[1].toFixed(2), +(((yaw % 360) + 360) % 360).toFixed(1), +(o.olcek || 1).toFixed(2), kural];
    if (Object.keys(ek).length) s.push(ek);
    (this.gruplar[ad] ||= []).push(s);
    return s;
  }
  // koy: denetler, uygunsa yazar. Dönüş: satır ya da null
  koy(kat, model, p, yaw = 0, o = {}) {
    if (gorevKapali(kat, model) || kullanilmaz(model)) return null;
    const k = katalog[model]; if (!k) throw new Error("Katalogda yok: " + model);
    const G = this.G, olc = o.olcek || 1, pts = kutuKose(p, yaw, o.taban || k.taban || k.kutu, olc), yuksek = k.y[1] * olc > 2.6;
    const red = n => { this.red[n] = (this.red[n] || 0) + 1; return null; };
    if (!o.zor) {
      if (!o.su) {
        if (!G.karadaMi(p, o.kiyi ?? 1.5)) return red("kıyı");
        if (pts.some(q => this.h.y(q[0], q[1]) < (o.enAzY ?? 0.35))) return red("su");
        if (G.nehir && !o.nehirde && pts.some(q => G.arac.cizgiUzaklik(q, G.nehir) < 12.2)) return red("nehir");
        if (this.h.egim(p[0], p[1], 2) > (o.egim ?? 20)) return red("eğim");
      }
      const yp = o.yol ?? 0.25;
      if ([p, ...pts].some(q => G.yolaUzaklik(q) < yp)) return red("yol");
      if (!o.bosaGirer && !this.bosMu(pts, yuksek)) return red("boş alan");
      const pay = o.pay ?? 0.15;
      for (const b of this.kati.sorgu(this.kutu(pts, pay))) if (!ayrik(pts, b, pay)) return red("çakışma");
      // ağaç ve yüksek eşya saçağa girmesin
      if (yuksek && !o.duvarda) { const t = kutuKose(p, yaw, k.kutu, olc * 0.9); for (const b of this.sacak.sorgu(this.kutu(t))) if (!ayrik(t, b, 0)) return red("saçak"); }
    }
    if (!o.hayalet) this.katiEkle(pts, model);
    return this.yaz(kat, model, p, yaw, o);
  }
  // yakında ilk uygun yere koy (elle verilen yerler için); olmazsa raporla
  yakin(kat, model, p, yaw = 0, o = {}) {
    if (gorevKapali(kat, model) || kullanilmaz(model)) return null;
    for (let r = 0; r <= (o.ara ?? 5); r += 0.5) for (let i = 0; i < (r ? 10 : 1); i++) {
      const a = (i / 10) * 6.2832 + r, s = this.koy(kat, model, [p[0] + Math.cos(a) * r, p[1] + Math.sin(a) * r], yaw, o); if (s) return s;
    }
    this.olmadi.push(`${model} @ ${p.map(v => v.toFixed(0))}${o.not ? " (" + o.not + ")" : ""}`); return null;
  }
}
