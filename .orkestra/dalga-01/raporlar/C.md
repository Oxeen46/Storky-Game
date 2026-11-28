# Dalga 01 · Şerit C · Rapor

## Yapılan
- `.gitattributes` dosyasına mevcut 4 satır korunarak 8 yeni küçük harf uzantı (`png`, `tga`, `psd`, `exr`, `wav`, `ogg`, `mp3`, `glb`) için `filter=lfs diff=lfs merge=lfs -text` LFS kuralları eklendi.
- `.gitattributes` dosyasına `*.unity`, `*.prefab`, `*.asset`, `*.mat`, `*.anim`, `*.controller` için `merge=unityyamlmerge` kuralları eklendi (`.inputactions` hariç tutuldu, başka öznitelik eklenmedi).
- `docs/KURULUM_GIT.md` (51 satır) oluşturuldu: `git lfs install` / `git lfs pull`, LFS kural listesi ve geçmişin yeniden yazılmadığı notu, UnityYAMLMerge sürücüsünü yerel Git config'e ekleyen PowerShell komutları ve `git config --get merge.unityyamlmerge.driver` doğrulama adımı eklendi.

## Değişen dosyalar
- `.gitattributes`
- `docs/KURULUM_GIT.md` (yeni)

## Kabul ölçütleri
| Ölçüt | Durum (karşılandı / karşılanmadı / test edilemedi) |
|---|---|
| `.gitattributes` içinde sekiz uzantı için LFS satırı var, eski dört satır aynen duruyor. | karşılandı |
| `.gitattributes` satır sonları tutarlı (CRLF). | karşılandı (`edit_file` ile CRLF korunarak düzenlendi; terminal komutu çalıştırılmadığı için ikili bayt kontrolü yapılmadı) |
| UnityYAMLMerge için `merge=unityyamlmerge` kuralları eklenmiş. | karşılandı |
| `docs/KURULUM_GIT.md` yukarıdaki dört başlığı içeriyor, komutlar PowerShell'de çalışacak biçimde. | karşılandı (PowerShell'de fiilen çalıştırılmadı, görev gereği komut çalıştırılmadı) |

## Safa'nın test etmesi gerekenler
- Depo kökünde PowerShell açıp `docs/KURULUM_GIT.md` içindeki `git lfs install` ve yerel `git config --local merge.unityyamlmerge.*` komutlarını çalıştırmak.
- `git config --get merge.unityyamlmerge.driver` ile sürücü yolunun doğru kaydedildiğini doğrulamak.

## Unity adımları (varsa menü yolları)
- Yok.

## Harcama (kredi / kota)
- Model: Gemini 4 Hydrogen (Medium) — yalnızca dosya okuma/yazma araçları kullanıldı, terminal komutu veya alt ajan çalıştırılmadı.

## Sözleşme sorunu (varsa)
- Yok.

## GDD önerisi (varsa)
- Yok.
