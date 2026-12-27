"""Materialize the pinned campaign rules, JSON and offline-only instrumentation."""
import io,subprocess,zipfile
from pathlib import Path
here=Path(__file__).resolve().parent
repo=here.parents[2]
out=repo/'work/watchman-pass1'
base='Invisible Wars/Assets/'
scripts=base+'Scripts/'
rev='a13f3475'
def git(*args):
    return subprocess.check_output(['git','-c','safe.directory='+repo.as_posix(),*args],cwd=repo)
if out.exists() and not (out/'.watchman-lab').is_file():
    raise RuntimeError('Use a fresh work/watchman-pass1 directory')
out.mkdir(exist_ok=True,parents=True)
(out/'.watchman-lab').write_text(rev)
def write(path,s):
    dest=out/path
    dest.parent.mkdir(exist_ok=True,parents=True)
    dest.write_text(s,encoding='utf8')
def patch(a,b):
    global s
    if s.count(a)!=1:raise ValueError(a)
    s=s.replace(a,b)
paths=[scripts+'Rules',scripts+'Content',scripts+'Presentation/BoardPrototypeController.cs','planning/Psalmist/Pass2/Offline.cs']
paths+=[base+p for p in ['Content/Resources/','Resources/']]
# Explicit paths keep the archive small and exclude images and audio.
names=git('ls-tree','-r','--name-only',rev,'--',*paths).decode().splitlines()
names=[x for x in names if x.endswith('.cs') or (x.endswith('.json') and ('/Encounters/' in x or x.endswith(('/Brimstone.json','/Judgment/Ability.json'))) and 'RestScriptures' not in x)]
with zipfile.ZipFile(io.BytesIO(git('archive','--format=zip',rev,'--',*names))) as z:
    for path in names:
        s=z.read(path).decode('utf-8-sig').replace('\r\n','\n')
        name=Path(path).name
        if path.endswith('.json'):
            write(path,s)
            continue
        if name=='BoardPrototypeController.cs':
            loadouts=s[s.index('sower\n                ? new TriviaBattle(true, enemyHealth'):s.index(': new TriviaBattle(false, enemyHealth, warriorHealth, warriorFaith, occupation,\n                    level, encounter.Special')].strip()
            continue
        if name=='HeroOccupation.cs':
            patch('ProdigalSon, Psalmist }','ProdigalSon, Psalmist, Watchman }')
            patch('HeroOccupation.FutureWarrior => 18,','HeroOccupation.Watchman => 17, HeroOccupation.FutureWarrior => 18,')
            patch('HeroOccupation.Archaeologist => 3,','HeroOccupation.Watchman or HeroOccupation.Archaeologist => 3,')
            patch('HeroOccupation.Archaeologist => 2,','HeroOccupation.Watchman or HeroOccupation.Archaeologist => 2,')
            patch('HeroOccupation.Psalmist => 0,','HeroOccupation.Watchman or HeroOccupation.Psalmist => 0,')
        if name=='TacticalActions.cs':
            patch('if(performance==null&&!team&&s is','if(w==null&&performance==null&&!team&&s is')
            patch('var affected=Affected(s).ToArray();','var affected=w==null?Affected(s).ToArray():LabTargets();')
            patch('if(!SpearAction&&!TruthStrike(s)&&x.Evade', '''if(w!=null)n=LabDamage(x,v,strike,weapon);
                    if(!SpearAction&&!TruthStrike(s)&&x.Evade''')
            patch('if(landed&&x.Alive)','''if(w!=null&&landed)LabLanded(x,v);
                    if(landed&&x.Alive)''')
            patch('n=Shelter(n);','n=Shelter(n); if(w!=null)n=Mitigate(x,n,correct);')
            patch('if(t==Hero&&landed>0&&x.Card.IsPickpocket','''if(w!=null&&t==Hero)AfterHit(x,landed,correct);
                if(t==Hero&&landed>0&&x.Card.IsPickpocket''')
            patch('if(!PlaySong(s,v,correct))Offense(s,v,correct);','if(w!=null)LabOffense(v,correct);else if(!PlaySong(s,v,correct))Offense(s,v,correct);')
        if name=='AltarSiege.cs':
            patch('run.HurtAltar(harm);','run.HurtAltar(LabAltar?.Invoke(harm)??harm);')
            patch('private string ResolveSwarm','internal Func<int,int> LabAltar,LabBody;\n        private string ResolveSwarm')
            patch('if (!BlessingDimmed) Faith = Math.Min(MaxFaith, Faith + 1);','if(!BlessingDimmed&&Faith<MaxFaith){Faith++;LabBless++;}')
            patch('private void FrogRound()', 'internal int LabBless;\n        private void FrogRound()')
        if name=='TabletopCombat.cs':
            patch('int protectable = raw -','if(LabBody!=null)raw=LabBody(raw);\n                int protectable = raw -')
        write(name,s)
write('Study.cs',(here/'Study.cs').read_text(encoding='utf-8-sig').replace('BOSS_LOADOUT',loadouts))
write('Effects.cs',(here/'Effects.cs').read_text(encoding='utf-8-sig'))
write('NuGet.Config','<configuration><packageSources><clear/></packageSources></configuration>')
write('Study.csproj','''<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup>
<TargetFramework>net9.0</TargetFramework><OutputType>Exe</OutputType>
<NoWarn>CS0649;CS0169;CS0414;CS0067</NoWarn><NuGetAudit>false</NuGetAudit>
</PropertyGroup></Project>''')
print(rev,len(names),'snapshot files',out)
