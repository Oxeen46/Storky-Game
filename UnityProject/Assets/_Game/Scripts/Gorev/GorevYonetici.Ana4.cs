using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Ana görev 10 "The Big Delivery" ve dört son (docs/HIKAYE.md). Hikâye bitince görev istenen zaman yeniden oynanır; son, o anki yan görev sayısına göre değişir.
public partial class GorevYonetici
{
    // Tekneler: x, kule ile başkanın evi arasındaki düz hattın yanına uzaklık, gidip geldiği yolun yarısı ve taramanın ortası. Doğuya doğru sıklaşır.
    // Hiçbir tekne adacıklara ve kıyıya girmez; bu dizilişte ışığa hiç girmeden geçilen bir yolun her an kaldığı hesapla denendi (Oturum 53)
    static readonly Vector4[] tekneYerleri =
    {
        new Vector4(-1560f, -70f, 170f, 235f), new Vector4(-1389f, 10f, 210f, 300f), new Vector4(-1217f, -200f, 190f, 270f), new Vector4(-1046f, 200f, 150f, 315f),
        new Vector4(-874f, -70f, 170f, 250f), new Vector4(-703f, 50f, 210f, 235f), new Vector4(-531f, -140f, 190f, 300f), new Vector4(-341f, 190f, 150f, 270f),
        new Vector4(-115f, -70f, 170f, 315f), new Vector4(110f, 130f, 210f, 250f), new Vector4(336f, -200f, 190f, 235f), new Vector4(561f, 200f, 150f, 300f),
        new Vector4(787f, -70f, 170f, 270f), new Vector4(1012f, 70f, 210f, 315f), new Vector4(1178f, -200f, 190f, 250f), new Vector4(1319f, 200f, 150f, 235f),
        new Vector4(1459f, -110f, 170f, 300f), new Vector4(1599f, 70f, 210f, 270f), new Vector4(1740f, -200f, 190f, 315f), new Vector4(1880f, 260f, 150f, 250f),
    };
    const float safakSuresi = 540f;

    IEnumerator Gorev10()
    {
        do
        {
            yield return FabrikayaGir();
            yield return KonusmayaGit(icSimone, "gorev.10.patron", () => IcMekanGecisi.Iceride);
        }
        while (icSimone == null || !IcMekanGecisi.Iceride);     // konuşmadan çıktıysa yeniden kapıya yönlendirilir
        yield return Konus(true, new[]
        {
            new Diyalog.Satir(icSimone, null, "kisi.simone", "m9.simone.1", IcCekim(new Vector3(19.0f, 4.5f, -11.2f), new Vector3(20.75f, 3.75f, -10.4f), 34f)),
        });

        Kundak kundak = null;
        AvciHatti avcilar = null;
        LeylekNpc omar = null;
        void GeceKur()
        {
            if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
            GeciciSil();
            GunSaati.Gec(GunSaati.Vakit.Gece);
            model.kundak = false;
            StorkyKoy("KuleStorky");
            omar = Koy("Omar01", Yer("KuleKundak1").position, 200f).GetComponent<LeylekNpc>();
            kundak = KundakKoy("KuleKundak2");
            avcilar = new GameObject("Avcilar").AddComponent<AvciHatti>();
            avcilar.transform.SetParent(gecici, false);
            avcilar.Kur(System.Array.Find(kaliplar, k => k != null && k.name == "AvciTekne01"), huzmeMalzemesi, Yer("KuleStorky").position, Yer("Kapi9").position, tekneYerleri);
            avcilar.vuruldu = () => ekran.Damgala("gorev.10.bang");
        }
        yield return Sayfalar("M9_Ofis", GeceKur);
        Basladi(10);
        kundak.enabled = false;
        yield return KonusmayaGit(omar, "gorev.10.omar");
        yield return Konus(false, (omar, "m10.omar.1"), (null, "m10.s.1"), (omar, "m10.omar.2"));

        while (true)
        {
            kundak.enabled = true;
            yield return KundakAl(kundak, "gorev.kundakAl");
            float kalan = safakSuresi;
            sureDurur = false;
            dalga.etkin = true;
            gorevYazisi = "ipucu.avci";
            yaziBitis = Time.time + 14f;
            Coroutine sayac = StartCoroutine(GeriSay(() => kalan, v => kalan = v, 60f)), kenar = StartCoroutine(AvciKenari(avcilar));
            void Dur()
            {
                StopCoroutine(sayac);
                StopCoroutine(kenar);
                ekran.SureVer(null);
                ekran.KenarVer(0f);
                ekran.GostergeVer(null);
            }
            yield return Teslim("Kapi9", "gorev.10.teslim", "adres.9", () => { Dur(); Destroy(avcilar.gameObject); }, "gorev.teslim", () => kalan <= 0f);
            if (kalan > 0f) break;
            Dur();
            yield return Basarisiz("gorev.10.safak", GeceKur);
        }

        int sayi = OyunKaydi.YanSayisi;
        yield return SonaGec(sayi >= 16 ? 4 : sayi >= 11 ? 3 : sayi >= 5 ? 2 : 1, sayi);
    }

    // Teslimattan sonrası; test paneli de çağırır
    IEnumerator SonaGec(int son, int sayi)
    {
        // Başkan kapıyı açar; şafak söker. Avcı yok, süre yok: eve uçuş
        yield return Sayfalar("M9_Rosa", () =>
        {
            GeciciSil();
            dalga.Sifirla();
            GunSaati.Gec(GunSaati.Vakit.Safak);
            StorkyKoy("Cati9");
        });
        SahneyiBirak();
        ekran.Bildir("gorev.10.donusUst", "gorev.10.donusAd");

        string inis = son >= 3 ? "AvluKonma" : "FabrikaOnu";
        LeylekNpc bekleyen = null;
        var kalabalik = new List<LeylekNpc>();
        if (son == 1) bekleyen = Kisi("Omar01", "FabrikaSimone");
        else if (son >= 3) KalabalikKur(kalabalik);
        yield return Donus("gorev.10.donus", false, inis);

        yield return son switch { 1 => Son1(bekleyen), 2 => Son2(), 3 => Son3(kalabalik), _ => Son4(kalabalik) };

        // Şapka, sonuç kartı ve serbest dünya
        gorevde = false;
        OyunKaydi.SonVer(son);
        SapkaUygula();
        model.altinTuy = false;
        if (Simdi < hikayeBitti) AdimaGec(hikayeBitti);
        yield return kartlar.SonKarti(son, sayi);
        if (OyunKaydi.EmzikSayisi >= emzikToplam) yield return Sayfalar("Emzik_Son");
        yield return Sabah();
    }

    IEnumerator AvciKenari(AvciHatti a)
    {
        while (a != null)
        {
            bool tehlike = Serbest && a.Tehlike > 0f;
            if (tehlike) MuzikCalar.Iste(MuzikCalar.Parca.Sinsi, 9f);
            ekran.KenarVer(tehlike ? 0.25f + 0.5f * a.Tehlike : 0f);
            ekran.GostergeVer(tehlike ? a.Tehlike : (float?)null, "gorev.10.isik", a.Tehlike > 0.6f);
            yield return null;
        }
    }

    // Sahneyi siyah ekranın arkasında ofise taşır
    IEnumerator OfiseGec(System.Action iceride)
    {
        HedefKapat();
        giris.etkin = false;
        yield return ekran.PerdeKay(true, 0.5f);
        if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
        StorkyKoy("FabrikaOnu");
        while (!IcMekanGecisi.GecisHazir) yield return null;
        IcMekanGecisi.Aktif.KapidanGec(Kapi(fabrikaSahnesi));
        while (IcMekanGecisi.Mesgul) yield return null;
        IceKoy(storkyOfiste);
        iceride?.Invoke();
        yield return null;
        yield return ekran.PerdeKay(false, 0.5f);
        ekran.PerdeYazisi(null, null);
    }

    void JaniceOfise()
    {
        icJanice.gameObject.SetActive(true);
        icJanice.transform.SetPositionAndRotation(IcMekanGecisi.IcNokta(janiceOfiste), Quaternion.Euler(0f, janiceOfiste.w, 0f));
        icJanice.TavirDegistir(LeylekNpc.Tavir.Bekleme);
    }

    // Son 1 · The New Boss (0-4 yan görev): kimseyi tanımayan Storky, Simoné'a dönüşür
    IEnumerator Son1(LeylekNpc omar)
    {
        yield return KonusmayaGit(omar, "gorev.omarKonus");
        yield return Konus(true, (omar, "son1.omar"));
        yield return OfiseGec(null);
        yield return Konus(true, (icSimone, "son1.simone.1"), (null, "son1.s.1"), (icSimone, "son1.simone.2"), (icSimone, "son1.simone.3"));
        ekran.PerdeYazisi("son1.biray", null);
        Canli kurye = null;
        yield return OfiseGec(() =>
        {
            Transform m = icSimone.transform;
            Vector3 yer = m.position;
            float yon = m.eulerAngles.y;
            Vector3 onu = leylek.transform.position;
            float onuYon = leylek.Yaw;
            icSimone.gameObject.SetActive(false);
            leylek.Yerlestir(yer, yon);
            kamera.IsinlanmayaUy(yon);
            model.patronSapkasi = 1;
            kurye = Koy("Kurye01", onu, onuYon).GetComponent<Canli>();
            AdVer(kurye, "kisi.yeniKurye");
        });
        yield return Konus(true, (kurye, "son1.kurye"), (null, "son1.s.2"));
        kurye.gameObject.SetActive(false);
        yield return Cekim(leylek.transform.position + leylek.transform.forward * 1.5f + Vector3.up * 1.05f, leylek.transform.position + Vector3.up * 0.95f, 34f, 2.2f, false);
        ekran.Altyazi("kisi.storky", "son1.s.3", 3f);
        yield return new WaitForSeconds(3.4f);
    }

    // Son 2 · The Promotion (5-10)
    IEnumerator Son2()
    {
        yield return Sayfalar("Final", () => { GeciciSil(); model.patronSapkasi = 2; });
        yield return OfiseGec(() => { JaniceOfise(); });
        yield return Konus(true, (icJanice, "son2.janice"), (null, "son2.s.1"), (icSimone, "son2.simone"), (null, "son2.s.2"), (icJanice, "son2.janice2"));
    }

    // Son 3 · One of Us (11-15): avlu, yardım edilenlerle doludur
    static readonly (int yan, string kalip)[] yardimEdilenler =
    {
        (1, "Percy01"), (2, "Horoz01"), (3, "Alder01"), (4, "Ordek01"), (5, "Guvercin01"), (7, "Marti01"), (13, "PipKuzen01"), (14, "Ibibik01"), (15, "Marti02"), (16, "Baykus01"), (6, "LeylekIsci01"),
    };

    void KalabalikKur(List<LeylekNpc> l)
    {
        Transform t = Yer("AvluOmar");
        l.Add(Yanina("Janice01", "AvluOmar", 0f));
        l.Add(Yanina("Simone01", "AvluOmar", -1.5f));
        l.Add(Yanina("Omar01", "AvluOmar", 1.5f));
        int i = 0;
        foreach (var (yan, kalip) in yardimEdilenler)
        {
            if (!OyunKaydi.YanBitti(yan)) continue;
            float aci = -70f + 140f * (i % 6) / 5f, uzak = 4.2f + i / 6 * 1.8f;
            Vector3 p = Zemin(t.position + Quaternion.Euler(0f, aci + 180f, 0f) * t.forward * -uzak + Vector3.up);
            var kus = Koy(kalip, p, t.eulerAngles.y).GetComponent<LeylekNpc>();
            if (kus != null) { kus.TavirDegistir(LeylekNpc.Tavir.Sevinc); l.Add(kus); }
            i++;
        }
    }

    IEnumerator Son3(List<LeylekNpc> k)
    {
        LeylekNpc janice = k[0], patron = k[1], omar = k[2];
        yield return KonusmayaGit(janice, "gorev.janiceKonus");
        var s = new List<(Canli, string)> { (patron, "son3.simone.1"), (janice, "son3.janice") };
        LeylekNpc percy = k.Find(x => x.name.StartsWith("Percy")), horoz = k.Find(x => x.name.StartsWith("Horoz")), ordek = k.Find(x => x.name.StartsWith("Ordek")), marti = k.Find(x => x.name.StartsWith("Marti"));
        if (horoz != null) AdVer(horoz, "kisi.horoz");
        if (ordek != null) AdVer(ordek, "kisi.ordek");
        if (marti != null) AdVer(marti, "kisi.marti");
        if (percy != null) s.Add((percy, "son3.percy"));
        if (horoz != null) s.Add((horoz, "son3.horoz"));
        if (s.Count < 4 && ordek != null) s.Add((ordek, "son3.ordek"));
        if (s.Count < 4 && marti != null) s.Add((marti, "son3.marti"));
        yield return Konus(true, s.ToArray());
        model.patronSapkasi = 3;
        yield return Cekim(leylek.transform.position + leylek.transform.forward * 1.9f + leylek.transform.right * 0.7f + Vector3.up * 1.1f, leylek.transform.position + Vector3.up * 0.9f, 36f, 2.4f, false);
        yield return Konus(false, (patron, "son3.simone.2"), (null, "son3.s.1"), (patron, "son3.simone.3"), (null, "son3.s.2"), (omar, "son3.omar"));
    }

    // Son 4 · The Storks Brought You (16'sı da): Son 3'ün ardından açılıştaki kızın evi
    IEnumerator Son4(List<LeylekNpc> k)
    {
        yield return Son3(k);
        Koylu kiz = null;
        Transform kapi = Yer("Pano06");
        yield return Kararma(() =>
        {
            GeciciSil();
            GunSaati.Gec(GunSaati.Vakit.Gece);
            Vector3 storky = Zemin(kapi.position + kapi.forward * 2.4f + kapi.right * 0.4f);
            Koy("BantKundagi01", kapi.position + kapi.right * 0.9f, kapi.eulerAngles.y);
            GeceLambasi(kapi.position + kapi.forward * 1.6f + Vector3.up * 2.4f, 2.4f);
            StorkyKoy(storky, kapi.eulerAngles.y + 180f);
            kiz = Koy("KizCocuk01", Zemin(kapi.position + kapi.forward * 0.4f - kapi.right * 0.4f), kapi.eulerAngles.y).GetComponent<Koylu>();
            AdVer(kiz, "kisi.kiz");
        }, "son4.gece", "son4.yer", 3f);
        yield return Konus(true, (kiz, "son4.kiz.1"), (null, "son4.s.1"), (kiz, "son4.kiz.2"), (null, "son4.s.2"));
        kiz.Oynat("Selam");
        yield return new WaitForSeconds(1f);
        model.patronSapkasi = 4;
        yield return Cekim(leylek.transform.position + leylek.transform.forward * 1.8f + leylek.transform.right * 0.8f + Vector3.up * 1.1f, leylek.transform.position + Vector3.up * 0.95f, 36f, 2.6f, false);
        yield return Sayfalar("Son4_Sabah");
    }
}
