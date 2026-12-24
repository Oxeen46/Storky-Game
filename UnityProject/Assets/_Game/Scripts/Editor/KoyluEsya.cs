using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Storky.Editor
{
    // Kisilerin elindeki esyalar (KoyluKurucu prefab kurarken cagirir). Yerler kisinin T durusunda, koke gore metredir;
    // eller esyayi oyunda ElAyak ile tutar.
    public static class KoyluEsya
    {
        const string modelKlasoru = "Assets/_Game/Models/Dekor/";

        class Is
        {
            public string model, bag = "";                 // bag: esyanin bagli oldugu kemik ("" kok)
            public Vector3 yer, don;
            public float olcek = 1f;
            public ElAyak.EsyaYeri tur;
            public (Vector3 yer, Quaternion don)? sag, sol;   // esyanin kendi ekseninde tutma yerleri
            public bool tamYon, misina;
            public Vector3 durus, salinim, vurus;
            public float sure = 3f, vurusSuresi = 0.5f, agiz;
            public (string model, Vector3 yer, Vector3 don, float olcek)[] ekler = new (string, Vector3, Vector3, float)[0];
        }

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Quaternion E(float x, float y, float z) => Quaternion.Euler(x, y, z);

        static readonly Dictionary<string, Is> isler = new Dictionary<string, Is>
        {
            ["Supuren01"] = new Is { model = "Supurge01", tur = ElAyak.EsyaYeri.Supurge, sag = (V(0, 0.72f, 0), E(0, 0, 0)), sol = (V(0, 1.10f, 0), E(0, 0, 0)) },
            ["Sulayan01"] = new Is { model = "SulamaKabi01", tur = ElAyak.EsyaYeri.SagElde, sag = (V(0, 0.455f, -0.05f), Quaternion.LookRotation(Vector3.left, Vector3.forward)), tamYon = true, durus = V(16, 0, 0), salinim = V(9, 0, 0), sure = 4f },
            ["Mandolinci01"] = new Is
            {
                model = "Mandolin02", bag = "Gogus", yer = V(0.13f, 0.90f, 0.20f), don = V(0, 0, 58), sag = (V(0.02f, 0.17f, 0.075f), E(0, 0, 90)), sol = (V(0, 0.56f, 0.02f), E(0, 0, 0)),
                vurus = V(0, 0.045f, 0), vurusSuresi = 0.42f
            },
            ["Balikci01"] = new Is
            {
                model = "Olta01", yer = V(0.10f, 0.60f, 0.20f), don = V(56, -6, 0), sag = (V(0, 0, 0), E(0, 0, 0)), sol = (V(0, 0.26f, 0), E(0, 0, 0)), salinim = V(1.4f, 0.8f, 0), sure = 5f, misina = true
            },
            ["OltaciCocuk01"] = new Is
            {
                model = "Olta01", yer = V(0.07f, 0.42f, 0.15f), don = V(52, 5, 0), olcek = 0.74f, sag = (V(0, 0, 0), E(0, 0, 0)), sol = (V(0, 0.25f, 0), E(0, 0, 0)), salinim = V(1.8f, 1.2f, 0), sure = 3.7f, misina = true
            },
            ["AgOnaran01"] = new Is
            {
                model = "KucakAgi01", sag = (V(0.16f, 0.80f, 0.28f), E(0, 0, 70)), sol = (V(-0.20f, 0.79f, 0.28f), E(0, 0, 90)), vurus = V(0.03f, 0.05f, 0.02f), vurusSuresi = 1.7f
            },
            ["Bianchi01"] = new Is
            {
                model = "Tepsi01", bag = "Gogus", yer = V(0.40f, 1.24f, 0.16f), sag = (V(0, 0, 0), E(-90, 90, 0)), tamYon = true, salinim = V(1.2f, 0, 1.5f), sure = 4.5f
            },
            ["KafeMusterisi01"] = new Is { model = "Fincan01", tur = ElAyak.EsyaYeri.SagElde, sag = (V(0, 0, 0), E(0, 0, 0)), agiz = 38f },
            ["KafeMusterisi03"] = new Is { model = "Fincan01", tur = ElAyak.EsyaYeri.SagElde, sag = (V(0, 0, 0), E(0, 0, 0)), agiz = 38f },
            ["Capa"] = new Is { model = "Capa01", tur = ElAyak.EsyaYeri.Capa, sag = (V(0, 0.62f, 0), E(0, 0, 0)), sol = (V(0, 1.0f, 0), E(0, 0, 0)) },
            ["PipKuzen01"] = new Is { model = "Tuba01", bag = "Omurga", yer = V(-0.02f, 0.16f, 0.17f), don = V(0, 12, -4), olcek = 0.42f },
        };

        // Kalabalikta kimin elinde ne var: Kaynak/Dunya/InsanKalabalik.json (InsanKalabalik.py yazar)
        static Dictionary<string, string> kalabalik;
        static string IsAdi(string kisi)
        {
            if (kalabalik == null)
                kalabalik = Newtonsoft.Json.Linq.JArray.Parse(System.IO.File.ReadAllText(System.IO.Path.Combine(Application.dataPath, "../../Kaynak/Dunya/InsanKalabalik.json")))
                    .Where(k => k["esya"] != null).ToDictionary(k => (string)k["ad"], k => (string)k["esya"]);
            return kalabalik.TryGetValue(kisi, out string i) ? i : kisi;
        }

        public static void Tak(GameObject kisi)
        {
            foreach (var eski in kisi.GetComponentsInChildren<Transform>(true).Where(t => t != null && t.name.StartsWith("Esya:")).ToArray())
                if (eski != null) Object.DestroyImmediate(eski.gameObject);
            if (!isler.TryGetValue(IsAdi(kisi.name), out Is i))
            {
                if (kisi.TryGetComponent(out OltaIpi artikIp)) Object.DestroyImmediate(artikIp);
                if (kisi.TryGetComponent(out ElAyak artik)) Object.DestroyImmediate(artik);
                return;
            }
            Transform kok = kisi.transform;
            Transform bag = i.bag == "" ? kok : kisi.GetComponentsInChildren<Transform>(true).First(t => t.name == i.bag);
            Transform esya = Koy(i.model, kok, bag, i.yer, i.don, i.olcek);
            foreach (var e in i.ekler) Koy(e.model, kok, bag, e.yer, e.don, e.olcek);

            var el = kisi.TryGetComponent(out ElAyak ea) ? ea : kisi.AddComponent<ElAyak>();
            el.esya = esya;
            el.yer = i.tur;
            el.sagTutma = Tutma(esya, "Sag", i.sag);
            el.solTutma = Tutma(esya, "Sol", i.sol);
            el.tamYon = i.tamYon;
            el.durus = i.durus;
            el.salinim = i.salinim;
            el.salinimSuresi = i.sure;
            el.vurus = i.vurus;
            el.vurusSuresi = i.vurusSuresi;
            el.agizaEgim = i.agiz;

            if (!i.misina) return;
            var ip = kisi.TryGetComponent(out OltaIpi oi) ? oi : kisi.AddComponent<OltaIpi>();
            ip.olta = esya;
            ip.misina = Koy("Misina01", kok, kok, Vector3.zero, Vector3.zero, 1f);
            ip.mantar = Koy("OltaMantari01", kok, kok, Vector3.zero, Vector3.zero, 1.6f);
        }

        // Esya once koke gore yerlesir, sonra kemige baglanir
        static Transform Koy(string model, Transform kok, Transform bag, Vector3 yer, Vector3 don, float olcek)
        {
            var kaynak = AssetDatabase.LoadAssetAtPath<GameObject>(modelKlasoru + model + ".fbx");
            if (kaynak == null) throw new System.Exception("Esya modeli yok: " + model);
            var g = (GameObject)PrefabUtility.InstantiatePrefab(kaynak, kok);
            g.name = "Esya:" + model;
            g.transform.localPosition = yer;
            g.transform.localRotation = Quaternion.Euler(don);
            g.transform.localScale = Vector3.one * olcek;
            if (bag != kok) g.transform.SetParent(bag, true);
            return g.transform;
        }

        static Transform Tutma(Transform esya, string ad, (Vector3 yer, Quaternion don)? t)
        {
            if (t == null) return null;
            var g = new GameObject("Tutma_" + ad).transform;
            g.SetParent(esya, false);
            g.localPosition = t.Value.yer;
            g.localRotation = t.Value.don;
            return g;
        }
    }
}
