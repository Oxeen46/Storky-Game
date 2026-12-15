// Villa sokağı bölge planı (Oturum 28, Safa: önce çizim, onaylanırsa Unity'de dizme).
// Girdi: Yerlesim_Uretilen.json (evler, parseller, yollar, alanlar), DunyaPlani_Kiyi.json (kıyı), ModelKatalog.json (ölçüler).
// Çıktı: <bolge>_Plan.json (her parçanın modeli, yeri, yönü ve sebebi) ve <bolge>_Plan.svg (yukarıdan çizim).
// Kullanım: VillaPlaniCiz.mjs içe aktarır; bölge adı BOLGE ortam değişkeninden (varsayılan South Villas).

import fs from "fs";
import path from "path";

// ---------- Girdi ----------

const BOLGE = process.env.BOLGE || "South Villas";
const kok = path.dirname(new URL(import.meta.url).pathname.replace(/^\/(\w:)/, "$1"));
const oku = (ad) => JSON.parse(fs.readFileSync(path.join(kok, ad), "utf8"));
const yer = oku("Yerlesim_Uretilen.json");
const kiyi = oku("DunyaPlani_Kiyi.json");
const katalog = oku("ModelKatalog.json");
const ada = yer.adalar.find((a) => a.evler.some((e) => e.bolge === BOLGE));
const evler = ada.evler.filter((e) => e.bolge === BOLGE);
const sokaklar = new Set(evler.map((e) => e.yol));
const yollarHepsi = ada.yollar;
const sokakYollari = yollarHepsi.filter((y) => sokaklar.has(y.ad));
const parseller = ada.parseller.filter((p) => sokaklar.has(p.yol));

// ---------- Geometri yardımcıları ----------

const rad = (d) => (d * Math.PI) / 180;
const ileri = (yaw) => [Math.sin(rad(yaw)), Math.cos(rad(yaw))];   // modelin önü (+Z)
const sag = (yaw) => [Math.cos(rad(yaw)), -Math.sin(rad(yaw))];    // modelin sağı (+X)
const ekle = (a, b, k = 1) => [a[0] + b[0] * k, a[1] + b[1] * k];
const fark = (a, b) => [a[0] - b[0], a[1] - b[1]];
const nokta = (a, b) => a[0] * b[0] + a[1] * b[1];
const uzun = (a) => Math.hypot(a[0], a[1]);
const birim = (a) => { const l = uzun(a) || 1; return [a[0] / l, a[1] / l]; };
const yawOf = (d) => (Math.atan2(d[0], d[1]) * 180) / Math.PI;

function kutuKoseleri(x, z, w, d, yaw) {
    const f = ileri(yaw), s = sag(yaw), m = [x, z];
    return [[-1, -1], [1, -1], [1, 1], [-1, 1]].map(([a, b]) => ekle(ekle(m, s, (a * w) / 2), f, (b * d) / 2));
}

function icinde(p, poly) {
    let ic = false;
    for (let i = 0, j = poly.length - 1; i < poly.length; j = i++) {
        const [xi, zi] = poly[i], [xj, zj] = poly[j];
        if (zi > p[1] !== zj > p[1] && p[0] < ((xj - xi) * (p[1] - zi)) / (zj - zi) + xi) ic = !ic;
    }
    return ic;
}

// Çoklu çizgide en yakın nokta: konum, yön, uzaklık, boyunca mesafe
function enYakin(p, pts) {
    let en = { uz: 1e9 }, top = 0;
    for (let i = 0; i < pts.length - 1; i++) {
        const a = pts[i], b = pts[i + 1], ab = fark(b, a), L = uzun(ab);
        const t = Math.max(0, Math.min(1, nokta(fark(p, a), ab) / (L * L || 1)));
        const q = ekle(a, ab, t), uz = uzun(fark(p, q));
        if (uz < en.uz) en = { q, yon: birim(ab), uz, s: top + t * L };
        top += L;
    }
    return en;
}

function boyunca(pts, s) {   // çizgi üzerinde s metredeki nokta ve yön
    for (let i = 0; i < pts.length - 1; i++) {
        const ab = fark(pts[i + 1], pts[i]), L = uzun(ab);
        if (s <= L || i === pts.length - 2) return { q: ekle(pts[i], ab, Math.min(1, s / L)), yon: birim(ab) };
        s -= L;
    }
}
const cizgiBoyu = (pts) => pts.slice(1).reduce((t, p, i) => t + uzun(fark(p, pts[i])), 0);


// ---------- Evler ve parselleri ----------

const evParsel = evler.map((e) => {
    const p = parseller.find((q) => icinde([e.x, e.z], q.noktalar));
    return { ev: e, parsel: p ? p.noktalar : null };
});

// ---------- Yerleşim kuralları (Safa, Oturum 28: her parçanın orada durma sebebi olmalı) ----------
// Villa sokağı: Amerikan banliyösüne benzer, Ege havasında. Garaj yok (Safa). Ön bahçe açık çim, arka bahçe çitli (KARARLAR Dünya).

const KURAL = {
    kaldirimDis: 3.35,        // yol kenarından kaldırımın dış kenarı (AraziUret yolSeritleri: w+1.75 .. w+3.35)
    refuj: 1.0,               // bordür ile kaldırım arasındaki çim şerit: yol kenarından ağaç ve lamba uzaklığı (m)
    sokakAgaciAralik: 2,      // her 2 parsel sınırında bir sokak ağacı
    lambaAralik: 30,          // lamba aralığı (m), iki yanda sırayla
    kavsakPay: 10,            // kavşak ve yol ucunda ağaç ve lamba yok (m)
    kapiPay: 2.5,             // yürüme yolu ve posta kutusundan en az uzaklık (m)
    citModul: 4.0,            // CitAhsap01 boyu
    onBahceAgacEnAz: 6.0,     // ön bahçe bundan derinse süs ağacı
    havuzArkaEnAz: 11.0,      // arka bahçe bundan derinse havuz olabilir
};
const SOKAK_AGACI = { "Coral Way": "Kiraz01", "Seabreeze Drive": "Yaprak02" };
const POSTA = { "Coral Way": "PostaKutusu01", "Seabreeze Drive": "PostaKutusu02" };
const ON_AGAC = ["Begonvil01", "Limon01", "Begonvil01", "Nar01"];
const MEYVE = ["Limon01", "Portakal01", "Incir01", "Nar01"];
const TESLIMAT = new Set(evler.filter((e) => e.teslimat).map((e) => e.teslimat));

const parcalar = [];
function koy(model, q, yaw, grup, sebep, kural = "zemin", ek = undefined) {
    parcalar.push({ model, x: +q[0].toFixed(2), z: +q[1].toFixed(2), yaw: +(((yaw % 360) + 360) % 360).toFixed(1), kural, grup, sebep, ...(ek ? { ek } : {}) });
}
const yolBul = (ad) => yollarHepsi.find((y) => y.ad === ad);
const cokluYol = yollarHepsi.filter((y) => y.sinif !== "patika");


// Parselin ev ekseninde ölçüsü: s (sağ), f (ön, yola doğru)
function yerel(ev, q) {
    const d = fark(q, [ev.x, ev.z]);
    return [nokta(d, sag(ev.yaw)), nokta(d, ileri(ev.yaw))];
}
const dunya = (ev, s, f) => ekle(ekle([ev.x, ev.z], sag(ev.yaw), s), ileri(ev.yaw), f);

// Parsel kenarındaki çiti dört metrelik parçalara böler; komşu parselle ortak kenar bir kez çizilir
const citKenarlari = [];
function cit(a, b, sebep, kapiSonda = false) {
    const ayni = citKenarlari.find(([p, r]) => (uzun(fark(p, a)) < 1.5 && uzun(fark(r, b)) < 1.5) || (uzun(fark(p, b)) < 1.5 && uzun(fark(r, a)) < 1.5));
    if (ayni && !kapiSonda) return;
    citKenarlari.push([a, b]);
    const ab = fark(b, a), L = uzun(ab), d = birim(ab), yaw = (Math.atan2(-d[1], d[0]) * 180) / Math.PI;
    let bas = 0;
    if (kapiSonda) {   // bahçe kapısı ön uçta: arka bahçeye giriş
        koy("BahceKapisi01", ekle(a, d, 1.15), yaw, "Citler", "Arka bahçeye giriş, ev cephesinin hemen arkasında", "egik");
        bas = 2.3;
    }
    const n = Math.max(1, Math.round((L - bas) / KURAL.citModul)), boy = (L - bas) / n;
    if (ayni) return;
    for (let i = 0; i < n; i++) koy("CitAhsap01", ekle(a, d, bas + boy * (i + 0.5)), yaw, "Citler", sebep, "egik", { en: +(boy / KURAL.citModul).toFixed(3) });
}

const sinirlar = [];   // sokak ağacı ve lamba için parsel ön köşeleri: {yol, q (ön köşe), ev}
evParsel.forEach(({ ev, parsel }, i) => {
    const P = parsel.map((q) => ({ q, l: yerel(ev, q) }));
    const on = [...P].sort((a, b) => b.l[1] - a.l[1]).slice(0, 2).sort((a, b) => a.l[0] - b.l[0]);   // sol-ön, sağ-ön
    const arka = [...P].sort((a, b) => a.l[1] - b.l[1]).slice(0, 2).sort((a, b) => a.l[0] - b.l[0]);  // sol-arka, sağ-arka
    const onF = Math.min(on[0].l[1], on[1].l[1]), arkaF = Math.max(arka[0].l[1], arka[1].l[1]);
    const cephe = ev.d / 2, onDerin = onF - cephe, arkaDerin = -ev.d / 2 - arkaF;
    const kapi = yerel(ev, [ev.kapiX, ev.kapiZ]);
    const teslimat = !!ev.teslimat;
    sinirlar.push({ yol: ev.yol, q: on[0].q, ev }, { yol: ev.yol, q: on[1].q, ev });

    // Posta kutusu: yürüme yolunun sağında, parselin ön çizgisinde (postacı yoldan bırakır)
    koy(POSTA[ev.yol], dunya(ev, kapi[0] + 1.4, onF - 0.6), ev.yaw, "Bahce", "Posta kutusu: yürüme yolunun yanında, yol kenarında");
    // Cephe çalıları: kapının iki yanında, cepheye yakın
    for (const yan of [-1, 1]) koy(i % 2 ? "BahceCali01" : "Cali02", dunya(ev, kapi[0] + yan * 2.2, cephe + 1.1), ev.yaw, "Bitki", "Ev önü süsü: kapının iki yanında");
    if (ev.w >= 12) for (const yan of [-1, 1]) if ([-2.2, 2.2].every((k) => Math.abs(yan * (ev.w / 2 - 0.8) - (kapi[0] + k)) > 1.6)) koy("CicekObekBeyaz01", dunya(ev, yan * (ev.w / 2 - 0.8), cephe + 0.9), ev.yaw, "Bitki", "Ev önü süsü: cephe köşesinde çiçek");
    // Ön bahçe süs ağacı: posta kutusunun karşı köşesinde (yürüme yolunu kapatmaz)
    if (onDerin >= KURAL.onBahceAgacEnAz && !teslimat) {
        const s = kapi[0] > 0 ? on[0].l[0] + 3.2 : on[1].l[0] - 3.2;
        koy(ON_AGAC[i % ON_AGAC.length], dunya(ev, s, cephe + onDerin * 0.55), ev.yaw + i * 47, "Agaclar", "Ön bahçe süs ağacı: posta kutusunun karşı köşesinde");
    }
    // Yan ve arka çit: cephe hizasından arkaya (ön bahçe açık kalır); kapı geniş yandaki çitte
    const yanSinir = (k, f) => { const t = (f - k[0].l[1]) / (k[1].l[1] - k[0].l[1]); return ekle(k[0].q, fark(k[1].q, k[0].q), t); };
    const solOn = yanSinir([arka[0], on[0]], cephe), sagOn = yanSinir([arka[1], on[1]], cephe);
    const solBosluk = -ev.w / 2 - on[0].l[0], sagBosluk = on[1].l[0] - ev.w / 2;
    cit(solOn, arka[0].q, "Arka bahçe çiti: yan sınır", solBosluk >= sagBosluk);
    cit(sagOn, arka[1].q, "Arka bahçe çiti: yan sınır", sagBosluk > solBosluk);
    cit(arka[0].q, arka[1].q, "Arka bahçe çiti: arka sınır");
    // Arka bahçe: meyve ağaçları arka köşelerde; ara ara havuz ya da kulübe
    const arkaOrta = -ev.d / 2 - arkaDerin / 2;
    koy(MEYVE[i % 4], dunya(ev, arka[0].l[0] + 3, arkaF + 3), i * 31, "Agaclar", "Arka bahçe meyve ağacı (Ege bahçesi)");
    if (i % 2 === 0) koy(MEYVE[(i + 1) % 4], dunya(ev, arka[1].l[0] - 3, arkaF + 3), i * 53, "Agaclar", "Arka bahçe meyve ağacı (Ege bahçesi)");
    if (i % 4 === 1 && arkaDerin >= KURAL.havuzArkaEnAz) koy("Havuz01", dunya(ev, 0, -ev.d / 2 - 2.0 - 1.92), ev.yaw, "Bahce", "Arka bahçe havuzu (her dört evden birinde)");
    else if (i % 3 === 0 && arkaDerin >= 7) koy("BahceKulubesi01", dunya(ev, (i % 2 ? 1 : -1) * (ev.w / 2 - 1), arkaF + 2.4), ev.yaw + 180, "Bahce", "Bahçe kulübesi: arka köşede, aletler için");
    if (i % 4 === 3 && arkaDerin >= 7) koy("Lavanta01", dunya(ev, 0, arkaOrta), ev.yaw, "Bitki", "Arka bahçede lavanta sırası");
});

// ---------- Sokak: ağaçlar ve lambalar refüjde, eşit aralıkla ----------

const kavsakUzak = (q, kendi) => cokluYol.every((y) => y.ad === kendi.ad || enYakin(q, y.noktalar).uz > y.genislik / 2 + KURAL.kavsakPay)
    && ada.donusler.every((d) => uzun(fark(q, [d.x, d.z])) > d.r + 4);
const kapidanUzak = (q) => evler.every((e) => {
    const y = ileri(e.yaw), k = [e.kapiX, e.kapiZ];
    for (let t = 0; t <= 14; t += 1) if (uzun(fark(q, ekle(k, y, t))) < KURAL.kapiPay + 0.9) return false;
    return true;
});
for (const y of sokakYollari) {
    const L = cizgiBoyu(y.noktalar);
    // Parsel sınırı başına bir nokta; aynı yerdeki iki köşe tek sayılır
    const noktalar = [];
    for (const s of sinirlar.filter((b) => b.yol === y.ad)) {
        const e = enYakin(s.q, y.noktalar), yan = Math.sign(nokta(fark(s.q, e.q), [-e.yon[1], e.yon[0]]));
        if (!noktalar.some((n) => n.yan === yan && Math.abs(n.s - e.s) < 4)) noktalar.push({ s: e.s, yan });
    }
    for (const yan of [-1, 1]) {
        const sira = noktalar.filter((n) => n.yan === yan).sort((a, b) => a.s - b.s);
        sira.forEach((n, k) => {
            const b = boyunca(y.noktalar, n.s), dik = [-b.yon[1] * yan, b.yon[0] * yan];
            const q = ekle(b.q, dik, y.genislik / 2 + KURAL.refuj);
            if (n.s < KURAL.kavsakPay || n.s > L - KURAL.kavsakPay || !kavsakUzak(q, y) || !kapidanUzak(q)) return;
            if (k % KURAL.sokakAgaciAralik === 0) koy(SOKAK_AGACI[y.ad], q, k * 61, "Sokak", `Sokak ağacı: ${y.ad} boyunca her iki parselde bir, refüjde`);
        });
    }
    // Lambalar: 30 m arayla, iki yanda sırayla; ağaç ve kapıdan uzak
    let yan = 1;
    for (let s = KURAL.kavsakPay + 5; s < L - KURAL.kavsakPay; s += KURAL.lambaAralik / 2) {
        let konuldu = false;
        for (const kay of [0, 3, -3, 6, -6]) {
            const b = boyunca(y.noktalar, s + kay), dik = [-b.yon[1] * yan, b.yon[0] * yan];
            const q = ekle(b.q, dik, y.genislik / 2 + KURAL.refuj);
            if (!kavsakUzak(q, y) || !kapidanUzak(q) || parcalar.some((p) => p.grup === "Sokak" && uzun(fark([p.x, p.z], q)) < 4)) continue;
            koy("SokakLambasi01", q, yawOf([-dik[0], -dik[1]]), "Sokak", `Sokak lambası: ${y.ad} boyunca 30 m arayla, iki yanda sırayla`);
            konuldu = true;
            break;
        }
        yan = -yan;
        if (!konuldu) continue;
    }
}

// ---------- Mahalle parkı: korunun kenarında açıklık, iki sokaktan patikayla ----------
// Eski salıncak ve kaydırak South Road'un doğusunda tek başına duruyordu (Safa: "park parka benzemiyor"); buraya taşınır.

const PARK = { ad: "Seabreeze Park", x0: 2175, x1: 2268, z0: -262, z1: -195 };
// Patikalar Yerlesim.json’da (YerlesimUret yumuşatır); yoksa taslak çizgi kullanılır
const parkTaslak = [
    { ad: "Park Path South", noktalar: [[2222, -306], [2218, -285], [2214, -262]], neden: "Coral Way çıkmazından parka" },
    { ad: "Park Path East", noktalar: [[2268, -200], [2290, -170], [2312, -163], [2330, -160]], neden: "Seabreeze Drive'dan parka" },
    { ad: "Park Loop", noktalar: [[2214, -262], [2214, -250], [2200, -240], [2200, -215], [2222, -205], [2250, -207], [2262, -222], [2262, -200], [2268, -200]], neden: "Park içi yürüyüş yolu" },
];
const parkPatikalari = parkTaslak.map((t) => yollarHepsi.find((y) => y.ad === t.ad) || t);
const parkIci = (q, pay = 0) => q[0] > PARK.x0 + pay && q[0] < PARK.x1 - pay && q[1] > PARK.z0 + pay && q[1] < PARK.z1 - pay;
const patikaUzak = (q, m) => parkPatikalari.every((p) => enYakin(q, p.noktalar).uz > m);
(() => {
    // KARARLAR "Parklar" (Safa, Oturum 28): sınırı belli, girişi kapılı ve tabelalı, içi dolu; ortada konulacak açık çim.
    const P = "Park";
    const yawOf = (d) => (Math.atan2(-d[1], d[0]) * 180) / Math.PI;   // modelin x ekseni d yönünde (çit)
    const bakis = (d) => (Math.atan2(d[0], d[1]) * 180) / Math.PI;    // modelin önü (+z) d yönüne bakar
    const girisler = [[2214, -262], [2268, -200]];
    const girisUzak = (q, m) => girisler.every((g) => uzun(fark(q, g)) > m);

    // Sınır: kesintisiz beyaz çit; girişte 5 m açıklık (kapı kemeri), içinde 1,5 m arayla çiçekli çalı
    const kose = [[PARK.x0, PARK.z0], [PARK.x1, PARK.z0], [PARK.x1, PARK.z1], [PARK.x0, PARK.z1]];
    for (let k = 0; k < 4; k++) {
        const a = kose[k], b = kose[(k + 1) % 4], L = uzun(fark(b, a)), d = birim(fark(b, a));
        const ic = [-d[1], d[0]];   // saat yönü tersine dolaşınca sol taraf parkın içi
        const n = Math.round(L / 4), boy = L / n;
        for (let i = 0; i < n; i++) {
            const q = ekle(a, d, boy * (i + 0.5));
            if (!girisUzak(q, 2.6)) continue;
            koy("CitBeyaz01", q, yawOf(d), P, "Park sınırı: kesintisiz beyaz çit, yalnızca girişlerde açık", "egik", { en: +(boy / 4).toFixed(3) });
        }
        for (let t = 3; t < L - 3; t += 7) {
            const q = ekle(ekle(a, d, t), ic, 1.6);
            if (girisUzak(q, 6) && patikaUzak(q, 2.5)) koy(t % 14 < 7 ? "BahceCali01" : "Cali02", q, t * 37, P, "Çit dibinde çalı: sınırı yeşille doldurur");
        }
    }

    // Girişler: pergola kemeri (kapı), iki yanında selvi, önünde park tabelası ve çiçek
    const giris = (g, dIc, ad, yanlar = [-1, 1]) => {   // yanlar: dış patikanın geçmediği yanlar
        const y = bakis(dIc), s1 = [dIc[1], -dIc[0]];
        koy("Pergola01", g, y, P, ad + ": giriş kemeri; patika altından geçer");
        for (const yn of yanlar) {
            koy("Selvi01", ekle(ekle(g, s1, yn * 4.2), dIc, -1.2), 0, P, ad + ": kapının iki yanında selvi");
            for (let i = 0; i < 3; i++) koy(["CicekObekKirmizi01", "CicekObekSari01", "CicekObekMor01"][i], ekle(ekle(g, s1, yn * (2.4 + i * 0.9)), dIc, 1.8), i * 50, P, ad + ": giriş çiçekliği");
        }
        koy("Tabela01", ekle(ekle(g, s1, yanlar[yanlar.length - 1] * 3.2), dIc, -3.2), bakis([-dIc[0], -dIc[1]]), P, ad + ": park tabelası, dışarıya bakar", "zemin", { ad: PARK.ad });
    };
    giris([2214, -262], [0, 1], "Güney girişi");
    giris([2268, -200], [-1, 0], "Doğu girişi", [-1]);   // dış patika kuzeydoğuya gider

    // Ağaç sırası: patikanın dış yanında, 12 m arayla gölge ağaçları (ortadaki çim açık kalır)
    const loop = parkPatikalari.find((y) => y.ad === "Park Loop").noktalar;
    const merkez = [2232, -232];
    const L = cizgiBoyu(loop);
    for (let t = 8; t < L - 6; t += 12) {
        const { q, yon } = boyunca(loop, t);
        let n = [-yon[1], yon[0]];
        if (nokta(fark(merkez, q), n) > 0) n = [-n[0], -n[1]];   // dış yan
        const a = ekle(q, n, 5);
        if (parkIci(a, 4) && a[1] < -205 && girisUzak(a, 8) && uzun(fark(a, [2248, -217])) > 13) koy(t % 24 < 12 ? "Yaprak03" : "Kiraz01", a, t * 13, P, "Ağaç sırası: patikanın dış yanında gölge, iç taraf açık çim");
    }
    // Bank ve lamba: patika boyunca, iç yana bakan banklar; lamba 20 m arayla
    for (let t = 14; t < L - 6; t += 20) {
        const { q, yon } = boyunca(loop, t);
        let n = [-yon[1], yon[0]];
        if (nokta(fark(merkez, q), n) > 0) n = [-n[0], -n[1]];
        const b = ekle(q, n, 2.4);
        if (girisUzak(b, 8) && uzun(fark(b, [2248, -217])) > 11) {
            koy("Bank01", b, bakis([-n[0], -n[1]]), P, "Bank: patika kenarında, açık çime bakar");
            koy("CopKutusu01", ekle(b, yon, 1.6), 0, P, "Çöp kutusu: bankın yanında");
        }
        const l = ekle(boyunca(loop, t + 10).q, n, -2.2);
        if (girisUzak(l, 4)) koy("SokakLambasi01", l, 0, P, "Park lambası: patika boyunca, 20 m arayla");
    }
    for (const [x, z] of [[2216, -284], [2290, -173]]) koy("SokakLambasi01", [x, z], 0, P, "Giriş patikası lambası");

    // Oyun alanı (kum, r 9 m): salıncak, kaydırak, kum kalesi; çevresinde ailelerin oturduğu banklar
    koy("Salincak01", [2243, -214], 180, P, "Oyun alanı: salıncak (South Road doğusundan taşındı)");
    koy("Kaydirak01", [2254, -220], 270, P, "Oyun alanı: kaydırak (South Road doğusundan taşındı)");
    koy("KumKalesi01", [2246, -222], 30, P, "Oyun alanı: kumda kum kalesi");
    for (const a of [200, 250, 300]) {
        const r = (a * Math.PI) / 180, q = [2248 + Math.cos(r) * 11, -217 + Math.sin(r) * 11];
        koy("Bank01", q, bakis(fark([2248, -217], q)), P, "Bank: oyun alanına bakar (aileler çocukları izler)");
    }
    koy("CopKutusu01", [2252, -229.5], 0, P, "Çöp kutusu: oyun alanı banklarının yanında");
    for (const [x, z] of [[2238, -207], [2259, -208]]) koy("BahceCali01", [x, z], x, P, "Oyun alanını çitten ayıran çalı");

    // Çeşme: güney girişinden sonra patikanın yanında; çevresinde çiçek halkası ve iki bank
    const c = [2226, -250];
    koy("MeydanCesmesi01", c, 0, P, "Park çeşmesi: güney girişinden içeri girince ilk görülen");
    for (let i = 0; i < 10; i++) {
        const r = (i * 36 * Math.PI) / 180;
        koy(["CicekObekKirmizi01", "CicekObekSari01", "CicekObekMor01", "CicekObekBeyaz01"][i % 4], ekle(c, [Math.cos(r), Math.sin(r)], 4.2), i * 40, P, "Çiçek tarhı: çeşmenin çevresinde halka");
    }
    for (const a of [20, 160]) {
        const r = (a * Math.PI) / 180, q = ekle(c, [Math.cos(r), Math.sin(r)], 6.6);
        koy("Bank01", q, bakis(fark(c, q)), P, "Bank: çeşmeye bakar");
    }

    // Piknik alanı: batıda koru tarafında, gölgede şemsiyeli masalar ve çardak
    for (const [x, z] of [[2186, -252], [2186, -240], [2194, -246]]) koy("KafeMasasi01", [x, z], x * 3, P, "Piknik masası: koru tarafında, gölgede");
    koy("PiknikSepeti01", [2188.2, -250.4], 30, P, "Piknik sepeti: masanın yanında");
    koy("Cardak01", [2186, -222], 45, P, "Çardak: piknik alanının kuzeyinde, altında masa");
    koy("Masa01", [2186, -222], 0, P, "Çardağın altında masa");
    for (const yn of [-1, 1]) koy("Sandalye01", [2186 + yn * 0.9, -222], yn > 0 ? 270 : 90, P, "Çardağın altında sandalye");
    for (const [x, z] of [[2181, -258], [2181, -200], [2263, -258]]) koy("Begonvil01", [x, z], x, P, "Köşe çiçeği: çitin köşesinde begonvil");

    // Çiçek tarhları: kuzey patikasının iki yanında
    for (let t = 0; t < 3; t++) for (let i = 0; i < 4; i++) {
        const q = [2214 + t * 7 + (i % 2) * 1.1, -201 + Math.floor(i / 2) * 1.1];
        koy(["CicekObekBeyaz01", "CicekObekMor01", "CicekObekSari01", "CicekObekKirmizi01"][(t + i) % 4], q, i * 30, P, "Çiçek tarhı: kuzey patikası ile çit arasında");
    }
    // Sınır ağaçları: çitin 5 m içinde, 15 m arayla (koru tarafı batı ve güney; piknik, oyun alanı ve girişler boş kalır)
    const dolu = parcalar.filter((q) => q.grup === P && !/^(CitBeyaz01|BahceCali01|Cali02)$/.test(q.model));
    for (const [a, b] of [[[PARK.x0 + 5, PARK.z1 - 6], [PARK.x0 + 5, PARK.z0 + 6]], [[PARK.x0 + 6, PARK.z0 + 5], [PARK.x1 - 6, PARK.z0 + 5]], [[PARK.x1 - 5, PARK.z0 + 6], [PARK.x1 - 5, PARK.z1 - 14]]]) {
        const Ls = uzun(fark(b, a)), d = birim(fark(b, a));
        for (let t = 0, i = 0; t <= Ls; t += 15, i++) {
            const q = ekle(a, d, t);
            if (girisUzak(q, 9) && patikaUzak(q, 5) && dolu.every((o) => Math.hypot(o.x - q[0], o.z - q[1]) > 5)) koy(i % 2 ? "Kiraz01" : "Yaprak03", q, t * 11, P, "Sınır ağacı: çitin içinde sıra, parkı çevreler ve gölge verir");
        }
    }
})();

// ---------- Köşe dükkânı: South Road'a bakan cephe ----------

(() => {
    const d = ada.yapilar.find((y) => y.ad === "South Corner Shop");
    if (!d) return;
    const on = (s, f) => ekle(ekle([d.x, d.z], sag(d.yaw), s), ileri(d.yaw), f);
    const cephe = (d.d || 12) / 2;
    koy("Bank01", on(-3, cephe + 1.5), d.yaw, "Sokak", "Dükkân önü bankı: alışveriş yapanlar oturur");
    koy("CopKutusu01", on(3, cephe + 1.2), d.yaw, "Sokak", "Dükkân önü çöp kutusu");
    koy("SokakLambasi01", on(5.5, cephe + 2.2), d.yaw + 180, "Sokak", "Dükkân önü lambası");
})();

// ---------- Kaldırılanlar: korudan park açıklığına ve patikalara düşen ağaçlar ----------

const kaldirilanAgaclar = ada.agaclar.filter((t) => parkIci([t.x, t.z], -3) || !patikaUzak([t.x, t.z], 3));

export { BOLGE, ada, parkIci, patikaUzak, katalog, kiyi, parcalar, evParsel, KURAL, PARK, parkPatikalari, kaldirilanAgaclar, kutuKoseleri, enYakin, ileri, sag, ekle };
