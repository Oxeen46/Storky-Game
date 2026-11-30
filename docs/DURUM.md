# Storky · Durum

**Son oturum:** [Oturum 7](oturumlar/Oturum-07.md) · Temiz başlangıç

**Aşama:** Boş Unity projesi (yalnızca URP ayarları). Kod, sahne ve model yok.

## Sıradaki

1. Hikâye, görev ve karakter taslağı: Safa eski taslağı getirecek, yeni GDD'ye göre düzenlenecek.
2. Uçuş çekirdeği.
3. Adalar (çıplak arazi).
4. Kahraman leylek modeli.

## Alınacak kararlar

Geçici liste; karar değildir. Safa onaylayınca madde [KARARLAR](KARARLAR.md)'a taşınır ve buradan silinir.

- **Yavaş uçuş:** L2 basılıyken hız sıfıra inince paraşüt pozu ve yavaş alçalma; L2 basılı değilken çok yavaşlayınca burun kendiliğinden düşer, leylek hız kazanıp süzülmeye döner (frensiz havada asılı kalınmaz).
- **Animasyon listesi ve bebek taşıma (Carry) katmanı:** Baştan karar verilecek.
- **Karakterler (askıda, hikâye taslağından sonra):** Adı olan karakterler ve sayısı, rakiplerin kuş türleri, adlı karakterlerin modellenme biçimi, Storky'nin kişiliği ve yaşı, bebeğin yüzü, ekrandaki NPC sayısı ve davranışı, kanatların jest için kullanımı, gökte dekor kuş sürüleri.
- **Açık konular:** Keşif adalarının içeriği ve teması (Safa belirleyecek), termiklerin kesin yerleşimi, dalga uyarısının biçimi, kapaklanma animasyonunun ayrıntısı, parkur görevleri ve parkur checkpoint'leri.

## Bekleyen testler

- Unity Console temiz mi? Oturum 7'de Unity Editor kapalıydı; Safa açıp kontrol edecek.

## Sonraki oturum için notlar

- **Eski terminal ayarlarının temizliği:** Neye dokunulup dokunulmayacağına Safa ile birlikte karar verilecek. Oturum 8'deki öneri: `~/.claude/settings.json` içindeki `model: sonnet` ve `modelSettings` satırları, eski beta Unity eklentisi ve `extraKnownMarketplaces` kaydı, `~/.claude/projects` altındaki iki eski geçici çalışma klasörü, `history.jsonl` ve `paste-cache`. `autoMode` bölümünü güvenlik kuralı içerdiği için Safa kendisi siler. `.claude` klasörünün tamamı silinmez; mevcut oturum, bellek, Unity eklentisi ve giriş bilgileri onu kullanır.
- **Unity temizliği:** Uçuş çekirdeğine başlarken Unity projesi gerekirse sıfırlanır; şablondan kalan mobil ayarlar (`Mobile_RPAsset`, `Mobile_Renderer`) silinir, Yüksek / Orta / Düşük grafik ayarları [MODEL_STANDARDI](MODEL_STANDARDI.md)'na göre kurulur. Safa yetki verdi.
- **Küçük düzeltmeler (onay bekliyor):** README'deki belge listesine Model standardı bağlantısı; KARARLAR'daki Meshy kredisi ~900–1.000 değil, 830 (680 aylık, 12 Aralık'ta yenilenir + 150 kalıcı).
- **Karakter soruları:** Hikâye taslağı gelince Safa'ya hatırlatılacak.
- **Deneme ağacı:** `Others/Storky/Modeller/Dogal/FistikCami01` içinde; oyunda kullanılmayacak, standart denemesi.
- **GDD:** Bilerek yüzeysel; Safa söylemeden değiştirilmez.

## Belgeler

[KARARLAR](KARARLAR.md) · [GDD](Storky_GDD.pdf) · [Model standardı](MODEL_STANDARDI.md) · [Oturumlar](oturumlar/)
