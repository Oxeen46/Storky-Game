# Oturum 15 · Uçuş ayarı, termik ve ölçek

## Yapılanlar

- Uçuş 6 turda yeniden ayarlandı (ayar 6–11), Safa'nın gamepad testleriyle. Ölçümler, sabit adımlı benzetimle (`UcusGuncelle` yansıma ile döngüde) ve kare kare kayıtla yapıldı.
- Enerji: tırmanış daha verimli (burun açısında g = 6); sürüklenme yalnızca 15 m/s üstünde.
- Kanat yalnızca yükseklik veriyor (0,55 sn, +7 m, yumuşak yükseliş); R2 = hız. 100 staminayla kanat +62 m, R2 ile hızlanıp tırmanmak +40 m.
- Yeni fren (paraşüt hali): çubuk ileri/geri 6 m/s, sağ/sol 90°/sn, Air Roll kilitli; alçalma doğaldan 2 sn'de 5 m/sn'ye, yere 2 m kala 2 m/sn. Frende kamera geri ve yukarı.
- Çarpma: konma/yanma sınırı 13,5 m/s; bunun altında duvar teması zararsız; yer ve su teması modelin gerçek en alt noktasıyla (önceden ayak noktasıyla ölçüldüğü için yere ~0,4 m kala yanılıyordu).
- Su: sıyırma bölgesi modelin %75 üstü ile %50 içi arası, hız kaybı yok; damlacık ve titreşim uyarısı (`LeylekSuUyarisi`); çırpınarak batma.
- Yer etkisi yeniden: 4 m altında ve 13,5 m/s üstünde stamina 3 kat dolar (bar yanında iki yukarı ok); alçalmaya dokunmaz. Süzülme dolumu 1/sn.
- Kalkış o anki hızla; duruştan yerinde havalanma. Zıplama tamponu. Kanatsız düşüş 10 m'ye kadar güvenli.
- Termik prototipi (`Termik.cs`): yalnızca yükseklik, net 10 m/s, sarı deneme halkaları, taban checkpoint.
- Ölçek denemesi: 5 / 7 / 9 m ağaç ve 14 × 11 m ev (leyleğin önünde).
- Kamera: havada bakış 2 sn bekleyip yumuşak döner; kalkıştaki kamera kesmesi düzeltildi.

## Kararlar

- KARARLAR'a işlendi: kanat ve R2 rolleri, fren, çarpma ve düşme, su sıyırma, yer etkisi, dolum, termik gücü, dönüş 60/120°/sn, kalkış, zıplama tamponu, fren kamerası, ağaç ölçüsü türe göre (4–6 / 7–10 / 11–14 m), insan evi ~14 × 11 m.
- Seçimler bundan sonra seçim kutucuklarıyla sorulur.

## Test bekleyenler

- Uçuş ayarı 11'in tamamı; su damlacıkları ve yer etkisi okları (ajan arayüzü göremedi).
- Kayalığa konma.
- Klavyedeki takılma (sonraya).

## Sonraki adım

- Uçuşun son ayarı Safa'nın testine göre; sonra kahraman leylek modeli.
- Bekleyen kararlar: havada kamera (iki öneri), Kuş Adası oranı, bulutlar prefab'a.
