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
    bool Legacy=>w.mode=="Legacy";
    int Minimum=>w.mode=="Threshold"?200:300;
    int shadow;
    // Shadow the marginal primary HP bonus on this same sequence of attacks.
    int Net(Unit x,int amount){
        bool protect=!SpearAction;
        if(protect&&(!TwinCaptors||CanCoordinate)&&x.ProtectedBy?.Alive==true&&!x.ProtectedBy.InPit&&!x.ProtectedBy.Chained)
            amount-=Math.Min(2,Math.Min(x.ProtectedBy.HP,amount));
        if(protect&&amount>0&&x.WardTier>0)amount=Math.Max(1,(amount*(4-x.WardTier)+2)/4);
        if(x.Card?.GroveSpirit==true&&Book?.BlessedAttacks!=true&&!(groveBlessedAction||SpearAction))amount=(amount+1)/2;
        return Math.Min(x.HP,amount);
    }
    void AuditDecision(){
        if(Defense||!NeedQuestion||rule.Cost<=0)return;
        m.hasChoice=1;
        if(Hero.HP<Hero.Max)m.missing=1;
        if(reserved==0&&m.wind==0&&Faith>=rule.Cost&&Book?.IsFaithAbilityLocked("Second Wind")!=true&&Book?.IsAngelTrial!=true){
            if(m.affordable==0)m.firstAffordable=m.off+1;
            m.affordable=1;
        }
        if(reserved!=0&&heart>=Minimum&&Hero.HP==Hero.Max)m.noHP=1;
    }

    bool WarningOn=>w?.warning>0;
    int stored,heart,release,active,threat,reserved,lastStand,oldLinks,oldForce,oldExtra,oldPerfect,oldStandDamage;
    bool askedNow;
    int ForceCap=>100*(3+(Level-1)/4);
    int HeartCap=>100*((Hero.Max*rule.Capacity+99)/100);
    void ReserveWind(){
        if(Defense||!NeedQuestion||Level<13||reserved>0||m.wind!=0||rule.Cost<=0||Faith<rule.Cost||
            Book?.IsFaithAbilityLocked("Second Wind")==true||Book?.IsAngelTrial==true)return;
        if(m.starts==0)m.firstReserve=m.off+1;
        if(m.cancel>0){m.reactivated++;if(depositsSinceHit>=2)m.cyclesAtLimit++;}
        shadow=stored;
        reserved=rule.Cost;Pay(reserved);MaxFaith-=reserved;
        m.starts++;m.fees+=reserved;
        if(stored>0)m.frozen++;
        if(Book!=null)Book.WindReservation=reserved;
    }
    void CloseWind(bool use,bool cancel=false){
        if(reserved==0)throw new Exception("no reservation");
        int balance=Faith;
        if(use){
            if(heart<Minimum||Hero.HP>=Hero.Max||!Hero.Alive||Defense||!NeedQuestion||m.wind!=0)
                throw new Exception("release");
            m.heal=Math.Min(Hero.Max-Hero.HP,heart/100);Hero.HP+=m.heal;m.wind++;
            m.releaseQ=Questions;if(w.mode=="OpenMiss"&&m.off<=2)m.immediateWind=1;
        }
        if(cancel)m.cancel++;
        m.wasted+=heart-100*m.heal;
        heart=0;MaxFaith+=reserved;reserved=0;
        if(Book!=null)Book.WindReservation=reserved;
        if(Faith!=balance)throw new Exception("refund");
    }
    void BeginLab(){
        release=active=threat=lastStand=0;askedNow=NeedQuestion;
        AuditDecision();
        oldLinks=m.fromDef;oldPerfect=m.fromNeg;oldForce=m.charged;oldExtra=m.extra;oldStandDamage=m.standDamage;
        if(Siege){Book.ForecastGuard=WarningOn;Book.SwarmPrevented=Book.SwarmThreat=0;Book.WarriorHealth=Hero.HP;}
    }
    int Bonus(Unit x,int amount){
        if(reserved>0&&x==Focus&&amount>0&&shadow>=100&&Net(x,amount)>0){
            int bonus=shadow/100;shadow%=100;m.bank+=bonus;m.shadowHits++;
            m.lossHP+=Net(x,amount+bonus)-Net(x,amount);
        }
        if(amount<=0||stored<100||reserved!=0||x!=Focus)return amount;
        release=stored/100*100;
        return amount+release/100;
    }
    void ApplyCharge(Unit x){physicalLanded=true;
        depositsSinceHit=0;
        if(x!=Focus||release==0)return;
        if(reserved!=0||release>stored)throw new Exception("invalid discharge");
        if(release==ForceCap&&(GapLimit!=3||w.act==Act.Call))m.fullHit++;
        m.discharged+=release;m.releases++;stored-=release;release=0;
    }
    void FinishDefense(bool asked,bool ok){
        if(Siege){active=Book.SwarmPrevented;threat=Book.SwarmThreat;}
        if(reserved!=0&&asked){
            m.heartTurns++;m.eligibleDamage+=threat;
            if(threat>0)m.contacts++;
            m.preventable+=active;
        }
        if(active<0||active>threat)throw new Exception("invalid prevention");
        if(!ok||!asked){
            if(active!=0)throw new Exception("unearned");
            if(asked&&w.act!=Act.Unshake&&w.links>0){w.links--;m.lost++;}
            return;
        }
        if(!DefensiveIncome||chainOnly&&reserved!=0)return;
        if(!chainOnly&&w.act!=Act.Unshake){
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
            shadow=Math.Min(ForceCap,shadow+active*50);
            if(!Legacy&&depositsSinceHit>=2){m.blocked++;return;}
            if(heart>=HeartCap)return;

            depositsSinceHit++;
            int d=Math.Min(HeartCap-heart,active*rule.Rate);
            heart+=d;m.rest+=d;m.best=Math.Max(m.best,heart);
            if(heart>=Minimum)m.ready=1;
            if(heart>=200)m.twoReady=1;
            if(heart>=100)m.oneReady=1;
            if(heart==HeartCap)m.filled=1;
        }else{
            int gain=active*rule.Force;
            if(w.act==Act.Stand)gain=gain*rule.StandPct/100;
            int d=Math.Min(ForceCap-stored,gain);
            stored+=d;m.charged+=d;m.overflow+=gain-d;
            if(stored==ForceCap)m.fullChain=1;
        }
    }
    internal int BurdenSoak => Math.Min(3, Bank / 100);

    int ApplyBurdenSoak(int damage, TableAttackKind attackKind) =>
        attackKind == TableAttackKind.Area ? damage : Math.Max(0, damage - BurdenSoak);

    int Mitigate(Unit x,int n,int caught,bool ok){
        threat+=x.Damage;w.returned=0;
        if(!askedNow||!ok)caught=0;
        if(w.act==Act.Stand&&x==Focus&&caught>0){
            lastStand=Math.Max(1,caught/2);
            if(lastStand>4)m.upgrade++;

            w.returned=Math.Min(lastStand,Legacy?5:4)+(!Legacy&&Level>=6&&caught==x.Damage?1:0)+(w.links>=2?1:0);
        }
        int previousWarning=warningHeroImpact;
        n=Barriers(n,true,x.Card.IncomingAttackKind!=TableAttackKind.Area);
        if(ok&&askedNow&&w.act==Act.Unshake){
            int before=n;n=SpendPool(ref w.shield,n,ref m.savedU);
            w.returned=Math.Min(4,before-n);caught+=before-n;
        }
        // Apply passive Soak after active prevention. It cannot charge Burden or Second Wind.
        n = ApplyBurdenSoak(n, x.Card.IncomingAttackKind);
        punchHits.Add(new PunchHit(x,x.Damage,caught,n,x.Card.IncomingAttackKind){warning=warningHeroImpact-previousWarning,warningCheck=WarningOn&&ok});active+=caught;
        return n;
    }
    void AfterHit(Unit x,int loss,bool ok){
        if(punchHits.Count>0&&punchHits[^1].source==x)punchHits[^1].loss=loss;m.harm+=loss;
        if(w.returned<=0||!Hero.Alive)return;
        int dealt=Hit(Hero,x,w.returned,"Return");
        punchHits[^1].counter=dealt;if(w.act==Act.Stand){m.standHits++;m.standDamage+=dealt;}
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
}
}
}
namespace System.Runtime.CompilerServices { internal static class IsExternalInit {} }
