# Dalga 01 · Şerit A · StorkPrototype bölmesi ve girdi dosyası

- **Motor:** claude-kodcu
- **Çalışma klasörü:** ..\Storky-wt\d01-A
- **Dal:** dalga/01-A
- **Rapor:** .orkestra/dalga-01/raporlar/A.md

## Amaç
Paralel çalışmayı güvenli kılmak için `StorkPrototype.cs` (478 satır) sorumluluklarına göre bölünür; oynanış hissi **birebir** aynı kalır. Girdi eylemleri koddan `InputSystem_Actions.inputactions` dosyasına taşınır. Önce `.orkestra/dalga-01/sozlesme.md` dosyasını oku ve ona uy.

## Sözleşme
`sozlesme.md` başlıkları: "Temel karar", "Ortak tipler", "Girdi (Şerit A)". Özet: `StorkPrototype` MonoBehaviour olarak kalır (adı, dosyası, `.meta`'sı, public alanları değişmez); beş yeni sınıf düz C# sınıfıdır ve `StorkPrototype` tarafından oluşturulur.

## Sahip olduğun yollar
- `UnityProject/Assets/_Game/Scripts/*.cs` (ve yeni dosyaların `.meta`'ları)
- `UnityProject/Assets/InputSystem_Actions.inputactions`
- `UnityProject/Assets/_Game/Editor/Dalga01_Sahne*`

`StorkPrototypeSetup.cs`, `StorkIslandSetup.cs`, `StorkMotionCalibration.cs`, sahne ve Prefab dosyalarına DOKUNMA. Unity'yi açma.

## Okuyacağın dosyalar
- `UnityProject/Assets/_Game/Scripts/StorkPrototype.cs` (asıl iş)
- `FlightPauseMenu.cs` (yalnızca `StorkPrototype` ile bağını anlamak için), `FlightBinding.cs`, `FlightSettings.cs`, `StorkUpdraft.cs`
- `UnityProject/Assets/_Game/Editor/StorkPrototypeSetup.cs`, `StorkIslandSetup.cs`, `StorkMotionCalibration.cs` (yalnızca hangi üyeleri kullandıklarını görmek için)
- `AGENTS.md` madde 11: kodu işlevine göre grupla, her gruba kısa Türkçe başlık yorumu koy, dosya içinde satır sonu ve başlık biçimini tutarlı tut.

## Yapılacaklar
1. `StorkInput`, `StorkMotor`, `StorkCamera`, `StaminaRingView`, `StorkAnimation` sınıflarını ayrı dosyalarda oluştur, ilgili alan ve metotları taşı. `StorkPrototype` serileştirilmiş ayarları tutar, `Update`/`LateUpdate`'te alt sınıfları aynı sırayla çağırır, mevcut public API'yi (özellikler, `TryFlap`, `ResetPlayer`, `AddUpdraft`, `ClearUpdraft`) korur.
2. Davranış değişmemeli: aynı sayılar, aynı çağrı sırası, aynı `dt` ve `Lerp` kullanımı. Taşıma sırasında "iyileştirme" yapma.
3. `.inputactions` içine "Stork" haritasını ekle (sözleşmedeki bağlamalarla). `StorkPrototype`'a `public InputActionAsset actions;` ekle; `StorkInput` dolu asset'ten, boşsa kod-içi yedekten kursun.
4. `Dalga01_SahneGirdi.cs` menü betiğini yaz (Editor klasöründe; menü `Storky/Dalga 01/Sahne: Girdi asset'ini bağla`). Betik `FlightTest` sahnesini ve `StorkPlayer.prefab`'ı açıp `actions` alanını bağlar, kaydeder. Çalıştırma.

## Kabul ölçütleri
- [ ] Beş yeni sınıf ayrı dosyada, `StorkPrototype.cs` belirgin biçimde kısalmış.
- [ ] `StorkPrototype` adı, GUID'i ve mevcut public alanları değişmemiş (`git diff` ile göster).
- [ ] Setup/Calibration/Island Editor betikleri değişmeden derlenir (kullandıkları üyeler yerinde).
- [ ] "Stork" haritası `.inputactions` içinde, geçerli JSON.
- [ ] `FlightBinding`/`FlightPauseMenu` hâlâ `InputActionMap` "Stork" ile çalışır.
- [ ] Menü betiği yazılmış; çalıştırılmamış.
- [ ] Unity açılmaz; sözdizimi ve tip kullanımını elle denetle. Derleme Faz 2'de batchmode'da yapılır.

## Bitince
Raporu `.orkestra/sablonlar/rapor.md` şablonuyla `.orkestra/dalga-01/raporlar/A.md` olarak yaz, kendi dalına commit at, push atma.
