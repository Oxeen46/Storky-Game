# Storky · Teknik tasarım: oyuncu leyleği v2 (Dalga 3)

> Yazan: Opus (Şef), 29.11.2026. Kaynak: `docs/FIKIR_TASLAKLARI.md` (tasarımın tek kaynağı). Bu belge onun uygulanabilir hâlidir; çelişki görürsen FIKIR_TASLAKLARI geçerlidir ve çelişkiyi teslim raporuna yaz.
> Uygulayan ajan bu belgeyi okuyarak, GDD'nin tamamını okumadan işe başlayabilmelidir.
> Sayılar başlangıç değeridir. Hepsi `StorkTuning` içinde durur; Safa Play testinde ayarlar.

## 0. Kapsam

**Bu dalgada yapılır:** yeni model içe aktarma ve Animator, girdi, yerde hareket, uçuş fiziği, stamina, kamera, termik, başarısızlık ve checkpoint, stamina göstergesi, ayarlar menüsü, EditMode testleri, FlightTest ve HumanIsland sahnelerine yerleştirme, eski leylek kodunun silinmesi.

**Bu dalgada yapılmaz (yalnızca kanca bırakılır):** dalgalar ve deniz shader'ı (su yüksekliği sabit), kayalıklar, kargo nesneleri ve görevler, NPC konuşması, sesler (olay çağrıları var, ses dosyası yok), "Konulabilir" katmanının son hâli, harita kenarı sisi (yalnızca geri itme var), bina ölçeği.

## 1. Dosya düzeni

```
Assets/_Game/
  Art/Stork/v2/            Storky_v2.fbx, Storky_v2_Palette.png (var)
  Animation/Stork/         Storky.controller, mask'ler
  Input/                   Storky.inputactions
  Prefabs/Stork/           Storky.prefab, Thermal.prefab, StorkSystems.prefab
  Settings/                StorkTuning.asset
  UI/                      Ayarlar menüsü (UXML, USS), HUD
  Scripts/Player/          namespace Storky.Player  (Storky.Runtime asmdef)
  Scripts/World/           namespace Storky.World
  Scripts/UI/              namespace Storky.UI
  Editor/                  namespace Storky.EditorTools (Storky.Editor asmdef)
  Tests/EditMode/          namespace Storky.Tests
```

**Silinecekler** (git geçmişinde kalır): `StorkPrototype.cs`, `StorkInput.cs`, `StorkMotor.cs`, `StorkCamera.cs`, `StaminaRingView.cs`, `StorkAnimation.cs`, `StorkUpdraft.cs`, `FlightBinding.cs`, `FlightPauseMenu.cs`, `FlightSettings.cs`, `Prefabs/StorkPlayer.prefab`, `Editor/StorkPrototypeSetup.cs`, `Editor/StorkMotionCalibration.cs`, `Editor/Dalga01_SahneGirdi.cs`. Hepsi `.meta` dosyalarıyla birlikte silinir. `InputSystem_Actions.inputactions` başka yerde kullanılmıyorsa silinir.

**Kalanlar:** `InfiniteOcean.cs`, `IslandViewSettings.cs`, `Dalga01_BuildListesi.cs`, `StorkIslandSetup.cs`. Son dosyadaki leylek ve termik satırları (`StorkPrototype` ve `StorkUpdraft` geçen bloklar) çıkarılır; dosya yalnızca adayı kursun ve derlensin.

**Paket:** `com.unity.cinemachine` (Unity 6 ile uyumlu 3.x sürümü) eklenir.

## 2. Mimari

Fizik ve kurallar **saf C# sınıflarında** durur (EditMode'da test edilir). MonoBehaviour'lar yalnızca girdiyi okur, saf sınıfı çağırır ve sonucu uygular.

| Sınıf | Tür | Görev |
|---|---|---|
| `StorkTuning` | ScriptableObject | Bütün sayısal değerler (bölüm 13) |
| `FlightModel` | saf C# | Hava durumu: hız, yön, pitch, roll, enerji; `Step(dt, FlightInput, Environment)` |
| `GroundModel` | saf C# | Yerde yürüme, koşma, zıplama hızları |
| `StaminaModel` | saf C# | Havuz, harcama, dolum |
| `CrashRules` | saf C# | Temas → sonuç (normal iniş, kapaklanma, sıyırma, yanma) |
| `StorkInputReader` | MonoBehaviour | `Storky.inputactions` → `FlightInput`, `GroundInput` yapıları |
| `StorkController` | MonoBehaviour | Durum makinesi, `CharacterController` ile hareket, modelleri çağırır |
| `StorkAnimatorDriver` | MonoBehaviour | Durum ve hızlardan Animator parametreleri |
| `StorkCameraRig` | MonoBehaviour | İki Cinemachine kamerası, yatış, FOV, ayarlar |
| `Thermal` | MonoBehaviour | Silindir alan, kaldırma profili, checkpoint |
| `CheckpointService` | MonoBehaviour | Son güvenli nokta, yeniden doğma |
| `ScreenFader` | MonoBehaviour | 0,5 sn kararma |
| `StaminaHud` | MonoBehaviour | Halka gösterge, %25 altında yanıp sönme |
| `SettingsMenu` + `GameSettings` | UI Toolkit + saf C# | Duraklatma menüsü ve kayıt |
| `StorkEvents` | statik olaylar | `Flap`, `WaterScrape`, `Crash`, `LowStamina`, `Respawn` (ses ve efekt kancaları) |

**Hareket gövdesi:** `CharacterController` (yarıçap 0,22 m, yükseklik 0,9 m, merkez y 0,45). Rigidbody kullanılmaz. Hız her karede modelden hesaplanır ve `Move()` ile uygulanır. Çarpışma bilgisi `OnControllerColliderHit` ve `CollisionFlags` ile `CrashRules`'a gider.

**Durumlar:** `Grounded`, `Jumping` (zıplama; henüz uçuş değil), `Falling` (yerden düştü, kanat kapalı), `Flying`, `Landing`, `Crashed`, `Respawning`.

## 3. Birimler ve eksenler

1 birim = 1 m. Yukarı +Y. Yerçekimi g = 9,81. Deniz seviyesi y = 0 (`Environment.WaterHeight(x,z)` şimdilik 0 döner; dalgalar sonra buraya bağlanır). Leylek boyu 1,1 m, kanat açıklığı ~2,0 m (FBX ölçeği bölüm 10).

## 4. Uçuş modeli (`FlightModel`)

### 4.1 Durum
- `V`: hava hızı (m/s, ≥ 0). `heading` ψ: yatay yön (derece). `pitch` θ: uçuş yolu açısı (+ yukarı). `roll` φ: yatış (−45…+45).
- Hız vektörü: `velocity = V · (cosθ·forward(ψ) + sinθ·up)`.
- Enerji: `E = ½V² + g·h`.

### 4.2 Temel denklem (enerji korunumu ve kayıp)
GDD kuralı: hiçbir hareket bedava hız vermez; saniyedeki enerji kaybı `g · s(V)`. Buradan:

```
dV/dt = −g·sinθ − g·s(V)/V  + thrust − brake
dh/dt = V·sinθ
```

- `s(V)`: alçalma eğrisi (bölüm 13 tablosu, doğrusal ara değer). Yer etkisinde `s(V) × (1 − groundEffectLossReduction)`.
- **Düşük hız rejimi (V < 2 m/s):** `s(V)/V` patlamasın diye bu bölgede hız denklemi yerine doğrudan dikey çöküş uygulanır: dikey hız `−s(0)` = −3 m/s, V yalnızca thrust ve stick ile değişir.
- Süzülmede denge açısı: `θ_eq(V) = −asin(s(V)/V)`. 13 m/s'de ~−4,9°.

### 4.3 Pitch kontrolü
- Hedef açı: çubuk bırakılınca **otomatik süzülme**: `θ_target = θ_eq(13) + k_auto · (V − 13)` (V 13'ün üstündeyse burun kalkar, altındaysa iner), sınır ±15°. `k_auto` = 2,5 (simülasyonla doğrulandı: 22 m/s'den 10 sn'de ~13,1 m/s, aşma yok); test 4 doğrular.
- Çubuk ileri (y < 0): `θ_target → −60°`'ye doğru (y ile orantılı). Çubuk geri (y > 0): `θ_target → +45°`.
- θ, `pitchRate` (60°/sn) ile hedefe yaklaşır. 9 m/s altında pitch ve dönüş hızları `lowSpeedControlScale` ile azalır (affedici, ağır his).
- **Kontroller dünyaya göredir:** yatıkken de çubuk geri = gaga gökyüzüne. Pitch, roll'dan bağımsız hesaplanır.

### 4.4 Stall (L2 basılı değilken)
V < 6 m/s ve L2 basılı değilse: `θ_target` zorla −35°'e iner (burun düşer), V ≥ 10 olunca normal kontrol döner. Fren yapılmadan havada durulamaz.

### 4.5 Kanat çırpma (A, havada)
- Basış kuyruğa alınmaz: vuruş sürerken (0,9 sn) gelen basış yok sayılır.
- Kuvvet aşağı vuruşta: vuruş başlangıcından `flapForceStart` (0,20 sn) ile `flapForceEnd` (0,47 sn) arasında toplam `flapHeight` (4 m) **yükseklik** eklenir: bu sürede `h += flapHeight · dt / (end − start)`. **V değişmez** (yalnızca yükseklik).
- Animasyondaki 10. kare (0,333 sn) bu aralığın ortasıdır; animasyon olayı yalnızca ses ve efekt içindir, fizik zamanlamayı `StorkTuning`'den alır (test edilebilsin diye).
- Bedel: vuruş başına 7 stamina (vuruş başında düşülür). Stamina yetmiyorsa vuruş olmaz, `LowStamina` olayı.
- **Yükseklik tavanı:** h > 120 m'de `flapHeight` doğrusal azalır, 150 m'de 0.

### 4.6 İleri itme (R2, havada, basılı)
- `thrust = thrustAccel` (2,0 m/s²), yalnızca V < `thrustMaxSpeed` (18) iken. 5 stamina/sn.
- Görsel: Thrust döngüsü (sığ çırpma).
- L2 ve R2 birlikte: fren kazanır (thrust 0).

### 4.7 Fren ve paraşüt (L2, havada, basılı)
- `brake = brakeDecel` (5 m/s²), V ≥ 0 sınırıyla. Stamina harcamaz.
- Alçalma kendiliğinden artar (eğri). V = 0'da dikey çöküş 3 m/s.
- **Paraşüt karışımı:** `parachuteBlend = 1 − clamp01(V / parachuteSpeed)` (parachuteSpeed 6). Animator'da Brake → Parachute karışımı bu değerle.
- V ≈ 0 iken: sol çubuk x ile yerinde dönüş (45°/sn), R2 hızlandırır, A yükseltir.
- **Konmaya yakın:** fren basılı, zemin 2 m'den yakın ve V < 6 ise `Land` animasyonu tetiklenir ("son ters çırpma"), fizik aynı kalır.

### 4.8 Air Roll ve dönüş
- L1 basılı: φ −180°/sn (sola), R1: +180°/sn. Sınır ±45°. Bırakınca **o açıda kalır**.
- **Mıknatıs:** |φ| ≤ 5° ve 1 sn boyunca roll girdisi yoksa φ 0,3 sn içinde 0'a yumuşakça oturur.
- **Dönüş hızı:** `ψ̇ = rollTurnRate · φ/45` (45°'de 90°/sn) `+ stickTurnRate · x` (45°/sn). Toplam |ψ̇| ≤ 90°/sn. Roll ile ters yöne çubuk dönüşü azaltır (toplama doğal olarak verir).
- Görsel eğilme: çubuk x → Animator `Lean` (−1…1). Roll açısını değiştirmez.
- Air Roll ek alçalma getirmez, her hızda açıktır.

### 4.9 Yer etkisi (Seçenek A)
- Leyleğin 2 m altında su varsa ya da `groundEffectMask` katmanında, normali yukarıya yakın (n.y > 0,95) bir yüzey varsa etkin. Aşağı doğru tek raycast.
- Etki: `s(V)` × 0,4 (kayıp %60 azalır). **Net hız kazandırmaz.**
- Hız tavanları: genel 25 m/s (sert sınır). Yer etkisinde eğim yoksa pratikte ~22 m/s'yi korur.

### 4.10 Kalkış
- Yerde A: `Jump_Start` (0,1 sn) → zıplama (dikey 3,5 m/s) → `Jumping`.
- `Jumping`'de A: **Takeoff** (0,6 sn): duruştan hedef +6 m ve V = 9 m/s; R2 basılı koşarken +4 m ve V = 12 m/s. Bu artış 0,6 sn'ye yayılır, stamina harcamaz. Ardından `Flying` (θ = 0, süzülme).
- `Jumping`'de A basılmazsa: düşüş (`Jump_Fall`) → `Land_Soft`.
- Kenardan düşme (`Falling`) sırasında A: `WingOpen` (0,4 sn) → `Flying`, V = max(mevcut yatay hız, 8).

### 4.11 Harita sınırı
`worldBounds` (merkez ve boyut, Tuning) dışına çıkınca heading, merkeze doğru `boundsPushTurnRate` (20°/sn) ile kendiliğinden döner. Görünmez duvar yok. Sis sonra.

## 5. Yerde hareket (`GroundModel`)

- Yürüme 1,2 m/s, koşma (R2) 4,0 m/s, ivme 8 m/s², yön: kameraya göre sol çubuk.
- Dönüş: hareket yönüne 540°/sn ile döner.
- Animator hızı: `Walk` klibi 0,518 m/s, `Run` 1,851 m/s (1,1 m ölçekte). `animSpeed = v / klipHızı`.
- Etkileşim (□/X) yalnızca `Grounded`'da: `Interact` tetiklenir, `IInteractable` arayüzüyle 1,5 m içindeki nesneye çağrı (şimdilik nesne yok).
- 8 sn hareketsizlikte `Idle_Variant`.

## 6. Stamina (`StaminaModel`)

| Değer | Başlangıç |
|---|---|
| Havuz | 120 |
| A vuruşu | 7 |
| R2 | 5 / sn |
| Konunca dolum | 2 sn'de tam (60 / sn) |
| Süzülürken dolum | 0,5 / sn (A ve R2 basılı değilken) |
| Termikte dolum | 20 / sn |
| Düşük uyarı | < %25 |

Kalkış ve fren bedava. Stamina 0'da A ve R2 çalışmaz, fren çalışır.

## 7. Termik (`Thermal`, `Thermal.prefab`)

- Dikey silindir: `radius` (5–20), `height` (varsayılan 50; ana termik 90, kayalık 40), taban: nesnenin konumu.
- Kaldırma: merkezde 5 m/s, kenarda 3 m/s (yarıçapa göre doğrusal). Üst 10 m'de 0'a söner. Etki yüksekliğe eklenir: `h += lift·dt` (enerji kazandırır; termik izinli enerji kaynağıdır).
- İçerideyken stamina 20/sn dolar. Girişte `CheckpointService`'e kayıt (dönüşte termik içinde, paraşüt pozunda başlar).
- Görsel: şimdilik basit bir parçacık sistemi (yükselen küçük parçalar) ve tepede düşük poligonlu bir bulut yer tutucusu; Gizmo ile silindir çizimi. Ses kancası.

## 8. Başarısızlık ve checkpoint (`CrashRules`, `CheckpointService`)

| Durum | Sonuç |
|---|---|
| Yere konma, hız < 10 m/s | Normal iniş (`Land` / `Land_Soft`) |
| Yere değme, hız ≥ 10 m/s (karada sığ temas dahil) | `Crash` (1 sn) → yanma |
| Duvara çarpma: hızın yüzey normaline düşen bileşeni ≥ 6 m/s | yanma |
| Daha küçük bileşen (sıyırma) | kayarak devam |
| Suya temas: giriş açısı < 20° ve V > 10 | `WaterSkim` (0,4 sn), V'nin 1/3'ü kaybolur, `WaterScrape` olayı, y su seviyesinin 0,3 m üstüne itilir |
| Suya giriş, diğer her durum (yavaş iniş dahil) | yanma |

**Yanma:** kontrol kilitlenir → (`Crash` animasyonu varsa bitmesi) → `ScreenFader` 0,5 sn karartır → son checkpoint'te yeniden doğma: stamina dolu, durum `Grounded` (termikteyse `Flying` + paraşüt pozu, V = 0) → aydınlanma.

**Checkpoint kaydı:**
- Leylek statik bir yüzeyde (`landableMask`, su hariç, normal y > 0,8) 1 sn hareketsiz durursa o nokta kaydedilir.
- Termiğe giriş.
- Sahneye elle konan `CheckpointMarker` nesneleri (başlangıç noktası).

## 9. Kamera (`StorkCameraRig`, Cinemachine 3)

- Ana kamerada `CinemachineBrain`. İki `CinemachineCamera`:
  - **Yer:** `CinemachineOrbitalFollow` + `CinemachineRotationComposer`. Sağ çubuk / fare serbest yörünge. Mesafe ve yükseklik ayarlardan (varsayılan 3,6 m ve 1,75 m).
  - **Hava:** leyleğin arkasında, uçuş yönüne kilitli sert takip (`CinemachineFollow`, hasar yumuşatması çok düşük). Sağ çubuk kısa süre etrafa bakar, bırakınca 0,6 sn'de geri döner.
- Kalkışta öncelik değişimi ve 0,5 sn karışım.
- **Yatış:** hava kamerasının Dutch açısı = `φ · (ayarlardaki üst sınır / 45)`. Varsayılan üst sınır 22,5° (yatışın yarısı). Ayar 0–45°. Kamera asla ters dönmez; ufuk hep yukarıda.
- **Hız hissi:** FOV 60° (13 m/s) → 75° (25 m/s); mesafe hızla en fazla +1 m (ayarlardaki "hızla uzaklaşma").

## 10. Model, içe aktarma ve Animator

**Storky_v2.fbx içe aktarma (AssetPostprocessor ile, tekrar edilebilir olsun):**
- Rig: Generic, kök kemik `Root`. Avatar modelden oluşturulur.
- **Scale Factor: 0,864** (1,273 m → 1,1 m).
- Klip adlarından `Storky_Rig|` öneki atılır. Döngüler: Idle, Walk, Run, Jump_Air, Jump_Fall, Glide, Glide_PitchUp, Glide_PitchDown, Lean_Left, Lean_Right, Flap, Thrust, Brake, Parachute, Talk, Idle_Variant → Loop Time ve Loop Pose açık. Diğerleri kapalı.
- Flap'e 0,3333 sn'de `OnFlapForce` animasyon olayı (yalnızca ses/efekt).
- Root motion kapalı.
- `Storky_v2_Palette.png`: Filter Mode Point, sıkıştırma yok, mipmap kapalı. Tek materyal: URP Lit, düz renk (smoothness 0).

**Animator Controller (`Storky.controller`) parametreleri:**
`GroundSpeed` (float), `AnimSpeed` (float), `Grounded` (bool), `Flying` (bool), `Pitch` (−1…1), `Lean` (−1…1), `Brake` (0…1), `Parachute` (0…1), `Thrust` (bool), `Carry` (bool), `Talk` (bool), tetikler: `Jump`, `Takeoff`, `Flap`, `WingOpen`, `Land`, `LandSoft`, `Crash`, `WaterSkim`, `Interact`, `IdleVariant`.

**Katmanlar:**
1. **Base:** Yer blend tree'si (Idle / Walk / Run, `GroundSpeed`) · Jump_Start → Jump_Air → Jump_Fall → Land_Soft · Takeoff → Uçuş blend tree'si (2B: `Pitch` → Glide_PitchDown / Glide / Glide_PitchUp; `Lean` → Lean_Left / Lean_Right) · WingOpen → uçuş · Land → yer · Crash (Any State) · WaterSkim → uçuş · Interact · Idle_Variant.
2. **Brake** (override, ağırlık = `Brake`): Brake ↔ Parachute 1B blend (`Parachute`).
3. **Wings** (override, kanat maskesi): Flap (tetik, bitince boş duruma) ve Thrust (bool). Takeoff sırasında devre dışı.
4. **Head** (override, baş-boyun-gaga maskesi): Carry (bool) ve Talk (bool). Carry ve Talk birlikteyse Carry pozu kalır, yalnızca baş hareket eder (gaga açılmaz).

Maskeler kemik adlarından kurulur (`Head`, `Beak`, `Neck_*`; kanatlar: `Wing*`).

**Storky.prefab:** kök: `CharacterController`, `StorkInputReader`, `StorkController`, `StorkAnimatorDriver`; çocuk: model (Animator). `StorkSystems.prefab`: `CheckpointService`, `ScreenFader`, `StaminaHud`, `SettingsMenu`, `StorkCameraRig` (iki Cinemachine kamerası).

## 11. Girdi (`Storky.inputactions`)

Haritalar: `Stork`, `UI`. Gamepad ve klavye-fare birlikte.

| Eylem | Tür | Gamepad | Klavye / fare |
|---|---|---|---|
| Move | Vector2 | Sol çubuk | W A S D |
| Look | Vector2 | Sağ çubuk | Fare |
| Jump (A) | Button | Güney (X / A) | Space |
| Thrust (R2) | Button | Sağ tetik | Sol Shift |
| Brake (L2) | Button | Sol tetik | Sağ fare tuşu |
| RollLeft (L1) | Button | Sol omuz | Q |
| RollRight (R1) | Button | Sağ omuz | E |
| Interact | Button | Batı (□ / X) | F |
| Pause | Button | Start | Esc |

Tetikler dijital (basılı / değil; eşik 0,5). Havada Move.y = pitch (geri = burun yukarı), Move.x = dönüş. "Y eksenini ters çevir" ayarı kameraya uygulanır.

## 12. Arayüz

**Stamina göstergesi:** ekranın alt ortasında halka (UI Toolkit). Dolu ve havadaysa görünür, yerde ve doluyken soluklaşır. < %25'te yanıp söner.

**Ayarlar menüsü (Pause ile açılır, oyun durur; gamepad ile gezilir; metinler Türkçe):**
- Ses: Genel, Ortam, Müzik (0–1)
- Görüntü: Tam ekran, Çözünürlük, V-Sync, FPS sınırı (30–360 ve sınırsız; V-Sync açıkken pasif), Kalite (Dengeli / Yüksek)
- Kontrol: Fare hassasiyeti, Çubuk hassasiyeti, Kamera Y ekseni ters
- Kamera: Mesafe (0–10), Yükseklik (0–10), Hızla uzaklaşma (0–10), Uçuş kamerası yatışı (0–45°, varsayılan 22,5°)
- Varsayılanlara dön · Devam · Çıkış
- Kayıt: `PlayerPrefs` anahtarı `Storky.Settings.v2` (JSON).

## 13. Sayısal değerler (`StorkTuning` varsayılanları)

| Alan | Değer | Alan | Değer |
|---|---|---|---|
| glideSpeed | 13 m/s | maxSpeed | 25 m/s |
| thrustMaxSpeed | 18 m/s | thrustAccel | 2,0 m/s² |
| brakeDecel | 5 m/s² | parachuteSpeed | 6 m/s |
| stallSpeed | 6 m/s | stallRecoverSpeed | 10 m/s |
| lowSpeedControl (eşik / ölçek) | 9 m/s / 0,6 | pitchRate | 60 °/sn |
| maxPitchUp / Down | 45° / 60° | autoGlideGain k_auto | 2,5 °/(m/s) |
| rollRate | 180 °/sn | maxRoll | 45° |
| rollMagnet (eşik / bekleme / süre) | 5° / 1 sn / 0,3 sn | rollTurnRate (45°'de) | 90 °/sn |
| stickTurnRate | 45 °/sn | maxTurnRate | 90 °/sn |
| flapHeight | 4 m | flapDuration | 0,9 sn |
| flapForceStart / End | 0,20 / 0,47 sn | flapCeiling (başla / sıfır) | 120 / 150 m |
| groundEffectHeight | 2 m | groundEffectLossReduction | 0,6 |
| takeoff (duruş) | +6 m, 9 m/s | takeoff (koşu) | +4 m, 12 m/s |
| takeoffDuration | 0,6 sn | jumpVelocity | 3,5 m/s |
| walkSpeed / runSpeed | 1,2 / 4,0 m/s | groundAccel | 8 m/s² |
| crashSpeed | 10 m/s | wallImpactNormalSpeed | 6 m/s |
| skimMaxAngle / minSpeed | 20° / 10 m/s | skimSpeedLoss | 1/3 |
| checkpointStillTime | 1 sn | fadeDuration | 0,5 sn |
| boundsPushTurnRate | 20 °/sn | worldBounds | sahneye göre (varsayılan merkez 0, 3000×3000 m) |

**Alçalma eğrisi s(V)** (burun düz, çırpmadan):

| V (m/s) | 0 | 6 | 9 | 12 | 14 | 18 | 25 |
|---|---|---|---|---|---|---|---|
| s (m/s) | 3,0 | 2,0 | 1,4 | 1,0 | 1,2 | 1,5 | 2,5 |

(12–14 arası en verimli; GDD'deki "12–14: 1,0–1,2" aralığı bu iki noktayla temsil edilir.)

## 14. EditMode testleri (`Storky.Tests`)

1. **Enerji kaybı:** çırpmadan, thrust ve fren yokken her adımda `E` azalır ve kayıp ≈ `g·s(V)·dt` (%5 tolerans).
2. **Pompalama:** 100 m yükseklikten aynı başlangıç enerjisiyle (a) 13 m/s düz süzülme, (b) dalıp çıkma döngüsü (çubuk ileri 3 sn, geri 3 sn). Yere kadar alınan yatay yol: (a) ≥ (b).
3. **Alçalma eğrisi:** V = 13'te dengede süzülme ~1,1 m/s alçalma (±0,15), 1 m başına ≥ 11 m yol.
4. **Otomatik süzülme:** V = 22'den çubuk bırakılınca 10 sn içinde 13 ± 1 m/s'ye oturur, 1,5 m/s'den fazla aşmaz.
5. **Flap:** tek vuruş V'yi değiştirmez (±0,05), yüksekliği ~4 m artırır (çöküş hesaba katılarak), 0,9 sn içinde ikinci vuruş olmaz, 7 stamina düşer.
6. **Tavan:** 150 m'de flap yükseklik vermez.
7. **Thrust:** 14 → 18 m/s ~3,5 sn (±1 sn), 18'i geçmez, saniyede 5 stamina.
8. **Fren:** 14 → 0 ~3 sn (±0,7), stamina harcamaz; V = 0'da dikey hız −3 m/s.
9. **Stall:** fren yokken V 6'nın altına düşerse burun düşer ve V ≥ 10'a döner.
10. **Air Roll:** 45°'ye ~0,25 sn; bırakınca açı korunur; 45°'de dönüş 90°/sn; 4°'de 1,3 sn sonra 0.
11. **Yer etkisi:** aynı başlangıçla yer etkisindeki enerji kaybı %60 az; V hiçbir zaman artmaz (thrust yokken ve θ ≥ 0 iken).
12. **Stamina dolumları:** konunca 2 sn'de dolu; süzülmede 0,5/sn; termikte 20/sn.
13. **CrashRules:** tablo 8'in her satırı için bir durum.
14. **Termik:** merkezde 5, kenarda 3 m/s kaldırma; tepe 10 m'de sönüm; L2 ile V = 0'da merkezde net +2 m/s.

## 15. Sahneler

**FlightTest ve HumanIsland:**
- Eski `Stork Player` nesnesini ve eski kamera düzenini kaldır; aynı konum ve yöne `Storky.prefab` koy.
- `StorkSystems.prefab` ekle; ana kameraya `CinemachineBrain`.
- Başlangıç noktasına `CheckpointMarker`.
- Termik: FlightTest'te başlangıca ~40 m uzakta 1 tane (yarıçap 12, yükseklik 50). HumanIsland'da eski "Coastal Updraft" konumuna 1 tane (yarıçap 20, yükseklik 60).
- `worldBounds` sahneye göre ayarlanır (adayı ve çevresindeki denizi kapsasın).
- Sahne değişiklikleri Editor içinden, Unity bağlantısıyla ya da `Storky/Dalga 03/...` menü betiğiyle yapılır; YAML elle düzenlenmez.

## 16. Uygulama sırası (her adım sonunda yerel commit)

1. Temizlik ve paket (Cinemachine) → derleme temiz.
2. `StorkTuning`, `FlightModel`, `GroundModel`, `StaminaModel`, `CrashRules` + testler 1–13 → testler yeşil.
3. Girdi dosyası ve `StorkInputReader`.
4. FBX içe aktarma, Animator Controller, maskeler, `Storky.prefab`.
5. `StorkController`, `StorkAnimatorDriver`.
6. `Thermal` (+ test 14), `CheckpointService`, `ScreenFader`.
7. `StorkCameraRig`.
8. `StaminaHud`, `GameSettings`, `SettingsMenu`.
9. Sahneler.
10. Rapor, PANO, PR.

## 17. Safa'nın Play testi için kontrol listesi (teslim raporuna kopyalanır)

1. Yerde yürüme ve koşma; ayak kayıyor mu, hız doğal mı?
2. Zıplama → A → kalkış. Duruştan ve koşarak.
3. Çubuğu bırak: leylek ~13 m/s süzülmeye oturuyor mu, dalgalanıyor mu?
4. Çubuk ileri dalış, geri tırmanış; hız ve yükseklik değişimi hissediliyor mu?
5. A ile vuruş: ağır ve belirgin mi? Arka arkaya basınca spam oluyor mu?
6. R2 ile hızlanma ve stamina göstergesi.
7. L1/R1 Air Roll: açıda kalıyor mu, mıknatıs çalışıyor mu, dönüş keskin mi?
8. L2 fren ve paraşüt; termikte asılı kalarak yükselme.
9. Konma: yavaş iniş normal, hızlı iniş kapaklanma ve yeniden doğma.
10. Suya alçak açıyla temas (sıyırma) ve suya düşme.
11. Kamera: yerde serbest, havada takip, yatış ayarı, hızla FOV.
12. Ayarlar menüsü: hepsi çalışıyor ve kaydediliyor mu?
