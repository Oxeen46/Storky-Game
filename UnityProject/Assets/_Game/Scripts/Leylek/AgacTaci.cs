using UnityEngine;

// Ağaç tacının tetik alanı (KARARLAR "Uçuş", Ağaçlar): taç katı değildir; leylek içinden geçerken LeylekHareket yavaşlatır.
// Prefab kurucu (CarpismaUretici) her ağaca ekler. Tetik Ignore Raycast katmanındadır: kamera ve zemin ışınları görmez.
public class AgacTaci : MonoBehaviour
{
    public const int katman = 2;
    static readonly Collider[] bulunan = new Collider[8];

    public static bool Icinde(Vector3 merkez, float yaricap)
    {
        int n = Physics.OverlapSphereNonAlloc(merkez, yaricap, bulunan, 1 << katman, QueryTriggerInteraction.Collide);
        for (int i = 0; i < n; i++) if (bulunan[i].TryGetComponent(out AgacTaci _)) return true;
        return false;
    }
}
