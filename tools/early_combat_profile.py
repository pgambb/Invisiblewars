from pathlib import Path
import csv,collections as C
logs=list((Path.home()/'AppData/LocalLow/DefaultCompany/Invisible Wars/PlaytestLogs').glob('CampaignCombat*.tsv'))
rows=[row for f in logs for row in csv.DictReader(f.open(encoding='utf-8-sig'),delimiter='\t') if row['event']=='answer' and row['detail']]

# Only aggregate counts are exported. "None" is the ordinary tabletop attack.
defensive={'Shield Bearer','Block','Shield of Faith','Shield Block','Braced Block','Dodge','Parry','Counterattack','Greater Shield','Bearer','Reinforced','Cover Block','Steady Mind','Take hit','Counter'}
profile=C.Counter()
for row in rows:
    parts=row['detail'].split(' | ')
    if row['board']!='Genesis' or len(parts)<5:continue
    outcome=parts[4].split()[0].lower()
    if outcome not in ('correct','wrong','incorrect'):continue
    profile[int(parts[1] in defensive),parts[2],int(outcome=='correct')]+=1
out=Path(__file__).resolve().parents[1]/'planning'/'GenesisCombatProfile.tsv'
with out.open('w',encoding='utf8') as f:
    print('defense','tier','wrong','correct',sep='\t',file=f)
    for defense in range(2):
        for tier in ['Easy','Medium','Hard','VeryHard']:
            print(defense,tier,profile[defense,tier,0],profile[defense,tier,1],sep='\t',file=f)
print(out.read_text())
