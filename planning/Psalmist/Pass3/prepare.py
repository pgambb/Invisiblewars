"""Isolated Release 98 tests. Reuse the Pass 2 shim and keep all injection in work/."""
from pathlib import Path
here=Path(__file__).resolve().parent
base=here.parent/'Pass2'
build=(base/'build.py').read_text(encoding='utf8')
build=build.replace('psalmist-pass2','psalmist-pass3').replace('Pass2/*.cs','Pass2/Offline.cs')
env={'__file__':__file__}
exec(compile(build,'Pass2/build.py','exec'),env)
out=env['out']
s=(base/'Sim.cs').read_text(encoding='utf8')
def edit(a,b):
    global s
    assert s.count(a)==1,a
    s=s.replace(a,b)
def section(a,b,v):
    edit(s[s.index(a):s.index(b,s.index(a)):],v)
edit('int missing)=>Math.Min(Math.Min((damage*percent+99)/100,',
     'int missing,int flat=0)=>Math.Min(Math.Min((damage*percent+99)/100+(damage>0?flat:0),')
edit('variant==2?', 'variant>=2?')
edit('Rate(z.variant,v),Hero.Max,Hero.Max-Hero.HP','Rate(z.variant,v),Hero.Max,Hero.Max-Hero.HP,z.variant==3?Math.Max(0,v-2):0')
edit('var z=lab;z.remain=2;', '''Check(Heal(0,60,39,4,2)==0&&Heal(12,60,39,12,2)==10&&Heal(8,50,39,10,1)==5);
        Check(Heal(12,60,13,12,2)==5&&Heal(2,50,13,1,1)==1);
        var z=lab;z.remain=2;''')
edit('internal Lab lab;', '''internal Lab lab;
    internal int crossed,lethal,stoneDamage,stoneSaved,stoneBonus,attacks,castAtCross;
    internal bool emergency;
    void LowLife(Unit source,int dealt){
        var z=lab;
        if(z==null||Level<4||dealt<=0||crossed>0||4*(Hero.HP+dealt)<Hero.Max||4*Hero.HP>=Hero.Max)return;
        if(!Hero.Alive){lethal=1;return;}
        crossed=1;castAtCross=z.remain>0?1:0;
        if(!emergency||Round<z.nextBand||z.stone.Next(100)>=Math.Min(95,60+3*Level))return;
        z.band++;z.nextBand=Round+4;
        int baseD=Math.Min(5,2+Level/4);
        int old=source.HP;
        stoneDamage=Pulse(baseD,source,Level>=14?2:0);
        stoneBonus=Math.Max(0,old-source.HP-baseD);
        z.barrier=Level>=14?4:2;
    }''')
edit('lab.saved+=take+extra;', 'stoneSaved+=extra;lab.saved+=take+extra;')
edit('                    z.barrier=0;','                    if(!emergency||z.nextBand!=Round+4)z.barrier=0;')
edit('if(!skipped)Resolve(action,v,ok);','''int prior=Questions;
            if(!skipped)Resolve(action,v,ok);
            if(Questions-prior!=(asked?1:0))throw new Exception("question count");
            if(asked&&!def)attacks++;''')
edit('levels={1,3,5,7,10,12,15}', 'levels=Enumerable.Range(1,15).ToArray()')
section('        B board=l switch','        var r=new Random', '''        B board=l switch{<=3=>B.Genesis,4=>B.Noah,<=6=>B.Abraham,7=>B.Jacob,8=>B.Joseph,9=>B.Moses,_=>B.Wilderness};
''')
edit('9 when l>=12=>new[]{new T.Spec(E.Warrior,8,0,T.Role.Brute),new T.Spec(E.Warrior,8,0,T.Role.Guardian)},',
'''9 when l>=10=>new[]{new T.Spec(E.Warrior,4,2,T.Role.Brute),new T.Spec(E.Warrior,4,1,T.Role.Guardian)},
            9 when l==9=>new[]{new T.Spec(E.ArmedInfiltrator,7)},''')
section('        int tier=scene switch','        var t=new T', '''        int tier=scene==9&&l>=10?0:group.Length-1;
        int weapon=l switch{<=2=>0,<=4=>1,<=6=>2,7=>1,<=9=>2,10=>3,_=>4};
        int armor=l switch{<=2=>0,<=6=>1,<=8=>2,9=>3,_=>4};
''')
edit('if(scene==9&&l>=12)foreach(var u in t.Foes)u.HP=u.Max=14;',
     'if(scene==9&&l>=9)foreach(var u in t.Foes)u.HP=u.Max=l==9?26:14;')
section('        yield return new("Judgment"', '    static void Main', '''        yield return new("Judgment","Judgment");
        yield return new("Refuge","Refuge");
        yield return new("Switch","Switch");
        for(int h=0;h<5;h++)yield return new(((H)h).ToString(),"Peer",hero:h);
        if(l==1)foreach(var a in new[]{"Judgment","Refuge"})yield return new("Opening"+a,a,resources:1);
        if(l>=4)foreach(var a in new[]{"Judgment","Refuge","Switch"}) {
            yield return new("Stone"+a,a);
            yield return new("Worn"+a,a,worn:true);
            yield return new("WornStone"+a,a,worn:true);
        }
        if(l>=2)for(int v=1;v<=4;v++)for(int alt=2;alt<=3;alt++)
            yield return new($"P{alt}T{v}","Restore",alt,v);
    }
''')
edit('firstLife");','firstLife,maxhp,startArmor,endArmor,cross,lethal,damage,barrier,bonus,active,attacks");')
edit('{z?.firstLife??0}");','{z?.firstLife??0},{t.Hero.Max},{initialArmor},{t.Armor.MaxHP-t.Armor.wear},{t.crossed},{t.lethal},{t.stoneDamage},{t.stoneSaved},{t.stoneBonus},{t.castAtCross},{t.attacks}");')
edit('from scene in Enumerable.Range(0,fixtures.Length)', 'from scene in new[]{8,9} where scene==9||l>=3')
section('                var t=Make(l,scene,seed,','                if(z!=null){z.variant', '''                int start=k.resources==1?6:Math.Min(l+5,Enum.GetValues<H>().Min(h=>HeroOccupations.MaxFaith(h,l)));
                var t=Make(l,scene,seed,(H)k.hero,start);
                string first=t.Defense?"E":"H";
                var z=t.lab;
                int initial=t.Faith;
                if(initial!=start||t.Hero.HP!=t.Hero.Max)throw new Exception("resources "+k.label+l);
                if(k.worn){
                    t.Hero.HP=(t.Hero.Max+1)/2;
                    t.Armor.wear=t.Armor.MaxHP*3/4;
                }
                int initialArmor=t.Armor.MaxHP-t.Armor.wear;
                t.emergency=k.label.Contains("Stone");
''')
edit('public sealed partial class TriviaBattle {','public sealed partial class TriviaBattle {\n    internal void SetLabFlags(){Playtest=Tabletop=true;}')
# Reuse the presenter's fixed loadouts and enable the actual paired-captor coordination.
controller=env['read']('Presentation/BoardPrototypeController.cs')
moves=controller[controller.index('sower\n                ? new TriviaBattle(true, enemyHealth'):controller.index(': new TriviaBattle(false, enemyHealth, warriorHealth, warriorFaith, occupation,\n                    level, encounter.Special')].strip()
edit('        var t=new T(h,l,board,group,tier,seed,new T.Balance(),world:23,weapon:weapon,armor:armor,','''        TriviaBattle card=null;
        int full=(int)h==5?11+2*(l-1):HeroOccupations.MaxHealth(h,l);
        if(scene==8){
            var chapter=board;
            bool isBoss=true,sower=chapter==B.Jacob,falseWitness=chapter==B.Abraham,cinderHerald=chapter==B.Noah,griefBearer=chapter==B.Joseph;
            int enemyHealth=(new[]{24,26,34,36,37,18,54})[(int)board]+(board is B.Genesis or B.Moses or B.Wilderness?0:r.Next(1,7));
            int warriorHealth=full,warriorFaith=start;
            var occupation=h;
            card='''+moves+''' : throw new Exception();
            card.ConfigureFearRank(TriviaBattle.FearRank.ChapterBoss,board==B.Wilderness?FearSpecial.WaterWave:FearSpecial.None,true);
            card.HasEmberMantle=cinderHerald;
            if(board==B.Moses)group[0].HostOverride=T.Host.Possessed;
        }
        else if(scene==9 && l>=9){
            bool twins=l>=10;
            card=twins?new TriviaBattle(false,28,full,start,h,4,FearSpecial.PincerStrike,FearSpecial.CoveringGuard)
                :new TriviaBattle(false,26,full,start,h,7,FearSpecial.ShieldParry,FearSpecial.SplinteringBlow);
            card.ConfigureFearRank(twins?TriviaBattle.FearRank.SubBoss:TriviaBattle.FearRank.Minion);
            card.TwinCaptors=twins;
        }
        if(card!=null){
            card.AssignFearMoves(group[0].Type,board,seed);
            card.SetLabFlags();
            card.ConfigureHero(l,0,false,0);
        }
        var t=new T(h,l,board,group,tier,seed,new T.Balance(),faith:start,world:23,weapon:weapon,armor:armor,campaignBoss:card,''')
section('        if(scene==7||scene==8){','        if((int)h==5){','''        if(scene==8)t.Focus.Max=t.Focus.HP=(card.EnemyHealth*80+50)/100;
        if(scene==9&&l>=10 && (!t.TwinCaptors||t.Foes.Any(u=>u.HP!=14)))throw new Exception("captors");
''')
(out/'Sim.cs').write_text(s,encoding='utf8')
actions=out/'TacticalActions.cs'
s=actions.read_text(encoding='utf8')
edit('x.HP-=dealt;', 'x.HP-=dealt;\n                if(x==Hero&&a?.Data!=null)LowLife(a,dealt);')
actions.write_text(s,encoding='utf8')
