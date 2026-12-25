using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Storky.Editor
{
    // Çarpışma üretimi (Oturum 36, MODEL_STANDARDI bölüm 10): prefab kurucu her modelin çarpışmasını buradan alır.
    // Önce boyut, sonra kullanım sınıfı belirler. Her sınıfta en sade şekil denenir, görünüşle ölçülür;
    // sınırı geçemezse bir parça daha eklenir. Mesh'ler Assets/_Game/Models/Carpisma/<Model>.asset içindedir.
    //   Yok   : en uzun kenarı 70 cm'yi geçmeyen eşya, çiçek, ot, ip.
    //   Basit : orta boy eşya (kasa, balya, varil). 1-3 dışbükey parça.
    //   Konma : üstüne konulan eşya (masa, bank, çeşme, heykel, kaya). 1-12 dışbükey parça, üst yüzey en çok 10 cm sapar.
    //   Yapi  : bina, tekne, tezgâh. Gerçek duvar ve çatı; pencere, panjur, saçak süsü gibi küçük çıkıntılar atılır.
    //   Ince  : direk, lamba, tabela. 1-6 dışbükey parça.
    //   Kit   : yan yana dizilen çit, duvar, rıhtım, köprü. FBX'teki _Carpisma uyuyorsa o, uymuyorsa Yapi.
    //   Iskele: FBX'teki yürüme yüzeyi ile görünüşteki direkler; halat ve saz katı değildir.
    //   Agac  : yalnızca gövde katıdır; taç ayrı bir tetik alanıdır (AgacTaci).
    //   Bitki : çalı ve sırıklı ekin. FBX'te _Carpisma varsa o kalır, yoksa çarpışmasız.
    public static class CarpismaUretici
    {
        public enum Sinif { Yok, Basit, Konma, Yapi, Ince, Kit, Iskele, Agac, Bitki }

        // ==================== Ayarlar ====================

        public const string klasor = "Assets/_Game/Models/Carpisma";
        public const string kokAdi = "Carpisma";
        const string tacAdi = "Tac";
        const int meshUcgenTavani = 3000;       // aşan modelde Mesh LOD'un sade hâli kullanılır
        const float susEnUzun = 0.6f;           // bundan küçük bina parçası atılır
        const float susKalinlik = 0.14f;        // bundan ince bina parçası (panjur, çerçeve, kapı) atılır
        const float susPanel = 1.6f;            // bundan geniş ince levha duvardır, kalır
        const float susOrta = 0.4f;             // iki kenarı da bundan küçük, zemine inmeyen çubuk (denizlik, oluk) atılır
        const float enCokUstKayip = 4f, enCokYanKayip = 7f;   // süs atınca siluetten yitebilecek pay (%)
        const float yokEnUzun = 0.705f;         // Safa: 70 cm ve altı çarpışmasız
        const float yapiEnUzun = 4.6f;          // listede olmayan ve plana konmamış model bundan büyükse yapıdır
        const float darEsya = 1.2f;             // bundan dar eşya yalnız yatay bölünür: ayaklarının arası kapalı kalır, leylek sıkışmaz
        const float tekneTabani = 0.15f;        // m, tekne pivotu su çizgisindedir
        const float hacimPayi = 1.2f;           // şekil, en ayrıntılı bölünmenin hacmini en çok bu kadar aşar (görünmez dolgu)

        const float tacOrani = 0.88f;

        // sınıf → denenecek en çok parça, üst yüzey farkı (m), üstten eksik (%), yandan fark (m), yandan eksik (%)
        struct Sinir { public int parca; public float ust, ustEksik, yan, yanEksik; }
        static readonly Dictionary<Sinif, Sinir> sinirlar = new Dictionary<Sinif, Sinir>
        {
            { Sinif.Basit, new Sinir { parca = 3, ust = 0.15f, ustEksik = 6f, yan = 0.25f, yanEksik = 10f } },
            { Sinif.Konma, new Sinir { parca = 12, ust = 0.10f, ustEksik = 6f, yan = 0.25f, yanEksik = 10f } },
            { Sinif.Ince, new Sinir { parca = 6, ust = 0.15f, ustEksik = 10f, yan = 0.25f, yanEksik = 12f } },
            { Sinif.Kit, new Sinir { ust = 0.20f, ustEksik = 10f, yan = 0.40f, yanEksik = 12f } },
            { Sinif.Yapi, new Sinir { ust = 0.10f, ustEksik = 6f, yan = 0.35f, yanEksik = 9f } },
        };

        // Boyutun tek başına yetmediği modeller
        static readonly Dictionary<string, Sinif> ozel = Kur(
            // 70 cm'den biraz uzun ama hafif, ince ya da asılı: içinden geçilir
            (Sinif.Yok, "SulamaKabi01 SulamaKabi02 EkmekSepeti01 Mandolin01 Mandolin02 CamasirIpi01 SusIpi01 Ucurtma01 BalonKirmizi01 BalonMavi01 BalonSari01 PipBayragi01 Tente01 Capa01 Capa02 Sise01 Battaniye01"),
            // 70 cm'den kısa ama katı: kutular palet üstünde yığılı durur, leylek üstlerine konar
            (Sinif.Basit, "Koli01"),
            (Sinif.Basit, "AgYigini01 AgYigini02 BalikKasasi01 BalikKasasi02 EskiSandik01 Fici01 HalatRulosu01 HalatRulosu02 IstakozKapani01 IstakozKapani02 KabakYigini01 KabakYigini02 MeyveKasasi01 MeyveKasasi02 PaketTartisi01 PaketYigini01 Palet01 PeynirYigini01 PeynirYigini02 SamanBalyasi01 SamanBalyasi02 UnCuvali01 UnCuvali02 ZeytinKupu01 ZeytinKupu02 Merdiven01 OturmaDuvari01 KapiSaksisi01 KapiSaksisi02"),
            (Sinif.Ince, "SokakLambasi01 KusLamba01 BayrakDirek01 BayrakDirek02 PostaKutusu03 Tabela01 YonDirek01 KusPostaKutusu01 PostaKutusu01 PostaKutusu02 CopKutusu01 ElArabasi01 NotaSehpasi01 SobaBorusu01"),
            (Sinif.Yapi, "EskiTop01 BuharMotoru01 BalikTezgahi01 CicekTezgahi01 MeyveTezgahi01 PazarCardagi01 TasKuyu01 Kayik01 Cardak01 Pergola01 Kaydirak01 Salincak01 MeyveArabasi01 DondurmaArabasi01 DuvarCesmesi01 DuvarCesmesi02 YikikDuvar01 TasFirin01 DagitimMasasi01 LifeguardTower01 KargoArabasi01 BahceKulubesi01 Havuz01 Hamak01 CradleConveyor01 PipeBridge01 BuharHatti01 BoruDirsek01 PlajBari01 KampCadiri01 YuzenSal01 KumtasiDuvar01"),
            (Sinif.Konma, "MeydanCesmesi01 KusAniti01 BalikciHeykeli01 BoruVana01 BoruAyagi01 BuharKazani01 DisliMakine01 KucukBaca01 Samandira01 AdacikFeneri01 Sezlong01 BuyukSaksi01"),
            (Sinif.Agac, "Cinar01 Sogut01 Hus01"),
            // çiçeği katı olmayan saksı ve kasa: FBX'teki kutusu kalır
            (Sinif.Bitki, "CicekKasasi01"),
            (Sinif.Iskele, "YuruyusYoluDuz01 YuruyusYoluUc01 YuruyusYoluKose01 Iskele34x5 Iskele40x5 Iskele42x5 Iskele52x5 Iskele60x6"),
            (Sinif.Kit, "DemirCit01 GirisKemeri01 RihtimDuz01 RihtimDolgu01 RihtimMerdiven01 RihtimKose01 CitAhsap01 CitBeyaz01 KusCit01 BahceKapisi01 KusBahceKapisi01 IstinatDuvari01 IstinatDuvari02 TasDuvar01 KaldirimDuz01 KaldirimKose01 KaldirimRampa01 AhsapKopru02 TasKopru02 KusTasKopru01 Basamak01 Basamak02 Dalga01"));

        // görev eşyası ve toplanabilir: çarpışması görev yapılırken konuşulur
        static readonly string[] tasOnleri = { "KiyiTasi", "TasObegi", "TasYigini" };
        static readonly string[] gorevOnleri = { "Kartpostal", "Adres" };

        // görünüşten üretilen şekle FBX'teki _Carpisma parçaları da eklenir: düz veranda döşemesi ve katı ip korkuluk (Oturum 40)
        static readonly HashSet<string> fbxEkli = new HashSet<string> { "KazikliKusEvi01", "KazikliKusEvi02" };

        // Çardak üstü: çıtaların arası geniş olduğundan leylek ne konabiliyor ne düşüyordu (hata notu 16, Oturum 44).
        // Çıtaların hizasına ince, düz bir levha eklenir (modele göre alt ve üst köşe, m)
        static readonly Dictionary<string, (Vector3 alt, Vector3 ust)> kafesUstu = new Dictionary<string, (Vector3, Vector3)>
        {
            { "StaffLounge01", (new Vector3(4.3f, 2.2f, 1.85f), new Vector3(9.7f, 2.3f, 7.15f)) },
            { "Pergola01", (new Vector3(-2.04f, 2.69f, -1.65f), new Vector3(2.04f, 2.79f, 1.65f)) },
            { "Cardak01", (new Vector3(-1.7f, 2.4f, -1.54f), new Vector3(1.7f, 2.5f, 1.54f)) },
        };

        // Tahta döşeme: yürüyen leyleğin zemin ışını tahta aralığından aşağı kaçmasın diye dar aralıklar doldurulur (Oturum 40)
        const float tahtaKalinlik = 0.2f;       // bundan kalın parça tahta sayılmaz
        const float araEnCok = 0.09f;           // bundan geniş aralık gerçek boşluktur, açık kalır
        const float araUstFark = 0.06f;         // iki tahtanın üst yüzü en çok bu kadar farklı

        static readonly System.Text.RegularExpressions.Regex tekneAdi = new System.Text.RegularExpressions.Regex("Tekne|Sandal(?!ye)|Yelkenli|Mavna");

        static Dictionary<string, Sinif> Kur(params (Sinif t, string ad)[] L)
        {
            var d = new Dictionary<string, Sinif>();
            foreach (var (t, ad) in L) foreach (string a in ad.Split(' ')) d[a] = t;
            return d;
        }

        public static Sinif SinifAl(string model, HashSet<string> turler, Vector3 boyut)
        {
            if (ozel.TryGetValue(CarpismaOlcum.Aile(model), out Sinif t)) return t;
            if (gorevOnleri.Any(g => model.StartsWith(g, StringComparison.Ordinal))) return Sinif.Bitki;
            if (CarpismaOlcum.Bitki(model)) return Sinif.Bitki;
            float enUzun = Mathf.Max(boyut.x, boyut.y, boyut.z);
            if (enUzun <= yokEnUzun) return Sinif.Yok;
            if (tekneAdi.IsMatch(model)) return Sinif.Yapi;
            if (turler == null) return model.StartsWith("BuyukAgac", StringComparison.Ordinal) ? Sinif.Agac : enUzun > yapiEnUzun ? Sinif.Yapi : Sinif.Konma;
            if (turler.Contains("Tekneler")) return Sinif.Yapi;
            if (turler.Contains("Agaclar")) return Sinif.Agac;
            if (turler.Contains("Evler") || turler.Contains("Yapilar")) return Sinif.Yapi;
            return Sinif.Konma;
        }

        // ==================== Kurulum ====================

        // Son kurulumun sonucu; vitrin yalnız sınırı geçemeyenleri gösterir
        public class Kayit { public string model; public Sinif sinif; public int parca, aday; public bool gecti, icbukey; public string neden = ""; public CarpismaOlcum.Sonuc olcum; }

        // örnek: prefab olarak kaydedilmeden önceki model örneği (kökü birim dönüşümde)
        public static Kayit Uygula(GameObject ornek, string model, HashSet<string> turler)
        {
            List<Ada> adalar = Adalar(ornek);
            var k = new Kayit { model = model, gecti = true };
            if (adalar.Count == 0) return k;
            Bounds kutu = Kutu(adalar); k.sinif = SinifAl(model, turler, kutu.size);
            List<Ada> eski = EskiCarpisma(ornek);
            var sekiller = new List<(Mesh mesh, bool disbukey)>(); Mesh tac = null;
            Mesh tam = MeshBirlestir(Adalar(ornek, false));
            // taş öbeği: 70 cm'den küçük çakıl tek başına eşya gibi sayılır, katı değildir
            if (tasOnleri.Any(t => model.StartsWith(t, StringComparison.Ordinal)))
            {
                adalar = adalar.Where(a => Mathf.Max(a.k.size.x, a.k.size.y, a.k.size.z) > yokEnUzun).ToList();
                if (adalar.Count == 0) k.sinif = Sinif.Yok; else tam = MeshBirlestir(adalar);
            }

            switch (k.sinif)
            {
                case Sinif.Yok: break;
                case Sinif.Bitki: sekiller = Eskiden(eski); break;
                case Sinif.Agac:
                    List<Ada> govde = Govde(adalar, eski);
                    foreach (Mesh m in Bol(govde, 4, true).Last()) sekiller.Add((m, true));
                    tac = TacSekli(adalar, govde); break;
                case Sinif.Iskele:
                    // direkler su altına iner; aynı modeldeki sazlar inmez ve katı olmaz (hata notu 36)
                    eski.AddRange(adalar.Where(a => a.k.size.y > 1.8f && a.k.min.y < -1f && Mathf.Max(a.k.size.x, a.k.size.z) < 0.6f));
                    sekiller.Add((MeshBirlestir(eski), false)); break;
                case Sinif.Kit:
                    sekiller = Eskiden(eski);
                    if (sekiller.Count > 0) Olc(k, tam, sekiller);
                    if (sekiller.Count == 0 || !k.gecti) { sekiller = YapiSekli(k, ornek, adalar, tam); }
                    break;
                case Sinif.Yapi:
                    sekiller = YapiSekli(k, ornek, adalar, tam);
                    // teknenin içi deniz seviyesinin altındaysa leylek suya düşmüş sayılır: su çizgisinin üstüne taban
                    if (!model.StartsWith("Batik", StringComparison.Ordinal) && (tekneAdi.IsMatch(model) || turler != null && turler.Contains("Tekneler")))
                    {
                        List<Vector3> kesit = Kesit(adalar, -tekneTabani, tekneTabani);
                        if (kesit.Count > 3) sekiller.Add((Kabuk(kesit), true));
                    }
                    break;
                default:
                    sekiller = EnSade(k, tam, adalar, k.sinif != Sinif.Ince && Mathf.Max(kutu.size.x, kutu.size.z) < darEsya); break;
            }

            if (fbxEkli.Contains(CarpismaOlcum.Aile(model))) foreach (Ada a in eski) sekiller.Add((Kabuk(a.Noktalar()), true));
            if (kafesUstu.TryGetValue(CarpismaOlcum.Aile(model), out var kafes)) sekiller.Add((Kabuk(KutuAda(kafes.alt, kafes.ust).Noktalar()), true));
            sekiller.RemoveAll(s => s.mesh == null);
            int ic = sekiller.FindIndex(s => !s.disbukey);
            if (ic >= 0)
            {
                List<Ada> ara = TahtaAralari(Adalar(ornek, false));
                if (ara.Count > 0) { ara.AddRange(Ayir(sekiller[ic].mesh, Matrix4x4.identity)); sekiller[ic] = (MeshBirlestir(ara), false); }
            }
            // merdivende basamakların üstüne görünmez düz rampa (Safa, Oturum 39)
            if (MerdivenRampasi.merdivenliler.Contains(CarpismaOlcum.Aile(model)))
                foreach (Mesh r in MerdivenRampasi.Uret(MeshBirlestir(Adalar(ornek, false)), model)) sekiller.Add((r, true));
            k.parca = sekiller.Count; k.icbukey = sekiller.Any(s => !s.disbukey);
            EskileriKaldir(ornek);
            if (sekiller.Count > 0) Yaz(ornek, model, sekiller, tac); else AssetDatabase.DeleteAsset(Yol(model));
            return k;
        }

        // Parça sayısını birer artırarak sınırı geçen ilk şekli al
        static List<(Mesh mesh, bool disbukey)> EnSade(Kayit k, Mesh tam, List<Ada> adalar, bool yalnizYatay)
        {
            int enCok = sinirlar[k.sinif].parca;
            List<List<Mesh>> adimlar = Bol(adalar, enCok, yalnizYatay);
            float enAz = adimlar.Last().Sum(Hacim);
            List<(Mesh, bool)> sonuc = null;
            foreach (List<Mesh> a in adimlar)
            {
                sonuc = a.Select(m => (m, true)).ToList();
                if (a != adimlar.Last() && a.Sum(Hacim) > enAz * hacimPayi) continue;
                Olc(k, tam, sonuc); if (k.gecti) return sonuc;
            }
            // dışbükey parçalarla kurulamayan heykel ve makine: süssüz içbükey şekil (nadir)
            if (k.sinif != Sinif.Konma) return sonuc;
            var ice = new List<(Mesh, bool)> { (MeshBirlestir(adalar), false) };
            string once = adimlar.Last().Count + " parcada " + k.neden;
            Olc(k, tam, ice); if (!k.gecti) { ice = new List<(Mesh, bool)> { (UnityEngine.Object.Instantiate(tam), false) }; Olc(k, tam, ice); }
            k.neden = "[" + once + "] " + k.neden; return ice;
        }

        static void Olc(Kayit k, Mesh tam, List<(Mesh mesh, bool disbukey)> sekiller)
        {
            Sinir s = sinirlar[k.sinif]; CarpismaOlcum.Sonuc o = k.olcum = CarpismaOlcum.Karsilastir(tam, sekiller);
            var L = new List<string>();
            // küçük kapların (kasa, varil, çöp kutusu) ağzı bilerek kapalıdır: yalnız gömülme sayılır
            float ust = k.sinif == Sinif.Basit || k.sinif == Sinif.Ince ? o.ustBatma : o.ustFark;
            if (ust > s.ust) L.Add("ust fark " + ust.ToString("0.00"));
            if (o.ustEksik > s.ustEksik) L.Add("ustten eksik %" + o.ustEksik.ToString("0"));
            if (o.yanFark > s.yan) L.Add("yan fark " + o.yanFark.ToString("0.00"));
            if (o.yanEksik > s.yanEksik) L.Add("yandan eksik %" + o.yanEksik.ToString("0"));
            k.neden = string.Join(", ", L); k.gecti = L.Count == 0;
        }

        // FBX'teki _Carpisma: dışbükey parçalardan kuruluysa parça parça, değilse tek içbükey şekil
        static List<(Mesh mesh, bool disbukey)> Eskiden(List<Ada> eski)
        {
            if (eski.Count == 0) return new List<(Mesh, bool)>();
            if (eski.Count <= 8 && eski.All(a => a.Disbukey())) return eski.Select(a => (Kabuk(a.Noktalar()), true)).ToList();
            return new List<(Mesh, bool)> { (MeshBirlestir(eski), false) };
        }

        static string Yol(string model) => klasor + "/" + model + ".asset";

        static void EskileriKaldir(GameObject ornek)
        {
            foreach (Collider c in ornek.GetComponentsInChildren<Collider>(true)) if (!c.isTrigger) UnityEngine.Object.DestroyImmediate(c);
        }

        // Mesh'ler aynı dosyada güncellenir; prefab bağlantısı ve meta kimliği değişmez
        static void Yaz(GameObject ornek, string model, List<(Mesh mesh, bool disbukey)> sekiller, Mesh tac)
        {
            string yol = Yol(model);
            var eski = AssetDatabase.LoadAllAssetsAtPath(yol).OfType<Mesh>().ToDictionary(m => m.name);
            UnityEngine.Object dosya = eski.Count > 0 ? AssetDatabase.LoadMainAssetAtPath(yol) : null;
            Mesh Kaydet(Mesh m, string ad)
            {
                m.name = ad;
                if (eski.TryGetValue(ad, out Mesh e)) { EditorUtility.CopySerialized(m, e); eski.Remove(ad); UnityEngine.Object.DestroyImmediate(m); m = e; }
                else if (dosya == null) { AssetDatabase.CreateAsset(m, yol); dosya = m; }
                else AssetDatabase.AddObjectToAsset(m, dosya);
                EditorUtility.SetDirty(m); return m;
            }

            var kok = new GameObject(kokAdi) { layer = ornek.layer }; kok.transform.SetParent(ornek.transform, false);
            for (int i = 0; i < sekiller.Count; i++)
            {
                var mc = kok.AddComponent<MeshCollider>(); mc.convex = sekiller[i].disbukey;
                mc.sharedMesh = Kaydet(sekiller[i].mesh, i == 0 ? model : model + "_" + i);
            }
            if (tac != null)
            {
                var g = new GameObject(tacAdi) { layer = AgacTaci.katman }; g.transform.SetParent(ornek.transform, false);
                var mc = g.AddComponent<MeshCollider>(); mc.convex = true; mc.isTrigger = true; mc.sharedMesh = Kaydet(tac, model + "_Tac");
                g.AddComponent<AgacTaci>();
            }
            foreach (Mesh m in eski.Values) UnityEngine.Object.DestroyImmediate(m, true);
        }

        // Taç: gövde dışındaki yeşilliğin kabuğu, merkezine doğru biraz küçük (yaprak ucuna değmek yavaşlatmaz)
        static Mesh TacSekli(List<Ada> hepsi, List<Ada> govde)
        {
            var L = hepsi.Except(govde).ToList(); if (L.Count == 0) L = hepsi;
            Bounds k = Kutu(L); float alt = Mathf.Max(k.min.y, 1f); if (k.max.y - alt < 0.5f) return null;
            return Kabuk(L.SelectMany(a => a.Noktalar()).Where(p => p.y >= alt - 0.01f).Select(p => k.center + (p - k.center) * tacOrani));
        }

        // ==================== Görünüşü adalara ayırma ====================

        public class Ada
        {
            public List<Vector3> v = new List<Vector3>(); public List<int> t = new List<int>(); public Bounds k;
            public IEnumerable<Vector3> Noktalar() => v;
            // her üçgenin düzlemine göre bütün noktalar arkada mı
            public bool Disbukey()
            {
                for (int i = 0; i < t.Count; i += 3)
                {
                    Vector3 n = Vector3.Cross(v[t[i + 1]] - v[t[i]], v[t[i + 2]] - v[t[i]]); if (n.sqrMagnitude < 1e-12f) continue;
                    var d = new Plane(n.normalized, v[t[i]]);
                    if (v.Any(p => d.GetDistanceToPoint(p) > 0.01f)) return false;
                }
                return true;
            }
        }

        // Hareketli susler (bant yuku, alev, asili bez, lamba) carpismaz (Oturum 44)
        static readonly System.Text.RegularExpressions.Regex carpismasizParca = new System.Text.RegularExpressions.Regex("_(Yuk|Ates|Bez|Isik\\d*)$");

        static List<Ada> Adalar(GameObject ornek, bool sade = true)
        {
            var L = new List<Ada>();
            foreach (MeshFilter f in ornek.GetComponentsInChildren<MeshFilter>(true))
            {
                var r = f.GetComponent<MeshRenderer>(); if (r == null || !r.enabled || f.sharedMesh == null || f.name.EndsWith("_Carpisma") || carpismasizParca.IsMatch(f.name)) continue;
                L.AddRange(Ayir(f.sharedMesh, ornek.transform.worldToLocalMatrix * f.transform.localToWorldMatrix, sade));
            }
            return L;
        }

        static List<Ada> EskiCarpisma(GameObject ornek)
        {
            var L = new List<Ada>();
            foreach (MeshCollider c in ornek.GetComponentsInChildren<MeshCollider>(true))
                if (c.sharedMesh != null && c.name.EndsWith("_Carpisma")) L.AddRange(Ayir(c.sharedMesh, ornek.transform.worldToLocalMatrix * c.transform.localToWorldMatrix));
            return L;
        }

        static List<Ada> Ayir(Mesh mesh, Matrix4x4 mat, bool sade = true)
        {
            var kose = new List<Vector3>(); var ucgen = new List<int>();
            using (var dizi = MeshUtility.AcquireReadOnlyMeshData(mesh))
            {
                var d = dizi[0]; var nv = new Unity.Collections.NativeArray<Vector3>(d.vertexCount, Unity.Collections.Allocator.Temp); d.GetVertices(nv);
                int lod = 0; while (sade && lod < mesh.lodCount - 1 && LodUcgeni(mesh, lod) > meshUcgenTavani) lod++;
                for (int s = 0; s < mesh.subMeshCount; s++)
                {
                    var ix = mesh.GetIndices(s, lod);
                    ucgen.AddRange(ix);
                }
                // aynı yerdeki köşeleri birleştir (sert kenarlar köşeyi çoğaltır)
                var harita = new Dictionary<Vector3Int, int>(); var yeni = new int[nv.Length];
                for (int i = 0; i < nv.Length; i++)
                {
                    Vector3 p = mat.MultiplyPoint3x4(nv[i]); var anahtar = Vector3Int.RoundToInt(p * 500f);
                    if (!harita.TryGetValue(anahtar, out int k)) { k = kose.Count; harita[anahtar] = k; kose.Add(p); }
                    yeni[i] = k;
                }
                for (int i = 0; i < ucgen.Count; i++) ucgen[i] = yeni[ucgen[i]];
                nv.Dispose();
            }
            bool ters = mat.determinant < 0f;
            var ata = Enumerable.Range(0, kose.Count).ToArray();
            int Bul(int a) { while (ata[a] != a) a = ata[a] = ata[ata[a]]; return a; }
            for (int i = 0; i < ucgen.Count; i += 3) { ata[Bul(ucgen[i])] = Bul(ucgen[i + 1]); ata[Bul(ucgen[i + 1])] = Bul(ucgen[i + 2]); }
            var adalar = new Dictionary<int, Ada>(); var yerel = new Dictionary<int, int>();
            for (int i = 0; i < ucgen.Count; i += 3)
            {
                int a = ucgen[i], b = ucgen[i + 1], c = ucgen[i + 2]; if (a == b || b == c || a == c) continue;
                if (ters) (b, c) = (c, b);
                int kok = Bul(a); if (!adalar.TryGetValue(kok, out Ada ada)) adalar[kok] = ada = new Ada();
                foreach (int q in new[] { a, b, c })
                {
                    if (!yerel.TryGetValue(q, out int y)) { y = ada.v.Count; yerel[q] = y; ada.v.Add(kose[q]); }
                    ada.t.Add(y);
                }
            }
            foreach (Ada a in adalar.Values) { a.k = new Bounds(a.v[0], Vector3.zero); foreach (Vector3 p in a.v) a.k.Encapsulate(p); }
            return adalar.Values.ToList();
        }

        static long LodUcgeni(Mesh m, int lod) { long n = 0; for (int s = 0; s < m.subMeshCount; s++) n += m.GetIndexCount(s, lod); return n / 3; }
        static Bounds Kutu(List<Ada> L) { Bounds k = L[0].k; foreach (Ada a in L) k.Encapsulate(a.k); return k; }

        // ==================== Tarifler ====================

        // bina: süsleri at; hepsi giderse en büyükleri tut
        static List<Ada> BinaAyikla(List<Ada> adalar)
        {
            float alt = Kutu(adalar).min.y;
            var L = adalar.Where(a =>
            {
                var b = new[] { a.k.size.x, a.k.size.y, a.k.size.z }.OrderByDescending(q => q).ToArray();
                if (b[0] < susEnUzun) return false;
                bool dik = a.k.size.y >= b[0] - 0.01f && b[0] > 1.6f;      // direk, sütun
                bool yatay = a.k.size.y == b[2] && b[1] > 0.6f;            // ince döşeme, raf, saçak
                if (b[2] < susKalinlik && b[1] < susPanel && !dik && !yatay) return false;
                return b[1] >= susOrta || dik || a.k.min.y < alt + 0.3f && b[0] > 1f;
            }).ToList();
            return L.Count > 0 ? L : adalar;
        }

        // Ayıklamanın attığı baca gibi parçalar: leylek üstüne konabilir, geri alınır
        // (YapiSekli) Süssüz hâl siluetten çok yitiriyorsa (ince parçalardan kurulu model) giderek daha az parça atılır
        // ince direk ve kirişten kurulu yapı: yalnız panjur, çerçeve, denizlik boyundaki parçalar atılır
        static List<Ada> HafifAyikla(List<Ada> adalar) => adalar.Where(a =>
        {
            var b = new[] { a.k.size.x, a.k.size.y, a.k.size.z }.OrderByDescending(q => q).ToArray();
            return b[0] >= susEnUzun && !(b[2] < susKalinlik && b[0] < 1.7f && a.k.size.y > b[2] + 0.01f);
        }).ToList();

        static List<Ada> UsteCikanlariEkle(List<Ada> hepsi, List<Ada> kalan)
        {
            var atilan = hepsi.Except(kalan).Where(a => a.k.size.y >= 0.4f && Mathf.Min(a.k.size.x, a.k.size.z) >= 0.2f).ToList();
            if (atilan.Count == 0) return kalan;
            var o = new GameObject("o") { hideFlags = HideFlags.HideAndDontSave }; o.transform.position = Vector3.down * 5000f;
            try
            {
                var c = o.AddComponent<MeshCollider>(); c.sharedMesh = MeshBirlestir(kalan); Physics.SyncTransforms();
                foreach (Ada a in atilan)
                {
                    var tepe = new Vector3(a.k.center.x, a.k.max.y + 0.01f, a.k.center.z);
                    // baca: altında çatı var, çatıdan en az 30 cm yükseliyor ve çatıya değiyor
                    if (c.Raycast(new Ray(o.transform.position + tepe, Vector3.down), out RaycastHit h, 50f) && h.distance > 0.3f && h.distance < a.k.size.y + 0.15f) kalan.Add(a);
                }
            }
            finally { UnityEngine.Object.DestroyImmediate(o); }
            return kalan;
        }

        // Yan yana yatay tahtaların dar aralığına ince kutu: üst yüzü alçak tahtayla aynı hizada
        static List<Ada> TahtaAralari(List<Ada> hepsi)
        {
            var T = hepsi.Where(a => a.k.size.y < tahtaKalinlik && Mathf.Max(a.k.size.x, a.k.size.z) > 0.5f).OrderBy(a => a.k.min.x).ToList();
            var L = new List<Ada>();
            for (int i = 0; i < T.Count; i++)
                for (int j = i + 1; j < T.Count && T[j].k.min.x < T[i].k.max.x + araEnCok; j++)
                {
                    Bounds a = T[i].k, b = T[j].k; if (Mathf.Abs(a.max.y - b.max.y) > araUstFark) continue;
                    foreach (int e in new[] { 0, 2 })
                    {
                        int o = 2 - e; Bounds x = a.center[e] < b.center[e] ? a : b, y = a.center[e] < b.center[e] ? b : a;
                        float bosluk = y.min[e] - x.max[e], o0 = Mathf.Max(a.min[o], b.min[o]), o1 = Mathf.Min(a.max[o], b.max[o]);
                        // hafif çarpık dizilen tahtaların kutuları az biner, arası yine de açıktır
                        float enAz = Mathf.Min(a.size[o], b.size[o]) > 1f ? -Mathf.Min(0.06f, 0.25f * Mathf.Min(a.size[e], b.size[e])) : 0.001f;
                        if (bosluk < enAz || bosluk > araEnCok || o1 - o0 < 0.05f) continue;
                        float ust = Mathf.Min(a.max.y, b.max.y); Vector3 en = default, cok = default;
                        en[e] = Mathf.Min(x.max[e], y.min[e]) - 0.06f; cok[e] = Mathf.Max(x.max[e], y.min[e]) + 0.06f; en[o] = o0; cok[o] = o1; en.y = ust - 0.04f; cok.y = ust;
                        L.Add(KutuAda(en, cok));
                    }
                }
            return L;
        }

        static Ada KutuAda(Vector3 en, Vector3 cok)
        {
            var a = new Ada { k = new Bounds((en + cok) * 0.5f, cok - en) };
            for (int i = 0; i < 8; i++) a.v.Add(new Vector3((i & 1) == 0 ? en.x : cok.x, (i & 2) == 0 ? en.y : cok.y, (i & 4) == 0 ? en.z : cok.z));
            a.t.AddRange(new[] { 2, 6, 7, 2, 7, 3, 0, 1, 5, 0, 5, 4, 0, 2, 3, 0, 3, 1, 4, 5, 7, 4, 7, 6, 0, 4, 6, 0, 6, 2, 1, 3, 7, 1, 7, 5 });
            return a;
        }

        static List<(Mesh mesh, bool disbukey)> YapiSekli(Kayit k, GameObject ornek, List<Ada> adalar, Mesh tamMesh)
        {
            List<Ada> tam = Adalar(ornek, false);
            var adaylar = new Func<List<Ada>>[]
            {
                () => UsteCikanlariEkle(adalar, BinaAyikla(adalar)), () => UsteCikanlariEkle(tam, BinaAyikla(tam)),
                () => HafifAyikla(adalar), () => HafifAyikla(tam), () => adalar,
                () => tam.Where(a => a.k.size.magnitude > susEnUzun).ToList(), () => tam,
            };
            List<(Mesh mesh, bool)> sonuc = null;
            foreach (var aday in adaylar)
            {
                Mesh m = MeshBirlestir(aday()); if (m == null) continue;
                sonuc = new List<(Mesh, bool)> { (m, false) }; Olc(k, tamMesh, sonuc); k.aday = Array.IndexOf(adaylar, aday);
                if (k.gecti && k.olcum.ustEksik <= enCokUstKayip && k.olcum.yanEksik <= enCokYanKayip) break;
            }
            return sonuc;
        }

        static Mesh MeshBirlestir(List<Ada> L)
        {
            var v = new List<Vector3>(); var t = new List<int>();
            foreach (Ada a in L) { int b = v.Count; v.AddRange(a.v); t.AddRange(a.t.Select(i => i + b)); }
            if (t.Count == 0) return null;
            var m = new Mesh(); if (v.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateBounds(); return m;
        }

        // gövde: zemine değen görünüş parçası; taçla tek parçaysa eski çarpışma kutusu
        static List<Ada> Govde(List<Ada> adalar, List<Ada> eski)
        {
            float alt = Kutu(adalar).min.y, gen = Kutu(adalar).size.x;
            var L = adalar.Where(a => a.k.min.y < alt + 0.35f && a.k.size.y > 0.8f && Mathf.Min(a.k.size.x, a.k.size.z) < gen * 0.6f).ToList();
            return L.Count > 0 ? L : eski.Count > 0 ? eski : new List<Ada> { AltKisim(adalar) };
        }

        // gövdesi yaprağıyla tek parça olan ağaç: alt yarı
        static Ada AltKisim(List<Ada> adalar)
        {
            Bounds k = Kutu(adalar); var a = new Ada();
            for (int i = 0; i < 5; i++)
                foreach (Vector3 p in Kesit(adalar, k.min.y + k.size.y * 0.1f * i, k.min.y + k.size.y * 0.1f * (i + 1))) a.v.Add(p);
            for (int i = 0; i + 2 < a.v.Count; i++) { a.t.Add(i); a.t.Add(i + 1); a.t.Add(i + 2); }
            a.k = new Bounds(a.v[0], Vector3.zero); foreach (Vector3 p in a.v) a.k.Encapsulate(p);
            return a;
        }

        // ==================== Dışbükey parçalara bölme ====================

        // Görünüş üçgenleri, kabuk hacmini en çok azaltan düzlemden art arda kesilir. Sonuç: 1, 2, 3... parçalı bütün adımlar.
        class Parca { public List<Vector3> u; public float hacim, kazanc; public Parca a, b; }

        static List<List<Mesh>> Bol(List<Ada> adalar, int enCok, bool yalnizYatay)
        {
            var u = new List<Vector3>(); foreach (Ada a in adalar) foreach (int i in a.t) u.Add(a.v[i]);
            var L = new List<Parca> { new Parca { u = u, hacim = KabaHacim(u) } }; float tam = L[0].hacim;
            var adimlar = new List<List<Mesh>>(); var onbellek = new Dictionary<Parca, Mesh>();
            Mesh Al(Parca p) => onbellek.TryGetValue(p, out Mesh m) ? m : onbellek[p] = Kabuk(p.u);
            while (true)
            {
                adimlar.Add(L.Select(Al).Where(m => m != null).ToList());
                if (L.Count >= enCok) break;
                foreach (Parca p in L) if (p.a == null) EnIyiKesim(p, yalnizYatay);
                Parca en = L.OrderByDescending(p => p.kazanc).First(); if (en.kazanc < tam * 0.01f) break;
                L.Remove(en); L.Add(en.a); L.Add(en.b);
            }
            return adimlar;
        }

        static void EnIyiKesim(Parca p, bool yalnizYatay)
        {
            p.a = p; p.kazanc = 0f; if (p.u.Count < 6) return;
            Bounds k = new Bounds(p.u[0], Vector3.zero); foreach (Vector3 q in p.u) k.Encapsulate(q);
            for (int e = 0; e < 3; e++)
            {
                if (yalnizYatay && e != 1 || k.size[e] < 0.12f) continue;
                for (int i = 1; i < 12; i++)
                {
                    float d = k.min[e] + k.size[e] * i / 12f; if (Mathf.Min(d - k.min[e], k.max[e] - d) < 0.04f) continue;
                    List<Vector3> x = Kes(p.u, e, d, -1f), y = Kes(p.u, e, d, 1f); if (x.Count < 3 || y.Count < 3) continue;
                    float hx = KabaHacim(x), hy = KabaHacim(y), kz = p.hacim - hx - hy;
                    if (kz > p.kazanc) { p.kazanc = kz; p.a = new Parca { u = x, hacim = hx }; p.b = new Parca { u = y, hacim = hy }; }
                }
            }
        }

        static List<Vector3> Kes(List<Vector3> u, int e, float d, float yon)
        {
            var s = new List<Vector3>(u.Count); var p = new Vector3[4];
            for (int i = 0; i < u.Count; i += 3)
            {
                int n = 0;
                for (int j = 0; j < 3; j++)
                {
                    Vector3 a = u[i + j], b = u[i + (j + 1) % 3]; float da = (a[e] - d) * yon, db = (b[e] - d) * yon;
                    if (da >= 0f) p[n++] = a;
                    if (da >= 0f != db >= 0f) p[n++] = Vector3.Lerp(a, b, da / (da - db));
                }
                for (int j = 1; j + 1 < n; j++) { s.Add(p[0]); s.Add(p[j]); s.Add(p[j + 1]); }
            }
            return s;
        }

        // kabuk hacminin üst sınırı: üç yönde (izdüşüm alanı x kalınlık) değerlerinin en küçüğü
        static float KabaHacim(List<Vector3> u)
        {
            float en = float.MaxValue;
            for (int e = 0; e < 3; e++)
            {
                int x = (e + 1) % 3, y = (e + 2) % 3; float az = float.MaxValue, cok = float.MinValue;
                var uc = new Vector2[16]; var deger = new float[16]; for (int j = 0; j < 16; j++) deger[j] = float.MinValue;
                foreach (Vector3 q in u)
                {
                    float r = q[e]; if (r < az) az = r; if (r > cok) cok = r; float a = q[x], b = q[y];
                    for (int j = 0; j < 16; j++) { float t = a * cos16[j] + b * sin16[j]; if (t > deger[j]) { deger[j] = t; uc[j] = new Vector2(a, b); } }
                }
                float alan = 0f; for (int j = 0; j < 16; j++) { Vector2 a = uc[j] - uc[0], b = uc[(j + 1) % 16] - uc[0]; alan += a.x * b.y - a.y * b.x; }
                en = Mathf.Min(en, Mathf.Max(0.0004f, Mathf.Abs(alan) * 0.5f) * Mathf.Max(0.02f, cok - az));
            }
            return en;
        }
        static readonly float[] cos16 = Enumerable.Range(0, 16).Select(j => Mathf.Cos(j * Mathf.PI / 8f)).ToArray();
        static readonly float[] sin16 = Enumerable.Range(0, 16).Select(j => Mathf.Sin(j * Mathf.PI / 8f)).ToArray();

        static float Hacim(Mesh m)
        {
            var v = m.vertices; var t = m.triangles; Vector3 o = m.bounds.center; float h = 0f;
            for (int i = 0; i < t.Length; i += 3) h += Mathf.Abs(Vector3.Dot(v[t[i]] - o, Vector3.Cross(v[t[i + 1]] - o, v[t[i + 2]] - o)));
            return h / 6f;
        }

        static List<Vector3> Kesit(List<Ada> adalar, float y0, float y1)
        {
            var sonuc = new List<Vector3>();
            foreach (Ada a in adalar)
            {
                if (a.k.max.y < y0 || a.k.min.y > y1) continue;
                for (int i = 0; i < a.t.Count; i += 3)
                {
                    var p = new List<Vector3> { a.v[a.t[i]], a.v[a.t[i + 1]], a.v[a.t[i + 2]] };
                    p = Kirp(Kirp(p, y0, 1f), y1, -1f); sonuc.AddRange(p);
                }
            }
            return sonuc;
        }

        static List<Vector3> Kirp(List<Vector3> p, float y, float yon)
        {
            var s = new List<Vector3>();
            for (int i = 0; i < p.Count; i++)
            {
                Vector3 a = p[i], b = p[(i + 1) % p.Count]; float da = (a.y - y) * yon, db = (b.y - y) * yon;
                if (da >= 0f) s.Add(a);
                if (da >= 0f != db >= 0f) s.Add(Vector3.Lerp(a, b, da / (da - db)));
            }
            return s;
        }

        // ==================== Dışbükey kabuk ====================

        static Vector3[] yonler;
        static Vector3[] Yonler()
        {
            if (yonler != null) return yonler;
            var L = new List<Vector3>();
            for (int x = -1; x <= 1; x++) for (int y = -1; y <= 1; y++) for (int z = -1; z <= 1; z++) if (x != 0 || y != 0 || z != 0) L.Add(new Vector3(x, y, z).normalized);
            for (int i = 0; i < 8; i++) { float a = (i + 0.5f) * Mathf.PI / 4f; foreach (float y in new[] { -1f, 0f, 1f }) L.Add(new Vector3(Mathf.Cos(a), y, Mathf.Sin(a)).normalized); }
            return yonler = L.ToArray();
        }

        // Noktalardan en çok ~50 köşeli kabuk (PhysX'in 255 yüz sınırının çok altında)
        public static Mesh Kabuk(IEnumerable<Vector3> kaynak)
        {
            var hepsi = kaynak.ToList(); if (hepsi.Count < 4) return null;
            var P = new List<Vector3>();
            // yönler kutunun ölçüsüne göre: yassı şekilde üst kenar da seçilsin
            var hk = new Bounds(hepsi[0], Vector3.zero); foreach (Vector3 p in hepsi) hk.Encapsulate(p);
            Vector3 ol = new Vector3(1f / Mathf.Max(0.01f, hk.extents.x), 1f / Mathf.Max(0.01f, hk.extents.y), 1f / Mathf.Max(0.01f, hk.extents.z));
            foreach (Vector3 y in Yonler())
            {
                Vector3 en = hepsi[0]; float d = float.MinValue;
                foreach (Vector3 p in hepsi) { Vector3 o = Vector3.Scale(p - hk.center, ol); float q = Vector3.Dot(o, y) + 1e-4f * (o.x * 0.7f + o.y * 0.3f + o.z * 0.5f); if (q > d) { d = q; en = p; } }
                if (!P.Any(p => (p - en).sqrMagnitude < 1e-4f)) P.Add(en);
            }
            var k = new Bounds(P[0], Vector3.zero); foreach (Vector3 p in P) k.Encapsulate(p);
            if (P.Count < 4 || Mathf.Min(k.size.x, k.size.y, k.size.z) < 0.02f)
            {
                // düz levha: en az 4 cm kalın kutu
                k.size = Vector3.Max(k.size, Vector3.one * 0.04f); P.Clear();
                for (int i = 0; i < 8; i++) P.Add(k.center + Vector3.Scale(k.extents, new Vector3((i & 1) * 2 - 1, (i >> 1 & 1) * 2 - 1, (i >> 2 & 1) * 2 - 1)));
            }
            var t = new List<int>(); var gorulen = new HashSet<string>(); float pay = Mathf.Max(0.0005f, k.size.magnitude * 1e-4f);
            for (int a = 0; a < P.Count; a++) for (int b = a + 1; b < P.Count; b++) for (int c = b + 1; c < P.Count; c++)
            {
                Vector3 n = Vector3.Cross(P[b] - P[a], P[c] - P[a]); if (n.sqrMagnitude < 1e-12f) continue; n.Normalize();
                bool on = false, arka = false; var duzlem = new List<int>();
                for (int i = 0; i < P.Count && !(on && arka); i++) { float d = Vector3.Dot(P[i] - P[a], n); if (d > pay) on = true; else if (d < -pay) arka = true; else duzlem.Add(i); }
                if (on && arka) continue;
                if (on) n = -n;
                if (!gorulen.Add(string.Join(",", duzlem))) continue;
                // aynı düzlemdeki köşeleri sırala, yelpaze üçgenle
                Vector3 m = Vector3.zero; foreach (int i in duzlem) m += P[i]; m /= duzlem.Count;
                Vector3 u = (P[duzlem[0]] - m).normalized, w = Vector3.Cross(n, u);
                duzlem.Sort((i, j) => Mathf.Atan2(Vector3.Dot(P[i] - m, w), Vector3.Dot(P[i] - m, u)).CompareTo(Mathf.Atan2(Vector3.Dot(P[j] - m, w), Vector3.Dot(P[j] - m, u))));
                for (int i = 1; i < duzlem.Count - 1; i++) { t.Add(duzlem[0]); t.Add(duzlem[i]); t.Add(duzlem[i + 1]); }
            }
            if (t.Count < 12) return null;
            var mesh = new Mesh(); mesh.SetVertices(P); mesh.SetTriangles(t, 0); mesh.RecalculateBounds(); return mesh;
        }
    }
}
