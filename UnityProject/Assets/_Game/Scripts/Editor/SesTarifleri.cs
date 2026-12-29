using System;
using System.Collections.Generic;
using UnityEngine;

// Her efektin tarifi: kaç çeşit, ne kadar yüksek, hangi katmanlardan oluşur. Ses dili (Safa, Oturum 52): Storky lastik, kumaş ve tahta;
// menü ve ödüller büro eşyası (damga, resepsiyon zili, daktilo, kalem); dünya sesleri sade. Kısa, sıcak, tiz değil. Melodiler do majör pentatoniktir.
public static partial class SesTarifleri
{
    public class Tarif
    {
        public int cesit;
        // gurluk verilmişse duzey kullanılmaz: kulağa gelen gürlük (dB) o olacak biçimde hesaplanır
        public float duzey, perde, ara;
        public float? gurluk;
        public bool dongu, esit = true;
        public Func<int, SesSentezi, float[]> uret;
        public float sure;
    }

    const float C4 = 261.6f, E4 = 329.6f, G4 = 392f, A4 = 440f, C5 = 523.3f, D5 = 587.3f, E5 = 659.3f, G5 = 784f;

    public static readonly Dictionary<SesAdi, Tarif> Hepsi = new Dictionary<SesAdi, Tarif>();

    static void Ekle(SesAdi ad, int cesit, float sure, float duzey, float perde, float ara, Func<int, SesSentezi, float[]> uret, bool dongu = false) =>
        Hepsi[ad] = new Tarif { cesit = cesit, sure = sure, duzey = duzey, perde = perde, ara = ara, dongu = dongu, uret = uret };

    // Zarflar
    static Func<float, float> Vurus(float atak, float sonum) => t => (t < atak ? t / atak : 1f) * Mathf.Exp(-4.6f * Mathf.Max(0f, t - atak) / sonum);
    static float Tumsek(float t, float bas, float tepe, float son) =>
        t <= bas || t >= son ? 0f : t < tepe ? Mathf.SmoothStep(0f, 1f, (t - bas) / (tepe - bas)) : Mathf.Pow(1f - Mathf.SmoothStep(0f, 1f, (t - tepe) / (son - tepe)), 1.4f);
    static float Dalga(float t, float sure, int kez, float faz) => Mathf.Sin(2f * Mathf.PI * (kez * t / sure + faz));

    // Birkaç seste geçen büro eşyası
    static void Kase(SesSentezi s, float bas, float guc)
    {
        float geri = bas + s.Ara(0.1f, 0.125f);
        s.Masa(bas, 0.0045f, 1800f, 1.5f * guc)
            .Doku(bas, 0.07f, t => 1100f, 0.7f, Vurus(0.003f, 0.05f), 600f, new Vector2(0.002f, 0.008f), 0.8f * guc)   // lastiğin kâğıda yapışması
            .Tik(geri, 1700f, 0.008f, 0.2f * guc).Cisim(geri, new[] { 480f, 910f }, new[] { 1f, 0.6f }, new[] { 0.035f, 0.025f }, 0.002f, 3000f, 0.22f * guc);
    }
    static void Daktilo(SesSentezi s, float bas, float guc) => s.Tik(bas, 3600f, 0.005f, 0.5f * guc)
        .Cisim(bas + 0.009f, new[] { 235f, 520f, 1050f, 1760f, 3100f }, new[] { 1f, 0.7f, 0.5f, 0.4f, 0.25f }, new[] { 0.045f, 0.04f, 0.03f, 0.035f, 0.016f }, 0.0014f, 7000f, 1.2f * guc, 0.03f);

    static SesTarifleri()
    {
        Menu();
        Oduller();
        Hareket();
        Hava();
        Su();
        Oyun();
        Dunya();
    }

    // Menü ve büro
    static void Menu()
    {
        Ekle(SesAdi.MenuGezin, 4, 0.06f, 0.26f, 0.03f, 0.035f, (c, s) => s
            .Cisim(0f, new[] { 410f, 880f, 1540f, 2650f }, new[] { 0.8f, 1f, 0.5f, 0.22f }, new[] { 0.03f, 0.024f, 0.014f, 0.008f }, 0.0018f, 4500f, 1f)
            .Yuksek(160f).Alcak(6000f).Bitir());

        // Tükenmez kalem: basılır, kilitlenir (kısa: Safa, Oturum 52)
        Ekle(SesAdi.MenuOnay, 3, 0.1f, 0.44f, 0.02f, 0.05f, (c, s) => s
            .Tik(0f, 2900f, 0.005f, 0.5f)
            .Cisim(0.007f, new[] { 196f, 392f, 784f, 1180f }, new[] { 0.7f, 1f, 0.6f, 0.25f }, new[] { 0.035f, 0.042f, 0.028f, 0.015f }, 0.002f, 3500f, 1.1f, 0.01f)
            .Oda(0.08f, 0.012f).Yuksek(110f).Alcak(6000f).Bitir());

        // Zaten seçili olana basış: aynı düğme, altında keçe varmış gibi
        Ekle(SesAdi.MenuYumusak, 3, 0.09f, 0.5f, 0.02f, 0.05f, (c, s) => s
            .Cisim(0f, new[] { 165f, 330f, 610f }, new[] { 0.9f, 1f, 0.3f }, new[] { 0.032f, 0.03f, 0.016f }, 0.006f, 1100f, 1f, 0.01f)
            .Yuksek(110f).Alcak(1500f).Bitir(0.8f, 1f));

        // Kaydırıcının tırtığı: art arda çok çalar, bu yüzden en küçük ve en kısa ses budur
        Ekle(SesAdi.Kaydirma, 5, 0.03f, 0.2f, 0.015f, 0.03f, (c, s) => s
            .Cisim(0f, new[] { 460f, 830f, 1400f }, new[] { 1f, 0.9f, 0.25f }, new[] { 0.014f, 0.01f, 0.005f }, 0.002f, 2400f, 1f, 0.02f)
            .Yuksek(220f).Alcak(2200f).Bitir());

        // Çizgi romanda ilerleme: parmak ucu kalın kâğıda dokunur
        Ekle(SesAdi.Ileri, 4, 0.09f, 0.42f, 0.03f, 0.05f, (c, s) => s
            .Cisim(0f, new[] { 235f, 415f, 760f, 1280f }, new[] { 0.9f, 1f, 0.5f, 0.2f }, new[] { 0.03f, 0.026f, 0.016f, 0.009f }, 0.003f, 2200f, 0.9f, 0.04f)
            .Doku(0.006f, 0.06f, t => 1500f, 0.8f, t => Tumsek(t, 0f, 0.012f, 0.06f), 500f, new Vector2(0.002f, 0.007f), 0.3f)
            .Yuksek(140f).Alcak(3600f).Bitir());

        Ekle(SesAdi.MenuGeri, 3, 0.15f, 0.42f, 0.02f, 0.05f, (c, s) => s
            .Tik(0f, 2000f, 0.006f, 0.3f)
            .Cisim(0.004f, new[] { 233f, 466f, 930f }, new[] { 1f, 0.7f, 0.3f }, new[] { 0.045f, 0.035f, 0.02f }, 0.0025f, 3000f, 0.6f, 0.01f)
            .Cisim(0.05f, new[] { 175f, 349f, 700f }, new[] { 1f, 0.7f, 0.25f }, new[] { 0.055f, 0.045f, 0.025f }, 0.003f, 2500f, 0.8f, 0.01f)   // ikinci vuruş alçalır: geri
            .Oda(0.1f, 0.018f).Yuksek(140f).Alcak(4500f).Bitir());

        // Daktilo tuşu
        Ekle(SesAdi.Sayac, 3, 0.16f, 0.5f, 0.01f, 0.05f, (c, s) => s
            .Tik(0f, 3600f, 0.005f, 0.5f)
            .Cisim(0.009f, new[] { 235f, 520f, 1050f, 1760f, 3100f }, new[] { 1f, 0.7f, 0.5f, 0.4f, 0.25f }, new[] { 0.045f, 0.04f, 0.03f, 0.035f, 0.016f }, 0.0014f, 7000f, 1.2f, 0.015f)
            .Oda(0.15f, 0.02f).Yuksek(130f).Alcak(7000f).Bitir());

        Ekle(SesAdi.Bildirim, 2, 1.3f, 0.24f, 0.004f, 0.2f, (c, s) => s
            .Zil(0f, 1865f, 0.95f, 0.8f).Zil(0.13f, 1865f, 1.1f, 0.65f)
            .Oda(0.14f, 0.035f).Yuksek(150f).Alcak(8500f).Bitir(0.7f, 0.8f));

        // Kaşe: kapağın tıkı, masaya basış, yayın geri tepmesi
        Ekle(SesAdi.Damga, 3, 0.4f, 0.8f, 0.03f, 0.08f, (c, s) =>
        {
            Kase(s, 0.03f, 1f);
            return s.Tik(0f, 2200f, 0.007f, 0.2f).Oda(0.2f, 0.026f).Yuksek(50f).Alcak(6000f).Bitir(0.9f, 1.9f);
        });

        Ekle(SesAdi.Kagit, 4, 0.46f, 0.4f, 0.04f, 0.1f, (c, s) =>
        {
            float sak = s.Ara(0.2f, 0.24f), b = s.Ara(0.9f, 1.1f), dal = s.Ara(36f, 44f);
            return s.Doku(0f, 0.27f, t => (700f + 5200f * t) * b, 1.2f, t => Tumsek(t, 0f, 0.15f, 0.27f) * (0.65f + 0.35f * Mathf.Sin(2f * Mathf.PI * dal * t)), 260f, new Vector2(0.008f, 0.024f), 0.75f)   // sayfa dalgalanır
                .Citirti(0.03f, 0.2f, 12f, new Vector2(900f, 2600f), 0.008f, t => Tumsek(t, 0f, 0.12f, 0.2f), 0.2f)
                .Cisim(sak, new[] { 320f * b, 520f * b, 860f * b, 1400f * b }, new[] { 0.8f, 1f, 0.7f, 0.4f }, new[] { 0.035f, 0.032f, 0.022f, 0.014f }, 0.005f, 3500f, 0.6f, 0.05f)
                .Oda(0.12f, 0.022f).Yuksek(240f).Alcak(4800f).Bitir(0.8f, 1.2f);
        });

        // Tek tel, tahta gövde
        Ekle(SesAdi.Belirme, 4, 0.18f, 0.36f, 0.02f, 0.05f, (c, s) =>
        {
            float b = new[] { 0.9f, 1f, 1.12f, 1.25f }[c];   // karton kapak yukarı açılır
            return s.Cisim(0f, new[] { 330f * b, 560f * b, 940f * b, 1700f * b }, new[] { 1f, 0.8f, 0.5f, 0.3f }, new[] { 0.045f, 0.035f, 0.025f, 0.014f }, 0.002f, 5000f, 0.55f, 0.02f)
                .Egri(0f, t => b * (210f + 290f * Mathf.SmoothStep(0f, 1f, t / 0.055f)), 0.006f, 0.085f, 0.45f, 0.4f)
                .Tik(0.05f, 2300f, 0.006f, 0.12f)
                .Oda(0.14f, 0.02f).Yuksek(150f).Alcak(5000f).Bitir();
        });
    }

    // Ödüller: çekilen teller ve resepsiyon zili
    static void Oduller()
    {
        Ekle(SesAdi.Topla, 2, 0.5f, 0.33f, 0f, 0.05f, (c, s) => s
            .Tel(0f, G4, 0.16f, 0.6f).Tel(0.075f, D5, 0.3f, 0.75f, 3000f).Tel(0.078f, G5, 0.24f, 0.35f, 3000f)
            .Cisim(0f, new[] { 196f, 392f, 900f }, new[] { 0.8f, 0.6f, 0.3f }, new[] { 0.05f, 0.04f, 0.02f }, 0.002f, 3500f, 0.6f)
            .Oda(0.15f, 0.03f).Yuksek(120f).Alcak(6500f).Bitir(0.8f, 1.1f));

        Ekle(SesAdi.Parilti, 2, 1.2f, 0.5f, 0f, 0.15f, (c, s) => s
            // emzik: lastik çekilip bırakılır, iki tel, tek zil
            .Egri(0f, t => 300f * Mathf.Pow(2.1f, Mathf.Clamp01(t / 0.07f)) * (1f + 0.03f * Mathf.Sin(2f * Mathf.PI * 62f * t)), 0.012f, 0.075f, 0.35f, 0.5f)
            .Cisim(0.09f, new[] { 260f, 540f, 1100f, 1900f }, new[] { 1f, 0.8f, 0.4f, 0.2f }, new[] { 0.045f, 0.04f, 0.022f, 0.012f }, 0.002f, 4000f, 0.8f)
            .Tel(0.18f, G4, 0.2f, 0.8f, 2000f).Tel(0.182f, G4 / 2f, 0.2f, 0.5f, 1200f).Tel(0.32f, C5, 0.5f, 0.9f, 2000f).Tel(0.323f, C4, 0.5f, 0.6f, 1200f).Tel(0.326f, E5, 0.4f, 0.4f, 2000f)
            .Zil(0.32f, 2093f, 0.6f, 0.15f)
            .Oda(0.16f, 0.035f).Yuksek(110f).Alcak(5500f).Bitir(0.75f, 1f));

        // Küçük başarı: damga, üç nota, zil
        Ekle(SesAdi.IsaretOdul, 1, 1.9f, 0.58f, 0f, 0.3f, (c, s) =>
        {
            Kase(s, 0f, 0.5f);
            float[] nota = { G4, G4, C5 }, an = { 0.2f, 0.32f, 0.5f };
            for (int i = 0; i < 3; i++) s.Tel(an[i], nota[i], i < 2 ? 0.14f : 0.6f, 0.6f + 0.1f * i).Tel(an[i] + 0.004f, nota[i] / 2f, i < 2 ? 0.14f : 0.5f, 0.5f, 1500f);
            s.Tel(0.504f, E5, 0.6f, 0.5f).Tel(0.2f, C4 / 2f, 0.2f, 0.7f, 900f).Tel(0.5f, C4 / 2f, 0.6f, 0.9f, 900f);
            return s.Zil(0.72f, 2093f, 1f, 0.32f).Oda(0.16f, 0.035f).Yuksek(55f).Alcak(7500f).Bitir(0.8f, 1.2f);
        });

        // Görev tamam: daktilo, aksak küçük marş, zil, en sonda gecikmiş kuru damga
        Ekle(SesAdi.IsaretTamam, 1, 3f, 0.64f, 0f, 0.5f, (c, s) =>
        {
            for (int i = 0; i < 4; i++) Daktilo(s, 0.075f * i + (i == 3 ? 0.02f : 0f), 0.42f);
            // pizzicato: aksak, kendini biraz fazla ciddiye alan küçük marş
            float[] nota = { G4, C5, C5, E5, D5, G4, C5 }, an = { 0.42f, 0.6f, 0.72f, 0.84f, 1.02f, 1.2f, 1.38f }, sure = { 0.14f, 0.14f, 0.12f, 0.18f, 0.16f, 0.14f, 0.8f };
            for (int i = 0; i < nota.Length; i++) s.Tel(an[i] + s.Ara(-0.004f, 0.004f), nota[i], sure[i], 0.7f).Tel(an[i] + 0.005f, nota[i] / 2f, sure[i], 0.45f, 1500f);
            s.Tel(1.384f, E5, 0.8f, 0.5f).Tel(1.388f, G5, 0.7f, 0.35f);
            float[] bas = { C4 / 2f, G4 / 4f, C4 / 2f, G4 / 4f, C4 / 4f }, basAn = { 0.6f, 0.84f, 1.02f, 1.2f, 1.38f };
            for (int i = 0; i < bas.Length; i++) s.Tel(basAn[i], bas[i], i < 4 ? 0.2f : 0.9f, 1.1f, 800f);
            s.Zil(1.62f, 2093f, 1.1f, 0.34f);
            Kase(s, 2.1f, 1.15f);   // memur en sonda damgayı vurur
            return s.Oda(0.16f, 0.04f).Yuksek(45f).Alcak(7500f).Bitir(0.88f, 1.4f);
        });

        Ekle(SesAdi.Olmadi, 2, 0.55f, 0.52f, 0f, 0.1f, (c, s) => s
            .Tel(0f, E4, 0.12f, 0.8f, 1500f).Cisim(0f, new[] { 165f, 330f, 700f }, new[] { 1f, 0.7f, 0.4f }, new[] { 0.05f, 0.04f, 0.02f }, 0.003f, 2500f, 0.5f)
            // ikinci tel gevşer, tahta kapanır
            .Tel(0.16f, c == 0 ? 220f : 208f, 0.2f, 0.9f, 1200f)
            .Egri(0.165f, t => (c == 0 ? 220f : 208f) * (1f - 0.2f * Mathf.SmoothStep(0f, 1f, (t - 0.05f) / 0.16f)), 0.008f, 0.2f, 0.28f, 0.6f)
            .Cisim(0.16f, new[] { 140f, 285f, 590f, 980f }, new[] { 1f, 0.8f, 0.5f, 0.25f }, new[] { 0.07f, 0.06f, 0.035f, 0.02f }, 0.003f, 2500f, 0.6f)
            .Oda(0.12f, 0.026f).Yuksek(90f).Alcak(3400f).Bitir(0.8f, 1.4f));
    }

    // Storky: lastik, kumaş, tahta
    static void Hareket()
    {
        Ekle(SesAdi.AdimSert, 8, 0.11f, 0.38f, 0.03f, 0.09f, (c, s) =>
        {
            // geniş lastik palet: topuk oturur, uç arkasından yumuşakça kapanır. Tizi yok: saniyede beş kez duyulur
            float uc = s.Ara(0.012f, 0.02f), b = s.Ara(0.92f, 1.08f);
            float[] f = { 145f * b, 230f * b, 360f * b, 550f * b, 840f * b };
            return s.Cisim(0f, f, new[] { 0.55f, 0.9f, 1f, 0.35f, 0.1f }, new[] { 0.05f, 0.046f, 0.036f, 0.02f, 0.01f }, s.Ara(0.006f, 0.008f), 1100f, 0.8f, 0.08f)
                .Cisim(uc, f, new[] { 0.3f, 0.7f, 1f, 0.5f, 0.15f }, new[] { 0.022f, 0.024f, 0.022f, 0.015f, 0.009f }, 0.005f, 1500f, s.Ara(0.35f, 0.55f), 0.1f)
                .Yuksek(90f).Alcak(1300f).Bitir(0.8f, 1.2f);
        });

        Ekle(SesAdi.AdimYumusak, 8, 0.12f, 0.55f, 0.04f, 0.09f, (c, s) =>
        {
            float b = s.Ara(0.9f, 1.1f);
            return s.Cisim(0f, new[] { 135f * b, 215f * b, 330f * b, 500f * b }, new[] { 0.55f, 0.9f, 1f, 0.3f }, new[] { 0.05f, 0.046f, 0.036f, 0.02f }, 0.009f, 800f, 0.8f, 0.1f)
                .Doku(0.002f, 0.09f, _ => 850f * b, 0.8f, t => Tumsek(t, 0f, 0.028f, 0.09f), 340f, new Vector2(0.005f, 0.015f), s.Ara(0.45f, 0.7f))   // ezilen otlar
                .Yuksek(90f).Alcak(1500f).Bitir(0.8f, 1.2f);
        });

        Ekle(SesAdi.KanatVurus, 6, 0.44f, 0.72f, 0.05f, 0.15f, (c, s) =>
        {
            // branda silkelenir gibi: kumaş dolar, gerilince tok bir "fup", sonra tüyler toplanır
            float an = s.Ara(0.085f, 0.11f), b = s.Ara(0.88f, 1.14f);
            return s.Doku(0f, 0.3f, t => 250f * b + 330f * Tumsek(t, -0.04f, an, 0.28f), 0.9f, t => Tumsek(t, 0f, an, 0.27f), 240f, new Vector2(0.016f, 0.05f), 0.8f)
                .Cisim(an - 0.014f, new[] { 118f * b, 182f * b, 275f * b, 410f * b }, new[] { 0.9f, 1f, 0.7f, 0.3f }, new[] { 0.13f, 0.11f, 0.07f, 0.04f }, 0.014f, 800f, 0.7f, 0.08f)
                .Doku(an + 0.07f, 0.16f, t => Mathf.Lerp(850f, 600f, t / 0.15f), 1f, t => Tumsek(t, 0f, 0.03f, 0.15f), 170f, new Vector2(0.01f, 0.03f), 0.3f)
                .Oda(0.1f, 0.02f).Yuksek(85f).Alcak(1700f).Bitir(0.8f, 1.5f);
        });

        // Frende tutunma: kanat vuruşunun yarı süreye sığan küçüğü (aynı katmanlar). Saniyede üç dört kez çalar; tepe kanat inerken gelir
        Ekle(SesAdi.FrenKanat, 8, 0.24f, 0.5f, 0.05f, 0.12f, (c, s) =>
        {
            float an = s.Ara(0.042f, 0.054f), b = s.Ara(1.02f, 1.28f);
            return s.Doku(0f, 0.16f, t => 270f * b + 340f * Tumsek(t, -0.02f, an, 0.15f), 0.9f, t => Tumsek(t, 0f, an, 0.15f), 400f, new Vector2(0.01f, 0.03f), 1f)
                .Cisim(an - 0.012f, new[] { 125f * b, 190f * b, 285f * b, 420f * b }, new[] { 0.7f, 1f, 0.7f, 0.3f }, new[] { 0.06f, 0.055f, 0.04f, 0.025f }, 0.012f, 700f, 0.4f, 0.08f)
                .Doku(an + 0.035f, 0.1f, t => Mathf.Lerp(850f, 600f, t / 0.1f), 1f, t => Tumsek(t, 0f, 0.02f, 0.095f), 260f, new Vector2(0.008f, 0.022f), 0.35f)
                .Oda(0.1f, 0.02f).Yuksek(100f).Alcak(1700f).Bitir(0.8f, 1.5f);
        });

        Ekle(SesAdi.Konma, 4, 0.4f, 0.55f, 0.04f, 0.15f, (c, s) =>
        {
            float ara = s.Ara(0.05f, 0.075f), b = s.Ara(0.92f, 1.08f);
            float[] f = { 98f * b, 165f * b, 285f * b, 500f * b, 860f * b, 1450f * b }, g = { 1f, 1f, 0.8f, 0.5f, 0.3f, 0.12f }, d = { 0.06f, 0.055f, 0.04f, 0.028f, 0.018f, 0.01f };
            return s.Cisim(0f, f, g, d, 0.005f, 2000f, 1f, 0.08f).Cisim(ara, f, g, d, 0.004f, 2600f, 0.8f, 0.12f)
                .Doku(ara + 0.05f, 0.25f, t => Mathf.Lerp(1100f, 600f, t / 0.22f), 0.7f, t => Tumsek(t, 0f, 0.05f, 0.24f), 230f, new Vector2(0.006f, 0.022f), 1f)
                .Oda(0.12f, 0.02f).Yuksek(60f).Alcak(4000f).Bitir(0.8f, 1.5f);
        });

        Ekle(SesAdi.Carpma, 4, 0.75f, 0.57f, 0.04f, 0.15f, (c, s) =>
        {
            // boş tahta kutu "bonk", arkasından yaylanan cetvel gibi "doyoyoyn"
            float b = s.Ara(0.88f, 1.14f), l = 175f * b;
            return s.Cisim(0f, new[] { 232f * b, 455f * b, 690f * b, 1090f * b, 1640f * b, 2500f * b }, new[] { 1f, 0.8f, 0.6f, 0.4f, 0.25f, 0.15f }, new[] { 0.16f, 0.12f, 0.08f, 0.05f, 0.03f, 0.016f }, 0.0025f, 3500f, 0.8f, 0.03f)
                .Egri(0.04f, t => l * (1f + 0.35f * t) * (1f + 0.4f * Mathf.Exp(-t / 0.25f) * Mathf.Sin(2f * Mathf.PI * (10f + 9f * t) * t)), 0.01f, 0.55f, 0.75f, 0.7f)
                .Oda(0.2f, 0.028f).Yuksek(90f).Alcak(5000f).Bitir(0.9f, 1.8f);
        });

        Ekle(SesAdi.Pat, 4, 0.32f, 0.75f, 0.04f, 0.08f, (c, s) =>
        {
            float b = s.Ara(0.88f, 1.16f);
            return s.Doku(0f, 0.035f, t => 900f + 20000f * t, 1.2f, t => t / 0.035f, 900f, new Vector2(0.001f, 0.003f), 0.6f)   // mantarın gıcırtısı
                .Cisim(0.035f, new[] { 175f * b, 430f * b, 610f * b, 1240f * b, 2100f * b }, new[] { 0.9f, 1f, 0.8f, 0.4f, 0.25f }, new[] { 0.05f, 0.075f, 0.06f, 0.03f, 0.016f }, 0.0012f, 6000f, 1.3f, 0.04f)
                .Gurultu(0.035f, 0.05f, t => Mathf.Lerp(1800f, 700f, t / 0.04f), 0.7f, Vurus(0.0008f, 0.03f), 0.9f)
                .Oda(0.24f, 0.028f).Yuksek(90f).Alcak(6000f).Bitir(0.9f, 1.8f);
        });

        Ekle(SesAdi.KundakAl, 4, 0.56f, 0.26f, 0.03f, 0.1f, (c, s) =>
        {
            float b = s.Ara(0.94f, 1.08f), sil = s.Ara(0.11f, 0.13f);
            // çarşaf: bez kavranınca hışırdar, havalanıp dolar, ağırlık binince toplanır. Taneler uzun ve sık: kısa taneler kâğıt gibi çıtırdar
            return s.Doku(0f, 0.24f, t => (420f + 800f * Mathf.SmoothStep(0f, 1f, t / 0.14f)) * b, 0.7f, t => Tumsek(t, 0f, 0.09f, 0.23f), 1100f, new Vector2(0.014f, 0.045f), 0.9f)
                .Doku(sil, 0.26f, t => (200f + 230f * Tumsek(t, -0.03f, 0.08f, 0.24f)) * b, 0.8f, t => Tumsek(t, 0f, 0.08f, 0.25f), 500f, new Vector2(0.02f, 0.06f), 1.5f)
                .Doku(sil + 0.05f, 0.34f, t => Mathf.Lerp(1250f, 520f, t / 0.32f) * b, 0.7f, t => Tumsek(t, 0f, 0.07f, 0.33f) * (0.75f + 0.25f * Mathf.Sin(2f * Mathf.PI * 13f * t)), 900f, new Vector2(0.014f, 0.045f), 0.8f)
                .Cisim(sil + 0.09f, new[] { 132f * b, 205f * b, 310f * b }, new[] { 0.8f, 1f, 0.6f }, new[] { 0.09f, 0.075f, 0.045f }, 0.024f, 500f, 0.55f, 0.05f)
                .Yuksek(120f).Alcak(1500f).Bitir(0.8f, 1.1f);
        });

        // Kapı: kol, dil, menteşenin kısa gıcırtısı, açılan kanadın havası
        Ekle(SesAdi.KapiAc, 3, 0.8f, 0.5f, 0.02f, 0.3f, (c, s) =>
        {
            float b = s.Ara(0.94f, 1.07f);
            // kol iner, dil çekilir: iki ayrı tık
            s.Cisim(0f, new[] { 240f * b, 520f * b, 940f * b, 1650f * b }, new[] { 0.6f, 1f, 0.8f, 0.4f }, new[] { 0.035f, 0.028f, 0.02f, 0.012f }, 0.0018f, 3400f, 0.8f)
                .Cisim(0.075f, new[] { 175f * b, 380f * b, 720f * b, 1850f * b }, new[] { 0.9f, 1f, 0.7f, 0.4f }, new[] { 0.05f, 0.04f, 0.026f, 0.012f }, 0.0022f, 3200f, 0.9f);
            // menteşe takılıp kayar: takılmalar sıklaşınca "iiyk" diye incelir, kapı durunca seyrelir
            for (float t = 0f; t < 0.44f; )
            {
                float yol = Tumsek(t, -0.03f, 0.2f, 0.45f);
                s.Cisim(0.17f + t, new[] { 430f * b, 760f * b, 1180f * b, 1720f * b }, new[] { 0.6f, 1f, 0.7f, 0.3f }, new[] { 0.016f, 0.014f, 0.01f, 0.006f }, 0.0014f, 2600f, 0.3f * yol * s.Ara(0.55f, 1f), 0.015f);
                t += s.Ara(0.86f, 1.16f) / Mathf.Lerp(48f, 132f, yol);
            }
            return s.Doku(0.16f, 0.5f, t => 200f + 170f * Tumsek(t, 0f, 0.22f, 0.49f), 0.8f, t => Tumsek(t, 0f, 0.2f, 0.49f), 500f, new Vector2(0.025f, 0.07f), 0.5f)
                .Oda(0.14f, 0.026f).Yuksek(90f).Alcak(2800f).Bitir(0.8f, 1.2f);
        });

        // Arkadan kapanış: hava sıkışır, tahta tok oturur, dil yerine düşer
        Ekle(SesAdi.KapiKapan, 3, 0.42f, 0.8f, 0.03f, 0.3f, (c, s) =>
        {
            float b = s.Ara(0.94f, 1.07f);
            return s.Doku(0f, 0.12f, t => 240f + 1500f * t, 0.8f, t => Tumsek(t, 0f, 0.095f, 0.12f), 260f, new Vector2(0.014f, 0.04f), 0.7f)
                .Cisim(0.1f, new[] { 88f * b, 136f * b, 212f * b, 335f * b, 540f * b, 860f * b }, new[] { 0.9f, 1f, 0.8f, 0.5f, 0.25f, 0.1f }, new[] { 0.1f, 0.095f, 0.07f, 0.045f, 0.028f, 0.016f }, 0.007f, 1400f, 1f, 0.05f)
                .Tik(0.135f, 1500f, 0.01f, 0.22f).Cisim(0.137f, new[] { 260f * b, 480f * b, 850f * b }, new[] { 1f, 0.8f, 0.4f }, new[] { 0.035f, 0.028f, 0.016f }, 0.003f, 2200f, 0.35f)
                .Oda(0.16f, 0.028f).Yuksek(65f).Alcak(2800f).Bitir(0.85f, 1.4f);
        });
    }

    // Hava
    static void Hava()
    {
        // Sesi, perdesi ve süzgeci oyunda hıza göre değişir (StorkySesleri)
        Ekle(SesAdi.UcusRuzgari, 1, 10f, 0.2f, 0f, 0f, (c, s) => s
            .DonguGurultusu(t => 190f + 35f * Dalga(t, 10f, 1, 0f), 0.6f, t => 1f + 0.15f * Dalga(t, 10f, 2, 0.1f), 1f)
            .Doku(0f, 10f, t => 380f + 80f * Dalga(t, 10f, 2, 0.6f), 0.6f, t => 1f + 0.2f * Dalga(t, 10f, 3, 0.4f), 34f, new Vector2(0.1f, 0.45f), 0.5f, true)
            .Doku(0f, 10f, t => 760f + 120f * Dalga(t, 10f, 3, 0.2f), 0.7f, t => 1f + 0.2f * Dalga(t, 10f, 1, 0.7f), 34f, new Vector2(0.08f, 0.3f), 0.2f, true)
            .Yuksek(70f, true).Alcak(1500f, true).Bitir(0.7f, 1f, true), true);

        // Sürekli yükseliyormuş gibi: tırmanan dört bant sırayla girip çıkar
        Ekle(SesAdi.TermikRuzgar, 1, 8f, 0.23f, 0f, 0f, (c, s) =>
        {
            for (int b = 0; b < 4; b++)
            {
                float faz = b / 4f;
                s.DonguGurultusu(t => 200f * Mathf.Pow(2f, 1.8f * Mathf.Repeat(t / 8f + faz, 1f)), 1.1f, t => Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Repeat(t / 8f + faz, 1f)), 2f), 0.8f);
            }
            return s.Doku(0f, 8f, t => 420f, 0.7f, t => 1f, 26f, new Vector2(0.15f, 0.6f), 0.7f, true)   // yanından geçen ılık hava
                .Yuksek(90f, true).Alcak(1200f, true).Bitir(0.7f, 1f, true);
        }, true);
    }

    // Su: kabarcık, perdesi hızla yükselen kısa bir tondur
    static SesSentezi Kabarcik(SesSentezi s, float bas, float f, float sonum, float guc) =>
        s.Egri(bas, t => f * (1f + 0.9f * Mathf.Clamp01(t / (sonum * 0.8f))), 0.002f, sonum, guc, 0.08f);

    static void Su()
    {
        Ekle(SesAdi.SuyaDusme, 3, 1.2f, 0.8f, 0.04f, 0.3f, (c, s) =>
        {
            // göbek şapı, içeri çöken hava, dökülen damlalar
            float blop = s.Ara(0.1f, 0.13f), b = s.Ara(0.9f, 1.12f);
            s.Cisim(0f, new[] { 104f * b, 168f * b, 280f * b, 460f * b, 800f * b, 1400f * b }, new[] { 1f, 1f, 0.7f, 0.5f, 0.35f, 0.15f }, new[] { 0.12f, 0.1f, 0.06f, 0.04f, 0.03f, 0.02f }, 0.006f, 2500f, 0.75f, 0.06f)
                .Doku(0f, 0.55f, t => Mathf.Lerp(1100f, 480f, t / 0.5f), 0.7f, t => Tumsek(t, 0f, 0.06f, 0.52f), 240f, new Vector2(0.01f, 0.04f), 0.7f)
                .Egri(blop, t => 105f * b * (1f + 2.4f * Mathf.Pow(Mathf.Clamp01(t / 0.12f), 1.4f)), 0.02f, 0.13f, 0.6f, 0.3f);
            for (int i = 0; i < 16; i++) Kabarcik(s, blop + 0.05f + 0.85f * Mathf.Pow(i / 16f, 1.4f) + s.Ara(0f, 0.04f), s.Ara(300f, 820f) * (1f + 0.3f * i / 16f), s.Ara(0.022f, 0.045f), s.Ara(0.08f, 0.26f) * (1f - 0.045f * i));
            return s.Oda(0.16f, 0.035f).Yuksek(65f).Alcak(3200f).Bitir(0.9f, 1.7f);
        });

        Ekle(SesAdi.SuSicrama, 5, 0.45f, 0.45f, 0.06f, 0.12f, (c, s) =>
        {
            float b = s.Ara(0.88f, 1.14f);
            s.Cisim(0f, new[] { 240f * b, 430f * b, 760f * b, 1300f * b }, new[] { 0.7f, 1f, 0.6f, 0.25f }, new[] { 0.035f, 0.032f, 0.022f, 0.014f }, 0.005f, 2500f, 0.7f, 0.1f)
                .Doku(0f, 0.24f, t => Mathf.Lerp(1200f, 700f, t / 0.2f), 0.8f, t => Tumsek(t, 0f, 0.03f, 0.23f), 260f, new Vector2(0.006f, 0.022f), 0.55f);
            for (int i = 0; i < 9; i++) Kabarcik(s, 0.02f + 0.034f * i + s.Ara(0f, 0.025f), s.Ara(400f, 1050f), s.Ara(0.016f, 0.032f), s.Ara(0.12f, 0.34f) * (1f - 0.07f * i));
            return s.Oda(0.12f, 0.028f).Yuksek(140f).Alcak(3600f).Bitir(0.8f, 1.4f);
        });

        Ekle(SesAdi.SuSiyirma, 1, 4f, 0.25f, 0f, 0f, (c, s) =>
        {
            s.DonguGurultusu(t => 480f + 90f * Dalga(t, 4f, 7, 0f), 1f, t => 1f + 0.3f * Dalga(t, 4f, 9, 0.2f), 0.35f);
            // ayak ucunda art arda çırpınan küçük dalgalar; dikişe taşmasın diye son 0,2 sn'ye konmaz
            for (int i = 0; i < 26; i++)
            {
                float an = 3.8f * (i + s.Ara(0f, 0.9f)) / 26f, f = s.Ara(520f, 950f), g = s.Ara(0.5f, 1f);
                s.Doku(an, 0.13f, t => f * (1.5f - 3f * t), 1.1f, t => Tumsek(t, 0f, 0.025f, 0.13f), 280f, new Vector2(0.006f, 0.02f), 1.1f * g);
                if (i % 3 == 0) Kabarcik(s, an + 0.05f, s.Ara(480f, 800f), s.Ara(0.025f, 0.04f), 0.22f * g);
            }
            return s.Yuksek(180f, true).Alcak(1700f, true).Bitir(0.7f, 1f, true);
        }, true);
    }
}
