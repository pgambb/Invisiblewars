from pathlib import Path
import csv
d=Path(__file__).resolve().parent
def read(name):return list(csv.DictReader((d/name).open(encoding='utf-8-sig')))
r=read('outcomes.csv')
assert all(int(x['stall'])==0 for x in r)
a={(x['level'],x['scene'],x['profile'],x['start'],x['policy'],x['variant']):x for x in r if x['level'].isdigit()}
previous=read('../Pass3/threshold.csv')
checks=0
for x in previous:
    if x['policy']=='Switch' or not x['level'].isdigit() or (x['start']=='Worn' and x['profile']!='Regular'):continue
    y=a[x['level'],x['scene'],x['profile'],x['start'],x['policy'],'Baseline']
    assert abs(float(y['win_pct'])-float(x['alt_win']))<=0.001
    assert int(x['procs'])==round(int(y['n'])*float(y['bands']))
    checks+=1
print('Pass 3 emergency matched',checks)
for x in read('../Pass3/pacing.csv'):
    if not x['level'].isdigit() or int(x['level'])<4 or x['policy'] in ['Judgment','Refuge','Switch']:continue
    y=a[x['level'],x['scene'],x['profile'],'Full',x['policy'],'Peer']
    assert int(y['wins'])==int(x['wins']) and y['median']==x['q50'] and y['p90']==x['q90']
for v,w in [('Reprisal','Baseline'),('Both','Praise')]:
    pairs=[(x,a[l,s,p,t,'Judgment',w]) for (l,s,p,t,k,m),x in a.items() if m==v and k=='Refuge' and int(l)>=6 and t!='Reverse']
    valid=[(x,y) for x,y in pairs if x['median'] and y['median']]
    print(v,len(pairs),len(valid),'comparable, refuge strictly longer on both',
          sum(all(float(x[f])>float(y[f]) for f in ['median','p90']) for x,y in valid))
print('Peer results match')
