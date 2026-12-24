# Oturum 44

## Durum (24 Aralık 2026, kullanım sınırında durdu)

**Biten**
- Hata notları part 2: 38 notun hepsi için düzeltme yapıldı. 15'ine oyunda ya da fotoğrafla bakıldı; oyunda bakılmayanlar: 1, 2, 4, 5, 15, 17, 18, 19, 21, 22, 23, 25, 26, 27, 28, 29, 31, 32, 33, 34, 35, 36, 37.
- 35 insan, 22 kuş, 10 yeni leylek sürümü; ortak hareketler, denetleyiciler, prefab'lar (`Storky/Koylu kadrosunu kur`).
- Elde tutulan eşyalar (`Kaynak/Blender/ElEsyasi.py`, `KoyluEsya.cs`, `ElAyak.cs`); tutuşlara Unity'de çizimle bakıldı.
- Ekmek tezgâhı (`EkmekTezgahi01`): Plume Square ve Market Street'te.

**Yapılmadı**
- Karakterlerin yerleştirilmesi, 14 yürüyüş rotası, gökyüzü kuşları. Davranış kodu (`Scripts/Canli/`) derleniyor ama Play'de hiç denenmedi.
- Hareket edecek eşyalar (KARAKTERLER 3a ve 3b).
- Uzak vekiller ve değişen 80 binanın sade hâlleri yenilenmedi; `Arazi.blend` doğrulanmadı; FPS ve build yok.
- TEKNIK, KARAKTERLER, YERLESTIRME ve MODEL_TAKIP güncellenmedi.

**Yerleştirme planı**
- `Kaynak/Dunya/CanliPlani.mjs` yer listesini yazar (kişi, dayandığı eşya, yerel fark, duruş); editörde `CanliDizici` yüksekliği sahneden bulup ayrı `Canlilar` sahnesine dizer. Sahne `Scenes/Bolgeler/` dışında durmalı (o klasörü tarayan araçlar var); `BolgeYukleyici` onu da yüklemeli. Fabrikadakiler `FabrikaIc` sahnesine.
- Rota: 0,5 m ızgarada yol araması (taş zemin tercihli), kapıdan kapıya kapalı tur. Kapılar `evBilgi.mjs` `kapiYeri`.
- Orada olmayan kapılar (model ekseni x, z): HeadOffice 0/12,4 · StaffLounge −3/7,7 · SwaddleStore 0/16 · BoilerHouse 0/12,5 · HarborOffice 0/5,2 · NetLoft −4/7 · HarborMaster −2/6,6 · Town Hall 0/12,4. FishMarket, FishHall ve DepotShed kapısız, açık.
- Oturma yüksekliği: Bank01 0,45 · KusBank01 0,36 · TasBank01 0,54 · Sandalye01–03 0,47 (hepsi +Z'ye bakar) · KafeMasasi01 sandalyeleri x ±0,80, 0,50 · KafeMasasi02 (−0,11; 0,69) ve (0,07; −0,66) · KafeMasasi03 (−0,75; 0,06), (0,80; −0,03), (−0,05; 0,93), (0,03; −0,72), 0,47 · Sezlong01 düz yeri 0,44, baş −Z'de 40° kalkık · Hamak01 X boyunca, en alçak yeri 0,68.
- Tezgâhların önü +Z; satıcı z −0,85'te durur. Küçük kuş satıcılar tezgâhın yanında fıçı ya da kasa üstünde durmalı (tezgâh arkasında görünmüyorlar).
- Bilinen kod işi: `Canli.LateUpdate`, kişi ekranda değilken baş çevirmeyi atlamalı (animatör durunca dönüş birikir).
