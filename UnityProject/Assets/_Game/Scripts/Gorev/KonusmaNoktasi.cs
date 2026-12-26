using System;
using UnityEngine;

// Konuşulabilen karakter: görev, karakterin üstüne ekler ve ne olacağını verir
public class KonusmaNoktasi : EtkilesimNoktasi
{
    public Action konus;

    public override string YaziAnahtari => "etkilesim.konus";
    public override bool Kullanilabilir => konus != null && !Diyalog.Acik && !CizgiRoman.Acik;
    public override void Etkiles() => konus();

    void Awake()
    {
        alan = new Vector2(3.4f, 2.8f);
        simgeYeri = new Vector2(0f, 1.5f);
    }
}
