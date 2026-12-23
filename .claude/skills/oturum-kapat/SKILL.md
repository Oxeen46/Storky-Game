---
name: oturum-kapat
description: Safa "oturumu kapat" dediğinde Storky oturumunu kapatmak için kullan; oturum notu, DURUM ve KARARLAR güncellemesi, commit ve push izni.
---

# Oturumu kapat

1. Oturum notunu beşerli klasörüne yaz: `docs/oturumlar/Oturum-26-30/Oturum-26.md` (sonraki klasörler `Oturum-31-35`, `Oturum-36-40`...; yoksa aç). Uygulamanın sol listesinde de sohbeti aynı aralığın bölümüne taşı ("Storky 26–30"). Şablon [Oturum-07](../../../docs/oturumlar/Oturum-06-10/Oturum-07.md): başlık "Oturum N · Konu"; bölümler Yapılanlar, Kararlar, Test bekleyenler, Sonraki adım. Kısa maddeler, sade Türkçe.
2. [DURUM](../../../docs/DURUM.md)'u güncelle: son oturum bağlantısı, aşama, sıradaki işler, alınacak kararlar, bekleyen testler, yapılacaklar. Yapılanların anlatımını DURUM'a değil oturum notuna yaz; kalıcı "nasıl yapılır" bilgisini [TEKNIK](../../../docs/TEKNIK.md)'te ilgili bölümde güncelle. Bitmiş ve geçersiz maddeleri sil; DURUM 150 satırı geçmez.
3. Bu oturumda Safa'nın açıkça onayladığı kararlar varsa [KARARLAR](../../../docs/KARARLAR.md)'a ilgili bölüme ekle; onaylanan maddeyi DURUM'daki "Alınacak kararlar"dan sil. Onaylanmamış hiçbir şeyi KARARLAR'a yazma.
4. Kural dosyaları, okuma tablosu (AGENTS.md) veya tarifler bu oturumda eskidiyse Safa'ya söyle; onayıyla güncelle.
5. `git status` ve diff'e bak; kapsam dışı değişiklik yoksa Türkçe kısa mesajla commit at.
6. Push edilmemiş commit varsa Safa'dan push izni iste; onaylarsa push et.
