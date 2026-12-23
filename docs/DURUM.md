# Storky · Durum

**Son oturum:** [Oturum 42](oturumlar/Oturum-41-45/Oturum-42.md) · Pencere manzarası, fabrikanın içi, duman, menüde gamepad simgesi

**Aşama:** `Dunya` sahnesinde plana göre boyanmış dünya (iki ana ada, 5 adacık, 4 keşif adası, 40 kayalık, 2 nehir, yollar, göl), deniz, nehir suyu, gökyüzü, 64 bulut (8 prefab), sis, harita kenarı sisi ve son işlem hazır. Play'de kahraman leylek Storky (Oturum 17: model, iskelet, 27 animasyon, aksesuarlar, fizikle yığılma) ile yürünür, uçulur ve konulur; Storky'nin evine ve fabrikaya kapıdan girilip çıkılır (Oturum 32); havada serbest kamera. Bölgeler 450 m'den uzakta tek parça sade hâle geçer (Oturum 41). Uçuş ayarı 12 (Oturum 16) ve plandaki 12 termik (Oturum 23) var. Oturum 18'de yerde dönüş (fren, yay, kamera gecikmesi) ve dik yüzeyde kayma eklendi. Meshy Liste 1 üretildi ve boyandı (Oturum 20); 19 çevre modeli projede prefab olarak duruyor, sahneye henüz kalıcı olarak yerleştirilmedi. Çarpışmalar boyut ve kullanım sınıfına göre otomatik üretilir (Oturum 36). Hikâye Oturum 21'de revize edildi (yeni kadro ve ton, M9 avcı projektörleri); [HIKAYE](HIKAYE.md) güncel. Oturum 22'de dünya planı yerleşimiyle tamamlandı ([docs/DunyaPlani](DunyaPlani/DunyaPlani.html): 40 kayalık, 12 termik, her ada ve bölge için sokak, ev ve oyun noktası düzeni); Oturum 23'te plan Unity'ye kısmen aktarıldı: 40 kayalık, plana göre boyanmış zemin (meydan, avlu, rıhtım, park, orman, çayır, tarla, çiçek tarlası, kumsal), ayrı yol şeritleri, Hidden Pond gölü, yeri belli simge yapılar (`Yerlesim` grubu; Oturum 25'te Town Hall, Bell Tower ve Arch Rock silindi) ve 12 termik (`Termikler`, yeni rüzgâr şeridi görünüşü).

**Dünya bir temeldir, son hali değil (Safa, Oturum 13):** İleride kayalıklar, yeni adacıklar ve başka ayrıntılar eklenecek. Yeni bir yer eklemek `DunyaPlani.json`'a girdi eklemek ve araziyi yeniden üretmektir.

## Sıradaki

### Yol haritası (Safa, Oturum 42)

0. **Önce (öneri):** oyunun tamamıyla yeni build ve test. Güncel build yok; masaüstündeki `StorkyBuild-2` 17 Aralık'tan kalma.
1. **Yaşayan dünya:** bütün NPC'ler (kuşlar, insanlar, dolaşan canlılar). Model, iskelet, animasyon; liste ve sıra [KARAKTERLER](KARAKTERLER.md)'de.
2. **Ses ve müzik** (fal kredisi bitti; üretimden önce Safa yükler).
3. **Görev ve hikâyenin oyuna bağlanması.**
4. **Son rötuşlar**, sonra bitiş. Grafik kademeleri (Yüksek/Orta/Düşük) ve F4 hata bildiriminin kaldırılması da bitişten önce.

### Oturum 42 · pencere manzarası, fabrikanın içi, duman, bayraklar

- **İç mekân pencere görüntüleri yeniden çekildi:** Storky'nin evi ve fabrika güncel dünyayı gösteriyor; Play'de iki yapının içinden bakıldı. Çekerken Play'e girip ana menüde de Play'e basılır, sonra "Storky/Ic mekan/Pencere goruntulerini cek".
- **Konsol uyarısı giderildi:** Her build'de çıkan `Hidden/Core/DebugOccluder` uyarısı Unity paketinin kendi shader'ındandı; oyuna girmiyor ama saklı mesajı her build'de yeniden yazılıyordu. `Scripts/Editor/BuildUyariTemizligi.cs` build başlarken siler (deneme build'i 0 uyarı).
- **Pencere manzarası (Safa test edecek):** Eskiden düz görüntüydü, yürüyünce hepsi birlikte kayıyordu. Şimdi görüntüyle birlikte her noktanın uzaklığı da çekiliyor (`Textures/Pencere/<Ad>_Uzaklik.exr`); yakın hızlı, uzak yavaş kayar. Yüz başına 1024 piksel; duman ve canlılar çekime girmez. Evde kayma 0,55 (`_Kayma`): çit çok yakın, tam ölçüde kenarlar bozuluyor. Fabrikada batı pencerelerinden görünen ince boru ayaklarının kenarı yakından hafif pürüzlü.
- **Fabrikanın içi dışına uyduruldu (Safa test edecek):** 6 bölmeli testere dişi; eğik yüzler ve alınlıklar kapalı, cam yalnızca dik yüzlerde; tek kapı (kemerli, dıştakiyle aynı ölçü); girilmeyen yan kapı kalktı; pencereler önde 5+5, arkada 9, solda 5, sağda 4 (ofisin arkasındakiler yok). Salonun boyu aynı, çatı tepesi 13 → 12 m. Güneş dışarıdakiyle aynı yönden girer. Model `KararAlinmadi/2026-12-23`te; Safa beğenirse `Begendim`e.
- **Baca dumanı (Safa test edecek):** Hareket ediyordu ama eşit boyda ve aralıkta topaklar yüzünden donuk görünüyordu. Şimdi boylar farklı, çıkış dalgalı, yükseldikçe genişler, rüzgâra yatar, göğün rengine karışır (`Duman.shader`).
- **Fabrikanın bayrakları** kapının iki yanından binanın ön köşelerine alındı; kapıya iniş hattı boş. Direğe 16 m/s üstünde çarpmanın yanma olması değişmedi (karar gerekirse Safa'da).
- **KARARLAR'da eskiyen iki satır (Safa'nın onayı bekleniyor):** "İç mekânlar" (arkada girilmeyen kapalı kapı) ve "Pencereden dışarısı" (fabrikanın çatı camı).
- **Gamepad önerisi menüye taşındı:** 10 saniyelik açılış ekranı kalktı, oyun doğrudan ana menüyle açılır. Sağ alt köşede (ekranın 1/4 × 1/6 dilimi) gamepad simgesi ve "Gamepad Recommended" yazısı durur; ayar sayfaları ve yükleme sırasında gizlenir.
- **Unity'deki yavaşlama çözüldü:** Sebep oyun değildi; ajanın bir önceki denemelerinden kalan 6 gizli geçici kamera dünyayı her karede yeniden çiziyordu (14,4 → 4,5 ms). Silindi; build'i etkilemiyordu. Kural: geçici kamera iş bitince silinir.
- **S'den kalan:** Safa'nın build'i (menü, geçişler, RX 560 FPS) ve arkadaşın yeniden testi.

### Oturum 41 · optimizasyon ve ana menü yapıldı; Safa test edecek

- **Sıra (Safa, Oturum 41):** pencere görüntülerinden ve S'den önce optimizasyon; "bütün kontrol sende" dedi. Yapıldı, sırada S.
- **Ana menü (Safa test edecek):** Oyun bununla açılır: Play, How to Play, Graphics, Controls, Quit. Kod `Scripts/Arayuz/AnaMenu.cs`, arka plan `Textures/AnaMenuArka.png` (oyundan çekildi). Menüdeyken bölgeler arkada yüklenir, dünya çizilmez; Play yükleme bitene kadar "Loading..." gösterir. **Duraklatma menüsünde Main Menu düğmesi var;** Play'e basınca leylek kaldığı yerden sürer. Play modunda sanal gamepad'le denendi; fareyle ve build'de menü denenmedi.
- **Uzakta ne çizilir (MODEL_STANDARDI bölüm 5 ve 14):** 34 bölgenin her birine tek parça uzak hâl, keşif adaları dahil (450 m) · eşya boyuna göre 80–300 m'de noktalanarak silinir · buğday 160 m'den sonra düz kütle · 52 ağır modele (meyve ağaçları, lavanta, kayalar, sıra evler) rengi koruyan orta mesafe hâli · kullanılmayan URP özellikleri kapalı.
- **Harita resimleri** boyutları yüzünden hiç sıkışmıyordu (build'in %39'u, 181 MB); şimdi sıkışıyor, görüntü aynı.
- **Ölçüm (build, 1080p, VSync kapalı, RTX 4060 Laptop, 14 nokta ve 4 uçuş; önce → sonra):**
  - Üçgen: en ağır yer 3,02 M → 0,96 M (Villamar'ın uzaktan görünüşü); 14 noktanın ortalaması 1,46 M → 0,89 M, şimdi en ağır yer 1,39 M; hepsi 1,5 M hedefinin altında.
  - Kare süresi: ortalama 2,42 → 2,18 ms; GPU 0,89 → 0,71 ms.
  - Uçuş: ortalama 2,60 → 2,26 ms; en kötü kare yollara göre 10,9 / 11,6 / 7,3 / 12,0 → 10,9 / 4,5 / 3,5 / 4,6 ms; 16 ms'yi geçen kare yok.
  - Bellek ~1.280 → ~1.115 MB; yükleme 5,3 → 3,1 sn; build 450 → 384 MB.
  - RX 560'ta (en düşük sistem) ölçülmedi; hedefin asıl sınavı orada.
- **Ölçüm turu:** build `-olcumTuru` ile açılınca kendi kendine ölçüp kapanır (`-goruntu` görüntü, `-ucus` uçuş, `-denemeler` ayar denemesi).
- **Denendi, alınmadı:** GPU occlusion culling (üçgen azaldı, kare yavaşladı). Görüntüyü bozacağı için dokunulmayanlar ve GPU kazançları: MSAA 4x → 2x %10, SSAO kapalı %7, gölge 2048 %6, çim kapalı %10. Kademeler (Yüksek/Orta/Düşük) kurulurken bunlar kullanılır.
- **Projeden çıkarılan 39 model:** hiçbir sahnede, betikte ve görevde yoktu; asılları `Others/Storky-Others/Modeller`'de, liste `ModelKatalog.json`'da `kullanilmaz`. **Bir kısmı aşağıdaki "Kullanılacak" listesindeydi** (Yelkenli01, DuvarCesmesi01, KaktusSaksisi01/02, Begonvil01, Aycicegi01, BuyukAgac02, KabakYigini02, KarpuzYigini02, MeyveKasasi02, PeynirYigini02, SebzeSepeti02...): beğenilmişti ama dünyaya konmamıştı. İstenirse geri konur (YERLESTIRME "Bilerek yerleştirilmeyenler").
- **Başka çıkarılanlar:** kullanılmayan 12 Unity paketi, eski `AdaVekili` kodu ve vekil dosyaları, `CarpismaVitrini` sahnesi (menüden yeniden kurulur). Oyunun iç mekân ve görev eşyaları kaldı.
- **Bilinen fark:** Windmill tepesindeki küçük taşlar eskisinden erken silinir.

### Oturum 40 · 4 keşif adası dizildi; sırada S

**Safa dört adayı gezdi, beğendi.** Tek notu Windmill'deki boşlukta duran merdivendi; kaldırıldı. Sırada S (ölçüm build'ini Safa alır), sonra "Alınacak kararlar"daki keşif adası soruları.

**Kapsam (Safa):** dizilim ve genel hatlar; kalite ölçüsü iki ana ada. Etkileşim, insan, canlı, kuş, toplanabilir ve görev eşyası yok, yerleri boş. Betik `Kaynak/Dunya/KesifAdalari.mjs` (YERLESTIRME "Dosyalar"), yazılı plan `Others/Storky-Others/BolgePlani/KesifAdalari/Plan.md`.
- **Twisty Canyon (759 parça):** batıdan doğuya uçulan kanyon, 5 konma rafı, ortada kemer kaya, 3 mesa, kamp, kızıl yıkıntı, 3 Echo Rock, Rim Trail ve Echo Trail. Yarış rotası ve kanyon alanı artık gerçek kanyonu izler.
- **Sunny Lagoon (433):** lagün ve denize açılan kanal, plaj, iskele, plaj barı, yüzen sal, kum adacığı, batık, ~150 palmiyelik korular, Dune Path ve Wreck Path. Eski balonlar ve kabuklar kalktı (toplanabilir işi).
- **Rookstone Fort (403):** kulenin dibine müzik köşesi (Fort Ghost için); Jetty Path dış kapının ortasından girer.
- **Windmill Knoll (1.784):** boşta duran tarla duvarları kalktı, değirmenci bahçesi kapalı çitle ve sebze yataklarıyla yenilendi, yollar ev ve ambar kapısına varır, düzenli aralıklı ağaçlar 22 koru ve tek ağaçlar oldu.
- **11 yeni model (Safa adaları gezerken not vermedi, ayrıca onay da vermedi):** Battaniye01, NotaSehpasi01, KampCadiri01, KampAtesi01, Durbun01, HasirSemsiye01, PlajBari01, YuzenSal01, KumtasiDuvar01, KumtasiKose01, KumtasiSutun01 (`Kaynak/Blender/KesifEsya.py`).
- **Denendi (Play, otopilot):** kanyon iki yönde uçuldu (kemerin altında yanlarda 8 m boşluk); dört adada patikaların hepsi yüründü; raf, kemer, mesa, burç, kule, çatı, sal ve iskeleye konuldu: takılıp kalınan yer yok. Dünya denetiminde dört adada 0 madde. FPS ölçülmedi.
- **Harita:** ada parçaları yeniden çizildi; Twisty kızıl. Işınlanma Twisty'de kampa, Sunny'de iskele başına iner.
- **Yenilenmedi:** `docs/DunyaPlani` çizimleri keşif adalarının eski hâlini gösterir.

### Oturum 39 · T adımı, merdivenler ve 96 hata notu bitti; sırada S

**Safa test edecek:** build alıp aynı arkadaşa verir. 96 notun yerine tek tek bakıldı, açık kalan yok; hepsi `HataNotlari/Tamamlananlar.txt`te işaretli (Unity "Hata notlari" penceresinde gizlenebilir).

**Merdiven standardı uygulandı (Safa onayladı; MODEL_STANDARDI bölüm 10a).**
- Basamakların üstünde görünmez düz rampa var (`Editor/MerdivenRampasi.cs`, prefab kurucu ekler; merdivenli model `merdivenliler` listesine yazılır). Leylek basamakta yumuşak yükselir, kamera küçük iniş çıkışı izlemez (`LeylekHareket.GorselOfset`, `LeylekKamera.YukseklikSuz`).
- Yeniden yapılan merdivenler: Launch Tower, deniz feneri, iki kazıklı ev, fabrikanın içi, cankurtaran kulesi (basamaklar 69 cm'ydi), çan kulesinin kaidesi (34 cm'ydi). Duvara yaslanan el merdivenleri dekordur.
- Yerdeyken saçak ya da korkuluk geçilince kamera zıplamadan açılır (`yerAcilmaSertligi`). Kamera saçağa ilk değdiğinde yine hemen yaklaşır (evin içine girmesin diye; kazıklı evin kapısından inerken ~30 cm).
- **Denendi (Play):** 9 merdiven türü ve bina, yürüyerek ve koşarak, inerek ve çıkarak: takılma ve havada kalma yok.

**T1 ve T2 · meydan, liman, fabrika, plaj, park (`Kaynak/Dunya/MeydanPark.mjs`, zincirde `KesifAdalari.mjs`ten önce).**
- **Featherby:** Plume Square, Harbor Square, rıhtım, StorkWorks (kazan → motor → boru hattı → fabrika, yükleme alanı), Launch Tower (yeni kapı ve pencereler, tepede kuş bayrağı), deniz feneri çevresi, güney çayırında South Meadow Rest.
- **Villamar:** Fountain Square, Nonna's Corner, Fisherman's Corner, South Beach (21 şemsiye, 42 şezlong; cankurtaran kulesi denize bakar, merdiveni karada).
- **Parklar:** Patikalar ve banklar düzeldi; River Green nehrin kuzeyine çekildi, Old Town Gardens küçüldü.
- **Genel:** Tezgâhsız duran pazar eşyası ve tek başına kalan kısa çitler kalktı; 3 sandalye, 3 kafe masası ve tabure çeşidi; çeşmelerin suyu akıyor; çamaşır ipi yalnızca iki ev arasında (10).
- **Şu anki odak 4 keşif adasının içeriği; 5 adacık sonra (Safa, Oturum 40).** Dizilim bitti (yukarıda "Oturum 40"); etkileşim, insan, canlı, kuş, toplanabilir ve görev eşyası sonraki aşama.
- **Keşif adaları (not 43–45):** Dördü de Unity'de dizili (Oturum 40).
- **Yeni ve yenilenen modeller Safa'nın onayını bekliyor:** KalkisKulesi01, DenizFeneri01, KazikliKusEvi01/02, FabrikaIc, LifeguardTower01, CanKulesi02, Sandalye02/03, Tabure01, KafeMasasi02/03.
- **Denetimde kalanlar** (kabul edildi): Market Street'in dükkân önü eşyası, bitişik evler, koli istifi, 2 ucu boş yol (Well Alley terasta, Dune Path kumsalda biter).

**Safa'nın T testi (Oturum 39): dünya genel olarak güzel, yerleşimler çok daha iyi.** İstediği 5 düzeltme Oturum 40'ta yapıldı:
1. **Kazıklı evler (KazikliKusEvi01/02):** Neden Play'de doğrulandı: zemin ışını tahta aralığına giriyor, ayrıca ip korkulukların arasından geçiliyordu. Veranda düz levha, korkuluk katı oldu (`CarpismaUretici` `fbxEkli`). Kapıya, boydan boya, korkuluğa ve merdivenden inip çıkarak denendi: düşme yok. Çarpışma üreticisi artık bütün tahta döşemelerde dar aralıkları kapatır (`TahtaAralari`); aynı yarıklar AhsapKopru02'de de vardı, düzeldi. Bütün modeller tarandı; kalan aralıklar parapet, havuz kenarı, makine üstü ve kazıklı evin saman saçağında.
2. **Launch Tower pencereleri:** Cam vardı ama pencere küçük, çıtalar kalındı. Pencere 0,6 × 1,05 m'den 0,95 × 1,38 m'ye büyüdü, çıtalar inceldi.
3. **Silo01:** Çatı 55 cm indi, gövdeye oturuyor.
4. **Balık halleri (FishMarket01, FishHall01):** Tezgâhlarda buzlu balık kasaları (levrek, somon, mercan, sardalya, midye), terazi, balık simgeli asılı levha, mavi beyaz örtü; yanlarda kova ve boş kasa istifi. Tarif: `EskiDuzelt.py` `hal_doldur`.
5. **Patikadaki taş basamaklar kalktı** (46 adet); iki kural da artık basamak koymaz.
- **Yenilenmedi:** `docs/DunyaPlani` model sayıları eski (uzak vekiller Oturum 41'de yenilendi).
- Beğenilenler: Plume Square (kuş banyosu dahil), fabrika, Reedmarsh, deniz feneri, Harbor Square, Riverside, Fountain Square, çan kulesinin basamakları, Old Town, Old Town Gardens. Çamaşır ipleri görülmedi; Safa eksikliğini aramadı.

**S'de yapılacak:** ölçüm build'i (Safa alır), arkadaşın yeniden testi. T'de FPS ölçülmedi.

### Oturum 39 · K adımı (K1 + K2)

**K · eşya kuralları iki ana adada uygulandı (Safa test edecek).** Plan onayı beklenmedi (Safa: tek seferde bitir). Önce/sonra çizimleri: `Others/Storky-Others/BolgePlani/K_EsyaYerlesimi/Onizleme.html`. Kurallar `Kaynak/Dunya/EsyaKurallari.mjs`te (zincirin son adımı, YERLESTIRME "Dosyalar").
- **Konut çitleri:** Arka bahçenin yan ve arka sınırında tek sıra, kesintisiz; ön bahçe açık, kapı yok. Komşuyla çift çit kalmadı.
- **Park, meyve bahçesi, zeytinlik:** Demir çit ve 35 kapısız kemer; tabelada alanın adı yazar (`TabelaYazisi.cs`, ad plandan gelir).
- **Lambalar** ~30 m arayla, kolu yola bakar; kavşakta ve kapı önünde yok. **Posta kutuları** direkli küçük kutu; bahçe havuzları ve sokaktaki kırmızı kutular kalktı.
- **Korular** öbekler ve açıklıklarla dağıldı. Patikadaki taş basamaklar Oturum 40'ta kalktı.
- **Old Town'da** dar boşluk kalan 14 ev komşusuna bitişti (ev en çok %12 genişledi).
- **Denetim 909 → 71 madde, sıkışma 815 → 1.** Kalanlar: 48 yolda eşya (Market Street dükkân önü, istenen), 10 bitişik çatı, 6 koli istifi ve 2 L biçimli ev köşesi (yanlış alarm), 2 ucu boş yol (Well Alley terasta, Dune Path kumsalda biter). Denetim aralığı artık gerçek duvardan ölçer.
- **Denendi:** Play'de leylek 35 kemerin hepsinden yürüyerek geçti. Çit boyları ve sokaklar oyunda tek tek gezilmedi, denetimle ölçüldü. 38 bölge, çim engelleri, harita ve uzak ada vekilleri yenilendi.
- **Hobi bahçesi çiti** ahşap kaldı; Safa'nın kararı bekleniyor ("Alınacak kararlar").

### Oturum 38 · M kontrolü ve Y adımı bitti

**Safa M adımını kontrol etti (Oturum 38):** camlar, panjurlar, fabrikanın dışı ve içi, bayraklar, ağaç sendelemesi iyi; yeni modeller genel olarak güzel. Notları düzeltildi:
- Fabrika kapısının etkileşim noktası yeni kapının çarpışması içinde kalıp gizleniyordu; öne alındı (`simgeYeri` 0,6), Play'de görüldü.
- 11 modelde havada duran parçalar bağlandı (BuyukSaksi01 ağacı ve çiçekleri, KapiSaksisi01/02, PostaKutusu03 bayrakçığı, BayrakDirek01/02 direk ve bez, Hus01 çentikleri, KusBanyosu01/02 serçesi, DenizFeneri01 simidi ve kapı topuzu, FabrikaAnaBina01 kapı kolu ve arma). Tarayıcı: `Kaynak/Blender/KopukTara.py`. Eski modeller için aşağıdaki "Dünya bitince" maddesine bak.
- **Baca dumanı (Safa onayladı):** yalnızca evden büyük yapılarda: FabrikaAnaBina01, BoilerHouse01, HeadOffice01, StaffLounge01, BelediyeBinasi02 (10 baca). Kod `BacaDumani.cs`, baca ölçüleri `YerlesimPrefabKurucu` `dumanliBacalar`, renk `Duman.mat`.

**Dünya bitince (S'den sonra; Safa, Oturum 38) · bütün modellerin son kontrolü:** `KopukTara.py` bütün modellerde yeniden çalıştırılır (Oturum 38'de eski modellerin çoğunda, ~230 modelde işaret verdi; çoğu birkaç cm'lik gizli boşluk olabilir, tek tek bakılmadı). Her modelin farklı açılardan PNG'si çıkarılır ya da hepsi bir Blender sahnesinde yan yana dizilir; hangisi olacağına o zaman karar verilir. Safa kendi bakar, düzeltilecekleri seçer.

**Y · yol ve arazi yapıldı (Oturum 38; Safa test edecek).** Harita onayı beklenmedi, yol değişiklikleri sonunda sunuldu (Safa: tek seferde bitir).
- **Yol uçları:** Boşlukta biten yollar başka yola bağlandı ya da seyir terasında biter (taş daire, 2 bank, lamba; `Yerlesim.json` `teraslar`): Villamar'da North Lookout, East Lookout, Ridge Lookout, Well Terrace; Featherby'de Cove Lookout, Spring Terrace. Evin içinden geçen Tinker Lane, Clover Lane ve park patikaları yeniden çizildi.
- **Orta çizgiler kalktı.** Market Street taş döşeli yaya sokağı (`yaya: true`), kenar bandında kafe masaları; Harbor Arch sokağın ucuna, meydan kenarına taşındı. Reedmarsh tahta yolu iki düz kol, tek kotta.
- **Tarla çiti kuralı (Safa):** tarla ve hobi bahçelerinin çiti tam kapalı, her kenarın ortasında 2 çitlik boşluk, kapı modeli yok; çit ve ekin kuma gelmez (`DekorUret.mjs` `tarlaCiti`). Ayçiçeği tarlası küçüldü, kumsal önce biter. Buğdayın görünüşü Safa'nın hoşuna gitmedi ama böyle kalıyor.
- **Arazi:** Evlerin arkasında 2,5 m düz pay; kulübe, havuz, dondurma arabası gibi geniş eşyanın altı düz (`DUZLUK_ESYA`); hiçbir evin 2 m çevresinde arazi 1,2 m'den fazla yükselmiyor. 40 kayalığın hepsinde en az 3 × 3 m düz tepe (oyunda 40'ına da leylek kondu, kaymadı). Tümsekte yola taşan arazi giderildi (`tasmaGider`).
- **Yenilenenler:** 38 bölge, çim engelleri, harita, uzak ada vekilleri. Denetim 953 → 909 madde; "yolda eşya"nın hepsi Market Street'in dükkân önü eşyası (istenen). Kalan "sıkışma" 815 → K.
- **Deniz feneri** camları cam standardına uydu.
- **Bilinen:** Bölge dizildikten sonra Unity editöründe silinen parçalar ekranda kalabiliyor (çizim önbelleği); Play'e girince ya da kod yenilenince düzelir, oyunu etkilemez.

Dünya düzeltme planında P, A, M, Y, K ve **T (Oturum 39)** bitti. Sırada **S · son kontrol ve ölçüm**. **Ajan doğrudan işe başlamaz.** İlk mesajda Safa'ya kısaca şunları verir, sonra Safa "başla" deyene kadar bekler:
1. Planın sırası, bugün hangi adımın yapılacağı ve o adımda neler yapılacağı (kısa maddeler).
2. Bu adım için gereken araçlar ve açık olması gerekenler; Safa açar.
3. Varsa adımın başında Safa'ya sorulacaklar (numaralı liste, önerili).

Her plan adımında aynı başlangıç yapılır. Adımlara göre gerekenler:

| Adım | Açık olmalı | Not |
| --- | --- | --- |
| S · Son kontrol ve ölçüm | Unity; Safa build alır | Ölçüm derlemesi. |

### Oturum 37 · M adımı yapıldı

Ajan oyunda denedi (yenilenen modellerde örneklere bakıldı); Safa Oturum 38'de kontrol etti.

- **Yeniden yapılanlar:** Deniz feneri (4.482 üçgen) ve fabrikanın dışı (8.196 üçgen; kapı yerde ve küçük, simge, 5 cephede camlı pencereler).
- **Onarılanlar:** Kapı üstü gölgelikler ve tenteler kalınlaştı. Dış camlar yumuşak geçişli cam görünümünde (`Dunya` shader'ı `CamRengi`; yansıma yok, iç mekân hariç).
- **Fabrika içi:** Merdiven korkuluğu katı; ofis katı korkuluğu yürürken durdurur, zıplayınca aşağı atlanır.
- **Ağaç sendelemesi** 0,6 → 1,2 sn (değer `Dunya` sahnesinde).
- **Bayraklar dalgalanıyor** (`DunyaBez.mat`, ayrı parça `Kumas`): Villamar mavi, insan simgesi (`BayrakDirek01`); Featherby yeşil, kuş simgesi (`BayrakDirek02`).
- **Uzakta kaybolan cam ve panjur:** Unity'nin sade hâlleri palet renklerini siliyordu; evler 14 m'den camsız görünüyordu. `LodRenkSiniri.cs` sadeleşmeyi rengin bozulduğu yerden önce durdurur (MODEL_STANDARDI bölüm 5). Kale kapısı, fener ve fabrika hep ayrıntılı kalır ("git gel" sorunu).
- **Ağır modeller:** Bölge sahnelerinde 31.092 parça / 33,1 M üçgen → 22.136 / 7,5 M. Buğday ve ayçiçeği tarla bloğu oldu (`TarlaBirlestir.mjs`). Uzak vekiller yenilendi. Denetim: 976 → 953 madde.
- **Yeni modeller (Unity'de prefab, dünyaya K ve T'de konacak):** DemirCit01, GirisKemeri01, OturmaDuvari01, BuyukSaksi01, KapiSaksisi01/02, PostaKutusu03 (direkli küçük kutu), Sezlong01, ağaçlar Cinar01, Hus01, Sogut01. Onay sayfası klasörü `Others/Storky-Others/ModelOturumu/Onay/`.
- Eski sürümler `Modeller/Begenmedim/2026-12-22_OncekiSurumler/`te; geri alınabilir.

**Bilinen:** Bütçeyi hâlâ aşan ama az kopyalı modeller: BelediyeBinasi02 13.499, YikikDegirmen01 7.459, DaisyTeknesi02 6.972. Keşif adalarındaki tarlalar yalnızca planda güncel (sahneleri dizilmedi).

### Safa'nın test notlarından kalanlar (Oturum 37)

- Denenmedi: duvar fenerleri ve yaslanan eşyalar; derlemede FPS (S adımı).

### Oturum 36 · yapılanlar

- **P · prop ayıklama bitti** (commit b5778f0): parça 45.527 → 31.092, üçgen 47,8 M → 33,1 M. Zincirin son adımı `Kaynak/Dunya/PropAyikla.mjs` (kurallar ve gerekçeleri dosyanın başında); katalogda `kullanilmaz` işareti. Featherby'de kuş çiti yerine ahşap çit (0,63), bahçe kapısı yok (açıklık kalır), park çiti yok (demir çit M'de), tarlalar ahşap çitle çevrili (yol ve tarla yolu geçişi açık). 38 bölge yeniden dizildi, çim engelleri yeniden hesaplandı. Rapor ve görüntüler `Others/Storky-Others/HataNotlari/PropAyiklama/`. T'ye kalan: meydanlara kırmızı posta kutusu, duvar çeşmesi ve çamaşır ipi (kaldırıldı).
- **A · çarpışma ve ağaçtan geçiş yapıldı. Bütün çarpışmalar yeni standartla baştan üretildi (Safa onayladı):**
  - **Standart:** MODEL_STANDARDI bölüm 10. Önce boyut, sonra kullanım sınıfı belirler; en uzun kenarı 70 cm ve altı eşya çarpışmasızdır (istisna: koli katı; sulama kabı ve ekmek sepeti katı değil). `CarpismaUretici.cs` en sade şekli dener, ölçer, sınırı geçene kadar parça ekler. Sonuç listesi `Others/Storky-Others/Carpisma/Siniflar.csv`.
  - **Vitrin:** Safa bütün modellere bakmayacak. `Storky/Dunya/Carpisma vitrini` yalnızca sınırı geçemeyenleri ve her sınıftan örnekleri gösterir (~20 model).
  - **Leylekle deneme:** 190 model ailesine kondurma (`KonmaDenemesi.txt`) ve 17 bin noktada sıkışma denemesi. Kalanlar: BalikciTeknesi02 ve BuharMotoru01'de birer dar nokta (zıplayarak çıkılıp çıkılmadığı denenmedi), YonDirek01'in ince tabelasına konulmuyor.
  - **Tekne:** Tabanı deniz seviyesinin altında kalan teknelere su çizgisinin üstünde taban eklendi; `LeylekHareket` tekne içine konmayı suya düşme saymıyor.
  - **Ağaç tacı** (`AgacTaci.cs`, `LeylekHareket.TacYavaslat`): girişte hız 0,3 sn'de yarıya iner (en az 6 m/s), leylek kısaca sendeler. Yaprak sesi ses altyapısıyla gelecek.
  - **Yaslama** (`DunyaYaslama.cs`, dizimin son adımı): duvar feneri çıplak duvara oturur, merdiven eğik yaslanır, varil, küp, balya ve çuval grupları bitişir. Duvarı olmayan 20 fener kalktı (239 → 219).
  - **Denetim** ayarlandı: 2.729 → 976 madde. Kalan: sıkışma 885 (çoğu çit–ev, çalı–posta kutusu, kulübe–çit), yolda eşya 42, iç içe 25 (sık ağaç, istinat duvarı), havada eşya 18 (Villamar kıyı taşları, koliler), bina köşesi 3 (VillaEv11, VillaEv08, Basamak01), duvardan uzak çeşme 1 (Old Town). Bunlar yerleşim işi: Y ve K.

### Oturum 35'ten kalan yapılacaklar

**Yapılacaklar (Safa'nın sırası)**
1. **Ses (Oturum 34'te liste hazırlandı; üretim sonraya, Safa):** 277 ses: 260 ses efekti, ortam, arayüz, karakter konuşması (gibberish) ve kısa müzik parçası fal ile (temkinli tahmin ~6,3 $, fal kredisi bitti (Oturum 37), 10 $ kredi yüklenecek, ~2 $ ileride eklenecek seslere kalır); 17 müzik parçasını Safa Gemini uygulamasıyla (Lyria 3 Pro) üretecek. Liste, prompt'lar ve üretim betiği `Others/Storky-Others/Ses/` (`FalEfekt/`, `GeminiMuzik/`). Sesler gelince: Unity'de ses altyapısı (AudioMixer, ses yöneticisi, adım ve animasyon olayları) kurulur; projede şu an hiç ses yok.
2. **Dünya düzeltme planı (Oturum 35):** Test eden arkadaşın 96 hata notu incelendi; her notun nedeni ve önerisi, prop ayıklama, meydan ve park ilkeleri, DURUM'daki dünya ve model işleri tek planda: `Others/Storky-Others/HataNotlari/DuzeltmePlani.html` (Safa), `DuzeltmePlani.md` (ajanlar; her oturumdan önce okunur), üretici `PlanKaynak/`. Sıra: **P** prop ayıklama → **A** denetim aracı, çarpışma, ağaçtan geçiş → **M** model oturumu (M1 onarım, M2 yeni, M3 ağır modeller; ayrı model oturumu bunun içinde) → **Y** yol ve arazi → **K** eşya kuralları (K1 Featherby, K2 Villamar) → **T** elle tasarlanan yerler → **S** son kontrol ve ölçüm. Tahmini 11–14 oturum, yalnızca iki ana ada. Prop listesi ve çit düzeni onaylandı. Kuş bakışı tasarım örnekleri `HataNotlari/Tasarimlar.html` (meydan, park, meyve bahçesi, zeytinlik); her alan uygulanırken Safa'ya ayrıca gösterilir.
   - **Görev eşyaları kaldırıldı (Safa, Oturum 35):** Balon, uçurtma, şişe, çizme, adres eşyaları, Lucia'nın tablosu, süs ipi, Laundry Limbo ipleri, Tomato Truce saksıları ve Pip bayrakları (99 parça) `Koyucu.mjs`'deki `GOREV_KAPALI` listesiyle konmuyor; 10 bölge sahnesinden silindi. Görevler yapılırken liste açılır.
   - **Kartpostallar kaldırıldı (Safa, Oturum 35):** Toplanabilirler şimdilik konmuyor. `DekorUret.mjs` kartpostal koymuyor, 8 bölge sahnesinden silindi; modeller ve prefab'lar duruyor, görevlerle geri gelir.
   - **Oturum 35 kararları KARARLAR'da:** ağaçlar (Uçuş); villa sokağı çiti ve posta kutusu, parklar, bahçe-zeytinlik-tarla sınırı, Old Town sokakları, prop sayısı, görev eşyaları, düzeltme sırası (Dünya); test sürümünde F2 açık. Ayrıntılı liste ve yeni modeller planda.
3. ✓ **Pencere görüntüleri:** Oturum 42'de yeniden çekildi. Çocuk odası penceresinin görüntüsü yok (Villamar'da binası yok).
4. Sonra: ölçüm derlemesi (Safa derler, aynı yoldan uçar; dosyalar `Others/Storky-Others/Olcumler/`), ardından ağır modellerin sadeleşmesi, en son grafik kademeleri.
5. Safa build alırsa değişen ayar dosyalarını (`URP_*`, `URP_GenelAyarlar`, `VarsayilanVolume`, `ProjectSettings`, `UnityConnectSettings`) geri al: `git restore`; Unity açıksa ForceUpdate yeniden içe aktarma + SaveAssets. `git status` temiz olmalı.
6. Push edilmemiş commit varsa Safa'dan push izni iste.

**Eskiden kalanlar (sırası Safa'ya sorulacak)**
- Yerleşim düzeltmeleri (Safa'nın ilk izlenimi; Oturum 35'te düzeltme planına katıldı): sık sokak lambaları, boş meydanlar, rastgele duran modeller, kale kapısının yeri, çamaşır iplerinin yalnızca binalar arasına taşınması; dar parklarda (River Green) ağaç sırası ve yol kesişmesi, Crescent Green oyun alanı.
- Deniz bölgesi (M9, avcı tekneleri) dizilmedi; dizilip tekneye konma denenecek.
- Su derinliği: sığda açık, derinde koyu, kıyıda geçiş (deniz, nehir, göl).
- Oturum 30 denetiminden açık kalanlar: uçuşta yükseklik tavanı (120 / 150 m) ve hızlıyken zayıf kanat vuruşu hâlâ kodda (aşağıda Sıradaki madde 0 b–d); FistikCami01/02 gövdesi ortada kırık gibi; kıyıdan suya yürüyerek girilemiyor (nasıl olacağı konuşulacak).
- Blender MCP eklentisi eski sürüm uyarısı verirse Safa eklentiyi günceller (`uvx mcp-for-blender install-addon`, sonra Blender'da eklentiyi kapatıp açar).

**Safa'ya sorulacaklar**
- Oturum 32'nin işlerine (kapı geçişi, simge, iç mekân kamerası, kadro) revizyonların neler? Safa hepsini kontrol edip söyleyecek (aşağıda "Bekleyen testler").
- Yeni stamina göstergesi, koşma 10 m/s ve konma sınırı 16 elde nasıl hissettirdi?
- How to Play metni yeterli mi; eklenecek/çıkacak bir şey var mı?

**Konuşulacaklar**
- **Hikâye: keçi, kedi ve yengeç çıkacak (KARARLAR "Oyunda olmayan hayvanlar"; Safa, Oturum 34: model yok, ek iş yok).** Yengeç şakası HIKAYE'den çıktı (Oturum 40); *Bella the Goat* ve *Sleepy Biscotti* ele alınacak (yerine ne geleceği ya da tamamen kalkmaları, yan görev sayısı, çiftçi ve kedi sahibi, plandaki keçi, kedi ve yengeç noktaları).
- FıstıkÇamı gövdesi ortada kırık gibi görünüyor (M'de ele alınmadı).
- **Su ve leylek (Safa, Oturum 38; yalnızca fikir, karar değil):** Kıyıdan suya yürüyerek girme ayrı konuşulacak. Suya batma derinliği de değişecek: şimdi suya biraz değince düşülüyor; fikir, leylek ancak tamamen batınca düşmesi.
- Su derinliği nasıl yapılacak (shader, derinlik dokusu, kıyı geçişi) ve performansa etkisi.
- Test sonuçlarından çıkan oyun hissi değişiklikleri.
- "Alınacak kararlar"daki eski açık konular: eski evler, ev numarasının yeri, tabelalar, dolaşan canlılar.

**Oturum 33 · yapılanlar ve notlar** (oturum notu: [Oturum 33](oturumlar/Oturum-31-35/Oturum-33.md))
- **Etkileşim noktası (Safa):** Etkileşime geçilebilen her şeyin üstünde küçük bir nokta; tuş yalnızca alana girince ekranın altında yazar ("X Enter"). Görünme mesafesi yarıya indi: ev 12,5 m, fabrika 22,5 m; nokta kapının hemen önünde. Safa denedi, beğendi. Temel sınıf `EtkilesimNoktasi` (mektup ve karakter konuşmaları da bundan türetilecek), seçimi `LeylekEtkilesim` yapar, çizim `LeylekHud`. KARARLAR "Etkileşim noktası" ve "Kol türü" satırlarına işlendi.
- **Kol tanıma (Safa):** Xbox, PlayStation ve Nintendo kolu tanınır (`Tuslar.Kol`); tuş adları menüde, How to Play'de, haritada ve etkileşim yazısında kola göre. Tuşların yeri her kolda aynı; Nintendo'nun ters onay düzeni kullanılmaz. Metinlerde tuş `{buttonSouth}` gibi yer tutucuyla yazılır. Sanal kollarla denendi; gerçek PlayStation ve Nintendo koluyla denenmedi.
- **Ev:** yatak ile komodin arası açıldı (~0,9 m); leylek araya girip çıkıyor (Play'de denendi).
- **Scene'de adalar boş görünürse:** `Storky/Dunya/Butun bolgeleri ac`. Yerleşim 38 ayrı bölge sahnesinde; editörde kapalıysa yalnızca Play'de yüklenir. Bölgeler hiyerarşide `Dunya > Bolgeler > ada > bölge` altında toplanır (`Scripts/Editor/BolgeHiyerarsi.cs`, Unity alt sahne görünümü); dosyalar ayrı kalır, yeni bölge dizilince klasörü kendiliğinden eklenir.
- **Grafik kademeleri kaldırıldı (Safa, Oturum 33):** Oyun tek ayarla çalışır: QualitySettings'te tek seviye `Oyun`, `Settings/URP_Oyun` + `Renderer_Oyun` (eski Yüksek değerleri). Menüde Grafik sayfasında yalnızca VSync ve FPS sınırı. Kademeler optimizasyondan sonra en son yeniden tasarlanacak. MODEL_STANDARDI bölüm 14 tek ayara göre yazıldı; KARARLAR "Grafik ayarları" da güncellendi.
- **Optimizasyon ilk adımlar (Oturum 33, Safa onayladı):** SSAO kaynağı Depth + After Opaque oldu (ikinci çizim kalktı). Çim engel testi önceden hesaplanıyor: menü "Storky/Dunya/Cim engellerini hesapla", veri `Veri/Cim/*.bytes` (92 parça, 6.053 hücre, ~3 MB); arazi parçası değişirse yeniden hesaplanır. Bütün ev numaraları (880 TextMesh) kaldırıldı. Serbest kamera (F1), `LeylekGorunus`, `Materials/OlcekDeneme` silindi; kullanılmayan paketler kaldırıldı (Cinemachine, AI Navigation, Test Framework ve vr, xr, cloth, vehicles, wind, physics2d, tilemap, video, androidjni, unityanalytics, ai modülleri). Ölçüm: Ayarlar > Graphics'te FPS Counter (Details açılınca %1 ve %0,1 düşük, kare ms, CPU/Render/GPU ms, takılma); F2 ekranında konum, ada ve bölge; arkada sessiz kayıt (`Scripts/Olcum/`), yalnızca derlemede, exe yanındaki `Olcumler/`, saniyede bir satır CSV. Editörde (Play) kayıt tutulmaz; Play sayıları karar için kullanılmaz (Safa). Frame Timing Stats açıldı.
- **Uzak ada vekilleri (Oturum 33):** Oturum 41'de bölge bölge vekillerle değişti (MODEL_STANDARDI bölüm 5).
- **Leylek ekran yazıları UI Toolkit'te (Oturum 33):** stamina halkası, etkileşim noktaları, tuş kutusu ve F2 artık OnGUI değil; görünüş aynı, yazı tipi menülerle aynı. Ayrı panel ayarı `Arayuz/PanelAyarlari_Hud.asset` (menülerin altında).
- **Ölçüm haritası penceresi (Oturum 33):** menü "Storky/Olcum haritasi"; ölçüm CSV'sini açar, uçuş yolunu FPS rengine göre, takılmaları kırmızı halkayla, en kötü 10 anı ve bölge tablosunu gösterir. Derlemeden gelen dosyalar `Others/Storky-Others/Olcumler/`'e konur.
- **MODEL_STANDARDI yeniden yazıldı (Oturum 33, Safa ajana bıraktı):** üçgen bütçeleri dünyadaki gerçek ölçümlere ve kopya sayısına göre (çok tekrarlanan dekor ve ekin 20–300, ev 400–2.000, ağaç 150–1.500, arazi parçası 6.000–13.000, vekil ≤ 250.000); LOD bölümü (dekor gizleme + Mesh LOD birlikte, vekiller, gölge); grafik bölümü tek ayara göre; ölçüm yalnızca derlemede. Bütçeyi çok aşan modeller tabloda "indirilecek" diye işaretli (ağır modeller işi). Codex paketindeki standart kopyası eski kaldı.
- **Sırada (Safa, Oturum 33):** hata raporları gelecek; çarpışma şekilleri Oturum 36'da yenilendi. Sonra ölçüm derlemesi. Ağır modeller (bütçeyi aşan dekor) sonra. Yerleşimdeki çift nesne (her eşya boş kök + model, 39 bin model için 86 bin nesne) hata raporundan sonra, çarpışmalarla birlikte sadeleşecek. Son sürüm IL2CPP ile derlenecek; test sürümlerinde gerek yok. Timeline ve uGUI ara sahnelere kadar kalıyor; ara sahneler sonra. Play'e girişte kod yenilemesi açık kalacak (Safa kapatılmasını istemedi).
- **Play'e giriş süresi (Safa: sonra konuşulacak):** Play'e giriş ~14–16 sn; bölge sahnelerinin editörde açık ya da kapalı olması fark etmiyor. Ölçüm: kodun yeniden yüklenmesi ~4 sn, `Dunya` sahnesi ~2,5–3 sn (oturumun ilk girişinde 8 sn), kalanı büyük ölçüde 38 bölge sahnesi (~41.000 parça, Oturum 29'dan beri).
- **Sonraki aşama (Safa):** hata raporları; birbirine çok yakın nesneler arasında sıkışma ve git gel de orada düzeltilecek.
- **Bayraklar (Safa):** sallansın (shader; KARAKTERLER bölüm 3) ve üstlerine basit simge konabilsin: insan adalarında insan, kuş adalarında kuş simgesi. Önceki "bayraklarda sembol yok" kuralının yerine; simgeler yapılmadan Safa ile netleştirilir.

**İç mekânlar (Safa, Oturum 30; kararlar KARARLAR "İç mekânlar", "İç mekânda"):** Bütün iş adımları, kararlar, eşya listesi (var / değişecek / yeni) ve sıra: **`Others/Storky-Others/IcMekanPlani.md`** (GitHub'a girmez; iç mekân işine başlamadan okunur). Özet: İki oynanabilir sahne: Storky'nin evi (içi dıştan 1,2 kat büyük, koşma kapalı) ve fabrika içi (Cradle Line salonu binanın yarısı kadar, ~44 × 26 m; üst kattaki Simoné'nin ofisi aynı sahnede, kapısız). Ayrıca oyunda açılmayan çizgi roman seti: Villamar çocuk odası (karakterlerden sonra). Kapıya gelince etkileşim → siyah ekran → sahne; kapı ve pencereler açılmaz, pencereler kapalı cam ve arkasında 360° görüntü. Etkileşimler yalnızca zorunlular; evde pano yok. İçeride kaydedilen oyun dışarıda kapının önünde başlar. Omar, Janice, Simoné yürümez. Sabah ev içinde uyanma: sonra karar verilecek. Onaylı konseptler: `Others/Storky-Others/Konseptler/IcMekan/*_SECILDI.png`.
- **Oturum 31 · modeller bitti (Safa onayladı):** Storky'nin evi (9 model), fabrika salonu ve ofis (10), çocuk odası (7; kız ve Timmy sürümü). Modeller `Others/Storky-Others/Modeller/Begendim` (`.blend`'ler `Begendim/_Blend`), yerleşimler ve sahne görüntüleri `Others/Storky-Others/IcMekan/` (`StorkyEviIc_Yerlesim`, `FabrikaIc_Yerlesim`, `CocukOdasi_Yerlesim` ve `_Timmy`), betikler `Kaynak/Blender/IcMekanEv.py`, `IcMekanFabrika.py`, `IcMekanCocuk.py`, liste `Modeller/MODEL_TAKIP.md`. Kararlar KARARLAR `İç mekân modelleri`. Karakterler (Omar, Janice, Simoné, anne, kız, Timmy) karakter işinde.
- **Oturum 32 · Unity'de üç ayrı sahne kuruldu:** `Scenes/IcMekan/` altında `StorkyEviIc`, `FabrikaIc` (ofis dahil), `CocukOdasi` (gece; `Kiz` açık, `Timmy` kapalı grup). Yerleşim `Kaynak/Dunya/IcMekanYerlesim.json`; sahneyi `Storky/Ic mekan/Sahneleri kur` baştan kurar (elle yapılan değişiklik silinir). Işık gerçek zamanlı; lambalar yalnızca `IcMekan.mat` ile görünür (`Dunya` shader'ında `_IC_MEKAN`; dış dünya materyali aynı). Play'de leylekle denendi: duvar, eşya, korkuluk, merdiven ve ofis girişi çalışıyor. **Kalan:** mektup, kayıt, bant ve çark hareketi, Timmy sabah ışığı, Omar, Janice ve Simoné'nin dizimi.
- **Oturum 32 · giriş ve çıkış yapıldı:** Kapıda "F Enter" / "F Exit" (gamepad X/□) → siyah ekran → iç sahne; çıkınca leylek kapının önünde, sırtı kapıya dönük. Kapının üstündeki simge Oturum 33'te noktaya çevrildi. Dış kapılar `Dunya` sahnesinde `Kapilar` altında: `StorkyEviKapisi` (The Grove), `FabrikaKapisi` (StorkWorks, Cradle Line Hall). Kod `Scripts/IcMekan/` (`KapiGecisi`, `IcMekanSahnesi`, `IcMekanGecisi`); çıkış kapılarını sahne kurucu koyar. İçeride uçulmaz, evde koşulmaz; kamera duvar dibinde yukarı kalkar; haritada binanın yeri görünür, haritadan ışınlanınca dışarı çıkılır. İç sahne oyunda 200 m yukarı taşınır (0 m ve altı su sayılıyor). Play'de ev ve fabrikaya girip çıkma denendi. **Safa deneyecek:** sıkışma düzeltmesi (`LeylekHareket.YerdeIlerle`, adım tıkanınca hız sıfırlanır) dış dünyadaki yürüyüşü de etkiler. Dışarı çıkarken editörde yaklaşık 0,9 sn'lik takılma siyah ekranın arkasında kalıyor.

**Hata bildirimi (Oturum 30; Safa: final sürümden önce kaldırılacak):** Test build'inde F4 / D-pad aşağı ile rapor (tür, not, leylek ve kamera konumu, bölge, durum, FPS, grafik kademesi, 640 px görüntü). Build'de exe yanındaki `HataNotlari/` (`Notlar.csv` `;` ayrılmış + `Goruntuler/`), editörde `Others/Storky-Others/HataNotlari/Editor/`. Gelen klasörler `Others/Storky-Others/HataNotlari/<kişi>/`'ye açılır; Unity'de `Storky/Dunya/Hata notlari` penceresi listeler, Git (sahne kamerası), Işınla (Play), Görüntü, tamam işareti (`Tamamlananlar.txt`). Kaldırırken: `HataBildirimi.cs`, `HataNotlariPenceresi.cs`, `Arayuz/HataBildirimi.uxml/.uss`, `Dunya` sahnesindeki `HataBildirimi` nesnesi, `Metinler`'deki `hata.*` ve `nasil.6` F4 satırı, `HaritaEkrani`, `AyarlarMenusu`, `LeylekHud`, `LeylekKamera`'daki `HataBildirimi` koşulları.

**Test build'i (Oturum 29):** Safa build aldı, birkaç kişiye denetecek. Geri bildirimler gelince toplanıp sıraya konur. Sonra: yerleşim düzeltmeleri (aşağıdaki ilk izlenim notları), model oturumu (yeni ağaçlar, ek modeller), su derinliği.

**Oturum 29 · İki ana ada dizildi (Safa test edecek).** South Villas kuralları bütün mahallelere, 10 parka ve doğaya uygulandı: `Kaynak/Dunya/BolgePlani.mjs` (kurallar), `BolgePlaniUygula.mjs` (Yerlestirme.json'a ve park patikalarını Yerlesim_Uretilen.json'a işler), `BolgePlaniCiz.mjs` (plan sayfası `Others/Storky-Others/BolgePlani/Oturum29/BolgePlani.html`). Sıra: `PlanCiz.mjs` → `VillaPlaniUygula.mjs` → `BolgePlaniUygula.mjs` → Blender `AraziUret`: `uret()` + `yolSeritleri()` + `disaAktar()` (yol şeritleri `uret(sadece=...)` ile üretilmez) → Unity: arazi içe aktar, `Prefablari kur`, Bolge dizici. 38 bölge sahnesi, ~41.000 parça; editörde Featherby doğuş noktasında ~105 FPS (boş dünyada ~265).
- Villa ve kuş evleri (parselli): South Villas düzeni; kuş evlerinde 0,63 ölçek (KusCit01, KusBahceKapisi01, KusPostaKutusu01, KusLamba01), arka bahçede kuş banyosu, sebze sırası, tünek ya da arı kovanı. Sıra evler (Old Town, Old Featherby, limanlar): her iki evde bir duvar feneri, kapı önünde saksı; dükkân önü eşyası ve sıra evlerin arka avlusu eski plandan kaldı.
- Parklar: çit, kemerli ve tabelalı girişler, halka patika, çeşme, oyun alanı (Villamar kumlu; Featherby'de kuş banyosu ve tünekler), çardak ve piknik, ağaç sırası, bank, lamba; ortası açık çim. Her park kendi sahnesi. Seabreeze Park elle planlı kaldı.
- Doğa eldeki ağaçlarla kaldı; kumsalda ve kıyının alçak yerinde palmiye dışı ağaç silindi. Oyuncak top ve oyun aletleri park dışından silindi; bank ve çöp kutusu yalnızca dükkân önü, meydan ve parkta.
- Ev numaraları (880 ev, `SV-12` biçimi): Oturum 33'te hepsi kaldırıldı; numara ileride ev tabelasıyla eklenecek (veri `Yerlesim_Uretilen.json`'da duruyor).
- Bilinen: dar parklarda (River Green) ağaç sırası yok, halka içinden geçen yolla kesişiyor; Crescent Green'de oyun alanı ortaya yakın. Ev altları düzlenmedi. RX 560 ve build denenmedi.

**Harita (Oturum 29, Safa test edecek):** Select / F3 ile açılır; sol çubuk ve D-pad nokta seçer, A ışınlar, R2/L2 yakınlaştırır, sağ çubuk kaydırır, B kapatır (fare: tekerlek, sürükle, tık). Eski ışınlanma listesinin yerini aldı; yayın build'inde kapalı. Resim ve noktalar güncel dizimden `node Kaynak/Dunya/HaritaCiz.mjs` ile üretilir (Edge ile PNG; `Textures/Harita`, `Arayuz/HaritaVeri.json`); dizim değişince yeniden çalıştırılır. Oyunda denendi: seçim, yakınlaştırma ve ışınlanma çalışıyor; harita açıkken bilgi yazısı ve stamina çubuğu gizli.

### Safa'nın iki ada testi · ilk izlenim (Oturum 29, yalnızca not; şimdi yapılmaz)

**Yerleşim düzeltmeleri**
- Bazı şeyler (ve bazı modeller) çok rastgele konmuş gibi.
- Bazı yerlerde sokak lambaları çok sık.
- Bazı meydanlar bomboş.
- Kale kapısına benzeyen bir model var; durduğu yer mantıksız.
- Çamaşır ipleri bazı yerlerde havada kalmış; direkli ip olmaz. Çamaşır ipi binaların arasında olur, böyle yerlerde olmaz.

**Çarpışma ve modeller**
- ✓ Denizdeki teknelere konunca suya düşülüyordu: balıkçı teknelerinde çarpışma yoktu, avcı teknesininki su seviyesinde düzdü. Oturum 29'da bütün teknelere görünüşlerinden çarpışma verildi (prefab kurucu); limandaki iki tekneye konma denendi. Avcı tekneleri (M9) deniz bölgesi dizilmediği için henüz oyunda yok.
- Bacalar: çarpışma Oturum 36'da modelden yeniden üretildi, bacalar katı.
- Ek modeller gerekecek; yeni ağaçlar da gerekiyor. **Ayrı bir model yapma oturumu gerekecek.**

**Arazi**
- Bazı yerlerde bozukluk var: üçgenler belli oluyor, yer yer taşmalar var.

**Su**
- Su dümdüz mavi, derinlik anlaşılmıyor. Deniz, nehir ve göllerde derinlik görünür olacak (sığda açık, derinde koyu, kıyıda geçiş). Sonra yapılacak.

**Leylek hareketi**
- ✓ Zıplama basma süresine bağlı (Oturum 29): kısa basış 0,58 m, basılı tutunca 2,40 m ölçüldü; tampon 0,5 m.
- ✓ Koşma 10 m/s; koşarak kalkışta hız yine 13,5'e çıkıyor (ölçüldü). Konma sınırı ve adrenalin eşiği 16 m/s (Oturum 29).
- ✓ Test build'i için (Oturum 29): Unity logosu kapalı, "Gamepad recommended" açılış ekranı (Oturum 42'de ana menüye taşındı), duraklatma menüsünde How to Play, geliştirme bilgisi kapalı başlar, harita normal build'de de açık (testSurumu). Build'i Safa alacak.
- ✓ Stamina göstergesi Zelda gibi küçük ve yuvarlak, Zelda görseline göre kalın ve içi dolu, leyleğin sol üstünde; kenarı düz çizgi; malzemeyi Safa seçti: çizgi film; renkler canlı; stamina yetmeyince kırmızı yanıp söner; adrenalin okları 2 kat kalın, canlı altın sarısı (Oturum 29). Diğer malzeme seçenekleri kodda duruyor (LeylekHud.malzeme).

**Önceki plan (Safa, Oturum 28 sonu):** Dünya planı Safa ile birlikte gözden geçirilir (aşağıdaki "Dünya planını toparlama" tablosu ve KARARLAR "Dünya"). Sonra **tek istekle iki ana adanın (Featherby ve Villamar) bütün bölge yerleşimleri bitirilir**: kurallar düşünüldü, yalnızca yerleşimler kaldı. Örnek ve kural kaynağı South Villas (`Kaynak/Dunya/VillaPlani.mjs`, `VillaPlaniUygula.mjs`, `VillaPlaniCiz.mjs`); `VillaPlani.mjs` şimdi yalnızca South Villas'ı biliyor, bütün bölgelere genellenecek. Her bölge Unity'de ayrı sahne (Bolge dizici); ajan oyunda kontrol eder.

**İLK İŞ · Dış dünyayı bitirmek (Safa, Oturum 26).** Karakterlerden önce dünya tamamlanır; iç mekânlar ve 6 uzak ada görünümü sonra. Sekiz aşamalı liste: `Others/Storky-Others/DunyaTamamlama/2026-12-13_DisDunya_Yapilacaklar.md`. Bu listedeki modellerde MODEL_STANDARDI'nın üçgen sınırı ve üretim yolu bağlayıcı değil; ölçek, yön, pivot, palet ve çarpışma kuralları geçerli.

- **Aşama 1–5 ve 7 üretildi; Safa modellerin hepsini kabul etti (Oturum 26). Unity'de hiçbiri yok.** Yeri `Others/Storky-Others/YeniVarliklar/`; hareketli parçalar, pivotlar ve yerleştirme notları `2026-12-13_OKUBENI.md` içinde. Seçim sayfası: `http://localhost:8765/?klasor=YeniVarliklar/_Secim`.
- **Dünya planı tamamlandı (Oturum 27).** Onaylı yerleşim `Kaynak/Dunya`'ya işlendi; Featherby 510, Villamar 370 ev. Her modelin yeri, yönü ve ölçeği hesaplandı: 391 model, 39.929 parça (`Yerlestirme.json`). Okuma kuralları, LOD listesi ve Unity sırası: [YERLESTIRME](YERLESTIRME.md). Görsel plan: [DunyaPlani](DunyaPlani/DunyaPlani.html) (tıklayınca büyür).
- **Arazi yeniden üretildi (Oturum 27).** İki ana ada yeni plana göre boyandı; 4 keşif adası, 5 adacık ve 40 kayalık da aynı temiz kesimli boyayla yapıldı. FBX'ler `Others/Storky-Others/Modeller/Begendim/Arazi/`. **Unity'ye alındı (Oturum 28):** 59 parça yerinde değişti; plandaki 3.749 noktada en büyük yükseklik farkı 0,73 m. Boş dünyada editörde, Yüksek kademe ve sınırsız FPS'te ~265 FPS.
- **Sahne boşaltıldı (Safa, Oturum 28):** `Yerlesim` grubundaki 9 eski yapı silindi (boş grup da kaldırıldı); arazi, deniz, bulutlar, termikler, Storky ve menü kaldı.
- **İlk dizme denemesi beğenilmedi, adalar yine boş (Safa, Oturum 28):** South Villas dizildi (3.014 parça), Safa gezdi, sahne silindi (git'te commit 90c1302'de duruyor). 431 model, 423 prefab ve dizme aracı Unity'de kalıyor. Genel harita ve dünya planı onaylı; **bölge içi plan ve arazi görünüşü yeniden ele alınacak.**
- **Bölge planı (Oturum 28):** İlk bölge **South Villas**. Önce yukarıdan çizilmiş plan sunulur (her ev, bahçe, ağaç, bank, lambanın yeri ve orada durma sebebi); Safa onaylarsa Unity’de dizilir, ajan oyunda kontrol eder, sonra Safa’ya sunulur. Villa sokağı: evlerde garaj yok, gerekmiyor; Amerikan banliyösünün diğer öğeleri (ön bahçe, kapıya yürüme yolu, kaldırım, sokak ağaçları, çit, posta kutusu, düzenli diziliş) dünyamıza uyduğu kadar benzetilir. Ardından kullanılacak modellerin elenmesi. **South Villas planı onaylandı ve Unity’de dizildi (Oturum 28):** `Scenes/Bolgeler/Villamar_SouthVillas.unity` (2.857 parça; plan sayfası `Others/Storky-Others/BolgePlani/SouthVillas_Plan.html`). Akış: `PlanCiz.mjs` → `VillaPlaniUygula.mjs` (planı `Yerlestirme.json`’a işler, park patikalarını `VillaPark.json`’dan `Yerlesim_Uretilen.json`’a ekler) → Bolge dizici. Park patikaları `Yerlesim.json`’a yazılmadı: yazılınca rastgele dizilim bütün adada kayıyor. Park patikaları ve oyun alanı kumu araziye işlendi (Villamar arazisi ve `Yol_Villamar` yeniden üretildi; kum `VillaPark.json`’daki `kum` alanından). Safa'nın testinden sonra **Seabreeze Park park kuralına göre yeniden planlandı ve dizildi** (216 parça: beyaz çit, pergola kemerli ve tabelalı girişler, çeşme, piknik alanı, çardak, 13 ağaç, 12 bank; plan `BolgePlani/SeabreezePark_Plan.html`). South Villas bölgesi toplam 2.949 parça. Safa yeni parkı oyunda görmedi.

### Safa'nın South Villas testi (Oturum 28, dizimden sonra)

Arazi ve yerleşim beğenildi. İstenenler:
- ✓ **Baca çarpışması:** Oturum 29'da bütün binalarda eklendi (kuş banyosu da).
- **Fıstık çamı (FistikCami01/02):** Gövde ortada kırık gibi kaymış, ağaç devrilecek gibi duruyor; model düzeltilecek.
- **Ağaç modelleri genel:** Biraz kötü ve az çeşitli; hepsi elden geçirilecek, tür ve biçim çeşitliliği artacak. Dünya planı toparlandıktan sonra model işi olarak konuşulur.
- ✓ **Park:** Seyrekti; KARARLAR "Parklar"a göre yeniden planlandı ve dizildi (Oturum 28).
- **Ev numaraları:** KARARLAR "Ev numaraları". **Tabelalar:** "Alınacak kararlar".
- **South Olives:** Safa ekinlerin yanındaki "orman gibi" alanı sordu: South Olives zeytinliği (165 zeytin ağacı, Wheat Field'ın batısında); onaylı dünya planında Villamar'ın zeytin kimliği için var. Ağaç modelleri işine dahil.

### Dünya planını toparlama (Safa, Oturum 28)

South Villas'ta onaylananlar ve istenen düzeltmeler bütün dünyanın kuralı oldu (KARARLAR: Bölge içi plan, Villa sokağı, Sokak eşyası, Parklar, Ev numaraları). `Yerlestirme.json` bu kurallardan önce üretildi; South Villas dışındaki her bölge yeniden planlanırken bu kurallara çekilir. Her bölge: çizim → Safa onayı → Unity → oyunda kontrol → Safa testi.

| Tür | Bölgeler | Yapılacak |
| --- | --- | --- |
| Villa mahallesi | Villamar: North Villas (65 ev), East Villas (26), Central Villas (18) | VillaPlani kuralları bölgeye genellenir (`VillaPlani.mjs` şimdi yalnızca South Villas'ı biliyor) |
| Eski merkez | Old Town (191 ev) | Sık ve dar sokak; villa kuralı uymaz, kendi planı |
| Liman ve meydan | Villamar Harbor, Fountain Square, Nonna's Corner, Fisherman's Corner | Bank, lamba ve tezgâh meydanda ve dükkân önünde |
| Park (10 kaldı) | Villamar: ✓ Seabreeze Park, Seagull Park, Old Town Gardens, Harbor Green, Fountain Gardens, Riverside Park, Crescent Green. Featherby: Tower Green, River Green, Grove Green, StorkWorks Garden | Park kuralı: sınır, kapı, tabela, dolu iç; örnek Seabreeze Park |
| Kuş mahallesi | Featherby: Old Featherby (212), Riverside (95), The Grove (66), Eastridge (66), Cliffside (29), South Gardens (26), Featherby Harbor (16) | Villa kuralları kuş ölçeğinde (kuş evleri ~0,63) |
| Doğa | Koru, zeytinlik, tarla, çayır | Ağaç modelleri yenilendikten sonra |

- Ev numaraları planla birlikte yazılır (`Yerlesim_Uretilen.json` evlerine numara alanı). Şimdilik basit numara; evlere ayrı numara tabelası sonra yapılacak (Safa, Oturum 29).
- **Sonra yapılacak (Safa, Oturum 29):** Parklar ve doğa alanları (koru, zeytinlik, tarla, çayır) için ayrı, yüksek bir çit modeli. Her alanda bir büyük giriş ve bir büyük çıkış kapısı; kapıların üstünde alanın adını yazan büyük tabela. Şimdiki dizimde eldeki çit ve kapılar kullanılır.
- Park ve patika eklemeleri `Yerlesim.json`'a yazılmaz (rastgele dizilim bütün adada kayar); üretilmiş dosyaya bölge betiğinden eklenir.

### Safa'nın South Villas notları (Oturum 28)

**Arazi ve yollar**
- Arazi yalnızca boya gibi duruyor, derinliği algılanmıyor; performanstan aşırı ödün vermeden güzel ve derinlikli bir arazi isteniyor.
- Leyleğin ayakları asfaltın içine giriyor; yuvarlanınca kanadı yolun altında kalıyor. Asfalt, çakıl, toprak bütün yolların üstüne basılabilmeli. **Sebep (ölçüldü):** beş `Yol_*` mesh'inin hiçbirinde çarpışma yok, araziden biraz yukarıda duran görüntüler.
- ✓ Asfaltta yol çizgisi yok. (Oturum 28: Villamar’da 6 m ve daha geniş asfalt yollara kesik orta çizgi eklendi; Featherby yolları taş döşeme.)

**Yerleşim: rastgele ve düzensiz**
- Kumsalda ağaçlar var. Ölçüm: South Villas'ta 3 m'den alçakta 61 yapraklı ağaç (Yaprak01–04).
- Ağaçlar (kirazlar dahil), banklar, sokak lambaları, kuş banyoları ve oyuncak toplar sebepsiz yerlerde. Ölçüm: 20 EskiTop01; sokağa konan 22 bankın hepsi ve 47 lambanın 34'ü en yakın evden 30 m'den uzakta.
- Park parka benzemiyor: açık alanda bir bank, salıncak ve kaydırak. Düzeni, sınırı ve tabelası olmalı.
- Amerikan tarzı ev düzeni istenen gibi olmamış; tam olarak neyin eksik olduğu Safa ile konuşulacak.
- Bölgeler için daha ayrıntılı ve özenli plan yapılacak; her parçanın orada durma sebebi olmalı.

**Modeller**
- Havuz: su yerine mavi boya var, derinliği yok. **Karar (Safa, Oturum 28):** şimdilik eldeki Havuz01 kullanılır; havuz modeli sonra suyu ve derinliği olan bir modelle değiştirilecek, değişince yerleştirilen bütün havuzlar yenisiyle değiştirilir. Kuş banyosu (KusBanyosu01/02): içinde su yok, üstüne konulamıyor (çarpışması yok).
- Havuz başındaki sandalyeler düz yemek sandalyesi (Sandalye01); yerine uygun değil.
- Model listesi gözden geçirilecek; Safa'ya göre birçoğu gereksiz.
- Tabelalara yazı konabilir (Safa). MODEL_STANDARDI bölüm 2 "okunur yazı yok" diyor; hangi tabelalar ve nasıl yapılacağı netleşince standart ve KARARLAR Safa onayıyla güncellenir.

**Diğer gözlemler (ajan):** Işınlanma noktalarında zemin, `DunyaPlani.json`'daki bölge yüksekliğinden yer yer çok alçak (Pine Ridge 1,6 / 45 m, Highland Meadow 5 / 40 m, East Villas 4 / 25 m); tek nokta ölçümü, arazi konuşmasında bakılacak.

### Arazi görünüşü uygulandı (Oturum 28)

Safa üç alanlı denemede **C**’yi seçti (KARARLAR "Arazi görünüşü"); bütün dünyaya uygulandı, deneme alanı ve F3’teki Terrain Test silindi.

- Bütün arazi ve yollar `Arazi` materyalini alır (palet + 6 sade zemin dokusu, `ZeminDoku.py`). Binalar ve ağaçlar `Dunya`’da kalır.
- 3D çim ve çiçek: `CimCizici` içe aktarırken her arazi parçasına takılır (kayalıklar hariç); uzaklaşan hücreler bellekten bırakılır.
- Tepeler (`AraziUret.py`): bölge türüne göre (doğa 9 m, zeytinlik 6 m, yerleşim 2,5 m, meydan ve liman düz); evden ve yoldan uzak açık alanlarda 8 m’ye kadar. Keşif adalarında hafif dalga (kanyon ve lagün hariç), adacık ve kayalıklar değişmedi. Yollar enine yatay, orta çizgi boyunca yumuşatılmış; 35° üstü yamaç toprak, 46° üstü kaya (nehir yamaçları hariç).
- Yollara çarpışma eklendi (leylek ayağı yola gömülmesin). Gölge Yüksek’te 4096; Orta ve Düşük grafik ayarları konuşmasında.
- Kontrol: 35 F3 noktasının hepsi 200 m içinde düz zemin buluyor. Ev altları henüz düzlenmedi; evler dizilirken yapılır.
- Denenmedi: oyunda gezinti (Safa test edecek), build, RX 560, hızlı uçarken çimin belirmesi.

### Safa'nın ada gezisi notları (Oturum 28)

**Önce · Arazi görünüşü (✓ Oturum 28’de C seçildi ve uygulandı)**
- Arazinin çıplak kalan yerleri kötü duruyor; Safa çim, doku, farklı materyal ya da adaları baştan üretmeyi soruyor. Ajanın önerisi: adaları baştan üretmeden, South Villas'ın 250 × 250 m'lik bir parçasında karşılaştırmalı deneme (tekrarlayan çizgi film dokusu + yakında 3D çim + daha belirgin yükselti + iyi gölge). Doku kullanmak KARARLAR "Arazi boyası" ve MODEL_STANDARDI bölüm 1, 2, 7 ile çelişir; Safa seçince güncellenir.
- Ölçüm: arazi parçaları 250 m'de yalnızca ~8–14 m yükseliyor (iki parçaya bakıldı); düz görünmesinin bir sebebi bu olabilir.

**Dünya tasarımı bittikten sonra (Safa; şimdi yapılmaz)**
- ✓ Koşma hızı 10 m/s (Oturum 29).
- ✓ Konma hızı sınırı 16 m/s (Oturum 29).
- En yüksek uçuş hızı artacak (şu an 30 m/s; KARARLAR ile birlikte konuşulacak).
- Termikte ileri hız kazanma yeniden düşünülecek (şu an termik hıza dokunmuyor).
- Kayıt ve checkpoint sistemi değişecek.
- Kıyıdan suya yürüyerek girilemiyor, leylek suyun kenarında duruyor; zıplayınca düşüyor. Sebep: `LeylekHareket.YerdeIlerle` suya giren adımı bilerek durduruyor. Nasıl olacağı Safa ile kararlaştırılacak.
- L3 + R3 Unity'nin Rendering Debugger ekranını açıyor; oyunda kapatılacak.
- Featherby'de dağa çıkan bir yol çok dik (Safa: sorun değil).

- **Dalga ve taşıma bandı (Safa, Oturum 27):** Dalga01 kalıyor; deniz düz, dalga yalnızca engel olarak sudan yükselir. Unity'de denize uymazsa deniz yüzeyinin kabarması denenecek. CradleConveyor01 (fabrikadan Kargo Sahası'na kundak taşıyan bant) kalıyor; ne olduğu anlaşılsın diye Unity'de üstünde kundaklar ilerlesin.
- **Sade kalan modeller (Oturum 27 görüntülerinde):** Barn01, GrainShed01, DepotShed01 ve BeachKiosk01'in arkası yakından boş duvar gibi; istenirse ayrıntı eklenir.
- **Açık konu:** Eski evler yeni binaların yanında sade duruyor. Kabul edildikleri için yalnızca istenen düzeltmeler yapıldı; örnek sokakta Safa ile bakılacak.

**Karakterler (Oturum 32):** Liste, standart, iskelet, klipler ve sıra onaylandı: [KARAKTERLER](KARAKTERLER.md). Sıradaki: stil görseli, `Pip01`, `HamakBaba01`. Model model eski istekler `Others/Storky-Others/2026-12-12_Model_Geri_Bildirim.md`'de.
- **Leylek kadrosu Unity'de (Oturum 32; Safa onayladı):** `Omar01`, `Simone01`, `Janice01`, `Mufettis01`, `RakipKurye01`, `LeylekIsci01–03` (gri, beyaz, krem), `Percy01`. 4.048–4.466 üçgen, tek materyal, Storky'nin iskeleti. Prefab'lar `Prefabs/Karakterler/`, davranış `LeylekNpc` (Bekleme, Konusma, Calisma, Sevinc; göz kırpma ve ara hareketler). Yeni klipler: `Konusma`, `Selam`, `Sevinc`, `TuyDuzeltme`, `GagaTakirdatma`, `Calisma` (toplam 27).
- Sahnede hiç karakter yok; dizim sonra (Safa, Oturum 32). Dizilirken karakterler ayrı bir bölge sahnesine konur (`DunyaDizici` bölge sahnesini yeniden dizerken içini sildiği için bölge sahnesinin içine konmaz). İşçilerin yeri Cargo Yard. Omar, Janice ve Simoné'nin yeri fabrika içi; sahne hazır (`FabrikaIc`), dizim bekliyor. Müfettiş, kurye ve Percy görevleriyle yerleşir.
- Denenmedi: karakterlerle konuşma (konuşma kodu yok; etkileşim yalnızca kapılarda), kadronun FPS'e etkisi. Önizleme ve video: `Others/Storky-Others/Varliklar/Leylekler/`.

1. ✓ Unity'den silindi (Safa, Oturum 25): `Inceleme` klasörü ve grubu; beğenilmeyen BelediyeBinasi01, CanKulesi01, KusAniti01, KusPostaKutusu01; eski boyalı BalikKovasi01, BatikTekne01, KusBanyosu01, KemerKaya01 (modeller ve prefab'lar). Bu son dördü `Modeller/Begendim`de (ölçüldü: BalikKovasi01 ve KemerKaya01'in boyası silinenle aynı, diğer ikisininki yeni); Unity'ye alınmaları Safa'ya sorulacak. Boş kalan yerler (konum; Y dönüşü): Town Hall (2696, 19.36, 62; 270), Bell Tower (2995, 59.78, 262; 0), Arch Rock (-3150, 47.38, -1290; 280).
2. ✓ Modeller tek klasörde toplandı (Safa, Oturum 25): `Others/Storky-Others/Modeller/` içinde `Begendim` (96 model + `Arazi`), `Begenmedim` (gördüğü sürümle), `KararAlinmadi/2026-12-09` ve `/2026-12-11`. Her model FBX + önizleme; model başına klasör yok. Dosyalar kopyadır, kaynaklar `Varliklar`, `Boyali`, `Varliklar2_Boyali` içinde kalır.
3. ✓ Safa bütün modellere baktı (Oturum 25). **Güncel kararlar aşağıda "Modeller" başlığında;** daha eski notlarla çelişirse o geçerlidir. Sıra:
   - İki ana adanın onaylanan örnekteki gibi boyanması (yöntem `AraziUret.py`'ye taşınır) ve hız ölçümü.
   - Hareket ve efektler: [KARAKTERLER](KARAKTERLER.md) bölüm 3'teki iki liste de yapılacak (Safa onayladı).
   - Dosyaların `Modeller/` içinde kararlara göre taşınması. Unity'ye modeller yalnızca `Begendim`den alınır; Unity'deki yeni boyalı modellerden "eskisi" seçilenler değiştirilir.
   - Düzeltmeler, sonra yeniden yapılacaklar. Karakterler (Storky hariç hepsi sıfırdan) ayrı konuşulur.
   - **Henüz hiç yapılmamış modeller (tahmin ~45–60 parça, Oturum 25):** leylek karakter parçaları (Simoné şapka ve monokl, Janice saç, Omar baret, müfettiş, rakip kurye, Pip şapkası); yavru kuş (Kites in the Trees); iç mekân kabukları (Storky'nin evi, Cradle Line salonu, müdür ofisi); küçük kaya ve kıyı taşları, basamak, istinat duvarı, kaldırım, pergola, rıhtım parçaları, ahşap yürüyüş yolu; asma, buğday, bostan bitkileri; Lucia'nın tablosu ve şövalesi, madalya; 6 uzak ada vekili.
   - Üçgen bütçesi daha iyi görünüm için model bazında biraz aşılabilir (Safa). MODEL_STANDARDI Oturum 33'te dünyadaki gerçek modellere göre yeniden yazıldı (Safa ajana bıraktı).

**Dünyayı tamamlama (Safa, Oturum 24):** Dünyada eksik kalan bütün modeller fazlara bölünerek yapılacak; her faz ayrı oturum, Safa'nın "başla" komutuyla. Yol planı ve ilerleme `Others/Storky-Others/DunyaTamamlama/` (`2026-12-11_YolPlani.md`, `Ilerleme.md`); teslimler faz klasörlerinde. Sıra: 1 Villamar kiti ve evleri, 2 Featherby kuş kiti, evleri ve karakter evleri, 3 fabrika kompleksi ve Featherby limanı, 4 Villamar özel yapıları, 5 ağaç ve bitki, 6 keşif adaları ve arazi eklemeleri (kanyon, lagün, surlar), 7 kıyı, yol, sokak dekoru ve tekneler, 8 oynanış nesneleri, 9 uzak ada vekilleri. Faz 0 NPC'lerdir (`2026-12-11_NPC_Kurgu.md`). Unity'de yerleştirme ayrı iş (Unity açılınca, `Yerlesim_Uretilen.json`'dan dizen betik yazılacak). **Oturum 23'te üretilen ve düzeltilen modeller şimdilik yapılmış sayılıyor (Safa); onlara sonra ayrıca daha net bakılacak** (aşağıdaki "Bekleyen testler").

**Oturum 24 sonucu:** Faz 0–8 üretildi: 245 model (`DunyaTamamlama/Faz1–Faz8`, her fazda `_Toplu.png`) ve 19 NPC. Safa baktı (Oturum 25): NPC'lerin hiçbiri kullanılmayacak, diğerlerinin kararı "Modeller" başlığında. Hiçbiri Unity'de değil. 11 adlı insan palete boyalı ve Meshy iskeletli (24 kemik); 8 kuş palete boyalı ve Blender'da iskeletli (23 kemik, leylekle aynı adlar; Bekleme, Yurume, KanatCirpma, Konusma; göz kırpma yok). Yürüme ve koşma klibi yalnızca Lucia01'e indirildi. NPC klipleri yalnızca durağan karelerle kontrol edildi, oynatılmadı. Faz 6 arazisi (kanyon, lagün, Rookstone yaylası) zaten vardı. Kalan: onay, Unity'ye aktarım, `Yerlesim_Uretilen.json`'dan dizim, sonra Faz 9. Meshy'de ~4 kalıcı kredi kaldı (hesaplanan). Betikler: `Kaynak/Blender/` EvKiti, VillamarEvleri, KusEvleri, OzelYapilar, AgacKiti, Dekorlar; NPC betikleri `Others/Storky-Others/Varliklar/2026-12-11_{NpcPaleteBoya,NpcIskeletAktar,KusIskelet}.py`.

**Önce (Oturum 23):** Safa modellere geri bildirimini verdi (Oturum 23); model model sorunlar `Others/Storky-Others/2026-12-08_Model_Duzeltme_Notlari.md` içinde, inceleme sahnesi `Others/Storky-Others/2026-12-08_Meshy_Liste1_Liste2_Inceleme.blend` (modeller 10 kat büyük, isimli). Palet genişletildi (Oturum 23; MODEL_STANDARDI bölüm 7, kaynak `Kaynak/Blender/PaletUret.py`, etiketli görünüm `Others/Storky-Others/Paletler/2026-12-09_Paletler_Etiketli.png`); Safa renklere bakıp değiştirmek istediklerini söyleyebilir. 139 model yeni palete göre yeniden boyandı (Oturum 23: insanlara ten, hayvanlara kendi renkleri, makinelere pirinç ve bakır, sepetlere hasır, meyve-sebzeye kendi satırı, mermer, kumtaşı, kızıl ve gri ahşap; betik `Others/Storky-Others/Paletler/2026-12-09_YenidenBoya.py`, eski boyalılar `Arsiv/2026-12-07_Boyali_Eski/`); not dosyası öncelik sırasıyla düzenlendi. Sıra: (1) modelleri düzelt: kötü pencereler, içi görünen binalar kapatılır, simge yapılar plandaki tabana göre büyütülür, ortak meyve-sebze seti, insanların boyaması (ten rengi, taşmalar) ve sonra insan modelleri genel elden geçirilir, (2) dünyaya yerleştir. Oturum 23'te düzeltilen modeller Unity'ye alındı ve yeri belli simge yapılar dizildi; Safa'nın onayı bekleniyor (Bekleyen testler). Animasyon ve ek iş gerektiren modeller için Blender listesi: `Others/Storky-Others/Istekler/2026-12-07_Props_Blender_Listesi.md`.

0. **Unity açılınca yapılacaklar (Safa, Oturum 22; kararlar KARARLAR'da):** (a) ✓ Termikler kuruldu (Oturum 23). (b) Yükseklik tavanı kaldırılacak: A'nın 120 m'den sonra zayıflaması ve 150 m'de kesilmesi kodda varsa silinecek. (c) Kanadın hızlıyken daha az yükseltmesi kaldırılacak (şimdi 14 m/s'ye kadar +7 m, 30'da +5 m; artık her hızda aynı). (d) Kanat vuruşunun verdiği yükseklik artırılacak; ne kadar olacağı Safa ile denenecek. (e) ✓ 40 kayalık (Oturum 23). (f) Yerleşim planı: yollar, alan boyaları ve yeri belli simge yapılar yapıldı (Oturum 23); evler, ağaçlar, köprüler, iskeleler, ek binalar ve oyun noktalarının modelleri hazır (Oturum 24); onaydan sonra `Kaynak/Dunya/Yerlesim_Uretilen.json`'dan yerleştirilecek. Rookstone surları model olarak (Faz 6) konacak.
1. **Storky'de kalan sorunlar (Safa, Oturum 17):** Safa "başka sorunlar da var" dedi; kanat, koşma, yürüme, kamera, kapaklanma ve inişte kayma düzeltildi, Oturum 18'de kapaklanma sonrası bozulma, keskin dönüş ve kamera gecikmesi de düzeltildi; ayrıntılı polish ileride (Safa). Seçim sayfasındaki yürüme ve kapaklanma videoları eski (istenirse yenilenir). Kullanılmayan `LeylekGorunus.cs` istenirse silinir. Sonra B grubu animasyonlar (KARARLAR Genel "Leylek animasyonları").
2. **Hız ve yükseklik dönüşümü (Safa, Oturum 18):** Hızlıyken burun yukarı kaldırılınca leylek yükseliyor ama aşırı hız kaybediyor; yükseklik kazancı yeterli, sorun hız kaybı. Hız ↔ yükseklik dönüşümü düzeltilecek: hızın tamamı yüksekliğe dönüşmemeli (iyi olmuyor) ve kanat çırpma gereksiz hale gelmemeli. İlgili kod: `LeylekHareket.UcusGuncelle` (`hiz -= yercekimi * sinP`, sürüklenme, yavaş süzülme); eski ölçüm: 18 → 12 m/s yavaşlarken ~13 m kazanılır (g = 6).
3. **Derinlik algısı (Safa, Oturum 16):** Zeminde ve suda derinlik algısı düzeltilmeli (yükseklik ve uzaklık zor seziliyor). Olası yollar: leyleğin yere ve suya düşen gölgesi / iniş noktası işareti, su derinlik renginin ve kıyı köpüğünün belirginleşmesi, mesafe sisi ve SSAO ayarı, zeminde ayrıntı nesneleri. Safa ile seçilecek.
4. **Uçuş ayarı 12 (Oturum 16; Safa denedi, iyi; Oturum 37):** Air Roll basılıyken 45°, bırakınca düz; dönüş 45 / 135°/sn; stall ve yavaş süzülme (asılı kalma yok); hız kaybı yarıya; kanat vuruşunda ve sonraki 0,5 sn'de alçalma yok; zıplama tamponu 2 katı. Ayrıntı ve sayılar aşağıdaki "Uçuş ayarı 12" notunda. Beğenilmeyen KARARLAR'da düzeltilir.
5. Doğal süs: ağaç, kaya, çalı, çimen öbeği ve çiçek nesneleri (arazi yakından ancak bunlarla zenginleşir). Öncesinde uzak ada vekilleri önerildi (bekleyen testlerdeki uzak ayrıntı notu).

## Modeller

**Dosyalar ayrıldı (Oturum 27):** kullanılacak 431 modelin tek sürümü, Storky ve arazi `Others/Storky-Others/Modeller/Begendim/` içinde (`<Ad>.fbx` + `_Onizleme.png`). Elenenler ve eski sürümler `Begenmedim/`de; Unity'de dizme bitip Safa onaylayınca silinebilir. Taşıma kaydı `Arsiv/2026-12-14_TasimaKaydi.txt`. Aşağıdaki listeler kararların geçmişidir; hangi dosyanın kullanılacağını `Kaynak/Dunya/ModelKatalog.json` söyler.

Safa ilk incelemeyi bitirdi (Oturum 25). **Oturum 26:** Aşağıdaki "Düzeltilecek" ve "Yeniden yapılacak" listelerinden dış dünyaya ait olanlar yapıldı ve Safa kabul etti (`YeniVarliklar/`). YelkenliKus01 de yeniden yapıldı. İç mekân işine kalanlar (Caydanlik01 kulpu, MudurMasasi01 sandalye boşluğu, BesikMakinesi01 hareketi, CalarSaat01) `Others/Storky-Others/IcMekanPlani.md`'de; Gramofon01 yapılmayacak (isteğe bağlı, Safa, Oturum 30). Unity efekti olacak: BuharHalkasi01. Kopyası ve taşıma kuralları: `Others/Storky-Others/Modeller/MODEL_TAKIP.md`.

### Kullanılacak (Safa, 2026-12-12)

**2026-12-09 ve öncesi:** Beğendim'de olup aşağıda adı geçmeyenler aynen kalır.
- **Eskisi kullanılacak (21):** KabakYigini01, KabakYigini02, KarpuzYigini01, KarpuzYigini02, MeyveKasasi01, MeyveKasasi02, Palmiye04, PiknikSepeti01, SebzeSepeti01, Yelkenli01, DenizKabugu02, SamanBalyasi01, SamanBalyasi02, Tuba01, HalatRulosu01, HalatRulosu02, ZeytinKupu02, KaktusSaksisi01, KaktusSaksisi02, Gardirop01, DomatesSaksisi02
- **Yenisi kullanılacak (27):** DondurmaArabasi01, ElArabasi01, KumKalesi02, PiknikSepeti02, PipKupasi01, TasFirin01, AgYigini01, AgYigini02, PeynirYigini02, ZeytinKupu01, Mandolin01, Mandolin02, DomatesSaksisi01, Kitaplik01, SarmaMakinesi01, BesikMakinesi01, BuharMotoru01, DevrikKutuk01, EkmekSepeti01, EkmekSepeti02, EskiSandik01, KumandaPaneli01, MeyveArabasi01, PazarCardagi01, SebzeSepeti02, YasliZeytin01, SokakSaati01
- **İkisi de kullanılacak (3):** KuruAgac01, BatikTekne01, KusBanyosu01. Eskisi 01 adını korur, yenisi 02 olur.
- **Safa "sen seç" dedi, Claude seçti:** yenisi MudurKoltugu01, DisliMakine01, DuvarCesmesi01 (pirinç ve kızıl ahşap, seçilen makinelere ve müdür masasına uyuyor); eskisi IstakozKapani01, IstakozKapani02, Yatak01 (seçilen eski halat ve gardırop tonuna uyuyor).
- **Aynı işi görenlerde eskiler:** DaisyTeknesi01, KaleKapisi01, BalikciTeknesi01, BalikciTeknesi02.

**2026-12-11:**
- **Evler (108):** Villamar 60 ve Featherby 48, bütün renkleriyle kabul.
- **Diğer (94):** Agav01, AhsapKopru01, Aycicegi01, BahceCali01, BahceKapisi01, BalonKirmizi01, BalonMavi01, BalonSari01, Barn01, Bastion01, Bastion02, BayrakDirek01, BeachKiosk01, Begonvil01, BoilerHouse01, BuyukAgac01, BuyukAgac02, Cali01, Cali02, Cam01, Cam02, Cam03, CamasirIpi01, Cardak01, CimenObek01, CimenObek02, CitAhsap01, CitBeyaz01, CradleConveyor01, DegirmenKanat01, DepotShed01, DuvarFeneri01, EchoRock01, EchoRock02, FishHall01, FishMarket01, FistikCami01, FistikCami02, GrainShed01, HarborMaster01, HarborOffice01, Incir01, Iskele34x5, Iskele40x5, Iskele42x5, Iskele52x5, Iskele60x6, Kamis01, KucukAgac01, KuruCali01, KuruCali02, LonePalm01, MantarPano01, Masa01, MayorsHouse01, Mektup01, Merdiven01, MillersHouse01, NetLoft01, Nilufer01, OliveFarm01, Palmiye01, Palmiye02, Palmiye03, PipeBridge01, Samandira01, Sandalye01, Selvi01, Selvi02, Selvi03, Semsiye01, Silo01, Sise01, SokakLambasi01, StaffLounge01, SurDuvari01, SurDuvari02_Yikik, SusIpi01, SwaddleStore01, Tabela01, TasDuvar01, TasKopru01, Tente01, TimmysHouse01, Ucurtma01, Yaprak01, Yaprak02, Yaprak03, Yaprak04, YelkenliKus01, YonDirek01, Zeytin01, Zeytin02, Zeytin03. (Safa: "değinmediklerimi kabul ettim varsay.")
- **Arazi (59):** Kabul; yalnızca Villamar ve Featherby'nin boyası yenilenecek.

### Düzeltilecek (model kabul, küçük iş)

| Model | Yapılacak |
| --- | --- |
| Pencereli binalar (evlerin çoğu, HeadOffice01, MayorsHouse01 ve benzerleri) | Claude buldu: cam yüzeylerin yönü ters; arka yüzü çizmeyen materyalde camlar beyaz görünür. Yapılar kapalı, içleri görünmüyor. Bütün binalarda taranıp düzeltilecek |
| Evlerin kapı ve balkon saksıları | Çiçekler pembe, sarı kutu gibi; saksı olduğu anlaşılacak biçimde yenilenecek |
| Elma01, Portakal01, Limon01, Kiraz01, Nar01, CicekObekBeyaz01, CicekObekKirmizi01, CicekObekMor01, CicekObekSari01, Lavanta01, Kaktus01 | Meyve ve çiçekler küp; yuvarlak meyve ve gerçek çiçek biçimi yapılacak |
| CicekKasasi01 | Üstündeki küp çiçekler değişecek |
| Villamar ve Featherby arazisi | Örnekteki gibi yeniden boyanacak (onaylandı) |
| HeadOffice01 | Saatin akrebi merkeze bağlı değil |
| HammockHouse01 | Önündeki hamak hamağa benzemiyor; düzeltilmiş Hamak01 konacak |
| Hamak01 | Güzel; kumaşı direklere bağlayan ip eklenecek |
| LifeguardTower01 | Merdivenin yan dikmeleri yok, basamaklar havada |
| Bank01 | Sırtlığı havada; destek eklenecek |
| PipBayragi01 | Yıldız kaldırılacak. Bayraklarda sembol yok kuralı Oturum 33'te değişti (basit insan ve kuş simgesi konabilir) |
| ✓ Caydanlik01 | Kulp kalınlaştı (Oturum 31) |
| Korkuluk01 | Şapkası biraz aşağı inecek |
| ✓ MudurMasasi01 | Diz boşluğu açıldı (Oturum 31) |
| DaisyTeknesi01 | Büyütülecek: şimdi 5,6 m, planda 18 × 6 m |
| BesikMakinesi01 | Hareket edecek (Safa onayladı). Model uygun: çark, volan, bant şeritleri ve kundaklar zaten ayrı parçalar; ayrı nesne yapılıp Unity'de döndürülecek, iskelet gerekmez |
| KusAniti01 · KusPostaKutusu01 · PeynirYigini01 | Boyanacak · havadaki mektup silinecek · hafif bozukluk düzeltilecek |

### Yeniden yapılacak

- **2026-12-11 (16):** AvciTekne01, MavnaKus01, SandalKus01, SandalKus02, CopKutusu01, Fici01, Koli01, Kova01, Palet01, TeslimatPanosu01, Kartpostal01, BuharHalkasi01, Dalga01, AdresBalik01, AdresCan01, AdresSaksi01
  - Fici01: ağzı açık olacak. CopKutusu01: ağzı açık, çöp kutusu olduğu belli olacak. Koli01: üstündeki bant, banta benzeyecek. Kova01: tutacağı mantıklı olacak. BuharHalkasi01: gerçekten buhar gibi görünecek (Unity efekti önerilir). TeslimatPanosu01: üst parçası havada durmayacak. Kartpostal01: yazmasa da kartpostal olduğu anlaşılacak. Adres eşyaları: ne oldukları anlaşılmıyor.
- **Önceki (7):** BelediyeBinasi01, CanKulesi01, Gramofon01, CalarSaat01 ("Saat 01" buydu), MeyveTezgahi01, SulamaKabi01, SulamaKabi02
- **Bütün karakterler:** Storky hariç hepsi sıfırdan. Eldekilerin hiçbiri oyuna girmeyecek: 2026-12-11'deki 19 NPC, 2026-12-09'daki 9 canlı (Baykus01, Ibibik01, InsanCocuk01, InsanErkek01, InsanKadin01, Keci01, Ordek01, OrdekYavrusu01, Serce01) ve önceden beğenilen Kaz01, Kedi01, Marti01, Yengec01. İskelet ve animasyonla birlikte konuşulacak (**Claude hatırlatacak**).
  - Dikkat edilecekler: gözler yerinde ve görünür; boya taşmasın (kazın gagası); yüz yüzeyleri kaymasın; kanatlar yeterli boyda; kötü boya modeli ucuz gösteriyor; Pip'in kırmızı şapkası hikâyeden.

### Kullanılmayacak

InnerArch01, TheDaisy01, BalikciTekne01, BalikciTekne02, Bisiklet01, Sandik01, DenizKabugu01, ZeytinSepeti01, ZeytinSepeti02, GecisHalkasi01 (parkur halkaları sonra düşünülecek), KonmaHalkasi01, ProjektorKonisi01 (efekt olacak).
- Bisiklet yeniden yapılmayacak; adres eşyaları listesinden de çıkar. Sandik01 yerine EskiSandik01. Zeytin sepetleri hikâye ve görevlerde geçmiyor, şart değil.

### Safa'nın cevabı bekleniyor

Yok. Karakter standardı onaylandı (Oturum 32): [KARAKTERLER](KARAKTERLER.md); MODEL_STANDARDI bölüm 4, 8 ve 13 buna göre düzeltildi.

### Yerleşim ve teknik notlar

- **Arazi boyası, konma işareti ve avcı projektörü (Safa onayladı):** KARARLAR'da. KonmaHalkasi01 ve ProjektorKonisi01 modelleri kullanılmaz, ikisi de Unity efekti olur. Arazi örneğinin betiği: `Others/Storky-Others/2026-12-12_AraziBoya_Ornek.py`.
- **Hareket ve efekt isteyen modeller:** `docs/KARAKTERLER.md` bölüm 3.
- **Meyve seti (Safa onayladı):** Seçilen eski kasa ve sepetler aynen kalır; set yeni MeyveTezgahi01, MeyveArabasi01 ve meyve ağaçlarında kullanılır.
- **FishHall01:** Yapı ve boş tezgâhlar; balık kasası ve tezgâhı (BalikKasasi01–02, BalikTezgahi01) Unity'de, balıkçı yeni karakterlerle eklenir.
- **Cardak01:** Altı boş kalmayacak; Bank01 veya Masa01 + Sandalye01 konur.
- **Binaların gri alt kısmı:** Eğimli arazide boşluk kalmasın diye toprağa gömülen temel.
- **Su (kuş banyosu, duvar çeşmeleri):** Fizik yok; su Blender'da ayrı parça, hareketi Unity'de.
- **Buhar motoru:** Buhar çıkış borusu ve Unity'de buhar efekti önerilir.
- **YelkenliKus01:** Beğenilmeyen SandalKus ve MavnaKus ile aynı yoldan yapıldı; Safa değinmediği için kabul sayıldı, yeniden bakılacak.

## Alınacak kararlar

Geçici liste; karar değildir. Safa onaylayınca madde [KARARLAR](KARARLAR.md)'a taşınır ve buradan silinir.

- **Oturum 41 (öneri: test beğenilirse evet):** Ana menü, duraklatmadan ana menüye dönüş ve yeni çizim mesafeleri KARARLAR'a yazılsın mı?
- **Keşif adaları (öneriler, Oturum 40; Safa karar verecek):** ada başına 3 kartpostal yerine dünyada 50 gizli kartpostal · M3'e kadar adalara geçişin nasıl kapanacağı (deniz geçiş izni ya da engel yok) · Canyon Rally rakibi Baby Basket kuryesi · Fort Ghost görevini iskeledeki martı verir · kedi ve keçi olmayınca *Sleepy Biscotti* ile *Bella the Goat* ne olacak.
- **Eski evler:** Sade duran eski evler yeni binaların yanında kalsın mı, zenginleştirilsin mi? Safa Unity'de bakacak.
- **Model klasör düzeni (Oturum 25'te kuruldu):** `Modeller/{Begendim, Begenmedim, KararAlinmadi/<tarih>}` → Unity. MODEL_STANDARDI'na yazıldı (Oturum 33); KARARLAR "Others klasörü" satırına ve `model-hatti` tarifine işlenmesi Safa'ya sorulur.
- **Dolaşan canlılar:** Türler, yerler ve başlangıç sayıları KARAKTERLER bölüm 1d'de; gece sokaklar boş (Oturum 32). Konuşulacak: Storky'ye tepki verecekler mi.
- **Karakter ayrıntıları:** Kanatların jest için kullanımı.
- **Hikâyede açık kalanlar (Oturum 21, HIKAYE'de "❓ Açık"):** Canyon Rally'deki rakip (öneri: Baby Basket kuryesi).
- **Açık konular:** Dalga uyarısının biçimi, parkur görevleri ve parkur checkpoint'leri.
- **Kuş Adası kapı ve ev oranı gözden geçirilecek (Safa, Oturum 15):** KARARLAR "Kuş Adası ölçeği" ve standart bölüm 3: kuş evleri insan evlerinin ~0,63 katı (kapı ~1,3 × 0,6 m, insan kapısı 2,1 × 0,9 m). İnsan evi Amerikan tarzı bahçeli ev boyunda (taban ~14 × 11 m, iki kat, mahya ~8 m); 0,63 ile kuş evi ~8,8 × 6,9 m taban, mahya ~5 m olur. Oranın ve kapı ölçülerinin hâlâ istenen gibi olup olmadığı birlikte yeniden bakılacak. Oturum 22'deki yerleşim planı bu standart ölçülerle çizildi.
- **Ev numarasının yeri:** Biçim karar oldu (KARARLAR "Ev numaraları"). Numara nerede görünecek: öneri posta kutusunda ve kapının yanında küçük levhada; teslimat hedefi ve harita bu numarayı kullanır.
- **Tabelalar (Safa, Oturum 28; sonra düşünülecek):** Dükkânlara ve ev dışındaki yapılara (kafe, fırın, balıkçı, liman ofisi...) kendi tabelası. Yazılı mı simgeli mi olacağı MODEL_STANDARDI bölüm 2'deki "okunur yazı yok" kuralıyla birlikte konuşulacak.
- **Mini oyunlar:** Kesin değil; yapım aşamasında yeniden düşünülecek, öneriler o zamana kadar kalır (Safa, Oturum 40).
- **Hobi bahçesi çiti (Oturum 38, Safa cevaplamadı):** KARARLAR'da demir çit ve kemer yazıyor; dünyada şu an ahşap çit ve 2 çitlik boşluk var. Öneri: ahşap kalsın, demir çit yalnızca parklarda. T'den önce sorulacak.

## Bekleyen testler

**Oturum 42 (Safa test edecek):**
1. Ev ve fabrika pencerelerinden manzara, yürürken
2. Fabrikanın yeni içi (beğenilirse model `Begendim`e)
3. Baca dumanı; fabrikanın kapısına uçarak konma (bayraklar çekildi)
4. Ana menüde gamepad simgesinin boyu ve yeri
5. Unity'de FPS düzeldi mi

**Oturum 41 (Safa test edecek):**
1. Ana menü ve duraklatmadaki Main Menu düğmesi: build'de ve fareyle
2. Adalar arasında uçuş: uzak bölge, küçük eşya, ağaç ve buğday geçişleri göze batıyor mu
3. RX 560'lı masaüstünde FPS

**Oturum 38 · Y (Safa test edecek):**
1. Market Street ve kale kapısı (Old Town)
2. South Gardens: ayçiçeği ve sebze tarlalarının çiti, kumsal
3. South Villas: buğday tarlasının çiti
4. Seyir terasları (North Lookout, Cove Lookout ve ötekiler) ve yeniden çizilen yollar
5. Reedmarsh tahta yolu
6. Kayalıklara uçarak konma (ajan yalnızca yukarıdan bırakarak denedi)
7. The Lighthouse camları; fabrika kapısının etkileşim noktası; baca dumanı

- **Oturum 37 · M adımından kalan:** deniz feneri, buğday ve ayçiçeği tarlaları (Safa Oturum 38'de değinmedi).
- **Oturum 32 (Safa deneyecek):** eve ve fabrikaya birkaç kez girip çıkma; dışarıda duvar ve çit diplerinde yürüme (aynı düzeltme); gamepad ile giriş-çıkış; etkileşim noktası ve kola göre tuş (Oturum 33).
- **Oturum 29:** test edenlerin geri bildirimi; tekneye konma, değişken zıplama, koşma 10 m/s, konma sınırı 16, yeni stamina göstergesi ve How to Play Safa'nın elinde.
- **Dünya aktarımı (Oturum 23):** Unity'de uçarak zemin renklerine, yollara ve simge yapıların yerine bakılacak.
- Doğrulanmamış şüphe (Oturum 18): termikte ileri hız `yavasBurunAcisi` yüzünden kendiliğinden artıyor olabilir. Rüzgâr çizgilerinin ayarı polish olarak sonra.
- Yeni bulutlar oyunda uçarak görülecek (boy, yükseklik, sıklık).
- **Uzak bulutlar (Safa, Oturum 16):** Çok uzaktaki bulutlar da çiziliyor (6 km, sade hâlleri yok). Nesnelerin uzak ayrıntısı Oturum 41'de çözüldü.
- Kayalık yüzeylerine konma ve su sıyırma elle denenecek; su damlacıkları ajan tarafından görülemedi (kamera görüntüsü arayüzü içermiyor), yalnızca hatasız çalıştığı ölçüldü.
- Klavyedeki takılma (sonraya): Safa build alıp deneyecek; bilgi yazısındaki (F2) kare süresi satırı yardımcı olur.
- Mesh LOD geçişleri normal uçuş hızında (12–18 m/s) izlenecek; arazi parça sınırlarında çatlak olmadığına bakılacak.
- Ayarlar menüsü: VSync ve FPS sınırı build'de görülecek (menüyü Safa denedi, iyi; Oturum 37).
- Orta ve Düşük ayarda deniz, sis ve faset görünümü RX 560'ta denenecek.
- Nehirler oyunda uçarak görülecek.
- `kasif` ilk gerçek işte denenecek (`kodcu` Oturum 11'de, `usta` Oturum 13'te çalıştı).

## Sonraki oturum için notlar

- **Oturum 29 değişiklikleri:** Koşma 10, koşarak kalkış 13,5 (`kosarakKalkisHizi`), konma sınırı 16, zıplama 9,9 m/s ve erken bırakınca 4,95'e kesilir (`ziplamaKesmeHizi`), tampon 0,5 m; aşağıdaki eski uçuş ayarı notlarındaki bu değerler geçersiz. Stamina göstergesi `LeylekHud` (malzeme seçimi `malzeme`, Toon), yetmeyen hareket `LeylekStamina.SonYetersizZaman`. How to Play metinleri `Metinler` `nasil.*`. Harita `HaritaEkrani`, son sürümde `testSurumu` kapatılır.
- **Ayarlar menüsü (Oturum 28):** Esc / Start ile açılır; sahnede `AyarlarMenusu` nesnesi, görünüm `Assets/_Game/Arayuz/`, kod `Scripts/Arayuz/`. `OyunAyarlari` VSync ve FPS sınırını uygular ve kaydeder (PlayerPrefs); `Tuslar` değiştirilebilir tuşlardır, oyun kodu tuşu buradan okur; `Metinler` metin tablosudur. Play'de seçilen VSync Play'den çıkınca proje ayarlarına yazılmaz. Görüntü değerleri `Settings/URP_Oyun` ve QualitySettings'te (Oturum 33'ten beri tek seviye): `meshLodThreshold` büyüdükçe Mesh LOD erken sadeleşir (eskiden ters girilmişti), `lodBias` yalnızca küçük dekorun gizlenme mesafesini belirler.
- **Dizme aracı (Oturum 28):** Unity menüsü `Storky/Dunya/Bolge dizici`: bölge başına "Diz" (silip yeniden dizer) ve "Sil". Her bölge ayrı sahnedir (`Scenes/Bolgeler/<Ada>_<Bolge>.unity`); yeniden dizmek bölge sahnesindeki elle yapılan değişiklikleri siler. `Dunya` sahnesindeki `BolgeYukleyici` Build Settings'teki bölgeleri oyun başlarken yükler.
- **Prefab kurucu (Oturum 28):** `Storky/Dunya/Prefablari kur` model ya da katalog değişince çalıştırılır. Küçük dekor (en uzun kenar ≤ 4,6 m; yapı, ev, ağaç, tekne değil) uzakta gizlenir ve gölge düşürmez; Mesh LOD ile LODGroup bu modellerde birlikte kullanılıyor (MODEL_STANDARDI bölüm 5'e Oturum 33'te kural olarak yazıldı). Sebep: yalnız gizleme olsaydı yakındaki buğday tarlası tam ayrıntıda çizilirdi. Denemede ikisi birlikte çalıştı. Sadeleşme gecikmesi (`meshLodSelectionBias`): 1.500 üçgene kadar modellerde -3, buğday ve lavantada -2; yoksa Orta ve Düşük'te evlerin panjurları yakında kayboluyor. Lavanta Düşük'te uzaktan hâlâ küçük koyu noktalar gibi.

- **Hikâye (Oturum 21):** HIKAYE.md'de düz metin revizyonun kendisidir; "✅ Karar" ile çelişirse karar geçerlidir. PDF kopyası `Others/Storky-Others/Storky_HIKAYE_Oturum21.pdf` (Edge headless ile; HIKAYE değişirse yeniden üretilir). Yeni üretim işleri: şafak ışık ayarı, M9 projektör hüzmesi (yarı saydam koni + "ışıkta mı" kontrolü), final dönüş müziği, Simoné/Janice/Omar aksesuarları (silindir şapka ve monokl, kızıl saç, baret).
- **Storky nasıl yeniden üretilir (Oturum 17):** Blender'da `Kaynak/Blender/Storky.blend` açıkken `LeylekUret.py` çalıştırılıp `uret()` (gövde + iskelet) ve `esyalari_uret()` çağrılır; sonra `LeylekAnimasyon.py` çalıştırılıp `hepsini_uret()`. Ölçüler `OLCU`, renkler `PALET`/`RENK`, katlı kanat `KATLI_KANAT` içinde. MCP çağrıları arasında Python ad alanı kalıcı değildir; her çağrıda betik yeniden çalıştırılır.
- **Storky dışa aktarma:** `Storky.fbx` (gövde, iskelet, aksesuarlar) ve `Leylek_Animasyonlar.fbx` (iskelet ve klipler) `Assets/_Game/Models/Karakterler/`'e; ayarlar: Apply Scalings FBX_SCALE_ALL, ileri −Z, yukarı Y, `bake_space_transform`, yaprak kemik yok, üçgen. Animasyon FBX'ine boş bir `AnimKok` nesnesi eklenir; yoksa Unity'de klip yolları `Iskelet/` ile başlamaz ve avatar eşleşmez. Unity tarafı `KarakterIceAktarici` (Generic, avatar Storky.fbx'ten kopya, döngüler, Karakter.mat). Animator ve prefab menüden: Storky > Leylek Animator kur (`LeylekAnimatorKurucu`). Kurucu denetleyiciyi silmez, yerinde yeniler (Oturum 32); silinirse açık Unity'deki prefab ve sahneler bağını kaybeder.
- **Leylek kadrosu nasıl yeniden üretilir (Oturum 32):** `Kaynak/Blender/LeylekKadro.py`; Unity kapalıyken arka planda `blender -b --factory-startup --python LeylekKadro.py -- uret [adlar]`, klipler için `blender -b Storky.blend --python LeylekKadro.py -- klipler`. Renk, ölçü ve aksesuarlar `KADRO` sözlüğünde. Sonra Unity menüsü: Storky > Leylek Animator kur, ardından Storky > Leylek kadrosunu kur. Percy'nin ölçüsü farklıdır; klipleri `Percy_Animasyonlar.fbx`'te, `Percy.overrideController` ile bağlanır.
- **Adım klipleri (Oturum 17):** `Yurume` ve `Kosma` IK ile üretilir (`LeylekAnimasyon.py` `ADIM` ve `adim_klibi`): ayak yerdeyken sabit hızla geri gider, havada kavisle öne gelir. Klibin doğal hızı (1x oynatmada ayağın kayma hızı) yürüme 1,94, koşma 4,38 m/s; `LeylekModel` adım hızını gerçek hıza bu değerlerle böler (`yurumeDogalHiz`, `kosmaDogalHiz`). `ADIM` değişirse bu iki alan da güncellenir. Betik sırası: önce `LeylekUret.py` + `uret()` + `esyalari_uret()`, sonra `LeylekAnimasyon.py` + `hepsini_uret()` (iki betikte de `govde` ve `kuyruk` adı var; ters sırada üretici bozulur).
- **LeylekModel (Oturum 17):** `Leylek` nesnesinde `LeylekGorunus` yerine. Durum geçişlerini kod yapar (CrossFade); Vurus, Tasima, Goz üst katmanlarını ağırlıkla açar; gövde eğimi, yatış, takla ve oturma kodla (yer tutucudaki gibi). Kanat ucu izleri ve su ölçüm kutuları burada kurulur. Eski `LeylekGorunus.cs` yedek olarak duruyor; sahnede kullanılmıyor, istenirse silinir.
- **Kapaklanma ve fizikle yığılma (Oturum 17; Oturum 18'de değişti):** Leylek yer çekimiyle zemine düşer, duvardan geri seker (`kapaklanmaSekmesi`). Taklayı `LeylekModel` kodla yapar (600°/sn, havada düşerken döner, `Kapaklanma` klibi çırpınma döngüsü). En az bir tam takladan sonra yere değince fizik devralır (ragdoll, Safa'nın seçimi): `LeylekYigilma` Animator'ı kapatır, model pivottan ayrılır, gövde, boyun (3), baş, bacaklar (incik, tarsus) ve kanatlar (üst kol, ön kol, el) kapsül çarpıştırıcı + `CharacterJoint` ile kendi ağırlığıyla yığılır; taklanın dönüşünün %60'ı aktarılır (`yigilmaDonmeOrani`). Parçalar yığılma başlarken kurulur ve ışınlanınca silinir (Oturum 18: kapalıyken kemiklerde Rigidbody, Joint, Collider yoktur; ışınlanınca iskelet dinlenme pozuna döner ve Animator Rebind edilir; eski sürüm bozuk poz bırakıyordu), Ignore Raycast katmanındadır (leyleğin taramaları görmez), birbirleriyle çarpışmaz. `keepAnimatorStateOnDisable` açık olmalı; yoksa Animator kapanırken iskelet dinlenme pozuna (kanatlar açık, dik) sıfırlanır. Ajan denedi: 15 ve 20 m'den düşüşte leylek yan yatmış, boynu yere sarkık yığıldı (gövde yerden ~0,15 m). Işınlanma anında (`Isinlandi`) fizik kapanır, model pivota bağlanır, Animator anında `Yer`e döner; ekran açılırken leylek normal duruştadır. Elle yapılmış `Yigilma` klibi denendi, Safa doğal bulmadı, silindi. Eklem sınırları (`LeylekYigilma.parcalar`) elle denemeyle ayarlanabilir. Kararma en erken 1,5 sn'de, yere değdikten 1,2 sn sonra başlar (en geç 5 sn). İçe girme: `Tasi` her taramadan önce küreyi yüzeylerden dışarı iter (`DisariIt`; Ignore Raycast katmanında `CarpismaOlcusu` tetik küresiyle). Ajan denedi: 22 m/s ile eve çarpma (dışarıda kaldı, sekti, düştü), 32 m'de kapaklanma (yere düştü), 28 m/s yere dalış (zeminde kaldı). Elle denenecek: tepeden ileri yuvarlanma, kayalık ve ağaçlar.
- **Yerde hareket (Oturum 18):** `YerdeGuncelle`: hız yüzün baktığı yönü izler; dönüş hızı yürümede 540, koşuda 170°/sn; kamera dönüşü hıza bağlı gecikmeyle yansır (`kameraYawYumusak`); hızlıyken ters yöne basınca keskin dönüş (fren, gövde 12° yaslanır: `LeylekModel.keskinEgilme`). Dik yüzey (>50°): `ZeminNormali` 5 ışın ortalaması, `kaymaHizi` ile yokuş aşağı kayma, kayarken zıplama açık. Ayarlar `Leylek` nesnesindeki `LeylekHareket`'te; sahnede eski değer kalmış olabilir.
- **Önizleme videoları:** `Others/Storky-Others/Varliklar/Storky/Animasyonlar/` (21 mp4 + şapkalı fotoğraf). Blender'da geçici kamera ve güneşle EEVEE, 480 px; render ayarı media_type VIDEO + MPEG4/H264. Bitince geçici nesneler silindi, blend kaydedilmedi.
- **Uçuş ayarı 12 (Oturum 16):** Zıplama tamponu 1,0 m / 0,5 sn. Dönüş: çubuk 45°/sn, 45° yatıkta aynı yöne 135°/sn (`yatisDonusEki` 90). Air Roll: hedef açı basılıyken ±45°, bırakınca 0; `rollHizi` 180°/sn; mıknatıs alanları kaldırıldı; düze varınca `DuzeOturmaZamani` sallantısı. Stall (3 m/s altı, fren hariç): çubuk burnu kaldıramaz; burun düzün üstündeyse 90°/sn (`stallUstDususHizi`), altında 30°/sn ile −20°'ye; burun 30°'nin üstündeyken alçalma 5 m/sn'ye kadar (`stallAlcalma`). Yavaş süzülme (fren hariç, 10 m/s altı): çubuk bırakılınca burun hedefi 3 m/s'de −15°, 10 m/s'de 0°; alçalma 0 / 3 / 6 m/s'de 4,5 / 4 / 2,5 m/sn, 10 m/s'de normal eğriye bağlanır (`yavasHiz`, `yavasBurunAcisi`, `yavasAlcalma`). Sürüklenme 0,015 + 0,00125 × (hız − 15)²; dönüş hız kaybı 0,5 m/s². Kanat vuruşu boyunca ve bittikten sonra 0,5 sn alçalma sıfır, 0,3 sn'de geri gelir (`kanatSonrasiMuafiyet`, `kanatAlcalmaDonusu`); kalkışın bitişi de sayılır. Oturum 15'teki stamina–yükseklik ölçümleri (aşağıdaki not) artık eski.
- **Uçuş ayarı 9 (Oturum 15; Oturum 16 değişiklikleri yukarıda):** yürüme 4,5, koşma 13,5 m/s; zıplama yükselirken 20, düşerken 12 m/s² yer çekimi; kalkış duruştan ve yürürken 6 m, koşarak 4 m; kalkış hızı o anki yer hızı. Kanatsız düşüş 10 m'ye kadar güvenli (`guvenliDusmeYuksekligi`). Uçarken çarpışma küresi 0,15 m yukarıda ve 0,25 m yarıçaplı (uçuş pozuna oturur); yer ve su teması modelin en alt noktasıyla. Alçalma: 0 → 2,25; 6 → 1,5; 9 → 1,05; 12 → 0,83; 14 → 0,86; 18 → 1,13; 25 → 1,88; 30 → 2,55 m/s. Burun açısında hız ↔ yükseklik için g = 6 (18 → 12 m/s yavaşlarken ~13 m kazanılır; eskiden 8 m). Sürüklenme 0,03 + 0,0025 × (hız − 15)² (15 altında hız neredeyse korunur). En yüksek hız 30. R2: 8 m/s² (18 üstünde 30'da 0,35 katına iner), 12 stamina/sn, 18 üstünde 30/sn. Kanat (ayar 8): 10 stamina; vuruş 0,55 sn; süzülme yolunun üstüne 14 m/s'ye kadar +7 m, 30'da +5 m; hız vermez; yükseliş iki aşamalı sönümle (0,35 sn'de en hızlı ~6,3 m/s). Ölçüm: 100 staminayla kanat +62 m, R2 ile hızlanıp burun yukarı +40 m; dolumla sürekli çırparak 60 sn'de +25 m. Süzülme dolumu 1/sn, yüzeye 4 m'den yakın ve 10 m/s üstünde 3/sn (yer etkisi; alçalmayı azaltmaz; yükseklik ayak noktasından ölçülür, uçarken model bunun ~0,4 m üstünde). Fren: alçalma doğal alçalmadan SmoothStep ile 2 sn'de 5 m/sn'ye (`frenAlcalmaTavani`); yere yakın yumuşak iniş kaldırıldı. Fren kamerası `LeylekKamera` "Frende" ayarları.
- **Termik (Oturum 15, Oturum 18'de güncellendi):** `Termik` bileşeni (çap, yükseklik, güç, sönme mesafesi, kenar oranı); konumu taban. Sahnede `Termikler` altında 12 termik (Oturum 23; sınıflar KARARLAR "Termik sınıfları"), güç 15 m/s, kenar oranı 1 (kenarda da aynı güç). İçinde alçalma karşılanır, net `guc` kadar yükselinir, son 10 m'de söner; hıza dokunmaz. L2 ile yerinde yükselinir. Girişte taban checkpoint olur. Görünüş aşağıdaki "Termik görünüşü" notunda; sınır çizgisi yok. F2 bilgisinde "Termik %" görünür. Uçuşu ajan nasıl test eder: Play'de bileşenler kapatılıp `UcusGuncelle` yansıma ile sabit adımla döngüde çağrılabilir (gecikmesiz, tekrarlanabilir ölçüm).
- **Ölçek denemesi (Oturum 15; Oturum 20'de kaldırıldı):** Karar verilmişti (ağaç türe göre 4–6 / 7–10 / 11–14 m, ev uygun). Nesneler sahneden silindi; kullanılmayan `Materials/OlcekDeneme/` klasörü istenirse silinir. Deneme ağacı (`FistikCami01`) yeni ölçüye göre güncellenmedi.
- **Silinen nesnenin görüntüsü (Oturum 20):** Sahnede nesne silince görüntüsü kalırsa (GPU Resident Drawer) `EditorUtility.RequestScriptReload()` ile yenilenir.
- **Bulutlar (Oturum 16):** Eski 5 bulut silindi. Safa'nın isteğiyle 4 boy × 2 şekil = 8 yeni bulut: Küçük ~30 m, Orta ~62 m, Büyük ~115 m, Çok büyük ~205 m. Üretici `Kaynak/Blender/BulutUret.py` (Bulutlar.blend açıkken `uret()` ve `disaAktar(klasör)`; metaball kümesi → düz taban → sadeleştirme). Her şekil bir prefab: `Prefabs/Bulutlar/` (Bulut materyali, gölge ve ışık sondası kapalı, Mesh LOD kapalı). Sahnede `Bulutlar` altında 64 örnek: 6 çok büyük (260–360 m), 12 büyük (230–330), 20 orta (200–300), 26 küçük (180–270); üst üste binmeden, rastgele yönle (tohum 16, yerleştirme betiği oturumda geçici). Üçgen: 100 / 160 / 240 / 320 (64 bulut toplam ~13.000); Safa onayıyla MODEL_STANDARDI bölüm 4 ve 9'a işlendi.
- **Çatı ve ağaçtan düşüşte eski yanma sebebi (Oturum 15'te düzeltildi):** Kanatsız düşüş önceden düşme hızına bakıyordu; ~8 m'lik çatıdan düşen leylek yere ~14 m/s ile değip o zamanki 10 m/s sınırını geçtiği için yanıyordu. Artık düşülen yüksekliğe bakılıyor: 10 m'den alçak düşüş güvenli.
- **Su sıyırma uyarısı:** `LeylekSuUyarisi` bileşeni (Leylek nesnesinde): damlacık sayısı, şerit, sönme süresi, titreşim gücü Inspector'da. Burun düzelmesi 35°/sn; 3 m/s altında burun −20°'ye düşer (fren basılıyken değil). Dönüş (Oturum 16): çubuk 45°/sn, 45° yatıkta aynı yöne 135°/sn; hız kaybı 1 m/s² (45° yatıkta 0,3 katı). Air Roll: L1/R1 basılıyken 45°, bırakınca düze döner (180°/sn, ~0,25 sn); ara açı ve mıknatıs yok. Fren (ayar 7): 3 m/s², ek alçalma +1 m/s (0,7 sn'de devreye girer); 18 m/s'den ~6 sn'de durur, ~13 m alçalır; çubuk ileri 6, geri 6 m/s (6 m/s² ile ~1 sn'de), dönüş 90°/sn; Air Roll kilitli. Su: sıyırma bölgesi modelin alt noktası suyun boyun %20'si kadar üstünden (`suYaklasmaOrani`) %20'si kadar altına (`suSiyirmaOrani`) kadar; uçuş pozunda boy ~0,63 m, bölge %75 üst / %50 iç (~80 cm), yer etkisi alçalmayı azaltmadığı için kendi hâlinde ~0,9 sn sürer. Yer etkisindeyken stamina barı görünür kalır ve yanında iki yukarı ok nabız gibi parlar. Batma 1,2 m/s. Konma hızı 10 m/s (dikey dahil toplam hız). Havada kamera 4–5,5 m. Hepsi Inspector'da `Leylek` nesnesindeki bileşenlerde.
- **Ayar değişince:** Kod varsayılanı değişirse sahnedeki bileşen eski değeri tutar; sahnedeki değer de güncellenmeli (Oturum 14'te geçici bir nesnenin bileşeni `CopySerialized` ile kopyalandı).
- **Uçuşu ajan nasıl test eder:** Play'de `script eval` ile sanal gamepad eklenip (`InputSystem.AddDevice<Gamepad>`) durum olayı gönderilir. Tetikler `leftTrigger`/`rightTrigger` değeriyle verilmeli; `WithButton(RightTrigger)` konsola "Expected button < 32" yazar. Komutlar arası gecikme ~0,5 sn olduğu için kısa basışlar (zıplama aralığı, kısa Air Roll) böyle denenemez; kalkış yansıma ile `KalkisBaslat` çağrılarak başlatılır. Bitince sanal gamepad silinir ve Run In Background geri kapatılır.
- **Unity satır sonu gürültüsü:** `EditorPipelineConfig.json` ve `ProjectSettings.asset` yalnızca satır sonu farkıyla değişmiş görünebilir; içerik farkı yoksa commit'e alınmaz.
- **Yerleşim planı (Oturum 22):** Tasarım `Kaynak/Dunya/Yerlesim.json`'da elle yazılır (yollar ve cepheleri, alanlar, yapılar, noktalar, rotalar, bölge notları). `node Kaynak/Dunya/PlanCiz.mjs` hem `DunyaPlani_Kiyi.json`'u hem `Yerlesim_Uretilen.json`'u (Unity için ev, yapı, yol, ağaç, nokta; yaw = Unity Y derece, ev önü yola bakar, yükseklik araziden ışınla bulunur) hem de plan sayfasını (`docs/DunyaPlani/DunyaPlani.html` ve `Others/Storky-Others/Konseptler/DunyaPlani/`) yazar. Ev yoğunluğu yol cephesindeki `adim` ve `bosOran` ile ayarlanır. `onizleme.png` sayfanın ilk kartından (dünya haritası) Edge headless ile alınır ve iki yere kopyalanır; sayfanın tamamı tek resim için çok uzun.
- **Arazi yeniden üretimi:** Plan değişirse `Kaynak/Dunya/PlanCiz.mjs` (node) çalıştırılır, ardından Blender'da `AraziUret.py` içindeki `uret()` ve `disaAktar()` çağrılır (Arazi.blend açıkken; dosyayı ajan MCP ile kendisi açabilir). FBX'ler `Assets/_Game/Models/Arazi/` altına yazılır. Renk kuralları `renkle()` içinde.
- **Unity'ye aktarırken:** Editor Play modundaysa yeni FBX sahnede görünmez; önce Play modundan çıkılır, sonra `ImportAsset(ForceUpdate)`.
- **Palet (Oturum 23):** İki palet `Kaynak/Blender/PaletUret.py`'den üretilir (Blender'da `uret()`; dolu hücre değişirse yazmaz). `Palet_Dunya` 242/256, `Palet_Karakter` 182/256 hücre dolu (ten, yüz, saç, giysi, hayvan, gaga-ayak satırları eklendi). Yeni ton gerekirse betikte boş hücreye eklenir, var olan hücre yer değiştirmez. `LeylekUret.py` artık paleti yazmaz, yalnızca yükler. Eski v1 paletler `Others/Storky-Others/Arsiv/`'de.
- **Zemin boyası ve yollar (Oturum 23):** `AraziUret.py` alanları `Yerlesim_Uretilen.json`'dan boyar (`ALAN_RENK`, tarla şeritleri, öbek öbek çiçek; koru ve meyve dikdörtgenleri temsilî olduğu için boyanmaz). Yollar araziye ışınla oturtulmuş ayrı şerit mesh'ler (`Yol_<Ada>.fbx`, gölge düşürmez); nehir ve köprü üstünde kesilir, köprü modeli gelince boşluk dolar. Göl: plandaki `gol` alanı oyulur, su `Nehir_FeatherbyGol1`. Arazi üretimi arka planda: `blender -b Kaynak/Blender/Arazi.blend` ile `uret()` + `disaAktar()` (~15 sn). Bilinen: Featherby'de Plume Square'den güneye ve Villamar'da meydanın doğusunda ince sırt/çizik gibi arazi çizgileri var (eski, sebebi bulunmadı).
- **Simge yapılar (Oturum 23):** `Yerlesim` grubunda: Roost Hall (Meclis, önü meydana), Feather Fountain ve Villamar Fountain (çeşme ×1,6 / ×2), Cradle Line Hall (Fabrika), Launch Tower, The Lighthouse, Town Hall (önü batıda meydana), Bell Tower, Rook Tower, Inner Arch, Great Windmill, Arch Rock (KemerKaya, plandaki 54 m'ye göre küçük; ölçeği sonra). Taban en alçak zemine oturur. Prefab'lar yeni FBX'ten yeniden kuruldu; çarpışma FBX'teki `_Carpisma`'dan (`YerlesimCarpisma.asset` bunlar için artık kullanılmıyor).
- **Termik görünüşü (Oturum 23):** Parçacık izleri (trail) ile sarmal, uçları incelen, yumuşak kenarlı yarı saydam şeritler; ayarlar `Termik` "Görünüş" (alfa 0,22). Hız eğrisinin x/y/z'si aynı türde olmalı, yoksa Unity hızı uygulamaz.
- **Atmosfer ayarı:** Gök renkleri, sis yoğunluğu ve harita kenarı sahnedeki `Atmosfer` nesnesinden; deniz ve nehir görünümü `Deniz.mat` ve `Su.mat` materyallerinden ayarlanır. Bulut kaynağı `Kaynak/Blender/Bulutlar.blend`.
- **Nehirler (Oturum 13):** Kaynakta dar dere olarak başlar, genişler, ağızda genişleyip deniz yüzeyinin 0,25 m altına iner; su şeridinin kenarları kıyı şevine gömülüdür. Ayarlar `AraziUret.py` başındaki `NEHIR_*` sabitlerinde. Arazi ağı 5 m olduğu için kaynaktaki en dar kısım birkaç metreden ince olamaz.
- **Kalkışta kamera kesmesi (Oturum 15, düzeltildi):** Sarsıntı kameradaydı (kalkışın ilk karesinde ~39° ve ~2,9 m atlama), leylekte ve modelde değil. `LeylekKamera` artık yer kamerasının açısını yalnızca geçiş tamamlanınca hava kamerasına eşitliyor; kare kare kayıtta en büyük kare dönüşü 0,6°. Kahraman model gelince de geçerli.
- **Bilinen küçük sorunlar:** Featherby'de bir yerde alçak güneşte ince koyu düz bir çizgi görünüyor (sebebi bulunmadı, gölge olabilir). Nehir şevinin gölgeli yüzü koyu.
- **Eksen:** Blender FBX'te Apply Transform açık ve Unity'de Bake Axis Conversion açık; ikisi birlikte doğru sonuç verir. Model Blender'da +Y'ye bakar (MODEL_STANDARDI bölüm 3 ve 11).
- **İyileştirilecek:** Uçurum yüzleri düz dikey duvar; ev dizerken çıkıntı ve basamak eklenebilir. Evler ve ağaçlar henüz plana göre dizilmedi (Sıradaki madde 0f).
- **Yerleşik alan (eski yerleşim):** Planda yalnızca mahalleler sayılınca Featherby ~%69, Villamar ~%73 (KARARLAR'da ~%60 / ~%70); Safa planı bu oranlarla onayladı.
- **Deneme ağacı:** `Others/Storky-Others/Varliklar/FistikCami01` içinde; oyunda kullanılmayacak, standart denemesi.
- **Codex paketi:** `Others/Storky-Others/CodexPaketi`; Safa yönetir, ajanlar dokunmaz. Oturum 12'de Safa'nın isteğiyle güncellendi (yeni standart, AGENTS.md'de +Y yönü ve `bake_space_transform=True`); zip `Storky-Others/2026-12-01_StorkyCodexPaketi.zip`. Standart değişirse paket ve zip yeniden hazırlanır. Örnek ağaç eski ayarla dışa aktarılmış (simetrik olduğu için sorun yok). Oturum 23'te pakete yeni `PaletDunya.png`, `PaletKarakter.png` (ve etiketli halleri) ve güncel `MODEL_STANDARDI.md` kondu, zip yeniden hazırlandı (`2026-12-09_StorkyCodexPaketi.zip`; eskisi `Arsiv/`'de). Standart veya palet değişirse paket ve zip yeniden hazırlanır.
- **agy görsel kotası (Oturum 23):** Görsel kotası Gemini kotasından ayrı; ~14 görselde 429 verdi ("reset after ~4h48m") ve bu sırada `/usage` Gemini havuzunu %96 gösteriyordu. Görsel modeli seçilemez (Nano Banana 3). Meshy harcaması bu oturumda ~135 kredi.
- **GDD:** Bilerek yüzeysel; Safa söylemeden değiştirilmez.

## Belgeler

[KARARLAR](KARARLAR.md) · [GDD](Storky_GDD.pdf) · [Model standardı](MODEL_STANDARDI.md) · [Hikâye](HIKAYE.md) · [Oturumlar](oturumlar/)
