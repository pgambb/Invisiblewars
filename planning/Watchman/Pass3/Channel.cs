// Discovery-only rules. Uses hundredths of a point. No Unity dependencies added.
using System;
using System.Linq;
namespace InvisibleWars {
public sealed partial class TriviaBattle {
 internal bool ForecastGuard;
 internal int SwarmPrevented, SwarmThreat;
 internal sealed partial class Tactical {
    internal static int Ceiling(int l,int cap)=>8+((cap-8)*(l-1)+7)/14;
    internal record Policy(string Name,int Force=50,int StandPct=100,int Cost=0,int Capacity=25,int Rate=50,int Upgrade=5);
    internal Policy rule;
    internal static int GapLimit;
    int depositsSinceHit;

    bool WarningOn=>w?.warning>0;
    int stored,heart,release,active,threat,reserved,lastStand,oldLinks,oldForce,oldExtra,oldPerfect,oldStandDamage;
    bool askedNow;
    int ForceCap=>100*(3+(Level-1)/4);
    int HeartCap=>100*((Hero.Max*rule.Capacity+99)/100);
    void ReserveWind(){
        if(Defense||!NeedQuestion||Level<13||reserved>0||m.wind!=0||rule.Cost<=0||Faith<rule.Cost||
            Book?.IsFaithAbilityLocked("Second Wind")==true||Book?.IsAngelTrial==true)return;
        reserved=rule.Cost;Pay(reserved);MaxFaith-=reserved;
        m.starts++;m.fees+=reserved;
        if(stored>0)m.frozen++;
        if(Siege)Book.StudyLimit=MaxFaith;
    }
    void CloseWind(bool use,bool cancel=false){
        if(reserved==0)throw new Exception("no reservation");
        int balance=Faith;
        if(use){
            if(heart<300||Hero.HP>=Hero.Max||!Hero.Alive||Defense||!NeedQuestion||m.wind!=0)
                throw new Exception("release");
            m.heal=Math.Min(Hero.Max-Hero.HP,heart/100);Hero.HP+=m.heal;m.wind++;
            m.releaseQ=Questions;
        }
        if(cancel)m.cancel++;
        m.wasted+=heart-100*m.heal;
        heart=0;MaxFaith+=reserved;reserved=0;
        if(Siege)Book.StudyLimit=MaxFaith;
        if(Faith!=balance)throw new Exception("refund");
    }
    void Decision(){
        if(rule.Cost==0||Level<13||Defense||!NeedQuestion)return;
        if(w.mode=="Cycle"&&reserved>0&&m.cancel<2){CloseWind(false,true);return;}
        bool wait=w.mode is "Wait" or "WaitBlock" or "Stall" or "Farm" or "FarmDodge" or "StallDodge" or "WaitDodge";
        if(reserved!=0&&heart>=300&&Hero.HP<Hero.Max&&
            (!wait||heart==HeartCap||Hero.HP<=Hero.Max/3||m.off>=6)){
            CloseWind(true);return;
        }
        if(w.mode=="Late"&&Hero.HP>Hero.Max*3/4)return;
        if(w.mode=="After"&&Level==15&&!w.used)return;
        ReserveWind();
    }
    void BeginLab(){
        release=active=threat=lastStand=0;askedNow=NeedQuestion;
        Decision();
        oldLinks=m.fromDef;oldPerfect=m.fromNeg;oldForce=m.charged;oldExtra=m.extra;oldStandDamage=m.standDamage;
        if(Siege){Book.ForecastGuard=WarningOn;Book.SwarmPrevented=Book.SwarmThreat=0;Book.WarriorHealth=Hero.HP;}
    }
    int Bonus(Unit x,int amount){
        if(amount<=0||stored<100||reserved!=0||x!=Focus)return amount;
        release=stored/100*100;
        return amount+release/100;
    }
    void ApplyCharge(Unit x){
        depositsSinceHit=0;
        if(x!=Focus||release==0)return;
        if(reserved!=0||release>stored)throw new Exception("invalid discharge");
        if(release==ForceCap&&(GapLimit!=3||w.act==Act.Call))m.fullHit++;
        m.discharged+=release;m.releases++;stored-=release;release=0;
    }
    void FinishDefense(bool asked,bool ok){
        if(Siege){active=Book.SwarmPrevented;threat=Book.SwarmThreat;}
        if(active<0||active>threat)throw new Exception("invalid prevention");
        if(!ok||!asked){
            if(active!=0)throw new Exception("unearned");
            if(asked&&w.act!=Act.Unshake&&w.links>0){w.links--;m.lost++;}
            return;
        }
        if(w.act!=Act.Unshake){
            Gain(1,ref m.fromDef);
            if(threat>0&&active==threat&&Hero.Alive){
                m.eligibleNeg++;Gain(1,ref m.fromNeg);
            }
        }
        if(active==0)return;
        m.events++;m.prevented+=active;
        if(w.act==Act.Unshake)m.unshakeForce+=active;
        if(w.act==Act.Stand)m.standForce+=active;
        if(reserved!=0){
            if(GapLimit>0&&depositsSinceHit>=GapLimit)return;
            depositsSinceHit++;
            int d=Math.Min(HeartCap-heart,active*rule.Rate);
            heart+=d;m.rest+=d;m.best=Math.Max(m.best,heart);
            if(heart>=300)m.ready=1;
            if(heart==HeartCap)m.filled=1;
        }else{
            int gain=active*rule.Force;
            if(w.act==Act.Stand)gain=gain*rule.StandPct/100;
            int d=Math.Min(ForceCap-stored,gain);
            stored+=d;m.charged+=d;m.overflow+=gain-d;
            if(stored==ForceCap)m.fullChain=1;
        }
    }
    int Mitigate(Unit x,int n,int caught,bool ok){
        threat+=x.Damage;w.returned=0;
        if(!askedNow||!ok)caught=0;
        if(w.act==Act.Stand&&x==Focus&&caught>0){
            lastStand=Math.Max(1,caught/2);
            if(lastStand>4)m.upgrade++;
            if(Level>=6&&rule.Upgrade==6&&caught==x.Damage)lastStand++;
            w.returned=Math.Min(lastStand,Level>=6?rule.Upgrade:4)+(w.links>=2?1:0);
        }
        n=Barriers(n,true,x.Card.IncomingAttackKind!=TableAttackKind.Area);
        if(ok&&askedNow&&w.act==Act.Unshake){
            int before=n;n=SpendPool(ref w.shield,n,ref m.savedU);
            w.returned=Math.Min(4,before-n);caught+=before-n;
        }
        active+=caught;
        return n;
    }
    void AfterHit(Unit x,int loss,bool ok){
        m.harm+=loss;
        if(w.returned<=0||!Hero.Alive)return;
        int dealt=Hit(Hero,x,w.returned,"Return");
        if(w.act==Act.Stand){m.standHits++;m.standDamage+=dealt;}
        else m.returnU+=dealt;
        w.returned=0;
    }
    void PrepareDefense(bool ok){
        if(w.act==Act.Unshake){
            w.links-=5;m.usedU++;
            if(ok){w.shield=8;m.successU++;}
        }else w.shield=0;
        w.passive=w.links>=4?1:0;
        w.pool=WarningOn?(w.links>=3?2:1):0;
    }
    void CountStack(){
        int count=(DefenseFaithEarned>0?1:0)+(m.fromDef>oldLinks?1:0)+(m.fromNeg>oldPerfect?1:0)
            +(m.charged>oldForce?1:0)+(m.standDamage>oldStandDamage?1:0)+(m.extra>oldExtra?1:0);
        if(count>=5)m.fiveAwards++;
        if(count==6)m.sixAwards++;
    }
    void Cleanup(){
        if(reserved!=0)CloseWind(false);
        m.unused=stored;stored=0;
        if(MaxFaith!=Ceiling(Level,30)||heart!=0||m.rest!=m.wasted+100*m.heal||m.charged!=m.unused+m.discharged||
            m.heal*100>HeartCap||m.wind>1||m.extra>m.def||m.wind>m.starts||m.fees!=rule.Cost*m.starts||
            m.Burden!=0||m.charged>rule.Force*m.prevented||m.fromNeg>m.eligibleNeg)throw new Exception("cleanup");
    }
    Act Choose(bool asked,string p){
        if(!asked)return Act.Block;
        bool dodge=p is "CallDodge" or "Dodge" or "WaitDodge" or "FarmDodge" or "StallDodge";
        if(Defense){
            if(Siege)return Act.Block;
            if(dodge&&Options().Contains(Skill.Dodge))return Act.Dodge;
            bool direct=Focus.Pending&&Focus.Direct&&Focus.Target==Hero;
            if(direct&&Can(Act.Unshake)){
                m.readyU=1;
                if(p=="Spend"||p is ("Mixed" or "Wait" or "Late" or "Cycle")&&Pending.Where(x=>x.Direct).Sum(x=>x.Damage)>=4)
                    return Act.Unshake;
            }
            if(direct&&Can(Act.Stand)&&(p is "Stand" or "LiveStand"||p is ("Mixed" or "Wait" or "Late" or "Cycle")&&w.links>=2&&Faith>=6))return Act.Stand;
            return Act.Block;
        }
        if(Level==15&&Can(Act.Spirit)){
            m.canSpirit=1;
            if(p is "Mixed" or "Wait" or "Late" or "Cycle" or "Save" or "After")return Act.Spirit;
        }
        if(p is ("Call" or "CallDodge")&&Can(Act.Call))return Act.Call;
        if(p=="Pillar"&&Can(Act.Pillars))return Act.Pillars;
        if(p=="LiveStand"&&w.live==0&&Can(Act.Live))return Act.Live;
        if(p is ("Stall" or "StallDodge")&&reserved>0&&m.off<6&&Can(Act.Warning))return Act.Warning;
        if(p is not ("Mixed" or "Wait" or "Late" or "Cycle")||SpiritOn)return Act.Hook;
        if(!Siege&&Focus.Data.Rank<3&&(Focus.Prepared||Focus.Plan==Move.Prepare)&&Can(Act.Call))return Act.Call;
        if(Living.Count()>=3&&Can(Act.Pillars))return Act.Pillars;
        if(Living.Count()>1&&Can(Act.Valor))return Act.Valor;
        if(Can(Act.Call)&&(Level<9||Level>=14&&Focus.Guard>=4))return Act.Call;
        return Act.Hook;
    }
 }
}
}
