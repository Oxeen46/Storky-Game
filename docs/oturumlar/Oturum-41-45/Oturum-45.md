# Oturum 45 · Kalabalık dünya ve Safa'nın test düzeltmeleri

Safa Oturum 44'ün yaşayan dünyasını oyunda gezdi: dünya boş ve cansız geldi, yürüyenler kayıyordu, oturanların ayağı bankın içindeydi. Bu oturum bunların düzeltmesidir.

## Yapılanlar

- **Kalabalık:** 68 kişi 835 canlıya çıktı (678 yerde, 157 gökte). 730 yeni model betikle üretildi: 496 insan, 176 kuş, 58 leylek. İkisi birebir aynı değil. Kişi işini eşyadan alır: tezgâhın arkasında satıcı, önünde müşteri, bankta oturan, kafede sohbet eden, tarlada çapalayan ve toplayan, iskelede balık tutan, sahilde yatan, parkta koşan çocuk. Dağılım [KARAKTERLER](../../KARAKTERLER.md) 1d'de.
- **Keşif adaları:** 4 adada 43 kuş (insan yok).
- **Gökyüzü:** leylek katarları, martı, kırlangıç ve serçe sürüleri.
- **Yürüme:** hızlar arttı, adımlar hıza göre ayarlandı. Adım atmadan kayan kuşların sebebi, uzaktan yaklaşınca yürüme hareketinin yeniden verilmemesiydi. Yürüyen durağa yavaşlayarak varır, karşıdan gelene yol verir.
- **Oturma:** herkes koltuğun ön kenarına göre yeniden oturtuldu; uzun etekliler oturtulmuyor. Balıkçılar kasanın üstünde oturuyor.
- **Bantlar:** fabrikanın içindeki 6 bant ve dışarıdaki Cradle Conveyor, üstünde duran Storky'yi taşır.
- **Patronun odası:** Simoné koltuğunda oturur, çaydanlık masada. Hikâyede başka yerde olması gerekince ekran karardığında taşınır; oturup kalkma animasyonu yapılmadı.
- **Termikler:** hepsi 180 m (Safa'nın ikinci isteği; önce 180 / 135 / 90 m yapılmıştı).
- **Hız tavanı:** 30 → 40 m/s. Dolu staminayla R2 18'den 40'a ~4 saniyede çıkar ve staminayı bitirir; dalışla daha çabuk. 30 m/s'ye kadar kameranın görünüşü değişmedi.
- **Fren (L2):** L1/R1 çalışıyor; dönüş 90 → 120°/sn, aynı yöne L1/R1 ile 240°/sn; ileri-geri 6 → 9 m/s ve daha çabuk tepki. Çubuğu geri çekmek fren gücünü itildiği kadar artırır.
- **Süzülme:** kanat dalgası, gövde salınımı ve ayak hareketi belirginleşti; bütün leylekler kullanır.
- **Konsol uyarısı ("Ran out of Graphics Ring Buffer space"):** 835 canlının hepsi Play'e girerken ve çıkarken aynı karede ekran kartına yükleniyordu. Artık parça parça açılıyorlar; uyarı çıkmıyor.
- **Editörde Game ekranı:** Fountain Square'de 9,4 → 6,8 ms (~145 FPS).
- **Optimizasyon:** önce planlandı ([OPTIMIZASYON](../../OPTIMIZASYON.md)), sonra takılma maddeleri yapıldı: çim arka planda hesaplanıyor, kalabalık ve uzak bölge işi karelere yayılıyor, çöp kararan ekranda toplanıyor, gölgelendirici ısıtma kuruldu. IL2CPP kurulum bekliyor. Hedef sayıları plandan çıktı.
- **Stamina:** R2 %25, kanat vuruşu %50 ucuzladı; gösterge renkleri buna göre 15 ve 5'te değişiyor.
- **Kanat vuruşu** %25 daha çok yükseltiyor. **Burun** yukarı-aşağı daha keskin (70 → 105°/sn).
- **Efektler:** kanat uçlarında uzun, saydam ve telli hava izi; 35 m/s üstünde ekran kenarlarında hız çizgileri.
- **Suya yakınlık:** alçaldıkça sıklaşan dalga çizgileri, leyleğin gölgesi, halkalar, köpük izi ve damlalar.
- **Suda yanma** yalnızca model tamamen batınca; kıyıdan yürüyerek ve koşarak girilir, derinleştikçe yavaşlanır (denizde, gölde ve nehirde denendi).
- **Storky animasyonları:** `Uzanma` (kapılarda çalışıyor), `KundakAlma` ve `Donakalma` (görevleri bekliyor).
- Yeni hareketler: çapalama, toplama; yeni eşya: çapa.

## Kontrol

- Oyunda meydan, pazar, sokaklar, liman, park, sahil, kuş meydanı, avlu ve keşif adaları görüntüyle kontrol edildi.
- Yere basan ayağın kayması ölçüldü: leyleklerde %8–17, insanlarda ve kuşlarda aynı düzeyde.
- Bantlar oyunda denendi: Storky bandın hızıyla ilerledi.
- Ölçüm derlemesi (1080p, RTX 4060 Laptop, editör açıkken): ortalama 3,00 ms, en ağır yer 3,64 ms (yaklaşık 330 ve 275 FPS). 68 kişiyle ortalama 2,37 ms'ydi. İlk ölçüm 3,27 ms'ydi; görünmeyen kişiler uyutulunca düştü.
- İkinci derleme (yeni hız ve termiklerle): durduğu yerde 2,4–4,1 ms, uçarken en kötü kare 9–12 ms, ilk açılışta bir kez 140 ms; RAM 2,1 GB, VRAM 0,7 GB. Ayrıntı [OPTIMIZASYON](../../OPTIMIZASYON.md)'da.
- Uçuş değişikliğini Antigravity inceledi; bulduğu 4 gerçek hata düzeltildi ve oyunda ölçüldü.
- Son değişiklikler oyunda bir kez topluca denendi: stamina harcaması, vuruş yüksekliği, suda yarı batma ve tam batma, suya yürüyerek ve koşarak girme, fabrikaya girip çıkma, üç yeni hareket; konsol temiz. Derlemede ve FPS olarak ölçülmedi (Safa ölçecek).
- RX 560'ta ölçülmedi.

## Kararlar

- Bütün termikler 180 m, hız tavanı 40 m/s, frende L1/R1 ve daha güçlü yön verme (Safa). Oturum sonunda KARARLAR'a yazıldı.
- Yeni stamina, vuruş, burun ve suda yanma değerleri KARARLAR'da. Yüksek hızda ek kamera uzaklaşması yapılmayacak (Safa).
- Kıyıdan suya yürünür: derinleştikçe yavaşlanır, tamamen batınca yanılır; yüzme yok (Safa; KARARLAR'da).
- Optimizasyonda canlı ve eşya sayısı azaltılmaz, kalite düşmez (Safa).
- Termiklerin görünüşü değişecek, sınırları netleşecek; konuşulacak.
- Leyleğin hareket ve mekanikleri ile kalan animasyonları sonra cilalanacak (DURUM).

## Test bekleyenler

- Kalabalığın sayısı ve dağılımı, yürüyüşler, oturuşlar, bantlar, 180 m termikler, 40 m/s, fren manevraları, süzülme.
- Yeni stamina ve vuruş değerleri, burun hassasiyeti, hava izi ve hız çizgileri, suya yakınlık hissi, suya yürüyerek girme (koşarken 1,3 sn'de batıyor), alçak iskele kenarından suya düşme (ajan denemedi).
- Takılmaların azalıp azalmadığı (derlemede ölçülmedi).
- Liste [DURUM](../../DURUM.md) "Bekleyen testler"de.

## Sonraki adım

- Build ve son test (Safa ve başkaları). Build'de bütün adalar gezilip oyun normal kapatılır, oluşan ısıtma kaydı projeye alınır (OPTIMIZASYON "Kalanlar" 1); sonra ses ve müzik (önce fal kredisi).
