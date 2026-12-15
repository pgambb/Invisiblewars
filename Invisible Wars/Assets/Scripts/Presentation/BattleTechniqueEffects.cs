using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        private RectTransform techniqueEffects;
        private Image[] techniquePieces;
        private RawImage scanLock;
        private float scanLockTime;
        private bool staticScanLock;

        internal void ShowScanLock(bool reducedMotion)
        {
            if (scanLock == null)
            {
                scanLock = new GameObject("Scan Weakness reticle", typeof(RectTransform), typeof(RawImage))
                    .GetComponent<RawImage>();
                var rect = scanLock.rectTransform;
                rect.SetParent(enemy.rectTransform, false);
                rect.anchorMin = rect.anchorMax = new Vector2(.5f, .54f);
                rect.anchoredPosition = Vector2.zero;
                scanLock.texture = CreateScanReticle();
                scanLock.raycastTarget = false;
            }
            else if (scanLock.gameObject.activeSelf)
            {
                staticScanLock = reducedMotion;
                return;
            }
            scanLockTime = 0f;
            staticScanLock = reducedMotion;
            scanLock.gameObject.SetActive(true);
            DrawScanLock();
        }

        internal void ClearScanLock()
        {
            if (scanLock != null)
                scanLock.gameObject.SetActive(false);
        }

        private void UpdateScanLock()
        {
            if (scanLock == null || !scanLock.gameObject.activeSelf)
                return;
            if (menuIsOpen?.Invoke() != true)
                scanLockTime += Time.unscaledDeltaTime;
            DrawScanLock();
        }

        private void DrawScanLock()
        {
            float lockIn = staticScanLock ? 1f : Mathf.SmoothStep(0f, 1f, scanLockTime / .24f);
            float size = Mathf.Clamp(enemy.rectTransform.rect.height * .24f, 58f, 98f);
            scanLock.rectTransform.sizeDelta = Vector2.one * size * Mathf.Lerp(1.42f, 1f, lockIn);
            scanLock.color = new Color(1f, 1f, 1f, enemy.color.a * Mathf.Lerp(.70f, 1f, lockIn));
        }

        private static Texture2D CreateScanReticle()
        {
            const int size = 96;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "Red scan reticle", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Abs(x + .5f - size / 2f), dy = Mathf.Abs(y + .5f - size / 2f);
                float radius = Mathf.Sqrt(dx * dx + dy * dy);
                float along = Mathf.Max(dx, dy), across = Mathf.Min(dx, dy);
                float ring = across > 6f ? Mathf.Abs(radius - 33f) : float.PositiveInfinity;
                float ticks = along >= 23f && along <= 43f ? across : float.PositiveInfinity;
                float line = Mathf.Min(ring, ticks);
                pixels[y * size + x] = line < 1.65f || radius < 2.6f ? new Color32(255, 82, 79, 255)
                    : line < 3f || radius < 3.9f ? new Color32(53, 12, 17, 210) : new Color32(0, 0, 0, 0);
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private void CreateTechniqueArt(RectTransform parent)
        {
            techniqueEffects = new GameObject("Hero Technique Effects", typeof(RectTransform)).GetComponent<RectTransform>();
            techniqueEffects.SetParent(parent, false);
            techniqueEffects.anchorMin = Vector2.zero;
            techniqueEffects.anchorMax = Vector2.one;
            techniqueEffects.offsetMin = techniqueEffects.offsetMax = Vector2.zero;
            techniquePieces = new Image[30];
            for (int i = 0; i < techniquePieces.Length; i++)
            {
                var image = new GameObject("Technique light", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                image.transform.SetParent(techniqueEffects, false);
                image.raycastTarget = false;
                techniquePieces[i] = image;
            }
            techniqueEffects.gameObject.SetActive(false);
        }

        private static Color TechniqueColor(CombatTechnique technique) => technique switch
        {
            CombatTechnique.SwordOfTruth => new Color(1f, 0.83f, 0.31f),
            CombatTechnique.ShieldOfFaith => new Color(0.26f, 0.71f, 1f),
            CombatTechnique.SteadyMind => new Color(0.75f, 0.59f, 1f),
            CombatTechnique.ScripturalRebuke => new Color(0.24f, 0.96f, 0.82f),
            CombatTechnique.CallFireDown => new Color(1f, 0.43f, 0.12f),
            CombatTechnique.DoubleStrike => new Color(1f, 0.60f, 0.25f),
            CombatTechnique.Fieldcraft => new Color(0.54f, 0.85f, 0.36f),
            CombatTechnique.ImprovedFieldcraft => new Color(0.24f, 0.76f, 0.53f),
            CombatTechnique.DivineIntervention => new Color(1f, 0.93f, 0.65f),
            _ => Color.white
        };

        private void AnimateTechnique(CombatTechnique technique, RectTransform target, float progress,
            bool charging = false, int multiplier = 1, bool reduced = false)
        {
            techniqueEffects.gameObject.SetActive(true);
            Vector2 center = techniqueEffects.InverseTransformPoint(target.position);
            Color tint = TechniqueColor(technique);
            if (technique == CombatTechnique.CallFireDown && !charging)
            {
                AnimateFireRain(center, target.rect.height, progress * FireRainSeconds, multiplier, reduced);
                return;
            }

            float fade = Mathf.Sin(progress * Mathf.PI);
            for (int i = 0; i < techniquePieces.Length; i++)
            {
                float angle = i * 2f * Mathf.PI / techniquePieces.Length;
                float outward = Mathf.Lerp(30f, 93f, progress);
                Vector2 position = center + new Vector2(Mathf.Cos(angle) * outward, Mathf.Sin(angle) * outward * 0.66f);
                Vector2 size = new Vector2(14f, 5f);
                float rotation = angle * Mathf.Rad2Deg + 90f;
                Color light = Color.Lerp(tint, Color.white, (i % 5) * 0.12f);
                float alpha = fade;

                switch (technique)
                {
                    case CombatTechnique.ShieldOfFaith:
                        position = center + new Vector2(Mathf.Cos(angle) * 68f, Mathf.Sin(angle) * 85f);
                        size = new Vector2(18f, 7f + 7f * fade);
                        break;
                    case CombatTechnique.SteadyMind:
                        float orbit = angle - progress * 2.5f;
                        position = center + new Vector2(Mathf.Cos(orbit) * 74f, Mathf.Sin(orbit) * 29f + 46f);
                        rotation = 45f;
                        size = Vector2.one * (i % 3 == 0 ? 11f : 5f);
                        break;
                    case CombatTechnique.Fieldcraft:
                    case CombatTechnique.ImprovedFieldcraft:
                        bool improved = technique == CombatTechnique.ImprovedFieldcraft;
                        float fence = (i % 10 - 4.5f) * 16f;
                        position = center + new Vector2(fence, -86f + 41f * (i / 10) + 34f * progress);
                        rotation = improved && i % 2 == 0 ? 35f : -25f;
                        size = new Vector2(6f, improved ? 27f : 17f);
                        break;
                    case CombatTechnique.DivineIntervention:
                        position = center + new Vector2((i % 10 - 4.5f) * 15f, 67f + i / 10 * 36f - 115f * progress);
                        rotation = 0f;
                        size = new Vector2(i % 3 == 0 ? 12f : 6f, 69f - 22f * progress);
                        break;
                    case CombatTechnique.SwordOfTruth:
                    case CombatTechnique.DoubleStrike:
                        float slashTime = technique == CombatTechnique.DoubleStrike && !charging ? (progress * 2f) % 1f : progress;
                        float direction = technique == CombatTechnique.DoubleStrike && progress >= 0.5f ? -1f : 1f;
                        float run = (i % 15 - 7f) * 10f * direction;
                        position = center + new Vector2(run, run * (technique == CombatTechnique.SwordOfTruth ? 0.45f : 0.8f));
                        position += new Vector2(72f * (slashTime - 0.5f), i >= 15 ? 9f : -9f);
                        size = new Vector2(16f, i >= 15 ? 3f : 7f);
                        rotation = direction * 38f;
                        alpha = Mathf.Sin(slashTime * Mathf.PI) * fade;
                        break;
                    case CombatTechnique.ScripturalRebuke:
                        float ray = (i % 15 - 7f) * 11f;
                        position = center + new Vector2(ray, (i < 15 ? -1f : 1f) * (12f + 42f * progress) + ray * 0.37f);
                        rotation = i < 15 ? -18f : 36f;
                        size = new Vector2(18f, 6f);
                        break;
                }
                PutTechniqueLight(i, position, size, rotation, light, alpha);
            }
        }

        private const float FireRainSeconds = 5f;
        private static Sprite fallingFlame;

        private static Sprite FallingFlame()
        {
            if (fallingFlame != null) return fallingFlame;
            const int width = 32, height = 64;
            var texture = new Texture2D(width,height,TextureFormat.RGBA32,false)
                { name = "Falling flame", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[width*height];
            for (int y=0;y<height;y++)
            for (int x=0;x<width;x++)
            {
                float v = (y+.5f)/height;
                float u = (x+.5f)/width*2-1;
                float bend = .32f*v*Mathf.Sin(v*8);
                float radius = Mathf.Sqrt(Mathf.Sin(Mathf.PI*v))*(1-v)*.87f;
                float edge = Mathf.Abs(u-bend)/Mathf.Max(.015f,radius);
                float heat = Mathf.Clamp01((1-edge)*(1-v)*1.8f);
                var color = Color.Lerp(new Color(1,.19f,.025f),new Color(1,.96f,.67f),heat);
                color.a = Mathf.Clamp01((1-edge)*5);
                pixels[y*width+x]=color;
            }
            texture.SetPixels32(pixels);
            texture.Apply(false,true);
            fallingFlame = Sprite.Create(texture,new Rect(0,0,width,height),Vector2.one*.5f);
            return fallingFlame;
        }

        private void AnimateFireRain(Vector2 center,float height,float elapsed,int multiplier,bool reduced)
        {
            var flame = FallingFlame();
            int count = reduced ? 6 : multiplier >= 3 ? 25 : 18;
            for (int i=0;i<techniquePieces.Length;i++)
            {
                var piece = techniquePieces[i];
                float period = 1.12f+.065f*(i%5);
                float age = elapsed-i*(.94f/count);
                int wave = Mathf.FloorToInt(age/period);
                float phase = Mathf.Repeat(age,period)/period;
                float fade = Mathf.Clamp01((FireRainSeconds-elapsed)/.30f);
                if (i>=count || age<0) { piece.color = Color.clear; continue; }
                float lane = Mathf.Repeat(i*.618034f+wave*.381966f,1)-.5f;
                float drop = Mathf.Clamp01(phase/.72f);
                float flare = Mathf.InverseLerp(.72f,1,phase);
                float altitude = (reduced ? .50f : 1.12f)*(1-drop*drop);
                float x = lane*.68f+(reduced ? 0 : .12f*(1-drop));
                float y = .16f-.11f*(i%4)+altitude+.045f*Mathf.Sin(flare*Mathf.PI);
                float size = height*(.095f+.014f*(i%4));
                Vector2 shape = new Vector2(size*(.46f+.55f*flare),size*(1.16f-.75f*flare));
                float opacity = Mathf.Clamp01(phase*12)*(1-flare)*fade*(reduced ? .68f : .96f);
                PutTechniqueLight(i,center+height*new Vector2(x,y),shape,reduced ? 0 : -9+4*Mathf.Sin(age*7+i),
                    Color.white,opacity,flame);
            }
        }

        private void PutTechniqueLight(int index, Vector2 position, Vector2 size, float angle, Color tint, float alpha, Sprite sprite = null)
        {
            var light = techniquePieces[index];
            light.sprite = sprite;
            light.rectTransform.anchoredPosition = position;
            light.rectTransform.sizeDelta = size;
            light.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
            tint.a = alpha;
            light.color = tint;
        }
    }
}
