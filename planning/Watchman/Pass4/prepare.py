"""Regenerate the focused study in a private directory from the previous offline experiment."""
from pathlib import Path
here=Path(__file__).resolve().parent
base=here.parent/'Pass3/prepare.py'
env={'__file__':str(base)}
exec(compile(base.read_text(encoding='utf-8-sig').replace('watchman-pass3','watchman-pass4'),str(base),'exec'),env)
out,change,section=map(env.get,('out','change','section'))
section('Study.cs','    record Case','    static void Main','''    record Case(string start,T.Policy p,int tier=3,H hero=H.Watchman);
    static IEnumerable<Case> Cases(int l,string scene){
        if(l<13||scene is not ("Boss" or "Host" or "One" or "Four" or "Route"))yield break;
        if(T.GapLimit==4){
            if(scene is "One" or "Route")foreach(int cost in new[]{0,6})
                foreach(string p in new[]{"OpenHit","OpenMiss"})yield return new("Wounded",new(p,Cost:cost));
            yield break;
        }
        foreach(var entry in new[]{"Fresh","Wounded","Zero"}){
            foreach(int cost in new[]{0,6,8})yield return new(entry,new("Mixed",Cost:cost));
            if(entry=="Zero")continue;
            yield return new(entry,new("Late",Cost:6));
            yield return new(entry,new("DodgeMixed",Cost:6));
            if(entry=="Fresh")continue;
            if(scene=="One"||scene=="Four"){
                foreach(string p in new[]{"WaitDodge","FarmDodge","StallDodge"})yield return new(entry,new(p));
            }
            if(scene=="Boss"||scene=="Host"){
                yield return new(entry,new("Legacy",Cost:8));
                yield return new(entry,new("Threshold",Cost:6));
                yield return new(entry,new("Wait",Cost:6));
                yield return new(entry,new("Cycle",Cost:6));
            }
            foreach(var p in new[]{"WaitDodge","FarmDodge","StallDodge","WaitBlock","Farm","AtkRight","AtkMiss","DefRight","DefMiss","CounterCycle"})
                yield return new(entry,new(p,Cost:6));
        }
    }
''')
change('Study.cs',
    ('if(asked&&!def&&reserved>0&&mode.StartsWith("Farm")','if(asked&&!def&&(reserved>0||rule.Cost==0)&&mode.StartsWith("Farm")'),
    ('if(probe){\n                m.probe=1;', '''if(asked&&!def&&mode.StartsWith("Open")&&m.off<2)ok=mode=="OpenHit";
            if(probe){
                m.probe=1;'''),
    ('{p.Upgrade},{i},','{p.Upgrade},{i},{t.Foes[0].Data.Type},'),
    ('upgradeCap,seed,','upgradeCap,seed,foe,'),
    ('Resolve(action,v,ok);','''int beforeBudget=depositsSinceHit,beforeRest=m.rest,beforeFrozen=stored;
            Resolve(action,v,ok);'''),
    ('EndPhase(asked,ok,def,first,eligible,hp);','''EndPhase(asked,ok,def,first,eligible,hp);
                if(reserved!=0&&stored!=beforeFrozen)throw new Exception("frozen");
                if(def){
                    if(depositsSinceHit!=beforeBudget+(m.rest>beforeRest?1:0))throw new Exception("defense reset");
                    if(w.returned!=0&&Hero.Alive)throw new Exception("counter");
                }else if((!ok||!asked||w.act is Act.Warning or Act.Wall)&&depositsSinceHit!=beforeBudget)throw new Exception("false refresh");
                if(reserved>0&&beforeBudget==2&&def&&(w.act is Act.Stand or Act.Unshake)&&active>0)m.lockedReturn++;
                if(!Legacy&&depositsSinceHit>2)throw new Exception("deposit overflow");'''))
change('Effects.cs',('public int starts,','''public int affordable,firstAffordable,firstReserve,missing,hasChoice,noHP,blocked,contacts,preventable,eligibleDamage,
            twoReady,oneReady,unspent,lockedReturn,reactivated,cyclesAtLimit,bank,lossHP,shadowHits,heartTurns;
        public int starts,'''))
change('Revision.cs',
    ('    int depositsSinceHit;', '''    int depositsSinceHit;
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
    }'''),
    ('        reserved=rule.Cost;', '''        if(m.starts==0)m.firstReserve=m.off+1;
        if(m.cancel>0){m.reactivated++;if(depositsSinceHit>=2)m.cyclesAtLimit++;}
        shadow=stored;
        reserved=rule.Cost;'''),
    ('m.releaseQ=Questions;','m.releaseQ=Questions;if(w.mode=="OpenMiss"&&m.off<=2)m.immediateWind=1;'),
    ('if(heart<300','if(heart<Minimum'),
    ('if(w.mode=="Cycle"&&reserved>0&&m.cancel<2){CloseWind(false,true);return;}', '''if(w.mode is ("Cycle" or "CounterCycle")&&reserved!=0&&depositsSinceHit==2&&m.cancel<2){
            int budget=depositsSinceHit,old=Faith,held=stored;
            CloseWind(false,true);ReserveWind();
            if(heart!=0||depositsSinceHit!=budget||Faith!=old-reserved||stored!=held)throw new Exception("cycle");
            return;
        }'''),
    ('if(reserved!=0&&heart>=300','if(reserved!=0&&heart>=Minimum'),
    ('        Decision();','        AuditDecision();Decision();'),
    ('if(amount<=0||stored<100', '''if(reserved>0&&x==Focus&&amount>0&&shadow>=100&&Net(x,amount)>0){
            int bonus=shadow/100;shadow%=100;m.bank+=bonus;m.shadowHits++;
            m.lossHP+=Net(x,amount+bonus)-Net(x,amount);
        }
        if(amount<=0||stored<100'''),
    ('if(active<0||active>threat)', '''if(reserved!=0&&asked){
            m.heartTurns++;m.eligibleDamage+=threat;
            if(threat>0)m.contacts++;
            m.preventable+=active;
        }
        if(active<0||active>threat)'''),
    ('if(GapLimit>0&&depositsSinceHit>=GapLimit)return;', '''shadow=Math.Min(ForceCap,shadow+active*50);
            if(!Legacy&&depositsSinceHit>=2){m.blocked++;return;}
            if(heart>=HeartCap)return;
            '''),
    ('if(heart>=300)m.ready=1;', '''if(heart>=Minimum)m.ready=1;
            if(heart>=200)m.twoReady=1;
            if(heart>=100)m.oneReady=1;'''),
    ('if(Level>=6&&rule.Upgrade==6&&caught==x.Damage)lastStand++;',''),
    ('Math.Min(lastStand,Level>=6?rule.Upgrade:4)','Math.Min(lastStand,Legacy?5:4)+(!Legacy&&caught==x.Damage?1:0)'),
    ('if(reserved!=0)CloseWind(false);', '''if(reserved!=0){m.unspent=heart;CloseWind(false);}
        if(m.starts>0&&m.affordable==0||m.lossHP>m.bank||m.wind>m.ready)throw new Exception("audit");'''),
    ('&&reserved>0&&m.off<6&&Can(Act.Warning)','&&(reserved>0||rule.Cost==0)&&m.off<6&&Can(Act.Warning)'),
    ('bool dodge=p is "CallDodge"', '''bool favorDodge=p=="DodgeMixed";
        if(p is "Legacy" or "DodgeMixed" or "Threshold")p="Mixed";
        if(p=="CounterCycle")p="Stand";
        bool dodge=favorDodge||p.StartsWith("Open")||p is "CallDodge"'''))
