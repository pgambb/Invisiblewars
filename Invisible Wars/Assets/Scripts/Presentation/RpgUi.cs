using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    internal static class RpgUi
    {
        public static readonly Color Leather = new Color32(34, 28, 25, 244);
        public static readonly Color Deep = new Color32(20, 17, 17, 248);
        public static readonly Color Gold = new Color32(199, 162, 99, 255);
        public static readonly Color Ivory = new Color32(245, 231, 207, 255);
        public static readonly Color Muted = new Color32(206, 187, 156, 255);
        public static readonly Color Health = new Color32(153, 81, 86, 255);
        public static readonly Color Faith = new Color32(92, 153, 142, 255);
        public static readonly Color Fear = new Color32(173, 136, 186, 255);
        private static Sprite grain;
        private static Sprite border;
        private static Sprite interruptBorder;
        private static readonly System.Collections.Generic.Dictionary<string, Sprite> icons = new();

        public static void Skin(Image image, Color tint)
        {
            grain ??= Plate(false);
            image.sprite = grain;
            image.type = Image.Type.Sliced;
            image.color = tint;
        }

        public static Image Frame(RectTransform panel, Color tint)
        {
            border ??= Plate(true);
            return AddFrame(panel, "Fine border", border, tint);
        }

        public static Image InterruptGlow(RectTransform panel)
        {
            interruptBorder ??= Plate(true, glow: true);
            var glow = AddFrame(panel, "Interrupt glow", interruptBorder, new Color32(126, 247, 218, 255));
            glow.rectTransform.offsetMin = new Vector2(-3f, -3f);
            glow.rectTransform.offsetMax = new Vector2(3f, 3f);
            glow.gameObject.SetActive(false);
            return glow;
        }

        private static Image AddFrame(RectTransform panel, string name, Sprite sprite, Color tint)
        {
            var frame = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            frame.transform.SetParent(panel, false);
            Place(frame.rectTransform, 0f, 0f, 1f, 1f);
            frame.sprite = sprite;
            frame.type = Image.Type.Sliced;
            frame.raycastTarget = false;
            frame.color = tint;
            return frame;
        }

        public static void StyleButton(Button button, bool primary = false)
        {
            Skin(button.image, primary ? new Color32(114, 76, 40, 255) : new Color32(65, 51, 40, 255));
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.22f, 1.20f, 1.12f);
            colors.selectedColor = new Color(1.16f, 1.11f, 1.02f);
            colors.pressedColor = new Color(0.77f, 0.73f, 0.66f);
            colors.disabledColor = new Color(0.59f, 0.56f, 0.53f, 0.88f);
            colors.fadeDuration = 0.10f;
            button.colors = colors;
            var feedback = button.GetComponent<RpgButtonFeedback>();
            if (feedback == null)
            {
                var rim = Frame((RectTransform)button.transform, new Color32(164, 124, 72, 140));
                feedback = button.gameObject.AddComponent<RpgButtonFeedback>();
                feedback.Initialize(rim);
            }
        }

        public static void Icon(Button button, string name)
        {
            var existing = button.transform.Find("Control icon");
            var icon = existing == null ? new GameObject("Control icon", typeof(RectTransform), typeof(Image)).GetComponent<Image>()
                : existing.GetComponent<Image>();
            icon.transform.SetParent(button.transform, false);
            bool native = button.GetComponent<BattleLayoutOwned>();
            if (!native)
            {
                icon.rectTransform.anchorMin = icon.rectTransform.anchorMax = new Vector2(0f, 0.5f);
                icon.rectTransform.anchoredPosition = new Vector2(14f, 0f);
                icon.rectTransform.sizeDelta = new Vector2(12f, 12f);
            }
            icon.sprite = GetIcon(name);
            icon.color = Gold;
            icon.raycastTarget = false;
            if (native)
            {
                var size = icon.GetComponent<LayoutElement>() ?? icon.gameObject.AddComponent<LayoutElement>();
                size.ignoreLayout = false;
                size.minWidth = size.preferredWidth = size.minHeight = size.preferredHeight = 24;
                size.flexibleWidth = size.flexibleHeight = 0;
                icon.preserveAspect = true;
                icon.transform.SetAsFirstSibling();
                return;
            }
            var label = button.GetComponentInChildren<TMP_Text>(true);
            label.rectTransform.offsetMin = new Vector2(24f, 2f);
            label.rectTransform.offsetMax = new Vector2(-5f, -2f);
        }

        private static Sprite GetIcon(string name)
        {
            if (icons.TryGetValue(name, out var icon))
                return icon;
            const int size = 13;
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    bool mark = name switch
                    {
                        "profile" => (x-6)*(x-6)+(y-9)*(y-9)<=5 || y>=1 && y<=5 && Mathf.Abs(x-6)<=Mathf.Min(5,8-y),
                        "satchel" => y>=10 && y<=11 && Mathf.Abs(x-6)<=2 || y==8 && Mathf.Abs(x-6)<=1 ||
                            y>=1 && y<=7 && Mathf.Abs(x-6)<=Mathf.Min(9-y,y+2),
                        "dismiss" => x>=2 && x<=10 && (Mathf.Abs(x-y)<=1 || Mathf.Abs(12-x-y)<=1),
                        "swords" => y>=1 && y<=11 && (Mathf.Abs(x-y)<=1 || Mathf.Abs(12-x-y)<=1 ||
                            y>=2 && y<=5 && (x+y==7 || x-y==5)),
                        "die" => (((x is 1 or 11) && y >= 2 && y <= 10) || ((y is 1 or 11) && x >= 2 && x <= 10)) ||
                            ((x is 4 or 8) && (y is 4 or 8)) || (x == 6 && y == 6),
                        "pouch" => (y == 11 && x >= 4 && x <= 8) ||
                            (y >= 2 && y <= 8 && (x == 2 || x == 10 || y == 2 || y == 8)) ||
                            (x >= 5 && x <= 7 && y is 5 or 6),
                        "ward" => (y == 10 && x >= 2 && x <= 10) || (y >= 5 && y <= 10 && (x is 2 or 10)) ||
                            (y >= 1 && y <= 5 && Mathf.Abs(x - 6) == y - 1) || (x == 6 && y is 5 or 6 or 7 or 8),
                        "strike" => (x >= 4 && x <= 10 && y >= 4 && y <= 10 && Mathf.Abs(x - y) <= 1) ||
                            (x >= 2 && x <= 6 && y >= 2 && y <= 6 && (x + y == 8 || x == y)),
                        "faith" => Mathf.Abs(x - 6) + Mathf.Abs(y - 6) == 5 || x == 6 && y == 6,
                        _ => CombatIcons.Pixel(name, x, y)
                    };
                    t.SetPixel(x, y, mark ? Color.white : Color.clear);
                }
            t.Apply(false, true);
            icon = Sprite.Create(t, new Rect(0f, 0f, size, size), Vector2.one * 0.5f);
            icons.Add(name, icon);
            return icon;
        }

        private static Sprite Plate(bool outline, bool glow = false)
        {
            const int size = 48;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = outline ? "Antique fine frame" : "Charcoal grain",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    int h = Mathf.Min(x, size - 1 - x);
                    int v = Mathf.Min(y, size - 1 - y);
                    bool clipped = h + v < 4;
                    if (outline)
                    {
                        float alpha = !clipped && (Mathf.Min(h, v) == 1 || h + v == 4) ? 0.88f : 0f;
                        if (glow)
                        {
                            float edge = Mathf.Min(Mathf.Min(h, v), (h + v - 4f) * 0.65f);
                            float distance = Mathf.Abs(edge - 3f);
                            alpha = distance < 0.85f ? 1f : Mathf.Max(0f, 0.42f - distance * 0.095f);
                        }
                        texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                    }
                    else
                    {
                        float shade = 0.91f + ((x * 67 + y * 109 + x * y * 7) % 19) * 0.004f;
                        texture.SetPixel(x, y, new Color(shade, shade, shade, clipped ? 0f : 1f));
                    }
                }
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * 0.5f, 100f, 0,
                SpriteMeshType.FullRect, new Vector4(7, 7, 7, 7));
        }

        public static void Place(RectTransform rect, float left, float bottom, float right, float top)
        {
            if (rect.GetComponent<BattleLayoutOwned>()) return;
            rect.anchorMin = new Vector2(left, bottom);
            rect.anchorMax = new Vector2(right, top);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
    }

    internal sealed class RpgButtonFeedback : MonoBehaviour, ISelectHandler, IDeselectHandler,
        IPointerEnterHandler, IPointerExitHandler
    {
        private Image rim;
        private TMP_Text details;
        private string description;
        private string fallback;
        private bool focused;
        private bool hovering;
        public bool Hovered => hovering;

        public void Initialize(Image image) => rim = image;

        public void Describe(TMP_Text target, string content, string defaultContent)
        {
            details = target;
            description = content;
            fallback = defaultContent;
            if (focused || hovering)
                Render();
        }

        private void Render()
        {
            rim.color = focused ? new Color32(250, 217, 143, 255)
                : hovering ? new Color32(224, 181, 109, 235) : new Color32(164, 124, 72, 140);
            if (details != null)
                details.text = focused || hovering ? description : fallback;
        }

        public void OnSelect(BaseEventData data) { focused = true; Render(); }
        public void OnDeselect(BaseEventData data) { focused = false; Render(); }
        public void OnPointerEnter(PointerEventData data) { hovering = true; Render(); }
        public void OnPointerExit(PointerEventData data) { hovering = false; Render(); }
        private void OnDisable() { focused = hovering = false; }
    }
}
