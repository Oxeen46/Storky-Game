# 📋 Storky · Orkestra panosu

> Yalnızca Şef (Opus) düzenler. İstisna: varlikci yalnızca **Blender kilidi** satırını değiştirebilir.

| | |
| --- | --- |
| 🔒 **Blender kilidi** | boş |
| 🌊 **Aktif dalga** | — |
| ⏭️ **Sıradaki dalga** | **Dalga 1 · Altyapı** (aşağıda) |
| 💰 **Kredi durumu** | Claude API 25 $ (Console) · Meshy: ay sonu sıfırlanır · fal 19,51 $ |
| 📈 **Kota notları** | Antigravity (Hydrogen/Neon) ilk hafta ölçülecek |

---

## Dalga 1 · Altyapı (hedef)

Amaç: Paralel çalışmayı güvenli hale getirmek. Oyun özelliği eklenmez, oynanış hissi değişmez.

1. Git LFS kuralları (Meshy üretiminden önce): png, tga, psd, exr, wav, ogg, mp3, glb (.gitattributes).
2. Unity Smart Merge (UnityYAMLMerge) ayarı ve kısa kurulum notu.
3. `StorkPrototype.cs` bölünmesi: StorkInput, StorkMotor, StorkCamera, StaminaRingView, StorkAnimation. Davranış birebir korunur.
4. Kamera: Cinemachine'e geçiş + klavyede takip takılmasının kök nedeni.
5. Girdiler koddan `InputSystem_Actions.inputactions` dosyasına; mevcut tuş atama sistemi çalışmaya devam eder.
6. asmdef: Storky.Runtime / Storky.Editor / Storky.Tests.
7. Şablon kalıntıları: TutorialInfo, Readme.asset, SampleScene; build listesi FlightTest + HumanIsland (Editor menü betiğiyle, Safa çalıştırır).
8. Gereksiz paketler: Visual Scripting, Collab Proxy, Multiplayer Center (manifest).
9. Uçuş matematiği için EditMode testleri.
10. Unity batchmode ile derleme ve EditMode test komutunun ilk çalıştırılması (Unity kapalıyken, Safa'ya sorarak); komut `dalga` skill'ine yazılır.
11. (Düşük öncelik) Unity Smart Merge ayarı.

Kurulumda yapıldı: belge düzeni (günlük, arşiv, model standardı), AGENTS.md revizyonu, TeamUploads klasörünün ana repodan çıkarılması.

Kabul: Unity'de derleme hatası yok · FlightTest ve HumanIsland'da uçuş hissi öncekiyle aynı (Safa testi) · testler yeşil · klavye takılması giderildi veya nedeni yazıldı.

---

## Bekleyen işler (çalışma günlüğünden taşındı, 28.11.2026)

Codex dönemindeki "Sıradaki işler" listesi, olduğu gibi. Dalgalar planlanırken buradan seçilir.

1. **Üretim temeli.** Yakın üçüncü şahıs kamerayla örnek bir çevrede uçuş ve inişi dene. Leyleğin kanat hareketi ve konacağı yüzey okunuyor mu kontrol et. Hedef sınıftaki PC’de Windows derlemesini aynı yoğun rotada ölç. Çözünürlük, kalite ayarı, ortalama FPS ve en yavaş %1’lik karelerin sürelerini kaydet. Sonuçlarla model ve çevre bütçelerini belirle.
2. **Oyun hissi.** `FlightTest`’te yeni yatay dönüş hassasiyetini, yürüyüşü, Air Roll’u ve inişi kullanıcıyla dene. Klavyede yön değiştirirken bildirilen takip takılması ile gerçek kare süresi arasındaki ilişki açık.
3. **Başka kurulumda doğrulama.** Git LFS ile temiz klondan açılışı, fiziksel gamepad ile menü kullanımını ve Windows derlemesinde ekran modu ile çözünürlük geçişlerini sına. Derlemeden önce [build sahne listesini](../UnityProject/ProjectSettings/EditorBuildSettings.asset) kontrol et. Kayıtlı listede `SampleScene` etkin.
4. **İnsan Adası saha kontrolü.** `HumanIsland` sahnesinde meydan, konut terasları, çarşı ve çiftlik üzerinden uçuş rotasını dene. Köprü yaklaşımında ve bacalar çevresinde konma yüzeylerini, yoğun uçuş açısında görünürlük eşiklerini kontrol et. Unity vertex, bellek ve çizim çağrısı sayılarını kaydet.

**Açık kaynak kontrolü.** Leyleğin Blender kaynağını yeniden dışa aktarmadan önce repodaki `.blend` ile Oturum 2’de kullanılan farklı açık kopyanın eşleşmesini doğrula.

---

## Biten dalgalar

(henüz yok)
