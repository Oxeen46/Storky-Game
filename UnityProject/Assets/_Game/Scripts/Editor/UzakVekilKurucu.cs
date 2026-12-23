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
    // Uzak vekilleri (HLOD) uretir: her bolge sahnesinin buyuk modelleri tek parca sade mesh olur, ana ada arazileri ayri vekil alir.
    // Sira: 1) yapilar OBJ -> Kaynak/Blender/UzakVekil.py sadelestirir -> Models/Vekil/<Sahne>.obj, 2) arazi vekili, 3) sahneye kur.
    // Bolgelerin hepsi acik olmalidir. Ada degisince uc adim yeniden calistirilir.
    public static class UzakVekilKurucu
    {
        // Ana ada arazileri
        static readonly string[] adaArazileri = { "Arazi_Featherby", "Arazi_Villamar" };

        // Ayarlar
        const float bolgeMesafesi = 450f;     // golge 300 m'de biter, kucuk dekor 300 m'de gizlenir; vekil ikisinin de disinda baslar
        const float araziMesafesi = 800f;
        const int araziLod = 3;
        const float enKucukYapiBoyu = 4f;
        const float ucgenPerMetre = 12f;      // Blender'a giden hal: boyun her metresi icin en az bu kadar ucgen
        const int enAzUcgen = 15000;          // bundan hafif bolge (fener, kule) vekil almaz
        const string carpismaSonEki = "_Carpisma";
        const string dunyaSahneAdi = "Dunya";
        const string bolgeKlasoru = "Bolgeler/";
        const string denizOnEki = "Deniz";
        const string vekilKlasoru = "Assets/_Game/Models/Vekil";
        const string dunyaMateryalYolu = "Assets/_Game/Materials/Dunya.mat";
        const string vekilKokAdi = "UzakVekiller";

        // Menuler
        [MenuItem("Storky/Dunya/Uzak vekiller/1 Yapilari disa aktar (OBJ)")]
        static void YapilariDisaAktar()
        {
            string klasor = CalismaKlasoru();
            if (Directory.Exists(klasor)) foreach (string eski in Directory.GetFiles(klasor, "*.obj")) File.Delete(eski);
            Directory.CreateDirectory(klasor);

            int sira = 0;
            List<Scene> bolgeler = BolgeSahneleri();
            foreach (Scene bolge in bolgeler)
            {
                if (EditorUtility.DisplayCancelableProgressBar("Uzak vekil OBJ", bolge.name, (float)sira++ / bolgeler.Count)) break;
                List<MeshRenderer> secilen = YapilariSec(bolge);
                if (secilen.Count == 0) continue;
                string yol = Path.Combine(klasor, bolge.name + ".obj");
                int ucgen = ObjYaz(yol, bolge.name, secilen, Pivot(Sinir(secilen)));
                if (ucgen < enAzUcgen) File.Delete(yol);
                Debug.Log("[UzakVekil] " + bolge.name + ": " + secilen.Count + " nesne, " + ucgen + " ucgen" + (ucgen < enAzUcgen ? " (hafif, vekil almaz)" : ""));
            }
            EditorUtility.ClearProgressBar();
        }

        [MenuItem("Storky/Dunya/Uzak vekiller/2 Arazi vekilini uret")]
        static void AraziVekiliniUret()
        {
            KlasorHazirla();
            foreach (string ad in adaArazileri)
            {
                GameObject arazi = AraziBul(ad);
                if (arazi == null) continue;
                Mesh birlesik = AraziMeshiBirlestir(arazi, Pivot(Sinir(arazi.GetComponentsInChildren<MeshRenderer>(true))));
                if (birlesik == null) { Debug.LogWarning("[UzakVekil] " + ad + " arazi mesh'i bos."); continue; }

                string yol = AraziYolu(ad);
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
                Debug.Log("[UzakVekil] " + ad + ": " + ucgenSayisi + " ucgen -> " + yol);
            }
            AssetDatabase.SaveAssets();
            EditorUtility.ClearProgressBar();
        }

        [MenuItem("Storky/Dunya/Uzak vekiller/3 Vekilleri iceri al ve sahneye kur")]
        static void VekilleriSahneyeKur()
        {
            Scene dunya = DunyaSahnesi();
            if (!dunya.IsValid()) return;
            KlasorHazirla();
            IceriAl(Path.Combine(Path.GetDirectoryName(CalismaKlasoru()), "Cikti"), vekilKlasoru);

            GameObject kok = System.Array.Find(dunya.GetRootGameObjects(), g => g.name == vekilKokAdi);
            if (kok != null) Object.DestroyImmediate(kok);
            kok = new GameObject(vekilKokAdi);
            SceneManager.MoveGameObjectToScene(kok, dunya);
            var bilesen = kok.AddComponent<UzakVekiller>();
            Material dunyaMateryali = AssetDatabase.LoadAssetAtPath<Material>(dunyaMateryalYolu);

            foreach (string ad in adaArazileri)
            {
                GameObject arazi = AraziBul(ad);
                Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(AraziYolu(ad));
                if (arazi == null || mesh == null) { Debug.LogWarning("[UzakVekil] " + ad + " vekili yok; once menu 2."); continue; }
                Bounds kutu = Sinir(arazi.GetComponentsInChildren<MeshRenderer>(true));
                Ekle(bilesen, mesh, arazi.GetComponentInChildren<MeshRenderer>(true).sharedMaterial, null, arazi, kutu, araziMesafesi);
            }

            foreach (Scene bolge in BolgeSahneleri())
            {
                Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(vekilKlasoru + "/" + bolge.name + ".obj");
                if (mesh != null) Ekle(bilesen, mesh, dunyaMateryali, bolge.name, null, Sinir(YapilariSec(bolge)), bolgeMesafesi);
            }
            EditorSceneManager.MarkSceneDirty(dunya);
            Debug.Log("[UzakVekil] " + bilesen.vekiller.Count + " vekil kuruldu.");
        }

        // Blender'in yazdigi OBJ'leri projeye kopyalar; klasor yoksa projedekiler kalir
        public static int IceriAl(string kaynak, string hedef)
        {
            if (!Directory.Exists(kaynak)) return 0;
            string[] dosyalar = Directory.GetFiles(kaynak, "*.obj");
            foreach (string dosya in dosyalar) File.Copy(dosya, hedef + "/" + Path.GetFileName(dosya), true);
            AssetDatabase.Refresh();
            return dosyalar.Length;
        }

        // Golge dusurmez, statik bayrak almaz, editorde kapalidir (oyunda UzakVekiller acar)
        static void Ekle(UzakVekiller bilesen, Mesh mesh, Material materyal, string sahne, GameObject asil, Bounds kutu, float mesafe)
        {
            var nesne = new GameObject("Vekil_" + (sahne ?? asil.name), typeof(MeshFilter), typeof(MeshRenderer));
            nesne.transform.SetParent(bilesen.transform, false);
            nesne.transform.position = Pivot(kutu);
            nesne.GetComponent<MeshFilter>().sharedMesh = mesh;
            var r = nesne.GetComponent<MeshRenderer>();
            r.sharedMaterial = materyal;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.enabled = false;
            bilesen.vekiller.Add(new UzakVekiller.Vekil
            {
                ad = nesne.name, sahne = sahne, asil = asil, parca = r, mesafe = mesafe,
                sinir = new Rect(kutu.min.x, kutu.min.z, kutu.size.x, kutu.size.z),
            });
        }

        // Yollar
        static string CalismaKlasoru() => Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../Others/Storky-Others/Vekil/Girdi"));
        static string AraziYolu(string ad) => vekilKlasoru + "/" + ad + ".asset";

        static void KlasorHazirla()
        {
            if (!AssetDatabase.IsValidFolder(vekilKlasoru)) AssetDatabase.CreateFolder("Assets/_Game/Models", "Vekil");
        }

        // Sahne ve nesne bulma
        static Scene DunyaSahnesi()
        {
            Scene s = SceneManager.GetSceneByName(dunyaSahneAdi);
            if (!s.isLoaded) Debug.LogWarning("[UzakVekil] Dunya sahnesi acik degil.");
            return s.isLoaded ? s : default;
        }

        static GameObject AraziBul(string ad)
        {
            Scene dunya = DunyaSahnesi();
            if (!dunya.IsValid()) return null;
            GameObject kok = System.Array.Find(dunya.GetRootGameObjects(), g => g.name == "Arazi");
            Transform t = kok != null ? kok.transform.Find(ad) : null;
            if (t == null) Debug.LogWarning("[UzakVekil] " + ad + " bulunamadi.");
            return t != null ? t.gameObject : null;
        }

        static List<Scene> BolgeSahneleri()
        {
            var sonuc = new List<Scene>();
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene s = SceneManager.GetSceneAt(i);
                if (s.isLoaded && s.path.Contains(bolgeKlasoru) && !s.name.StartsWith(denizOnEki)) sonuc.Add(s);
            }
            return sonuc;
        }

        // Pivot ve sinir
        static Bounds Sinir(IReadOnlyList<MeshRenderer> parcalar)
        {
            Bounds kutu = parcalar.Count > 0 ? parcalar[0].bounds : default;
            foreach (MeshRenderer r in parcalar) kutu.Encapsulate(r.bounds);
            return kutu;
        }

        static Vector3 Pivot(Bounds kutu) => new Vector3(Mathf.Round(kutu.center.x), 0f, Mathf.Round(kutu.center.z));

        // Vekile girenler: 4 m'den buyuk modeller. Uzakta gizlenen dekor girmez; iki kademeli modelin (tarla, agac) sade hali girer.
        static List<MeshRenderer> YapilariSec(Scene bolge)
        {
            var sonuc = new List<MeshRenderer>();
            foreach (GameObject kok in bolge.GetRootGameObjects())
            {
                foreach (MeshRenderer r in kok.GetComponentsInChildren<MeshRenderer>(false))
                {
                    if (!r.enabled || r.name.EndsWith(carpismaSonEki)) continue;
                    MeshFilter f = r.GetComponent<MeshFilter>();
                    if (f == null || f.sharedMesh == null) continue;
                    Vector3 boy = r.bounds.size;
                    if (Mathf.Max(boy.x, Mathf.Max(boy.y, boy.z)) < enKucukYapiBoyu) continue;
                    var grup = r.GetComponentInParent<LODGroup>();
                    if (grup != null)
                    {
                        LOD[] kademeler = grup.GetLODs();
                        LOD son = kademeler[kademeler.Length - 1];
                        if (son.screenRelativeTransitionHeight > DekorGizleme.hicGizlenmez * 1.5f || System.Array.IndexOf(son.renderers, r) < 0) continue;
                    }
                    sonuc.Add(r);
                }
            }
            return sonuc;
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

        // Yapilar
        static string F(float d)
        {
            return d.ToString("0.####", CultureInfo.InvariantCulture);
        }

        public static int ObjYaz(string yol, string ad, List<MeshRenderer> renderers, Vector3 pivot)
        {
            int toplamUcgen = 0;
            int ofset = 1; // OBJ indeksleri 1'den baslar; v ve vt ayni sayida
            List<Vector3> kose = new List<Vector3>();
            List<Vector2> uv = new List<Vector2>();
            List<int> indeks = new List<int>();

            using (StreamWriter yazici = new StreamWriter(yol, false, new System.Text.UTF8Encoding(false), 1 << 20))
            {
                yazici.WriteLine("# Storky uzak vekil: " + ad + " pivot " + pivot.x.ToString(CultureInfo.InvariantCulture) + " 0 " + pivot.z.ToString(CultureInfo.InvariantCulture));
                for (int n = 0; n < renderers.Count; n++)
                {
                    MeshRenderer r = renderers[n];
                    Mesh mesh = r.GetComponent<MeshFilter>().sharedMesh;
                    Matrix4x4 m = r.localToWorldMatrix;
                    bool tersDonus = m.determinant < 0f;

                    mesh.GetVertices(kose);
                    mesh.GetUVs(0, uv);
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
                    // X ters cevrildigi icin uclu sirasi ters; negatif olcekte tekrar ters
                    for (int i = 0; i + 2 < yeniIndeks.Count; i += 3)
                    {
                        int a = yeniIndeks[i] + ofset;
                        int b = yeniIndeks[i + 1] + ofset;
                        int c = yeniIndeks[i + 2] + ofset;
                        if (!tersDonus) { int gecici = b; b = c; c = gecici; }
                        yazici.WriteLine("f " + a + "/" + a + " " + b + "/" + b + " " + c + "/" + c);
                    }

                    ofset += kullanilan.Count;
                    toplamUcgen += yeniIndeks.Count / 3;
                }
            }
            return toplamUcgen;
        }

        // Arazi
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
