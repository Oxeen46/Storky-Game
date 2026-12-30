# Storky · Ajan kuralları

Storky: Windows PC için stilize low poly 3D leylek uçuş ve keşif oyunu. Unity 6000.3.27f1, URP 17.3, Input System. Ölçek: 1 Unity birimi = 1 m.

Bu dosya repoya giren her ajanın ilk okuduğu yerdir. Önce aşağıdaki kuralları, sonra yapacağın işe göre "İşe göre okunacaklar" tablosundaki belgeleri oku. Tablodaki belgeleri okumadan işe başlama; kimse hatırlatmasa da bu zorunludur.

## Kurallar

- Kaynak sırası: Safa'nın son talimatı, sonra [docs/KARARLAR.md](docs/KARARLAR.md) (ne ve neden), sonra alanının belgesi (HIKAYE, TEKNIK, MODEL_STANDARDI, KARAKTERLER, YERLESTIRME), en son [docs/Storky_GDD.pdf](docs/Storky_GDD.pdf) (kısa genel tanıtım, 30 Aralık 2026; "(eski)" adlı sürüm kullanılmaz). [docs/DURUM.md](docs/DURUM.md) içindeki "Alınacak kararlar" karar değildir. Çelişki görürsen uygulamadan önce yaz.
- Yalnızca sana verilen işi yap. Sana verilen klasör ve dosyalar dışında hiçbir şeyi değiştirme, silme veya "düzeltme". Fark ettiğin başka sorunları yalnızca raporla.
- `_Legacy/` klasörünü okuma ve referans alma.
- Alt ajanlar git komutu çalıştırmaz; commit'i yalnızca ana ajan atar.
- Antigravity'yi (`agy`) yalnızca ana ajan çalıştırır; alt ajan isen çalıştırma. Gemini CLI'ı (`gemini`) hiçbir ajan çalıştırmaz.
- Ortak araç kuralları: Unity CLI'da her komutta `--project-path UnityProject`. Blender canlı oturumdur: `read_factory_settings` çağırma, oturumu sıfırlama. Anahtar, token ve `.env` içeriğini dosyaya, commit'e veya sohbete yazma.
- İsimlendirme: dosya, klasör, sahne, prefab, script, sınıf ve değişken adları Türkçe kelimelerle ama Türkçe karakter olmadan (ç→c, ğ→g, ı→i, ö→o, ş→s, ü→u). Dosya ve sınıf adları PascalCase (`LeylekUcus.cs`), değişkenler camelCase. Belge içleri normal Türkçe; oyunda görünen metinler İngilizce ve metin tablosundadır.
- Gruplama ölçülü olsun: bir klasör ancak içinde birden çok ilişkili dosya olacaksa açılır; tek dosyalık klasör ve derin iç içe yapı kurma. Oyun varlıkları `UnityProject/Assets/_Game/` altında türe göre (Scripts, Prefabs, Scenes, Models, Materials...) toplanır.
- Unity varlıklarını `.meta` dosyalarıyla birlikte taşı. `.fbx` ve görseller Git LFS'tedir. Repoya `.blend` girmez (tek istisna `Kaynak/Blender/Storky.blend`); diğerleri `Others/Storky-Others/KaynakBlend/`'dedir. Library, Temp, Logs ve `.blend1` depoya girmez.
- Kod: sınıf alanlarını ve metotları sorumluluğa göre grupla; her grubun başına kısa Türkçe yorum başlığı koy, gruplar arasında boş satır bırak.
- Bitince kısa Türkçe özet yaz: ne değişti (dosya listesi), nasıl kontrol edildi, ne kaldı.

## İşe göre okunacaklar

Her işte bu dosya okunur. [DURUM](docs/DURUM.md)'u oturum başında yalnızca ana ajan okur; alt ajan okumaz, gereken bilgi brief'tedir (eksikse ilgili başlığı Grep ile bulup yalnızca onu okur). Belgeler uzunsa yalnızca tabloda adı geçen bölümleri oku.

| İş | Okunacaklar |
| --- | --- |
| 3D model, doku, palet, iskelet, animasyon | [MODEL_STANDARDI](docs/MODEL_STANDARDI.md) ilk sayfası ve oradaki tabloda işine denk gelen bölümler · Storky ve leyleklerde [TEKNIK](docs/TEKNIK.md) bölüm 2 · Karakter veya animasyonsa [KARAKTERLER](docs/KARAKTERLER.md) · [KARARLAR](docs/KARARLAR.md): Genel (görsel yön, renk paleti, ölçek, karakter görünüşü, hazır modeller) ve Çalışma düzeni (model onayı, model üretimi) ve Dünya · Karakterse [HIKAYE](docs/HIKAYE.md) bölüm 4 ve 23 |
| Uçuş, yerde hareket, kamera, kontroller | [KARARLAR](docs/KARARLAR.md): Uçuş, Stamina ve termik, Kontroller ve kamera, Yerde hareket, Başarısızlık ve kayıt, Reddedilenler · [TEKNIK](docs/TEKNIK.md) bölüm 3 |
| Görev, diyalog, hikâye, mini oyun | [HIKAYE](docs/HIKAYE.md) ilgili bölüm ve bölüm 13 (yapı taşları) · [ANLATIM](docs/ANLATIM.md) · [KARARLAR](docs/KARARLAR.md): Oyun ve görevler |
| Arayüz, menü, harita | [KARARLAR](docs/KARARLAR.md): Arayüz, Genel (oyun dili, geniş ekran) · [HIKAYE](docs/HIKAYE.md) bölüm 15–16 · [TEKNIK](docs/TEKNIK.md) bölüm 4 |
| Dünya, ada, yerleşim, arazi | [KARARLAR](docs/KARARLAR.md): Dünya · [YERLESTIRME](docs/YERLESTIRME.md) (Unity'de dizme kuralları) · [MODEL_STANDARDI](docs/MODEL_STANDARDI.md) bölüm 3, 4, 9, 10 · [TEKNIK](docs/TEKNIK.md) bölüm 1 · [HIKAYE](docs/HIKAYE.md) bölüm 3 ve 20 |
| Işık, son işlem, grafik ayarları, performans | [MODEL_STANDARDI](docs/MODEL_STANDARDI.md) bölüm 2, 5, 14 · [KARARLAR](docs/KARARLAR.md): Genel (gün saati, grafik ayarları, test donanımı) · [TEKNIK](docs/TEKNIK.md) bölüm 5 |
| Test, ölçüm, build | [TEKNIK](docs/TEKNIK.md) bölüm 5, 6, 8 |
| Ses ve müzik | [KARARLAR](docs/KARARLAR.md): Çalışma düzeni (ses üretimi) · [GDD](docs/Storky_GDD.pdf) bölüm 10 |
| Çizgi roman sayfaları | [ANLATIM](docs/ANLATIM.md) · [HIKAYE](docs/HIKAYE.md) bölüm 6 ve ilgili görev · [KARARLAR](docs/KARARLAR.md): Genel (anlatım) |
| Konsept ve referans görsel | [MODEL_STANDARDI](docs/MODEL_STANDARDI.md) bölüm 2 · [KARARLAR](docs/KARARLAR.md): Genel (görsel yön, ada renk kimliği, karakter görünüşü) |
| Çalışma düzeni, araçlar, harcama | [CLAUDE.md](CLAUDE.md) · [KARARLAR](docs/KARARLAR.md): Çalışma düzeni |

## Belgelerin görevi

| Belge | Ne içerir |
| --- | --- |
| [DURUM](docs/DURUM.md) | Şu anki aşama, sıradaki işler, henüz karar olmayan konular |
| [TEKNIK](docs/TEKNIK.md) | Nasıl üretilir, nerede ayarlanır, nelere dikkat edilir |
| [KARARLAR](docs/KARARLAR.md) | Onaylı bütün oyun ve çalışma kararları, konulara göre; sonunda reddedilenler |
| [MODEL_STANDARDI](docs/MODEL_STANDARDI.md) | Her 3D varlığın nasıl üretilip teslim edileceği |
| [KARAKTERLER](docs/KARAKTERLER.md) | Karakter listesi, iskeletler, klipler, üretim sırası |
| [YERLESTIRME](docs/YERLESTIRME.md) | Dünya planının Unity'de nasıl dizileceği |
| [HIKAYE](docs/HIKAYE.md) | Hikâye, karakterler, görevler, yan içerik |
| [ANLATIM](docs/ANLATIM.md) | Oyuncunun hikâyeyi ne zaman, neyle gördüğü; çizgi roman sayfalarının kuralları |
| [GDD](docs/Storky_GDD.pdf) | Oyunun genel tanımı (bilerek yüzeysel) |
| [oturumlar](docs/oturumlar/) | Her oturumda ne yapıldığı |
