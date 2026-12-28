using UnityEngine;

// Görev 3'ün gizlice izlenen kuryesi: sabit hızla yolunda uçar, arada durup arkasına bakar. Önce işaret verir, sonra ardındaki koni açılır.
// Dibine girince ya da konide görünür kalınca gösterge dolar; kayanın, adanın arkasındaki görülmez. Yolun sonunda konar.
public class TakipKurye : MonoBehaviour
{
    // Ayarlar (GorevYonetici verir)
    public Vector3[] yol;
    public Material huzmeMalzemesi;
    [Tooltip("Uçuş hızı (m/s); süzülen leylek yetişir.")]
    public float hiz = 13.5f;
    [Tooltip("İki bakış arası (sn), bakıştan önceki işaret ve bakış süresi (sn).")]
    public Vector2 bakisArasi = new Vector2(15f, 22f);
    public float isaretSuresi = 2.5f, bakisSuresi = 3.2f;
    [Tooltip("Bu kadar yakındaki her zaman fark edilir (m).")]
    public float yakin = 25f;
    [Tooltip("Bakışın yarı açısı (derece) ve uzaklığı (m).")]
    public float gorusAcisi = 55f, gorusUzakligi = 120f;
    [Tooltip("Göstergenin dolma süresi: dibinde ve koninin içinde (sn).")]
    public float yakinDolma = 1.5f, gorusDolma = 2.5f;

    [Tooltip("Doluyken yolun başında daire çizer; görev Storky havalanınca bırakır.")]
    public bool bekle;
    [System.NonSerialized] public float hizCarpani = 1f;       // Storky çarpınca kurye onu bekler

    // Durum
    public bool Kondu { get; private set; }
    public float Uzaklik { get; private set; }
    public float Gosterge { get; private set; }
    public bool Isaret { get; private set; }        // birazdan bakacak
    public bool Bakiyor { get; private set; }
    static readonly int idUyari = Shader.PropertyToID("_Uyari"), idGuc = Shader.PropertyToID("_Guc");
    LeylekHareket leylek;
    LeylekNpc npc;
    Transform koni;
    MeshRenderer koniCizici;
    MaterialPropertyBlock degerler;
    Mesh orgu;
    float u, sayac, yatma, donus, daire, daireAgirlik;

    void Start()
    {
        leylek = FindAnyObjectByType<LeylekHareket>();
        npc = GetComponent<LeylekNpc>();
        npc.UcanYap();
        npc.gorunmeMesafesi = 900f;
        npc.TavirDegistir(LeylekNpc.Tavir.Ucus);
        transform.position = yol[0];
        sayac = bakisArasi.x;
        degerler = new MaterialPropertyBlock();
        orgu = AvciHatti.KoniKur();
        var g = new GameObject("Bakis", typeof(MeshFilter), typeof(MeshRenderer));
        koni = g.transform;
        koni.SetParent(transform.parent, false);
        float r = Mathf.Tan(gorusAcisi * Mathf.Deg2Rad) * gorusUzakligi * 0.62f;
        koni.localScale = new Vector3(r, r * 0.35f, gorusUzakligi * 0.62f);
        g.GetComponent<MeshFilter>().sharedMesh = orgu;
        koniCizici = g.GetComponent<MeshRenderer>();
        koniCizici.sharedMaterial = huzmeMalzemesi;
        koniCizici.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        koniCizici.enabled = false;
    }

    void OnDestroy()
    {
        if (koni != null) Destroy(koni.gameObject);
        Destroy(orgu);
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;
        Vector3 kus = leylek.Merkez, bas = transform.position + Vector3.up * 0.8f;
        Uzaklik = Vector3.Distance(kus, bas);
        if (!Kondu) Uc(dt);

        // Bakış sırası: işaret, bakış, ara. Beklerken ve konunca bakmaz
        sayac -= dt;
        Isaret = !Kondu && sayac < isaretSuresi && sayac > 0f;
        Bakiyor = !Kondu && sayac <= 0f && sayac > -bakisSuresi;
        if (sayac <= -bakisSuresi) sayac = Random.Range(bakisArasi.x, bakisArasi.y);
        donus = Mathf.MoveTowards(donus, Isaret && sayac < 1f || Bakiyor ? 1f : 0f, dt * 2f);

        // Görür mü
        bool dibinde = Uzaklik < yakin, gordu = false;
        if (Bakiyor && !dibinde && Uzaklik < gorusUzakligi)
        {
            Vector3 d = kus - bas;
            gordu = Vector3.Angle(-transform.forward, new Vector3(d.x, d.y * 0.6f, d.z)) < gorusAcisi
                    && !Physics.Raycast(bas, d.normalized, d.magnitude - 1.5f, leylek.carpismaKatmanlari, QueryTriggerInteraction.Ignore);
        }
        if (bekle || leylek.AnlikDurum == LeylekHareket.Durum.Kapaklanma) dibinde = gordu = false;
        Gosterge = Mathf.Clamp01(Gosterge + (dibinde ? dt / yakinDolma : gordu ? dt / gorusDolma : -dt * 0.22f));

        koniCizici.enabled = Isaret || Bakiyor;
        if (!koniCizici.enabled) return;
        koni.SetPositionAndRotation(bas, Quaternion.LookRotation(-transform.forward));
        degerler.SetFloat(idGuc, Bakiyor ? 0.55f : 0.10f + 0.08f * Mathf.Sin(Time.time * 14f));
        degerler.SetFloat(idUyari, gordu ? 1f : 0f);
        koniCizici.SetPropertyBlock(degerler);
    }

    // Göstergeyi sıfırlar (yeniden denemede)
    public void Unut() => Gosterge = 0f;

    const float daireYaricapi = 20f;
    Vector3 DaireYeri() => yol[0] + Quaternion.Euler(0f, daire, 0f) * Vector3.forward * daireYaricapi;

    void Uc(float dt)
    {
        daireAgirlik = bekle ? 1f : Mathf.MoveTowards(daireAgirlik, 0f, dt / 2f);
        if (daireAgirlik > 0f)
        {
            daire += hiz / daireYaricapi * Mathf.Rad2Deg * dt;
            if (bekle)
            {
                sayac = bakisArasi.x;
                transform.SetPositionAndRotation(DaireYeri(), Quaternion.Euler(0f, daire + 90f, 0f) * Quaternion.AngleAxis(-28f, Vector3.forward));
                return;
            }
        }
        float h = u > yol.Length - 2f ? Mathf.Min(hiz, 10f) : hiz;
        Vector3 p = RakipUcus.YolNoktasi(yol, u), d = RakipUcus.YolNoktasi(yol, u + 0.01f) - p;
        u += h * hizCarpani * dt / Mathf.Max(1f, d.magnitude * 100f);
        if (u >= yol.Length - 1f)
        {
            Kondu = true;
            transform.SetPositionAndRotation(yol[yol.Length - 1], Quaternion.Euler(0f, transform.eulerAngles.y, 0f));
            npc.TavirDegistir(LeylekNpc.Tavir.Bekleme);
            return;
        }
        p = RakipUcus.YolNoktasi(yol, u);
        Vector3 ileri = RakipUcus.YolNoktasi(yol, u + 0.02f) - p, sonra = RakipUcus.YolNoktasi(yol, u + 0.12f) - RakipUcus.YolNoktasi(yol, u + 0.1f);
        float don = Vector3.SignedAngle(new Vector3(ileri.x, 0f, ileri.z), new Vector3(sonra.x, 0f, sonra.z), Vector3.up);
        // Bakarken yan yatar, başını arkaya çevirir gibi durur
        yatma = Mathf.Lerp(yatma, Mathf.Clamp(-don * 2.2f, -42f, 42f) + donus * 55f, 1f - Mathf.Exp(-4f * dt));
        Quaternion yon = Quaternion.LookRotation(ileri) * Quaternion.AngleAxis(yatma, Vector3.forward);
        if (daireAgirlik > 0f)
        {
            float k = Mathf.SmoothStep(0f, 1f, daireAgirlik);
            p = Vector3.Lerp(p, DaireYeri(), k);
            yon = Quaternion.Slerp(yon, transform.rotation, k);
        }
        transform.SetPositionAndRotation(p, yon);
    }
}
