using UnityEngine;

// Ördek yavrusu (yan görev 4): yerde paytak yürür, suda yüzer, Storky uçunca ya da geride kalınca kanat çırparak peşinden uçar.
// Modelin iskeleti yoktur; açık kanatlar ayrı parçadır ve yalnızca uçarken görünür.
public class YanYavruHareket : MonoBehaviour
{
    // Ayarlar
    public float yurumeHizi = 2.6f, yuzmeHizi = 1.8f, ucusHizi = 19f;
    [Tooltip("Hedefe bu kadar uzaksa yürümez, uçar (m).")]
    public float ucmaUzakligi = 3.5f;

    // Sabitler
    const float kanatHizi = 6.5f, kanatAcisi = 48f, yumusama = 0.32f, omuzYani = 0.075f, omuzYuksekligi = 0.13f;
    const int suKatmani = 4;

    // Durum
    readonly Transform[] kanatlar = new Transform[2];
    Vector3 hedef, hizi;
    bool ucsun, ucuyor;
    float faz, yatis, bakis, acilma;

    public void Kur(System.Func<Transform> kanat, float baslangicFazi)
    {
        faz = baslangicFazi;
        hedef = transform.position;
        bakis = transform.eulerAngles.y;
        Material tuy = GetComponentInChildren<Renderer>().sharedMaterial;
        for (int i = 0; i < 2; i++)
        {
            float yan = i == 0 ? 1f : -1f;
            Transform k = kanatlar[i] = kanat();
            k.SetParent(transform, false);
            foreach (Renderer r in k.GetComponentsInChildren<Renderer>()) r.sharedMaterial = tuy;
            k.localPosition = new Vector3(omuzYani * yan, omuzYuksekligi, 0.01f);
            k.localScale = Vector3.zero;
        }
    }

    // Gidilecek yer; uc: Storky havada, yavru da havadan gelsin
    public void Git(Vector3 yer, bool uc)
    {
        hedef = yer;
        ucsun = uc;
    }

    public void Dur() => Git(transform.position, false);

    // Olduğu yere konur ve verilen yöne bakar
    public void Kon(Vector3 yer, Quaternion yon)
    {
        transform.SetPositionAndRotation(yer, yon);
        bakis = yon.eulerAngles.y;
        hizi = Vector3.zero;
        ucuyor = false;
        Git(yer, false);
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;
        Vector3 p = transform.position;
        float yuzey = Yuzey(p, out bool su);
        var d = new Vector3(hedef.x - p.x, 0f, hedef.z - p.z);
        float uzak = d.magnitude;
        if (ucuyor) ucuyor = ucsun || uzak > 0.6f || p.y > yuzey + 0.12f;
        else ucuyor = ucsun ? uzak > 1f || hedef.y > p.y + 0.8f : uzak > ucmaUzakligi;

        if (ucuyor) Uc(dt, ref p, yuzey, uzak);
        else Yuru(dt, ref p, yuzey, su, d, uzak);
        transform.SetPositionAndRotation(p, Quaternion.Euler(ucuyor ? Mathf.Clamp(-hizi.y * 4f, -30f, 30f) : 0f, bakis, yatis));
        Kanatlar(dt);
    }

    // Ağır başlar ve ağır döner: yolunu yaylanarak izler, dönüşe yatar
    void Uc(float dt, ref Vector3 p, float yuzey, float uzak)
    {
        float alt = yuzey + (ucsun ? 0.7f : Mathf.Clamp(uzak * 0.35f, 0f, 2.2f));
        var istek = new Vector3(hedef.x, ucsun ? Mathf.Max(hedef.y + 0.25f, alt) : alt, hedef.z);
        p = Vector3.SmoothDamp(p, istek, ref hizi, yumusama, ucusHizi, dt);
        p.y = Mathf.Max(p.y, yuzey);
        float don = 0f;
        if (hizi.x * hizi.x + hizi.z * hizi.z > 0.5f)
        {
            float yeni = Mathf.LerpAngle(bakis, Mathf.Atan2(hizi.x, hizi.z) * Mathf.Rad2Deg, 1f - Mathf.Exp(-7f * dt));
            don = Mathf.DeltaAngle(bakis, yeni) / dt;
            bakis = yeni;
        }
        yatis = Mathf.Lerp(yatis, Mathf.Clamp(-don * 0.22f, -35f, 35f), 1f - Mathf.Exp(-8f * dt));
    }

    void Yuru(float dt, ref Vector3 p, float yuzey, bool su, Vector3 d, float uzak)
    {
        bool gider = uzak > 0.15f;
        float hiz = Mathf.MoveTowards(new Vector2(hizi.x, hizi.z).magnitude, gider ? su ? yuzmeHizi : yurumeHizi : 0f, 7f * dt), t = Time.time + faz;
        hizi = gider ? d / uzak * hiz : Vector3.zero;
        if (gider)
        {
            p += d / uzak * Mathf.Min(uzak, hiz * dt);
            bakis = Mathf.LerpAngle(bakis, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 1f - Mathf.Exp(-9f * dt));
        }
        // Suda gövdesi yarı gömülü yüzer ve hafif sallanır; yerde paytak paytak adım atar
        float adim = Mathf.Sin(t * 10f);
        p.y = Mathf.Lerp(p.y, yuzey + (su ? -0.06f + 0.025f * Mathf.Sin(t * 2.4f) : gider ? Mathf.Abs(adim) * 0.035f : 0f), 1f - Mathf.Exp(-18f * dt));
        yatis = Mathf.Lerp(yatis, su ? 3f * Mathf.Sin(t * 1.9f) : gider ? adim * 8f : 0f, 1f - Mathf.Exp(-14f * dt));
    }

    void Kanatlar(float dt)
    {
        acilma = Mathf.MoveTowards(acilma, ucuyor ? 1f : 0f, dt * 6f);
        float aci = 12f + kanatAcisi * Mathf.Sin((Time.time + faz) * kanatHizi * 2f * Mathf.PI);
        for (int i = 0; i < 2; i++)
        {
            if (kanatlar[i] == null) continue;
            float yan = i == 0 ? 1f : -1f;
            kanatlar[i].localScale = new Vector3(yan, 1f, 1f) * acilma;
            kanatlar[i].localRotation = Quaternion.Euler(0f, 0f, aci * yan);
        }
    }

    // Altındaki zemin ya da su yüzü
    static float Yuzey(Vector3 p, out bool su)
    {
        bool var = Physics.Raycast(p + Vector3.up * 1.2f, Vector3.down, out RaycastHit h, p.y + 20f, ~(1 << 2), QueryTriggerInteraction.Ignore);
        su = !var || h.collider.gameObject.layer == suKatmani || h.point.y < 0.05f;
        return var ? Mathf.Max(0f, h.point.y) : 0f;
    }
}
