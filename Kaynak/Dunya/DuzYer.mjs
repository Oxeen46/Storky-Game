// Düz yer (Oturum 44, hata notu 32): ayaklı eşya eğimde bir ucu havada durmaz.
// Zincirin son adımıdır, tek başına yeniden çalıştırılabilir. Kafe masası, bank ve oyun aleti yakındaki düz yere kayar;
// yer yoksa az eğimde zemine yatar, çok eğimde kalkar. Kulübe, kuyu, araba gibi ağır eşyayı DunyaDizici alçak köşesine gömer.
// Çalıştırma: node DuzYer.mjs   (KesifAdalari.mjs'ten sonra)

import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { katalog } from "./evBilgi.mjs";
import { yukseklikOku, yerel, uzak } from "./Koyucu.mjs";

const kok = path.dirname(fileURLToPath(import.meta.url)), oku = (ad) => JSON.parse(fs.readFileSync(path.join(kok, ad), "utf8"));
const plan = oku("Yerlestirme.json"), yer = oku("Yerlesim_Uretilen.json"), rapor = [];

// ---------- Ölçü ----------
const AYAKLI = /^(KafeMasasi|Bank0|KusBank|TasBank|Salincak|Kaydirak|PiknikSepeti|Hamak|KumKalesi|BalikKasasi|DondurmaArabasi|Fici)/;
const YATAN = /^(ElArabasi|CicekKasasi)/;   // yerinde kalır, zeminin eğimine uyar
const ESIK = 0.18, DUZ = 0.1, UZAK = 18;   // tabanın iki ucu arasındaki fark (m), aranan düzlük, en çok kayma
const YATIS = 0.13;   // düz yer yoksa en düz yerde kalabilecek eğim (yaklaşık 7°); fazlasında eşya kalkar

const kutu = (r, p = [r[1], r[3]], pay = 0) => { const k = katalog[r[0]]?.kutu || [-0.4, -0.4, 0.4, 0.4], o = r[5], en = r[7]?.en || 1; return [[k[0] - pay, k[1] - pay], [k[2] + pay, k[1] - pay], [k[2] + pay, k[3] + pay], [k[0] - pay, k[3] + pay]].map(([a, b]) => yerel(p, r[4], a * o * en, b * o)); };
const parca = (p, a, b) => { const dx = b[0] - a[0], dz = b[1] - a[1], L = dx * dx + dz * dz, t = L ? Math.max(0, Math.min(1, ((p[0] - a[0]) * dx + (p[1] - a[1]) * dz) / L)) : 0; return Math.hypot(p[0] - a[0] - dx * t, p[1] - a[1] - dz * t); };
const cizgi = (p, N) => { let m = 1e9; for (let i = 0; i < N.length - 1; i++) m = Math.min(m, parca(p, N[i], N[i + 1])); return m; };
const icinde = (p, P) => { let r = false; for (let i = 0, j = P.length - 1; i < P.length; j = i++) if (P[i][1] > p[1] !== P[j][1] > p[1] && p[0] < ((P[j][0] - P[i][0]) * (p[1] - P[i][1])) / (P[j][1] - P[i][1]) + P[i][0]) r = !r; return r; };
const ayrik = (A, B) => { for (const P of [A, B]) for (let i = 0; i < 4; i++) { const a = P[i], b = P[(i + 1) % 4], n = [b[1] - a[1], a[0] - b[0]], t = (Q) => Q.map((q) => q[0] * n[0] + q[1] * n[1]), u = t(A), v = t(B); if (Math.max(...u) < Math.min(...v) || Math.max(...v) < Math.min(...u)) return true; } return false; };

// ---------- Adalar ----------
for (const [ada, gruplar] of Object.entries(plan.adalar)) {
    let H; try { H = yukseklikOku(ada); } catch { continue; }
    const Y = yer.adalar.find((q) => q.ad === ada) || {}, yollar = (Y.yollar || []).filter((w) => w.noktalar?.length > 1), alanlar = (Y.alanlar || []).filter((a) => a.noktalar?.length > 2), hepsi = Object.values(gruplar).flat();
    const fark = (r, p) => { const y = kutu(r, p).map((q) => H.y(...q)); return Math.max(...y) - Math.min(...y); }, say = { kayan: 0, yatan: 0, kalkan: 0 };
    for (const [g, rs] of Object.entries(gruplar)) for (const r of [...rs]) {
        if (r[6] === "zemin" && YATAN.test(r[0]) && fark(r) > ESIK) { r[6] = "yatik"; say.yatan++; continue; }
        if (!AYAKLI.test(r[0]) || !(r[6] === "zemin" || (r[6] === "yatik" && /^DondurmaArabasi/.test(r[0]))) || fark(r) <= ESIK) continue;
        const m = [r[1], r[3]], yakin = hepsi.filter((e) => e !== r && uzak([e[1], e[3]], m) < UZAK + 14 && e[6] !== "ustunde" && !/^(CicekObek|Kamis|KucukTas|Cakil)/.test(e[0])).map((e) => ({ e, agac: /Agaclar$/.test(g) || (katalog[e[0]]?.y?.[1] || 0) > 4 && !/Ev|Kule|Bina/.test(e[0]), k: kutu(e) }));
        const yolY = yollar.filter((w) => cizgi(m, w.noktalar) < UZAK + 12), ev = alanlar.filter((a) => icinde(m, a.noktalar));
        // En yakın düz yer; 11 m içinde yoksa çevredeki en düz yer
        let en = null, enF = 1e9;
        for (let R = 0.5; R <= UZAK && !(en && (enF <= DUZ || R > 11 && enF <= ESIK)); R += 0.5) for (let i = 0; i < Math.max(8, R * 6); i++) {
            const t = (i / Math.max(8, R * 6)) * 6.2832, p = [m[0] + Math.cos(t) * R, m[1] + Math.sin(t) * R], f = fark(r, p); if (H.y(...p) < 1 || f >= enF) continue;
            if (ev.some((a) => !icinde(p, a.noktalar)) || yolY.some((w) => cizgi(p, w.noktalar) < w.genislik / 2 + (w.kaldirim || 0) + 0.9)) continue;
            const k = kutu(r, p, 0.45); if (yakin.some((q) => (q.agac ? uzak([q.e[1], q.e[3]], p) < 2 : !ayrik(k, q.k)))) continue;
            en = p; enF = f; if (f <= DUZ) break;
        }
        const K = kutu(r, en || undefined), k0 = H.y(...K[0]), egim = Math.hypot((H.y(...K[1]) - k0) / uzak(K[0], K[1]), (H.y(...K[3]) - k0) / uzak(K[0], K[3])), yatar = enF > ESIK && egim <= YATIS;
        if (enF > ESIK && !yatar) en = null;
        if (en) { r[1] = +en[0].toFixed(2); r[3] = +en[1].toFixed(2); r[2] = +H.y(...en).toFixed(2); r[6] = "zemin"; say.kayan++; if (yatar) { r[6] = "yatik"; say.yatan++; } }
        else { gruplar[g].splice(gruplar[g].indexOf(r), 1); hepsi.splice(hepsi.indexOf(r), 1); say.kalkan++; rapor.push(`  ${ada} ${r[0]} ${r[1]},${r[3]} kalktı: ${fark(r).toFixed(2)} m eğimde, yakında düz yer yok`); }
    }
    if (say.kayan + say.yatan + say.kalkan) rapor.push(`${ada}: ${say.kayan} eşya düz yere kaydı, ${say.yatan} zemine yattı, ${say.kalkan} kalktı`);
}
fs.writeFileSync(path.join(kok, "Yerlestirme.json"), JSON.stringify(plan).replace(/\],\[/g, "],\n["));
console.log(rapor.join("\n") || "Eğimde ayaklı eşya yok");
