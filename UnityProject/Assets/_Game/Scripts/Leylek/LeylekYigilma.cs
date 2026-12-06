using System.Collections.Generic;
using UnityEngine;

// Kapaklanmada fizikle yığılma (ragdoll; Safa, Oturum 17). Takladan sonra yere değince Animator kapanır ve
// iskeleti fizik devralır: gövde, boyun, baş, bacaklar ve kanatlar kendi ağırlıklarıyla yere yığılır.
// Fizik bileşenleri (Rigidbody, Joint, Collider) yalnızca yığılma sürerken vardır: Ac() kurar, Kapat() siler
// ve bütün kemikleri dinlenme pozuna döndürür; normal oyunda kemiklerde fizik yoktur.
public class LeylekYigilma
{
    // Parça tanımları: kemik, bağlı olduğu gövde kemiği, kapsül boyu ve yarıçapı (m), kütle (kg),
    // eklem sınırları (derece): burgu (kemik ekseni çevresinde ±), salınım 1 ve 2
    struct Parca
    {
        public string kemik, ebeveyn;
        public float boy, yaricap, kutle, burgu, salinim1, salinim2;

        public Parca(string kemik, string ebeveyn, float boy, float yaricap, float kutle, float burgu, float salinim1, float salinim2)
        {
            this.kemik = kemik; this.ebeveyn = ebeveyn; this.boy = boy; this.yaricap = yaricap;
            this.kutle = kutle; this.burgu = burgu; this.salinim1 = salinim1; this.salinim2 = salinim2;
        }
    }

    static readonly Parca[] parcalar =
    {
        new Parca("Boyun1", "Kalca", 0.07f, 0.035f, 0.10f, 15f, 35f, 35f),
        new Parca("Boyun2", "Boyun1", 0.06f, 0.032f, 0.08f, 15f, 35f, 35f),
        new Parca("Boyun3", "Boyun2", 0.055f, 0.03f, 0.07f, 15f, 35f, 35f),
        new Parca("Incik_R", "Kalca", 0.19f, 0.022f, 0.08f, 15f, 60f, 40f),
        new Parca("Incik_L", "Kalca", 0.19f, 0.022f, 0.08f, 15f, 60f, 40f),
        new Parca("Tarsus_R", "Incik_R", 0.20f, 0.018f, 0.06f, 10f, 70f, 20f),
        new Parca("Tarsus_L", "Incik_L", 0.20f, 0.018f, 0.06f, 10f, 70f, 20f),
        new Parca("UstKol_R", "Kalca", 0.22f, 0.045f, 0.08f, 20f, 60f, 60f),
        new Parca("UstKol_L", "Kalca", 0.22f, 0.045f, 0.08f, 20f, 60f, 60f),
        new Parca("OnKol_R", "UstKol_R", 0.25f, 0.045f, 0.06f, 15f, 60f, 30f),
        new Parca("OnKol_L", "UstKol_L", 0.25f, 0.045f, 0.06f, 15f, 60f, 30f),
        new Parca("El_R", "OnKol_R", 0.35f, 0.04f, 0.05f, 15f, 40f, 30f),
        new Parca("El_L", "OnKol_L", 0.35f, 0.04f, 0.05f, 15f, 40f, 30f),
    };

    // Gövde (Kalca): model uzayında gövde yumurtasının merkezi ve ölçüsü
    static readonly Vector3 govdeMerkezi = new Vector3(0f, 0.6f, 0.02f);
    const float govdeYaricap = 0.13f, govdeBoy = 0.46f, govdeKutle = 2f;
    const float basKutle = 0.15f;
    const int katman = 2;   // Ignore Raycast

    // Model
    readonly Transform modelKok, pivot;
    readonly Animator anim;
    readonly float merkezYuksekligi;
    readonly Dictionary<string, Transform> kemikler = new Dictionary<string, Transform>();

    // Dinlenme pozu (Awake'te kaydedilir; ışınlanınca iskelet buna döner)
    readonly List<Transform> tumKemikler = new List<Transform>();
    readonly Vector3[] restKonum, restOlcek;
    readonly Quaternion[] restDonme;
    readonly Vector3 kokOlcek;

    // Fizik parçaları (yalnızca yığılma sürerken vardır)
    readonly List<Rigidbody> govdeler = new List<Rigidbody>();
    readonly List<Collider> carpisicilar = new List<Collider>();
    readonly List<Joint> eklemler = new List<Joint>();
    readonly Dictionary<GameObject, int> eskiKatmanlar = new Dictionary<GameObject, int>();

    public bool Acik { get; private set; }

    // Kurulum: model dinlenme pozundayken (Awake) çağrılır; yalnızca dinlenme pozunu kaydeder
    public LeylekYigilma(Transform modelKok, Transform pivot, Animator anim, float merkezYuksekligi)
    {
        this.modelKok = modelKok;
        this.pivot = pivot;
        this.anim = anim;
        this.merkezYuksekligi = merkezYuksekligi;

        kokOlcek = modelKok.localScale;
        foreach (var t in modelKok.GetComponentsInChildren<Transform>(true))
        {
            kemikler[t.name] = t;
            if (t != modelKok) tumKemikler.Add(t);
        }
        int n = tumKemikler.Count;
        restKonum = new Vector3[n];
        restDonme = new Quaternion[n];
        restOlcek = new Vector3[n];
        for (int i = 0; i < n; i++)
        {
            restKonum[i] = tumKemikler[i].localPosition;
            restDonme[i] = tumKemikler[i].localRotation;
            restOlcek[i] = tumKemikler[i].localScale;
        }
    }

    // Fizik devralır: hız ve dönüş taklanın son anından gelir
    public void Ac(Vector3 hiz, Vector3 acisalHiz, Vector3 donmeMerkezi)
    {
        if (Acik) return;
        int n = tumKemikler.Count;

        // Eklemler dinlenme pozuna göre kurulur: anlık animasyon pozunu sakla, dinlenme pozunda kur, geri koy
        var animKonum = new Vector3[n];
        var animDonme = new Quaternion[n];
        var animOlcek = new Vector3[n];
        for (int i = 0; i < n; i++)
        {
            animKonum[i] = tumKemikler[i].localPosition;
            animDonme[i] = tumKemikler[i].localRotation;
            animOlcek[i] = tumKemikler[i].localScale;
            tumKemikler[i].localPosition = restKonum[i];
            tumKemikler[i].localRotation = restDonme[i];
            tumKemikler[i].localScale = restOlcek[i];
        }
        Kur();
        for (int i = 0; i < n; i++)
        {
            tumKemikler[i].localPosition = animKonum[i];
            tumKemikler[i].localRotation = animDonme[i];
            tumKemikler[i].localScale = animOlcek[i];
        }

        anim.keepAnimatorStateOnDisable = true;   // kapanırken pozu dinlenme pozuna sıfırlamasın
        anim.enabled = false;
        modelKok.SetParent(null, true);
        Physics.SyncTransforms();

        foreach (var c in carpisicilar) c.enabled = true;
        for (int i = 0; i < carpisicilar.Count; i++)
            for (int j = i + 1; j < carpisicilar.Count; j++)
                Physics.IgnoreCollision(carpisicilar[i], carpisicilar[j], true);
        foreach (var rb in govdeler)
        {
            rb.isKinematic = false;
            rb.linearVelocity = hiz + Vector3.Cross(acisalHiz, rb.worldCenterOfMass - donmeMerkezi);
            rb.angularVelocity = acisalHiz;
        }
        Acik = true;
    }

    // Animasyona dönüş (ışınlanınca): fizik parçaları silinir, iskelet dinlenme pozuna döner
    public void Kapat()
    {
        if (!Acik) return;

        // Önce eklemler, sonra gövdeler, sonra çarpıştırıcılar silinir
        foreach (var e in eklemler) if (e) Object.DestroyImmediate(e);
        foreach (var rb in govdeler) if (rb) Object.DestroyImmediate(rb);
        foreach (var c in carpisicilar) if (c) Object.DestroyImmediate(c);
        eklemler.Clear();
        govdeler.Clear();
        carpisicilar.Clear();
        foreach (var kv in eskiKatmanlar) if (kv.Key) kv.Key.layer = kv.Value;
        eskiKatmanlar.Clear();

        modelKok.SetParent(pivot, false);
        modelKok.localPosition = new Vector3(0f, -merkezYuksekligi, 0f);
        modelKok.localRotation = Quaternion.identity;
        modelKok.localScale = kokOlcek;
        for (int i = 0; i < tumKemikler.Count; i++)
        {
            tumKemikler[i].localPosition = restKonum[i];
            tumKemikler[i].localRotation = restDonme[i];
            tumKemikler[i].localScale = restOlcek[i];
        }
        Physics.SyncTransforms();

        anim.enabled = true;
        anim.Rebind();
        Acik = false;
    }

    // Fizik parçalarını kurar (hepsi kinematik ve kapalı başlar)
    void Kur()
    {
        var kemikGovdesi = new Dictionary<string, Rigidbody>();

        // Gövde
        Transform kalca = kemikler["Kalca"];
        var kc = Kapsul(kalca, 0f, govdeYaricap);
        kc.center = kalca.InverseTransformPoint(modelKok.TransformPoint(govdeMerkezi));
        kc.height = govdeBoy;
        kemikGovdesi["Kalca"] = Govde(kalca, govdeKutle);

        // Boyun, bacaklar, kanatlar
        foreach (var p in parcalar)
        {
            Transform k = kemikler[p.kemik];
            Kapsul(k, p.boy, p.yaricap);
            var rb = Govde(k, p.kutle);
            kemikGovdesi[p.kemik] = rb;
            Eklem(k, kemikGovdesi[p.ebeveyn], p.burgu, p.salinim1, p.salinim2);
        }

        // Baş ve gaga (gaga başın parçası)
        Transform bas = kemikler["Bas"];
        Kure(bas, new Vector3(0f, 0.065f, 0f), 0.065f);
        Govde(bas, basKutle);
        Eklem(bas, kemikGovdesi["Boyun3"], 20f, 30f, 30f);
        Kapsul(kemikler["GagaUst"], 0.17f, 0.016f);

        // Ayak parmakları tarsusun parçası
        Kapsul(kemikler["Parmak_R"], 0.075f, 0.012f);
        Kapsul(kemikler["Parmak_L"], 0.075f, 0.012f);
    }

    // Yardımcılar
    void KatmanAyarla(GameObject g)
    {
        if (!eskiKatmanlar.ContainsKey(g)) eskiKatmanlar[g] = g.layer;
        g.layer = katman;
    }

    CapsuleCollider Kapsul(Transform k, float boy, float r)
    {
        KatmanAyarla(k.gameObject);
        var c = k.gameObject.AddComponent<CapsuleCollider>();
        c.direction = 1;   // kemik kendi Y ekseni boyunca uzanır
        c.radius = r;
        c.height = boy + 2f * r;
        c.center = new Vector3(0f, boy * 0.5f, 0f);
        c.enabled = false;
        carpisicilar.Add(c);
        return c;
    }

    SphereCollider Kure(Transform k, Vector3 merkez, float r)
    {
        KatmanAyarla(k.gameObject);
        var c = k.gameObject.AddComponent<SphereCollider>();
        c.center = merkez;
        c.radius = r;
        c.enabled = false;
        carpisicilar.Add(c);
        return c;
    }

    Rigidbody Govde(Transform k, float kutle)
    {
        var rb = k.gameObject.AddComponent<Rigidbody>();
        rb.mass = kutle;
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        rb.solverIterations = 12;
        rb.linearDamping = 0.05f;
        rb.angularDamping = 0.4f;
        govdeler.Add(rb);
        return rb;
    }

    void Eklem(Transform k, Rigidbody ebeveyn, float burgu, float salinim1, float salinim2)
    {
        var j = k.gameObject.AddComponent<CharacterJoint>();
        j.connectedBody = ebeveyn;
        j.axis = Vector3.up;
        j.swingAxis = Vector3.right;
        j.lowTwistLimit = new SoftJointLimit { limit = -burgu };
        j.highTwistLimit = new SoftJointLimit { limit = burgu };
        j.swing1Limit = new SoftJointLimit { limit = salinim1 };
        j.swing2Limit = new SoftJointLimit { limit = salinim2 };
        j.enableProjection = true;
        eklemler.Add(j);
    }
}