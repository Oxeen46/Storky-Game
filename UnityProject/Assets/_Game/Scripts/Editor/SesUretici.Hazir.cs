using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Hazır sesler: Sesler/Hazir altındaki <Ad>_<n>.wav dosyaları (Storky-Others/Ses/Araclar: fal_oyuna.py, isaret_sesleri.py yazar). Yenisi aynı adla üstüne konur,
// "Hazırları bağla" çeşitleri, içe aktarma ayarını ve düzeyi yeniler.
public partial class SesUretici
{
    const string HazirKlasor = Klasor + "/Hazir";

    // Kulağa gelen gürlük (dB; ölçü SesTarifleri ile aynı), perde oynaması, en az ara (sn), sürer mi
    static readonly (SesAdi ad, float gurluk, float perde, float ara, bool dongu)[] hazirlar =
    {
        (SesAdi.StaminaBitti, -28f, 0.03f, 1f, false), (SesAdi.DalgaKirilma, -21f, 0.05f, 0.3f, false), (SesAdi.HorlamaKesildi, -27f, 0.04f, 0.3f, false),
        (SesAdi.GokGurultusu, -21f, 0.05f, 0.5f, false), (SesAdi.GokYirtilma, -21f, 0.02f, 0.5f, false), (SesAdi.HorozFisilti, -28f, 0.02f, 1f, false),
        (SesAdi.OrdekYavrusu, -30f, 0.06f, 0.2f, false), (SesAdi.OrdekVak, -30f, 0.05f, 0.3f, false), (SesAdi.GuvercinGu, -32f, 0.05f, 0.3f, false), (SesAdi.MartiSesi, -30f, 0.05f, 0.3f, false),
        (SesAdi.DerinSes, -23f, 0.04f, 1f, false), (SesAdi.DomatesIsabet, -26f, 0.06f, 0.05f, false), (SesAdi.TubaNota, -25f, 0f, 0.3f, false), (SesAdi.TubaInleme, -25f, 0.02f, 2.4f, false),
        (SesAdi.SandikCikis, -24f, 0.02f, 0.5f, false), (SesAdi.DegirmenFren, -24f, 0.02f, 0.5f, false), (SesAdi.SuruKalkis, -25f, 0.05f, 0.4f, false),
        (SesAdi.SeyirciAlkis, -26f, 0.03f, 0.8f, false), (SesAdi.SeyirciOoo, -26f, 0.03f, 0.8f, false), (SesAdi.KovaSu, -24f, 0.02f, 0.3f, false), (SesAdi.Horoz, -27f, 0.02f, 1f, false),
        (SesAdi.BebekGulme, -29f, 0.04f, 0.4f, false), (SesAdi.BebekSaskin, -28f, 0.05f, 0.3f, false),
        (SesAdi.Horlama, -31f, 0f, 0f, true), (SesAdi.FabrikaBasinc, -27f, 0f, 0f, true), (SesAdi.TekneMotoru, -29f, 0f, 0f, true), (SesAdi.DegirmenDonus, -31f, 0f, 0f, true),
        (SesAdi.SuruUcus, -31f, 0f, 0f, true), (SesAdi.Cesme, -33f, 0f, 0f, true), (SesAdi.Nehir, -33f, 0f, 0f, true), (SesAdi.CocukOyunu, -34f, 0f, 0f, true), (SesAdi.BebekAglama, -36f, 0f, 0f, true),
        (SesAdi.Yagmur, -35f, 0f, 0f, true), (SesAdi.OrtamDeniz, -40f, 0f, 0f, true), (SesAdi.OrtamKiyi, -39f, 0f, 0f, true), (SesAdi.OrtamLiman, -39f, 0f, 0f, true),
        (SesAdi.OrtamKir, -40f, 0f, 0f, true), (SesAdi.OrtamKusKasabasi, -40f, 0f, 0f, true), (SesAdi.OrtamVillamar, -40f, 0f, 0f, true), (SesAdi.OrtamGece, -40f, 0f, 0f, true),
        (SesAdi.OrtamKanyon, -39f, 0f, 0f, true), (SesAdi.OrtamKale, -39f, 0f, 0f, true), (SesAdi.OrtamFabrika, -38f, 0f, 0f, true),
        (SesAdi.HomurtuStorky, -26f, 0.03f, 0f, false), (SesAdi.HomurtuOmar, -26f, 0.03f, 0f, false), (SesAdi.HomurtuJanice, -26f, 0.03f, 0f, false), (SesAdi.HomurtuSimone, -26f, 0.03f, 0f, false),
        (SesAdi.HomurtuErkek, -26f, 0.03f, 0f, false), (SesAdi.HomurtuKadin, -26f, 0.03f, 0f, false), (SesAdi.HomurtuCocuk, -27f, 0.03f, 0f, false), (SesAdi.Nida, -26f, 0.04f, 0f, false),
        (SesAdi.HomurtuErkek2, -26f, 0.03f, 0f, false), (SesAdi.HomurtuErkek3, -26f, 0.03f, 0f, false), (SesAdi.HomurtuKadin2, -26f, 0.03f, 0f, false), (SesAdi.HomurtuKadin3, -26f, 0.03f, 0f, false),
        (SesAdi.HomurtuCocuk2, -27f, 0.03f, 0f, false),
        // isaret_sesleri.py: tuba, piyano, damga ve homurtudan
        (SesAdi.IsaretTamam, -23f, 0f, 0.5f, false), (SesAdi.IsaretOdul, -23f, 0f, 0.3f, false), (SesAdi.IsaretKayip, -25f, 0.02f, 0.5f, false), (SesAdi.Saskinlik, -26f, 0f, 0.3f, false),
    };

    // Yalnızca hazır sesleri yeniler; kodla üretilenlere dokunmaz (dz: tablodaki düzeyler geri gelsin)
    public static string HazirlariBagla(bool dz = false)
    {
        AssetDatabase.Refresh();
        var k = AssetDatabase.LoadAssetAtPath<SesKutuphanesi>(KutuphaneYolu);
        var sesler = new List<SesKutuphanesi.Kayit>(k.sesler);
        sesler.RemoveAll(s => Array.Exists(hazirlar, h => h.ad == s.ad));
        string eksik = HazirEkle(k, sesler, dz);
        k.sesler = sesler.ToArray();
        EditorUtility.SetDirty(k);
        AssetDatabase.SaveAssets();
        return sesler.Count + " ses; eksik: " + eksik;
    }

    static string HazirEkle(SesKutuphanesi k, List<SesKutuphanesi.Kayit> sesler, bool dz)
    {
        string eksik = "";
        var yollar = new Dictionary<SesAdi, List<string>>();
        foreach (var h in hazirlar)
        {
            var y = new List<string>();
            for (int n = 1; File.Exists(HazirKlasor + "/" + h.ad + "_" + n + ".wav"); n++) y.Add(HazirKlasor + "/" + h.ad + "_" + n + ".wav");
            if (y.Count == 0) eksik += h.ad + " "; else yollar[h.ad] = y;
        }
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var h in hazirlar)
                if (yollar.TryGetValue(h.ad, out List<string> y)) foreach (string yol in y) IceAktarmaAyari(yol, h.dongu);
        }
        finally { AssetDatabase.StopAssetEditing(); }

        foreach (var h in hazirlar)
        {
            if (!yollar.TryGetValue(h.ad, out List<string> y)) continue;
            SesKutuphanesi.Kayit eski = dz ? null : Array.Find(k.sesler, s => s.ad == h.ad);
            float en = float.NegativeInfinity;
            if (eski == null) foreach (string yol in y) en = Mathf.Max(en, SesSentezi.KulakDb(WavOku(yol)));
            sesler.Add(new SesKutuphanesi.Kayit
            {
                ad = h.ad,
                klipler = Array.ConvertAll(y.ToArray(), AssetDatabase.LoadAssetAtPath<AudioClip>),
                duzey = eski?.duzey ?? Mathf.Clamp01(Mathf.Pow(10f, (h.gurluk - en) / 20f)),
                perdeOynamasi = h.perde,
                enAzAra = h.ara,
            });
        }
        return eksik;
    }

    // 16 bit tek kanallı wav; ölçü için üreticinin örnekleme hızına getirilir
    static float[] WavOku(string yol)
    {
        byte[] b = File.ReadAllBytes(yol);
        const int bas = 44;
        int hiz = BitConverter.ToInt32(b, 24), n = (b.Length - bas) / 2;
        var x = new float[(int)((long)n * SesSentezi.Hiz / hiz)];
        for (int i = 0; i < x.Length; i++)
        {
            float t = (float)((double)i * hiz / SesSentezi.Hiz);
            int a = Mathf.Min((int)t, n - 1), c = Mathf.Min(a + 1, n - 1);
            x[i] = Mathf.Lerp(BitConverter.ToInt16(b, bas + a * 2), BitConverter.ToInt16(b, bas + c * 2), t - a) / 32768f;
        }
        return x;
    }
}
