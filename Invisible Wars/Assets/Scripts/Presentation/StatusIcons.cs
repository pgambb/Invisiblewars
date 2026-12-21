using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private enum Tone { Curse, Injury, Defense, Faith, Blessing }
        private readonly struct Effect
        {
            public readonly string Name, Detail, Source;
            public readonly int Art, Count;
            public readonly Tone Kind;
            public Effect(string name,int art,Tone kind,string detail,int count=0,string source="")
                => (Name,Art,Kind,Detail,Count,Source)=(name,art,kind,detail,count,source);
            public Color Tint => Kind switch {
                Tone.Curse=>new Color32(211,130,255,255), Tone.Injury=>new Color32(255,102,93,255),
                Tone.Defense=>new Color32(109,184,255,255),Tone.Faith=>new Color32(80,232,207,255),_=>Highlight };
        }

        private sealed class Badge
        {
            public RectTransform Frame;
            public CanvasGroup Group;
            public TMP_Text Number;
            public Effect Info;
            public float Start, End=-1;
        }
        private sealed class Strip
        {
            public LayoutPart Part;
            public RectTransform Frame;
            public readonly List<Badge> Icons=new();
            public readonly List<Effect> Current=new();
            public TMP_Text Popup;
            public float Until;
            public object Owner;
        }
        private Strip mapRow, heroRow, enemyRow;
        private RectTransform effectTip;
        private TMP_Text tipTitle, tipBody;
        private Badge hoveredEffect;
        private float nextEffectRead;
        private Texture2D statusArt;

        private void CreateEffectRows(Transform parent)
        {
            Strip Make(LayoutPart part)
            {
                var frame=GearPanel(parent,PartNames[(int)part],0,0,0,0,Color.clear);
                var popup=GearText(parent as RectTransform,"Applied effect",0,0,0,0,24);
                popup.fontStyle=FontStyles.Bold;
                popup.outlineWidth=.26f;
                popup.outlineColor=Color.black;
                popup.alignment=TextAlignmentOptions.Center;
                popup.rectTransform.sizeDelta=new Vector2(360,86);
                popup.gameObject.SetActive(false);
                return new Strip{Part=part,Frame=frame,Popup=popup};
            }
            mapRow=Make(LayoutPart.MapEffects);
            heroRow=Make(LayoutPart.HeroEffects);
            enemyRow=Make(LayoutPart.EnemyEffects);
            effectTip=GearPanel(parent,"Status details",0,0,0,0,new Color32(28,18,14,249));
            RpgUi.Frame(effectTip,RpgUi.Gold);
            tipTitle=GearText(effectTip,"Name",0,0,0,0,22);
            tipTitle.fontStyle=FontStyles.Bold;
            tipBody=GearText(effectTip,"Mechanics",0,0,0,0,19);
            foreach(var line in new[]{tipTitle,tipBody})
            {
                line.alignment=TextAlignmentOptions.TopLeft;
                line.rectTransform.anchorMin=line.rectTransform.anchorMax=line.rectTransform.pivot=Vector2.up;
                line.raycastTarget=false;
            }
            effectTip.gameObject.SetActive(false);
        }

        private Badge CreateBadge(RectTransform row,Effect info,int index)
        {
            var frame=GearPanel(row,info.Name,0,0,0,0,new Color32(24,15,14,232));
            frame.sizeDelta=Vector2.one*40;
            frame.anchoredPosition=new Vector2(20+46*index,20);
            RpgUi.Frame(frame,info.Tint);
            var image=PouchIcon(frame,.5f,.5f,35);
            image.texture=statusArt ??= Resources.Load<Texture2D>("StatusAtlas");
            image.uvRect=new Rect(info.Art%4*.25f,(3-info.Art/4)*.25f,.25f,.25f);
            var text=GearText(frame,"Remaining",.24f,0,1,.55f,19);
            text.alignment=TextAlignmentOptions.BottomRight;
            text.outlineWidth=.35f;
            text.outlineColor=Color.black;
            text.fontStyle=FontStyles.Bold;
            text.raycastTarget=false;
            var badge=new Badge{Frame=frame,Group=frame.gameObject.AddComponent<CanvasGroup>(),Number=text,Info=info,Start=Time.unscaledTime};
            if(row.parent!=sampleScreen)
            {
                frame.GetComponent<Image>().raycastTarget=true;
                var events=frame.gameObject.AddComponent<EventTrigger>();
                var enter=new EventTrigger.Entry{eventID=EventTriggerType.PointerEnter};
                enter.callback.AddListener(_=>hoveredEffect=badge);
                var exit=new EventTrigger.Entry{eventID=EventTriggerType.PointerExit};
                exit.callback.AddListener(_=>{if(hoveredEffect==badge)hoveredEffect=null;});
                events.triggers.Add(enter);
                events.triggers.Add(exit);
            }
            return badge;
        }

        // Negative X denotes automatic attachment. Dragging stores a normal layout fraction.
        private Vector2 IconFraction(LayoutPart part,bool sample,Vector2 travel)
        {
            bool map=part==LayoutPart.MapEffects;
            bool foe=part==LayoutPart.EnemyEffects;
            var root=sample?sampleScreen:layoutScreen;
            RectTransform hud=map?(RectTransform)boardPanel.transform:
                sample?samples[(int)(foe?LayoutPart.Enemy:LayoutPart.Hero)]:
                bossShown!=null?(foe?bossFoe:bossHero):
                foe && nameTag && nameTag.gameObject.activeInHierarchy?(RectTransform)nameTag.transform:
                (RectTransform)(foe?enemyHealthLabel:heroHealthLabel).transform.parent;
            Vector2 edge=(Vector2)(map?layoutScreen:root).InverseTransformPoint(hud.TransformPoint(hud.rect.min))-(map?layoutScreen:root).rect.min;
            float height=hud.rect.height*hud.localScale.y;
            float size=40*FrameScale(part,SampleSize(part));
            if(map) edge.x+=hud.rect.width*.011f;
            edge.y+=map || edge.y<size+5.5f ? height+6 : -size-6;
            return new Vector2(Mathf.Clamp01(edge.x/Mathf.Max(1,travel.x)),Mathf.Clamp01(edge.y/Mathf.Max(1,travel.y)));
        }

        private void PlaceIcons(RectTransform rect,LayoutPart part,int count,bool sample)
        {
            float scale=FrameScale(part,SampleSize(part));
            Vector2 area=layoutScreen.rect.size;
            var natural=new Vector2(count*46-6,40);
            scale=Mathf.Min(scale,area.x/natural.x);
            var travel=area-natural*scale;
            var pos=layout.positions[(int)part];
            var at=pos.x<0 ? IconFraction(part,sample,travel)*travel : pos*(area-SampleSize(part)*scale);
            rect.pivot=rect.anchorMin=rect.anchorMax=Vector2.zero;
            rect.sizeDelta=natural;
            rect.localScale=Vector3.one*scale;
            rect.anchoredPosition=Vector2.Max(Vector2.zero,Vector2.Min(travel,at));
        }

        private void ShowEffectTip(Badge badge)
        {
            var e=badge.Info;
            tipTitle.color=e.Tint;
            tipTitle.text=e.Name+"  ·  "+(e.Kind<=Tone.Injury?"Negative":"Positive");
            tipBody.text=e.Detail+(e.Source==""?"":"\n<color=#DFBD82>"+e.Source+"</color>");
            float y=10;
            foreach(var line in new[]{tipTitle,tipBody})
            {
                float h=Mathf.Ceil(line.GetPreferredValues(line.text,342,1000).y)+4;
                line.rectTransform.anchoredPosition=new Vector2(14,-y);
                line.rectTransform.sizeDelta=new Vector2(342,h);
                y+=h;
            }
            effectTip.sizeDelta=new Vector2(370,y+8);
            var box=badge.Frame;
            Vector2 top=(Vector2)layoutScreen.InverseTransformPoint(box.TransformPoint(new Vector2(0,20)))-layoutScreen.rect.min;
            var space=layoutScreen.rect.size-effectTip.sizeDelta;
            float bottom=top.y+9;
            if(bottom>space.y)bottom=top.y-40*box.parent.localScale.y-9-effectTip.sizeDelta.y;
            effectTip.pivot=Vector2.zero;
            effectTip.anchoredPosition=Vector2.Max(Vector2.zero,Vector2.Min(space,new Vector2(top.x-100,bottom)));
            effectTip.gameObject.SetActive(true);
        }

        private void UpdateEffectRows()
        {
            if(mapRow==null || !layoutScreen)return;
            bool ready=run!=null && !storyRunning && !MenuIsOpen && !Arranging;
            bool combat=ready && battle!=null && !battle.IsFinished && onBattleStage && battleStage && !battleStage.Previewing;
            bool read=Time.unscaledTime>=nextEffectRead;
            if(read)nextEffectRead=Time.unscaledTime+.1f;
            UpdateStrip(mapRow,ready && !onBattleStage && boardPanel.activeInHierarchy,run,read);
            UpdateStrip(heroRow,combat && (bossShown!=null || heroHealthLabel.gameObject.activeInHierarchy),battle,read);
            UpdateStrip(enemyRow,combat && (bossShown!=null || nameTag && nameTag.gameObject.activeInHierarchy ||
                (!battleStage.HasDepth && enemyHealthLabel.gameObject.activeInHierarchy)),battle,read);
            if(hoveredEffect!=null && hoveredEffect.Frame && hoveredEffect.Frame.gameObject.activeInHierarchy && hoveredEffect.End<0)
                ShowEffectTip(hoveredEffect);
            else { hoveredEffect=null; effectTip.gameObject.SetActive(false); }
        }

        private void UpdateStrip(Strip row,bool visible,object owner,bool read)
        {
            float now=Time.unscaledTime;
            if(row.Owner!=owner)
            {
                foreach(var icon in row.Icons)Destroy(icon.Frame.gameObject);
                row.Icons.Clear();
                row.Owner=owner;
                row.Until=0;
                read=true;
            }
            if(!visible)
            {
                if(row.Frame.gameObject.activeSelf)row.Frame.gameObject.SetActive(false);
                if(row.Popup.gameObject.activeSelf)row.Popup.gameObject.SetActive(false);
                return;
            }
            if(read || !row.Frame.gameObject.activeSelf && row.Icons.Count>0)
            {
                row.Current.Clear();
                CollectEffects(row);
                foreach(var icon in row.Icons)
                    if(icon.End<0 && !row.Current.Exists(e=>e.Name==icon.Info.Name)) icon.End=now;
                string added="";
                foreach(var info in row.Current)
                {
                    var icon=row.Icons.Find(i=>i.Info.Name==info.Name);
                    if(icon==null || icon.End>=0)
                    {
                        if(icon==null){icon=CreateBadge(row.Frame,info,row.Icons.Count);row.Icons.Add(icon);}
                        icon.Start=now; icon.End=-1;
                        added+=(added==""?"":"\n")+$"<color=#{ColorUtility.ToHtmlStringRGB(info.Tint)}>{info.Name}</color>";
                    }
                    icon.Info=info;
                    icon.Number.text=info.Count>0?info.Count.ToString():"";
                }
                if(added!=""){row.Popup.text=added;row.Until=now+2;}
            }
            for(int i=row.Icons.Count-1;i>=0;i--)
            {
                var icon=row.Icons[i];
                if(icon.End>=0 && now-icon.End>=.32f)
                {
                    Destroy(icon.Frame.gameObject);
                    row.Icons.RemoveAt(i);
                    continue;
                }
                icon.Group.alpha=icon.End<0?1:Mathf.Clamp01(1-(now-icon.End)/.32f);
                float t=Mathf.Clamp01((now-icon.Start)/.58f);
                icon.Frame.localScale=Vector3.one*(reduceStoryMotion?1:1+.18f*Mathf.Sin(Mathf.PI*t));
            }
            row.Frame.gameObject.SetActive(row.Icons.Count>0);
            if(row!=mapRow && UsesCombatFrames && layout.positions[(int)row.Part].x<0)
                PlaceCombatFrame((RectTransform)(row==heroRow?heroHealthLabel:enemyHealthLabel).transform.parent,
                    row==heroRow?LayoutPart.Hero:LayoutPart.Enemy);
            if(row.Icons.Count>0)
            {
                PlaceIcons(row.Frame,row.Part,row.Icons.Count,false);
                for(int i=0;i<row.Icons.Count;i++)row.Icons[i].Frame.anchoredPosition=new Vector2(20+i*46,20);
            }
            row.Popup.gameObject.SetActive(row.Until>now);
            if(row.Until<=now)return;
            Vector2 point;
            if(row==mapRow)
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle(layoutScreen,boardCamera.WorldToScreenPoint(hero.position),layoutCanvas.worldCamera,out point);
                point.y+=65;
            }
            else point=layoutScreen.InverseTransformPoint(battleStage.EffectTop(row==enemyRow));
            point-=layoutScreen.rect.min;
            point.y+=reduceStoryMotion?0:18*(2-row.Until+now);
            var margin=row.Popup.rectTransform.sizeDelta*.5f;
            row.Popup.rectTransform.anchoredPosition=Vector2.Max(margin,Vector2.Min(layoutScreen.rect.size-margin,point));
            row.Popup.alpha=Mathf.Clamp01((row.Until-now)*3);
        }

        private void CollectEffects(Strip row)
        {
            void Add(string name,int art,Tone tone,string detail,int count=0,string source="")
                =>row.Current.Add(new Effect(name,art,tone,detail,count,source));
            var b=battle;
            if(row==enemyRow)
            {
                if(b.EnemyBleedRemaining>0)Add("Bleeding",11,Tone.Injury,$"Lose 1 unblockable HP per question for {b.EnemyBleedRemaining} more questions.",b.EnemyBleedRemaining,"Goliath’s Sword");
                if(b.EnemyStunTurns>0)Add("Stunned",15,Tone.Curse,$"Cannot act for {b.EnemyStunTurns} more turns.",b.EnemyStunTurns);
                if(b.RampartHealth>0)Add("Earth Rampart",9,Tone.Defense,$"Absorbs {b.RampartHealth} more damage before breaking.",b.RampartHealth);
                if(b.MantleHot)Add("Ember Mantle",3,Tone.Defense,$"{b.EnemyChance(25)}% chance to ignite an attacker on contact.",b.MantleRemaining);
                if(b.ChargingQuestions>0)Add("Charging",1,Tone.Blessing,$"Block up to 2 damage. Gain 2 extra Fear per question for {b.ChargingQuestions} more questions.",b.ChargingQuestions);
                if(b.Gathering)Add("Gather Dread",1,Tone.Blessing,$"Spend this action gathering up to {b.GatherAvailable(run)} World Fear. A correct Very Hard attack prevents the draw.",1);
                if(b.PitchWallTurns>0)Add(FearSpecials.Name(b.ActivePitchWall),9,Tone.Defense,$"{b.WallIgnitionChance}% chance to ignite an attacker crossing the wall. {b.PitchWallTurns} turns left.",b.PitchWallTurns);
                return;
            }
            if(run.PitchMarked && (row==mapRow || !b.PitchSuppressed))Add("Pitch Mark",5,Tone.Injury,"The next qualifying fire hit deals 1 extra damage.",1);
            if(robeActive)Add("Jonathan’s Robe",9,Tone.Defense,"Reserves 6 maximum Faith. Prevents new harmful conditions until switched off.");
            if(hipInjury)Add("Hip injury",11,Tone.Injury,"Maximum HP reduced by 2 for the campaign.");
            if(faithBlessing>0)Add("Faith blessing",14,Tone.Faith,$"+{faithBlessing} maximum Faith for the campaign.");
            if(row==mapRow)
            {
                var current=ActiveBoardEffect;
                if(current.Length>0)
                {
                    var parts=current.Split('·');
                    int art=boardEffects.Bane switch {
                        BoardBane.Slowed=>0,BoardBane.PoisonCloud=>2,BoardBane.Ashfall=>3,BoardBane.UnnaturalNight=>4,
                        BoardBane.TangledTrails=>5,BoardBane.Doubt=>10,
                        BoardBane.None=>boardEffects.Boon switch {BoardBoon.WidowOil=>7,BoardBoon.BuddingRod=>5,_=>6},_=>1};
                    bool bad=boardEffects.Bane!=BoardBane.None;
                    Add(parts[0].Trim(),art,bad?Tone.Curse:art==7?Tone.Faith:Tone.Blessing,parts[1].Trim()+"."+
                        (run.UnnaturalNight?$" {run.NightHoursRemaining} hours left.":""),run.NightHoursRemaining,
                        bad?"World Fear · Until cleared, replaced or ended":"Board blessing · Until replaced or ended");
                }
                if(run.AltarStanding)Add("Sacred altar",8,Tone.Faith,$"{run.AltarHp}/12 HP. Converts up to {run.AltarDrain} World Fear to Faith each turn while standing.");
                if(boardPoison)Add("Poisoned",2,Tone.Injury,"Carries into combat. Take 1 extra damage on a miss until cured.");
                if(pendingTrialHealth>0)Add("Trial blessing",15,Tone.Blessing,$"+{pendingTrialHealth} temporary HP next encounter.",1);
                if(treasures!=null && clothHeals<2 && treasures.Count(Treasure.TravelersPrayerCloth)>0)
                    Add("Prayer Cloth",10,Tone.Blessing,$"Restores 1 lost HP every 8 spaces. {clothSteps%8}/8 spaces walked. {2-clothHeals} heals left.",2-clothHeals,"Traveler’s Prayer Cloth");
                if(freezeNextPatrols)Add("Frozen patrols",9,Tone.Defense,"Patrols stay still on the next committed roll.",1,"Gideon’s Fleece");
                if(mosesArmed)Add("Moses’ Rod",14,Tone.Blessing,"Removes eligible enemies along the next roll.",1);
                if(jawboneArmed)Add("Samson’s Jawbone",13,Tone.Blessing,"The next roll stops at the first eligible enemy.",1);
                return;
            }
            if(firstBattleQuestion && boardEffects.Bane==BoardBane.Ashfall && !InMosesQuiz && !b.IsAngelTrial)
                Add("Ashfall",3,Tone.Curse,"The first battle question loses 2 seconds.",1,"World Fear");
            if(b.CurseTurns>0)Add("Fire Curse",3,Tone.Curse,$"A miss adds 3 damage before criticals. {b.CurseTurns} turns left.",b.CurseTurns);
            if(b.FaithSkillsDisabled)Add("Faith skills stunned",7,Tone.Curse,$"Cannot use Faith skills for {b.FaithLockTurns} questions.",b.FaithLockTurns);
            if(b.ItemsDisabled)Add("Items stunned",5,Tone.Curse,$"Cannot use items for {b.ItemLockTurns} questions.",b.ItemLockTurns);
            if(b.BlessedAttacks)Add("Blessed attacks",13,Tone.Blessing,"+1 damage and pierces spirit resistance.");
            if(b.ScanActive)Add("Scan",1,Tone.Faith,b.ScholarScan?$"1.5× damage for {b.ScanPrepaid} more actions.":$"{b.ScanPrepaid} prepaid. Reserves {b.ScanRequirement} maximum Faith.",b.ScanPrepaid);
            if(b.VeiledDefense)Add("Veil of Confusion",1,Tone.Curse,"This defense draws a multiple-choice question from across the Bible.",1);
            if(b.WorldSlowed)Add("Slowed",0,Tone.Curse,$"Question timer runs {b.TimerAcceleration}% faster.",0,"World Fear");
            if(b.Netted)Add("Cargo net",5,Tone.Injury,"The next close attack is held.",1);
            if(b.AshCovered)Add("Ash",3,Tone.Curse,"The next attack earns no Faith.",1);
            if(b.ShockRank>0)Add("Shocked",15,Tone.Curse,b.ShockRank==2?"Hard and Very Hard locked.":"Very Hard locked.");
            if(b.ChillRate>0)Add("Chilled",4,Tone.Injury,$"Chill accelerates the timer by {b.ChillRate}%. Current total {b.TimerAcceleration}%.");
            if(b.HasExposure)Add("Exposure",12,Tone.Injury,b.FieldStatus,b.PitchQuestions);
            if(b.Believing || b.ShelterPoints>0 || b.ShelterQuestions>0)
                Add(b.WeatherDefense,9,Tone.Defense,"Protection from environmental effects. "+b.FieldStatus,b.ShelterQuestions>0?b.ShelterQuestions:b.ShelterPoints);
            foreach(var (name,detail) in b.DescribeHeroEffects())
            {
                switch(name)
                {
                    case "Goliath’s Sword":case "Incoming hit":case "Faith committed":break;
                    case "Shaken":Add(name,1,Tone.Curse,detail,b.ShakenQuestions);break;
                    case "Burning":Add(name,3,Tone.Injury,detail+$" Otherwise {b.HeroChance("Extinguish",25)}% chance to go out.");break;
                    case "Poisoned":Add(name,2,Tone.Injury,detail);break;
                    case "Faith ability locked":Add(name,7,Tone.Curse,detail,1);break;
                    case "Question timer modifier":Add(name,12,b.TimerPenalty>0?Tone.Curse:Tone.Blessing,detail,1);break;
                    case "Temporary health":Add(name,9,Tone.Defense,detail,b.TemporaryHealth);break;
                    case "Hedge of Protection":case "Joseph’s Coat":case "Divine Intervention":Add(name,9,Tone.Defense,detail,1);break;
                    case "Hezekiah’s Fig Poultice":Add(name,6,Tone.Blessing,detail,b.PoulticeRemaining);break;
                    case "Double Strike":case "Piercing spear":case "Samson’s Jawbone":case "David’s Smooth Stone":Add(name,13,Tone.Blessing,detail,name=="Piercing spear"?0:1);break;
                    case "Scribe’s Bookmark":case "Discernment II":case "Elijah’s Girdle":Add(name,name=="Elijah’s Girdle"?12:10,Tone.Faith,detail,1);break;
                    default:
                        if(b.QuestionEffect!=FearSpecial.None && name==FearSpecials.Name(b.QuestionEffect))
                            Add(name,1,Tone.Curse,QuestionMechanic(b),1,"Enemy Fear · One question");
                        else Add(name,14,Tone.Faith,detail);
                        break;
                }
            }
        }

        private static string QuestionMechanic(TriviaBattle b)=>b.QuestionEffect switch
        {
            FearSpecial.FerociousTaunt=>$"Raises difficulty by one tier if available. {b.EnemyChance(25)}% chance to raise it by two instead.",
            FearSpecial.CheapShot=>"The enemy can replace the next unanswered multiple-choice question.",
            FearSpecial.VeilOfDoubt=>"Shuffles answers and reduces Faith earned by 1.",
            FearSpecial.CounterfeitReward=>"Reduces Faith earned by 1.",
            FearSpecial.DirtyTricks=>"Easy is unavailable.",
            FearSpecial.WordsOfDoubt or FearSpecial.Pressure=>"Easy and Medium are unavailable.",
            FearSpecial.LoadedChoice=>"The highest available difficulty is locked.",
            FearSpecial.ShieldPin=>"Pins the Knight’s shield on a miss.",
            FearSpecial.TwistedWords=>"Changes the next question to true or false.",
            _ when b.ScramblesAnswers=>"Shuffles the answer choices.",
            _ when b.ExpandsChoices=>"Adds extra answer choices.",
            _ when b.TimerPenalty>0=>$"Removes {b.TimerPenalty} seconds from the question timer.",
            _=>"Changes the next question. Check the available difficulties before answering."
        };
    }
}
