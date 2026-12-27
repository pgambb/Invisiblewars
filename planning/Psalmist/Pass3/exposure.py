"""Reproduce the frozen aggregate with the original local log set, if available."""
from pathlib import Path
from collections import Counter
import sys, os, csv, math
here=Path(__file__).resolve().parent
def save(name,rows):
    with (here/(name+'.csv')).open('w',encoding='utf-8-sig',newline='') as f:
        w=csv.DictWriter(f,fieldnames=list(rows[0]))
        w.writeheader()
        w.writerows(rows)
if '--history' in sys.argv:
    folder=Path(os.environ['USERPROFILE'])/'AppData/LocalLow/DefaultCompany/Invisible Wars/PlaytestLogs'
    files=sorted(folder.glob('CampaignCombat-*.tsv'))
    files=[f for f in files if '20261219-182901'<=f.name[15:30]<='20261226-190352']
    counts=Counter()
    nights=Counter()
    for file in files:
        with file.open(encoding='utf-8-sig') as f:
            for r in csv.DictReader(f,delimiter='\t',quoting=csv.QUOTE_NONE):
                if r['event'] not in ('encounter-start','boss-contact'):continue
                key=(r['board'],int(r['level']))
                counts[key]+=1
                if 'Pilferer' in r['enemy']:nights[key]+=1
    print(len(files),sum(counts.values()),sum(nights.values()))
    assert (len(files),sum(counts.values()),sum(nights.values()))==(69,428,2),'Historical log set changed'
    save('contacts',[dict(board=b,level=l,contacts=counts[b,l],pilferer_contacts=nights[b,l],
        qualifying_enemy_pct=0,application_pct=0,expected_activations=0,expected_damage=0,expected_absorption=0)
        for b,l in sorted(counts,key=lambda k:(k[1],k[0]))])
with (here/'threshold.csv').open(encoding='utf-8-sig') as f:
    rows=list(csv.DictReader(f))
out=[]
for profile in ['Learning','Regular','Expert']:
    for policy in ['Judgment','Refuge','Switch']:
        for start in ['Full','Worn']:
            sample=[r for r in rows if r['level'] in ['4','6','7','8','9','10'] and
                    (r['profile'],r['policy'],r['start'])==(profile,policy,start)]
            assert len(sample)==12
            def rates(col):return [int(r[col])/int(r['battles']) for r in sample]
            p=rates('procs')
            q=rates('cross')
            out.append(dict(profile=profile,policy=policy,start=start,exposures=len(p),mean_procs=round(sum(p),3),
                    no_proc_pct=round(100*math.prod(1-a for a in p),3),
                    no_surviving_cross_pct=round(100*math.prod(1-a for a in q),3)))
save('visibility',out)
