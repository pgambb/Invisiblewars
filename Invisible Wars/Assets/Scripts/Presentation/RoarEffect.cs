using UnityEngine;
using UnityEngine.UI;
namespace InvisibleWars
{
    internal sealed class RoarEffect : MaskableGraphic
    {
        internal float TimeValue;
        internal Vector2 Source;
        internal Vector2[] Allies;
        internal bool Reduced,Locked;
        internal int Icon;
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();var rect=rectTransform.rect;
            Color red=new Color(1,.08f,.16f),purple=new Color(.60f,.08f,.90f);
            Vector2 P(Vector2 p)=>new Vector2(rect.xMin+p.x*rect.width,rect.yMin+p.y*rect.height);
            void Tri(Vector2 a,Vector2 b,Vector2 c,Color color){int n=mesh.currentVertCount;mesh.AddVert(a,color,Vector2.zero);mesh.AddVert(b,color,Vector2.zero);mesh.AddVert(c,color,Vector2.zero);mesh.AddTriangle(n,n+1,n+2);}
            void Line(Vector2 a,Vector2 b,float width,Color color){var d=Vector2.Perpendicular(b-a).normalized*width;Tri(a-d,a+d,b+d,color);Tri(a-d,b+d,b-d,color);}
            void Ring(Vector2 centre,float rx,float ry,Color color,float width=2){
                for(int i=0;i<48;i++){
                    float a=i*Mathf.PI/24,b=(i+1)*Mathf.PI/24;
                    Line(centre+new Vector2(Mathf.Cos(a)*rx,Mathf.Sin(a)*ry),centre+new Vector2(Mathf.Cos(b)*rx,Mathf.Sin(b)*ry),width,color);
                }
            }
            if(Icon>0){
                float r=Mathf.Min(rect.width,rect.height)*.42f;var p=rect.center;
                red.a=Reduced?.9f:.74f+.22f*Mathf.Sin(UnityEngine.Time.unscaledTime*3);
                if(Icon==1){
                    Tri(p+new Vector2(-r,-r*.4f),p+new Vector2(0,r*.7f),p+new Vector2(r,-r*.4f),red);
                    Tri(p+new Vector2(-r*.7f,r*.2f),p+new Vector2(-r,r),p+new Vector2(-r*.1f,r*.5f),purple);
                    Tri(p+new Vector2(r*.7f,r*.2f),p+new Vector2(r,r),p+new Vector2(r*.1f,r*.5f),purple);
                    Ring(p-new Vector2(0,r*.1f),r*.24f,r*.32f,Color.black,2);
                    Line(p+new Vector2(-r*.52f,r*.23f),p+new Vector2(-r*.16f,r*.12f),2,Color.white);
                    Line(p+new Vector2(r*.52f,r*.23f),p+new Vector2(r*.16f,r*.12f),2,Color.white);
                }else{
                    Ring(p-new Vector2(r*.30f,0),r*.52f,r*.31f,red,2);
                    Ring(p+new Vector2(r*.30f,0),r*.52f,r*.31f,red,2);
                }
                return;
            }
            var origin=P(Source);float t=TimeValue;
            if(t>.60f&&t<1.70f){
                float glow=Mathf.Clamp01((t-.60f)/.5f);purple.a=glow*.65f;
                Ring(origin+new Vector2(0,rect.height*.11f),rect.height*.045f,rect.height*.13f,purple,3);
                for(int i=0;i<12;i++){
                    var p=origin+new Vector2(Mathf.Sin(i*19)*rect.width*.04f,Mathf.Cos(i*7)*rect.height*.012f+(Reduced?0:Mathf.Sin(t*40+i)*4));
                    Tri(p+new Vector2(-3,0),p+new Vector2(0,5),p+new Vector2(4,0),purple);
                }
            }
            if(t>=1.10f&&t<1.85f){
                float wave=Mathf.Clamp01((t-1.10f)/.60f);
                for(int i=0;i<3;i++){
                    var c=i%2==0?red:purple;c.a=(1-wave)*.75f;
                    float r=Reduced?rect.width*.10f:rect.width*(wave*.95f-i*.045f);
                    if(r>0)Ring(origin,r,r*.36f,c,i==0?4:2);
                }
            }
            if(Locked&&t>=1.70f&&Allies!=null){
                float u=Mathf.Clamp01((t-1.70f)/.50f);red.a=Mathf.Sin(u*Mathf.PI)*.85f;
                foreach(var ally in Allies){
                    var end=P(ally);var start=origin+new Vector2(0,rect.height*.10f);
                    if(Reduced){Ring(end,15,11,red);continue;}
                    int count=Mathf.Clamp((int)Vector2.Distance(start,end)/18,3,50);
                    for(int j=1;j<count;j++){
                        var p=Vector2.Lerp(start,end,j/(float)count);
                        p.y+=Mathf.Sin(j*1.2f+u*15)*(1-u)*4;
                        Ring(p,7*(1-u*.3f),3,red,1.2f);
                    }
                }
            }
        }
    }
}
