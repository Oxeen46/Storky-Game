using System;
using System.Collections.Generic;
using UnityEngine;

// Rookstone'un taş kapaklı kemerleri: tuba her çaldığında kapaklar iki kanat gibi açılır, bir süre sonra kapanır.
public class AdaKemer : MonoBehaviour
{
    // Ayarlar (görev verir)
    public float periyot = 4f, acikSure = 2.2f, hareketSuresi = 0.35f, acilmaAcisi = 105f;
    [Tooltip("Kapanırken geçişin hâlâ sayıldığı pay (sn).")]
    public float pay = 0.15f;
    public Action caldi;

    // Durum
    readonly List<Transform> menteseler = new List<Transform>();
    readonly List<float> yonler = new List<float>();
    float baslangic, acilma;
    int sonTur = -1;
    bool aciliyor;

    public float Evre => Mathf.Repeat(Time.time - baslangic, periyot);
    public bool Acik => Evre < acikSure + pay;

    public void Ekle(Transform mentese, float yon)
    {
        menteseler.Add(mentese);
        yonler.Add(yon);
    }

    // Akış
    void OnEnable() => baslangic = Time.time;

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;
        int tur = (int)((Time.time - baslangic) / periyot);
        if (tur != sonTur)
        {
            sonTur = tur;
            caldi?.Invoke();
        }
        bool acilsin = Evre < acikSure;
        // Ritim tutulabilsin diye hep ortadaki kemerden duyulur
        if (acilsin != aciliyor && menteseler.Count > 0)
            SesCalar.CalYer(SesAdi.KemerAc, menteseler[menteseler.Count / 2].position, 60f, 1f, acilsin ? 1f : 0.88f);
        aciliyor = acilsin;
        acilma = Mathf.MoveTowards(acilma, acilsin ? 1f : 0f, dt / hareketSuresi);
        float a = acilmaAcisi * Mathf.SmoothStep(0f, 1f, acilma);
        for (int i = 0; i < menteseler.Count; i++) menteseler[i].localRotation = Quaternion.Euler(0f, yonler[i] * a, 0f);
    }
}
