using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

// İç mekâna giriş ve çıkış: kapıda etkileşim → siyah ekran → sahne değişir → ekran açılır.
// Dunya sahnesinde bir tane bulunur. İç sahne ek sahne olarak yüklenir; dünya bellekte kalır, yalnızca nesneleri kapatılır.
public class IcMekanGecisi : MonoBehaviour
{
    // Ayarlar
    [Tooltip("Ekranın kararma ve açılma süresi (sn).")]
    public float kararmaSuresi = 0.35f;
    // İç sahne deniz seviyesinden yukarı taşınır: 0 m ve altındaki zemin su sayılır
    const float icYukseklik = 200f;

    // Dışa açık durum
    public static IcMekanGecisi Aktif { get; private set; }
    public static bool Mesgul => Aktif != null && Aktif.gecisSuruyor;
    public static bool Iceride => Aktif != null && Aktif.sahne != null;
    public static string YerAdi => Iceride ? Aktif.sahne.yerAdi : "";
    public float Karartma { get; private set; }
    // İçeri girildi, ekran daha siyah: görev, karakterlerin yerini burada değiştirir (iç sahnenin adı)
    public static event System.Action<string> Girildi;
    public static string SahneAdi => Iceride ? Aktif.sahne.gameObject.scene.name : "";
    // İç sahnedeki yerin oyundaki karşılığı
    public static Vector3 IcNokta(Vector3 p) => p + Vector3.up * icYukseklik;
    // Kapılar kullanılabilir mi (geçiş sürmüyor, bölge sahneleri yüklendi)
    public static bool GecisHazir => Aktif != null && !Aktif.gecisSuruyor && (Aktif.bolgeler == null || Aktif.bolgeler.Hazir);

    // Bağlantılar
    LeylekHareket leylek;
    LeylekGiris giris;
    LeylekKamera kamera;
    BolgeYukleyici bolgeler;

    // Durum
    bool gecisSuruyor, girisAcikti;
    KapiGecisi disKapi;
    IcMekanSahnesi sahne;
    Scene dunyaSahnesi;
    readonly List<GameObject> kapatilanlar = new List<GameObject>();

    // Leylek içerideyken lamba ışığı alan materyal kopyaları kullanır
    static readonly int idIcKonum = Shader.PropertyToID("_StorkyIcKonum");   // pencere manzarası (PencereKupHarita)
    static readonly int idIcMekan = Shader.PropertyToID("_IcMekan");
    readonly Dictionary<Material, Material> icMateryaller = new Dictionary<Material, Material>();
    readonly List<(Renderer cizici, Material[] eski)> degisenler = new List<(Renderer, Material[])>();

    // Yaşam döngüsü
    void Awake()
    {
        Aktif = this;
        leylek = FindAnyObjectByType<LeylekHareket>();
        kamera = FindAnyObjectByType<LeylekKamera>();
        bolgeler = FindAnyObjectByType<BolgeYukleyici>();
        if (leylek != null) giris = leylek.GetComponent<LeylekGiris>();
    }

    void OnDestroy()
    {
        if (Aktif == this) Aktif = null;
        foreach (Material m in icMateryaller.Values) Destroy(m);
    }

    // Kapıdaki etkileşim (KapiGecisi çağırır)
    public void KapidanGec(KapiGecisi kapi)
    {
        if (leylek == null || giris == null || !GecisHazir) return;
        SesCalar.Cal(SesAdi.KapiAc);
        StartCoroutine(Iceride ? Cik() : Gir(kapi));
    }

    // Geçiş
    IEnumerator Gir(KapiGecisi kapi)
    {
        yield return Karar();

        yield return SceneManager.LoadSceneAsync(kapi.icSahne, LoadSceneMode.Additive);
        Scene ic = SceneManager.GetSceneByName(kapi.icSahne);
        KapiGecisi cikis = null;
        IcMekanSahnesi yeni = null;
        foreach (GameObject g in ic.GetRootGameObjects())
        {
            g.transform.position += Vector3.up * icYukseklik;
            if (g.CompareTag("EditorOnly")) g.SetActive(false);
            if (cikis == null) cikis = g.GetComponentInChildren<KapiGecisi>();
            if (yeni == null) yeni = g.GetComponentInChildren<IcMekanSahnesi>();
        }

        if (cikis == null || yeni == null)
        {
            Debug.LogError("IcMekanGecisi: sahnede çıkış kapısı ya da IcMekanSahnesi yok: " + kapi.icSahne, this);
            yield return SceneManager.UnloadSceneAsync(ic);
        }
        else
        {
            disKapi = kapi;
            sahne = yeni;
            DunyayiKapat(ic);
            Shader.SetGlobalVector(idIcKonum, Vector3.up * icYukseklik);
            SceneManager.SetActiveScene(ic);
            leylek.IcMekan = true;
            OyunKaydi.KonumVer(kapi.Varis, kapi.VarisYaw);   // içerideyken kapatılan oyun kapının önünde başlar
            leylek.KosmaKapali = !sahne.kosmaAcik;
            LambaIsigi(true);
            kamera.IcMekan(true, sahne.kameraMesafe);
            Koy(cikis);
            Girildi?.Invoke(kapi.icSahne);
        }
        yield return Ac();
    }

    IEnumerator Cik()
    {
        yield return Karar();
        KapiGecisi kapi = disKapi;
        DunyayaDon();
        Koy(kapi);
        yield return Ac();
    }

    // Leyleği kapının önüne, kapıya sırtı dönük koyar
    void Koy(KapiGecisi kapi)
    {
        Physics.SyncTransforms();
        leylek.Yerlestir(kapi.Varis, kapi.VarisYaw);
        kamera.IsinlanmayaUy(kapi.VarisYaw);
    }

    // İç mekânı siyah ekransız kapatır (haritadan ışınlanma da bunu kullanır)
    public void DunyayaDon()
    {
        if (sahne == null) return;
        Scene ic = sahne.gameObject.scene;
        foreach (GameObject g in ic.GetRootGameObjects()) g.SetActive(false);
        foreach (GameObject g in kapatilanlar) if (g != null) g.SetActive(true);
        kapatilanlar.Clear();
        SceneManager.SetActiveScene(dunyaSahnesi);
        SceneManager.UnloadSceneAsync(ic);
        Shader.SetGlobalVector(idIcKonum, Vector4.zero);
        sahne = null;
        disKapi = null;

        leylek.IcMekan = false;
        leylek.KosmaKapali = false;
        LambaIsigi(false);
        kamera.IcMekan(false, 0f);
        Physics.SyncTransforms();
    }

    // Haritada gösterilecek konum: içerideyken binanın kapısı
    public static Vector3 HaritaKonumu(Vector3 konum) => Iceride ? Aktif.disKapi.transform.position : konum;

    // Dünya nesneleri: leylek, kamera, arayüzler ve yöneticiler dışındakiler kapanır
    void DunyayiKapat(Scene ic)
    {
        dunyaSahnesi = gameObject.scene;
        kapatilanlar.Clear();
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene s = SceneManager.GetSceneAt(i);
            if (s == ic || !s.isLoaded) continue;
            foreach (GameObject g in s.GetRootGameObjects())
            {
                if (!g.activeSelf || Kalir(g)) continue;
                g.SetActive(false);
                kapatilanlar.Add(g);
            }
        }
    }

    bool Kalir(GameObject g) =>
        g == gameObject || g == leylek.transform.root.gameObject || g == kamera.transform.root.gameObject
        || g.GetComponent<UIDocument>() != null || g.GetComponent<BolgeYukleyici>() != null || g.GetComponent<Volume>() != null;

    void LambaIsigi(bool acik)
    {
        if (!acik)
        {
            foreach (var (cizici, eski) in degisenler) if (cizici != null) cizici.sharedMaterials = eski;
            degisenler.Clear();
            return;
        }
        foreach (Renderer r in leylek.GetComponentsInChildren<Renderer>(true))
        {
            Material[] eski = r.sharedMaterials;
            var yeni = (Material[])eski.Clone();
            bool degisti = false;
            for (int i = 0; i < yeni.Length; i++)
            {
                Material m = yeni[i];
                if (m == null || !m.HasProperty(idIcMekan)) continue;
                if (!icMateryaller.TryGetValue(m, out Material kopya))
                {
                    kopya = new Material(m);
                    kopya.SetFloat(idIcMekan, 1f);
                    kopya.EnableKeyword("_IC_MEKAN");
                    icMateryaller[m] = kopya;
                }
                yeni[i] = kopya;
                degisti = true;
            }
            if (!degisti) continue;
            degisenler.Add((r, eski));
            r.sharedMaterials = yeni;
        }
    }

    // Siyah ekran
    IEnumerator Karar()
    {
        gecisSuruyor = true;
        girisAcikti = giris.etkin;
        giris.etkin = false;
        while (Karartma < 1f) { Karartma = Mathf.MoveTowards(Karartma, 1f, Adim()); yield return null; }
        yield return null;
    }

    IEnumerator Ac()
    {
        System.GC.Collect();    // çöp ekran kararmışken toplanır, uçarken değil
        // Yeni sahnenin ilk kareleri (yükleme takılması) siyah ekranın arkasında kalır
        for (int i = 0; i < 4; i++) yield return null;
        SesCalar.Cal(SesAdi.KapiKapan);     // kapı Storky'nin arkasından kapanır
        giris.etkin = girisAcikti;
        while (Karartma > 0f) { Karartma = Mathf.MoveTowards(Karartma, 0f, Adim()); yield return null; }
        gecisSuruyor = false;
    }

    float Adim() => Mathf.Min(Time.unscaledDeltaTime, 0.05f) / Mathf.Max(0.01f, kararmaSuresi);
}
