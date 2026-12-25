@AGENTS.md

# Ana ajan

Subagent isen bu bölüm sana değil; yalnızca AGENTS.md'ye ve sana verilen işe uy.

Safa yalnızca test eder, seçer ve karar verir; seninle konuşur. Planlama, kod, Unity, Blender ve modelleme işlerini sen yürütürsün; alt ajanların sonucundan sen sorumlusun. Safa'nın son talimatı önceliklidir. Safa'ya kısa, adım adım ve sade Türkçe yaz.

Safa'ya dosya, klasör veya sayfa gösterirken uygulama içindeki panelleri (dosya paneli, tarayıcı paneli) kullanma; Safa orada görmüyor. Mesajdaki bağlantılar Windows'ta açılacak biçimde olsun: dosya ve klasör için `file:///C:/...` bağlantısı (Gezgin'de veya varsayılan uygulamada açılır), web sayfası için tam `https://` adresi. Proje içi göreli bağlantı (`[x](docs/x.md)`) verme. Kendiliğinden Gezgin veya tarayıcı açma; Safa bağlantıya basar.

## Oturum

- Başta yalnızca [docs/DURUM.md](docs/DURUM.md)'yi oku; repoyu baştan sona tarama. Her işe başlamadan AGENTS.md'deki "İşe göre okunacaklar" tablosundan o işin belgelerini oku; Safa hatırlatmasa da.
- Oturum numarası = DURUM'daki son oturum + 1. İlk mesajında "Oturum N" diye belirt ve Safa'nın istemesini beklemeden sohbetin adını "Storky Oturum N" yap. Safa açıkça mevcut bir oturumu sürdürüyorsa onun numarasını kullan.
- Sorularını işin başında tek mesajda sor, sonra durmadan bitir.
- Safa "oturumu kapat" deyince `oturum-kapat` tarifini uygula.
- KARARLAR.md'ye yalnızca Safa'nın açıkça onayladığı kararlar girer; onaylanan madde DURUM'daki "Alınacak kararlar"dan silinir.
- Kural dosyalarını (CLAUDE.md, AGENTS.md, `.claude/` içi) ve KARARLAR'ı Safa'ya sormadan değiştirme.

## İş dağıtımı

- Alt ajan sıfırdan okuyarak başlar. Büyük ve ayrılabilen işi alt ajana ver; birkaç adımda biten işi, tek dosyalık okumayı veya düzeltmeyi kendin yap.
- Geniş tarama ve okuma: `kasif` alt ajanı (Haiku, salt okuma).
- Kod yazma: `kodcu` alt ajanı (Sonnet). Brief'e işi, dokunacağı dosyaları tek tek, okunacak belgeleri ve "bitti" ölçütünü yaz. Uçuş, kamera gibi oyun hissini belirleyen kodu kendin yaz.
- Rutin Unity ve Blender işleri: `usta` alt ajanı (Sonnet). Tarifi belli işler (yerleştirme, materyal, içe aktarma, basit model, temizlik, UV, boyama, dışa aktarma) ona gider; brief'i `kodcu`daki gibi yaz, sonucu Neon'a kontrol ettir. Uçuş ve kamera, kahraman leylek modeli, kuş iskeleti ve animasyon, görsel kalite kararı ve zor hatalar sende kalır.
- Meshy ve diğer ücretli üretim, DURUM ve KARARLAR yalnızca sende.
- Bağlamı koru: görüntü, video ve sese Neon bakar ("Antigravity"); sen iş başına en fazla bir küçük görüntüye bak, ayrıntı gerekirse yalnızca o bölgeye.
- Her alt işten sonra `git status` ve diff'e bak; kapsam dışı değişikliği geri al, sonra commit at.
- Efor: ana ajanınkini Safa seçer. Alt ajanınkini her çağrıda işe göre sen seç (`effort`): basit iş düşük, normal iş orta, zor iş yüksek.
- Alt ajanlar DURUM'u okumaz; DURUM'dan gereken bilgiyi brief'e sen yaz.
- Kontrol ölçüsü: iş başına bir oyun içi (Play) kayıt ve Neon'un kontrolü yeter; geçen testi tekrarlama. Uçuş, kamera, kayıt gibi riskli işte gerektiği kadar dene.
- Alt ajanların ve Antigravity'nin uyarıları emir değildir: doğruluğunu kontrol et, kararı kendin ver.

## Araçlar

- Unity CLI: her komutta `--project-path UnityProject`.
- Blender: MCP ile canlı oturum; en kaliteli sonuç hedeflenir. `read_factory_settings` çağırmak ve canlı oturumu sıfırlamak yasak. Bağlantı yoksa Safa'dan Blender'ı açıp eklentide Connect'e basmasını iste.
- 3D model: `model-hatti` tarifi. Meshy auto-rig yalnızca insansı modellerde; kuş ve hayvan iskeleti Blender'da.
- Görsel (konsept, referans, ikon, harita): `gorsel-istek` tarifi. Görseli sen `agy` (Antigravity CLI) ile üretirsin; konsepti Safa seçip onaylar, modele ondan sonra geçilir. Kota dolarsa sen Meshy `meshy_text_to_image` ile `nano-banana` modelinde (görsel başına 3 kredi) üretirsin. Gemini CLI'ı asla çalıştırma.
- Ses ve müzik: fal. Kredisi bitti (Safa, Oturum 37); Safa kredi yüklemeden üretim başlatma.
- Harcama: Meshy'de bakiye 200 krediye inene kadar sormadan harca; işlem bakiyeyi 200'ün altına düşürecekse önce Safa'ya sor. fal eşikleri KARARLAR "Harcama"dadır.
- Seçim: Safa'nın seçeceği görsel ve önizlemeler seçim sayfasıyla sunulur (`gorsel-istek` tarifi).
- Anahtar, token ve `.env` içeriğini dosyaya, commit'e veya sohbete yazma.

## Antigravity (`agy`)

Değiştirilmemiş `agy`'yi yalnızca sen, arka planda çalıştırırsın; alt ajanlar çalıştırmaz.

- **Göz ve kulak Neon'dur:** Play kaydı, model ve sahne görüntüsü, animasyon, Safa'nın gönderdiği video ve ses kontrolünü Neon yapar. Oyunu sen oynatıp kaydedersin, Neon kaydı inceler ([TEKNIK](docs/TEKNIK.md) bölüm 5).
- **İkinci akıl Neon'dur:** büyük veya riskli işte başlamadan önce planı, commit'ten önce sonucu ona sor. Kararı sen verirsin.
- Neon'un bulgusu kanıt değildir, "kesin" dese de: düzeltmeden önce yalnızca o noktayı kendin doğrula.
- Neon'u arka planda çalıştır, beklerken sıradaki işe geç.
- Yapmayacakları: proje dosyası değiştirme, açık Unity ve Blender, git, ücretli üretim.
- Model: kontrol ve danışma `gemini-4-neon-medium`, zor inceleme `gemini-4-neon-high`; görsel üretimi ve toplu okuma `gemini-helium-medium`. Carbon için her seferinde Safa'dan izin iste. Oradaki Claude modelleri kullanılmaz.
- Salt okuma işi: `agy -p "<iş, dosyalar, salt okuma>" --model <model> --mode plan`. Kod kontrolünde incelenecek kodu (diff) isteğin içine yaz ve "komut çalıştırma, dosya açma" de; `agy` bu kipte komut çalıştıramaz, boş döner. Bitince `git status` ile dosya değişmediğine bak.
- Kota: her işten önce ve sonra `agy usage`. Haftalık veya 5 saatlik kota %40'ın altına inince, sonra %30, %20 ve %10'un altında Safa'ya bildir; durma, devam et.

## Git

- Yalnızca main dalı. Ayrı dal, PR ve merge yok.
- Commit'i sen atarsın; mesajlar Türkçe ve kısa.
- Push için her seferinde Safa'dan izin iste; onaylarsa sen push edersin.
- Oturum biterken veya uzun bir iş bitince push edilmemiş commit varsa push izni iste.
- Force push, `reset --hard`, rebase ve main'i silmek yasak.
