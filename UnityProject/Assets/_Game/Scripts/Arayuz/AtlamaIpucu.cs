using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

// "Basılı tut: atla" göstergesi, sol altta. Baştan görünmez: "ileri" tuşuna 1,5 sn içinde 3 kez basılınca ya da atlama tuşu
// basılı tutulunca çıkar, 7 sn sonra kaybolur (Safa, Oturum 51). Yalnızca daha önce izlenmiş sahnede çıkar; hangi sahnelerin izlendiği kayda değil
// bilgisayara yazılır, yeni oyunda da atlanabilir (Safa, Oturum 49).
public class AtlamaIpucu : VisualElement
{
    const float sure = 0.7f, basisAraligi = 1.5f, gorunmeSuresi = 7f, tutmaPayi = 0.12f, solmaHizi = 6f;
    const int basisSayisi = 3;

    readonly VisualElement dolu, tusYeri;
    float basili, kapanis, gorunum, sonTirtik;
    readonly float[] basislar = new float[basisSayisi];     // son basışların zamanı
    int siradaki;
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
        Sifirla();
    }

    // Test tuşu (GorevYonetici.Test): izlenmemiş sahneyi de geçer
    static int testKaresi = -10;
    public static void TestAtla() => testKaresi = Time.frameCount;
    public static bool TestGecti => Time.frameCount - testKaresi <= 1;

    // Her karede çağrılır; tuş yeterince tutulunca doğru döner; göstergenin önceden çıkmış olması gerekmez
    public bool Guncelle(bool acik)
    {
        if (!acik) { Sifirla(); return false; }
        float simdi = Time.unscaledTime;
        if (Diyalog.IleriBasildi())
        {
            basislar[siradaki] = simdi;
            siradaki = (siradaki + 1) % basisSayisi;
            if (simdi - basislar[siradaki] <= basisAraligi) kapanis = simdi + gorunmeSuresi;     // sıradaki, en eski basıştır
        }
        bool tutuluyor = Keyboard.current != null && Keyboard.current.tabKey.isPressed || Gamepad.current != null && Gamepad.current.buttonEast.isPressed;
        basili = tutuluyor ? basili + Time.unscaledDeltaTime : 0f;
        if (basili > tutmaPayi) kapanis = simdi + gorunmeSuresi;      // kısa dokunuş (menüyü kapatan basış) göstergeyi açmaz
        bool gorunur = simdi < kapanis;
        gorunum = Mathf.MoveTowards(gorunum, gorunur ? 1f : 0f, Time.unscaledDeltaTime * solmaHizi);
        style.display = gorunum > 0f ? DisplayStyle.Flex : DisplayStyle.None;
        style.opacity = gorunum;
        if (!gorunur) return false;
        bool kol = LeylekGiris.GamepadKullaniliyor;
        if (kol != cizilenKol)
        {
            cizilenKol = kol;
            tusYeri.Clear();
            string yol = kol ? "<Gamepad>/buttonEast" : "<Keyboard>/tab";
            tusYeri.Add(new TusSimgesi(yol, kol ? Tuslar.Doldur("{buttonEast}") : "Tab", 40f));
        }
        dolu.style.width = Length.Percent(Mathf.Clamp01(basili / sure) * 100f);
        // Dolarken kurulan saat gibi sıklaşan ve incelen tırtık; bırakınca kendiliğinden susar
        float oran = Mathf.Clamp01(basili / sure);
        if (basili > tutmaPayi && simdi - sonTirtik >= Mathf.Lerp(0.09f, 0.04f, oran))
        {
            sonTirtik = simdi;
            SesCalar.Cal(SesAdi.Kaydirma, perde: Mathf.Lerp(0.9f, 1.1f, oran), menu: true);
        }
        if (basili < sure) return false;
        Sifirla();
        return true;
    }

    void Sifirla()
    {
        style.display = DisplayStyle.None;
        basili = gorunum = 0f;
        kapanis = float.NegativeInfinity;
        for (int i = 0; i < basisSayisi; i++) basislar[i] = float.NegativeInfinity;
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
