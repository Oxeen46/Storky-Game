# Storky · Optimizasyon planı

**Durum:** takılma maddeleri Oturum 45'te yapıldı; nasıl çalıştıkları [TEKNIK](TEKNIK.md) bölüm 5'te. Kazançları henüz derlemede ölçülmedi, sonuç Safa'nın yeni build'indeki testte görülecek. Plan bitince bu belge silinir.

Kural: görüntü ve canlı, eşya, çim sayısı aynı kalır.

## Değişmeden önceki durum

Oturum 45 derlemesi, 1080p, RTX 4060 Laptop, editör açıkken. Karşılaştırma için durur.

| Ne | Değer |
| --- | --- |
| Durduğu yerde ortalama | 2,4–4,1 ms |
| Uçarken ortalama | Featherby 3,5 ms, Olive Groves 3,8 ms, denizden adaya yaklaşma 2,2 ms |
| Uçarken en kötü kare | 9–12 ms; 22 saniyelik Featherby uçuşunda 8,3 ms'yi aşan 53 kare |
| İlk açılışa özgü takılma | Olive Groves'ta tek bir 140 ms'lik kare; ikinci açılışta yok |
| Kimin yükü | İşlemci 2,2–3,6 ms, ekran kartı 0,7–1,6 ms |
| Bellek | RAM en çok 2,1 GB, VRAM en çok 0,7 GB |
| Açılış | İlk açılış 5,6 sn, sonraki 3,0 sn |

## Yapıldı (Oturum 45)

1. Çim arka planda hesaplanır; ekran kartındaki çim daha geç bırakılır.
2. Kalabalık hesabı karelere yayıldı.
3. Uzak bölge geçişi süreyle sınırlandı.
4. Her karede bırakılan çöp azaltıldı; temizlik kararan ekranlarda yapılır.
5. Gölgelendirici ısıtma kuruldu (kaydı henüz yok, "Kalanlar" 1).
6. Uzaktaki canlıda baş, göz ve ağız hesaplanmaz.

## Yapıldı (Oturum 46)

1. Stamina halkası her karede baştan boyanmıyor (editörde 8,8 ms yerine 0,2 ms). Safa'nın Oturum 45 build'indeki FPS düşüşleri stamina değişirken oluyordu.
2. Fare için ayrı ayar gerekmedi: hızlı fare olayları kare süresini değiştirmiyor.
3. Sokak ağı, solma ve karakter teması yük getirmedi (editör): 243 yürüyen karede 0,1–0,2 ms, rota araması en çok 0,13 ms.
4. Kazadaki uzun kare, ekran karardığında bilerek yapılan bellek temizliğidir; oyuncu görmez, dokunulmaz. Menü açılışı 10–18 ms (editör).

## Kalanlar

1. **Isıtma kaydını projeye almak.** Kayıt yalnızca Development Build'de toplanır; normal build'in kaydı boş çıktı (Oturum 46), yani ısıtma henüz hiç çalışmadı. Safa Development Build alınmayacağına karar verdi (Oturum 46); şimdilik bekler.
2. **IL2CPP derleme.** C# kodu genelde daha hızlı çalışır. Gerekli: Unity Hub'dan Windows IL2CPP modülü ve Visual Studio C++ araçları (kurulu değil; Safa kurar). Derleme uzar.
3. **RX 560'ta deneme.** Oyun orada takılırsa kademeler (Yüksek / Orta / Düşük) ona göre ayarlanır.
4. Hâlâ takılma kalırsa: uzaktaki yürüyenin hareketini 2–3 karede bir hesaplamak, 835 ayrı `Update` yerine tek yönetici döngüsü. İkisi de Unity'nin çok çekirdekte yaptığı işi tek çekirdeğe alabilir; ölçmeden yapılmaz.

## Yapılmayacaklar

- Canlı, eşya veya çim azaltmak; çizim mesafesini kısaltmak.
- Kalabalığı hazır kaydedilmiş dokuyla (VAT) çizmek: emeği ve görüntü riski kazancından büyük.
- Bölgeleri uçarken yükleyip boşaltmak: bellek yetiyor, yeni takılma getirir.

## Kaynaklar

- Gölgelendirici ısıtma: [Unity forumu](https://discussions.unity.com/t/prevent-shader-compilation-stutters-with-pso-tracing-in-unity-6/951031), [Unity 6.3 belgesi](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/experimental/rendering/graphicsstatecollection)
- Mono ve IL2CPP: [Unity belgesi](https://docs.unity3d.com/Manual/scripting-backends-intro.html)
