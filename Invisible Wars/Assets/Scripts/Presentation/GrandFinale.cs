using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using T=InvisibleWars.TriviaBattle.Tactical;

namespace InvisibleWars
{
    internal sealed partial class LyreLight
    {
        internal Vector2[] finaleTargets;
        internal int lead;
        internal float[] accents;
        internal float clock,release,scale;

        void DrawFinale(Vector2 origin,float height)
        {
            var rect=rectTransform.rect;
            float h=height*scale;
            float age=clock-release;
            bool hit=finaleTargets.Length>0;
            float build=Mathf.Clamp01(clock/release);
            float tail=1-Mathf.SmoothStep(0,1,Mathf.Max(0,age)/(hit?.56f:.14f));
            float pulse=0;
            Color Warm(float a)=>new(1,.68f,.12f,a);
            Color Light(float a)=>new(1,.985f,.81f,a);
            void Glow(Vector2 p,float r,float opacity)
            {
                for(int i=1;i<=5;i++)Ring(p,r*i/5,Warm(opacity*(6-i)*.056f),0,1,1,16);
            }
            void Spark(Vector2 p,float size,float opacity)
            {
                var x=Vector2.right*size;var y=Vector2.up*size;
                Face(p-x,p+y*.18f,p+x,Light(opacity));Face(p-x,p-y*.18f,p+x,Light(opacity));
                Face(p-y,p+x*.16f,p+y,Light(opacity));Face(p-y,p-x*.16f,p+y,Light(opacity));
            }
            void Note(Vector2 p,float s,float opacity)
            {
                var up=new Vector2(.2f,1)*s;var side=Vector2.right*s;
                var stem=p+side*.65f;var tip=stem+up*2.9f;
                Glow(p,s*2.55f,opacity);
                for(int pass=0;pass<2;pass++){
                    var c=pass==0?new Color(.6f,.28f,.025f,opacity):Light(opacity);
                    float w=pass==0?.32f:.16f;
                    Ring(p,s*(.68f+w),c,0,.72f,1,12);
                    Stroke(stem,tip,w*s,c);
                    Stroke(tip,tip+side*.96f-up*.58f,w*1.32f*s,c);
                    Stroke(tip+side*.96f-up*.58f,tip+side*.97f-up*1.27f,w*s,c);
                }
            }
            for(int i=0;i<accents.Length;i++){
                float beat=clock-accents[i];
                if(beat<0)continue;
                pulse=Mathf.Max(pulse,1-beat/.145f);
                if(beat<.27f&&!reduced)
                    Ring(origin,h*(.024f+beat*(.32f+.06f*i)),Light((1-beat/.27f)*(.32f+.08f*i)),h*.0016f,.76f);
            }
            float power=(.18f+build*.54f+pulse*.28f)*tail;
            Glow(origin,h*(.044f+.049f*power),power);
            for(int i=0;i<7;i++){
                float stringPulse=Mathf.Clamp01(1-Mathf.Abs(i/6f-build)*4);
                var a=origin+new Vector2((i-3)*.0036f,-.016f)*h;
                Stroke(a,a+new Vector2(-.002f,.032f)*h,h*(.00056f+.00055f*stringPulse),Light(power*(.4f+.6f*stringPulse)));
            }
            for(int i=0;i<22&&!reduced;i++){
                float phase=Mathf.Repeat(clock*1.6f+i*.618f,1);
                Spark(origin+Angle(i*2.4f)*h*phase*(.053f+.11f*build),h*.009f*power,Mathf.Sin(phase*Mathf.PI)*power);
            }
            float travel=reduced?0:Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.04f,.32f,age));
            var center=origin+new Vector2(-.038f,-.068f)*h;
            for(int i=0;i<5;i++){
                float alpha=Mathf.SmoothStep(0,1,(clock-accents[Mathf.Min(i,accents.Length-1)]*.62f+.04f)/.09f)*tail;
                float angle=i*1.256637f+(reduced?0:build*2.5f);
                Vector2 Orbit(float a)=>center+Vector2.Scale(Angle(a),new Vector2(.158f,.122f))*h;
                var p=Orbit(angle);
                if(!reduced)for(int j=1;j<=12;j++)
                    Stroke(Orbit(angle-j*.047f),Orbit(angle-(j-1)*.047f),h*.0026f,Warm(alpha*(1-j/13f)*(1-travel)));
                if(hit)p=Vector2.Lerp(p,new Vector2(rect.xMax,origin.y+h*(i-2)*.106f),travel);
                Note(p,h*.012f,alpha);
                if(age>0&&!reduced)for(int j=0;j<5;j++)Spark(p+Angle(j*1.26f)*age*h*.17f,h*.007f,alpha);
            }
            if(!hit||age<-.105f)return;
            float flash=Mathf.Clamp01(1-Mathf.Abs(age)/.16f);
            if(!reduced){
                Face(rect.min,new Vector2(rect.xMin,rect.yMax),rect.max,Warm(.095f*flash));
                Face(rect.min,new Vector2(rect.xMax,rect.yMin),rect.max,Warm(.095f*flash));
                Spark(origin,h*.137f*flash,flash);
                for(int i=0;i<3;i++){
                    float r=Mathf.Clamp01((age+.105f-i*.046f)/.48f);
                    Ring(origin,rect.width*r,Light(.58f*(1-r)),h*.0023f,.69f,0,80);
                    var last=origin;
                    for(int j=1;j<=48;j++){
                        float x=j/48f;
                        float wave=.078f*Mathf.Sin(10*x+2.094f*i-clock*11)+.065f*(i-1);
                        var p=origin+new Vector2((rect.xMax-origin.x)*x,h*wave*Mathf.Sin(2.35f*x));
                        float a=Mathf.Clamp01((age+.105f)*12-x)*tail*Mathf.Sin(Mathf.PI*x);
                        Stroke(last,p,h*.010f,Warm(.30f*a));
                        Stroke(last,p,h*.002f,Light(.92f*a));last=p;
                    }
                }
            }
            if(age<0)return;
            for(int i=0;i<finaleTargets.Length;i++){
                var p=Rect.NormalizedToPoint(rect,finaleTargets[i]);
                float size=h*(i==lead?1.36f:1);
                float t=reduced?.36f:Mathf.Clamp01(age/.46f);
                Glow(p,size*.074f,tail*.74f);
                Ring(p,size*(.032f+.092f*t),Light(tail),size*.0022f);
                if(i==lead)Ring(p,size*(.025f+.077f*t),Warm(tail),size*.003f);
                for(int j=0;j<12;j++){
                    var d=Angle(j*.523599f);
                    Spark(p+d*size*(.034f+t*.124f),size*.016f,tail);
                }
                Note(p,size*.014f,tail);
            }
        }
    }

    public sealed partial class BoardPrototypeController
    {
        // Top right lyre pin in the shared 448px Selah attack poses (all equipment variants).
        static readonly int[] PinX={330,329,328,328,325,325,325,324,323,322,322,321,321,322,322,322,325,330};
        static readonly int[] PinY={124,120,117,114,110,107,105,102,100,99,99,99,101,104,107,112,117,123};
        static readonly SelahScore.Cue SilentFinale=new(){impact=.575f,accents=new[]{.04f,.16f,.30f,.44f,.575f}};

        IEnumerator PlayGrandFinale(int first,int last)
        {
            var t=tactics;
            var actor=cast[t.Hero];
            var idle=actor.Image.texture;
            // Only the hits belonging to this cast. Choir and round-end damage have later snapshots.
            var hits=t.Events.Skip(first).Take(last-first+1).Where(e=>e.to.Id>=4&&e.cue==T.Cue.Cast).ToArray();
            var actors=hits.Select(e=>cast[e.to]).ToArray();
            int lead=Array.FindIndex(hits,e=>e.to==t.Focus);
            var panel=GearPanel(layoutScreen,"Grand Finale damage",0,0,1,1,Color.clear);
            var group=panel.gameObject.AddComponent<CanvasGroup>();group.blocksRaycasts=false;
            var badges=hits.Select(e=>GearPanel(panel,"Damage",0,0,0,0,new Color(.095f,.042f,.019f,.90f))).ToArray();
            var numbers=badges.Select((badge,i)=>ShopText(badge,"",0,0,1,1,i==lead?40:34,i==lead?new Color(1,.86f,.34f):Color.white)).ToArray();
            var fx=LyreLight.Add(theater);
            fx.reduced=reduceStoryMotion;
            fx.lead=lead;
            fx.finaleTargets=actors.Select(f=>new Vector2(f.Foot.x,f.Foot.y+.107f*f.Foot.z)).ToArray();
            var sound=prototypeAudio.Perform("GrandFinale");
#if UNITY_EDITOR
            Debug.Log($"Finale performance audio scheduled={sound!=null}, impact={sound?.cue.impact}");
#endif
            var cue=sound?.cue??SilentFinale;
            fx.accents=cue.accents is {Length:>0}?cue.accents:SilentFinale.accents;
            fx.release=cue.impact;
            float end=cue.impact+(hits.Length==0?.32f:.68f);
            bool landed=false;
            try{
                for(float elapsed=0;tactics==t&&theater&&actor.Image&&fx;elapsed+=Time.deltaTime){
                    bool paused=MenuIsOpen||Time.timeScale==0;
                    sound?.Pause(paused);
                    if(paused){yield return null;continue;}
                    float now=sound==null?elapsed:Mathf.Max(0,Mathf.Max(sound.Seconds,elapsed-.16f));
                    float age=now-cue.impact;
                    int pose=reduceStoryMotion?0:cue.Finger(now,Mathf.Min(end,cue.impact+.31f));
                    if(!reduceStoryMotion)actor.Image.texture=actor.Attack[pose]??idle;
                    var ar=actor.Image.rectTransform;
                    var uv=new Vector2((PinX[pose]-43)/448f,1-(PinY[pose]+43)/448f);
                    fx.start=Rect.PointToNormalized(theater.rect,theater.InverseTransformPoint(ar.TransformPoint(Rect.NormalizedToPoint(ar.rect,uv))));
                    fx.scale=ar.rect.height/(.236f*Mathf.Max(1,theater.rect.height));
                    fx.clock=now;fx.SetVerticesDirty();
                    if(age>=0&&!landed){
                        landed=true;SetFaith(t.Faith);
                        for(int i=0;i<hits.Length;i++){
                            var e=hits[i];var f=actors[i];
                            SetHealth(e.to,e.hp);SetFear(e.to,e.fear);
                            if(e.text.Contains("Dark Shield"))RemoveWard(f,true);
                            if(e.hp==0&&plates.TryGetValue(e.to,out var plate))plate.gameObject.SetActive(false);
                            // Finale is the first damage of this action. Use its post-hit HP, never the end-of-turn HP.
                            int loss=e.to.before-e.hp;
                            numbers[i].text=loss>0?"−"+loss:"0";
                            numbers[i].fontStyle=TMPro.FontStyles.Bold;
                            numbers[i].alignment=TMPro.TextAlignmentOptions.Center;
                        }
                    }
                    group.alpha=1-Mathf.InverseLerp(.52f,.68f,age);
                    if(landed)for(int i=0;i<hits.Length;i++){
                        var f=actors[i];var foot=f.Foot;
                        float lift=reduceStoryMotion?0:.039f*Mathf.SmoothStep(0,1,age/.55f);
                        float top=plateBounds.TryGetValue(hits[i].to,out var bounds)?bounds.yMax/layoutScreen.rect.height:foot.y+.26f*foot.z;
                        float y=Mathf.Min(.936f,Mathf.Max(foot.y+.307f*foot.z,top)+lift);
                        float half=(i==lead?.039f:.034f)*layoutScreen.rect.height/layoutScreen.rect.width;
                        RpgUi.Place(badges[i],foot.x-half,y,foot.x+half,y+.049f);
                        bool killed=hits[i].hp<=0;
                        float reaction=Mathf.Clamp01(age/(killed?.54f:.34f));
                        if(!reduceStoryMotion){
                            var frames=killed?f.Fall:f.Hit;
                            if(frames is {Length:>0})f.Image.texture=!killed&&reaction>=1?f.Idle:frames[Mathf.Min(frames.Length-1,(int)(frames.Length*reaction))]??f.Idle;
                            foot.x+=(i==lead?.031f:.018f)*Mathf.Sin(reaction*Mathf.PI);
                            Position(f,foot);
                        }
                    }
                    if(now>=end)break;
                    yield return null;
                }
            }finally{
                sound?.Pause(false);
                if(actor.Image)actor.Image.texture=idle;
                if(tactics==t&&theater)for(int i=0;i<actors.Length;i++){
                    var f=actors[i];if(!f.Image)continue;
                    Position(f,f.Foot);
                    if(landed&&hits[i].hp==0)FinishDefeatedFigure(hits[i].to,f);
                    else f.Image.texture=f.Idle;
                }
                if(fx)Destroy(fx.gameObject);
                if(panel)Destroy(panel.gameObject);
            }
        }
    }
}
