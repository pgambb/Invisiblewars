using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    internal sealed class FearLockPulse : MonoBehaviour
    {
        private Image padlock;
        private bool locked, stationary;
        private float age;
        internal void Initialize(Image icon) => padlock = icon;
        internal void Set(bool active, bool reduced)
        {
            if (locked != active) age = 0;
            locked = active;
            stationary = reduced;
            if (!active) padlock.color = Color.white;
        }
        private void Update()
        {
            if (!locked) return;
            age += Time.unscaledDeltaTime;
            float glow = stationary ? .7f : .35f + .65f*Mathf.Abs(Mathf.Cos(age*7));
            padlock.color = age < .8f ? Color.Lerp(Color.white,new Color(.87f,.50f,1),glow) : Color.white;
        }
    }

    internal sealed class DifficultyLockArt : MonoBehaviour
    {
        private static Sprite chainSprite;
        private static Sprite padlockSprite;
        private TMP_Text heading;
        private TMP_Text reason;
        private GameObject overlay;

        public void Initialize(Button card, TMP_Text reasonLabel)
        {
            heading = card.GetComponentInChildren<TMP_Text>(true);
            reason = reasonLabel;
            overlay = CreateOverlay(card.transform);
            SetLocked(false);
        }

        internal static GameObject CreateOverlay(Transform parent)
        {
            chainSprite ??= CreateChain();
            padlockSprite ??= CreatePadlock();

            var plate = new GameObject("Difficulty chains and padlock", typeof(RectTransform)).GetComponent<RectTransform>();
            plate.SetParent(parent, false);
            RpgUi.Place(plate, 0.05f, 0.31f, 0.95f, 0.69f);

            AddChain(plate, 0.55f, 3.5f, new Color32(180, 168, 147, 255));
            AddChain(plate, 0.44f, -3.5f, new Color32(144, 140, 132, 255));
            var lockImage = MakeImage("Padlock", plate, padlockSprite);
            lockImage.rectTransform.anchorMin = lockImage.rectTransform.anchorMax = new Vector2(0.5f, 0.56f);
            lockImage.rectTransform.anchoredPosition = Vector2.zero;
            lockImage.rectTransform.sizeDelta = new Vector2(21f, 24f);

            plate.gameObject.AddComponent<FearLockPulse>().Initialize(lockImage);
            return plate.gameObject;
        }

        public void SetLocked(bool locked, string explanation = null, bool reduced = false)
        {
            overlay.SetActive(locked);
            overlay.GetComponent<FearLockPulse>().Set(locked, reduced);
            reason.gameObject.SetActive(locked);
            if (locked)
                reason.text = explanation;

            if (locked)
                RpgUi.Place(heading.rectTransform, 0.03f, 0.69f, 0.97f, 0.97f);
            else
                RpgUi.Place(heading.rectTransform, 0.04f, 0.02f, 0.96f, 0.98f);
            heading.fontSizeMax = locked ? 16f : 20f;
        }

        private static void AddChain(RectTransform parent, float height, float tilt, Color tint)
        {
            var chain = MakeImage("Steel chain", parent, chainSprite);
            chain.type = Image.Type.Tiled;
            chain.color = tint;
            chain.rectTransform.anchorMin = new Vector2(0.02f, height);
            chain.rectTransform.anchorMax = new Vector2(0.98f, height);
            chain.rectTransform.sizeDelta = new Vector2(0f, 9f);
            chain.rectTransform.localRotation = Quaternion.Euler(0f, 0f, tilt);
        }

        private static Image MakeImage(string name, Transform parent, Sprite sprite)
        {
            var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(parent, false);
            image.sprite = sprite;
            image.raycastTarget = false;
            return image;
        }

        private static Sprite CreateChain()
        {
            return Paint("Linked steel", 24, 9, (x, y) =>
            {
                Color32 result = default;
                for (int link = -1; link <= 2; link++)
                {
                    float dx = (x - (6f + link * 12f)) / 7f;
                    float dy = (y - 4f) / (link % 2 == 0 ? 3.9f : 2.6f);
                    float radius = dx * dx + dy * dy;
                    if (radius > 1.14f || radius < 0.34f)
                        continue;
                    result = radius > 0.87f || radius < 0.48f
                        ? new Color32(33, 27, 24, 255)
                        : y >= 4 ? new Color32(229, 216, 189, 255) : new Color32(121, 107, 92, 255);
                }
                return result;
            });
        }

        private static Sprite CreatePadlock()
        {
            return Paint("Brass padlock", 21, 24, (x, y) =>
            {
                bool body = x >= 2 && x <= 18 && y >= 2 && y <= 13 &&
                    ((x > 2 && x < 18) || (y > 2 && y < 13));
                if (body)
                {
                    if (x is 2 or 18 || y == 2)
                        return new Color32(48, 30, 22, 255);
                    if (x >= 9 && x <= 11 && (y == 9 || y == 6) || x == 10 && y is 7 or 8)
                        return new Color32(46, 29, 22, 255);
                    if (y is 12 or 13 || x == 3)
                        return new Color32(245, 196, 118, 255);
                    return y >= 6 ? new Color32(178, 115, 53, 255) : new Color32(122, 73, 42, 255);
                }

                float dx = x - 10f;
                float dy = Mathf.Max(0f, y - 15f);
                float radius = dx * dx + dy * dy;
                if (y >= 13 && radius >= 12 && radius <= 60)
                    return radius > 48 || radius < 20 ? new Color32(48, 36, 29, 255)
                        : y >= 17 ? new Color32(236, 193, 124, 255) : new Color32(160, 112, 68, 255);
                return default;
            });
        }

        private static Sprite Paint(string name, int width, int height, System.Func<int, int, Color32> paint)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = name, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    texture.SetPixel(x, y, paint(x, y));
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, width, height), Vector2.one * 0.5f,
                100f, 0, SpriteMeshType.FullRect);
        }
    }
}
