using UnityEngine;

// Posta kutusuna uzun iple bağlı üç balon; rüzgârda ağır ağır sallanır. Evleri ve kapıları renginden tanıtır (Görev 2 ve 7).
public class BalonDemeti : MonoBehaviour
{
    // Ayarlar
    const float dugumBoyu = 1.32f, balonBoyu = 1.35f;                   // ipin bağlandığı yükseklik, balonun ölçeği
    static readonly Vector3[] ipler = { new Vector3(-9f, 1.9f, 0f), new Vector3(3f, 3.1f, 120f), new Vector3(12f, 2.3f, 245f) };   // eğim, ip boyu, yön

    // Durum
    readonly Transform[] kollar = new Transform[3];
    float faz;

    // kutu ve balon kalıpları konulmuş olarak gelir; kutu zeminde durur
    public static BalonDemeti Kur(GameObject kutu, System.Func<GameObject> balonKoy, Material ipMalzemesi)
    {
        var d = kutu.AddComponent<BalonDemeti>();
        d.faz = kutu.transform.position.x * 0.7f;
        for (int i = 0; i < ipler.Length; i++)
        {
            Transform kol = d.kollar[i] = new GameObject("Ip").transform;
            kol.SetParent(kutu.transform, false);
            kol.localPosition = Vector3.up * dugumBoyu;
            Transform ip = YanIkiYardim.Sekil(PrimitiveType.Cylinder, ipMalzemesi, new Color(0.95f, 0.93f, 0.86f), kol);
            ip.localPosition = Vector3.up * (ipler[i].y * 0.5f);
            ip.localScale = new Vector3(0.028f, ipler[i].y * 0.5f, 0.028f);
            Transform b = balonKoy().transform;
            foreach (Collider c in b.GetComponentsInChildren<Collider>()) c.enabled = false;
            b.SetParent(kol, false);
            b.localPosition = Vector3.up * ipler[i].y;
            b.localRotation = Quaternion.Euler(0f, ipler[i].z, 0f);
            b.localScale = Vector3.one * balonBoyu;
        }
        d.Update();
        return d;
    }

    // Balonlar düğümün çevresinde salınır (üç buçuk saniyede bir gidip gelir)
    void Update()
    {
        for (int i = 0; i < kollar.Length; i++)
        {
            float t = Time.time * (1.8f + i * 0.17f) + faz + i * 1.9f;
            kollar[i].localRotation = Quaternion.Euler(4.5f * Mathf.Sin(t * 0.8f + 1f) + 3f, 0f, ipler[i].x + 6f * Mathf.Sin(t));
        }
    }
}
