"""Build exact approved Minister/Prodigal text into readable, separately voiced pages."""
from pathlib import Path
import json, re, hashlib
ROOT=Path(__file__).resolve().parents[1]
DEST=ROOT/'Invisible Wars/Assets/Content/Resources/Story'
STORIES=[('Minister_When_the_Shepherd_Must_Leave','WhenTheShepherdMustLeave','Minister'),('Prodigal_The_One_He_Came_Looking_For','TheOneHeCameLookingFor','ProdigalSon')]
SPEAKERS={'Narrator','Jonah','Unknown voice','Angel','Little girl','Officer','Mother','Daniel','Stranger','Voice','Michael','Shield bearer'}
DIRECTIONS={'The distant sound of machinery echoes through the tunnels.','The angel remains silent.','Jonah steps through the portal.','Fade to black.','The officer slides a pouch of silver across the table.','His voice breaks.','Daniel looks down.'}
def compile_story(source, resource, hero):
    text=(ROOT/'planning'/f'{source}.md').read_text(encoding='utf-8-sig')
    text=text[text.index('Cutscene 1'):]
    text=text[:text.index('Fade to black.')+len('Fade to black.')]
    pages=[]; cues=[]; expected=[]; scene=0; heading=''; speaker=''; pending=[]
    def flush():
        if pending:
            pages.append(dict(heading=heading,speaker=speaker,narration='\n\n'.join(pending),scene=f'{hero}Origin{scene}'))
            pending.clear()
    for raw in text.splitlines():
        line=raw.strip()
        if not line: continue
        match=re.fullmatch(r'Cutscene (\d+) \u2014 (.+)',line)
        if match:
            flush(); scene=int(match[1]); heading=match[2]; speaker=''; continue
        if line in DIRECTIONS:
            flush(); cues.append(dict(scene=scene,afterPage=len(pages)-1,direction=line)); continue
        if line in SPEAKERS or line.startswith('Jonah \u2014 ') or line.startswith('Mother \u2014 '):
            flush(); speaker=line; continue
        assert scene and speaker, f'Unclassified: {line}'
        expected.append(line)
        if pending and len('\n\n'.join(pending))+len(line)>560: flush()
        pending.append(line)
    flush()
    assert [s for p in pages for s in p['narration'].split('\n\n')]==expected
    assert len({p['scene'] for p in pages})==5
    (DEST/f'{resource}.json').write_text(json.dumps({'epilogue':pages},ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    manifest={'source':f'planning/{source}.md','resource':resource,'hero':hero,'pages':len(pages),'spokenWords':sum(len(p['narration'].split()) for p in pages),'productionCues':cues,'textSha256':hashlib.sha256('\n'.join(expected).encode()).hexdigest()}
    (ROOT/'art'/f'{hero}Origin_manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    print(resource,len(pages),'pages',manifest['spokenWords'],'words; exact text verified')
if __name__=='__main__':
    for story in STORIES: compile_story(*story)
