using UnityEngine;

namespace InvisibleWars
{
    internal sealed class BoardPathTiles : MonoBehaviour
    {
        private const int TextureSize = 128;
        private Texture2D outline;
        private Sprite tileSprite;

        public void Initialize(Transform[] spaces, BoardChapter chapter)
        {
            outline = CreateOutline();
            tileSprite = Sprite.Create(outline, new Rect(0, 0, TextureSize, TextureSize),
                new Vector2(0.5f, 0.5f), TextureSize);

            var radii = new float[spaces.Length];
            for (int i = 0; i < spaces.Length; i++)
            {
                Transform space = spaces[i];
                var marker = space.GetComponent<SpriteRenderer>();
                if (marker != null)
                    marker.enabled = false;
                var edge = space.parent.Find(space.name + " Edge");
                if (edge != null)
                    edge.gameObject.SetActive(false);

                float clearance = float.PositiveInfinity;
                for (int other = 0; other < spaces.Length; other++)
                {
                    if (i != other)
                        clearance = Mathf.Min(clearance, Vector2.Distance(space.localPosition, spaces[other].localPosition));
                }
                radii[i] = Mathf.Min(0.40f, clearance * 0.51f);
                var tile = new GameObject(space.name + " Path Hex", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
                tile.transform.SetParent(space.parent, false);
                tile.transform.localPosition = space.localPosition;
                tile.transform.localScale = Vector3.one * (radii[i] * 2f);
                tile.sprite = tileSprite;
                tile.sortingOrder = 2;
            }

            for (int i = 0; i < spaces.Length; i++)
            {
                foreach (var exit in BoardRun.Exits((BoardSpace)i, chapter))
                {
                    int destination = (int)exit;
                    string name = $"{spaces[i].name} to {spaces[destination].name}";
                    var center = spaces[i].parent.Find(name);
                    if (center != null)
                        center.gameObject.SetActive(false);
                    var edge = spaces[i].parent.Find(name + " edge");
                    if (edge == null || !edge.TryGetComponent(out SpriteRenderer link))
                        continue;

                    Vector3 start = spaces[i].localPosition;
                    Vector3 end = spaces[destination].localPosition;
                    Vector3 direction = (end - start).normalized;
                    Vector3 visibleStart = start + direction * radii[i] * 0.87f;
                    Vector3 visibleEnd = end - direction * radii[destination] * 0.87f;
                    edge.localPosition = (visibleStart + visibleEnd) * 0.5f;
                    edge.localScale = new Vector3(Mathf.Max(0f, Vector3.Dot(visibleEnd - visibleStart, direction)), 0.034f, 1f);
                    link.color = new Color32(24, 23, 20, 178);
                }
            }
        }

        private static Texture2D CreateOutline()
        {
            var texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false)
            {
                name = "Terrain Path Hex",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[TextureSize * TextureSize];
            const float radius = 0.48f;
            const float slope = 0.8660254f;
            for (int y = 0; y < TextureSize; y++)
            {
                float py = Mathf.Abs((y + 0.5f) / TextureSize - 0.5f);
                for (int x = 0; x < TextureSize; x++)
                {
                    float px = Mathf.Abs((x + 0.5f) / TextureSize - 0.5f);
                    float inside = radius * slope - Mathf.Max(py, slope * px + 0.5f * py);
                    float outer = Mathf.SmoothStep(0f, 1f, (inside + 0.006f) / 0.013f);
                    float inner = Mathf.SmoothStep(0f, 1f, (inside - 0.034f) / 0.014f);
                    byte alpha = (byte)Mathf.RoundToInt(255 * outer * (1f - inner));
                    pixels[y * TextureSize + x] = new Color32(20, 18, 15, alpha);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private void OnDestroy()
        {
            Destroy(tileSprite);
            Destroy(outline);
        }
    }
}
