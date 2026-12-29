using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Dört mini oyun: keşif adalarındaki Pip bayraklarından başlar; Görev 1'den sonra açıktır, sona etkisi yoktur, istenildiği kadar oynanır.
// Pip evin önünde oyunları tanıtır, bayraklarda ilk oyundan önce kuralı kendisi anlatır (Safa, Oturum 50: bilgi kartı yok).
// Kabuk burada, oyunlar MiniOyun'dan türeyen ayrı sınıflardadır.
public partial class GorevYonetici
{
    // Sıra kayıttaki rekor sırasıdır. Madalya puanları: bronz, gümüş, altın
    static readonly (Vector3 bayrak, float yon, Type oyun, int[] madalya)[] miniler =
    {
        (new Vector3(-1752f, 0f, 962f), 330f, typeof(MiniDart), new[] { 120, 200, 280 }),
        (new Vector3(-3228f, 0f, -1178f), 30f, typeof(MiniKoridor), new[] { 800, 1800, 3200 }),
        (new Vector3(632f, 0f, -668f), 205f, typeof(MiniKurdele), new[] { 8, 16, 25 }),
        (new Vector3(2338f, 0f, 1160f), 180f, typeof(MiniTop), new[] { 12, 24, 40 }),
    };
    static readonly string[] madalyaKisileri = { null, "kisi.janice", "kisi.omar", "kisi.pip" };

    MiniOyun mini;
    public bool MiniOynaniyor => mini != null;

    void MinileriEkle(List<Is> l)
    {
        for (int i = 0; i < miniler.Length; i++)
        {
            int no = i;
            l.Add(new Is { no = no, tur = IsTuru.Mini, kisi = "PipBayragi01", yer = miniler[no].bayrak, yon = miniler[no].yon, acilis = 1, oyun = v => MiniOyna(no, v) });
        }
    }

    static int Madalya(int no, int puan)
    {
        int m = 0;
        foreach (int s in miniler[no].madalya) if (puan >= s) m++;
        return m;
    }

    // Pip evin önünde: ilk serbest günde el sallar, oyunları anlatır
    Koylu pip;
    KonusmaNoktasi pipNoktasi;
    bool pipSeslendi;

    void PipGuncelle()
    {
        if (pip == null)
        {
            GameObject g = SahnedeBul("Pip01");
            if (g == null) return;
            pip = g.GetComponent<Koylu>();
            AdVer(pip, "kisi.pip");
            pipNoktasi = g.AddComponent<KonusmaNoktasi>();
            pipNoktasi.simgeYeri = new Vector2(0f, 0.95f);
        }
        bool konusur = Simdi >= 20 && serbestGun && suren == null && Serbest && !IcMekanGecisi.Iceride && GunSaati.Simdi == GunSaati.Vakit.Gunduz, tanismadi = Goster(Ipucu.PipTanisma);
        pipNoktasi.isaret = konusur && tanismadi ? GorevSimgesi.Tur.Mini : (GorevSimgesi.Tur?)null;
        if (konusur != (pipNoktasi.konus != null)) pipNoktasi.konus = konusur ? PipKonus : (Action)null;
        if (!konusur || !tanismadi || pipSeslendi || Vector3.Distance(leylek.transform.position, pip.transform.position) > 24f) return;
        pipSeslendi = true;
        pip.Oynat("Selam");
        ekran.Altyazi("kisi.pip", "pip.seslen", 3f);
    }

    void PipKonus()
    {
        if (!Goster(Ipucu.PipTanisma)) { diyalog.Baslat(new[] { new Diyalog.Satir(pip, null, "kisi.pip", "pip.sonra") }, null); return; }
        diyalog.Baslat(new[]
        {
            new Diyalog.Satir(pip, null, "kisi.pip", "pip.1"), new Diyalog.Satir(null, pip, "kisi.storky", "pip.2"), new Diyalog.Satir(pip, null, "kisi.pip", "pip.3"),
            new Diyalog.Satir(null, pip, "kisi.storky", "pip.4"), new Diyalog.Satir(pip, null, "kisi.pip", "pip.5"),
        }, () => IpucuBitti(Ipucu.PipTanisma));
    }

    // Her bayrağın yanında Pip durur
    void BayragaPipKoy(Is i)
    {
        Transform t = i.nesne.transform;
        GameObject g = Koy("Pip01", Zemin(t.position + t.right * 1.5f + Vector3.up), t.eulerAngles.y);
        g.transform.SetParent(t, true);
        AdVer(g.GetComponent<Koylu>(), "kisi.pip");
    }

    // Zaman durur, 3-2-1 sayılır. Sayarken menü yeniden açılırsa bırakılır; kapanınca baştan sayılır
    IEnumerator DevamSay(Action<bool> kesildi)
    {
        Time.timeScale = 0f;
        for (int s = 3; s > 0; s--)
        {
            ekran.Buyuk(s.ToString());
            for (float t = 0f; t < 1f; t += Mathf.Min(Time.unscaledDeltaTime, 0.05f))
            {
                yield return null;
                if (!AyarlarMenusu.Acik && !HaritaEkrani.Acik && !AnaMenu.Acik) continue;
                kesildi(true);
                yield break;
            }
        }
        kesildi(false);
        Time.timeScale = 1f;
    }

    bool miniIptal;

    IEnumerator MiniOyna(int no, Canli anlatan)
    {
        bool oyna = true;
        if (Goster(Ipucu.Mini0 + no) && anlatan != null)
        {
            string s = "mini." + no + ".p";
            yield return Konus(false, (anlatan, s + 1), (anlatan, s + 2), (null, s + 3), (anlatan, s + 4));
            IpucuBitti(Ipucu.Mini0 + no);
        }
        Vector3 donus = leylek.transform.position;
        while (oyna)
        {
            MiniOyun o = null;
            // Oyun sırasında kayıt bayrağın yanında durur: geçici sahalar denizin üstündedir
            leylek.CheckpointVer(Zemin(donus));
            leylek.kayitKapali = true;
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
            yield return new WaitForSeconds(1f);
            for (int s = 3; s > 0; s--)
            {
                ekran.Buyuk(s.ToString());
                yield return new WaitForSeconds(1f);
            }
            ekran.Buyuk(Metinler.Al("mini.basla"));
            o.Basla();
            bool durdu = false;
            while (!o.Bitti && !o.Uzakta)
            {
                MuzikCalar.Iste(MuzikCalar.Parca.Oyun, 1.5f);
                if (Gec()) o.TestBitir();
                // Menüden ya da haritadan dönünce oyun hemen sürmez: önce 3 saniye sayılır (Safa, Oturum 52)
                if (AyarlarMenusu.Acik || HaritaEkrani.Acik) durdu = true;
                else if (durdu && Time.timeScale > 0f) { yield return DevamSay(v => durdu = v); continue; }
                yield return null;
            }
            // Çok uzaklaştı: oyun iptal olur, Storky olduğu yerde kalır
            if (!o.Bitti)
            {
                o.Topla();
                Destroy(o.gameObject);
                mini = null;
                EmzikOduluUygula();
                leylek.kayitKapali = false;
                leylek.CheckpointVer(Zemin(donus));
                miniIptal = true;
                yield break;
            }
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
                leylek.kayitKapali = false;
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
