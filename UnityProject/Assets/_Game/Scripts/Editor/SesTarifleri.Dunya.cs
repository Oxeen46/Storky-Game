using System;
using UnityEngine;

// Görev, mini oyun, çizgi roman ve dünya seslerinin tarifleri (Oturum 52 listesi). Yardımcılar SesTarifleri.Oyun.cs'dedir.
public static partial class SesTarifleri
{
    static void Dunya()
    {
        AnaGorevler();
        YanGorevler();
        MiniOyunlar();
        CizgiRoman();
        Kaynaklar();
    }

    // Kumaş patlaması olmadan mantar tabancası: Pat'ın gövdesi, istenen perdede
    static SesSentezi Tapa(SesSentezi s, float bas, float b, float guc) => s
        .Cisim(bas, Kat(b, 175f, 430f, 610f, 1240f, 2100f), new[] { 0.9f, 1f, 0.8f, 0.35f, 0.15f }, new[] { 0.06f, 0.08f, 0.06f, 0.03f, 0.014f }, 0.0014f, 4500f, guc, 0.04f)
        .Gurultu(bas, 0.05f, t => Mathf.Lerp(1500f, 600f, t / 0.05f), 0.7f, Vurus(0.0008f, 0.03f), guc * 0.55f);

    // Titreyen motor: üçgen dalga, üstüne düzenli titreme
    static SesSentezi Vizilti(SesSentezi s, float sure, Func<float, float> f, Func<float, float> titreme, Func<float, float> guc)
    {
        double faz = 0, tit = 0;
        for (int i = 0; i < sure * SesSentezi.Hiz && i < s.x.Length; i++)
        {
            float t = i / (float)SesSentezi.Hiz;
            faz += f(t) / SesSentezi.Hiz;
            tit += titreme(t) / SesSentezi.Hiz;
            float a = 2f * Mathf.PI * (float)(faz % 1.0), u = 2f / Mathf.PI * Mathf.Asin(Mathf.Sin(a));
            s.x[i] += (u + 0.5f * Mathf.Sin(2f * a + 0.5f) + 0.22f * Mathf.Sin(3f * a)) * (0.62f + 0.38f * Mathf.Sin(2f * Mathf.PI * (float)(tit % 1.0))) * guc(t);
        }
        return s;
    }

    // Kule çanı: pes kök, birbirine yakın çift tınılar
    static SesSentezi Can(SesSentezi s, float f, float sonum) => s
        .Cisim(0f, new[] { f, f * 1.004f, f * 1.19f, f * 2.01f, f * 2.98f, f * 4.1f }, new[] { 1f, 0.6f, 0.55f, 0.6f, 0.28f, 0.1f }, new[] { sonum, sonum * 0.9f, sonum * 0.6f, sonum * 0.45f, sonum * 0.25f, sonum * 0.12f }, 0.004f, 2200f, 1f, 0.0005f)
        .Oda(0.28f, 0.055f).Yuksek(110f).Alcak(1700f);

    static void AnaGorevler()
    {
        // Döşemede kayan zarf
        Yeni(SesAdi.MektupKay, 2, 0.42f, eylem, 0.03f, 0.3f, (c, s) =>
        {
            KagitSes(s, 0f, 0.29f, 1150f, 540f, 0.05f, 1f);
            return s.Cisim(0.27f, new[] { 300f, 480f, 800f }, new[] { 0.8f, 1f, 0.5f }, new[] { 0.035f, 0.028f, 0.016f }, 0.004f, 2200f, 0.5f, 0.04f).Oda(0.1f, 0.022f).Yuksek(190f).Alcak(2100f);
        });
        // İri lamba anahtarı
        Yeni(SesAdi.IsikAc, 3, 0.2f, eylem, 0.03f, 0.08f, (c, s) => s
            .Cisim(0f, new[] { 380f, 700f, 1250f }, new[] { 0.8f, 1f, 0.45f }, new[] { 0.022f, 0.018f, 0.01f }, 0.0016f, 3200f, 0.55f, 0.03f)
            .Cisim(0.022f, new[] { 210f, 385f, 690f, 1150f }, new[] { 0.8f, 1f, 0.7f, 0.25f }, new[] { 0.055f, 0.045f, 0.028f, 0.014f }, 0.0022f, 2800f, 1f, 0.03f).Oda(0.14f, 0.024f).Yuksek(130f).Alcak(3000f));
        Yeni(SesAdi.HamakGicirti, 3, 0.8f, dokunus, 0.04f, 0.6f, (c, s) => Gicirti(s, 0f, 0.7f, 0.62f * s.Ara(0.94f, 1.06f), 24f, 62f, 0.9f).Oda(0.1f, 0.024f).Yuksek(130f).Alcak(1500f));
        Yeni(SesAdi.FenerTitreme, 4, 0.05f, eylem, 0.04f, 0.06f, (c, s) => s.Cisim(0f, new[] { 520f, 1080f, 1680f }, new[] { 0.6f, 1f, 0.5f }, new[] { 0.018f, 0.014f, 0.008f }, 0.0014f, 3500f, 1f, 0.04f).Yuksek(260f).Alcak(3000f));
        Yeni(SesAdi.FenerTarama, 1, 4.6f, dongude, 0f, 0f, (c, s) => Vizilti(s, 4.6f, t => 460f / 4.6f, t => 23f / 4.6f, t => 0.55f + 0.12f * Dalga(t, 4.6f, 2, 0f))
            .Doku(0f, 4.6f, t => 300f + 70f * Dalga(t, 4.6f, 2, 0.2f), 0.7f, t => 0.8f + 0.2f * Dalga(t, 4.6f, 3, 0.1f), 200f, new Vector2(0.03f, 0.1f), 0.9f, true).Yuksek(90f, true).Alcak(420f, true), dongu: true);
        Yeni(SesAdi.DepoKoli, 3, 0.34f, eylem, 0.04f, 0.2f, (c, s) =>
        {
            float b = s.Ara(0.93f, 1.08f);
            s.Cisim(0f, Kat(b, 132f, 205f, 318f, 500f), new[] { 0.9f, 1f, 0.7f, 0.3f }, new[] { 0.09f, 0.075f, 0.05f, 0.026f }, 0.01f, 1100f, 1f, 0.05f);
            return KagitSes(s, 0.01f, 0.24f, 900f, 520f, 0.04f, 0.6f).Oda(0.12f, 0.024f).Yuksek(130f).Alcak(1900f);
        }, doygunluk: 2.6f);
        // Büyük, pes hava kütlesi: iki ağır dalga, ıslık yok
        Yeni(SesAdi.FirtinaRuzgari, 1, 14f, -33f, 0f, 0f, (c, s) => s
            .DonguGurultusu(t => 170f + 60f * Dalga(t, 14f, 2, 0f), 0.6f, t => 0.7f + 0.3f * Dalga(t, 14f, 2, 0.05f), 1f)
            .Doku(0f, 14f, t => 340f + 110f * Dalga(t, 14f, 2, 0.1f), 0.6f, t => 0.65f + 0.35f * Dalga(t, 14f, 2, 0.12f), 30f, new Vector2(0.12f, 0.5f), 0.9f, true)
            .Doku(0f, 14f, t => 520f, 0.7f, t => 0.5f + 0.5f * Dalga(t, 14f, 3, 0.4f), 20f, new Vector2(0.1f, 0.35f), 0.35f, true).Yuksek(75f, true).Alcak(1000f, true), dongu: true);

        // Metal kutu: tık, gaz
        Yeni(SesAdi.FizzAc, 2, 0.95f, eylem, 0.02f, 0.3f, (c, s) => s
            .Cisim(0f, new[] { 540f, 1180f, 1900f }, new[] { 0.7f, 1f, 0.4f }, new[] { 0.03f, 0.024f, 0.012f }, 0.0014f, 4000f, 0.9f, 0.03f)
            .Doku(0.03f, 0.85f, t => Mathf.Lerp(1750f, 950f, t / 0.6f), 0.7f, t => Tumsek(t, 0f, 0.03f, 0.8f) * Mathf.Exp(-2.2f * t), 1500f, new Vector2(0.003f, 0.012f), 1f)
            .Citirti(0.25f, 0.55f, 18f, new Vector2(900f, 2100f), 0.006f, t => 1f - t / 0.55f, 0.14f).Oda(0.08f, 0.02f).Yuksek(260f).Alcak(2300f));
        Yeni(SesAdi.Yutkunma, 3, 0.36f, dokunus, 0.04f, 0.3f, (c, s) =>
        {
            // iki kuru gırtlak tıkı, arada kısa bir inme; kabarcık gibi yükselmez
            float b = s.Ara(0.92f, 1.08f);
            return s.Cisim(0f, Kat(b, 230f, 390f, 640f), new[] { 1f, 0.9f, 0.4f }, new[] { 0.03f, 0.024f, 0.014f }, 0.003f, 1500f, 0.9f, 0.04f)
                .Egri(0.05f, t => b * (205f - 85f * Mathf.SmoothStep(0f, 1f, t / 0.1f)), 0.015f, 0.12f, 0.75f, 0.6f)
                .Doku(0.05f, 0.13f, t => 420f, 1f, t => Tumsek(t, 0f, 0.04f, 0.125f), 500f, new Vector2(0.006f, 0.018f), 0.5f)
                .Cisim(0.185f, Kat(b, 180f, 310f, 520f), new[] { 1f, 0.8f, 0.35f }, new[] { 0.04f, 0.03f, 0.016f }, 0.004f, 1200f, 0.75f, 0.04f).Oda(0.06f, 0.018f).Yuksek(130f).Alcak(1700f);
        });

        // Eski buzdolabı: çalışır, sürer, fişi çekilir
        Yeni(SesAdi.EnerjiBasla, 1, 1f, olay, 0f, 0.5f, (c, s) => Vizilti(s, 1f, t => 70f + 70f * Mathf.SmoothStep(0f, 1f, t / 0.75f), t => 11f + 13f * t, t => Mathf.Clamp01(t / 0.05f) * (1f - Mathf.SmoothStep(0f, 1f, (t - 0.72f) / 0.28f)))
            .Cisim(0f, new[] { 190f, 330f, 620f }, new[] { 1f, 0.9f, 0.4f }, new[] { 0.06f, 0.05f, 0.025f }, 0.004f, 1800f, 1.2f, 0.03f).Yuksek(90f).Alcak(1300f));
        Yeni(SesAdi.EnerjiDongu, 1, 4f, -35f, 0f, 0f, (c, s) => Vizilti(s, 4f, t => 140f, t => 24f, t => 1f + 0.15f * Dalga(t, 4f, 3, 0f)).Yuksek(110f, true).Alcak(800f, true), dongu: true);
        Yeni(SesAdi.EnerjiBitti, 1, 0.9f, olay, 0f, 0.5f, (c, s) => Vizilti(s, 0.85f, t => 145f * Mathf.Pow(0.36f, t / 0.75f), t => 24f * Mathf.Pow(0.18f, t / 0.75f), t => Mathf.Clamp01(t / 0.01f) * Mathf.Pow(1f - Mathf.Clamp01(t / 0.84f), 0.6f)).Yuksek(80f).Alcak(1200f));

        Yeni(SesAdi.SaatVurusu, 1, 2.6f, olay, 0f, 0.8f, (c, s) => Can(s, 220f, 1.9f));

        // Boru postası: hava basılır, kutu fırlar
        Yeni(SesAdi.BacaFirlat, 4, 0.46f, olay, 0.04f, 0.1f, (c, s) =>
        {
            float b = s.Ara(0.88f, 1.06f);
            Tapa(s, 0.02f, 0.72f * b, 1f).Egri(0.02f, t => b * (175f - 75f * Mathf.Clamp01(t / 0.18f)), 0.008f, 0.22f, 0.9f, 0.5f);
            return Esinti(s, 0f, 0.36f, t => Mathf.Lerp(620f, 260f, t / 0.3f), 0.05f, 0.8f).Oda(0.24f, 0.035f).Yuksek(80f).Alcak(2200f);
        }, doygunluk: 1.6f);
        // Birden gerilen çarşaf
        Yeni(SesAdi.ParasutAcil, 3, 0.46f, eylem, 0.04f, 0.2f, (c, s) =>
        {
            float b = s.Ara(0.92f, 1.1f);
            Bez(s, 0f, 0.16f, 420f, 1050f, 0.07f, 1f).Cisim(0.062f, Kat(b, 118f, 162f, 248f, 390f), new[] { 0.8f, 1f, 0.8f, 0.4f }, new[] { 0.13f, 0.11f, 0.07f, 0.035f }, 0.01f, 900f, 1.1f, 0.05f);
            return Bez(s, 0.1f, 0.32f, 780f, 430f, 0.03f, 0.55f).Yuksek(100f).Alcak(1700f);
        }, doygunluk: 1.4f);
        // Makaradan boşalan ip, sonunda düğüm
        Yeni(SesAdi.IpCek, 3, 0.3f, eylem, 0.03f, 0.1f, (c, s) =>
        {
            for (int i = 0; i < 7; i++) s.Cisim(0.023f * i, Kat(1f + 0.04f * i, 360f, 620f, 980f), new[] { 0.8f, 1f, 0.4f }, new[] { 0.016f, 0.013f, 0.008f }, 0.002f, 2200f, 0.4f + 0.05f * i, 0.05f);
            Bez(s, 0f, 0.18f, 600f, 900f, 0.1f, 0.5f);
            return Tak(s, 0.17f, 240f, 0.06f, 1f, 0.005f, 1500f).Yuksek(140f).Alcak(2200f);
        });
        // Trampolinin yumuşak kardeşi
        Yeni(SesAdi.AgaDusus, 3, 0.56f, eylem, 0.04f, 0.2f, (c, s) =>
        {
            float b = s.Ara(0.93f, 1.08f);
            s.Egri(0f, t => b * (112f + 85f * Mathf.SmoothStep(0f, 1f, t / 0.22f) + 10f * Mathf.Sin(2f * Mathf.PI * 9f * t)), 0.012f, 0.34f, 1f, 0.7f)
                .Cisim(0f, Kat(b, 150f, 240f, 380f), new[] { 1f, 0.9f, 0.4f }, new[] { 0.07f, 0.055f, 0.03f }, 0.014f, 900f, 0.8f, 0.05f);
            return Gicirti(s, 0.1f, 0.3f, 0.6f, 40f, 90f, 0.22f).Oda(0.1f, 0.024f).Yuksek(95f).Alcak(1500f);
        });

        // Müfettişin kalemi: 0 doğru (tik), 1 yanlış (uzun çizik), 2 doğru
        Yeni(SesAdi.MufettisKalem, 3, 0.34f, dokunus, 0.02f, 0.2f, (c, s) => c == 1
            ? s.Doku(0f, 0.27f, t => 900f - 900f * t, 1.2f, t => Tumsek(t, 0f, 0.05f, 0.27f) * (0.75f + 0.25f * Mathf.Sin(2f * Mathf.PI * 44f * t)), 900f, new Vector2(0.002f, 0.007f), 1f).Cisim(0.26f, new[] { 270f, 440f, 700f }, new[] { 1f, 0.8f, 0.3f }, new[] { 0.04f, 0.03f, 0.016f }, 0.003f, 1600f, 0.6f, 0.03f).Yuksek(180f).Alcak(2200f)
            : s.Doku(0f, 0.055f, t => 880f - 3000f * t, 1.2f, t => Tumsek(t, 0f, 0.02f, 0.055f), 900f, new Vector2(0.002f, 0.007f), 0.8f).Doku(0.07f, 0.1f, t => 700f + 6000f * t, 1.2f, t => Tumsek(t, 0f, 0.045f, 0.1f), 900f, new Vector2(0.002f, 0.007f), 1f).Yuksek(180f).Alcak(2400f));
        // Önüne itilen sınav kâğıdı
        Yeni(SesAdi.SoruGeldi, 2, 0.36f, dokunus, 0.02f, 0.2f, (c, s) =>
        {
            KagitSes(s, 0f, 0.21f, 700f, 1500f, 0.12f, 0.9f);
            return Tak(s, 0.19f, 225f, 0.055f, 0.7f, 0.004f, 1800f).Oda(0.1f, 0.022f).Yuksek(150f).Alcak(2600f);
        });

        // Ağır şalter ve gelen uğultu
        Yeni(SesAdi.ProjektorAc, 2, 0.75f, olay, 0.02f, 0.3f, (c, s) =>
        {
            s.Cisim(0f, new[] { 190f, 340f, 465f, 820f, 1300f }, new[] { 1f, 0.8f, 0.9f, 0.5f, 0.2f }, new[] { 0.13f, 0.1f, 0.09f, 0.05f, 0.025f }, 0.0025f, 3000f, 1.2f, 0.03f)
                .Cisim(0.045f, new[] { 260f, 520f, 900f }, new[] { 1f, 0.8f, 0.4f }, new[] { 0.05f, 0.04f, 0.02f }, 0.003f, 2500f, 0.5f, 0.03f);
            Vizilti(s, 0.72f, t => 110f, t => 6f, t => 0.32f * Mathf.SmoothStep(0f, 1f, (t - 0.05f) / 0.12f) * (1f - Mathf.SmoothStep(0f, 1f, (t - 0.42f) / 0.3f)));
            return s.Oda(0.24f, 0.036f).Yuksek(90f).Alcak(2400f);
        }, doygunluk: 1.5f);
        // Mantar tabancası ve denizden dönen yankısı
        Yeni(SesAdi.AvciAtis, 3, 0.95f, vurgu, 0.03f, 0.4f, (c, s) =>
        {
            Tapa(s, 0f, 0.62f * s.Ara(0.95f, 1.06f), 1f).Egri(0f, t => 150f - 60f * Mathf.Clamp01(t / 0.12f), 0.004f, 0.2f, 0.9f, 0.4f);
            s.Cisim(0.23f, new[] { 105f, 230f, 340f }, new[] { 1f, 0.8f, 0.5f }, new[] { 0.16f, 0.12f, 0.08f }, 0.02f, 500f, 0.26f, 0.05f).Cisim(0.46f, new[] { 105f, 230f }, new[] { 1f, 0.7f }, new[] { 0.18f, 0.13f }, 0.03f, 400f, 0.12f, 0.05f);
            return s.Oda(0.22f, 0.045f).Yuksek(75f).Alcak(1900f);
        }, doygunluk: 1.7f);
    }

    static void YanGorevler()
    {
        // Gevşek çerçevede titreyen cam: vuruşlar seyrekleşir
        Yeni(SesAdi.CamTitremesi, 4, 0.66f, eylem, 0.03f, 0.2f, (c, s) =>
        {
            // gevşek cam çerçevesinde zıplar: aralıklar giderek kısalır, vuruşlar düzensizdir
            float b = s.Ara(0.93f, 1.07f), ara = 0.085f;
            for (float t = 0f; t < 0.52f; t += ara * s.Ara(0.7f, 1.3f), ara = Mathf.Max(0.022f, ara * 0.84f))
            {
                float g = Mathf.Pow(1f - t / 0.56f, 1.1f) * s.Ara(0.5f, 1f);
                s.Cisim(t, Kat(b * s.Ara(0.985f, 1.015f), 740f, 1190f, 1730f, 2480f), new[] { 0.8f, 1f, 0.45f, 0.15f }, new[] { 0.05f, 0.042f, 0.026f, 0.012f }, 0.0009f, 3600f, g, 0.01f)
                    .Cisim(t, Kat(b, 210f, 340f), new[] { 1f, 0.7f }, new[] { 0.03f, 0.022f }, 0.003f, 900f, 0.6f * g, 0.05f);
            }
            return s.Oda(0.1f, 0.022f).Yuksek(170f).Alcak(2600f);
        });
        Yeni(SesAdi.PerdeAc, 2, 0.5f, eylem, 0.03f, 0.3f, (c, s) =>
        {
            // halkalar çubukta art arda takılır, altında bez
            Bez(s, 0f, 0.44f, 480f, 700f, 0.2f, 0.45f);
            for (int i = 0; i < 9; i++)
            {
                float an = 0.02f + 0.38f * Mathf.Pow(i / 8f, 0.8f) + s.Ara(-0.008f, 0.008f);
                s.Cisim(Mathf.Max(0f, an), new[] { 560f, 930f, 1480f, 2150f }, new[] { 0.9f, 1f, 0.4f, 0.15f }, new[] { 0.02f, 0.017f, 0.01f, 0.006f }, 0.0014f, 3000f, (i == 8 ? 0.95f : 0.6f) * s.Ara(0.7f, 1f), 0.06f);
            }
            return s.Oda(0.1f, 0.022f).Yuksek(150f).Alcak(2400f);
        });
        // Telaşla karıştırılan mektup destesi: çırpışlar uzaklaşırken seyrekleşir
        Yeni(SesAdi.GuvercinKacis, 3, 0.95f, eylem, 0.04f, 0.4f, (c, s) =>
        {
            float an = 0f;
            for (int i = 0; i < 10; i++)
            {
                float g = Mathf.Pow(1f - i / 11f, 0.8f), b = s.Ara(1.25f, 1.5f);
                s.Doku(an, 0.09f, t => 340f * b, 0.9f, t => Tumsek(t, 0f, 0.028f, 0.085f), 500f, new Vector2(0.008f, 0.022f), 0.95f * g)
                    .Cisim(an + 0.018f, Kat(b, 170f, 265f, 400f), new[] { 0.7f, 1f, 0.6f }, new[] { 0.034f, 0.03f, 0.02f }, 0.009f, 900f, 0.5f * g, 0.08f);
                an += Mathf.Lerp(0.058f, 0.11f, i / 9f) * s.Ara(0.9f, 1.1f);
            }
            return s.Oda(0.08f, 0.02f).Yuksek(170f).Alcak(1900f);
        }, doygunluk: 2.2f);

        // Tablo duvara oturur
        Yeni(SesAdi.CerceveOtur, 1, 0.34f, eylem, 0f, 0.3f, (c, s) =>
        {
            Tak(s, 0f, 210f, 0.09f, 1f, 0.004f, 1800f);
            return Tak(s, 0.052f, 236f, 0.075f, 0.6f, 0.004f, 1800f).Oda(0.16f, 0.028f).Yuksek(110f).Alcak(2200f);
        });
        Yeni(SesAdi.FircaDarbesi, 4, 0.46f, dokunus, 0.05f, 0.3f, (c, s) =>
        {
            float yon = c % 2 == 0 ? 1f : -1f;
            return s.Doku(0f, 0.44f, t => 620f + yon * 260f * (t / 0.44f - 0.5f), 0.9f, t => Tumsek(t, 0f, 0.12f, 0.44f), 800f, new Vector2(0.003f, 0.012f), 1f)
                .Doku(0f, 0.44f, t => 330f, 0.8f, t => Tumsek(t, 0f, 0.1f, 0.4f), 400f, new Vector2(0.015f, 0.04f), 0.5f).Yuksek(170f).Alcak(1700f);
        });
        // Eski makine: klik, şlak, filmi saran dişli
        Yeni(SesAdi.Deklansor, 3, 0.6f, olay, 0.015f, 0.3f, (c, s) =>
        {
            s.Cisim(0f, new[] { 420f, 760f, 1450f }, new[] { 0.7f, 1f, 0.5f }, new[] { 0.024f, 0.02f, 0.011f }, 0.0015f, 3600f, 0.7f, 0.02f)
                .Cisim(0.07f, new[] { 240f, 430f, 720f, 1250f }, new[] { 0.8f, 1f, 0.7f, 0.3f }, new[] { 0.05f, 0.042f, 0.028f, 0.014f }, 0.002f, 3200f, 1.1f, 0.02f);
            for (int i = 0; i < 9; i++) s.Cisim(0.19f + 0.036f * i, new[] { 460f, 840f, 1300f }, new[] { 0.8f, 1f, 0.4f }, new[] { 0.014f, 0.011f, 0.007f }, 0.0018f, 2600f, 0.3f * (1f - 0.05f * i), 0.04f);
            return s.Oda(0.12f, 0.022f).Yuksek(160f).Alcak(3200f);
        });
        // Şamandıra: sıçrama ve boğuk çan
        Yeni(SesAdi.SamandiraGec, 3, 0.75f, eylem, 0.04f, 0.2f, (c, s) =>
        {
            float b = s.Ara(0.94f, 1.06f);
            s.Cisim(0.01f, Kat(b, 440f, 442f, 1040f), new[] { 1f, 0.6f, 0.25f }, new[] { 0.42f, 0.36f, 0.12f }, 0.003f, 2000f, 0.55f, 0.003f);
            Esinti(s, 0f, 0.26f, t => Mathf.Lerp(1000f, 560f, t / 0.26f), 0.03f, 0.8f);
            for (int i = 0; i < 9; i++) Kabarcik(s, 0.03f + 0.035f * i + s.Ara(0f, 0.02f), s.Ara(380f, 850f), s.Ara(0.018f, 0.034f), s.Ara(0.12f, 0.32f) * (1f - 0.08f * i));
            return s.Oda(0.12f, 0.03f).Yuksek(130f).Alcak(2600f);
        });
        Yeni(SesAdi.DomatesAt, 3, 0.24f, dokunus, 0.05f, 0.15f, (c, s) => Bez(s, 0f, 0.22f, 360f, 620f, 0.1f, 1f).Cisim(0.08f, new[] { 180f, 280f }, new[] { 1f, 0.7f }, new[] { 0.05f, 0.035f }, 0.012f, 600f, 0.4f, 0.06f).Yuksek(130f).Alcak(1300f));
        // Yastıkla vurulan top
        Yeni(SesAdi.DomatesSavur, 3, 0.3f, eylem, 0.04f, 0.1f, (c, s) =>
        {
            float b = s.Ara(0.93f, 1.08f);
            return Esinti(s, 0f, 0.15f, t => 300f + 1500f * t, 0.07f, 0.8f).Cisim(0.062f, Kat(b, 126f, 192f, 290f, 450f), new[] { 0.8f, 1f, 0.9f, 0.4f }, new[] { 0.1f, 0.085f, 0.06f, 0.03f }, 0.01f, 1100f, 1.2f, 0.05f).Oda(0.08f, 0.02f).Yuksek(100f).Alcak(1700f);
        }, doygunluk: 1.5f);
        // Taşa sürten taş, tok oturma. Hareket 0,35 sn sürer
        Yeni(SesAdi.KemerAc, 3, 0.62f, olay, 0.02f, 0.25f, (c, s) =>
        {
            float b = s.Ara(0.95f, 1.06f);
            for (float t = 0f; t < 0.33f; t += s.Ara(0.7f, 1.3f) / 95f) s.Cisim(t, Kat(b * s.Ara(0.9f, 1.1f), 150f, 255f, 420f), new[] { 0.8f, 1f, 0.5f }, new[] { 0.026f, 0.022f, 0.013f }, 0.004f, 1200f, 0.24f * Tumsek(t, -0.04f, 0.16f, 0.36f) * s.Ara(0.5f, 1f), 0.08f);
            return s.Doku(0f, 0.36f, t => 330f * b, 0.8f, t => Tumsek(t, 0f, 0.15f, 0.36f), 500f, new Vector2(0.006f, 0.02f), 0.8f)
                .Cisim(0.35f, Kat(b, 84f, 136f, 215f, 340f), new[] { 0.9f, 1f, 0.8f, 0.4f }, new[] { 0.16f, 0.13f, 0.085f, 0.045f }, 0.007f, 1300f, 1.3f, 0.04f).Oda(0.26f, 0.045f).Yuksek(95f).Alcak(1700f);
        }, doygunluk: 2.2f);
        // Mantar: kısa gıcırtı ve "pop"
        Yeni(SesAdi.SiseMantar, 2, 0.4f, eylem, 0.02f, 0.3f, (c, s) =>
        {
            Gicirti(s, 0f, 0.11f, 0.85f, 90f, 190f, 0.4f);
            return Tapa(s, 0.125f, 1.05f + 0.1f * c, 0.9f).Egri(0.125f, t => 330f + 260f * Mathf.Clamp01(t / 0.04f), 0.002f, 0.07f, 0.6f, 0.2f).Oda(0.14f, 0.024f).Yuksek(150f).Alcak(2800f);
        });
        Yeni(SesAdi.SandikAc, 1, 0.95f, eylem, 0f, 0.5f, (c, s) =>
        {
            Gicirti(s, 0f, 0.62f, 0.78f, 36f, 92f, 0.6f);
            Esinti(s, 0f, 0.6f, t => 220f, 0.3f, 0.4f);
            return Tak(s, 0.66f, 150f, 0.12f, 1f, 0.007f, 1300f).Oda(0.16f, 0.03f).Yuksek(90f).Alcak(2000f);
        });
        // Yelken bezi yanından geçer: pes "vuup"
        Yeni(SesAdi.KanatGecis, 3, 0.7f, eylem, 0.04f, 0.3f, (c, s) =>
        {
            Func<float, float> yol = t => Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / 0.66f));
            return s.Doku(0f, 0.68f, t => 150f + 170f * yol(t), 0.7f, t => Tumsek(t, 0f, 0.3f, 0.67f), 300f, new Vector2(0.03f, 0.09f), 1f)
                .Doku(0f, 0.68f, t => 420f + 130f * yol(t), 0.8f, t => Tumsek(t, 0.05f, 0.31f, 0.62f) * (0.7f + 0.3f * Mathf.Sin(2f * Mathf.PI * 14f * t)), 500f, new Vector2(0.015f, 0.04f), 0.5f)
                .Cisim(0.27f, new[] { 105f, 165f, 250f }, new[] { 0.8f, 1f, 0.6f }, new[] { 0.16f, 0.13f, 0.08f }, 0.03f, 450f, 0.5f, 0.06f).Yuksek(80f).Alcak(900f);
        });
    }

    static void MiniOyunlar()
    {
        // Saman tahtaya konuş: 0 dış, 1 orta, 2 tam merkez
        Yeni(SesAdi.DartKonma, 3, 0.55f, olay, 0.01f, 0.2f, (c, s) =>
        {
            s.Cisim(0f, new[] { 118f, 192f, 300f, 470f, 720f }, new[] { 0.9f, 1f, 0.8f, 0.4f, 0.15f }, new[] { 0.09f, 0.08f, 0.055f, 0.03f, 0.016f }, 0.007f, 1500f, 1.1f, 0.03f)
                .Doku(0f, 0.12f, t => 760f, 0.8f, t => Tumsek(t, 0f, 0.012f, 0.12f), 800f, new Vector2(0.003f, 0.01f), 0.6f);
            if (c == 1) s.Tel(0.02f, G4, 0.2f, 0.6f, 1800f);
            if (c == 2) s.Zil(0.02f, 1046.5f, 0.45f, 0.42f).Tel(0.02f, C5, 0.3f, 0.7f, 2000f);
            return s.Oda(0.12f, 0.024f).Yuksek(125f).Alcak(2800f);
        }, doygunluk: 2.6f);
        Yeni(SesAdi.TahtaBelirme, 2, 0.5f, dokunus, 0.03f, 0.3f, (c, s) =>
        {
            Tak(s, 0f, 208f, 0.11f, 1f, 0.004f, 1800f);
            return Esneme(s, 0.1f, 0.13f, 260f, 18f, 34f, 0.5f).Cisim(0.27f, new[] { 190f, 340f, 560f }, new[] { 1f, 0.8f, 0.35f }, new[] { 0.05f, 0.036f, 0.02f }, 0.005f, 1300f, 0.4f, 0.04f).Oda(0.12f, 0.026f).Yuksek(120f).Alcak(1700f);
        });
        // Yanından geçen kalın sütun. 700 Hz üstü yoktur: tiz vuuş geri gelmez
        Yeni(SesAdi.EngelGecis, 5, 0.3f, dokunus, 0.06f, 0.12f, (c, s) =>
        {
            float b = s.Ara(0.9f, 1.12f);
            return s.Doku(0f, 0.28f, t => b * (330f - 420f * Mathf.Max(0f, t - 0.05f)), 0.8f, t => Tumsek(t, 0f, 0.09f, 0.28f), 420f, new Vector2(0.02f, 0.06f), 1f)
                .Cisim(0.06f, Kat(b, 130f, 210f), new[] { 1f, 0.8f }, new[] { 0.08f, 0.06f }, 0.025f, 400f, 0.45f, 0.06f).Yuksek(110f).Alcak(620f);
        });
        // Bisiklet vitesi
        Yeni(SesAdi.HizArtisi, 1, 0.36f, dokunus, 0f, 0.3f, (c, s) =>
        {
            for (int i = 0; i < 2; i++) s.Cisim(0.05f * i, new[] { 420f, 780f, 1300f }, new[] { 0.8f, 1f, 0.4f }, new[] { 0.02f, 0.016f, 0.009f }, 0.0018f, 2800f, 0.7f, 0.03f);
            return Tak(s, 0.115f, E4, 0.14f, 0.9f, 0.003f, 2200f).Tel(0.116f, E4, 0.16f, 0.4f, 1500f).Oda(0.1f, 0.022f).Yuksek(150f).Alcak(2600f);
        });
        // Hızla çırpan küçük bayraklar
        Yeni(SesAdi.IpUyari, 1, 4f, dongude, 0f, 0f, (c, s) =>
        {
            Func<float, float> dalga = t => (0.15f + 0.85f * Mathf.Pow(0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * (7f * t + 0.6f * Dalga(t, 4f, 3, 0f) + 0.4f * Dalga(t, 4f, 7, 0.4f))), 1.5f)) * (0.7f + 0.3f * Dalga(t, 4f, 5, 0.3f));
            return s.Doku(0f, 4f, t => 440f + 90f * Dalga(t, 4f, 3, 0.2f), 0.75f, dalga, 380f, new Vector2(0.018f, 0.05f), 1f, true).Doku(0f, 4f, t => 760f, 0.9f, t => dalga(t) * dalga(t), 300f, new Vector2(0.01f, 0.026f), 0.35f, true).Yuksek(200f, true).Alcak(1150f, true);
        }, dongu: true);
        Yeni(SesAdi.ElmaIsirik, 4, 0.22f, eylem, 0.05f, 0.1f, (c, s) => s
            .Cisim(0f, new[] { 235f, 400f, 660f }, new[] { 0.8f, 1f, 0.6f }, new[] { 0.045f, 0.036f, 0.022f }, 0.004f, 2200f, 0.8f, 0.05f)
            .Citirti(0f, 0.085f, 15f, new Vector2(650f, 1900f), 0.008f, t => 1f - 0.6f * t / 0.085f, 0.7f)
            .Doku(0f, 0.13f, t => 1200f, 0.8f, t => Tumsek(t, 0f, 0.015f, 0.13f), 700f, new Vector2(0.003f, 0.01f), 0.4f).Yuksek(170f).Alcak(3000f));
        Yeni(SesAdi.KurdeleDegme, 2, 0.6f, olay, 0.03f, 0.3f, (c, s) =>
        {
            // gerilen bez şaklar, sonra üç dolanış
            s.Cisim(0f, new[] { 165f, 270f, 420f, 690f }, new[] { 0.9f, 1f, 0.6f, 0.25f }, new[] { 0.07f, 0.055f, 0.034f, 0.018f }, 0.004f, 1500f, 1f, 0.05f);
            Bez(s, 0f, 0.13f, 900f, 520f, 0.012f, 1f);
            for (int i = 0; i < 3; i++) Bez(s, 0.14f + 0.12f * i, 0.13f, 640f - 60f * i, 430f, 0.045f, 0.75f - 0.18f * i);
            return s.Yuksek(110f).Alcak(1600f);
        }, doygunluk: 1.8f);

        // Dev deri top. Çeşitler güç kademesidir: 0-1 zayıf, 2-3 orta, 4-5 güçlü
        Yeni(SesAdi.TopVurus, 6, 0.46f, vurgu, 0.03f, 0.1f, (c, s) => Top(s, c / 2 / 2f, s.Ara(0.95f, 1.06f)), esit: false, doygunluk: 2.4f);
        Yeni(SesAdi.TopSekme, 4, 0.28f, -30f, 0.05f, 0.12f, (c, s) => Top(s, 0f, s.Ara(1.08f, 1.24f)), doygunluk: 2.4f);
        // Boş tahta direk: "donk"
        Yeni(SesAdi.DirekVurus, 2, 0.75f, olay, 0.02f, 0.3f, (c, s) => s
            .Cisim(0f, Kat(1f + 0.06f * c, 182f, 184f, 418f, 760f, 1180f), new[] { 1f, 0.5f, 0.9f, 0.45f, 0.15f }, new[] { 0.36f, 0.3f, 0.2f, 0.09f, 0.04f }, 0.003f, 2600f, 1f, 0.004f)
            .Cisim(0f, new[] { 120f, 260f }, new[] { 1f, 0.7f }, new[] { 0.05f, 0.04f }, 0.006f, 1300f, 0.6f, 0.04f).Oda(0.2f, 0.035f).Yuksek(95f).Alcak(2200f));
        Yeni(SesAdi.KaleAgi, 2, 0.62f, eylem, 0.03f, 0.3f, (c, s) =>
        {
            // top ağa gömülür, ipler gerilir, ağ geri salınır
            s.Cisim(0f, new[] { 118f, 185f, 290f }, new[] { 0.9f, 1f, 0.6f }, new[] { 0.1f, 0.08f, 0.05f }, 0.014f, 600f, 0.8f, 0.05f)
                .Citirti(0.01f, 0.24f, 34f, new Vector2(420f, 1300f), 0.01f, t => Tumsek(t, 0f, 0.05f, 0.24f), 0.7f);
            Bez(s, 0f, 0.26f, 820f, 560f, 0.05f, 0.6f);
            return Bez(s, 0.27f, 0.3f, 520f, 400f, 0.1f, 0.45f).Yuksek(110f).Alcak(1700f);
        });
        // Kontrplak maket: vuruş ve sallanış
        Yeni(SesAdi.MaketVurus, 3, 0.62f, olay, 0.03f, 0.3f, (c, s) =>
        {
            float b = s.Ara(0.95f, 1.06f);
            s.Cisim(0f, Kat(b, 150f, 243f, 530f, 840f), new[] { 0.8f, 1f, 0.7f, 0.3f }, new[] { 0.12f, 0.1f, 0.06f, 0.03f }, 0.003f, 2600f, 1.1f, 0.03f);
            for (int i = 0; i < 6; i++) s.Cisim(0.075f + 0.072f * i, Kat(b, 245f, 420f, 700f), new[] { 1f, 0.8f, 0.3f }, new[] { 0.04f, 0.03f, 0.016f }, 0.006f, 1400f, 0.45f * Mathf.Pow(0.72f, i), 0.03f);
            return s.Oda(0.14f, 0.026f).Yuksek(105f).Alcak(2300f);
        }, doygunluk: 1.4f);
        // Yağsız pazar arabası: tahta yuvarlanma, her turda bir gıcırtı
        Yeni(SesAdi.MaketTeker, 1, 4f, dongude, 0f, 0f, (c, s) =>
        {
            s.Doku(0f, 4f, t => 230f + 40f * Dalga(t, 4f, 5, 0f), 0.8f, t => 0.8f + 0.2f * Dalga(t, 4f, 10, 0f), 240f, new Vector2(0.01f, 0.03f), 1f, true);
            for (int i = 0; i < 5; i++) Gicirti(s, 0.1f + 0.78f * i, 0.3f, 0.62f, 40f, 82f, 0.35f);
            return s.Yuksek(120f, true).Alcak(1300f, true);
        }, dongu: true);
    }

    // g 0-1: zayıf "pof", güçlü "bumm"
    static SesSentezi Top(SesSentezi s, float g, float b)
    {
        float son = Mathf.Lerp(0.11f, 0.24f, g), guc = Mathf.Lerp(0.42f, 1f, g);
        s.Cisim(0f, Kat(b, 96f, 152f, 233f, 370f, 590f), new[] { 0.8f, 1f, 0.9f, 0.45f, 0.2f }, Son(son, sondur5), Mathf.Lerp(0.011f, 0.006f, g), Mathf.Lerp(1000f, 1900f, g), 1.1f * guc, 0.03f)
            .Doku(0f, 0.1f, t => 620f, 0.8f, t => Tumsek(t, 0f, 0.012f, 0.1f), 700f, new Vector2(0.004f, 0.014f), 0.5f * guc);
        if (g > 0.7f) s.Egri(0f, t => 118f - 50f * Mathf.Clamp01(t / 0.14f), 0.004f, 0.3f, 0.7f, 0.4f);
        return s.Oda(0.1f, 0.024f).Yuksek(70f).Alcak(Mathf.Lerp(1500f, 2300f, g));
    }

    static void CizgiRoman()
    {
        // "?!": yanlış tuşa basılmış iki tel, havada kalır
        Yeni(SesAdi.Saskinlik, 2, 0.4f, eylem, 0f, 0.3f, (c, s) => s.Tel(0f, 330f, 0.09f, 0.8f, 1100f).Tel(0.075f, c == 0 ? 466f : 494f, 0.22f, 1f, 1100f).Cisim(0f, new[] { 200f, 380f }, new[] { 1f, 0.7f }, new[] { 0.04f, 0.03f }, 0.003f, 1800f, 0.4f).Oda(0.12f, 0.024f).Yuksek(140f).Alcak(1600f));
        // "...": duvar saatinin iki tıkı
        Yeni(SesAdi.Sessizlik, 1, 0.95f, fisilti, 0f, 1f, (c, s) =>
        {
            Tak(s, 0f, 330f, 0.035f, 1f, 0.002f, 2200f);
            return Tak(s, 0.72f, 277f, 0.04f, 0.95f, 0.002f, 2000f).Oda(0.24f, 0.04f).Yuksek(170f).Alcak(2000f);
        });
        // Boş plastik baret: "bonk", yerde bir buçuk tur
        Yeni(SesAdi.BaretVurus, 1, 0.95f, vurgu, 0f, 0.5f, (c, s) =>
        {
            s.Cisim(0f, new[] { 215f, 312f, 690f, 1120f }, new[] { 0.7f, 1f, 0.7f, 0.3f }, new[] { 0.16f, 0.17f, 0.09f, 0.04f }, 0.0025f, 3000f, 1.2f, 0.01f);
            float an = 0.3f, ara = 0.13f;
            for (int i = 0; i < 7; i++) { s.Cisim(an, Kat(1f + 0.02f * i, 330f, 610f, 980f), new[] { 1f, 0.8f, 0.4f }, new[] { 0.05f, 0.036f, 0.02f }, 0.002f, 2600f, 0.42f * Mathf.Pow(0.78f, i), 0.04f); an += ara; ara *= 0.76f; }
            return s.Oda(0.16f, 0.028f).Yuksek(130f).Alcak(3000f);
        }, doygunluk: 1.5f);
        // Yorgun buhar düdüğü: iki pes boru
        Yeni(SesAdi.FabrikaDuduk, 1, 1.45f, olay, 0f, 1f, (c, s) =>
        {
            Func<float, float> zarf = t => Mathf.SmoothStep(0f, 1f, t / 0.09f) * (1f - Mathf.SmoothStep(0f, 1f, (t - 0.95f) / 0.42f));
            Func<float, float> kay = t => (0.94f + 0.06f * Mathf.SmoothStep(0f, 1f, t / 0.12f)) * (1f - 0.13f * Mathf.SmoothStep(0f, 1f, (t - 0.9f) / 0.45f)) * (1f + 0.004f * Mathf.Sin(2f * Mathf.PI * 5.2f * t));
            foreach (float f in new[] { 294f, 370f }) Vizilti(s, 1.4f, t => f * kay(t) * 0.5f, t => 5f, t => 0.5f * zarf(t));
            foreach (float f in new[] { 294f, 370f }) s.Doku(0f, 1.4f, t => f * kay(t), 9f, zarf, 500f, new Vector2(0.02f, 0.05f), 1.6f);
            return s.Doku(0f, 1.4f, t => 720f, 0.7f, zarf, 700f, new Vector2(0.008f, 0.03f), 0.35f).Oda(0.3f, 0.06f).Yuksek(140f).Alcak(1300f);
        });
        // Odada koşan ayaklar, devrilen küçük kutu
        Yeni(SesAdi.Telas, 1, 1.05f, eylem, 0f, 0.8f, (c, s) =>
        {
            for (int i = 0; i < 6; i++) s.Cisim(0.108f * i, Kat(i % 2 == 0 ? 1f : 1.07f, 178f, 290f, 430f, 640f), new[] { 0.8f, 1f, 0.7f, 0.2f }, new[] { 0.06f, 0.05f, 0.034f, 0.016f }, 0.006f, 1300f, 0.7f, 0.06f);
            s.Cisim(0.72f, new[] { 210f, 390f, 660f, 1100f }, new[] { 0.9f, 1f, 0.6f, 0.25f }, new[] { 0.06f, 0.05f, 0.03f, 0.014f }, 0.003f, 2400f, 1f, 0.04f);
            return s.Cisim(0.83f, new[] { 230f, 430f, 720f }, new[] { 0.9f, 1f, 0.5f }, new[] { 0.045f, 0.035f, 0.02f }, 0.003f, 2200f, 0.5f, 0.05f).Oda(0.16f, 0.028f).Yuksek(110f).Alcak(2200f);
        });
        // İki tok, çekingen vuruş
        Yeni(SesAdi.KapiTokmagi, 1, 0.55f, eylem, 0f, 0.6f, (c, s) =>
        {
            for (int i = 0; i < 2; i++) s.Cisim(0.2f * i, new[] { 138f, 215f, 345f, 560f, 880f }, new[] { 0.8f, 1f, 0.8f, 0.4f, 0.15f }, new[] { 0.09f, 0.08f, 0.05f, 0.028f, 0.014f }, 0.004f, 1900f, i == 0 ? 1f : 0.82f, 0.04f);
            return s.Oda(0.22f, 0.032f).Yuksek(95f).Alcak(2200f);
        });
        // Mektup açacağıyla kesilen zarf: lifler hızlanır
        Yeni(SesAdi.ZarfYirtma, 1, 0.5f, dokunus, 0f, 0.4f, (c, s) =>
        {
            Func<float, float> hizlanma = t => Mathf.Clamp01(t / 0.02f) * (0.35f + 1.5f * t) * (1f - Mathf.SmoothStep(0f, 1f, (t - 0.36f) / 0.05f));
            for (float t = 0f; t < 0.39f; t += s.Ara(0.6f, 1.4f) / Mathf.Lerp(70f, 210f, t / 0.39f))
            {
                float f = Mathf.Lerp(650f, 1250f, t / 0.39f) * s.Ara(0.8f, 1.25f);
                s.Cisim(t, new[] { f, f * 1.7f, f * 2.6f }, new[] { 1f, 0.6f, 0.25f }, new[] { 0.006f, 0.004f, 0.0025f }, 0.0008f, 5000f, hizlanma(t) * s.Ara(0.4f, 1f), 0.1f);
            }
            return s.Doku(0f, 0.41f, t => 800f + 1500f * t, 1f, hizlanma, 1400f, new Vector2(0.002f, 0.006f), 0.8f).Yuksek(260f).Alcak(2600f);
        });
        Yeni(SesAdi.KoliKaydir, 1, 0.75f, eylem, 0f, 0.4f, (c, s) =>
        {
            s.Doku(0f, 0.46f, t => 330f + 160f * Mathf.Sin(Mathf.PI * t / 0.46f), 0.8f, t => Tumsek(t, 0f, 0.2f, 0.46f), 700f, new Vector2(0.005f, 0.018f), 1f).Doku(0f, 0.46f, t => 720f, 0.9f, t => Tumsek(t, 0f, 0.2f, 0.46f), 500f, new Vector2(0.004f, 0.012f), 0.35f);
            return s.Cisim(0.45f, new[] { 132f, 205f, 318f, 500f }, new[] { 0.9f, 1f, 0.7f, 0.3f }, new[] { 0.1f, 0.08f, 0.055f, 0.026f }, 0.01f, 1100f, 1f, 0.04f).Oda(0.16f, 0.03f).Yuksek(95f).Alcak(1700f);
        });
        // Küçük, kuru, tek "klik"
        Yeni(SesAdi.SilahKurma, 1, 0.2f, eylem, 0f, 0.4f, (c, s) => s
            .Cisim(0f, new[] { 290f, 530f, 1240f }, new[] { 0.7f, 1f, 0.6f }, new[] { 0.028f, 0.024f, 0.014f }, 0.0014f, 3600f, 1f, 0.01f)
            .Cisim(0.09f, new[] { 260f, 470f, 900f }, new[] { 0.8f, 1f, 0.4f }, new[] { 0.024f, 0.02f, 0.01f }, 0.002f, 2600f, 0.36f, 0.01f).Oda(0.14f, 0.024f).Yuksek(180f).Alcak(3200f));
    }

    // Dünyada bir yerden gelenler ve kodla yapılabilen ortamlar
    static void Kaynaklar()
    {
        // Duvar saati ve evin sessizliği
        Yeni(SesAdi.OrtamEv, 1, 12f, yatak, 0f, 0f, (c, s) =>
        {
            for (int i = 0; i < 12; i++) Tak(s, 0.2f + i, i % 2 == 0 ? 330f : 285f, 0.03f, 0.55f, 0.002f, 1700f);
            return s.Oda(0.25f, 0.04f).DonguGurultusu(t => 180f + 20f * Dalga(t, 12f, 1, 0f), 0.6f, t => 1f + 0.12f * Dalga(t, 12f, 2, 0.2f), 0.1f).Yuksek(120f, true).Alcak(1500f, true);
        }, dongu: true);
        Yeni(SesAdi.OrtamYuksek, 1, 12f, -42f, 0f, 0f, (c, s) => s.DonguGurultusu(t => 190f + 35f * Dalga(t, 12f, 1, 0f), 0.6f, t => 1f + 0.18f * Dalga(t, 12f, 2, 0.1f), 1f).Doku(0f, 12f, t => 320f, 0.6f, t => 1f, 14f, new Vector2(0.3f, 0.9f), 0.4f, true).Yuksek(90f, true).Alcak(600f, true), dongu: true);

        // Seyrek çıtırtı, altında yumuşak nefes
        Yeni(SesAdi.Ates, 1, 8f, dongude, 0f, 0f, (c, s) =>
        {
            s.Doku(0f, 8f, t => 230f + 40f * Dalga(t, 8f, 3, 0f), 0.6f, t => 0.8f + 0.2f * Dalga(t, 8f, 5, 0.3f), 40f, new Vector2(0.08f, 0.3f), 0.22f, true);
            for (float t = 0.05f; t < 7.8f; t += s.Ara(0.04f, 0.36f))
            {
                float g = Mathf.Pow(s.Ara(0.25f, 1f), 2f), f = s.Ara(480f, 1250f);
                s.Cisim(t, new[] { f, f * 1.6f, f * 0.5f }, new[] { 1f, 0.45f, 0.6f }, new[] { 0.012f, 0.007f, 0.016f }, 0.0009f, 3600f, g, 0.1f);
                if (g > 0.6f) s.Citirti(t + 0.012f, 0.07f, 5f, new Vector2(600f, 1500f), 0.005f, q => 1f, 0.5f * g);     // iri çıtırtının ardından küçükler dökülür
            }
            return s.Yuksek(130f, true).Alcak(2600f, true);
        }, dongu: true);
        Yeni(SesAdi.BayrakDalga, 1, 6f, dongude, 0f, 0f, (c, s) =>
        {
            Func<float, float> dalga = t => Mathf.Pow(0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * (5f * t / 6f + 0.22f * Dalga(t, 6f, 2, 0f))), 1.8f) + 0.45f * Mathf.Pow(0.5f + 0.5f * Dalga(t, 6f, 11, 0.3f), 4f);
            return s.Doku(0f, 6f, t => 380f + 130f * Dalga(t, 6f, 5, 0.1f), 0.8f, dalga, 420f, new Vector2(0.015f, 0.05f), 1f, true).Doku(0f, 6f, t => 210f, 0.8f, dalga, 260f, new Vector2(0.03f, 0.08f), 0.6f, true).Yuksek(120f, true).Alcak(1100f, true);
        }, dongu: true);
        Yeni(SesAdi.TekneGicirti, 4, 0.98f, dokunus, 0.05f, 1.5f, (c, s) =>
        {
            float b = 215f * s.Ara(0.9f, 1.12f);
            Esneme(s, 0f, 0.52f, b, 17f, 54f, 0.9f);
            return Esneme(s, 0.6f, 0.34f, b * 0.86f, 15f, 40f, 0.55f).Oda(0.12f, 0.03f).Yuksek(110f).Alcak(1300f);
        });

        // Krankın her yarım turunda bir vuruş: "çuf" ve tok
        Yeni(SesAdi.BuharMotoru, 3, 0.24f, dongude, 0.03f, 0.1f, (c, s) => s
            .Doku(0f, 0.13f, t => Mathf.Lerp(620f, 380f, t / 0.13f), 0.7f, t => Tumsek(t, 0f, 0.025f, 0.13f), 900f, new Vector2(0.005f, 0.016f), 0.9f)
            .Cisim(0.085f, new[] { 112f, 180f, 290f, 440f }, new[] { 0.9f, 1f, 0.7f, 0.3f }, new[] { 0.07f, 0.06f, 0.04f, 0.022f }, 0.008f, 1100f, 0.9f, 0.05f).Oda(0.14f, 0.03f).Yuksek(110f).Alcak(1500f), doygunluk: 2.2f);
        Yeni(SesAdi.BesikMakinesi, 4, 0.55f, eylem, 0.02f, 0.4f, (c, s) => s
            .Cisim(0f, new[] { 122f, 190f, 285f, 430f }, new[] { 0.9f, 1f, 0.8f, 0.3f }, new[] { 0.1f, 0.085f, 0.055f, 0.028f }, 0.016f, 800f, 1f, 0.05f)
            .Doku(0f, 0.16f, t => 520f, 0.8f, t => Tumsek(t, 0f, 0.03f, 0.16f), 600f, new Vector2(0.01f, 0.03f), 0.5f).Zil(0.14f, 784f, 0.3f, 0.2f).Oda(0.14f, 0.03f).Yuksek(95f).Alcak(2200f));
        Yeni(SesAdi.BacaBuhar, 3, 0.75f, dokunus, 0.05f, 0.4f, (c, s) => s.Doku(0f, 0.72f, t => Mathf.Lerp(900f, 520f, t / 0.7f), 0.6f, t => Tumsek(t, 0f, 0.06f, 0.72f), 1300f, new Vector2(0.004f, 0.016f), 1f).Doku(0f, 0.6f, t => 340f, 0.7f, t => Tumsek(t, 0f, 0.05f, 0.5f), 400f, new Vector2(0.015f, 0.04f), 0.5f).Yuksek(200f).Alcak(1500f));
        // Kaynamaya yakın su
        Yeni(SesAdi.Caydanlik, 1, 6f, dongude, 0f, 0f, (c, s) =>
        {
            s.Doku(0f, 6f, t => 300f, 0.7f, t => 1f + 0.2f * Dalga(t, 6f, 4, 0f), 90f, new Vector2(0.03f, 0.09f), 0.3f, true)
                .Doku(0f, 6f, t => 880f + 80f * Dalga(t, 6f, 3, 0.2f), 0.8f, t => 0.8f + 0.2f * Dalga(t, 6f, 5, 0.1f), 900f, new Vector2(0.01f, 0.03f), 0.5f, true);
            for (float t = 0.03f; t < 5.85f; t += s.Ara(0.02f, 0.08f)) Kabarcik(s, t, s.Ara(320f, 760f), s.Ara(0.014f, 0.028f), 0.5f * Mathf.Pow(s.Ara(0.35f, 1f), 2f));
            // arada kapak tıkırdar
            for (float t = 0.7f; t < 5.6f; t += s.Ara(0.9f, 1.7f))
                for (int i = 0; i < 3; i++) s.Cisim(t + 0.07f * i + s.Ara(0f, 0.015f), new[] { 610f, 980f, 1530f }, new[] { 1f, 0.8f, 0.3f }, new[] { 0.022f, 0.016f, 0.01f }, 0.0015f, 2400f, 0.3f - 0.07f * i, 0.03f);
            return s.Yuksek(140f, true).Alcak(1500f, true);
        }, dongu: true);
        Yeni(SesAdi.KovanVizilti, 1, 8f, dongude, 0f, 0f, (c, s) =>
        {
            // altı arı: her birinin perdesi gezinir, sırayla yaklaşıp uzaklaşır
            float[] arilar = { 172f, 188f, 203f, 221f, 236f, 254f };
            for (int j = 0; j < arilar.Length; j++)
            {
                float f = arilar[j], faz = j * 0.17f;
                int k = j;
                Vizilti(s, 8f, t => f + 9f * Dalga(t, 8f, 3 + k, faz) + 5f * Dalga(t, 8f, 7 + 2 * k, faz * 2f), t => 0f, t => 0.12f + 0.75f * Mathf.Pow(0.5f + 0.5f * Dalga(t, 8f, 1 + k % 4, faz), 3f));
            }
            return s.Doku(0f, 8f, t => 420f, 0.8f, t => 0.8f + 0.2f * Dalga(t, 8f, 5, 0f), 300f, new Vector2(0.02f, 0.06f), 0.5f, true).Yuksek(130f, true).Alcak(900f, true);
        }, dongu: true);
        Yeni(SesAdi.CanKulesi, 1, 2.6f, olay, 0f, 0.8f, (c, s) => Can(s, 247f, 1.8f));
        Yeni(SesAdi.SalincakGicirti, 4, 0.74f, fisilti, 0.05f, 0.5f, (c, s) => Esneme(s, 0f, 0.64f, 330f * s.Ara(0.92f, 1.08f), 20f, 66f, 0.9f).Oda(0.08f, 0.022f).Yuksek(150f).Alcak(1600f));
        // Taşta çalı süpürgesi
        Yeni(SesAdi.Supurge, 4, 0.5f, fisilti, 0.05f, 0.3f, (c, s) => s.Doku(0f, 0.46f, t => 720f + 260f * t / 0.46f, 0.8f, t => Tumsek(t, 0f, 0.14f, 0.45f), 1100f, new Vector2(0.002f, 0.009f), 1f).Doku(0f, 0.4f, t => 360f, 0.8f, t => Tumsek(t, 0f, 0.12f, 0.4f), 400f, new Vector2(0.01f, 0.03f), 0.35f).Yuksek(190f).Alcak(1700f));
        Yeni(SesAdi.Capa, 4, 0.3f, dokunus, 0.05f, 0.3f, (c, s) => s
            .Cisim(0f, Kat(s.Ara(0.93f, 1.08f), 142f, 225f, 350f, 620f), new[] { 0.9f, 1f, 0.6f, 0.3f }, new[] { 0.07f, 0.055f, 0.035f, 0.02f }, 0.006f, 1500f, 1f, 0.05f)
            .Citirti(0.02f, 0.2f, 16f, new Vector2(380f, 950f), 0.01f, t => 1f - t / 0.2f, 0.4f).Doku(0.01f, 0.2f, t => 560f, 0.8f, t => Tumsek(t, 0f, 0.03f, 0.2f), 600f, new Vector2(0.004f, 0.014f), 0.5f).Yuksek(110f).Alcak(1600f));

        // Şişe ağzına üflenmiş iki "hu"
        Yeni(SesAdi.Baykus, 2, 0.98f, dokunus, 0.03f, 3f, (c, s) =>
        {
            float f = c == 0 ? 330f : 311f;
            Func<float, float> zarf = t => Tumsek(t, 0f, 0.06f, 0.2f) * 0.8f + Tumsek(t, 0.32f, 0.44f, 0.86f);
            Func<float, float> perde = t => f * (1f + 0.04f * Mathf.Sin(Mathf.PI * Mathf.Clamp01((t - 0.32f) / 0.5f)) + 0.006f * Mathf.Sin(2f * Mathf.PI * 6f * t));
            Vizilti(s, 0.9f, perde, t => 0f, t => 0.35f * zarf(t));
            return s.Doku(0f, 0.9f, perde, 8f, zarf, 600f, new Vector2(0.015f, 0.04f), 1.3f).Oda(0.3f, 0.06f).Yuksek(180f).Alcak(620f);
        });
        // Küçük kuş: iki notalık tahta düdük
        Yeni(SesAdi.KusSelam, 5, 0.3f, dokunus, 0.03f, 0.3f, (c, s) =>
        {
            float a = new[] { 740f, 784f, 831f, 698f, 784f }[c], z = new[] { 932f, 988f, 880f, 880f, 659f }[c];
            Func<float, float> zarf = t => Tumsek(t, 0f, 0.022f, 0.1f) + Tumsek(t, 0.115f, 0.145f, 0.27f);
            Func<float, float> perde = t => t < 0.11f ? a * (0.94f + 0.6f * t) : z * (0.96f + 0.3f * (t - 0.115f));
            Vizilti(s, 0.28f, t => perde(t) * 0.5f, t => 0f, t => 0.4f * zarf(t));
            return s.Doku(0f, 0.28f, perde, 7f, zarf, 900f, new Vector2(0.008f, 0.02f), 1.1f).Oda(0.1f, 0.024f).Yuksek(260f).Alcak(1700f);
        });
    }
}
