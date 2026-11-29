# Storky · Ajan kuralları

Storky: Windows PC için stilize low poly 3D leylek uçuş ve keşif oyunu. Unity 6000.3.27f1, URP 17.3, Input System. Ölçek: 1 Unity birimi = 1 m.

- Kaynak sırası: Safa'nın son talimatı, sonra [docs/Storky_GDD.pdf](docs/Storky_GDD.pdf) (genel tanım), sonra [docs/KARARLAR.md](docs/KARARLAR.md) (ayrıntılı kararlar). [docs/FIKIR_TASLAKLARI.md](docs/FIKIR_TASLAKLARI.md) karar değil, taslaktır. Çelişki görürsen uygulamadan önce yaz.
- Yalnızca sana verilen işi yap. Sana verilen klasör ve dosyalar dışında hiçbir şeyi değiştirme, silme veya "düzeltme". Fark ettiğin başka sorunları yalnızca raporla.
- `_Legacy/` klasörünü okuma ve referans alma.
- Git komutu çalıştırma; commit'i yalnızca ana ajan atar.
- İsimlendirme: dosya, klasör, sahne, prefab, script, sınıf ve değişken adları Türkçe kelimelerle ama Türkçe karakter olmadan (ç→c, ğ→g, ı→i, ö→o, ş→s, ü→u). Dosya ve sınıf adları PascalCase (`LeylekUcus.cs`), değişkenler camelCase. Belge içleri normal Türkçe.
- Gruplama ölçülü olsun: bir klasör ancak içinde birden çok ilişkili dosya olacaksa açılır; tek dosyalık klasör ve derin iç içe yapı kurma. Oyun varlıkları `UnityProject/Assets/_Game/` altında türe göre (Scripts, Prefabs, Scenes, Models, Materials...) toplanır.
- Unity varlıklarını `.meta` dosyalarıyla birlikte taşı. `.blend` ve `.fbx` Git LFS'tedir. Library, Temp, Logs ve `.blend1` depoya girmez.
- Kod: sınıf alanlarını ve metotları sorumluluğa göre grupla; her grubun başına kısa Türkçe yorum başlığı koy, gruplar arasında boş satır bırak.
- Bitince kısa Türkçe özet yaz: ne değişti (dosya listesi), nasıl kontrol edildi, ne kaldı.
