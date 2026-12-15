// BolgePlani.mjs'in planını Yerlestirme.json'a işler (PlanCiz.mjs ve VillaPlaniUygula.mjs'ten sonra çalıştırılır).
// Yerleşim bölgelerinin ev çevresi, sokak eşyası ve parklar planla değişir; evler, görev noktaları, tarlalar,
// dükkân ve meydan eşyası kalır. Park patikaları ve oyun alanı kumu Yerlesim_Uretilen.json'a eklenir (arazi boyası için).
// Çalıştırma: node BolgePlaniUygula.mjs   (sonra Blender'da AraziUret: uret() + disaAktar(), patikalar ve kum için)

import fs from "fs";
import path from "path";
import { adaPlani, ADALAR, ELLE_PLANLI, yer } from "./BolgePlani.mjs";

const kok = path.dirname(new URL(import.meta.url).pathname.replace(/^\/(\w:)/, "$1"));
const dosya = path.join(kok, "Yerlestirme.json");
const plan = JSON.parse(fs.readFileSync(dosya, "utf8"));
const rapor = [];

for (const adaAd of ADALAR) {
    const gruplar = plan.adalar[adaAd];
    const { ada, parcalar, parklar, numaralar, kalsinMi } = adaPlani(adaAd, gruplar);
    const sayac = { silinen: {}, eklenen: {} };

    // ---------- Eski satırlar: önceki çalıştırmanın planı ve sebepsiz eşya ----------
    for (const [g, satirlar] of Object.entries(gruplar)) {
        const [bolge, tur] = g.split("/");
        gruplar[g] = satirlar.filter((r) => {
            const ek = r[7] || {};
            const kal = ek.sebep && !ELLE_PLANLI.has(bolge) ? false : kalsinMi(bolge, tur, r);
            if (!kal) sayac.silinen[tur] = (sayac.silinen[tur] || 0) + 1;
            return kal;
        });
    }

    // ---------- Planın parçaları ----------
    for (const p of parcalar) {
        const g = `${p.bolge}/${p.grup}`;
        (gruplar[g] ??= []).push([p.model, p.x, 0, p.z, p.yaw, p.olcek, p.kural, p.ek]);
        sayac.eklenen[p.grup] = (sayac.eklenen[p.grup] || 0) + 1;
    }

    // ---------- Ev numaraları: Evler satırına no ve kapı ----------
    let numarali = 0;
    for (const [g, satirlar] of Object.entries(gruplar)) {
        if (!g.endsWith("/Evler")) continue;
        for (const r of satirlar) {
            const e = ada.evler.find((v) => Math.abs(v.x - r[1]) < 0.6 && Math.abs(v.z - r[3]) < 0.6 && v.model === r[0]);
            if (!e || !numaralar.has(e)) continue;
            r[7] = { ...(r[7] || {}), no: numaralar.get(e), kapi: [e.kapiX, e.kapiZ] };
            numarali++;
        }
    }
    for (const g of Object.keys(gruplar)) if (!gruplar[g].length) delete gruplar[g];

    // ---------- Park patikaları ve kum: Yerlesim_Uretilen.json ----------
    const uAda = yer.adalar.find((a) => a.ad === adaAd);
    const parkAdlari = new Set(parklar.map((p) => p.ad));
    uAda.yollar = [...uAda.yollar.filter((y) => !(y.parkYolu && [...parkAdlari].some((a) => y.ad.startsWith(a)))), ...parklar.flatMap((p) => p.patikalar)];
    uAda.alanlar = uAda.alanlar.map((a) => parklar.find((p) => p.ad === a.ad)?.alan || a);

    rapor.push(`${adaAd}: silinen ${JSON.stringify(sayac.silinen)}; eklenen ${JSON.stringify(sayac.eklenen)}; ${numarali} ev numarası; ${parklar.length} park`);
    for (const p of parklar) rapor.push(`  ${p.ad}: ${p.girisler.length} giriş, halka ${p.halka.length} nokta, içe ${p.iceri.toFixed(1)} m, ${p.alan.kum ? "kum var" : "kum yok"}`);
}

fs.writeFileSync(dosya, JSON.stringify(plan).replace(/\],\[/g, "],\n["));
fs.writeFileSync(path.join(kok, "Yerlesim_Uretilen.json"), JSON.stringify(yer));
console.log(rapor.join("\n"));
