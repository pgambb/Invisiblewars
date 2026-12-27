"""Render a standalone, sortable trial viewer. No web dependencies."""
from pathlib import Path
import csv,json
root=Path(__file__).resolve().parent
data={}
fields='trials winPct winRounds winQuestions endHP endFaith healing prevented roundsPerCast bandPct finalePct ultimateReadyPct earlyDeathPct firstSongHeldPct winByR2Pct timeout'.split()
for f in ['results','by_initiative']:
    for r in csv.DictReader((root/(f+'.csv')).open()):
        if r.get('group','fixture')!='fixture':continue
        key='/'.join([r['level'],r['scene'],r['profile'],r.get('first','both')])
        data.setdefault(key,[]).append([r['strategy']]+[float(r[k]) if r[k] else None for k in fields])
assert len(data)==630
html="""<!doctype html><html lang=en><meta charset=utf-8><meta name=viewport content="width=device-width, initial-scale=1">
<title>Selah Bennett · Trial viewer</title>
<style>
*{box-sizing:border-box}body{margin:0;background:#f7f2e7;color:#132d34;font:16px/1.45 system-ui}
main{max-width:1640px;margin:auto;padding:2vw}header{background:#103637;color:#fff8e8;border-top:5px solid #c98747;padding:1.3rem 2vw}
h1{font:normal clamp(28px,3.6vw,54px) Georgia;margin:.25em 0}small{color:#f0c990;letter-spacing:.13em}
nav{display:flex;gap:1rem;flex-wrap:wrap}label{font-weight:600;display:grid;gap:.25em}select{font:inherit;background:#fffdf5;color:#143d3c;padding:.5em;border:1px solid #9d8866;border-radius:4px}
section{overflow:auto;max-height:62vh;border:1px solid #c6b48e}table{width:100%;font-variant-numeric:tabular-nums;font-size:14px;border-spacing:0;text-align:right}
th,td{padding:.65em;border-bottom:1px solid #e7dec7}thead th{position:sticky;top:0;background:#163d3d;color:white;z-index:2}
button{font:inherit;color:inherit;background:none;border:none;cursor:pointer}tr{background:#fffdf6}tr:nth-child(even){background:#f2ebda}
tr:hover{background:#fae4ab}tr>:first-child{position:sticky;left:0;text-align:left;background:inherit;min-width:170px;z-index:1}
thead tr{background:#163d3d}thead tr>:first-child{z-index:3}p{max-width:100ch}#note{color:#71400f}b{color:#175e50}
</style><header><small>INVISIBLE WARS &nbsp; / &nbsp; DESIGN STUDY 02</small><h1>Selah Bennett · The Psalmist</h1>Release 98 rules experiment &nbsp; · &nbsp; 128 seeds per matchup &nbsp; · &nbsp; No production changes</header>
<main><nav id=filters></nav><p id=note></p><section><table><thead id=head></thead><tbody id=rows></tbody></table></section>
<p><b>Reading the table</b> &nbsp; Select a heading to sort. Rounds and questions average wins only. End HP, remaining Faith, healing and damage prevented average all starts. Song length counts completed rounds per cast. Held measures how often a successful opening song lasted until the fight ended. Early means death before completing two offensive actions. A dash marks an unavailable measure.</p>
<p><b>Strategies</b> &nbsp; Judgment saves Finale for a projected kill. Hold keeps the notes. Spend uses Finale immediately. Switch opens with Refuge and then tries Judgment after three rounds. Restore prioritizes healing when injured. RushP uses Restoration on cooldown. P0, P1 and P2 identify original, reduced and revised Restoration. T1 through T4 specify Easy through Very Hard. Hurt begins near half HP with worn armor.</p>
<p><b>Limits</b> &nbsp; These are scripted tactical fights. Status tests inject incapacitation. The five existing classes use limited skill choices. See the companion review for assumptions and scope.</p></main>
<script>
const all=DATA;
const titles=['Strategy','Starts','Win %','Rounds','Questions','End HP','Faith','Healed','Prevented','Song rounds','Band %','Finale %','Ultimate ready %','Early %','Held %','Won by R2 %','Timed out'];
const options=[
['Level',{'1':'1','3':'3','5':'5','7':'7','10':'10','12':'12','15':'15'},'10'],
['Encounter',{Route:'Chapter example',One:'Single',Two:'Pair',Three:'Three',Four:'Four',Mixed:'Mixed ranks',Lt:'Lieutenant',Sub:'Sub-boss',Boss:'Solo boss',Host:'Supported boss'},'Host'],
['Answer profile',{learning:'Learning',regular:'Regular',expert:'Expert'},'regular'],
['First initiative',{both:'Both',H:'Hero',E:'Enemy'},'both'],
['Show',{core:'Core strategies',all:'All tests',rest:'Restoration',band:'Rock Band',peer:'Six heroes',risk:'Starting resources'},'core']];
const el=id=>document.getElementById(id);
el('filters').innerHTML=options.map(([label,list,start],i)=>'<label>'+label+'<select id=f'+i+'>'+Object.keys(list).map(k=>'<option value="'+k+'" '+(k===start?'selected':'')+'>'+list[k]+'</option>').join('')+'</select></label>').join('');
let by=2,dir=-1;
const peers=['FutureWarrior','ProdigalSon','Archaeologist','BibleScholar','Minister'];
const shown=(s,k)=>k==='all'||s==='Judgment'||(k==='core'&&['Basic','BasicZero','Refuge','Switch','Hold','Spend','Restore','Choir','Ultimate','Zero','RushP'].includes(s))||(k==='rest'&&/^(P[0-2]T|Restore|RushP)/.test(s))||(k==='band'&&/Stun|Silence/.test(s))||(k==='peer'&&peers.includes(s))||(k==='risk'&&/Hurt|Half|Full|Broken|Zero|Refuge/.test(s));
function render(){
const [l,s,p,i,k]=options.map((x,j)=>el('f'+j).value);
const a=all[[l,s,p,i].join('/')].filter(r=>shown(r[0],k));
a.sort((x,y)=>x[by]==null?(y[by]==null?0:1):y[by]==null?-1:dir*(by===0?x[0].localeCompare(y[0]):x[by]-y[by]));
el('head').innerHTML='<tr>'+titles.map((t,j)=>'<th><button onclick="sortBy('+j+')">'+t+(j===by?(dir<0?' ↓':' ↑'):'')+'</button></th>').join('')+'</tr>';
el('rows').innerHTML=a.map(r=>'<tr>'+r.map((x,j)=>j===0?'<th scope=row>'+x+'</th>':'<td'+(j===2?' style="background:linear-gradient(90deg,#b8ded2 '+x+'%,transparent '+x+'%)"':'')+'>'+(x==null?'—':x.toFixed(j===1||j===16?0:1))+'</td>').join('')+'</tr>').join('');
el('note').textContent=(a.length===1&&k!=='core'?'No matching comparison here. Showing Judgment as a reference. ':'')+(s==='Route'?'Chapter example. The late pair is a simplified captor fixture. ':s==='Host'?'Boss plus two supports. ':s==='Boss'?'Isolated boss test. ':'Controlled encounter size. ')+(l==='1'&&!['Route','One','Two'].includes(s)?'Level 1 stress test outside ordinary Genesis progression. ':'')+(k==='band'?'One = single forced application. Other tests repeat every four rounds. On and Off toggle the stones.':'');
}
function sortBy(j){dir=by===j?-dir:-1;by=j;render()}
el('filters').onchange=render;render();
</script></html>"""
(root/'Trials.html').write_text(html.replace('=DATA;', '='+json.dumps(data,separators=(',',':'))+';'),encoding='utf8')
