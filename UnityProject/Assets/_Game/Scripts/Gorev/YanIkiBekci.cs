using UnityEngine;

// Yan görev 7-12: görevin (ya da kalıcının) nesnesine takılır. Her karede bir iş yapar; nesne silinince değiştirileni geri alır.
[DefaultExecutionOrder(1200)]     // kameradan sonra
public class YanIkiBekci : MonoBehaviour
{
    public System.Action herKare, yikilinca;

    void LateUpdate() => herKare?.Invoke();
    void OnDestroy() => yikilinca?.Invoke();
}
