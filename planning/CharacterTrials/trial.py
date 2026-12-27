"""Optional offline level starts. Run from the repository root. No campaign or Unity data is written."""
import argparse, csv, io, subprocess, statistics
from pathlib import Path
here=Path(__file__).resolve().parent
out=here.parents[1]/'work/campaign-level-trials'
dll=out/'bin/Release/net9.0/Study.dll'
heroes='FutureWarrior ProdigalSon Archaeologist Minister BibleScholar Psalmist Watchman'.split()
scenes='Stronger Lieutenant SubBoss Boss Supported Extended'.split()
def build():
    base=here.parent/'Watchman/Pass4/prepare.py'
    env={'__file__':str(base)}
    exec(compile(base.read_text(encoding='utf-8-sig').replace('watchman-pass4','campaign-level-trials'),str(base),'exec'),env)
    assert env['out']==out
    change=env['change']
    # Only the snapshot study under work is adapted. Use original tactical rank and attack limits.
    change('Study.cs',
        ('bool siege=scene=="Siege",boss=scene is "Boss" or "Host";',
         '''bool siege=false,boss=scene is "Boss" or "Host" or "Extended";
        if(boss)board=B.Wilderness;'''),
        ('int el=BoardEncounters.LevelForRoll(board,r.Next(100)),bossLevel=(int)board+5;',
         'int el=Math.Min(15,l+1),bossLevel=el;'),
        ('int f=start switch{"Equal"=>l==1?1:l+2,"Zero" or "Worn"=>0,_=>l+4};',
         '''int f=h==H.Watchman?l+4:h==H.Psalmist?6:HeroOccupations.MaxFaith(h,l);
        if(start is "Zero" or "Worn")f=0;
        if(start=="Full")f=HeroOccupations.MaxFaith(h,l);'''),
        ('int weapon=l switch{<=2=>0,<=4=>1,<=6=>2,7=>1,<=9=>2,10=>3,_=>4};',
         'int weapon=l switch{<=2=>0,<=4=>1,<=9=>2,<=12=>3,_=>4};'),
        ('int armor=l switch{<=2=>0,<=6=>1,<=8=>2,9=>3,_=>4};',
         'int armor=weapon;'),
        ('"Boss"=>new[]{new T.Spec','"Boss" or "Extended"=>new[]{new T.Spec'),
        ('int enemyHealth=(new[]{24,26,34,36,37,18,54})[(int)board]+(board is B.Genesis or B.Moses or B.Wilderness?0:r.Next(1,7));',
         'int enemyHealth=(scene=="Extended"?108:72);'))
    change('Psalmist.cs',('z.NextBand=Round+4;', 'm.actual++;z.NextBand=Round+4;'))
    file=out/'Study.cs'
    s=file.read_text(encoding='utf8')
    s=s[:s.index('        if(scene=="Host")')]+s[s.index('        TriviaBattle card=null;'):]
    s=s[:s.index('    record Case')]+(here/'Driver.txt').read_text(encoding='utf-8-sig')
    file.write_text(s,encoding='utf8')
    subprocess.run(['dotnet','build','Study.csproj','-c','Release','--nologo','-v:q'],cwd=out,check=True)

def execute(*args):
    return subprocess.check_output(['dotnet',str(dll),*map(str,args)],cwd=out,text=True,encoding='utf8')
def report():
    rows=list(csv.DictReader(io.StringIO(execute('matrix'))))
    assert len(rows)==len(heroes)*15+3*len(scenes)*(len(heroes)+1)*64+3*len(scenes)*64
    tests=rows[:len(heroes)*15]
    assert {(x['hero'],int(x['level'])) for x in tests}=={(h,l) for h in heroes for l in range(1,16)}
    for x in rows:
        l=int(x['level'])
        assert int(x['hp'])==int(x['maxHP']) and int(x['startF'])<=int(x['maxF'])
        assert int(x['armor'])==int(x['weapon'])==sum(l>i for i in (2,4,9,12))
        assert int(x['durability'])==[10,15,20,26,32][int(x['armor'])]
        if x['hero']=='Watchman':
            assert int(x['hp'])==3*l+14 and int(x['startF'])==l+4
            assert int(x['maxF'])==8+((l-1)*22+7)//14
            if l<13:assert x['activation']==x['release']=='0'
            if l<15:assert x['spirit']=='0'
    with (here/'Starts.csv').open('w',newline='') as f:
        w=csv.DictWriter(f,fieldnames=list(tests[0])[:14],extrasaction='ignore',lineterminator='\n')
        w.writeheader();w.writerows(tests)
    groups={}
    for x in rows[len(tests):]:
        k=tuple(x[j] for j in ['hero','level','scenario','policy'])
        groups.setdefault(k,[]).append(x)
    header='hero level scenario policy n wins limit meanQ medianQ meanWinQ activation releases HPperStart HPperRelease spirit completedSpirit unshakeable call interrupt killRefund breath rockBand servants revived'.split()
    totals=[]
    for k,v in groups.items():
        assert len(v)==64 and len(set(x['seed'] for x in v))==64
        def total(field):return sum(int(x[field]) for x in v)
        won=[int(x['questions']) for x in v if int(x['win'])]
        q=[int(x['questions']) for x in v]
        totals.append([*k,len(v),len(won),total('limit'),round(statistics.mean(q),2),statistics.median(q),round(statistics.mean(won),2) if won else '',total('activation'),total('release'),round(total('heal')/len(v),2),round(total('heal')/total('release'),2) if total('release') else '',total('spirit'),total('completedSpirit'),*[total(i) for i in header[15:]]])
    with (here/'Projected.csv').open('w',newline='') as f:
        w=csv.writer(f,lineterminator='\n')
        w.writerow(header);w.writerows(totals)
    print('Verified',len(tests),'independent starts.',len(rows)-len(tests),'projection trials.',sum(t[6] for t in totals),'unfinished.')
    for t in totals:
        if t[0]=='Watchman' and t[1]=='15':print(*t)
def main():
    parser=argparse.ArgumentParser(description=__doc__)
    sub=parser.add_subparsers(dest='command',required=True)
    start=sub.add_parser('start')
    start.add_argument('hero',choices=heroes)
    start.add_argument('level',type=int,choices=range(1,16))
    start.add_argument('--scene',choices=scenes,default='Stronger')
    start.add_argument('--entry',choices=['Fresh','Wounded','Full','Zero','Worn'],default='Fresh')
    start.add_argument('--seed',type=int,default=101)
    start.add_argument('--policy',choices=['auto','off','save','call'],default='auto')
    start.add_argument('--accuracy',choices=['Low','Regular','Experienced'],default='Regular')
    sub.add_parser('matrix')
    sub.add_parser('build')
    a=parser.parse_args()
    if a.command=='start':
        if not 1<=a.seed<=10000000:parser.error('Use seed 1 to 10000000.')
        if a.policy!='auto' and a.hero!='Watchman':parser.error('Only Watchman supports off, save and call.')
        if a.policy=='call' and a.level<14:parser.error('Greater Call tests start at 14.')
        if a.policy=='save' and a.level!=15:parser.error('Spirit saving is a level 15 test.')
    if a.command!='start' or not dll.exists():build()
    if a.command=='matrix':report()
    if a.command=='start':
        print(execute(a.hero,a.level,a.scene,a.entry,a.seed,a.policy,['Low','Regular','Experienced'].index(a.accuracy)),end='')
if __name__=='__main__':main()
