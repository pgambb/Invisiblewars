"""Rebuild the study from a13f3475, leaving the campaigns and previous studies alone."""
from pathlib import Path
here=Path(__file__).resolve().parent
base=here.parent/'Pass2/prepare.py'
env={'__file__':str(base)}
exec(compile(base.read_text(encoding='utf-8-sig').replace('watchman-pass2','watchman-pass3'),str(base),'exec'),env)
out,change=env['out'],env['change']
def section(file,start,end,replacement):
    path=out/file
    s=path.read_text(encoding='utf8')
    a=s.index(start)
    b=s.index(end,a)
    path.write_text(s[:a]+replacement+s[b:],encoding='utf8')
(out/'Revision.cs').write_text((here/'Channel.cs').read_text(encoding='utf-8-sig'),encoding='utf8')
change('TacticalActions.cs',
    ('if(w!=null)n=Bonus(x,LabDamage(x,v,strike,weapon));','if(w!=null)n=LabDamage(x,v,strike,weapon);'),
    ('bool landed=Hit(Hero,x,n,team?', 'if(w!=null)n=Bonus(x,n);\n                    bool landed=Hit(Hero,x,n,team?'),
    ('ApplyCharge();','ApplyCharge(x);'),
    ('bool covered=Pair==null','int caughtHere=Math.Max(0,x.Damage-n);\n                bool covered=Pair==null'),
    ('n=Mitigate(x,n,correct);','n=Mitigate(x,n,caughtHere,correct);'),
    ('preArmor=n==0;',''),
    ('if(w!=null&&t==Hero)Observe(x,landed,correct);',''))
change('TabletopCombat.cs',('if(LabBody!=null)raw=LabBody(raw);','''if(LabBody!=null){
                    SwarmThreat=IncomingWeapon;SwarmPrevented=correct?IncomingWeapon-afterBlock:0;
                    raw=LabBody(raw);
                }'''))
change('AltarSiege.cs',('run.HurtAltar(LabAltar?.Invoke(harm)??harm);','SwarmThreat+=harm;run.HurtAltar(LabAltar?.Invoke(harm)??harm);'))
section('Effects.cs','    int Mitigate(','    void EndPhase(','')
section('Effects.cs','            if(Siege){\n                Wind','            if(eligible&&ok','''            if(Siege)m.harm+=Math.Max(0,beforeHP-Hero.HP);
            FinishDefense(asked,ok);
''')
change('Effects.cs',
    ('public int actual,','''public int starts,fees,frozen,cancel,rest,best,ready,filled,heal,wasted,releaseQ,events,prevented,standForce,unshakeForce,
            fullHit,fullChain,overflow,upgrade,fiveAwards,sixAwards,probeHeart,probeForce;
        public int actual,'''),
    ('Act.Live or Act.Burden=>4','Act.Live=>4'),('Act.Burden=>6','Act.Burden=>99'),
    ('w.links>=5&&!Loading','w.links>=5'),
    ('Act.Pillars=>v+1','Act.Pillars=>main?v+1:v==1?1:v==4?3:2'),
    ('case Act.Burden:w.carry=2;break;',''),('Act.Warning or Act.Burden or Act.Wall','Act.Warning or Act.Wall'),
    ('physical&&(w.carry>0||w.spiritDef>0)','physical&&w.spiritDef>0'),
    ('if(Loading)AddCharge(before-n);',''),('if(w.carry>0)w.carry--;','CountStack();'),
    ('if(eligible&&ok&&Hero.Alive','if(asked&&eligible&&ok&&Hero.Alive'))
section('Study.cs','    Act Choose(','    Skill Peer(','')
section('Study.cs','            if(asked&&def&&mode.StartsWith','            if(asked){\n                Initiative', '''            bool probe=asked&&w!=null&&reserved>0&&m.probe==0&&
                ((def&&mode.StartsWith("Def")&&Pending.Any(x=>x.Direct&&x.Damage>0))||(!def&&mode.StartsWith("Atk")));
            if(probe){
                m.probe=1;m.probeRound=Round;m.probeHP=hp;ok=mode.EndsWith("Right");
            }
            if(asked&&!def&&reserved>0&&mode.StartsWith("Farm")&&m.off<6)ok=false;
''')
change('Study.cs',
    ('||w.act==Act.Unshake&&Loading',''),('if(w!=null&&m.probe==1&&m.probeRound==Round&&def){','if(probe){m.probeHeart=heart;m.probeForce=stored;'),
    ('m.unused=stored;m.capF=MaxFaith;','if(w!=null)Cleanup();m.capF=MaxFaith;'))
section('Study.cs','    record Case','    static void Main',(here/'Cases.txt').read_text(encoding='utf-8-sig'))
change('Study.cs',

    ('int n=int.Parse(args[0]);','int n=int.Parse(args[0]);T.GapLimit=args.Length>2?int.Parse(args[2]):-1;'),
    ('hero,ceiling,seed,','hero,bb,sf,cost,cap,rate,upgradeCap,seed,'),
    ('c.hero,c.start,c.policy,c.cap);','c.hero,c.start,c.p.Name,30);t.rule=c.p;'),
    ('t.Run(seed,profile,c.tier,c.policy);','t.Run(seed,profile,c.tier,c.p.Name);var p=c.p;'),
    ('{c.policy},{c.tier},{c.hero},{c.cap},{i}', '{p.Name},{c.tier},{c.hero},{p.Force},{p.StandPct},{p.Cost},{p.Capacity},{p.Rate},{p.Upgrade},{i}'))
