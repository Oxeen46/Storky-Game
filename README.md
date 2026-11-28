<div align="center">

# STORKY

### Küçük bir leylek. Büyük bir terfi yarışı.

![Kuş Adası prototipi](https://img.shields.io/badge/Aşama-Kuş%20Adası%20prototipi-f59e0b?style=flat-square)
![Windows PC](https://img.shields.io/badge/Hedef-Windows%20PC-38bdf8?style=flat-square)
![Unity](https://img.shields.io/badge/Unity-6000.3.27f1-a78bfa?style=flat-square)
![Git LFS](https://img.shields.io/badge/Sanat%20varlıkları-Git%20LFS-34d399?style=flat-square)

[🎮 Kurulum](#kurulum) · [🕹️ Kontroller](#kontroller) · [📒 Proje durumu](docs/CALISMA_GUNLUGU.md#guncel-durum) · [🌊 İş sırası](.orkestra/PANO.md) · [🤖 Geliştirme düzeni](#gelistirme) · [📄 GDD](docs/Storky_GDD.pdf)

</div>

Storky, bebek üretim ve kargolama şirketinde işe başlayan bir leyleğin terfi yarışını anlatan stilize bir 3D uçuş ve keşif oyunu. Kuş Adası ve İnsan Adası dış mekân greybox’ları, leyleğin hareket prototipiyle ayrı Unity sahnelerinde oynanabilir. Keşif adaları, hikâye ve görevler tasarım aşamasında. Uygulanan özellikler, kararlar ve sıradaki işler [çalışma günlüğünde](docs/CALISMA_GUNLUGU.md#guncel-durum).

<img width="1280" height="640" alt="Storky_GitHub_Kapak" src="https://github.com/user-attachments/assets/8a022a4e-3405-4034-9600-f150240b5e19" />

<a id="kurulum"></a>

## 🎮 Projeyi aç ve dene

1. Git, Git LFS ve Unity Hub’ı kur. Projenin istediği Unity Editor sürümünü [ProjectVersion.txt](UnityProject/ProjectSettings/ProjectVersion.txt) dosyasından doğrula.
2. Depoyu klonla. Repo kökünde `git lfs install` ve `git lfs pull` çalıştırarak Blender ve FBX dosyalarını indir.
3. Unity Hub’da **Add project from disk** ile `UnityProject/` klasörünü seç ve içe aktarmanın bitmesini bekle.
4. Kuş Adası için [FlightTest.unity](UnityProject/Assets/_Game/Scenes/FlightTest.unity), İnsan Adası için [HumanIsland.unity](UnityProject/Assets/_Game/Scenes/HumanIsland.unity) sahnesini aç ve **Play**’e bas. Leylek Kuş Adası’nda fabrika avlusunda, İnsan Adası’nda merkez meydanında başlar.

> [!NOTE]
> Prototipi Editor’da Play ile dene. Kayıtlı build listesinde şu anda Unity şablon sahnesi `SampleScene` etkin. Prototip build’i almak için sahne listesini gözden geçir.

<a id="kontroller"></a>

## 🕹️ Kontroller

| Eylem | Klavye / fare | Xbox / PlayStation |
| --- | --- | --- |
| Yerde yürüme | WASD | Sol çubuk |
| Havada burun aşağı / yukarı | W / S | Sol çubuk ileri / geri |
| Havada sola / sağa dönme | A / D | Sol çubuk sola / sağa |
| Air Roll | Q / E | LB/RB veya L1/R1 |
| Kalkış / kanat çırpma | Her Space basışı | Her A / Çarpı basışı |
| Dalış | Sol Shift basılı | B / Daire basılı |
| Kamera | Fareyi hareket ettir | Sağ çubuk |
| Duraklatma / devam | Esc | Start / Options |

Kanat çırpılmadığında otomatik süzülme devreye girer. Konmak staminayı hızlı, süzülmek yavaş yeniler. Dalışta biriken destek, burnu kaldırırken stamina harcamadan kısa süreli hız ve yükseliş sağlar. Denize düşünce leylek fabrika avlusuna döner.

Duraklatma menüsünden ses, grafik, kontroller ve kamera tercihlerini düzenleyebilirsin. Klavye ve kol atamaları ayrı kaydedilir. Sağa sola uçuş dönüşünün hassasiyeti varsayılan olarak 2×. Ayrıntılar ve bekleyen testler [Oturum 5 kaydında](docs/arsiv/OTURUMLAR.md#oturum-5).

## 📂 Kaynaklar

| Aradığın şey | Dosya veya klasör |
| --- | --- |
| Güncel durum, kararlar ve teknik harita | [Çalışma günlüğü](docs/CALISMA_GUNLUGU.md) |
| İş sırası ve aktif dalga | [Orkestra panosu](.orkestra/PANO.md) |
| Geçmiş kayıtlar | [Dalga arşivi](docs/arsiv/DALGALAR.md) · [Oturum arşivi 1–6](docs/arsiv/OTURUMLAR.md) |
| Model ve optimizasyon kuralları | [Model standardı](docs/MODEL_STANDARDI.md) |
| Hedeflenen oyun tasarımı | [Storky GDD](docs/Storky_GDD.pdf) |
| Unity oyunu ve içe aktarılan varlıklar | [UnityProject](UnityProject/) · [`_Game`](UnityProject/Assets/_Game/) |
| Düzenlenebilir Blender kaynakları | [Leylek](ArtSource/Stork/Stork_Hero_Lite.blend) · [Kuş Adası](ArtSource/Environment/BirdIsland/Storky_BirdIsland.blend) |
| Yapay zekâ ajanlarının kuralları | [AGENTS.md](AGENTS.md) · [CLAUDE.md](CLAUDE.md) · [GEMINI.md](GEMINI.md) |
| Lisans ve dış kaynaklar | [LICENSE](LICENSE) · [CREDITS](CREDITS.md) |

<a id="gelistirme"></a>

## 🤖 Geliştirme düzeni

Storky, bir yapay zekâ orkestrasıyla geliştiriliyor. Claude Opus planlar ve denetler; Claude Sonnet ve Gemini ajanları paralel şeritlerde çalışır. Unity Editor, tasarım seçimleri, testler ve yayınlama ekipte kalır.

- **Dalga:** Her hedef bir dalgadır: bir dal (`dalga/NN`), paralel şeritler, tek bir PR. `main` korumalıdır ve PR’lar squash merge ile birleşir.
- **Ekip yüklemeleri:** Model, görsel ve ses dosyaları [Storky-TeamUploads](https://github.com/Oxeen46/Storky-TeamUploads) reposuna yüklenir. Ana projeye lisans ve bütçe kontrolünden sonra alınır.
- **Hata ve öneri:** [Issues](https://github.com/Oxeen46/Storky-Game/issues) bölümünden bildirilebilir.
- **Kurallar:** [AGENTS.md](AGENTS.md) · Kararlar: [.orkestra/KARARLAR.md](.orkestra/KARARLAR.md)

Telif hakkı saklıdır, ayrıntı [LICENSE](LICENSE) dosyasında.
