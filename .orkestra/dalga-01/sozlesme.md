# Dalga 01 · Sözleşme

> Tüm şeritler buna birebir uyar. Değişiklik yalnızca Şef tarafından yapılır.

## Temel karar: `StorkPrototype` MonoBehaviour olarak KALIR
`FlightTest.unity` ve `Prefabs/StorkPlayer.prefab` içinde `StorkPrototype` serileştirilmiş durur. Sahne ve Prefab dosyaları Editor dışından düzenlenmez. Bu yüzden:
- `StorkPrototype` sınıf adı, dosya adı (`StorkPrototype.cs`, `.meta` GUID'i dahil), `public` alan adları ve türleri **değişmez**. Serileştirilmiş alanlar aynı yerde kalır.
- Yeni beş sınıf (`StorkInput`, `StorkMotor`, `StorkCamera`, `StaminaRingView`, `StorkAnimation`) **MonoBehaviour değil, düz C# sınıfıdır**. `StorkPrototype` bunları `Awake` içinde oluşturur ve `Update`/`LateUpdate` içinde sırayla çağırır. Sahnede yeni bileşen gerekmez.
- Diğer dosyaların kullandığı üyeler `StorkPrototype` üzerinde aynen durur: `StorkUpdraft` → `AddUpdraft/ClearUpdraft`; Editor betikleri → `visual`, `animator`, `followCamera`, `walkSpeed`, `flightSpeed`, `maxAirSpeed`, `environmentMask`, `walkCycleSpeed`, `rollRate`, `pitchRate`, `flapSpeedImpulse`, `flapLiftImpulse`, `recoverySpeedImpulse`, `recoveryLift`, `recoveryDuration`; ayrıca `TryFlap`, `ResetPlayer` ve okunabilir durum özellikleri.
- `StorkPrototypeSetup.cs`, `StorkIslandSetup.cs`, `StorkMotionCalibration.cs` dosyalarına dokunulmaz. Dokunmak gerekirse işi durdur, raporun "Sözleşme sorunu" bölümüne yaz.
- Davranış birebir korunur: sayılar, sıra, `dt` kullanımı, `Lerp` katsayıları değişmez. Bu bir taşıma, yeniden yazma değil.

## Ortak tipler
| Ad | Dosya | Görev |
|---|---|---|
| `StorkPrototype` (kalır) | `Scripts/StorkPrototype.cs` | Serileştirilmiş ayarlar, açık API, alt sınıfların koordinasyonu |
| `StorkInput` | `Scripts/StorkInput.cs` | Eylem kurulumu, `Move/Look/Flap/Dive/AirRoll/Pause` okuma, cihaz ailesi (`DeviceFamily`) ve imleç |
| `StorkMotor` | `Scripts/StorkMotor.cs` | `SimulateGround`, `SimulateFlight`, `TryFlap`, updraft, stamina, iniş, `body.Move` |
| `StorkCamera` | `Scripts/StorkCamera.cs` | `PositionCamera`, `PreviewCamera`, FOV, çarpışma, yaw/pitch |
| `StaminaRingView` | `Scripts/StaminaRingView.cs` | `CreateStaminaRing`, `UpdateStaminaRing`, `DrawStaminaRing`, çakışma yardımcıları |
| `StorkAnimation` | `Scripts/StorkAnimation.cs` | `UpdateAnimation`, `ApplyBodyPose`, animatör hash alanları |

## Girdi (Şerit A)
- `Assets/InputSystem_Actions.inputactions` içine **"Stork"** adlı yeni bir Action Map eklenir (mevcut `Player`/`UI` haritalarına dokunulmaz). Eylemler ve bağlamalar koddakiyle birebir aynı: `Move` (2D vektör, WASD + `<Gamepad>/leftStick`, deadzone 0.16–0.95), `Look` (`<Mouse>/delta` + `<Gamepad>/rightStick`), `Flap` (Space, buttonSouth), `Dive` (LeftShift, buttonEast), `AirRoll` (1D eksen Q/E, leftShoulder/rightShoulder), `Pause` (Escape, Start).
- `StorkPrototype`'a **`public InputActionAsset actions;`** alanı eklenir. `StorkInput`: `actions` doluysa "Stork" haritasını ondan alır, boşsa şimdiki kod-içi kurulumu **yedek** olarak kullanır. Harita adı "Stork" kalır: `FlightBinding` ve `FlightPauseMenu` bu `InputActionMap`'e bağlıdır.
- Asset'i sahneye ve Prefab'a bağlayan menü betiği: `Assets/_Game/Editor/Dalga01_SahneGirdi.cs`, menü **`Storky/Dalga 01/Sahne: Girdi asset'ini bağla`** (`FlightTest` sahnesindeki ve `StorkPlayer.prefab` içindeki `StorkPrototype.actions`). Betik yazılır, **çalıştırılmaz**. Yedek kod Faz 2'de kaldırılır.

## Klasör ve asmdef (Şerit B)
- `Assets/_Game/Scripts/Storky.Runtime.asmdef` (`Storky.Runtime`), `Assets/_Game/Editor/Storky.Editor.asmdef` (`Storky.Editor`, yalnızca Editor, Runtime'a bağlı), `Assets/_Game/Tests/EditMode/Storky.Tests.asmdef` (`Storky.Tests`, EditMode, Runtime'a bağlı, test-framework referanslı). Gereken diğer referansları (Input System, URP vb.) B koddaki `using` satırlarından belirler.
- Şerit A yeni `.cs` dosyalarını yalnızca `Assets/_Game/Scripts/` altına koyar; asmdef onları otomatik kapsar.

## Şerit → yol sahipliği
| Şerit | Motor | Sahip olduğu yollar |
|---|---|---|
| A | claude-kodcu | `UnityProject/Assets/_Game/Scripts/*.cs` (+ `.meta`), `UnityProject/Assets/InputSystem_Actions.inputactions`, `UnityProject/Assets/_Game/Editor/Dalga01_Sahne*` |
| B | claude-kodcu | `UnityProject/Assets/_Game/Scripts/*.asmdef`, `UnityProject/Assets/_Game/Editor/*.asmdef`, `UnityProject/Assets/_Game/Tests/`, `UnityProject/Packages/manifest.json`, `UnityProject/Packages/packages-lock.json`, `UnityProject/Assets/TutorialInfo*`, `UnityProject/Assets/Readme.asset*`, `UnityProject/Assets/Scenes/SampleScene*`, `UnityProject/Assets/_Game/Editor/Dalga01_Build*` |
| C | gemini-hydrogen | `.gitattributes`, `docs/KURULUM_GIT.md` |

Çakışma yok: A `.asmdef`'e, B `Scripts/*.cs` ve `Dalga01_Sahne*` dosyasına dokunmaz.
