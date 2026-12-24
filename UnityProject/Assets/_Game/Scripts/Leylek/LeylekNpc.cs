using UnityEngine;

// Oyuncu dışındaki leylekler (Omar, Simoné, Janice, müfettiş, rakip kurye, işçiler, siviller, Percy).
// Sürekli hareketi oynatır, rastgele göz kırpar ve arada tek seferlik küçük hareketler yapar.
// Görev ve diyalog kodu TavirDegistir ve Oynat ile yönetir.
public class LeylekNpc : Canli
{
    // Sürekli hareketler (Animator durum adlarıyla aynı; Bekleme "Yer" karışımıdır)
    public enum Tavir { Bekleme, Konusma, Calisma, Sevinc, Oturma, Ucus }

    // Ayarlar
    [Header("Hareket")]
    public Tavir tavir = Tavir.Bekleme;
    [Tooltip("Hareketler arası geçiş süresi (sn).")]
    public float gecisSuresi = 0.2f;
    [Tooltip("Arada bir oynayan tek seferlik hareketler (TuyDuzeltme, GagaTakirdatma, Selam).")]
    public string[] araHareketler = { "TuyDuzeltme", "GagaTakirdatma" };
    [Tooltip("İki ara hareket arasındaki süre (sn).")]
    public Vector2 araAraligi = new Vector2(8f, 20f);

    [Header("Göz kırpma")]
    public Vector2 kirpmaAraligi = new Vector2(2f, 6f);

    // Sabitler: yürürken karışımın yürüme payı (Yurume klibi 3,5 m/sn'ye göredir; ağır yürüyüşte adım kısalır)
    const float yurumeKlibi = 3.5f, yurumePayi = 0.63f;

    // Parçalar
    int katmanGoz;
    float kirpmaSuresi;

    // Durum
    float sonrakiKirpma, kirpmaBitis, sonrakiAra, tekSeferlikBitis;
    bool tekSeferlik;

    static readonly int pAdimHizi = Animator.StringToHash("AdimHizi"), pYerHiz = Animator.StringToHash("YerHiz");

    protected override bool Bakabilir => !tekSeferlik && tavir != Tavir.Calisma;

    // Yaşam döngüsü
    protected override void Awake()
    {
        base.Awake();
        katmanGoz = anim.GetLayerIndex("Goz");
        kirpmaSuresi = KlipSuresi("GozKirpma");
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        // Yan yana duran leylekler aynı anda oynamasın diye rastgele yerden başlar
        anim.SetFloat(pAdimHizi, Random.Range(0.9f, 1.1f));
        anim.Play(DurumAdi(tavir), 0, Random.value);
        tekSeferlik = false;
        sonrakiKirpma = Time.time + Random.Range(0f, kirpmaAraligi.y);
        sonrakiAra = Time.time + Random.Range(araAraligi.x, araAraligi.y);
    }

    void Update()
    {
        if (Seviye != Duzey.Tam) return;
        GozKirp();
        if (tekSeferlik)
        {
            if (Time.time < tekSeferlikBitis) return;
            tekSeferlik = false;
            sonrakiAra = Time.time + Random.Range(araAraligi.x, araAraligi.y);
            anim.CrossFadeInFixedTime(DurumAdi(tavir), gecisSuresi, 0);
        }
        else if (sohbetEsi != null && (tavir == Tavir.Bekleme || tavir == Tavir.Konusma))
        {
            TavirDegistir(SohbetSirasiBende ? Tavir.Konusma : Tavir.Bekleme);
        }
        else if (araHareketler.Length > 0 && (tavir == Tavir.Bekleme || tavir == Tavir.Calisma) && Time.time >= sonrakiAra)
        {
            Oynat(araHareketler[Random.Range(0, araHareketler.Length)]);
        }
    }

    // Dışarıdan yönetim
    public void TavirDegistir(Tavir yeni)
    {
        if (tavir == yeni && !tekSeferlik) return;
        tavir = yeni;
        tekSeferlik = false;
        sonrakiAra = Time.time + Random.Range(araAraligi.x, araAraligi.y);
        anim.CrossFadeInFixedTime(DurumAdi(tavir), gecisSuresi, 0);
    }

    // Yürüyüş (Yuruyen çağırır)
    public override void YuruyusVer(float hiz)
    {
        bool yurur = hiz > 0.05f;
        anim.SetFloat(pYerHiz, yurur ? yurumeKlibi * yurumePayi : 0f);
        anim.SetFloat(pAdimHizi, yurur ? hiz / (yurumeKlibi * yurumePayi) : 1f);
        if (yurur && tekSeferlik) TavirDegistir(Tavir.Bekleme);
    }

    // Tek seferlik hareket; bitince tavra döner
    public void Oynat(string klip)
    {
        if (!anim.enabled) return;
        anim.CrossFadeInFixedTime(klip, gecisSuresi, 0, 0f);
        tekSeferlik = true;
        tekSeferlikBitis = Time.time + Mathf.Max(0.1f, KlipSuresi(klip) - gecisSuresi);
    }

    // Göz kırpma: kapak katmanı yalnızca kırparken açılır
    void GozKirp()
    {
        if (Time.time >= sonrakiKirpma)
        {
            anim.Play("GozKirpma", katmanGoz, 0f);
            kirpmaBitis = Time.time + kirpmaSuresi;
            sonrakiKirpma = kirpmaBitis + Random.Range(kirpmaAraligi.x, kirpmaAraligi.y);
        }
        anim.SetLayerWeight(katmanGoz, Time.time < kirpmaBitis ? 1f : 0f);
    }

    // Yardımcılar
    static string DurumAdi(Tavir t)
    {
        return t == Tavir.Bekleme ? "Yer" : t.ToString();
    }

    float KlipSuresi(string ad)
    {
        foreach (var c in anim.runtimeAnimatorController.animationClips)
            if (c.name == ad) return c.length;
        return 0.2f;
    }
}
