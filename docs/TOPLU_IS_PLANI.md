# Storky · Toplu iş planı (Oturum 46)

**Durum:** plan; Safa onaylayana kadar hiçbir işe başlanmaz. İşler bitince bu belge silinir, kalıcı bilgi TEKNIK ve KARARLAR'a geçer.

Kural: Safa istemeden build alınmaz. Her adım ayrı commit olur ve oyunda denenir.

## Sıra

| Adım | İş | Neden bu sırada |
| --- | --- | --- |
| 1 | Çökme izi ve ölçüm kaydı | Sıradaki build'de çökerse sebebi görülsün |
| 2 | Dünya ve model düzeltmeleri | Sokak ağı yolları düzelmiş zemine göre hesaplanır |
| 3 | Oturanlar | Kişileri yeniden dizmeyi gerektirir; 4 ile aynı araç |
| 4 | Sokak ağı, kapıda solma, yanından dolaşma | En büyük iş |
| 5 | Kayıt yuvaları ve How to Play | Dünyadan bağımsız |
| 6 | Optimizasyon ölçümü ve son kontrol | Yeni kalabalığın yükü burada görülür |
| 7 | Build | Safa isteyince |

## 1. Çökme

**Bilinen:** Oturum 45 build'inin 6 ölçümünün 5'i kapanış yazılmadan kesilmiş. Kayıt 5 sn'de bir diske yazıldığı için son 5 sn görünmüyor. Görünen son saniyelerde belirgin bir ani yük ya da FPS düşüşü yok (işlemci 2–4 ms, ekran kartı 2–3 ms); iki oturumda küçük oynama var. Safa'nın iki bilgisayarında çökme yok.

**Şüpheler (hiçbiri kanıtlı değil):** o bilgisayarın kendi sorunu; o build'de açık olan deneysel gölgelendirici izi (kapatıldı); D3D12 sürücüsü.

- Ölçüm kaydı saniyede bir diske yazılır; temiz kapanışta son satıra işaret konur.
- Oyun açılışta öncekinin temiz kapanmadığını görürse `Player-prev.log`'u ve varsa çökme klasörünü `Olcumler`'e kopyalar; dosya aramak gerekmez.
- Build'e D3D11 de eklenir, yanına D3D11 ile açan bir kısayol konur. D3D12'de çöküp D3D11'de çökmezse sebep D3D12 tarafındadır; ikisinde de çökerse günlüğe bakılır. Eklemenin build boyuna etkisi ölçülür.

## 2. Dünya ve model düzeltmeleri

Parantezdeki sayı 25 Aralık hata notunun numarasıdır.

| İş | Karar |
| --- | --- |
| Soba (3) | Boru tavana kadar katı olur. |
| Horoz ibiği (4) | Kafaya oturtulur; aynı gövdeden türeyen kuşlara da bakılır. |
| StorkWorks boruları (5, 6, 7) | Duvara, kazana ve motora ulaşacak kadar uzatılır (`MeydanPark.mjs`). |
| Satıcı kuşlar (8) | Su varili yerine ters koli üstünde dururlar; bütün kuş satıcılara uygulanır. |
| Bayrak (9) | Eski model değil, `BayrakDirek02` (dünyada 15 tane). Bez büyür, çatal uçlu olur, üstüne leylek işareti gelir, daha çok bölünür ki dalgalansın. |
| Yıkık kule (10) | Zemin yenilenir, üst üste binen yüzeyler ayrılır (`Bastion02`, 3 tane). |
| Kaydırak (11) | Destekler kaydırağa kadar uzatılır (8 tane). |
| Kuyu (13) | Su yükseltilir, içindeki arazi ve çim gizlenir (3 kuyu). |
| Köprü (14, 15) | Uçlara rampa, orta ayaklar zemine kadar (`AhsapKopru02`). |
| Rıhtım (16) | Taş zemin yola kadar sürer; öbür rıhtım uçlarına da bakılır. |
| Paket masası (17) | `DagitimMasasi01` yenilenir: hediye yerine kundak, battaniye, biberon, patik, çıngırak ve bebek bezi. Havada duran parça kalmaz. |
| Fabrika eşiği (18) | Zemin kapıya kadar uzatılır. |
| Kazan (19) | Üstüne çıkılabilir (her sağlam yüzeye konulur). Çarpışma kubbenin biçimine uydurulur, leylek gömülmez. Dışarıdaki 2 kazan da düzelir. |

## 3. Oturanlar

**Bulgu:** ölçülen oturan insanların 15'inde baldır koltuğun içine giriyor; çoğu kafe sandalyelerinde. Koddaki açıklar:
- Kişi yalnızca ana oturma hareketine göre yerleşiyor; ayaklar yere uzatılınca dizin yeri değişiyor ama yeniden ölçülmüyor.
- Sohbet ve uyuklama hareketleri hiç ölçülmüyor.
- Kuşlarda bacak ölçümü yok (bu sayıma da girmediler).

**Karar:** hem kişiye özel ayar hem genel standart, ikisi de kendiliğinden.
- Dizici her oturan için, oynayacağı bütün hareketlerde bacağın yüzeyini koltuğa karşı ölçer; öne kayma, yükseklik, ayak yeri ve diz açıklığından en az gireni seçip kişiye yazar.
- Standart: baldır ve ayak koltuğa hiç girmez, uyluk en çok 1,5 cm gömülür. Sağlanamıyorsa o hareket o kişiye verilmez, yine olmazsa başka biri oturtulur.
- Dizici sonunda ölçüyü raporlar; hedef 0 kişi. Yeni bank ve sandalye aynı denetimden geçer.
- Son karar gözle: her koltuk türünden birkaç kişi yakından kontrol edilir.

## 4. Yürüyenler

### Sokak ağı

**Şimdi:** 243 yürüyenin her birinin sabit turu var (ortanca 180 m, ~2 dakika).

**Ağ (düzenlerken hazırlanır):** iki ana adanın yolları (~13 km + ~13 km) ve ev kapıları (510 + 371) düğüm olur; aralarındaki yürünebilir çizgiler şimdiki `CanliYolu` aramasıyla bir kez bulunup dosyaya yazılır. Meydan ve parklarda durak düğümleri vardır.

**Oyunda:** kişi 150–600 m uzakta bir kapı seçer, ağ üzerindeki en kısa yolla yürür, yolda bazen bir durakta durur, kapıdan girer, 20–90 sn sonra aynı kapıdan çıkıp yeni kapı seçer. Arama yalnızca hazır düğümlerde yapılır, kişi başına birkaç dakikada bir; bir karede en çok bir arama.

| Konu | Karar |
| --- | --- |
| Kim katılır | Kapılı turu olan 120 ve sokak ile meydanda gezen 48 kişi: ~168. Bunlardan adı olan 14 kişi kendi mahallesinde kalır. |
| Kim katılmaz | Koşan çocuklar, sahil, fabrika avlusu, küçük park ve iskele kuşları, keşif adaları: ~75. Turları aynı kalır. |
| Mahalle dengesi | Her mahallenin hedef sayısı vardır; boşalan mahallenin kapıları daha çok seçilir. Hiçbir yer boşalmaz ya da yığılmaz. |
| Oyuncu uzaktayken | Şimdiki gibi 0,4 sn'de bir ilerlerler; ışınlanıp dönünce yürüyenler başka yerdedir. |
| Oyuncu evdeyken | Dünya kapalı olur; çıkınca geçen süre kadar ilerletilirler. |
| Karşılaşma | Herkes yolun sağından yürür, gerekirse şimdiki gibi yana çekilir. |
| Yol bulunamazsa | Kişi içeride kalır, sonra başka kapı dener; ortada takılan olmaz. |
| Görev | Bir kişi sonradan ağdan alınıp göreve verilebilir. |

**Riskler:** kapı önünde yığılma (kapı başına bir kişi), yanlış zemin ya da su (dizici denetler), değişikliğin büyüklüğü (eski tur sistemi kalanlar için durduğundan geri dönülebilir).

**Bitti ölçütü:** 30 dakikalık hızlandırılmış denemede takılan, suya giren ya da duvardan geçen yok; hiçbir mahalle hedefinin yarısının altına ya da iki katının üstüne çıkmıyor; kare süresi artışı 0,2 ms'nin altında.

### Kapıda kaybolma (2)

Kişi boyunu korur: kapıya doğru son adımını atarken ~0,4 sn'de solar, çıkarken aynı biçimde belirir. Kapılar açılmadığı için kapalı kapının içinden geçmek hayalet gibi durur; solma bunu örter. Bakılmıyorken doğrudan kaybolur.

### Karakterlerin içinden geçme (1)

**Karar:** karakterler katı olmaz; Storky itilmez ve durdurulmaz.
- Yürüyen, önündeki Storky için şimdiki gibi durur; beklemesi bitince içinden geçmek yerine yanından dolaşır. Rotasından çıkmaz: yalnızca kendi yolunda en çok 0,6 m yana kayar ve geri döner; yanı doluysa beklemeyi sürdürür.
- Duran ve oturanların içinden geçilir (şimdiki gibi). Havada hiçbir şey değişmez.
- Neden: katı karakter dar sokakta ve kapı önünde oyuncuyu sıkıştırır, uçarken kaza sebebi olur.

## 5. Kayıt yuvaları ve How to Play

- Ana menüde tek **Play** düğmesi; 4 yuvalı ekran açılır. Dolu yuva sürdürür, boş yuva yeni oyun başlatır. Yuvada yer adı, oyun süresi ve son tarih yazar.
- Silme: yuva seçiliyken ayrı bir tuş; yalnızca silme onay ister.
- Şimdiki tek kayıt 1. yuvaya geçer.
- How to Play: kısa başlıklar, büyük yazı, tuş simgeleri, soldan konu seçme; metin güncellenir.
- L3 + R3'ün açtığı Unity ekranı kapatılır.

## 6. Optimizasyon

**Şimdiki yer:** RTX 4060 laptop, 1440p, VSync açık: ortalama 143–144 FPS; işlemci ~2,5 ms, ekran kartı ~2,5 ms. 144 FPS için kare başına 6,9 ms var, yani bu donanımda ortalama hız için iş gerekmiyor. Kalan sorun tek tük takılma.

| Takılma | Ölçülen | Yapılacak |
| --- | --- | --- |
| Uçarken ve kalkışta tek kareler | Windmill Knoll 90 ms, Olive Groves 55 ms | Büyük olasılıkla ilk kez görülen gölgelendirici; ısıtma kaydı alınır (Development Build ister) |
| Kaza | 27–48 ms | Sebebi ölçülür; ilk kullanım yüküyse menüdeyken hazırlanır |
| Menü ve hata notu açma | 27–41 ms | Sebebi ölçülür; oyunu etkilemiyor, öncelik düşük |
| Kapıdan geçiş | 150–350 ms | Kararan ekranın arkasında; dokunulmaz |
| Açılış | ilk iki kare 1–2 sn | Menüden önce; dokunulmaz |

- Stamina halkası düzeltmesi bu build'de yoktu; yenisinde ölçülecek.
- Sokak ağı ve solmanın yükü öncesi ve sonrasıyla ölçülür.
- RX 560'ın yeni sonucu gelmeden grafik kademesi yapılmaz. IL2CPP ayrı iştir; çökme anlaşılmadan derleme türü değiştirilmez.

## Safa'dan gereken kararlar

1. Oyun ve şirket adı (öneri: oyun "Storky"; şirket adını Safa yazar). Kayıt yeri bu ada bağlı; yuvalardan önce değişmeli.
2. Kayıt yuvası 4 tane, silme onaylı (öneri: evet).
3. Gölgelendirici kaydı için bir Development Build (öneri: evet, 7. adımda, normal build'den önce).
