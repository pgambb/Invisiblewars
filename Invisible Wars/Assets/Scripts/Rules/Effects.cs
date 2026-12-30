// Only compiled into the offline study. A single Resolve still owns every answer.
using System;
using System.Linq;
namespace InvisibleWars {
public sealed partial class TriviaBattle {
internal sealed partial class Tactical {
    internal enum Act { Hook, Stand, Call, Warning, Live, Valor, Burden, Ball, Unshake, Wall, Hurl, Pillars, Spirit, Block, Dodge, Shout }
    internal class Counts {
        public int win,limit,q,rounds,firstDown,hp,faith,wear,harm,clean,def,goodDef,direct,peak,
            startF,spend,earn,defF,bless,extra,drain,refund,links,fromDef,fromCarry,fromCall,fromWind,lost,peakLinks,endLinks,
            readyU,usedU,successU,savedU,returnU,standHits,standDamage,interrupt,stuns,wards,
            wind,off,canSpirit,hasFive,hasFaith,spiritRound,spiritTurns,fullSpirit,altar,wallSaved,
            warningSaved,carrySaved,passiveSaved,stackPhase,emptyPhase,liveDmg,firstPillarClear,pillarHit,pillarKills,
            immediateWind,afterHP,afterF,afterC,probe,probeRound,probeHP,legalCall,legalValor,legalBall,legalPillar,legalHurl,six,casts,redirect;
        public int affordable,firstAffordable,firstReserve,missing,hasChoice,noHP,blocked,contacts,preventable,eligibleDamage,
            twoReady,oneReady,unspent,lockedReturn,reactivated,cyclesAtLimit,bank,lossHP,shadowHits,heartTurns;
        public int starts,fees,frozen,cancel,rest,best,ready,filled,heal,wasted,releaseQ,events,prevented,standForce,unshakeForce,
            fullHit,fullChain,overflow,upgrade,fiveAwards,sixAwards,probeHeart,probeForce;
        public int actual,erased,eligibleNeg,fromNeg,charged,discharged,releases,faded,unused,chainSkips,chainCasts,capF,atCap;
        public int Shout,frightened,shoutSaved,braceSaved;
        public int Hook,Stand,Call,Warning,Live,Valor,Burden,Ball,Unshake,Wall,Hurl,Pillars,Spirit,Block,Dodge;
    }
    internal Counts m=new();
    sealed class Model {
        internal int shoutReady;
        internal Unit[] shaken=Array.Empty<Unit>();
        internal int links,gains,lastRound,live,warning,carry,wall,wallHP,pool,passive,shield,cd,spirit,spiritDef,returned;
        internal bool spentWind,used,intercept;
        internal Act act;
        internal Random roll;
        internal string mode;
    }
    Model w;
    internal void Init(string mode,int seed){w=new Model{mode=mode,roll=new Random(seed+54000)};}
    bool SpiritOn=>w.spirit>0;
    int altarBefore;
    int Cap=>Level>=12?6:5;
    void Gain(int n,ref int source){
        if(w.act==Act.Unshake)return;
        int d=Math.Min(n,Math.Min(Cap-w.links,2-w.gains));
        w.links+=d;w.gains+=d;m.links+=d;source+=d;
        m.peakLinks=Math.Max(m.peakLinks,w.links);
        if(w.gains>2||d<0)throw new Exception("link cap");
    }
    // HP in tenths, rounded up without floating point boundary errors.
    internal static int PullBase(int hp,int max){
        if(hp<=0||max<=0)return 0;
        int bracket=(int)((10L*hp+max-1)/max);
        return Math.Min(100,115-10*bracket);
    }
    internal int PullBank=>reserved==0?stored/100:0;
    internal int PullBoost=>Math.Min(20,5*PullBank);
    internal int PullChance(Unit target){
        if(target==null||!target.Alive||target.Max<=0)return 0;
        if(Level>=14&&4L*target.HP<=target.Max)return 100;
        return Math.Min(100,PullBase(target.HP,target.Max)+PullBoost+(Level>=14?10:0));
    }
    internal int CallForecast(Unit x,int tier,int upgrade=0){
        int strike=Strike(tier,Skill.Attack);
        if(x==null||strike<Math.Max(1,x.Guard-(Level>=14?1:0))||x.Evade&&strike<2*x.Guard)return 0;
        int attack=CallPower(x,tier,strike,upgrade+(Book?.stoneReady==true?2:0));
        return attack<=0?0:Net(x,attack+PullBank);
    }
    int CallPower(Unit x,int tier,int strike,int upgrade){
        return Math.Max(0,(tier+1+upgrade)*(strike>=2*x.Guard?2:1)-x.Soak);
    }
    internal bool CanEarnFromCall=>reserved==0;
    bool pullFailed,callConnected;
    int Price(Act a){
        int cost=a switch{
            Act.Stand=>2,Act.Shout or Act.Call or Act.Warning=>3,Act.Live=>4,
            Act.Valor=>5,Act.Wall or Act.Hurl or Act.Ball=>6,Act.Pillars=>7,Act.Spirit=>12,_=>0};
        if(a==Act.Shout&&w.mode is ("Voice" or "VoicePlus"))cost=2;
        if(SpiritOn&&a is (Act.Call or Act.Valor or Act.Ball or Act.Wall or Act.Hurl or Act.Pillars))
            cost=Math.Max(1,cost-2);
        return cost;
    }
    bool Can(Act a){
        int unlock=a switch {Act.Call=>2,Act.Shout or Act.Warning=>3,Act.Live=>4,Act.Valor=>5,Act.Burden=>99,Act.Ball=>7,
            Act.Unshake=>8,Act.Wall or Act.Hurl=>9,Act.Pillars=>10,Act.Spirit=>15,_=>1};
        if(Level<unlock||Faith<Price(a)||Price(a)>0&&Book?.IsFaithAbilityLocked(a.ToString())==true)return false;
        return a switch{
            Act.Spirit=>!w.used&&w.links>=(w.mode=="FourLinks"?4:5),
            Act.Shout=>Round>=w.shoutReady,Act.Unshake=>w.links>=5,Act.Pillars=>Round>=w.cd,
            Act.Wall=>w.wall==0,Act.Ball=>Living.Any(x=>!x.InPit),
            _=>true};
    }
    internal Unit[] ChainTargetsFor(bool ball)=>ball
        ?Targets(Aim.All,Focus).OrderByDescending(x=>x==Focus).ToArray()
        :Targets(Aim.Selected,Focus,Second).ToArray();
    Unit[] LabTargets()=>w.act switch{
        Act.Pillars=>Targets(Aim.All,Focus).Take(4).ToArray(),
        Act.Ball=>ChainTargetsFor(true),Act.Hurl=>Targets(Aim.Adjacent,Focus).Take(2).ToArray(),
        Act.Valor=>ChainTargetsFor(false),_=>new[]{Focus}};
    bool Basic=>w.act is Act.Hook or Act.Live or Act.Spirit;
    internal static int BallBaseDamage(int tier)=>tier+1;
    internal static int BallBaseStun(int tier)=>10+5*tier;
    int ChainGuard(Unit x)=>Math.Max(1,x.Guard-((w.act==Act.Call&&Level>=14||w.act==Act.Ball&&w.links>=3)?1:0));

    int LabDamage(Unit x,int v,int strike,int weapon){
        if(Basic){
            if(SpiritOn)strike=Math.Max(strike,x.Guard);
            int n=WeaponHit(x,Skill.Attack,v,strike,weapon,0,false);
            if(n>0&&SpiritOn)n+=3;
            if(n>0&&w.links==6)n+=2;
            return n;
        }
        bool main=x==Focus;
        int printed=w.act switch{
            Act.Call=>v+1,Act.Valor=>Second==null?6:main?5:3,
            Act.Ball=>BallBaseDamage(v),Act.Hurl=>main?5:3,Act.Pillars=>main?v+1:v==1?1:v==4?3:2,_=>throw new Exception()};
        if(strike<ChainGuard(x))return 0;
        if(w.act==Act.Pillars&&!main&&w.mode is ("Lighter" or "Test"))printed=Math.Max(1,printed-1);
        int upgrade=main?weapon-BaseDamage:0;
        bool crit=strike>=2*x.Guard;
        if(w.act==Act.Call)return CallPower(x,v,strike,upgrade);
        int raw=(printed+upgrade)*(crit?2:1);
        if(w.mode=="Narrow"&&w.act==Act.Pillars)raw=main?raw:Math.Max(1,v-1)+(crit?1:0);
        if(w.mode=="Soft"&&w.act==Act.Pillars&&crit)raw=printed+upgrade+1;
        if(w.act is (Act.Pillars or Act.Hurl)&&x.WardTier>0&&(!x.Evade||crit)){
            x.WardTier=x.WardRounds=0;m.wards++;
        }
        return Math.Max(0,raw-x.Soak);
    }
    static bool CanStunFromChain(Unit x)=>x.Alive&&x.Stun==0&&!x.StunPose&&!x.NeedsCleanse&&!x.Chained;
    static readonly int[] StunBases={60,40,20,5};
    int ChainStunPower(Unit x,int tier,bool pillars)=>StunBases[x.Data.Rank]/(pillars?2:1)+(tier-3)*5+2*(Level-x.Level);
    internal int ValorChance(Unit x,int tier){
        if(!CanStunFromChain(x))return 0;
        int p=ChainStunPower(x,tier,false);
        if(SpiritOn&&x.Data.Rank==0)p=Math.Max(25,p);
        return p<=0?0:Math.Clamp(p-x.Card.ResistanceTo("Stun"),0,95);
    }
    internal int BallStunChance(Unit x,int tier){
        if(!CanStunFromChain(x))return 0;
        int power=Math.Min(BallBaseStun(tier),StunBases[x.Data.Rank])+2*(Level-x.Level);
        if(SpiritOn&&x.Data.Rank==0)power=Math.Max(25,power);
        return Math.Clamp(power-x.Card.ResistanceTo("Stun"),0,95);
    }
    void LabLanded(Unit x,int v){
        if(Basic&&w.links==6){w.links--;m.six++;}
        if(w.act==Act.Call){
            callConnected=true;
            if(CanEarnFromCall&&x.Alive)stored=Math.Min(ForceCap,stored+100);
            if(!x.Alive&&Level>=14&&Hero.Curse==0&&Faith<MaxFaith){Faith++;Recovered++;m.refund++;}
            if(x.Alive&&x.Data.Rank<3&&(x.Prepared||x.Pending&&x.Plan==Move.Prepare)){
                Cancel(x);x.Wait=2;m.interrupt++;Gain(1,ref m.fromCall);
            }
        }
        if(!CanStunFromChain(x))return;
        bool ball=w.act==Act.Ball;
        int p=w.act is Act.Valor or Act.Pillars?ChainStunPower(x,v,w.act==Act.Pillars):0;
        if(SpiritOn&&x.Data.Rank==0)p=Math.Max(25,p);
        int chance=ball?BallStunChance(x,v):Math.Clamp(p-x.Card.ResistanceTo("Stun"),0,95);
        bool stunned=(ball?chance:p)>0&&w.roll.Next(100)<chance;
        if(stunned){
            if(x.Pending)Cancel(x);else x.Stun=1;
            x.StunPose=true;m.stuns++;
        }
        if(chainShot!=null&&(ball||stunned)){
            chainShot.contacts[^1].stunned=stunned;
            chainShot.contacts[^1].stunResisted=ball&&!stunned;
        }
    }
    void LabOffense(int v,bool ok){
        if(w.act==Act.Pillars)w.cd=Round+3;
        if(w.act==Act.Spirit){w.used=true;w.links-=w.mode=="FourLinks"?4:5;w.spirit=w.spiritDef=3;m.spiritRound=Round;}
        if(ok){
            switch(w.act){
                case Act.Warning:w.warning=3;break;

                case Act.Wall:w.wall=3;w.wallHP=w.mode=="SmallWall"?5:10;break;
                case Act.Live:w.live=3;break;
            }
            if(w.act is Act.Warning or Act.Wall){
                int gain=Book?.JosephWard==true?0:Math.Min(MaxFaith-Faith,Math.Max(0,v-1-(Hero.Curse>0?1:0)));
                Faith+=gain;Recovered+=gain;
            }else{
                int count=Living.Count();
                Offense(Skill.Attack,v,true);
                if(w.act==Act.Pillars){
                    m.pillarHit++;m.pillarKills+=count-Living.Count();
                    if(m.off==1&&!Living.Any())m.firstPillarClear++;
                }
            }
            if(w.live>0){
                var target=Living.FirstOrDefault(x=>x!=Focus&&!x.InPit)??Living.FirstOrDefault(x=>!x.InPit);
                if(target!=null){
                    var cover=target.ProtectedBy;
                    int previous=cover?.HP??0;
                    int damage=Hit(Hero,target,1,"Live");
                    m.liveDmg+=damage;
                    if(chainShot!=null)chainShot.liveRecipient=damage>0?target:cover!=null&&cover.HP<previous?cover:null;
                }
            }
        }
        if(SpiritOn){m.spiritTurns++;if(--w.spirit==0)m.fullSpirit++;}
    }
    static int SpendPool(ref int pool,int n,ref int saved){
        int d=Math.Min(pool,n);pool-=d;saved+=d;return n-d;
    }
    int Barriers(int n,bool hero,bool physical=true){
        if(w.wall>0)n=SpendPool(ref w.wallHP,n,ref m.wallSaved);
        int beforeWarning=n;
        n=SpendPool(ref w.pool,n,ref m.warningSaved);
        if(hero)warningHeroImpact+=beforeWarning-n;
        else warningAltarImpact+=beforeWarning-n;
        if(!hero)return n;
        if(physical&&w.spiritDef>0){
            int before=n;n=(7*n+5)/10;m.carrySaved+=before-n;
        }
        return SpendPool(ref w.passive,n,ref m.passiveSaved);
    }
    void EndPhase(bool asked,bool ok,bool def,bool first,bool eligible,int beforeHP){
        if(def){
            if(Siege)m.harm+=Math.Max(0,beforeHP-Hero.HP);
            FinishDefense(asked,ok);
            if(asked&&eligible&&ok&&Hero.Alive&&w.live>0&&Faith<MaxFaith){
                m.extra++;Faith++;Recovered++;
            }
            if(w.warning>0)w.warning--;
            if(w.wall>0&&(--w.wall==0||w.wallHP==0))w.wall=0;
            CountStack();
            if(w.spiritDef>0)w.spiritDef--;
        }
        if(asked&&!ok&&w.live>0)w.live--;
        if(!first&&w.live>0)w.live--;
        if(Siege){Book.Faith=Faith;Book.WarriorHealth=Hero.HP;}
        if(w.links<0||w.links>Cap||m.wind>1||m.Spirit>1||m.returnU>m.savedU||m.savedU>8*m.successU||m.standHits>m.Stand)throw new Exception("resource invariant");
        m.endLinks=w.links;
    }
}
}
}
