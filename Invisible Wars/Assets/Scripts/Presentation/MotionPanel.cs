using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    // Geometry clips each illustration directly in its own atlas cell. No render
    // targets, stencils, crop textures or per-frame GameObjects are required.
    internal sealed class MotionPanel : MaskableGraphic
    {
        Texture2D sheet;
        ComicBook.Slot slot;
        int cell;
        Vector3 cameraPoint;
        Vector2 drift;
        float bottom, alpha, reveal, value, age, impact;
        string effect;
        bool rewind, fit;
        public override Texture mainTexture => sheet ? sheet : Texture2D.whiteTexture;

        internal void Paint(Texture2D texture, int index, ComicBook.Slot frame, Vector3 focus,
            float floor, float opacity, float opening, float tint, Vector2 offset, bool fitPicture = false)
        {
            if (sheet != texture) { sheet = texture; SetMaterialDirty(); }
            fit = fitPicture;
            drift = offset;
            cell = index;
            slot = frame;
            cameraPoint = focus;
            bottom = floor;
            alpha = opacity;
            reveal = opening;
            value = tint;
            SetVerticesDirty();
        }

        internal void Illuminate(string fx, float time, float flash, float opacity, float floor, bool reversing)
        {
            rewind = reversing;
            effect = fx;
            age = time;
            alpha = opacity;
            bottom = floor;
            impact = flash;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var r = rectTransform.rect;
            if (alpha <= 0 || r.width < 1 || r.height < 1) return;
            if (effect != null) { Atmosphere(vh, r); return; }
            if (reveal == 0) return;

            float h = r.height * (.91f - bottom);
            float w = Mathf.Min(r.width * .944f, h * 2.74f);
            if (fit)
            {
                w = Mathf.Min(w,h*16/9);
                h = w*9/16;
            }
            var stage = new Rect(r.center.x - w/2, r.yMin + bottom*r.height, w, h);
            Vector2 a, b, c, d;
            if (slot != null)
            {
                stage.position += Vector2.Scale(drift,stage.size);
                a = stage.GetPoint(slot.left, slot.bottom);
                b = stage.GetPoint(slot.left + slot.leanLeft, slot.top);
                c = stage.GetPoint(slot.right + slot.leanRight, slot.top);
                d = stage.GetPoint(slot.right, slot.bottom);
            }
            else
            {
                // Bound full-bleed cropping on ultrawides and narrow screens.
                if (bottom > 0)
                {
                    float width = Mathf.Min(r.width, r.height * 1.94f);
                    float height = Mathf.Min(r.height, width / 1.56f);
                    r = new Rect(r.center.x - width/2, r.center.y - height/2, width, height);
                }
                a = r.min; b = new Vector2(r.xMin,r.yMax);
                c = r.max; d = new Vector2(r.xMax,r.yMin);
            }
            float x0 = Mathf.Min(a.x, b.x), widthNeeded = Mathf.Max(c.x, d.x) - x0;
            float heightNeeded = b.y - a.y;
            if (reveal < 0)
            {
                // Both time resets run against the ordinary left-to-right reading direction.
                b = Vector2.Lerp(c,b,-reveal);
                a = Vector2.Lerp(d,a,-reveal);
            }
            else
            {
                c = Vector2.Lerp(b,c,reveal);
                d = Vector2.Lerp(a,d,reveal);
            }
            if (sheet)
            {
                var uv = cell < 0 ? new Rect(0,0,1,1) : WatchAssets.Cell(cell);
                float aspect = sheet.width / (float)sheet.height;
                float sy = Mathf.Max(heightNeeded, widthNeeded/aspect) * cameraPoint.z;
                float sx = sy * aspect;
                float x = Mathf.Clamp01(cameraPoint.x - widthNeeded/(2*sx));
                float y = Mathf.Clamp01(1 - cameraPoint.y - heightNeeded/(2*sy));
                x = Mathf.Min(x, 1-widthNeeded/sx);
                y = Mathf.Min(y, 1-heightNeeded/sy);
                Vector2 UV(Vector2 p) => uv.GetPoint(x+(p.x-x0)/sx, y+(p.y-a.y)/sy);
                var tint = new Color(value,value,value,alpha);
                vh.AddVert(a,tint,UV(a)); vh.AddVert(b,tint,UV(b));
                vh.AddVert(c,tint,UV(c)); vh.AddVert(d,tint,UV(d));
                vh.AddTriangle(0,1,2); vh.AddTriangle(0,2,3);
                return;
            }

            float unit = r.height / 900;
            var ink = new Color(.06f,.037f,.026f,alpha);
            var gold = new Color(.83f,.63f,.35f,alpha);
            void Edge(Vector2 p, Vector2 q)
            {
                var n = Vector2.Perpendicular(q-p).normalized * unit;
                Solid(vh,p-n*3,q-n*3,q+n*3,p+n*3,ink);
                Solid(vh,p-n,q-n,q+n,p+n,gold);
            }
            Edge(a,b); Edge(b,c); Edge(c,d); Edge(d,a);
            if (reveal == 1)
            {
                var u = Vector2.up*5*unit;
                var v = Vector2.right*5*unit;
                Solid(vh,b-v,b+u,b+v,b-u,gold);
                Solid(vh,d-v,d+u,d+v,d-u,gold);
            }
        }

        static void Solid(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color color)
        {
            int i = vh.currentVertCount;
            vh.AddVert(a,color,Vector2.zero); vh.AddVert(b,color,Vector2.zero);
            vh.AddVert(c,color,Vector2.zero); vh.AddVert(d,color,Vector2.zero);
            vh.AddTriangle(i,i+1,i+2); vh.AddTriangle(i,i+2,i+3);
        }

        static void Glow(VertexHelper vh, Vector2 center, float radius, Color color, int count)
        {
            int start = vh.currentVertCount;
            vh.AddVert(center,color,Vector2.zero);
            color.a = 0;
            for (int i = 0; i <= count; i++)
            {
                float t = i * Mathf.PI * 2 / count;
                vh.AddVert(center + radius*new Vector2(Mathf.Sin(t),Mathf.Cos(t)),color,Vector2.zero);
                if (i > 0) vh.AddTriangle(start,start+i,start+i+1);
            }
        }

        void Atmosphere(VertexHelper vh, Rect r)
        {
            bool cool = effect == "cold" || effect == "signal";
            Color tint = cool ? new Color(.57f,.8f,1) : new Color(1,.78f,.42f);
            if (effect == "rays" || effect == "sun" || impact > 0)
            {
                tint.a = alpha * ((effect == "rays" ? .135f : .045f) + impact * Mathf.Exp(-age*2));
                Glow(vh,r.GetPoint(effect == "sun" ? .86f : .51f,.95f),r.height*.81f,tint,36);
            }
            if (rewind)
            {
                for (int i=0;i<3;i++)
                {
                    float progress = Mathf.SmoothStep(0,1,(age-.05f*i)/.74f);
                    float x = Mathf.Lerp(r.xMax,r.xMin,progress);
                    float size = r.width * (.006f-.002f*i);
                    tint.a = (.76f-.16f*i) * Mathf.Sin(Mathf.PI*progress);
                    Solid(vh,new Vector2(x,r.yMin),new Vector2(x,r.yMax),
                        new Vector2(x+size,r.yMax),new Vector2(x+size,r.yMin),tint);
                }
            }
            if (effect == "signal" || effect == "quiet") return;
            // Deterministic, so seeking and replay do not disturb the game's RNG.
            int count = effect == "rays" ? 31 : 16;
            for (int i=0;i<count;i++)
            {
                float z = Mathf.Repeat(i*.317f,1);
                float x = Mathf.Repeat(i*.618f+.021f*Mathf.Sin(.38f*age+i),1);
                float y = Mathf.Repeat(i*.457f+(effect=="ash" ? -.026f : .018f)*age*(1+z),1);
                tint.a = alpha * (.18f+.48f*z) * Mathf.Sin(y*Mathf.PI);
                Glow(vh,r.GetPoint(.055f+x*.89f,Mathf.Lerp(bottom,.9f,y)),
                    r.height*(.0012f+.0029f*z*z),tint,6);
            }
        }
    }

    internal static class ComicCoordinates
    {
        internal static Vector2 GetPoint(this Rect r, float x, float y) =>
            Rect.NormalizedToPoint(r, new Vector2(x,y));
    }
}
