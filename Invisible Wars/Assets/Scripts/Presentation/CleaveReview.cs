#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using T=InvisibleWars.TriviaBattle.Tactical;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        internal bool recordCleave;
        private IEnumerator CleaveCheck()
        {
            TriviaBattle.CompanionQA();
            foreach(string cue in new[]{"CleavePlant","CleaveWhistle","CleaveCrack","CleaveImpact","CleaveDecay"}){
                var audio=Resources.Load<AudioClip>("PrototypeAudio/"+cue);if(!audio)throw new Exception("Missing Cleave audio "+cue);audio.LoadAudioData();
                var data=new float[audio.samples*audio.channels];if(!audio.GetData(data,0)||data.Max(Mathf.Abs)<.01f)throw new Exception("Empty Cleave audio "+cue);
            }
            if(UnityEditor.SessionState.GetBool("IW.CleaveAudioProbe",false)){
                foreach(var type in new[]{typeof(UnityEditor.EditorUtility),typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.AudioUtil")})if(type!=null)foreach(var property in type.GetProperties(System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic))if(property.Name.ToLowerInvariant().Contains("mute"))Debug.Log("Audio editor "+property.Name+"="+property.GetValue(null));
                PrototypeAudio.ReviewCue=cue=>Debug.Log("Audio cue "+cue+" sources "+string.Join(";",UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Where(a=>a.name=="Gameplay Sound Effects").Select(a=>$"active={a.isActiveAndEnabled} mute={a.mute} volume={a.volume}")));
            }
            float listenerVolume=AudioListener.volume;AudioListener.volume=1;
            GameObject reviewListener=null;
            if(!UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Any(a=>a.enabled&&a.gameObject.activeInHierarchy))reviewListener=new GameObject("Cleave review listener",typeof(AudioListener));
            Debug.Log("Cleave audio listeners: "+UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length+"; listener volume before review: "+listenerVolume);

            var library=JsonUtility.FromJson<CleaveLibrary>(Resources.Load<TextAsset>("PrototypeArt/Cleave/CleaveContacts").text);
            if(library.clips.Length!=8)throw new Exception("Cleave must include all eight equipment variants");
            foreach(var clip in library.clips){
                var frames=PrototypeArt.ReadFrames("Cleave/"+clip.prefix+"Cleave",clip.times.Length);
                if(frames.Length!=30||frames.Any(f=>!f)||clip.tip.Length!=frames.Length||clip.bladeBase.Length!=frames.Length)throw new Exception("Cleave frames or contacts missing: "+clip.prefix);
                foreach(var frame in frames)if(!Resources.Load<Texture2D>("Elias/"+frame.name))throw new Exception("Missing Cleave mask: "+frame.name);
            }
            bool motion=reduceStoryMotion;bool background=Application.runInBackground;Application.runInBackground=true;
            try{
                for(int scenario=0;scenario<(UnityEditor.SessionState.GetBool("IW.CleaveAudioProbe",false)?1:11);scenario++){
                    recordCleave=!UnityEditor.SessionState.GetBool("IW.CleaveAudioProbe",false)&&scenario is 0 or 2;
                    reviewHero=HeroOccupation.FutureWarrior;testSeed=37;ReviewFormation(4);
                    foreach(var audio in UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None))if(audio.name=="Gameplay Sound Effects"){audio.mute=false;audio.volume=1;audio.ignoreListenerPause=true;}
                    var t=tactics;t.Defense=false;t.First=true;t.NeedQuestion=true;t.Faith=t.MaxFaith;
                    bool critical=scenario is 2 or 3 or 4,miss=scenario==5;
                    foreach(var foe in t.Foes){foe.HP=foe.Max=80;foe.Guard=critical?1:4;foe.Soak=0;foe.Evade=false;foe.ProtectedBy=null;foe.WardTier=0;}
                    t.Focus=t.Foes[scenario==9?2:scenario==10?3:0];
                    if(scenario==4)foreach(var foe in t.Affected(T.Skill.Cleave))foe.HP=1;
                    if(scenario==7)t.Foes[0].Evade=true;
                    if(scenario==8)t.Focus.ProtectedBy=t.Foes[2];
                    reduceStoryMotion=scenario==6;cleavePlaybackSpeed=scenario is 1 or 3?.5f:1;
                    tactic=T.Skill.Cleave;DisplayTactics();
                    battleStage.SetField(chapter,scenario==10);
                    for(int i=0;i<15;i++)yield return null;
                    var title=ShopText(layoutScreen,"CLEAVE / "+(critical?"CRITICAL":"NORMAL")+" / "+(cleavePlaybackSpeed==.5f?"50% SPEED":"NORMAL SPEED")+(miss?" / INCORRECT":scenario==4?" / DEFEAT":scenario==6?" / REDUCED MOTION":scenario==7?" / DODGE":""),.22f,.94f,.8f,.99f,22,RpgUi.Gold);
                    t.SetQuestion(tactic);t.Resolve(tactic,4,!miss);
                    if(!miss&&scenario<4&&t.CleaveCritical.Any()!=critical)throw new Exception("Cleave critical fixture mismatch");
                    var expected=t.Foes.ToDictionary(x=>x,x=>x.HP);int faith=t.Faith,questions=t.Questions;
                    var actor=cast[t.Hero];var home=actor.Foot;var position=actor.Image.rectTransform.anchoredPosition;
                    feedback=miss?"Incorrect":"Correct";StartCoroutine(PlayTactics());int count=0;bool saw=false;float previousClock=-1;Texture previousPose=null;bool stopped=false;
                    while(playingMoves){
                        if(++count>600)throw new Exception("Cleave playback stalled");
                        if(scenario==0&&count==12){
                            float held=cleaveClock;var frozen=actor.Image.rectTransform.anchoredPosition;Time.timeScale=0;
                            for(int hold=0;hold<5;hold++){yield return null;if(cleaveClock!=held||actor.Image.rectTransform.anchoredPosition!=frozen)throw new Exception("Cleave advanced while paused");}
                            Time.timeScale=1;
                        }
                        if(cleaveClock>=.55f&&cleaveClock<.65f){
                            if(previousClock>=.55f&&previousClock<.65f&&previousPose!=actor.Image.texture)throw new Exception("Cleave local hit-stop advanced the Knight pose");
                            if(Time.timeScale!=1)throw new Exception("Cleave local hit-stop changed global time");stopped=true;
                        }
                        previousClock=cleaveClock;previousPose=actor.Image.texture;
                        saw|=actor.Image.texture&&actor.Image.texture.name.Contains("Cleave_");
                        if(actor.Foot!=home)throw new Exception("Cleave changed formation assignment");
                        yield return count is 12 or 24 or 30 or 33 or 36 or 39 or 45 or 60 or 80?"cleave-"+scenario+"-"+count:null;
                    }
                    if(!stopped)throw new Exception("Missing local hit-stop");
                    if(!reduceStoryMotion&&!saw)throw new Exception("Cleave did not use authored skeleton animation");
                    if(actor.Image.rectTransform.anchoredPosition!=position)throw new Exception("Cleave failed to restore formation");
                    foreach(var pair in expected)if(pair.Key.HP!=pair.Value||meters.TryGetValue(pair.Key,out var meter)&&meter.Hp!=pair.Value)throw new Exception("Cleave changed damage or displayed HP");
                    if(t.Faith!=faith||t.Questions!=questions)throw new Exception("Cleave changed Faith or question count");
                    Destroy(title.gameObject);for(int i=0;i<8;i++)yield return null;
                }
                Debug.Log(UnityEditor.SessionState.GetBool("IW.CleaveAudioProbe",false)?"PASS Cleave single-case audio probe":"PASS Cleave: eight equipment variants, normal/critical at normal/half speed, defeat, incorrect, reduced motion, independent dodge, guard, pause, local hit-stop, staggered targets, night; formation/HP/Faith/questions preserved");
            }finally{PrototypeAudio.ReviewCue=null;AudioListener.volume=listenerVolume;if(reviewListener)Destroy(reviewListener);recordCleave=false;Application.runInBackground=background;Time.timeScale=1;reduceStoryMotion=motion;cleavePlaybackSpeed=1;}
        }
    }
}
#endif
