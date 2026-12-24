using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Dunya sahnesine konur; Build Settings'teki bolge sahnelerini (Scenes/Bolgeler/) ve kisileri (Scenes/Canlilar) additive yukler.
// Editorde bolge sahnesi zaten aciksa tekrar yuklenmez.
public class BolgeYukleyici : MonoBehaviour
{
    // Ayarlar
    const string bolgeYolu = "Scenes/Bolgeler/", canliYolu = "Scenes/Canlilar.unity";

    // Durum
    readonly List<AsyncOperation> islemler = new List<AsyncOperation>();

    public bool Hazir { get; private set; }

    // Yukleme
    void Awake()
    {
        int adet = SceneManager.sceneCountInBuildSettings;
        for (int i = 0; i < adet; i++)
        {
            string yol = SceneUtility.GetScenePathByBuildIndex(i);
            if (!yol.Contains(bolgeYolu) && !yol.EndsWith(canliYolu)) continue;
            if (Acik(yol)) continue;

            AsyncOperation islem = SceneManager.LoadSceneAsync(i, LoadSceneMode.Additive);
            if (islem != null) islemler.Add(islem);
        }

        Hazir = islemler.Count == 0;
    }

    void Update()
    {
        if (Hazir) return;

        foreach (AsyncOperation islem in islemler)
            if (!islem.isDone) return;

        Hazir = true;
    }

    // Sahne listesinde yol var mi; isLoaded'a bakilmaz (Play'e girerken Awake'te henuz false olabilir)
    static bool Acik(string yol)
    {
        int adet = SceneManager.sceneCount;
        for (int i = 0; i < adet; i++)
            if (SceneManager.GetSceneAt(i).path == yol) return true;
        return false;
    }
}
