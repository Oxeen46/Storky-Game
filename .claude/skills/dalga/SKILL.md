---
name: dalga
description: Storky dalga protokolü - Safa bir hedef verdiğinde (ör. "Dalga 3'ü başlat: kundak teslimi") planlama, sözleşme, şerit dosyaları, worktree kurulumu, Claude ve Gemini şeritlerini paralel başlatma, birleştirme, Neon incelemesi ve karar paketi. Her yeni iş bu skill ile yürür.
---

# Dalga protokolü

Bir dalga = bir hedef, birkaç paralel şerit, bir dal (`dalga/NN`), bir PR, bir karar paketi.
Ajanlar birbiriyle konuşmaz. Senkronu **sözleşme + dosya sahipliği + ayrı worktree + rapor dosyası** sağlar.

## 0. Hazırlık
- `.orkestra/PANO.md`, `AGENTS.md`, çalışma günlüğünün **yalnızca üst bölümü**, gerekirse GDD (salt okunur).
- Dalga numarası: PANO'daki son dalga + 1. `git status` temiz olmalı.

## 1. Plan (plan modunda, Opus)
Hedefi şeritlere böl. Her şerit için:
- **Şerit harfi ve motoru:** A, B... · `claude-kodcu`, `claude-varlikci`, `gemini-hydrogen`, `gemini-neon`.
- **Sahip olduğu yollar:** Şeritler arasında **çakışma olmamalı**. Aynı dosya iki şeritte olamaz.
- **Kabul ölçütleri:** Test edilebilir.
- **Bağımlılık:** Varsa sözleşmeyle çöz; bir şerit ötekini beklemesin.

Motor seçimi:
- **Claude kodcu:** Uçuş/kamera/hareket, birden çok sistemi etkileyen değişiklik, shader, Editor betikleri. En fazla 2 Claude şeridi.
- **Gemini Hydrogen:** Kendi içinde kapalı modüller (kayıt, veri, UI mantığı), metin ve diyalog, araştırma, görsel taslaklar.
- **Gemini Neon:** Yalnızca Hydrogen için riskli kapalı modül. Toplam en fazla 2–3 Gemini şeridi.
- **Claude varlikci:** Model, ses, müzik. Aynı anda bir tane.

Planı Safa'ya **tek ekranlık tablo** olarak göster; bütün sorularını aynı mesajda sor (v7.3: sorular yalnızca başta). Safa "başla" dedikten sonra iş bitene kadar soru sorma, onay isteme; belirsiz noktada standartlara göre karar ver ve teslim raporuna yaz. "Başla" gelmeden şerit başlatma.

## 2. Sözleşme (Opus)
1. `git switch -c dalga/NN` (main'den).
2. `.orkestra/dalga-NN/sozlesme.md`: ortak arayüzler, sınıf ve olay adları, veri biçimleri, klasör yerleşimi.
3. Kod sözleşmesi gerekiyorsa arayüz ve boş tanımları **kodda** yaz (ör. `Assets/_Game/Scripts/Sozlesme/`). Derlenebilir olsun.
4. Her şerit için `.orkestra/dalga-NN/<HARF>.md` dosyasını `.orkestra/sablonlar/serit.md` şablonuyla yaz. Gemini görev dosyaları **kendi başına yeterli** olmalı: Gemini bu sohbeti görmez.
5. Commit: `Dalga NN: sözleşme ve şerit görevleri`.

## 3. Worktree'ler
Her şerit için (ana repo klasöründen):
```powershell
git worktree add ..\Storky-wt\dNN-A -b dalga/NN-A dalga/NN
```
Worktree'lerde Unity açılmaz; Unity yalnızca ana klasörde, birleştirmeden sonra açılır.

## 4. Şeritleri başlat (aynı anda)
- **Claude şeritleri:** `kodcu` / `varlikci` alt ajanlarını **arka planda** başlat. Prompt: çalışma klasörü yolu (`..\Storky-wt\dNN-A`), şerit dosyası yolu, dalga numarası.
- **Gemini şeritleri (v7.3):** Şef kendisi başlatır: `agy -p "<istem>" --model gemini-4-hydrogen-medium --mode accept-edits` (gerekirse arka planda, bitene kadar bekleyerek). İstemin sonuna şunu ekle: "Alt ajan veya arka plan görevi başlatma; işi kendin yap; bütün çıktı dosyaları belirtilen yolda var olmadan bitirme." Ayrıntı `gemini-serit` skill'inde.
- Beklerken Safa'ya ne kadar süreceğini söyle; gereksiz durum mesajı atma.

## 5. Birleştirme
1. Gemini şeritleri commit atmaz: her Gemini worktree'sinde `git add -A` + `git commit -m "Dalga NN · Şerit X"` sen yap. Sonra her şeridin raporu `..\Storky-wt\dNN-X\.orkestra\dalga-NN\raporlar\X.md`. Uzunsa `kesifci`ye özetlet.
2. Kabul ölçütlerini rapordan ve diff'ten kontrol et. Eksik varsa aynı şeride kısa bir düzeltme turu ver (en fazla 1 tur).
3. `dalga/NN` dalında sırayla `git merge --no-ff dalga/NN-X`. Çakışmayı sen çöz; sözleşmeyi gerekçesiz değiştirme.
4. **Neon çapraz incelemesi:** Şef kendisi `agy -p ... --model <Neon modeli> --mode accept-edits` ile başlatır.
   Sonuç `.orkestra/dalga-NN/raporlar/neon-inceleme.md`. Yalnızca kodda doğrulayabildiğin bulguları düzelt.
5. **Derleme ve test (batchmode):** Unity kapalıysa ana klasörde (v7.3: "Unity kapalı mı?" sorusu işe başlamadan önce, diğer sorularla birlikte sorulur; sonra tekrar sorulmaz) çalıştır (Unity yolu Safa'nın kurulumuna göre; varsayılan Unity Hub yolu):
   ```powershell
   & "C:\Program Files\Unity\Hub\Editor\6000.3.27f1\Editor\Unity.exe" -batchmode -nographics -projectPath UnityProject -runTests -testPlatform EditMode -testResults "$PWD\.orkestra\dalga-NN\loglar\test.xml" -logFile .orkestra\dalga-NN\loglar\unity.log
   ```
   `-testResults` yolu **proje klasörüne göre** çözülür: tam yol ver (`$PWD` ana klasördür). Hiç test yoksa "No tests were executed" yazar, çıkış kodu 0 olur. Derleme hatasında çıkış kodu 1 olur, hata `unity.log` içinde `error CS` satırlarıdır.
   Sonucu `kesifci`ye özetlet (hata ve başarısız test satırları). Hata varsa düzelt ve tekrarla. Unity açıksa bu adımı atla, karar paketinde "Unity'yi açınca Console'a bak" notu düş.
6. Worktree'leri kaldır: `git worktree remove ..\Storky-wt\dNN-X` ve şerit dallarını sil.

## 6. Karar paketi
`karar-paketi` skill'i ile `.orkestra/dalga-NN/karar.html` dosyasını hazırla ve Safa'ya tek mesajda söyle:
1. Tarayıcıda açılacak dosya ve yapılacak seçimler.
2. Unity'de sırayla tıklanacak menüler (`Storky/Dalga NN/...`).
3. En fazla 6 maddelik Play test listesi.

## 7. Kapanış
- Safa'nın seçimlerini uygula (gerekirse küçük bir düzeltme turu).
- `.orkestra/PANO.md`: dalgayı "Bitti"ye taşı, sıradaki dalga önerisi, harcanan kredi ve kota notu.
- PR metnini `.github/pull_request_template.md` biçiminde `.orkestra/dalga-NN/pr.md` dosyasına yaz. Şef (v7.3, sormadan) şu komutları sırayla çalıştırır:
  ```powershell
  git push -u origin dalga/NN
  gh pr create --base main --head dalga/NN --title "Dalga NN: ..." --body-file .orkestra/dalga-NN/pr.md
  gh pr merge --squash --delete-branch
  git switch main; git pull
  ```
- Dalga arşivine (`docs/arsiv/DALGALAR.md`) şablona uygun kısa kayıt ekle (Safa onayıyla).

## Limit notları
- Bir Gemini şeridi = tek `agy` çağrısı. Her çağrı yeni oturumdur ve kota yer. Görevi toplu ve eksiksiz yaz.
- Antigravity kotası dolarsa: şeridi Claude'a kaydır ya da 5 saat bekle. Claude kotası dolarsa: dalgayı durdur, PANO'ya durumu yaz.
