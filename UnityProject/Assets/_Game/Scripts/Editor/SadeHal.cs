using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Storky.Editor
{
    // Agir modellerin orta mesafe hali (Oturum 41). Unity'nin kendi sadelestirmesi palet renklerini sildigi icin bu modellerde
    // durduruluyor (LodRenkSiniri) ve model uzakta da tam ayrintida ciziliyordu. Burada rengi koruyan sade hal uretilir:
    // 1) menu asil modeli OBJ yazar -> Kaynak/Blender/UzakVekil.py (sade) -> Models/Sade/<Ad>.obj, 2) prefab kurucu Ekle'yi cagirir.
    public static class SadeHal
    {
        // Ayarlar
        public const string klasor = "Assets/_Game/Models/Sade";
        public const string nesneAdi = "Sade";
        const int enAzUcgen = 400;                  // modelin ucgeni
        const int enAzToplam = 12000;               // dunyadaki kopyalariyla toplam ucgeni
        const float metreBasinaMesafe = 12f;
        const float enYakin = 45f, enUzak = 130f;

        // Bundan yakinda asil model cizilir
        public static float Mesafe(float boy) => Mathf.Clamp(boy * metreBasinaMesafe, enYakin, enUzak);

        static string CalismaKlasoru => Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../Others/Storky-Others/Vekil/SadeGirdi"));

        // Acik bolge sahnelerinde cok yer tutan ve kendiliginden sadelesmeyen modelleri yazar
        [MenuItem("Storky/Dunya/Uzak vekiller/4 Agir modelleri disa aktar (sade hal)")]
        static void DisaAktar()
        {
            if (Directory.Exists(CalismaKlasoru)) foreach (string eski in Directory.GetFiles(CalismaKlasoru, "*.obj")) File.Delete(eski);
            Directory.CreateDirectory(CalismaKlasoru);

            var kopya = new Dictionary<string, int>();
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene s = SceneManager.GetSceneAt(i);
                if (!s.isLoaded || !s.path.Contains("Bolgeler/")) continue;
                foreach (GameObject kok in s.GetRootGameObjects())
                    foreach (MeshRenderer r in kok.GetComponentsInChildren<MeshRenderer>())
                    {
                        string yol = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(r);
                        if (!yol.StartsWith(YerlesimPrefabKurucu.prefabKlasoru)) continue;
                        kopya.TryGetValue(yol, out int n);
                        kopya[yol] = n + 1;
                    }
            }

            int yazilan = 0;
            foreach (var oge in kopya)
            {
                string ad = Path.GetFileNameWithoutExtension(oge.Key);
                if (ad.StartsWith(TarlaSade.onEk)) continue;
                var ornek = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(oge.Key));
                ornek.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                List<MeshRenderer> parcalar = ornek.GetComponentsInChildren<MeshRenderer>().Where(r => r.name != nesneAdi && r.enabled).ToList();
                Mesh mesh = parcalar.Count == 1 ? parcalar[0].GetComponent<MeshFilter>().sharedMesh : null;
                if (mesh != null && mesh.lodCount == 1)
                {
                    int ucgen = (int)mesh.GetIndexCount(0) / 3, adet = oge.Value;
                    if (ucgen >= enAzUcgen && ucgen * adet >= enAzToplam)
                    {
                        Vector3 b = parcalar[0].bounds.size;
                        float mesafe = Mesafe(Mathf.Max(b.x, Mathf.Max(b.y, b.z)));
                        UzakVekilKurucu.ObjYaz(Path.Combine(CalismaKlasoru, ad + "@" + Mathf.RoundToInt(mesafe) + ".obj"), ad, parcalar, Vector3.zero);
                        yazilan++;
                    }
                }
                Object.DestroyImmediate(ornek);
            }
            Debug.Log("[SadeHal] " + yazilan + " model yazildi: " + CalismaKlasoru);
        }

        // Prefab'a sade kademeyi ekler (varsa). gizleme: bundan uzakta hic cizilmez, 0 ise hep cizilir
        public static bool Ekle(GameObject kok, string ad, float gizleme)
        {
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(klasor + "/" + ad + ".obj");
            MeshRenderer asil = kok.GetComponentInChildren<MeshRenderer>(true);
            if (mesh == null || asil == null) return false;

            var nesne = new GameObject(nesneAdi, typeof(MeshFilter), typeof(MeshRenderer));
            nesne.transform.SetParent(kok.transform, false);
            nesne.GetComponent<MeshFilter>().sharedMesh = mesh;
            var sade = nesne.GetComponent<MeshRenderer>();
            sade.sharedMaterials = new[] { asil.sharedMaterial };
            sade.shadowCastingMode = asil.shadowCastingMode;
            Vector3 b = asil.bounds.size;
            DekorGizleme.Kur(kok, Mesafe(Mathf.Max(b.x, Mathf.Max(b.y, b.z))), sade, gizleme);
            return true;
        }
    }
}
