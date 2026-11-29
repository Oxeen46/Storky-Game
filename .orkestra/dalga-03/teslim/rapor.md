# Dalga 3 teslim raporu · Oyuncu leyleği v2

## Ne yapıldı
Plan: `docs/TEKNIK_TASARIM.md`. Dal `dalga/03`, adım başına yerel commit.
1. Eski leylek kodu, eski prefab ve eski Editor betikleri silindi; Cinemachine 3.1.8 eklendi; `StorkIslandSetup` yalnızca adayı kuruyor.
2. `StorkTuning`, `FlightModel`, `GroundModel`, `StaminaModel`, `CrashRules` + EditMode testleri.
3. `Storky.inputactions` (gamepad + klavye/fare) ve `StorkInputReader`.
4. FBX/palet içe aktarma kuralları (25 klip), `Storky.controller` (4 katman, 21 parametre), `Wings.mask`, `Head.mask`.
5. `StorkController`, `StorkAnimatorDriver`, `Storky.prefab`, `StorkTuning.asset`, `Storky_v2.mat`.
6. `Thermal`, `CheckpointService`, `CheckpointMarker`, `ScreenFader`, `StorkEvents` + test 14.
7. `StorkCameraRig` (iki Cinemachine kamerası), `CameraSettings`, `StorkSystems.prefab`, `Thermal.prefab`.
8. `StaminaHud`, `GameSettings`, `SettingsMenu` (UXML/USS), `SettingsBinder`.
9. FlightTest ve HumanIsland sahnelerine yerleştirme (Unity bağlantısı + `Storky/Dalga 03/...` menü betikleri).

## Değişen sahneler
- `FlightTest.unity`: eski Stork Player ve Coastal Updraft kaldırıldı; Storky, StorkSystems, CheckpointMarker, Thermal (r12, h50, başlangıca ~40 m) eklendi; Main Camera'ya CinemachineBrain.
- `HumanIsland.unity`: Storky, StorkSystems, CheckpointMarker (meydan, çeşme yakını), Thermal (r20, h60, başlangıca 60 m) eklendi; Main Camera'ya CinemachineBrain.

## Test sonuçları
- Derleme: hatasız.
- EditMode (1. çalıştırma, adım 2 sonrası): 35/35 geçti. Son çalıştırma (sonda): **41/41 geçti**.
- Play testi yapılmadı (kural gereği); ekran görüntüsü alınmadı.

## Belgeden sapmalar ve verilen kararlar
1. **Thrust (test 7):** 14→18 m/s ~3,5 sn değeri yalnızca düz uçuşta (θ=0) çıkıyor. Otomatik süzülme açıkken 2 m/s² itme ~17,7 m/s'de dengeleniyor; test pitch'i sabitliyor. Oyunda 18'e çıkmak için çubuk biraz ileri tutulmalı.
2. **Fren (test 8):** `s(V)/V` terimi frende hız kaybına yazılmıyor (yoksa 14→0 ~2,0–2,4 sn, tolerans dışı); hız yalnızca `-brakeDecel` ile düşüyor, kayıp dikey çöküşe gidiyor.
3. Düşük hız ölçeği V=0'da 0,6 → V=9'da 1 doğrusal; yerinde dönüş frende tam 45°/sn.
4. Stall histerezisli (<6 gir, ≥10 çık).
5. Kaldırma/su: harita sınırında oyuncu dönüşü o sürede devre dışı.
6. `ScreenFader` Canvas yerine `OnGUI` ile çiziyor (Runtime asmdef'te uGUI yok).
7. Erken `Land` tetiği (fren yaklaşması) yok; `Land` yalnızca gerçek konmada. `WingOpen` anında Flying'e geçer (0,4 sn bekleme yok); düşerken A 0,15 sn sonra geçerli.
8. `Carry` klibi FBX'te yok; Head katmanındaki Carry durumu motion'suz yer tutucu.
9. `Flap` animasyon olayı normalleştirilmiş zamanla (30 fps varsayımı) verildi; Flap klibinde olayın 10. karede olduğu kontrol edilmeli.
10. **`worldBounds`** tek bir `StorkTuning` asset'inde (varsayılan 0,0 merkez, 3000×3000 m); sahneye özel ayar yapılmadı. İki ada da bu kutuya sığıyor.
11. **HumanIsland'da eski "Coastal Updraft" ve eski oyuncu yoktu** (o termik FlightTest/Kuş Adası'ndaydı). HumanIsland termiği meydanın 60 m ilerisine konuldu, başlangıç çeşme yanındaki zemine; konumları Safa ayarlar.
12. Ayar aralıkları belgede olmayanlar: hassasiyet 0,1–5; kalite Dengeli = seviye 0, Yüksek = son seviye; kamera ölçeği 5'te belge varsayılanı.
13. Prefab kurma adımı (belge adım 4) controller'dan sonraya kaydı (controller sınıfı gerekiyordu).
14. Yeni yardımcı betikler: `StorkyWiring` (ayar bağlantısı), `StorkyScenesBuilder`, `StorkyHumanIslandStart`.

## Bilinen sorunlar
- Roll, su sıyırmasında `FlightModel.Reset` yüzünden sıfırlanıyor.
- `Crashed` durumunda leylek havada donuk bekliyor.
- Stall'dan V≈4 altında kurtulmak zor olabilir (dalış −35° kaybı karşılamıyor); Play testinde bak.
- Cinemachine Dutch işareti doğrulanmadı: sağa yatışta ufuk ters eğilirse `StorkCameraRig.UpdateLens` içinde `-target.Roll` işareti çevrilmeli.
- Kamera fare/çubuk ayrımı `Mouse.current.delta` sezgisiyle; gamepad gezinmesi (UI) doğrulanmadı.
- Ses yok (yalnızca `StorkEvents` kancaları). Dalgalar, kargo, NPC kapsam dışı.
- Unity bağlantısı sırasında `EDITOR_BLOCKED_BY_DIALOG` oluşmadı.

## Harcama
Meshy ve fal harcaması yok. Console harcaması: 8 alt ajan çalışması.

## Safa'nın Play testi (belge 17. bölüm)
1. Yerde yürüme ve koşma; ayak kayıyor mu, hız doğal mı?
2. Zıplama → A → kalkış. Duruştan ve koşarak.
3. Çubuğu bırak: leylek ~13 m/s süzülmeye oturuyor mu, dalgalanıyor mu?
4. Çubuk ileri dalış, geri tırmanış; hız ve yükseklik değişimi hissediliyor mu?
5. A ile vuruş: ağır ve belirgin mi? Arka arkaya basınca spam oluyor mu?
6. R2 ile hızlanma ve stamina göstergesi.
7. L1/R1 Air Roll: açıda kalıyor mu, mıknatıs çalışıyor mu, dönüş keskin mi?
8. L2 fren ve paraşüt; termikte asılı kalarak yükselme.
9. Konma: yavaş iniş normal, hızlı iniş kapaklanma ve yeniden doğma.
10. Suya alçak açıyla temas (sıyırma) ve suya düşme.
11. Kamera: yerde serbest, havada takip, yatış ayarı, hızla FOV.
12. Ayarlar menüsü: hepsi çalışıyor ve kaydediliyor mu?

## Kontrol turu (dal `dalga/03-duzeltme`)

Ekran görüntüleri: `.orkestra/dalga-03/teslim/kontrol/` (flighttest.png, humanisland.png; toplam 3 görüntü alındı).

### Bulunan ve düzeltilen
1. **HumanIsland'da eski "Stork Player" (Missing Prefab, guid 6be02390…)** kalmıştı; önceki raporumdaki "eski oyuncu yok" tespiti yanlıştı (nesne eksik prefab olduğu için adıyla bulunamamıştı). Silindi; "Prefab instance problem" hatası gitti. Kontrol betiği (`StorkyKontrol`) eksik prefab nesnelerini, eksik script'leri tarar: FlightTest ve `Assets/_Game/Prefabs` temiz (0), HumanIsland'da 1 eksik prefab. Sahne kökleri artık yalnızca Environment, Main Camera, Storky, StorkSystems, CheckpointMarker, Thermal. Eski kamera düzeni/UI/termik kalıntısı bulunmadı.
2. **Boş referanslar:** iki sahnede `StorkController.cameraTransform`, `StorkCameraRig.target`, `StaminaHud.controller`, `SettingsMenu.inputReader`, `SettingsBinder.menu` boştu (çalışma anında bulunuyorlardı); sahnelerde dolduruldu (`StorkyKontrolBaglanti`). Prefab'larda kalan boşlar yalnızca prefab içinde anlamsız olanlar (sahne referansları) ve fizik materyali alanları. StorkTuning, input dosyası, Animator Controller, CinemachineBrain, UXML/USS atanmış.
3. **UI Toolkit uyarısı** "No Theme Style Sheet set to PanelSettings": HUD ve menü `Resources/StorkyHudTheme.tss` temasını artık atıyor. Play'de Console'da hata/uyarı kalmadı.
4. **Kamera başlangıçta leyleğin önündeydi** olasılığına karşı: yer kamerasının yatay ekseni ilk karede leyleğin yönüne (kök yaw) hizalanıyor; `SnapGroundToHeading` artık `Heading` yerine kök yaw'ı kullanıyor (yerdeyken Heading güncel değildi, inişte yanlış arkaya kayabilirdi). Sayısal kontrol: iki sahnede kamera leyleğin 3–3,6 m arkasında, kamera yönü leylek yönüyle aynı.
5. **(a) Kamera yatış işareti:** koddan doğrulandı, değişiklik yok. Model görseli `Euler Z = -Roll` (roll+ = sağa yatış = sağ kanat aşağı); Cinemachine `Dutch` `AngleAxis(Dutch, forward)` ile uygulanıyor (kaynak: CameraState.cs). Kamera `-Roll·k` ile aynı yöne yatıyor, ufuk sağa yatışta doğru yöne eğilir. Play'de görsel doğrulanmadı (uçuş girdisi verilmedi).
6. **(b) Crash'te donma:** `Crashed` durumunda artık yer çekimiyle düşüyor, yere oturuyor (`UpdateCrashed`).
7. **(c) Su sıyırmasında Air Roll** korunuyor (`FlightModel.SetRoll`, sıyırmada Reset sonrası geri yazılıyor).
8. **(d) Flap olayı:** FBX klibi 0,9 sn, 30 fps; `OnFlapForce` olayı 0,3333 sn'de (Unity'nin okuduğu `AnimationEvent.time`), doğrulandı.

### Play kontrolü (her sahne, ~7 sn)
- FlightTest: Console'da error/exception/uyarı yok. Leylek yerde (Grounded), zeminin üstünde (yüzey üstünde 0,06 m), Animator "Idle" klibini oynuyor, kamera arkasında, HUD halkası görünüyor.
- HumanIsland: aynı; leylek meydanda çeşmenin yanındaki zeminde, kamera arkasında.
- Test: derleme temiz, EditMode 41/41 geçti.

### Kalan sorunlar
- **Idle pozunda kanatlar yukarı V şeklinde açık görünüyor** (Idle klibinin pozu; model/animasyon işi, Dalga 2 klibi). Safa karar verir (Idle'ı sıkı kanatlı yapmak ya da başka klibe geçmek).
- Termik parçacıkları düz beyaz kareler olarak görünüyor (yer tutucu).
- Ayarlar menüsü ve gamepad gezinmesi Play'de elle denenmedi; uçuş, iniş, crash ve su senaryoları girdi gerektirdiği için denenmedi.
- Yatış işareti kodla doğrulandı, ekranda doğrulanmadı.
- Önceki turdan: stall'dan V≈4 altında kurtulmak zor olabilir; `Carry` klibi yok; ses yok.
- **Safa Play testine önce `FlightTest` sahnesiyle başlamalı** (düz avlu, termik 40 m ileride); sonra HumanIsland.
