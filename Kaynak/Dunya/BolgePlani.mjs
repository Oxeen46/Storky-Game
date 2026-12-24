// Bütün bölgelerin planı (Oturum 29). South Villas'ta onaylanan kurallar (KARARLAR "Bölge içi plan", "Villa sokağı",
// "Sokak eşyası", "Parklar", "Ev numaraları") iki ana adanın bütün yerleşim bölgelerine, parklarına ve doğasına uygulanır.
// South Villas ve Seabreeze Park VillaPlani.mjs'tedir; burada yalnızca ev numaraları verilir.
// Girdi: Yerlesim_Uretilen.json, Yerlestirme.json (korunacak eşyalar), ModelKatalog.json, DunyaPlani_Kiyi.json, Yukseklik.json.
// Kullanım: BolgePlaniUygula.mjs ve BolgePlaniCiz.mjs içe aktarır.

import fs from "fs";
import path from "path";
import { yukseklikOku } from "./Koyucu.mjs";

// ---------- Girdi ----------

const kok = path.dirname(new URL(import.meta.url).pathname.replace(/^\/(\w:)/, "$1"));
const oku = (ad) => JSON.parse(fs.readFileSync(path.join(kok, ad), "utf8"));
export const yer = oku("Yerlesim_Uretilen.json");
export const katalog = oku("ModelKatalog.json");
const kiyi = oku("DunyaPlani_Kiyi.json");

export const ADALAR = ["Featherby Isle", "Villamar"];
export const ELLE_PLANLI = new Set(["South Villas"]);   // VillaPlani.mjs
export const ELLE_PARK = new Set(["Seabreeze Park"]);

// ---------- Geometri ----------

const rad = (d) => (d * Math.PI) / 180;
export const ileri = (yaw) => [Math.sin(rad(yaw)), Math.cos(rad(yaw))];   // modelin önü (+Z)
export const sag = (yaw) => [Math.cos(rad(yaw)), -Math.sin(rad(yaw))];    // modelin sağı (+X)
export const ekle = (a, b, k = 1) => [a[0] + b[0] * k, a[1] + b[1] * k];
export const fark = (a, b) => [a[0] - b[0], a[1] - b[1]];
const nokta = (a, b) => a[0] * b[0] + a[1] * b[1];
export const uzun = (a) => Math.hypot(a[0], a[1]);
const birim = (a) => { const l = uzun(a) || 1; return [a[0] / l, a[1] / l]; };
const bakis = (d) => (Math.atan2(d[0], d[1]) * 180) / Math.PI;           // modelin önü d'ye bakar
const xYonu = (d) => (Math.atan2(-d[1], d[0]) * 180) / Math.PI;         // modelin +X ekseni d boyunca (çit)
const dik = (d) => [-d[1], d[0]];

export function kutuKoseleri(x, z, w, d, yaw) {
    const f = ileri(yaw), s = sag(yaw), m = [x, z];
    return [[-1, -1], [1, -1], [1, 1], [-1, 1]].map(([a, b]) => ekle(ekle(m, s, (a * w) / 2), f, (b * d) / 2));
}

export function icinde(p, poly) {
    let ic = false;
    for (let i = 0, j = poly.length - 1; i < poly.length; j = i++) {
        const [xi, zi] = poly[i], [xj, zj] = poly[j];
        if (zi > p[1] !== zj > p[1] && p[0] < ((xj - xi) * (p[1] - zi)) / (zj - zi) + xi) ic = !ic;
    }
    return ic;
}

// Çoklu çizgide en yakın nokta: konum, yön, uzaklık, boyunca mesafe (kapali: son nokta ilkine bağlanır)
export function enYakin(p, pts, kapali = false) {
    let en = { uz: 1e9 }, top = 0;
    const n = kapali ? pts.length : pts.length - 1;
    for (let i = 0; i < n; i++) {
        const a = pts[i], b = pts[(i + 1) % pts.length], ab = fark(b, a), L = uzun(ab);
        const t = Math.max(0, Math.min(1, nokta(fark(p, a), ab) / (L * L || 1)));
        const q = ekle(a, ab, t), uz = uzun(fark(p, q));
        if (uz < en.uz) en = { q, yon: birim(ab), uz, s: top + t * L };
        top += L;
    }
    return en;
}

function boyunca(pts, s, kapali = false) {   // çizgi üzerinde s metredeki nokta ve yön
    const P = kapali ? [...pts, pts[0]] : pts;
    const L0 = cizgiBoyu(P);
    if (kapali) s = ((s % L0) + L0) % L0;
    for (let i = 0; i < P.length - 1; i++) {
        const ab = fark(P[i + 1], P[i]), L = uzun(ab);
        if (s <= L || i === P.length - 2) return { q: ekle(P[i], ab, Math.min(1, s / (L || 1))), yon: birim(ab) };
        s -= L;
    }
}
const cizgiBoyu = (pts) => pts.slice(1).reduce((t, p, i) => t + uzun(fark(p, pts[i])), 0);

function yenidenOrnekle(pts, adim, kapali = false) {
    const P = kapali ? [...pts, pts[0]] : pts, L = cizgiBoyu(P), n = Math.max(2, Math.round(L / adim));
    const sonuc = [];
    for (let i = 0; i < (kapali ? n : n + 1); i++) sonuc.push(boyunca(P, (L * i) / n).q);
    return sonuc;
}

function chaikin(pts, tur, kapali) {
    for (let k = 0; k < tur; k++) {
        const s = [];
        const n = kapali ? pts.length : pts.length - 1;
        if (!kapali) s.push(pts[0]);
        for (let i = 0; i < n; i++) {
            const a = pts[i], b = pts[(i + 1) % pts.length];
            s.push([a[0] * 0.75 + b[0] * 0.25, a[1] * 0.75 + b[1] * 0.25], [a[0] * 0.25 + b[0] * 0.75, a[1] * 0.25 + b[1] * 0.75]);
        }
        if (!kapali) s.push(pts[pts.length - 1]);
        pts = s;
    }
    return pts;
}

const alanOf = (P) => Math.abs(P.reduce((t, q, i) => { const r = P[(i + 1) % P.length]; return t + q[0] * r[1] - r[0] * q[1]; }, 0) / 2);
const merkezOf = (P) => P.reduce((t, q) => [t[0] + q[0] / P.length, t[1] + q[1] / P.length], [0, 0]);

// Basit ızgara: dolu yerler (yarıçaplı noktalar)
class Izgara {
    constructor(h = 8) { this.h = h; this.m = new Map(); }
    anahtar(i, j) { return i * 100003 + j; }
    ekle(q, r, ad) {
        const i = Math.floor(q[0] / this.h), j = Math.floor(q[1] / this.h), k = this.anahtar(i, j);
        if (!this.m.has(k)) this.m.set(k, []);
        this.m.get(k).push({ q, r, ad });
    }
    bos(q, r) {
        const i0 = Math.floor((q[0] - r - 6) / this.h), i1 = Math.floor((q[0] + r + 6) / this.h);
        const j0 = Math.floor((q[1] - r - 6) / this.h), j1 = Math.floor((q[1] + r + 6) / this.h);
        for (let i = i0; i <= i1; i++) for (let j = j0; j <= j1; j++) for (const o of this.m.get(this.anahtar(i, j)) || [])
            if (uzun(fark(o.q, q)) < o.r + r) return false;
        return true;
    }
}

const yariCap = (model, olcek = 1) => {
    const k = katalog[model]?.taban || katalog[model]?.kutu;
    return k ? (Math.max(k[2] - k[0], k[3] - k[1]) / 2) * olcek : 0.5;
};

// ---------- Kurallar ----------

// Villa sokağı (KARARLAR "Villa sokağı"); Kuş Adası mahalleleri aynı kuralı kuş ölçeğinde (~0,63) kullanır.
const VILLA = {
    olcek: 1, cit: "CitAhsap01", citModul: 4, citBas: false, citOlcek: 1, kapiEn: 2.3,
    posta: ["PostaKutusu01", "PostaKutusu02"], cali: ["BahceCali01", "Cali02"], cicek: "CicekObekBeyaz01",
    onAgac: ["Begonvil01", "Limon01", "Begonvil01", "Nar01"], meyve: ["Limon01", "Portakal01", "Incir01", "Nar01"],
    sokakAgaci: ["Yaprak02", "Kiraz01", "Yaprak03", "Selvi02"], lamba: "SokakLambasi01", lambaAralik: 30, agacOlcek: 1,
    onBahceAgacEnAz: 6, havuzArkaEnAz: 11,
};
const KUS = {
    olcek: 0.63, cit: "CitAhsap01", citModul: 2.52, citBas: false, citOlcek: 0.63, kapiEn: 2.3,   // kuş çiti yerine Villamar çiti kuş ölçeğinde (Safa, Oturum 36)
    posta: ["KusPostaKutusu01"], cali: ["BahceCali01", "Cali02"], cicek: "CicekObekBeyaz01",
    onAgac: ["KucukAgac01", "Kiraz01", "Nar01", "KucukAgac01"], meyve: ["Elma01", "Kiraz01", "Nar01", "KucukAgac01"],
    sokakAgaci: ["Kiraz01", "KucukAgac01", "Elma01", "Yaprak04"], lamba: "KusLamba01", lambaAralik: 22, agacOlcek: 0.75,
    onBahceAgacEnAz: 4, havuzArkaEnAz: 99,
};

// Sıra evler (Old Town, Old Featherby, limanlar): sık ve dar sokak; bahçe ve sokak ağacı yok.
// Duvar feneri her iki evde bir, kapının yanında; kapı önünde saksı. Dükkân önündeki eşya (tezgâh, kafe masası) eski plandan kalır.
const SAKSI = ["DomatesSaksisi02", "KaktusSaksisi01", "CicekKasasi01", "ZeytinKupu01", "KaktusSaksisi02", "DomatesSaksisi01"];

// Eski plandan kalan ve sebebi olan eşya (dükkân önü, meydan, yön levhası, istinat duvarı)
export const KORUNAN = new Set([
    "YonDirek01", "IstinatDuvari01", "IstinatDuvari02", "KafeMasasi01", "BalikTezgahi01", "MeyveTezgahi01", "CicekTezgahi01", "PazarCardagi01",
    "MeyveKasasi01", "MeyveKasasi02", "SebzeSepeti01", "SebzeSepeti02", "EkmekSepeti01", "EkmekSepeti02", "UnCuvali01", "UnCuvali02",
    "PeynirYigini01", "PeynirYigini02", "BalikKasasi01", "BalikKasasi02", "BalikKovasi01", "KarpuzYigini01", "KarpuzYigini02",
    "KabakYigini01", "KabakYigini02", "MeyveArabasi01", "DondurmaArabasi01", "DuvarCesmesi01", "DuvarCesmesi02", "TasKuyu01",
    "SokakSaati01", "BayrakDirek01", "BalikciHeykeli01", "KusAniti01", "TasFirin01", "Capa01", "Capa02", "Kaldirim", "Basamak01", "Basamak02",
]);
// Yalnızca dükkân önünde, meydanda ve parkta (KARARLAR "Sokak eşyası")
const DUKKAN_ESYASI = new Set(["Bank01", "TasBank01", "KusBank01", "CopKutusu01", "Sandalye01"]);
// Yalnızca parkta ve çocuklu karakterin bahçesinde
const OYUN = new Set(["EskiTop01", "Salincak01", "Kaydirak01", "KumKalesi01", "KumKalesi02"]);

const PALMIYE = /^(Palmiye|LonePalm)/;

// ---------- Ada planı ----------

export function adaPlani(adaAd, eskiGruplar) {
    const ada = yer.adalar.find((a) => a.ad === adaAd);
    const F = adaAd === "Featherby Isle";
    const H = yukseklikOku(adaAd);
    const parcalar = [];
    const dolu = new Izgara(8);
    const yollar = ada.yollar.filter((y) => !y.parkYolu);
    const evler = ada.evler;

    function koy(bolge, grup, model, q, yaw, sebep, o = {}) {
        const olcek = o.olcek ?? 1;
        parcalar.push({
            bolge, grup, model, x: +q[0].toFixed(2), z: +q[1].toFixed(2), yaw: +(((yaw % 360) + 360) % 360).toFixed(1),
            olcek: +olcek.toFixed(3), kural: o.kural || "zemin", ek: { ...(o.ek || {}), sebep },
        });
        if (!o.dolumaz) dolu.ekle(q, o.r ?? yariCap(model, olcek) * 0.8, model);
        return true;
    }
    const yoldanUzak = (q, pay, haric = null) => yollar.every((y) => y === haric || enYakin(q, y.noktalar).uz > y.genislik / 2 + pay);
    const kuru = (q) => H.y(q[0], q[1]) > 0.4;

    // Evler ve yapılar dolu sayılır
    for (const e of evler) dolu.ekle([e.x, e.z], Math.hypot(e.w, e.d) / 2 - 0.6, "ev");
    for (const y of ada.yapilar) dolu.ekle([y.x, y.z], Math.hypot(y.w || 6, y.d || 6) / 2 - 0.5, y.model);

    // ---------- Ev numaraları (KARARLAR "Ev numaraları") ----------

    const numaralar = new Map();
    const bolgeler = [...new Set(evler.map((e) => e.bolge))];
    for (const b of bolgeler) {
        const bas = b.split(/\s+/).filter((w) => /^[A-Za-z]/.test(w)).map((w) => w[0].toUpperCase()).join("");
        const sira = evler.filter((e) => e.bolge === b).map((e) => {
            const y = ada.yollar.find((r) => r.ad === e.yol);
            return { e, yol: e.yol, s: y ? enYakin([e.x, e.z], y.noktalar).s : 0 };
        }).sort((a, c) => (a.yol === c.yol ? a.s - c.s : a.yol < c.yol ? -1 : 1));
        sira.forEach(({ e }, i) => numaralar.set(e, `${bas}-${i + 1}`));
    }

    // ---------- Villa ve kuş evleri: parselli müstakil evler ----------

    const parselOf = (e) => ada.parseller.find((p) => icinde([e.x, e.z], p.noktalar));
    const planliEv = evler.filter((e) => !ELLE_PLANLI.has(e.bolge));
    const parselli = planliEv.map((e) => ({ e, P: parselOf(e) })).filter((o) => o.P && (o.e.set === "V" || o.e.set === "K" || o.e.set === "E"));
    const parselsiz = planliEv.filter((e) => !parselli.some((o) => o.e === e));

    const sinirlar = [];   // parsel ön köşeleri: sokak ağacı için
    const kapilar = [];    // kapı ve yürüme yolu: önü boş kalır
    for (const e of planliEv) kapilar.push({ k: [e.kapiX, e.kapiZ], f: ileri(e.yaw) });

    const yerel = (ev, q) => { const d = fark(q, [ev.x, ev.z]); return [nokta(d, sag(ev.yaw)), nokta(d, ileri(ev.yaw))]; };
    const dunya = (ev, s, f) => ekle(ekle([ev.x, ev.z], sag(ev.yaw), s), ileri(ev.yaw), f);
    const cephe = (ev) => { const t = katalog[ev.model]?.taban; return t ? t[3] : ev.d / 2; };

    const citKenarlari = [];
    function cit(bolge, S, a, b, sebep, kapiSonda = false) {
        const ayni = citKenarlari.find(([p, r]) => (uzun(fark(p, a)) < 1.5 && uzun(fark(r, b)) < 1.5) || (uzun(fark(p, b)) < 1.5 && uzun(fark(r, a)) < 1.5));
        if (ayni && !kapiSonda) return;
        citKenarlari.push([a, b]);
        const ab = fark(b, a), L = uzun(ab), d = birim(ab), yaw = xYonu(d);
        if (L < 0.8) return;
        let bas = 0;
        const kapiEn = S.kapiEn;   // bahçe kapısı yok (Safa, Oturum 35); arka bahçeye giriş açıklık olarak kalır
        if (kapiSonda && L > kapiEn + 1) bas = kapiEn;
        if (ayni) return;
        const n = Math.max(1, Math.round((L - bas) / S.citModul)), boy = (L - bas) / n;
        for (let i = 0; i < n; i++) {
            const q = S.citBas ? ekle(a, d, bas + boy * i) : ekle(a, d, bas + boy * (i + 0.5));
            koy(bolge, "Citler", S.cit, q, yaw, sebep, { kural: "egik", olcek: S.citOlcek, ek: { en: +(boy / S.citModul).toFixed(3) }, dolumaz: true });
        }
    }

    parselli.forEach(({ e: ev, P: parsel }, i) => {
        const S = ev.set === "K" ? KUS : VILLA, b = ev.bolge, o = S.olcek;
        const Pk = parsel.noktalar.map((q) => ({ q, l: yerel(ev, q) }));
        const on = [...Pk].sort((a, c) => c.l[1] - a.l[1]).slice(0, 2).sort((a, c) => a.l[0] - c.l[0]);
        const arka = [...Pk].sort((a, c) => a.l[1] - c.l[1]).slice(0, 2).sort((a, c) => a.l[0] - c.l[0]);
        const onF = Math.min(on[0].l[1], on[1].l[1]), arkaF = Math.max(arka[0].l[1], arka[1].l[1]);
        const cp = cephe(ev), onDerin = onF - cp, arkaDerin = -ev.d / 2 - arkaF;
        const kapi = yerel(ev, [ev.kapiX, ev.kapiZ]);
        sinirlar.push({ yol: ev.yol, q: on[0].q, ev, S }, { yol: ev.yol, q: on[1].q, ev, S });

        // Posta kutusu: yürüme yolunun yanında, parselin ön çizgisinde
        koy(b, "Bahce", S.posta[i % S.posta.length], dunya(ev, kapi[0] + 1.4 * o, onF - 0.6 * o), ev.yaw, "Posta kutusu: yürüme yolunun yanında, yol kenarında");
        // Cephe çalıları: kapının iki yanında
        for (const yan of [-1, 1]) koy(b, "Bitki", S.cali[i % 2], dunya(ev, kapi[0] + yan * 2.2 * o, cp + 1.1 * o), ev.yaw, "Ev önü süsü: kapının iki yanında", { olcek: o === 1 ? 1 : 0.7 });
        if (ev.w >= 12 * o) for (const yan of [-1, 1]) if ([-2.2, 2.2].every((k) => Math.abs(yan * (ev.w / 2 - 0.8 * o) - (kapi[0] + k * o)) > 1.6 * o))
            koy(b, "Bitki", S.cicek, dunya(ev, yan * (ev.w / 2 - 0.8 * o), cp + 0.9 * o), ev.yaw, "Ev önü süsü: cephe köşesinde çiçek", { olcek: o === 1 ? 1 : 0.8 });
        // Ön bahçe süs ağacı: posta kutusunun karşı köşesinde; teslimat evinde yok (kapı görünsün)
        if (onDerin >= S.onBahceAgacEnAz && !ev.teslimat) {
            const s = kapi[0] > 0 ? on[0].l[0] + 3.2 * o : on[1].l[0] - 3.2 * o;
            koy(b, "Agaclar", S.onAgac[i % S.onAgac.length], dunya(ev, s, cp + onDerin * 0.55), ev.yaw + i * 47, "Ön bahçe süs ağacı: posta kutusunun karşı köşesinde", { olcek: S.agacOlcek });
        }
        // Yan ve arka çit: cephe hizasından arkaya (ön bahçe açık); kapı geniş yandaki çitte
        const yanSinir = (k, f) => { const t = (f - k[0].l[1]) / ((k[1].l[1] - k[0].l[1]) || 1); return ekle(k[0].q, fark(k[1].q, k[0].q), t); };
        const solOn = yanSinir([arka[0], on[0]], cp), sagOn = yanSinir([arka[1], on[1]], cp);
        const solBosluk = -ev.w / 2 - on[0].l[0], sagBosluk = on[1].l[0] - ev.w / 2;
        cit(b, S, solOn, arka[0].q, "Arka bahçe çiti: yan sınır", solBosluk >= sagBosluk);
        cit(b, S, sagOn, arka[1].q, "Arka bahçe çiti: yan sınır", sagBosluk > solBosluk);
        cit(b, S, arka[0].q, arka[1].q, "Arka bahçe çiti: arka sınır");
        // Arka bahçe
        const arkaOrta = -ev.d / 2 - arkaDerin / 2;
        if (arkaDerin >= 3 * o + 2) {
            koy(b, "Agaclar", S.meyve[i % 4], dunya(ev, arka[0].l[0] + 3 * o, arkaF + 3 * o), i * 31, "Arka bahçe meyve ağacı", { olcek: S.agacOlcek });
            if (i % 2 === 0) koy(b, "Agaclar", S.meyve[(i + 1) % 4], dunya(ev, arka[1].l[0] - 3 * o, arkaF + 3 * o), i * 53, "Arka bahçe meyve ağacı", { olcek: S.agacOlcek });
        }
        if (ev.set !== "K") {
            if (i % 4 === 1 && arkaDerin >= S.havuzArkaEnAz) koy(b, "Bahce", "Havuz01", dunya(ev, 0, -ev.d / 2 - 2.0 - 1.92), ev.yaw, "Arka bahçe havuzu (her dört evden birinde)");
            else if (i % 3 === 0 && arkaDerin >= 7) koy(b, "Bahce", "BahceKulubesi01", dunya(ev, (i % 2 ? 1 : -1) * (ev.w / 2 - 1), arkaF + 2.4), ev.yaw + 180, "Bahçe kulübesi: arka köşede, aletler için");
            if (i % 4 === 3 && arkaDerin >= 7) koy(b, "Bitki", "Lavanta01", dunya(ev, 0, arkaOrta), ev.yaw, "Arka bahçede lavanta sırası");
        } else if (arkaDerin >= 4) {
            // Kuş bahçesi: kuş banyosu, sebze sırası, tünek direği ya da arı kovanı (evler birbirinin kopyası olmaz)
            const t = i % 4;
            if (t === 1) koy(b, "Bahce", i % 8 === 1 ? "KusBanyosu01" : "KusBanyosu02", dunya(ev, 0, arkaOrta), 0, "Arka bahçede kuş banyosu: kuşların havuzu", { r: 1 });
            else if (t === 3) for (let r = 0; r < 2; r++) koy(b, "Bahce", ["DomatesSirasi01", "LahanaSirasi01", "KabakSirasi01"][(i + r) % 3], dunya(ev, (r - 0.5) * 1.8, arkaOrta), ev.yaw, "Arka bahçede sebze sırası", { r: 0.6 });
            else if (t === 0) koy(b, "Bahce", "TunekDiregi01", dunya(ev, (i % 2 ? 1 : -1) * (ev.w / 2 - 0.5), arkaF + 1.2), ev.yaw, "Tünek direği: arka köşede, konup dinlenmek için", { r: 0.8 });
            else koy(b, "Bahce", i % 6 === 2 ? "AriKovani01" : "AriKovani02", dunya(ev, (i % 2 ? -1 : 1) * (ev.w / 2 - 0.5), arkaF + 1.2), ev.yaw, "Arı kovanı: arka köşede, bahçenin çiçekleri için", { r: 0.6 });
        }
    });

    // ---------- Sıra evler: duvar feneri ve kapı önü saksısı ----------

    const sokakSirasi = {};
    for (const e of parselsiz) (sokakSirasi[e.yol] ??= []).push(e);
    for (const [yolAd, liste] of Object.entries(sokakSirasi)) {
        const y = ada.yollar.find((r) => r.ad === yolAd);
        liste.sort((a, c) => (y ? enYakin([a.x, a.z], y.noktalar).s - enYakin([c.x, c.z], y.noktalar).s : 0));
        liste.forEach((ev, i) => {
            const kus = ev.set === "K" || ev.set === "KS", o = kus ? 0.63 : 1, b = ev.bolge;
            const k = yerel(ev, [ev.kapiX, ev.kapiZ]), cp = Math.max(cephe(ev), k[1]);
            const dukkan = ev.set === "S";
            const yan = i % 2 ? 1 : -1;
            const yolPay = (q) => !y || enYakin(q, y.noktalar).uz > y.genislik / 2 + 0.4;
            if (i % 2 === 0) {
                const q = dunya(ev, k[0] + yan * 1.15 * o, cp + 0.02);
                koy(b, "Sokak", "DuvarFeneri01", q, ev.yaw, "Duvar feneri: her iki evde bir, kapının yanında; dar sokakta direk yok", { kural: "ustunde", olcek: o, ek: { ust: +(2.5 * o).toFixed(2) }, dolumaz: true });
            }
            if (!dukkan) {
                const n = i % 3 === 2 ? 2 : 1;
                for (let j = 0; j < n; j++) {
                    const s = j === 0 ? -yan : yan;
                    const q = dunya(ev, k[0] + s * (1.2 + j * 0.2) * o, cp + 0.45 * o);
                    if (yolPay(q) && dolu.bos(q, 0.3)) koy(b, "Sokak", SAKSI[(i + j * 3) % SAKSI.length], q, ev.yaw, "Kapı önü saksısı: sıra evin önünde bahçe yok", { olcek: kus ? 0.8 : 1 });
                }
            }
        });
    }

    // ---------- Sokak ağaçları ve lambalar (parselli sokaklar) ----------

    const cokluYol = yollar.filter((y) => y.sinif !== "patika");
    const kavsakUzak = (q, kendi, pay) => cokluYol.every((y) => y.ad === kendi.ad || enYakin(q, y.noktalar).uz > y.genislik / 2 + pay)
        && ada.donusler.every((d) => uzun(fark(q, [d.x, d.z])) > d.r + 4);
    const kapidanUzak = (q, pay) => kapilar.every(({ k, f }) => {
        if (Math.abs(q[0] - k[0]) > 25 || Math.abs(q[1] - k[1]) > 25) return true;
        for (let t = 0; t <= 14; t += 1) if (uzun(fark(q, ekle(k, f, t))) < pay) return false;
        return true;
    });
    const parselSokaklari = [...new Set(sinirlar.map((s) => s.yol))];
    parselSokaklari.forEach((yolAd, si) => {
        const y = ada.yollar.find((r) => r.ad === yolAd);
        if (!y) return;
        const sn = sinirlar.filter((s) => s.yol === yolAd);
        const S = sn[0].S, kus = S === KUS;
        const bolgeSay = {};
        for (const s of sn) bolgeSay[s.ev.bolge] = (bolgeSay[s.ev.bolge] || 0) + 1;
        const bolge = Object.entries(bolgeSay).sort((a, c) => c[1] - a[1])[0][0];
        const L = cizgiBoyu(y.noktalar);
        const tur = S.sokakAgaci[si % S.sokakAgaci.length];
        // Parsel sınırı başına bir nokta; her iki sınırda bir ağaç
        const noktalar = [];
        for (const s of sn) {
            const e = enYakin(s.q, y.noktalar), yan = Math.sign(nokta(fark(s.q, e.q), dik(e.yon)));
            if (!noktalar.some((n) => n.yan === yan && Math.abs(n.s - e.s) < 4)) noktalar.push({ s: e.s, yan });
        }
        // Villamar'da bordür ile kaldırım arasındaki çim şerit (1 m); Kuş Adası'nda kaldırım yok, ağaç ön bahçenin yol kenarında
        const refuj = kus ? 1.6 : 1.0;
        for (const yan of [-1, 1]) {
            const sira = noktalar.filter((n) => n.yan === yan).sort((a, c) => a.s - c.s);
            sira.forEach((n, k) => {
                if (k % 2 || n.s < 10 || n.s > L - 10) return;
                const b = boyunca(y.noktalar, n.s), d = dik(b.yon).map((v) => v * yan);
                const q = ekle(b.q, d, y.genislik / 2 + refuj);
                if (!kavsakUzak(q, y, 10) || !kapidanUzak(q, 3.4) || !kuru(q)) return;
                koy(bolge, "Sokak", tur, q, k * 61, `Sokak ağacı: ${yolAd} boyunca her iki parselde bir, tek tür`, { olcek: S.agacOlcek, r: 2 });
            });
        }
        // Lambalar: eşit aralıkla iki yanda sırayla; kavşak, kapı ve ağaçtan uzak
        let yan = 1;
        for (let s = 15; s < L - 10; s += S.lambaAralik / 2) {
            for (const kay of [0, 3, -3, 6, -6]) {
                const b = boyunca(y.noktalar, s + kay), d = dik(b.yon).map((v) => v * yan);
                const q = ekle(b.q, d, y.genislik / 2 + (kus ? 0.6 : 1.0));
                if (!kavsakUzak(q, y, 8) || !kapidanUzak(q, 3.4) || !dolu.bos(q, 1.2) || !kuru(q)) continue;
                const yola = [-d[0], -d[1]];
                koy(bolge, "Sokak", S.lamba, q, kus ? xYonu(yola) : bakis(yola), `Sokak lambası: ${yolAd} boyunca ${S.lambaAralik} m arayla, iki yanda sırayla`, { r: 1 });
                break;
            }
            yan = -yan;
        }
    });

    // ---------- Parklar (KARARLAR "Parklar") ----------

    const parklar = [];
    for (const alan of ada.alanlar.filter((a) => a.tur === "park" && !ELLE_PARK.has(a.ad))) parklar.push(parkPlani(alan));

    function parkPlani(alan) {
        const P = alan.noktalar, ad = alan.ad, g = "Park", B = ad;
        const A = alanOf(P), M = merkezOf(P);
        const yolGen = F ? 2 : 3;
        const pk = {
            cit: null, citModul: F ? 2 : 4, citBas: F,   // park çiti şimdilik yok; demir çit M oturumunda gelir (Safa, Oturum 36)
            bank: F ? "KusBank01" : "Bank01", lamba: F ? "SokakLambasi01" : "SokakLambasi01", lambaOlcek: F ? 0.75 : 1,
            agac: F ? ["Kiraz01", "Elma01", "Yaprak03", "KucukAgac01"] : ["Yaprak03", "Kiraz01", "Yaprak02", "Kiraz01"], agacOlcek: F ? 0.85 : 1,
            pergolaOlcek: F ? 0.8 : 1, selvi: F ? "Selvi03" : "Selvi01",
        };
        const sinir = yenidenOrnekle(P, 1.5, true);
        const sinirUz = (q) => enYakin(q, sinir, true).uz;

        // Girişler: parka değen ya da içinden geçen yollar
        const gecenler = [], degenler = [];
        for (const y of yollar) {
            const pts = yenidenOrnekle(y.noktalar, 1.5);
            let onceki = icinde(pts[0], P);
            for (let i = 1; i < pts.length; i++) {
                const ic = icinde(pts[i], P);
                if (ic !== onceki) gecenler.push({ q: enYakin(pts[i], sinir, true).q, yol: y, yon: birim(fark(pts[i], pts[i - 1])) });
                onceki = ic;
            }
            let en = null;
            for (const q of pts) {
                if (icinde(q, P)) continue;
                const b = enYakin(q, sinir, true), d = b.uz - y.genislik / 2;
                if (d < 35 && (!en || d < en.d)) en = { q: b.q, d, yol: y, dis: q };
            }
            if (en && !gecenler.some((c) => c.yol === y && uzun(fark(c.q, en.q)) < 20)) degenler.push(en);
        }
        const oncelik = { cadde: 0, sokak: 1, aralik: 2, patika: 3 };
        degenler.sort((a, c) => oncelik[a.yol.sinif] - oncelik[c.yol.sinif] || a.d - c.d);
        // Halka patika: sınırın içinde, içe doğru öteleme
        const ext = Math.min(...[0, 1].map((k) => Math.max(...P.map((q) => q[k])) - Math.min(...P.map((q) => q[k]))));
        const iceri = Math.max(6, Math.min(12, ext * 0.16));
        let halka = sinir.filter((_, i) => i % 2 === 0).map((p, i, arr) => {
            const a = arr[(i - 1 + arr.length) % arr.length], b = arr[(i + 1) % arr.length];
            let n = birim(dik(fark(b, a)));
            if (!icinde(ekle(p, n, 1), P)) n = [-n[0], -n[1]];
            return ekle(p, n, iceri);
        }).filter((q) => icinde(q, P) && sinirUz(q) > iceri * 0.75);
        halka = yenidenOrnekle(chaikin(yenidenOrnekle(halka, 6, true), 2, true), 4, true).map((q) => [+q[0].toFixed(1), +q[1].toFixed(1)]);
        const halkaL = cizgiBoyu([...halka, halka[0]]);

        // Giriş patikasının çizgisi: yol kenarı, kapı, halka. Evin içinden geçen giriş seçilmez (Oturum 38)
        const girisCizgi = (gi) => {
            const h = enYakin(gi.q, halka, true), yolKenari = enYakin(gi.dis, gi.yol.noktalar);
            const bas = ekle(yolKenari.q, birim(fark(gi.q, yolKenari.q)), gi.yol.genislik / 2 - 0.3);
            return { h, pts: uzun(fark(bas, gi.q)) > 1 ? [bas, gi.q, h.q] : [gi.q, h.q] };
        };
        const eveGirer = (gi) => yenidenOrnekle(girisCizgi(gi).pts, 1).some((q) => evler.some((e) => {
            const r = (e.yaw * Math.PI) / 180, dx = q[0] - e.x, dz = q[1] - e.z, pay = yolGen / 2 + 0.5;
            return Math.abs(dx * Math.cos(r) - dz * Math.sin(r)) < e.w / 2 + pay && Math.abs(dx * Math.sin(r) + dz * Math.cos(r)) < e.d / 2 + pay;
        }));
        const girisler = [];
        for (const d of degenler) if (girisler.length < 3 && !eveGirer(d) && [...girisler, ...gecenler].every((o) => uzun(fark(o.q, d.q)) > 30)) girisler.push(d);
        if (!girisler.length && !gecenler.length) {
            let en = null;
            for (const y of yollar) for (const q of yenidenOrnekle(y.noktalar, 3)) { const b = enYakin(q, sinir, true), a = { q: b.q, uz: b.uz, dis: q, yol: y }; if ((!en || b.uz < en.uz) && !eveGirer(a)) en = a; }
            if (en) girisler.push({ q: en.q, d: en.uz, yol: en.yol, dis: en.dis });
        }


        // Giriş patikaları: yol kenarından kapıya, kapıdan halkaya
        const patikalar = [{ ad: `${ad} Loop`, sinif: "patika", genislik: yolGen, kaldirim: 0, parkYolu: true, noktalar: [...halka, halka[0]] }];
        const girisBilgi = [];
        girisler.forEach((gi, k) => {
            const { h, pts } = girisCizgi(gi), dIc = birim(fark(h.q, gi.q));
            patikalar.push({ ad: `${ad} Path ${k + 1}`, sinif: "patika", genislik: yolGen, kaldirim: 0, parkYolu: true, noktalar: yenidenOrnekle(pts, 2).map((q) => [+q[0].toFixed(1), +q[1].toFixed(1)]) });
            girisBilgi.push({ q: gi.q, dIc, s: h.s, kemer: true });
        });
        for (const gc of gecenler) {
            // İçinden geçen yolda kapı yolun yönünde; patika ise kemer de konur
            const dIc = icinde(ekle(gc.q, gc.yon, 3), P) ? gc.yon : [-gc.yon[0], -gc.yon[1]];
            girisBilgi.push({ q: gc.q, dIc, s: enYakin(gc.q, halka, true).s, kemer: gc.yol.genislik <= 3.5, yol: gc.yol });
        }
        const patikaUzak = (q, m) => patikalar.every((p) => enYakin(q, p.noktalar).uz > p.genislik / 2 + m);
        const girisUzak = (q, m) => girisBilgi.every((gi) => uzun(fark(q, gi.q)) > m);
        const serbest = (q, r, o = {}) => icinde(q, P) && sinirUz(q) > (o.sinir ?? 1.2) && patikaUzak(q, r + 0.4) && yoldanUzak(q, r + 0.6) && dolu.bos(q, r) && kuru(q) && H.egim(q[0], q[1]) < 22;
        const P_koy = (model, q, yaw, sebep, o = {}) => koy(B, g, model, q, yaw, sebep, o);

        // Sınır: kesintisiz çit; girişlerde ve içinden geçen yolda açık
        const modul = pk.citModul;
        const parcalarSinir = yenidenOrnekle(P, modul, true);
        for (let i = 0; pk.cit && i < parcalarSinir.length; i++) {
            const a = parcalarSinir[i], b2 = parcalarSinir[(i + 1) % parcalarSinir.length], orta = [(a[0] + b2[0]) / 2, (a[1] + b2[1]) / 2];
            const L = uzun(fark(b2, a)), d = birim(fark(b2, a));
            const acik = girisBilgi.some((gi) => uzun(fark(orta, gi.q)) < (gi.kemer ? 2.6 * pk.pergolaOlcek + modul / 2 : (gi.yol.genislik / 2 + 1.2 + modul / 2)))
                || !yoldanUzak(orta, 0.6) || !patikaUzak(orta, 0.4) || !kuru(orta);
            if (acik) continue;
            P_koy(pk.cit, pk.citBas ? a : orta, xYonu(d), "Park sınırı: kesintisiz çit, yalnızca girişlerde açık", { kural: "egik", ek: { en: +(L / modul).toFixed(3) }, dolumaz: true });
        }

        // Girişler: kemer, iki yanında selvi, dışında park tabelası, içinde çiçek
        girisBilgi.forEach((gi, k) => {
            const y = bakis(gi.dIc), s1 = [gi.dIc[1], -gi.dIc[0]];
            const o = pk.pergolaOlcek;
            if (gi.kemer) P_koy("Pergola01", gi.q, y, `Giriş ${k + 1}: kemerli kapı, patika altından geçer`, { olcek: o, r: 1 });
            const genis = gi.kemer ? 4.2 * o : gi.yol.genislik / 2 + 2.2;
            for (const yn of [-1, 1]) {
                const q = ekle(ekle(gi.q, s1, yn * genis), gi.dIc, -1.0);
                if (yoldanUzak(q, 1)) P_koy(pk.selvi, q, 0, `Giriş ${k + 1}: kapının iki yanında selvi`, { r: 1, olcek: F ? 0.8 : 1 });
                for (let j = 0; j < 3; j++) {
                    const c = ekle(ekle(gi.q, s1, yn * (genis - 1.6 + j * 0.9)), gi.dIc, 1.8);
                    if (serbest(c, 0.3, { sinir: 0.5 })) P_koy(["CicekObekKirmizi01", "CicekObekSari01", "CicekObekMor01"][j], c, j * 50, `Giriş ${k + 1}: giriş çiçekliği`, { olcek: F ? 0.8 : 1 });
                }
            }
            const t = ekle(ekle(gi.q, s1, genis - 0.6), gi.dIc, -2.6);
            if (yoldanUzak(t, 0.4, gi.yol) && enYakin(t, gi.yol?.noktalar || [[1e9, 1e9], [1e9, 1e9]]).uz > (gi.yol?.genislik || 0) / 2 + 0.4) P_koy("Tabela01", t, bakis([-gi.dIc[0], -gi.dIc[1]]), `Giriş ${k + 1}: park tabelası, dışarıya bakar`, { ek: { ad }, r: 0.6, olcek: F ? 0.8 : 1 });
        });

        // Halka boyunca: iç tarafa ve dış tarafa normal
        const icYon = (q, yon) => { let n = dik(yon); if (!icinde(ekle(q, n, 3), P) || sinirUz(ekle(q, n, 3)) < sinirUz(q)) n = [-n[0], -n[1]]; return n; };
        const s0 = girisBilgi.length ? girisBilgi[0].s : 0;

        // Çeşme: ana girişten girince ilk görülen; çevresinde çiçek halkası ve iki bank
        const cesmeOlcek = F ? 0.7 : 1;
        if (A > 3000) {
            const { q, yon } = boyunca(halka, s0, true), n = icYon(q, yon);
            const c = ekle(q, n, 7.5 * cesmeOlcek + 1.5);
            if (serbest(c, 2.6 * cesmeOlcek)) {
                P_koy("MeydanCesmesi01", c, 0, "Park çeşmesi: ana girişten girince ilk görülen", { olcek: cesmeOlcek, r: 3.2 * cesmeOlcek });
                for (let i = 0; i < 10; i++) {
                    const r = (i * 36 * Math.PI) / 180, f = ekle(c, [Math.cos(r), Math.sin(r)], 4.2 * cesmeOlcek);
                    if (dolu.bos(f, 0.2) && patikaUzak(f, 0.4)) P_koy(["CicekObekKirmizi01", "CicekObekSari01", "CicekObekMor01", "CicekObekBeyaz01"][i % 4], f, i * 40, "Çiçek tarhı: çeşmenin çevresinde halka", { olcek: F ? 0.8 : 1, r: 0.3 });
                }
                for (const a of [30, 210]) {
                    const r = (a * Math.PI) / 180, q2 = ekle(c, [Math.cos(r), Math.sin(r)], 6.4 * cesmeOlcek + 0.6);
                    if (serbest(q2, 0.8)) P_koy(pk.bank, q2, bakis(fark(c, q2)), "Bank: çeşmeye bakar");
                }
            }
        }

        // Oyun alanı (Villamar): kum zemin, salıncak, kaydırak, kum kalesi; çevresinde bank ve çöp kutusu.
        // Kuş Adası'nda insan çocuğu yok: yerine tünek direkleri ve kuş banyosu (kuşların oyun yeri).
        let kum = null;
        for (const kay of [0.5, 0.4, 0.6, 0.3, 0.7]) {
            if (A < 3500) break;
            const { q, yon } = boyunca(halka, s0 + halkaL * kay, true), n = icYon(q, yon);
            const c = ekle(q, n, 10.5);
            if (!serbest(c, 8.5)) continue;
            if (!F) {
                kum = { x: +c[0].toFixed(1), z: +c[1].toFixed(1), r: 8.5 };
                const d = birim(fark(q, c)), s1 = [d[1], -d[0]];
                P_koy("Salincak01", ekle(c, s1, -3.2), bakis(d), "Oyun alanı: salıncak, kum zeminde", { r: 2.2 });
                P_koy("Kaydirak01", ekle(c, s1, 3.4), bakis(s1), "Oyun alanı: kaydırak, kum zeminde", { r: 2.2 });
                P_koy("KumKalesi01", ekle(c, d, -3.5), 30, "Oyun alanı: kumda kum kalesi", { r: 0.8 });
                for (const a of [-40, 0, 40]) {
                    const r = rad(a), dd = [d[0] * Math.cos(r) - d[1] * Math.sin(r), d[0] * Math.sin(r) + d[1] * Math.cos(r)];
                    const qb = ekle(c, dd, -11);
                    if (serbest(qb, 0.8)) P_koy(pk.bank, qb, bakis(fark(c, qb)), "Bank: oyun alanına bakar (aileler çocukları izler)");
                }
                const qc = ekle(c, birim(ekle([-d[0], -d[1]], s1, 0.6)), 10.5);
                if (serbest(qc, 0.4)) P_koy("CopKutusu01", qc, 0, "Çöp kutusu: oyun alanı banklarının yanında");
            } else {
                P_koy("KusBanyosu02", c, 0, "Kuş oyun yeri: ortada kuş banyosu", { r: 1.2 });
                for (let i = 0; i < 3; i++) {
                    const r = rad(i * 120 + 30), q2 = ekle(c, [Math.cos(r), Math.sin(r)], 4.5);
                    P_koy("TunekDiregi01", q2, i * 120, "Kuş oyun yeri: tünek direkleri, banyonun çevresinde", { r: 1 });
                }
                for (const a of [90, 270]) {
                    const r = rad(a), q2 = ekle(c, [Math.cos(r), Math.sin(r)], 7.5);
                    if (serbest(q2, 0.8)) P_koy(pk.bank, q2, bakis(fark(c, q2)), "Bank: kuş oyun yerine bakar");
                }
            }
            break;
        }

        // Piknik: çardak ve altında masa; yanında piknik masaları
        for (const kay of [0.25, 0.75, 0.15, 0.85]) {
            if (A < 3000) break;
            const { q, yon } = boyunca(halka, s0 + halkaL * kay, true), n = icYon(q, yon);
            const disa = [-n[0], -n[1]];
            const dis = iceri >= 9.5 ? ekle(q, disa, iceri * 0.5) : ekle(q, n, 7);
            if (!serbest(dis, 3.2)) continue;
            P_koy("Cardak01", dis, bakis(n), "Çardak: halka patikanın yanında, altında masa", { olcek: F ? 0.8 : 1, r: 2.4 });
            P_koy("Masa01", dis, bakis(n), "Çardağın altında masa", { olcek: F ? 0.8 : 1, dolumaz: true });
            for (const yn of [-1, 1]) P_koy("Sandalye01", ekle(dis, sag(bakis(n)), yn * 0.9 * (F ? 0.8 : 1)), bakis(n) - yn * 90, "Çardağın altında sandalye", { olcek: F ? 0.8 : 1, dolumaz: true });
            const yan = birim(yon);
            for (const yn of [-1, 1]) {
                const m = ekle(dis, yan, yn * 6.5);
                if (serbest(m, 1.4)) {
                    P_koy("KafeMasasi01", m, bakis(n) + yn * 20, "Piknik masası: çardağın yanında", { r: 1.4 });
                    if (yn > 0) P_koy("PiknikSepeti01", ekle(m, n, 1.2), 30, "Piknik sepeti: masanın yanında", { r: 0.3, dolumaz: true });
                }
            }
            break;
        }

        // Ağaç sırası: halkanın dış yanında 12 m arayla (iç taraf açık çim kalır)
        for (let t = 6, i = 0; t < halkaL; t += 12, i++) {
            const { q, yon } = boyunca(halka, s0 + t, true), n = icYon(q, yon);
            const a = ekle(q, n, -Math.min(5, iceri * 0.5));
            if (girisUzak(a, 7) && serbest(a, 2.2, { sinir: 2.2 })) P_koy(pk.agac[i % 2], a, t * 13, "Ağaç sırası: halka patikanın dış yanında gölge, iç taraf açık çim", { olcek: pk.agacOlcek, r: 2.2 });
        }
        // Büyük parkta çimin kenarına iki ağaç kümesi: orta açık kalır, geniş çim boş durmaz (Oturum 39)
        if (A > 6000) for (const kay of [0.2, 0.62]) {
            const h = boyunca(halka, s0 + halkaL * kay, true).q, k = [h[0] + (M[0] - h[0]) * 0.42, h[1] + (M[1] - h[1]) * 0.42];
            const kume = [[0, 0], [5.6, 1.4], [1.6, 5.8]].map(([a, b]) => ekle(k, [a, b]));
            if (!kume.every((q) => serbest(q, 2.4, { sinir: 6 }))) continue;
            kume.forEach((q, i) => P_koy([F ? "Yaprak03" : "Yaprak01", "Yaprak02", pk.agac[1]][i], q, i * 97, "Ağaç kümesi: geniş çimde gölge", { olcek: (F ? 0.85 : 1) * (i ? 1 : 1.05), r: 2.4 }));
            const b = ekle(k, [2.4, 2.4]); if (dolu.bos(b, 0.5)) P_koy(pk.bank, b, bakis(fark(M, b)), "Bank: ağaç kümesinin gölgesinde");
        }
        // Çit dibinde çalı: sınırı yeşille doldurur
        for (let t = 3; t < cizgiBoyu([...sinir, sinir[0]]); t += 7) {
            const { q, yon } = boyunca(sinir, t, true), n = icYon(q, yon), c = ekle(q, n, 1.6);
            if (girisUzak(c, 6) && serbest(c, 0.6, { sinir: 1 })) P_koy(t % 14 < 7 ? "BahceCali01" : "Cali02", c, t * 37, "Çit dibinde çalı: sınırı yeşille doldurur", { olcek: F ? 0.7 : 1 });
        }
        // Bank, çöp kutusu ve lamba: halka boyunca; banklar iç yana, açık çime bakar
        for (let t = 15, i = 0; t < halkaL - 5; t += 22, i++) {
            const { q, yon } = boyunca(halka, s0 + t, true), n = icYon(q, yon);
            const b2 = ekle(q, n, -(yolGen / 2 + 1.35));   // ağaç sırasının altında, patikanın dış yanında (Oturum 39)
            if (girisUzak(b2, 8) && serbest(b2, 0.8)) {
                P_koy(pk.bank, b2, bakis(n), "Bank: patika kenarında ağaç gölgesinde, açık çime bakar");
                const c = ekle(b2, birim(yon), F ? 1.2 : 1.3);
                if (i % 2 === 0 && serbest(c, 0.35)) P_koy("CopKutusu01", c, 0, "Çöp kutusu: bankın yanında");
            }
            const l = ekle(boyunca(halka, s0 + t + 11, true).q, n, -(yolGen / 2 + 0.9));
            if (girisUzak(l, 4) && serbest(l, 0.4, { sinir: 0.8 })) P_koy(pk.lamba, l, 0, "Park lambası: halka patika boyunca, 22 m arayla", { olcek: pk.lambaOlcek, r: 0.6 });
        }
        // Çiçek tarhları: halkanın iç yanında, bankların arasında kısa sıralar
        for (let t = 26, i = 0; t < halkaL - 8; t += 44, i++) {
            const { q, yon } = boyunca(halka, s0 + t, true), n = icYon(q, yon);
            for (let j = 0; j < 4; j++) {
                const c = ekle(ekle(q, n, yolGen / 2 + 1.4), birim(yon), (j - 1.5) * 1.1);
                if (serbest(c, 0.3)) P_koy(["CicekObekBeyaz01", "CicekObekMor01", "CicekObekSari01", "CicekObekKirmizi01"][(i + j) % 4], c, j * 30, "Çiçek tarhı: halka patikanın iç yanında", { olcek: F ? 0.8 : 1 });
            }
        }

        const alanKopya = { ...alan };
        if (kum) alanKopya.kum = kum;
        return { ad, P, halka, patikalar, alan: alanKopya, girisler: girisBilgi, iceri, A };
    }

    // ---------- Silme kuralı: eski planın sebepsiz eşyası ----------

    const parselListe = ada.parseller.filter((p) => planliEv.some((e) => e.yol === p.yol));
    const evIzgara = new Izgara(16);
    for (const e of planliEv) evIzgara.ekle([e.x, e.z], Math.hypot(e.w, e.d) / 2 + 6, e.bolge);
    const evYakininda = (q) => !evIzgara.bos(q, 0);
    const parkPoly = parklar.map((p) => p.P);
    const yeniPatikalar = parklar.flatMap((p) => p.patikalar);
    const dukkanlar = [...evler.filter((e) => e.set === "S"), ...ada.yapilar.filter((y) => /Kiosk|Market|Hall|Office|Shop|Store|Cafe|Bakery/i.test(y.ad || "") || /Dukkan|Kiosk|FishMarket/.test(y.model))];
    const dukkanYakini = (q) => dukkanlar.some((d) => uzun(fark(q, [d.x, d.z])) < Math.max(d.w || 8, d.d || 8) / 2 + 7);
    const meydanlar = ada.alanlar.filter((a) => a.tur === "meydan" || a.tur === "avlu" || a.tur === "rihtim");
    const meydanda = (q) => meydanlar.some((m) => icinde(q, m.noktalar) || enYakin(q, m.noktalar, true).uz < 6);
    const kumsallar = ada.alanlar.filter((a) => a.tur === "kumsal");
    const kara = kiyi.karalar.find((k) => k.ad === adaAd);
    const kiyiNoktalari = yenidenOrnekle(kara.kiyi, 8, true);

    // satır: [model, x, y, z, ...]; bolge, tur: grup anahtarının iki parçası. true: kalır
    function kalsinMi(bolge, tur, r) {
        const [model, x, y, z] = r, q = [x, z];
        if (["Evler", "Gorev", "Tekneler"].includes(tur)) return true;
        const parkta = parkPoly.some((P) => icinde(q, P) || enYakin(q, P, true).uz < 1.5);
        const patikada = yeniPatikalar.some((p) => enYakin(q, p.noktalar).uz < p.genislik / 2 + 1.2);
        if (tur === "Yapilar") return !((parkta || patikada) && /^(Pergola01|Salincak01|Kaydirak01)$/.test(model));
        if (tur === "Tarla" || tur === "Esya") return !patikada;
        if (parkta || patikada) return false;
        // Kumsalda ve kıyının alçak yerinde ağaç yok (palmiye hariç)
        if (tur === "Agaclar" && !PALMIYE.test(model)) {
            if (kumsallar.some((k) => icinde(q, k.noktalar))) return false;
            if (y < 2.5 && enYakin(q, kiyiNoktalari, true).uz < 60) return false;
        }
        if (OYUN.has(model) && bolge !== "South Villas" && !(tur === "Kiyi" && model.startsWith("KumKalesi"))) return false;
        if (KORUNAN.has(model) || model.startsWith("Kaldirim")) return true;
        if (DUKKAN_ESYASI.has(model) && tur === "Sokak") return dukkanYakini(q) || meydanda(q);
        if (ELLE_PLANLI.has(bolge)) return true;
        // Yerleşim bölgelerinde ev çevresi ve parsel yeniden planlandı
        // eski plandan kalan parsel çiti tam sınır çizgisinde durur; içeride sayılmayıp yeni çitin üstünde kalıyordu (hata notu 24, Oturum 44)
        if (tur === "Citler" && parselListe.some((p) => enYakin(q, p.noktalar, true).uz < 1.5)) return false;
        const yerlesim = parselListe.some((p) => icinde(q, p.noktalar)) || evYakininda(q);
        if (!yerlesim) return true;
        if (tur === "Kaya") return !parselListe.some((p) => icinde(q, p.noktalar));
        if (["Sokak", "Bitki", "Bahce", "Citler", "Agaclar"].includes(tur)) {
            // Sıra evlerin arka avlusu (çitli avlu, fırın, çamaşır ipi) olduğu gibi kalır
            if (tur !== "Sokak" && ada.arkaBahceler.some((a) => icinde(q, a)) && !parselListe.some((p) => icinde(q, p.noktalar))) return !/^(Havuz01|KusBanyosu0\d)$/.test(model);
            return false;
        }
        return true;
    }

    return { ada, parcalar, parklar, numaralar, kalsinMi };
}
