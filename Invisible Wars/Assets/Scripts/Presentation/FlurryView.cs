using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using T=InvisibleWars.TriviaBattle.Tactical;
using U=InvisibleWars.TriviaBattle.Tactical.Unit;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        [Serializable] sealed class FlurryHit { public float time,x,y;public string move;public int target; }
        [Serializable] sealed class FlurryClip { public string name;public float duration;public int frames;public FlurryHit[] hits; }
        [Serializable] sealed class FlurryLibrary { public int fps;public FlurryClip[] clips; }
        static FlurryLibrary flurryLibrary;
        static readonly Dictionary<string,Texture2D[]> flurryArt=new();
        float flurryPlaybackSpeed=1;
#if UNITY_EDITOR
        private IEnumerator FlurryCheck()
        {
            reviewHero=HeroOccupation.ProdigalSon;
            bool previousMotion=reduceStoryMotion;
            try{
                foreach(int scenario in new[]{11,12,0,1,2,3,4,5,6,7,8,9,10}){
                    testSeed=37;PrepareFormation(4,true,scenario==10);
                    var t=tactics;t.Defense=false;t.First=true;t.NeedQuestion=true;
                    int slot=scenario==10?0:scenario%4;t.Focus=t.Foes[slot];
                    bool split=scenario is 2 or 3 or 4 or 5 or 8;
                    bool miss=scenario==6,kill=scenario==4;
                    reduceStoryMotion=scenario is 9 or 12;
                    flurryPlaybackSpeed=scenario is 1 or 3?.5f:1;
                    foreach(var foe in t.Foes){foe.HP=foe.Max=80;foe.Guard=1;foe.Soak=0;foe.ProtectedBy=null;foe.WardTier=0;}
                    if(kill)t.Focus.HP=1;
                    if(scenario==7){t.Focus.Guard=999;t.Focus.Soak=999;}
                    if(scenario==8||scenario>=11)t.Focus.ProtectedBy=t.Foes[(slot+2)%4];
                    if(scenario>=11){t.Focus.ProtectedBy.HP=1;t.Focus.ProtectedBy.Soak=0;}
                    t.Second=split?t.Foes[(slot+(scenario==5?1:2))%4]:null;
                    tactic=TriviaBattle.Tactical.Skill.Flurry;DisplayTactics();
                    for(int i=0;i<28;i++)yield return null;
                    var title=ShopText(layoutScreen,(split?"SPLIT TARGET":"SINGLE TARGET")+"  /  "+(flurryPlaybackSpeed==.5f?"50% SPEED":"NORMAL SPEED")+(miss?" / MISS":kill?" / FIRST TARGET DEFEATED":scenario==7?" / BLOCKED":scenario==8?" / COVER":scenario==9?" / REDUCED MOTION":""),.27f,.94f,.78f,.99f,22,RpgUi.Gold);
                    t.SetQuestion(tactic);t.Resolve(tactic,4,!miss);
                    var expected=t.Foes.ToDictionary(x=>x,x=>x.HP);int faith=t.Faith,questions=t.Questions;
                    feedback=miss?"Incorrect":"Correct";
                    if(scenario>=11){
                        bool complete=false;
                        IEnumerator Direct(){yield return PlayFlurry(new HashSet<int>());complete=true;}
                        StartCoroutine(Direct());while(!complete)yield return null;
                        var protector=cast[t.Foes[(slot+2)%4]];
                        if(protector.Image.gameObject.activeSelf||protector.Shade.gameObject.activeSelf)
                            throw new InvalidOperationException("Lethal Flurry cover remains visible before UI refresh");
                    }
                    StartCoroutine(PlayTactics());int frames=0;
                    while(playingMoves){
                        if(++frames>600)throw new InvalidOperationException("Flurry presentation stalled");
                        yield return frames is 18 or 28 or 40 or 56?"flurry-"+scenario+"-"+frames:null;
                    }
                    foreach(var pair in expected)
                        if(pair.Key.HP!=pair.Value||meters.TryGetValue(pair.Key,out var meter)&&meter.Hp!=pair.Value)
                            throw new InvalidOperationException("Flurry changed damage or displayed HP");
                    foreach(var foe in t.Foes.Where(x=>!x.Alive))
                        if(cast[foe].Image.gameObject.activeSelf||cast[foe].Shade.gameObject.activeSelf||plates.TryGetValue(foe,out var deadPlate)&&deadPlate.gameObject.activeSelf)
                            throw new InvalidOperationException("Defeated enemy remains visible after Flurry: scenario "+scenario+" / "+foe.Name);
                    if(scenario>=11&&expected[t.Foes[(slot+2)%4]]!=0)throw new InvalidOperationException("Lethal cover fixture did not kill protector");
                    if(t.Faith!=faith||t.Questions!=questions)throw new InvalidOperationException("Flurry changed Faith or questions");
                    yield return "flurry-result-"+scenario;
                    Destroy(title.gameObject);
                    for(int i=0;i<10;i++)yield return null;
                }
                Debug.Log("PASS Flurry: all four slots, normal/half speed, split near/far, miss, defeat, zero damage, cover, reduced motion, large boss; HP/Faith/questions unchanged");
            }finally{flurryPlaybackSpeed=1;reduceStoryMotion=previousMotion;}
        }
#endif
        IEnumerator PlayFlurry(HashSet<int> consumed)
        {
            var t=tactics;
            var indices=Enumerable.Range(0,t.Events.Count).Where(i=>t.Events[i].from==t.Hero&&t.Events[i].to.Id>=4&&t.Events[i].cue is T.Cue.Attack or T.Cue.Swing).ToArray();
            if(indices.Length==0)yield break;
            flurryLibrary??=JsonUtility.FromJson<FlurryLibrary>(Resources.Load<TextAsset>("Flurry/Events").text);
            bool split=indices.Length>1,miss=!t.Correct;
            var clip=flurryLibrary.clips[split?1:0];
            string prefix=EquippedCombatClip;
            string path="Flurry/"+prefix+"/"+clip.name;
            if(!flurryArt.TryGetValue(path,out var frames)){
                frames=Enumerable.Range(0,clip.frames).Select(i=>Resources.Load<Texture2D>(path+"/"+i.ToString("000"))).ToArray();
                if(frames.Any(x=>!x))throw new InvalidOperationException("Missing Flurry frames: "+path);
                flurryArt[path]=frames;
            }
            foreach(int i in indices){consumed.Add(i);if(i>0&&t.Events[i-1].cue==T.Cue.Guard)consumed.Add(i-1);}
            var actor=cast[t.Hero];var start=actor.Foot;
            var targets=indices.Select(i=>cast[t.Events[i].to]).ToArray();
            var hp=indices.Select(i=>meters.TryGetValue(t.Events[i].to,out var m)?m.Hp:t.Events[i].to.before).ToArray();
            var loss=indices.Select((i,n)=>Math.Max(0,hp[n]-t.Events[i].hp)).ToArray();
            var shown=new int[indices.Length];
            var end=new Vector3[indices.Length];
            var lastHit=new float[indices.Length];for(int n=0;n<lastHit.Length;n++)lastHit[n]=-10;
            var defeated=new bool[indices.Length];
            var fallenCover=new Dictionary<U,float>();
            var panel=GearPanel(layoutScreen,"Flurry feedback",0,0,1,1,Color.clear);
            panel.gameObject.AddComponent<CanvasGroup>().blocksRaycasts=false;
            var number=ShopText(panel,"",0,0,1,1,26,RpgUi.Gold);number.raycastTarget=false;
            var burst=new GameObject("Flurry contact",typeof(RectTransform),typeof(CanvasRenderer),typeof(FlurryBurst)).GetComponent<FlurryBurst>();
            burst.rectTransform.SetParent(theater,false);burst.raycastTarget=false;burst.Reduced=reduceStoryMotion;
            var dust=new GameObject("Flurry footwork",typeof(RectTransform),typeof(CanvasRenderer),typeof(FlurryBurst)).GetComponent<FlurryBurst>();
            dust.rectTransform.SetParent(theater,false);dust.raycastTarget=false;dust.Dust=true;dust.Reduced=reduceStoryMotion;
            float elapsed=0,stop=0,flash=-10;int next=0;bool rising=false;
            var stageOrigin=theater.anchoredPosition;
            try{
                for(int n=0;n<targets.Length;n++){
                    // Match a baked fist contact to the recipient's projected body, including slot depth and scale.
                    var h=clip.hits.First(x=>x.target==n);
                    actor.Image.texture=frames[Mathf.Clamp(Mathf.RoundToInt(h.time*flurryLibrary.fps),0,frames.Length-1)];
                    Position(actor,targets[n].Foot);
                    var r=actor.Image.rectTransform.rect;
                    var fist=actor.Image.rectTransform.TransformPoint(new Vector3(r.xMin+(1-h.x)*r.width,r.yMin+h.y*r.height));
                    var tr=targets[n].Image.rectTransform.rect;
                    var aim=targets[n].Image.rectTransform.TransformPoint(new Vector3(tr.xMin+tr.width*.46f,tr.yMin+tr.height*(h.move=="body"?.47f:.68f)));
                    var delta=theater.InverseTransformVector(aim-fist);
                    end[n]=targets[n].Foot+new Vector3(delta.x/theater.rect.width,0,0);
                }
                float length=miss?1.02f:clip.duration;
                while(elapsed<length&&actor.Image&&theater){
                    if(MenuIsOpen){yield return null;continue;}
                    float dt=Time.deltaTime*flurryPlaybackSpeed;
                    if(stop>0){float paused=Mathf.Min(stop,dt);stop-=paused;dt-=paused;if(dt<=0){yield return null;continue;}}
                    elapsed+=dt;
                    float animation=miss?(elapsed<.48f?elapsed*1.5f:Mathf.Lerp(.73f,clip.duration,Mathf.InverseLerp(.48f,1.02f,elapsed))):elapsed;
                    actor.Image.texture=frames[Mathf.Clamp((int)(animation*flurryLibrary.fps),0,frames.Length-1)];
                    var position=Vector3.Lerp(start,end[0],Mathf.SmoothStep(0,1,Mathf.InverseLerp(.28f,.60f,elapsed)));
                    if(split&&elapsed>1.20f)position=Vector3.Lerp(end[0],end[1],Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.20f,1.58f,elapsed)));
                    float back=miss?.55f:clip.hits[6].time+.12f;
                    if(elapsed>back)position=Vector3.Lerp(end[split?1:0],start,Mathf.SmoothStep(0,1,Mathf.InverseLerp(back,length,elapsed)));
                    // Step around the foreground lane rather than cutting through its occupants.
                    float approach=Mathf.InverseLerp(.28f,.60f,elapsed);
                    if(elapsed<.60f)position.y-=.025f*Mathf.Sin(approach*Mathf.PI);
                    Position(actor,position);
                    if(miss){
                        var dodge=targets[0].Foot;dodge.x+=reduceStoryMotion?0:.045f*Mathf.Sin(Mathf.PI*Mathf.Clamp01(elapsed/length));Position(targets[0],dodge);
                        number.text="Miss";RpgUi.Place(number.rectTransform,dodge.x-.10f,dodge.y+.22f,dodge.x+.10f,dodge.y+.29f);
                    }
                    if(!miss&&!rising&&elapsed>=clip.hits[6].time-.35f){rising=true;prototypeAudio.PlayFlurryWindup();}
                    if(!miss&&next<7&&elapsed>=clip.hits[next].time){
                        var h=clip.hits[next];int n=h.target;int first=n==0?0:3,last=split&&n==0?2:6;
                        int ordinal=next-first,count=last-first+1;
                        int final=Mathf.RoundToInt(loss[n]*.4f),early=loss[n]-final;
                        int total=next==last?loss[n]:Mathf.FloorToInt(early*(ordinal+1f)/(count-1));
                        int amount=total-shown[n];shown[n]=total;lastHit[n]=elapsed;
                        SetHealth(t.Events[indices[n]].to,hp[n]-total);
                        bool finish=next==6;
                        if(loss[n]>0)prototypeAudio.PlayFlurryHit(finish);else prototypeAudio.PlayBlock();
                        stop=finish?.10f:.03f;flash=elapsed;
                        var rect=actor.Image.rectTransform.rect;
                        var point=actor.Image.rectTransform.TransformPoint(new Vector3(rect.xMin+(1-h.x)*rect.width,rect.yMin+h.y*rect.height));
                        burst.rectTransform.position=point;burst.rectTransform.sizeDelta=Vector2.one*(finish?135:76);burst.Finisher=finish;
                        number.text=amount>0?"−"+amount:"";number.fontSizeMax=finish?38:26;number.fontSizeMin=finish?28:20;
                        RpgUi.Place(number.rectTransform,targets[n].Foot.x-.10f,targets[n].Foot.y+.18f,targets[n].Foot.x+.10f,targets[n].Foot.y+.28f);
                        var e=t.Events[indices[n]];
                        if(next==first&&indices[n]>0&&consumed.Contains(indices[n]-1)){
                            var cover=t.Events[indices[n]-1];SetHealth(cover.to,cover.hp);SetFear(cover.to,cover.fear);
                            if(cover.text.Contains("Dark Shield"))RemoveWard(cast[cover.to],true);
                            if(cover.hp<=0){
                                fallenCover[cover.to]=elapsed;
                                if(plates.TryGetValue(cover.to,out var guardPlate))guardPlate.gameObject.SetActive(false);
                            }
                        }
                        if(next==last){
                            SetHealth(e.to,e.hp);SetFear(e.to,e.to.Fear);SetFaith(e.faith);
                            if(e.text.Contains("Dark Shield"))RemoveWard(targets[n],true);
                            defeated[n]=e.hp==0;
                            if(e.hp==0&&plates.TryGetValue(e.to,out var plate))plate.gameObject.SetActive(false);
                        }
                        next++;
                    }
                    foreach(var death in fallenCover){
                        var guard=cast[death.Key];float since=elapsed-death.Value;
                        guard.Image.texture=guard.Fall[Mathf.Min(guard.Fall.Length-1,(int)(since/.065f))]??guard.Idle;
                        if(since>=guard.Fall.Length*.065f){guard.Image.gameObject.SetActive(false);guard.Shade.gameObject.SetActive(false);if(guard.Ward)guard.Ward.gameObject.SetActive(false);}
                    }
                    bool charging=!miss&&elapsed>=clip.hits[6].time-.35f&&elapsed<clip.hits[6].time;
                    burst.Charge=charging;
                    if(charging){
                        var h=clip.hits[6];var rect=actor.Image.rectTransform.rect;
                        burst.rectTransform.position=actor.Image.rectTransform.TransformPoint(new Vector3(rect.xMin+(1-h.x)*rect.width,rect.yMin+h.y*rect.height));
                        burst.rectTransform.sizeDelta=Vector2.one*52;burst.Finisher=true;
                    }
                    burst.Phase=charging?Mathf.InverseLerp(clip.hits[6].time-.35f,clip.hits[6].time,elapsed):Mathf.Clamp01((elapsed-flash)/.18f);burst.SetVerticesDirty();
                    float shake=reduceStoryMotion?0:Mathf.Clamp01(1-(elapsed-flash)/.16f)*(next==7?2.8f:.6f);
                    theater.anchoredPosition=stageOrigin+new Vector2(Mathf.Sin(elapsed*101),Mathf.Cos(elapsed*83))*shake;
                    dust.rectTransform.position=actor.Shade.rectTransform.position;dust.rectTransform.sizeDelta=new Vector2(110,60);
                    dust.Phase=elapsed<.60f?Mathf.InverseLerp(.28f,.60f,elapsed):split&&elapsed<1.58f?Mathf.InverseLerp(1.20f,1.58f,elapsed):Mathf.InverseLerp(back,length,elapsed);dust.SetVerticesDirty();
                    for(int n=0;n<targets.Length;n++){
                        if(miss)break;
                        var target=targets[n];float since=elapsed-lastHit[n];
                        if(since<0||lastHit[n]<0)continue;
                        var pos=target.Foot;bool boss=t.Events[indices[n]].to.Data.Rank==3;
                        float recoil=reduceStoryMotion?0:Mathf.Exp(-since*12)*(.012f+(next==7?.02f:0));
                        pos.x+=boss?recoil*.3f:recoil;Position(target,pos);
                        target.Image.rectTransform.localRotation=Quaternion.Euler(0,0,reduceStoryMotion?0:(next%2==0?-1:1)*recoil*160);
                        if(defeated[n]){
                            target.Image.texture=target.Fall[Mathf.Min(target.Fall.Length-1,(int)(since/.065f))]??target.Idle;
                            if(since>=target.Fall.Length*.065f){target.Image.gameObject.SetActive(false);target.Shade.gameObject.SetActive(false);}
                        }else target.Image.texture=target.Hit[Mathf.Min(target.Hit.Length-1,(next+n)%target.Hit.Length)]??target.Idle;
                    }
                    yield return null;
                }
            }finally{
                if(actor.Image&&theater){actor.Image.texture=actor.Idle;Position(actor,start);}
                for(int n=0;n<targets.Length;n++)if(targets[n].Image){
                    var f=targets[n];f.Image.rectTransform.localRotation=Quaternion.identity;Position(f,f.Foot);f.Image.texture=f.Idle;
                    if(defeated[n]){f.Image.gameObject.SetActive(false);f.Shade.gameObject.SetActive(false);}
                }
                foreach(var unit in fallenCover.Keys){
                    var guard=cast[unit];if(guard.Image)guard.Image.gameObject.SetActive(false);if(guard.Shade)guard.Shade.gameObject.SetActive(false);if(guard.Ward)guard.Ward.gameObject.SetActive(false);
                }
                if(theater)theater.anchoredPosition=stageOrigin;
                if(panel)Destroy(panel.gameObject);if(burst)Destroy(burst.gameObject);if(dust)Destroy(dust.gameObject);
            }
        }
    }
}
