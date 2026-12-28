using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

// "Basılı tut: atla" düğmesi. Yalnızca daha önce izlenmiş sahnede çıkar; hangi sahnelerin izlendiği kayda değil
// bilgisayara yazılır, yeni oyunda da atlanabilir (Safa, Oturum 49).
public class AtlamaIpucu : VisualElement
{
    const float sure = 0.7f;

    readonly VisualElement dolu, tusYeri;
    float basili;
    bool? cizilenKol;

    public AtlamaIpucu()
    {
        pickingMode = PickingMode.Ignore;
        AddToClassList("atla");
        dolu = new VisualElement { pickingMode = PickingMode.Ignore };
        dolu.AddToClassList("atla-dolu");
        Add(dolu);
        tusYeri = new VisualElement { pickingMode = PickingMode.Ignore };
        Add(tusYeri);
        var yazi = new Label(Metinler.Al("sahne.atla")) { pickingMode = PickingMode.Ignore };
        yazi.AddToClassList("atla-yazi");
        Add(yazi);
        style.display = DisplayStyle.None;
    }

    // Her karede çağrılır; tuş yeterince tutulunca doğru döner
    public bool Guncelle(bool acik)
    {
        style.display = acik ? DisplayStyle.Flex : DisplayStyle.None;
        if (!acik) { basili = 0f; return false; }
        bool kol = LeylekGiris.GamepadKullaniliyor;
        if (kol != cizilenKol)
        {
            cizilenKol = kol;
            tusYeri.Clear();
            string yol = kol ? "<Gamepad>/buttonEast" : "<Keyboard>/tab";
            tusYeri.Add(new TusSimgesi(yol, kol ? Tuslar.Doldur("{buttonEast}") : "Tab", 40f));
        }
        bool tutuluyor = Keyboard.current != null && Keyboard.current.tabKey.isPressed || Gamepad.current != null && Gamepad.current.buttonEast.isPressed;
        basili = tutuluyor ? basili + Time.unscaledDeltaTime : 0f;
        dolu.style.width = Length.Percent(Mathf.Clamp01(basili / sure) * 100f);
        if (basili < sure) return false;
        basili = 0f;
        return true;
    }

    // İzlenmiş sahneler
    public static bool Izlendi(string sahne) => PlayerPrefs.GetInt("Izlendi_" + sahne, 0) == 1;

    public static void Isaretle(string sahne)
    {
        if (Izlendi(sahne)) return;
        PlayerPrefs.SetInt("Izlendi_" + sahne, 1);
        PlayerPrefs.Save();
    }
}
