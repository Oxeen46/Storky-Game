using UnityEngine;
using UnityEngine.UIElements;

// Bütün efektler buradan çalar: SesCalar.Cal(SesAdi.Topla). Kütüphaneyi Storky'deki StorkySesleri verir.
// Cal: ortadan gelen (2B) ses. CalYer: dünyada bir noktadan gelen ses; uzaklaştıkça kısılır, menzilinin dışında hiç çalmaz. Dongu + Ayarla: süren sesler.
// Düzeyi "Efektler" ayarı, geneli AudioListener.volume belirler.
public static class SesCalar
{
    // Kaynaklar: oyun sesleri duraklatınca susar, menü sesleri susmaz
    const int kaynakSayisi = 14, menuKaynagi = 4, yerKaynagi = 12;
    static AudioSource[] kaynaklar;
    static int siradaki, siradakiMenu, siradakiYer;
    static Transform dinleyen;
    static readonly AudioSource[] agizlar = new AudioSource[2];       // konuşma: yenisi başlarken eskisi söner
    static readonly float[] agizSonu = new float[2];
    static int agiz;
    static SesKutuphanesi kutuphane;

    // Test: son çalan sesler (Play denemesi ve ses kaydı okur)
    public static event System.Action<SesAdi, AudioClip, float, float> Caldi;

    public static float EfektDuzeyi => OyunAyarlari.Kazanc(OyunAyarlari.Ayar.SesEfekt);
    // Konuşma eskisinin yarısıdır (Safa, Oturum 53): genel %80 kısma ile birlikte 0,5
    const float konusmaKisma = 0.625f;
    static float KonusmaDuzeyi => OyunAyarlari.Kazanc(OyunAyarlari.Ayar.SesKonusma) * konusmaKisma;
    public static float Duzey(SesAdi ad) => kutuphane != null && kutuphane.Bul(ad) is SesKutuphanesi.Kayit k ? k.duzey : 0f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla()
    {
        kaynaklar = null;
        kutuphane = null;
        Caldi = null;
        siradaki = siradakiMenu = siradakiYer = 0;
        dinleyen = null;
        agiz = 0;
        sonMenuSesi = sonGezinme = sonKaydirma = sonBasma = sonOzel = -10f;
        bekleyen = null;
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
        g.AddComponent<OrtamSesleri>();
        g.AddComponent<MuzikCalar>().Kur(k);
        kaynaklar = new AudioSource[kaynakSayisi + menuKaynagi + yerKaynagi];
        for (int i = 0; i < kaynaklar.Length; i++)
        {
            bool yerde = i >= kaynakSayisi + menuKaynagi;
            GameObject tasiyan = g;
            if (yerde) { tasiyan = new GameObject("Yer"); tasiyan.transform.SetParent(g.transform, false); }
            kaynaklar[i] = tasiyan.AddComponent<AudioSource>();
            kaynaklar[i].playOnAwake = false;
            kaynaklar[i].ignoreListenerPause = i >= kaynakSayisi && !yerde;
            if (yerde) YereKoy(kaynaklar[i]); else kaynaklar[i].spatialBlend = 0f;
        }
        for (int i = 0; i < agizlar.Length; i++)
        {
            agizlar[i] = g.AddComponent<AudioSource>();
            agizlar[i].playOnAwake = false;
            agizlar[i].spatialBlend = 0f;
        }
    }

    // Dünyadaki ses: yönü bellidir ama tek kulağa yapışmaz (spread), hızla geçerken perdesi kaymaz (doppler yok)
    static void YereKoy(AudioSource s)
    {
        s.spatialBlend = 1f;
        s.spread = 70f;
        s.dopplerLevel = 0f;
        s.rolloffMode = AudioRolloffMode.Linear;
    }

    static void Menzil(AudioSource s, float menzil)
    {
        s.minDistance = menzil * 0.12f;
        s.maxDistance = menzil;
    }

    static Transform Dinleyen()
    {
        if (dinleyen != null && dinleyen.gameObject.activeInHierarchy) return dinleyen;
        var d = Object.FindAnyObjectByType<AudioListener>();
        return dinleyen = d != null ? d.transform : null;
    }

    public static float Uzaklik(Vector3 yer) => Dinleyen() != null ? Vector3.Distance(dinleyen.position, yer) : float.PositiveInfinity;

    // Ortadan çalma: duzey ve perde kütüphanedeki değerle çarpılır; gecikme sn; cesit verilirse rastgele değil o çeşit çalar (0'dan başlar); yon -1 sol, 1 sağ
    public static void Cal(SesAdi ad, float duzey = 1f, float perde = 1f, float gecikme = 0f, bool menu = false, int cesit = -1, float yon = 0f)
    {
        AudioClip klip = Hazirla(ad, cesit, gecikme, out SesKutuphanesi.Kayit k);
        if (klip == null) return;
        AudioSource s = menu ? kaynaklar[kaynakSayisi + siradakiMenu++ % menuKaynagi] : kaynaklar[siradaki++ % kaynakSayisi];
        s.panStereo = Mathf.Clamp(yon, -1f, 1f) * 0.7f;
        Baslat(s, k, klip, duzey, perde, gecikme);
    }

    // Dünyada bir noktadan çalma: menzil, sesin tamamen bittiği uzaklık (m)
    public static void CalYer(SesAdi ad, Vector3 yer, float menzil = 40f, float duzey = 1f, float perde = 1f, float gecikme = 0f, int cesit = -1)
    {
        if (Uzaklik(yer) > menzil) return;
        AudioClip klip = Hazirla(ad, cesit, gecikme, out SesKutuphanesi.Kayit k);
        if (klip == null) return;
        AudioSource s = kaynaklar[kaynakSayisi + menuKaynagi + siradakiYer++ % yerKaynagi];
        s.transform.position = yer;
        Menzil(s, menzil);
        Baslat(s, k, klip, duzey, perde, gecikme);
    }

    // Bu sesin son çalışından beri geçen süre (sn)
    public static float Gecen(SesAdi ad)
    {
        SesKutuphanesi.Kayit k = kutuphane != null ? kutuphane.Bul(ad) : null;
        return k == null || Time.unscaledTime < k.sonZaman ? float.PositiveInfinity : Time.unscaledTime - k.sonZaman;
    }

    // Sıradaki çeşit; çok sık istenirse ya da ses yoksa boş döner
    static AudioClip Hazirla(SesAdi ad, int cesit, float gecikme, out SesKutuphanesi.Kayit k)
    {
        k = kutuphane != null ? kutuphane.Bul(ad) : null;
        if (k == null || k.klipler == null || k.klipler.Length == 0 || kaynaklar == null || kaynaklar[0] == null) return null;
        float simdi = Time.unscaledTime + gecikme;
        if (simdi >= k.sonZaman && simdi - k.sonZaman < k.enAzAra) return null;
        k.sonZaman = simdi;

        int n = k.klipler.Length, no = cesit >= 0 ? Mathf.Min(cesit, n - 1) : Random.Range(0, n);
        if (cesit < 0 && n > 1 && no == k.sonKlip) no = (no + 1 + Random.Range(0, n - 1)) % n;
        k.sonKlip = no;
        return k.klipler[no];
    }

    static void Baslat(AudioSource s, SesKutuphanesi.Kayit k, AudioClip klip, float duzey, float perde, float gecikme)
    {
        s.clip = klip;
        s.volume = Mathf.Clamp01(k.duzey * duzey * EfektDuzeyi * Random.Range(0.88f, 1f));
        s.pitch = perde * Random.Range(1f - k.perdeOynamasi, 1f + k.perdeOynamasi);
        if (gecikme > 0f) s.PlayDelayed(gecikme); else s.Play();
        Caldi?.Invoke(k.ad, klip, s.volume, s.pitch);
    }

    // Konuşma (Homurtu verir): aynı anda bir kişi konuşur; enCok saniyeyi geçen homurtu yumuşakça söner. Düzeyi "Konuşma" ayarındadır
    const float konusmaSonmesi = 0.14f;
    public static void Konus(SesAdi ad, int cesit, float perde, float enCok, bool menu, float gecikme)
    {
        if (agizlar[0] == null) return;
        AudioClip klip = Hazirla(ad, cesit, gecikme, out SesKutuphanesi.Kayit k);
        if (klip == null) return;
        agizSonu[agiz] = Mathf.Min(agizSonu[agiz], Time.unscaledTime + gecikme);
        agiz = 1 - agiz;
        AudioSource s = agizlar[agiz];
        s.Stop();
        s.ignoreListenerPause = menu;
        s.clip = klip;
        s.volume = Mathf.Clamp01(k.duzey * KonusmaDuzeyi);
        s.pitch = perde * Random.Range(1f - k.perdeOynamasi, 1f + k.perdeOynamasi);
        agizSonu[agiz] = Time.unscaledTime + gecikme + enCok;
        if (gecikme > 0f) s.PlayDelayed(gecikme); else s.Play();
        Caldi?.Invoke(ad, klip, s.volume, s.pitch);
    }

    public static void KonusmaSus()
    {
        for (int i = 0; i < agizSonu.Length; i++) agizSonu[i] = 0f;
    }

    // OrtamSesleri her karede çağırır
    public static void KonusmaGuncelle()
    {
        for (int i = 0; i < agizlar.Length; i++)
        {
            AudioSource s = agizlar[i];
            if (s == null || !s.isPlaying || Time.unscaledTime < agizSonu[i]) continue;
            s.volume -= Mathf.Max(0.02f, KonusmaDuzeyi) * Time.unscaledDeltaTime / konusmaSonmesi * 0.5f;
            if (s.volume <= 0.001f) s.Stop();
        }
    }

    // Süren ses: kaynağı bir kez kurulur (menzil 0 ise ortadan gelir), her karede Ayarla ile istenen düzeye yaklaştırılır; düzeyi 0 olunca kendisi durur.
    // Taşıyan nesne yok olunca kaynak da yok olur.
    public static AudioSource Dongu(SesAdi ad, Transform tasiyan, float menzil = 0f, int cesit = -1)
    {
        SesKutuphanesi.Kayit k = kutuphane != null ? kutuphane.Bul(ad) : null;
        if (k == null || k.klipler == null || k.klipler.Length == 0) return null;
        var g = new GameObject("Ses_" + ad);
        g.transform.SetParent(tasiyan, false);
        var s = g.AddComponent<AudioSource>();
        s.playOnAwake = false;
        s.clip = k.klipler[cesit >= 0 ? cesit % k.klipler.Length : Random.Range(0, k.klipler.Length)];
        s.loop = true;
        s.volume = 0f;
        if (menzil > 0f) { YereKoy(s); Menzil(s, menzil); } else s.spatialBlend = 0f;
        return s;
    }

    // hedef 0-1; gecis: saniyede açılma hızı (kesilirken daha yavaş)
    public static void Ayarla(AudioSource s, SesAdi ad, float hedef, float perde = 1f, float gecis = 2.5f)
    {
        if (s == null || kutuphane == null) return;
        float duzey = hedef * kutuphane.Bul(ad).duzey * EfektDuzeyi;
        s.volume = Mathf.MoveTowards(s.volume, duzey, (duzey < s.volume ? gecis * 0.22f : gecis) * Time.deltaTime);
        s.pitch = Mathf.Lerp(s.pitch, perde, 1f - Mathf.Exp(-6f * Time.deltaTime));
        if (s.volume > 0.001f && !s.isPlaying) { s.time = Random.Range(0f, s.clip.length * 0.9f); s.Play(); }
        else if (s.volume <= 0.001f && s.isPlaying) s.Pause();
    }

    // Oyun duraklayınca süren ses hemen susar; devam edince Ayarla yeniden açar
    public static void Sustur(AudioSource s)
    {
        if (s == null || !s.isPlaying) return;
        s.volume = 0f;
        s.Pause();
    }

    // Menüler: odak değişince ya da fare bir seçeneğin üstüne gelince gezinme, basınca onay, zaten seçili olana basınca yumuşak onay, kaydırıcıda tırtık
    static float sonMenuSesi = -10f, sonGezinme = -10f, sonKaydirma = -10f, sonBasma = -10f, sonOzel = -10f, sonOran;
    static SesAdi? bekleyen;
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
        kok.RegisterCallback<ClickEvent>(e => { if (sonOzel < sonBasma) Onayla(Dugme(e.target as VisualElement), basilanSecili); }, TrickleDown.TrickleDown);
        kok.RegisterCallback<NavigationSubmitEvent>(e => { Button d = Dugme(e.target as VisualElement); Onayla(d, Secili(d)); }, TrickleDown.TrickleDown);
        kok.RegisterCallback<ChangeEvent<int>>(e => { if (e.target is SliderInt k) Kaydir(k); });
    }

    static Button Dugme(VisualElement o) => o as Button ?? o?.GetFirstAncestorOfType<Button>();
    static bool Secili(Button d) => d != null && (d.ClassListContains("secili") || d.ClassListContains("acik-sekme"));

    static void Onayla(Button d, bool secili)
    {
        if (d != null) bekleyen = secili ? SesAdi.MenuYumusak : SesAdi.MenuOnay;
    }

    // Genel onay, düğmenin işi bittikten sonra çalar: iş kendi sesini çaldıysa (sekme, anahtar, yapılamaz) susar. OrtamSesleri her karenin sonunda çağırır
    public static void MenuBekleyen()
    {
        if (bekleyen == null) return;
        SesAdi ad = bekleyen.Value;
        bekleyen = null;
        MenuSesi(ad);
    }

    public static void MenuSesi(SesAdi ad, float perde = 1f, int cesit = -1)
    {
        if (!Gecti(sonMenuSesi, 0.06f)) return;
        sonMenuSesi = Time.unscaledTime;
        if (ad != SesAdi.MenuOnay && ad != SesAdi.MenuYumusak) sonOzel = Time.unscaledTime;
        Cal(ad, 1f, perde, menu: true, cesit: cesit);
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
