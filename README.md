<div align="center">

# STORKY

### Küçük bir leylek. Büyük bir terfi yarışı.

![Aşama](https://img.shields.io/badge/Aşama-Temiz%20başlangıç-f59e0b?style=flat-square)
![Windows PC](https://img.shields.io/badge/Hedef-Windows%20PC-38bdf8?style=flat-square)
![Unity](https://img.shields.io/badge/Unity-6000.3.27f1-a78bfa?style=flat-square)
![Git LFS](https://img.shields.io/badge/Sanat%20varlıkları-Git%20LFS-34d399?style=flat-square)

</div>

Storky, bebek üretim ve kargolama şirketinde işe başlayan bir leyleğin terfi yarışını anlatan, Windows PC için stilize low poly bir 3D uçuş ve keşif oyunu. Proje temiz bir başlangıçla yeniden kuruluyor; güncel aşama ve sıradaki işler [durum sayfasında](docs/DURUM.md).

<img width="1280" height="640" alt="Storky_GitHub_Kapak" src="https://github.com/user-attachments/assets/8a022a4e-3405-4034-9600-f150240b5e19" />

## 🎮 Projeyi aç

1. Git, Git LFS ve Unity Hub'ı kur. Unity sürümünü [ProjectVersion.txt](UnityProject/ProjectSettings/ProjectVersion.txt) dosyasından doğrula.
2. Depoyu klonla; repo kökünde `git lfs install` ve `git lfs pull` çalıştır.
3. Unity Hub'da **Add project from disk** ile `UnityProject/` klasörünü ekle.

> [!NOTE]
> Henüz oynanabilir bir sahne yok.

## 📂 Belgeler

[Durum](docs/DURUM.md) · [Kararlar](docs/KARARLAR.md) · [Model standardı](docs/MODEL_STANDARDI.md) · [Hikâye](docs/HIKAYE.md) · [GDD](docs/Storky_GDD.pdf) · [Gantt şeması](docs/Gantt_Semasi.pdf)

## 🤖 Ajanlarla çalışma

Bu repoya giren her ajan önce [AGENTS.md](AGENTS.md)'yi okur: ortak kurallar ve yapılacak işe göre hangi belgelerin okunacağı orada. Ana ajanın (Claude Code) ek kuralları [CLAUDE.md](CLAUDE.md)'de.

| Yer | İçerik |
| --- | --- |
| `.claude/agents/` | Alt ajanlar: `usta` (rutin Unity ve Blender işleri), `kodcu` (C# kodu), `kasif` (salt okuma araştırma) |
| `.claude/skills/` | İş akışları: `model-hatti`, `gorsel-istek` (istek dosyası ve seçim sayfası), `oturum-kapat` |
| `.claude/settings.json` | İzinler ve yasaklar |
