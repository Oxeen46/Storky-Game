using System.Collections.Generic;
using UnityEngine;

// Sokak ağı (Safa, Oturum 46): iki ana adanın yolları, ev kapıları ve meydan/park durakları. Düzenlerken bir kez hazırlanır
// (SokakAgiUretici); oyunda yalnızca hazır düğümler arasında en kısa yol aranır. Her kenarın gidiş ve geliş şeridi ayrıdır (sağdan yürünür).
[PreferBinarySerialization]
public class SokakAgi : ScriptableObject
{
    // Düğüm: yol, kapı (yalnız uçta) ya da durak
    public enum Tur : byte { Yol, Kapi, Durak }

    [System.Serializable]
    public struct Dugum
    {
        public Vector3 yer;
        public Tur tur;
        public byte ada;
        public short mahalle;       // kapı ve yol: mahalleler; durak: alanlar
    }

    // Kenar: a → b şeridi noktalar[ileriBas..], b → a şeridi noktalar[geriBas..]
    [System.Serializable]
    public struct Kenar
    {
        public int a, b, ileriBas, ileriSay, geriBas, geriSay;
        public float bedel;
    }

    // Veri
    public Dugum[] dugumler;
    public Kenar[] kenarlar;
    public Vector3[] noktalar;
    public string[] mahalleler, alanlar;

    // Arama hazırlığı (oyunda kurulur, kaydedilmez)
    [System.NonSerialized] int[] komsuBas, komsu;
    [System.NonSerialized] float[] maliyet;
    [System.NonSerialized] int[] gelen, damga, yigin;
    [System.NonSerialized] float[] oncelik;
    [System.NonSerialized] int arama, yiginSay;
    [System.NonSerialized] readonly List<int> kenarSirasi = new List<int>();

    void Hazirla()
    {
        int n = dugumler.Length;
        komsuBas = new int[n + 1];
        foreach (var k in kenarlar) { komsuBas[k.a + 1]++; komsuBas[k.b + 1]++; }
        for (int i = 0; i < n; i++) komsuBas[i + 1] += komsuBas[i];
        komsu = new int[kenarlar.Length * 2];
        var dolan = new int[n];
        for (int i = 0; i < kenarlar.Length; i++)
        {
            komsu[komsuBas[kenarlar[i].a] + dolan[kenarlar[i].a]++] = i;
            komsu[komsuBas[kenarlar[i].b] + dolan[kenarlar[i].b]++] = i;
        }
        maliyet = new float[n];
        gelen = new int[n];
        damga = new int[n];
        yigin = new int[kenarlar.Length * 2 + 8];
        oncelik = new float[yigin.Length];
        arama = 0;
    }

    // En kısa yol (A*). Şeritler "cikti"nin sonuna eklenir; yol yoksa false
    public bool Ara(int bas, int son, List<Vector3> cikti)
    {
        if (komsuBas == null || komsuBas.Length != dugumler.Length + 1) Hazirla();
        if (bas == son) return true;
        arama++;
        yiginSay = 0;
        Vector3 hedef = dugumler[son].yer;
        maliyet[bas] = 0f;
        gelen[bas] = -1;
        damga[bas] = arama;
        Koy(bas, 0f);
        bool bulundu = false;
        while (yiginSay > 0)
        {
            float f = oncelik[0];
            int d = Al();
            if (d == son) { bulundu = true; break; }
            if (f > maliyet[d] + Vector3.Distance(dugumler[d].yer, hedef) + 0.01f) continue;      // eskimiş kayıt
            for (int i = komsuBas[d]; i < komsuBas[d + 1]; i++)
            {
                ref Kenar k = ref kenarlar[komsu[i]];
                int q = k.a == d ? k.b : k.a;
                if (dugumler[q].tur == Tur.Kapi && q != son) continue;
                float yeni = maliyet[d] + k.bedel;
                if (damga[q] == arama && maliyet[q] <= yeni) continue;
                damga[q] = arama;
                maliyet[q] = yeni;
                gelen[q] = komsu[i];
                Koy(q, yeni + Vector3.Distance(dugumler[q].yer, hedef));
            }
        }
        if (!bulundu) return false;
        kenarSirasi.Clear();
        for (int d = son; d != bas;)
        {
            int k = gelen[d];
            kenarSirasi.Add(k);
            d = kenarlar[k].a == d ? kenarlar[k].b : kenarlar[k].a;
        }
        int su = bas;
        for (int i = kenarSirasi.Count - 1; i >= 0; i--)
        {
            ref Kenar k = ref kenarlar[kenarSirasi[i]];
            bool ileri = k.a == su;
            SeritEkle(cikti, ileri ? k.ileriBas : k.geriBas, ileri ? k.ileriSay : k.geriSay);
            su = ileri ? k.b : k.a;
        }
        return true;
    }

    // Şeridi yolun sonuna ekler; sağa dönüşte iki şerit birbirini keser, kesişmeden sonrası atılır
    void SeritEkle(List<Vector3> yol, int bas, int say)
    {
        int ilk = 0;
        const float bakis = 3.5f;
        if (yol.Count > 1)
        {
            float geri = 0f;
            bool kesti = false;
            for (int i = yol.Count - 1; i > 0 && geri < bakis && !kesti; i--)
            {
                float ileri = 0f;
                for (int j = 0; j + 1 < say && ileri < bakis; j++)
                {
                    Vector3 c = noktalar[bas + j], d = noktalar[bas + j + 1];
                    if (Kesis(yol[i - 1], yol[i], c, d, out Vector3 p))
                    {
                        yol.RemoveRange(i, yol.Count - i);
                        yol.Add(p);
                        ilk = j + 1;
                        kesti = true;
                        break;
                    }
                    ileri += Vector3.Distance(c, d);
                }
                if (!kesti) geri += Vector3.Distance(yol[i - 1], yol[i]);
            }
        }
        for (int j = ilk; j < say; j++)
            if (yol.Count == 0 || (yol[yol.Count - 1] - noktalar[bas + j]).sqrMagnitude > 0.0025f) yol.Add(noktalar[bas + j]);
    }

    static bool Kesis(Vector3 a, Vector3 b, Vector3 c, Vector3 d, out Vector3 p)
    {
        p = default;
        float rx = b.x - a.x, rz = b.z - a.z, sx = d.x - c.x, sz = d.z - c.z, payda = rx * sz - rz * sx;
        if (Mathf.Abs(payda) < 1e-6f) return false;
        float t = ((c.x - a.x) * sz - (c.z - a.z) * sx) / payda, u = ((c.x - a.x) * rz - (c.z - a.z) * rx) / payda;
        if (t < 0f || t > 1f || u < 0f || u > 1f) return false;
        p = Vector3.Lerp(a, b, t);
        return true;
    }

    // Öncelik yığını (çöp üretmez)
    void Koy(int d, float f)
    {
        if (yiginSay >= yigin.Length) return;
        int i = yiginSay++;
        while (i > 0)
        {
            int u = (i - 1) >> 1;
            if (oncelik[u] <= f) break;
            oncelik[i] = oncelik[u];
            yigin[i] = yigin[u];
            i = u;
        }
        oncelik[i] = f;
        yigin[i] = d;
    }

    int Al()
    {
        int ilk = yigin[0];
        float f = oncelik[--yiginSay];
        int d = yigin[yiginSay], i = 0;
        while (true)
        {
            int c = i * 2 + 1;
            if (c >= yiginSay) break;
            if (c + 1 < yiginSay && oncelik[c + 1] < oncelik[c]) c++;
            if (oncelik[c] >= f) break;
            oncelik[i] = oncelik[c];
            yigin[i] = yigin[c];
            i = c;
        }
        oncelik[i] = f;
        yigin[i] = d;
        return ilk;
    }
}
