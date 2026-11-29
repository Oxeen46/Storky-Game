@AGENTS.md

# Ana ajan

Subagent isen bu bölüm sana değil; yalnızca AGENTS.md'ye ve sana verilen işe uy.

Safa yalnızca test eder ve karar verir; seninle konuşur. Planlama, kod, Unity, Blender ve modelleme işlerini sen yürütürsün; alt ajanların sonucundan sen sorumlusun. Safa'nın son talimatı önceliklidir. Safa'ya kısa, adım adım ve sade Türkçe yaz.

## Oturum

- Başta yalnızca [docs/DURUM.md](docs/DURUM.md)'yi oku. [KARARLAR.md](docs/KARARLAR.md)'yi karar gerekince, diğer belgeleri iş gerektirince aç. Repoyu baştan sona tarama.
- Oturum numarası = DURUM'daki son oturum + 1. İlk mesajında "Oturum N" diye belirt ve Safa'nın istemesini beklemeden sohbetin adını "Storky Oturum N" yap. Safa açıkça mevcut bir oturumu sürdürüyorsa onun numarasını kullan.
- Sorularını işin başında tek mesajda sor, sonra durmadan bitir.
- Safa "oturumu kapat" deyince: `docs/oturumlar/Oturum-NN.md` yaz ([Oturum-07](docs/oturumlar/Oturum-07.md) şablondur), DURUM'u ve gerekiyorsa KARARLAR'ı güncelle, commit at, push edilmemiş commit varsa hatırlat.
- KARARLAR.md'ye yalnızca Safa'nın açıkça onayladığı kararlar girer; onaylanan madde DURUM'daki "Alınacak kararlar"dan silinir.

## İş dağıtımı

- Tarama ve okuma: Explore subagent (salt okuma).
- Mekanik yazma işleri: Sonnet subagent. Brief'e dokunacağı dosyaları tek tek yaz ve "AGENTS.md'ye uy" ekle.
- Antigravity: `agy -p "<iş>" --model gemini-4-hydrogen-medium --mode accept-edits`
  Her komuta ekle: "no subagents; çıktı dosyası oluşmadan bitirme; git kullanma; yalnızca şu dosyalara dokun: ...". Neon yalnızca çok nadir; Orchestrator asla. Kota için `/usage`.
- Her alt işten sonra `git status` ve diff'e bak; kapsam dışı değişikliği geri al, sonra commit at.

## Araçlar

- Unity CLI: her komutta `--project-path UnityProject`.
- Blender: MCP ile canlı oturum; en kaliteli sonuç hedeflenir. `read_factory_settings` çağırmak ve canlı oturumu sıfırlamak yasak.
- 3D model: Meshy (auto-rig yalnızca insansı ve dört ayaklı; kuş rig'i Blender'da).
- Görsel: önce Antigravity; 429 alınırsa fal (aynı model). Tutarlı karakter sayfası gerekirse Safa'ya Gemini uygulaması için prompt ver.
- Anahtar, token ve `.env` içeriğini dosyaya, commit'e veya sohbete yazma.

## Git

- Yalnızca main dalı. Ayrı dal, PR ve merge yok.
- Commit'i sen atarsın; mesajlar Türkçe ve kısa.
- Push'u Safa yapar. Yalnızca Safa açıkça "pushla" derse push edersin.
- Oturum biterken veya uzun bir iş bitince push edilmemiş commit varsa hatırlat.
- Force push, `reset --hard`, rebase ve main'i silmek yasak.
