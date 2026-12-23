using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using T=InvisibleWars.TriviaBattle.Tactical;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        [Serializable] class CleaveLibrary { public CleaveClip[] clips; }
        [Serializable] class CleaveClip { public string prefix; public float[] times; public Vector2[] tip,bladeBase; }
        static CleaveLibrary cleaveLibrary;
        internal float cleaveClock=-1;
        float cleavePlaybackSpeed=1;
        IEnumerator PlayCleave(HashSet<int> consumed)
        {
            var t=tactics;
            var ids=Enumerable.Range(0,t.Events.Count).Where(i=>t.Events[i].from==t.Hero&&t.Events[i].to.Id>=4&&t.Events[i].cue is T.Cue.Attack or T.Cue.Swing).ToArray();
            if(ids.Length==0)yield break;
            cleaveLibrary??=JsonUtility.FromJson<CleaveLibrary>(Resources.Load<TextAsset>("PrototypeArt/Cleave/CleaveContacts").text);
            var clip=cleaveLibrary.clips.First(c=>c.prefix==EquippedCombatClip);
            var frames=PrototypeArt.ReadFrames("Cleave/"+clip.prefix+"Cleave",clip.times.Length);
            if(frames.Any(f=>!f))throw new InvalidOperationException("Missing Cleave equipment frames: "+clip.prefix);
            foreach(int i in ids){consumed.Add(i);if(i>0&&t.Events[i-1].cue==T.Cue.Guard)consumed.Add(i-1);}
            var actor=cast[t.Hero];var home=actor.Foot;var origin=theater.anchoredPosition;
            var recipients=ids.Select(i=>cast[t.Events[i].to]).Distinct().ToArray();
            var aim=recipients.Aggregate(Vector3.zero,(v,f)=>v+f.Foot)/recipients.Length;
            var primary=recipients[0].Foot;
            var approach=new Vector3(Mathf.Max(home.x,primary.x-.085f*home.z),primary.y,home.z);
            bool crit=ids.Any(i=>t.CleaveCritical.Contains(t.Events[i].to));bool connected=t.Correct;
            var fx=new GameObject("Cleave energy",typeof(RectTransform),typeof(CanvasRenderer),typeof(CleaveEnergy)).GetComponent<CleaveEnergy>();
            fx.rectTransform.SetParent(theater,false);RpgUi.Place(fx.rectTransform,0,0,1,1);fx.raycastTarget=false;fx.Critical=crit;fx.Reduced=reduceStoryMotion;
            var shader=Resources.Load<Shader>("CleaveEnergy");var fxMaterial=new Material(shader);fx.material=fxMaterial;
            Vector2 Torso(Figure f)=>new(f.Foot.x,f.Foot.y+.105f*f.Foot.z);
            fx.Targets=ids.Where(i=>t.Correct&&t.Events[i].cue!=T.Cue.Swing).Select(i=>Torso(cast[t.Events[i].to])).ToArray();
            fx.Feet=ids.Where(i=>t.Correct&&t.Events[i].cue!=T.Cue.Swing).Select(i=>(Vector2)cast[t.Events[i].to].Foot).ToArray();
            var centers=recipients.Select(Torso).OrderBy(p=>Vector2.Distance(p,home)).ToArray();
            fx.Home=home;
            var panel=GearPanel(layoutScreen,"Cleave feedback",0,0,1,1,Color.clear);panel.gameObject.AddComponent<CanvasGroup>().blocksRaycasts=false;
            var numbers=ids.Select(i=>ShopText(panel,"",0,0,1,1,28,crit?RpgUi.Gold:Color.white)).ToArray();
            var lighting=actor.Image.material;bool struck=false,cut=false;int step=-1,lastTrail=9;float elapsed=0;
            battleStage.BeginCleaveDistortion();
            try{
                while(elapsed<1.65f&&tactics==t&&theater&&actor.Image){
                    if(MenuIsOpen||Time.timeScale==0){yield return null;continue;}
                    cleaveClock=elapsed;
                    float poseTime=elapsed>=.55f&&elapsed<.65f?.55f:elapsed;
                    int frame=0;while(frame+1<clip.times.Length&&clip.times[frame+1]<=poseTime)frame++;
                    actor.Image.texture=reduceStoryMotion?actor.Idle:frames[frame];
                    float charge=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.20f,.45f,elapsed))*(1-Mathf.InverseLerp(1.0f,1.65f,elapsed));
                    if(lighting)lighting.SetFloat("_Cleave",charge*(reduceStoryMotion?.25f:1));
                    float distance=elapsed<.2f?Mathf.SmoothStep(0,1,elapsed/.2f):1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.16f,1.65f,elapsed));
                    Position(actor,Vector3.Lerp(home,approach,reduceStoryMotion?0:distance));
                    var ar=actor.Image.rectTransform;
                    Vector2 BladePoint(Vector2 uv){var world=ar.TransformPoint(Rect.NormalizedToPoint(ar.rect,new Vector2(1-uv.x,uv.y)));var local=theater.InverseTransformPoint(world);return new Vector2((local.x-theater.rect.xMin)/theater.rect.width,(local.y-theater.rect.yMin)/theater.rect.height);}
                    fx.Blade=BladePoint(clip.tip[frame]);fx.Base=BladePoint(clip.bladeBase[frame]);
                    if(elapsed>=.45f&&elapsed<=.60f)while(lastTrail<Mathf.Min(frame,13)){lastTrail++;fx.AddBlade(BladePoint(clip.bladeBase[lastTrail]),BladePoint(clip.tip[lastTrail]));}
                    if(elapsed>=.50f&&!cut){cut=true;fx.SetCut((fx.Base+fx.Blade)*.5f,centers);}
                    fx.Clock=elapsed;fx.SetVerticesDirty();
                    battleStage.CleaveDistortion(elapsed,fx.Cut,reduceStoryMotion?0:crit?.009f:.006f);
                    if(elapsed>=.20f&&step<0){step=0;prototypeAudio.PlayCleave(0);}
                    if(elapsed>=.45f&&step<1){step=1;prototypeAudio.PlayCleave(1);}
                    if(elapsed>=.50f&&step<2){step=2;prototypeAudio.PlayCleave(2);}
                    if(elapsed>=.65f&&!struck){
                        struck=true;if(connected)prototypeAudio.PlayCleave(3);else prototypeAudio.PlayBlock();
                        foreach(int i in consumed.OrderBy(i=>i)){
                            var e=t.Events[i];SetHealth(e.to,e.hp);SetFear(e.to,e.fear);
                            if(e.text.Contains("Dark Shield"))RemoveWard(cast[e.to],true);
                        }
                        SetFaith(t.Faith);
                        for(int n=0;n<ids.Length;n++){
                            var e=t.Events[ids[n]];numbers[n].text=e.text;var f=cast[e.to];RpgUi.Place(numbers[n].rectTransform,f.Foot.x-.14f,f.Foot.y+.14f,f.Foot.x+.14f,f.Foot.y+.18f);
                            if(e.hp==0&&plates.TryGetValue(e.to,out var plate))plate.gameObject.SetActive(false);
                        }
                    }
                    if(struck)foreach(int i in consumed){
                        var e=t.Events[i];var f=cast[e.to];float since=elapsed-.65f;var p=f.Foot;
                        if(connected&&e.cue!=T.Cue.Swing){p.x+=reduceStoryMotion?0:.060f*(since<.10f?Mathf.SmoothStep(0,1,since/.10f):1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.30f,.65f,since)));Position(f,p);
                            var poses=e.hp<=0?f.Fall:f.Hit;f.Image.texture=poses[Mathf.Min(poses.Length-1,(int)(since/.09f))]??f.Idle;
                            if(e.hp<=0&&since>.50f){f.Image.gameObject.SetActive(false);f.Shade.gameObject.SetActive(false);}}
                    }
                    if(!reduceStoryMotion&&elapsed>=.55f&&elapsed<.65f)theater.anchoredPosition=origin+new Vector2(1,-.35f)*(crit?3f:2f)*Mathf.Sin((elapsed-.55f)/.10f*Mathf.PI);
                    else theater.anchoredPosition=origin;
                    if(elapsed>.96f&&step<3){step=3;prototypeAudio.PlayCleave(4);}
                    if(elapsed>1.16f){int foot=(int)((elapsed-1.16f)/.16f)+4;if(foot>step){step=foot;prototypeAudio.PlayDodgeFoley(false);}}
                    yield return null;elapsed+=Time.deltaTime*cleavePlaybackSpeed;
                }
            }finally{
                cleaveClock=-1;battleStage.EndCleaveDistortion();if(lighting)lighting.SetFloat("_Cleave",0);
                if(theater)theater.anchoredPosition=origin;
                if(actor.Image){actor.Image.texture=actor.Idle;if(theater)Position(actor,home);}
                foreach(var f in consumed.Select(i=>cast[t.Events[i].to]).Distinct())if(f.Image){if(theater)Position(f,f.Foot);if(f.Image.gameObject.activeSelf)f.Image.texture=f.Idle;}
                if(fx)Destroy(fx.gameObject);Destroy(fxMaterial);if(panel)Destroy(panel.gameObject);
            }
        }
    }
    public sealed partial class BattleStage
    {
        Material cleaveBackdrop,cleaveOriginal;
        internal void BeginCleaveDistortion(){EndCleaveDistortion();if(!background)return;cleaveOriginal=background.material;cleaveBackdrop=new Material(Resources.Load<Shader>("CleaveBackdrop"));background.material=cleaveBackdrop;}
        internal void CleaveDistortion(float time,Vector2[] path,float amount){
            if(!cleaveBackdrop)return;
            cleaveBackdrop.SetFloat("_Dim",.18f*Mathf.InverseLerp(.20f,.45f,time)*(1-Mathf.InverseLerp(.85f,1.65f,time)));
            cleaveBackdrop.SetFloat("_Power",time>=.50f&&time<1.05f?amount*(1-Mathf.InverseLerp(.65f,1.05f,time)):0);
            var points=new Vector4[4];if(path!=null)for(int i=0;i<4;i++){var p=path[Mathf.Min(i,path.Length-1)];points[i]=new Vector4(p.x,p.y,0,0);}
            cleaveBackdrop.SetVectorArray("_Path",points);
        }
        internal void EndCleaveDistortion(){if(!cleaveBackdrop)return;if(background&&background.material==cleaveBackdrop)background.material=cleaveOriginal;Destroy(cleaveBackdrop);cleaveBackdrop=null;}
    }
    // All geometry is instantaneous and tied to the blade/actual recipients: no projectile.
    internal sealed class CleaveEnergy:MaskableGraphic
    {
        internal bool Critical,Reduced;internal float Clock;internal Vector2 Blade,Base,Home;
        internal Vector2[] Targets=Array.Empty<Vector2>(),Feet=Array.Empty<Vector2>(),Cut;
        readonly List<Vector2> bases=new(),tips=new();
        internal void AddBlade(Vector2 a,Vector2 b){bases.Add(a);tips.Add(b);}
        internal void SetCut(Vector2 origin,Vector2[] targets){
            if(targets.Length==0)return;
            var last=targets[^1];var direction=(last-(targets.Length>1?targets[^2]:origin)).normalized;
            var first=targets[0];
            float back=Mathf.Max(.045f,Vector2.Dot(first-origin,direction));
            Cut=new[]{first-direction*back,first,last,last+direction*.045f};
        }
        Vector2 P(Vector2 v)=>new(rectTransform.rect.xMin+v.x*rectTransform.rect.width,rectTransform.rect.yMin+v.y*rectTransform.rect.height);
        Vector2 Offset(Vector2 pixels)=>new(pixels.x/rectTransform.rect.width,pixels.y/rectTransform.rect.height);
        void Tri(VertexHelper v,Vector2 a,Vector2 b,Vector2 c,Color color){int n=v.currentVertCount;v.AddVert(P(a),color,Vector2.zero);v.AddVert(P(b),color,Vector2.right);v.AddVert(P(c),color,Vector2.up);v.AddTriangle(n,n+1,n+2);}
        void Stroke(VertexHelper v,Vector2 a,Vector2 b,float width,Color color){var d=(P(b)-P(a)).normalized;var o=Offset(new Vector2(-d.y,d.x)*width*rectTransform.rect.height/1080f);Tri(v,a+o,b+o,b-o,color);Tri(v,a+o,b-o,a-o,color);}
        void Shard(VertexHelper v,Vector2 p,Vector2 direction,float size,Color c){var d=direction.normalized;var n=new Vector2(-d.y,d.x);Tri(v,p+Offset(d*size),p+Offset(n*size*.18f),p-Offset(d*size*.55f),c);}
        void Bloom(VertexHelper v,Vector2 p,float radius,Color color){
            for(int ring=3;ring>=1;ring--){float r=radius*ring/3;var c=color;c.a*=ring==1?.75f:.12f;
                for(int i=0;i<16;i++){float a=i*Mathf.PI/8,b=(i+1)*Mathf.PI/8;Tri(v,p,p+Offset(new Vector2(Mathf.Cos(a),Mathf.Sin(a))*r),p+Offset(new Vector2(Mathf.Cos(b),Mathf.Sin(b))*r),c);}}
        }
        void Scar(VertexHelper v,float halfWidth,Color color,float split){
            if(Cut==null)return;float total=0;for(int i=1;i<Cut.Length;i++)total+=Vector2.Distance(P(Cut[i-1]),P(Cut[i]));float walked=0;
            for(int k=1;k<Cut.Length;k++){
                var a=Cut[k-1];var b=Cut[k];float length=Vector2.Distance(P(a),P(b));var d=(P(b)-P(a)).normalized;var n=new Vector2(-d.y,d.x);
                for(int j=0;j<24;j++){
                    float u=j/24f,w=(j+1)/24f;float t=(walked+length*u)/Mathf.Max(1,total),q=(walked+length*w)/Mathf.Max(1,total);
                    float taper=Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*Mathf.PI)),.45f),end=Mathf.Pow(Mathf.Max(0,Mathf.Sin(q*Mathf.PI)),.45f);
                    float noise=1+.16f*Mathf.Sin(j*4.2f+k*9+Clock*34);
                    var p=Vector2.Lerp(a,b,u);var r=Vector2.Lerp(a,b,w);float scale=rectTransform.rect.height/1080f;
                    var left=Offset(n*(halfWidth*noise*taper+split)*scale);var right=Offset(n*(halfWidth*end+split)*scale);
                    Tri(v,p+left,r+right,r-right,color);Tri(v,p+left,r-right,p-left,color);
                }walked+=length;
            }
        }
        protected override void OnPopulateMesh(VertexHelper v){
            v.Clear();float dim=Reduced?.22f:1;var white=new Color(1,1,1,dim);var cyan=new Color(.65f,.95f,1,.32f*dim);var gold=new Color(1,.83f,.5f,.19f*dim);
            if(Clock<.45f&&Clock>.20f)for(int i=0;i<12;i++){var p=Vector2.Lerp(Base,Blade,i/11f);p+=Offset(new Vector2(Mathf.Sin(i*4+Clock*24),Mathf.Cos(i*3+Clock*24))*3);Bloom(v,p,2,cyan);}
            if(Clock>=.45f&&Clock<.62f&&!Reduced){float fade=1-Mathf.InverseLerp(.55f,.62f,Clock);var c=white;c.a*=.5f*fade;
                for(int i=1;i<tips.Count;i++){Tri(v,bases[i-1],tips[i-1],tips[i],c);Tri(v,bases[i-1],tips[i],bases[i],c);Stroke(v,tips[i-1],tips[i],2,c);}}
            if(Clock>=.50f&&Clock<1.16f){float fade=1-Mathf.InverseLerp(.70f,1.16f,Clock);white.a*=fade;cyan.a*=fade;gold.a*=fade;
                float spread=Clock<.65f?0:Mathf.Sin(Mathf.Clamp01((Clock-.65f)/.35f)*Mathf.PI)*5;
                Scar(v,19,gold,spread);Scar(v,10,cyan,spread*.5f);Scar(v,3,white,0);
                if(Cut!=null)for(int i=0;i<36;i++){int segment=i%3;float u=(i/3+.5f)/12;var p=Vector2.Lerp(Cut[segment],Cut[segment+1],u);var d=(P(Cut[segment+1])-P(Cut[segment])).normalized;var n=new Vector2(-d.y,d.x)*(i%2==0?1:-1);float age=Mathf.Max(0,Clock-.65f);p+=Offset(n*age*(40+i%7*9));var c=i%3==0?gold:white;c.a*=Mathf.Clamp01(age*12)*(1-Mathf.Clamp01(age/.51f));Shard(v,p,n,5+i%4*3,c);}}
            for(int k=0;k<Targets.Length;k++){
                if(Clock>=.55f&&Clock<.66f){var c=white;c.a*=1-Mathf.InverseLerp(.55f,.66f,Clock);Bloom(v,Targets[k],Critical?20:15,c);}
                if(Clock>=.65f&&Clock<1.02f)for(int i=0;i<16;i++){float age=Clock-.65f,a=i*2.4f;var d=new Vector2(Mathf.Cos(a),Mathf.Sin(a));var p=Targets[k]+Offset(d*age*(100+i%4*45));var c=i%2==0?white:gold;c.a*=1-age/.37f;Shard(v,p,d,8,c);}
            }
            if(!Reduced){
                void Dust(Vector2 foot,float age){if(age<0||age>.3f)return;for(int i=0;i<9;i++){var p=foot+Offset(new Vector2((i-4)*age*18,Mathf.Sin(i)*age*6));Bloom(v,p,3+age*10,new Color(.52f,.4f,.23f,.09f*(1-age/.3f)));}}
                Dust(Home,Clock);foreach(var foot in Feet)Dust(foot,Clock-.65f);
            }
        }
    }
}
