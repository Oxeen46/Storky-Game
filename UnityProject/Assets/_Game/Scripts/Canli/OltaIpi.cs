using UnityEngine;

// Oltanın misinası: olta ucundan sudaki mantara gerilir; mantar uca göre ağır ağır kayar ve suda oynar.
// ElAyak oltayı yerine koyduktan sonra çalışır (Canli.LateUpdate'ten sonra).
[DefaultExecutionOrder(50)]
public class OltaIpi : MonoBehaviour
{
    // Ayarlar
    public Transform olta, misina, mantar;
    [Tooltip("Oltanın ucu (oltanın kendi ekseninde).")]
    public Vector3 uc = new Vector3(0f, 1.88f, 0.13f);
    [Tooltip("Mantar, ucun bu kadar önünde durur (m).")]
    public float ileri = 0.7f;

    // Sabitler (deniz yüzeyi 0 m)
    const float suY = 0.02f, kayma = 0.6f, dalga = 0.035f, dalgaSuresi = 2.6f;

    // Durum
    Vector3 yer;
    bool hazir;

    void LateUpdate() => Uygula(Time.time, Time.deltaTime);

    public void Uygula(float zaman, float dt)
    {
        Vector3 tepe = olta.TransformPoint(uc);
        Vector3 hedef = tepe + transform.forward * ileri;
        yer = hazir ? Vector3.Lerp(yer, hedef, 1f - Mathf.Exp(-kayma * dt)) : hedef;
        hazir = true;
        float s = Mathf.Sin((zaman + transform.position.x) * 2f * Mathf.PI / dalgaSuresi);
        mantar.SetPositionAndRotation(new Vector3(yer.x, suY + s * dalga, yer.z), Quaternion.Euler(s * 7f, 0f, s * 5f));

        Vector3 ip = mantar.position + mantar.up * 0.09f - tepe;
        misina.SetPositionAndRotation(tepe, Quaternion.FromToRotation(Vector3.down, ip));
        misina.localScale = new Vector3(1f, ip.magnitude, 1f);
    }
}
