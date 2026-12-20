using UnityEngine;

// Oyuncu dışındaki leylekler (Omar, Simoné, Janice, müfettiş, rakip kurye, işçiler, Percy).
// Sürekli hareketi oynatır, rastgele göz kırpar ve arada tek seferlik küçük hareketler yapar.
// Görev ve diyalog kodu TavirDegistir ve Oynat ile yönetir.
[RequireComponent(typeof(Animator))]
public class LeylekNpc : MonoBehaviour
{
    // Sürekli hareketler (Animator durum adlarıyla aynı; Bekleme "Yer" karışımıdır)
    public enum Tavir { Bekleme, Konusma, Calisma, Sevinc }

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

    // Parçalar
    Animator anim;
    int katmanGoz;
    float kirpmaSuresi;

    // Durum
    float sonrakiKirpma, kirpmaBitis, sonrakiAra, tekSeferlikBitis;
    bool tekSeferlik;

    static readonly int pAdimHizi = Animator.StringToHash("AdimHizi");

    // Yaşam döngüsü
    void Awake()
    {
        anim = GetComponent<Animator>();
        anim.applyRootMotion = false;
        katmanGoz = anim.GetLayerIndex("Goz");
        kirpmaSuresi = KlipSuresi("GozKirpma");
    }

    void OnEnable()
    {
        // Yan yana duran leylekler aynı anda oynamasın diye rastgele yerden başlar
        anim.SetFloat(pAdimHizi, Random.Range(0.9f, 1.1f));
        anim.Play(DurumAdi(tavir), 0, Random.value);
        tekSeferlik = false;
        sonrakiKirpma = Time.time + Random.Range(0f, kirpmaAraligi.y);
        sonrakiAra = Time.time + Random.Range(araAraligi.x, araAraligi.y);
    }

    void Update()
    {
        GozKirp();
        if (tekSeferlik)
        {
            if (Time.time < tekSeferlikBitis) return;
            tekSeferlik = false;
            sonrakiAra = Time.time + Random.Range(araAraligi.x, araAraligi.y);
            anim.CrossFadeInFixedTime(DurumAdi(tavir), gecisSuresi, 0);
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

    // Tek seferlik hareket; bitince tavra döner
    public void Oynat(string klip)
    {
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
