# Oturum 17 · Kahraman leylek Storky

## Yapılanlar

- Leylek karakterinin bütün kararları alındı ve KARARLAR Genel'e girdi: model, iskelet (37 kemik), animasyon listesi (A/B/C), kodla yapılan hareket, bebek taşıma, dosyalar.
- Konsept Safa'yla seçildi; Meshy yalnızca şekil referansı oldu. Model `Kaynak/Blender/LeylekUret.py` üreticisiyle yapıldı (~3.600 üçgen, Palet_Karakter).
- İskelet ve ağırlıklar; katlı kanat pozu; şapka, altın tüy, kundak.
- `LeylekAnimasyon.py` ile A grubu animasyonlar. Yürüme ve koşma IK ile, ayak kaymasız.
- Unity: `KarakterIceAktarici`, `LeylekAnimatorKurucu` (Animator ve Storky prefab), `LeylekModel` (eski kutu leylek `LeylekGorunus` yerine).
- Safa'nın geri bildirimiyle düzeltilenler:
  - kanatlar kalınlaştı
  - koşmada kanat çırpma
  - yürüme 3,5 m/s, uzun adım, sakin baş
  - zıplayıp hareketliyken inince iniş klibi atlanır (kayma yok)
- Havada serbest kamera yazıldı (Oturum 16 kararı): çevrilince bırakıldığı yerde kalır, R3 / orta tık arkaya alır.
- Kapaklanma:
  - yer çekimiyle zemine düşüş, duvardan sekme
  - içe girme önleme (`DisariIt`)
  - kararma yere değince başlar
  - takladan sonra fizikle yığılma (ragdoll, `LeylekYigilma`)
  - ışınlanınca görünüş anında düzelir
- Önizleme videoları `Others/Storky-Others/Varliklar/Storky/Animasyonlar/`'da (yürüme ve kapaklanma videoları eski).

## Kararlar

- KARARLAR Genel: leylek modeli, yolu, ortak gövde, iskelet, animasyonlar, kodla yapılan hareket, bebek taşıma, dosyalar.
- Yürüme hızı 4,5 → 3,5 m/s (Yerde hareket, Kalkış).
- Çarpma: kapaklanan leylek yere düşer, duvardan seker, takladan sonra fizikle yığılır; ekran açılırken normal duruşta.

## Test bekleyenler

- Havada serbest kamera ve R3.
- Yürüme temposu (3,5 m/s), koşma, inişte kayma olmaması.
- Kapaklanma:
  - duvara, kayalığa ve ağaca çarpma
  - tepeden ileri yuvarlanma
  - ragdoll'un gevşekliği (eklem sınırları)
- Göz kırpma, kundak taşıma, batma, uçuşta bacaklar, beyaz tüyün gölgede mavimsi görünmesi.

## Sonraki adım

- Safa Storky ile ilgili kalan sorunları söyler (Oturum 17'de "başka sorunlar da var" dedi). Sonra B grubu animasyonlar ya da derinlik algısı.
