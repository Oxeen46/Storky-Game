using System;
using UnityEngine;

// Konuşulabilen karakter ya da pano: görev üstüne ekler ve ne olacağını verir
public class KonusmaNoktasi : EtkilesimNoktasi
{
    public Action konus;
    public string yazi = "etkilesim.konus";
    const float yakinlik = 3.2f;

    public override string YaziAnahtari => yazi;
    public override bool Kullanilabilir => konus != null && !Diyalog.Acik && !CizgiRoman.Acik;
    public override void Etkiles() => konus();
    public override bool GagaUzatir => false;

    // Karakterin her yanından konuşulur; o Storky'ye döner
    public override bool Icinde(Vector3 p)
    {
        Vector3 d = p - transform.position;
        return Mathf.Abs(d.y) < 1.8f && new Vector2(d.x, d.z).magnitude < yakinlik;
    }

    void Awake()
    {
        alan = new Vector2(3.4f, 2.8f);
        simgeYeri = new Vector2(0f, 1.5f);
    }
}
