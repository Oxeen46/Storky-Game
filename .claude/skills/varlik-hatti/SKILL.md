---
name: varlik-hatti
description: Storky varlık hattı ve lisans kuralları - tarif, referans görsel, Meshy/fal ile 3D, Blender MCP ile bütçeye indirme ve palete eşleme, FBX, ses ve müzik üretimi, CC0 kaynaklar, lisans kabul/red listesi ve CREDITS.md kaydı. Model, ses veya dış kaynak gerektiğinde kullan.
---

# Varlık hattı

## 1. Tarif
Çalışma günlüğündeki **Modelleme ve optimizasyon standardı** ve **LOD0 üçgen bütçeleri** esastır. Tarifte: oynanış rolü, en yakın kamera mesafesi, aynı karedeki kopya sayısı, üçgen aralığı, tek palet materyali.

## 2. Kaynak sırası (kredi durumuna göre)
1. **Meshy** (ay sonunda sıfırlanır, önce bu): görselden 3D veya metinden 3D, 30 kredi civarı / dokulu model. Bakiyeyi işlem öncesi kontrol et.
2. **fal**: ucuz deneme için Hunyuan 3D; oyun topolojisi için Tripo. Yalnızca "Commercial use" etiketli modeller.
3. **CC0 kütüphaneler**: Quaternius, Kenney, Poly Pizza (CC0 olanlar).
4. **Blender'da prosedürel modelleme** (Claude + Blender MCP): bina, kaya, ağaç, prop.
5. Kahraman karakterler (leylek, amir): Blender'da, Safa onayıyla.

## 3. Blender'da temizleme
- Ölçek 1 birim = 1 m, orijin tabanda.
- Bütçeye indir (Decimate Planar/Collapse); oyun kamerası açısından silüeti kontrol et.
- Dokuyu at, UV'leri `Stork_Palette.png` hücrelerine yerleştir (kenardan pay bırak) → tek materyal.
- Çarpışma için gerekirse `_COL` son ekli basit mesh.
- FBX: −Z forward, Y up, Apply Transform, leaf bone kapalı, yalnızca seçili nesneler.
- Kaynak: `ArtSource/<tür>/<ad>.blend` · ham çıktı `ArtSource/_Ham/` · FBX `UnityProject/Assets/_Game/Art/<tür>/`.
- Kuş karakterleri Storky iskeletini paylaşır; insan NPC'ler Meshy rig + animasyon kütüphanesi veya Mixamo.

## 4. Ses ve müzik
- SFX: fal üzerindeki ElevenLabs Sound Effects (döngü gerekiyorsa loop seçeneği). Kısa, 2–4 varyant.
- Müzik: fal üzerindeki müzik modelleri. Döngü noktası kontrol edilir.
- Krediler bitince: Freesound (yalnızca CC0 filtresi), jsfxr (UI).
- Konuşma: gerçek seslendirme yok; mizahi "anlamsız konuşma" sesleri.
- Dosyalar `UnityProject/Assets/_Game/Audio/` altına `.ogg`.

## 5. Lisans
**Kabul:** CC0 / kamu malı · CC BY 4.0 (CREDITS'te isim) · kodda MIT, BSD, Apache-2.0 · ücretli Meshy planıyla üretilen içerik · fal'da "Commercial use" etiketli model çıktıları · Unity Asset Store lisansı.
**Red:** CC BY-NC · CC BY-ND · CC BY-SA · GPL kod · "kişisel kullanım için ücretsiz" · lisansı belirsiz her şey.
Açık kaynak AI modellerinde lisansta bölge veya kullanım kısıtı olup olmadığını kontrol et.

Her dış kaynak için `CREDITS.md`'ye bir satır: varlık · kaynak · lisans · bağlantı · tarih.

## 6. Harcama
Varlık başına 2 $ ya da 60 Meshy kredisi üstü: önce Safa onayı. Harcanan her krediyi rapora ve PANO'ya yaz.
