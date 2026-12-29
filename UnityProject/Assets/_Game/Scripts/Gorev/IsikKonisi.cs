using UnityEngine;

// Yerdeki Storky'yi arayan ışık: uyanan pencere (Görev 7) ya da annenin feneri (Görev 4). Sahibi yeri, yönü ve açık olup olmadığını verir.
// Işığın yere düştüğü alanda görünen Storky göstergeyi doldurur.
public class IsikKonisi : MonoBehaviour
{
    // Ayarlar
    public Material huzmeMalzemesi;
    [Tooltip("Işığın yere düştüğü alanın yarıçapı (m).")]
    public float yaricap = 4.5f;

    // Durum
    [System.NonSerialized] public bool acik;
    [System.NonSerialized] public Vector3 hedef;        // ışığın yerde baktığı nokta
    public bool Goruyor { get; private set; }
    static readonly int idUyari = Shader.PropertyToID("_Uyari"), idGuc = Shader.PropertyToID("_Guc");
    LeylekHareket leylek;
    Transform koni;
    MeshRenderer cizici;
    MaterialPropertyBlock degerler;
    Mesh orgu;
    GeceLambasi lamba;
    float guc;
    bool sesliAcik;

    public static IsikKonisi Kur(Transform ust, Vector3 yer, Vector3 hedef, float yaricap, Material malzeme)
    {
        var k = new GameObject("IsikKonisi").AddComponent<IsikKonisi>();
        k.transform.SetParent(ust, false);
        k.transform.position = yer;
        k.hedef = hedef;
        k.yaricap = yaricap;
        k.huzmeMalzemesi = malzeme;
        return k;
    }

    void Start()
    {
        leylek = FindAnyObjectByType<LeylekHareket>();
        degerler = new MaterialPropertyBlock();
        orgu = AvciHatti.KoniKur();
        var g = new GameObject("Huzme", typeof(MeshFilter), typeof(MeshRenderer));
        koni = g.transform;
        koni.SetParent(transform, false);
        g.GetComponent<MeshFilter>().sharedMesh = orgu;
        cizici = g.GetComponent<MeshRenderer>();
        cizici.sharedMaterial = huzmeMalzemesi;
        cizici.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        cizici.enabled = false;
        lamba = new GameObject("Lamba").AddComponent<GeceLambasi>();
        lamba.transform.SetParent(transform, false);
        lamba.gameObject.SetActive(false);
    }

    void OnDestroy() => Destroy(orgu);

    void LateUpdate()
    {
        if (acik != sesliAcik)
        {
            sesliAcik = acik;
            SesCalar.CalYer(SesAdi.IsikAc, transform.position, 45f, perde: acik ? 1f : 0.85f);
        }
        guc = Mathf.MoveTowards(guc, acik ? 1f : 0f, Time.deltaTime * 4f);
        bool gorunur = guc > 0f;
        if (cizici.enabled != gorunur) { cizici.enabled = gorunur; lamba.gameObject.SetActive(gorunur); }
        Goruyor = false;
        if (!gorunur) return;
        Vector3 d = hedef - transform.position;
        koni.rotation = Quaternion.LookRotation(d);
        koni.localScale = new Vector3(yaricap, yaricap, d.magnitude);
        lamba.transform.position = hedef + Vector3.up * 1.6f;
        lamba.menzil = yaricap * 1.9f;
        lamba.guc = 1.7f * guc;
        Vector3 s = leylek.transform.position - hedef;
        Goruyor = acik && guc > 0.6f && new Vector2(s.x, s.z).magnitude < yaricap && Mathf.Abs(s.y) < 5f;
        degerler.SetFloat(idGuc, 0.6f * guc);
        degerler.SetFloat(idUyari, Goruyor ? 1f : 0f);
        cizici.SetPropertyBlock(degerler);
    }
}
