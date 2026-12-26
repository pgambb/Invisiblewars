using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    // A single translucent mesh per captive. Coordinates use normalized stage space.
    internal sealed class CastOutVeil : MaskableGraphic
    {
        internal Vector2 source,dest,pig;
        internal float clock,flight=-1,chain,dust,size;
        internal bool still;
        internal Vector2 Path(float u)
        {
            float wave=still?0:Mathf.Sin(u*Mathf.PI)*size;
            return Vector2.Lerp(source,dest,Mathf.SmoothStep(0,1,u))+
                new Vector2(.17f*Mathf.Sin(14*u),.45f+.14f*Mathf.Cos(14*u))*wave;
        }
        protected override void OnPopulateMesh(VertexHelper v)
        {
            v.Clear();
            var rect=rectTransform.rect;
            Vector2 Point(Vector2 p)=>Rect.NormalizedToPoint(rect,p);
            Vector2 Dir(float a)=>new Vector2(Mathf.Cos(a),Mathf.Sin(a));
            float h=rect.height*size;
            void Mist(Vector2 c,float radius,Color color)
            {
                int n=v.currentVertCount;
                v.AddVert(c,color,Vector2.zero);color.a=0;
                for(int i=0;i<=10;i++){
                    v.AddVert(c+Dir(i*.628319f)*radius,color,Vector2.zero);
                    if(i>0)v.AddTriangle(n,n+i,n+i+1);
                }
            }
            if(flight>=0)
            {
                for(int i=0;i<54;i++)
                {
                    float u=flight-i*.009f;
                    if(u<0||u>1)continue;
                    float a=(1-i/54f)*Mathf.Clamp01((1.42f-flight)*3);
                    var p=Point(Path(u))+Dir(i*2.4f+clock*6)*h*(still?0:.067f)*Mathf.Sin(i);
                    Mist(p,h*(.085f+.08f*a),i%3==0?new Color(.48f,.038f,.86f,.62f*a):new Color(.063f,.006f,.1f,.65f*a));
                }
            }
            var foot=Point(pig);
            if(!still&&dust>0)for(int i=0;i<18;i++){
                float u=Mathf.Repeat(clock*2+i*.383f,1);
                Mist(foot+h*new Vector2(.34f*u+.21f*Mathf.Sin(i),.13f*u),h*(.03f+.102f*u),new Color(1,.81f,.52f,dust*.36f*(1-u)));
            }
            if(chain<=0)return;
            for(int i=0;i<40;i++)
            {
                float a=i*.15708f;
                var p=foot+h*new Vector2(.405f*Mathf.Cos(a),.12f+.105f*Mathf.Sin(a));
                float light=chain*(.8f+.17f*Mathf.Cos(3*a+clock*4));
                Mist(p,h*.046f,new Color(1,.5f,.035f,.72f*light));
                Mist(p,h*.019f,new Color(1,1,.57f,light));
            }
            if(!still)for(int i=0;i<12;i++){
                float u=Mathf.Repeat(clock*1.8f+i*.0833f,1);
                Mist(foot+h*new Vector2(-.32f-u*.13f,.22f+.17f*u+.025f*Mathf.Sin(i+clock*6)),
                    h*(.02f+.06f*u),new Color(.22f,.01f,.32f,.55f*(1-u)));
            }
        }
    }
}
