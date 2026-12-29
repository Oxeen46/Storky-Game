using System.Collections.Generic;
using UnityEngine;

// Storky'nin karakterlere çarpması (Safa, Oturum 46): yerdeki karakterler katıdır. Yerde durur ya da yanından kayar; havada her
// hızda yanından kayar, yanma yoktur, üstüne konulmaz. Fizik çarpıştırıcısı kullanılmaz: karakter dik bir silindir (yatanda iki silindir)
// sayılır, Storky yanlara itilir. Böylece konma, yanma, kamera ve zemin ışınları karakterleri hiç görmez.
// Duvarla karakter arasında sıkışılırsa o karakter ayrılana kadar katı olmaz; kapıda solan ve uçan karakter de katı değildir.
public static class KarakterTemasi
{
    // Sabitler
    const float itmeHizi = 4f, bosluk = 0.02f, sikismaPayi = 0.06f, sikismaSuresi = 0.15f, ortaPayi = 0.25f;

    public static float SonTemas { get; private set; } = -10f;      // sesi bununla çalar (StorkySesleri)
    static float sikisma;
    static Canli sikisan;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla() => SonTemas = -10f;

    // Storky "once"den "konum"a gitti. alt-ust: gövdesinin kapladığı yükseklik. Değdiyse true; normal karakterden Storky'ye bakar
    public static bool Coz(Vector3 once, ref Vector3 konum, float yaricap, float alt, float ust, bool havada, float dt, int duvarMaskesi, out Vector3 normal)
    {
        Vector3 temas = default;
        bool degdi = false;
        List<Canli> cevre = CanliYonetici.Cevre;
        for (int i = 0; i < cevre.Count; i++)
        {
            Canli c = cevre[i];
            if (c == null || c.Gorunum < 1f || !c.isActiveAndEnabled) continue;
            c.Govde(out Vector3 a, out Vector3 b, out float r, out float cAlt, out float cUst);
            bool dikey = ust > cAlt && alt < cUst;
            bool yakin = Degiyor(a, ref konum, r) | ((b - a).sqrMagnitude > 0.01f && Degiyor(b, ref konum, r));
            if (!yakin) c.gecilir = false;      // ayrıldı: yeniden katı

            bool Degiyor(Vector3 orta, ref Vector3 p, float cr)
            {
                Vector3 fark = p - orta;
                fark.y = 0f;
                float R = cr + yaricap, m = fark.magnitude;
                if (m >= R) return false;
                if (!dikey || c.gecilir) return true;
                Vector3 adim = p - once;
                adim.y = 0f;
                Vector3 n = m > 0.01f ? fark / m : adim.sqrMagnitude > 1e-6f ? -adim.normalized : Vector3.right;
                float it = Mathf.Min(R - m + bosluk, Mathf.Max(adim.magnitude * 1.2f, itmeHizi * dt));

                // Duvara doğru itilmez; sıkıştıysa karakterin içinden geçilir
                Vector3 merkez = new Vector3(p.x, (Mathf.Max(alt, cAlt) + ust) * 0.5f, p.z);
                if (Physics.SphereCast(merkez, yaricap * 0.9f, n, out RaycastHit duvar, it + 0.02f, duvarMaskesi, QueryTriggerInteraction.Ignore)) it = Mathf.Max(0f, duvar.distance - 0.02f);
                p += n * it;
                if (R - m - it > sikismaPayi)
                {
                    if (sikisan != c) { sikisan = c; sikisma = 0f; }
                    sikisma += dt;
                    if (sikisma > sikismaSuresi) { c.gecilir = true; sikisan = null; return true; }
                }
                else if (sikisan == c) sikisan = null;

                // Kaybolan adım yana verilir: havada takılmadan geçer; yerde tam ortasına yürüyen durur, kenarına yürüyen kayar
                float kayip = adim.magnitude - Vector3.Dot(p - once, adim.normalized);
                Vector3 yan = Vector3.Cross(Vector3.up, n);
                float yonu = Vector3.Dot(yan, adim);
                if (kayip > 0f && (havada || Mathf.Abs(yonu) > ortaPayi * adim.magnitude))
                {
                    Vector3 kay = yan * (yonu < 0f ? -kayip : kayip);
                    if (!Physics.SphereCast(new Vector3(p.x, merkez.y, p.z), yaricap * 0.9f, kay.normalized, out _, kay.magnitude + 0.05f, duvarMaskesi, QueryTriggerInteraction.Ignore)) p += kay;
                }
                temas = n;
                degdi = true;
                return true;
            }
        }
        normal = temas;
        if (degdi) SonTemas = Time.time;
        return degdi;
    }
}
