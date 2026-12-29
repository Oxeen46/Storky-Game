using System;
using UnityEngine;

// Efektlerin yapı taşları: tek kanallı bir kayıt üstüne katman katman ses ekler. Dosya ve kayıt kullanmaz; her şey hesapla üretilir.
// Süreler saniye, sönümler "−40 dB'ye inme süresi"dir. Aynı tohum hep aynı sesi verir.
public class SesSentezi
{
    public const int Hiz = 44100;
    public float[] x;
    public readonly System.Random rng;

    public SesSentezi(float sure, int tohum)
    {
        x = new float[(int)(sure * Hiz)];
        rng = new System.Random(tohum);
    }

    // Rastgelelik
    public float Ara(float a, float b) => a + (b - a) * (float)rng.NextDouble();
    public float Oyna(float deger, float oran) => deger * Ara(1f - oran, 1f + oran);

    static float Zarf(float t, float atak, float sonum) =>
        t < 0f ? 0f : (t < atak ? 0.5f - 0.5f * Mathf.Cos(Mathf.PI * t / atak) : 1f) * Mathf.Exp(-4.6f * Mathf.Max(0f, t - atak) / sonum);

    // Lastik gövde: perdesi f0'dan f1'e kayan yumuşak dalga (ucgen: 0 sinüs, 1 üçgen)
    public SesSentezi Govde(float bas, float f0, float f1, float kayma, float atak, float sonum, float guc, float ucgen = 0f)
    {
        int i0 = (int)(bas * Hiz), n = (int)((atak + sonum * 1.6f) * Hiz);
        double faz = 0;
        for (int i = 0; i < n && i0 + i < x.Length; i++)
        {
            float t = i / (float)Hiz, f = f1 * Mathf.Pow(f0 / f1, Mathf.Exp(-3.5f * t / kayma));
            faz += f / Hiz;
            float s = Mathf.Sin((float)(faz % 1.0) * 2f * Mathf.PI), u = 2f / Mathf.PI * Mathf.Asin(s);
            x[i0 + i] += Mathf.Lerp(s, u, ucgen) * Zarf(t, atak, sonum) * guc;
        }
        return this;
    }

    // Perdesi verilen eğriyi izleyen dalga (esneme, sarkma)
    public SesSentezi Egri(float bas, Func<float, float> frekans, float atak, float sonum, float guc, float ikinci = 0f)
    {
        int i0 = (int)(bas * Hiz), n = (int)((atak + sonum * 1.6f) * Hiz);
        double faz = 0;
        for (int i = 0; i < n && i0 + i < x.Length; i++)
        {
            float t = i / (float)Hiz;
            faz += frekans(t) / Hiz;
            float a = (float)(faz % 1.0) * 2f * Mathf.PI;
            x[i0 + i] += (Mathf.Sin(a) + ikinci * Mathf.Sin(2f * a + 0.4f)) * Zarf(t, atak, sonum) * guc;
        }
        return this;
    }

    // Vurulan cisim: kök frekansın katlarında çınlayan, her biri kendi süresinde sönen tınılar
    public SesSentezi Vur(float bas, float kok, float[] katlar, float[] gucler, float[] sonumler, float guc, float atak = 0.0012f)
    {
        for (int m = 0; m < katlar.Length; m++)
        {
            float f = kok * katlar[m];
            if (f > 15000f) continue;
            int i0 = (int)(bas * Hiz), n = (int)((atak + sonumler[m] * 1.6f) * Hiz);
            float w = 2f * Mathf.PI * f / Hiz, faz = Ara(0f, 0.6f);
            for (int i = 0; i < n && i0 + i < x.Length; i++)
                x[i0 + i] += Mathf.Sin(w * i + faz) * Zarf(i / (float)Hiz, atak, sonumler[m]) * gucler[m] * guc;
        }
        return this;
    }

    // Gerçek cisim: kısa ve düzensiz bir temas (temas sn), cismin bütün tınılarını birden uyarır. Saf dalgadan farkı her vuruşun dokulu olmasıdır.
    // parlak: temasın tizi (Hz). sapma: tınıların vuruştan vuruşa oynaması
    public SesSentezi Cisim(float bas, float[] f, float[] gucler, float[] sonumler, float temas, float parlak, float guc, float sapma = 0.04f)
    {
        int i0 = (int)(bas * Hiz), nt = Mathf.Max(8, (int)(temas * Hiz));
        var uyari = new float[nt];
        float lp = 0f, k = 1f - Mathf.Exp(-2f * Mathf.PI * parlak / Hiz);
        for (int i = 0; i < nt; i++)
        {
            float z = Mathf.Sin(Mathf.PI * (i + 0.5f) / nt);
            lp += (Ara(-1f, 1f) * 0.75f + 0.55f - lp) * k;
            uyari[i] = lp * z * z;
        }
        for (int m = 0; m < f.Length; m++)
        {
            float w = 2f * Mathf.PI * Oyna(f[m], sapma) / Hiz, r = Mathf.Exp(-4.6f / (Oyna(sonumler[m], sapma * 2f) * Hiz));
            float a1 = 2f * r * Mathf.Cos(w), a2 = -r * r, b = Mathf.Sin(w), y1 = 0f, y2 = 0f;
            // Temasın bu tınıya verdiği güç ölçülüp bölünür: tarifteki güç, çıkan güçtür (yoksa bas hep baskın çıkar)
            float re = 0f, im = 0f;
            for (int i = 0; i < nt; i++) { re += uyari[i] * b * Mathf.Cos(w * i); im += uyari[i] * b * Mathf.Sin(w * i); }
            float g = gucler[m] * guc * Ara(0.8f, 1.15f) * b / (Mathf.Sqrt(re * re + im * im) + 1e-4f);
            int n = Mathf.Min(x.Length - i0, nt + (int)(sonumler[m] * 1.7f * Hiz));
            for (int i = 0; i < n; i++)
            {
                float y = (i < nt ? uyari[i] * b : 0f) + a1 * y1 + a2 * y2;
                y2 = y1; y1 = y;
                x[i0 + i] += y * g;
            }
        }
        return this;
    }

    // Taneli doku: kumaş, kâğıt, köpük. Gürültü, rastgele aralıklı küçük tanelere bölünür (tane: saniyedeki sayı, boy: sn)
    public SesSentezi Doku(float bas, float sure, Func<float, float> frekans, float q, Func<float, float> zarf, float tane, Vector2 boy, float guc, bool dongu = false)
    {
        int i0 = (int)(bas * Hiz), n = Mathf.Min((int)(sure * Hiz), x.Length - i0), adet = (int)(tane * sure);
        var g = new float[n];
        for (int j = 0; j < adet; j++)
        {
            int b = (int)(Ara(0f, 1f) * n), l = (int)(Ara(boy.x, boy.y) * Hiz);
            float a = Mathf.Pow(Ara(0.15f, 1f), 2f);
            for (int i = 0; i < l; i++)
            {
                int k = b + i;
                if (k >= n) { if (dongu) k -= n; else break; }
                float u = i / (float)l;
                g[k] += a * Mathf.Min(1f, u * 5f) * (1f - u) * (1f - u);
            }
        }
        float s1 = 0f, s2 = 0f, d = 1f / q, p0 = 0f, p1 = 0f, p2 = 0f;
        var gurultu = new float[n];
        for (int i = 0; i < n; i++) gurultu[i] = Ara(-1f, 1f);
        for (int tur = dongu ? 0 : 1; tur < 2; tur++)
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hiz, s = Bant(Pembe(gurultu[i], ref p0, ref p1, ref p2) * g[i], frekans(t), d, ref s1, ref s2);
                if (tur == 1) x[i0 + i] += s * zarf(t) * guc;
            }
        return this;
    }

    // Çıtırtı: rastgele anlarda çok küçük cisim vuruşları. Kâğıt, yaprak ve karton gürültüden değil bunlardan oluşur
    public SesSentezi Citirti(float bas, float sure, float adet, Vector2 f, float sonum, Func<float, float> zarf, float guc)
    {
        int n = (int)adet;
        for (int i = 0; i < n; i++)
        {
            float t = sure * (i + Ara(0f, 1f)) / n, a = f.x * Mathf.Pow(f.y / f.x, Ara(0f, 1f)), g = zarf(t) * Mathf.Pow(Ara(0.25f, 1f), 2f);
            if (g < 0.01f) continue;
            Cisim(bas + t, new[] { a, a * 1.63f, a * 2.7f }, new[] { 1f, 0.6f, 0.25f }, new[] { sonum, sonum * 0.7f, sonum * 0.4f }, 0.0012f, 5000f, guc * g, 0.1f);
        }
        return this;
    }

    // Çekilen tel (pizzicato): kısa, tahta gövdeli nota
    public SesSentezi Tel(float bas, float f, float sonum, float guc, float parlak = 2600f)
    {
        int i0 = (int)(bas * Hiz), n = Mathf.Min(x.Length - i0, (int)(sonum * 1.8f * Hiz));
        float gec = Hiz / f - 0.5f;
        int boy = (int)gec + 2;
        var hat = new float[boy];
        float lp = 0f, k = 1f - Mathf.Exp(-2f * Mathf.PI * parlak / Hiz), ort = 0f;
        for (int i = 0; i < boy; i++) { lp += (Ara(-1f, 1f) - lp) * k; hat[i] = lp; ort += lp / boy; }
        // telin ucuna yakın çekiş: tarak etkisi tınıyı yumuşatır
        var cekis = (float[])hat.Clone();
        int uc = Mathf.Max(1, boy / 6);
        for (int i = 0; i < boy; i++) hat[i] = cekis[i] - cekis[(i + boy - uc) % boy];
        float kayip = Mathf.Exp(-4.6f / (sonum * f)), onceki = 0f, kesir = gec - (int)gec;
        float g1 = 0f, g2 = 0f, h1 = 0f, h2 = 0f;
        for (int i = 0; i < n; i++)
        {
            float a = hat[(i + boy - (int)gec) % boy], b = hat[(i + boy * 2 - (int)gec - 1) % boy];
            float c = Mathf.Lerp(a, b, kesir), y = i < boy ? hat[i] : 0.5f * (c + onceki) * kayip;
            onceki = c;
            hat[i % boy] = y;
            float govde = Bant(y, 230f, 0.5f, ref g1, ref g2) * 0.9f + Bant(y, 480f, 0.6f, ref h1, ref h2) * 0.5f;
            x[i0 + i] += (y * 0.55f + govde) * guc * 1.6f * Mathf.Min(1f, i / 40f);
        }
        return this;
    }

    // Hazır malzemeler
    static readonly float[] tahtaKat = { 1f, 2.76f, 5.4f }, marimbaKat = { 1f, 3.98f, 9.6f }, zilKat = { 1f, 2.0f, 2.756f, 4.07f, 5.404f };
    public SesSentezi Tahta(float bas, float f, float sonum, float guc) => Vur(bas, f, tahtaKat, new[] { 1f, 0.45f, 0.16f }, new[] { sonum, sonum * 0.45f, sonum * 0.2f }, guc);

    // Marimba notası: tokmak teması, tahta tını, altında boru
    public SesSentezi Marimba(float bas, float f, float sonum, float guc)
    {
        Gurultu(bas, 0.02f, _ => 1500f, 1f, t => Zarf(t, 0.001f, 0.012f), guc * 0.35f);
        Vur(bas, f, marimbaKat, new[] { 1f, 0.2f, 0.05f }, new[] { sonum, sonum * 0.22f, sonum * 0.07f }, guc, 0.002f);
        return Vur(bas, f * 1.003f, new[] { 1f }, new[] { 0.35f }, new[] { sonum * 1.25f }, guc, 0.006f);
    }

    // Resepsiyon zili: düğmenin tahtaya basılması, sonra ince pirinç kubbe. Birbirine çok yakın çift tınılar canlı titreşim verir
    public SesSentezi Zil(float bas, float f, float sonum, float guc)
    {
        Cisim(bas, new[] { 310f, 690f, 1450f }, new[] { 1f, 0.6f, 0.3f }, new[] { 0.03f, 0.018f, 0.01f }, 0.002f, 5000f, guc * 0.35f);
        return Cisim(bas + 0.011f, new[] { f, f * 1.0026f, f * 2.41f, f * 2.416f, f * 4.12f, f * 6.05f },
            new[] { 0.9f, 0.55f, 0.32f, 0.2f, 0.13f, 0.05f }, new[] { sonum, sonum * 0.85f, sonum * 0.45f, sonum * 0.4f, sonum * 0.18f, sonum * 0.07f }, 0.0012f, 9000f, guc, 0.0004f);
    }

    // Masa: üstüne bir şey vurulunca çıkan tok ses
    public static readonly float[] MasaF = { 92f, 141f, 205f, 318f, 470f, 735f, 1120f }, MasaG = { 1f, 0.9f, 0.7f, 0.45f, 0.3f, 0.18f, 0.1f }, MasaS = { 0.11f, 0.1f, 0.085f, 0.06f, 0.042f, 0.028f, 0.016f };
    public SesSentezi Masa(float bas, float temas, float parlak, float guc) => Cisim(bas, MasaF, MasaG, MasaS, temas, parlak, guc);

    // Kuru tık (kalem, kilit, daktilo dişlisi): küçük sert parça
    public SesSentezi Tik(float bas, float f, float sonum, float guc) =>
        Cisim(bas, new[] { f * 0.42f, f * 0.71f, f, f * 1.53f }, new[] { 0.5f, 0.8f, 1f, 0.4f }, new[] { sonum * 2.4f, sonum * 1.8f, sonum * 1.3f, sonum }, 0.0009f, 9000f, guc);

    // Filtreli gürültü: merkez frekansı zamanla değişen bant. pembe: tizi baştan az, yumuşak gürültü
    public SesSentezi Gurultu(float bas, float sure, Func<float, float> frekans, float q, Func<float, float> zarf, float guc, bool pembe = false)
    {
        int i0 = (int)(bas * Hiz), n = (int)(sure * Hiz);
        float a = 0f, b = 0f, p0 = 0f, p1 = 0f, p2 = 0f, k = 1f / q;
        for (int i = 0; i < n && i0 + i < x.Length; i++)
        {
            float t = i / (float)Hiz, g = Ara(-1f, 1f);
            if (pembe) g = Pembe(g, ref p0, ref p1, ref p2);
            x[i0 + i] += Bant(g, frekans(t), k, ref a, ref b) * zarf(t) * guc;
        }
        return this;
    }

    static float Pembe(float g, ref float p0, ref float p1, ref float p2)
    {
        p0 = 0.99765f * p0 + g * 0.099046f;
        p1 = 0.963f * p1 + g * 0.2965164f;
        p2 = 0.57f * p2 + g * 1.0526913f;
        return (p0 + p1 + p2 + g * 0.1848f) * 0.4f;
    }

    // Durum değişkenli bant geçiren süzgeç (tepe kazancı 1); frekansı her örnekte değişebilir
    static float Bant(float g, float f, float k, ref float a, ref float b)
    {
        float w = Mathf.Tan(Mathf.PI * Mathf.Clamp(f, 20f, 18000f) / Hiz), d = 1f / (1f + w * (w + k));
        float v1 = d * (a + w * (g - b)), v2 = b + w * v1;
        a = 2f * v1 - a;
        b = 2f * v2 - b;
        return v1 * k;
    }

    // Kusursuz döngü: aynı gürültü iki tur süzülür, ikincisi yazılır; süzgecin sonu başına tam oturur. frekans ve zarf döngüyle dönemli olmalı
    public SesSentezi DonguGurultusu(Func<float, float> frekans, float q, Func<float, float> zarf, float guc)
    {
        int n = x.Length;
        var g = new float[n];
        for (int i = 0; i < n; i++) g[i] = Ara(-1f, 1f);
        float a = 0f, b = 0f, p0 = 0f, p1 = 0f, p2 = 0f, k = 1f / q;
        for (int i = 0; i < n * 2; i++)
        {
            float t = i % n / (float)Hiz, s = Bant(Pembe(g[i % n], ref p0, ref p1, ref p2), frekans(t), k, ref a, ref b);
            if (i >= n) x[i - n] += s * zarf(t) * guc;
        }
        return this;
    }

    // Oda: birkaç erken yansıma ve kısa, mat kuyruk
    public SesSentezi Oda(float oran, float boy = 0.03f)
    {
        var y = new float[x.Length];
        float[] gecikme = { boy * 0.37f, boy * 0.61f, boy, boy * 1.43f };
        float[] kazanc = { 0.55f, 0.45f, 0.36f, 0.28f };
        for (int d = 0; d < 4; d++)
        {
            int g = (int)(gecikme[d] * Hiz);
            var hat = new float[g];
            float mat = 0f;
            for (int i = 0; i < x.Length; i++)
            {
                float c = hat[i % g];
                mat += (c - mat) * 0.32f;
                hat[i % g] = x[i] + mat * 0.42f;
                y[i] += c * kazanc[d];
            }
        }
        for (int i = 0; i < x.Length; i++) x[i] += y[i] * oran;
        return this;
    }

    // Süzgeçler (12 dB/oktav)
    public SesSentezi Alcak(float f, bool dongu = false) => Suz(f, false, dongu);
    public SesSentezi Yuksek(float f, bool dongu = false) => Suz(f, true, dongu);

    SesSentezi Suz(float f, bool yuksek, bool dongu)
    {
        float w = 2f * Mathf.PI * f / Hiz, c = Mathf.Cos(w), al = Mathf.Sin(w) / 1.4142f, a0 = 1f + al;
        float b1 = (yuksek ? -(1f + c) : 1f - c) / a0, b0 = Mathf.Abs(b1) / 2f, a1 = -2f * c / a0, a2 = (1f - al) / a0;
        float x1 = 0f, x2 = 0f, y1 = 0f, y2 = 0f;
        var cikis = new float[x.Length];
        for (int tur = dongu ? 0 : 1; tur < 2; tur++)
            for (int i = 0; i < x.Length; i++)
            {
                float y = b0 * x[i] + b1 * x1 + b0 * x2 - a1 * y1 - a2 * y2;
                x2 = x1; x1 = x[i]; y2 = y1; y1 = y;
                cikis[i] = y;
            }
        x = cikis;
        return this;
    }

    // Kulağa gelen yükseklik: pesi az duyulur (küçük hoparlör ve kulak eğrisi), en gür 50 ms ölçülür
    public static float Gurluk(float[] ses)
    {
        var s = new SesSentezi(0f, 0) { x = ses };
        float[] y = s.Yuksek(180f).Yuksek(400f).x;
        int n = Mathf.Min(y.Length, Hiz / 20);
        double toplam = 0, en = 1e-12;
        for (int i = 0; i < y.Length; i++)
        {
            toplam += y[i] * y[i] - (i >= n ? y[i - n] * y[i - n] : 0f);
            en = Math.Max(en, toplam);
        }
        return (float)Math.Sqrt(en / n);
    }

    // Kulağa gelen gürlük (dB): A eğrisi ve küçük hoparlör (180 Hz altı kesik), en gür 50 ms
    public static float KulakDb(float[] ses)
    {
        float[] y = new SesSentezi(0f, 0) { x = ses }.Yuksek(180f).x;
        foreach (float f in new[] { 20.6f, 20.6f, 107.7f, 737.9f })
        {
            float a = 1f / (1f + 2f * Mathf.PI * f / Hiz), onceki = 0f, c = 0f;
            for (int i = 0; i < y.Length; i++) { c = a * (c + y[i] - onceki); onceki = y[i]; y[i] = c; }
        }
        int n = Mathf.Min(y.Length, Hiz / 20);
        double toplam = 0, en = 1e-12;
        for (int i = 0; i < y.Length; i++)
        {
            toplam += y[i] * y[i] - (i >= n ? y[i - n] * y[i - n] : 0f);
            en = Math.Max(en, toplam);
        }
        return 10f * (float)Math.Log10(en / (Hiz / 20)) + 2f;
    }

    // Bitiş: hafif doygunluk, tepe düzeyi ve kısa sönüş
    public float[] Bitir(float tepe = 0.8f, float doygunluk = 1.2f, bool dongu = false)
    {
        float en = 1e-6f;
        foreach (float s in x) en = Mathf.Max(en, Mathf.Abs(s));
        float olcek = (float)Math.Tanh(doygunluk);
        for (int i = 0; i < x.Length; i++) x[i] = (float)Math.Tanh(x[i] / en * doygunluk) / olcek * tepe;
        if (!dongu)
        {
            int son = Mathf.Min((int)(0.02f * Hiz), x.Length / 4), bas = 22;
            for (int i = 0; i < bas; i++) x[i] *= i / (float)bas;
            for (int i = 0; i < son; i++) x[x.Length - 1 - i] *= i / (float)son;
        }
        return x;
    }
}

static class SesDizisi
{
    public static float[] Uzat(this float[] d, int n) { Array.Resize(ref d, n); return d; }
}
