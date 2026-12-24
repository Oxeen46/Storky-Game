// Eşya yerleşim kuralları (Oturum 39, DuzeltmePlani "K"): iki ana adada her eşya bir kuralla durur.
// Zincirin son adımıdır: PlanCiz → VillaPlaniUygula → BolgePlaniUygula → PropAyikla → EsyaKurallari
// Aralıklar tahminle değil, prefab'ların gerçek çarpışmasıyla ölçülür (CarpismaIzi.json; Unity menüsü
// "Storky/Dunya/Carpisma izlerini yaz" üretir, çarpışma ya da model değişince yenilenir).
// Kurallar sırayla:
//   1 sıra evler      0,2–1 m'lik boşluk kapanır (ev en çok %12 genişler), leylek araya sıkışmaz
//   2 kaldırılanlar   havuz, kırmızı kutu (meydan dışında), aynı yere iki kez konan ağaç
//   3 korular         ızgara bozulur: öbekler ve açıklıklar (meyve bahçesi ve zeytinlik sıra kalır)
//   4 konut çitleri   parsel başına kesintisiz; komşuyla tek çit; evle arası dar kalıyorsa çit evin arka köşesine bağlanır
//   5 alan çitleri    park, meyve bahçesi, zeytinlik: demir çit; girişte kemer, üstünde alanın adı
//   6 taş basamak     yalnızca dik patikada, en az iki tanesi art arda
//   7 sokak lambaları yol boyunca 30 m arayla iki yanda sırayla; kol yola bakar
//   8 aralık          kalan her eşya komşularından en az 1 m uzak ya da bitişik; uygun yer yoksa kalkar
// Çalıştırma: node EsyaKurallari.mjs

import fs from "fs";
import path from "path";
import { katalog } from "./evBilgi.mjs";
import { yukseklikOku } from "./Koyucu.mjs";

const kok = path.dirname(new URL(import.meta.url).pathname.replace(/^\/(\w:)/, "$1"));
const oku = (ad) => JSON.parse(fs.readFileSync(path.join(kok, ad), "utf8"));
const plan = oku("Yerlestirme.json"), yer = oku("Yerlesim_Uretilen.json"), izler = oku("CarpismaIzi.json");
const ANA = process.env.ADA ? [process.env.ADA] : ["Featherby Isle", "Villamar"];

// ==================== Ayarlar ====================

const DAR = 1.05, BITISIK = 0.12;          // iki katı eşya arası ya en az DAR ya en çok BITISIK (m)
const LEYLEK_BANDI = [0.2, 1.9];           // leyleğin gövdesinin geçtiği yükseklik; üstteki saçak sıkıştırmaz
const ALCAK = 0.6;                         // bundan alçak eşya sıkıştırmaz
const LAMBA_ARA = 30, KAVSAK_PAY = 9;
const AGAC = /^(Yaprak|Kiraz|Elma|Limon|Portakal|Incir|Nar0|Zeytin0|Cam0|Selvi|Fistik|KucukAgac|Palmiye|BuyukAgac|YasliZeytin|Cinar|Hus0|Sogut)/;
const ALAN_CITI = new Set(["park", "meyve", "zeytinlik"]);

// ==================== Geometri ====================

const uzak = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]);
const ara = (a, b, t) => [a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t];
const birim = (a, b) => { const l = uzak(a, b) || 1; return [(b[0] - a[0]) / l, (b[1] - a[1]) / l]; };
const xYonu = (d) => (Math.atan2(-d[1], d[0]) * 180) / Math.PI;    // modelin +X'i d boyunca
const bakis = (d) => (Math.atan2(d[0], d[1]) * 180) / Math.PI;     // modelin önü d'ye bakar
const yuvarla = (v, n = 2) => +v.toFixed(n);
const aci = (y) => yuvarla(((y % 360) + 360) % 360, 1);
const karma = (x, z) => { const s = Math.sin(x * 12.9898 + z * 78.233) * 43758.5453; return s - Math.floor(s); };

function icinde(p, P) {
    let ic = false;
    for (let i = 0, j = P.length - 1; i < P.length; j = i++) {
        const [xi, zi] = P[i], [xj, zj] = P[j];
        if (zi > p[1] !== zj > p[1] && p[0] < ((xj - xi) * (p[1] - zi)) / (zj - zi) + xi) ic = !ic;
    }
    return ic;
}
function parcaNokta(p, a, b) {
    const dx = b[0] - a[0], dz = b[1] - a[1], L = dx * dx + dz * dz;
    const t = L ? Math.max(0, Math.min(1, ((p[0] - a[0]) * dx + (p[1] - a[1]) * dz) / L)) : 0;
    return [a[0] + dx * t, a[1] + dz * t];
}
const parcaUzak = (p, a, b) => uzak(p, parcaNokta(p, a, b));
const yon3 = (a, b, c) => (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]);
const kesisir = (a, b, c, d) => yon3(a, b, c) * yon3(a, b, d) < 0 && yon3(c, d, a) * yon3(c, d, b) < 0;
const parcaParca = (a, b, c, d) => (kesisir(a, b, c, d) ? 0 : Math.min(parcaUzak(a, c, d), parcaUzak(b, c, d), parcaUzak(c, a, b), parcaUzak(d, a, b)));
function cizgiYakin(p, N) {
    let en = { u: 1e9 }, top = 0;
    for (let i = 0; i < N.length - 1; i++) {
        const q = parcaNokta(p, N[i], N[i + 1]), u = uzak(p, q);
        if (u < en.u) en = { u, q, yon: birim(N[i], N[i + 1]), s: top + uzak(N[i], q) };
        top += uzak(N[i], N[i + 1]);
    }
    return en;
}
const boy = (N) => N.slice(1).reduce((t, p, i) => t + uzak(p, N[i]), 0);
function boyunca(N, s) {
    for (let i = 0; i < N.length - 1; i++) {
        const L = uzak(N[i], N[i + 1]);
        if (s <= L || i === N.length - 2) return { q: ara(N[i], N[i + 1], Math.min(1, s / (L || 1))), yon: birim(N[i], N[i + 1]) };
        s -= L;
    }
}

// ==================== Çarpışma izi ====================
// Bir modelin leylek yüksekliğindeki kesiti: parçalar [ax, az, bx, bz] (model ekseninde) ve dolu çokgenler

const izBellek = new Map();
function iz(model) {
    if (izBellek.has(model)) return izBellek.get(model);
    const parca = [], dolu = [];
    let enUst = 0;
    for (const c of izler[model] || []) {
        enUst = Math.max(enUst, c.y[1]);
        if (c.k) { parca.push(...c.k); if (c.k.length) dolu.push(disBukey(c.k.flatMap((s) => [[s[0], s[1]], [s[2], s[3]]]))); continue; }
        if (c.y[1] < LEYLEK_BANDI[0] || c.y[0] > LEYLEK_BANDI[1]) continue;
        c.h.forEach((p, i) => { const q = c.h[(i + 1) % c.h.length]; parca.push([p[0], p[1], q[0], q[1]]); });
        dolu.push(c.h);
    }
    const s = { parca, dolu, kati: parca.length > 0 && enUst >= ALCAK };
    izBellek.set(model, s);
    return s;
}
function disBukey(P) {
    P = [...P].sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    const H = [];
    for (let k = 0; k < 2; k++) {
        const bas = H.length;
        for (const q of P) { while (H.length >= bas + 2 && yon3(H[H.length - 2], H[H.length - 1], q) <= 1e-9) H.pop(); H.push(q); }
        H.pop(); P.reverse();
    }
    return H;
}

class Esya {
    constructor(r, g) { this.r = r; this.g = g; [this.bolge, this.tur] = g.split("/"); this.model = r[0]; }
    get p() { return [this.r[1], this.r[3]]; }
    get o() { return this.r[5]; }
    get ek() { return this.r[7] || {}; }
    donusum(p = this.p, yaw = this.r[4]) {
        const a = (yaw * Math.PI) / 180, c = Math.cos(a), s = Math.sin(a), o = this.o, en = this.ek.en || 1;
        return (u, v) => [p[0] + c * u * o * en + s * v * o, p[1] - s * u * o * en + c * v * o];
    }
    kutu(p, yaw, alan = "kutu") { const k = katalog[this.model]?.[alan] || katalog[this.model]?.kutu || [-0.3, -0.3, 0.3, 0.3], T = this.donusum(p, yaw); return [T(k[0], k[1]), T(k[2], k[1]), T(k[2], k[3]), T(k[0], k[3])]; }
    get yaricap() { const k = katalog[this.model]?.kutu || [0, 0, 1, 1]; return (Math.max(k[2] - k[0], k[3] - k[1]) / 2) * this.o; }   // ağaçta taç
    get erim() { const k = katalog[this.model]?.kutu || [-1, -1, 1, 1]; return Math.hypot(Math.max(-k[0], k[2]) * (this.ek.en || 1), Math.max(-k[1], k[3])) * this.o; }
    get kati() { return iz(this.model).kati; }
    get agac() { return AGAC.test(this.model); }
    get bina() { return this.tur === "Evler" || this.tur === "Yapilar"; }
    sekil(p = this.p, yaw = this.r[4]) {
        const T = this.donusum(p, yaw), S = iz(this.model);
        return { P: S.parca.map((s) => [T(s[0], s[1]), T(s[2], s[3])]), D: S.dolu.map((h) => h.map((q) => T(q[0], q[1]))) };
    }
    get kayitliSekil() { return (this._s ??= this.sekil()); }
    tasi(p, yaw = this.r[4]) { this.r[1] = yuvarla(p[0]); this.r[3] = yuvarla(p[1]); this.r[4] = aci(yaw); this._s = null; this._k = null; }
    get kayitliKutu() { return (this._k ??= this.kutu()); }
}
// iki kesit arası boşluk: 0 değiyor, -1 iç içe
function bosluk(A, B) {
    for (const [X, Y] of [[A, B], [B, A]]) for (const h of X.D) if (Y.P.length && icinde(Y.P[0][0], h)) return -1;
    let en = 1e9;
    for (const a of A.P) for (const b of B.P) { const d = parcaParca(a[0], a[1], b[0], b[1]); if (d < en) { en = d; if (!en) return -1; } }
    return en;
}
function kutuUst(A, B, pay = 0) {   // iki dışbükey çokgen üst üste mi (pay: istenen boşluk)
    for (const P of [A, B]) for (let i = 0; i < P.length; i++) {
        const a = P[i], b = P[(i + 1) % P.length], n = [b[1] - a[1], a[0] - b[0]], l = Math.hypot(...n); if (l < 1e-6) continue;
        let a0 = 1e9, a1 = -1e9, b0 = 1e9, b1 = -1e9;
        for (const q of A) { const t = (q[0] * n[0] + q[1] * n[1]) / l; a0 = Math.min(a0, t); a1 = Math.max(a1, t); }
        for (const q of B) { const t = (q[0] * n[0] + q[1] * n[1]) / l; b0 = Math.min(b0, t); b1 = Math.max(b1, t); }
        if (a1 + pay <= b0 || b1 + pay <= a0) return false;
    }
    return true;
}
const noktaCokgen = (p, P) => (icinde(p, P) ? 0 : Math.min(...P.map((a, i) => parcaUzak(p, a, P[(i + 1) % P.length]))));

class Izgara {
    constructor(h = 10) { this.h = h; this.m = new Map(); }
    *hucre(p, r) { const f = (v) => Math.floor(v / this.h); for (let i = f(p[0] - r); i <= f(p[0] + r); i++) for (let j = f(p[1] - r); j <= f(p[1] + r); j++) yield i * 100003 + j; }
    ekle(e) { e._h = [...this.hucre(e.p, e.erim)]; for (const k of e._h) (this.m.get(k) || this.m.set(k, new Set()).get(k)).add(e); }
    cikar(e) { for (const k of e._h || []) this.m.get(k)?.delete(e); e._h = null; }
    yakin(p, r) { const s = new Set(); for (const k of this.hucre(p, r)) for (const e of this.m.get(k) || []) if (uzak(e.p, p) < r + e.erim) s.add(e); return s; }
}

// ==================== Ada ====================

// iki ada ayrı süreçte aynı anda işlenir (tek başına ~1 dk sürer)
const rapor = [];
if (!process.env.ADA) {
    const { spawn } = await import("child_process"), gecici = (a) => path.join(kok, `_gecici_${a[0]}.json`);
    await Promise.all(ANA.map((a) => new Promise((ol, olmaz) => spawn(process.execPath, [path.join(kok, "EsyaKurallari.mjs")], { env: { ...process.env, ADA: a, CIKTI: gecici(a) }, stdio: "inherit" }).on("exit", (k) => (k ? olmaz(new Error(a + " yarıda kaldı")) : ol())))));
    for (const a of ANA) {
        const s = JSON.parse(fs.readFileSync(gecici(a), "utf8"));
        plan.adalar[a] = s.gruplar; yer.adalar[yer.adalar.findIndex((q) => q.ad === a)].evler = s.evler; rapor.push(...s.rapor); fs.unlinkSync(gecici(a));
    }
    fs.writeFileSync(path.join(kok, "Yerlestirme.json"), JSON.stringify(plan).replace(/\],\[/g, "],\n["));
    fs.writeFileSync(path.join(kok, "Yerlesim_Uretilen.json"), JSON.stringify(yer));
    console.log(rapor.join("\n"));
    process.exit(0);
}
for (const adAd of ANA) {
    const A = yer.adalar.find((a) => a.ad === adAd), H = yukseklikOku(adAd), F = adAd === "Featherby Isle", say = {};
    const not = (k, n = 1) => { say[k] = (say[k] || 0) + n; };
    let L = [];
    for (const [g, rs] of Object.entries(plan.adalar[adAd])) for (const r of rs) L.push(new Esya(r, g));
    const at = (f, ad) => { const n = L.length; L = L.filter((e) => !f(e)); not(ad, n - L.length); };
    const yeni = (g, model, p, yaw, o, kural, ek) => { const e = new Esya([model, yuvarla(p[0]), 0, yuvarla(p[1]), aci(yaw), yuvarla(o, 3), kural, ek], g); L.push(e); return e; };
    const yollar = A.yollar.filter((y) => y.noktalar?.length > 1).map((y) => { const x = y.noktalar.map((q) => q[0]), z = y.noktalar.map((q) => q[1]); return { ...y, gen: y.genislik || 2, k: [Math.min(...x), Math.min(...z), Math.max(...x), Math.max(...z)] }; });
    const genisYol = yollar.filter((y) => y.sinif !== "patika");
    const alanlar = A.alanlar.filter((a) => a.noktalar?.length > 2);
    const alanda = (p, ...tur) => alanlar.some((a) => tur.includes(a.tur) && icinde(p, a.noktalar));
    // yolun kenarından sonra gelen kaldırım: villa sokağında bordür, çim şerit ve kaldırım (AraziUret yolSeritleri ile aynı)
    const villaSokagi = new Set(F ? [] : (A.parseller || []).map((q) => q.yol));
    const kaldirimEk = (y) => (villaSokagi.has(y.ad) ? 3.35 : y.kaldirim ? y.kaldirim + 0.4 : 0);
    const yolPayi = (p, Y = yollar) => { let m = 1e9; for (const y of Y) if (Math.max(y.k[0] - p[0], p[0] - y.k[2], y.k[1] - p[1], p[1] - y.k[3]) - y.gen / 2 < m) m = Math.min(m, cizgiYakin(p, y.noktalar).u - y.gen / 2); return m; };
    // nehir plan çizgisinin iki yanında ~11 m sudur; yükseklik haritası nehir yatağını kuru gösterir
    const plan0 = JSON.parse(fs.readFileSync(path.join(kok, "DunyaPlani.json"), "utf8")).adalar.find((q) => q.ad === adAd);
    const nehir = plan0?.nehir?.map((q) => [q[0] + plan0.merkez[0], q[1] + plan0.merkez[1]]);
    const nehirPayi = (p) => (nehir ? cizgiYakin(p, nehir).u : 1e9);
    const kuru = (p) => H.y(p[0], p[1]) > 0.4 && nehirPayi(p) > 12.5;
    const binalar = () => L.filter((e) => e.bina);

    // ---------- 1 · Sıra evler: dar boşluk kapanır ----------

    const evler = L.filter((e) => e.tur === "Evler"), evG = new Izgara(20);
    for (const e of evler) evG.ekle(e);
    const sirali = /^(KusSiraEv|SiraEv|DukkanliEv|BalikciEvi|KusEvi|VillaEv)/;
    for (let tekrar = 0; tekrar < 3; tekrar++) for (const e of evler) {
        if (!sirali.test(e.model)) continue;
        for (const o of evG.yakin(e.p, e.erim + 1.5)) {
            if (o === e) continue;
            const b = bosluk(e.kayitliSekil, o.kayitliSekil); if (b <= BITISIK || b >= DAR) continue;
            // komşuya bakan yan: ev o yana doğru genişler, öbür yanı yerinde kalır
            const a = (e.r[4] * Math.PI) / 180, sag = [Math.cos(a), -Math.sin(a)], d = [o.p[0] - e.p[0], o.p[1] - e.p[1]], yan = Math.sign(d[0] * sag[0] + d[1] * sag[1]);
            if (Math.abs(d[0] * sag[0] + d[1] * sag[1]) < uzak(e.p, o.p) * 0.6) { not("1 yan yana olmayan dar ev çifti (denetimde kalır)"); continue; }
            const k = katalog[e.model].kutu, en0 = e.ek.en || 1, W = (k[2] - k[0]) * e.o;
            const p0 = e.p, r7 = e.r[7]; let oldu = false;
            for (let x = b - 0.06; x < 1.5 && !oldu; x += 0.06) {
                const en = en0 + x / W; if (en > 1.12) break;
                e.r[7] = { ...(r7 || {}), en: yuvarla(en, 3) };
                e.tasi([p0[0] + (sag[0] * yan * x) / 2, p0[1] + (sag[1] * yan * x) / 2]);
                const b2 = bosluk(e.kayitliSekil, o.kayitliSekil);
                if (b2 <= BITISIK) oldu = true;
            }
            if (!oldu) { e.r[7] = r7; e.tasi(p0); not("1 kapanmayan dar ev aralığı"); continue; }
            const dx = e.p[0] - p0[0], dz = e.p[1] - p0[1], v = A.evler.find((q) => q.model === e.model && uzak([q.x, q.z], p0) < 0.7);
            if (e.r[7]?.kapi) e.r[7].kapi = [yuvarla(e.r[7].kapi[0] + dx), yuvarla(e.r[7].kapi[1] + dz)];
            if (v) { v.x = yuvarla(v.x + dx); v.z = yuvarla(v.z + dz); v.kapiX = yuvarla(v.kapiX + dx); v.kapiZ = yuvarla(v.kapiZ + dz); }
            not("1 komşusuna bitişen ev");
        }
    }

    // ---------- 2 · Kaldırılanlar ----------

    at((e) => e.model === "Havuz01", "2 kalkan havuz");
    at((e) => /^PostaKutusu0[12]$/.test(e.model) && e.tur !== "Bahce" && !alanda(e.p, "meydan"), "2 kalkan kırmızı kutu");
    // parselli evin kutusu yeniden konur (aşağıda), eskileri çıkar
    const parselOf = (e) => A.parseller.find((p) => icinde(e.p, p.noktalar));
    const parselEv = evler.map((e) => ({ e, P: parselOf(e), v: A.evler.find((q) => uzak([q.x, q.z], e.p) < 1) })).filter((o) => o.P && o.v);
    at((e) => e.tur === "Bahce" && /^(PostaKutusu0[12]|KusPostaKutusu01)$/.test(e.model) && parselEv.some((o) => uzak(o.e.p, e.p) < 24), "2 yeri yenilenen posta kutusu");
    at((e) => /^PostaKutusu0[12]$/.test(e.model) && !alanda(e.p, "meydan"), "2 kalkan kırmızı kutu");
    // park girişindeki eski çardaklı kemer ve tabela: yerini isimli demir kemer alır
    const eskiGiris = L.filter((e) => e.model === "Pergola01" && e.tur === "Park");
    at((e) => e.tur === "Park" && (e.model === "Pergola01" || (e.model === "Tabela01" && eskiGiris.some((q) => uzak(q.p, e.p) < 14))), "2 kalkan çardak kemer ve tabela");

    // ---------- 3 · Korular ----------

    const korular = alanlar.filter((a) => a.tur === "koru");
    const sirali3 = alanlar.filter((a) => ["meyve", "zeytinlik", "park"].includes(a.tur));
    const binaPoly = binalar().map((e) => ({ p: e.p, r: e.erim, k: e.kayitliKutu }));
    const koruAgac = L.filter((e) => e.agac && e.tur === "Agaclar" && !e.ek.sebep && korular.some((a) => icinde(e.p, a.noktalar)) && !sirali3.some((a) => icinde(e.p, a.noktalar)));
    const dalga = (x, z) => Math.sin(x / 13 + Math.sin(z / 17) * 1.7) + Math.cos(z / 11 + Math.sin(x / 19) * 1.9);   // yüksek: öbek, alçak: açıklık
    const koruSil = new Set(), yerlesik = [];
    for (const e of koruAgac) {
        const p0 = e.p, y = dalga(...p0);
        if (y < -1.05 && karma(...p0) < 0.75) { koruSil.add(e); continue; }   // açıklık
        // öbeğe doğru kay (dalganın yükseldiği yön) ve biraz saç
        const gx = dalga(p0[0] + 1, p0[1]) - dalga(p0[0] - 1, p0[1]), gz = dalga(p0[0], p0[1] + 1) - dalga(p0[0], p0[1] - 1), gl = Math.hypot(gx, gz) || 1;
        let en = null;
        for (let k = 0; k < 10 && !en; k++) {
            const f = 5 * (1 - k / 12), q = [p0[0] + (gx / gl) * f * karma(p0[1], k + 1) + (karma(p0[0] + k, p0[1]) - 0.5) * 7, p0[1] + (gz / gl) * f * karma(p0[0], k + 2) + (karma(p0[1] + k, p0[0]) - 0.5) * 7];
            if (!korular.some((a) => icinde(q, a.noktalar)) || sirali3.some((a) => icinde(q, a.noktalar)) || yolPayi(q) < 1.8 || !kuru(q) || H.egim(...q) > 26) continue;
            if (yerlesik.some((o) => uzak(o, q) < 3.6) || binaPoly.some((b) => uzak(b.p, q) < b.r + 4)) continue;
            if (A.parseller.some((P) => Math.abs(P.noktalar[0][0] - q[0]) < 70 && noktaCokgen(q, P.noktalar) < e.yaricap + 0.5)) continue;
            en = q;
        }
        if (en) e.tasi(en); else if (yerlesik.some((o) => uzak(o, p0) < 2.6)) { koruSil.add(e); continue; }
        yerlesik.push(e.p);
    }
    at((e) => koruSil.has(e), "3 açıklık için kalkan koru ağacı");
    not("3 doğal dağıtılan koru ağacı", koruAgac.length - koruSil.size);

    // ---------- 4 · Konut çitleri ----------

    at((e) => e.model === "CitAhsap01" && /Arka bahçe çiti/.test(e.ek.sebep || ""), "4 sökülen konut çiti parçası");
    const M = F ? { o: 0.63, modul: 2.52 } : { o: 1, modul: 4 };
    const citler = [];     // yerleşmiş çit parçaları [a, b]
    const binaL = binalar(), binaG = new Izgara(20);
    for (const e of binaL) binaG.ekle(e);
    const eveUzak = (p) => { let m = { u: 1e9 }; for (const e of binaG.yakin(p, 4)) for (const s of e.kayitliSekil.P) { const u = parcaUzak(p, s[0], s[1]); if (u < m.u) m = { u, q: parcaNokta(p, s[0], s[1]), e }; } return m; };
    const evde = (p) => [...binaG.yakin(p, 1)].some((e) => e.kayitliSekil.D.some((h) => icinde(p, h)));
    const citeUzak = (p, yon = null) => { let m = { u: 1e9 }; for (const c of citler) { if (Math.abs(c[0][0] - p[0]) > 60 || Math.abs(c[0][1] - p[1]) > 60) continue; const q = parcaNokta(p, c[0], c[1]), u = uzak(p, q); if (u >= m.u) continue; if (yon) { const d = birim(c[0], c[1]); if (Math.abs(d[0] * yon[0] + d[1] * yon[1]) < 0.85) continue; } m = { u, q, c }; } return m; };
    const YAPIS = 2.4;     // komşu çite bundan yakın paralel giden çit konmaz, uçları ona bağlanır
    const engelli = (p) => yolPayi(p) < 0.35 || !kuru(p);

    // parseller arkada üst üste binebilir: evden bakınca komşunun çitinin arkasında kalan yere ikinci çit çekilmez (hata notu 24, Oturum 44)
    const citArkasi = (p, ev) => citler.some((c) => Math.abs(c[0][0] - p[0]) < 60 && Math.abs(c[0][1] - p[1]) < 60 && kesisir(ev, p, c[0], c[1]));

    // bir kenarı örnekler; yol, su, ev ve zaten çit olan yerler atlanır; kalan parçalar çit olur
    function kenar(a, b, sebep, bolge, ev) {
        const D = birim(a, b), n = Math.max(1, Math.ceil(uzak(a, b) / 0.25)), N = [];
        for (let i = 0; i <= n; i++) { const p = ara(a, b, i / n); N.push({ p, ok: !engelli(p) && !evde(p) && citeUzak(p, D).u > YAPIS && !citArkasi(p, ev) }); }
        const kos = []; let bas = -1;
        for (let i = 0; i <= n + 1; i++) { const ok = N[i]?.ok; if (ok && bas < 0) bas = i; if (!ok && bas >= 0) { kos.push([bas, i - 1]); bas = -1; } }
        for (const [i, j] of kos) {
            let p = N[i].p, q = N[j].p;
            // uçlar yakındaki çite bağlanır: köşede boşluk ve artık parça kalmaz
            // sığ açıyla bağlanan çit komşusunun içinden geçer gibi durur (hata notu 24, Oturum 44): araya dik kısa parça konur
            const u1 = citeUzak(p), u2 = citeUzak(q), ekler = [];
            const bagla = (uc, u, oteki) => {
                if (u.u >= YAPIS + 0.4 || uzak(u.q, oteki) <= 1) return uc;
                const d = birim(u.q, oteki), c = birim(u.c[0], u.c[1]);
                if (Math.abs(d[0] * c[0] + d[1] * c[1]) < 0.8 || u.u < 0.6) return u.q;
                ekler.push([uc, u.q]); return uc;
            };
            p = bagla(p, u1, q); q = bagla(q, u2, p);
            const bagli = (u1.u < YAPIS + 0.4) + (u2.u < YAPIS + 0.4);
            if (uzak(p, q) < (bagli === 2 ? 0.5 : bagli ? 1.2 : 3)) { not("4 atlanan artık çit parçası"); continue; }
            citler.push([p, q, sebep, bolge]);
            for (const [r, t] of ekler) { citler.push([r, t, sebep, bolge]); not("4 komşu çite dik bağlanan uç"); }
        }
    }

    const kenarlar = [];
    for (const { e, P, v } of parselEv) {
        const c = Math.cos((v.yaw * Math.PI) / 180), s = Math.sin((v.yaw * Math.PI) / 180);
        const yerel = (q) => [(q[0] - v.x) * c - (q[1] - v.z) * s, (q[0] - v.x) * s + (q[1] - v.z) * c];
        const K = P.noktalar.map((q) => ({ q, l: yerel(q) })).sort((a, b) => b.l[1] - a.l[1]);
        const on = K.slice(0, 2).sort((a, b) => a.l[0] - b.l[0]), arka = K.slice(2, 4).sort((a, b) => a.l[0] - b.l[0]);
        const cephe = katalog[e.model].taban[3] - 0.4;
        const yanBas = (k) => { const [f1, f0] = [on[k].l[1], arka[k].l[1]], t = (cephe - f0) / (f1 - f0 || 1); return ara(arka[k].q, on[k].q, Math.max(0, Math.min(1, t))); };
        kenarlar.push({ tip: "yan", a: arka[0].q, b: yanBas(0), e }, { tip: "yan", a: arka[1].q, b: yanBas(1), e }, { tip: "arka", a: arka[0].q, b: arka[1].q, e });
    }
    // önce arka çitler (uzun ve ortak), sonra yanlar arkadan öne doğru
    for (const k of kenarlar.filter((q) => q.tip === "arka")) kenar(k.a, k.b, "Arka bahçe çiti: arka sınır, komşuyla ortak", k.e.bolge, k.e.p);
    const yanlar = kenarlar.filter((q) => q.tip === "yan"), yapilan = [];
    for (const k of yanlar) {
        if (yapilan.some((o) => uzak(o.a, k.a) < 1.5 && uzak(o.b, k.b) < 6)) continue;
        // arkadan öne yürü; eve DAR'dan çok yaklaştığı yerde dur ve çiti evin duvarına bağla
        const n = Math.max(2, Math.ceil(uzak(k.a, k.b) / 0.2)); let son = n, ev = null;
        for (let i = 0; i <= n; i++) { const u = eveUzak(ara(k.a, k.b, i / n)); if (u.u < DAR + 0.08) { son = i; ev = u; break; } }
        const uc = ara(k.a, k.b, son / n);
        yapilan.push({ a: k.a, b: k.b });
        if (son > 2) kenar(k.a, uc, "Arka bahçe çiti: yan sınır", k.e.bolge, k.e.p);
        if (ev && son > 2) { citler.push([uc, ev.q, "Arka bahçe çiti: evin arka köşesine bağlanır, dar aralık kalmaz", k.e.bolge]); not("4 eve bağlanan çit"); }
        // öbür yandaki ev de yakınsa ona da bağlanır
        if (ev && son > 2) for (const o of binaG.yakin(uc, 3)) if (o !== ev.e && o.tur === "Evler") {
            let m = { u: 1e9 }; for (const s of o.kayitliSekil.P) { const u = parcaUzak(uc, s[0], s[1]); if (u < m.u) m = { u, q: parcaNokta(uc, s[0], s[1]) }; }
            if (m.u < 2.6 && m.u > 0.2) citler.push([uc, m.q, "Arka bahçe çiti: evin arka köşesine bağlanır, dar aralık kalmaz", k.e.bolge]);
        }
    }
    // çizgiden parçaya: boy modüle bölünür, uçtan uca bitişik
    for (const [a, b, sebep, bolge] of citler) {
        const Lb = uzak(a, b); if (Lb < 0.25) continue;
        const D = birim(a, b), n = Math.max(1, Math.round(Lb / M.modul)), en = Lb / n / M.modul;
        for (let i = 0; i < n; i++) yeni(`${bolge}/Citler`, "CitAhsap01", ara(a, b, (i + 0.5) / n), xYonu(D), M.o, "egik", { en: yuvarla(en, 3), sebep });
        not("4 konut çiti (m)", Math.round(Lb));
    }

    // Bölge planından gelmeyen eski çit dizileri (fabrika sınırı, arka avlular): bir parça atlanmışsa doldurulur, tek kalan parça kalkar
    {
        const uc = (e) => { const T = e.donusum(); return [T(-2, 0), T(2, 0)]; };
        let C = L.filter((e) => e.model === "CitAhsap01").map((e) => ({ e, u: uc(e) }));
        const degen = (p, haric) => C.some((c) => c !== haric && Math.abs(c.u[0][0] - p[0]) < 9 && Math.abs(c.u[0][1] - p[1]) < 9 && parcaUzak(p, c.u[0], c.u[1]) < 0.35);
        for (const c of [...C]) {
            if (c.e.ek.sebep || c.e.tur !== "Citler") continue;
            const Lc = uzak(...c.u), d = birim(...c.u);
            for (const [k, yn] of [[0, -1], [1, 1]]) {
                const p = c.u[k]; if (degen(p, c)) continue;
                const h = [p[0] + d[0] * yn * Lc, p[1] + d[1] * yn * Lc];
                let en = null; for (const o of C) if (o !== c && !o.e.ek.sebep) for (const q of o.u) if (uzak(q, h) < Lc * 0.35 && (!en || uzak(q, h) < uzak(en, h))) en = q;
                if (!en || engelli(ara(p, en, 0.5)) || evde(ara(p, en, 0.5)) || yolPayi(ara(p, en, 0.25)) < 0.3 || yolPayi(ara(p, en, 0.75)) < 0.3) continue;
                const n = yeni(c.e.g, "CitAhsap01", ara(p, en, 0.5), xYonu(birim(p, en)), c.e.o, "egik", { en: yuvarla(uzak(p, en) / 4 / c.e.o, 3) });
                C.push({ e: n, u: uc(n) }); not("4 doldurulan atlanmış çit parçası");
            }
        }
        const kom = C.map((_, i) => i), bul = (i) => { while (kom[i] !== i) i = kom[i]; return i; };
        for (let i = 0; i < C.length; i++) for (let j = i + 1; j < C.length; j++) {
            if (Math.abs(C[i].u[0][0] - C[j].u[0][0]) > 9 || Math.abs(C[i].u[0][1] - C[j].u[0][1]) > 9) continue;
            if (parcaParca(...C[i].u, ...C[j].u) < 0.35) kom[bul(i)] = bul(j);
        }
        const boyu = {}; C.forEach((c, i) => (boyu[bul(i)] = (boyu[bul(i)] || 0) + uzak(...c.u)));
        const tek = new Set(C.filter((c, i) => c.e.tur === "Citler" && boyu[bul(i)] < 9 * M.o + 0.5).map((c) => c.e));
        at((e) => tek.has(e), "4 kalkan tek kalmış çit parçası");
    }

    // ---------- 5 · Alan çitleri: demir çit ve isimli kemer ----------

    const dO = F ? 0.63 : 1, dMod = 4 * dO, kO = F ? 1.2 : 1.75, kemerYari = 0.94 * kO, kemerDis = 1.18 * kO;
    const kemerler = [];
    for (const a of alanlar.filter((q) => ALAN_CITI.has(q.tur))) {
        // sınırı eşit adımla yeniden örnekle (köşeleri koru: keskin köşe parça sınırı olur)
        const N0 = a.noktalar, koseli = N0.length <= 8;
        const adim = 0.5; let cevre = [...N0, N0[0]], Lc = boy(cevre), S = [];
        for (let s = 0; s < Lc; s += adim) S.push(boyunca(cevre, s).q);
        // alan denize ya da kumsala taşıyorsa çit karada kalır: o noktalar kıyıdan içeri, alanın ortasına doğru çekilir
        const karada = (p) => nehirPayi(p) < 25 || (H.y(...p) > 2.6 && !alanda(p, "kumsal") && H.egim(p[0], p[1], 3) < 30);   // nehir tarafında sınır nehirdir, çit suya girmez
        if (S.some((p) => !karada(p))) {
            const icte = S.filter(karada), orta = (icte.length > S.length * 0.2 ? L.filter((e) => e.agac && icinde(e.p, N0)).map((e) => e.p) : icte).reduce((t, q, i, d) => [t[0] + q[0] / d.length, t[1] + q[1] / d.length], [0, 0]);
            S = S.map((p) => { if (karada(p)) return p; const R = uzak(p, orta), d = birim(p, orta); for (let r = 1; r < R - 5; r++) { const q = [p[0] + d[0] * r, p[1] + d[1] * r]; if (karada(q)) return [q[0] + d[0] * 2, q[1] + d[1] * 2]; } return null; }).filter(Boolean);
            for (let k = 0; k < 12; k++) S = S.map((p, i) => { const a = S[(i - 4 + S.length) % S.length], b = S[(i + 4) % S.length]; return karada(p) && uzak(a, b) < 4.2 ? p : [(a[0] + p[0] + b[0]) / 3, (a[1] + p[1] + b[1]) / 3]; });
            cevre = [...S, S[0]]; Lc = boy(cevre); const T = []; for (let s = 0; s < Lc; s += adim) T.push(boyunca(cevre, s).q); S = T; not("5 kıyıdan içeri çekilen alan sınırı");
        }
        const bolge = L.find((e) => e.tur === "Park" && e.bolge === a.ad)?.bolge || L.filter((e) => e.tur !== "Kiyi" && icinde(e.p, N0)).reduce((m, e) => { m[e.bolge] = (m[e.bolge] || 0) + 1; return m; }, {});
        const bolgeAd = typeof bolge === "string" ? bolge : Object.entries(bolge).sort((x, y) => y[1] - x[1])[0]?.[0] || "Ada";
        // sınır kaldırıma taşıyorsa yoldan uzağa itilir (hata notu 30, Oturum 44); yolun sınırı kestiği yer itilmez
        {
            const kesen = yollar.filter((y) => { let on = null; for (let s = 0, Ly = boy(y.noktalar); s <= Ly; s += 1) { const ic = icinde(boyunca(y.noktalar, s).q, N0); if (on !== null && ic !== on) return true; on = ic; } return false; });
            const it = (p) => { for (const y of yollar) { const ek = kaldirimEk(y); if (!ek || kesen.includes(y)) continue; const c = cizgiYakin(p, y.noktalar), acik = c.u - y.gen / 2 - ek - 0.35; if (acik < 0) { const d = birim(c.q, p); return [-d[0] * acik, -d[1] * acik]; } } return [0, 0]; };
            let K = S.map(it); const say = K.filter((k) => k[0] || k[1]).length;
            if (say) {
                for (let t = 0; t < 10; t++) K = K.map((k, i) => { const a = K[(i - 1 + K.length) % K.length], b = K[(i + 1) % K.length]; return [(a[0] + k[0] + b[0]) / 3, (a[1] + k[1] + b[1]) / 3]; });
                S = S.map((p, i) => [p[0] + K[i][0], p[1] + K[i][1]]).map((p) => { const k = it(p); return [p[0] + k[0], p[1] + k[1]]; });
                not("5 kaldırımdan içeri itilen sınır (m)", Math.round(say * adim));
            }
        }
        // girişler: dar yolların (patika) sınırı kestiği yer kemer; geniş yol açık geçer
        const giris = [], gecit = [];
        const dikGecer = (q, yon) => { const i = S.reduce((en, p, j) => (uzak(p, q) < uzak(S[en], q) ? j : en), 0), t = birim(S[(i - 4 + S.length) % S.length], S[(i + 4) % S.length]); return Math.abs(t[0] * yon[0] + t[1] * yon[1]) < 0.75; };   // sınırı yalayıp geçen yola kemer konmaz
        for (const y of yollar) {
            const Ly = boy(y.noktalar); let on = null;
            for (let s = 0; s <= Ly; s += 0.5) { const { q, yon } = boyunca(y.noktalar, s), ic = icinde(q, N0); if (on !== null && ic !== on) (y.gen <= 3.5 && nehirPayi(q) > 14 && dikGecer(q, yon) ? giris : gecit).push({ q, yon: ic ? yon : [-yon[0], -yon[1]], y }); on = ic; }
        }
        // hiç patikası yoksa yola en yakın yerden bir giriş (alan büyükse karşı uçtan ikinci)
        if (!giris.length) {
            const sirali5 = S.map((q, i) => ({ q, i, u: yolPayi(q, genisYol.length ? yollar.filter((y) => !y.parkYolu) : yollar) })).filter((o) => kuru(o.q) && o.u > 1.2 && !(koseli && N0.some((k) => uzak(k, o.q) < 7)) && !binaL.some((e) => uzak(e.p, o.q) < e.erim + 3)).sort((x, y) => x.u - y.u);
            const sec = sirali5[0] ? [sirali5[0]] : [];
            if (Lc > 380) { const o2 = sirali5.find((o) => uzak(o.q, sec[0].q) > Lc / 5); if (o2) sec.push(o2); }
            for (const o of sec) { const t = birim(S[(o.i - 2 + S.length) % S.length], S[(o.i + 2) % S.length]); let n = [-t[1], t[0]]; if (!icinde([o.q[0] + n[0] * 2, o.q[1] + n[1] * 2], N0)) n = [-n[0], -n[1]]; giris.push({ q: o.q, yon: n }); }
        }
        for (const g of giris) {
            if (kemerler.some((o) => uzak(o.q, g.q) < 9)) continue;
            // kemer sınır çizgisinin üstünde, ona dik durur; patika altından geçer
            const i = S.reduce((en, q, j) => (uzak(q, g.q) < uzak(S[en], g.q) ? j : en), 0), t = birim(S[(i - 4 + S.length) % S.length], S[(i + 4) % S.length]);
            let n = [-t[1], t[0]]; if (n[0] * g.yon[0] + n[1] * g.yon[1] < 0) n = [-n[0], -n[1]];
            kemerler.push({ q: g.q, t, n, ad: a.ad });
            yeni(`${bolgeAd}/${a.tur === "park" ? "Park" : "Citler"}`, "GirisKemeri01", g.q, bakis([-n[0], -n[1]]), kO, "egik", { ad: a.ad, sebep: "Giriş kemeri: üstünde alanın adı, kapısız" });
            not("5 giriş kemeri");
        }
        const kendi = kemerler.filter((k) => k.ad === a.ad);
        const kapali = (q) => kuru(q) && !kemerler.some((k) => uzak(k.q, q) < kemerDis) && !gecit.some((g) => uzak(g.q, q) < g.y.gen / 2 + 1.0) && yolPayi(q) > 0.3 && !evde(q) && eveUzak(q).u > 0.15;
        const ok = S.map(kapali), n = S.length;
        const ilk = ok.findIndex((v, i) => v && !ok[(i - 1 + n) % n]);
        const bas0 = ilk < 0 ? 0 : ilk; let kos = [];
        const bitir = () => {
            if (kos.length < 5 || (kos.length < 50 && kos.some((q) => nehirPayi(q) < 14))) { kos = []; return; }   // nehrin karşı kıyısında kalan kısa parça çit olmaz
            // uç kemere yakınsa babasına kadar uzar
            for (const uc of [0, kos.length - 1]) {
                const k = kemerler.find((o) => uzak(o.q, kos[uc]) < kemerDis + 1.2); if (!k) continue;
                const d = (kos[uc][0] - k.q[0]) * k.t[0] + (kos[uc][1] - k.q[1]) * k.t[1], yan = Math.sign(d);
                const baba = [k.q[0] + k.t[0] * yan * (kemerYari + 0.12 * kO), k.q[1] + k.t[1] * yan * (kemerYari + 0.12 * kO)];
                if (uc === 0) kos.unshift(baba); else kos.push(baba);
            }
            // köşeli alanda köşelerde böl; düz parçaları modüle ayır
            const dilim = []; let P = [kos[0]];
            for (let i = 1; i < kos.length; i++) { P.push(kos[i]); if (koseli && i < kos.length - 1 && N0.some((q) => uzak(q, kos[i]) < adim * 0.51)) { dilim.push(P); P = [kos[i]]; } }
            dilim.push(P);
            for (const D of dilim) {
                const Ld = boy(D); if (Ld < 0.4) continue;
                const m = Math.max(1, Math.round(Ld / dMod));
                for (let i = 0; i < m; i++) {
                    const p0 = boyunca(D, (Ld * i) / m).q, q0 = boyunca(D, (Ld * (i + 1)) / m).q, o0 = ara(p0, q0, 0.5);
                    // çukur ya da tümsek üstünde parça ikiye bölünür ki altı boş kalmasın
                    const bol = Math.abs(H.y(...o0) - (H.y(...p0) + H.y(...q0)) / 2) > 0.25 ? [[p0, o0], [o0, q0]] : [[p0, q0]];
                    for (const [p, q] of bol) { const l = uzak(p, q); if (l < 0.1) continue;
                    yeni(`${bolgeAd}/${a.tur === "park" ? "Park" : "Citler"}`, "DemirCit01", ara(p, q, 0.5), xYonu(birim(p, q)), dO, "egik", { en: yuvarla(l / dMod, 3), sebep: `${a.ad} sınırı: kesintisiz demir çit` }); }
                }
                not("5 demir çit (m)", Math.round(Ld));
            }
            kos = [];
        };
        for (let j = 0; j <= n; j++) { const i = (bas0 + j) % n; if (ok[i] && (j < n || ilk < 0)) kos.push(S[i]); else bitir(); }
        bitir();
        rapor.push(`  ${a.ad} (${a.tur}): çevre ${Math.round(Lc)} m, ${kendi.length} kemer, ${gecit.length} açık yol geçidi → ${bolgeAd}`);
    }

    // parkın demir çitine yaslanan arka bahçede ikinci (ahşap) çit çekilmez, demir çit ortak sınırdır (hata notu 24, Oturum 44)
    {
        const ucu = (e) => { const T = e.donusum(); return [T(-2, 0), T(2, 0)]; };
        const demir = L.filter((e) => e.model === "DemirCit01").map(ucu);
        const yanasik = (p) => demir.some((u) => Math.abs(u[0][0] - p[0]) < 9 && Math.abs(u[0][1] - p[1]) < 9 && parcaUzak(p, ...u) < 1.8);
        at((e) => { if (e.model !== "CitAhsap01" || !/arka sınır/.test(e.ek.sebep || "")) return false; const u = ucu(e); return [u[0], ara(...u, 0.5), u[1]].every(yanasik); }, "5 demir çite yaslandığı için kalkan ahşap çit");
    }

    // Girişin önü ve arkası açık kalır
    at((e) => e.model !== "GirisKemeri01" && (e.agac || /^(Bahce|Park|Bitki|Sokak|Kaya)$/.test(e.tur)) && kemerler.some((k) => parcaUzak(e.p, [k.q[0] - k.n[0] * 5, k.q[1] - k.n[1] * 5], [k.q[0] + k.n[0] * 7, k.q[1] + k.n[1] * 7]) < 1.4), "5 giriş yolundan kalkan");
    // Adı kemerde yazan girişin yanında ayrıca park tabelası durmaz
    at((e) => e.tur === "Park" && e.model === "Tabela01" && kemerler.some((k) => uzak(k.q, e.p) < 14), "5 kemerin yanından kalkan tabela");
    // Nehrin suyunda yalnızca su bitkisi, taş, tekne ve köprü durur
    at((e) => nehirPayi(e.p) < 11 && !e.bina && /^(Sokak|Park|Bahce|Agaclar|Bitki|Citler|Tarla|Esya)$/.test(e.tur) && !["su", "sabit", "deniz", "sazlik", "havada"].includes(e.r[6]) && !/^(Kamis|Nilufer|KiyiTasi|Kaya|Iskele|Kopru)/.test(e.model) && !L.some((k) => /Kopru|Bridge/.test(k.model) && uzak(k.p, e.p) < k.erim), "6 nehirde durduğu için kalkan");
    // Arkasında duvar olmayan duvar çeşmesi ve feneri konmaz; altı uçurum gibi inen yerde kıyı taşı havada kalır, o da konmaz
    at((e) => /^Duvar(Cesmesi|Feneri)/.test(e.model) && !binaL.some((b) => b.bina && uzak(b.p, e.p) < b.erim + 2 && noktaCokgen(e.p, b.kutu()) < 1.2), "6 duvara değmediği için kalkan");
    at((e) => { if (!/^KiyiTasi/.test(e.model)) return false; const y = e.kutu().map((q) => H.y(...q)); return Math.max(...y) - Math.min(...y) > 1.15; }, "6 altı boş kaldığı için kalkan kıyı taşı");

    // ---------- 6 · Taş basamak ----------

    // Patikaya basamak konmaz, yol düz rampadır (Safa, Oturum 40)
    at((e) => /^Basamak0/.test(e.model), "6 kalkan basamak");

    // ---------- Ortak denetim (7 ve 8) ----------

    const G = new Izgara(8), D = (e) => e.kayitliSekil;
    const sokakAgaci = (e) => e.agac && e.tur === "Sokak";
    const kapilar = A.evler.map((v) => ({ p: [v.kapiX, v.kapiZ], f: [Math.sin((v.yaw * Math.PI) / 180), Math.cos((v.yaw * Math.PI) / 180)], o: v.set[0] === "K" ? 0.63 : 1 }));
    const kapiG = new Map(); for (const k of kapilar) { const h = Math.floor(k.p[0] / 20) + "," + Math.floor(k.p[1] / 20); (kapiG.get(h) || kapiG.set(h, []).get(h)).push(k); }
    const kapiOnu = (p, r) => {   // kapının önündeki yürüme koridoruna girer mi
        const i = Math.floor(p[0] / 20), j = Math.floor(p[1] / 20);
        for (let a = -1; a <= 1; a++) for (let b = -1; b <= 1; b++) for (const k of kapiG.get(i + a + "," + (j + b)) || [])
            if (parcaUzak(p, k.p, [k.p[0] + k.f[0] * 9 * k.o, k.p[1] + k.f[1] * 9 * k.o]) < 0.75 * k.o + r) return true;
        return false;
    };
    // bir takımın parçaları birbirini sıkıştırma saymaz: masa ve sandalye, tezgâh ve malı, dükkân önü
    const TAKIM = [/^(Masa01|Sandalye01|Cardak01|PiknikSepeti|SallananSandalye01|KafeMasasi01|Semsiye01)/, /^(MeyveTezgahi|BalikTezgahi|CicekTezgahi|PazarCardagi|MeyveKasasi|SebzeSepeti|EkmekSepeti|UnCuvali|PeynirYigini|BalikKasasi|BalikKovasi|KarpuzYigini|KabakYigini|ZeytinKupu|CicekKasasi|MeyveArabasi)/];
    const ayniTakim = (a, b) => TAKIM.some((t) => t.test(a.model) && t.test(b.model));
    const cit = (e) => /^(CitAhsap|DemirCit|IstinatDuvari)/.test(e.model);
    const KIT = /^(RihtimDuz|RihtimMerdiven|RihtimKose|Iskele|YuruyusYolu|Boru|Basamak|AhsapKopru|TasKopru|KusTasKopru|PipeBridge)/;
    const bagli = (a, b) => KIT.test(a.model) || KIT.test(b.model);

    // e, p yerinde dururken o ile arası uygun mu
    function uygunMu(e, o, S, K, p) {
        if (ayniTakim(e, o) || bagli(e, o) || (suslu(e) && suslu(o))) return true;
        const d0 = uzak(p, o.p);
        if (e.agac && o.agac) {
            const dogal = !e.ek.sebep && !o.ek.sebep && !sokakAgaci(e) && !sokakAgaci(o);
            if (dogal) return d0 > 1.7;
            const enAz = (sokakAgaci(e) || sokakAgaci(o)) ? Math.max((e.yaricap + o.yaricap) * 0.95, 6 * (F ? 0.7 : 1)) : (e.yaricap + o.yaricap) * 0.95;
            return d0 >= enAz;
        }
        const agac = e.agac ? e : o.agac ? o : null, diger = agac === e ? o : e, ap = agac === e ? p : o.p;
        if (agac) {
            const T = agac.yaricap;
            if (diger.bina) { if (noktaCokgen(ap, diger === e ? K : o.kayitliKutu) < T * 0.75) return false; }
            else if (/Lamba|Kulube|Tunek|Tabela|YonDirek|GirisKemeri|BayrakDirek|Cardak|Cesme/.test(diger.model)) { if (noktaCokgen(ap, diger === e ? K : o.kayitliKutu) < T * 0.85) return false; }
        }
        const lamba = /Lamba/.test(e.model) ? e : /Lamba/.test(o.model) ? o : null, ev = lamba === e ? o : e;
        if (lamba && ev.bina && noktaCokgen(lamba === e ? p : o.p, ev === e ? K : o.kayitliKutu) < 0.45) return false;   // direk saçağın altına girmez
        if (e.kati && o.kati) { if (!kutuUst(K, o.kayitliKutu, DAR + 0.05)) return true; const b = bosluk(S, D(o)); return b >= DAR || (b >= 0 && b <= BITISIK); }
        if (cit(e) || cit(o)) return !kutuUst(K, o.kayitliKutu, 0.05);
        if (agac) return d0 > 0.5 + Math.min(diger.yaricap, 0.9);
        return !kutuUst(K, o.kayitliKutu, 0.03);
    }
    // üst üste duran istif (koli, palet) ve taşıyıcısı olduğu gibi kalır
    const ustte = L.filter((e) => e.r[6] === "ustunde" && !/Duvar/.test(e.model)), istif = (e) => ustte.some((o) => o === e || uzak(o.p, e.p) < 1.3);
    const suslu = (e) => /^(Cicek|Lavanta|Lahana|Kabak|Cali|KuruCali|Agav)/.test(e.model);     // çarpışmasız bitkiler birbirine karışabilir
    const DAR_SOKAK = /^(DuvarFeneri|DuvarCesmesi|Nilufer|Kamis|Tarla|Asma|Bugday|Aycicegi)/;    // yerini başka kural verir
    function denetle(e, p = e.p, yaw = e.r[4]) {
        const S = e.sekil(p, yaw), K = e.kutu(p, yaw);
        for (const o of G.yakin(p, e.erim + 7)) if (o !== e && !DAR_SOKAK.test(o.model) && !uygunMu(e, o, S, K, p)) return o;
        return null;
    }
    const citAsar = (a, b) => { for (const o of G.yakin(ara(a, b, 0.5), uzak(a, b) / 2 + 1)) if (cit(o)) { const k = katalog[o.model].kutu, T = o.donusum(); if (kesisir(a, b, T(k[0], 0), T(k[2], 0))) return true; } return false; };

    // ---------- 7 · Sokak lambaları ----------

    const lamba = F ? "KusLamba01" : "SokakLambasi01";
    const acikAlan = (p) => alanda(p, "meydan", "avlu", "rihtim", "park");
    at((e) => e.model === lamba && e.tur === "Sokak" && !acikAlan(e.p) && yolPayi(e.p, genisYol) < 4, "7 sökülen sokak lambası");
    const HAREKETLI = /^(Bitki|Agaclar|Bahce|Sokak|Park|Kaya|Citler|Esya|Kiyi|Tarla)$/;
    const sabitMi = (e) => e.bina || e.tur === "Tekneler" || e.tur === "Gorev" || cit(e) || KIT.test(e.model) || e.model === "GirisKemeri01" || istif(e) || !HAREKETLI.test(e.tur) || DAR_SOKAK.test(e.model);
    for (const e of L) if (sabitMi(e)) G.ekle(e);

    const lambalar = [];
    for (const y of genisYol) {
        const N = y.noktalar, Ly = boy(N); let yan = 1, sayac = 0;
        for (let s = Math.min(15, Ly / 2); s < Ly - 6; s += LAMBA_ARA, yan = -yan) {
            let oldu = false;
            for (const kay of [0, 2, -2, 4, -4, 6, -6, 8, -8]) { for (const yn of [yan, -yan]) for (const pay of [0.7, 1.0, 1.4]) {
                if (oldu || s + kay < 4 || s + kay > Ly - 4) continue;
                const { q, yon } = boyunca(N, s + kay), n = [-yon[1] * yn, yon[0] * yn], p = [q[0] + n[0] * (y.gen / 2 + pay), q[1] + n[1] * (y.gen / 2 + pay)];
                if (acikAlan(p) || !kuru(p) || yollar.some((o) => o !== y && cizgiYakin(p, o.noktalar).u < o.gen / 2 + (o.sinif === "patika" ? 1.5 : KAVSAK_PAY))) continue;
                if (kapiOnu(p, 0.8) || lambalar.some((o) => uzak(o, p) < 20)) continue;
                const yola = [-n[0], -n[1]], e = new Esya([lamba, yuvarla(p[0]), 0, yuvarla(p[1]), aci(F ? xYonu(yola) : bakis(yola)), 1, "zemin", { sebep: `Sokak lambası: ${y.ad} boyunca ${LAMBA_ARA} m arayla, iki yanda sırayla, kolu yola bakar` }], "Ada/Sokak");
                if (denetle(e)) continue;
                const ev = evler.reduce((en, o) => (uzak(o.p, p) < en.u ? { u: uzak(o.p, p), b: o.bolge } : en), { u: 60, b: null });
                const bolge = ev.b || L.reduce((en, o) => (o.bolge !== "Ada" && uzak(o.p, p) < en.u ? { u: uzak(o.p, p), b: o.bolge } : en), { u: 1e9, b: "Ada" }).b;
                e.g = `${bolge}/Sokak`; e.bolge = bolge; e.tur = "Sokak"; e.yerinde = true; L.push(e); G.ekle(e); lambalar.push(p); oldu = true; sayac++;
            } if (oldu) break; }
        }
        not("7 sokak lambası", sayac);
    }
    // meydan, avlu ve kıyıdaki kollu lambalar: kol en yakın yola, yol uzaksa alanın ortasına bakar
    if (F) for (const e of L) if (e.model === lamba && !e.yerinde) {
        let en = { u: 1e9 }; for (const y of yollar) { const c = cizgiYakin(e.p, y.noktalar); if (c.u < en.u) en = c; }
        let hedef = en.q; const al = alanlar.find((a) => ["meydan", "avlu", "rihtim"].includes(a.tur) && icinde(e.p, a.noktalar));
        if (en.u > 9 && al) hedef = al.noktalar.reduce((t, q) => [t[0] + q[0] / al.noktalar.length, t[1] + q[1] / al.noktalar.length], [0, 0]);
        if (uzak(hedef, e.p) > 0.3) { e.tasi(e.p, xYonu(birim(e.p, hedef))); not("7 kolu yola çevrilen lamba"); }
    }

    // ---------- 8 · Posta kutuları, sandalyeler ve genel aralık ----------

    const kutu = F ? "KusPostaKutusu01" : "PostaKutusu03";
    for (const { e, P, v } of parselEv) {
        const o = F ? 0.63 : 1, a = (v.yaw * Math.PI) / 180, on = [Math.sin(a), Math.cos(a)], sg = [Math.cos(a), -Math.sin(a)];
        // ön çizgi: kapıdan yola doğru parselin bittiği yer
        let t = 0; while (t < 25 && icinde([v.kapiX + on[0] * t, v.kapiZ + on[1] * t], P.noktalar)) t += 0.2;
        let oldu = false;
        for (const geri of [0.5, 0.2, 0.9, 1.4]) for (const s of [1.4, -1.4, 1.8, -1.8, 2.4, -2.4, 3.2, -3.2]) {
            if (oldu) continue;
            const p = [v.kapiX + on[0] * (t - geri) + sg[0] * s * (F ? 0.85 : 1), v.kapiZ + on[1] * (t - geri) + sg[1] * s * (F ? 0.85 : 1)], n = new Esya([kutu, yuvarla(p[0]), 0, yuvarla(p[1]), aci(v.yaw), 1, "zemin", { sebep: "Posta kutusu: yürüme yolunun yanında, yol kenarında" }], `${e.bolge}/Bahce`);
            if (yolPayi(p) < 0.3 || denetle(n)) continue;
            n.yerinde = true; L.push(n); G.ekle(n); oldu = true; not("8 posta kutusu");
        }
        if (!oldu) not("8 yeri bulunamayan posta kutusu");
    }
    // sandalye masasına bakar ve altına girer
    const masalar = L.filter((e) => e.model === "Masa01");
    for (const e of L.filter((q) => q.model === "Sandalye01")) {
        const m = masalar.filter((q) => uzak(q.p, e.p) < 2.2).sort((a, b) => uzak(a.p, e.p) - uzak(b.p, e.p))[0]; if (!m) continue;
        const d = birim(m.p, e.p), r = 0.68 * m.o;
        e.tasi([m.p[0] + d[0] * r, m.p[1] + d[1] * r], bakis([-d[0], -d[1]])); not("8 masasına bakan sandalye");
    }

    // önem sırası: önce yerini kaybetmemesi gerekenler; sonra gelen yer değiştirir
    const SIRA = [/^(MeydanCesmesi|TasKuyu|TasFirin|SokakSaati|KusAniti|BalikciHeykeli|PazarCardagi|Cardak|Salincak|Kaydirak)/, /Tezgahi|Arabasi|KafeMasasi|Masa01/, /Lamba/, /Kulube/, AGAC, /YonDirek|BayrakDirek|Tabela/, /Bank/, /Tunek|KusBanyosu|AriKovani|Sirasi/, /./];
    const sira = (e) => (e.yerinde ? -1 : SIRA.findIndex((s) => s.test(e.model)) + (sokakAgaci(e) ? -0.5 : 0) + (/Cali|Cicek/.test(e.model) ? 3 : 0));
    const ARAMA = (e) => (e.agac ? (e.ek.sebep || sokakAgaci(e) ? 5 : 3) : /Kulube/.test(e.model) ? 6 : /Sirasi/.test(e.model) ? 1.4 : /Cali|Cicek/.test(e.model) ? 1.6 : 4);
    const YASLANIR = /^(BahceCali|DomatesSirasi|BahceKulubesi|CopKutusu|AriKovani|Fici|SamanBalyasi|Koli|Palet|Besik|PaketYigini|IstakozKapani|CicekKasasi|ZeytinKupu|KucukKaya|TasObegi|KiyiTasi|DevrikKutuk|KusBank|Bank|TasBank)/;
    const sil = new Set(), hareketli = L.filter((e) => !sabitMi(e) && !e.yerinde).sort((a, b) => sira(a) - sira(b));
    const GENIS = /^(BahceKulubesi|PazarCardagi|Cardak|TasFirin|DondurmaArabasi)/;
    const egri = (e, p = e.p) => { if (!GENIS.test(e.model)) return false; const y = e.kutu(p).map((q) => H.y(...q)); return Math.max(...y) - Math.min(...y) > 0.42; };   // geniş eşyanın altı düz olmalı
    const yerUygun = (e, p) => {
        if (!kuru(p) || egri(e, p)) return false;
        const yp = yolPayi(p); if (yp < Math.min(yolPayi(e.p), e.agac ? 0.7 : 0.3)) return false;
        if ((e.agac || /Lamba|Kulube|Bank|Cali/.test(e.model)) && kapiOnu(p, e.agac ? 0.6 : 0.3)) return false;
        return true;
    };
    for (const e of hareketli) {
        const p0 = e.p, engel = denetle(e);
        const kapida = (e.agac || /Lamba|Kulube/.test(e.model)) && e.tur !== "Tarla" && kapiOnu(p0, 0.6);
        if (!engel && !kapida && !egri(e)) { G.ekle(e); continue; }
        let en = null;
        // önce komşuya yaslamayı dene: kutu, kasa, kulübe gibi eşya bitişik durabilir
        if (engel && YASLANIR.test(e.model) && engel.kati && e.kati) {
            const S = e.sekil(), T = D(engel); let m = { u: 1e9 };
            for (const a of S.P) for (const b of T.P) for (const [x, c, dd, yn] of [[a[0], b[0], b[1], 1], [a[1], b[0], b[1], 1], [b[0], a[0], a[1], -1], [b[1], a[0], a[1], -1]]) { const q = parcaNokta(x, c, dd), u = uzak(x, q); if (u < m.u) m = { u, d: [(q[0] - x[0]) * yn, (q[1] - x[1]) * yn] }; }
            if (m.u > BITISIK && m.u < DAR) { const f = (m.u - 0.05) / m.u, q = [p0[0] + m.d[0] * f, p0[1] + m.d[1] * f]; if (yerUygun(e, q) && !denetle(e, q)) en = q; }
        }
        for (let r = 0.25; !en && r <= ARAMA(e); r += 0.25) {
            const n = Math.max(8, Math.round(r * 8));
            for (let i = 0; i < n && !en; i++) { const a = (i / n) * 6.2832 + r * 1.7, q = [p0[0] + Math.cos(a) * r, p0[1] + Math.sin(a) * r]; if (yerUygun(e, q) && !denetle(e, q) && !citAsar(p0, q)) en = q; }
        }
        const ad = e.model.replace(/\d.*$/, "");
        if (en) { e.tasi(en); G.ekle(e); not("8 yeri düzelen: " + ad); }
        else { sil.add(e); not("8 yer bulunamadığı için kalkan: " + ad); }
    }
    L = L.filter((e) => !sil.has(e));

    // ---------- Yaz ----------

    const gruplar = {};
    for (const e of L) { if (e.r[2] === 0 && !["deniz", "su"].includes(e.r[6])) e.r[2] = yuvarla(H.y(...e.p)); (gruplar[e.g] ??= []).push(e.r); }
    rapor.push(`${adAd}: ${L.length} parça`, ...Object.keys(say).sort().filter((k) => say[k]).map((k) => `  ${k}: ${say[k]}`));
    fs.writeFileSync(process.env.CIKTI, JSON.stringify({ gruplar, evler: A.evler, rapor }));
}
