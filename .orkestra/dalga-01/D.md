# Dalga 01 · Şerit D1 · Klavye yolundaki performans sorununun kök neden analizi (YALNIZCA ANALİZ)

- **Motor:** claude-kodcu
- **Çalışma klasörü:** ..\Storky-wt\d01-D
- **Dal:** dalga/01-D
- **Rapor:** .orkestra/dalga-01/raporlar/D.md

## Amaç
Safa FlightTest'te test etti: **gamepad ile her şey sorunsuz ve FPS iyi. Klavyede WASD kullanılınca kamera titriyor ve FPS 50'nin altına düşüyor; hem yerde hem havada.** Bu yalnızca kamera yumuşatması değil, klavye yoluna özgü gerçek bir performans sorunu gibi görünüyor. Bu sorun refaktörden önce de vardı (taşıma davranışı birebir korudu). Görevin: kök nedeni **kodu okuyarak** bulmak ve kanıtlarıyla yazmak. **Hiçbir kaynak dosyayı değiştirme.** Düzeltme ayrı bir tur olacak.

## Sahip olduğun yollar
- Yalnızca `.orkestra/dalga-01/raporlar/D.md` (rapor). Başka hiçbir dosyayı değiştirme, oluşturma veya silme. Unity'yi açma.

## Okuyacağın dosyalar
- `UnityProject/Assets/_Game/Scripts/StorkPrototype.cs`, `StorkInput.cs`, `StorkMotor.cs`, `StorkCamera.cs`, `StaminaRingView.cs`, `StorkAnimation.cs`, `FlightPauseMenu.cs`, `FlightSettings.cs`, `FlightBinding.cs`, `StorkUpdraft.cs`
- `UnityProject/Assets/InputSystem_Actions.inputactions` (yalnızca "Stork" haritası)
- `UnityProject/ProjectSettings/` altında: `InputManager.asset`, `ProjectSettings.asset` (Active Input Handling, `activeInputHandler`), `QualitySettings.asset` (vSyncCount), `TimeManager.asset`, ve varsa Input System ayarı (`UnityProject/Assets/*.inputsettings.asset` ya da `ProjectSettings/InputSystem*`; update mode, `maxEventBytesPerUpdate`, `maxQueuedEventsPerUpdate`, "background behavior")
- Git geçmişi (`git log`, `git blame`) ile bu davranışın refaktör öncesinde de aynı olduğunu doğrula (`StorkPrototype.cs` için `18e8f47`/önceki sürüm).

## Neyi araştırıyoruz: ipuçları (DOĞRULANMAMIŞ; kanıt bulursan doğrula, bulamazsan "çürütüldü" de)
Safa'nın ipucu: klavye+fare birlikteyken aktif cihaz değişimi her karede UI/simge güncellemesi veya bellek ayırma tetikliyor olabilir.
Şefin ilk okuması:
1. `StorkInput.DetectDevice` her Map eyleminin `performed` olayına bağlı. `Mouse` olaylarında `context.ReadValueAsObject()` Vector2'yi kutular (heap ayırma), yüksek yoklama hızlı farede kare başına çok olay olabilir.
2. `Look` eylemi `<Mouse>/delta`: fare ile kamera dönerken her kare `performed` tetiklenir. Cihaz ailesi değişiyorsa (`Family`) bir şey her karede yeniden mi çiziliyor veya string mi üretiliyor? `Family` kimlerce okunuyor? (`StorkPrototype.DeviceFamily`, `FlightPauseMenu`, stamina halkası).
3. Klavye ile hareket tamamen dijital (0/1) girdi: yön değişimi ani. Bu hareket/kamera kodunda her karede pahalı bir yol açıyor mu? (`SphereCast` her kare, `Physics.*` çağrıları, `Find*`, `GetComponent*`, `Camera.main`, LINQ, string birleştirme, `new` ayırmaları, `Renderer`/`Material` erişimi (örn. `.material` örnek üretir), UI Toolkit'te her karede `MarkDirtyRepaint` veya mesh üretimi.)
4. `StaminaRingView.UpdateStaminaRing` her kare `WorldToScreenPoint`, karakter `Renderer`'larından sınır hesabı, vb. Klavye yolunda bu daha sık veya daha pahalı mı çalışıyor? Duraklatma menüsü `FlightPauseMenu.Tick` her karede ne yapıyor?
5. Projede Input System güncelleme modu (Dynamic Update / Fixed Update / Manual), `ProjectSettings` içinde `activeInputHandler` (eski Input Manager ile birlikte "Both" mı?), VSync ve `Application.targetFrameRate`. Kamera `Update` yerine `LateUpdate` içinde, girdi ise başka güncelleme modunda ise titreme/gecikme yaratabilir mi? `body.Move` hangi güncellemede, kamera hangi güncellemede?
6. Gamepad ile klavye arasındaki **farkı** açıkla: neden gamepad'de sorun yok? (Hangi kod yolu yalnızca fare/klavye ile çalışıyor?) En iyi hipotez bu farkı açıklayan olmalı.

## Çıktı (rapor biçimi)
`.orkestra/sablonlar/rapor.md` şablonuyla, ek olarak şu bölümler:
- **Kök neden adayları (olasılığa göre sıralı):** her biri için dosya:satır, ne yaptığı, neden klavye yoluna özgü olduğu, **doğrulanabilir tahmin** ("bu doğruysa Profiler'de şunu görmeliyiz") ve çürütme ölçütü.
- **Çürütülenler:** hangi ipucunu neden elediğin.
- **Önerilen düzeltme (YAZMA, yalnızca tarif):** her aday için en küçük güvenli değişiklik.
- **Safa'dan istenecek ölçüm (varsa):** Unity Profiler'da tam olarak neye bakılmalı (hangi satır/işaretleyici, hangi sütun, hangi senaryo), böylece adayları ayırt edebilelim.
- Kanıtlanamayanları "varsayım" diye açıkça işaretle. Tahmin ile bulguyu karıştırma.

## Kabul ölçütleri
- [ ] Hiçbir kaynak dosya değişmedi (`git status` yalnızca rapor dosyasını gösterir).
- [ ] En az üç aday dosya:satır kanıtıyla yazıldı; ipucu 1 ve 2 açıkça doğrulandı veya çürütüldü.
- [ ] Gamepad/klavye farkı açıklandı veya "açıklanamadı" denmiş.
- [ ] Refaktör öncesi aynı davranışın var olduğu git geçmişiyle doğrulandı.
- [ ] Ölçüm isteği varsa adım adım ve belirsizliksiz.

## Bitince
Raporu yaz, kendi dalına yalnızca rapor dosyasını commit at (`Co-Authored-By: Claude Sonnet 5.5 <noreply@anthropic.com>` ekle), push atma.
