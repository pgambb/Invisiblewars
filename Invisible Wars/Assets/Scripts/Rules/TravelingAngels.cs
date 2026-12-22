using System;
using System.Linq;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal sealed partial class Tactical
        {
            // A Construct run owns its pair. Do not put test state on campaign saves.
            internal sealed class Escort
            {
                internal readonly Unit Sword=Actor(1,"Azriel",9,1),Shield=Actor(2,"Shamar",12,1);
                internal const int HeroFocusPercent=85;
                internal int Falls,Returns,Intercepts,Blocks,Strikes,Orders;
                internal Escort(){Sword.Cap=Sword.Fear=5;Shield.Cap=Shield.Fear=4;}
                internal void Promote(int level)
                {
                    foreach(var a in new[]{Shield,Sword}){
                        int max=(a==Shield?12:9)+(level-1)*(a==Shield?2:1);
                        int cap=(a==Shield?4:5)+(level-1)/3;
                        a.HP=Math.Clamp(a.HP+(a.Ghost||a.HP<=0?0:max-a.Max),0,max);
                        a.Fear=Math.Clamp(a.Fear+(a.Ghost?0:cap-a.Cap),0,cap);
                        a.Level=level;a.Max=max;a.Cap=cap;
                    }
                }
                internal void Restore(Unit a,int hp,int faith)
                {
                    a.HP=Math.Min(a.Max,a.HP+hp);a.Fear=Math.Min(a.Cap,a.Fear+faith);
                    if(a.Ghost&&a.HP==a.Max){a.Ghost=false;Returns++;}
                }
                internal void Travel(){Restore(Sword,4,0);Restore(Shield,4,0);}
            }
            readonly Random escortRandom;
            internal Escort Pair;
            internal enum Command { None, Press, Disrupt, Judgment, Line, Bulwark }
            internal static int OrderCost(Command c)=>c switch{
                Command.Press or Command.Line=>2,Command.Disrupt=>3,Command.Bulwark=>4,Command.Judgment=>5,_=>0};
            internal Command Blade,Watch;
            bool spentBash;
            internal bool BulwarkSpent;
            internal bool HasOrder(Command c)=>c switch{
                Command.Line=>Known(AdvancedSkill.HoldTheLine),
                Command.Press=>Known(AdvancedSkill.PressTheAttack),
                Command.Disrupt=>Level>=4,
                Command.Bulwark or Command.Judgment=>Level>=5,
                _=>false};
            internal int CoverChance(Unit enemy,bool boosted)
            {
                int penalty=enemy.Data.Job switch{
                    Role.Archer or Role.Skirmisher=>4,
                    Role.Brute or Role.Commander=>6,
                    Role.Invoker or Role.Corruptor=>8,
                    _=>2};
                int chance=27+3*(Level-1)-2*(enemy.Level-1)-penalty-2*enemy.Data.Rank;
                return Math.Clamp(chance+(boosted?15:0),5,80);
            }
            internal bool Order(Command c)
            {
                bool blade=c is Command.Press or Command.Disrupt or Command.Judgment;
                var a=blade?Sword:Shield;
                bool boost=c==Command.Line;
                if(Pair==null||Finished||!HasOrder(c)||!a.Alive||a.Stun>0||(boost?Faith:a.Fear)<OrderCost(c)||
                    (boost&&(Protect==Shield.Id||!Defense||!Pending.Any(x=>x.Direct&&x.Target.Id==Protect)))||
                    (c==Command.Bulwark&&BulwarkSpent)||
                    (blade?Blade!=Command.None||Hold:Watch!=Command.None||LostCover))return false;
                if(boost)Pay(OrderCost(c));
                if(blade)Blade=c;else Watch=c;
                return true;
            }
            internal bool Ghost(Unit a)=>Pair!=null&&a.Ghost&&!Servants;
            void RecoverPair(bool correct,int tier)
            {
                if(Pair==null)return;
                Pair.Promote(Level);
                foreach(var a in new[]{Sword,Shield}){
                    if(a.HP<=0&&!a.Ghost){
                        a.Ghost=true;a.Fear=a.Stun=0;Pair.Falls++;
                        if(a==Sword){Blade=Command.None;Hold=false;Pin=null;}
                        else{Watch=Command.None;spentBash=false;}
                        continue;
                    }
                    if(Servants||!NeedQuestion||!correct)continue;
                    int percent=a.Ghost?tier*5:0;
                    Pair.Restore(a,a.Ghost?Math.Max(1,(a.Max*percent+50)/100):0,tier==4?2:tier==1?0:1);
                }
            }
            void WalkWith(Escort pair)
            {
                if(!Boxer||pair==null)return;
                Pair=pair;pair.Promote(Level);
                Sword=pair.Sword;Shield=pair.Shield;
                foreach(var a in new[]{Shield,Sword}){
                    a.Curse=a.Buff=a.Stun=0;a.Done=false;
                    a.Bonus=a==Shield?2:0;a.Guard=1+a.Bonus;
                    Friends.Add(a);
                }
            }
            void CompanionsAttack(int tier,bool correct)
            {
                if(!correct||!Living.Any()){spentBash=false;return;}
                Unit Target()=>OffensiveTarget(Focus);
                if(Shield.Alive&&Shield.Stun==0&&!spentBash){
                    Independent(Shield,Target(),tier,AllyPower(Level)-1,0,"Shield Bash");
                    Pair.Blocks++;
                }
                spentBash=false;
                if(!Sword.Alive||Sword.Stun>0||Hold||!Living.Any())return;
                var to=OffensiveTarget(Pin?.Alive==true?Pin:Target());
                var order=Blade;Blade=Command.None;
                Sword.Fear-=OrderCost(order);
                if(order!=Command.None)Pair.Orders++;
                string label=order switch{Command.Press=>"Press the Attack",Command.Disrupt=>"Disrupting Strike",
                    Command.Judgment=>"Heavenly Judgment",_=>"Sword Strike"};
                int before=to.HP;
                Independent(Sword,to,tier,AllyPower(Level),order==Command.Press?1:order==Command.Judgment?3:0,label,order);
                if(order==Command.Disrupt&&to.HP<before)to.Fear=Math.Max(0,to.Fear-2);
                Pair.Strikes++;
            }
            bool EscortDefense(Unit x,Unit intended,int tier,bool correct,bool melee,bool counter)
            {
                if(Pair==null)return false;
                bool catchHit=Shield.Alive&&Shield.Stun==0&&!LostCover&&!counter&&intended!=Shield&&intended.Id==Protect&&budget>0&&
                    escortRandom.Next(100)<CoverChance(x,line);
                var a=catchHit?Shield:intended;
                if(a==Hero)return false;
                if(catchHit){
                    budget--;spentBash=true;Pair.Intercepts++;
                    x.Card.EnemyStrike=x.Strike+(melee?Pressure(Shield):0);
                }
                bool heavy=a==Shield;
                int loss=x.Card.IncomingAttackKind==TableAttackKind.Projectile&&correct
                    ?RangedLoss(HeroOccupation.BibleScholar,x.Strike,x.Damage,tier,heavy)
                    :DefenseLoss(x.Card.EnemyStrike,x.Damage,tier+(heavy?2:0),correct,false,0);
                if(!heavy&&correct)loss=Math.Max(loss,x.Damage-1);
                if(melee&&loss>0)Contact(x,a);
                loss=Math.Max(0,loss-(heavy?1:0)-(Level>=10?1:0)-(bulwark?2:0));
                Hit(x,a,loss,catchHit?"Watchful Guard":heavy?"Shield Block":"Sword Guard",false,heavy?Cue.Shield:Cue.Block);
                if(!correct&&x.Card.EscortFight!=this)x.Fear=Math.Min(x.Cap,x.Fear+1);
                return true;
            }
            bool line,bulwark;
            void GuardVolley()
            {
                line=bulwark=false;
                if(Pair==null||!Shield.Alive||Shield.Stun>0||LostCover||!Pending.Any(x=>x.Direct))return;
                budget=1;
                if(Watch==Command.None)return;
                if(Watch==Command.Bulwark){Shield.Fear-=OrderCost(Watch);BulwarkSpent=true;}
                Pair.Orders++;
                line=Watch==Command.Line;bulwark=Watch==Command.Bulwark;
                Watch=Command.None;
            }
        }
    }
}
