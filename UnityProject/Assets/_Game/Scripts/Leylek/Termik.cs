using System.Collections.Generic;
using UnityEngine;

// Termik prototipi (KARARLAR "Stamina ve termik"): dikey silindir; içinde yavaşça tepeye yükselinir, itme tepedeki son metrelerde söner.
// Nesnenin konumu termiğin tabanıdır (zemine konur). Asıl görünüşü (bulut, tüy, toz) yok; deneme için ince halkalar çizer.
// Leylek termiğe girince taban noktası checkpoint olur.
public class Termik : MonoBehaviour
{
    // Ayarlar
    [Header("Ayarlar")]
    [Tooltip("Silindirin çapı (m). En küçük termik 32 m (Safa, Oturum 18).")]
    [Range(32f, 80f)] public float cap = 32f;
    [Tooltip("Tabandan tepeye yükseklik (m). Ana ada ~90, keşif adası ~50, kayalık ~40.")]
    public float yukseklik = 90f;
    [Tooltip("İçinde asılıyken net yükselme (m/s). Yalnızca yükseklik verir; leyleğin hızına dokunmaz.")]
    public float guc = 15f;
    [Tooltip("İtme tepedeki bu kadar metrede kademeli söner (m).")]
    public float sonmeMesafesi = 10f;
    [Tooltip("Kenarda gücün kalan oranı (merkezde 1). 1: kenarda da merkezle aynı güç.")]
    [Range(0f, 1f)] public float kenarOrani = 1f;

    // Deneme görünüşü
    [Header("Deneme görünüşü")]
    public bool halkalariGoster = true;
    public Color halkaRengi = new Color(1f, 0.85f, 0.3f, 0.7f);
    public int halkaSayisi = 6;

    // Bütün termikler (leylek buradan sorar)
    static readonly List<Termik> hepsi = new List<Termik>();
    public Vector3 Taban => transform.position;

    // Yaşam döngüsü
    void OnEnable() => hepsi.Add(this);
    void OnDisable() => hepsi.Remove(this);

    void Start()
    {
        if (halkalariGoster) HalkalariKur();
    }

    // İtme oranı: 0 dışarıda, 1 merkezde ve tepeden uzakta
    public float Oran(Vector3 konum)
    {
        Vector3 taban = Taban;
        float yer = konum.y - taban.y;
        if (yer < -2f || yer > yukseklik) return 0f;
        float r = cap * 0.5f;
        float uzaklik = new Vector2(konum.x - taban.x, konum.z - taban.z).magnitude;
        if (uzaklik > r) return 0f;
        float kenar = Mathf.Lerp(1f, kenarOrani, uzaklik / r);
        float tepe = Mathf.Clamp01((yukseklik - yer) / Mathf.Max(0.01f, sonmeMesafesi));
        return kenar * tepe;
    }

    // Konumdaki en güçlü termik
    public static Termik Bul(Vector3 konum, out float oran)
    {
        Termik enIyi = null;
        oran = 0f;
        for (int i = 0; i < hepsi.Count; i++)
        {
            float o = hepsi[i].Oran(konum);
            if (o > oran) { oran = o; enIyi = hepsi[i]; }
        }
        return enIyi;
    }

    // Deneme halkaları (oyunda kalmayacak)
    void HalkalariKur()
    {
        var mat = new Material(Shader.Find("Sprites/Default"));
        int adim = 40;
        float r = cap * 0.5f;
        for (int h = 0; h <= halkaSayisi; h++)
        {
            float y = yukseklik * h / Mathf.Max(1, halkaSayisi);
            var go = new GameObject("Halka" + h);
            go.transform.SetParent(transform, false);
            var lr = go.AddComponent<LineRenderer>();
            lr.sharedMaterial = mat;
            lr.useWorldSpace = false;
            lr.loop = true;
            lr.widthMultiplier = 0.15f;
            lr.startColor = lr.endColor = halkaRengi;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.positionCount = adim;
            for (int i = 0; i < adim; i++)
            {
                float a = i * Mathf.PI * 2f / adim;
                lr.SetPosition(i, new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r));
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = halkaRengi;
        Vector3 t = Taban;
        float r = cap * 0.5f;
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.PI * 0.5f;
            Vector3 d = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
            Gizmos.DrawLine(t + d, t + d + Vector3.up * yukseklik);
        }
    }
}
