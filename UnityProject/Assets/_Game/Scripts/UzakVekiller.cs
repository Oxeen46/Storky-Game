using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Stopwatch = System.Diagnostics.Stopwatch;

// Uzak vekiller (HLOD, Oturum 41): kameradan uzak bölgenin yüzlerce modeli yerine tek parça sade hâli çizilir.
// Her bölge sahnesinin ve ana ada arazilerinin ayrı vekili vardır; vekilleri UzakVekilKurucu üretir ve buraya yazar.
// Yalnız Renderer.enabled değişir (çarpışma aynen kalır). Açıp kapama karelere bölünür; önce yakın bölge işlenir.
public class UzakVekiller : MonoBehaviour
{
    [Serializable]
    public class Vekil
    {
        public string ad;
        [Tooltip("Asıl modellerin bölge sahnesi; boşsa asıl, aşağıdaki nesnedir (ana ada arazisi).")]
        public string sahne;
        public GameObject asil;
        public Renderer parca;
        [Tooltip("Asılların kapladığı alan (dünya XZ).")]
        public Rect sinir;
        public float mesafe;

        // Durum: asillar[0..kapali) bizim tarafımızdan kapatıldı
        [NonSerialized] public List<Renderer> asillar;
        [NonSerialized] public int kapali;
        [NonSerialized] public float uzaklik;
        [NonSerialized] public bool uzakta, vekilAcik;
    }

    // Ayarlar
    public List<Vekil> vekiller = new List<Vekil>();
    [Tooltip("Asıllar, geçiş mesafesinden bu kadar yakında geri gelir; sınırda gidip gelmez.")]
    public float donusPayi = 50f;
    [Tooltip("Bir karede açılıp kapanan en çok parça.")]
    public int kareBasinaParca = 300;
    public float kontrolAraligi = 0.25f;
    [Tooltip("Bir karede açıp kapamaya ayrılan en çok süre (ms).")]
    public float kareBasinaSure = 1f;

    // Durum
    readonly List<Vekil> sirali = new List<Vekil>();
    readonly List<Renderer> gecici = new List<Renderer>();
    float sonrakiKontrol;
    long sureSonu;

    // Yaşam döngüsü
    void OnEnable()
    {
        SceneManager.sceneLoaded += SahneYuklendi;
        SceneManager.sceneUnloaded += SahneBosaldi;
        sirali.Clear();
        foreach (Vekil v in vekiller)
        {
            sirali.Add(v);
            v.uzakta = false;
            VekiliGoster(v, false);
            if (v.asil != null) Topla(v, v.asil);
        }
        for (int i = 0; i < SceneManager.sceneCount; i++) SahneYuklendi(SceneManager.GetSceneAt(i), LoadSceneMode.Additive);
        sonrakiKontrol = 0f;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= SahneYuklendi;
        SceneManager.sceneUnloaded -= SahneBosaldi;
        foreach (Vekil v in vekiller)
        {
            for (int i = 0; i < v.kapali; i++)
                if (v.asillar[i] != null) v.asillar[i].enabled = true;
            v.asillar = null;
            v.kapali = 0;
            VekiliGoster(v, false);
        }
    }

    void SahneYuklendi(Scene sahne, LoadSceneMode mod)
    {
        if (!sahne.isLoaded) return;
        Vekil v = vekiller.Find(x => x.sahne == sahne.name);
        if (v == null || v.asillar != null) return;
        foreach (GameObject kok in sahne.GetRootGameObjects()) Topla(v, kok);
    }

    void SahneBosaldi(Scene sahne)
    {
        Vekil v = vekiller.Find(x => x.sahne == sahne.name);
        if (v == null) return;
        v.asillar = null;
        v.kapali = 0;
    }

    // Duman gibi parçacıklar vekil açıkken de görünür; baştan kapalı olanlara dokunulmaz
    void Topla(Vekil v, GameObject kok)
    {
        if (v.asillar == null) v.asillar = new List<Renderer>();
        kok.GetComponentsInChildren(true, gecici);
        foreach (Renderer r in gecici)
            if (r.enabled && !(r is ParticleSystemRenderer)) v.asillar.Add(r);
        gecici.Clear();
    }

    // Her kare
    void Update()
    {
        if (Time.unscaledTime >= sonrakiKontrol)
        {
            sonrakiKontrol = Time.unscaledTime + kontrolAraligi;
            MesafeleriOlc();
        }
        // Menüdeyken dünya çizilmez; hepsi bir karede yerleşir
        int hak = AnaMenu.Acik ? int.MaxValue : kareBasinaParca;
        sureSonu = AnaMenu.Acik ? long.MaxValue : Stopwatch.GetTimestamp() + (long)(kareBasinaSure * 0.001f * Stopwatch.Frequency);
        for (int i = 0; i < sirali.Count && hak > 0; i++) hak -= Ilerle(sirali[i], hak);
    }

    void MesafeleriOlc()
    {
        Camera kamera = Camera.main;
        if (kamera == null) return;
        Vector3 k = kamera.transform.position;
        foreach (Vekil v in sirali)
        {
            float dx = Mathf.Max(v.sinir.xMin - k.x, 0f, k.x - v.sinir.xMax);
            float dz = Mathf.Max(v.sinir.yMin - k.z, 0f, k.z - v.sinir.yMax);
            v.uzaklik = Mathf.Sqrt(dx * dx + dz * dz);
            v.uzakta = v.uzaklik > (v.uzakta ? v.mesafe - donusPayi : v.mesafe);
        }
        // Yakından uzağa; sıra az değiştiği için yerleştirerek sıralanır (çöp bırakmaz)
        for (int i = 1; i < sirali.Count; i++)
        {
            Vekil v = sirali[i];
            int j = i - 1;
            for (; j >= 0 && sirali[j].uzaklik > v.uzaklik; j--) sirali[j + 1] = sirali[j];
            sirali[j + 1] = v;
        }
    }

    // Geçiş: vekil, asılların tamamı açılana kadar görünür kalır; arada boşluk olmaz
    int Ilerle(Vekil v, int hak)
    {
        if (v.asillar == null) return 0;
        int once = v.kapali;
        if (v.uzakta)
        {
            if (!v.vekilAcik) VekiliGoster(v, true);
            int son = (int)Mathf.Min(v.asillar.Count, (long)v.kapali + hak);
            for (; v.kapali < son && !SureBitti(v.kapali); v.kapali++)
                if (v.asillar[v.kapali] != null) v.asillar[v.kapali].enabled = false;
        }
        else
        {
            int son = Mathf.Max(0, v.kapali - hak);
            while (v.kapali > son && !SureBitti(v.kapali))
            {
                v.kapali--;
                if (v.asillar[v.kapali] != null) v.asillar[v.kapali].enabled = true;
            }
            if (v.kapali == 0 && v.vekilAcik) VekiliGoster(v, false);
        }
        return Mathf.Abs(v.kapali - once);
    }

    // Saat her 16 parçada bir okunur
    bool SureBitti(int sira) => (sira & 15) == 0 && Stopwatch.GetTimestamp() > sureSonu;

    static void VekiliGoster(Vekil v, bool goster)
    {
        v.vekilAcik = goster;
        if (v.parca != null) v.parca.enabled = goster;
    }
}
