using System;
using System.Collections.Generic;
using System.Linq;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        // Delivery type (projectile, melee, area) still determines the hero's legal reactions.
        internal static bool SweepsParty(FearSpecial move)=>move is
            FearSpecial.RainingArrows or FearSpecial.HailOfStones or FearSpecial.FallingDebris or
            FearSpecial.LightningStorm or FearSpecial.LightningStormII or FearSpecial.StormField or
            FearSpecial.FrostGale or FearSpecial.WaterWave or FearSpecial.CinderWave;

        internal sealed class FearWave
        {
            internal readonly FearSpecial Move;
            internal readonly List<SaveRoll> Saves=new();
            internal bool Shared;
            internal sealed class SaveRoll
            {
                internal Tactical.Unit Ally;
                internal string Name;
                internal int Face,Bonus,Target,Lost,HP;
                internal bool Stunned;
                internal string Result=>Lost==0?"Blocked":"−"+Lost+" HP"+(Stunned?" · Stunned":"");
            }
            internal FearWave(FearSpecial move){Move=move;}
            internal string Summary=>string.Join(" · ",Saves.Select(s=>s.Name+" "+s.Result));
            internal void Defend(Tactical.Unit unit,EliorState guardian,int strike,int damage,int tier,bool correct,
                int face,bool shield,int armor,int ward)
            {
                int bonus=correct?tier-1:0;
                var roll=new SaveRoll{Ally=unit,Name=guardian!=null?"Elior":Shared&&shield?"Daniel + Shamar":unit.Name,
                    Face=face,Bonus=bonus,Target=strike};
                // Even a missed answer leaves the unmodified defense die in play.
                int loss=DefenseLoss(strike,damage,face+bonus,true,false,0);
                loss=Math.Max(0,loss-ward);
                if(guardian!=null){
                    roll.Lost=guardian.Hurt(loss);roll.HP=guardian.HP;
                }else{
                    roll.Lost=Math.Min(unit.HP,Math.Max(0,loss-armor));
                    unit.HP-=roll.Lost;roll.HP=unit.HP;
                }
                bool shock=Move is FearSpecial.LightningStorm or FearSpecial.LightningStormII or FearSpecial.StormField;
                bool concussion=Move is FearSpecial.FallingDebris or FearSpecial.HailOfStones;
                if(roll.HP>0&&roll.Lost>0&&((shock&&face<=2)||(concussion&&face==1))){
                    roll.Stunned=true;
                    if(guardian!=null)guardian.Stunned=true;
                    else unit.Stun=1;
                }
                Saves.Add(roll);
            }
        }

        internal FearWave ChapterWave;
        void ChapterArea(int tier,bool correct){
            if(!SweepsParty(TableMove)||IncomingWeapon<=0)return;
            if(EscortFight!=null)ChapterWave=EscortFight.ResolveWave(EscortFight.Focus,TableMove,tier,correct,CounterCommitted);
            else if(Elior?.Active==true){
                ChapterWave=new FearWave(TableMove);
                ChapterWave.Defend(null,Elior,EnemyStrike,IncomingWeapon,tier,correct,RollDie(4),false,0,Elior.Shelter?2:0);
            }
        }
        internal sealed partial class Tactical
        {
            internal readonly Dictionary<Unit,FearWave> Waves=new();
            internal FearWave ResolveWave(Unit attacker,FearSpecial move,int tier,bool correct,bool counter=false){
                var wave=new FearWave(move);
                if(Pair!=null){
                    if(!counter&&Shield.Alive&&Shield.Stun==0&&!LostCover&&Protect==Hero.Id&&budget>0&&
                        escortRandom.Next(100)<CoverChance(attacker,line)){
                        wave.Shared=true;budget--;spentBash=true;Pair.Intercepts++;
                    }
                    foreach(var ally in new[]{Shield,Sword}){
                        if(!ally.Alive)continue;
                        wave.Defend(ally,null,attacker.Strike,attacker.Damage,tier,correct,escortRandom.Next(1,5),
                            ally==Shield,(ally==Shield?1:0)+(Level>=10?1:0),bulwark?2:0);
                    }
                }else if(Guardian?.Active==true){
                    wave.Defend(Companion,Guardian,attacker.Strike,attacker.Damage,tier,correct,escortRandom.Next(1,5),
                        false,0,Guardian.Shelter?2:0);
                    SyncGuardian();
                }
                return wave;
            }
            internal void CompleteAllyAction(){
                if(Pair==null)return;
                foreach(var a in new[]{Sword,Shield})if(a.Stun>0){
                    a.Stun=0;a.StunPose=true;Log(a,a,"Stunned · action lost",Cue.Skip);
                }
            }
        }
    }
}
