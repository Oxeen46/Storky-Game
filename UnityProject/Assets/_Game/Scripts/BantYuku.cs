using UnityEngine;

// Taşıma bandının üstündeki yükler (kundaklar): eşit aralıkla ilerler, bandın sonunda başa döner. İki uç kapağın içindedir.
// Yükler bu nesnenin çocuklarıdır; bant yerel x yönünde akar. Hız bant materyalinin hızıyla aynıdır.
public class BantYuku : MonoBehaviour
{
    // Ayarlar
    [Tooltip("Yüklerin gittiği yol (m); nesne yolun ortasındadır.")]
    public float boy = 8f;
    [Tooltip("Hız (m/sn).")]
    public float hiz = 0.45f;

    // Yükler
    Transform[] yukler;

    void Awake()
    {
        yukler = new Transform[transform.childCount];
        for (int i = 0; i < yukler.Length; i++) yukler[i] = transform.GetChild(i);
    }

    void Update()
    {
        float aralik = boy / Mathf.Max(1, yukler.Length), yol = Mathf.Repeat(Time.time * hiz, boy);
        for (int i = 0; i < yukler.Length; i++)
        {
            Vector3 p = yukler[i].localPosition;
            p.x = Mathf.Repeat(i * aralik + yol, boy) - boy * 0.5f;
            yukler[i].localPosition = p;
        }
    }
}
