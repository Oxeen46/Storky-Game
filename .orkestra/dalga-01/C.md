# Dalga 01 · Şerit C · Git LFS kuralları ve Unity Smart Merge kurulumu

- **Motor:** gemini-hydrogen
- **Çalışma klasörü:** ..\Storky-wt\d01-C
- **Dal:** dalga/01-C
- **Rapor:** .orkestra/dalga-01/raporlar/C.md

## Bağlam (bu görev kendi başına yeterlidir)
Storky, Unity 6000.3.27f1 ile yapılan bir oyun deposudur (Windows, PowerShell). Unity projesi `UnityProject/` altındadır. Birden fazla yapay zekâ ajanı paralel dallarda çalışacağı için LFS kuralları ve Unity sahne/Prefab birleştirme aracı ayarlanmalıdır. Terminal komutu çalıştırma; yalnızca dosya düzenle. Git config'i değiştirme, `git lfs migrate` çalıştırma, commit atma.

## Amaç
1. `.gitattributes` dosyasına Git LFS kuralları eklemek.
2. Unity'nin UnityYAMLMerge aracı için `.gitattributes` kuralları ve kısa bir Türkçe kurulum notu yazmak.

## Sahip olduğun yollar (yalnızca bunlara dokun)
- `.gitattributes`
- `docs/KURULUM_GIT.md` (yeni dosya)

Başka hiçbir dosyaya dokunma. Geçmişi yeniden yazma: kurallar yalnızca yeni dosyaları kapsar.

## Mevcut `.gitattributes` (CRLF satır sonlu; korunur)
```
# Auto detect text files and perform LF normalization
* text=auto
*.blend filter=lfs diff=lfs merge=lfs -text
*.fbx filter=lfs diff=lfs merge=lfs -text
```
Mevcut satırları silme. Dosyanın satır sonları CRLF; yeni satırları da CRLF yaz ve dosyada tutarlı kal.

## Yapılacaklar
1. LFS kuralları: `png, tga, psd, exr, wav, ogg, mp3, glb` uzantıları için `filter=lfs diff=lfs merge=lfs -text` (mevcut `.blend`/`.fbx` satırlarıyla aynı biçim). Yalnızca küçük harf uzantıları yaz.
2. UnityYAMLMerge: `*.unity`, `*.prefab`, `*.asset`, `*.mat`, `*.anim`, `*.controller` dosyaları için `merge=unityyamlmerge` kuralı ekle (`.inputactions` JSON'dur, ekleme). Başka öznitelik ekleme. Sürücü tanımı `.gitattributes`'e değil, yerel Git config'e yazılır; notta anlat.
3. `docs/KURULUM_GIT.md` (Türkçe, en fazla ~60 satır): (a) `git lfs install` ve temiz klonda `git lfs pull`; (b) LFS kuralları listesi ve "geçmiş yeniden yazılmadı, eski png dosyaları normal Git nesnesi olarak kalır" notu; (c) UnityYAMLMerge sürücüsünü yerel Git config'e ekleyen PowerShell komutları. Unity yolu: `C:\Program Files\Unity\Hub\Editor\6000.3.27f1\Editor\Data\Tools\UnityYAMLMerge.exe`. Sürücü adı `unityyamlmerge`, komut biçimi: `'<yol>' merge -p %O %B %A %A`. Yol boşluk içerdiği için tırnaklamayı doğru yaz; (d) kurulumu doğrulama komutu (ör. `git config --get merge.unityyamlmerge.driver`).

## Kabul ölçütleri
- [ ] `.gitattributes` içinde sekiz uzantı için LFS satırı var, eski dört satır aynen duruyor.
- [ ] `.gitattributes` satır sonları tutarlı (CRLF).
- [ ] UnityYAMLMerge için `merge=unityyamlmerge` kuralları eklenmiş.
- [ ] `docs/KURULUM_GIT.md` yukarıdaki dört başlığı içeriyor, komutlar PowerShell'de çalışacak biçimde.

## Bitince
Raporu `.orkestra/dalga-01/raporlar/C.md` dosyasına yaz. Bölümler: Yapılan, Değişen dosyalar, Kabul ölçütleri tablosu (karşılandı / karşılanmadı / test edilemedi), Safa'nın yapması gerekenler, Harcama. Commit ve push atma; commit'i Şef atar.
