using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using T=InvisibleWars.TriviaBattle.Tactical;
namespace InvisibleWars
{
    internal sealed class SwingingLogGraphic:MaskableGraphic
    {
        internal float Phase;
        internal bool Reduced;
        RawImage timber;
        internal static Vector2 Center(float phase){
            float angle=Mathf.Lerp(-1.24f,1.24f,Mathf.SmoothStep(0,1,Mathf.Clamp01(phase)));
            return new Vector2(.5f+1.12f*Mathf.Sin(angle),2.49f-1.99f*Mathf.Cos(angle));
        }
        internal static float LeadingEdge(float phase)=>Center(phase).x+.25f;
        void Line(VertexHelper vh,Vector2 a,Vector2 b,float width,Color tint){
            var r=rectTransform.rect;a=r.min+Vector2.Scale(a,r.size);b=r.min+Vector2.Scale(b,r.size);
            var n=new Vector2(-(b-a).y,(b-a).x).normalized*width*r.height;int v=vh.currentVertCount;
            foreach(var p in new[]{a-n,a+n,b+n,b-n})vh.AddVert(p,tint,Vector2.zero);
            vh.AddTriangle(v,v+1,v+2);vh.AddTriangle(v,v+2,v+3);
        }
        protected override void OnPopulateMesh(VertexHelper vh){
            vh.Clear();var c=Center(Phase);float h=.65f*CombatRollPath.ScreenAspect(rectTransform)/1.5f;
            var left=c+new Vector2((.2484424f-.5f)*.65f,(.7093561f-.5f)*h);
            var right=c+new Vector2((.7515576f-.5f)*.65f,(.5161042f-.5f)*h);
            // Both ropes share the same virtual pivot displacement and stay attached to the bindings.
            Line(vh,new Vector2(.5f-.164f,2.49f),left,.0038f,new Color(.54f,.40f,.23f));
            Line(vh,new Vector2(.5f+.164f,2.49f),right,.0038f,new Color(.54f,.40f,.23f));
            if(!Reduced)for(int i=0;i<10;i++){
                var p=c+new Vector2(-.12f-.025f*i,-.08f-.018f*Mathf.Sin(i*2.4f+Phase*8));
                Line(vh,p,p+new Vector2(-.014f,.009f),.0018f,new Color(.59f,.35f,.14f,.7f));
            }
        }
        internal void Draw(float phase,bool reduced){
            Phase=phase;Reduced=reduced;
            if(!timber){
                timber=new GameObject("Dedicated suspended timber",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
                timber.transform.SetParent(transform,false);timber.texture=Resources.Load<Texture2D>("PrototypeArt/LegendaryProps/SwingingTimber");timber.raycastTarget=false;
            }
            var c=Center(phase);float h=.65f*CombatRollPath.ScreenAspect(rectTransform)/1.5f;
            RpgUi.Place(timber.rectTransform,c.x-.325f,c.y-h*.5f,c.x+.325f,c.y+h*.5f);
            SetVerticesDirty();
        }
    }
    public sealed partial class BoardPrototypeController
    {
        private IEnumerator SetSwingingLog(bool correct){
            var hero=cast[tactics.Hero];var frames=PrototypeArt.ReadFrames(EquippedCombatClip+"Throw",10);
            var text=GearPanel(layoutScreen,"Trap preparation",.30f,.11f,.70f,.18f,Coffee);
            ShopText(text,correct?"Trap set - releases next offensive phase":"Trap setup failed",0,0,1,1,24,Parchment);
            prototypeAudio.PlayDodgeFoley(true);
            for(float time=0;time<1.05f;){if(MenuIsOpen){yield return null;continue;}
                hero.Image.texture=reduceStoryMotion?hero.Idle:frames[Mathf.Min(9,(int)(time/1.05f*10))]??hero.Idle;
                time+=Time.deltaTime;yield return null;
            }
            hero.Image.texture=hero.Idle;Destroy(text.gameObject);
        }
        private IEnumerator PresentSwingingLog(){
            playingMoves=true;OnlyPlates();var t=tactics;var hero=cast[t.Hero];var fieldHome=theater.localPosition;
            var brace=PrototypeArt.ReadFrames("LegendaryProps/"+EquippedCombatClip+"LogBrace",30);
            var tray=GearPanel(layoutScreen,"Log attack die",.33f,.12f,.67f,.23f,Coffee);
            var die=Stamp(tray,cubeFace??=CreateDieFace(false),.015f,.10f,.21f,.90f);
            var face=ShopText(die.rectTransform,"",.1f,.1f,.9f,.9f,30,RpgUi.Ivory);
            var label=ShopText(tray,"Swinging log - rolling d6 + 2",.23f,0,.99f,1,24,Parchment);
            var mechanism=GearPanel(theater,"Overhead release",.02f,1.05f,.03f,1.06f,Color.clear);
            var graphic=new GameObject("Swinging timber",typeof(RectTransform),typeof(CanvasRenderer),typeof(SwingingLogGraphic)).GetComponent<SwingingLogGraphic>();
            graphic.rectTransform.SetParent(theater,false);RpgUi.Place(graphic.rectTransform,0,0,1,1);graphic.raycastTarget=false;
            var events=t.Events.Where(e=>e.cue==T.Cue.LogStrike).OrderBy(e=>cast[e.to].Foot.x).ToArray();
            var touched=new bool[events.Length];var contacts=Enumerable.Repeat(-10f,events.Length).ToArray();
            var bursts=new EvasionDust[events.Length];var numbers=new TMPro.TMP_Text[events.Length];
            bool snap=false,settle=false;float lastImpact=-10;
            prototypeAudio.PlayDiceRoll();
            try{
                for(float elapsed=0;elapsed<2.9f;){
                    if(MenuIsOpen){yield return null;continue;}
                    float sweep=Mathf.Clamp01((elapsed-.8f)/1.5f);graphic.Draw(sweep,reduceStoryMotion);
                    face.text=(elapsed<.5f&&!reduceStoryMotion?1+(int)(elapsed*22)%6:t.LogFace).ToString();
                    if(!snap&&elapsed>=.35f){snap=true;prototypeAudio.PlayLegendary("LogRelease");}
                    if(!settle&&elapsed>=.5f){settle=true;prototypeAudio.PlayDiceSettle();label.text=$"Swinging log   {t.LogFace} + 2 = {t.LogStrike}";}
                    hero.Image.texture=reduceStoryMotion?hero.Idle:elapsed<.45f?hero.Attack[Mathf.Min(hero.Attack.Length-1,(int)(elapsed/.45f*hero.Attack.Length))]:brace[Mathf.Min(29,(int)(elapsed*10))]??hero.Idle;
                    if(elapsed<.5f)battleStage.TrackLash(hero.Image,mechanism,Mathf.Sin(Mathf.PI*Mathf.Clamp01(elapsed/.5f)),reduceStoryMotion);
                    else battleStage.HideExtendedWhip();
                    for(int i=0;i<events.Length;i++){
                        var e=events[i];var f=cast[e.to];bool hit=e.text.Contains("\u2212");
                        if(elapsed>=.8f&&SwingingLogGraphic.LeadingEdge(sweep)>=f.Foot.x&&!touched[i]){
                            touched[i]=true;contacts[i]=elapsed;SetHealth(e.to,e.hp);
                            if(hit){lastImpact=elapsed;prototypeAudio.PlayLegendary("LogImpact");}
                            numbers[i]=ShopText(theater,e.text+(e.to.Stun>0||e.to.StunPose?"\nSTUNNED!":""),f.Foot.x-.12f,f.Foot.y+.20f,f.Foot.x+.12f,f.Foot.y+.28f,20,hit?new Color(1,.87f,.35f):Parchment);
                            bursts[i]=new GameObject("Log impact dust",typeof(RectTransform),typeof(CanvasRenderer),typeof(EvasionDust)).GetComponent<EvasionDust>();
                            bursts[i].rectTransform.SetParent(theater,false);bursts[i].raycastTarget=false;
                            RpgUi.Place(bursts[i].rectTransform,f.Foot.x-.10f,f.Foot.y-.02f,f.Foot.x+.10f,f.Foot.y+.08f);
                        }
                        if(!touched[i])continue;
                        float after=elapsed-contacts[i],recoil=Mathf.Sin(Mathf.PI*Mathf.Clamp01(after/.55f));
                        f.Image.texture=reduceStoryMotion?f.Idle:hit&&after<.55f?f.Hit[Mathf.Min(f.Hit.Length-1,(int)(after/.55f*f.Hit.Length))]??f.Idle:StunnedVisual.Pose(f.Idle,e.to.Alive&&(e.to.Stun>0||e.to.StunPose||e.to.NeedsCleanse),elapsed,reduceStoryMotion,f.StunFx.Identity);
                        Position(f,f.Foot+Vector3.right*(reduceStoryMotion?0:(hit?.08f:.045f)*recoil/Mathf.Max(1,f.Foot.z)));
                        if(bursts[i])bursts[i].Draw(hit?.3f+after*.7f:1);
                    }
                    if(!reduceStoryMotion)theater.localPosition=fieldHome+Vector3.right*(Mathf.Max(0,1-(elapsed-lastImpact)/.12f)*Mathf.Sin(elapsed*95)*4);
                    elapsed+=Time.deltaTime;yield return null;
                }
            }finally{
                theater.localPosition=fieldHome;battleStage.HideExtendedWhip();hero.Image.texture=hero.Idle;
                Destroy(graphic.gameObject);Destroy(tray.gameObject);Destroy(mechanism.gameObject);
                foreach(var burst in bursts)if(burst)Destroy(burst.gameObject);
                foreach(var number in numbers)if(number)Destroy(number.gameObject);
                foreach(var target in t.LogTargets)if(cast.TryGetValue(target,out var f)){
                    f.Image.texture=f.Idle;Position(f,f.Foot);if(!target.Alive){f.Image.gameObject.SetActive(false);f.Shade.gameObject.SetActive(false);}
                }
            }
            if(!constructFighting)battle.SyncFormation(t);
            yield return PlayTactics(false,true);
        }
    }
}
