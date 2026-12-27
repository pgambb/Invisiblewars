"""Reapply the pinned offline builder in a separate directory, then install the solo revision."""
from pathlib import Path
here=Path(__file__).resolve().parent
base=here.parent/'Pass1'/'prepare.py'
env={'__file__':str(base)}
exec(compile(base.read_text(encoding='utf-8-sig').replace('watchman-pass1','watchman-pass2'),str(base),'exec'),env)
out=env['out']
def change(name,*pairs):
    path=out/name
    s=path.read_text(encoding='utf8')
    for a,b in pairs:
        if s.count(a)!=1:raise ValueError(a)
        s=s.replace(a,b)
    path.write_text(s,encoding='utf8')
(out/'Revision.cs').write_text((here/'Revision.cs').read_text(encoding='utf-8-sig'),encoding='utf8')
change('TacticalActions.cs',
    ('c.EnemyStrike=x.Strike+pressure;', 'c.EnemyStrike=x.Strike+pressure-(WarningOn&&correct?1:0);'),
    ('if(w!=null)n=LabDamage(x,v,strike,weapon);','if(w!=null)n=Bonus(x,LabDamage(x,v,strike,weapon));'),
    ('if(w!=null&&landed)LabLanded(x,v);','if(w!=null&&landed){ApplyCharge();LabLanded(x,v);}'),
    ('if(t==Hero&&landed>0&&x.Card.IsPickpocket','if(w!=null&&t==Hero)Observe(x,landed,correct);\n                if(t==Hero&&landed>0&&x.Card.IsPickpocket'),
    ('n-=AbsorbArmor(n,ChestResistance.None);','preArmor=n==0;n-=AbsorbArmor(n,ChestResistance.None);'))
change('AltarSiege.cs',
    ('string result = ResolveTableImpact(value, correct);','if(ForecastGuard&&correct)EnemyStrike--;\n            string result = ResolveTableImpact(value, correct);'))
change('ChainsOfJudgment.cs',('a.AngelicBinding--;','m.chainSkips++;a.AngelicBinding--;'))
change('Effects.cs',
    ('public int Shout,','public int actual,erased,eligibleNeg,fromNeg,charged,discharged,releases,faded,unused,chainSkips,chainCasts,capF,atCap;\n        public int Shout,'),
    ('Act.Unshake=>w.links>=5','Act.Unshake=>w.links>=5&&!Loading'),
    ('Act.Ball=>Targets(Aim.Adjacent,Focus).Count()==2','Act.Ball=>true'),
    ('Gain(Level>=14?2:1,ref m.fromCall);','Gain(1,ref m.fromCall);'),
    ('w.warning=2','w.warning=3'),
    ('(w.links>=3?4:3)','(w.links>=3?2:1)'),
    ('if(w.carry>0||w.spiritDef>0){','if(physical&&(w.carry>0||w.spiritDef>0)){'),
    ('int Barriers(int n,bool hero)','int Barriers(int n,bool hero,bool physical=true)'),
    ('m.carrySaved+=before-n;','m.carrySaved+=before-n;if(Loading)AddCharge(before-n);'),
    ('n=Barriers(n,true);','n=Barriers(n,true,x.Card.IncomingAttackKind!=TableAttackKind.Area);'),
    ('Gain(2,ref m.fromWind);','// The revised link list supersedes the original Second Wind link bonus.'),
    ('if(w.intercept&&asked){Gain(1,ref m.fromCarry);m.redirect++;}','allClean=Hero.HP==beforeHP&&Board.AltarHp==altarBefore;'),
    ('if(ok)Gain(1,ref m.fromDef);','if(ok){Gain(1,ref m.fromDef);RecordDefense(asked,ok);}'),
    ('("Lighter" or "Revised")','("Lighter" or "Test")'),
    ('int Cap=>','int altarBefore;\n    int Cap=>'))
for name in ['Study.cs','Effects.cs']:
    path=out/name
    s=path.read_text(encoding='utf8').replace('Act.Carry','Act.Burden').replace('Valor, Carry,','Valor, Burden,').replace('Valor,Carry,','Valor,Burden,').replace('w.mode=="Revised"','w.mode=="Test"')
    path.write_text(s,encoding='utf8')
change('Study.cs',
    ('if(!asked)return Act.Block;', '''if(!asked)return Act.Block;
        var alternative=RevisedChoice(Defense,p);
        if(alternative.HasValue)return alternative.Value;'''),
    ('bool carry=w?.carry>0;','bool carry=false;'),
    ('w.intercept=Siege&&def&&w.carry>0&&Book.Protecting&&Book.Frogs.Any(f=>f.Active&&f.Altar)&&Book.Frogs.Any(f=>f.Active&&!f.Altar);','BeginLab();altarBefore=Siege?Board.AltarHp:0;'),
    ('if(w!=null)EndPhase(asked,ok,def,first,eligible,hp);','''if(w!=null){
                EndPhase(asked,ok,def,first,eligible,hp);
                if(Faith==MaxFaith)m.atCap++;
                if(m.charged!=m.discharged+stored+m.faded||w.act==Act.Unshake&&Loading)throw new Exception("storage");
            }'''),
    ('if(mode=="Lighter"&&m.Pillars==0)throw new Exception("no Pillars");','''m.unused=stored;m.capF=MaxFaith;
        if(w!=null&&(m.fromNeg>m.goodDef||m.fromCarry!=0||m.fromWind!=0||Friends.Count!=1))throw new Exception("solo");'''),
    ('}else action=asked?Peer():Skill.Block;', '''}else {
                action=asked?Peer():Skill.Block;
                if(mode=="Chains"&&!def&&ChainReason()==null){action=Skill.Chains;m.chainCasts++;}
            }'''),
    ('string start,string mode){','string start,string mode,int cap){'),
    ('int weapon=l switch','''if(h==H.Watchman&&start=="Full")f=T.Ceiling(l,cap);
        int weapon=l switch'''),
    ('if(h==H.Watchman)t.Init(mode,seed);','''if(h==H.Watchman){
            t.MaxFaith=T.Ceiling(l,cap);t.Faith=Math.Min(t.MaxFaith,f);t.Init(mode,seed);
        }'''),
    ('int tier=3,H hero=H.Watchman);','int tier=3,H hero=H.Watchman,int cap=36);'),
    ('level,scene,profile,start,policy,tier,hero,seed,','level,scene,profile,start,policy,tier,hero,ceiling,seed,'),
    ('{c.hero},{i},','{c.hero},{c.cap},{i},'),
    ('c.hero,c.start,c.policy);','c.hero,c.start,c.policy,c.cap);'),
    ('if(solo&&l<3)continue;',''),
    ('from scene in scenes where !solo||scene is ("Four" or "Host" or "Route")','from scene in scenes'),
    ('from c in (solo?Solo(l):Cases(l,scene))','from c in Cases(l,scene)'))
# Siege uses the outer Book's capacity too.
change('TriviaBattle.cs',('private int NormalFaithCapacity => Math.Max','internal int StudyLimit;\n        private int NormalFaithCapacity => StudyLimit>0?StudyLimit:Math.Max'))
change('Study.cs',('book.ConfigureHero(l,0,false,0);','if(h==H.Watchman)book.StudyLimit=T.Ceiling(l,cap);\n            book.ConfigureHero(l,0,false,0);'))
path=out/'Study.cs'
s=path.read_text(encoding='utf8')
s=s[:s.index('    static IEnumerable<Case> Cases')]+'''    static IEnumerable<Case> Cases(int l,string scene){
        foreach(int cap in new[]{30,36}){
            foreach(string entry in new[]{"Fresh","Zero","Wounded","Damaged","Worn","Full"})
                yield return new(entry,"Mixed",cap:cap);
            if(scene is "Host" or "Four" or "Route" or "One"){
                foreach(string entry in new[]{"Fresh","Full"})yield return new(entry,"Keeper",cap:cap);
                if(l==15)foreach(string entry in new[]{"Fresh","Full","Zero","Worn"})
                    yield return new(entry,"Reserve",cap:cap);
            }
        }
        foreach(H h in Enum.GetValues<H>())yield return new("Equal",h==H.Watchman?"Mixed":"Peer",3,h);
        if(scene is "Host" or "Four" or "Route" or "One"){
            if(l>=6)yield return new("Equal","Chains",3,H.BibleScholar);
            foreach(string p in new[]{"Keeper","Tank","ValorOnly","Spend","PillarOnly"})
                if(p switch{"PillarOnly"=>l>=10,"Spend"=>l>=8,"ValorOnly"=>l>=5,_=>l>=3})yield return new("Equal",p);
            foreach(string p in new[]{"Test","All","Active","NoBonus","Basic","Spend","StandOnly","WallOnly","CallOnly","WarnOnly","DodgeOnly","BallOnly","HurlOnly","PillarOnly","Lighter","LiveOnly","Burden","Cycle","Tank"})
                if(l>=(p switch{"CallOnly"=>2,"WarnOnly"=>3,"LiveOnly"=>4,"Cycle" or "Burden"=>6,"BallOnly"=>7,"Spend"=>8,"HurlOnly" or "WallOnly" or "Tank"=>9,"Lighter" or "PillarOnly"=>10,_=>1}))yield return new("Fresh",p);
            if(l>=13&&scene!="One")foreach(string p in new[]{"ProbeMiss","ProbeRight","ProbeMissRally","ProbeRightRally"})
                yield return new("Edge",p);
            if(l>=10&&scene=="Four")foreach(int tier in new[]{1,2,4})foreach(string p in new[]{"PillarOnly","Lighter"})
                yield return new("Fresh",p,tier);
        }
        if(scene=="Siege"&&l>=9)foreach(string entry in new[]{"Fragile","Fresh"})
            foreach(string p in new[]{"Protect","Basic","WallOnly","WallOnce","WarnOnly","Burden","Tank"})
                yield return new(entry,p);
    }
'''+s[s.index('    static void Main'):]
path.write_text(s.replace('bool solo=args.Length>2&&args[2]=="solo";',''),encoding='utf8')
