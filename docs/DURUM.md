# Storky · Durum

**Son oturum:** [Oturum 45](oturumlar/Oturum-41-45/Oturum-45.md) · Kalabalık dünya: 835 canlı, taşıyan bantlar, 180 m termikler, 40 m/s hız, çevik fren; optimizasyon planı hazır

Bu belge yalnızca bugünü anlatır: neredeyiz, sırada ne var, ne bekliyor. Yapılanların geçmişi [oturum notlarında](oturumlar/), nasıl yapıldığı [TEKNIK](TEKNIK.md)'te, onaylı kararlar [KARARLAR](KARARLAR.md)'dadır. 150 satırı geçmez; biten madde silinir.

## Aşama

**Dünya, hareket ve karakterler hazır; ses ve görev yok.**

| Alan | Durum |
| --- | --- |
| Dünya | İki ana ada ve 4 keşif adası dizili. 5 adacığın içeriği ve deniz bölgesi (M9 avcı tekneleri) dizilmedi. |
| Leylek | Yürüme, koşma, zıplama, uçuş, fren, Air Roll, konma, kaza, su sıyırma, 12 termik, checkpoint çalışıyor. |
| İç mekân | Storky'nin evine ve fabrikaya girilip çıkılıyor. Çocuk odası sahnesi hazır (yalnızca çizgi roman seti). |
| Arayüz | Ana menü, basit duraklatma menüsü, ayarlar, tuş değiştirme, How to Play, harita (ışınlanmalı test sürümü). |
| Karakterler | Adı olan 76 model ve 730 kalabalık modeli. Dünyada 835 canlı (678'i yerde, 157'si gökte; 243'ü yürüyor), fabrikada 5 leylek var. Mayor Rosa, Müfettiş ve rakip kurye görevleriyle gelir. Diyalog kodu yok. |
| Ses, görev, ara sahne | Başlanmadı. |

Dünya bir temeldir, son hâli değildir; ileride yeni yer ve ayrıntı eklenebilir (Safa, Oturum 13).

## Yol haritası (Safa, Oturum 42)

0. **Optimizasyon, sonra son test:** plan [OPTIMIZASYON](OPTIMIZASYON.md)'da, Safa'nın onayını bekliyor; onaysız başlanmaz. Bitince Safa build alıp son testi yapar. RX 560'lı masaüstünde FPS ve arkadaşın yeniden testi bekleniyor.
1. **Ses ve müzik:** liste, prompt'lar ve üretim betiği `Others/Storky-Others/Ses/`te. fal kredisi bitti; üretimden önce Safa yükler. Üretimden önce ses listesi yeni NPC'lere göre güncellenir: Fountain Square'deki mandolin çalan müzisyenin sesi eklenecek; süpürme, sulama gibi iş seslerine bakılacak. Sesler gelince ses altyapısı kurulur.
2. **Görev ve hikâyenin oyuna bağlanması.**
3. **Son rötuşlar:** grafik kademeleri (Yüksek / Orta / Düşük), F4 hata bildiriminin kaldırılması ([TEKNIK](TEKNIK.md) bölüm 7), IL2CPP derlemesi, ışınlanmanın kapatılması, hızlı uçarken ekran kenarında rüzgâr çizgileri (KARARLAR "Hız hissi"; oyunda henüz yok).

## Alınacak kararlar

Karar değildir. Safa onaylayınca madde [KARARLAR](KARARLAR.md)'a taşınır ve buradan silinir.

**KARARLAR'da eskiyen satırlar**
- Ana menü, duraklatmadan ana menüye dönüş ve yeni çizim mesafeleri KARARLAR'a yazılsın mı? (öneri: test beğenilirse evet)

**Dünya**
- **Hobi bahçesi çiti:** KARARLAR'da demir çit ve kemer yazıyor; dünyada ahşap çit ve 2 çitlik boşluk var. Öneri: ahşap kalsın.
- **Eski evler:** sade duran eski evler yeni binaların yanında kalsın mı, zenginleştirilsin mi?
- **Kuş evi oranı:** 0,63 ölçek ve kapı ölçüsü hâlâ istenen gibi mi?
- **Ev numarasının yeri:** öneri posta kutusunda ve kapının yanında küçük levhada.
- **Tabelalar:** dükkân ve yapılara yazılı mı simgeli mi tabela konacak?
- **Fabrika bayrak direği:** 16 m/s üstünde çarpmak yanma; böyle kalsın mı?

**Uçuş ve su**
- **Termik görünüşü (Safa, Oturum 45):** değişecek; sınırları daha net çizilecek. Nasıl olacağı konuşulacak (KARARLAR şimdi "sınır çizgisi yok" diyor).
- **KARARLAR'da eskiyen uçuş değerleri (Oturum 45, Safa istedi, oyunda yapıldı):** hız tavanı 30 → 40 m/s; frende L1/R1 çalışır, dönüş 120°/sn (L1/R1 ile 240), ileri-geri 9 m/s; bütün termikler 180 m. Yazılsın mı? (öneri: evet)
- **Dik yamaca konma (Oturum 44, hata notu 13):** 50–70° yamaca yavaşça yaslanan leylek artık 0,15 sn sonra konup aşağı kayıyor. KARARLAR "Çarpma" ise konulamayan dik yüzeye yavaş değmenin hiçbir şey yapmadığını söyler. Öneri: test beğenilirse KARARLAR değişsin.
- **Sallanan teknede sıkışma (Oturum 44):** içeride kalan leylek 0,3 sn sonra dışarı sıçrıyor, suya düşebiliyor. Öneri: kalsın.
- Kıyıdan suya yürüyerek girme ve suya batma derinliği (fikir: leylek ancak tamamen batınca düşsün).
- Termikte ileri hız kazanma; kanat vuruşunun verdiği yüksekliğin artması.
- Hız ↔ yükseklik dönüşümü: burun kaldırınca aşırı hız kaybediliyor (Safa, Oturum 18).
- Kayıt ve checkpoint sisteminin nasıl değişeceği.
- Dalga uyarısının biçimi, parkur görevleri ve parkur checkpoint'leri.

**Hikâye ve karakterler**
- **Kalabalık:** KARARLAR 70 kişi diyor; dünyada 835 canlı var. Öneri: test beğenilirse KARARLAR güncellensin.
- Keçi ve kedi çıkınca *Bella the Goat* ve *Sleepy Biscotti* ne olacak?
- Canyon Rally rakibi (öneri: Baby Basket kuryesi); Fort Ghost görevini kim verir (öneri: iskeledeki martı).
- Ada başına 3 kartpostal yerine dünyada 50 gizli kartpostal (öneri).
- M3'e kadar adalara geçiş nasıl kapanacak: izin mi, engel yok mu?
- Dolaşan canlılar Storky'ye daha çok tepki verecek mi? Şimdi yalnızca yakındakine bakıyorlar, yürüyen önü kesilince duruyor. Leylekler kanatlarını jest için kullanacak mı?
- Mini oyunlar kesin değil; yapım aşamasında yeniden düşünülür (Safa, Oturum 40).

**Çalışma düzeni**
- `agy` kod incelemesinde kendi başına komut çalıştıramıyor; fark (diff) isteğin içine yazılmalı. CLAUDE.md "Antigravity"ye eklensin mi? (öneri: evet)
- Model klasör düzeni (`KararAlinmadi` → `Begendim` / `Begenmedim`) KARARLAR "Others klasörü" satırına ve `model-hatti` tarifine işlensin mi?

## Safa'nın onayını bekleyen modeller

Bunlar oyunda; beğenilmeyen geri alınır. Liste `Others/Storky-Others/Modeller/MODEL_TAKIP.md`'de de durur.

- **Oturum 45:** kalabalık modelleri (Halk001–496, Kus001–176, Leylek001–058) ve Capa01.
- **Oturum 44:** bütün karakterler (35 insan, 22 kuş, 10 yeni leylek sürümü), EkmekTezgahi01, çatısı onarılan 80 bina, evin mutfak ve banyosu, fabrika bandı ve makineleri.
- **Oturum 42:** fabrikanın yeni içi (`KararAlinmadi/2026-12-23`; beğenilirse `Begendim`e).
- **Oturum 40:** Battaniye01, NotaSehpasi01, KampCadiri01, KampAtesi01, Durbun01, HasirSemsiye01, PlajBari01, YuzenSal01, KumtasiDuvar01, KumtasiKose01, KumtasiSutun01.
- **Oturum 39:** KalkisKulesi01, DenizFeneri01, KazikliKusEvi01/02, FabrikaIc, LifeguardTower01, CanKulesi02, Sandalye02/03, Tabure01, KafeMasasi02/03.
- **Oturum 41'de projeden çıkarılan 39 model:** hiçbir yerde kullanılmıyordu, bir kısmı beğenilmişti (Yelkenli01, DuvarCesmesi01, Begonvil01...). İstenirse geri konur (YERLESTIRME "Bilerek yerleştirilmeyenler").

## Bekleyen testler (Safa)

**Yeni build'de**
1. Ana menü ve duraklatmadaki Main Menu düğmesi: fareyle; gamepad simgesinin boyu ve yeri.
2. Ayarlar: VSync ve FPS sınırı.
3. Adalar arasında uçuş: uzak bölge, küçük eşya, ağaç, buğday ve arazi geçişleri göze batıyor mu; arazi parçalarının sınırında çatlak var mı.
4. RX 560'ta FPS; çok uzaktaki bulutların yükü.
5. Klavyedeki takılma sürüyor mu (F2 kare süresini gösterir).

**Yaşayan dünya (Oturum 44–45)**
1. Hata notları part 2'deki 38 yer: düzelmiş mi.
2. Kalabalık: hangi yer hâlâ boş, hangisi fazla dolu; birbirine benzeyen göze batıyor mu.
3. Yürüyüş hızı ve adımlar; bankta, kafede, şezlongda oturanlar.
4. Bantlar (fabrikanın içi ve dışarıdaki Cradle Conveyor): üstünde durunca taşıma hızı iyi mi.
5. Termikler (hepsi 180 m), 40 m/s hız, frende L1/R1 ve çubukla manevra, yeni süzülme.
6. Storky yürüyenin önünde durunca kişi durur, biraz sonra devam eder; bu davranış iyi mi.
7. Sallanan tekneye konulmaz: yana kayılır, içinde sıkışınca dışarı sıçranır. His nasıl?
8. Dik yamaca yavaşça yaslanınca konulur ve aşağı kayılır; istemeden konma oluyor mu.

**Dünya**
1. Ev ve fabrika pencerelerinden manzara, yürürken; fabrikanın yeni içi.
2. Baca dumanı; fabrikanın kapısına uçarak konma.
3. Market Street ve kale kapısı; South Gardens ve South Villas tarla çitleri; seyir terasları ve yeni yollar; Reedmarsh tahta yolu; The Lighthouse camları.
4. Kayalıklara uçarak konma; nehirlerin ve bulutların uçarken görünüşü.

**Hareket**
1. Eve ve fabrikaya gamepad ile birkaç kez girip çıkma; dışarıda duvar ve çit diplerinde yürüme.
2. Değişken zıplama, koşma 10 m/s, konma sınırı 16 m/s, stamina göstergesi, How to Play metni yeterli mi.
3. Su sıyırma damlacıkları (ajan göremedi). Gerçek PlayStation ve Nintendo kolu denenmedi.

## Yapılacaklar

**Belgeler**
- **GDD düzenlenecek (Safa, Oturum 43):** şirket içi terfi rekabetini anlatıyor; hikâyenin son hâlinde yok, tek rakip Baby Basket. Aynı anda AGENTS ve KARARLAR'daki kaynak sırası da ele alınır (öneri: KARARLAR, GDD'nin üstüne çıksın).

**Leylek (Safa, Oturum 45)**
- Hareketleri ve mekanikleri cilalanacak; ayrıntı konuşulacak.
- Hazır ama Storky'nin oyunda kullanmadığı klipler: `Konusma`, `Selam`, `Sevinc`, `TuyDuzeltme`, `GagaTakirdatma`; 10 çizgi roman pozu yapılmadı.
- **Önerilen yeni animasyonlar (Safa seçecek):** gerekli: tek ayak üstünde donakalma (M3), gagayla uzanma (kapı, pano, eşya). İyi olur: kundağı gagayla alma, irkilme (M9), seslenme (*Echo Rocks*), silkelenme (suya düştükten sonra, M6). Olmasa da olur: uyanma, esneme, kundağı bırakma (teslimatta ekran zaten kararıyor).
- Simoné'nin oturup kalkma animasyonu yok: hikâyede başka yerde gerekince ekran karanlıkken taşınır.

**Kod ve ayar**
- L3 + R3 Unity'nin Rendering Debugger ekranını açıyor; kapatılacak.
- Termikte ileri hız kendiliğinden artıyor olabilir (`yavasBurunAcisi`; doğrulanmadı).
- Yerleşimdeki çift nesne (her eşya boş kök + model) sadeleşecekti; yapıldığı kayıtlı değil.
- Play'e giriş ~14–16 sn sürüyor; sonra konuşulacak.

**Dünya**
- Konma işareti, balonlar, kartpostal, avcı projektörü, fener huzmesi ve gece ışıkları yapılmadı; görevle ya da gece sahnesiyle gelir.
- Su derinliği: sığda açık, derinde koyu, kıyıda geçiş (deniz, nehir, göl); yöntem ve performans konuşulacak. Yükseklik ve uzaklık zor seziliyor (derinlik algısı).
- Deniz bölgesi (M9) ve 5 adacığın içeriği.
- Görev eşyaları ve kartpostallar görevler yapılırken geri gelir (`Koyucu.mjs` `GOREV_KAPALI`, `DekorUret.mjs`).
- Çocuk odası penceresinin görüntüsü yok (Villamar'da binası yok).
- `docs/DunyaPlani/DunyaPlani.html` keşif adalarının eski hâlini gösterir; güncel hâl oyunun haritasındadır (`UnityProject/Assets/_Game/Textures/Harita/`).

**Modeller**
- **Son model kontrolü (Safa, Oturum 38):** `KopukTara.py` bütün modellerde yeniden çalışır (~230 eski modelde işaret verdi), modeller Safa'ya topluca gösterilir.
- FistikCami01/02 gövdesi ortada kırık gibi duruyor.
- Bütçeyi aşanlar: BelediyeBinasi02 13.499, YikikDegirmen01 7.459, DaisyTeknesi02 6.972 üçgen.
- İstenirse ayrıntı: Barn01, GrainShed01, DepotShed01 ve BeachKiosk01'in arkası boş duvar gibi.

**İç mekân ve sahneler**
- Mektup, kayıt, Timmy'nin sabah ışığı.
- Müfettiş, rakip kurye ve Mayor Rosa görevleriyle yerleşir.
- Üretilecekler: şafak ışığı, M9 projektör hüzmesi, final dönüş müziği.

## Bilinen küçük sorunlar

- Featherby'de alçak güneşte ince koyu bir çizgi; Plume Square'in güneyinde ve Villamar meydanının doğusunda ince arazi sırtı. Sebepleri bulunmadı.
- Uçurum yüzleri düz dikey duvar; nehir şevinin gölgeli yüzü koyu.
- BalikciTeknesi02 ve BuharMotoru01'de birer dar nokta; YonDirek01'in ince tabelasına konulmuyor.
- Dünya denetiminde kalanlar kabul edildi: Market Street'in dükkân önü eşyası, bitişik çatılar, koli istifleri, 2 ucu boş yol.
