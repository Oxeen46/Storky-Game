<div align="center">

# STORKY

### Küçük bir leylek. Büyük bir terfi yarışı.

![Aşama](https://img.shields.io/badge/Aşama-Görevler%20ve%20sesler%20tamam-22c55e?style=flat-square)
![Windows PC](https://img.shields.io/badge/Hedef-Windows%20PC-38bdf8?style=flat-square)
![Unity](https://img.shields.io/badge/Unity-6000.3.27f1-a78bfa?style=flat-square)

<img width="1280" alt="Storky kapak görseli" src="https://github.com/user-attachments/assets/8a022a4e-3405-4034-9600-f150240b5e19" />

</div>

"Seni leylekler getirdi" sözü doğru. Bebekler gizli bir fabrikada üretilir, leylekler de onları kapıya kadar taşır. Storky bu işe yeni girmiş, kirasını zor ödeyen alıngan bir kuryedir ve tek derdi kuryelikten kurtulup terfi almaktır.

**Storky**, Windows için stilize low poly bir 3D uçuş ve keşif oyunu. Mizahı yetişkinlere göre: vardiya, prim, fazla mesai ve şirket bürokrasisi.

> **In English:** Storky is a stylized low poly 3D flying and exploration game for Windows. You play a rookie delivery stork who will do anything for a promotion. In development.

## Oyundan görüntüler

![Storky limanın üstünde süzülüyor](docs/Gorseller/Ucus.jpg)

| Windmill Knoll | Sunny Lagoon |
| :---: | :---: |
| ![Tepedeki yel değirmeni](docs/Gorseller/WindmillKnoll.jpg) | ![Palmiyeli lagün](docs/Gorseller/SunnyLagoon.jpg) |
| **Twisty Canyon** | **Rookstone Fort** |
| ![Kanyonun içindeki kemer kaya](docs/Gorseller/TwistyCanyon.jpg) | ![Kalenin kapısı ve surları](docs/Gorseller/RookstoneFort.jpg) |

## Öne çıkanlar

- **Uçmak bir denge işi.** Burnunu indir hızlan, kaldır yüksel. Kanat çırpmak ve hızlanmak stamina harcar, termikler seni bedavaya yukarı taşır.
- **Yaklaşık 10 × 6 km açık dünya.** Kuşların yaşadığı Featherby, insanların yaşadığı Villamar, dört keşif adası ve denizde konacak onlarca kayalık.
- **Sudan başka her sabit yüzeye konabilirsin.** Çatıya, kayalığa, iskeleye... Hızlı gelirsen kapaklanırsın.
- **Baştan sona bir hikâye.** 10 ana görev, 16 yan görev ve yan görev sayına göre değişen 4 son. Aralar çizgi roman sayfalarıyla anlatılır.
- **Keşfedecek çok şey.** Her keşif adasında bir mini oyun, dünyaya dağılmış 40 kayıp emzik.
- **Girilebilen mekânlar.** Storky'nin evi ve bebek fabrikası.

## Kontroller

| Hareket | Gamepad (Xbox) | Klavye ve fare |
| --- | --- | --- |
| Yürüme, havada yön | Sol çubuk | W A S D |
| Kamera | Sağ çubuk | Fare |
| Zıplama, kalkış, kanat çırpma | A | Space |
| Yerde koşma | RT | Sol Shift |
| Havada hızlanma | RT | Sol tık |
| Fren ve konma | LT | Sağ tık |
| Yana yatma (Air Roll) | LB / RB | Q / E |
| Etkileşim | X | F |
| Harita | Select | F3 |
| Menü | Start | Esc |

Gamepad önerilir. PlayStation ve Nintendo kolları da tanınır; tuşlar ayarlardan değiştirilebilir.

## Nerede kaldık

- [x] Uçuş, yerde hareket ve kamera
- [x] Ana adalar ve keşif adaları
- [x] Ana menü, ayarlar, harita, iki iç mekân
- [x] Yaşayan dünya: kuşlar, insanlar, karakterler
- [x] Ses ve müzik
- [x] Görevler ve hikâye
- [ ] Son rötuşlar

Ayrıntılı durum: [docs/DURUM.md](docs/DURUM.md)

## Projeyi aç

1. Git, Git LFS ve Unity Hub'ı kur. Gereken sürüm: Unity 6000.3.27f1.
2. Depoyu klonla; repo kökünde `git lfs install` ve `git lfs pull` çalıştır.
3. Unity Hub'da **Add project from disk** ile `UnityProject/` klasörünü ekle.
4. `Assets/_Game/Scenes/Dunya.unity` sahnesini aç ve Play'e bas.

<details>
<summary><b>Belgeler ve repo düzeni</b></summary>

<br>

| Belge | İçerik |
| --- | --- |
| [GDD](docs/Storky_GDD.pdf) · [Gantt şeması](docs/Gantt_Semasi.pdf) | Oyunun genel tanımı ve takvim |
| [Hikâye](docs/HIKAYE.md) · [Karakterler](docs/KARAKTERLER.md) | Hikâye, görevler, karakter listesi (hikâyenin tamamını açık eder) |
| [Durum](docs/DURUM.md) · [Kararlar](docs/KARARLAR.md) · [Oturum notları](docs/oturumlar/) | Şu anki durum, onaylı kararlar, geçmiş |
| [Model standardı](docs/MODEL_STANDARDI.md) · [Yerleştirme](docs/YERLESTIRME.md) · [Teknik notlar](docs/TEKNIK.md) | Modellerin, dünyanın ve sistemlerin nasıl yapıldığı |

| Klasör | İçerik |
| --- | --- |
| `UnityProject/` | Oyunun kendisi |
| `Kaynak/` | Dünyayı ve modelleri üreten betikler ile veriler |
| `docs/` | Belgeler |
| `_Legacy/` | Projenin ilk hâli; yalnızca geçmişi görmek için |

</details>

<details>
<summary><b>Yapay zekâ ajanlarıyla çalışma</b></summary>

<br>

Bu repoya giren her ajan önce [AGENTS.md](AGENTS.md)'yi okur: ortak kurallar ve işe göre okunacak belgeler oradadır. Ana ajanın ek kuralları [CLAUDE.md](CLAUDE.md)'dedir.

| Yer | İçerik |
| --- | --- |
| `.claude/agents/` | Alt ajanlar: `usta` (Unity ve Blender), `kodcu` (C#), `kasif` (araştırma) |
| `.claude/skills/` | İş akışları: `model-hatti`, `gorsel-istek`, `oturum-kapat` |

</details>
