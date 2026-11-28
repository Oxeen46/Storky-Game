# 🗃️ Storky · Oturum arşivi (1–6)

> Codex döneminde tutulan oturum kayıtları. Değiştirilmeden buraya taşındı (28.11.2026). Güncel durum: [Çalışma günlüğü](../CALISMA_GUNLUGU.md) · Yeni kayıtlar: [Dalga arşivi](DALGALAR.md)

## 🗃️ Oturum arşivi

<a id="oturum-1"></a>

### Oturum 1 · Proje ve leylek temeli

<details>
<summary>Kaynak model, Unity projesi ve depo düzeni</summary>

- Ortak depo ve LFS düzeni kuruldu. Unity URP projesi için Force Text ve Visible Meta Files ayarları kontrol edildi. `Library`, `Temp`, `.slnx` ve Blender yedekleri çalışma çıktısı olarak hariç tutuldu.
- Leylek 2.602’den 1.892 üçgene, 1.511’den 1.116 kaynak vertex’e indirildi. Siluet korunarak 19 kemik, tek palet materyali ve altı animasyonla devam edildi. Idle’da nefes ve baş hareketi, Dive’da bacak toplama ve uzatma düzenlendi.
- Önceki Blender çalışmasında 313 karelik koordinat/ağırlık ve dört döngünün uç poz kontrolleri kaydedildi. Bu aşama kaynak modelin kontrolüydü. Windows açılışında görülen Smart App Control bildirimlerinin durduğunu kullanıcı bildirdi. Sorun dönerse engellenen bileşen yeniden incelenmeli.
- Çalışma günlüğü, README ve ajan yönergeleri kuruldu. İlk dört konu tek oturumda toplandı.

</details>

<a id="oturum-2"></a>

### Oturum 2 · Unity’ye aktarım ve ilk uçuş

<details>
<summary>Rig, dışa aktarma ayarları ve ilk oynanış denemesi</summary>

- Unity Pipeline ve Blender bağlantısı kullanıldı. Seçilen dışa aktarma kaynağı açık bir Blender kopyasıydı. Repodaki `.blend` ile eşitliği doğrulanmadı.
- Kaynakta 1.892 üçgen, 1.116 vertex, 19 kemik, 128×128 palet ve vertex başına en çok iki kemik etkisi ölçüldü. Unity aynı mesh için 1.892 üçgen ve 4.633 vertex raporladı.
- 30 FPS NLA aralıkları Idle 1–61, Walk 62–102, Takeoff 103–175, Fly 176–206, Glide 207–267, Dive 268–313. Karakter FBX aktarımında NLA Strips açık, All Actions ve ek leaf bone kapalı, örnekleme 1, sadeleştirme 0, −Z forward ve Y up kullanıldı. Stüdyo ve referans nesneleri dışarıda bırakıldı.
- Generic rig, Root düğümü ve altı Animator durumu kuruldu. Idle, Walk, Fly ve Glide döngülü, Takeoff ve Dive tek seferlik. 300×300 m eğitim alanı ilk `FlightTest` sahnesiydi ve Oturum 3’te yerini adaya bıraktı.
- Sanal girişlerle temel hareket ve animasyon geçişleri gözlendi. Fiziksel XInput cihazı algılandı. PlayStation ve Switch aile metinleri sanal cihazlarla sınandı. XInput olarak tanıtılan cihazın gerçek markası ayırt edilemeyebilir.
- 1080p/60 FPS ve mesh, kemik, doku bütçeleri başlangıç önerileriydi. Kesin bütçe donanım ölçümüne bırakıldı.

</details>

<a id="oturum-3"></a>

### Oturum 3 · Kuş Adası, deniz ve hareket düzeni

<details>
<summary>Ada aktarımı, hareket ayarı ve ölçülen sonuçlar</summary>

- 600×600 m dış mekân adası; fabrika, mahalle, meydan, çarşı, liman, kırsal alan, deniz feneri ve konma yüzeyleriyle kuruldu. Blender sayımında ağaç kopyaları dahil 14.210 üçgen, 152 görünür mesh ve dört ortak gri materyal vardı. Yol-bina kesişmeleri, rıhtım ve iskele rampaları gözden geçirildi. Metre ölçekli üçgenlenmiş FBX’e kamera, ışık, animasyon ve gizli ağaç prototipi alınmadı.
- Kayıtlı `FlightTest` sahnesindeki leylek korundu. Eski eğitim nesnelerinin yerini ada Prefab’ı ve çevre aldı. Ölçekle büyüyen ağaç kapsülleri mesh collider ile düzeltildi. Deniz sisinin yüzey boyunca hesaplanmasıyla yakın su ve ufuk geçişi iyileştirildi. Gölgeler iki kademeli ve 2048 çözünürlükte, 2× MSAA ve SRP Batcher açık, kamera renk/derinlik kopyaları kapalı. Gerçek zamanlı su yansıması ve kırılma prototip kapsamına alınmadı.
- Özgün yürüyüş klibinin ayak hızı yaklaşık 0,35 m/s iken önceki karakter hızı 4 m/s idi. Ayrı kalibre klibin referansı yaklaşık 0,805 m/s. Animator temposu gerçek kat edilen mesafeyi izliyor. Analog girişte azalıyor, duvarda durunca Idle’a dönüyor. Air Roll gövde kemiği çevresine alındı. Dalış desteği kaybedilen irtifadan birikiyor ve kullanımda tüketiliyor.
- **İlk ada kurulumu.** 18 otomatik Play kontrolü geçti. Başlangıç, klavye/gamepad, kamera, duraklatma, denizden dönüş ve hava akımı test edildi. Bu aşama son hareket ayarından önceydi.
- **Hareket düzenlemesi.** 13 hedefli kontrol geçti. Düz zeminde 112 örnekten ortanca yatay ayak kayması yaklaşık 0,0005 m/s. Roll’da en büyük gövde merkezi farkı yaklaşık 0,006 m, rota sapması 0°. Sıfır stamina senaryosunda hız 36,98’den 49,42 m/s’ye çıktı ve sonraki 1,6 s’de kanat vuruşu olmadan yaklaşık 49,61 m yükselme gözlendi. Bu ölçümler belirtilen test koşullarına ait.
- Son ürün kontrolünde sahne kaydedilmişti, Play kapalıydı ve Unity Console’da hata veya uyarı yoktu. Geçici giriş cihazları kaldırıldı. Hedef donanım performansı ve tüm arazi rotaları ölçülmeyi bekliyor.
- Devir teslim belgeleri yeniden düzenlendi. Güncel kararlar üst tabloda, teknik giriş noktaları dosya haritasında, eski sonuç ve gerekçeler arşivde toplanıyor.

</details>

<a id="oturum-4"></a>

### Oturum 4 · Modelleme standardı ve dayanıklılık göstergesi

<details>
<summary>Model bütçeleri, dayanıklılık halkası ve Play kontrolleri</summary>

- Kuş Adası’nda çatılar hem uzaktan yön bulma hem yakından konma işlevi görüyor. Bu yüzden ayrıntı kararı ekran boyutu, görünme sıklığı, oynanış rolü ve eşzamanlı kopya sayısına bağlandı.
- Kullanıcı, karakter ve greybox’ın baştan yapılabileceğini belirtti. İlk taslaktaki karakter ölçüleri, klip sayısı ve ada düzeni üretim standardından çıkarıldı. Hedef donanım ölçümü ve oyun içi kabul kontrolleri bekliyor.
- GDD üçüncü şahıs kamerayı tanımlıyor. Kullanıcı yakın takip görünümünü ve eski PC sınıfında 180 FPS hedefini netleştirdi. Performansın hedef donanımda doğrulanması bekliyor.
- Kullanıcı, varlık türüne göre LOD0 aralıklarını, oyuncu leyleği için yaklaşık 4.000 üçgen ve tek materyal hedefini onayladı. Unity içi ilk FPS ölçümü bekliyor.
- Bilgi panelinin yerini gövdenin sol üstünü takip eden dayanıklılık halkası aldı. Dolgu harcanan dayanıklılığı kademeli gösterir. Kamera çevrildiğinde veya Air Roll sırasında kanatla çakışma olursa halka boş bir kenara geçer. Renk eşikleri kalan vuruş hakkına bağlandı.
- FlightTest Play modunda kanat vuruşunun dayanıklılığı harcadığı, dolgunun kademeli azaldığı ve yetersiz dayanıklılık uyarısının tetiklendiği doğrulandı. Örneklenen 96 kamera açısı ve Air Roll kombinasyonunda halka görünür kaldı ve modelin ekran sınırlarıyla çakışmadı. UI Toolkit teması eklendikten sonra Play kontrolünde Console 0 hata ve 0 uyarı gösterdi.

</details>

<a id="oturum-5"></a>

### Oturum 5 · Duraklatma, ayarlar ve yatay dönüş

<details>
<summary>Menü kararları, doğrulama ve kullanıcı geri bildirimi</summary>

- `FlightTest` yarı saydam duraklatma menüsü açıyor. Devam et seçili gelir. Ayarlar kategori, ayar satırı ve açıklama sütunlarına ayrılır. Ana menüye dönme düğmesi pasif. Başlangıca dönme ve etkileşim girişleri kaldırıldı. Denize temas edince avluya dönüş sürüyor.
- Ana ses uygulanır. Çevre ve müzik seviyeleri ile Dengeli/Yüksek grafik kalitesi tercih olarak kaydedilir. V-Sync açıkken FPS çubuğu pasiftir. Çubuk 30–360 FPS ve sınırsız seçeneklerini sunar. Kolda sol çubuk birer, sağ çubuk onar FPS değiştirir. Çözünürlük ve ekran modu Windows derlemesine bağlandı.
- Klavye ve kol atamaları ayrı düzenlenir ve çakışan tuşlar takas edilebilir. Fare ve kol kamera hassasiyeti ile ters dikey eksen ayrı ayarlanır. Yatay uçuş dönüşü için varsayılan 2× seçildi. Tam dönüş yetkisinde 65°/s taban hız 130°/s olur. Air Roll 220°/s.
- Kamera ayarlarında takip mesafesi, yükseklik ve hızla uzaklaşma 0–10 ölçeğinde. Varsayılan 5 değerleri sırasıyla 3,6 m, 1,75 m ve en çok 1 m ek mesafeye karşılık gelir. Kamera ayarları duraklatılmış sahnede önizlenebilir ve varsayılanlara dönebilir.
- **Doğrulanan.** Unity Play modunda menü açma ve devam etme, yanlışlıkla kanat vuruşunu önleme, FPS çubuğu, V-Sync geçişi, tuş takası, kamera önizlemesi ve dönüş çarpanı kontrol edildi. Sanal gamepad kullanıldı.
- **Kullanıcı geri bildirimi.** Klavyede hızlı `A/D` veya `W/S` değişimlerinde takılma hissedildi. Kullanıcı kolda aynı sorunu görmedi. Denenen fare, klavye ve takip yumuşatmaları sorunu gidermeyince geri alındı.
- **Bekleyen doğrulama.** Fiziksel kolda menü kullanımı, Windows derlemesinde ekran seçenekleri ve klavyedeki takip takılmasının kaynağı açık. Ada kamera bileşeninin açılışta V-Sync ve FPS değerlerini de yazması ölçümlerde hesaba katılmalı.
- Oyun ve Editor scriptlerine işlevlerine göre Türkçe yorum başlıkları eklendi. Yeni scriptler için aynı düzen [AGENTS.md](../../AGENTS.md) içinde kayıtlı.

</details>

<a id="oturum-6"></a>

### Oturum 6 · İnsan Adası greybox’ı ve Unity aktarımı

<details>
<summary>Yerleşim, Blender kaynağı ve Unity doğrulaması</summary>

- **Kullanıcı geri bildirimi.** İlk taslak referanslardan uzak ve fazla seyrekti. Kullanıcı modelin açık Blender oturumunda baştan kurulmasını istedi. A–J haritasına göre batı terasları, çeşmeli kamu meydanı, güney limanı ve kuzeydoğu çiftliği yeniden yerleştirildi.
- **Modelleme kararı.** Yaklaşık 1.500×1.200 m dokusuz, düz gölgelemeli greybox. 100 konut beş, 291 ağaç üç ortak mesh kullanır. Altı ortak gri materyal yüzey türlerini ayırır. Su ve fener camı için ayrı materyaller kullanılır. Geniş konut bacalarının iç açıklığı 1,9 m.
- **Doğrulanan Blender sonuçları.** Altı inceleme kamerası, on hareketli mesh ve kemiksiz animasyon. Altı dönen parça doğrusal döngü, dört tekne teğetleri eşleşen salınım kullanır. 567 mesh örneğinde 173.641 üçgen, ortak geometri bir kez sayıldığında 59.753 üçgen ölçüldü.
- **Unity aktarımı.** Statik FBX 556 mesh örneği, hareket FBX’i on parça ve 120 saniyelik `HumanIsland_Loop` klibi içerir. Unity içe aktarımında beş konut ve üç ağaç meshinin paylaşımı korundu. Yeni `HumanIsland` sahnesine mevcut oyuncu prefab’ı, kamera, deniz ve arazi, yapı, yol ve köprü çarpışmaları eklendi. `FlightTest` ve build sahne listesi korundu.
- **Doğrulanan Unity sonuçları.** Play modunda oyuncunun meydan zeminine oturduğu, ana kameranın oyuncuya bağlı olduğu ve ada animasyonunun ilerlediği görüldü.
- **Bekleyen doğrulama.** Uçuş ve iniş rotası, Unity vertex ve çizim çağrısı sayımları, temiz LFS klonundan açılış ve hedef Windows donanımında kare süreleri.

</details>
