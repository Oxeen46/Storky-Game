using System;
using UnityEngine;
using Random = UnityEngine.Random;

// Oyunun müziği (Oturum 53): gerçek piyano ve tuba kayıtlarıyla kurulan parçalar (Sesler/Muzik), SesCalar'ın havuzunda durur.
// Sıra: çizgi roman sayfasının kendi müziği, ana menü, görevin istediği parça, serbest uçuşta yere ve vakte göre arada bir çalan parça.
// Görev müziği her karede istenir (Iste); istenmez olunca kendiliğinden söner, görev yarıda bırakılınca takılı kalmaz.
public class MuzikCalar : MonoBehaviour
{
    // Dosya adları bu adlardır. Aynı anda birden çok istek varsa sonda duran kazanır
    public enum Parca { Yok, AnaMenu, Featherby, Villamar, AcikDeniz, Gezinti, Gece, Firtina, Sinsi, Telas, Oyun, Safak, Sus, Sayfa }

    // Düzey, art arda tekrar sayısı (0: hep döner) ve tekrarlardan sonraki sessizlik (sn)
    static (float duzey, int tekrar, float dinlenme) Ayar(Parca p) => p switch
    {
        Parca.AnaMenu => (0.62f, 0, 0f),
        Parca.Sayfa => (0.62f, 0, 0f),
        Parca.Safak => (0.60f, 0, 0f),
        Parca.Oyun => (0.40f, 0, 0f),
        Parca.Telas => (0.42f, 2, 25f),
        Parca.Firtina => (0.50f, 2, 40f),
        Parca.Sinsi => (0.40f, 2, 45f),
        Parca.Gece => (0.30f, 1, 0f),
        _ => (0.32f, 1, 0f),
    };

    static readonly Vector2 ilkBekleme = new Vector2(8f, 14f), gunduzArasi = new Vector2(70f, 130f), geceArasi = new Vector2(50f, 95f), gorevSonrasi = new Vector2(25f, 45f);
    const float acilma = 1.6f, sonme = 1.3f, ortamSonme = 3.5f, konusmaPayi = 0.4f, menuPayi = 0.6f, sayfaPayi = 0.45f, icPayi = 0.55f;

    // İstek
    static readonly float[] istekSonu = new float[(int)Parca.Sayfa + 1];

    /// <summary>Bu parça çalsın; istenen süre boyunca (sn) yenilenmezse söner. Sus: hiç müzik çalmasın.</summary>
    public static void Iste(Parca p, float sure = 0.5f) => istekSonu[(int)p] = Mathf.Max(istekSonu[(int)p], Time.unscaledTime + sure);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla()
    {
        Array.Clear(istekSonu, 0, istekSonu.Length);
        Calan = Parca.Yok;
    }

    // Çalanlar: yenisi açılırken eskisi söner
    readonly AudioSource[] kaynaklar = new AudioSource[2];
    readonly float[] paylar = new float[2];
    SesKutuphanesi kutuphane;
    AudioClip calanKlip;
    int etkin;
    float kisma = 1f, basladi, dinlenmeSonu, ortamSayaci, sonmeSuresi = sonme;
    Parca sonOrtam;

    public static Parca Calan { get; private set; }

    public void Kur(SesKutuphanesi k)
    {
        kutuphane = k;
        for (int i = 0; i < kaynaklar.Length; i++)
        {
            AudioSource s = kaynaklar[i] = gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.ignoreListenerPause = true;
            s.spatialBlend = 0f;
            s.priority = 0;
        }
        ortamSayaci = Random.Range(ilkBekleme.x, ilkBekleme.y);
    }

    // Akış
    void Update()
    {
        float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
        Sec(dt);
        kisma = Mathf.MoveTowards(kisma, KismaPayi(), dt * 1.6f);
        float ses = OyunAyarlari.Kazanc(OyunAyarlari.Ayar.SesMuzik) * kisma;
        for (int i = 0; i < kaynaklar.Length; i++)
        {
            bool acik = i == etkin && Calan != Parca.Yok;
            paylar[i] = Mathf.MoveTowards(paylar[i], acik ? 1f : 0f, dt / (acik ? acilma : sonmeSuresi));
            if (paylar[i] <= 0f && !acik && kaynaklar[i].isPlaying) kaynaklar[i].Stop();
            if (kaynaklar[i].isPlaying) kaynaklar[i].volume = Mathf.Min(1f, duzeyler[i] * ses * Mathf.Sin(paylar[i] * Mathf.PI * 0.5f));
        }
    }
    readonly float[] duzeyler = new float[2];

    void Sec(float dt)
    {
        Parca hedef = Parca.Yok;
        AudioClip sayfa = CizgiRoman.Muzik;
        if (sayfa != null) hedef = Parca.Sayfa;
        else if (AnaMenu.Acik && !CizgiRoman.Acik) hedef = Parca.AnaMenu;
        else if (!AnaMenu.Acik)
            for (int i = istekSonu.Length - 1; i > 0 && hedef == Parca.Yok; i--) if (istekSonu[i] > Time.unscaledTime) hedef = (Parca)i;

        if (hedef == Parca.Sus) { if (Calan != Parca.Yok) Birak(sonme); return; }
        if (hedef != Parca.Yok)
        {
            AudioClip k = hedef == Parca.Sayfa ? sayfa : Klip(hedef);
            var (_, tekrar, dinlenme) = Ayar(hedef);
            ortamSayaci = hedef == Parca.AnaMenu ? Random.Range(ilkBekleme.x, ilkBekleme.y) : Random.Range(gorevSonrasi.x, gorevSonrasi.y);
            if (Calan == hedef && calanKlip == k)
            {
                // Aynı parça uzun görevde bıktırmasın: birkaç dönüşten sonra dinlenir
                if (tekrar > 0 && k != null && Time.unscaledTime - basladi > tekrar * k.length - ortamSonme) { Birak(ortamSonme); dinlenmeSonu = Time.unscaledTime + ortamSonme + dinlenme; dinlenen = hedef; }
                return;
            }
            if (dinlenen == hedef && Time.unscaledTime < dinlenmeSonu) { if (Calan != Parca.Yok) Birak(sonme); return; }
            Baslat(hedef, k, hedef != Parca.Sayfa || !BirKez(k));
            return;
        }
        Ortam(dt);
    }
    Parca dinlenen;

    // Son sayfaların müziği biter, başa dönmez
    static bool BirKez(AudioClip k) => k.name == "Final";

    // Serbest uçuş: parça bir kez çalar, sonra uzunca susar
    static bool OrtamMi(Parca p) => p is Parca.Featherby or Parca.Villamar or Parca.AcikDeniz or Parca.Gezinti or Parca.Gece;

    void Ortam(float dt)
    {
        bool gece = GunSaati.Simdi == GunSaati.Vakit.Gece;
        if (Calan != Parca.Yok)
        {
            if (!OrtamMi(Calan)) Birak(sonme);
            else if (gece != (Calan == Parca.Gece)) { Birak(ortamSonme); ortamSayaci = Random.Range(ilkBekleme.x, ilkBekleme.y); }
            else if (!kaynaklar[etkin].isPlaying)
            {
                Calan = Parca.Yok;
                Vector2 a = gece ? geceArasi : gunduzArasi;
                ortamSayaci = Random.Range(a.x, a.y);
            }
            return;
        }
        if (Time.timeScale <= 0f || CizgiRoman.Acik || Diyalog.Acik || IcMekanGecisi.Iceride || IcMekanGecisi.Mesgul || Canli.Storky == null) return;
        if ((ortamSayaci -= dt) > 0f) return;
        Parca p = gece ? Parca.Gece : OrtamSesleri.MuzikYeri(Canli.Storky.position);
        if (p == sonOrtam && !gece) p = p == Parca.Gezinti ? Parca.AcikDeniz : Parca.Gezinti;      // aynı parça art arda çalmaz
        sonOrtam = p;
        Baslat(p, Klip(p), false);
    }

    // Konuşmada, duraklatmada, sayfada ve iç mekânda geri çekilir. Ayarlar açıkken kısılmaz: müzik kaydırıcısı duyularak ayarlanır
    float KismaPayi()
    {
        if (Calan == Parca.Sayfa || AnaMenu.Acik || AyarlarMenusu.Acik) return 1f;
        if (Diyalog.Acik) return konusmaPayi;
        if (CizgiRoman.Acik) return sayfaPayi;
        if (HaritaEkrani.Acik || GorevKartlari.Acik) return menuPayi;
        return IcMekanGecisi.Iceride ? icPayi : 1f;
    }

    // Çalma
    AudioClip Klip(Parca p) => kutuphane != null ? kutuphane.Muzik(p.ToString()) : null;

    void Baslat(Parca p, AudioClip k, bool don)
    {
        if (k == null) return;
        sonmeSuresi = sonme;
        etkin = 1 - etkin;
        AudioSource s = kaynaklar[etkin];
        s.Stop();
        s.clip = calanKlip = k;
        s.loop = don;
        s.volume = 0f;
        paylar[etkin] = 0f;
        duzeyler[etkin] = Ayar(p).duzey;
        s.Play();
        basladi = Time.unscaledTime;
        Calan = p;
    }

    void Birak(float sure)
    {
        sonmeSuresi = sure;
        Calan = Parca.Yok;
        calanKlip = null;
    }
}
