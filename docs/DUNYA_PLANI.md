# 🗺️ Storky · Dünya planı (v1)

> Yazan: Şef (Opus 5.5), 29.11.2026. Durum: **ONAY BEKLİYOR**. Uygulama Safa onaylamadan başlamaz.
> Kaynaklar: `docs/FIKIR_TASLAKLARI.md` (3., 6. ve 9. bölüm; dünya kararlarının tek kaynağı), `docs/MODEL_STANDARDI.md`, `AGENTS.md`, `CLAUDE.md`, `.orkestra/KARARLAR.md`, `varlik-hatti` skill'i, kaynak harita `Desktop\CLAUDEsetup\Storky_Dunya_Haritasi.svg` (taslak v1, metre ölçekli).
> Eski greybox'lar (Oturum 6, `ArtSource/Environment/*`) **kullanılmaz**: ne varlık, ne yerleşim, ne ölçek. Her şey sıfırdan üretilir.
> Sayılar başlangıç değeridir. Hepsi tek veri dosyasında (`dunya.json`, bkz. 12) durur; Play testinden sonra oradan ayarlanır.

---

## 0. Onayda cevaplaman gerekenler (tek liste)

Bunları onay mesajında cevaplarsan uygulama boyunca başka soru sormam. Cevap vermediğin maddede **varsayılan** geçerli olur.

| # | Soru | Varsayılan |
|---|---|---|
| S1 | **Test oyuncusu.** Unity boş; leylek kontrolcüsü Dalga 04'te silindi. Dünyayı doğrulamak için ne kullanalım? (a) Yalnızca serbest **gözlem kamerası** + GDD süzülme eğrisini taklit eden basit **süzülme kamerası** (13 m/s, 1,1 m/s alçalma; mesafe hissi için). (b) Ayrıca Dalga 03 leylek kontrolcüsü git geçmişinden geri getirilsin (ayrı şerit, Aşama 5). | (a). Leyleğin dönüşü bu planın dışında, ayrı dalga. |
| S2 | **Harita v1'den sapmalar** (bkz. 2.4): keşif rotalarına 650 m kuralı için ara kayalıklar eklendi; haritadaki "rüzgâr koridorları" reddedilen fikir olduğu için yok sayıldı; K3'teki "rüzgâr halkaları" parkur dalgasına bırakıldı. | Onaylı say. |
| S3 | **Yaklaşan büyük dalganın gösterimi** (GDD'de açık konu): 3 sn önceden kabaran beyaz köpük çizgisi + alçak uğultu sesi. | Bu öneri. |
| S4 | **"Konulabilir" katmanı** (GDD'deki hatırlatma, bkz. 9): önerilen katman tablosu. | Bu öneri. |
| S5 | **Harcama:** fal ≤ 4 $ (konsept görselleri + isteğe bağlı ortam sesleri), Meshy ≤ 200 kredi (yalnızca simge yapılar, varlık başına ≤ 60). Meshy kredisi **12 Aralık'ta sıfırlanıyor**; Meshy üretimi Aşama 2 içinde, 12 Aralık'tan önce yapılır. | Bu bütçe, bütçe içinde sorulmaz. |
| S6 | **Batchmode:** Unity kapalıyken her dalga sonunda derleme + EditMode testlerini batchmode'da çalıştırabilir miyim? | Evet; Unity açıksa adım atlanır, Console notu düşülür. |
| S7 | **Ölçüm donanımı:** Ryzen 3 1200 / RX 560 sınıfı bir PC'ye erişimin var mı? Yoksa ölçüm senin PC'nde yapılır, hedef sınıfa oranlanır ve risk olarak raporlanır. | Senin PC'nde ölç, oranla. |

---

## 1. Hedef ve kabul ölçütü

**Hedef:** FIKIR_TASLAKLARI 3. ve 6. bölüme birebir uyan, low poly, sıcak, ayrıntılı ve havadan okunan bir dünya: 2 ana ada, 5 konma adacığı, 4 keşif adası, denizde iki tür kayalık, termikler, low poly dalgalı deniz, gökyüzü ve ışık.

**Bitti sayılması için:**
1. Bütün koordinatlar bu belgedeki tablolarla ±10 m içinde (adacık ve kayalıklarda ±40 m sapma serbest, 650 m kuralı korunarak).
2. İki konma noktası arası hiçbir yerde ~650 m'yi geçmez; kayalık termiğinin tepesinden sonraki konma noktasına süzülme + en fazla yarım stamina ile varılır (2.4'teki hesap tablosu doğrulanır).
3. Ana adalar birbirinden ufukta görünür (3,9 km), harita kenarında sis vardır, görünmez duvar yoktur.
4. Bütün çevre modelleri bütçe tablolarının içinde; tek palet materyali; LOD ve uzak ada (HLOD) geçişi 13 m/s uçuşta göze batmaz.
5. Ölçüm rotalarında (13.3) performans hedefleri tutar ya da sapma sayıyla raporlanır.
6. Sahne ve Prefab dosyaları yalnızca Safa'nın tıkladığı `Storky/Dünya/...` menüleriyle kurulur.

---

## 2. Harita yerleşimi ve koordinatlar

### 2.1 Eksen ve birim

- 1 Unity birimi = 1 m. **X = doğu, Z = kuzey, Y = yukarı.** Deniz seviyesi Y = 0.
- Dünya merkezi (0, 0) = ortadaki A3 adacığının yanı. Oynanabilir alan X −5000…+5000, Z −3000…+3000 (10 × 6 km).
- Kaynak SVG'de y aşağı doğru artar: **Unity Z = −y(SVG)**, X aynı. Bu belgedeki bütün koordinatlar Unity'dedir: `(X, Z)`.
- Kayan nokta: en uzak nokta merkezden ~5,5 km; hassasiyet ~0,5 mm, sorun değil.

### 2.2 Adalar (kıyı sınırları)

| Ada | Merkez (X, Z) | Kara sınırı X | Kara sınırı Z | Kum şeridi dahil | Boyut | Biçim |
|---|---|---|---|---|---|---|
| **Kuş Adası** | (−2783, 32) | −3547…−2019 | −562…627 | X −3589…−1887, Z −599…669 | 1.528 × 1.189 m | Organik, kuzeydoğusu yüksek uçurumlu; doğusunda geniş kumsal ve liman koyu; güneybatısı alçak sazlık lagünü |
| **İnsan Adası** | (2720, −10) | 1958…3482 | −617…598 | X 1900…3521, Z −658…638 | 1.524 × 1.215 m | Organik, kuzeyi tepe ve deniz uçurumu; batısında liman koyu; güneyinde plaj ve nehir ağzı |
| **K1 · Fener Kayalığı** | (15, 2295) | −135…165 | 2172…2417 | ±15 m | 300 × 245 m | Sarp, basamaklı kaya; tepesi eski fener |
| **K2 · Batık Gemi Koyu** | (6, −2298) | −161…174 | −2412…−2184 | ±15 m | 335 × 228 m | Hilal biçimli, koyu güneye açık; koyda yarı batık gemi |
| **K3 · Termik Kanyonu** | (4305, 2191) | 4145…4464 | 2078…2305 | ±15 m | 319 × 227 m | Ortasından KB–GD yönünde kanyon geçen iki sırt |
| **K4 · Göçmen Kampı** | (−4308, −2198) | −4460…−4156 | −2324…−2073 | ±15 m | 304 × 251 m | Alçak, çimenli, kıyıda küçük kum koyları |

Ana adalar arası açık deniz: Kuş kum şeridi (−1887) ile İnsan kum şeridi (1900) arası **3.787 m**, kara-kara **3.977 m** (~3,9 km ✓).
Kıyı çizgisi: SVG'deki 97 noktalı kıyı yolları başlangıç alınır, Blender'da 8 m aralıkla yeniden örneklenir ve ±6 m gürültüyle kırılır (koy ve burunlar korunur).

### 2.3 Konma adacıkları (ana geçiş hattı)

| Kod | Merkez (X, Z) | Boyut | En yüksek nokta | Kimlik (her biri ayırt edilir) |
|---|---|---|---|---|
| A1 | (−1298, 60) | 60 × 42 m | 6 m | Yıkık taş iskele, 2 çam |
| A2 | (−648, −68) | 55 × 45 m | 5 m | Şamandıra feneri direği (kırmızı-beyaz, 7 m) |
| A3 | (1, 40) | 65 × 50 m | 8 m | **Yarı Yol**: çardak, tabela, 3 ağaç; geçişin orta işareti |
| A4 | (651, −61) | 55 × 42 m | 5 m | Karaya oturmuş sandal, ağ askısı |
| A5 | (1301, 50) | 60 × 45 m | 6 m | Balıkçı kulübesi, 1 söğüt |

Aralık: Kuş kumu → A1 589 m · A1–A2 663 m · A2–A3 660 m · A3–A4 660 m · A4–A5 660 m · A5 → İnsan kumu 600 m. (~650 kuralı ✓; adacıklar kumdan kuma ölçülünce aralık ~610 m'ye iner.) Adacıklarda termik yoktur (GDD: termik yalnızca büyük kayalıkta).

### 2.4 Denizdeki kayalıklar

**Tanımlar (GDD 3):**
- **Büyük kayalık (BK):** 25–40 m genişlik, 10–22 m yükseklik, tepesinde konulabilir düzlük (≥ 6 × 6 m). Üstünde termik: yarıçap 10–14 m, yükseklik 40 m (tepe 50–62 m mutlak).
- **Küçük kayalık (KK):** 8–15 m genişlik, 2–5 m yükseklik, düz tepe (≥ 4 × 4 m). Yalnızca konma; konunca stamina dolar.
- Kayalıkların çevresinde 25 m yarıçapta dalga sakinleşir (yer etkisi için güvenli iniş yaklaşması), etrafında 2–4 küçük "diş" kaya (konulamaz, alçak uçuş engeli; Dekor değil, çarpışmalı).

**Harita v1'den sapma (S2):** haritadaki keşif rotalarında yalnızca bir ara kaya var; ana adadan keşif adasına ~2,9 km ve ~1,7 km. Bu, GDD 9'daki "iki konma noktası arası en fazla ~650 m" kuralını bozar. Rotalar SVG eğrisi boyunca eşit bölünüp ara kayalıklar eklendi (aralık 573 m). Haritadaki ara kayalar bu dizinin içinde kalır.

| Kod | Tür | Konum (X, Z) | Rota | Not |
|---|---|---|---|---|
| KK-01 | küçük | (−2075, 851) | R1 Kuş → K1 | |
| BK-01 | büyük + termik | (−1558, 1106) | R1 | haritadaki ara kaya bölgesi |
| KK-02 | küçük | (−1086, 1423) | R1 | |
| BK-02 | büyük + termik | (−639, 1783) | R1 | K1'e son atlama |
| BK-03 | büyük + termik | (2075, 851) | R2 İnsan → K1 | sıra R1'den farklı (simetri kırılır) |
| KK-03 | küçük | (1558, 1106) | R2 | |
| BK-04 | büyük + termik | (1086, 1423) | R2 | |
| KK-04 | küçük | (639, 1783) | R2 | |
| KK-05 | küçük | (−2075, −851) | R3 Kuş → K2 | |
| KK-06 | küçük | (−1558, −1106) | R3 | |
| BK-05 | büyük + termik | (−1086, −1423) | R3 | |
| KK-07 | küçük | (−639, −1783) | R3 | |
| BK-06 | büyük + termik | (2075, −851) | R4 İnsan → K2 | |
| KK-08 | küçük | (1558, −1106) | R4 | |
| KK-09 | küçük | (1086, −1423) | R4 | |
| BK-07 | büyük + termik | (639, −1783) | R4 | |
| BK-08 | büyük + termik | (3537, 1083) | R5 İnsan → K3 | |
| KK-10 | küçük | (3835, 1576) | R5 | |
| KK-11 | küçük | (−3537, −1083) | R6 Kuş → K4 | |
| BK-09 | büyük + termik | (−3835, −1576) | R6 | |
| BK-10 | büyük + termik | (−975, −260) | Ana geçiş, A1–A2 arası güney | isteğe bağlı termik molası |
| BK-11 | büyük + termik | (975, 260) | Ana geçiş, A4–A5 arası kuzey | |
| KK-12 | küçük | (−330, 230) | Ana geçiş kuzeyi | alçak uçuş meydan okuması |
| KK-13 | küçük | (330, −240) | Ana geçiş güneyi | |
| KK-14 | küçük | (0, 760) | Ana geçişten kuzeye | KK-12'den 624 m; isteğe bağlı çıkmaz nokta, kuzey ufkuna bakış |
| KK-15 | küçük | (0, −760) | Ana geçişten güneye | KK-13'ten 616 m; isteğe bağlı çıkmaz nokta |

Toplam: **11 büyük (11 termik), 15 küçük.** Rota uçları: R1 (−2600, 620)→(−200, 2150), R2 (2600, 620)→(200, 2150), R3 (−2600, −620)→(−200, −2150), R4 (2600, −620)→(200, −2150), R5 (3300, 560)→(4150, 2050), R6 (−3300, −560)→(−4150, −2050). Kayalık rotaları 573 m aralıklıdır.

**Kural hesabı (GDD 6):** BK tepesi 40 m → 470 m süzülme; yarım stamina (60) ≈ 36 m ≈ 430 m daha. Sonraki konma noktası ≤ 573 m → yalnızca ~9 m (≈ 15 stamina) gerekir ✓. KK'dan sonraki noktaya (≤ 573 m): kalkış 6 m bedava + ~42 m ≈ 70 stamina, süzülme dolumu ~20 geri verir → dolu çubukla ✓ (~%40 pay).

### 2.5 Dünya sınırı

- Sis başlangıcı: |X| > 5000 veya |Z| > 3000. Tam yoğunluk ve yumuşak geri çevirme (20°/sn dönüş): |X| > 5600 veya |Z| > 3500. Köşeler 600 m yarıçapla yuvarlatılır. K3 ve K4'ten sise ~550–700 m kalır.
- Yükseklik: 120 m'den sonra kanat çırpmanın verdiği yükseklik azalır, 150 m'de sıfır. Hiçbir termik tepesi 120 m'yi geçmez. Ortam bulutları 160–230 m'de (uçuş alanının üstünde).

---

## 3. Arazi biçimleri ve yükseklikler

Genel: düz gölgeli, düzensiz üçgenleme (8 m ızgara + ±2,5 m yatay sarsma), keskin sırtlar korunur. Kıyıdan açığa deniz tabanı: 20 m'de −2 m, 100 m'de −8 m, 250 m'de −25 m (sığ suyun rengi ve kıyı köpüğü için). Kumsal 20–45 m genişlik, 0–2 m.

### 3.1 Kuş Adası

| Bölge | Alan (X, Z) | Yükseklik | Biçim |
|---|---|---|---|
| Koru tepesi (orman) | X −3428…−2852, Z −248…386 | 15 → **38 m** zirve (−3220, 150) | Yuvarlak sırt; batı yamacı denize dik, doğu yamacı mahalleye yumuşak iner |
| Koru mahallesi | X −3398…−2884, Z −217…353 | 15–32 m | Tepe yamacında, ağaç arası evler, açıklıklar |
| Fabrika platosu | X −3041…−2437, Z 34…415 | 11–13 m düz | Büyük yapılar için düzlenmiş; kuzey kenarı 3 m set duvarı |
| Kargo avlusu | (−2520, 140) çevresi 80 × 60 m | 11 m düz | Döşeli avlu; **oyuncu başlangıcı** |
| Kuş Meydanı · Meclis | X −2923…−2404, Z −293…34 | 7–9 m | Meydan (−2670, −140) 110 m çapında düz |
| Uçurum evleri | X −2591…−2094, Z 234…537 | 28 → **46 m** (−2330, 470) | Kuzeye ve kuzeydoğuya **35–45 m dik deniz uçurumu**; plato kenarına konsollu evler |
| Uçurum çizgisi | (−2580, 500) → (−2420, 545) → (−2250, 500) → (−2110, 380) | 0 → 40 m | Basamaklı kaya yüzü, 3 çıkıntı (konulabilir) |
| Deniz feneri burnu | (−2090, 330) | 28 m | Uçurumun doğu ucu |
| Güney bahçeleri | X −2634…−2183, Z −514…−154 | 10 → 3 m (güneye) | Geniş bahçeler, hafif eğim |
| Liman | X −2280…−2008, Z −196…69 | 1,5–3 m | Koy, taş rıhtım, iskele (−2150, −70) → (−2010, −70) |
| Sazlık | X −3389…−2982, Z −561…−288 | −0,6…0,8 m | Lagün: sığ su kanalları ve saz adacıkları |
| Doğu kumsalı | X −2019…−1887 | 0–2 m | Geniş; ana geçişin kalkış/iniş plajı |

### 3.2 İnsan Adası

| Bölge | Alan (X, Z) | Yükseklik | Biçim |
|---|---|---|---|
| Kuzey tepe · rüzgâr gülleri | X 2371…3013, Z 418…582 | 40 → **58 m** sırt (2700, 520) | Uzun sırt; kuzey yüzü denize **45–55 m uçurum** |
| Uçurum çizgisi | (2330, 470) → (2550, 560) → (2810, 575) → (3010, 540) | 0 → 50 m | |
| Teras mahallesi | X 2136…2598, Z 139…432 | 14 → 34 m | 4 m'lik **teraslar** (set duvarlı), yokuş sokaklar |
| Kuzey mahallesi (Okul) | X 2668…3100, Z 165…447 | 14–28 m | Tepe eteği |
| Eski kasaba (merkez) | X 2407…3016, Z −240…220 | 6–10 m | Meydan (2710, −20) 90 × 70 m düz, 8 m |
| Nehir | (2930, 480) → (2890, 300) → (2810, 120) → (2740, −60) → (2690, −260) → (2630, −560) | yatak 1 m altında; kaynak 24 m, ağız 0 m | 12 m (yukarı) → 22 m (ağız) genişlik; su yüzeyi 4 basamaklı küçük çağlayanla iner |
| Köprüler | (2815, 120) · (2735, −60) · (2685, −270) | yol kotunda | 3 taş kemerli köprü (yol-nehir kesişimine oturur) |
| Bahçeli mahalle | X 2847…3425, Z −167…282 | 6–15 m | Yumuşak, geniş bahçeler (kolay teslimat) |
| Park | X 2853…3024, Z 49…176 | 9 m | Çimen, gölet, ağaçlar |
| Güney mahallesi | X 2157…2663, Z −468…−144 | 3–9 m | |
| Çarşı · Pazar | X 2698…3128, Z −437…−158 | 4–8 m | Dar sokaklar, tenteler (zor teslimat) |
| Çiftlik · Değirmen | X 3121…3459, Z −458…−203 | 5–12 m | Tarla şeritleri; değirmen (3310, −350) küçük tepecikte 12 m |
| Liman | X 2001…2372, Z −254…93 | 1,5–3 m | Koy, rıhtım, iskele (2180, −70) → (1990, −70) |
| Deniz feneri | (2190, 390) | 14 m | Kayalık burun |
| Plaj | X 2280…2745, Z −555…−445 | 0–1,5 m | Geniş kum, nehir ağzının batısı |

### 3.3 Keşif adaları

| Ada | Arazi |
|---|---|
| K1 Fener Kayalığı | Merkezde 52 m kaya zirvesi; güneyden kuzeye 6 basamak (8, 16, 24, 32, 42, 52 m), her basamak konulabilir çıkıntı (**tırmanış rotası**). Zirvede 18 m eski fener → en üst nokta 70 m. Güneyde küçük kum koyu (iniş). |
| K2 Batık Gemi Koyu | Hilal: kollar 12–18 m kum tepeleri, güneye açık 120 m genişlikte koy; koyda 35 m'lik gemi, burnu kuma oturmuş, kıç tarafı suda; kuzey kolda mağara ağzı (gizli kargo yeri, içi yok, yalnızca görsel girinti). |
| K3 Termik Kanyonu | İki sırt (kuzey 48 m, güney 40 m), arada 25–40 m genişlikte, KB (4180, 2250) → GD (4430, 2120) uzanan kanyon; tabanı 2 m. Kanyon içinde 3 termik (bkz. 4). Güneydoğu ağzında kaya kemer. |
| K4 Göçmen Kampı | 3–14 m alçak çayır; ortada kamp düzlüğü (−4300, −2200) 60 m çap; kuzeyinde 3 kum koyu; seyrek ağaçlar. |

---

## 4. Termikler

Termik = dikey silindir; taban konumu + `yarıçap` + `yükseklik` + `güç` (merkez 5 m/s, kenar 3 m/s, son 10 m'de söner). **Tepe mutlak yükseklik ≤ 120 m.** Termik aynı zamanda checkpoint'tir.

| Kod | Yer | Taban (X, Z, Y) | Yarıçap | Yükseklik | Tepe | Not |
|---|---|---|---|---|---|---|
| T-K1 | **Kuş ana termiği** · Uçurum evleri | (−2330, 560, 0) | 20 m | 90 m | 90 m | Uçurum yüzü önünde, tabanı denizde: denizden gelen alçak oyuncu da yakalar |
| T-K2 | Koru tepesi açıklığı | (−3310, 300, 24) | 12 m | 50 m | 74 m | haritadaki yer |
| T-K3 | Fabrika bacaları | (−2700, 300, 12) | 10 m | 50 m | 62 m | Baca dumanıyla görsel bağ |
| T-K4 | Güney bahçeleri | (−2420, −300, 6) | 12 m | 50 m | 56 m | |
| T-I1 | **İnsan ana termiği** · Kuzey tepe | (2910, 590, 0) | 20 m | 90 m | 90 m | Uçurum yüzü önünde, haritadaki yer |
| T-I2 | Saat kulesi meydanı | (2740, 10, 8) | 12 m | 50 m | 58 m | |
| T-I3 | Çiftlik tarlaları | (3300, −290, 8) | 15 m | 50 m | 58 m | |
| T-I4 | Plaj | (2450, −500, 0) | 12 m | 45 m | 45 m | Ana geçişe çıkış için |
| T-X1 | K1 güney yüzü | (−20, 2190, 0) | 10 m | 50 m | 50 m | Dönüş yolculuğu için |
| T-X3a | K3 kanyon girişi | (4220, 2220, 2) | 8 m | 40 m | 42 m | |
| T-X3b | K3 kanyon ortası | (4300, 2185, 2) | 14 m | 70 m | 72 m | haritadaki yer |
| T-X3c | K3 kanyon çıkışı | (4390, 2140, 2) | 8 m | 55 m | 57 m | |
| T-X4 | K4 kamp ateşi | (−4300, −2200, 6) | 8 m | 45 m | 51 m | Ateşten yükselen kıvılcımlar |
| T-BK01…11 | Her büyük kayalık | kayalık tepesi | 10–14 m | 40 m | 50–62 m | |

Toplam 24 termik. Görünüş (GDD 6): tepede uzaktan görünen low poly bulut (3 varyant, 120–200 üçgen), sütun içinde spiral yükselen tüy/yaprak/toz parçacıkları (termik başına ≤ 60 parçacık, yalnızca 400 m içinde), yumuşak rüzgâr sesi kancası. Isı titreşimi yerine yarı saydam dalgalı "şerit" parçacıkları (opak doku kopyası gerektirmez, ucuz).

---

## 5. Bölgeler ve yapı yoğunluğu

Kural (GDD 3): oyun yoğunluğu 5–8 yapı/ha; nehir, park, meydanlar, ana caddeler binasız (uçuş koridoru). Kuş evleri geniş bahçeli; İnsan evleri sokak cepheli, küçük çitli bahçeli.

### 5.1 Kuş Adası (~280 ev, ~%60 yerleşim)

| Bölge | Ev sayısı | Kullanılan tipler | Yoğunluk | Not |
|---|---|---|---|---|
| Koru mahallesi | 85 | K-01, K-02, K-07 | ~5/ha | Ağaç arası, açıklıklarda iniş bahçeleri |
| Güney bahçeleri | 70 | K-03, K-04, K-08 | ~5,5/ha | En geniş bahçeler, kolay iniş |
| Uçurum evleri | 45 | K-06, K-02 | ~4/ha | Uçurum kenarında konsollu platformlar, zor iniş |
| Kuş Meydanı çevresi | 40 | K-08, K-09, K-04 | ~5/ha | Meydanın kendisi boş |
| Liman | 15 | K-05, K-09 | | Kazıklı evler suya taşar |
| Sazlık kenarı | 15 | K-05 | | Kazıklı, iskeleyle bağlı |
| Fabrika çevresi | 10 | K-09 | | Atölyeler |

Yollar (az, toprak patika, 3 m): Fabrika → Meydan → Liman: (−2740, 60) → (−2670, −130) → (−2420, −100) → (−2150, −70); Meydan → Güney bahçeleri: (−2670, −130) → (−2530, −260) → (−2410, −340). Bunun dışında yalnızca bahçe yolları.

### 5.2 İnsan Adası (~460 konut + simge yapılar, ~%70 yerleşim)

| Bölge | Bina | Kullanılan tipler | Not |
|---|---|---|---|
| Eski kasaba | 110 | I-03, I-04, I-07, I-12 | Meydan çevresi sıra evler, en yoğun teslimat |
| Teras mahallesi | 55 | I-06, I-03, I-01 | Set duvarlı teraslar |
| Kuzey mahallesi | 50 | I-01, I-02, I-05 | + Okul |
| Bahçeli mahalle | 85 | I-11, I-02, I-01, I-13 | Seyrek, kolay |
| Güney mahallesi | 70 | I-02, I-04, I-05 | |
| Çarşı · Pazar | 55 | I-07, I-03 | Dar sokak + tenteler |
| Liman | 20 | I-10 | |
| Çiftlik · Değirmen | 15 | I-08, I-09 | Tarlalar boş |

Sokak ağı: ana caddeler haritadan (8 m, taş döşeme), ara sokaklar algoritmayla (4–5 m), çarşıda 3 m.
- Ana cadde B–D: (2180, −70) → (2370, −50) → (2710, −20) → (2900, 20) → (3140, 60) → (3350, 80)
- Meydan → Teras: (2710, −20) → (2550, 140) → (2380, 280)
- Meydan → Okul: (2710, −20) → (2810, 200) → (2890, 310)
- Meydan → Güney: (2710, −20) → (2550, −170) → (2420, −310)
- Meydan → Çarşı → Değirmen: (2710, −20) → (2830, −180) → (2910, −300) → (3290, −330)
- Bahçeli → Değirmen: (3140, 60) → (3200, −150) → (3290, −330)
- Liman → Güney: (2180, −70) → (2190, −260) → (2420, −310)
- Kuzey çevre: (2380, 280) → (2630, 330) → (2890, 310) → (3140, 230)

---

## 6. Bina ölçeği (Safa kararı, 29.11.2026)

| | İnsan Adası | Kuş Adası |
|---|---|---|
| Sakin | İnsan 1,75 m | Leylek 1,1 m (kanat 2,0 m) |
| Mahya (çatı tepesi) | **7–9 m** | **4–6 m** |
| Kapı | **2,1 × 1,0 m** | **~1,5 × 0,85 m** |
| Kat yüksekliği | zemin 3,2 m, üst 3,0 m | 1,9 m |
| Pencere | 1,2 × 1,0 m, denizlik 0,9 m | yuvarlak/oval 0,7 m, denizlik 0,6 m |
| Taban | 6–14 m | 3–7 m |
| Çatı | 30–35° kiremit, saçak 0,4 m | 55–65° sivri, **geniş saçak 0,7–1,0 m** |
| Giriş | zemindeki kapı | çatı terası, üst kat balkonu, iniş platformu (≥ 2 × 2 m, konulabilir) |

Konma yüzeyi kuralı (MODEL_STANDARDI): görünen çatı eğimi ile çarpışma yüzeyi örtüşür. Kuş evlerinde her evin en az bir yatay konma yüzeyi (teras ya da platform, ≥ 2 × 2 m) vardır. İnsan evlerinde düz yüzey azdır; konma bahçe, sokak, çatı mahyası değil, düz damlı ek yapılardır (I-07 dükkân terası, I-13 kulübe).

---

## 7. Yapı ve ev kiti (üçgen bütçeleri)

Bütçe: `MODEL_STANDARDI` LOD0 tablosu. Hepsi **tek palet materyali** (bkz. 10). LOD1 ≈ %40, LOD2 ≈ %10 (kutu + çatı silüeti). Her mesh için `_COL` basit çarpışma (kutular + çatı için dışbükey mesh).

### 7.1 İnsan Adası ev kiti (13 tip × 3 renk varyantı = 39 mesh)

| Kod | Tip | Taban | Kat | Mahya | LOD0 üçgen |
|---|---|---|---|---|---|
| I-01 | Küçük tek katlı ev, beşik çatı | 7 × 8 m | 1 | 7,0 m | 450 |
| I-02 | L planlı tek katlı ev | 10 × 9 m | 1 | 7,2 m | 650 |
| I-03 | Dar sıra ev (sokak cepheli) | 6 × 10 m | 2 | 8,6 m | 600 |
| I-04 | Köşe ev, kırma çatı | 9 × 9 m | 2 | 8,8 m | 750 |
| I-05 | Ahşap balkonlu ev | 10 × 8 m | 2 | 9,0 m | 950 |
| I-06 | Teras evi (taş zemin kat, yamaç) | 9 × 8 m | 2 | 8,5 m | 900 |
| I-07 | Dükkânlı ev (tente, düz damlı arka teras) | 8 × 10 m | 2 | 8,8 m | 1.000 |
| I-08 | Taş çiftlik evi | 12 × 8 m | 1 | 7,5 m | 700 |
| I-09 | Ahır / samanlık | 14 × 9 m | 1 | 8,0 m | 500 |
| I-10 | Balıkçı evi / liman deposu | 10 × 7 m | 1 | 7,0 m | 550 |
| I-11 | Bahçeli köşk, verandalı | 12 × 10 m | 2 | 9,0 m | 1.300 |
| I-12 | Kemerli eski kasaba evi | 9 × 9 m | 2 | 9,0 m | 1.200 |
| I-13 | Kulübe / garaj (düz dam) | 4 × 5 m | 1 | 3,5 m | 150 |

Renk varyantları: duvar (beyaz, krem, toprak, açık sarı) × çatı (kiremit, koyu kiremit, eski kiremit) eşleşmelerinden 3'er tane; yalnızca UV kaydırması, ek materyal yok. Bacalar evin parçası (bacaya konma hedef değil).

### 7.2 Kuş Adası ev kiti (10 tip × 3 renk varyantı = 30 mesh)

| Kod | Tip | Taban | Kat | Mahya | LOD0 üçgen |
|---|---|---|---|---|---|
| K-01 | Küçük kule ev, yan iniş platformu | 3 × 3,5 m | 1 | 4,2 m | 400 |
| K-02 | Uzun ince ev, üst balkon | 3,5 × 5 m | 2 | 5,8 m | 650 |
| K-03 | Çatı teraslı ev (ön yarısı düz teras = giriş) | 4 × 6 m | 1–2 | 5,5 m | 700 |
| K-04 | İkiz sivri çatılı ev | 5 × 6 m | 2 | 6,0 m | 900 |
| K-05 | Kazıklı ev (1,5 m direkler; liman, sazlık) | 4 × 4 m | 1 | 5,5 m | 650 |
| K-06 | Uçurum evi (konsol platform, payandalar) | 4 × 5 m | 2 | 5,5 m | 900 |
| K-07 | Dal örgülü yuvarlak ev, konik çatı (yuva değil, ev) | Ø 3,5 m | 1–2 | 5,0 m | 700 |
| K-08 | Geniş saçaklı aile evi, iki balkon | 5 × 7 m | 2 | 6,0 m | 1.100 |
| K-09 | Atölye / dükkân (tente, kargo kasaları) | 5 × 6 m | 1 | 5,0 m | 800 |
| K-10 | İniş direği (4 m, tepede 1 × 1 m tünek) | — | — | 4,0 m | 80 |

Renk varyantları: duvar boyası (krem, şeftali, hardal, adaçayı) × çatı (saz, koyu saz, ahşap pul) eşleşmelerinden 3'er. Dal örgüsü ayrıntısı geometriyle değil, palet şeritleriyle (UV) verilir.

### 7.3 Ortak modüller

| Parça | LOD0 üçgen |
|---|---|
| İnsan bahçe çiti: taş duvar 4 m modülü / ahşap çit 4 m / bahçe kapısı | 24 / 36 / 60 |
| Kuş bahçe çiti: dal örgü 3 m modülü / bahçe iniş güvertesi 3 × 3 m (konulabilir) | 40 / 60 |
| Yol şeridi (taş döşeme, araziye oturan şerit, 4 m segment) | 4 |
| Teras set duvarı 8 m modülü | 30 |
| İskele modülü 4 m / rıhtım duvarı 8 m | 40 / 30 |

### 7.4 Simge yapılar (1.500–5.000 üçgen, ana dış kütle)

| Kod | Yapı | Konum (X, Z) | Ölçü | LOD0 | Üretim |
|---|---|---|---|---|---|
| L-K1a | **Bebek Üretim ve Kargo A.Ş.** ana bina (testere dişi sivri çatılar, pembe-lila kimlik) | (−2740, 270) | 60 × 25 m, mahya 14 m | 5.000 | Meshy + Blender |
| L-K1b | Kargo hangarı | (−2620, 200) | 30 × 18 m, 10 m | 2.500 | Prosedürel |
| L-K1c | Fabrika bacaları ×2 (paylaşılan mesh) | (−2700, 300) çevresi | Ø 3 m, 22 m | 400 | Prosedürel |
| L-K2 | **Kalkış kulesi** (ahşap, spiral rampa, 3 platform, rüzgâr çorabı) | (−2920, 200) | 8 × 8 m, 30 m (tepe ~42 m mutlak) | 3.500 | Meshy + Blender |
| L-K3 | **Meclis** (yuvarlak amfi, dal örgüsü kubbe) | (−2670, −140) | Ø 28 m, 12 m | 4.000 | Meshy + Blender |
| L-K4 | Kuş deniz feneri (ince uzun, ahşap + sepet örgü) | (−2090, 330) | Ø 4 m, 20 m | 2.500 | Prosedürel |
| L-K5 | Liman: kargo deposu + 2 tekne | (−2150, −70) | 20 × 10 m | 2.000 | Prosedürel |
| L-K6 | Sazlık gözlem iskelesi | (−3180, −420) | 30 m iskele + 6 m kule | 800 | Prosedürel |
| L-I1 | **Saat kulesi** | (2710, 0) | 5 × 5 m, 24 m | 2.500 | Meshy + Blender |
| L-I2 | **Doğumevi** (iki katlı, avlulu) | (2870, −80) | 30 × 14 m, 11 m | 3.500 | Meshy + Blender |
| L-I3 | Okul (çan kuleli) | (2890, 330) | 28 × 12 m, 10 m | 3.000 | Prosedürel |
| L-I4 | İnsan deniz feneri + bekçi evi | (2190, 390) | Ø 5 m, 20 m | 2.000 | Prosedürel |
| L-I5 | **Yel değirmeni** (taş gövde, dönen kanat ayrı mesh) | (3310, −350) | Ø 6 m, 12 m + kanat Ø 14 m | 2.200 + 300 | Meshy + Blender |
| L-I6 | Rüzgâr gülleri ×5 (direk + dönen rotor) | sırt üstü (2450, 520) … (2930, 545), ~110 m arayla | 22 m göbek, rotor Ø 18 m | 120 + 280 | Prosedürel |
| L-I7 | Taş kemerli köprü ×3 (paylaşılan mesh, 2 uzunluk) | 2.3'teki köprü yerleri | 22–28 m | 1.500 | Prosedürel |
| L-I8 | Meydan çeşmesi | (2690, −30) | Ø 6 m | 600 | Prosedürel |
| L-I9 | Liman: rıhtım, dalgakıran, 3 tekne tipi | (2150, −50) | | 300–600 / tekne | Prosedürel |
| L-X1 | Eski fener (yıkık, K1) | (15, 2300) zirve | Ø 5 m, 18 m | 3.000 | Meshy + Blender |
| L-X2 | **Batık gemi** (K2) | (0, −2330) koy içi | 35 × 9 m | 4.500 | Meshy + Blender |
| L-X3 | Kaya kemer (K3) | (4440, 2115) | 30 m açıklık | 1.500 | Prosedürel |
| L-X4 | Göçmen kampı: çadır ×3 tip, kamp ateşi, sandık ve bavul yığınları, bayrak direği | (−4300, −2200) | | 300–500 / çadır | Prosedürel |

Hareketli öğeler (kemiksiz, yalnızca transform dönüşü, kodla): rüzgâr gülü rotorları, değirmen kanadı, fener ışık huzmesi (unlit koni), bayraklar (vertex shader dalgalanması), liman tekneleri (yavaş salınım, su yüksekliğini okur).

### 7.5 Bitki örtüsü, kaya ve prop kiti

| Grup | Varyant | LOD0 üçgen | Not |
|---|---|---|---|
| Yuvarlak yapraklı ağaç | 3 | 300–500 | Koru, park, bahçeler |
| Servi / kavak (ince uzun) | 2 | 150–250 | İnsan Adası yol kenarları, yön işareti |
| Çam | 2 | 250–400 | Koru tepesi, K1, adacıklar |
| Meyve / zeytin ağacı | 2 | 300 | Bahçeler, çiftlik |
| Söğüt | 1 | 600 | Nehir, sazlık, A5 |
| Sonbahar tonlu yuvarlak ağaç | 1 | 400 | Renk vurgusu (%10) |
| Çalı | 4 | 30–120 | |
| Kaya (kara) | 6 | 30–200 | |
| Saz / kamış tutamı | 3 | 40–80 | Sazlık, nehir |
| Çiçek tarhı | 3 | 40–100 | Bahçeler |
| Deniz kayası: küçük kayalık KK | 3 | 80–150 | Düz tepeli |
| Deniz kayası: büyük kayalık BK | 3 | 300–600 | Tepede düzlük, beyaz kuş izi şeritleri |
| Kıyı "diş" kayaları | 4 | 30–80 | Alçak uçuş engeli |
| Proplar: sokak feneri, bank, kuyu, pazar tezgâhı, tente, plaj şemsiyesi, sandal, kayık, ağ, varil, sandık, kargo bohçası, posta kutusu, çamaşır ipi, saksı, tabela, bayrak, rüzgâr çorabı, el arabası, saman balyası | ~24 | 12–250 | Tekrarlanan küçük dekor bütçesi |
| Ortam bulutları | 4 | 150–300 | 160–230 m, yavaş süzülür |

Ağaç sayısı hedefi: Kuş ~2.200 (koru ormanı yoğun), İnsan ~1.600, keşif + adacıklar ~300 → **~4.100 ağaç**, ~5.000 çalı/kaya/çiçek, ~2.500 prop.

---

## 8. Deniz ve dalgalar

### 8.1 Deniz ağı
- Kamerayı izleyen 3 halkalı ızgara (ızgara adımına yapışır, "yüzme" yok): iç 400 × 400 m, 4 m adım · orta 1.600 m'ye kadar 16 m · dış 5.000 m'ye kadar 64 m. Toplam ~50.000 üçgen. Halka sınırlarında dikiş yok (kenar köşeleri bir alt halkaya eşlenir).
- Opak, düz gölgeli (köşe başına normal yerine ekran türevi ile yüz normali). Saydamlık yok (ucuz ve sağlam). Sığ su hissi kıyı uzaklık alanından gelen renkle verilir.

### 8.2 Dalga formülü (shader ve C# aynı)
- `Su yüksekliği(x, z, t) = Σ Aᵢ · B(x,z) · sin(kᵢ · (dᵢ·(x,z)) − ωᵢ·t + φᵢ) + Set(x, z, t)`; yalnızca dikey (Gerstner'in yatay kayması yok, C# tam ve tek adımda hesaplar).
- 4 bileşen (açık denizde toplam tepe-çukur ≈ 1,0 m): λ = 48 / 31 / 19 / 11 m, A = 0,25 / 0,13 / 0,08 / 0,04 m, yönler BGB'den ±35° yayılım, ω derin su bağıntısından (λ 48 m → 8,7 m/s).
- **B(x,z) bölge çarpanı:** kıyı uzaklık alanından (SDF): kıyıdan 0–300 m → 0,3 (≈ 0,3 m dalga), 300–600 m → yumuşak geçiş, > 600 m → 1,0. Her kayalığın 25 m çevresi 0,4.
- **Büyük dalga setleri (S3):** yalnızca açık denizde (B = 1). λ 70 m, ek tepe-çukur en fazla +1,0 m (toplam ~2 m), 3 dalgalık grup, aynı bölgede 30–45 sn arayla; deterministik (zaman tohumlu), C# bilir. Uyarı: set gelmeden 3 sn önce tepesinde kabaran beyaz köpük çizgisi + alçak uğultu sesi (ses kancası).
- Zaman: shader `_Time` yerine C#'ın her kare gönderdiği `_StorkyZaman` (3.600 sn'de bir sarılır, sarılmada dalga sürekli kalacak şekilde ω'lar periyoda yuvarlanır). Böylece shader ve kod aynı dalgayı görür.
- Kod tarafı: `Storky.World.Su.Yukseklik(x, z)` (teknik tasarımdaki `Environment.WaterHeight` kancası buna bağlanır). SDF dokusu CPU'da da okunur (1.024 × 614 piksel, ~10 m/piksel, R16).
- **EditMode testi:** 200 rastgele noktada C# yüksekliği ile shader formülünün C#'a çevrilmiş kopyası aynı; açık denizde |h| ≤ 1,05 m (set dışında); kıyıda ≤ 0,35 m; zaman sarılmasında süreklilik.

### 8.3 Görünüş
- Renk: derin #1F6E8C → sığ #3FA7B5 → kıyı turkuaz #6CCBC4 (SDF ile). Dalga tepelerinde açık ton, çukurda koyu (yükseklikle).
- Köpük: kıyıda 4–8 m'lik nabız gibi gelip giden bant (SDF), kayalık çevresinde halka, tepe köpüğü yalnızca h > 0,45 m'de ve büyük dalga uyarısında.
- Güneş parıltısı: stilize, basamaklı (3 ton).
- Deniz tabanı: kıyıdan 250 m'ye kadar arazi mesh'inin devamı; derin deniz rengiyle sisle birleşir.

---

## 9. Konma noktaları, checkpoint ve katmanlar

### 9.1 "Konulabilir" katmanı önerisi (S4 · GDD hatırlatması)

| Katman | No | İçerik | Konma | Çarpma |
|---|---|---|---|---|
| `Arazi` | 8 | Ada arazisi, deniz tabanı, kumsal | Evet (normal.y > 0,8) | Hızlı temas = yanma |
| `Konulabilir` | 9 | Teras, platform, iniş güvertesi, kayalık tepesi, düz dam, köprü korkuluğu üstü, iskele | Evet | Aynı |
| `Yapi` | 10 | Duvar, eğimli çatı, gövde, direk, fener, kule | Hayır (yalnızca normal.y > 0,8 olan yüzü: düşük güvenle) | Dik çarpma = yanma, sıyırma serbest |
| `Water` | 4 (yerleşik) | Deniz ve nehir yüzeyi (tetik değil, yükseklik koddan) | Hayır | GDD 9 su kuralları |
| `Termik` | 11 | Termik tetik silindirleri | — | — |
| `Dekor` | 12 | Çiçek, çalı, küçük prop, bulut | — | Çarpışma yok |
| `Oyuncu` | 13 | Leylek | — | — |

`landableMask = Arazi | Konulabilir`. Checkpoint: bu maskede 1 sn hareketsiz kalmak (hareketli objeler sayılmaz: tekne, rotor). Eğimli kiremit çatılar `Yapi`dır (konulabilir değil); bu, İnsan Adası'nda inişi sokak ve bahçeye yönlendirir, Kuş Adası'nda teraslara. **Karar senin (S4).**

### 9.2 Adlandırılmış konma noktaları ve yedek checkpoint'ler

| Kod | Yer | Konum (X, Z) | Tür |
|---|---|---|---|
| KN-K01 | Kargo avlusu · **başlangıç** | (−2520, 140) | CheckpointMarker |
| KN-K02 | Kalkış kulesi tepesi | (−2920, 200), +30 m | Konulabilir |
| KN-K03 | Fabrika çatı terası | (−2740, 255) | Konulabilir |
| KN-K04 | Kuş Meydanı | (−2670, −140) | CheckpointMarker |
| KN-K05 | Koru tepesi açıklığı | (−3170, 60) | Konulabilir |
| KN-K06 | Güney bahçeleri ortak bahçe | (−2420, −360) | Konulabilir |
| KN-K07 | Uçurum burnu seyir terası | (−2300, 520) | Konulabilir |
| KN-K08 | Kuş deniz feneri balkonu | (−2090, 330) | Konulabilir |
| KN-K09 | Kuş limanı iskele ucu | (−2010, −70) | CheckpointMarker (ada girişi) |
| KN-K10 | Sazlık gözlem iskelesi | (−3180, −420) | Konulabilir |
| KN-K11 | Doğu kumsalı | (−1950, 40) | CheckpointMarker (ana geçiş girişi) |
| KN-I01 | Saat kulesi meydanı | (2710, −20) | CheckpointMarker |
| KN-I02 | Park | (2940, 110) | Konulabilir |
| KN-I03 | İnsan limanı iskele ucu | (1995, −70) | CheckpointMarker (ada girişi) |
| KN-I04 | İnsan deniz feneri | (2190, 390) | Konulabilir |
| KN-I05 | Rüzgâr gülleri sırtı | (2690, 515) | Konulabilir |
| KN-I06 | Okul bahçesi | (2890, 330) | Konulabilir |
| KN-I07 | Değirmen tarlası | (3310, −330) | Konulabilir |
| KN-I08 | Plaj | (2510, −500) | CheckpointMarker |
| KN-I09 | Doğumevi avlusu | (2870, −60) | Konulabilir |
| KN-I10 | Çarşı düz damları | (2910, −290) | Konulabilir |
| KN-I11 | Batı kumsalı (ana geçiş girişi) | (1930, 30) | CheckpointMarker |
| KN-X1 | K1 güney koyu / fener zirvesi | (−80, 2200) / (15, 2300) | CheckpointMarker / Konulabilir |
| KN-X2 | K2 koy plajı / gemi güvertesi | (0, −2215) / (0, −2330) | CheckpointMarker / Konulabilir |
| KN-X3 | K3 kanyon girişi | (4180, 2250) | CheckpointMarker |
| KN-X4 | K4 kamp düzlüğü | (−4300, −2200) | CheckpointMarker |
| A1–A5, KK-01…15, BK-01…11 | Bkz. 2.3–2.4 | | Konulabilir |

Ek olarak her Kuş evinin iniş platformu/terası ve her Kuş bahçesinin iniş güvertesi konulabilirdir (~280 + ~200 nokta).

---

## 10. Malzeme ve renk paleti

### 10.1 Tek materyal kuralı
- Bütün opak statik çevre (arazi, ev, simge, ağaç, kaya, prop): **`M_Dunya`** + **`Dunya_Palet.png`** (256 × 256, 16 × 16 hücre, hücre 16 px; Point filtre, mipmap yok, sıkıştırma yok). UV'ler hücre ortasına, kenardan 3 px pay.
- Ayrı shader gereken yüzeyler (MODEL_STANDARDI izin veriyor): deniz (`M_Deniz`), nehir (`M_Nehir`, aynı dalga kodunun sakin sürümü), gökyüzü (`M_Gok`), bulut ve termik bulutu (`M_Bulut`, unlit + yumuşak alt gölge), parçacıklar (`M_Parcacik`), fener huzmesi (`M_Huzme`, additive). Rüzgârda sallanan ağaç ve saz: `M_Dunya` ile aynı shader'ın `_RUZGAR` anahtar kelimeli sürümü (köşe renginin bir kanalı sallanma maskesi). **Çevrede toplam ≤ 8 materyal.**
- Köşe renkleri: R = ortam kapanması (köşe/saçak altı kararması, Blender'da hesaplanır), G = rüzgâr maskesi, B = boş.

### 10.2 Palet (başlangıç; Aşama 1'de karar sayfasında seçilir)

**Doğa**

| Hücre | Ad | Hex |
|---|---|---|
| D01 | Kum açık | #F2DDA4 |
| D02 | Kum ıslak | #D9BE84 |
| D03 | Çimen güneşli | #8DC66B |
| D04 | Çimen orta | #6FAF57 |
| D05 | Çimen koyu | #4E8F4A |
| D06 | Kuru çimen | #B9C46A |
| D07 | Toprak / patika | #B08A5E |
| D08 | Sürülmüş tarla | #9C6B43 |
| D09 | Buğday tarlası | #E3C266 |
| D10 | Kaya açık | #B7AFA3 |
| D11 | Kaya orta | #8E877E |
| D12 | Kaya koyu | #5F5A55 |
| D13 | Uçurum sıcak bant | #B07A5B |
| D14 | Yaprak açık | #5FA052 |
| D15 | Yaprak koyu | #3E7D45 |
| D16 | Yaprak sonbahar | #D9A441 |
| D17 | Çam | #2F6448 |
| D18 | Ağaç gövdesi | #7A5236 |
| D19 | Saz | #A9B85A |
| D20 | Saz başak | #C8A86B |
| D21–D24 | Çiçekler | #E86A6A · #F2C14E · #F5F1E8 · #B77FD1 |
| D25 | Kuş izi (kayalık) | #ECE8DF |

**Kuş Adası (ahşap, dal örgüsü, sıcak boyalar; çatılar altın-saz: havadan İnsan'ın kiremidinden ayrılır)**

| Hücre | Ad | Hex |
|---|---|---|
| K01 | Ahşap açık | #C98E5A |
| K02 | Ahşap orta | #9C6A3F |
| K03 | Ahşap koyu | #6B4428 |
| K04 | Dal örgüsü | #A07A4F |
| K05 | Saz çatı | #D8A953 |
| K06 | Saz çatı koyu | #B5853B |
| K07 | Ahşap pul çatı | #8A5A3C |
| K08 | Boya krem | #F1E3C4 |
| K09 | Boya şeftali | #F0B48A |
| K10 | Boya hardal | #E0B04A |
| K11 | Boya adaçayı | #A8C49A |
| K12 | Boya gök | #8FC1D4 |
| K13 | Fabrika lila | #B8A6E0 |
| K14 | Fabrika mor | #8E7CC3 |
| K15 | Fabrika bakır | #C8763F |
| K16 | Bebek pembesi (kurdele, bayrak) | #F29BB2 |

**İnsan Adası (taş, sıva, kiremit)**

| Hücre | Ad | Hex |
|---|---|---|
| I01 | Sıva beyaz | #F4EFE6 |
| I02 | Sıva krem | #EBD9B6 |
| I03 | Sıva toprak | #D9A77C |
| I04 | Sıva açık sarı | #F0D58C |
| I05 | Kiremit | #C4553A |
| I06 | Kiremit koyu | #9E3F2C |
| I07 | Kiremit eski | #B8684A |
| I08 | Taş temel | #A39B8F |
| I09 | Taş koyu | #77706A |
| I10 | Kaldırım | #C9C1B2 |
| I11 | Panjur mavi | #4F7FA8 |
| I12 | Panjur yeşil | #5E8C61 |
| I13 | Kapı kahve | #6E4A30 |
| I14 | Cam | #3B5568 |
| I15 | Metal koyu | #4A4F57 |
| I16 | Tente kırmızı / çizgili | #D9534F |

**Ortak:** beyaz #FFFFFF, siyahımsı #2B2B2B, ip/halat #CDB48A, kırmızı işaret (şamandıra) #D64545.

### 10.3 Işık ve atmosfer (gün döngüsü yok, sabit ikindi)
- Güneş: yükselme 48°, yön güneybatıdan (azimut 225°), renk #FFF1DC, URP yoğunluk 1,6. Yumuşak gölge.
- Ortam: gradyan, gök #9FCBEA, ufuk #E6D8C0, zemin #7E7A6A.
- Sis: üstel kare, renk #CFE3EE; 4 km'de ~%80 (öbür ana ada silüet olarak görünür), harita kenarında ek yoğunluk hacmi.
- Gökyüzü: prosedürel gradyan + güneş diski (doku yok).
- Post: Neutral tonemapping, hafif doygunluk (+10), bloom düşük (eşik 1,1, yoğunluk 0,15), hafif vinyet (0,15). SSAO **kapalı** (Yüksek kalitede açılabilir), opak doku kopyası **kapatılır** (şu an açık; gerektiren efekt yok).

---

## 11. Performans hedefleri

### 11.1 Hedef
- Donanım: Ryzen 3 1200 / Radeon RX 560 sınıfı, Windows, 1920 × 1080, "Orta" kalite. **180 FPS (5,56 ms).** (Bu dünya için iddialı; bkz. Riskler R1.)
- Kare bütçesi: GPU ≤ 4,5 ms · CPU ana iş parçacığı ≤ 3,5 ms · render iş parçacığı ≤ 3,0 ms.

### 11.2 Bütçeler (en kötü bakış: kasaba üstünde 60 m'de, iki adayı gösteren 110 m bakışı)

| Ölçü | Sınır |
|---|---|
| Görünen üçgen (gölge dahil) | ≤ 1,5 M (gölge geçişi ≤ 0,35 M) |
| SetPass çağrısı | ≤ 60 |
| Çizim (batch) | ≤ 800 (GPU Resident Drawer ile) |
| Çevre materyali | ≤ 8 |
| Çevre doku belleği | ≤ 16 MB |
| Çevre mesh belleği | ≤ 120 MB |
| Benzersiz mesh | ≤ 300 |
| Toplam örnek (instance) | ~22.000 (ev ~740, ağaç ~4.100, çalı/kaya/çiçek ~5.000, prop ~2.500, çit/yol modülleri ~9.000) |
| Parçacık | Termik başına ≤ 60, aynı anda ≤ 6 termik görünür |
| Fizik | Arazi parça başına MeshCollider (LOD0 kopyası), yapılar kutu + dışbükey, ağaç kapsül; küçük prop çarpışmasız |

### 11.3 Mesafe eşikleri (60° FOV, normal uçuş 13 m/s)

| Nesne | LOD0 | LOD1 | LOD2 | Sonra |
|---|---|---|---|---|
| Küçük prop, çiçek | < 60 m | < 120 m | — | gizli |
| Çalı, kara kayası | < 80 m | < 250 m | — | gizli |
| Ağaç | < 80 m | < 300 m | < 900 m (çapraz düzlem / küre) | uzak ada mesh'i |
| Ev | < 90 m | < 350 m | < 900 m | uzak ada mesh'i |
| Simge yapı | < 200 m | < 800 m | her mesafe | — |
| Arazi parçası (250 × 250 m) | < 400 m | < 900 m (16 m ızgara) | — | uzak ada mesh'i |

**Uzak ada mesh'i (HLOD):** her ana ada 250 × 250 m'lik hücrelere bölünür (Kuş 24, İnsan 24 hücre). Kameraya 900 m'den uzak hücre, ayrıntı yerine o hücrenin birleşik mesh'ini gösterir (arazi 32 m ızgara + çatı kütleleri + ağaç tepeleri, hücre başına ≤ 2.500 üçgen, palet renkleriyle). Geçişte LOD çapraz solması (zaten açık). Keşif adaları tek hücre.

### 11.4 Teknik ayarlar
- URP Forward+ (açık), SRP Batcher (açık), **GPU Resident Drawer: Instanced Drawing** (şu an kapalı → açılır), GPU occlusion culling denenir ve ölçülür.
- Gölge: mesafe 100 m, 2 kademe, 2048; uzak gölgeler köşe rengi AO ile taklit edilir.
- Kamera uzak düzlemi 5.000 m.
- Kalite katmanları: Düşük (gölge 60 m, LOD sapması 0,6, ağaç LOD2 600 m), Orta (yukarıdaki), Yüksek (gölge 150 m, SSAO, LOD sapması 1,5).

### 11.5 Ölçüm rotaları (her aşama sonunda, Game → Stats + Profiler)
- **M1** Kargo avlusu, yerde, fabrikaya bakış.
- **M2** Eski kasaba üstünde 40 m'de meydan çevresinde tur.
- **M3** Kuş Adası'nı ve ufukta İnsan Adası'nı gösteren 110 m bakış.
- **M4** Ana geçişte 2 m alçak deniz uçuşu (dalga ve köpük).
- **M5** Termik içinde (parçacık + bulut) yükselme.
Kayıt: ortalama FPS, en yavaş %1 kare süresi, görünen üçgen, batch, SetPass, bellek.

---

## 12. Üretim hattı ve araç seçimi

### 12.1 Tek veri kaynağı
`ArtSource/World/dunya.json`: adaların kıyı çokgenleri, yükseklik kontrol noktaları ve bölge platoları, yollar, nehir, köprüler, bölge çokgenleri ve ev sayıları, simge yapı yerleri, kayalıklar, termikler, konma noktaları, sınır. **Bu belgedeki bütün tablolar bu dosyaya girer.** Blender betikleri ve Unity Editor betiği aynı dosyayı okur; böylece bir koordinat bir yerde değişir.

### 12.2 Akış
1. **Şef** `dunya.json`'u yazar (bu plandan) ve Node ile üstten görünüm haritasını (`.orkestra/dalga-NN/harita.svg`) üretir.
2. **varlikci** başsız Blender (`blender -b --python`, Blender 5.2) betikleriyle (`ArtSource/World/betikler/*.py`, Blender'ın kendi Python'u; sistemde Python yok):
   - `arazi.py` → arazi parçaları (LOD0/LOD1/HLOD), deniz tabanı, `_COL`, kıyı SDF dokusu;
   - `kit_insan.py`, `kit_kus.py` → parametrik ev kitleri (renk varyantlı, LOD'lu, `_COL`'lu);
   - `dogal.py` → ağaç, çalı, kaya, saz, deniz kayalıkları;
   - `yerlesim.py` → ev, ağaç, çit, yol örneklerinin konumları (`yerlesim.json`): sokaklara hizalı, Poisson disk, yasak alanlar (nehir, meydan, yol, park, uçuş koridoru), arazi yüksekliğine oturtma, tohumlu ve tekrarlanabilir;
   - `onizleme.py` → oyun kamerası açılarından render'lar (karar paketi için).
   Çıktılar: `.blend` → `ArtSource/World/`, FBX → `UnityProject/Assets/_Game/Art/World/...`.
3. **kodcu** Unity tarafı: shader'lar, `Su` dalga kodu, LOD/HLOD hücre yöneticisi, gözlem ve süzülme kamerası, `Storky/Dünya/...` Editor menüleri (prefab üretimi, katmanlar, sahne kurulumu `dunya.json` + `yerlesim.json`'dan).
4. **Safa** menüye tıklar; sahneler kurulur.

### 12.3 Sahne düzeni
`Scenes/Dunya/Dunya_Ana.unity` (güneş, gök, sis, deniz, sınır, yöneticiler) + ek yüklenen `Ada_Kus.unity`, `Ada_Insan.unity`, `Deniz_Kayaliklar.unity` (adacıklar + kayalıklar + keşif adaları). Hepsi başlangıçta yüklenir (dünya küçük); ayrım çakışmasız çalışmak ve yeniden kurulum içindir. Sahneler her seferinde Editor menüsüyle sıfırdan kurulur (elle düzenleme gerekmez).

### 12.4 Araç seçimi ve gerekçe

| İş | Araç | Neden |
|---|---|---|
| Koordinat verisi, harita önizlemesi | Şef + Node | Tek kaynak; sistemde Node var, Python yok |
| Konsept görseller (ev, simge, renk havası) | **fal** (görsel modeli, ticari kullanım etiketli) | Gemini kota dışı; KARARLAR: Gemini başarısızsa fal |
| Arazi, kıyı, uçurum, deniz tabanı | **Blender başsız + Python** | Koordinata birebir, düz gölge, kredi yok, tekrarlanabilir. Unity Terrain düz gölgeli low poly görünümü ve keskin uçurumları iyi vermez |
| Ev kitleri (23 tip) | **Blender parametrik Python** | Modüler tutarlılık, kesin ölçek (mahya, kapı), renk varyantı bedava, 300–1.500 üçgende temiz topoloji. Meshy mimaride eğri duvar ve dağınık topoloji verir |
| Simge yapılar (8 tane) | **Meshy image-to-3D, Smart Topology (meshy-t2/t2.5), dokusuz, hedef üçgen** + Blender'da temizlik ve palet | Karmaşık, tekil biçimler; dokusuz ağ 5 kredi; krediler 12 Aralık'ta yanıyor. Kötü çıkarsa prosedürel yedek |
| Basit simge yapılar (fener, okul, köprü, rüzgâr gülü) | Blender parametrik | Geometrik biçimler, Meshy gereksiz |
| Ağaç, kaya, saz, prop | Blender prosedürel | Bütçe ve stil kontrolü; yedek: Quaternius (CC0) |
| Deniz, dünya, gök, bulut shader'ları | **kodcu**, el yazımı HLSL (URP 17) | Dalga formülünün C# ile birebir aynı olması; SRP Batcher ve GPU Resident Drawer uyumu |
| LOD, HLOD, sahne kurulum menüleri | kodcu (C#) | Unity Editor Safa'nın; kurulum tek tıklık menüyle |
| Ortam sesleri (deniz, termik rüzgârı, martı, değirmen) | fal (ElevenLabs SFX), isteğe bağlı | Aşama 6; yedek Freesound CC0 |
| Log ve Editor.log okuma | kesifci | Ucuz |
| Unity eklentisi / CLI / MCP | **Kullanılmaz** | Kural: yalnızca Safa açıkça isterse |
| Blender MCP (canlı) | Yalnızca bakış/inceleme gerekirse | Bağlantı daha önce koptu; ana yol başsız betik |

---

## 13. Aşamalar ve her aşamada ne göreceksin

Her aşama bir dalgadır (dal, PR, karar paketi). Varlık işi iki sefer kuralına uyar: konsept/seçim sayfası önce, üretim sonra.

| Aşama | Dalga | İş | Şeritler (en fazla 2 Claude) | Senin göreceğin | Senin işin |
|---|---|---|---|---|---|
| **0** | 05 | Bu plan | Şef | Bu belge | Onay + S1–S7 |
| **1** | 06 | Görsel dil ve veri: fal konseptleri (Kuş evi 4 yön, İnsan evi 3 yön, 8 simge yapı × 2, renk havası 3), palet PNG taslağı, `dunya.json`, üstten harita | Şef (veri) + varlikci (fal) | `karar.html`: konsept seçimi, palet seçimi, üstten harita (bütün koordinatlar, rotalar, termik halkaları) | 20–30 dk seçim |
| **2** | 07 | Arazi + deniz + atmosfer: 2 ana ada, 4 keşif, 5 adacık, 26 kayalık arazisi; deniz shader + dalga kodu + testler; gök, ışık, sis, sınır; gözlem/süzülme kamerası; **Meshy simge üretimi (12 Aralık'tan önce)** | A: varlikci (arazi, Meshy) · B: kodcu (shader, Su, kamera, menüler) | Blender render'ları; Unity'de `Storky/Dünya/Sahneyi kur` → boş ama renkli adalar, dalgalı deniz; serbest uçuş; ilk FPS | Menüye tık, 15 dk uçuş, 6 maddelik test |
| **3** | 08 | Ev kitleri ve yerleşim: 23 ev tipi, çit/yol/set/iskele modülleri; yollar, nehir, köprüler; ~740 ev yerleşimi | A: varlikci (kitler) · B: kodcu (prefab üretimi, `yerlesim.json` kurulumu, LOD) | Kit vitrini (her tip 3 açıdan + oyun kamerası açısı) ve Unity'de dolu kasabalar | Kit beğenisi (1 düzeltme turu), uçuş |
| **4** | 09 | Simge yapılar: Meshy ham çıktılarının temizliği ve palet eşlemesi, prosedürel simgeler, hareketli öğeler (rüzgâr gülleri, değirmen, fener huzmesi, tekneler) | A: varlikci · B: kodcu (hareket bileşenleri, yerleştirme) | Simge vitrin render'ları; Unity'de yön bulma testi (fener, saat kulesi, kalkış kulesi uzaktan görünüyor mu) | Seçim + uçuş |
| **5** | 10 | Doğa ve oynanış katmanı: ağaç/çalı/kaya/saz/prop yerleşimi, termik görselleri, konma noktası işaretleri, katmanlar ve çarpışmalar, HLOD, kalite katmanları, performans geçişi. (S1'de (b) seçildiyse leylek kontrolcüsü geri gelir.) | A: varlikci (doğa, HLOD mesh) · B: kodcu (HLOD yöneticisi, katman/çarpışma, termik prefab, ölçüm aracı) | Tam dünya; M1–M5 ölçüm tablosu | Uçuş testi, ölçüm |
| **6** | 11 | Cila: ışık ve post ayarı, büyük dalga uyarısı, kıyı köpüğü, bulutlar, ortam sesleri (isteğe bağlı), son ölçüm, belgeler | A: kodcu · B: varlikci (ses, son render'lar) | Önce/sonra görselleri, son ölçüm, teslim raporu | Son Play testi |

Her aşamanın sonunda: batchmode derleme ve EditMode testleri (S6), karar paketi, push → PR → squash merge (Şef), PR bağlantısıyla kısa bildirim.

---

## 14. Tahmini kredi ve süre

| Kalem | Tahmin |
|---|---|
| fal konsept görselleri (~40 görsel) | ~2,5 $ |
| fal ortam sesleri (isteğe bağlı, ~8 ses) | ~0,8 $ |
| **fal toplam** | **≤ 4 $** (bakiye ≈ 18,4 $) |
| Meshy simge yapılar: 8 yapı × ~2 deneme × 5 kredi (Smart Topology, dokusuz) | ~80 kredi |
| Meshy yedek: kötü çıkan 3–4 yapı için meshy-6/7.1 (20 kredi) + remesh (5) | ~100 kredi |
| **Meshy toplam** | **≤ 200 kredi** (bakiye ~830, 12 Aralık'ta sıfırlanıyor; varlık başına ≤ 60) |
| Claude | Aşama başına 2 Sonnet şeridi + Şef; kota dolarsa dalga durur, PANO'ya yazılır |
| Gemini | Kullanılmaz (kota dışı) |

| Aşama | Ajan süresi | Takvim (senin günlük ~45–60 dk'nla) |
|---|---|---|
| 1 | ~3 saat | 1 gün |
| 2 | ~6–8 saat | 2 gün |
| 3 | ~8–10 saat | 2–3 gün |
| 4 | ~5–6 saat | 1–2 gün |
| 5 | ~8 saat | 2 gün |
| 6 | ~4 saat | 1 gün |
| **Toplam** | **~35–40 saat** | **~9–11 gün** (Meshy üretimi en geç 11 Aralık) |

---

## 15. Riskler

| # | Risk | Etki | Önlem |
|---|---|---|---|
| R1 | RX 560'ta 180 FPS, ~740 ev + ~4.100 ağaçlık dünyada tutmayabilir | Yüksek | HLOD, GPU Resident Drawer, sert mesafe eşikleri, kalite katmanları; her aşamada M1–M5 ölçümü. Tutmazsa sayıyla raporlanır ve hedef (ör. 144 FPS) ya da yoğunluk kararını sana bırakırım |
| R2 | Meshy mimaride eğri duvar, dağınık topoloji | Orta | Yalnızca 8 tekil simgede; varlık başına ≤ 60 kredi; kötüyse prosedürel yedek |
| R3 | Meshy kredisi 12 Aralık'ta yanar | Orta | Meshy üretimi Aşama 2'de; ham çıktı `ArtSource/_Ham/`'a, temizlik sonra |
| R4 | Parametrik evler "programcı sanatı" gibi görünebilir | Yüksek | Önce konsept seçimi; varlikci Sonnet **high**; oyun kamerası açısından render incelemesi; 1 düzeltme turu; ikinci başarısızlıkta Opus'a yükseltme |
| R5 | Shader ile C# dalgasının kayması (zaman, hassasiyet) | Orta | Ortak zaman değişkeni, sarılma, EditMode testleri |
| R6 | Blender MCP bağlantısının kopması | Düşük | Ana yol başsız betikler |
| R7 | Sistemde Python yok | Düşük | Blender'ın Python'u + Node |
| R8 | Çatı çarpışmalarının görünüşle örtüşmemesi (konmada havada durma / gömülme) | Orta | Her ev tipi için `_COL` çatı mesh'i, test sahnesinde 23 tipin hepsine iniş kontrolü (S1'e bağlı) |
| R9 | Uzak ada geçişinde sıçrama | Orta | Çapraz solma, HLOD'un renk ortalaması; 13 m/s'de kayıt |
| R10 | Harita v1'in 650 m kuralını bozması | Çözüldü | Ara kayalıklar (2.4), onay S2 |
| R11 | Depo boyutu (çok FBX) | Düşük | Kit başına tek FBX, LFS; örnekler JSON'dan, mesh olarak çoğaltılmaz |
| R12 | Test oyuncusu olmadan konma ve termik kurallarının doğrulanamaması | Orta | S1; en azından süzülme kamerasıyla mesafe hissi |
| R13 | GPU Resident Drawer'ın RX 560/DX11'de beklenen kazancı vermemesi | Orta | Aşama 2'de açık/kapalı ölçüm; kapalıyken SRP Batcher + statik batching yedeği |

---

## 16. Alt ajan model ve effort seçimi

Kural: varsayılan Sonnet 5.5 · medium. Zor ve kritik işte Sonnet high, gerekirse Opus; basit arama ve log okumada Haiku (`kesifci`). Her çağrıda model ve effort çağrı metninde ve teslim raporunda yazılır.

| İş | Ajan | Model | Effort | Neden |
|---|---|---|---|---|
| `dunya.json`, sözleşme, birleştirme, inceleme | Şef | Opus 5.5 | high | Plan ve son denetim |
| Arazi betiği (kıyı, uçurum, kanyon, SDF, HLOD hücreleri) | varlikci | Sonnet 5.5 | **high** | Görünüşü ve oynanışı belirleyen, çok parametreli üretim |
| Ev kitleri (İnsan 13, Kuş 10) | varlikci | Sonnet 5.5 | **high** | Kalite gerektiren model; dünyanın görünüşü buna bağlı |
| Simge yapı temizliği (Meshy → bütçe → palet) | varlikci | Sonnet 5.5 | **high** | Topoloji ve silüet kararı |
| Prosedürel simgeler (fener, okul, köprü, rüzgâr gülü) | varlikci | Sonnet 5.5 | medium | Geometrik, kalıplı |
| Ağaç, kaya, saz, prop kiti | varlikci | Sonnet 5.5 | medium | Basit biçimler, çok varyant |
| Yerleşim algoritması (`yerlesim.py`) | varlikci | Sonnet 5.5 | **high** | Sokak hizası, yasak alanlar, yoğunluk kuralları |
| fal konsept üretimi, render önizlemeleri, FBX dışa aktarma | varlikci | Sonnet 5.5 | medium | Rutin |
| Ortam sesleri | varlikci | Sonnet 5.5 | medium | Rutin |
| Deniz shader + `Su` dalga kodu + EditMode testleri | kodcu | Sonnet 5.5 | **high** | Kritik: shader/C# eşleşmesi, performans |
| `M_Dunya` shader'ı (palet, köşe AO, rüzgâr, DOTS instancing) | kodcu | Sonnet 5.5 | **high** | GPU Resident Drawer uyumu |
| HLOD hücre yöneticisi, LOD kurulumu | kodcu | Sonnet 5.5 | **high** | Performansın ana kaldıracı |
| `Storky/Dünya/...` Editor menüleri, katmanlar, prefab üretimi | kodcu | Sonnet 5.5 | medium | Kalıplı Editor kodu |
| Gözlem ve süzülme kamerası | kodcu | Sonnet 5.5 | medium | Basit |
| Hareketli öğeler (rotor, kanat, tekne salınımı) | kodcu | Sonnet 5.5 | medium | Basit |
| Editor.log, batchmode log ve test sonucu özetleme; dosya bulma | kesifci | Haiku | — | Ucuz okuma |
| İki kez başarısız olan ev kiti veya shader hatası | ilgili ajan | **Opus 5.5** | high | Yalnızca yükseltme; varsayılan değil |

Bu belge yazılırken alt ajan kullanılmadı (planlama Şef'in işi).

---

## 17. Bu belgenin dışında kalanlar

Görevler ve parkurlar, parkur checkpoint'leri, K3 rüzgâr halkaları, hava akıntıları (rafta), NPC'ler, iç mekânlar, kargo nesneleri, leylek kontrolcüsü (S1'e bağlı), ana menü, hızlı yolculuk (reddedildi).
