# Storky · Durum

**Son oturum:** [Oturum 10](oturumlar/Oturum-10.md) · Yapay zekâ çalışma sistemi

**Aşama:** Boş Unity projesi (yalnızca URP ayarları ve `Palet_Dunya`). Kod, sahne ve oyun modeli yok. Model standardı, hikâye ve ajan sistemi hazır.

## Sıradaki

1. Uçuş çekirdeği.
2. Adalar (çıplak arazi).
3. Kahraman leylek modeli.

## Alınacak kararlar

Geçici liste; karar değildir. Safa onaylayınca madde [KARARLAR](KARARLAR.md)'a taşınır ve buradan silinir.

- **Yavaş uçuş:** L2 basılıyken hız sıfıra inince paraşüt pozu ve yavaş alçalma; L2 basılı değilken çok yavaşlayınca burun kendiliğinden düşer, leylek hız kazanıp süzülmeye döner (frensiz havada asılı kalınmaz).
- **Dünya ölçeği (Safa'nın hissi: ağaç leyleğe göre büyük):** Uçuş çekirdeğinde oyun kamerasıyla test edilecek; leylek 1,1 m sabit, ağaç 5 / 7 / 9 m ve bir ev yan yana konup uçarak bakılacak. Karar sonrası standarttaki ağaç ölçüsü ve deneme ağacı güncellenir.
- **Animasyon listesi ve bebek taşıma (Carry) katmanı:** Baştan karar verilecek.
- **Karakterler:** Ekrandaki NPC sayısı ve davranışı, kanatların jest için kullanımı, gökte dekor kuş sürüleri.
- **Açık konular:** Termiklerin kesin yerleşimi, dalga uyarısının biçimi, kapaklanma animasyonunun ayrıntısı, parkur görevleri ve parkur checkpoint'leri.
- **Ev numaraları (rafa kaldırıldı):** Bölgelerde evlere sırayla numara; rakamlar "modelde yazı yok" kuralına istisna olabilir. Ayrıntı [HIKAYE](HIKAYE.md) bölüm 25.
- **Mini oyunlar:** 8 mini oyun şimdilik kabul; yapım sırasında değişebilir.

## Bekleyen testler

- Unity Console temiz mi? Oturum 7'de Unity Editor kapalıydı; Safa açıp kontrol edecek.
- `Palet_Dunya.png` içe aktarma ayarları (.meta elle yazıldı): Unity açılınca Point filtre, mipmap kapalı, Clamp, sıkıştırma yok olduğu doğrulanacak.
- `kodcu` ve `kasif` alt ajanları ilk gerçek işte denenecek.
- Görsel kotası: ilk görsel işinde Antigravity'nin kaçıncı görselde sınıra takıldığı not edilecek.

## Sonraki oturum için notlar

- **Unity temizliği:** Uçuş çekirdeğine başlarken Unity projesi gerekirse sıfırlanır; şablondan kalan mobil ayarlar (`Mobile_RPAsset`, `Mobile_Renderer`) silinir, Yüksek / Orta / Düşük grafik ayarları [MODEL_STANDARDI](MODEL_STANDARDI.md)'na göre kurulur. Safa yetki verdi.
- **Deneme ağacı:** `Others/Storky/Varliklar/FistikCami01` içinde; oyunda kullanılmayacak, standart denemesi. Yeni `Palet_Dunya`'ya göre yeniden boyandı (gövde satır 3, taç satır 2).
- **Codex paketi:** `Others/Storky/CodexPaketi`; Safa yönetir, ajanlar dokunmaz.
- **GDD:** Bilerek yüzeysel; Safa söylemeden değiştirilmez.

## Belgeler

[KARARLAR](KARARLAR.md) · [GDD](Storky_GDD.pdf) · [Model standardı](MODEL_STANDARDI.md) · [Hikâye](HIKAYE.md) · [Oturumlar](oturumlar/)
