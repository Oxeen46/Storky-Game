using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;

// FPS sayacı (test derlemeleri): sağ üst köşede küçük, yarı saydam. Basit görünüm "FPS 143";
// ayrıntılı görünüm altına 1% low, kare süreleri, işlemci/ekran kartı süreleri ve takılma sayısını ekler.
// Görsel ağaç kodla kurulur; tıklamayı engellemez. Değerler KareOlcer'den okunur, yazılar 0,5 sn'de bir yenilenir.
[RequireComponent(typeof(UIDocument))]
public class FpsSayaci : MonoBehaviour
{
    // Ayarlar
    [SerializeField, Min(0.1f)] float yenilemeAraligi = 0.5f;
    [SerializeField] int yaziBoyu = 15;
    [SerializeField] int ustBosluk = 8;
    [SerializeField] int sagBosluk = 8;
    [SerializeField] Color zemin = new Color(0.04f, 0.05f, 0.07f, 0.6f);
    [SerializeField] Color yaziRengi = new Color(0.95f, 0.97f, 1f, 1f);

    // Arayüz
    VisualElement kutu;
    Label basitYazi, ayrintiYazi;
    string fpsEtiketi, low1Etiketi, low01Etiketi, kareEtiketi, islemciEtiketi, takilmaEtiketi;
    readonly StringBuilder yapici = new StringBuilder(256);
    float sonYenileme;

    // Kurulum
    void OnEnable()
    {
        VisualElement koku = GetComponent<UIDocument>().rootVisualElement;
        koku.pickingMode = PickingMode.Ignore;
        koku.focusable = false;

        fpsEtiketi = Metinler.Al("fps.fps");
        low1Etiketi = Metinler.Al("fps.low1");
        low01Etiketi = Metinler.Al("fps.low01");
        kareEtiketi = Metinler.Al("fps.kare");
        islemciEtiketi = Metinler.Al("fps.islemci");
        takilmaEtiketi = Metinler.Al("fps.takilma");

        kutu = new VisualElement { pickingMode = PickingMode.Ignore, focusable = false };
        kutu.style.position = Position.Absolute;
        kutu.style.top = ustBosluk;
        kutu.style.right = sagBosluk;
        kutu.style.paddingTop = 4f;
        kutu.style.paddingBottom = 4f;
        kutu.style.paddingLeft = 8f;
        kutu.style.paddingRight = 8f;
        kutu.style.backgroundColor = zemin;
        kutu.style.borderTopLeftRadius = 6f;
        kutu.style.borderTopRightRadius = 6f;
        kutu.style.borderBottomLeftRadius = 6f;
        kutu.style.borderBottomRightRadius = 6f;

        basitYazi = YaziKur(true);
        ayrintiYazi = YaziKur(false);
        kutu.Add(basitYazi);
        kutu.Add(ayrintiYazi);
        koku.Add(kutu);

        OyunAyarlari.FpsSayaciDegisti += Uygula;
        Uygula();
    }

    void OnDisable()
    {
        OyunAyarlari.FpsSayaciDegisti -= Uygula;
        kutu?.RemoveFromHierarchy();
    }

    Label YaziKur(bool kalin)
    {
        var yazi = new Label { pickingMode = PickingMode.Ignore, focusable = false };
        yazi.style.fontSize = yaziBoyu;
        yazi.style.color = yaziRengi;
        yazi.style.unityTextAlign = TextAnchor.UpperRight;
        yazi.style.unityFontStyleAndWeight = kalin ? FontStyle.Bold : FontStyle.Normal;
        yazi.style.marginTop = 0f;
        yazi.style.marginBottom = 0f;
        yazi.style.marginLeft = 0f;
        yazi.style.marginRight = 0f;
        yazi.style.paddingTop = 0f;
        yazi.style.paddingBottom = 0f;
        yazi.style.whiteSpace = WhiteSpace.NoWrap;
        return yazi;
    }

    // Ayar değişince
    void Uygula()
    {
        if (kutu == null) return;
        kutu.style.display = OyunAyarlari.FpsGoster ? DisplayStyle.Flex : DisplayStyle.None;
        ayrintiYazi.style.display = OyunAyarlari.FpsAyrinti ? DisplayStyle.Flex : DisplayStyle.None;
        YaziYenile();
    }

    // Yazılar 0,5 sn'de bir yenilenir
    void Update()
    {
        if (!OyunAyarlari.FpsGoster) return;
        if (Time.unscaledTime - sonYenileme < yenilemeAraligi) return;
        YaziYenile();
    }

    void YaziYenile()
    {
        sonYenileme = Time.unscaledTime;
        if (!OyunAyarlari.FpsGoster) return;

        basitYazi.text = fpsEtiketi + " " + Mathf.RoundToInt(KareOlcer.Fps).ToString(CultureInfo.InvariantCulture);
        if (!OyunAyarlari.FpsAyrinti) return;

        var c = CultureInfo.InvariantCulture;
        yapici.Clear();
        yapici.Append(low1Etiketi).Append(' ').Append(Mathf.RoundToInt(KareOlcer.Low1).ToString(c)).Append('\n');
        yapici.Append(low01Etiketi).Append(' ').Append(Mathf.RoundToInt(KareOlcer.Low01).ToString(c)).Append('\n');
        yapici.Append(kareEtiketi).Append(' ').Append(KareOlcer.OrtMs.ToString("0.0", c)).Append(" / ")
            .Append(KareOlcer.EnKotuMs.ToString("0.0", c)).Append('\n');
        yapici.Append(islemciEtiketi).Append(' ');
        MsEkle(KareOlcer.CpuMs); yapici.Append(" / ");
        MsEkle(KareOlcer.RenderMs); yapici.Append(" / ");
        MsEkle(KareOlcer.GpuMs); yapici.Append('\n');
        yapici.Append(takilmaEtiketi).Append(' ').Append(KareOlcer.TakilmaSayisi.ToString(c));
        ayrintiYazi.text = yapici.ToString();
    }

    // Değer yoksa (0) "-" yazılır
    void MsEkle(float ms)
    {
        if (ms <= 0f) yapici.Append('-');
        else yapici.Append(ms.ToString("0.0", CultureInfo.InvariantCulture));
    }
}
