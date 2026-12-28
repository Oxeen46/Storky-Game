using System.Collections.Generic;
using UnityEngine;

// Ucuz kuş sürüsü (animasyonsuz ortak örgüler, kanat kare kare): tarlada Storky'nin önünde kaçar ve yola varınca kalır,
// değirmen kanadına biner, iner, seyirci olup tüner ya da daire çizer.
public class AdaSuru : MonoBehaviour
{
    public enum Hal { Tarla, Yol, Gidiyor, Tunemis, Biniyor, Kanatta, Donuyor }

    class Kus
    {
        public Transform t;
        public MeshFilter orgu;
        public Hal hal;
        public Vector3 yer, hiz, hedef, yerel;
        public float faz, zemin, zeminZamani, yaricap;
        public int kare = -1;
    }

    // Ayarlar (görev verir)
    public Material malzeme;
    public LeylekHareket leylek;
    public Vector3[] yol;                   // yol çizgisi (tarla sürüsü)
    public Vector3 merkez;                  // tarlanın ortası; y zemin aramasının tabanı
    public float yolYariGenisligi = 7f, sinir = 75f, kacisMesafesi = 22f, kacisHizi = 9f, olcu = 1.4f;

    // Sabitler
    const float oturmaYuksekligi = 1.05f, kacisYuksekligi = 2.1f, yoldaYukseklik = 0.25f;
    static readonly int[] kanatSirasi = { 0, 1, 2, 1 };
    static readonly Color[] renkler = { new Color(0.42f, 0.27f, 0.18f), new Color(0.62f, 0.42f, 0.22f), new Color(0.33f, 0.30f, 0.34f) };

    // Durum
    readonly List<Kus> kuslar = new List<Kus>();
    AdaDon kanat;
    int inen;
    public int Yolda { get; private set; }
    public int Binen { get; private set; }
    public Vector3 TarlaMerkezi { get; private set; }

    // Kuş ekleme
    Kus Yeni(Vector3 yer, Hal hal)
    {
        MeshRenderer r = AdaSekil.Ciz(transform, "Kus", AdaSekil.Kus(3), malzeme, renkler[kuslar.Count % renkler.Length]);
        var k = new Kus { t = r.transform, orgu = r.GetComponent<MeshFilter>(), hal = hal, yer = yer, hedef = yer, zemin = yer.y, faz = Random.Range(0f, 6.28f) };
        k.t.position = yer;
        k.t.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        k.t.localScale = Vector3.one * olcu;
        kuslar.Add(k);
        return k;
    }

    public void TarlayaKoy(Vector3 zemin)
    {
        Kus k = Yeni(zemin + Vector3.up * oturmaYuksekligi, Hal.Tarla);
        k.zemin = zemin.y;
        TarlaMerkezi = merkez;
    }

    // Uzaktan uçup verilen yere tüner
    public void Gonder(Vector3 baslangic, Vector3 hedef)
    {
        Kus k = Yeni(baslangic, Hal.Gidiyor);
        k.hedef = hedef;
    }

    public void Tunet(Vector3 yer, float yaw) => Yeni(yer, Hal.Tunemis).t.rotation = Quaternion.Euler(0f, yaw, 0f);

    public void Dondur(Vector3 orta, float yaricap, int sayi)
    {
        for (int i = 0; i < sayi; i++)
        {
            Kus k = Yeni(orta, Hal.Donuyor);
            k.hedef = orta;
            k.yaricap = yaricap * Random.Range(0.8f, 1.2f);
            k.faz = i * 6.28f / sayi;
        }
    }

    // Kanatlar: dört çapraz kola eşit dağılır (durağan kanadın dünya XY düzlemi, göbeğin güney yüzü)
    public void Bindir(AdaDon kanatlar)
    {
        kanat = kanatlar;
        for (int i = 0; i < kuslar.Count; i++)
        {
            float a = (45f + i % 4 * 90f) * Mathf.Deg2Rad, r = 2.8f + i / 4 * 0.65f;
            var d = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
            kuslar[i].yerel = d * r + new Vector3(-d.y, d.x, 0f) * (i / 4 % 2 == 0 ? 0.55f : -0.55f) + Vector3.back * 0.6f;
            kuslar[i].hal = Hal.Biniyor;
        }
        Binen = kuslar.Count;
    }

    // Geçilen yerin çevresindeki kuşlar iner; en az enAz kuş. Kuyruktaki sıradaki yerlere giderler
    public int Dusur(Vector3 nokta, float yaricap, int enAz, Vector3[] kuyruk)
    {
        int sayi = 0;
        while (Binen > 0)
        {
            Kus en = null;
            float uzak = float.MaxValue;
            foreach (Kus k in kuslar)
            {
                if (k.hal != Hal.Biniyor && k.hal != Hal.Kanatta) continue;
                float d = (k.yer - nokta).sqrMagnitude;
                if (d < uzak) { uzak = d; en = k; }
            }
            if (en == null || sayi >= enAz && uzak > yaricap * yaricap) break;
            en.hal = Hal.Gidiyor;
            en.hedef = kuyruk[Mathf.Min(inen++, kuyruk.Length - 1)];
            Binen--;
            sayi++;
        }
        return sayi;
    }

    // Akış
    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;
        Vector3 toplam = Vector3.zero;
        int tarlada = 0;
        for (int i = 0; i < kuslar.Count; i++)
        {
            Kus k = kuslar[i];
            Vector3 once = k.yer;
            switch (k.hal)
            {
                case Hal.Tarla:
                    TarlaHareketi(k, dt);
                    toplam += k.yer;
                    tarlada++;
                    break;
                case Hal.Yol:
                    ZeminOlc(k);
                    Vector3 h = new Vector3(k.hedef.x, k.zemin + yoldaYukseklik + Mathf.Abs(Mathf.Sin(Time.time * 3f + k.faz)) * 0.12f, k.hedef.z);
                    k.yer = Vector3.MoveTowards(k.yer, h, 4f * dt);
                    break;
                case Hal.Gidiyor:
                    k.yer = Vector3.MoveTowards(k.yer, k.hedef, 14f * dt);
                    if ((k.yer - k.hedef).sqrMagnitude < 0.01f) k.hal = Hal.Tunemis;
                    break;
                case Hal.Biniyor:
                    if (kanat == null) break;
                    Vector3 yuva = kanat.Merkez + kanat.Donus * k.yerel;
                    k.yer = Vector3.MoveTowards(k.yer, yuva, 24f * dt);
                    if ((k.yer - yuva).sqrMagnitude < 0.4f) k.hal = Hal.Kanatta;
                    break;
                case Hal.Kanatta:
                    if (kanat != null) k.yer = kanat.Merkez + kanat.Donus * k.yerel;
                    break;
                case Hal.Donuyor:
                    float a = Time.time * 0.6f + k.faz;
                    k.yer = k.hedef + new Vector3(Mathf.Cos(a) * k.yaricap, Mathf.Sin(a * 2f), Mathf.Sin(a) * k.yaricap);
                    break;
            }
            Ciz(k, k.yer - once, dt);
        }
        if (tarlada > 0) TarlaMerkezi = toplam / tarlada;
    }

    void TarlaHareketi(Kus k, float dt)
    {
        ZeminOlc(k);
        Vector3 istek = Vector3.zero;
        float yukseklik = oturmaYuksekligi;
        Vector3 s = leylek.transform.position, d = k.yer - s;
        d.y = 0f;
        float uzak = d.magnitude;
        if (uzak < kacisMesafesi && s.y - k.zemin < 14f)
        {
            // Storky'nin uçtuğu yöne, onun önünde kaçar; arkada kalan yalnızca uzaklaşır
            Vector3 ileri = Quaternion.Euler(0f, leylek.Yaw, 0f) * Vector3.forward;
            Vector3 yon = uzak > 0.1f ? d / uzak : ileri;
            Vector3 kac = Vector3.Dot(yon, ileri) > -0.2f ? (ileri * 0.65f + yon * 0.35f).normalized : yon;
            istek = kac * (kacisHizi * Mathf.Lerp(1f, 0.55f, uzak / kacisMesafesi));
            yukseklik = kacisYuksekligi;
        }
        else
        {
            Vector3 surune = TarlaMerkezi - k.yer;
            surune.y = 0f;
            if (surune.sqrMagnitude > 25f) istek = surune.normalized * 0.8f;
        }
        for (int j = 0; j < kuslar.Count; j++)
        {
            Kus o = kuslar[j];
            if (o == k || o.hal != Hal.Tarla) continue;
            Vector3 e = k.yer - o.yer;
            e.y = 0f;
            float m = e.sqrMagnitude;
            if (m < 1.7f && m > 0.0001f) istek += e.normalized * ((1.3f - Mathf.Sqrt(m)) * 3f);
        }
        Vector3 disa = k.yer - merkez;
        disa.y = 0f;
        if (disa.sqrMagnitude > sinir * sinir) istek = -disa.normalized * (kacisHizi * 0.7f);
        k.hiz = Vector3.Lerp(k.hiz, istek, 1f - Mathf.Exp(-5f * dt));
        k.yer += k.hiz * dt;
        k.yer.y = Mathf.MoveTowards(k.yer.y, k.zemin + yukseklik, 4f * dt);

        if (!YolaVardi(k.yer, out Vector3 yakin)) return;
        k.hal = Hal.Yol;
        Vector2 r = Random.insideUnitCircle * 2.5f;
        k.hedef = yakin + new Vector3(r.x, 0f, r.y);
        Yolda++;
    }

    bool YolaVardi(Vector3 p, out Vector3 yakin)
    {
        yakin = default;
        if (yol == null) return false;
        for (int i = 0; i + 1 < yol.Length; i++)
        {
            Vector2 a = new Vector2(yol[i].x, yol[i].z), b = new Vector2(yol[i + 1].x, yol[i + 1].z), q = new Vector2(p.x, p.z);
            Vector2 c = a + (b - a) * Mathf.Clamp01(Vector2.Dot(q - a, b - a) / Mathf.Max(0.01f, (b - a).sqrMagnitude));
            if ((q - c).sqrMagnitude > yolYariGenisligi * yolYariGenisligi) continue;
            yakin = new Vector3(c.x, p.y, c.y);
            return true;
        }
        return false;
    }

    // Zemin seyrek ölçülür
    void ZeminOlc(Kus k)
    {
        if (Time.time < k.zeminZamani) return;
        k.zeminZamani = Time.time + 0.3f + k.faz * 0.03f;
        if (Physics.Raycast(new Vector3(k.yer.x, merkez.y + 40f, k.yer.z), Vector3.down, out RaycastHit h, 100f, ~(1 << 2), QueryTriggerInteraction.Ignore)) k.zemin = h.point.y;
    }

    // Yön ve kanat karesi
    void Ciz(Kus k, Vector3 adim, float dt)
    {
        k.t.position = k.yer;
        Vector3 yatay = new Vector3(adim.x, 0f, adim.z);
        bool ucuyor = adim.sqrMagnitude > 0.8f * 0.8f * dt * dt && k.hal != Hal.Kanatta;
        if (ucuyor && yatay.sqrMagnitude > 1e-6f) k.t.rotation = Quaternion.LookRotation(yatay);
        int kare = ucuyor ? kanatSirasi[(int)((Time.time + k.faz) * 12f) % kanatSirasi.Length] : 3;
        if (kare == k.kare) return;
        k.kare = kare;
        k.orgu.sharedMesh = AdaSekil.Kus(kare);
    }
}
