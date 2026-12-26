# Storky · Anlatım akışı

Oyuncunun hikâyeyi neyle ve ne zaman gördüğü. Hikâyenin kendisi ve replikler [HIKAYE](HIKAYE.md)'dedir; burada yalnızca gösterme biçimi vardır. Yol Safa'nın onayıyla seçildi (Oturum 48); bölüm tablosu taslaktır, her görev yapılırken yeniden bakılır.

## Dört yol

| Yol | Ne zaman | Oyuncu ne görür |
| --- | --- | --- |
| **Çizgi roman sayfası** | Yalnızca oynanamayan anlar: açılış, tur, bayılma, vardiyanın uzaması, final. Görevin başı veya sonu; tek istisna M4'te rakibin kaçtığı an. | Ekran kararır, kâğıt sayfa gelir, paneller basarak açılır. |
| **Yerde konuşma** | Görev verme, rapor, günlük sohbet. | Yakın kamera, isim ve altyazı (HIKAYE bölüm 7). |
| **Görev içi küçük an** | Görev sürerken olan şey. Sayfa açılmaz, oyun bölünmez. | Kısa kamera anı, klip ve altyazı. |
| **Kısa hedef yazısı** | Oyuncudan bir şey isteniyorsa. | Tek satır hedef; uygun yerde Storky'nin kendi kendine söylediği tek satır altyazı. |

Örnek, M3'teki uyuyan baba: Storky konar, baba hamakta mırıldanıp döner (altyazı "Mmm… five more minutes…"), Storky tek ayak üstünde donakalır (`Donakalma`), sonra kontrol geri gelir. Her görevin küçük anı kendi durumuna göre çözülür.

## Sayfanın kuralları

- Her basış bir panel açar, balonlar panelin arkasından sırayla gelir. Panel açılırken basılırsa hemen tamamlanır. Sayfa bitince sola kayar.
- A / Space / Enter / sol tık ilerletir; B / Esc basılı tutunca bölüm geçilir.
- Bölümün son paneli **canlıdır:** kayıtlı resim ya da ekran görüntüsü değil, kâğıtta açılan pencereden görünen oyunun kendisidir. Son basışta sayfa o panele yaklaşır, çizgi ve nokta görünüşü silinir, kontrol oyuncuya geçer. Bu yüzden bölüm bitince Storky'nin duracağı yer sayfa açılmadan hazır olmalıdır.
- Yazılar metin tablosundadır (`cr.<bölüm>.<sıra>`), görüntüye yazı konmaz.
- Panel dört yandan yaklaşık %6 kırpılır (içinde ağır ağır kaydığı için); önemli şey kenara konmaz.

## Bölümler

| Bölüm | Sayfa | İçerik | Yerde konuşma |
| --- | --- | --- | --- |
| Açılış | 2 | Villamar'da uyku vakti, anne ve kız, ay önünde leylek, ada, fabrika ve logo, uyuyan Storky → oyun | – |
| M1 | 1 | Janice'in turu: karşılama, Cradle Line, dinlenme alanı, kalkış kulesi, şapka → oyun | Omar (kapıda), Simoné (ofiste) |
| M2 | – | – | Omar |
| M3 | 1 panel | "That night…"; ışık arkasında geceye geçer | Omar, Pip |
| M4 | 1 | Rakip kundağı bırakıp kaçar | Simoné |
| M5 | 2 + 1 panel | Timmy ortaya çıkar, bayılır, kundaklanır; teslimat sonrası tek panel | – |
| M6 | 1 panel | Dönüşte ıslanmış Storky | – |
| M7 | 1 | Vardiya uzar, Fizzberry | Simoné |
| M8 | – | – | Janice, Simoné |
| M9 | 3 | Brifing sonrası ve final | Simoné |

Toplam yaklaşık 10 sayfa. Gece görevlerinin hepsi "That night…" paneliyle geceye geçer.

## Nasıl yapılır

- **Oynatıcı:** `Scripts/CizgiRoman/CizgiRoman.cs`; `Oynat(bolum, bitince)`. Süreler bileşende ayarlanır. Görünüş `Materials/CizgiRoman.mat` (kontur, renk kademesi, nokta); panel resimleri ve canlı panel aynı materyali kullanır.
- **Sayfa düzeni:** `Veri/CizgiRoman/` içindeki bölümler `Kaynak/CizgiRoman/BolumKur.cs`'ten kurulur; elle değil oradan değiştirilir, yoksa sonraki kurulum siler.
- **Panel resmi:** `Kaynak/CizgiRoman/PanelCekimi.cs` oyunu oynatırken sahneyi kurar, karakterleri pozlar ve çeker. Gece ışığı orada geçicidir; oyunun gece ayarı görevlerle yapılacak.
- **Deneme tuşları (geçici):** F5 boş şablon, F6 açılış, F7 M1 turu; kolda yön tuşu sol, yukarı, sağ. Açılış yeni oyunda henüz kendiliğinden oynamaz.
- **M1 sayfası** repliklerin kısaltılmış hâlidir: "See you tonight, Omar, sweetie" çıkarıldı. Taslak metin yok, hepsi HIKAYE'den.
