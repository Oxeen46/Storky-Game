using System;
using UnityEngine;

// Oyundaki efektlerin adları. Yeni ses: buraya eklenir, Editor/SesTarifleri.cs'ye tarifi yazılır, "Storky/Sesler" penceresinden üretilir.
// Kayıtlı varlıkta sıra numarası tutulur: araya değil, sona ekle. Caydanlik ve KayitYapildi'nin sesi kaldırıldı, adları yalnızca sırayı korumak için duruyor.
public enum SesAdi
{
    MenuGezin, MenuOnay, MenuGeri, Sayac, Bildirim, Topla, Parilti, IsaretOdul, IsaretTamam, Olmadi,
    AdimSert, AdimYumusak, KanatVurus, Konma, Carpma, Damga, Pat, Kagit, Belirme, KundakAl,
    UcusRuzgari, TermikRuzgar, SuyaDusme, SuSicrama, SuSiyirma,
    MenuYumusak, Kaydirma, Ileri, KapiAc, KapiKapan, FrenKanat,
    AdimAhsap, AdimKum, AdimSu, AgirKanat, ItmeKanat, KanatAcma, YatisKumas, Yigilma, Toparlanma, AgacHisirti, KarakterTemasi, Bosluk,      // Bosluk: kaldırılan ses; yeri durur ki kayıtlı numaralar kaymasın
    TuyDuzeltme, StaminaAz, StaminaDoldu, TermikGiris, KundakBirak, KundakRuzgar, SapkaTak, Batma, DalgaYaklasma, Kabarcik, SuFiskirma, MenuAcilis,
    SekmeDegis, AyarAcKapa, Yapilamaz, HaritaIsaret, PanoKagit, KayitYapildi, HedefYeni, HedefTamam, SayimBasla, SureBitti, PuanSayimi, Madalya,
    Konfeti, IsaretKayip, Gosterge, Yakalandin, DersDur, HalkaBelirme, Isabet, MektupKay, IsikAc, HamakGicirti, FenerTitreme, FenerTarama, DepoKoli,
    FirtinaRuzgari, FizzAc, Yutkunma, EnerjiBasla, EnerjiDongu, EnerjiBitti, SaatVurusu, BacaFirlat, ParasutAcil, IpCek, AgaDusus, MufettisKalem,
    SoruGeldi, ProjektorAc, AvciAtis, CamTitremesi, PerdeAc, GuvercinKacis, CerceveOtur, FircaDarbesi, Deklansor, SamandiraGec, DomatesAt,
    DomatesSavur, KemerAc, SiseMantar, SandikAc, KanatGecis, DartKonma, TahtaBelirme, EngelGecis, HizArtisi, IpUyari, ElmaIsirik, KurdeleDegme,
    TopVurus, TopSekme, DirekVurus, KaleAgi, MaketVurus, MaketTeker, Saskinlik, Sessizlik, BaretVurus, FabrikaDuduk, Telas, KapiTokmagi, ZarfYirtma,
    KoliKaydir, SilahKurma, OrtamEv, OrtamYuksek, Ates, BayrakDalga, TekneGicirti, BuharMotoru, BesikMakinesi, BacaBuhar, Caydanlik, KovanVizilti,
    CanKulesi, SalincakGicirti, Supurge, Capa, Baykus, KusSelam,
    // Hazır sesler (Sesler/Hazir): gerçek kayıt ya da yapay zekâ, kodla değil. Bosluk2: kaldırılan yorulma sesi (Safa, Oturum 54)
    Bosluk2, DalgaKirilma, Horlama, HorlamaKesildi, Yagmur, GokGurultusu, FabrikaBasinc, TekneMotoru, HorozFisilti, OrdekYavrusu, OrdekVak, GuvercinGu, DerinSes,
    DomatesIsabet, TubaNota, TubaInleme, SandikCikis, DegirmenFren, DegirmenDonus, SuruKalkis, SuruUcus, SeyirciAlkis, SeyirciOoo, GokYirtilma, KovaSu,
    OrtamDeniz, OrtamKiyi, OrtamLiman, OrtamKir, OrtamKusKasabasi, OrtamVillamar, OrtamGece, OrtamKanyon, OrtamKale, OrtamFabrika,
    Cesme, Nehir, CocukOyunu, MartiSesi, Horoz, BebekGulme, BebekSaskin, BebekAglama,
    HomurtuStorky, HomurtuOmar, HomurtuJanice, HomurtuSimone, HomurtuErkek, HomurtuKadin, HomurtuCocuk, Nida,
    HomurtuErkek2, HomurtuErkek3, HomurtuKadin2, HomurtuKadin3, HomurtuCocuk2
}

// Efektlerin klipleri ve çalma ayarları. Klipler kodla üretilir (Editor/SesUretici.cs); düzeyler burada elle değiştirilebilir.
public class SesKutuphanesi : ScriptableObject
{
    [Serializable]
    public class Kayit
    {
        public SesAdi ad;
        [Tooltip("Çeşitler: art arda aynısı çalınmaz.")] public AudioClip[] klipler;
        [Range(0f, 1f)] public float duzey = 0.6f;
        [Tooltip("Her çalışta perde bu oran kadar oynar (0,04 = ±%4).")] [Range(0f, 0.2f)] public float perdeOynamasi = 0.04f;
        [Tooltip("Aynı ses bu süreden sık çalınmaz (sn).")] public float enAzAra = 0.05f;
        [NonSerialized] public int sonKlip = -1;
        [NonSerialized] public float sonZaman = -10f;
    }

    public Kayit[] sesler = { };
    [Tooltip("MuzikCalar adıyla bulur (MuzikCalar.Parca).")] public AudioClip[] muzikler = { };

    public AudioClip Muzik(string ad) => Array.Find(muzikler, m => m != null && m.name == ad);

    [NonSerialized] Kayit[] sirali;

    public Kayit Bul(SesAdi ad)
    {
        if (sirali == null || sirali.Length == 0)
        {
            sirali = new Kayit[Enum.GetValues(typeof(SesAdi)).Length];
            foreach (Kayit k in sesler) if ((int)k.ad < sirali.Length) sirali[(int)k.ad] = k;
        }
        return sirali[(int)ad];
    }

    void OnValidate() => sirali = null;
}
