# Storky · Durum

**Son oturum:** [Oturum 8](oturumlar/Oturum-08.md) · Model standardı ve araç düzeni

**Aşama:** Boş Unity projesi (yalnızca URP ayarları). Kod, sahne ve oyun modeli yok. Model standardı hazır.

## Sıradaki

1. Hikâye, görev ve karakter taslağı: Safa eski taslağı getirecek, yeni GDD'ye göre düzenlenecek.
2. Uçuş çekirdeği.
3. Adalar (çıplak arazi).
4. Kahraman leylek modeli.

## Alınacak kararlar

Geçici liste; karar değildir. Safa onaylayınca madde [KARARLAR](KARARLAR.md)'a taşınır ve buradan silinir.

- **Yavaş uçuş:** L2 basılıyken hız sıfıra inince paraşüt pozu ve yavaş alçalma; L2 basılı değilken çok yavaşlayınca burun kendiliğinden düşer, leylek hız kazanıp süzülmeye döner (frensiz havada asılı kalınmaz).
- **Dünya ölçeği (Safa'nın hissi: ağaç leyleğe göre büyük):** Uçuş çekirdeğinde oyun kamerasıyla test edilecek; leylek 1,1 m sabit, ağaç 5 / 7 / 9 m ve bir ev yan yana konup uçarak bakılacak. Karar sonrası standarttaki ağaç ölçüsü ve deneme ağacı güncellenir.
- **Animasyon listesi ve bebek taşıma (Carry) katmanı:** Baştan karar verilecek.
- **Karakterler (askıda, hikâye taslağından sonra):** Adı olan karakterler ve sayısı, rakiplerin kuş türleri, adlı karakterlerin modellenme biçimi, Storky'nin kişiliği ve yaşı, bebeğin yüzü, ekrandaki NPC sayısı ve davranışı, kanatların jest için kullanımı, gökte dekor kuş sürüleri.
- **Açık konular:** Keşif adalarının içeriği ve teması (Safa belirleyecek), termiklerin kesin yerleşimi, dalga uyarısının biçimi, kapaklanma animasyonunun ayrıntısı, parkur görevleri ve parkur checkpoint'leri.

## Bekleyen testler

- Unity Console temiz mi? Oturum 7'de Unity Editor kapalıydı; Safa açıp kontrol edecek.
- `Palet_Dunya.png` içe aktarma ayarları (.meta elle yazıldı): Unity açılınca Point filtre, mipmap kapalı, Clamp, sıkıştırma yok olduğu doğrulanacak.

## Sonraki oturum için notlar

- **Unity temizliği:** Uçuş çekirdeğine başlarken Unity projesi gerekirse sıfırlanır; şablondan kalan mobil ayarlar (`Mobile_RPAsset`, `Mobile_Renderer`) silinir, Yüksek / Orta / Düşük grafik ayarları [MODEL_STANDARDI](MODEL_STANDARDI.md)'na göre kurulur. Safa yetki verdi.
- **Küçük düzeltmeler (onay bekliyor):** README'deki belge listesine Model standardı bağlantısı; KARARLAR'daki Meshy kredisi ~900–1.000 değil, 830 (680 aylık, 12 Aralık'ta yenilenir + 150 kalıcı).
- **Karakter soruları:** Hikâye taslağı gelince Safa'ya hatırlatılacak.
- **Deneme ağacı:** `Others/Storky/Modeller/Dogal/FistikCami01` içinde; oyunda kullanılmayacak, standart denemesi. Yeni `Palet_Dunya`'ya göre yeniden boyandı (gövde satır 3, taç satır 2); Codex paketindeki örnek de güncel.
- **Codex paketi:** `Others/Storky/CodexPaketi`; standart veya palet değişince buradaki kopyalar da güncellenir.
- **GDD:** Bilerek yüzeysel; Safa söylemeden değiştirilmez.

## Belgeler

[KARARLAR](KARARLAR.md) · [GDD](Storky_GDD.pdf) · [Model standardı](MODEL_STANDARDI.md) · [Oturumlar](oturumlar/)
