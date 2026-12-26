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

Bütün sahnelerin sayfa, panel, görsel ve yazı önerisi karar sayfasındadır: `Others/Storky-Others/CizgiRomanPlani/CizgiRomanPlani.html` (öneriler yanındaki `Oneriler.js`'te). Safa orada düzenler ve Kaydet'e basar; dosya İndirilenler'e `Storky_CizgiRomanKararlari.json` adıyla iner. Açılışı Safa düzenledi, ölçü odur; diğer sahneler aynı tempoda yazılmış **öneridir**. Sayfada "taslak" işaretli yazılar HIKAYE'de yoktur, onay bekler.

**Tempo (açılıştan):** Her sayfa tek bir olayı anlatır. Önce yer, sonra kişi, sonra olay gösterilir. Biri şaşırıyorsa yüzü ayrı paneldir. Yeni kişi, işi görülmeden önce adıyla tanıtılır. Panel başına en çok iki kısa yazı.

| Sahne | Sayfa | İçerik | Durum |
| --- | --- | --- | --- |
| Açılış | siyah ekran + 6 | "StorkWorks presents", tek cümle; uyku vakti, soru ve şaşıran anne, masal mı, StorkWorks ve gökte STORKY adı, Storky kim, mektup | Oyunda |
| M1 turu | 4 | Janice, Cradle Line, kule, şapka ve ofis | Oyunda |
| M3 | 2 + 1 | İlk gece; kapıdaki kundak | Öneri |
| M4 | 1 + 2 | Yabancı kurye; yüzleşme | Öneri |
| M5 | 5 + 2 | Timmy; rüya | Öneri |
| M6 | 2 + 1 | Fırtına; ıslak dönüş | Öneri |
| M7 | 3 | Fizzberry | Öneri |
| M8 | 1 + 1 | Müfettiş; acil belge | Öneri |
| M9 | 4 + 2 | Avcılar; başkanın kapısı | Öneri |
| Final | 4 | Altın tüy | Öneri |
| Ortak "That night…" | 1 | Kendi başlangıç sahnesi olmayan geceler: M7 ve teslimat panosu | Öneri |

M2'nin sayfası yoktur.

## Açılış ve Görev 1'in akışı (oyunda)

1. Yeni oyun: siyah ekranda iki yazı (kendiliğinden geçer, basınca hızlanır), sonra 6 sayfa. Müzik yeri hazır, dosyası yok (`Acilis.asset` → `muzik`).
2. Storky evinde. "Mission 1 / Day One" yazısı, hedef "Leave the house".
3. Fabrikaya uçuş; kapının önünde konma halkası. İpuçları yeri gelince bir kez çıkar: yürü, kalk, süzül, hızlan, kon.
4. İçeride Omar; konuşma M1 turuna, turun canlı son paneli ofise bağlanır. Simoné ile konuşma.
5. "Fly to the Cargo Yard"; konunca "Mission complete". M2 henüz yok, oyun serbest devam eder.

Yarıda çıkan son adımdan sürdürür; açılışı bitirmeyen açılışı, konuşmayı bitirmeyen Omar'ı yeniden görür.

## Nasıl yapılır

- **Oynatıcı:** `Scripts/CizgiRoman/CizgiRoman.cs`; `Oynat(bolum, bitince, sonSayfada)`. Süreler bileşende ayarlanır. Görünüş `Materials/CizgiRoman.mat` (kontur, renk kademesi, nokta); panel resimleri ve canlı panel aynı materyali kullanır.
- **Sayfa düzeni:** `Veri/CizgiRoman/` içindeki bölümler `Kaynak/CizgiRoman/BolumKur.cs`'ten kurulur; elle değil oradan değiştirilir, yoksa sonraki kurulum siler.
- **Panel resmi:** Önce `BolumKur` (panelin ölçüsü), sonra çekim, sonra yine `BolumKur` (resimleri bağlar). `Kaynak/CizgiRoman/PanelCekimi.cs` oyunu oynatırken sahneyi kurar, karakterleri pozlar ve çeker. Gece ışığı orada geçicidir; oyunun gece ayarı görevlerle yapılacak.
- **Deneme tuşları (geçici):** F5 boş şablon, F6 açılış, F7 M1 turu; kolda yön tuşu sol, yukarı, sağ. Unity arka plandayken betikle tuş denemek için `InputSystem.EnableDevice(Keyboard.current)` gerekir.
- **Geçici modeller:** anne `ParkAnne01`, kız `KizCocuk01`.
