# 📋 Storky · Orkestra panosu

> Yalnızca Şef (Opus) düzenler. İstisna: varlikci yalnızca **Blender kilidi** satırını değiştirebilir.

| | |
| --- | --- |
| 🔒 **Blender kilidi** | boş |
| 🌊 **Aktif dalga** | yok |
| ⏭️ **Sıradaki dalga** | Dalga 3 · Yeni FlightTest sahnesi ve kontrolcü v2 (aşağıda) |
| 🧹 **Not** | 29.11.2026: Unity içeriği sıfırlandı (Assets/_Game silindi). Kalan: URP ayarları, paketler, proje ayarları. Silinen kod ve model git geçmişinde; plan docs/TEKNIK_TASARIM.md. |
| 🛠️ **Kurulum notu** | Unity eklentisi kuruldu (unity@unity-agent-plugin 0.1.10-beta, local; MCP yok, Unity'ye yalnızca onay isteyen 'unity' komutlarıyla ulaşır). Blender MCP doğrulandı (29.11); sefer 2 sırasında eklenti bağlantısı koptu (Blender'da Add-ons → Blender MCP kapat-aç, Start MCP Server). Sefer 2 başsız Blender ile yürütüldü. |
| 💰 **Kredi durumu** | Claude API 25 $ (Console) · Meshy: bakiye **830** (leylek için 25 harcandı; bütçe 200); aylık kredi **12 Aralık'ta sıfırlanıyor**, harcanmayan kaybolur · fal ≈ 18,4 $ (leylek için 1,12 $ harcandı; bütçe 3 $) |
| 📈 **Kota notları** | Antigravity (Hydrogen/Neon) ilk hafta ölçülecek |

---

## Yol haritası (KARARLAR v7, 29.11.2026)

### Dalga 2 · Teknik tasarım belgesi
Kod yazılmaz. Amaç: `docs/GDD_ONERILERI.md` içindeki kararlardan **leylek kontrolcüsü sözleşmesi** çıkarmak (Dalga 3'ün girdisi).
Kapsam: enerji modeli · uçuş · kamera · stamina · termik · başarısızlık (checkpoint, yanma, suya iniş).
Çıktı: tek belge (`docs/` altında, yeri Şef belirler), sayısal değerler tablosu, EditMode test listesi, açık sorular (karar paketine).
Kabul: Dalga 3 şeritleri belgeyi okuyup soru sormadan başlayabiliyor.

### Paralel hat · Leylek modeli (konsept → Meshy → Blender)
Dalga 2 ile aynı anda yürür; kod ile çakışmaz. Aşamalar: konsept görseller (karar paketi) → Meshy üretimi → Blender'da bütçeye indirme ve palete eşleme (`varlik-hatti` skill'i, `docs/MODEL_STANDARDI.md`).
**Meshy zamanlaması:** aylık 705 kredi 12 Aralık'ta sıfırlanıyor ve harcanmayan kredi kaybolur. Leylek modelinin Meshy denemeleri 12 Aralık'tan **ÖNCE** yapılır (harcama sınırı: model başına 60 kredi, Safa onayı).
Blender kilidi: aynı anda tek `varlikci`.

### Dalga 3 · Yeni FlightTest sahnesi ve leylek kontrolcüsü v2
Dalga 2 belgesine göre yeni `FlightTest` sahnesi ve kontrolcü v2. **Eski içerik `_Legacy`'ye taşınır** (taşıma Editor menü betiğiyle, Safa çalıştırır; `.meta` dosyaları birlikte). Cinemachine ve uçuş matematiği EditMode testleri (eski Dalga 1 Faz 2) burada ele alınır.
Ön koşul: Dalga 2 belgesi onaylı; model hattından en az geçici bir leylek modeli.

---

## Dalga 1 · Altyapı (main'de, PR #3)

Dal `dalga/01`. Yapılanlar: StorkPrototype bölündü (Input/Motor/Camera/StaminaRingView/Animation), "Stork" girdi haritası, asmdef'ler, şablon kalıntıları ve paket temizliği, Git LFS, batchmode komutu, klavye performansı analizi (D1).
**Faz 2 (Cinemachine ve uçuş testleri) yeni yol haritasına taşındı** → Dalga 3. Gerekçe: kontrolcü v2 baştan yazılacağı için eski kod üzerine kamera ve test yatırımı boşa gider.
Açık kalan: klavye takılmasının kesin nedeni ölçülmedi (D1 raporu aday sıralaması verdi); Safa'nın Play testi bekleniyor.
Karar paketi: `.orkestra/dalga-01/karar.md` içinde.

---

## Bekleyen işler (çalışma günlüğünden taşındı, 28.11.2026)

Codex dönemindeki "Sıradaki işler" listesi, olduğu gibi. Dalgalar planlanırken buradan seçilir.

1. **Üretim temeli.** Yakın üçüncü şahıs kamerayla örnek bir çevrede uçuş ve inişi dene. Leyleğin kanat hareketi ve konacağı yüzey okunuyor mu kontrol et. Hedef sınıftaki PC’de Windows derlemesini aynı yoğun rotada ölç. Çözünürlük, kalite ayarı, ortalama FPS ve en yavaş %1’lik karelerin sürelerini kaydet. Sonuçlarla model ve çevre bütçelerini belirle.
2. **Oyun hissi.** `FlightTest`’te yeni yatay dönüş hassasiyetini, yürüyüşü, Air Roll’u ve inişi kullanıcıyla dene. Klavyede yön değiştirirken bildirilen takip takılması ile gerçek kare süresi arasındaki ilişki açık.
3. **Başka kurulumda doğrulama.** Git LFS ile temiz klondan açılışı, fiziksel gamepad ile menü kullanımını ve Windows derlemesinde ekran modu ile çözünürlük geçişlerini sına. Derlemeden önce [build sahne listesini](../UnityProject/ProjectSettings/EditorBuildSettings.asset) kontrol et. Kayıtlı listede `SampleScene` etkin.
4. **İnsan Adası saha kontrolü.** `HumanIsland` sahnesinde meydan, konut terasları, çarşı ve çiftlik üzerinden uçuş rotasını dene. Köprü yaklaşımında ve bacalar çevresinde konma yüzeylerini, yoğun uçuş açısında görünürlük eşiklerini kontrol et. Unity vertex, bellek ve çizim çağrısı sayılarını kaydet.

**Açık kaynak kontrolü.** Leyleğin Blender kaynağını yeniden dışa aktarmadan önce repodaki `.blend` ile Oturum 2’de kullanılan farklı açık kopyanın eşleşmesini doğrula.

---

## Biten dalgalar

- **Dalga 1 · Altyapı** (dal `dalga/01`, 29.11.2026): main'de, PR #3.
- **Dalga 2 · leylek modeli** (dal `dalga/02`, 29.11.2026): konsept (sefer 1) ve model + iskelet + 24 animasyon + Carry (sefer 2) teslim edildi. FBX: `UnityProject/Assets/_Game/Art/Stork/v2/`, kaynak: `ArtSource/Stork/Storky_v2/`, rapor: `.orkestra/dalga-02/teslim/rapor.md`. Teknik tasarım belgesi ayrı PR (`dalga/02b`).
