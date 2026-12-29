# Storky · Teknik notlar

Bir şeyin nasıl yeniden üretildiği, nerede ayarlandığı ve nelere dikkat edildiği. Ne ve neden [KARARLAR](KARARLAR.md)'da, onaylı sayılar ve yöntem buradadır; çelişirse KARARLAR geçerlidir. Yalnızca işine denk gelen bölümü oku. Dünyayı dizme zinciri [YERLESTIRME](YERLESTIRME.md)'dedir.

| Bölüm | Ne zaman |
| --- | --- |
| 1 | Dünya, arazi, prefab, bölge sahnesi |
| 2 | Storky, leylekler, insanlar, kuşlar, klipler |
| 3 | Uçuş, yerde hareket, kamera, su, termik |
| 4 | Menü, HUD, harita, etkileşim, iç mekân |
| 5 | Test ve ölçüm |
| 6 | Build |
| 7 | Son sürümden önce kapatılacaklar |
| 8 | Unity ve Blender tuzakları |

## 1. Dünya

**Sahne yapısı:** `Dunya` sahnesi arazi, deniz, gökyüzü, bulutlar, termikler, kapılar ve Storky'yi tutar. Eşyalar ayrı bölge sahnelerindedir (`Scenes/Bolgeler/<Ada>_<Bolge>.unity`), kişiler `Scenes/Canlilar.unity`'dedir; `BolgeYukleyici` ikisini de oyun başlarken yükler. Scene'de adalar boş görünürse `Storky/Dunya/Butun bolgeleri ac`.

| İş | Nasıl |
| --- | --- |
| Bölge dizme | `Storky/Dunya/Bolge dizici`. Yeniden dizmek o sahnedeki elle yapılan her değişikliği siler; bu yüzden karakterler bölge sahnesine değil ayrı sahneye konur. Bölge yeniden dizilince `Canlilari diz` de çalıştırılır. |
| Prefab kurma | Model ya da katalog değişince `Storky/Dunya/Prefablari kur`. Çarpışma, gizleme, LOD ve renk sınırını da kurar (MODEL_STANDARDI bölüm 5 ve 10). |
| Çim engelleri | Arazi parçası veya yerleşim değişince `Storky/Dunya/Cim engellerini hesapla` (`Veri/Cim/*.bytes`). |
| Uzak vekiller | Bölge gözle görülür değişince yeniden üretilir (MODEL_STANDARDI bölüm 5). |
| Harita | Dizim değişince `node Kaynak/Dunya/HaritaCiz.mjs` (`Textures/Harita`, `Arayuz/HaritaVeri.json`). |
| Pencere görüntüleri | Play'e gir, ana menüde de Play'e bas, sonra `Storky/Ic mekan/Pencere goruntulerini cek`. Uzaklık da çekilir (`<Ad>_Uzaklik.exr`); kayma miktarı `_Kayma` (evde 0,55). |
| Ana menü manzarası | Play'de, gündüz: `LeylekKamera` kapatılır, Storky ve termikler gizlenir; kamera (−2245, 46, −270), baktığı yer (−2420, 4, −424), görüş açısı 48. 5120×2880 çekilip 2560×1440'a küçültülür, `Textures/AnaMenuArka.png` üzerine yazılır. Yazı ve seçenekler solda olduğu için ada sağda kalır. |
| Dünya denetimi | `DunyaDenetim.cs` sıkışma, havada duran ve yoldaki eşyayı listeler. |

**Yaşayan dünya (Oturum 44):** kişilerin yeri `Kaynak/Dunya/CanliYerlesim.json`'dadır (alanlar dosyanın başında yazar). Kalabalık (Oturum 45) `CanliKalabalik.json`'dadır; elle düzenlenmez, `node Kaynak/Dunya/CanliKalabalik.mjs` üretir: tezgâhın arkasına satıcı, banka ve masaya oturan, tarlaya çiftçi, iskeleye balıkçı koyar, sohbet gruplarını ve turları yazar. Dizici iki dosyayı birleştirir. Yeni bir eşya kendiliğinden kişi alır; sayıları dosyadaki satırlardan değiştir, sonra diz.
- `Storky/Dunya/Canlilari diz` sahneyi baştan kurar; bütün bölgeler açık olmalıdır. Sabit kişi bir eşyaya (`capa`) göre yazılır ve eşyayla birlikte gider; eşya 3 m içinde bulunamazsa konsola yazar. Fabrikadakiler `Fabrikadaki canlilari diz` ile kurulur; iç mekân sahneleri yeniden kurulunca kendiliğinden çalışır.
- **Sokak ağı (Oturum 46):** 168 yürüyen (`Yuruyen` gezgin) sabit tur yerine kapıdan kapıya gider. Ağ `Veri/SokakAgi.asset`'tedir (yollar, kapılar, meydan durakları); `SokakAgiUretici` düzenlerken hesaplar (~25 sn) ve `Canlilari diz` ile birlikte yenilenir. Yol, kapı ya da büyük eşya değişince yeniden diz; yalnızca kişi değiştiyse koddan `CanliDizici.Diz(false)` ağı yeniden hesaplamaz.
- `SokakTrafigi` (Canlilar kökünde) rotaları verir: karede bir arama, 200–900 m uzakta kapı, mahalle ve meydan başına hedef sayı. Görev için kişi `Al` ile ağdan alınır, `GeriVer` ile döner. Koşan çocuk, sahil, avlu ve keşif adalarındaki 75 kişinin turu eskisi gibi sahnede yazılıdır (`CanliYolu`).
- Kapıda solma: `KarakterSolan.mat` ve `Dunya.shader` `_SOLMA`; yalnızca solarken takılır, sonra ortak materyale dönülür.
- **Karakterler katıdır, fizik çarpıştırıcısı yoktur:** `KarakterTemasi` yakındaki karakteri dik silindir sayar, Storky yanından kayar (`LeylekHareket.KarakterdenKay`). Kapıda solan ve uçan canlı katı değildir (`Canli.gecilir`). Karaktere değmek hiçbir hızda yakmaz.
- Çalışma: `Canli` (uzaklık düzeyi, baş çevirme), `Koylu` (insan ve küçük kuş), `LeylekNpc`, `Yuruyen`, `GokTuru`; düzeyi `CanliYonetici` verir (en yakın 45 tam hareketli; görünen yürüyen hep tam). Görünmeyen canlının bileşeni kapanır, yönetici yaklaşınca açar; görünmeyen yürüyen ve uçan 0,4 sn'de bir ilerler. Bunlar kalabalığın yükünü belirgin düşürdü, kaldırma.
- **Adım kayması:** animasyon hızı = yürüme hızı / klibin doğal hızı. Klip değişirse doğal hız ölçülüp yazılır (insan ve kuş `KoyluKurucu`, leylek `yurumeDogalHiz`); denetimde yere basan ayağın hızı gövde hızının %20'sini geçmemeli.
- **Oturma:** `OturmaCozucu` oturan her insan ve kuşun bacağını, oynayacağı bütün hareketlerde koltuğa ve masaya karşı ölçer; en az giren yeri seçer, sığmayan hareketi o kişiden alır. Dizici sonunda "koltuğa sığmayan" sayısını yazar, 0 olmalıdır; değilse mobilya ölçüsüne bak. Uzun etekli kişi oturtulmaz (`InsanKalabalik.json` `uzun`). Kuş satıcı ters çevrilmiş koliye çıkar (`altlik` dördüncü değeri `true`). Elde eşya: `KoyluEsya` kurar, `ElAyak` elleri tutma yerine götürür; olta ipi `OltaIpi`.

**Hareketli eşya (Oturum 44):** hareket eden parça modelde ayrı nesnedir (`Kaynak/Blender/MakineParca.py`; kaynağı parçası ayrılmamış eski FBX'tir, kendi çıktısında ikinci kez çalışmaz). Hız, eksen ve buhar tablosu `EsyaHareketKurucu`'dadır, oyunda `EsyaHareketi` ve `BantYuku` oynatır. Tablo değişince o prefab ya da iç sahne yeniden kurulur. Üstündekini taşıyan bant `TasiyanBant` bileşenini de alır (yön ve hız); Storky üstünde durunca birlikte ilerler.
- Shader hareketleri `Dunya.shader`'dadır: `_DALGA` bayrak, `_ASILI` ipe asılı bez, `_BITKI` rüzgârda bitki (75 m'den sonra durur), `_BANT` kayan bant yüzü, `_AKAN_SU` çeşme (`_SuSiklik` küçük kurnada büyütülür). Hangi modelin bitki sayıldığı `YerlesimPrefabKurucu` `bitkiler`'dedir (tam ad yazılır; "Zeytin" gibi ön ek küpleri de yakalar).
- Buhar `BacaDumani`'dır; `yukselme` 0'dan büyükse küçük buhar olur.
- `EsyaHareketi` taşıyan nesneye konulmaz: leylek yana kayar, içinde sıkışırsa 0,3 sn sonra dışarı sıçrar (`hareketliSicrama`), üstünde checkpoint kaydedilmez (`LeylekHareket.HareketliMi`).
- Yüzen eşya kökünden oynar; modelin tamamı dönüyorsa (değirmen kanadı) çarpışma o parçanın altına alınır (`CarpismayiBagla`). Yoksa görünmez engel kalır.

**Model onarımı:** `HataOnar.py` (çatı ucu, basamak, kapı eşiği, köprü rampası) ve `CatiBoya.py` FBX üzerinde çalışır; ikisi de kendi çıktısında ikinci kez çalıştırılmaz.

**Arazi:** `Kaynak/Dunya/AraziUret.py`; Blender'da `Arazi.blend` açıkken `uret()` + `yolSeritleri()` + `disaAktar()`. Yol şeritleri `uret(sadece=...)` ile üretilmez. FBX'ler `Assets/_Game/Models/Arazi/`'ye yazılır.
- Boya kuralları `renkle()` ve `ALAN_RENK`'te, nehir ayarları `NEHIR_*` sabitlerinde. Arazi ağı 5 m'dir; nehrin en dar yeri bundan ince olamaz.
- Tepeler bölge türüne göredir (doğa 9 m, zeytinlik 6 m, yerleşim 2,5 m, meydan ve liman düz). Geniş eşyanın altı `DUZLUK_ESYA` ile düzlenir; yola taşan arazi `tasmaGider` ile giderilir.
- Yollar araziye oturtulmuş ayrı şerit mesh'lerdir (`Yol_<Ada>.fbx`), çarpışmaları vardır, gölge düşürmezler.
- Park ve patika eklemeleri `Yerlesim.json`'a yazılmaz (rastgele dizilim bütün adada kayar); üretilmiş dosyaya bölge betiğinden eklenir.

**Bulutlar:** `Kaynak/Blender/BulutUret.py`, `Bulutlar.blend` açıkken `uret()` ve `disaAktar(klasör)`. 4 boy × 2 şekil; `Prefabs/Bulutlar/`, sahnede 64 örnek (gölge, ışık sondası ve Mesh LOD kapalı).

**Atmosfer:** gök renkleri, sis ve harita kenarı `Atmosfer` nesnesinde; su `Deniz.mat` ve `Su.mat`'ta; baca dumanı `BacaDumani.cs`, `Duman.shader`, bacalar `YerlesimPrefabKurucu` `dumanliBacalar`'da.

**`.blend` dosyaları:** repoda yalnızca `Storky.blend` durur. Diğerleri (Arazi, Bulutlar, modeller, kadro) `Others/Storky-Others/KaynakBlend/`'dedir.

**Paletler:** tek kaynak `Kaynak/Blender/PaletUret.py`; dolu hücre değişirse yazmaz. Yeni ton boş hücreye eklenir.

## 2. Storky ve leylek kadrosu

**Storky'yi yeniden üretme:** Blender'da `Kaynak/Blender/Storky.blend` açıkken sırayla:
1. `LeylekUret.py` → `uret()` ve `esyalari_uret()`.
2. `LeylekAnimasyon.py` → `hepsini_uret()`. Ters sırada üretici bozulur (iki betikte de `govde` ve `kuyruk` adı var).

Ölçüler `OLCU`, renkler `PALET` / `RENK`, katlı kanat `KATLI_KANAT` içindedir. MCP çağrıları arasında Python ad alanı kalıcı değildir; her çağrıda betik yeniden çalıştırılır.

**Dışa aktarma:** `Storky.fbx` (gövde, iskelet, aksesuar) ve `Leylek_Animasyonlar.fbx` (iskelet, klipler) → `Assets/_Game/Models/Karakterler/`; ayarlar MODEL_STANDARDI bölüm 11. Animasyon FBX'ine boş bir `AnimKok` nesnesi eklenir; yoksa klip yolları `Iskelet/` ile başlamaz ve avatar eşleşmez.

**Unity tarafı:** içe aktarma `KarakterIceAktarici`; sonra `Storky > Leylek Animator kur`. Kurucu denetleyiciyi yerinde yeniler; denetleyici silinirse prefab ve sahneler bağını kaybeder.

**Kadro:** `LeylekKadro.py`, Unity kapalıyken arka planda, `Kaynak/Blender` içinde:
- Modeller: `blender -b --factory-startup --python LeylekKadro.py -- uret [adlar]`
- Klipler: `blender -b Storky.blend --python LeylekKadro.py -- klipler [suzulme ...]` (adı verilen oynanış klibi de yenilenir); oturma klibi: `blender -b --factory-startup --python LeylekKadro.py -- ekklip`
- Sonra Unity'de `Storky > Leylek Animator kur`, ardından `Storky > Leylek kadrosunu kur`.

**Şapka ve ağız (Oturum 49):** kasketi `LeylekUret.py` içindeki `sapka()` kurar; gaga açılınca ağız içi ve dil görünür. Gövde değişince `Storky.fbx`, 19 kadro ve 58 kalabalık leyleği yeniden dışa aktarılır.

**Görev eşyaları (Oturum 49):** emzik, dart tahtası, dev elma ve top, pankart, klinik tabelası, patron şapkası, kale ve maket kaleci gibi eşyalar `GorevEsya.py`'dedir → `Models/Dekor/GorevEsya/`. Şapkaların bandı ve siperi aynı ölçüdedir (`sapka_yeri`, `bant_nokta`); süsler hepsine oturur.

Renk, ölçü ve aksesuar `KADRO` sözlüğündedir. Percy'nin ölçüsü farklıdır: klipleri `Percy_Animasyonlar.fbx`, bağlantısı `Percy.overrideController`. Davranış `LeylekNpc`'dedir (Bekleme, Konusma, Calisma, Sevinc; göz kırpma).

**Adım klipleri:** `Yurume` ve `Kosma` IK ile üretilir (`ADIM`, `adim_klibi`). Klibin doğal hızı yürümede 1,94, koşmada 4,38 m/s'dir; `ADIM` değişirse `LeylekModel`'deki `yurumeDogalHiz` ve `kosmaDogalHiz` de güncellenir.

**İnsanlar (35):** hepsi tek temel gövdeden kurulur; siluet ve boy en sonda verilir.
1. Model: `blender -b --factory-startup --python Kaynak/Blender/InsanKadro.py -- <çıktı klasörü> <Ad,Ad ya da *>` → `Models/Karakterler/Insanlar/`. Kişi `InsanKadro.py`'de bir sözlüktür; gövde `InsanUret.py`, saç ve giysi `InsanParca.py`. `denetle()` birebir aynı iki kişiyi yakalar.
2. Hareket: `InsanHareketleri.py` Meshy'den inen GLB'leri (`Varliklar/InsanHareketleri/`) tek `Insan_Animasyonlar.fbx` yapar. T pozu alfabede ilk klip (`A_TPoz`) olmalı; yoksa bütün hareketler bozulur. Yeni hareket: GLB'yi koy, `KLIPLER`'e satır ekle, adı `KoyluKurucu`'ya yaz.
3. Unity: `Storky/Koylu kadrosunu kur` (avatar, denetleyici, prefab, eldeki eşya).

**Kuşlar (22):** üç gövde (Küçük, Orta, Su); aynı gövdenin kuşları aynı klipleri kullanır, boy farkı kök ölçeğiyle verilir.
1. Model: `KusKadro.py -- <çıktı klasörü> <Ad,Ad ya da *>` → `Models/Karakterler/Kuslar/`. Gövde ve iskelet `KusUret.py`, ekler `KusParca.py`. Yerdeki kuşta katlı kanat, uçan kuşta açık kanat kurulur.
2. Klip: `KusHareketleri.py -- <çıktı klasörü> [Kucuk,Orta,Su]`. 3. Unity: yine `Storky/Koylu kadrosunu kur`.

**Eldeki eşyalar:** `ElEsyasi.py` (süpürge, olta, fincan, tepsi, ağ); merkez tutma yeridir, kişiye `KoyluEsya` bağlar.

**Kalabalık kadrosu (Oturum 45):** `InsanKalabalik.py` (Halk001–496), `KusKalabalik.py` (Kus001–176), `LeylekKalabalik.py` (Leylek001–058), kullanım `-- <çıktı klasörü> <Ad,Ad ya da *>`. Kişiyi sabit tohumla seçer, benzerini atlar; listenin sonuna eklemek öncekileri değiştirmez. Çok kişi üretirken adları 3–4 Blender'a böl. FBX'ler gelince: Refresh → `Storky/Koylu kadrosunu kur` ve leylek kadrosu → diz.

Yürüme klibinin doğal hızı insanda 1,23 m/s'dir. Oturan 3 cm yukarı konur; hamakta yatan bezin en alçak yerinden 7 cm yukarı ve 7° ayak ucu kalkık konur.

**Önizleme videosu:** geçici kamera ve güneşle EEVEE, 480 px, `media_type` VIDEO + MPEG4/H264; bitince geçici nesneler silinir, blend kaydedilmez. Örnekler `Others/Storky-Others/Varliklar/Storky/Animasyonlar/`.

## 3. Uçuş, yerde hareket, kamera

**Geçerli değer her zaman `Dunya` sahnesindeki `Leylek` nesnesindedir.** Koddaki varsayılan değişince sahnedeki eski değer kalır; ikisi birlikte güncellenir. Aşağıdaki sayılar 23 Aralık 2026'da sahneden okundu.

| Bileşen | Görevi | Başlıca değerler |
| --- | --- | --- |
| `LeylekHareket` | Yer, uçuş, çarpma, su, checkpoint | Yürüme 3,5, koşma 10, koşarak kalkış 13,5, hız tavanı 40, konma sınırı 16 m/s |
| `LeylekStamina` | Stamina | Havuz 100; tam güçte çırpma 6,5/sn (güç azken az); itme 9/sn, 30 m/s üstünde 4,5/sn (`ustItmeMaliyeti`); süzülme dolumu 0,25/sn, termikte ve yer etkisinde 5/sn (`hizliDolum`), konunca 2 sn. Sıfırlanınca `kilitEsigi`'ne (15) dolana kadar A ve R2 kilitli ve gösterge kırmızı (`Kilitli`); kilitsizken `sariEsigi` (15) altında sarı |
| `LeylekKamera` | Kamera | Yerde 4,5 m; havada 4–6,2 m; FOV 60 → 82 (40 m/s'de); oyuncunun ayarları (`OyunAyarlari.Ayar`) bu değerlerin çarpanıdır |
| `LeylekModel` | Animasyon geçişleri, eğim, yatış, takla | Geçişler kodla (CrossFade); üst katmanlar Vurus, Tasima, Goz. Görevler için: `Uzan()`, `KundakAl(tutunca)`, `donakaldi` |
| `LeylekEfektleri` | Kanat ucu hava izleri, 35 m/s üstü hız çizgileri, suda köpük izi ve damlalar | İz 16–32 m/s'de belirir; çizgi 35 → 40 m/s'de güçlenir. Shader'lar `UcusIzi`, `HizCizgisi`, `SuIzi` |
| `LeylekYigilma` | Kazada fizikle yığılma | Eklem sınırları `parcalar` |
| `LeylekSuUyarisi` | Su damlacıkları ve titreşim | |
| `Termik` | Yükselten hava | Güç 22,5 m/s, kenar oranı 1; tepe hepsinde 180 m |

**Zıplama ve kalkış:** zıplama 9,9 m/s, erken bırakınca 3,5'e kesilir; tampon 0,5 m / 0,5 sn. Yükselirken yer çekimi 20, düşerken 12 m/s². Kalkış duruştan 6 m, koşarak 4 m.

**Yer etkisi:** yüzeye 6 m'den yakın ve 12 m/s üstünde (`yerEtkisiMesafesi`, `yerEtkisiHizi`).

**Süzülme:** burun hız ↔ yükseklik değişiminde dalışta g = 6, tırmanışta 9 (`tirmanisCekimi`); fark, dalıp çıkmayı ve R2 ile dikilmeyi kârsız yapar. Sürüklenme 0,015 + 0,0018 × (hız − 15)². Burun çubuksuz hep 0°. Alçalma 12–14 m/s'de 0,85, 25'te 1,55, 30'da 2, 40'ta 3,2 m/s; 10'un altında artar, sıfır hızda 4,5. Yavaşken **gerçekten alçalıyorsa** hızını 11 m/s'ye toparlar (`toparlanma`): sıfırdan 4 sn, ~9 m kayıp. 3 m/s altında stall: çubuk burnu kaldıramaz.

**Kanat çırpma (A basılı):** 14 m/s'ye kadar 12 m/s, 40 m/s'de 9 m/s tırmanır; %50 güçle başlar, 1,5 sn'de tama çıkar (`kanatIlkGuc`, `kanatGucSuresi`); tek dokunuş ~3 m; dolu depo ~16 sn, ~180 m (1,8 m/stamina; R2 ile dikilmenin en iyisi 14 m/s'den 0,95, 28 m/s'den 1,25). Stamina bitince A bırakılmadan yeniden çırpılmaz ve dolmaz. **Frende A:** 4 m/s yükseltir (`frenTirmanma`), normalin 0,85'i kadar harcar, dolu depo ~18 sn, ~70 m; vuruş 1,25 kat sık, kanat katmanı 0,6 ağırlıkta, gövde 50° yerine 28° (`LeylekModel`). Animasyon tek vuruşluk `KanatVurus` klibidir, basılıyken %80'inden %10'una karışarak döner (`vurusBaglanma`). **Tavan:** 250 m, son 30 m'de yükselme söner (`tavanYuksekligi`, `tavanSonmesi`). **Harita kenarı:** `KenardaDondur`; `Atmosfer.sinir` dışında leylek kendiliğinden içeri döner, 200 m'de tam güç (60°/sn); 40 m/s ile en çok ~165 m dışarı çıkılır. **İtme:** sabit güçlü motor; 10 m/s'ye kadar 8 m/s², sonra hızla ters orantılı (`itmeGucHizi`), 30'un üstünde yarıya iner (`itmeTavani`). 14'ten 30'a ~5 sn; dolu depo düz uçuşta ~17 sn, ~540 m, sonunda ~36 m/s. **Burun:** çubukla 105°/sn (`pitchHizi`), bırakınca 50°/sn ile düzelir. **Fren (L2):** uçuştan gelen yavaşlama 3 m/s², çubuk geri çekildikçe 14'e çıkar; alçalma 2 sn'de 5 m/sn'ye; çubukla ileri-geri 9 m/s (ivme 14), bırakınca 7 m/s² ile durur; dönüş 120°/sn, L1/R1'in kendi dönüşü 50°/sn (`frenYatisDonusu`), aynı yöne toplam 170°/sn, yatış 30°.

**Dönüş:** çubuk 45°/sn; Air Roll tam yatıkken 90°/sn kendiliğinden (`yatisDonusu`); ikisi toplanır. Frende çubuk 120, Air Roll tek başına 170°/sn (`frenAirRollDonusu`); toplam 170'i geçmez. Hız kaybı çubukta 0,5, Air Roll'da 0,15 m/s². Yatış hızı 180°/sn. Aynı hesap sabit yükseklikli mini oyunlarda `MiniOyun.KendiDonusu`'ndadır; *Air Show* ve Gus'ın hareket okuyucusunun dönüş eşikleri buna göre ayarlıdır (keskin dönüş 112°/sn üstü).

**Yerde:** hız yüzün yönünü izler; dönüş yürümede 540, koşuda 170°/sn. Eğim 5 ışının ortalamasıyla ölçülür, sınır 50°. Merdivende leylek ve kamera yumuşatılır (`GorselOfset`, `YukseklikSuz`).

**Kaza:** taklayı `LeylekModel` kodla yapar; en az bir tam takladan sonra yere değince `LeylekYigilma` Animator'ı kapatıp fiziği devreye alır. Fizik parçaları yığılma başlarken kurulur, ışınlanınca silinir ve Animator Rebind edilir. `keepAnimatorStateOnDisable` açık olmalıdır; yoksa iskelet dinlenme pozuna sıfırlanır. Elle yapılmış `Yigilma` klibi denendi, Safa beğenmedi. `Tasi` her taramadan önce leyleği yüzeylerden dışarı iter (`DisariIt`).

**Konma:** dik yamaca (50–70°) yavaşça yaslanan leylek 0,15 sn sonra konar ve aşağı kayar (`yamacaKonmaEgimi`); hareketli eşyaya konulmaz (bölüm 1).

**Checkpoint ve kayıt:** uçarken `havaCheckpointAraligi` (10 sn; değer Dunya sahnesinde de kayıtlı) dolunca `AltindaUygunYer` bakar (kuru, 30°'den az eğimli, çevresi düz, üstü boş, ağaç altı değil); uygun değilse `havaCheckpointTekrari` (1 sn) sonra yeniden. Dışarıdaki her checkpoint `OyunKaydi`'na geçer: seçili yuvanın dosyası `persistentDataPath/Kayit1–4.json` (editörde `Kayit_Editor1–4.json`), 30 sn'de bir arka planda, menüye dönünce ve kapanırken yazılır. İçeride kapatılan oyun kapının önünde başlar. Yuvayı ana menü seçer (`AnaMenu.YuvaBaslat(i)`; test betikleri de bunu çağırır). Eski tek kayıt ilk açılışta 1. yuvaya geçer. Görev adımı ve pano sayıları da oradadır. Klasör `AppData/LocalLow/StorkWorks/Storky`'dir; şirket ya da oyun adı değişirse eski kayıt ve ayarlar bulunmaz.

**How to Play:** konular `Metinler.cs`'te `nasil.N.baslik` ve `nasil.N.satirlar`; sayısı `nasil.sayi`. `{Zipla}|yazı` satırın önüne tuş simgesi koyar; simge kullanılan aygıta ve oyuncunun tuş ayarına göre değişir (`Tuslar.Simgeler`).

**Su:** sıyırma bölgesi modelin boyuna oranla hesaplanır (`suYaklasmaOrani` 0,75). Model tamamen batmadan yanma yok (`suBatmaOrani` 1). Suda dibe basılıp yürünür: `ZeminBul`, `basilanSuDerinligi`'ne (1,6 m; leyleğin boyundan büyük olmalı) kadar suyun dibini verir. Hız derinlikle azalır (`suYavaslamaDerinligi` 1,1 m'de yürüyüşün 0,3'ü), 0,55 m'den sonra damla uyarısı çıkar, tamamen batınca (`Batti`, ~1 m) yanılır. Önü 1,6 m'den derinse leylek kenardan düşer gibi suya düşer. `Kon`'da derinlik ayaktan değil dipten ölçülür, çünkü değme anında ayak ~0,2 m dibin altına iner. Suda dururken checkpoint kaydedilmez. **Suya yakınlık hissi** `Su.shader`'dadır: alçaldıkça sıklaşan kopuk dalga çizgileri (`_DokuBoyu`, `_DokuGucu`), leyleğin su üstündeki gölgesi ve 4 m altında halkalar; leyleğin yerini `LeylekEfektleri` global verir (`_StorkyKus`, `_StorkyKusYon`).

**Ağaç tacı:** `AgacTaci.cs` ve `TacYavaslat`: hız 0,3 sn'de yarıya, en az 6 m/s.

**Kundak alma (Oturum 47 kararı; hizalama henüz yazılmadı, ilk teslimat göreviyle gelir):** klip kundağın leyleğin tam 0,55 m önünde durmasını ister; oyuncu ise herhangi bir açıdan gelir. Bu yüzden etkileşime basınca:
1. Kontrol kilitlenir. Leyleğin duracağı yer, kundaktan leyleğin geldiği yöne 0,55 m'dir; orası dolu ya da eğimliyse çevredeki en yakın uygun açı seçilir.
2. Leylek ~0,3 sn'de yürüme adımıyla o noktaya kayar ve yüzünü kundağa döner. Hareketi `LeylekHareket` yapar; root motion kapalı kalır.
3. `KundakAl(tutunca)` oynar. 22. karede yerdeki kundak gizlenir, gagadaki görünür; kalan küçük fark için yerdeki kundak son ~0,1 sn'de gaga düğümüne çekilir.
4. Klip bitince kontrol geri verilir.

Oyunlarda bunun adı "snap" (hizalama) ya da "motion warping"dir. Unity'nin hazır `Animator.MatchTarget`'ı root motion'la çalışır, bizde kapalı olduğu için kullanılmaz.

**Hareketin kalan ayrıntıları (onaylı davranış):**

| Konu | Değer |
| --- | --- |
| Burun | En çok 70°. Yana itilen çubuktaki küçük aşağı-yukarı burnu oynatmaz. |
| Kanat çırpma | Basılı tutunca vuruşlar aralıksız bağlanır; yükseliş yavaş başlayıp hızlanır, bırakınca yumuşakça süzülmeye döner. |
| Fren | Alçalma yere ~2 m kala en çok ~2 m/sn'dir, 1 m yukarıdan yumuşakça azalır. İleri-geri hıza ~0,7 sn'de varılır. Gövde dik, bacaklar aşağı, kuyruk yelpaze; hız sıfırken paraşüt pozu ve hafif tutunma çırpması. |
| Air Roll | ~0,25 sn'de yatar ve düzelir; L1 ve R1 birlikteyse düz. Düze varınca kısa oturma sallantısı. Çubukla dönerken ~20° görsel eğilme. |
| Dönüş | Yatıkken ters yöne çubuk dönüşü yavaşlatır; hız kaybı yatış açısına göre kademeli azalır. |
| Yer etkisi göstergesi | Stamina halkasının solunda üst üste iki kalın altın sarısı yukarı ok, halkayla aynı malzeme. |
| Zıplama | Kısa basış ~0,3 m, basılı tutmak (~0,25 sn) ~2,4 m. |
| Ters yöne dönüş | 5 m/s üstünde, 120°'den fazla ters yöne basınca ~0,25 sn fren, gövde ~12° geriye. |
| Duvar | 25°'den dik basınca durur; daha eğikte açıyla orantılı yavaş kayar. |
| Dik zemin | 50° üstünde aşağı kayma: ivme 25 m/s², en çok 12 m/s. |
| Çarpma | 16 m/s üstünde ~35°'den dik temas yanmadır. Kapaklanan leylek hızının bir kısmıyla yuvarlanır, duvardan seker (~1 sn). |
| Su sıyırma | 10 m/s'den yavaşken değince başlar. Batma ~1 sn; damlacıklar sudan çıkınca ~1,5 sn'de kaybolur. Deniz y = 0, nehirde yüzey çarpıştırıcının üstü; kanatlar ölçüme girmez. |
| Kamera | Yerde hareket yönü kameraya yürürken ~0,1, tam koşuda ~0,3 sn gecikmeyle yetişir. Kalkışta ~0,5 sn geçiş. Frende ~1 sn'de ~2 m geri ve ~20° yukarı. |
| Termik | İtme son ~10 m'de söner. |
| Stamina halkası | Kalın, ortada küçük delik, ince koyu kenar, ışıltı yok; üst yarı açık, alt yarı ana renk, üstte beyaz parlama. Tepeden saat yönünde dolar, her şeyin önünde çizilir. Yetmeyen harekette ~1 sn kırmızı yanıp söner. |

**Termik görünüşü:** üç parça: sınırı gösteren saydam duvar (`Shaders/Termik.shader`, ayarı `Materials/TermikDuvar.mat`), içinde sarmal şeritler (parçacık izi), Storky içerideyken çevresinde hızla yükselen çizgiler. Kenar altı boşta kalan termik zemine kadar uzar (`AltiOlc`). Termik ileri hız vermez; içeride ileri gidiş süzülmenin kendisidir, frenle yerinde yükselinir. Hız eğrisinin x, y ve z'si aynı türde olmalı; yoksa Unity hızı uygulamaz.

## 4. Arayüz, etkileşim, iç mekân

- **Menüler:** UI Toolkit; görünüm `Assets/_Game/Arayuz/`, kod `Scripts/Arayuz/`. `AnaMenu`, `AyarlarMenusu` (Esc / Start), `OyunAyarlari` (bütün ayarlar; PlayerPrefs), `Tuslar` (değiştirilebilir tuşlar, kol tanıma), `Metinler` (metin tablosu; tuş `{buttonSouth}` gibi yer tutucuyla yazılır).
- **Duraklatma ekranı (Oturum 51):** `AyarlarMenusu` dört dosyadır: çekirdek ve How to Play, `.Gorev.cs` (görev listesi, özet kartı, şapka), `.Ayar.cs` (sekmeler), `.Ekran.cs` (ekran kipi, çözünürlük penceresi, 10 sn onay). Sunulan çözünürlükler `OyunAyarlari.hazirlar` ile ekranın bildirdikleridir; yalnızca onaylanan kaydedilir (`Ayar_Ekran`). Editörde ekran gerçekten değişmez, bu ayar yalnızca derlemede denenir. Sayfa değişince yalnızca sol liste değişir; içerik odakla gösterilir, fare üstüne gelince odağı alır. Yeni ayar: `OyunAyarlari.Ayar`'a ve tablosuna eklenir, `.Ayar.cs`'te sekmesine satırı konur, `ayar.ad.*` ve `ayar.aciklama.*` metni yazılır. Kamera kaydırıcısı oynarken `LeylekKamera.onizleme` kamerayı oyun dururken de çizer.
- **HUD:** stamina halkası, etkileşim noktası ve tuş kutusu `LeylekHud`'dadır; ayrı panel ayarı `PanelAyarlari_Hud.asset`. Halkanın boş ve dolu hâli açılışta boyanır, oyunda yalnızca karıştırılır; her karede baştan boyamak 4060 Laptop'ta kareyi 7–12 ms'ye çıkarıyordu (Oturum 46).
- **Harita:** `HaritaEkrani`, Select / F3. Son sürümde `testSurumu` kapatılır. Yakınlık kademeleri `bolgeAdiOlcegi`, `parkOlcegi`, `adaAdiOlcegi`'dedir; adlar `Yazi` ile öncelik sırasına göre yerleşir, sığmayan gizlenir. Storky'nin oku, kenar oku ve rüzgâr işareti `HaritaSimgeleri.cs`'te, iş simgeleri `GorevSimgesi`'dedir.
- **Mini harita (Oturum 52):** `MiniHarita`, `LeylekHud` kurar ve çizer; resimleri ve veriyi sahnedeki `HaritaEkrani`'ndan alır (`testSurumu` kapanınca da alır, nesne silinmesin). Boy, yarıçap ve hız eşikleri dosyanın başındadır. Ayarlar: `MiniHarita`, `MiniHaritaDonusu`. Kare başına ~0,3 ms (editörde ölçüldü).
- **Kayıt yuvası yazısı:** yer adı, oyun süresi, son tarih. **How to Play konuları:** kontroller, uçuş, Air Roll, stamina, alçak uçuş, termik, konma, kaza, görevler, konuşma, kayıt, harita.
- **Etkileşim noktası uzaklığı:** evde 12,5 m, fabrikada 22,5 m.
- **Etkileşim:** temel sınıf `EtkilesimNoktasi`; mektup ve karakter konuşması da bundan türetilir. Seçimi `LeylekEtkilesim` yapar.
- **Görev:** `Scripts/Gorev/`. `GorevYonetici` adımları yürütür (adım numarası kayıttaki `gorev`; 0 görevsiz eski kayıttır), `Diyalog` yerde konuşma ve kamerası (önü kapalı yerde satıra `Cekim` verilir; arada duran biri varsa `YereGec` Storky'yi açık yere yürütür), `GorevEkrani` hedef, sayaç ve damga, `GorevKartlari` soru, yan görev ve pano kartları, `KonmaIsareti` konma halkası, `KonusmaNoktasi` konuşulacak kişi. Sahnedeki "Gorev" nesnesini, görev karakterlerini ve bütün görev yerlerini `Kaynak/Gorev/GorevKur.cs` kurar; elle değil oradan değiştirilir.
  - **Adımlar:** ana görevin başı 10'un katıdır (20 = Görev 1 … 110 = hikâye bitti), ara adımlar +1. Yarıda çıkan o görevin başından başlar.
  - **Bitiş (Oturum 50):** `Tamamlandi(no, gece)` üstte 5 sn yazı gösterir (`GorevEkrani.TamamVer`), oyun durmaz. `gece` ise ardından `Sabah`; değilse görevin kişileri `kalan` altına geçer, kameranın arkasında ya da uzakta kalınca silinir. Janice ancak eskisi silinince fabrikada belirir.
  - **Kaybetme:** aşama `Basarisiz(neden, yeniden)` ile kaybedilir: "Try Again" aşamayı siyah ekranda yeniden kurar, "Give Up" `Birak()` çağırır (iş alınmamış olur, Storky aldığı yere döner). Duraklatmadaki "Restart Mission" `BastanBaslat()`tır. Çarpma kayıp değildir: `Yaniyor` iken süre işlemez, gösterge dolmaz.
  - **Dosyalar:** ana görevler `GorevYonetici.Ana1–4.cs`; yan görev ve mini oyun listesi `.Isler.cs`; içerikleri `.Yan1.cs` (1–6), `.Yan2.cs` (7–12), `.Ada.cs` (13–16), `.Mini.cs`, `.Pano.cs`, `.Emzik.cs`. Metinler `Scripts/Arayuz/Metinler*.cs`.
  - **Yeni yan görev:** `Is` kaydı (veren, yer, açılış, `tanis`, `oyun`, `kalici`) eklenir. `kalici`, biten görevin dünyada bıraktığıdır ve kayıt açılınca yeniden çağrılır. Görev sırasında konan her şey `gecici` altına konur; bitince `GeciciSil` siler.
  - **Mini oyunlar:** `MiniOyun` tabanından `MiniDart`, `MiniKoridor`, `MiniKurdele`, `MiniTop`; madalya sınırları `.Mini.cs`'te. Duraklatmadan dönünce 3'ten sayılır. `MiniKoridor` kapalı halka bir kanyondur: 9 m'de uçulur, hız 22'den 45 m/s'ye ~2000 m'de çıkar; engel düzenleri karışık dizilir ve geçilebilen boşluklar hesaplanır. `MiniTop` puanı hız × bölge; bölge topun değdiği alanla ölçülür. Mini oyunda mini harita gizlidir (`MiniOynaniyor`).
  - **Emzik:** 40 yer `.Emzik.cs`'te; ödül 10, 20, 30, 40'ta. Kanat gücü +%5, çırpma ve itme maliyetini düşürür. Altın iğne `LeylekModel.IgneTak`.
  - **Gece ve hava:** `GunSaati.Gec(Vakit)`, `Firtina` (yağmur, şimşek, sönen pencereler), `GeceLambasi` Storky'nin çevresini hafifçe aydınlatır.
  - **Göreve özel:** `TakipKurye` (Görev 3; görüş alanı: `gorusAcisi`, `caprazAcisi`, `gorusDolma`, `alanGucu`), `DalgaTehlikesi` (2, 5; `sakin` ve `firtinada` ayarı, dört tür, aynı anda birden çok dalga; uyarı süresi tırmanmaya yetecek kadar hesaplanır), `IsikKonisi` (7), `ParasutluKundak` (8), `MatematikParkuru` (9), `YanlisKapi` (7; kapıları `Kaynak/Gorev/YanlisAdresKur.cs` kurar, evi adla bulur), `AvciHatti` (10; `huzmeAcisi`; tekneler hatta gidip gelir, yerleri `Ana4.cs` → `tekneYerleri`: x hat boyunca, y yana; adacıklara girmemeli), `BalonDemeti` (Görev 2'nin sallanan balonları), `YanYavruHareket` (yan 4: yavru yürür, yüzer, uçar), `YanGuvercin` (yan 5), `YanLimanIzi` ve `Shaders/SuGolgesi.shader` (yan 7), `AdaSuru` (yan 13'ün kuşları).
  - **Ağır yük (Görev 4):** `GorevYonetici` → `agirVurus` 0,74 (çırpış) ve `agirItme` 0,72 (hızlanma); 1 normal uçuştur.
  - **Donan ders (Görev 1):** `DonukDers`; aynı anda tek ders görünür, `gorevDersi` o anki derstir.
  - **Çimde boşluk:** yere konan küçük eşyanın üstünü ot kapatmasın diye `CimCizici.BoslukVer(yer, yarıçap)`; `GeciciSil` kapatır.
  - **Süreler:** gerçek oyuncu uçuşuyla ayarlanmadı.
- **Tuş simgesi:** `TusSimgesi` (görünüm `Tus.uss`) kola ve klavyeye göre tuşu çizer; metinde yazı yerine kullanılır.
- **Atlama:** `AtlamaIpucu`; izlenen sahne `PlayerPrefs` "Izlendi_<sahne>" ile tutulur, izlenmemişte görünmez. İzlenmişte de baştan gizlidir: "ileri" 1,5 sn'de 3 kez basılınca 5 sn görünür, yalnızca o sırada basılı tutma işler.
- **İç mekân:** `Scripts/IcMekan/` (`KapiGecisi`, `IcMekanSahnesi`, `IcMekanGecisi`). Sahneler `Scenes/IcMekan/`; `Storky/Ic mekan/Sahneleri kur` yerleşimi `Kaynak/Dunya/IcMekanYerlesim.json`'dan baştan kurar, elle değişikliği siler. Lambalar yalnızca `IcMekan.mat` ile görünür. İç sahne oyunda 200 m yukarı taşınır (0 m ve altı su sayılır). Çocuk odasında `Kiz` açık, `Timmy` kapalı gruptur. Plan ve eşya listesi `Others/Storky-Others/IcMekanPlani.md`'de; iç mekân işinden önce okunur.

## 5. Test ve ölçüm

- **Karar ölçümü yalnızca derlemede yapılır** (MODEL_STANDARDI bölüm 14). Ölçüm kaydı ve `-olcumTuru` Oturum 53'te kaldırıldı; bakılacak yer Ayarlar > Display > FPS Counter ve Details'tir (`KareOlcer`, `FpsSayaci`). Kendi kendine ölçüm gerekirse kod `8fe3086` commit'indedir.
- **Son ölçüm (Oturum 45, 1080p, VSync kapalı, RTX 4060 Laptop, Unity editörü açıkken):** kare ortalaması 3,00 ms (en ağır yer Villamar sokağı ve Olive Groves, 3,64 ms), GPU 1,14 ms, en çok 1,48 M üçgen, bellek ~1.340 MB. 835 canlı dahil; Oturum 44'te 68 kişiyle 2,37 ms, Oturum 41'de 2,18 ms'ydi. RX 560'ta ölçülmedi.
- **Kademeler kurulurken kullanılacak GPU kazançları:** MSAA 4x → 2x %10, SSAO kapalı %7, gölge 2048 %6, çim kapalı %10.
- **Uçuşu ajan nasıl dener:** Play'de `script eval` ile sanal gamepad eklenir (`InputSystem.AddDevice<Gamepad>`), tetikler `leftTrigger` / `rightTrigger` değeriyle verilir. Komutlar arası gecikme ~0,5 sn'dir; kısa basış böyle denenemez, kalkış yansımayla `KalkisBaslat` çağrılarak başlatılır. Tekrarlanabilir ölçüm için bileşenler kapatılıp `UcusGuncelle` sabit adımla çağrılır. Bitince sanal gamepad silinir, Run In Background kapatılır.
- **Oyunu açıp deneme:** `Kaynak/Oyna.sh` (`ac`, `dene`, `kapat`; `ac acilis` açılış ve görevle başlatır); denemeler tek açılışta toplanır. 5. kayıt yuvasını kullanır; Safa'nın 1–4. yuvalarına dokunmaz.
- **Görev botu:** `Kaynak/Gorev/GorevBotu.sh` görevleri kendi oynar (oyun `Oyna.sh ac` ile açıkken): `ana "12;2.5;110"` = adım 12'den 110'a 2,5 kat hızla; `yan "14;2"` = yan görev 4 (kimlik 10 + no, mini oyun 31 + sıra). Günlük ve görüntüler çıktı klasörüne yazılır. Görevin bitebildiğini gösterir; zorluk ve his için ölçü değildir. Önceki bot bitmeden yenisi başlatılmaz: eskisinin durdurma işareti yeniyi de durdurur.
- **Çizgi roman sayfasını oyundaki gibi görme:** `Oyna.sh dene Kaynak/CizgiRoman/SayfaGoster.cs SayfaGoster.Yap 60 '["M1_Tur,M5_Yatak","<klasör>"]'` her sayfanın tam görüntüsünü yazar. Canlı paneller o anki oyunu gösterir.
- **Neon'a kontrol ettirme:** `neon-kontrol` tarifi (`.claude/skills/neon-kontrol/`); kayıt betiği `Kaynak/PlayKaydi.cs`, sessizdir, oyuna ses gelince ses eklenir.
- **Takılmaya karşı kurulanlar (Oturum 45; derlemede ölçülmedi):**
  - `CimCizici`: çim yerleri arka plan iş parçacığında, hücre görünmeden ~110 m önce hesaplanır; karede en çok 8 hücre (bütün araziler toplamı) ekran kartına gider, tamponlar havuzdan alınır. İç mekâna girip çıkınca hücreler yeniden ayrılmaz.
  - `CanliYonetici`: uzaklık karede 70 canlı ölçülür, yalnız görünenler sıralanır, karede en çok 5 canlının düzeyi değişir. Yeni canlı gelince ya da kamera ışınlanınca tur tek karede biter. 40 m'den uzakta baş çevirme, göz ve ağız hesaplanmaz.
  - `UzakVekiller`: karede en çok 1 ms parça açıp kapatır (`kareBasinaSure`).
  - Çöp toplama elle çağrılır: menüden çıkarken, kapı geçişinde ve kaza kararmasında. `OnGUI` yalnız su damlası varken açıktır.
  - `AcilisIsitmasi` (Oturum 51): yazı tiplerinin bütün harfleri, ayarlar ve How to Play sayfaları ekranın dışında bir kez çizilir, oyunun kodu karede 3 ms'yi aşmadan önceden derlenir; görev listesi, harita ve çizgi roman görünüşü kayıt seçilince yükleme yazısının arkasında ısınır. Yeni yazı tipi eklenirse adı `yaziTipleri` listesine, büyük yeni bir ekran eklenirse `AnaMenu.SayfalariIsit`'e yazılır.
  - `GolgelendiriciIsitma` (AnaMenu nesnesinde): `koleksiyon` alanındaki kaydı ana menünün arkasında ısıtır; alan boşsa ısıtma yapılmaz. Kayıt yalnızca **Development Build**'de toplanır (normal build'de Unity izlemez, dosya boş çıkar): bütün adalar gezilip oyun kapatılınca `%USERPROFILE%/AppData/LocalLow/StorkWorks/Storky/Golgelendirici_*.graphicsstate` oluşur; projeye alınıp alana bağlanır.

## 6. Build

Build'i Safa alır: Windows, normal **Build**, Development Build ve Diagnostics kapalı, sıkıştırma LZ4HC. Test sürümleri Mono, son sürüm IL2CPP (modülü henüz kurulu değil).

**Build sonrası temizlik:** build bazı ayar dosyalarını değiştirir ve boş `Assets/Resources` klasörü bırakır. `URP_*`, `VarsayilanVolume`, `GraphicsSettings`, `ProjectSettings` ve `UnityConnectSettings` `git restore` ile geri alınır; Unity açıksa ardından ForceUpdate yeniden içe aktarma + SaveAssets. `git status` temiz olmalıdır.

## 7. Son sürümden önce kapatılacaklar

Test paneli, görev atlama, F2 bilgisi, hata bildirimi ve ölçüm kaydı Oturum 53'te kaldırıldı. Kalan iki test aracı: **hedef atlama** (F1 ya da D-pad sol basılı; `GorevYonetici.Gec.cs`, hedef bekleyen döngülerdeki `if (Gec())` blokları, `TestBitir` metotları ve `AtlamaIpucu.TestGecti`) ve haritadan ışınlanma: `Dunya` sahnesinde `HaritaEkrani.testSurumu` kapatılır. Bu alan kapalıyken build'de haritanın kendisi de kapanır; önce ışınlanma haritadan ayrılmalıdır. Haritadaki "Teleport" yazıları da o zaman kalkar.

## 8. Tuzaklar

- **"Ran out of Graphics Ring Buffer space" uyarısı (Oturum 45):** 835 canlının ilk karede birden ekran kartına yüklenmesindendi. Oyunda canlı, `CanliYonetici` uzaklığına bakana kadar çizilmez; editörde `CanliAcilisi` kalabalığı Play'den çıkınca parça parça açar. Yeniden çıkarsa aynı karede toplu yüklenen bir şey aranır.
- **Geçici kamera ve nesne** iş bitince silinir; unutulan 6 kamera editörü yavaşlatmıştı (Oturum 42).
- **Silinen nesnenin görüntüsü kalırsa** (GPU Resident Drawer önbelleği) `EditorUtility.RequestScriptReload()` ya da Play'e girmek düzeltir.
- **Play modunda** yeni FBX sahnede görünmez; önce Play'den çıkılır, sonra `ImportAsset(ForceUpdate)`.
- **Satır sonu gürültüsü:** `EditorPipelineConfig.json` ve `ProjectSettings.asset` yalnızca satır sonu farkıyla değişmiş görünebilir; içerik farkı yoksa commit'e alınmaz.
- **Static batching** Mesh LOD'u bozar; hiçbir nesnede static bayrağı bırakılmaz.
- **Eksen:** Blender'da Apply Transform ve Unity'de Bake Axis Conversion birlikte açıktır; biri kapanırsa model dönük gelir.
- **Timeline ve uGUI** paketleri ara sahneler için durur. Play'e girişte kod yenilemesi açık kalır (Safa).
- **Blender MCP** eski sürüm uyarısı verirse Safa eklentiyi günceller (`uvx mcp-for-blender install-addon`, sonra eklentiyi kapatıp açar).
- **HIKAYE'de** düz metin "✅ Karar" ile çelişirse karar geçerlidir.

## 9. Ses

- **Yeni ses:** `SesAdi`'nın **sonuna** ad eklenir (sıra kayıtlıdır, araya girilmez), tarif `Scripts/Editor/SesTarifleri*.cs`'ye yazılır, Unity'de **Storky > Sesler > Hepsini yeniden üret**. Dosyalar, içe aktarma ayarı ve `Sesler/SesKutuphanesi.asset` kendiliğinden yenilenir; dosyalar elle değiştirilmez.
- **Ayar düzeyi:** Settings > Audio'da %50 olağan düzeydir, %100 iki katıdır (`OyunAyarlari.Kazanc`). Bütün oyun `genelKisma` 0,8, konuşma ayrıca `SesCalar.konusmaKisma` 0,625 ile kısılır (Oturum 53).
- **Düzey:** tarife `gurluk` verilir, oyundaki düzey ondan hesaplanır. Ölçü kulağa göredir (A eğrisi, 180 Hz altı kesik, en gür 50 ms): fısıltı −37, dokunuş −32, eylem −28, olay −24, vurgu −21, döngü −31, ortam −40 dB. Sık çalan ses kısa, kısık ve pes olur.
- **Çalma:** `SesCalar.Cal` (2D), `CalYer` (dünyada bir yer), `Dongu` + `Ayarla` + `Sustur` (süren ses), `MenuSesi` (menüde; genel onay sesinin yerine geçer). Denemede `SesCalar.Caldi` olayı çalan her sesi verir.
- **Kendiliğinden bulunanlar:** `OrtamSesleri` ateş, bayrak, kovan, tekne, buhar, çan ve benzerini **prefab adının başından** tanır; adı değişen prefab susar. Kasabalıların adım, süpürge ve çapa anları ile leyleklerin gaga ve tüy anları klipten ölçülüp koda yazılmıştır; klip değişirse yeniden ölçülür.
- **Adım zemini:** `StorkySesleri.AdimSesi`: su, ahşap (prefab adları), sonra arazinin palet satırı. Varlıkların çarpışması `Carpisma` adlı çocuktadır; ad üst nesneden okunur.
- **Hazır sesler (Oturum 52):** `Sesler/Hazir/<Ad>_<n>.wav`, fal'da üretilir. Ham dosyaları `Storky-Others/Ses/Araclar/fal_dinle.py` temizler, `fal_oyuna.py` dikişsiz döngüye ve eşit gürlüğe getirip klasöre yazar; sonra **Storky > Sesler > Hazırları bağla**. Hedef gürlükler `SesUretici.Hazir.cs` tablosundadır; kütüphanede elle değiştirilen düzey korunur. Dört işaret sesini (`IsaretTamam`, `IsaretOdul`, `IsaretKayip`, `Saskinlik`) fal değil `Araclar/isaret_sesleri.py <klasör>` yapar: gerçek tuba ve piyano kaydı, oyundaki damga (`IsaretKayip` ve `Saskinlik`'i Oturum 54'ten beri `agiz_uret.py` yapar). "?!" sesinin 1. çeşidi anne, 2. çeşidi babadır; çizgi roman panelinde `cesit` ile seçilir (0: rastgele).
- **Ortam yatakları:** `OrtamSesleri.Bolge.cs`; deniz, kıyı, liman, kır, kasabalar, kanyon, kale, fabrika ve gece Storky'nin yerine göre seçilir. Yerler kodda sabittir; ada ya da mahalle taşınırsa güncellenir. Nehir, park çocukları, kreş (her 10 emzikte bir bebek susar), kuşlar ve sabah horozu da oradadır.
- **Süren yer sesi:** `SurenSes.Kur(ust, yer, ses, menzil, duzey)`; uzakta durur, üst nesnesi silinince yok olur (horlama, tekne motoru, değirmen, çeşme, fabrika basıncı).
- **Homurtu:** `Homurtu.cs`; konuşma balonu ve altyazı başına bir söz. Kişinin sesi ve perdesi `kisiler` tablosundadır, klip metnin boyuna ve noktalamasına göre seçilir (sıra: kısa, orta, uzun, soru, kızgın, şaşkın). Düzeyi "Voices" ayarındadır. Yeni kişi tabloya eklenmezse ortak erkek sesiyle konuşur. Sesler (Oturum 54): 12 kişi sesi, `Nida`, `IsaretKayip` ve `Saskinlik` kayıt kullanılmadan, gırtlak, boğaz, dil, dudak ve burun boşluğu modeliyle yapılır: `Ses/Araclar/agiz_uret.py <çıktı> <Hazir klasörü>` (~1 dk; `uv run --with numba --with scipy`). Kişilerin huyu `agiz.py` içindeki `KISI`, sözleri `SOZ` ve `OZEL` tablosundadır; `koyu` düşünce ağız kapanır, `puruz` vızıltıyı kırar (kadın ve çocukta düşük tutulur). Dinleme sayfası `agiz_dinle.py`. Neon'un tek tek puanı güvenilmezdir (aynı kayda 8 ve 3 verdi): aynı kişinin seçeneklerini yan yana, sırasını değiştirip iki kez dinlet.
- **Müzik (Oturum 53):** 13 parça, `Sesler/Muzik/<Ad>.ogg`; bizim ezgimiz, gerçek duvar piyanosu ve tuba kayıtlarıyla (VSCO 2 CE, CC0) `Storky-Others/Ses/Araclar/muzik_parca.py` ile çalınır (`python muzik_parca.py <klasör> <Ad>`; çalgılar `muzik_calgi.py`, ham kayıtlar `Ses/Calgilar/VSCO2`, repoya girmez). Yeni parça: `MuzikCalar.Parca`'ya ad, `SesKutuphanesi.muzikler`'e klip.
  - `MuzikCalar` seçer: çizgi romanın kendi müziği (`CizgiRomanVerisi.muzik`), ana menü, görevin isteği, serbest uçuşta yere ve vakte göre bir kez çalıp 70–130 sn (gece 50–95) susan parça (`OrtamSesleri.MuzikYeri`). Düzeyler `Ayar` tablosunda.
  - Görev müziği her karede `MuzikCalar.Iste(parca)` ile istenir; istek kesilince kendiliğinden söner. `Sinsi` takip ve gizlenme, `Telas` son saniyeler, Fizzberry, *Baby Boom* ve *Omar's Dare*, `Firtina` Görev 5, `Oyun` mini oyunlar ve *Air Show*, `Safak` sonlara giden uçuş, `Sus` *Fort Ghost* konseri.
- **Çizgi roman:** her panelin `sesler` listesi vardır; `yazi` −1 ise panelle, değilse o sıradaki yazıyla çalar.
