using System.Collections;
using UnityEngine;

namespace Storky.World
{
    /// <summary>
    /// Ekran karartma. Storky.Runtime asmdef'i uGUI'ye referans vermediği için
    /// siyah doku OnGUI ile en üst sırada çizilir (Canvas yerine; davranış aynı).
    /// </summary>
    public class ScreenFader : MonoBehaviour
    {
        // Ayarlar

        [SerializeField] private float fadeDuration = 0.5f;

        // Durum

        private Texture2D black;
        private float alpha;

        public static ScreenFader Instance { get; private set; }
        public float Alpha => alpha;

        // Yaşam döngüsü

        private void Awake()
        {
            Instance = this;
            black = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            black.SetPixel(0, 0, Color.black);
            black.Apply();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (black != null) Destroy(black);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Instance = null;
        }

        // Çizim

        private void OnGUI()
        {
            if (alpha <= 0.001f) return;

            Color previous = GUI.color;
            GUI.depth = -1000;
            GUI.color = new Color(1f, 1f, 1f, alpha);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), black);
            GUI.color = previous;
        }

        // Geçişler

        public IEnumerator FadeOut()
        {
            yield return Fade(1f);
        }

        public IEnumerator FadeIn()
        {
            yield return Fade(0f);
        }

        private IEnumerator Fade(float target)
        {
            float start = alpha;
            float duration = Mathf.Max(0.0001f, fadeDuration);
            float t = 0f;

            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                alpha = Mathf.Lerp(start, target, Mathf.Clamp01(t / duration));
                yield return null;
            }

            alpha = target;
        }
    }
}
