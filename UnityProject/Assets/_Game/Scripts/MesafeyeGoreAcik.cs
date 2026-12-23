using UnityEngine;

// Kameradan uzaklaşınca alt nesneyi kapatır (parçacık, akan su gibi süsler görünmeyecek kadar uzakta hesaplanmasın).
// Mesafe saniyede iki kez ölçülür; kurulum koddan yapılır.
public class MesafeyeGoreAcik : MonoBehaviour
{
    GameObject hedef;
    float mesafe;
    float sonrakiBakis;

    // sahip kapanmadığı sürece ölçüm sürer; hedef onun altındaki ayrı bir nesne olmalıdır
    public static void Kur(GameObject sahip, GameObject hedef, float mesafe)
    {
        var b = sahip.AddComponent<MesafeyeGoreAcik>();
        b.hedef = hedef;
        b.mesafe = mesafe;
    }

    void Update()
    {
        if (Time.time < sonrakiBakis || hedef == null) return;
        sonrakiBakis = Time.time + 0.5f;
        Camera kamera = Camera.main;
        if (kamera == null) return;
        bool yakin = (kamera.transform.position - transform.position).sqrMagnitude < mesafe * mesafe;
        if (hedef.activeSelf != yakin) hedef.SetActive(yakin);
    }
}
