using System.Collections.Generic;
using UnityEngine;

// Storky'nin sesleri: hareketi izler, ayak yere değdiğinde adımı, kanat her indiğinde vuruşu, hıza göre rüzgârı çalar. Oyuna karışmaz.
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

    // Parçalar
    LeylekHareket hareket;
    Animator anim;
    AudioSource ruzgar, termik, siyirma;
    AudioLowPassFilter ruzgarSuzgec;
    Transform ustKol;

    // İzlenen durum
    static readonly int yerDurumu = Animator.StringToHash("Yer"), frenDurumu = Animator.StringToHash("Fren");
    LeylekHareket.Durum onceki;
    int oncekiAdim = -1;
    bool solAyak, suyaDegiyor, batiyordu, kanatIniyor;
    float oncekiKanat = -1f, dususHizi, kolUcu;

    // Kurulum
    void Awake()
    {
        hareket = GetComponent<LeylekHareket>();
        SesCalar.Kur(kutuphane);
    }

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
        if (anim != null) foreach (Transform t in anim.GetComponentsInChildren<Transform>()) if (t.name == "UstKol_R") ustKol = t;
        if (FindAnyObjectByType<AudioListener>() == null && Camera.main != null) Camera.main.gameObject.AddComponent<AudioListener>();
        ruzgar = Dongu(SesAdi.UcusRuzgari);
        termik = Dongu(SesAdi.TermikRuzgar);
        siyirma = Dongu(SesAdi.SuSiyirma);
        onceki = hareket.AnlikDurum;
    }

    // Her döngü kendi nesnesinde: alçak geçiren süzgeç yalnızca kendi kaynağını etkilesin
    AudioSource Dongu(SesAdi ad)
    {
        SesKutuphanesi.Kayit k = kutuphane != null ? kutuphane.Bul(ad) : null;
        if (k == null || k.klipler.Length == 0) return null;
        var g = new GameObject("Ses_" + ad);
        g.transform.SetParent(transform, false);
        var s = g.AddComponent<AudioSource>();
        s.playOnAwake = false;
        s.clip = k.klipler[0];
        s.loop = true;
        s.volume = 0f;
        s.spatialBlend = 0f;
        if (ad == SesAdi.UcusRuzgari) ruzgarSuzgec = g.AddComponent<AudioLowPassFilter>();
        return s;
    }

    // Kamera ve animasyon yerini aldıktan sonra
    void LateUpdate()
    {
        if (Time.deltaTime <= 0f) { DonguleriSustur(); return; }
        var durum = hareket.AnlikDurum;
        if (durum != onceki) DurumDegisti(onceki, durum);
        // Çarpıp sonra suya düşerse ikisi de duyulur
        if (hareket.SudaBatiyor && !batiyordu && durum == LeylekHareket.Durum.Kapaklanma && onceki == durum) SesCalar.Cal(SesAdi.SuyaDusme);
        batiyordu = hareket.SudaBatiyor;
        onceki = durum;
        if (durum == LeylekHareket.Durum.Havada || durum == LeylekHareket.Durum.Ucus) dususHizi = Mathf.Max(0f, -hareket.DikeyHiz);

        Adimlar(durum);
        Kanat();
        FrenKanadi(durum);
        Donguler(durum);
        Su();
    }

    void DurumDegisti(LeylekHareket.Durum eski, LeylekHareket.Durum yeni)
    {
        switch (yeni)
        {
            case LeylekHareket.Durum.Yerde:
                if (eski != LeylekHareket.Durum.Kapaklanma) SesCalar.Cal(SesAdi.Konma, Mathf.Lerp(0.45f, 1f, dususHizi / 9f), Mathf.Lerp(1.12f, 0.94f, dususHizi / 9f));
                break;
            case LeylekHareket.Durum.Kalkis:
                SesCalar.Cal(SesAdi.KanatVurus, 1.15f, 0.92f);
                break;
            case LeylekHareket.Durum.Havada:
                if (eski == LeylekHareket.Durum.Yerde && hareket.DikeyHiz > 1f) SesCalar.Cal(SesAdi.KanatVurus, 0.5f, 1.3f);   // zıplama: kısa ve tiz
                break;
            case LeylekHareket.Durum.Kapaklanma:
                SesCalar.Cal(hareket.SudaBatiyor ? SesAdi.SuyaDusme : SesAdi.Carpma);
                if (!hareket.SudaBatiyor) SesCalar.Cal(SesAdi.Konma, 1.3f, 0.85f, 0.38f);   // gövde yere serilir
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
            float kosu = Mathf.InverseLerp(2f, hareket.kosmaHizi, hareket.Hiz);
            SesCalar.Cal(YumusakZemin() ? SesAdi.AdimYumusak : SesAdi.AdimSert, Mathf.Lerp(0.65f, 1f, kosu), solAyak ? 0.96f : 1.03f);
        }
        oncekiAdim = adim;
    }

    AnimatorStateInfo Animasyon() => anim.IsInTransition(0) ? anim.GetNextAnimatorStateInfo(0) : anim.GetCurrentAnimatorStateInfo(0);

    void Kanat()
    {
        float k = hareket.KanatVurusIlerleme;
        if (k >= 0f && (oncekiKanat < 0f || k < oncekiKanat)) SesCalar.Cal(SesAdi.KanatVurus);
        oncekiKanat = k;
    }

    // Frende tutunma çırpması: animasyon hıza göre iki klibin karışımıdır (3–3,75 çırpış/sn), bu yüzden kolun kendisi izlenir.
    // Dönüşün x'i kanat yukarıdayken en küçüktür; oradan artmaya başlayınca kanat iniyordur
    const float kolPayi = 0.025f;
    void FrenKanadi(LeylekHareket.Durum durum)
    {
        if (ustKol == null || durum != LeylekHareket.Durum.Ucus || !hareket.Frenliyor || hareket.KanatVurusIlerleme >= 0f || Animasyon().shortNameHash != frenDurumu) { kanatIniyor = true; kolUcu = -1f; return; }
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
        SesCalar.Cal(SesAdi.FrenKanat);
    }

    // Döngüler: düzey, perde ve süzgeç hareketi yumuşakça izler
    void Donguler(LeylekHareket.Durum durum)
    {
        bool ucuyor = durum == LeylekHareket.Durum.Ucus || durum == LeylekHareket.Durum.Kalkis;
        float h = ucuyor ? Mathf.InverseLerp(ruzgarHizi.x, ruzgarHizi.y, hareket.Hiz) : 0f;
        Ayarla(ruzgar, SesAdi.UcusRuzgari, ucuyor ? Mathf.Lerp(0.12f, 1f, h * h) : 0f, Mathf.Lerp(ruzgarPerdesi.x, ruzgarPerdesi.y, h), 2.5f);
        if (ruzgarSuzgec != null) ruzgarSuzgec.cutoffFrequency = Mathf.Lerp(ruzgarSuzgec.cutoffFrequency, ruzgarSuzgeci.x * Mathf.Pow(ruzgarSuzgeci.y / ruzgarSuzgeci.x, h), 1f - Mathf.Exp(-6f * Time.deltaTime));
        Ayarla(termik, SesAdi.TermikRuzgar, Mathf.Clamp01(hareket.TermikOrani), 1f, 1.5f);
    }

    void Ayarla(AudioSource s, SesAdi ad, float hedef, float perde, float gecis)
    {
        if (s == null) return;
        float duzey = hedef * kutuphane.Bul(ad).duzey * SesCalar.EfektDuzeyi;
        s.volume = Mathf.MoveTowards(s.volume, duzey, (duzey < s.volume ? gecis * 0.22f : gecis) * Time.deltaTime);   // kesilirken daha yavaş
        s.pitch = Mathf.Lerp(s.pitch, perde, 1f - Mathf.Exp(-6f * Time.deltaTime));
        if (s.volume > 0.001f && !s.isPlaying) { s.time = Random.Range(0f, s.clip.length * 0.9f); s.Play(); }
        else if (s.volume <= 0.001f && s.isPlaying) s.Pause();
    }

    void DonguleriSustur()
    {
        foreach (AudioSource s in new[] { ruzgar, termik, siyirma })
            if (s != null && s.isPlaying) { s.volume = 0f; s.Pause(); }
    }

    // Suya değerek uçma
    void Su()
    {
        bool degiyor = Time.time - hareket.SonSuTemasi < 0.12f;
        if (degiyor && !suyaDegiyor) SesCalar.Cal(SesAdi.SuSicrama);
        suyaDegiyor = degiyor;
        Ayarla(siyirma, SesAdi.SuSiyirma, degiyor ? Mathf.InverseLerp(3f, 25f, hareket.Hiz) * 0.6f + 0.4f : 0f, Mathf.Lerp(0.9f, 1.15f, hareket.Hiz / 30f), 4f);
    }

    // Zemin: çim, toprak ve kum yumuşak, gerisi serttir. Çarpışma modelinde renk yoktur; aynı addaki görünen arazinin palet satırı okunur.
    // Üçgenler parçaya ilk basıldığında 8 m'lik hücrelere bir kez ayrılır.
    const float hucre = 8f;
    const string carpismaEki = "_Carpisma";
    class Arazi { public volatile bool hazir; public Transform yer; public Vector3[] kose; public Vector2[] uv; public int[] ucgen; public readonly Dictionary<Vector2Int, List<int>> hucreler = new Dictionary<Vector2Int, List<int>>(); }
    readonly Dictionary<Collider, Arazi> araziler = new Dictionary<Collider, Arazi>();

    bool YumusakZemin()
    {
        if (hareket.IcMekan || !Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, out RaycastHit yer, 1.5f, hareket.carpismaKatmanlari, QueryTriggerInteraction.Ignore)) return false;
        if (!araziler.TryGetValue(yer.collider, out Arazi a)) araziler[yer.collider] = a = AraziKur(yer.collider);
        if (a == null || a.yer == null) return false;
        if (!a.hazir) return true;   // hücreler arka planda ayrılırken; arazinin çoğu çimdir

        Vector3 p = a.yer.InverseTransformPoint(yer.point);
        if (!a.hucreler.TryGetValue(new Vector2Int(Mathf.FloorToInt(p.x / hucre), Mathf.FloorToInt(p.z / hucre)), out List<int> liste)) return false;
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
        return satir == 0 || satir == 1 || satir == 12 || satir == 4 || satir == 5;   // Arazi.shader ile aynı: çim, toprak, kum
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
