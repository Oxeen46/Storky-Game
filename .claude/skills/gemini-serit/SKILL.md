---
name: gemini-serit
description: Gemini (Antigravity CLI) şeridi için görev dosyası yazma kuralları - hangi işin Hydrogen'e, hangisinin Neon'a gideceği, kendi başına yeterli görev metni, görsel üretimi ve kota tasarrufu. Bir dalgada Gemini şeridi planlarken kullan.
---

# Gemini şeridi

Gemini şeritlerini (v7.3) Şef kendisi başlatır:
```
agy -p "<istem>" --model gemini-4-hydrogen-medium --mode accept-edits
```
Gerekirse arka planda çalıştırılır; Şef bitene kadar bekler. **Her istemin sonuna şu cümle eklenir:** "Alt ajan veya arka plan görevi başlatma; işi kendin yap; bütün çıktı dosyaları belirtilen yolda var olmadan bitirme." Bitince çıktı dosyalarının varlığı kontrol edilir. Gemini başarısız olursa (eksik dosya, kota, hata) görseller fal ile üretilir; Safa'ya sorulmaz, durum teslim raporuna yazılır.

## Model seçimi
| İş | Model |
|---|---|
| Kapalı C# modülü (kayıt, veri, UI mantığı, araç) | Hydrogen |
| Diyalog, görev metni, UI yazıları (Türkçe, mizahi) | Hydrogen |
| Araştırma: varlık/araç/model bulma, lisans ön kontrolü | Hydrogen |
| Konsept ve referans görseller (`generate_image`) | Hydrogen |
| Riskli kapalı modül, Hydrogen'in başaramadığı iş | Neon |
| Dalga sonu çapraz inceleme (script `-Inceleme` ile) | Neon |

Neon kotası çabuk bitiyor: bir dalgada en fazla 1 Neon şeridi + 1 inceleme (Neon için `--model` değerini Şef değiştirir).

## Görev dosyası nasıl yazılır
Gemini bu sohbeti, planı ve diğer şeritleri **görmez**. Şerit dosyası kendi başına yeterli olmalı:
- Amaç (2–3 cümle) ve oyundaki yeri.
- Sözleşmedeki ilgili arayüzlerin **adı ve dosya yolu**.
- Sahip olduğu yolların tam listesi.
- Girdi dosyaları (okuyacakları).
- Kabul ölçütleri ve bitince yazılacak rapor yolu.
- Örnek: beklenen sınıf/dosya iskeleti veya çıktı biçimi.

## Görsel üretimi
- İstemin sonuna stil sabitini ekle: `stylized low poly, warm colors, flat shading, simple readable silhouette, game asset, plain background, three-quarter view`
- Çıktı yolu: `.orkestra/dalga-NN/adaylar/<varlık>/` · her varlık için 2–4 aday.
- Meshy'ye gidecek referanslarda tek nesne, düz arka plan, üç çeyrek açı.

## Araştırma görevi
- Çıktı tablo olsun: ad · bağlantı · lisans · ticari kullanım · fiyat · not.
- Lisans kabul/red listesi `varlik-hatti` skill'inde; Gemini yalnızca ön eler, son kararı Şef verir.

## Kota
- Her şerit tek çağrı. İşi küçük parçalara bölüp ayrı şeritler açma; tek şeritte topla.
- Şerit başarısız olursa önce raporu oku; tekrar çalıştırmadan önce görev metnini düzelt.
