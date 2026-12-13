# Oturum 18 · Yerde hareket, termik, eğim

## Yapılanlar

- Kapaklanmadan sonra checkpoint'e dönünce leylek bozuk (çarpılmış) kalıyordu. `LeylekYigilma` yeniden yazıldı: fizik bileşenleri (Rigidbody, Joint, Collider) yalnızca yığılma sürerken kurulur, ışınlanınca silinir, iskelet dinlenme pozuna döner, Animator `Rebind` edilir.
- Yerde dönüş (BotW tarzı): hız yüzün baktığı yönü izler (yana kayma yok), koşarken dönüş yavaşlar (540 → 170°/sn). Hızlıyken ters yöne basınca kısa fren ve geriye yaslanma, sonra dönüp hızlanma.
- Kamera dönüşü hareket yönüne hıza bağlı gecikmeyle yansır (yürürken ~0,1 sn, koşuda ~0,3 sn); çubuk yönü gecikmesiz. Zelda hissi.
- Termik: prototip çapı 16 → 32 m (en küçük termik), güç 10 → 15 m/s, kenarda azalma kaldırıldı. Sınır halkaları kalktı, yerine tabandan spiral yukarı süzülen rüzgâr çizgileri (parçacık, kodla).
- Dik yüzeyde sıkışma: zemin eğimi 5 noktadan ölçülür, 50° üstünde yokuş aşağı kayma, kayarken zıplama açık. F2 bilgisine "Zemin açı°" ve KAYIYOR eklendi.
- Termik ve eğim için oyunlardaki standartlar araştırıldı; MCP (Blender, Meshy) bu oturumda yasaktı, kullanılmadı.

## Kararlar

- KARARLAR Yerde hareket: yerde dönüş, kamera ve yürüme yönü, eğim.
- KARARLAR Stamina ve termik: termik çapı en az 32 m, güç 15 m/s, kenarda azalma yok; görünüş yalnızca rüzgâr çizgileri (diğerleri sonra).

## Test bekleyenler

- Yerde hareket: ters yöne fren, kamera ile yay çizerek dönüş.
- Eğim: 50° üstünde kayma; eski sıkışma yeniden olursa F2'deki zemin açısı.
- Termik: 32 m çap, 15 m/s, rüzgâr çizgileri (yoğunluk, hız, kalınlık ayarı polish).
- Termikte ileri hız artışı şüphesi (yavaş süzülmedeki burun aşağı kuralı); doğrulanmadı.

## Sonraki adım

- Hız ↔ yükseklik dönüşümü: hızlıyken burun yukarı kaldırınca aşırı hız kaybı; düzeltilecek, ama kanat çırpma gereksiz hale gelmemeli.
- Safa'nın kontrolü ve polish.
