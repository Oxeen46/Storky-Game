using System.Collections.Generic;
using UnityEngine;

// Etkileşime geçilebilen her şeyin temeli (kapı, mektup, konuşulacak karakter...).
// Yaklaşınca üstünde küçük bir nokta belirir (LeylekHud çizer); etkileşim alanına girince noktanın yerini
// kullanılan cihazın tuşu alır. Seçimi ve basışı LeylekEtkilesim yönetir.
// Yeni bir etkileşim: bu sınıftan türetilir, Etkiles yazılır.
public abstract class EtkilesimNoktasi : MonoBehaviour
{
    // Ayarlar
    [Tooltip("Etkileşim alanı: genişlik ve nesneden öne derinlik (m).")]
    public Vector2 alan = new Vector2(2f, 1.8f);
    [Tooltip("Nokta bu uzaklıktan görünmeye başlar (m).")]
    public float simgeMesafesi = 12.5f;
    [Tooltip("Noktanın yeri: nesneden öne ve yerden yukarı (m). Nesnenin hemen önünde durur.")]
    public Vector2 simgeYeri = new Vector2(0.15f, 0.8f);

    // Nokta (görünürlük yumuşak açılıp kapanır)
    public Vector3 SimgeKonumu => transform.position + transform.forward * simgeYeri.x + Vector3.up * simgeYeri.y;
    [System.NonSerialized] public float simgeGorunurluk;

    // Baş üstü işareti (iş verenlerde); null ise yoktur
    [System.NonSerialized] public GorevSimgesi.Tur? isaret;
    [System.NonSerialized] public float isaretGorunurluk;

    // Sahnelerde açık olan etkileşimler
    public static readonly List<EtkilesimNoktasi> Acik = new List<EtkilesimNoktasi>();

    // Türeyen sınıfın yazdıkları
    public virtual bool Kullanilabilir => true;
    public abstract void Etkiles();
    // Basınca Storky gagasını uzatır; kendi hareketi olan etkileşim kapatır
    public virtual bool GagaUzatir => true;

    // Yaşam döngüsü
    protected virtual void OnEnable() => Acik.Add(this);
    protected virtual void OnDisable() => Acik.Remove(this);

    // Nokta etkileşim alanında mı
    public virtual bool Icinde(Vector3 p)
    {
        Vector3 y = transform.InverseTransformPoint(p);
        return Mathf.Abs(y.x) <= alan.x * 0.5f && y.z >= -0.5f && y.z <= alan.y && Mathf.Abs(y.y) < 1.5f;
    }

    protected virtual void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(SimgeKonumu, 0.08f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0.2f, 0.9f, 0.4f, 0.8f);
        Gizmos.DrawWireCube(new Vector3(0f, 0.75f, alan.y * 0.5f), new Vector3(alan.x, 1.5f, alan.y));
    }
}
