using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Storky.Editor
{
    // Yerleşim prefab'larının çarpışmasını yukarıdan bakılan çizgilere döker: Kaynak/Dunya/CarpismaIzi.json (Oturum 39).
    // EsyaKurallari.mjs eşya aralıklarını bu dosyayla ölçer. Çarpışma ya da model değişince yeniden çalıştırılır.
    // Kayıt: "Model": [{ y: [alt, üst], h: dışbükey dış çizgi, k: dışbükey olmayan mesh'in kesit parçaları }]
    public static class CarpismaIziYazici
    {
        static readonly float[] kesitYuksekligi = { 0.25f, 0.8f, 1.4f, 1.9f };
        const string prefabKlasoru = "Assets/_Game/Prefabs/Yerlesim";

        [MenuItem("Storky/Dunya/Carpisma izlerini yaz")]
        public static void Yaz()
        {
            var satirlar = new List<string>();
            foreach (string g in AssetDatabase.FindAssets("t:Prefab", new[] { prefabKlasoru }))
            {
                var p = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(g)); if (p == null) continue;
                var parca = p.GetComponentsInChildren<Collider>(true).Where(c => !c.isTrigger).Select(Parca).Where(s => s != null);
                satirlar.Add("\"" + p.name + "\":[" + string.Join(",", parca) + "]");
            }
            string yol = Path.GetFullPath(Path.Combine(Application.dataPath, "../../Kaynak/Dunya/CarpismaIzi.json"));
            File.WriteAllText(yol, "{" + string.Join(",\n", satirlar) + "}", new UTF8Encoding(false));
            Debug.Log("Çarpışma izi: " + satirlar.Count + " model → " + yol);
        }

        // ==================== Tek collider ====================

        static string Parca(Collider c)
        {
            Matrix4x4 m = c.transform.localToWorldMatrix; var v = new List<Vector3>(); string kesit = "";
            if (c is MeshCollider mc)
            {
                if (mc.sharedMesh == null) return null;
                v.AddRange(mc.sharedMesh.vertices.Select(q => m.MultiplyPoint3x4(q)));
                if (!mc.convex) kesit = ",\"k\":[" + string.Join(",", Kesit(v, mc.sharedMesh.triangles)) + "]";
            }
            else if (c is BoxCollider b)
                for (int i = 0; i < 8; i++) v.Add(m.MultiplyPoint3x4(b.center + Vector3.Scale(b.size * 0.5f, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1))));
            else return null;   // yerleşim prefab'larında yalnız mesh ve kutu var
            if (v.Count == 0) return null;
            var h = DisBukey(v.Select(q => new Vector2(q.x, q.z)));
            return "{\"y\":[" + S(v.Min(q => q.y)) + "," + S(v.Max(q => q.y)) + "],\"h\":[" + string.Join(",", h.Select(q => "[" + S(q.x) + "," + S(q.y) + "]")) + "]" + kesit + "}";
        }

        static IEnumerable<string> Kesit(List<Vector3> v, int[] ucgen)
        {
            var sonuc = new HashSet<string>();
            foreach (float y in kesitYuksekligi)
                for (int i = 0; i < ucgen.Length; i += 3)
                {
                    var uc = new List<Vector3>();
                    for (int j = 0; j < 3; j++)
                    {
                        Vector3 a = v[ucgen[i + j]], b = v[ucgen[i + (j + 1) % 3]];
                        if (a.y > y != b.y > y) uc.Add(Vector3.Lerp(a, b, (y - a.y) / (b.y - a.y)));
                    }
                    if (uc.Count == 2) sonuc.Add("[" + S(uc[0].x) + "," + S(uc[0].z) + "," + S(uc[1].x) + "," + S(uc[1].z) + "]");
                }
            return sonuc;
        }

        // ==================== Yardımcılar ====================

        static string S(float f) => f.ToString("0.00", CultureInfo.InvariantCulture);

        static List<Vector2> DisBukey(IEnumerable<Vector2> noktalar)
        {
            var P = noktalar.OrderBy(q => q.x).ThenBy(q => q.y).ToList(); var H = new List<Vector2>();
            for (int pas = 0; pas < 2; pas++)
            {
                int bas = H.Count;
                foreach (Vector2 q in P)
                {
                    while (H.Count >= bas + 2 && Donus(H[H.Count - 2], H[H.Count - 1], q) <= 1e-6f) H.RemoveAt(H.Count - 1);
                    H.Add(q);
                }
                H.RemoveAt(H.Count - 1); P.Reverse();
            }
            return H;
        }
        static float Donus(Vector2 a, Vector2 b, Vector2 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
    }
}
