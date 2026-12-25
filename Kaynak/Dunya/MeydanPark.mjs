// Meydan, liman, avlu ve plaj tasarımı (Oturum 39, DuzeltmePlani "T"): bu yerler elle, tek tek tasarlanır.
// Zincirde sondan bir öncekidir: PlanCiz → VillaPlaniUygula → BolgePlaniUygula → PropAyikla → EsyaKurallari → MeydanPark → KesifAdalari
// Ne yapar:
//   1 tasarlanan yerin eski eşyası kalkar, yenisi buradaki plandan konur (satırda ek.tasarim = yerin adı)
//   2 döşemenin içindeki çim tarhlar ve taş teraslar Yerlesim_Uretilen.json'a yazılır; AraziUret yol katmanında çizer
//   3 bütün ana adalarda: tezgâhsız pazar eşyası ve oyuncak niyetine konan eski top kalkar, sandalye ve kafe masası
//     çeşitlenir, çamaşır ipi yalnızca iki bina arasına konur
// İlkeler (DuzeltmePlani "Meydan ilkeleri"): tek odak ve açık orta, gölge odaları, oturma duvarı, kenarda lamba, az ama yerinde eşya.
// Koordinatlar dünya metresidir; yaw 0 kuzey, 90 doğu. Çalıştırma: node MeydanPark.mjs

import fs from "fs";
import path from "path";
import { katalog, kapiYeri } from "./evBilgi.mjs";
import { yukseklikOku } from "./Koyucu.mjs";

const kok = path.dirname(new URL(import.meta.url).pathname.replace(/^\/(\w:)/, "$1"));
const oku = (ad) => JSON.parse(fs.readFileSync(path.join(kok, ad), "utf8"));
const plan = oku("Yerlestirme.json"), yer = oku("Yerlesim_Uretilen.json");
const rapor = [], uyari = [];

// ==================== Geometri ====================

const rad = (d) => (d * Math.PI) / 180, uzak = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]);
const ara = (a, b, t) => [a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t];
const birim = (a, b) => { const l = uzak(a, b) || 1; return [(b[0] - a[0]) / l, (b[1] - a[1]) / l]; };
const bakis = (d) => (Math.atan2(d[0], d[1]) * 180) / Math.PI;    // modelin önü (+Z) d'ye bakar
const xYonu = (d) => (Math.atan2(-d[1], d[0]) * 180) / Math.PI;   // modelin +X'i d boyunca
const karma = (x, z) => { const s = Math.sin(x * 12.9898 + z * 78.233) * 43758.5453; return s - Math.floor(s); };
const cember = (m, r, aci) => [m[0] + Math.cos(rad(aci)) * r, m[1] + Math.sin(rad(aci)) * r];   // açı: 0 doğu, 90 kuzey
const yerel = (m, yaw, a, b) => { const s = Math.sin(rad(yaw)), c = Math.cos(rad(yaw)); return [m[0] + c * a + s * b, m[1] - s * a + c * b]; };
const boy = (N) => N.slice(1).reduce((t, p, i) => t + uzak(p, N[i]), 0);
function boyunca(N, s) {
    for (let i = 0; i < N.length - 1; i++) { const l = uzak(N[i], N[i + 1]); if (s <= l || i === N.length - 2) return { q: ara(N[i], N[i + 1], l ? s / l : 0), yon: birim(N[i], N[i + 1]) }; s -= l; }
}
function icinde(p, P) {
    let ic = false;
    for (let i = 0, j = P.length - 1; i < P.length; j = i++) if (P[i][1] > p[1] !== P[j][1] > p[1] && p[0] < ((P[j][0] - P[i][0]) * (p[1] - P[i][1])) / (P[j][1] - P[i][1]) + P[i][0]) ic = !ic;
    return ic;
}
function parcaNokta(p, a, b) { const dx = b[0] - a[0], dz = b[1] - a[1], L = dx * dx + dz * dz, t = L ? Math.max(0, Math.min(1, ((p[0] - a[0]) * dx + (p[1] - a[1]) * dz) / L)) : 0; return [a[0] + dx * t, a[1] + dz * t]; }
const cizgiYakin = (p, N) => { let m = { u: 1e9 }; for (let i = 0; i < N.length - 1; i++) { const q = parcaNokta(p, N[i], N[i + 1]), u = uzak(p, q); if (u < m.u) m = { u, q }; } return m; };
const kutu = (r) => { const k = katalog[r[0]]?.kutu || [-0.5, -0.5, 0.5, 0.5], o = r[5], en = r[7]?.en || 1; return [[k[0], k[1]], [k[2], k[1]], [k[2], k[3]], [k[0], k[3]]].map(([a, b]) => yerel([r[1], r[3]], r[4], a * o * en, b * o)); };
const cokgenUzak = (A, B) => {   // iki dışbükey çokgen arası; iç içeyse 0
    if (A.some((p) => icinde(p, B)) || B.some((p) => icinde(p, A))) return 0;
    let m = 1e9; for (const [P, Q] of [[A, B], [B, A]]) for (const p of P) for (let i = 0; i < Q.length; i++) m = Math.min(m, uzak(p, parcaNokta(p, Q[i], Q[(i + 1) % Q.length]))); return m;
};

// ==================== Yer: bir tasarım alanı ====================

class Yer {
    constructor(ada, ad, bolge, o) {
        Object.assign(this, { ada, ad, bolge, o }); this.R = []; this.tarhlar = []; this.H = yukseklikOku(ada);
        this.gruplar = plan.adalar[ada]; this.Y = yer.adalar.find((q) => q.ad === ada);
    }
    // eski eşyayı kaldır: kosul(satir, tür, nokta)
    temizle(P, kosul) {
        let n = 0;
        for (const g of Object.keys(this.gruplar)) { const tur = g.split("/")[1]; this.gruplar[g] = this.gruplar[g].filter((r) => { const p = [r[1], r[3]]; if (!icinde(p, P) || !kosul(r, tur, p)) return true; n++; return false; }); }
        this.kalkan = (this.kalkan || 0) + n;
    }
    koy(model, p, yaw = 0, a = {}) {
        const r = [model, +p[0].toFixed(2), a.y ?? 0, +p[1].toFixed(2), +(((yaw % 360) + 360) % 360).toFixed(1), +(a.olcek ?? 1).toFixed(3), a.kural || "zemin", { ...(a.ek || {}), tasarim: this.ad }];
        if (a.y === undefined) r[2] = +this.H.y(...p).toFixed(2);
        r.tur = a.tur || "Sokak"; this.R.push(r); return r;
    }
    // çizgi boyunca oturma duvarı: parçalar uç uca, boy çizgiye bölünür
    duvar(N, a = {}) {
        const o = a.olcek || (this.o < 1 ? 0.8 : 1), Lm = 3.1 * o, L = boy(N), n = Math.max(1, Math.round(L / Lm));
        for (let i = 0; i < n; i++) { const p = boyunca(N, (L * i) / n).q, q = boyunca(N, (L * (i + 1)) / n).q; this.koy("OturmaDuvari01", ara(p, q, 0.5), xYonu(birim(p, q)), { olcek: o, kural: "egik", ek: { en: +(uzak(p, q) / Lm + 0.02).toFixed(3) } }); }
    }
    // çim tarh: orta çizgisi ve yarı eni; duvar: çevresinde oturma duvarı. agac: [model, ölçek] sırayla, cicek: içinde öbekler
    tarh(N, yari, { duvar = true, agac = [], adet = 0, cicek = 0, tas = true } = {}) {
        this.tarhlar.push({ c: N.map((p) => p.map((v) => +v.toFixed(2))), w: yari, tas });
        const L = boy(N), yan = (s) => { const n = 12, P = []; for (let i = 0; i <= n; i++) { const { q, yon } = boyunca(N, (L * i) / n); P.push([q[0] - yon[1] * s * yari, q[1] + yon[0] * s * yari]); } return P; };
        if (duvar) { const S = yan(1), T = yan(-1), d = N.length > 2; for (const K of [S, T]) this.duvar(d ? K : [K[0], K[K.length - 1]]); this.duvar([S[0], T[0]]); this.duvar([S[12], T[12]]); }
        for (let i = 0; i < adet; i++) { const { q } = boyunca(N, (L * (i + 0.5)) / adet), [m, o] = agac[i % agac.length]; this.koy(m, q, karma(...q) * 360, { olcek: o, tur: "Agaclar" }); }
        const renk = ["CicekObekKirmizi01", "CicekObekSari01", "CicekObekMor01", "CicekObekBeyaz01"];
        for (let i = 0; i < cicek; i++) { const { q, yon } = boyunca(N, (L * (i + 0.5)) / cicek), s = (i % 2 ? 1 : -1) * yari * 0.55, p = [q[0] - yon[1] * s, q[1] + yon[0] * s]; this.koy(renk[Math.floor(i / 2) % 4], p, i * 47, { olcek: this.o < 1 ? 0.8 : 1, tur: "Bitki" }); }
    }
    // yay tarh: merkez, orta yarıçap, açı aralığı
    yay(m, r, a0, a1, yari, ek) { const n = 10, N = []; for (let i = 0; i <= n; i++) N.push(cember(m, r, a0 + ((a1 - a0) * i) / n)); this.tarh(N, yari, ek); }
    // yuvarlak tarh: çevresinde oturma duvarı halkası, ortasında bir şey
    daire(m, r, { duvar = true, cicek = 0 } = {}) {
        this.tarhlar.push({ x: m[0], z: m[1], r });
        if (duvar) { const n = Math.max(6, Math.round((6.2832 * r) / (3.1 * (this.o < 1 ? 0.8 : 1) * 0.72))), N = []; for (let i = 0; i <= n; i++) N.push(cember(m, r, (i / n) * 360)); const o = this.o < 1 ? 0.8 : 1; for (let i = 0; i < n; i++) this.koy("OturmaDuvari01", ara(N[i], N[i + 1], 0.5), xYonu(birim(N[i], N[i + 1])), { olcek: o, kural: "egik", ek: { en: +(uzak(N[i], N[i + 1]) / 3.1 / o + 0.03).toFixed(3) } }); }
        for (let i = 0; i < cicek; i++) this.koy(["CicekObekKirmizi01", "CicekObekSari01", "CicekObekMor01"][i % 3], cember(m, r * 0.66, (i / cicek) * 360), i * 60, { olcek: this.o < 1 ? 0.8 : 1, tur: "Bitki" });
    }
    teras(m, r) { const P = []; for (let i = 0; i < 24; i++) P.push(cember(m, r + 0.8, i * 15)); this.temizle(P, (q, tur) => /^(Agaclar|Bitki|Kaya)$/.test(tur) && !q[7]?.tasarim); (this.Y.teraslar ??= []).push({ x: m[0], z: m[1], r, tasarim: this.ad }); }
    // yeni patika: köşeleri yumuşatılır, üstündeki ağaç, çalı ve taş kalkar
    patika(ad, N, gen = 2, park = false) {
        const P = []; for (let i = 0; i < N.length - 1; i++) { const a = N[i - 1] || N[i], b = N[i], c = N[i + 1], d = N[i + 2] || c, n = Math.max(2, Math.round(uzak(b, c) / 4)); for (let k = 0; k < n; k++) { const t = k / n, f = (j) => 0.5 * (2 * b[j] + (c[j] - a[j]) * t + (2 * a[j] - 5 * b[j] + 4 * c[j] - d[j]) * t * t + (3 * b[j] - a[j] - 3 * c[j] + d[j]) * t * t * t); P.push([+f(0).toFixed(1), +f(1).toFixed(1)]); } } P.push(N[N.length - 1].map((v) => +v.toFixed(1)));
        this.Y.yollar = this.Y.yollar.filter((w) => w.ad !== ad); this.Y.yollar.push({ ad, sinif: "patika", genislik: gen, kaldirim: 0, noktalar: P });
        for (const g of Object.keys(this.gruplar)) { const tur = g.split("/")[1]; if (!/^(Agaclar|Bitki|Kaya|Bahce|Sokak|Harabe|Esya)$/.test(tur) && !(park && tur === "Park")) continue; this.gruplar[g] = this.gruplar[g].filter((r) => { const u = cizgiYakin([r[1], r[3]], P).u, k = katalog[r[0]]?.kutu || [0, 0, 1, 1]; if (r[7]?.tasarim || u > gen / 2 + (tur === "Agaclar" ? 1.4 : Math.min(1.5, ((k[2] - k[0]) * r[5]) / 2 + 0.2))) return true; this.kalkan = (this.kalkan || 0) + 1; return false; }); }
    }
    lamba(p, hedef) { const d = birim(p, hedef); this.koy(this.o < 1 ? "KusLamba01" : "SokakLambasi01", p, this.o < 1 ? xYonu(d) : bakis(d)); }
    bank(p, hedef, model) { this.koy(model || (this.o < 1 ? "KusBank01" : "Bank01"), p, bakis(birim(p, hedef))); }
    // bakan evlerin önüne kafe masaları: kapının önü açık, sayı ve tür evden eve değişir
    kafe(P, ileri, sayilar) {
        const E = [...this.Y.evler, ...this.Y.yapilar].filter((v) => P(v) && kapiYeri(v.model)).sort((a, b) => a.x - b.x || a.z - b.z), T = ["KafeMasasi01", "KafeMasasi03", "KafeMasasi02"]; let i = 0;
        for (const v of E) {
            const r = Object.values(this.gruplar).flat().find((q) => q[0] === v.model && uzak([q[1], q[3]], [v.x, v.z]) < 3); if (!r) { uyari.push(`${this.ad}: ${v.model} satırı yok`); continue; }
            const n = sayilar[i % sayilar.length], [kx, kz] = kapiYeri(v.model), o = r[5], w = (katalog[v.model].taban[2] * o) - 1.3 * (this.o < 1 ? 0.85 : 1);
            const yerler = [-w, w].filter((s) => Math.abs(s - kx * o) > 2.2 * (this.o < 1 ? 0.85 : 1)).slice(0, n);
            yerler.forEach((s, k) => this.koy(T[(i + k) % 3], yerel([r[1], r[3]], r[4], s, kz * o + ileri + k * 0.6), r[4] + (karma(v.x + k, v.z) - 0.5) * 30, { olcek: this.o < 1 ? 0.85 : 1 }));
            i++;
        }
    }
    // istifler
    yuk(tur, p, yaw = 0) {
        const T = { KOLI: [["Palet01", 0, 0], ["Koli01", -0.28, -0.2, 0.17], ["Koli01", 0.3, -0.2, 0.17], ["Koli01", -0.25, 0.22, 0.17], ["Koli01", 0.32, 0.25, 0.17], ["Koli01", 0, 0, 0.53]], BALIK: [["BalikKasasi01", 0, 0], ["BalikKasasi02", 0.05, 0, 0.3], ["BalikKovasi01", 0.75, 0.05]], AG: [["AgYigini01", 0, 0], ["IstakozKapani01", 1.2, 0.1], ["IstakozKapani02", 1.2, 0.75]], FICI: [["Fici01", 0, 0], ["Fici01", 0.76, 0.05], ["Fici01", 0.38, 0.72]] };
        for (const [m, a, b, ust] of T[tur]) this.koy(m, yerel(p, yaw, a, b), yaw + (ust ? (karma(p[0] + a, p[1] + b) - 0.5) * 16 : 0), { tur: "Esya", ...(ust ? { kural: "ustunde", ek: { ust } } : {}) });
    }
    // yaz: çakışan eski küçük eşya kalkar, yeni satırlar gruplara girer
    bitir() {
        const HAREKETLI = /^(Bitki|Agaclar|Bahce|Sokak|Park|Kaya|Esya|Kiyi)$/, alcak = (r) => (katalog[r[0]]?.y?.[1] || 1) * r[5] < 0.6;
        const K = this.R.map((r) => ({ r, k: kutu(r), a: /^(Bitki)$/.test(r.tur), agac: r.tur === "Agaclar" }));
        for (const g of Object.keys(this.gruplar)) {
            const tur = g.split("/")[1];
            this.gruplar[g] = this.gruplar[g].filter((e) => {
                if (e[7]?.tasarim) return true;
                const yakin = K.filter((q) => Math.abs(q.r[1] - e[1]) < 30 && Math.abs(q.r[3] - e[3]) < 30 && !q.a && q.r[6] !== "sabit" && q.r[6] !== "ustunde"); if (!yakin.length) return true;
                const agac = tur === "Agaclar", k = agac ? null : kutu(e);
                for (const q of yakin) {
                    const d = agac ? Math.min(...q.k.map((c) => uzak(c, [e[1], e[3]]))) : q.agac ? Math.min(...k.map((c) => uzak(c, [q.r[1], q.r[3]]))) : cokgenUzak(k, q.k);
                    if (HAREKETLI.test(tur) && !["sabit", "duvar"].includes(e[6]) && d < (agac && q.agac ? 3.5 : 1)) { this.kalkan = (this.kalkan || 0) + 1; return false; }
                    if ((tur === "Evler" || tur === "Yapilar") && !q.agac && d < 1 && d > 0.05 && !alcak(q.r) && !/Kopru|Rihtim|Iskele|Kule|Fener|Conveyor|Pipe/.test(e[0] + q.r[0])) uyari.push(`${this.ad}: ${q.r[0]} ${q.r[1]},${q.r[3]} ↔ ${e[0]} ${d.toFixed(2)} m`);
                    if ((tur === "Evler" || tur === "Yapilar") && !q.agac && d === 0 && !/Kopru|Rihtim|Iskele|Conveyor|Pipe/.test(e[0] + q.r[0])) uyari.push(`${this.ad}: ${q.r[0]} ${q.r[1]},${q.r[3]} İÇİNDE ${e[0]}`);
                }
                return true;
            });
        }
        const TAKIM = [/^(Masa01|Sandalye0|Tabure|Cardak|Pergola|KafeMasasi|Semsiye|Sezlong|Piknik)/, /^(MeyveTezgahi|BalikTezgahi|CicekTezgahi|EkmekTezgahi|PazarCardagi|MeyveKasasi|SebzeSepeti|EkmekSepeti|UnCuvali|PeynirYigini|BalikKasasi|BalikKovasi|KarpuzYigini|KabakYigini|TasFirin)/, /^(AgYigini|Istakoz|Halat|Fici)/];
        for (let i = 0; i < K.length; i++) for (let j = i + 1; j < K.length; j++) {
            const a = K[i], b = K[j]; if (a.a || b.a || a.agac || b.agac || alcak(a.r) || alcak(b.r) || a.r[6] === "ustunde" || b.r[6] === "ustunde" || a.r[6] === "sabit" || b.r[6] === "sabit" || TAKIM.some((t) => t.test(a.r[0]) && t.test(b.r[0]))) continue;
            const d = cokgenUzak(a.k, b.k); if (d < 1 && d > 0.05) uyari.push(`${this.ad}: ${a.r[0]} ${a.r[1]},${a.r[3]} ↔ ${b.r[0]} ${d.toFixed(2)} m`);
        }
        for (const r of this.R) { const g = `${this.bolge}/${r.tur}`; delete r.tur; (this.gruplar[g] ??= []).push(r); }
        if (this.tarhlar.length) (this.Y.tarhlar ??= []).push(...this.tarhlar.map((t) => ({ ...t, tasarim: this.ad })));
        rapor.push(`${this.ad}: ${this.kalkan || 0} eski parça kalktı, ${this.R.length} parça kondu, ${this.tarhlar.length} tarh`);
    }
}

const F = "Featherby Isle", V = "Villamar";
const alanNok = (ada, ad) => yer.adalar.find((q) => q.ad === ada).alanlar.find((q) => q.ad === ad).noktalar;
const genislet = (P, d) => { const m = P.reduce((t, p) => [t[0] + p[0] / P.length, t[1] + p[1] / P.length], [0, 0]); return P.map((p) => { const u = birim(m, p); return [p[0] + u[0] * d, p[1] + u[1] * d]; }); };
const EV_DEGIL = (r, tur) => !["Evler", "Yapilar", "Gorev", "Tekneler", "Citler"].includes(tur) && r[6] !== "duvar" && !/Kapi(Saksi)|Tente|DuvarFeneri/.test(r[0]);

// önceki çalıştırmanın izi (dosya zaten işlenmişse)
for (const a of yer.adalar) { a.tarhlar = []; a.teraslar = (a.teraslar || []).filter((t) => !t.tasarim); }
if (Object.values(plan.adalar).some((g) => Object.values(g).some((rs) => rs.some((r) => r[7]?.tasarim)))) throw new Error("Yerlestirme.json zaten işlenmiş: zinciri PlanCiz'den başlat");

// ==================== Featherby ====================

// ---------- Plume Square: çeşme, çevresinde yedi kiraz tarhı; batıda pazar, güneyde kafeler, kuzeyde Meclis ----------
{
    const y = new Yer(F, "Plume Square", "Plume Square", 0.63), c = [-2810, -60];
    y.temizle(genislet(alanNok(F, "Plume Square"), 3), EV_DEGIL);
    for (const [a0, a1, n] of [[3, 31, 2], [59, 79, 1], [101, 121, 1], [162, 191, 2], [205, 234, 2], [256, 280, 2], [292, 316, 2]]) {
        y.yay(c, 19.5, a0, a1, 2.3, { agac: [["Kiraz01", 1], ["Yaprak02", 0.8]], adet: n, cicek: n * 4 });
        y.lamba(cember(c, 23.9, (a0 + a1) / 2), c);
    }
    for (const a of [0, 90, 180, 270]) y.bank(cember(c, 9.5, a), c);
    // Meclis önü: anıt, iki bayrak, ilan yerine posta kutusu
    y.koy("KusAniti01", [-2810, -31], 180); y.koy("BayrakDirek02", [-2816.2, -28], 180); y.koy("BayrakDirek02", [-2803.8, -28], 180);
    for (let i = 0; i < 8; i++) y.koy(["CicekObekSari01", "CicekObekBeyaz01"][i % 2], cember([-2810, -31], 2.1, i * 45), i * 45, { olcek: 0.8, tur: "Bitki" });
    y.koy("KusPostaKutusu01", [-2796.5, -27.5], 180); y.koy("YonDirek01", [-2828, -36], 0, { olcek: 0.85 });
    // pazar: batı kenarda üç tezgâh, malları yanlarında
    [["MeyveTezgahi01", 172, "MeyveKasasi01"], ["CicekTezgahi01", 182, "CicekKasasi01"], ["EkmekTezgahi01", 192, "EkmekSepeti01"]].forEach(([m, a, mal]) => {
        const p = cember(c, 31, a), yaw = bakis(birim(p, c)); y.koy(m, p, yaw, { olcek: 0.85 }); y.koy(mal, yerel(p, yaw, 1.62, 0.1), yaw, { olcek: 0.9 });
    });
    y.koy("MeyveArabasi01", cember(c, 30, 203), 60, { olcek: 0.8 });
    // kuşların oyun yeri: doğuda tünekler ve kuş banyosu
    y.koy("KusBanyosu01", cember(c, 31.5, 12), 0); for (const a of [2, 12, 22]) y.koy("TunekDiregi01", cember(c, a === 12 ? 35.4 : 32, a), a * 7);
    // kafeler
    y.kafe((v) => v.x > -2822 && v.x < -2790 && v.z < -95 && v.z > -112, 3, [2, 1, 2]);
    y.kafe((v) => v.x < -2850 && v.x > -2862 && v.z < -48 && v.z > -78, 2.8, [1, 0, 1]);
    y.koy("CopKutusu01", [-2815.5, -90.6], 0); y.koy("CopKutusu01", [-2838, -58.5], 0);
    y.bitir();
}

// ---------- Harbor Square: gölgeli ağaç yuvarlağı, denize bakan banklar, küçük kafe ----------
{
    const y = new Yer(F, "Harbor Square", "Featherby Harbor", 0.63), m = [-2465.5, -327];
    y.temizle(genislet(alanNok(F, "Harbor Square"), 6), EV_DEGIL);
    y.daire(m, 3.1, { cicek: 9 }); y.koy("Cinar01", m, 20, { olcek: 0.8, tur: "Agaclar" });
    y.tarh([[-2470, -305.2], [-2458, -309]], 1.4, { agac: [["Kiraz01", 0.85]], adet: 2, cicek: 6 });
    y.tarh([[-2452, -310.9], [-2442, -314]], 1.4, { agac: [["Kiraz01", 0.85]], adet: 2, cicek: 6 });
    y.koy("KafeMasasi03", [-2458.4, -333.5], 20, { olcek: 0.85 }); y.koy("KafeMasasi01", [-2473, -333.6], 0, { olcek: 0.85 }); y.koy("KafeMasasi02", [-2474.5, -322], 80, { olcek: 0.85 });
    y.lamba([-2475, -328.5], m); y.lamba([-2457, -326.5], m); y.lamba([-2441, -319.5], [-2447, -323]);
    y.koy("YonDirek01", [-2454.8, -313.6], 200, { olcek: 0.85 }); y.koy("CopKutusu01", [-2461.4, -334.5], 0);
    y.bitir();
}

// ---------- Featherby rıhtımı: kuzeyde yeşil uç, balık pazarı, yük istifi, liman ofisi önü, ağ onarımı, güneyde seyir ucu ----------
{
    const y = new Yer(F, "Featherby Quay", "Featherby Harbor", 0.63), R = genislet(alanNok(F, "Featherby Quay"), 1);
    y.temizle(R, (r, tur) => EV_DEGIL(r, tur) && r[6] !== "sabit" && r[0] !== "BaglamaBabasi01");
    const dogu = (p) => [p[0] + 5, p[1]];
    y.tarh([[-2430, -326.5], [-2415, -331.8]], 1.7, { agac: [["Kiraz01", 0.9], ["Yaprak02", 0.8]], adet: 3, cicek: 8 });
    y.bank([-2418, -335.2], [-2400, -341]); y.bank([-2425, -332.8], [-2410, -345]);
    // balık pazarı: hale paralel iki sıra tezgâh, yüzleri birbirine dönük
    for (const z of [-345.5, -350.8, -356.1]) {
        y.koy("BalikTezgahi01", [-2413.5, z], 90, { olcek: 0.85 }); y.yuk("BALIK", [-2413.6, z + 1.55], 90);
        y.koy("BalikTezgahi01", [-2406.6, z], 270, { olcek: 0.85 });
    }
    // yük alanı: düzenli istif, arabalar yan yana, tartı
    for (const x of [-2430, -2426.8, -2423.6]) for (const z of [-376, -379.2]) y.yuk("KOLI", [x, z], 0);
    for (const x of [-2430.4, -2428.4, -2426.4]) y.koy("KargoArabasi01", [x, -385.5], 0, { tur: "Esya" });
    y.koy("PaketTartisi01", [-2422.6, -385], 90, { tur: "Esya" }); y.yuk("FICI", [-2431, -390.5]);
    // iskele başlarında yük bekleme yerleri
    for (const z of [-384, -434]) { y.yuk("KOLI", [-2403, z], 90); y.yuk("KOLI", [-2403, z - 3.2], 90); y.koy("KargoArabasi01", [-2403.4, z + 3.4], 90, { tur: "Esya" }); y.yuk("FICI", [-2403.4, z + 6.2]); }
    // liman ofisi önü: kapının iki yanında tarh, denize bakan bank, bayrak
    for (const [a, b] of [[-415.5, -409.4], [-402.6, -396.5]]) { y.tarh([[-2413.6, a], [-2413.6, b]], 1.5, { agac: [["Kiraz01", 0.85]], adet: 1, cicek: 4 }); y.bank([-2410.3, (a + b) / 2], [-2380, (a + b) / 2]); }
    y.koy("BayrakDirek02", [-2417.6, -418], 90); y.koy("CopKutusu01", [-2410.3, -406], 0);
    // ağ onarımı: Net Loft'un önü
    for (const z of [-450.5, -457.5, -464.5]) y.yuk("AG", [-2413.5, z], 90);
    y.koy("HalatRulosu02", [-2411.4, -454], 0, { tur: "Esya" }); y.koy("AgYigini02", [-2411.6, -461], 0, { tur: "Esya" });
    // güney ucu: ağaç yuvarlağı ve banklar
    y.daire([-2420, -480.5], 2.6, { cicek: 7 }); y.koy("Yaprak02", [-2420, -480.5], 0, { olcek: 0.9, tur: "Agaclar" });
    y.bank([-2414.6, -484], [-2390, -495]); y.bank([-2414.6, -477], [-2390, -477]);
    for (const z of [-339.5, -368.5, -392.6, -421.5, -443.5, -471]) y.lamba([-2416, z], dogu([-2416, z]));
    y.bitir();
}

// ---------- South Meadow uğrağı (not 24): çardak, ağaç gölgesi, denize bakan banklar; yola patika ----------
{
    const y = new Yer(F, "South Meadow Rest", "Featherby Harbor", 0.63), m = [-2540, -483];
    y.temizle([[-2556, -500], [-2524, -500], [-2524, -466], [-2556, -466]], EV_DEGIL);
    y.teras(m, 4.6);
    y.koy("Cardak01", m, 180, { olcek: 0.9 }); y.koy("Masa01", m, 180, { olcek: 0.8 }); for (const s of [-1, 1]) y.koy("Sandalye02", [m[0] + s * 0.75, m[1]], s * -90, { olcek: 0.85 });
    y.koy("Yaprak03", [-2549.5, -479], 40, { olcek: 0.8, tur: "Agaclar" }); y.koy("Kiraz01", [-2531.5, -476.5], 10, { tur: "Agaclar" }); y.koy("Yaprak02", [-2550.5, -489.5], 90, { olcek: 0.8, tur: "Agaclar" });
    y.bank([-2544.5, -489.6], [-2541, -540]); y.bank([-2536, -490], [-2532, -540]); y.koy("CopKutusu01", [-2540.2, -489.9], 0); y.koy("PiknikSepeti01", [-2546.6, -481.2], 30); y.koy("TunekDiregi01", [-2530.5, -486], 0);
    y.lamba([-2534, -479.5], m);
    let en = { u: 1e9 }; for (const w of y.Y.yollar) if (w.noktalar?.length > 1 && !w.parkYolu) { const q = cizgiYakin(m, w.noktalar); if (q.u < en.u) en = { ...q, w }; }
    const d = birim(m, en.q), bas = [m[0] + d[0] * 4.2, m[1] + d[1] * 4.2], orta = ara(bas, en.q, 0.5);
    y.patika("South Meadow Path", [bas, [orta[0] - d[1] * 3, orta[1] + d[0] * 3], en.q]);
    rapor.push(`  patika: ${en.w.ad} yoluna ${en.u.toFixed(0)} m`);
    y.bitir();
}

// ---------- StorkWorks avlusu: ağaçlı giriş, yükleme alanı, kazan dairesine bağlı kazanlar ve silolar, mola yeri ----------
{
    const y = new Yer(F, "StorkWorks", "StorkWorks", 0.63), P = genislet(alanNok(F, "Factory Yard"), -0.5), B = genislet(alanNok(F, "StorkWorks Garden"), 3);
    y.temizle(P, (r, tur, p) => !icinde(p, B) && (EV_DEGIL(r, tur) || /^(Boru|BuharKazani|BuharMotoru|DisliMakine|KucukBaca)/.test(r[0])));
    // giriş yolu: iki yanda ağaçlı tarh, salonun ön köşelerinde bayraklar
    for (const x of [-2626, -2606]) { y.tarh([[x, 344], [x, 371]], 2, { agac: [["Kiraz01", 1], ["Yaprak02", 0.85]], adet: 4, cicek: 12 }); y.lamba([x + Math.sign(x + 2616) * -3.6, 357.5], [-2616, 357.5]); }
    y.koy("BayrakDirek02", [-2662, 375.5], 180); y.koy("BayrakDirek02", [-2578, 375.5], 180);   // ön köşelerde: kapıya iniş hattı boş (Oturum 42)
    for (const [x, z] of [[-2621, 300], [-2611, 318], [-2621, 332]]) y.lamba([x, z], [-2616, z]);
    // güney çimi: çitin içinde ağaç sırası
    y.tarh([[-2686, 299], [-2627, 299]], 3.6, { duvar: false, agac: [["Yaprak03", 0.75], ["Kiraz01", 1], ["Yaprak02", 0.9]], adet: 6 });
    y.tarh([[-2604, 300.5], [-2512, 300.5]], 4, { duvar: false, agac: [["Yaprak03", 0.75], ["Kiraz01", 1], ["Yaprak02", 0.9]], adet: 9 });
    // orta avlu: yolun iki yanında ağaçlı dinlenme yerleri
    y.tarh([[-2600, 319], [-2562, 322]], 3.4, { duvar: false, agac: [["Yaprak02", 0.9], ["Kiraz01", 1]], adet: 5 }); for (const x of [-2592, -2580, -2568]) y.bank([x, 324.9], [x, 340]); y.koy("CopKutusu01", [-2574, 324.8], 0);
    y.tarh([[-2652, 452], [-2592, 447]], 4, { duvar: false, agac: [["Yaprak02", 0.9], ["Yaprak03", 0.75], ["Kiraz01", 1]], adet: 7 }); for (const x of [-2640, -2622, -2604]) y.bank([x, 444.4 - (x + 2622) * 0.083], [x, 420]);
    y.tarh([[-2536, 417.5], [-2502, 417.5]], 3, { duvar: false, agac: [["Kiraz01", 1], ["Yaprak02", 0.9]], adet: 5 });
    // kuzey çimi ve mola yeri (Staff Lounge önü)
    y.tarh([[-2676, 482], [-2562, 476]], 5, { duvar: false, agac: [["Yaprak03", 0.8], ["Yaprak02", 0.9], ["Kiraz01", 1]], adet: 10 });
    [["KafeMasasi03", -2700, 441.5], ["KafeMasasi01", -2694.5, 440.5], ["KafeMasasi03", -2698, 436.6]].forEach(([m, x, z], i) => y.koy(m, [x, z], i * 35, { olcek: 0.85 }));
    y.bank([-2706.5, 443], [-2706.5, 430]); y.koy("TunekDiregi01", [-2706, 437], 0); y.koy("CopKutusu01", [-2690.8, 443.4], 0); y.lamba([-2683, 443], [-2690, 441]);
    // Head Office önü
    for (const s of [-1, 1]) { y.tarh([[-2700 + s * 5.4, 314.4], [-2700 + s * 11.5, 314.4]], 1.3, { cicek: 8, agac: [["Selvi03", 0.7]], adet: 1 }); y.koy("BayrakDirek02", [-2700 + s * 13.4, 314.4], 180); }
    y.lamba([-2688, 308], [-2688, 311]); y.lamba([-2660, 308.6], [-2660, 312]);
    { const w = y.Y.yollar.find((q) => q.ad === "StorkWorks Garden Path 1"), ek = { ...w }; y.patika(w.ad, [[-2694.6, 353.7], [-2694.7, 343.6], [-2689, 341.9], [-2682.6, 340.4], [-2681.6, 331], [-2681.8, 312]], 2); Object.assign(y.Y.yollar[y.Y.yollar.length - 1], { ...ek, noktalar: y.Y.yollar[y.Y.yollar.length - 1].noktalar }); }
    // yükleme alanı (Swaddle Store önü): solda koli, sağda beşik istifi, arabalar yan yana
    for (const x of [-2524, -2520.8, -2517.6]) y.yuk("KOLI", [x, 374.2]);
    for (let i = 0; i < 3; i++) for (let j = 0; j < 2; j++) for (const x0 of [-2502, -2496.4]) y.koy("Besik01", [x0 + i * 1.05, 374.6 - j * 0.66], 0, { tur: "Esya" });
    for (const x of [-2524, -2522, -2520]) y.koy("KargoArabasi01", [x, 368.6], 0, { tur: "Esya" });
    y.koy("PaketTartisi01", [-2514.4, 374.4], 0, { tur: "Esya" }); y.lamba([-2516, 366.5], [-2510, 366]); y.lamba([-2503.5, 370.5], [-2509, 368]);
    for (const [x, z] of [[-2590, 334.5], [-2560, 333.5], [-2532, 342.5]]) y.lamba([x, z], [x, z + 5]);
    // salonun arkası: sevkiyat arabaları ve koliler
    for (const x of [-2612, -2608.8, -2605.6]) y.yuk("KOLI", [x, 424.5]); for (const x of [-2600, -2598, -2596, -2594]) y.koy("KargoArabasi01", [x, 424.2], 0, { tur: "Esya" });
    y.lamba([-2616, 425.5], [-2616, 435]); y.lamba([-2588, 425.5], [-2588, 435]);
    // kazan dairesinin arkası: iki kazan ve ortada buhar motoru; borular duvara ve birbirine girer
    const kY = 5.95, boru = (p, yaw, ek = {}) => y.koy("BoruDuz01", p, yaw, { tur: "Yapilar", kural: "sabit", y: kY, ...ek });
    for (const x of [-2536, -2520]) { y.koy("BuharKazani01", [x, 468.6], 180, { tur: "Yapilar" }); boru([x, 461.97], 0, { olcek: 1.35 }); }
    y.koy("BuharMotoru01", [-2528, 468.4], 180, { tur: "Yapilar" }); boru([-2526.75, 468.6], 90, { olcek: 1.35 });
    y.koy("BuharHatti01", [-2534.15, 468.5], 90, { tur: "Yapilar", kural: "sabit", y: 7.75 });   // sol kazandan silindire üstten iner (volanı aşar)
    // silolardan kazan dairesine kömür köprüleri
    for (const [a, b] of [[[-2487.5, 452], [-2516.2, 452]], [[-2496.6, 468.2], [-2516.2, 459]]]) { const L = uzak(a, b); y.koy("PipeBridge01", ara(a, b, 0.5), xYonu(birim(a, b)), { tur: "Yapilar", kural: "egik", olcek: L / 48 }); }
    y.bitir();
}

// ---------- Launch Tower: taş meydancık, çevreye bakan banklar, tepede kuş bayrağı ----------
{
    const y = new Yer(F, "Launch Tower", "Launch Tower", 0.63), m = [-2525, 32];
    y.temizle([[-2537, 20], [-2513, 20], [-2513, 45], [-2537, 45]], EV_DEGIL);
    y.teras(m, 10);
    for (const a of [20, 160, 215, 325]) y.koy("KusBank01", cember(m, 8, a), bakis([Math.cos(rad(a)), Math.sin(rad(a))]));
    for (const a of [-5, 185]) y.daire(cember(m, 7.6, a - 0), 1.2, { duvar: false, cicek: 6 });
    y.lamba([-2529.6, 40.4], [-2525, 40.4]); y.lamba([-2520.4, 40.4], [-2525, 40.4]);
    y.koy("BayrakDirek02", [-2525, 27.95], 180, { kural: "sabit", y: 32.22 + 15.68 });
    y.bitir();
}

// ---------- Deniz feneri: taş teras, denize bakan oturma duvarı ve banklar ----------
{
    const y = new Yer(F, "The Lighthouse", "The Lighthouse", 0.63), m = [-1924, 72];
    y.temizle([[-1942, 54], [-1906, 54], [-1906, 92], [-1942, 92]], EV_DEGIL);
    y.teras(m, 13);
    { const w = y.Y.yollar.find((q) => q.ad === "Cape Path"), N = w.noktalar, son = N[N.length - 1], d = birim(son, m); if (uzak(son, m) > 12) N.push([+(m[0] - d[0] * 11.5).toFixed(1), +(m[1] - d[1] * 11.5).toFixed(1)]); }
    const N = []; for (let i = 0; i <= 16; i++) N.push(cember(m, 12.2, 40 - i * 9)); y.duvar(N);
    for (const a of [20, -20, -60]) y.koy("KusBank01", cember(m, 9.6, a), bakis([Math.cos(rad(a)), Math.sin(rad(a))]));
    for (const s of [-1, 1]) { y.daire([m[0] + s * 4.6, m[1] + 9.4], 1.3, { duvar: false, cicek: 6 }); y.lamba([m[0] + s * 3.4, m[1] + 11.6], [m[0], m[1] + 11.6]); }
    y.koy("BayrakDirek02", [-1934.5, 76.5], 0); y.koy("YonDirek01", [-1937.6, 70.6], 270, { olcek: 0.85 }); y.koy("CopKutusu01", cember(m, 9.6, 0), 0);
    y.bitir();
}

// ==================== Villamar ====================

// ---------- Fountain Square: çeşme çevresinde çınar gölgeleri, kuzeybatıda pazar, doğuda portakallı belediye yolu, iki kenarda kafeler ----------
{
    const y = new Yer(V, "Fountain Square", "Fountain Square", 1), c = [2630, 4];
    y.temizle(genislet(alanNok(V, "Fountain Square"), 2), EV_DEGIL);
    for (const [a0, a1, n] of [[46, 88, 2], [122, 164, 2], [197, 242, 2], [276, 306, 1], [316, 339, 1]]) {
        y.yay(c, 21.5, a0, a1, 3, { agac: [["Cinar01", 0.85], ["Cinar01", 0.75]], adet: n, cicek: n * 6 });
        y.lamba(cember(c, 26.4, (a0 + a1) / 2), c);
    }
    for (const a of [15, 105, 180, 260]) y.bank(cember(c, 10, a), c, "TasBank01");
    // belediye yolu: iki uzun portakal tarhı, arada karşılıklı banklar, merdivenin iki yanında bayrak
    for (const s of [-1, 1]) {
        const x = 2696 + s * 8.2; y.tarh([[x, 14], [x, 40]], 1.9, { agac: [["Portakal01", 1]], adet: 5, cicek: 14 });
        for (const z of [20, 34]) y.bank([2696 + s * 4.9, z], [2696, z]); y.koy("CopKutusu01", [2696 + s * 4.9, 27], 0);
        y.koy("BayrakDirek01", [2696 + s * 11, 46], 180); y.lamba([2696 + s * 4.9, 11], [2696, 11]); y.koy("BuyukSaksi01", [2696 + s * 5.2, 44], 0);
    }
    y.koy("PostaKutusu02", [2682, 44.6], 180);
    // pazar: iki sıra tezgâh karşılıklı; malları tezgâhın yanında
    const TEZ = [["MeyveTezgahi01", "MeyveKasasi01"], ["CicekTezgahi01", "CicekKasasi01"], ["MeyveTezgahi01", "KarpuzYigini01"], ["BalikTezgahi01", "BalikKasasi01"]], ALT = [["MeyveTezgahi01", "PeynirYigini01"], ["MeyveTezgahi01", "EkmekSepeti01"], ["CicekTezgahi01", "CicekKasasi01"], ["MeyveTezgahi01", "KabakYigini01"]];
    for (let i = 0; i < 4; i++) for (const [L, z, yaw] of [[TEZ, 37, 180], [ALT, 29.5, 0]]) { const p = [2588 + i * 5.6, z], [m, mal] = L[i]; y.koy(m, p, yaw); y.koy(mal, yerel(p, yaw, m[0] === "M" ? 1.85 : 1.55, 0), yaw); }
    y.koy("MeyveArabasi01", [2582.5, 33], 90); y.lamba([2584.5, 25.5], [2590, 33]); y.lamba([2609.5, 38], [2604, 33]);
    // güneybatı: saat ve dondurmacı
    y.koy("SokakSaati01", [2594, -8], 90); y.koy("DondurmaArabasi01", [2603, -19], 30); y.bank([2592, -16], [2603, -14]); y.bank([2598, -23], [2604, -12]); y.koy("CopKutusu01", [2589.5, -12.5], 0); y.lamba([2586, -19], [2596, -14]);
    // güneydoğu köşesi: ağaç yuvarlağı ve banklar
    y.daire([2671, -11], 3.2, { cicek: 9 }); y.koy("Cinar01", [2671, -11], 60, { olcek: 0.85, tur: "Agaclar" }); for (const a of [60, 180, 300]) y.bank(cember([2671, -11], 5.4, a), cember([2671, -11], 12, a), "Bank01"); y.lamba([2664, -17], [2671, -16]);
    // sokak ağızlarında büyük saksılar
    for (const p of [[2577.5, -5], [2577.5, 11.5], [2611, 40.5], [2628, 40.5], [2618.6, -31.5], [2684.5, -10.5]]) y.koy("BuyukSaksi01", p, 0);
    // kafeler: kuzey ve güney dükkânların önü
    y.kafe((v) => v.x > 2625 && v.x < 2675 && v.z > 45 && v.z < 65, 4.2, [2, 1, 2, 1]);
    y.kafe((v) => v.x > 2622 && v.x < 2676 && v.z < -34 && v.z > -56, 4.2, [1, 2, 1, 2]);
    y.kafe((v) => v.x > 2576 && v.x < 2616 && v.z < -28 && v.z > -50, 4.2, [1, 0, 1]);
    y.lamba([2650, 39], [2650, 20]); y.lamba([2650, -27], [2650, -10]); y.koy("CopKutusu01", [2646, 39], 0); y.koy("CopKutusu01", [2646, -27.5], 0);
    y.bitir();
}

// ---------- Market Street fırıncısı: iki dükkânın arasındaki boşlukta ekmek tezgâhı ----------
{
    const y = new Yer(V, "Market Street fırıncısı", "Old Town", 1), p = [2363.3, 0.4];
    y.koy("EkmekTezgahi01", p, 173.2); y.koy("UnCuvali01", yerel(p, 173.2, 1.45, -0.35), 160);
    y.bitir();
}

// ---------- Nonna's Corner: kuyu, asmalı masa ve taş fırın, yaşlı zeytinin çevresinde oturma duvarı ----------
{
    const y = new Yer(V, "Nonna's Corner", "Old Town", 1), k = [2325.5, 110];
    y.bolge = Object.keys(y.gruplar).find((g) => y.gruplar[g].some((r) => r[0] === "TasKuyu01" && uzak([r[1], r[3]], [2322, 103]) < 9))?.split("/")[0] || y.bolge;
    y.temizle(genislet(alanNok(V, "Nonna's Corner"), 2.5), EV_DEGIL);
    y.koy("TasKuyu01", k, 0); for (const a of [70, 250]) y.bank(cember(k, 4.6, a), k, "TasBank01");
    // fırın ve Nonna'nın masası: çardağın gölgesinde
    y.koy("TasFirin01", [2342.6, 107], 270); y.koy("UnCuvali01", [2342.7, 108.5], 0); y.koy("EkmekSepeti02", [2342.6, 105.4], 0);
    y.koy("Pergola01", [2336.4, 107], 90); y.koy("Masa01", [2336.4, 107], 0); [["Sandalye02", 0], ["Sandalye01", 90], ["Sandalye02", 180], ["Sandalye03", 270]].forEach(([m, a]) => { const p = cember([2336.4, 107], 0.78, a); y.koy(m, p, bakis(birim(p, [2336.4, 107]))); });
    y.daire([2337.5, 118.6], 3, { cicek: 8 }); y.koy("YasliZeytin01", [2337.5, 118.6], 40, { tur: "Agaclar" });
    y.koy("KafeMasasi03", [2324.6, 121], 15); y.koy("KafeMasasi02", [2329.6, 122.4], 80);
    y.tarh([[2326, 98.2], [2343.4, 98.2]], 1.5, { agac: [["Limon01", 0.9]], adet: 3, cicek: 10 });
    y.lamba([2320.8, 116], [2326, 114]); y.lamba([2331.4, 102.4], [2331, 107]); y.koy("BuyukSaksi01", [2320.2, 124], 0); y.koy("CopKutusu01", [2321.8, 105.4], 0);
    y.bitir();
}

// ---------- Fisherman's Corner: heykel yuvarlağı, çam gölgeleri, balık tezgâhları, kafe ----------
{
    const y = new Yer(V, "Fisherman's Corner", "Villamar Harbor", 1), m = [2258, -92];
    y.temizle(genislet(alanNok(V, "Fisherman's Corner"), 1.5), EV_DEGIL);
    y.daire(m, 3.2, { cicek: 10 }); y.koy("BalikciHeykeli01", m, 320); for (const a of [20, 135, 250]) y.bank(cember(m, 7, a), m, "TasBank01");
    y.tarh([[2236, -108.6], [2250, -109.8]], 1.8, { agac: [["FistikCami02", 0.8]], adet: 2, cicek: 8 });
    y.tarh([[2256, -110], [2270, -109.4]], 1.8, { agac: [["FistikCami02", 0.8]], adet: 2, cicek: 8 });
    y.tarh([[2269.8, -83], [2283.4, -93.4]], 1.6, { agac: [["FistikCami02", 0.75]], adet: 2, cicek: 8 });
    for (const [x, z] of [[2239.4, -88.6], [2244.6, -85.4]]) { const yaw = 150; y.koy("BalikTezgahi01", [x, z], yaw); y.koy("BalikKasasi01", yerel([x, z], yaw, 1.7, 0), yaw); }
    y.koy("KafeMasasi01", [2231.6, -99], 0); y.koy("KafeMasasi03", [2237, -102.6], 25); y.koy("KafeMasasi01", [2229.8, -104.6], 10); y.koy("KafeMasasi02", [2241.4, -98.4], 60);
    y.lamba([2247.4, -98.6], m); y.lamba([2262, -80], m); y.lamba([2276.5, -97.5], m); y.lamba([2233.5, -94.6], [2239, -100]);
    y.koy("YonDirek01", [2266.6, -77.2], 300); y.koy("CopKutusu01", [2245.4, -104.4], 0);
    y.bitir();
}

// ---------- South Beach (not 72): kıyıya paralel iki sıra şemsiye, her birinin altında iki şezlong; büfe önünde masalar ----------
{
    const y = new Yer(V, "South Beach", "South Beach", 1), P = [[2726, -552], [2900, -552], [2900, -488], [2726, -488]];
    y.temizle(P, (r, tur) => EV_DEGIL(r, tur) && /^(Semsiye01|Sandalye01|KafeMasasi01|EskiTop01|PiknikSepeti|Masa01|CopKutusu01|DondurmaArabasi01)/.test(r[0]));
    const engel = [[[2810, -508], 9], [[2810, -520], 7], [[2866, -503], 8]], yerler = [];
    for (const g of Object.keys(y.gruplar)) for (const r of y.gruplar[g]) if (icinde([r[1], r[3]], P) && /^(Kayik|KumKalesi|Palmiye|SokakLamba|Agav|Kiyi)/.test(r[0])) engel.push([[r[1], r[3]], 3.6]);
    for (const kot of [1.05, 1.85]) for (let x = 2747; x <= 2864; x += 8.5) {
        let z = -548; while (z < -492 && y.H.y(x, z) < kot) z += 0.25;
        const p = [x + (kot > 1.5 ? 4.2 : 0), z]; if (z >= -492 || y.H.egim(...p, 2) > 13 || engel.some(([q, r]) => uzak(p, q) < r) || yerler.some((q) => uzak(p, q) < 5.4)) continue;
        const e = 1.5, d = birim([y.H.y(p[0] + e, p[1]) - y.H.y(p[0] - e, p[1]), y.H.y(p[0], p[1] + e) - y.H.y(p[0], p[1] - e)], [0, 0]), yaw = bakis(d);
        yerler.push(p); y.koy("Semsiye01", p, yaw, { tur: "Kiyi" }); for (const s of [-1, 1]) y.koy("Sezlong01", yerel(p, yaw, s * 1.15, 0.35), yaw, { tur: "Kiyi", kural: "yatik" });
    }
    rapor.push(`  plaj: ${yerler.length} şemsiye, ${yerler.length * 2} şezlong`);
    [["KafeMasasi01", 2803.4, -497.6], ["KafeMasasi03", 2809.6, -496.2], ["KafeMasasi01", 2815.8, -497.2]].forEach(([m, a, b], i) => y.koy(m, [a, b], i * 40, { tur: "Kiyi" }));
    y.koy("CopKutusu01", [2820, -499.5], 0, { tur: "Kiyi" }); y.koy("CopKutusu01", [2861.6, -499], 0, { tur: "Kiyi" }); y.koy("DondurmaArabasi01", [2825.5, -497.6], 10, { tur: "Kiyi", kural: "yatik" });
    y.bitir();
}

// ==================== Keşif adaları (not 43–45) ====================

// ---------- Rookstone Fort: ana kapı, iç kemere giden yol, kuyulu avlu, yıkık kışla ve sütunlu salon, denize bakan toplar ----------
{
    const y = new Yer("Rookstone Fort", "Rookstone Fort", "Ada", 1), A = [-1845, 975], B = [-1775, 905], t = birim(A, B), ic = [-t[1], t[0]].map((v) => -v), duvarda = (u, g = 0) => [A[0] + t[0] * u + ic[0] * -g, A[1] + t[1] * u + ic[1] * -g];
    const sur = [[-1845, 975], [-1775, 905], [-1665, 940], [-1645, 1060], [-1735, 1130], [-1850, 1085]];
    y.temizle(sur, (r, tur) => ["Harabe", "Sokak", "Kaya"].includes(tur));
    for (const g of Object.keys(y.gruplar)) for (const r of y.gruplar[g]) if (/^SurDuvari/.test(r[0])) r[7].en = +(r[7].en * 1.045).toFixed(3);   // parçaların arasından gökyüzü görünmesin
    // ana kapı: surun gediği; iki yanı surla kapanır, bir gedik açık kalır
    const u0 = 69, yw = xYonu(t); { const h = []; for (const a of [-5, 0, 5]) for (const b of [-1.4, 1.4]) h.push(y.H.y(...yerel(duvarda(u0), yw, a, b))); y.koy("KaleKapisi01", duvarda(u0), yw, { tur: "Yapilar", kural: "sabit", y: +(Math.min(...h) + 0.15).toFixed(2) }); }
    y.koy("SurDuvari01", duvarda(u0 - 11.7), yw, { tur: "Yapilar", kural: "bina" }); y.koy("SurDuvari02_Yikik", duvarda(u0 + 14), yw, { tur: "Yapilar", kural: "bina", ek: { en: 1.36 } });
    y.patika("Fort Walk", [duvarda(u0), [-1786, 948], [-1766, 955], [-1752.5, 972], [-1760, 985], [-1767.5, 998], [-1776, 1012]], 3);
    y.patika("Tower Walk", [[-1770, 1024], [-1752, 1034], [-1737, 1036.5]], 2.4); y.patika("Hall Walk", [[-1769, 1016], [-1745, 1008], [-1718, 1004]], 2.4); y.patika("Barracks Walk", [[-1786, 1026], [-1798, 1040], [-1804, 1050]], 2.4);
    const m = [-1778, 1020]; y.teras(m, 11); y.koy("TasKuyu01", m, 0); for (const a of [30, 120, 210, 300]) y.koy("KirikSutun01", cember(m, 8.6, a + 12), a * 3, { tur: "Harabe" }); y.bank(cember(m, 7.4, 80), m, "TasBank01"); y.bank(cember(m, 7.4, 260), m, "TasBank01");
    // yıkık kışla: dört köşesi ve duvar parçaları duran dikdörtgen yapı
    const k = [-1808, 1062], ky = 20, K = (a, b) => yerel(k, ky, a, b);
    [[-11, -7, 0], [11, -7, 270], [11, 7, 180], [-11, 7, 90]].forEach(([a, b, q]) => y.koy("YikikKose01", K(a, b), ky + q, { tur: "Harabe" }));
    y.koy("YikikDuvar01", K(0, 7), ky, { tur: "Harabe" }); y.koy("YikikDuvar01", K(-11, 0), ky + 90, { tur: "Harabe" });
    y.koy("EskiSandik01", K(-7.5, 3.6), ky + 180, { tur: "Harabe" }); [[7.6, 3.8], [8.4, 3.7], [8, 3]].forEach(([a, b]) => y.koy("Fici01", K(a, b), 0, { tur: "Harabe" }));
    // sütunlu salon: iki sıra sütun, sonunda duvar
    const s = [-1700, 1000], sy = 80, S = (a, b) => yerel(s, sy, a, b);
    for (const b of [-13, -6.5, 0, 6.5]) for (const a of [-5.5, 5.5]) if (!(a > 0 && b === 0)) y.koy("KirikSutun01", S(a, b), b * 23 + a, { tur: "Harabe" });
    y.koy("YikikDuvar01", S(0, 13), sy, { tur: "Harabe" }); y.koy("YikikKose01", S(-6.4, 13.2), sy + 90, { tur: "Harabe" }); y.koy("TasObegi01", S(5.6, 0.3), 0, { tur: "Harabe" });
    // toplar: güney ve doğu surunun içinde, denize dönük; yanlarında fıçı
    for (const [p, q, n] of [[[-1775, 905], [-1665, 940], 4], [[-1665, 940], [-1645, 1060], 2]]) for (let i = 0; i < n; i++) {
        const f = n === 2 ? 0.2 + i * 0.22 : 0.2 + (i * 0.6) / (n - 1), d = birim(p, q), g = [-d[1], d[0]], c = ara(p, q, f), o = [c[0] + g[0] * 4.6, c[1] + g[1] * 4.6];
        y.koy("EskiTop01", o, xYonu(g), { tur: "Harabe", kural: "yatik" }); if (i % 2 === 0) for (const [a, b] of [[2.9, 0], [3.65, 0.1], [3.2, 0.7]]) y.koy("Fici01", [o[0] + d[0] * a + g[0] * b, o[1] + d[1] * a + g[1] * b], 0, { tur: "Harabe" });
    }
    for (const [x, z, o] of [[-1824, 1012, 0.9], [-1760, 1088, 0.8], [-1672, 1046, 0.9], [-1742, 945, 0.8]]) y.koy("FistikCami02", [x, z], x * 7, { olcek: o, tur: "Agaclar" });
    for (const g of [-1, 1]) y.koy("BayrakDirek02", yerel(duvarda(u0), yw, g * 7.4, -5), 225);
    y.koy("YonDirek01", [-1752.4, 872], 0); y.bank([-1744, 874], [-1735, 850], "Bank01");
    y.bitir();
}

// ---------- Windmill Knoll: değirmen avlusu, evle ambara giden yol, kuzey kıyısında seyir terası ----------
{
    const y = new Yer("Windmill Knoll", "Windmill Knoll", "Ada", 1), m = [2350, 1207];
    y.temizle([[2336, 1192], [2366, 1192], [2366, 1222], [2336, 1222]], (r, tur) => ["Agaclar", "Bitki", "Kaya"].includes(tur));
    y.teras(m, 12);
    { const N = y.Y.yollar.find((q) => q.ad === "Mill Track").noktalar, u = N.map((p) => uzak(p, m)), i = u[0] < u[N.length - 1] ? 0 : N.length; if (Math.min(u[0], u[N.length - 1]) > 9) N.splice(i, 0, [2357, 1213]); }
    y.patika("Mill Yard", [[2361, 1204], [2341, 1196], [2326, 1190], [2313.5, 1181]], 2.6); y.patika("Shed Path", [[2320, 1187], [2323, 1166], [2318.5, 1146]], 2.4);
    y.patika("North View Path", [[2351, 1218], [2346, 1246], [2330, 1278], [2322, 1310], [2311, 1340]], 2.2);
    const s = [2310, 1345]; y.teras(s, 6); y.bank(cember(s, 4.2, 60), cember(s, 30, 60), "Bank01"); y.bank(cember(s, 4.2, 120), cember(s, 30, 120), "Bank01"); y.koy("PiknikSepeti01", [2307, 1342.5], 20);
    y.bank([2359, 1200.5], [2362, 1190], "Bank01"); y.bank([2341.6, 1203], [2330, 1200], "Bank01"); y.koy("BuyukSaksi01", [2358.6, 1211], 0); y.koy("BuyukSaksi01", [2341.4, 1211], 0);
    y.lamba([2358, 1197.4], [2352, 1200]); y.lamba([2329, 1194.4], [2329, 1190]); y.lamba([2320.6, 1158], [2324, 1158]); y.koy("YonDirek01", [2363, 1213.5], 90);
    y.bitir();
}

// tek tek düzeltmeler: nehre sarkan taş öbeği, balıkçı evine sıkışan çiçek kasası
for (const [ada, m, x, z] of [[F, "TasObegi01", -2528.4, -267.4], [V, "CicekKasasi01", 2087.1, -284.3]]) for (const g of Object.keys(plan.adalar[ada])) plan.adalar[ada][g] = plan.adalar[ada][g].filter((r) => !(r[0] === m && uzak([r[1], r[3]], [x, z]) < 1.5));

// ==================== Park ortaları (hata notu 3, Oturum 44) ====================

// Halka patikanın içi bomboş çim kalmaz: en boş yere sırayla bir merkez (ağaç halkası, çiçek bahçesi, çardak) ya da küçük koru konur.
// Ortada yine konulacak açıklık kalır: en büyük boş daire verilen yarıçapın altına inince durulur.
const PARK_ORTASI = {
    [F]: { "Grove Green": [11, "agac", "cicek", "koru"], "Tower Green": [23, "koru", "koru", "koru", "koru"], "River Green": [14, "cicek"] },
    [V]: { "Old Town Gardens": [15, "cicek", "koru"], "Harbor Green": [16, "agac", "koru"], "Fountain Gardens": [17, "agac", "koru", "koru"], "Riverside Park": [18, "cardak", "agac", "koru", "koru"], "Crescent Green": [15, "cicek", "koru"], "Seabreeze Park": [15, "koru"] },
};
for (const [ada, parklar] of Object.entries(PARK_ORTASI)) for (const [ad, [hedef, ...turler]] of Object.entries(parklar)) {
    const P = alanNok(ada, ad), kapali = [...P, P[0]], kus = ada === F, o = kus ? 0.63 : 1, k = kus ? 0.8 : 1;
    const x = P.map((p) => p[0]), z = P.map((p) => p[1]), kutuP = [Math.min(...x), Math.min(...z), Math.max(...x), Math.max(...z)];
    const yakinda = (p) => p[0] > kutuP[0] - 6 && p[0] < kutuP[2] + 6 && p[1] > kutuP[1] - 6 && p[1] < kutuP[3] + 6;
    const bolge = Object.keys(plan.adalar[ada]).some((g) => g === `${ad}/Park`) ? ad : Object.keys(plan.adalar[ada]).find((g) => g.endsWith("/Park") && plan.adalar[ada][g].some((r) => icinde([r[1], r[3]], P)))?.split("/")[0];
    if (!bolge) { uyari.push(`${ad}: park grubu yok`); continue; }
    let sira = 0;
    for (const tur of turler) {
        const y = new Yer(ada, `${ad} ortası ${++sira}`, bolge, o), esya = Object.entries(y.gruplar).filter(([g]) => !g.endsWith("/Citler")).flatMap(([, rs]) => rs).map((r) => [r[1], r[3]]).filter(yakinda);
        const yollar = y.Y.yollar.filter((w) => w.noktalar?.length > 1 && w.noktalar.some(yakinda));
        let en = { r: 0 };
        for (let i = kutuP[0]; i < kutuP[2]; i += 1.5) for (let j = kutuP[1]; j < kutuP[3]; j += 1.5) {
            const p = [i, j]; if (!icinde(p, P)) continue;
            let r = cizgiYakin(p, kapali).u; if (r <= en.r) continue;
            for (const e of esya) { r = Math.min(r, uzak(e, p)); if (r <= en.r) break; } if (r <= en.r) continue;
            for (const w of yollar) r = Math.min(r, cizgiYakin(p, w.noktalar).u - w.genislik / 2);
            if (r > en.r) en = { r, m: p };
        }
        if (en.r <= hedef) { rapor.push(`  ${ad}: en boş yer ${en.r.toFixed(0)} m, yeterli`); break; }
        const m = en.m, R = en.r, egim = Math.max(...[0, 60, 120, 180, 240, 300].map((a) => Math.abs(y.H.y(...cember(m, 5 * k, a)) - y.H.y(...m))));
        const donus = karma(m[0], m[1]) * 360, buyuk = kus ? ["Yaprak03", 0.85] : ["Cinar01", 0.95], golge = kus ? [["Kiraz01", 0.95], ["Yaprak02", 0.8], ["Elma01", 0.9]] : [["Yaprak01", 1], ["Kiraz01", 1.1], ["Yaprak02", 1]];
        // merkezden halka patikaya iki yana bağlanan yol
        const bagla = (r0) => {
            const halka = y.Y.yollar.find((w) => w.ad === `${ad} Loop`)?.noktalar; if (!halka) return;
            const q1 = cizgiYakin(m, halka).q, d1 = birim(m, q1); let q2 = null;
            for (const q of halka) { const d = birim(m, q); if (d[0] * d1[0] + d[1] * d1[1] < -0.8 && (!q2 || uzak(m, q) < uzak(m, q2))) q2 = q; }
            [q1, q2].filter(Boolean).forEach((q, i) => { const d = birim(m, q), L = uzak(m, q), s = i ? 1 : -1, orta = [m[0] + d[0] * (r0 + L) / 2 - d[1] * s * L * 0.07, m[1] + d[1] * (r0 + L) / 2 + d[0] * s * L * 0.07]; y.patika(`${ad} Cross ${sira}${i + 1}`, [[m[0] + d[0] * r0, m[1] + d[1] * r0], orta, q], kus ? 1.8 : 2.4, true); });
        };
        const cemberYol = (r) => { const N = []; for (let a = 0; a <= 360; a += 30) N.push(cember(m, r, a)); y.patika(`${ad} Ring ${sira}`, N, kus ? 1.8 : 2.4, true); };
        if (tur === "agac") {          // yaşlı ağaç: çevresinde oturma duvarı halkası ve patika
            const r = 3.2 * k; cemberYol(r + 1.5 * k + 0.6); bagla(r + 1.5 * k + 0.6);
            y.daire(m, r, { cicek: 9 }); y.koy(buyuk[0], m, donus, { olcek: buyuk[1], tur: "Agaclar" });
            for (const a of [40, 220]) y.lamba(cember(m, r + 3.4 * k + 0.9, donus + a), m);
            y.koy("CopKutusu01", cember(m, r + 3.3 * k + 0.9, donus + 70), 0);
        } else if (tur === "cicek") {  // çiçek bahçesi: ortada kuş banyosu, çevresinde dört yay tarh, aralarından geçilir
            cemberYol(3.1 * k); bagla(3.1 * k + 0.2);
            y.koy("KusBanyosu01", m, donus, { olcek: kus ? 1 : 1.3 });
            const halka = y.Y.yollar.find((w) => w.ad === `${ad} Loop`)?.noktalar, b0 = halka ? (Math.atan2(cizgiYakin(m, halka).q[1] - m[1], cizgiYakin(m, halka).q[0] - m[0]) * 180) / Math.PI : donus;
            for (let i = 0; i < 4; i++) { y.yay(m, 6.3 * k, b0 + 17 + i * 90, b0 + 73 + i * 90, 1.15 * k, { duvar: false, cicek: kus ? 7 : 9 }); if (i % 2) y.bank(cember(m, 8.6 * k, b0 + 45 + i * 90), m); }
        } else if (tur === "cardak") { // gölgelik: taş zemin, altında masa, iki yanında bank
            y.teras(m, 5 * k); bagla(5 * k - 0.4);
            y.koy(kus ? "Cardak01" : "Pergola01", m, donus, { olcek: kus ? 0.9 : 1.1 }); y.koy("Masa01", m, donus, { olcek: kus ? 0.8 : 1 });
            [0, 90, 180, 270].forEach((a, i) => { const p = cember(m, 0.82 * k, 90 - donus - a); y.koy(`Sandalye0${(i % 3) + 1}`, p, bakis(birim(p, m)), { olcek: kus ? 0.85 : 1 }); });
            for (const a of [50, 130, 230, 310]) { const p = cember(m, 7.4 * k, 90 - donus + a); y.koy(golge[a % 3][0], p, a * 3, { olcek: golge[a % 3][1], tur: "Agaclar" }); }
            y.koy("CopKutusu01", cember(m, 4.4 * k, 90 - donus + 90), 0);
        } else {                       // koru: beş ağaçlık gölge, altında örtü ve sepet, açık çime bakan bank
            const w = Math.min(R - 5, kus ? 6 : 8);
            [[0.95, 10], [0.8, 88], [1.05, 150], [0.75, 222], [1, 300]].forEach(([u, a], i) => { const [mo, ol] = golge[(i + sira) % 3], p = cember(m, w * u, donus + a); y.koy(mo, p, a * 7, { olcek: ol, tur: "Agaclar" }); });
            y.koy("Battaniye01", cember(m, w * 0.2, donus), donus, { olcek: kus ? 0.9 : 1.15, kural: "yatik" }); y.koy("PiknikSepeti01", cember(m, w * 0.2 + 1.1 * k, donus + 15), donus + 40);
            const b = cember(m, w * 0.55, donus + 190); y.bank(b, m);
            for (let i = 0; i < 9; i++) y.koy(["CicekObekBeyaz01", "CicekObekSari01", "CicekObekMor01"][i % 3], cember(m, w * (0.45 + 0.6 * karma(i, m[0])), donus + 40 * i + 17), i * 40, { olcek: 0.8, tur: "Bitki" });
        }
        y.bitir(); if (egim > 0.6) rapor.push(`  ${y.ad}: zemin ${egim.toFixed(1)} m eğimli`);
        // parkın eşyası tek grupta durur
        if (bolge === ad) for (const g of ["Agaclar", "Bitki", "Sokak"]) if (y.gruplar[`${ad}/${g}`]) { y.gruplar[`${ad}/Park`].push(...y.gruplar[`${ad}/${g}`]); delete y.gruplar[`${ad}/${g}`]; }
        rapor.push(`  ${ad} ${tur}: ${m.map((v) => v.toFixed(0))}, boş daire ${R.toFixed(0)} m`);
    }
}

// ==================== Bütün ana adalar ====================

const TEZGAH = /^(MeyveTezgahi|BalikTezgahi|CicekTezgahi|EkmekTezgahi|PazarCardagi|MeyveArabasi|TasFirin)/, PAZAR = /^(MeyveKasasi|SebzeSepeti|EkmekSepeti|PeynirYigini|KarpuzYigini|KabakYigini|UnCuvali)/;
for (const ada of [F, V]) {
    const G = plan.adalar[ada], hepsi = Object.values(G).flat(), say = { pazar: 0, top: 0, sandalye: 0, kafe: 0, ip: 0 };
    const tez = hepsi.filter((r) => TEZGAH.test(r[0])).map((r) => [r[1], r[3]]), masa = hepsi.filter((r) => r[0] === "Masa01").map((r) => [r[1], r[3]]);
    for (const g of Object.keys(G)) {
        const tur = g.split("/")[1];
        G[g] = G[g].filter((r) => {
            const p = [r[1], r[3]];
            if (PAZAR.test(r[0]) && tur !== "Tarla" && !tez.some((q) => uzak(p, q) < 3.2)) { say.pazar++; return false; }   // dükkân önünde tek başına ekmek, peynir, sepet
            if (r[0] === "EskiTop01" && r[5] < 0.6) { say.top++; return false; }                                          // eski savaş topu: oyuncak top yerine konmuştu
            return true;
        });
        for (const r of G[g]) {
            if (r[7]?.tasarim) continue; const p = [r[1], r[3]];
            if (r[0] === "Sandalye01") { const m = masa.reduce((a, q) => (uzak(q, p) < uzak(a, p) ? q : a), [1e9, 1e9]), t = Math.floor(karma(...(uzak(m, p) < 2.5 ? m : p)) * 3); if (t) { r[0] = `Sandalye0${t + 1}`; say.sandalye++; } }
            if (r[0] === "KafeMasasi01") { const t = karma(p[0] + 3, p[1]); if (t > 0.45) { r[0] = t > 0.75 ? "KafeMasasi02" : "KafeMasasi03"; say.kafe++; } }
        }
    }
    // çamaşır ipi: yalnızca eski kentin arka aralıklarında, iki ev duvarı arasında
    if (ada === V) {
        const A = yer.adalar.find((q) => q.ad === ada), H = yukseklikOku(ada), konan = [];
        const E = []; for (const g of Object.keys(G)) if (g.endsWith("/Evler")) for (const r of G[g]) E.push({ r, k: kutu(r), b: g.split("/")[0] });
        const cevre = Object.entries(G).filter(([g]) => !/Evler|Bitki/.test(g)).flatMap(([, rs]) => rs);
        for (const a of E) for (const b of E) {
            if (a === b || konan.length >= 10 || a.r[1] > b.r[1] || Math.abs(a.r[1] - b.r[1]) > 26 || Math.abs(a.r[3] - b.r[3]) > 26) continue;
            for (let i = 0; i < 4; i++) {   // a'nın bir duvarının ortasından dik ışın, b'nin duvarına
                const p = ara(a.k[i], a.k[(i + 1) % 4], 0.5), d = birim(a.k[i], a.k[(i + 1) % 4]), n = [d[1], -d[0]]; let L = 0;
                if (icinde([p[0] + n[0] * 0.3, p[1] + n[1] * 0.3], a.k)) continue;
                for (let t = 0.3; t < 9 && !L; t += 0.1) if (icinde([p[0] + n[0] * t, p[1] + n[1] * t], b.k)) L = t;
                if (L < 5 || L > 8) continue;
                const o = [p[0] + (n[0] * L) / 2, p[1] + (n[1] * L) / 2];
                if (A.yollar.some((w) => w.noktalar?.length > 1 && cizgiYakin(o, w.noktalar).u < (w.genislik || 2) / 2 + 3) || A.evler.some((v) => uzak(o, [v.kapiX, v.kapiZ]) < 5) || konan.some((q) => uzak(q, o) < 35) || Math.abs(H.y(...p) - H.y(p[0] + n[0] * L, p[1] + n[1] * L)) > 0.8) continue;
                if (cevre.some((r) => { for (const s of [-0.4, -0.2, 0, 0.2, 0.4]) if (uzak([r[1], r[3]], [o[0] + n[0] * L * s, o[1] + n[1] * L * s]) < 1.6) return true; return false; })) continue;
                konan.push(o); (G[`${a.b}/Bahce`] ??= []).push(["CamasirIpi01", +o[0].toFixed(2), +H.y(...o).toFixed(2), +o[1].toFixed(2), +((xYonu(n) + 360) % 360).toFixed(1), 1, "egik", { en: +((L - 0.5) / 6.1).toFixed(3), tasarim: "Çamaşır ipi", sebep: "İki evin duvarı arasında" }]); say.ip++; break;
            }
        }
    }
    // tek başına kalan kısa ahşap çit: hiçbir şeyi çevirmiyorsa kalkar (hata notu 5 ve 12)
    say.cit = 0;
    for (const g of Object.keys(G)) if (g.endsWith("/Citler")) {
        const c = G[g].filter((r) => r[0] === "CitAhsap01").map((r) => { const k = kutu(r), en = uzak(k[0], k[1]) > uzak(k[1], k[2]); return { r, u: en ? [ara(k[0], k[3], 0.5), ara(k[1], k[2], 0.5)] : [ara(k[0], k[1], 0.5), ara(k[2], k[3], 0.5)] }; });
        const bak = new Set(c), sil = new Set();
        while (bak.size) {
            const ilk = [...bak][0], dizi = [ilk]; bak.delete(ilk);
            for (let i = 0; i < dizi.length; i++) for (const o of bak) if (dizi[i].u.some((p) => o.u.some((q) => uzak(p, q) < 1.3))) { dizi.push(o); bak.delete(o); }
            if (dizi.reduce((t, e) => t + uzak(...e.u), 0) < 20) dizi.forEach((e) => sil.add(e.r));
        }
        say.cit += sil.size; G[g] = G[g].filter((r) => !sil.has(r));
    }
    for (const g of Object.keys(G)) if (!G[g].length) delete G[g];
    rapor.push(`${ada}: tezgâhsız pazar eşyası ${say.pazar} kalktı, oyuncak top ${say.top} kalktı, ${say.sandalye} sandalye ve ${say.kafe} kafe masası çeşitlendi, ${say.ip} çamaşır ipi, ${say.cit} parça tek başına kısa çit kalktı`);
}

// ==================== Yaz ====================

// ---------- Rıhtımın yoldan ayrıldığı üç uç: arkaya taş zemin (Oturum 46) ----------
for (const [ada, ...r] of [["Featherby Isle", "RihtimDolgu01", -2398.66, 1.36, -333.25, 78.2, 1, "sabit"], ["Villamar", "RihtimDolgu01", 2066.98, 1.36, -251.01, 292.1, 1, "sabit"], ["Villamar", "RihtimDolgu01", 2248.21, 1.36, -55.72, 308.3, 1, "sabit"], ["Villamar", "RihtimDolgu01", 2246.03, 1.375, -53.2, 40.5, 0.5, "sabit"]]) {
    const g = plan.adalar[ada]["Ada/Yapilar"]; if (!g.some((q) => q[0] === r[0] && q[1] === r[1])) g.push(r);
}

fs.writeFileSync(path.join(kok, "Yerlestirme.json"), JSON.stringify(plan).replace(/\],\[/g, "],\n["));
fs.writeFileSync(path.join(kok, "Yerlesim_Uretilen.json"), JSON.stringify(yer));
console.log(rapor.join("\n") + (uyari.length ? `\n\nBAK (${uyari.length}):\n` + [...new Set(uyari)].join("\n") : "\n\nSıkışma ve çakışma yok"));
