using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Unity.Collections;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Debug = UnityEngine.Debug;

// Çim engel haritasını editörde önceden hesaplar (Oturum 34): ev, yol, ağaç gövdesi gibi
// "Arazi_" olmayan collider'ların altına çim konmasın diye oyunda ışın atmak yerine bit maskesi okunur.
// Dosya biçimi CimCizici.EngelVerisiOku'da anlatılır.
public static class CimEngelHesaplayici
{
    // Sabitler
    const string klasor = "Assets/_Game/Veri/Cim";
    const int toplu = 48;   // bir seferde işlenen hücre sayısı (48 x 4096 ışın)

    // 70 cm altı eşyanın çarpışması yok (MODEL_STANDARDI bölüm 10), ama içinden çim çıkmasın: hesap sırasında geçici collider alır
    static readonly string[] kucukEsya = { "Kova", "BalikKovasi", "Bavul", "SebzeSepeti", "PiknikSepeti", "EkmekSepeti", "SulamaKabi", "KiyiTasi02" };

    static List<GameObject> GeciciColliderlar()
    {
        var L = new List<GameObject>();
        foreach (MeshFilter f in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            if (f.sharedMesh == null || f.GetComponentInParent<Collider>() != null) continue;
            GameObject kok = PrefabUtility.GetNearestPrefabInstanceRoot(f.gameObject);
            if (kok == null || !System.Array.Exists(kucukEsya, k => kok.name.StartsWith(k, System.StringComparison.Ordinal))) continue;
            var g = new GameObject("CimGecici") { hideFlags = HideFlags.HideAndDontSave };
            g.transform.SetPositionAndRotation(f.transform.position, f.transform.rotation); g.transform.localScale = f.transform.lossyScale;
            g.AddComponent<MeshCollider>().sharedMesh = f.sharedMesh; L.Add(g);
        }
        return L;
    }

    [MenuItem("Storky/Dunya/Cim engellerini hesapla")]
    static void Hesapla()
    {
        if (Application.isPlaying) { Debug.LogWarning("Cim engelleri: oyun çalışırken hesaplanmaz."); return; }

        // bölge sahneleri açık olmalı
        foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
            if (s.path.Contains("Scenes/Bolgeler/") && !UnityEngine.SceneManagement.SceneManager.GetSceneByPath(s.path).isLoaded)
            {
                Debug.LogWarning("Cim engelleri: Dunya ve bütün bölge sahneleri açık olmalı (kapalı: " + s.path + "). Önce hepsini aç.");
                return;
            }
        CimCizici[] parcalar = Object.FindObjectsByType<CimCizici>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (parcalar.Length == 0) { Debug.LogWarning("Cim engelleri: açık sahnelerde CimCizici yok."); return; }

        var saat = Stopwatch.StartNew();
        Directory.CreateDirectory(klasor);
        AssetDatabase.Refresh();
        List<GameObject> gecici = GeciciColliderlar();
        Physics.SyncTransforms();

        int parcaSayisi = 0, hucreSayisi = 0;
        long bayt = 0;
        var kullanilan = new HashSet<string>();
        var colliderOnbellek = new Dictionary<Collider, bool>();
        try
        {
            for (int i = 0; i < parcalar.Length; i++)
            {
                CimCizici c = parcalar[i];
                string ad = c.gameObject.name;
                if (!kullanilan.Add(ad)) { int n = 2; while (!kullanilan.Add(ad + "_" + n)) n++; ad += "_" + n; Debug.LogWarning("Cim engelleri: aynı ad, dosya " + ad + " olarak yazılıyor.", c); }

                var kapsam = new Dictionary<Vector2Int, Vector2>();
                if (!c.EngelKapsaminiTopla(kapsam)) { Debug.LogWarning("Cim engelleri: mesh okunamıyor, atlandı.", c); continue; }

                var anahtarlar = new List<Vector2Int>(kapsam.Keys);
                var kayitlar = new List<(Vector2Int k, bool kapali, ulong[] maske)>();
                for (int b = 0; b < anahtarlar.Count; b += toplu)
                {
                    if (EditorUtility.DisplayCancelableProgressBar("Çim engelleri", ad + " (" + (i + 1) + "/" + parcalar.Length + ")", (i + (float)b / anahtarlar.Count) / parcalar.Length))
                    { Debug.LogWarning("Cim engelleri: iptal edildi."); return; }
                    int adet = Mathf.Min(toplu, anahtarlar.Count - b);
                    KumeHesapla(anahtarlar, kapsam, b, adet, colliderOnbellek, kayitlar);
                }

                byte[] veri = Yaz(kayitlar);
                string yol = klasor + "/" + ad + ".bytes";
                File.WriteAllBytes(yol, veri);
                AssetDatabase.ImportAsset(yol, ImportAssetOptions.ForceUpdate);
                var varlik = AssetDatabase.LoadAssetAtPath<TextAsset>(yol);
                Undo.RecordObject(c, "Cim engel verisi");
                c.engelVerisi = varlik;
                EditorUtility.SetDirty(c);
                EditorSceneManager.MarkSceneDirty(c.gameObject.scene);

                parcaSayisi++;
                hucreSayisi += kayitlar.Count;
                bayt += veri.Length;
            }
        }
        finally { EditorUtility.ClearProgressBar(); foreach (GameObject g in gecici) Object.DestroyImmediate(g); }
        saat.Stop();
        Debug.Log("Cim engelleri: " + parcaSayisi + " parça, " + hucreSayisi + " hücre, " + bayt + " bayt, " + (saat.ElapsedMilliseconds / 1000f).ToString("0.0") + " sn, " + gecici.Count + " kucuk esya. Sahneleri kaydet.");
    }

    // Hücre kümesi için toplu ışın atar; en az bir engelli nokta olan hücreler kayda eklenir
    static void KumeHesapla(List<Vector2Int> anahtarlar, Dictionary<Vector2Int, Vector2> kapsam, int bas, int adet,
        Dictionary<Collider, bool> onbellek, List<(Vector2Int, bool, ulong[])> kayitlar)
    {
        const int nokta = CimCizici.engelIzgara * CimCizici.engelIzgara;
        var komutlar = new NativeArray<RaycastCommand>(adet * nokta, Allocator.TempJob);
        var sonuclar = new NativeArray<RaycastHit>(adet * nokta, Allocator.TempJob);
        try
        {
            var sorgu = new QueryParameters(~0, false, QueryTriggerInteraction.Ignore, false);
            for (int h = 0; h < adet; h++)
            {
                Vector2Int k = anahtarlar[bas + h];
                Vector2 aralik = kapsam[k];
                float mesafe = CimCizici.ustIsin + (aralik.y - aralik.x) + 0.3f;
                for (int iz = 0; iz < CimCizici.engelIzgara; iz++)
                    for (int ix = 0; ix < CimCizici.engelIzgara; ix++)
                    {
                        var kaynak = new Vector3(k.x * CimCizici.hucreBoyu + (ix + 0.5f) * CimCizici.engelAdimi, aralik.y + CimCizici.ustIsin,
                            k.y * CimCizici.hucreBoyu + (iz + 0.5f) * CimCizici.engelAdimi);
                        komutlar[h * nokta + iz * CimCizici.engelIzgara + ix] = new RaycastCommand(kaynak, Vector3.down, sorgu, mesafe);
                    }
            }
            RaycastCommand.ScheduleBatch(komutlar, sonuclar, 64, 1).Complete();

            for (int h = 0; h < adet; h++)
            {
                var maske = new ulong[nokta / 64];
                int say = 0;
                for (int n = 0; n < nokta; n++)
                {
                    Collider col = sonuclar[h * nokta + n].collider;
                    if (col == null) continue;
                    if (!onbellek.TryGetValue(col, out bool engel)) onbellek[col] = engel = !col.name.StartsWith(CimCizici.araziOnEki);
                    if (!engel) continue;
                    maske[n >> 6] |= 1UL << (n & 63);
                    say++;
                }
                if (say > 0) kayitlar.Add((anahtarlar[bas + h], say == nokta, maske));
            }
        }
        finally { komutlar.Dispose(); sonuclar.Dispose(); }
    }

    static byte[] Yaz(List<(Vector2Int k, bool kapali, ulong[] maske)> kayitlar)
    {
        using var ms = new MemoryStream();
        using var w = new BinaryWriter(ms);
        w.Write(CimCizici.engelSurum);
        w.Write(kayitlar.Count);
        foreach (var (k, kapali, maske) in kayitlar)
        {
            w.Write(k.x); w.Write(k.y);
            w.Write((byte)(kapali ? 1 : 0));
            if (kapali) continue;
            var ham = new byte[maske.Length * 8];
            System.Buffer.BlockCopy(maske, 0, ham, 0, ham.Length);
            w.Write(ham);
        }
        w.Flush();
        return ms.ToArray();
    }
}
