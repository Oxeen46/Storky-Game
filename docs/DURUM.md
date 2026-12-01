# Storky · Durum

**Son oturum:** [Oturum 15](oturumlar/Oturum-15.md) · Uçuş ayarı, termik ve ölçek

**Aşama:** `Dunya` sahnesinde boyanmış çıplak dünya (iki ana ada, 5 adacık, 4 keşif adası, 9 kayalık, 2 nehir), deniz, nehir suyu, gökyüzü, 64 bulut, sis, harita kenarı sisi ve son işlem hazır. Play'de yer tutucu leylekle (1,1 m, kutulardan) yürünür, uçulur ve konulur; F1 serbest kamera. Uçuş ayarı 11, bir termik prototipi ve ölçek denemesi (ağaçlar, ev) var. Karakter modeli, bitki ve gerçek bina yok.

**Dünya bir temeldir, son hali değil (Safa, Oturum 13):** İleride kayalıklar, yeni adacıklar ve başka ayrıntılar eklenecek. Yeni bir yer eklemek `DunyaPlani.json`'a girdi eklemek ve araziyi yeniden üretmektir.

## Sıradaki

1. **Uçuş ayarı 11 denendi (Safa, Oturum 16):** 13,5 m/s konma sınırı, frende yere yakın yavaşlama (ev, çatı ve ağaç üstünde de çalışıyor), kalkış, çatıdan düşme, termik, su sıyırma ve batma onaylandı. Zıplama tamponu 2 katına çıkarıldı (yükseklik 0,6 → 1,0 m, süre 0,25 → 0,5 sn; zıplamanın tepesinden inişte A'nın uçuşa geçirmediği pencere ~0,13 → ~0,26 sn); yeniden denenecek. Su sıyırma için burun dengesi ve taş sekmesi önerileri gerekirse bekliyor.
2. **Dönüş ve Air Roll değişti (Safa, Oturum 16), Safa dener:** düz dönüş 60 → 45°/sn, Air Roll'la 45° yatıkta 120 → 135°/sn. L1/R1 artık kademeli değil: basılıyken 45° yatık, bırakınca ~0,25 sn'de düze döner (düze oturma sallantısıyla). Onaylanınca KARARLAR "Air Roll" ve "Yatış ve dönüş" satırları güncellenir (şimdi "bırakınca açı korunur" ve ~60/120°/sn yazıyor).
3. Kahraman leylek modeli.
4. Doğal süs: ağaç, kaya, çalı, çimen öbeği ve çiçek nesneleri (arazi yakından ancak bunlarla zenginleşir).

## Alınacak kararlar

Geçici liste; karar değildir. Safa onaylayınca madde [KARARLAR](KARARLAR.md)'a taşınır ve buradan silinir.

- **Yavaş uçuş:** L2 basılıyken hız sıfıra inince paraşüt pozu. (Fren artık alçalmayı artırıyor; burun düşmesi KARARLAR'a girdi.)
- **Animasyon listesi ve bebek taşıma (Carry) katmanı:** Baştan karar verilecek.
- **Karakterler:** Ekrandaki NPC sayısı ve davranışı, kanatların jest için kullanımı, gökte dekor kuş sürüleri.
- **Açık konular:** Termiklerin kesin yerleşimi (dünya planında öneri yerler var: Featherby'de kule yanı, Villamar'da Bell Tower Hill yanı, 2 büyük kayalık, her keşif adası), dalga uyarısının biçimi, kapaklanma animasyonunun ayrıntısı, parkur görevleri ve parkur checkpoint'leri.
- **Havada kamera (Oturum 15, iki öneri):** Safa'nın önerisi: kamera kuşa kilitlenmesin, bırakıldığı yerde kalsın; R3 kamerayı yeniden leyleğin arkasına alsın. Ajanın önerisi: kilitli kalsın (uçuşta çubuk burnu ve dönüşü sürdüğü için serbest kamerada kuş yana ya da kameraya doğru uçabilir, yönler karışır, Air Roll'da daha da zorlaşır; sıradan oyuncu R3'ü unutabilir); şimdiki gibi sağ çubuk bırakılınca 2 sn bekleyip yumuşakça arkaya dönsün, R3 isteğe bağlı olarak anında arkaya alsın. Üçüncü yol: varsayılan kilitli, ayarlarda "otomatik dönme kapalı". Oyun testinde karar verilecek.
- **Kuş Adası kapı ve ev oranı gözden geçirilecek (Safa, Oturum 15):** KARARLAR "Kuş Adası ölçeği" ve standart bölüm 3: kuş evleri insan evlerinin ~0,63 katı (kapı ~1,3 × 0,6 m, insan kapısı 2,1 × 0,9 m). İnsan evi bu oturumda Amerikan tarzı bahçeli ev boyuna (taban ~14 × 11 m, iki kat, mahya ~8 m) çıktı; 0,63 ile kuş evi ~8,8 × 6,9 m taban, mahya ~5 m olur. Oranın ve kapı ölçülerinin hâlâ istenen gibi olup olmadığı birlikte yeniden bakılacak.
- **Ev numaraları (rafa kaldırıldı):** Bölgelerde evlere sırayla numara; rakamlar "modelde yazı yok" kuralına istisna olabilir. Ayrıntı [HIKAYE](HIKAYE.md) bölüm 25.
- **Antigravity'yi ajanın çalıştırması:** Şartlar 1 Aralık 2026'da izin verecek şekilde değişti, SSS hâlâ çelişiyor. Birkaç gün sonra SSS'ye yeniden bakılacak; uygunsa KARARLAR'daki yasak ve `settings.json`'daki `agy` engeli kaldırılır.
- **Mini oyunlar:** 8 mini oyun şimdilik kabul; yapım sırasında değişebilir.
- **Düşünme seviyesi (öneri):** Varsayılan orta, zor işlerde (uçuş, kamera, zor hata) yüksek; her büyük iş için yeni oturum. Onaylanırsa KARARLAR "Çalışma düzeni"ndeki "oturumlar yüksek düşünme seviyesinde" satırı değişir.

## Bekleyen testler

- Zıplama tamponu (Oturum 16'da 2 katı): çift zıplama hissi, istemeden uçuşa geçmeme. Ağaçtan kendini bırakma. Önceki ayarlardan kalanlar: duruştan kalkış hissi, karada alçak uçuş, kanatla tırmanma hissi, R2'ye karşı kanadın değeri.
- Yeni bulutlar oyunda uçarak görülecek (boy, yükseklik, sıklık).
- **Uzak ayrıntı fazla mı? (Safa, Oturum 16):** Çok uzaktaki bulutlar bile çiziliyor, çok uzaktaki nesneler de fazla ayrıntılı geliyor gibi. Bakılacaklar: Mesh LOD eşikleri (arazi), uzak ada vekilleri (henüz yok), bulutların görünme mesafesi (şu an 6 km görüş mesafesinin tamamı, LOD yok), kamera uzak düzlemi. Performans ölçümüyle birlikte karar verilecek.
- Kayalık yüzeylerine konma ve su sıyırma elle denenecek; su damlacıkları ajan tarafından görülemedi (kamera görüntüsü arayüzü içermiyor), yalnızca hatasız çalıştığı ölçüldü.
- Klavyedeki takılma (sonraya): Safa build alıp deneyecek; bilgi yazısındaki (F2) kare süresi satırı yardımcı olur.
- Mesh LOD geçişleri normal uçuş hızında (12–18 m/s) izlenecek; arazi parça sınırlarında çatlak olmadığına bakılacak.
- Düşük ayarda bloom kapalı olmalı (standart); grafik ayarları menüsü yapılınca bağlanacak.
- Orta ve Düşük ayarda deniz, sis ve faset görünümü RX 560'ta denenecek.
- Nehirler ve 2 katına çıkan keşif adaları oyunda uçarak görülecek.
- `kasif` ilk gerçek işte denenecek (`kodcu` Oturum 11'de, `usta` Oturum 13'te çalıştı).
- Görsel kotası: ilk görsel işinde Antigravity'nin kaçıncı görselde sınıra takıldığı not edilecek.

## Sonraki oturum için notlar

- **Uçuş güncel ayarı (Oturum 15, ayar 9):** yürüme 4,5, koşma 13,5 m/s; zıplama yükselirken 20, düşerken 12 m/s² yer çekimi; kalkış duruştan ve yürürken 6 m, koşarak 4 m; kalkış hızı o anki yer hızı. Kanatsız düşüş 10 m'ye kadar güvenli (`guvenliDusmeYuksekligi`). Uçarken çarpışma küresi 0,15 m yukarıda ve 0,25 m yarıçaplı (uçuş pozuna oturur); yer ve su teması modelin en alt noktasıyla. Alçalma: 0 → 2,25; 6 → 1,5; 9 → 1,05; 12 → 0,83; 14 → 0,86; 18 → 1,13; 25 → 1,88; 30 → 2,55 m/s. Burun açısında hız ↔ yükseklik için g = 6 (18 → 12 m/s yavaşlarken ~13 m kazanılır; eskiden 8 m). Sürüklenme 0,03 + 0,0025 × (hız − 15)² (15 altında hız neredeyse korunur). En yüksek hız 30. R2: 8 m/s² (18 üstünde 30'da 0,35 katına iner), 12 stamina/sn, 18 üstünde 30/sn. Kanat (ayar 8): 10 stamina; vuruş 0,55 sn; süzülme yolunun üstüne 14 m/s'ye kadar +7 m, 30'da +5 m; hız vermez; yükseliş iki aşamalı sönümle (0,35 sn'de en hızlı ~6,3 m/s). Ölçüm: 100 staminayla kanat +62 m, R2 ile hızlanıp burun yukarı +40 m; dolumla sürekli çırparak 60 sn'de +25 m. Süzülme dolumu 1/sn, yüzeye 4 m'den yakın ve 10 m/s üstünde 3/sn (yer etkisi; alçalmayı azaltmaz; yükseklik ayak noktasından ölçülür, uçarken model bunun ~0,4 m üstünde). Fren: alçalma doğal alçalmadan SmoothStep ile 2 sn'de 5 m/sn'ye (`frenAlcalmaTavani`); yere yakın yumuşak iniş kaldırıldı. Fren kamerası `LeylekKamera` "Frende" ayarları.
- **Termik (Oturum 15):** `Termik` bileşeni (çap, yükseklik, güç, sönme mesafesi, kenar oranı); konumu taban. İçinde alçalma karşılanır, net 10 m/s yükselinir (ayar 7), son 10 m'de söner (tepeden ~2 m aşağıda dengelenir); hıza dokunmaz. L2 ile yerinde yükselinir. Girişte taban checkpoint olur. Görseli yok, deneme için sarı halkalar. F2 bilgisinde "Termik %" görünür. Uçuşu ajan nasıl test eder: aşağıdaki yöntem yerine, Play'de bileşenler kapatılıp `UcusGuncelle` yansıma ile sabit adımla döngüde çağrılabilir (gecikmesiz, tekrarlanabilir ölçüm).
- **Ölçek denemesi (Oturum 15):** `OlcekDenemesi` nesnesi (ağaçlar 5 / 7 / 9 m, ev 14 × 11 m taban, iki kat, mahya 8 m, 2,1 m kapı, pencereler) ve materyalleri `Materials/OlcekDeneme/`. Karar verildi (ağaç türe göre 4–6 / 7–10 / 11–14 m, ev uygun); duvar teması testi için şimdilik duruyor, uçuş testleri bitince silinir. Deneme ağacı (`FistikCami01`) yeni ölçüye göre güncellenmedi.
- **Bulutlar (Oturum 16):** Eski 5 bulut silindi. Safa'nın isteğiyle 4 boy × 2 şekil = 8 yeni bulut: Küçük ~30 m, Orta ~62 m, Büyük ~115 m, Çok büyük ~205 m. Üretici `Kaynak/Blender/BulutUret.py` (Bulutlar.blend açıkken `uret()` ve `disaAktar(klasör)`; metaball kümesi → düz taban → sadeleştirme). Her şekil bir prefab: `Prefabs/Bulutlar/` (Bulut materyali, gölge ve ışık sondası kapalı, Mesh LOD kapalı). Sahnede `Bulutlar` altında 64 örnek: 6 çok büyük (260–360 m), 12 büyük (230–330), 20 orta (200–300), 26 küçük (180–270); üst üste binmeden, rastgele yönle (tohum 16, yerleştirme betiği oturumda geçici). Üçgen: 100 / 160 / 240 / 320 (64 bulut toplam ~13.000); Safa onayıyla MODEL_STANDARDI bölüm 4 ve 9'a işlendi.
- **Kapaklanmadan sonra düşme (Safa, Oturum 16; sonraya rötuş):** Duvara hızlı çarpınca yanma doğru, ama kapaklanan leylek yer çekimiyle yere düşmüyor, havada kalıyor. Kapaklanma animasyonu ayrıntısıyla birlikte ayarlanacak.
- **Çatı ve ağaçtan düşüşte eski yanma sebebi (Oturum 15'te düzeltildi):** Kanatsız düşüş önceden düşme hızına bakıyordu; ~8 m'lik çatıdan düşen leylek yere ~14 m/s ile değip o zamanki 10 m/s sınırını geçtiği için yanıyordu. Artık düşülen yüksekliğe bakılıyor: 10 m'den alçak düşüş güvenli.
- **Su sıyırma uyarısı:** `LeylekSuUyarisi` bileşeni (Leylek nesnesinde): damlacık sayısı, şerit, sönme süresi, titreşim gücü Inspector'da. Burun düzelmesi 35°/sn; 3 m/s altında burun −20°'ye düşer (fren basılıyken değil). Dönüş (Oturum 16): çubuk 45°/sn, 45° yatıkta aynı yöne 135°/sn; hız kaybı 1 m/s² (45° yatıkta 0,3 katı). Air Roll: L1/R1 basılıyken 45°, bırakınca düze döner (180°/sn, ~0,25 sn); ara açı ve mıknatıs yok. Fren (ayar 7): 3 m/s², ek alçalma +1 m/s (0,7 sn'de devreye girer); 18 m/s'den ~6 sn'de durur, ~13 m alçalır; çubuk ileri 6, geri 6 m/s (6 m/s² ile ~1 sn'de), dönüş 90°/sn; Air Roll kilitli. Su: sıyırma bölgesi modelin alt noktası suyun boyun %20'si kadar üstünden (`suYaklasmaOrani`) %20'si kadar altına (`suSiyirmaOrani`) kadar; uçuş pozunda boy ~0,63 m, bölge %75 üst / %50 iç (~80 cm), yer etkisi alçalmayı azaltmadığı için kendi hâlinde ~0,9 sn sürer. Yer etkisindeyken stamina barı görünür kalır ve yanında iki yukarı ok nabız gibi parlar. Batma 1,2 m/s. Konma hızı 10 m/s (dikey dahil toplam hız). Havada kamera 4–5,5 m. Hepsi Inspector'da `Leylek` nesnesindeki bileşenlerde.
- **Stamina barı değişecek (Safa, Oturum 15):** Şimdiki düz bar ve yer etkisi okları geçicidir; KARARLAR'daki Zelda BotW tarzı stamina göstergesiyle değiştirilecek (yer etkisi işareti de ona uyarlanır).
- **Ayar değişince:** Kod varsayılanı değişirse sahnedeki bileşen eski değeri tutar; sahnedeki değer de güncellenmeli (Oturum 14'te geçici bir nesnenin bileşeni `CopySerialized` ile kopyalandı).
- **Uçuşu ajan nasıl test eder:** Play'de `script eval` ile sanal gamepad eklenip (`InputSystem.AddDevice<Gamepad>`) durum olayı gönderilir. Tetikler `leftTrigger`/`rightTrigger` değeriyle verilmeli; `WithButton(RightTrigger)` konsola "Expected button < 32" yazar. Komutlar arası gecikme ~0,5 sn olduğu için kısa basışlar (zıplama aralığı, kısa Air Roll) böyle denenemez; kalkış yansıma ile `KalkisBaslat` çağrılarak başlatılır. Bitince sanal gamepad silinir ve Run In Background geri kapatılır.
- **Unity satır sonu gürültüsü:** `EditorPipelineConfig.json` ve `ProjectSettings.asset` yalnızca satır sonu farkıyla değişmiş görünebilir; içerik farkı yoksa commit'e alınmaz.
- **Arazi yeniden üretimi:** Plan değişirse `Kaynak/Dunya/PlanCiz.mjs` (node) çalıştırılır (plan sayfasını da yeniler; `onizleme.png` Edge headless ile sayfadan yeniden alınır), ardından Blender'da `AraziUret.py` içindeki `uret()` ve `disaAktar()` çağrılır (Arazi.blend açıkken; dosyayı ajan MCP ile kendisi açabilir). FBX'ler `Assets/_Game/Models/Arazi/` altına yazılır. Renk kuralları `renkle()` içinde.
- **Unity'ye aktarırken:** Editor Play modundaysa yeni FBX sahnede görünmez; önce Play modundan çıkılır, sonra `ImportAsset(ForceUpdate)`.
- **Palet (Oturum 12):** `Palet_Dunya` satır 0, sütun 6–15 arazi için 10 yakın çim tonu. Diğer satırların 6–15. sütunları hâlâ boş (magenta). Yeni ton gerekirse boş hücreye eklenir, var olan hücre yer değiştirmez.
- **Atmosfer ayarı:** Gök renkleri, sis yoğunluğu ve harita kenarı sahnedeki `Atmosfer` nesnesinden; deniz ve nehir görünümü `Deniz.mat` ve `Su.mat` materyallerinden ayarlanır. Bulut kaynağı `Kaynak/Blender/Bulutlar.blend`.
- **Nehirler (Oturum 13):** Kaynakta dar dere olarak başlar, genişler, ağızda genişleyip deniz yüzeyinin 0,25 m altına iner; su şeridinin kenarları kıyı şevine gömülüdür. Ayarlar `AraziUret.py` başındaki `NEHIR_*` sabitlerinde. Arazi ağı 5 m olduğu için kaynaktaki en dar kısım birkaç metreden ince olamaz.
- **Kalkışta kamera kesmesi (Oturum 15, düzeltildi):** Sarsıntı kameradaydı (kalkışın ilk karesinde ~39° ve ~2,9 m atlama), leylekte ve modelde değil. `LeylekKamera` artık yer kamerasının açısını yalnızca geçiş tamamlanınca hava kamerasına eşitliyor; kare kare kayıtta en büyük kare dönüşü 0,6°. Kahraman model gelince de geçerli.
- **Bilinen küçük sorunlar:** Featherby'de bir yerde alçak güneşte ince koyu düz bir çizgi görünüyor (sebebi bulunmadı, gölge olabilir). Nehir şevinin gölgeli yüzü koyu.
- **Eksen:** Blender FBX'te Apply Transform açık ve Unity'de Bake Axis Conversion açık; ikisi birlikte doğru sonuç verir. Model Blender'da +Y'ye bakar (MODEL_STANDARDI bölüm 3 ve 11).
- **Uzak ada vekilleri** (MODEL_STANDARDI bölüm 5) henüz yapılmadı.
- **İyileştirilecek:** Uçurum yüzleri düz dikey duvar; ev dizerken çıkıntı ve basamak eklenebilir. Yerleşim parselleri plandaki gibi temsilîdir; gerçek yerleşim düzenli sokaklarla yapılacak.
- **Yerleşik alan:** Planda yalnızca mahalleler sayılınca Featherby ~%69, Villamar ~%73 (KARARLAR'da ~%60 / ~%70); Safa planı bu oranlarla onayladı.
- **Deneme ağacı:** `Others/Storky-Others/Varliklar/FistikCami01` içinde; oyunda kullanılmayacak, standart denemesi.
- **Codex paketi:** `Others/Storky-Others/CodexPaketi`; Safa yönetir, ajanlar dokunmaz. Oturum 12'de Safa'nın isteğiyle güncellendi (yeni standart, AGENTS.md'de +Y yönü ve `bake_space_transform=True`); zip `Storky-Others/2026-12-01_StorkyCodexPaketi.zip`. Standart değişirse paket ve zip yeniden hazırlanır. Örnek ağaç eski ayarla dışa aktarılmış (simetrik olduğu için sorun yok). **Güncellenecek (yarım):** Zipten sonra palet (çim satırına 10 yakın ton) ve standardın bölüm 2 ve 7'si değişti. Paketteki `Palet/PaletDunya.png` (ve etiketli hali), `MODEL_STANDARDI.md` ile `Others/Storky-Others/Paletler/` kopyaları eski; Safa isterse paket ve zip yeniden hazırlanır. Codex modelleri yeni çim tonlarını henüz bilmiyor (eski 0–5 tonlarıyla boyamaları sorun değil).
- **GDD:** Bilerek yüzeysel; Safa söylemeden değiştirilmez.

## Belgeler

[KARARLAR](KARARLAR.md) · [GDD](Storky_GDD.pdf) · [Model standardı](MODEL_STANDARDI.md) · [Hikâye](HIKAYE.md) · [Oturumlar](oturumlar/)
