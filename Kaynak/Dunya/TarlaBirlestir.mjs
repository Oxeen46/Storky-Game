// Storky · Tarla birleştirme (Oturum 37): tek tek dizilmiş buğday öbeklerini 9 x 6 m'lik bloklara, ayçiçeklerini dörtlü
// sıralara çevirir. Kapladığı yer aynı kalır; bloğa sığmayan kenar hücreleri küçük parçayla dolar. Yeniden çalıştırmak zararsızdır.
// Çalıştırma: node TarlaBirlestir.mjs   (Yerlestirme.json'u yerinde günceller; DekorUret'ten sonra çalışır)
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const DR = Math.PI / 180, yuv = x => Math.round(x * 100) / 100;

/** Noktaları (u, v) kafesine oturtur ve bağlı parçalara ayırır. */
function kafes(rows, yaw, du, dv) {
  const u = [Math.cos(yaw * DR), -Math.sin(yaw * DR)], v = [-u[1], u[0]], kalan = new Set(rows.keys()), parcalar = [];
  const yer = rows.map(r => [r[1] * u[0] + r[3] * u[1], r[1] * v[0] + r[3] * v[1]]);
  while (kalan.size) {
    const ilk = kalan.values().next().value, sira = [ilk], h = new Map([["0,0", ilk]]), kon = new Map([[ilk, [0, 0]]]); kalan.delete(ilk);
    while (sira.length) {
      const a = sira.pop(), [i, j] = kon.get(a);
      for (const b of kalan) {
        const x = (yer[b][0] - yer[a][0]) / du, y = (yer[b][1] - yer[a][1]) / dv, p = Math.round(x), q = Math.round(y);
        if (Math.abs(p) + Math.abs(q) !== 1 || Math.abs(x - p) > 0.3 || Math.abs(y - q) > 0.2 || h.has(`${i + p},${j + q}`)) continue;
        h.set(`${i + p},${j + q}`, b); kon.set(b, [i + p, j + q]); kalan.delete(b); sira.push(b);
      }
    }
    parcalar.push(h);
  }
  return parcalar;
}

/** Kafesteki dolu hücreleri en x boy'luk bloklarla kaplar; en az artık bırakan kaydırmayı seçer. */
function doseme(h, en, boy) {
  const K = [...h.keys()].map(k => k.split(",").map(Number)), i0 = Math.min(...K.map(k => k[0])), i1 = Math.max(...K.map(k => k[0])), j0 = Math.min(...K.map(k => k[1])), j1 = Math.max(...K.map(k => k[1]));
  let enIyi = null;
  for (let kay = 0; kay < boy; kay++) {
    const dolu = new Set(), blok = [];
    for (let j = j0 - kay; j <= j1; j += boy) for (let i = i0; i <= i1; i++) {
      const hc = []; for (let a = 0; a < en; a++) for (let b = 0; b < boy; b++) hc.push(`${i + a},${j + b}`);
      if (hc.every(k => h.has(k) && !dolu.has(k))) { hc.forEach(k => dolu.add(k)); blok.push(hc.map(k => h.get(k))); }
    }
    if (!enIyi || blok.length > enIyi.blok.length) enIyi = { blok, artik: [...h].filter(([k]) => !dolu.has(k)).map(([, x]) => x) };
  }
  return enIyi;
}

const orta = (rows, L) => [1, 2, 3].map(e => L.reduce((s, i) => s + rows[i][e], 0) / L.length);

/** Dağınık (rastgele yönlü) ayçiçeklerinin sıra yönünü bulur: 1,7 x 3 m kafese en iyi oturan açı. */
function siraYonu(rows, du, dv) {
  const O = rows.slice(0, 500); let en = [-1, 0];
  for (let a = 0; a < 180; a += 0.5) {
    const c = Math.cos(a * DR), s = Math.sin(a * DR); let t = [0, 0, 0, 0];
    for (const r of O) { const x = (r[1] * c - r[3] * s) / du * 2 * Math.PI, y = (r[1] * s + r[3] * c) / dv * 2 * Math.PI; t[0] += Math.cos(x); t[1] += Math.sin(x); t[2] += Math.cos(y); t[3] += Math.sin(y); }
    const p = Math.hypot(t[0], t[1]) + Math.hypot(t[2], t[3]); if (p > en[0]) en = [p, a];
  }
  return en[1];
}

export function tarlaBirlestir(adalar) {
  const say = {}, ekle = (m, n = 1) => { say[m] = (say[m] || 0) + n; };
  for (const gruplar of Object.values(adalar)) for (const [ad, rows] of Object.entries(gruplar)) {
    const bug = rows.filter(r => /^Bugday0/.test(r[0])), ay = rows.filter(r => r[0] === "Aycicegi01"); if (!bug.length && !ay.length) continue;
    const yeni = [];
    const yonler = new Map(); for (const r of bug) { const y = Math.round((r[4] % 180) * 10) / 10; (yonler.get(y) || yonler.set(y, []).get(y)).push(r); }
    for (const [yaw, L] of yonler) for (const h of kafes(L, yaw, 2.25, 3)) {
      const { blok, artik } = doseme(h, 4, 2);
      blok.forEach((b, k) => { const [x, y, z] = orta(L, b), m = k % 2 ? "TarlaBugday02" : "TarlaBugday01"; yeni.push([m, yuv(x), yuv(y), yuv(z), yaw + (k % 3 === 0 ? 180 : 0), 1, "yatik"]); ekle(m); });
      for (const i of artik) { const r = L[i]; yeni.push(["TarlaBugday03", r[1], r[2], r[3], r[4], 1, "yatik"]); ekle("TarlaBugday03"); }
    }
    if (ay.length) {
      const yaw = siraYonu(ay, 1.7, 3);
      for (const h of kafes(ay, yaw, 1.7, 3)) {
        const { blok, artik } = doseme(h, 4, 1);
        for (const b of blok) { const [x, y, z] = orta(ay, b); yeni.push(["TarlaAycicegi01", yuv(x), yuv(y), yuv(z), yaw, 1, "egik"]); ekle("TarlaAycicegi01"); }
        for (const i of artik) { const r = ay[i]; yeni.push(["TarlaAycicegi02", r[1], r[2], r[3], yaw, 1, "zemin"]); ekle("TarlaAycicegi02"); }
      }
    }
    gruplar[ad] = [...rows.filter(r => !/^Bugday0/.test(r[0]) && r[0] !== "Aycicegi01"), ...yeni];
  }
  return say;
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const dosya = path.join(path.dirname(fileURLToPath(import.meta.url)), "Yerlestirme.json"), plan = JSON.parse(fs.readFileSync(dosya, "utf8"));
  console.log(tarlaBirlestir(plan.adalar));
  if (!process.argv.includes("--deneme")) fs.writeFileSync(dosya, JSON.stringify(plan).replace(/\],\[/g, "],\n["));
}
