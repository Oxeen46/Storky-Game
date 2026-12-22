using UnityEngine;

// Giriş kemerinin tabelasında alanın adını iki yüzde yazar. Ad yerleşim planından gelir (haritadaki adla aynı özel ad);
// DunyaDizici ekler. Yazı nesneleri sahneye kaydedilmez, açılınca kurulur.
[ExecuteAlways]
public class TabelaYazisi : MonoBehaviour
{
    // Ayarlar
    public string yazi;
    [Tooltip("Materials/TabelaYazi; çalışırken yazı tipinin atlasıyla bir kopyası kullanılır.")]
    public Material kaynakMalzeme;
    [Tooltip("Tabela yüzünün ortası (modele göre, ön yüz) ve yazının sığacağı alan, metre.")]
    public Vector3 yuz = new Vector3(0f, 2.33f, 0.056f);
    public Vector2 alan = new Vector2(0.56f, 0.1f);
    public Color renk = new Color(0.09f, 0.16f, 0.3f);
    [Tooltip("Yazı bu uzaklıktan sonra çizilmez (m).")]
    public float gorusUzakligi = 60f;

    // Paylaşılanlar
    const int harfBoyu = 72;
    static Font font;
    static Material malzeme;

    // Kurulan yazılar
    readonly MeshRenderer[] yuzler = new MeshRenderer[2];

    void OnEnable()
    {
        if (string.IsNullOrEmpty(yazi) || kaynakMalzeme == null || yuzler[0] != null) return;
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (malzeme == null) malzeme = new Material(kaynakMalzeme) { hideFlags = HideFlags.HideAndDontSave };
        malzeme.mainTexture = font.material.mainTexture;
        Font.textureRebuilt += AtlasYenilendi;
        for (int i = 0; i < 2; i++) yuzler[i] = Kur(i == 0 ? 1f : -1f);
    }

    void OnDisable()
    {
        Font.textureRebuilt -= AtlasYenilendi;
        foreach (MeshRenderer r in yuzler)
            if (r != null) { if (Application.isPlaying) Destroy(r.gameObject); else DestroyImmediate(r.gameObject); }
    }

    static void AtlasYenilendi(Font f)
    {
        if (f == font && malzeme != null) malzeme.mainTexture = f.material.mainTexture;
    }

    MeshRenderer Kur(float yon)
    {
        var go = new GameObject("Yazi") { hideFlags = HideFlags.DontSave };
        go.transform.SetParent(transform, false);
        go.transform.localPosition = new Vector3(yuz.x, yuz.y, yuz.z * yon);
        go.transform.localRotation = Quaternion.Euler(0f, yon > 0f ? 180f : 0f, 0f);   // TextMesh -Z'den okunur

        var t = go.AddComponent<TextMesh>();
        t.font = font; t.text = yazi; t.fontSize = harfBoyu; t.fontStyle = FontStyle.Bold;
        t.anchor = TextAnchor.MiddleCenter; t.alignment = TextAlignment.Center; t.color = renk; t.characterSize = 0.1f;

        // yazı alana sığacak kadar büyür: eni metnin ölçüsünden, boyu harf yüksekliğinden
        float en = 0f;
        font.RequestCharactersInTexture(yazi, harfBoyu, FontStyle.Bold);
        foreach (char c in yazi) if (font.GetCharacterInfo(c, out CharacterInfo b, harfBoyu, FontStyle.Bold)) en += b.advance;
        en *= 0.01f;
        float boy = harfBoyu * 0.01f;
        go.transform.localScale = Vector3.one * Mathf.Min(alan.x / Mathf.Max(en, 0.01f), alan.y / boy);

        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = malzeme;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        return r;
    }
}
