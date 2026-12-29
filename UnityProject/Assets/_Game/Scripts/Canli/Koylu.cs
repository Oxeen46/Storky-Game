using UnityEngine;

// İnsanlar ve küçük kuşlar: tek bir duruşu sürekli oynatır, göz kırpar, konuşurken ağzını açar, arada küçük hareketler yapar.
// Oturan oturur, yatan yatar, yürüyen yürür (KARARLAR "Dünya"). Duruş ve hareket adları Animator durum adlarıdır.
public class Koylu : Canli
{
    // Ayarlar
    [Header("Duruş")]
    [Tooltip("Sürekli oynayan klip.")]
    public string durus = "Bekleme";
    [Tooltip("Arada bir oynayıp duruşa dönen klipler.")]
    public string[] araHareketler = { };
    public Vector2 araAraligi = new Vector2(9f, 22f);
    [Tooltip("Gözleri sürekli kapalı tutar (uyuyan).")]
    public bool uyuyor;
    [Tooltip("Storky yaklaşınca bir kez el (kanat) sallar.")]
    public bool selamVerir;

    [Header("Konuşma")]
    [Tooltip("Duruş klibi oynarken ağzı oynar (satıcı).")]
    public bool konusur;
    [Tooltip("Sohbette sıra ondayken oynayan klip.")]
    public string konusmaKlibi = "Konusma";

    [Header("Yürüyüş")]
    [Tooltip("Yurume klibinin 1 hızda aldığı yol (m/sn); insanda boy ölçeği (humanScale) 1 iken.")]
    public float klipHizi = 1.58f;
    [Tooltip("Kosma klibinin aldığı yol; 0 ise bu kişinin koşması yoktur.")]
    public float kosmaKlipHizi;
    [Tooltip("Yürümez, koşar (oyun oynayan çocuk).")]
    public bool kosar;

    [Header("Göz kırpma")]
    public Vector2 kirpmaAraligi = new Vector2(2f, 6f);
    [Tooltip("Kapağın kapanmak için döndüğü açı (insan 150, kuş 74; KoyluKurucu yazar).")]
    public float kapanmaAcisi = 150f;

    // Sabitler
    const float kirpmaSuresi = 0.16f, gecis = 0.25f;
    const float selamMesafesi = 4f, selamArasi = 40f;
    const float agizBuyume = 2.4f, gagaAcisi = 17f;

    // Parçalar
    readonly Transform[] kapaklar = new Transform[2];
    readonly Quaternion[] kapakAcik = new Quaternion[2];
    readonly Vector3[] kapakEkseni = new Vector3[2];
    Transform agiz, altGaga;
    Vector3 agizEkseni, gagaEkseni;
    Quaternion gagaKapali;

    // Durum
    string oynayan;
    bool tekSeferlik, konusuyor;
    float tekSeferlikBitis, sonrakiAra, sonrakiKirpma, sonrakiSelam, agizAcik, boy;

    protected override bool Bakabilir => !uyuyor && !tekSeferlik;

    // Yaşam döngüsü
    protected override void Awake()
    {
        base.Awake();
        boy = transform.lossyScale.y;
        foreach (var t in GetComponentsInChildren<Transform>(true))
        {
            int i = t.name == "GozKapak_L" ? 0 : t.name == "GozKapak_R" ? 1 : -1;
            if (i >= 0)
            {
                kapaklar[i] = t;
                kapakAcik[i] = t.localRotation;
                // Kapak, gözün baktığı yöne (kemiğin kendi yönü) göre öne iner; kuşun gözü yana bakar
                kapakEkseni[i] = Quaternion.Inverse(t.rotation) * Vector3.Cross(transform.up, t.up).normalized;
            }
            else if (t.name == "Agiz")
            {
                agiz = t;
                Vector3 y = Quaternion.Inverse(t.rotation) * transform.up;
                agizEkseni = Mathf.Abs(y.x) > 0.7f ? Vector3.right : Mathf.Abs(y.y) > 0.7f ? Vector3.up : Vector3.forward;
            }
            else if (t.name == "AltGaga")
            {
                altGaga = t;
                gagaKapali = t.localRotation;
                gagaEkseni = Quaternion.Inverse(t.rotation) * transform.right;
            }
        }
    }

    protected override void OnEnable()
    {
        if (uykuda) return;
        base.OnEnable();
        tekSeferlik = konusuyor = false;
        oynayan = durus;
        anim.speed = Random.Range(0.93f, 1.07f);
        anim.Play(durus, 0, Random.value);
        sonrakiKirpma = Time.time + Random.Range(0f, kirpmaAraligi.y);
        sonrakiAra = Time.time + Random.Range(araAraligi.x * 0.3f, araAraligi.y);
    }

    void Update()
    {
        if (Seviye != Duzey.Tam) return;
        if (tekSeferlik)
        {
            if (Time.time < tekSeferlikBitis) return;
            tekSeferlik = false;
            sonrakiAra = Time.time + Random.Range(araAraligi.x, araAraligi.y);
            Gec(oynayan, true);
        }
        if (selamVerir && Time.time >= sonrakiSelam && StorkyUzakligi() < selamMesafesi)
        {
            sonrakiSelam = Time.time + selamArasi;
            Oynat("Selam");
        }
        else if (sohbetEsi != null) Sohbet();
        else if (araHareketler.Length > 0 && Time.time >= sonrakiAra) Oynat(araHareketler[Random.Range(0, araHareketler.Length)]);
    }

    protected override void LateUpdate()
    {
        base.LateUpdate();
        if (oncelik > inceMesafesi || !PozTaze) return;
        GozKirp();
        AgizOynat();
    }

    // Hareketler
    public void DurusVer(string klip)
    {
        durus = klip;
        if (!tekSeferlik) Gec(klip, false);
        else oynayan = klip;
    }

    public void Oynat(string klip)
    {
        if (!anim.enabled) return;
        anim.CrossFadeInFixedTime(klip, gecis, 0, 0f);
        tekSeferlik = true;
        tekSeferlikBitis = Time.time + Mathf.Max(0.3f, KlipSuresi(klip) / Mathf.Max(0.1f, anim.speed) - gecis);
        if (Kus && klip == "Selam") SesCalar.CalYer(SesAdi.KusSelam, BasYeri, 24f);
    }

    public bool Kus => altGaga != null;

    void Gec(string klip, bool zorla)
    {
        if (oynayan == klip && !zorla) return;
        oynayan = klip;
        if (anim.enabled) anim.CrossFadeInFixedTime(klip, gecis, 0);
        else anim.Play(klip, 0);
    }

    float KlipSuresi(string ad)
    {
        foreach (var c in anim.runtimeAnimatorController.animationClips)
            if (c.name == ad) return c.length;
        return 1f;
    }

    // Yürüyüş (Yuruyen çağırır)
    public override void YuruyusVer(float hiz)
    {
        bool yurur = hiz > 0.05f;
        if (yurur && tekSeferlik) tekSeferlik = false;
        bool kos = kosar && kosmaKlipHizi > 0f;
        // Boy: kapıda küçülürken değişmesin diye asıl ölçekten alınır
        float klip = (kos ? kosmaKlipHizi : klipHizi) * Mathf.Max(0.1f, anim.isHuman ? anim.humanScale : boy);
        anim.speed = yurur ? Mathf.Max(0.35f, hiz / klip) : 1f;
        DurusVer(!yurur ? "Bekleme" : kos ? "Kosma" : "Yurume");
    }

    protected override void HareketiTazele()
    {
        tekSeferlik = false;
        if (!string.IsNullOrEmpty(oynayan)) anim.Play(oynayan, 0, Random.value);
    }

    public override void EtrafinaBak()
    {
        if (Seviye == Duzey.Tam) Oynat("EtrafaBakma");
    }

    // Sohbet: iki kişi sırayla konuşur
    void Sohbet()
    {
        bool benimSiram = SohbetSirasiBende;
        if (benimSiram == konusuyor) return;
        konusuyor = benimSiram;
        Gec(konusuyor ? konusmaKlibi : durus, false);
    }

    // Göz ve ağız
    void GozKirp()
    {
        float kapali = uyuyor ? 1f : 0f;
        if (!uyuyor && Time.time >= sonrakiKirpma)
        {
            float t = (Time.time - sonrakiKirpma) / kirpmaSuresi;
            if (t >= 1f) sonrakiKirpma = Time.time + Random.Range(kirpmaAraligi.x, kirpmaAraligi.y);
            else kapali = Mathf.Sin(t * Mathf.PI);
        }
        for (int i = 0; i < 2; i++)
            if (kapaklar[i] != null) kapaklar[i].localRotation = kapakAcik[i] * Quaternion.AngleAxis(kapanmaAcisi * kapali, kapakEkseni[i]);
    }

    void AgizOynat()
    {
        // Satıcı cümle cümle konuşur: 3 sn söyler, 2 sn susar
        bool soyler = konusuyor || (konusur && !tekSeferlik && Mathf.Repeat(Time.time + faz * 5f, 5f) < 3f);
        float t = Time.time * 7.5f + faz * 40f;
        float hedef = soyler ? Mathf.Clamp01(0.25f + 0.55f * Mathf.Sin(t) + 0.35f * Mathf.Sin(t * 1.7f)) : 0f;
        agizAcik = Mathf.MoveTowards(agizAcik, hedef, 9f * Time.deltaTime);
        if (agiz != null) agiz.localScale = Vector3.one + agizEkseni * (agizBuyume * agizAcik);
        if (altGaga != null) altGaga.localRotation = gagaKapali * Quaternion.AngleAxis(gagaAcisi * agizAcik, gagaEkseni);
    }
}
