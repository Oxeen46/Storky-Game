# Storky · Kararlar

Oyunun bundan sonrasını etkileyen onaylı kararlar: **ne** ve gerekiyorsa **neden**. **Kaç** ve **nasıl** alanının belgesindedir.

**Kaynak sırası:** 1) Safa'nın son talimatı 2) bu dosya 3) alanının belgesi: [HIKAYE](HIKAYE.md), [TEKNIK](TEKNIK.md), [MODEL_STANDARDI](MODEL_STANDARDI.md), [KARAKTERLER](KARAKTERLER.md), [YERLESTIRME](YERLESTIRME.md) 4) [GDD](Storky_GDD.pdf) (30 Kasım 2026 tarihli ilk tanıtım; hikâyesi eskidir). Çelişki görülürse uygulamadan önce Safa'ya bildirilir. Henüz alınmamış kararlar [DURUM](DURUM.md) "Alınacak kararlar"dadır ve karar değildir.

Her konuda tek geçerli satır durur; yeni karar eskisinin yerine yazılır. Oyuna işlenmiş ve artık bir şeyi etkilemeyen karar silinir (geçmişi [oturum notlarında](oturumlar/) ve git'te durur). "O45" = Oturum 45.

## Genel

| Konu | Karar |
| --- | --- |
| Platform | Windows PC; dağıtım Microsoft Store. Oyun **Storky**, şirket **StorkWorks**; bu adlar değişirse eski kayıtlar bulunmaz. |
| Takvim | Gantt bağlayıcı değil; hedef 22 Ocak 2027'den önce yayınlamak. |
| Görsel yön | Sıcak, stilize low poly ([MODEL_STANDARDI](MODEL_STANDARDI.md)). His referansları: ISLANDERS, Poly Skies, The Tree, Impossible Pizza Delivery; kopyalanmaz. |
| Ada renk kimliği | Kuş Adası sıcak turuncu-yeşil; İnsan Adası kiremit-krem-mavi. İlham Ege ve Akdeniz kıyı kasabası. |
| Renk paleti | Paletteki kare yer değiştirmez; yeni renk boş kareye eklenir (yoksa o kareyi kullanan bütün modeller yanlış renge döner). |
| Gün saati | Üç sabit ışık, saat akmaz. **Gündüz:** sıcak öğleden sonra; serbest gün, yan görevler, mini oyunlar, gündüz görevleri. **Gece:** yalnızca bebek teslim edilen görevler ve panodaki Night Delivery; mavi ay ışığı, her şey net görünür. **Şafak:** yalnızca Görev 10'un dönüş uçuşu ve final sayfaları. Geçiş çizgi roman karesi veya kararma arkasında. Lambalar parlayan yüzeydir, gerçek ışık değil. |
| Karakter görünüşü | Büyük baş ve gaga, ince uzun bacaklar. İnsanlar ve leylek dışı kuşlar **B · Leylek kuzeni** tarzında (KARAKTERLER 2a). Kuşlarda tam kıyafet yok, basit aksesuar; istisna Janice'in uzun kızıl saçı. Yüzde yalnızca göz kırpma ve gaga açma. |
| Storky'nin aksesuarı | Oyuna şapkasız başlar, Görev 1'de şirket şapkasını alır. Her son kendi patron şapkasını verir; açılan şapkalar duraklatma menüsünden takılır. 40 emzik tamamlanınca şapkaya altın emzik iğnesi (O49). |
| Ortak leylek gövdesi | Bütün leylekler Storky'nin gövdesini, iskeletini ve kliplerini kullanır; fark aksesuar, tüy rengi ve ses tonunda. İstisna Percy (kendi ölçüsü ve klipleri). |
| Oyunda olmayan hayvanlar | Keçi, kedi ve yengeç oyunda olmaz, modeli yapılmaz (O32). |
| Kodla yapılan hareket | Air Roll ve dönüş yatışı, göz kırpma, konuşurken gaga açma, konuşmada başın karşıdakine dönmesi. Ayak oturtma (IK) sonra, Animation Rigging ile. |
| Bebek taşıma | Gaga kundağı tutar, baş hafif yukarı; yalnızca boyun, baş ve gagaya etki eden üst katman, ayrı taşıma klibi yok. |
| Kundağı alma | Storky yerdeki kundağı gagasıyla alır (`KundakAlma`); bütün teslimatlarda kullanılır. Alırken kaymasın diye önce kendiliğinden doğru yere hizalanır (TEKNIK bölüm 3 "Kundak alma"). Bırakma animasyonu yok, kararmayla geçilir (O47). |
| Grafik ayarları | Şimdilik tek ayar; menüde yalnızca VSync (varsayılan açık) ve FPS sınırı. Yüksek / Orta / Düşük kademeleri en son, derleme ölçümlerine göre. Zamansal büyütücü (FSR 2/3, DLSS, STP) kullanılmaz. |
| Test donanımı | Yüksek: RTX 4060 Laptop. En düşük: RX 560 4 GB, 1080p 60 FPS. 21:9 desteklenir. |
| Oyun boyutu | Sabit üst sınır yok. |
| Hazır modeller | Önce CC0. CC-BY'yi Claude inceler, kullanmadan önce Safa'ya sorar. Hepsi [CREDITS](../CREDITS.md)'e yazılır; CC-BY'de yapanın adı oyundaki emeği geçenler ekranında da yer alır. CC-BY-SA, ND ve NC kullanılmaz. |
| Ölçek | 1 Unity birimi = 1 m. Leylek ~1,1 m, insan ~1,75 m; Kuş Adası'ndaki her yapı insan ölçüsünün ~0,63 katı. |
| Oyun dili | Ana dil İngilizce: menü, arayüz, diyalog, kişi ve yer adları. Bütün metinler metin tablosundadır, koda gömülmez; Türkçe sonradan ikinci dil olabilir. Dosya ve kod adları Türkçe. |
| Modelde yazı | Okunur yazı yok; istisnalar park, bahçe ve zeytinlik adı ile ev numarası. |
| Ton ve yaş kitlesi | Yetişkinlere sarkastik, absürt iş yeri komedisi. Küfür ve kara mizah olabilir. Grafik şiddet ve yaralanma gösterilmez; avcı tehlikesi (Görev 10) ve Timmy'nin bayılması (Görev 4) karikatürize ve panelle verilir. |
| Anlatım | Ara sahneler ve açılış çizgi roman sayfasıdır: paneller, balonlar, ses yazıları (arayüz metni, modelde değil). Konuşma balonunda konuşanın yüzü görünür. Atlama yalnızca daha önce izlenmiş sahnede, basılı tutarak (O49). |

## Çalışma düzeni

Git, iş dağıtımı, efor, Antigravity ve kontrol ölçüsü [CLAUDE.md](../CLAUDE.md)'de; isimlendirme [AGENTS.md](../AGENTS.md)'dedir.

| Konu | Karar |
| --- | --- |
| Repo | GitHub'da public; ders projesi, hoca görebilmeli. |
| Build | Safa açıkça istemeden asla build alınmaz; geliştirme ve ölçüm build'i dahil (O46). |
| Antigravity ve Gemini | Değiştirilmemiş `agy`'yi yalnızca ana ajan çalıştırır; giriş bilgileri başka yazılımda kullanılmaz. Şartların 6. maddesi ve SSS (Aralık 2026) buna izin veriyor; ihlalde yalnızca Antigravity erişimi askıya alınır. Gemini CLI'ı hiçbir ajan çalıştırmaz. |
| Görsel üretimi | Konsept, referans, ikon ve harita görselini Claude `agy` ile üretir, kota dolarsa Meshy `nano-banana` ile. Safa seçip onaylayınca modele geçilir (`gorsel-istek` tarifi). |
| Seçim | Safa görsel, model önizlemesi ve animasyon videosunu seçim sayfasında seçer. |
| Model onayı | Yeni model önce Safa'ya gösterilir, onaylayınca oyuna girer; Safa aksini söylerse değişir (O47). |
| Model üretimi | Sıra: standarda uyan hazır CC0 model → basit parça Blender'da elle → karmaşık simge yapı Meshy'den. Bütün karakterler Blender'da betikle. Kuş iskeleti ve animasyonu Blender'da elle; insanların iskeleti ve hazır hareketleri Meshy'den (`model-hatti` tarifi). |
| Ses üretimi | Efekt, ortam, arayüz, gibberish konuşma ve kısa müzik fal ile (toplam tavan 7,5 $; kredi bitti, Safa yükler). Uzun müziği Safa Gemini uygulamasıyla yapar. Liste `Others/Storky-Others/Ses/`. |
| Harcama | Meshy: bakiye 200 krediye inene kadar sormadan; altına düşürecek işlem önce sorulur. fal: kredi yüklendiğinde tek iş 0,30 $'a, günde 2 $'a kadar sormadan; üstü ve video her zaman sorulur. |
| Claude limiti | Limit dolunca kod başka araca kaydırılmaz; Safa test eder, limit yenilenince devam edilir. |
| Performans ölçümü | Karar yalnızca Windows derlemesindeki ölçümle verilir; editör ölçümü kullanılmaz ve kaydedilmez. |
| Others klasörü | Ham dosya, konsept, referans ve taslaklar repo dışında `Documents/Others/Storky-Others`'ta; düzeni oradaki `OKUBENI.md`'de. |

## Oyun ve görevler

Hikâye, karakterler, görev akışları (Görev 1–10), teslimat, konuşma, yan görevler ve mini oyunlar [HIKAYE](HIKAYE.md)'dedir. Burada yalnızca sistemi belirleyen kararlar durur.

| Konu | Karar |
| --- | --- |
| Taşınan yük | Leylek yalnızca kundaktaki bebeği taşır, gagasında; gagası çoğu zaman boştur. Bebeğin yüzü hiç görünmez. Yan görevde eşya taşınmaz. |
| Rakipler | Şirket içinde terfi rakibi yok. Rakip dışarıdan: **Baby Basket** (Görev 3); ayrı harita veya fabrikası yok. |
| Masal gerçek | Bebekleri leylekler üretir ve getirir. Yetişkinler bebeklerin kliniğin tüp bebek programıyla geldiğini sanır; leylekler başvuruları kliniğin posta kutusundan alır, Dr. Rosa kliniğin ruhsatını bilmeden imzalar. Kimse hamile görünmez (O49). |
| Görev akışı | 10 ana görev. Janice'e git → **iş emri kartı** (n/10: ne oldu, ne yapılacak, nasıl kaybedilir) → aşamalar → "Bildirmeye dön?" kartı (evet: kararmayla avlu; hayır: uçarak) → rapor → **MISSION COMPLETE** → siyah ekran → Storky sabah evinde horoz sesiyle uyanır → **serbest gün**: hedef yazısı yok, oyuncu istediğini yapar (O49). |
| Gece teslimatı | Gece geçişi çizgi roman karesiyle; kundak avludan alınır, hedef kapıya bırakılır, sonra bildirilir. |
| Hedef yazısı | Yeni hedefte üstte 5 sn görünür, sonra söner; işaret ve mesafe kalır (O49). |
| Sonlar | Görev 10'dan sonra Storky her durumda patron olur; şirketin hâli yan görev sayısına göre değişir: 0–4, 5–10, 11–15, 16. Yapılan iyilikler yalnızca finalde anılır. Hikâye bitince yalnızca The Big Delivery yeniden oynanır; hepsini görmek için yeni oyun gerekmez (O49). |
| Teslimat | Bebek hedef evin kapı önündeki konma halkasına bırakılır, sepet yok. Hedef haritada işaretli; ekranda mesafesiyle küçük bir işaret ve adres fişi. Süreli teslimatta süre halkaya konunca durur. |
| Konma işareti | Model değil, Unity efekti; ışık sütunu yok (O48). Uzaktan yönü ekrandaki nokta gösterir, yaklaşınca yerde yavaşça büyüyüp küçülen parlak halka ve birkaç tüy belirir. Konunca halka bir kez parlar ve kapanır. |
| Görev başlatma | Ana görev Janice'ten kartla alınır; kart geri çevrilebilir. Açık dünya görevini veren karakterin başında noktası vardır, konuşunca kart açılır. Pano görevleri Cargo Yard'daki iş panosundan alınır. Süren iş duraklatma menüsünden bırakılır (O49). |
| Görev geçişi | Kararma ve kart; görev adı ekranda büyük yazıyla geçer. |
| Kontrollerin açılması | Bütün kontroller baştan açık. Görev 1'de her hareket tuş simgesiyle tek tek öğretilir, Air Roll (Q/E) dahil; yapılmadan sıradakine geçilmez (O49). |
| Oyunun başı | Oyun Storky'nin Koru mahallesindeki evinde başlar; ilk iş görevi Cargo Yard'da. |
| Görev 3 (The Tail) | Yarış değil takip: kuryeye görünmeden arkasında kalınır. Çok yaklaşma ve çok uzaklaşma göstergeyle uyarılır; kaybedince aşama yeniden başlar. |
| Görev 9 (Dr. Genius) | Matematik halkaları; parkur Featherby'nin üstünde kurulur. İki tur; her turda 6 sorunun en az 4'ü doğru olmalı (O49). |
| Görev 10 avcı tehlikesi | Yalnızca denizde, avcı teknelerinin göğü tarayan projektörleri; hüzme gerçek ışık değil Unity efektidir. Bulan ışık birkaç saniye yavaşça izler; gösterge dolmadan kaçılır. Gizlenme sistemi ve avcı yapay zekâsı yok. |
| Timmy | "Kuş Adası'nda insan yok" kuralının tek istisnası. Kuş Adası'nda yalnızca çizgi romanda ve ağır kundak olarak görünür (stamina daha çok harcanır); Villamar'da yan görev verir (Make a Splash). |
| Dolaşan canlılar | Birebir aynı görünen iki kişi olmaz. Oturan hep oturur, yürüyen hep yürür; yürüyenler sokak ağında kapıdan kapıya gezer, kapıda solar. Bütün kuşlar ve insanlar gibberish konuşur ve birbirini anlar. |
| Yan görevler | 16 tane: 5 pano, 7 açık dünya, 4 keşif adası (üçer bölümlü). Hepsi gündüz ve birbirinden farklı bir uçuş işi; bitince kart ve sayaç (O49). |
| Night Delivery | Panodan istenildiği kadar yapılan gece teslimatı; sona sayılmaz. Süre bitince iptal olmaz, "geç" sayılır (O49). |
| Kayıp emzikler | 40 emzik dünyaya eşit yayılır; içinden geçince toplanır, ötmez, haritada görünmez. Edna sayar: her 10 emzikte kanat gücü +%5; 30'dan sonra en yakın emziğin yerini haritaya işaretler (O49). |
| Mini oyunlar | 4 tane, her keşif adasında bir: Bullseye (dart tahtasına konma), üç koridorlu kaçış, Ribbon Snake, Big Kick. Harita düzenine bağlı kalmaları gerekmez. Bronz, gümüş ve altın madalya; sonu değiştirmez (O49). |
| İş panosu | Cargo Yard'da duran gerçek pano: pano görevleri ve Night Delivery. Storky's Corkboard ayrıca yok; ilerleme duraklatma ekranındadır (O49). |

## Dünya

Yerleşim kuralları (villa sokağı, park, bahçe, çit, sokak eşyası, ada ölçüleri) [YERLESTIRME](YERLESTIRME.md) "Yerleşim kuralları"nda; model ölçüleri [MODEL_STANDARDI](MODEL_STANDARDI.md)'ndadır.

| Konu | Karar |
| --- | --- |
| Dünya planı | Adaların, bölgelerin ve tepelerin yeri [DunyaPlani.json](../Kaynak/Dunya/DunyaPlani.json)'daki onaylı plandır. Dünya bir temeldir; yeni yer ve ayrıntı eklenebilir. |
| Bölge içi plan | Her eşya bir sebeple durur, rastgele serpme yok. Yeni bir bölge önce yukarıdan çizilmiş planla Safa'ya sunulur, onaydan sonra dizilir. |
| Açık alanlar | Nehir, park, meydan ve ana caddeler binasız: uçuş koridoru ve yön bulma çizgisi. |
| Parklar | İlk bakışta park olduğu anlaşılır: yüksek demir çit, girişte kapısız kemer ve üstünde adı, içi dolu, ortada konulacak açık çim. |
| Bahçe ve tarla sınırı | Meyve bahçesi ve zeytinlik parklar gibi demir çitli ve kemerli. Hobi bahçesi ve tarla ahşap çitli; her kenarın ortasında 2 çitlik boşluk (O47). |
| Ev numaraları | Her evin numarası var: bölge adının baş harfleri, tire, sıra (`SV-12`, tek kelimelik bölgede `R-30`). |
| Kuş Adası | Kuşlar müstakil, bahçeli evlerde yaşar, yuva yok; insan yok. Kuşa özgü mimari: yuvarlak hatlar, saz çatı. |
| İnsan Adası | Görünüş Ege-Akdeniz (1–2 kat, kiremit çatı, taş ve sıva), düzen Amerikan banliyösü; yalnızca Old Town sık ve dar sokaklı. |
| Fabrika | Masalsı: borular, bacalar, renkli bantlar. StorkWorks'te yalnızca leylekler çalışır. |
| Keşif adaları | 4 ada: Rookstone Fort, Twisty Canyon, Sunny Lagoon, Windmill Knoll. Her birinde simge, orta termik, bir mini oyun, bir yan görev, emzikler. İnsan yaşamaz. |
| Araçlar | Limanda tekneler var; araba yok. |
| The Daisy ve avcı tekneleri | Sallanmaz, üstlerine konulur. Daisy yalnızca Görev 6'da depodur. |
| Konma | Su ve ağaç dışındaki her sabit yüzeye konulabilir; hareketli eşyaya konulmaz. |
| Çarpışma | Önce boyut, sonra kullanım belirler (MODEL_STANDARDI bölüm 10); en uzun kenarı 70 cm ve altı eşya katı değildir. |
| Hareketli süsler ve efektler | Eşyada iskelet yok: parça kodla döner, bez ve bitki shader ile dalgalanır, buhar, ateş ve su efekttir (KARAKTERLER bölüm 3). Meydan çeşmesinde su akar. Yalnızca evden büyük yapıların bacası tüter. |
| Dış camlar | Cam gibi görünür, yansıma yok. Arka bahçe havuzu ve yol şerit çizgisi de yok. |
| İç mekânlar | Açık dünyadaki modellerin içi yok. Etkileşim → siyah ekran → ayrı sahne; kapı ve pencere açılmaz. Oynanan iki sahne: Storky'nin evi ve fabrika (Simoné'nin ofisi aynı sahnede). Çocuk odası yalnızca çizgi roman seti. İsteğe bağlı oda ve etkileşim yok. |
| İç mekânda | Yürüme, zıplama, konuşma, etkileşim; uçma yok. Evde koşma kapalı, fabrikada açık. Etkileşimler: evde çıkış kapısı ve Görev 1 mektubu; fabrikada çıkış kapısı, Omar, Janice, Simoné. Üçü yürümez, görev anlarında siyah ekranda yer değiştirir. İçeride kapatılan oyun binanın kapısının önünde başlar. |
| Etkileşim noktası | Etkileşilen her şeyin üstünde küçük nokta; alana girince tuş ekranın altında yazar ("F Enter"). Arada engel varsa nokta görünmez. |
| Pencereden dışarısı | Kapalı cam; arkasında binanın gerçek yerinden çekilmiş 360° görüntü, yürüdükçe kayar. Perde yok. |
| Dalgalar | Yalnızca deniz üstünde uçarken, rastgele aralıklarla önde engel olarak çıkar; ses ve görsel uyarısı olur. Dalgaya her temas yanmadır. |
| Görev eşyaları | Görev kurar, bitince kaldırır. Dünyada kalıcı tek toplanabilir kayıp emziklerdir. |

## Uçuş

Geçerli sayılar [TEKNIK](TEKNIK.md) bölüm 3'tedir; buradaki sayılar Safa'nın özellikle seçtiği eşiklerdir.

| Konu | Karar |
| --- | --- |
| Hareketler | Kanat çırpma, süzülme (varsayılan durum), fren, Air Roll. Ayrı dalış hareketi yok: burnu indirmek yüksekliği hıza, kaldırmak hızı yüksekliğe çevirir. |
| Enerji modeli | Toplam enerji = hız + yükseklik; hiçbir hareket bedava hız eklemez. Enerji yalnızca termik ve stamina (A, R2) ile kazanılır. Dalıp çıkan leylek düz süzülenden verimli olamaz. |
| Burun açısı | Çubuk bırakılınca burun yavaşça düzelir. Çok yavaşlayınca burun kendiliğinden iner ve hız toparlanır; stall'da çubuk burnu kaldıramaz. Düşük hızda asılı kalınmaz. |
| Alçalma eğrisi | En verimli hız 12–14 m/s; yavaşta ve hızlıda alçalma artar. |
| Kanat çırpma (A) | Yalnızca yükseklik verir, hıza dokunmaz; hızlandıkça azalır. Vuruş bitmeden yenisi yok; tam vuruş maliyeti yoksa çırpılmaz. Aynı staminayla R2 ile hızlanıp burnu kaldırmaktan belirgin daha çok yükseltir. |
| İleri itme (R2) | Basılı tutuldukça iter; ~18 m/s üstünde gücü azalır, maliyeti artar. Hız kazandıran tek tuştur. |
| Hız tavanı | 40 m/s. |
| Fren (L2) | Stamina harcamaz, sıfıra kadar yavaşlatır; A ve R2 kilitli, L1/R1 çalışır, R2 ile birlikte basılırsa fren kazanır. Frende çubuk burnu oynatmaz: sağ/sol döndürür, ileri/geri yavaşça ilerletir. Yere yakın alçalma yumuşar; otomatik iniş yok. Paraşüt pozu, termikte de. |
| Air Roll (L1/R1) | Basılıyken 45° yatık, bırakınca düz; ara açı yok. Her hızda açık, ek alçalma getirmez. Parkurların ana hareketi. |
| Dönüş | Yatış tek başına döndürmez, çubuk döndürür; yatıkken aynı yöne çubuk çok daha hızlı döndürür. Dönüş hız kaybettirir. Kontroller dünyaya göredir, yatışla değişmez. |
| Yer etkisi | Zemine veya suya ~4 m'den yakın ve 16 m/s üstünde stamina 3 kat hızlı dolar (risk ödülü); alçalmaya ve hıza dokunmaz. Göstergesi altın sarısı iki ok. |
| Ağaçlar | Ağaçlara konulmaz. Taçtan geçerken hız yarıya düşer, kısa sendeleme ve yaprak sesi; gövde katıdır. |
| Dünya sınırı | Görünmez duvar ve tavan yok: kanat vuruşu 120 m'den sonra zayıflar, 150 m'de yükseltmez; adalardan ~1 km uzakta sis leyleği nazikçe geri çevirir. |

## Stamina ve termik

| Konu | Karar |
| --- | --- |
| Harcama ve dolum | Havuz 100. Yalnızca A ve R2 harcar; kalkış ve fren harcamaz. Konunca 2 sn'de dolar, süzülürken yavaşça, R2 basılıyken dolmaz. Termikte özel dolum yok. |
| Stamina göstergesi | Zelda BotW tarzı küçük kalın halka, leyleğin sol üstünde, onunla üst üste binmez. Yeşil; üç vuruşluktan azken sarı, bir vuruşluk kalmayınca kırmızı. Dolu ve sakinken söner; yetmeyen hareket denenince kırmızı yanıp söner. Düşük stamina sesi yok. |
| Termik | Dikey silindir; içinde her yerde aynı güçte yükselinir, tepede söner. Yalnızca yükseklik verir, hıza dokunmaz; L2 ile yerinde yükselinir, daire çizmek gerekmez. Checkpoint değildir. |
| Termik sınıfları | Hepsi 180 m yüksek. Her ana adada 1 büyük (çap 60 m), her keşif adasında 1 orta (45 m), her büyük kayalıkta 1 küçük (30 m); açık denizde yok. |
| Termik görünüşü | Zelda tarzı, yukarı süzülen ince beyaz rüzgâr çizgileri. Safa sınırların daha net olmasını istiyor; nasıl olacağı DURUM'da. |

## Kontroller ve kamera

| Konu | Karar |
| --- | --- |
| Gamepad | Sol çubuk: yürüme, havada burun ve dönüş. Sağ çubuk: kamera; R3 havada kamerayı arkaya alır. A: zıplama, havada kalkış, kanat vuruşu, düşerken kanat açma. R2: koşma, itme. L2: fren. L1/R1: Air Roll. X: etkileşim (yalnızca yerde). Tetikler dijital. |
| Klavye ve fare | W/S burun, A/D dönüş, Q/E Air Roll, sol tık zıplama ve kanat, Sol Shift koşma ve itme, sağ tık fren, F etkileşim, fare kamera. |
| Kol türü | Xbox, PlayStation ve Nintendo kolu tanınır, tuş adları kola göre yazılır. Tuşların yeri aynıdır; Nintendo'nun ters onay düzeni kullanılmaz. |
| Tuş değiştirme | Klavye/fare ve gamepad ayrı değişir; seçilen tuş başka işlemdeyse ikisi yer değiştirir. "Reset to Default" var. Çubuklar, fareyle kamera, Esc ve Start sabit. Y eksenini ters çevirme ayarı var. |
| Kamera | Yerde ve havada serbest: bırakıldığı yerde kalır, kuşa kilitlenmez, asla ters dönmez. Frende biraz geri çekilip yukarıdan bakar (konma yeri görünsün). |
| Air Roll kamerası | Varsayılan leyleğin yatışının yarısı; ayarlarda 0°–45° kaydırıcı. |
| Hız hissi | Hızla FOV genişler; hızlıyken kanat ucu izleri, 35 m/s üstünde ekran kenarında hız çizgileri. R2'ye özel efekt ve ek kamera uzaklaşması yok. |

## Yerde hareket

| Konu | Karar |
| --- | --- |
| Yürüme ve zıplama | Yürüme, R2 ile koşma, A ile zıplama (erken bırakınca alçak). Ayak yere basarken kaymaz. |
| Yerde dönüş | Hız yüzün yönünü izler, yana kayma yok; koşarken yay çizilir. Koşarken ters yöne basınca BotW gibi kısa fren. Kamera çevrilince yön kısa gecikmeyle yetişir. |
| Duvar ve eğim | Duvara dik basınca durur, eğik basınca yavaş kayar. 50°'den dik yüzeye yürünmez, aşağı kayılır; kayarken zıplanabilir. |
| Merdiven | Bütün merdivenler tek standarda uyar (MODEL_STANDARDI bölüm 10a); leylek yumuşak çıkar, kamera küçük inişleri izlemez. |
| Kalkış | Zıpla, havadayken tekrar A. Bedavadır; havaya o anki hızla çıkılır, koşarak kalkış hızlıdır. Yere çok yakınken A kalkış değil yeniden zıplamadır. |
| Fizik ve animasyon | Hareketi fizik sürer, root motion kapalı. Air Roll ve stall için ayrı animasyon yok. |

## Başarısızlık ve kayıt

| Konu | Karar |
| --- | --- |
| Çarpma | Her yerde aynı: 16 m/s ve altında zemine değince konulur, üstünde komik kapaklanma → checkpoint. Duvar, kayalık ve direğe 16 m/s ve altında değmek yakmaz, leylek boyunca kayar; üstünde dik çarpma yanmadır, yatık temas sıyırır. 50–70° yamaca yavaşça yaslanan leylek konar ve aşağı kayar (O47). |
| Kapaklanma | En az bir takla, sonra fizikle (ragdoll) yığılma; kararma yere değdikten sonra. |
| Düşme | Kanatsız düşüşte ~10 m'ye kadar güvenli, yükseği kapaklanma; A ile kanat açmak kurtarır. |
| Karada sığ temas | 16 m/s üstünde zemine sığ açıyla değmek de yanmadır. |
| Su | Suya yaklaşınca sıyırma başlar: hız kaybı ve süre sınırı yok, leylek yüzeyde tutulmaz. Hız ne olursa olsun yalnızca model tamamen batınca yanılır. Kıyıdan suya yürünür; yüzme yok. Suda ekran altında damlacık ve hafif titreşim, sürtünme sesi. |
| Checkpoint | Uçarken 10 sn'de bir altındaki uygun yer; yerde 1 sn durunca da. Su, ağaç, dik yer ve hareketli eşya kaydedilmez. Dönüşte kısa kararma, stamina dolu, taşınan bebek geri gelir. Şimdilik görevlerde de aynı. |
| Kayıt yuvaları | Tek Play düğmesi 4 yuvayı açar; dolu yuva son checkpoint'ten sürer, boş yuva yeni oyun. Silme onay ister. Biten görev ve toplananlar kendiliğinden kaydedilir, yarım kalan görev baştan başlar. |
| Karaktere çarpma | Karakterler katıdır, Storky yanından kayar; hiçbir hızda yakmaz, üstüne konulmaz. Uçan kuşlar katı değildir. |
| Konma aralığı | İki konma noktası arası en fazla ~650 m (~50 sn uçuş). |

## Arayüz

| Konu | Karar |
| --- | --- |
| Duraklatma ekranı | Oyun durur, arkada görünür. Solda menü; ortada süren iş, emzik ve yan görev sayacı, açılan şapkalar; sağda iş listesi. Listeden seçilen iş takip edilir; süren iş buradan bırakılır (O49). |
| Açılış | Unity logosu kapalı, oyun ana menüyle açılır; sağ altta gamepad simgesi ve "Gamepad Recommended". |
| How to Play | Duraklatma menüsünde; solda konular, sağda kısa satırlar ve tuş simgeleri. Yeni sistem gelince konusu eklenir. |
| Harita | El çizimi 2D. Görünenler: Storky, bölge adları, termikler, aktif hedef, sıradaki ana görev, açık yan görevler, mini oyunlar. Emzikler gösterilmez (Edna'nın işaretledikleri dışında). Mini harita ve büyük haritanın yenilenmesi ayrı iştir (DURUM). |
| Test sürümü | Test build'inde haritadan ışınlanma ve F2 bilgisi açık; son sürümde ışınlanma kapanır. |

## Reddedilenler

Bunlar yeniden önerilmez.

- **Uçuş:** analog tetik · fren için stamina · Air Roll'da ek alçalma, düşük hızda Air Roll'u kapatmak · yer etkisinde net hız kazancı · süzülme menzili ipucu · hava akıntıları (parkurda da yok) · genel rüzgâr sistemi · V formasyonu / grup uçuşu · ayrı stall animasyonu · karada sığ temasın affedilmesi · konma yerine yakın otomatik yumuşak iniş.
- **Termik ve su:** termikte özel stamina dolumu · termikte daire çizme zorunluluğu · dalga sırtından yükselme · dalga tepesinden su sıyırma.
- **Dünya ve arayüz:** gün döngüsü · leylek yuvaları · bacaya konma hedefi · hızlı yolculuk · çevrimiçi liderlik tablosu (sunucu ve bakım gerektirir) · garaj ve bahçe kapısı.
- **Görev ve hikâye:** teslim sepeti · uçarken telsizle konuşma · seçmeli cevap · kargoyu ayakta taşımak · bebek bırakma animasyonu · Kuş Adası'na insanların gitmemesi için açıklama · karakter başına ayrı leylek türü · Görev 3'te yarış · Görev 10'da gizlenme sistemi, avcı yapay zekâsı ve Villamar'da avcı · ilk GDD'ye göre yazılan eski hikâye taslağı · kartpostallar · öten toplanabilir · mini oyun fikirleri: Arch Dash, Canyon Rally, Balloon Bonanza, Mill Run, Musical Perches, Last Second, Hot Diaper, Strike a Pose.
- **Çalışma düzeni:** terminal tabanlı çoklu ajan orkestrası, dalga sistemi, PR ve çoklu dal akışı · Antigravity Orchestrator · ajanların Gemini CLI çalıştırması (hesap riski) · fal ile konsept veya referans görsel · bütün modellerin önceden varlık listesine yazılması · önceki kurulumda üretilen kod, sahne ve modeller.
