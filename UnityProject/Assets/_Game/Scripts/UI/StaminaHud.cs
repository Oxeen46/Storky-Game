using System.Collections;
using Storky.Player;
using UnityEngine;
using UnityEngine.UIElements;

namespace Storky.UI
{
    /// <summary>
    /// Ekranın altında ortada stamina halkası. UIDocument ve PanelSettings koddan kurulur.
    /// Havadayken görünür, yerde ve doluyken soluk, %25 altında yanıp söner.
    /// </summary>
    public sealed class StaminaHud : MonoBehaviour
    {
        // Ayarlar
        [SerializeField] private StorkController controller;
        [SerializeField] private float ringSize = 84f;
        [SerializeField] private float ringThickness = 7f;
        [SerializeField] private float bottomMargin = 56f;
        [SerializeField] private float groundedFullOpacity = 0.18f;
        [SerializeField] private float blinkRate = 5f;
        [SerializeField] private float fadeSpeed = 6f;

        // Renkler
        private static readonly Color TrackColor = new Color(1f, 1f, 1f, 0.18f);
        private static readonly Color FillColor = new Color(0.55f, 0.9f, 0.55f, 1f);
        private static readonly Color LowColor = new Color(1f, 0.4f, 0.3f, 1f);

        // Arayüz
        private UIDocument document;
        private VisualElement ring;

        // Durum
        private float fraction = 1f;
        private bool low;
        private float opacity;
        private bool built;

        // Yaşam döngüsü
        private IEnumerator Start()
        {
            if (controller == null) controller = FindFirstObjectByType<StorkController>();

            // UIDocument bir kare sonra kök öğesini verir
            GameObject host = new GameObject("StaminaHudDocument");
            host.transform.SetParent(transform, false);
            host.SetActive(false);
            document = host.AddComponent<UIDocument>();
            PanelSettings panel = ScriptableObject.CreateInstance<PanelSettings>();
            panel.themeStyleSheet = Resources.Load<ThemeStyleSheet>("StorkyHudTheme");
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(1920, 1080);
            panel.sortingOrder = 50f;
            document.panelSettings = panel;
            host.SetActive(true);
            yield return null;

            Build(document.rootVisualElement);
        }

        private void OnDestroy()
        {
            if (document != null && document.panelSettings != null) Destroy(document.panelSettings);
        }

        private void Update()
        {
            if (!built) return;
            if (controller == null || controller.Stamina == null) return;

            // Durum
            StaminaModel stamina = controller.Stamina;
            float newFraction = stamina.Fraction;
            low = stamina.IsLow;

            // Hedef görünürlük
            bool full = newFraction >= 0.999f;
            float target = 1f;
            if (!controller.IsFlying && full) target = groundedFullOpacity;
            if (low) target *= 0.55f + 0.45f * Mathf.Sign(Mathf.Sin(Time.unscaledTime * blinkRate * Mathf.PI));

            opacity = Mathf.MoveTowards(opacity, target, fadeSpeed * Time.unscaledDeltaTime);
            ring.style.opacity = opacity;

            if (!Mathf.Approximately(newFraction, fraction))
            {
                fraction = newFraction;
                ring.MarkDirtyRepaint();
            }
        }

        // Kurulum
        private void Build(VisualElement root)
        {
            root.pickingMode = PickingMode.Ignore;
            root.style.flexGrow = 1f;
            root.style.alignItems = Align.Center;
            root.style.justifyContent = Justify.FlexEnd;

            ring = new VisualElement { name = "stamina-ring", pickingMode = PickingMode.Ignore };
            ring.style.width = ringSize;
            ring.style.height = ringSize;
            ring.style.marginBottom = bottomMargin;
            ring.style.opacity = 0f;
            ring.generateVisualContent += DrawRing;
            root.Add(ring);
            built = true;
        }

        // Çizim: iz halkası ve dolu yay (tepeden saat yönünde)
        private void DrawRing(MeshGenerationContext context)
        {
            Painter2D painter = context.painter2D;
            Rect rect = ring.contentRect;
            Vector2 center = rect.center;
            float radius = Mathf.Min(rect.width, rect.height) * 0.5f - ringThickness;
            if (radius <= 0f) return;

            painter.lineWidth = ringThickness;
            painter.lineCap = LineCap.Round;

            painter.strokeColor = TrackColor;
            painter.BeginPath();
            painter.Arc(center, radius, new Angle(0f, AngleUnit.Degree), new Angle(360f, AngleUnit.Degree));
            painter.Stroke();

            if (fraction <= 0.001f) return;
            painter.strokeColor = low ? LowColor : FillColor;
            painter.BeginPath();
            painter.Arc(center, radius, new Angle(-90f, AngleUnit.Degree), new Angle(-90f + 360f * Mathf.Clamp01(fraction), AngleUnit.Degree));
            painter.Stroke();
        }
    }
}
