using System.Collections.Generic;
using UnityEngine;

// Storky'nin sesleri: hareketi izler, ayak yere değdiğinde zeminine göre adımı, kanat her indiğinde vuruşu, hıza göre rüzgârı çalar. Oyuna karışmaz.
// Kütüphaneyi SesCalar'a da bu verir; bütün efektler onun üstünden çalar.
[RequireComponent(typeof(LeylekHareket))]
[DefaultExecutionOrder(210)]
public class StorkySesleri : MonoBehaviour
{
    public SesKutuphanesi kutuphane;

    [Header("Uçuş rüzgârı")]
    [Tooltip("Rüzgârın duyulmaya başladığı ve en güçlü olduğu hız (m/s).")]
    public Vector2 ruzgarHizi = new Vector2(5f, 38f);
    [Tooltip("En yavaş ve en hızlı uçuşta perde.")]
    public Vector2 ruzgarPerdesi = new Vector2(0.82f, 1.05f);
    [Tooltip("En yavaş ve en hızlı uçuşta tizin kesildiği yer (Hz).")]
    public Vector2 ruzgarSuzgeci = new Vector2(350f, 1100f);

    [Header("Adım")]
    [Tooltip("Bundan yavaşken adım sesi çıkmaz (m/s).")]
    public float enAzAdimHizi = 0.5f;

    // Fırtınada uçuş rüzgârı kısılır (Firtina verir)
    public static float RuzgarPayi = 1f;

    // Parçalar
    LeylekHareket hareket;
    LeylekModel model;
    LeylekStamina stamina;
    Animator anim;
    AudioSource ruzgar, termik, siyirma, kundakBezi, timmyHorultusu;
    AudioLowPassFilter ruzgarSuzgec;
    Transform ustKol;

    // İzlenen durum
    static readonly int yerDurumu = Animator.StringToHash("Yer"), frenDurumu = Animator.StringToHash("Fren"), itmeDurumu = Animator.StringToHash("Itme");
    LeylekHareket.Durum onceki;
    int oncekiAdim = -1;
    bool solAyak, suyaDegiyor, batiyordu, kanatIniyor, yerdeydi, yatikti, azaldi, termikte, carpti;
    float oncekiKanat = -1f, dususHizi, kolUcu, oncekiTac, oncekiTemas = -10f, oncekiYetersiz = -10f, oncekiOran = 1f, enAzOran = 1f, termikZamani = -10f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla() => RuzgarPayi = 1f;

    // Kurulum
    void Awake()
    {
        hareket = GetComponent<LeylekHareket>();
        stamina = GetComponent<LeylekStamina>();
        SesCalar.Kur(kutuphane);
    }

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
        model = GetComponentInChildren<LeylekModel>();
        oncekiTac = hareket.SonTacGirisi;
        if (anim != null) foreach (Transform t in anim.GetComponentsInChildren<Transform>()) if (t.name == "UstKol_R") ustKol = t;
        if (FindAnyObjectByType<AudioListener>() == null && Camera.main != null) Camera.main.gameObject.AddComponent<AudioListener>();
        ruzgar = SesCalar.Dongu(SesAdi.UcusRuzgari, transform);
        if (ruzgar != null) ruzgarSuzgec = ruzgar.gameObject.AddComponent<AudioLowPassFilter>();     // süzgeç yalnızca kendi kaynağını etkiler
        termik = SesCalar.Dongu(SesAdi.TermikRuzgar, transform);
        siyirma = SesCalar.Dongu(SesAdi.SuSiyirma, transform);
        kundakBezi = SesCalar.Dongu(SesAdi.KundakRuzgar, transform);
        timmyHorultusu = SesCalar.Dongu(SesAdi.Horlama, transform);
        onceki = hareket.AnlikDurum;
    }

    // Kamera ve animasyon yerini aldıktan sonra
    void LateUpdate()
    {
        if (Time.deltaTime <= 0f) { DonguleriSustur(); return; }
        var durum = hareket.AnlikDurum;
        if (durum != onceki) DurumDegisti(onceki, durum);
        // Çarpıp sonra suya düşerse ikisi de duyulur
        if (hareket.SudaBatiyor && !batiyordu && durum == LeylekHareket.Durum.Kapaklanma && onceki == durum) SuyaDus();
        batiyordu = hareket.SudaBatiyor;
        onceki = durum;
        if (durum == LeylekHareket.Durum.Havada || durum == LeylekHareket.Durum.Ucus) dususHizi = Mathf.Max(0f, -hareket.DikeyHiz);

        Adimlar(durum);
        Kanat();
        TutunanKanat(durum);
        Govde(durum);
        Guc(durum);
        Donguler(durum);
        Su();
    }

    static void SuyaDus()
    {
        SesCalar.Cal(SesAdi.SuyaDusme);
        SesCalar.Cal(SesAdi.Batma, gecikme: 0.35f);
    }

    bool BuyukYuk => model != null && model.kundak && model.buyukKundak;

    void DurumDegisti(LeylekHareket.Durum eski, LeylekHareket.Durum yeni)
    {
        switch (yeni)
        {
            case LeylekHareket.Durum.Yerde:
                if (eski == LeylekHareket.Durum.Kapaklanma) { if (carpti) SesCalar.Cal(SesAdi.Toparlanma, gecikme: 0.1f); }
                else if (SesCalar.Gecen(SesAdi.DartKonma) > 0.1f)       // tahtaya saplanma sesi konmanın yerine geçer
                {
                    bool koli = AltindakiAd().StartsWith("Koli", System.StringComparison.Ordinal);
                    SesCalar.Cal(koli ? SesAdi.DepoKoli : SesAdi.Konma, Mathf.Lerp(0.45f, 1f, dususHizi / 9f), Mathf.Lerp(1.12f, 0.94f, dususHizi / 9f));
                }
                break;
            case LeylekHareket.Durum.Kalkis:
                SesCalar.Cal(BuyukYuk ? SesAdi.AgirKanat : SesAdi.KanatVurus, 1.15f, 0.92f);
                break;
            case LeylekHareket.Durum.Havada:
                if (eski == LeylekHareket.Durum.Yerde && hareket.DikeyHiz > 1f) SesCalar.Cal(SesAdi.KanatVurus, 0.5f, 1.3f);   // zıplama: kısa ve tiz
                break;
            case LeylekHareket.Durum.Ucus:
                if (eski == LeylekHareket.Durum.Havada) SesCalar.Cal(SesAdi.KanatAcma, gecikme: 0.03f);     // klipte kanat 0,12. saniyede açılır
                break;
            case LeylekHareket.Durum.Kapaklanma:
                carpti = !hareket.Isinlandi;      // haritadan ışınlanma da bu duruma girer, çarpma değildir
                if (!carpti) break;
                if (hareket.SudaBatiyor) SuyaDus(); else SesCalar.Cal(SesAdi.Carpma);
                break;
        }
    }

    // Adım: yürüme ve koşma kliplerinde ayaklar turun başında ve ortasında yere değer (ölçüldü, Oturum 52)
    void Adimlar(LeylekHareket.Durum durum)
    {
        if (anim == null || durum != LeylekHareket.Durum.Yerde || hareket.Hiz < enAzAdimHizi || !anim.isActiveAndEnabled) { oncekiAdim = -1; return; }
        AnimatorStateInfo a = Animasyon();
        if (a.shortNameHash != yerDurumu) { oncekiAdim = -1; return; }
        int adim = Mathf.FloorToInt(a.normalizedTime * 2f);
        if (oncekiAdim >= 0 && adim != oncekiAdim)
        {
            solAyak = !solAyak;
            float kosu = Mathf.InverseLerp(2f, hareket.kosmaHizi, hareket.Hiz), derinlik = SuDerinligi();
            SesCalar.Cal(derinlik > 0.04f ? SesAdi.AdimSu : AdimSesi(), Mathf.Lerp(0.65f, 1f, kosu), (solAyak ? 0.96f : 1.03f) * Mathf.Lerp(1.05f, 0.85f, derinlik / 0.6f));
        }
        oncekiAdim = adim;
    }

    AnimatorStateInfo Animasyon() => anim.IsInTransition(0) ? anim.GetNextAnimatorStateInfo(0) : anim.GetCurrentAnimatorStateInfo(0);

    void Kanat()
    {
        float k = hareket.KanatVurusIlerleme;
        if (k >= 0f && (oncekiKanat < 0f || k < oncekiKanat)) SesCalar.Cal(BuyukYuk ? SesAdi.AgirKanat : SesAdi.KanatVurus);
        oncekiKanat = k;
    }

    // Frende tutunma, hızlanırken itme çırpması: animasyon hıza göre iki klibin karışımıdır (3–3,75 çırpış/sn), bu yüzden kolun kendisi izlenir.
    // Dönüşün x'i kanat yukarıdayken en küçüktür; oradan artmaya başlayınca kanat iniyordur
    const float kolPayi = 0.025f;
    void TutunanKanat(LeylekHareket.Durum durum)
    {
        bool fren = hareket.Frenliyor;
        if (ustKol == null || durum != LeylekHareket.Durum.Ucus || !fren && !hareket.Itiyor || hareket.KanatVurusIlerleme >= 0f || Animasyon().shortNameHash != (fren ? frenDurumu : itmeDurumu)) { kanatIniyor = true; kolUcu = -1f; return; }
        float x = ustKol.localRotation.x;
        if (kanatIniyor)
        {
            kolUcu = Mathf.Max(kolUcu, x);
            if (x < kolUcu - kolPayi) { kanatIniyor = false; kolUcu = x; }
            return;
        }
        kolUcu = Mathf.Min(kolUcu, x);
        if (x <= kolUcu + kolPayi) return;
        kanatIniyor = true;
        kolUcu = x;
        SesCalar.Cal(fren ? SesAdi.FrenKanat : SesAdi.ItmeKanat);
    }

    const float gulmeArasi = 25f, nefesArasi = 2.5f;
    // Gövde: yana yatma, ağaç tacına dalma, birine toslama, taklanın sonunda yere serilme
    void Govde(LeylekHareket.Durum durum)
    {
        bool yatik = durum == LeylekHareket.Durum.Ucus && Mathf.Abs(hareket.Yatis) > 6f;
        if (yatik && !yatikti) SesCalar.Cal(SesAdi.YatisKumas);
        // Kundaktaki bebek yana yatınca arada bir güler
        if (yatik && !yatikti && model != null && model.kundak && !model.buyukKundak && SesCalar.Gecen(SesAdi.BebekGulme) > gulmeArasi) SesCalar.Cal(SesAdi.BebekGulme, 0.7f, gecikme: 0.35f);
        yatikti = yatik;

        if (hareket.SonTacGirisi != oncekiTac) SesCalar.Cal(SesAdi.AgacHisirti, perde: Mathf.Lerp(0.92f, 1.12f, hareket.Hiz / 30f));
        oncekiTac = hareket.SonTacGirisi;

        // Sürtünürken bir kez: ayrılıp yeniden değince çalar
        if (KarakterTemasi.SonTemas != oncekiTemas && KarakterTemasi.SonTemas - oncekiTemas > 0.4f && hareket.Hiz > 1.5f) SesCalar.Cal(SesAdi.KarakterTemasi, Mathf.Lerp(0.6f, 1.2f, hareket.Hiz / 12f));
        oncekiTemas = KarakterTemasi.SonTemas;

        bool yerde = hareket.KapaklanmaYerde && !hareket.SudaBatiyor && !hareket.Isinlandi;
        if (yerde && !yerdeydi) SesCalar.Cal(SesAdi.Yigilma);
        yerdeydi = yerde;
    }

    // Güç %20'nin altına inince bir kez (yeniden çalması için %35'i geçmeli), yarıdan azken konup dolunca bir kez; termiğe giriş
    void Guc(LeylekHareket.Durum durum)
    {
        if (stamina != null)
        {
            float oran = stamina.Oran;
            // Gücü yetmeyen çırpış: tuş basılı tutulurken yinelenmez
            if (stamina.SonYetersizZaman != oncekiYetersiz && SesCalar.Gecen(SesAdi.StaminaBitti) > nefesArasi) SesCalar.Cal(SesAdi.StaminaBitti);
            oncekiYetersiz = stamina.SonYetersizZaman;
            if (oran < 0.2f && !azaldi && !stamina.sinirsiz) { azaldi = true; SesCalar.Cal(SesAdi.StaminaAz); }
            else if (oran > 0.35f) azaldi = false;
            enAzOran = Mathf.Min(enAzOran, oran);
            if (oran >= 1f)
            {
                // Bir anda dolan (yeniden doğma, görev) duyulmaz
                if (enAzOran < 0.5f && oran - oncekiOran < 0.2f && durum == LeylekHareket.Durum.Yerde) SesCalar.Cal(SesAdi.StaminaDoldu);
                enAzOran = 1f;
            }
            oncekiOran = oran;
        }
        bool icinde = hareket.TermikOrani > 0.05f;
        if (icinde && !termikte && Time.time - termikZamani > 3f) SesCalar.Cal(SesAdi.TermikGiris);
        if (icinde) termikZamani = Time.time;
        termikte = icinde;
    }

    // Döngüler: düzey, perde ve süzgeç hareketi yumuşakça izler
    void Donguler(LeylekHareket.Durum durum)
    {
        bool ucuyor = durum == LeylekHareket.Durum.Ucus || durum == LeylekHareket.Durum.Kalkis;
        float h = ucuyor ? Mathf.InverseLerp(ruzgarHizi.x, ruzgarHizi.y, hareket.Hiz) : 0f;
        SesCalar.Ayarla(ruzgar, SesAdi.UcusRuzgari, ucuyor ? Mathf.Lerp(0.12f, 1f, h * h) * RuzgarPayi : 0f, Mathf.Lerp(ruzgarPerdesi.x, ruzgarPerdesi.y, h), 2.5f);
        if (ruzgarSuzgec != null) ruzgarSuzgec.cutoffFrequency = Mathf.Lerp(ruzgarSuzgec.cutoffFrequency, ruzgarSuzgeci.x * Mathf.Pow(ruzgarSuzgeci.y / ruzgarSuzgeci.x, h), 1f - Mathf.Exp(-6f * Time.deltaTime));
        SesCalar.Ayarla(termik, SesAdi.TermikRuzgar, Mathf.Clamp01(hareket.TermikOrani), 1f, 1.5f);
        SesCalar.Ayarla(kundakBezi, SesAdi.KundakRuzgar, model != null && model.kundak ? h : 0f, Mathf.Lerp(0.9f, 1.15f, h), 1.5f);
        SesCalar.Ayarla(timmyHorultusu, SesAdi.Horlama, BuyukYuk ? 0.6f : 0f, 1f, 0.5f);      // baygın Timmy
    }

    void DonguleriSustur()
    {
        foreach (AudioSource s in new[] { ruzgar, termik, siyirma, kundakBezi, timmyHorultusu })
            SesCalar.Sustur(s);
    }

    // Suya değerek uçma
    void Su()
    {
        bool degiyor = Time.time - hareket.SonSuTemasi < 0.12f;
        if (degiyor && !suyaDegiyor) SesCalar.Cal(SesAdi.SuSicrama);
        suyaDegiyor = degiyor;
        SesCalar.Ayarla(siyirma, SesAdi.SuSiyirma, degiyor ? Mathf.InverseLerp(3f, 25f, hareket.Hiz) * 0.6f + 0.4f : 0f, Mathf.Lerp(0.9f, 1.15f, hareket.Hiz / 30f), 4f);
    }

    // Ayağın üstündeki su (m): deniz düz bir yüzeydir, göl ve nehrin kendi yüzeyi vardır
    float SuDerinligi()
    {
        if (hareket.IcMekan) return 0f;
        Vector3 p = transform.position;
        float derinlik = hareket.denizSeviyesi - p.y;
        if (Physics.Raycast(p + Vector3.up * 2f, Vector3.down, out RaycastHit su, 2f, 1 << hareket.suKatmani, QueryTriggerInteraction.Collide)) derinlik = Mathf.Max(derinlik, su.point.y - p.y);
        return Mathf.Max(0f, derinlik);
    }

    bool Zemin(out RaycastHit yer) => Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, out yer, 1.5f, hareket.carpismaKatmanlari, QueryTriggerInteraction.Ignore);
    string AltindakiAd() => Zemin(out RaycastHit yer) ? VarlikAdi(yer.collider) : "";

    // Varlıkların çarpışması "Carpisma" adlı çocuktadır; varlığın adı üstündedir
    static string VarlikAdi(Collider c) => c.name == "Carpisma" && c.transform.parent != null ? c.transform.parent.name : c.name;

    // Ahşap: iskele, köprü, tekne, tahta eşya (prefab adının başı) ve evlerin içi
    static readonly string[] ahsaplar = { "Iskele", "AhsapKopru", "BalikciTeknesi", "DaisyTeknesi", "Kayik", "SandalKus", "YelkenliKus", "MavnaKus", "YuzenSal", "BatikTekne", "AvciTekne", "DartTahtasi", "Palet0", "Bank0", "KusBank", "HammockHouse", "LifeguardTower", "KazikliKusEvi", "Masa0", "KusMasa", "BalikKasasi", "MeyveKasasi", "Fici", "BeachKiosk", "PlajBari" };

    SesAdi AdimSesi()
    {
        if (hareket.IcMekan) return IcMekanGecisi.SahneAdi.StartsWith("Fabrika", System.StringComparison.Ordinal) ? SesAdi.AdimSert : SesAdi.AdimAhsap;
        if (!Zemin(out RaycastHit yer)) return SesAdi.AdimSert;
        string ad = VarlikAdi(yer.collider);
        foreach (string a in ahsaplar) if (ad.StartsWith(a, System.StringComparison.Ordinal)) return SesAdi.AdimAhsap;
        int satir = PaletSatiri(yer);       // Arazi.shader ile aynı: 0, 1, 12 çim, 4 toprak, 5 kum
        return satir == 5 ? SesAdi.AdimKum : satir == 0 || satir == 1 || satir == 12 || satir == 4 ? SesAdi.AdimYumusak : SesAdi.AdimSert;
    }

    // Basılan yerin palet satırı; arazi değilse -1. Çarpışma modelinde renk yoktur; aynı addaki görünen arazininki okunur.
    // Üçgenler parçaya ilk basıldığında 8 m'lik hücrelere bir kez ayrılır.
    const float hucre = 8f;
    const string carpismaEki = "_Carpisma";
    class Arazi { public volatile bool hazir; public Transform yer; public Vector3[] kose; public Vector2[] uv; public int[] ucgen; public readonly Dictionary<Vector2Int, List<int>> hucreler = new Dictionary<Vector2Int, List<int>>(); }
    readonly Dictionary<Collider, Arazi> araziler = new Dictionary<Collider, Arazi>();

    int PaletSatiri(RaycastHit yer)
    {
        if (!araziler.TryGetValue(yer.collider, out Arazi a)) araziler[yer.collider] = a = AraziKur(yer.collider);
        if (a == null || a.yer == null) return -1;
        if (!a.hazir) return 0;   // hücreler arka planda ayrılırken; arazinin çoğu çimdir

        Vector3 p = a.yer.InverseTransformPoint(yer.point);
        if (!a.hucreler.TryGetValue(new Vector2Int(Mathf.FloorToInt(p.x / hucre), Mathf.FloorToInt(p.z / hucre)), out List<int> liste)) return -1;
        float enYakin = 1.5f;
        int satir = -1;
        foreach (int t in liste)
        {
            Vector3 k0 = a.kose[a.ucgen[t]], k1 = a.kose[a.ucgen[t + 1]], k2 = a.kose[a.ucgen[t + 2]];
            float d = (k1.z - k2.z) * (k0.x - k2.x) + (k2.x - k1.x) * (k0.z - k2.z);
            if (Mathf.Abs(d) < 1e-6f) continue;
            float u = ((k1.z - k2.z) * (p.x - k2.x) + (k2.x - k1.x) * (p.z - k2.z)) / d, v = ((k2.z - k0.z) * (p.x - k2.x) + (k0.x - k2.x) * (p.z - k2.z)) / d;
            if (u < 0f || v < 0f || u + v > 1f) continue;
            float fark = Mathf.Abs(u * k0.y + v * k1.y + (1f - u - v) * k2.y - p.y);
            if (fark >= enYakin) continue;
            enYakin = fark;
            satir = Mathf.Clamp((int)((1f - a.uv[a.ucgen[t]].y) * 16f), 0, 15);
        }
        return satir;
    }

    static Arazi AraziKur(Collider c)
    {
        Transform ust = c.transform.parent;
        if (ust == null || !c.name.EndsWith(carpismaEki)) return null;
        Transform gorunen = ust.Find(c.name.Substring(0, c.name.Length - carpismaEki.Length));
        Mesh m = gorunen != null && gorunen.TryGetComponent(out MeshFilter f) ? f.sharedMesh : null;
        if (m == null || !m.isReadable) return null;
        var a = new Arazi { yer = gorunen, kose = m.vertices, uv = m.uv, ucgen = m.triangles };
        if (a.uv.Length != a.kose.Length) return null;
        // Büyük adada 40 bin üçgen var: oyun takılmasın diye arka planda
        System.Threading.Tasks.Task.Run(() => { HucrelereAyir(a); a.hazir = true; });
        return a;
    }

    static void HucrelereAyir(Arazi a)
    {
        for (int t = 0; t < a.ucgen.Length; t += 3)
        {
            Vector3 k0 = a.kose[a.ucgen[t]], k1 = a.kose[a.ucgen[t + 1]], k2 = a.kose[a.ucgen[t + 2]];
            int x0 = Mathf.FloorToInt(Mathf.Min(k0.x, k1.x, k2.x) / hucre), x1 = Mathf.FloorToInt(Mathf.Max(k0.x, k1.x, k2.x) / hucre);
            int z0 = Mathf.FloorToInt(Mathf.Min(k0.z, k1.z, k2.z) / hucre), z1 = Mathf.FloorToInt(Mathf.Max(k0.z, k1.z, k2.z) / hucre);
            for (int x = x0; x <= x1; x++)
                for (int z = z0; z <= z1; z++)
                {
                    var h = new Vector2Int(x, z);
                    if (!a.hucreler.TryGetValue(h, out List<int> l)) a.hucreler[h] = l = new List<int>();
                    l.Add(t);
                }
        }
    }
}
