# Dalga 01 · Şerit B · asmdef, şablon kalıntıları, paketler, build listesi betiği

- **Motor:** claude-kodcu
- **Çalışma klasörü:** ..\Storky-wt\d01-B
- **Dal:** dalga/01-B
- **Rapor:** .orkestra/dalga-01/raporlar/B.md

## Amaç
Projenin derleme yapısını (asmdef) kurmak, Unity şablonundan kalan dosyaları ve gereksiz paketleri temizlemek, build sahne listesini FlightTest + HumanIsland yapacak bir Editor menü betiği yazmak. Oyun davranışı değişmez. Önce `.orkestra/dalga-01/sozlesme.md` dosyasını oku ve ona uy.

## Sözleşme
`sozlesme.md` başlığı "Klasör ve asmdef (Şerit B)" ve yol sahipliği tablosu.

## Sahip olduğun yollar
- `UnityProject/Assets/_Game/Scripts/*.asmdef`, `UnityProject/Assets/_Game/Editor/*.asmdef`, `UnityProject/Assets/_Game/Tests/`
- `UnityProject/Packages/manifest.json`, `UnityProject/Packages/packages-lock.json`
- `UnityProject/Assets/TutorialInfo*` (klasör ve `.meta`), `UnityProject/Assets/Readme.asset*`, `UnityProject/Assets/Scenes/SampleScene*`
- `UnityProject/Assets/_Game/Editor/Dalga01_Build*`

Şerit A `Scripts/*.cs`, `InputSystem_Actions.inputactions` ve `Editor/Dalga01_Sahne*` dosyalarında çalışıyor: dokunma. `StorkPrototypeSetup.cs`, `StorkIslandSetup.cs`, `StorkMotionCalibration.cs` dosyalarına, `FlightTest`/`HumanIsland` sahnelerine ve Prefab'lara dokunma. Unity'yi açma.

## Okuyacağın dosyalar
- `UnityProject/Packages/manifest.json`, `packages-lock.json`
- `UnityProject/ProjectSettings/EditorBuildSettings.asset` (yalnızca oku; betik bunu Editor'da değiştirecek)
- `UnityProject/Assets/_Game/Editor/*.cs` ve `Scripts/*.cs` içindeki `using` satırları (asmdef referansları için)
- `AGENTS.md` madde 11

## Yapılacaklar
1. Üç asmdef: `Storky.Runtime`, `Storky.Editor`, `Storky.Tests` (sözleşmedeki yerlerde, `.meta` dosyalarıyla; GUID'ler benzersiz). Referanslar `Scripts/` ve `Editor/` kodunun `using` satırlarından çıkar (Input System, URP, UI Toolkit/UGUI vb.). Test asmdef'i EditMode, `UNITY_INCLUDE_TESTS` koşullu, `nunit.framework.dll` ve `UnityEngine.TestRunner`/`UnityEditor.TestRunner` referanslı.
2. `TutorialInfo` klasörü, `Readme.asset`, `SampleScene` (ve hepsinin `.meta`'ları) silinir. `SampleScene`'e bağlı başka dosya varsa bul ve birlikte sil. Başka yerden referans verilip verilmediğini `grep` ile kontrol et.
3. `manifest.json` ve `packages-lock.json` içinden `com.unity.visualscripting`, `com.unity.collab-proxy`, `com.unity.multiplayer.center` çıkarılır. Bunlara bağımlı başka paket varsa lock dosyasında kontrol et ve raporla; JSON geçerli kalsın.
4. `Dalga01_BuildListesi.cs`: menü **`Storky/Dalga 01/Build listesini ayarla`**. `EditorBuildSettings.scenes` listesini `Assets/_Game/Scenes/FlightTest.unity` ve `Assets/_Game/Scenes/HumanIsland.unity` (bu sırayla) olacak şekilde ayarlar. Sahne yolları yoksa hata verir. Çalıştırma.

## Kabul ölçütleri
- [ ] Üç asmdef var, `.meta`'ları var, referansları kodla tutarlı, JSON geçerli.
- [ ] Şablon kalıntıları silinmiş, kalan dosyalarda silinenlere referans yok.
- [ ] `manifest.json` ve `packages-lock.json` geçerli JSON, üç paket çıkmış.
- [ ] Menü betiği yazılmış; çalıştırılmamış.
- [ ] Unity açılmaz; sözdizimi ve asmdef referanslarını elle denetle. Derleme Faz 2'de batchmode'da yapılır.

## Bitince
Raporu `.orkestra/sablonlar/rapor.md` şablonuyla `.orkestra/dalga-01/raporlar/B.md` olarak yaz, kendi dalına commit at, push atma.
