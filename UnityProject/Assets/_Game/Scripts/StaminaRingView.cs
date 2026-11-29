using UnityEngine;
using UnityEngine.UIElements;

namespace Storky
{
    // Karakterin yanındaki dayanıklılık halkası
    public sealed class StaminaRingView
    {
        // Bağlantılar ve durum
        readonly StorkPrototype p;
        readonly StorkMotor motor;
        readonly VisualElement staminaRing;
        readonly PanelSettings panelSettings;
        readonly Renderer[] characterRenderers;
        float displayedStamina = 1f;
        Vector2 staminaRingPosition;
        bool hasStaminaRingPosition;

        public VisualElement Parent => staminaRing.parent;
        public bool Visible { get => staminaRing.visible; set => staminaRing.visible = value; }

        // Oluşturma
        public StaminaRingView(StorkPrototype owner, StorkMotor playerMotor)
        {
            p = owner; motor = playerMotor;
            characterRenderers = p.GetComponentsInChildren<Renderer>(true);
            var hud = new GameObject("Stamina HUD");
            hud.transform.SetParent(p.transform, false);
            panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
            panelSettings.themeStyleSheet = Resources.Load<ThemeStyleSheet>("StorkyHudTheme");
            var document = hud.AddComponent<UIDocument>();
            document.panelSettings = panelSettings;
            var root = document.rootVisualElement;
            root.pickingMode = PickingMode.Ignore;
            staminaRing = new VisualElement { name = "stamina-ring", pickingMode = PickingMode.Ignore };
            staminaRing.style.position = Position.Absolute;
            staminaRing.generateVisualContent += DrawStaminaRing;
            root.Add(staminaRing);
        }

        public void Destroy() { Object.Destroy(panelSettings); }

        // Kare sonu güncellemesi
        public void UpdateStaminaRing()
        {
            Camera followCamera = p.followCamera;
            Vector3 point = followCamera.WorldToScreenPoint(p.VisualBodyCenter);
            float scale = Mathf.Clamp(Screen.height / 900f, .7f, 1.5f);
            float size = 34f * scale;
            float left = point.x, right = point.x, top = point.y, bottom = point.y;
            foreach (var mesh in characterRenderers)
            {
                if (!mesh || !mesh.enabled || !mesh.gameObject.activeInHierarchy) continue;
                Bounds bounds = mesh.bounds;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 corner = new Vector3((i & 1) == 0 ? bounds.min.x : bounds.max.x,
                        (i & 2) == 0 ? bounds.min.y : bounds.max.y,
                        (i & 4) == 0 ? bounds.min.z : bounds.max.z);
                    Vector3 screen = followCamera.WorldToScreenPoint(corner);
                    if (screen.z <= 0) continue;
                    left = Mathf.Min(left, screen.x);
                    right = Mathf.Max(right, screen.x);
                    top = Mathf.Max(top, screen.y);
                    bottom = Mathf.Min(bottom, screen.y);
                }
            }
            float gap = 9f * scale;
            Rect silhouette = Rect.MinMaxRect(left - gap, Screen.height - top - gap,
                right + gap, Screen.height - bottom + gap);
            float maxX = Screen.width - size - gap;
            float maxY = Screen.height - size - gap;
            Vector2 bodyPoint = new Vector2(point.x, Screen.height - point.y);
            float preferredY = bodyPoint.y - size * 1.55f;
            Vector2 target = new Vector2(Mathf.Clamp(bodyPoint.x - size * 1.65f, gap, maxX),
                Mathf.Clamp(preferredY, gap, maxY));
            if (RingOverlaps(target, size, silhouette))
            {
                target.y = silhouette.yMin - size;
                if (target.y < gap)
                {
                    target = new Vector2(silhouette.xMax, Mathf.Clamp(preferredY, gap, maxY));
                    if (target.x > maxX) target.x = silhouette.xMin - size;
                    if (target.x < gap)
                        target = new Vector2(Mathf.Clamp(bodyPoint.x - size / 2, gap, maxX), silhouette.yMax);
                }
            }
            bool fits = point.z > 0 && FitsScreen(target, gap, maxX, maxY);
            staminaRing.style.display = fits ? DisplayStyle.Flex : DisplayStyle.None;
            if (fits)
            {
                float blend = 1f - Mathf.Exp(-18f * Time.deltaTime);
                Vector2 next = Vector2.Lerp(staminaRingPosition, target, blend);
                // A fast roll can put a wing in the interpolation path.
                if (!hasStaminaRingPosition || RingOverlaps(next, size, silhouette) ||
                    !FitsScreen(next, gap, maxX, maxY))
                    next = target;
                staminaRingPosition = next;
                staminaRing.style.left = next.x;
                staminaRing.style.top = next.y;
            }
            hasStaminaRingPosition = fits;
            staminaRing.style.width = size;
            staminaRing.style.height = size;
            float fraction = p.staminaCapacity > 0 ? Mathf.Clamp01(motor.stamina / p.staminaCapacity) : 0;
            if (fraction != displayedStamina || motor.warningTime > 0)
            {
                displayedStamina = Mathf.MoveTowards(displayedStamina, fraction, Time.deltaTime * .42f);
                motor.warningTime = Mathf.Max(0, motor.warningTime - Time.deltaTime);
                staminaRing.MarkDirtyRepaint();
            }
        }

        // Çakışma yardımcıları
        static bool RingOverlaps(Vector2 position, float size, Rect silhouette)
        {
            return new Rect(position.x, position.y, size, size).Overlaps(silhouette);
        }

        static bool FitsScreen(Vector2 position, float min, float maxX, float maxY)
        {
            return position.x >= min && position.x <= maxX &&
                   position.y >= min && position.y <= maxY;
        }

        // Çizim
        void DrawStaminaRing(MeshGenerationContext context)
        {
            var painter = context.painter2D;
            float size = staminaRing.contentRect.width;
            Vector2 center = Vector2.one * (size * .5f);
            float radius = size * .38f;
            float stamina = motor.stamina, flapCost = p.flapCost, warningTime = motor.warningTime;
            bool exhausted = stamina < flapCost;
            float flash = warningTime > 0 ? .5f + .5f * Mathf.Cos((.48f - warningTime) * Mathf.PI * 8f) : 0;
            painter.lineWidth = size * .21f;
            painter.strokeColor = exhausted
                ? Color.Lerp(new Color(.45f, .07f, .09f), new Color(1f, .32f, .26f), flash)
                : new Color(.07f, .13f, .13f, .94f);
            painter.BeginPath();
            painter.Arc(center, radius, -90, 270);
            painter.Stroke();
            if (displayedStamina <= 0) return;
            painter.lineCap = LineCap.Round;
            painter.lineWidth = size * .135f;
            painter.strokeColor = exhausted ? new Color(1f, .25f, .20f)
                : stamina < 2f * flapCost ? new Color(1f, .65f, .19f) : new Color(.49f, .96f, .49f);
            painter.BeginPath();
            painter.Arc(center, radius, -90, -90 + 360 * displayedStamina);
            painter.Stroke();
        }
    }
}
