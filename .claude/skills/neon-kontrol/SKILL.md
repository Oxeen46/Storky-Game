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

- İsteğe her zaman "KOMUT ÇALIŞTIRMA (terminal, grep, python yok); yalnızca dosya okuma aracını kullan" yaz. `agy` izin alamadığı işi atlayıp hatasız çıkar: yanıt boş ya da yarımsa iş yapılmamıştır. İzinleri açan bayrağı kullanma.
- Uzun işi konulara bölüp en çok 4 `agy`'yi aynı anda çalıştır; tek büyük istek süreye takılır.
- Bitince `git status` ile dosya değişmediğine bak.

## 2. İstek kalıbı

Bu sırayla yaz, soru en sonda olsun:
1. Bilgi: neye bakıyor, hangi dosyalar.
2. Beklenen sonuç ve bilerek yapılanlar. Yazılmazsa testin kendi etkisini de kusur sayar.
3. Soru: "Yalnızca oyuncunun fark edeceği kusurlar, en çok 5 tane, her biri saniyesi veya yeri ve kanıtıyla. Yoksa 'yok' de."

## 3. Play kaydı

1. Play'e gir, `AnaMenu.YuvaBaslat(3)` ile boş 4. yuvayı aç (doluysa başka boş yuva; Safa'nın kaydına dokunma).
2. `Kaynak/PlayKaydi.cs`'yi geçici klasöre kopyala, senaryosunu yaz, `script eval_file` ile çalıştır. 12 sn'lik video ~10 sn'de çıkar, sessizdir.
3. Play'i kapat, denemenin açtığı kaydı sil (4. yuvada `Kayit_Editor4.json`).
4. İsteğe tuşların saniyesini ve "saniyede 10 kare ile izle" yaz; varsayılan saniyede 1 karedir.

Neon arkadan çekimde gövde ve bacak duruşunu yanlış okur; poz sorulacaksa betiğin yandan çektiği png'leri ver. F2 bilgisindeki "Yatış" yalnızca Air Roll'dur. Hız, yükseklik, konum gibi sayılar videodan okutulmaz, oyundan alınır.

## 4. Belge ve kod taraması

- Toplu okuma `gemini-helium-medium`, çelişki veya hata arama Neon ile. Her bulguda dosya ve satır iste.
- Kod kontrolünde incelenecek diff'i isteğin içine yaz ve "dosya açma" de.

## 5. Sonuç

Bulgu kanıt değildir. Düzeltmeden önce yalnızca o noktayı kendin doğrula. Süre: görüntü ~45 sn, ses ~1 dk, video 1–2 dk; dört iş haftalık kotanın ~%3'ü.
