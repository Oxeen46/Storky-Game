using UnityEngine;

// Biten yan görev 4'ün kalıcısı: altı yavru iskelede sırayla suya atlar, yüzer, yerine döner.
public class YanYavrular : MonoBehaviour
{
    // Ayarlar (GorevYonetici verir)
    public Transform[] yavrular;
    public Vector3[] yuvalar;
    public Vector3 su;
    public float aralik = 2.5f, atlamaSuresi = 0.7f, yuzmeSuresi = 4f, donusSuresi = 1.8f, bekleme = 3f;

    void Update()
    {
        float tur = yavrular.Length * aralik + atlamaSuresi + yuzmeSuresi + donusSuresi + bekleme;
        float t = Mathf.Repeat(Time.time, tur);
        for (int i = 0; i < yavrular.Length; i++)
        {
            if (yavrular[i] == null) continue;
            float s = t - i * aralik;
            Vector3 yuva = yuvalar[i], suda = su + new Vector3((i % 3 - 1) * 0.6f, 0f, (i / 3) * 0.6f), p = yuva, bak = suda - yuva;
            if (s > 0f && s < atlamaSuresi)
            {
                float f = s / atlamaSuresi;
                p = Vector3.Lerp(yuva, suda, f) + Vector3.up * Mathf.Sin(f * Mathf.PI) * 0.9f;
            }
            else if (s >= atlamaSuresi && s < atlamaSuresi + yuzmeSuresi)
                p = suda + Vector3.up * Mathf.Sin(Time.time * 4f + i) * 0.04f;
            else if (s >= atlamaSuresi + yuzmeSuresi && s < atlamaSuresi + yuzmeSuresi + donusSuresi)
            {
                p = Vector3.Lerp(suda, yuva, (s - atlamaSuresi - yuzmeSuresi) / donusSuresi);
                p.y += Mathf.Abs(Mathf.Sin(Time.time * 11f + i)) * 0.1f;
                bak = -bak;
            }
            // Suya değdiği kare
            if (s >= atlamaSuresi && s - Time.deltaTime < atlamaSuresi) SesCalar.CalYer(SesAdi.SuyaDusme, suda, 25f, 0.4f, 1.6f);
            if (s >= 0f && s - Time.deltaTime < 0f) SesCalar.CalYer(SesAdi.OrdekYavrusu, yuva, 30f, 0.8f);
            bak.y = 0f;
            yavrular[i].position = p;
            if (bak.sqrMagnitude > 0.01f) yavrular[i].rotation = Quaternion.LookRotation(bak);
        }
    }
}
