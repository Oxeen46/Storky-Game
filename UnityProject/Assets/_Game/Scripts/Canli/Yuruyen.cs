using System.Collections.Generic;
using UnityEngine;

// Yürüyen canlı. İki türü vardır:
// Gezgin (Oturum 46): sokak ağında kapıdan kapıya gider; her seferinde yeni bir kapı seçer, rotayı SokakTrafigi verir.
// Turlu: düzenleme sırasında denenip yazılmış kapalı turda döner (koşan çocuk, sahil, avlu, keşif adaları).
// Kapıda son adımını atarken solar, çıkarken belirir; boyu değişmez (KARARLAR "Dünya").
public class Yuruyen : MonoBehaviour
{
    // Yol noktası: dur > 0 ise orada bu kadar saniye durur, dur < 0 ise kapıdır (içeride bu kadar saniye kalır)
    [System.Serializable]
    public struct Nokta
    {
        public Vector3 yer;
        public float dur;
    }

    // Ayarlar
    [Tooltip("Turlu yürüyenin kapalı turu. Gezginde boştur.")]
    public Nokta[] yol;
    public float hiz = 1.2f;
    [Tooltip("Sokak ağında kapıdan kapıya gezer.")]
    public bool gezgin;
    [Tooltip("Gezginin oyuna başladığı kapı (sokak ağındaki düğüm).")]
    public int kapi = -1;
    [Tooltip("Adı olan kişi: kendi mahallesinden çıkmaz.")]
    public bool mahalleli;

    // Sabitler
    const float tempo = 1.35f;      // bütün yürüyenlerin hızını birlikte artırır (Safa, Oturum 46)
    const float ileriBakis = 0.55f, donusHizi = 260f, hizlanma = 2.2f, enYavas = 0.35f;
    const float storkyMesafesi = 1.5f, storkyBeklemesi = 4f;
    const float enCokYana = 0.6f, araAcma = 0.6f, gorusBoyu = 2.2f, bakinmaAraligi = 0.2f, bakinmaUzakligi = 45f, gizliAdim = 0.4f;
    const float solmaSuresi = 0.4f, solmaUzakligi = 90f;
    const float evdeEnAz = 20f, evdeEnCok = 90f, yenidenDeneme = 12f;
    const int engelMaskesi = 1;     // Default: binalar ve eşyalar

    // Durum
    enum Hal { Yuruyor, Duruyor, Iceride, RotaBekliyor }
    Canli canli;
    Nokta[] n;                      // yürünen yol; gezginde yeniden kullanılan dizi
    float[] uzunluk;
    int adet;
    float toplam, s, simdikiHiz, bekleme, storkyBekledi, gorunum = 1f, hedefGorunum = 1f;
    float yana, hedefYana, sonrakiBakinma, birikenSure, kapandi = -1f;
    int sira;
    bool basladi;
    bool rastgele;                  // rota gelince ortasından başlar (oyun açılışı, uzun aradan dönüş)
    Hal hal;
    Camera kamera;

    // Sokak trafiğinin tuttuğu bilgiler
    internal int hedefKapi = -1, alan = -1;
    internal float alanBitisi;

    // Yaşam döngüsü
    void Awake()
    {
        canli = GetComponent<Canli>();
        if (gezgin) return;
        if (yol == null || yol.Length < 3) { enabled = false; return; }
        n = yol;
        adet = yol.Length;
        uzunluk = new float[adet + 1];
        for (int i = 0; i < adet; i++) uzunluk[i + 1] = uzunluk[i] + Vector3.Distance(n[i].yer, n[(i + 1) % adet].yer);
        toplam = uzunluk[adet];
    }

    void OnEnable() => basladi = false;

    // İlk karede: trafik ve öbür bileşenler o zaman hazırdır
    void Basla()
    {
        basladi = true;
        if (gezgin) { GezginBasla(); return; }
        if (uzunluk == null) return;
        // Oyun başlayınca herkes kapıda olmasın: tur boyunca rastgele bir yerden başlar
        do
        {
            s = Random.value * toplam;
            sira = 0;
            while (uzunluk[sira + 1] <= s) sira++;
        }
        while (KapidanKapiya(sira));
        YolaKoy();
    }

    void OnDisable() => kapandi = Time.time;

    // Gezgin açılışı: iç mekândan dönüşte geçen süre kadar ilerlemiş olur
    void GezginBasla()
    {
        float gecen = kapandi >= 0f ? Time.time - kapandi : 0f;
        if (kapandi >= 0f && adet > 1 && hal != Hal.RotaBekliyor)
        {
            if (hal == Hal.Iceride && bekleme > gecen) { bekleme -= gecen; return; }
            if (hal != Hal.Iceride && s + hiz * tempo * 0.9f * gecen < toplam - 2f)
            {
                s += hiz * tempo * 0.9f * gecen;
                while (sira < adet - 2 && uzunluk[sira + 1] <= s) sira++;
                YolaKoy();
                return;
            }
        }
        rastgele = true;
        RotaIste();
    }

    void YolaKoy()
    {
        hal = Hal.Yuruyor;
        simdikiHiz = yana = hedefYana = storkyBekledi = 0f;
        GorunumVer(1f, true);
        transform.position = Yer(s);
        Vector3 yon = Yon(s);
        if (yon.sqrMagnitude > 1e-6f) transform.rotation = Quaternion.LookRotation(yon);
    }

    void Update()
    {
        if (!basladi) Basla();
        // Görünmeyen canlı seyrek ilerler (her karede yüzlerce kemikli gövde taşınmasın)
        birikenSure += Time.deltaTime;
        if (canli.Seviye == Canli.Duzey.Gizli && birikenSure < gizliAdim) return;
        float dt = birikenSure;
        birikenSure = 0f;
        SolmaGuncelle(dt);
        switch (hal)
        {
            case Hal.RotaBekliyor:
                return;
            case Hal.Iceride:
                bekleme -= dt;
                if (gorunum > 0f || bekleme > 0f) return;
                if (gezgin) RotaIste();
                else
                {
                    if (KapidanKapiya(sira)) { sira = (sira + 1) % adet; s = uzunluk[sira] + 0.001f; }
                    Cik();
                }
                return;
            case Hal.Duruyor:
                Hizlan(0f, dt);
                bekleme -= dt;
                if (bekleme <= 0f) hal = Hal.Yuruyor;
                return;
        }

        // Storky önündeyse durup bakar; uzun sürerse yanından dolanır
        bool onumde = StorkyOnumde();
        storkyBekledi = onumde ? storkyBekledi + dt : Mathf.Max(0f, storkyBekledi - dt * 0.5f);
        // Durağa yaklaşırken adımlarını yavaşlatır (bir anda durmaz); kapıya varırken solar
        SonrakiDurak(out float kalan, out float dur);
        float varis = dur > 0f ? Mathf.Max(enYavas, Mathf.Sqrt(2f * hizlanma * Mathf.Max(0f, kalan))) : float.MaxValue;
        if (dur < 0f && kalan < Mathf.Max(0.3f, simdikiHiz * solmaSuresi)) hedefGorunum = 0f;
        Hizlan(onumde && storkyBekledi < storkyBeklemesi ? 0f : Mathf.Min(hiz * tempo, varis), dt);

        s += simdikiHiz * dt;
        if (!gezgin && s >= toplam) { s -= toplam; sira = -1; }
        while (s >= uzunluk[sira + 1])
        {
            sira++;
            if (Vardi(n[sira % adet].dur)) break;
        }
        if (alan >= 0 && s > alanBitisi) SokakTrafigi.Aktif?.AlandanCikti(this);
        Vector3 yon = Yon(s);
        YanaCekil(yon, dt, onumde);
        transform.position = Yer(s) + Vector3.Cross(Vector3.up, yon.normalized) * yana;
        if (yon.sqrMagnitude > 1e-6f && simdikiHiz > 0.05f)
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(yon), donusHizi * dt);
    }

    // ==================== Gezgin: rota ====================

    void RotaIste()
    {
        hal = Hal.RotaBekliyor;
        GorunumVer(0f, true);
        simdikiHiz = 0f;
        if (SokakTrafigi.Aktif != null) SokakTrafigi.Aktif.Iste(this);
    }

    // Trafik rotayı hazırladı. Köşeler yuvarlanır; duraklar yolun noktalarına bağlıdır
    internal void RotaVer(List<Vector3> nokta, List<(int sira, float sure)> duraklar)
    {
        int gerek = nokta.Count * 3 + 2, d = 0;
        if (n == null || n.Length < gerek) { n = new Nokta[gerek + 32]; uzunluk = new float[gerek + 33]; }
        adet = 0;
        for (int i = 0; i < nokta.Count; i++)
        {
            Vector3 b = nokta[i];
            float sure = 0f;
            while (d < duraklar.Count && duraklar[d].sira <= i) sure = duraklar[d++].sure;
            if (sure == 0f && i > 0 && i < nokta.Count - 1)
            {
                Vector3 a = nokta[i - 1] - b, c = nokta[i + 1] - b;
                float ma = a.magnitude, mc = c.magnitude, r = Mathf.Min(0.8f, ma * 0.45f, mc * 0.45f);
                if (r > 0.05f && Vector3.Dot(a, c) > -0.94f * ma * mc)
                {
                    Vector3 g = b + a * (r / ma), k = b + c * (r / mc);
                    Koy(g, 0f);
                    Koy((g + k) * 0.25f + b * 0.5f, 0f);
                    Koy(k, 0f);
                    continue;
                }
            }
            Koy(b, sure);
        }
        n[adet - 1].dur = -Random.Range(evdeEnAz, evdeEnCok);
        uzunluk[0] = 0f;
        for (int i = 1; i < adet; i++) uzunluk[i] = uzunluk[i - 1] + Vector3.Distance(n[i - 1].yer, n[i].yer);
        toplam = uzunluk[adet - 1];
        uzunluk[adet] = float.MaxValue;
        // Alandaki son durağın yeri: orası geçilince alandan çıkmış sayılır
        alanBitisi = 0f;
        for (int i = 0; i < adet - 1; i++) if (n[i].dur > 0f) alanBitisi = uzunluk[i] + 1f;
        kapi = hedefKapi;
        sira = 0;
        s = 0.001f;
        if (rastgele)
        {
            rastgele = false;
            s = Random.value * Mathf.Max(0f, toplam - 3f);
            while (sira < adet - 2 && uzunluk[sira + 1] <= s) sira++;
            YolaKoy();
            return;
        }
        Cik();
    }

    void Koy(Vector3 yer, float dur) => n[adet++] = new Nokta { yer = yer, dur = dur };

    // Uygun kapı ya da yol çıkmadı: içeride kalır, sonra yeniden dener
    internal void RotaYok()
    {
        hal = Hal.Iceride;
        bekleme = yenidenDeneme * Random.Range(0.7f, 1.3f);
    }

    // ==================== Yürüyüş ====================

    // Önündeki ilk durak ya da kapı (4 m içinde)
    void SonrakiDurak(out float kalan, out float dur)
    {
        dur = 0f;
        kalan = float.MaxValue;
        for (int i = sira + 1; i < sira + adet && (!gezgin || i < adet); i++)
        {
            float u = (i <= adet ? uzunluk[i] : uzunluk[i - adet] + toplam) - s;
            if (u > 4f) return;
            if (n[i % adet].dur == 0f) continue;
            dur = n[i % adet].dur;
            kalan = u;
            return;
        }
    }

    // Önündekinin yanından geçer: ona olan yan uzaklığı araAcma'ya tamamlar. Karşılaşan iki yürüyen sağa çekilir; duvar varsa öbür yana
    void YanaCekil(Vector3 yon, float dt, bool storkyOnde)
    {
        if (canli.Seviye == Canli.Duzey.Tam && Time.time >= sonrakiBakinma)
        {
            sonrakiBakinma = Time.time + bakinmaAraligi;
            hedefYana = 0f;
            Vector3 ileri = yon.normalized, sag = Vector3.Cross(Vector3.up, ileri);
            // Uzaktakinin yana çekildiği seçilmez
            if (canli.oncelik < bakinmaUzakligi)
            {
                float en = gorusBoyu;
                Vector3 engel = default;
                foreach (Canli c in CanliYonetici.Yakindakiler)
                    if (c != null && c != canli && c.Gorunum > 0f) Bak(c.transform.position);      // görev kuşu bu arada silinmiş olabilir
                if (storkyOnde && storkyBekledi >= storkyBeklemesi) Bak(Canli.Storky.position);
                if (en < gorusBoyu)
                {
                    float x = Vector3.Dot(engel - transform.position, sag);
                    if (Mathf.Abs(x) < araAcma)
                    {
                        float hedef = Mathf.Clamp(yana + (x > 0.1f ? x - araAcma : x + araAcma), -enCokYana, enCokYana);
                        if (!YanBos(ileri, sag, hedef)) hedef = -hedef;
                        if (YanBos(ileri, sag, hedef)) hedefYana = hedef;
                    }
                    else hedefYana = yana;
                }

                void Bak(Vector3 p)
                {
                    Vector3 fark = p - transform.position;
                    float m = fark.magnitude;
                    if (m >= en || Mathf.Abs(fark.y) > 1.5f || Vector3.Dot(fark, ileri) < -0.3f) return;
                    en = m;
                    engel = p;
                }
            }
        }
        yana = Mathf.MoveTowards(yana, hedefYana, 0.9f * dt);
    }

    bool YanBos(Vector3 ileri, Vector3 sag, float hedef)
    {
        Vector3 p = transform.position + sag * (hedef - yana) + ileri * 0.6f;
        return !Physics.CheckCapsule(p + Vector3.up * 0.65f, p + Vector3.up * 1.2f, 0.25f, engelMaskesi, QueryTriggerInteraction.Ignore);
    }

    // Kapıdan çıkar
    void Cik()
    {
        hal = Hal.Yuruyor;
        yana = hedefYana = storkyBekledi = 0f;
        hedefGorunum = 1f;
        transform.position = Yer(s);
        Vector3 yon = Yon(s);
        if (yon.sqrMagnitude > 1e-6f) transform.rotation = Quaternion.LookRotation(yon);
    }

    // Yolun bu parçası iki kapı arasındadır (yürünmez, içeriden geçilir)
    bool KapidanKapiya(int i) => !gezgin && n[i].dur < 0f && n[(i + 1) % adet].dur < 0f;

    // Durağa ya da kapıya vardı
    bool Vardi(float dur)
    {
        if (dur == 0f) return false;
        sira %= adet;
        // Durakta başkası duruyorsa üstüne durmaz, geçer
        if (dur > 0f && gezgin && DurakDolu()) return false;
        s = uzunluk[sira] + (gezgin && sira == adet - 1 ? 0f : 0.001f);
        bekleme = Mathf.Abs(dur) * Random.Range(0.8f, 1.25f);
        simdikiHiz = 0f;
        canli.YuruyusVer(0f);
        if (dur < 0f) { hal = Hal.Iceride; hedefGorunum = 0f; }
        else { hal = Hal.Duruyor; canli.EtrafinaBak(); }
        return true;
    }

    bool DurakDolu()
    {
        if (canli.oncelik > bakinmaUzakligi) return false;
        foreach (Canli c in CanliYonetici.Yakindakiler)
            if (c != null && c != canli && (c.transform.position - transform.position).sqrMagnitude < 0.9f * 0.9f) return true;
        return false;
    }

    void Hizlan(float hedef, float dt)
    {
        float once = simdikiHiz;
        simdikiHiz = Mathf.MoveTowards(simdikiHiz, hedef, hizlanma * dt);
        if (!Mathf.Approximately(once, simdikiHiz) || (hedef > 0f && once == 0f)) canli.YuruyusVer(simdikiHiz);
    }

    // ==================== Kapıda solma ====================

    // Bakılmıyorsa doğrudan kaybolur ya da belirir
    void SolmaGuncelle(float dt)
    {
        if (gorunum == hedefGorunum) return;
        GorunumVer(Goruluyor() ? Mathf.MoveTowards(gorunum, hedefGorunum, dt / solmaSuresi) : hedefGorunum, false);
    }

    void GorunumVer(float g, bool hedefDe)
    {
        gorunum = g;
        if (hedefDe) hedefGorunum = g;
        canli.GorunumVer(g);
    }

    bool Goruluyor()
    {
        if (kamera == null) kamera = Camera.main;
        if (kamera == null) return false;
        if ((transform.position - kamera.transform.position).sqrMagnitude > solmaUzakligi * solmaUzakligi) return false;
        Vector3 e = kamera.WorldToViewportPoint(transform.position + Vector3.up);
        return e.z > 0f && e.x > -0.05f && e.x < 1.05f && e.y > -0.05f && e.y < 1.05f;
    }

    bool StorkyOnumde()
    {
        Transform st = Canli.Storky;
        if (st == null) return false;
        Vector3 fark = st.position - transform.position;
        if (Mathf.Abs(fark.y) > 1.2f) return false;
        fark.y = 0f;
        return fark.magnitude < storkyMesafesi && Vector3.Dot(fark.normalized, transform.forward) > 0.35f;
    }

    // ==================== Yol üzerinde yer ve yön ====================

    Vector3 Yer(float u)
    {
        u = gezgin ? Mathf.Clamp(u, 0f, toplam) : Mathf.Repeat(u, toplam);
        int son = gezgin ? adet - 2 : adet - 1, i = Mathf.Clamp(sira, 0, son);
        if (u < uzunluk[i]) i = 0;
        while (i < son && uzunluk[i + 1] < u) i++;
        float t = Mathf.InverseLerp(uzunluk[i], uzunluk[i + 1], u);
        return Vector3.Lerp(n[i].yer, n[(i + 1) % adet].yer, t);
    }

    Vector3 Yon(float u)
    {
        // Yolun sonunda önüne bakacak yer kalmaz: son parçanın yönü sürer
        if (gezgin && u + ileriBakis > toplam) u = Mathf.Max(0f, toplam - ileriBakis);
        Vector3 y = Yer(u + ileriBakis) - Yer(u);
        y.y = 0f;
        return y;
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Nokta[] c = Application.isPlaying ? n : yol;
        int say = Application.isPlaying ? adet : c != null ? c.Length : 0;
        for (int i = 0; i < say; i++)
        {
            Gizmos.color = c[i].dur < 0f ? Color.red : c[i].dur > 0f ? Color.yellow : Color.cyan;
            if (!gezgin || i < say - 1) Gizmos.DrawLine(c[i].yer + Vector3.up * 0.3f, c[(i + 1) % say].yer + Vector3.up * 0.3f);
            if (c[i].dur != 0f) Gizmos.DrawWireSphere(c[i].yer + Vector3.up * 0.3f, 0.35f);
        }
    }
#endif
}
