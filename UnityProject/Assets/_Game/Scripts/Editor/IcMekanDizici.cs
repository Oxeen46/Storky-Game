using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Storky.Editor
{
    // Kaynak/Dunya/IcMekanYerlesim.json'daki ic mekanlari ayri sahnelere dizer (Others/Storky-Others/IcMekanPlani.md).
    // Sahneyi bastan kurar; sahnede elle yapilan degisiklik silinir. Distaki giris kapilari Dunya sahnesinde, "Kapilar" altindadir.
    public static class IcMekanDizici
    {
        // Dosya yollari
        const string yerlesimGoreli = "Kaynak/Dunya/IcMekanYerlesim.json";
        const string sahneKlasoru = "Assets/_Game/Scenes/IcMekan";
        static readonly string[] modelKlasorleri = { "Assets/_Game/Models/Binalar/", "Assets/_Game/Models/Dekor/" };
        const string prefabKlasoru = "Assets/_Game/Prefabs/Yerlesim/";
        const string materyalYolu = "Assets/_Game/Materials/IcMekan.mat";
        const string sonIslemAdi = "SonIslem t:VolumeProfile";

        // Carpistiricisiz birakilan ince veya kucuk esyalar
        static readonly HashSet<string> carpismasiz = new HashSet<string>
        {
            "Hali01", "Hali02", "Mektup01", "CalarSaat01", "Caydanlik01", "MasaLambasi01", "LeylekTablosu01",
            "Raf01", "Ayicik01", "OyuncakTekne01", "FabrikaKablolari01", "Ordekcik01", "Havlu01",
        };

        // Menu
        [MenuItem("Storky/Ic mekan/Sahneleri kur")]
        static void MenuKur()
        {
            if (!EditorUtility.DisplayDialog("Ic mekan", "Uc ic mekan sahnesi bastan kurulacak; icinde elle yapilan degisiklikler silinir.", "Kur", "Vazgec")) return;
            Debug.Log(Kur());
        }

        public static string Kur()
        {
            if (Application.isPlaying) return "Play acikken kurulmaz.";
            string yol = Path.Combine(YerlesimPrefabKurucu.DepoKoku(), yerlesimGoreli);
            JObject veri = JObject.Parse(File.ReadAllText(yol, Encoding.UTF8));
            if (!AssetDatabase.IsValidFolder(sahneKlasoru)) AssetDatabase.CreateFolder("Assets/_Game/Scenes", "IcMekan");

            Material materyal = MateryalHazirla();
            var ozet = new StringBuilder();
            Scene onceki = SceneManager.GetActiveScene();
            foreach (var oge in veri) ozet.AppendLine(SahneKur(oge.Key, (JObject)oge.Value, materyal));
            if (onceki.isLoaded) SceneManager.SetActiveScene(onceki);
            AssetDatabase.SaveAssets();
            // sahne bastan kuruldu: fabrikadaki leylekler yeniden dizilir
            ozet.Append(CanliDizici.Fabrika());
            return ozet.ToString();
        }

        // Materyal: Dunya'nin kopyasi; lamba isigi acik, golge tonu sicak (dis dunya materyali degismez)
        static Material MateryalHazirla()
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(materyalYolu);
            if (m != null) return m;
            m = new Material(AssetDatabase.LoadAssetAtPath<Material>("Assets/_Game/Materials/Dunya.mat"));
            m.SetFloat("_IcMekan", 1f);
            m.EnableKeyword("_IC_MEKAN");
            m.SetColor("_GolgeRengi", new Color(0.95f, 0.92f, 0.9f));
            AssetDatabase.CreateAsset(m, materyalYolu);
            return m;
        }

        // Sahne
        static string SahneKur(string ad, JObject gruplar, Material materyal)
        {
            string sahneYolu = sahneKlasoru + "/" + ad + ".unity";
            Scene eski = SceneManager.GetSceneByPath(sahneYolu);
            // Once yenisi acilir: tek acik sahne kapatilamaz
            Scene sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(sahne);
            if (eski.isLoaded) EditorSceneManager.CloseScene(eski, true);
            int adet = 0, ucgen = 0;
            foreach (var grup in gruplar)
            {
                Transform kok = new GameObject(gruplar.Count == 1 ? "Esyalar" : grup.Key).transform;
                foreach (JToken satir in (JArray)grup.Value)
                {
                    if (satir["yuk"] != null) { adet += YukKoy((JObject)satir, sahne, kok, materyal); continue; }
                    GameObject nesne = EsyaKoy((JObject)satir, sahne, ad, kok, materyal);
                    foreach (MeshFilter f in nesne.GetComponentsInChildren<MeshFilter>()) ucgen += (int)(f.sharedMesh.GetIndexCount(0) / 3);
                    adet++;
                }
                // Cocuk odasi iki panelin seti: acilista kiz, M5 sonunda Timmy
                if (grup.Key == "Timmy") kok.gameObject.SetActive(false);
            }

            IsikKur(ad);
            KameraKur(ad);
            KuralKur(ad);
            if (!EditorSceneManager.SaveScene(sahne, sahneYolu)) throw new Exception("Sahne kaydedilemedi: " + ad);
            if (SceneManager.sceneCount > 1) EditorSceneManager.CloseScene(sahne, true);
            return ad + ": " + adet + " model, " + ucgen + " ucgen";
        }

        // Esya: Blender (x, y, z) -> Unity (x, z, y); yukaridan bakinca donus yonu tersine doner
        static GameObject EsyaKoy(JObject satir, Scene sahne, string sahneAdi, Transform kok, Material materyal)
        {
            string ad = (string)satir["ad"];
            GameObject model = null;
            foreach (string k in modelKlasorleri)
                if (model == null) model = AssetDatabase.LoadAssetAtPath<GameObject>(k + ad + ".fbx");
            if (model == null) throw new Exception("Model yok: " + ad);

            var nesne = (GameObject)PrefabUtility.InstantiatePrefab(model, sahne);
            JArray yer = (JArray)satir["yer"];
            nesne.transform.SetParent(kok);
            nesne.transform.SetPositionAndRotation(new Vector3((float)yer[0], (float)yer[2], (float)yer[1]), Quaternion.Euler(0f, -(float)satir["aci"], 0f));
            nesne.transform.localScale = Vector3.one * (float)satir["olcek"];

            foreach (MeshRenderer r in nesne.GetComponentsInChildren<MeshRenderer>())
            {
                // Yakindan bakilir: sadelesme gec baslar. Kabugun yuzleri ice bakar; isigi disaridan kesmesi icin golgesi cift yuzlu
                r.meshLodSelectionBias = -3f;
                Material cam = IcMekanCamlari.Sec(r, sahneAdi);   // pencere: 360 derece goruntu, ofis: saydam cam (Oturum 34)
                r.sharedMaterial = cam != null ? cam : materyal;
                if (cam != null || r.name.EndsWith("_Pencere")) r.shadowCastingMode = ShadowCastingMode.Off;
                else if (ad.EndsWith("Ic")) r.shadowCastingMode = ShadowCastingMode.TwoSided;
            }
            EsyaHareketKurucu.Uygula(nesne, true);
            if (!carpismasiz.Contains(ad) && !SekilliCarpisma(nesne, ad) && nesne.GetComponentInChildren<Collider>() == null) KutuEkle(nesne);
            return nesne;
        }

        // Dis dunyadaki prefabin gorunuse uyan carpismasi iceride de kullanilir: kazanin kubbesi, soba borusu (hata notu 3 ve 19, Oturum 46).
        // Oda kabugu ve bant kendi carpismasini korur
        static bool SekilliCarpisma(GameObject nesne, string ad)
        {
            if (ad.EndsWith("Ic") || ad.StartsWith("IcBant")) return false;
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabKlasoru + ad + ".prefab");
            Transform sekil = prefab != null ? prefab.transform.Find(CarpismaUretici.kokAdi) : null;
            if (sekil == null) return false;
            foreach (Collider c in nesne.GetComponentsInChildren<Collider>(true)) if (!c.isTrigger) UnityEngine.Object.DestroyImmediate(c);
            GameObject kopya = UnityEngine.Object.Instantiate(sekil.gameObject, nesne.transform, false);
            kopya.name = CarpismaUretici.kokAdi;
            return true;
        }

        // Bandin ustunde ilerleyen kundaklar: "yer" yolun ortasi, "yuk" yolun boyu ve aralik (m)
        static int YukKoy(JObject satir, Scene sahne, Transform kok, Material materyal)
        {
            JArray yer = (JArray)satir["yer"];
            var yuk = new GameObject((string)satir["ad"]).AddComponent<BantYuku>();
            yuk.transform.SetParent(kok);
            yuk.transform.position = new Vector3((float)yer[0], (float)yer[2], (float)yer[1]);
            yuk.boy = (float)satir["yuk"]["boy"];
            int n = Mathf.Max(1, Mathf.RoundToInt(yuk.boy / (float)satir["yuk"]["aralik"]));
            for (int i = 0; i < n; i++)
            {
                string ad = i % 2 == 0 ? "BantKundagi01" : "BantKundagi02";
                var k = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(modelKlasorleri[1] + ad + ".fbx"), sahne);
                k.transform.SetParent(yuk.transform, false);
                k.transform.localPosition = new Vector3(yuk.boy * ((i + 0.5f) / n - 0.5f), 0f, 0f);
                foreach (MeshRenderer r in k.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = materyal;
            }
            return n;
        }

        static void KutuEkle(GameObject nesne)
        {
            foreach (MeshFilter f in nesne.GetComponentsInChildren<MeshFilter>())
            {
                var kutu = f.gameObject.AddComponent<BoxCollider>();
                kutu.center = f.sharedMesh.bounds.center;
                kutu.size = f.sharedMesh.bounds.size;
            }
        }

        // Isik: pisirme yok, gercek zamanli
        static void IsikKur(string ad)
        {
            Transform kok = new GameObject("Isiklar").transform;
            RenderSettings.fog = false;
            RenderSettings.skybox = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Game/Materials/Gokyuzu.mat");
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;

            switch (ad)
            {
                case "StorkyEviIc":
                    Ortam(new Color(0.78f, 0.74f, 0.7f), new Color(0.76f, 0.7f, 0.64f), new Color(0.62f, 0.52f, 0.44f));
                    Gunes(kok, new Vector3(30f, 238f, 0f), new Color(1f, 0.9f, 0.74f), 1.5f);
                    Nokta(kok, "Tavan", new Vector3(0f, 3.1f, 0f), new Color(1f, 0.88f, 0.72f), 3f, 8f);
                    Nokta(kok, "Soba", new Vector3(-1.95f, 0.55f, -2.3f), new Color(1f, 0.5f, 0.2f), 1.6f, 3.5f);
                    Nokta(kok, "Banyo", new Vector3(5.41f, 2.2f, -3.13f), new Color(1f, 0.92f, 0.8f), 1.7f, 4.5f);
                    break;
                case "FabrikaIc":
                    Ortam(new Color(0.8f, 0.82f, 0.86f), new Color(0.76f, 0.74f, 0.74f), new Color(0.72f, 0.66f, 0.62f));
                    // pencereden görünen dünyanın güneşiyle aynı yön (dünya 225, bina 179 derece dönük): arka ve sol pencerelerden girer
                    Gunes(kok, new Vector3(38f, 46f, 0f), new Color(1f, 0.93f, 0.8f), 1.4f);
                    Nokta(kok, "Salon1", new Vector3(-14.7f, 4.6f, 0f), new Color(1f, 0.92f, 0.8f), 11f, 18f);
                    Nokta(kok, "Salon2", new Vector3(0f, 4.6f, 0f), new Color(1f, 0.92f, 0.8f), 11f, 18f);
                    Nokta(kok, "Salon3", new Vector3(14.7f, 4.6f, 0f), new Color(1f, 0.92f, 0.8f), 11f, 18f);
                    Nokta(kok, "Ofis", new Vector3(18.8f, 4.5f, -10.4f), new Color(1f, 0.85f, 0.65f), 1.5f, 6f);
                    break;
                default:
                    // Gece (acilis paneli): pencereden ay, komodinde sicak lamba
                    Ortam(new Color(0.42f, 0.46f, 0.6f), new Color(0.38f, 0.4f, 0.52f), new Color(0.32f, 0.3f, 0.34f));
                    Gunes(kok, new Vector3(38f, 15f, 0f), new Color(0.6f, 0.72f, 1f), 0.7f);
                    Nokta(kok, "Lamba", new Vector3(-1.45f, 1.15f, -1.05f), new Color(1f, 0.74f, 0.42f), 1f, 4.5f);
                    break;
            }

            // Sahne tek basina acilinca oyundaki renkler gorunsun
            var sonIslem = new GameObject("SonIslem").AddComponent<Volume>();
            sonIslem.isGlobal = true;
            foreach (string guid in AssetDatabase.FindAssets(sonIslemAdi, new[] { "Assets/_Game" }))
                sonIslem.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(AssetDatabase.GUIDToAssetPath(guid));
        }

        // Onizleme kamerasi: yalnizca editorde, sahne tek basina acilinca bakmak icin (build'e girmez)
        static void KameraKur(string ad)
        {
            var kamera = new GameObject("OnizlemeKamerasi").AddComponent<Camera>();
            kamera.gameObject.tag = "EditorOnly";
            kamera.gameObject.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
            kamera.depth = -10f;
            kamera.nearClipPlane = 0.05f;
            kamera.fieldOfView = 68f;
            Vector3 yer = new Vector3(0.6f, 2.3f, 3.6f), hedef = new Vector3(-0.2f, 0.9f, -2f);
            if (ad == "FabrikaIc") { yer = new Vector3(-19f, 5.5f, 11.5f); hedef = new Vector3(4f, 1.5f, -4f); }
            else if (ad != "StorkyEviIc") { yer = new Vector3(-1.3f, 2.2f, 1.6f); hedef = new Vector3(0.2f, 0.5f, -1f); }
            kamera.transform.position = yer;
            kamera.transform.LookAt(hedef);
        }

        // Oynanabilir ic mekanlar: kurallar ve cikis kapisi (cocuk odasi yalnizca cizgi roman seti)
        static void KuralKur(string ad)
        {
            bool ev = ad == "StorkyEviIc";
            if (!ev && ad != "FabrikaIc") return;
            var sahne = new GameObject("IcMekanSahnesi").AddComponent<IcMekanSahnesi>();
            sahne.yerAdi = ev ? "Storky's House (inside)" : "Cradle Line Hall (inside)";
            sahne.kosmaAcik = !ev;
            sahne.kameraMesafe = ev ? 3f : 4f;
            var cikis = new GameObject("CikisKapisi").AddComponent<KapiGecisi>();
            cikis.transform.SetPositionAndRotation(new Vector3(0f, 0f, ev ? 4.4f : 13.25f), Quaternion.Euler(0f, 180f, 0f));
            cikis.alan = ev ? new Vector2(2f, 1.8f) : new Vector2(5f, 2.5f);
            cikis.varisUzakligi = ev ? 1.6f : 2.4f;
            cikis.simgeMesafesi = ev ? 12.5f : 22.5f;
            cikis.simgeYeri = ev ? new Vector2(0.2f, 0.85f) : new Vector2(0.35f, 1.5f);
        }

        static void Ortam(Color gok, Color ufuk, Color zemin)
        {
            RenderSettings.ambientSkyColor = gok;
            RenderSettings.ambientEquatorColor = ufuk;
            RenderSettings.ambientGroundColor = zemin;
        }

        static void Gunes(Transform kok, Vector3 aci, Color renk, float siddet)
        {
            Light isik = Isik(kok, "Gunes", LightType.Directional, renk, siddet);
            isik.transform.rotation = Quaternion.Euler(aci);
            isik.shadows = LightShadows.Soft;
            // Ince kabukta duvar birlesimlerinden isik sizmasin
            isik.GetComponent<UniversalAdditionalLightData>().usePipelineSettings = false;
            isik.shadowBias = 0.02f;
            isik.shadowNormalBias = 0f;
            RenderSettings.sun = isik;
        }

        static void Nokta(Transform kok, string ad, Vector3 yer, Color renk, float siddet, float menzil)
        {
            Light isik = Isik(kok, ad, LightType.Point, renk, siddet);
            isik.transform.position = yer;
            isik.range = menzil;
            isik.shadows = LightShadows.None;
        }

        static Light Isik(Transform kok, string ad, LightType tur, Color renk, float siddet)
        {
            var nesne = new GameObject(ad);
            nesne.transform.SetParent(kok);
            var isik = nesne.AddComponent<Light>();
            nesne.AddComponent<UniversalAdditionalLightData>();
            isik.type = tur;
            isik.color = renk;
            isik.intensity = siddet;
            return isik;
        }
    }
}
