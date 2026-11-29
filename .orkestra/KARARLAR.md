# Storky Multi-AI Orkestrası · Kararlar (v7.3 · 29.11.2026)

Öncelik: 1) kalite 2) limit 3) kolaylık. Sabit araçlar: Claude Pro + Google AI Pro. Diğerleri geçici.
Durum: ONAYLANDI.

## A. Kadro ve araçlar
1. Şef: Claude Opus 5.5 (Claude Code). Plan, sözleşme, birleştirme, son denetim. Kod yazmaz.
2. Claude işçileri: Sonnet 5.5 alt ajanlar, en fazla 2 paralel. Kritik kod (uçuş, kamera), shader, Blender MCP işleri.
3. Haiku: keşif, log ve Editor.log okuma.
4. Gemini işçileri: Antigravity CLI (agy), headless. Gemini CLI emekli oldu, kullanılmıyor.
   - Gemini 4 Hydrogen: VARSAYILAN. Modüller, metin, araştırma, görsel üretimi (agy generate_image).
   - Gemini 4 Neon: kotası çabuk bitiyor; yalnızca dalga başına 1 çapraz inceleme ve Hydrogen'in başaramadığı iş.
   - Orchestrator (Neon): yalnızca istisna.
   - Aynı anda 2–3 şerit; her şerit tek agy çağrısında toplu iş yapar (her çağrı yeni oturum = kota).
   - **v7.3:** Gemini şeritlerini Şef kendisi başlatır: `agy -p "<istem>" --model gemini-4-hydrogen-medium --mode accept-edits` (gerekirse arka planda, bitene kadar bekleyerek). Her istemin sonuna şu eklenir: "Alt ajan veya arka plan görevi başlatma; işi kendin yap; bütün çıktı dosyaları belirtilen yolda var olmadan bitirme." Gemini başarısız olursa görseller fal ile üretilir. (`dalga-baslat.ps1` artık zorunlu değil.)
5. Antigravity içindeki Claude/GPT modelleri: bonus, sistemin parçası değil (kota güvenilmez, bazıları 30 Kasım'da kalkıyor). Argon da 30 Kasım'da kalkıyor.
6. Gemini uygulaması: sisteme bağlanmaz. Görseller Antigravity CLI içinden (Pro kotası) üretilir. Uygulama yalnızca Safa'nın kişisel kullanımı.
7. Meshy: ana 3D motor. Krediler ay sonunda sıfırlanıyor, önce bu harcanır. API/MCP bakiye ortaklığı kurulumda test edilecek.
8. fal: ikinci 3D motor, ses efekti (ElevenLabs SFX), müzik.
9. Blender MCP: yalnızca Claude Sonnet varlık şeridi kullanır; aynı anda tek Blender (Blender kilidi). Bütçeye indirme, palet UV, FBX, kuş animasyonları.
10. Krediler bitince: Quaternius, Kenney, Poly Pizza (CC0 3D), Freesound CC0, Mixamo, Claude+Blender prosedürel modelleme.
11. Sistemde yok: DeepSeek, Gemini GitHub Action, Codex.
11b. Unity bağlantısı (v7): Unity'nin resmi Claude Code eklentisi (unity@unity-agent-plugin, kapsam: local), Unity CLI ve Unity MCP. Yalnızca Şef kullanır ve yalnızca Safa açıkça istediğinde, o iş için. Her kullanım onay ister (settings.json "ask"). Alt ajanlar ve Gemini şeritleri Unity'ye bağlanmaz.

## B. İşleyiş: dalga modeli
12. Hedef verilir → Opus planlar ve sözleşmeyi yazar → Safa onaylar → şeritler aynı anda çalışır → Opus birleştirir, Neon inceler → karar paketi → Safa test eder → merge.
13. Şerit = kendi görevi, kendi dosyaları ve kendi çalışma kopyası olan tek bir paralel işçi. Ajanlar birbiriyle konuşmaz. Senkron: sözleşme + dosya sahipliği + her şeride ayrı git worktree + rapor dosyası. Panoyu yalnızca Opus günceller.
14. Her şey yerel diskte: .orkestra/PANO.md (yalnız Opus), .orkestra/dalga-NN/ (sözleşme, şerit görev dosyaları, raporlar), her şeride ayrı git worktree klasörü. GitHub canlı koordinasyon için kullanılmaz.
14b. Claude şeritleri Claude Code alt ajanı olarak, Gemini şeritleri (v7.3) Şef'in kendi çalıştırdığı `agy -p ... --mode accept-edits` ile başlar. Meshy/fal/Blender MCP Claude'dan çağrılır. Kopyala-yapıştır yok.
14c. **Sorular yalnızca başta (v7.3):** Şef bir işe başlamadan önce bütün sorularını tek mesajda sorar. Safa "başla" dedikten sonra iş bitene kadar soru sorulmaz ve onay istenmez. Belirsiz noktada Şef standartlara (MODEL_STANDARDI, GDD_ONERILERI, varlik-hatti) göre karar verir ve kararı teslim raporuna yazar.
14d. **Varlık işi iki seferde (v7.3):** (1) konsept ve karar sayfası, Safa seçer; (2) model, renk, iskelet, animasyon, teslim, push, PR ve merge.
15. Arayüz: API kredisi dönemi terminalde (Claude Code CLI), sonra Claude masaüstü uygulaması → Code sekmesi.

## C. Safa'nın rolü
16. Unity tamamen Safa'da. İstisnalar: (a) Unity kapalıyken, Safa'ya sorarak, batchmode'da derleme ve EditMode testleri; (b) Safa açıkça istediğinde Unity bağlantısı (madde 11b). Ajanlar kod, shader, FBX ve tek tıklık Editor menü komutları hazırlar; Console hatalarını Editor.log'dan okur.
17. Plan onayı, seçim (yerel seçim sayfası), Play testi, merge. Günde ~45–60 dk + Unity.

## D. Kredi ve limit
18. Harcama sırası: Meshy → Claude API 25 $ (Epic MegaJam promosyonu) → fal → abonelikler.
   - **v7.3 bütçe:** oyuncu leyleği için toplam 200 Meshy kredisi ve 3 $ fal; bütçe içinde sorulmaz. Bütçe dolarsa iş durmaz: ek kredi gerektirmeyen her şey eldeki en iyi sonuçla tamamlanır, ek harcama isteği teslim raporunun en üstüne yazılır ve Safa sonra onaylar. Harcanan her kredi rapora ve PANO'ya yazılır.
19. Claude API kullanımı: terminalde `claude` → /login → Claude Console hesabı. Bitince: /logout → /login → yalnızca Claude Pro. ANTHROPIC_API_KEY ortam değişkeni tanımlı olmamalı. Auto-reload kapalı kalır.
20. Paralellik: Claude en fazla 2, Gemini 2–3 şerit. Hydrogen varsayılan, Neon yalnızca kritik inceleme. İlk hafta Antigravity kotası ölçülür.

## E. Proje kuralları
21. GDD salt okunur. Öneriler docs/GDD_ONERILERI.md'ye; kararı Safa verir.
22. Repo herkese açık kalır. LICENSE: "Tüm hakları saklıdır". CREDITS.md: dış varlık kaynakları/lisansları. Anahtarlar ve .env asla repoya girmez.
23. Lisans kabul: CC0, kamu malı, CC BY 4.0 (isim verilerek), MIT/BSD/Apache-2.0 (kod), ücretli planla üretilen ticari kullanımlı içerik, Unity Asset Store.
    Lisans red: CC BY-NC, CC BY-ND, CC BY-SA, GPL kod, "kişisel kullanım", lisansı belirsiz. Yayından önce mağazanın AI beyan kuralı kontrol edilir.
24. AGENTS.md tek kural kaynağı (Codex döneminden korunur). CLAUDE.md ve GEMINI.md ona yönlendirir.

25. GitHub düzeni: fork yok. Tek repo. main korumalı (ruleset main-koruma). Her dalga bir dal (dalga/NN) ve bir PR; PR'lar squash merge, birleşen dal otomatik silinir. PR şablonu .github/pull_request_template.md. Şerit dalları yereldir. Claude yerel commit atar. **v7.2:** Şef her dalganın sonunda testler geçince push eder, PR açar, squash merge eder ve dalı siler; Safa'ya ayrıca "pushlayayım mı" diye sormaz. **v7.3:** Push, PR ve merge sormadan yapılır; bu komutlar artık settings.json'da "allow" listesindedir (force push ve main'e doğrudan push "deny"). Merge'den sonra Şef, main'e neyin girdiğini PR bağlantısıyla kısaca bildirir; Safa GitHub'dan kontrol eder. Safa beğenmezse ilgili squash commit `git revert` ile yeni bir PR üzerinden geri alınır (ya da GitHub'daki Revert düğmesi). Değişmeyenler: force push yasak, main'e doğrudan push yasak, alt ajanlar ve Gemini şeritleri asla push atmaz, ajanlar kendi izin ayarlarını değiştirmez.
26. Ekip (3 collaborator): UYGULANDI. Ana repoda yazma yetkisi kaldırıldı (repo açık, çekebilirler). Yüklemeler için ayrı repo: Storky-TeamUploads (orada yazma yetkileri var). Sebep: klasör bazlı yetki GitHub'da yalnızca ücretli planlı private repolarda var.

## F. Repo değişiklikleri (ilk dalga: altyapı)
1. Dal + PR akışı, main korumalı (şu an 26 commit'in hepsi doğrudan main'de).
2. Git LFS: png, tga, psd, exr, wav, ogg, mp3, glb ekle (şu an yalnızca blend/fbx).
3. UnityYAMLMerge (Smart Merge) ayarı.
4. StorkPrototype.cs (478 satır) → StorkInput, StorkMotor, StorkCamera (Cinemachine), StaminaRingView, StorkAnimation.
5. Girdiler koddan InputSystem_Actions.inputactions dosyasına.
6. asmdef: Storky.Runtime / Storky.Editor / Storky.Tests.
7. Şablon kalıntıları sil: TutorialInfo, Readme.asset, SampleScene; build listesi FlightTest + HumanIsland.
8. Gereksiz paketler: Visual Scripting, Collab Proxy, Multiplayer Center.
9. Uçuş matematiği için EditMode testleri.
10. Çalışma günlüğü: oturum arşivi ayrı dosyaya; "Oturum N" → "Dalga N".
11. AGENTS.md madde 8 (sohbet adlandırma, Codex dönemi) sadeleştirilir.
12. LICENSE + CREDITS.md + .env/.gitignore.
13. TeamUploads klasörü ana repodan çıkar, Storky-TeamUploads reposuna taşınır.
14. main için branch ruleset: PR zorunlu, doğrudan push ve force push kapalı.

## G. Belge düzeni (kurulumda)
1. AGENTS.md: bütün modellerin ortak kuralı; madde 8 dalga düzenine göre yenilendi, GDD salt okunur, lisans maddesi eklendi.
2. docs/CALISMA_GUNLUGU.md: yalnızca güncel durum, karar tablosu ve dosya haritası (~11 KB, önce 27 KB).
3. docs/MODEL_STANDARDI.md: model standardı ve LOD bütçeleri (yalnızca varlık işlerinde okunur).
4. docs/arsiv/OTURUMLAR.md: Oturum 1–6, değiştirilmeden. docs/arsiv/DALGALAR.md: yeni dalga kayıtları.
5. "Sıradaki işler" .orkestra/PANO.md'ye taşındı. README: Codex dönemi "Yeni çalışma alanı" bölümü yerine "Geliştirme düzeni".
6. Gemini şeritlerini Safa başlatır (1a).

## H. Oyun tasarımı kararları (29.11.2026)
Dünya, ada, uçuş fiziği, stamina, termik, kontrol, kamera ve başarısızlık kararlarının tamamı `docs/GDD_ONERILERI.md` dosyasında. Leylek kontrolcüsü ve yeni sahneler bu dosyaya göre yapılır; GDD ile çelişen yerlerde bu dosya geçerlidir (Safa onayladı).
