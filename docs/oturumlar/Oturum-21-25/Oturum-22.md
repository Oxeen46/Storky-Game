# Oturum 22 · Dünya planı ve yerleşim

## Yapılanlar

- Dünya planına 40 kayalık eklendi: haritaya homojen ama simetrik olmayan biçimde dağılır, kenar ve köşelerde yok; üç boy (6 büyük, 11 orta, 23 küçük). Dünya genişliği eski hâline döndü.
- Termikler üç sınıfa ayrıldı ve her ada ile büyük kayalık için en mantıklı yere konup plana çizildi (toplam 12).
- Her ada ve ana adaların her bölgesi için ayrıntılı yerleşim planı tasarlandı: sokaklar, evler (yola bakar), meydanlar, parklar, orman, tarla, nehir ve köprüler, simge yapılar, karakter evleri, görev, mini oyun, kartpostal ve teslimat noktaları, parkurlar.
  - Tasarım verisi: `Kaynak/Dunya/Yerlesim.json` (elle yazılır).
  - Üretici: `Kaynak/Dunya/YerlesimUret.mjs` (evleri sokak cephelerine dizer, ağaçları serper).
  - Unity için çıktı: `Kaynak/Dunya/Yerlesim_Uretilen.json` (her evin konumu, yönü, tipi).
  - Çizim: `Kaynak/Dunya/PlanCiz.mjs`.
- Plan sayfası artık repoda da: [docs/DunyaPlani](../../DunyaPlani/DunyaPlani.html) (önizleme: dünya haritası). Kopyası `Others/Storky-Others/Konseptler/DunyaPlani/` içinde.
- Sonuç: Featherby 482 kuş evi, Villamar 420 bina; 4 keşif adasının her birinin kendi düzeni var.

## Kararlar

- Kayalıklar: 40 tane, üç boy (KARARLAR Dünya).
- Yükseklik tavanı ve termiklerin 120 m sınırı kaldırıldı; kanat her hızda ve yükseklikte aynı yüksekliği verir.
- Termik sınıfları: ana ada 120 m / 60 m çap, keşif adası 90 / 45, büyük kayalık 60 / 30.
- Ev sayısı: Featherby ~480, Villamar ~420.
- Yerleşim planı ve ekleri onaylandı: Simoné'nin villası, Omar'ın, Janice'in ve Timmy'nin evleri, Hammock House, liman yan görevi, M9 avcı tekneleri. M8 parkuru adaya çizilmez, ayrı sahnede düşünülüyor.
- Hepsi [KARARLAR](../../KARARLAR.md)'a işlendi.

## Test bekleyenler

- Önceki oturumlardan: modeller hakkında Safa'nın kararı ve takılma denemesi.

## Sonraki adım

- Unity açılınca: termikler, yükseklik tavanının ve hıza bağlı kanat yüksekliğinin kaldırılması, kanat yüksekliğinin artırılması, 40 kayalığın arazisi, yerleşimin aktarılması (DURUM madde 0).
- Safa'nın sıradaki konuları: zeminde ve suda derinlik algısı, doğal süsler.
