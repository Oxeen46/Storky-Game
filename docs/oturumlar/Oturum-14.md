# Oturum 14 · Uçuş çekirdeği

## Yapılanlar

- Uçuş çekirdeği yazıldı (`Assets/_Game/Scripts/Leylek/`, 6 dosya): giriş (gamepad ve klavye/fare), stamina, hareket (yerde yürüme/koşma/zıplama, kalkış, uçuş, konma, kapaklanma, checkpoint), oyun kamerası, yer tutucu leylek (1,1 m, kutulardan, kanat ve bacaklar kodla oynar), geçici gösterge (stamina barı, F2 bilgi yazısı, kararma).
- Uçuş modeli enerjiye dayalı: burun aşağı hız kazandırır, yukarı hız harcar; enerji kaybı alçalma eğrisi, sürüklenme ve dönüşten gelir.
- `Dunya` sahnesine Leylek eklendi (Featherby, düz çayır); Kamera oyun kamerasına bağlandı. F1 serbest kamera, F2 bilgi, Esc imleç.
- Nehirler artık Water katmanında çarpışıyor (`ModelIceAktarici` sürüm 4); leylek nehri su sayıyor.
- Safa'nın gamepad testleriyle 5 tur ayar yapıldı: yürüme ve koşma hızı, zıplama, R2, stamina, alçalma, burun düzelmesi, Air Roll, fren, kanat vuruşu, dönüşte hız kaybı, kamera mesafesi, kanat ucu izleri.
- Bulunan hatalar düzeltildi: ayak zemine girince konma algılanmıyordu; dalış hızı hiç sönmediği için R2 "çalışmıyor" görünüyordu; stamina 0'dayken dolum R2'yi aç-kapa yapıyordu ve 1 staminayla kanat çırpılabiliyordu; yana itilen çubuktaki küçük aşağı-yukarı burnu kaldırıp hızı eritiyordu.
- Bilgi yazısına kare süresi ölçümü eklendi (klavyedeki takılmayı aramak için).

## Kararlar

- Uçuş ilkeleri KARARLAR'a işlendi (sayılar değil; güncel ayar DURUM'da): burun bırakınca düzelir, en yüksek hız ~30 m/s, R2 her hızda çalışır ama 18 m/s üstünde pahalı, R2 basılıyken stamina dolmaz, kanat vuruşu hıza göre yükseklik ve hız verir, düz süzülmede hız çok yavaş azalır, dönüş hız kaybettirir ama yatıkken az, Air Roll tek başına döndürmez, düze mıknatısla oturur, fren alçalmayı artırır ve A ile R2'yi kilitler.
- Yerde kamera standart kalır: "ileri" kameranın baktığı yöndür.
- Termik, uçuş oturduktan sonra yapılacak.

## Test bekleyenler

- Uçuş henüz yeterince eğlenceli değil; mekanik ve fizik ayarına devam edilecek.
- Air Roll mıknatısı elle denenmedi (komut gecikmesi yüzünden ajan deneyemedi).
- Klavyedeki takılma: Safa build alıp deneyecek.

## Sonraki adım

- Uçuş mekaniği ve fiziğini eğlenceli olana kadar ayarlamaya devam.
