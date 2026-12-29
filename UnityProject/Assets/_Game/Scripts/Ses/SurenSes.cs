using UnityEngine;

// Dünyada bir yerde süren ses: horlama, motor, değirmen, çeşme... Uzaktayken durur, oyun duraklayınca susar, nesnesiyle birlikte yok olur.
public class SurenSes : MonoBehaviour
{
    // Ayarlar (kuran verir; duzey oyun sırasında değiştirilebilir, 0 susturur)
    public SesAdi ses;
    public float menzil = 40f, duzey = 1f;
    public int cesit = -1;

    AudioSource kaynak;

    public static SurenSes Kur(Transform ust, Vector3 yer, SesAdi ses, float menzil, float duzey = 1f, int cesit = -1)
    {
        var s = new GameObject("Suren_" + ses).AddComponent<SurenSes>();
        s.transform.SetParent(ust, false);
        s.transform.position = yer;
        s.ses = ses;
        s.menzil = menzil;
        s.duzey = duzey;
        s.cesit = cesit;
        return s;
    }

    void LateUpdate()
    {
        if (Time.deltaTime <= 0f) { SesCalar.Sustur(kaynak); return; }
        float hedef = SesCalar.Uzaklik(transform.position) < menzil ? duzey : 0f;
        if (kaynak == null)
        {
            if (hedef <= 0f) return;
            kaynak = SesCalar.Dongu(ses, transform, menzil, cesit);
            if (kaynak == null) { enabled = false; return; }
        }
        SesCalar.Ayarla(kaynak, ses, hedef, 1f, SesCalar.Duzey(ses) * 2f);
    }
}
