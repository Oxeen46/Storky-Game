---
name: gorsel-istek
description: Storky için konsept, referans, karakter sayfası, ikon, harita gibi bir görsel gerektiğinde ya da Safa'nın görseller, model önizlemeleri veya animasyon videoları arasından seçim yapması gerektiğinde kullan.
---

# Görsel isteği ve seçim

Görseli sen değiştirilmemiş `agy` (Antigravity CLI) ile arka planda üretirsin (KARARLAR "Antigravity ve Gemini", "Görsel üretimi"). `agy`'yi yalnızca ana ajan çalıştırır; alt ajanlara verme. Antigravity'nin giriş bilgilerini okuma, kopyalama veya başka yazılımda kullanma; `agy`'yi değiştirme. Gemini CLI'ı asla çalıştırma. Görsel için fal kullanma.

## 1. İstek dosyası
1. Görsel dilini oku: [MODEL_STANDARDI](../../../docs/MODEL_STANDARDI.md) bölüm 2; KARARLAR'da görsel yön, ada renk kimliği, karakter görünüşü. Karakterse [HIKAYE](../../../docs/HIKAYE.md) bölüm 4.
2. Çıktı klasörü: bir varlığın görseliyse `Others/Storky-Others/Varliklar/<VarlikAdi>/`; dünya, harita, arayüz gibi genel görsellerse `Others/Storky-Others/Konseptler/`. Klasör yoksa oluştur.
3. [IstekSablonu.md](IstekSablonu.md)'nu doldurup `Others/Storky-Others/Istekler/<YYYY-AA-GG>_<Konu>.md` olarak kaydet. Prompt İngilizce, açıklamalar Türkçe. Referans görselleri Others içindeki yollarıyla yaz. Varsayılan sayı: konseptte 1 görsel.

## 2. Üretim (`agy`)
1. `agy`'yi `Others/Storky-Others` klasöründe, arka planda çalıştır ve istek dosyasını ver: "`Istekler/<dosya>.md` dosyasındaki işi yap." Tam komut ve bayraklar aşağıdaki "Komut" notunda.
2. Bitince çıktı dosyasının var olduğunu ve adının istek dosyasına uyduğunu kontrol et; değilse düzelt.
3. Görsele küçük boyutta bak. Model için yeterliyse (silüet, oran, parçalar, stil, düz arka plan, yazı yok) Safa'ya sun. Yetersizse promptu düzeltip yeni bir görsel üret (`_02`, `_03`...). Aynı varlıkta üç denemede olmazsa Safa'ya sor.
4. Konsepti Safa seçer ve onaylar. Tek görselse dosyanın `file:///` bağlantısını ver, birden çoksa seçim sayfasını kullan (bölüm 4). Hangisini önerdiğini kısaca söyle. Onaylanan dosyanın adına `_SECILDI` ekle; onaydan önce modele geçme.

### Komut
```bash
cd /c/Users/SafaMaras/Documents/Others/Storky-Others
agy -p "Istekler/<dosya>.md dosyasındaki işi yap." --model gemini-helium-medium --mode accept-edits
```

- `agy` bazen "üretim başlatıldı" deyip erken döner; o zaman aynı klasörde `agy -c -p "Görsel tamamlanınca tam yolunu yaz." --model gemini-helium-medium` ile sür.
- `agy` görseli istenen klasöre kaydedemez; `.jpg` olarak `C:\Users\SafaMaras\.gemini\antigravity-cli\brain\<konusma-id>\` içine yazar ve yolunu verir. Dosyayı sen PNG'ye çevirip istek dosyasındaki adla kaydet (PowerShell `System.Drawing`: `Image.FromFile(...).Save(yol, ImageFormat.Png)`).
- Komutu `timeout 600` ve 10 dakikalık araç süresiyle çalıştır.
- Görseli `agy`'nin yerleşik görsel alt ajanı üretir; görsel modeli seçilemez. Görselin kendi kotası olabilir: bir oturumda ~14 görselde 429 verdi, o sırada Gemini havuzu %96 görünüyordu. Oturumdaki ilk kullanımdan önce ve toplu üretimden sonra `agy usage` ile bak; bildirim kuralı CLAUDE.md "Antigravity"de.

## 3. Kota dolarsa (Meshy yedeği, Oturum 24)
`agy` kota hatası verirse aynı İngilizce promptla Meshy'de üret:
1. `meshy_text_to_image`, `ai_model: "nano-banana"` (3 kredi). Karakterde `pose_mode: "t-pose"` (insan) ya da prompta "wings spread" (kuş); arka plan düz.
2. Görseli indirip istek dosyasındaki adla varlık klasörüne PNG olarak kaydet; aynı değerlendirme ve `_SECILDI` kuralı geçerli.
3. Modele geçerken `meshy_image_to_3d`'ye `file_path` ya da doğrudan `input_task_id` verilebilir.
4. Harcama sınırı (KARARLAR "Harcama") geçerli. Kaçıncı görselde kotanın dolduğunu ve Meshy'de kaç görsel üretildiğini oturum notuna yaz.
Gemini uygulamasında elle üretim artık yalnızca Safa isterse yapılır.

## 4. Seçim sayfası (Safa'nın seçmesi gerektiğinde)
Model önizlemeleri, animasyon videoları ya da Safa'nın kendisinin seçmek istediği görseller için:
1. Seçim sunucusunu başlat: tarayıcı aracında `preview_start` ile `secim` (`.claude/launch.json`).
2. Safa'ya sayfanın bağlantısını ver, kendi tarayıcısında açar: `http://localhost:8765/?klasor=<Others/Storky-Others'a göre klasör yolu>`. Uygulama içi paneli Safa görmüyor.
3. Safa'ya söyle: "Beğendiğine tıkla, istersen not yaz, Seçimi kaydet'e bas, sonra bana 'seçtim' de."
4. Safa "seçtim" deyince klasördeki `_Secim.json`'u oku (`secilenler`, `notlar`, `genelNot`). Seçilen dosyanın adına `_SECILDI` ekle, `_Secim.json`'u sil, sunucuyu durdur.

Sayfa `.png`, `.jpg`, `.mp4` ve `.webm` dosyalarını gösterir.

## 5. Notlar
- Tutarlı karakter sayfası gerektiğinde (aynı karakter, farklı açılar) önce tek görünüşü üret ve seç, sonra onu referans vererek diğer açıları iste.
