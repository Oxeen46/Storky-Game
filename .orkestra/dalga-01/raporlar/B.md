# Dalga 01 · Şerit B · Rapor

## Yapılan
- Üç asmdef (+ .meta, benzersiz GUID): Storky.Runtime, Storky.Editor (yalnızca Editor), Storky.Tests (EditMode, UNITY_INCLUDE_TESTS, nunit).
- Referanslar `using` satırlarından: Unity.InputSystem, Unity.RenderPipelines.Core.Runtime, Unity.RenderPipelines.Universal.Runtime. UnityEngine.UIElements motor modülüdür, ek referans gerekmez.
- TutorialInfo, Readme.asset, SampleScene silindi. Boş kalan `Assets/Scenes.meta` de silindi. Silinenlere kalan referanslar: `Assets/Settings/SampleSceneProfile.asset` (yalnızca ad, bozulmaz), `ProjectSettings.asset` içindeki `templateDefaultScene` (zararsız), `EditorBuildSettings.asset` (menü betiği düzeltecek).
- manifest ve lock dosyalarından visualscripting, collab-proxy, multiplayer.center çıkarıldı. Bunlara bağımlı başka paket yok (lock'ta yalnızca kendi bağımlılıkları vardı). JSON geçerli (node ile doğrulandı).
- `Dalga01_BuildListesi.cs` yazıldı, çalıştırılmadı.

## Değişen dosyalar
- Scripts/Storky.Runtime.asmdef(+meta), Editor/Storky.Editor.asmdef(+meta), Tests/ ve Tests/EditMode/ (+meta), Tests/EditMode/Storky.Tests.asmdef(+meta)
- Editor/Dalga01_BuildListesi.cs(+meta)
- Packages/manifest.json, packages-lock.json
- Silinenler: Assets/TutorialInfo*, Readme.asset*, Scenes/SampleScene*, Scenes.meta

## Kabul ölçütleri
| Ölçüt | Durum |
|---|---|
| Üç asmdef, meta, tutarlı referans, JSON | karşılandı (derleme doğrulanmadı) |
| Şablon kalıntıları silindi | karşılandı |
| Üç paket çıkmış, JSON geçerli | karşılandı |
| Menü betiği yazılmış, çalıştırılmamış | karşılandı |
| Unity açılmadı | karşılandı |

## Safa'nın test etmesi gerekenler
- Unity açılışında derleme hatası yok mu (asmdef'e geçişte Storky.Runtime, Assets/_Game/Scripts dışındaki kodu görmez; Editor betikleri Runtime'a bağlı).
- Test asmdef'i Test Runner'da görünüyor mu.

## Unity adımları (varsa menü yolları)
- Storky/Dalga 01/Build listesini ayarla

## Harcama (kredi / kota)
- Yok

## Sözleşme sorunu (varsa)
- Yok. Not: Editor asmdef'i koda `Storky` namespace'i gerektirmez; ancak mevcut Editor betikleri Runtime tiplerine ad alanı olmadan erişiyorsa derlenir (global ad alanı Runtime'dan görünür).
