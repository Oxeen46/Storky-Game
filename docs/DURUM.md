# Storky · Durum

**Son oturum:** [Oturum 51](oturumlar/Oturum-51-55/Oturum-51.md) · Menüler, optimizasyon, test paneli ve mini oyunlar; Safa oyunu baştan oynadı

Bu belge yalnızca bugünü anlatır: neredeyiz, sırada ne var, ne bekliyor. Yapılanların geçmişi [oturum notlarında](oturumlar/), nasıl yapıldığı [TEKNIK](TEKNIK.md)'te, onaylı kararlar [KARARLAR](KARARLAR.md)'dadır. 150 satırı geçmez; biten madde silinir.

## Aşama

**Bütün görevler oyunda (10 ana görev, 4 son, 16 yan görev, 40 emzik, 4 mini oyun, pano). Safa bütün ana görevleri ve mini oyunları oynadı; notları Oturum 52'de işlenecek. Kodla yapılan bütün ses efektleri oyunda (Oturum 52); ortam sesleri, konuşma homurtuları, müzik ve mini harita yok.**

| Alan | Durum |
| --- | --- |
| Dünya | İki ana ada ve 4 keşif adası dizili. 5 adacığın içeriği dizilmedi; Görev 10'un avcı tekneleri yalnızca o görevde görünür. |
| Leylek | Yürüme, koşma, zıplama, uçuş, fren, Air Roll, konma, kaza, su sıyırma, suya yürüyerek girme, 12 termik, checkpoint, 4 kayıt yuvası çalışıyor. |
| İç mekân | Storky'nin evine ve fabrikaya girilip çıkılıyor. Çocuk odası sahnesi hazır (yalnızca çizgi roman seti). |
| Arayüz | Ana menü, saydam duraklatma ekranı (gruplu görev listesi, üzerinde durulanın özeti, şapkalar), Settings (Display, Audio, Controls, Camera), tuş değiştirme, How to Play, pano, test paneli (F6; son sürümde yok), konuşmada yüz resimleri, bütün tuşlar simgeyle, harita (işaret listesi ve tuşlarıyla; ışınlanmalı test sürümü). |
| Karakterler | Adı olan 82 model ve 730 kalabalık modeli. Dünyada 835 canlı (678'i yerde, 157'si gökte; 243'ü yürüyor, 168'i sokak ağında kapıdan kapıya), fabrikada 5 leylek var. Mayor Rosa, Müfettiş ve rakip kurye görevleriyle görünür. |
| Görevler | Hepsi oyunda ([HIKAYE](HIKAYE.md) bölüm 9–21, [ANLATIM](ANLATIM.md)). Oturum 50'de Safa'nın notlarıyla elden geçti; Safa on ana görevi Oturum 51'de oynadı; süre, zorluk ve akış notları düzeltme listesinde. |
| Ses | 145 efekt Unity içinde kodla üretildi (402 dosya, `Assets/_Game/Sesler/`) ve yerlerine bağlandı: Storky, kasabalılar, dünya, görevler, mini oyunlar, menü, çizgi roman ([TEKNIK](TEKNIK.md) bölüm 9). Yalnızca `KayitYapildi` çalmıyor (oyunda kayıt simgesi yok). **Safa'nın dinleyip seçmesini bekliyor.** Ortam sesleri, hayvanlar, bebek, homurtu ve müzik yok. |

## Sıradaki işler

0. **Oturum 52'nin işi: Safa'nın test notlarını düzeltmek.** Liste `Others/Storky-Others/GERİ BİLDİRİMLER/Oturum 52 Duzeltme Listesi.md`de: test paneli, dört mini oyun, dalgalar, Görev 2–10, *Omar's Dare*. Türkçe dil bu aşamada yapılmayacak (Safa, Oturum 52). Kararları verildi, soru kalmadı; önce test paneli. Hiçbiri henüz düzeltilmedi.
   - **Görev tasarımı:** her görevin oynanış raporu `Others/Storky-Others/GERİ BİLDİRİMLER/Gorev Tasarim Raporu (Oturum 51).txt`de. Hiçbiri düzeltilmedi; hangilerinin yapılacağını Safa seçecek.
1. **Mini harita ve yeni büyük harita oyunda, Safa'nın denemesini bekliyor** (Oturum 52). Son küçük rötuşlar (Storky mini haritada büyütüldü, ışık soluklaştı, rüzgâr sütunları uzakta gizlendi) derlendi ama Play'de görülmedi; mini haritada bir işin tam Storky'nin yanında olması kalabalık duruyor.
2. **Uçuş dengesi** (haritadan hemen sonra): düz süzülme, burun kaldırınca hız kaybı, Canberk'in notları. Safa'nın Build 5 notlarından henüz yapılmayanlar da burada: A basılı tutulunca sürekli çırpma (7.3), R2'ye basınca aşağı hızlanma (7.4).
3. **Sonraya kalanlar** (Safa, Oturum 51): Safa'nın yan görevleri ve Son 2–4'ü oynaması (test paneli düzelince); yeni build'in performansı.
4. **Optimizasyon:** Oturum 51'de yapıldı, yalnızca editörde ölçüldü; Safa'nın yeni build'inde `-olcumTuru` ile ve oynayarak doğrulanacak. Sonuç ve kalanlar [OPTIMIZASYON](OPTIMIZASYON.md).

## Yol haritası (Safa, Oturum 42)

1. **Görev ve hikâyenin oyuna bağlanması:** kuruldu; Safa'nın denemesi ve düzeltmeler kaldı.
2. **Ses ve müzik** (Safa, Oturum 52: üretilen ve bulunan hiçbir sesi beğenmedi; efektler kodla yapılsın):
   - **Oyundaki sesler:** Safa `Others/Storky-Others/Ses/Storky_Oyundaki_Sesler.html` sayfasında dinleyip Değişsin ve Çıkar dediklerini yapıştıracak; tarif ona göre değişir. Sayfayı `Araclar/oyun_dinle.py` yeniler. Oyunda uzun deneme yapılmadı.
   - **fal paketi:** `Ses/FalPaketi/Storky_Fal_Sesleri.zip` hazır, sesler bekleniyor. 1. aşama (deneme): 5 ses ve Storky'nin homurtusu üç yöntemle, ~0,6 $. 2. aşama: homurtu dışındaki 44 ses, ~4,2 $; yalnızca Safa devam deyince. Sesler gelince `uv run Araclar/fal_dinle.py <klasör ya da zip>` işler ve dinleme sayfasını kurar. Mirelo'nun ticari kullanım koşulu doğrulanmadı.
   - **Homurtu** (Safa, Oturum 52): bütün konuşmalar homurtu olacak; sözcük duyulmaz, ağız kapalı, cümle melodili. Balon başına tek homurtu, kişiye sabit ses. Yöntem seçilince bütün kişiler üretilir ve oyuna çalıcı yazılır.
   - **Liste:** `Ses/Storky_Efekt_Listesi.html` (kaynağı `Ses/EfektListesi/*.txt`, sayfayı `kur.py` yazar).
   - **Müzik:** Gemini bırakıldı, hazır parçalar da beğenilmedi; yönü Safa'yla konuşulacak.
   - KARARLAR "Ses üretimi" satırı eski (fal ve Gemini); Safa'nın onayıyla güncellenecek.
   - Eski denemeler `Others/Storky-Others/Ses/` içinde.
3. **Son rötuşlar:** grafik kademeleri (Yüksek / Orta / Düşük), F4 hata bildiriminin kaldırılması ([TEKNIK](TEKNIK.md) bölüm 7), IL2CPP derlemesi, ışınlanmanın kapatılması.

## Alınacak kararlar

Karar değildir. Safa onaylayınca madde [KARARLAR](KARARLAR.md)'a taşınır ve buradan silinir.

**Görevler (Oturum 49'da plandan ayrılanlar; Safa oynayınca karar verir)**
- **Ağır yük (Görev 4):** çırpış normalin %74'ü, hızlanma %72'si (önce %58 ve %55'ti). Safa deneyip karar verecek.
- Air Roll 45° ile sınırlı olduğu için *Air Show*'da kanat sallama var. Öneri: böyle kalsın.
- *Fort Ghost* konserinde halkaların %60'ı gerekiyor (plan: yarısı); ada görevlerindeki küçük oyuncaklar (top atışı gibi) yapılmadı. Öneri: şimdilik gerek yok.
- *Message in a Bottle*'da X, sütundan ~400 m uzakta. *Ribbon Snake*'te Storky yukarıdan görünsün diye 2,4 kat büyük.
- 40 emziğin son sayfasını (`Emzik_Son`) ve dördüncü tabloyu ajan kurdu. Öneri: Safa görünce söylesin.
- **Sallanan tekneler:** Safa denemedi, kararı sonra verecek. Şimdi uçarak konulamıyor, zıplayıp çıkılabiliyor, checkpoint kaydedilmiyor; içinde sıkışan leylek 0,3 sn sonra dışarı sıçrıyor, suya düşebiliyor. Öneri: böyle kalsın.

**Dünya**
- **Eski evler:** sade duran eski evler yeni binaların yanında kalsın mı, zenginleştirilsin mi?
- **Kuş evi oranı:** 0,63 ölçek ve kapı ölçüsü hâlâ istenen gibi mi?
- **Ev numarasının yeri:** öneri posta kutusunda ve kapının yanında küçük levhada.
- **Tabelalar:** dükkân ve yapılara yazılı mı simgeli mi tabela konacak?
- **Fabrika bayrak direği:** 16 m/s üstünde çarpmak yanma; böyle kalsın mı?

**Uçuş ve su**
- **Termik:** görünüşünü ve kaldırmasını Safa onayladı (Oturum 51). İleri itme termikten değil süzülmeden geliyor (10 m/s altında burun −15°'ye iner); uçuş dengesiyle birlikte ele alınacak.
- Hız ↔ yükseklik dönüşümü: burun kaldırınca aşırı hız kaybediliyor (Safa, Oturum 18).

**Hikâye ve karakterler**
- Yan görevlerden önce adalara geçiş kapalı değil; oyuncu isterse erken gider. Öneri: böyle kalsın.
- Timmy'nin kendi modeli yok, `ParkCocuk01` kullanılıyor (sayfalar Oturum 50'de yeniden çekildi). Öneri: böyle kalsın.
- Dolaşan canlılar Storky'ye daha çok tepki verecek mi? Şimdi yalnızca yakındakine bakıyorlar, yürüyen önü kesilince duruyor. Leylekler kanatlarını jest için kullanacak mı?

## Safa'nın onayını bekleyen modeller

Bunlar oyunda; beğenilmeyen geri alınır. Yeni modeller artık önce gösterilir, onaydan sonra girer (KARARLAR "Model onayı"). Liste `Others/Storky-Others/Modeller/MODEL_TAKIP.md`'de de durur.

- **Oturum 51:** KaleciMaket01, genişletilen Kale01, Roll With It parkuru (KanyonParkuru01–12, KoridorDuvar, KoridorKapi, KoridorKemer, KoridorSal, KoridorSutun01/02), Mesale01, OrdekKanadi01.
- **Oturum 49:** Storky'nin yeni şapkası ve ağız içi (bütün leyleklerde), Alder01, Edna01, Lucia01, Rossi01, Gorevli01, ErkekCocuk01, klinik ve 30 görev eşyası (`Models/Dekor/GorevEsya/`).
- **Oturum 45:** kalabalık modelleri (Halk001–496, Kus001–176, Leylek001–058) ve Capa01.
- **Oturum 44:** bütün karakterler (35 insan, 22 kuş, 10 yeni leylek sürümü), EkmekTezgahi01, çatısı onarılan 80 bina, evin mutfak ve banyosu, fabrika bandı ve makineleri.
- **Oturum 42:** fabrikanın yeni içi (`KararAlinmadi/2026-12-23`; beğenilirse `Begendim`e).
- **Oturum 40:** Battaniye01, NotaSehpasi01, KampCadiri01, KampAtesi01, Durbun01, HasirSemsiye01, PlajBari01, YuzenSal01, KumtasiDuvar01, KumtasiKose01, KumtasiSutun01.
- **Oturum 39:** KalkisKulesi01, DenizFeneri01, KazikliKusEvi01/02, FabrikaIc, LifeguardTower01, CanKulesi02, Sandalye02/03, Tabure01, KafeMasasi02/03.
- **Oturum 41'de projeden çıkarılan 39 model:** hiçbir yerde kullanılmıyordu, bir kısmı beğenilmişti (Yelkenli01, DuvarCesmesi01, Begonvil01...). İstenirse geri konur (YERLESTIRME "Bilerek yerleştirilmeyenler").

## Bekleyen testler (Safa)

**Safa ve arkadaşı**
- Çözünürlük ve ekran kipi değişimi yalnızca build'de denenebilir (Oturum 51).
- **Yan görevler ve Son 2–4:** test paneli düzelince. Liste `Others/Storky-Others/GERİ BİLDİRİMLER/Test Listesi ve Duzeltilenler (Oturum 51).txt`.
1. Sallanan tekneler (6 tane, F3 haritasından ışınlanılabilir). Uçarak konmaya çalış: Storky yana kaymalı. İskeleden zıplayınca üstünde durabilir.
   - Villamar limanı, iskelelerin yanı: 3 balıkçı teknesi (x 2097, z −134 ve −148; x 2166, z −79).
   - Featherby Harbor, iskelelerin yanı: 2 yelkenli (x −2363, z −438; x −2359, z −338).
   - Sunny Lagoon: 1 yelkenli (x 672, z −794).

**Arkadaş testi**
1. Sokaklar: kalabalık, yürüyüş hızı (`Yuruyen.tempo` 1,35), kapıda solma; uzun oynayınca belli olur.
2. Eski hata notu yerleri; yeni not gelirse bakılır.

**Sıradaki build'de** (build'i Safa ister; önce optimizasyon)
1. Stamina halkası düzeltmesi: laptopta FPS düşüşü bitti mi; RX 560'ta FPS (önceki ortalama 90–100). Ayrıntı [OPTIMIZASYON](OPTIMIZASYON.md).
2. Klavyeyle oynarken takılma; adalar arasında uçuşta geçişler.

## Yapılacaklar

**Belgeler**
- **GDD düzenlenecek (Safa, Oturum 43):** şirket içi terfi rekabetini anlatıyor; hikâyede yok, tek rakip Baby Basket.

**Safa'nın istekleri (Oturum 46)**
- **Çökme:** Oturum 45 build'i bir bilgisayarda 5 kez oynarken kesildi; Safa'nın iki bilgisayarında çökmedi. O bilgisayarda başka programlar da çöküyor. Ölçüm kaydı artık saniyede bir yazılıyor ve oyun çökerse sonraki açılışta Unity günlüğü `Olcumler`'e kopyalanıyor; yeni build'de bakılacak. Ölçüm kaydı son sürümde kaldırılır.

**Leylek (Safa, Oturum 45)**
- Uçuş mekanikleri daha iyi ama cilası bitmedi (Safa, Oturum 46); ayrıntı konuşulacak.
- Hazır ama Storky'nin oyunda kullanmadığı klipler: `TuyDuzeltme`, `GagaTakirdatma`.
- Safa'nın şimdilik istemediği öneriler: irkilme (Görev 10), seslenme (*Echo Rocks*), silkelenme (Görev 5), uyanma, esneme.
- Simoné'nin oturup kalkma animasyonu yok: hikâyede başka yerde gerekince ekran karanlıkken taşınır.

**Kod ve ayar**
- Neon'un Play kaydında gördükleri (Oturum 47, doğrulanmadı): koşarken açık kanat bank ve oturan kuşun içinden geçiyor; F2 yazısı açık gökte zor okunuyor. ~35 m/s'de leylek ekranda küçülüyor ve stamina halkası yanında büyük kalıyor.
- Yerleşimdeki çift nesne (her eşya boş kök + model) sadeleşecekti; yapıldığı kayıtlı değil.
- Play'e giriş ~14–16 sn sürüyor; sonra konuşulacak.

**Dünya**
- Deniz feneri huzmesi yapılmadı.
- Su derinliği: sığda açık, derinde koyu, kıyıda geçiş (deniz, nehir, göl); yöntem ve performans konuşulacak.
- 5 adacığın içeriği.
- Çocuk odası penceresinin görüntüsü yok (Villamar'da binası yok).
- `docs/DunyaPlani/DunyaPlani.html` keşif adalarının eski hâlini gösterir; güncel hâl oyunun haritasındadır (`UnityProject/Assets/_Game/Textures/Harita/`).

**Modeller**
- **Son model kontrolü (Safa, Oturum 38):** `KopukTara.py` bütün modellerde yeniden çalışır (~230 eski modelde işaret verdi), modeller Safa'ya topluca gösterilir.
- FistikCami01/02 gövdesi ortada kırık gibi duruyor.
- Bütçeyi aşanlar: BelediyeBinasi02 13.499, YikikDegirmen01 7.459, DaisyTeknesi02 6.972 üçgen.
- İstenirse ayrıntı: Barn01, GrainShed01, DepotShed01 ve BeachKiosk01'in arkası boş duvar gibi.

**İç mekân ve sahneler**
- Final dönüş müziği yok (ses işiyle gelir).
- Simoné'nin şapkası ve monoklü, Omar'ın bareti modele yapışık; sayfalarda çıkaramıyorlar.

## Bilinen küçük sorunlar

- Featherby'de alçak güneşte ince koyu bir çizgi; Plume Square'in güneyinde ve Villamar meydanının doğusunda ince arazi sırtı. Sebepleri bulunmadı.
- Uçurum yüzleri düz dikey duvar; nehir şevinin gölgeli yüzü koyu.
- BalikciTeknesi02 ve BuharMotoru01'de birer dar nokta; YonDirek01'in ince tabelasına konulmuyor.
- Dünya denetiminde kalanlar kabul edildi: Market Street'in dükkân önü eşyası, bitişik çatılar, koli istifleri, 2 ucu boş yol.
