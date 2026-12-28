using System;
using UnityEngine;

// Görevin geçici olarak değiştirdiğini, nesnesi silinince (görev bitti ya da bırakıldı) geri alır
public class AdaGeriAl : MonoBehaviour
{
    public Action geriAl;

    void OnDestroy() => geriAl?.Invoke();
}
