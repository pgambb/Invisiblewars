using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    // Stage-local coordinates. The backdrop stays behind the ranks, the wave above the models.
    internal sealed class MinisterAuthority : MaskableGraphic
    {
        internal Vector2 book,palm;
        internal Vector2[] targets,feet,wings;
        internal bool[] struck;
        internal float clock,height;
        internal bool backdrop,still;
        static readonly Color Gold=new(1,.64f,.12f);
        static readonly Color White=new(1,1,.85f);
        static readonly Color Smoke=new(.18f,.02f,.29f);
        static float Ramp(float a,float b,float t)=>Mathf.InverseLerp(a,b,t);
        static Vector2 Axis(float a)=>new(Mathf.Cos(a),Mathf.Sin(a));
        static Color Tint(Color c,float a){c.a=Mathf.Clamp01(a);return c;}

        protected override void OnPopulateMesh(VertexHelper v)
        {
            v.Clear();
            if(targets==null)return;
            float h=height,t=clock;
            void Quad(Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color near,Color far)
            {
                int i=v.currentVertCount;
                v.AddVert(a,near,Vector2.zero);v.AddVert(b,near,Vector2.zero);
                v.AddVert(c,far,Vector2.zero);v.AddVert(d,far,Vector2.zero);
                v.AddTriangle(i,i+1,i+2);v.AddTriangle(i,i+2,i+3);
            }
            void Ray(Vector2 a,Vector2 b,float w,float end,Color color,float alpha,float fade=1)
            {
                Vector2 dir=b-a,n=new Vector2(-dir.y,dir.x).normalized;
                Quad(a-n*w,a+n*w,b+n*end,b-n*end,Tint(color,alpha),Tint(color,alpha*fade));
            }
            void Glow(Vector2 p,float size,Color c,float alpha)
            {
                for(int i=0;i<32;i++)
                    Quad(p,p,p+Axis(i*.19635f)*size,p+Axis((i+1)*.19635f)*size,Tint(c,alpha),Tint(c,0));
            }
            void Cross(Vector2 p,float scale,float a)
            {
                for(int i=5;i>=0;i--)
                {
                    float width=scale*(.015f+i*.009f);
                    var c=i==0?White:Gold;
                    float light=a*(i==0?.91f:i==1?.60f:.09f);
                    Ray(p-Vector2.up*.71f*scale,p+Vector2.up*.29f*scale,width,width,c,light);
                    Ray(p-Vector2.right*.28f*scale,p+Vector2.right*.28f*scale,width,width,c,light);
                }
            }
            float fade=1-Ramp(1.79f,2.22f,t);
            if(backdrop)
            {
                var r=rectTransform.rect;
                Ray(Vector2.up*r.yMin,Vector2.up*r.yMax,r.width,r.width,Color.black,.20f*Ramp(0,.4f,t)*fade);
                float power=Ramp(.36f,.84f,t)*fade;
                Vector2 center=book+new Vector2(-.07f,.64f)*h;
                center.y=Mathf.Min(center.y,r.yMax-.56f*h);
                Glow(center,h,Gold,.36f*power);
                for(int i=0;i<34;i++)
                {
                    var dir=Axis(i*2.4f+(still?0:t*.075f));
                    Ray(center,center+dir*h*(.68f+.46f*Mathf.Abs(Mathf.Sin(i*4.4f))),0,h*.056f,Gold,.25f*power,0);
                }
                Cross(center,h*1.8f,power*(.74f+.38f*Mathf.Clamp01(1-Mathf.Abs(t-1.13f)*3)));
                if(!still)for(int i=0;i<90;i++)
                {
                    float u=Mathf.Repeat(t*.52f+i*.618f,1);
                    var p=center+new Vector2(Mathf.Sin(i*23f)*.55f,u*1.65f-1.23f)*h;
                    Ray(p,p+Vector2.up*h*.021f,h*.005f,0,White,Mathf.Sin(u*Mathf.PI)*Ramp(.26f,.77f,t)*fade);
                }
                return;
            }
            Glow(book,h*.28f,Gold,.57f*Ramp(.08f,.42f,t)*fade);
            Glow(book,h*.12f,White,.68f*Ramp(.18f,.44f,t)*fade);
            float charge=Ramp(.78f,1.13f,t)*(1-Ramp(1.15f,1.49f,t));
            Glow(palm,h*.34f,Gold,charge);
            Glow(palm,h*.14f,White,charge);
            if(!still)for(int i=0;i<22;i++){
                float u=Mathf.Repeat(t*1.3f+.17f*i,1);
                var p=book+new Vector2(Mathf.Sin(i*5+u)*.14f,u*.4f)*h;
                Ray(p,p+Vector2.up*h*.018f,h*.004f,0,White,(1-u)*fade*Ramp(.1f,.33f,t));
            }
            if(t<1.15f)return;
            for(int k=0;k<targets.Length;k++)
            {
                var end=targets[k];
                float progress=Ramp(1.15f,1.40f,t);
                Vector2 dir=(end-palm).normalized,n=new(-dir.y,dir.x);
                var front=Vector2.Lerp(palm,end,progress);
                float energy=(1-Ramp(1.40f,1.54f,t))*(still?.42f:1);
                if(energy>0)
                {
                    float r=h*(.14f+.55f*progress);
                    Vector2 Arc(float a)=>front+r*(dir*(Mathf.Cos(a)-1)+n*Mathf.Sin(a));
                    for(int i=-24;i<24;i++)
                    {
                        float a=i*.041f;
                        var p=Arc(a);var q=Arc(a+.041f);
                        float strength=energy*(1-a*a);
                        for(int j=0;j<3;j++)
                        {
                            Vector2 inset=dir*r*j*.16f;
                            // A broad pressure front with a bright lip and softer ripples behind it.
                            float reach=r*(j==0?.62f:.28f);
                            Quad(p-inset,q-inset,q-inset-dir*reach,p-inset-dir*reach,Tint(Gold,strength*(j==0?.87f:.44f)),Tint(Gold,0));
                            float lip=h*(j==0?.019f:.005f);
                            Ray(p-inset,q-inset,lip,lip,White,strength/(1+j));
                        }
                        if(!still&&i%5==0)Ray(p,p-dir*h*(.12f+.42f*Mathf.Abs(Mathf.Sin(i))),h*.004f,0,White,strength,0);
                    }
                    if(!still)for(int i=0;i<18;i++)
                    {
                        var ground=Vector2.Lerp(new Vector2(palm.x,book.y-.78f*h),feet[k],progress);
                        var fleck=ground+h*new Vector2(-.37f*Mathf.Abs(Mathf.Sin(i)),.1f*Mathf.Sin(i*3+progress*7));
                        Glow(fleck,.09f*h,new Color(.92f,.69f,.45f),.15f*energy);
                        Ray(fleck,fleck+Axis(i+progress*6)*h*.035f,h*.009f,0,Gold,.75f*energy);
                    }
                }
                if(!struck[k]||t<1.4f)continue;
                float age=t-1.4f,burst=1-Ramp(.08f,.42f,age);
                Glow(end,h*.46f,Gold,burst*.85f);
                Cross(end+Vector2.up*h*.067f,.37f*h,burst);
                if(still||age>.55f)continue;
                float f=Ramp(0,.53f,age);
                if(wings[k].x>0)
                {
                    // Separate trails lift from both pinions and the breastplate.
                    // Stagger their release so the silhouette breaks up from within.
                    for(int j=0;j<72;j++)
                    {
                        float u=Ramp(.15f*Mathf.Repeat(j*.618034f,1),.51f,age);
                        if(u<=0||u>=1)continue;
                        float side=j%2==0?1:-1;
                        float span=j%3==0?.055f:.13f+.21f*Mathf.Repeat(j*.41421f,1);
                        var root=Vector2.Scale(wings[k],new Vector2(side*span,.025f+.09f*Mathf.Sin(j*2.14f)-span*.19f));
                        var drift=h*new Vector2(side*(.06f+span)*u+.035f*Mathf.Sin(9*u+j),u*(.24f+.37f*span));
                        var tip=end+root+drift;
                        float a=Mathf.Sin(u*Mathf.PI);
                        Glow(tip,h*.073f,Smoke,a*.52f);
                        Ray(tip,tip+Axis(1.57f-side*.65f+u*Mathf.Sin(j))*h*.094f,h*.014f*a,0,
                            j%4==0?new Color(.66f,.22f,.91f):Smoke,a,0);
                    }
                }
                for(int i=0;i<48;i++)
                {
                    Vector2 d=Axis(i*2.4f);
                    float scatter=.25f+.74f*Mathf.Abs(Mathf.Sin(i*23.51f));
                    Vector2 p=end+(d*(.11f+.37f*f)*scatter+new Vector2(f*.42f,f*.24f))*h;
                    Glow(p,h*(.02f+.063f*f),i%2==0?Smoke:Color.black,(1-f)*.84f);
                    var dust=feet[k]+new Vector2((d.x+.36f)*f*.57f,Mathf.Abs(d.y)*.18f*Mathf.Sin(f*3))*h*scatter;
                    if(i%3==0)Glow(dust,h*.13f,new Color(.83f,.62f,.34f),.32f*(1-f));
                    Ray(dust,dust+d*h*.024f,h*.006f,0,Gold,1-f);
                }
            }
        }
    }
}
