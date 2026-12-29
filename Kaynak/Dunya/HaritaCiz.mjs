// Oyun içi harita: güncel dizimden (Yerlesim_Uretilen.json + Yerlestirme.json + Yukseklik.json) yukarıdan çizim.
// Çıktı: Unity'de Assets/_Game/Textures/Harita/Harita_<Parca>.png (dünya + ada parçaları) ve
//        Assets/_Game/Arayuz/HaritaVeri.json (parçaların dünya kutusu, ışınlanma noktaları, bölge adları).
// Yazı resme girmez; adlar Unity'de çizilir. Çalıştırma: node HaritaCiz.mjs  (Edge ile PNG'ye çevirir)

import fs from "fs";
import path from "path";
import zlib from "zlib";
import { execFileSync } from "child_process";
import { yer, katalog, kutuKoseleri } from "./BolgePlani.mjs";

const kok = path.dirname(new URL(import.meta.url).pathname.replace(/^\/(\w:)/, "$1"));
const depo = path.resolve(kok, "..", "..");
const oku = (ad) => JSON.parse(fs.readFileSync(path.join(kok, ad), "utf8"));
const plan = oku("DunyaPlani.json"), kiyi = oku("DunyaPlani_Kiyi.json"), dizim = oku("Yerlestirme.json"), yuk = oku("Yukseklik.json");
const resimKlasoru = path.join(depo, "UnityProject/Assets/_Game/Textures/Harita");
const veriYolu = path.join(depo, "UnityProject/Assets/_Game/Arayuz/HaritaVeri.json");
const gecici = path.join(process.env.TEMP || ".", "StorkyHarita");
const EDGE = "C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe";
fs.mkdirSync(resimKlasoru, { recursive: true });
fs.mkdirSync(gecici, { recursive: true });

const DX0 = -plan.dunya.genislik / 2, DX1 = plan.dunya.genislik / 2, DZ0 = -plan.dunya.derinlik / 2, DZ1 = plan.dunya.derinlik / 2;
const s1 = (v) => Math.round(v * 10) / 10;
const pts = (a) => a.map((q) => `${s1(q[0])},${s1(-q[1])}`).join(" ");

// ---------- Renkler ----------

const R = {
    denizDerin: "#2f7f9e", denizSig: "#57bcc6", sig: "#8fdcd3", kopuk: "#e9fbf7",
    kum: [236, 217, 166], cimen: [168, 210, 115], cimenKoyu: [131, 184, 92], tepe: [122, 160, 88], kaya: [163, 150, 138],
    yol: "#c9bfae", yolKenar: "#9a8f7e", cadde: "#a7abb0", caddeKenar: "#7c8086", patika: "#dcc293",
    cati: "#d2603a", catiKus: "#caa244", yapi: "#c98f6a", golge: "#2a3a20",
};
// Twisty Canyon çöl adasıdır: kum, kızıl düzlük, kızıl duvar
const ADA_ZEMIN = { "Twisty Canyon": { kum: [238, 204, 150], cimen: [232, 178, 122], cimenKoyu: [222, 158, 104], tepe: [206, 134, 88], kaya: [160, 84, 58] } };
const ADA_TON = { "Villamar": [1.04, 1.02, 0.94], "Sunny Lagoon": [1.08, 1.05, 0.92] };
const ALAN = { kumsal: ["#ecd9a6", 0.9], koru: ["#6fa357", 0.45], orman: ["#5f9450", 0.5], park: ["#b5e69a", 0.7], tarla: ["#e3cf7a", 0.75], zeytinlik: ["#a7c477", 0.5], meyve: ["#9cc96a", 0.45], meydan: ["#e6dccb", 0.95], avlu: ["#ddd3c2", 0.95], rihtim: ["#cfc6b6", 0.95], cicek: ["#e4d98f", 0.5], cayir: ["#bfe08f", 0.35], sazlik: ["#93bf86", 0.6], bahce: ["#c8d88a", 0.6], gol: ["#5cb8df", 1] };
const silik = (tur) => tur === "sazlik" || ALAN[tur][1] <= 0.5;
const AGAC = /^(Selvi|Kiraz|Yaprak|Begonvil|Limon|Portakal|Nar|Incir|Elma|KucukAgac|Zeytin|Cam|BuyukAgac|FistikCami|Palmiye|YasliZeytin|Agac|Ladin|Mese|Kavak|Sogut|Hurma)/;
const AGAC_RENK = [[/^Kiraz/, "#f0a8c4"], [/^Begonvil/, "#d0479a"], [/^Limon/, "#d9cf4a"], [/^Portakal/, "#e9a040"], [/^Nar/, "#c0503c"], [/^(Zeytin|YasliZeytin)/, "#94a86a"], [/^Selvi/, "#2f6036"], [/^(Cam|FistikCami|Ladin)/, "#3f7344"], [/^Palmiye/, "#6fae4a"]];
const ESYA = [[/PlajBari|KampCadiri|HasirSemsiye/, "#e8b45a"], [/YuzenSal/, "#b08a5c"], [/Havuz|Cesme|Banyosu/, "#4fb6e3"], [/Salincak|Kaydirak|KumKalesi/, "#f08a2a"], [/Pergola|Cardak|Kulubesi|Kovani/, "#b98a5a"], [/Tekne|Sandal|Kayik|Yelkenli/, "#f4f1ea"]];

// ---------- PNG (yükseklik zemini için) ----------

function png(gen, yuk2, rgba) {
    const crc = (b) => { let c, t = []; for (let n = 0; n < 256; n++) { c = n; for (let k = 0; k < 8; k++) c = c & 1 ? 0xedb88320 ^ (c >>> 1) : c >>> 1; t[n] = c >>> 0; } let x = 0xffffffff; for (const v of b) x = t[(x ^ v) & 255] ^ (x >>> 8); return (x ^ 0xffffffff) >>> 0; };
    const parca = (tip, veri) => { const u = Buffer.alloc(4); u.writeUInt32BE(veri.length); const tv = Buffer.concat([Buffer.from(tip), veri]); const c = Buffer.alloc(4); c.writeUInt32BE(crc(tv)); return Buffer.concat([u, tv, c]); };
    const ihdr = Buffer.alloc(13); ihdr.writeUInt32BE(gen, 0); ihdr.writeUInt32BE(yuk2, 4); ihdr[8] = 8; ihdr[9] = 6;
    const ham = Buffer.alloc((gen * 4 + 1) * yuk2);
    for (let j = 0; j < yuk2; j++) { ham[j * (gen * 4 + 1)] = 0; rgba.copy(ham, j * (gen * 4 + 1) + 1, j * gen * 4, (j + 1) * gen * 4); }
    return Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), parca("IHDR", ihdr), parca("IDAT", zlib.deflateSync(ham, { level: 9 })), parca("IEND", Buffer.alloc(0))]);
}

const karis = (a, b, t) => a.map((v, i) => v + (b[i] - v) * t);
function zeminRengi(h, ny, R) {
    let c = h < 0.9 ? R.kum : h < 1.8 ? karis(R.kum, R.cimen, (h - 0.9) / 0.9) : h < 18 ? karis(R.cimen, R.cimenKoyu, (h - 1.8) / 16) : h < 60 ? karis(R.cimenKoyu, R.tepe, (h - 18) / 42) : karis(R.tepe, R.kaya, Math.min(1, (h - 60) / 60));
    if (ny < 0.8 && h > 1.5) c = karis(c, R.kaya, Math.min(1, (0.8 - ny) / 0.25));
    return c;
}

// Yükseklik ızgarasından gölgeli zemin resmi (deniz saydam); kuzey yukarıda
function zeminResmi(adaAd) {
    const g = yuk.adalar[adaAd];
    const H = new Int16Array(new Uint8Array(zlib.inflateSync(Buffer.from(g.veri, "base64"))).buffer);
    const { nx, nz } = g, a = yuk.adim, ton = ADA_TON[adaAd] || [1, 1, 1], renk = ADA_ZEMIN[adaAd] || R;
    const h = (i, j) => H[Math.min(nz - 1, Math.max(0, j)) * nx + Math.min(nx - 1, Math.max(0, i))] / 100;
    const out = Buffer.alloc(nx * nz * 4);
    const L = [-0.55, 0.62, 0.56]; // ışık kuzeybatıdan (x, y, z)
    for (let j = 0; j < nz; j++) for (let i = 0; i < nx; i++) {
        const y = h(i, j), o = ((nz - 1 - j) * nx + i) * 4;
        if (y < 0.05) continue;
        const dx = (h(i + 1, j) - h(i - 1, j)) / (2 * a), dz = (h(i, j + 1) - h(i, j - 1)) / (2 * a);
        const n = [-dx, 1, -dz], l = Math.hypot(...n), ny = 1 / l;
        const isik = (n[0] * L[0] + n[1] * L[1] + n[2] * L[2]) / l;
        const c = zeminRengi(y, ny, renk), k = 0.62 + 0.5 * isik;
        out[o] = Math.min(255, c[0] * k * ton[0]); out[o + 1] = Math.min(255, c[1] * k * ton[1]); out[o + 2] = Math.min(255, c[2] * k * ton[2]);
        out[o + 3] = y < 0.3 ? 255 * (y - 0.05) / 0.25 : 255;
    }
    return { href: "data:image/png;base64," + png(nx, nz, out).toString("base64"), x: g.x0 - a / 2, y: -(g.z0 + (nz - 0.5) * a), w: nx * a, h: nz * a };
}

// ---------- Çizim ----------

const s = [];
s.push(`<svg xmlns="http://www.w3.org/2000/svg" viewBox="${DX0} ${-DZ1} ${DX1 - DX0} ${DZ1 - DZ0}" preserveAspectRatio="none">`);
s.push(`<defs><radialGradient id="deniz" cx="50%" cy="50%" r="70%"><stop offset="0" stop-color="${R.denizSig}"/><stop offset="1" stop-color="${R.denizDerin}"/></radialGradient><filter id="yumusak" x="-20%" y="-20%" width="140%" height="140%"><feGaussianBlur stdDeviation="9"/></filter></defs>`);
s.push(`<rect x="${DX0}" y="${-DZ1}" width="${DX1 - DX0}" height="${DZ1 - DZ0}" fill="url(#deniz)"/>`);

// Deniz: kilometre ızgarası, kıyıdan açığa derinlik halkaları ve seyrek dalga çizgileri (hepsi silik; karanın altında kalır)
const izgara = [];
for (let x = Math.ceil(DX0 / 1000) * 1000; x <= DX1; x += 1000) izgara.push(`<path d="M${x} ${-DZ1}V${-DZ0}"/>`);
for (let z = Math.ceil(DZ0 / 1000) * 1000; z <= DZ1; z += 1000) izgara.push(`<path d="M${DX0} ${-z}H${DX1}"/>`);
s.push(`<g stroke="#fff" stroke-width="3" stroke-opacity="0.1" fill="none">${izgara.join("")}</g>`);
for (const [ana, kucuk] of [[620, 300], [420, 200]]) for (const k of kiyi.karalar) if (k.tur === "ana" || k.tur === "kesif") s.push(`<polygon points="${pts(k.kiyi)}" fill="${R.sig}" stroke="${R.sig}" stroke-width="${k.tur === "ana" ? ana : kucuk}" stroke-linejoin="round" opacity="0.12"/>`);
let tohum = 7;
const rastgele = () => (tohum = (tohum * 16807) % 2147483647) / 2147483647;
const dalga = [], uzak = (x, z) => Math.min(...kiyi.karalar.map((k) => Math.min(...k.kiyi.map((q) => Math.hypot(q[0] - x, q[1] - z)))));
for (let x = DX0 + 200; x < DX1; x += 420) for (let z = DZ0 + 160; z < DZ1; z += 360) {
    const dx = x + (rastgele() - 0.5) * 300, dz = z + (rastgele() - 0.5) * 240;
    if (rastgele() < 0.75 && uzak(dx, dz) > 170) dalga.push(`<path d="M${s1(dx - 36)} ${s1(-dz)}q9 -13 18 0t18 0t18 0t18 0"/>`);
}
s.push(`<g stroke="#fff" stroke-width="4.5" stroke-opacity="0.22" stroke-linecap="round" fill="none">${dalga.join("")}</g>`);

// Sığlık ve köpük
for (const k of kiyi.karalar) { const g = k.tur === "ana" ? 200 : k.tur.startsWith("kaya") ? 36 : 80; s.push(`<polygon points="${pts(k.kiyi)}" fill="${R.sig}" stroke="${R.sig}" stroke-width="${g}" stroke-linejoin="round" opacity="0.5"/>`); }
for (const k of kiyi.karalar) { const g = k.tur === "ana" ? 40 : k.tur.startsWith("kaya") ? 10 : 22; s.push(`<polygon points="${pts(k.kiyi)}" fill="${R.kopuk}" stroke="${R.kopuk}" stroke-width="${g}" stroke-linejoin="round" opacity="0.55"/>`); }
// Yükseklik ızgarası olmayan kayalıklar ve adacıklar
for (const k of kiyi.karalar) if (!yuk.adalar[k.ad]) s.push(`<polygon points="${pts(k.kiyi)}" fill="${k.tur === "adacik" ? "#a8a08f" : "#9a9187"}" stroke="#6f675d" stroke-width="2"/>`);

for (const ad of Object.keys(yuk.adalar)) { const z = zeminResmi(ad); s.push(`<image href="${z.href}" x="${z.x}" y="${z.y}" width="${z.w}" height="${z.h}" preserveAspectRatio="none"/>`); }
// Alanlar adanın kıyısına kırpılır (plan çokgenleri denize taşabiliyor)
for (const ada of yer.adalar) {
    const kara = kiyi.karalar.find((k) => k.ad === ada.ad), kimlik = "kirp" + ada.ad.replace(/[^A-Za-z]/g, "");
    if (kara) s.push(`<clipPath id="${kimlik}"><polygon points="${pts(kara.kiyi)}"/></clipPath>`);
    s.push(`<g${kara ? ` clip-path="url(#${kimlik})"` : ""}>`);
    // Silik doku alanları (koru, çayır, zeytinlik...) kenarsız geçer; planın köşeli bölge sınırları haritada iz bırakmasın
    for (const a of ada.alanlar) { const r = ALAN[a.tur]; if (r && silik(a.tur) && a.noktalar && !(a.tur === "koru" && ADA_ZEMIN[ada.ad])) s.push(`<polygon points="${pts(a.noktalar)}" fill="${r[0]}" fill-opacity="${r[1]}" filter="url(#yumusak)"/>`); }
    for (const a of ada.alanlar) { const r = ALAN[a.tur]; if (r && !silik(a.tur) && a.noktalar) s.push(`<polygon points="${pts(a.noktalar)}" fill="${r[0]}" fill-opacity="${r[1]}"${a.tur === "park" ? ` stroke="#5d9a45" stroke-width="1.2"` : ""}/>`); }
    for (const a of ada.alanlar) if (a.kum) s.push(`<circle cx="${a.kum.x}" cy="${-a.kum.z}" r="${a.kum.r}" fill="#ecd9a6"/>`);
    s.push("</g>");
}

// Nehirler (plan çizgisi, Chaikin ile yumuşatılmış)
const yumusat = (p, n = 3) => { for (let t = 0; t < n; t++) { const q = [p[0]]; for (let i = 0; i < p.length - 1; i++) { const a = p[i], b = p[i + 1]; q.push([a[0] * 0.75 + b[0] * 0.25, a[1] * 0.75 + b[1] * 0.25], [a[0] * 0.25 + b[0] * 0.75, a[1] * 0.25 + b[1] * 0.75]); } q.push(p[p.length - 1]); p = q; } return p; };
for (const a of plan.adalar) if (a.nehir) {
    const p = yumusat(a.nehir.map((q) => [q[0] + a.merkez[0], q[1] + a.merkez[1]]));
    s.push(`<polyline points="${pts(p)}" fill="none" stroke="#3f9ccc" stroke-width="22" stroke-linecap="round" stroke-linejoin="round"/>`);
    s.push(`<polyline points="${pts(p)}" fill="none" stroke="#5cb8df" stroke-width="16" stroke-linecap="round" stroke-linejoin="round"/>`);
}

// Yollar: önce kenar, sonra iç
for (const ada of yer.adalar) {
    const renk = (y) => y.sinif === "patika" ? [R.patika, "#b89a6a"] : y.sinif === "cadde" || ada.ad === "Villamar" ? [R.cadde, R.caddeKenar] : [R.yol, R.yolKenar];
    for (const y of ada.yollar) s.push(`<polyline points="${pts(y.noktalar)}" fill="none" stroke="${renk(y)[1]}" stroke-width="${y.genislik + 1.4}" stroke-linejoin="round" stroke-linecap="round"/>`);
    for (const d of ada.donusler) s.push(`<circle cx="${d.x}" cy="${-d.z}" r="${d.r + 0.7}" fill="${R.caddeKenar}"/>`);
    for (const y of ada.yollar) s.push(`<polyline points="${pts(y.noktalar)}" fill="none" stroke="${renk(y)[0]}" stroke-width="${y.genislik}" stroke-linejoin="round" stroke-linecap="round"/>`);
    for (const d of ada.donusler) s.push(`<circle cx="${d.x}" cy="${-d.z}" r="${d.r}" fill="${R.cadde}"/>`);
    for (const k of ada.kopruler) s.push(`<polygon points="${pts(kutuKoseleri(k.x, k.z, k.genislik + 1.5, k.uzunluk, k.yaw))}" fill="#b08a5c" stroke="#6d5032" stroke-width="0.8"/>`);
}

// Dizilmiş parçalar
const golge = [], cit = [], esya = [], bina = [], agac = [];
for (const gruplar of Object.values(dizim.adalar)) for (const [g, satirlar] of Object.entries(gruplar)) {
    const tur = g.slice(g.lastIndexOf("/") + 1);
    if (tur === "Bitki" || tur === "Tarla") continue;
    for (const r of satirlar) {
        const [m, x, , z, yaw = 0, o = 1] = r, ek = r[7] || {};
        const kat = katalog[m];
        const k = kat?.taban || kat?.kutu;
        if (!k) continue;
        const en = (k[2] - k[0]) * (ek.en || 1) * o, boy = (k[3] - k[1]) * o;
        const kx = ((k[0] + k[2]) / 2) * (ek.en || 1) * o, ky = ((k[1] + k[3]) / 2) * o, rr = (yaw * Math.PI) / 180;
        const cx = x + Math.cos(rr) * kx + Math.sin(rr) * ky, cz = z - Math.sin(rr) * kx + Math.cos(rr) * ky;
        if (AGAC.test(m)) {
            const yr = Math.max(0.8, Math.max(en, boy) / 2 * 0.85), renk = (AGAC_RENK.find(([re]) => re.test(m)) || [0, "#5e9a46"])[1];
            golge.push(`<circle cx="${s1(cx + yr * 0.35)}" cy="${s1(-cz + yr * 0.35)}" r="${s1(yr)}"/>`);
            agac.push(`<circle cx="${s1(cx)}" cy="${s1(-cz)}" r="${s1(yr)}" fill="${renk}"/>`);
            continue;
        }
        if (/Cit|Duvari|Korkuluk/.test(m) && !/Kapisi/.test(m)) { cit.push(`<polygon points="${pts(kutuKoseleri(cx, cz, en, Math.max(0.35, boy), yaw))}"/>`); continue; }
        const binaMi = tur === "Evler" || tur === "Yapilar";
        if (binaMi) {
            const renk = tur === "Evler" ? (m.startsWith("Kus") ? R.catiKus : R.cati) : R.yapi;
            golge.push(`<polygon points="${pts(kutuKoseleri(cx + 1.6, cz - 1.6, en, boy, yaw))}"/>`);
            bina.push(`<polygon points="${pts(kutuKoseleri(cx, cz, en, boy, yaw))}" fill="${renk}"/>`);
            continue;
        }
        const e = ESYA.find(([re]) => re.test(m));
        if (e) { esya.push(`<polygon points="${pts(kutuKoseleri(cx, cz, en, boy, yaw))}" fill="${e[1]}"/>`); continue; }
        if (Math.max(en, boy) >= 3.5) esya.push(`<polygon points="${pts(kutuKoseleri(cx, cz, en, boy, yaw))}" fill="#bfae95"/>`);
    }
}
s.push(`<g fill="${R.golge}" fill-opacity="0.22">${golge.join("")}</g>`);
s.push(`<g fill="#8a6a45" fill-opacity="0.85">${cit.join("")}</g>`);
s.push(`<g stroke="#5a4a3a" stroke-width="0.4">${esya.join("")}</g>`);
s.push(`<g stroke="#7a3a22" stroke-width="0.8">${bina.join("")}</g>`);
s.push(`<g stroke="#2c4a1f" stroke-width="0.5" stroke-opacity="0.6">${agac.join("")}</g>`);
s.push("</svg>");
fs.writeFileSync(path.join(gecici, "harita.svg"), s.join("\n"));

// ---------- Parçalar ve PNG ----------

const kutu = (k, pay) => { const xs = k.kiyi.map((q) => q[0]), zs = k.kiyi.map((q) => q[1]); return [Math.min(...xs) - pay, Math.min(...zs) - pay, Math.max(...xs) + pay, Math.max(...zs) + pay]; };
const dort = (v) => Math.max(4, Math.round(v / 4) * 4);
const parcalar = [{ ad: "Dunya", kutu: [DX0, DZ0, DX1, DZ1], pikselMetre: 4096 / (DX1 - DX0) }];
for (const k of kiyi.karalar) if (k.tur === "ana" || k.tur === "kesif") {
    const b = kutu(k, k.tur === "ana" ? 120 : 60), en = Math.max(b[2] - b[0], b[3] - b[1]);
    parcalar.push({ ad: k.ad.replace(/[^A-Za-z]/g, ""), kutu: b, pikselMetre: Math.min(2, 4096 / en) });
}
for (const p of parcalar) {
    const [x0, z0, x1, z1] = p.kutu;
    p.gen = dort((x1 - x0) * p.pikselMetre); p.yuk = dort((z1 - z0) * p.pikselMetre);
    const html = path.join(gecici, `${p.ad}.html`), cikis = path.join(resimKlasoru, `Harita_${p.ad}.png`);
    fs.writeFileSync(html, `<!DOCTYPE html><html><body style="margin:0;overflow:hidden"><img src="harita.svg#svgView(viewBox(${x0},${-z1},${x1 - x0},${z1 - z0}))" width="${p.gen}" height="${p.yuk}" style="display:block"></body></html>`);
    execFileSync(EDGE, ["--headless=new", "--disable-gpu", "--hide-scrollbars", "--force-device-scale-factor=1", "--virtual-time-budget=60000", `--window-size=${p.gen},${p.yuk}`, `--screenshot=${cikis}`, "file:///" + html.replace(/\\/g, "/")], { stdio: "ignore", timeout: 300000 });
    console.log("PNG", p.ad, p.gen + "x" + p.yuk, fs.statSync(cikis).size);
}

// ---------- Işınlanma noktaları ve adlar ----------

const noktalar = [];
const INIS = { "Twisty Canyon": [-104, -14], "Sunny Lagoon": [-28, 108] };   // ada ortası kemerin ya da suyun üstüyse: kamp yeri, iskele başı
for (const bh of kiyi.bolgeHaritalari) {
    const H = 8, toplam = bh.bolgeler.map(() => [0, 0, 0]);
    for (let j = 0; j < bh.nz; j++) for (let i = 0; i < bh.nx; i++) { const r = bh.izgara[j * bh.nx + i]; if (r >= 0) { const t = toplam[r]; t[0] += bh.x0 + (i + 0.5) * H; t[1] += bh.z0 + (j + 0.5) * H; t[2]++; } }
    bh.bolgeler.forEach((b, r) => {
        const t = toplam[r]; if (!t[2]) return;
        let m = [t[0] / t[2], t[1] / t[2]], en = null;
        for (let j = 0; j < bh.nz; j++) for (let i = 0; i < bh.nx; i++) if (bh.izgara[j * bh.nx + i] === r) { const q = [bh.x0 + (i + 0.5) * H, bh.z0 + (j + 0.5) * H], d = Math.hypot(q[0] - m[0], q[1] - m[1]); if (!en || d < en.d) en = { q, d }; }
        noktalar.push({ ad: b.ad, tur: "bolge", ada: bh.ada, x: s1(en.q[0]), z: s1(en.q[1]) });
    });
}
for (const ada of yer.adalar) for (const a of ada.alanlar) if (a.tur === "park" && a.noktalar) {
    const xs = a.noktalar.map((q) => q[0]), zs = a.noktalar.map((q) => q[1]);
    noktalar.push({ ad: a.ad, tur: "park", ada: ada.ad, x: s1(xs.reduce((u, v) => u + v) / xs.length), z: s1(zs.reduce((u, v) => u + v) / zs.length) });
}
for (const a of plan.adalar) {
    if (a.tur === "kesif") { const i = INIS[a.ad] || [0, 0]; noktalar.push({ ad: a.ad, tur: "kesif", ada: a.ad, x: a.merkez[0] + i[0], z: a.merkez[1] + i[1] }); }
    if (a.tur === "adacik") noktalar.push({ ad: a.ad, tur: "adacik", ada: a.ad, x: a.merkez[0], z: a.merkez[1] });
}
const adaAdlari = kiyi.karalar.filter((k) => k.tur === "ana").map((k) => { const b = kutu(k, 0); return { ad: k.ad, x: s1((b[0] + b[2]) / 2), z: s1(b[3] + 70) }; });

fs.writeFileSync(veriYolu, JSON.stringify({
    aciklama: "Kaynak/Dunya/HaritaCiz.mjs üretir; elle düzenleme. Birim metre, x doğu, z kuzey. kutu: [x0, z0, x1, z1].",
    dunya: [DX0, DZ0, DX1, DZ1],
    parcalar: parcalar.map((p) => ({ ad: p.ad, kutu: p.kutu.map(s1), gen: p.gen, yuk: p.yuk })),
    adalar: adaAdlari, noktalar,
}, null, 1));
console.log(noktalar.length, "nokta");
