# Oturum 33 · Optimizasyon ilk adımlar, ölçüm, uzak ada vekilleri, model standardı

## Yapılanlar

- **Etkileşim noktası:** Etkileşime geçilebilen şeylerin üstünde küçük nokta; tuş yalnızca alana girince ekranın altında yazar. Görünme mesafesi yarıya indi (ev 12,5 m, fabrika 22,5 m).
- **Kol tanıma:** Xbox, PlayStation ve Nintendo kolu; tuş adları kola göre.
- **Ev:** Yatak ile komodin arası açıldı.
- **Hiyerarşi:** Bölge sahneleri `Dunya > Bolgeler > ada > bölge` altında.
- **Grafik kademeleri kaldırıldı:** Oyun tek ayarla çalışıyor; menüde yalnızca VSync ve FPS sınırı.
- **Optimizasyon ilk adımlar:** SSAO sahneyi ikinci kez çizmiyor; çim engelleri önceden hesaplanıyor; 880 ev numarası, F1 serbest kamera, kullanılmayan dosya ve paketler kaldırıldı.
- **Ölçüm:** FPS sayacı (Ayarlar > Graphics), F2'de ada ve bölge, derlemede sessiz CSV kaydı (exe yanında `Olcumler/`). Editörde kayıt tutulmuyor.
- **Ölçüm haritası penceresi:** "Storky/Olcum haritasi"; uçuş yolu FPS rengiyle, takılmalar, en kötü 10 an, bölge tablosu.
- **Leylek ekran yazıları UI Toolkit'e geçti:** stamina halkası, etkileşim noktası, tuş kutusu, F2.
- **Uzak ada vekilleri:** Featherby ve Villamar 800 m'den uzakta sade kopyaya geçiyor. 1 km açıktan Featherby: 895 bin → 347 bin üçgen, 209 → 54 çizim çağrısı.
- **Kamera takibi geri açıldı:** Bir ölçüm denemesi sahneye kapalı kaydedilmişti.
- **MODEL_STANDARDI yeniden yazıldı:** Üçgen bütçeleri dünyadaki gerçek ölçümlere ve kopya sayısına göre; LOD, vekil, tek grafik ayarı, derlemede ölçüm.

## Kararlar

- Grafik kademeleri kaldırıldı; kademeler optimizasyondan sonra en son yeniden tasarlanır.
- Performans kararları yalnızca derleme ölçümüyle verilir; Play ölçümü kullanılmaz.
- Etkileşim noktası ve kola göre tuş adları (Safa denedi, beğendi).
- Model standardını Claude dünyanın gerçek durumuna göre yazar.
- Sıra: hata raporları (çarpışma, çift nesne, sıkışma ile) → ölçüm derlemesi → ağır modeller → grafik kademeleri. Play'e giriş hızı ve IL2CPP son sürümde.

## Test bekleyenler

- Derlemede ölçüm kaydı ve harita penceresi gerçek derleme dosyasıyla denenmedi.
- Vekil geçişinin derlemede takılma yapıp yapmadığı.
- Gerçek PlayStation ve Nintendo koluyla tuş adları.
- Eve ve fabrikaya girip çıkma, duvar diplerinde yürüme (Oturum 32).

## Sonraki adım

- Önce oyunda gereken seslerin listesi, sonra hata raporları (Safa).
- Nesneye temaslı yürürken yana kayma (Safa'nın notu) hata raporlarıyla birlikte.
