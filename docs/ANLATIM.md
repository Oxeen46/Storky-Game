# Storky · Anlatım akışı

Oyuncunun hikâyeyi neyle ve ne zaman gördüğü. Hikâyenin kendisi ve replikler [HIKAYE](HIKAYE.md)'dedir; burada yalnızca gösterme biçimi vardır. Yol Safa'nın onayıyla seçildi (Oturum 48); bölüm tablosu taslaktır.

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

- **Başlangıç:** Oyun donar, çizgi roman görünüşüne geçer ve küçülerek ilk panelin yerine oturur. Oyun içinden girilen sahnelerde ilk panel o donmuş görüntü olarak kalır, üstüne resim gelmez; açılışta ilk panel resimdir. Siyah ekran yok.
- **Her basış tek şey açar:** sıradaki balon, o yoksa sıradaki panel. Panel ilk yazısıyla birlikte gelir. Ses yazısı ("ZZZ…") basış beklemez, öncekiyle gelir. Bir şey açılırken basılırsa hemen tamamlanır. Sayfa bitince sola kayar.
- A / Space / Enter / sol tık ilerletir. Atlama yoktur (Safa, Oturum 48); isteyen art arda basar.
- Bölümün son paneli **canlıdır:** kayıtlı resim ya da ekran görüntüsü değil, kâğıtta açılan pencereden görünen oyunun kendisidir. Son basışta sayfa o panele yaklaşır, çizgi ve nokta görünüşü silinir, kontrol oyuncuya geçer. Bu yüzden bölüm bitince Storky'nin duracağı yer sayfa açılmadan hazır olmalıdır. İlk ve son panel aynı yeri göstermesin diye Storky, sayfa açıkken yeni yerine taşınır.
- Balon ve anlatıcı kutusu Comic Neue, ses yazısı ve yer levhası Bangers (`Yazitipleri/`, OFL).
- Yazılar metin tablosundadır (`cr.<bölüm>.<sıra>`), görüntüye yazı konmaz.
- Panel dört yandan yaklaşık %6 kırpılır (içinde ağır ağır kaydığı için); önemli şey kenara konmaz.

## Bölümler

Bütün sahnelerin sayfa, panel, görsel ve yazı önerisi karar sayfasındadır: `Others/Storky-Others/CizgiRomanPlani/CizgiRomanPlani.html` (öneriler yanındaki `Oneriler.js`'te). Safa orada düzenler ve Kaydet'e basar; dosya İndirilenler'e `Storky_CizgiRomanKararlari.json` adıyla iner. Aşağıdaki sayılar **öneridir**, Safa'nın kararı gelince güncellenir.

| Sahne | Sayfa | İçerik | Yerde konuşma |
| --- | --- | --- | --- |
| Açılış | 5 | Uyku vakti, soru, masal mı, StorkWorks, Storky'nin ilk günü. Kesin olanlar: Storky'nin yatakta uyuduğu panel yok; fabrikada "StorkWorks / Baby Production Plant" levhası var | – |
| M1 | 2 | Janice'in turu, şapka | Omar (kapıda), Simoné (ofiste) |
| Ortak "That night…" | 1 | Gece görevlerinin başında, ortadaki kare göreve göre değişir | – |
| M2, M3, M8 | – | Kendi sahnesi yok; M3 "That night…" ile başlar, uyuyan baba görev içi küçük andır | Omar, Pip, Janice, Simoné |
| M4 | 1 | Rakip kundağı bırakıp kaçar | Simoné |
| M5 | 4 + 1 | Timmy ortaya çıkar, bayılır, kundaklanır; sonunda rüya sanır | – |
| M6 | 1 | Dönüşte ıslanmış Storky | – |
| M7 | 2 | Vardiya uzar, Fizzberry | Simoné |
| M9 | 2 + 1 | Avcı haberi; başkanın kapısı | Simoné |
| Final | 3 | Karşılama, altın tüy, kapanış | – |

## Nasıl yapılır

- **Oynatıcı:** `Scripts/CizgiRoman/CizgiRoman.cs`; `Oynat(bolum, bitince)`. Süreler bileşende ayarlanır. Görünüş `Materials/CizgiRoman.mat` (kontur, renk kademesi, nokta); panel resimleri ve canlı panel aynı materyali kullanır.
- **Sayfa düzeni:** `Veri/CizgiRoman/` içindeki bölümler `Kaynak/CizgiRoman/BolumKur.cs`'ten kurulur; elle değil oradan değiştirilir, yoksa sonraki kurulum siler.
- **Panel resmi:** `Kaynak/CizgiRoman/PanelCekimi.cs` oyunu oynatırken sahneyi kurar, karakterleri pozlar ve çeker. Gece ışığı orada geçicidir; oyunun gece ayarı görevlerle yapılacak.
- **Deneme tuşları (geçici):** F5 boş şablon, F6 açılış, F7 M1 turu; kolda yön tuşu sol, yukarı, sağ. Unity arka plandayken betikle tuş denemek için `InputSystem.EnableDevice(Keyboard.current)` gerekir. Açılış yeni oyunda henüz kendiliğinden oynamaz.
- **M1 sayfası** repliklerin kısaltılmış hâlidir: "See you tonight, Omar, sweetie" çıkarıldı. Taslak metin yok, hepsi HIKAYE'den.
