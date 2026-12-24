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
    [Tooltip("Karşılıklı konuştuğu kişi; sırayla konuşur, dinlerken duruşuna döner.")]
    public Koylu sohbetEsi;
    public string konusmaKlibi = "Konusma";

    [Header("Yürüyüş")]
    [Tooltip("Yurume klibinin 1 hızda aldığı yol (m/sn).")]
    public float klipHizi = 1.23f;

    [Header("El")]
    [Tooltip("Sol elin tuttuğu yer (eldeki eşyanın üstünde). İnsanda kullanılır.")]
    public Transform solTutma;

    [Header("Göz kırpma")]
    public Vector2 kirpmaAraligi = new Vector2(2f, 6f);
    [Tooltip("Kapağın kapanmak için döndüğü açı (insan 150, kuş 74; KoyluKurucu yazar).")]
    public float kapanmaAcisi = 150f;

    // Sabitler
    const float kirpmaSuresi = 0.16f, gecis = 0.25f;
    const float sohbetSirasi = 4.5f, selamMesafesi = 4f, selamArasi = 40f;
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
    float tekSeferlikBitis, sonrakiAra, sonrakiKirpma, sonrakiSelam, agizAcik, faz;

    protected override bool Bakabilir => !uyuyor && !tekSeferlik;

    // Yaşam döngüsü
    protected override void Awake()
    {
        base.Awake();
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
        SohbetEsi = sohbetEsi;
        // Aynı işi yapanlar birlikte oynamasın diye yerine göre kayar
        faz = Mathf.Repeat(transform.position.x * 0.37f + transform.position.z * 0.61f, 1f);
    }

    protected override void OnEnable()
    {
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
        if (Seviye != Duzey.Tam) return;
        base.LateUpdate();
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
    }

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
        anim.speed = yurur ? Mathf.Max(0.5f, hiz / (klipHizi * Mathf.Max(0.1f, anim.isHuman ? anim.humanScale : transform.lossyScale.y))) : 1f;
        DurusVer(yurur ? "Yurume" : "Bekleme");
    }

    public override void EtrafinaBak()
    {
        if (Seviye == Duzey.Tam) Oynat("EtrafaBakma");
    }

    // Sohbet: iki kişi sırayla konuşur
    void Sohbet()
    {
        bool benimSiram = Mathf.FloorToInt((Time.time + Mathf.Min(faz, sohbetEsi.faz) * 9f) / sohbetSirasi) % 2 == (faz < sohbetEsi.faz ? 0 : 1);
        if (benimSiram == konusuyor) return;
        konusuyor = benimSiram;
        Gec(konusuyor ? konusmaKlibi : durus, false);
    }

    // Sol el eldeki eşyayı tutar (Animator katmanında IK açık)
    void OnAnimatorIK(int katman)
    {
        if (solTutma == null) return;
        anim.SetIKPositionWeight(AvatarIKGoal.LeftHand, 1f);
        anim.SetIKRotationWeight(AvatarIKGoal.LeftHand, 0.8f);
        anim.SetIKPosition(AvatarIKGoal.LeftHand, solTutma.position);
        anim.SetIKRotation(AvatarIKGoal.LeftHand, solTutma.rotation);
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
