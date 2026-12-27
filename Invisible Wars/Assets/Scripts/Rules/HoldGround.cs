using System;
using System.Linq;
namespace InvisibleWars {
public sealed partial class TriviaBattle {
 internal sealed partial class Tactical {
  // Hold is an offensive turn without an answer. Never dispatch a synthetic hit, miss or free defense.
  internal bool heldLast,pausedGains,physicalLanded;
  internal bool trialOriginal;
  internal int endConviction;
  internal int Deposits=>depositsSinceHit;
  internal bool DefensiveIncome=>!IsW||!pausedGains;
  // The first Hold can resume ordinary defensive income. Additional Holds
  // can only fill the offensive chain, until a player attack lands.
  internal bool chainOnly;
  internal string HoldReason =>
   !IsW||Finished||Defense||!NeedQuestion||Book?.IsAngelTrial==true?"Unavailable this phase":
   stored>=ForceCap?"Burden full. Land a physical attack to spend it.":
   heldLast&&pausedGains?"Land a physical hit to resume charging.":
   heldLast&&reserved!=0?"Second Wind has frozen Burden. Release or cancel it to keep charging.":null;
  internal bool CanHold=>HoldReason==null;
  Shot GiveUpAttack(){
   if(!CanHold)throw new InvalidOperationException("No attack to surrender");
   var result=new Shot{id="Hold",watch=IsW,def=false,asked=false,round=Round,level=Level,
     links=Conviction,bank=Bank,after=Bank,q=Questions,index=-1,hp=Foes.Select(x=>x.HP).ToArray(),
     hits=Array.Empty<PunchHit>(),note="Attack surrendered. No question or instant reward."};
   bool opening=First;
   chainOnly=heldLast;heldLast=true;pausedGains=false;
   if(IsW&&w.lastRound!=Round){w.gains=0;w.lastRound=Round;}
   Events.Clear();contacts.Clear();punchHits.Clear();Rolls.Clear();Waves.Clear();
   offensiveSerial++;
   NeedQuestion=false;
   foreach(var x in Foes){x.before=x.HP;x.ProtectedBy=null;}
   // The enemy can finish gathering if no attack contests it. No answer is recorded.
   foreach(var x in Living.Where(x=>!x.InPit&&!x.Chained&&x.Plan==Move.Gather)){
    int gain=Math.Min(World,Math.Min(x.Cap-x.Fear,4));
    World-=gain;x.Fear+=gain;x.Wait=2;
   }
   if(SpiritOn){m.spiritTurns++;if(--w.spirit==0)m.fullSpirit++;}
   if(!opening&&w.live>0)w.live--;
   CompleteTauntTurn();ArmorPhase(false,false,!opening);
   if(Siege)CompleteSiegeOffense();
   CheckCaptors();CompleteEncounter();Report=result.note;
   endConviction=Conviction;
   if(!Finished){Next();Pick();}
   return result;
  }
 }
}

}
