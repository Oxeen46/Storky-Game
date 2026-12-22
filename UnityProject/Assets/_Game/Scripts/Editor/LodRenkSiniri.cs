using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Storky.Editor
{
    // Unity'nin urettigi sade haller son kademelerde palet renklerini birden siler (cam, panjur, cati rengi kaybolur).
    // Her modelin yuzey rengi tam haliyle karsilastirilir; sadelesme, rengin bozulmadigi son kademede durdurulur.
    // Sinir modelin .meta dosyasinda (maximumMeshLod) durur; Prefablari kur her seferinde yeniden denetler (Oturum 37).
    public static class LodRenkSiniri
    {
        // Ayarlar
        const float enCokKayip = 0.12f;   // yuzeyin en cok bu kadari renk degistirebilir
        const float belirginRenk = 0.01f; // yuzeyin en az bu kadari olan renk (cam, panjur) belirgin sayilir
        const float enAzKalan = 0.5f;     // belirgin rengin en az bu orani kalmali
        const int palet = 16;             // palet 16 x 16 hucre

        // Menu
        [MenuItem("Storky/Dunya/LOD renk sinirini bastan hesapla")]
        public static void BastanHesapla()
        {
            string[] yollar = AssetDatabase.FindAssets("t:Model", new[] { "Assets/_Game/Models/Binalar", "Assets/_Game/Models/Dogal", "Assets/_Game/Models/Dekor" })
                .Select(AssetDatabase.GUIDToAssetPath).ToArray();
            Debug.Log(Uygula(yollar, true));
        }

        // Uygulama: sifirla true ise eski sinirlar once kaldirilir (model degistiyse yeniden gevseyebilsin)
        public static string Uygula(IEnumerable<string> fbxYollari, bool sifirla = false)
        {
            var yollar = fbxYollari.ToList();
            if (sifirla) TopluAyarla(yollar.ToDictionary(y => y, y => -1));

            var sinirlar = new Dictionary<string, int>();
            foreach (string yol in yollar)
            {
                int sinir = SinirBul(yol);
                if (sinir >= 0) sinirlar[yol] = sinir;
            }
            TopluAyarla(sinirlar);
            return $"LOD renk siniri: {yollar.Count} model bakildi, {sinirlar.Count} modelde sadelesme erken durduruldu.";
        }

        // Olcum: rengi bozan ilk kademeden bir onceki; bozan yoksa -1
        static int SinirBul(string yol)
        {
            int sinir = -1;
            foreach (Mesh m in AssetDatabase.LoadAllAssetsAtPath(yol).OfType<Mesh>())
            {
                if (m.lodCount < 2 || m.name.EndsWith("_Carpisma", StringComparison.Ordinal)) continue;
                Vector3[] v = m.vertices;
                Vector2[] uv = m.uv;
                if (uv.Length != v.Length) continue;

                float[] tam = RenkAlanlari(m, v, uv, 0);
                float toplam = tam.Sum();
                for (int l = 1; l < m.lodCount && toplam > 0f; l++)
                {
                    float[] sade = RenkAlanlari(m, v, uv, l);
                    float fark = 0f;
                    bool renkSilindi = false;
                    for (int i = 0; i < tam.Length; i++)
                    {
                        fark += Mathf.Abs(sade[i] - tam[i]);
                        if (tam[i] >= toplam * belirginRenk && sade[i] < tam[i] * enAzKalan) renkSilindi = true;
                    }
                    if (!renkSilindi && fark * 0.5f / toplam <= enCokKayip) continue;
                    sinir = sinir < 0 ? l - 1 : Mathf.Min(sinir, l - 1);
                    break;
                }
            }
            return sinir;
        }

        static float[] RenkAlanlari(Mesh m, Vector3[] v, Vector2[] uv, int lod)
        {
            var alan = new float[palet * palet];
            for (int s = 0; s < m.subMeshCount; s++)
            {
                int[] t = m.GetIndices(s, lod);
                for (int i = 0; i + 2 < t.Length; i += 3)
                {
                    Vector2 c = (uv[t[i]] + uv[t[i + 1]] + uv[t[i + 2]]) / 3f;
                    int x = Mathf.Clamp((int)(c.x * palet), 0, palet - 1), y = Mathf.Clamp((int)(c.y * palet), 0, palet - 1);
                    alan[y * palet + x] += Vector3.Cross(v[t[i + 1]] - v[t[i]], v[t[i + 2]] - v[t[i]]).magnitude * 0.5f;
                }
            }
            return alan;
        }

        // Yazma: yalnizca siniri degisen modeller yeniden ice aktarilir
        static void TopluAyarla(Dictionary<string, int> sinirlar)
        {
            try
            {
                AssetDatabase.StartAssetEditing();
                foreach (var s in sinirlar)
                {
                    var ice = AssetImporter.GetAtPath(s.Key) as ModelImporter;
                    if (ice == null || ice.maximumMeshLod == s.Value) continue;
                    ice.maximumMeshLod = s.Value;
                    ice.SaveAndReimport();
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }
        }
    }
}
