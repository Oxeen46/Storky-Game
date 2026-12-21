using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Storky.Editor
{
    // Ana adalarin uzak vekilini uretir: (a) yapilari OBJ'ye aktarir, (b) arazi vekil mesh'ini yapar, (c) Dunya sahnesine kurar.
    // Sira: 1) OBJ -> Blender'da sadelestir -> Models/Vekil/<Ad>_Yapilar.fbx, 2) arazi vekili, 3) sahneye kur.
    public static class AdaVekiliKurucu
    {
        // Ada listesi
        struct Ada
        {
            public string ad;
            public string onek;
            public string araziAdi;
            public Ada(string ad, string onek, string araziAdi) { this.ad = ad; this.onek = onek; this.araziAdi = araziAdi; }
        }

        static readonly Ada[] adalar =
        {
            new Ada("Featherby", "FeatherbyIsle_", "Arazi_Featherby"),
            new Ada("Villamar", "Villamar_", "Arazi_Villamar"),
        };

        // Ayarlar
        const int araziLod = 3;
        const float enKucukYapiBoyu = 4f;
        const float ucgenPerMetre = 5f;   // yapi vekilinde boyun her metresi icin en az bu kadar ucgen
        const string carpismaSonEki = "_Carpisma";
        const string dunyaSahneAdi = "Dunya";
        const string bolgeKlasoru = "Bolgeler/";
        const string bolgeSahneKlasoru = "Assets/_Game/Scenes/Bolgeler";
        const string vekilKlasoru = "Assets/_Game/Models/Vekil";
        const string dunyaMateryalYolu = "Assets/_Game/Materials/Dunya.mat";
        const string vekilKokAdi = "AdaVekilleri";

        // Menuler
        [MenuItem("Storky/Dunya/Ada vekilleri/1 Yapilari disa aktar (OBJ)")]
        static void YapilariDisaAktar()
        {
            Scene dunya = DunyaSahnesi();
            if (!dunya.IsValid()) return;

            string klasor = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../Others/Storky-Others/Vekil"));
            Directory.CreateDirectory(klasor);

            foreach (Ada ada in adalar)
            {
                if (!BolgeSahneleriAcikMi(ada)) return;
                Vector3 pivot;
                if (!PivotHesapla(dunya, ada, out pivot)) return;

                List<MeshRenderer> secilen = YapilariSec(ada);
                string yol = Path.Combine(klasor, ada.ad + "_Yapilar.obj");
                int ucgen = ObjYaz(yol, ada, secilen, pivot);
                Debug.Log("[AdaVekili] " + ada.ad + " OBJ: " + secilen.Count + " nesne, " + ucgen + " ucgen, pivot " + pivot + " -> " + yol);
            }
            EditorUtility.ClearProgressBar();
        }

        [MenuItem("Storky/Dunya/Ada vekilleri/2 Arazi vekilini uret")]
        static void AraziVekiliniUret()
        {
            Scene dunya = DunyaSahnesi();
            if (!dunya.IsValid()) return;
            KlasorHazirla();

            foreach (Ada ada in adalar)
            {
                GameObject arazi = AraziBul(dunya, ada);
                if (arazi == null) { Debug.LogWarning("[AdaVekili] " + ada.araziAdi + " bulunamadi."); continue; }
                Vector3 pivot;
                if (!PivotHesapla(dunya, ada, out pivot)) continue;

                Mesh birlesik = AraziMeshiBirlestir(arazi, pivot);
                if (birlesik == null) { Debug.LogWarning("[AdaVekili] " + ada.ad + " arazi mesh'i bos."); continue; }

                string yol = vekilKlasoru + "/" + ada.ad + "_Arazi.asset";
                int ucgenSayisi = birlesik.triangles.Length / 3;
                Mesh mevcut = AssetDatabase.LoadAssetAtPath<Mesh>(yol);
                if (mevcut != null)
                {
                    mevcut.Clear();
                    KopyalaMesh(birlesik, mevcut);
                    EditorUtility.SetDirty(mevcut);
                    Object.DestroyImmediate(birlesik);
                }
                else
                {
                    AssetDatabase.CreateAsset(birlesik, yol);
                }
                Debug.Log("[AdaVekili] " + ada.ad + " arazi vekili: " + ucgenSayisi + " ucgen -> " + yol);
            }
            AssetDatabase.SaveAssets();
            EditorUtility.ClearProgressBar();
        }

        [MenuItem("Storky/Dunya/Ada vekilleri/3 Vekilleri sahneye kur")]
        static void VekilleriSahneyeKur()
        {
            Scene dunya = DunyaSahnesi();
            if (!dunya.IsValid()) return;

            GameObject kok = null;
            GameObject bolgelerKok = null;
            foreach (GameObject g in dunya.GetRootGameObjects())
            {
                if (g.name == vekilKokAdi) kok = g;
                else if (g.name == "Bolgeler") bolgelerKok = g;
            }
            if (kok == null)
            {
                kok = new GameObject(vekilKokAdi);
                SceneManager.MoveGameObjectToScene(kok, dunya);
                Undo.RegisterCreatedObjectUndo(kok, "Ada vekilleri");
                if (bolgelerKok != null) kok.transform.SetSiblingIndex(bolgelerKok.transform.GetSiblingIndex() + 1);
            }

            Material dunyaMateryali = AssetDatabase.LoadAssetAtPath<Material>(dunyaMateryalYolu);

            foreach (Ada ada in adalar)
            {
                GameObject arazi = AraziBul(dunya, ada);
                if (arazi == null) { Debug.LogWarning("[AdaVekili] " + ada.araziAdi + " bulunamadi."); continue; }
                Vector3 pivot;
                Bounds kutu;
                if (!PivotHesapla(dunya, ada, out pivot, out kutu)) continue;

                Mesh araziMesh = AssetDatabase.LoadAssetAtPath<Mesh>(vekilKlasoru + "/" + ada.ad + "_Arazi.asset");
                if (araziMesh == null) { Debug.LogWarning("[AdaVekili] " + ada.ad + "_Arazi.asset yok; once menu 2'yi calistir."); continue; }

                // Eski vekili sil
                Transform eski = kok.transform.Find("Vekil_" + ada.ad);
                if (eski != null) Undo.DestroyObjectImmediate(eski.gameObject);

                GameObject vekil = new GameObject("Vekil_" + ada.ad);
                Undo.RegisterCreatedObjectUndo(vekil, "Ada vekili");
                vekil.transform.SetParent(kok.transform, false);
                vekil.transform.position = pivot;

                List<Renderer> parcalar = new List<Renderer>();

                // Arazi
                GameObject araziVekil = new GameObject("Arazi");
                araziVekil.transform.SetParent(vekil.transform, false);
                araziVekil.AddComponent<MeshFilter>().sharedMesh = araziMesh;
                MeshRenderer araziRenderer = araziVekil.AddComponent<MeshRenderer>();
                araziRenderer.sharedMaterial = AraziMateryali(arazi);
                parcalar.Add(araziRenderer);

                // Yapilar
                string fbxYolu = vekilKlasoru + "/" + ada.ad + "_Yapilar.fbx";
                GameObject fbx = AssetDatabase.LoadAssetAtPath<GameObject>(fbxYolu);
                if (fbx != null)
                {
                    GameObject yapilar = (GameObject)PrefabUtility.InstantiatePrefab(fbx, vekil.transform);
                    yapilar.name = "Yapilar";
                    yapilar.transform.localPosition = Vector3.zero;
                    // OBJ (X ters) -> Blender (-Z ileri, Y yukari) -> FBX (Bake Axis Conversion) zinciri modeli Y ekseninde 180 derece dondurur; burada geri cevrilir
                    yapilar.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                    yapilar.transform.localScale = Vector3.one;
                    foreach (MeshRenderer r in yapilar.GetComponentsInChildren<MeshRenderer>(true))
                    {
                        if (dunyaMateryali != null)
                        {
                            Material[] dizi = new Material[Mathf.Max(1, r.sharedMaterials.Length)];
                            for (int i = 0; i < dizi.Length; i++) dizi[i] = dunyaMateryali;
                            r.sharedMaterials = dizi;
                        }
                        parcalar.Add(r);
                    }
                }
                else
                {
                    Debug.LogWarning("[AdaVekili] " + fbxYolu + " yok; " + ada.ad + " vekilinde yapilar atlandi.");
                }

                // Hepsi: golge yok, statik yok, editorde kapali
                foreach (Renderer r in parcalar)
                {
                    r.shadowCastingMode = ShadowCastingMode.Off;
                    GameObjectUtility.SetStaticEditorFlags(r.gameObject, 0);
                    r.enabled = false;
                }

                AdaVekili bilesen = vekil.AddComponent<AdaVekili>();
                bilesen.bolgeOnEki = ada.onek;
                bilesen.arazi = arazi;
                bilesen.vekilParcalari = parcalar.ToArray();
                bilesen.sinir = new Rect(kutu.min.x, kutu.min.z, kutu.size.x, kutu.size.z);
                EditorUtility.SetDirty(bilesen);

                Debug.Log("[AdaVekili] " + ada.ad + " vekili kuruldu, " + parcalar.Count + " renderer, sinir " + bilesen.sinir);
            }

            EditorSceneManager.MarkSceneDirty(dunya);
        }

        // Sahne ve nesne bulma
        static Scene DunyaSahnesi()
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene s = SceneManager.GetSceneAt(i);
                if (s.isLoaded && s.name == dunyaSahneAdi) return s;
            }
            Debug.LogWarning("[AdaVekili] Dunya sahnesi acik degil.");
            return default(Scene);
        }

        static GameObject AraziBul(Scene dunya, Ada ada)
        {
            foreach (GameObject g in dunya.GetRootGameObjects())
            {
                if (g.name != "Arazi") continue;
                Transform t = g.transform.Find(ada.araziAdi);
                if (t != null) return t.gameObject;
            }
            return null;
        }

        static bool BolgeSahnesiMi(Scene s, Ada ada)
        {
            string yol = s.path;
            if (string.IsNullOrEmpty(yol) || !yol.Contains(bolgeKlasoru)) return false;
            return Path.GetFileNameWithoutExtension(yol).StartsWith(ada.onek);
        }

        static bool BolgeSahneleriAcikMi(Ada ada)
        {
            string[] guidler = AssetDatabase.FindAssets("t:Scene", new[] { bolgeSahneKlasoru });
            foreach (string guid in guidler)
            {
                string yol = AssetDatabase.GUIDToAssetPath(guid);
                if (!Path.GetFileNameWithoutExtension(yol).StartsWith(ada.onek)) continue;
                Scene s = SceneManager.GetSceneByPath(yol);
                if (!s.IsValid() || !s.isLoaded)
                {
                    Debug.LogWarning("[AdaVekili] Bolge sahnesi acik degil: " + yol + ". Dunya ve " + ada.ad + " bolgelerinin hepsini ac.");
                    return false;
                }
            }
            return true;
        }

        // Pivot ve sinir
        static bool PivotHesapla(Scene dunya, Ada ada, out Vector3 pivot)
        {
            Bounds kutu;
            return PivotHesapla(dunya, ada, out pivot, out kutu);
        }

        static bool PivotHesapla(Scene dunya, Ada ada, out Vector3 pivot, out Bounds kutu)
        {
            pivot = Vector3.zero;
            kutu = new Bounds();
            GameObject arazi = AraziBul(dunya, ada);
            if (arazi == null) { Debug.LogWarning("[AdaVekili] " + ada.araziAdi + " bulunamadi."); return false; }

            bool ilk = true;
            foreach (MeshRenderer r in arazi.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (ilk) { kutu = r.bounds; ilk = false; }
                else kutu.Encapsulate(r.bounds);
            }
            if (ilk) { Debug.LogWarning("[AdaVekili] " + ada.araziAdi + " altinda renderer yok."); return false; }

            pivot = new Vector3(Mathf.Round(kutu.center.x), 0f, Mathf.Round(kutu.center.z));
            return true;
        }

        static Material AraziMateryali(GameObject arazi)
        {
            foreach (MeshRenderer r in arazi.GetComponentsInChildren<MeshRenderer>(true))
                if (r.sharedMaterial != null) return r.sharedMaterial;
            return null;
        }

        static void KlasorHazirla()
        {
            if (!AssetDatabase.IsValidFolder(vekilKlasoru))
                AssetDatabase.CreateFolder("Assets/_Game/Models", "Vekil");
        }

        // LOD secimi: en sadeden baslayip hedef ucgene ulasan ilk LOD; mesh'te LOD yoksa -1 (alt mesh'in tamami)
        static int LodSec(Mesh mesh, float hedefUcgen)
        {
            if (mesh.lodCount <= 1) return -1;
            for (int lod = mesh.lodCount - 1; lod > 0; lod--)
            {
                long ucgen = 0;
                for (int sm = 0; sm < mesh.subMeshCount; sm++) ucgen += mesh.GetLod(sm, lod).indexCount / 3;
                if (ucgen >= hedefUcgen) return lod;
            }
            return 0;
        }

        // Mesh okuma
        // lod < 0 veya mesh'te LOD yoksa alt mesh'in kendi araligi; aksi halde istenen LOD (en fazla son LOD).
        static void UcgenleriAl(Mesh mesh, int altMesh, int lod, List<int> sonuc)
        {
            sonuc.Clear();
            SubMeshDescriptor tanim = mesh.GetSubMesh(altMesh);
            int baslangic = tanim.indexStart;
            int adet = tanim.indexCount;
            if (lod >= 0 && mesh.lodCount > 1)
            {
                var aralik =mesh.GetLod(altMesh, Mathf.Min(lod, mesh.lodCount - 1));
                baslangic = (int)aralik.indexStart;
                adet = (int)aralik.indexCount;
            }

            int tabanKose = tanim.baseVertex;
            using (Mesh.MeshDataArray dizi = Mesh.AcquireReadOnlyMeshData(mesh))
            {
                Mesh.MeshData veriMesh = dizi[0];
                if (veriMesh.indexFormat == IndexFormat.UInt16)
                {
                    Unity.Collections.NativeArray<ushort> veri = veriMesh.GetIndexData<ushort>();
                    for (int i = 0; i < adet; i++) sonuc.Add(veri[baslangic + i] + tabanKose);
                }
                else
                {
                    Unity.Collections.NativeArray<uint> veri = veriMesh.GetIndexData<uint>();
                    for (int i = 0; i < adet; i++) sonuc.Add((int)veri[baslangic + i] + tabanKose);
                }
            }
        }

        // (a) Yapilar
        static List<MeshRenderer> YapilariSec(Ada ada)
        {
            List<MeshRenderer> sonuc = new List<MeshRenderer>();
            for (int s = 0; s < SceneManager.sceneCount; s++)
            {
                Scene sahne = SceneManager.GetSceneAt(s);
                if (!sahne.isLoaded || !BolgeSahnesiMi(sahne, ada)) continue;

                foreach (GameObject kok in sahne.GetRootGameObjects())
                {
                    foreach (MeshRenderer r in kok.GetComponentsInChildren<MeshRenderer>(false))
                    {
                        if (!r.enabled || !r.gameObject.activeInHierarchy) continue;
                        if (r.name.EndsWith(carpismaSonEki)) continue;
                        MeshFilter f = r.GetComponent<MeshFilter>();
                        if (f == null || f.sharedMesh == null) continue;
                        Vector3 boy = r.bounds.size;
                        if (Mathf.Max(boy.x, Mathf.Max(boy.y, boy.z)) < enKucukYapiBoyu) continue;
                        if (r.GetComponentInParent<LODGroup>() != null) continue;
                        sonuc.Add(r);
                    }
                }
            }
            return sonuc;
        }

        static string F(float d)
        {
            return d.ToString("0.####", CultureInfo.InvariantCulture);
        }

        static int ObjYaz(string yol, Ada ada, List<MeshRenderer> renderers, Vector3 pivot)
        {
            int toplamUcgen = 0;
            int ofset = 1; // OBJ indeksleri 1'den baslar; v, vt, vn ayni sayida
            List<Vector3> kose = new List<Vector3>();
            List<Vector3> normal = new List<Vector3>();
            List<Vector2> uv = new List<Vector2>();
            List<int> indeks = new List<int>();

            using (StreamWriter yazici = new StreamWriter(yol, false, new System.Text.UTF8Encoding(false), 1 << 20))
            {
                yazici.WriteLine("# Storky ada vekili: " + ada.ad + " pivot " + pivot.x.ToString(CultureInfo.InvariantCulture) + " 0 " + pivot.z.ToString(CultureInfo.InvariantCulture));
                for (int n = 0; n < renderers.Count; n++)
                {
                    if (n % 200 == 0 && EditorUtility.DisplayCancelableProgressBar("Ada vekili OBJ", ada.ad + " " + n + "/" + renderers.Count, (float)n / renderers.Count))
                        break;

                    MeshRenderer r = renderers[n];
                    Mesh mesh = r.GetComponent<MeshFilter>().sharedMesh;
                    Matrix4x4 m = r.localToWorldMatrix;
                    Matrix4x4 mn = m.inverse.transpose;
                    bool tersDonus = m.determinant < 0f;

                    mesh.GetVertices(kose);
                    mesh.GetNormals(normal);
                    mesh.GetUVs(0, uv);
                    bool normalVar = normal.Count == kose.Count;
                    bool uvVar = uv.Count == kose.Count;

                    // Boyuna gore LOD: Unity'nin en sade hali boydan bagimsiz ~63 ucgene iniyor (88 m fabrika, deniz feneri bozuluyordu).
                    // En sadeden baslayip boy (m) x ucgenPerMetre ucgene ulasan ilk LOD secilir; kullanilan kose yeniden numaralanir
                    int[] harita = new int[kose.Count];
                    for (int i = 0; i < harita.Length; i++) harita[i] = -1;
                    List<int> kullanilan = new List<int>();
                    List<int> yeniIndeks = new List<int>();

                    Vector3 kutu = r.bounds.size;
                    int enSade = LodSec(mesh, Mathf.Max(kutu.x, kutu.y, kutu.z) * ucgenPerMetre);
                    for (int sm = 0; sm < mesh.subMeshCount; sm++)
                    {
                        if (mesh.GetSubMesh(sm).topology != MeshTopology.Triangles) continue;
                        UcgenleriAl(mesh, sm, enSade, indeks);
                        for (int i = 0; i + 2 < indeks.Count; i += 3)
                        {
                            for (int k = 0; k < 3; k++)
                            {
                                int eski = indeks[i + k];
                                if (harita[eski] < 0) { harita[eski] = kullanilan.Count; kullanilan.Add(eski); }
                                yeniIndeks.Add(harita[eski]);
                            }
                        }
                    }
                    if (yeniIndeks.Count == 0) continue;

                    string nesneAdi = r.name.Replace(' ', '_');
                    yazici.WriteLine("o " + nesneAdi + "_" + n);

                    for (int i = 0; i < kullanilan.Count; i++)
                    {
                        int k = kullanilan[i];
                        Vector3 p = m.MultiplyPoint3x4(kose[k]) - pivot;
                        yazici.WriteLine("v " + F(-p.x) + " " + F(p.y) + " " + F(p.z));
                    }
                    for (int i = 0; i < kullanilan.Count; i++)
                    {
                        Vector2 t = uvVar ? uv[kullanilan[i]] : Vector2.zero;
                        yazici.WriteLine("vt " + F(t.x) + " " + F(t.y));
                    }
                    for (int i = 0; i < kullanilan.Count; i++)
                    {
                        Vector3 nv = normalVar ? mn.MultiplyVector(normal[kullanilan[i]]).normalized : Vector3.up;
                        yazici.WriteLine("vn " + F(-nv.x) + " " + F(nv.y) + " " + F(nv.z));
                    }

                    // X ters cevrildigi icin uclu sirasi ters; negatif olcekte tekrar ters
                    for (int i = 0; i + 2 < yeniIndeks.Count; i += 3)
                    {
                        int a = yeniIndeks[i] + ofset;
                        int b = yeniIndeks[i + 1] + ofset;
                        int c = yeniIndeks[i + 2] + ofset;
                        if (!tersDonus) { int gecici = b; b = c; c = gecici; }
                        yazici.WriteLine("f " + a + "/" + a + "/" + a + " " + b + "/" + b + "/" + b + " " + c + "/" + c + "/" + c);
                    }

                    ofset += kullanilan.Count;
                    toplamUcgen += yeniIndeks.Count / 3;
                }
            }
            return toplamUcgen;
        }

        // (b) Arazi
        static Mesh AraziMeshiBirlestir(GameObject arazi, Vector3 pivot)
        {
            List<Vector3> koseler = new List<Vector3>();
            List<Vector3> normaller = new List<Vector3>();
            List<Vector2> uvler = new List<Vector2>();
            List<int> ucgenler = new List<int>();

            List<Vector3> k = new List<Vector3>();
            List<Vector3> n = new List<Vector3>();
            List<Vector2> u = new List<Vector2>();
            List<int> indeks = new List<int>();

            MeshFilter[] filtreler = arazi.GetComponentsInChildren<MeshFilter>(true);
            for (int fi = 0; fi < filtreler.Length; fi++)
            {
                MeshFilter f = filtreler[fi];
                if (f.name.EndsWith(carpismaSonEki) || f.sharedMesh == null) continue;
                EditorUtility.DisplayProgressBar("Arazi vekili", f.name, (float)fi / filtreler.Length);

                Mesh mesh = f.sharedMesh;
                Matrix4x4 m = f.transform.localToWorldMatrix;
                Matrix4x4 mn = m.inverse.transpose;
                bool tersDonus = m.determinant < 0f;

                mesh.GetVertices(k);
                mesh.GetNormals(n);
                mesh.GetUVs(0, u);
                bool normalVar = n.Count == k.Count;
                bool uvVar = u.Count == k.Count;

                UcgenleriAl(mesh, 0, araziLod, indeks);

                int[] harita = new int[k.Count];
                for (int i = 0; i < harita.Length; i++) harita[i] = -1;

                int ilkIndeks = ucgenler.Count;
                for (int i = 0; i + 2 < indeks.Count; i += 3)
                {
                    int[] uc = { indeks[i], indeks[i + 1], indeks[i + 2] };
                    for (int c = 0; c < 3; c++)
                    {
                        int eski = uc[c];
                        if (harita[eski] < 0)
                        {
                            harita[eski] = koseler.Count;
                            koseler.Add(m.MultiplyPoint3x4(k[eski]) - pivot);
                            normaller.Add(normalVar ? mn.MultiplyVector(n[eski]).normalized : Vector3.up);
                            uvler.Add(uvVar ? u[eski] : Vector2.zero);
                        }
                    }
                    if (tersDonus) { int t = uc[1]; uc[1] = uc[2]; uc[2] = t; }
                    ucgenler.Add(harita[uc[0]]);
                    ucgenler.Add(harita[uc[1]]);
                    ucgenler.Add(harita[uc[2]]);
                }
            }
            EditorUtility.ClearProgressBar();

            if (ucgenler.Count == 0) return null;

            Mesh sonuc = new Mesh();
            sonuc.name = arazi.name + "_Vekil";
            if (koseler.Count > 65535) sonuc.indexFormat = IndexFormat.UInt32;
            sonuc.SetVertices(koseler);
            sonuc.SetNormals(normaller);
            sonuc.SetUVs(0, uvler);
            sonuc.SetIndices(ucgenler, MeshTopology.Triangles, 0);
            sonuc.RecalculateBounds();
            return sonuc;
        }

        static void KopyalaMesh(Mesh kaynak, Mesh hedef)
        {
            hedef.indexFormat = kaynak.indexFormat;
            hedef.SetVertices(kaynak.vertices);
            hedef.SetNormals(kaynak.normals);
            hedef.SetUVs(0, new List<Vector2>(kaynak.uv));
            hedef.SetIndices(kaynak.triangles, MeshTopology.Triangles, 0);
            hedef.RecalculateBounds();
        }
    }
}
