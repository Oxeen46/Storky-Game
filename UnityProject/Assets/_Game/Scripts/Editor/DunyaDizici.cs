using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Storky.Editor
{
    // Yerlestirme.json'daki bolgeleri (YERLESTIRME.md) ayri bolge sahnelerine dizer.
    // Her bolge Assets/_Game/Scenes/Bolgeler/<Ada>_<Bolge>.unity dosyasidir; Dunya.unity'ye dokunulmaz.
    // Zemin isini Dunya sahnesindeki "Arazi" nesnesinin collider'larindan alir.
    public class DunyaDizici : EditorWindow
    {
        // Yollar ve adlar
        internal const string dunyaYolu = "Assets/_Game/Scenes/Dunya.unity";
        internal const string bolgeKlasoru = "Assets/_Game/Scenes/Bolgeler";
        const string prefabKlasoru = "Assets/_Game/Prefabs/Yerlesim";
        const string araziAdi = "Arazi";
        const string suKatmaniAdi = "Water";
        const int suKatmaniYedek = 4;

        // Isin ve kural ayarlari
        const float isinBaslangicY = 500f;
        const float isinMesafesi = 1000f;
        const float egimEsigi = 0.01f;
        const float enKucukTaban = 0.05f;
        const int ilerlemeAraligi = 100;

        // Pencere durumu
        List<(string ada, string bolge, int adet)> liste = new List<(string ada, string bolge, int adet)>();
        Vector2 kaydirma;
        string sonMesaj = "";

        // Dizim sirasindaki gecici durum
        static Collider[] araziColliderlari;
        static Bounds[] araziSinirlari;
        static float enBuyukKaymaHatasi;

        // Pencere
        // Bolge sahneleri editorde kapaliysa Scene gorunumunde adalar bos gorunur; Play'de BolgeYukleyici acar
        [MenuItem("Storky/Dunya/Butun bolgeleri ac")]
        static void HepsiniAc()
        {
            if (Application.isPlaying) return;
            foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
                if (s.path.Contains("Scenes/Bolgeler/") && !SceneManager.GetSceneByPath(s.path).isLoaded)
                    EditorSceneManager.OpenScene(s.path, OpenSceneMode.Additive);
            BolgeHiyerarsi.Kur();
        }

        [MenuItem("Storky/Dunya/Bolge dizici")]
        static void Ac()
        {
            GetWindow<DunyaDizici>("Bolge dizici").Yenile();
        }

        void OnEnable()
        {
            Yenile();
        }

        void Yenile()
        {
            liste = Bolgeler();
        }

        void OnGUI()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Yenile", GUILayout.Width(80))) Yenile();
                if (GUILayout.Button("Prefablari kur", GUILayout.Width(110))) sonMesaj = YerlesimPrefabKurucu.KurHepsi();
            }

            if (liste.Count == 0) EditorGUILayout.HelpBox("Yerlestirme.json okunamadi ya da bos.", MessageType.Warning);

            kaydirma = EditorGUILayout.BeginScrollView(kaydirma);
            string oncekiAda = null;
            foreach (var oge in liste)
            {
                if (oge.ada != oncekiAda)
                {
                    EditorGUILayout.Space(6);
                    EditorGUILayout.LabelField(oge.ada, EditorStyles.boldLabel);
                    oncekiAda = oge.ada;
                }

                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField(oge.bolge, GUILayout.MinWidth(140));
                    EditorGUILayout.LabelField(oge.adet + " parca", GUILayout.Width(80));
                    if (GUILayout.Button("Diz", GUILayout.Width(60))) Sonuc(Diz(oge.ada, oge.bolge));
                    if (GUILayout.Button("Sil", GUILayout.Width(60)))
                    {
                        if (EditorUtility.DisplayDialog("Bolgeyi sil", oge.ada + " - " + oge.bolge + " sahnesi silinsin mi?", "Sil", "Vazgec"))
                            Sonuc(Sil(oge.ada, oge.bolge));
                    }
                }
            }
            EditorGUILayout.EndScrollView();

            if (!string.IsNullOrEmpty(sonMesaj)) EditorGUILayout.HelpBox(sonMesaj, MessageType.None);
        }

        void Sonuc(string mesaj)
        {
            sonMesaj = mesaj;
            Debug.Log(mesaj);
            Repaint();
        }

        // Bolge listesi
        public static List<(string ada, string bolge, int adet)> Bolgeler()
        {
            var sonuc = new List<(string ada, string bolge, int adet)>();
            JObject plan = YerlesimPrefabKurucu.PlanAl();
            if (plan == null || !(plan["adalar"] is JObject adalar)) return sonuc;

            foreach (var ada in adalar)
            {
                if (!(ada.Value is JObject gruplar)) continue;
                var sirasi = new List<string>();
                var adetler = new Dictionary<string, int>();
                foreach (var grup in gruplar)
                {
                    string bolge = BolgeAdi(grup.Key);
                    if (!adetler.ContainsKey(bolge)) { adetler[bolge] = 0; sirasi.Add(bolge); }
                    if (grup.Value is JArray satirlar) adetler[bolge] += satirlar.Count;
                }
                foreach (string bolge in sirasi) sonuc.Add((ada.Key, bolge, adetler[bolge]));
            }
            return sonuc;
        }

        // Dizim
        public static string Diz(string ada, string bolge)
        {
            if (Application.isPlaying) return "Play modunda dizilemez.";

            Scene dunya = SceneManager.GetSceneByPath(dunyaYolu);
            if (!dunya.IsValid() || !dunya.isLoaded) return "Once " + dunyaYolu + " sahnesini ac.";

            GameObject arazi = null;
            foreach (GameObject kok in dunya.GetRootGameObjects())
                if (kok.name == araziAdi) { arazi = kok; break; }
            if (arazi == null) return "Dunya sahnesinde '" + araziAdi + "' nesnesi yok.";

            JObject plan = YerlesimPrefabKurucu.PlanAl();
            JObject katalog = YerlesimPrefabKurucu.KatalogAl();
            if (plan == null || katalog == null) return "Yerlestirme.json veya ModelKatalog.json okunamadi.";
            if (!(plan["adalar"] is JObject adalar) || !(adalar[ada] is JObject gruplar)) return "Planda ada yok: " + ada;

            var secilen = new List<KeyValuePair<string, JArray>>();
            foreach (var grup in gruplar)
                if (BolgeAdi(grup.Key) == bolge && grup.Value is JArray satirlar)
                    secilen.Add(new KeyValuePair<string, JArray>(TurAdi(grup.Key), satirlar));
            if (secilen.Count == 0) return "Planda bolge yok: " + ada + "/" + bolge;

            int toplamSatir = 0;
            foreach (var g in secilen) toplamSatir += g.Value.Count;

            var sure = System.Diagnostics.Stopwatch.StartNew();
            var ozet = new DizimOzeti();
            string yol = BolgeYolu(ada, bolge);
            var prefabOnbellegi = new Dictionary<string, GameObject>();
            Scene sahne = default;

            try
            {
                Physics.SyncTransforms();
                ZeminHazirla(arazi);

                sahne = SahneyiHazirla(yol);
                var kokNesne = new GameObject(ada + " - " + bolge);
                SceneManager.MoveGameObjectToScene(kokNesne, sahne);

                int islenen = 0;
                foreach (var grup in secilen)
                {
                    var turNesnesi = new GameObject(grup.Key);
                    turNesnesi.transform.SetParent(kokNesne.transform, false);

                    foreach (JToken jt in grup.Value)
                    {
                        islenen++;
                        if (islenen % ilerlemeAraligi == 0)
                            EditorUtility.DisplayProgressBar("Bolge diziliyor", ada + " - " + bolge, islenen / (float)toplamSatir);

                        if (jt is JArray satir && satir.Count >= 7)
                            SatirYerlestir(satir, turNesnesi.transform, katalog, prefabOnbellegi, ozet);
                    }
                }

                // duvar esyasi duvara, gruplu esya birbirine yaslanir (gercek carpismayla)
                DunyaYaslama.Uygula(sahne);

                EditorSceneManager.SaveScene(sahne, yol);
                BuildListesiniGuncelle(yol, null);
                BolgeHiyerarsi.Kur();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                return "Dizim hatasi: " + e.Message;
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                araziColliderlari = null;
                araziSinirlari = null;
                if (dunya.IsValid()) SceneManager.SetActiveScene(dunya);
            }

            return ozet.Yaz(ada, bolge, sure.Elapsed.TotalSeconds);
        }

        // Yalniz secilen modelleri yeniler: eskileri siler, plandaki satirlari yeniden koyar.
        // Bolgenin geri kalanina dokunmaz; elle yapilan yerlesim korunur (Oturum 37, tarlalar)
        public static string ModelleriYenile(string ada, string bolge, Func<string, bool> silinecek, Func<string, bool> konacak)
        {
            if (Application.isPlaying) return "Play modunda dizilemez.";
            Scene dunya = SceneManager.GetSceneByPath(dunyaYolu);
            Scene sahne = SceneManager.GetSceneByPath(BolgeYolu(ada, bolge));
            if (!dunya.isLoaded || !sahne.isLoaded) return ada + "/" + bolge + ": sahne acik degil";

            JObject katalog = YerlesimPrefabKurucu.KatalogAl();
            if (!(YerlesimPrefabKurucu.PlanAl()?["adalar"]?[ada] is JObject gruplar) || katalog == null) return "Plan okunamadi.";

            GameObject arazi = Array.Find(dunya.GetRootGameObjects(), k => k.name == araziAdi);
            if (arazi == null) return "Arazi yok.";

            var ozet = new DizimOzeti();
            var prefabOnbellegi = new Dictionary<string, GameObject>();
            int silinen = 0;
            try
            {
                Physics.SyncTransforms();
                ZeminHazirla(arazi);
                Transform kok = sahne.GetRootGameObjects()[0].transform;
                foreach (Transform tur in kok)
                    for (int i = tur.childCount - 1; i >= 0; i--)
                    {
                        Transform c = tur.GetChild(i);
                        Transform m = c.name == "Egim" && c.childCount == 1 ? c.GetChild(0) : c;
                        if (!silinecek(m.name)) continue;
                        UnityEngine.Object.DestroyImmediate(c.gameObject);
                        silinen++;
                    }

                foreach (var grup in gruplar)
                {
                    if (BolgeAdi(grup.Key) != bolge || !(grup.Value is JArray satirlar)) continue;
                    Transform tur = null;
                    foreach (JToken jt in satirlar)
                    {
                        if (!(jt is JArray satir) || satir.Count < 7 || !konacak((string)satir[0])) continue;
                        if (tur == null) tur = kok.Find(TurAdi(grup.Key));
                        if (tur == null) { tur = new GameObject(TurAdi(grup.Key)).transform; tur.SetParent(kok, false); }
                        SatirYerlestir(satir, tur, katalog, prefabOnbellegi, ozet);
                    }
                }
                if (silinen + ozet.toplam > 0) EditorSceneManager.SaveScene(sahne);
            }
            finally
            {
                araziColliderlari = null;
                araziSinirlari = null;
            }
            return ada + "/" + bolge + ": " + silinen + " silindi, " + ozet.toplam + " kondu";
        }

        // Silme
        public static string Sil(string ada, string bolge)
        {
            if (Application.isPlaying) return "Play modunda silinemez.";

            string yol = BolgeYolu(ada, bolge);
            Scene dunya = SceneManager.GetSceneByPath(dunyaYolu);

            Scene sahne = SceneManager.GetSceneByPath(yol);
            if (sahne.IsValid())
            {
                if (dunya.IsValid() && dunya.isLoaded) SceneManager.SetActiveScene(dunya);
                EditorSceneManager.CloseScene(sahne, true);
            }

            bool silindi = AssetDatabase.LoadAssetAtPath<SceneAsset>(yol) != null && AssetDatabase.DeleteAsset(yol);
            BuildListesiniGuncelle(null, yol);
            BolgeHiyerarsi.Kur();
            return silindi ? "Silindi: " + yol : "Sahne dosyasi yoktu: " + yol;
        }

        // Kayma dogrulamasi
        // [[1,0],[k,1]] kayma matrisi ile ayristirmadan kurulan matris arasindaki en buyuk fark
        public static float KaymaHatasi(float k)
        {
            KaymaAyristir(k, out float aciU, out float aciV, out float s1, out float s2);

            Matrix4x4 kurulan = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0f, 0f, aciU), new Vector3(s1, s2, 1f))
                              * Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0f, 0f, aciV), Vector3.one);
            Matrix4x4 hedef = Matrix4x4.identity;
            hedef[1, 0] = k;

            float fark = 0f;
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++)
                    fark = Mathf.Max(fark, Mathf.Abs(kurulan[i, j] - hedef[i, j]));
            return fark;
        }

        // 2x2 SVD: M = R(aciU) * diag(s1, s2) * R(aciV); M = [[1,0],[k,1]]
        static void KaymaAyristir(float k, out float aciU, out float aciV, out float s1, out float s2)
        {
            float e = 1f, f = 0f, g = k * 0.5f, h = k * 0.5f;
            float q = Mathf.Sqrt(e * e + h * h);
            float r = Mathf.Sqrt(f * f + g * g);
            s1 = q + r;
            s2 = q - r;
            float a1 = Mathf.Atan2(g, f);
            float a2 = Mathf.Atan2(h, e);
            aciV = (a2 - a1) * 0.5f * Mathf.Rad2Deg;
            aciU = (a2 + a1) * 0.5f * Mathf.Rad2Deg;
        }

        // Satir yerlestirme
        static void SatirYerlestir(JArray s, Transform tur, JObject katalog, Dictionary<string, GameObject> prefabOnbellegi, DizimOzeti ozet)
        {
            string model = (string)s[0];
            GameObject prefab = PrefabAl(model, prefabOnbellegi);
            if (prefab == null) { ozet.Atla(model); return; }

            float x = (float)s[1];
            float y = (float)s[2];
            float z = (float)s[3];
            float yaw = (float)s[4];
            float olcek = (float)s[5];
            string kural = (string)s[6];
            JObject ek = s.Count > 7 ? s[7] as JObject : null;

            float en = 1f;
            if (ek != null && ek.TryGetValue("en", out JToken enJt) && enJt.Type != JTokenType.Null) en = (float)enJt;

            Vector3 olcekV = new Vector3(olcek * en, olcek, olcek);
            Quaternion yawQ = Quaternion.Euler(0f, yaw, 0f);
            Quaternion donus = yawQ;
            GameObject ust; // sahnede en ustteki nesne (sarmalayici varsa o)
            GameObject ornek;

            switch (kural)
            {
                case "zemin":
                case "bina":
                    if (ZeminBul(x, z, out float zy)) y = zy; else ozet.zeminYok++;
                    // yamacta dik duran kaya ve agac: alcak yani havada kalmasin diye bu kadar gomulur
                    if (ek != null && ek.TryGetValue("gom", out JToken gomJt) && gomJt.Type != JTokenType.Null) y -= (float)gomJt;
                    else if (kural == "zemin" && agirEsya.IsMatch(model)) y -= KoseBoslugu(katalog, model, x, y, z, yawQ, olcekV);
                    break;

                case "ustunde":
                    if (ZeminBul(x, z, out float uy))
                    {
                        float yukari = 0f;
                        if (ek != null && ek.TryGetValue("ust", out JToken ustJt) && ustJt.Type != JTokenType.Null) yukari = (float)ustJt;
                        y = uy + yukari;
                    }
                    else ozet.zeminYok++;
                    break;

                case "yatik":
                    donus = YatikDonus(katalog, model, x, z, yaw, olcekV, ref y, ozet);
                    break;

                case "egik":
                    if (EgikKur(katalog, model, x, y, z, yaw, olcekV, prefab, tur, ozet, out ornek, out ust))
                    {
                        Adlandir(ornek, ust, model, ek);
                        ozet.toplam++;
                        return;
                    }
                    // kayma kurulamadiysa dik ve zemine oturmus hâli
                    if (ZeminBul(x, z, out float ey)) y = ey; else ozet.zeminYok++;
                    break;

                case "sabit":
                case "duvar":
                case "sazlik":
                case "su":
                case "deniz":
                case "havada":
                    break;

                default:
                    ozet.BilinmeyenKural(kural);
                    break;
            }

            ornek = (GameObject)PrefabUtility.InstantiatePrefab(prefab, tur);
            ornek.transform.localPosition = new Vector3(x, y, z);
            ornek.transform.localRotation = donus;
            ornek.transform.localScale = olcekV;
            Adlandir(ornek, ornek, model, ek);
            ozet.toplam++;
        }

        // Tabani genis esya egimde alcak kosesine kadar gomulur, bir ucu havada durmaz (hata notu 32, Oturum 44)
        static readonly System.Text.RegularExpressions.Regex agirEsya = new System.Text.RegularExpressions.Regex(
            "^(BahceKulubesi|Cardak|Pergola|PazarCardagi|TasKuyu|TasFirin|MeydanCesmesi|KusAniti|BalikciHeykeli|\\w+Tezgahi|Bank0|KusBank|TasBank|KafeMasasi|Kaydirak|Salincak|DondurmaArabasi|BuyukSaksi|CopKutusu|Sezlong|KusBanyosu|Sandalye)");
        const float enCokGomme = 0.3f;

        static float KoseBoslugu(JObject katalog, string model, float x, float y, float z, Quaternion yawQ, Vector3 olcek)
        {
            JArray kutu = (katalog[model]?["taban"] ?? katalog[model]?["kutu"]) as JArray;
            if (kutu == null || kutu.Count < 4) return 0f;
            float bosluk = 0f;
            for (int i = 0; i < 4; i++)
            {
                Vector3 kose = yawQ * Vector3.Scale(new Vector3((float)kutu[i % 2 * 2] * 0.92f, 0f, (float)kutu[i / 2 * 2 + 1] * 0.92f), olcek);
                if (ZeminBul(x + kose.x, z + kose.z, out float ky)) bosluk = Mathf.Max(bosluk, y - ky);
            }
            return bosluk < 0.03f ? 0f : Mathf.Min(bosluk, enCokGomme);
        }

        // Ev numaralari kaldirildi (Safa, Oturum 33): numara, ileride yapilacak ev tabelasiyla eklenecek.

        // Egik: kendi X ekseni boyunca iki uctan zemine isin, kayma ile yamaci izler
        static bool EgikKur(JObject katalog, string model, float x, float y, float z, float yaw, Vector3 olcekV,
            GameObject prefab, Transform tur, DizimOzeti ozet, out GameObject ornek, out GameObject ust)
        {
            ornek = null;
            ust = null;

            if (!KutuAl(katalog, model, "kutu", out float xmin, out _, out float xmax, out _)) return false;

            float xa = xmin * olcekV.x;
            float xb = xmax * olcekV.x;
            if (xb - xa < 0.01f) return false;

            Vector3 yon = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
            Vector3 a = new Vector3(x, 0f, z) + yon * xa;
            Vector3 b = new Vector3(x, 0f, z) + yon * xb;
            if (!ZeminBul(a.x, a.z, out float ya) || !ZeminBul(b.x, b.z, out float yb)) return false;

            float k = (yb - ya) / (xb - xa);
            float pivotY = ya - k * xa;

            if (Mathf.Abs(k) < egimEsigi)
            {
                ornek = (GameObject)PrefabUtility.InstantiatePrefab(prefab, tur);
                ornek.transform.localPosition = new Vector3(x, pivotY, z);
                ornek.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
                ornek.transform.localScale = olcekV;
                ust = ornek;
                return true;
            }

            KaymaAyristir(k, out float aciU, out float aciV, out float s1, out float s2);
            enBuyukKaymaHatasi = Mathf.Max(enBuyukKaymaHatasi, KaymaHatasi(k));

            var sarmalayici = new GameObject("Egim");
            sarmalayici.transform.SetParent(tur, false);
            sarmalayici.transform.localPosition = new Vector3(x, pivotY, z);
            sarmalayici.transform.localRotation = Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(0f, 0f, aciU);
            sarmalayici.transform.localScale = new Vector3(s1, s2, 1f);

            ornek = (GameObject)PrefabUtility.InstantiatePrefab(prefab, sarmalayici.transform);
            ornek.transform.localPosition = Vector3.zero;
            ornek.transform.localRotation = Quaternion.Euler(0f, 0f, aciV);
            ornek.transform.localScale = olcekV;
            ust = sarmalayici;
            ozet.egimliParca++;
            return true;
        }

        // Yatik: merkez ve dort tabandan isin, normal bu noktalardan; y merkez isinindan
        static Quaternion YatikDonus(JObject katalog, string model, float x, float z, float yaw, Vector3 olcekV, ref float y, DizimOzeti ozet)
        {
            Quaternion yawQ = Quaternion.Euler(0f, yaw, 0f);
            if (!ZeminBul(x, z, out float merkezY)) { ozet.zeminYok++; return yawQ; }
            y = merkezY;

            if (!KutuAl(katalog, model, "taban", out float xmin, out float zmin, out float xmax, out float zmax)
                && !KutuAl(katalog, model, "kutu", out xmin, out zmin, out xmax, out zmax))
                return yawQ;

            float hx = Mathf.Max((xmax - xmin) * 0.5f * olcekV.x, enKucukTaban);
            float hz = Mathf.Max((zmax - zmin) * 0.5f * olcekV.z, enKucukTaban);
            Vector3 sag = yawQ * Vector3.right;
            Vector3 ileri = yawQ * Vector3.forward;
            Vector3 m = new Vector3(x, 0f, z);

            Vector3 xArti = Nokta(m + sag * hx, merkezY);
            Vector3 xEksi = Nokta(m - sag * hx, merkezY);
            Vector3 zArti = Nokta(m + ileri * hz, merkezY);
            Vector3 zEksi = Nokta(m - ileri * hz, merkezY);

            Vector3 normal = Vector3.Cross(zArti - zEksi, xArti - xEksi);
            if (normal.sqrMagnitude < 1e-6f) return yawQ;
            return Quaternion.FromToRotation(Vector3.up, normal.normalized) * yawQ;
        }

        // Isin bulamazsa merkez yuksekligini kullanir (o kose duz sayilir)
        static Vector3 Nokta(Vector3 p, float yedekY)
        {
            return new Vector3(p.x, ZeminBul(p.x, p.z, out float gy) ? gy : yedekY, p.z);
        }

        // Adlandirma: model, ek.ad, ek.teslimat, ek.yalniz
        static void Adlandir(GameObject ornek, GameObject ust, string model, JObject ek)
        {
            string ad = model;
            if (ek != null)
            {
                if (ek.TryGetValue("ad", out JToken adJt) && adJt.Type == JTokenType.String && !string.IsNullOrEmpty((string)adJt))
                    ad = model + " (" + (string)adJt + ")";
                if (ek.TryGetValue("no", out JToken noJt) && noJt.Type == JTokenType.String)
                    ad += " " + (string)noJt;
                if (ek.TryGetValue("teslimat", out JToken tesJt) && tesJt.Type != JTokenType.Null && tesJt.Type != JTokenType.Boolean)
                    ad += " #" + Convert.ToString(((JValue)tesJt).Value, CultureInfo.InvariantCulture);
                if (ek.TryGetValue("yalniz", out JToken yalnizJt) && yalnizJt.Type != JTokenType.Null
                    && !(yalnizJt.Type == JTokenType.Boolean && !(bool)yalnizJt))
                {
                    ad += " [yalniz]";
                    ust.SetActive(false);
                }
            }
            ornek.name = ad;

            // giriş kemerinin tabelasında alanın adı yazar (KARARLAR "Parklar")
            if (model == "GirisKemeri01" && ek != null && ek["ad"] != null)
            {
                var t = ornek.AddComponent<TabelaYazisi>();
                t.yazi = (string)ek["ad"];
                t.kaynakMalzeme = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Game/Materials/TabelaYazi.mat");
                t.enabled = false; t.enabled = true;   // yazı alanlar dolduktan sonra kurulsun
            }
        }

        // Zemin isini
        static void ZeminHazirla(GameObject arazi)
        {
            int suKatmani = LayerMask.NameToLayer(suKatmaniAdi);
            if (suKatmani < 0) suKatmani = suKatmaniYedek;

            var colliderlar = new List<Collider>();
            foreach (Collider c in arazi.GetComponentsInChildren<Collider>(false))
                if (c.enabled && c.gameObject.layer != suKatmani) colliderlar.Add(c);

            araziColliderlari = colliderlar.ToArray();
            araziSinirlari = new Bounds[araziColliderlari.Length];
            for (int i = 0; i < araziColliderlari.Length; i++) araziSinirlari[i] = araziColliderlari[i].bounds;
            enBuyukKaymaHatasi = 0f;
        }

        // Yalnizca Arazi'nin Water disindaki collider'lari sayilir; en yuksek nokta alinir
        static bool ZeminBul(float x, float z, out float y)
        {
            y = 0f;
            bool bulundu = false;
            float en = float.MinValue;
            var isin = new Ray(new Vector3(x, isinBaslangicY, z), Vector3.down);

            for (int i = 0; i < araziColliderlari.Length; i++)
            {
                Bounds b = araziSinirlari[i];
                if (x < b.min.x || x > b.max.x || z < b.min.z || z > b.max.z) continue;
                if (araziColliderlari[i].Raycast(isin, out RaycastHit vurus, isinMesafesi) && vurus.point.y > en)
                {
                    en = vurus.point.y;
                    bulundu = true;
                }
            }

            if (bulundu) y = en;
            return bulundu;
        }

        // Sahne ve build listesi
        static Scene SahneyiHazirla(string yol)
        {
            KlasorHazirla(bolgeKlasoru);

            Scene sahne = SceneManager.GetSceneByPath(yol);
            if (!sahne.IsValid())
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(yol) != null)
                    sahne = EditorSceneManager.OpenScene(yol, OpenSceneMode.Additive);
                else
                    sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            }

            foreach (GameObject kok in sahne.GetRootGameObjects())
                UnityEngine.Object.DestroyImmediate(kok);
            return sahne;
        }

        static void BuildListesiniGuncelle(string eklenecek, string cikarilacak)
        {
            var liste = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (cikarilacak != null) liste.RemoveAll(e => e.path == cikarilacak);
            if (eklenecek != null && !liste.Exists(e => e.path == eklenecek))
                liste.Add(new EditorBuildSettingsScene(eklenecek, true));

            int dunya = liste.FindIndex(e => e.path == dunyaYolu);
            if (dunya < 0) liste.Insert(0, new EditorBuildSettingsScene(dunyaYolu, true));
            else if (dunya > 0)
            {
                EditorBuildSettingsScene d = liste[dunya];
                liste.RemoveAt(dunya);
                liste.Insert(0, d);
            }
            EditorBuildSettings.scenes = liste.ToArray();
        }

        // Yardimcilar
        static GameObject PrefabAl(string model, Dictionary<string, GameObject> onbellek)
        {
            if (!onbellek.TryGetValue(model, out GameObject prefab))
            {
                prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabKlasoru + "/" + model + ".prefab");
                onbellek[model] = prefab;
            }
            return prefab;
        }

        // Katalog kutusu: [xmin, ymin, xmax, ymax]; Blender Y = Unity Z
        static bool KutuAl(JObject katalog, string model, string alan, out float xmin, out float zmin, out float xmax, out float zmax)
        {
            xmin = zmin = xmax = zmax = 0f;
            if (!(katalog[model] is JObject girdi) || !(girdi[alan] is JArray kutu) || kutu.Count < 4) return false;
            xmin = (float)kutu[0];
            zmin = (float)kutu[1];
            xmax = (float)kutu[2];
            zmax = (float)kutu[3];
            return true;
        }

        static string BolgeAdi(string grupAnahtari)
        {
            int i = grupAnahtari.LastIndexOf('/');
            return i >= 0 ? grupAnahtari.Substring(0, i) : grupAnahtari;
        }

        static string TurAdi(string grupAnahtari)
        {
            int i = grupAnahtari.LastIndexOf('/');
            return i >= 0 ? grupAnahtari.Substring(i + 1) : grupAnahtari;
        }

        // "South Villas" -> "SouthVillas"; yalnizca ASCII harf ve rakam
        static string Temiz(string ad)
        {
            var sb = new StringBuilder();
            bool bas = true;
            foreach (char c in ad)
            {
                bool harf = c < 128 && char.IsLetterOrDigit(c);
                if (!harf) { bas = true; continue; }
                sb.Append(bas ? char.ToUpperInvariant(c) : c);
                bas = false;
            }
            return sb.ToString();
        }

        internal static string BolgeYolu(string ada, string bolge)
        {
            return bolgeKlasoru + "/" + Temiz(ada) + "_" + Temiz(bolge) + ".unity";
        }

        static void KlasorHazirla(string yol)
        {
            if (AssetDatabase.IsValidFolder(yol)) return;
            string ust = Path.GetDirectoryName(yol).Replace('\\', '/');
            KlasorHazirla(ust);
            AssetDatabase.CreateFolder(ust, Path.GetFileName(yol));
        }

        // Dizim ozeti
        class DizimOzeti
        {
            public int toplam;
            public int zeminYok;
            public int egimliParca;
            readonly Dictionary<string, int> atlananlar = new Dictionary<string, int>();
            readonly Dictionary<string, int> bilinmeyenler = new Dictionary<string, int>();

            public void Atla(string model)
            {
                atlananlar.TryGetValue(model, out int n);
                atlananlar[model] = n + 1;
            }

            public void BilinmeyenKural(string kural)
            {
                string ad = string.IsNullOrEmpty(kural) ? "(bos)" : kural;
                bilinmeyenler.TryGetValue(ad, out int n);
                bilinmeyenler[ad] = n + 1;
            }

            public string Yaz(string ada, string bolge, double saniye)
            {
                var sb = new StringBuilder();
                sb.Append(ada).Append(" - ").Append(bolge).Append(": ").Append(toplam).Append(" parca dizildi (")
                  .Append(egimliParca).Append(" egimli), ");
                sb.Append(zeminYok).Append(" satirda zemin bulunamadi (dosyadaki y kullanildi), ");
                sb.Append(saniye.ToString("0.0", CultureInfo.InvariantCulture)).Append(" sn.");
                sb.Append(" En buyuk kayma hatasi: ").Append(enBuyukKaymaHatasi.ToString("0.#####", CultureInfo.InvariantCulture)).Append(".");

                if (atlananlar.Count > 0)
                {
                    sb.Append("\nAtlanan modeller (prefab yok): ");
                    bool ilk = true;
                    foreach (var o in atlananlar)
                    {
                        if (!ilk) sb.Append(", ");
                        sb.Append(o.Key).Append(" x").Append(o.Value);
                        ilk = false;
                    }
                }
                if (bilinmeyenler.Count > 0)
                {
                    sb.Append("\nUYARI bilinmeyen kural (dosyadaki y kullanildi): ");
                    bool ilk = true;
                    foreach (var o in bilinmeyenler)
                    {
                        if (!ilk) sb.Append(", ");
                        sb.Append(o.Key).Append(" x").Append(o.Value);
                        ilk = false;
                    }
                }
                return sb.ToString();
            }
        }
    }
}
