from collections import Counter,defaultdict,namedtuple
from pathlib import Path
from statistics import mean,median
import csv
here=Path(__file__).resolve().parent
data=defaultdict(list)
fields='seed win limit q hp faith wear starts affordable firstReserve missing contacts preventable eligibleDamage oneReady twoReady ready wind heal filled blocked bank lossHP discharged cancel reactivated cyclesAtLimit lockedReturn defF spend earn probe probeHP probeRound probeHeart afterHP standDamage rest noHP frozen heartTurns goodDef'.split()
R=namedtuple('R',fields+['foe'])
with (here.parents[2]/'work/watchman-pass4/focused.csv').open() as f:
    r=csv.reader(f)
    header=next(r)
    ids=[header.index(i) for i in fields]
    for a in r:
        key=(a[1],a[3],a[4],int(a[9]),int(a[2]),int(a[0]))
        x=R(*(int(a[i]) for i in ids),a[14])
        assert len(data[key])==x.seed and 0<=x.heal<=[14,14,15][key[-1]-13]
        assert x.wind==(x.heal>0) and x.wind<=x.ready and x.lossHP<=x.bank
        data[key].append(x)
assert len(data)==1161 and all(len(v)==192 for v in data.values())
with (here.parent/'Pass3/cells.csv').open() as f:
    legacy=0
    for a in csv.DictReader(f):
        if (a['level'] in ('13','14','15') and a['scene'] in ('Boss','Host') and a['policy']=='Mixed' and
            a['start']=='Wounded' and a['cost']=='8' and a['cap']=='25' and a['rate']=='50'):
            rows=data[a['scene'],'Wounded','Legacy',8,int(a['profile']),int(a['level'])]
            for k in ['win','q','wind','heal','ready','starts','discharged','spend','earn']:
                assert int(a[k])==sum(getattr(x,k) for x in rows),(k,a['level'])
            legacy+=1
assert legacy==18
levels=[13,14,15]
scenes=['One','Four','Route','Boss','Host']
def pick(s='Boss',e='Wounded',p='Mixed',c=6,r=1,l=levels):
    return [x for lv in (l if isinstance(l,list) else [l]) for x in data[s,e,p,c,r,lv]]
def avg(v,k):
    return sum(getattr(x,k) for x in v)/len(v)
def pct(v,k):
    return f'{avg(v,k):.1%}'
def fmt(x):return f'{x:.2f}'
def number(v,k):return sum(getattr(x,k) for x in v)
def metrics(v):
    hits=[x.heal for x in v if x.wind]
    wins=[x.q for x in v if x.win]
    return [len(v),pct(v,'affordable'),f'{mean(x.starts>0 for x in v):.1%}',pct(v,'wind'),fmt(mean(hits)) if hits else '—',f'{median(hits):g}' if hits else '—',fmt(avg(v,'heal')),pct(v,'filled'),fmt(avg(v,'lossHP')),pct(v,'win'),fmt(avg(v,'q')),fmt(mean(wins)) if wins else '—',f'{median(wins):g}' if wins else '—']
def funnel(v):
    return [len(v),number(v,'missing'),sum(x.firstReserve==1 for x in v),fmt(avg(v,'contacts')),fmt(avg(v,'eligibleDamage')),fmt(avg(v,'preventable')),number(v,'oneReady'),number(v,'twoReady'),number(v,'ready'),number(v,'wind'),sum(x.blocked>0 for x in v),fmt(avg(v,'discharged')/100)]
lines=['# Second Wind · focused comparison','','[Specification](../Watchman.md) · [Interpretation and methods](Review.md) · [All cells](cells.csv) · [Matched pairs](pairs.csv)','',
'Hard questions throughout. Regular accuracy unless labelled. All rates use starts. Heal mean and median use releases only. HP/start includes zeroes. Lost HP means estimated additional enemy HP damage forgone on landed primaries during reservation. Q uses every start. Win Q and median use victories. Off disables the ability, so its availability fields are inapplicable. Legacy is the original 8 with the earlier counter cap and no deposit limit. Other prices use the approved rules. Threshold is a diagnostic 2 HP release floor.','']
def table(name,columns,rows):
    lines.extend(['## '+name,'','| Case | '+' | '.join(columns)+' |','|---|'+'---:|'*len(columns)])
    for label,vals in rows:lines.append('| '+label+' | '+' | '.join(map(str,vals))+' |')
    lines.append('')
cols='Starts Affordable Activated Released Mean Median HP/start Full Lost_HP Win Q Win_Q Median_Q'.split()
fc='Starts Wounded_at_choice First_choice_reserve Threat_phases Incoming Prevented ≥1 ≥2 Ready Released Blocked Chain_spent'.split()
for e in ['Wounded','Fresh','Zero']:
    rows=[]
    for s in scenes:
        for c in [0,8,6]:
            m=metrics(pick(s,e,c=c))
            if c==0:m[1:9]=['—']*8
            rows.append((s+' '+str(c or 'off'),m))
    table(e+' · levels 13–15 · mixed',cols,rows)
for s in ['Boss','Host']:
    cases=[('Legacy',8),('Mixed',8),('Mixed',6),('Late',6),('Wait',6),('DodgeMixed',6),('Threshold',6)]
    table(s+' · wounded · strategy',cols,[(p+' '+str(c),metrics(pick(s,p=p,c=c))) for p,c in cases])
    table(s+' · wounded · where charge stops',fc,[(p+' '+str(c),funnel(pick(s,p=p,c=c))) for p,c in cases])
    table(s+' · wounded · level 15',cols,[(f'{a} {c}',metrics(pick(s,c=c,r=r,l=15))) for r,a in enumerate(['Low','Regular','Experienced']) for c in [8,6]])
table('Level 13 · fresh · six reserved · conditional campaign exposures',cols,[(s,metrics(pick(s,e='Fresh',l=13))) for s in scenes])
def paired(a,b):
    v=list(zip(a,b,strict=True))
    assert all(x.seed==y.seed and x.foe==y.foe for x,y in v)
    w=[(x,y) for x,y in v if x.win and y.win]
    z=Counter(n=len(v),both=len(w))
    for x,y in v:
        z['rescued']+=x.win>y.win;z['lost']+=x.win<y.win
        z['immediateHP']+=x.afterHP>y.afterHP;z['immediateCharge']+=x.probeHeart>y.probeHeart
    for x,y in w:
        z['hpUp']+=x.hp>y.hp;z['faithUp']+=x.faith>y.faith
        z['bothUp']+=x.hp>y.hp and x.faith>y.faith
        z['strict']+=x.hp>y.hp and x.faith>y.faith and x.q<=y.q and x.wear<=y.wear
        for k in ['hp','faith','q','wear','heal','defF','earn','spend']:z[k]+=getattr(x,k)-getattr(y,k)
    return z
pairs={}
for s in scenes:
    for r in range(3):
        for c in [6,0]:
            if not c and s not in ['One','Four']:continue
            for p,ref in [('FarmDodge','WaitDodge'),('StallDodge','WaitDodge'),('Farm','WaitBlock'),('AtkMiss','AtkRight'),('DefMiss','DefRight'),('Mixed','Mixed')]:
                if not c and p not in ['FarmDodge','StallDodge']:continue
                a=pick(s,p=p,r=r,c=c);b=pick(s,p=ref,r=r,c=0 if p=='Mixed' else c)
                if p.endswith('Miss'):
                    assert all((x.probe,x.probeHP,x.probeRound)==(y.probe,y.probeHP,y.probeRound) for x,y in zip(a,b))
                    a=[x for x in a if x.probe];b=[x for x in b if x.probe]
                pairs[s,r,c,p,'all']=paired(a,b)
                if s=='One':
                    for foe in set(x.foe for x in a):
                        pairs[s,r,c,p,foe]=paired([x for x in a if x.foe==foe],[x for x in b if x.foe==foe])
def pairvals(z):
    return [z[k] for k in 'n rescued lost both hpUp faithUp bothUp strict'.split()]+[f'{z[k]/z["both"]:+.2f}' if z['both'] else '—' for k in ['hp','faith','q','wear','heal']]
pc='Pairs Rescued Lost Both_won HP_up F_up Both_up Strict ΔHP ΔF ΔQ ΔWear ΔHeal'.split()
lines.extend(['Paired counts compare the named tactic to its control. Deltas and advantage counts use common wins only. Both up requires strictly more HP and more Faith. Strict also requires no extra questions or wear. Rescued and Lost use all matched starts.',''])
table('Six versus off · wounded · regular',pc,[(s,pairvals(pairs[s,1,6,'Mixed','all'])) for s in scenes])
for r,profile in enumerate(['Low','Regular','Experienced']):
    table(profile+' · wounded · incorrect answers and delays',pc,[(s+' '+p,pairvals(pairs[s,r,6,p,'all'])) for s in scenes for p in ['AtkMiss','DefMiss','Farm','FarmDodge','StallDodge']])
table('Experienced · lone enemies · six forced attack misses with Dodge, then Warning with Dodge',pc,[(f'{foe} {p} {c}',pairvals(pairs['One',2,c,p,foe])) for foe in sorted(set(x.foe for x in pick('One'))) for p in ['FarmDodge','StallDodge'] for c in [0,6]])
def write(name,header,items):
    with (here/name).open('w',newline='') as f:
        w=csv.writer(f,lineterminator='\n');w.writerow(header);w.writerows(items)
keys='n rescued lost both hpUp faithUp bothUp strict immediateHP immediateCharge hp faith q wear heal defF earn spend'.split()
write('pairs.csv','scene profile cost tactic enemy'.split()+keys,[list(k)+[v[j] for j in keys] for k,v in sorted(pairs.items())])
write('cells.csv','scene start tactic cost profile level n activated'.split()+fields[1:]+['heals','winQuestions'],[list(k)+[len(v),sum(x.starts>0 for x in v)]+[number(v,f) for f in fields[1:]]+[' '.join(f'{a}:{b}' for a,b in sorted(Counter(u).items())) for u in ([x.heal for x in v if x.wind],[x.q for x in v if x.win])] for k,v in sorted(data.items())])
(here/'Tables.md').write_text('\n'.join(lines),encoding='utf8')
print(len(data),sum(map(len,data.values())),legacy)
for k in 'limit cancel reactivated cyclesAtLimit lockedReturn filled frozen'.split():print(k,sum(number(v,k) for v in data.values()))
for p in ['AtkMiss','DefMiss']:
    z=Counter()
    for (s,r,c,name,foe),v in pairs.items():
        if name==p and foe=='all':z.update(v)
    print(p,z)
