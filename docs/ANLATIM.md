# Storky · Anlatım akışı

Oyuncunun hikâyeyi neyle ve ne zaman gördüğü. Hikâyenin kendisi ve replikler [HIKAYE](HIKAYE.md)'dedir; burada yalnızca gösterme biçimi vardır. Yol Safa'nın onayıyla seçildi (Oturum 48).

**Çalışma biçimi (Safa, Oturum 48):** Her görevin ve onu ilgilendiren sayfaların anlatımına Safa ile adım adım, birlikte karar verilir. Sıra: önce olay akışı sohbette konuşulur, sonra sayfa sayfa kaba kareler gösterilir, onaylanan sayfa bitirilir. Az sayfaya sıkıştırılmaz; Safa onaylamadan bir bölümün görselleri toplu üretilmez.

## Dört yol

| Yol | Ne zaman | Oyuncu ne görür |
| --- | --- | --- |
| **Çizgi roman sayfası** | Yalnızca oynanamayan anlar: açılış, tur, bayılma, vardiyanın uzaması, final. Görevin başı veya sonu; tek istisna Görev 3'teki yüzleşme. | Oyun çizgi romana dönüp ilk panele küçülür, paneller basarak açılır, sonunda oyuna geri büyür. |
| **Yerde konuşma** | Görev verme, rapor, günlük sohbet. | Yakın kamera, isim ve altyazı (HIKAYE bölüm 7). |
| **Görev içi küçük an** | Görev sürerken olan şey. Sayfa açılmaz, oyun bölünmez. | Kısa kamera anı, klip ve altyazı. |
| **Kısa hedef yazısı** | Oyuncudan bir şey isteniyorsa. | Tek satır hedef, 5 saniye durur; uygun yerde Storky'nin kendi kendine söylediği tek satır altyazı. |

Örnek, Görev 2'deki uyuyan baba: Storky konar, baba hamakta mırıldanıp döner (altyazı "Mmm… five more minutes…"), Storky tek ayak üstünde donakalır (`Donakalma`), sonra kontrol geri gelir. Her görevin küçük anı kendi durumuna göre çözülür.

## Sayfanın kuralları

- **Başlangıç:** Oyun donar, çizgi roman görünüşüne geçer ve küçülerek ilk panelin yerine oturur. Oyun içinden girilen sahnelerde ilk panel o donmuş görüntü olarak kalır, üstüne resim gelmez; açılışta ilk panel resimdir. Siyah ekran yalnızca oyunun en başındadır.
- **Her basış tek şey açar:** sıradaki balon, o yoksa sıradaki panel. Panel ilk yazısıyla birlikte gelir. Ses yazısı ("ZZZ…") basış beklemez, öncekiyle gelir. Bir şey açılırken basılırsa hemen tamamlanır. Sayfa bitince sola kayar.
- A / Space / Enter / sol tık ilerletir. Atlama yalnızca daha önce izlenmiş sayfada vardır: sol altta "Hold to skip" çıkar, basılı tutulur (Safa, Oturum 49).
- Bölümün son paneli **canlıdır:** kayıtlı resim ya da ekran görüntüsü değil, kâğıtta açılan pencereden görünen oyunun kendisidir. Son basışta sayfa o panele yaklaşır, çizgi ve nokta görünüşü silinir, kontrol oyuncuya geçer. Bu yüzden bölüm bitince Storky'nin duracağı yer sayfa açılmadan hazır olmalıdır. İlk ve son panel aynı yeri göstermesin diye Storky, sayfa açıkken yeni yerine taşınır.
- **Yüzlü balon:** Konuşma balonunda konuşanın yüzü ve adı görünür; konuşan her karede belli olsun (Safa, Oturum 49).
- Kareler arası geçiş yumuşaktır; resim ağır ağır kayar, kontur titremez.
- Balon ve anlatıcı kutusu Comic Neue, ses yazısı ve yer levhası Bangers (`Yazitipleri/`, OFL).
- Yazılar metin tablosundadır (`cr.<bölüm>.<sıra>`), görüntüye yazı konmaz.
- Panel dört yandan yaklaşık %6 kırpılır (içinde ağır ağır kaydığı için); önemli şey kenara konmaz.

## Bölümler

Bütün sayfalar oyundadır. Düzenin kaynağı `Kaynak/CizgiRoman/BolumKur.cs`'tir. Açılış ve M1 turunun düzeni Safa'nın kararıdır; ötekileri ajan aynı tempoda düzenledi, Safa'nın bakışını bekler. Bölüm adlarındaki M numaraları eski görev sırasındandır (HIKAYE bölüm 9).

**Tempo (açılıştan):** Her sayfa tek bir olayı anlatır. Önce yer, sonra kişi, sonra olay gösterilir. Biri şaşırıyorsa yüzü ayrı paneldir. Yeni kişi, işi görülmeden önce adıyla tanıtılır. Panel başına en çok iki kısa yazı.

| Bölüm | Ne zaman | İçerik |
| --- | --- | --- |
| `Acilis` | Yeni oyun: siyah ekran + sayfalar | İki ada; soru ve şaşıran anne, "It isn't."; StorkWorks ve STORKY adı; Featherby'de sabah; mektup, telaş |
| `M1_Tur` | Görev 1, Omar'la konuşunca | Janice, Cradle Line, avlu ve kule, şapka ve ofis |
| `Gece` | Görev 6 | Ortak "That night…" |
| `M3_Gece`, `M3_Baba` | Görev 2 gecesi; teslimattan sonra | Avlu ve deniz; kapıdaki kundak |
| `M4_Yuzlesme` | Görev 3, depoda | Damgalı kutular ve yüzleşme |
| `M5_Timmy`, `M5_Yatak`, `M5_Sabah` | Görev 4 başı, teslimattan sonra ve sabah | Timmy; pencereden girip yatağına koyma; rüya sandığı sabah |
| `M6_Firtina`, `M6_Sabah` | Görev 5 başı ve sonu | Fırtına; ıslak dönüş |
| `M7_Fizzberry` | Görev 6, VIP'ten önce | Fizzberry |
| `M7_Sabah` | Görev 7 sonu | İki aile |
| `M8_Patlama` | Görev 8 öncesi | Fizzberry hatta dökülür, basınç artar, kundak bacadan fırlar, paraşüt açılır |
| `M8_Mufettis`, `M8_Zarf` | Görev 9 başı ve sonu | Müfettiş; acil belge |
| `M9_Ofis`, `M9_Rosa` | Görev 10 başı; teslimattan sonra | Avcılar; başkanın kapısı |
| `Final` | İkinci ve sonraki sonlar | Terfi, patron şapkası |
| `Son4_Sabah` | Dördüncü son | Açılıştaki kız ve kardeşi |
| `Emzik_Son` | 40 emzikle, sondan sonra | Kreş susar |

Birinci ve üçüncü son, dördüncünün gecesi sahnede konuşmayla oynanır; sayfası yoktur. Görev 8'in de sayfası yoktur.

## Açılış ve Görev 1'in akışı (oyunda)

1. Yeni oyun: siyah ekranda iki yazı, sonra açılış sayfaları. Müzik yeri hazır, dosyası yok (`Acilis.asset` → `muzik`).
2. Storky evinde; "Leave the house". Mektup kapının altından gelir, sayfada gerçek kâğıdın üstünde okunur.
3. Fabrikaya giderken hareketler oyun donarak öğretilir: altta tek tuş büyükçe görünür, oyuncu yapınca sürer.
4. İçeride Omar, tur, Simoné.
5. Avluda üç kundak: rüzgâr sütunu, keskin dönüş (Q/E), dar kemerden yatış. Üçüncünün platformunda ilk emzik.
6. Rapor, Omar'ın panoyu tanıtması, üstte "Mission complete" yazısı ve serbest gün (gece olmaz).

Bütün görevler aynı akıştadır (HIKAYE bölüm 14). Konuşmada Storky karşısındakinden uygun uzaklığa kayar, sonra kamera yaklaşır. Yarıda çıkan aşamanın başından sürdürür; açılışı bitirmeyen açılışı yeniden görür.

## Nasıl yapılır

- **Oynatıcı:** `Scripts/CizgiRoman/CizgiRoman.cs`; `Oynat(bolum, bitince, sonSayfada)`. Süreler bileşende ayarlanır. Görünüş `Materials/CizgiRoman.mat` (kontur, renk kademesi, nokta); panel resimleri ve canlı panel aynı materyali kullanır.
- **Sayfa düzeni:** `Veri/CizgiRoman/` içindeki bölümler `Kaynak/CizgiRoman/BolumKur.cs`'ten kurulur; elle değil oradan değiştirilir, yoksa sonraki kurulum siler. Panellerin sesleri adlarına göre korunur.
- **Panel resmi:** Önce `BolumKur` (panelin ölçüsü), sonra çekim, sonra yine `BolumKur` (resimleri bağlar). `Kaynak/CizgiRoman/PanelCekimi.cs` oyunu oynatırken sahneyi kurar, karakterleri pozlar ve çeker. Gecesi oyunun kendi gecesidir (`GunSaati`).
- **Deneme:** test tuşları kaldırıldı (Oturum 53). Unity arka plandayken betikle tuş denemek için `InputSystem.EnableDevice(Keyboard.current)` ve `InputSystem.settings.editorInputBehaviorInPlayMode = AllDeviceInputAlwaysGoesToGameView` gerekir.
- **Geçici modeller:** anne `ParkAnne01`, kız `KizCocuk01`, Timmy `ParkCocuk01`.
