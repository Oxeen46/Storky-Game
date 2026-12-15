// Yerlestirme.json'daki iki ana adayı bölge bölge yukarıdan çizer (BolgePlaniUygula.mjs'ten sonra).
// Çıktı: <cikis>/BolgePlani.html (her bölge ve park bir kart, SVG) ve <cikis>/svg/<ad>.svg.
// Çalıştırma: node BolgePlaniCiz.mjs <cikisKlasoru>

import fs from "fs";
import path from "path";
import { yer, katalog, kutuKoseleri, ADALAR } from "./BolgePlani.mjs";

const kok = path.dirname(new URL(import.meta.url).pathname.replace(/^\/(\w:)/, "$1"));
const CIKIS = process.argv[2] || ".";
const plan = JSON.parse(fs.readFileSync(path.join(kok, "Yerlestirme.json"), "utf8"));

// ---------- Renkler ----------

const AGAC = /^(Selvi|Kiraz|Yaprak|Begonvil|Limon|Portakal|Nar|Incir|Elma|KucukAgac|Zeytin|Cam|BuyukAgac|FistikCami|Palmiye|YasliZeytin)/;
const AGAC_RENK = { Kiraz: "#f2a7c3", Begonvil: "#d0479a", Limon: "#e8d84a", Portakal: "#f0a040", Nar: "#c8463c", Incir: "#7a8f3a", Elma: "#c0d050", Selvi: "#2e5e34", Zeytin: "#8aa060" };
const RENK = [
    [/^(CitAhsap|KusCit)/, "#8a5a2b"], [/^CitBeyaz/, "#ffffff"], [/Kapisi/, "#e07b1f"], [/Posta/, "#2b6fd6"], [/Cali/, "#2f6b2f"],
    [/^CicekObekBeyaz/, "#ffffff"], [/^CicekObekKirmizi/, "#e04040"], [/^CicekObekSari/, "#f2d02a"], [/^CicekObekMor|Lavanta/, "#a050d0"],
    [/Havuz|Banyosu/, "#45b7e6"], [/Kulubesi|Kovani/, "#a8743f"], [/Lamba|Feneri/, "#ffd21f"], [/Bank/, "#7a4b25"], [/Cop/, "#555555"],
    [/Tabela/, "#d23c3c"], [/Salincak|Kaydirak|KumKalesi/, "#ff7a00"], [/Pergola|Cardak/, "#b98a5a"], [/Cesme/, "#7fc8e8"], [/Saksi|Kasasi|Kupu/, "#c0603a"],
    [/Tunek/, "#6b4a2a"], [/Sirasi/, "#5a9a40"], [/Masa|Sandalye/, "#a8743f"],
];
const renkOf = (m) => (RENK.find(([r]) => r.test(m)) || [0, "#999999"])[1];
const ENAZ = 0.7;

// ---------- Çizici ----------

function ciz(ada, gruplar, sinir, olcek, baslik, park) {
    const px = (q) => [((q[0] - sinir.x0) * olcek).toFixed(1), ((sinir.z1 - q[1]) * olcek).toFixed(1)];
    const str = (pts) => pts.map((q) => px(q).join(",")).join(" ");
    const icinde = (x, z, pay = 0) => x > sinir.x0 - pay && x < sinir.x1 + pay && z > sinir.z0 - pay && z < sinir.z1 + pay;
    const W = Math.round((sinir.x1 - sinir.x0) * olcek), H = Math.round((sinir.z1 - sinir.z0) * olcek);
    const s = [`<svg xmlns="http://www.w3.org/2000/svg" width="${W}" height="${H}" viewBox="0 0 ${W} ${H}" font-family="Segoe UI, sans-serif">`];
    s.push(`<rect width="${W}" height="${H}" fill="#a9d47f"/>`);
    const alanRenk = { kumsal: "#ecd9a6", koru: "#8cbf6e", park: "#b5e69a", tarla: "#e3cf7a", zeytinlik: "#a7c477", meyve: "#a6cf72", meydan: "#e6dccb", avlu: "#ddd3c2", rihtim: "#cfc6b6", orman: "#6fa357", cayir: "#b9dc8a", cicek: "#d8e49a", gol: "#6cc0e8", sazlik: "#9cc28a", bahce: "#c8d88a" };
    for (const a of ada.alanlar) if (alanRenk[a.tur]) s.push(`<polygon points="${str(a.noktalar)}" fill="${alanRenk[a.tur]}" stroke="${a.tur === "park" ? "#4d8a3a" : "none"}"/>`);
    for (const a of ada.alanlar) if (a.kum) s.push(`<circle cx="${px([a.kum.x, a.kum.z])[0]}" cy="${px([a.kum.x, a.kum.z])[1]}" r="${a.kum.r * olcek}" fill="#ecd9a6"/>`);
    for (const p of ada.parseller) if (p.noktalar.some((q) => icinde(q[0], q[1], 30))) s.push(`<polygon points="${str(p.noktalar)}" fill="none" stroke="#5a7a3a" stroke-width="0.6" stroke-dasharray="3,3"/>`);
    for (const y of ada.yollar) {
        if (!y.noktalar.some((q) => icinde(q[0], q[1], 60))) continue;
        const renk = y.sinif === "patika" ? "#d8b98a" : y.sinif === "cadde" || ada.ad === "Villamar" ? "#8f949a" : "#b9aa94";
        s.push(`<polyline points="${str(y.noktalar)}" fill="none" stroke="${renk}" stroke-width="${y.genislik * olcek}" stroke-linejoin="round" stroke-linecap="round"/>`);
    }
    for (const d of ada.donusler) if (icinde(d.x, d.z, 20)) s.push(`<circle cx="${px([d.x, d.z])[0]}" cy="${px([d.x, d.z])[1]}" r="${d.r * olcek}" fill="#8f949a"/>`);
    // satırlar
    const satirlar = [];
    for (const [g, rs] of Object.entries(gruplar)) for (const r of rs) if (icinde(r[1], r[3], 10)) satirlar.push({ g, r });
    const sira = ({ g, r }) => (g.endsWith("/Evler") || g.endsWith("/Yapilar") ? 1 : AGAC.test(r[0]) ? 3 : /Cit|Kapisi/.test(r[0]) ? 0 : 2);
    satirlar.sort((a, b) => sira(a) - sira(b));
    for (const { g, r } of satirlar) {
        const [m, x, , z, yaw, o = 1] = r, ek = r[7] || {};
        const k = katalog[m]?.taban || katalog[m]?.kutu || [-0.5, -0.5, 0.5, 0.5];
        if (g.endsWith("/Tarla") || (g.endsWith("/Bitki") && !(ek.sebep))) { const q = px([x, z]); s.push(`<circle cx="${q[0]}" cy="${q[1]}" r="${Math.max(1, 0.5 * olcek)}" fill="${g.endsWith("/Tarla") ? "#c9b25a" : "#6a9a4a"}" opacity="0.5"/>`); continue; }
        if (g.endsWith("/Evler") || g.endsWith("/Yapilar")) {
            const w = (k[2] - k[0]) * o, d = (k[3] - k[1]) * o, cx = x + 0, cz = z;
            s.push(`<polygon points="${str(kutuKoseleri(cx, cz, w, d, yaw))}" fill="${g.endsWith("/Evler") ? "#f6efe2" : "#f1d9c9"}" stroke="#b5532f" stroke-width="1.5"/>`);
            if (ek.no && olcek >= 2.5) s.push(`<text x="${px([x, z])[0]}" y="${+px([x, z])[1] + 4}" font-size="${Math.min(12, 2.2 * olcek)}" text-anchor="middle" fill="#7a2a10">${ek.no}</text>`);
            continue;
        }
        if (AGAC.test(m)) {
            const r2 = (Math.max(k[2] - k[0], k[3] - k[1]) / 2) * o, q = px([x, z]);
            const anah = Object.keys(AGAC_RENK).find((a) => m.startsWith(a));
            s.push(`<circle cx="${q[0]}" cy="${q[1]}" r="${Math.max(1.5, r2 * olcek)}" fill="${AGAC_RENK[anah] || (ek.sebep ? "#3f7f3a" : "#4f8a3c")}" fill-opacity="${ek.sebep ? 0.9 : 0.45}" stroke="#2c4a1f" stroke-width="0.6"/>`);
            continue;
        }
        const en = (k[2] - k[0]) * (ek.en || 1) * o, boy = (k[3] - k[1]) * o;
        const w = Math.max(en, ENAZ / olcek * 2), d = Math.max(boy, /Cit/.test(m) ? 0.35 : ENAZ / olcek * 2);
        // pivotu başında olan çit (KusCit01): kutunun ortası pivottan kayık
        const kx = ((k[0] + k[2]) / 2) * (ek.en || 1) * o, ky = ((k[1] + k[3]) / 2) * o;
        const rr = (yaw * Math.PI) / 180, cx = x + Math.cos(rr) * kx + Math.sin(rr) * ky, cz = z - Math.sin(rr) * kx + Math.cos(rr) * ky;
        s.push(`<polygon points="${str(kutuKoseleri(cx, cz, w, d, yaw))}" fill="${renkOf(m)}" stroke="#222" stroke-width="${/Cit/.test(m) ? 0 : 0.4}" opacity="${ek.sebep ? 1 : 0.55}"/>`);
    }
    s.push(`<text x="16" y="30" font-size="22" font-weight="bold" fill="#1d2b12">${baslik}</text>`);
    s.push("</svg>");
    return s.join("\n");
}

// ---------- Kartlar ----------

const kartlar = [];
fs.mkdirSync(path.join(CIKIS, "svg"), { recursive: true });
for (const adaAd of ADALAR) {
    const ada = yer.adalar.find((a) => a.ad === adaAd), gruplar = plan.adalar[adaAd];
    const bolgeler = [...new Set(ada.evler.map((e) => e.bolge))];
    const isler = [];
    for (const b of bolgeler) {
        const ev = ada.evler.filter((e) => e.bolge === b);
        const xs = ev.map((e) => e.x), zs = ev.map((e) => e.z);
        isler.push({ ad: b, tur: "Mahalle", sinir: { x0: Math.min(...xs) - 30, x1: Math.max(...xs) + 30, z0: Math.min(...zs) - 30, z1: Math.max(...zs) + 30 } });
    }
    for (const p of ada.alanlar.filter((a) => a.tur === "park")) {
        const xs = p.noktalar.map((q) => q[0]), zs = p.noktalar.map((q) => q[1]);
        isler.push({ ad: p.ad, tur: "Park", sinir: { x0: Math.min(...xs) - 15, x1: Math.max(...xs) + 15, z0: Math.min(...zs) - 15, z1: Math.max(...zs) + 15 } });
    }
    for (const is of isler) {
        const gen = Math.max(is.sinir.x1 - is.sinir.x0, is.sinir.z1 - is.sinir.z0);
        const olcek = Math.min(6, Math.max(1.6, 1400 / gen));
        const svg = ciz(ada, gruplar, is.sinir, olcek, `${is.ad} · ${adaAd === "Villamar" ? "Villamar" : "Featherby"}`);
        const dosya = `${adaAd.split(" ")[0]}_${is.ad.replace(/[^A-Za-z]/g, "")}.svg`;
        fs.writeFileSync(path.join(CIKIS, "svg", dosya), svg);
        let say = 0;
        for (const [g, rs] of Object.entries(gruplar)) if (g.startsWith(is.ad + "/")) say += rs.length;
        kartlar.push({ ada: adaAd, ...is, dosya, say });
    }
}

const html = `<!DOCTYPE html><html lang="tr"><head><meta charset="utf-8"><title>Bölge planları · Oturum 29</title>
<style>body{font-family:Segoe UI,sans-serif;background:#f4f1ea;margin:0;padding:24px;color:#222}h1{margin:0 0 6px}p{margin:4px 0 18px;max-width:900px}
.kart{background:#fff;border-radius:10px;padding:14px;margin:0 0 22px;box-shadow:0 1px 4px #0002}.kart h2{margin:0 0 8px;font-size:20px}
.kart img{max-width:100%;cursor:zoom-in;border:1px solid #ccc}.kart img.buyuk{max-width:none;cursor:zoom-out}.etiket{color:#666;font-size:14px}
.lejant span{display:inline-block;margin:0 12px 4px 0;font-size:13px}.lejant i{display:inline-block;width:12px;height:12px;margin-right:4px;vertical-align:-1px;border:1px solid #444}</style></head><body>
<h1>Bölge planları · Oturum 29</h1>
<p>South Villas kuralları iki ana adanın bütün mahallelerine ve parklarına uygulandı. Soluk çizilenler eski plandan kalan eşyadır (dükkân önü, meydan, tarla, doğa); koyu olanlar bu planla konuldu. Resme tıklayınca büyür.</p>
<div class="lejant">${[["Çit", "#8a5a2b"], ["Beyaz çit", "#ffffff"], ["Bahçe kapısı", "#e07b1f"], ["Posta kutusu", "#2b6fd6"], ["Lamba / fener", "#ffd21f"], ["Bank", "#7a4b25"], ["Tabela", "#d23c3c"], ["Oyun alanı", "#ff7a00"], ["Kemer / çardak", "#b98a5a"], ["Çeşme / havuz / kuş banyosu", "#45b7e6"], ["Saksı", "#c0603a"]].map(([a, r]) => `<span><i style="background:${r}"></i>${a}</span>`).join("")}</div>
${kartlar.map((k) => `<div class="kart"><h2>${k.ad} <span class="etiket">· ${k.tur} · ${k.ada} · ${k.say} parça</span></h2><img src="svg/${k.dosya}" onclick="this.classList.toggle('buyuk')"></div>`).join("\n")}
</body></html>`;
fs.writeFileSync(path.join(CIKIS, "BolgePlani.html"), html);
console.log(kartlar.length, "kart");
