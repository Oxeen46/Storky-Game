// Storky seçim sayfası için küçük yerel sunucu.
// Others/Storky-Others klasörünü yalnızca bu bilgisayardan (127.0.0.1) okunur kılar ve
// Safa'nın seçimini ilgili klasöre _Secim.json olarak yazar.
// Çalıştırma: node .claude/skills/gorsel-istek/SecimSunucu.mjs  (repo kökünden)

import http from "node:http";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

// Ayarlar
const BURASI = path.dirname(fileURLToPath(import.meta.url));
const REPO_KOKU = path.resolve(BURASI, "..", "..", "..");
const OTHERS_KOKU = path.resolve(process.env.STORKY_OTHERS || path.join(REPO_KOKU, "..", "..", "Others", "Storky-Others"));
const PORT = Number(process.env.PORT || 8765);
const SAYFA = path.join(BURASI, "Secim.html");
const SECIM_DOSYASI = "_Secim.json";
const MEDYA = { ".png": "image/png", ".jpg": "image/jpeg", ".jpeg": "image/jpeg", ".webp": "image/webp", ".mp4": "video/mp4", ".webm": "video/webm" };

// Yol güvenliği: Others/Storky-Others dışına çıkılamaz
function guvenliYol(goreli) {
  const tam = path.resolve(OTHERS_KOKU, goreli || ".");
  if (tam !== OTHERS_KOKU && !tam.startsWith(OTHERS_KOKU + path.sep)) return null;
  return tam;
}

function gonder(res, kod, govde, tur = "application/json; charset=utf-8") {
  res.writeHead(kod, { "Content-Type": tur, "Cache-Control": "no-store" });
  res.end(govde);
}

// İstekler
const sunucu = http.createServer((req, res) => {
  const url = new URL(req.url, `http://127.0.0.1:${PORT}`);

  if (req.method === "GET" && url.pathname === "/") {
    return gonder(res, 200, fs.readFileSync(SAYFA), "text/html; charset=utf-8");
  }

  if (req.method === "GET" && url.pathname === "/api/liste") {
    const klasor = guvenliYol(url.searchParams.get("klasor"));
    if (!klasor || !fs.existsSync(klasor) || !fs.statSync(klasor).isDirectory()) {
      return gonder(res, 404, JSON.stringify({ hata: "Klasör bulunamadı" }));
    }
    const dosyalar = fs.readdirSync(klasor)
      .filter((ad) => MEDYA[path.extname(ad).toLowerCase()])
      .sort();
    const secimYolu = path.join(klasor, SECIM_DOSYASI);
    const secim = fs.existsSync(secimYolu) ? JSON.parse(fs.readFileSync(secimYolu, "utf8")) : null;
    return gonder(res, 200, JSON.stringify({ dosyalar, secim }));
  }

  if (req.method === "GET" && url.pathname.startsWith("/dosya/")) {
    const dosya = guvenliYol(decodeURIComponent(url.pathname.slice("/dosya/".length)));
    const tur = dosya && MEDYA[path.extname(dosya).toLowerCase()];
    if (!tur || !fs.existsSync(dosya)) return gonder(res, 404, "Yok", "text/plain");
    return gonder(res, 200, fs.readFileSync(dosya), tur);
  }

  if (req.method === "POST" && url.pathname === "/api/secim") {
    const klasor = guvenliYol(url.searchParams.get("klasor"));
    if (!klasor || !fs.existsSync(klasor)) return gonder(res, 404, JSON.stringify({ hata: "Klasör bulunamadı" }));
    let govde = "";
    req.on("data", (parca) => { govde += parca; if (govde.length > 1e6) req.destroy(); });
    req.on("end", () => {
      try {
        const veri = JSON.parse(govde);
        const kayit = {
          tarih: new Date().toISOString(),
          secilenler: Array.isArray(veri.secilenler) ? veri.secilenler.map(String) : [],
          notlar: typeof veri.notlar === "object" && veri.notlar ? veri.notlar : {},
          genelNot: String(veri.genelNot || ""),
        };
        fs.writeFileSync(path.join(klasor, SECIM_DOSYASI), JSON.stringify(kayit, null, 2), "utf8");
        gonder(res, 200, JSON.stringify({ tamam: true }));
      } catch {
        gonder(res, 400, JSON.stringify({ hata: "Geçersiz veri" }));
      }
    });
    return;
  }

  gonder(res, 404, "Yok", "text/plain");
});

sunucu.listen(PORT, "127.0.0.1", () => {
  console.log(`Seçim sayfası: http://127.0.0.1:${PORT}/?klasor=<Others/Storky-Others içindeki klasör>`);
  console.log(`Others kökü: ${OTHERS_KOKU}`);
});
