# Oturum 41 · Optimizasyon ve ana menü

## Yapılanlar

- **Ana menü:** Play, How to Play, Graphics, Controls, Quit; arka plan oyundan çekildi. Duraklatma menüsünde Main Menu düğmesi var, Play'e basınca leylek kaldığı yerden sürer.
- **Uzak bölgeler:** Keşif adaları dahil 34 bölge 450 m'den sonra tek parça sade hâliyle çizilir.
- **Küçük eşya** boyuna göre 80–300 m'de silinir. **Buğday** 160 m'den sonra sade kütleye döner. **52 ağır modele** orta mesafe için sade hâl yapıldı.
- **Harita resimleri** artık sıkışıyor. Kullanılmayan çizim özellikleri kapatıldı.
- **Projeden çıkanlar:** 39 kullanılmayan model (asılları `Others/Storky-Others/Modeller`'de), 12 Unity paketi, eski vekil kodu.
- **Ölçüm (build, 1080p, RTX 4060 Laptop):** ortalama üçgen 1,46 M → 0,89 M, en ağır nokta 3,02 M → 1,39 M; kare 2,42 → 2,18 ms; GPU 0,89 → 0,71 ms; yükleme 5,3 → 3,1 sn; build 450 → 384 MB.
- Build artık `-olcumTuru` ile kendi kendine ölçüm yapabiliyor.

## Kararlar

- Optimizasyon, pencere görüntülerinden ve S'den önce yapıldı (Safa). KARARLAR'a yeni madde yazılmadı; öneriler DURUM "Alınacak kararlar"da.

## Test bekleyenler

- Ana menü ve Main Menu düğmesi build'de ve fareyle.
- Uçarken uzak bölge, eşya ve ağaç geçişleri göze batıyor mu.
- RX 560'lı masaüstünde ölçüm.

## Sonraki adım

- S: Safa build alır; iç mekân pencere görüntüleri yeni dünyayla yeniden çekilir; arkadaşın testi.
