using UnityEngine;

// Kaçan posta güvercini (yan görev 5): kapalı bir yolda uçar, yaklaşan Storky'den hızlanarak kaçar, yorulunca yavaşlar.
// Ağırlığı vardır: yol noktasını yaylanarak izler, hızını birden değiştirmez, döndüğü yana yatar.
public class YanGuvercin : MonoBehaviour
{
    // Ayarlar (GorevYonetici verir)
    public Vector3[] yol;                       // kapalı yol (Catmull-Rom)
    public float u;                             // yoldaki yer
    public float hiz = 10f, kacisHizi = 17f, yorgunHizi = 8f;
    public float kacmaUzakligi = 25f, dayanma = 6f, dinlenme = 4f;
    public Transform kovalayan;                 // null: sabit hızla döner

    // Sabitler
    const float eveHizi = 14f, yumusama = 0.28f, donmeYumusamasi = 0.16f, enHizliDonme = 260f, hizlanma = 9f;
    const string cirpma = "KanatCirpma", suzulme = "Suzulme";

    // Durum
    Koylu koylu;
    float yorulma, yorgun, yaw, yawHizi, yatis, simdikiHiz;
    Vector3 akis;                               // o anki hız (m/s)
    bool eveDonuyor, kaciyor;
    Vector3 ev;
    float evYonu;

    void Start()
    {
        koylu = GetComponent<Koylu>();
        if (koylu != null)
        {
            koylu.UcanYap();
            koylu.gorunmeMesafesi = 900f;
        }
        simdikiHiz = hiz;
        transform.position = Nokta(u);
        Vector3 d = Nokta(u + 0.05f) - Nokta(u);
        yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        akis = d.normalized * hiz;
        Durus(cirpma);
    }

    // Yakalandı: verilen yere uçup konar
    public void EveDon(Vector3 yer, float yon)
    {
        ev = yer;
        evYonu = yon;
        eveDonuyor = true;
        kovalayan = null;
    }

    // Çok geride kalan Storky'ye yolun yakın bir yerinde yeniden görünür
    public void Yaklas(Vector3 storky)
    {
        float enIyi = (transform.position - storky).sqrMagnitude;
        for (int i = 0; i < yol.Length; i++)
        {
            float d = (yol[i] - storky).sqrMagnitude;
            if (d >= enIyi || d < 25f * 25f) continue;
            enIyi = d;
            u = i;
            transform.position = Nokta(u);
        }
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;
        if (eveDonuyor) { Don(dt); return; }

        float v = hiz;
        if (yorgun > 0f) { yorgun -= dt; v = yorgunHizi; }
        else if (kovalayan != null && (kovalayan.position - transform.position).sqrMagnitude < kacmaUzakligi * kacmaUzakligi)
        {
            v = kacisHizi;
            if (!kaciyor) SesCalar.CalYer(SesAdi.GuvercinKacis, transform.position, 60f);
            kaciyor = true;
            yorulma += dt;
            if (yorulma > dayanma) { yorgun = dinlenme; yorulma = 0f; kaciyor = false; }
        }
        else
        {
            yorulma = Mathf.Max(0f, yorulma - dt);
            // Sınırda gidip gelince yeniden ürkmüş sayılmaz
            if (kovalayan != null && (kovalayan.position - transform.position).sqrMagnitude > 2.25f * kacmaUzakligi * kacmaUzakligi) kaciyor = false;
        }

        simdikiHiz = Mathf.MoveTowards(simdikiHiz, v, hizlanma * dt);
        Vector3 d = Nokta(u + 0.01f) - Nokta(u);
        u = Mathf.Repeat(u + simdikiHiz * dt / Mathf.Max(1f, d.magnitude * 100f), yol.Length);
        transform.position = Vector3.SmoothDamp(transform.position, Nokta(u), ref akis, yumusama, Mathf.Infinity, dt);
        Yonel(dt);
        // Yorulunca ya da inerken süzülür
        Durus(yorgun > 0f || akis.y < -2.5f ? suzulme : cirpma);
    }

    // Gittiği yöne ağır döner ve yatar; tırmanırken burnu kalkar
    void Yonel(float dt)
    {
        float yatay = new Vector2(akis.x, akis.z).magnitude;
        if (yatay > 0.5f) yaw = Mathf.SmoothDampAngle(yaw, Mathf.Atan2(akis.x, akis.z) * Mathf.Rad2Deg, ref yawHizi, donmeYumusamasi, enHizliDonme, dt);
        else yawHizi = 0f;
        yatis = Mathf.Lerp(yatis, Mathf.Clamp(-yawHizi * 0.32f, -48f, 48f), 1f - Mathf.Exp(-7f * dt));
        float egim = Mathf.Clamp(Mathf.Atan2(akis.y, Mathf.Max(1f, yatay)) * Mathf.Rad2Deg, -40f, 40f);
        transform.rotation = Quaternion.Euler(-egim, yaw, yatis);
    }

    void Durus(string klip)
    {
        if (koylu != null && koylu.durus != klip) koylu.DurusVer(klip);
    }

    void Don(float dt)
    {
        Vector3 d = ev - transform.position;
        float yatay = new Vector2(d.x, d.z).magnitude;
        if (d.magnitude < 0.12f)
        {
            transform.SetPositionAndRotation(ev, Quaternion.Euler(0f, evYonu, 0f));
            Durus("Bekleme");
            enabled = false;
            return;
        }
        // Uzaktan yukarıdan süzülür, dibinde iner
        Vector3 ara = yatay > 8f ? ev + Vector3.up * 8f : ev;
        transform.position = Vector3.SmoothDamp(transform.position, ara, ref akis, 0.45f, eveHizi, dt);
        if (d.magnitude < 0.8f)
        {
            transform.position = Vector3.MoveTowards(transform.position, ev, 0.8f * dt);
            yaw = Mathf.LerpAngle(yaw, evYonu, 1f - Mathf.Exp(-6f * dt));
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0f, yaw, 0f), 1f - Mathf.Exp(-8f * dt));
        }
        else Yonel(dt);
        Durus(cirpma);
    }

    // Kapalı Catmull-Rom
    Vector3 Nokta(float t)
    {
        int n = yol.Length, i = Mathf.FloorToInt(t);
        float f = t - i;
        Vector3 a = yol[(i - 1 + n) % n], b = yol[i % n], c = yol[(i + 1) % n], d = yol[(i + 2) % n];
        return 0.5f * (2f * b + (c - a) * f + (2f * a - 5f * b + 4f * c - d) * (f * f) + (3f * b - a - 3f * c + d) * (f * f * f));
    }
}
