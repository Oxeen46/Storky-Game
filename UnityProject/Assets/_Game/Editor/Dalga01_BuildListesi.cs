using UnityEditor;
using UnityEngine;

namespace Storky
{
    // Build sahne listesini FlightTest ve HumanIsland olarak ayarlar.
    public static class Dalga01_BuildListesi
    {
        // Sabitler
        private const string FlightTestYolu = "Assets/_Game/Scenes/FlightTest.unity";
        private const string HumanIslandYolu = "Assets/_Game/Scenes/HumanIsland.unity";

        // Menü girişi
        [MenuItem("Storky/Dalga 01/Build listesini ayarla")]
        public static void Ayarla()
        {
            // Sahne yollarını doğrula
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(FlightTestYolu) == null ||
                AssetDatabase.LoadAssetAtPath<SceneAsset>(HumanIslandYolu) == null)
            {
                Debug.LogError("[Dalga 01] Build listesi ayarlanamadı: sahne bulunamadı. Beklenen: " +
                               FlightTestYolu + " ve " + HumanIslandYolu);
                return;
            }

            // Listeyi yaz
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(FlightTestYolu, true),
                new EditorBuildSettingsScene(HumanIslandYolu, true)
            };

            Debug.Log("[Dalga 01] Build listesi ayarlandı: 0=" + FlightTestYolu + ", 1=" + HumanIslandYolu);
        }
    }
}
