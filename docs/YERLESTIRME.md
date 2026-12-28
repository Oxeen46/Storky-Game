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

Yerleşim dosyası her üretimde şu zincirle çıkar: `node PlanCiz.mjs` → `node VillaPlaniUygula.mjs` → `node BolgePlaniUygula.mjs` → `node PropAyikla.mjs` → `node EsyaKurallari.mjs` → `node MeydanPark.mjs` → `node KesifAdalari.mjs` → `node DuzYer.mjs`. Dördüncü adım prop ayıklamadır: katalogda `kullanilmaz` işaretli modeller dünyaya konmaz, iki ana adada her prop türünün nerede kalacağı kurala bağlıdır (kurallar ve gerekçeleri `PropAyikla.mjs` başında). Sonra Unity'de bölgeler yeniden dizilir ve "Storky/Dunya/Canlilari diz" ile "Storky/Dunya/Cim engellerini hesapla" çalıştırılır.

Beşinci adım eşya kurallarıdır (Oturum 39, `EsyaKurallari.mjs`): konut çitleri, park ve bahçe demir çitleri ile isimli giriş kemerleri, lambalar, posta kutuları, koruların dağılımı, dar aralıklar. Kurallar dosyanın içindeki numaralı bölümlerdedir. Önceki adımların taze çıktısına bir kez uygulanır; kendi çıktısının üstünde ikinci kez çalıştırılmaz, önce zincir baştan çalıştırılır. Aralıkları gerçek çarpışmadan ölçer (`CarpismaIzi.json`); model ya da çarpışma değişince Unity'de `Storky/Dunya/Carpisma izlerini yaz` ile yenilenir.

Altıncı adım elle tasarlanan yerlerdir (Oturum 39, `MeydanPark.mjs`): meydanlar, limanlar, StorkWorks, plaj, fener ve kule çevresi, Rookstone Fort, Windmill Knoll. Her yer kendi eski eşyasını kaldırıp yenisini koyar; çakışmaları sonunda "BAK" listesiyle yazar. Çiçek tarhı, teras ve patika çizimini `AraziUret.py yolSeritleri()` yapar; bunlar değişirse o adanın `Yol_<Ada>.fbx` dosyası yeniden üretilir. İşlenmiş dosyada ikinci kez çalışmaz.

Yedinci adım keşif adalarıdır (Oturum 40, `KesifAdalari.mjs`): Twisty Canyon ve Sunny Lagoon baştan yazılır; Rookstone Fort'a müzik köşesi, Windmill Knoll'a bahçe, yol uçları ve korular eklenir. Tek başına yeniden çalıştırılabilir; ana adalara ve adacıklara dokunmaz. Sonunda sıkışma, çakışma, eğim ve boş kalacak yerleri kendisi denetler. Kanyonun, rafların, mesaların ve lagünün biçimi `AraziUret.py`dedir. Arazi değişirse sıra: `KesifAdalari.mjs` → `YukseklikHaritasi.py -- "Ada Adı"` → `KesifAdalari.mjs` → `AraziUret.py` (yalnız o ada) → Unity'de diz.

Son adım düz yerdir (Oturum 44, `DuzYer.mjs`): bank, masa, fıçı, salıncak, dondurma arabası gibi ayaklı eşya eğimde yan yatmaz. Önce 11 m içindeki düz yere, yoksa 18 m içindeki en düz yere kayar; orası da 7°'den dikse kalkar. Tek başına yeniden çalıştırılabilir. Kulübe, kuyu ve araba gibi ağır eşyayı dizici alçak köşesine gömer.

Kişiler bu zincirde değildir: `CanliYerlesim.json` (elle) ve `CanliKalabalik.json` (`CanliKalabalik.mjs` üretir) onları eşyaya göre yazar, eşya kayınca kişi de kayar (TEKNIK bölüm 1). Bir eşya 3 m'den çok yer değiştirirse elle yazılan dosyadaki `yakin` güncellenir; yerleşim zinciri çalıştıysa kalabalık yeniden üretilir.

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

`ek` alanları: `ad` (planın verdiği ad), `teslimat` (adres numarası), `yalniz` (yalnızca o görevde görünür; örnek Görev 10 avcı tekneleri), `ust`, `en`, `gom` (parça o kadar metre gömülür: yamaçta dik duran kaya, kaktüs ve ağaç).

## Yerleşim kuralları (onaylı)

Ne ve neden [KARARLAR](KARARLAR.md) "Dünya"dadır. South Villas'ta onaylanan kurallar bütün dünyada geçerlidir, her bölge kendi türüne uyarlanır (örnek plan `Others/Storky-Others/BolgePlani/SouthVillas_Plan.html`).

| Konu | Kural |
| --- | --- |
| Ana adalar | ~1.500 × 1.200 m, organik kıyılı; Kuş Adası batıda, İnsan Adası doğuda, arası ~3,9 km. Dünya ~10 × 6 km. Featherby'nin batısı ~55 m uçurumlu yayla; Villamar'ın en yükseği Bell Tower Hill. |
| Konma adacıkları | Ana adalar arasında ~650 m arayla 5 tane. Görev 10 avcı tekneleri bunların arasındadır. |
| Kayalıklar | 40 tane, dengeli ama simetrik değil (komşular ~350–600 m), harita kenarında yok: 6 büyük (termikli), 11 orta (8–12 m), 23 küçük (4–7 m). |
| Keşif adaları | Rookstone Fort ~380 × 320 m, Twisty Canyon ~600 × 480, Sunny Lagoon ~520 × 400, Windmill Knoll ~480 × 400. |
| Mahalleler | Evler sıkı mahallelerde; aralarında adı olan park, çayır, tarla ve koru açık kalır. Kuş Adası'nda ~490, Villamar'da ~375 ev; Villamar'da ev arası ~9 m. |
| Karakter evleri | Storky: The Grove. Simoné'nin villası: Cliffside burnu. Omar ve Janice: Old Featherby. Timmy: South Villas. Hammock House (Görev 2): Villamar. |
| Villa sokağı, ön | Garaj yok. Ön bahçe açık çim, çitsiz; kapıdan kaldırıma yürüme yolu; posta kutusu yolun yanında (kırmızı silindir kutu yalnızca meydanda). Kapının iki yanında çalı, geniş evde köşelerde çiçek; bahçe derinse bir süs ağacı (teslimat evinde yok, kapı görünsün). |
| Villa sokağı, arka | Yan ve arka sınırda kesintisiz ahşap çit, kapısız, parçalar üst üste binmez; Featherby'de kuş ölçeğinde. Köşelerde meyve ağacı; bazı evlerde kulübe ya da lavanta (evler kopya olmaz). |
| Villa sokağı, yol | Bordür ile kaldırım arasındaki şeritte iki parselde bir ağaç, sokak başına tek tür. Lambalar ~30 m arayla iki yanda sırayla; kavşakta, kapı önünde ve yürüme yolunda yok. |
| Sokak eşyası | Bank yalnızca parkta, meydanda ve dükkân önünde. Oyuncak ve oyun aleti yalnızca parkta ve Timmy'nin bahçesinde. Kumsalda ve alçak kıyıda ağaç yok. |
| Parklar | Patika, çiçek tarhı, ağaç sırası, bank, piknik masası ya da çardak, çeşme. Oyun alanı kum zeminli, çevresinde bank ve çöp kutusu. |
| Bahçe ve tarla | Meyve bahçesi, zeytinlik ve hobi bahçesinde ağaç sıraları kalır; hepsinin adı vardır. Çit ve ekin kuma gelmez. |
| Old Town | Dükkânlı sokaklar taş döşeli yaya sokağı; kafe masaları doğal dağılır. |
| Ev numarası | Bölge içinde sırayla (Old Town `OT-5`, Riverside `R-30`). |
| Eşya sayısı | Az ve mantıklı; elde model var diye konmaz. |
| Simge yapılar | Plandaki tabanı doldurur (Town Hall 30 × 20 m, Roost Hall 22 × 14, Great Windmill 11 × 11). Küçük gelen model büyütülür. |
| Meyve ve sebze | Yeni tezgâh, araba ve ağaçta 18 parçalık ortak set kullanılır; seçilmiş eski kasa ve yığınlar kendi meyvesiyle kalır. |
| Arazi biçimi | Ana adalarda çayır, koru ve zeytinlikte belirgin tepe, mahallede hafif eğim; yol ve meydan düz, yana yatmaz. Keşif adalarında hafif dalga. Bütün yollarda çarpışma var. |

## Uyulan ölçüler

- Binalar arasında en az 1 m boşluk var ya da bitişik sıra evlerdir; leyleğin sıkışacağı dar aralık bırakılmadı. Kalan tek yer: Old Featherby (-2707, 23), 0,88 m. Unity'de çarpışmayla kapatılır.
- Yollar, kapı önleri, teslimat kapıları, görev noktaları, konma yerleri ve parkur rotaları boştur.
- Beş adacığın ortasında 8 m yarıçaplı açık çim vardır.
- Ana caddelerde (North Avenue, East, South, Harbor, Bell Tower Road) ev yoktur. Araba yoktur.
- Çit ve duvarlar park ve bahçe girişinde, yolda ve patikada açıktır; villa bahçesinin arka çiti kesintisizdir. Patikaya taş basamak konmaz, yol düz rampadır (Safa, Oturum 40); istinat duvarları yolun yamaç tarafına konur.

## Unity'de sıra

1. Yeni ya da değişen model varsa FBX'i `Others/Storky-Others/Modeller/Begendim/`den al, `Storky/Dunya/Prefablari kur` çalıştır. Dosya adı = satırdaki model adı.
2. Arazi değiştiyse yeni arazi FBX'lerini içe aktar.
3. `Storky/Dunya/Bolge dizici` ile değişen bölgeleri diz; elle yapılan değişiklik silinir.
4. Kişileri (`Canlilari diz`), çim engellerini, haritayı ve uzak vekilleri yenile; `Storky/Dunya/Denetim` ile kontrol et ([TEKNIK](TEKNIK.md) bölüm 1).

**Tarlalar:** Buğday ve ayçiçeği tek tek öbek değil, tarla bloğudur (TarlaBugday01–03, TarlaAycicegi01–02). `Kaynak/Dunya/TarlaBirlestir.mjs` öbekleri bloğa çevirir; `PropAyikla.mjs` sonunda kendiliğinden çalışır.

**Bayraklar:** İnsan adasında BayrakDirek01 (mavi, insan simgesi), kuş adasında BayrakDirek02 (yeşil, kuş simgesi).

**Sadeleşme:** Uzaktaki sadeleşmeyi prefab kurucu ayarlar (MODEL_STANDARDI bölüm 5).

**Hareketli parçalar:** prefab kurucu kendisi bağlar (tablo `EsyaHareketKurucu`'da, TEKNIK bölüm 1). Henüz bağlanmayanlar görevle gelecek: AvciTekne01 projektörü ve Salincak01 oturakları. PipBayragi01 projede yok, göreviyle gelir.

## Bilerek yerleştirilmeyenler

- **Yol araziye çizildiği için yedek:** YuruyusYoluKose01.
- **Projeden çıkarılanlar (Oturum 41, 39 model):** hiçbir sahnede, betikte veya görevde kullanılmıyordu. `ModelKatalog.json`'da `"kullanilmaz": true`. Biri gerekirse FBX'i `Others/Storky-Others/Modeller`'den geri konur, işaret kaldırılır, prefab yeniden kurulur.
- **Projeden çıkarılanlar (Oturum 46, 10 model):** Havuz01, BatikTekne02, EskiCizme02, Koltuk01, Yatak01, Gardirop01, PostaKutusu01, SebzeSepeti01, Tabela01, Mandolin01. Geri koyma yolu aynı.
- **Efekt ve oyun nesnesi:** bulutlar (sahnede zaten var); Dalga01, deniz üstünde engel olarak oyun sırasında çıkar.
- **İç mekân ve görev anında çıkanlar:** Kitaplik01, Soba01, MudurMasasi01, MudurKoltugu01, BesikMakinesi01, KumandaPaneli01, MasaLambasi01, MantarPano01 (evde yok, duraklatma ekranı için), DosyaYigini01, Damga01, Mektup01, Caydanlik01, PipKupasi01, FizzberrySisesi01, Mandolin02, Tuba01.

Yer bulunamayan 4 küçük eşya (Plume Square'de bir kiraz ağacı, Hidden Pond'da bir kayık, Rookstone iskele yolunda bir yön direği ve bir halat) konmadı; oyunu etkilemez.
