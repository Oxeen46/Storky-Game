using UnityEngine;

// Görev 3'ün gizlice izlenen kuryesi: sabit hızla yolunda uçar, arada arkasını fenerle tarar. Önce feneri titrer, sonra dar bir huzme
// arkasında bir yandan öbür yana gider (Safa, Oturum 50: avcı projektörü gibi, küçük ve net). Huzme Storky'yi bulunca ağır ağır peşinden gelir;
// ışıkta kalınca gösterge dolar. Kayanın, adanın arkasındaki görülmez. Yolun sonunda konar.
public class TakipKurye : MonoBehaviour
{
    // Ayarlar (GorevYonetici verir)
    public Vector3[] yol;
    public Material huzmeMalzemesi;
    [Tooltip("Uçuş hızı (m/s).")]
    public float hiz = 17.5f;
    [Tooltip("İki bakış arası (sn), bakıştan önceki işaret ve bakış süresi (sn).")]
    public Vector2 bakisArasi = new Vector2(15f, 22f);
    public float isaretSuresi = 2.5f, bakisSuresi = 4.6f;
    [Tooltip("Bu kadar yakındaki her zaman fark edilir (m).")]
    public float yakin = 13f;
    [Tooltip("Huzmenin yarı açısı (derece) ve uzaklığı (m).")]
    public float gorusAcisi = 11f, gorusUzakligi = 110f;
    [Tooltip("Huzme arkada bu açı kadar sağa ve sola gider (derece).")]
    public float taramaAcisi = 34f;
    [Tooltip("Storky ışıktayken huzmenin peşinden dönme hızı (derece/sn).")]
    public float takipDonusu = 11f;
    [Tooltip("Göstergenin dolma süresi: dibinde ve ışıkta (sn).")]
    public float yakinDolma = 3f, gorusDolma = 5f;

    [Tooltip("Doluyken yolun başında daire çizer; görev Storky havalanınca bırakır.")]
    public bool bekle;
    [System.NonSerialized] public bool fenerGoster;            // tanıtımda: beklerken de feneriyle arkasını tarar, kimseyi görmez
    [System.NonSerialized] public float hizCarpani = 1f;       // Storky çarpınca kurye onu bekler

    // Durum
    public bool Kondu { get; private set; }
    public float Uzaklik { get; private set; }
    public float Gosterge { get; private set; }
    public bool Isaret { get; private set; }        // birazdan bakacak
    public bool Bakiyor { get; private set; }
    public bool Goruyor { get; private set; }
    static readonly int idUyari = Shader.PropertyToID("_Uyari"), idGuc = Shader.PropertyToID("_Guc"), idRenk = Shader.PropertyToID("_Renk");
    static readonly Color isikRengi = new Color(1.15f, 1.7f, 2.1f), yakaladi = new Color(2.2f, 0.45f, 0.2f);
    LeylekHareket leylek;
    LeylekNpc npc;
    Transform koni;
    MeshRenderer koniCizici;
    MaterialPropertyBlock degerler;
    Mesh orgu;
    Transform fener;
    Renderer[] govde;
    Vector2 bakis;                  // huzmenin arkaya göre yönü: sağ-sol, yukarı-aşağı (derece)
    float u, sayac, yatma, donus, daire, daireAgirlik, yan = 1f, uyari, beyaz;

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
        float r = Mathf.Tan(gorusAcisi * Mathf.Deg2Rad) * gorusUzakligi;
        koni.localScale = new Vector3(r, r, gorusUzakligi);
        g.GetComponent<MeshFilter>().sharedMesh = orgu;
        koniCizici = g.GetComponent<MeshRenderer>();
        koniCizici.sharedMaterial = huzmeMalzemesi;
        koniCizici.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        koniCizici.enabled = false;
        fener = YanIkiYardim.Sekil(PrimitiveType.Sphere, huzmeMalzemesi, isikRengi, transform.parent);
        fener.localScale = Vector3.one * 0.45f;
        govde = leylek.GetComponentsInChildren<Renderer>(true);
    }

    void OnDestroy()
    {
        if (leylek != null && govde != null) AvciHatti.Parlat(govde, degerler, 0f);
        if (fener != null) Destroy(fener.gameObject);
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

        // Bakış sırası: işaret, bakış, ara. Beklerken ve konunca bakmaz. Storky ışıktayken bakış biraz uzar
        if (!(Goruyor && sayac < -bakisSuresi * 0.6f && sayac > -bakisSuresi - 1.4f && Random.value < 0.5f)) sayac -= dt;
        Isaret = !Kondu && sayac < isaretSuresi && sayac > 0f;
        Bakiyor = !Kondu && sayac <= 0f && sayac > -bakisSuresi;
        if (sayac <= -bakisSuresi) sayac = Random.Range(bakisArasi.x, bakisArasi.y);
        donus = Mathf.MoveTowards(donus, Isaret && sayac < 1f || Bakiyor ? 1f : 0f, dt * 2f);

        // Huzme: arkada bir yandan öbür yana, bir kez geri; yüksekliği Storky'yi ağır ağır izler
        Vector3 d = kus - bas;
        Quaternion arka = Quaternion.LookRotation(new Vector3(-transform.forward.x, 0f, -transform.forward.z));
        Vector3 yerel = Quaternion.Inverse(arka) * d;
        float dik = Mathf.Clamp(-Mathf.Atan2(yerel.y, new Vector2(yerel.x, yerel.z).magnitude) * Mathf.Rad2Deg, -28f, 28f);
        if (!Bakiyor)
        {
            if (Isaret && bakis.x == 0f) yan = Random.value < 0.5f ? -1f : 1f;
            bakis = new Vector2(Isaret ? taramaAcisi * yan : 0f, dik * 0.6f);
        }
        else if (Goruyor) bakis = new Vector2(Mathf.MoveTowards(bakis.x, Mathf.Atan2(yerel.x, yerel.z) * Mathf.Rad2Deg, takipDonusu * dt), Mathf.MoveTowards(bakis.y, dik, takipDonusu * dt));
        else
        {
            bakis = new Vector2(Mathf.MoveTowards(bakis.x, -taramaAcisi * yan, taramaAcisi * 4f / bakisSuresi * dt), Mathf.MoveTowards(bakis.y, dik * 0.6f, 5f * dt));
            if (Mathf.Abs(bakis.x + taramaAcisi * yan) < 0.5f) yan = -yan;
        }
        Vector3 yon = arka * (Quaternion.Euler(bakis.y, bakis.x, 0f) * Vector3.forward);

        // Görür mü
        bool dibinde = Uzaklik < yakin, gordu = Bakiyor && Uzaklik < gorusUzakligi && Vector3.Angle(yon, d) < gorusAcisi * 1.08f
                    && !Physics.Raycast(bas, d.normalized, d.magnitude - 1.5f, leylek.carpismaKatmanlari, QueryTriggerInteraction.Ignore);
        if (bekle || leylek.AnlikDurum == LeylekHareket.Durum.Kapaklanma) dibinde = gordu = false;
        Goruyor = gordu;
        Gosterge = Mathf.Clamp01(Gosterge + (dibinde ? dt / yakinDolma : gordu ? dt / gorusDolma : -dt * 0.2f));

        // Işık ve Storky'nin parlaması
        uyari = Mathf.MoveTowards(uyari, gordu ? 1f : 0f, dt * 6f);
        float once = beyaz;
        beyaz = Mathf.MoveTowards(beyaz, gordu ? 0.45f + 0.25f * Mathf.Sin(Time.time * 24f) : 0f, dt * 8f);
        if (beyaz > 0f || once > 0f) AvciHatti.Parlat(govde, degerler, beyaz);
        bool titrer = Isaret && Mathf.Sin(Time.time * 22f) > -0.2f;
        degerler.Clear();
        degerler.SetColor(idRenk, Color.Lerp(isikRengi, yakaladi, uyari) * 1.6f);
        degerler.SetFloat(idGuc, 1f);
        fener.position = bas + yon * 0.5f;
        fener.localScale = Vector3.one * (Bakiyor ? 0.7f : titrer ? 0.6f : 0.3f);
        fener.GetComponent<Renderer>().SetPropertyBlock(degerler);
        koniCizici.enabled = titrer || Bakiyor;
        if (!koniCizici.enabled) return;
        koni.SetPositionAndRotation(bas, Quaternion.LookRotation(yon));
        degerler.SetColor(idRenk, isikRengi);
        degerler.SetFloat(idGuc, Bakiyor ? 0.95f : 0.16f);
        degerler.SetFloat(idUyari, uyari);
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
                sayac = fenerGoster ? -0.5f : bakisArasi.x;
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
