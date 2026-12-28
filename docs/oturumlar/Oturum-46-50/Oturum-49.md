# Oturum 49 · Yeni görev planı oyunda

Safa ile görev planı baştan yazıldı (`Others/Storky-Others/GorevTasarimi/Storky_GorevPlani.pdf`), onaylandı ve hepsi Unity'de kuruldu.

## Yapılanlar

- **Görev sistemi:** iş emri, bildirme ve tamamlandı kartları; serbest gün (hedefsiz); iş panosu; duraklatma ekranında iş listesi, sayaçlar ve şapkalar; tuş simgeleri; izlenmiş sahnede "Hold to skip".
- **10 ana görev ve 4 son:** eski 9 görev yeniden düzenlendi, *Wrong Address* ve *Baby Boom* yeni. The Big Delivery yeniden oynanır.
- **16 yan görev, 40 kayıp emzik, 4 mini oyun, Night Delivery.** Biten her yan görev dünyada bir iz bırakır.
- **Çizgi roman:** yüzlü balonlar, yumuşak geçişler, yeni sayfalar ve düzeltmeler.
- **Modeller:** Storky'nin yeni şapkası ve ağız içi (bütün leyleklerde), 6 kişi, klinik, 30 görev eşyası, tablolar.
- **Araç:** görevleri kendi oynayan bot (`Kaynak/Gorev/GorevBotu.sh`).
- Build 5 geri bildirimlerinden kabul edilenler işlendi. Haritalar ve uçuş dengesi Safa'nın isteğiyle sonraya kaldı.

## Kontrol

- Bot bütün ana görevleri, 16 yan görevi, 4 mini oyunu, Night Delivery'yi ve 40 emziği baştan sona oynadı; konsolda hata yok.
- 21:9 ve 16:10 ekranda kartlar, sayfa ve pano sığıyor; "Hold to skip" ve mini oyunu yarıda bırakma çalışıyor.
- Bot ışınlanır ve yavaşlamaz: süre, zorluk ve his gerçek uçuşla denenmedi.

## Kararlar

Hepsi [KARARLAR](../../KARARLAR.md)'da "O49" ile işaretli.

## Test listesi (Safa)

Her maddede: nerede, ne yap, ne görmelisin, ne hata sayılır.

1. **Görev 1 · First Day.** Yeni oyun aç; açılışı izle, evden çık, fabrikaya uç, avluda üç kundağı götür. *Görmen gereken:* tuşlar simgeyle tek tek çıkar, yapınca sıradakine geçer; sonunda kart ve sabah. *Hata:* tuş yapılınca geçmiyorsa, kemerden geçilemiyorsa.
2. **Görev 2 · Across the Water.** Janice'ten al. *Görmen gereken:* üç işareti (mavi balon, limon ağacı, hamak) taşıyan ev; yanlış evde ışık yanar. *Hata:* doğru evi ayırt edemiyorsan.
3. **Görev 3 · The Tail.** Kuryeyi izle. *Görmen gereken:* bakacağı anda uyarı, saklanınca gösterge düşer. *Hata:* gizlendiğin hâlde yakalanıyorsan ya da çok kolaysa.
4. **Görev 4 · Timmy.** Ağır kundakla denizi geç. *Hata:* adacıklar arası kanat gücü yetmiyorsa.
5. **Görev 5 · Hurricane.** *Görmen gereken:* yağmur, şimşekte görünen kasaba. *Hata:* karanlıkta ev hiç bulunmuyorsa, dalgadan kaçış yoksa.
6. **Görev 6 · Night Shift.** Tekneden altı kapı, sonra VIP. *Hata:* süre yetmiyor ya da çok boldur.
7. **Görev 7 · Wrong Address.** Kırmızı ve mavi kundağı değiştir. *Hata:* hangi kundağın nereye gideceği anlaşılmıyorsa.
8. **Görev 8 · Baby Boom.** Paraşütlü kundakların yanından geç. *Hata:* yakaladığın sayılmıyorsa.
9. **Görev 9 · Dr. Genius.** İki tur, her turda en az 4 doğru. *Hata:* soru uçarken okunmuyorsa.
10. **Görev 10 ve son.** Işıklardan geç, dön. *Görmen gereken:* yan görev sayına uyan son, yeni şapka. Sonra birkaç yan görev yapıp görevi yeniden oyna; başka son gelmeli.
11. **Pano (Cargo Yard):** beş kâğıt ve Night Delivery. **Açık dünya ve adalar:** başında nokta olan kişiler. Her görevde: ne yapacağın karttan anlaşılıyor mu, süre uygun mu, bitince dünyada iz kalıyor mu.
12. **Mini oyunlar:** her keşif adasında Pip'in bayrağı. Üçer kez oyna; altın madalya zor ama olası mı.
13. **Emzikler:** gezerken topla, Edna'ya (Storky'nin evinin önü) uğra. Sayaç 40 üzerinden artmalı.
14. **Duraklatma ekranı:** iş seç, işareti oyunda çıksın; işi bırak; şapka değiştir.
15. **Görünüş:** Storky'nin şapkası ve ağzı, yüzlü balonlar, klinik.

## Benim denemediğim

- Gerçek uçuşla süre, zorluk ve his; uzun oyunda FPS.
- PlayStation ve Nintendo kolunda tuş simgeleri; görevi yarıda kapatıp yeniden açmak (yeni görevlerde).

## Test bekleyenler

- Safa bu oturumda hiçbir şeyi denemedi; yukarıdaki test listesinin hepsi sonraki oturuma kaldı. Yeni modeller de onayını bekliyor (DURUM).

## Sonraki adım

Safa ile arkadaşının denemesi ve notları → düzeltmeler → mini harita ve harita → uçuş dengesi → optimizasyon → build.
