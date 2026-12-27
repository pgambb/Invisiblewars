"""Summarize fixed paired battle draws. Python standard library only."""
from pathlib import Path
import csv,sys
from collections import defaultdict
base=Path(__file__).resolve().parent
data=base.parents[2]/'work/psalmist-pass2/trials.csv'
profiles=['learning','regular','expert']
def div(a,b):
    return round(a/b,3) if b else ''
class Stats:
    def __init__(self):
        self.n=0
        self.x=[0]*38
    def add(self,v):
        self.n+=1
        self.x=[x+y for x,y in zip(self.x,v)]
    def row(self):
        n=self.n
        (win,stalled,r,q,hp,fp,heal,prevent,armor,duration,casts,through,band,fin,ready,ult,early,
         locks,rest,spirit,initial,off,attempts,pool,opened,expired,life,wonr,wonq,bandOnce,finOnce,
         lockOnce,spell,open1,openThru,winHP,winFP,fast)=self.x
        return [n,win,stalled,div(100*win,n),div(wonr,win),div(wonq,win),div(hp,n),div(fp,n),div(heal,n),
            div(prevent,n),div(armor,n),div(pool,n),div(duration,casts),div(100*bandOnce,n),div(band,n),
            div(100*finOnce,n),div(fin,n),div(100*ready,n),div(100*ult,n),div(100*early,n),
            div(100*lockOnce,n),div(100*band,locks),div(rest,n),div(spirit,n),div(initial,n),
            div(100*openThru,open1),open1,div(100*through,spell),div(life,spell),div(100*expired,spell),
            div(winHP,win),div(winFP,win),div(100*fast,n),div(r,n),div(q,n),div(attempts,n)]
names='trials wins timeout winPct winRounds winQuestions endHP endFaith healing prevented armorSaved songAndBarrierSaved roundsPerCast bandPct bandsPerFight finalePct finalesPerFight ultimateReadyPct ultimateTriedPct earlyDeathPct disabledPct bandPerApplicationPct restorationAttempts specialActions startFaith firstSongHeldPct openingCasts firstCastHeldPct firstDuration firstExpiredPct winHP winFaith winByR2Pct allRounds allQuestions finaleAttempts'.split()
cells=defaultdict(Stats)
roll=defaultdict(Stats)
peers={'BibleScholar','Minister','FutureWarrior','Archaeologist','ProdigalSon'}
count=0
with data.open() as src:
    reader=csv.reader(src)
    header=next(reader)
    for fields in reader:
        l,s,p,k,i,seed=fields[:6]
        l=int(l);p=profiles[int(p)]
        vals=list(map(int,fields[6:]))
        assert len(vals)==27
        w,stall,r,q,h,f=vals[:6]
        vals+=[r*w,q*w,int(vals[12]>0),int(vals[13]>0),int(vals[17]>0),int(vals[10]>0),
               int(vals[24]==1),int(vals[24]==1 and vals[11]>0),w*h,w*f,int(w and r<=2)]
        cells[l,s,p,k,i].add(vals)
        roll['fixture',l,s,p,k].add(vals)
        if k in peers or k.startswith('P') and k[1].isdigit() or k.startswith(('Silence','Stun')):
            if s in ('One','Four','Boss','Host','Route'):
                roll['common',0,'pool',p,k].add(vals)
        elif s in ('One','Four','Boss','Host','Route'):
            roll['common',0,'pool',p,k].add(vals)
        if s in ('Boss','Host') and l>=3:
            roll['above1',0,s,p,k].add(vals)
        if s in ('Boss','Host','Four','Route'):
            roll['byScene',0,s,p,k].add(vals)
        if s in ('Route','Host'):
            roll['byOrder',0,s+i,p,k].add(vals)
        if s in ('One','Two') and l==1:
            roll['genesis',1,'opening',p,k].add(vals)
        if s in ('One','Two','Three','Four','Mixed','Lt','Sub','Boss','Host','Route'):
            roll['all',0,'pool',p,k].add(vals)
        count+=1
def write(filename,columns,groups):
    with (base/filename).open('w',newline='') as f:
        out=csv.writer(f,lineterminator='\n');out.writerow(columns+names)
        for key,stat in sorted(groups.items()):
            row=stat.row()
            if key[columns.index('strategy')] in peers:
                for field in ['earlyDeathPct','healing','ultimateReadyPct','ultimateTriedPct','bandPct','finalePct']:
                    row[names.index(field)]=''
            assert len(row)==len(names)
            out.writerow(list(key)+row)
write('by_initiative.csv',['level','scene','profile','strategy','first'],cells)
write('results.csv',['group','level','scene','profile','strategy'],roll)
ns={o.n for key,o in roll.items() if key[0]=='fixture'}
print(count,ns,'battles per cell',sum(x.x[1] for x in cells.values()),'unresolved')
assert ns=={128} and count==789888 and all(k[:-1]+('H',) in cells and k[:-1]+('E',) in cells for k in cells)
