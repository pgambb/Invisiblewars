using System;
using System.Collections;
using System.Collections.Generic;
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
            var notices=new List<RectTransform>();
            var reactions=new Dictionary<T.Unit,(float start,int hp)>();
            var shownHealth=new Dictionary<T.Unit,int>();
            for(int i=0;i<shot.hp.Length;i++)shownHealth[t.Foes[i]]=shot.hp[i];

            Vector2 Foot(T.Unit unit)=>cast[unit].Foot;
            Vector2 Center(T.Unit unit){
                var p=cast[unit].Foot;
                return new Vector2(p.x,p.y+.106f*p.z);
            }
            var firstTarget=Center(hits[0].target);
            var secondTarget=hits.Length>1?Center(hits[1].target):firstTarget;
            Vector2 ground=Vector2.zero;
            if(ball)
            {
                var formation=shot.formation.Length==0?hits.Select(c=>c.target).ToArray():shot.formation;
                foreach(var unit in formation)ground+=Foot(unit);
                ground/=formation.Length;
            }
            float castAspect=theater.rect.height/Mathf.Max(1,theater.rect.width);
            var timings=new float[hits.Length];
            for(int i=0;i<hits.Length;i++)
                timings[i]=still?.08f:ball?WatchChainView.SlamTime+WatchChainView.WaveDelay(ground,Foot(hits[i].target),castAspect):
                    i==0?WatchChainView.WhipContact:WatchChainView.WhipSecond;
            var schedule=Enumerable.Range(0,hits.Length).OrderBy(i=>timings[i]).ToArray();
            float duration=still?1.12f:ball?3.12f:hits.Length>1?2.37f:1.85f;
            float time=0;
            bool frozen=false,slamSound=false,quieted=false;
            int last=-1,shown=0;

            void Feedback(T.Unit unit,int damage,string status,bool cover=false){
                var p=cast[unit].Foot;
                int hp=shownHealth[unit]=Mathf.Max(0,shownHealth[unit]-damage);
                SetHealth(unit,hp);
                if(damage>0)reactions[unit]=(time,hp);
                string number=damage>0?$"−{damage} HP":status=="Evaded"?"":"0 HP";
                string line=number+(status.Length==0?"":number.Length==0?status:" · "+status);
                notices.Add(WatchNotice(line,p.x,Mathf.Min(.965f,p.y+.366f*p.z)-(cover?.066f:0),
                    Mathf.Clamp(.0104f*line.Length,.087f,.208f)));
            }
            void React(T.Unit unit,int hp,float age){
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
            try
            {
                foreach(var c in hits)if(c.stunned)waitingForChainHit.Add(c.target);
                view.Initialize(ball);
                view.SetContacts(hits.Select(c=>Center(c.target)).ToArray(),timings,hits.Select(c=>c.damage>0).ToArray());
                sound.clip=Resources.Load<AudioClip>("PrototypeAudio/Drubles/"+shot.id);
                var whipImpact=ball?null:Resources.Load<AudioClip>("PrototypeAudio/CleaveImpact");
                sound.volume=prototypeAudio.MusicMuted?0:prototypeAudio.MusicVolume;
                if(sound.clip&&!still)sound.Play();
                while(time<duration)
                {
                    if(MenuIsOpen||Time.timeScale==0){
                        if(!frozen)sound.Pause();
                        frozen=true;
                        yield return null;
                        continue;
                    }
                    if(frozen){sound.UnPause();frozen=false;}
                    float d=still?(ball?WatchChainView.SlamTime:WatchChainView.WhipContact):time;
                    if(ball&&!still&&sound.clip&&!quieted&&d>=1.17f)
                    {
                        sound.Stop();
                        quieted=true;
                    }
                    if(ball&&!still&&sound.clip&&!slamSound&&d>=WatchChainView.SlamTime)
                    {
                        sound.Play();
                        sound.time=1.23f;
                        slamSound=true;
                    }
                    float frameTime=d*30;
                    if(ball)
                        frameTime=d<.44f?Mathf.Lerp(0,15,Mathf.InverseLerp(0,.44f,d)):
                            d<1.36f?Mathf.Lerp(15,36,Mathf.InverseLerp(.44f,1.36f,d)):
                            d<WatchChainView.SlamTime?Mathf.Lerp(36,46,Mathf.InverseLerp(1.36f,WatchChainView.SlamTime,d)):
                            Mathf.Lerp(46,frames-1,Mathf.InverseLerp(WatchChainView.SlamTime,3.04f,d));
                    else if(hits.Length==1&&d>WatchChainView.WhipContact)
                        frameTime=Mathf.Lerp(23,frames-1,Mathf.InverseLerp(WatchChainView.WhipContact,1.72f,d));
                    int frame=Mathf.Min(frames-1,(int)frameTime);
                    string key=shot.id+frame.ToString("00");
                    var pose=WatchAssets.Pose(key);
                    if(last!=frame)
                    {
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
                    view.Animate(d,still,ratio,Project(pose.x,pose.y),foot,firstTarget,secondTarget,ground,hits.Length>1);
                    if(ball&&!still)
                    {
                        float age=d-WatchChainView.SlamTime;
                        float impulse=age<0?0:.0038f*Mathf.Sin(78*age)*(1-Mathf.Clamp01(age/.24f));
                        battleStage.SetWatchPressure(ground,0,0,impulse);
                    }
                    hero.BurdenAura?.Track(foot,height*.36f,view.GripEnd,Project(pose.fx,pose.fy));
                    if(shot.spent>0)hero.BurdenAura?.Release(still?time:d,timings[0]);
                    while(shown<schedule.Length&&time>=timings[schedule[shown]])
                    {
                        int i=schedule[shown++];
                        var c=hits[i];
                        view.MarkContact(i);
                        waitingForChainHit.Remove(c.target);
                        if(i==1&&!ball&&!still&&whipImpact&&(c.damage>0||c.covered>0))
                            sound.PlayOneShot(whipImpact,.65f);
                        string effect=c.evaded?"Evaded":c.guarded?"Guarded":c.stunned?"Stunned":
                            c.stunResisted?"Stun resisted":c.damage==0&&c.covered==0?"Absorbed":"";
                        if(c.guardLowered)effect+=(effect==""?"":" · ")+"Guard −1";
                        Feedback(c.target,c.damage,effect);
                        if(c.covered>0)Feedback(c.cover,c.covered,"Cover",true);
                    }
                    foreach(var reaction in reactions)
                        React(reaction.Key,reaction.Value.hp,time-reaction.Value.start);
                    yield return null;
                    float limit=ball&&!still&&time<WatchChainView.SlamTime?WatchChainView.SlamTime:duration;
                    if(shown<schedule.Length)limit=Mathf.Min(limit,timings[schedule[shown]]);
                    time=Mathf.Min(limit,time+Mathf.Min(.045f,Time.unscaledDeltaTime));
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
        Vector2 hand,tip,center,crash;
        Vector2[] contactPoints;
        float[] contactTimes;
        bool[] contactHits,delivered,aligned;
        float clock,ratio,slack,whipBend;
        bool ball,still;
        internal const float WhipContact=.78f,WhipSecond=1.49f,SlamTime=1.97f;
        const float ShockSpeed=1.8f,GroundDepth=.40f,BallSize=.245f,BallRadius=.091f;
        internal Vector2 GripEnd=>new(tip.x*ratio,tip.y);
        internal Vector2 SlamPoint=>new(crash.x*ratio,crash.y);
        internal float CrashTime=>SlamTime;
        internal float TimeInCast=>clock;
        internal bool AtTarget(int index)=>delivered[index];
        internal bool AlignedAtContact(int index)=>aligned[index];
        internal bool BallAtGround=>ball&&rock.enabled&&Vector2.Distance(center-Up*BallRadius,crash)<.017f;
        internal void MarkContact(int index)
        {
            delivered[index]=true;
            aligned[index]=still||ball||Vector2.Distance(center,Field(contactPoints[index]))<.045f;
        }
        internal static float WaveDelay(Vector2 origin,Vector2 target,float aspect)
        {
            var delta=target-origin;
            return new Vector2(delta.x/aspect,delta.y/GroundDepth).magnitude/ShockSpeed;
        }
        internal void SetContacts(Vector2[] points,float[] times,bool[] hits)
        {
            contactPoints=points;
            contactTimes=times;
            contactHits=hits;
            delivered=new bool[points.Length];
            aligned=new bool[points.Length];
        }
        Vector2 Field(Vector2 point)=>new(point.x/ratio,point.y);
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
        static Vector2 Bezier(Vector2 a,Vector2 b,Vector2 c,Vector2 d,float p)
        {
            var first=Vector2.Lerp(a,b,p);
            var middle=Vector2.Lerp(b,c,p);
            var last=Vector2.Lerp(c,d,p);
            return Vector2.Lerp(Vector2.Lerp(first,middle,p),Vector2.Lerp(middle,last,p),p);
        }

        internal void Animate(float d,bool reduced,float aspect,Vector2 grip,Vector2 foot,
            Vector2 primary,Vector2 secondary,Vector2 ground,bool pair)
        {
            ratio=aspect;clock=d;still=reduced;
            hand=Field(grip);
            var origin=Field(foot);
            var rest=hand-Up*.049f;
            float P(float start,float end)=>Mathf.InverseLerp(start,end,d);
            slack=.009f;
            whipBend=0;
            if(ball)
            {
                crash=Field(ground);
                var groundBall=crash+Up*BallRadius;
                var orbit=origin+new Vector2(.134f,.245f);
                Vector2 Swing(float phase)=>orbit+Vector2.Scale(Dir(phase),new Vector2(.179f,.141f));
                float windup=P(.43f,1.36f);
                float angle=-Mathf.PI*.5f-3*Mathf.PI*(.35f*windup+.65f*windup*windup);
                var atFeet=Swing(-Mathf.PI*.5f);
                var crest=Swing(-Mathf.PI*3.5f);
                if(d<.43f)center=Arc(atFeet-new Vector2(.057f,.009f),atFeet,Ease(P(0,.43f)),.013f);
                else if(d<1.36f)center=Swing(angle);
                else if(d<SlamTime)
                {
                    float p=P(1.36f,SlamTime);
                    var apex=new Vector2(Mathf.Lerp(crest.x,groundBall.x,.67f),Mathf.Max(crest.y+.20f,groundBall.y+.22f));
                    center=Bezier(crest,crest+new Vector2(.27f,.023f),apex,groundBall,p);
                }
                else
                {
                    float recovery=Ease(P(SlamTime+.20f,3.05f));
                    center=Arc(groundBall,atFeet, recovery,.068f);
                    center.y+=.027f*Mathf.Sin(Mathf.PI*P(SlamTime,SlamTime+.20f));
                }
                float margin=BallSize*.48f;
                center.x=Mathf.Clamp(center.x,margin,1/ratio-margin);
                center.y=Mathf.Clamp(center.y,margin,1-margin);
                float roll=d<SlamTime?
                    Mathf.Lerp(-35,-720,windup)* (1-Ease(P(1.36f,SlamTime))) -720*Ease(P(1.36f,SlamTime)):
                    -720-180*Ease(P(SlamTime+.20f,3.05f));
                PlacePart(rock,center,BallSize,roll);
                float opacity=Ease(P(0,.15f))*(1-Ease(P(2.96f,3.12f)));
                rock.color=new Color(1,1,1,opacity);
                rock.enabled=opacity>.001f;
                tip=Vector2.Lerp(rest,Vector2.MoveTowards(center,hand,BallSize*.36f),opacity);
                slack+=.027f*(1-P(.43f,1.36f))+.034f*Mathf.Sin(Mathf.PI*P(SlamTime,3.11f));
            }
            else
            {
                var target=Field(primary);
                var other=Field(secondary);
                var rear=origin+new Vector2(-.158f,.184f);
                var crest=origin+new Vector2(.015f,.351f);
                var direction=new Vector2(Mathf.Sign(target.x-crest.x),.12f).normalized;
                if(d<.36f)center=Arc(rest,rear,Ease(P(0,.36f)),.035f);
                else if(d<.52f)center=Arc(rear,crest,Ease(P(.36f,.52f)),.032f);
                else if(d<WhipContact)
                    center=Bezier(crest,crest+direction*.145f,target-direction*.10f,target,P(.52f,WhipContact));
                else if(pair&&d<WhipSecond)
                {
                    float p=P(WhipContact,WhipSecond);
                    var through=target+direction*.235f;
                    var across=new Vector2(other.x+direction.x*.12f,Mathf.Max(target.y,other.y)+.32f);
                    center=Bezier(target,through,across,other,p);
                    whipBend=.14f*Mathf.Sin(Mathf.PI*p);
                }
                else
                {
                    float p=P(pair?WhipSecond:WhipContact,pair?2.17f:1.74f);
                    var last=pair?other:target;
                    var follow=pair?new Vector2(-direction.x*.06f,-.14f):direction*.19f;
                    center=Bezier(last,last+follow,rest-Up*.09f,rest,Ease(p));
                    slack+=.075f*Mathf.Sin(Mathf.PI*p);
                }
                tip=center;
                slack+=.042f*(1-P(.46f,WhipContact));
            }
            Vector2 aim=(tip-hand).normalized;
            float hookSize=ball?.043f:.062f;
            PlacePart(hook,tip+aim*hookSize*.26f,hookSize,Vector2.SignedAngle(Vector2.down,aim));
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
            if(ball&&!still)
            {
                float age=clock-SlamTime;
                Burst(mesh,crash,age,true);
                if(age>=0&&age<.52f)
                {
                    float radius=Mathf.Max(.014f,ShockSpeed*age);
                    float alpha=1-age/.52f;
                    for(int i=0;i<48;i++)
                    {
                        Vector2 a=Vector2.Scale(Dir(i*Mathf.PI/24),new Vector2(1,GroundDepth));
                        Vector2 b=Vector2.Scale(Dir((i+1)*Mathf.PI/24),new Vector2(1,GroundDepth));
                        Quad(mesh,crash+a*radius,crash+b*radius,crash+b*(radius+.027f),crash+a*(radius+.027f),
                            new Color(.89f,.73f,.46f,.30f*alpha));
                        Line(mesh,crash+a*(radius+.009f),crash+b*(radius+.009f),.005f,new Color(1,.88f,.61f,.76f*alpha));
                    }
                    if(age<.12f)Burst(mesh,crash,age*2.6f,false);
                }
            }
            if(contactPoints!=null)
                for(int i=0;i<contactPoints.Length;i++)
                    if(contactHits[i])Burst(mesh,Field(contactPoints[i]),clock-contactTimes[i],false);
            int n=Mathf.Clamp(Mathf.RoundToInt((Vector2.Distance(hand,tip)+slack+whipBend*.6f)*63),3,150);
            Vector2 Point(float f)=>Vector2.Lerp(hand,tip,f)+Up*((whipBend-slack)*Mathf.Sin(Mathf.PI*f)
                +whipBend*.24f*Mathf.Sin(2*Mathf.PI*f));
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
