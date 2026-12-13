// Plan sayfası için model katmanı: Yerlestirme.json'daki her eşyayı gerçek taban ölçüsü ve yönüyle çizer, bölge bölge sayar.

import { katalog } from "./evBilgi.mjs";

// [başlık, renk]; nokta: bitki gibi küçük ve çok sayıdaki eşya nokta olarak çizilir
export const KATEGORI = {
  Evler: ["Evler", "#8a5a9a"], Yapilar: ["Yapı ve yapı ekleri", "#7a5c40"], Agaclar: ["Ağaçlar", "#2c6e3c"], Sokak: ["Sokak eşyası", "#2456a6"], Esya: ["Liman ve iş eşyası", "#b0561f"], Gorev: ["Görev eşyası", "#d0238c"],
  Isaret: ["Adacık işareti", "#d0238c"], M9: ["Avcı tekneleri", "#c0392b"], Tekneler: ["Tekneler", "#e8eef2"], Kiyi: ["Kıyı ve plaj", "#00807a"], Harabe: ["Harabe", "#6d655c"],
  Bahce: ["Bahçe ve avlu", "#c2477a"], Citler: ["Çit ve duvar", "#54483a"],
  Kaya: ["Kaya ve taş", "#77736c"], Tarla: ["Ekin", "#a8842a", 1], Bitki: ["Çalı, çimen, çiçek", "#4b8a36", 1], Doga: ["Doğa", "#3d7a2c"]
};
const sira = Object.keys(KATEGORI);
export const CIZILMEZ = ["Evler", "Agaclar"]; // ada çiziminde zaten var

// ada -> [{ bolge, kat, satirlar }]
const ayir = gruplar => Object.entries(gruplar).map(([g, l]) => { const i = g.lastIndexOf("/"); return { bolge: g.slice(0, i), kat: g.slice(i + 1), satirlar: l }; });

export function modelKatmani(gruplar, id) {
  const yol = {}, nokta = {};
  for (const { kat, satirlar } of ayir(gruplar)) {
    const k = KATEGORI[kat]; if (!k) throw new Error("Kategori tanımsız: " + kat);
    if (CIZILMEZ.includes(kat) && id !== "Deniz") continue;
    for (const [m, x, , z, yaw, olc, , ek] of satirlar) {
      if (k[2]) { nokta[kat] = (nokta[kat] || "") + `M${x.toFixed(1)},${(-z).toFixed(1)}h0`; continue; }
      const t = katalog[m].taban, a = (yaw * Math.PI) / 180, c = Math.cos(a), s = Math.sin(a), en = olc * (ek?.en || 1);
      // model +X sağ, +Y (Unity +Z) ön; yaw saat yönünde
      const kose = [[t[0], t[1]], [t[2], t[1]], [t[2], t[3]], [t[0], t[3]]].map(([u, v]) => [x + u * en * c + v * olc * s, -(z - u * en * s + v * olc * c)]);
      yol[kat] = (yol[kat] || "") + "M" + kose.map(p => p.map(q => q.toFixed(1)).join(",")).join("L") + "z";
    }
  }
  return `<g id="model${id}">` + sira.map(k => (nokta[k] ? `<path d="${nokta[k]}" stroke="${KATEGORI[k][1]}" stroke-width="0.9" stroke-linecap="round" fill="none" opacity="0.75"/>` : "") +
    (yol[k] ? `<path d="${yol[k]}" fill="${k === "Yapilar" ? "none" : KATEGORI[k][1]}" stroke="${KATEGORI[k][1]}" stroke-width="0.25" stroke-linejoin="round"/>` : "")).join("") + `</g>`;
}

// bölgenin açılır model listesi: "Sokak eşyası: Bank01 ×5 · ..."
export function modelListesi(gruplar, suz) {
  const top = {}; let n = 0;
  for (const { bolge, kat, satirlar } of ayir(gruplar)) if (suz(bolge)) for (const s of satirlar) { const g = (top[kat] ||= {}); g[s[0]] = (g[s[0]] || 0) + 1; n++; }
  if (!n) return "";
  const satir = sira.filter(k => top[k]).map(k => `<li><b style="color:${KATEGORI[k][1]}">${KATEGORI[k][0]}:</b> ${Object.entries(top[k]).sort((a, b) => b[1] - a[1]).map(([m, v]) => `${m} ×${v}`).join(" · ")}</li>`).join("");
  return `<details><summary>Yerleştirilen modeller: ${n}</summary><ul>${satir}</ul></details>`;
}

// docs/DunyaPlani/ModelSayim.md: model başına ada ada sayı ve üçgen yükü
export function modelSayimi(adalar) {
  const t = {}; for (const [ad, g] of adalar) for (const l of Object.values(g)) for (const s of l) { const m = (t[s[0]] ||= { n: 0 }); m.n++; m[ad] = (m[ad] || 0) + 1; }
  const sat = Object.entries(t).map(([m, v]) => [m, v, v.n * katalog[m].ucgen]).sort((a, b) => b[2] - a[2]), adlar = adalar.map(a => a[0]);
  return `# Model sayımı\n\nPlanCiz.mjs üretir; elle düzenlenmez. Toplam ${sat.reduce((s, q) => s + q[1].n, 0)} parça, ${sat.length} model. Sıra: dünyadaki toplam üçgen yükü (LOD önceliği).\n\n| Model | Adet | Üçgen | Toplam (bin) | ${adlar.join(" | ")} |\n|${" --- |".repeat(4 + adlar.length)}\n` +
    sat.map(([m, v, u]) => `| ${m} | ${v.n} | ${katalog[m].ucgen} | ${(u / 1000).toFixed(0)} | ${adlar.map(a => v[a] || "").join(" | ")} |`).join("\n") + "\n";
}
