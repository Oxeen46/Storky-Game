using UnityEngine;

// Eşyanın hareketli parçası: volan, çark, bağlantı kolu, sallanan eşya, suda yüzen tekne (KARAKTERLER bölüm 3).
// Açı ortak saatten hesaplanır: birbirine bağlı parçalar hep uyumlu kalır. Ekranda değilken çalışmaz.
public class EsyaHareketi : MonoBehaviour
{
    public enum Tur { Don, Daire, Kizak, Biyel, Salla, Yuz }

    // Ayarlar
    public Tur tur;
    [Tooltip("Dönme ekseni (üst nesneye göre).")]
    public Vector3 eksen = Vector3.forward;
    [Tooltip("Don, Daire, Kizak, Biyel: derece/sn. Salla, Yuz: bir gidiş gelişin süresi (sn).")]
    public float hiz = 40f;
    [Tooltip("Daire, Kizak, Biyel: krank yarıçapı (m). Salla: en büyük açı (derece). Yuz: yükselme (m).")]
    public float genlik = 0.2f;
    [Tooltip("Kizak, Biyel: kolun boyu (m). Yuz: yan yatma (derece).")]
    public float boy = 0.5f;
    [Tooltip("Aynı anda sallanmasınlar diye yerine göre kayar.")]
    public bool yereGoreFaz;

    // Durum
    Vector3 yer0;
    Quaternion don0;
    float faz;

    void Awake()
    {
        yer0 = transform.localPosition;
        don0 = transform.localRotation;
        Vector3 k = transform.position;
        faz = yereGoreFaz ? Mathf.Repeat(k.x * 0.137f + k.z * 0.219f, 1f) : 0f;
        Renderer r = GetComponent<Renderer>();
        if (r != null) enabled = r.isVisible;
    }

    void OnBecameVisible() => enabled = true;
    void OnBecameInvisible() => enabled = false;

    void Update()
    {
        float t = Time.time;
        switch (tur)
        {
            case Tur.Don:
                transform.localRotation = Quaternion.AngleAxis(Mathf.Repeat(t * hiz, 360f), eksen) * don0;
                break;
            case Tur.Daire:
            {
                float a = Aci(t);
                transform.localPosition = yer0 + new Vector3(Mathf.Cos(a) - 1f, Mathf.Sin(a), 0f) * genlik;
                break;
            }
            case Tur.Kizak:
            {
                // krank-biyel: kızağın krank merkezine uzaklığı
                float a = Aci(t), s = genlik * Mathf.Sin(a);
                float x = genlik * Mathf.Cos(a) - Mathf.Sqrt(boy * boy - s * s);
                transform.localPosition = yer0 + Vector3.right * (x - (genlik - boy));
                break;
            }
            case Tur.Biyel:
            {
                float a = Aci(t);
                transform.localPosition = yer0 + new Vector3(Mathf.Cos(a) - 1f, Mathf.Sin(a), 0f) * genlik;
                transform.localRotation = Quaternion.AngleAxis(Mathf.Asin(genlik * Mathf.Sin(a) / boy) * Mathf.Rad2Deg, Vector3.forward) * don0;
                break;
            }
            case Tur.Salla:
                transform.localRotation = Quaternion.AngleAxis(genlik * Mathf.Sin((t / hiz + faz) * 2f * Mathf.PI), eksen) * don0;
                break;
            case Tur.Yuz:
            {
                float a = (t / hiz + faz) * 2f * Mathf.PI;
                transform.localPosition = yer0 + Vector3.up * (genlik * Mathf.Sin(a));
                transform.localRotation = don0 * Quaternion.Euler(0.5f * boy * Mathf.Sin(a * 0.73f + 1f), 0f, boy * Mathf.Sin(a * 0.61f));
                break;
            }
        }
    }

    float Aci(float t) => Mathf.Repeat(t * hiz, 360f) * Mathf.Deg2Rad;
}
