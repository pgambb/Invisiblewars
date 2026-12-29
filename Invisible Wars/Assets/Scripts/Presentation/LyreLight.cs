using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;

namespace InvisibleWars
{
    // Local normalized coordinates let the performance play in either a formation or a resizable preview.
    internal sealed partial class LyreLight : MaskableGraphic
    {
        internal S skill;
        internal bool stones,reduced;
        internal int charge,notes;
        internal Vector2 start,end;
        internal float progress;
        internal float shieldRadius,contact;
        internal float contactAngle;
        internal const float WardRadius=.154f;
        VertexHelper mesh;
        static readonly Color Gold=new(1,.79f,.23f), Mint=new(.21f,1,.73f);
        void Face(Vector2 a,Vector2 b,Vector2 c,Color tint)
        {
            int n=mesh.currentVertCount;
            mesh.AddVert(a,tint,Vector2.zero);mesh.AddVert(b,tint,Vector2.zero);mesh.AddVert(c,tint,Vector2.zero);
            mesh.AddTriangle(n,n+1,n+2);
        }
        void Stroke(Vector2 a,Vector2 b,float width,Color col)
        {
            var d=Vector2.Perpendicular(b-a).normalized*width;
            Face(a+d,b+d,b-d,col);Face(a+d,b-d,a-d,col);
        }
        static Vector2 Angle(float x)=>new(Mathf.Cos(x),Mathf.Sin(x));
        void Ring(Vector2 p,float r,Color c,float w,float aspect=1,float fill=0,int count=48)
        {
            Vector2 Point(int i)=>p+Vector2.Scale(Angle(i*Mathf.PI*2/count),new Vector2(r,r*aspect));
            for(int i=0;i<count;i++){
                var a=Point(i);var b=Point(i+1);
                if(fill>0)Face(p,a,b,new Color(c.r,c.g,c.b,c.a*fill));
                if(w>0)Stroke(a,b,w,c);
            }
        }
        void Star(Vector2 p,float r,Color c)
        {
            for(int i=0;i<8;i++){
                var d=Angle(i*Mathf.PI/4);var side=Vector2.Perpendicular(d)*r*.16f;
                Face(p+side,p-side,p+d*r*(i%2==0?1:.51f),c);
            }
            Ring(p,r*.16f,Color.white,0,1,.9f);
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            mesh=vh;mesh.Clear();var rect=rectTransform.rect;
            float h=rect.height;
            if(h<=0)return;
            Vector2 At(Vector2 uv)=>rect.min+Vector2.Scale(rect.size,uv);
            var a=At(start);var b=At(end);
            if(finaleTargets!=null){DrawFinale(a,h);return;}
            if(charge>0){
                Ring(a,h*.029f,Mint,h*.003f,1,.17f*charge);
                Star(a,h*(.016f+charge*.007f),Mint);return;
            }
            if(notes>=0){
                for(int i=0;i<5;i++){
                    var p=At(new Vector2(.1f+.2f*i,.32f));var c=i<notes?Gold:new Color(.8f,.81f,.78f,.87f);
                    Ring(p,h*.146f,c,h*.045f,.74f,i<notes?1:0,12);
                    Stroke(p+new Vector2(.13f,0)*h,p+new Vector2(.13f,.45f)*h,h*.052f,c);
                    Stroke(p+new Vector2(.13f,.45f)*h,p+new Vector2(.31f,.35f)*h,h*.041f,c);
                }
                return;
            }
            float t=reduced?.56f:progress, bloom=Mathf.Sin(Mathf.PI*t), k=Mathf.Min(1,t*1.5f);
            var v=Vector2.up*h;var u=Vector2.right*h;
            if(shieldRadius>0){
                float scale=reduced?1:Mathf.SmoothStep(0,1,Mathf.Min(progress/.28f,(1-progress)/.30f));
                float r=h*shieldRadius*scale;
                Ring(a,r,Mint,h*.003f,1,.17f);
                Ring(a,r+h*.006f*scale,Gold,h*.0012f);
                if(contact>0){
                    var hit=a+Angle(contactAngle)*r;
                    Star(hit,h*.041f*contact,Gold);
                    Ring(hit,h*.055f*(1-contact),new Color(1,1,.81f,contact),h*.002f);
                }
                return;
            }
            if(stones){
                for(int i=-1;i<=1;i++){
                    var p=a+u*(.135f*i)+v*((.195f-.065f*Mathf.Abs(i))*bloom-.109f);
                    Ring(p,.039f*h,Gold,h*.0019f,1.16f,.46f,6);
                    for(int j=0;j<6;j++)Face(p,p+Angle((j+1)*1.0472f)*h*.036f,p+Angle(j*1.0472f)*h*.036f,
                        new Color(.34f+.056f*j,.225f+.055f*j,.13f+.049f*j));
                    Star(p,h*.021f,i==1?Mint:Gold);
                    Ring(p,.054f*h*bloom,Gold,h*.001f,.32f);
                }
                Ring(a,h*.21f*bloom,Mint,.002f*h,1,.13f);
            }
            else if(skill is S.Refuge or S.Reinforced or S.Block){
                Ring(a,h*.19f*bloom,Mint,.003f*h,1,.22f);
                Ring(a,h*.20f*bloom,Gold,.001f*h);
            }
            else if(skill==S.Midnight){
                for(int i=0;i<14;i++)Ring(a+Angle(i*.449f)*h*(.11f+.14f*t),.025f*h,Gold,.002f*h,i%2==0?.52f:1);
            }
            else if(skill is S.Chorus or S.Jericho){
                int m=skill==S.Chorus?3:7;
                for(int i=0;i<m;i++){
                    var p=a+u*((i-(m-1)*.5f)*.087f)+v*(.145f+.064f*bloom);
                    Ring(p,.022f*h,Gold,.001f*h,1,.74f);
                    Ring(p+v*.032f,.029f*h,Gold,h*.0016f,.3f);
                    Face(p,p+v*-.105f-u*.044f,p+v*-.105f+u*.044f,new Color(1,.96f,.73f,.52f));
                    if(m==7)Face(p,p+u*.072f+v*.038f,p+u*.08f+v*.016f,Gold);
                    else Star(p+u*.033f+v*(.03f+t*.04f),h*.012f,Gold);
                }
            }
            if(skill==S.Moses)for(int i=-1;i<=1;i+=2)
                for(int j=0;j<16;j++){
                    var p=b+u*(i*(.24f-.16f*k+j*.006f))-v*.108f;
                    Stroke(p,p+v*(.12f+.22f*bloom)+u*(.05f*i),h*.004f,new Color(.13f,.85f,1,.6f));
                    Star(p+v*(.12f+.22f*bloom)+u*(.05f*i),h*.012f,Color.white);
                }
            if(skill is S.Breath or S.JudgmentSong){
                int m=skill==S.Breath?7:1;
                for(int j=0;j<m;j++){
                    var p=b+u*(j-(m-1)*.5f)*.047f;
                    Stroke(p+v*.52f,p,h*.006f*bloom,new Color(1,.83f,.38f,.53f));
                    Star(p,.05f*h*bloom,Gold);
                }
            }
            if(skill!=S.Refuge&&skill!=S.Block){
                for(int i=0;i<11;i++){
                    float x=Mathf.Clamp01(k-i*.023f);
                    var p=Vector2.Lerp(a,b,skill==S.Restoration?1-x:x)+v*(.058f*Mathf.Sin(x*Mathf.PI));
                    if(skill==S.Melody)p+=v*(.03f*Mathf.Sin(22*x));
                    Star(p,h*(.029f-i*.0023f),skill is S.Restoration or S.Melody?Mint:Gold);
                }
            }
        }
        internal static LyreLight Add(RectTransform parent,float x=0,float y=0,float r=1,float top=1)
        {
            var o=new GameObject("Lyre light",typeof(RectTransform),typeof(CanvasRenderer),typeof(LyreLight));
            var g=o.GetComponent<LyreLight>();g.raycastTarget=false;g.notes=-1;
            g.rectTransform.SetParent(parent,false);RpgUi.Place(g.rectTransform,x,y,r,top);return g;
        }
    }

    public sealed partial class BoardPrototypeController
    {
        private Button previewStones;
        private RectTransform previewStage;
        private bool demoPaused,demoSkipped;
        private void ReplayStones()
        {
            if(previewStage)Destroy(previewStage.gameObject);
            demoPaused=demoSkipped=false;
            bool greater=run.HeroLevel>=14;
            var panel=previewStage=GearPanel(characterSheet,"Rock Band",.018f,.09f,.984f,.864f,new Color(.04f,.08f,.154f,.98f));
            GearText(panel,"Title",.1f,.83f,.9f,.977f,29).text=(greater?"Greater Rock Band":"Rock Band")+"   ·   Luke 19:40";
            GearText(panel,"Stones",.06f,.15f,.94f,.32f,18).text=greater?"Thunder · 7 to the attacker, 5 to others     Praise · Song retained     Refuge · Barrier 4":"Thunder · 3 to 5 damage     Praise · Song retained     Refuge · Barrier 2";
            var replay=AddButton("Replay",panel,.055f,.26f,ReplayStones,.025f,.145f);
            Button pause=null;
            pause=AddButton("Pause",panel,.28f,.485f,()=>{
                demoPaused=!demoPaused;
                pause.GetComponentInChildren<TMPro.TMP_Text>().text=demoPaused?"Resume":"Pause";
            },.025f,.145f);
            AddButton("Skip",panel,.505f,.71f,()=>demoSkipped=true,.025f,.145f);
            AddButton("Back",panel,.73f,.935f,()=>{
                Destroy(panel.gameObject);
                previewStones.Select();
            },.025f,.145f);
            replay.Select();
            var model=new GameObject("Performance",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            model.rectTransform.SetParent(panel,false);
            model.texture=PrototypeArt.ReadTexture("SelahGuard_00");
            model.rectTransform.gameObject.AddComponent<AspectRatioFitter>().aspectMode=AspectRatioFitter.AspectMode.HeightControlsWidth;
            RpgUi.Place(model.rectTransform,.39f,.285f,.39f,.76f);
            StartCoroutine(PerformLyre(panel,model,null,S.Attack,true,new Vector2(.41f,.51f),new Vector2(.78f,.52f),"RockBand",true));
        }

        private IEnumerator PerformLyre(RectTransform panel,RawImage model,Texture2D[] frames,S skill,bool stones,Vector2 from,Vector2 to,string cue,bool demo=false,Action onImpact=null)
        {
            var fx=LyreLight.Add(panel);fx.skill=skill;fx.stones=stones;
            fx.start=from;fx.end=to;fx.reduced=reduceStoryMotion;
            var idle=model.texture;
            var sound=prototypeAudio.Perform(cue);
            float length=demo?2.65f:stones?1.48f:skill==S.Attack?.86f:1.18f;
            float contact=sound?.cue.impact??length*2/3;
            length=Mathf.Max(length,contact+.1f);
            bool landed=false;
            for(float elapsed=0;elapsed<length+.20f;){
                if(!fx||!model||!panel.gameObject.activeInHierarchy||demo&&demoSkipped)break;
                bool paused=demo?demoPaused:MenuIsOpen||Time.timeScale==0;
                sound?.Pause(paused);
                if(paused){yield return null;continue;}
                // The clip can continue for seconds after the actor returns to idle.
                float now=sound==null?elapsed:Mathf.Clamp(Mathf.Max(sound.Seconds,elapsed-.16f),0,length);
                float t=now<contact?now/contact*2/3:(2+(now-contact)/(length-contact))/3;
                if(frames!=null&&!reduceStoryMotion&&!stones){
                    int pose=frames.Length==18&&sound!=null?sound.cue.Finger(now,length):(int)(frames.Length*t);
                    model.texture=frames[Mathf.Min(frames.Length-1,pose)]??idle;
                }
                fx.progress=t;fx.SetVerticesDirty();
                if(!landed&&now>=contact){landed=true;onImpact?.Invoke();}
                elapsed+=demo?Time.unscaledDeltaTime:Time.deltaTime;
                if(now>=length)break;
                yield return null;
            }
            sound?.Pause(false);
            if(!landed)onImpact?.Invoke();
            if(model)model.texture=idle;
            if(fx)Destroy(fx.gameObject);
        }
    }
}
