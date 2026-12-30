using System;
using System.Linq;
using System.Collections.Generic;
namespace InvisibleWars {
public sealed partial class TriviaBattle {
 internal sealed partial class Tactical {
  internal sealed record PunchHit(Unit source,int raw,int stop,int residual,TableAttackKind kind){
   internal int loss,counter,warning;
   internal bool warningCheck;
   internal string result=>stop==0?"Hit":stop>=raw?"Full":"Partial";
  }
  internal readonly List<PunchHit> punchHits=new();
  internal int Bank=>stored;
  internal int VisualBurden=>reserved>0?-1:stored;
  internal int VisualBurdenCapacity=>100*(3+(Level-1)/4);
  internal int Conviction=>w?.links??0;
  internal bool IsW=>w!=null;
  internal bool WarningActive=>WarningOn;
  internal int WarningPhases=>w?.warning??0;
  int warningHeroImpact, warningAltarImpact;
  internal string ReserveStatus=>reserved>0?$"Wind {heart/100f:0.#} / {HeartCap/100}   •   Deposits {depositsSinceHit}/2":m.wind>0?"Wind used":"";
  internal string Specialty=>IsW?ReserveStatus:performance!=null?$"Crescendo   {Notes}/5":Guardian!=null?$"Elior   {Guardian.Faith}/{Guardian.Cap} Faith":Pair!=null?$"Azriel   {Pair.Sword.Fear}     Shamar   {Pair.Shield.Fear}":$"World Fear   {World}";
  internal void Pick(int i=-1){
   if(Finished)return;
   var target=i>=0&&i<Foes.Count&&Foes[i].Alive&&!Foes[i].InPit?Foes[i]:null;
   if(target==null&&Defense)target=Pending.FirstOrDefault(x=>x.Direct&&x.Target==Hero);
   target??=Living.FirstOrDefault(x=>!x.InPit)??Focus;
   Focus=Defense?target:OffensiveTarget(target)??target;
   if(!Defense)EnforceTaunt();
   Second=Living.FirstOrDefault(x=>x!=Focus&&!x.InPit);
   if(Siege)Book.Target=Foes.IndexOf(Focus);
  }
  internal record Choice(string id,string title,int price=0,bool legal=true,bool free=false);
  internal int GateHP=>w?.wall>0?w.wallHP:0;
  internal bool Divine=>w?.spiritDef>0||w?.spirit>0;
  internal string Buffs=>!IsW?"":string.Join("  ",new[]{WarningOn?"Warning · "+w.warning+(w.warning==1?" phase":" phases"):"",w.live>0?"Live "+w.live:"",GateHP>0?$"Gate {GateHP} HP/{w.wall}":"",Divine?$"Spirit {w.spirit}/{w.spiritDef}":"",w.cd>Round?"Pillars R"+w.cd:""}.Where(x=>x!=""));
  internal void CyclePair(){var list=Living.Where(u=>u!=Focus&&!u.InPit).ToList();if(list.Count>0)Second=list[(list.IndexOf(Second)+1)%list.Count];}
  Choice MoveChoice(Act a,string name)=>new Choice(a.ToString(),name,Price(a),Can(a));
  internal IEnumerable<Choice> Menu(){
   if(Finished)yield break;
   if(!NeedQuestion){yield return new("Next","Continue");yield break;}
   if(!IsW){
    foreach(var s in Options())yield return new(s.ToString(),Label(s),Cost(s),Cost(s)<=Faith&&!Locked(s));
    yield break;
   }
   if(Defense){
    yield return new("Block","Block");
    if(Options().Contains(Skill.Dodge))yield return new("Dodge","Dodge",0,!Locked(Skill.Dodge));
    if(!Siege)yield return new("Stand",Level>=6?"Greater Stand Firm":"Stand Firm",2,Can(Act.Stand)&&Focus.Pending&&Focus.Direct&&Focus.Target==Hero);
    if(Level>=8&&!Siege)yield return new("Unshake","Unshakeable  5C",0,Can(Act.Unshake)&&Pending.Any(x=>x.Direct&&x.Target==Hero));
   }else{
    yield return new("Hook","Hook Strike");
    if(Level>=2)yield return new("Call",Level>=14?"Greater Altar Call":"Altar Call",Price(Act.Call),Can(Act.Call));
    yield return new("Hold","Hold Ground",0,CanHold);
    if(Level>=13&&m.wind==0){
     if(reserved==0)yield return new("Reserve","Reserve Wind",6,Faith>=6&&Book?.IsFaithAbilityLocked("Second Wind")!=true&&Book?.IsAngelTrial!=true,true);
     else {
      yield return new("Release","Heal "+Math.Min(heart/100,Hero.Max-Hero.HP)+" HP",0,heart>=300&&Hero.HP<Hero.Max,true);
      yield return new("Cancel","Cancel Wind",0,true,true);
     }
    }
    if(Level>=3)yield return MoveChoice(Act.Warning,"Watchman’s Warning");
    if(Level>=4)yield return MoveChoice(Act.Live,"Going Live");
    if(Level>=5)yield return MoveChoice(Act.Valor,"Mighty Man of Valor");
    if(Level>=7)yield return MoveChoice(Act.Ball,"Wrecking Ball");
    if(Level>=9){yield return MoveChoice(Act.Wall,"Gaza · Barricade");yield return MoveChoice(Act.Hurl,"Gaza · Hurl");}
    if(Level>=10)yield return MoveChoice(Act.Pillars,"Pillars");
    if(Level>=15)yield return MoveChoice(Act.Spirit,"Spirit  5C");
   }
  }
  // Presentation snapshots are populated only by the actual resolution, before
  // Going Live, a second strike or a new phase can change the same unit again.
  internal sealed class ChainContact {
   internal Unit target,cover;
   internal bool primary,stunned,stunResisted,guardLowered,guarded,evaded;
   internal int damage,remaining,covered,coverRemaining;
  }
  Shot chainShot;
  internal sealed class Shot {
   internal readonly List<ChainContact> contacts=new();
   internal Unit[] formation=Array.Empty<Unit>();
   internal bool warningCheck;
   internal Unit liveRecipient;
   internal int warningPhases;
   internal string id;internal bool def,ok,asked,watch,charged,landed,dead;
   internal int links,bank,after,level,spent,index,loss,damage,q,round,armor;internal int[] hp;
   internal PunchHit[] hits;
   internal string note;internal bool missedPull;
   internal int warningHero,warningAltar;
   internal bool warned;
  }
  internal Shot Play(string id,int tier,bool ok,bool protect=true,bool campaign=false){
   var choice=Menu().First(c=>c.id==id&&c.legal);
   if(id=="Hold")return GiveUpAttack();
   if(choice.free){
    if(id=="Reserve")ReserveWind();else CloseWind(id=="Release",id=="Cancel");
    if(Book!=null){Book.Faith=Faith;Book.WarriorHealth=Hero.HP;}
    return null;
   }
   bool def=Defense,asked=NeedQuestion,first=First,eligible=DefenseRewardEnabled;
   if(!asked){ok=true;tier=1;}
   var primary=Focus;
   int hp=Hero.HP,oldQ=Questions,wear=Armor.HP,prev=m.discharged;
   var shot=new Shot{id=id,watch=IsW,round=Round,level=Level,def=def,asked=asked,ok=ok,links=Conviction,bank=Bank,index=Foes.IndexOf(primary),hp=Foes.Select(x=>x.HP).ToArray()};
   punchHits.Clear();
   warningHeroImpact=warningAltarImpact=0;
   if(Siege){Book.Target=Foes.IndexOf(primary);if(def&&Book.CanRedirect)Book.SetProtection(protect);}
   Skill action=Skill.Block;
   if(IsW){
    if(w.lastRound!=Round){w.gains=0;w.lastRound=Round;}
    BeginLab();altarBefore=Siege?Board.AltarHp:0;
    w.act=asked?Enum.Parse<Act>(id):Act.Block;
    action=!def?Skill.Attack:w.act==Act.Dodge?Skill.Dodge:Skill.Block;
    if(asked){if(w.act==Act.Stand)m.Stand++;if(w.act==Act.Spirit)m.Spirit++;if(!def)m.off++;else m.def++;}
   }else if(asked)action=Enum.Parse<Skill>(id);
   if(asked&&!campaign)Initiative.RecordAnswer(ok,false,.5,1);
   if(IsW){
    if(asked)Pay(Price(w.act));
    if(def)PrepareDefense(ok);
    if(Siege)Book.Faith=Faith;
   }
   bool calling=IsW&&asked&&!def&&w.act==Act.Call;
   int committed=calling?PullBank*100:0;
   callConnected=false;
   pullFailed=calling&&ok&&w.roll.Next(100)>=PullChance(primary);
   shot.missedPull=pullFailed;
   physicalLanded=false;
   if(IsW && !def && ok && w.act is (Act.Ball or Act.Valor or Act.Warning))chainShot=shot;
   try {Resolve(action,tier,ok);}
   finally {chainShot=null;}
   shot.warningCheck=IsW&&def&&Siege&&asked&&ok&&WarningOn&&Questions>oldQ;
   // ApplyCharge already spent a landed cast. A failed cast spends its whole points
   // without crediting a physical hit or refreshing Hold Ground or Wind.
   if(calling&&!callConnected){
    stored-=committed;release=0;
    if(stored<0)throw new InvalidOperationException("Burden spent twice");
   }
   if(IsW)EndPhase(asked,ok,def,first,eligible,hp);
   if(!def){
    if(IsW&&asked){
     if(!ok&&w.act!=Act.Warning&&w.act!=Act.Wall)pausedGains=!trialOriginal;
     else if(physicalLanded){chainOnly=false;heldLast=false;pausedGains=false;}
    }
   }
   if(Questions-oldQ!=(asked?1:0))throw new Exception("Duplicate question");
   shot.hits=punchHits.ToArray();shot.spent=calling?committed/100:(m.discharged-prev)/100;
   shot.warningHero=warningHeroImpact;shot.warningAltar=warningAltarImpact;
   shot.warningPhases=w?.warning??0;shot.warned=WarningOn;shot.after=Bank;shot.q=Questions;shot.loss=hp-Hero.HP;shot.armor=wear-Armor.HP;
   shot.damage=shot.index<0?0:shot.hp[shot.index]-primary.HP;shot.landed=calling?callConnected:shot.damage>0;shot.dead=!primary.Alive;
   shot.charged=shot.landed&&Level>=14&&id=="Call"&&shot.spent==6;
   shot.note=string.Join("  ·  ",Events.Skip(Math.Max(0,Events.Count-2)).Select(e=>e.text));
   if(!Finished&&!campaign){Next();Pick();}
   endConviction=Conviction;
   if(Finished&&IsW){if(reserved>0)CloseWind(false);stored=0;w.links=0;}
   return shot;
  }
 }
}


}
