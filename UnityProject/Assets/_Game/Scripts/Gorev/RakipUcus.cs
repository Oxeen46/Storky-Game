using UnityEngine;

// Görev 4'ün kaçan kuryesi: verilen noktalardan geçen yumuşak yolda uçar. Hızı oyuncunun uzaklığına göre değişir
// (geride kalana yavaşlar, dibine girene hızlanır); böylece takip ne ceza ne de gezinti olur. Yolun sonunda yere konar.
public class RakipUcus : MonoBehaviour
{
    // Ayarlar (GorevYonetici verir)
    public Vector3[] yol;
    [Tooltip("Oyuncu dibindeyken, takip uzaklığındayken ve çok gerideyken hız (m/s).")]
    public Vector3 hizlar = new Vector3(25f, 17.5f, 11f);
    [Tooltip("Bu hızların uzaklıkları (m).")]
    public Vector3 uzakliklar = new Vector3(18f, 80f, 230f);
    [Tooltip("Hızlanırken ya da tırmanırken iki kanat sesi arası (sn).")]
    [SerializeField] float kanatAraligi = 0.8f;

    // Durum
    public bool Kondu { get; private set; }
    public float Uzaklik { get; private set; }
    Transform storky;
    LeylekNpc npc;
    float u, hiz = 14f, yatma, sonrakiKanat;

    void Start()
    {
        storky = FindAnyObjectByType<LeylekHareket>().transform;
        npc = GetComponent<LeylekNpc>();
        npc.UcanYap();
        npc.gorunmeMesafesi = 900f;
        npc.TavirDegistir(LeylekNpc.Tavir.Ucus);
        transform.position = yol[0];
    }

    void Update()
    {
        Uzaklik = Vector3.Distance(storky.position, transform.position);
        if (Kondu) return;
        float dt = Time.deltaTime;
        if (dt <= 0f) return;
        float hedef = Uzaklik < uzakliklar.y ? Mathf.Lerp(hizlar.x, hizlar.y, Mathf.InverseLerp(uzakliklar.x, uzakliklar.y, Uzaklik))
                                             : Mathf.Lerp(hizlar.y, hizlar.z, Mathf.InverseLerp(uzakliklar.y, uzakliklar.z, Uzaklik));
        if (u > yol.Length - 2f) hedef = Mathf.Min(hedef, 11f);     // konarken yavaşlar
        hiz = Mathf.MoveTowards(hiz, hedef, 9f * dt);

        Vector3 p = Nokta(u), d = Nokta(u + 0.01f) - p;
        u += hiz * dt / Mathf.Max(1f, d.magnitude * 100f);
        if (u >= yol.Length - 1f)
        {
            Kondu = true;
            transform.SetPositionAndRotation(yol[yol.Length - 1], Quaternion.Euler(0f, transform.eulerAngles.y, 0f));
            npc.TavirDegistir(LeylekNpc.Tavir.Bekleme);
            return;
        }
        p = Nokta(u);
        Vector3 ileri = Nokta(u + 0.02f) - p, sonra = Nokta(u + 0.12f) - Nokta(u + 0.1f);
        float don = Vector3.SignedAngle(new Vector3(ileri.x, 0f, ileri.z), new Vector3(sonra.x, 0f, sonra.z), Vector3.up);
        yatma = Mathf.Lerp(yatma, Mathf.Clamp(-don * 2.2f, -42f, 42f), 1f - Mathf.Exp(-4f * dt));
        transform.SetPositionAndRotation(p, Quaternion.LookRotation(ileri) * Quaternion.AngleAxis(yatma, Vector3.forward));
        // Süzülürken susar
        if (Time.time >= sonrakiKanat && (hedef > hiz + 0.5f || ileri.y > 0.08f * ileri.magnitude))
        {
            sonrakiKanat = Time.time + kanatAraligi;
            SesCalar.CalYer(SesAdi.KanatVurus, p, 30f, 0.7f);
        }
    }

    Vector3 Nokta(float t) => YolNoktasi(yol, t);

    // Catmull-Rom
    public static Vector3 YolNoktasi(Vector3[] yol, float t)
    {
        int n = yol.Length, i = Mathf.Clamp((int)t, 0, n - 2);
        float f = Mathf.Clamp01(t - i);
        Vector3 a = yol[Mathf.Max(0, i - 1)], b = yol[i], c = yol[i + 1], d = yol[Mathf.Min(n - 1, i + 2)];
        return 0.5f * (2f * b + (c - a) * f + (2f * a - 5f * b + 4f * c - d) * (f * f) + (3f * b - a - 3f * c + d) * (f * f * f));
    }
}
