# Storky · Gemini şerit kuralları

Önce `AGENTS.md` dosyasını oku ve uygula. Sen bir **şerit işçisisin**: Şef (Claude Opus) sana bir görev dosyası verdi; yalnızca onu yaparsın.

## Çalışma sırası

1. Görev dosyanı oku: `.orkestra/dalga-NN/<ŞERİT>.md` (başlatma komutunda yolu verilir).
2. Aynı klasördeki `sozlesme.md` dosyasını oku. Sözleşmedeki arayüz, sınıf ve olay adlarına birebir uy; değiştirme.
3. Yalnızca görev dosyasındaki **"Sahip olduğun yollar"** listesindeki dosyaları oluştur veya düzenle. Başka hiçbir dosyaya dokunma.
4. İşini bu çalışma klasöründe (git worktree) yap. Git komutu çalıştırma, commit atma: commit'i Şef yapar.
5. Bitince `.orkestra/dalga-NN/raporlar/<ŞERİT>.md` dosyasını `.orkestra/sablonlar/rapor.md` şablonuyla doldur.

## Yasaklar

- `.unity`, `.prefab`, `.asset`, `ProjectSettings/` ve `Packages/` dosyalarına dokunmak.
- Unity'ye bağlanmak (Unity CLI, Unity MCP veya benzeri bir araç kullanmak).
- `docs/Storky_GDD.pdf` dosyasını değiştirmek; öneri varsa raporuna yaz.
- Sözleşmeyi değiştirmek; sorun görürsen raporda "Sözleşme sorunu" başlığıyla yaz ve en makul varsayımla devam et.
- Lisansı belirsiz dış içerik eklemek.

## C# kuralları

- Namespace `Storky`. Sorumluluk gruplarının başına kısa Türkçe yorum başlığı (AGENTS.md madde 11).
- `Update` içinde bellek ayırma yok (LINQ, `new`, string birleştirme). Hedef 180 FPS.
- Veri için ScriptableObject, durum için küçük sınıflar.
