# 🧱 Storky · Modelleme ve optimizasyon standardı

> Çalışma günlüğünden taşındı (28.11.2026), içerik değişmedi. Her model tarifi ve AI üretimi bu standarda uyar.

Her model tarifinde oynanış rolünü, oyuncunun onu hangi sıklıkta ve ne kadar süre gördüğünü, en yakın ve olağan kamera görünümünü, aynı karede beklenen kopya sayısını belirt. Geometriyi önce bu görünümlerde seçilen dış hatlara, hareket sırasında bükülen eklemlere ve oyuncunun temas ettiği yüzeylere ayır.

| Model türü | Korunacak ayrıntı | Oyun kamerasında kabul ölçütü |
| --- | --- | --- |
| Storky | Gaga, boyun, açık ve katlı kanat silüeti. Kanat kökü ve bacaklarda bükülmeyi taşıyan kenar akışı ve kemik ağırlıkları. Kemik ve geometri ihtiyacını hedeflenen hareket açıklığında sınayarak belirle. | Yürüyüş, kalkış, kanat vuruşu, süzülme, fren ve inişte uç pozları ve geçişleri izle. Kanat kökü hacmini korumalı, süzülme ve fren pozu arkadan ayırt edilebilmeli, yürüyüşte basan ayak zeminde kaymamalı. |
| Toplanabilir eşya ve etkileşimli nesne | İşlevi anlatan dış hat, renk ve yaklaşma yönünden görülen işaret. | Oyuncu normal yaklaşma hızında nesneyi zamanında tanıyabilmeli. Etkileşim alanı kullanım mesafesine uymalı. |
| Bina, çatı ve yön bulma noktası | Havadan çatı profili ve ana kütle, inişte saçak ve konma yüzeyi. | Yön bulmak için tasarlanan yapılar uçuş rotasından ayırt edilebilmeli. Yakından görünen çatı eğimi ile fiziksel iniş yüzeyi örtüşmeli. |
| Tekrarlanan ağaç, kaya ve dekor | Birkaç ayırt edilebilir silüet, ortak mesh ve materyali kullanan kopyalar. | Yoğun bir uçuş rotasında kopyaları gölgeleriyle birlikte değerlendir. Uzak modelde küçük dal ve çıkıntıları önce sadeleştir. |
| Uzak ada ve arazi | Kıyı çizgisi, sırt profili ve büyük renk alanları. | Yüksekten uçuşta rota okunabilmeli. Yaklaşılabilen arazide ayrıntı geçişi ufuk çizgisinde görünür sıçrama yaratmamalı. |

- **Yüzey ve renk.** Opak, düz renkli varlıklarda uygun ortak palet materyalini kullan. UV’leri renk hücresinin içine, kenarlardan pay bırakarak yerleştir. Sert kenarları biçime göre seç. Organik eklemlerde gölgelemeyi hareket halinde değerlendir. Deniz gibi farklı yüzey davranışları ayrı shader kullanabilir.
- **Görünürlük ve fizik.** Bir yüzeyi kaldırmadan önce alttan uçuşu, yamaç yerleşimini ve gölgesini kontrol et. Çarpışma gereken nesnede oynanışı karşılayan en basit collider’ı kullan. Çatılar ve rampalarda konma yüzeyinin eğimini koru.
- **LOD ve tekrar.** Uzak model veya görünürlük eşiğini nesnenin kapladığı ekran alanına ve tanınması gereken mesafeye göre seç. LOD geçişini normal uçuş hızında kontrol et. Mesh birleştirme ve batching kararını yoğun rotadaki çizim çağrıları, görünürlük ve bellek ölçümüne dayandır.
- **Bütçe ve doğrulama.** Her adayın üçgen, Unity vertex ve materyal yuvası sayılarını kaydet. Animasyonlu modelde kemik sayısı ve vertex başına kemik etkisini de kaydet. Görsel kontrolü hedef oyun kamerasıyla yürüyüş, konma ve yoğun çevre üzerinde uçuş sırasında yap. Kesin sınırları hedef Windows PC’de aynı rota, çözünürlük ve kalite ayarlarında ölçülen CPU/GPU kare süreleri ile bellek kullanımına göre belirle.

#### LOD0 üçgen bütçeleri

Sayılar, tek varlığın en ayrıntılı oyun içi sürümü için Unity’ye aktarılan üçgenleri belirtir.

| Varlık | Önerilen üçgen aralığı |
| --- | ---: |
| Oyuncu leyleği | 3.000–6.000 |
| Yakından görülen NPC veya hayvan | 800–2.500 |
| Taşınan paket veya görev eşyası | 100–600 |
| Tekrarlanan küçük dekor (parça başına) | 12–250 |
| Kaya veya çalı | 30–200 |
| Ağaç | 150–700 |
| Standart ev veya dükkân (tüm dış kabuk) | 300–1.500 |
| Fabrika veya fener gibi özgün yapı (ana dış kütle) | 1.500–5.000 |

İlk oyuncu modelinde yaklaşık **4.000 üçgen ve 1 materyal** hedefle. Daha az üçgenle kabul ölçütlerini karşılayan modeli kullan. Üst sınırın aşılmasını oyun kamerasında görülen silüet veya deformasyon ihtiyacıyla gerekçelendir. Tekrarlanan çevre modellerini aynı karede görünen kopya sayısıyla birlikte değerlendir.

İlk FPS kontrolünü Unity’de FlightTest sahnesini oynatarak Game → Stats üzerinden yap. Fabrika avlusunda ve adanın büyük bölümünü gösteren uçuş açısında FPS ve kare süresini kaydet. 180 FPS hedefini aynı rotada hedef sınıftaki PC’de Windows derlemesiyle doğrula.

## Oyuncu leyleği üretim hattı (29.11.2026, Opus kararı)

1. **Konsept (Gemini).** Gemini Hydrogen şeridi 4 yönde konsept görseli üretir; Safa birini seçer.
2. **Meshy.** Topology Mesh, dokusuz, Quad topoloji, hedef ~5.000 yüz. Girdi: kanatlar tam açık, önden düz bakış resmi.
3. **Blender (Claude + Blender MCP).** ~4.000 üçgene indirme. Kanat kökü, bacak ve boyunda düzgün kenar akışı kurulur. Meshy dokusu atılır.
4. **Renk.** UV'ler küçük renk geçişi paletine yerleştirilir (`Stork_Palette`, en fazla 512 px). Tek materyal, normal map yok, düz gölgeleme.
5. **İskelet.** Blender'da Storky iskeleti kurulur; Meshy kuşları iskeletlendiremiyor. Gaga ayrı kemik (Talk, Carry). Kuyruk birkaç kemik (Brake ve Parachute'ta yelpaze). Dinlenme pozu kanatlar açık.
6. **Animasyonlar.** Liste baştan belirlenecek (bkz. `docs/DURUM.md`, Alınacak kararlar). İlk taslağı Claude çıkarır, Safa elden geçirir.
7. **Yedek.** Meshy sonucu kötüyse model, konsepte bakılarak Blender'da elle yapılır.
