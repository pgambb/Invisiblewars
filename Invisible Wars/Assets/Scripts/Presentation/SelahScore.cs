using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using S = InvisibleWars.TriviaBattle.Tactical.Skill;

namespace InvisibleWars
{
    // Filename selection is independent of both tactical RNG and Unity's global random stream.
    internal sealed class SelahScore
    {
        [Serializable] internal sealed class Sheet
        {
            public float duck=.28f, attack=.09f, release=.58f;
            public Cue[] cues=Array.Empty<Cue>();
        }

        [Serializable] internal sealed class Cue
        {
            public string id;
            public int take;
            public float impact, gain=1, instrument=1, orchestra=1, effects=1;
            public float instrumentDelay, orchestraDelay, effectsDelay;
            public float[] accents;

            // The 18-frame Blender clip touches a string on even frames and releases on odd ones.
            internal int Finger(float time,float length)
            {
                int count=accents?.Length??0;
                if(count==0)return Mathf.RoundToInt(17*Mathf.Clamp01(time/length));
                float last=0;
                int pose=0;
                for(int i=0;i<count;i++){
                    int contact=2*Mathf.RoundToInt(1+7f*i/Math.Max(1,count-1));
                    if(time<=accents[i])
                        return Mathf.RoundToInt(Mathf.Lerp(pose,contact,Mathf.InverseLerp(last,accents[i],time)));
                    last=accents[i];pose=contact;
                }
                return Mathf.RoundToInt(Mathf.Lerp(pose,17,Mathf.InverseLerp(last,length,time)));
            }

            internal bool Valid()
            {
                if(string.IsNullOrEmpty(id)||id.Any(c=>!char.IsLetterOrDigit(c))||take<0||take>99||
                   !(impact>=.04f&&impact<=1.25f)||!(gain>=0&&gain<=1))return false;
                if(new[]{instrument,orchestra,effects,instrumentDelay,orchestraDelay,effectsDelay}.Any(x=>!(x>=0&&x<=1)))return false;
                float prev=0;
                if((id=="Discord"||id=="Block"||id=="Reinforced")&&impact>.30f)return false;
                if(accents!=null){
                    if(accents.Length>8)return false;
                    foreach(float a in accents){
                        if(!(a>prev&&a<=impact))return false;
                        prev=a;
                    }
                }
                return true;
            }
        }

        internal sealed class Take
        {
            internal Cue cue;
            internal readonly List<(AudioClip clip,float level,float delay)> layers=new();
        }

        internal Sheet sheet=new();
        readonly Dictionary<string,List<Take>> bank=new();
        readonly Dictionary<string,Take> previous=new();
        readonly System.Random random=new();

        internal Take Choose(string id)
        {
            if(id==null||!bank.TryGetValue(id,out var list)||list.Count==0)return null;
            int skip=previous.TryGetValue(id,out var last)&&list.Count>1?list.IndexOf(last):-1;
            int i=random.Next(list.Count-(skip<0?0:1));
            if(skip>=0&&i>=skip)i++;
            return previous[id]=list[i];
        }

        internal IEnumerator Load(string folder)
        {
            string path=Path.Combine(folder,"score.json");
            if(!File.Exists(path))yield break;
            try{
                var config=JsonUtility.FromJson<Sheet>(File.ReadAllText(path));
                if(config?.cues==null||!(config.duck>=0&&config.duck<=1)||
                    !(config.attack>0&&config.release>0))throw new FormatException("Check score settings");
                sheet=config;
            }catch(Exception ex){
                Debug.LogWarning("Selah score ignored. "+ex.Message);yield break;
            }
            foreach(var baseCue in sheet.cues){
                if(baseCue==null||!baseCue.Valid()){Debug.LogWarning("Invalid Selah cue in score.json");continue;}
                if(baseCue.take!=0||bank.ContainsKey(baseCue.id))continue;
                var list=bank[baseCue.id]=new List<Take>();
                // Discover layer groups before playback. Nothing is read from disk on a strike.
                string[] files;
                try{ files=Directory.GetFiles(folder,baseCue.id+"_*_*.wav"); }
                catch(IOException){yield break;}
                foreach(var number in files.Select(f=>Path.GetFileName(f).Split('_')[1]).Distinct().OrderBy(n=>n)){
                    if(number.Length!=2||!int.TryParse(number,out int n)||n<1||n>99)continue;
                    var c=sheet.cues.FirstOrDefault(x=>x!=null&&x.id==baseCue.id&&x.take==n&&x.Valid())??baseCue;
                    var take=new Take{cue=c};
                    var layers=new[]{("Instrument",c.instrument,c.instrumentDelay),
                                     ("Orchestra",c.orchestra,c.orchestraDelay),("Effects",c.effects,c.effectsDelay)};
                    foreach(var (layer,gain,delay) in layers){
                        string file=Path.Combine(folder,c.id+"_"+number+"_"+layer+".wav");
                        if(gain<=0||!File.Exists(file))continue;
                        using var request=UnityWebRequestMultimedia.GetAudioClip(new Uri(file).AbsoluteUri,AudioType.WAV);
                        yield return request.SendWebRequest();
                        if(request.result!=UnityWebRequest.Result.Success){
                            Debug.LogWarning("Cannot play "+file+" "+request.error);continue;
                        }
                        var clip=DownloadHandlerAudioClip.GetContent(request);
                        if(!clip||clip.length<=0){Debug.LogWarning("Empty Selah layer "+file);continue;}
                        clip.name=Path.GetFileNameWithoutExtension(file);
                        take.layers.Add((clip,gain,delay));
                    }
                    if(take.layers.Count>0)list.Add(take);
                }
            }
        }

        internal void Clear()
        {
            foreach(var take in bank.Values.SelectMany(x=>x))
                foreach(var layer in take.layers)UnityEngine.Object.Destroy(layer.clip);
            bank.Clear();previous.Clear();
        }

        internal static string Id(S skill)=>skill switch {
            S.Attack=>"Resonance", S.Parry=>"Discord", S.Dodge=>"GracefulDodge", S.Counter=>"Refrain",
            S.Block=>"Block", S.Reinforced=>"Reinforced", S.JudgmentSong=>"SongOfJudgment",
            S.Refuge=>"SongOfRefuge", S.Finale=>"GrandFinale", S.Restoration=>"PsalmOfRestoration",
            S.Midnight=>"MidnightPraise", S.Jericho=>"WallsOfJericho", S.Melody=>"DavidsMelody",
            S.Chorus=>"HeavenlyChorus", S.Moses=>"SongOfMoses", S.Breath=>"LetEverythingThatHathBreath",
            _=>null
        };
    }

    public sealed partial class PrototypeAudio
    {
        readonly SelahScore selahScore=new();
        readonly List<PerformanceAudio> performances=new();
        float performanceGain=1;

        internal sealed class PerformanceAudio
        {
            internal SelahScore.Cue cue;
            internal readonly List<(AudioSource source,float gain,float delay)> voices=new();
            internal double start,end;
            internal bool paused;
            internal float mix=1;
            double pausedAt;
            internal float Seconds=>(float)((paused?pausedAt:AudioSettings.dspTime)-start);

            internal void Pause(bool value)
            {
                if(value==paused)return;
                paused=value;
                double now=AudioSettings.dspTime;
                if(value){
                    pausedAt=now;
                    foreach(var v in voices){
                        if(now<start+v.delay)v.source.Stop();
                        else v.source.Pause();
                    }
                }else{
                    start+=now-pausedAt;end+=now-pausedAt;
                    foreach(var v in voices){
                        if(now<start+v.delay)v.source.PlayScheduled(start+v.delay);
                        else v.source.UnPause();
                    }
                }
            }
        }

        internal PerformanceAudio Perform(string id,float align=-1)
        {
            var take=selahScore.Choose(id);
            if(take==null||MusicMuted||MusicVolume<=0||take.cue.gain<=0)return null;
            var c=take.cue;
            // A defensive accent is scheduled relative to the incoming swing.
            double start=AudioSettings.dspTime+Math.Max(.035f,align-c.impact);
            var play=new PerformanceAudio{cue=c,start=start,end=start};
            foreach(var (clip,level,delay) in take.layers){
                var source=CreateSource(clip.name);
                source.clip=clip;
                source.volume=MusicVolume*c.gain*level;
                source.PlayScheduled(start+delay);
                play.voices.Add((source,c.gain*level,delay));
                play.end=Math.Max(play.end,start+delay+clip.length);
            }
            performances.Add(play);
            return play;
        }

        void MixPerformances()
        {
            if(performances.Count==0&&performanceGain==1)return;
            double now=AudioSettings.dspTime;
            bool audible=false;
            for(int i=performances.Count-1;i>=0;i--){
                var play=performances[i];
                if(!play.paused&&now>=play.end+.05){
                    foreach(var v in play.voices)Destroy(v.source.gameObject);
                    performances.RemoveAt(i);
                    continue;
                }
                if(play.paused)continue;
                // Keep the previous reverb audible under the next phrase.
                play.mix=Mathf.MoveTowards(play.mix,audible?.22f:1,Time.unscaledDeltaTime*5);
                foreach(var v in play.voices)v.source.volume=MusicMuted?0:MusicVolume*v.gain*play.mix;
                if(now>=play.start-.10)audible=true;
            }
            var config=selahScore.sheet;
            float next=Mathf.MoveTowards(performanceGain,audible?config.duck:1,
                Time.unscaledDeltaTime*(1-config.duck)/(audible?config.attack:config.release));
            if(next!=performanceGain){performanceGain=next;ApplyMusicVolume();}
        }

        void OnDestroy()=>selahScore.Clear();
    }
}
