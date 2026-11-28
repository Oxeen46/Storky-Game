---
name: karar-paketi
description: Dalga sonunda Safa için tek ekranlık karar paketi hazırlama - tarayıcıda açılan seçim sayfası (aday görseller, sesler, model önizlemeleri), Unity'de tıklanacak menüler ve kısa Play test listesi. Seçim veya test gerektiren her dalganın sonunda kullan.
---

# Karar paketi

Safa'nın günlük zamanı kısıtlı: her şey **tek dosya, tek mesaj**.

## Seçim sayfası
1. `.orkestra/sablonlar/karar.html` dosyasını `.orkestra/dalga-NN/karar.html` olarak kopyala.
2. `KARARLAR` dizisini doldur. Her seçim: kimlik (ör. `K1`), başlık, kısa açıklama, adaylar (görsel/ses yolu, açıklama, maliyet).
3. Görseller ve sesler `.orkestra/dalga-NN/adaylar/` altında; sayfa yerel yollarla açılır.
4. Safa sayfada seçer, "Seçimleri kopyala" düğmesi `K1=B, K2=A` gibi tek satır üretir; Safa bunu sohbete yazar.

## Mesaj biçimi (tek mesaj)
```
Dalga NN hazır.
1) Seç: .orkestra/dalga-NN/karar.html (3 seçim)
2) Unity: Storky/Dalga NN/Kur  →  sonra FlightTest'i aç
3) Test et:
   - ...
   - ...
Bitince seçim satırını ve test sonucunu yaz.
```

## Kurallar
- En fazla 5 seçim, en fazla 6 test maddesi.
- Her test maddesi tek cümle ve gözlemlenebilir.
- Seçim gerektirmeyen dalgada sayfa yapma; yalnızca Unity adımı + test listesi.
