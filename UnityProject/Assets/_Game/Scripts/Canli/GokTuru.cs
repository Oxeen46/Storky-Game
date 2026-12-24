using UnityEngine;

// Gökyüzünde uçan kuş: merkez çevresinde dalgalı bir halka çizer, dönüşe göre yatar; arada kanat çırpar, arada süzülür.
public class GokTuru : MonoBehaviour
{
    // Ayarlar
    public Vector3 merkez;
    public Vector2 yaricap = new Vector2(120f, 80f);
    [Tooltip("Yükseklik oynaması (m).")]
    public float dalga = 8f;
    [Tooltip("m/sn")]
    public float hiz = 9f;
    [Tooltip("Tur saat yönünde mi.")]
    public bool ters;
    [Range(0f, 1f)] public float faz;
    [Tooltip("Sürüde öndekine göre yeri (m): sağ, yukarı, ileri.")]
    public Vector3 sapma;
    [Tooltip("Çırpma ve süzülme süresi (sn).")]
    public Vector2 cirpmaSuzulme = new Vector2(3f, 5f);
    public string cirpma = "KanatCirpma", suzulme = "Suzulme";

    const float gizliAdim = 0.4f;

    // Durum
    Animator anim;
    Canli canli;
    float aci, sonraki, birikenSure;
    bool cirpiyor;

    void Awake()
    {
        anim = GetComponent<Animator>();
        canli = GetComponent<Canli>();
        aci = faz * Mathf.PI * 2f;
    }

    void OnEnable()
    {
        transform.position = Yer(aci) + sapma;
        cirpiyor = false;
        sonraki = 0f;
    }

    void Update()
    {
        // Görünmeyen kuş seyrek ilerler
        birikenSure += Time.deltaTime;
        if (canli != null && canli.Seviye == Canli.Duzey.Gizli && birikenSure < gizliAdim) return;
        float dt = birikenSure, yon = ters ? -1f : 1f;
        birikenSure = 0f;
        float r = Mathf.Max(5f, (Yer(aci + 0.01f) - Yer(aci - 0.01f)).magnitude / 0.02f);
        aci = Mathf.Repeat(aci + yon * hiz / r * dt, Mathf.PI * 2f);
        Vector3 p = Yer(aci), ileri = Yer(aci + yon * 0.03f) - p, once = p - Yer(aci - yon * 0.03f);
        float yatma = Mathf.Clamp(-Vector3.SignedAngle(once, ileri, Vector3.up) * 9f, -32f, 32f);
        if (sapma != Vector3.zero)
        {
            float t = Time.time * 0.6f + sapma.x * 1.7f;
            Vector3 oynama = new Vector3(Mathf.Sin(t), Mathf.Sin(t * 1.3f + 1f), Mathf.Sin(t * 0.7f + 2f)) * 0.35f;
            p += Quaternion.LookRotation(new Vector3(ileri.x, 0f, ileri.z)) * (sapma + oynama);
        }
        transform.SetPositionAndRotation(p, Quaternion.LookRotation(ileri) * Quaternion.AngleAxis(yatma, Vector3.forward));

        if (Time.time < sonraki) return;
        cirpiyor = !cirpiyor;
        sonraki = Time.time + (cirpiyor ? cirpmaSuzulme.x : cirpmaSuzulme.y) * Random.Range(0.7f, 1.3f);
        if (anim.enabled) anim.CrossFadeInFixedTime(cirpiyor ? cirpma : suzulme, 0.35f, 0);
    }

    Vector3 Yer(float a)
    {
        float e = 1f + 0.16f * Mathf.Sin(a * 2f + faz * 9f) + 0.07f * Mathf.Sin(a * 3f + faz * 4f);
        return merkez + new Vector3(Mathf.Cos(a) * yaricap.x * e, Mathf.Sin(a * 3f + faz * 6f) * dalga, Mathf.Sin(a) * yaricap.y * e);
    }
}
