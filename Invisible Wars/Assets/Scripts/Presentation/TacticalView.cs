#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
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
        private string feedback;
        private readonly Dictionary<U,Figure> cast=new();
        private sealed class Figure
        {
            public RawImage Image,Shade;
            public Texture2D Idle;
            public Texture2D[] Attack,Hit,Fall,IdleCycle;
            public BattleStage.GuardLoop Guard;
            public Vector3 Foot;
        }
        private void BeginTactics()
        {
            tactics=new T(occupation,constructLevel,chapter,squad,testTier,testSeed,ruleset,testHealth,testFaith,testWorld,weaponRank,armorRank,(ChestResistance)resistanceIndex)
                {Pack=treasures,Gift=spiritGift,Learned=firstAdvancedSkill,Ready=readyFixture&&occupation==HeroOccupation.ProdigalSon};
            if(playtestQuestions)tacticalDeck=new QuestionDeck(questions,new System.Random(testSeed),null,
                (archiveQuestions??Array.Empty<BibleQuestion>()).Where(q=>q.Format==QuestionFormat.MultipleChoice&&q.Review==QuestionReview.Reviewed));
            HideBoardRenderers();boardPanel.SetActive(false);SetBattleStageLayout(true);
            battleStage.Show(run.Position,occupation,BasicEnemy.Warrior,chapter,equipmentClip:EquippedCombatClip);
            battleStage.SetField(chapter,false);prototypeAudio.SetCombat(true,false,false);
            theater=battleStage.CreateTacticalField();
            NewPhase();
        }
        private void NewPhase()
        {
            reviewing=false;feedback="";tactic=tactics.Defense?S.Block:S.Attack;
            tactics.Second=null;
            DisplayTactics();
        }
        private static Texture2D[] SwordFrames(string clip,int count)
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
                if(!cast.TryGetValue(a,out var f))
                {
                    f=cast[a]=new Figure();
                    string prefix=ally?(a==t.Hero?EquippedCombatClip:a==t.Shield?"KnightBladeBronze":"KnightBlade"):
                        boss?"EarthSentinel":BoardActors.EnemyArtPrefix(a.Data.Type);
                    f.Attack=PrototypeArt.ReadFrames(prefix+(boss?"Swing":"Attack"),ally?(a==t.Hero&&occupation==HeroOccupation.Minister?14:10):6);
                    f.Idle=boss?f.Attack[0]:PrototypeArt.ReadTexture(prefix+(ally?"Guard_00":""));
                    if(a==t.Shield){f.Attack=PrototypeArt.ReadFrames("AidShield",6);f.Idle=f.Attack[0];}
                    if(a==t.Sword)
                    {
                        f.Attack=SwordFrames("Strike",14);
                        f.Hit=SwordFrames("Hit",3);f.IdleCycle=SwordFrames("Guard",16);f.Idle=f.IdleCycle[0];
                    }
                    if(a==t.Shield)f.Hit=PrototypeArt.ReadFrames("AidOverhead",3);
                    f.Hit=PrototypeArt.ReadFrames(prefix+"Hit",3);
                    f.Fall=PrototypeArt.ReadFrames(prefix+(ally||boss?"Fall":"Defeat"),ally||boss?6:5);
                    if(Resources.Load<Texture2D>("CombatGuard/"+prefix+"Stance_00")&&a!=t.Shield&&a!=t.Sword)
                        f.Guard=new BattleStage.GuardLoop(prefix,a==t.Hero&&t.Boxer?45:prefix=="BoardWarrior"?66:44);
                    f.Shade=battleStage.TacticalArt("Shadow",null);
                    f.Image=battleStage.TacticalArt(a.Name,f.Idle);
                    // Source combat frames face left. Mirror the whole friendly sequence, including hit and recovery.
                    if(ally)f.Image.uvRect=new Rect(1,0,-1,1);
                }
                f.Foot=ally?(a==t.Hero?new Vector3(.215f,.43f,1.12f):a==t.Shield?new Vector3(.39f,.525f,.84f):new Vector3(.091f,.583f,.94f)):
                    BattlefieldFormation.Slot(false,t.Foes.Count,a.Id-4);
                if(boss)f.Foot.z*=1.19f;
                if(!ally)f.Foot.y=Mathf.Max(.483f,f.Foot.y);
                if(t.Foes.Count==4&&a.Id==6)f.Foot.x=.562f;
                var pos=f.Foot;
                RpgUi.Place(f.Shade.rectTransform,pos.x-.066f,pos.y-.016f,pos.x+.066f,pos.y+.017f);
                bool show=a.Alive&&!(t.Finished&&a!=t.Hero&&ally);
                f.Shade.gameObject.SetActive(show);f.Image.gameObject.SetActive(show);
                Position(f,pos);
            }
            foreach(var f in cast.Values.OrderByDescending(a=>a.Foot.y))f.Image.transform.SetAsLastSibling();
        }
        private void Position(Figure f,Vector3 foot)
        {
            if(!f.Image.texture)return;
            float h=.338f*foot.z,w=h*f.Image.texture.width/f.Image.texture.height*theater.rect.height/Mathf.Max(1,theater.rect.width);
            RpgUi.Place(f.Image.rectTransform,foot.x-w/2,foot.y-.068f*foot.z,foot.x+w/2,foot.y+h-.068f*foot.z);
        }
        private void TacticalTick()
        {
            UpdateLayoutSettings();
            MaintainExitMenuFocus();
            if(MenuIsOpen)return;
            if(control)PlaceCombatFrame(control,reviewing?LayoutPart.Result:cardQuestion?LayoutPart.Question:LayoutPart.Commands);
            if(!playingMoves)
            {
                foreach(var pair in cast)
                {
                    var f=pair.Value;
                    f.Guard?.Tick(f.Image,f.Idle,Time.deltaTime,false);
                    if(f.IdleCycle!=null)f.Image.texture=f.IdleCycle[(int)(Time.time*9)%16];
                    else if(pair.Key.Id==2)
                        f.Image.texture=f.Attack[(int)Mathf.PingPong(Time.time*3+pair.Key.Id,1.99f)]??f.Idle;
                    Position(f,f.Foot);
                }
            }
            if(timed!=null)
            {
                clock+=Time.deltaTime;
                timeLabel.text=$"{timed.SecondsRemaining(clock):0.0} s";
                if(timed.TryExpire(clock))AnswerTactics(false);
            }
        }
        private void ClearTacticalUI()
        {
            foreach(var r in new[]{tagLayer,control,detail})if(r){r.gameObject.SetActive(false);Destroy(r.gameObject);}
        }
        private void DisplayTactics()
        {
            ClearTacticalUI();SyncCast();
            var t=tactics;
            tagLayer=GearPanel(layoutScreen,"Intentions",0,0,1,1,Color.clear);
            bool locked=reviewing||cardQuestion;
            foreach(var a in t.Foes.Concat(t.Friends).Where(a=>a.Alive))
            {
                if(t.Finished&&a.Id is 1 or 2)continue;
                var foot=cast[a].Foot;
                bool enemy=a.Id>=4;
                float w=enemy&&t.Foes.Count==4&&a.Id>=6?.127f:enemy?.165f:.158f,x=Mathf.Clamp(foot.x-w/2,.008f,.992f-w);
                float y=Mathf.Min(.905f,foot.y+.219f*foot.z);
                if(a==t.Hero){x=.184f;y=.665f;}
                // Preserve the formation spacing when moving either set of nameplates.
                Vector2 offset=layout.positions[(int)(enemy?LayoutPart.Enemy:LayoutPart.Hero)]-(enemy?new Vector2(.5f,1):Vector2.zero);
                x=Mathf.Clamp(x+offset.x*.12f,0,1-w);
                y=Mathf.Clamp(y+offset.y*.105f,.02f,.92f);
                bool active=enemy&&t.Focus==a;
                string tag=a==t.Hero?HeroOccupations.Name(occupation):a.Name;
                string state=enemy?a.Intent:a==t.Hero?$"Faith {t.Faith}/{t.MaxFaith}   ·   Armor {t.Armor.HP}":
                    a==t.Sword?t.Hold?"Hold":t.Pin==null?"Follow":"Mark "+t.Pin.Name:t.LostCover?"Cover spent":t.Protect==0?"Guard hero":t.Protect==1?"Guard sword":"Guard self";
                void Select()
                {
                    if(locked)return;
                    if(enemy)
                    {
                        if(tactic==S.Flurry&&a!=t.Focus)t.Second=t.Second==a?null:a;
                        else {t.Focus=a;if(!t.Options().Contains(tactic))tactic=t.Defense?S.Block:S.Attack;}
                    }
                    else if(a==t.Sword)
                    {
                        if(t.Hold)t.Hold=false;
                        else if(t.Pin!=null){t.Hold=true;t.Pin=null;}
                        else t.Pin=t.Focus;
                    }
                    else if(a==t.Shield)t.Protect=t.Protect==0&&t.Sword?.Alive!=true?2:(t.Protect+1)%3;
                    DisplayTactics();
                }
                var bar=TacButton(tagLayer,"",x,y,x+w,y+.076f,Select,active);
                var r=(RectTransform)bar.transform;
                if(active||!t.Defense&&enemy&&t.Affected(tactic).Contains(a))RpgUi.Frame(r,RpgUi.Gold);
                ShopText(r,tag+"   "+a.HP+"/"+a.Max,.12f,.53f,.99f,1,20,active?RpgUi.Gold:RpgUi.Ivory);
                ShopText(r,state,.12f,.045f,.99f,.51f,19,new Color32(239,206,144,255));
                GearPanel(r,"HP",.02f,.006f,.02f+.96f*a.HP/a.Max,.054f,enemy?new Color32(213,81,89,255):Patina);
                int icon=a==t.Shield?9:a==t.Sword?13:!enemy?15:a.Major?3:a.Plan switch {
                    T.Move.Strike=>a.Card.EnemyUsesRangedWeapon?14:13,T.Move.Mend=>15,T.Move.Protect=>9,T.Move.Curse=>2,T.Move.Prepare=>12,_=>10};
                var symbol=PouchIcon(r,.07f,.52f,32);symbol.texture=Resources.Load<Texture2D>("StatusAtlas");
                symbol.uvRect=new Rect(icon%4*.25f,(3-icon/4)*.25f,.25f,.25f);
                if(enemy)
                {
                    var events=r.gameObject.AddComponent<EventTrigger>();
                    var enter=new EventTrigger.Entry{eventID=EventTriggerType.PointerEnter};
                    enter.callback.AddListener(_=>{
                        if(detail)Destroy(detail.gameObject);
                        detail=GearPanel(tagLayer,"Intent",.305f,.887f,.593f,.996f,Leather);
                        ShopText(detail,Describe(a),.02f,.04f,.98f,.96f,19,RpgUi.Ivory);
                    });
                    var exit=new EventTrigger.Entry{eventID=EventTriggerType.PointerExit};
                    exit.callback.AddListener(_=>{if(detail)Destroy(detail.gameObject);});
                    events.triggers.Add(enter);events.triggers.Add(exit);
                    var hit=GearPanel(tagLayer,"Target "+a.Name,foot.x-.057f,foot.y,foot.x+.057f,y,Color.clear);
                    hit.GetComponent<Image>().raycastTarget=true;
                    hit.gameObject.AddComponent<Button>().onClick.AddListener(()=>Select());
                }
            }
            var ribbon=GearPanel(tagLayer,"Initiative",.012f,.931f,.30f,.991f,Leather);
            ShopText(ribbon,$"ROUND {t.Round}     Hero {t.HeroRoll}   /   Host {t.GroupRoll}     World Fear {t.World}",0,0,1,1,20,RpgUi.Gold);
            TacButton(tagLayer,"Leave",.012f,.014f,.10f,.073f,ReturnToConstruct);
            control=GearPanel(layoutScreen,"Tactics",0,0,1,1,Leather);
            RpgUi.Frame(control,RpgUi.Gold);
            PlaceCombatFrame(control,reviewing?LayoutPart.Result:cardQuestion?LayoutPart.Question:LayoutPart.Commands);
            if(reviewing)ReviewTactics();
            else if(cardQuestion)ShowTacticalQuestion();
            else Commands();
        }
        private static string Describe(U a)=>$"{a.Name}   Lv {a.Level}   {((TriviaBattle.FearRank)a.Data.Rank)}   ·   {a.Data.Job}   ·   {a.HP}/{a.Max} HP\n"+
            $"Guard {a.Guard}   Soak {a.Soak}   Fear {a.Fear}/{a.Cap}   ·   {a.Intent}"+(a.Direct?"   STR "+a.Strike:"")+a.State;
    }
}
#endif
