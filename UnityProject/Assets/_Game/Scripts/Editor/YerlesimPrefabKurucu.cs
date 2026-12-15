using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Storky.Editor
{
    // ModelKatalog.json'daki her modelden Assets/_Game/Prefabs/Yerlesim/<Ad>.prefab uretir (YERLESTIRME.md "Unity'de sira" 1).
    // Kucuk dekora uzakta gizleme (DekorGizleme) kurulur ve golge dusurmez; ev, agac, yapi vb. oldugu gibi kalir.
    // Static batching Mesh LOD'u bozdugu icin hicbir nesnede static bayragi birakilmaz.
    public static class YerlesimPrefabKurucu
    {
        // Dosya yollari
        const string katalogGoreli = "Kaynak/Dunya/ModelKatalog.json";
        const string planGoreli = "Kaynak/Dunya/Yerlestirme.json";
        const string prefabKlasoru = "Assets/_Game/Prefabs/Yerlesim";
        static readonly string[] modelKlasorleri =
        {
            "Assets/_Game/Models/Binalar",
            "Assets/_Game/Models/Dogal",
            "Assets/_Game/Models/Dekor",
        };

        // Kurallar
        const string atlananOn = "Bulut";
        const float kucukDekorEnUzun = 4.6f;
        static readonly string[] buyukTurler = { "Yapilar", "Agaclar", "Evler", "Tekneler", "Isaret", "M9" };
        static readonly HashSet<string> istisnalar = new HashSet<string>
        {
            "BahceKulubesi01", "Cardak01",
            "KartpostalFeatherby01", "KartpostalRookstone01", "KartpostalSunnyLagoon01",
            "KartpostalTwistyCanyon01", "KartpostalVillamar01", "KartpostalWindmillKnoll01",
        };

        // Uzakta sadelesme gecikmesi (Mesh LOD): eksi deger modeli daha uzun sure ayrintili tutar.
        // Hafif modellerde (ev, agac) kazanc yok, erken sadelesince panjur ve pencere kayboluyor;
        // bugday ve lavanta erken sadelesince koyu kirintiya donuyor.
        const int hafifModelUcgeni = 1500;
        const float hafifModelGecikmesi = -3f;
        const float inceBitkiGecikmesi = -2f;

        // JSON onbellegi (dosya degisince yeniden okunur)
        static JObject katalog;
        static DateTime katalogZamani;
        static JObject plan;
        static DateTime planZamani;
        static Dictionary<string, HashSet<string>> modelTurleri;

        // Menu
        [MenuItem("Storky/Dunya/Prefablari kur")]
        public static void Kur()
        {
            Debug.Log(KurHepsi());
        }

        // Prefab uretimi
        public static string KurHepsi()
        {
            JObject kat = KatalogAl();
            if (kat == null) return "ModelKatalog.json okunamadi: " + Path.Combine(DepoKoku(), katalogGoreli);

            Dictionary<string, string> fbxler = FbxYollari();
            KlasorHazirla(prefabKlasoru);

            int uretilen = 0, kucuk = 0, tamamlanan = 0;
            var eksik = new List<string>();
            var hatalar = new List<string>();
            Scene onizleme = default;
            bool onizlemeAcik = false;
            var sure = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                onizleme = EditorSceneManager.NewPreviewScene();
                onizlemeAcik = true;
                AssetDatabase.StartAssetEditing();

                int sira = 0;
                int toplam = kat.Count;
                foreach (var oge in kat)
                {
                    string ad = oge.Key;
                    sira++;
                    if (sira % 25 == 0)
                        EditorUtility.DisplayProgressBar("Prefablar kuruluyor", ad, sira / (float)toplam);

                    if (ad.StartsWith(atlananOn, StringComparison.Ordinal)) continue;
                    if (!fbxler.TryGetValue(ad, out string fbxYolu)) { eksik.Add(ad); continue; }

                    GameObject fbx = AssetDatabase.LoadAssetAtPath<GameObject>(fbxYolu);
                    if (fbx == null) { eksik.Add(ad); continue; }

                    GameObject ornek = null;
                    try
                    {
                        ornek = (GameObject)PrefabUtility.InstantiatePrefab(fbx, onizleme);
                        StaticBayraklariSifirla(ornek);

                        float gecikme = SadelesmeGecikmesi(ad, kat);
                        foreach (MeshRenderer r in ornek.GetComponentsInChildren<MeshRenderer>(true))
                            r.meshLodSelectionBias = gecikme;

                        if (KucukDekorMu(ad))
                        {
                            DekorGizleme.Kur(ornek);
                            foreach (MeshRenderer r in ornek.GetComponentsInChildren<MeshRenderer>(true))
                                r.shadowCastingMode = ShadowCastingMode.Off;
                            kucuk++;
                        }

                        if (CarpismayiTamamla(ornek, ad)) tamamlanan++;

                        PrefabUtility.SaveAsPrefabAsset(ornek, prefabKlasoru + "/" + ad + ".prefab");
                        uretilen++;
                    }
                    catch (Exception e)
                    {
                        hatalar.Add(ad + ": " + e.Message);
                    }
                    finally
                    {
                        if (ornek != null) UnityEngine.Object.DestroyImmediate(ornek);
                    }
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
                EditorUtility.ClearProgressBar();
                if (onizlemeAcik) EditorSceneManager.ClosePreviewScene(onizleme);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            var ozet = new StringBuilder();
            ozet.Append("Prefab: ").Append(uretilen).Append(" uretildi (").Append(kucuk).Append(" kucuk dekor), ");
            ozet.Append(tamamlanan).Append(" modelde gorunus carpismaya eklendi, ");
            ozet.Append(eksik.Count).Append(" FBX bulunamadi, ").Append(hatalar.Count).Append(" hata, ");
            ozet.Append(sure.Elapsed.TotalSeconds.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)).Append(" sn.");
            if (eksik.Count > 0) ozet.Append("\nFBX yok: ").Append(string.Join(", ", eksik));
            if (hatalar.Count > 0) ozet.Append("\nHatalar: ").Append(string.Join(" | ", hatalar));
            return ozet.ToString();
        }

        // Carpisma tamamlama (Safa, Oturum 29): bina carpisma mesh'i bacayi icermiyordu, leylek bacaya konamiyordu;
        // kus banyosunun hic carpismasi yoktu. Binada gorunus carpismadan yuksekse ve adi gecen modellerde
        // gorunus mesh'i de carpisma olur (KARARLAR "Konma": su disindaki her sabit yuzey).
        static readonly string[] gorunusCarpismaliModeller = { "KusBanyosu01", "KusBanyosu02" };
        // Tekneler (Safa, Oturum 29): balıkçı teknelerinde çarpışma yoktu, avcı teknesininki su seviyesinde düzdü; leylek suya düşüyordu
        static readonly System.Text.RegularExpressions.Regex tekneAdi = new System.Text.RegularExpressions.Regex("Tekne|Sandal|Yelkenli|Mavna|Samandira");
        const float catiFarki = 0.3f;

        static bool CarpismayiTamamla(GameObject ornek, string ad)
        {
            bool zorunlu = Array.IndexOf(gorunusCarpismaliModeller, ad) >= 0 || tekneAdi.IsMatch(ad);
            if (!zorunlu)
            {
                TurHaritasiniHazirla();
                if (modelTurleri == null || !modelTurleri.TryGetValue(ad, out HashSet<string> turler)) return false;
                if (!turler.Contains("Evler") && !turler.Contains("Yapilar")) return false;

                Collider[] carpismalar = ornek.GetComponentsInChildren<Collider>(true);
                if (carpismalar.Length == 0) return false;
                float carpismaUst = float.MinValue, gorunusUst = float.MinValue;
                foreach (Collider c in carpismalar)
                {
                    if (c is MeshCollider mc && mc.sharedMesh != null)
                        carpismaUst = Mathf.Max(carpismaUst, mc.transform.TransformPoint(mc.sharedMesh.bounds.max).y);
                    else carpismaUst = Mathf.Max(carpismaUst, c.bounds.max.y);
                }
                foreach (MeshRenderer r in ornek.GetComponentsInChildren<MeshRenderer>(true)) gorunusUst = Mathf.Max(gorunusUst, r.bounds.max.y);
                if (gorunusUst - carpismaUst < catiFarki) return false;
            }

            bool eklendi = false;
            foreach (MeshFilter f in ornek.GetComponentsInChildren<MeshFilter>(true))
            {
                if (f.sharedMesh == null || f.GetComponent<MeshRenderer>() == null || f.GetComponent<MeshCollider>() != null) continue;
                MeshCollider yeni = f.gameObject.AddComponent<MeshCollider>();
                yeni.sharedMesh = f.sharedMesh;
                eklendi = true;
            }
            return eklendi;
        }

        // Kucuk dekor sinifi: boyut <= 4.6 m, plandaki turleri buyuk degil, istisna degil
        public static bool KucukDekorMu(string ad)
        {
            if (istisnalar.Contains(ad)) return false;

            JObject kat = KatalogAl();
            if (kat == null || !(kat[ad] is JObject girdi)) return false;

            TurHaritasiniHazirla();
            if (modelTurleri != null && modelTurleri.TryGetValue(ad, out HashSet<string> turler))
            {
                foreach (string yasakli in buyukTurler)
                    if (turler.Contains(yasakli)) return false;
            }

            if (!(girdi["kutu"] is JArray kutu) || kutu.Count < 4) return false;
            float genislik = Mathf.Abs((float)kutu[2] - (float)kutu[0]);
            float derinlik = Mathf.Abs((float)kutu[3] - (float)kutu[1]);
            float yukseklik = 0f;
            if (girdi["y"] is JArray yy && yy.Count >= 2) yukseklik = Mathf.Abs((float)yy[1] - (float)yy[0]);

            return Mathf.Max(genislik, Mathf.Max(derinlik, yukseklik)) <= kucukDekorEnUzun;
        }

        // Ortak JSON yardimcilari (DunyaDizici de kullanir)
        public static string DepoKoku()
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", ".."));
        }

        public static JObject KatalogAl()
        {
            return Oku(katalogGoreli, ref katalog, ref katalogZamani);
        }

        public static JObject PlanAl()
        {
            JObject onceki = plan;
            JObject yeni = Oku(planGoreli, ref plan, ref planZamani);
            if (!ReferenceEquals(onceki, yeni)) modelTurleri = null;
            return yeni;
        }

        static JObject Oku(string goreli, ref JObject onbellek, ref DateTime zaman)
        {
            string yol = Path.Combine(DepoKoku(), goreli);
            if (!File.Exists(yol)) return null;

            DateTime yazim = File.GetLastWriteTimeUtc(yol);
            if (onbellek != null && yazim == zaman) return onbellek;

            using (var okuyucu = new StreamReader(yol, Encoding.UTF8))
            using (var json = new JsonTextReader(okuyucu) { DateParseHandling = DateParseHandling.None, FloatParseHandling = FloatParseHandling.Double })
            {
                onbellek = JObject.Load(json);
            }
            zaman = yazim;
            return onbellek;
        }

        // Yardimcilar
        static float SadelesmeGecikmesi(string ad, JObject kat)
        {
            if (ad.StartsWith("Bugday") || ad.StartsWith("Lavanta")) return inceBitkiGecikmesi;
            int ucgen = (int?)kat[ad]?["ucgen"] ?? int.MaxValue;
            return ucgen <= hafifModelUcgeni ? hafifModelGecikmesi : 0f;
        }

        static void TurHaritasiniHazirla()
        {
            JObject p = PlanAl();
            if (modelTurleri != null) return;

            modelTurleri = new Dictionary<string, HashSet<string>>();
            if (p == null || !(p["adalar"] is JObject adalar)) return;

            foreach (var ada in adalar)
            {
                if (!(ada.Value is JObject gruplar)) continue;
                foreach (var grup in gruplar)
                {
                    int bolme = grup.Key.LastIndexOf('/');
                    string tur = bolme >= 0 ? grup.Key.Substring(bolme + 1) : grup.Key;
                    if (!(grup.Value is JArray satirlar)) continue;

                    foreach (JToken satir in satirlar)
                    {
                        if (!(satir is JArray s) || s.Count == 0) continue;
                        string model = (string)s[0];
                        if (!modelTurleri.TryGetValue(model, out HashSet<string> kume))
                        {
                            kume = new HashSet<string>();
                            modelTurleri[model] = kume;
                        }
                        kume.Add(tur);
                    }
                }
            }
        }

        static Dictionary<string, string> FbxYollari()
        {
            var sonuc = new Dictionary<string, string>();
            foreach (string guid in AssetDatabase.FindAssets("t:Model", modelKlasorleri))
            {
                string yol = AssetDatabase.GUIDToAssetPath(guid);
                if (!yol.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase)) continue;
                sonuc[Path.GetFileNameWithoutExtension(yol)] = yol;
            }
            return sonuc;
        }

        static void StaticBayraklariSifirla(GameObject kok)
        {
            foreach (Transform t in kok.GetComponentsInChildren<Transform>(true))
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0);
        }

        static void KlasorHazirla(string yol)
        {
            if (AssetDatabase.IsValidFolder(yol)) return;
            string ust = Path.GetDirectoryName(yol).Replace('\\', '/');
            KlasorHazirla(ust);
            AssetDatabase.CreateFolder(ust, Path.GetFileName(yol));
        }
    }
}
