> TASLAK: Bu dosyadaki maddeler fikir taslağıdır, kesinleşmiş karar değildir. Kesin kaynak docs/Storky_GDD.pdf'tir; taslaklar Safa onayladıkça GDD'ye işlenir.

# GDD önerileri

> GDD (docs/Storky_GDD.pdf) salt okunurdur. Ajanlar çelişki veya önerileri buraya yazar; kararı Safa verir ve GDD'yi kendisi günceller.
> Başlıklar GDD ile aynı sıradadır. Önerisi olmayan başlıklar boş bırakılmıştır.
> **[Safa onayladı]** = Safa ile konuşulup kararlaştırıldı, GDD'ye işlenmeyi bekliyor.
> **[GDD'den farklı]** = GDD'deki mevcut metinle çelişiyor; GDD güncellenene kadar bu öneri geçerlidir.
> Sayısal değerler başlangıç değerleridir; Safa'nın Play testinden sonra ayarlanır.

Son güncelleme: 29.11.2026 (dünya, mekanik, termik, uçuş fiziği ve denge oturumu; leylek animasyon listesi ve kargo taşıma)

> **Ajanlar için:** Bu dosya 28–29.11.2026'da Safa ile kararlaştırılan oyun tasarımının tek kaynağıdır. Leylek kontrolcüsü, kamera, yeni sahneler ve level design bu dosyaya göre yapılır. GDD ile çeliştiği yerlerde bu dosya geçerlidir. "Reddedilen fikirler" bölümündekileri yeniden önerme.

---

## Oyunun genel tanımı

- **[Safa onayladı] [GDD'den farklı]** "Uçuş yaklaşımı" satırı: Superflight benzeri fizik ve Air Roll kalır; **dalış ayrı bir hareket olarak kaldırıldı** (bkz. 5).

## 1. Vizyon ve oyun döngüsü

- **[Safa onayladı] [GDD'den farklı]** Temel oynanıştaki uçuş listesi: "kanat çırpma, süzülme, fren ve Air Roll". Dalış çıkarıldı.
- **[Safa onayladı]** Taşınan şey her zaman bebek değildir; genel ad **kargo**. Kundakta bebek, kargo türlerinden biridir.
- **[Safa onayladı]** **Kargo gagada taşınır** (ayakta değil). Gerekçe: arkadan ve yukarıdan bakan kamerada görünür, bacaklar iniş/fren/yürüme için boş kalır, tanıdık leylek imgesi. Her kargo türünün gagayla tutulacak bir tutma yeri vardır (bohça düğümü, sepet sapı, paket ipi).
- **[Safa onayladı]** Kargolu görevler parkur içindedir; görev başlangıcında ve bitişinde siyah ekran geçişi olur. Bu yüzden kargo alma ve bırakma animasyonu yapılmaz.

## 2. Hikâye ve terfi yarışı

## 3. Dünya ve adalar

**Ölçek ve yerleşim [Safa onayladı]**

- 1 Unity birimi = 1 m.
- Leylek: boy ~1,1 m, kanat açıklığı ~2,0 m.
- Bacaya konma bir oyun hedefi değildir.
- Ana adalar ~1.500 × 1.200 m, dikdörtgen değil, organik kıyılı. Kuş Adası batıda, İnsan Adası doğuda.
- İki ana ada arasında ~3,9 km deniz. Dünya alanı ~10 × 6 km.
- Ana adalar arasında ~650 m arayla 5 konma adacığı.
- 4 keşif adası (~300 × 240 m): Fener Kayalığı (kuzey), Batık Gemi Koyu (güney), Termik Kanyonu (kuzeydoğu), Göçmen Kampı (güneybatı).
- **[Safa onayladı]** Denizde iki tür kayalık, ikisi de harita geneline seyrek dağılmış:
  - **Büyük kayalıklar:** üstünde termik var (bkz. 6). Konulabilir.
  - **Küçük kayalıklar:** yalnızca konmak için. Konunca stamina dolar.
  - Kayalıklar ve dalgalar, denizde alçak uçuşun engelleri ve meydan okumalarıdır.
- Kaynak harita (düzenlenebilir, Inkscape katmanlı): `Desktop\CLAUDEsetup\Storky_Dunya_Haritasi.svg`. Repoda değil.

**Yoğunluk [Safa onayladı]**

- Adaların çoğu yerleşimdir: Kuş Adası ~%60, İnsan Adası ~%70.
- Oyun yoğunluğu hektar başına ~5–8 yapı (gerçek kasabanın yaklaşık yarısı). Evler havadan okunur ve aralarına konulabilir.
- Nehir, park, meydanlar ve ana caddeler binasız kalır. Bunlar uçuş koridoru ve yön bulma çizgisidir.
- Üretim modüler kit ve GPU instancing ile yapılır (İnsan Adası için 12–15 ev tipi + simge yapılar).

**Kuş Adası: leylek kasabası, havadan yaşanan ada [Safa onayladı]**

- Leylekler (ve diğer kuşlar) insanlar gibi konuşur ve **müstakil evlerde, bahçeli** yaşar. Yuva yok.
- ~250–300 müstakil ev + bahçe.
- Mimari: giriş çatı terası, üst kat balkonu ve iniş platformundan; evler uzun, ince, sivri ve geniş saçaklı çatılı. Bahçeler geniş ve açık, aynı zamanda iniş alanı. Ahşap, dal örgüsü detaylar, sıcak renkler.
- Az yol: leylekler uçarak dolaşır.
- Bölgeler:
  - **Fabrika kompleksi (Bebek Üretim ve Kargo A.Ş.):** görev merkezi.
  - **Kargo avlusu:** başlangıç noktası.
  - **Kalkış kulesi:** yüksekten kalkış.
  - **Kuş Meydanı · Meclis:** hikâye ve diyalog sahneleri.
  - **Koru mahallesi:** kolay alıştırma teslimatları, konma noktaları.
  - **Uçurum evleri:** termik, zor iniş.
  - **Güney bahçeleri.**
  - **Liman.**
  - **Deniz feneri:** uzaktan yön işareti.
  - **Sazlık:** görsel; ileride koleksiyon eşyası olabilir.

**İnsan Adası: yoğun, sokaklarla yaşanan ada [Safa onayladı]**

- ~400–500 bina.
- Mimari: basık, 1–2 katlı, kiremit çatılı. Giriş zemindeki kapıdan. Çitli küçük bahçeler. Taş, sıva, kiremit.
- Sık sokak ağı.
- Bölgeler:
  - **Eski kasaba (Saat kulesi · Meydan):** ana simge yapı, en yoğun teslimat bölgesi.
  - **Doğumevi:** hikâye teslimatları.
  - **Mahalleler:** Teras, Kuzey (Okul), Bahçeli (kolay), Güney, Liman.
  - **Çarşı · Pazar:** kalabalık, dar, zor teslimat.
  - **Park:** konma ve dinlenme.
  - **Nehir ve 3 köprü:** uçuş koridoru, adres tarifi.
  - **Kuzey tepe, rüzgâr gülleri, termik:** yükseklik kazanma, kuzey işareti.
  - **Çiftlik ve değirmen:** seyrek, kolay teslimat.
  - **Liman ve fener.**
  - **Plaj:** görsel.

**Bebek fabrikası insanlardan gizlidir:** Kuş Adası'nın insan yapılarına benzemeyen mimarisi bu sırrı görsel olarak da destekler.

## 4. Görevler ve sosyal ilişkiler

- **[Safa onayladı]** Önce açık dünya mantığı kurulacak. Görev parkurları ve parkur checkpoint'leri sonraki aşamada konuşulacak.
- **[Rafta]** Hava akıntıları (aşağıda 6. bölüm) açık dünyadan çıkarıldı, parkur görevlerinde kullanılmak üzere bekliyor.
- **[Safa onayladı]** Air Roll'un asıl yoğun kullanımı parkurlarda. Açık dünyadaki kullanımı keskin dönüş (bkz. 5).

## 5. Uçuş fiziği ve Air Roll

- **[Safa onayladı] [GDD'den farklı]** **Dalış yok.** Ayrı bir tuş ya da hareket olarak kaldırıldı. Burnu aşağı vermenin yüksekliği hıza çevirmesi uçuş fiziğinin doğal sonucu olarak kalır. Yükselişte hız yüksekliğe dönüşür.
- **[Safa onayladı]** **Süzülme varsayılan durumdur.** Kanat çırpılmadığı ve fren yapılmadığı sürece, Air Roll sırasında da süzülme devam eder.
- **[Safa onayladı]** **Otomatik süzülme açısı:** sol çubuk bırakıldığında leylek burnunu kendiliğinden hafifçe aşağıda tutar ve **~13 m/s'de** en verimli açıyla süzülür (saniyede ~1,1 m alçalma, 1 m yükseklik başına ~12 m yol). "Normal uçuş hızı" budur.
  - Çubuk ileri: burun aşağı, yer çekimiyle hızlanılır, daha hızlı alçalınır (en fazla ~25 m/s).
  - Çubuk geri: burun yukarı, hız yüksekliğe çevrilir, yavaşlanır.
  - Çubuk bırakılınca leylek yumuşakça 13 m/s'lik süzülmeye döner; dalıştan sonra kendi kendine inip çıkarak dalgalanmaz.
  - İleri hız kazandıran tek tuş R2'dir.
- **[Safa onayladı]** **Enerji modeli (uçuş fiziğinin temel kuralı):**
  - Toplam enerji E = ½·v² + g·h. Burnu aşağı vermek yüksekliği hıza, kaldırmak hızı yüksekliğe çevirir (14 → 25 m/s için ~21,9 m).
  - Hava direnci ayrı bir ayar değildir; aşağıdaki alçalma eğrisinin içindedir. Saniyedeki enerji kaybı = g × alçalma hızı(v).
  - Hiçbir hareket "bedava hız" eklemez. Enerji yalnızca termik, yer etkisi ve stamina (A, R2) ile kazanılır.
  - **Test:** EditMode testi, dalıp çıkan (pompalayan) leyleğin düz süzülen leylekten daha verimli olamayacağını doğrular.
- **[Safa onayladı]** **Alçalma eğrisi** (burun düz, kanat çırpmadan; başlangıç değerleri):

| İleri hız | Alçalma hızı | 1 m yükseklik başına yol |
|---|---|---|
| 0 m/s | ~3,0 m/s | — |
| 6 m/s | ~2,0 m/s | ~3 m |
| 9 m/s | ~1,4 m/s | ~6 m |
| 12–14 m/s | ~1,0–1,2 m/s | ~12 m (en verimli) |
| 18 m/s | ~1,5 m/s | ~12 m |
| 25 m/s | ~2,5 m/s | ~10 m |

  - Gerekçe (simülasyon): hızlıyken alçalma artınca dalıp çıkmak düz süzülmeden kötüdür (1 m başına 9,0 m'ye karşı 11,8 m), oyuncu pompalamaya itilmez. Hızlıyken alçalma azalsaydı pompalamak en iyi oynanış olurdu ve deniz geçişi 4 kat kolaylaşırdı.
- **[Safa onayladı]** **Kanat çırpma (A): yalnızca yükseklik.**
  - Havadayken A'ya her basış tek, derin ve ağır bir vuruştur (~0,8–1,0 sn). Vuruş bitmeden yenisi başlamaz.
  - Her vuruş ~4 m yükseklik verir, ileri hızı değiştirmez. Kuvvet aşağı vuruş boyunca animasyonla senkron uygulanır.
- **[Safa onayladı]** **İleri itme (havada R2, basılı tutma).**
  - Düzenli, sığ kanat çırpma. Kanat uçları pervane gibi ileri iter.
  - Hızı en fazla ~18 m/s'ye çıkarır. Stamina saniye başına harcanır.
  - L2 ve R2 aynı anda basılırsa fren kazanır.
- **[Safa onayladı]** **Hız tavanları:** R2 ile ~18 m/s, yer etkisiyle ~22 m/s, burun aşağı ~25 m/s.
- **[Safa onayladı]** L2 ve R2 dijital çalışır (basılı ya da değil); tetiğin ne kadar basıldığı önemli değildir.
- **[Safa onayladı]** **Fren (L2, basılı tutma):**
  - Kademeli yavaşlama, anlık durma değil. **Hızı sıfıra kadar düşürebilir.**
  - Yavaşladıkça alçalma eğrisine göre daha hızlı alçalınır (sıfır hızda ~3 m/s). Yani frenlemek süzülmeye göre daha hızlı alçaltır.
  - Görüntü: gövde dikleşir, bacaklar aşağı iner, kuyruk yelpaze gibi açılır, kanatlar kavislenir.
  - Konma noktasına yakınken otomatik ters kanat çırpma ve yumuşak iniş.
  - **Stamina harcamaz.** (Fren zaten hız ve yükseklik kaybettirir; staminası biten oyuncu yine de frenleyip konabilmelidir.)
  - Yavaşlama: ~5 m/s² (14 → 10 m/s: 0,8 sn; 14 → 0: ~3 sn).
- **[Safa onayladı]** **Yavaş uçuş, L2 basılıyken ve basılı değilken:**
  - **L2 basılı:** fren pozu hızla birlikte kademeli olarak **paraşüt pozuna** karışır: gövde dik, kanatlar geniş ve çanak gibi açık, bacaklar aşağıda, kuyruk açık. Sıfır hızda leylek dik durarak ~3 m/s yavaşça çöker; sol çubukla yavaşça döner, R2 ile hızlanır, A ile yükselir.
  - **L2 basılı değil:** hız ~6 m/s altına düşerse **burun kendiliğinden düşer** (stall toparlanması), leylek biraz yükseklik kaybedip ~10 m/s süzülme hızına döner. Fren yapılmadan havada durulamaz.
  - Kontroller 9 m/s altında ağırlaşır. Affedici olmalı.
  - Termikte ayrı bir kural yoktur: termiğin itmesi (~5 m/s) sıfır hızdaki çöküşten (~3 m/s) güçlü olduğu için, L2 ile durulunca leylek paraşüt pozunda yerinde yükselir (net ~2 m/s).
- **[Safa onayladı]** **Air Roll (Rocket League tarzı, elle kontrol):**
  - L1 basılı tutulunca leylek sola, R1 basılı tutulunca sağa yatar (~180°/sn; 45°'ye ~0,25 sn). En fazla 45°, ters dönme yok.
  - Tuş bırakılınca leylek **o anki yatış açısında kalır.** Düzelmek için ters yöne roll yapılır.
  - **Mıknatıs:** yatış 5° veya altında kalırsa, 1 sn sonra leylek kendiliğinden ~0,3 sn'de düz konuma oturur.
  - **Yatış dönüş yaratır:** dönüş hızı yatış açısıyla orantılıdır; 45°'de ~90°/sn (tam tur ~4 sn, 13 m/s'de dönüş çapı ~16 m). Yatık kalındıkça leylek dönmeye devam eder.
  - Sol çubuk tek başına en fazla ~45°/sn döndürür; çubuk ve roll aynı yöne en fazla ~90°/sn eder. **Ters yöne çubuk**, yatık kalırken dönüşü azaltır: yatık ama düz uçarak dar aralıklardan geçmek için.
  - Çubukla dönerken leylek modeli görsel olarak hafifçe (~20°) yana eğilir; bu yalnızca animasyondur, roll açısını değiştirmez.
  - Air Roll ek alçalma getirmez ve her hızda kullanılabilir (beceri gerektirdiği için bedava sayılmaz).
  - Termik uyumu: 45°'deki ~16 m'lik dönüş çapı, 5–20 m'lik termiklerin içinde daire çizmeye uygundur.
  - **Dönüş hızları (başlangıç):** çubuk yukarı/aşağı (burun) ~60°/sn; çubuk sağ/sol ~45°/sn; L1/R1 ile 45° yatıkken ~90°/sn. Bisiklet gibi: yana yatmak, çubuğa dokunmasan da o tarafa döndürür.
  - **Tuşların anlamı yatışla asla değişmez.** **Kontroller dünyaya göredir, leyleğin gövdesine göre değil:** yatıkken de çubuk geri = gaga gökyüzüne doğru kalkar (tırmanış), çubuk ileri = yere doğru iner; çubuk sola/sağa = dünyaya göre sola/sağa döner. Dönüşü yatışın kendisi yapar. (Uçak tarzı gövdeye göre kontrol kullanılmaz: 45°'de çubuğu çekmek dönüşü sıkılaştırır, yarım yatan kamerayla ekran yönleri karışırdı.)
  - Kamera: leyleğin arkasında, uçuş yönüne kilitli; yatışın yarısı kadar yatar (ayar 0°–45°); asla ters dönmez. Ekranda yukarı her zaman gökyüzü, çubuk yukarı/aşağı her zaman ekranda yukarı/aşağıdır.
- **[Safa onayladı: Seçenek A]** **Yer etkisi:** zemine ya da suya ~2 m'den yakın uçarken (yalnızca su ve düz açık alanlar: plaj, tarla, nehir, meydan). Riskleri: dalgalar, kayalıklar, temas.
  - Sorun: yer etkisi gerçekten hız *kazandırırsa*, suyun 1,5 m üstünde hiç stamina harcamadan bütün deniz geçilebilir; adacık ve stamina dengesi anlamsızlaşır.
  - Seçenek A (Opus önerisi): yer etkisi hız kaybını **%60 azaltır**, ama net hız kazandırmaz. Yüksekten dalıp alçağa inen leylek hızını çok uzun süre korur. 650 m'lik atlama ~89 yerine ~36 stamina.
  - (Reddedilen seçenek B: net hız kazancı; usta oyuncu denizi bedava geçerdi.)
  - Hız tavanı ~22 m/s yalnızca dalıştan gelen hızın yer etkisinde korunması için geçerlidir.

## 6. Stamina ve hava akımları

- **[Safa onayladı]** Yerden kalkış ve fren stamina harcamaz. Havada yalnızca A ve R2 stamina harcar.
- **[Safa onayladı]** **Stamina dengesi** (başlangıç değerleri):
  - Ortak birim: 1 stamina = 6 J/kg ≈ 0,6 m yükseklik. A ve R2 verdikleri enerji başına aynı staminayı harcar, yoksa biri diğerinin ucuz yolu olur. Ayar yapılırsa bu oran korunur.
  - A: vuruş başına **7** stamina (~4 m, ~39 J/kg).
  - R2: saniye başına **5** stamina (~30 J/kg/sn). 14 → 18 m/s hızlanma ~3,5 sn ve ~18 stamina.
  - Havuz: **120**. Dolu havuz ≈ 17 vuruş (~70 m) ya da ~24 sn R2.
  - Deniz kontrolü: 650 m'lik adacık atlaması ~50 sn sürer ve ~55 m yükseklik gerektirir. Kalkış 6 m'yi bedava verir; kalan ~49 m ~80 stamina tutar; yolda süzülme dolumu ~25 stamina geri verir. **Dolu bir çubuk ≈ bir adacık atlaması**, ~%40 pay ile. Kayalık termikleri bunu ucuzlatır.
- **[GDD ile uyumlu]** Konunca stamina dolar. Süzülürken çok yavaş dolar.
- **[Safa onayladı]** Dolum hızları: konunca **2 sn'de tam**; süzülürken **0,5 / sn** (dolu havuz ~4 dk); termikte **20 / sn** (~6 sn). %25'in altında düşük stamina sesi ve göstergede yanıp sönme.
- **[Safa onayladı] [GDD'den farklı]** **Termik içindeyken stamina dolar** (GDD'de "yükselen hava akımı stamina doldurmaz" yazıyor).
- **[Safa onayladı]** Genel rüzgâr sistemi yok. Gün döngüsü yok.
- **[Safa onayladı]** **Dünya sınırları:**
  - Yükseklik tavanı: 120 m'den sonra A'nın verdiği yükseklik azalır, 150 m'de sıfırlanır. Termikler 120 m'yi geçmez.
  - Harita kenarı: adalardan ~1 km uzakta yavaşça yoğunlaşan sis; leylek sisin içinde nazikçe geri çevrilir. Görünmez duvar yok.
- **[Safa onayladı]** **Termikler** (Zelda: Breath of the Wild'daki yukarı hava akımları gibi):
  - Biçim: dikey silindir, **çapı 5–20 m**. Adalarda ve denizdeki bazı büyük kayalıkların üstünde olur, açık denizde olmaz.
  - Etki: içindeyken leylek yavaş ve yumuşak şekilde termiğin tepesine kadar yükselir (asılı kalırken net ~2 m/s, başlangıç değeri). Güçlü bir fırlatma değildir. İtme son ~10 m'de söner, tepede dengelenir.
  - Kullanım: içeri girip L2 ile frenlenir, paraşüt pozunda yerinde yükselinir (merkez itmesi ~5 m/s, sıfır hızdaki çöküş ~3 m/s). Daire çizmek gerekmez; düz geçerek de kısa süre yararlanılır.
  - İçindeyken stamina dolar. Termik aynı zamanda **checkpoint**'tir (bkz. 9).
  - Güç: merkezde ~5 m/s, kenara doğru ~3 m/s'ye düşer (kenarda frenle durunca leylek ne yükselir ne alçalır; merkezde net ~2 m/s yükselir). İtme son ~10 m'de söner.
  - Yükseklik: aşırı kolaylık sağlamayacak kadar. Başlangıç değerleri: kayalık termikleri ~40 m (≈ 470 m süzülme menzili), adaların küçük termikleri ~50 m, adaların ana termiği ~90 m (≈ 1 km süzülme menzili).
  - Level design kuralı: bir kayalık termiğinin tepesinden bir sonraki konma noktasına, süzülme + en fazla yarım stamina ile ulaşılabilmelidir.
  - Her ana adanın bir **ana termiği** olur (Kuş Adası: Uçurum evleri; İnsan Adası: Kuzey tepe) ve birkaç küçük termik (öneri: fabrika çatısı, saat kulesi meydanı, çiftlik tarlaları, plaj).
  - Kesin yerleşim genel dünya tasarımına girildiğinde kararlaştırılır.
  - Görünüş: tepesinde uzaktan görünen küçük low poly bir bulut, sütun içinde spiral çizerek yükselen tüy, yaprak ve toz parçacıkları, hafif ısı dalgalanması, içeri girince yumuşak yükselen rüzgâr sesi.
  - Termikler hep açıktır ve sabit durur. Level design için ayarlanabilir bir "Termik" prefab'ı (çap, yükseklik, güç).
- **[Safa onayladı]** **Kara ve deniz farkı:**
  - Karada termikler sık, denizde yalnızca bazı büyük kayalıkların üstünde.
  - Deniz üstünde ilerlemenin yolları: kayalık ve adacıklara konarak ya da kayalık termiklerinde asılı kalarak stamina toplamak, yer etkisiyle alçaktan hız kazanmak.
  - Hesap: 14 m/s süzülmede saniyede ~1,2 m alçalma, yani 1 m yükseklik ~12 m ileri mesafe. 650 m'lik bir atlama için ~55 m yükseklik gerekir.
- **[Rafta]** **Hava akıntıları** (adalar arasında, içine girince ileri iten görünür hava şeritleri): açık dünyadan çıkarıldı, parkur sistemi için bekliyor.
- **[Safa onayladı]** **Dalgalar:**
  - Low poly deniz shader'ı (köşe noktaları zamanla oynar). Aynı dalga formülü kodda da çalışır, oyun su yüksekliğini bilir.
  - Dalga yüksekliği bölge bazlı: ada çevresinde sakin (~0,3 m), açık denizde ~1 m.
  - Alçak uçuşta dalga tepeleri engeldir.
  - **Yaklaşan büyük dalga önceden gösterilir** (yöntem açık konu: kabaran köpük çizgisi, ses ipucu vb.).
  - Dalga kaldırması yok.

## 7. Kontroller ve kamera

**Gamepad eşlemesi [Safa onayladı]**

| Tuş (PS / Xbox) | Yerde | Havada |
|---|---|---|
| Sol çubuk | Yürüme | Pitch ve dönüş |
| Sağ çubuk | Serbest kamera | Kısa süreli etrafa bakma, bırakınca geri döner |
| X / A | Zıplama | Zıplamadan sonra ilk basış kalkış; sonraki her basış bir kanat vuruşu (yalnızca yükseklik); düşerken kanat açma |
| R2 | Basılı tutunca koşma | Basılı tutunca ileri itme (stamina harcar) |
| L2 | (Boş) | Fren (basılı tutma) |
| L1 / R1 | (Boş) | Air Roll sola / sağa, en fazla 45° |
| □ / X | Etkileşim | (Yok) |

- Klavye/fare eşlemesi (öneri): W/S pitch (yerde ileri/geri), A/D dönüş, Q/E Air Roll, Space = A, Sol Shift = R2 (koşma/itme), sağ fare tuşu = fren, F = etkileşim, fare = kamera.
- Ayarlar: "Y eksenini ters çevir" seçeneği.

**Kamera**

- **[Safa onayladı]** Yerde serbest yörünge kamerası.
- **[Safa onayladı]** Havada **sert takip:** kamera leyleğin yönüne ve dönüşüne kilitlenir. Kalkışta ~0,5 sn yumuşak geçiş.
- **[Safa onayladı]** Air Roll'da kameranın kendi yatışı: varsayılan olarak leyleğin yatışının yarısı (45° roll için ~22°). **Ayarlar menüsünde 0°–45° arası kaydırıcı** (0° = ufuk sabit, Rocket League gibi; 45° = leylekle birlikte tam yatış). Kamera işine geçildiğinde yapılacak.
- **[Safa onayladı]** Hız hissi: hız arttıkça görüş açısı (FOV) genişler, kamera biraz geride kalır.

## 8. Yerde hareket ve arayüz

- **[Safa onayladı]** Yerde: durma, yürüme, R2 basılıyken koşma, A ile zıplama. Etkileşim yalnızca yerdeyken.
- **[Safa onayladı]** **Kalkış ve animasyon akışı:**
  1. Yerde Idle, Walk, Run: hıza göre tek bir blend tree.
  2. A → Jump_Start (~0,1 sn: çömelme, boyun öne, kanatlar yarı açık) → Jump_Air.
  3. Tekrar A basılmazsa: Jump_Fall → Land_Soft.
  4. Havadayken A → Takeoff (~0,6 sn): 2–3 güçlü vuruş, bacaklar geriye toplanır, gövde yataylaşır. Ardından uçuş blend tree'si (pitch ve roll'a göre).
  5. Kalkış sonucu (bedava): duruştan ~6 m yükseklik ve ~9 m/s; koşarak (R2 basılı) ~4 m ve ~12 m/s. İkisi de stall eşiğinin üstünde, leylek doğrudan süzülmeye geçer.
  6. Çatıdan düşerken A kanat açar.
  7. İniş: L2 → Brake pozu → Land (son ters çırpma) → hıza göre Idle ya da Run.
- Teknik not: hareketi fizik sürer (root motion kapalı). Flap ve Brake ayrı Animator katmanları; vuruş kuvveti animasyon olayıyla senkron.
- **[Safa onayladı]** **Leylek animasyon listesi (24):**
  - Yerde (8): Idle, Walk, Run (hıza göre tek blend tree), Jump_Start (~0,1 sn), Jump_Air, Jump_Fall, Land_Soft, Interact.
  - Kalkış ve uçuş (11): Takeoff (~0,6 sn), Glide, Glide_PitchUp, Glide_PitchDown, Lean_Left, Lean_Right (çubukla dönüşte ~20° görsel eğilme), Flap (~0,8–1,0 sn, kuvvet animasyon olayıyla), Thrust (R2, döngü), Brake, Parachute (termikte asılı kalma da bu poz), WingOpen (düşerken A).
  - İniş ve başarısızlık (3): Land (son ters çırpma), WaterSkim (~0,4 sn), Crash (~1 sn, komik kapaklanma).
  - Ek (2): Talk (konuşurken gaga ve baş), Idle_Variant (uzun beklemede tüy düzeltme vb.).
  - Katman: **Carry** (gaga kapalı kargoyu tutar, boyun hafif aşağıda). Bütün animasyonların üstüne biner; kargolu ayrı animasyon seti yapılmaz. Kargonun sallanması animasyonla değil fizikle (eklem) yapılır.
  - Kargo taşırken konuşmada gaga açılmaz; baş hareketi ve boğuk, komik ses kullanılır (varsayılan).
  - Air Roll için ayrı animasyon yok: ±45° yatışı kod gövdeyi döndürerek yapar.
  - Stall için ayrı animasyon yok: burun düşüşü pitch pozlarıyla gösterilir.

## 9. Başarısızlık ve kayıt

- **[Safa onayladı] [GDD'den farklı]** GDD'de "Kasaba içi dolaşım güvenlidir, ölme yoktur" yazıyor. Yeni karar: kasaba dahil her yerde aşağıdaki çarpma kuralları geçerli.

| Durum | Sonuç |
|---|---|
| 10 m/s altında yere konma | Normal iniş |
| 10 m/s üstünde yere değme | Kapaklanma animasyonu (göğüs üstü düşme, takla, tüy ve toz; komik tonda, ~1 sn) → yanma → checkpoint |
| Duvar, kayalık ya da direğe dik açıyla çarpma | Yanma → checkpoint (sıyırıp geçmek yanma sayılmaz) |
| Suya dalma | Yanma → checkpoint |
| Suya hafif temas (giriş açısı < 20° ve hız > 10 m/s) | Su sıyırma animasyonu (~0,4 sn) ve **sürtünme sesiyle uyarı**; hızın üçte biri kaybolur, başka ceza yok. Dalga tepeleri de su sayılır. |
| Suya yavaş inme (ör. paraşüt pozunda) | Yanma → checkpoint (leylek suya konamaz) |

- **[Öneri, kabul sayıldı]** Açık dünya checkpoint'i:
  - Otomatik "son güvenli konma noktası": leylek "Konulabilir" katmanlı bir yüzeyde 1 sn sabit durunca kaydedilir. Su, hareketli objeler ve dar kenarlar sayılmaz.
  - **Termikler de checkpoint'tir:** termiğe girince kaydedilir; dönüşte leylek termiğin içinde, asılı kalma pozunda başlar.
  - Tasarımcının yerleştirdiği yedek noktalar: ada girişleri, limanlar, büyük meydanlar.
  - Dönüşte 0,5 sn kararma (yükleme ekranı yok), stamina dolu, kargo geri gelir.
- **[Safa onayladı]** Karada sığ temas da yanmadır (yüksek risk, yüksek ödül); checkpoint yakın olduğu için ceza hafiftir.
- Level design kuralları: açık dünyada iki konma noktası arası en fazla ~650 m / ~50 sn uçuş; hareketli objeler checkpoint olamaz.

## 10. Görsel ve işitsel kimlik

- **[Safa onayladı]** İki adanın mimari farkı: bkz. 3.
- **[Safa onayladı]** Ses: suya hafif temasta su sürtünme sesi (uyarı). Yaklaşan büyük dalga için ses ipucu (öneri).
- **[Safa onayladı]** Low poly deniz shader'ı (bkz. 6).

## 11. Oyun kapsamı

- **[Safa onayladı] [GDD'den farklı]** "Hareket" satırı: yürüme, koşma, zıplama, temel etkileşim, arcade uçuş, sınırlı kanat çırpma, süzülme, fren ve Air Roll. Dalış çıkarıldı.

## 12. Geliştirme takvimi

---

## Açık konular ve hatırlatmalar

- **"Konulabilir" katmanı:** ada tasarımı ve ada içi tasarım bittikten sonra tanımlanacak. Opus bu noktada hatırlatır.
- Termiklerin kesin yerleşimi (genel dünya tasarımında).
- Yaklaşan dalganın nasıl gösterileceği.
- Kapaklanma animasyonunun ayrıntısı.
- Hızlı yolculuk (deniz geçişi tekrarlandığında) — şimdilik reddedildi, oynanış testinden sonra yeniden değerlendirilebilir.
- Parkur görevleri, parkur checkpoint'leri, hava akıntılarının parkurda kullanımı.

## Reddedilen veya rafa kalkan fikirler

Bunlar Safa ile konuşulup reddedildi ya da ertelendi. Ajanlar bunları yeniden önermez; "rafta" olanlar yalnızca belirtilen bağlamda geri gelebilir.

| Fikir | Durum | Not |
|---|---|---|
| Dalış (ayrı tuş/hareket) | Reddedildi | Burun aşağı fiziği yeterli |
| Leylek yuvaları | Reddedildi | Leylekler müstakil evlerde yaşar |
| Bacaya konma hedefi | Reddedildi | — |
| V formasyonu / grup uçuşu | Reddedildi | Grup halinde uçulmuyor |
| Genel rüzgâr sistemi | Reddedildi | — |
| Gün döngüsü | Reddedildi | — |
| Dalga kaldırması (dalga sırtından yükselme) | Reddedildi | Dalgalar yalnızca engel |
| Hava akıntıları (ileri iten şeritler) | Rafta | Yalnızca parkur görevleri için |
| Analog tetik (L2/R2 basınca göre) | Reddedildi | Dijital |
| Air Roll'da ek alçalma | Reddedildi | Beceri gerektirdiği için bedava değil sayıldı |
| Düşük hızda Air Roll'u kapatmak | Reddedildi | Her hızda açık |
| Fren için stamina harcamak | Reddedildi | Fren bedava |
| Yer etkisinde net hız kazancı | Reddedildi | Seçenek A seçildi |
| Termikte daire çizme zorunluluğu | Reddedildi | Frenle asılı kalınır |
| Süzülme menzili ipucu (hedefte yeşil/sarı/kırmızı) | Reddedildi | — |
| Hızlı yolculuk | Şimdilik reddedildi | Oynanış testinden sonra yeniden değerlendirilebilir |
| Kargoyu ayakta taşımak | Reddedildi | Gagada taşınır |
| Kargo alma / bırakma animasyonu | Reddedildi | Görev giriş-çıkışında siyah ekran |
| Ayrı Stall animasyonu | Reddedildi | Pitch pozları yeterli |
| Karada sığ temasın affedilmesi | Reddedildi | Karada sığ temas da yanma (yüksek risk, yüksek ödül) |
| Tökezleme / bohça düşmesi ara cezası | Reddedildi | 10 m/s üstü yere değme doğrudan yanma |

## Ajan kayıtları (çelişki ve öneri)

| Tarih / Dalga | Bölüm | Öneri veya çelişki | Gerekçe | Safa kararı |
|---|---|---|---|---|
