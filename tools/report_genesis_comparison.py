"""Summarize the isolated release-72 Genesis and Grove replays without changing inputs."""
import csv
from pathlib import Path
from collections import defaultdict
from statistics import mean
ROOT=Path(__file__).resolve().parents[1]
def read(name):
    with (ROOT/'planning'/name).open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
def groups(rows,keys):
    result=defaultdict(list)
    for row in rows:result[tuple(row[k] for k in keys)].append(row)
    return result
def total(rows,key):return sum(int(r[key]) for r in rows)
labels={('ProdigalSon','angels'):'Daniel, autonomous angels',('ProdigalSon','line'):'Daniel, Hold the Line',('BibleScholar','mixed'):'Mairi, mixed spells',('BibleScholar','together'):'Mairi, basic attacks + Elior'}
routes=read('GenesisComparison72.tsv');fear=read('GenesisComparison72Fear.tsv');grove=read('GroveComparison72.tsv')
assert len(routes)==5120 and len(fear)==5120 and len(grove)==5120
by=groups(routes,['hero','policy','penalty']);fx=groups(fear,['hero','policy','penalty']);gx=groups(grove,['hero','penalty','blessed'])
lines=['# Genesis comparison after release 72','',
'Rules snapshot: release 72, commit 989b0acd. No combat costs, damage, enemy HP or player saves were changed. Results below are scripted simulations, not measured player win rates.','',
'## Same answer profiles, current campaign rules','',
'Uses the existing GenesisCombatProfile.tsv and eight GenesisRoutes.tsv routes, with 40 seeds per route. Each hero/policy/accuracy cell contains 320 attempts. The four profiles retain the recorded attack/defense tier distribution and subtract 0, 15, 20 or 25 percentage points from correctness by tier. Current companions, ordinary AI planning, fixed equipment milestones, scripted supplies and up to two field rests per gap are used. The Line policy assumes Hold the Line is learned and uses it in formations and the chapter finale. The finale uses the actual chapter-boss rules, with Daniel\'s persistent party attached. Mairi retains the existing simulated insight benefit. The optional Grove is measured separately.','',
'| Policy | Recorded | Minus 15 | Minus 20 | Minus 25 | Reached boss at minus 20 |','|---|---:|---:|---:|---:|---:|']
for (hero,policy),label in labels.items():
    cells=[f"{100*total(by[hero,policy,str(p)],'won')/320:.1f}%" for p in [0,15,20,25]]
    reached=sum(int(r['bossTurns'])>0 for r in by[hero,policy,'20'])
    lines.append('| '+label+' | '+' | '.join(cells)+f' | {reached}/320 |')
lines+=['','Daniel remains more sensitive to missed answers, particularly at the boss. Hold the Line is a policy comparison rather than a guaranteed improvement for every run: it spends Faith that could support offense. Mairi\'s basic and mixed-spell policies are close; these results do not justify reducing her costs.','',
'The archived EscortGenesis.tsv is not an apples-to-apples before/after baseline: its finale used the tactical boss prototype, whereas this comparison uses the shipped chapter-boss path. Do not attribute every difference from those historical numbers to Priority 2 or Roar.','',
'## Companion rolls and naturally selected Fear actions','',
'Below is the minus-20 profile. Companion hit/critical rates use all autonomous rolls, including misses; team combinations are excluded. Area stuns use companion saves across all area moves as the denominator, including non-stunning moves. Paid threats include interrupted actions and are not the same as successful casts.','',
'| Policy | Ally hit rate | Ally critical rate | Defense questions | Paid threats | Area waves | Companion saves | Stuns | Executed Roars |','|---|---:|---:|---:|---:|---:|---:|---:|---:|']
for (hero,policy),label in labels.items():
    r=by[hero,policy,'20'];f=fx[hero,policy,'20'];rolls=total(r,'rolls')
    lines.append(f"| {label} | {100*total(r,'hits')/rolls:.1f}% | {100*total(r,'crits')/rolls:.1f}% | "+' | '.join(str(total(f,k)) for k in ['defenseQuestions','paidThreats','waves','saves','stuns','roars'])+' |')
lines+=['','No Provoking Roar executed in these routes. Genesis minions below level 6 have capacity 3 Fear, below Roar\'s cost 5; solo lieutenant/boss encounters also cannot taunt because Roar requires multiple living enemies. Its forced support formations verify mechanics, not availability or live frequency. Keep its cost unchanged; choose an appropriate coordinated encounter for its introduction. These AI-selected simulation counts still need comparison with actual player telemetry.','',
'## Grove: blessed attacks matter','',
'The current rule halves ordinary damage, rounding up, rather than making the Grove immune. BlessedAttacks bypasses this resistance; existing exceptions include Minister attacks, Sword of Truth, Scholar scan and Fieldcraft. Holy Oil/Elisha Oil can grant blessed attacks.','',
'Isolated 15-HP Grove fixture: level-3 heroes, full health/Faith, fresh companions and rank-1 armor, +1 weapon, World Fear 30. Basic attacks and ordinary class defenses only; no consumables, promotions or insight. The blessed state is set directly to isolate resistance, so the table excludes the cost/action of acquiring or applying oil. All 320 attempts clear in each cell shown.','',
'| Hero / profile | Ordinary: questions to win | Blessed: questions to win |','|---|---:|---:|']
for hero in ['ProdigalSon','BibleScholar']:
    for penalty in ['0','20']:
        values=[]
        for blessed in ['False','True']:
            winners=[r for r in gx[hero,penalty,blessed] if r['won']=='1']
            values.append(f"{mean(int(r['questions']) for r in winners):.2f}")
        lines.append(f"| {'Daniel' if hero=='ProdigalSon' else 'Mairi'} / {'recorded' if penalty=='0' else 'minus 20'} | {' | '.join(values)} |")
lines+=['','Recommendation: retain Grove HP and current costs. The longer ordinary-attack fight is consistent with its resistance. Check that players can discover the weakness and obtain/use blessed attacks before treating the duration as overtuning.','',
'## Reproduce and outstanding review','',
'Unity 6000.3.30f1: InvisibleWars.TriviaBattle.CurrentGenesisComparison and InvisibleWars.TriviaBattle.GroveComparison. Data: GenesisComparison72.tsv, GenesisComparison72Fear.tsv and GroveComparison72.tsv. Logs: work/genesis-comparison72-final.log and work/grove-comparison72.log. No stalls were accepted by either harness.','',
'The graphics WaveDemo recording now includes a verified audio track: work/balance-v2/visual-review/FearWave.mp4. It covers lightning and arrows, with audio peak 0.477 at 48 kHz (no clipping observed in the captured signal). The prior recording is preserved as FearWave-before-audio72.mp4. These are forced presentation fixtures, not frequency evidence. Gameplay audio still needs human listening for perceived impact and timing; numeric signal checks cannot replace it. The next implementation item is the Night Pilferer visual demo. The Abraham nighttime thief UI report remains paused pending a screenshot.','']
(ROOT/'planning/Genesis_Comparison_Release72.md').write_text('\n'.join(lines),encoding='utf-8')
print('Wrote planning/Genesis_Comparison_Release72.md')
