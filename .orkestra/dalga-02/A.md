# Dalga 02 · Şerit A · Oyuncu leyleği konsepti

- **Motor:** gemini-hydrogen
- **Çalışma klasörü:** ana repo (worktree yok)
- **Dal:** dalga/02
- **Rapor:** .orkestra/dalga-02/raporlar/A.md

## Bağlam (bu görev kendi başına yeterlidir)
Storky, bebek üretim ve kargo şirketinde işe başlayan, insan gibi konuşan, bahçeli müstakil evde yaşayan bir leylektir. Oyun Unity ile yapılan, üçüncü şahıs uçuş oyunudur. Dünya stilize, sıcak renkli, low poly. Oyuncu leyleği çoğunlukla uçarken **arkadan ve hafif yukarıdan** görür. Bu görseller konsept seçimi içindir; seçilen yön Meshy ile 3D modele çevrilecek, sonra düşük üçgenli ve iskeletli hâle getirilecektir. Bu yüzden silüet ve düz renk alanları süsten önemlidir. Terminal komutu çalıştırma (görsel üretimi dışında); commit ve push atma. **Alt ajan veya arka plan görevi başlatma; işi kendin yap; bütün çıktı dosyaları belirtilen yolda var olmadan bitirme.**

## Amaç
4 farklı konsept yönü üret. Her yön farklı bir **oran ve silüet fikri** taşısın (ör. boyun/gövde/kanat oranı, bacak uzunluğu, kafa ve gaga boyutu, gövde yuvarlaklığı). Yönleri sen yaz ve adlandır (dosya adı için `kucuk_ascii_ad`). **Yönlerden biri sade ve aksesuarsız olsun.**

## Sınırlar (hepsi için)
- Açık ve katlı kanat silüeti okunmalı.
- Kuyruk yelpaze gibi açılabilir görünmeli.
- Uzun boyun ve gaga belirgin olmalı.
- Arkadan bakınca süzülme pozu ayırt edilmeli.
- Pelerin, atkı, sallanan kumaş **olmamalı**.
- En fazla **bir** sert aksesuar olabilir (ör. küçük çanta, kask, gözlük); sade yönde hiç olmasın.
- Düz renk alanları kullanılmalı, ince desen olmamalı.

## Her yön için 3 görsel
- **(a)** ayakta, kanatlar katlı, üç çeyrek açı.
- **(b)** süzülürken arkadan ve hafif yukarıdan, kanatlar açık, gagada düğümlü bir bohça.
- **(c)** kanatlar yana tam açık, bacaklar düz aşağıda, önden düz bakış (Meshy referansı; simetrik, kanat uçları kadrajda tam görünsün).

Hepsinde tek nesne ve düz arka plan olsun. Her istemin sonuna şu stil sabitini ekle: `stylized low poly, warm colors, flat shading, simple readable silhouette, game asset, plain background, three-quarter view` (c görselinde "three-quarter view" yerine "straight front view" yaz).

## Çıktı
`.orkestra/dalga-02/adaylar/leylek/<yon>_a.png`, `<yon>_b.png`, `<yon>_c.png` (toplam 12 dosya). Görsel üretimini **tek agy çağrısında** yap; işi bölme.

## Sahip olduğun yollar (yalnızca bunlara dokun)
- `.orkestra/dalga-02/adaylar/leylek/`
- `.orkestra/dalga-02/raporlar/A.md`

## Okuyacağın dosyalar
- `.orkestra/dalga-02/sozlesme.md`
- `docs/GDD_ONERILERI.md` 8. bölüm (leylek animasyon listesi; yalnızca bağlam için)

## Kabul ölçütleri
- [ ] 4 yön, 12 görsel, adlandırma kuralına uygun.
- [ ] Biri sade ve aksesuarsız; diğerlerinde en fazla bir sert aksesuar.
- [ ] Her görselde tek nesne, düz arka plan; (c) görselleri önden simetrik, kanatlar tam açık.
- [ ] Hiçbir yönde pelerin, atkı veya kumaş yok.

## Bitince
Raporu `.orkestra/dalga-02/raporlar/A.md` dosyasına yaz. Her yön için: ad, tek cümlelik fikir ve kullanılan istemler. Ardından kabul ölçütleri tablosu (karşılandı / karşılanmadı) ve Safa'nın bilmesi gerekenler. Commit ve push atma; commit'i Şef atar.
