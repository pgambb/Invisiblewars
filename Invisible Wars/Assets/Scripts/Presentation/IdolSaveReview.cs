#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine.UI;
using System.Reflection;
using UnityEngine;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private IEnumerator IdolAtmosphereCheck()
        {
            const BindingFlags hidden=BindingFlags.NonPublic|BindingFlags.Instance;
            object AudioField(string name)=>typeof(PrototypeAudio).GetField(name,hidden).GetValue(prototypeAudio);
            void Mix()=>typeof(PrototypeAudio).GetMethod("ApplyMusicVolume",hidden).Invoke(prototypeAudio,null);
            var music=(AudioSource)AudioField("idolMusic");
            var combatMusic=(AudioSource)AudioField("combat");
            var originalClip=music.clip;
            var layers=(RawImage[])typeof(BattleStage).GetField("planes",hidden).GetValue(battleStage);
            float volume=prototypeAudio.MusicVolume;bool muted=prototypeAudio.MusicMuted;
            int savedMute=PlayerPrefs.GetInt("MusicMuted",-1);float savedVolume=PlayerPrefs.GetFloat("MusicVolume",-1);
            void CheckTint(float value){
                foreach(var layer in layers)if(!Mathf.Approximately(layer.material.GetFloat("_IdolStrength"),value))
                    throw new Exception("Battle idol tint mismatch: expected="+value+" actual="+layer.material.GetFloat("_IdolStrength"));
            }
            float until=Time.realtimeSinceStartup+1.5f;
            while(Time.realtimeSinceStartup<until)yield return null;
            CheckTint(1);
            if(music.clip!=originalClip||!music.isPlaying||combatMusic.volume>.001f)throw new Exception("Idol battle music interrupted or doubled: playing="+music.isPlaying+" clip="+music.clip+" combat="+combatMusic.volume+" mix="+AudioField("idolMix")+" active="+AudioField("idolActive"));
            // Exercise mute/volume in memory only; never write the player's preferences.
            try{
                typeof(PrototypeAudio).GetProperty("MusicMuted").SetValue(prototypeAudio,false);
                typeof(PrototypeAudio).GetProperty("MusicVolume").SetValue(prototypeAudio,.5f);Mix();
                if(Mathf.Abs(music.volume-.16f)>.002f)throw new Exception("Idol combat volume setting ignored");
                typeof(PrototypeAudio).GetProperty("MusicMuted").SetValue(prototypeAudio,true);Mix();
                if(music.volume!=0||combatMusic.volume!=0)throw new Exception("Idol combat mute ignored");
            }finally{
                typeof(PrototypeAudio).GetProperty("MusicMuted").SetValue(prototypeAudio,muted);
                typeof(PrototypeAudio).GetProperty("MusicVolume").SetValue(prototypeAudio,volume);Mix();
            }
            foreach(BoardChapter field in Enum.GetValues(typeof(BoardChapter))){
                if(!Resources.Load<Texture2D>("Battlefields/"+field))continue;
                foreach(bool night in new[]{false,true}){
                    battleStage.SetField(field,night);CheckTint(1);
                    if(layers[0].material.GetFloat("_Night")!=(night?1:0))throw new Exception("Idol changed night state");
                    yield return "idol-battle-"+field+(night?"-night":"-day");
                    if(night){
                        // Capture the normal night palette as well as the idol overlay.
                        float savedMist=mistStrength;mistStrength=0;
                        battleStage.SetIdolAtmosphere(0,mistTime);
                        yield return "moon-"+field+"-night";
                        mistStrength=savedMist;battleStage.SetIdolAtmosphere(savedMist,mistTime);
                    }
                }
            }
            battleStage.SetField(chapter,run.AtNight);
            ClearFormation();
            CloseBattleView();battle=null;activeEncounter=null;
            prototypeAudio.SetCombat(false);
            int position=music.timeSamples;
            prototypeAudio.SetCombat(true);
            if(music.timeSamples<position||music.clip!=originalClip)throw new Exception("Encounter transition restarted idol music");
            var encounter=run.Encounters.All.First(e=>e!=run.Idol.Bearer&&!e.Defeated);
            StartBattle(encounter);if(enemyIntroPanel.activeSelf)BeginBattle();
            for(int i=0;i<4;i++)yield return null;
            if(tactics==null)throw new Exception("Campaign formation fixture missing");
            CheckTint(1);yield return "idol-formation-active";
            bool reduced=reduceStoryMotion;
            reduceStoryMotion=true;float drift=mistTime;
            for(int i=0;i<4;i++)yield return null;
            if(mistTime!=drift)throw new Exception("Reduced motion idol drift");
            reduceStoryMotion=reduced;
            run.Idol.Shatter();
            until=Time.realtimeSinceStartup+15f;
            while((mistStrength>0||(float)AudioField("idolMix")>0)&&Time.realtimeSinceStartup<until)yield return null;
            CheckTint(0);
            if(idolMist.GetFloat("_Strength")!=0||music.isPlaying||music.volume>.001f)throw new Exception("Idol atmosphere did not clear");
            if(!muted&&volume>0&&combatMusic.volume<=0)throw new Exception("Normal combat music not restored");
            yield return "idol-formation-restored";
            ClearTacticalUI();cast.Clear();tactics=null;reviewing=false;
            CloseBattleView();battle=null;activeEncounter=null;
            StartBattle(null);if(enemyIntroPanel.activeSelf)BeginBattle();
            for(int i=0;i<4;i++)yield return null;
            CheckTint(0);yield return "idol-chapter-restored";
            if(savedMute!=PlayerPrefs.GetInt("MusicMuted",-1)||savedVolume!=PlayerPrefs.GetFloat("MusicVolume",-1))
                throw new Exception("Audio preferences changed");
            UnityEditor.SessionState.EraseBool("IW.AtmosphereAudio");
            Debug.Log("PASS idol atmosphere: chapter and campaign formation, day/night fields, reduced motion, continuous music, mute/volume, shatter restoration and unchanged preferences");
        }
        private IEnumerator IdolSaveCheck()
        {
            string path=Path.GetFullPath(Path.Combine(Application.dataPath,"../../work/idol-save-test/IdolTest.json"));
            var save=JsonUtility.FromJson<CampaignCheckpoint>(File.ReadAllText(path));
            if(!save.TryRead(out var board,out var hero,out var items)||board!=BoardChapter.Genesis||!save.idolPlaytest)
                throw new Exception("Invalid idol reproduction checkpoint");
            save=JsonUtility.FromJson<CampaignCheckpoint>(JsonUtility.ToJson(save));
            save.TryRead(out board,out hero,out items);
            chapterEntry=EntryFromCheckpoint(save,hero,items);
            saveId=null;constructFighting=false;chapter=board;occupation=hero;encounterSeed=save.encounterSeed;
            occupationBackdrop?.SetActive(false);mainTitleMenu.SetActive(false);loadMenu.SetActive(false);
            ResetBoard();RestoreBoardRenderers();boardPanel.SetActive(true);
            if(!run.Idol.Standing||shownIdolDays!=4||mistStrength!=1||idolMist.GetFloat("_Strength")!=1)
                throw new Exception("Loaded test checkpoint did not raise visible idol");
            var audioFlag=typeof(PrototypeAudio).GetField("idolActive",BindingFlags.NonPublic|BindingFlags.Instance);
            if(!(bool)audioFlag.GetValue(prototypeAudio))throw new Exception("Idol music not enabled on load");
            var bearer=run.Idol.Bearer;bearer.RevealProfile();int level=bearer.Level;
            run.Idol.RaiseForPlaytest(run);
            if(level!=bearer.Level||run.Encounters.IdolBearer!=bearer)throw new Exception("Idol init not idempotent");
            for(int i=0;i<55;i++)yield return i==50?"idol-save-active":null;
            StartBattle(bearer);if(enemyIntroPanel.activeSelf)BeginBattle();
            for(int i=0;i<35;i++)yield return i==30?"idol-save-bearer":null;
            if(battleEnemyName!="Idol Bearer"||!run.Idol.Standing)throw new Exception("Idol encounter not reproducible");
            if(tactics?.Foes.Count!=1||tactics.Focus.Data.Rank!=1||Title(tactics.Focus)!="Idol Bearer"||
                !tactics.Options().Any()||battlePanel.activeSelf)
                throw new Exception("Idol Bearer did not enter tactical combat as a solo lieutenant");
            if(UnityEditor.SessionState.GetBool("IW.IdolAtmosphereReview",false)){
                UnityEditor.SessionState.EraseBool("IW.IdolAtmosphereReview");
                var atmosphere=IdolAtmosphereCheck();
                while(atmosphere.MoveNext())yield return atmosphere.Current;
            }
            if(UnityEditor.SessionState.GetBool("IW.GuardianReview",false)){
                UnityEditor.SessionState.EraseBool("IW.GuardianReview");
                ClearFormation();
                BeginLegacyReviewBattle(); // This fixture specifically drives the archived guardian playback.
                foreach(var scenario in new[]{"miss","blocked","hit","victory"}){
                    TickElior();
                    if(!soloElior||battle.Elior==null)throw new Exception("Guardian missing from idol battle");
                    battle.CompanionRoll=new TriviaBattle.AllyRoll(scenario=="miss"?1:4,2,1,1,0);
                    battle.GuardianStrikeDamage=scenario is "hit" or "victory"?2:0;
                    bool victory=scenario=="victory";
                    typeof(TriviaBattle).GetProperty("EnemyHealth").SetValue(battle,victory?0:10);
                    typeof(TriviaBattle).GetProperty("Turn").SetValue(battle,victory?BattleTurn.Victory:BattleTurn.ChooseAction);
                    bool done=false;
                    var home=soloElior.rectTransform.position;
                    IEnumerator Run(){
                        yield return WithVenom(battleStage.Strike(true,false,victory,()=>{},reduced:reduceStoryMotion));
                        done=true;
                    }
                    StartCoroutine(Run());
                    bool seenStrike=false,seenDeparture=false,captured=false;
                    float deadline=Time.realtimeSinceStartup+40;
                    while(!done&&Time.realtimeSinceStartup<deadline){
                        if(praying==soloElior&&Vector3.Distance(home,soloElior.rectTransform.position)>5){
                            seenStrike=true;
                            if(battleStage.FireOpponent.texture.name.EndsWith("Freed"))
                                throw new Exception("Enemy transformed before guardian strike");
                        }
                        if(victory&&battleStage.FireOpponent.texture.name.EndsWith("Freed")&&praying==soloElior)
                            seenDeparture=true;
                        if(seenStrike&&!captured&&queuedGuardianDamage==0){captured=true;yield return "guardian-"+scenario;}
                        else if(seenDeparture&&!captured){captured=true;yield return "guardian-departure";}
                        else yield return null;
                    }
                    if(!done||!seenStrike||queuedGuardianDamage!=0)throw new Exception("Guardian playback incomplete: "+scenario+" done="+done+" strike="+seenStrike+" queued="+queuedGuardianDamage);
                    if(PresentGuardianStrike().MoveNext())throw new Exception("Guardian roll replayed");
                    TickElior();
                    if(victory&&(!seenDeparture||soloElior.gameObject.activeSelf||departedGuardianBattle!=battle))
                        throw new Exception("Guardian departure did not persist");
                    if(!victory&&Vector3.Distance(home,soloElior.rectTransform.position)>.01f)
                        throw new Exception("Guardian did not return to formation");
                    yield return "guardian-"+scenario+"-complete";
                }
                Debug.Log("PASS guardian graphics: miss, blocked, hit, lethal strike before transformation, departure and no replay");
            }
            save.chapter=nameof(BoardChapter.Noah);
            if(EntryFromCheckpoint(save,hero,items).IdolPlaytest)throw new Exception("Test flag leaked beyond Genesis");
            save.chapter=nameof(BoardChapter.Genesis);save.idolPlaytest=false;
            if(EntryFromCheckpoint(save,hero,items).IdolPlaytest)throw new Exception("Normal save acquired test flag");
            if(new BoardRun(save.encounterSeed).Idol.Standing)throw new Exception("Normal board starts with idol");
            Debug.Log("PASS idol test checkpoint: JSON roundtrip, normal load mapping, active bearer, gray board, music, encounter, idempotence and ordinary-save isolation");
        }
    }
}
#endif
