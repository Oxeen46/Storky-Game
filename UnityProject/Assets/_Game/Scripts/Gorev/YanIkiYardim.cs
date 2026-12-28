using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Yan görev 7-12'nin ortak küçük araçları: zemin ve deniz arama, düz renkli şekil, yol eğrisi, tablo çekimi
public static class YanIkiYardim
{
    const int maske = ~(1 << 2);
    static readonly int idRenk = Shader.PropertyToID("_Renk");
    static MaterialPropertyBlock degerler;

    // Zemin ve deniz
    public static float Yukseklik(float x, float z) =>
        Physics.Raycast(new Vector3(x, 400f, z), Vector3.down, out RaycastHit h, 450f, maske, QueryTriggerInteraction.Ignore) ? h.point.y : 0f;

    public static bool Deniz(Vector3 p) => Yukseklik(p.x, p.z) <= 0.3f;

    public static bool AcikDeniz(Vector3 p, float yaricap) =>
        Deniz(p) && Deniz(p + Vector3.right * yaricap) && Deniz(p - Vector3.right * yaricap) && Deniz(p + Vector3.forward * yaricap) && Deniz(p - Vector3.forward * yaricap);

    // Kıyının güney ucu: karadan güneye yürünür, denizin başladığı z (bulunamazsa false)
    public static bool KiyiZ(float x, float karadanZ, out float z)
    {
        for (z = karadanZ; z > karadanZ - 240f; z -= 4f)
            if (Deniz(new Vector3(x, 0f, z)) && Deniz(new Vector3(x, 0f, z - 10f)) && Deniz(new Vector3(x, 0f, z - 20f))) return true;
        z = karadanZ;
        return false;
    }

    // Çevredeki en alçak, başı açık kara noktası (çatıya ve eşyanın üstüne konmasın); bulunamazsa y = 0
    public static Vector3 SokakZemini(Vector3 merkez, float yaricap)
    {
        var secilen = new Vector3(merkez.x, 0f, merkez.z);
        float enIyi = float.MaxValue;
        for (float dx = -yaricap; dx <= yaricap; dx += 2f)
            for (float dz = -yaricap; dz <= yaricap; dz += 2f)
            {
                var p = new Vector3(merkez.x + dx, 0f, merkez.z + dz);
                p.y = Yukseklik(p.x, p.z);
                float puan = p.y + 0.08f * Mathf.Sqrt(dx * dx + dz * dz);
                if (p.y <= 0.3f || puan >= enIyi) continue;
                if (Physics.CheckCapsule(p + Vector3.up * 0.6f, p + Vector3.up * 1.5f, 0.4f, maske, QueryTriggerInteraction.Ignore)) continue;
                enIyi = puan;
                secilen = p;
            }
        return secilen;
    }

    // Poz yeri: grubun iki yanı uçuşa, önü fotoğrafçıya açık olsun. yon grubun baktığı yön
    public static Vector3 GenisYer(Vector3 merkez, float yaricap, float enYakin, out float yon)
    {
        Vector3 sokak = SokakZemini(merkez, 8f), secilen = sokak;
        float enIyi = float.MinValue;
        yon = 180f;
        for (float dx = -yaricap; dx <= yaricap; dx += 4f)
            for (float dz = -yaricap; dz <= yaricap; dz += 4f)
            {
                if (dx * dx + dz * dz < enYakin * enYakin) continue;     // işi verenin yanı boş kalır
                var p = new Vector3(merkez.x + dx, 0f, merkez.z + dz);
                p.y = Yukseklik(p.x, p.z);
                if (Mathf.Abs(p.y - sokak.y) > 2.5f) continue;
                for (float a = 0f; a < 360f; a += 22.5f)
                {
                    Vector3 on = Yon(a), yan = Yon(a + 90f), c = p + Vector3.up * 2f + on * 3.5f;
                    if (Physics.CheckSphere(c, 1.6f, maske, QueryTriggerInteraction.Ignore)) continue;
                    float onu = Aciklik(p + Vector3.up * 1.4f, on, 11f);
                    if (onu < 9f || Mathf.Abs(Yukseklik(p.x + on.x * 8f, p.z + on.z * 8f) - p.y) > 1.5f) continue;
                    float puan = Mathf.Min(Aciklik(c, yan, 25f), Aciklik(c, -yan, 25f)) + onu - 0.15f * Mathf.Sqrt(dx * dx + dz * dz);
                    if (puan <= enIyi) continue;
                    enIyi = puan;
                    secilen = p;
                    yon = a;
                }
            }
        return secilen;
    }

    static float Aciklik(Vector3 bas, Vector3 yon, float enFazla) =>
        Physics.Raycast(bas, yon, out RaycastHit h, enFazla, maske, QueryTriggerInteraction.Ignore) ? h.distance : enFazla;

    public static Vector3 Yon(float derece) => Quaternion.Euler(0f, derece, 0f) * Vector3.forward;

    // Nesneler
    public static Bounds Sinir(GameObject g)
    {
        Renderer[] cizici = g.GetComponentsInChildren<Renderer>();
        if (cizici.Length == 0) return new Bounds(g.transform.position, Vector3.zero);
        Bounds b = cizici[0].bounds;
        for (int i = 1; i < cizici.Length; i++) b.Encapsulate(cizici[i].bounds);
        return b;
    }

    // Modelin pivotu nerede olursa olsun altı verilen yüksekliğe gelir
    public static void TabanaOturt(GameObject g, float taban) => g.transform.position += Vector3.up * (taban - Sinir(g).min.y);

    public static void KatiligiKaldir(GameObject g)
    {
        foreach (Collider c in g.GetComponentsInChildren<Collider>(true)) c.enabled = false;
    }

    // Düz renkli, çarpışmasız şekil (görevin kendi malzemesiyle)
    public static Transform Sekil(PrimitiveType tur, Material malzeme, Color renk, Transform ata)
    {
        GameObject g = GameObject.CreatePrimitive(tur);
        Collider c = g.GetComponent<Collider>();
        c.enabled = false;
        Object.Destroy(c);
        var r = g.GetComponent<MeshRenderer>();
        r.sharedMaterial = malzeme;
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;
        Boya(r, renk);
        g.transform.SetParent(ata, false);
        return g.transform;
    }

    public static void Boya(Renderer r, Color renk)
    {
        degerler ??= new MaterialPropertyBlock();
        degerler.SetColor(idRenk, renk);
        r.SetPropertyBlock(degerler);
    }

    // Catmull-Rom: t = nokta sırası
    public static Vector3 Nokta(Vector3[] yol, float t)
    {
        int n = yol.Length, i = Mathf.Clamp((int)t, 0, n - 2);
        float f = Mathf.Clamp01(t - i);
        Vector3 a = yol[Mathf.Max(0, i - 1)], b = yol[i], c = yol[i + 1], d = yol[Mathf.Min(n - 1, i + 2)];
        return 0.5f * (2f * b + (c - a) * f + (2f * a - 5f * b + 4f * c - d) * (f * f) + (3f * b - a - 3f * c + d) * (f * f * f));
    }

    // Verilen yerden bir kare resim çeker; kamera hemen silinir, dokuyu çağıran bırakır
    public static RenderTexture Cek(Vector3 yer, Vector3 hedef, float gorus, int en, int boy)
    {
        var doku = new RenderTexture(en, boy, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { name = "Tablo" };
        var g = new GameObject("TabloKamerasi");
        var k = g.AddComponent<Camera>();
        if (Camera.main != null) k.CopyFrom(Camera.main);
        k.enabled = false;
        k.targetTexture = null;
        k.rect = new Rect(0f, 0f, 1f, 1f);
        k.aspect = (float)en / boy;
        k.fieldOfView = gorus;
        k.transform.SetPositionAndRotation(yer, Quaternion.LookRotation(hedef - yer));
        k.GetUniversalAdditionalCameraData().renderPostProcessing = true;
        var istek = new RenderPipeline.StandardRequest { destination = doku };
        if (RenderPipeline.SupportsRenderRequest(k, istek)) RenderPipeline.SubmitRenderRequest(k, istek);
        Object.Destroy(g);
        return doku;
    }
}
