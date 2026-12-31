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
        private RectTransform partyDock,intentDock;
        private static readonly Color Coffee=new Color32(32,20,12,252);
        private static readonly Color Parchment=new Color32(255,236,206,255);
        private static string Clean(string s)=>System.Text.RegularExpressions.Regex.Replace(s,"(?<=[a-z])(?=[A-Z])"," ");
        private string Title(U a)
        {
            if(a==null)return "—";
            if(a.Bound)return "Bound spirit "+(a.Id-3);
            if(a==tactics.Hero)return HeroOccupations.Name(occupation);
            if(tactics.TwinCaptors&&a.Id>=4)return a.Name.Substring(2);
            if(tactics.Siege&&a.Id>=4)return a.Id switch {4=>"Dragon",5=>"Beast",_=>"False Prophet"};
            if(!constructFighting&&battle?.IsBoss==true&&a.Data?.Rank==3)return battleEnemyName;
            if(!constructFighting&&a==tactics.Foes[0]&&(IdolBearerFormation||battle?.IsAngelTrial==true||battle?.IsPickpocket==true||battle?.GroveSpirit==true||race!=null||crossingSpirit>=0))return battleEnemyName;
            if(a.Name=="Roaring Lion")return a.Name;
            if(a.Id<4)return tactics.Ghost(a)?a.Name+" · Spirit":a.Name;
            string root=Clean(a.Name.Substring(a.Name.IndexOf(' ')+1));
            var like=tactics.Foes.Where(x=>x.Name.EndsWith(" "+a.Name.Split(' ')[1])).ToList();
            return like.Count<2?root:root+" "+(like.IndexOf(a)+1);
        }
        private string PlanName(U a)
        {
            if(a.Bound)return "Cast Out "+a.BanishTurns;
            if(a.Plan==T.Move.Haste)return a.Done?"Spent":$"Haste +1 - stop on {DifficultyName(a.Card.FearCounterTier)}+";
            if(a.Plan==T.Move.Taunt)return "Provoking Roar - 5 Fear";
            if(a.Plan==T.Move.DarkShield)return "Dark Shield → "+Title(a.Target);
            if(a.Done)return "Spent";
            if(a.Target!=null&&!a.Target.Alive)return "Canceled";
            if(tactics.TwinCaptors&&a.Plan==T.Move.Protect)return "Covering Guard";
            if(a.Direct&&TriviaBattle.SweepsParty(a.Power)&&(tactics.Pair!=null||tactics.Guardian!=null))
                return FearSpecials.Name(a.Power)+" · All "+a.Damage;
            if(a.Data?.Creature!=null){
                if(a.Plan==T.Move.Croak)return "Corrupting Croak · recover Fear";
                if(a.Plan==T.Move.RoaringFear)return "Roaring Fear · all allies";
                if(a.Plan==T.Move.Curse)return "Unclean Influence · Faith recovery";
                if(a.Direct)return T.CreatureStrike(a)+" "+a.Damage;
            }
            if(a.Direct)return (a.Major?(a.Power==FearSpecial.None?"Dread":FearSpecials.Name(a.Power)):a.Card.EnemyUsesRangedWeapon?"Shot":"Strike")+" "+a.Damage;
            return a.Plan switch {T.Move.Mend=>"Heal Other",T.Move.Cleanse=>"Cleanse",T.Move.Empower=>"Dark Empowerment",T.Move.Prepare=>"Prepare Dread",T.Move.Gather=>"Gather Dread",_=>a.Plan.ToString()};
        }
        private void PlaceTacticalPanel(RectTransform frame,LayoutPart part)
        {
            if(!frame)return;
            var size=layoutScreen.rect.size;
            float scale=1+.05f*Steps(part);
            var pos=layout.positions[(int)part];
            if(part==LayoutPart.Plates)
            {
                frame.anchorMin=frame.anchorMax=frame.pivot=new Vector2(.5f,.5f);
                frame.sizeDelta=new Vector2(156,PlateHeight);frame.localScale=Vector3.one*scale;
                frame.anchoredPosition=new Vector2(0,(pos.y-.5f)*144+274);
                return;
            }
            frame.anchorMin=frame.anchorMax=frame.pivot=Vector2.zero;
            frame.sizeDelta=new Vector2(1900,174);
            frame.localScale=new Vector3(size.x/1920*Mathf.Min(1,scale),size.y/1080*scale,1);
            // The dock scales independently on each axis. Keep the portrait circular.
            if(part==LayoutPart.ActionDock&&frame.Find("Party/Portrait") is RectTransform seal)
            {
                var s=frame.localScale;
                float side=Mathf.Min(s.x,s.y);
                if(side>0)seal.localScale=new Vector3(side/s.x,side/s.y,1);
            }
            frame.anchoredPosition=Vector2.Scale(size-Vector2.Scale(frame.rect.size,frame.localScale),new Vector2(Mathf.Clamp01(pos.x),Mathf.Clamp01(pos.y)));
        }
        private void TacticalSample(RectTransform frame,LayoutPart part)
        {
            frame.GetComponent<Image>().color=Color.clear;
            if(part==LayoutPart.Plates){PlateArt(frame,"Warrior",null,13);return;}
            var dock=BuildCombatDock(frame,occupation);
            dock.Hero.text=HeroOccupations.Name(occupation);dock.Armor.text=$"{GearPiece.Durability(0)}/{GearPiece.Durability(0)}";
            dock.Hp.text="HP      10/10";dock.Faith.text="Faith   8/12";
            SetBarFill(dock.Resource,8f/12);
            dock.Enemy.text="Warrior     7/7 HP";dock.Stats.text="Guard 1     Soak 0";dock.Intent.text="Strike 2";
            string[] names={"Attack","Skills","Gifts","Items","Inspect"};
            for(int i=0;i<names.Length;i++)
                DockCommand(frame,i==1?"Specials":names[i],i,names.Length,()=>{},i==1,names[i],occupation).name=names[i];
            for(int i=0;i<4;i++)DockTier(frame,TierNames[i],i,()=>{});
            MakePreviewInert(frame);
        }
        private static readonly string[] TierNames={"Easy","Medium","Hard","Very Hard"};
        private Button DockCommand(RectTransform frame,string label,int i,int count,Action click,bool selected,string key,HeroOccupation hero)
        {
            float width=.526f/count,x=.464f+i*width;
            var button=InkButton(frame,label,x,.493f,x+width,.985f,click);
            var r=(RectTransform)button.transform;
            string icon=key switch {
                "Attack"=>"attack","Skills"=>HeroArt(hero).emblem,"Items"=>"items","Orders"=>"orders",
                "Inspect"=>"inspect","Gifts"=>"gifts","Reactions"=>"armor",_=>null};
            var glow=InkArt(r,"selection-light",0,-.075f,1,1.075f);
            var star=InkArt(r,"star",.38f,.706f,.55f,1.04f);
            bool withIcon=icon!=null&&label.Length<=9;
            if(withIcon)InkArt(r,icon,.118f,.32f,.323f,.806f).preserveAspect=true;
            var text=ShopText(r,label,withIcon ? .327f : .102f,.201f,.85f,.782f,24,Parchment);
            text.fontSizeMin=12;
            text.fontStyle=FontStyles.Bold;
            button.Bind(InkSprite("tab"),InkSprite("tab-selected"),text,null,star,glow);
            button.Refresh(selected);
            return button;
        }
        private Button DockRow(RectTransform parent,string label,float x,float y,float right,float top,Action click,bool selected=false)
        {
            var button=InkButton(parent,label,x,y,right,top,click);
            var text=ShopText((RectTransform)button.transform,label,.058f,.04f,.885f,.96f,23,Parchment);
            text.fontSizeMin=12;
            button.Bind(InkSprite("row"),InkSprite("row-selected"),text,null,null,null);
            button.Refresh(selected);
            return button;
        }
        private Button DockTier(RectTransform frame,string label,int i,Action click)
        {
            float x=.464f+i*.1315f;
            return DockRow(frame,label,x,.075f,x+.1255f,.455f,click);
        }
        private void InspectFocus()
        {
            CloseFlyout();
            var unit=tactics.Focus;
            HoverUnit(unit,hovered!=unit||!detail||!detail.gameObject.activeSelf);
        }
        private S Basic=>tactics.Defense?S.Block:S.Attack;
        private Treasure? projectile;
        private void ChooseSkill(S skill,Treasure? item=null)
        {
            tactic=skill;projectile=item;tactics.Second=null;DisplayTactics();
        }
        private void Commands()
        {
            var t=tactics;var hero=t.Hero;var enemy=t.Focus;
            var dock=BuildCombatDock(control,occupation,!t.Defense);partyDock=dock.Party;intentDock=dock.Target;
            dock.Hero.text=Title(hero);dock.Armor.text=t.Armor.HP+"/"+t.Armor.MaxHP;
            dock.Hp.text=$"HP      {hero.HP}/{hero.Max}";SetBarFill(dock.Life,(float)hero.HP/hero.Max);
            dock.Faith.text=$"Faith   {t.Faith}/{t.MaxFaith}";SetBarFill(dock.Resource,(float)t.Faith/Math.Max(1,t.MaxFaith));
            dock.Extra.text=string.Join("    ",t.Friends.Skip(1).Where(x=>x.Alive).Select(x=>$"{Title(x)} {(x.Stun>0?"Stunned":x.HP+"/"+x.Max)}"));
            if(t.Siege)
            {
                dock.Extra.text=$"Altar {run.AltarHp}/12 HP";
                if(t.Defense&&t.Book.CanRedirect)
                    DockRow(control,t.Book.Protecting?"Protect Altar: On":"Protect Altar: Off",.012f,.98f,.221f,1.39f,()=>
                    {t.Book.SetProtection(!t.Book.Protecting);DisplayTactics();},t.Book.Protecting);
            }
            if(occupation==HeroOccupation.Psalmist)
            {
                dock.Extra.text=t.MusicStatus;
                var notes=GearPanel(dock.Party,"Crescendo",.008f,.015f,.313f,.204f,new Color(.034f,.06f,.13f,.96f));
                LyreLight.Add(notes).notes=t.Notes;
            }
            if(t.Defense&&string.IsNullOrEmpty(dock.Extra.text)&&t.NeedQuestion)
                dock.Extra.text=!t.DefenseRewardEnabled?"Faith recovery blocked":
                    t.Faith<t.MaxFaith||t.Cost(tactic)>0?"Correct defense +1 Faith":"Faith full";
            if(!t.Defense)
            {
                if(tactic==S.Cleave)
                {
                    var neighbor=t.Affected(tactic).Skip(1).FirstOrDefault();
                    dock.Extra.text=neighbor==null?"<color=#FFBD89>No adjacent foe</color>":"Also targets "+Title(neighbor);
                }
                dock.Enemy.text=$"{Title(enemy)}      {enemy.HP}/{enemy.Max} HP";SetBarFill(dock.TargetLife,(float)enemy.HP/enemy.Max);
                dock.Stats.text=$"Guard {enemy.Guard}      Soak {enemy.Soak}      Lv {enemy.Level}";
                dock.Intent.text=PlanName(enemy)+enemy.State;
            }
            else
            {
                int i=0;
                foreach(var a in t.Living.OrderByDescending(x=>x.Order)){
                    float y=.754f-.249f*i++;
                    string target=t.SiegeTargetsAltar(a)?" > Altar":a.Target==null||a.Target==a?"":" > "+(a.Target==hero?"Hero":Title(a.Target));
                    string intent=a.Plan==T.Move.Haste&&!a.Done
                        ? $"Haste +1 · {DifficultyName(a.Card.FearCounterTier)}+"
                        : PlanName(a);
                    DockRow(intentDock,Title(a)+target+"   "+intent,0,y,1,y+.235f,()=>SelectUnit(a),a==enemy);
                }
            }
            categories.Clear();
            if(t.IsW)WatchHud(t,dock);
            var names=new List<string>{t.Label(Basic),t.Defense?"Reactions":"Skills","Gifts","Items"};
            if(t.Pair!=null||t.Guardian!=null||t.Sword?.Alive==true||t.Shield?.Alive==true)names.Add("Orders");
            names.Add("Inspect");
            for(int i=0;i<names.Count;i++)
            {
                string key=names[i];
                bool basic=i==0,selected=t.IsW?watchSkill is not ("Hook" or "Block"):tactic!=Basic;
                string caption=basic&&selected?"Cancel":i==1&&selected?(tactic==S.Chains?"Chains":t.Label(tactic))+" · "+t.Cost(tactic):key=="Skills"?"Specials":key;
                if(basic&&!selected&&!t.Defense&&occupation==HeroOccupation.Psalmist)caption="Resonance";
                if(t.IsW&&i==1)caption=watchSkill is "Hook" or "Block"?"Watchman":WatchAssets.Name(watchSkill);
                if(t.IsW&&basic)caption=t.Defense?"Block":"Hook Strike";
                var btn=DockCommand(control,caption,i,names.Count,()=>{if(basic){if(t.IsW)watchSkill=t.Defense?"Block":"Hook";ChooseSkill(Basic);}else if(key=="Inspect")InspectFocus();else ToggleList(key);},basic?!selected:i==1&&selected,key,occupation);
                btn.name=key;
                categories[key]=btn;
            }
            for(int i=0;i<4;i++)
            {
                int v=i+1;
                var tier=QuestionTier(v);
                string label=TierNames[i];
                if(t.IsW)label+="\n"+WatchAssets.Forecast(watchSkill,(int)tier+1,t);else if(!t.Defense)label+="\n"+t.Forecast(tactic,(int)tier+1);
                else if(tactic==S.Light&&!t.Siege)label+=$"\nAbsorb {t.FaithShieldPool((int)tier+1)}";
                var btn=DockTier(control,label,i,()=>AskTactics(v));
                bool locked=t.Book?.IsPickpocket==true&&t.Book.LocksTier(tier,QuestionDifficulty.VeryHard);
                locked|=t.Book?.IsAngelTrial==true&&tier!=QuestionDifficulty.VeryHard;
                if(locked)btn.GetComponentInChildren<TMP_Text>().text=label+"\nLocked";
                btn.interactable=(!t.IsW||t.Menu().Any(m=>m.id==watchSkill&&m.legal))&&!locked&&(tactic!=S.Chains||t.ChainReason()==null)&&!t.Locked(tactic)&&(tactic!=S.Drive||v>=3)&&t.Faith>=t.Cost(tactic)&&HasTacticalQuestion(tier);
            }
        }
        private bool HasTacticalQuestion(QuestionDifficulty tier)
        {
            if (ConstructOutcomePicker) return true;
            if (!constructFighting || ConstructUsesCampaignCombat) return CombatCountAt(tier) > 0;
            return tacticalDeck == null || tacticalDeck.CountAt(tier) > 0;
        }
        private QuestionDifficulty QuestionTier(int v)=>(QuestionDifficulty)Math.Max(0,v-1-(tactic==S.Survey||tactics.Survey?1:0));
    }
}
