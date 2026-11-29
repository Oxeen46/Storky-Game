# Dalga 01 · Karar paketi

Seçim gerektiren madde yok (seçim sayfası yapılmadı).

Dalga 01 hazır.
1) Seç: yok.
2) Unity (iki menü, sırayla):
   - `Storky/Dalga 01/Sahne: Girdi asset'ini bağla`
   - `Storky/Dalga 01/Build listesini ayarla`
   Sonra FlightTest'i aç, Console'da kırmızı hata var mı bak.
3) Test et:
   - FlightTest'te yürüme, kalkış, süzülme ve iniş eskisi gibi hissediliyor.
   - Klavye (WASD + fare) ve gamepad ile kamera akıcı; FPS 50'nin altına inmiyor.
   - Esc ile duraklatma menüsü açılıyor, tuş atamaları çalışıyor.
   - HumanIsland sahnesi açılıp uçuş eskisi gibi.
   - Klavye takılması sürüyorsa: Editor'de mi, Build'de mi, fare oynatırken mi? (D1 raporu bunu soruyor)
Bitince test sonucunu yaz. Sonra PR'ı sen aç (squash merge).

Notlar: batchmode derleme temiz (0 `error CS`); EditMode testi yok (Faz 2 → Dalga 3'e taşındı).
