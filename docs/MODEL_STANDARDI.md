# 🧱 Storky · Model ve optimizasyon standardı

Oyundaki her 3D varlık (elle, Blender'da ya da yapay zekâyla üretilmiş) bu standarda uyar. Sayılar Oturum 33'te dünyadaki gerçek modeller ölçülerek yeniden yazıldı; derlemedeki ölçüme göre güncellenir. Oyun kararları [KARARLAR](KARARLAR.md)'dadır; bu belge yalnızca varlıkların nasıl üretileceğini söyler.

## 1. Temel ilkeler

1. **Önce silüet.** Oyuncu dünyayı çoğunlukla havadan ve hızla görür. Bir varlık önce dış hattıyla tanınmalı; iç ayrıntı en son gelir.
2. **Üçgeni hak edene ver.** Üçgen yalnızca kamerada görülen silüete, bükülen ekleme ve oyuncunun dokunduğu yüzeye harcanır.
3. **Doku yerine renk.** Dünya tek bir ortak renk paletiyle boyanır. Normal map, PBR haritası ve fotoğraf dokusu yok. Tek istisna arazidir: palet renginin üstüne sade zemin dokusu çarpılır (bölüm 7, 9).
4. **Tekrar et, çoğaltma.** Aynı mesh ve aynı materyal ne kadar çok kullanılırsa oyun o kadar hızlı ve küçük olur. Yeni bir model yapmadan önce mevcut kitten üretilip üretilemeyeceğine bakılır.
5. **Ölçmeden kabul yok.** Her varlık bütçe tablosuna ve kabul listesine göre kontrol edilir (bölüm 12).

## 2. Görsel dil

| Konu | Kural |
| --- | --- |
| Gölgeleme | Çevre (arazi, kaya, bina, ağaç) düz gölgelidir: yüzeyler belirgin faset görünür. Karakterler yumuşak gölgelidir; yalnızca gaga ucu, tırnak ve giysi kenarı gibi yerlerde sert kenar kullanılır. Kontur çizgisi yok. |
| Biçim | Büyük, okunaklı, iri fasetli kütleler. Kayalar birkaç büyük yüzlü yuvarlak blok; çamlar üst üste konmuş koniler; yapraklı ağaçlar fasetli top kümeleri. Küçük süs çıkıntıları yerine renk alanı kullanılır. |
| Renk | Doygun ama yumuşak, sıcak palet; çimen yeşili, deniz turkuazı ve turuncu-kiremit çatılar arasında net ton karşıtlığı. Aynı tür nesne her yerde aynı renk ailesini kullanır (bütün kiremitler aynı kırmızı aileden). |
| Yüzey canlılığı | Geniş yüzeylerde (arazi, çimen, yaprak) renk, birbirine çok yakın tonlarla geniş ve yumuşak alanlar halinde değişir; komşu üçgenler arasında rastgele ton sıçraması yapılmaz (gürültülü, eski oyun görünümü verir). Şekli ve fasetleri ışık gösterir. Kaya ve uçurumlar yatay katmanlarla boyanır. Çiçek ve çimen ayrıntısı arazi rengiyle değil, ayrı küçük nesnelerle verilir (Oturum 12). |
| Su | Düz renkli, sığda açık turkuaz, derinde koyu mavi. Kıyıda ve kayaların çevresinde beyaz köpük şeridi. |
| Işık | Gerçek zamanlı tek güneş ışığı, sabit öğleden sonra açısı; hafif kademeli geçiş. Ortam ışığı gök renginden. Lightmap yok (boyutu şişirir; gün döngüsü olmadığı için de gerek yok). |
| Atmosfer | Uzaklık arttıkça renkler gök rengine karışır (yükseklik ve mesafe sisi). Adalar uzaktan yumuşak, yakından canlı görünür. |
| Son işlem | Hafif renk ayarı ve ton eşleme, düşük bloom, hafif kenar kararması. Ekran alanı ortam kapatması (SSAO, derinlikten, opak çizimden sonra; sahne ikinci kez çizilmez): köşeler ve ağaç altları hafif kararır. Uçuşta alan derinliği (bulanıklık) yok. |
| Yazı | Modellerde okunur yazı yok. Tabela, afiş ve dükkân işaretleri sembol, şekil ve renkle anlatılır; oyun dili değişse de model değişmez. |
| Saydamlık | Mümkün olduğunca yok. Yapraklar, çitler ve camlar katı mesh'tir. Alpha yalnızca VFX, su ve arayüzde. |
| Kenar yumuşatma | Fasetli dünyada kenarlar çok göze çarpar; kenar yumuşatma şart (bölüm 14). |

## 3. Ölçek, yön ve pivot

| Konu | Kural |
| --- | --- |
| Birim | 1 Unity birimi = 1 m. Blender'da Metric, Unit Scale 1,0, uzunluk metre. |
| Referans ölçüler | Leylek boyu ~1,1 m, kanat açıklığı ~2,0 m (gerçek beyaz leylek: boy 1,0–1,25 m, kanat 1,55–2,15 m). İnsan ~1,75 m. Kapı 2,1 × 0,9 m. Kat yüksekliği 3,0 m. Ağaç türe göre üç boy: küçük 4–6 m (zeytin, meyve, çalımsı), orta 7–10 m (meşe, fıstık çamı), büyük 11–14 m (çınar, selvi, kavak); gerçeğinden biraz küçük, leylek dünyada kaybolmaz. İnsan evi Amerikan tarzı bahçeli ev boyunda: taban ~14 × 11 m, iki kat, mahya ~8 m (Oturum 15 ölçek denemesi). |
| Ölçü kontrolü | Modelleme sırasında yanına 1,1 m'lik basit bir leylek silüeti konur; işi bitince silinir. |
| Yön | Model Unity'de +Z'ye bakar; bunun için Blender'da +Y'ye bakar (Blender'ın arka görünümünden yüzü görünür). Eksen eşleşmesi: Blender X → Unity X, Blender Y → Unity Z, Blender Z → Unity Y (Oturum 11 denemesi). Unity'ye gelince rotasyon 0/0/0, ölçek 1/1/1 olmalı. |
| Pivot | Zemindeki tabanın ortasında. Karakterde iki ayağın arası. Kapı ve kapakta menteşe. Modüler parçalarda ızgara köşesi. |
| Izgara (İnsan Adası) | Modüler parçalar 0,5 m ızgaraya oturur; duvar modülü 2 m, kat 3 m. |
| Kuş Adası ölçeği | Kuş evleri, insan evlerinin insana oranıyla leyleğe göre ölçeklenir: 1,1 / 1,75 ≈ **0,63**. Kapı ~1,3 × 0,6 m, kat ~1,9 m, duvar modülü 1,25 m; ızgara 0,25 m. Kuş Adası kiti bu ölçülerde ayrıca modellenir; insan kiti küçültülerek kullanılmaz. Sokak genişliği, meydanlar, çitler ve diğer yapılar da aynı orana uyar; Kuş Adası kasabası sıkı ve küçük ölçeklidir. |
| Transform | Dışa aktarmadan önce bütün rotasyon ve ölçek uygulanmış (Apply) olmalı. Sahnede prefab ölçeği 1'dir; ölçekle oynanarak "yeni model" üretilmez. |

## 3a. İç mekânlar

- Açık dünyadaki hiçbir modelin içi yoktur. Kapılar kapalı, pencereler opaktır.
- Girilebilen az sayıdaki yerde etkileşim tuşu → siyah ekran → ayrı iç mekân sahnesi açılır. Çıkışta aynı geçişle kapının önüne dönülür.
- İç mekân, dış modelin boyutuna uymak zorunda değildir; ama pencere sayısı ve konumu dış görünüşle tutarlıdır.
- İç mekân aynı palet ve materyalleri kullanır. Bir iç sahnenin toplamı ~50.000 üçgeni geçmez.
- Pencereden dışarısı: evin açık dünyadaki gerçek konumundan alınmış 360° görüntü (küp harita), pencerelerin arkasında gösterilir. Her girilebilir yer için bir kez üretilir.
- Yeni girilebilir yer eklemek için dış modelde ek tasarım gerekmez: kapının önüne etkileşim noktası konur ve yeni iç sahne bağlanır.

## 4. Üçgen bütçeleri

Sayılar Unity'ye giren tam ayrıntılı hâlin (LOD0) üçgenleridir. Bütçe modelin kaç kez tekrarlandığına göre değişir: sahnede binlerce kopyası olan bir eşyanın her üçgeni binlerce kez çizilir, tek bir simge yapınınki bir kez. Görünüm için model bazında biraz aşılabilir; çok aşan model ağır modeller listesine girer ve indirilir. "Dünyada" sütunu Oturum 33 ölçümüdür.

| Varlık | Üçgen | Uzakta | Dünyada (Oturum 33) |
| --- | ---: | --- | --- |
| Oyuncu leyleği | 3.000–5.000 | Yok | Storky |
| Leylek ve kuş NPC | 2.000–4.500 | Mesh LOD | Leylek kadrosu 4.048–4.466. Yavru kuş ve ördek yavrusu 500–1.200. |
| İnsan NPC | 2.500–4.000 | Mesh LOD | Henüz yok |
| Kundaktaki bebek | 150–400 | Yok | Yalnızca kundak; yüz yok |
| İnsan evi (dış kabuk) | 400–2.000 | Mesh LOD | 370–2.078 |
| Kuş evi | 250–1.200 | Mesh LOD | 250–350; KazikliKusEvi01/02 ~3.300 (Oturum 37) |
| Simge yapı (fabrika, fener, kule, meclis) | 1.000–6.000 | Mesh LOD | Fabrika 8.196 ve fener 4.482 (Oturum 37), BelediyeBinasi02 13.499 |
| Büyük yapı parçası (iskele, köprü, rıhtım, bant) | 500–3.000 | Mesh LOD | İskeleler 850–1.400; AhsapKopru02 2.808 |
| Ağaç | 150–1.500 | Mesh LOD | Orta değer ~200; Kiraz01 983 |
| Kaya, çalı | 30–300 | Mesh LOD | |
| Çok tekrarlanan küçük dekor (100'den çok kopya: çit, lamba, saksı, posta kutusu) | 20–300 | Gizlenir | CitAhsap01 82 × 6.589 kopya (Oturum 37) |
| Az tekrarlanan küçük dekor (tezgâh, tekne, heykel, oyun aleti) | 100–1.500 | Gizlenir | MeyveTezgahi01 3.374, DaisyTeknesi02 6.972 |
| Ekin, bitki sırası, çiçek öbeği (binlerce kopya) | 20–300 | Gizlenir | DomatesSirasi01 760, CicekObekBeyaz01 212. Buğday ve ayçiçeği tek tek bitki değil tarla bloğudur (TarlaBugday01 9 × 6 m, 1.322 üçgen; uzakta düz kütle) |
| Ana ada arazi parçası (250 × 250 m) | 6.000–13.000 | Mesh LOD | 83 parça, orta değer ~7.300; ağ ~5 m |
| Keşif adası, adacık, kayalık (tek parça arazi) | 10.000–100.000 | Mesh LOD | Kayalıklar ~14–21 bin, keşif adaları 88–97 bin |
| Uzak vekil (bir bölgenin bütün modelleri tek parça) | En fazla ~30.000 | — | 34 bölge ve 2 ana ada arazisi, toplam ~568 bin (Oturum 41, bölüm 5) |
| Gök bulutu | Küçük ~100, orta ~160, büyük ~240, çok büyük ~320 | Yok | Boy 30 / 60 / 115 / 205 m (Oturum 16) |
| Termik bulutu | 50–200 | Yok | |

**Bir karede görünen toplam:** hedef en fazla ~1,5 milyon üçgen (gölge dahil). Hesapta kopya sayısı da sayılır: 4.900 çit × 1.500 üçgen = 7,3 milyon, 4.900 × 200 = 1 milyon.

## 5. LOD ve görünürlük

| Konu | Kural |
| --- | --- |
| Yöntem | Her model tek parça teslim edilir. Uzaklaştıkça dört basamak vardır: tam model → Unity'nin kendi sade hâli (Mesh LOD, "Generate Mesh LODs") → orta mesafe hâli (yalnızca ağır modellerde, aşağıda) → bölge vekili. Hepsi üretilir; teslim edilen modele elle sade hâl eklenmez. |
| Orta mesafe hâli | Ağır ve çok kopyalı modelde Mesh LOD renk sınırı yüzünden duruyorsa (en az 400 üçgen, kopyalarıyla en az 12.000) rengi koruyan bir sade hâl üretilir (`SadeHal`, `Models/Sade/<Ad>.obj`, üçgenin ~%15–45'i) ve LOD Group'la bağlanır. Geçiş mesafesi boyun 12 katı, 45–130 m. Üretim: menü "Storky/Dunya/Uzak vekiller" 4 → `UzakVekil.py -- i/n sade` → 5. Model değişirse sade hâli de yenilenir. |
| İstisna | Bu yol bir modelin silüetini bozarsa o modelin sade hâli `Models/Sade`'den silinir ve prefabı yeniden kurulur. Unity'nin en sade hâli boydan bağımsız ~60 üçgene iner; büyük yapılarda bu yüzden geçiş göze batarsa (kale kapısı "git gel") önce o modelin en sade kademe sayısı azaltılır. |
| Küçük dekor | Uzakta tamamen gizlenir. Prefab kurucu en uzun kenarı 4,6 m'ye kadar olan dekoru (yapı, ev, ağaç, tekne değil) seçer, LOD Group kurar (`DekorGizleme.Kur`) ve gölgesini kapatır. Gizlenme mesafesi boya göredir (Oturum 41): en uzun kenarın 120 katı, en az 80 m, en çok 300 m; eşya o uzaklıkta ekranda ~8 piksele inmiştir. Son %12'lik payda noktalanarak silinir, birden kaybolmaz. Bu modellerde Mesh LOD de açık kalır; ikisi birlikte çalışır. Kamera katman mesafesi kullanılmaz; GPU Resident Drawer'da desteği yok. |
| Buğday tarlası | Gizlenmez; 160 m'den sonra üstü alçak piramitli düz bir kütleye geçer (`TarlaSade`). |
| Sadeleşme gecikmesi | `meshLodSelectionBias` yalnızca yakından bozulan modelde kullanılır. Şimdi çiçek, buğday, lamba gibi dekorlarda −2 / −3 var; ağır modeller işinde gözden geçirilir. |
| Renk sınırı | Unity'nin en sade hâlleri palet renklerini siler (cam, panjur, çiçek kaybolur). `LodRenkSiniri` her modelde sade hâlin yüzey rengini tam hâlle karşılaştırır ve rengin bozulduğu kademeden önce durdurur (`maximumMeshLod`, modelin `.meta`sında). Prefab kurucu kendiliğinden uygular; model değişip sınır gevşetilecekse menü "Storky/Dunya/LOD renk sinirini bastan hesapla". Bu yüzden çoğu model uzakta da tam ayrıntıda çizilir; üçgen bütçesine uymak daha da önemlidir (Oturum 37). |
| Geçiş kontrolü | Geçiş normal uçuş hızında (12–18 m/s) izlenir; göze batan sıçrama varsa Mesh LOD kalitesi veya eşiği ayarlanır. |
| Uzak vekiller | Her bölge sahnesinin tek parça sade hâli (vekil) var; keşif adaları dahil (Oturum 41). Kamera bölgenin sınırından 450 m uzaklaşınca bölgedeki bütün modeller kapanır, vekil görünür; 400 m'de geri döner. İki ana adanın arazisi için mesafe 800 m, dönüş 750 m. Yalnızca renderer kapanır (çarpışma kalır), karede en fazla 300 parça işlenir; vekil, asılların hepsi açılana kadar durur (`UzakVekiller`, `Dunya` sahnesinde). Gölge düşürmez. Bir bölge gözle görülür değişince yeniden üretilir: menü "Storky/Dunya/Uzak vekiller" 1 → `blender -b --factory-startup -P Kaynak/Blender/UzakVekil.py -- i/n` (n parça aynı anda çalışabilir) → 2 → 3. |
| Uzak sınır | Kameranın görüş mesafesi ~6.000 m; diğer ana ada her yerden silüet olarak görünür ve yön bulmaya yardım eder. Uzaklık arttıkça atmosfer sisi renkleri gök rengine çeker; harita kenarındaki yoğun sis ayrıdır. |
| Gölge | Gölge mesafesi 300 m, 4 kademe, 4096, yumuşak kenar; uçuş yüksekliğinde de yer gölgeleri görünür. Küçük dekor, tarlalar, yollar, bulutlar ve uzak vekiller gölge düşürmez. |

## 6. Topoloji ve mesh temizliği

- Dışa aktarılan mesh'te n-gon yok; Blender kaynağında quad korunur, dışa aktarırken üçgenlenir.
- Görünmeyen yüzler silinir: zemine gömülen alt yüzler, bitişik duvarların arası, binanın iç tarafı. Silmeden önce alttan uçuş, yamaç yerleşimi ve gölge kontrol edilir.
- Manifold olmayan kenar, ters normal, çakışık vertex, boşta vertex ve sıfır alanlı yüz yok.
- Karakterlerde kanat kökü, omuz, dirsek, diz ve boyunda bükülmeyi taşıyacak kenar halkaları bulunur; diğer yerlerde sadelik esastır.
- Düz gölgeli çevrede her sert kenar Unity'de vertex sayısını artırır. Bu beklenen bir durumdur; ama bütçeye Unity'deki vertex sayısı yazılır, Blender'daki değil.

## 7. Renk paleti ve materyal

| Konu | Kural |
| --- | --- |
| Çevre paleti | `Palet_Dunya` (`UnityProject/Assets/_Game/Textures/Palet_Dunya.png`): 256 × 256 px, 16 × 16 px'lik düz renkli hücreler; her satır bir renk ailesi, tonlar satırdaki komşu hücrelerde. Hücre yerleri sabittir (aşağıdaki düzen). Boş hücreler magentadır; modelde magenta görünürse UV boş hücreye düşmüştür. |
| Karakter paleti | `Palet_Karakter`: 256 × 256 px; leylek, kuş NPC'ler, insanlar, hayvanlar ve bebek aynı paleti paylaşır. Düzen aşağıda. |
| Kaynak | İki paletin tek kaynağı `Kaynak/Blender/PaletUret.py` (Blender'da `uret()`); her hücrenin rengi ve adı oradadır. `uret()` dolu bir hücrenin değiştiğini görürse dokuyu yazmaz. Etiketli görünüm (her hücrenin adı ve renk kodu): [Palet_Dunya](Paletler/PaletDunya_Etiketli.png) · [Palet_Karakter](Paletler/PaletKarakter_Etiketli.png). Palet değişince `etiket_sayfasi(yol, hangi)` ile yeniden üretilir (Edge headless ile PNG). |
| Materyal | Çevre için tek opak materyal `Dunya`; arazi ve yollar için onun zemin dokulu hâli `Arazi` (aynı palet, aynı ışık), karakterler için tek materyal `Karakter`. Parlayan pencere ve fener ışığı için aynı düzende bir parlama haritası kullanan `Dunya_Parlak` varyantı. |
| UV | Her yüzün UV'si ait olduğu renk hücresinin merkezinde. Ton değişimi için yüz komşu hücreye taşınır. |
| Doku ayarı | Mipmap kapalı, Point (Closest) filtre, Clamp, sıkıştırma yok (256 px tek doku ~256 KB). |
| Renk çeşitliliği | Aynı evin farklı renkli sürümü, UV'si başka hücreye kaydırılmış ayrı bir mesh'tir. Nesne başına materyal özelliği değiştirilmez; bu toplu çizimi bozar. |
| Ayrı shader alan yüzeyler | Deniz, dalgalar, termik VFX, bulut, gökyüzü, 3D çim ve arayüz. Bunların her biri kendi tek materyalini kullanır. |
| Zemin dokusu | `ZeminDoku` (`Textures/ZeminDoku.png`, kaynağı `Kaynak/Dunya/ZeminDoku.py`): 6 katmanlı doku dizisi (çim, toprak, kum, kaya, asfalt, taş döşeme), katman başı 512 px, renksiz çarpan (0,5 = palet rengi aynen). Katmanı palet satırı ve yüzün eğimi seçer; mipmap açık, tekrar eder. Yalnızca `Arazi` materyali kullanır. |
| Yasak | Normal map, PBR doku seti, 512 px üstü dünya dokusu (zemin dokusu katmanları dahil), nesne başına ayrı materyal, Meshy'nin ürettiği dokular. |

### Palet_Dunya düzeni

Satır ve sütun 0'dan başlar; satır 0 en üstte. Hücre merkezinin UV'si: `u = (sütun × 16 + 8) / 256`, `v = 1 − (satır × 16 + 8) / 256`. Tonlu gruplar koyu → açık sıralıdır. Oturum 23'te 6–15. sütunlar ve 15. satır dolduruldu (242 / 256 hücre).

| Satır | Aile | Kullanım | Sütunlar |
| ---: | --- | --- | --- |
| 0 | Çimen | Arazi çimi, çimen öbekleri | 0–5 çimen; 6–15 arazi için birbirine çok yakın 10 tonluk ince rampa |
| 1 | Yaprak | Yapraklı ağaç, çalı, zeytin, kaktüs | 0–5 yaprak; 6–10 zeytin yaprağı (gümüşi yeşil); 11–13 kaktüs ve agav; 14–15 kuru yaprak |
| 2 | Çam ve selvi | İğne yapraklılar, palmiye | 0–5 çam; 6–10 palmiye |
| 3 | Gövde ve ahşap | Gövde, dal, kapı, çit, tekne, mobilya | 0–5 ahşap; 6–10 eskimiş gri ahşap (iskele, sandık, batık); 11–15 kızıl ahşap (mobilya, masa) |
| 4 | Toprak ve yol | Toprak, patika, sokak | 0–5 toprak; 6–10 kırmızı toprak |
| 5 | Kum | Kumsal, hasır, deniz kabuğu | 0–5 kum; 6–10 hasır, saman, saz çatı, sepet; 11 kabuk pembe, 12 şeftali, 13 krem, 14 sedef, 15 kabuk benek |
| 6 | Kaya | Kaya, taş duvar, kaldırım, sur | 0–5 kaya; 6–10 kumtaşı ve traverten (kale, sütun); 11–15 arduvaz ve koyu volkanik taş |
| 7 | Duvar | Sıva, mermer | 0–5 beyaz ve krem sıva; 6–10 mermer (anıt, çeşme, heykel); 11–15 eski sarı sıva |
| 8 | Kiremit | Çatı, tuğla, saksı | 0–5 kiremit; 6–10 tuğla; 11–15 pişmiş toprak (saksı, küp, fırın) |
| 9 | Ege mavisi | Panjur, kapı, pencere çerçevesi | 0–5 Ege mavisi; 6–10 Ege yeşili; 11–15 turkuaz boya |
| 10 | Renkli sıva | Ev renk sürümleri | 0 hardal, 1 şeftali, 2 pembe, 3 açık mavi, 4 nane, 5 lila; 6–11 aynı sırayla bunların gölgesi; 12 terrakota sıva, 13 açık sarı, 14 fıstık, 15 gri mavi |
| 11 | Metal ve cam | Demir, boru, makine, cam | 0–5 metal; 6–8 bakır; 9–11 pirinç; 12 pas; 13 cam koyu, 14 cam orta, 15 cam parıltı |
| 12 | Çiçek | Çiçek nesneleri | 0 sarı, 1 turuncu, 2 kırmızı, 3 pembe, 4 mor, 5 beyaz, 6 mavi, 7 lavanta, 8 begonvil, 9 koyu kırmızı, 10 açık sarı, 11 şeftali, 12 açık pembe, 13 krem, 14 göbek kahve, 15 göbek turuncu |
| 13 | Kumaş ve boya | Tente, bayrak, tabela, tekne boyası, fabrika bantları | 0 kırmızı, 1 turuncu, 2 sarı, 3 yeşil, 4 turkuaz, 5 mavi, 6 mor, 7 beyaz, 8 siyah, 9 pembe, 10 açık yeşil, 11 açık mavi, 12 lacivert, 13 bordo, 14 kahve, 15 gri |
| 14 | Parlayan ışık | Gece pencereleri, fener, ateş (`Dunya_Parlak` ile) | 0–4 sıcak ışık; 5 soğuk beyaz, 6 fener kırmızı, 7 fener yeşil, 8 mavi, 9 ateş, 10 kor, 11 pembe; 12–15 boş |
| 15 | Meyve ve sebze | Ortak meyve-sebze seti, yiyecek | 0 domates, 1 kırmızı elma, 2 yeşil elma, 3 portakal, 4 limon, 5 muz, 6 üzüm, 7 patlıcan, 8 karpuz kabuğu, 9 karpuz içi, 10 havuç, 11 yeşil biber, 12 marul, 13 sap ve yaprak, 14 ekmek kabuğu, 15 ekmek içi ve peynir |

### Palet_Karakter düzeni

Hücre ve UV kuralı çevre paletiyle aynı. 0–5. satırlar Storky ile kuruldu (`LeylekUret.py` bu hücrelere bakar).

| Satır | Aile | Sütunlar |
| ---: | --- | --- |
| 0 | Leylek tüyü | 0–5 beyaz tüy; 6–10 krem tüy; 11–15 gri tüy (adlı leyleklerin tüy rengi farkı) |
| 1 | Siyah tüy | 0–5 koyu → açık |
| 2 | Gaga ve bacak | 0–5 kırmızı-turuncu, koyu → açık |
| 3 | Göz | 0 bebek, 1 iris, 2 göz akı, 3 parıltı |
| 4 | Kumaş ve aksesuar | 0 lacivert, 1 lacivert açık, 2 kırmızı, 3 kırmızı açık, 4 altın, 5 altın açık |
| 5 | Kundak | 0 koyu krem, 1 krem, 2 açık krem, 3 mavi kurdele, 4 pembe kurdele, 5 beyaz |
| 6 | İnsan teni | 0–7 ana ton, çok açıktan çok koyuya; 8–15 aynı sırayla gölgeleri (sütun n'nin gölgesi n + 8) |
| 7 | Yüz | 0–2 dudak (açık → koyu), 3–4 allık, 5 ağız içi, 6 diş, 7 iris koyu kahve, 8 ela, 9 yeşil, 10 mavi, 11 gri |
| 8 | Saç | 0 siyah, 1 koyu kahve, 2 kahve, 3 açık kahve, 4 kumral, 5 koyu sarı, 6 sarı, 7 platin, 8 kızıl koyu, 9 kızıl, 10 kızıl açık, 11 kır koyu, 12 kır, 13 beyaz |
| 9 | Giysi doygun | 0 kırmızı, 1 turuncu, 2 sarı, 3 yeşil, 4 zeytin, 5 turkuaz, 6 mavi, 7 lacivert, 8 mor, 9 pembe, 10 bordo, 11 kahve, 12 haki, 13 gri, 14 siyah, 15 beyaz |
| 10 | Giysi açık | 9. satırdaki aynı sütunun açık hâli (14 koyu gri, 15 beyazın gölgesi) |
| 11 | Kot, deri, aksesuar | 0–2 kot, 3–5 deri, 6 kauçuk ve taban, 7–8 hasır, 9 kanvas, 10 baret sarısı, 11 iş turuncusu, 12–13 altın, 14–15 gümüş |
| 12 | Hayvan sıcak | Krem, bej, kahveler, kestane (serçe), pas kızılı (horoz), tekir, civciv sarısı, karamel, tarçın, baykuş, ibibik turuncusu |
| 13 | Hayvan soğuk | Beyaz tüy, griler (martı, eşek), arduvaz, kuzgun siyahı, ördek başı ve yanardöner yeşil, güvercin, yalıçapkını mavisi, horoz kuyruğu |
| 14 | Gaga, ayak, boynuz, göz | Sarı ve turuncu gaga, koyu ve gri gaga, pembe deri ve burun, ibik, boynuz, toynak, hayvan gözü (sarı, turuncu, kedi yeşili), dil |
| 15 | Yedek | — |

## 8. Karakterler, iskelet ve animasyon

Karakter listesi, görünüş, klipler, sıra ve onay kapıları [KARAKTERLER](KARAKTERLER.md)'dedir.

| Konu | Kural |
| --- | --- |
| Rig türü | Leylek ve kuş NPC'ler Generic rig (Blender'da elle kurulur; Meshy kuşu iskeletlendiremez). İnsanlar Humanoid rig (temizlik ve paletten sonra Meshy auto-rig); animasyonlar bütün insanlar arasında paylaşılır. Dört ayaklı hayvan yok. |
| Leylek iskeleti | ~30–40 kemik: kök, kalça, 2 omurga, 3 boyun, baş, alt ve üst gaga, 3 kuyruk, her bacakta 4, her kanatta 4–6 (omuz, üst kol, ön kol, el, uç tüy grupları). Dinlenme pozu kanatlar açık. |
| Leylek karakterler | Adı olan bütün leylek karakterler (Storky dahil) Storky'nin iskeletini ve animasyonlarını paylaşır: aynı kemik yapısı ve adları. Tür farkı baş, gaga, boyun, bacak boyu ve renk hücresiyle; boy ve oran farkı kemik ölçeğiyle verilir. Dişi ve erkek aynı gövde. |
| Kuş NPC'leri | 3 gövde tipi: küçük, orta, su kuşu. Üçünde de aynı kemik adları ve hiyerarşi. Aynı gövde tipindeki türler aynı iskeleti ve animasyonları paylaşır; fark baş, gaga, kuyruk ve renk hücresiyle verilir. Marabu (Percy) leylek gövdesinden yapılır. |
| İnsan NPC'leri | Kalabalık ve satıcılar 6 temel gövdeden (2 kadın, 2 erkek, 2 çocuk) çıkar; saç, şapka, giysi parçası ve renk değişir. Yan görev veren ve ana hikâyede görünen adlı insanlar (Lucia, Nonna, Mayor Rosa gibi) kendi görünüşüyle ayrı modeldir. |
| Kemik etkisi | Vertex başına en fazla 4 kemik (NPC'lerde 2 yeterliyse 2). |
| Animasyon | 30 kare/sn, root motion kapalı, Unity'de anahtar kare sıkıştırması "Optimal". Döngüler başta ve sonda birebir eşleşir. |
| Klip adları | Türkçe, PascalCase: `Yurume`, `Kosma`, `KanatVurus`, `Suzulme`, `Fren`, `Konma`... Leylek listesi [KARARLAR](KARARLAR.md) Genel "Leylek animasyonları"nda. |
| Performans | NPC Animator'larında ekran dışında güncelleme kapalı (Cull Update Transforms); uzak NPC'ler gizlenir. |

## 9. Dünya ve arazi

| Konu | Kural |
| --- | --- |
| Arazi | Unity Terrain değil, Blender'da üretilen düz gölgeli mesh. Ada 250 × 250 m parçalara bölünür; parça kenarlarındaki vertex'ler komşusuyla birebir hizalıdır. |
| Konma yüzeyi | Çatı, kaya ve arazi eğimi modelde neyse çarpışmada da odur; çatı eğimi ile konma yüzeyi örtüşür. |
| Modüler bina kiti | Duvar, çatı, kapı, pencere, baca ve çit parçaları Blender'da kit olarak üretilir. Her ev tipi bu parçalardan kurulup tek mesh olarak birleştirilerek dışa aktarılır (12–15 ev tipi × 2–3 renk sürümü). |
| Bitki örtüsü | Ağaçlar türe göre küçük 4–6, orta 7–10, büyük 11–14 m (bölüm 3). Her ağaç türünden 3–5 silüet. Çimen: arazinin çim ve çiçekli çayır hücreli, eğimi ~38°’den az üçgenlerinde, kameranın yakınında 3D çim öbekleri (`CimCizici`); uzakta seyrelip biter, geniş alanın rengi araziden gelir. Ev, yol ve ağaç gövdesinin altına çim konmaz. Çimin engel testi önceden hesaplanır (`Veri/Cim/*.bytes`, menü "Storky/Dunya/Cim engellerini hesapla"); arazi parçası değişince yeniden hesaplanır. |
| Deniz | Kameraya göre hareket eden düz gölgeli ızgara mesh ve deniz shader'ı; derinliğe göre renk ve kıyıda köpük şeridi. Engel dalgaları ayrı mesh ve ayrı çarpışmadır. |
| Gökyüzü ve bulut | Gök rengi geçişi shader'la; bulutlar fasetli 3D model (4 boy × 2 şekil, her şekil bir prefab; üçgenler bölüm 4'te), gölge düşürmez. |
| Yön bulma | Simge yapılar havadan, uçuş rotasından ayırt edilebilir silüete sahiptir. |

## 10. Çarpışma (collider)

Karar iki soruyla verilir: leylek buna çarpar mı, üstüne konar mı? Önce boyut, sonra kullanım sınıfı belirler (Safa, Oturum 36). Modelin önemi çarpışmayı değiştirmez, yalnızca kontrolün sıkılığını artırır.

| Sınıf | Hangi varlık | Çarpışma | Kabul sınırı |
| --- | --- | --- | --- |
| Yok | En uzun kenarı 70 cm ve altı eşya (kova, sepet, bavul), çiçek, ot, ip, bayrak | Yok; leylek içinden geçer | |
| Basit | Orta boy eşya: kasa, balya, varil, çuval, küp | 1–3 dışbükey parça; açık ağız kapalı sayılır | Leylek en çok 15 cm gömülür |
| Konma | Üstüne konulan eşya: masa, bank, çeşme, heykel, kaya | 1–12 dışbükey parça; yetmezse görünüşün kendi yüzeyi | Üst yüzey en çok 10 cm sapar |
| Yapi | Bina, tekne, tezgâh, araba, kuyu | Gerçek duvar, çatı, baca, balkon, tente ve çardak; pencere, panjur, denizlik gibi küçük çıkıntılar yok | Üst yüzey en çok 10 cm sapar |
| Ince | Direk, lamba, tabela, posta kutusu | 1–6 dışbükey parça | Leylek en çok 15 cm gömülür |
| Kit, Iskele | Yan yana dizilen çit, duvar, rıhtım, köprü, iskele | Çitin arası kapalı; kenarlar komşu parçayla hizalı; sazlar ve halat katı değil | Üst yüzey en çok 20 cm sapar |
| Agac | Ağaç | Yalnızca gövde; taç hızı yarıya indiren tetik alanı | |
| Arazi | Arazi | Kendi mesh'i veya sadeleştirilmiş hâli | |

- 70 cm kuralının istisnaları: koli katıdır (palet üstünde yığılı durur, üstüne konulur). Sulama kabı ve alçak ekmek sepeti 70 cm'yi biraz geçse de katı değildir. Çiçek kasasının kutusu katı, çiçeği değildir. Taş öbeğinde 70 cm'den küçük çakıl katı değildir.
- Leyleğin sığmayacağı dar aralık bırakılmaz: aralık ya çarpışmada kapatılır ya da en az 1 m olur. 1,2 m'den dar eşyanın ayak araları bu yüzden kapalıdır.
- Arazi parçalarında ve modüler kitte çarpışma kenarları da birebir hizalıdır; leyleğin takılacağı basamak veya aralık kalmaz.
- **Uygulama:** Şekli Unity'de prefab kurucu üretir (`CarpismaUretici.cs`): en sade şekli dener, görünüşle ölçer, sınırı geçene kadar parça ekler. Yeni model sınıfını boyutundan ve plandaki türünden kendisi alır; uymuyorsa `ozel` listesine yazılır. Prefab'a elle collider eklenmez (sonraki kurulumda silinir). FBX'teki `_Carpisma` mesh'i yalnızca kit, iskele, çalı ve gövdesi ayrılmayan ağaçta kullanılır.
- **Kontrol:** Her kurulum sonucu `Others/Storky-Others/Carpisma/Siniflar.csv` dosyasına yazar. `Storky/Dunya/Carpisma vitrini` yalnızca sınırı geçemeyenleri ve her sınıftan birkaç örneği gösterir.

## 10a. Merdivenler (Safa, Oturum 39)

| Konu | Kural |
| --- | --- |
| Basamak yüksekliği | İnsan adasında 15–18 cm, Kuş Adası'nda 10–12 cm. Patikaya taş basamak konmaz. |
| Eğim ve genişlik | Eğim en çok ~35°. Genişlik en az 1,2 m; Kuş Adası'ndaki evlerde 1,1 m olabilir. |
| Baş ve son | Zeminle ve üst katla aynı hizada; arada boşluk kalmaz. Uzun merdivende düz sahanlık olur. |
| Çarpışma | Her zaman basamakların üstünde düz rampa; korkuluk katıdır. Rampayı prefab kurucu üretir: modelin adı `MerdivenRampasi.cs`'deki `merdivenliler` listesine yazılır. |
| El merdiveni | Duvara yaslanan ve dik olan merdiven dekordur, rampa almaz. |
| Kontrol | Yeni merdiven Play'de yürüyerek ve koşarak inilip çıkılarak denenir. |

## 11. Dosyalar, isimler ve dışa aktarma

| Konu | Kural |
| --- | --- |
| Kaynak dosyalar | `.blend` kaynakları repo kökünde `Kaynak/Blender/` altında, Git LFS'te. Unity klasörüne `.blend` girmez. |
| Unity'deki yer | `UnityProject/Assets/_Game/Models/<Tur>/` (Karakterler, Binalar, Dogal, Dekor, Arazi, Vekil), materyaller `Materials/`, paletler `Textures/`. `Vekil` klasöründeki modeller Mesh LOD, collider ve materyal almaz. |
| Ham çıktılar | Meshy ham modelleri, konsept görselleri ve referanslar repoya girmez; yerelde `Documents/Others/Storky-Others` altında tutulur (düzeni oradaki `OKUBENI.md`'de). Modeller `Others/Storky-Others/Modeller/` içinde Safa'nın kararına göre durur: `KararAlinmadi/<tarih>` → `Begendim` veya `Begenmedim`. Unity'ye yalnızca `Begendim`'den alınır; repoya yalnızca temizlenmiş, onaylı sürüm girer. |
| Adlar | Türkçe, Türkçe karakter yok, PascalCase: `EvTip03_Kirmizi.fbx`, `FistikCami01`. Çarpışma mesh'i `_Carpisma` son ekiyle. Elle sade hâl gereken istisnalarda `_LOD0`, `_LOD1` son ekleri (Unity bunları LOD Group'a çevirir). |
| `.blend` içeriği | Yalnızca model ve çarpışma mesh'i. Kontrol için kurulan kamera, ışık, zemin ve ölçü silüeti kaydetmeden önce silinir. Önizleme görseli ayrı PNG olarak saklanır. |
| Format | FBX, bütün modellerde tek ayar: Blender'da Apply Scalings "FBX All", Forward −Z, Up Y, Apply Transform (`bake_space_transform`) açık, leaf bone eklenmez, yalnızca seçili nesneler; Unity'de "Bake Axis Conversion" açık (ikisi birlikte rotasyonu 0/0/0 yapar; biri kapanırsa model dönük gelir). Ayarlar bir Blender dışa aktarma ön ayarı olarak kaydedilir. Her dışa aktarmadan sonra bölüm 3'teki yön ve ölçek kuralı doğrulanır. |
| Bir dosya, bir varlık | Her FBX tek varlık ve onun çarpışma mesh'idir. Kit parçaları Blender'da bir arada durabilir, ama Unity'ye birleştirilmiş ev tipleri olarak gider. |

### Unity içe aktarma ayarları

| Ayar | Statik model | Karakter |
| --- | --- | --- |
| Mesh Compression | Off (low poly mesh'te kazanç küçük; arazi ve kit eklerinde aralık açar) | Off |
| Read/Write | Kapalı (çalışırken mesh okunacaksa açılır) | Kapalı |
| Normals | Import | Import |
| Tangents | None (normal map yok) | None |
| Blend Shapes | Kapalı | Yalnızca gerekirse |
| Kamera ve ışık içe aktarma | Kapalı | Kapalı |
| Materyal | İçe aktarılmaz; projedeki `Dunya` veya `Karakter` atanır | Aynı |
| Lightmap UV | Kapalı | Kapalı |
| Generate Mesh LODs | Açık (istisna modellerde kapalı) | Oyuncu leyleğinde kapalı; NPC'lerde denenir, sonuç iyiyse açık |
| Animation Type | None | Generic (kuş) / Humanoid (insan) |

## 12. Kabul listesi

Bir varlık repoya girmeden önce:

1. Unity'de rotasyon 0/0/0, ölçek 1/1/1; model +Z'ye bakıyor; pivot doğru yerde.
2. Üçgen, Unity vertex ve materyal sayısı bütçede (bölüm 4). Karakterde kemik sayısı ve vertex başına etki de kayıtlı.
3. Tek materyal; renkler doğru palet hücrelerinde, hücre kenarına taşmıyor.
4. Ters normal, delik, gereksiz iç yüz yok; alttan ve yandan bakıldığında boşluk yok.
5. Uzakta sadeleşme uçuş hızında göze batmıyor; en sade hâlde de silüet tanınıyor.
6. Collider bölüm 10'a uygun, fazlası yok; Play modunda yanında yürüyüp üstüne zıplayınca leylek takılmıyor, çatı ve kaya üstüne konulabiliyor.
7. Karakterde yürüme, kalkış, kanat vuruşu, süzülme, fren ve konmanın uç pozlarında kanat kökü hacmini koruyor, ayak zeminde kaymıyor; süzülme ve fren pozu arkadan ayırt ediliyor.
8. Oyun kamerasında, yoğun bir rotada, kopyalarıyla ve gölgeleriyle birlikte bakıldı.

## 13. Üretim yolları

1. **Yol sırası:** Önce standarda uyan hazır CC0 model. Yoksa basit çevre parçaları (duvar, çit, kaya, arazi, bina kiti) Blender'da elle yapılır; Meshy'ye gönderilmez. Karmaşık simge yapılar ve insanlar Meshy'den gelir. Leylekler ve kuşlar Blender'da ölçülerden yapılır; Meshy onlarda yalnızca biçim fikri verir.
2. **Konsept görseli:** Karakterde önden, yandan ve arkadan görünüm; insan T-pozunda, kuş kanatları açık. Ham görseller `Others`'ta kalır.
3. **Meshy:** Akıllı topoloji (meshy-t2.5 insan, meshy-t2 dekor ve yapı), hedef üçgen sayısı bütçenin üst sınırı, dokusuz. Meshy dokusu kullanılmaz.
4. **Blender temizliği (zorunlu):** ölçek ve yön, gizli yüzlerin silinmesi, bütçeye indirme, karakterde eklem kenar halkaları, UV'lerin palete yerleştirilmesi, çarpışma mesh'i.
5. **İskelet:** Kuşlar Blender'da elle. İnsanlar önce Blender'da temizlenip palete boyanır, sonra Meshy auto-rig ile iskeletlendirilir ve Blender'da kontrol edilir; iskeletten sonra mesh değiştirilmez, yalnızca göz kapağı, ağız ve el bağlantısı kemikleri eklenir.
6. **Kabul:** Bölüm 12'deki liste; ardından FBX dışa aktarma ve Unity'de oyun kamerasıyla son bakış.
7. **Yedek:** Meshy sonucu kötüyse model konsepte bakılarak Blender'da elle yapılır.

## 14. Performans ve ölçüm

| Hedef | Değer |
| --- | --- |
| En düşük sistem | RX 560 4 GB (Safa'nın masaüstü), 1080p: sabit 60 FPS. |
| Ana hedef | RTX 4060 Laptop (Safa'nın dizüstü), 1080p: 120 FPS ve üstü. |
| Ekrandaki üçgen | Hedef en fazla ~1,5 milyon (gölge dahil). |
| Boyut | Sabit sınır yok; her varlık bu belgedeki bütçeye uyduğu sürece oyun kendiliğinden küçük kalır. |
| Çizim düzeni | URP Forward+, SRP Batcher ve GPU Resident Drawer açık (BRG Keep All), static batching kapalı. Çevrenin tamamı tek materyal (`Dunya`) ve tek palet dokusu; arazi `Arazi`. |
| Ölçüm | Karar yalnızca Windows derlemesindeki ölçümle verilir. Play modu (editör) sayıları karar için kullanılmaz ve kaydedilmez (Safa, Oturum 33). Derleme her açılışta exe'nin yanındaki `Olcumler/`'e saniyede bir satır CSV yazar (FPS, kare süresi, CPU ve GPU ms, takılma, konum, ada, bölge). Gelen dosyalar `Others/Storky-Others/Olcumler/`'e konur ve Unity'de "Storky/Olcum haritasi" ile açılır (uçuş yolu FPS rengiyle, takılmalar, en kötü 10 an, bölge tablosu). Oyunda Ayarlar > Graphics > FPS Counter ve Details anlık değeri gösterir. |
| Ölçüm yeri | Derleme `-olcumTuru` ile açılınca kendi kendine 14 sabit noktada ve 4 uçuş yolunda ölçer, sonucu yazıp kapanır (`OlcumTuru`, Oturum 41). İki derleme hep bu turla karşılaştırılır. |

### Grafik ayarı

Oyun şimdilik tek ayarla çalışır (Safa, Oturum 33): QualitySettings'te tek seviye `Oyun`, `Settings/URP_Oyun` + `Renderer_Oyun`. Menüde grafik için yalnızca VSync ve FPS sınırı var. Yüksek, Orta, Düşük kademeleri optimizasyon bittikten sonra en son, derleme ölçümlerine göre yeniden tasarlanır.

| Ayar | Değer |
| --- | --- |
| Çizim çözünürlüğü | %100, büyütme yok |
| Kenar yumuşatma | MSAA 4x |
| Gölge | 4096, 4 kademe, 300 m, yumuşak kenar |
| SSAO | Açık; kaynak derinlik, opak çizimden sonra, 2 örnek |
| Bloom, renk ayarı, ton eşleme | Açık |
| Mesh LOD eşiği | 1 (büyüdükçe erken sadeleşir) |
| Küçük dekor | Boyuna göre 80–300 m'de gizlenir |
| Uzak vekil | Bölge 450 m'den, ana ada arazisi 800 m'den uzakta |
| Çok küçük görünen mesh | Ekranın %0,4'ünden küçükse çizilmez |
| Kameranın görmediği yer | Kamera açısının dışı çizilmez (GPU Resident Drawer). GPU occlusion culling kapalı: üçgeni 1,3 milyon azalttı ama kareyi yavaşlattı (Oturum 41) |
| Kapalı URP özellikleri | Opak doku kopyası, ek ışık gölgesi, light cookie ve layer, lens flare, yansıma karıştırma, adaptive performance (oyunda kullanan yok) |
| Görüş mesafesi | 6 km |
| Su (derinlik rengi, kıyı köpüğü) | Açık |

Ekran oranı 16:9 ve 21:9; çözünürlük ekranın kendi çözünürlüğüdür. Arayüz tam çözünürlükte çizilir. VSync varsayılan açıktır; kapatılınca oyuncu FPS sınırını seçer. Hız ölçümü VSync kapalı ve sınırsız yapılır.

**Kademeler yeniden kurulurken:** Unity'nin bu sürümündeki FSR, FSR 1'dir (yalnızca o anki kareyi büyütür, kendi kenar yumuşatması yoktur); sıra çizim → FXAA → FSR 1 olur, yalnızca Kalite modu. Zamansal yöntemler (FSR 2/3, DLSS, STP) hızlı uçuşta iz bırakabildiği için kullanılmaz.
