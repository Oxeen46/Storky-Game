using System.Collections.Generic;
using UnityEngine;

// Ses yerine görünen müzik: kaynaktan yayılan halkalar ve havada titreşen notalar. Dinleyen verilirse uzaktayken
// notalar onun önünde, sesin geldiği yönden süzülür; yaklaştıkça sıklaşır ve büyür.
public class AdaNota : MonoBehaviour
{
    // Ayarlar (görev verir)
    public Material malzeme;
    public Transform dinleyen;
    public float menzil = 150f, olcu = 1f;
    [Tooltip("0: yakınlığa göre sıklaşır.")]
    public float sabitAralik;
    public bool sus;
    [Tooltip("Her vuruşta çalan ses, menzili (m) ve düzeyi.")]
    public SesAdi ses = SesAdi.TubaNota;
    public float sesMenzili = 400f, sesDuzeyi = 1f;
    [Tooltip("Kaynaktan yayılan ses halkaları görünsün mü.")]
    public bool halkaGoster = true;
    public Color renk = new Color(1f, 0.78f, 0.25f);

    // Sabitler
    const int notaSayisi = 10, halkaSayisi = 3;
    const float notaOmru = 2f, halkaOmru = 1.2f, yakindaSayilan = 25f, halkaMenzili = 70f;
    static readonly Color bozukRenk = new Color(0.45f, 0.45f, 0.5f);

    // Durum
    Transform[] notalar, halkalar;
    Vector3[] hizlar;
    float[] notaBaslari, halkaBaslari;
    readonly List<Transform> biriken = new List<Transform>();
    Mesh halkaOrgu;
    float sonraki;
    int nota, halka;

    // Kurulum
    void Kur()
    {
        if (notalar != null) return;
        notalar = new Transform[notaSayisi];
        hizlar = new Vector3[notaSayisi];
        notaBaslari = new float[notaSayisi];
        for (int i = 0; i < notaSayisi; i++)
        {
            notalar[i] = AdaSekil.Ciz(transform, "Nota", AdaSekil.Nota, malzeme, renk).transform;
            notalar[i].gameObject.SetActive(false);
        }
        halkaOrgu = MatematikParkuru.HalkaKur(1f, 0.035f);
        halkalar = new Transform[halkaSayisi];
        halkaBaslari = new float[halkaSayisi];
        for (int i = 0; i < halkaSayisi; i++)
        {
            halkalar[i] = AdaSekil.Ciz(transform, "SesHalkasi", halkaOrgu, malzeme, renk).transform;
            halkalar[i].gameObject.SetActive(false);
        }
    }

    void OnDestroy()
    {
        if (halkaOrgu != null) Destroy(halkaOrgu);
    }

    // Tek vuruş
    public void Cal()
    {
        Kur();
        SesCalar.CalYer(ses, transform.position, sesMenzili, sesDuzeyi);
        float uzak = dinleyen != null ? Vector3.Distance(dinleyen.position, transform.position) : 0f;
        float yakin = dinleyen != null ? 1f - Mathf.Clamp01(uzak / menzil) : 0.7f;
        Vector3 yer, hiz;
        if (dinleyen != null && uzak > yakindaSayilan)
        {
            Vector3 yon = (transform.position - dinleyen.position).normalized;
            yer = dinleyen.position + yon * 9f + Vector3.up * Random.Range(1f, 2.6f) + Random.insideUnitSphere * 1.5f;
            hiz = -yon * 2.5f + Vector3.up * 0.4f;
        }
        else
        {
            yer = transform.position + Random.insideUnitSphere * 0.8f;
            hiz = new Vector3(Random.Range(-1f, 1f), 2f, Random.Range(-1f, 1f));
        }
        notalar[nota].position = yer;
        notalar[nota].localScale = Vector3.one * (olcu * Mathf.Lerp(0.6f, 1.4f, yakin));
        notalar[nota].gameObject.SetActive(true);
        hizlar[nota] = hiz;
        notaBaslari[nota] = Time.time;
        nota = (nota + 1) % notaSayisi;

        if (!halkaGoster || uzak > halkaMenzili) return;
        halkalar[halka].gameObject.SetActive(true);
        halkaBaslari[halka] = Time.time;
        halka = (halka + 1) % halkaSayisi;
    }

    // Konser: geçilen her halka havada bir nota bırakır; kaçanınki eğri ve soluktur
    public void Biriktir(Vector3 yer, bool bozuk)
    {
        Kur();
        Transform t = AdaSekil.Ciz(transform, "BirikenNota", AdaSekil.Nota, malzeme, bozuk ? bozukRenk : renk).transform;
        t.position = yer;
        t.localScale = Vector3.one * 2.4f;
        t.rotation = Quaternion.Euler(0f, 0f, bozuk ? 55f : 0f);
        biriken.Add(t);
    }

    public void Temizle()
    {
        foreach (Transform t in biriken) if (t != null) Destroy(t.gameObject);
        biriken.Clear();
    }

    // Akış
    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;
        Kur();
        if (!sus && Time.time >= sonraki)
        {
            float uzak = dinleyen != null ? Vector3.Distance(dinleyen.position, transform.position) : 0f;
            sonraki = Time.time + (sabitAralik > 0f ? sabitAralik : Mathf.Lerp(0.35f, 1.6f, Mathf.Clamp01(uzak / menzil)));
            Cal();
        }
        Camera k = Camera.main;
        float bak = k != null ? k.transform.eulerAngles.y : 0f;
        for (int i = 0; i < notaSayisi; i++)
        {
            if (!notalar[i].gameObject.activeSelf) continue;
            float t = (Time.time - notaBaslari[i]) / notaOmru;
            if (t >= 1f) { notalar[i].gameObject.SetActive(false); continue; }
            notalar[i].position += (hizlar[i] + Vector3.right * Mathf.Sin((Time.time + i) * 9f) * 0.8f) * dt;
            notalar[i].rotation = Quaternion.Euler(0f, bak, Mathf.Sin((Time.time + i) * 6f) * 18f);
        }
        for (int i = 0; i < halkaSayisi; i++)
        {
            if (!halkalar[i].gameObject.activeSelf) continue;
            float t = (Time.time - halkaBaslari[i]) / halkaOmru;
            if (t >= 1f) { halkalar[i].gameObject.SetActive(false); continue; }
            halkalar[i].position = transform.position;
            halkalar[i].rotation = Quaternion.Euler(90f, 0f, 0f);
            halkalar[i].localScale = new Vector3(1f, 1f, 1f - t) * Mathf.Lerp(1f, 7f, t);
        }
        for (int i = 0; i < biriken.Count; i++)
            biriken[i].position += Vector3.up * (Mathf.Sin(Time.time * 4f + i) * 0.35f * dt);
    }
}
