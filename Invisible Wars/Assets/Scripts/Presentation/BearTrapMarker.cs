using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    internal sealed class BearTrapMarker : MaskableGraphic
    {
        public float Closure;
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            float radius = rectTransform.rect.width * .46f;
            Color iron = new Color(.22f,.23f,.24f), edge = new Color(.88f,.82f,.66f);
            void Triangle(Vector2 a, Vector2 b, Vector2 c, Color tint)
            {
                int at = mesh.currentVertCount;
                mesh.AddVert(a * radius,tint,Vector2.zero);
                mesh.AddVert(b * radius,tint,Vector2.zero);
                mesh.AddVert(c * radius,tint,Vector2.zero);
                mesh.AddTriangle(at,at+1,at+2);
            }
            for (int side=-1;side<=1;side+=2)
            {
                Vector2 Jaw(float angle,float r) => new Vector2(Mathf.Cos(angle)*r,
                    Mathf.Sin(angle)*r*Mathf.Lerp(side*.60f,.12f,Closure)+Closure*.42f*Mathf.Sin(angle));
                for(int i=0;i<16;i++)
                {
                    float a=i*Mathf.PI/16, b=(i+1)*Mathf.PI/16;
                    Triangle(Jaw(a,1),Jaw(b,1),Jaw(a,.77f),iron);
                    Triangle(Jaw(b,1),Jaw(b,.77f),Jaw(a,.77f),edge);
                    if(i%2==0) Triangle(Jaw(a,.85f),Jaw(b,.85f),Jaw((a+b)/2,.49f)+Vector2.up*.09f,edge);
                }
            }
            Color brass=new Color(.69f,.49f,.25f);
            Triangle(new Vector2(-.36f,0),new Vector2(0,.17f),new Vector2(.34f,0),brass);
            Triangle(new Vector2(-.36f,0),new Vector2(.34f,0),new Vector2(0,-.17f),brass);
        }
    }
}
