# Oturum 32 · Leylek kadrosu, iç mekânlar Unity'de, kapıdan giriş ve çıkış

## Yapılanlar

- **Karakter standardı:** [KARAKTERLER](../../KARAKTERLER.md) yeniden yazıldı (liste, iskelet, klipler, sıra); MODEL_STANDARDI bölüm 4, 8 ve 13 buna göre düzeltildi.
- **Leylek kadrosu:** 9 model (`Omar01`, `Simone01`, `Janice01`, `Mufettis01`, `RakipKurye01`, `LeylekIsci01–03`, `Percy01`), Storky'nin iskeletiyle; 6 yeni klip (toplam 27), prefab'lar ve `LeylekNpc`. Sahneye konan işçiler Safa'nın isteğiyle kaldırıldı.
- **İç mekânlar Unity'de:** `Scenes/IcMekan/` altında `StorkyEviIc`, `FabrikaIc`, `CocukOdasi`; sahneleri `Storky/Ic mekan/Sahneleri kur` kurar. Lamba ışığı için `Dunya` shader'ına `_IC_MEKAN` eklendi.
- **Kapıdan giriş ve çıkış:** Storky'nin evi (The Grove) ve Cradle Line Hall (StorkWorks). Kapıda "F Enter" / "F Exit" (gamepad X/□) → siyah ekran → sahne. Çıkınca leylek kapının önünde, sırtı kapıya dönük. Kod `Scripts/IcMekan/`.
- **Uzaktan simge:** Kapı görüşe girince üstünde tuş simgesi belirir (ev 25 m, fabrika 45 m; mesafeleri Claude seçti).
- **İçeride kurallar:** Uçma yok, evde koşma yok; kamera duvar dibinde yukarı kalkar. Haritada binanın yeri görünür; haritadan ışınlanınca dışarı çıkılır.
- **Yürüyüş düzeltmesi:** Leylek iki eşya arasında sıkışıyordu; adım tıkanınca hız sıfırlanıyor (`LeylekHareket.YerdeIlerle`).

## Kararlar

- Keçi, kedi ve yengeç oyunda olmayacak; hikâyedeki yerleri ayrıca konuşulacak.
- Karakter listesi ve standardı onaylandı.
- Leylek kadrosu ve iç mekân sahneleri onaylandı; karakterlerin dizimi sonra.

## Test bekleyenler

- Evde komodin ile yatağın arasına girip çıkma: düzeltme derlendi, oyunda denenmedi.
- Aynı düzeltme dış dünyadaki yürüyüşü de etkiler: duvar ve çit diplerinde yürüme.
- Fabrikanın çıkışındaki simge, simge mesafeleri ve gamepad ile giriş-çıkış.
- Kadronun ve iç mekânların FPS'e etkisi ölçülmedi.

## Sonraki adım

- Safa'nın test sonucu, sonra sıradaki büyük iş: yerleşim düzeltmeleri (öneri), model oturumu, su derinliği ya da karakterlerin dizimi.
- İç mekânlarda kalanlar: Omar, Janice ve Simoné'nin dizimi, mektup, kayıt, pencere arkası görüntüsü, bant ve çark hareketi, Timmy'nin sabah ışığı.
