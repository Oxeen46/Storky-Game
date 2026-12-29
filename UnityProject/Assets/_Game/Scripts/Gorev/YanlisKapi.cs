using UnityEngine;
using UnityEngine.SceneManagement;

// Görev 7'nin bir evi (Kaynak/Gorev/YanlisAdresKur.cs kurar): kundağın yeri bu nesnedir, ileri yönü sokağa bakar. Boyalı kapı ve yanan pencereler
// evin kendi kapısının ve pencerelerinin üstündedir. Görev sürerken evin öteki pencereleri karanlıktır; ışık yalnızca uyanan pencereden çıkar.
public class YanlisKapi : MonoBehaviour
{
    // Kurulum
    public bool kirmizi;
    public string ev;                   // evin sahnedeki adı: bölge sahnesinden yüklenir, doğrudan bağlanamaz
    public GameObject[] pencereler;

    // Durum (GorevYonetici.Ana3.cs)
    [System.NonSerialized] public GameObject yanlis;        // kapıda duran, başkasının kundağı
    [System.NonSerialized] public bool dogru;               // kendi kundağı geldi
    [System.NonSerialized] public IsikKonisi isik;
    [System.NonSerialized] public SurenSes horultu;
    [System.NonSerialized] public float sayac;
    public int Renk => kirmizi ? 0 : 1;
    public bool Bitti => dogru && yanlis == null;
    static readonly int idGece = Shader.PropertyToID("_GeceIsigi");

    void OnEnable()
    {
        SceneManager.sceneLoaded += BolgeYuklendi;
        EviKarart(true);
        PencereYak(false);
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= BolgeYuklendi;
        EviKarart(false);
    }

    void BolgeYuklendi(Scene s, LoadSceneMode kip) => EviKarart(true);

    void EviKarart(bool karanlik)
    {
        GameObject g = GameObject.Find(ev);
        if (g == null) return;
        MaterialPropertyBlock d = null;
        if (karanlik) { d = new MaterialPropertyBlock(); d.SetFloat(idGece, 0f); }
        foreach (Renderer r in g.GetComponentsInChildren<Renderer>(true)) r.SetPropertyBlock(d);
    }

    public void PencereYak(bool acik)
    {
        if (pencereler.Length > 0 && pencereler[0].activeSelf != acik) pencereler[0].SetActive(acik);
    }
}
