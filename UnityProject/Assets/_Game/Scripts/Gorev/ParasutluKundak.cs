using UnityEngine;

// Görev 8: paraşütle süzülen kundak. Storky yanından geçince ipi çekilir, kundak kendi kendine avludaki ağa uçar. Denize ya da yere inerse kaçmıştır.
public class ParasutluKundak : MonoBehaviour
{
    // Ayarlar (görev verir)
    public float dusus = 1.6f;                      // m/s; eksi ise yükselir
    public Vector3 itis;                            // bacadan fırlayış hızı; hava yavaşlatır
    public System.Func<Pose> agYeri;                // yakalanınca ağdaki (ya da çevresindeki) yeri
    public float tutmaUzakligi = 6.5f, enAlt = 0.6f;

    // Durum
    public bool Tutuldu { get; private set; }
    public bool Kacti { get; private set; }
    public bool Havada => !Tutuldu && !Kacti;
    LeylekHareket leylek;
    Transform parasut;
    Pose ag;
    Vector3 onceki, basi;
    float faz, sure, ucusSuresi;
    bool yukseliyor;

    public void Kur(GameObject parasutKalibi)
    {
        leylek = FindAnyObjectByType<LeylekHareket>();
        parasut = Instantiate(parasutKalibi, transform).transform;
        parasut.localPosition = Vector3.up * 0.33f;
        parasut.localScale = Vector3.one * 1.5f;
        faz = Random.value * 10f;
        onceki = leylek.Merkez;
        yukseliyor = itis.y > 0f;       // yalnızca bacadan fırlayan
    }

    public void Kacir() => Kacti = true;

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f || leylek == null) return;
        Vector3 kus = leylek.Merkez, eski = onceki;
        onceki = kus;
        sure += dt;
        if (Tutuldu) { AgaIn(dt); return; }
        if (Kacti) return;

        itis = Vector3.Lerp(itis, Vector3.zero, 1f - Mathf.Exp(-0.55f * dt));
        Vector3 v = itis + new Vector3(Mathf.Sin(sure * 0.5f + faz) * 0.7f, -dusus, Mathf.Cos(sure * 0.4f + faz) * 0.7f);
        transform.position += v * dt;
        if (yukseliyor && v.y <= 0f)
        {
            yukseliyor = false;
            SesCalar.CalYer(SesAdi.ParasutAcil, transform.position, 160f);
        }
        transform.rotation = Quaternion.Euler(8f * Mathf.Sin(sure * 1.3f + faz), faz * 36f + sure * 9f, 8f * Mathf.Cos(sure * 1.1f + faz));

        // Yanından geçen tutar: iki kare arasındaki yol da sayılır
        Vector3 p = transform.position + Vector3.up * 1.6f, yol = kus - eski;
        float t = yol.sqrMagnitude > 1e-4f && yol.sqrMagnitude < 900f ? Mathf.Clamp01(Vector3.Dot(p - eski, yol) / yol.sqrMagnitude) : 1f;
        if ((eski + yol * t - p).sqrMagnitude < tutmaUzakligi * tutmaUzakligi) { Tutuldu = true; ag = agYeri(); basi = transform.position; sure = 0f; ucusSuresi = Mathf.Clamp(Vector3.Distance(basi, ag.position) / 34f, 1.6f, 7f); SesCalar.Cal(SesAdi.IpCek); SesCalar.Cal(SesAdi.BebekGulme, gecikme: 0.25f); return; }

        if (transform.position.y > enAlt && !(dusus > 0f && itis.sqrMagnitude < 4f && Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, 0.8f, ~(1 << 2), QueryTriggerInteraction.Ignore))) return;
        Kacti = true;
        parasut.localScale = new Vector3(1.9f, 0.4f, 1.9f);
        if (transform.position.y <= enAlt) SesCalar.CalYer(SesAdi.SuyaDusme, transform.position, 90f);
    }

    // Kapanan paraşütle ağa süzülür
    void AgaIn(float dt)
    {
        float t = Mathf.Clamp01(sure / ucusSuresi), k = Mathf.SmoothStep(0f, 1f, t);
        transform.position = Vector3.Lerp(basi, ag.position, k) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * 14f);
        transform.Rotate(0f, 260f * dt * (1f - t), 0f, Space.World);
        transform.rotation = Quaternion.Slerp(transform.rotation, ag.rotation, Mathf.InverseLerp(0.7f, 1f, t));
        parasut.localScale = Vector3.one * Mathf.Lerp(1.5f, 0f, Mathf.InverseLerp(0.75f, 1f, t));
        if (t >= 1f) { SesCalar.CalYer(SesAdi.AgaDusus, ag.position, 90f); parasut.gameObject.SetActive(false); transform.SetPositionAndRotation(ag.position, ag.rotation); enabled = false; }
    }
}
