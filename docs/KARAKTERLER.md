# Storky · Karakterler ve hareketli modeller

Oturum 25'te hazırlandı, Oturum 32'de Safa'nın onayıyla kesinleşti. Storky hariç bütün canlılar bu belgeye göre sıfırdan yapılır (KARARLAR); önceki denemeler örnek alınmaz. Ölçek, yön, palet, dışa aktarma ve isim kuralları [MODEL_STANDARDI](MODEL_STANDARDI.md)'ndadır.

Kapsam: iskeleti ve animasyonu olan bütün canlılar. Bitkiler ve eşyalar bölüm 3'te.

**Oyunda yalnızca kuş ve insan var.** Keçi, kedi ve yengeç yapılmaz (Safa, Oturum 32). HIKAYE'de bunların geçtiği yerler (*Bella the Goat*, *Sleepy Biscotti*) ayrıca ele alınacak; o zamana kadar bu görevlerin karakterleri de yapılmaz (bölüm 1e).

## 1. Canlı listesi

34 model; Storky hazır, sayıya dahil değil. Öncelik: **1** ana hikâye, **2** kalabalık ve satıcılar, **3** yan görevler.

### 1a. Leylek gövdesi (7) · Storky'nin betiği, iskeleti ve animasyonları

Hepsi hazır ve Unity'de (Oturum 32, Safa onayladı); sahneye dizilmedi.

| Dosya adı | Karakter | Görünüş | Nerede | Öncelik |
| --- | --- | --- | --- | --- |
| `Simone01` | Simoné | Silindir şapka, monokl | Ofis, bütün ana hikâye | 1 |
| `Janice01` | Janice | Uzun kızıl saç | Fabrika, bütün ana hikâye | 1 |
| `Omar01` | Omar | Kahverengi tüy, baret | Fabrika, *Omar's Dare* | 1 |
| `Mufettis01` | Müfettiş | Yuvarlak gözlük, papyon | M8 | 1 |
| `RakipKurye01` | Baby Basket kuryesi | Turuncu kasket ve atkı; uçar | M4 | 1 |
| `LeylekIsci01` | Fabrika işçisi | Baret; 3 tüy tonu | StorkWorks, Cargo Yard | 2 |
| `Percy01` | Percy | Marabu: kel pembe baş, iri gaga, gri sırt, kambur ve ağırbaşlı | *Percy's Perfect Perch* | 3 |

### 1b. Kuşlar (13)

| Dosya adı | Karakter | Gövde | Görünüş | Nerede | Öncelik |
| --- | --- | --- | --- | --- | --- |
| `Pip01` | Pip | Küçük | Serçe, kırmızı şapka, enerjik duruş | M3, mini oyunlar | 1 |
| `Calikusu01` | Mrs. Wren | Küçük | Çalıkuşu, tombul, kalkık kısa kuyruk, boyun atkısı | *Dinner at Six* | 3 |
| `Yalicapkini01` | Meclis üyesi | Küçük | Yalıçapkını, parlak mavi sırt, turuncu göğüs, uzun gaga | *Council Quorum* | 3 |
| `YavruKus01` | Yavru kuşlar | Küçük | Yavru serçe, iri baş, kabarık tüy | *Kites in the Trees* | 3 |
| `Baykus01` | Minik baykuş | Orta | İri gözlü küçük baykuş | *Grandpa's Stroll* | 3 |
| `Ibibik01` | Hoopla | Orta | İbibik, açılmış tepelik, ince uzun gaga | *Echo Rocks* | 3 |
| `Guvercin01` | Meclis üyesi | Orta | Tombul gri güvercin, yanardöner boyun, küçük papyon | *Council Quorum* | 3 |
| `Kuzgun01` | Meclis üyesi | Orta | Parlak siyah kuzgun, kalın gaga, okuma gözlüğü | *Council Quorum* | 3 |
| `Horoz01` | Değirmenci | Orta | Horoz, pas kızılı gövde, koyu yeşil kuyruk, hasır şapka | *The Miller's Flags* | 3 |
| `Karabatak01` | Cormac | Su kuşu | Karabatak, siyah, çengel gaga, örgü bere | *Dinner at Six* | 3 |
| `Marti01` | Liman başkanı | Su kuşu | Martı, beyaz-gri, kaptan kasketi | *Flag Check* | 2 |
| `Kaz01` | Meclis kâtibi | Su kuşu | Beyaz kaz, uzun boyun, küçük gözlük | *Council Quorum* | 3 |
| `Ordek01` | Anne ördek | Su kuşu | Ördek, bej-kahve, baş örtüsü | *Ducklings Home* | 3 |

Ayrı model olmayan türevler: ördek yavrusu (`Ordek01`'in kısa boyunlu, iri başlı, sarı hâli), dede baykuş (büyük, kır tüylü, gözlüklü `Baykus01`), Pip'in kuzeni (farklı renkli `Pip01`, tuba).

### 1c. İnsanlar (14) · yalnızca Villamar

| Dosya adı | Karakter | Görünüş | Nerede | Öncelik |
| --- | --- | --- | --- | --- |
| `HamakBaba01` | Hamaktaki baba | Dağınık saç, kirli sakal, tişört, şort, terlik | M3, uyur | 1 |
| `MayorRosa01` | Mayor Rosa | 50'lerinde, kısa gümüş saç, lacivert takım, altın başkan zinciri | Final | 1 |
| `ErkekCocuk01` | Timmy ve çocuklar | 9 yaş, dağınık kahverengi saç, çizgili tişört, şort | M5, *The Kids' Dare*, parklar | 1 |
| `KizCocuk01` | Açılıştaki kız ve çocuklar | İki örgülü saç, elbise veya pijama | Açılış, *The Kids' Dare*, parklar | 1 |
| `Kadin01` | Açılıştaki anne, komşu, satıcı | İnce yapı | Açılış, sokaklar, tezgâhlar | 1 |
| `Kadin02` | Komşu, satıcı | Dolgun yapı, orta yaş | Sokaklar, tezgâhlar | 2 |
| `Erkek01` | Komşu, satıcı, avcı | İnce yapı | Sokaklar, tezgâhlar, M9 tekneleri | 2 |
| `Erkek02` | Komşu, satıcı | İri yapı, orta yaş | Sokaklar, tezgâhlar | 2 |
| `Lucia01` | Lucia, ressam | Kalemle toplanmış koyu saç, kırmızı bere, boya lekeli önlük | *The Painter's View* | 3 |
| `Balikci01` | Balıkçı | Yaşlı, beyaz sakal, bere, sarı tulum, çizme | *The One That Got Away* | 3 |
| `Rossi01` | Rossi | Kısa ve tombul, iri bıyık, domates kırmızısı gömlek, önlük | *Tomato Truce* | 3 |
| `Bianchi01` | Bianchi | Uzun ve zayıf, yatık saç, ince bıyık, yelek, papyon | *Tomato Truce* | 3 |
| `Nonna01` | Nonna | Ufak tefek yaşlı, gri topuz, koyu elbise, çiçekli önlük, şal | *Nonna's Secret* | 3 |
| `SenlikGorevlisi01` | Şenlik görevlisi | Genç, neşeli, renkli gömlek, omuz kuşağı | *Bunting Check* | 3 |

### 1d. Kalabalık ve satıcılar

Yeni gövde yapılmaz; yukarıdaki modellere saç, şapka, giysi, önlük ve renk sürümü eklenir. Sayılar başlangıç değeridir, hız ölçümüne göre değişir.

| | Villamar | Featherby |
| --- | --- | --- |
| Satıcı | ~10: meydan 5, liman 3, kumsal 2 | ~5: liman 2, Plume Square 3 |
| Dolaşan veya oturan | ~30 insan | ~25 kuş ve leylek |
| Gökte uçan | Birkaç martı | Birkaç kuş ve leylek |

- Satıcılar: meyve, çiçek, balık ve dondurma. İnsanda `Kadin01–02` ve `Erkek01–02`; kuşta çalıkuşu, güvercin ve martı gövdesi, adlı karakterin aksesuarı olmadan.
- Gece sokaklar boştur; yalnızca StorkWorks'te leylekler çalışır.
- Keşif adalarında insan yoktur; Sunny Lagoon'daki dondurma arabasının satıcısı kuştur.

### 1e. Bekleyenler

Çiftçi ve Biscotti'nin sahibi: görevleri hikâyede yeniden ele alınınca karar verilir. Şimdilik yapılmaz.

Kundaktaki bebeğin yüzü görünmez, iskeleti yoktur.

## 2. Karakter standardı

### 2a. Görünüş

| Konu | Kural |
| --- | --- |
| Aile benzerliği | Her canlı Storky'nin yanında aynı oyundan görünür: büyük baş, sade gövde, okunaklı siluet, yumuşak gölgeleme. |
| Siluet | Karakter tek renk gölge hâlinde bile tanınır. Her adlı karakterin tek güçlü ayırt edici özelliği vardır. |
| Göz | Storky'deki gibi: beyaz göz akı, koyu bebek, kırpan kapak. Önden ve yandan görünür. Geometriyle yapılır, boyayla çizilmez. |
| Yüz | Yalnızca göz kırpma ve gaga/ağız açma. Duygu vücut duruşuyla verilir. |
| Boya | `Palet_Karakter`. Renk sınırı yüzey çizgisine oturur; gaga, göz ve giysi rengi komşusuna taşmaz. Geniş yüzeyde 2–3 yakın ton. Görselden yansıtmayla boyama ve Meshy dokusu yok. |
| Giysi ve aksesuar | Kuşta basit aksesuar, insanda tam giysi. Şapka, gözlük gibi parçalar gövdeye değer, havada durmaz. Elde tutulan eşya (fırça, olta, tuba) ayrı modeldir. |
| Boy | Storky ~1,1 m. Küçük kuş 0,5–0,6 m; orta ve su kuşu 0,6–0,85 m; yavru kuş ve ördek yavrusu 0,3–0,4 m; marabu ~1,15 m; yetişkin insan 1,6–1,8 m; çocuk 1,1–1,3 m. Kuşlar bilerek gerçeğinden büyük: konuşurken okunur. |

### 2b. Üçgen

| Sınıf | Üçgen |
| --- | --- |
| Kuş | 2.000–3.500 |
| İnsan | 2.500–4.000 |
| Yavru kuş, ördek yavrusu | 500–1.200 |
| Uzaktaki kalabalık | Aynı modelin Unity'de kendiliğinden sadeleşen hâli |

### 2c. Yapım yolu

| Grup | Yol |
| --- | --- |
| Leylek gövdesi | `LeylekUret.py` ile Storky'den; ölçü, renk ve aksesuar değişir. Meshy kullanılmaz. |
| Kuşlar | Storky'de işe yarayan yol: Blender'da ölçülerden, eklemlerde halkalı düzgün yüzey (örnek: `Kaynak/Blender/LeylekUret.py`). 3 gövde tipi kurulur (küçük, orta, su kuşu); türler bunlardan türetilir. Meshy yalnızca biçim fikri verir, mesh'i oyuna girmez. |
| İnsanlar | Konsept (önden, T-poz, eller boş) → Meshy akıllı topoloji, dokusuz → Blender'da temizlik, eklem halkaları, yeniden yapılmış göz, palet boyası → Meshy auto-rig → Blender'da ağırlık kontrolü, göz kapağı ve ağız kemikleri. |

Önceki denemelerde düzensiz yüzey ve sonradan yapıştırılan boya yüzünden gözler kayboldu, renkler taştı; bu yol onu önlemek içindir.

### 2d. Referans görseller

1. Önce tek bir **stil görseli**: Storky, Pip ve hamaktaki baba yan yana; baş oranı, göz ve renk dili burada belirlenir. Safa onaylar.
2. Her karakterin görselleri bu onaylı görsel örnek verilerek üretilir: önden, yandan, arkadan; kuşta ayrıca kanatlar açık. Düz arka plan, yazı yok.

### 2e. İskelet

| Grup | İskelet |
| --- | --- |
| Leylek gövdesi | Storky'nin 37 kemiği, aynen. |
| Kuşlar | Üç gövde tipinde aynı kemik adları ve aynı hiyerarşi (Storky'ninkinin sadesi): kök, kalça, omurga, boyun, baş, alt ve üst gaga, 2 göz kapağı, kuyruk, bacaklar, kanatlar; baş üstü ve gaga bağlantı noktası. Generic rig. Dinlenme pozu kanatlar açık; kanat katlanır. |
| İnsanlar | Meshy auto-rig, Unity'de Humanoid. Ek kemikler: 2 göz kapağı, ağız, iki elde eşya bağlantısı. |

Vertex başına en fazla 4 kemik. Göz kırpma, ağız açma ve konuşana dönme kodla yapılır; kemikleri hazır olmalıdır.

### 2f. Animasyon

30 kare/sn, yerinde (root motion yok), döngünün başı ve sonu birebir aynı.

| Grup | Ortak klipler | Özel klipler |
| --- | --- | --- |
| Leylek gövdesi | Storky'nin hazır klipleri; ek: `Konusma`, `Selam`, `Sevinc`, `TuyDuzeltme`, `GagaTakirdatma`, `Calisma` | Çizgi roman pozları (KARARLAR) |
| Kuşlar (3 gövde tipi için ayrı ayrı) | `Bekleme`, `Yurume`, `Konusma`, `Selam`, `Gagalama`, `Saticilik`, `KanatCirpma`, `Suzulme` | Yavru kuş `IpCekme` · ördek yavrusu `Kosma` · Pip'in kuzeni `TubaCalma` |
| İnsanlar (bir kez yapılır, hepsi paylaşır; çocukta ayrıca denenir) | `Bekleme`, `EtrafaBakma`, `Yurume`, `Kosma`, `Konusma`, `Selam`, `Oturma`, `Saticilik` | Baba `Uyuma`, `UykudaDonme` · Lucia `ResimYapma` · Balıkçı `BalikTutma` · Rossi ve Bianchi `Tartisma` |

**İnsan çizgi roman pozları (tek kare):** `PozOrtme` (üstünü örtme), `PozOpme` (alnından öpme), `PozYatma`, `PozUyanma` (yatakta doğrulma), `PozSasirma`, `PozBaygin`, `PozKucaklama` (kundağı kucaklama).

### 2g. Onay kapıları

Her karakter sırayla geçer; Safa onaylamadan sonraki kapıya geçilmez.

1. **Görsel:** Önden, yandan, arkadan; kuşta kanatlar açık ve kapalı.
2. **Boyalı model:** Dört yönden, yüz yakından, referansla yan yana ve Storky'nin yanında boy karşılaştırması.
3. **Hareketli video:** Bekleme, yürüme ve konuşma; kanat veya kol en uç pozda.

Göstermeden önce elenir: göz görünmüyor veya yanlış yerde · boya taşmış · yüzey kaymış, delik veya ters · parça havada · eklem bükülünce ezilmiş · Storky'nin yanında başka oyundan gibi duruyor.

### 2h. Sıra

Leylek gövdesi bitti. Kalanlar: 1. Stil görseli → 2. **`Pip01`** (kuşların denemesi) → 3. **`HamakBaba01`** (insanların denemesi) → 4. öncelik 1'in kalanı → 5. öncelik 2 → 6. öncelik 3.

Deneme karakteri üç kapıdan da geçmeden o grubun diğerlerine başlanmaz.

## 3. Diğer modellerde animasyon ve efekt

Hiçbiri iskelet istemez. "Parça" = Blender'da ayrı nesne yapılır, Unity'de kodla hareket eder.

**Safa iki listeyi de onayladı (Oturum 25); ikisi de yapılacak.**

### 3a. Gerekli (oynanış veya hikâye kullanıyor)

| Model | Hareket veya efekt |
| --- | --- |
| Konma işareti | Işık sütunu, yerde nefes alan halka, yükselen tüyler (KARARLAR) |
| Avcı projektörü | Göğü tarayan yarı saydam ışık; AvciTekne01'deki projektör başı ayrı parça |
| Dalga01 | Yükselip ilerleyen su, tepesinde köpük |
| BuharHalkasi01 | Buhar efekti; yükselir, büyür, kaybolur |
| DegirmenKanat01 | Sürekli döner, çarpışması var (*Mill Run*) |
| Balon (3 renk) | Havada hafif salınır, toplanınca patlar |
| Kartpostal01 | Yavaşça döner, parlar, toplanınca kaybolur |
| BesikMakinesi01 | Çark, volan ve bant döner, kundaklar ilerler |
| CradleConveyor01 | Bant ve üstündeki kundaklar ilerler |
| Gece ışıkları | Pencereler, SokakLambasi01, DuvarFeneri01, MasaLambasi01, DenizFeneri01 parlar |

### 3b. Güzel olur (dünyayı canlandırır)

| Grup | Modeller | Hareket veya efekt |
| --- | --- | --- |
| Buhar ve duman | BoilerHouse01, FabrikaAnaBina01, BuharMotoru01, BuharKazani01, PipeBridge01; evden büyük yapıların bacaları (ev bacasında duman yok; Safa, Oturum 38) | Buhar efekti; motorun volanı döner |
| Ateş | TasFirin01, Soba01 | Küçük alev veya kor parıltısı |
| Makineler | DisliMakine01, SarmaMakinesi01, KumandaPaneli01 | Çark ve makara döner; panel ışıkları yanıp söner |
| Su | MeydanCesmesi01, KusBanyosu01–02 | Akan su ve sıçrama; kuş banyosunda durgun, hafif dalga |
| Rüzgâr | BayrakDirek01, PipBayragi01, tekne bayrakları, CamasirIpi01, SusIpi01, Ucurtma01 | Dalgalanma (shader) |
| Bitkiler | Ağaçlar, çalılar, çimen, kamış, çiçek | Çok hafif sallanma (shader) |
| Denizde | Kayik01, BalikciTeknesi01–02, kuş tekneleri, Samandira01 | Suda hafif sallanma |
| Işık | DenizFeneri01 | Gece dönen ışık huzmesi |
| Ses çıkaranlar | CanKulesi01'in çanı, Gramofon01'in plağı | Çan sallanır; plak döner |
| Ev eşyası | SallananSandalye01, Besik01, Caydanlik01 | Hafif sallanma; çaydanlıkta buhar |

- **The Daisy ve avcı tekneleri sallanmaz.** Hareketli nesneye konulamaz (KARARLAR); sallanan diğer teknelere de konulamaz. Konulsun istenen tekne sabit kalır.
- **Saatler çalışmaz:** oyunda saat akmıyor.
- Bitki ve bayrak hareketi ucuz shader ile yapılır; buhar ve ateş sayısı hız ölçümüne göre ayarlanır.
