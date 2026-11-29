# Storky · Çıplak arazi ve deniz planı (v1.1)

> Yazan: Opus (claude.ai), 29.11.2026. Safa onayladı: dünyanın ilk aşaması **yalnızca çıplak adalar ve deniz**.
> Görsel kaynak: "Storky Dünya Planı" harita sayfası (Safa'da açık). Bu belge o haritadaki arazi modelinin birebir yazılı hâlidir.
> Konumlar, ada sınırları ve ölçek `docs/DUNYA_PLANI.md` ile aynıdır (X doğu, Z kuzey, Y yukarı, 1 birim = 1 m, deniz Y = 0).

## 0. Kapsam

**Yapılır:** 2 ana ada, 4 keşif adası, 5 konma adacığının çıplak arazisi; deniz; gökyüzü, güneş, sis, harita sınırı sisi; gezinmek için serbest ve süzülme kamerası.
**Yapılmaz:** ev, yapı, yol, ağaç, çit, prop, kayalık (büyük, küçük, engel), termik, konma noktası. Bunlar sonraki aşamalar; Safa bazılarını prefab'larla elle dizecek.
**Araç:** Meshy ve fal kullanılmaz.

## 1. Kıyılar

- Kaynak: `Desktop\CLAUDEsetup\Storky_Dunya_Haritasi.svg` kıyı yolları (Unity Z = −y_SVG). Sınırlar `DUNYA_PLANI.md` 2.2 ve 2.3 ile uyumlu olmalı.
- 8 m aralıkla yeniden örnekle, ±6 m gürültüyle kır; koy ve burunları koru.
- **Uçurum kırpması:** Kuş ve İnsan adalarında uçurum çizgisinin kuzeyinde kalan kara, uçurum çizgisinin 14 m kuzeyine çekilir. Uçurumun önünde dar, kayalık bir şerit kalır, sonra deniz.
  - Kuş uçurumu: (−2580, 500) → (−2420, 545) → (−2250, 500) → (−2110, 380)
  - İnsan uçurumu: (2330, 470) → (2550, 560) → (2810, 575) → (3010, 540)
- Kumsal: 20–45 m genişlik, 0–2 m. Deniz tabanı: kıyıdan 20 m'de −2 m, 100 m'de −8 m, 250 m'de −25 m.

## 2. Yükseklik modeli

Her ada için yükseklik şu adımlarla hesaplanır (referans uygulama 7. bölümde).

### 2.1 Tepe çekirdekleri (Gauss karışımı)

`h = Σ wᵢ·hᵢ / Σ wᵢ`, `wᵢ = exp(−(mesafe/rᵢ)²)`, çok küçük bir taban ağırlığıyla `taban` yüksekliği. Çekirdek: `[X, Z, hedef yükseklik, yarıçap]`.

**Kuş Adası** (taban 7 m)

| Ne | X | Z | h (m) | r (m) |
|---|---|---|---|---|
| Koru tepesi zirvesi | −3220 | 150 | 38 | 230 |
| Koru mahallesi | −3140 | 40 | 22 | 260 |
| Fabrika platosu | −2740 | 225 | 12 | 200 |
| Kargo avlusu | −2520 | 140 | 11 | 90 |
| Kuş Meydanı | −2670 | −140 | 8 | 160 |
| Uçurum evleri zirvesi | −2330 | 470 | 46 | 200 |
| Uçurum yamacı | −2450 | 380 | 30 | 180 |
| Fener burnu | −2090 | 330 | 28 | 110 |
| Güney bahçeleri | −2410 | −360 | 4 | 230 |
| Liman | −2150 | −70 | 2 | 150 |
| Sazlık | −3180 | −420 | 0,3 | 230 |
| Doğu kumsalı | −1950 | 40 | 1 | 140 |

**İnsan Adası** (taban 8 m)

| Ne | X | Z | h (m) | r (m) |
|---|---|---|---|---|
| Kuzey tepe batı | 2450 | 505 | 52 | 140 |
| Kuzey tepe zirve | 2700 | 520 | 58 | 150 |
| Kuzey tepe doğu | 2950 | 540 | 50 | 140 |
| Teras mahallesi | 2370 | 285 | 24 | 190 |
| Kuzey mahallesi | 2880 | 300 | 20 | 170 |
| Eski kasaba | 2710 | −20 | 8 | 240 |
| Bahçeli mahalle | 3230 | 60 | 10 | 230 |
| Park | 2940 | 110 | 9 | 80 |
| Güney mahallesi | 2410 | −300 | 6 | 220 |
| Çarşı | 2910 | −300 | 6 | 170 |
| Çiftlik | 3290 | −330 | 8 | 190 |
| Değirmen tepeciği | 3310 | −350 | 12 | 40 |
| Liman | 2180 | −80 | 2 | 150 |
| Fener burnu | 2190 | 390 | 14 | 90 |
| Plaj | 2510 | −500 | 0,8 | 150 |

**Keşif adaları**

| Ada | Taban | Çekirdekler [X, Z, h, r] | Özel |
|---|---|---|---|
| K1 Fener Kayalığı | 6 | [15, 2295, 52, 105] | 6 m'nin üstü 8 m'lik basamaklara bölünür (8, 16, 24, 32, 40, 48 m): tırmanış basamakları |
| K2 Batık Gemi Koyu | 4 | [−120, −2265, 16, 70], [130, −2265, 16, 70], [0, −2200, 12, 80], [0, −2330, −3, 65] | Ortadaki eksi çekirdek koyu oyar (koy suyla dolar) |
| K3 Termik Kanyonu | 6 | [4300, 2255, 48, 105], [4290, 2110, 40, 95] | Kanyon çizgisi (4180, 2250) → (4430, 2120): 16 m içinde taban 2 m, 16–36 m arası 2,2 eğimle yükselir |
| K4 Göçmen Kampı | 5 | [−4300, −2200, 8, 120], [−4385, −2140, 14, 80] | — |

Konma adacıkları A1–A5: `DUNYA_PLANI.md` 2.3'teki boyut ve en yüksek noktalarla yumuşak tepecikler.

### 2.2 Düz platolar (dikdörtgen içinde sabit yükseklik)

`[X min, X max, Z min, Z max, h]`

| Ne | Alan | h |
|---|---|---|
| Fabrika platosu (Kuş) | −3041…−2437, 34…415 | 12 m (kuzey kenarı 3 m set duvarı) |
| Kargo avlusu (Kuş) | −2560…−2480, 110…170 | 11 m |
| Kuş Meydanı | −2725…−2615, −195…−85 | 8 m |
| Saat kulesi meydanı (İnsan) | 2665…2755, −55…15 | 8 m |
| Park (İnsan) | 2853…3024, 49…176 | 9 m |

Plato kenarları dik geçiş yapar; görsel olarak set duvarı ya da sırt gibi okunur.

### 2.3 Teraslar

İnsan Adası Teras mahallesi (2136…2598, 139…432): yükseklik 4 m'lik basamaklara yuvarlanır (`round(h/4)·4`). Basamak yüzleri dik.

### 2.4 Kıyı geçişi

`cd` = noktanın kıyıya uzaklığı.
- Uçurum çizgisinin 70 m yakınında: `h = h · smoothstep(0, 5, cd)` (5 m içinde denize dik iniş).
- Diğer yerlerde: `h = max(kumsal, h · smoothstep(12, 75, cd))`, `kumsal = min(1,8, cd · 0,06)`.

### 2.5 Su

- **Nehir (İnsan):** (2930, 480) → (2890, 300) → (2810, 120) → (2740, −60) → (2690, −260) → (2630, −560). Su seviyesi `24 · (1 − t)^1,3` (t: kaynaktan ağıza 0→1). Yarı genişlik `6 + 5t` m; içi su, yatak su seviyesinin 1 m altı. Kıyıdan 30 m'ye kadar arazi `seviye + uzaklık · 0,5`'i geçmez (vadi). Plan gereği 4 küçük çağlayan basamağı.
- **Sazlık lagünü (Kuş):** −3389…−2982, −561…−288 içinde `h = min(h, 0,25 + 0,55·(sin(0,045X)·cos(0,06Z) + 0,6·sin(0,03(X+Z))))`; sıfırın altı sığ su, üstü saz adacıkları.

## 3. Görünüş (yalnızca doğa renkleri, düz gölgeli)

| Yükseklik | Renk |
|---|---|
| < 1,8 m | Kum #F2DDA4 |
| 1,8–6 m | Açık çimen #A0CD78 |
| 6–14 m | Çimen #8DC66B |
| 14–24 m | Çimen orta #6FAF57 |
| 24–34 m | Çimen koyu #5E964E |
| 34–44 m | Kuru yamaç #96966E |
| > 44 m | Kaya #B7AFA3 |
| Eğim > ~48° | Uçurum bandı #B07A5B |
| Su (nehir, lagün) | #3FA7B5 |

Renkler palet dokusundan (`DUNYA_PLANI.md` 10) gelir; köşe rengiyle hafif ortam kapanması. Işık güneybatıdan, yükselme 48°.

## 4. Ağ (mesh) ve performans

- Düzensiz üçgenleme: 8 m ızgara, ±2,5 m yatay sarsma; uçurum ve plato kenarları keskin kalır. Düz gölgeli.
- Ana adalar 250 × 250 m parçalara bölünür; LOD1 16 m ızgara; 900 m ötesi için uzak ada mesh'i (32 m ızgara).
- Her parça için basit çarpışma mesh'i (LOD0 kopyası).
- Çıktı: `.blend` → `ArtSource/World/`, FBX → `UnityProject/Assets/_Game/Art/World/`.

## 5. Deniz ve atmosfer

`DUNYA_PLANI.md` 8. bölüm (low poly dalgalı deniz, bölge çarpanı: kıyı ~0,3 m, açık deniz ~1 m; shader ve C# aynı formül; EditMode testleri) ve 10.3 (güneş, gök, sis, harita kenarı sisi). Büyük dalga setleri ve uyarısı sonraki aşamada.

## 6. Kabul

1. Adalar haritadaki yerlerinde (±10 m), kıyılar SVG'deki şekilde.
2. Zirveler: Kuş Uçurum evleri ~46 m, Koru tepesi ~38 m; İnsan Kuzey tepe ~58 m; K1 52 m (basamaklı), K3 sırtlar 48 / 40 m.
3. Platolar düz, teraslar basamaklı, uçurumlar dik, nehir ve lagün su dolu, K2 koyu açık, K3 kanyonu geçilebilir genişlikte.
4. Deniz dalgalı, kıyıda sakin; ufukta öbür ana ada silüet olarak görünür.
5. Serbest kamerayla bütün dünya gezilebilir.

## 7. Referans uygulama (haritadaki kod, JavaScript)

```js
function H(is,x,z){ // terr[is.id] = 2. bölümdeki veriler
  const T=terr[is.id];let sw=1e-4,sh=T.base*1e-4;
  for(const k of T.k){const w=Math.exp(-((x-k[0])**2+(z-k[1])**2)/(k[3]*k[3]));sw+=w;sh+=w*k[2]}
  let h=sh/sw,water=false;
  if(T.flat)for(const f of T.flat)if(inRect(x,z,f))h=f[4];
  if(T.terr&&inRect(x,z,T.terr))h=Math.round(h/4)*4;
  if(T.steps&&h>6)h=Math.floor(h/T.steps)*T.steps;
  if(T.canyon){const cd=segDist(x,z,T.canyon[0],T.canyon[1]);if(cd<16)h=2;else if(cd<36)h=Math.min(h,2+(cd-16)*2.2)}
  const cd=distToCoast(x,z);const nearCliff=distToCliff(x,z)<70;
  const beach=Math.min(1.8,cd*.06);
  h=nearCliff?h*smoothstep(0,5,cd):Math.max(beach,h*smoothstep(12,75,cd));
  if(T.lagoon&&inRect(x,z,T.lagoon)){const n=Math.sin(x*.045)*Math.cos(z*.06)+.6*Math.sin((x+z)*.03);h=Math.min(h,.25+.55*n);water=h<0}
  if(T.river){const [rd,t]=riverDistAndT(x,z);const lv=24*(1-t)**1.3,hw=6+5*t;if(rd<hw){h=lv-1;water=true}else if(rd<hw+30)h=Math.min(h,lv+(rd-hw)*.5)}
  return {h,water};
}
```
