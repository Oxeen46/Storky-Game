# Git LFS ve Unity Smart Merge Kurulumu

Bu depo ikili varlıklar için **Git LFS**, Unity YAML dosyaları için **UnityYAMLMerge** kullanır.

## 1. Git LFS Kurulumu

İlk kurulumda Git LFS kancalarını etkinleştirin:

```powershell
git lfs install
```

Temiz bir klon aldıktan sonra LFS dosyalarını indirmek için:

```powershell
git lfs pull
```

## 2. LFS Kuralları

`.gitattributes` içinde aşağıdaki küçük harf uzantılar LFS ile izlenir:

- **3B / Kaynak:** `*.blend`, `*.fbx`, `*.glb`
- **Görsel / Doku:** `*.png`, `*.tga`, `*.psd`, `*.exr`
- **Ses:** `*.wav`, `*.ogg`, `*.mp3`

> **Not:** Git geçmişi yeniden yazılmamıştır; bu kurallardan önce eklenen eski `.png` (ve diğer) dosyalar normal Git nesnesi olarak kalır, yalnızca yeni/güncellenen dosyalar LFS'e gider.

## 3. UnityYAMLMerge (Smart Merge) Ayarı

`.gitattributes` içindeki `*.unity`, `*.prefab`, `*.asset`, `*.mat`, `*.anim`, `*.controller` kuralları `merge=unityyamlmerge` sürücüsünü kullanır. Sürücü tanımı `.gitattributes` dosyasına değil, **yerel Git config**'e yazılır.

Depo kökünde PowerShell ile aşağıdaki komutları çalıştırın:

```powershell
git config --local merge.unityyamlmerge.name "Unity SmartMerge"
git config --local merge.unityyamlmerge.driver "'C:\Program Files\Unity\Hub\Editor\6000.3.27f1\Editor\Data\Tools\UnityYAMLMerge.exe' merge -p %O %B %A %A"
```

> **Not:** Yol boşluk içerdiği için tek tırnak (`'...'`) içinde yazılmıştır. `.inputactions` dosyaları JSON olduğu için bu kurala dahil değildir.

## 4. Kurulumu Doğrulama

Sürücünün yerel Git config'e doğru yazıldığını doğrulamak için:

```powershell
git config --get merge.unityyamlmerge.driver
```

Çıktı şu şekilde olmalıdır:
`'C:\Program Files\Unity\Hub\Editor\6000.3.27f1\Editor\Data\Tools\UnityYAMLMerge.exe' merge -p %O %B %A %A`
