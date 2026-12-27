// Only compiled into the offline study. A single Resolve still owns every answer.
using System;
using System.Linq;
namespace InvisibleWars {
public sealed partial class TriviaBattle {
internal sealed partial class Tactical {
    internal enum Act { Hook, Stand, Call, Warning, Live, Valor, Carry, Ball, Unshake, Wall, Hurl, Pillars, Spirit, Block, Dodge, Shout }
    internal class Counts {
        public int win,limit,q,rounds,firstDown,hp,faith,wear,harm,clean,def,goodDef,direct,peak,
            startF,spend,earn,defF,bless,extra,drain,refund,links,fromDef,fromCarry,fromCall,fromWind,lost,peakLinks,endLinks,
            readyU,usedU,successU,savedU,returnU,standHits,standDamage,interrupt,stuns,wards,
            wind,off,canSpirit,hasFive,hasFaith,spiritRound,spiritTurns,fullSpirit,altar,wallSaved,
            warningSaved,carrySaved,passiveSaved,stackPhase,emptyPhase,liveDmg,firstPillarClear,pillarHit,pillarKills,
            immediateWind,afterHP,afterF,afterC,probe,probeRound,probeHP,legalCall,legalValor,legalBall,legalPillar,legalHurl,six,casts,redirect;
        public int Shout,frightened,shoutSaved,braceSaved;
        public int Hook,Stand,Call,Warning,Live,Valor,Carry,Ball,Unshake,Wall,Hurl,Pillars,Spirit,Block,Dodge;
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
    int Cap=>Level>=12?6:5;
    void Gain(int n,ref int source){
        if(w.act==Act.Unshake)return;
        int d=Math.Min(n,Math.Min(Cap-w.links,2-w.gains));
        w.links+=d;w.gains+=d;m.links+=d;source+=d;
        m.peakLinks=Math.Max(m.peakLinks,w.links);
        if(w.gains>2||d<0)throw new Exception("link cap");
    }
    int Price(Act a){
        int cost=a switch{
            Act.Stand=>2,Act.Shout or Act.Call or Act.Warning=>3,Act.Live or Act.Carry=>4,
            Act.Valor=>5,Act.Wall or Act.Hurl or Act.Ball=>6,Act.Pillars=>7,Act.Spirit=>12,_=>0};
        if(a==Act.Shout&&w.mode is ("Voice" or "VoicePlus"))cost=2;
        if(SpiritOn&&a is (Act.Call or Act.Valor or Act.Ball or Act.Wall or Act.Hurl or Act.Pillars))
            cost=Math.Max(1,cost-2);
        return cost;
    }
    bool Can(Act a){
        int unlock=a switch {Act.Call=>2,Act.Shout or Act.Warning=>3,Act.Live=>4,Act.Valor=>5,Act.Carry=>6,Act.Ball=>7,
            Act.Unshake=>8,Act.Wall or Act.Hurl=>9,Act.Pillars=>10,Act.Spirit=>15,_=>1};
        if(Level<unlock||Faith<Price(a)||Price(a)>0&&Book?.IsFaithAbilityLocked(a.ToString())==true)return false;
        return a switch{
            Act.Spirit=>!w.used&&w.links>=(w.mode=="FourLinks"?4:5),
            Act.Shout=>Round>=w.shoutReady,Act.Unshake=>w.links>=5,Act.Pillars=>Round>=w.cd,
            Act.Wall=>w.wall==0,Act.Ball=>Targets(Aim.Adjacent,Focus).Count()==2,
            _=>true};
    }
    Unit[] LabTargets()=>w.act switch{
        Act.Pillars=>Targets(Aim.All,Focus).Take(4).ToArray(),
        Act.Ball or Act.Hurl=>Targets(Aim.Adjacent,Focus).ToArray(),
        Act.Valor=>Targets(Aim.Selected,Focus,Second).ToArray(),_=>new[]{Focus}};
    bool Basic=>w.act is Act.Hook or Act.Live or Act.Spirit;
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
            Act.Call=>v+2+(Level>=14?1:0),Act.Valor=>Second==null?6:main?5:3,
            Act.Ball=>v+(main?2:0),Act.Hurl=>main?5:3,Act.Pillars=>v+1,_=>throw new Exception()};
        int lower=(w.act==Act.Call&&Level>=14||w.act==Act.Ball&&w.links>=3)?1:0;
        if(strike<Math.Max(1,x.Guard-lower))return 0;
        if(w.act==Act.Pillars&&!main&&w.mode is ("Lighter" or "Revised"))printed=Math.Max(1,printed-1);
        int upgrade=main?weapon-BaseDamage:0;
        bool crit=strike>=2*x.Guard;
        int raw=(printed+upgrade)*(crit?2:1);
        if(w.mode=="Narrow"&&w.act==Act.Pillars)raw=main?raw:Math.Max(1,v-1)+(crit?1:0);
        if(w.mode=="Soft"&&w.act==Act.Pillars&&crit)raw=printed+upgrade+1;
        if(w.act is (Act.Pillars or Act.Hurl)&&x.WardTier>0&&(!x.Evade||crit)){
            x.WardTier=x.WardRounds=0;m.wards++;
        }
        return Math.Max(0,raw-x.Soak);
    }
    void LabLanded(Unit x,int v){
        if(Basic&&w.links==6){w.links--;m.six++;}
        if(w.act==Act.Call){
            if(!x.Alive&&Level>=14&&Hero.Curse==0&&Faith<MaxFaith){Faith++;Recovered++;m.refund++;}
            if(x.Alive&&x.Data.Rank<3&&(x.Prepared||x.Pending&&x.Plan==Move.Prepare)){
                Cancel(x);x.Wait=2;m.interrupt++;Gain(Level>=14?2:1,ref m.fromCall);
            }
        }
        if(!x.Alive||x.Stun>0||x.StunPose||x.NeedsCleanse||x.Chained)return;
        int p=0;
        if(w.act is Act.Valor or Act.Pillars){
            int basis=new[]{60,40,20,5}[x.Data.Rank];
            p=basis/(w.act==Act.Valor?1:2)+(v-3)*5+2*(Level-x.Level);
        }
        if(SpiritOn&&x.Data.Rank==0)p=Math.Max(25,p);
        if(p>0&&w.roll.Next(100)<Math.Clamp(p-x.Card.ResistanceTo("Stun"),0,95)){
            if(x.Pending)Cancel(x);else x.Stun=1;
            x.StunPose=true;m.stuns++;
        }
    }
    void LabOffense(int v,bool ok){
        if(w.act==Act.Pillars)w.cd=Round+3;
        if(w.act==Act.Spirit){w.used=true;w.links-=w.mode=="FourLinks"?4:5;w.spirit=w.spiritDef=3;m.spiritRound=Round;}
        if(ok){
            switch(w.act){
                case Act.Warning:w.warning=2;break;
                case Act.Carry:w.carry=2;break;
                case Act.Wall:w.wall=3;w.wallHP=w.mode=="SmallWall"?5:10;break;
                case Act.Live:w.live=3;break;
            }
            if(w.act is Act.Warning or Act.Carry or Act.Wall){
                int gain=Math.Min(MaxFaith-Faith,Math.Max(0,v-1-(Hero.Curse>0?1:0)));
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
                if(target!=null)m.liveDmg+=Hit(Hero,target,1,"Live");
            }
        }
        if(SpiritOn){m.spiritTurns++;if(--w.spirit==0)m.fullSpirit++;}
    }
    static int SpendPool(ref int pool,int n,ref int saved){
        int d=Math.Min(pool,n);pool-=d;saved+=d;return n-d;
    }
    int Barriers(int n,bool hero){
        if(w.wall>0)n=SpendPool(ref w.wallHP,n,ref m.wallSaved);
        n=SpendPool(ref w.pool,n,ref m.warningSaved);
        if(!hero)return n;
        if(w.carry>0||w.spiritDef>0){
            int before=n;n=(7*n+5)/10;m.carrySaved+=before-n;
        }
        return SpendPool(ref w.passive,n,ref m.passiveSaved);
    }
    int Mitigate(Unit x,int n,bool ok){
        int caught=Math.Max(0,x.Damage-n);w.returned=0;
        if(w.act==Act.Shout&&w.shaken.Contains(x)&&n>0){int cut=Math.Min(n,w.mode=="VoicePlus"?2:1);n-=cut;m.shoutSaved+=cut;}
        if(ok&&w.act==Act.Stand&&x==Focus&&Level>=6&&x.Damage>=4&&n>0&&w.mode is ("Brace" or "Both")){
            n--;caught++;m.braceSaved++;
        }
        if(ok&&w.act==Act.Stand&&x==Focus&&caught>0)
            w.returned=Math.Clamp(caught/2,1,4)+(w.links>=2?1:0);
        n=Barriers(n,true);
        if(ok&&w.act==Act.Unshake){
            int before=n;n=SpendPool(ref w.shield,n,ref m.savedU);
            w.returned=Math.Min(4,before-n);
        }
        return n;
    }
    void Wind(int loss){
        m.harm+=loss;
        if(w.mode.EndsWith("Rally")||w.mode=="Revised")return;
        if(Level<13||w.spentWind||loss<=0||!Hero.Alive||4*Hero.HP>=Hero.Max||4*(Hero.HP+loss)<Hero.Max||w.mode.Contains("NoWind"))return;
        w.spentWind=true;m.wind++;
        Hero.HP=Math.Min(Hero.Max,Hero.HP+(15*Hero.Max+99)/100);
        if(w.mode.Contains("HealOnly"))return;
        Gain(2,ref m.fromWind);
        int f=Math.Min(3,MaxFaith-Faith);Faith+=f;Recovered+=f;m.refund+=f;
    }
    void AfterHit(Unit x,int loss,bool ok){
        Wind(loss);
        if(w.returned<=0||!Hero.Alive)return;
        int dealt=Hit(Hero,x,w.returned,"Return");
        if(w.act==Act.Stand){m.standHits++;m.standDamage+=dealt;}
        else m.returnU+=dealt;
        w.returned=0;
    }
    void PrepareDefense(bool ok){
        w.passive=w.links>=4?1:0;
        w.pool=w.warning>0?(w.links>=3?4:3):0;
        w.shield=0;
        if(w.act==Act.Shout){
            w.shoutReady=Round+3;
            // A visible one-phase loss of force. No cancellation, stun or Fear currency change.
            if(ok){
                w.shaken=Pending.Where(x=>x.Direct&&x.Target==Hero&&x.Damage>=2)
                    .OrderByDescending(x=>x.Damage).Take(2)
                    .Where(x=>w.roll.Next(100)<Math.Max(0,new[]{85,65,45,25}[x.Data.Rank]-x.Card.ResistanceTo("Frighten"))).ToArray();
                m.frightened+=w.shaken.Length;
            }else w.shaken=Array.Empty<Unit>();
        }
        if(w.act==Act.Unshake){
            w.links-=5;m.usedU++;
            if(ok){w.shield=8;m.successU++;}
        }
        if(new[]{w.wall,w.pool,w.passive,w.carry,w.shield,w.spiritDef}.Count(x=>x>0)>=2)m.stackPhase++;
    }
    void EndPhase(bool asked,bool ok,bool def,bool first,bool eligible,int beforeHP){
        if(def){
            if(Siege){
                Wind(Math.Max(0,beforeHP-Hero.HP));
                if(w.intercept&&asked){Gain(1,ref m.fromCarry);m.redirect++;}
            }
            if(asked&&w.act!=Act.Unshake){
                if(ok)Gain(1,ref m.fromDef);
                else if(w.links>0){w.links--;m.lost++;}
            }
            // Experimental rescue after a correct shared answer, even if the previous hit crossed.
            if((w.mode.EndsWith("Rally")||w.mode=="Revised")&&Level>=13&&asked&&ok&&!w.spentWind&&
                Hero.Alive&&m.harm>0&&4*Hero.HP<Hero.Max){
                w.spentWind=true;m.wind++;
                Hero.HP=Math.Min(Hero.Max,Hero.HP+(15*Hero.Max+99)/100);
            }
            if(eligible&&ok&&Hero.Alive&&w.live>0&&Faith<MaxFaith){
                m.extra++;Faith++;Recovered++;
            }
            if(w.warning>0)w.warning--;
            if(w.wall>0&&(--w.wall==0||w.wallHP==0))w.wall=0;
            if(w.carry>0)w.carry--;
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
