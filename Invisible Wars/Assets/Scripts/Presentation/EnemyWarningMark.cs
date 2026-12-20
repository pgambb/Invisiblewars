using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    internal enum WarningShape { Slash, Heavy, Shot, Volley, Area, Guard }

    // Geometry in the local unit disc. Silhouettes remain distinct in monochrome.
    internal sealed class EnemyWarningMark : MaskableGraphic
    {
        private WarningShape shape;
        private float phase;
        internal void Set(WarningShape next, float pulse)
        {
            if (shape == next && Mathf.Approximately(phase,pulse)) return;
            shape=next; phase=pulse; SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var box=rectTransform.rect;
            float radius=Mathf.Min(box.width,box.height)*.47f;
            Color ink=new Color32(30,19,20,231);
            Color gold=new Color32(239,182,91,255);
            Color light=Color.Lerp(new Color32(255,207,124,255),Color.white,phase);
            Vector2 Point(float angle) => new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
            void Vertex(Vector2 p, Color c) => mesh.AddVert(box.center+p*radius,c,Vector2.zero);
            void Line(Vector2 a,Vector2 b,float width,Color color)
            {
                int start=mesh.currentVertCount;
                var normal=Vector2.Perpendicular((b-a).normalized)*width*.5f;
                Vertex(a-normal,color); Vertex(a+normal,color); Vertex(b+normal,color); Vertex(b-normal,color);
                mesh.AddTriangle(start,start+1,start+2); mesh.AddTriangle(start,start+2,start+3);
            }
            void Arc(float size,float start,float angle,float width,Color c)
            {
                for(int i=0;i<24;i++) Line(Point(start+angle*i/24)*size,Point(start+angle*(i+1)/24)*size,width,c);
            }
            for(int i=0;i<48;i++)
            {
                int start=mesh.currentVertCount;
                Vertex(Vector2.zero,ink); Vertex(Point(i*Mathf.PI/24),ink); Vertex(Point((i+1)*Mathf.PI/24),ink);
                mesh.AddTriangle(start,start+2,start+1);
            }
            for(int i=0;i<4;i++) Arc(.92f,i*Mathf.PI/2+.09f,1.39f,.045f,gold);
            void Arrow(Vector2 tip,Vector2 dir,float length)
            {
                Line(tip,tip+dir*length,.078f,light);
                for(int sign=-1;sign<=1;sign+=2)
                {
                    Line(tip,tip+(dir+Vector2.Perpendicular(dir)*sign)*length*.24f,.085f,light);
                    Line(tip+dir*length*.78f,tip+(dir+Vector2.Perpendicular(dir)*sign*.16f)*length,.07f,gold);
                }
            }
            switch(shape)
            {
                case WarningShape.Shot:
                    Arrow(new Vector2(-.52f-.14f*phase,0),Vector2.right,1.15f); break;
                case WarningShape.Volley:
                    for(int i=-1;i<=1;i++) Arrow(new Vector2(.36f*i,-.50f+Mathf.Abs(i)*.21f-.12f*phase),Vector2.up,.92f);
                    break;
                case WarningShape.Area:
                    for(int i=0;i<8;i++) Line(Point(i*Mathf.PI/4)*.4f,Point(i*Mathf.PI/4)*(.57f+.16f*phase),.078f,gold);
                    Arc(.27f,0,Mathf.PI*2,.095f,light); break;
                case WarningShape.Guard:
                    for(int i=-1;i<=1;i+=2)
                    {
                        var edge=new Vector2(i*.46f,.32f);
                        Line(new Vector2(0,.55f),edge,.09f,light);
                        Line(edge,edge+Vector2.down*.52f,.09f,light);
                        Line(edge+Vector2.down*.52f,new Vector2(0,-.60f),.09f,light);
                    }
                    break;
                default:
                    bool heavy=shape==WarningShape.Heavy;
                    var axis=new Vector2(.7071f,.7071f);
                    Line(-axis*.63f,axis*(.50f+.15f*phase),heavy?.19f:.11f,light);
                    Line(new Vector2(-.49f,.05f),new Vector2(.05f,-.49f),.10f,gold);
                    if(heavy) Line(new Vector2(-.18f,.56f),new Vector2(.56f,-.18f),.26f,gold);
                    break;
            }
        }
    }
}
