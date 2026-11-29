# Dalga 02 · Oyuncu leyleği modeli (sefer 2) · teslim raporu

## ⚠️ Önce bunlar (açık sorunlar ve sapmalar)

1. **Blender MCP bağlantısı koptu ve iş başsız (headless) Blender ile bitirildi.** İlk içe aktarma denememde açık Blender oturumuna `read_factory_settings` çağırdım; bu MCP eklentisini düşürdü ve açık oturumdaki varsayılan sahne (Cube, ışık, kamera) sıfırlandı. Hata benim. Eklentiyi yeniden açmak Blender arayüzünden yapılıyor. Bunun yerine `blender.exe -b` ile ayrı bir süreç açıp betiklerle çalıştım (Blender 5.2.3 LTS); açık oturuma bir daha dokunulmadı. Sonuç aynı: model, iskelet, animasyon ve FBX üretildi. Betikler `ArtSource/Stork/Storky_v2/scripts/` altında, yeniden çalıştırılabilir. Yeniden bağlanmak için Blender'da *Edit → Preferences → Add-ons → Interface: Blender MCP* kapat-aç, ardından *Start MCP Server*.
2. **Unity'de içe aktarma doğrulanmadı** (Unity açılmadı; kural gereği). FBX'i Blender'a geri aktararak denetledim (aşağıda). `.meta` dosyalarını Unity üretecek; ilk açılışta FBX'in Rig türünü **Generic** seçmek ve `Storky_v2_Palette.png` için Filter Mode'u **Point** yapmak gerekir.
3. **Klip adları FBX içinde `Storky_Rig|Idle` biçiminde gelir** (Blender'ın FBX yazıcısı armatür adını ekliyor). Blender'daki aksiyon adları belgedeki adlarla birebir aynıdır. Unity'de klipleri yeniden adlandırmak ya da küçük bir `AssetPostprocessor` ile öneki ayıklamak gerekir (bu PR'a eklenmedi; kod dalgasında yapılabilir).
4. **Meshy çıktısı kullanılmadı** (gerekçe aşağıda, "Kararlar"). Harcama bütçe içinde kaldı; ek harcama isteği yok.

## Sayılar

| | Değer | Hedef / not |
|---|---|---|
| Üçgen | **1.920** | ~4.000 hedef; kabul ölçütlerini daha azıyla karşıladığı için artırılmadı |
| Vertex | **1.080** | |
| Kemik (FBX) | **28** | 27 deform + `Root`. `.blend` içinde ayrıca 4 kontrol kemiği (IK hedefleri ve kutuplar) var, FBX'e yazılmaz |
| Materyal | **1** | `Storky_v2_Mat` |
| Doku | **1** (`Storky_v2_Palette.png`, **64×64** px, ≤512) | 4 renk satırı × 4 ton, düz renk; normal map yok, düz gölgeleme (FBX yumuşatma: Face) |
| Vertex başına en çok kemik | **2** | üst sınır 4 |
| Boy | **1,273 m** | Stork_Hero_Lite: 1,275 m |
| Kanat açıklığı | **2,338 m** | Stork_Hero_Lite: 2,336 m |
| Orijin / yön | ayak tabanı z=0 · öne bakış −Y · FBX: −Z forward, Y up, Apply Transform | |
| UV | 1 kanal; her yüz paletteki tek bir hücreye eşlenmiş | |
| Animasyon | **24 + Carry katmanı = 25 aksiyon** | 30 fps |
| FBX | 5,2 MB (25 aksiyon, kare kare pişirilmiş) | |

## Animasyon listesi ve süreleri (30 fps, kare numaraları 0'dan)

| # | Ad | Süre | Kare | Döngü |
|---|---|---|---|---|
| 1 | Idle | 2,00 sn | 60 | evet |
| 2 | Walk | 1,00 sn | 30 | evet |
| 3 | Run | 0,60 sn | 18 | evet |
| 4 | Jump_Start | 0,10 sn | 3 | hayır |
| 5 | Jump_Air | 0,50 sn | 15 | evet |
| 6 | Jump_Fall | 0,50 sn | 15 | evet |
| 7 | Land_Soft | 0,30 sn | 9 | hayır |
| 8 | Interact | 0,80 sn | 24 | hayır |
| 9 | Takeoff | 0,60 sn | 18 | hayır (3 vuruş) |
| 10 | Glide | 2,00 sn | 60 | evet |
| 11 | Glide_PitchUp | 1,00 sn | 30 | evet |
| 12 | Glide_PitchDown | 1,00 sn | 30 | evet |
| 13 | Lean_Left | 1,00 sn | 30 | evet (~20° yatış) |
| 14 | Lean_Right | 1,00 sn | 30 | evet (~20° yatış) |
| 15 | Flap | 0,90 sn | 27 | evet |
| 16 | Thrust | 0,50 sn | 15 | evet |
| 17 | Brake | 0,67 sn | 20 | evet |
| 18 | Parachute | 1,00 sn | 30 | evet |
| 19 | WingOpen | 0,40 sn | 12 | hayır |
| 20 | Land | 0,50 sn | 15 | hayır (son ters çırpma) |
| 21 | WaterSkim | 0,40 sn | 12 | hayır |
| 22 | Crash | 1,00 sn | 30 | hayır (takla) |
| 23 | Talk | 0,60 sn | 18 | evet |
| 24 | Idle_Variant | 3,00 sn | 90 | evet (tüy düzeltme) |
| + | **Carry** (katman) | 2 kare | 1 | — |

Döngülerde son kare ilk kareyle aynı pozdur (dikişsiz); Unity'de *Loop Time* ve *Loop Pose* açılmalı. Süreler belgedeki sınırlara uyar (Jump_Start ~0,1; Takeoff ~0,6; Flap 0,8–1,0; WaterSkim ~0,4; Crash ~1).

### Flap kuvvet karesi
**Kare 10 (0,333 sn; klibin %37'si).** Aşağı vuruşun ortası: kanatlar yataydan geçerken. Unity'de animasyon olayı (Animation Event) bu zamana, `10/30 = 0,3333 sn`, eklenecek. Kare 0 yukarı uç, kare 15 aşağı uç, kare 21 toparlanma (kanat bükük).

### Carry katmanı
Yalnızca `Neck_01..04`, `Head`, `Beak` kemiklerine anahtar içerir (boyun ve baş hafif aşağıda, gaga kapalı). Unity'de bu 6 kemikten bir Avatar Mask ile, diğer her şeyin üstüne binen katman olarak kullanılır. Kargo sallanması fizikle (eklem) yapılır; kargo kemiği yoktur.

### Yürüyüş ve koşuda ayak kayması
Basan ayak, ayak IK hedefinin sabit hızla geri gitmesiyle zeminde tutulur; sayısal denetim (FBX içe aktarılıp ayak parmağı kemiği izlenerek):

| | Basma süresi | Basan ayağın yer hızı | Zemin yüksekliği sapması |
|---|---|---|---|
| Walk | 15 kare | **0,600 m/s** (sabit) | 0,000 m |
| Run | 7 kare | **2,143 m/s** (sabit) | 0,000 m |

Kayma olmaması için oyunda karakterin yatay hızının bu değerlere göre `Animator` hızıyla eşlenmesi gerekir (ör. 0,3 m/s yürüyüş = Walk 0,5× hızında).

## Doğrulama (MODEL_STANDARDI · Storky satırı)

| Ölçüt | Durum |
|---|---|
| ~4.000 üçgen ve 1 materyal hedefi | karşılandı (1.920 üçgen, 1 materyal) |
| Gaga, boyun, açık ve katlı kanat silüeti | karşılandı (`render/dinlenme_*`, `Idle_*`) |
| Kanat kökü hacmini korumalı | karşılandı: kanat kökü gövdeye gömülü; en uç pozlarda (Flap_0, Brake) boşluk açılmadı |
| Süzülme arkadan ayırt edilebilmeli | karşılandı (`kontak_oyun_kamerasi.png`: Glide, Flap, Brake, Parachute birbirinden ayrışıyor) |
| Yürüyüşte basan ayak zeminde kaymamalı | karşılandı (yukarıdaki tablo) |
| Vertex başına ≤4 kemik | karşılandı (en çok 2) |
| FBX == .blend (poz eşitliği) | karşılandı: 6 klip × 15 kemik karşılaştırıldı, en büyük sapma 0,0 m |
| Unity'de içe aktarma | **doğrulanmadı** (yukarıda madde 2) |

Bulduğum ve bir kez düzelttiğim sorunlar: (1) palet satırları ters eşleşmişti (beyaz siyah görünüyordu), düzeltildi; (2) yürüyüşte ayak hedefi Bezier yumuşatmalıydı, ayak kayıyordu (yer hızı 0,11–0,90 m/s), doğrusal yapıldı; (3) Crash'te Root ekseni ters ve takla sırasında gövde yere gömülüyordu, düzeltildi; (4) yukarı vuruşta kanat uçları kafanın üstünde çakışıyordu, açılar azaltıldı; (5) katlı kanat dağınıktı, düzlemsel Z katına çevrildi.

## Kararlar

1. **Meshy yerine elle model (MODEL_STANDARDI adım 7, "Yedek").** Safa'nın A_on_kanat_acik görselinden iki aday ürettim: (1) `meshy-7.1` standart, Quad ve ~5.000 hedefli, dokusuz: **10.689 üçgen** çıktı (Quad topolojisi uygulanmadı) ve gürültülü; (2) `meshy-t2.5` Smart Topology ~5.000: 5.166 üçgen, parçalı yüzeyler. İkisinde de gaga aşağı kıvrık, bir bacak bükük, kanatlar ince zar gibi. İskeletlenip animasyon alacak bir model için temiz halka topolojisi gerektiğinden, konsept görsellerine ve Meshy adaylarının oranlarına bakarak modeli betikle (halka dizileri, Catmull-Rom yol, tüy bıçakları) kurdum. Ham çıktılar `ArtSource/Stork/Storky_v2/_ham/` içinde.
2. **Yan ve arka kırpımlar Meshy'ye gönderilmedi.** `A_yan` ve `A_arka` katlı kanatlı duruşu gösteriyor; önden görsel ise kanatları açık. Çok görünümlü üretimde bu çelişkiyi Meshy kanatlarda birleştirirdi. Kırpımlar (yan görselin üstündeki soluk kopya ve komşu figürün kanat parçası boyanarak temizlendi) `adaylar/leylek/gemini/` altında duruyor.
3. **İskelet sıfırdan kuruldu.** Stork_Hero_Lite iskeleti uygun değil: 19 kemik, kuyruk tek, boyun 2, parmak ve IK yok. Yeni iskelet: `Root`, `Spine_01-02`, `Neck_01-04`, `Head`, `Beak` (alt çene; üst gaga `Head`'de), `Tail_C/L/R` (yelpaze), kanat başına `WingUpper/Fore/Hand/Tip`, bacak başına `Thigh/Shin/Tarsus/Toe`. Bacaklarda `Shin+Tarsus` IK'lı; kalça FK. Dinlenme pozu: kanatlar açık.
4. **Renk:** palet 4 renk (beyaz, siyah, turuncu-kırmızı, göz siyahı) × 4 ton. Ton, yüz normalinin ışığa göre durumundan pişirilmiş; Unity'de ayrıca ışıklandırılacağı için tonlar yumuşak tutuldu.
5. **Pişirme (bake):** IK, `.blend` içinde kaynak aksiyonlarla (`Src_*`) yazıldı; FBX'e IK içermeyen, kare kare pişirilmiş deform-kemik aksiyonları gider. Bu yüzden Unity'de ek bir IK kurulumu gerekmez.
6. **Crash** Root kemiği üzerinden ayak tabanı etrafında takla atar (Root pivotu ayak tabanı); oyunda konum fizikten gelecek, animasyon yerinde oynar.
7. **Kanat çırpma açıları:** yukarı uç ~94°, aşağı uç ~−68° (kemik zincirinin toplamı); kuyruk Brake ve Parachute'ta ±38–40° açılır.

## Harcama
- **Meshy: 25 kredi** (aday 1: 20, aday 2: 5). Bakiye 855 → 830. Bütçe 200.
- **fal: sefer 2'de 0 $.** Sefer 1 (konsept görselleri): 1,12 $. Bütçe 3 $.
- Gemini uygulaması: konsept görselleri (Safa üretti); Antigravity kotası kullanılmadı.

## Bilinen sorunlar
- İlk taslak kalitesi: katlı kanat (Idle) arkaya doğru yığılan siyah tüylerle okunuyor ama biraz kaba. Uyluk, dikdörtgen kutu gibi.
- Parmaklar tek `Toe` kemiğinde sert; ayak yuvarlanması (heel-toe) yok.
- Crash'te takla biraz mekanik; ses ve toz/tüy efekti Unity tarafında eklenecek.
- `Takeoff` ve `Glide_PitchUp`'ta bacak tam açıklığa dayanıyor (ayak hedefi milimetre kısa kalıyor), gözle fark edilmez.
- Kuyruk yelpazesi yandan bakınca ince çizgi gibi (düz levha tüyler); arkadan ve üstten iyi okunuyor.
- Gaga: alt çene `Beak` kemiğiyle açılır, ağız içi yok (açılınca boşluk görünür).

## Dosyalar
- Kaynak: `ArtSource/Stork/Storky_v2/Storky_v2.blend` (+ `scripts/`, `_ham/`, `Storky_v2_Palette.png`)
- Unity: `UnityProject/Assets/_Game/Art/Stork/v2/Storky_v2.fbx`, `Storky_v2_Palette.png`
- Teslim: bu klasör: `render/` (oyun kamerası, ön, yan, 3/4), `kontak_oyun_kamerasi.png`, `kontak_uc_pozlar_3q.png`, `kontak_yerde_ve_ucus.png`
