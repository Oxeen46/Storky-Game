# Oturum 35 · Hata notları ve dünya düzeltme planı

## Yapılanlar

- **Hata notları listelendi:** Test eden arkadaşın 96 notu (`Others/Storky-Others/HataNotlari/Notlar.csv`, görüntüler `Goruntuler/`).
- **Dünya düzeltme planı:** Her notun nedeni ve önerisi; prop ayıklama listesi, meydan ve park ilkeleri, DURUM'daki dünya ve model işleri tek planda. Safa için `HataNotlari/DuzeltmePlani.html`, ajanlar için `DuzeltmePlani.md`, üretici `PlanKaynak/`. Sıra: P → A → M → Y → K → T → S, tahmini 11–14 oturum.
- **Kuş bakışı tasarımlar:** `HataNotlari/Tasarimlar.html`; Fountain Square, Plume Square, Fountain Gardens, River Green, Lemon Orchard, South Olives için bugünkü hâl ve öneri yan yana.
- **Yerinde çekimler:** Kuş çiti, Omar'ın makineleri, çapalar, taş fırın, çim ve çiçek öbekleri var/yok (`HataNotlari/Yerinde/`).
- **Kartpostallar ve görev eşyaları dünyadan kaldırıldı:** `DekorUret.mjs` kartpostal koymuyor; görev eşyaları `Koyucu.mjs`'deki `GOREV_KAPALI` listesiyle konmuyor. Bölge sahnelerinden silindi (kartpostal 8 sahne, görev eşyası 51 parça 10 sahne).
- **Çit bütçesi ölçüldü:** Bugün çit ve kapılar ~8,6 milyon üçgen; bunun ~8,25 milyonu Featherby'nin kuş çiti ve kuş bahçe kapısı. Yeni düzende ~0,9 milyon.
- **Mavi çit bulundu:** Villamar'ın bahçe kapısı (BahceKapisi01), ahşap çitin içine geçiyor (notlar 15, 41).
- **F2 bilgisi açık başlıyor:** `LeylekHud.bilgiGoster` kodda ve Dunya sahnesinde açık (oyunda denenmedi).

## Kararlar

- Ağaçlara konulmaz; taçtan geçerken hız yarıya düşer, kısa sendeleme ve yaprak sesi; gövde katı.
- Konut çiti: arka bahçenin yan ve arka sınırında Villamar'ın ahşap çiti, iki adada aynı (Featherby'de kuş ölçeği). Çit kapısı yok. Kuş çiti, iki bahçe kapısı, beyaz çit ve taş duvar kalkar.
- Park, meyve bahçesi, zeytinlik ve hobi bahçesi: yüksek demir çit, girişte kapısız kemer, üstünde alanın adı. Tarlalar ahşap çitle. Renkleri ajan seçer.
- Meyve bahçesi ve zeytinlik sıraları kalır.
- Old Town dükkânlı sokakları taş döşeme yaya sokağı; masalar doğal.
- Evlerde direkli küçük posta kutusu; kırmızı silindir kutu yalnızca meydanda.
- Prop sayısı minimal ve mantıklı. Çıkacaklar: çim öbekleri, Begonvil01, köpek kulübesi, zeytin presi ve listedeki diğerleri; çiçek öbekleri azalır; taş fırın 3'e iner.
- Görev eşyaları ve kartpostallar şimdilik yok; görevlerle geri gelir.
- Keşif adaları sonra; önce iki ana ada.
- F2 geliştirme bilgisi test sürümünde açık başlar.

## Test bekleyenler

- F2 bilgisinin açık başladığı (oyunda denenmedi).
- Tasarım sayfası: her alan uygulanırken ayrıca kontrol edilecek.

## Sonraki adım

- Plan uygulanmaya başlar: önce P (prop ayıklama). Ajan başta Safa'ya adımları, sırayı, gereken araçları ve açık olması gerekenleri söyler; Safa "başla" deyince başlar.
