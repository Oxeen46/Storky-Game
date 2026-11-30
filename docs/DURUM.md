# Storky · Durum

**Son oturum:** [Oturum 11](oturumlar/Oturum-11.md) · Çıplak dünya

**Aşama:** Unity temiz; Yüksek, Orta ve Düşük grafik ayarları kurulu. Çıplak dünya `Dunya` sahnesinde: iki ana ada, 5 adacık, 4 keşif adası, 9 kayalık ve 2 nehir, çarpışmalarıyla birlikte. Deniz geçici, düz bir düzlem. Kod yalnızca model içe aktarma betiği; uçuş, karakter ve bina yok.

## Sıradaki

1. **Deniz, gökyüzü ve sis:** deniz shader'ı (sığlık rengi, kıyı köpüğü), nehir suyu, gökyüzü ve low poly bulutlar, uzaklık sisi ve harita kenarı sisi, son işlem, gezmek için serbest kamera. Ayrıntılı brief Oturum 11'de öneri kartı olarak hazırlandı.
2. Uçuş çekirdeği (ölçek denemesi de bunun içinde).
3. Kahraman leylek modeli.

## Alınacak kararlar

Geçici liste; karar değildir. Safa onaylayınca madde [KARARLAR](KARARLAR.md)'a taşınır ve buradan silinir.

- **Yavaş uçuş:** L2 basılıyken hız sıfıra inince paraşüt pozu ve yavaş alçalma; L2 basılı değilken çok yavaşlayınca burun kendiliğinden düşer, leylek hız kazanıp süzülmeye döner (frensiz havada asılı kalınmaz).
- **Dünya ölçeği (Safa'nın hissi: ağaç leyleğe göre büyük):** Uçuş çekirdeğinde oyun kamerasıyla test edilecek; leylek 1,1 m sabit, ağaç 5 / 7 / 9 m ve bir ev yan yana konup uçarak bakılacak. Karar sonrası standarttaki ağaç ölçüsü ve deneme ağacı güncellenir.
- **Animasyon listesi ve bebek taşıma (Carry) katmanı:** Baştan karar verilecek.
- **Karakterler:** Ekrandaki NPC sayısı ve davranışı, kanatların jest için kullanımı, gökte dekor kuş sürüleri.
- **Açık konular:** Termiklerin kesin yerleşimi (dünya planında öneri yerler var: Featherby'de kule yanı, Villamar'da Bell Tower Hill yanı, 2 büyük kayalık, her keşif adası), dalga uyarısının biçimi, kapaklanma animasyonunun ayrıntısı, parkur görevleri ve parkur checkpoint'leri.
- **Ev numaraları (rafa kaldırıldı):** Bölgelerde evlere sırayla numara; rakamlar "modelde yazı yok" kuralına istisna olabilir. Ayrıntı [HIKAYE](HIKAYE.md) bölüm 25.
- **Mini oyunlar:** 8 mini oyun şimdilik kabul; yapım sırasında değişebilir.
- **Düşünme seviyesi (öneri):** Varsayılan orta, zor işlerde (uçuş, kamera, zor hata) yüksek; her büyük iş için yeni oturum. Onaylanırsa KARARLAR "Çalışma düzeni"ndeki "oturumlar yüksek düşünme seviyesinde" satırı değişir.

## Bekleyen testler

- Arazi çarpışması ve konma: uçuş çekirdeğinde leylekle denenecek (çatı yok, arazi ve kayalık yüzeyleri).
- Mesh LOD geçişleri normal uçuş hızında (12–18 m/s) izlenecek.
- `kasif` alt ajanı ilk gerçek işte denenecek (`kodcu` Oturum 11'de çalıştı).
- Görsel kotası: ilk görsel işinde Antigravity'nin kaçıncı görselde sınıra takıldığı not edilecek.

## Sonraki oturum için notlar

- **Arazi yeniden üretimi:** Plan değişirse `Kaynak/Dunya/PlanCiz.mjs` (node) çalıştırılır, ardından Blender'da `AraziUret.py` içindeki `uret()` ve `disaAktar()` çağrılır. FBX'ler `Assets/_Game/Models/Arazi/` altına yazılır.
- **Eksen:** Blender FBX'te Apply Transform açık ve Unity'de Bake Axis Conversion açık; ikisi birlikte doğru sonuç verir. Model Blender'da +Y'ye bakar (MODEL_STANDARDI bölüm 3 ve 11).
- **Yer tutucular:** `Su.mat` düz turkuaz bir yer tutucu, `Deniz_Gecici` ve `Kamera_Gecici` sahnede geçici. Uzak ada vekilleri (MODEL_STANDARDI bölüm 5) henüz yapılmadı.
- **İyileştirilecek:** Uçurum yüzleri düz dikey duvar; ev dizerken çıkıntı ve basamak eklenebilir. Yerleşim parselleri plandaki gibi temsilîdir; gerçek yerleşim düzenli sokaklarla yapılacak.
- **Yerleşik alan:** Planda yalnızca mahalleler sayılınca Featherby ~%69, Villamar ~%73 (KARARLAR'da ~%60 / ~%70); Safa planı bu oranlarla onayladı.
- **Deneme ağacı:** `Others/Storky-Others/Varliklar/FistikCami01` içinde; oyunda kullanılmayacak, standart denemesi.
- **Codex paketi:** `Others/Storky-Others/CodexPaketi`; Safa yönetir, ajanlar dokunmaz. Oturum 12'de Safa'nın isteğiyle güncellendi (yeni standart, AGENTS.md'de +Y yönü ve `bake_space_transform=True`); zip `Storky-Others/2026-12-01_StorkyCodexPaketi.zip`. Standart değişirse paket ve zip yeniden hazırlanır. Örnek ağaç eski ayarla dışa aktarılmış (simetrik olduğu için sorun yok). **Güncellenecek:** Oturum 12'de palet (çim satırına 10 yakın ton) ve standardın bölüm 2 ve 7'si değişti; paketteki `Palet/` ve `MODEL_STANDARDI.md` ile `Others/Storky-Others/Paletler/` kopyaları eski.
- **GDD:** Bilerek yüzeysel; Safa söylemeden değiştirilmez.

## Belgeler

[KARARLAR](KARARLAR.md) · [GDD](Storky_GDD.pdf) · [Model standardı](MODEL_STANDARDI.md) · [Hikâye](HIKAYE.md) · [Oturumlar](oturumlar/)
