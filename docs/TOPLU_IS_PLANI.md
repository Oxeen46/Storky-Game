# Storky · Toplu iş planı (Oturum 46)

**Durum:** plan; Safa onaylayana kadar hiçbir işe başlanmaz. İşler bitince bu belge silinir, kalıcı bilgi TEKNIK ve KARARLAR'a geçer.

Kural: Safa istemeden build alınmaz. Her adım ayrı commit olur ve oyunda denenir.

## Sıra

| Adım | İş | Neden bu sırada |
| --- | --- | --- |
| 1 | Çökme izi ve ölçüm kaydı | Sıradaki build'de çökerse sebebi görülsün |
| 2 | Dünya ve model düzeltmeleri | Sokak ağı yolları düzelmiş zemine göre hesaplanır |
| 3 | Oturanlar | Kişileri yeniden dizmeyi gerektirir; 4 ile aynı araç |
| 4 | Sokak ağı, kapıda solma, karakter çarpışması | En büyük iş |
| 5 | Kayıt yuvaları ve How to Play | Dünyadan bağımsız |
| 6 | Optimizasyon ölçümü ve son kontrol | Yeni kalabalığın yükü burada görülür |
| 7 | Build | Safa isteyince |

## 1. Çökme

**Bilinen:** Oturum 45 build'inin 6 ölçümünün 5'i kapanış yazılmadan kesilmiş. Kayıt 5 sn'de bir diske yazıldığı için son 5 sn görünmüyor. Görünen son saniyelerde belirgin bir ani yük ya da FPS düşüşü yok (işlemci 2–4 ms, ekran kartı 2–3 ms); iki oturumda küçük oynama var. Safa'nın iki bilgisayarında çökme yok.

**Safa (Oturum 46):** o bilgisayarda başka programlar da çöküyor; oyuna özel sayılmaz. Ayrı grafik sistemi ya da kısayol yapılmaz.

- Ölçüm kaydı (FPS tutan test dosyası; oyuncunun kaydı değil) saniyede bir diske yazılır, temiz kapanışta son satıra işaret konur. Yalnızca test içindir, son sürümde kaldırılır. Oyuncunun kayıt noktası 10 sn'de bir kalır.
- Oyun açılışta öncekinin temiz kapanmadığını görürse günlüğü `Olcumler`'e kopyalar.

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
- Kuşlarda bacak ölçümü yok; oturan kuşların bacakları da giriyor (Safa). Bu sayıma girmediler.

**Karar:** hem kişiye özel ayar hem genel standart, ikisi de kendiliğinden.
- Dizici her oturan insan ve kuş için, oynayacağı bütün hareketlerde bacağın yüzeyini koltuğa karşı ölçer; öne kayma, yükseklik, ayak yeri ve diz açıklığından en az gireni seçip kişiye yazar.
- Standart: baldır ve ayak koltuğa hiç girmez, uyluk en çok 1,5 cm gömülür. Sağlanamıyorsa o hareket o kişiye verilmez, yine olmazsa başka biri oturtulur.
- Dizici sonunda ölçüyü raporlar; hedef 0 kişi. Yeni bank ve sandalye aynı denetimden geçer.
- Son karar gözle: her koltuk türünden birkaç kişi yakından kontrol edilir.

## 4. Yürüyenler

### Sokak ağı

**Şimdi:** 243 yürüyenin her birinin sabit turu var (ortanca 180 m, ~2 dakika).

**Ağ (düzenlerken hazırlanır):** iki ana adanın yolları (~13 km + ~13 km) ve ev kapıları (510 + 371) düğüm olur; aralarındaki yürünebilir çizgiler şimdiki `CanliYolu` aramasıyla bir kez bulunup dosyaya yazılır. Meydan ve parklarda durak düğümleri vardır.

**Oyunda:** kişi 200–900 m uzakta bir kapı seçer (tek gidiş; sonra yenisini seçer, rota tekrar etmez), ağ üzerindeki en kısa yolla yürür, yolda bazen bir durakta durur, kapıdan girer, 20–90 sn sonra aynı kapıdan çıkıp yeni kapı seçer. Arama yalnızca hazır düğümlerde yapılır, kişi başına birkaç dakikada bir; bir karede en çok bir arama.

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

### Karakter çarpışması (1)

**Konuşuluyor; karar değil.** Safa katı karakter istiyor: dünya geniş, sıkışma nadir. Öneri:

| Durum | Ne olur |
| --- | --- |
| Yerde yürürken ya da koşarken | Karakter katıdır; Storky durur ya da yanından kayar. Yürüyen şimdiki gibi durur, sonra yanından dolaşır. |
| Havada 16 m/s ve altında | Duvar gibi: yanma yok, Storky yanından kayar. Karakterin üstüne konulmaz. |
| Havada 16 m/s üstünde | Storky yanar (duvarla aynı kural). Karakter devrilmez, yalnızca şimdiki tepkisini verir. |
| Uçan kuşlar | Katı olmaz. |

- Kenara kaçma hareketi yapılmaz: oturan, satıcı ve balıkçı kaçamaz, yeni animasyon ister.
- Sıkışma önlemi: iç içe kalınırsa o karakterin çarpışması ayrılana kadar kapanır; kapıda solan karakter katı değildir.
- Yalnızca Storky'nin yakınındakilerin çarpışması açılır.
- Onaylanırsa MODEL_STANDARDI'ndaki "Kalabalık: çarpışma yok" satırı değişir.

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
| Uçarken ve kalkışta tek kareler | Windmill Knoll 90 ms, Olive Groves 55 ms | Büyük olasılıkla ilk kez görülen gölgelendirici; ısıtma kaydı build istediği için şimdilik yapılmaz |
| Kaza | 27–48 ms | Sebebi ölçülür; ilk kullanım yüküyse menüdeyken hazırlanır |
| Menü ve hata notu açma | 27–41 ms | Sebebi ölçülür; oyunu etkilemiyor, öncelik düşük |
| Kapıdan geçiş | 150–350 ms | Kararan ekranın arkasında; dokunulmaz |
| Açılış | ilk iki kare 1–2 sn | Menüden önce; dokunulmaz |

- Stamina halkası düzeltmesi bu build'de yoktu; yenisinde ölçülecek.
- Sokak ağı ve solmanın yükü öncesi ve sonrasıyla ölçülür.
- RX 560'ın yeni sonucu gelmeden grafik kademesi yapılmaz. IL2CPP ayrı iştir.

## Kararlar

- Oyun adı Storky, şirket adı StorkWorks (Unity ayarı; kayıt klasörü `StorkWorks/Storky` olur). Yuvalardan önce değiştirilir.
- 4 kayıt yuvası; silme onay ister.
- Development Build alınmaz.
- Sokak ağı planı kabul edildi.
- **Açık:** karakter çarpışması (bölüm 4).

Blender yalnızca 2. adımda gerekir: Safa açar, eklentide Connect'e basar.
