using UnityEngine;

// Eşyanın hareketli parçası: volan, çark, bağlantı kolu, sallanan eşya, suda yüzen tekne, bant yükü, alev, lamba (KARAKTERLER bölüm 3).
// Hareketli eşyaya konulmaz (KARARLAR "Konma"): LeylekHareket bu bileşene bakar.
// Açı ortak saatten hesaplanır: birbirine bağlı parçalar hep uyumlu kalır. Ekranda değilken çalışmaz.
public class EsyaHareketi : MonoBehaviour
{
    public enum Tur { Don, Daire, Kizak, Biyel, Salla, Yuz, Kay, Alev, YanSon }

    // Ayarlar
    public Tur tur;
    [Tooltip("Dönme ekseni (üst nesneye göre).")]
    public Vector3 eksen = Vector3.forward;
    [Tooltip("Don, Daire, Kizak, Biyel: derece/sn. Salla, Yuz, Alev, YanSon: bir turun süresi (sn). Kay: m/sn.")]
    public float hiz = 40f;
    [Tooltip("Daire, Kizak, Biyel: krank yarıçapı (m). Salla: en büyük açı (derece). Yuz: yükselme (m).")]
    public float genlik = 0.2f;
    [Tooltip("Kizak, Biyel: kolun boyu (m). Yuz: yan yatma (derece). Kay: başa dönene kadar gidilen yol (m).")]
    public float boy = 0.5f;
    [Tooltip("Salla: altı sallanıştan sonra bu kadar durur (sn); 0 ise hep sallanır.")]
    public float mola;
    [Tooltip("Yuz: suya bu kadar gömülür; yatınca altı görünmez (m).")]
    public float gomme;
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
        if (tur == Tur.Yuz) yer0.y -= genlik + gomme;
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
            {
                // mola varsa: altı sallanış, yavaşça başlar ve söner
                float a = t / hiz + faz, guc = 1f;
                if (mola > 0f)
                {
                    a = Mathf.Repeat(t, 6f * hiz + mola) / hiz;
                    guc = Mathf.Clamp01(a) * Mathf.Clamp01((6f - a) * 0.4f);
                }
                transform.localRotation = Quaternion.AngleAxis(guc * genlik * Mathf.Sin(a * 2f * Mathf.PI), eksen) * don0;
                break;
            }
            case Tur.Kay:
                transform.localPosition = yer0 + eksen * Mathf.Repeat(t * hiz, boy);
                break;
            case Tur.Alev:
            {
                float a = (t / hiz + faz) * 2f * Mathf.PI;
                float boyu = 1f + genlik * (0.6f * Mathf.Sin(a) + 0.4f * Mathf.Sin(a * 2.7f + 1f));
                transform.localScale = new Vector3(1f + 0.06f * Mathf.Sin(a * 1.7f), boyu, 1f);
                break;
            }
            case Tur.YanSon:
                // yanan hâli lambadan biraz büyüktür; sönünce lambanın içine girer
                transform.localScale = Vector3.one * (Mathf.Repeat(t / hiz + faz, 1f) < genlik ? 1f : 0.4f);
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

    // Salla: kaçıncı sallanışın neresinde (OrtamSesleri gıcırtıyı bununla tam ucunda çalar)
    public float Evre => Time.time / hiz + faz;

    float Aci(float t) => Mathf.Repeat(t * hiz, 360f) * Mathf.Deg2Rad;
}
