using System.Collections.Generic;
using UnityEngine;

// 40 kayıp emzik (docs/HIKAYE.md): içinden geçince toplanır, ötmez, haritada görünmez. Edna sayar; her onda bir kanat gücü artar.
// 30'dan sonra Edna her konuşmada bir emziğin yerini haritaya işaretler; 40'ta altın iğne verir, sonda ek bir sayfa açılır.
public partial class GorevYonetici
{
    // Ayarlar
    const int emzikToplam = 40;
    const float emzikYaricapi = 2.6f, emzikGorunme = 700f, emzikGucu = 0.05f;

    // Yerler: x, yerden yükseklik, z. Çatı ya da ağaç varsa onun üstünden ölçülür. İlki kulenin kalkış rampasının üstündedir (kesin konum)
    static readonly Vector3[] emzikYerleri =
    {
        // Featherby Isle
        new Vector3(-2525f, 49.4f, 38f), new Vector3(-3060f, 3f, 400f), new Vector3(-3080f, 6f, -120f), new Vector3(-2830f, 4f, 120f), new Vector3(-2740f, 3f, -430f),
        new Vector3(-2560f, 5f, 430f), new Vector3(-2420f, 12f, -60f), new Vector3(-2260f, 3f, 300f), new Vector3(-2290f, 9f, -330f), new Vector3(-1990f, 7f, 20f),
        // Villamar
        new Vector3(2150f, 4f, 330f), new Vector3(2480f, 3f, 480f), new Vector3(2850f, 5f, 470f), new Vector3(3200f, 3f, 300f), new Vector3(2480f, 6f, 60f),
        new Vector3(2830f, 3f, 80f), new Vector3(3270f, 8f, -80f), new Vector3(2560f, 3f, -330f), new Vector3(2920f, 5f, -330f), new Vector3(2280f, 7f, -130f),
        // Rookstone, Twisty Canyon, Sunny Lagoon, Windmill Knoll
        new Vector3(-1880f, 4f, 1080f), new Vector3(-1700f, 7f, 900f), new Vector3(-1600f, 3f, 1080f),
        new Vector3(-3330f, 4f, -1080f), new Vector3(-3080f, 6f, -1220f), new Vector3(-2900f, 8f, -1040f),
        new Vector3(430f, 4f, -730f), new Vector3(640f, 8f, -930f), new Vector3(800f, 3f, -720f),
        new Vector3(2180f, 4f, 1230f), new Vector3(2370f, 9f, 1050f), new Vector3(2530f, 3f, 1240f),
        // Adacıklar ve açık deniz
        new Vector3(-1300f, 5f, 150f), new Vector3(-650f, 4f, -110f), new Vector3(0f, 6f, 180f), new Vector3(650f, 4f, -140f), new Vector3(1340f, 5f, 120f),
        new Vector3(-700f, 18f, 950f), new Vector3(900f, 32f, 850f), new Vector3(-1300f, 11f, -900f),
    };

    // Durum
    GameObject[] emzikler;
    Vector3[] emzikKonumlari;
    bool ilkEmzikAcik;                  // Görev 1'de kuleye üçüncü kundak bırakılınca görünür
    LeylekNpc edna;
    KonusmaNoktasi ednaNoktasi;

    void IlkEmzigiAc() => ilkEmzikAcik = true;
    Vector3 EmzikYeri(int no) { EmzikleriKur(); return emzikKonumlari[no]; }

    // Zemin ışınla bulunur; bölgeler yüklendikten sonra bir kez kurulur
    void EmzikleriKur()
    {
        if (emzikler != null) return;
        Physics.SyncTransforms();
        var kok = new GameObject("Emzikler").transform;
        kok.SetParent(transform, false);
        emzikler = new GameObject[emzikYerleri.Length];
        emzikKonumlari = new Vector3[emzikYerleri.Length];
        for (int i = 0; i < emzikler.Length; i++)
        {
            Vector3 y = emzikYerleri[i];
            emzikKonumlari[i] = i == 0 ? y : new Vector3(y.x, Mathf.Max(0f, Ust(y.x, y.z).y) + y.y, y.z);
            emzikler[i] = Koy("Emzik0" + (i % 3 + 1), emzikKonumlari[i], i * 47f);
            emzikler[i].transform.SetParent(kok, true);
            foreach (Collider c in emzikler[i].GetComponentsInChildren<Collider>()) c.enabled = false;
            emzikler[i].SetActive(false);
        }
    }

    void EmzikGuncelle()
    {
        EmzikleriKur();
        EdnaGuncelle();
        Vector3 p = leylek.transform.position + Vector3.up * 0.7f;
        bool toplanir = Serbest && !IcMekanGecisi.Iceride && !(suren != null && suren.tur == IsTuru.Mini);
        for (int i = 0; i < emzikler.Length; i++)
        {
            float uzak = Vector3.Distance(p, emzikKonumlari[i]);
            bool var_ = uzak < emzikGorunme && !OyunKaydi.EmzikAlindi(i) && (Simdi >= 20 || i == 0 && ilkEmzikAcik);
            if (emzikler[i].activeSelf != var_) emzikler[i].SetActive(var_);
            if (!var_) continue;
            // Yavaş döner ve hafifçe salınır
            emzikler[i].transform.SetPositionAndRotation(emzikKonumlari[i] + Vector3.up * (0.25f * Mathf.Sin(Time.time * 1.3f + i)), Quaternion.Euler(0f, Time.time * 35f + i * 47f, 0f));
            if (!toplanir || uzak > emzikYaricapi) continue;
            OyunKaydi.EmzikVer(i);
            emzikler[i].SetActive(false);
            ekran.EmzikVer(OyunKaydi.EmzikSayisi, emzikToplam);
        }
    }

    // Edna gündüzleri Storky'nin evinin yanındaki bankta oturur (Safa, Oturum 50)
    static readonly Vector3 ednaYeri = new Vector3(-2927.52f, 5.60f, 476.43f);
    const float ednaYonu = 20f;
    void EdnaGuncelle()
    {
        bool burada = Simdi >= 20 && OyunKaydi.EmzikSayisi > 0 && GunSaati.Simdi == GunSaati.Vakit.Gunduz;
        if (edna == null)
        {
            if (!burada) return;
            edna = Koy("Edna01", ednaYeri, ednaYonu).GetComponent<LeylekNpc>();
            edna.oturur = true;
            edna.TavirDegistir(LeylekNpc.Tavir.Oturma);
            edna.transform.SetParent(transform, true);
            ednaNoktasi = edna.gameObject.AddComponent<KonusmaNoktasi>();
        }
        if (edna.gameObject.activeSelf != burada) edna.gameObject.SetActive(burada);
        bool konusur = serbestGun && suren == null && Serbest;
        ednaNoktasi.isaret = konusur && (OyunKaydi.EmzikOdul == 0 || OyunKaydi.EmzikSayisi / 10 > Mathf.Max(0, OyunKaydi.EmzikOdul - 1)) ? GorevSimgesi.Tur.Emzik : (GorevSimgesi.Tur?)null;
        if (konusur != (ednaNoktasi.konus != null)) ednaNoktasi.konus = konusur ? EdnaKonus : (System.Action)null;
    }

    void EdnaKonus()
    {
        int odul = OyunKaydi.EmzikOdul, verilen = Mathf.Max(0, odul - 1), hak = OyunKaydi.EmzikSayisi / 10;
        if (odul == 0)
        {
            EdnaSoyle(() => OyunKaydi.EmzikOdulVer(1), "edna.ilk.1", "*edna.ilk.2", "edna.ilk.3", "*edna.ilk.4", "edna.ilk.5", "edna.ilk.6");
            return;
        }
        if (hak > verilen)
        {
            int yeni = verilen + 1;
            System.Action ver = () =>
            {
                OyunKaydi.EmzikOdulVer(yeni + 1);
                EmzikOduluUygula();
                ekran.Bildir(yeni == 4 ? "edna.igneUst" : "edna.odulUst", yeni == 4 ? "edna.igne" : "edna.odul");
            };
            if (yeni == 4) EdnaSoyle(ver, "edna.40.1", "*edna.40.2", "edna.40.3", "edna.40.4", "*edna.40.5");
            else EdnaSoyle(ver, "edna." + yeni * 10);
            return;
        }
        if (verilen >= 4) { EdnaSoyle(null, "edna.son"); return; }
        if (verilen < 3) { EdnaSoyle(null, OyunKaydi.EmzikSayisi % 10 > 4 ? "edna.cok" : "edna.az"); return; }
        // 30'dan sonra: en yakın işaretsiz emzik haritaya işlenir
        int secilen = -1;
        float en = float.MaxValue;
        for (int i = 0; i < emzikToplam; i++)
        {
            if (OyunKaydi.EmzikAlindi(i) || OyunKaydi.EmzikIpucuVar(i)) continue;
            float u = Yatay(emzikKonumlari[i] - edna.transform.position);
            if (u < en) { en = u; secilen = i; }
        }
        if (secilen < 0) { EdnaSoyle(null, "edna.ipucuYok"); return; }
        EdnaSoyle(() => OyunKaydi.EmzikIpucuVer(secilen), "edna.ipucu");
    }

    // Satırlar; yıldızlı olanı Storky söyler
    void EdnaSoyle(System.Action bitince, params string[] sozler)
    {
        HedefKapat();
        diyalog.Baslat(System.Array.ConvertAll(sozler, s => s[0] == '*' ? new Diyalog.Satir(null, edna, "kisi.storky", s.Substring(1)) : new Diyalog.Satir(edna, null, "kisi.edna", s)), bitince);
    }

    void EmzikIsaretleri(List<HaritaIsareti> l)
    {
        if (emzikler == null) return;
        for (int i = 0; i < emzikToplam; i++)
            if (OyunKaydi.EmzikIpucuVar(i) && !OyunKaydi.EmzikAlindi(i)) l.Add(new HaritaIsareti { yer = emzikKonumlari[i], tur = IsTuru.Acik, ad = Metinler.Al("emzik.harita"), emzik = true });
    }

    // Kanat gücü: her ödül harcamayı azaltır. Mini oyunda sayılmaz
    void EmzikOduluUygula()
    {
        StaminaAyarla(1f / (1f + emzikGucu * Mathf.Clamp(OyunKaydi.EmzikOdul - 1, 0, 4)));
        model.igneAcik = OyunKaydi.EmzikOdul >= 5;
        if (model.igneAcik && !model.IgneVar) model.IgneTak(Koy("Emzik01", leylek.transform.position, 0f));
    }
    void EmzikOduluKapat() => StaminaAyarla(1f);

    void StaminaAyarla(float carpan)
    {
        stamina.cirpmaMaliyeti = staminaAyari.y * carpan;
        stamina.itmeMaliyeti = staminaAyari.z * carpan;
        stamina.yuksekHizItmeMaliyeti = staminaAyari.w * carpan;
    }
}
