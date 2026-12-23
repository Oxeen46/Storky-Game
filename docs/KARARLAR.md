# Storky · Kararlar

Kaynak sırası: 1) Safa'nın son talimatı 2) [docs/Storky_GDD.pdf](Storky_GDD.pdf) 3) bu dosya. GDD oyunun genel ve yüzeysel tanımıdır; ayrıntılı kararlar burada. Çelişki görülürse uygulamadan önce Safa'ya bildirilir. Henüz alınmamış kararlar [DURUM.md](DURUM.md) içinde "Alınacak kararlar" altındadır ve karar değildir.

Bu dosyadaki sayılar başlangıç değeridir; Play testine göre ayarlanır.

## Genel

| Konu | Karar | Not |
| --- | --- | --- |
| Platform | Windows PC; dağıtım Microsoft Store. | |
| Motor | Unity 6000.3.27f1, URP, Input System. | |
| Unity proje ayarı | Force Text serileştirme, Visible Meta Files. | |
| Görsel yön | Sıcak, stilize low poly. Ayrıntılı kurallar [MODEL_STANDARDI](MODEL_STANDARDI.md)'nda. | Palet ve low poly hissi için referans: ISLANDERS, Poly Skies, The Tree, Impossible Pizza Delivery; kopyalanmaz. |
| Renk paleti | Çevre tek palet dokusuyla boyanır: `Palet_Dunya`, 16 satır, her satır bir renk ailesi. Kare yerleri sabittir: bir karenin tonu değişebilir, boş kareye veya boş satıra yeni renk eklenebilir; var olan bir kare yer değiştirmez. | Satır düzeni [MODEL_STANDARDI](MODEL_STANDARDI.md) bölüm 7'de. Yer değişirse o kareyi kullanan bütün modeller yanlış renge döner. |
| Gölgeleme ve ışık | Çevre düz gölgeli (faset), karakterler yumuşak gölgeli. Kontur çizgisi yok. Işık hafif kademeli. | |
| Gün saati | Sabit ışık ayarları, saat akmaz. **Şafak** (Oturum 21) yalnızca M9'daki fabrikaya dönüş uçuşu ve final sayfaları içindir. **Gündüz:** öğleden sonra, sıcak, hafif altın ışık; serbest dolaşım, yan görevler, mini oyunlar ve gündüz görevleri. **Gece:** yalnızca bebek teslim edilen görevler; parlak mavi ay ışığı, koyu lacivert gök, ay ve yıldızlar; zifiri karanlık değil, her şey net görünür; pencereler, sokak lambaları ve fener parlar. | Gün döngüsü yok. Geçiş çizgi roman karesi veya kararma arkasında olur. Lambalar parlayan yüzeydir (`Dunya_Parlak` + parıltı), gerçek ışık kaynağı değil. |
| Gökyüzü | Sade gök rengi ve birkaç 3D low poly bulut. | |
| Ada renk kimliği | Kuş Adası sıcak turuncu-yeşil; İnsan Adası kiremit-krem-mavi. | |
| Karakter görünüşü | Biraz abartılı oranlar: büyük baş ve gaga, ince uzun bacaklar. Storky oyuna şapkasız başlar, M1'de şirket şapkasını alır (tek aksesuarı); finalde şapkaya altın tüy eklenir. Şapka ve tüy başa bağlanan ayrı küçük parçalardır. Kuş NPC'lerde tam kıyafet yok, basit aksesuar (atkı, gözlük, şapka); istisna Janice'in uzun kızıl saçı (Oturum 21). Yüzde yalnızca göz kırpma ve gaga açma. | |
| Karakter standardı | Karakter listesi, iskeletler, klipler ve üretim sırası [KARAKTERLER](KARAKTERLER.md)'dedir. | Safa, Oturum 32. |
| Oyunda olmayan hayvanlar | Keçi, kedi ve yengeç oyunda olmaz; model yapılmaz, yerlerine ek iş konmaz. Hikâyede geçtikleri yerler ayrıca ele alınır. | Safa, Oturum 32 ve 34. |
| Leylek modeli (Storky) | Beyaz gövde, siyah uç tüyler, kırmızı-turuncu gaga ve bacak; Storky genç olduğu için gagası biraz kısa ve yuvarlak uçlu. Gözler orta boy çizgi film: beyaz göz akı, koyu bebek, kırpan göz kapağı. ~4.000 üçgen, tek mesh, `Palet_Karakter` (bu modelle kurulur: tüy, siyah tüy, gaga-bacak, göz, kumaş-aksesuar, kundak satırları; diğer türlere boş satır). Şapka, altın tüy ve kundak ayrı küçük modellerdir, bağlantı noktalarına takılır. | Safa, Oturum 17. |
| Leylek modelinin yolu | Model, iskelet ve ağırlıklar `Kaynak/Blender/LeylekUret.py` betiğiyle ölçülerden üretilir (halka halka dörtgen yüzey, her eklemde halka). Meshy modeli yalnızca biçim kalıbıdır. Diğer adlı leylekler aynı betikten ölçü değiştirilerek üretilir. Konsept önden, yandan, arkadan, kanatlar açık; şapkalı ve şapkasız. | Safa, Oturum 17. Meshy'nin düzensiz üçgen mesh'i eklemlerde bükülmüyordu. |
| Ortak leylek gövdesi | Storky'nin mesh'i ve iskeleti bütün adlı leyleklerin temelidir. Ayrı leylek türü yok; karakterler aksesuar, tüy rengi ve ses tonuyla ayrılır. Pip (serçe) kendi iskeletini alır. | Safa ve yazar, Oturum 21: ayrı tür işi artırır, tanınırlığı azaltır. |
| Leylek iskeleti | 37 kemik (34'ü büker): kök, kalça, 2 omurga, 3 boyun, baş, üst ve alt gaga, 2 göz kapağı, kuyruk kökü ve sol/sağ yelpaze, her bacakta 4, her kanatta 6 (omuz, üst kol, ön kol, el, uç tüyler iç, uç tüyler dış). Ayrıca iki bağlantı noktası: baş üstü (şapka, altın tüy) ve gaga (kundak). Dinlenme pozu kanatlar açık. İç (ikincil) tüyler arka kenarı zikzak tek siyah şerittir, kanatla katlanır; uçtaki 7 parmak tüy iki kemik arasında paylaşılır (yelpaze açılır, kapanır). Katlı kanat pozu `LeylekUret.py`'de (`KATLI_KANAT`). | Safa, Oturum 17. Ayrı iç tüy blokları katlanınca dağılıyordu. |
| Leylek animasyonları | **A (oynanış):** `Bekleme`, `Yurume`, `Kosma`, `Zipla`, `HavadaDusme`, `YereInis`, `Kalkis`, `Konma`, `Suzulme`, `KanatVurus` (kuvvet animasyon olayıyla), `Itme` (R2: hızlı kısa çırpma döngüsü), `Fren`, `KanatAcma`, `Kapaklanma`, `Batma`; karışım pozları `BurunYukari`, `BurunAsagi`, `HizliSuzulme` (25–30 m/s'de kanatlar hafif geri). **B (hikâye):** `Konusma`, `Selam`, `Sevinc`, `TuyDuzeltme`, `GagaTakirdatma`. **C:** çizgi roman için 10 sabit poz (konuşma, işaret etme, şaşırma, gülme, omuz silkme, uçuş, uyuma, selam, donup kalma, sessizce kaçma) ve NPC'ler için `Calisma`. İskelet, ağırlık ve bütün klipler Blender'da Claude tarafından elle; Safa her klibi önizleme videosuyla seçim sayfasında onaylar. | Safa, Oturum 17. Bütün leylekler aynı klipleri paylaşır. |
| Kodla yapılan hareket | Air Roll ve dönüş yatışı, göz kırpma (rastgele aralık), konuşurken gaga açma (gibberish sesle), konuşmada başın karşıdakine dönmesi, art arda kanat vuruşlarının üst üste binmesi. Eğimli yüzeyde ayak oturtma (IK) sonra, Animation Rigging ile. | |
| Bebek taşıma | Yalnızca boyun, baş ve gagaya etki eden üst katman (Carry): gaga kapalı kundağı tutar, baş hafif yukarı; bütün klipler altında aynen çalışır, ayrı taşıma klibi yok. Kundak gaga bağlantı noktasına takılır. | Safa, Oturum 17. |
| Leylek dosyaları | Ham dosyalar `Others/Storky-Others/Varliklar/Storky/`. Kaynak `Kaynak/Blender/Storky.blend` (mesh, iskelet, bütün klipler). Unity'ye `Storky.fbx` (mesh ve iskelet) ve bütün leyleklerin paylaştığı `Leylek_Animasyonlar.fbx` (klipler). | |
| Grafik ayarları | Şimdilik tek ayar; menüde yalnızca VSync ve FPS sınırı. VSync varsayılan açık; kapatılınca oyuncu FPS sınırını seçer. Ayarın içeriği [MODEL_STANDARDI](MODEL_STANDARDI.md) bölüm 14'te. Yüksek / Orta / Düşük kademeleri optimizasyon bittikten sonra en son yeniden tasarlanır. | Safa, Oturum 33 (eski üç kademe kaldırıldı). Zamansal büyütücü (FSR 2/3, DLSS, STP) kullanılmaz. |
| Test donanımı | Yüksek: RTX 4060 Laptop. En düşük: RX 560 4 GB, 1080p Orta'da 60 FPS. | |
| Geniş ekran | 21:9 desteklenir; arayüz buna göre yerleşir. | |
| Oyun boyutu | Sabit üst sınır yok; çapına göre optimize. | |
| Hazır modeller | Önce CC0. CC-BY de kullanılabilir: Claude modeli inceler (kalite, standarda uygunluk, ne için kullanılacağı), kararını verir ve kullanmadan önce Safa'ya sorar. Kullanılan her hazır model [CREDITS](../CREDITS.md)'e yazılır; CC-BY'de yapanın adı oyundaki emeği geçenler ekranında da yer alır. | CC-BY-SA, CC-BY-ND ve CC-BY-NC kullanılmaz. |
| Meshy | Pro: 830 kredi: 680 aylık (her ayın 12'sinde yenilenir) + 150 kalıcı; gerekirse ek kredi alınabilir. Aylık kredi yenilenmeden önce kullanılır. | Meshy'nin web'deki Agent kredisi ajanlarca kullanılamaz. |
| Others klasörü | `Documents/Others/Storky-Others`: referanslar, konseptler ve ham çıktılar repo dışında, düzenli klasör ve adlarla tutulur. Her varlığın bütün ham dosyaları tek klasörde: `Varliklar/<VarlikAdi>/`. Görsel istek dosyaları `Istekler/`. Referansları Claude toplar, Safa seçer. | Düzen `Others/Storky-Others/OKUBENI.md`'de. |
| Ölçek | 1 Unity birimi = 1 m. Leylek boyu ~1,1 m, kanat açıklığı ~2,0 m (gerçek beyaz leylekle uyumlu). Ağaçlar türe göre: küçük 4–6 m (zeytin, meyve, çalımsı), orta 7–10 m (meşe, fıstık çamı), büyük 11–14 m (çınar, selvi, kavak); gerçeğinden biraz küçük. İnsan evi Amerikan tarzı bahçeli ev boyunda: taban ~14 × 11 m, iki kat, mahya ~8 m (Kuş Adası evleri bunun ~0,63 katı). | Leylek dünyada kaybolmasın, ağaçlar konma noktası olarak okunsun. |
| Model teslimi | Her model tek parça teslim edilir; uzakta sadeleşmeyi Unity'nin Mesh LOD'u otomatik yapar. `.blend` dosyasında yalnızca model ve çarpışma mesh'i bulunur. | Otomatik sonuç kötüyse yalnızca o model için elle sade hâl yapılır. |
| Oyun dili | Ana dil İngilizce: menüler, arayüz, diyalog yazıları, karakter ve yer adları. Türkçe sonradan ikinci dil olarak eklenebilir. | Oyundaki bütün metinler baştan bir metin tablosunda tutulur, koda gömülmez. Dosya, klasör ve kod adları Türkçe kalır; oyuncu görmez. |
| Ton ve yaş kitlesi | Yetişkinlere hitap eden sarkastik, absürt iş yeri komedisi. Küfür ve kara mizah kullanılabilir. Grafik şiddet ve yaralanma gösterilmez; avcı tehlikesi (M9) ve Timmy'nin bayılması (M5) karikatürize ve çizgi roman paneliyle verilir. | Safa, Oturum 21 (hikâye revizyonu). Mizah: vardiya, fazla mesai, kira, prim, terfi, şirket bürokrasisi, insanlardan gizli fabrika. |
| Anlatım | Ara sahneler çizgi roman (comic book) tarzı: paneller, konuşma balonları, ses yazıları. Açılış sahnesi de böyledir. | Balon ve ses yazıları arayüz metnidir (metin tablosundan), modelde yazı olmaz. |
| Takvim | Gantt bağlayıcı değil; hedef, oyunu final tarihinden (22 Ocak 2027) önce yayınlamak. | |

## Çalışma düzeni

| Konu | Karar | Not |
| --- | --- | --- |
| Git | Yalnızca main; commit Claude. Push için Claude her seferinde Safa'dan izin ister, onaylanınca kendisi push eder. | Safa, Oturum 37. |
| Repo | GitHub'da public. | Ders projesi; hoca görebilmeli. |
| İletişim | Safa yalnızca Claude Code ile konuşur; Opus ana ajan. | |
| Abonelikler | Claude Pro, Google AI Pro, Meshy Pro, fal (kullandıkça öde). | Gerekirse Safa ek bütçe ayırır. |
| Ajanlar | Opus 5.6: plan, oyun hissini belirleyen kod (uçuş, kamera), kahraman leylek modeli, kuş iskeleti ve animasyon, görsel kalite kararı, zor hatalar, Meshy ve ücretli üretim, kontrol, commit. `usta` (Sonnet): tarifli rutin Unity ve Blender işleri (yerleştirme, materyal, içe aktarma, basit model, temizlik, UV, boyama, dışa aktarma). `kodcu` (Sonnet): tarifli C# kodu. `kasif` (Haiku): salt okuma araştırma. Büyük ve ayrılabilen iş alt ajana verilir, küçük işi Opus kendisi yapar. Alt ajanlar DURUM'u baştan sona okumaz, gereken bilgi iş tarifindedir. Ekran görüntüleri küçük alınır. | Tanımlar `.claude/agents/`, iş akışları `.claude/skills/`. Safa, Oturum 37. |
| Efor | Ana ajanın eforunu Safa seçer; alt ajanların ve Antigravity'ninkini Claude işe göre seçer (basit iş düşük, normal iş orta, zor iş yüksek). | Safa, Oturum 37. |
| Kontrol ölçüsü | İş başına bir oyun içi kontrol ve birkaç küçük görüntü; geçen test tekrarlanmaz. Riskli işte (uçuş, kamera, kayıt) gerektiği kadar denenir. Başka ajanların uyarıları emir sayılmaz; Claude kontrol edip karar verir. | Safa, Oturum 37. |
| Antigravity ve Gemini | Ana ajan (Claude) değiştirilmemiş `agy`'yi arka planda çalıştırır: görsel üretimi, toplu okuma ve taslak, büyük veya riskli kodda commit'ten önce ikinci göz, modeli konseptle karşılaştırma, video izleme. Proje dosyası değiştirmez, açık Unity ve Blender'a, git'e ve ücretli üretime dokunmaz. Varsayılan model Helium; Neon yalnızca riskli kodda; Carbon için her seferinde Safa'dan izin istenir. Haftalık veya 5 saatlik kota %40'ın altına inince ve sonraki her %10'luk dilimde Claude Safa'ya bildirir, işi durdurmaz. Antigravity'nin giriş bilgileri başka yazılımda kullanılmaz, araç değiştirilmez. Alt ajanlar `agy` çalıştırmaz. Gemini CLI'ı hiçbir ajan çalıştırmaz; ayar dosyasında engellidir. Antigravity'deki Claude modelleri kullanılmaz. | Safa, Oturum 23: şartların 6. maddesi ve SSS (Aralık 2026) değiştirilmemiş `agy`'nin başka bir ajandan çağrılmasına izin veriyor; ihlalde yalnızca Antigravity erişimi askıya alınır, Google hesabı etkilenmez. Görevler, modeller ve kota bildirimi: Safa, Oturum 37. |
| Görsel üretimi | Konsept, referans, ikon ve harita görsellerini Claude `agy` ile üretir. Konseptte her model için bir görsel üretir, beğenmezse yenisini üretir; Safa seçip onaylayınca modele geçilir. Kota dolarsa Claude Meshy'de `nano-banana` modeliyle üretir (görsel başına 3 kredi); istek dosyası `Others/Storky-Others/Istekler/`. | Safa, Oturum 23; kota yedeği Oturum 24'te Gemini'de elle üretimden Meshy'ye geçti. Seçim Oturum 37'de Safa'ya geçti. Akış `gorsel-istek` tarifinde. |
| Seçim | Safa görsel, model önizlemesi ve animasyon videosu seçimlerini seçim sayfasında yapar; seçim klasöre kaydedilir, Claude oradan okur. | |
| Ses üretimi | Ses efektleri, ortam, arayüz, gibberish konuşma ve kısa müzik parçaları fal ile; uzun müzik parçalarını Safa Gemini uygulamasıyla yapar. Ses için fal harcama tavanı 7,5 $. | Safa, Oturum 34; fal kredisi bitti, üretim Safa kredi yükleyince (Oturum 37); liste ve prompt'lar `Others/Storky-Others/Ses/`. |
| Model üretimi | Sıra: standarda uyan hazır CC0 model → basit parça Blender'da elle → karmaşık ve organik model Meshy'den. Safa model işinde model standardını hatırlatır. | Akış `model-hatti` tarifinde. |
| Kuş animasyonu | Kuş ve hayvan iskeleti ve animasyonları Blender'da elle; dönerken yatma gibi katmanlar Unity'de kodla. İnsanların iskeleti ve animasyonları Meshy'den. | Meshy yalnızca insansı modeli iskeletlendirir. |
| Harcama | Meshy: bakiye 200 krediye inene kadar Safa'ya sorulmadan harcanır; bakiyeyi 200'ün altına düşürecek işlem önce sorulur. fal: kredi yüklendiğinde tek iş 0,30 $'a, günde 2 $'a kadar sormadan; üstü ve video her zaman sorulur. | Meshy: Safa, Oturum 37. |
| Claude limiti | Limit dolunca kod başka araca kaydırılmaz; Safa test eder, limit yenilenince devam edilir. | Sık takılırsa Claude Max 5x düşünülür. |
| İsimlendirme | Dosya, klasör ve kod adları Türkçe, Türkçe karakter yok. | |
| Performans ölçümü | Kararlar yalnızca Windows derlemesindeki ölçümle verilir; Play modu (editör) ölçümü kullanılmaz ve kaydedilmez. Derleme exe yanındaki `Olcumler/`'e kayıt yazar, Unity'de "Storky/Olcum haritasi" ile okunur. | Safa, Oturum 33. |
| Model standardı | MODEL_STANDARDI'nı Claude dünyanın gerçek durumuna göre yazar ve günceller. | Safa, Oturum 33. |

## Oyun ve görevler

| Konu | Karar | Not |
| --- | --- | --- |
| Taşınan yük | Leylek yalnızca bebek taşır (kundakta), gagasında. | Her zaman bebek taşımaz; gagası çoğu zaman boştur. |
| Bebek | Kundakta, bohça gibi; yüzü hiç görünmez. | |
| Storky | Yeni kurye; iki yıl işsiz kalmış, geçim derdinde. Çömez, alıngan, sarkastik. Tek istediği kuryelikten kurtulup terfi almak; finalde Simoné'nin halefi seçilir. | Safa, Oturum 21. |
| Rakipler | Şirket içinde terfi rakibi yok. Dışarıdan rakip firma **Baby Basket**, StorkWorks'ün bölgesine girer (M4); ayrı harita veya fabrika yok. | Safa, Oturum 21. "Bebeksepeti" yalnızca Türkçe referans metinde; oyunda Baby Basket. |
| Masal gerçek | Çocuklara söylenen "seni leylekler getirdi" sözü gerçektir. Bebek fabrikasında leylekler çalışır. İnsanlar, yetişkinler dahil, bunu bilmez; gizli bilgidir. Açılış sahnesi bunu anlatır. | |
| Gece görevi akışı | Görev başlangıç noktasında başlatılır → "That night…" karesi, hemen gece → fabrikadan kundak → teslimat → fabrikaya dönüp rapor noktasına konma → siyah ekran → Storky sabah evinde horoz sesiyle uyanır, yine gündüz. | Final görevi (M9): teslimattan sonra şafak ışığında, tehlikesiz ve dramatik müzikli fabrikaya dönüş uçuşu; fabrikada final sahnesi (Oturum 21). |
| Teslimat | Bebek hedef evin kapı önündeki teslim noktasına (konma halkası) bırakılır; sepet yok. Aktif hedef haritada işaretlidir; ekranda hedefin üstünde mesafesiyle küçük bir işaret görünür. Adres fişi (bölge adı ve semboller) duraklatma ekranında bilgi olarak durur. | Konunca kısa kararma, kundak kapı önünde, "DELIVERED!" damgası, yumuşak ses. Bebekler fabrikadan alınır. |
| Konma işareti | Teslim noktası ve diğer konma hedefleri düz model değil, Unity efektidir: uzaktan görünen yumuşak ışık sütunu, yerde yavaşça büyüyüp küçülen büyük parlak halka, içinden yükselen birkaç tüy ve ışık parçası. Yaklaşınca sütun solar, konunca halka bir kez parlayıp kapanır. | Safa, Oturum 25. |
| The Daisy | Villamar limanında bağlı, balıkçı teknesi kılığında StorkWorks teknesi; yalnızca çok yoğun gecelerde kundak deposu olur. Yalnızca M7'nin ilk aşamasında kullanılır. | Oturum 21 (önceden M6). |
| Görev başlatma | Ana görev: haritada işaretli başlangıç noktasında etkileşimle hemen başlar. Yan görev: veren karakterin başında ~50 m'den görünen simge; görülen karakter haritaya eklenir. Teslimat panosu: Cargo Yard'da, ana görevlerden ayrı, tekrar oynanabilir. | Yan görevler Featherby'de M2'den, Villamar ve keşif adalarında M3'ten sonra açılır. |
| Yerde konuşma | Etkileşim tuşu → karakter Storky'ye döner → kamera ikisini gösteren yakın açıya geçer → ekranın altında ad ve altyazı, gibberish ses → her basışta sonraki satır. Seçmeli cevap yok. | Konuşma balonu yalnızca çizgi roman sayfalarında. Uçarken telsizle konuşma yok. |
| Kontrollerin açılması | Bütün kontroller baştan açık; görevler mekanik açmaz. İpucu her hareketin ilk kullanımında bir kez görünür. | |
| Hikâye | Hikâye, karakterler ve görevler [HIKAYE](HIKAYE.md)'deki gibidir (onaylı sürüm, Oturum 21: 8 Aralık 2026 revizyonu ve kararları). | Oturum 9 sürümünün yerini aldı; çelişmeyen ayrıntıları belgede "Ayrıntı (Oturum 9)" olarak duruyor. |
| Avcı tehlikesi (M9) | Yalnızca denizde: avcı teknelerindeki projektörler göğü tarar; hüzmeler uzaktan görünen yarı saydam ışık konileridir (gerçek ışık yok; Unity efekti olarak yapılır, Oturum 25). Hüzmeye girince Storky fark edilir (parlama, alarm, kızaran ekran kenarı); ~1,5 sn'den fazla kalınca "BANG!", vurulur, mevcut kaza kuralıyla checkpoint. Featherby'de ve Villamar'da avcı yok; Villamar'da baskı yalnızca şafak süresi. Dönüşte avcılar çekilmiştir. | Safa ve yazar, Oturum 21. Gizlenme sistemi, avcı yapay zekâsı, kan ve yaralanma görüntüsü yok. |
| M4 (Chase) | Yarış değil takip: rakip belirlenmiş rotada uçar, Storky takip eder; rakip yere konunca yanına gidip etkileşilir, çizgi roman paneli; Storky rakibin kundağını alıp teslim eder, fabrikaya döner. Rakip çok uzaklaşırsa görev başarısız olur. | Oturum 21; başarısızlık Safa, Oturum 40. |
| M8 (Dr. Genius) | Matematik halkaları: soru ve cevaplar arayüz yazısı (metin tablosu); yan yana iki kapı, süre ve yanlış kapıya ceza korunur. | Oturum 21. |
| Timmy | Featherby'ye gizlice girmiş bir afacan; "Kuş Adası'nda insan yok" kuralının tek istisnası. Baygın ve kundakta taşınır; ağırlık, çırpınma, kontrol değişimi yok. Yalnızca çizgi romanda ve standart kundak olarak görünür. | Oturum 21. |
| Görev geçişi | Görev başında ve sonunda siyah ekran geçişi. | Bebek alma ve bırakma animasyonu yapılmaz. |
| Kendi ev | Storky'nin kendi evi var, Koru mahallesinde; oyun orada başlar. | İlk iş görevi Kargo avlusunda başlar. |
| Karakterler | [HIKAYE](HIKAYE.md)'deki gibi: Storky (beyaz leylek, kurye), Bossman Simoné (bölge müdürü; silindir şapka ve monokl), Janice (Feather Resources; uzun kızıl saç), Machine Operator Omar (Cradle Line operatörü; baret, kahverengi tüy), Timmy (insan çocuk, yalnızca M5), Pip (serçe), Baby Basket kuryesi, müfettiş, Mayor Rosa. StorkWorks'te yalnızca leylekler çalışır. | Safa, Oturum 21. Gale ve Quill hikâyeden çıktı (modelleri dekor, rakip kurye veya skor için kullanılabilir); Pemberton → Simoné, Doris → Janice, Hector → Omar. Janice dişi; dişi ve erkek aynı gövde. |
| Karakter modelleri | Storky hariç bütün canlılar (leylekler, kuşlar, insanlar, hayvanlar) sıfırdan yapılır; Oturum 23–24'te üretilen canlı modellerin hiçbiri oyuna girmez. Canlılar kendi kalite standardına göre yapılır. | Safa, Oturum 25. Liste ve standart taslağı [KARAKTERLER](KARAKTERLER.md)'de. |
| Dolaşan canlılar | Hikâye karakterlerinden ayrı olarak ortalıkta dolaşan leylekler, başka kuşlar ve insanlar olur. | Safa, Oturum 25. Sayı, tür, yer ve davranış henüz belirlenmedi (DURUM). |
| Mini oyunlar | 8 tane: Kuş Adası 2, İnsan Adası 2, her keşif adasında 1. Basit, tek fikirli ve bulunduğu yerin temasına bağlı. Gündüz oynanır. | Her birinde çevrimdışı liderlik tablosu (Pip, Omar, Janice, diğer uygun NPC'lerin hazır skorları + oyuncunun en iyisi); hedef en üstteki Pip'i geçmek. |
| Air Roll kullanımı | Yoğun kullanım parkurlarda. | Açık dünyada keskin dönüş için. |

## Dünya

| Konu | Karar | Not |
| --- | --- | --- |
| Ana adalar | ~1.500 × 1.200 m, organik kıyılı. Kuş Adası batıda, İnsan Adası doğuda; aralarında ~3,9 km deniz. | Dünya ~10 × 6 km. |
| Dünya planı | Adaların, adacıkların, keşif adalarının, kayalıkların ve bölgelerin yeri ile tepe yükseklikleri [Kaynak/Dunya/DunyaPlani.json](../Kaynak/Dunya/DunyaPlani.json)'daki onaylı plandır (Oturum 11). Featherby'nin batısı ~55 m uçurumlu yayla; Villamar'ın en yükseği Bell Tower Hill. Bölgeler adayı paylaşan alanlardır; plandaki ev parselleri temsilîdir. | Plan sayfası `Others/Storky-Others/Konseptler/DunyaPlani/`. Arazi bu veriden üretilir. |
| Konma adacıkları | Ana adalar arasında ~650 m arayla 5 adacık. | |
| Kayalıklar | Denizde 40 kayalık, haritaya homojen ama simetrik olmayan biçimde dağılır (komşular arası ~350–600 m); harita kenarlarına ve köşelerine yakın yerde yoktur. Üç boy: 6 büyük (üstünde termik, konulabilir), 11 orta (konulabilir, 8–12 m), 23 küçük (yalnızca konmak için, 4–7 m). | Safa, Oturum 22: eski 9 seyrek kayalığın yerine. |
| Mahalle düzeni | Adalar tıklım tıklım dolu olmaz. Evler sıkı mahallelerde toplanır; mahallelerin arasında adı olan park, çayır, tarla ve korular açık kalır. Villamar'ın North Avenue, East, South, Harbor ve Bell Tower Road caddelerinde ev yoktur. Bölgelerin yeri, kıyılar, tepeler, nehirler, limanlar ve fabrika aynı kalır. | Safa, Oturum 26: onaylı taslak `Others/Storky-Others/YerlesimTaslagi/2026-12-13_Yerlesim_Yeni.png`. Plan dosyalarına henüz işlenmedi; eski yerleşimle çelişirse bu geçerlidir. |
| Yerleşim planı ekleri | Karakter evleri: Simoné'nin villası (Cliffside burnu), Omar'ın evi, Janice'in evi (Old Featherby), Timmy'nin evi (Villamar, South Villas), Hammock House (Villamar, M3'teki hamaktaki baba). Featherby limanında beş tekne ve şamandıralı yan görev. M9 avcı tekneleri konma adacıkları arasında. M8 parkuru adaya çizilmez; ayrı sahnede düşünülüyor. | Safa, Oturum 22. |
| Açık alanlar | Nehir, park, meydan ve ana caddeler binasız. | Uçuş koridoru ve yön bulma çizgisi. |
| Bölge içi plan | Her parçanın orada durmasının bir sebebi vardır; rastgele serpme yok. Her bölge önce yukarıdan çizilmiş planla (her ev, bahçe, ağaç, bank, lamba ve sebebi) Safa'ya sunulur; onaydan sonra Unity'de dizilir, ajan oyunda kontrol eder, sonra Safa test eder. South Villas'ta onaylanan kurallar bütün dünyanın kuralıdır; her bölge kendi türüne uyarlanır. | Safa, Oturum 28. Örnek plan `Others/Storky-Others/BolgePlani/SouthVillas_Plan.html`, kurallar `Kaynak/Dunya/VillaPlani.mjs`. |
| Villa sokağı | Garaj yok. Ön bahçe açık çim, çitsiz; kapıdan kaldırıma yürüme yolu; direkli küçük posta kutusu yürüme yolunun yanında, yol kenarında (kırmızı silindir kutu yalnızca meydanda); kapının iki yanında çalı, geniş evde köşelerde çiçek; ön bahçe derinse bir süs ağacı (teslimat evlerinde yok, kapı görünsün). Arka bahçe yan ve arka sınırda ahşap çitli: iki adada Villamar'ın ahşap çiti (Featherby'de kuş ölçeğinde), kesintisiz, parçalar üst üste binmez; çit kapısı yok; arka köşelerde meyve ağacı; bazı evlerde havuz, kulübe ya da lavanta (evler birbirinin kopyası olmaz). Sokak: bordür ile kaldırım arasındaki çim şeritte her iki parselde bir sokak ağacı (sokak başına tek tür), lambalar ~30 m arayla iki yanda sırayla; kavşakta, kapı önünde ve yürüme yolunda yok. 6 m ve daha geniş asfaltta kesik orta çizgi. | Safa, Oturum 28: South Villas'ta onaylandı; çit, kapı ve posta kutusu Oturum 35'te değişti (kuş çiti ve bahçe kapıları kalktı). Bütün villa mahallelerine uygulanır; Kuş Adası mahallelerine kendi ölçeğiyle uyarlanır. |
| Yol çizgisi | Yollarda şerit ve orta çizgi yok. | Safa, Oturum 37. |
| Arka bahçe havuzu | Yok; dünyadakiler kaldırılır, yeni model yapılmaz. | Safa, Oturum 37. |
| Dış camlar | Cam gibi görünür, yansıma yok; iç mekân camları bunun dışında. | Safa, Oturum 37. |
| Sokak eşyası | Bank yalnızca parkta, meydanda ve dükkân önünde; sokağa tek başına bank konmaz. Oyuncak top ve oyun aletleri yalnızca parkta ve çocuklu karakterlerin bahçesinde (Timmy). Kumsalda ve kıyının alçak yerinde ağaç yok. | Safa, Oturum 28. |
| Parklar | Park olduğu ilk bakışta belli olur: kesintisiz yüksek demir çit; girişlerde kapısız, hafif kavisli kemer, üstünde parkın adı. İçi dolu: patikalar, çiçek tarhları, ağaç sıraları, banklar, piknik masaları ya da çardak, çeşme; oyun alanı kum zeminli, çevresinde bank ve çöp kutusu. Ortada leyleğin konabileceği açık çim kalır. Bütün parklar bu kurala göre yeniden planlanır. | Safa, Oturum 28: Seabreeze Park'ın ilk hâli seyrek bulundu. Sınır ve giriş Oturum 35'te. |
| Bahçe, zeytinlik ve tarla sınırı | Meyve bahçesi, zeytinlik ve hobi bahçesinde ağaç sıraları kalır; çevresi parklarla aynı yüksek demir çit, girişte kapısız kemer, üstünde alanın adı. Her park, bahçe ve zeytinliğin adı vardır. Tarlalar ahşap çitle çevrilir. Çitle çevrili bütün tarla ve bahçelerde çit tam kapalıdır; her kenarın ortasında 2 çitlik boşluk kalır (kapı yok). Çit ve ekin kuma gelmez. Çit renklerini ajan seçer. | Safa, Oturum 35 ve 38. |
| Old Town sokakları | Dükkânlı sokaklar taş döşeme yaya sokağıdır; kafe masaları doğal dağılır. | Safa, Oturum 35. |
| Prop sayısı | Minimal ve mantıklı: her eşya bir sebeple durur, elde model var diye konmaz. Liste `Others/Storky-Others/HataNotlari/DuzeltmePlani.html` "Prop listesi". | Safa, Oturum 35. |
| Çarpışma | Önce eşyanın boyutu, sonra kullanımı belirler (leylek çarpar mı, üstüne konar mı). En uzun kenarı 70 cm ve altı eşya çarpışmasızdır; mantığa uymayan modelde istisnayı ajan seçer. Evlerin küçük çıkıntıları katı değildir. Sınıflar MODEL_STANDARDI bölüm 10. Safa bütün modellere tek tek bakmaz; çarpışma vitrini yalnızca sorunluları ve örnekleri gösterir. | Safa, Oturum 36. |
| Görev eşyaları ve toplanabilirler | Şimdilik dünyada yok (kartpostallar dahil); önce dünyanın sabit düzeni biter, görevler yapılırken geri gelir. | Safa, Oturum 35. |
| Dünya düzeltme sırası | Önce iki ana ada son hâline getirilir; keşif adaları sonra. | Safa, Oturum 35. |
| Ev numaraları | Her evin numarası vardır: bölge adının baş harfleri, tire, ev numarası (South Villas'ta `SV-12`, Old Town'da `OT-5`; tek kelimelik bölgede tek harf, Riverside'da `R-30`). Numaralar bölge içinde sırayla verilir. Rakam ve harf "modelde yazı yok" kuralının istisnasıdır. | Safa, Oturum 28. Numaranın evde nerede görüneceği DURUM "Alınacak kararlar"da. |
| Üretim | Modüler kit ve GPU instancing. | İnsan Adası için 12–15 ev tipi + simge yapılar. |
| Kuşlar | Müstakil, bahçeli evlerde yaşar; yuva yok. Kuş Adası'nda ~490 ev (Safa, Oturum 26; önce ~480). Kuş Adası'nda insan yok (tek istisna M5'te Timmy). | Kuşlar ve insanlar gibberish konuşur ve birbirini anlar. |
| Kuş Adası bölgeleri | Fabrika kompleksi (görev merkezi), Kargo avlusu (ilk iş görevi), Kalkış kulesi, Kuş Meydanı · Meclis, Koru mahallesi, Uçurum evleri, Güney bahçeleri, Liman, Deniz feneri, Sazlık. | |
| İnsan Adası | ~375 ev (Safa, Oturum 26; önce ~420 bina). Görünüş Ege-Akdeniz: basık, 1–2 katlı, kiremit çatı, taş ve sıva; giriş zemindeki kapıdan. Düzen Amerikan banliyösü gibi: müstakil evler yol boyunca yan yana (araları ~9 m), önde çim, arkada çitli bahçe. Yalnızca küçük eski merkez (Old Town) sık ve dar sokaklı. | |
| Konma | Su dışındaki her sabit yüzeye konulabilir; hareketli objeler hariç. | Ayrı "Konulabilir" katmanı yok. |
| Kuş Adası ölçeği | Kuş evleri insan evlerinin ~0,63 katı: insan evinin insana oranı, leylek boyuna (~1,1 m) uygulanır. Bütün kuşlar bu tek ölçekteki evlerde yaşar. Sokaklar, meydanlar ve diğer yapılar da bu ölçekte; Kuş Adası kasabası sıkı ve küçük ölçeklidir. | |
| Kuş Adası evleri | 8–10 ev tipi; kuşa özgü mimari (yuvarlak hatlar, saz çatı, kuş evi ve yuva esintisi). | |
| İlham | Ege ve Akdeniz kıyı kasabası; çam, zeytin, selvi. | |
| Fabrika | Masalsı: borular, bacalar, renkli bantlar. | |
| Baca dumanı | Yalnızca evden büyük yapıların bacası tüter; evlerin bacası tütmez. | Safa, Oturum 38. |
| Keşif adaları | 4 ada, her biri ~200–600 m: Rookstone Fort (kale harabesi, ~380 × 320 m), Twisty Canyon (kanyon, ~600 × 480 m), Sunny Lagoon (lagün ve kumsal, ~520 × 400 m), Windmill Knoll (yel değirmenli tepe, ~480 × 400 m). Her birinde simge, küçük termik, bir mini oyun, bir yan görev ve 3 kartpostal. | Oturum 13'te 2 katına çıkarıldı: eski boyda adanın üstü 10–20 saniyede geçiliyordu ve mini oyunlara (özellikle Canyon Rally) yer kalmıyordu. Yükseklikler aynı kaldı. |
| Araçlar | Limanda tekneler var; araba yok. | |
| Hareketli süsler ve efektler | Eşyalarda iskelet yok; ayrı parça kodla döner, bez ve bitki shader ile dalgalanır, buhar, ateş ve su efekttir. Hangi modelde ne olacağı [KARAKTERLER](KARAKTERLER.md) bölüm 3'te: hem "gerekli" hem "güzel olur" listesi yapılacak. | Safa, Oturum 25 (önceki "az sayıda yel değirmeni, bayrak, çamaşır ipi" satırının yerine). |
| İç mekânlar | Açık dünyadaki modellerin içi yok. Girilebilen yerde etkileşim → siyah ekran → ayrı iç mekân sahnesi; kapı ve pencereler açılmaz. Oynanabilir iki sahne: Storky'nin evi (içi dış modelden 1,2 kat büyük) ve fabrika içi (Cradle Line salonu binanın yarısı kadar, ~44 × 26 m, arkada girilmeyen kapalı kapı; Simoné'nin ofisi aynı sahnede, asma katta, kapısız açık geçitli). Villamar çocuk odası yalnızca çizgi roman paneli seti; oyunda girilmez. İsteğe bağlı oda, köşe ve etkileşim yok. | Safa, Oturum 23: binalar kapalı kutudur; içine girilmez, içi hiçbir açıdan görünmez. Oturum 30: ayrıntılar ve iş adımları `Others/Storky-Others/IcMekanPlani.md`; konseptler `Konseptler/IcMekan/*_SECILDI.png`. |
| İç mekân modelleri | Ev eşyaları leylek boyuna göre: gardırop Gardirop01'in 0,9'u, masa üstündekilerle 1,3 ölçek (yüzey 0,78 m), sandalye Sandalye01 aynen, komodin 1,35 ölçek ve yatağın yanında, yuva yatak ~2,4 m (örgülü kenar, iki yastık, kareli yorgan). Simoné'nin ofisi kapalı, kalın duvarlı ve camlıdır, tek açıklığı geçit; girince patronun masası ve koltuğu karşıdadır. Fabrikada makinelerden duvara kablolar, sağ ön köşede bol koli; koliler hafifletilmez, sahne ~58 bin yüzle 50 bin bütçeyi aşabilir. Çocuk odası iki sahnenin setidir: açılışta kızın (sıcak yamalı yorgan, ayıcık), M5 sonunda Timmy'nin (mavi-yeşil yorgan, oyuncak tekne). Unity'ye aktarma bütün iç mekân modelleri bittikten sonra ve Safa isteyince yapılır. | Safa, Oturum 31. Modeller `Modeller/Begendim`, yerleşimler `Others/Storky-Others/IcMekan/`, betikler `Kaynak/Blender/IcMekan*.py`. |
| Arazi görünüşü | Arazi palet rengiyle boyanır; üstüne türüne göre sade, çizgi film tarzı zemin dokusu çarpılır (çim, toprak, kum, kaya, asfalt, taş döşeme; uzakta palet rengine döner). Kameranın yakınında çimenli yerlerde 3D çim öbekleri ve çiçek lekeleri çizilir; leyleğin çevresinde yana yatar. Ana adalarda çayır, koru ve zeytinlikte belirgin tepeler, mahallede hafif eğim; yol ve meydan düz, yollar yana yatmaz. Keşif adalarında hafif dalga, adacıklarda ve kayalıklarda yalnızca doku. Plandaki kıyı, tepe yükseklikleri ve bölgeler aynı kalır; ev tabanları dizerken düzleştirilir. Bütün yollarda çarpışma var. Yüksek ayarda gölge 4096. | Safa, Oturum 28: üç alanlı denemede C seçildi; eski "Arazi boyası (dokusuz)" kararının yerine. Doku betiği `Kaynak/Dunya/ZeminDoku.py`. |
| Simge yapı ölçüsü | Simge ve büyük yapılar dünya planındaki tabanlarını dolduracak ölçüde yapılır (örnek: Town Hall 30 × 20 m, Roost Hall 22 × 14 m, Great Windmill 11 × 11 m). Plandan küçük gelen modeller büyütülür; makineler (buhar kazanı, beşik makinesi) işlevine göre büyütülür. | Safa, Oturum 23: Meshy modelleri plandan 1,5–2,5 kat küçük çıktı. |
| Meyve ve sebze | Her meyve ve sebzenin bir ortak modeli vardır (18 parçalık set); yeni yapılan tezgâh, araba ve meyve ağaçlarında bu set kullanılır. Safa'nın seçtiği eski kasa, sepet ve yığınlar kendi meyveleriyle aynen kalır. | Safa, Oturum 25; eski "hepsinde aynı ortak model" kuralının yerine. |
| Meydan çeşmesi | Su akar: su ayrı parçadır, Unity'de akan (kayan) su materyali ve küçük sıçrama efekti; iskelet yok. | Safa, Oturum 23. |
| İç mekânda | Yürüme, zıplama, konuşma ve etkileşim; uçma yok. Evde koşma kapalı, fabrikada açık. Kişiselleştirme yok; hikâyeye göre değişen birkaç nesne. Etkileşimler yalnızca zorunlular: evde çıkış kapısı ve M1 mektubu (pano ve gramofon yok; Corkboard duraklatma menüsünde); fabrikada çıkış kapısı ve Omar, Janice, Simoné konuşmaları. Omar, Janice ve Simoné yürümez; görev anlarında siyah ekranda yer değiştirir. İç mekândayken kaydedilen oyun, dışarıda o binanın kapısının önünde başlar. | Safa, Oturum 30. Gece görevinden sonra sabah ev içinde uyanılıp uyanılmayacağı sonra kararlaştırılacak. |
| Etkileşim noktası | Etkileşime geçilebilen her şeyin (kapı; ileride mektup ve karakter) üstünde küçük bir nokta görünür (ev 12,5 m, fabrika 22,5 m; arada engel varsa görünmez). Alana girince tuş ekranın altında yazar ("F Enter" / "F Exit"). Çıkış kapılarında da aynıdır. | Safa, Oturum 33 (Oturum 32'deki uzaktan tuş simgesinin yerine). |
| Pencereden dışarısı | Pencereler kapalı cam; arkasına binanın gerçek konumundan alınmış 360° görüntü konur; fabrikanın çatı camı da öyle. Fabrikadaki ofisin salona bakan camı saydamdır. | Safa, Oturum 30 ve 34; perde yok. |
| Dalgalar | Yalnızca deniz üstünde uçarken, rastgele aralıklarla önde engel olarak belirir; bunun dışında dalga yok. Dalgaya çarpmak yanmadır. | Dalga tepesinden su sıyırma yok. |

## Uçuş

| Konu | Karar | Not |
| --- | --- | --- |
| Dalış | Yok; ayrı tuş veya hareket değil. Burnu aşağı vermek yüksekliği hıza, kaldırmak hızı yüksekliğe çevirir. | Uçuş hareketleri: kanat çırpma, süzülme, fren, Air Roll. |
| Süzülme | Varsayılan durum; Air Roll sırasında da sürer. | |
| Burun açısı | Çubuk bırakılınca burun yavaşça düz süzülmeye döner. Fren basılı değilken: ~10 m/s altında çubuk bırakılınca burun hafifçe iner (3 m/s'de ~−15°), leylek kendiliğinden ~10 m/s'ye toparlanır. ~3 m/s altında (stall) çubuk burnu kaldıramaz, burun hızla düşer; burun yukarıdayken leylek tutunamayıp belirgin alçalır. Düşük hızda asılı kalınmaz (Safa, Oturum 16). Yana itilen çubuktaki küçük aşağı-yukarı burnu oynatmaz. | İleri hız kazandıran tuşlar R2 ve (az) A. |
| Enerji modeli | Toplam enerji = hız + yükseklik; hiçbir hareket bedava hız eklemez. Düz süzülmede hız çok yavaş azalır (sürüklenme), yüksek hızda daha belirgin; hız kaybı (sürüklenme ve dönüş) Oturum 16'da yarıya indi. Enerji yalnızca termik ve stamina (A, R2) ile kazanılır. | Test: dalıp çıkan leylek düz süzülenden verimli olamaz. |
| Alçalma eğrisi | Eğrinin biçimi korunur: en verimli hız 12–14 m/s, yavaşta ve hızlıda alçalma artar; ~10 m/s altında belirgin artar (dururken ~4,5 m/sn). Değerler denemeyle ayarlanır. | Güncel ayar DURUM'da. |
| Kanat çırpma (A) | Tek vuruş (~0,55 sn), vuruş bitmeden yenisi yok. Yalnızca yükseklik verir, hıza dokunmaz; her hızda ve her yükseklikte aynı yüksekliği verir (Safa, Oturum 22). Yükseliş yumuşaktır: kısa sürede en hızlıya çıkar, sonra yavaşça söner; art arda vuruşlar üst üste biner. Tam vuruş maliyeti yoksa çırpılmaz. Vuruş boyunca ve bittikten sonra ~0,5 sn doğal alçalma yoktur, sonra yumuşakça geri gelir; kalkışın bitişi de böyle sayılır (Safa, Oturum 16). | Kuvvet animasyonla senkron. Roller ayrı (Safa, Oturum 15): kanat = yükseklik, R2 = hız; aynı staminayla kanat, R2 ile hızlanıp burnu kaldırmaktan belirgin daha çok yükseltir. |
| İleri itme (R2) | Havada R2 basılı tutuldukça her hızda iter. ~18 m/s'ye kadar tam güç; üstünde gücü azalır, stamina maliyeti artar. En yüksek hıza R2 ile çıkılabilir ama pahalıdır. | L2 ve R2 birlikte basılırsa fren kazanır. |
| Hız tavanı | En yüksek hız ~30 m/s (R2 veya dalış). | |
| Tetikler | L2 ve R2 dijital. | |
| Fren (L2) | Basılıyken kademeli, ~3 m/s², sıfıra kadar; alçalma o anki doğal alçalmayla başlar, ~2 sn'de yumuşakça en fazla ~5 m/sn'ye çıkar; yere ~2 m kala alçalma en çok ~2 m/sn olur (1 m yukarıdan yumuşakça azalır); basılıyken A, R2 ve Air Roll kilitli. Frende sol çubuk burnu oynatmaz: sağ/sol hızdan bağımsız rahat döndürür (~90°/sn); ileri itince ileri süzülür (~6 m/s), geri çekince geri gider (~6 m/s), bu hıza ~1 sn'de varılır; bırakınca yumuşakça durur. Gövde dik, bacaklar aşağı, kuyruk yelpaze. Hız sıfıra inince paraşüt pozu ve hafif tutunma çırpması; termikte L2 ile yükselirken de bu poz (Oturum 17). | Stamina harcamaz. Konmayı kolaylaştırmak için (Safa, Oturum 15); konma yerine yakın otomatik yumuşak iniş kaldırıldı. |
| Air Roll | L1 sol, R1 sağ: basılıyken 45° yatık, bırakınca düz; ara açı yok (~0,25 sn'de yatar ve düzelir). İkisi birlikte basılıysa düz. Düze varınca kısa bir oturma sallantısıyla hissettirir (Safa, Oturum 16). | Hızlı ve hızı koruyan manevralar ve Air Roll'a özel parkur bölümleri için. |
| Yatış ve dönüş | Yatış tek başına döndürmez. Çubuk döndürür (~45°/sn; 45° yatıkken ~135°/sn; Safa, Oturum 16); yatıkken aynı yöne çubuk, yatış açısıyla kademeli olarak daha hızlı döndürür; ters yöne çubuk yavaşlatır. Dönüş hız kaybettirir; yatıkken kayıp açıya göre kademeli azalır. Çubukla dönerken ~20° görsel eğilme. | Air Roll ek alçalma getirmez, her hızda açık. |
| Kontrol ekseni | Kontroller dünyaya göredir, gövdeye göre değil. | Tuşların anlamı yatışla değişmez. |
| Yer etkisi | Zemine veya suya ~4 m'den yakın ve konma hızının (16 m/s; Safa, Oturum 29'da 13,5'ten çıktı) üstünde uçarken stamina 3 kat hızlı dolar (adrenalin; yanma riski olan hızda). Stamina göstergesinin solunda üst üste iki kalın (Oturum 29'da 2 katı), canlı altın sarısı yukarı ok; halkayla aynı çizgi film malzemesi. Alçalmaya ve hıza dokunmaz. | Safa, Oturum 15; eski "hız kaybı %60 azalır" kaldırıldı. |
| Ağaçlar | Ağaçlara konulmaz. Taçtan geçerken hız yarıya düşer, kısa sendeleme ve yaprak sesi; ayrı animasyon yok. Gövde katıdır. | Safa, Oturum 35. |

## Stamina ve termik

| Konu | Karar | Not |
| --- | --- | --- |
| Harcama | Havada yalnızca A ve R2 harcar. | Yerden kalkış ve fren stamina harcamaz. |
| Değerler | Havuz 100. A vuruş başına sabit maliyet. R2 saniye başına; ~18 m/s üstünde daha pahalı. | Güncel ayar DURUM'da. |
| Dolum | Konunca 2 sn'de tam; süzülürken yavaşça dolar, yüzeye ~4 m'den yakın ve 16 m/s üstündeyken 3 kat hızlı (yer etkisi); R2 basılıyken dolmaz. | Termikte özel kural yok (normal süzülme dolumu). |
| Stamina göstergesi | Zelda BotW tarzı küçük, kalın ve içi dolu halka (ortada küçük delik), leyleğin sol üstünde ve ona yakın; kenarlar düz ince koyu çizgi, ışıltı yok; dolgu çizgi film malzemesi (üst yarı açık, alt yarı ana renk, üstte ince beyaz parlama; Safa seçti); canlı renkler: kamera açısına göre yer değiştirir, leylekle üst üste binmez, her şeyin önünde çizilir. Tepeden saat yönünde dolar; yeşil, 25 altında sarı, 10 altında kırmızı. Dolu ve sakinken söner. Stamina yetmediği için yapılamayan hareket (kanat vuruşu, R2) denenince ~1 sn kırmızı yanıp söner. | Safa, Oturum 29 (eski düz bar yerine). Düşük stamina sesi yok. |
| Rüzgâr ve zaman | Genel rüzgâr sistemi yok. Gün döngüsü yok. | |
| Dünya sınırı | Yükseklik sınırı yok (Safa, Oturum 22; eski 120/150 m tavanı ve termiklerin 120 m sınırı kaldırıldı). Harita kenarında, adalardan ~1 km uzakta yoğunlaşan sis; leylek nazikçe geri çevrilir. | Görünmez duvar yok. |
| Termik | Dikey silindir, üç sınıf (aşağıda); adalarda ve denizdeki büyük kayalıklarda, açık denizde yok. İçinde tepeye yükselinir (asılıyken net 15 m/s, merkezde ve kenarda aynı), itme son ~10 m'de söner. Termik yalnızca yükseklik verir; leyleğin hızına dokunmaz, hızı kontrol etmek oyuncuya aittir. | L2 ile paraşüt pozunda yerinde yükselinir; daire çizmek gerekmez. Safa, Oturum 18: çap 16 → 32 m, güç 10 → 15 m/s, kenarda azalma kaldırıldı. |
| Termik ve checkpoint | Termik aynı zamanda checkpoint'tir. | |
| Termik sınıfları | Büyük: ana adalar, 120 m yükseklik, 60 m çap. Orta: keşif adaları, 90 m, 45 m. Küçük: büyük kayalıklar, 60 m, 30 m. | Safa, Oturum 22; eski 40 / 50 / 90 m ve en az 32 m çap yerine. |
| Termik sayısı | Her ana adada 1 büyük, her keşif adasında 1 orta, her büyük kayalıkta 1 küçük (toplam 12). | |
| Termik görünüşü | Zelda tarzı yukarı hava akımı: tabandan tepeye spiral çizerek süzülen ince beyaz rüzgâr çizgileri; sınır çizgisi yok. Sonradan eklenecekler (henüz kararlaştırılmadı): tepede küçük low poly bulut, yükselen tüy ve yaprak, taban tozu, hafif ısı dalgalanması, içeride yumuşak rüzgâr sesi. | Hep açık ve sabit; ayarlanabilir Termik prefab'ı (çap, yükseklik, güç). Safa, Oturum 18: yalnızca rüzgâr çizgileri yapıldı. |

## Kontroller ve kamera

| Konu | Karar | Not |
| --- | --- | --- |
| Gamepad | Sol çubuk: yerde yürüme, havada pitch ve dönüş. Sağ çubuk: kamera (yerde ve havada serbest); R3 havada kamerayı leyleğin arkasına alır. A/X: yerde zıplama; havada ilk basış kalkış, sonrakiler kanat vuruşu; düşerken kanat açma. R2: yerde koşma, havada ileri itme. L2: havada fren. L1/R1: Air Roll. X/□: yerde etkileşim. | |
| Kol türü | Xbox, PlayStation ve Nintendo kolu tanınır; menüde, How to Play'de, haritada ve etkileşim yazısında tuş adları kola göre yazılır. Tuşların yeri her kolda aynıdır; Nintendo'nun ters onay düzeni kullanılmaz. | Safa, Oturum 33. |
| Klavye ve fare | W/S pitch, A/D dönüş, Q/E Air Roll, sol fare tıkı zıplama ve kanat çırpma, Sol Shift koşma ve ileri itme, sağ fare fren, F etkileşim, fare kamera. | |
| Tuş değiştirme | Ayarlarda klavye/fare ve gamepad tuşları ayrı ayrı değiştirilir. Seçilen tuş başka işlemdeyse ikisi yer değiştirir. "Reset to Default" hepsini geri alır. Çubuklar, fareyle kamera, Esc ve Start sabittir. | Safa, Oturum 28. |
| Y ekseni | Ayarlarda "Y eksenini ters çevir". | |
| Kamera | Yerde serbest yörünge kamerası. Havada serbest kamera (Safa, Oturum 16): kamera kuşa kilitlenmez, sağ çubukla çevrilince bırakıldığı yerde kalır; R3 kamerayı yeniden leyleğin arkasına alır. Kalkışta ~0,5 sn geçiş, asla ters dönmez. Frende kamera ~1 sn'de yumuşakça ~2 m geri çekilir ve ~20° daha yukarıdan bakar (konma yeri görünsün); fren bitince geri döner. | Fren kamerası: Safa, Oturum 15. |
| Air Roll kamerası | Kamera yatışı varsayılan olarak leyleğin yarısı. | Ayarlarda 0°–45° kaydırıcı. |
| Hız hissi | Hız arttıkça FOV genişler, kamera biraz geride kalır. ~16 m/s üstünde kanat uçlarından ince iz çizgileri ve ekran kenarında rüzgâr çizgileri. | R2'ye özel efekt yok; efekt hıza bağlı. |

## Yerde hareket

| Konu | Karar | Not |
| --- | --- | --- |
| Yerde | Durma, yürüme (3,5 m/s; Safa, Oturum 17), R2 ile koşma (10 m/s; Safa, Oturum 29'da 13,5'ten indi), A ile zıplama: basınca zıplar, erken bırakınca yükselme kesilir; kısa basış ~0,3 m (Safa, Oturum 34), basılı tutmak (~0,25 sn) ~2,4 m (Safa, Oturum 29). Yürüme ve koşmada ayak yere basarken kaymaz. | Etkileşim yalnızca yerde. |
| Yerde dönüş | Hız yüzün baktığı yönü izler (yana kayma yok); koştukça dönüş yavaşlar (yürümede 540°/sn, tam koşuda 170°/sn), koşarken yay çizerek dönülür. Hızlıyken (5 m/s üstü) hareket yönüne 120°'den fazla ters yöne basılırsa BotW gibi kısa fren yapılır (~0,25 sn, gövde ~12° geriye yaslanır), sonra bastığı yöne dönüp hızlanır. Dönüş için özel animasyon klibi yok, kodla verilir. | Safa, Oturum 18; BotW tarzı. |
| Duvara değme | Duvara 25°'den dik basınca leylek durur, kaymaz; daha eğik basınca açıyla orantılı yavaş kayar (basılan hızın duvar boyunca kalan kısmı kadar). | Safa, Oturum 34; önceden duvar boyunca tam hıza kadar kayıyordu. |
| Eğim | Yürünebilir eğim sınırı 50°; zemin eğimi ayağın çevresinden 5 noktayla ölçülür (low poly yüzlerin tek tek dikliği yanıltmaz). Sınırın üstündeki yüzeyde yürüyerek çıkılmaz, leylek yokuş aşağı kayar (ivme 25 m/s², en çok 12 m/s); kayarken zıplanabilir, sıkışma olmaz. | Safa, Oturum 18; oyunlardaki standart (yürünebilir sınır + kayma + geniş zemin ölçümü). |
| Merdiven | Bütün merdivenler tek standarda uyar: basamak İnsan adasında 15–18 cm, Kuş Adası'nda 10–12 cm, eğim en çok ~35°, çarpışma düz rampa. Leylek basamakta yumuşak yükselir ve alçalır; kamera küçük iniş çıkışları izlemez. Patikaya taş basamak konmaz. | Safa, Oturum 39; patika Oturum 40. Ayrıntı [MODEL_STANDARDI](MODEL_STANDARDI.md) bölüm 10a. |
| Kamera ve yürüme yönü | Kamera çevrilince hareket yönü kameraya hıza bağlı gecikmeyle yetişir (yürürken ~0,1 sn, tam koşuda ~0,3 sn); çubuk yönü değişimi gecikmesizdir. | Safa, Oturum 18; Zelda hissi. |
| Kalkış | A → zıplama; havadayken tekrar A → kalkış (2–3 güçlü vuruş) → uçuş. Kalkış bedava: duruştan ve yürürken ~6 m, koşarak ~4 m yükselinir; havaya o anki hızla çıkılır (dururken 0, yürürken ~3,5, koşarak kalkışta hız kalkış boyunca 13,5 m/s'ye çıkar, koşma hızından bağımsız; Safa, Oturum 15 ve 29; yürüme Oturum 17'de 4,5'ten 3,5'e indi). Zıplama tamponu: zıplamadan inerken yere ~0,5 m'den yakınken (Oturum 29'da 1 m'den indi, kısa zıplama 0,6 m olduğu için) A uçuşa geçirmez, konunca yeniden zıplatır. | Çatıdan düşerken A kanat açar. |
| İniş | L2 → fren → iniş. | |
| Fizik ve animasyon | Hareketi fizik sürer, animasyon değil (root motion kapalı). | Vuruş kuvveti animasyon olayıyla senkron. |
| Animasyon kapsamı | Air Roll ve stall için ayrı animasyon yok. | Air Roll'u kod döndürür; stall pitch pozlarıyla. |

## Başarısızlık ve kayıt

| Konu | Karar | Not |
| --- | --- | --- |
| Çarpma | Kasaba dahil her yerde: konulabilir zemine 16 m/s ve altında değince konulur; 16 m/s üstünde yere değme → komik kapaklanma (~1 sn) → yanma → checkpoint. Kapaklanan leylek yer çekimiyle zemine düşer, hızının bir kısmıyla yuvarlanır, duvardan geri seker; en az bir takla atar, yere değince iskeleti fizik devralır (ragdoll) ve leylek kendi ağırlığıyla doğal biçimde yığılır. Kararma yere değdikten sonra başlar; ekran açılırken leylek checkpoint'te normal duruştadır (Safa, Oturum 17). Konulamayan dik yüzeye (duvar, kayalık, direk) 16 m/s ve altında değmek hiçbir şey yapmaz: hız kaybı yok, leylek yüzey boyunca kayar. 16 m/s üstünde dik çarpma (~35°'den dik) yanmadır; daha yatık temas hız kaybı olmadan sıyırır. Kanatsız düşüşte (zıplama, kenardan düşme) ölçü yüksekliktir: ~10 m'den alçaktan düşmek güvenli, daha yükseği kapaklanma; düşerken A ile kanat açmak kurtarır. | Suya dalma ve suya yavaş inme yanmadır. |
| Su sıyırma | Modelin o anki pozundaki boyunun ~%75'i kadar suya yaklaşınca (henüz değmeden) başlar, modelin ~%50'si su altına girene kadar sürer (hız > 10 m/s): su sıyırma, sürtünme sesi; hız kaybı yok, süre sınırı yok, leylek yüzeyde tutulmaz (sıyırmayı sürdürmek oyuncunun işi). Daha derin gömülme veya yavaş temas: leylek çırpınarak batar (~1 sn) → checkpoint. Deniz yüzeyi y = 0, nehirde yüzey çarpıştırıcının üstü; kanatlar ölçüme girmez. Uyarı: suya değerken ekranın alt kenarında su damlacıkları ve hafif gamepad titreşimi; sudan çıkınca damlacıklar ~1,5 sn'de yavaşça kaybolur. | Dalgaya her temas yanmadır. |
| Karada sığ temas | Yanmadır. | |
| Checkpoint | Leylek su dışındaki sabit bir yüzeyde 1 sn durunca konumu kaydedilir; termiğe girince de kaydedilir; hareketli objeler sayılmaz. Tek konum tutulur, ek maliyet yok. | Dönüşte kısa kararma, stamina dolu, taşınan bebek geri gelir. |
| Konma aralığı | Açık dünyada iki konma noktası arası en fazla ~650 m / ~50 sn uçuş. | |

## Arayüz

| Konu | Karar | Not |
| --- | --- | --- |
| Duraklatma ekranı | Oyun durur ve arkada görünür. Ekran üçe bölünür: solda menü seçenekleri; ortada (~%60) seçilen şeyin içeriği (harita, ayar listesi; boşken oyun görünür); sağda alınmış görevlerin listesi ve seçili görevin detayı (adres fişi, hedef, ne isteniyor). | Ayarlarda bir ayarın üstündeyken sağ panel o ayarın açıklamasını gösterir. Bu ekran yapılana kadar tek panelli basit menü kullanılır: devam, grafik, tuşlar, çıkış; Esc veya Start ile açılır (Safa, Oturum 28). |
| Açılış | Unity logosu kapalı. Oyun doğrudan ana menüyle açılır; ayrı gamepad ekranı yok. Ana menünün sağ alt köşesinde (ekranın 1/4 genişlik × 1/6 yükseklik dilimi) beyaz gamepad simgesi ve altında "Gamepad Recommended" yazısı durur. | Safa, Oturum 42 (Oturum 29'daki ayrı ekranın yerine). |
| How to Play | Duraklatma menüsünde; ilk oynayışta kendiliğinden anlaşılmayanlar: stamina halkası ve renkleri, kırmızı yanıp sönme, altın oklar, konma ve kaza, otomatik kayıt, termik, kalkış ve zıplama, Air Roll ve kamera, harita; en altta gamepad ve klavye kontrolleri. | Safa, Oturum 29. Metinler metin tablosunda. |
| Test sürümü | Test edenlere giden build'de harita ve ışınlanma açık (Harita nesnesinde "testSurumu"); geliştirme bilgisi açık başlar (F2 kapatır; Safa, Oturum 35). Son sürümde ışınlanma kapatılır. | Safa, Oturum 29. Build'i Safa alır. |
| Harita | El çizimi tarzında 2D harita, duraklatma ekranında. Storky'nin yeri, bölge adları, termikler, aktif görev hedefi, sıradaki ana görevin başlangıcı, görülmüş yan görev karakterleri, bulunmuş mini oyunlar ve bölge başına kartpostal sayısı görünür. | Kartpostalların yeri ve bulunmamış mini oyunlar gösterilmez; keşfederek bulunur. Gidilmemiş keşif adası "?" görünür. |
| Minimap | Yok. | |

## Ses ve uyarı

| Konu | Karar | Not |
| --- | --- | --- |
| Su teması | Suya hafif temasta sürtünme sesi. | |
| Dalga uyarısı | Yaklaşan dalga için ses ve görsel uyarı. | |

## Kapsam

| Konu | Karar | Not |
| --- | --- | --- |
| Hareket | Yürüme, koşma, zıplama, temel etkileşim, arcade uçuş, sınırlı kanat çırpma, süzülme, fren ve Air Roll. | |

## Reddedilenler

| Konu | Not |
| --- | --- |
| Terminal tabanlı çoklu ajan orkestrası, dalga sistemi, PR ve çoklu dal akışı | |
| Antigravity Orchestrator | |
| Ajanların Gemini CLI çalıştırması | Google kuralları; hesap riski. Antigravity (`agy`) yasağı Oturum 23'te kaldırıldı. |
| fal ile konsept veya referans görsel | Görseller Google AI Pro ile, Safa elle. |
| Bütün modellerin önceden varlık listesine yazılması | Yol kararı her model için ayrı verilir. |
| Önceki setup'ta üretilen kod, sahne ve modeller | |
| Termikte özel stamina dolumu | |
| Leylek yuvaları | Kuşlar müstakil evlerde yaşar. |
| Bacaya konma hedefi | |
| V formasyonu / grup uçuşu | |
| Genel rüzgâr sistemi; gün döngüsü | |
| Dalga kaldırması (dalga sırtından yükselme) | |
| Dalga tepesinden su sıyırma | Dalgaya her temas yanmadır. |
| Hava akıntıları (ileri iten şeritler) | Parkurda da yok. |
| Analog tetik | |
| Air Roll'da ek alçalma; düşük hızda Air Roll'u kapatmak | |
| Fren için stamina | |
| Yer etkisinde net hız kazancı | |
| Termikte daire çizme zorunluluğu | |
| Süzülme menzili ipucu | |
| Hızlı yolculuk | |
| Minimap | |
| Çevrimiçi liderlik tablosu | Sunucu ve bakım gerektirir. |
| Teslim sepeti | Teslim noktası konma halkasıdır. |
| Uçarken telsizle konuşma | Konuşmalar yerde veya çizgi roman sayfasında. |
| Kuş Adası'na insanların gitmemesi için açıklama (koruma alanı vb.) | Gerek yok; kuş adasında kuşlar, insan adasında insanlar yaşar. |
| Kargoyu ayakta taşımak | |
| Bebek alma / bırakma animasyonu | |
| Ayrı stall animasyonu | |
| Karada sığ temasın affedilmesi | |
| Ayrı leylek türleri (karakter başına) | Oturum 21: aynı gövde, fark aksesuarda. |
| M4'te yarış | Oturum 21: kodlaması zor; takip görevine çevrildi. |
| M9'da gizlenme sistemi, avcı yapay zekâsı, Villamar'da avcı | Oturum 21: yerine denizde projektör hüzmeleri. |
| Eski hikâye ve görev taslağı (ilk GDD'ye göre) | Kaynak olarak kullanılmaz; hikâye ve görevler sıfırdan yazılır. Yarış, enerji içeceği, müfettiş parkuru ve fırtına fikirleri yeniden ele alınabilir. |
