# Storky · Durum

**Son oturum:** [Oturum 47](oturumlar/Oturum-46-50/Oturum-47.md) · Neon düzeni, KARARLAR ve DURUM sadeleşti, kural dosyaları güncellendi

Bu belge yalnızca bugünü anlatır: neredeyiz, sırada ne var, ne bekliyor. Yapılanların geçmişi [oturum notlarında](oturumlar/), nasıl yapıldığı [TEKNIK](TEKNIK.md)'te, onaylı kararlar [KARARLAR](KARARLAR.md)'dadır. 150 satırı geçmez; biten madde silinir.

## Aşama

**Dünya, hareket ve karakterler hazır; ses ve görev yok.**

| Alan | Durum |
| --- | --- |
| Dünya | İki ana ada ve 4 keşif adası dizili. 5 adacığın içeriği ve deniz bölgesi (M9 avcı tekneleri) dizilmedi. |
| Leylek | Yürüme, koşma, zıplama, uçuş, fren, Air Roll, konma, kaza, su sıyırma, suya yürüyerek girme, 12 termik, checkpoint, 4 kayıt yuvası çalışıyor. |
| İç mekân | Storky'nin evine ve fabrikaya girilip çıkılıyor. Çocuk odası sahnesi hazır (yalnızca çizgi roman seti). |
| Arayüz | Ana menü, basit duraklatma menüsü, ayarlar, tuş değiştirme, How to Play, harita (ışınlanmalı test sürümü). |
| Karakterler | Adı olan 76 model ve 730 kalabalık modeli. Dünyada 835 canlı (678'i yerde, 157'si gökte; 243'ü yürüyor, 168'i sokak ağında kapıdan kapıya), fabrikada 5 leylek var. Mayor Rosa, Müfettiş ve rakip kurye görevleriyle gelir. Diyalog kodu yok. |
| Ses, görev, ara sahne | Başlanmadı. |

## Sonraki oturumun ilk işi (Safa, Oturum 47)

Görev altyapısından önce ana hikâye ve çizgi roman hazırlığı. Ajan ilk mesajında Safa'ya doğrudan şunu sorar: **"Ana hikâyeyi son kez okudun mu, değiştirmek istediğin yer var mı?"** ve [HIKAYE](HIKAYE.md)'nin tam `file:///` bağlantısını verir. Soru penceresi kullanılmaz.

Sonra sırayla:
1. Safa'nın hikâye düzeltmeleri HIKAYE'ye işlenir.
2. Oyuncunun neyi nasıl göreceği planlanır: açılış, görev başı ve sonu, çizgi roman sayfası, konuşma, konma işareti, siyah ekranlar. Plan Safa'ya sunulur.
3. Çizgi roman şablonları (sayfa ve panel düzeni, balon, ses yazısı) ve ana hikâyenin gereken görselleri listelenip üretilir; Safa seçer.

Karar olan: paneller oyunun kendi 3D sahnelerinden çekilir, yazılar arayüz metnidir (HIKAYE bölüm 6). Safa başka yol isterse önce o konuşulur.

## Yol haritası (Safa, Oturum 42)

1. **Görev ve hikâyenin oyuna bağlanması.**
2. **Ses ve müzik** (görevlerden sonra; Safa, Oturum 46): ses listesi baştan ele alınacak, şimdiden ses yeri hazırlanmaz. Eski liste, prompt'lar ve üretim betiği `Others/Storky-Others/Ses/`te. fal kredisi bitti; üretimden önce Safa yükler.
3. **Son rötuşlar:** grafik kademeleri (Yüksek / Orta / Düşük), F4 hata bildiriminin kaldırılması ([TEKNIK](TEKNIK.md) bölüm 7), IL2CPP derlemesi, ışınlanmanın kapatılması.

## Alınacak kararlar

Karar değildir. Safa onaylayınca madde [KARARLAR](KARARLAR.md)'a taşınır ve buradan silinir.

**Görevler bağlanırken bakılacak (Safa, Oturum 47)**
- ***Kites in the Trees*** (yan görev, South Gardens): "üç ağaca kon" diyor ama ağaca konulmaz. Öneri: üç ağacın tacından geçmek.
- ***Bella the Goat*** ve ***Sleepy Biscotti*** (yan görevler): oyunda keçi ve kedi yok. Öneri: kaçan kaz (*Bella the Goose*) ve uyuyan evcil güvercin; ikisinin de modeli var.
- **Sallanan tekneler:** Safa denemedi, kararı sonra verecek. Şimdi uçarak konulamıyor, zıplayıp çıkılabiliyor, checkpoint kaydedilmiyor; içinde sıkışan leylek 0,3 sn sonra dışarı sıçrıyor, suya düşebiliyor. Öneri: böyle kalsın.

**Dünya**
- **Eski evler:** sade duran eski evler yeni binaların yanında kalsın mı, zenginleştirilsin mi?
- **Kuş evi oranı:** 0,63 ölçek ve kapı ölçüsü hâlâ istenen gibi mi?
- **Ev numarasının yeri:** öneri posta kutusunda ve kapının yanında küçük levhada.
- **Tabelalar:** dükkân ve yapılara yazılı mı simgeli mi tabela konacak?
- **Fabrika bayrak direği:** 16 m/s üstünde çarpmak yanma; böyle kalsın mı?

**Uçuş ve su**
- **Termik görünüşü (Safa, Oturum 45):** değişecek; sınırları daha net çizilecek. Nasıl olacağı konuşulacak. Eski fikirler: tepede küçük bulut, yükselen tüy ve yaprak, taban tozu, ısı dalgalanması, içeride rüzgâr sesi.
- Termikte ileri hız kazanma.
- Hız ↔ yükseklik dönüşümü: burun kaldırınca aşırı hız kaybediliyor (Safa, Oturum 18).
- Dalga uyarısının biçimi, parkur görevleri ve parkur checkpoint'leri.

**Hikâye ve karakterler**
- Canyon Rally rakibi (öneri: Baby Basket kuryesi); Fort Ghost görevini kim verir (öneri: iskeledeki martı).
- Ada başına 3 kartpostal yerine dünyada 50 gizli kartpostal (öneri).
- M3'e kadar adalara geçiş nasıl kapanacak: izin mi, engel yok mu?
- Dolaşan canlılar Storky'ye daha çok tepki verecek mi? Şimdi yalnızca yakındakine bakıyorlar, yürüyen önü kesilince duruyor. Leylekler kanatlarını jest için kullanacak mı?

## Safa'nın onayını bekleyen modeller

Bunlar oyunda; beğenilmeyen geri alınır. Yeni modeller artık önce gösterilir, onaydan sonra girer (KARARLAR "Model onayı"). Liste `Others/Storky-Others/Modeller/MODEL_TAKIP.md`'de de durur.

- **Oturum 45:** kalabalık modelleri (Halk001–496, Kus001–176, Leylek001–058) ve Capa01.
- **Oturum 44:** bütün karakterler (35 insan, 22 kuş, 10 yeni leylek sürümü), EkmekTezgahi01, çatısı onarılan 80 bina, evin mutfak ve banyosu, fabrika bandı ve makineleri.
- **Oturum 42:** fabrikanın yeni içi (`KararAlinmadi/2026-12-23`; beğenilirse `Begendim`e).
- **Oturum 40:** Battaniye01, NotaSehpasi01, KampCadiri01, KampAtesi01, Durbun01, HasirSemsiye01, PlajBari01, YuzenSal01, KumtasiDuvar01, KumtasiKose01, KumtasiSutun01.
- **Oturum 39:** KalkisKulesi01, DenizFeneri01, KazikliKusEvi01/02, FabrikaIc, LifeguardTower01, CanKulesi02, Sandalye02/03, Tabure01, KafeMasasi02/03.
- **Oturum 41'de projeden çıkarılan 39 model:** hiçbir yerde kullanılmıyordu, bir kısmı beğenilmişti (Yelkenli01, DuvarCesmesi01, Begonvil01...). İstenirse geri konur (YERLESTIRME "Bilerek yerleştirilmeyenler").

## Bekleyen testler (Safa)

**Safa**
1. Sallanan tekneler (6 tane, F3 haritasından ışınlanılabilir). Uçarak konmaya çalış: Storky yana kaymalı. İskeleden zıplayınca üstünde durabilir.
   - Villamar limanı, iskelelerin yanı: 3 balıkçı teknesi (x 2097, z −134 ve −148; x 2166, z −79).
   - Featherby Harbor, iskelelerin yanı: 2 yelkenli (x −2363, z −438; x −2359, z −338).
   - Sunny Lagoon: 1 yelkenli (x 672, z −794).

**Arkadaş testi**
1. Sokaklar: kalabalık, yürüyüş hızı (`Yuruyen.tempo` 1,35), kapıda solma; uzun oynayınca belli olur.
2. Eski hata notu yerleri; yeni not gelirse bakılır.

**Sıradaki build'de** (build'i Safa ister)
1. Stamina halkası düzeltmesi: laptopta FPS düşüşü bitti mi; RX 560'ta FPS (önceki ortalama 90–100). Ayrıntı [OPTIMIZASYON](OPTIMIZASYON.md).
2. Klavyeyle oynarken takılma; adalar arasında uçuşta geçişler.

## Yapılacaklar

**Belgeler**
- **GDD düzenlenecek (Safa, Oturum 43):** şirket içi terfi rekabetini anlatıyor; hikâyede yok, tek rakip Baby Basket.

**Safa'nın istekleri (Oturum 46)**
- **Çökme:** Oturum 45 build'i bir bilgisayarda 5 kez oynarken kesildi; Safa'nın iki bilgisayarında çökmedi. O bilgisayarda başka programlar da çöküyor. Ölçüm kaydı artık saniyede bir yazılıyor ve oyun çökerse sonraki açılışta Unity günlüğü `Olcumler`'e kopyalanıyor; yeni build'de bakılacak. Ölçüm kaydı son sürümde kaldırılır.

**Leylek (Safa, Oturum 45)**
- Uçuş mekanikleri daha iyi ama cilası bitmedi (Safa, Oturum 46); ayrıntı konuşulacak.
- Hazır ama Storky'nin oyunda kullanmadığı klipler: `Konusma`, `Selam`, `Sevinc`, `TuyDuzeltme`, `GagaTakirdatma`; 10 çizgi roman pozu yapılmadı.
- Görevleri bekleyen hazır hareketler: `Donakalma` (M3) ve `KundakAlma` (bütün teslimatlar; kendiliğinden hizalama yazılacak, [TEKNIK](TEKNIK.md) bölüm 3 "Kundak alma"). `Uzanma` kapılarda çalışıyor. Safa'nın şimdilik istemediği öneriler: irkilme (M9), seslenme (*Echo Rocks*), silkelenme (M6), uyanma, esneme.
- Simoné'nin oturup kalkma animasyonu yok: hikâyede başka yerde gerekince ekran karanlıkken taşınır.

**Kod ve ayar**
- Neon'un Play kaydında gördükleri (Oturum 47, doğrulanmadı): koşarken açık kanat bank ve oturan kuşun içinden geçiyor; F2 yazısı açık gökte zor okunuyor. ~35 m/s'de leylek ekranda küçülüyor ve stamina halkası yanında büyük kalıyor.
- Termikte ileri hız kendiliğinden artıyor olabilir (`yavasBurunAcisi`; doğrulanmadı).
- Yerleşimdeki çift nesne (her eşya boş kök + model) sadeleşecekti; yapıldığı kayıtlı değil.
- Play'e giriş ~14–16 sn sürüyor; sonra konuşulacak.

**Dünya**
- Konma işareti, balonlar, kartpostal, avcı projektörü, fener huzmesi ve gece ışıkları yapılmadı; görevle ya da gece sahnesiyle gelir.
- Su derinliği: sığda açık, derinde koyu, kıyıda geçiş (deniz, nehir, göl); yöntem ve performans konuşulacak.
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
