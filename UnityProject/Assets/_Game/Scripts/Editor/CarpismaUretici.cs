using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Storky.Editor
{
    // Çarpışma üretimi (Oturum 36, MODEL_STANDARDI bölüm 10): prefab kurucu her modele buradaki tarifle çarpışma verir.
    // Şekil görünüşten hesaplanır, Assets/_Game/Models/Carpisma/<Model>.asset içine yazılır; FBX'teki eski _Carpisma kapanır.
    //   Mesh   : bina ve yapı. Pencere, panjur, saçak süsü gibi küçük ve ince parçalar atılır, gerçek çatı ve duvar kalır.
    //   Dilim  : direk, heykel, masa, çeşme. Yükseklik boyunca benzer kesitler birleşir, her dilim dışbükey kabuktur.
    //   Kabuk  : kasa, çuval, kaya. Tek dışbükey kabuk.
    //   Govde  : ağaç. Yalnızca gövde katıdır; taç ayrı bir tetik alanıdır (AgacTaci).
    //   Iskele : tahta yol ve iskele. FBX'teki yürüme yüzeyi ile görünüşteki direkler; halat katı değildir.
    //   Mevcut : FBX'teki _Carpisma kalır, mümkünse dışbükey yapılır.
    //   Yok    : duvar feneri gibi konulmayan ince eşya.
    public static class CarpismaUretici
    {
        public enum Tarif { Mevcut, Mesh, Dilim, Kabuk, Govde, Iskele, Yok }

        // ==================== Ayarlar ====================

        public const string klasor = "Assets/_Game/Models/Carpisma";
        const string kokAdi = "Carpisma";
        const string tacAdi = "Tac";
        const int meshUcgenTavani = 3000;       // aşan modelde Mesh LOD'un sade hâli kullanılır
        const float susEnUzun = 0.6f;           // bundan küçük bina parçası atılır
        const float susKalinlik = 0.14f;        // bundan ince bina parçası (panjur, çerçeve, kapı) atılır
        const float susPanel = 1.6f;            // bundan geniş ince levha duvardır, kalır
        const float susOrta = 0.4f;             // iki kenarı da bundan küçük, zemine inmeyen çubuk (denizlik, oluk) atılır
        const float enCokUstKayip = 4f, enCokYanKayip = 7f;   // süs atınca siluetten yitebilecek pay (%)
        const int enCokDilim = 7;
        const float tacOrani = 0.88f;

        static readonly Dictionary<string, Tarif> ozel = Kur(
            (Tarif.Dilim, "BalikciHeykeli01 KusAniti01 SokakSaati01 PostaKutusu01 PostaKutusu02 KusPostaKutusu01 KusLamba01 SokakLambasi01 AriKovani01 AriKovani02 Semsiye01 KafeMasasi01 Masa01 MeydanCesmesi01 YonDirek01 BoruVana01 BuharKazani01 Tabela01 BaglamaBabasi01 Samandira01 BayrakDirek01 Korkuluk01 PaketTartisi01 KusBanyosu01 KusBanyosu02 KucukBaca01 TunekDiregi01 Sandalye01 SallananSandalye01 CopKutusu01 DisliMakine01 BoruAyagi01"),
            (Tarif.Kabuk, "AgYigini01 AgYigini02 BalikKasasi01 BalikKasasi02 BalikKovasi01 Bavul01 Bavul02 Besik01 HalatRulosu01 HalatRulosu02 IstakozKapani01 IstakozKapani02 KabakYigini01 KabakYigini02 KarpuzYigini01 KarpuzYigini02 KucukKaya01 KucukKaya02 KucukKaya03 KucukKaya04 KucukKaya05 KumKalesi01 KumKalesi02 Kova01 MeyveKasasi01 MeyveKasasi02 PeynirYigini01 PeynirYigini02 PiknikSepeti01 PiknikSepeti02 SamanBalyasi01 SamanBalyasi02 SebzeSepeti01 SebzeSepeti02 EkmekSepeti01 EkmekSepeti02 UnCuvali01 UnCuvali02 ZeytinKupu01 ZeytinKupu02 PaketYigini01 Palet01 Fici01 SulamaKabi01 SulamaKabi02 Merdiven01 TasBank01 CicekKasasi01"),
            (Tarif.Mesh, "KiyiTasi01 KiyiTasi02 KiyiTasi03 EskiTop01 BuharMotoru01 BalikTezgahi01 CicekTezgahi01 MeyveTezgahi01 PazarCardagi01 TasKuyu01 Kayik01 Cardak01 Pergola01 Kaydirak01 Salincak01 MeyveArabasi01 DondurmaArabasi01 DuvarCesmesi01 DuvarCesmesi02 TasObegi01 DevrikKutuk01 YikikDuvar01 TasFirin01 DagitimMasasi01 LifeguardTower01 KargoArabasi01 ElArabasi01 BahceKulubesi01 Havuz01 Hamak01 CradleConveyor01 PipeBridge01 BoruDirsek01"),
            (Tarif.Iskele, "YuruyusYoluDuz01 YuruyusYoluUc01 Iskele42x5 Iskele52x5 Iskele60x6"),
            (Tarif.Mevcut, "RihtimDuz01 RihtimMerdiven01 CitAhsap01 IstinatDuvari01 IstinatDuvari02 AhsapKopru02 TasKopru02 KusTasKopru01 Basamak01"),
            (Tarif.Yok, "DuvarFeneri01"));

        static readonly System.Text.RegularExpressions.Regex tekneAdi = new System.Text.RegularExpressions.Regex("Tekne|Sandal|Yelkenli|Mavna");

        static Dictionary<string, Tarif> Kur(params (Tarif t, string ad)[] L)
        {
            var d = new Dictionary<string, Tarif>();
            foreach (var (t, ad) in L) foreach (string a in ad.Split(' ')) d[a] = t;
            return d;
        }

        public static Tarif TarifAl(string model, HashSet<string> turler)
        {
            if (ozel.TryGetValue(CarpismaOlcum.Aile(model), out Tarif t)) return t;
            if (CarpismaOlcum.Bitki(model)) return Tarif.Mevcut;   // çalı ve sırıklı ekinin FBX'te çarpışması varsa kalır
            if (tekneAdi.IsMatch(model) || turler != null && turler.Contains("Tekneler")) return Tarif.Mesh;
            if (turler == null) return Tarif.Mevcut;
            if (turler.Contains("Agaclar")) return Tarif.Govde;
            if (turler.Contains("Evler") || turler.Contains("Yapilar")) return Tarif.Mesh;
            return Tarif.Mevcut;
        }

        // ==================== Kurulum ====================

        // örnek: prefab olarak kaydedilmeden önceki model örneği (kökü birim dönüşümde)
        public static Tarif Uygula(GameObject ornek, string model, HashSet<string> turler)
        {
            Tarif t = TarifAl(model, turler);
            if (t == Tarif.Yok) { EskileriKaldir(ornek); AssetDatabase.DeleteAsset(Yol(model)); return t; }

            List<Ada> adalar = Adalar(ornek);
            var sekiller = new List<(Mesh mesh, bool disbukey)>(); Mesh tac = null;
            if (t == Tarif.Mesh) sekiller.Add((BinaSekli(ornek, adalar), false));
            else if (t == Tarif.Kabuk) sekiller.Add((Kabuk(adalar.SelectMany(a => a.Noktalar())), true));
            else if (t == Tarif.Dilim) foreach (Mesh m in Dilimle(adalar, enCokDilim)) sekiller.Add((m, true));
            else
            {
                List<Ada> eski = EskiCarpisma(ornek);
                if (t == Tarif.Iskele)
                {
                    if (eski.Count == 0) return t;
                    // direkler su altına iner; aynı modeldeki sazlar inmez ve katı olmaz (hata notu 36)
                    eski.AddRange(adalar.Where(a => a.k.size.y > 1.8f && a.k.min.y < -1f && Mathf.Max(a.k.size.x, a.k.size.z) < 0.6f));
                    sekiller.Add((MeshBirlestir(eski), false));
                }
                else if (t == Tarif.Govde)
                {
                    List<Ada> govde = Govde(adalar, eski);
                    foreach (Mesh m in Dilimle(govde, 4)) sekiller.Add((m, true));
                    tac = TacSekli(adalar, govde);
                }
                else if (eski.Count > 0 && eski.Count <= 8 && eski.All(a => a.Disbukey())) foreach (Ada a in eski) sekiller.Add((Kabuk(a.Noktalar()), true));
                else return t;   // dışbükey parçalara ayrılmıyor: FBX'teki çarpışma aynen kalır
            }

            sekiller.RemoveAll(s => s.mesh == null);
            if (sekiller.Count == 0) return t;
            EskileriKaldir(ornek);
            Yaz(ornek, model, sekiller, tac);
            return t;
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

        static List<Ada> Adalar(GameObject ornek, bool sade = true)
        {
            var L = new List<Ada>();
            foreach (MeshFilter f in ornek.GetComponentsInChildren<MeshFilter>(true))
            {
                var r = f.GetComponent<MeshRenderer>(); if (r == null || !r.enabled || f.sharedMesh == null || f.name.EndsWith("_Carpisma")) continue;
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

        // Süssüz hâl siluetten çok yitiriyorsa (ince parçalardan kurulu model) giderek daha az parça atılır
        static Mesh BinaSekli(GameObject ornek, List<Ada> adalar)
        {
            List<Ada> tam = Adalar(ornek, false);
            var adaylar = new Func<List<Ada>>[]
            {
                () => BinaAyikla(adalar), () => BinaAyikla(tam), () => adalar,
                () => tam.Where(a => a.k.size.magnitude > susEnUzun).ToList(), () => tam,
            };
            Mesh m = null;
            foreach (var aday in adaylar)
            {
                m = MeshBirlestir(aday()); if (m == null) continue;
                CarpismaOlcum.SiluetKaybi(MeshBirlestir(tam), m, out float ust, out float yan);
                if (ust <= enCokUstKayip && yan <= enCokYanKayip) break;
            }
            return m;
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

        // Yükseklik boyunca kesitleri karşılaştır, benzer olanları birleştir
        static List<Mesh> Dilimle(List<Ada> adalar, int enCok)
        {
            Bounds k = Kutu(adalar); int n = Mathf.Clamp(Mathf.RoundToInt(k.size.y / 0.08f), 4, 40); float h = k.size.y / n;
            var L = new List<(int a, int b, List<Vector3> p)>();
            for (int i = 0; i < n; i++) { var p = Kesit(adalar, k.min.y + i * h, k.min.y + (i + 1) * h); if (p.Count >= 3) L.Add((i, i + 1, p)); }
            if (L.Count == 0) return new List<Mesh>();
            // en ucuz komşu birleşimi: birleşince boşa dolan hacim en az olan
            float Alan(List<Vector3> p) { float x0 = p.Min(q => q.x), x1 = p.Max(q => q.x), z0 = p.Min(q => q.z), z1 = p.Max(q => q.z); return (x1 - x0) * (z1 - z0); }
            float hacim = k.size.x * k.size.y * k.size.z;
            while (L.Count > 1)
            {
                int en = -1; float enAz = float.MaxValue;
                for (int i = 0; i < L.Count - 1; i++)
                {
                    float A = Alan(L[i].p), B = Alan(L[i + 1].p), C = Alan(L[i].p.Concat(L[i + 1].p).ToList());
                    float bos = (C - A) * (L[i].b - L[i].a) * h + (C - B) * (L[i + 1].b - L[i + 1].a) * h;
                    if (bos < enAz) { enAz = bos; en = i; }
                }
                if (L.Count <= enCok && enAz > hacim * 0.012f) break;
                L[en] = (L[en].a, L[en + 1].b, L[en].p.Concat(L[en + 1].p).ToList()); L.RemoveAt(en + 1);
            }
            return L.Select(d => Kabuk(d.p)).Where(m => m != null).ToList();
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
        static Mesh Kabuk(IEnumerable<Vector3> kaynak)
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
