using UnityEngine;

// Kaçan posta güvercini (yan görev 5): kapalı bir yolda uçar, yaklaşan Storky'den hızlanarak kaçar, yorulunca yavaşlar.
// Güvercin kalıbında uçuş klibi olmadığı için kanatlar kemiklerden açılıp çırpılır.
public class YanGuvercin : MonoBehaviour
{
    // Ayarlar (GorevYonetici verir)
    public Vector3[] yol;                       // kapalı yol (Catmull-Rom)
    public float u;                             // yoldaki yer
    public float hiz = 10f, kacisHizi = 17f, yorgunHizi = 8f;
    public float kacmaUzakligi = 25f, dayanma = 6f, dinlenme = 4f;
    public Transform kovalayan;                 // null: sabit hızla döner

    // Kanat
    const float cirpmaHizi = 3.2f, cirpmaAcisi = 34f, suzulmeAcisi = 8f, govdeEgimi = 24f, eveHizi = 14f;
    static readonly string[] kemikAdlari = { "UstKol_R", "OnKol_R", "El_R", "UstKol_L", "OnKol_L", "El_L" };
    readonly Transform[] kemikler = new Transform[6];
    readonly Vector3[] yerelYon = new Vector3[6], yerelNormal = new Vector3[6];
    readonly float[] taraf = new float[6];
    bool kanatVar, olculdu;

    // Durum
    Koylu koylu;
    float yorulma, yorgun, evre, yaw;
    bool eveDonuyor;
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
        foreach (Transform t in GetComponentsInChildren<Transform>(true))
            for (int i = 0; i < kemikAdlari.Length; i++)
                if (t.name == kemikAdlari[i]) kemikler[i] = t;
        kanatVar = true;
        foreach (Transform t in kemikler) kanatVar &= t != null;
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
            yorulma += dt;
            if (yorulma > dayanma) { yorgun = dinlenme; yorulma = 0f; }
        }
        else yorulma = Mathf.Max(0f, yorulma - dt);

        Vector3 d = Nokta(u + 0.01f) - Nokta(u);
        u = Mathf.Repeat(u + v * dt / Mathf.Max(1f, d.magnitude * 100f), yol.Length);
        Vector3 p = Nokta(u), ileri = Nokta(u + 0.02f) - p;
        if (ileri.sqrMagnitude > 1e-8f) yaw = Mathf.Atan2(ileri.x, ileri.z) * Mathf.Rad2Deg;
        float egim = Mathf.Atan2(ileri.y, new Vector2(ileri.x, ileri.z).magnitude) * Mathf.Rad2Deg;
        transform.SetPositionAndRotation(p, Quaternion.Euler(govdeEgimi - egim, yaw, 0f));
    }

    void Don(float dt)
    {
        Vector3 d = ev - transform.position;
        float yatay = new Vector2(d.x, d.z).magnitude;
        if (d.magnitude < 0.3f)
        {
            transform.SetPositionAndRotation(ev, Quaternion.Euler(0f, evYonu, 0f));
            if (koylu != null) koylu.DurusVer("Bekleme");
            enabled = false;
            return;
        }
        // Uzaktan yukarıdan süzülür, dibinde iner
        Vector3 ara = yatay > 8f ? ev + Vector3.up * 8f : ev;
        transform.position = Vector3.MoveTowards(transform.position, ara, eveHizi * dt);
        if (yatay > 0.2f) yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(govdeEgimi, yaw, 0f);
    }

    // Kapalı Catmull-Rom
    Vector3 Nokta(float t)
    {
        int n = yol.Length, i = Mathf.FloorToInt(t);
        float f = t - i;
        Vector3 a = yol[(i - 1 + n) % n], b = yol[i % n], c = yol[(i + 1) % n], d = yol[(i + 2) % n];
        return 0.5f * (2f * b + (c - a) * f + (2f * a - 5f * b + 4f * c - d) * (f * f) + (3f * b - a - 3f * c + d) * (f * f * f));
    }

    // Kemiklerin boyu ve yüzü hangi eksende: ilk karede ölçülür (katlı ya da açık poz fark etmez)
    void Olc()
    {
        olculdu = true;
        for (int i = 0; i < 6; i++)
        {
            Transform k = kemikler[i];
            Vector3 boy = i % 3 < 2 ? kemikler[i + 1].position - k.position
                : k.childCount > 0 ? k.GetChild(0).position - k.position : k.position - kemikler[i - 1].position;
            taraf[i] = Vector3.Dot(kemikler[i - i % 3].position - transform.position, transform.right) >= 0f ? 1f : -1f;
            boy.Normalize();
            Vector3 yuz = Mathf.Abs(Vector3.Dot(boy, transform.right)) > 0.7f ? transform.up : transform.right * taraf[i];
            yerelYon[i] = Quaternion.Inverse(k.rotation) * boy;
            yerelNormal[i] = Quaternion.Inverse(k.rotation) * yuz;
        }
    }

    // Animator kemikleri yazdıktan sonra: kanatlar yana açılır ve çırpılır
    void LateUpdate()
    {
        if (!kanatVar) return;
        if (!olculdu) Olc();
        evre += Time.deltaTime * cirpmaHizi * 2f * Mathf.PI;
        Quaternion govde = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        Vector3 sag = govde * Vector3.right, ileri = govde * Vector3.forward;
        for (int i = 0; i < 6; i++)
        {
            int sira = i % 3;
            float aci = (yorgun > 0f ? suzulmeAcisi : suzulmeAcisi + cirpmaAcisi * Mathf.Sin(evre - sira * 0.7f)) * Mathf.Deg2Rad;
            Vector3 yan = sag * taraf[i];
            Vector3 boy = yan * Mathf.Cos(aci) + Vector3.up * Mathf.Sin(aci) - ileri * (sira * 0.18f);
            Vector3 yuz = Vector3.up * Mathf.Cos(aci) - yan * Mathf.Sin(aci);
            kemikler[i].rotation = Quaternion.LookRotation(boy, yuz) * Quaternion.Inverse(Quaternion.LookRotation(yerelYon[i], yerelNormal[i]));
        }
    }
}
