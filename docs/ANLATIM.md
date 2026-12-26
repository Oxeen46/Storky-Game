# Storky · Anlatım akışı

Oyuncunun hikâyeyi neyle ve ne zaman gördüğü. Hikâyenin kendisi ve replikler [HIKAYE](HIKAYE.md)'dedir; burada yalnızca gösterme biçimi vardır. Yol Safa'nın onayıyla seçildi (Oturum 48).

**Çalışma biçimi (Safa, Oturum 48):** Her görevin ve onu ilgilendiren sayfaların anlatımına Safa ile adım adım, birlikte karar verilir. Sıra: önce olay akışı sohbette konuşulur, sonra sayfa sayfa kaba kareler gösterilir, onaylanan sayfa bitirilir. Az sayfaya sıkıştırılmaz; Safa onaylamadan bir bölümün görselleri toplu üretilmez.

## Dört yol

| Yol | Ne zaman | Oyuncu ne görür |
| --- | --- | --- |
| **Çizgi roman sayfası** | Yalnızca oynanamayan anlar: açılış, tur, bayılma, vardiyanın uzaması, final. Görevin başı veya sonu; tek istisna M4'te rakibin kaçtığı an. | Oyun çizgi romana dönüp ilk panele küçülür, paneller basarak açılır, sonunda oyuna geri büyür. |
| **Yerde konuşma** | Görev verme, rapor, günlük sohbet. | Yakın kamera, isim ve altyazı (HIKAYE bölüm 7). |
| **Görev içi küçük an** | Görev sürerken olan şey. Sayfa açılmaz, oyun bölünmez. | Kısa kamera anı, klip ve altyazı. |
| **Kısa hedef yazısı** | Oyuncudan bir şey isteniyorsa. | Tek satır hedef; uygun yerde Storky'nin kendi kendine söylediği tek satır altyazı. |

Örnek, M3'teki uyuyan baba: Storky konar, baba hamakta mırıldanıp döner (altyazı "Mmm… five more minutes…"), Storky tek ayak üstünde donakalır (`Donakalma`), sonra kontrol geri gelir. Her görevin küçük anı kendi durumuna göre çözülür.

## Sayfanın kuralları

- **Başlangıç:** Oyun donar, çizgi roman görünüşüne geçer ve küçülerek ilk panelin yerine oturur. Oyun içinden girilen sahnelerde ilk panel o donmuş görüntü olarak kalır, üstüne resim gelmez; açılışta ilk panel resimdir. Siyah ekran yalnızca oyunun en başındadır.
- **Her basış tek şey açar:** sıradaki balon, o yoksa sıradaki panel. Panel ilk yazısıyla birlikte gelir. Ses yazısı ("ZZZ…") basış beklemez, öncekiyle gelir. Bir şey açılırken basılırsa hemen tamamlanır. Sayfa bitince sola kayar.
- A / Space / Enter / sol tık ilerletir. Atlama yoktur (Safa, Oturum 48); isteyen art arda basar.
- Bölümün son paneli **canlıdır:** kayıtlı resim ya da ekran görüntüsü değil, kâğıtta açılan pencereden görünen oyunun kendisidir. Son basışta sayfa o panele yaklaşır, çizgi ve nokta görünüşü silinir, kontrol oyuncuya geçer. Bu yüzden bölüm bitince Storky'nin duracağı yer sayfa açılmadan hazır olmalıdır. İlk ve son panel aynı yeri göstermesin diye Storky, sayfa açıkken yeni yerine taşınır.
- Balon ve anlatıcı kutusu Comic Neue, ses yazısı ve yer levhası Bangers (`Yazitipleri/`, OFL).
- Yazılar metin tablosundadır (`cr.<bölüm>.<sıra>`), görüntüye yazı konmaz.
- Panel dört yandan yaklaşık %6 kırpılır (içinde ağır ağır kaydığı için); önemli şey kenara konmaz.

## Bölümler

Ana hikâyenin bütün sayfaları oyundadır (Oturum 48). Açılış ve M1 turunun düzeni Safa'nın kararıdır; M3–M9 ve finalin sayfalarını Safa'nın verdiği inisiyatifle ajan aynı tempoda düzenledi, Safa'nın bakışını bekler. Düzenin kaynağı `Kaynak/CizgiRoman/BolumKur.cs`'tir; `Others/Storky-Others/CizgiRomanPlani/` içindeki karar sayfası eski hâli gösterir.

**Tempo (açılıştan):** Her sayfa tek bir olayı anlatır. Önce yer, sonra kişi, sonra olay gösterilir. Biri şaşırıyorsa yüzü ayrı paneldir. Yeni kişi, işi görülmeden önce adıyla tanıtılır. Panel başına en çok iki kısa yazı.

| Bölüm | Ne zaman | İçerik |
| --- | --- | --- |
| `Acilis` | Yeni oyun: siyah ekran + 9 sayfa | İki ada; çocuk yatakta, soru ve şaşıran anne, "It isn't."; StorkWorks ve STORKY adı; Featherby'de sabah ve horoz; Storky sırt üstü uyuyor; mektup, sevinç, telaş |
| `M1_Tur` | Omar'la konuşunca | Janice, Cradle Line, kule, şapka ve ofis |
| `Gece` | M2, M7 ve pano geceleri | Ortak "That night…" |
| `M3_Gece`, `M3_Baba` | İlk gece; teslimattan sonra | Avlu ve deniz; kapıdaki kundak |
| `M4_Cagri`, `M4_Yuzlesme` | Kovalamadan önce ve sonra | Yabancı kurye; yüzleşme |
| `M5_Timmy`, `M5_Sabah` | Fabrikaya girince; teslimattan sonra | Timmy; rüya sandığı sabah |
| `M6_Firtina`, `M6_Sabah` | Gecenin başı; dönüşten sonra | Fırtına; ıslak dönüş |
| `M7_Fizzberry` | Omar'la konuşunca | Fazla mesai ve Fizzberry |
| `M8_Mufettis`, `M8_Zarf` | Sınavdan önce ve sonra | Müfettiş; acil belge |
| `M9_Ofis`, `M9_Rosa` | Ofiste; teslimattan sonra | Avcılar; başkanın kapısı |
| `Final` | Şafakta dönünce | Altın tüy |

M2'nin kendi sayfası yoktur; gecesi ortak sayfayla başlar.

## Açılış ve Görev 1'in akışı (oyunda)

1. Yeni oyun: siyah ekranda iki yazı (kendiliğinden geçer, basınca hızlanır), sonra 9 sayfa. Müzik yeri hazır, dosyası yok (`Acilis.asset` → `muzik`).
2. Storky evinde. "Mission 1 / Day One" yazısı, hedef "Leave the house". Mektup ortada yoktur; Storky evden çıkınca komodinin üstünde durur.
3. Fabrikaya uçuş; kapının önünde konma halkası. İpuçları yeri gelince bir kez çıkar: yürü, kalk, süzül, hızlan, kon.
4. İçeride Omar; konuşma M1 turuna, turun canlı son paneli ofise bağlanır. Simoné ile konuşma.
5. "Fly to the Cargo Yard"; konunca "Mission complete" ve Görev 2.

Bütün görevler aynı kalıptadır: gündüz konuşma → gece sayfası → avluda kundak → teslimat (yakın çekim ve damga) → dönüş → rapor → Storky sabah evinde uyanır. Konuşmada Storky karşısındakinden uygun uzaklığa kayar, sonra kamera yaklaşır. Dönüş F basılı tutularak geçilir; finaldeki geçilmez.

Yarıda çıkan son adımdan sürdürür; açılışı bitirmeyen açılışı, konuşmayı bitirmeyen Omar'ı yeniden görür.

## Nasıl yapılır

- **Oynatıcı:** `Scripts/CizgiRoman/CizgiRoman.cs`; `Oynat(bolum, bitince, sonSayfada)`. Süreler bileşende ayarlanır. Görünüş `Materials/CizgiRoman.mat` (kontur, renk kademesi, nokta); panel resimleri ve canlı panel aynı materyali kullanır.
- **Sayfa düzeni:** `Veri/CizgiRoman/` içindeki bölümler `Kaynak/CizgiRoman/BolumKur.cs`'ten kurulur; elle değil oradan değiştirilir, yoksa sonraki kurulum siler.
- **Panel resmi:** Önce `BolumKur` (panelin ölçüsü), sonra çekim, sonra yine `BolumKur` (resimleri bağlar). `Kaynak/CizgiRoman/PanelCekimi.cs` oyunu oynatırken sahneyi kurar, karakterleri pozlar ve çeker. Gecesi oyunun kendi gecesidir (`GunSaati`).
- **Deneme tuşları (geçici):** F8 sıradaki göreve geçer; F5 boş şablon, F6 açılış, F7 M1 turu; kolda yön tuşu sol, yukarı, sağ. Unity arka plandayken betikle tuş denemek için `InputSystem.EnableDevice(Keyboard.current)` ve `InputSystem.settings.editorInputBehaviorInPlayMode = AllDeviceInputAlwaysGoesToGameView` gerekir.
- **Geçici modeller:** anne `ParkAnne01`, kız `KizCocuk01`, Timmy `ParkCocuk01`.
