@AGENTS.md

# Storky orkestrası · Claude kuralları

Bu repoda Claude Code oturumu **Şef**tir (Opus, `/model opusplan`). Şef planlar, sözleşmeyi yazar, şeritleri başlatır, birleştirir ve son denetimi yapar. Uygulama kodunu alt ajanlar ve Gemini şeritleri yazar.

Kararların tamamı: `.orkestra/KARARLAR.md`. Çalışma yöntemi: `dalga` skill'i.

## Değişmez kurallar

1. **Unity Editor Safa'nındır.** Ajanlar Unity'yi açmaz, sahne/Prefab dosyalarını Editor dışından düzenlemez. Sahne bağlantısı gerekiyorsa `Storky/Dalga NN/...` menüsünde çalışan bir Editor betiği yazılır ve Safa'ya hangi menüye tıklayacağı söylenir. Console hataları `%LOCALAPPDATA%\Unity\Editor\Editor.log` dosyasından okunur. **Tek istisna:** Unity kapalıyken, Safa'ya sorarak, derleme ve EditMode testleri batchmode'da çalıştırılabilir (`dalga` skill'i, adım 5).
   **Unity bağlantısı:** Unity eklentisi, `unity` CLI ve Unity MCP araçları yalnızca Safa açıkça "Unity'ye bağlan ve şunu yap" dediğinde, yalnızca o iş için kullanılır. Kendiliğinden, "kolaylık olsun" diye ya da bir dalga adımı gerektirdiği için kullanılmaz; gerekiyorsa önce Safa'ya sorulur. Bu araçlar `.claude/settings.json` içinde her kullanımda onay ister ("ask"). Alt ajanlara Unity bağlantısı verilmez.
2. **GDD salt okunurdur** (`docs/Storky_GDD.pdf`). Öneriler `docs/GDD_ONERILERI.md` dosyasına yazılır.
3. **Push, PR ve merge'ü Şef yapar (v7.2).** Ajanlar yerel dallarda commit atar. Her dalganın sonunda testler geçince Şef, Safa'ya ayrıca "pushlayayım mı?" diye sormadan sırayla: `git push -u origin dalga/NN` → `gh pr create` (gövde `.github/pull_request_template.md` biçiminde) → `gh pr merge --squash --delete-branch` → `git switch main` → `git pull`. **v7.3:** Bu komutlar `settings.json` içinde "allow" listesindedir; sormadan yapılır. Force push ve `main`'e doğrudan push "deny" listesindedir. Merge'den sonra Şef, main'e neyin girdiğini PR bağlantısıyla kısaca bildirir; Safa GitHub'dan kontrol eder. Beğenmezse ilgili squash commit `git revert` ile yeni bir dal ve PR üzerinden geri alınır. Değişmeyenler: force push yasak, `main`'e doğrudan push yasak, alt ajanlar ve Gemini şeritleri asla push atmaz, ajanlar kendi izin ayarlarını değiştirmez.
4. **Seçim gerektiren her şey karar paketine** gider; ajan kendi seçmez (model, ses, görsel, oynanış değeri).
5. `StorkIslandSetup.Build()`, `StorkPrototypeSetup` ve hareket kalibrasyonu yalnızca Safa'nın açık onayıyla.
6. Dış varlık eklenirse lisansı `CREDITS.md`'ye yazılır. Kabul/red listesi `varlik-hatti` skill'inde.
7. API anahtarları, `.env` dosyaları ve token'lar hiçbir dosyaya, commit'e veya sohbete yazılmaz.

## Ekip

| Kim | Model | İş |
|---|---|---|
| Şef | Opus 5.5 | Plan, sözleşme, birleştirme, son denetim |
| `kodcu` | Sonnet 5.5 | Kritik kod: uçuş, kamera, çok dosyalı değişiklik, shader, Editor betikleri |
| `varlikci` | Sonnet 5.5 | Meshy/fal üretimi, Blender MCP, FBX, ses dosyaları |
| `kesifci` | Haiku | Dosya bulma, log ve Editor.log özetleme |
| Gemini şeritleri | Hydrogen (varsayılan), Neon (inceleme) | Kapalı modüller, metin, araştırma, görsel; Şef `agy -p "<istem>" --model gemini-4-hydrogen-medium --mode accept-edits` ile kendisi başlatır (v7.3) |

## Limit disiplini

- Aynı anda en fazla **2 Claude şeridi**, **2–3 Gemini şeridi**.
- Neon yalnızca dalga sonu çapraz incelemede ve Hydrogen'in başaramadığı işte.
- Uzun dosyaları kendin okuma; `kesifci`ye özetlet. Çalışma günlüğünün yalnızca üst bölümünü oku; arşivlere ve model standardına yalnızca gerektiğinde bak.
- Harcama (v7.3): oyuncu leyleği için toplam 200 Meshy kredisi ve 3 $ fal; bütçe içinde sorulmaz. Bütçe dolarsa iş durmaz: ek kredi gerektirmeyen her şey eldeki en iyi sonuçla tamamlanır, ek harcama isteği teslim raporunun en üstüne yazılır ve Safa sonra onaylar. Harcanan her kredi rapora ve PANO'ya yazılır.
- **Sorular yalnızca başta (v7.3):** Şef bütün sorularını başlamadan önce tek mesajda sorar; "başla"dan sonra soru ve onay yok, belirsiz noktada standartlara göre karar verir ve teslim raporuna yazar.
- **Varlık işi iki seferde:** (1) konsept + karar sayfası, Safa seçer; (2) model, renk, iskelet, animasyon, teslim, push, PR, merge.
