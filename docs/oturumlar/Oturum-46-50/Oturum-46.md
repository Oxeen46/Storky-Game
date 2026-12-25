# Oturum 46 · Sokak ağı, kayıt yuvaları ve hata notları

Safa Oturum 45 build'ini iki bilgisayarda denedi, arkadaşından hata notları geldi. İşler önce tek planda toplandı, sonra topluca yapıldı.

## Yapılanlar

- **FPS düşüşü:** sebep stamina halkasının her karede baştan boyanmasıydı; düzeltildi (editörde 8,8 → 0,2 ms).
- **Checkpoint:** uçarken 10 sn'de bir, suyun üstünde değil; termik checkpoint değil.
- **Kayıt:** tek Play düğmesi, 4 yuva (yer, süre, tarih), silme onaylı. Eski kayıt 1. yuvaya geçer.
- **How to Play:** solda konular, sağda kısa satırlar ve tuş simgeleri.
- **Ad:** oyun Storky, şirket StorkWorks; ayarlar bu yüzden bir kez varsayılana döner.
- **Sokak ağı:** 168 yürüyen kapıdan kapıya gezer, kapıda solar. Yürüyüş hızı 1,35 katına çıktı.
- **Karakterler katı:** Storky yanlarından kayar, çarpınca yanmaz.
- **Oturanlar:** 181 kişi ve kuşun bacağı bütün hareketlerinde koltuğa ve masaya karşı ölçülüp yerleştirildi; sığmayan yok.
- **Hata notları:** soba ve StorkWorks boruları, horoz ibiği, bayrak, yıkık kule, kaydırak, kuyu, köprü, rıhtım, paket masası, fabrika eşiği, kazan; kuş satıcılar su varili yerine ters koli üstünde.
- **Fabrika:** Janice makine başından alındı, Omar'la karşılıklı sohbet ediyor.
- **Küçükler:** FPS sınırı kolla kademeli değişir, kapı çıkışları yaklaştı, L3 + R3 ekranı kapandı, ölçüm kaydı saniyede bir yazılır, çökünce Unity günlüğü `Olcumler`'e kopyalanır. Kullanılmayan modeller projeden çıktı.

## Kontrol

- 30 dakikalık hızlandırılmış sokak denemesinde takılan ve suya giren olmadı; mahalle sayıları hedefe yakın.
- Yürüyenlerin yükü karede 0,1–0,2 ms (editör). Derlemede ölçülmedi.
- Kazadaki uzun kare, kararan ekrandaki bellek temizliğidir; dokunulmadı.
- Safa editörde denedi ve beğendi.

## Kararlar

KARARLAR'a yazıldı: Safa istemeden build alınmaz, checkpoint kuralı, 4 kayıt yuvası, katı karakterler, sokak ağı, How to Play düzeni, oyun ve şirket adı. Development Build alınmaz (OPTIMIZASYON).

## Test bekleyenler

- Safa: sallanan tekneler (yerleri DURUM'da).
- Arkadaş: sokaklar ve eski hata notu yerleri.
- Sıradaki build: stamina halkası düzeltmesi, RX 560'ta FPS, çökme izi.

## Sonraki adım

Önce KARARLAR'ın gözden geçirilmesi, sonra CLAUDE.md ve AGENTS.md'nin güncellenmesi; ardından görev ve hikâye.
