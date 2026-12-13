# Oturum 10 · Yapay zekâ çalışma sistemi

## Yapılanlar

- Araçlar, abonelikler ve krediler çıkarıldı: Claude Pro, Google AI Pro, Meshy Pro (830 kredi), fal (18,39 $).
- Antigravity hesap riski araştırıldı: Google'ın kuralları `agy`'nin başka bir ajan içinden çalıştırılmasını desteklemiyor. Ajanların `agy` ve `gemini` çalıştırması ayar dosyasında engellendi.
- [AGENTS.md](../../../AGENTS.md)'ye "İşe göre okunacaklar" tablosu eklendi; [CLAUDE.md](../../../CLAUDE.md) yeni düzene göre yazıldı.
- Alt ajanlar kuruldu: `kodcu` (Sonnet, C# kodu), `kasif` (Haiku, salt okuma).
- Tarifler kuruldu: `model-hatti`, `gorsel-istek` (istek dosyası ve seçim sayfası), `oturum-kapat`.
- Seçim sayfası ve yerel sunucusu yazıldı, denendi.
- Others yeniden düzenlendi: `Varliklar/<VarlikAdi>`, `Istekler`, `Paletler`; OKUBENI güncellendi.
- README'ye ajan bölümü ve Hikâye bağlantısı eklendi.

## Kararlar

- [KARARLAR](../../KARARLAR.md) Çalışma düzeni: repo public, abonelikler, ajanlar, Antigravity ve Gemini (yalnızca Safa elle), görsel üretimi, seçim sayfası, ses (fal), model üretim sırası, kuş animasyonu, harcama eşikleri, Claude limiti.
- Genel: Meshy (aylık kredi yenilenmeden kullanılır), Others düzeni.
- Reddedilenler: ajanların Antigravity/Gemini CLI çalıştırması, fal ile konsept görsel, önceden varlık listesi.
- [MODEL_STANDARDI](../../MODEL_STANDARDI.md): bölüm 13 araçtan bağımsız "Üretim yolları" oldu; insan rig'i palet sonrası, hayvanlar Blender'da.

## Test bekleyenler

- Unity'yi aç; Console temiz mi, `Palet_Dunya` içe aktarma ayarları doğru mu?
- `kodcu` ve `kasif` ilk gerçek işte denenecek.

## Sonraki adım

- Uçuş çekirdeği; içinde dünya ölçeği testi.
