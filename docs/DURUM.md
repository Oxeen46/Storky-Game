# Storky · Durum

**Son oturum:** [Oturum 13](oturumlar/Oturum-13.md) · Bağlam tasarrufu, usta alt ajanı, nehirler ve büyük keşif adaları

**Aşama:** `Dunya` sahnesinde boyanmış çıplak dünya (iki ana ada, 5 adacık, 4 keşif adası, 9 kayalık, 2 nehir), deniz, nehir suyu, gökyüzü, 64 bulut, sis, harita kenarı sisi ve son işlem hazır. Play'de serbest kamerayla gezilir. Uçuş, karakter, bitki ve bina yok.

**Dünya bir temeldir, son hali değil (Safa, Oturum 13):** İleride kayalıklar, yeni adacıklar ve başka ayrıntılar eklenecek. Yeni bir yer eklemek `DunyaPlani.json`'a girdi eklemek ve araziyi yeniden üretmektir.

## Sıradaki

1. Uçuş çekirdeği (ölçek denemesi de bunun içinde). Önce basit bir yer tutucu leylekle (1,1 m, kutulardan, kanatlar kodla açılıp kapanır); kahraman model, uçuşun ihtiyaçları belli olunca yapılır.
2. Kahraman leylek modeli.
3. Doğal süs: ağaç, kaya, çalı, çimen öbeği ve çiçek nesneleri (arazi yakından ancak bunlarla zenginleşir).

## Alınacak kararlar

Geçici liste; karar değildir. Safa onaylayınca madde [KARARLAR](KARARLAR.md)'a taşınır ve buradan silinir.

- **Yavaş uçuş:** L2 basılıyken hız sıfıra inince paraşüt pozu ve yavaş alçalma; L2 basılı değilken çok yavaşlayınca burun kendiliğinden düşer, leylek hız kazanıp süzülmeye döner (frensiz havada asılı kalınmaz).
- **Dünya ölçeği (Safa'nın hissi: ağaç leyleğe göre büyük):** Uçuş çekirdeğinde oyun kamerasıyla test edilecek; leylek 1,1 m sabit, ağaç 5 / 7 / 9 m ve bir ev yan yana konup uçarak bakılacak. Karar sonrası standarttaki ağaç ölçüsü ve deneme ağacı güncellenir.
- **Animasyon listesi ve bebek taşıma (Carry) katmanı:** Baştan karar verilecek.
- **Karakterler:** Ekrandaki NPC sayısı ve davranışı, kanatların jest için kullanımı, gökte dekor kuş sürüleri.
- **Açık konular:** Termiklerin kesin yerleşimi (dünya planında öneri yerler var: Featherby'de kule yanı, Villamar'da Bell Tower Hill yanı, 2 büyük kayalık, her keşif adası), dalga uyarısının biçimi, kapaklanma animasyonunun ayrıntısı, parkur görevleri ve parkur checkpoint'leri.
- **Ev numaraları (rafa kaldırıldı):** Bölgelerde evlere sırayla numara; rakamlar "modelde yazı yok" kuralına istisna olabilir. Ayrıntı [HIKAYE](HIKAYE.md) bölüm 25.
- **Antigravity'yi ajanın çalıştırması:** Şartlar 1 Aralık 2026'da izin verecek şekilde değişti, SSS hâlâ çelişiyor. Birkaç gün sonra SSS'ye yeniden bakılacak; uygunsa KARARLAR'daki yasak ve `settings.json`'daki `agy` engeli kaldırılır.
- **Mini oyunlar:** 8 mini oyun şimdilik kabul; yapım sırasında değişebilir.
- **Düşünme seviyesi (öneri):** Varsayılan orta, zor işlerde (uçuş, kamera, zor hata) yüksek; her büyük iş için yeni oturum. Onaylanırsa KARARLAR "Çalışma düzeni"ndeki "oturumlar yüksek düşünme seviyesinde" satırı değişir.

## Bekleyen testler

- Arazi çarpışması ve konma: uçuş çekirdeğinde leylekle denenecek (çatı yok, arazi ve kayalık yüzeyleri).
- Mesh LOD geçişleri normal uçuş hızında (12–18 m/s) izlenecek; arazi parça sınırlarında çatlak olmadığına bakılacak.
- Düşük ayarda bloom kapalı olmalı (standart); grafik ayarları menüsü yapılınca bağlanacak.
- Orta ve Düşük ayarda deniz, sis ve faset görünümü RX 560'ta denenecek.
- Nehirler ve 2 katına çıkan keşif adaları oyunda uçarak görülecek.
- `kasif` ilk gerçek işte denenecek (`kodcu` Oturum 11'de, `usta` Oturum 13'te çalıştı).
- Görsel kotası: ilk görsel işinde Antigravity'nin kaçıncı görselde sınıra takıldığı not edilecek.

## Sonraki oturum için notlar

- **Arazi yeniden üretimi:** Plan değişirse `Kaynak/Dunya/PlanCiz.mjs` (node) çalıştırılır (plan sayfasını da yeniler; `onizleme.png` Edge headless ile sayfadan yeniden alınır), ardından Blender'da `AraziUret.py` içindeki `uret()` ve `disaAktar()` çağrılır (Arazi.blend açıkken; dosyayı ajan MCP ile kendisi açabilir). FBX'ler `Assets/_Game/Models/Arazi/` altına yazılır. Renk kuralları `renkle()` içinde.
- **Unity'ye aktarırken:** Editor Play modundaysa yeni FBX sahnede görünmez; önce Play modundan çıkılır, sonra `ImportAsset(ForceUpdate)`.
- **Palet (Oturum 12):** `Palet_Dunya` satır 0, sütun 6–15 arazi için 10 yakın çim tonu. Diğer satırların 6–15. sütunları hâlâ boş (magenta). Yeni ton gerekirse boş hücreye eklenir, var olan hücre yer değiştirmez.
- **Atmosfer ayarı:** Gök renkleri, sis yoğunluğu ve harita kenarı sahnedeki `Atmosfer` nesnesinden; deniz ve nehir görünümü `Deniz.mat` ve `Su.mat` materyallerinden ayarlanır. Bulut kaynağı `Kaynak/Blender/Bulutlar.blend`.
- **Nehirler (Oturum 13):** Kaynakta dar dere olarak başlar, genişler, ağızda genişleyip deniz yüzeyinin 0,25 m altına iner; su şeridinin kenarları kıyı şevine gömülüdür. Ayarlar `AraziUret.py` başındaki `NEHIR_*` sabitlerinde. Arazi ağı 5 m olduğu için kaynaktaki en dar kısım birkaç metreden ince olamaz.
- **Bilinen küçük sorunlar:** Featherby'de bir yerde alçak güneşte ince koyu düz bir çizgi görünüyor (sebebi bulunmadı, gölge olabilir). Nehir şevinin gölgeli yüzü koyu.
- **Eksen:** Blender FBX'te Apply Transform açık ve Unity'de Bake Axis Conversion açık; ikisi birlikte doğru sonuç verir. Model Blender'da +Y'ye bakar (MODEL_STANDARDI bölüm 3 ve 11).
- **Uzak ada vekilleri** (MODEL_STANDARDI bölüm 5) henüz yapılmadı.
- **İyileştirilecek:** Uçurum yüzleri düz dikey duvar; ev dizerken çıkıntı ve basamak eklenebilir. Yerleşim parselleri plandaki gibi temsilîdir; gerçek yerleşim düzenli sokaklarla yapılacak.
- **Yerleşik alan:** Planda yalnızca mahalleler sayılınca Featherby ~%69, Villamar ~%73 (KARARLAR'da ~%60 / ~%70); Safa planı bu oranlarla onayladı.
- **Deneme ağacı:** `Others/Storky-Others/Varliklar/FistikCami01` içinde; oyunda kullanılmayacak, standart denemesi.
- **Codex paketi:** `Others/Storky-Others/CodexPaketi`; Safa yönetir, ajanlar dokunmaz. Oturum 12'de Safa'nın isteğiyle güncellendi (yeni standart, AGENTS.md'de +Y yönü ve `bake_space_transform=True`); zip `Storky-Others/2026-12-01_StorkyCodexPaketi.zip`. Standart değişirse paket ve zip yeniden hazırlanır. Örnek ağaç eski ayarla dışa aktarılmış (simetrik olduğu için sorun yok). **Güncellenecek (yarım):** Zipten sonra palet (çim satırına 10 yakın ton) ve standardın bölüm 2 ve 7'si değişti. Paketteki `Palet/PaletDunya.png` (ve etiketli hali), `MODEL_STANDARDI.md` ile `Others/Storky-Others/Paletler/` kopyaları eski; Safa isterse paket ve zip yeniden hazırlanır. Codex modelleri yeni çim tonlarını henüz bilmiyor (eski 0–5 tonlarıyla boyamaları sorun değil).
- **GDD:** Bilerek yüzeysel; Safa söylemeden değiştirilmez.

## Belgeler

[KARARLAR](KARARLAR.md) · [GDD](Storky_GDD.pdf) · [Model standardı](MODEL_STANDARDI.md) · [Hikâye](HIKAYE.md) · [Oturumlar](oturumlar/)
