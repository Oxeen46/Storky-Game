using System.Collections.Generic;
using UnityEngine;

// Gezginlere rota verir (Safa, Oturum 46): 200–900 m uzakta boş bir kapı seçer, yolu sokak ağında arar, bazen meydan ya da parktan
// geçirir. Az kişili mahallenin kapıları daha çok seçilir. Karede en çok bir arama yapılır; yalnızca oyun açılırken ve iç
// mekândan dönünce sıra uzunsa birkaç tane. Canlilar sahnesinin kökündedir; hedefleri CanliDizici yazar.
public class SokakTrafigi : MonoBehaviour
{
    // Ayarlar
    public SokakAgi ag;
    [Tooltip("Mahalle başına gezgin sayısı (ağdaki mahalle sırasıyla).")]
    public int[] mahalleHedef;
    [Tooltip("Meydan, park ve rıhtım başına aynı anda gezen sayısı (ağdaki alan sırasıyla).")]
    public int[] alanHedef;

    // Sabitler
    const float enYakin = 200f, enUzak = 900f, alanUzakligi = 700f, mahalleEnYakin = 30f;
    const int kapiOrnegi = 28, kalabalikSira = 20, kalabalikHak = 4;

    // Durum
    public static SokakTrafigi Aktif { get; private set; }
    readonly Queue<Yuruyen> sira = new Queue<Yuruyen>();
    readonly HashSet<Yuruyen> bekleyen = new HashSet<Yuruyen>();
    readonly List<int> ugraklar = new List<int>();
    readonly List<Vector3> yol = new List<Vector3>(512);
    readonly List<(int, float)> duraklar = new List<(int, float)>();
    int[][] adaKapilari, mahalleKapilari, alanDuraklari;
    int[] mahalleSay, alanSay;
    Vector3[] alanOrtasi;
    int[] kapiDolu;                 // kapıya giden ya da içeride olan
    Yuruyen kisi;
    int ayak;

    // Test için
    public IReadOnlyList<int> MahalleSayilari => mahalleSay;
    public IReadOnlyList<int> AlanSayilari => alanSay;
    public int Bekleyen => sira.Count;

    void Awake()
    {
        Aktif = this;
        var ada = new List<int>[2];
        var mah = new List<int>[ag.mahalleler.Length];
        var alan = new List<int>[ag.alanlar.Length];
        for (int i = 0; i < ada.Length; i++) ada[i] = new List<int>();
        for (int i = 0; i < mah.Length; i++) mah[i] = new List<int>();
        for (int i = 0; i < alan.Length; i++) alan[i] = new List<int>();
        for (int i = 0; i < ag.dugumler.Length; i++)
        {
            var d = ag.dugumler[i];
            if (d.tur == SokakAgi.Tur.Kapi) { ada[d.ada].Add(i); mah[d.mahalle].Add(i); }
            else if (d.tur == SokakAgi.Tur.Durak) alan[d.mahalle].Add(i);
        }
        adaKapilari = System.Array.ConvertAll(ada, l => l.ToArray());
        mahalleKapilari = System.Array.ConvertAll(mah, l => l.ToArray());
        alanDuraklari = System.Array.ConvertAll(alan, l => l.ToArray());
        alanOrtasi = new Vector3[alan.Length];
        for (int i = 0; i < alan.Length; i++)
        {
            foreach (int d in alan[i]) alanOrtasi[i] += ag.dugumler[d].yer;
            alanOrtasi[i] /= Mathf.Max(1, alan[i].Count);
        }
        mahalleSay = new int[mah.Length];
        alanSay = new int[alan.Length];
        kapiDolu = new int[ag.dugumler.Length];
    }

    void OnDestroy() { if (Aktif == this) Aktif = null; }

    // Sokak bileşenleri birlikte açılır; sıradaki istekler kalır
    public void Iste(Yuruyen y) { if (bekleyen.Add(y)) sira.Enqueue(y); }

    public void AlandanCikti(Yuruyen y)
    {
        if (y.alan >= 0) alanSay[y.alan]--;
        y.alan = -1;
    }

    // Görev için ağdan alma: kapısını bırakır; geri verilince en yakın kapıdan sürer
    public void Al(Yuruyen y)
    {
        Birak(y);
        AlandanCikti(y);
        y.enabled = false;
    }

    public void GeriVer(Yuruyen y)
    {
        float en = float.MaxValue;
        foreach (int k in adaKapilari[ag.dugumler[y.kapi].ada])
        {
            float d = (ag.dugumler[k].yer - y.transform.position).sqrMagnitude;
            if (d < en) { en = d; y.kapi = k; }
        }
        y.enabled = true;
    }

    void Birak(Yuruyen y)
    {
        if (y.hedefKapi < 0) return;
        kapiDolu[y.hedefKapi]--;
        mahalleSay[ag.dugumler[y.hedefKapi].mahalle]--;
        y.hedefKapi = -1;
    }

    // ==================== Rota ====================

    void Update()
    {
        int hak = sira.Count > kalabalikSira ? kalabalikHak : 1;
        while (hak-- > 0 && (kisi != null || sira.Count > 0)) Ilerle();
    }

    // Bir karelik iş: önce hedefler seçilir, sonra her karede bir parça aranır
    void Ilerle()
    {
        if (kisi == null)
        {
            kisi = sira.Dequeue();
            bekleyen.Remove(kisi);
            if (kisi == null || !kisi.isActiveAndEnabled) { kisi = null; return; }
            yol.Clear();
            duraklar.Clear();
            ayak = 0;
            if (Planla(kisi)) return;
            kisi.RotaYok();
            kisi = null;
            return;
        }
        if (!ag.Ara(ugraklar[ayak], ugraklar[ayak + 1], yol)) { Vazgec(); return; }
        ayak++;
        // Önceki durağın noktası şerit birleşirken kırpılmış olabilir
        if (duraklar.Count > 0 && duraklar[duraklar.Count - 1].Item1 >= yol.Count) duraklar[duraklar.Count - 1] = (yol.Count - 1, duraklar[duraklar.Count - 1].Item2);
        if (ayak < ugraklar.Count - 1) { duraklar.Add((yol.Count - 1, Random.Range(5f, 13f))); return; }
        // Yalnız geçen de yolda bir kez durup çevresine bakabilir
        if (duraklar.Count == 0 && yol.Count > 12 && Random.value < 0.4f) duraklar.Add((Random.Range(5, yol.Count - 5), Random.Range(4f, 9f)));
        Yuruyen y = kisi;
        kisi = null;
        if (yol.Count < 2) { y.RotaYok(); return; }
        y.RotaVer(yol, duraklar);
    }

    void Vazgec()
    {
        AlandanCikti(kisi);
        kisi.RotaYok();
        kisi = null;
    }

    bool Planla(Yuruyen y)
    {
        if (y.kapi < 0) return false;
        Vector3 bas = ag.dugumler[y.kapi].yer;
        int ada = ag.dugumler[y.kapi].ada, mah = ag.dugumler[y.kapi].mahalle;
        Birak(y);
        AlandanCikti(y);
        ugraklar.Clear();
        ugraklar.Add(y.kapi);

        // Meydan, park ya da rıhtım: kişisi eksik olan alandan geçirir
        int alan = AlanSec(bas, ada, y.mahalleli);
        Vector3 son = bas;
        if (alan >= 0)
        {
            int[] d = alanDuraklari[alan];
            int say = Mathf.Min(d.Length, Random.Range(3, 7));
            int once = -1;
            for (int i = 0; i < say; i++)
            {
                // Üç rastgele duraktan bir öncekine en yakını: çapraz gidip gelmez
                int en = -1;
                float enD = float.MaxValue;
                for (int k = 0; k < 3; k++)
                {
                    int q = d[Random.Range(0, d.Length)];
                    float m = (ag.dugumler[q].yer - son).sqrMagnitude;
                    if (q != once && !ugraklar.Contains(q) && m < enD) { enD = m; en = q; }
                }
                if (en < 0) continue;
                ugraklar.Add(en);
                once = en;
                son = ag.dugumler[en].yer;
            }
            if (once < 0) alan = -1;
        }

        int hedef = KapiSec(y.mahalleli ? mahalleKapilari[mah] : adaKapilari[ada], y.kapi, bas, son, y.mahalleli ? mahalleEnYakin : alan >= 0 ? 60f : enYakin);
        if (hedef < 0) hedef = KapiSec(adaKapilari[ada], y.kapi, bas, son, mahalleEnYakin);
        if (hedef < 0) return false;
        ugraklar.Add(hedef);
        y.hedefKapi = hedef;
        kapiDolu[hedef]++;
        mahalleSay[ag.dugumler[hedef].mahalle]++;
        y.alan = alan;
        if (alan >= 0) alanSay[alan]++;
        return true;
    }

    int AlanSec(Vector3 bas, int ada, bool mahalleli)
    {
        int en = -1;
        float enPuan = 0f, sinir = mahalleli ? 260f : alanUzakligi;
        for (int i = 0; i < alanOrtasi.Length; i++)
        {
            if (alanDuraklari[i].Length == 0 || ag.dugumler[alanDuraklari[i][0]].ada != ada || (alanOrtasi[i] - bas).sqrMagnitude > sinir * sinir) continue;
            int eksik = alanHedef[i] - alanSay[i];
            float puan = (eksik > 0 ? eksik : 0.04f) * Random.value;
            if (puan > enPuan) { enPuan = puan; en = i; }
        }
        return en >= 0 && Random.value < (alanHedef[en] > alanSay[en] ? 0.8f : 0.1f) ? en : -1;
    }

    int KapiSec(int[] kapilar, int simdiki, Vector3 bas, Vector3 son, float enAz)
    {
        int en = -1;
        float enPuan = float.MaxValue;
        for (int i = 0; i < kapiOrnegi; i++)
        {
            int k = kapilar[Random.Range(0, kapilar.Length)];
            if (k == simdiki || kapiDolu[k] > 0) continue;
            float m = Vector3.Distance(ag.dugumler[k].yer, son);
            if (m < enAz || m > enUzak || (ag.dugumler[k].yer - bas).sqrMagnitude < mahalleEnYakin * mahalleEnYakin) continue;
            int h = ag.dugumler[k].mahalle;
            float puan = (mahalleSay[h] + 0.5f) / Mathf.Max(0.5f, mahalleHedef[h]) + Random.value * 0.5f;
            if (puan < enPuan) { enPuan = puan; en = k; }
        }
        return en;
    }
}
