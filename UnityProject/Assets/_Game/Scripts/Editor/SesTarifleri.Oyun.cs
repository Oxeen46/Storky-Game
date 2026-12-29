using System;
using UnityEngine;

// Storky, su, menü ve gösterge seslerinin tarifleri (Oturum 52 listesi). Gürlük elle verilmez: her ses bir aileye girer, üretici düzeyi kulağa göre hesaplar.
public static partial class SesTarifleri
{
    // Kulağa gelen gürlük (dB): ne kadar sık duyulursa o kadar kısık
    const float fisilti = -37f, dokunus = -32f, eylem = -28f, olay = -24f, vurgu = -21f, dongude = -31f, yatak = -40f;

    // esit: çeşitler aynı gürlüğe getirilir; güç kademesi olan seslerde kapalıdır
    static void Yeni(SesAdi ad, int cesit, float sure, float gurluk, float perde, float ara, Func<int, SesSentezi, SesSentezi> kur, bool dongu = false, bool esit = true, float doygunluk = 1.2f) =>
        Hepsi[ad] = new Tarif { cesit = cesit, sure = sure, gurluk = gurluk, perde = perde, ara = ara, dongu = dongu, esit = esit, uret = (c, s) => kur(c, s).Bitir(0.9f, doygunluk, dongu) };

    // Ortak malzemeler
    static float[] Kat(float b, params float[] f) { for (int i = 0; i < f.Length; i++) f[i] *= b; return f; }
    static readonly float[] sondur3 = { 1f, 0.75f, 0.45f }, sondur4 = { 1f, 0.8f, 0.55f, 0.35f }, sondur5 = { 1f, 0.85f, 0.65f, 0.45f, 0.3f };
    static float[] Son(float sn, float[] oran) { var d = new float[oran.Length]; for (int i = 0; i < d.Length; i++) d[i] = sn * oran[i]; return d; }

    // Bez: uzun ve sık taneler. Kısa taneler kâğıt gibi çıtırdar
    static SesSentezi Bez(SesSentezi s, float bas, float sure, float f0, float f1, float tepe, float guc) =>
        s.Doku(bas, sure, t => Mathf.Lerp(f0, f1, t / sure), 0.75f, t => Tumsek(t, 0f, tepe, sure), 900f, new Vector2(0.012f, 0.04f), guc);

    // Hava: gövdeli, tizi olmayan esinti
    static SesSentezi Esinti(SesSentezi s, float bas, float sure, Func<float, float> f, float tepe, float guc) =>
        s.Doku(bas, sure, f, 0.8f, t => Tumsek(t, 0f, tepe, sure), 420f, new Vector2(0.025f, 0.07f), guc);

    // Tahta vuruşu: kuru ve gövdeli
    static SesSentezi Tak(SesSentezi s, float bas, float f, float sonum, float guc, float temas = 0.002f, float parlak = 3000f) =>
        s.Cisim(bas, new[] { f, f * 1.83f, f * 2.92f, f * 4.6f }, new[] { 1f, 0.7f, 0.35f, 0.12f }, Son(sonum, sondur4), temas, parlak, guc, 0.02f);

    // Takılıp kayan yüzey: menteşe, halat, zincir. Takılmalar sıklaşınca incelir
    static SesSentezi Gicirti(SesSentezi s, float bas, float sure, float b, float seyrek, float sik, float guc)
    {
        for (float t = 0f; t < sure; )
        {
            float yol = Tumsek(t, -0.05f, sure * 0.45f, sure * 1.02f);
            s.Cisim(bas + t, new[] { 430f * b, 760f * b, 1180f * b, 1720f * b }, new[] { 0.6f, 1f, 0.7f, 0.3f }, new[] { 0.016f, 0.014f, 0.01f, 0.006f }, 0.0014f, 2600f, guc * yol * s.Ara(0.55f, 1f), 0.015f);
            t += s.Ara(0.86f, 1.16f) / Mathf.Lerp(seyrek, sik, yol);
        }
        return s;
    }

    // Esneyen tahta ve halat: tut bırak. Aralıkları düzensiz ve seyrektir; düzenli olunca vızıltı gibi duyuluyor
    static SesSentezi Esneme(SesSentezi s, float bas, float sure, float f, float seyrek, float sik, float guc)
    {
        for (float t = 0f; t < sure; )
        {
            float yol = Tumsek(t, -0.04f, sure * 0.4f, sure * 1.02f), b = f * (1f + 0.12f * yol) * s.Ara(0.97f, 1.03f);
            s.Cisim(bas + t, new[] { b, b * 1.62f, b * 2.7f, b * 4.1f }, new[] { 0.9f, 1f, 0.6f, 0.25f }, new[] { 0.026f, 0.02f, 0.012f, 0.007f }, 0.0012f, 3000f, guc * (0.35f + 0.65f * yol) * s.Ara(0.3f, 1f), 0.05f);
            t += s.Ara(0.72f, 1.34f) / Mathf.Lerp(seyrek, sik, yol);
        }
        return s;
    }

    // Kâğıt ve karton hışırtısı
    static SesSentezi KagitSes(SesSentezi s, float bas, float sure, float f0, float f1, float tepe, float guc) => s
        .Doku(bas, sure, t => Mathf.Lerp(f0, f1, t / sure), 1.1f, t => Tumsek(t, 0f, tepe, sure), 300f, new Vector2(0.006f, 0.02f), guc)
        .Citirti(bas, sure * 0.8f, 40f * sure, new Vector2(800f, 2200f), 0.007f, t => Tumsek(t, 0f, tepe, sure), guc * 0.28f);

    static void Oyun()
    {
        Bacaklar();
        Govde();
        SuYeni();
        MenuYeni();
        Gostergeler();
    }

    // Adımlar: AdimSert ile aynı palet, altındaki zemin başka
    static void Bacaklar()
    {
        Yeni(SesAdi.AdimAhsap, 8, 0.15f, fisilti - 4f, 0.03f, 0.09f, (c, s) =>
        {
            float b = s.Ara(0.92f, 1.08f), uc = s.Ara(0.012f, 0.02f);
            return s.Cisim(0f, Kat(b, 145f, 230f, 360f, 550f), new[] { 0.5f, 0.9f, 1f, 0.35f }, new[] { 0.05f, 0.046f, 0.036f, 0.02f }, s.Ara(0.006f, 0.008f), 1100f, 0.6f, 0.08f)
                .Cisim(0.002f, Kat(b, 178f, 312f, 505f, 790f), new[] { 1f, 0.9f, 0.4f, 0.15f }, new[] { 0.075f, 0.062f, 0.035f, 0.02f }, 0.006f, 1300f, 0.7f, 0.04f)     // altı boş tahta
                .Cisim(uc, Kat(b, 230f, 360f, 560f), new[] { 0.6f, 1f, 0.4f }, new[] { 0.024f, 0.022f, 0.015f }, 0.005f, 1500f, s.Ara(0.25f, 0.4f), 0.1f)
                .Yuksek(95f).Alcak(1500f);
        });

        Yeni(SesAdi.AdimKum, 8, 0.17f, fisilti - 4f, 0.05f, 0.09f, (c, s) =>
        {
            float b = s.Ara(0.88f, 1.12f);
            Func<float, float> ezilme = t => Tumsek(t, 0f, 0.03f, 0.1f) + 0.55f * Tumsek(t, 0.055f, 0.085f, 0.165f);
            return s.Doku(0f, 0.165f, t => Mathf.Lerp(900f, 560f, t / 0.165f) * b, 0.8f, ezilme, 1100f, new Vector2(0.002f, 0.007f), 1f)
                .Citirti(0f, 0.15f, 26f, new Vector2(480f, 1300f), 0.005f, ezilme, 0.35f)
                .Cisim(0f, Kat(b, 140f, 215f, 330f), new[] { 0.7f, 1f, 0.6f }, new[] { 0.03f, 0.026f, 0.02f }, 0.014f, 500f, 0.1f, 0.1f)
                .Yuksek(170f).Alcak(1500f);
        });

        Yeni(SesAdi.AdimSu, 6, 0.26f, dokunus - 4f, 0.06f, 0.1f, (c, s) =>
        {
            float b = s.Ara(0.88f, 1.12f);
            s.Cisim(0f, Kat(b, 190f, 330f, 560f), new[] { 0.7f, 1f, 0.4f }, new[] { 0.045f, 0.04f, 0.024f }, 0.008f, 1300f, 0.55f, 0.1f);
            Esinti(s, 0f, 0.18f, t => Mathf.Lerp(950f, 520f, t / 0.18f) * b, 0.03f, 0.55f);
            for (int i = 0; i < 5; i++) Kabarcik(s, 0.025f + 0.032f * i + s.Ara(0f, 0.02f), s.Ara(300f, 680f) * b, s.Ara(0.02f, 0.036f), s.Ara(0.15f, 0.34f) * (1f - 0.13f * i));
            return s.Yuksek(120f).Alcak(1600f);
        });
    }

    // Storky'nin gövdesi, kanadı, gagası ve taşıdıkları
    static void Govde()
    {
        // İki kat büyük kundak: daha pes ve geniş vuruş, altında gerilen bez
        Yeni(SesAdi.AgirKanat, 4, 0.54f, eylem, 0.04f, 0.15f, (c, s) =>
        {
            float an = s.Ara(0.11f, 0.13f), b = s.Ara(0.72f, 0.86f);
            s.Doku(0f, 0.38f, t => 250f * b + 300f * Tumsek(t, -0.04f, an, 0.36f), 0.9f, t => Tumsek(t, 0f, an, 0.35f), 240f, new Vector2(0.02f, 0.06f), 0.85f)
                .Cisim(an - 0.016f, Kat(b, 118f, 182f, 275f, 410f), new[] { 0.9f, 1f, 0.8f, 0.3f }, new[] { 0.17f, 0.14f, 0.09f, 0.05f }, 0.018f, 700f, 0.85f, 0.08f);
            Gicirti(s, an + 0.05f, 0.16f, 0.5f * b, 40f, 85f, 0.13f);
            return Bez(s, an + 0.09f, 0.24f, 720f, 480f, 0.04f, 0.35f).Oda(0.1f, 0.022f).Yuksek(80f).Alcak(1500f);
        }, doygunluk: 1.5f);

        // Hızlanma: fren çırpışının daha düzenli, ileri iten hâli
        Yeni(SesAdi.ItmeKanat, 6, 0.22f, dokunus, 0.04f, 0.25f, (c, s) =>
        {
            float an = s.Ara(0.045f, 0.055f), b = s.Ara(1.05f, 1.22f);
            return s.Doku(0f, 0.15f, t => 290f * b + 330f * Tumsek(t, -0.02f, an, 0.14f), 0.9f, t => Tumsek(t, 0f, an, 0.14f), 400f, new Vector2(0.01f, 0.03f), 1f)
                .Cisim(an - 0.01f, Kat(b, 135f, 205f, 300f, 430f), new[] { 0.7f, 1f, 0.8f, 0.3f }, new[] { 0.06f, 0.055f, 0.04f, 0.024f }, 0.011f, 750f, 0.55f, 0.06f)
                .Doku(an + 0.03f, 0.1f, t => 640f, 1f, t => Tumsek(t, 0f, 0.02f, 0.09f), 260f, new Vector2(0.008f, 0.022f), 0.25f)
                .Oda(0.08f, 0.02f).Yuksek(100f).Alcak(1500f);
        }, doygunluk: 1.4f);

        // Açılan kanat: tek, yumuşak "fup"; arkasında kuyruk yok
        Yeni(SesAdi.KanatAcma, 3, 0.27f, dokunus, 0.03f, 0.3f, (c, s) =>
        {
            float b = s.Ara(0.94f, 1.08f);
            return Esinti(s, 0f, 0.2f, t => 240f * b + 380f * t / 0.1f, 0.095f, 0.8f)
                .Cisim(0.085f, Kat(b, 128f, 196f, 290f, 420f), new[] { 0.8f, 1f, 0.8f, 0.3f }, new[] { 0.1f, 0.085f, 0.055f, 0.03f }, 0.014f, 700f, 0.9f, 0.05f)
                .Oda(0.08f, 0.02f).Yuksek(90f).Alcak(1300f);
        }, doygunluk: 1.4f);

        Yeni(SesAdi.YatisKumas, 3, 0.26f, fisilti, 0.05f, 0.25f, (c, s) => Bez(s, 0f, 0.25f, 430f, 560f, 0.08f, 1f).Yuksek(160f).Alcak(1000f));

        // Takladan sonra yere serilen gövde: dolu uyku tulumu
        Yeni(SesAdi.Yigilma, 3, 0.52f, eylem, 0.04f, 0.4f, (c, s) =>
        {
            float b = s.Ara(0.92f, 1.08f);
            s.Cisim(0f, Kat(b, 98f, 152f, 240f, 380f), new[] { 0.8f, 1f, 0.9f, 0.4f }, new[] { 0.12f, 0.1f, 0.07f, 0.035f }, 0.02f, 700f, 1f, 0.06f)
                .Cisim(s.Ara(0.1f, 0.13f), Kat(b, 118f, 180f, 270f), new[] { 0.7f, 1f, 0.7f }, new[] { 0.08f, 0.07f, 0.045f }, 0.018f, 600f, 0.55f, 0.08f);
            return Bez(s, 0.03f, 0.42f, 800f, 460f, 0.12f, 0.75f).Yuksek(80f).Alcak(1400f);
        }, doygunluk: 1.4f);

        // Ceketini silkeleyen adam: iki kısa hışır
        Yeni(SesAdi.Toparlanma, 3, 0.56f, dokunus, 0.04f, 0.5f, (c, s) =>
        {
            // ceket silkeler gibi üç ayrı çırpış
            float ara = s.Ara(0.135f, 0.155f);
            for (int i = 0; i < 3; i++)
            {
                float g = 1f - 0.22f * i;
                Bez(s, i * ara, 0.15f, 700f - 60f * i, 430f, 0.028f, g);
                s.Cisim(i * ara + 0.012f, new[] { 190f, 300f, 450f }, new[] { 0.8f, 1f, 0.5f }, new[] { 0.03f, 0.026f, 0.018f }, 0.008f, 700f, 0.45f * g, 0.08f);
            }
            return s.Yuksek(140f).Alcak(1300f);
        });

        // Yaprak yığını: çok sayıda küçük, kuru parça; iki dalga
        Yeni(SesAdi.AgacHisirti, 4, 0.56f, dokunus, 0.05f, 0.25f, (c, s) =>
        {
            float iki = s.Ara(0.19f, 0.26f);
            Func<float, float> zarf = t => Tumsek(t, 0f, 0.07f, 0.3f) + 0.7f * Tumsek(t, iki, iki + 0.09f, 0.55f);
            return s.Citirti(0f, 0.53f, 85f, new Vector2(560f, 2000f), 0.007f, zarf, 1f)
                .Citirti(0f, 0.5f, 9f, new Vector2(330f, 620f), 0.016f, zarf, 1f)
                .Doku(0f, 0.55f, t => 950f, 0.7f, zarf, 420f, new Vector2(0.003f, 0.012f), 0.4f)
                .Yuksek(170f).Alcak(2300f);
        });

        Yeni(SesAdi.KarakterTemasi, 4, 0.2f, dokunus, 0.05f, 0.3f, (c, s) =>
        {
            float b = s.Ara(0.9f, 1.1f);
            s.Cisim(0f, Kat(b, 170f, 262f, 395f), new[] { 0.8f, 1f, 0.5f }, new[] { 0.06f, 0.05f, 0.03f }, 0.015f, 700f, 0.9f, 0.06f);
            return Bez(s, 0f, 0.17f, 640f, 460f, 0.03f, 0.6f).Yuksek(100f).Alcak(1300f);
        });

        // Leyleklerin selamı: iki tahta kaşık, hızlanıp yavaşlar
        // Klipte gaga saniyede 7,5 kez, sekiz kez kapanır; vuruşlar o aralıktadır (perde oynamaz ki aralık kaymasın)
        Yeni(SesAdi.GagaTakirdatma, 4, 1.1f, eylem, 0f, 0.4f, (c, s) =>
        {
            const int n = 8;
            float an = 0f, b = s.Ara(0.94f, 1.06f);
            for (int i = 0; i < n; i++)
            {
                float yol = i / (n - 1f), g = Mathf.Lerp(0.7f, 1f, Mathf.Sin(Mathf.PI * Mathf.Clamp01(yol * 1.1f))) * s.Ara(0.8f, 1.1f);
                s.Cisim(an, Kat(b * s.Ara(0.97f, 1.03f), 470f, 790f, 1240f, 1900f), new[] { 0.8f, 1f, 0.5f, 0.18f }, new[] { 0.03f, 0.024f, 0.014f, 0.007f }, 0.0018f, 3200f, g, 0.02f);
                an += 4f / 30f;
            }
            return s.Oda(0.12f, 0.022f).Yuksek(200f).Alcak(2700f);
        });

        // Klipte gaga tüye 1/3 sn arayla dört kez girer
        Yeni(SesAdi.TuyDuzeltme, 3, 1.3f, fisilti, 0f, 0.5f, (c, s) =>
        {
            for (int i = 0; i < 4; i++) Bez(s, i / 3f, 0.22f, s.Ara(480f, 580f), s.Ara(740f, 840f), 0.07f, s.Ara(0.65f, 0.95f));
            return s.Yuksek(180f).Alcak(1400f);
        });

        // Güç azaldı: omuza iki dokunuş, alarm değil
        Yeni(SesAdi.StaminaAz, 1, 0.28f, dokunus, 0f, 1f, (c, s) =>
        {
            Tak(s, 0f, 330f, 0.05f, 0.85f, 0.004f, 1600f);
            return Tak(s, 0.095f, 262f, 0.075f, 1f, 0.004f, 1500f).Oda(0.1f, 0.02f).Yuksek(130f).Alcak(1800f);
        });
        Yeni(SesAdi.StaminaDoldu, 1, 0.24f, fisilti, 0f, 1f, (c, s) => s.Tel(0f, G4, 0.13f, 0.9f, 900f).Oda(0.1f, 0.022f).Yuksek(140f).Alcak(900f));

        // Şişen yelken
        Yeni(SesAdi.TermikGiris, 2, 0.62f, dokunus, 0.03f, 3f, (c, s) => Esinti(s, 0f, 0.6f, t => 180f + 240f * Mathf.SmoothStep(0f, 1f, t / 0.3f), 0.2f, 1f)
            .Cisim(0.14f, new[] { 120f, 185f, 280f }, new[] { 0.7f, 1f, 0.6f }, new[] { 0.16f, 0.13f, 0.08f }, 0.03f, 450f, 0.5f, 0.05f).Yuksek(90f).Alcak(950f));

        // Kundak yere iner: önce bez, sonra yumuşak oturma
        Yeni(SesAdi.KundakBirak, 3, 0.5f, eylem, 0.03f, 0.2f, (c, s) =>
        {
            float b = s.Ara(0.94f, 1.07f), an = s.Ara(0.17f, 0.2f);
            Bez(s, 0f, 0.26f, 950f, 480f, 0.09f, 0.9f);
            s.Cisim(an, Kat(b, 128f, 196f, 296f, 430f), new[] { 0.8f, 1f, 0.7f, 0.25f }, new[] { 0.11f, 0.09f, 0.055f, 0.03f }, 0.02f, 600f, 1f, 0.05f);
            return Bez(s, an + 0.02f, 0.26f, 620f, 400f, 0.03f, 0.55f).Yuksek(100f).Alcak(1500f);
        });

        // Kundağın bezi uçuşta hafifçe çırpar (rüzgârın içinde, çok kısık)
        Yeni(SesAdi.KundakRuzgar, 1, 6f, -39f, 0f, 0f, (c, s) =>
        {
            // çırpışların aralığı ve gücü sürekli değişir, arada durulur
            Func<float, float> dalga = t => (0.12f + 0.88f * Mathf.Pow(0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * (4.5f * t + 0.8f * Dalga(t, 6f, 2, 0.1f) + 0.55f * Dalga(t, 6f, 5, 0.4f) + 0.3f * Dalga(t, 6f, 11, 0.7f))), 1.4f)) * (0.55f + 0.3f * Dalga(t, 6f, 2, 0.3f) + 0.15f * Dalga(t, 6f, 7, 0.6f));
            return s.Doku(0f, 6f, t => 360f + 80f * Dalga(t, 6f, 5, 0f), 0.7f, dalga, 260f, new Vector2(0.03f, 0.09f), 1f, true)
                .Doku(0f, 6f, t => 620f, 0.8f, t => dalga(t) * dalga(t), 220f, new Vector2(0.015f, 0.04f), 0.3f, true).Yuksek(150f, true).Alcak(900f, true);
        }, dongu: true);

        // Keçe şapka kafaya oturur
        Yeni(SesAdi.SapkaTak, 3, 0.22f, dokunus, 0.03f, 0.2f, (c, s) =>
        {
            float b = s.Ara(0.94f, 1.08f);
            return s.Egri(0.004f, t => b * (225f - 80f * Mathf.Clamp01(t / 0.07f)), 0.006f, 0.1f, 0.8f, 0.35f)
                .Cisim(0f, Kat(b, 240f, 380f, 600f), new[] { 1f, 0.8f, 0.3f }, new[] { 0.045f, 0.035f, 0.02f }, 0.009f, 1000f, 0.6f, 0.04f)
                .Doku(0f, 0.09f, t => 700f, 0.8f, t => Tumsek(t, 0f, 0.012f, 0.09f), 800f, new Vector2(0.008f, 0.02f), 0.4f).Yuksek(120f).Alcak(1600f);
        });
    }

    static void SuYeni()
    {
        // Battıktan sonra: iri kabarcıklar, araları açılır
        Yeni(SesAdi.Batma, 2, 1.4f, eylem, 0.04f, 0.5f, (c, s) =>
        {
            float an = 0f;
            for (int i = 0; i < 9; i++)
            {
                Kabarcik(s, an, s.Ara(170f, 330f) * (1f + 0.05f * i), s.Ara(0.05f, 0.085f), s.Ara(0.6f, 1f) * (1f - 0.075f * i));
                if (i % 2 == 0) Kabarcik(s, an + s.Ara(0.02f, 0.05f), s.Ara(380f, 540f), s.Ara(0.028f, 0.045f), 0.35f * (1f - 0.08f * i));
                an += Mathf.Lerp(0.07f, 0.23f, i / 8f) * s.Ara(0.85f, 1.15f);
            }
            return Esinti(s, 0f, 0.8f, t => 210f, 0.1f, 0.5f).Oda(0.18f, 0.04f).Yuksek(90f).Alcak(900f);
        });

        // Engel dalga: pes uğultu ve dolan su 2,7 sn boyunca kabarır, dalga doğrulunca taşar
        Yeni(SesAdi.DalgaYaklasma, 2, 3.6f, -26f, 0.02f, 0.4f, (c, s) =>
        {
            Func<float, float> kabar = t => t < 2.7f ? Mathf.Pow(10f, Mathf.Lerp(-18f, 0f, t / 2.7f) / 20f) * Mathf.Clamp01(t / 0.25f) : Mathf.Pow(1f - Mathf.SmoothStep(0f, 1f, (t - 2.7f) / 0.88f), 1.5f);
            return s.Gurultu(0f, 3.6f, t => Mathf.Lerp(120f, 270f, t / 2.7f), 0.7f, kabar, 1f, true)
                .Doku(0f, 3.6f, t => Mathf.Lerp(330f, 760f, t / 2.8f), 0.7f, t => kabar(t) * Mathf.Lerp(0.3f, 1f, t / 2.6f), 130f, new Vector2(0.03f, 0.12f), 1.1f)
                .Doku(2.3f, 1.25f, t => Mathf.Lerp(1050f, 600f, t), 0.7f, t => Tumsek(t, 0f, 0.42f, 1.2f), 200f, new Vector2(0.015f, 0.05f), 0.25f)
                .Yuksek(80f).Alcak(1050f);
        });

        Yeni(SesAdi.Kabarcik, 4, 0.75f, dokunus, 0.06f, 0.3f, (c, s) =>
        {
            float an = 0f;
            int n = 3 + c % 2;
            for (int i = 0; i < n; i++)
            {
                Kabarcik(s, an, s.Ara(190f, 340f), s.Ara(0.05f, 0.08f), s.Ara(0.7f, 1f));
                Kabarcik(s, an + s.Ara(0.03f, 0.06f), s.Ara(420f, 620f), s.Ara(0.022f, 0.035f), 0.3f);
                an += s.Ara(0.11f, 0.21f);
            }
            return s.Oda(0.12f, 0.03f).Yuksek(110f).Alcak(1300f);
        });

        // Balon sudan fırlar: iri kabarcık, dökülen su, lastiğin kısa gıcırtısı
        Yeni(SesAdi.SuFiskirma, 2, 1.15f, olay, 0.03f, 0.5f, (c, s) =>
        {
            s.Egri(0f, t => 140f + 290f * Mathf.Pow(Mathf.Clamp01(t / 0.16f), 1.5f), 0.02f, 0.17f, 0.9f, 0.3f);
            Esinti(s, 0.08f, 0.6f, t => Mathf.Lerp(1050f, 480f, t / 0.6f), 0.08f, 0.8f);
            Gicirti(s, 0.2f, 0.12f, 0.8f, 90f, 170f, 0.2f);
            for (int i = 0; i < 15; i++) Kabarcik(s, 0.17f + 0.8f * Mathf.Pow(i / 15f, 1.3f) + s.Ara(0f, 0.04f), s.Ara(330f, 860f), s.Ara(0.02f, 0.042f), s.Ara(0.1f, 0.28f) * (1f - 0.05f * i));
            return s.Oda(0.16f, 0.035f).Yuksek(80f).Alcak(1700f);
        }, doygunluk: 1.5f);
    }

    // Menü: masanın üstündeki kâğıt, dosya ve küçük eşya
    static void MenuYeni()
    {
        // Karton dosya açılır
        Yeni(SesAdi.MenuAcilis, 2, 0.3f, dokunus, 0.02f, 0.1f, (c, s) =>
        {
            KagitSes(s, 0f, 0.17f, 700f, 1700f, 0.09f, 0.7f);
            return s.Cisim(0.13f, new[] { 152f, 245f, 390f, 640f }, new[] { 0.9f, 1f, 0.5f, 0.2f }, new[] { 0.065f, 0.055f, 0.035f, 0.02f }, 0.007f, 1500f, 0.9f, 0.03f).Oda(0.1f, 0.02f).Yuksek(110f).Alcak(3000f);
        });
        Yeni(SesAdi.SekmeDegis, 3, 0.15f, -37f, 0.03f, 0.05f, (c, s) => KagitSes(s, 0f, 0.075f, 620f, 1300f, 0.04f, 0.6f)
            .Cisim(0.045f, new[] { 290f, 520f, 880f, 1450f }, new[] { 0.8f, 1f, 0.6f, 0.25f }, new[] { 0.035f, 0.028f, 0.018f, 0.01f }, 0.0045f, 2000f, 0.6f, 0.03f).Yuksek(200f).Alcak(2600f));
        // Lamba anahtarı: 0 kapanış (pes), 1 açılış
        Yeni(SesAdi.AyarAcKapa, 2, 0.1f, -37f, 0.015f, 0.05f, (c, s) =>
        {
            float b = c == 0 ? 0.76f : 1f;
            return s.Cisim(0f, Kat(b, 480f, 860f, 1500f), new[] { 0.8f, 1f, 0.4f }, new[] { 0.018f, 0.014f, 0.008f }, 0.003f, 2400f, 0.35f, 0.02f)
                .Cisim(0.018f, Kat(b, 250f, 480f, 860f, 1400f), new[] { 0.7f, 1f, 0.6f, 0.2f }, new[] { 0.035f, 0.03f, 0.018f, 0.009f }, 0.002f, 2800f, 1f, 0.02f).Yuksek(150f).Alcak(3200f);
        });
        Yeni(SesAdi.Yapilamaz, 2, 0.24f, dokunus, 0.02f, 0.2f, (c, s) =>
        {
            Tak(s, 0f, 196f, 0.055f, 1f, 0.006f, 1200f);
            return Tak(s, 0.088f, 185f, 0.065f, 0.8f, 0.006f, 1100f).Oda(0.1f, 0.02f).Yuksek(110f).Alcak(1400f);
        });
        // Raptiye mantar panoya girer
        Yeni(SesAdi.HaritaIsaret, 3, 0.18f, dokunus, 0.03f, 0.08f, (c, s) => s.Tik(0f, 1500f, 0.006f, 0.3f)
            .Cisim(0.006f, new[] { 238f, 365f, 560f, 900f }, new[] { 1f, 0.9f, 0.5f, 0.2f }, new[] { 0.055f, 0.045f, 0.028f, 0.014f }, 0.005f, 1600f, 1f, 0.03f).Yuksek(130f).Alcak(2400f));
        Yeni(SesAdi.PanoKagit, 3, 0.42f, eylem, 0.03f, 0.2f, (c, s) =>
        {
            s.Cisim(0f, new[] { 330f, 520f, 840f }, new[] { 0.8f, 1f, 0.5f }, new[] { 0.03f, 0.025f, 0.015f }, 0.003f, 2200f, 0.7f, 0.04f);
            KagitSes(s, 0.055f, 0.27f, 800f, 2100f, 0.13f, 0.9f);
            return s.Cisim(s.Ara(0.25f, 0.28f), new[] { 340f, 560f, 930f }, new[] { 0.8f, 1f, 0.5f }, new[] { 0.032f, 0.026f, 0.016f }, 0.004f, 2600f, 0.45f, 0.05f).Oda(0.1f, 0.02f).Yuksek(200f).Alcak(3200f);
        });
        // Uzakta kapanan çekmece
        Yeni(SesAdi.KayitYapildi, 1, 0.4f, fisilti, 0.01f, 1f, (c, s) => s
            .Doku(0f, 0.24f, t => 300f + 200f * t / 0.24f, 0.9f, t => Tumsek(t, 0f, 0.17f, 0.24f), 200f, new Vector2(0.01f, 0.03f), 0.6f)
            .Cisim(0.2f, new[] { 172f, 268f, 420f, 640f }, new[] { 1f, 0.9f, 0.5f, 0.2f }, new[] { 0.08f, 0.065f, 0.04f, 0.02f }, 0.008f, 900f, 1f, 0.02f).Oda(0.22f, 0.035f).Yuksek(110f).Alcak(950f));
    }

    static void Gostergeler()
    {
        // Listeye çizilen çizgi ve nokta
        Yeni(SesAdi.HedefYeni, 3, 0.28f, dokunus, 0.03f, 0.3f, (c, s) => s
            .Doku(0f, 0.18f, t => 820f + 500f * t / 0.18f, 1.2f, t => Tumsek(t, 0f, 0.05f, 0.18f) * (0.8f + 0.2f * Mathf.Sin(2f * Mathf.PI * 55f * t)), 900f, new Vector2(0.002f, 0.007f), 1.5f)
            .Cisim(0f, new[] { 260f, 430f, 720f }, new[] { 0.8f, 1f, 0.4f }, new[] { 0.028f, 0.024f, 0.014f }, 0.003f, 1800f, 0.2f, 0.04f)
            .Cisim(0.195f, new[] { 285f, 490f, 830f, 1350f }, new[] { 0.9f, 1f, 0.5f, 0.2f }, new[] { 0.036f, 0.03f, 0.018f, 0.01f }, 0.002f, 2600f, 0.4f, 0.03f).Yuksek(180f).Alcak(2800f));

        // İki hamlelik tik: kısa aşağı, uzun yukarı; sonunda tahta nota
        Yeni(SesAdi.HedefTamam, 3, 0.4f, eylem, 0.015f, 0.15f, (c, s) =>
        {
            s.Doku(0f, 0.06f, t => 900f - 3000f * t, 1.2f, t => Tumsek(t, 0f, 0.02f, 0.06f), 900f, new Vector2(0.002f, 0.007f), 0.8f)
                .Doku(0.075f, 0.12f, t => 720f + 6500f * t, 1.2f, t => Tumsek(t, 0f, 0.05f, 0.12f), 900f, new Vector2(0.002f, 0.007f), 1f);
            return Tak(s, 0.165f, C5, 0.13f, 0.8f, 0.002f, 2600f).Tel(0.167f, C5 / 2f, 0.14f, 0.35f, 1300f).Oda(0.13f, 0.024f).Yuksek(170f).Alcak(3000f);
        });

        // Daktilonun satır sonu: küçük zil ve kayan şaryo
        Yeni(SesAdi.SayimBasla, 1, 0.75f, olay, 0f, 0.3f, (c, s) =>
        {
            for (int i = 0; i < 9; i++) s.Cisim(0.05f + 0.02f * i, new[] { 420f, 760f, 1250f }, new[] { 0.9f, 1f, 0.4f }, new[] { 0.014f, 0.011f, 0.006f }, 0.0016f, 2800f, 0.3f * (0.6f + 0.05f * i), 0.04f);
            Tak(s, 0.24f, 210f, 0.07f, 0.8f, 0.004f, 1800f);
            return s.Zil(0f, 1318.5f, 0.6f, 0.5f).Tel(0f, G5 / 2f, 0.25f, 0.5f, 1800f).Oda(0.14f, 0.03f).Yuksek(130f).Alcak(4200f);
        });

        // Mutfak saati: kısa "drrn", tok durma
        Yeni(SesAdi.SureBitti, 1, 0.85f, olay, 0f, 0.5f, (c, s) =>
        {
            for (int i = 0; i < 9; i++) s.Cisim(0.04f * i, new[] { 1047f, 1052f, 1990f }, new[] { 0.9f, 0.5f, 0.25f }, new[] { 0.085f, 0.075f, 0.03f }, 0.0014f, 3500f, 0.55f * s.Ara(0.85f, 1f), 0.004f);
            for (int i = 0; i < 9; i++) s.Cisim(0.04f * i, new[] { 330f, 540f }, new[] { 1f, 0.7f }, new[] { 0.018f, 0.014f }, 0.002f, 1800f, 0.35f, 0.03f);
            Tak(s, 0.385f, 172f, 0.12f, 1.4f, 0.005f, 1500f);
            return s.Oda(0.16f, 0.03f).Yuksek(100f).Alcak(2600f);
        });

        // Hesap makinesi tuşu
        Yeni(SesAdi.PuanSayimi, 4, 0.05f, fisilti, 0.02f, 0.045f, (c, s) => s.Cisim(0f, new[] { 350f, 640f, 1080f, 1700f }, new[] { 0.9f, 1f, 0.5f, 0.2f }, new[] { 0.02f, 0.016f, 0.01f, 0.006f }, 0.0018f, 2800f, 1f, 0.03f).Yuksek(200f).Alcak(2600f));

        // Bronz, gümüş, altın: metal pul tahtaya konur
        Yeni(SesAdi.Madalya, 3, 0.8f, olay, 0f, 0.2f, (c, s) =>
        {
            float f = new[] { E5, G5, 1046.5f }[c];
            Tak(s, 0f, 200f, 0.06f, 0.8f, 0.004f, 1800f);
            Tak(s, 0.055f, 215f, 0.04f, 0.3f, 0.003f, 1800f);
            return s.Zil(0.01f, f, 0.5f, 0.6f).Tel(0.012f, f / 2f, 0.35f, 0.6f, 1800f).Oda(0.14f, 0.03f).Yuksek(130f).Alcak(3800f);
        });

        // Kâğıt fişek
        Yeni(SesAdi.Konfeti, 2, 0.62f, eylem, 0.03f, 0.3f, (c, s) => s
            .Cisim(0f, new[] { 190f, 330f, 520f, 900f }, new[] { 0.9f, 1f, 0.7f, 0.3f }, new[] { 0.05f, 0.055f, 0.04f, 0.02f }, 0.003f, 2500f, 0.8f, 0.04f)
            .Gurultu(0f, 0.06f, t => Mathf.Lerp(1100f, 500f, t / 0.06f), 0.7f, Vurus(0.001f, 0.04f), 0.6f)
            .Citirti(0.07f, 0.5f, 26f, new Vector2(700f, 1900f), 0.008f, t => Tumsek(t, 0f, 0.1f, 0.5f), 0.4f).Oda(0.14f, 0.026f).Yuksek(140f).Alcak(3000f));

        // Tekrar dene: marşın başı ağır ve pes, sonunda çalmayan zil
        Yeni(SesAdi.IsaretKayip, 1, 1.45f, olay, 0f, 0.5f, (c, s) =>
        {
            float[] nota = { G4, E4, C4 };
            for (int i = 0; i < 3; i++) s.Marimba(0.24f * i, nota[i], 0.26f + 0.1f * i, 0.6f).Tel(0.24f * i + 0.004f, nota[i] / 2f, 0.2f + 0.08f * i, 0.9f, 1100f);
            s.Cisim(0.98f, new[] { 310f, 690f, 1010f, 1650f }, new[] { 1f, 0.7f, 0.5f, 0.2f }, new[] { 0.04f, 0.03f, 0.028f, 0.014f }, 0.0025f, 2600f, 0.6f, 0.01f);
            return s.Oda(0.15f, 0.032f).Yuksek(95f).Alcak(2600f);
        });

        // Yaklaşan saat tıkı: gerilimi sıklığı verir
        Yeni(SesAdi.Gosterge, 3, 0.11f, eylem, 0.01f, 0.1f, (c, s) => Tak(s, 0f, 294f, 0.042f, 1f, 0.002f, 2200f).Oda(0.1f, 0.018f).Yuksek(150f).Alcak(2200f));

        // Masaya bırakılan ağır dosya, elle susturulan zil
        Yeni(SesAdi.Yakalandin, 1, 0.75f, olay, 0f, 0.5f, (c, s) =>
        {
            s.Masa(0f, 0.006f, 1700f, 1.6f);
            KagitSes(s, 0f, 0.13f, 1300f, 700f, 0.02f, 0.6f);
            s.Cisim(0.05f, new[] { 988f, 991f, 2380f }, new[] { 1f, 0.6f, 0.2f }, new[] { 0.075f, 0.07f, 0.03f }, 0.0012f, 4000f, 0.55f, 0.002f);
            return Tak(s, 0.125f, 225f, 0.05f, 0.5f, 0.006f, 1000f).Oda(0.2f, 0.034f).Yuksek(80f).Alcak(2800f);
        }, doygunluk: 1.6f);

        // Pikabın iğnesi kalkar
        Yeni(SesAdi.DersDur, 2, 0.34f, dokunus, 0f, 0.2f, (c, s) => s
            .Doku(0f, 0.17f, t => 620f + 1500f * t, 1.3f, t => Tumsek(t, 0f, 0.05f, 0.165f) * (0.55f + 0.45f * Mathf.Abs(Mathf.Sin(2f * Mathf.PI * 32f * t))), 900f, new Vector2(0.002f, 0.007f), 1.3f)
            .Egri(0f, t => 250f + 90f * Mathf.SmoothStep(0f, 1f, t / 0.12f), 0.012f, 0.1f, 0.22f, 0.4f)
            .Cisim(0.17f, new[] { 170f, 290f, 480f, 800f }, new[] { 0.9f, 1f, 0.5f, 0.2f }, new[] { 0.045f, 0.036f, 0.022f, 0.012f }, 0.004f, 1600f, 0.8f, 0.03f).Oda(0.1f, 0.022f).Yuksek(130f).Alcak(2000f));

        Yeni(SesAdi.HalkaBelirme, 1, 0.3f, fisilti, 0f, 0.5f, (c, s) => s.Tel(0f, E4, 0.2f, 0.9f, 1100f).Oda(0.12f, 0.024f).Yuksek(130f).Alcak(1300f));

        // Üçte bir, üçte iki, tamam: do mi sol (çeşit sırayla verilir)
        Yeni(SesAdi.Isabet, 3, 0.34f, dokunus, 0f, 0.1f, (c, s) => s.Marimba(0f, new[] { C4, E4, G4 }[c], 0.17f, 1f).Oda(0.12f, 0.024f).Yuksek(130f).Alcak(2400f));
    }
}
