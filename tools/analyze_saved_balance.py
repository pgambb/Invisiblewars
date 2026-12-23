"""Read-only campaign balance evidence. Never writes saves or game settings."""
import argparse,csv,json,re,hashlib,statistics,collections
from pathlib import Path
from datetime import datetime

def stamp(x):return datetime.fromisoformat(x.replace('Z','+00:00'))
def num(row,key):
 try:return int(row.get(key,''))
 except (ValueError,TypeError):return None

def analyze(folder):
 saves=list((folder/'CampaignSaves').glob('*.json'))
 hashes={p:hashlib.sha256(p.read_bytes()).hexdigest() for p in saves}
 snapshots=[json.loads(p.read_text(encoding='utf-8-sig')) for p in saves]
 current={d['id'] for d in snapshots}
 fights=[];counts=collections.Counter();allrows=[]
 for path in sorted((folder/'PlaytestLogs').glob('CampaignCombat-*.tsv')):
  rows=list(csv.DictReader(path.open(encoding='utf-8-sig'),delimiter='\t'));allrows.extend(rows);f=None
  def finish(reason):
   nonlocal f
   if f:
    if not f['outcome']:f['outcome']=reason
    fights.append(f);f=None
  for row in rows:
   event=row['event'];counts[event]+=1
   key=(row['save'],row['class'],row['board'])
   if f and key!=f['key']:finish('censored-switch')
   if event in ('encounter-start','boss-contact'):
    finish('censored-next-contact')
    f=dict(key=key,start=row,answers=[],questions={},rows=[],formation=False,boss=event=='boss-contact',outcome=None,current=row['save'] in current)
   if event=='board-start':finish('censored-board-start')
   if f:
    f['rows'].append(row)
    if event=='formation':f['formation']=True
    if event=='question':
     v=row['detail'].split(' | ')
     if len(v)>=5:f['questions'][v[4]]=row
    if event=='answer':
     v=row['detail'].split(' | ')
     if len(v)<6:counts['unparsed-answer']+=1;continue
     q=f['questions'].pop(v[3],None);qv=q['detail'].split(' | ') if q else []
     result=v[4].lower();outcome='correct' if result.startswith('correct') else 'timeout' if ('timeout' in result or 'time expired' in result) else 'wrong' if result.startswith(('wrong','incorrect')) else 'unknown'
     loss=re.search(r'HP lost (-?\d+)',row['detail'])
     f['answers'].append(dict(row=row,question=q,round=int(v[0]),action=v[1],tier=v[2],outcome=outcome,phase=qv[1] if q else 'unknown',move=qv[2] if q else '',effect=' | '.join(v[5:]),explicit_hp_lost=int(loss[1]) if loss else None))
     if '| Victory |' in row['detail']:f['outcome']='won-answer'
     elif '| Defeat |' in row['detail']:f['outcome']='lost-answer'
    if event in ('post-victory','boss-defeated'):
     f['outcome']='won';finish('won')
    elif event=='board-defeat':
     # Reset/editor fixtures can emit board-defeat with no live run. Require a resolved fatal answer.
     if f['answers'] and num(f['answers'][-1]['row'],'heroHP')==0:f['outcome']='lost';finish('lost')
     else:counts['unconfirmed-reset']+=1;finish('censored-reset')
   elif event=='board-defeat':counts['orphan-defeat']+=1
  finish('censored-file-end')
 for i,f in enumerate(fights,1):
  f['label']=f'F{i:03d}';f['kind']='boss' if f['boss'] else 'formation' if f['formation'] else 'single'
  f['complete']=f['outcome'].startswith(('won','lost')) and bool(f['answers'])
  f['recent']=f['start']['utc']>='2026-12-22T00:00:00'
 for p,digest in hashes.items():
  if hashlib.sha256(p.read_bytes()).hexdigest()!=digest:raise RuntimeError('Save changed during analysis; refresh snapshot before reporting.')
 return snapshots,fights,counts,allrows

def main():
 parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('--data',type=Path,default=Path.home()/'AppData/LocalLow/DefaultCompany/Invisible Wars');parser.add_argument('--output',type=Path,default=Path('planning/Save_Balance_2026-12-23.md'));a=parser.parse_args()
 saves,fights,counts,rows=analyze(a.data);recent=[f for f in fights if f['current'] and f['recent'] and f['complete']]
 def mean(values):return round(statistics.mean(values),2) if values else 0
 def med(values):return round(statistics.median(values),1) if values else 0
 def pct(n,d):return f'{n}/{d} ({n/d:.0%})' if d else 'n/a'
 def answers(fs):return [x for f in fs for x in f['answers']]
 def grouped(fs,keys):
  groups=collections.defaultdict(list)
  for f in fs:groups[tuple(f['start'][k] if k in f['start'] else f[k] for k in keys)].append(f)
  return sorted(groups.items())
 text=['# Saved playthrough balance evidence - 23 December 2026','','Read-only analysis of saved checkpoints and recorded campaign combat. No balance settings, player saves, or question histories were changed.','',
 f'Scope: {len(saves)} current saves, {len(rows)} historical combat-log rows, {len(fights)} explicit contacts. {sum(f["complete"] for f in fights)} contacts have resolved outcomes and answers. Primary sample: {len(recent)} complete contacts attached to current saves, starting on/after 22 December UTC. Earlier contacts remain contextual evidence only.',
 f'{counts["orphan-defeat"]} defeat/reset entries have no active recorded contact; {counts["unconfirmed-reset"]} additional resets lack a resolved fatal answer. These are excluded from losses. Censored contacts are not counted as defeats. No logs identify an exact build; the recent cutoff is not proof that all contacts ran the same revision. All observed play predates build 76.',
 '', '## Current checkpoints','','| Hero | Board | HP | Faith | Score |','|---|---|---:|---:|---:|']
 for d in sorted(saves,key=lambda x:x['occupation']):text.append(f'| {d["occupation"]} | {d["chapter"]} | {d["health"]} | {d["faith"]} | {d["score"]} |')
 text+=['','Checkpoints record current state, not a complete combat history. HP is shown as an absolute value, not a percentage of an inferred maximum.','', '## Recent complete contacts','','| Hero | Board | Mode | Fights | Recorded wins | Questions median / max | Correct answers | Question starts at Faith <=2 |','|---|---|---|---:|---:|---|---|---|']
 for (hero,board,kind),fs in grouped(recent,['class','board','kind']):
  xs=answers(fs);qs=[x['question'] for x in xs if x['question'] and num(x['question'],'faith') is not None]
  text.append(f'| {hero} | {board} | {kind} | {len(fs)} | {sum(f["outcome"].startswith("won") for f in fs)} | {med([len(f["answers"]) for f in fs])} / {max(len(f["answers"]) for f in fs)} | {pct(sum(x["outcome"]=="correct" for x in xs),len(xs))} | {pct(sum(num(q,"faith")<=2 for q in qs),len(qs))} |')
 text+=['','These are observed contacts, not population win probabilities. Hero choice, experience, equipment, answer accuracy and fight composition differ. Successful runs are overrepresented. Faith <=2 is a low-resource marker, not proof that every ability was unavailable.','', '## Recent boss detail','','| Fight | Hero / board | Boss | Questions / last round | Correct | Tiers E/M/H/VH | HP start -> last answer | Armor start -> last answer | Faith start -> last answer | Logged Faith paid |','|---|---|---|---|---|---|---|---|---|']
 for f in [f for f in recent if f['boss']]:
  xs=f['answers'];s=f['start'];end=xs[-1]['row'];tiers=collections.Counter(x['tier'] for x in xs);paid=sum(int(r['detail']) for r in f['rows'] if r['event']=='faith-spent' and r['detail'].isdigit())
  text.append(f'| {f["label"]} | {s["class"]} / {s["board"]} | {s["enemy"]} | {len(xs)} / {max(x["round"] for x in xs)} | {pct(sum(x["outcome"]=="correct" for x in xs),len(xs))} | '+ '/'.join(str(tiers[k]) for k in ['Easy','Medium','Hard','VeryHard'])+f' | {s["heroHP"]} -> {end["heroHP"]} | {s["armorHP"]} -> {end["armorHP"]} | {s["faith"]} -> {end["faith"]} | {paid} |')
 text+=['','## Earlier current-save Minister bosses (separate historical cohort)','','| Board | Questions / last round | Correct | HP start -> last answer |','|---|---|---|---|']
 for f in [f for f in fights if f['current'] and f['complete'] and f['boss'] and not f['recent'] and f['start']['class']=='Minister']:
  xs=f['answers'];text.append(f'| {f["start"]["board"]} | {len(xs)} / {max(x["round"] for x in xs)} | {pct(sum(x["outcome"]=="correct" for x in xs),len(xs))} | {f["start"]["heroHP"]} -> {xs[-1]["row"]["heroHP"]} |')
 text+=['','HP/armor/Faith changes are net snapshots, not gross damage or cost: healing, level-ups, rewards and items can occur between them. Last round is the maximum reported round, not a count of enemy attacks.','', '## Solo defense questions: explicit damage only','','| Hero | Reaction | Correct | Attempts | Zero HP lost | Mean recorded HP lost |','|---|---|---|---:|---|---:|']
 defense=collections.defaultdict(list)
 for f in recent:
  if f['formation']:continue
  for x in f['answers']:
   if x['phase']=='defense' and x['explicit_hp_lost'] is not None:defense[(f['start']['class'],x['action'],x['outcome'])].append(x)
 for (hero,action,outcome),xs in sorted(defense.items()):text.append(f'| {hero} | {action} | {outcome} | {len(xs)} | {pct(sum(x["explicit_hp_lost"]==0 for x in xs),len(xs))} | {mean([max(0,x["explicit_hp_lost"]) for x in xs])} |')
 text+=['','A zero-damage outcome can include armor, soak, cover or companions; it does not isolate the reaction\'s intrinsic probability. Formation shared defense is excluded because a single answer can resolve several attacks and level-up healing can obscure HP deltas.','', '## Recent action and Faith evidence','','| Hero | Resolved action | Uses | Correct |','|---|---|---:|---|']
 actions=collections.defaultdict(list)
 for f in recent:
  for x in f['answers']:actions[(f['start']['class'],x['action'])].append(x)
 for (hero,action),xs in sorted(actions.items()):text.append(f'| {hero} | {action} | {len(xs)} | {pct(sum(x["outcome"]=="correct" for x in xs),len(xs))} |')
 text+=['','## Solo Fear question contexts (not activation rates)','','| Announced move at question opening | Resolved questions |','|---|---:|']
 moves=collections.Counter(x['move'] for f in recent if not f['formation'] for x in f['answers'])
 for move,count in sorted(moves.items()):text.append(f'| {move or "unknown"} | {count} |')
 text+=['','A move can appear on multiple questions. Gather Dread contexts include denied or interrupted attempts. These counts are not unique enemy turns, successful activations or proc probabilities. Formation Fear cannot be measured from this field.']
 text+=['','Logged action names are preserved. Formation and solo paths can use different names for the same ability; they are not automatically merged. There is no power-selection event in this dataset, so a paid commitment cannot always be attributed to a named skill.','', '## Observability limits and next measurements','',
 '- No exact game version/commit is logged, so before/after patch effects cannot be estimated reliably.',
 '- No stable encounter ID or resolved formation actor roster/HP is logged. File switches and new contacts can censor a fight; leader HP is not total formation HP.',
 '- Automatic Swinging Log release, companion actions and enemy Fear decisions are not consistently separate events. Answer text alone cannot provide a stun proc rate, taunt activation rate, or per-enemy dodge denominator. Zero text matches does not mean an ability never happened.',
 '- Formation question rows use the solo TableMove field, which SyncFormation explicitly clears. It cannot identify formation Fear actions.',
 '- Logged result strings containing words such as Guard or Resisted are not independent opportunities or reliable status proc counts.',
 '- Wall-clock gaps include menus, animation and breaks. Questions per fight is the pacing measure here; wall time is not reported as active combat time.',
 '- Balance conclusions should use fresh build-76 runs after the Hard-bank shortage is resolved. Do not change class costs or enemy stats solely from these mixed-version, single-player observations.','',
 'Suggested telemetry follow-up: record build label, encounter ID/mode, per-actor attack and defense rolls, damage before/after protection, Faith source/cost, status attempt/resistance/duration/cleanse, delayed Trap release and automatic companion actions. Keep data local and omit player names.','']
 a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text('\n'.join(text),encoding='utf-8')
 parsed=answers(fights)
 assert len(parsed)==counts['answer'], 'Unassigned or unparsed combat answers: inspect input before trusting totals'
 assert all(x['question'] is not None and x['outcome']!='unknown' for x in parsed),'Unpaired question or unrecognized result'
 text+=['## Reconciliation','',f'All {len(parsed)} combat-answer rows were parsed and paired to their opening question. No unknown result labels. Save hashes matched before and after analysis. Encounter JSON omits save IDs and player names.','']
 a.output.write_text('\n'.join(text),encoding='utf-8')
 records=[]
 for f in fights:
  s=f['start'];xs=f['answers'];end=xs[-1]['row'] if xs else s
  records.append(dict(fight=f['label'],utc=s['utc'],hero=s['class'],board=s['board'],kind=f['kind'],enemy=s['enemy'],currentSave=f['current'],recent=f['recent'],outcome=f['outcome'],questions=len(xs),correct=sum(x['outcome']=='correct' for x in xs),lastRound=max([x['round'] for x in xs],default=0),hpStart=num(s,'heroHP'),hpEnd=num(end,'heroHP'),faithStart=num(s,'faith'),faithEnd=num(end,'faith')))
 a.output.with_suffix('.json').write_text(json.dumps(records,indent=2),encoding='utf-8')
 print('Wrote',a.output,'and anonymous encounter JSON;',len(recent),'recent complete fights; save hashes unchanged.')
if __name__=='__main__':main()
