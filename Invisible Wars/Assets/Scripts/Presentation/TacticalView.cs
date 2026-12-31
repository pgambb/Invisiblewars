using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
using U=InvisibleWars.TriviaBattle.Tactical.Unit;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private T tactics;
        private S tactic;
        private RectTransform theater,control,tagLayer,detail;
        private TMP_Text timeLabel;
        private BibleQuestion cardQuestion;
        private QuestionDeck tacticalDeck;
        private TriviaAttempt timed;
        private float clock;
        private bool reviewing,playingMoves;
        private Image formationAltar;
        private int altarPose = -1;
        private string feedback;
        private readonly Dictionary<U,Figure> cast=new();
        private sealed class Figure
        {
            public RawImage Image,Shade,Pit,Ward;
            public TacticalLight Light;
            public WatchmanBurdenAura BurdenAura;
            public StunnedVisual StunFx;
            public bool Knight,Elior,Ethereal;
            public string Creature;
            public bool Celestial;
            public bool Freed,released;
            public Captive captive;
            public AngelicSpirit Spirit;
            public Color Tint=Color.white;
            public Texture2D Idle;
            public Texture2D[] Attack,Hit,Fall,IdleCycle,StaffGuard,DrawBow,SkyBow;
            public Texture2D[] Shelter,Declaration;
            public BattleStage.GuardLoop Guard;
            public Vector3 Foot;
        }
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
        private void BeginTactics()
        {
            if (ConstructPlayer && chapter == BoardChapter.Moses)
                foreach (var spec in squad)
                    if (spec.Rank < (int)TriviaBattle.FearRank.ChapterBoss)
                        spec.EncounterId = BoardEncounters.EgyptEncounterId(spec.Type, patrol: false);
            T.Escort escort=null;
            if(occupation==HeroOccupation.ProdigalSon&&!readyFixture&&escortMode!=2){
                if(escortMode==0||travelingPair==null)travelingPair=new T.Escort();
                else travelingPair.Travel();
                escort=travelingPair;
            }
            tactics=new T(occupation,constructLevel,chapter,squad,testTier,testSeed,ruleset,testHealth,testFaith,testWorld,weaponRank,armorRank,(ChestResistance)resistanceIndex,occupation==HeroOccupation.BibleScholar?new EliorState(constructLevel):null,escort)
                {Pack=treasures,Gift=spiritGift,Learned=escort!=null&&firstAdvancedSkill==AdvancedSkill.None?AdvancedSkill.HoldTheLine:firstAdvancedSkill,Ready=readyFixture&&occupation==HeroOccupation.ProdigalSon};
            if(playtestQuestions&&!ConstructUsesCampaignCombat)tacticalDeck=new QuestionDeck(questions,new System.Random(testSeed),null,
                (archiveQuestions??Array.Empty<BibleQuestion>()).Where(q=>q.Format==QuestionFormat.MultipleChoice&&q.Review==QuestionReview.Reviewed));
            HideBoardRenderers();boardPanel.SetActive(false);SetBattleStageLayout(true);
            battleStage.Show(run.Position,occupation,BasicEnemy.Warrior,chapter,equipmentClip:EquippedCombatClip);
            battleStage.SetField(chapter,false);prototypeAudio.SetCombat(true,false,false);
            theater=battleStage.CreateTacticalField();
            NewPhase();
        }
#endif
        private void NewPhase()
        {
            currentLearning=null;readingExpanded=false;
            var t=tactics;
            projectile=null;reviewing=false;feedback="";
            foreach (var figure in cast.Values)
            {
                if (!figure.Freed || !figure.released) continue;
                figure.Freed = false;
                figure.Image.gameObject.SetActive(false);
                figure.Shade.gameObject.SetActive(false);
            }
            while(true)
            {
                if(t.LogPresentation){t.LogPresentation=false;StartCoroutine(PresentSwingingLog());return;}
                if(cast.Any(pair=>pair.Value.Pit&&!pair.Key.InPit)){StartCoroutine(RestorePit());return;}
                if(t.Book==null){
                    t.Connect(constructFighting?null:battle,run);
                    if (ConstructUsesCampaignCombat) battle = t.Book;
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
                    if(constructFighting&&occupation==HeroOccupation.Watchman)t.InitWatch(t.Book,testSeed);
#endif
                }
                else t.PrepareBook();
                tactic=t.Defense?S.Block:S.Attack;
                t.Second=null;
                if(t.IsW){watchSkill=t.Defense?"Block":"Hook";t.Pick();watchShot=null;}
                if(t.NeedQuestion){DisplayTactics();return;}

                // Run phase bookkeeping even if every planned target has fallen.
                // A round boundary can put two enemy phases back to back.
                if(t.Pending.Any())DisplayTactics();
                if(constructFighting){
                    if(t.IsW){watchShot=t.Play("Next",1,true,true,true);t.Book.SyncFormation(t);}
                    else t.Resolve(S.Block,1,true);
                }
                else ResolveFormation(false,true);
                if(t.Events.Count!=0)
                {
                    if(t.Events.Any(e=>e.to!=t.Decoy&&!cast.ContainsKey(e.to)))SyncCast();
                    StartCoroutine(PlayTactics());
                    return;
                }
                t.Next();
            }
        }
        internal static Texture2D[] SwordFrames(string clip,int count)
        {
#if UNITY_EDITOR
            string folder=Path.Combine(Application.dataPath,"../../art/tactical");
#else
            string folder=Path.Combine(Application.dataPath,"../Tactical");
#endif
            var frames=new Texture2D[count];
            for(int i=0;i<count;i++)
            {
                string path=Path.Combine(folder,$"{clip}_{i:00}.png");
                var frame=new Texture2D(2,2,TextureFormat.RGBA32,false);
                frame.LoadImage(File.ReadAllBytes(path),true);
                frame.filterMode=FilterMode.Point;
                frames[i]=frame;
            }
            return frames;
        }
        private void SyncCast()
        {
            var t=tactics;
            foreach(var a in t.Friends.Concat(t.Foes))
            {
                bool ally=a.Id<4,boss=a.Data?.Rank==3;
                bool commander=boss&&chapter==BoardChapter.Moses;
                bool entering=!cast.TryGetValue(a,out var f);
                if(entering)
                {
                    f=cast[a]=new Figure();
                    if(a==t.Companion){
                        f.Elior=true;
                        f.Idle=EliorFrame("Guard",0);
                        f.Attack=EliorClip("Strike",16);
                        f.Hit=EliorClip("Hurt",9);
                        f.Fall=f.Hit;
                    }else{
                    string prefix=ally?(a==t.Hero?EquippedCombatClip:a.Id==3?"LeatherBible":a==t.Shield?"KnightBladeBronze":"KnightBlade"):
                        t.TwinCaptors?(a==t.Foes[0]?"SinaiSpear":"SinaiShield"):
                        boss?(chapter switch{BoardChapter.Noah=>"FurnaceHerald",BoardChapter.Abraham=>"DustWitness",BoardChapter.Jacob=>"BriarSower",BoardChapter.Joseph=>"RimeBearer",BoardChapter.Wilderness=>"StormAccuser",BoardChapter.Moses=>"MosesCommander",_=>"EarthSentinel"}):
                        a.Data.EncounterId ?? BoardActors.EnemyArtPrefix(a.Data.Type);
                    f.Attack=PrototypeArt.ReadFrames(prefix+(boss&&!commander?"Swing":"Attack"),ally?(a==t.Hero&&occupation==HeroOccupation.Psalmist?18:a==t.Hero&&occupation==HeroOccupation.Minister?14:10):6);
                    f.Idle=commander||a.Data?.EncounterId!=null?Resources.Load<Texture2D>("Story/"+prefix):boss?f.Attack[0]:PrototypeArt.ReadTexture(prefix+(ally?"Guard_00":""));
                    if(a==t.Hero)
                        f.StaffGuard=PrototypeArt.ReadFrames(prefix+"Guard",7);
                    if(a==t.Hero&&occupation==HeroOccupation.Minister)
                    {
                        f.Shelter=PrototypeArt.ReadFrames(prefix+"Shelter",5);
                        f.Declaration=PrototypeArt.ReadFrames(prefix+"Declare",12);
                    }
                    if(!ally && !boss && a.Data.Type==BasicEnemy.Bowman && a.Card.EnemyUsesRangedWeapon)
                    {
                        f.DrawBow=PrototypeArt.ReadFrames(prefix+"AttackReady",2);
                        f.SkyBow=PrototypeArt.ReadFrames(prefix+"SkyAttack",6);
                    }
                    if(a==t.Shield){f.Attack=PrototypeArt.ReadFrames("AidShield",6);f.Idle=f.Attack[0];}
                    if(a==t.Sword)
                    {
                        f.Attack=SwordFrames("Strike",14);
                        f.Hit=SwordFrames("Hit",3);f.IdleCycle=SwordFrames("Guard",16);f.Idle=f.IdleCycle[0];
                    }
                    if(a==t.Shield)f.Hit=PrototypeArt.ReadFrames("AidOverhead",3);
                    f.Hit??=PrototypeArt.ReadFrames(prefix+"Hit",3);
                    f.Fall=PrototypeArt.ReadFrames(prefix+(ally||boss&&!commander?"Fall":"Defeat"),ally||boss&&!commander?6:5);
                    if(Resources.Load<Texture2D>("CombatGuard/"+prefix+"Stance_00")&&a!=t.Shield&&a!=t.Sword)
                        f.Guard=new BattleStage.GuardLoop(prefix,a==t.Hero&&t.Boxer?45:prefix=="BoardWarrior"?66:44);
                     }
                    if(!constructFighting&&boss)
                    {
                        (f.Idle,f.Attack,f.Hit,f.Fall)=battleStage.TacticalSoloEnemyArt();
                        var watch=battleStage.TacticalCelestialIdle;
                        f.Celestial=watch!=null;
                        f.Guard=f.Celestial?new BattleStage.GuardLoop(watch,10):null;
                        LogGenesis("boss-art",f.Celestial?"Celestial/"+BattleStage.CelestialNames[(int)chapter]:f.Idle?.name??"Missing");
                    }
                    if(!constructFighting&&!ally&&!boss&&t.Foes.Count==1&&ScriptedSoloFormation)
                    {
                        (f.Idle,f.Attack,f.Hit,f.Fall)=battleStage.TacticalSoloEnemyArt();
                        f.Guard=battle.IsPickpocket?new BattleStage.GuardLoop(NightPilfererArt.Frames("Idle"),20):null;
                    }
                    if(!ally&&!boss&&a.Data.Creature!=null){
                        f.Creature=a.Data.Creature;
                        f.Idle=DarknessCreatureArt.Frames(f.Creature,"Idle")[0];
                        f.Attack=DarknessCreatureArt.Frames(f.Creature,f.Creature=="RoaringLion"?"Pounce":"Attack");
                        f.Hit=DarknessCreatureArt.Frames(f.Creature,"Hit");
                        f.Fall=DarknessCreatureArt.Frames(f.Creature,"Defeat");
                        f.Guard=new BattleStage.GuardLoop(DarknessCreatureArt.Frames(f.Creature,"Idle"),20);
                        f.DrawBow=f.SkyBow=null;
                    }
                    f.Shade=battleStage.TacticalArt("Shadow",null);
                    f.Image=battleStage.TacticalArt(a.Name,f.Idle);
                    if(a==t.Hero&&occupation==HeroOccupation.Psalmist){
                        var jewel=LyreLight.Add(f.Image.rectTransform);
                        jewel.start=new Vector2(.656f,.523f);
                    }
                    f.StunFx=StunnedVisual.Attach(f.Image,()=>a.Alive&&(a.Stun>0||a.StunPose||a.NeedsCleanse)&&!waitingForChainHit.Contains(a)&&WaveStunVisible(t,a),()=>MenuIsOpen||Time.timeScale==0,()=>reduceStoryMotion);
                    f.StunFx.Identity=f.Creature??(a==t.Sword?"Azriel":a==t.Shield?"Shamar":a==t.Companion?"Elior":StunnedVisual.Key(f.Idle));
                    if(!ally&&nightOpponent&&!constructFighting&&f.Creature==null)f.Image.color=f.Tint=BattleStage.NightTint;
                    if(a==t.Hero||!ally)
                    {
                        f.Light=f.Image.gameObject.AddComponent<TacticalLight>();
                        f.Light.Bind(f.Image,occupation,!ally,reduceStoryMotion);
                        if(!ally)f.Light.Identity=T.HostFor(a.Data) switch{T.Host.Spirit=>AngelicSpirit.Kind.Demon,T.Host.Fallen=>AngelicSpirit.Kind.Fallen,T.Host.Possessed=>AngelicSpirit.Kind.Possessed,_=>AngelicSpirit.Kind.Human};
                    }
                    if (a == t.Hero && t.IsW)
                    {
                        f.BurdenAura = f.Image.gameObject.AddComponent<WatchmanBurdenAura>();
                        f.BurdenAura.Bind(f.Image, theater, () => t.VisualBurden, () => t.VisualBurdenCapacity,
                            () => reduceStoryMotion, () => MenuIsOpen || Time.timeScale == 0, () => a.Alive, battleStage.SetBurdenPressure);
                    }
                    f.Knight=a==t.Hero&&occupation==HeroOccupation.FutureWarrior;
                    if(f.Knight)battleStage.KnightContacts(f.Shade);
                    // Keep facing across idle, attacks, reactions and defeat frames.
                    f.Image.uvRect = a==t.Hero&&(occupation==HeroOccupation.Psalmist||occupation==HeroOccupation.Watchman)?new Rect(0,0,1,1):ally ? new Rect(1,0,-1,1) : battleStage.EnemyFacing;
                }
                if(f.Elior||a==t.Sword||a==t.Shield){
                    f.Ethereal=t.Ghost(a);
                    bool spirit=f.Elior?t.Guardian.Ghost:t.Pair==null||t.Ghost(a);
                    f.Spirit=AngelicSpirit.Set(f.Image,spirit?AngelicSpirit.Kind.Holy:AngelicSpirit.Kind.Human,true);
                    if(!spirit)f.Spirit=null;
                    f.Shade.color=new Color(1,1,1,spirit?.09f:.73f);
                    if(f.Elior){f.Image.texture=f.Idle=EliorPose(f.Spirit);f.StunFx.Identity=f.Spirit?"EliorGhost":"Elior";}
                }
                if(a.WardTier>0&&!f.Ward)
                {
                    f.Ward=battleStage.TacticalArt("Dark Shield",WardArt());
                    f.Ward.raycastTarget=false;
                    prototypeAudio.PlayWard(false);
                    StartCoroutine(WardBurst(f.Ward,false));
                }
                else if(a.WardTier==0&&f.Ward&&!playingMoves)RemoveWard(f,false);
                f.Foot=FormationPoint(a);
                if(boss)f.Foot.z*=1.19f;
                else if(a.Data?.Rank==2)f.Foot.z*=1.19f;
                var pos=f.Foot;
                bool show=f.Freed||!f.Pit&&(a.Alive||t.Ghost(a))&&!(t.Finished&&a!=t.Hero&&ally);
                f.Shade.gameObject.SetActive(show&&f.captive==null);f.Image.gameObject.SetActive(show);
                Position(f,pos);
                if(entering&&show&&(a==t.Sword||a==t.Shield))
                    AngelicSpirit.Arrive(f.Image,t.Pair==null||t.Ghost(a)?AngelicSpirit.Kind.Holy:AngelicSpirit.Kind.Human);
            }
            if(occupation==HeroOccupation.Psalmist&&cast.TryGetValue(t.Hero,out var selah)&&
                selah.Image.GetComponentInChildren<LyreLight>(true) is LyreLight glow){
                glow.charge=t.ReprisalEnergy;glow.gameObject.SetActive(glow.charge>0);glow.SetVerticesDirty();
            }
            foreach(var f in cast.Values.OrderByDescending(a=>a.Foot.y))
            {
                f.Image.transform.SetAsLastSibling();
                if(f.Ward)f.Ward.transform.SetAsLastSibling();
            }
        }
        private void Position(Figure f,Vector3 foot)
        {
            if(f.captive!=null){PigAt(f.captive,foot);return;}
            if(!f.Image.texture)return;
            bool isSelah=occupation==HeroOccupation.Psalmist&&tactics!=null&&cast.TryGetValue(tactics.Hero,out var singer)&&f==singer;
            bool watch=occupation==HeroOccupation.Watchman&&tactics!=null&&cast.TryGetValue(tactics.Hero,out var drubles)&&f==drubles;
            float h=(watch?ActorHeight*.5f:isSelah?.236f:f.Celestial?.53f:f.Elior?.405f:.338f)*foot.z;
            f.BurdenAura?.TrackGuard(foot, h * .72f);
            float w=h*f.Image.texture.width/f.Image.texture.height*theater.rect.height/Mathf.Max(1,theater.rect.width);
            // The Knight's mirrored boot centers are (.409,.216) and (.549,.250)
            // in every equipment set. Keep their midpoint on the formation anchor.
            float x=foot.x+(f.Knight?.021f*w:0);
            float bottom=foot.y-(watch?h*(70f/360f):isSelah?.028f*h:f.Celestial?.22f*h:f.Creature!=null?.299f*h:f.Knight?.233f*h:.068f*foot.z);
            if((f.Elior||f.Ethereal)&&f.Spirit)bottom+=h*(.068f+.014f*Mathf.Sin(Time.time*1.8f));
            RpgUi.Place(f.Image.rectTransform,x-w/2,bottom,x+w/2,bottom+h);
            if(f.Ward)
            {
                float half=.143f*foot.z*theater.rect.height/Mathf.Max(1,theater.rect.width);
                RpgUi.Place(f.Ward.rectTransform,foot.x-half,foot.y-.04f*foot.z,foot.x+half,foot.y+.246f*foot.z);
                f.Ward.gameObject.SetActive(!f.Pit);
            }
            if(f.Knight)
                RpgUi.Place(f.Shade.rectTransform,foot.x-.25f*w,foot.y-.05f*h,foot.x+.25f*w,foot.y+.05f*h);
            else
                RpgUi.Place(f.Shade.rectTransform,foot.x-.066f,foot.y-.016f,foot.x+.066f,foot.y+.017f);
        }
        private void TacticalTick()
        {
            if(formationAltar && tactics.Siege)
            {
                formationAltar.enabled = run.AltarStanding;
                int frame = reduceStoryMotion ? 0 : (int)(Time.time * 9) % 5;
                if(altarPose != frame)
                {
                    formationAltar.sprite = SiegeFrame(3,frame);
                    altarPose = frame;
                }
                formationAltar.color = Color.Lerp(new Color(.43f,.36f,.34f),Color.white,run.AltarHp/12f);
            }
            UpdateLayoutSettings();
            TickTauntMarks();
            MaintainExitMenuFocus();
            TrackFlyout();
            if(MenuIsOpen){exitMenu.transform.SetAsLastSibling();return;}
            if(!constructFighting && pouchPanel.activeSelf)return;
            if(control)PlaceCombatFrame(control,reviewing?LayoutPart.Result:cardQuestion?LayoutPart.Question:LayoutPart.ActionDock);
            if(tagLayer&&previousView!=layoutScreen.rect.size)
            {
                ArrangePlates();
            }
            if(!playingMoves)
            {
                foreach(var pair in cast)
                {
                    var f=pair.Value;
                    if(!pair.Key.Alive&&!pair.Key.Ghost){f.StunFx.ResetPose();continue;}
                    if(f.captive!=null){BoundIdle(f,pair.Key);continue;}
                    if(f.StunFx.TickPose(f.Idle,pair.Key.Alive,Time.deltaTime,reduceStoryMotion)){Position(f,f.Foot);continue;}
                    if(tactics.IsW&&pair.Key==tactics.Hero){
                        int k=reduceStoryMotion?0:(int)Mathf.PingPong(Time.time*5,6);
                        f.Image.texture=WatchAssets.Actor("Watchman"+gear.Weapon+(tactics.Bank>=100*(3+(tactics.Level-1)/4)?"Lit":"Guard")+"_"+k.ToString("00"));
                        Position(f,f.Foot);
                        f.BurdenAura?.TrackGuard(f.Foot, ActorHeight * .36f * f.Foot.z, k);
                        continue;
                    }
                    f.Guard?.Tick(f.Image,f.Idle,Time.deltaTime,reduceStoryMotion);
                    if(f.Elior&&praying!=f.Image)f.Image.texture=reduceStoryMotion?EliorFrame(f.Spirit?"Ghost":"Guard",0):EliorPose(f.Spirit);
                    else if(f.IdleCycle!=null)f.Image.texture=f.IdleCycle[reduceStoryMotion?0:(int)(Time.time*9)%16];
                    else if(pair.Key.Id==2)
                        f.Image.texture=f.Attack[reduceStoryMotion?0:(int)Mathf.PingPong(Time.time*3+pair.Key.Id,1.99f)]??f.Idle;
                    Position(f,f.Foot);
                }
            }
            TickJudgment();
            if(playingMoves)foreach(var figure in cast.Values)figure.StunFx?.SuspendPose();
            if(timed!=null)
            {
                clock+=Time.deltaTime;
                timeLabel.text=$"{timed.SecondsRemaining(clock):0.0} s";
                if(timed.TryExpire(clock))AnswerTactics(false);
            }
        }
        private void ClearTacticalUI()
        {
            CloseFlyout();
            foreach(var r in new[]{tagLayer,control,detail})if(r){r.gameObject.SetActive(false);Destroy(r.gameObject);}
        }
        private sealed class RoundLabels
        {
            internal RectTransform Frame;
            internal TMP_Text Title,Phase,Bonus;
        }
        private RectTransform turnRibbon;
        private RoundLabels CreateRoundRibbon(RectTransform parent,bool sample=false)
        {
            var panel=InkArt(parent,"initiative",0,0,1,1).rectTransform;
            panel.name="Round";
            InkArt(panel,"star",.004f,.13f,.124f,.87f);
            if(!sample)PlaceCombatFrame(panel,LayoutPart.TurnOrder);
            var title=ShopText(panel,"",.135f,.63f,.852f,.90f,23,Parchment,TextAlignmentOptions.Left);
            var phase=ShopText(panel,"",.135f,.36f,.852f,.63f,24,new Color32(255,213,121,255),TextAlignmentOptions.Left);
            var bonus=ShopText(panel,"",.135f,.10f,.852f,.36f,21,Parchment,TextAlignmentOptions.Left);
            phase.fontStyle=FontStyles.Bold;
            title.textWrappingMode=phase.textWrappingMode=bonus.textWrappingMode=TextWrappingModes.NoWrap;
            return new RoundLabels{Frame=panel,Title=title,Phase=phase,Bonus=bonus};
        }

        private static string RollBonus(TriviaBattle.InitiativeOrder order)
        {
            if(order.LogBanked)return "Swinging Log wins the next roll";
            string edge=order.Net==0?"Even roll":order.Net>0?$"Hero +{order.Net}":$"Enemy +{-order.Net}";
            var effects=new List<string>{edge};
            if(order.Answers>0)effects.Add($"Answers {Math.Sign(order.Score):+0;-0;0}");
            if(order.Quickened)effects.Add("Quickened +1");
            if(order.Lightweight)effects.Add("Lightweight +1");
            if(order.Parry>0)effects.Add($"Parry +{order.Parry}");
            if(order.Haste)effects.Add("Haste +1 enemy");
            if(effects.Count==1)return "Even roll  \u00b7  Fast, correct answers help";
            return string.Join("  \u00b7  ",effects);
        }
        private static string RoundTitle(int round,int fear,int nextRoll)=>
            $"Round {round}  \u00b7  World Fear {fear}"+(nextRoll>0?$"  \u00b7  Next roll R{nextRoll}":"");
        private static string PhaseText(bool defense,bool acted,string next)
        {
            string side=defense?"Enemy":"Hero";
            string text=(acted?side+" acted":"Now  "+side)+"  \u203a  "+(next==null?"Enemy skips":"Next  "+next);
            return text;
        }
        private static string NextSide(TriviaBattle.InitiativeOrder order,int round,bool first,bool defense)=>
            !first&&round+1==order.NextRoll?(order.LogBanked?"Hero":"Initiative roll"):defense?"Hero":"Enemy";

        private void ShowTurnOrder()
        {
            var t=tactics;
            var ribbon=CreateRoundRibbon(tagLayer);
            turnRibbon=ribbon.Frame;
            var order=t.Initiative;
            bool trial=t.Book?.IsAngelTrial==true;
            bool ended=t.Finished||!constructFighting&&battle?.ThiefAction==ThiefMove.Fled;
            ribbon.Title.text=RoundTitle(t.Round,t.World,trial||ended?0:order.NextRoll);
            if(ended)ribbon.Phase.text=t.Finished?t.Won?"Victory":"Defeat":"Enemy escaped";
            else if(trial)ribbon.Phase.text="Angel trial";
            else
            {
                string next=NextSide(order,t.Round,t.First,t.Defense);
                // Siege resolves the book before review. Other formations advance on Continue.
                if(t.Siege&&reviewing)next=t.Book.EnemyAction?"Enemy":"Hero";
                else if(t.First&&!t.Defense&&!t.Siege&&!t.Pending.Any())next=null;
                ribbon.Phase.text=PhaseText(t.Defense,reviewing,next);
                ribbon.Bonus.text=RollBonus(order);
                if(t.HasteCaster is U caster)
                {
                    ribbon.Bonus.text=$"Haste incoming!  Stop with {DifficultyName(caster.Card.FearCounterTier)} or higher";
                    ribbon.Bonus.color=new Color32(255,181,115,255);
                }
            }
        }
        private void DisplayTactics()
        {
            tactics.EnforceTaunt();
            ClearTacticalUI();SyncCast();SyncDummy();
            var t=tactics;
            if(t.IsW&&t.NeedQuestion&&!reviewing&&!cardQuestion&&!t.Menu().Any(x=>x.id==watchSkill&&x.legal)){
                watchSkill=t.Defense?"Block":"Hook";
                tactic=Basic;
            }
            tagLayer=GearPanel(layoutScreen,"Intentions",0,0,1,1,Color.clear);
            if(t.IsW&&!t.Defense&&t.Taunter==null&&(t.Second==t.Focus||t.Second==null||!t.Second.Alive||t.Second.InPit))
                t.Second=t.Living.FirstOrDefault(x=>x!=t.Focus&&!x.InPit);
            MakePlates();
            ShowTauntStatus();
            ShowTurnOrder();
            if(t.LogArmed&&!t.Finished)ShopText(tagLayer,"LOG READY - releases next offensive phase",.38f,.93f,.76f,.99f,22,RpgUi.Gold);
            if(!constructFighting && !reviewing && NeedsQuestions)TacButton(tagLayer,"Reset board",.77f,.932f,.89f,.986f,OpenResetFromBattle);
            else if(constructFighting)TacButton(tagLayer,"Leave",.802f,.932f,.885f,.986f,ReturnToConstruct);

            control=GearPanel(layoutScreen,"Tactics",0,0,1,1,Coffee);
            if(!reviewing&&!cardQuestion&&!t.NeedQuestion)RpgUi.Frame(control,Brass);
            PlaceCombatFrame(control,reviewing?LayoutPart.Result:cardQuestion?LayoutPart.Question:LayoutPart.ActionDock);
            if(reviewing)ReviewTactics();
            else if(cardQuestion)ShowTacticalQuestion();
            else if(t.NeedQuestion)Commands();
            exitButton.transform.SetAsLastSibling();exitMenu.transform.SetAsLastSibling();
        }
        private Vector3 FormationPoint(U a)
        {
            if(a.Id<4&&tactics.Friends.Count<4)
                return a==tactics.Hero?new Vector3(.218f,.414f,1.14f):a==tactics.Shield||a==tactics.Companion?new Vector3(.39f,.517f,.90f):new Vector3(.092f,.61f,.90f);
            if(a.Id>=4&&tactics.Foes.Count<4)
            {
                var pos=BattlefieldFormation.Slot(false,tactics.Foes.Count,a.Id-4);
                pos.y-=.045f;
                return pos;
            }
            var p=(a.Id==0?3:a.Id==3?0:a.Id%4) switch {
                0=>new Vector3(.681f,.643f,.83f),1=>new Vector3(.899f,.563f,.90f),
                2=>new Vector3(.563f,.401f,.98f),_=>new Vector3(.788f,.374f,1.04f)};
            if (a.Id == 4 && OrdinaryEgyptFormation) p.y -= .06f;
            if(a.Id<4)p.x=1-p.x;
            return p;
        }
    }
}
