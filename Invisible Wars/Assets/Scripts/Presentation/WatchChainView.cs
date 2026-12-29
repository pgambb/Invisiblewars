using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using T=InvisibleWars.TriviaBattle.Tactical;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        RectTransform WatchNotice(string message,float x,float y,float width)
        {
            x=Mathf.Clamp(x,width*.5f+.01f,.99f-width*.5f);
            var panel=GearPanel(layoutScreen,"Watchman result",x-width*.5f,y-.026f,x+width*.5f,y+.026f,new Color(.025f,.052f,.10f,.95f));
            var text=ShopText(panel,message,.02f,.04f,.98f,.96f,29,RpgUi.Gold);
            text.fontStyle=TMPro.FontStyles.Bold;
            foreach(var graphic in panel.GetComponentsInChildren<Graphic>())graphic.raycastTarget=false;
            return panel;
        }

        readonly System.Collections.Generic.HashSet<T.Unit> waitingForChainHit=new();

        IEnumerator PresentChain(T.Shot shot,int frames)
        {
            var t=tactics;
            bool ball=shot.id=="Ball",still=reduceStoryMotion;
            var hits=shot.contacts.OrderByDescending(c=>c.primary).ToArray();
            var hero=cast[t.Hero];
            var img=hero.Image;
            var original=img.texture;
            var tex=new Texture2D(2,2,TextureFormat.RGBA32,false);
            var sound=img.gameObject.AddComponent<AudioSource>();
            var view=new GameObject("Watchman chain",typeof(RectTransform),typeof(CanvasRenderer),typeof(WatchChainView)).GetComponent<WatchChainView>();
            view.transform.SetParent(theater,false);
            RpgUi.Place(view.rectTransform,0,0,1,1);
            view.raycastTarget=false;
            var notices=new System.Collections.Generic.List<RectTransform>();
            float first=ball?1.49f:.78f,second=ball?1.85f:1.49f;
            float duration=still?1.15f:ball?2.78f:2.37f;
            float time=0;
            bool frozen=false;
            int last=-1,shown=0;
            Vector2 Center(T.ChainContact c){
                var p=cast[c.target].Foot;
                return new Vector2(p.x,p.y+.106f*p.z);
            }
            void Feedback(T.Unit unit,int damage,int hp,string status,int row){
                var p=cast[unit].Foot;
                SetHealth(unit,hp);
                string number=damage>0?$"−{damage} HP":status=="Evaded"?"":"0 HP";
                string line=number+(status.Length==0?"":number.Length==0?status:" · "+status);
                notices.Add(WatchNotice(line,p.x,Mathf.Min(.965f,p.y+.366f*p.z)+(row==2?-.066f:0),
                    Mathf.Clamp(.0104f*line.Length,.087f,.208f)));
            }
            void React(T.Unit unit,int damage,int hp,float age){
                if(damage<=0)return;
                var figure=cast[unit];
                var p=figure.Foot;
                if(figure.Ward&&unit.WardTier==0)RemoveWard(figure,false);
                if(hp<=0&&figure.Fall?.Length>0){
                    int i=still?figure.Fall.Length-1:Mathf.Min(figure.Fall.Length-1,(int)(age*13));
                    figure.Image.texture=figure.Fall[i]??figure.Idle;
                }else if(age<.37f&&!still){
                    WatchHurt(figure,age);
                    p.x+=.017f*Mathf.Sin(Mathf.PI*age/.37f);
                }else figure.Image.texture=figure.Idle;
                Position(figure,p);
            }
            try{
                foreach(var c in hits)if(c.stunned)waitingForChainHit.Add(c.target);
                view.Initialize(ball);
                sound.clip=Resources.Load<AudioClip>("PrototypeAudio/Drubles/"+shot.id);
                sound.volume=prototypeAudio.MusicMuted?0:prototypeAudio.MusicVolume;
                if(sound.clip&&!still)sound.Play();
                while(time<duration){
                    if(MenuIsOpen||Time.timeScale==0){
                        if(!frozen)sound.Pause();
                        frozen=true;
                        yield return null;
                        continue;
                    }
                    if(frozen){sound.UnPause();frozen=false;}
                    float d=still?first:time;
                    int frame=Mathf.Min(frames-1,(int)(30*d));
                    string key=shot.id+frame.ToString("00");
                    var pose=WatchAssets.Pose(key);
                    if(last!=frame){
                        tex.LoadImage(File.ReadAllBytes(Path.Combine(WatchAssets.Root,"Drubles",key+".png")),false);
                        img.texture=tex;
                        last=frame;
                    }
                    var foot=hero.Foot;
                    float height=ActorHeight*foot.z,ratio=theater.rect.height/Mathf.Max(1,theater.rect.width);
                    float scale=height/720f;
                    RpgUi.Place(img.rectTransform,foot.x-300*scale*ratio,foot.y-200*scale,
                        foot.x+(tex.width-300)*scale*ratio,foot.y+520*scale);
                    Vector2 Project(float x,float y)=>new(foot.x+(x-300)*scale*ratio,foot.y+(520-y)*scale);
                    Vector2 hand=Project(pose.x,pose.y);
                    view.Animate(d,still,ratio,hand,foot,Center(hits[0]),hits.Length>1?Center(hits[1]):Center(hits[0]),
                        hits.Length>1,first,second,hits[0].damage>0,hits.Length>1&&hits[1].damage>0);
                    if(ball&&!still){
                        float age=d-(d<first?.43f:d<second||hits.Length==1?first:second);
                        if(d>=view.CrashTime)age=d-view.CrashTime;
                        float impulse=age<0?0:.0026f*Mathf.Sin(86*age)*(1-Mathf.Clamp01(age/.16f));
                        battleStage.SetWatchPressure(view.GripEnd,0,0,impulse);
                    }
                    hero.BurdenAura?.Track(foot,height*.36f,view.GripEnd,Project(pose.fx,pose.fy));
                    if(shot.spent>0)hero.BurdenAura?.Release(d,first);
                    for(int i=0;i<hits.Length;i++){
                        var c=hits[i];
                        float age=still?time:d-(i==0?first:second);
                        if(age<0)continue;
                        if(shown==i){
                            waitingForChainHit.Remove(c.target);
                            string effect=c.evaded?"Evaded":c.stunned?"Stunned":"";
                            if(c.guardLowered)effect+=(effect==""?"":" · ")+"Guard −1";
                            Feedback(c.target,c.damage,c.remaining,effect,i);
                            if(c.covered>0)Feedback(c.cover,c.covered,c.coverRemaining,"Cover",2);
                            shown++;
                        }
                        if(c.covered>0)React(c.cover,c.covered,c.coverRemaining,age);
                        React(c.target,c.damage,c.remaining,age);
                    }
                    yield return null;
                    time+=Mathf.Min(.045f,Time.unscaledDeltaTime);
                }
            }finally{
                if(ball&&!still)battleStage.SetWatchPressure(Vector2.zero,0,0,0);
                waitingForChainHit.Clear();
                foreach(var label in notices)if(label)Destroy(label.gameObject);
                if(img){img.texture=original;Position(hero,hero.Foot);}
                foreach(var pair in cast)if(pair.Key!=t.Hero&&pair.Key.Alive&&pair.Value.Image){
                    pair.Value.Image.texture=pair.Value.Idle;
                    Position(pair.Value,pair.Value.Foot);
                }
                if(view)Destroy(view.gameObject);
                Destroy(tex);
                Destroy(sound);
            }
        }
    }

    // Coordinates use stage height as one unit, so every link retains its
    // proportions when the canvas or the window changes aspect ratio.
    internal sealed class WatchChainView : MaskableGraphic
    {
        static Texture2D hookArt,rockArt;
        RawImage hook,rock;
        Vector2 hand,tip,center,origin,target,other,ground,crash;
        float clock,ratio,slack,first,second,shatter;
        bool ball,two,still,landed,alsoLanded;
        internal Vector2 GripEnd=>new(tip.x*ratio,tip.y);
        internal float CrashTime=>shatter;
        internal float TimeInCast=>clock;
        internal bool AtTarget(int index)=>clock>=(index==0?first:second)&&Vector2.Distance(center,index==0?target:other)<.002f;
        static readonly Color Gold=new(1,.75f,.25f);
        static readonly Color Ink=new(.066f,.071f,.097f);
        static readonly Color Steel=new(.84f,.82f,.75f);
        static readonly Vector2 Up=Vector2.up;

        RawImage SpritePart(string key,ref Texture2D art){
            if(!art){
                art=new Texture2D(2,2,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
                art.LoadImage(File.ReadAllBytes(Path.Combine(WatchAssets.Root,"Drubles",key+".png")),true);
            }
            var image=new GameObject(key,typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            image.transform.SetParent(transform,false);
            image.raycastTarget=false;
            image.texture=art;
            return image;
        }
        internal void Initialize(bool isBall){
            ball=isBall;
            if(ball)rock=SpritePart("Limestone",ref rockArt);
            hook=SpritePart("HookTip",ref hookArt);
        }
        void PlacePart(RawImage part,Vector2 p,float size,float angle){
            float r=size*.5f;
            RpgUi.Place(part.rectTransform,(p.x-r)*ratio,p.y-r,(p.x+r)*ratio,p.y+r);
            part.rectTransform.localRotation=Quaternion.Euler(0,0,angle);
        }
        static float Ease(float p)=>p*p*(3-2*p);
        static Vector2 Arc(Vector2 a,Vector2 b,float p,float lift)=>
            Vector2.Lerp(a,b,p)+Up*(4*p*(1-p)*lift);
        internal void Animate(float d,bool reduced,float aspect,Vector2 grip,Vector2 foot,
            Vector2 a,Vector2 b,bool pair,float primaryTime,float secondaryTime,bool hitA,bool hitB){
            ratio=aspect;clock=d;two=pair;still=reduced;first=primaryTime;second=secondaryTime;
            landed=hitA;alsoLanded=hitB;
            Vector2 Field(Vector2 p)=>new(p.x/ratio,p.y);
            hand=Field(grip);origin=Field(foot);target=Field(a);other=Field(b);
            float P(float start,float end)=>Mathf.InverseLerp(start,end,d);
            Vector2 rest=hand-Up*.049f;
            ground=origin+new Vector2(.174f,.012f);
            var rear=origin+new Vector2(-.158f,.184f);
            var crest=origin+new Vector2(.015f,.351f);
            var last=two?other:target;
            shatter=two?2.13f:1.96f;
            crash=new Vector2(Mathf.Clamp(last.x+.065f,.132f,1/ratio-.132f),last.y-.036f);
            slack=.009f;
            if(ball){
                float emerge=Ease(P(.43f,.94f));
                var lifted=origin+new Vector2(.148f,.188f);
                var crown=origin+new Vector2(-.029f,.377f);
                if(d<.43f)center=Arc(rest,ground,Mathf.Pow(P(.04f,.43f),2),.048f);
                else if(d<.94f)center=Arc(ground,lifted,emerge,-.011f);
                else if(d<1.24f)center=Arc(lifted,crown,Ease(P(.94f,1.24f)),.046f);
                else if(d<first)center=Arc(crown,target,Mathf.Pow(P(1.24f,first),1.65f),.052f);
                else if(two&&d<second)center=Arc(target,other,P(first+.075f,second),.086f);
                else center=Arc(last,crash,Mathf.Pow(P((two?second:first)+.075f,shatter),1.7f),.013f);
                float size=.298f*emerge;
                rock.enabled=d>.43f&&d<shatter;
                // The leading edge makes contact. Keep the struck actor visible.
                var surface=Vector2.MoveTowards(center,hand,size*.25f*P(1.29f,first)*(1-P(two?second:first,shatter)));
                PlacePart(rock,surface,size,still?-45:-265*d*d*.55f);
                tip=Vector2.MoveTowards(surface,hand,size*.31f);
                if(d>shatter)tip=Arc(crash,rest,Ease(P(shatter,shatter+.44f)),.084f);
                slack+=.036f*(1-emerge)+.055f*Mathf.Sin(Mathf.PI*P(shatter,shatter+.44f));
            }else{
                if(d<.34f)center=Arc(rest,rear,Ease(P(0,.34f)),.03f);
                else if(d<.52f)center=Arc(rear,crest,P(.34f,.52f),.033f);
                else if(d<first)center=Arc(crest,target,Mathf.Pow(P(.52f,first),1.7f),.055f);
                else if(two&&d<second){
                    float p=P(first+.08f,second);
                    var redirect=Vector2.Lerp(hand,Vector2.Lerp(target,other,.5f),.55f)+Up*.166f;
                    center=p<.5f?Arc(target,redirect,Ease(2*p),.04f):Arc(redirect,other,Mathf.Pow(p*2-1,1.65f),.02f);
                    slack+=.085f*Mathf.Sin(Mathf.PI*p);
                }else center=Arc(last,rest,Ease(P(two?second+.09f:first+.12f,2.12f)),-.058f);
                tip=center;
                slack+=.042f*(1-P(.46f,first))+.069f*Mathf.Sin(Mathf.PI*P(two?second:first,2.12f));
            }
            Vector2 aim=(tip-hand).normalized;
            float hookSize=ball?.066f:.062f;
            PlacePart(hook,tip+aim*hookSize*.31f,hookSize,Vector2.SignedAngle(Vector2.down,aim));
            SetVerticesDirty();
        }

        void Quad(VertexHelper m,Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color color){
            var r=rectTransform.rect;int i=m.currentVertCount;
            // A capture or a live resize can run between Update and Canvas rebuild.
            float sx=ratio*r.width/Mathf.Max(1,r.height);
            a.x*=sx;b.x*=sx;c.x*=sx;d.x*=sx;
            m.AddVert(r.min+a*r.height,color,Vector2.zero);m.AddVert(r.min+b*r.height,color,Vector2.zero);
            m.AddVert(r.min+c*r.height,color,Vector2.zero);m.AddVert(r.min+d*r.height,color,Vector2.zero);
            m.AddTriangle(i,i+1,i+2);m.AddTriangle(i,i+2,i+3);
        }
        void Line(VertexHelper m,Vector2 a,Vector2 b,float width,Color color){
            Vector2 n=Vector2.Perpendicular((b-a).normalized)*width*.5f;
            Quad(m,a-n,a+n,b+n,b-n,color);
        }
        static Vector2 Dir(float angle)=>new(Mathf.Cos(angle),Mathf.Sin(angle));
        void Burst(VertexHelper m,Vector2 at,float age,bool earth){
            if(still||age<0||age>.49f)return;
            float f=age/.49f;
            for(int i=0;i<22;i++){
                var dir=Dir(i*2.4f);
                if(earth)dir.y=Mathf.Abs(dir.y)*1.44f;
                var p=at+dir*((.025f+.16f*f)*(.52f+.12f*(i%5)))-Up*f*f*.138f;
                var tint=earth?new Color(.69f,.54f,.39f,1-f):new Color(1,.76f,.31f,1-f);
                if(earth){
                    var radius=(.005f+.004f*(i%4))*(1-f)*(at==crash?2.45f:1);
                    if(at==crash)p+=dir*.046f;
                    var x=Dir(i+5*f)*radius;
                    var y=Vector2.Perpendicular(x);
                    Quad(m,p-x,p+y,p+x*.64f,p-y,tint);
                    Quad(m,p-x,p+y,p+x*.64f,p,new Color(.91f,.82f,.69f,1-f));
                    Line(m,p-x*1.9f,p+x*1.9f,.04f,new Color(.91f,.76f,.57f,.18f*(1-f)));
                }else Quad(m,p,p+Vector2.Perpendicular(dir)*.0028f,p+dir*(1-f)*(.019f+.01f*(i%4)),p-Vector2.Perpendicular(dir)*.0028f,tint);
            }
        }
        protected override void OnPopulateMesh(VertexHelper mesh){
            mesh.Clear();
            if(!hook)return;
            if(ball){
                Burst(mesh,ground,clock-.42f,true);
                Burst(mesh,ground,clock-.67f,true);
                Burst(mesh,crash,clock-shatter,true);
                if(!still&&clock>1.26f&&clock<shatter){
                    var tail=(hand-center).normalized;
                    for(int j=-2;j<=2;j++){
                        var p=center+Vector2.Perpendicular(tail)*(.035f*j);
                        var edge=Vector2.Perpendicular(tail)*.006f;
                        Quad(mesh,p-edge,p+edge,p+tail*(.32f-.022f*j*j),p-edge,new Color(1,.83f,.56f,.47f));
                    }
                }
            }
            if(landed)Burst(mesh,target,clock-first,false);
            if(two&&alsoLanded)Burst(mesh,other,clock-second,false);
            int n=Mathf.Clamp(Mathf.RoundToInt((Vector2.Distance(hand,tip)+slack)*63),3,150);
            Vector2 Point(float f)=>Vector2.Lerp(hand,tip,f)-Up*(slack*Mathf.Sin(Mathf.PI*f));
            for(int i=0;i<n;i++){
                var a=Point(i/(float)n);var b=Point((i+1f)/n);
                var tangent=(b-a).normalized;
                var normal=Vector2.Perpendicular(tangent);
                var start=a-tangent*.003f;var end=b+tangent*.003f;
                var metal=i%6==0?Gold:Steel;
                if(i%2!=0){
                    Line(mesh,start,end,.007f,Ink);
                    Line(mesh,start,end,.0037f,metal);
                    continue;
                }
                Vector2 middle=(start+end)*.5f;
                Vector2 Link(float angle)=>middle+(end-start)*(.5f*Mathf.Cos(angle))+normal*(.0052f*Mathf.Sin(angle));
                for(int pass=0;pass<2;pass++){
                    var prev=Link(0);
                    for(int k=1;k<=10;k++){
                        var next=Link(k*.628319f);
                        Line(mesh,prev,next,pass==0?.0062f:.0031f,pass==0?Ink:k<=5?metal:Color.Lerp(metal,Ink,.42f));
                        prev=next;
                    }
                }
            }
        }
    }
}
