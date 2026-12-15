using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    // Two drawing layers let the hero sprite occlude the far side of the loop.
    internal sealed class SnareOrbit : MaskableGraphic
    {
        private const int Links = 28, Sides = 16;
        private bool front;
        private float phase;

        internal static SnareOrbit Create(RectTransform fighter, bool front)
        {
            var layer = new GameObject(front ? "Chain Snare front" : "Chain Snare back",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(SnareOrbit)).GetComponent<SnareOrbit>();
            layer.front = front;
            layer.raycastTarget = false;
            layer.rectTransform.SetParent(front ? fighter : fighter.parent, false);
            if (!front) layer.transform.SetSiblingIndex(fighter.GetSiblingIndex());
            return layer;
        }

        internal void Draw(RectTransform fighter, float angle)
        {
            rectTransform.sizeDelta = fighter.rect.size;
            if (!front)
            {
                rectTransform.position = fighter.position;
                rectTransform.rotation = fighter.rotation;
                rectTransform.localScale = fighter.localScale;
            }
            if (phase != angle)
            {
                phase = angle;
                SetVerticesDirty();
            }
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Vector2 size = rectTransform.rect.size;
            float radius = Mathf.Min(size.x * .33f, size.y * .36f);
            if (radius <= 0f) return;
            for (int i = 0; i < Links; i++)
            {
                float angle = phase + i * (Mathf.PI * 2 / Links);
                float x = Mathf.Cos(angle), depth = Mathf.Sin(angle);
                if ((depth >= 0f) != front) continue;
                var center = new Vector2(radius * x, radius * (.14f * x - .27f * depth) - size.y * .035f);
                var tangent = new Vector2(-depth, -.14f * depth - .27f * x);
                float halfLength = radius * .15f * Mathf.Max(.45f, tangent.magnitude);
                tangent.Normalize();
                var normal = new Vector2(-tangent.y, tangent.x);
                float halfWidth = radius * (i % 2 == 0 ? .078f : .043f);
                int first = mesh.currentVertCount;
                for (int j = 0; j < Sides; j++)
                {
                    float theta = j * (2f * Mathf.PI / Sides);
                    float along = Mathf.Cos(theta), across = Mathf.Sin(theta);
                    float light = Mathf.Clamp01(.48f + .42f * across - .18f * along + .08f * depth);
                    Color metal = Color.Lerp(new Color32(48, 40, 54, 255),
                        i == 0 ? new Color32(255, 194, 105, 255) : new Color32(223, 229, 237, 255), light);
                    var offset = tangent * (along * halfLength) + normal * (across * halfWidth);
                    mesh.AddVert(center + offset, metal, Vector2.zero);
                    mesh.AddVert(center + tangent * (along * halfLength * .70f) + normal * (across * halfWidth * .48f),
                        metal * new Color(.73f, .73f, .78f, 1), Vector2.zero);
                    int a = first + 2 * j, b = first + 2 * ((j + 1) % Sides);
                    mesh.AddTriangle(a, a + 1, b);
                    mesh.AddTriangle(b, a + 1, b + 1);
                }
            }
        }
    }

    public sealed partial class BattleStage
    {
        private SnareOrbit snareFront, snareBack;
        private float snarePhase;
        private bool snareReducedMotion;

        internal void SetChainSnare(bool active, bool reducedMotion)
        {
            snareReducedMotion = reducedMotion;
            if (snareFront == null)
            {
                if (!active) return;
                snareBack = SnareOrbit.Create(hero.rectTransform, false);
                snareFront = SnareOrbit.Create(hero.rectTransform, true);
            }
            snareBack.gameObject.SetActive(active);
            snareFront.gameObject.SetActive(active);
            if (!active) snarePhase = 0f;
        }

        private void UpdateSnareOrbit()
        {
            if (snareFront == null || !snareFront.isActiveAndEnabled) return;
            if (!snareReducedMotion && !(menuIsOpen?.Invoke() ?? false))
                snarePhase = Mathf.Repeat(snarePhase + Time.unscaledDeltaTime * 1.9f, 2f * Mathf.PI);
            snareBack.Draw(hero.rectTransform, snarePhase);
            snareFront.Draw(hero.rectTransform, snarePhase);
        }
    }
}
