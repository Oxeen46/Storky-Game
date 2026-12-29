using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Dünyada bir yerden gelen sesler: ateş, bayrak, kovan, çaydanlık (sürer); tekne, buhar, makine, çan (vuruş vuruş);
// kasabalıların adımı, süpürgesi, çapası; gece baykuşu, ev içi ve yüksek hava. Yere göre değişen ortam OrtamSesleri.Bolge.cs'dedir.
// SesCalar'ın ses havuzunda durur, sahneye konmaz. Kaynaklar sahne yüklenince adlarından bir kez bulunur; her türden yalnızca en yakındaki çalar.
public partial class OrtamSesleri : MonoBehaviour
{
    // Süren kaynaklar: prefab adının başı, ses, menzil (m; kameradan ölçülür, kamera Storky'nin birkaç metre gerisindedir)
    class Kaynak
    {
        public readonly string[] adlar;
        public readonly SesAdi ses;
        public readonly float menzil;
        public readonly Vector2 aralik;         // boşsa süren ses; doluysa iki vuruş arası (sn)
        public readonly List<Transform> yerler = new List<Transform>();
        public AudioSource calan;
        public Transform yakin;
        public float sonraki;

        public Kaynak(SesAdi ses, float menzil, Vector2 aralik, params string[] adlar) { this.ses = ses; this.menzil = menzil; this.aralik = aralik; this.adlar = adlar; }
    }

    readonly Kaynak[] kaynaklar =
    {
        new Kaynak(SesAdi.Ates, 18f, default, "KampAtesi", "Soba01", "TasFirin"),
        new Kaynak(SesAdi.BayrakDalga, 24f, default, "BayrakDirek"),
        new Kaynak(SesAdi.KovanVizilti, 14f, default, "AriKovani"),
        new Kaynak(SesAdi.TekneGicirti, 26f, new Vector2(4f, 9f), "BalikciTeknesi", "DaisyTeknesi", "Kayik01", "SandalKus", "MavnaKus", "YelkenliKus"),
        new Kaynak(SesAdi.BacaBuhar, 24f, new Vector2(3f, 7f), "BuharHatti", "BuharKazani"),
    };

    // Hareketin kendisiyle vuran kaynaklar
    readonly List<Transform> motorlar = new List<Transform>(), makineler = new List<Transform>();
    readonly List<EsyaHareketi> canlar = new List<EsyaHareketi>(), sallananlar = new List<EsyaHareketi>();
    readonly List<BantYuku> bantlar = new List<BantYuku>();
    int motorTuru, bantTuru, canTuru = -1;
    readonly Dictionary<EsyaHareketi, int> sallanma = new Dictionary<EsyaHareketi, int>();

    // Kasabalılar: iş kliplerinde aletin değdiği anlar (klibin oranı; Oturum 52'de kemikten ölçüldü)
    class Izlenen { public Canli kim; public Animator anim; public SesAdi ses; public int durum; public float[] anlar; public float menzil, duzey, perde, onceki; }
    static readonly float[] supurme = { 0.13f, 0.62f, 0.95f }, capalama = { 0.118f, 0.655f, 0.95f }, insanAdimi = { 0.3f, 0.8f }, leylekAdimi = { 0.06f, 0.56f };
    static readonly int idSupurme = Animator.StringToHash("Supurme"), idCapalama = Animator.StringToHash("Capalama"), idYurume = Animator.StringToHash("Yurume"), idYer = Animator.StringToHash("Yer");
    readonly List<Izlenen> izlenenler = new List<Izlenen>();
    const int enCokIzlenen = 4;
    const float isMenzili = 20f, adimMenzili = 14f, izlemeAraligi = 0.4f;

    // Durum
    AudioSource evIci, yuksek;
    float sonrakiBakis, sonrakiBaykus;
    readonly Queue<Scene> taranacak = new Queue<Scene>();
    static readonly Collider[] agaclar = new Collider[12];

    // Sahneler
    void OnEnable()
    {
        SceneManager.sceneLoaded += Yuklendi;
        for (int i = 0; i < SceneManager.sceneCount; i++) if (SceneManager.GetSceneAt(i).isLoaded) taranacak.Enqueue(SceneManager.GetSceneAt(i));
        sonrakiBaykus = Time.time + 12f;
        StartCoroutine(Tara());
    }

    void OnDisable() => SceneManager.sceneLoaded -= Yuklendi;

    void Yuklendi(Scene s, LoadSceneMode m)
    {
        if (m == LoadSceneMode.Single) taranacak.Clear();
        taranacak.Enqueue(s);
    }

    // Karede en çok bu kadar nesneye bakılır: 40 sahnenin taranması takılma yapmasın
    const int karedeBakilan = 1500;
    IEnumerator Tara()
    {
        var yigin = new Stack<Transform>();
        while (true)
        {
            int n = 0;
            while (taranacak.Count > 0)
            {
                Scene s = taranacak.Dequeue();
                if (!s.isLoaded) continue;
                foreach (GameObject g in s.GetRootGameObjects()) yigin.Push(g.transform);
                while (yigin.Count > 0)
                {
                    Transform t = yigin.Pop();
                    if (t == null) continue;
                    if (!Tani(t)) foreach (Transform c in t) yigin.Push(c);
                    if (++n % karedeBakilan == 0) yield return null;
                }
            }
            yield return null;
        }
    }

    // Tanınan nesnenin çocuklarına bakılmaz
    bool Tani(Transform t)
    {
        string ad = t.name;
        foreach (Kaynak k in kaynaklar)
            foreach (string a in k.adlar)
                if (ad.StartsWith(a, System.StringComparison.Ordinal)) { k.yerler.Add(t); return true; }
        if (ad.StartsWith("BuharMotoru", System.StringComparison.Ordinal)) { motorlar.Add(t); return true; }
        if (ad.StartsWith("SarmaMakinesi", System.StringComparison.Ordinal)) { makineler.Add(t); return true; }
        if (ad.StartsWith("CanKulesi", System.StringComparison.Ordinal))
        {
            foreach (EsyaHareketi e in t.GetComponentsInChildren<EsyaHareketi>(true)) if (e.tur == EsyaHareketi.Tur.Salla) canlar.Add(e);
            return true;
        }
        // Kuş banyosunun suyu sessizdir, yalnızca sıçraması görünür (Safa, Oturum 54)
        if (!ad.StartsWith("KusBanyosu", System.StringComparison.Ordinal) && t.TryGetComponent(out CesmeSicramasi _)) SurenSes.Kur(t, t.position + Vector3.up, SesAdi.Cesme, 32f);
        if (ad.StartsWith("DegirmenKanat", System.StringComparison.Ordinal) && t.TryGetComponent(out EsyaHareketi d)) { degirmenler.Add((d, SurenSes.Kur(transform, t.position, SesAdi.DegirmenDonus, 80f))); return true; }
        if (t.TryGetComponent(out EsyaHareketi s) && s.tur == EsyaHareketi.Tur.Salla) sallananlar.Add(s);
        if (t.TryGetComponent(out BantYuku b)) { bantlar.Add(b); return true; }
        return false;
    }

    // Akış
    void LateUpdate()
    {
        SesCalar.MenuBekleyen();
        SesCalar.KonusmaGuncelle();
        if (Time.deltaTime <= 0f)
        {
            foreach (Kaynak k in kaynaklar) SesCalar.Sustur(k.calan);
            SesCalar.Sustur(evIci);
            SesCalar.Sustur(yuksek);
            YataklariSustur();
            return;
        }
        if (Time.time >= sonrakiBakis)
        {
            sonrakiBakis = Time.time + izlemeAraligi;
            foreach (Kaynak k in kaynaklar) k.yakin = EnYakin(k.yerler, k.menzil);
            KisileriSec();
            Baykus();
            BolgeBak();
            Degirmenler();
        }
        foreach (Kaynak k in kaynaklar) KaynakCal(k);
        Makineler();
        Kisiler();
        Ortam();
    }

    static T EnYakin<T>(List<T> liste, float menzil) where T : Component
    {
        T en = null;
        float enAz = menzil;
        for (int i = liste.Count - 1; i >= 0; i--)
        {
            T c = liste[i];
            if (c == null) { liste.RemoveAt(i); continue; }
            if (!c.gameObject.activeInHierarchy) continue;
            float u = SesCalar.Uzaklik(c.transform.position);
            if (u < enAz) { enAz = u; en = c; }
        }
        return en;
    }

    void KaynakCal(Kaynak k)
    {
        if (k.aralik != default)
        {
            if (k.yakin == null || Time.time < k.sonraki) return;
            k.sonraki = Time.time + Random.Range(k.aralik.x, k.aralik.y);
            SesCalar.CalYer(k.ses, k.yakin.position, k.menzil);
            return;
        }
        if (k.calan == null)
        {
            if (k.yakin == null) return;
            k.calan = SesCalar.Dongu(k.ses, transform, k.menzil);
            if (k.calan == null) return;
        }
        if (k.yakin != null) k.calan.transform.position = k.yakin.position;
        SesCalar.Ayarla(k.calan, k.ses, k.yakin != null ? 1f : 0f, 1f, 1.5f);
    }

    // Buhar motoru: krankın her yarım turunda bir vuruş (EsyaHareketi 110°/sn). Beşik hattı: makineden her kundak çıkışında.
    // Çan: altı sallanışın ortadaki üçünde. Sallanan sandalye: her sallanışın ucunda.
    const float motorHizi = 110f;
    void Makineler()
    {
        int tur = Mathf.FloorToInt(Time.time * motorHizi / 180f);
        if (tur != motorTuru)
        {
            motorTuru = tur;
            Transform m = EnYakin(motorlar, 34f);
            if (m != null) SesCalar.CalYer(SesAdi.BuharMotoru, m.position, 34f, 1f, tur % 2 == 0 ? 1f : 0.93f);
        }

        BantYuku bant = EnYakin(bantlar, 30f);
        if (bant != null)
        {
            tur = Mathf.FloorToInt(Time.time * bant.hiz * Mathf.Max(1, bant.transform.childCount) / bant.boy);
            if (tur != bantTuru)
            {
                bantTuru = tur;
                Transform m = EnYakin(makineler, 30f);
                SesCalar.CalYer(SesAdi.BesikMakinesi, m != null ? m.position : bant.transform.position, 26f, 0.7f);
            }
        }

        if (canlar.Count > 0 && canlar[0] != null)
        {
            EsyaHareketi can = canlar[0];
            int sallanis = Mathf.FloorToInt(Mathf.Repeat(Time.time, 6f * can.hiz + can.mola) / can.hiz + 0.75f);
            if (sallanis != canTuru)
            {
                canTuru = sallanis;
                EsyaHareketi en = sallanis >= 2 && sallanis <= 4 ? EnYakin(canlar, 260f) : null;
                if (en != null) SesCalar.CalYer(SesAdi.CanKulesi, en.transform.position, 260f);
            }
        }

        EsyaHareketi salla = EnYakin(sallananlar, 14f);
        if (salla == null) return;
        int uc = Mathf.FloorToInt(salla.Evre * 2f + 0.5f);
        if (sallanma.TryGetValue(salla, out int once) && once != uc) SesCalar.CalYer(SesAdi.SalincakGicirti, salla.transform.position, 14f, 1f, uc % 2 == 0 ? 1f : 0.92f);
        sallanma[salla] = uc;
    }

    // Kasabalılar: en yakın birkaç kişinin süpürgesi, çapası ve adımı
    void KisileriSec()
    {
        izlenenler.RemoveAll(i => i.kim == null || !i.kim.isActiveAndEnabled || SesCalar.Uzaklik(i.kim.transform.position) > i.menzil);
        IReadOnlyList<Canli> hepsi = CanliYonetici.Hepsi;
        for (int i = 0; i < hepsi.Count && izlenenler.Count < enCokIzlenen; i++)
        {
            Canli c = hepsi[i];
            if (c == null || c.Seviye != Canli.Duzey.Tam || !c.isActiveAndEnabled) continue;
            float u = SesCalar.Uzaklik(c.transform.position);
            if (u > isMenzili || izlenenler.Exists(o => o.kim == c)) continue;
            var k = c as Koylu;
            bool supurur = k != null && k.durus == "Supurme", capalar = k != null && k.durus == "Capalama";
            if (!supurur && !capalar && (u > adimMenzili || !c.YerDegistirir || c.Ucan)) continue;
            izlenenler.Add(new Izlenen
            {
                kim = c,
                anim = c.GetComponent<Animator>(),
                ses = supurur ? SesAdi.Supurge : capalar ? SesAdi.Capa : SesAdi.AdimSert,
                durum = supurur ? idSupurme : capalar ? idCapalama : k != null ? idYurume : idYer,
                anlar = supurur ? supurme : capalar ? capalama : k != null && !k.Kus ? insanAdimi : leylekAdimi,
                menzil = supurur || capalar ? isMenzili : adimMenzili,
                duzey = supurur || capalar ? 1f : 0.7f,
                perde = supurur || capalar ? 1f : k != null && k.Kus ? 1.35f : 0.9f,
                onceki = -1f,
            });
        }
    }

    void Kisiler()
    {
        foreach (Izlenen i in izlenenler)
        {
            if (i.kim == null || i.anim == null || !i.anim.isActiveAndEnabled) continue;
            AnimatorStateInfo a = i.anim.GetCurrentAnimatorStateInfo(0);
            if (a.shortNameHash != i.durum || i.durum == idYer && i.kim is LeylekNpc l && !l.Yuruyor) { i.onceki = -1f; continue; }
            float simdi = a.normalizedTime;
            if (i.onceki >= 0f && simdi > i.onceki && simdi - i.onceki < 0.5f)
                foreach (float an in i.anlar)
                    if (Mathf.Floor(simdi - an) > Mathf.Floor(i.onceki - an)) { SesCalar.CalYer(i.ses, i.kim.transform.position, i.menzil, i.duzey, i.perde); break; }
            i.onceki = simdi;
        }
    }

    // Gece, yakındaki bir ağaçtan
    void Baykus()
    {
        if (Time.time < sonrakiBaykus) return;
        sonrakiBaykus = Time.time + Random.Range(15f, 40f);
        if (GunSaati.Simdi != GunSaati.Vakit.Gece || IcMekanGecisi.Iceride || Canli.Storky == null) return;
        int n = Physics.OverlapSphereNonAlloc(Canli.Storky.position, 45f, agaclar, 1 << AgacTaci.katman, QueryTriggerInteraction.Collide);
        Collider en = null;
        for (int i = 0; i < n; i++)
            if (agaclar[i].TryGetComponent(out AgacTaci _) && (en == null || SesCalar.Uzaklik(agaclar[i].bounds.center) > SesCalar.Uzaklik(en.bounds.center))) en = agaclar[i];
        if (en != null) SesCalar.CalYer(SesAdi.Baykus, en.bounds.center, 90f);
    }

    // Ev içi (fabrikanın kendi sesi vardır) ve yüksek hava
    static readonly Vector2 yuksekAraligi = new Vector2(70f, 115f);
    void Ortam()
    {
        bool evde = IcMekanGecisi.Iceride && !IcMekanGecisi.SahneAdi.StartsWith("Fabrika", System.StringComparison.Ordinal);
        if (evIci == null && evde) evIci = SesCalar.Dongu(SesAdi.OrtamEv, transform);
        SesCalar.Ayarla(evIci, SesAdi.OrtamEv, evde ? 1f : 0f, 1f, 0.5f);

        float h = !IcMekanGecisi.Iceride && Canli.Storky != null ? Mathf.InverseLerp(yuksekAraligi.x, yuksekAraligi.y, Canli.Storky.position.y) : 0f;
        if (yuksek == null && h > 0f) yuksek = SesCalar.Dongu(SesAdi.OrtamYuksek, transform);
        SesCalar.Ayarla(yuksek, SesAdi.OrtamYuksek, h, 1f, 0.3f);
        Yataklar(h);
    }

    // Değirmen kanadı döndükçe; Yan görev 16'da durunca susar
    readonly List<(EsyaHareketi kanat, SurenSes ses)> degirmenler = new List<(EsyaHareketi, SurenSes)>();
    void Degirmenler()
    {
        foreach ((EsyaHareketi kanat, SurenSes ses) in degirmenler)
            if (kanat != null && ses != null) ses.duzey = kanat.isActiveAndEnabled && kanat.hiz != 0f ? 1f : 0f;
    }
}
