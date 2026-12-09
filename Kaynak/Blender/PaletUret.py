# Storky · Palet üretici (Palet_Dunya ve Palet_Karakter)
#
# Blender'da çalıştırılır:
#   exec(open(r"...\Kaynak\Blender\PaletUret.py", encoding="utf-8").read()); uret()
# İki paletin tek kaynağı bu dosyadır. 256 × 256 px, 16 × 16 px hücre, satır 0 en üstte.
# Kural: var olan hücre yer değiştirmez; yalnızca boş hücreye (None) renk eklenir ya da
# bir hücrenin tonu bilerek değiştirilir. Boş hücre magenta çizilir.
# uret() eski dokuyla karşılaştırır: dolu bir hücre değiştiyse yazmaz, raporlar.
# Palet değişince etiketli görünümler de yenilenir: etiket_sayfasi(yol, ("dunya",)) ve
# ("karakter",) ile HTML yazılır, Edge headless ile docs/Paletler/*_Etiketli.png olarak alınır.

import bpy, os

KOK = os.path.dirname(os.path.abspath(__file__)) if "__file__" in globals() else \
    r"C:\Users\SafaMaras\Documents\GitHub\Storky-Game\Kaynak\Blender"
DOKU = os.path.join(KOK, "..", "..", "UnityProject", "Assets", "_Game", "Textures")
MAGENTA = (1.0, 0.0, 1.0)


# ---------------------------------------------------------------- Palet_Dunya
# Her satır (aile adı, [(hex, ad), ...]); 16 hücreye kadar. 0–11. satırlarda 0–5 koyu → açık.
DUNYA = [
    ("Çimen", [
        ("4F8A3A", "çimen 0"), ("5E9B3F", "çimen 1"), ("6FAE45", "çimen 2"), ("82BE4E", "çimen 3"),
        ("9ACD5E", "çimen 4"), ("B5DB7A", "çimen 5"),
        ("64A03E", "arazi 0"), ("6CA543", "arazi 1"), ("73AB47", "arazi 2"), ("7BB04C", "arazi 3"),
        ("82B551", "arazi 4"), ("8ABB55", "arazi 5"), ("91C05A", "arazi 6"), ("99C55F", "arazi 7"),
        ("A0CB63", "arazi 8"), ("A8D068", "arazi 9")]),
    ("Yaprak", [
        ("2F6B3A", "yaprak 0"), ("3B7D41", "yaprak 1"), ("4A8F48", "yaprak 2"), ("5DA252", "yaprak 3"),
        ("73B45E", "yaprak 4"), ("8EC46F", "yaprak 5"),
        ("4F5D3F", "zeytin yaprağı 0"), ("637353", "zeytin yaprağı 1"), ("7A8A68", "zeytin yaprağı 2"),
        ("93A281", "zeytin yaprağı 3"), ("AEBB9D", "zeytin yaprağı 4"),
        ("3E6E5A", "kaktüs, agav 0"), ("5A8A72", "kaktüs, agav 1"), ("7AA88E", "kaktüs, agav 2"),
        ("A89A4E", "kuru yaprak 0"), ("C8B866", "kuru yaprak 1")]),
    ("Çam ve selvi", [
        ("1B3D2C", "çam 0"), ("234B34", "çam 1"), ("2C5A3C", "çam 2"), ("376A45", "çam 3"),
        ("44794F", "çam 4"), ("548A5B", "çam 5"),
        ("3E6A2A", "palmiye 0"), ("4E7E32", "palmiye 1"), ("62923C", "palmiye 2"), ("78A648", "palmiye 3"),
        ("92B85A", "palmiye 4")]),
    ("Gövde ve ahşap", [
        ("4A3022", "ahşap 0"), ("5C3D2A", "ahşap 1"), ("714C33", "ahşap 2"), ("8A5E3F", "ahşap 3"),
        ("A3744F", "ahşap 4"), ("BE8E64", "ahşap 5"),
        ("5A5650", "eski gri ahşap 0"), ("716C64", "eski gri ahşap 1"), ("8A847A", "eski gri ahşap 2"),
        ("A49E92", "eski gri ahşap 3"), ("BEB8AC", "eski gri ahşap 4"),
        ("4A2218", "kızıl ahşap 0"), ("62301E", "kızıl ahşap 1"), ("7C4028", "kızıl ahşap 2"),
        ("965232", "kızıl ahşap 3"), ("B06A44", "kızıl ahşap 4")]),
    ("Toprak ve yol", [
        ("6B4A33", "toprak 0"), ("80593C", "toprak 1"), ("977049", "toprak 2"), ("AE8758", "toprak 3"),
        ("C49F6E", "toprak 4"), ("D8B788", "toprak 5"),
        ("7A3A24", "kırmızı toprak 0"), ("94482C", "kırmızı toprak 1"), ("AE5A38", "kırmızı toprak 2"),
        ("C4704A", "kırmızı toprak 3"), ("D88A62", "kırmızı toprak 4")]),
    ("Kum", [
        ("C9A86E", "kum 0"), ("D6B77D", "kum 1"), ("E2C68E", "kum 2"), ("EBD3A1", "kum 3"),
        ("F2DFB6", "kum 4"), ("F8EBCD", "kum 5"),
        ("8A6A2E", "hasır, saman 0"), ("A8843C", "hasır, saman 1"), ("C4A050", "hasır, saman 2"),
        ("DBBB6C", "hasır, saman 3"), ("EDD48E", "hasır, saman 4"),
        ("E8B4A0", "kabuk pembe"), ("F2C8A0", "kabuk şeftali"), ("F4E4CC", "kabuk krem"),
        ("E6E2E8", "sedef"), ("9A7456", "kabuk benek")]),
    ("Kaya", [
        ("5A5A5E", "kaya 0"), ("6E6D70", "kaya 1"), ("838184", "kaya 2"), ("9A9796", "kaya 3"),
        ("B1ADA8", "kaya 4"), ("C8C3BB", "kaya 5"),
        ("8A7A5E", "kumtaşı 0"), ("A49276", "kumtaşı 1"), ("BCAA8C", "kumtaşı 2"),
        ("D0C0A2", "kumtaşı 3"), ("E2D4BA", "kumtaşı 4"),
        ("2E3034", "arduvaz 0"), ("3C4046", "arduvaz 1"), ("4C5158", "arduvaz 2"),
        ("5E646C", "arduvaz 3"), ("727982", "arduvaz 4")]),
    ("Duvar", [
        ("B9AE9C", "sıva 0"), ("CFC5B3", "sıva 1"), ("E0D8C6", "sıva 2"), ("EDE6D6", "sıva 3"),
        ("F6F1E5", "sıva 4"), ("FFFDF6", "sıva 5"),
        ("A8ACB0", "mermer 0"), ("C4C8CC", "mermer 1"), ("D8DBDE", "mermer 2"),
        ("E8EAEC", "mermer 3"), ("F6F7F8", "mermer 4"),
        ("C8B482", "eski sarı sıva 0"), ("D8C694", "eski sarı sıva 1"), ("E6D6A8", "eski sarı sıva 2"),
        ("EEE2BC", "eski sarı sıva 3"), ("F6EED2", "eski sarı sıva 4")]),
    ("Kiremit", [
        ("7E2F22", "kiremit 0"), ("96392A", "kiremit 1"), ("B04633", "kiremit 2"), ("C6573D", "kiremit 3"),
        ("D86C4C", "kiremit 4"), ("E5875F", "kiremit 5"),
        ("5E2A1E", "tuğla 0"), ("74362A", "tuğla 1"), ("8C4434", "tuğla 2"), ("A4543E", "tuğla 3"),
        ("B86A50", "tuğla 4"),
        ("9A4A22", "pişmiş toprak 0"), ("B45A2A", "pişmiş toprak 1"), ("CC6E36", "pişmiş toprak 2"),
        ("DE8648", "pişmiş toprak 3"), ("EAA066", "pişmiş toprak 4")]),
    ("Ege mavisi", [
        ("1F4E79", "Ege mavisi 0"), ("26609A", "Ege mavisi 1"), ("3274B5", "Ege mavisi 2"),
        ("4A8DCB", "Ege mavisi 3"), ("6FA9DB", "Ege mavisi 4"), ("9CC6E8", "Ege mavisi 5"),
        ("1E5A46", "Ege yeşili 0"), ("2A7058", "Ege yeşili 1"), ("3A8A6C", "Ege yeşili 2"),
        ("5AA486", "Ege yeşili 3"), ("86C0A6", "Ege yeşili 4"),
        ("1A6A72", "turkuaz boya 0"), ("22848C", "turkuaz boya 1"), ("32A0A6", "turkuaz boya 2"),
        ("5CBCBE", "turkuaz boya 3"), ("92D4D2", "turkuaz boya 4")]),
    ("Renkli sıva", [
        ("E3B04B", "hardal"), ("EFB48C", "şeftali"), ("E8A0A0", "pembe"), ("A9CBE0", "açık mavi"),
        ("A8D5B5", "nane"), ("C3AEDB", "lila"),
        ("C2902E", "hardal gölge"), ("D29470", "şeftali gölge"), ("C88080", "pembe gölge"),
        ("88AAC2", "açık mavi gölge"), ("88B898", "nane gölge"), ("A08EBE", "lila gölge"),
        ("CC7A50", "terrakota sıva"), ("F2DE8A", "açık sarı"), ("CCD8A0", "fıstık"), ("9AA8B8", "gri mavi")]),
    ("Metal ve cam", [
        ("1E1E22", "metal 0"), ("2E3238", "metal 1"), ("444A52", "metal 2"), ("5E6670", "metal 3"),
        ("7E8892", "metal 4"), ("A4ADB5", "metal 5"),
        ("8A4A2A", "bakır 0"), ("B4683A", "bakır 1"), ("D88E5A", "bakır 2"),
        ("8A6A22", "pirinç 0"), ("BC9634", "pirinç 1"), ("E2C25E", "pirinç 2"),
        ("9A5232", "pas"), ("1E3A52", "cam koyu"), ("3A6A86", "cam orta"), ("A8D0E0", "cam parıltı")]),
    ("Çiçek", [
        ("F5D33B", "sarı"), ("F29A3A", "turuncu"), ("E04B4B", "kırmızı"), ("F08DB3", "pembe"),
        ("9B6BD1", "mor"), ("FAF7F0", "beyaz"), ("6FA8E8", "mavi"),
        ("A08AD8", "lavanta"), ("D8338A", "begonvil"), ("A82030", "koyu kırmızı"), ("F8E88A", "açık sarı"),
        ("F6B88A", "şeftali"), ("F6C6D6", "açık pembe"), ("F2E8CE", "krem"),
        ("5A3A1E", "göbek kahve"), ("E8A030", "göbek turuncu")]),
    ("Kumaş ve boya", [
        ("C8372D", "kırmızı"), ("E8792F", "turuncu"), ("F2C230", "sarı"), ("3E9E5A", "yeşil"),
        ("2BA3A0", "turkuaz"), ("2F5FA8", "mavi"), ("7A4B9E", "mor"), ("F4F1EA", "beyaz"),
        ("2A2A2E", "siyah"),
        ("E07AA0", "pembe"), ("8ACB7A", "açık yeşil"), ("8CC0E8", "açık mavi"), ("22305E", "lacivert"),
        ("7A2030", "bordo"), ("6E4A30", "kahve"), ("8A8C90", "gri")]),
    ("Parlayan ışık", [
        ("FFD27A", "ışık 0"), ("FFC15A", "ışık 1"), ("FFE9A8", "ışık 2"), ("FF9A3C", "ışık 3"),
        ("FFF4D6", "ışık 4"),
        ("F0F6FF", "soğuk beyaz ışık"), ("FF4A3A", "fener kırmızı"), ("5AE07A", "fener yeşil"),
        ("7AC8FF", "mavi ışık"), ("FF7A2A", "ateş"), ("C83A14", "kor"), ("FF9AC8", "pembe ışık")]),
    ("Meyve ve sebze", [
        ("D8352A", "domates"), ("B8202A", "kırmızı elma"), ("8CC43E", "yeşil elma"), ("F08A1E", "portakal"),
        ("F6D83A", "limon"), ("F2D060", "muz"), ("5E2E6A", "üzüm"), ("3A1E40", "patlıcan"),
        ("2E6A2E", "karpuz kabuğu"), ("E8505A", "karpuz içi"), ("E8701E", "havuç"), ("3A8A2A", "yeşil biber"),
        ("A8D86A", "marul"), ("4A7A2A", "sap, yaprak"), ("B8783A", "ekmek kabuğu"), ("F2DCA0", "ekmek içi, peynir")]),
]


# ---------------------------------------------------------------- Palet_Karakter
# 0–5: Storky ile kuruldu (LeylekUret.py RENK adları bu hücrelere bakar; yer değiştirmez).
# Ten satırında sütun n ana ton, n + 8 aynı tonun gölgesi. Giysi açık satırında sütun, doygun satırdaki
# aynı sütunun açık hâli.
KARAKTER = [
    ("Leylek tüyü", [
        ("8E8A86", "tüy 0"), ("B3AEA8", "tüy 1"), ("CFCAC2", "tüy 2"), ("E4DFD7", "tüy 3"),
        ("F4F0E8", "tüy 4"), ("FFFDF8", "tüy 5"),
        ("B8A890", "krem tüy 0"), ("D2C2A6", "krem tüy 1"), ("E4D6BC", "krem tüy 2"),
        ("F0E6D2", "krem tüy 3"), ("FAF4E8", "krem tüy 4"),
        ("6E7076", "gri tüy 0"), ("8C8E94", "gri tüy 1"), ("A8AAB0", "gri tüy 2"),
        ("C4C6CA", "gri tüy 3"), ("DEDFE2", "gri tüy 4")]),
    ("Siyah tüy", [
        ("141416", "siyah 0"), ("1F1F23", "siyah 1"), ("2B2B31", "siyah 2"), ("3A3A42", "siyah 3"),
        ("4C4C56", "siyah 4"), ("62626E", "siyah 5")]),
    ("Gaga ve bacak", [
        ("8A2A16", "gaga 0"), ("B23A1E", "gaga 1"), ("CF4A26", "gaga 2"), ("E2602E", "gaga 3"),
        ("EE7A3C", "gaga 4"), ("F59A5A", "gaga 5")]),
    ("Göz", [
        ("121014", "bebek"), ("4A3324", "iris"), ("FAF8F2", "göz akı"), ("FFFFFF", "parıltı")]),
    ("Kumaş ve aksesuar", [
        ("1E2B55", "lacivert"), ("2E3F78", "lacivert açık"), ("B0242A", "kırmızı"), ("D23A3A", "kırmızı açık"),
        ("E8C547", "altın"), ("F4DC7A", "altın açık")]),
    ("Kundak", [
        ("C9B79A", "kundak koyu"), ("E3D5BC", "kundak"), ("F5ECDD", "kundak açık"), ("9FC7E8", "mavi kurdele"),
        ("F2A8B8", "pembe kurdele"), ("FFFFFF", "beyaz")]),
    ("İnsan teni", [
        ("F6D7C3", "ten 0 çok açık"), ("EFC3A4", "ten 1 açık"), ("E3AC86", "ten 2 açık buğday"),
        ("D49A6A", "ten 3 buğday"), ("BE8456", "ten 4 esmer"), ("A0663E", "ten 5 koyu esmer"),
        ("7E4C2E", "ten 6 koyu"), ("5A3420", "ten 7 çok koyu"),
        ("E2B9A2", "ten 0 gölge"), ("D9A585", "ten 1 gölge"), ("C98F6A", "ten 2 gölge"),
        ("B67D52", "ten 3 gölge"), ("9E6942", "ten 4 gölge"), ("7F4F2F", "ten 5 gölge"),
        ("623A22", "ten 6 gölge"), ("432617", "ten 7 gölge")]),
    ("Yüz", [
        ("D98C86", "dudak açık"), ("C2706A", "dudak"), ("8E4A42", "dudak koyu"), ("F0A9A0", "allık"),
        ("E08A84", "allık koyu"), ("7A2E2E", "ağız içi"), ("F7F3EA", "diş"),
        ("4A2E1E", "iris koyu kahve"), ("8A6A32", "iris ela"), ("4F7D4A", "iris yeşil"),
        ("4A7DB5", "iris mavi"), ("7D8790", "iris gri")]),
    ("Saç", [
        ("1C1A1A", "siyah"), ("3B2519", "koyu kahve"), ("5C3A24", "kahve"), ("7E5434", "açık kahve"),
        ("9C7448", "kumral"), ("C29A55", "koyu sarı"), ("DDB96A", "sarı"), ("EED9A0", "platin"),
        ("7A2E14", "kızıl koyu"), ("A8441E", "kızıl"), ("D0683A", "kızıl açık"),
        ("5E5E62", "kır koyu"), ("9A9A9E", "kır"), ("E6E4DF", "beyaz")]),
    ("Giysi doygun", [
        ("C23B33", "kırmızı"), ("E07A2E", "turuncu"), ("E8BE3A", "sarı"), ("3F8F4E", "yeşil"),
        ("6E7A3A", "zeytin yeşili"), ("2A9C9A", "turkuaz"), ("3A6FB8", "mavi"), ("24345E", "lacivert"),
        ("6E4A9A", "mor"), ("D9668F", "pembe"), ("7A2432", "bordo"), ("7A5236", "kahve"),
        ("A8955E", "haki"), ("6A6E74", "gri"), ("232327", "siyah"), ("F2EFE8", "beyaz")]),
    ("Giysi açık", [
        ("E88A80", "açık kırmızı"), ("F2B07A", "açık turuncu"), ("F5DD8A", "açık sarı"), ("9FCB98", "açık yeşil"),
        ("B4BA82", "açık zeytin"), ("8FD3CC", "açık turkuaz"), ("9DBDE6", "açık mavi"), ("6D7FA6", "açık lacivert"),
        ("B39BD3", "açık mor"), ("F2B3C8", "açık pembe"), ("B5636E", "açık bordo"), ("B08A68", "açık kahve"),
        ("D8CDA0", "açık haki"), ("B4B8BE", "açık gri"), ("4A4A50", "koyu gri (siyahın açığı)"),
        ("E2DED4", "kirli beyaz (beyazın gölgesi)")]),
    ("Kot, deri, aksesuar", [
        ("2E4466", "kot koyu"), ("4A6890", "kot"), ("7E9CC0", "kot açık"), ("3A2418", "deri koyu"),
        ("6A4024", "deri kahve"), ("A86A38", "deri taba"), ("2A2A2C", "kauçuk, taban"), ("C8A25E", "hasır koyu"),
        ("E6CC8C", "hasır açık"), ("E8DEC6", "kanvas"), ("F2C41E", "baret sarısı"), ("F07A1E", "iş turuncusu"),
        ("D9A93A", "altın"), ("F2D07A", "altın açık"), ("9EA4AC", "gümüş"), ("D2D6DC", "gümüş açık")]),
    ("Hayvan sıcak", [
        ("F2E6CC", "krem"), ("DCC6A0", "bej"), ("B8935F", "açık kahve"), ("8C6440", "kahve"),
        ("5C3E26", "koyu kahve"), ("8A4A26", "kestane (serçe)"), ("B4501E", "pas kızılı (horoz)"),
        ("E08A3C", "turuncu tekir"), ("F2B270", "açık turuncu"), ("F6D85A", "civciv sarısı"),
        ("FAEBA0", "açık sarı"), ("C88A4A", "karamel"), ("A0602E", "tarçın"), ("4A3424", "baykuş benek"),
        ("D2B080", "baykuş açık"), ("E89A6A", "ibibik turuncusu")]),
    ("Hayvan soğuk", [
        ("F7F6F2", "beyaz tüy"), ("DCDDDC", "açık gri (martı)"), ("A9ABAD", "gri"), ("74767A", "koyu gri (eşek)"),
        ("4C5058", "arduvaz"), ("1E2026", "kuzgun siyahı"), ("2A3450", "mavi siyah"), ("1F6A4A", "ördek başı yeşili"),
        ("3E8C6A", "yanardöner yeşil"), ("6E5A86", "güvercin moru"), ("8E9AB0", "güvercin grisi"),
        ("2A8FC8", "yalıçapkını mavisi"), ("4CC0C0", "turkuaz tüy"), ("1C3A30", "horoz kuyruğu"),
        ("C8C2BA", "açık burun (eşek)"), ("B8A8B0", "pembe gri")]),
    ("Gaga, ayak, boynuz, göz", [
        ("F2C230", "sarı gaga"), ("E8822A", "turuncu gaga, ayak"), ("C05A1E", "koyu turuncu"), ("3A3632", "koyu gaga"),
        ("8A8682", "gri gaga"), ("E8A0A0", "pembe deri, burun"), ("C06C74", "koyu pembe"), ("D0302A", "ibik"),
        ("9A1E1E", "ibik koyu"), ("D8C8A8", "boynuz"), ("7A6A58", "boynuz koyu"), ("2E2622", "toynak"),
        ("F2C02A", "hayvan gözü sarı"), ("E07820", "hayvan gözü turuncu"), ("8CC040", "kedi gözü yeşil"),
        ("D86A7A", "dil, ağız")]),
    ("Yedek", []),
]


# ---------------------------------------------------------------- Üretim
def _rgb(hx):
    return tuple(int(hx[i:i + 2], 16) / 255 for i in (0, 2, 4))


def _pikseller(tablo):
    px = [1.0, 0.0, 1.0, 1.0] * (256 * 256)
    for sat, (_, hucreler) in enumerate(tablo):
        assert len(hucreler) <= 16, "satır %d 16 hücreyi geçiyor" % sat
        for sut, (hx, _) in enumerate(hucreler):
            r, g, b = _rgb(hx)
            for yy in range(16):
                py = 255 - (sat * 16 + yy)
                i0 = (py * 256 + sut * 16) * 4
                px[i0:i0 + 64] = [r, g, b, 1.0] * 16
    return px


def _hucre(px, sat, sut):
    i = ((255 - (sat * 16 + 8)) * 256 + sut * 16 + 8) * 4
    return tuple(round(px[i + k] * 255) for k in range(3))


def _yaz(ad, tablo, zorla=False):
    yol = os.path.normpath(os.path.join(DOKU, ad + ".png"))
    yeni = _pikseller(tablo)
    degisen = []
    if os.path.exists(yol):
        eski_img = bpy.data.images.load(yol, check_existing=False)
        eski = list(eski_img.pixels)
        bpy.data.images.remove(eski_img)
        for sat in range(16):
            for sut in range(16):
                e = _hucre(eski, sat, sut)
                if e != (255, 0, 255) and e != _hucre(yeni, sat, sut):
                    degisen.append((sat, sut, "%02X%02X%02X" % e))
    if degisen and not zorla:
        print(ad, "YAZILMADI, dolu hücre değişiyor:", degisen)
        return False
    img = bpy.data.images.new("_palet_" + ad, 256, 256, alpha=False)
    img.pixels[:] = yeni
    img.filepath_raw = yol
    img.file_format = 'PNG'
    img.save()
    bpy.data.images.remove(img)
    dolu = sum(len(h) for _, h in tablo)
    print(ad, "yazıldı:", yol, "dolu hücre", dolu, "/ 256", "(değişen dolu hücre: %d)" % len(degisen))
    return True


def uret(zorla=False):
    a = _yaz("Palet_Dunya", DUNYA, zorla)
    b = _yaz("Palet_Karakter", KARAKTER, zorla)
    return a and b


def etiket_sayfasi(yol, hangi=("dunya", "karakter")):
    """Paletlerin etiketli HTML sayfasını yazar (hücre adı, satır ve sütun)."""
    def tablo_html(baslik, tablo):
        s = ['<h2>%s</h2><table><tr><th></th>' % baslik]
        s += ['<th>%d</th>' % c for c in range(16)] + ['</tr>']
        for sat, (aile, hucreler) in enumerate(tablo):
            s.append('<tr><th class="aile">%d · %s</th>' % (sat, aile))
            for sut in range(16):
                if sut < len(hucreler):
                    hx, ad = hucreler[sut]
                    r, g, b = (int(hx[i:i + 2], 16) for i in (0, 2, 4))
                    yazi = "#111" if (r * 299 + g * 587 + b * 114) / 1000 > 140 else "#fff"
                    s.append('<td style="background:#%s;color:%s"><b>%s</b><i>%s</i></td>' % (hx, yazi, ad, hx))
                else:
                    s.append('<td class="bos"></td>')
            s.append('</tr>')
        s.append('</table>')
        return "".join(s)
    html = ('<!DOCTYPE html><html lang="tr"><meta charset="utf-8"><title>Storky paletleri</title><style>'
            'body{font:12px system-ui,sans-serif;background:#f4f2ee;color:#222;margin:20px}'
            'h1{font-size:20px;margin:0 0 4px}h2{font-size:16px;margin:22px 0 6px}'
            'table{border-collapse:collapse}th{font-weight:600;padding:2px 6px;color:#555}'
            'th.aile{text-align:left;white-space:nowrap}'
            'td{width:74px;height:46px;border:1px solid #fff;vertical-align:bottom;padding:3px;line-height:1.15}'
            'td b{display:block;font-weight:600;font-size:11px}td i{font-style:normal;opacity:.75;font-size:10px}'
            'td.bos{background:repeating-linear-gradient(45deg,#e9e4de 0 4px,#f4f2ee 4px 8px)}'
            '</style><h1>Storky paletleri</h1>'
            '<p>Hücre yeri sabittir. Boş (taralı) hücreler dokuda magentadır. UV: u = (sütun × 16 + 8) / 256, '
            'v = 1 − (satır × 16 + 8) / 256.</p>'
            + (tablo_html("Palet_Dunya (çevre)", DUNYA) if "dunya" in hangi else "")
            + (tablo_html("Palet_Karakter (leylek, kuşlar, insanlar, hayvanlar)", KARAKTER) if "karakter" in hangi else "")
            + '</html>')
    with open(yol, "w", encoding="utf-8") as f:
        f.write(html)
    print("sayfa:", yol)
