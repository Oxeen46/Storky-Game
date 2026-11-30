---
name: gorsel-istek
description: Storky için konsept, referans, karakter sayfası, ikon, harita gibi bir görsel gerektiğinde ya da Safa'nın görseller, model önizlemeleri veya animasyon videoları arasından seçim yapması gerektiğinde kullan.
---

# Görsel isteği ve seçim

Görseli Safa üretir; sen istek dosyasını yazarsın ve seçimi okursun. Antigravity'yi ve Gemini CLI'ı asla sen çalıştırma (Google'ın kuralları başka bir ajanın `agy` çalıştırmasını desteklemiyor; Safa'nın hesabını riske atar). Görsel için fal kullanma.

## 1. İstek dosyası
1. Görsel dilini oku: [MODEL_STANDARDI](../../../docs/MODEL_STANDARDI.md) bölüm 2; KARARLAR'da görsel yön, ada renk kimliği, karakter görünüşü. Karakterse [HIKAYE](../../../docs/HIKAYE.md) bölüm 4.
2. Çıktı klasörü: bir varlığın görseliyse `Others/Storky-Others/Varliklar/<VarlikAdi>/`; dünya, harita, arayüz gibi genel görsellerse `Others/Storky-Others/Konseptler/`. Klasör yoksa oluştur.
3. [IstekSablonu.md](IstekSablonu.md)'nu doldurup `Others/Storky-Others/Istekler/<YYYY-AA-GG>_<Konu>.md` olarak kaydet. Prompt İngilizce, açıklamalar Türkçe. Referans görselleri Others içindeki yollarıyla yaz. Varsayılan sayı: 4 görsel.
4. Safa'ya iki satırla söyle: hangi dosya ve "Antigravity'yi Others/Storky-Others klasöründe açıp şunu yaz: `Istekler/<dosya>.md dosyasındaki işi yap.` Kota dolarsa dosyadaki Gemini uygulaması adımlarını izle."

## 2. Seçim sayfası
Safa "hazır" deyince:
1. Klasördeki yeni dosyaları kontrol et; adları istek dosyasına uymuyorsa düzelt.
2. Seçim sunucusunu başlat: tarayıcı aracında `preview_start` ile `secim` (`.claude/launch.json`).
3. Sayfayı aç: `http://localhost:8765/?klasor=<Others/Storky-Others'a göre klasör yolu>`.
4. Safa'ya söyle: "Beğendiğine tıkla, istersen not yaz, Seçimi kaydet'e bas, sonra bana 'seçtim' de."
5. Safa "seçtim" deyince klasördeki `_Secim.json`'u oku (`secilenler`, `notlar`, `genelNot`). Seçilen dosyanın adına `_SECILDI` ekle, `_Secim.json`'u sil, sunucuyu durdur.

Aynı sayfa model önizlemeleri ve animasyon videoları (`.mp4`, `.webm`) için de kullanılır.

## 3. Notlar
- Görsel kotasının ne kadar sürdüğü belgelenmiyor; Safa sınıra takılırsa kaçıncı görselde olduğunu DURUM'daki notlara yaz.
- Tutarlı karakter sayfası gerektiğinde (aynı karakter, farklı açılar) istek dosyasında Gemini uygulamasını birinci yol olarak yaz; sohbetle düzeltmek orada daha kolay.
