using UnityEngine;

// Değirmen kanadını üst nesnesinin Z ekseni çevresinde döndürür (hiz 0 ise sabit tutar). Sahnedeki EsyaHareketi'nden
// sonra, LateUpdate'te yazdığı için onu bastırır; bu bileşen silinince kanat eski haline döner.
public class AdaDon : MonoBehaviour
{
    // Ayarlar (görev verir)
    public Transform hedef;
    public float hiz = 22f, ivme = 10f;

    // Durum
    float simdiki, aci;
    Quaternion ilk;
    bool hazir;

    // Kuşların binmesi ve çarpma denetimi için
    public Vector3 Eksen => hedef.parent != null ? hedef.parent.forward : Vector3.forward;
    public Vector3 Merkez => hedef.position;
    public Quaternion Donus => Quaternion.AngleAxis(aci, Eksen);

    void LateUpdate()
    {
        if (hedef == null) return;
        if (!hazir)
        {
            hazir = true;
            ilk = hedef.localRotation;
        }
        simdiki = Mathf.MoveTowards(simdiki, hiz, ivme * Time.deltaTime);
        aci = Mathf.Repeat(aci + simdiki * Time.deltaTime, 360f);
        hedef.localRotation = Quaternion.AngleAxis(aci, Vector3.forward) * ilk;
    }
}
