---
name: model-hatti
description: Storky için bir 3D model (çevre, bina, dekor, karakter, hayvan) üretilecek, Meshy'den model alınacak, Blender'da temizlenecek, iskelet veya animasyon yapılacak ya da bir model Unity'ye aktarılacakken kullan.
---

# Model hattı

Yeni model bu sırayla üretilir, adım atlanmaz.

**Onarım** (var olan modelde yüz, cam, normal, boya, küçük parça düzeltmesi): yalnızca standardın ilgili bölümünü oku, 4. adımdan başla; biçim belirgin değişmiyorsa konsept ve ayrı onay gerekmez, sonuç Safa'ya topluca gösterilir. Sonra 7. adım.

## 0. Hazırlık
1. [MODEL_STANDARDI](../../../docs/MODEL_STANDARDI.md)'nın ilk sayfasını ve oradaki tabloda işine denk gelen bölümleri oku. Karakterse [HIKAYE](../../../docs/HIKAYE.md) bölüm 4 ve 23'ü, KARARLAR'da "Karakter görünüşü"nü de oku.
2. Bütçeyi (bölüm 4), ölçüyü (bölüm 3) ve palet satırını (bölüm 7) belirle.
3. Renk yalnızca paletten alınır; "boya", "texture'la", "renklendir" her zaman palete boyamak demektir. Çevre, bina ve dekor `UnityProject/Assets/_Game/Textures/Palet_Dunya.png`; leylek, kuş, insan ve hayvan `Palet_Karakter.png`. Hangi hücrenin ne olduğu [Palet düzeni](../../../docs/Paletler/PaletDuzeni.md)'nde ve aynı klasördeki etiketli paletlerde; renk kodları ve adlar `Kaynak/Blender/PaletUret.py`'de. Gereken renk yoksa modele başka renk ya da doku verilmez: önce `PaletUret.py`'de boş hücreye eklenir, `uret()` çalıştırılır, etiketli paletler yenilenir. Meshy dokusu, vertex rengi, ayrı materyal veya elle çizilmiş doku kullanılmaz.
4. Varlık klasörü: `Documents/Others/Storky-Others/Varliklar/<VarlikAdi>/`. Bu varlığın bütün ham dosyaları (konsept, Meshy çıktısı, `.blend`, `.fbx`, önizleme) bu klasörde, alt klasör açmadan, OKUBENI'deki adlandırmayla durur.

## 1. Yol kararı
Safa'ya tek satır yaz: "Yol: …, çünkü …". Sırayla bak:

| Yol | Ne zaman |
| --- | --- |
| A · Hazır model | Standarda uyan CC0 model varsa (Blender MCP `search_assets`: Poly Pizza, Poly Haven). CC-BY ise önce Safa'ya sor. Kullanılan her hazır model [CREDITS](../../../CREDITS.md)'e yazılır. |
| B · Blender'da elle | Basit geometrik parçalar: duvar, çit, kaya, arazi, modüler bina kiti, bulut, iskele, basit dekor. Bunlar Meshy'ye gönderilmez. |
| C · Meshy | Organik biçimler, simge yapılar ve elle yapılması uzun sürecek karmaşık modeller. |
| D · Blender betiği | Bütün karakterler: leylek `LeylekKadro.py`, insan `InsanUret.py`. Ölçüden kurulur; renk sınırı kenar halkasıdır (standart bölüm 6). Meshy yalnızca biçim kalıbı ve insanda iskelet verir. |

## 2. Konsept (C ve D yolunda)
- `gorsel-istek` tarifiyle konsept üret. Karakterde önden, yandan ve arkadan görünüm; insan T-pozunda, kuş kanatları açık.
- Safa seçip onaylar; seçilen dosyanın adına `_SECILDI` eklenir. Onaydan önce Meshy'ye geçme.

## 3. Meshy (yalnızca C yolunda)
- `meshy_image_to_3d`, `file_path` ile seçilen konsept. `model_type: smart-topology`; dekor ve yapı `meshy-t2`, karakter kalıbı `meshy-t2.5`; `target_polycount` bütçenin üst sınırı; `should_texture: false` (5 kredi). İnsan karakterde `pose_mode: t-pose`.
- Harcama: bakiye 200 krediye inene kadar sormadan; altına düşürecek işlemi önce Safa'ya sor (KARARLAR "Harcama").
- Hata veya zaman aşımında yeni görev açmadan önce `meshy_list_tasks` ile eski görevi kontrol et.
- Çıktıyı `meshy_download_model` ile `save_to` vererek varlık klasörüne GLB olarak indir: `<tarih>_<VarlikAdi>_Meshy_Ham.glb`.

## 4. Blender
- Blender bağlı değilse Safa'dan Blender'ı açıp eklentide Connect'e basmasını iste.
- Sırayla: içe aktar → ölçek, yön, pivot (bölüm 3) → temizlik (bölüm 6) → bütçeye indir (bölüm 4) → renkleri palete bağla (bölüm 7; karakterde sonradan boyama yok, parça adıyla kurulurken) → çarpışma mesh'i (bölüm 10).
- Kaydetmeden önce kontrol için kurulan kamera, ışık, zemin ve ölçü silüetini sil. `.blend` dosyasında yalnızca model ve çarpışma mesh'i kalır.
- FBX'i bölüm 11'deki ayarla dışa aktar. Önizleme görselini ayrı PNG olarak kaydet.

## 5. İskelet ve animasyon (gerekiyorsa)

| Tür | İskelet | Animasyon |
| --- | --- | --- |
| Kuşlar (Storky, leylekler, Pip, kuş NPC'ler) | Blender'da elle, bölüm 8. Adlı leylekler Storky'nin iskeletini paylaşır. | Blender'da elle; dönerken yatma gibi katmanlar Unity'de kodla. |
| İnsanlar | Temel gövdeyi GLB olarak Meshy'ye bir kez ver (`meshy_rig`); beş siluet bu iskeleti paylaşır, ağırlıkları betik verir. | Meshy hazır kütüphanesi (`meshy_list_animations` → `meshy_animate`); bir kez yapılır, bütün insanlar paylaşır. |
| Hayvanlar | Blender'da basit iskelet. | Birkaç kısa döngü, Blender'da. |
| Hareketli dekor (değirmen, bayrak) | Yok. | Unity'de shader veya kodla. |

- Rig ve animasyon dosyaları link olarak gelir; varlık klasörüne indir.
- Her animasyonun kısa önizleme videosunu çıkar.

## 6. Safa'nın onayı
Önizleme görselini (ve varsa animasyon videolarını) seçim sayfasıyla göster. Onay gelmeden Unity'ye geçme.

## 7. Unity ve teslim
1. FBX → `UnityProject/Assets/_Game/Models/<Tur>/`; `.blend` repoya girmez → `Others/Storky-Others/KaynakBlend/`. Modeli üreten betik varsa `Kaynak/Blender/`'e.
2. İçe aktarma ayarları bölüm 11'deki tabloya göre; materyal projedeki `Dunya` veya `Karakter`.
3. Bölüm 12'deki kabul listesini tek tek kontrol et; oyun kamerasından ekran görüntüsü al.
4. Commit at.
