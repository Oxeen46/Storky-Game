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
    [Tooltip("Hep oturur: konuşurken de kalkmaz, yalnızca gagası oynar (banktaki Edna).")]
    public bool oturur;
    [Tooltip("Hareketler arası geçiş süresi (sn).")]
    public float gecisSuresi = 0.2f;
    [Tooltip("Arada bir oynayan tek seferlik hareketler (TuyDuzeltme, GagaTakirdatma, Selam).")]
    public string[] araHareketler = { "TuyDuzeltme", "GagaTakirdatma" };
    [Tooltip("İki ara hareket arasındaki süre (sn).")]
    public Vector2 araAraligi = new Vector2(8f, 20f);

    [Header("Göz kırpma")]
    public Vector2 kirpmaAraligi = new Vector2(2f, 6f);

    // Sabitler: "Yer" karışımında Yurume klibinin tam oynadığı hız ve o klibin 1 hızda aldığı yol (LeylekModel.yurumeDogalHiz)
    const float yurumeKarisimi = 3.5f, yurumeDogalHiz = 1.94f;

    const float gagaAcisi = 16f;

    // Parçalar
    int katmanGoz;
    Transform altGaga;
    Quaternion gagaKapali;
    Vector3 gagaEkseni;
    float kirpmaSuresi;

    // Durum
    float sonrakiKirpma, kirpmaBitis, sonrakiAra, tekSeferlikBitis;
    float karisim, adimHizi = 1f, boy;
    bool tekSeferlik, otururkenKonusur;
    float gagaAcik;

    static readonly int pAdimHizi = Animator.StringToHash("AdimHizi"), pYerHiz = Animator.StringToHash("YerHiz");

    protected override bool Bakabilir => !tekSeferlik && tavir != Tavir.Calisma;

    // Yaşam döngüsü
    protected override void Awake()
    {
        base.Awake();
        boy = transform.lossyScale.y;
        katmanGoz = anim.GetLayerIndex("Goz");
        kirpmaSuresi = KlipSuresi("GozKirpma");
        foreach (var t in GetComponentsInChildren<Transform>(true))
        {
            if (t.name != "AltGaga") continue;
            altGaga = t;
            gagaKapali = t.localRotation;
            gagaEkseni = Quaternion.Inverse(t.rotation) * transform.right;
        }
    }

    protected override void OnEnable()
    {
        if (uykuda) return;
        base.OnEnable();
        // Yan yana duran leylekler aynı anda oynamasın diye rastgele yerden başlar
        adimHizi = Random.Range(0.9f, 1.1f);
        anim.SetFloat(pAdimHizi, adimHizi);
        anim.Play(DurumAdi(tavir), 0, Random.value);
        tekSeferlik = otururkenKonusur = false;
        sonrakiKirpma = Time.time + Random.Range(0f, kirpmaAraligi.y);
        sonrakiAra = Time.time + Random.Range(araAraligi.x, araAraligi.y);
    }

    void Update()
    {
        if (Seviye != Duzey.Tam) return;
        GozKirp();
        // Duruştan yürüyüşe karışım çeyrek saniyede geçer
        anim.SetFloat(pYerHiz, Mathf.MoveTowards(anim.GetFloat(pYerHiz), karisim, yurumeKarisimi * 5f * Time.deltaTime));
        anim.SetFloat(pAdimHizi, adimHizi);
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

    // Oturan leyleğin gagası konuşurken elle oynatılır (konuşma klibi ayakta durur)
    protected override void LateUpdate()
    {
        base.LateUpdate();
        if (!oturur || altGaga == null || !PozTaze) return;
        float t = Time.time * 7.5f;
        gagaAcik = Mathf.MoveTowards(gagaAcik, otururkenKonusur ? Mathf.Clamp01(0.25f + 0.55f * Mathf.Sin(t) + 0.35f * Mathf.Sin(t * 1.7f)) : 0f, 9f * Time.deltaTime);
        altGaga.localRotation = gagaKapali * Quaternion.AngleAxis(gagaAcisi * gagaAcik, gagaEkseni);
    }

    // Dışarıdan yönetim
    public void TavirDegistir(Tavir yeni)
    {
        if (oturur)
        {
            otururkenKonusur = yeni == Tavir.Konusma;
            yeni = Tavir.Oturma;
        }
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
        karisim = yurur ? yurumeKarisimi : 0f;
        adimHizi = yurur ? hiz / (yurumeDogalHiz * boy) : 1f;
        // Adım klibi yalnızca bekleme duruşundadır: çalışırken ya da konuşurken yürüyen kaymasın
        if (yurur && (tekSeferlik || tavir == Tavir.Calisma || tavir == Tavir.Konusma)) TavirDegistir(Tavir.Bekleme);
    }

    protected override void HareketiTazele()
    {
        tekSeferlik = false;
        anim.SetFloat(pYerHiz, karisim);
        anim.SetFloat(pAdimHizi, adimHizi);
        anim.Play(DurumAdi(tavir), 0, Random.value);
    }

    // Tek seferlik hareket; bitince tavra döner
    public void Oynat(string klip)
    {
        if (!anim.enabled) return;
        anim.CrossFadeInFixedTime(klip, gecisSuresi, 0, 0f);
        tekSeferlik = true;
        tekSeferlikBitis = Time.time + Mathf.Max(0.1f, KlipSuresi(klip) - gecisSuresi);
        HareketSesi(klip);
    }

    public bool Yuruyor => karisim > 0f;

    // Gaganın ilk kapandığı ve tüye girdiği an (klibin oranı; Oturum 52'de kemikten ölçüldü). Uzun klipte vuruşlar da açılır: perde o oranda iner
    const float gagaAni = 0.293f, gagaKlibi = 2.5f, tuyAni = 0.22f;
    void HareketSesi(string klip)
    {
        float sure = KlipSuresi(klip);
        if (klip == "GagaTakirdatma") SesCalar.CalYer(SesAdi.GagaTakirdatma, BasYeri, 28f, 1f, gagaKlibi / sure, sure * gagaAni);
        else if (klip == "TuyDuzeltme") SesCalar.CalYer(SesAdi.TuyDuzeltme, BasYeri, 16f, 1f, 1f, sure * tuyAni);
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
