# Credits · Dış kaynaklar ve lisanslar

Storky'de kullanılan, ekip dışında üretilmiş veya yapay zekâ araçlarıyla üretilmiş varlıklar. Burada yazmayan her şey (kod, dünya, karakterler, evler ve öteki modeller) ekibindir.

## 3D modeller ve insan hareketleri

| Varlık | Kullanıldığı yer | Kaynak / araç | Lisans | Bağlantı | Tarih |
|---|---|---|---|---|---|
| Bazı bina, makine, eşya ve kaya modellerinin ilk biçimi (kale kapısı, meclis binası, kemer kaya, kitaplık, sandık ve benzeri) | `Models/Binalar/`, `Models/Dekor/`, `Models/Dogal/` | Yapay zekâ: Meshy, yazıdan 3D, dokusuz. Ekip Blender'da düzeltti, sadeleştirdi ve kendi renk paletiyle boyadı; bir bölümünü baştan yaptı | Ücretli plan (Pro): çıktı kullanıcının, ticari kullanım açık. İsim yazma şartı bulunmadı | https://www.meshy.ai/terms-of-use | 2026-12-07 ve sonrası |
| İnsanların iskeleti ve hareketleri (yürüme, koşma, oturma, konuşma, balık tutma ve benzeri) | `Insan_Animasyonlar.fbx`, bütün insan karakterler | Meshy: otomatik iskelet, hazır hareket kitaplığı ve yazıdan hareket. İnsan modellerini ekip Blender'da yaptı | Ücretli plan (Pro): iskelet ve hazır hareketler ürünün parçası olarak kullanılır | https://www.meshy.ai/terms-of-use | 2026-12 |

Storky'nin, öteki leyleklerin ve bütün kuşların modeli, iskeleti ve hareketleri ekip tarafından Blender'da yapıldı.

## Görseller

| Varlık | Kullanıldığı yer | Kaynak / araç | Tarih |
|---|---|---|---|
| Ana menüdeki leylek harfli STORKY yazısı ve seçenekleri tutan gaga | `Textures/AnaMenuYazi`, `AnaMenuGagaUst`, `AnaMenuGagaAlt` | Yapay zekâ: Google Antigravity'nin görsel aracı; ekip oyuna uyarladı | 2026-12-29 |
| Baby Basket el ilanı | `Textures/Resimler/ElIlani01` | Yapay zekâ: Google Antigravity'nin görsel aracı | 2026-12-29 |
| Gamepad silüeti | `Textures/GamepadSiluet` | Yapay zekâ: Google Antigravity'nin görsel aracı | 2026-12-15 |

Çizgi roman sayfaları, konuşmalardaki yüz resimleri ve menü manzarası oyunun kendi 3D sahnelerinde çekildi. Konsept ve referans görsellerinin bir bölümü de yapay zekâyla üretildi; bunlar oyunda yer almaz.

## Müzik ve sesler

| Varlık | Kullanıldığı yer | Kaynak / araç | Lisans | Bağlantı | Tarih |
|---|---|---|---|---|---|
| Tuba ve duvar piyanosu kayıtları (VSCO 2 Community Edition, Versilian Studios) | Oyunun bütün müzikleri (`Sesler/Muzik/`), görev tamam ve küçük başarı sesleri (`Sesler/Hazir/IsaretTamam`, `IsaretOdul`) | Ekip bu kayıtlarla kendi ezgisini çaldırdı | CC0 1.0 | https://github.com/sgossner/VSCO-2-CE | 2026-12-29 |
| 30 hazır efekt: ortam sesleri, su, bebekler, horoz, martı, horlama, seyirci, tuba notaları ve benzeri | `Sesler/Hazir/` | Yapay zekâ: ElevenLabs Sound Effects v3, fal.ai üzerinden; ekip temizleyip kesti | fal'da "Commercial use"; ElevenLabs koşulları oyunun içinde kullanıma izin verir, sesin tek başına dağıtılmasına izin vermez. İsim yazma şartı bulunmadı | https://fal.ai/models/elevenlabs/sound-effects/v3 · https://elevenlabs.io/sound-effects-terms | 2026-12-29 |
| 12 hazır efekt: dalga kırılması, gök gürültüsü, ördekler, güvercin, sürü, domates, su ve benzeri | `Sesler/Hazir/` | Yapay zekâ: Mirelo SFX 2.1, fal.ai üzerinden; ekip temizleyip kesti | fal'da "Commercial use"; Mirelo koşullarında isim yazma şartı yalnızca ücretsiz planda | https://fal.ai/models/mirelo-ai/sfx2.1/text-to-audio/mono · https://mirelo.ai/terms | 2026-12-29 |
| Öteki bütün efektler ve karakterlerin konuşma mırıltıları | `Sesler/*.wav`, `Sesler/Hazir/Homurtu*` | Ekip kodla üretti; dış kaynak yok | Ekibin | | 2026-12 |

## Yazı tipleri

| Varlık | Kullanıldığı yer | Lisans | Bağlantı |
|---|---|---|---|
| Bangers (The Bangers Project Authors); `StorkyBaslik` bundan türetildi | Başlıklar | [SIL OFL 1.1](https://scripts.sil.org/OFL) (`Yazitipleri/Bangers-OFL.txt`) | https://github.com/googlefonts/bangers |
| Comic Neue (The Comic Neue Project Authors) | Arayüz ve çizgi roman | [SIL OFL 1.1](https://scripts.sil.org/OFL) (`Yazitipleri/ComicNeue-OFL.txt`) | https://github.com/crozynski/comicneue |

## Araçlar

Unity 6 (URP), Blender, Claude Code (kodda, modellemede ve belgelerde yardımcı yapay zekâ), Google Antigravity (görsel üretimi ve kontrol), Meshy, fal.ai.
