# Storky · Kararlar

Oyunun bundan sonrasını etkileyen onaylı kararlar: **ne** ve gerekiyorsa **neden**. **Kaç** ve **nasıl** alanının belgesindedir.

**Kaynak sırası (Safa, O51):**
1. Safa'nın son talimatı.
2. Safa'nın geri bildirimleri, en yenisi en üstte: Build 6, Oturum 50, Build 5 (`Others/Storky-Others/GERİ BİLDİRİMLER/Safa'nın Geri Bildirimleri`). Safa'nın isteyip oyuna giren değişiklik onaylı karardır; ayrıca onay beklemez.
3. Bu dosya.
4. Alanının belgesi: [HIKAYE](HIKAYE.md), [TEKNIK](TEKNIK.md), [MODEL_STANDARDI](MODEL_STANDARDI.md), [KARAKTERLER](KARAKTERLER.md), [YERLESTIRME](YERLESTIRME.md).
5. [GDD](Storky_GDD.pdf): kısa genel tanıtım, 30 Aralık 2026; "(eski)" adlı sürüm kullanılmaz.

Henüz alınmamış kararlar [DURUM](DURUM.md) "Alınacak kararlar"dadır ve karar değildir. Yukarıdaki sıra çözmüyorsa çelişki Safa'ya sorulur.

Burada yalnızca başka işleri ve kararları etkileyen kararlar durur; her konuda tek geçerli satır vardır, yeni karar eskisinin yerine yazılır. Tek bir şeyin görünüşü, sayısı ve ayrıntısı alanının belgesindedir. Eski hâller [oturum notlarında](oturumlar/) ve git'te durur. "O45" = Oturum 45.

## Genel

| Konu | Karar |
| --- | --- |
| Platform | Windows PC; dağıtım Microsoft Store. Oyun **Storky**, şirket **StorkWorks**; bu adlar değişirse eski kayıtlar bulunmaz. |
| Takvim | Gantt bağlayıcı değil; hedef 22 Ocak 2027'den önce yayınlamak. |
| Görsel yön | Sıcak, stilize low poly ([MODEL_STANDARDI](MODEL_STANDARDI.md)). His referansları: ISLANDERS, Poly Skies, The Tree, Impossible Pizza Delivery; kopyalanmaz. |
| Ada renk kimliği | Kuş Adası sıcak turuncu-yeşil; İnsan Adası kiremit-krem-mavi. İlham Ege ve Akdeniz kıyı kasabası. |
| Renk paleti | Paletteki kare yer değiştirmez; yeni renk boş kareye eklenir (yoksa o kareyi kullanan bütün modeller yanlış renge döner). |
| Gün saati | Dört sabit ışık, saat akmaz. **Gündüz:** serbest gün, yan görevler, mini oyunlar, gündüz görevleri. **Akşam:** yalnızca Görev 3'ün takibi. **Gece:** yalnızca bebek teslim edilen görevler; her şey net görünür. **Şafak:** yalnızca Görev 7'nin sabahı, Görev 10'un dönüş uçuşu ve final. Geçiş çizgi roman karesi veya kararma arkasında. Lambalar parlayan yüzeydir, gerçek ışık değil. |
| Karakter görünüşü | Büyük baş ve gaga, ince uzun bacaklar. İnsanlar ve leylek dışı kuşlar **B · Leylek kuzeni** tarzında (KARAKTERLER 2a). Kuşlarda tam kıyafet yok, basit aksesuar; istisna Janice'in uzun kızıl saçı. Yüzde yalnızca göz kırpma ve gaga açma. |
| Storky'nin aksesuarı | Şirket şapkasını Görev 1'de alır. Her son kendi patron şapkasını, 40 emzik altın iğneyi verir; şapkalar duraklatma ekranından takılır. |
| Ortak leylek gövdesi | Bütün leylekler Storky'nin gövdesini, iskeletini ve kliplerini kullanır; fark aksesuar, tüy rengi ve ses tonunda. İstisna Percy (kendi ölçüsü ve klipleri). |
| Oyunda olmayan hayvanlar | Keçi, kedi ve yengeç oyunda olmaz, modeli yapılmaz (O32). |
| Grafik ayarları | Menüde ekran kipi (tam ekran, çerçevesiz, pencereli), çözünürlük, VSync (varsayılan açık), FPS sınırı ve FPS sayacı. Çözünürlük, farklı en-boy oranlarıyla kendi penceresinden seçilir. Kip ya da çözünürlük değişince 10 saniye onay beklenir, onaylanmazsa geri alınır (O51). Yüksek / Orta / Düşük kademeleri en son, derleme ölçümlerine göre. Zamansal büyütücü (FSR 2/3, DLSS, STP) kullanılmaz. |
| Test donanımı | Yüksek: RTX 4060 Laptop. En düşük: RX 560 4 GB, 1080p 60 FPS. 21:9 desteklenir. |
| Hazır modeller | Önce CC0. CC-BY'yi Claude inceler, kullanmadan önce Safa'ya sorar. Hepsi [CREDITS](../CREDITS.md)'e yazılır; CC-BY'de yapanın adı oyundaki emeği geçenler ekranında da yer alır. CC-BY-SA, ND ve NC kullanılmaz. |
| Ölçek | 1 Unity birimi = 1 m. Leylek ~1,1 m, insan ~1,75 m; Kuş Adası'ndaki her yapı insan ölçüsünün ~0,63 katı. |
| Oyun dili | Ana dil İngilizce: menü, arayüz, diyalog, kişi ve yer adları. Bütün metinler metin tablosundadır, koda gömülmez; Türkçe ikinci dil bu aşamada yapılmayacak (O52). Dosya ve kod adları Türkçe. |
| Modelde yazı | Okunur yazı yok; istisnalar park, bahçe ve zeytinlik adı ile ev numarası. |
| Ton ve yaş kitlesi | Yetişkinlere sarkastik, absürt iş yeri komedisi. Küfür ve kara mizah olabilir. Grafik şiddet ve yaralanma gösterilmez; avcı tehlikesi (Görev 10) ve Timmy'nin bayılması (Görev 4) karikatürize ve panelle verilir. |
| Tuş gösterimi | Bütün tuşlar her yerde simgeyle gösterilir (Xbox, PlayStation, Nintendo, klavye), yazıyla değil. Etkileşim noktası yaklaşınca tuş simgesine döner (O50). |
| Anlatım | Ara sahneler ve açılış çizgi roman sayfasıdır; yazılar arayüz metnidir, resimde değil. Çizgi romanda ve konuşmada konuşanın yüzü görünür. Yalnızca ekranda yazan tuş ilerletir. Atlama yalnızca daha önce izlenmiş sahnede, atlama tuşunu basılı tutarak; göstergesi baştan görünmez, tuşa basılı tutunca ya da "ileri"ye 1,5 sn içinde 3 kez basınca sol altta çıkar, 7 sn kalır (O51). |

## Çalışma düzeni

Git, iş dağıtımı, efor, Antigravity ve kontrol ölçüsü [CLAUDE.md](../CLAUDE.md)'de; isimlendirme [AGENTS.md](../AGENTS.md)'dedir.

| Konu | Karar |
| --- | --- |
| Repo | GitHub'da public; ders projesi, hoca görebilmeli. |
| Build | Safa açıkça istemeden asla build alınmaz; geliştirme ve ölçüm build'i dahil (O46). |
| Antigravity ve Gemini | Değiştirilmemiş `agy`'yi yalnızca ana ajan çalıştırır; giriş bilgileri başka yazılımda kullanılmaz. Gemini CLI'ı hiçbir ajan çalıştırmaz (hesap riski). |
| Görsel üretimi | Konsept, referans, ikon ve harita görselini Claude `agy` ile üretir, kota dolarsa Meshy `nano-banana` ile. Safa seçip onaylayınca modele geçilir (`gorsel-istek` tarifi). |
| Seçim | Safa görsel, model önizlemesi ve animasyon videosunu seçim sayfasında seçer. |
| Model onayı | Yeni model önce Safa'ya gösterilir, onaylayınca oyuna girer; Safa aksini söylerse değişir (O47). |
| Model üretimi | Sıra: standarda uyan hazır CC0 model → basit parça Blender'da elle → karmaşık simge yapı Meshy'den. Bütün karakterler Blender'da betikle. Kuş iskeleti ve animasyonu Blender'da elle; insanların iskeleti ve hazır hareketleri Meshy'den (`model-hatti` tarifi). |
| Ses üretimi | Efektler Unity içinde kodla üretilir; kodla iyi olmayanlar (ortam, hayvan, bebek) fal ile (toplam tavan 7,5 $; krediyi Safa yükler). Arayüz ve işaret sesleri kısa, pes ve yumuşak olur; jenerik duyulan bip, çan ve arpej istenmez, ses gerçek çalgıya, eşyaya benzer. Oyundaki hayvan sesleri beğenildi, değişmez (O53). Konuşma sesleri: Koyun Shaun tarzı ağzı kapalı mırıltı, kodla üretilir; yapay homurtu, konuşan tuba ve fal sesleri reddedildi (O54). |
| Repo görünürlüğü | Repo ders bitene kadar herkese açık kalır; sonra Safa gizliye alır (O53). |
| Müzik | Kendi ezgimiz, gerçek piyano ve tuba kayıtlarıyla (CC0) kodla çalınır; az çalgı, sık susar. Yapay zekâ müziği (Gemini dahil) kullanılmaz (O53). |
| Ses düzeyi | Ses ayarlarında %50 olağan düzeydir; oyuncu iki katına kadar açabilir (O53). |
| Harcama | Meshy: bakiye 200 krediye inene kadar sormadan; altına düşürecek işlem önce sorulur. fal: kredi yüklendiğinde tek iş 0,30 $'a, günde 2 $'a kadar sormadan; üstü ve video her zaman sorulur. |
| Performans ölçümü | Karar yalnızca Windows derlemesindeki ölçümle verilir; editör ölçümü kullanılmaz ve kaydedilmez. |
| Others klasörü | Ham dosya, konsept, referans ve taslaklar repo dışında `Documents/Others/Storky-Others`'ta; düzeni oradaki `OKUBENI.md`'de. |

## Oyun ve görevler

Hikâye, karakterler, görev akışları (Görev 1–10), teslimat, konuşma, yan görevler ve mini oyunlar [HIKAYE](HIKAYE.md)'dedir. Burada yalnızca sistemi belirleyen kararlar durur.

| Konu | Karar |
| --- | --- |
| Taşınan yük | Leylek yalnızca kundaktaki bebeği taşır, gagasında; gagası çoğu zaman boştur. Bebeğin yüzü hiç görünmez. Yan görevde eşya taşınmaz. |
| Rakipler | Şirket içinde terfi rakibi yok. Rakip dışarıdan: **Baby Basket** (Görev 3); ayrı harita veya fabrikası yok. Kuryesi önüne geçeni hep görür. Arada sağ ya da sol arka çaprazına rastgele bakar; önce haber verir, baktığı alan hafifçe görünür ve oyuncuyu izlemez. Yükseklik saklamaz (O53). |
| Masal gerçek | Bebekleri leylekler üretir ve getirir. Yetişkinler bebeklerin kliniğin tüp bebek programıyla geldiğini sanır; leylekler başvuruları kliniğin posta kutusundan alır, başkan Dr. Rosa gerçeği bilir ve sır olarak saklar, halk bilmez; bu açıkça anlatılmaz, konuşmalardan anlaşılır (O53). Kimse hamile görünmez (O49). |
| Görev akışı | 10 ana görev. Janice'le (Görev 1'de Omar'la) konuşulur; konuşma bitince görev başlar, onay kartı yok → aşamalar → "Bildirmeye dön?" sorusu (evet: kararmayla fabrikaya; hayır: uçarak) → rapor → oyun durmadan üstte **MISSION COMPLETE**. Yalnızca gece biten görevlerden sonra siyah ekranla sabah olur, Storky evinde uyanır. Kaçıncı görev olduğu hiçbir yerde yazmaz (O50). |
| Hedef yazısı | Sağ üstte küçük, sayacın altında (O50). |
| Sonlar | Görev 10'dan sonra Storky her durumda patron olur (O51'de yeniden onaylandı); şirketin hâli yan görev sayısına göre değişir: 0–4, 5–10, 11–15, 16. Yapılan iyilikler yalnızca finalde anılır. Hikâye bitince yalnızca The Big Delivery yeniden oynanır; hepsini görmek için yeni oyun gerekmez (O49). |
| Teslimat | Bebek hedef evin kapı önündeki konma halkasına bırakılır; sepet ve bırakma animasyonu yok, kararmayla geçilir. |
| Görev takibi | Kendiliğinden hiçbir görev takip edilmez; oyuncu duraklatma ekranından elle seçer. Ana görev bitince sağ üstte 7 sn sıradaki görevin adı durur, o sırada takip tuşuna (Y / T) basılırsa takip edilir (O51). |
| Kaybetme ve bırakma | Aşama kaybedilince **Try Again** ya da **Give Up**. Vazgeçince görev alınmamış hâline, Storky aldığı yere döner. Duraklatma ekranında **Restart Mission** ve bırakma vardır (O50). |
| Eğitim | Bütün kontroller baştan açık. Görev 1'de oyun donar, tek hareket tuş simgesiyle gösterilir, yapılınca sürer. "Havada bir daha bas, uç" dersi zıplayışın tepesinde gelir; bu derste kısa basış da tam zıplatır. İlk kundak kuleye götürülürken fren altta yazar, oyun durmaz. Üçüncü kundak çemberin dışına konursa Storky onunla, havada, yolun yarısından yeniden dener. Air Roll zorunlu değildir (O51). |
| Görev 10 avcı tehlikesi | Yalnızca denizde. Yirmi tekne iki ada arasındaki hatta gidip gelir; geniş projektörleri Storky'yi bulunca yavaşça izler. Her an ışığa girmeden geçilecek bir yol vardır. Gizlenme sistemi ve avcı yapay zekâsı yok (O53). |
| Timmy | "Kuş Adası'nda insan yok" kuralının tek istisnası. Orada yalnızca çizgi romanda ve ağır kundak olarak görünür; ağır yük çırpışı ve hızlanmayı azaltır. Villamar'da yan görev verir. |
| Dolaşan canlılar | Birebir aynı görünen iki kişi olmaz. Oturan hep oturur, yürüyen hep yürür; yürüyenler sokak ağında kapıdan kapıya gezer, kapıda solar. Bütün kuşlar ve insanlar sözcüksüz konuşur (O52; insan sesi değil, O54) ve birbirini anlar. |
| Yan görevler | 16 tane: 5 pano, 7 açık dünya, 4 keşif adası. Hepsi gündüz ve birbirinden farklı bir uçuş işi. Birden çoğu alınabilir, aynı anda biri oynanır. Görev verenin başındaki işaret haritadakiyle aynıdır (O50). |
| Kayıp emzikler | 40 emzik; içinden geçince toplanır, haritada görünmez. Edna sayar: her 10 emzikte kanat gücü +%5; 30'dan sonra en yakın emziği haritada işaretler (O49). |
| Mini oyunlar | 4 tane, her keşif adasında bir: Bullseye, Roll With It, Ribbon Snake, Big Kick. Pip konuşarak anlatır, 3'ten geri sayılır, çok uzaklaşınca iptal olur. Bronz, gümüş ve altın madalya; sonu değiştirmez (O50). Duraklatmadan dönünce de 3'ten sayılır. Bullseye: tahtalar giderek küçülür, sonra gezer. Roll With It: yüksekliği sabit, hızlanan koridor; dışına çıkmak yanmaktır. Big Kick: 10 atış, süre ve yanma yok; havada başlar, kalede maket yürür, puan hız × bölge (O53). |
| İş panosu | Cargo Yard'da; Görev 1'den sonra Omar tanıtır. Yalnızca 5 pano görevi asılıdır, işler Görev 1–4'ten sonra 1, 2, 1, 1 açılır (O50). |

## Dünya

Yerleşim kuralları (villa sokağı, park, bahçe, çit, sokak eşyası, ada ölçüleri) [YERLESTIRME](YERLESTIRME.md) "Yerleşim kuralları"nda; model ölçüleri [MODEL_STANDARDI](MODEL_STANDARDI.md)'ndadır.

| Konu | Karar |
| --- | --- |
| Dünya planı | Adaların, bölgelerin ve tepelerin yeri [DunyaPlani.json](../Kaynak/Dunya/DunyaPlani.json)'daki onaylı plandır. Dünya bir temeldir; yeni yer ve ayrıntı eklenebilir. |
| Bölge içi plan | Her eşya bir sebeple durur, rastgele serpme yok. Yeni bir bölge önce yukarıdan çizilmiş planla Safa'ya sunulur, onaydan sonra dizilir. |
| Açık alanlar | Nehir, park, meydan ve ana caddeler binasız: uçuş koridoru ve yön bulma çizgisi. |
| Parklar | İlk bakışta park olduğu anlaşılır: yüksek demir çit, girişte kapısız kemer ve üstünde adı, içi dolu, ortada konulacak açık çim. |
| Ev numaraları | Her evin numarası var: bölge adının baş harfleri, tire, sıra (`SV-12`, tek kelimelik bölgede `R-30`). |
| Kuş Adası | Kuşlar müstakil, bahçeli evlerde yaşar, yuva yok; insan yok. Kuşa özgü mimari: yuvarlak hatlar, saz çatı. |
| İnsan Adası | Görünüş Ege-Akdeniz (1–2 kat, kiremit çatı, taş ve sıva), düzen Amerikan banliyösü; yalnızca Old Town sık ve dar sokaklı. |
| Fabrika | Masalsı: borular, bacalar, renkli bantlar. StorkWorks'te yalnızca leylekler çalışır. |
| Keşif adaları | 4 ada: Rookstone Fort, Twisty Canyon, Sunny Lagoon, Windmill Knoll. Her birinde simge, orta termik, bir mini oyun, bir yan görev, emzikler. İnsan yaşamaz. |
| Araçlar | Limanda tekneler var; araba yok. |
| Konma | Su ve ağaç dışındaki her sabit yüzeye konulabilir; hareketli eşyaya konulmaz. |
| İç mekânlar | Açık dünyadaki modellerin içi yok. Etkileşim → siyah ekran → ayrı sahne; kapı ve pencere açılmaz. Oynanan iki sahne: Storky'nin evi ve fabrika. Çocuk odası yalnızca çizgi roman seti. İsteğe bağlı oda yok. |
| İç mekânda | Yürüme, zıplama, konuşma, etkileşim; uçma yok. Evde koşma kapalı, fabrikada açık. İçeride kapatılan oyun binanın kapısının önünde başlar. |
| Dalgalar | Yalnızca Görev 2, 5 ve 10'da, deniz üstünde alçak uçarken önde engel olarak çıkar; fırtınada daha büyük ve sıktır. Dört türü vardır, biçimleri ve geliş yönleri değişir. Uyarısı yukarı kaçmaya yetecek kadar önce gelir. Dalgaya her temas yanmadır (O53). |
| Görev eşyaları | Görev kurar, bitince kaldırır. Dünyada kalıcı tek toplanabilir kayıp emziklerdir. |

## Uçuş

Geçerli sayılar [TEKNIK](TEKNIK.md) bölüm 3'tedir; buradaki sayılar Safa'nın özellikle seçtiği eşiklerdir.

| Konu | Karar |
| --- | --- |
| Hareketler | Kanat çırpma, süzülme (varsayılan durum), fren, Air Roll. Ayrı dalış hareketi yok: burnu indirmek yüksekliği hıza, kaldırmak hızı yüksekliğe çevirir. |
| Enerji modeli | Toplam enerji = hız + yükseklik; hiçbir hareket bedava hız eklemez. Enerji yalnızca termik ve stamina (A, R2) ile kazanılır. Dalıp çıkan leylek düz süzülenden verimli olamaz: tırmanış, dalışın verdiğinden çok hız yer (O54). |
| Burun açısı | Çubuk bırakılınca burun düze döner ve her hızda düz kalır; Storky kendiliğinden aşağı bakmaz (O54). Stall'da çubuk burnu kaldıramaz. |
| Alçalma eğrisi | Düz bakan leylek hızına göre alçalır, sonsuza kadar düz uçulmaz. En verimli hız 12–14 m/s; yavaşta ve hızlıda alçalma artar. Yavaşken alçalan leylek kendiliğinden hızını toparlar; alçalmıyorsa (termikte asılı, yerinde çırpma) ileri hız kazanmaz (O54). |
| Kanat çırpma (A) | Yalnızca yükseklik verir, hıza dokunmaz; hızlandıkça azalır. Basılı tutuldukça kanatlar durmadan çırpar: yükseliş biraz yavaş başlar, 1,5 sn'de tam hızına çıkar; bırakınca süzülür. Kısa dokunuş bir vuruştur (O54). Yükselmenin en kârlı yoludur: aynı staminayla R2 ile burnu dikmenin ~2 katı yükseltir (O54). |
| İleri itme (R2) | Basılı tutuldukça iter ve stamina harcar. 30 m/s'den sonra hızlanma ve harcama yarıya iner; düzde ~36 m/s'ye çıkarır, 40 yalnız dalışta (O54). |
| Hız tavanı | 40 m/s (dalışta). |
| Fren (L2) | Stamina harcamaz, sıfıra kadar yavaşlatır; R2 ile birlikte basılırsa fren kazanır. L1/R1 yön vermeden döndürür. L2 bırakılmadan A'ya basılınca fren alçalması kesilir, Storky basılı tutulduğu sürece hafifçe yükselir (O54). Çubuk sağ/sol döndürür, ileri/geri yavaşça ilerletir. Otomatik iniş yok. |
| Air Roll (L1/R1) | Basılıyken 45° yatık, bırakınca düz; ara açı yok. Her hızda açık, ek alçalma getirmez. Yatınca o yöne kendiliğinden döner, çubuk gerekmez; kolda ve klavyede aynıdır (O54). Parkurların ana hareketi. |
| Dönüş | Çubuk ve Air Roll ayrı ayrı döndürür; biri öbürünü hızlandırmaz ya da yavaşlatmaz, ikisi birden basılıysa dönüşleri toplanır (O54). Dönüş hız kaybettirir. Kontroller dünyaya göredir, yatışla değişmez. |
| Yer etkisi | Zemine veya suya ~4 m'den yakın ve 16 m/s üstünde stamina hızlı dolar (O51, risk ödülü); alçalmaya ve hıza dokunmaz. |
| Ağaçlar | Ağaçlara konulmaz. Taçtan geçerken hız yarıya düşer; gövde katıdır. |
| Dünya sınırı | Yükseklik sınırı her şey için 250 m: çırpma, itme, hızla tırmanma ve termik bunun üstüne çıkarmaz (O54). Yanlarda görünmez duvar yok: adalardan ~1 km uzakta sis leyleği nazikçe geri çevirir. |

## Stamina ve termik

| Konu | Karar |
| --- | --- |
| Harcama ve dolum | Havuz 100. Yalnızca A ve R2 harcar; kalkış ve fren harcamaz. Konunca 2 sn'de dolar, süzülürken çok yavaş (sonsuz uçuşa yetmez, O54), termiğin içinde ve yere yakın hızlı uçuşta hızlı (O51). R2 basılıyken dolmaz. |
| Gösterge | Yeşil, 15'in altında sarı; sıfırlanınca kırmızı: 15'e dolana kadar A ve R2 çalışmaz. Renkler keskin değişir. Storky'nin yorulma sesi yoktur (O54). |
| Termik | Dikey silindir; içinde her yerde aynı güçte yükselinir, tepede söner. Hıza dokunmaz; L2 ile yerinde yükselinir, daire çizmek gerekmez. Sınırı saydam duvarla bellidir. Checkpoint değildir (O51). |
| Termik sınıfları | Hepsi 180 m yüksek. Her ana adada 1 büyük (çap 60 m), her keşif adasında 1 orta (45 m), her büyük kayalıkta 1 küçük (30 m); açık denizde yok. |

## Kontroller ve kamera

| Konu | Karar |
| --- | --- |
| Gamepad | Sol çubuk: yürüme, havada burun ve dönüş. Sağ çubuk: kamera; R3 havada kamerayı arkaya alır. A: zıplama, havada kalkış, kanat vuruşu, düşerken kanat açma. R2: koşma, itme. L2: fren. L1/R1: Air Roll. X: etkileşim (yalnızca yerde). Tetikler dijital. |
| Klavye ve fare | W/S burun, A/D dönüş, Q/E Air Roll, Space zıplama ve kanat, sol Shift yerde koşma, sol tık havada itme, sağ tık fren (O54), F etkileşim, fare kamera. |
| Tuş değiştirme | Klavye/fare ve gamepad ayrı değişir; seçilen tuş başka işlemdeyse ikisi yer değiştirir. Çubuklar, fareyle kamera, Esc ve Start sabit. Xbox, PlayStation ve Nintendo kolunda tuşların yeri aynıdır; Nintendo'nun ters onay düzeni kullanılmaz. |
| Kamera | Yerde ve havada serbest: bırakıldığı yerde kalır, kuşa kilitlenmez, asla ters dönmez. Frende biraz geri çekilip yukarıdan bakar (konma yeri görünsün). |
| Kamera ayarları | Kamera uzaklığı, görüş açısı, hız genişlemesi, Air Roll yatışı (0°–45°, varsayılan yarısı) ve titreme oyuncunun ayarıdır; yeni kamera işi bu ayarlara uyar (O51). |

## Yerde hareket

| Konu | Karar |
| --- | --- |
| Yürüme ve zıplama | Yürüme, R2 ile koşma, A ile zıplama (erken bırakınca alçak). Hız yüzün yönünü izler, yana kayma yok. 50°'den dik yüzeye yürünmez. Hareketi fizik sürer, root motion kapalı. |
| Kalkış | Zıpla, havadayken tekrar A. Bedavadır; havaya o anki hızla çıkılır, koşarak kalkış hızlıdır. Yere çok yakınken A kalkış değil yeniden zıplamadır. |

## Başarısızlık ve kayıt

| Konu | Karar |
| --- | --- |
| Çarpma | Her yerde aynı: 16 m/s ve altında zemine değince konulur, üstünde kapaklanma → checkpoint; sığ açı da affedilmez. Duvar, kayalık ve direğe yalnızca 16 m/s üstünde dik çarpmak yakar, öteki temasta leylek kayar. |
| Düşme | Kanatsız düşüşte ~10 m'ye kadar güvenli, yükseği kapaklanma; A ile kanat açmak kurtarır. |
| Su | Hız ne olursa olsun yalnızca model tamamen batınca yanılır; sıyırmanın süre sınırı yok. Kıyıdan suya yürünür; yüzme yok. |
| Checkpoint | Uçarken 10 sn'de bir altındaki uygun yer; yerde 1 sn durunca da. Su, ağaç, dik yer ve hareketli eşya kaydedilmez. Dönüşte stamina dolu, taşınan bebek geri gelir. Görevlerde de aynı. |
| Kayıt yuvaları | Tek Play düğmesi 4 yuvayı açar; dolu yuva son checkpoint'ten sürer, boş yuva yeni oyun. Silme onay ister. Biten görev ve toplananlar kendiliğinden kaydedilir, yarım kalan görev baştan başlar. |
| Karaktere çarpma | Karakterler katıdır, Storky yanından kayar; hiçbir hızda yakmaz, üstüne konulmaz. Uçan kuşlar katı değildir. |
| Konma aralığı | İki konma noktası arası en fazla ~650 m (~50 sn uçuş). |

## Arayüz

| Konu | Karar |
| --- | --- |
| Duraklatma ekranı | Oyun durur, arkada kararmış görünür; paneller saydam koyu. Solda menü; sağda açılıp kapanan gruplarla ana hikâye, yalnızca alınan yan görevler ve bitenler; ortada seçilenin özeti. Mini oyunlar listede yazmaz (O51). |
| Ayarlar | Tek "Settings"; solda Display, Audio, Controls, Camera. On/Off seçimi sağa sola geçince hemen uygulanır, onay istemez; yalnızca ekran kipi ve çözünürlük onay ister. Listelerde yön basılı tutulunca hızlı gezilir; kaydırma çubuğu ince ve saydamdır. Yeni ayar bu bölmelerden birine girer (O51). |
| How to Play | Yeni sistem gelince ya da sistem değişince konusu güncellenir. Uçuş dengesi bitince baştan elden geçer (O51). |
| Harita | El çizimi 2D; oynarken köşede mini harita durur (O52). Görünenler: Storky, bölge adları, termikler, aktif hedef, sıradaki ana görev, alınan ve açık yan görevler, mini oyunlar; işaretlerin açıklaması açılıp kapanır. Emzikler gösterilmez (Edna'nınkiler dışında). |
| Test sürümü | Test paneli ve F2 bilgisi yok. Yalnızca haritadan ışınlanma ve hedef atlama (F1 ya da D-pad sol, basılı tutarak) açık; son sürümde ikisi de kapanır (O53). |
| Ana menü | Yazı leylek harflerden oluşan STORKY; seçili seçeneği turuncu gaga tutar. Arkada oyundan çekilmiş Featherby manzarası durur, içinde Storky olmaz (O53). |

## Reddedilenler

Bunlar yeniden önerilmez.

- **Uçuş:** analog tetik · fren için stamina · Air Roll'da ek alçalma, düşük hızda Air Roll'u kapatmak · yer etkisinde net hız kazancı · süzülme menzili ipucu · hava akıntıları (parkurda da yok) · genel rüzgâr sistemi · V formasyonu / grup uçuşu · ayrı stall animasyonu · karada sığ temasın affedilmesi · konma yerine yakın otomatik yumuşak iniş.
- **Termik ve su:** termikte daire çizme zorunluluğu · dalga sırtından yükselme · dalga tepesinden su sıyırma.
- **Dünya ve arayüz:** gün döngüsü · leylek yuvaları · bacaya konma hedefi · hızlı yolculuk · çevrimiçi liderlik tablosu (sunucu ve bakım gerektirir) · garaj ve bahçe kapısı.
- **Görev ve hikâye:** gece teslimatı panosu (Night Delivery) · iş emri ve "görev tamamlandı" kartı · "10'da 2" gibi görev sayısı · zorunlu Air Roll · teslim sepeti · uçarken telsizle konuşma · seçmeli cevap · kargoyu ayakta taşımak · bebek bırakma animasyonu · karakter başına ayrı leylek türü · Görev 3'te yarış · Görev 10'da gizlenme sistemi, avcı yapay zekâsı ve Villamar'da avcı · kartpostallar · öten toplanabilir · mini oyun fikirleri: Arch Dash, Canyon Rally, Balloon Bonanza, Mill Run, Musical Perches, Last Second, Hot Diaper, Strike a Pose.
- **Çalışma düzeni:** terminal tabanlı çoklu ajan orkestrası, dalga sistemi, PR ve çoklu dal akışı · Antigravity Orchestrator · ajanların Gemini CLI çalıştırması (hesap riski) · fal ile konsept veya referans görsel · önceki kurulumda üretilen kod, sahne ve modeller.
