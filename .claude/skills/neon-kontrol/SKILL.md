---
name: neon-kontrol
description: Storky'de bir Play denemesi, model veya sahne görüntüsü, animasyon, video ya da ses Gemini Neon'a kontrol ettirilecekken; büyük bir plan veya sonuç için ikinci görüş istenirken; ya da çok sayıda belge veya kod taranacakken kullan.
---

# Neon'a iş verme

`agy`'yi yalnızca ana ajan, değiştirmeden ve arka planda çalıştırır. Kurallar, model seçimi ve kota CLAUDE.md "Antigravity"dedir.

## 1. Komut

```bash
cd <dosyaların klasörü>
timeout 280 agy -p "<istek>" --model gemini-4-neon-medium --mode plan --print-timeout 4m
```

- İsteğe her zaman "Yalnızca dosya okuma aracını kullan; metin aramak için PowerShell `Select-String` serbest, boru (`|`) ve ek kullanma, başka komut çalıştırma, plan yazma, doğrudan cevap ver" yaz. Antigravity ayarında yalnızca `Select-String` ve `findstr` izinlidir (Safa, Oturum 47); boru, zincir ve `$` içeren komut izin almaz. `agy` izin alamadığı işi atlayıp hatasız çıkar: yanıt boş ya da yarımsa iş yapılmamıştır. İzinleri açan bayrağı kullanma.
- Uzun işi konulara bölüp en çok 4 `agy`'yi aynı anda çalıştır; tek büyük istek süreye takılır.
- Bitince `git status` ile dosya değişmediğine bak.

## 2. İstek kalıbı

Bu sırayla yaz, soru en sonda olsun:
1. Bilgi: neye bakıyor, hangi dosyalar.
2. Beklenen sonuç ve bilerek yapılanlar. Yazılmazsa testin kendi etkisini de kusur sayar.
3. Soru: "Yalnızca oyuncunun fark edeceği kusurlar, her biri saniyesi veya yeri ve kanıtıyla. Yoksa 'yok' de." Küçük testte "en çok 5 tane" ekle, büyük incelemede sayı sınırı koyma.
4. "Ayrıca sormadığım ama gözüne çarpan şeyleri ayrı başlıkta yaz."

## 3. Play denemesi ve kaydı

Oyunu `Kaynak/Oyna.sh` açar ve kapatır. Açılış ~25 sn, kapanış ~10 sn, deneme birkaç saniyedir; denemeleri tek açılışta topla:

```bash
bash Kaynak/Oyna.sh ac
bash Kaynak/Oyna.sh dene <dosya.cs> <Sinif.Metot> [süre sınırı sn]
bash Kaynak/Oyna.sh kapat
```

`ac` boş 4. yuvayı başlatır, `kapat` onu siler; 4. yuva doluysa veya oyun zaten açıksa betik durur. Kod değişince önce `kapat`, derle, sonra `ac`. Menüde `timeScale` 0'dır: `Time.time` ile bekleme, `realtimeSinceStartup` kullan.

Neon'a video gerekiyorsa:

1. `Oyna.sh ac` ile oyunu aç.
2. `Kaynak/PlayKaydi.cs`'yi geçici klasöre kopyala, senaryosunu yaz, `script eval_file` ile çalıştır. 12 sn'lik kayıt ~10 sn'de çıkar: sessiz video, sayı tablosu (`.csv`) ve yandan ile önden yakın kareler.
3. `Oyna.sh kapat`.
4. İsteğe tuşların saniyesini ve "saniyede 10 kare ile izle" yaz; varsayılan saniyede 1 karedir.

Kim neye bakar:
- **Sayılar (`.csv`) sende:** kalktı mı, kondu mu, hız, yükseklik, stamina. Neon'a sorulmaz.
- **Yakın kareler Neon'da:** gövde, bacak ve kanat duruşu. Arkadan çekilen videodan duruşu yanlış okur.
- **Video Neon'da:** akış, geçiş, kamera, efekt.

Kayıt sırasında FPS yazısının düşmesi kaydın kendisindendir, kusur değildir.

Unity CLI'yı yalnızca ana ajan kullanır; Neon'a verilmez, çünkü iki ajan aynı anda birbirinin testini bozar (Safa, Oturum 47). F2 bilgisindeki "Yatış" yalnızca Air Roll'dur.

## 4. Belge ve kod taraması

- Toplu okuma `gemini-helium-medium`, çelişki veya hata arama Neon ile. Her bulguda dosya ve satır iste.
- Kod kontrolünde incelenecek diff'i isteğin içine yaz ve "dosya açma" de.

## 5. Sonuç

Bulgu kanıt değildir. Düzeltmeden önce yalnızca o noktayı kendin doğrula. Süre: görüntü ~45 sn, ses ~1 dk, video 1–2 dk; dört iş haftalık kotanın ~%3'ü.
