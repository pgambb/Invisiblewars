// Revised self-sufficient Watchman. This file belongs only to the isolated study.
using System;
using System.Linq;
namespace InvisibleWars {
public sealed partial class TriviaBattle {
 internal bool ForecastGuard;
 internal sealed partial class Tactical {
    internal static int Ceiling(int l,int cap)=>8+((cap-8)*(l-1)+7)/14;
    bool soloNeg,allClean,preArmor;
    int stored,expiry,release,storedBefore;
    bool Loading=>w.carry>0;
    bool WarningOn=>w?.warning>0;
    void Observe(Unit x,int loss,bool correct){
        if(x.Damage<=0)return;
        m.actual++;
        if(loss!=0){allClean=false;return;}
        m.erased++;
        if(correct&&(w.mode!="Active"||preArmor))soloNeg=true;
    }
    void AddCharge(int saved){
        int gain=Math.Min(saved,5-stored);
        stored+=gain;m.charged+=gain;
        if(gain>0)expiry=Round+3;
        if(stored>5)throw new Exception("charge");
    }
    int Bonus(Unit x,int amount){
        if(amount<=0||stored==0||x!=Focus||w.act==Act.Pillars||LabTargets().Length!=1)return amount;
        release=stored;
        return amount+stored;
    }
    void ApplyCharge(){
        if(release==0)return;
        m.discharged+=release;m.releases++;stored=release=0;
    }
    void BeginLab(){
        if(Round>expiry&&stored>0){m.faded+=stored;stored=0;}
        storedBefore=stored;release=0;soloNeg=false;preArmor=false;allClean=true;
        if(Siege)Book.ForecastGuard=WarningOn;
    }
    void RecordDefense(bool asked,bool correct){
        if(!asked||!correct||w.act==Act.Unshake||!Hero.Alive)return;
        if(Siege)soloNeg=allClean;
        if(soloNeg){
            m.eligibleNeg++;
            if(w.mode!="NoBonus"&&(w.mode!="All"||allClean))Gain(1,ref m.fromNeg);
        }
    }
    Act? RevisedChoice(bool def,string p){
        bool careful=p is "Keeper" or "Tank" or "Cycle" or "All" or "Active" or "NoBonus" or "Test";
        if(def){
            if(Siege)return Act.Block;
            if(p=="DodgeOnly"&&Options().Contains(Skill.Dodge))return Act.Dodge;
            if(careful){
                if(p!="Tank"&&Can(Act.Unshake)&&Pending.Where(x=>x.Direct).Sum(x=>x.Damage)>=5)return Act.Unshake;
                if(WarningOn&&Options().Contains(Skill.Dodge))return Act.Dodge;
                return Act.Block;
            }
            return null;
        }
        if(p=="Burden")return Can(Act.Burden)&&stored==0&&!Loading?Act.Burden:Act.Hook;
        if(!careful)return null;
        if(p=="Tank"){
            if(!WarningOn&&Can(Act.Warning))return Act.Warning;
            if(w.wall==0&&Can(Act.Wall))return Act.Wall;
            if(!Loading&&stored==0&&Can(Act.Burden))return Act.Burden;
            return Act.Hook;
        }
        if(p=="Cycle"){
            if(!Loading&&stored==0&&Can(Act.Burden))return Act.Burden;
            if(stored>0&&Can(Act.Call))return Act.Call;
            return Act.Hook;
        }
        if(!WarningOn&&Can(Act.Warning)&&Living.Sum(x=>x.HP)>=15)return Act.Warning;
        if(stored>0)return Can(Act.Call)?Act.Call:Act.Hook;
        if(Living.Count()>=3&&Can(Act.Pillars))return Act.Pillars;
        if(Living.Count()>1&&Can(Act.Valor))return Act.Valor;
        if(!Loading&&Can(Act.Burden)&&Focus.HP>=16)return Act.Burden;
        if(Can(Act.Call))return Act.Call;
        return Act.Hook;
    }
 }
}
}
