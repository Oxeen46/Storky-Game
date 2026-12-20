using System.Collections.Generic;
using UnityEngine;

// İç mekân kapısı (KARARLAR "İç mekânlar"). Dışarıda binanın kapısına, iç sahnede çıkış kapısına konur.
// Nesne kapının dibinde durur, ileri yönü (mavi ok) kapıdan uzağa bakar. Geçişi IcMekanGecisi yapar.
public class KapiGecisi : MonoBehaviour
{
    // Ayarlar
    [Tooltip("Girilecek iç mekân sahnesinin adı. Boşsa bu bir çıkış kapısıdır.")]
    public string icSahne = "";
    [Tooltip("Etkileşim alanı: genişlik ve kapıdan öne derinlik (m).")]
    public Vector2 alan = new Vector2(2f, 1.8f);
    [Tooltip("Bu kapıdan çıkan leylek kapının bu kadar önüne konur (m).")]
    public float varisUzakligi = 2.2f;

    // Sahnelerde açık olan kapılar
    public static readonly List<KapiGecisi> Acik = new List<KapiGecisi>();

    public bool Cikis => string.IsNullOrEmpty(icSahne);
    public Vector3 Varis => transform.position + transform.forward * varisUzakligi;
    public float VarisYaw => transform.eulerAngles.y;

    // Yaşam döngüsü
    void OnEnable() => Acik.Add(this);
    void OnDisable() => Acik.Remove(this);

    // Nokta etkileşim alanında mı
    public bool Icinde(Vector3 p)
    {
        Vector3 y = transform.InverseTransformPoint(p);
        return Mathf.Abs(y.x) <= alan.x * 0.5f && y.z >= -0.5f && y.z <= alan.y && Mathf.Abs(y.y) < 1.5f;
    }

    void OnDrawGizmos()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0.2f, 0.9f, 0.4f, 0.8f);
        Gizmos.DrawWireCube(new Vector3(0f, 0.75f, alan.y * 0.5f), new Vector3(alan.x, 1.5f, alan.y));
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(Vector3.zero, Vector3.forward * varisUzakligi);
        Gizmos.DrawWireSphere(Vector3.forward * varisUzakligi, 0.3f);
    }
}
