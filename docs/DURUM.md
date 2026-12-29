# Storky · Durum

**Son oturum:** [Oturum 54](oturumlar/Oturum-51-55/Oturum-54.md) · Uçuş dengesi, konuşma sesleri ve build hazırlığı

Bu belge yalnızca bugünü anlatır: neredeyiz, sırada ne var, ne bekliyor. Yapılanların geçmişi [oturum notlarında](oturumlar/), nasıl yapıldığı [TEKNIK](TEKNIK.md)'te, onaylı kararlar [KARARLAR](KARARLAR.md)'dadır. 150 satırı geçmez; biten madde silinir.

## Aşama

**Bütün görevler oyunda (10 ana görev, 4 son, 16 yan görev, 40 emzik, 4 mini oyun, pano). Safa ana görevleri ve mini oyunları Oturum 51'de oynadı; notları Oturum 53'te işlendi, yeniden denenmesi bekleniyor. Uçuş Oturum 54'te yeniden dengelendi; sıradaki adım Safa'nın yeni build'i. Bütün sesler ve müzik oyunda.**

| Alan | Durum |
| --- | --- |
| Dünya | İki ana ada ve 4 keşif adası dizili. 5 adacığın içeriği dizilmedi; Görev 10'un avcı tekneleri yalnızca o görevde görünür. |
| Leylek | Yürüme, koşma, zıplama, uçuş, fren, Air Roll, konma, kaza, su sıyırma, suya yürüyerek girme, 12 termik, checkpoint, 4 kayıt yuvası çalışıyor. |
| İç mekân | Storky'nin evine ve fabrikaya girilip çıkılıyor. Çocuk odası sahnesi hazır (yalnızca çizgi roman seti). |
| Arayüz | Ana menü, saydam duraklatma ekranı (gruplu görev listesi, üzerinde durulanın özeti, şapkalar), Settings (Display, Audio, Controls, Camera), tuş değiştirme, How to Play, pano, konuşmada yüz resimleri, bütün tuşlar simgeyle, büyük harita (ışınlanmalı test sürümü) ve mini harita. |
| Karakterler | Adı olan 82 model ve 730 kalabalık modeli. Dünyada 835 canlı (678'i yerde, 157'si gökte; 243'ü yürüyor, 168'i sokak ağında kapıdan kapıya), fabrikada 5 leylek var. Mayor Rosa, Müfettiş ve rakip kurye görevleriyle görünür. |
| Görevler | Hepsi oyunda ([HIKAYE](HIKAYE.md) bölüm 9–21, [ANLATIM](ANLATIM.md)). Safa on ana görevi Oturum 51'de oynadı; notları Oturum 53'te işlendi. |
| Ses | 139 efekt kodla üretildi, fal'dan gelenler ve gerçek çalgıdan yapılanlar `Sesler/Hazir/`'dadır (kaynakları [CREDITS](../CREDITS.md)'te); hepsi yerlerine bağlandı ([TEKNIK](TEKNIK.md) bölüm 9). Konuşma: ağzı kapalı mırıltı, kodla üretildi ve oyunda; Safa'nın dinlemesini bekliyor (Oturum 54). Ayarlarda %50 olağan düzey. Müzik: 13 parça (piyano ve tuba), menüden sonlara kadar bağlı (Oturum 53). |

## Yapılacaklar

Sıra budur; biten madde silinir. Oturum 53'te notlarla, başlıca maddeler kodla da karşılaştırıldı; yapılmış olanlar çıkarıldı. Notların klasörü `Others/Storky-Others/GERİ BİLDİRİMLER/`.

1. **Düzeltme listesinin sonucu:** Safa denedikten sonra çıkanlar düzeltilir ("Test edilmeyenler" A).
2. **Ses ve harita notları:** Safa denedikten sonra çıkanlar düzeltilir.
3. **Uçuş dengesi (Oturum 54):** 250 m sınırı, basılı A ile çırpma, düz bakan leylek ve hıza göre alçalma, yeni R2 (30 m/s üstünde yarım güç, düzde ~36) ve stamina (sıfırlanınca 15'e kadar kilit), frende A ile yükselme, kendiliğinden döndüren Air Roll, harita kenarında geri dönüş, yeni klavye tuşları yapıldı ve ölçüldü; Safa'nın denemesini bekliyor ("Test edilmeyenler" A11). R2 dolu staminayla ~17 sn sürdüğü için **süreli görevler (6, 9, 10, Omar's Dare)**, dönüşü değişen *Roll With It* ve *Ribbon Snake* ile Timmy'nin ağırlığı yeni uçuşla oynanmalı; süreler gerekirse uzatılır. Bir test kaydında A hiç algılanmadı, sonraki denemelerde çıkmadı; nedeni bilinmiyor.
4. **Görev tasarım raporu** (`Gorev Tasarim Raporu (Oturum 51).txt`): Safa'nın seçtiği öneriler ("Alınacak kararlar").
5. **Müzik ve ana menü:** 13 parça oyunda, menünün leylek harfli yazısı, seçenekleri ve yeni manzarası (Storky'siz Featherby limanı) yapıldı; Safa dinleyip baktıktan sonra çıkanlar düzeltilir. Dinleme sayfası: `Others/Storky-Others/Ses/Storky_Oyundaki_Sesler.html` (bütün sesler ve müzikler, döngü ayarlı; `Araclar/oyun_dinle.py` yeniler).
6. **Seslerden kalanlar:** yeni konuşma mırıltıları (12 kişi sesi) Safa'nın kulağını bekliyor; sayfa `Storky-Others/Ses/Storky_Mirilti_Sesleri.html`. Görev tamam, küçük başarı, "olmadı" ve "?!" sesleri "Test edilmeyenler" A10'da. "Sploosh!" (Görev 5 sonu, `KovaSu`) oyunda duyulduktan sonra kararlaşır.
7. **Yan görevler ve Son 2–4:** Safa oynadıktan sonra notları düzeltilir.
8. **Hatalar:** "Bilinen küçük sorunlar" ve "Sıraya girmeyen işler"den finalden önce yapılacakları Safa seçer.
9. **Yeni build ve performans:** build'i Safa ister; oynayarak, FPS Counter ve Details ile ölçülür (ölçüm turu Oturum 53'te kaldırıldı). Oturum 51 optimizasyonu yalnızca editörde ölçüldü, Oturum 54'ünki hiç ölçülmedi; sesler ve mini harita sonra eklendi ([OPTIMIZASYON](OPTIMIZASYON.md)).
10. **Son sürüm:** grafik kademeleri (Yüksek / Orta / Düşük); IL2CPP derlemesi (modülü ve Visual Studio C++ araçlarını Safa kurar); haritadan ışınlanma ve hedef atlama (F1 / D-pad sol) kapatılır, harita kalır ([TEKNIK](TEKNIK.md) bölüm 7; öteki test araçları Oturum 53'te kaldırıldı); beğenilmeyen modeller ayıklanır, son model kontrolü yapılır (`KopukTara.py` ~230 eski modelde işaret verdi; Safa'ya topluca gösterilir). Ders bitince Safa repoyu gizliye alır: ElevenLabs koşulları `Sesler/Hazir/` dosyalarının tek başına dağıtılmasını yasaklıyor, repo açık kaldıkça bu sürer.
11. **Microsoft Store:** sonraya bırakıldı (Safa, Oturum 53). Paket ve mağaza sayfası. Belgelerde bu işe dair hiçbir hazırlık yok; hedef 22 Ocak 2027'den önce.

**Bu aşamada yapılmayacak:** Türkçe dil (Safa, Oturum 52).

**Sıraya girmeyen işler**
- **Belge:** GDD şirket içi terfi rekabetini anlatıyor, hikâyede yok; düzenlenecek (Safa, Oturum 43).
- **Dünya:** deniz feneri huzmesi · su derinliği (sığda açık, derinde koyu, kıyıda geçiş; yöntem konuşulacak) · 5 adacığın içeriği · çocuk odası penceresinin görüntüsü · `docs/DunyaPlani/DunyaPlani.html` keşif adalarının eski hâlini gösteriyor (güncel hâl oyunun haritasında).
- **Modeller:** FistikCami01/02 gövdesi ortada kırık gibi · bütçeyi aşanlar: BelediyeBinasi02 13.499, YikikDegirmen01 7.459, DaisyTeknesi02 6.972 üçgen · istenirse Barn01, GrainShed01, DepotShed01 ve BeachKiosk01'in boş arkası.
- **Yerleşim:** her eşya boş kök + model; sadeleştirme yapılmadı.
- **Leylek:** hazır ama Storky'nin kullanmadığı klipler `TuyDuzeltme`, `GagaTakirdatma`. Safa'nın şimdilik istemedikleri: irkilme, seslenme, silkelenme, uyanma, esneme.

## Test edilmeyenler

Bunlar yapıldı ama Safa denemedi ya da sonucunu söylemedi. Denenip beğenilen silinir. Ayrıntılı adımlar: `Test Listesi ve Duzeltilenler (Oturum 51).txt` (aşağıda "T10" = o listenin 10. maddesi).

**A. Düzeltme listesi (Oturum 53)**
1. **Mini oyunlar:** duraklatmadan sonra 3-2-1 · *Bullseye* küçülen ve gezen tahtalar · *Roll With It* yeni hız, dar geçitler, sallar · *Ribbon Snake* dönüşü ve kenar uyarısı · *Big Kick* havada başlangıç, bölgeler, görünmez duvar. ×3 hız (30 m/s) denemede görülmedi, en çok 28 oldu.
2. **Dalgalar (Görev 2, 5, 10):** dört tür, boyları ve çarpma.
3. **Görev 3:** kuryenin görüş alanı, rastgele bakış. **Görev 4:** kart yazısı, Omar'ın kaskı.
4. **Görev 6:** sabit adresler, 5 dakika, VIP evini arama. **Görev 7:** altı kapı, yanan pencereler, yakalanınca baştan başlama.
5. **Görev 8:** önceki sayfalar ve konuşma, ağdaki bebekler. **Görev 9:** rakamlar, 4 dakika, bitiş sözleri. **Görev 10:** gezen tekneler, başkanın sözleri.
6. **16 yan görev** ve sesleri (domates, tuba, ördek yavruları, alkış, değirmen freni, horoz); özellikle *Omar's Dare* (fenerin çevresi), T10 yavrular, T11 güvercinler, T12 liman gölgesi, T13 Fort Ghost.
7. **Son 2, 3, 4** ve patron şapkasının dört süsü (T8).
8. Konuşmaları atlamadan baştan sona akış: ajan görevleri konuşmaları geçerek denedi.
9. **Menü, müzik, Edna:** yeni ana menü, 13 müzik parçası ve Edna'nın konuşurken oynayan gagası (`Test Listesi (Oturum 53).txt`, M1–M7).
10. **Dört yeni ses:** görev tamam, küçük başarı, "Olmadı, yeniden", "?!" (aynı liste, M8–M9). "Olmadı" ve "?!" Oturum 54'te yeni konuşma sesiyle yeniden yapıldı.
11. **Uçuş (Oturum 54):** 250 m tavanı, harita kenarında dönüş, basılı A, 30 m/s üstünde R2, frende A ve L1/R1, Air Roll, stamina kilidi ve dolumu.
12. **Klavye ve How to Play (ajan da denemedi):** sol Shift yerde koşu, sol tık yalnız havada itme, koşarak kalkış, uçma dersinde hızlanma adımı, Ayarlar'da ayrı "Run" ve "Boost" satırları, 12 yardım sayfasının sığması.
13. **Konuşma mırıltıları:** 12 kişi sesi; Erkek 1, Erkek 3, Kadın 1, Çocuk 2 oyunda hiç çaldırılmadı.

**B. Oturum 51–52'den kalanlar**
1. **Konuşma:** her satırda bir söz, satır geçince eskisi susar, üst üste binmez. Düzeyi Settings > Audio > Voices.
2. **Ortam sesleri:** meydandan denize alçaktan uç; ses yumuşakça değişir, sessiz bölge kalmaz.
3. **Fabrika avlusu:** kısık bebek ağlaması; her 10 emzikte bir bebek susar.
4. **Görev sesleri:** 2 babanın horlaması · 5 yağmur ve gök gürültüsü · 7 ışıktan önce kesilen horultu · 8 fabrika basıncı · 10 avcı tekne motorları.
5. **Mini ve büyük harita:** Storky'nin yönü, kenardaki hedef oku, takip edilen iş.
6. **Menüler (T17):** açılış yazıları 2 kat uzun, ilk kundakta altta L2 freni, menünün ilk açılışında siyah yazı yok, yön basılıyken hızlı liste, ince kaydırma çubuğu.
7. **Küçük düzeltmeler (T9, T13, T16):** Stone 5'te havada eşya yok, *Baby Boom*'dan sonra tek Omar, Grove Green'de kaymayan leylekler, bankta uyuyan gri leylek, iskelede ayakta martı.
8. **Sallanan tekneler:** uçarak konunca Storky yana kaymalı, iskeleden zıplayınca üstünde durabilir. Villamar limanı 3 balıkçı teknesi (x 2097, z −134 ve −148; x 2166, z −79), Featherby Harbor 2 yelkenli (x −2363, z −438; x −2359, z −338), Sunny Lagoon 1 yelkenli (x 672, z −794).
9. **Sokaklar (Safa ve arkadaşı):** kalabalık, yürüyüş hızı (`Yuruyen.tempo` 1,35), kapıda solma; uzun oynayınca belli olur.

**C. Yalnızca yeni build'de**
1. Çözünürlük ve ekran kipi değişimi, 10 saniyelik onay; çok geniş ekran (21:9).
2. Stamina halkası düzeltmesi: laptopta FPS düşüşü bitti mi; RX 560'ta FPS (önceki ortalama 90–100).
3. Klavyeyle oynarken takılma; adalar arasında uçuşta geçişler.
4. Oturum 45 build'inin 5 kez kapandığı bilgisayar: çökerse Unity günlüğü istenir (`AppData/LocalLow/StorkWorks/Storky/Player-prev.log`).

**D. Elde olursa:** gerçek PlayStation ve Nintendo kolu (tuş simgeleri ve yerleri).

## Alınacak kararlar

Karar değildir. Safa onaylayınca madde [KARARLAR](KARARLAR.md)'a taşınır ve buradan silinir.

**İşi bekleten**
- **Görev tasarım raporu:** hangi öneriler yapılacak? Başındaki 10 iş önerilir. *Omar's Dare*, *Wrong Address*, *Baby Boom* ve Görev 10 Oturum 53'te değişti; önce onlar oynanmalı.

**Görevler**
- **Ağır yük (Görev 4):** çırpış normalin %74'ü, hızlanma %72'si (önce %58 ve %55'ti). Safa görevi oynadı ama bunu söylemedi.
- Air Roll 45° ile sınırlı olduğu için *Air Show*'da kanat sallama var. Öneri: böyle kalsın.
- *Fort Ghost* konserinde halkaların %60'ı gerekiyor (plan: yarısı); ada görevlerindeki küçük oyuncaklar yapılmadı. Öneri: gerek yok.
- *Message in a Bottle*'da X, sütundan ~400 m uzakta. *Ribbon Snake*'te Storky 2,4 kat büyük (Safa oyunun genel hâlini beğendi).
- 40 emziğin son sayfasını (`Emzik_Son`) ve dördüncü tabloyu ajan kurdu. Öneri: Safa görünce söylesin.
- **Sallanan tekneler:** uçarak konulamıyor, zıplayıp çıkılıyor, checkpoint kaydedilmiyor; sıkışan leylek 0,3 sn sonra dışarı sıçrıyor, suya düşebiliyor. Öneri: böyle kalsın.
- Yan görevlerden önce adalara geçiş kapalı değil. Öneri: böyle kalsın.

**Dünya ve karakterler**
- **Eski evler:** sade duran eski evler kalsın mı, zenginleştirilsin mi?
- **Kuş evi oranı:** 0,63 ölçek ve kapı ölçüsü hâlâ istenen gibi mi?
- **Ev numarasının yeri:** öneri posta kutusunda ve kapının yanında küçük levhada.
- **Tabelalar:** dükkân ve yapılara yazılı mı simgeli mi tabela?
- **Fabrika bayrak direği:** 16 m/s üstünde çarpmak yanma; böyle kalsın mı?
- **Timmy'nin modeli:** kendi modeli yok, `ParkCocuk01` kullanılıyor. Öneri: böyle kalsın.
- **Dolaşan canlılar:** Storky'ye daha çok tepki versinler mi, leylekler kanatlarını jest için kullansın mı?

## Safa'nın onayını bekleyen modeller

Bunlar oyunda; beğenilmeyen geri alınır. Yeni modeller artık önce gösterilir, onaydan sonra girer (KARARLAR "Model onayı"). Liste `Others/Storky-Others/Modeller/MODEL_TAKIP.md`'de de durur.

- **Oturum 51:** KaleciMaket01, genişletilen Kale01, Roll With It parkuru (KanyonParkuru01–12, KoridorDuvar, KoridorKapi, KoridorKemer, KoridorSal, KoridorSutun01/02), Mesale01, OrdekKanadi01.
- **Oturum 49:** Storky'nin yeni şapkası ve ağız içi (bütün leyleklerde), Alder01, Edna01, Lucia01, Rossi01, Gorevli01, ErkekCocuk01, klinik ve 30 görev eşyası (`Models/Dekor/GorevEsya/`).
- **Oturum 46:** onarılan ve yeni modeller (AhsapKopru02, Bastion01/02, HarborOffice01, BayrakDirek02, BuharHatti01, RihtimDolgu01 ve ötekiler; listesi `MODEL_TAKIP.md`'de).
- **Oturum 45:** kalabalık modelleri (Halk001–496, Kus001–176, Leylek001–058) ve Capa01.
- **Oturum 44:** bütün karakterler (35 insan, 22 kuş, 10 yeni leylek sürümü), EkmekTezgahi01, çatısı onarılan 80 bina, evin mutfak ve banyosu, fabrika bandı ve makineleri.
- **Oturum 42:** fabrikanın yeni içi (`KararAlinmadi/2026-12-23`; beğenilirse `Begendim`e).
- **Oturum 40:** Battaniye01, NotaSehpasi01, KampCadiri01, KampAtesi01, Durbun01, HasirSemsiye01, PlajBari01, YuzenSal01, KumtasiDuvar01, KumtasiKose01, KumtasiSutun01.
- **Oturum 39:** KalkisKulesi01, DenizFeneri01, KazikliKusEvi01/02, FabrikaIc, LifeguardTower01, CanKulesi02, Sandalye02/03, Tabure01, KafeMasasi02/03.
- **Oturum 37:** DemirCit01, GirisKemeri01, OturmaDuvari01, BuyukSaksi01, KapiSaksisi01/02, PostaKutusu03, Sezlong01, BayrakDirek02, Cinar01, Hus01, Sogut01, TarlaBugday01–03, TarlaAycicegi01/02.
- **Oturum 41'de projeden çıkarılan 39 model:** hiçbir yerde kullanılmıyordu, bir kısmı beğenilmişti (Yelkenli01, DuvarCesmesi01, Begonvil01...). İstenirse geri konur (YERLESTIRME "Bilerek yerleştirilmeyenler").

## Bilinen küçük sorunlar

- Featherby'de alçak güneşte ince koyu bir çizgi; Plume Square'in güneyinde ve Villamar meydanının doğusunda ince arazi sırtı. Sebepleri bulunmadı.
- Uçurum yüzleri düz dikey duvar; nehir şevinin gölgeli yüzü koyu.
- BalikciTeknesi02 ve BuharMotoru01'de birer dar nokta; YonDirek01'in ince tabelasına konulmuyor.
- Dünya denetiminde kalanlar kabul edildi: Market Street'in dükkân önü eşyası, bitişik çatılar, koli istifleri, 2 ucu boş yol.
- Simoné'nin şapkası ve monoklü, Omar'ın bareti modele yapışık (sayfalarda çıkaramıyorlar); Simoné'nin oturup kalkma animasyonu yok, ekran karanlıkken taşınır.
- Neon'un gördükleri (Oturum 47, doğrulanmadı): koşarken açık kanat bank ve oturan kuşun içinden geçiyor; ~35 m/s'de stamina halkası küçülen leyleğin yanında büyük kalıyor.
