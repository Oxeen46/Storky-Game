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

- **Başlangıç:** Oyun donar, çizgi roman görünüşüne geçer ve küçülerek ilk panelin yerine oturur; ilk resim onun üstünde belirir. Siyah ekran yok.
- **Her basış tek şey açar:** sıradaki balon, o yoksa sıradaki panel. Panel ilk yazısıyla birlikte gelir. Ses yazısı ("ZZZ…") basış beklemez, öncekiyle gelir. Bir şey açılırken basılırsa hemen tamamlanır. Sayfa bitince sola kayar.
- A / Space / Enter / sol tık ilerletir; B / Esc basılı tutunca bölüm geçilir.
- Bölümün son paneli **canlıdır:** kayıtlı resim ya da ekran görüntüsü değil, kâğıtta açılan pencereden görünen oyunun kendisidir. Son basışta sayfa o panele yaklaşır, çizgi ve nokta görünüşü silinir, kontrol oyuncuya geçer. Bu yüzden bölüm bitince Storky'nin duracağı yer sayfa açılmadan hazır olmalıdır.
- Balon ve anlatıcı kutusu Comic Neue, ses yazısı ve yer levhası Bangers (`Yazitipleri/`, OFL).
- Yazılar metin tablosundadır (`cr.<bölüm>.<sıra>`), görüntüye yazı konmaz.
- Panel dört yandan yaklaşık %6 kırpılır (içinde ağır ağır kaydığı için); önemli şey kenara konmaz.

## Bölümler

| Bölüm | Sayfa | İçerik | Yerde konuşma |
| --- | --- | --- | --- |
| Açılış | Yeniden kurgulanıyor | Şimdiki 2 sayfa (F6) denemedir, Safa aceleye gelmiş buldu. Kesin olanlar: Storky'nin yatakta uyuduğu panel yok; fabrika panelinde oyunun adı değil, köşede "StorkWorks" ve altında "Baby Production Plant" levhası var. | – |
| M1 | 1 | Janice'in turu: karşılama, Cradle Line, dinlenme alanı, kalkış kulesi, şapka → oyun | Omar (kapıda), Simoné (ofiste) |
| M2 | – | – | Omar |
| M3 | 1 panel | "That night…"; ışık arkasında geceye geçer | Omar, Pip |
| M4 | 1 | Rakip kundağı bırakıp kaçar | Simoné |
| M5 | 2 + 1 panel | Timmy ortaya çıkar, bayılır, kundaklanır; teslimat sonrası tek panel | – |
| M6 | 1 panel | Dönüşte ıslanmış Storky | – |
| M7 | 1 | Vardiya uzar, Fizzberry | Simoné |
| M8 | – | – | Janice, Simoné |
| M9 | 3 | Brifing sonrası ve final | Simoné |

Gece görevlerinin hepsi "That night…" paneliyle geceye geçer.

## Nasıl yapılır

- **Oynatıcı:** `Scripts/CizgiRoman/CizgiRoman.cs`; `Oynat(bolum, bitince)`. Süreler bileşende ayarlanır. Görünüş `Materials/CizgiRoman.mat` (kontur, renk kademesi, nokta); panel resimleri ve canlı panel aynı materyali kullanır.
- **Sayfa düzeni:** `Veri/CizgiRoman/` içindeki bölümler `Kaynak/CizgiRoman/BolumKur.cs`'ten kurulur; elle değil oradan değiştirilir, yoksa sonraki kurulum siler.
- **Panel resmi:** `Kaynak/CizgiRoman/PanelCekimi.cs` oyunu oynatırken sahneyi kurar, karakterleri pozlar ve çeker. Gece ışığı orada geçicidir; oyunun gece ayarı görevlerle yapılacak.
- **Deneme tuşları (geçici):** F5 boş şablon, F6 açılış, F7 M1 turu; kolda yön tuşu sol, yukarı, sağ. Unity arka plandayken betikle tuş denemek için `InputSystem.EnableDevice(Keyboard.current)` gerekir. Açılış yeni oyunda henüz kendiliğinden oynamaz.
- **M1 sayfası** repliklerin kısaltılmış hâlidir: "See you tonight, Omar, sweetie" çıkarıldı. Taslak metin yok, hepsi HIKAYE'den.
