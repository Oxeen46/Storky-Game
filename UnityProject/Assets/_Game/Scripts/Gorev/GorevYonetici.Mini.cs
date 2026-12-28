using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Dört mini oyun: keşif adalarındaki Pip bayraklarından başlar; baştan açıktır, sona etkisi yoktur, istenildiği kadar oynanır.
// Kabuk burada, oyunlar MiniOyun'dan türeyen ayrı sınıflardadır.
public partial class GorevYonetici
{
    // Sıra kayıttaki rekor sırasıdır. Madalya puanları: bronz, gümüş, altın
    static readonly (Vector3 bayrak, float yon, Type oyun, int[] madalya)[] miniler =
    {
        (new Vector3(-1752f, 0f, 962f), 330f, typeof(MiniDart), new[] { 150, 250, 350 }),
        (new Vector3(-3228f, 0f, -1178f), 30f, typeof(MiniKoridor), new[] { 500, 1200, 2500 }),
        (new Vector3(632f, 0f, -668f), 205f, typeof(MiniKurdele), new[] { 8, 16, 25 }),
        (new Vector3(2338f, 0f, 1160f), 180f, typeof(MiniTop), new[] { 3, 6, 9 }),
    };
    static readonly string[] madalyaKisileri = { null, "kisi.janice", "kisi.omar", "kisi.pip" };

    MiniOyun mini;

    void MinileriEkle(List<Is> l)
    {
        for (int i = 0; i < miniler.Length; i++)
        {
            int no = i;
            l.Add(new Is { no = no, tur = IsTuru.Mini, kisi = "PipBayragi01", yer = miniler[no].bayrak, yon = miniler[no].yon, acilis = 1, oyun = _ => MiniOyna(no) });
        }
    }

    static int Madalya(int no, int puan)
    {
        int m = 0;
        foreach (int s in miniler[no].madalya) if (puan >= s) m++;
        return m;
    }

    IEnumerator MiniOyna(int no)
    {
        bool oyna = false;
        yield return kartlar.MiniKart(no, OyunKaydi.Rekor(no), v => oyna = v);
        if (!oyna) yield break;
        Vector3 donus = leylek.transform.position;
        while (oyna)
        {
            MiniOyun o = null;
            yield return Kararma(() =>
            {
                if (mini != null) Destroy(mini.gameObject);
                EmzikOduluKapat();
                var g = new GameObject("MiniOyun");
                g.transform.SetParent(gecici, false);
                mini = o = (MiniOyun)g.AddComponent(miniler[no].oyun);
                o.leylek = leylek; o.kamera = kamera; o.giris = giris; o.ekran = ekran; o.halkaMalzemesi = halkaMalzemesi;
                o.koy = (kalip, yer, yon) => { GameObject k = Koy(kalip, yer, yon); k.transform.SetParent(g.transform, true); return k; };
                stamina.Doldur();
                o.Kur();
            });
            for (int s = 3; s > 0; s--)
            {
                ekran.Buyuk(s.ToString());
                yield return new WaitForSeconds(0.8f);
            }
            ekran.Buyuk(Metinler.Al("mini.basla"));
            o.Basla();
            while (!o.Bitti) yield return null;
            int puan = o.Puan, eski = OyunKaydi.Rekor(no);
            yield return new WaitForSeconds(1.2f);
            yield return Kararma(() =>
            {
                o.Topla();
                o.gameObject.SetActive(false);
                Destroy(o.gameObject);
                mini = null;
                ekran.Temizle();
                ekran.PerdeHemen(true);
                EmzikOduluUygula();
                leylek.Yerlestir(Zemin(donus), miniler[no].yon + 180f);
                kamera.SahnedenCik(true);
                kamera.IsinlanmayaUy(miniler[no].yon + 180f);
                stamina.Doldur();
            });
            OyunKaydi.RekorVer(no, puan);
            yield return kartlar.MiniSonuc(no, puan, Mathf.Max(puan, eski), puan > eski, Madalya(no, puan), v => oyna = v);
        }
    }
}
