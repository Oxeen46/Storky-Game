<div align="center">

# 📒 Storky · Çalışma günlüğü

[Güncel durum](#guncel-durum) · [Proje kararları](#proje-kararlari) · [İş sırası](../.orkestra/PANO.md) · [Dosya haritası](#dosya-haritasi) · [Model standardı](MODEL_STANDARDI.md) · [Dalga arşivi](arsiv/DALGALAR.md) · [Oturum arşivi 1–6](arsiv/OTURUMLAR.md)

</div>

<a id="guncel-durum"></a>

## 🎮 Güncel durum

| Alan | Devralırken bilinmesi gereken |
| --- | --- |
| 🧭 **Son kayıt** | **Son dalga:** henüz yok (dalga düzeni 28.11.2026’da başladı, [PANO](../.orkestra/PANO.md)). **Son oturum:** [Oturum 6](arsiv/OTURUMLAR.md#oturum-6) · İnsan Adası A–J greybox’ı Blender’da yeniden kuruldu ve ayrı bir Unity sahnesine aktarıldı. |
| 🎯 **Oyun hedefi** | Windows PC’de stilize low poly uçuş ve keşif. Leylek, bebek üretim ve kargolama şirketindeki terfi yarışında ilerler. Dünya ve görev tasarımı [GDD’de](Storky_GDD.pdf). |
| 🏝️ **Oynanabilir sahneler** | [FlightTest](../UnityProject/Assets/_Game/Scenes/FlightTest.unity) · 600×600 m Kuş Adası, fabrika avlusu başlangıcı. [HumanIsland](../UnityProject/Assets/_Game/Scenes/HumanIsland.unity) · Yaklaşık 1.500×1.200 m İnsan Adası greybox’ı, meydan başlangıcı. |
| 🪽 **Çalışan hareket** | Hızla eşleşen yürüyüş, kalkış ve tek vuruşlu kanat çırpma, otomatik süzülme, stamina, gövde merkezli Air Roll, dalıştan toparlanma ve serbest fare kamerası. Deniz teması oyuncuyu sahnenin başlangıç noktasına döndürür. |
| ⏸️ **Duraklatma ve ayarlar** | `Esc` ve `Start / Options` sabit. Ses, Grafik, Kontroller ve Kamera sayfaları var. Ana menüye dönme düğmesi pasif. Oyuncu tercihleri yerelde saklanıyor. |
| 🧩 **Tasarımda bekleyenler** | Ana menü, adalar arası geçiş, küçük keşif adaları, iç mekânlar, hikâye, görev, diyalog ve kayıt sistemleri. |
| 🧰 **Teknik ortam** | Unity 6000.3.27f1, URP 17.3.0, Input System 1.20.1. [Editor sürümü](../UnityProject/ProjectSettings/ProjectVersion.txt) · [Paket manifesti](../UnityProject/Packages/manifest.json) · [Paket kilidi](../UnityProject/Packages/packages-lock.json) |
| 🧪 **Test durumu** | FlightTest menü akışı ve yatay dönüş çarpanı doğrulandı. HumanIsland Play modunda meydan zemini, takip kamerası ve ada animasyonu kontrol edildi. İnsan Adası uçuş ve iniş rotası, klavyedeki takip takılması, Windows ekran seçenekleri ve hedef donanım ölçümü bekliyor. |

<a id="proje-kararlari"></a>

## 🧭 Proje kararları

**🟢 Geçerli** · uygulanan proje yönü. **🟡 Deneme** · uygulanan ve geri bildirimle ayarlanabilen değer. **🔵 Plan** · tasarım kapsamı. **⚪ Açık** · karar veya doğrulama bekliyor.

| Konu | Durum | Şu an geçerli karar veya açık nokta | Dayanak |
| --- | --- | --- | --- |
| Hedef platform | 🟢 Geçerli | Önce Windows PC. | [Oturum 2](arsiv/OTURUMLAR.md#oturum-2) |
| Kaynak düzeni | 🟢 Geçerli | Tek repo. Düzenlenebilir Blender kaynakları `ArtSource/`, Unity ve FBX çıktıları `UnityProject/` altında. Ölçek 1 Unity birimi = 1 m. `.blend` ve `.fbx` için Git LFS, Unity varlıkları için eşleşen `.meta` dosyaları. | [Oturum 1](arsiv/OTURUMLAR.md#oturum-1) · [Oturum 2](arsiv/OTURUMLAR.md#oturum-2) |
| Görsel yön ve ada kapsamı | 🟢 Geçerli | Oyun sıcak ve stilize low poly hedefliyor. Karakter ve ada sıfırdan tasarlanabilir. Nihai biçim, oranlar ve yerleşim oyun kamerası ve oynanış ihtiyaçlarına göre seçilir. | [GDD](Storky_GDD.pdf) · [Oturum 3](arsiv/OTURUMLAR.md#oturum-3) |
| Karakter aktarımı | ⚪ Açık | Üretim rig’i ve klip düzeni gerekli pozlar, geçişler ve hareket sistemiyle uyum sınandıktan sonra seçilecek. Mevcut aktarımın teknik ayrıntıları oturum arşivinde. | [Oturum 2](arsiv/OTURUMLAR.md#oturum-2) · [Oturum 3](arsiv/OTURUMLAR.md#oturum-3) |
| Hareket ve giriş | 🟢 Geçerli | Fare kamerası tuş tutmadan çalışır. Air Roll gövde ekseninde döner, rotaya otomatik sapma eklemez ve giriş bırakıldığında açıyı korur. Kanat vuruşu stamina harcar. Dalıştan toplanan destek stamina olmadan kullanılabilir. Hava akımı ilave stamina doldurmaz. | [Kontroller](../README.md#kontroller) · [Oturum 3](arsiv/OTURUMLAR.md#oturum-3) |
| Hareket dengesi | 🟡 Deneme | Yürüyüş 1,4 m/s, azami hava hızı 62 m/s, Air Roll 220°/s. Yatay uçuş dönüş çarpanı 0,5×–4×, varsayılan 2×. Kanat vuruşunun ileri katkısı 5,5 m/s. Dalış desteği birikime göre en fazla 11 m/s katkı sağlar ve 2 s sürer. | [Oturum 3](arsiv/OTURUMLAR.md#oturum-3) · [Oturum 5](arsiv/OTURUMLAR.md#oturum-5) |
| Duraklatma ve ayarlar | 🟢 Geçerli | Donmuş sahne yarı saydam menünün arkasında kalır. Ayarlar üç sütunda kategori, değer ve açıklamayı gösterir. Duraklatma sabit, diğer etkin hareket tuşları yeniden atanabilir. Grafik kalitesi ile çevre ve müzik seviyeleri tercih olarak saklanır. | [Oturum 5](arsiv/OTURUMLAR.md#oturum-5) |
| Deniz ve görünürlük | 🟡 Deneme | Unity’de kamerayı takip eden iki üçgenli dokusuz deniz, sis ve tek yönlü güneş. Görüş 3.000 m, küçük detay 330 m, ev üst sınırı 1.500 m, gölge 110 m. Hedef donanımda ölçülecek. | [Oturum 3](arsiv/OTURUMLAR.md#oturum-3) |
| Dünya ve oyun döngüsü | 🔵 Plan | İki ana ada ve küçük keşif adaları, terfi yarışı, görevler, kasaba etkileşimleri ve mini oyunlar. Uygulama sırası kullanıcıyla belirlenecek. | [GDD](Storky_GDD.pdf) |
| İnsan Adası greybox’ı | 🟡 Deneme | A–J yerleşimi ayrı HumanIsland sahnesinde. Metre ölçekli Blender kaynağı, ayrı statik ve hareketli FBX, ortak gri materyaller ve paylaşılan konut/ağaç meshleri kullanılır. | [Oturum 6](arsiv/OTURUMLAR.md#oturum-6) |
| Kamera ve performans hedefi | 🟢 Geçerli | Oyuncu leyleği yakın üçüncü şahıs kameradan izler. Ryzen 3 1200 / Radeon RX 560 sınıfı Windows PC’de yoğun oynanışta 180 FPS hedeflenir (kare başına yaklaşık 5,56 ms). Ölçümde kullanılacak çözünürlük ve kalite seviyesi açık. | [GDD, s. 6](Storky_GDD.pdf#page=6) · [Oturum 4](arsiv/OTURUMLAR.md#oturum-4) |
| Modelleme ve optimizasyon | 🟢 Geçerli | Model üretiminde ve YZ’ye verilen tariflerde aşağıdaki [model standardı](MODEL_STANDARDI.md) uygulanır. | [Oturum 4](arsiv/OTURUMLAR.md#oturum-4) |
| Dayanıklılık göstergesi | 🟢 Geçerli | Sol üst bilgi paneli kaldırıldı. Leyleğin gövdesini takip eden halka ekrana göre dik kalır ve modelin ekran sınırlarının dışına yerleşir. Kalan kanat vuruşu hakkı sıfırsa kırmızı, birse turuncu, iki ve üzeriyse yeşil. Yetersiz dayanıklılıkla vuruş denenirse kırmızı halka yanıp söner. | [Oturum 4](arsiv/OTURUMLAR.md#oturum-4) |
| Oyun modu ve dağıtım | ⚪ Açık | Oyun modu, ekipte inceleme düzeni, dağıtım ve varlıkların yeniden kullanım koşulları belirlenmeyi bekliyor. | [GDD](Storky_GDD.pdf) · [Oturum 1](arsiv/OTURUMLAR.md#oturum-1) |
| Belgeler ve Git | 🟢 Geçerli | Güncel kararlar burada, oturumlar tarihsiz arşivde tutulur. README renkli GitHub şablonunu kullanır. Kullanıcı GDD’yi elden geçirir ve commit/push işlemlerini yürütür. | [Ajan rehberi](../AGENTS.md) |
| Geliştirme düzeni | 🟢 Geçerli | Yapay zekâ orkestrası: Claude Opus şef, Claude Sonnet ve Gemini şeritleri, dalga başına bir dal ve squash merge’lü PR. Unity Editor, seçimler ve push kullanıcıda. Ayrıntı: [KARARLAR](../.orkestra/KARARLAR.md). | Dalga düzeni (28.11.2026) |

Karar değiştiğinde ilgili satırın durumunu, kararını ve dayanağını güncelle. Neden değiştiğini [dalga arşivindeki](arsiv/DALGALAR.md) kısa kayda ekle.

<a id="siradaki-isler"></a>

## 🛠️ İş sırası

İş sırası ve dalga planları artık [.orkestra/PANO.md](../.orkestra/PANO.md) dosyasında. Bu bölümdeki eski liste oraya taşındı.

<a id="dosya-haritasi"></a>

## 🗺️ Dosya haritası

| İş | Başlangıç noktası |
| --- | --- |
| Sahneyi oynat, başlangıcı veya çevreyi incele | [FlightTest](../UnityProject/Assets/_Game/Scenes/FlightTest.unity) · [BirdIsland Prefab](../UnityProject/Assets/_Game/Prefabs/BirdIsland.prefab) · [StorkPlayer Prefab](../UnityProject/Assets/_Game/Prefabs/StorkPlayer.prefab) |
| İnsan Adası sahnesi ve aktarım dosyaları | [HumanIsland](../UnityProject/Assets/_Game/Scenes/HumanIsland.unity) · [Blender kaynağı](../ArtSource/Environment/HumanIsland/Storky_HumanIsland.blend) · [Statik FBX](../UnityProject/Assets/_Game/Art/Environment/HumanIsland/Storky_HumanIsland.fbx) · [Hareketli FBX](../UnityProject/Assets/_Game/Art/Environment/HumanIsland/Storky_HumanIsland_Motion.fbx) |
| Girişler, hareket, kamera, stamina ve dalış | [StorkPrototype.cs](../UnityProject/Assets/_Game/Scripts/StorkPrototype.cs). Prototipin tuş eşlemeleri bu dosyada oluşturuluyor (Dalga 1’de bölünecek). |
| Duraklatma, ayarlar ve tuş atamaları | [FlightPauseMenu.cs](../UnityProject/Assets/_Game/Scripts/FlightPauseMenu.cs) · [FlightSettings.cs](../UnityProject/Assets/_Game/Scripts/FlightSettings.cs) · [FlightBinding.cs](../UnityProject/Assets/_Game/Scripts/FlightBinding.cs) · [FlightPause.uss](../UnityProject/Assets/_Game/Resources/FlightPause.uss) |
| Yürüyüş, Animator ve kalibrasyon | [Stork.controller](../UnityProject/Assets/_Game/Animations/Stork.controller) · [Yürüyüş klibi](../UnityProject/Assets/_Game/Animations/Stork_Walk_GroundMatched.anim) · [StorkMotionCalibration.cs](../UnityProject/Assets/_Game/Editor/StorkMotionCalibration.cs) |
| Su, sis, gökyüzü, görünürlük ve hava akımı | [InfiniteOcean.cs](../UnityProject/Assets/_Game/Scripts/InfiniteOcean.cs) · [IslandViewSettings.cs](../UnityProject/Assets/_Game/Scripts/IslandViewSettings.cs) · [StorkUpdraft.cs](../UnityProject/Assets/_Game/Scripts/StorkUpdraft.cs) · [Shader’lar](../UnityProject/Assets/_Game/Shaders/) · [Ada URP varlığı](../UnityProject/Assets/_Game/Island_RenderPipeline.asset) |
| Leyleği veya adayı modelle ve içe aktar | [Leylek Blender](../ArtSource/Stork/Stork_Hero_Lite.blend) → [Unity karakter varlıkları](../UnityProject/Assets/_Game/Art/Stork/) · [Ada Blender](../ArtSource/Environment/BirdIsland/Storky_BirdIsland.blend) → [Unity ada varlıkları](../UnityProject/Assets/_Game/Art/Environment/BirdIsland/) |
| Editör üzerinden yeniden kurulum | [StorkIslandSetup.cs](../UnityProject/Assets/_Game/Editor/StorkIslandSetup.cs) ada sahnesini yeniden kurar. [StorkPrototypeSetup.cs](../UnityProject/Assets/_Game/Editor/StorkPrototypeSetup.cs) ilk eğitim alanının kurulumudur. |
| Orkestra: iş sırası, kararlar, dalga klasörleri | [PANO](../.orkestra/PANO.md) · [KARARLAR](../.orkestra/KARARLAR.md) · `.orkestra/dalga-NN/` |
| Dış varlık lisansları ve GDD önerileri | [CREDITS](../CREDITS.md) · [GDD önerileri](GDD_ONERILERI.md) |

> [!IMPORTANT]
> Test için kayıtlı `FlightTest`’i aç ve Play’e bas. `StorkIslandSetup.Build()` sahnedeki Stork Player dışındaki kök nesneleri kaldırır ve sahneyi kaydeder. Hareket kalibrasyonu da klip, Prefab ve sahneyi kaydeder. Bu araçları kullanmadan önce ilgili kodu ve çalışma ağacını incele. Unity Pipeline ve Blender MCP bağlantıları çalışma alanına göre yeniden doğrulanır.

<a id="oturum-arsivi"></a>

## 🗃️ Arşiv

- [Dalga arşivi](arsiv/DALGALAR.md) · 28.11.2026’dan itibaren her dalganın kısa kaydı.
- [Oturum arşivi 1–6](arsiv/OTURUMLAR.md) · Codex dönemi oturumları, değiştirilmeden taşındı.
