using UnityEngine;

// Liman canavarının izi (Yan görev 7): suyun yüzünde koyu gölge ve köpük kabarcıkları. Görev yerini ve yönünü verir.
public class YanLimanIzi : MonoBehaviour
{
    // Görev verir
    public Vector3 yer, yon = Vector3.forward;
    public float buyukluk = 1f;
    public bool sutun, kapali;          // sutun: uzaktan görünsün diye yükselen kabarcıklar

    // Ayarlar
    [SerializeField] int adet = 90;
    [SerializeField] float omur = 1.8f, siklik = 16f;

    // Durum
    static readonly Color kopuk = new Color(0.85f, 0.96f, 1f), golgeRengi = new Color(0.04f, 0.13f, 0.19f);
    Transform[] kabarciklar;
    float[] yaslar, boylar;
    Vector3[] hizlar;
    Transform golge;
    float birikim;
    int sira;

    public void Kur(Material malzeme)
    {
        kabarciklar = new Transform[adet];
        yaslar = new float[adet];
        boylar = new float[adet];
        hizlar = new Vector3[adet];
        for (int i = 0; i < adet; i++)
        {
            kabarciklar[i] = YanIkiYardim.Sekil(PrimitiveType.Sphere, malzeme, kopuk, transform);
            kabarciklar[i].gameObject.SetActive(false);
        }
        golge = YanIkiYardim.Sekil(PrimitiveType.Sphere, malzeme, golgeRengi, transform);
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f || kabarciklar == null) return;

        golge.gameObject.SetActive(!kapali);
        float salinim = 1f + 0.08f * Mathf.Sin(Time.time * 2.3f);
        Vector3 ileri = new Vector3(yon.x, 0f, yon.z);
        golge.SetPositionAndRotation(new Vector3(yer.x, 0.06f, yer.z), ileri.sqrMagnitude > 1e-6f ? Quaternion.LookRotation(ileri) : golge.rotation);
        golge.localScale = new Vector3(3.6f * buyukluk * salinim, 0.12f, 6.5f * buyukluk / salinim);

        birikim += kapali ? 0f : dt * siklik * buyukluk * (sutun ? 2f : 1f);
        for (; birikim >= 1f; birikim -= 1f) Dogur();

        for (int i = 0; i < kabarciklar.Length; i++)
        {
            Transform k = kabarciklar[i];
            if (!k.gameObject.activeSelf) continue;
            yaslar[i] += dt / omur;
            if (yaslar[i] >= 1f) { k.gameObject.SetActive(false); continue; }
            k.position += hizlar[i] * dt;
            k.localScale = Vector3.one * (boylar[i] * Mathf.Sin(yaslar[i] * Mathf.PI));
        }
    }

    void Dogur()
    {
        int i = sira;
        sira = (sira + 1) % kabarciklar.Length;
        Vector2 r = Random.insideUnitCircle * (2.2f * buyukluk);
        bool yuksek = sutun && (i & 1) == 0;
        if (yuksek) r *= 0.3f;
        kabarciklar[i].position = new Vector3(yer.x + r.x, 0.1f, yer.z + r.y);
        hizlar[i] = Vector3.up * (yuksek ? Random.Range(5f, 9f) : Random.Range(0.1f, 0.5f));
        boylar[i] = Random.Range(0.25f, 0.75f) * (yuksek ? 1.4f : 1f);
        yaslar[i] = 0f;
        kabarciklar[i].localScale = Vector3.zero;
        kabarciklar[i].gameObject.SetActive(true);
    }
}
