# Dalga 01 · Şerit D1 · Rapor (yalnızca analiz, kod değişmedi)

## Yapılan
- Hedef dosyaların tamamı okundu (StorkPrototype, StorkInput, StorkMotor, StorkCamera, StaminaRingView, StorkAnimation, FlightBinding, FlightSettings, FlightPauseMenu.Tick, StorkUpdraft, IslandViewSettings), `InputSystem_Actions.inputactions` "Stork" haritası ve ProjectSettings kontrol edildi.
- Sonuç: **kodu okuyarak tek bir kesin kök neden kanıtlanamadı.** Klavye yoluna özgü, her karede çalışan pahalı bir kod (Find, GetComponent, LINQ, `.material`, her kare mesh üretimi) bulunmadı. Gamepad/klavye farkını açıklayan tek yapısal fark **fare + OS girdi hattı**; bu yüzden adaylar ölçümle ayrılmalı.

## Ortam bulguları (kanıtlı)
- `ProjectSettings.asset:929` `activeInputHandler: 1` = yalnızca yeni Input System (eski Input Manager yok, "Both" değil).
- Projede `*.inputsettings.asset` yok → Input System varsayılanları: Dynamic Update, `maxEventBytesPerUpdate`/`maxQueuedEventsPerUpdate` varsayılan, background behavior varsayılan. Özel ayar yok.
- `QualitySettings.asset`: seviye 0 `vSyncCount: 0`, seviye 1 (aktif, `m_CurrentQuality: 1`) `vSyncCount: 1`. Ama `FlightSettings.Apply()` (FlightSettings.cs:53-58, `StorkPrototype.Awake`) vsync/`targetFrameRate`'i PlayerPrefs'e göre yeniden ayarlıyor (varsayılan vsync kapalı, fps=180). `IslandViewSettings.OnEnable` (IslandViewSettings.cs:21-22) ise **`vSyncCount=1; targetFrameRate=60`** zorluyor ve FlightTest sahnesinde kamerada bu bileşen var (1 eşleşme). Hangisinin son yazdığı Awake/OnEnable sırasına bağlı: **varsayım**, ölçümle (FPS tavanı 60 mı 180 mi) netleşir. Girdi türüyle ilgisi yok ama "50 altı" yorumunu etkiler (tavan 60 ise küçük bir dalgalanma bile 50'ye iner).
- Güncelleme düzeni: girdi okuma, `body.Move` ve animatör parametreleri `Update` içinde (StorkPrototype.cs:86-100); kamera ve halka `LateUpdate` içinde (102-108). Input System Dynamic Update'te → aynı karede tutarlı; gecikme/titreme üretecek bir mod uyuşmazlığı **yok** (FixedUpdate/Manual kullanılmıyor).

## Kök neden adayları (olasılığa göre)

### 1. Fare girdi hattı yükü (fare + klavye birlikte; "klavye yolu" aslında klavye+fare) (varsayım, en olası)
- Dosya: StorkInput.cs:38 (`foreach a in Map.actions: a.performed += DetectDevice`), :94-98 (`DetectDevice`, fare olaylarında `context.ReadValueAsObject()` Vector2'yi kutular), `Look` eylemi `<Mouse>/delta` (inputactions "Look" ilk bağlama).
- Ne yapıyor: Her fare delta olayı `Look.performed` tetikler; her biri için eylem durum makinesi + callback + kutulama (~24 B). Yüksek yoklama hızlı farede (1000-8000 Hz) kare başına onlarca-yüzlerce olay → GC.Alloc sivri artışı ve olay işleme süresi. Gamepad'de kare başına tek stick olayı var.
- Neden klavyeye özgü görünüyor: oyuncu WASD ile yürürken/uçarken aynı anda fareyi oynatıyor (kamera için). Gamepad testinde fare hiç kullanılmadı.
- Doğrulanabilir tahmin: Profiler'da `StorkInput.DetectDevice` ve/veya `InputSystem` olay işleme (PlayerLoop `PreUpdate.NewInputUpdate`) süresinin fare hareketiyle orantılı artması; `GC.Alloc` sütununda kare başına çok sayıda küçük ayırma; FPS fare oynatılmadığında normale dönmesi.
- Çürütme ölçütü: Fare dururken yalnızca WASD ile de FPS < 50 ise bu aday tek başına yetersiz. `NewInputUpdate` < 0,2 ms ve DetectDevice GC.Alloc ~0 ise elenir.

### 2. Editor'e özgü fare/klavye OS olayı yükü (varsayım)
- Dosya yok (Editor davranışı). Test Editor Game görünümünde yapıldıysa: imleç kilitliyken bile Editor OS fare/klavye mesajlarını IMGUI/Editor döngüsüne işler; gamepad bu yolu kullanmaz. Yüksek yoklama hızlı farede bilinen bir Editor FPS düşüşü kaynağıdır.
- Doğrulanabilir tahmin: Aynı sahne **Build'de** (Development Build olmayan) 50 üstünde kalır; Editor'de `EditorLoop`/`Editor.Loop` ya da `GUIView.Repaint` payı yüksek.
- Çürütme: Build'de de aynı düşüş varsa elenir.
- Not: Safa'nın Editor'de mi Build'de mi test ettiği bilinmiyor.

### 3. UI Toolkit panelinin klavye/fare olaylarını işlemesi (varsayım)
- Dosya: StaminaRingView.cs:27-38 (UIDocument + yeni `PanelSettings` örneği; sahnede EventSystem yok), FlightPauseMenu.cs:56,252,295-302 (pointer/click geri çağırmaları, duraklatılmadıkça gizli).
- Ne yapıyor: Yeni Input System ile UI Toolkit paneli fare ve klavye olaylarını kendi olay hattından alır (pointer move, key down/up, navigasyon). `staminaRing.pickingMode=Ignore` ve kök `Ignore`, ama panel yine de olay üretip dağıtır; her tuş/fare olayı panel `Update` döngüsünde iş yapabilir.
- Neden klavyeye özgü: Gamepad olayları aynı yolu daha seyrek kullanır.
- Tahmin: Profiler'da `UIElements`/`UIR`/`Panel.Update` altında fare/tuş hareketiyle artan süre.
- Çürütme: Bu işaretleyicilerde ihmal edilebilir süre.

### 4. Halka güncellemesi taban maliyeti (ayırt edici DEĞİL ama eşik düşürücü, kanıtlı kod / varsayım etkisi)
- Dosya: StaminaRingView.cs:44-112 (her `LateUpdate`): her `Renderer` için `mesh.bounds` + 8 × `WorldToScreenPoint`, `style.left/top/width/height` her kare, kare başına `Rect`/`Vector2` yığın dışı (struct, ayırma yok). `MarkDirtyRepaint` yalnızca stamina değişince/uyarıda (106-111) → yerde (stamina dolu) çizim yok; havada glide'da stamina +1,2/s değişiyor → kare başına yeniden çizim (`DrawStaminaRing` painter2D arc, mesh üretimi).
- Neden klavyeyle özdeş: gamepadde de aynı çalışır. Karakter renderer sayısı (`GetComponentsInChildren<Renderer>(true)`) bilinmiyor → maliyet **bilinmiyor**; yüksekse tek başına 50 altına inmeye yaklaşıp aday 1/2/3'ün üstüne eklenir.
- Tahmin: `StaminaRingView.UpdateStaminaRing` Profiler'da > 0,3 ms; havada `UIR` mesh üretimi görünür.
- Çürütme: < 0,1 ms ve `DrawStaminaRing` yok denecek kadar az.

### 5. Kamera titremesi: kare süresi dalgalanması (kanıtlı mantık; kök neden değil, sonuç)
- StorkCamera.cs:46: `1-Mathf.Exp(-69*dt)` ≈ 0,97-0,99 → bağlayıcı neredeyse yok, kamera karakteri birebir izler; kamera sırası doğru (hareket `Update`, kamera `LateUpdate`). Dolayısıyla klavye yönünden gelen bir "yumuşatma" titremesi kodda yok. Gözlenen titreme, FPS dalgalanması + animatör `groundSpeed`/`Walk` geçişi ile (StorkAnimation.cs:38-43, `CrossFadeInFixedTime` mod değişince) birlikte düzensiz kare süresinin görsel sonucu olması en olası. Dijital girdide `mode` Walk/Idle sık değişiyor (tek tuş vuruşları), stick'te daha yumuşak: küçük ek etki (varsayım).

## Çürütülenler
- **İpucu 1 (DetectDevice her karede alloc):** *Kısmen doğru ama ana neden olamaz.* Fare yolunda `ReadValueAsObject()` kutulama gerçekten var (StorkInput.cs:96). Ancak **gamepad yolu daha pahalı**: `SetDevice` (StorkInput.cs:100-105) her gamepad `performed`'inda `layout+" "+product+" "+manufacturer` birleştirip `ToLowerInvariant()` ile 4-5 string ayırır ve gamepadde Move/Look stick `performed`'ı hareket sürdükçe kare başı gelir. Gamepadde sorun yoksa string/kutu ayırmasının tek başına FPS'yi 50 altına indirmesi beklenmez. Fare yolundaki fark yalnızca **olay sayısı** (kare başına çok olay). Yani "bellek ayırma" değil, "olay sayısı" aday 1'de ana unsur.
- **İpucu 2 (Family her karede UI/simge güncelliyor):** *Çürütüldü.* `Family`/`DeviceFamily` kodda hiçbir yerden okunmuyor (grep: yalnızca StorkPrototype.cs:25 özelliği; FlightPauseMenu, StaminaRingView, StorkCamera okumuyor). Cihaz değişimi hiçbir UI/simge yeniden çizimi tetiklemez. Yalnızca `SetDevice` içindeki string işi var (yukarıda).
- **Kamera/hareket kodunda pahalı yol (ipucu 3):** *Çürütüldü.* `Find*`, `GetComponent*` (Update/LateUpdate içinde), `Camera.main`, LINQ, `.material`, string birleştirme `Update`/`LateUpdate` yolunda yok (`Camera.main` yalnızca Awake'te). Tek kare başı fizik çağrısı `StorkCamera.PositionCamera` içindeki `Physics.SphereCast` (StorkCamera.cs:53); gamepadde de aynı çalışır. `StorkAnimation.UpdateAnimation` karşılaştırması `string` eşitliği (`mode=="Walk"` vb.), ayırma yok.
- **Eski Input Manager ile "Both" (ipucu 5):** Çürütüldü (`activeInputHandler: 1`).
- **Güncelleme modu uyuşmazlığı:** Çürütüldü (hepsi Update/LateUpdate, Dynamic Update).
- **`FlightBinding.Capture` / `FlightPauseMenu.Tick` her karede:** Çürütüldü. `Capture` yalnızca ayar menüsünde atama diyaloğunda çalışır; `Tick` yalnızca duraklatılmışken (StorkPrototype.cs:88-92) çalışır, oyun sırasında hiç çağrılmaz. (Tick içinde `Keyboard.current.allKeys` dolaşımı da yalnızca Capture/menüde.)

## Gamepad / klavye farkı
Gamepad testinde değişen tek şey: **fare ve klavye cihazları** (OS mesajları, yüksek hızlı fare olayları, UI Toolkit'in fare/tuş olayları, Editor'ün fare mesajları). Kod tarafında yalnızca fareye özgü yollar: `Look` `<Mouse>/delta` bağlaması ve `DetectDevice` içindeki fare dalı. Bu fark en iyi **aday 1 + 2 + 3** ile açıklanıyor; **kesin olarak ayırt edilemedi** (ölçüm gerekir). "Klavye" diye söylenen durumda fare de kullanılıyor olabilir; bu Safa'ya sorulmalı.

## Refaktör öncesi aynı davranış (git ile doğrulandı)
`git show 18e8f47:.../StorkPrototype.cs` (refaktör a12ac53'ten önce) içinde aynı kod mevcut: `DetectDevice` satır 137-139 (fare kutulaması dahil), `performed += DetectDevice` satır 101, `activeControl?.device is Gamepad` 161/163, `SphereCast` 321, `WorldToScreenPoint` 375/388. Yani davranış refaktörden önce de vardı; refaktör taşıma birebirdi.

## Önerilen düzeltme (YAZILMADI, yalnızca tarif)
- Aday 1: `DetectDevice` içinde önce `context.control.device is Mouse` ise **hiçbir şey okumadan** (kutulama yok) hemen dön, yalnızca `Mouse.current.delta` büyüklüğü gerekirse `((Vector2Control)context.control).ReadValue()` yerine `context.ReadValue<Vector2>()` (kutulamasız). Daha iyi: `performed` aboneliğini kaldırıp `InputSystem.onActionChange` ya da `InputSystem.onAnyButtonPress` / `Look.activeControl.device` ile **kare başına bir kez** cihaz ailesini güncelle. `Family` zaten hiçbir yerde okunmuyor; kullanılana kadar abonelik tamamen kaldırılabilir (en küçük güvenli değişiklik).
- Aday 1 (ek): `SetDevice` içinde cihaz değişmediyse erken dön (`lastDevice == device`); string üretimini cihaz başına bir kez yap.
- Aday 2: Kod değişikliği yok; Build ile doğrula.
- Aday 3: Halka için ayrı `PanelSettings`'e `targetTexture`/`sortingOrder` ile sınırlı alan; olay maliyeti ölçülüp gerekirse paneli pointer/keyboard olaylarından ayırmak (Unity sürümüne bağlı seçenek, Safa ölçümüne göre karar).
- Aday 4: Renderer sınır hesabını her 2-3 karede bir yap ya da tek `bodyBone` + sabit yarıçapla değiştir; `style.width/height` yalnızca değişince yaz.
- IslandViewSettings vs FlightSettings: vsync/fps tek yerde belirlenmeli (karar gerektirir, Şef'e).

## Safa'dan istenecek ölçüm
Unity Profiler (Window > Analysis > Profiler), **Deep Profile kapalı**, CPU Usage, Timeline değil **Hierarchy** görünümü, sütunlar: `Total`, `Self`, `GC Alloc`, `Calls`. Her senaryoda ~10 sn kayıt, sonra FPS en düşük bir kareyi seç.
1. Senaryo A: yalnızca WASD, **fareye hiç dokunmadan** (yerde 10 sn, havada 10 sn).
2. Senaryo B: WASD yok, yalnızca fare ile kamerayı çevir.
3. Senaryo C: WASD + fare birlikte (düşüşü gördüğün durum).
4. Senaryo D: gamepad (karşılaştırma).
Her senaryoda bak:
- `PlayerLoop > PreUpdate > NewInputUpdate` (Total ms, Calls).
- `PlayerLoop > Update.ScriptRunBehaviourUpdate > StorkPrototype.Update` ve altında `StorkInput.DetectDevice` (Calls sayısı ve GC Alloc).
- `PlayerLoop > PreLateUpdate.ScriptRunBehaviourLateUpdate > StorkPrototype.LateUpdate` ve `StaminaRingView.UpdateStaminaRing` (Self ms).
- `UIElements`/`UIR`/`Panel.Update` satırları (Total ms).
- Kare başına en yüksek `GC.Alloc` kaynağı ve `Gfx.WaitForPresentOnGfxThread` / `Camera.Render` (CPU mu GPU mu sınırlı).
- Üst çubukta Frame time (ms) ve FPS sayısı.
Ayrıca:
5. Aynı senaryoyu Editor'de ve **Build'de** (Development Build kapalı) FPS sayacıyla karşılaştır; aday 2'yi ayırır.
6. Oyun içi FPS tavanını not et (60 mı 180 mi): `FlightSettings.fps` ve `IslandViewSettings` çatışması için.
7. Window > Analysis > Input Debugger > Devices > Mouse: fare yoklama hızını ve Events/frame sayısını (`Window > Analysis > Input Debugger` içindeki "Options > Event Count" yoksa Profiler `NewInputUpdate` Calls yeter) not et; fare modeli ve yoklama hızını (Hz) yaz.
Karar tablosu: A kötü ve B iyi → gamepad farkı klavye olayı/UI; B kötü ve A iyi → aday 1 (fare olay sayısı); yalnızca Editor'de kötü → aday 2; `UpdateStaminaRing` > 0,5 ms → aday 4 de uygulanmalı.

## Değişen dosyalar
- Yalnızca `.orkestra/dalga-01/raporlar/D.md` (kaynak dosya değişmedi).

## Kabul ölçütleri
| Ölçüt | Durum |
|---|---|
| Hiçbir kaynak dosya değişmedi | karşılandı (yalnızca rapor commit'lendi) |
| En az üç aday dosya:satır kanıtıyla; ipucu 1 ve 2 doğrulandı/çürütüldü | karşılandı (aday 1-4; ipucu 1 kısmen doğru/ana neden değil, ipucu 2 çürütüldü) |
| Gamepad/klavye farkı açıklandı | kısmen karşılandı (fare/OS girdi hattı hipotezi; kesinleştirmek için ölçüm gerek) |
| Refaktör öncesi davranış git ile doğrulandı | karşılandı (18e8f47) |
| Ölçüm isteği adım adım | karşılandı |

## Safa'nın test etmesi gerekenler
- Yukarıdaki A/B/C/D Profiler senaryoları ve Editor-Build karşılaştırması; "klavye" testinde fare de oynatılıyor muydu, söyle.

## Unity adımları
- Yok.

## Harcama
- Yok.

## Sözleşme sorunu
- Yok. (Gözlem: vsync/`targetFrameRate` iki yerde, `FlightSettings.Apply` ve `IslandViewSettings.OnEnable`, çelişkili yazılıyor; sahip karar gerektirir.)

## GDD önerisi
- Yok.
