# Oturum 30 · Oyun içi hata bildirimi ve iç mekân planı

## Yapılanlar

- Build'in değiştirdiği 7 ayar dosyası geri alındı (Unity içinden yeniden içe aktarma); neyin neden değiştiği Safa'ya anlatıldı (URP shader eleme değerleri, boş volume profili, eksik betikli iki volume bileşeni, static batching, Unity Connect).
- Test edenler için oyun içi hata bildirimi: F4 / D-pad aşağı ile tür, not, leylek ve kamera konumu, bölge, durum, FPS, grafik kademesi ve 640 px görüntü. Build'de exe yanındaki `HataNotlari/` klasörüne (`Notlar.csv` + `Goruntuler/`), editörde `Others/Storky-Others/HataNotlari/Editor/`'e yazar. Unity'de `Storky/Dunya/Hata notlari` penceresi raporları listeler (Git, Işınla, Görüntü, tamam işareti). Klavye, sanal gamepad ve kayıt denendi; görüntü rengi ve "Git" kamerasındaki kayma düzeltildi.
- Commit'ler push edildi (Safa'nın isteğiyle).
- DURUM denetlendi: model düzeltme ve yeniden yapım listeleri Oturum 26'da bitmiş; açık kalanlar DURUM "Oturum 31" listesine yazıldı.
- İç mekânlar: zorunlu sahneler belirlendi; konseptler üç turda üretildi (Antigravity, kota dolunca Meshy ile düzeltme, 30 kredi); dördü onaylandı (`Others/Storky-Others/Konseptler/IcMekan/*_SECILDI.png`).
- İç mekân iş planı yazıldı: `Others/Storky-Others/IcMekanPlani.md` (kararlar, kurallar, eşya listesi var / değişecek / yeni, Unity sahneleri ve kod, sırayla iş adımları). GitHub'a girmez; yolu DURUM'da.

## Kararlar

- Hata bildirimi final sürümden önce kaldırılacak (Safa); kaldırma listesi DURUM'da.
- İç mekânlar (Safa onayladı; KARARLAR "İç mekânlar", "İç mekânda", "Pencereden dışarısı"): oynanabilir iki sahne (Storky'nin evi; fabrika içi + asma kattaki kapısız Simoné ofisi), çizgi roman için çocuk odası seti; kapıda etkileşim → siyah ekran; pencere kararı sürüyor (360° görüntü); yalnızca zorunlu etkileşimler, evde pano yok, gramofon yok; ev içi dıştan 1,2 kat; fabrika salonu binanın yarısı; evde koşma kapalı; içeride kaydedilen oyun kapının önünde başlar; Omar, Janice, Simoné yürümez.
- Sonraya: gece görevinden sonra sabah ev içinde mi uyanılır.

## Test bekleyenler

- Hata bildirimi test edenlerin elinde; gelen `HataNotlari` klasörleri.
- Hata bildirimi panelinin görünüşü yalnızca ölçüldü, ekran görüntüsüyle bakılmadı.

## Sonraki adım

- Safa'nın ikinci build'inden sonra değişen 7 ayar dosyası yine geri alınacak.
- Test geri bildirimleri; sonra Safa'nın seçtiği büyük iş (iç mekânlar, yerleşim düzeltmeleri, model oturumu, su derinliği). İç mekâna başlarken Blender eklentisi güncellenmeli.
