using UnityEngine;

// Yürüyen canlıyı kapalı bir turda gezdirir: kapıdan çıkar, duraklarda biraz durur, başka bir kapıya girer, bir süre sonra
// oradan ya da (yolda iki kapı art arda yazılıysa) öteki kapıdan çıkar (KARARLAR "Dünya"). Tur düzenleme sırasında denenip yazılır (CanliDizici); oyunda yol araması yapılmaz.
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
    public Nokta[] yol;
    public float hiz = 1.2f;

    // Sabitler
    const float tempo = 1.35f;      // bütün yürüyenlerin hızını birlikte artırır (Safa, Oturum 46)
    const float ileriBakis = 0.55f, donusHizi = 260f, hizlanma = 2.2f, enYavas = 0.35f;
    const float storkyMesafesi = 1.5f, storkyBeklemesi = 6f;
    const float yanaCekilme = 0.45f, gorusBoyu = 2.2f, bakinmaAraligi = 0.2f, bakinmaUzakligi = 45f, gizliAdim = 0.4f;
    const float kapiGorunmezligi = 28f, kapiBeklemesi = 12f, belirmeSuresi = 0.35f;

    // Durum
    enum Hal { Yuruyor, Duruyor, Iceride }
    Canli canli;
    float[] uzunluk;
    float toplam, s, simdikiHiz, bekleme, storkyBekledi, olcek = 1f, hedefOlcek = 1f;
    float yana, hedefYana, sonrakiBakinma, birikenSure;
    int sira;
    Hal hal;
    Vector3 asilOlcek;
    Camera kamera;

    void Awake()
    {
        canli = GetComponent<Canli>();
        asilOlcek = transform.localScale;
        if (yol == null || yol.Length < 3) { enabled = false; return; }
        uzunluk = new float[yol.Length + 1];
        for (int i = 0; i < yol.Length; i++) uzunluk[i + 1] = uzunluk[i] + Vector3.Distance(yol[i].yer, yol[(i + 1) % yol.Length].yer);
        toplam = uzunluk[yol.Length];
    }

    void OnEnable()
    {
        if (uzunluk == null) return;
        // Oyun başlayınca herkes kapıda olmasın: tur boyunca rastgele bir yerden başlar
        do
        {
            s = Random.value * toplam;
            sira = 0;
            while (uzunluk[sira + 1] <= s) sira++;
        }
        while (KapidanKapiya(sira));
        hal = Hal.Yuruyor;
        olcek = hedefOlcek = 1f;
        transform.localScale = asilOlcek;
        transform.position = Yer(s);
        transform.rotation = Quaternion.LookRotation(Yon(s));
        simdikiHiz = 0f;
    }

    void Update()
    {
        // Görünmeyen canlı seyrek ilerler (her karede yüzlerce kemikli gövde taşınmasın)
        birikenSure += Time.deltaTime;
        if (canli.Seviye == Canli.Duzey.Gizli && birikenSure < gizliAdim) return;
        float dt = birikenSure;
        birikenSure = 0f;
        OlcekGuncelle(dt);
        // Küçülüp kaybolunca öteki kapıya geçer
        if (hal == Hal.Iceride && olcek <= 0f && KapidanKapiya(sira))
        {
            sira = (sira + 1) % yol.Length;
            s = uzunluk[sira] + 0.001f;
            transform.position = Yer(s);
        }
        switch (hal)
        {
            case Hal.Iceride:
                bekleme -= dt;
                if (bekleme <= 0f && (!Goruluyor() || bekleme < -kapiBeklemesi)) Cik();
                return;
            case Hal.Duruyor:
                Hizlan(0f, dt);
                bekleme -= dt;
                if (bekleme <= 0f) hal = Hal.Yuruyor;
                return;
        }

        // Storky önündeyse durup bakar; uzun sürerse yoluna devam eder
        bool onumde = StorkyOnumde();
        storkyBekledi = onumde ? storkyBekledi + dt : Mathf.Max(0f, storkyBekledi - dt * 0.5f);
        // Durağa yaklaşırken adımlarını yavaşlatır (bir anda durmaz)
        float kalan = yol[(sira + 1) % yol.Length].dur > 0f ? uzunluk[sira + 1] - s : float.MaxValue;
        float varis = Mathf.Max(enYavas, Mathf.Sqrt(2f * hizlanma * Mathf.Max(0f, kalan)));
        Hizlan(onumde && storkyBekledi < storkyBeklemesi ? 0f : Mathf.Min(hiz * tempo, varis), dt);

        s += simdikiHiz * dt;
        if (s >= toplam) { s -= toplam; sira = -1; }
        while (s >= uzunluk[sira + 1])
        {
            sira++;
            if (Vardi(yol[sira % yol.Length].dur)) break;
        }
        Vector3 yon = Yon(s);
        YanaCekil(yon, dt);
        transform.position = Yer(s) + Vector3.Cross(Vector3.up, yon.normalized) * yana;
        if (yon.sqrMagnitude > 1e-6f && simdikiHiz > 0.05f)
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(yon), donusHizi * dt);
    }

    // Karşıdan ya da önden gelen başka bir yürüyen varsa sağa çekilir; ikisi de sağa çekildiği için iç içe geçmezler
    void YanaCekil(Vector3 yon, float dt)
    {
        if (canli.Seviye == Canli.Duzey.Tam && Time.time >= sonrakiBakinma)
        {
            sonrakiBakinma = Time.time + bakinmaAraligi;
            hedefYana = 0f;
            Vector3 ileri = yon.normalized;
            // Uzaktakinin yana çekildiği seçilmez
            if (canli.oncelik < bakinmaUzakligi) foreach (Canli c in CanliYonetici.Yakindakiler)
            {
                if (c == canli) continue;
                Vector3 fark = c.transform.position - transform.position;
                if (fark.sqrMagnitude > gorusBoyu * gorusBoyu || Vector3.Dot(fark, ileri) < -0.3f) continue;
                hedefYana = yanaCekilme;
                break;
            }
        }
        yana = Mathf.MoveTowards(yana, hedefYana, 0.9f * dt);
    }

    // Kapıdan çıkar; içeri girince çıkacağı kapının önüne taşınmıştır
    void Cik()
    {
        hal = Hal.Yuruyor;
        hedefOlcek = 1f;
        transform.position = Yer(s);
        transform.rotation = Quaternion.LookRotation(Yon(s));
    }

    // Yolun bu parçası iki kapı arasındadır (yürünmez, içeriden geçilir)
    bool KapidanKapiya(int i) => yol[i].dur < 0f && yol[(i + 1) % yol.Length].dur < 0f;

    // Durağa ya da kapıya vardı
    bool Vardi(float dur)
    {
        if (dur == 0f) return false;
        sira %= yol.Length;
        s = uzunluk[sira] + 0.001f;
        bekleme = Mathf.Abs(dur) * Random.Range(0.8f, 1.25f);
        if (dur < 0f) { hal = Hal.Iceride; hedefOlcek = 0f; simdikiHiz = 0f; canli.YuruyusVer(0f); }
        else { hal = Hal.Duruyor; canli.YuruyusVer(0f); canli.EtrafinaBak(); simdikiHiz = 0f; }
        return true;
    }

    void Hizlan(float hedef, float dt)
    {
        float once = simdikiHiz;
        simdikiHiz = Mathf.MoveTowards(simdikiHiz, hedef, hizlanma * dt);
        if (!Mathf.Approximately(once, simdikiHiz) || (hedef > 0f && once == 0f)) canli.YuruyusVer(simdikiHiz);
    }

    // Kapıda küçülerek kaybolur, büyüyerek belirir; genelde oyuncu görmezken olur
    void OlcekGuncelle(float dt)
    {
        if (Mathf.Approximately(olcek, hedefOlcek)) return;
        olcek = Mathf.MoveTowards(olcek, hedefOlcek, dt / belirmeSuresi);
        transform.localScale = asilOlcek * Mathf.Max(0.001f, olcek);
    }

    bool Goruluyor()
    {
        if (kamera == null) kamera = Camera.main;
        if (kamera == null) return false;
        Vector3 fark = transform.position - kamera.transform.position;
        if (fark.magnitude > kapiGorunmezligi) return false;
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

    // Tur üzerinde yer ve yön
    Vector3 Yer(float u)
    {
        u = Mathf.Repeat(u, toplam);
        int i = Mathf.Clamp(sira, 0, yol.Length - 1);
        if (u < uzunluk[i] || u > uzunluk[i + 1])
        {
            i = 0;
            while (i < yol.Length - 1 && uzunluk[i + 1] < u) i++;
        }
        float t = Mathf.InverseLerp(uzunluk[i], uzunluk[i + 1], u);
        return Vector3.Lerp(yol[i].yer, yol[(i + 1) % yol.Length].yer, t);
    }

    Vector3 Yon(float u)
    {
        Vector3 y = Yer(u + ileriBakis) - Yer(u);
        y.y = 0f;
        return y;
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (yol == null) return;
        for (int i = 0; i < yol.Length; i++)
        {
            Gizmos.color = yol[i].dur < 0f ? Color.red : yol[i].dur > 0f ? Color.yellow : Color.cyan;
            Gizmos.DrawLine(yol[i].yer + Vector3.up * 0.3f, yol[(i + 1) % yol.Length].yer + Vector3.up * 0.3f);
            if (yol[i].dur != 0f) Gizmos.DrawWireSphere(yol[i].yer + Vector3.up * 0.3f, 0.35f);
        }
    }
#endif
}
