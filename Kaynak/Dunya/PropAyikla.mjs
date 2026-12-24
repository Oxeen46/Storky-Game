// Prop ayıklama (Oturum 36, DuzeltmePlani "P"): her prop bir sebeple durur, elde model var diye konmaz.
// Zincirin son adımıdır: PlanCiz.mjs → VillaPlaniUygula.mjs → BolgePlaniUygula.mjs → PropAyikla.mjs
// 1) Katalogda "kullanilmaz" işaretli modeller bütün dünyadan çıkar.
// 2) Kalan kurallar yalnızca iki ana adada çalışır (keşif adaları sonra).
// Sonunda model model önceki ve sonraki sayı, toplam parça ve üçgen (LOD0) yazılır.
// Çalıştırma: node PropAyikla.mjs

import fs from "fs";
import path from "path";
import { katalog } from "./evBilgi.mjs";
import { yukseklikOku } from "./Koyucu.mjs";
import { tarlaBirlestir } from "./TarlaBirlestir.mjs";
import { tarlaHam } from "./Koyucu.mjs";

const kok = path.dirname(new URL(import.meta.url).pathname.replace(/^\/(\w:)/, "$1"));
const dosya = path.join(kok, "Yerlestirme.json");
const plan = JSON.parse(fs.readFileSync(dosya, "utf8"));
const yer = JSON.parse(fs.readFileSync(path.join(kok, "Yerlesim_Uretilen.json"), "utf8"));
const ANA = new Set(["Featherby Isle", "Villamar"]);

// ---------- Geometri ----------

const uzak = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]);
function icinde(p, P) {
    let ic = false;
    for (let i = 0, j = P.length - 1; i < P.length; j = i++) {
        const [xi, zi] = P[i], [xj, zj] = P[j];
        if (zi > p[1] !== zj > p[1] && p[0] < ((xj - xi) * (p[1] - zi)) / (zj - zi) + xi) ic = !ic;
    }
    return ic;
}
function parcaUzak(p, a, b) {
    const dx = b[0] - a[0], dz = b[1] - a[1], L = dx * dx + dz * dz;
    const t = L ? Math.max(0, Math.min(1, ((p[0] - a[0]) * dx + (p[1] - a[1]) * dz) / L)) : 0;
    return Math.hypot(p[0] - a[0] - dx * t, p[1] - a[1] - dz * t);
}
const cizgiUzak = (p, N) => { let m = 1e9; for (let i = 0; i < N.length - 1; i++) m = Math.min(m, parcaUzak(p, N[i], N[i + 1])); return m; };
const sinirUzak = (p, P) => cizgiUzak(p, [...P, P[0]]);
// aynı yerde hep aynı sonucu veren 0–1 sayı
const karma = (x, z) => { const s = Math.sin(x * 12.9898 + z * 78.233) * 43758.5453; return s - Math.floor(s); };
// öbek öbek seyreltme: düşük frekanslı dalga, eşiğin üstü kalır
const obek = (x, z) => (Math.sin(x / 23) + Math.cos(z / 19) + Math.sin((x + z) / 31)) / 3;

// ---------- Ada bilgisi ----------

function adaBilgi(adAd) {
    const a = yer.adalar.find((q) => q.ad === adAd);
    const alanlar = (a?.alanlar || []).filter((q) => q.noktalar?.length > 2);
    const tur = (t) => alanlar.filter((q) => q.tur === t);
    const yap = (ad) => a?.yapilar.find((q) => q.ad === ad);
    const h = yukseklikOku(adAd);
    return {
        h, alanlar, tur, yap,
        alanda: (p, t, pay = 0) => tur(t).some((q) => icinde(p, q.noktalar) || (pay > 0 && sinirUzak(p, q.noktalar) < pay)),
        yolda: (p, pay, yayaHaric) => (a?.yollar || []).some((y) => y.noktalar?.length > 1 && !(yayaHaric && y.yaya && cizgiUzak(p, y.noktalar) > 2.4) && cizgiUzak(p, y.noktalar) < (y.genislik || 2) / 2 + pay),
        yolPuani: (p) => (a?.yollar || []).filter((y) => y.noktalar?.length > 1 && cizgiUzak(p, y.noktalar) < (y.genislik || 2) / 2 + 12).reduce((s, y) => s + (y.genislik || 2), 0),
        // su kenarı: 18 m içinde deniz (0 m altı) var mı; rıhtımdaki kızak kayıkları da girer
        suKenari: (p) => { for (let r = 0; r <= 18; r += 1.5) for (let k = 0; k < 12; k++) if (h.y(p[0] + Math.cos(k * 0.5236) * r, p[1] + Math.sin(k * 0.5236) * r) < 0.05) return true; return false; },
    };
}

// ---------- Kurallar ----------
// Her kural: modeller, açıklama, karar(satir, baglam) → true kalır, false çıkar, "Model" adı verilirse o modele döner.

const CICEK = /^CicekObek/;
const DOGA_CALI = new Set(["Cali02", "KuruCali01", "KuruCali02", "Agav01", "DevrikKutuk01"]);
const KUS_SUSU = new Set(["TunekDiregi01", "KusBanyosu01", "KusBanyosu02"]);
const MASA = new Set(["KafeMasasi01", "Masa01", "Sandalye01", "Semsiye01"]);
const ISTIF = new Set(["Koli01", "Palet01", "Besik01"]);
const PAZAR = new Set(["MeyveKasasi01", "MeyveKasasi02", "SebzeSepeti01", "SebzeSepeti02", "EkmekSepeti01", "EkmekSepeti02", "PeynirYigini01", "PeynirYigini02",
    "UnCuvali01", "UnCuvali02", "KarpuzYigini01", "KarpuzYigini02", "KabakYigini01", "KabakYigini02", "ZeytinKupu01", "ZeytinKupu02"]);
const TEZGAH = new Set(["MeyveTezgahi01", "BalikTezgahi01", "CicekTezgahi01", "EkmekTezgahi01", "PazarCardagi01"]);
const TARLA_ESYASI = new Set(["ElArabasi01", "SamanBalyasi01", "SamanBalyasi02"]);
const FIRIN_YERI = ["Hammock House"];   // Nonna's Corner fırını OzelYerler'de Sokak grubunda elle konan tek fırındır; Windmill Knoll keşif adası, dokunulmaz

const KURALLAR = [
    { ad: "Çiçek öbeği", m: (s) => CICEK.test(s), not: "Yalnızca bahçe ve park tarhlarında; açık arazide arazi boyası ve 3D çim var",
        k: (r, b) => !!r[7]?.sebep || ["Park", "Bahce"].includes(b.tur) },
    { ad: "Kamış", m: (s) => s === "Kamis01", not: "Yalnızca ıslak zeminde (sazlık, göl kıyısı); avlu ve meydanda yok (not 33)",
        k: (r, b) => (b.A.alanda(r.p, "sazlik") || b.A.alanda(r.p, "gol", 8)) && !["avlu", "meydan", "rihtim", "park"].some((t) => b.A.alanda(r.p, t, 1)) && obek(r.p[0], r.p[1]) > -0.1 },
    { ad: "Doğadaki çalı ve kütük", m: (s) => DOGA_CALI.has(s), not: "Sebebi yazılı olan (ev önü, park) kalır; doğada seyrek, öbek öbek",
        k: (r) => !!r[7]?.sebep || obek(r.p[0], r.p[1]) > 0.12 },
    { ad: "Arı kovanı", m: (s) => /^AriKovani0/.test(s), not: "Yalnızca tarladaki arılıkta, arılıklar arası en az 90 m (not 1, 14)", ara: 90, cift: 3,
        k: (r, b) => b.tur === "Tarla" },
    { ad: "Tünek ve kuş banyosu", m: (s) => KUS_SUSU.has(s), not: "Parkta; bahçe ve avluda dörtte biri",
        k: (r, b) => b.tur === "Park" || karma(r.p[0], r.p[1]) < 0.25 },
    { ad: "Kırmızı posta kutusu", m: (s) => s === "PostaKutusu02", not: "Yalnızca meydanda; evlerde küçük kutu (not 49). Direkli kutu M2'de gelir",
        k: (r, b) => b.A.alanda(r.p, "meydan", 2) || "PostaKutusu01" },
    { ad: "Taş fırın", m: (s) => s === "TasFirin01", not: "Yalnızca Nonna's Corner ve Hammock House (not 83, 85, 89)",
        k: (r, b) => b.tur === "Sokak" || b.firin.some((q) => uzak(q, r.p) < 22) },
    { ad: "Duvar çeşmesi", m: (s) => s === "DuvarCesmesi02", not: "Avlu ortasında duvarsız duruyor; duvara konan T'de (not 87)", k: () => false },
    { ad: "Yolun içinde kalan çit ve lamba", m: (s) => /^(Cit|KusCit|KusLamba|SokakLamba)/.test(s), not: "Patika iki bahçenin ortak çitinin üstünden geçiyorsa orası açık geçit kalır (Oturum 38)",
        k: (r, b) => !b.A.yolda(r.p, -0.2) },
    { ad: "Masa, sandalye, şemsiye", m: (s) => MASA.has(s), not: "Yalnızca kafe, meydan, piknik ve plajda; yoldaki kafe masası ve masanın üstündeki fazla şemsiye çıkar (not 75, 90–92)",
        k: (r, b) => {
            if (["Bahce", "Tarla"].includes(b.tur)) return false;
            if (r[0] === "KafeMasasi01" && b.A.yolda(r.p, 0.9, true)) return false; // yaya sokağının kenarındaki masa kalır
            if (r[0] === "Semsiye01" && b.kafe.some((q) => uzak(q, r.p) < 1.6)) return false;
            return true;
        } },
    { ad: "Yön direği", m: (s) => s === "YonDirek01", not: "Ana kavşaklarda; aralarında en az 150 m", ara: 150, puan: true, k: () => true },
    { ad: "Koli, palet, beşik", m: (s) => ISTIF.has(s), not: "Yalnızca Cargo Yard'da istif", k: (r, b) => b.A.alanlar.some((q) => q.ad === "Cargo Yard" && (icinde(r.p, q.noktalar) || sinirUzak(r.p, q.noktalar) < 4)) },
    { ad: "Pazar eşyası ve küp", m: (s) => PAZAR.has(s), not: "Pazar tezgâhı ve dükkân önünde; küp ayrıca Olive Farm önünde (not 66)",
        k: (r, b) => /^ZeytinKupu/.test(r[0])
            ? b.tezgah.some((q) => uzak(q, r.p) < 8) || (b.olive && uzak(b.olive, r.p) < 25)
            : b.tur === "Sokak" },
    { ad: "Kayık", m: (s) => s === "Kayik01", not: "Yalnızca su kenarında (not 40)", k: (r, b) => b.A.suKenari(r.p) },
    { ad: "El arabası, saman", m: (s) => TARLA_ESYASI.has(s), not: "Yalnızca tarlada", k: (r, b) => b.tur === "Tarla" },
    { ad: "Bahçedeki makine", m: (s) => s === "DisliMakine01" || s === "BuharMotoru01", not: "Makine yalnızca StorkWorks'te (not 17, 28)", k: (r, b) => b.tur === "Yapilar" },
    { ad: "Taş duvar", m: (s) => s === "TasDuvar01", not: "Zeytinlik ve meydan sınırı demir çite geçer (M)", k: () => false },
    { ad: "Çamaşır ipi", m: (s) => s === "CamasirIpi01", not: "Bahçelere rastgele; iki bina arasına T'de konur", k: () => false },
];

// ---------- Uygula ----------

const say = (P) => { const c = {}; let n = 0, u = 0; for (const g of Object.values(P.adalar)) for (const rs of Object.values(g)) for (const r of rs) { c[r[0]] = (c[r[0]] || 0) + 1; n++; u += katalog[r[0]]?.ucgen || 0; } return { c, n, u }; };
const once = say(plan);
const rapor = [], kuralSay = {};

for (const [adAd, gruplar] of Object.entries(plan.adalar)) {
    // 1) kullanılmayan modeller her yerden
    for (const g of Object.keys(gruplar)) gruplar[g] = gruplar[g].filter((r) => !katalog[r[0]]?.kullanilmaz || tarlaHam(r[0]));
    if (!ANA.has(adAd)) continue;

    // 2) ana adalarda kurallar
    const A = adaBilgi(adAd), hepsi = [];
    for (const [g, rs] of Object.entries(gruplar)) for (const r of rs) hepsi.push(r);
    const yeri = (ad) => { const y = A.yap(ad); return y ? [y.x, y.z] : null; };
    const olive = yeri("Olive Farm");
    const firin = FIRIN_YERI.map(yeri).filter(Boolean);
    const tezgah = hepsi.filter((r) => TEZGAH.has(r[0])).map((r) => [r[1], r[3]]);
    const kafe = hepsi.filter((r) => r[0] === "KafeMasasi01").map((r) => [r[1], r[3]]);
    const tutulan = new Map();

    for (const [g, rs] of Object.entries(gruplar)) {
        const tur = g.split("/")[1];
        const b = { tur, A, olive, tezgah, kafe, firin };
        gruplar[g] = rs.filter((r) => {
            r.p = [r[1], r[3]];
            const K = KURALLAR.find((q) => q.m(r[0]));
            if (!K) return true;
            let s = K.k(r, b);
            if (typeof s === "string") { r[0] = s; s = true; (kuralSay[K.ad] ||= { kalan: 0, cikan: 0, donen: 0 }).donen++; }
            if (s && K.ara) (tutulan.get(K) || tutulan.set(K, []).get(K)).push(r);
            const ks = (kuralSay[K.ad] ||= { kalan: 0, cikan: 0, donen: 0 });
            if (!s) ks.cikan++;
            return s;
        });
    }

    // aralık kuralları: önce puanı yüksek olan, sonra en az "ara" metre; "cift" içindekiler (kovan çifti) birlikte kalır
    for (const [K, L] of tutulan) {
        const sirali = K.puan ? [...L].sort((a, b) => A.yolPuani(b.p) - A.yolPuani(a.p)) : L;
        const merkez = [], at = new Set();
        for (const r of sirali) {
            const yakin = merkez.find((q) => uzak(q, r.p) < K.ara);
            if (!yakin) merkez.push(r.p);
            else if (!(K.cift && uzak(yakin, r.p) < K.cift)) at.add(r);
        }
        for (const g of Object.keys(gruplar)) gruplar[g] = gruplar[g].filter((r) => { if (at.has(r)) { kuralSay[K.ad].cikan++; return false; } return true; });
    }
    for (const g of Object.keys(gruplar)) { for (const r of gruplar[g]) delete r.p; if (!gruplar[g].length) delete gruplar[g]; }
}

// ---------- Rapor ----------

const sonra = say(plan);
for (const g of Object.values(plan.adalar)) for (const rs of Object.values(g)) for (const r of rs) {
    const K = KURALLAR.find((q) => q.m(r[0])); if (K) kuralSay[K.ad].kalan++;
}
const M = (n) => (n / 1e6).toFixed(2) + " M";
rapor.push(`Parça: ${once.n} → ${sonra.n} (${sonra.n - once.n})`, `Üçgen (LOD0): ${M(once.u)} → ${M(sonra.u)}`, "", "Kural | kalan | çıkan | başka modele");
for (const K of KURALLAR) { const s = kuralSay[K.ad] || { kalan: 0, cikan: 0, donen: 0 }; rapor.push(`${K.ad} | ${s.kalan} | ${s.cikan} | ${s.donen || ""}  · ${K.not}`); }
rapor.push("", "Model | önce | sonra");
for (const m of Object.keys({ ...once.c, ...sonra.c }).sort()) if ((once.c[m] || 0) !== (sonra.c[m] || 0)) rapor.push(`${m} | ${once.c[m] || 0} | ${sonra.c[m] || 0}`);

// kuş adasında kuş simgeli yeşil bayrak dalgalanır (Oturum 37)
for (const rows of Object.values(plan.adalar["Featherby Isle"])) for (const r of rows) if (r[0] === "BayrakDirek01") r[0] = "BayrakDirek02";

// buğday ve ayçiçeği tarlaları bloklara çevrilir (Oturum 37)
rapor.push("", "Tarla: " + JSON.stringify(tarlaBirlestir(plan.adalar)));

fs.writeFileSync(dosya, JSON.stringify(plan).replace(/\],\[/g, "],\n["));
console.log(rapor.join("\n"));
