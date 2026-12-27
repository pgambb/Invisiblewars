"""Build an offline experiment with the Release 98 rules. No writes to the project."""
from pathlib import Path
import subprocess
here=Path(__file__).resolve().parent
repo=here.parents[2]
out=repo/'work/psalmist-pass2'
out.mkdir(parents=True,exist_ok=True)
source='Invisible Wars/Assets/Scripts'
def read(key):
    return subprocess.check_output(['git','-c','safe.directory='+repo.as_posix(),'show','c0674b7b:'+source+'/'+key],cwd=repo).decode('utf-8-sig')
for part in ['Rules','Content']:
    paths=subprocess.check_output(['git','-c','safe.directory='+repo.as_posix(),'ls-tree','-r','--name-only','c0674b7b','--',source+'/'+part],cwd=repo,text=True).splitlines()
    for path in paths:
        if not path.endswith('.cs'):continue
        name=Path(path).name
        dest=out/name
        if dest.exists() and not name in ['TacticalActions.cs','TacticalEncounter.cs','TriviaBattle.cs']:continue
        s=read(part+'/'+name)
        if name=='TriviaBattle.cs':
            # The generic proxy has no legacy action slots.
            old=': CanAffordAction(1) || CanAffordAction(2) || CanAffordAction(3) ?'
            assert s.count(old)==1
            s=s.replace(old,': (int)Occupation==5 ? BattleTurn.AttackQuestion '+old)
        if name=='TacticalActions.cs':
            # Hooks only in the disposable copy. Originals stay unmodified.
            for old,new in [
                ('Offense(s,v,correct);','if(!CastTest(v,correct)) Offense(s,v,correct);'),
                ('if(s==Skill.Team&&angel','if(lab!=null && s==Skill.Attack && n>0)n+=lab.basicBonus;\n                    if(s==Skill.Team&&angel'),
                ('n-=AbsorbArmor(n,ChestResistance.None);','n=TestShield(n); n-=AbsorbArmor(n,ChestResistance.None);'),
                ('if(t==Hero)\n                {\n                    if(Book!=null)', 'if(t==Hero)\n                {\n                    blocked+=Math.Max(0,x.Damage-n);\n                    if(Book!=null)'),
                ('x.Done=true;x.Fear-=x.Cost;', 'if(x.Cost>0||x.Plan==Move.Prepare) spiritual++; x.Done=true;x.Fear-=x.Cost;')]:
                assert s.count(old)==1,old
                s=s.replace(old,new)
        if name=='TacticalEncounter.cs':
            old='int saved = Armor.Absorb(damage, type, ArmorPercent);'
            assert old in s
            s=s.replace(old,old+' armorSaved+=saved;')
        dest.write_text(s,encoding='utf8')
(out/'NuGet.Config').write_text('<configuration><packageSources><clear/></packageSources></configuration>')
(out/'Test.csproj').write_text("""<Project Sdk="Microsoft.NET.Sdk">
<PropertyGroup><TargetFramework>net9.0</TargetFramework><OutputType>Exe</OutputType>
<NoWarn>CS0649;CS0169;CS0414;CS0067</NoWarn><NuGetAudit>false</NuGetAudit></PropertyGroup>
<ItemGroup><Compile Include="../../planning/Psalmist/Pass2/*.cs" /></ItemGroup></Project>""")
