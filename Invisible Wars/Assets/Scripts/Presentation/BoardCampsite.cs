using System;
using System.Collections;
using UnityEngine;

namespace InvisibleWars
{
    internal sealed class BoardCampsite : MonoBehaviour
    {
        private const float SetupSeconds = 0.64f;
        private const float PackSeconds = 0.52f;
        private const int Size = 40;
        private Transform site;
        private SpriteRenderer pegs;
        private SpriteRenderer canvas;
        private SpriteRenderer fire;

        private Transform altar;
        private Sprite stoneSprite;
        private Texture2D stoneTexture;

        public void ClearAltar()
        {
            if (altar != null) Destroy(altar.gameObject);
            altar = null;
        }

        public Vector3 AltarPosition => altar.position;
        private readonly Vector3[] stackedStones = new Vector3[4];

        public void ScatterStones(float progress, float direction, bool reduced)
        {
            if (altar == null) return;
            for (int i = 0; i < altar.childCount; i++)
            {
                var stone = altar.GetChild(i);
                if (reduced)
                {
                    stone.gameObject.SetActive(progress < .5f);
                    continue;
                }
                float t = Mathf.SmoothStep(0f, 1f, progress);
                float hop = Mathf.Sin(t * Mathf.PI) * (.10f + .055f * i);
                stone.localPosition = stackedStones[i] + new Vector3(direction * (.15f + .16f * i) * t,
                    hop - (stackedStones[i].y + .08f) * t, 0);
                stone.localRotation = Quaternion.Euler(0,0, direction * (i % 2 == 0 ? 1 : -1) * (22 + i * 21) * t);
            }
        }

        private Sprite StoneSprite()
        {
            if (stoneSprite != null) return stoneSprite;
            stoneTexture = new Texture2D(32, 18, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            for (int y = 0; y < 18; y++)
                for (int x = 0; x < 32; x++)
                {
                    float dx = (x - 15.5f) / 15f, dy = (y - 8f) / 8f;
                    float radius = dx * dx + dy * dy + .07f * Mathf.Sin(x + y * .4f);
                    Color32 color = radius > 1 ? new Color32(0,0,0,0)
                        : radius > .82f || y < 4 ? new Color32(77,64,56,255)
                        : y > 10 && x < 23 ? new Color32(221,201,164,255)
                        : new Color32(162,143,119,255);
                    stoneTexture.SetPixel(x, y, color);
                }
            stoneTexture.Apply(false, true);
            stoneSprite = Sprite.Create(stoneTexture, new Rect(0,0,32,18), new Vector2(.5f,.5f), 64f);
            return stoneSprite;
        }

        public IEnumerator PlaceAltarStone(Transform builder, int stage, bool reduced, Func<bool> paused)
        {
            if (altar == null)
            {
                altar = new GameObject("Field altar").transform;
                altar.SetParent(transform, false);
                altar.position = builder.position + new Vector3(.48f, -.12f, 0);
            }
            if (stage==4 && altar.childCount>=4) yield break;
            var stone = new GameObject("Altar stone " + stage).AddComponent<SpriteRenderer>();
            stone.sprite = StoneSprite();
            stone.sortingOrder = 10 + stage;
            stone.transform.SetParent(altar, false);
            Vector3 end = stage switch {
                1 => new Vector3(-.18f,0,0), 2 => new Vector3(.18f,0,0),
                3 => new Vector3(0,.15f,0), _ => new Vector3(0,.30f,0) };
            stackedStones[stage - 1] = end;
            if (stage == 4) stone.transform.localScale = new Vector3(1.24f,.72f,1);
            Vector3 start = builder.position - altar.position + Vector3.up * .23f;
            Vector3 origin = builder.position;
            if (!reduced)
                for (float t = 0; t < 1; t += paused() ? 0 : Time.unscaledDeltaTime / .65f)
                {
                    float arc = Mathf.Sin(Mathf.PI * t);
                    builder.position = origin + new Vector3(.10f,-.045f,0) * arc;
                    stone.transform.localPosition = Vector3.Lerp(start,end,Mathf.SmoothStep(0,1,t)) + Vector3.up * (.17f * arc);
                    yield return null;
                }
            builder.position = origin;
            stone.transform.localPosition = end;
            if (stage==4)
            {
                for (int i=0;i<3;i++) altar.GetChild(i).gameObject.SetActive(false);
                stone.sprite=BoardPrototypeController.SiegeFrame(3,0);
                stone.transform.localScale=Vector3.one*1.12f;
            }
        }

        public void PlaceBeside(Vector3 hero, Camera camera)
        {
            if (site == null)
            {
                site = new GameObject("Field Campsite").transform;
                site.SetParent(transform, false);
                pegs = CreateLayer("Tent frame", TentFramePixel, 8);
                canvas = CreateLayer("Tent canvas", TentPixel, 9);
                fire = CreateLayer("Campfire", FirePixel, 10);
            }

            var viewport = camera.WorldToViewportPoint(hero);
            float horizontal = viewport.x < 0.50f ? 0.68f : -0.68f;
            float vertical = viewport.y > 0.80f ? -0.10f : 0.16f;
            site.position = hero + new Vector3(horizontal, vertical, 0f);
            site.localScale = Vector3.one;
        }

        public IEnumerator Animate(bool raising, Func<bool> paused)
        {
            site.gameObject.SetActive(true);
            float duration = raising ? SetupSeconds : PackSeconds;
            for (float elapsed = 0f; elapsed < duration; elapsed += paused() ? 0f : Time.unscaledDeltaTime)
            {
                float progress = Mathf.Clamp01(elapsed / duration);
                SetPose(raising ? progress : 1f - progress);
                yield return null;
            }
            SetPose(raising ? 1f : 0f);
            site.gameObject.SetActive(raising);
        }

        private void SetPose(float progress)
        {
            float frame = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(progress / 0.62f));
            float cloth = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.16f, 0.88f, progress));
            float glow = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.66f, 1f, progress));
            pegs.enabled = frame > 0f;
            pegs.transform.localScale = new Vector3(1f, frame, 1f);
            canvas.enabled = cloth > 0f;
            canvas.transform.localScale = new Vector3(Mathf.Lerp(0.28f, 1f, cloth), cloth, 1f);
            fire.enabled = glow > 0f;
            fire.transform.localScale = new Vector3(glow, glow, 1f);
            fire.color = new Color(1f, 1f, 1f, glow);
        }

        private SpriteRenderer CreateLayer(string label, Func<int, int, Color32> pixel, int sortingOrder)
        {
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                    texture.SetPixel(x, y, pixel(x, y));
            texture.Apply(false, true);
            var layer = new GameObject(label).AddComponent<SpriteRenderer>();
            layer.transform.SetParent(site, false);
            layer.sprite = Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(0.40f, 0.24f), 32f);
            layer.sortingOrder = sortingOrder;
            return layer;
        }

        private static Color32 TentFramePixel(int x, int y)
        {
            if (y is >= 8 and <= 10 && x is >= 2 and <= 29)
                return new Color32(48, 34, 31, 220);
            if ((x == 16 && y is >= 10 and <= 29) ||
                (y is >= 11 and <= 29 && Mathf.Abs(Mathf.Abs(x - 16) * 1.32f + y - 29f) < 1f))
                return new Color32(151, 109, 70, 255);
            return Color.clear;
        }

        private static Color32 TentPixel(int x, int y)
        {
            float slope = Mathf.Abs(x - 16) * 1.35f;
            if (y < 11 || y + slope > 30f)
                return Color.clear;
            if (y <= 12 || y + slope > 28.5f)
                return new Color32(64, 49, 37, 255);
            if (y < 21 && Mathf.Abs(x - 16) < (22 - y) * 0.40f)
                return new Color32(38, 34, 33, 255);
            int fiber = (x * 7 + y * 13) % 5 == 0 ? 13 : 0;
            return x < 16
                ? new Color32((byte)(204 + fiber), (byte)(172 + fiber), (byte)(115 + fiber), 255)
                : new Color32((byte)(154 + fiber), (byte)(123 + fiber), (byte)(81 + fiber), 255);
        }

        private static Color32 FirePixel(int x, int y)
        {
            int distance = Mathf.Abs(x - 34);
            if ((y is 9 or 10) && distance <= 5)
                return new Color32(92, 60, 39, 255);
            if (y is < 11 or > 20 || distance * 2 + y > 21 || (x < 34 && y > 17))
                return Color.clear;
            return y <= 15 && distance <= 2 ? new Color32(255, 224, 118, 255) :
                new Color32(244, 124, 52, 255);
        }

        private void OnDestroy()
        {
            if (stoneSprite != null) Destroy(stoneSprite);
            if (stoneTexture != null) Destroy(stoneTexture);
            if (site == null) return;
            foreach (var layer in site.GetComponentsInChildren<SpriteRenderer>(true))
            {
                Destroy(layer.sprite.texture);
                Destroy(layer.sprite);
            }
        }
    }
}
