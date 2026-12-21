# Oturum 36 · Prop ayıklama, denetim aracı ve çarpışma standardı

## Yapılanlar

- **P · Prop ayıklama bitti:** Parça 45.527 → 31.092, üçgen 47,8 M → 33,1 M. Kurallar `Kaynak/Dunya/PropAyikla.mjs`. Kuş çiti yerine ahşap çit, bahçe kapısı yok, tarlalar çitli (yol geçişleri açık).
- **A · Denetim aracı:** `Storky/Dunya/Denetim` 38 bölgeyi tarar; rapor `Others/Storky-Others/Denetim/`. Madde sayısı 2.729 → 976.
- **A · Çarpışmalar baştan üretildi:** `CarpismaUretici.cs` her modele sınıfına göre şekil verir, ölçer, sınırı geçene kadar parça ekler. 423 modelin 421'i sınırı geçti; IstakozKapani01 ve UnCuvali02 kıl payı kaldı. Liste `Others/Storky-Others/Carpisma/Siniflar.csv`.
- **A · Küçük eşya:** 70 cm ve altı çarpışmasız; koli katı kaldı. Çim engel hesabı bu eşyaları ayrıca sayar, içlerinden çim çıkmaz.
- **A · Çarpışma vitrini:** `Storky/Dunya/Carpisma vitrini`; yalnızca sorunlular ve örnekler, 20 model.
- **A · Ağaçtan geçiş:** Taçta hız yarıya iner, leylek kısaca sendeler. Yaprak sesi yok (projede ses altyapısı yok).
- **A · Yaslama:** Duvar fenerleri duvara oturdu, duvarı olmayan 20 fener kalktı; merdiven eğik yaslanır; varil, küp, balya grupları bitişik.
- **Tekneler:** Sandal ve yelkenlinin içine konunca suya düşmüş sayılma hatası düzeldi (`LeylekHareket` ve tekne tabanı).
- **Ajanın denemesi (editörde, Play):** 375 noktaya kondurma, 361'i ilk denemede temiz; tekne hatası sonradan düzeltilip yeniden denendi. 17 bin noktada sıkışma denemesi: iki dar yer kaldı. Konsolda hata yok.

## Kararlar

- Çarpışmayı önce boyut, sonra kullanım belirler; 70 cm ve altı eşya çarpışmasız (mantıklı istisnalar ajanda).
- Safa bütün modellerin çarpışmasına tek tek bakmaz; vitrin yalnızca sorunluları ve örnekleri gösterir.

## Test bekleyenler

Safa bu oturumun hiçbir işini oyunda denemedi:

- Prop ayıklama sonrası iki adanın görünüşü (eşya sayısı, ahşap çitler, tarla çitleri).
- Ağaç tacından geçiş hissi (yavaşlama ve sendeleme), gamepad ile.
- Yeni çarpışmalar: ev ve fabrika çatısı, baca, çeşme, kaya, bank, tekne içi; küçük eşyanın içinden geçmek göze batıyor mu.
- Duvar fenerleri ve yaslanan eşyalar.
- Derlemede FPS ölçülmedi.

## Bilinen eksikler

- YonDirek01'in ince tabelasına konulamıyor, leylek içinden düşüyor.
- BalikciTeknesi02 ve BuharMotoru01'de birer dar yer var; leylek girerse zıplayarak çıkabiliyor mu denenmedi.
- Denetimde kalan 976 maddenin çoğu yerleşim işi (885'i dar aralık); Y ve K adımlarında çözülecek.

## Sonraki adım

- Safa'nın test notları varsa önce onlar. Sonra M · Model oturumu, M1 (onarım) ile başlar; Blender ve Unity açık olmalı.
