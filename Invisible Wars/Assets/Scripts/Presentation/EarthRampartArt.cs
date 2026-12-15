using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    internal sealed class EarthRampartArt : MaskableGraphic
    {
        private int strength;
        private float elapsed;
        private bool reduced;

        internal void ResetArt()
        {
            strength = 0;
            gameObject.SetActive(false);
        }

        internal void SetStrength(int value, bool reducedMotion)
        {
            if (value == strength) return;
            reduced = reducedMotion;
            strength = value;
            elapsed = 0;
            gameObject.SetActive(true);
            SetVerticesDirty();
        }

        internal void Advance(float dt)
        {
            if (!isActiveAndEnabled || elapsed >= .65f) return;
            elapsed += dt;
            if (strength == 0 && elapsed >= .65f) gameObject.SetActive(false);
            else SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect bounds = rectTransform.rect;
            bool breaking = strength == 0;
            float time = Mathf.Clamp01(elapsed / .65f);
            for (int i = 0; i < 12; i++)
            {
                int row = i / 3, col = i % 3;
                float seed = Mathf.Repeat(i * .618f + .29f, 1f);
                float x = (.19f + col * .29f + .035f * Mathf.Sin(row * 2)) * bounds.width;
                float y = (.12f + row * .20f) * bounds.height;
                float opacity = 1;
                if (breaking)
                {
                    opacity = 1 - time;
                    if (!reduced)
                    {
                        x += (col - 1 + seed - .5f) * time * bounds.width;
                        y += (time * (1 + seed) - 2 * time * time) * bounds.height;
                    }
                }
                else if (!reduced)
                    y *= Mathf.SmoothStep(0, 1, Mathf.Clamp01(time * 1.5f - row * .12f));
                float w = bounds.width * (.138f + .012f * seed);
                float h = bounds.height * (.095f + .02f * seed);
                var center = bounds.min + new Vector2(x, y);
                float angle = breaking && !reduced ? time * (seed - .5f) * 5 : 0;
                Vector2 Point(float px, float py)
                {
                    float dx = px * w, dy = py * h;
                    return center + new Vector2(dx * Mathf.Cos(angle) - dy * Mathf.Sin(angle),
                        dx * Mathf.Sin(angle) + dy * Mathf.Cos(angle));
                }
                var rim = new Color(.54f + .16f * seed,.43f + .10f * seed,.29f,opacity);
                var shade = new Color(.23f,.18f,.15f,opacity);
                int start = mesh.currentVertCount;
                mesh.AddVert(Point(-1,-.65f),shade,Vector2.zero);
                mesh.AddVert(Point(-.84f,.66f),rim,Vector2.zero);
                mesh.AddVert(Point(.33f,1),rim,Vector2.zero);
                mesh.AddVert(Point(1,.48f),rim * new Color(.8f,.8f,.8f,1),Vector2.zero);
                mesh.AddVert(Point(.88f,-.89f),shade,Vector2.zero);
                mesh.AddVert(Point(-.4f,-1),shade,Vector2.zero);
                mesh.AddVert(Point(-.25f,.30f),Color.Lerp(rim,shade,.38f),Vector2.zero);
                for (int j = 0; j < 6; j++)
                    mesh.AddTriangle(start+6,start+j,start+(j+1)%6);
            }
        }
    }
}
