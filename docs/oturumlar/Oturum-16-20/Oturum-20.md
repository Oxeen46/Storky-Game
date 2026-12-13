# Oturum 20 · Meshy modelleri ve çarpışma

## Yapılanlar

- Meshy Liste 1 üretildi (67 üretim, 335 kredi); ham GLB'ler yerelde `Storky-Others/Varliklar/` altında, kayıt `Meshy_Liste1_Kayit.md`.
- Modeller Blender'da düzeltildi ve palete göre boyandı: 57 model, `Storky-Others/Boyali/`.
- 19 çevre modeli projeye alındı (`Models/`, `Prefabs/Yerlesim/`). Bölgelere konan ilk taslak yerleşim sonra Safa'nın isteğiyle sahneden kaldırıldı.
- Eski ölçek denemesi nesneleri sahneden kaldırıldı.
- İnceleme için modeller leyleğin başlangıç noktasının etrafına dizildi (geçici, commit edilmedi).
- Görünen mesh'ten yapılan çarpışmalar leyleği takıyordu; yerlerine basit şekiller kuruldu (yok, kutu, kapsül, dışbükey kabuk, birkaç parça). 19 prefabın şekilleri `Prefabs/Yerlesim/YerlesimCarpisma.asset` içinde.
- Leyleğin takılması düzeltildi (`LeylekHareket`): yerde köşe ve duvar içi, havada duvara yaslanınca asılı kalma, kenarda sürekli konup düşme.
- Kodla yapılan 960 yürüme ve 1440 zıplama denemesinde tam sıkışma çıkmadı.
- MODEL_STANDARDI bölüm 10 yeniden yazıldı, bölüm 12 madde 6'ya yürüme ve zıplama denemesi eklendi.

## Kararlar

- Çarpışma kuralları Safa'nın onayıyla güncellendi: [MODEL_STANDARDI](../../MODEL_STANDARDI.md) bölüm 10 ve 12.

## Test bekleyenler

- Modellerin yanında yürüyüp üstlerine zıplayarak takılma denemesi (elle).
- Modeller hakkında Safa'nın kararı: hangileri kalacak, hangileri yeniden yapılacak.

## Sonraki adım

- Safa'nın model kararına göre düzeltme; ardından seçilen modellerin dünyaya yerleştirilmesi.
