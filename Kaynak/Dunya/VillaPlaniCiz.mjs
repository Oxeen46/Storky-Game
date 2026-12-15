// VillaPlani.mjs çıktısını yukarıdan çizer: genel harita ve iki parsellik yakın görünüş (SVG) + sayım.
// Çalıştırma: node VillaPlaniCiz.mjs <cikisKlasoru>

import fs from "fs";
import path from "path";
import * as V from "./VillaPlani.mjs";

const CIKIS = process.argv[2] || ".";
const { ada, evParsel, parcalar, PARK, parkPatikalari, kaldirilanAgaclar, katalog, kiyi } = V;

// ---------- Renkler ----------

const AGAC_RENK = { Selvi01: "#2e5e34", Kiraz01: "#f2a7c3", Yaprak02: "#5f9e4a", Yaprak03: "#3f7f3a", Begonvil01: "#d0479a", Limon01: "#e8d84a", Portakal01: "#f0a040", Nar01: "#c8463c", Incir01: "#7a8f3a" };
const RENK = {
    CitAhsap01: "#8a5a2b", BahceKapisi01: "#e07b1f", PostaKutusu01: "#2b6fd6", PostaKutusu02: "#2b6fd6", BahceCali01: "#2f6b2f", Cali02: "#3d7d36",
    CicekObekBeyaz01: "#ffffff", Lavanta01: "#9b7fd6", Havuz01: "#45b7e6", BahceKulubesi01: "#a8743f", SokakLambasi01: "#ffd21f", Bank01: "#7a4b25",
    CopKutusu01: "#555", Tabela01: "#d23c3c", Salincak01: "#ff8a00", Kaydirak01: "#ff5a00",
    CitBeyaz01: "#ffffff", Pergola01: "#b98a5a", MeydanCesmesi01: "#7fc8e8", Cardak01: "#c9a27a", KafeMasasi01: "#e8e0c8", Masa01: "#a8743f",
    Sandalye01: "#7a4b25", PiknikSepeti01: "#c8a060", KumKalesi01: "#e0c070", CicekObekKirmizi01: "#e04040", CicekObekSari01: "#f2d02a", CicekObekMor01: "#a050d0",
};
const ENAZ = { SokakLambasi01: 1.1, PostaKutusu01: 0.9, PostaKutusu02: 0.9, CopKutusu01: 0.8, Tabela01: 0.9, CicekObekBeyaz01: 0.7 };

// ---------- Çizici ----------

function cizici(sinir, olcek) {
    const px = (q) => [((q[0] - sinir.x0) * olcek).toFixed(1), ((sinir.z1 - q[1]) * olcek).toFixed(1)];
    const str = (pts) => pts.map((q) => px(q).join(",")).join(" ");
    const W = Math.round((sinir.x1 - sinir.x0) * olcek), H = Math.round((sinir.z1 - sinir.z0) * olcek);
    const s = [`<svg xmlns="http://www.w3.org/2000/svg" width="${W}" height="${H}" viewBox="0 0 ${W} ${H}" font-family="Segoe UI, sans-serif">`];
    s.push(`<rect width="${W}" height="${H}" fill="#a9d47f"/>`);
    const alanRenk = { kumsal: "#ecd9a6", koru: "#8cbf6e", park: "#9ad883", tarla: "#e3cf7a", zeytinlik: "#a7c477", meyve: "#a6cf72" };
    for (const a of ada.alanlar) if (alanRenk[a.tur]) s.push(`<polygon points="${str(a.noktalar)}" fill="${alanRenk[a.tur]}" opacity="0.6"/>`);
    const kara = kiyi.karalar.find((k) => k.ad === ada.ad);
    // park alanı ve patikalar
    s.push(`<rect x="${px([PARK.x0, PARK.z1])[0]}" y="${px([PARK.x0, PARK.z1])[1]}" width="${(PARK.x1 - PARK.x0) * olcek}" height="${(PARK.z1 - PARK.z0) * olcek}" fill="#b5e69a" stroke="#4d8a3a" stroke-width="1"/>`);
    s.push(`<circle cx="${px([2248, -217])[0]}" cy="${px([2248, -217])[1]}" r="${9 * olcek}" fill="#ecd9a6"/>`);
    for (const y of ada.yollar) {
        const sokak = evParsel.some(({ ev }) => ev.yol === y.ad);
        if (sokak) s.push(`<polyline points="${str(y.noktalar)}" fill="none" stroke="#e6e1d6" stroke-width="${(y.genislik + 6.7) * olcek}" stroke-linejoin="round"/>`);
        // kaldırım (1,75–3,35 m), çim refüj (0,28–1,75 m), bordür: AraziUret yolSeritleri ile aynı
        if (sokak) s.push(`<polyline points="${str(y.noktalar)}" fill="none" stroke="#9ccf74" stroke-width="${(y.genislik + 3.5) * olcek}" stroke-linejoin="round"/>`);
        if (sokak) s.push(`<polyline points="${str(y.noktalar)}" fill="none" stroke="#c9c4b8" stroke-width="${(y.genislik + 0.56) * olcek}" stroke-linejoin="round"/>`);
        const asfalt = y.sinif === "cadde" || sokak;
        s.push(`<polyline points="${str(y.noktalar)}" fill="none" stroke="${asfalt ? "#8f949a" : "#c9a57a"}" stroke-width="${y.genislik * olcek}" stroke-linejoin="round" stroke-linecap="round"/>`);
    }
    for (const d of ada.donusler) s.push(`<circle cx="${px([d.x, d.z])[0]}" cy="${px([d.x, d.z])[1]}" r="${d.r * olcek}" fill="#8f949a"/>`);
    for (const p of parkPatikalari) s.push(`<polyline points="${str(p.noktalar)}" fill="none" stroke="#d8b98a" stroke-width="${2.5 * olcek}" stroke-linejoin="round" stroke-linecap="round"/>`);
    // evler, parseller, yürüme yolları
    for (const { ev, parsel } of evParsel) {
        s.push(`<polygon points="${str(parsel)}" fill="none" stroke="#5a7a3a" stroke-width="0.8" stroke-dasharray="3,3"/>`);
        const f = V.ileri(ev.yaw), k = [ev.kapiX, ev.kapiZ];
        let son = k;
        for (let t = 0; t < 20; t += 0.5) { const q = V.ekle(k, f, t); if (V.enYakin(q, ada.yollar.find((y) => y.ad === ev.yol).noktalar).uz < ev.yol.length * 0 + 3.5 + 3.35) { son = q; break; } }
        s.push(`<line x1="${px(k)[0]}" y1="${px(k)[1]}" x2="${px(son)[0]}" y2="${px(son)[1]}" stroke="#e6e1d6" stroke-width="${1.8 * olcek}"/>`);
        s.push(`<polygon points="${str(V.kutuKoseleri(ev.x, ev.z, ev.w, ev.d, ev.yaw))}" fill="#f6efe2" stroke="#b5532f" stroke-width="2"/>`);
        if (ev.teslimat) s.push(`<text x="${px([ev.x, ev.z])[0]}" y="${+px([ev.x, ev.z])[1] + 5}" font-size="${Math.max(11, 4 * olcek)}" text-anchor="middle" fill="#b5532f" font-weight="bold">T${ev.teslimat}</text>`);
    }
    for (const y of ada.yapilar) if (y.x > sinir.x0 && y.x < sinir.x1 && y.z > sinir.z0 && y.z < sinir.z1 && y.tur !== "park") {
        s.push(`<polygon points="${str(V.kutuKoseleri(y.x, y.z, y.w || 10, y.d || 10, y.yaw || 0))}" fill="#f1d9c9" stroke="#8a3a2a" stroke-width="2"/>`);
        s.push(`<text x="${px([y.x, y.z])[0]}" y="${+px([y.x, y.z])[1] - (y.d || 10) * olcek / 2 - 4}" font-size="13" text-anchor="middle" fill="#3a2a1a">${y.ad}</text>`);
    }
    // korunun kalan ağaçları (soluk) ve kaldırılanlar (×)
    const kalk = new Set(kaldirilanAgaclar);
    for (const t of ada.agaclar) if (!kalk.has(t) && t.x > sinir.x0 && t.x < sinir.x1 && t.z > sinir.z0 && t.z < sinir.z1) { const q = px([t.x, t.z]); s.push(`<circle cx="${q[0]}" cy="${q[1]}" r="${2.6 * olcek}" fill="#4f8a3c" opacity="0.45"/>`); }
    for (const t of kaldirilanAgaclar) { const q = px([t.x, t.z]); s.push(`<text x="${q[0]}" y="${+q[1] + 4}" font-size="12" text-anchor="middle" fill="#c0392b">×</text>`); }
    // parçalar: ağaçlar daire, diğerleri kendi kutusu
    const sira = (p) => (AGAC_RENK[p.model] ? 2 : p.model.startsWith("Cit") || p.model === "BahceKapisi01" ? 0 : 1);
    for (const p of [...parcalar].sort((a, b) => sira(a) - sira(b))) {
        const k = katalog[p.model]?.kutu || [-0.5, -0.5, 0.5, 0.5];
        if (AGAC_RENK[p.model]) {
            const r = Math.max(k[2] - k[0], k[3] - k[1]) / 2;
            const q = px([p.x, p.z]);
            s.push(`<circle cx="${q[0]}" cy="${q[1]}" r="${r * olcek}" fill="${AGAC_RENK[p.model]}" fill-opacity="0.85" stroke="#2c4a1f" stroke-width="1"/>`);
            continue;
        }
        const en = (k[2] - k[0]) * (p.ek?.en || 1), boy = k[3] - k[1], m = ENAZ[p.model] || 0;
        const w = Math.max(en, m), d = Math.max(boy, p.model.startsWith("Cit") ? 0.35 : m);
        s.push(`<polygon points="${str(V.kutuKoseleri(p.x, p.z, w, d, p.yaw))}" fill="${RENK[p.model] || "#999"}" stroke="#222" stroke-width="${p.model.startsWith("Cit") ? 0 : 0.6}"/>`);
    }
    return { s, px, W, H };
}

// ---------- Genel harita ve yakın görünüş ----------

const xs = [], zs = [];
for (const { parsel } of evParsel) for (const q of parsel) { xs.push(q[0]); zs.push(q[1]); }
const genel = cizici({ x0: Math.min(...xs) - 50, x1: Math.max(...xs) + 40, z0: Math.min(...zs) - 25, z1: Math.max(...zs) + 30 }, 3);
genel.s.push(`<text x="20" y="34" font-size="26" font-weight="bold" fill="#1d2b12">South Villas · plan önerisi</text>`);
genel.s.push("</svg>");
const yakin = cizici({ x0: 2440, x1: 2505, z0: -345, z1: -225 }, 11);
yakin.s.push("</svg>");
fs.mkdirSync(CIKIS, { recursive: true });
fs.writeFileSync(path.join(CIKIS, "SouthVillas_Plan.svg"), genel.s.join("\n"));
fs.writeFileSync(path.join(CIKIS, "SouthVillas_Yakin.svg"), yakin.s.join("\n"));
const park = cizici({ x0: 2168, x1: 2300, z0: -292, z1: -186 }, 9);
park.s.push("</svg>");
fs.writeFileSync(path.join(CIKIS, "SouthVillas_Park.svg"), park.s.join("\n"));

// ---------- Sayım ----------

const say = {};
for (const p of parcalar) say[p.model] = (say[p.model] || 0) + 1;
fs.writeFileSync(path.join(CIKIS, "SouthVillas_Sayim.json"), JSON.stringify({ toplam: parcalar.length, model: say, kaldirilanAgac: kaldirilanAgaclar.length }, null, 1));
console.log(genel.W, genel.H, yakin.W, yakin.H, parcalar.length);
