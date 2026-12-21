using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Storky.Editor
{
    // Ic mekan pencerelerinin arkasindaki 360 derece goruntuyu (kup harita) binanin oyundaki gercek yerinden ceker
    // (Others/Storky-Others/IcMekanPlani.md Asama 4, Oturum 34). Play'de calisir: dunyanin butun bolgeleri yuklu olmali.
    // Leylek her binanin kapisina tasinir, bir sure beklenir (yakin dekor ve LOD yerine otursun), bina gizlenip
    // ortasindan 6 yone bakilir. Goruntu Textures/Pencere/<Ad>.png (6'li yatay serit) olarak kup doku diye kaydedilir;
    // _Donus (ic sahne kapisi +Z ile distaki kapinin yonu arasindaki aci) materyale yazilir.
    // Dunya degisince (yerlesim duzeltmeleri) yeniden cekilir: menu "Storky/Ic mekan/Pencere goruntulerini cek".
    public static class KupHaritaCekici
    {
        // Binalar: dis kapi (Dunya > Kapilar), materyal, camin dis yuzde ortalama yuksekligi (m)
        struct Bina
        {
            public string ad, kapi, materyal;
            public float yukseklik;
        }

        static readonly Bina[] binalar =
        {
            new Bina { ad = "StorkyEviIc", kapi = "StorkyEviKapisi", materyal = IcMekanCamlari.PencereMateryali("StorkyEviIc"), yukseklik = 1.1f },
            new Bina { ad = "FabrikaIc", kapi = "FabrikaKapisi", materyal = IcMekanCamlari.PencereMateryali("FabrikaIc"), yukseklik = 6f },
        };

        const string dokuKlasoru = "Assets/_Game/Textures/Pencere";
        const int boyut = 512;
        const double bekleme = 2.0;

        // Sira
        static Queue<Bina> sira;
        static Bina simdiki;
        static double cekimZamani;
        static bool gizlendi;

        // Gizleme ile cekim arasinda tasinanlar (gizleme ancak sonraki karede islenir)
        static List<Renderer> gizli = new List<Renderer>();
        static Vector3 nokta, merkez, kapiYeri;
        static string binaAdi;

        // Menu
        [MenuItem("Storky/Ic mekan/Pencere goruntulerini cek")]
        static void MenuCek()
        {
            if (!Application.isPlaying)
            {
                EditorUtility.DisplayDialog("Pencere goruntuleri", "Play'e gir (dunya yuklensin), sonra yeniden sec.", "Tamam");
                return;
            }
            Basla();
        }

        public static void Basla()
        {
            sira = new Queue<Bina>(binalar);
            EditorApplication.update -= Adim;
            SiradakiniHazirla();
        }

        static void SiradakiniHazirla()
        {
            if (sira.Count == 0)
            {
                EditorApplication.update -= Adim;
                AssetDatabase.SaveAssets();
                Debug.Log("Pencere goruntuleri cekildi.");
                return;
            }
            simdiki = sira.Dequeue();
            GameObject kapi = GameObject.Find(simdiki.kapi);
            var leylek = Object.FindFirstObjectByType<LeylekHareket>();
            if (kapi == null || leylek == null)
            {
                Debug.LogError("Kapi ya da leylek yok: " + simdiki.kapi);
                SiradakiniHazirla();
                return;
            }
            leylek.transform.position = kapi.transform.position;
            Physics.SyncTransforms();
            cekimZamani = EditorApplication.timeSinceStartup + bekleme;
            gizlendi = false;
            EditorApplication.update -= Adim;
            EditorApplication.update += Adim;
        }

        static void Adim()
        {
            if (EditorApplication.timeSinceStartup < cekimZamani) return;
            if (!gizlendi)
            {
                gizlendi = true;
                string hata = null;
                try { hata = Gizle(simdiki); }
                catch (System.Exception e) { Debug.LogException(e); hata = "hata"; }
                if (hata == null) { cekimZamani = EditorApplication.timeSinceStartup + 0.5; return; }
                Debug.LogError(hata);
            }
            else
            {
                try { Debug.Log(Cek(simdiki)); }
                catch (System.Exception e) { Debug.LogException(e); }
                finally { Goster(); }
            }
            EditorApplication.update -= Adim;
            SiradakiniHazirla();
        }

        static void Goster()
        {
            foreach (var r in gizli) if (r != null) r.enabled = true;
            gizli.Clear();
        }

        // Gizleme: binanin kendisi, ortasi bina alaninda kalan parcalari (cati, baca, kapi) ve leylek
        static string Gizle(Bina b)
        {
            Vector3 kapi = GameObject.Find(b.kapi).transform.position;
            kapiYeri = kapi;

            // bina: kapinin hemen icindeki noktayi kapsayan en buyuk gorunus
            Renderer bina = null;
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                if (!r.enabled || r.GetComponentInParent<LeylekHareket>() != null) continue;
                Bounds s = r.bounds;
                s.Expand(1.5f);
                // deniz, arazi ve vekil gibi dev parcalar bina sayilmaz
                if (!s.Contains(kapi) || s.size.y < 3f || s.size.x > 150f || s.size.z > 150f) continue;
                if (bina == null || r.bounds.size.sqrMagnitude > bina.bounds.size.sqrMagnitude) bina = r;
            }
            if (bina == null) return "Bina bulunamadi: " + b.ad;

            merkez = bina.bounds.center;
            binaAdi = bina.name;
            float tabanY = Mathf.Min(kapi.y, bina.bounds.min.y + 0.3f);
            nokta = new Vector3(merkez.x, tabanY + b.yukseklik, merkez.z);

            // arazi, deniz ve vekil gibi dev parcalar kalir
            gizli.Clear();
            float yaricap = Mathf.Max(bina.bounds.extents.x, bina.bounds.extents.z);
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (!r.enabled) continue;
                bool leylekMi = r.GetComponentInParent<LeylekHareket>() != null;
                Bounds s = r.bounds;
                Vector3 fark = s.center - merkez;
                fark.y = 0f;
                bool dev = s.size.x > 150f || s.size.z > 150f;
                if (leylekMi || (!dev && fark.magnitude < yaricap && s.max.y > bina.bounds.min.y))
                {
                    r.enabled = false;
                    gizli.Add(r);
                }
            }
            return null;
        }

        // Cekim
        static string Cek(Bina b)
        {

            var kameraNesnesi = new GameObject("KupHaritaKamerasi");
            var kamera = kameraNesnesi.AddComponent<Camera>();
            kamera.transform.position = nokta;
            kamera.nearClipPlane = 0.3f;
            kamera.farClipPlane = 4000f;
            Camera ana = Camera.main;
            if (ana != null)
            {
                kamera.clearFlags = ana.clearFlags;
                kamera.backgroundColor = ana.backgroundColor;
            }

            // 6 yuz ayri ayri, 90 derecelik kare goruntuyle cekilir (Unity'nin 6'li serit duzeni: +X -X +Y -Y +Z -Z)
            kamera.fieldOfView = 90f;
            kamera.aspect = 1f;
            var yuz = new RenderTexture(boyut, boyut, 24, RenderTextureFormat.ARGB32);
            var serit = new Texture2D(boyut * 6, boyut, TextureFormat.RGB24, false);
            Quaternion[] yonler =
            {
                Quaternion.LookRotation(Vector3.right, Vector3.up), Quaternion.LookRotation(Vector3.left, Vector3.up),
                Quaternion.LookRotation(Vector3.up, Vector3.back), Quaternion.LookRotation(Vector3.down, Vector3.forward),
                Quaternion.LookRotation(Vector3.forward, Vector3.up), Quaternion.LookRotation(Vector3.back, Vector3.up),
            };
            try
            {
                kamera.targetTexture = yuz;
                for (int i = 0; i < 6; i++)
                {
                    kamera.transform.rotation = yonler[i];
                    kamera.Render();
                    RenderTexture.active = yuz;
                    serit.ReadPixels(new Rect(0, 0, boyut, boyut), i * boyut, 0);
                }
                serit.Apply();
            }
            finally
            {
                RenderTexture.active = null;
                kamera.targetTexture = null;
                Object.DestroyImmediate(kameraNesnesi);
                yuz.Release();
            }

            // kaydet ve kup doku olarak ice aktar
            Directory.CreateDirectory(dokuKlasoru);
            string yol = dokuKlasoru + "/" + b.ad + ".png";
            File.WriteAllBytes(yol, serit.EncodeToPNG());
            Object.DestroyImmediate(serit);
            AssetDatabase.ImportAsset(yol);
            var ice = (TextureImporter)AssetImporter.GetAtPath(yol);
            ice.textureShape = TextureImporterShape.TextureCube;
            ice.generateCubemap = TextureImporterGenerateCubemap.AutoCubemap;
            ice.wrapMode = TextureWrapMode.Clamp;
            ice.maxTextureSize = 1024;
            ice.SaveAndReimport();

            // donus: ic sahnede kapi +Z yonunde; distaki kapinin bina merkezine gore yonu
            Vector3 d = kapiYeri - merkez;
            float donus = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            Material m = IcMekanCamlari.PencereMateryaliHazirla(b.ad);
            m.SetTexture("_KupHarita", AssetDatabase.LoadAssetAtPath<Cubemap>(yol));
            m.SetFloat("_Donus", donus);
            EditorUtility.SetDirty(m);
            return b.ad + ": " + binaAdi + " merkezinden (" + nokta.ToString("F1") + ") cekildi, donus " + donus.ToString("F0") + ", " + gizli.Count + " gorunus gizlendi";
        }
    }
}
