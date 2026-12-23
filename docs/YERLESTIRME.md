# Storky · Yerleştirme

Dış dünyadaki her modelin yeri, yönü ve ölçeği hesaplandı. Unity'de elle karar verilecek bir yer kalmadı; aşağıdaki dosyalar okunup dizilir. Görsel hâli: [DunyaPlani.html](DunyaPlani/DunyaPlani.html) (bölge çizimlerine tıklayınca büyür; her bölgenin altında model listesi vardır).

## Dosyalar

| Dosya (`Kaynak/Dunya/`) | Ne işe yarar |
| --- | --- |
| `Yerlesim.json` | Elle yazılan tasarım: yollar, alanlar, yapılar, görev noktaları. **Değişiklik burada yapılır.** |
| `YerlesimUret.mjs`, `DekorUret.mjs`, `OzelYerler.mjs`, `DenizUret.mjs` | Evleri ve ağaçları; sokak, bahçe ve tarla eşyasını; tek tek yazılmış yerleri; adacıkları ve denizi yerleştiren kurallar |
| `Yerlestirme.json` | **Unity'nin okuyacağı dosya:** evler, yapılar, köprüler, ağaçlar ve bütün eşya. Üretilir, elle düzenlenmez |
| `Yerlesim_Uretilen.json` | Yollar, alanlar, parseller, görev ve teslimat noktaları, kapı yerleri |
| `ModelKatalog.json` | Her modelin kaynak FBX'i, taban ölçüsü, yüksekliği, üçgeni ve çarpışması olup olmadığı. Hangi sürümün kullanılacağını da bu dosya söyler |

Plan değişince sıra: `node PlanCiz.mjs` → `blender -b --factory-startup -P YukseklikHaritasi.py` → `node PlanCiz.mjs` → gerekiyorsa `AraziUret.py`. Arazi değişince Unity'de bölgeler yeniden dizilir, çim engelleri, harita ve uzak vekiller yenilenir (MODEL_STANDARDI bölüm 5).

`Yerlesim.json` alanları (Oturum 38): yolda `yaya: true` taş döşeli dükkân sokağıdır; `teraslar` yolun sonundaki seyir dairesidir. Tarla ve hobi bahçesi çiti kendiliğinden kapalı çizilir, her kenarın ortasında 2 çitlik boşluk kalır; çit ve ekin kuma gelmemelidir.

Yerleşim dosyası her üretimde şu zincirle çıkar: `node PlanCiz.mjs` → `node VillaPlaniUygula.mjs` → `node BolgePlaniUygula.mjs` → `node PropAyikla.mjs` → `node EsyaKurallari.mjs` → `node MeydanPark.mjs` → `node KesifAdalari.mjs`. Dördüncü adım prop ayıklamadır (Oturum 36): katalogda `kullanilmaz` işaretli modeller dünyaya konmaz, iki ana adada her prop türünün nerede kalacağı kurala bağlıdır (kurallar ve gerekçeleri `PropAyikla.mjs` başında). Sonra Unity'de bölgeler yeniden dizilir ve "Storky/Dunya/Cim engellerini hesapla" çalıştırılır.

Beşinci adım eşya kurallarıdır (Oturum 39, `EsyaKurallari.mjs`): konut çitleri, park ve bahçe demir çitleri ile isimli giriş kemerleri, lambalar, posta kutuları, koruların dağılımı, dar aralıklar. Kurallar dosyanın içindeki numaralı bölümlerdedir. Önceki adımların taze çıktısına bir kez uygulanır; kendi çıktısının üstünde ikinci kez çalıştırılmaz, önce zincir baştan çalıştırılır. Aralıkları gerçek çarpışmadan ölçer (`CarpismaIzi.json`); model ya da çarpışma değişince Unity'de `Storky/Dunya/Carpisma izlerini yaz` ile yenilenir.

Altıncı adım elle tasarlanan yerlerdir (Oturum 39, `MeydanPark.mjs`): meydanlar, limanlar, StorkWorks, plaj, fener ve kule çevresi, Rookstone Fort, Windmill Knoll. Her yer kendi eski eşyasını kaldırıp yenisini koyar; çakışmaları sonunda "BAK" listesiyle yazar. Çiçek tarhı, teras ve patika çizimini `AraziUret.py yolSeritleri()` yapar; bunlar değişirse o adanın `Yol_<Ada>.fbx` dosyası yeniden üretilir. İşlenmiş dosyada ikinci kez çalışmaz.

Son adım keşif adalarıdır (Oturum 40, `KesifAdalari.mjs`): Twisty Canyon ve Sunny Lagoon baştan yazılır; Rookstone Fort'a müzik köşesi, Windmill Knoll'a bahçe, yol uçları ve korular eklenir. Tek başına yeniden çalıştırılabilir; ana adalara ve adacıklara dokunmaz. Sonunda sıkışma, çakışma, eğim ve boş kalacak yerleri kendisi denetler. Kanyonun, rafların, mesaların ve lagünün biçimi `AraziUret.py`dedir. Arazi değişirse sıra: `KesifAdalari.mjs` → `YukseklikHaritasi.py -- "Ada Adı"` → `KesifAdalari.mjs` → `AraziUret.py` (yalnız o ada) → Unity'de diz.

`Yerlesim_Uretilen.json`daki ek alanlar: `duzler` (kamp, yıkıntı, kaya altı için düzleştirilen yer; `sev` düzlükten yamaca geçiş boyudur), yapıda `sev` (aynı iş, tek yapı için), yolda `sivri: true` (patikanın iki ucu incelerek biter).

## Satırın okunuşu

`adalar → ada → "Bölge/Tür" → [model, x, y, z, yaw, olcek, kural, ek]`

- **x, z, y:** dünya metresi; doğu, kuzey, yükseklik. Unity'deki X, Z ve Y ile aynıdır.
- **yaw:** Unity Y dönüşü (derece). Modelin önü Blender'da +Y, Unity'de +Z'dir.
- **olcek:** her eksende aynı. `ek.en` varsa yalnızca X ayrıca onunla çarpılır (çit ve duvar parçası aralığa tam otursun diye).
- **Bölge** adı `Ada` ise parça bir bölgeye girmiyordur (kıyı, deniz ya da keşif adası). Sahnedeki gruplar bu adlarla kurulur.

## Kurallar: yükseklik ve eğim

Dosyadaki y, 2,5 m aralıklı yükseklik haritasından gelir. "Işınla" yazan satırlarda son yükseklik Unity'de arazi çarpışmasından bulunur.

| Kural | Ne yapılır |
| --- | --- |
| `zemin` | Işınla yere oturur, dik durur |
| `bina` | Işınla yere oturur, dik durur. Altında arazi düzlüğü vardır |
| `egik` | Işınla oturur; yalnızca kendi X ekseni boyunca yamacı izler (çit, duvar, asma sırası). Kayma ile yapılır, dikler dik kalır |
| `yatik` | Işınla oturur; iki yönde araziye yatar (kaya, kütük, deniz kabuğu) |
| `sabit` | y olduğu gibi kullanılır (köprü, rıhtım, balon, değirmen kanadı) |
| `duvar` | y olduğu gibi; pivot duvar yüzeyindedir (duvar feneri, adres tabelası) |
| `ustunde` | Başka bir eşyanın üstündedir: ışınla bulunan yer + `ek.ust` metre |
| `sazlik` | Bataklık tahta yolu; y olduğu gibi |
| `su` | Göl ya da nehir yüzeyi; y olduğu gibi |
| `deniz` | Deniz yüzeyi, y = 0 (tekne, iskele, şamandıra) |
| `havada` | y olduğu gibi (kartpostallar) |

`ek` alanları: `ad` (planın verdiği ad), `teslimat` (adres numarası), `yalniz` (yalnızca o görevde görünür; örnek M9 avcı tekneleri), `ust`, `en`, `gom` (parça o kadar metre gömülür: yamaçta dik duran kaya, kaktüs ve ağaç).

## Uyulan ölçüler

- Binalar arasında en az 1 m boşluk var ya da bitişik sıra evlerdir; leyleğin sıkışacağı dar aralık bırakılmadı. Kalan tek yer: Old Featherby (-2707, 23), 0,88 m. Unity'de çarpışmayla kapatılır.
- Yollar, kapı önleri, teslimat kapıları, görev noktaları, konma yerleri ve parkur rotaları boştur.
- Beş adacığın ortasında 8 m yarıçaplı açık çim vardır.
- Ana caddelerde (North Avenue, East, South, Harbor, Bell Tower Road) ev yoktur. Araba yoktur.
- Çit ve duvarlar bahçe kapısında, yolda ve patikada açıktır. Patikaya taş basamak konmaz, yol düz rampadır (Safa, Oturum 40); istinat duvarları yolun yamaç tarafına konur.

## Unity'de sıra

1. `Others/Storky-Others/Modeller/Begendim/` içindeki 431 FBX'i al, prefab yap. Dosya adı = satırdaki model adı. Üçgeni çok ve sayısı fazla olanlara (aşağıda) LOD kur.
2. Arazi FBX'lerini koy: `Others/Storky-Others/Modeller/Begendim/Arazi/` (iki ana ada, 4 keşif adası, 5 adacık, 40 kayalık, yollar, nehirler).
3. Başlangıç yerini Safa söyler (öneri: South Villas). Dizince hızı ölç.
4. Safa onaylayınca bölge bölge devam et.
5. Hareketli parçaları bağla (aşağıda).

**Tarlalar:** Buğday ve ayçiçeği tek tek öbek değil, tarla bloğudur (TarlaBugday01–03, TarlaAycicegi01–02). `Kaynak/Dunya/TarlaBirlestir.mjs` öbekleri bloğa çevirir; `PropAyikla.mjs` sonunda kendiliğinden çalışır.

**Bayraklar:** İnsan adasında BayrakDirek01 (mavi, insan simgesi), kuş adasında BayrakDirek02 (yeşil, kuş simgesi).

**Sadeleşme:** Uzaktaki sadeleşmeyi prefab kurucu ayarlar (MODEL_STANDARDI bölüm 5). Model model sayılar: [ModelSayim.md](DunyaPlani/ModelSayim.md) (Oturum 27, eski).

**Hareketli parçalar:** CanKulesi02 (can), AvciTekne01 (projektör), YelkenliKus01 (yelken), MeyveTezgahi01 (tente), PipBayragi01 ve Hamak01 (kumaş), Salincak01 (oturaklar), DegirmenKanat01. Pivot ayrıntısı: `Others/Storky-Others/YeniVarliklar/2026-12-13_OKUBENI.md`.

## Bilerek yerleştirilmeyenler

- **Yol araziye çizildiği için yedek:** YuruyusYoluKose01.
- **Aynı işin ikinci modeli:** BatikTekne02, EskiCizme02.
- **Projeden çıkarılanlar (Oturum 41, 39 model):** hiçbir sahnede, betikte veya görevde kullanılmıyordu. `ModelKatalog.json`'da `"kullanilmaz": true`. Biri gerekirse FBX'i `Others/Storky-Others/Modeller`'den geri konur, işaret kaldırılır, prefab yeniden kurulur.
- **Efekt ve oyun nesnesi:** bulutlar (sahnede zaten var); Dalga01, deniz üstünde engel olarak oyun sırasında çıkar.
- **İç mekân ve görev anında çıkanlar:** Gardirop01, Kitaplik01, Koltuk01, Yatak01, Soba01, MudurMasasi01, MudurKoltugu01, BesikMakinesi01, KumandaPaneli01, MasaLambasi01, MantarPano01, DosyaYigini01, Damga01, Mektup01, Caydanlik01, PipKupasi01, FizzberrySisesi01, Mandolin01 ve 02, Tuba01.

Yer bulunamayan 4 küçük eşya (Plume Square'de bir kiraz ağacı, Hidden Pond'da bir kayık, Rookstone iskele yolunda bir yön direği ve bir halat) konmadı; oyunu etkilemez.
