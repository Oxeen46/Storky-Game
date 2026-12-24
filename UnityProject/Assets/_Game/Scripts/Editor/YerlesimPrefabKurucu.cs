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
        public const string prefabKlasoru = "Assets/_Game/Prefabs/Yerlesim";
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
        // Sade hali gozle secilen modeller: esik mesafesinde gidip gelmesin diye hep ayrintili kalir (Oturum 37)
        static readonly HashSet<string> hepAyrintili = new HashSet<string> { "KaleKapisi01", "DenizFeneri01", "FabrikaAnaBina01" };

        // Ruzgarda dalgalanan bez: modelde "Kumas" adli ayri parca
        const string bezParcasi = "Kumas";
        const string bezMateryali = "Assets/_Game/Materials/DunyaBez.mat";

        // Ruzgarda cok hafif sallanan bitkiler: Models/Dogal'daki agac, cali, cicek ve kamis (Oturum 44).
        // Direge ya da tele bagli siralar (Asma) ve tarla kutleleri sallanmaz.
        static readonly System.Text.RegularExpressions.Regex bitkiler = new System.Text.RegularExpressions.Regex(
            "^(BahceCali|BuyukAgac|Cali|Cam|CicekObek(Beyaz|Kirmizi|Mor|Sari)|Cinar|Elma|FistikCami|Hus|Incir|KabakSirasi|Kamis|Kiraz|KucukAgac|KuruAgac|KuruCali|" +
            "LahanaSirasi|Lavanta|Limon|LonePalm|Nar|Palmiye|Portakal|Selvi|Sogut|YasliZeytin|Zeytin)\\d\\d$");

        // Akan cesme suyu: modelde "_Su" ile biten parca (KARARLAR "Meydan cesmesi"; Safa, Oturum 39)
        const string suParcasiSonu = "_Su";
        const string suMateryali = "Assets/_Game/Materials/CesmeSu.mat";
        // Suyun havuza dustugu halkalar: yaricap, y, damla boyu, saniyede damla (modele gore, m)
        static readonly Dictionary<string, Vector4[]> sicramalar = new Dictionary<string, Vector4[]>
        {
            { "MeydanCesmesi01", new[] { new Vector4(0.56f, 1.5f, 0.05f, 24f), new Vector4(1.38f, 0.44f, 0.055f, 30f) } },
            { "KusBanyosu01", new[] { new Vector4(0.27f, 0.77f, 0.026f, 16f) } },
            { "KusBanyosu02", new[] { new Vector4(0.27f, 0.77f, 0.026f, 16f) } },
        };
        // Kucuk kurnada su cizgileri daha sik (Oturum 44, hata notu 14)
        const string kucukSuMateryali = "Assets/_Game/Materials/CesmeSuKucuk.mat";
        const float kucukSuSikligi = 3.2f, kucukSuGorusu = 35f;

        // Baca dumani (Safa, Oturum 38): yalniz evden buyuk yapilarda. Baca agzi: x, y, z, yaricap (modele gore, m).
        // Model yeniden yapilip bacasi degisirse buradaki olcu de degisir.
        const string dumanMateryali = "Assets/_Game/Materials/Duman.mat";
        static readonly Dictionary<string, Vector4[]> dumanliBacalar = new Dictionary<string, Vector4[]>
        {
            { "FabrikaAnaBina01", new[] { new Vector4(37f, 27.4f, -14f, 1.2f), new Vector4(-37f, 27.4f, -14f, 1.2f) } },
            { "BoilerHouse01", new[] { new Vector4(10f, 25.5f, -9f, 1.5f), new Vector4(0f, 25.5f, -9f, 1.5f), new Vector4(-10f, 25.5f, -9f, 1.5f) } },
            { "HeadOffice01", new[] { new Vector4(11f, 13.5f, -4f, 0.65f), new Vector4(-11f, 13.5f, -4f, 0.65f) } },
            { "StaffLounge01", new[] { new Vector4(-7f, 6.82f, -3f, 0.33f) } },
            { "BelediyeBinasi02", new[] { new Vector4(9.5f, 14.2f, -5.5f, 0.38f), new Vector4(-9.5f, 14.2f, -5.5f, 0.38f) } },
        };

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
        public static string KurHepsi(Func<string, bool> secim = null)
        {
            JObject kat = KatalogAl();
            if (kat == null) return "ModelKatalog.json okunamadi: " + Path.Combine(DepoKoku(), katalogGoreli);

            Dictionary<string, string> fbxler = FbxYollari();
            KlasorHazirla(prefabKlasoru);
            Material bez = AssetDatabase.LoadAssetAtPath<Material>(bezMateryali);
            Material su = AssetDatabase.LoadAssetAtPath<Material>(suMateryali);
            Material kucukSu = KucukSu(su);
            Material bitkiMateryali = EsyaHareketKurucu.Bitki();
            // sade hali rengi bozan modellerde sadelesme erken durdurulur; toplu islemden once (yeniden ice aktarir)
            var secilenler = new List<string>();
            foreach (var oge in kat)
                if (!oge.Key.StartsWith(atlananOn, StringComparison.Ordinal) && (secim == null || secim(oge.Key)) && fbxler.TryGetValue(oge.Key, out string yol))
                    secilenler.Add(yol);
            string lodSonucu = LodRenkSiniri.Uygula(secilenler);
            KlasorHazirla(CarpismaUretici.klasor);   // toplu islemden once: icinde acilan klasor taninmaz
            KlasorHazirla(TarlaSade.klasor);

            int uretilen = 0, kucuk = 0, tamamlanan = 0;
            var eksik = new List<string>();
            var hatalar = new List<string>();
            var kayitlar = new List<CarpismaUretici.Kayit>();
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

                    if (ad.StartsWith(atlananOn, StringComparison.Ordinal) || secim != null && !secim(ad)) continue;
                    if (!fbxler.TryGetValue(ad, out string fbxYolu)) { if (oge.Value["kullanilmaz"] == null) eksik.Add(ad); continue; }   // cikarilan model

                    GameObject fbx = AssetDatabase.LoadAssetAtPath<GameObject>(fbxYolu);
                    if (fbx == null) { eksik.Add(ad); continue; }

                    GameObject ornek = null;
                    try
                    {
                        ornek = (GameObject)PrefabUtility.InstantiatePrefab(fbx, onizleme);
                        StaticBayraklariSifirla(ornek);

                        float gecikme = SadelesmeGecikmesi(ad, kat);
                        bool bitki = bitkiler.IsMatch(ad);
                        foreach (MeshRenderer r in ornek.GetComponentsInChildren<MeshRenderer>(true))
                        {
                            r.meshLodSelectionBias = gecikme;
                            if (bitki) r.sharedMaterial = bitkiMateryali;
                            if (r.name == bezParcasi && bez != null) r.sharedMaterial = bez;
                            if (sicramalar.ContainsKey(ad) && r.name.EndsWith(suParcasiSonu, StringComparison.Ordinal) && su != null) r.sharedMaterial = ad.StartsWith("KusBanyosu", StringComparison.Ordinal) ? kucukSu : su;
                            // tarla dolu bir kutledir; disli golgesi yalniz maliyet
                            if (ad.StartsWith("Tarla", StringComparison.Ordinal)) r.shadowCastingMode = ShadowCastingMode.Off;
                        }

                        EsyaHareketKurucu.Uygula(ornek, false);

                        if (KucukDekorMu(ad))
                        {
                            DekorGizleme.Kur(ornek, DekorGizleme.Mesafe(EnUzunKenar(ad)));
                            foreach (MeshRenderer r in ornek.GetComponentsInChildren<MeshRenderer>(true))
                                r.shadowCastingMode = ShadowCastingMode.Off;
                            kucuk++;
                        }

                        if (dumanliBacalar.TryGetValue(ad, out Vector4[] bacalar))
                        {
                            var duman = ornek.AddComponent<BacaDumani>();
                            duman.bacalar = bacalar;
                            duman.malzeme = AssetDatabase.LoadAssetAtPath<Material>(dumanMateryali);
                        }

                        if (sicramalar.TryGetValue(ad, out Vector4[] halkalar))
                        {
                            var sicrama = ornek.AddComponent<CesmeSicramasi>();
                            sicrama.halkalar = halkalar;
                            sicrama.malzeme = AssetDatabase.LoadAssetAtPath<Material>(dumanMateryali);
                            if (ad.StartsWith("KusBanyosu", StringComparison.Ordinal)) sicrama.gorusMesafesi = kucukSuGorusu;
                        }

                        // Carpisma (Oturum 36): sekli CarpismaUretici tarifiyle gorunusten hesaplanir
                        CarpismaUretici.Kayit carpisma = CarpismaUretici.Uygula(ornek, ad, Turler(ad));
                        kayitlar.Add(carpisma); if (carpisma.parca > 0) tamamlanan++;
                        EsyaHareketKurucu.CarpismayiBagla(ornek, ad);

                        if (ad.StartsWith(TarlaSade.onEk, StringComparison.Ordinal)) TarlaSade.Ekle(ornek, ad);
                        else SadeHal.Ekle(ornek, ad, KucukDekorMu(ad) ? DekorGizleme.Mesafe(EnUzunKenar(ad)) : 0f);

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
            CarpismaOlcum.SinifYaz(kayitlar);

            var ozet = new StringBuilder();
            ozet.Append(lodSonucu).Append(" Prefab: ").Append(uretilen).Append(" uretildi (").Append(kucuk).Append(" kucuk dekor), ");
            ozet.Append(tamamlanan).Append(" modelde carpisma var, ").Append(kayitlar.FindAll(k => !k.gecti).Count).Append(" sinirda kaldi, ");
            ozet.Append(eksik.Count).Append(" FBX bulunamadi, ").Append(hatalar.Count).Append(" hata, ");
            ozet.Append(sure.Elapsed.TotalSeconds.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)).Append(" sn.");
            if (eksik.Count > 0) ozet.Append("\nFBX yok: ").Append(string.Join(", ", eksik));
            if (hatalar.Count > 0) ozet.Append("\nHatalar: ").Append(string.Join(" | ", hatalar));
            return ozet.ToString();
        }

        // Kus banyosunun su materyali: cesme suyunun sik cizgili esi; yoksa olusturulur
        static Material KucukSu(Material su)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(kucukSuMateryali);
            if (m != null || su == null) return m;
            m = new Material(su);
            m.SetFloat("_SuSiklik", kucukSuSikligi);
            AssetDatabase.CreateAsset(m, kucukSuMateryali);
            return m;
        }

        // Modelin plandaki turleri (Evler, Agaclar...); planda yoksa null
        static HashSet<string> Turler(string ad)
        {
            TurHaritasiniHazirla();
            return modelTurleri != null && modelTurleri.TryGetValue(ad, out HashSet<string> t) ? t : null;
        }

        // Kucuk dekor sinifi: boyut <= 4.6 m, plandaki turleri buyuk degil, istisna degil
        public static bool KucukDekorMu(string ad)
        {
            // tarla parcalari uzaktan da gorunur, yoksa tarla bosalir
            if (istisnalar.Contains(ad) || ad.StartsWith("Tarla", StringComparison.Ordinal)) return false;

            JObject kat = KatalogAl();
            if (kat == null || !(kat[ad] is JObject)) return false;

            TurHaritasiniHazirla();
            if (modelTurleri != null && modelTurleri.TryGetValue(ad, out HashSet<string> turler))
            {
                foreach (string yasakli in buyukTurler)
                    if (turler.Contains(yasakli)) return false;
            }

            float uzun = EnUzunKenar(ad);
            return uzun > 0f && uzun <= kucukDekorEnUzun;
        }

        // Katalogdaki en uzun kenar (m); olcu yoksa 0
        static float EnUzunKenar(string ad)
        {
            if (!(KatalogAl()?[ad] is JObject girdi) || !(girdi["kutu"] is JArray kutu) || kutu.Count < 4) return 0f;
            float genislik = Mathf.Abs((float)kutu[2] - (float)kutu[0]);
            float derinlik = Mathf.Abs((float)kutu[3] - (float)kutu[1]);
            float yukseklik = 0f;
            if (girdi["y"] is JArray yy && yy.Count >= 2) yukseklik = Mathf.Abs((float)yy[1] - (float)yy[0]);

            return Mathf.Max(genislik, Mathf.Max(derinlik, yukseklik));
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
            if (hepAyrintili.Contains(ad)) return hafifModelGecikmesi;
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
