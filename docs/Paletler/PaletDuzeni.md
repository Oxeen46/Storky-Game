# Palet düzeni

Hangi renk ailesi hangi hücrede. Boyama işinde okunur; kurallar [MODEL_STANDARDI](../MODEL_STANDARDI.md) bölüm 7'dedir. Hücrelerin adı ve renk kodu: [Palet_Dunya](PaletDunya_Etiketli.png) · [Palet_Karakter](PaletKarakter_Etiketli.png). Tek kaynak `Kaynak/Blender/PaletUret.py`.

## Palet_Dunya düzeni

Satır ve sütun 0'dan başlar; satır 0 en üstte. Hücre merkezinin UV'si: `u = (sütun × 16 + 8) / 256`, `v = 1 − (satır × 16 + 8) / 256`. Tonlu gruplar koyu → açık sıralıdır. Oturum 23'te 6–15. sütunlar ve 15. satır dolduruldu (242 / 256 hücre).

| Satır | Aile | Kullanım | Sütunlar |
| ---: | --- | --- | --- |
| 0 | Çimen | Arazi çimi, çimen öbekleri | 0–5 çimen; 6–15 arazi için birbirine çok yakın 10 tonluk ince rampa |
| 1 | Yaprak | Yapraklı ağaç, çalı, zeytin, kaktüs | 0–5 yaprak; 6–10 zeytin yaprağı (gümüşi yeşil); 11–13 kaktüs ve agav; 14–15 kuru yaprak |
| 2 | Çam ve selvi | İğne yapraklılar, palmiye | 0–5 çam; 6–10 palmiye |
| 3 | Gövde ve ahşap | Gövde, dal, kapı, çit, tekne, mobilya | 0–5 ahşap; 6–10 eskimiş gri ahşap (iskele, sandık, batık); 11–15 kızıl ahşap (mobilya, masa) |
| 4 | Toprak ve yol | Toprak, patika, sokak | 0–5 toprak; 6–10 kırmızı toprak |
| 5 | Kum | Kumsal, hasır, deniz kabuğu | 0–5 kum; 6–10 hasır, saman, saz çatı, sepet; 11 kabuk pembe, 12 şeftali, 13 krem, 14 sedef, 15 kabuk benek |
| 6 | Kaya | Kaya, taş duvar, kaldırım, sur | 0–5 kaya; 6–10 kumtaşı ve traverten (kale, sütun); 11–15 arduvaz ve koyu volkanik taş |
| 7 | Duvar | Sıva, mermer | 0–5 beyaz ve krem sıva; 6–10 mermer (anıt, çeşme, heykel); 11–15 eski sarı sıva |
| 8 | Kiremit | Çatı, tuğla, saksı | 0–5 kiremit; 6–10 tuğla; 11–15 pişmiş toprak (saksı, küp, fırın) |
| 9 | Ege mavisi | Panjur, kapı, pencere çerçevesi | 0–5 Ege mavisi; 6–10 Ege yeşili; 11–15 turkuaz boya |
| 10 | Renkli sıva | Ev renk sürümleri | 0 hardal, 1 şeftali, 2 pembe, 3 açık mavi, 4 nane, 5 lila; 6–11 aynı sırayla bunların gölgesi; 12 terrakota sıva, 13 açık sarı, 14 fıstık, 15 gri mavi |
| 11 | Metal ve cam | Demir, boru, makine, cam | 0–5 metal; 6–8 bakır; 9–11 pirinç; 12 pas; 13 cam koyu, 14 cam orta, 15 cam parıltı |
| 12 | Çiçek | Çiçek nesneleri | 0 sarı, 1 turuncu, 2 kırmızı, 3 pembe, 4 mor, 5 beyaz, 6 mavi, 7 lavanta, 8 begonvil, 9 koyu kırmızı, 10 açık sarı, 11 şeftali, 12 açık pembe, 13 krem, 14 göbek kahve, 15 göbek turuncu |
| 13 | Kumaş ve boya | Tente, bayrak, tabela, tekne boyası, fabrika bantları | 0 kırmızı, 1 turuncu, 2 sarı, 3 yeşil, 4 turkuaz, 5 mavi, 6 mor, 7 beyaz, 8 siyah, 9 pembe, 10 açık yeşil, 11 açık mavi, 12 lacivert, 13 bordo, 14 kahve, 15 gri |
| 14 | Parlayan ışık | Gece pencereleri, fener, ateş (`Dunya_Parlak` ile) | 0–4 sıcak ışık; 5 soğuk beyaz, 6 fener kırmızı, 7 fener yeşil, 8 mavi, 9 ateş, 10 kor, 11 pembe; 12–15 boş |
| 15 | Meyve ve sebze | Ortak meyve-sebze seti, yiyecek | 0 domates, 1 kırmızı elma, 2 yeşil elma, 3 portakal, 4 limon, 5 muz, 6 üzüm, 7 patlıcan, 8 karpuz kabuğu, 9 karpuz içi, 10 havuç, 11 yeşil biber, 12 marul, 13 sap ve yaprak, 14 ekmek kabuğu, 15 ekmek içi ve peynir |

## Palet_Karakter düzeni

Hücre ve UV kuralı çevre paletiyle aynı. 0–5. satırlar Storky ile kuruldu (`LeylekUret.py` bu hücrelere bakar).

| Satır | Aile | Sütunlar |
| ---: | --- | --- |
| 0 | Leylek tüyü | 0–5 beyaz tüy; 6–10 krem tüy; 11–15 gri tüy (adlı leyleklerin tüy rengi farkı) |
| 1 | Siyah tüy | 0–5 koyu → açık |
| 2 | Gaga ve bacak | 0–5 kırmızı-turuncu, koyu → açık |
| 3 | Göz | 0 bebek, 1 iris, 2 göz akı, 3 parıltı |
| 4 | Kumaş ve aksesuar | 0 lacivert, 1 lacivert açık, 2 kırmızı, 3 kırmızı açık, 4 altın, 5 altın açık |
| 5 | Kundak | 0 koyu krem, 1 krem, 2 açık krem, 3 mavi kurdele, 4 pembe kurdele, 5 beyaz |
| 6 | İnsan teni | 0–7 ana ton, çok açıktan çok koyuya; 8–15 aynı sırayla gölgeleri (sütun n'nin gölgesi n + 8) |
| 7 | Yüz | 0–2 dudak (açık → koyu), 3–4 allık, 5 ağız içi, 6 diş, 7 iris koyu kahve, 8 ela, 9 yeşil, 10 mavi, 11 gri |
| 8 | Saç | 0 siyah, 1 koyu kahve, 2 kahve, 3 açık kahve, 4 kumral, 5 koyu sarı, 6 sarı, 7 platin, 8 kızıl koyu, 9 kızıl, 10 kızıl açık, 11 kır koyu, 12 kır, 13 beyaz |
| 9 | Giysi doygun | 0 kırmızı, 1 turuncu, 2 sarı, 3 yeşil, 4 zeytin, 5 turkuaz, 6 mavi, 7 lacivert, 8 mor, 9 pembe, 10 bordo, 11 kahve, 12 haki, 13 gri, 14 siyah, 15 beyaz |
| 10 | Giysi açık | 9. satırdaki aynı sütunun açık hâli (14 koyu gri, 15 beyazın gölgesi) |
| 11 | Kot, deri, aksesuar | 0–2 kot, 3–5 deri, 6 kauçuk ve taban, 7–8 hasır, 9 kanvas, 10 baret sarısı, 11 iş turuncusu, 12–13 altın, 14–15 gümüş |
| 12 | Hayvan sıcak | Krem, bej, kahveler, kestane (serçe), pas kızılı (horoz), tekir, civciv sarısı, karamel, tarçın, baykuş, ibibik turuncusu |
| 13 | Hayvan soğuk | Beyaz tüy, griler (martı, eşek), arduvaz, kuzgun siyahı, ördek başı ve yanardöner yeşil, güvercin, yalıçapkını mavisi, horoz kuyruğu |
| 14 | Gaga, ayak, boynuz, göz | Sarı ve turuncu gaga, koyu ve gri gaga, pembe deri ve burun, ibik, boynuz, toynak, hayvan gözü (sarı, turuncu, kedi yeşili), dil |
| 15 | Yedek | — |
