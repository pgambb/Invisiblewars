using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    // One mesh per impact, in the same canvas space as the existing DarkSupport effects.
    internal sealed class FearImpact : MaskableGraphic
    {
        internal FearSpecial move;
        internal float phase;
        internal bool stunned,blocked,reduced;
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            float t=reduced?.54f:phase;
            float fade=Mathf.Clamp01(phase*7)*Mathf.Clamp01((1-phase)*5);
            float r=rectTransform.rect.height*.33f;
            bool thunder=move is FearSpecial.LightningStorm or FearSpecial.LightningStormII or FearSpecial.StormField;
            bool rocks=move is FearSpecial.HailOfStones or FearSpecial.FallingDebris;
            bool arrows=move==FearSpecial.RainingArrows;
            bool fire=move==FearSpecial.CinderWave;
            Color violet=new Color(.55f,.16f,1), gold=new Color(1,.7f,.12f);
            Color hue=thunder?violet:fire?new Color(1,.25f,.05f):rocks||arrows?gold:new Color(.18f,.84f,1);
            Vector2 Rad(float a)=>new Vector2(Mathf.Cos(a),Mathf.Sin(a));
            void Tri(Vector2 a,Vector2 b,Vector2 c,Color tint,float alpha=1){
                tint.a=alpha*fade;
                int n=mesh.currentVertCount;
                mesh.AddVert(a*r,tint,Vector2.zero);mesh.AddVert(b*r,tint,Vector2.zero);mesh.AddVert(c*r,tint,Vector2.zero);
                mesh.AddTriangle(n,n+1,n+2);
            }
            void Ray(Vector2 a,Vector2 b,float w,Color tint,float alpha=1){
                Vector2 d=Vector2.Perpendicular(b-a).normalized*w;
                Tri(a+d,a-d,b+d,tint,alpha);Tri(a-d,b-d,b+d,tint,alpha);
            }
            void Glow(Vector2 a,Vector2 b,float w,Color tint){
                Ray(a,b,w*5,tint,.12f);Ray(a,b,w*2,tint,.58f);Ray(a,b,w,Color.Lerp(tint,Color.white,.82f));
            }
            float blast=Mathf.Clamp01((t-.36f)*3);
            if(thunder&&t<.67f){
                Vector2 last=new Vector2(.5f,3.6f);
                for(int i=1;i<=16;i++){
                    float u=i/16f;
                    Vector2 next=new Vector2((1-u)*.5f+Mathf.Sin(i*17+Mathf.Floor(t*15))*.17f,3.6f*(1-u));
                    if(u>t*2.6f)break;
                    Glow(last,next,.026f,violet);
                    if(i%4==1)Glow(next,next+new Vector2(i%8==1?-.34f:.34f,-.39f),.009f,violet);
                    last=next;
                }
            }
            if(rocks||arrows){
                for(int i=0;i<7;i++){
                    float f=(t-i*.036f)*2.55f;
                    if(f<0||f>1)continue;
                    var p=new Vector2(.63f-f*.63f+Mathf.Sin(8*i)*.67f,3.2f-3.8f*f*f);
                    var tail=new Vector2(.24f,.77f);
                    Ray(p,p+tail,.047f,hue,.28f);
                    if(arrows){
                        Ray(p,p+tail,.018f,new Color(.22f,.09f,.06f));
                        Ray(p+tail*.8f,p+tail,.038f,violet);
                        Tri(p+.09f*Vector2.left,p+.09f*Vector2.right,p-.23f*tail,Color.white);
                    }else for(int j=0;j<6;j++)
                        Tri(p,p+Rad(j*1.0472f+t*7)*.17f,p+Rad((j+1)*1.0472f+t*7)*.17f,
                            Color.Lerp(new Color(.18f,.10f,.16f),new Color(.86f,.63f,.38f),j/6f));
                }
            }
            if(!rocks&&!arrows&&!thunder){
                for(int j=0;j<4;j++)
                for(int i=0;i<25;i++){
                    Vector2 Crest(float k)=>new Vector2(1.75f-t*3.55f+.15f*j+.37f*Mathf.Sin(k*.14f+t*5+j*.18f),k*.087f-1);
                    Glow(Crest(i),Crest(i+1),.013f,hue);
                }
            }
            if(blast>0){
                var tint=blocked?new Color(.2f,.94f,1):hue;
                for(int i=0;i<42;i++){
                    var a=Rad(i*.1496f);var b=Rad((i+1)*.1496f);
                    float radius=.3f+blast*.88f;
                    Ray(a*radius,b*radius,.045f,tint,1-blast);
                    if(blocked)Tri(Vector2.zero,a*radius,b*radius,tint,.24f*(1-blast));
                    if(i%2==0)Glow(a*blast,a*blast*(1.1f+.42f*Mathf.Abs(Mathf.Sin(i*7))),.018f*(1-blast),tint);
                }
            }
            if(stunned&&t>.41f){
                for(int i=0;i<5;i++){
                    float a=i*1.25664f+t*6;
                    var p=new Vector2(Mathf.Cos(a)*.56f,.88f+.13f*Mathf.Sin(a));
                    for(int k=0;k<4;k++)Glow(p,p+Rad(k*1.5708f+t)*.115f,.021f,gold);
                }
            }
        }
    }
}
