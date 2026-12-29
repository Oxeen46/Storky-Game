// Görev 7'nin altı evi: "Gorev/YanlisAdres" altında her ev için kundak yeri, boyalı kapı ve gerçek pencereler. Kapı ve pencereler evin kendi
// modelinden okunur (palet hücresi), birkaç santim öne alınıp yeni renkle çizilir; ışık yalnızca bu pencerelerden çıkar (Safa, Oturum 52).
// Editörde, Play kapalıyken: unity command script run --file <tam yol>/Kaynak/Gorev/YanlisAdresKur.cs --entry YanlisAdresKur.Yap --project-path UnityProject
using System.Collections.Generic; using System.Linq; using System.Text; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine;

public static class YanlisAdresKur
{
    // Evin adı (sahnede), kapısının model eksenindeki yeri, kırmızı mı
    static readonly (string ev, float x, float z, bool kirmizi)[] evler =
    {
        ("DukkanliEv01_Krem (Square Shop 2)", 0f, 6f, true), ("DukkanliEv01_Krem (Square Shop 9)", 0f, 6f, false), ("SiraEv01_Beyaz OT-9", -1.8f, 5f, true),
        ("SiraEv04_Beyaz OT-52", 0f, 5.5f, false), ("SiraEv04_Beyaz OT-161", 0f, 5.5f, true), ("DukkanliEv03_Beyaz OT-108", 0f, 6f, false),
    };
    static readonly Dictionary<string, Vector2Int> kapiHucresi = new Dictionary<string, Vector2Int> { ["Beyaz"] = new Vector2Int(1, 9), ["Krem"] = new Vector2Int(2, 3), ["EskiSari"] = new Vector2Int(1, 3), ["Terrakota"] = new Vector2Int(1, 9) };
    static readonly Vector2Int kirmiziHucre = new Vector2Int(2, 12), maviHucre = new Vector2Int(3, 9), isikHucresi = new Vector2Int(0, 14);
    const string yol = "Assets/_Game/Models/YanlisAdres.asset";

    class Parca { public List<Vector3> kose = new List<Vector3>(), normal = new List<Vector3>(); public Bounds kutu; }

    public static string Yap()
    {
        var rapor = new StringBuilder();
        Transform gorev = Object.FindAnyObjectByType<GorevYonetici>().transform, eski = gorev.Find("YanlisAdres");
        if (eski != null) Object.DestroyImmediate(eski.gameObject);
        AssetDatabase.DeleteAsset(yol);
        var kok = new GameObject("YanlisAdres").transform; kok.SetParent(gorev, false); kok.position = Vector3.zero; kok.rotation = Quaternion.identity;
        bool ilk = true;
        void Kaydet(Mesh m) { if (ilk) AssetDatabase.CreateAsset(m, yol); else AssetDatabase.AddObjectToAsset(m, yol); ilk = false; }
        var mat = AssetDatabase.FindAssets("Dunya t:Material").Select(g => AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g))).First(m => m.name == "Dunya");

        for (int n = 0; n < evler.Length; n++)
        {
            var (ad, kx, kz, kirmizi) = evler[n];
            GameObject ev = GameObject.Find(ad); if (ev == null) { rapor.Append("ev yok: " + ad + "\n"); continue; }
            var lod = ev.GetComponentInChildren<LODGroup>(); var mf = lod.GetLODs()[0].renderers.First(r => r != null).GetComponent<MeshFilter>();
            Matrix4x4 eve = ev.transform.worldToLocalMatrix * mf.transform.localToWorldMatrix;
            Vector2Int kapiH = kapiHucresi[ad.Split('_')[1].Split(' ')[0]];
            var kapi = new Parca(); var cam = new List<(Vector3 a, Vector3 b, Vector3 c, Vector3 n)>();
            using (var veri = MeshUtility.AcquireReadOnlyMeshData(mf.sharedMesh))
            {
                var d = veri[0]; int adet = d.vertexCount;
                var v = new Unity.Collections.NativeArray<Vector3>(adet, Unity.Collections.Allocator.Temp); var u = new Unity.Collections.NativeArray<Vector2>(adet, Unity.Collections.Allocator.Temp); d.GetVertices(v); d.GetUVs(0, u);
                for (int s = 0; s < d.subMeshCount; s++)
                {
                    var alt = d.GetSubMesh(s); var ucgen = new Unity.Collections.NativeArray<int>(alt.indexCount, Unity.Collections.Allocator.Temp); d.GetIndices(ucgen, s);
                    for (int i = 0; i < ucgen.Length; i += 3)
                    {
                        Vector3 a = eve.MultiplyPoint3x4(v[ucgen[i]]), b = eve.MultiplyPoint3x4(v[ucgen[i + 1]]), c = eve.MultiplyPoint3x4(v[ucgen[i + 2]]), o = (a + b + c) / 3f, nor = Vector3.Cross(b - a, c - a).normalized;
                        Vector2 w = (u[ucgen[i]] + u[ucgen[i + 1]] + u[ucgen[i + 2]]) / 3f; var h = new Vector2Int((int)(w.x * 16f), (int)((1f - w.y) * 16f));
                        if (h == kapiH && Mathf.Abs(o.x - kx) < 1.4f && Mathf.Abs(o.z - kz) < 1.2f && o.y < 3.4f) { kapi.kose.AddRange(new[] { a, b, c }); kapi.normal.AddRange(new[] { nor, nor, nor }); }
                        if (h.y == 11 && h.x >= 13 && nor.z > 0.7f) cam.Add((a, b, c, nor));
                    }
                }
            }
            // Pencereler: birbirine değen cam üçgenleri
            var pencereler = new List<Parca>();
            foreach (var t in cam)
            {
                var kutu = new Bounds(t.a, Vector3.zero); kutu.Encapsulate(t.b); kutu.Encapsulate(t.c); var genis = kutu; genis.Expand(0.3f);
                var ayni = pencereler.Where(q => q.kutu.Intersects(genis)).ToList(); Parca p = ayni.FirstOrDefault();
                if (p == null) { p = new Parca { kutu = kutu }; pencereler.Add(p); }
                p.kose.AddRange(new[] { t.a, t.b, t.c }); p.normal.AddRange(new[] { t.n, t.n, t.n }); p.kutu.Encapsulate(kutu);
                foreach (var q in ayni.Skip(1)) { p.kose.AddRange(q.kose); p.normal.AddRange(q.normal); p.kutu.Encapsulate(q.kutu); pencereler.Remove(q); }
            }
            pencereler = pencereler.Where(p => p.kutu.size.x > 0.4f && p.kutu.size.y > 0.5f && p.kutu.center.y > 2.4f).OrderBy(p => Vector2.Distance(new Vector2(p.kutu.center.x, p.kutu.center.y), new Vector2(kx, 4.5f))).Take(2).ToList();

            // Yer: kapının önü; ileri sokağa bakar
            var yer = new GameObject((kirmizi ? "Kirmizi" : "Mavi") + n).transform; yer.SetParent(kok, false);
            Vector3 onu = ev.transform.TransformPoint(new Vector3(kx, 0f, Mathf.Max(kz, kapi.kose.Count > 0 ? kapi.kose.Max(q => q.z) : kz) + 0.75f));
            Vector3 bas = new Vector3(onu.x, ev.transform.position.y + 2.2f, onu.z);
            if (Physics.Raycast(bas, Vector3.down, out RaycastHit z, 6f, ~(1 << 2), QueryTriggerInteraction.Ignore)) onu = z.point;
            yer.SetPositionAndRotation(onu, Quaternion.Euler(0f, ev.transform.eulerAngles.y, 0f));
            GameObject Ciz(string isim, Parca p, Vector2Int hucre, float one, bool ortala)
            {
                Vector3 orta = ortala ? p.kutu.center : Vector3.zero;
                var g = new GameObject(isim, typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(yer, false); g.transform.SetPositionAndRotation(ev.transform.TransformPoint(orta), ev.transform.rotation);
                var m = new Mesh { name = ad.Split(' ')[0] + n + isim };
                m.SetVertices(p.kose.Select((q, i) => q - orta + p.normal[i] * one).ToList()); m.SetNormals(p.normal);
                var uv = Enumerable.Repeat(new Vector2((hucre.x + 0.5f) / 16f, 1f - (hucre.y + 0.5f) / 16f), p.kose.Count).ToList(); m.SetUVs(0, uv); m.SetUVs(1, uv);
                m.SetTriangles(Enumerable.Range(0, p.kose.Count).ToList(), 0); m.RecalculateBounds(); Kaydet(m);
                g.GetComponent<MeshFilter>().sharedMesh = m; var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                return g;
            }
            if (kapi.kose.Count > 0) Ciz("Kapi", kapi, kirmizi ? kirmiziHucre : maviHucre, 0.025f, false);
            var bilgi = yer.gameObject.AddComponent<YanlisKapi>(); bilgi.kirmizi = kirmizi; bilgi.ev = ad;
            bilgi.pencereler = pencereler.Select((p, i) => Ciz("Pencere" + i, p, isikHucresi, 0.03f, true)).ToArray(); foreach (var g in bilgi.pencereler) g.SetActive(false);
            rapor.Append($"{ad}: yer={onu:F1} kapi ucgen={kapi.kose.Count / 3} pencere={string.Join(" ", pencereler.Select(p => p.kutu.center.ToString("F1") + p.kutu.size.ToString("F1")))}\n");
        }
        kok.gameObject.SetActive(false);
        AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(gorev.gameObject.scene); EditorSceneManager.SaveScene(gorev.gameObject.scene);
        return rapor.ToString();
    }
}
