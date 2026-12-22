using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Ana adalar (Featherby, Villamar) icin uzak vekil.
// Kamera adanin kutusundan gecisMesafesi'nden uzaksa asil arazi ve bolge renderer'lari kapatilir, yerine sade vekil gorunur.
// SetActive kullanilmaz; yalniz Renderer.enabled degisir. Kareye en fazla kareBasinaRenderer renderer islenir.
public class AdaVekili : MonoBehaviour
{
    // Ayarlar
    public string bolgeOnEki = "FeatherbyIsle_";
    public GameObject arazi;
    public Renderer[] vekilParcalari;
    public Rect sinir; // dunya XZ (x = X, y = Z)
    public float gecisMesafesi = 800f;
    public float donusPayi = 100f;
    public int kareBasinaRenderer = 1500;
    public float kontrolAraligi = 0.25f;

    // Sabitler
    const string bolgeKlasoru = "Bolgeler/";

    // Durum
    readonly List<Renderer> asilRendererlar = new List<Renderer>();
    readonly HashSet<Renderer> bilinenler = new HashSet<Renderer>();
    readonly List<Renderer> gecici = new List<Renderer>();
    readonly List<Renderer> yeniListe = new List<Renderer>();
    readonly List<MeshRenderer> geciciMesh = new List<MeshRenderer>();
    int kapaliSayisi;        // asilRendererlar[0..kapaliSayisi) bizim tarafimizdan kapatildi
    bool hedefVekil;
    bool vekilAcik;
    bool yenidenTopla;
    float sonrakiKontrol;

    // Disaridan sorgu
    static readonly List<AdaVekili> ornekler = new List<AdaVekili>();
    public bool VekildeMi { get { return hedefVekil; } }

    // Herhangi bir ada su an vekil gosteriyor mu (F2 vb. icin)
    public static bool HerhangiVekildeMi()
    {
        for (int i = 0; i < ornekler.Count; i++)
            if (ornekler[i] != null && ornekler[i].hedefVekil) return true;
        return false;
    }

    // Yasam dongusu
    void OnEnable()
    {
        if (!Application.isPlaying) return;
        ornekler.Add(this);
        SceneManager.sceneLoaded += SahneDegisti;
        SceneManager.sceneUnloaded += SahneBosaldi;
        VekilAyarla(false);
        yenidenTopla = true;
        sonrakiKontrol = 0f;
    }

    void OnDisable()
    {
        if (!Application.isPlaying) return;
        ornekler.Remove(this);
        SceneManager.sceneLoaded -= SahneDegisti;
        SceneManager.sceneUnloaded -= SahneBosaldi;
        HepsiniAc();
    }

    void OnDestroy()
    {
        if (!Application.isPlaying) return;
        HepsiniAc();
    }

    void SahneDegisti(Scene sahne, LoadSceneMode mod) { yenidenTopla = true; }
    void SahneBosaldi(Scene sahne) { yenidenTopla = true; }

    void Update()
    {
        if (!Application.isPlaying) return;

        if (yenidenTopla)
        {
            yenidenTopla = false;
            Topla();
        }

        if (Time.unscaledTime >= sonrakiKontrol)
        {
            sonrakiKontrol = Time.unscaledTime + kontrolAraligi;
            HedefiBelirle();
        }

        Ilerle();
    }

    // Mesafe ve hedef
    void HedefiBelirle()
    {
        Camera kamera = Camera.main;
        if (kamera == null) return;

        float uzaklik = KutuUzakligi(kamera.transform.position);
        if (!hedefVekil && uzaklik > gecisMesafesi) hedefVekil = true;
        else if (hedefVekil && uzaklik < gecisMesafesi - donusPayi) hedefVekil = false;
    }

    float KutuUzakligi(Vector3 konum)
    {
        float dx = Mathf.Max(Mathf.Max(sinir.xMin - konum.x, 0f), konum.x - sinir.xMax);
        float dz = Mathf.Max(Mathf.Max(sinir.yMin - konum.z, 0f), konum.z - sinir.yMax);
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    // Gecis
    void Ilerle()
    {
        if (hedefVekil)
        {
            if (!vekilAcik) VekilAyarla(true);

            int sinirIndeks = Mathf.Min(asilRendererlar.Count, kapaliSayisi + kareBasinaRenderer);
            while (kapaliSayisi < sinirIndeks)
            {
                Renderer r = asilRendererlar[kapaliSayisi];
                if (r != null) r.enabled = false;
                kapaliSayisi++;
            }
        }
        else
        {
            int altSinir = Mathf.Max(0, kapaliSayisi - kareBasinaRenderer);
            while (kapaliSayisi > altSinir)
            {
                kapaliSayisi--;
                Renderer r = asilRendererlar[kapaliSayisi];
                if (r != null) r.enabled = true;
            }
            if (kapaliSayisi == 0 && vekilAcik) VekilAyarla(false);
        }
    }

    void VekilAyarla(bool acik)
    {
        vekilAcik = acik;
        if (vekilParcalari == null) return;
        for (int i = 0; i < vekilParcalari.Length; i++)
            if (vekilParcalari[i] != null) vekilParcalari[i].enabled = acik;
    }

    void HepsiniAc()
    {
        for (int i = 0; i < asilRendererlar.Count; i++)
            if (asilRendererlar[i] != null) asilRendererlar[i].enabled = true;
        kapaliSayisi = 0;
        hedefVekil = false;
        VekilAyarla(false);
    }

    // Renderer listesi
    void Topla()
    {
        // Onceden isledigimiz (kapattigimiz) renderer'lar once gelir, sira korunur
        yeniListe.Clear();
        bilinenler.Clear();

        int korunan = 0;
        for (int i = 0; i < asilRendererlar.Count; i++)
        {
            Renderer r = asilRendererlar[i];
            if (r == null) continue;
            if (i < kapaliSayisi) korunan++;
            yeniListe.Add(r);
            bilinenler.Add(r);
        }
        // Korunanlar basta kalmali: kapali olanlari one al
        // (eski liste zaten kapaliSayisi kadari basta oldugu icin sira bozulmaz)

        if (arazi != null)
        {
            arazi.GetComponentsInChildren(true, geciciMesh);
            for (int i = 0; i < geciciMesh.Count; i++) Ekle(geciciMesh[i]);
            geciciMesh.Clear();
        }

        for (int s = 0; s < SceneManager.sceneCount; s++)
        {
            Scene sahne = SceneManager.GetSceneAt(s);
            if (!sahne.isLoaded) continue;
            if (!BolgeSahnesiMi(sahne)) continue;

            GameObject[] kokler = sahne.GetRootGameObjects();
            for (int k = 0; k < kokler.Length; k++)
            {
                kokler[k].GetComponentsInChildren(true, gecici);
                for (int i = 0; i < gecici.Count; i++) Ekle(gecici[i]);
                gecici.Clear();
            }
        }

        asilRendererlar.Clear();
        asilRendererlar.AddRange(yeniListe);
        yeniListe.Clear();
        bilinenler.Clear();
        kapaliSayisi = korunan;

        // Vekildeysek yeni renderer'lar da sirayla kapanacak (Ilerle). Asildaysak zaten aciklar.
    }

    void Ekle(Renderer r)
    {
        if (r == null || !r.enabled) return; // bugun kapali olanlar listeye alinmaz
        if (r is ParticleSystemRenderer) return; // baca dumani vekil acikken de gorunsun
        if (!bilinenler.Add(r)) return;
        yeniListe.Add(r);
    }

    bool BolgeSahnesiMi(Scene sahne)
    {
        string yol = sahne.path;
        if (string.IsNullOrEmpty(yol) || !yol.Contains(bolgeKlasoru)) return false;
        return System.IO.Path.GetFileNameWithoutExtension(yol).StartsWith(bolgeOnEki);
    }
}
