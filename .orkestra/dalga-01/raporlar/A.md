# Dalga 01 · Şerit A · Rapor

## Yapılan
- `StorkPrototype.cs` 478 satırdan 139 satıra indi. MonoBehaviour olarak kaldı; serileştirilmiş alanlar aynı yerde, yeni alan `public InputActionAsset actions;` en sona eklendi.
- Beş düz C# sınıfı ayrı dosyalara taşındı: `StorkInput` (eylemler, cihaz ailesi, imleç; asset doluysa `Instantiate` ettiği kopyadan "Stork" haritasını alır, yoksa kod-içi yedek), `StorkMotor` (yürüyüş, uçuş, TryFlap, updraft, stamina, iniş, `body.Move`, Reset), `StorkCamera` (bakış yaw/pitch, PositionCamera, önizleme), `StaminaRingView`, `StorkAnimation` (animatör, gövde pozu).
- Davranış taşıma: sayılar, `dt`, `Lerp` katsayıları ve Update çağrı sırası korundu (pause, reset, bakış, move, motor.Tick, animasyon; LateUpdate: gövde pozu, kamera, halka). `warningTime` motorda tutulur (TryFlap yazar, halka okur ve düşürür).
- Public API aynı: özellikler, `TryFlap`, `ResetPlayer`, `AddUpdraft`, `ClearUpdraft`. Setup/Island/Calibration'ın kullandığı üyeler yerinde.
- `InputSystem_Actions.inputactions` içine "Stork" haritası eklendi (Move, Look, Flap, Dive, AirRoll, Pause; sözleşmedeki bağlamalar, deadzone 0.16-0.95). Move parça adları "Up/Down/Left/Right" ve AirRoll "negative/positive": `FlightBinding` etiketleri bunlara bağlı. JSON doğrulandı (node ile parse; haritalar Player, UI, Stork). Satır sonları dosyanın indeks biçimine (LF) uygun, diff yalnızca +282 satır.
- `Dalga01_SahneGirdi.cs` yazıldı, çalıştırılmadı.

## Değişen dosyalar
- `UnityProject/Assets/_Game/Scripts/StorkPrototype.cs` (değişti)
- Yeni: `StorkInput.cs`, `StorkMotor.cs`, `StorkCamera.cs`, `StaminaRingView.cs`, `StorkAnimation.cs` (+ `.meta`)
- `UnityProject/Assets/InputSystem_Actions.inputactions`
- Yeni: `UnityProject/Assets/_Game/Editor/Dalga01_SahneGirdi.cs` (+ `.meta`)

## Kabul ölçütleri
| Ölçüt | Durum (karşılandı / karşılanmadı / test edilemedi) |
|---|---|
| Beş sınıf ayrı dosyada, StorkPrototype kısaldı | karşılandı (478 -> 139 satır) |
| StorkPrototype adı, GUID, public alanlar değişmemiş | karşılandı (`.meta` dokunulmadı; yalnızca `actions` eklendi) |
| Setup/Calibration/Island derlenir | elle denetlendi, derleme test edilemedi (Faz 2) |
| "Stork" haritası geçerli JSON | karşılandı |
| FlightBinding/FlightPauseMenu "Stork" InputActionMap ile çalışır | karşılandı (`input.Map` verilir; elle denetim) |
| Menü betiği yazıldı, çalıştırılmadı | karşılandı |
| Unity açılmadı | karşılandı; derleme yapılmadı |

## Safa'nın test etmesi gerekenler
- Menü betiğinden önce (yedek yol) ve sonra (asset yolu): yürüyüş, kalkış, kanat vuruşu, dalış, roll, duraklatma menüsü ve tuş yeniden atama, halka konumu, kamera hissi eskisiyle aynı mı.
- Gamepad takılıp çıkarılınca cihaz ailesi simgeleri.

## Unity adımları (varsa menü yolları)
- `Storky/Dalga 01/Sahne: Girdi asset'ini bağla` (FlightTest sahnesi ve StorkPlayer.prefab'a `actions` bağlar; açık sahneyi kaydetmeyi sorar).

## Harcama (kredi / kota)
- Yok.

## Sözleşme sorunu (varsa)
- Yok. Notlar: (1) Asset kullanılırken `Object.Instantiate` ile kopya alınır, `.inputactions` dosyasındaki durum çalışma zamanında kirlenmez. (2) Bash'in heredoc'u ve Python bu ortamda çalışmadı, dosyalar Write/Edit ile yazıldı. (3) Derleme hatası riski: `StorkPrototype.Settings` internal, tek assembly içinde kullanılıyor; B'nin asmdef'i Scripts'i tek assembly yaparsa sorun yok.

## GDD önerisi (varsa)
- Yok.
