using System.Collections;
using UnityEngine;

// Perde 2'nin sonu ve Perde 3 (docs/HIKAYE.md bölüm 11-12): Görev 8 "Dr. Genius", 9 "Hunters / The Big Delivery" ve final
public partial class GorevYonetici
{
    // Görev 8: altı nokta. Launch Tower → fener → Cliffside → fabrika. Sorular giderek zorlaşır
    static readonly MatematikParkuru.Soru[] sorular =
    {
        Soru(-2350f, 60f, 26f, 92f, "7 + 5 = ?", "12", "13", true),
        Soru(-2120f, 52f, 10f, 96f, "9 x 3 = ?", "24", "27", false),
        Soru(-1868f, 48f, 60f, 20f, "45 - 18 = ?", "33", "27", false),
        Soru(-2060f, 58f, 260f, 285f, "6 x 7 = ?", "42", "48", true),
        Soru(-2700f, 92f, 190f, 268f, "96 : 8 = ?", "14", "12", false),
        Soru(-3130f, 92f, 270f, 25f, "15 x 4 - 9 = ?", "51", "61", true),
    };

    static MatematikParkuru.Soru Soru(float x, float y, float z, float yon, string soru, string sol, string sag, bool dogruSolda) =>
        new MatematikParkuru.Soru { yer = new Vector3(x, y, z), yon = yon, soru = soru, sol = sol, sag = sag, dogruSolda = dogruSolda };

    // Görev 9: tekneler (KARARLAR; ilk dördü Yerlestirme.json'dakiler). Yanlardakiler dolanmayı zorlaştırır; w: yön
    static readonly Vector4[] tekneYerleri =
    {
        new Vector4(-975f, 0f, 60f, 160f), new Vector4(-330f, 0f, -10f, 20f), new Vector4(330f, 0f, 60f, 160f), new Vector4(1000f, 0f, -40f, 20f),
        new Vector4(-940f, 0f, 380f, 200f), new Vector4(-360f, 0f, -340f, 10f), new Vector4(300f, 0f, 400f, 190f), new Vector4(1010f, 0f, -380f, 340f),
        new Vector4(-1000f, 0f, -300f, 30f), new Vector4(-300f, 0f, 330f, 170f), new Vector4(360f, 0f, -320f, 0f), new Vector4(960f, 0f, 320f, 200f),
    };
    const float safakSuresi = 540f;

    // Görev 8 · müfettişin parkuru
    IEnumerator Gorev8()
    {
        LeylekNpc janice = Kisi("Janice01", "FabrikaJanice"), mufettis = Kisi("Mufettis01", "FabrikaMufettis");
        yield return KonusmayaGit(janice, "gorev.8.janice");
        yield return Konus(true, (janice, "m8.janice.1"), (null, "m8.storky.1"), (janice, "m8.janice.2"), (null, "m8.storky.2"), (janice, "m8.janice.3"));

        MatematikParkuru parkur = null;
        yield return Sayfalar("M8_Mufettis", () =>
        {
            GeciciSil();
            StorkyKoy("KuleStorky");
            parkur = new GameObject("Parkur").AddComponent<MatematikParkuru>();
            parkur.transform.SetParent(gecici, false);
            parkur.sorular = sorular;
            parkur.malzeme = halkaMalzemesi;
        });
        Basladi(8);
        parkur.gecildi = dogru => ekran.Altyazi("kisi.mufettis", dogru ? "m8.dogru." + Mathf.Min(parkur.Dogru, 3) : "m8.yanlis", 2.4f);

        float sure = 0f;
        while (!parkur.Bitti)
        {
            yield return null;
            if (parkur.Bitti) break;
            if (!Serbest) continue;
            if (!Yerde || sure > 0f) sure += Time.deltaTime;
            MatematikParkuru.Soru s = sorular[Mathf.Min(parkur.No, sorular.Length - 1)];
            HedefGoster("gorev.8.soru", s.yer, 0f, 0f, s.soru);
            ekran.SureVer(sure + parkur.Ceza);
            Vector3 ust = Vector3.up * (parkur.yaricap + 3.5f);
            // Uzaktan iki sayı üst üste biner
            bool yakin = (leylek.transform.position - s.yer).magnitude < 190f;
            ekran.DunyaYazisi(0, yakin ? parkur.Merkez(parkur.No, true) + ust : (Vector3?)null, s.sol);
            ekran.DunyaYazisi(1, yakin ? parkur.Merkez(parkur.No, false) + ust : (Vector3?)null, s.sag);
        }
        ekran.DunyaYazisi(0, null);
        ekran.DunyaYazisi(1, null);

        LeylekNpc patron = Kisi("Simone01", "FabrikaSimone");
        Kisi("Mufettis01", "FabrikaMufettis");
        bool kondu = false;
        StartCoroutine(Kronometre(() => kondu, v => ekran.SureVer(sure += v), parkur));
        yield return Konul(Yer("FabrikaOnu").position, "gorev.8.bitis");
        kondu = true;
        ekran.SureVer(null);
        ekran.Damgala("gorev.8.birinci");
        yield return new WaitForSeconds(1.8f);
        yield return KonusmayaGit(patron, "gorev.patron");
        yield return Konus(true, (null, "m8.storky.3"), (patron, "m8.simone.1"), (null, "m8.storky.4"));
        yield return Sayfalar("M8_Zarf", () => { GeciciSil(); });
        Tamamlandi(8);
    }

    IEnumerator Kronometre(System.Func<bool> bitti, System.Action<float> ekle, MatematikParkuru parkur)
    {
        float ceza = parkur.Ceza;
        ekle(ceza);
        while (!bitti())
        {
            if (Serbest) ekle(Time.deltaTime);
            yield return null;
        }
    }

    // Görev 9 · avcıların arasından son teslimat, şafakta dönüş, final
    IEnumerator Gorev9()
    {
        yield return FabrikayaGir();
        yield return KonusmayaGit(icSimone, "gorev.9.patron", () => IcMekanGecisi.Iceride);
        yield return Konus(true, new[]
        {
            new Diyalog.Satir(icSimone, null, "kisi.simone", "m9.simone.1", IcCekim(new Vector3(18.9f, 4.35f, -9.3f), new Vector3(20.75f, 3.75f, -10.4f), 34f)),
        });

        Kundak kundak = null;
        AvciHatti avcilar = null;
        void GeceKur()
        {
            if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
            GeciciSil();
            GunSaati.Gec(GunSaati.Vakit.Gece);
            model.kundak = false;
            StorkyKoy("KuleStorky");
            kundak = KundakKoy("KuleKundak2");
            avcilar = new GameObject("Avcilar").AddComponent<AvciHatti>();
            avcilar.transform.SetParent(gecici, false);
            avcilar.Kur(System.Array.Find(kaliplar, k => k != null && k.name == "AvciTekne01"), huzmeMalzemesi, tekneYerleri);
            avcilar.vuruldu = () => ekran.Damgala("gorev.9.bang");
        }
        yield return Sayfalar("M9_Ofis", GeceKur);
        Basladi(9);

        while (true)
        {
            yield return KundakAl(kundak, "gorev.kundakAl");
            float kalan = safakSuresi;
            dalga.etkin = true;
            gorevYazisi = "ipucu.avci";
            yaziBitis = Time.time + 14f;
            Coroutine sayac = StartCoroutine(GeriSay(() => kalan, v => kalan = v, 60f)), kenar = StartCoroutine(AvciKenari(avcilar));
            yield return Teslim("Kapi9", "gorev.9.teslim", "adres.9", () =>
            {
                StopCoroutine(sayac);
                StopCoroutine(kenar);
                ekran.SureVer(null);
                ekran.KenarVer(0f);
                Destroy(avcilar.gameObject);
            }, "gorev.teslim", () => kalan <= 0f);
            if (kalan > 0f) break;
            StopCoroutine(kenar);
            ekran.KenarVer(0f);
            yield return Kararma(GeceKur, "gorev.9.safak", "gorev.yeniden");
        }

        // Başkan kapıyı açar; Storky çatıda, şafak söker
        yield return Sayfalar("M9_Rosa", () =>
        {
            GeciciSil();
            dalga.Sifirla();
            GunSaati.Gec(GunSaati.Vakit.Safak);
            StorkyKoy("Cati9");
        });
        SahneyiBirak();
        ekran.Bildir("gorev.9.donusUst", "gorev.9.donusAd");
        yield return Donus("gorev.9.donus", false);

        yield return Sayfalar("Final", () =>
        {
            GeciciSil();
            GunSaati.Gec(GunSaati.Vakit.Gunduz);
            model.altinTuy = true;
            StorkyKoy("KuleStorky");
        });
        AdimaGec(hikayeBitti);
        ekran.Bildir("gorev.son.ust", "gorev.son.ad");
    }

    IEnumerator AvciKenari(AvciHatti a)
    {
        while (a != null)
        {
            ekran.KenarVer(Serbest && a.Tehlike > 0f ? 0.25f + 0.5f * a.Tehlike : 0f);
            yield return null;
        }
    }
}
