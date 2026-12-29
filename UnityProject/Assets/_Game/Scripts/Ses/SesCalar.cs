using UnityEngine;
using UnityEngine.UIElements;

// Bütün efektler buradan çalar: SesCalar.Cal(SesAdi.Topla). Kütüphaneyi Storky'deki StorkySesleri verir.
// Sesler 2B'dir; düzeyi "Efektler" ayarı, geneli AudioListener.volume belirler.
public static class SesCalar
{
    // Kaynaklar: oyun sesleri duraklatınca susar, menü sesleri susmaz
    const int kaynakSayisi = 14, menuKaynagi = 4;
    static AudioSource[] kaynaklar;
    static int siradaki, siradakiMenu;
    static SesKutuphanesi kutuphane;

    // Test: son çalan sesler (Play denemesi ve ses kaydı okur)
    public static event System.Action<SesAdi, AudioClip, float, float> Caldi;

    public static float EfektDuzeyi => OyunAyarlari.Sayi(OyunAyarlari.Ayar.SesEfekt) / 100f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla()
    {
        kaynaklar = null;
        kutuphane = null;
        Caldi = null;
        siradaki = siradakiMenu = 0;
        sonMenuSesi = sonGezinme = sonKaydirma = sonBasma = -10f;
        uzerindeki = null;
        sonKaydirici = null;
    }

    // Kurulum
    public static void Kur(SesKutuphanesi k)
    {
        kutuphane = k;
        if (k == null || kaynaklar != null && kaynaklar[0] != null) return;
        var g = new GameObject("SesHavuzu");
        Object.DontDestroyOnLoad(g);
        kaynaklar = new AudioSource[kaynakSayisi + menuKaynagi];
        for (int i = 0; i < kaynaklar.Length; i++)
        {
            kaynaklar[i] = g.AddComponent<AudioSource>();
            kaynaklar[i].playOnAwake = false;
            kaynaklar[i].spatialBlend = 0f;
            kaynaklar[i].ignoreListenerPause = i >= kaynakSayisi;
        }
    }

    // Çalma: duzey ve perde kütüphanedeki değerle çarpılır; gecikme sn
    public static void Cal(SesAdi ad, float duzey = 1f, float perde = 1f, float gecikme = 0f, bool menu = false)
    {
        SesKutuphanesi.Kayit k = kutuphane != null ? kutuphane.Bul(ad) : null;
        if (k == null || k.klipler == null || k.klipler.Length == 0 || kaynaklar == null || kaynaklar[0] == null) return;
        float simdi = Time.unscaledTime;
        if (simdi >= k.sonZaman && simdi - k.sonZaman < k.enAzAra) return;
        k.sonZaman = simdi;

        int n = k.klipler.Length, no = Random.Range(0, n);
        if (n > 1 && no == k.sonKlip) no = (no + 1 + Random.Range(0, n - 1)) % n;
        k.sonKlip = no;

        AudioSource s = menu ? kaynaklar[kaynakSayisi + siradakiMenu++ % menuKaynagi] : kaynaklar[siradaki++ % kaynakSayisi];
        s.clip = k.klipler[no];
        s.volume = Mathf.Clamp01(k.duzey * duzey * EfektDuzeyi * Random.Range(0.88f, 1f));
        s.pitch = perde * Random.Range(1f - k.perdeOynamasi, 1f + k.perdeOynamasi);
        if (gecikme > 0f) s.PlayDelayed(gecikme); else s.Play();
        Caldi?.Invoke(ad, s.clip, s.volume, s.pitch);
    }

    // Menüler: odak değişince ya da fare bir seçeneğin üstüne gelince gezinme, basınca onay, zaten seçili olana basınca yumuşak onay, kaydırıcıda tırtık
    static float sonMenuSesi = -10f, sonGezinme = -10f, sonKaydirma = -10f, sonBasma = -10f, sonOran;
    static VisualElement uzerindeki;
    static SliderInt sonKaydirici;
    static bool basilanSecili;

    public static void MenuyeBagla(VisualElement kok)
    {
        kok.RegisterCallback<FocusInEvent>(e => { if (e.target is VisualElement o && o.focusable && Gecti(sonBasma, 0.1f)) Gezinme(); });
        kok.RegisterCallback<PointerMoveEvent>(e => UzerineGel(e.target as VisualElement), TrickleDown.TrickleDown);
        kok.RegisterCallback<PointerDownEvent>(e =>
        {
            sonBasma = Time.unscaledTime;       // basınca gelen odak gezinme sayılmaz
            basilanSecili = Secili(Dugme(e.target as VisualElement));       // tıklama bitince seçenek zaten seçili olur; öncesine bakılır
        }, TrickleDown.TrickleDown);
        kok.RegisterCallback<ClickEvent>(e => Onayla(Dugme(e.target as VisualElement), basilanSecili), TrickleDown.TrickleDown);
        kok.RegisterCallback<NavigationSubmitEvent>(e => { Button d = Dugme(e.target as VisualElement); Onayla(d, Secili(d)); }, TrickleDown.TrickleDown);
        kok.RegisterCallback<ChangeEvent<int>>(e => { if (e.target is SliderInt k) Kaydir(k); });
    }

    static Button Dugme(VisualElement o) => o as Button ?? o?.GetFirstAncestorOfType<Button>();
    static bool Secili(Button d) => d != null && (d.ClassListContains("secili") || d.ClassListContains("acik-sekme"));

    static void Onayla(Button d, bool secili)
    {
        if (d != null) MenuSesi(secili ? SesAdi.MenuYumusak : SesAdi.MenuOnay);
    }

    public static void MenuSesi(SesAdi ad)
    {
        if (!Gecti(sonMenuSesi, 0.06f)) return;
        sonMenuSesi = Time.unscaledTime;
        Cal(ad, menu: true);
    }

    // Sayfa kendisi odak verince (basıştan hemen sonra) çalmaz; fareyle gelinen seçenek odak da alırsa bir kez çalar
    static void Gezinme()
    {
        if (!Gecti(sonMenuSesi, 0.15f) || !Gecti(sonGezinme, 0.03f)) return;
        sonGezinme = Time.unscaledTime;
        Cal(SesAdi.MenuGezin, menu: true);
    }

    // Farenin altındaki seçenek: düğme, kaydırıcı ya da ayar satırı. Satırdan kendi düğmesine geçiş ve düğmeden satırına dönüş ayrıca ses vermez
    static void UzerineGel(VisualElement o)
    {
        while (o != null && !(o is Button || o is SliderInt || o.ClassListContains("satir"))) o = o.hierarchy.parent;
        if (o == uzerindeki) return;
        VisualElement eski = uzerindeki;
        uzerindeki = o;
        if (o == null || !o.enabledInHierarchy || eski != null && o.Contains(eski) || eski != null && eski.Contains(o) && !Gecti(sonGezinme, 0.15f)) return;
        Gezinme();
    }

    // Kaydırıcı: sürüklerken yolun her 1/25'inde, tek tek basarken her adımda bir tırtık; sağa gittikçe incelir
    static void Kaydir(SliderInt k)
    {
        float oran = Mathf.InverseLerp(k.lowValue, k.highValue, k.value);
        if (k == sonKaydirici && (!Gecti(sonKaydirma, 0.04f) || !Gecti(sonKaydirma, 0.1f) && Mathf.Abs(oran - sonOran) < 0.04f)) return;
        sonKaydirici = k;
        sonOran = oran;
        sonKaydirma = Time.unscaledTime;
        Cal(SesAdi.Kaydirma, 1f, Mathf.Lerp(0.85f, 1.2f, oran), menu: true);
    }

    // Oyun yeniden başlayınca zaman geriye döner; o da geçmiş sayılır
    static bool Gecti(float son, float sure) => Time.unscaledTime < son || Time.unscaledTime - son >= sure;
}
