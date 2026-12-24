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
            public float hiz, genlik, boy;
            public bool faz;
        }

        static Hareket Don(Vector3 eksen, float hiz) => new Hareket { tur = EsyaHareketi.Tur.Don, eksen = eksen, hiz = hiz };
        static Hareket Krank(EsyaHareketi.Tur tur, float hiz, float yaricap, float kol) => new Hareket { tur = tur, eksen = Vector3.forward, hiz = hiz, genlik = yaricap, boy = kol };
        static Hareket Salla(Vector3 eksen, float sure, float derece) => new Hareket { tur = EsyaHareketi.Tur.Salla, eksen = eksen, hiz = sure, genlik = derece, faz = true };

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
        };

        // Tasima bandi yuzeyi: "_Serit" ile biten parca. Materyal: ic mekan / dunya; besik makinesinde lacivert-turuncu
        const string seritSonu = "_Serit";
        const string materyalKlasoru = "Assets/_Game/Materials/";

        // Uygulama
        public static int Uygula(GameObject nesne, bool icMekan)
        {
            int n = 0;
            foreach (MeshRenderer r in nesne.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (r.name.EndsWith(seritSonu, StringComparison.Ordinal)) r.sharedMaterial = BantMateryali(icMekan, r.name.StartsWith("BesikMakinesi", StringComparison.Ordinal));
                if (!parcalar.TryGetValue(r.name, out Hareket h)) continue;
                EsyaHareketi e = r.GetComponent<EsyaHareketi>();
                if (e == null) e = r.gameObject.AddComponent<EsyaHareketi>();
                e.tur = h.tur;
                e.eksen = h.eksen;
                e.hiz = h.hiz;
                e.genlik = h.genlik;
                e.boy = h.boy;
                e.yereGoreFaz = h.faz;
                n++;
            }
            return n;
        }

        static Material BantMateryali(bool icMekan, bool renkli)
        {
            string yol = materyalKlasoru + (icMekan ? "BantIc" : "Bant") + (renkli ? "Renkli" : "") + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m != null) return m;
            m = new Material(AssetDatabase.LoadAssetAtPath<Material>(materyalKlasoru + (icMekan ? "IcMekan.mat" : "Dunya.mat")));
            m.SetFloat("_Bant", 1f);
            m.EnableKeyword("_BANT");
            if (renkli)
            {
                m.SetColor("_BantRenk1", new Color(0.93f, 0.47f, 0.13f));
                m.SetColor("_BantRenk2", new Color(0.15f, 0.18f, 0.38f));
            }
            AssetDatabase.CreateAsset(m, yol);
            return m;
        }
    }
}
