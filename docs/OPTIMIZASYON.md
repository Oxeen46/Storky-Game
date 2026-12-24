# Storky · Optimizasyon planı

**Durum:** öneri; Safa onaylamadan uygulanmaz (Oturum 45). Uygulanıp ölçülen madde buradan silinir, kalıcı bilgi [TEKNIK](TEKNIK.md) bölüm 5'e yazılır. Plan bitince bu belge silinir.

## Hedef

- Görüntü ve canlı, eşya, çim sayısı aynı kalır.
- Ortalama FPS'ten önce **ani takılmalar** giderilir: 40 m/s ile uçarken 8,3 ms'yi (120 FPS) aşan kare kalmasın.
- RX 560, 1080p: 60 FPS. RTX 4060 Laptop: 120 FPS ve üstü.

## Bugünkü durum

Oturum 45 derlemesi, 1080p, RTX 4060 Laptop, editör açıkken (iki tur; rotalar 30 ve 60 m/s):

| Ne | Değer |
| --- | --- |
| Durduğu yerde ortalama | 2,4–4,1 ms (yaklaşık 250–400 FPS) |
| Uçarken ortalama | Featherby 3,5 ms, Olive Groves 3,8 ms, denizden adaya yaklaşma 2,2 ms |
| Uçarken en kötü kare | 9–12 ms; 22 saniyelik Featherby uçuşunda 8,3 ms'yi aşan 53 kare (saniyede ~2) |
| İlk açılışa özgü takılma | Olive Groves'ta tek bir 140 ms'lik kare; ikinci açılışta yok |
| Kimin yükü | İşlemci 2,2–3,6 ms, ekran kartı 0,7–1,6 ms: sınır işlemcide |
| Bellek | RAM en çok 2,1 GB (16'dan), VRAM en çok 0,7 GB (8'den) |
| Açılış | İlk açılış 5,6 sn, sonraki 3,0 sn |
| RX 560 | Ölçülmedi |

Yani ortalama iyi, sorun arada gelen uzun kareler. Kamera dururken bile karelerin %1'i ortalamanın iki katını aşıyor; bu düzenli aralık, 0,25 saniyede bir çalışan kontrolleri gösteriyor (kesin sebep madde 2 ve 3 yapılınca ölçümle anlaşılır).

## Takılmaların sebepleri

Süreler editörde, 40 m/s ile Villamar üstünde uçarken ölçüldü; derlenmiş oyunda daha kısadır ama sıraları aynıdır.

| Sebep | Tek karede | Neden |
| --- | --- | --- |
| Çim kurulumu (`CimCizici`) | 4–6,6 ms | Yaklaşılan arazide hücrelerin çim yerleri oyun sırasında hesaplanır; her arazi parçası aynı karede kendi payını kurar |
| Çöp toplama (GC) | 3–5,8 ms | Oyun her karede ~0,7 KB çöp bırakır; toplayıcı arada bir çalışır |
| Kalabalık yönetimi (`CanliYonetici`) | 1,4–2,1 ms, 0,25 sn'de bir | 835 canlının uzaklığı, sıralaması ve seviyesi tek karede hesaplanır |
| Yeni görünen nesnelerin ekran kartına kaydı | 1,2–1,5 ms | Bölge vekilden asıl modellere dönerken karede 300 parça açılır |
| Uzak vekil kontrolü (`UzakVekiller`) | 0,4–1 ms, 0,25 sn'de bir | Kalabalık kontrolüyle aynı kareye denk gelebilir |
| İlk kez görülen gölgelendirici (olası) | derlemede 140 ms, bir kez | Ekran kartı ilk kullanımda hazırlar; yalnızca ilk açılışta görüldü |

## Yapılacaklar (sırayla)

Her madde ayrı yapılır, öncesi ve sonrası aynı ölçüm turuyla karşılaştırılır, kazandırmayan geri alınır.

### 1. Takılmalar

1. **Çimi önceden hazırlamak.** Hücre verisi oyun açılırken arka planda hesaplanır ve RAM'de tutulur; uçarken yalnızca hazır veri ekran kartına gider. Kare başına sınır bütün araziler için ortak olur, uçuş yönündeki hücreler önce gelir. En büyük tek takılma budur. Risk: düşük; görüntü birebir aynı kalmalı.
2. **Kalabalık hesabını karelere yaymak.** 835 canlı tek karede değil, 15 karede sırayla gözden geçirilir; tam sıralama yerine yalnızca en yakın 45 seçilir. Risk: düşük.
3. **Kontrolleri ayrı karelere koymak.** Kalabalık, uzak vekil ve çim aynı karede çalışmaz; vekilden asıla geçişte sınır parça sayısı değil süre olur (karede en çok ~1 ms). Risk: geçiş biraz uzar; geç açılan bölge görünmemeli.
4. **Çöp bırakmamak.** Arayüzdeki (`LeylekHud`, IMGUI) ve `UzakVekiller`'deki kare başı ayırmalar kaldırılır; temizlik yükleme ekranında ve kapı kararmalarında elle yapılır. Risk: düşük.
5. **Gölgelendiricileri açılışta ısıtmak.** Oyun bir kez gezilip kullanılan gölgelendirici durumları kaydedilir, yükleme ekranında hazırlanır (`GraphicsStateCollection`). İlk açılıştaki 140 ms'lik takılmanın sebebi büyük olasılıkla budur; önce tekrarlanıp doğrulanır. Risk: Unity 6.3'te deneysel; yükleme biraz uzar.

### 2. Sürekli yük (işlemci)

Oyunu ekran kartı değil işlemci sınırlıyor; ortalama FPS buradan artar.

6. **IL2CPP derleme.** Test sürümü Mono; C# kodumuz IL2CPP'de genelde daha hızlı çalışır. Ölçüp karşılaştırılacak. Gerekli: Unity Hub'dan Windows IL2CPP modülü ve Visual Studio C++ araçları (kurulu değil; Safa kurar). Bedeli: derleme uzar.
7. **Uzaktaki canlının hareketini seyrek hesaplamak.** Yakındakiler her kare, uzakta ekranda birkaç piksel kaplayanlar 2–3 karede bir. Risk: orta; uzaktaki yürüyüşün takıldığı görülürse sınır uzağa alınır.
8. **Sıralı kod.** 835 ayrı `Update` yerine tek yönetici döngüsü. 1–5 yetmezse yapılır.

### 3. RAM ve VRAM

9. **Yer varken daha çok şeyi bellekte tutmak.** İkisinde de bol yer var. Madde 1'in çim verisi RAM'e; ekran kartında kurulu çim hücrelerinin bırakılma mesafesi uzatılır (geri dönünce yeniden kurulmaz). Sınır: oyun en çok ~3 GB RAM ve RX 560'ın 4 GB'ına sığmak için ~2,5 GB VRAM kullanır.
   Bölge sahneleri ve modeller zaten açılışta tamamen yükleniyor; bunlar için ek ön yükleme kazanç getirmez.

### 4. Eski ekran kartı

10. **RX 560'ta ölçüm.** Aynı derleme orada `-olcumTuru -ucus -denemeler ...` ile çalıştırılır. Orada sınır büyük olasılıkla ekran kartıdır; kademeler (Yüksek / Orta / Düşük) bu sonuçla ayarlanır. DX11 ile de bir kez karşılaştırılır.

## Yapılmayacaklar

- Canlı, eşya veya çim azaltmak; çizim mesafesini kısaltmak.
- Kalabalığı hazır kaydedilmiş dokuyla (VAT) çizmek: binlerce kişi için iyidir; bizde aynı anda en çok 45 duran canlı ve yürüyenler tam hareketli, emeği ve görüntü riski kazancından büyük.
- Bölgeleri uçarken yükleyip boşaltmak: bellek yetiyor, yeni takılma getirir.

## Ölçüm yöntemi

`Storky.exe -olcumTuru -ucus`, 1080p, editör kapalı veya boşta. Bakılan: rotaların P99,9 ve en kötü karesi, 8,3 ms'yi aşan kare sayısı, noktaların ortalaması, RAM ve VRAM. Rotalara 40 m/s eklenecek (yeni hız tavanı).

## Kaynaklar

- Gölgelendirici ısıtma: [Unity forumu](https://discussions.unity.com/t/prevent-shader-compilation-stutters-with-pso-tracing-in-unity-6/951031), [Unity 6.3 belgesi](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/experimental/rendering/graphicsstatecollection)
- Artımlı çöp toplama işi böler, azaltmaz: [Unity belgesi](https://docs.unity3d.com/Manual/performance-incremental-garbage-collection.html)
- Animator ve görünmeyen canlılar: [Unity belgesi](https://docs.unity.com/en-us/engine/6000.3/manual/animation-section/animation-mecanim/mecanim-peformanceand-optimization)
- Mono ve IL2CPP: [Unity belgesi](https://docs.unity3d.com/Manual/scripting-backends-intro.html)
- Kalabalıkta VAT: [Unity yazısı](https://unity.com/blog/rendering-at-scale-efficient-strategies-for-massive-object-counts)
- DX11 ve DX12 farkı: [Unity forumu](https://discussions.unity.com/t/is-performance-parity-planned-between-dx12-and-dx11/1616930)
