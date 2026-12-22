using UnityEngine;
using UnityEngine.UI;
namespace InvisibleWars
{
    internal sealed class FlurryBurst : MaskableGraphic
    {
        internal float Phase;
        internal bool Finisher,Reduced,Dust,Charge;
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            float t=Mathf.Clamp01(Phase),fade=Charge?.15f+.4f*t:1-t;
            float radius=rectTransform.rect.height*(Dust?.22f:Finisher?.48f:.30f);
            Color tint=Dust?new Color(.65f,.47f,.28f,fade*.4f):new Color(1,Finisher?.69f:.93f,Finisher?.15f:.66f,fade);
            Vector2 Point(float angle,float r)=>new Vector2(Mathf.Cos(angle)*r,Mathf.Sin(angle)*r*(Dust?.26f:1));
            void Triangle(Vector2 a,Vector2 b,Vector2 c,Color color){int n=mesh.currentVertCount;mesh.AddVert(a,color,Vector2.zero);mesh.AddVert(b,color,Vector2.zero);mesh.AddVert(c,color,Vector2.zero);mesh.AddTriangle(n,n+1,n+2);}
            int count=Finisher?12:7;
            for(int i=0;i<count;i++){
                float a=i*Mathf.PI*2/count,spread=.14f;
                float r=radius*(Reduced?.65f:.35f+t)*(i%2==0?1:.65f);
                Triangle(Point(a-spread,r*.18f),Point(a,r),Point(a+spread,r*.18f),tint);
                if(Finisher&&!Reduced){
                    var p=Point(a,radius*(.25f+t));var q=Point(a+Mathf.PI*2/count,radius*(.25f+t));
                    Triangle(p,q,p*.88f,tint);Triangle(q,q*.88f,p*.88f,tint);
                }
            }
        }
    }
}
