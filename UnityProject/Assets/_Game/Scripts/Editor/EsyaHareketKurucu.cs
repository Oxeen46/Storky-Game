using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Storky.Editor
{
    // Hareketli esya parcalari (KARAKTERLER bolum 3): modelde ayri nesne olan parcaya hareketini ve bant materyalini verir.
    // YerlesimPrefabKurucu ve IcMekanDizici ayni tabloyu kullanir. Eksenler Unity yonunde: Blender (x, y, z) -> (x, z, y).
    public static class EsyaHareketKurucu
    {
        // Tablo
        struct Hareket
        {
            public EsyaHareketi.Tur tur;
            public Vector3 eksen;
            public float hiz, genlik, boy, mola, gomme;
            public bool faz;
        }

        static Hareket Don(Vector3 eksen, float hiz) => new Hareket { tur = EsyaHareketi.Tur.Don, eksen = eksen, hiz = hiz };
        static Hareket Krank(EsyaHareketi.Tur tur, float hiz, float yaricap, float kol) => new Hareket { tur = tur, eksen = Vector3.forward, hiz = hiz, genlik = yaricap, boy = kol };
        static Hareket Salla(Vector3 eksen, float sure, float derece) => new Hareket { tur = EsyaHareketi.Tur.Salla, eksen = eksen, hiz = sure, genlik = derece, faz = true };
        static Hareket Yuz(float sure, float yukselme, float derece, float gomme = 0.1f) => new Hareket { tur = EsyaHareketi.Tur.Yuz, hiz = sure, genlik = yukselme, boy = derece, gomme = gomme, faz = true };
        static Hareket YanSon(float sure, float yananOran) => new Hareket { tur = EsyaHareketi.Tur.YanSon, hiz = sure, genlik = yananOran };

        static readonly Dictionary<string, Hareket> parcalar = new Dictionary<string, Hareket>
        {
            { "BuharMotoru01_Volan", Don(Vector3.forward, 110f) },
            { "BuharMotoru01_Kizak", Krank(EsyaHareketi.Tur.Kizak, 110f, 0.18f, 0.5f) },
            { "BuharMotoru01_Biyel", Krank(EsyaHareketi.Tur.Biyel, 110f, 0.18f, 0.5f) },
            { "DisliMakine01_Disli1", Don(Vector3.forward, 40f) },
            { "DisliMakine01_Disli2", Don(Vector3.forward, -55f) },
            { "DisliMakine01_Disli3", Don(Vector3.right, 50f) },
            { "SarmaMakinesi01_Carki", Don(Vector3.right, 35f) },
            { "BesikMakinesi01_Disli1", Don(Vector3.forward, 30f) },
            { "BesikMakinesi01_Disli2", Don(Vector3.forward, 30f) },
            { "BesikMakinesi01_Kol", Krank(EsyaHareketi.Tur.Daire, 30f, 0.3f, 0f) },
            { "BesikMakinesi01_Volan", Don(Vector3.forward, -89f) },
            { "KumandaPaneli01_Isik1", YanSon(1.3f, 0.5f) },
            { "KumandaPaneli01_Isik2", YanSon(2.6f, 0.7f) },
            { "KumandaPaneli01_Isik3", YanSon(5.2f, 0.85f) },
            { "KumandaPaneli01_Isik4", YanSon(1.9f, 0.4f) },
            { "KumandaPaneli01_Isik5", YanSon(3.4f, 0.55f) },
            { "KumandaPaneli01_Isik6", YanSon(0.9f, 0.3f) },
            // dünya
            { "CradleConveyor01_Yuk", new Hareket { tur = EsyaHareketi.Tur.Kay, eksen = Vector3.right, hiz = disBantHizi, boy = 6f } },
            { "DegirmenKanat01", Don(Vector3.forward, 24f) },
            { "Can", new Hareket { tur = EsyaHareketi.Tur.Salla, eksen = Vector3.forward, hiz = 2.4f, genlik = 14f, mola = 40f } },
            { "SallananSandalye01", Salla(Vector3.right, 3.2f, 4f) },
            { "TasFirin01_Ates", new Hareket { tur = EsyaHareketi.Tur.Alev, hiz = 0.9f, genlik = 0.22f, faz = true } },
            // The Daisy, avcı teknesi ve karadaki kayık sallanmaz
            { "BalikciTeknesi01", Yuz(4.6f, 0.05f, 2.4f) },
            { "BalikciTeknesi02", Yuz(4.2f, 0.05f, 2.6f) },
            { "Samandira01", Yuz(3.1f, 0.08f, 6f) },
            { "YelkenliKus01", Yuz(5.0f, 0.04f, 2.2f, 0f) },
            { "SandalKus01", Yuz(3.6f, 0.03f, 2.8f, 0f) },
            { "SandalKus02", Yuz(3.8f, 0.03f, 2.8f, 0f) },
            { "MavnaKus01", Yuz(5.6f, 0.03f, 1.4f, 0f) },
        };

        // Kucuk buhar: agiz x, y, z ve yaricap (modele gore, m); yukselme (m/sn), omur (sn)
        static readonly Dictionary<string, (Vector4 agiz, float yukselme, float omur)> buharlar = new Dictionary<string, (Vector4, float, float)>
        {
            { "Caydanlik01", (new Vector4(0.155f, 0.235f, 0f, 0.017f), 0.3f, 1.3f) },
            { "BuharKazani01", (new Vector4(0f, 6.05f, 0.25f, 0.07f), 1.3f, 1.9f) },
            { "BuharMotoru01", (new Vector4(-0.55f, 2.2f, -0.2f, 0.05f), 0.9f, 1.3f) },
        };
        const string dumanMateryali = "Duman.mat";
        const float buharGorusu = 45f;

        // Isikli parca (alev, yanan lamba): golgede de parlak durur
        const string isikMateryali = "Isikli";
        // Ipe asili bez: "_Bez" ile biten parca
        const string bezSonu = "_Bez", bezMateryali = "DunyaAsili.mat";
        const float disBantHizi = 0.9f;

        // Tasima bandi yuzeyi: "_Serit" ile biten parca. Materyal: ic mekan / dunya; besik makinesinde ve dis bantta lacivert-turuncu
        const string seritSonu = "_Serit";
        const string materyalKlasoru = "Assets/_Game/Materials/";

        // Uygulama
        public static int Uygula(GameObject nesne, bool icMekan)
        {
            int n = 0;
            foreach (MeshRenderer r in nesne.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (r.name.EndsWith(seritSonu, StringComparison.Ordinal)) r.sharedMaterial = BantMateryali(icMekan, r.name.StartsWith("BesikMakinesi", StringComparison.Ordinal), r.name.StartsWith("CradleConveyor", StringComparison.Ordinal));
                if (r.name.EndsWith(bezSonu, StringComparison.Ordinal)) r.sharedMaterial = AsiliBez();
                if (!parcalar.TryGetValue(r.name, out Hareket h)) continue;
                // yüzen eşya bütünüyle oynar: yelken ve çarpışma da birlikte gider
                GameObject oynayan = h.tur == EsyaHareketi.Tur.Yuz ? nesne : r.gameObject;
                EsyaHareketi e = oynayan.GetComponent<EsyaHareketi>();
                if (e == null) e = oynayan.AddComponent<EsyaHareketi>();
                e.tur = h.tur;
                e.eksen = h.eksen;
                e.hiz = h.hiz;
                e.genlik = h.genlik;
                e.boy = h.boy;
                e.yereGoreFaz = h.faz;
                e.mola = h.mola;
                e.gomme = h.gomme;
                if (h.tur == EsyaHareketi.Tur.Alev || h.tur == EsyaHareketi.Tur.YanSon) r.sharedMaterial = Isikli(icMekan);
                if (h.tur == EsyaHareketi.Tur.Alev || h.tur == EsyaHareketi.Tur.YanSon || h.tur == EsyaHareketi.Tur.Kay) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                n++;
            }
            Buhar(nesne);
            Bant(nesne, icMekan);
            return n;
        }

        // Üstünde durulan bant leyleği taşır (besik makinesinin bandı kapağın içindedir, taşımaz)
        static readonly HashSet<string> tasiyanlar = new HashSet<string> { "IcBant01", "CradleConveyor01" };
        const float icBantHizi = 0.45f;

        static void Bant(GameObject nesne, bool icMekan)
        {
            if (!tasiyanlar.Contains(nesne.name.Split(' ')[0])) return;
            TasiyanBant b = nesne.GetComponent<TasiyanBant>();
            if (b == null) b = nesne.AddComponent<TasiyanBant>();
            b.yon = Vector3.right;
            b.hiz = icMekan ? icBantHizi : disBantHizi;
        }

        // Modelin tamamı hareketliyse (değirmen kanadı) çarpışması da onunla döner; yoksa görünmez engel kalır
        public static void CarpismayiBagla(GameObject kok, string ad)
        {
            Transform parca = kok.transform.Find(ad), carpisma = kok.transform.Find(CarpismaUretici.kokAdi);
            if (parca != null && carpisma != null && parca.GetComponent<EsyaHareketi>() != null) carpisma.SetParent(parca, true);
        }

        // Buhar, baca dumaninin kucugudur
        static void Buhar(GameObject nesne)
        {
            string ad = nesne.name.Split(' ')[0];
            if (!buharlar.TryGetValue(ad, out var b)) return;
            BacaDumani d = nesne.GetComponent<BacaDumani>();
            if (d == null) d = nesne.AddComponent<BacaDumani>();
            d.bacalar = new[] { b.agiz };
            d.malzeme = AssetDatabase.LoadAssetAtPath<Material>(materyalKlasoru + dumanMateryali);
            d.yukselme = b.yukselme;
            d.omur = new Vector2(b.omur * 0.7f, b.omur * 1.2f);
            d.siklik = 6f;
            d.ruzgar = Vector3.zero;
            d.gorusMesafesi = buharGorusu;
        }

        // Materyaller: yoksa asil materyalden uretilir
        static Material Uret(string ad, string asil, Action<Material> ayar)
        {
            string yol = materyalKlasoru + ad;
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m != null) return m;
            m = new Material(AssetDatabase.LoadAssetAtPath<Material>(materyalKlasoru + asil));
            ayar(m);
            AssetDatabase.CreateAsset(m, yol);
            return m;
        }

        static Material AsiliBez() => Uret(bezMateryali, "Dunya.mat", m => { m.SetFloat("_Asili", 1f); m.EnableKeyword("_ASILI"); });

        // Bitki: govdesi yerinde, ustu ruzgarda cok hafif sallanir (YerlesimPrefabKurucu verir)
        public static Material Bitki() => Uret("DunyaBitki.mat", "Dunya.mat", m => { m.SetFloat("_Bitki", 1f); m.EnableKeyword("_BITKI"); });

        static Material Isikli(bool icMekan) => Uret(isikMateryali + (icMekan ? "Ic.mat" : ".mat"), icMekan ? "IcMekan.mat" : "Dunya.mat", m =>
        {
            float g = icMekan ? 1.9f : 2.6f;
            m.SetColor("_BaseColor", new Color(g, g, g));
            m.SetColor("_GolgeRengi", Color.white);
        });

        static Material BantMateryali(bool icMekan, bool renkli, bool dis)
        {
            string ad = "Bant" + (icMekan ? "Ic" : dis ? "Dis" : "") + (renkli ? "Renkli" : "") + ".mat";
            return Uret(ad, icMekan ? "IcMekan.mat" : "Dunya.mat", m =>
            {
                m.SetFloat("_Bant", 1f);
                m.EnableKeyword("_BANT");
                if (dis) { m.SetFloat("_BantHiz", disBantHizi); m.SetFloat("_BantBoy", 3f); }
                if (!renkli && !dis) return;
                m.SetColor("_BantRenk1", new Color(0.93f, 0.47f, 0.13f));
                m.SetColor("_BantRenk2", new Color(0.15f, 0.18f, 0.38f));
            });
        }
    }
}
