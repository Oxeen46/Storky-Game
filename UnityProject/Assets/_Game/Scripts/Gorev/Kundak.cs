using System;
using System.Collections;
using UnityEngine;

// Yerde duran kundak. Etkileşince Storky başına geçer, gagasıyla alır ve taşımaya başlar (Safa, Oturum 47).
// Kundağı GorevYonetici koyar; alınınca model gizlenir, taşınan kundağı LeylekModel gösterir.
public class Kundak : EtkilesimNoktasi
{
    const float tutmaUzakligi = 0.55f;      // KundakAlma klibi bu uzaklıktan alır (docs/TEKNIK.md)
    const float yakinlik = 2f, gecisSuresi = 0.45f, alisSuresi = 1.05f;

    // Durum
    public bool Alindi { get; private set; }
    bool aliniyor;

    public override string YaziAnahtari => "etkilesim.kundak";
    public override bool Kullanilabilir => !aliniyor && !Diyalog.Acik && !CizgiRoman.Acik;
    public override bool GagaUzatir => false;
    public override void Etkiles() => StartCoroutine(Al());

    public override bool Icinde(Vector3 p)
    {
        Vector3 d = p - transform.position;
        return Mathf.Abs(d.y) < 1.2f && new Vector2(d.x, d.z).magnitude < yakinlik;
    }

    void Awake() => simgeYeri = new Vector2(0f, 0.7f);

    // Alma
    IEnumerator Al()
    {
        aliniyor = true;
        var leylek = FindAnyObjectByType<LeylekHareket>();
        var giris = leylek.GetComponent<LeylekGiris>();
        var model = leylek.GetComponent<LeylekModel>();
        giris.yalnizBakis = true;       // alırken kamera serbest (geri bildirim, Oturum 49)

        Vector3 yon = transform.position - leylek.transform.position;
        yon.y = 0f;
        yon = yon.sqrMagnitude > 0.01f ? yon.normalized : leylek.transform.forward;
        float yaw = Mathf.Atan2(yon.x, yon.z) * Mathf.Rad2Deg;
        Vector3 hedef = transform.position - yon * tutmaUzakligi;
        for (float t = 0f; t < gecisSuresi; t += Time.deltaTime)
        {
            leylek.Don(yaw, 540f * Time.deltaTime);
            Vector3 d = hedef - leylek.transform.position;
            d.y = 0f;
            leylek.Kay(Vector3.ClampMagnitude(d, 3f * Time.deltaTime));
            yield return null;
        }
        model.KundakAl(() =>
        {
            foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        });
        yield return new WaitForSeconds(alisSuresi);
        giris.yalnizBakis = false;
        Alindi = true;
    }
}
