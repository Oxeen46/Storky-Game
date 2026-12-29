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
        sonMenuSesi = -10f;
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

    // Menüler: odak değişince gezinme, düğmeye basınca onay. Sayfa kendisi odak verince (basıştan hemen sonra) gezinme çalmaz
    static float sonMenuSesi = -10f;

    public static void MenuyeBagla(VisualElement kok)
    {
        kok.RegisterCallback<FocusInEvent>(e =>
        {
            if (e.target is VisualElement o && o.focusable && Time.unscaledTime - sonMenuSesi > 0.15f) Cal(SesAdi.MenuGezin, menu: true);
        });
        kok.RegisterCallback<ClickEvent>(e => Onayla(e.target as VisualElement), TrickleDown.TrickleDown);
        kok.RegisterCallback<NavigationSubmitEvent>(e => Onayla(e.target as VisualElement), TrickleDown.TrickleDown);
    }

    static void Onayla(VisualElement o)
    {
        if (o is Button || o?.GetFirstAncestorOfType<Button>() != null) MenuSesi(SesAdi.MenuOnay);
    }

    public static void MenuSesi(SesAdi ad)
    {
        if (Time.unscaledTime >= sonMenuSesi && Time.unscaledTime - sonMenuSesi < 0.06f) return;
        sonMenuSesi = Time.unscaledTime;
        Cal(ad, menu: true);
    }
}
