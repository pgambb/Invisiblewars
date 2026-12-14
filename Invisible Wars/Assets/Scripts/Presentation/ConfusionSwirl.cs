using UnityEngine;

namespace InvisibleWars
{
    internal static class ConfusionSwirl
    {
        internal const int SparkCount = 9;

        internal static (Vector2 Offset, float Scale, Color Tint) Sample(int spark, float phase)
        {
            int tail = spark % 3;
            float angle = phase + (spark / 3) * (Mathf.PI * 2f / 3f) - tail * .23f;
            float depth = (Mathf.Sin(angle) + 1f) * .5f;
            var tint = Color.Lerp(new Color32(192, 144, 255, 255), new Color32(255, 223, 141, 255), depth);
            tint.a = (1f - tail * .31f) * (.66f + .34f * depth);
            return (new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)), (1f - tail * .24f) * (.80f + .20f * depth), tint);
        }

        internal static Texture2D CreateStar()
        {
            const int size = 24;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "Confusion spark", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float a = Mathf.Abs((x + .5f) / (size / 2f) - 1f);
                    float b = Mathf.Abs((y + .5f) / (size / 2f) - 1f);
                    float edge = Mathf.Sqrt(a) + Mathf.Sqrt(b);
                    pixels[y * size + x] = edge < .91f ? new Color32(255, 255, 255, 255) :
                        edge < 1.10f ? new Color32(43, 24, 55, 235) : new Color32(0, 0, 0, 0);
                }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }
    }
}
