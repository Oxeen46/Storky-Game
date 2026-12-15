// VillaPlani.mjs'in planını Yerlestirme.json'a işler (PlanCiz.mjs'ten sonra çalıştırılır).
// Bölgenin eski sokak, bahçe, çit ve bitki eşyası planla değişir; evler, görev noktaları, tarla ve korunun ağaçları kalır.
// Çalıştırma: node VillaPlaniUygula.mjs

import fs from "fs";
import path from "path";

// ---------- Girdi ----------

const kok = path.dirname(new URL(import.meta.url).pathname.replace(/^\/(\w:)/, "$1"));

// Park patikaları ve alanı yalnızca üretilmiş dosyaya eklenir: Yerlesim.json’a girse rastgele dizilim bütün adada kayar.
// VillaPark.json, YerlesimUret’in bu patikalar için yumuşattığı çizgilerdir.
const uretilenDosya = path.join(kok, "Yerlesim_Uretilen.json");
const uretilen = JSON.parse(fs.readFileSync(uretilenDosya, "utf8"));
const park = JSON.parse(fs.readFileSync(path.join(kok, "VillaPark.json"), "utf8"));
const uAda = uretilen.adalar.find((a) => a.ad === "Villamar");
const adlar = new Set([...park.yollar, ...park.alanlar].map((o) => o.ad));
uAda.yollar = [...uAda.yollar.filter((y) => !adlar.has(y.ad)), ...park.yollar];
uAda.alanlar = [...uAda.alanlar.filter((a) => !adlar.has(a.ad)), ...park.alanlar];
fs.writeFileSync(uretilenDosya, JSON.stringify(uretilen));
const V = await import("./VillaPlani.mjs");
const dosya = path.join(kok, "Yerlestirme.json");
const plan = JSON.parse(fs.readFileSync(dosya, "utf8"));
const gruplar = plan.adalar[V.ada.ad];
const B = V.BOLGE;

// ---------- Ayıklama kuralları ----------

const parselde = (x, z) => V.evParsel.some(({ parsel }) => icinde([x, z], parsel));
function icinde(p, poly) {
    let ic = false;
    for (let i = 0, j = poly.length - 1; i < poly.length; j = i++) {
        const [xi, zi] = poly[i], [xj, zj] = poly[j];
        if (zi > p[1] !== zj > p[1] && p[0] < ((xj - xi) * (p[1] - zi)) / (zj - zi) + xi) ic = !ic;
    }
    return ic;
}
const parkta = (x, z) => V.parkIci([x, z], -3) || !V.patikaUzak([x, z], 2.5);
const koruAgaci = new Set(V.ada.agaclar.map((t) => `${t.x.toFixed(1)},${t.z.toFixed(1)}`));
const timmyBahcesi = (r) => Math.hypot(r[1] - 2198, r[3] + 322) < 16;
const tasinan = new Set(["Swings", "Slide"]);   // South Road doğusundaki tek başına oyun yeri parka taşındı

const sayac = { kalan: {}, silinen: {} };
const say = (t, g) => (sayac[t][g] = (sayac[t][g] || 0) + 1);

for (const [g, satirlar] of Object.entries(gruplar)) {
    const bolge = g.split("/")[0], tur = g.split("/")[1];
    gruplar[g] = satirlar.filter((r) => {
        const [model, x, y, z] = r;
        let kal = true;
        if (bolge === B) {
            if (["Sokak", "Bitki", "Citler", "Park"].includes(tur)) kal = false;
            else if (tur === "Bahce") kal = timmyBahcesi(r);
            else if (tur === "Agaclar") kal = koruAgaci.has(`${x.toFixed(1)},${z.toFixed(1)}`) && !parselde(x, z) && y >= 3;
            else if (tur === "Kaya") kal = !parselde(x, z);
            else if (tur === "Yapilar") kal = !tasinan.has(r[7]?.ad);
        }
        if (kal && !["Evler", "Gorev", "Yapilar"].includes(tur) && parkta(x, z)) kal = false;   // park açıklığı ve patikalar
        say(kal ? "kalan" : "silinen", g);
        return kal;
    });
}

// ---------- Planın parçaları ----------

for (const p of V.parcalar) {
    const g = `${B}/${p.grup}`;
    (gruplar[g] ??= []).push([p.model, p.x, 0, p.z, p.yaw, 1, p.kural, { ...(p.ek || {}), sebep: p.sebep }]);
}
for (const g of Object.keys(gruplar)) if (!gruplar[g].length) delete gruplar[g];

fs.writeFileSync(dosya, JSON.stringify(plan).replace(/\],\[/g, "],\n["));
console.log("silinen", JSON.stringify(sayac.silinen));
console.log(B, Object.keys(gruplar).filter((g) => g.startsWith(B)).map((g) => `${g.split("/")[1]} ${gruplar[g].length}`).join(", "));
