using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        internal RectTransform spiritTarget;
        internal Vector3 HeroCentre => hero.transform.position;
        internal void HideSwarmStandIn(bool hidden)
        {
            if (enemyCardArt && (hidden || !enemyCardArt.gameObject.activeSelf))
                enemyCardArt.gameObject.SetActive(!hidden);
        }
    }

    public sealed partial class BoardPrototypeController
    {
        private BoardEncounter swarmOpponent;
        // Rules resolve before the answer review, assist prompt and strike animation.
        // Keep the rendered participants, targets and altar intact until playback ends.
        private TriviaBattle siegePlayback;
        private readonly int[] siegeHealthBefore=new int[3];
        private float frogArrival;
        private void HoldSiegeVisuals()
        {
            if (battle?.Frogs != null && onBattleStage){
                siegePlayback = battle;
                for(int i=0;i<3;i++)siegeHealthBefore[i]=battle.Frogs[i].Hp;
            }
        }
        private void ReleaseSiegeVisuals(TriviaBattle encounter)
        {
            if (siegePlayback == encounter) siegePlayback = null;
        }
        private System.Collections.IEnumerator SiegeOutcome(TriviaBattle encounter)
        {
            if(encounter?.Frogs==null||siegePlayback!=encounter)yield break;
            bool changed=false;for(int i=0;i<3;i++)changed|=siegeHealthBefore[i]>encounter.Frogs[i].Hp;
            if(!changed)yield break;
            bool newlyDead=false;for(int i=0;i<3;i++)newlyDead|=siegeHealthBefore[i]>0&&encounter.Frogs[i].Hp<=0;
            prototypeAudio.PlayCreature("UncleanSpirit",newlyDead?"Defeat":"Hit");
            for(float elapsed=0;elapsed<1;){
                if(MenuIsOpen){yield return null;continue;}
                for(int i=0;i<3;i++){
                    if(siegeHealthBefore[i]<=encounter.Frogs[i].Hp||siegeHealthBefore[i]<=0)continue;
                    bool dead=encounter.Frogs[i].Hp<=0;
                    string clip=dead?"Defeat":"Hit";
                    actors[i].sprite=DarknessCreatureArt.Sprite("UncleanSpirit",clip,reduceStoryMotion?0:Mathf.Min(dead?19:9,(int)(elapsed*20)));
                    actors[i].color=new Color(1,1,1,dead?1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.45f,1,elapsed)):1);
                    if(dead)shadows[i].color=new Color(0,0,0,.74f*(1-elapsed));
                }
                elapsed+=Time.deltaTime;yield return null;
            }
            for(int i=0;i<3;i++){
                actors[i].color=Color.white;shadows[i].color=new Color(0,0,0,.74f);
                if(encounter.Frogs[i].Hp<=0){bodies[i].gameObject.SetActive(false);shadows[i].gameObject.SetActive(false);}
                else actors[i].sprite=SiegeFrame(i,0);
            }
        }
        private RectTransform siegeHud, darkStream;
        private System.Collections.IEnumerator SwarmVolley()
        {
            prototypeAudio.PlayCreature("UncleanSpirit",battle.LastChorus?"Roar":"Attack");
            var start=new Vector3[3];
            for(int i=0;i<3;i++) start[i]=bodies[i].position;
            var floor=new Vector3[3];
            for(int i=0;i<3;i++) floor[i]=shadows[i].transform.position;
            if (!reduceStoryMotion)
            {
                for(float t=0;t<1;t+=MenuIsOpen?0:Time.deltaTime*1.7f)
                {
                    if(MenuIsOpen){yield return null;continue;}
                    for(int i=0;i<3;i++)
                    {
                        if(battle.Frogs[i].Hp<=0)continue;
                        actors[i].sprite=DarknessCreatureArt.Sprite("UncleanSpirit",battle.LastChorus?"Roar":"Pounce",Mathf.Min(battle.LastChorus?19:15,(int)(t*(battle.LastChorus?20:16))));
                        var goal=battle.LastAltarTargets[i]?altarModel.transform.position:battle.LastDecoyLoss>0&&dummy?dummy.Torso.rectTransform.TransformPoint(Vector3.up*66):battleStage.HeroCentre;
                        float travel=Mathf.Sin(Mathf.PI*t)*.84f;
                        shadows[i].transform.position=floor[i]+(goal-start[i])*travel;
                        shadows[i].transform.localScale=Vector3.one*(1-.28f*travel);
                        bodies[i].localScale=Vector3.one*Mathf.Lerp(BattlefieldFormation.Slot(false,3,i).z,1,travel);
                        bodies[i].position=Vector3.Lerp(start[i],goal,Mathf.Sin(Mathf.PI*t)*.84f)
                            ;
                    }
                    yield return null;
                }
            }
            for(int i=0;i<3;i++)
            {
                bodies[i].position=start[i];shadows[i].transform.position=floor[i];
                actors[i].sprite=SiegeFrame(i,0);
                shadows[i].transform.localScale=Vector3.one;
            }
            UpdateBattleVitals();
            if(battle.LastDecoyLoss>0&&dummy)dummy.Strike(battle.FieldHealth,battle.LastDecoyLoss,battle.LastDecoyCritical);
            if (battle.LastHeroHitDamage>0) ShowDamageCue(battle.LastHeroHitDamage,enemy:false);
        }

        private System.Collections.IEnumerator DrawDread(System.Collections.IEnumerator attack)
        {
            yield return attack;
            UpdateBattleVitals();
            FloatCombatText(battle.Drawn==0?"Denied":$"+{battle.Drawn} Fear",1,new Color(.85f,.52f,1));
            yield return new WaitForSeconds(.6f);
        }
        private Button redirect;
        private readonly Button[] frogButtons = new Button[3];
        private readonly RectTransform[] bodies = new RectTransform[3];
        private readonly TMP_Text[] intents = new TMP_Text[3];
        private readonly Image[] life = new Image[4];
        private TMP_Text stones;
        private RectTransform spark;
        private SpriteRenderer swarmMarker;
        private float swarmClock;
        private static Sprite glow;
        private int shownRound;
        private float sparkTime;
        private TriviaBattle shownFight;
        private void OpenSiege()
        {
            RecoverAltarFaith();
            swarmOpponent = new BoardEncounter(run.Position, BasicEnemy.Warrior, 1, FearSpecial.None, false);
            StartBattle(swarmOpponent);
        }

        private static readonly Sprite[,] frames = new Sprite[4,5];
        private static readonly string[] styles = { "Dragon", "Beast", "Prophet", "Altar" };
        private static readonly string[] chants = { "Crush", "Devour", "Deceive" };
        internal static Sprite SiegeFrame(int spirit,int frame)
        {
            if(spirit<3)return DarknessCreatureArt.Sprite("UncleanSpirit",frame==0?"Idle":"Roar",frame==0?0:frame*4);
            if (!frames[spirit,frame])
            {
                var tex=Resources.Load<Texture2D>("Siege/"+styles[spirit]+frame);
                frames[spirit,frame]=Sprite.Create(tex,new Rect(0,0,tex.width,tex.height),Vector2.one*.5f,tex.width);
            }
            return frames[spirit,frame];
        }
        private readonly float[] frogPhase=new float[3];
        private float frogClock;
        private Sprite RestingSpirit(int spirit)=>DarknessCreatureArt.Sprite("UncleanSpirit","Idle",(int)(frogClock*20+frogPhase[spirit]*24)%24);
        private Image altarModel, altarGlow;
        private readonly Image[] shadows=new Image[4];
        private readonly Image[] actors=new Image[3];
        private int lastChant;
        private float chargeStart;
        private static Sprite Orb()
        {
            const int n=96;
            var tex=new Texture2D(n,n,TextureFormat.RGBA32,false);
            var pixels=new Color32[n*n];
            for(int i=0;i<pixels.Length;i++)
            {
                float r=new Vector2(i%n-48,i/n-48).magnitude/48;
                pixels[i]=new Color(1,1,1,Mathf.Pow(Mathf.Clamp01(1-r),2));
            }
            tex.SetPixels32(pixels);tex.Apply(false,true);
            return Sprite.Create(tex,new Rect(0,0,n,n),Vector2.one*.5f,n);
        }
        private Image Motif(RectTransform root,float x,float y,float right,float top,Color tint,Sprite sprite=null)
        {
            var obj=new GameObject("Siege art",typeof(RectTransform),typeof(Image));
            var img=obj.GetComponent<Image>();
            img.transform.SetParent(root,false);
            RpgUi.Place(img.rectTransform,x,y,right,top);
            img.color=tint; img.sprite=sprite; img.preserveAspect=sprite!=null; img.raycastTarget=false;
            return img;
        }
        private void MakeSiegeHud()
        {
            if (!glow) glow=Orb();
            siegeHud=new GameObject("Altar siege",typeof(RectTransform)).GetComponent<RectTransform>();
            siegeHud.SetParent(battlePanel.transform.parent,false);
            siegeHud.SetSiblingIndex(battlePanel.transform.GetSiblingIndex());
            RpgUi.Place(siegeHud,0,0,1,1);
            for(int i=0;i<3;i++)
            {
                int index=i;
                Vector3 slot=BattlefieldFormation.Slot(false,3,i);
                float x=slot.x-.074f, y=slot.y, h=.19f*slot.z;
                var b=frogButtons[i]=AddButton("Spirit "+(i+1),siegeHud,x,x+.147f,()=>SelectFrog(index),y+h,y+h+.082f);
                intents[i]=b.GetComponentInChildren<TMP_Text>();
                shadows[i]=Motif(siegeHud,x-.015f,y-.032f,x+.162f,y+.053f,new Color(0,0,0,.74f),glow);
                shadows[i].preserveAspect=false;
                float frameHeight=.42f*slot.z;
                float halfWidth=frameHeight*.5f*Screen.height/Mathf.Max(1f,Screen.width);
                actors[i]=Motif(siegeHud,slot.x-halfWidth,y-.299f*frameHeight,slot.x+halfWidth,y+.701f*frameHeight,Color.white,SiegeFrame(i,0));
                actors[i].rectTransform.pivot=new Vector2(.5f,.299f);
                AngelicSpirit.Set(actors[i],AngelicSpirit.Kind.Demon);
                bodies[i]=actors[i].rectTransform;
                bodies[i].GetComponent<Image>().raycastTarget=true;
                bodies[i].gameObject.AddComponent<Button>().onClick.AddListener(()=>SelectFrog(index));
                life[i]=Motif(siegeHud,x,y+h-.009f,x+.147f,y+h,new Color32(220,86,105,255));
            }
            altarGlow=Motif(siegeHud,.23f,.42f,.57f,.88f,RpgUi.Gold,glow);
            shadows[3]=Motif(siegeHud,.29f,.508f,.51f,.613f,new Color(0,0,0,.8f),glow);
            shadows[3].preserveAspect=false;
            altarModel=Motif(siegeHud,.316f,.515f,.484f,.738f,Color.white,SiegeFrame(3,0));
            stones=DockText("Altar HP",siegeHud,.30f,.73f,.50f,.79f,18,RpgUi.Ivory);
            stones.alignment=TextAlignmentOptions.Center;
            stones.outlineColor=Color.black;stones.outlineWidth=.32f;
            life[3]=Motif(siegeHud,.33f,.718f,.47f,.729f,RpgUi.Gold);
            redirect=AddButton("Protect altar",siegeHud,.32f,.48f,()=>{
                if (battle?.CanRedirect!=true) return;
                battle.SetProtection(!battle.Protecting);
                ShowTabletopOptions();
            },.474f,.54f);
            spark=Motif(siegeHud,.38f,.62f,.42f,.69f,RpgUi.Gold,glow).rectTransform;
        }
        private void SelectFrog(int index)
        {
            if (battle?.Frogs==null || battle.EnemyAction || battle.Frogs[index].Hp==0 ||
                !battlePanel.activeInHierarchy || MenuIsOpen) return;
            battle.Target=index;
            prototypeAudio.PlayDiceBounce(1);
        }
        private void RefreshSiege()
        {
            if (run==null) return;
            FieldLabels();
            bool gathering=onBattleStage && battle?.Gathering==true;
            float urgency=trivia!=null && !trivia.IsFinished && questionTime>0 ?
                Mathf.Clamp01(1f-(float)(trivia.SecondsRemaining(AnswerClock)/questionTime)):0;
            if (onBattleStage && battleStage)
            {
                battleStage.SetKnightState(battle);
                battleStage.CastLighting(battle);
                battleStage.AnimateCelestial(gathering,urgency,reduceStoryMotion);
            }
            gathering &= !MenuIsOpen;
            if (gathering)
            {
                if (!glow) glow=Orb();
                if (!darkStream)
                {
                    darkStream=new GameObject("Gather Dread",typeof(RectTransform)).GetComponent<RectTransform>();
                    darkStream.SetParent(battlePanel.transform.parent,false);
                    darkStream.SetSiblingIndex(battlePanel.transform.GetSiblingIndex());
                    RpgUi.Place(darkStream,0,0,1,1);
                    Motif(darkStream,.45f,.42f,.55f,.58f,Color.white,glow);
                    for(int i=0;i<72;i++)
                        Motif(darkStream,.47f,.45f,.53f,.55f,Color.white,glow);
                }
                if (!darkStream.gameObject.activeSelf) prototypeAudio.PlayFearCharge();
                darkStream.gameObject.SetActive(true);
                var jewel=(RectTransform)darkStream.GetChild(0);
                jewel.position=battleStage.CrystalCentre;
                float strength=reduceStoryMotion?.6f:battleStage.CrystalPulse;
                jewel.localScale=Vector3.one*(.55f+.55f*strength);
                jewel.GetComponent<Image>().color=new Color(.89f,.29f,1,.46f+.51f*strength);
                for (int n=0;n<72;n++)
                {
                    int i=n/6;
                    float tail=(n%6)/6f;
                    var mote=(RectTransform)darkStream.GetChild(n+1);
                    float t=reduceStoryMotion?.53f:Mathf.Repeat(Time.time*.62f+i*.213f,1)-tail*.108f;
                    float a=i*2.4f+1.4f*t;
                    mote.position=battleStage.CrystalCentre+
                        darkStream.TransformVector(new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*darkStream.rect.height*(.35f*(1-t)));
                    mote.localScale=Vector3.one*(.35f+.56f*t)*(1-.81f*tail);
                    mote.GetComponent<Image>().color=new Color(.52f,.09f,1,Mathf.Max(0,Mathf.Sin(t*Mathf.PI))*(1-tail*.86f));
                }
            }
            else if (darkStream) darkStream.gameObject.SetActive(false);
            bool field=boardPanel.activeInHierarchy && !onBattleStage && !storyRunning && !betweenBoards;
            if (field && !run.AltarStanding && boardEffects.AltarProtection && !moving) SyncAltar();
            if (field && battle==null && run.Transfer>0) RecoverAltarFaith();
            if (field && run.Swarm.HasValue)
            {
                if (!swarmMarker)
                {
                    swarmMarker=new GameObject("Spirit swarm").AddComponent<SpriteRenderer>();
                    swarmMarker.transform.SetParent(transform,false);
                    swarmMarker.sprite=SiegeFrame(0,0);
                    swarmMarker.sortingOrder=300;
                }
                if (!swarmMarker.enabled) prototypeAudio.PlayFearCharge();
                swarmMarker.enabled=true;
                float jump=0;
                if(!MenuIsOpen&&!reduceStoryMotion)swarmClock+=Time.deltaTime;
                swarmMarker.sprite=DarknessCreatureArt.Sprite("UncleanSpirit","Idle",reduceStoryMotion?0:(int)(swarmClock*20)%24);
                swarmMarker.transform.position=spaces[(int)run.Swarm.Value].position+Vector3.up*(.35f+.14f*jump);
                swarmMarker.transform.localScale=Vector3.one*.78f;
                if (battle==null && !moving && !MenuIsOpen && rollButton.isActiveAndEnabled && rollButton.interactable && run.SiegeReady)
                { OpenSiege(); return; }
            }
            else if (swarmMarker) swarmMarker.enabled=false;
            bool siege=battle?.Frogs!=null && onBattleStage;
            if (battleStage && (siege || shownFight!=null)) battleStage.HideSwarmStandIn(siege);
            if (!siege)
            {
                if(battleStage) battleStage.spiritTarget=null;
                if (siegeHud) siegeHud.gameObject.SetActive(false);
                siegePlayback=null;
                shownFight=null;
                return;
            }
            if (!siegeHud) MakeSiegeHud();
            siegeHud.gameObject.SetActive(true);
            if (siegePlayback == battle)
            {
                redirect.gameObject.SetActive(false);
                return;
            }
            battleStage.spiritTarget=battle.Target>=0 && battle.Target<3 ? bodies[battle.Target] : null;
            bool choose=battlePanel.activeInHierarchy && !MenuIsOpen && !battle.IsFinished;
            var keys=Keyboard.current;
            if (choose && !battle.EnemyAction && keys!=null &&
                (keys.leftArrowKey.wasPressedThisFrame || keys.rightArrowKey.wasPressedThisFrame))
            {
                int d=keys.leftArrowKey.wasPressedThisFrame?2:1;
                for(int i=1;i<=3;i++)
                {
                    int next=(battle.Target+d*i)%3;
                    if (battle.Frogs[next].Hp>0) { SelectFrog(next); break; }
                }
            }
            if (shownFight!=battle || shownRound!=battle.RoundNumber)
            {
                if (shownFight!=battle)
                {
                    lastChant=0;frogArrival=frogClock;
                    for(int j=0;j<3;j++) frogPhase[j]=BattleStage.GuardPhase();
                }
                shownFight=battle; shownRound=battle.RoundNumber; sparkTime=Time.time;
            }
            if(!MenuIsOpen && !reduceStoryMotion)frogClock+=Time.deltaTime;
            float elapsed=Time.time-sparkTime;
            spark.gameObject.SetActive(elapsed<.85f && run.AltarStanding && !battle.BlessingDimmed);
            if (!reduceStoryMotion) spark.position=Vector3.Lerp(stones.transform.position,battleStage.HeroCentre,elapsed/.85f);
            float integrity=run.AltarHp/12f;
            altarGlow.color=new Color(1,.68f,.12f,integrity*(reduceStoryMotion?.7f:.7f+.15f*Mathf.Sin(Time.time*6)));
            altarModel.sprite=SiegeFrame(3,reduceStoryMotion?0:(int)(Time.time*9)%5);
            altarModel.color=Color.Lerp(new Color(.43f,.36f,.34f),Color.white,integrity);
            shadows[3].gameObject.SetActive(run.AltarStanding);
            altarModel.gameObject.SetActive(run.AltarStanding);
            life[3].gameObject.SetActive(run.AltarStanding);
            stones.gameObject.SetActive(run.AltarStanding);
            stones.text=$"Altar  {run.AltarHp}/12 HP"+(battle.BlessingDimmed?" · Drained":"");
            if (choose && battle.EnemyAction && lastChant!=shownRound && System.Array.Exists(battle.Frogs,f=>f.Charged))
            {
                lastChant=shownRound;
                chargeStart=Time.time;
                prototypeAudio.PlayCreature("UncleanSpirit","Roar");
            }
            life[3].rectTransform.anchorMax=new Vector2(.33f+.14f*run.AltarHp/12,.729f);
            redirect.gameObject.SetActive(choose && battle.CanRedirect);
            if (redirect.gameObject.activeSelf) redirect.GetComponentInChildren<TMP_Text>().text=battle.Protecting?"Defend self":"Protect altar";
            for(int i=0;i<3;i++)
            {
                var f=battle.Frogs[i];
                bool rain=!battle.EnemyAction&&battle.CommittedTechnique==CombatTechnique.CallFireDown;
                bool focus=rain||i==battle.Target;
                int pose=!f.Charged?0:!battle.EnemyAction?1:reduceStoryMotion?4:Mathf.Clamp(1+(int)((Time.time-chargeStart)*4),1,4);
                shadows[i].gameObject.SetActive(f.Hp>0);
                float arrival=reduceStoryMotion?1:Mathf.Clamp01((frogClock-frogArrival)/.6f);
                actors[i].color=new Color(1,1,1,arrival);
                actors[i].sprite=arrival<1?DarknessCreatureArt.Sprite("UncleanSpirit","Appear",(int)(arrival*11)):pose==0 && !reduceStoryMotion ? RestingSpirit(i) : SiegeFrame(i,pose);
                bodies[i].gameObject.SetActive(f.Hp>0);
                frogButtons[i].gameObject.SetActive(f.Hp>0);
                bodies[i].localScale=Vector3.one*(focus?1.02f:.95f);
                var bar=life[i].rectTransform;
                bar.anchorMax=new Vector2(bar.anchorMin.x+.147f*f.Hp/4,bar.anchorMin.y+.009f);
                life[i].gameObject.SetActive(f.Hp>0);
                intents[i].color=focus?RpgUi.Gold:RpgUi.Ivory;
                string title=i==2?"False Prophet":styles[i];
                if(rain){
                    intents[i].text=title+"   "+f.Hp+"/4 HP\n"+string.Join(" / ",System.Linq.Enumerable.Select(System.Linq.Enumerable.Range(1,4),v=>Mathf.Min(f.Hp,battle.FirePreview(v))))+" DMG";
                    continue;
                }
                intents[i].text=$"{(focus?"> ":"")}{title}   {f.Hp}/4 HP\nFear {f.Fear}/3 · {(f.Charged?chants[i]:"Bite")} → {(f.Altar?"Altar":"Hero")}";
            }
        }
    }
}
