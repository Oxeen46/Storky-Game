# Oturum 31 · İç mekân modelleri (ev, fabrika, ofis, çocuk odası)

## Yapılanlar

- Ayar dosyalarındaki build değişiklikleri `git restore` ile geri alındı (Unity kapalıydı, yeniden içe aktarma gerekmedi).
- Bütün iç mekânlar Blender'da, palete boyalı ve çarpışmalı yapıldı; Safa hepsini onayladı. Modeller `Others/Storky-Others/Modeller/Begendim`de (`.blend`'ler `Begendim/_Blend/`), yerleşimler ve sahne görüntüleri `Others/Storky-Others/IcMekan/`. Liste: `Modeller/MODEL_TAKIP.md`.
- **Storky'nin evi** (`Kaynak/Blender/IcMekanEv.py`): 12 köşeli oda kabuğu (tahta zemin, sazlı çatı altı, sekizgen camlı pencereler, kapı), yuva yatak (örgülü saman kenar, iki yastık, kareli yorgan), kuş komodini ve insan boyu komodin, çalar saat, gardırop, masa, soba borusu, halı. İlk sürümde eşyalar küçük kaldı (Safa); masa, dolap ve komodin büyütüldü, yatak baştan yapıldı.
- **Fabrika salonu ve ofis** (`Kaynak/Blender/IcMekanFabrika.py`): 44 × 26 m tuğla salon, 20 kemerli pencere, cam sırtlı çatı ve çelik makaslar, asma kat, merdiven, kapalı ve kalın duvarlı camlı Simoné ofisi (patron girişe bakar). Yeni: bant parçası, leylek tablosu, askılık, desenli halı, dağıtım masası (yenisi), makinelerden duvara giden kablolar; kumanda paneli 1,4 kat büyütüldü; müdür masasının diz boşluğu açıldı, çaydanlık kulbu kalınlaştı. Sağ ön köşede bol koli.
- **Çocuk odası** (`Kaynak/Blender/IcMekanCocuk.py`): pişmiş toprak karolu oda, pencere, kapı, tavan kirişleri; çocuk yatağı (kızınki sıcak, Timmy'ninki mavi-yeşil yamalı yorgan), ayıcık, oyuncak tekne, duvar rafı, ahşap kapaklı gardırop. Aynı oda iki çizgi roman sahnesinin seti.
- Genel birleşim kontrolü yapıldı (asma kat, merdiven, ofis, çatı köşeleri); merdivene rıht eklendi.

## Kararlar

- Unity işi en sonda: önce bütün iç mekân modelleri bitti; aktarma sonraya kaldı, Safa ne zaman derse başlanır.
- Ev eşyası ölçüleri, fabrika ve ofis düzeni, çocuk odasının iki sürümü (KARARLAR "İç mekânlar").
- Fabrika sahnesi ~58 bin yüzle 50 bin bütçeyi aşıyor; koliler hafifletilmez (Safa).

## Test bekleyenler

- Hiçbir iç mekân Unity'de değil; oyunda denenmedi.

## Sonraki adım

- Safa'nın seçeceği büyük iş: yerleşim düzeltmeleri (öneri), model oturumu, su derinliği veya karakterler. İç mekânların Unity'ye aktarımı Safa isteyince (adımlar `IcMekanPlani.md` bölüm 5–6).
