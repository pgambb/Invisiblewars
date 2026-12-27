"""Create subtitle pages and stage ElevenLabs multi-speaker audio. No automatic retries."""
import base64, hashlib, io,json,os,re,sys,wave
from pathlib import Path
from urllib.request import Request,urlopen
root=Path(__file__).resolve().parents[1]
out=root/'Invisible Wars/Assets/Content/Resources'
dest=out/'PrototypeAudio/SelahVoice'
cache=root/'work/selah-voice'
dest.mkdir(exist_ok=True);cache.mkdir(exist_ok=True)
voices={'N':('Narrator','JBFqnCBsd6RMkjVDRZzb'),'I':('Interrogator','IKne3meq5aSn9XLyUdCD'),'S':('Selah','EXAVITQu4vr4xnSDxMaL'),'G':('Prison Guard','pNInz6obpgDQGcFmaJgB'),'H':('Little Girl','nDJIICjR9zfJExIFeSCN'),'M':('Michael','onwK4e9ZLuTAKqWW03F9'),'P':('Pastor Jonah Bell','pqHfZKP75CvOlQylNhV4')}
pages=[];scene=0;jobs=[]
for line in (root/'art/selah/dialogue.txt').read_text(encoding='utf8').splitlines():
    if line.startswith('#'):
        scene+=1;heading=line[1:];jobs.append([]);continue
    who,text=line.split('|')
    speaker,id=voices[who]
    if scene==2 and who=='H': speaker='Hannah' if any(p['narration'].startswith('Hannah?') for p in pages) else speaker
    if scene>2 and who=='H':speaker='Hannah'
    caption=' '.join(re.sub(r'\[.*?\]','',text).split())
    if sum(len(t['text']) for _,t in jobs[-1])+len(text)>1650:jobs.append([])
    jobs[-1].append((len(pages),dict(text=text,voice_id=id)))
    pages.append(dict(heading=heading,speaker=speaker,narration=caption,scene=f'SelahOrigin{scene}'))
(out/'Story/TheSongTheyCouldNotSilence.json').write_text(json.dumps(dict(epilogue=pages),indent=2,ensure_ascii=False)+'\n',encoding='utf8')
print(len(pages),'pages',len(jobs),'batches',sum(len(p['narration'].split()) for p in pages),'words',flush=True)
if '--render' not in sys.argv:sys.exit()
key=os.environ['ELEVENLABS_API_KEY']
seconds=0
for j,job in enumerate(jobs):
    data=json.dumps(dict(model_id='eleven_v4',language_code='en',inputs=[t for i,t in job])).encode()
    name=cache/(str(j)+'-'+hashlib.sha256(data).hexdigest()[:12])
    result=name.with_suffix('.json')
    if not result.exists():
        with name.with_suffix('.pending').open('x') as flag:flag.write('Check provider history before repeating a request')
        req=Request('https://api.elevenlabs.io/v1/text-to-dialogue/with-timestamps?output_format=wav_24000',data,headers={'Content-Type':'application/json','xi-api-key':key})
        with urlopen(req,timeout=240) as r: result.write_bytes(r.read())
    response=json.loads(result.read_bytes())
    with wave.open(io.BytesIO(base64.b64decode(response['audio_base64']))) as snd:
        assert snd.getparams()[:3]==(1,2,24000)
        pcm=snd.readframes(snd.getnframes())
    spans=[]
    for i,(_,inp) in enumerate(job):
        x=[v for v in response['voice_segments'] if v['dialogue_input_index']==i]
        assert x and all(v['voice_id']==inp['voice_id'] for v in x)
        spans.append((x[0]['start_time_seconds'],x[-1]['end_time_seconds']))
    bounds=[0]+[round((a[1]+b[0])*12000) for a,b in zip(spans,spans[1:])]+[len(pcm)//2]
    for i,(index,_) in enumerate(job):
        clip=pcm[bounds[i]*2:bounds[i+1]*2]
        assert len(clip)>4800
        with wave.open(str(dest/f'{index}.wav'),'wb') as w:
            w.setparams((1,2,24000,0,'NONE','not compressed'));w.writeframes(clip)
    seconds+=len(pcm)/48000
    print('Rendered',j,'through page',job[-1][0],round(seconds,2),'seconds',flush=True)
