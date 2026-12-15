# Oturum 28 · Unity'de ilk dizim, arazi görünüşü ve South Villas

## Yapılanlar

- Ayarlar menüsü: grafik kademeleri, VSync, FPS sınırı ve tuş değiştirme.
- Eski yapılar sahneden silindi; yeni arazi Unity'ye alındı.
- 431 model ve prefab Unity'ye alındı; bölge dizici yazıldı (`Storky/Dunya/Bolge dizici`, her bölge ayrı sahne).
- Işınlanma ekranı (F3) eklendi.
- İlk South Villas dizimi beğenilmedi ve silindi; Safa'nın ada gezisi notları DURUM'a yazıldı.
- Arazi görünüşü denemesi (üç alan); Safa C'yi seçti ve bütün dünyaya uygulandı: zemin dokusu, 3D çim, belirgin tepeler, yol çarpışması, Yüksek'te 4096 gölge.
- Leylek oyun başında ve yandıktan sonra zemini yukarıdan arıyor; artık toprağın altında başlamıyor.
- Villamar asfaltına (6 m ve üstü) kesik orta çizgi.
- South Villas bölge planı çizildi (`Others/Storky-Others/BolgePlani/SouthVillas_Plan.html`), Safa onayladı, Unity'de dizildi (`Scenes/Bolgeler/Villamar_SouthVillas.unity`, 2.949 parça).
- Seabreeze Park: patikalar ve kumlu oyun alanı araziye işlendi; Safa'nın testinden sonra park yeniden planlandı (beyaz çit, kemerli ve tabelalı girişler, çeşme, piknik alanı, ağaç sırası) ve dizildi.
- Akış: `PlanCiz.mjs` → `VillaPlaniUygula.mjs` → Bolge dizici. Park patikaları `Yerlesim.json`'a yazılmaz (rastgele dizilim bütün adada kayıyor).

## Kararlar

- Arazi görünüşü C (KARARLAR "Arazi görünüşü").
- Havuz: şimdilik eldeki Havuz01; suyu ve derinliği olan model gelince hepsi değişir.
- Bölge içi plan, villa sokağı, sokak eşyası, parklar ve ev numaraları (`SV-12` biçimi) KARARLAR "Dünya"ya yazıldı; South Villas'ın kuralları bütün dünyanın kuralı.

## Test bekleyenler

- Safa yeni Seabreeze Park'ı oyunda görmedi.
- Build, RX 560, gerçek yanma-dönüş akışı denenmedi.

## Sonraki adım

- Dünya planı birlikte gözden geçirilir; sonra tek istekle iki ana adanın (Featherby ve Villamar) bütün bölge yerleşimleri bitirilir.
