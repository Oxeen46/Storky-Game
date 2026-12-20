using UnityEngine;

// Her iç mekân sahnesinde bir tane: o mekâna özel kurallar (KARARLAR "İç mekânda").
public class IcMekanSahnesi : MonoBehaviour
{
    [Tooltip("Yerin oyundaki adı (hata bildiriminde görünür).")]
    public string yerAdi = "";
    [Tooltip("Evde koşma kapalı, fabrikada açık.")]
    public bool kosmaAcik;
    [Tooltip("Kameranın leyleğe uzaklığı (m).")]
    public float kameraMesafe = 3f;
}
