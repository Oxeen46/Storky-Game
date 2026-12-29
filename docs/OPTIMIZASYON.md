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

## Yapıldı (Oturum 51)

Kare süreleri editörde, profil açıkken ölçüldü; build'de daha kısadır ama henüz ölçülmedi.

| İlk açılış | Önce | Sonra |
| --- | --- | --- |
| Duraklatma menüsü | 50 ms | 22 ms |
| Ayarlar sayfası | 40 ms | 16 ms |
| Harita | 81 ms | 16 ms |
| Çizgi roman (ilk bölüm, en uzun kare) | 30 ms | 22 ms |
| Çizgi roman (sonraki bölüm, en uzun kare) | 27 ms | 15 ms |

1. İlk kullanım takılmaları: harfler, menü sayfaları ve oyun kodu ana menünün ve yükleme yazısının arkasında hazırlanır (`AcilisIsitmasi`, TEKNIK bölüm 5).
2. Çizgi roman başlarken dünya ikinci kez çizilmez; o karenin görüntüsü kopyalanır.
3. Konuşma, puan ve soru yazıları yalnız değişince kurulur (çöp azalır; kare süresine etkisi ölçülemeyecek kadar küçük).
4. **Ölçüldü, dokunulmadı:** akşam çizim sayısı artıyor ama kare süresi artmıyor (Featherby sokak: gündüz 7,0 ms, akşam 5,9 ms; akşam sokak boş). 3 gölge kademesi üçgeni %12 azaltıyor, süreyi kısaltmıyor. Gece, fırtına, termik ve görev yazıları da ek yük getirmiyor.
5. Ölçüm turu artık akşam, gece, fırtına, görev yazıları ve termiği de ölçer.

## Yapıldı (Oturum 54, ölçülmedi)

1. Canlıların hareket vektörü kapalı (`Canli.Awake`): TAA ve hareket bulanıklığı kullanılmıyor, önceki karenin köşeleri boşuna tutuluyordu. İkisinden biri açılırsa geri açılır.
2. 216 konuşma klibi bellekte sıkışık durur (~15 MB az).
3. Uzun bir kareden sonra fizik en çok 0,1 sn'lik adım yetiştirir (önce 0,33): takılma arkasından ikinci takılma getirmesin.
4. Tarandı, dokunulmadı: dokular sıkıştırılmış, geçici kamera ve eksik betik yok, gölgelendirici ayıklama açık.

## Kalanlar

1. **Isıtma kaydını projeye almak.** Kayıt yalnızca Development Build'de toplanır; normal build'in kaydı boş çıktı (Oturum 46), yani ısıtma henüz hiç çalışmadı. Safa Development Build alınmayacağına karar verdi (Oturum 46); şimdilik bekler.
2. **IL2CPP derleme.** C# kodu genelde daha hızlı çalışır. Gerekli: Unity Hub'dan Windows IL2CPP modülü ve Visual Studio C++ araçları (kurulu değil; Safa kurar). Derleme uzar.
3. **RX 560'ta deneme.** Oyun orada takılırsa kademeler (Yüksek / Orta / Düşük) ona göre ayarlanır.
4. **Kapıdan çıkış:** bütün dünya tek karede açılır (~550 ms, Build 5); ekran o sırada siyahtır.
5. **Bellek:** çizgi roman ve harita görselleri ~228 MB.
6. Hâlâ takılma kalırsa: uzaktaki yürüyenin hareketini 2–3 karede bir hesaplamak, 835 ayrı `Update` yerine tek yönetici döngüsü. İkisi de Unity'nin çok çekirdekte yaptığı işi tek çekirdeğe alabilir; ölçmeden yapılmaz.

## Yapılmayacaklar

- Canlı, eşya veya çim azaltmak; çizim mesafesini kısaltmak.
- Kalabalığı hazır kaydedilmiş dokuyla (VAT) çizmek: emeği ve görüntü riski kazancından büyük.
- Bölgeleri uçarken yükleyip boşaltmak: bellek yetiyor, yeni takılma getirir.

## Kaynaklar

- Gölgelendirici ısıtma: [Unity forumu](https://discussions.unity.com/t/prevent-shader-compilation-stutters-with-pso-tracing-in-unity-6/951031), [Unity 6.3 belgesi](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/experimental/rendering/graphicsstatecollection)
- Mono ve IL2CPP: [Unity belgesi](https://docs.unity3d.com/Manual/scripting-backends-intro.html)
