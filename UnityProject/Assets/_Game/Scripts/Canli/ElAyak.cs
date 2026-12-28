using UnityEngine;

// Kişinin el ve ayaklarını yerine oturtur: Animator pozu yazdıktan sonra Canli çağırır (iki kemikli çözüm).
// El: eşya olması gereken yerde durur, eller eşyanın tutma yerlerine gider.
// Ayak: oturduğu yer klipten yüksekse ayaklar yere uzanır. Bel: arkası kalkık yere yaslanır (şezlong).
public class ElAyak : MonoBehaviour
{
    // Sabit: eşya bağlı olduğu kemikle gider · SagElde: sağ elin ucunda, yönü gövdeye göre · Supurge: ucu yerde sağa sola süpürür
    // Capa: sağ el klipteki yerinde sapı tutar, ağız el inince toprağa iner, kalkınca havalanır; sol el sapın ortasındadır
    public enum EsyaYeri { Sabit, SagElde, Supurge, Capa }

    // Ayarlar
    [Header("Eşya")]
    public Transform esya;
    public EsyaYeri yer;
    [Tooltip("Tutma yerleri (eşyanın çocuğu); yeşil ekseni sapın yönüdür.")]
    public Transform sagTutma, solTutma;
    [Tooltip("El, tutma yerinin yönüne tam uyar: kırmızı parmak, mavi avuç içi (tepsi). Kapalıysa yalnız sapı kavrar.")]
    public bool tamYon;
    [Tooltip("SagElde: eşyanın gövdeye göre duruşu (derece).")]
    public Vector3 durus;
    [Tooltip("Eşyanın kendi salınımı (derece) ve süresi (sn).")]
    public Vector3 salinim;
    public float salinimSuresi = 3f;
    [Tooltip("Fincan: ağza yaklaşınca bu kadar eğilir (derece).")]
    public float agizaEgim;
    [Tooltip("Sağ elin tutma yerinde gidip geldiği yol (m): telde çalma, ağda dikiş.")]
    public Vector3 vurus;
    public float vurusSuresi = 0.5f;

    [Header("Oturma")]
    [Tooltip("Oturulan yer klipten bu kadar yüksek (m); ayaklar aynı kadar aşağı uzanır (eksiyse yukarı çekilir).")]
    public float ayakIndir;
    [Tooltip("Ayaklar klipteki yerinden bu kadar öne basar (m): baldır koltuğun altına girmez.")]
    public float ayakIleri;
    [Tooltip("Kuş: bacağını koltuğun içinden sarkıtmaz, üstünde öne uzatır.")]
    public bool bacakUzat;
    [Tooltip("Koltuğun kökten yüksekliği (m); kuşun uzattığı bacak buna yaslanır.")]
    public float bacakYer;
    [Tooltip("Uzanırken üst gövdenin kalkışı (derece).")]
    public float belKalkisi;

    // Sabitler
    const float supurmeSuresi = 1.9f, supurmeEni = 0.40f;
    const float bacakPayi = 0.028f, ayakDikligi = 55f, bacakAcikligi = 0.10f;   // kuşun uzanan bacağı: koltuktan yükseklik (m), parmakların kalkışı (derece), yana açılma

    // Parçalar
    struct Uzuv { public Transform ust, alt, uc, tutan; }
    Uzuv sagKol, solKol, sagBacak, solBacak;
    readonly Transform[] kusSag = new Transform[4], kusSol = new Transform[4];   // uyluk, incik, tarsus, parmak
    Transform bas, omurga;
    Quaternion esyaDonus;
    bool hazir;
    float faz;

    void Hazirla()
    {
        hazir = true;
        faz = Mathf.Repeat(transform.position.x * 0.73f + transform.position.z * 0.41f, 5f);
        if (esya != null) esyaDonus = esya.localRotation;
        foreach (var t in GetComponentsInChildren<Transform>(true))
        {
            switch (t.name)
            {
                case "Bas": bas = t; break;
                case "Omurga": omurga = t; break;
                case "UstKol_R": sagKol.ust = t; break;
                case "AltKol_R": sagKol.alt = t; break;
                case "El_R": sagKol.uc = t; break;
                case "Esya_R": sagKol.tutan = t; break;
                case "UstKol_L": solKol.ust = t; break;
                case "AltKol_L": solKol.alt = t; break;
                case "El_L": solKol.uc = t; break;
                case "Esya_L": solKol.tutan = t; break;
                case "UstBacak_R": sagBacak.ust = t; break;
                case "AltBacak_R": sagBacak.alt = t; break;
                case "Ayak_R": sagBacak.uc = t; break;
                case "UstBacak_L": solBacak.ust = t; break;
                case "AltBacak_L": solBacak.alt = t; break;
                case "Ayak_L": solBacak.uc = t; break;
                case "Uyluk_R": kusSag[0] = t; break;
                case "Incik_R": kusSag[1] = t; break;
                case "Tarsus_R": kusSag[2] = t; break;
                case "Parmak_R": kusSag[3] = t; break;
                case "Uyluk_L": kusSol[0] = t; break;
                case "Incik_L": kusSol[1] = t; break;
                case "Tarsus_L": kusSol[2] = t; break;
                case "Parmak_L": kusSol[3] = t; break;
            }
        }
    }

    // Kemiği gövdenin yan ekseninde eğer. Animator bu kare yazmadıysa kemik geçen kareki eğilmiş hâlindedir:
    // önce klipteki poza dönülür, yoksa eğim her karede üst üste biner
    struct Poz { public Quaternion klip, egik; public bool var; }
    Poz omurgaPozu;
    void Egil(Transform kemik, float derece, ref Poz poz)
    {
        if (poz.var && kemik.localRotation == poz.egik) kemik.localRotation = poz.klip;
        poz.klip = kemik.localRotation;
        kemik.rotation = Quaternion.AngleAxis(derece, transform.right) * kemik.rotation;
        poz.egik = kemik.localRotation;
        poz.var = true;
    }

    // Uzaktan da her karede uygulanır: yoksa bacak uzaktayken koltuğa girer, yaklaşınca yerine atlar
    public bool HepGerek => esya != null || ayakIndir != 0f || ayakIleri != 0f || bacakUzat || belKalkisi != 0f;

    public void Uygula() => Uygula(Time.time);

    public void Uygula(float zaman)
    {
        if (!hazir) Hazirla();
        zaman += faz;
        if (belKalkisi != 0f) Egil(omurga, belKalkisi, ref omurgaPozu);
        if (bacakUzat)
        {
            KusBacagi(kusSag, 1f);
            KusBacagi(kusSol, -1f);
        }
        else if ((ayakIndir != 0f || ayakIleri != 0f) && sagBacak.uc != null)
        {
            Bacak(sagBacak);
            Bacak(solBacak);
        }
        if (esya == null) return;

        // Eşyanın yeri
        Quaternion sal = Quaternion.Euler(salinim * Mathf.Sin(zaman * 2f * Mathf.PI / salinimSuresi));
        if (yer == EsyaYeri.Sabit) esya.localRotation = esyaDonus * sal;
        else if (yer == EsyaYeri.SagElde)
        {
            if (agizaEgim != 0f)
            {
                float yakin = Mathf.InverseLerp(0.42f, 0.24f, Vector3.Distance(sagKol.tutan.position, bas.position) / Mathf.Max(0.1f, transform.lossyScale.y));
                sal = Quaternion.Euler(-agizaEgim * yakin, 0f, 0f);
            }
            esya.rotation = transform.rotation * Quaternion.Euler(durus) * sal;
            esya.position += sagKol.tutan.position - sagTutma.position;
        }
        else if (yer == EsyaYeri.Supurge) Supur(zaman);
        else Capala();

        // Eller
        if (sagTutma != null)
        {
            Vector3 v = vurus * Mathf.Sin(zaman * 2f * Mathf.PI / vurusSuresi);
            if (yer == EsyaYeri.SagElde) Kavra(sagKol, sagTutma);
            else Kol(sagKol, sagTutma, sagTutma.TransformVector(v), 1f);
        }
        if (solTutma != null) Kol(solKol, solTutma, Vector3.zero, -1f);
    }

    // Süpürge: üst el göğüs önünde, uç yerde sağdan sola sürünür, dönüşte havalanır
    void Supur(float zaman)
    {
        float t = Mathf.Repeat(zaman / supurmeSuresi, 1f);
        bool donus = t > 0.58f;
        float u = donus ? 1f - Mathf.SmoothStep(0f, 1f, (t - 0.58f) / 0.42f) : Mathf.SmoothStep(0f, 1f, t / 0.58f);
        float x = Mathf.Lerp(supurmeEni, -supurmeEni * 0.8f, u);
        float kalkis = donus ? 0.075f * Mathf.Sin(Mathf.PI * (t - 0.58f) / 0.42f) : 0f;
        Vector3 uc = new Vector3(x, 0.012f + kalkis, 0.60f - 0.35f * x * x);
        Vector3 ust = new Vector3(0.05f + x * 0.12f, 1.02f, 0.21f);
        Vector3 sap = transform.TransformVector(ust - uc).normalized;
        esya.position = transform.TransformPoint(uc);
        esya.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(transform.right, sap), sap);
    }

    // Çapa: vuruşun zamanını klipteki sağ elin yüksekliği verir
    void Capala()
    {
        Vector3 el = transform.InverseTransformPoint(sagKol.tutan.position);
        float kalkis = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.74f, 1.06f, el.y));
        Vector3 uc = new Vector3(0.02f, Mathf.Lerp(-0.03f, 0.62f, kalkis), Mathf.Lerp(0.78f, 0.86f, kalkis));
        Vector3 sap = transform.TransformVector(el - uc);
        esya.position = transform.TransformPoint(uc);
        esya.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(transform.forward, sap), sap);
        float boy = Mathf.Min(1.22f, (el - uc).magnitude);
        sagTutma.localPosition = new Vector3(0f, boy, 0f);
        solTutma.localPosition = new Vector3(0f, boy * 0.62f, 0f);
    }

    // Kol: el tutma yerine gider; dirsek aşağıya ve dışa bakar
    void Kol(Uzuv k, Transform tutma, Vector3 kayma, float yan)
    {
        Vector3 hedef = tutma.position + kayma;
        Vector3 dirsek = -transform.up * 0.85f + transform.right * (yan * 0.5f) - transform.forward * 0.25f;
        Vector3 avuc = Quaternion.Inverse(k.uc.rotation) * (k.tutan.position - k.uc.position);
        Coz(k, hedef - k.uc.rotation * avuc, dirsek);
        Quaternion donus = ElDonusu(k, tutma);
        Coz(k, hedef - donus * avuc, dirsek);
        k.uc.rotation = donus;
    }

    void Kavra(Uzuv k, Transform tutma) => k.uc.rotation = ElDonusu(k, tutma);

    Quaternion ElDonusu(Uzuv k, Transform tutma)
    {
        if (tamYon) return tutma.rotation * Quaternion.Inverse(k.tutan.localRotation);
        Vector3 sap = Vector3.Dot(k.tutan.up, tutma.up) >= 0f ? tutma.up : -tutma.up;
        return Quaternion.FromToRotation(k.tutan.up, sap) * k.uc.rotation;
    }

    // Bacak: ayak bileği klipteki yerinden aşağı iner, diz yönü korunur
    void Bacak(Uzuv b)
    {
        Quaternion ayak = b.uc.rotation;
        Vector3 orta = (b.ust.position + b.uc.position) * 0.5f;
        Coz(b, b.uc.position - transform.up * ayakIndir + transform.forward * ayakIleri, b.alt.position - orta + transform.forward * 0.05f);
        b.uc.rotation = ayak;
    }

    // Kuş bacağı: gövdenin altından çıkar, koltuğun üstünde dümdüz öne uzanır, parmaklar yukarı bakar
    void KusBacagi(Transform[] k, float yan)
    {
        if (k[0] == null || k[3] == null) return;
        Quaternion parmak = Quaternion.AngleAxis(-ayakDikligi, transform.right) * k[3].rotation;
        float boy = 0f;
        for (int i = 0; i < 3; i++) boy += Vector3.Distance(k[i].position, k[i + 1].position);
        float h = k[0].position.y - (transform.position.y + bacakYer + bacakPayi);
        float y = Mathf.Clamp(h / Mathf.Max(boy, 0.01f), -0.7f, 0.7f);
        Vector3 yon = transform.forward + transform.right * (yan * bacakAcikligi);
        yon = yon.normalized * Mathf.Sqrt(1f - y * y) - transform.up * y;
        for (int i = 0; i < 3; i++) k[i].rotation = Quaternion.FromToRotation(k[i + 1].position - k[i].position, yon) * k[i].rotation;
        k[3].rotation = parmak;
    }

    // İki kemikli çözüm: uç hedefe gider, orta eklem verilen yöne bükülür
    static void Coz(Uzuv k, Vector3 hedef, Vector3 bukum)
    {
        Vector3 a = k.ust.position;
        float l1 = Vector3.Distance(a, k.alt.position), l2 = Vector3.Distance(k.alt.position, k.uc.position);
        Vector3 v = hedef - a;
        float m = Mathf.Clamp(v.magnitude, Mathf.Abs(l1 - l2) + 0.001f, (l1 + l2) * 0.998f);
        Vector3 yon = v.normalized;
        float x = (l1 * l1 - l2 * l2 + m * m) / (2f * m), h = Mathf.Sqrt(Mathf.Max(0f, l1 * l1 - x * x));
        Vector3 orta = a + yon * x + Vector3.ProjectOnPlane(bukum, yon).normalized * h;
        k.ust.rotation = Quaternion.FromToRotation(k.alt.position - a, orta - a) * k.ust.rotation;
        k.alt.rotation = Quaternion.FromToRotation(k.uc.position - k.alt.position, a + yon * m - k.alt.position) * k.alt.rotation;
    }
}
