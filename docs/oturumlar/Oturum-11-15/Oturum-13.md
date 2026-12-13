# Oturum 13 · Bağlam tasarrufu, usta alt ajanı, nehirler ve büyük keşif adaları

## Yapılanlar

- Antigravity şartları incelendi: 1 Aralık 2026'da değişen 6. madde, değiştirilmemiş `agy`'yi başka bir ajandan çağırmaya izin veriyor; ihlalde yalnızca Antigravity erişimi askıya alınıyor. SSS hâlâ "tüketici planında desteklenmiyor" diyor; yasak şimdilik duruyor.
- Bağlam ve limit incelendi: başlangıç yükünün çoğu uygulamanın kendi araçlarından geliyor, repodan değil. Oturum içinde en hızlı büyüyen şey ekran görüntüleri ve uzun araç çıktıları.
- `usta` alt ajanı (Sonnet) kuruldu: tarifli rutin Unity ve Blender işleri. CLAUDE.md, KARARLAR "Ajanlar", README güncellendi. Ekran görüntüleri küçük alınır.
- İlk gerçek işinde `usta` Unity'de FBX'leri içe aktarıp oyun kamerasından görüntü aldı; sorunsuz çalıştı.
- Keşif adaları 2 katına çıktı (yükseklikler aynı); kanyon ve lagün şekli yeni boya uyduruldu. Plan sayfası ve önizlemesi yenilendi.
- Nehirler yeniden yapıldı (`AraziUret.py`): kaynakta dar dere olarak başlar, genişler; ağızda genişleyip deniz yüzeyinin altına iner ve denize karışır; su şeridinin kenarları kıyıya gömülü, genişlik hafifçe dalgalanır; su seviyesi iki yakaya göre hesaplanır. Villamar nehri denize kadar uzatıldı.
- Önce/sonra görüntüleri: `Others/Storky-Others/Konseptler/NehirDuzeltme/`.

## Kararlar

- Rutin Unity ve Blender işleri `usta`ya (Sonnet) verilir; his, kahraman model, iskelet, animasyon ve görsel kalite kararı Opus'ta kalır.
- Keşif adaları ~200–600 m (önceki boyun 2 katı).
- Sıkıştırma eşiği 500 B kalır; sabit yüklere (Unity eklentisi vb.) dokunulmaz.

## Test bekleyenler

- Nehirler ve büyük keşif adaları oyunda uçarak görülecek.
- `kasif` ilk gerçek işte denenecek.

## Sonraki adım

- Uçuş çekirdeği (ölçek denemesi içinde), yer tutucu leylekle.
