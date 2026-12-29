using UnityEngine;

// Echo Rocks'ta Gus'ın uçuşu: oyuncunun önünde eşlik eder ya da kanyon yolunu izler; istenince bir hareketi
// gösterir ve ardında renkli iz bırakır. Oyuncunun hareketini AdaHareketOkur tanır.
public enum AdaHareket { Dalis, SolaYatis, SagaYatis, KeskinDonus, Tirmanis }

public class AdaGus : MonoBehaviour
{
    // Ayarlar (görev verir)
    public Transform storky;                // doluysa oyuncuya eşlik eder
    public Vector3[] yol;                   // doluysa yolu izler
    [Tooltip("Oyuncuya göre yeri: sağa, yukarı, öne (m). Yol uçuşunda yalnızca sağa payı kullanılır.")]
    public Vector3 yanOfset = new Vector3(4.5f, 1.5f, 12f);
    public float yolHizi = 11f, hareketSuresi = 1.7f;
    public Material izMalzemesi;

    // Durum
    public float U { get; private set; }
    public bool Oynuyor => gecen >= 0f;
    LeylekNpc npc;
    TrailRenderer iz;
    MaterialPropertyBlock renkDegeri;
    AdaHareket hareket;
    Vector3 temel;
    float yaw, gecen = -1f;
    bool kuruldu;

    // Kurulum
    void Start() => Kur();

    void Kur()
    {
        if (kuruldu) return;
        kuruldu = true;
        temel = transform.position;
        yaw = transform.eulerAngles.y;
        npc = GetComponent<LeylekNpc>();
        if (npc != null)
        {
            npc.UcanYap();
            npc.gorunmeMesafesi = 900f;
            npc.TavirDegistir(LeylekNpc.Tavir.Ucus);
        }
        iz = new GameObject("Iz").AddComponent<TrailRenderer>();
        iz.transform.SetParent(transform, false);
        iz.transform.localPosition = new Vector3(0f, 0.55f, -0.4f);
        iz.sharedMaterial = izMalzemesi;
        iz.time = 1.8f;
        iz.widthCurve = new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(1f, 0f));
        iz.minVertexDistance = 0.4f;
        iz.emitting = false;
        renkDegeri = new MaterialPropertyBlock();
    }

    // Yönetim
    public void Yerlestir(Vector3 yer, float yeniYaw)
    {
        Kur();
        temel = yer;
        yaw = yeniYaw;
        transform.SetPositionAndRotation(yer, Quaternion.Euler(0f, yeniYaw, 0f));
        iz.Clear();
    }

    // Yol uçuşunda verilen noktaya döner
    public void YolaKoy(float u)
    {
        Kur();
        U = u;
        Vector3 ileri = Nokta(u + 0.02f) - Nokta(u);
        float y = Mathf.Atan2(ileri.x, ileri.z) * Mathf.Rad2Deg;
        Yerlestir(Nokta(u) + Quaternion.Euler(0f, y, 0f) * Vector3.right * yanOfset.x, y);
    }

    public void Oynat(AdaHareket h, Color renk)
    {
        Kur();
        hareket = h;
        gecen = 0f;
        renkDegeri.SetColor("_Renk", renk);
        iz.SetPropertyBlock(renkDegeri);
        iz.Clear();
        iz.emitting = true;
    }

    // Akış
    void LateUpdate()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;
        Kur();
        if (yol != null && yol.Length > 1)
        {
            float boy = (Nokta(U + 0.01f) - Nokta(U)).magnitude * 100f;
            U = Mathf.Min(yol.Length - 1f, U + yolHizi * dt / Mathf.Max(1f, boy));
            Vector3 p = Nokta(U), ileri = U < yol.Length - 1.05f ? Nokta(U + 0.02f) - p : p - Nokta(U - 0.02f);
            yaw = Mathf.LerpAngle(yaw, Mathf.Atan2(ileri.x, ileri.z) * Mathf.Rad2Deg, 1f - Mathf.Exp(-6f * dt));
            temel = Vector3.Lerp(temel, p + Quaternion.Euler(0f, yaw, 0f) * Vector3.right * yanOfset.x, 1f - Mathf.Exp(-8f * dt));
        }
        else if (storky != null)
        {
            yaw = Mathf.LerpAngle(yaw, storky.eulerAngles.y, 1f - Mathf.Exp(-2.5f * dt));
            temel = Vector3.Lerp(temel, storky.position + Quaternion.Euler(0f, yaw, 0f) * yanOfset, 1f - Mathf.Exp(-8f * dt));
        }

        Vector3 ek = Vector3.up * (Mathf.Sin(Time.time * 2f) * 0.25f);
        Quaternion donus = Quaternion.identity;
        if (gecen >= 0f)
        {
            gecen += dt;
            float t = Mathf.Clamp01(gecen / hareketSuresi), s = Mathf.Sin(t * Mathf.PI), tam = t * Mathf.PI * 2f;
            switch (hareket)
            {
                case AdaHareket.Dalis: ek += Vector3.down * (7f * s); donus = Quaternion.Euler(40f * Mathf.Sin(tam), 0f, 0f); break;
                case AdaHareket.Tirmanis: ek += Vector3.up * (7f * s); donus = Quaternion.Euler(-40f * Mathf.Sin(tam), 0f, 0f); break;
                case AdaHareket.SolaYatis: ek += Vector3.left * (4f * s); donus = Quaternion.Euler(0f, 0f, 50f * s); break;
                case AdaHareket.SagaYatis: ek += Vector3.right * (4f * s); donus = Quaternion.Euler(0f, 0f, -50f * s); break;
                default:
                    ek += new Vector3(1f - Mathf.Cos(tam), 0f, Mathf.Sin(tam)) * 4f;
                    donus = Quaternion.Euler(0f, t * 360f, 0f) * Quaternion.Euler(0f, 0f, -45f * s);
                    break;
            }
            if (t >= 1f)
            {
                gecen = -1f;
                iz.emitting = false;
            }
        }
        Quaternion bas = Quaternion.Euler(0f, yaw, 0f);
        transform.SetPositionAndRotation(temel + bas * ek, bas * donus);
    }

    // Catmull-Rom
    Vector3 Nokta(float t)
    {
        int n = yol.Length, i = Mathf.Clamp((int)t, 0, n - 2);
        float f = Mathf.Clamp01(t - i);
        Vector3 a = yol[Mathf.Max(0, i - 1)], b = yol[i], c = yol[i + 1], d = yol[Mathf.Min(n - 1, i + 2)];
        return 0.5f * (2f * b + (c - a) * f + (2f * a - 5f * b + 4f * c - d) * (f * f) + (3f * b - a - 3f * c + d) * (f * f * f));
    }
}

// Oyuncunun uçuşundan hareket tanır: hareket kısa süre sürünce bir kez bildirilir; aynısı için önce bırakılmalıdır
public class AdaHareketOkur
{
    // Eşikler
    const float keskinDonusHizi = 112f, yatisDonusSiniri = 105f, yatisAcisi = 27f, dalisAcisi = 25f, tirmanisAcisi = 22f, tirmanisHizi = 5f;
    const float tutmaSuresi = 0.4f, bosSuresi = 0.25f;

    // Durum
    float oncekiYaw, donusHizi, tutma, bos;
    AdaHareket? aday, son;

    public void Sifirla(LeylekHareket l)
    {
        oncekiYaw = l.Yaw;
        donusHizi = tutma = bos = 0f;
        aday = son = null;
    }

    public AdaHareket? Oku(LeylekHareket l, float dt)
    {
        if (dt <= 0f) return null;
        donusHizi = Mathf.Lerp(donusHizi, Mathf.Abs(Mathf.DeltaAngle(oncekiYaw, l.Yaw)) / dt, 1f - Mathf.Exp(-15f * dt));
        oncekiYaw = l.Yaw;

        AdaHareket? h = null;
        if (l.AnlikDurum == LeylekHareket.Durum.Ucus)
        {
            if (donusHizi > keskinDonusHizi) h = AdaHareket.KeskinDonus;
            else if (l.Pitch < -dalisAcisi) h = AdaHareket.Dalis;
            else if (l.Pitch > tirmanisAcisi) h = AdaHareket.Tirmanis;
            else if (l.Yatis < -yatisAcisi && donusHizi < yatisDonusSiniri) h = AdaHareket.SolaYatis;
            else if (l.Yatis > yatisAcisi && donusHizi < yatisDonusSiniri) h = AdaHareket.SagaYatis;
            else if (l.DikeyHiz > tirmanisHizi && l.TermikOrani <= 0f) h = AdaHareket.Tirmanis;
        }
        if (h == null)
        {
            bos += dt;
            if (bos > bosSuresi) son = null;
            aday = null;
            tutma = 0f;
            return null;
        }
        bos = 0f;
        if (h != aday) { aday = h; tutma = 0f; }
        tutma += dt;
        if (tutma < tutmaSuresi || h == son) return null;
        son = h;
        return h;
    }
}
