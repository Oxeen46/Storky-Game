# Oturum 50 · Safa'nın notlarıyla görevler elden geçti

Safa ilk dört görevi oynadı. Notları (`Others/Storky-Others/GERİ BİLDİRİMLER`, Oturum 50) Neon'la birlikte tek plana döküldü ve hepsi işlendi.

## Yapılanlar

- **Donma ve görev akışı:** çizgi roman test tuşları kalktı. Konuşmak görevi başlatır, iş emri kartı yok. Bitince üstte yazı çıkar, oyun durmaz. Sabaha yalnızca gece biten görevlerden sonra geçilir. Kaybedince "Try Again" ya da "Give Up"; duraklatmada "Restart Mission". Night Delivery kalktı.
- **Eğitim:** oyun donar, altta tek tuş büyükçe görünür, yapınca sürer (yürü, bak, zıpla, uç, çırp, hızlan, frenle, kon). Halkalar yeniden çizildi, Air Roll zorunlu değil.
- **Görev 2–5:** doğru ve yanlış evlerin işaretleri düzeltildi, balonlar posta kutusuna bağlı ve sallanıyor, hamaktaki baba yastıkta. Takip akşam başlıyor, kuryenin feneri dar bir ışık. Timmy'nin torbası 2 kat, annesinin sesi evin içinden. Yatağa koyma, rüya ve sıçrama sayfaları yenilendi.
- **Tuşlar ve işaretler:** bütün tuşlar simge. Nokta, yaklaşınca tuşa döner. Görev verenin başında ve haritada aynı işaret.
- **Ekranlar:** saydam duraklatma, tek "Settings", yalnızca alınan yan görevler, haritada işaret listesi ve tuşlar, konuşmada yüz resimleri, yeni kol çizimi.
- **Pano:** Görev 1'den sonra Omar tanıtır; işler görevlere dağılır.
- **Mini oyunlar:** Pip konuşarak anlatır, 3'ten geri sayar. Bullseye, Roll With It, Big Kick ve Ribbon Snake yeniden kuruldu.
- **Edna** bankta oturuyor.
- **Denerken bulunup düzeltilenler:** güvercin görevinden sonra yürüyen kuşların hatası; mini oyunda kapatılan oyunun denizin ortasında açılması; eğitim ortasında eve girince yeniden donma; tuş simgesinin ekran dışında kalması.

## Kontrol

- Bot 10 ana görevi, 16 yan görevi ve 4 mini oyunu oynadı. Bot ışınlanır: süre, zorluk ve his denenmedi.
- Neon sayfalara, metinlere ve koda baktı; doğrulanan bulgular düzeltildi.

## KARARLAR'a yazılması için onay bekleyenler

1. Night Delivery kalktı.
2. İş emri kartı yok; konuşma bitince görev başlar.
3. Görev bitince üstte yazı; siyah ekran ve sabah yalnızca gece görevlerinden sonra.
4. İş panosunu Görev 1'den sonra Omar tanıtır.
5. Duraklatma ekranında yalnızca alınan yan görevler görünür.

## Test bekleyenler (Safa)

Yeni kayıtla başlanır. Bot ışınlandığı için zorluk, süre ve his hiçbirinde denenmedi.

1. **Görev 1, eğitim:** evden fabrikaya. *Görmen gereken:* oyun donar, tek tuş görünür, yapınca sürer; sayfayı yalnızca yazan tuş ilerletir. *Hata:* tuşa basınca donuk kalması.
2. **Görev 2:** mavi balon, limon ağacı, hamak olan ev. *Görmen gereken:* balonlar bağlı ve sallanıyor, babanın başı yastıkta. *Hata:* havada duran eşya.
3. **Görev 3:** kuryenin fenerinden kaç. *Görmen gereken:* "That evening" geçişi, dar ve net ışık. *Hata:* ışığın dışında ve uzaktayken gösterge dolması. Fazla kolay olmuş olabilir.
4. **Görev 4:** Timmy'yi taşı. *Görmen gereken:* iki kat torba, içeriden gelen ses, açık pencere ve yatak sayfası. *Hata:* denizi geçmeye yetmeyen kanat gücü. Ağır yükün hissi (%74 ve %72) sorulacak.
5. **Görev 5–10:** *Görmen gereken:* bitince üstte yazı; sabah yalnızca gece görevlerinden sonra. *Hata:* hedefsiz kalmak, donma.
6. **Pano ve yan görevler:** iş al, birini bırak. *Görmen gereken:* işler Görev 1–4'ten sonra 1, 2, 1, 1 açılır; bırakılan yeniden alınır. *Hata:* alınmamış işin duraklatmada görünmesi.
7. **Mini oyunlar:** birkaç kez oyna, birinde uzaklaş. *Görmen gereken:* Pip anlatır, 3'ten sayar, uzaklaşınca iptal olur. *Hata:* bitince bayrağa dönmemek. Big Kick'te kaleci vuruşta yana atlıyor; Safa istemezse sabitlenir.
8. **Duraklatma, harita, konuşmalar:** kolla gez. *Hata:* yazıyla yazılmış tuş, ulaşılamayan düğme. Çok geniş ekran, menüde kolla gezinme, gerçek PlayStation ve Nintendo kolu denenmedi.

## Sonraki adım

Safa'nın denemesi ve notları → mini harita ve harita → uçuş dengesi → optimizasyon → build.
