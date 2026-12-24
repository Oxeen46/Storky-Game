using UnityEngine;

// Taşıma bandı: üstünde duran leyleği bandın aktığı yöne götürür (LeylekHareket okur). Hız bant materyalininkiyle aynıdır.
public class TasiyanBant : MonoBehaviour
{
    // Ayarlar
    [Tooltip("Bandın aktığı yön (nesnenin kendi ekseninde).")]
    public Vector3 yon = Vector3.right;
    [Tooltip("Hız (m/sn).")]
    public float hiz = 0.45f;

    public Vector3 Hiz => transform.TransformDirection(yon).normalized * hiz;
}
