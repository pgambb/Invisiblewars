using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace InvisibleWars.Editor
{
    // Renders the live campaign UI with synthetic battles; never loads a player save.
    [InitializeOnLoad]
    public static partial class CombatVisualReview
    {
        const string Key="InvisibleWars.VisualReview";
        const BindingFlags F=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
        static readonly string Folder=Path.GetFullPath(Environment.GetEnvironmentVariable("IW_VISUAL_REVIEW_DIR") ??
            Path.Combine(Application.dataPath,"../../work/balance-v2/visual-review"));
        static readonly string[] Cases={"knight-melee","knight-night","knight-four","knight-three","knight-rain","scholar-projectile","archaeologist-block","minister-shield",
            "minister-power","archaeologist-power","prodigal-power","prodigal-block","prodigal-attack","prodigal-skills","aid-attack","aid-rescue","question","question-expanded","knight-angel","knight-angel-low","knight-angel-mid","gather-attack","altar-siege","altar-charge","question-verse"};
        static int index;
        static double started, ready;
        static bool prepared;
        static System.Collections.IEnumerator mouseCheck, playbackCheck;
        static CombatVisualReview()
        {
            if(SessionState.GetBool(Key,false)) Isolate();
            EditorApplication.update+=Tick;
        }
        const string FearKey="InvisibleWars.FearLightingReview";
        public static void FearLighting()
        {
            SessionState.SetBool(FearKey,true);
            Run();
        }
        static System.Collections.IEnumerator CheckFearLighting(BoardPrototypeController c)
        {
            Set(c,"chapter",BoardChapter.Noah);
            Set(c,"constructChapter",BoardChapter.Noah);
            Prepare(c,"minister-hewer-ready");
            var stage=(BattleStage)Get(c,"battleStage");
            var fight=(TriviaBattle)Get(c,"battle");
            if((BasicEnemy)Get(c,"battleOpponent")!=BasicEnemy.Hewer) throw new Exception("Expected Noah Hewer");
            Set(fight,"localFear",Get(fight,"fearCapacity"));
            var enemy=(RawImage)Get(stage,"enemy");
            var aura=(RawImage)Get(stage,"enemyAura");
            void Check(bool expected,string state)
            {
                Call(stage,"CastLighting",fight);
                if(Get(stage,"corruption")==null || (enemy.material==(Material)Get(stage,"corruption"))!=expected ||
                   aura.gameObject.activeSelf!=expected)throw new Exception("Fear lighting mismatch during "+state);
            }
            yield return null;
            Check(false,"full Fear on hero turn");
            Capture(c,"noah-idle",1280,720);
            Set(fight,"EnemyAction",true);
            Check(false,"normal enemy strike");
            Set(fight,"TableMove",FearSpecial.TwinCut);
            stage.ReadyFear(FearSpecial.TwinCut);
            Check(true,"readied move");
            Hide(Get(c,"battlePanel"));
            Capture(c,"noah-charging",1280,720);
            Set(fight,"TableMove",FearSpecial.None);
            Check(false,"cancelled move");
            Set(fight,"TableMove",FearSpecial.TwinCut);
            stage.ReadyFear(FearSpecial.TwinCut);
            Check(true,"second move");
            Set(stage,"striking",true);
            var freeing=(System.Collections.IEnumerator)Call(stage,"FreeVillager");
            while(freeing.MoveNext())
            {
                Check(false,"rescue");
                yield return null;
            }
            Set(fight,"Turn",BattleTurn.Victory);
            Set(stage,"striking",false);
            Check(false,"victory");
            if(!enemy.texture || enemy.texture!=(Texture)Get(stage,"freedVillager"))throw new Exception("Villager absent");
            Hide(Get(c,"battlePanel"));
            Call(c,"RefreshSiege");
            Capture(c,"noah-rescued",1280,720);
            Debug.Log("PASS Noah Hewer lighting, active and cancelled Fear, rescue and victory");
        }
        const string TacKey="IW.TacticalFilm";
        static UnityEditor.Media.MediaEncoder movie;
        public static void ScholarBlock(){
            SessionState.SetBool("IW.ScholarBlock",true);
            CommandFeedback();
        }
        public static void CommandFeedback(){
            SessionState.SetBool("IW.Feedback",true);
            Tactical();
        }
        public static void BowReview()
        {
            SessionState.SetBool("IW.BowReview",true);
            Tactical();
        }
        public static void SoloDecoy()
        {
            SessionState.SetBool("IW.SoloDecoy",true);
            Tactical();
        }
        public static void ScholarCampaign(){SessionState.SetBool("IW.ScholarCampaign",true);Ward();}
        public static void JudgmentDemo()
        {
            TriviaBattle.JudgmentQA();
            SessionState.SetBool(LayoutTest,true);
            SessionState.SetBool("IW.Judgment",true);
            Tactical();
        }
        static System.Collections.IEnumerator JudgmentFilm(BoardPrototypeController c)
        {
            SessionState.EraseBool("IW.Judgment");
            int previousRate=Time.captureFramerate;
            Time.captureFramerate=30;
            const int frameSamples=48000/30;
            var format=new UnityEditor.Media.AudioTrackAttributes{sampleRate=new UnityEditor.Media.MediaRational(48000),channelCount=2,language="eng"};
            // Render the exact one-shots scheduled by the live sound hooks.
            // Batch audio devices can be silent. Keep campaign music out of this track.
            int sample=0;
            float peak=0;
            var mix=new float[320*frameSamples];
            var cues=new System.Collections.Generic.HashSet<string>();
            PrototypeAudio.JudgmentReviewAudio=(clip,volume)=>{
                cues.Add(clip.name);
                float[] data=new float[clip.samples];
                clip.GetData(data,0);
                for(int i=0;i<data.Length&&i+sample<mix.Length;i++)mix[sample+i]+=volume*data[i];
            };
            var check=(System.Collections.IEnumerator)Call(c,"JudgmentCheck");
            try
            {
                using(movie=new UnityEditor.Media.MediaEncoder(Path.Combine(Folder,"Chains-of-Judgment.mp4"),
                    new UnityEditor.Media.VideoTrackAttributes{width=1280,height=720,frameRate=new UnityEditor.Media.MediaRational(30),includeAlpha=false},format))
                {
                    while(check.MoveNext())
                    {
                        int frame=(int)check.Current;
                        if(frame<318)Capture(c,"tactical-film",1280,720);
                        if(frame is 14 or 41 or 70 or 79 or 88 or 102 or 108 or 133 or 181 or 238 or 272 or 307 or 318)
                            Capture(c,"judgment-"+frame,1280,720);
                        if(frame is 41 or 133){
                            Capture(c,"judgment-"+frame,1024,768);
                            Capture(c,"judgment-"+frame,2560,1080);
                        }
                        if(frame<318)
                        {
                            using var buffer=new Unity.Collections.NativeArray<float>(frameSamples*2,Unity.Collections.Allocator.Temp);
                            var audio=buffer;
                            for(int i=0;i<frameSamples;i++)
                            {
                                float v=mix[sample++];
                                peak=Mathf.Max(peak,Mathf.Abs(v));
                                audio[2*i]=audio[2*i+1]=v;
                            }
                            movie.AddSamples(audio);
                        }
                        int last=Time.frameCount;
                        while(Time.frameCount==last)yield return null;
                    }
                }
                Debug.Log("Judgment audio peak "+peak+" "+string.Join(", ",cues));
                if(peak<.001f)throw new Exception("Silent Judgment recording");
            }
            finally
            {
                PrototypeAudio.JudgmentReviewAudio=null;
                Time.captureFramerate=previousRate;
                SessionState.EraseBool(LayoutTest);
            }
        }
        public static void JudgmentLayoutDemo()
        {
            TriviaBattle.JudgmentQA();
            TriviaBattle.InitiativeQA();
            SessionState.SetBool(LayoutTest,true);
            SessionState.SetBool("IW.JudgmentLayouts",true);
            Tactical();
        }
        public static void NeboBalance()
        {
            BoardPrototypeController.NeboTrials();
            ArmorRules();
        }
        public static void ArmorRules()
        {
            TriviaBattle.ArmorQA();
            TriviaBattle.DefenseFaithQA();
            TriviaBattle.InitiativeQA();
            TriviaBattle.JudgmentQA();
            EditorApplication.Exit(0);
        }
        public static void JudgmentRules()
        {
            TriviaBattle.JudgmentQA();
            EditorApplication.Exit(0);
        }
        public static void ManuscriptDemo()
        {
            SessionState.SetBool(LayoutTest,true);
            SessionState.SetBool("IW.ManuscriptMotion",true);
            Tactical();
        }
        public static void ScriptureDemo(){SessionState.SetBool("IW.ScriptureReview",true);Tactical();}
        public static void BookOrderDemo(){SessionState.SetBool("IW.BookOrder",true);Tactical();}
        public static void NightThiefDemo(){SessionState.SetBool("IW.NightThief",true);Tactical();}
        public static void IdolAtmosphereDemo(){SessionState.SetBool("IW.IdolAtmosphereReview",true);SessionState.SetBool("IW.AtmosphereAudio",true);IdolSaveDemo();}
        public static void GuardianIdolDemo(){SessionState.SetBool("IW.GuardianReview",true);IdolSaveDemo();}
        public static void IdolSaveDemo(){SessionState.SetBool("IW.IdolSave",true);Tactical();}
        public static void TeamDemo(){SessionState.SetBool("IW.TeamDemo",true);Ward();}
        public static void CastOutDemo(){SessionState.SetBool("IW.CastOut",true);Ward();}
        public static void MinisterDemo(){SessionState.SetBool("IW.Minister",true);Ward();}
        public static void BossDemo(){SessionState.SetBool("IW.BossDemo",true);Ward();}
        public static void FlurryDemo(){SessionState.SetBool("IW.FlurryDemo",true);Ward();}
        public static void RoarDemo(){SessionState.SetBool("IW.RoarDemo",true);Ward();}
        public static void StunDemo(){SessionState.SetBool("IW.StunDemo",true);Ward();}
        public static void CleaveAudioProbe(){SessionState.SetBool("IW.CleaveAudioProbe",true);CleaveDemo();}
        public static void FinaleDemo(){SessionState.SetBool("IW.FinaleDemo",true);Ward();}
        public static void CleaveDemo(){Application.runInBackground=true;Application.targetFrameRate=120;QualitySettings.vSyncCount=0;SessionState.SetBool("IW.CleaveDemo",true);Ward();}
        public static void SpearDemo(){SessionState.SetBool("IW.SpearDemo",true);Ward();}
        public static void SwingingLogDemo(){SessionState.SetBool("IW.SwingingLog",true);Ward();}
        public static void CombatDockDemo(){SessionState.SetBool("IW.CombatDock",true);Ward();}
        public static void TravelRollDemo(){SessionState.SetBool("IW.TravelRoll",true);Ward();}
        public static void TravelRollDebugDemo(){SessionState.SetBool("IW.TravelRollDebug",true);Ward();}
        public static void ArchaeologistDodgeDemo(){SessionState.SetBool("IW.ArchaeologistDodge",true);Ward();}
        public static void PilfererRulesDemo(){TriviaBattle.PilfererRulesQA();PilfererDemo();}
        public static void PilfererDemo(){SessionState.SetBool("IW.PilfererDemo",true);Ward();}
        public static void WaveDemo(){SessionState.SetBool("IW.WaveDemo",true);Ward();}
        public static void DanielCampaign(){SessionState.SetBool("IW.DanielCampaign",true);Ward();}
        public static void EscortDemo(){SessionState.SetBool("IW.EscortDemo",true);Ward();}
        public static void CompanionDice(){SessionState.SetBool("IW.RollReview",true);Ward();}
        public static void WhiteSerpent(){SessionState.SetBool("IW.Serpent",true);Ward();}
        public static void FireRain(){SessionState.SetBool("IW.Rain",true);Ward();}
        public static void Elior(){SessionState.SetBool("IW.Elior",true);Ward();}
        public static void Ward()
        {
            SessionState.SetBool("IW.Ward",true);
            SessionState.SetBool("IW.Feedback",true);
            Tactical();
        }
        public static void FaultLine()
        {
            SessionState.SetBool("IW.FaultLine",true);
            SessionState.SetBool("IW.Feedback",true);
            Tactical();
        }
        public static void Decoy()
        {
            SessionState.SetBool("IW.Decoy",true);
            SessionState.SetBool("IW.Feedback",true);
            Tactical();
        }
        public static void TradeSupport()
        {
            SessionState.SetBool("IW.TradeSupport",true);
            Tactical();
        }
        public static void BossHud()
        {
            SessionState.SetBool("IW.BossHud",true);
            Tactical();
        }
        public static void NightShadow()
        {
            BoardPrototypeController.DarknessRulesQA();
            TriviaBattle.DarknessCombatQA();
            TriviaBattle.CampaignEscortQA();
            SessionState.SetBool("IW.NightShadow",true);
            CampaignTactical();
        }
        public static void TacticalHud()
        {
            PlayerPrefs.DeleteKey(ReviewPrefs);
            SessionState.SetBool(LayoutTest,true);
            SessionState.SetBool("IW.HudReview",true);
            Tactical();
        }
        private static System.Collections.IEnumerator HudReview(BoardPrototypeController c)
        {
            var reactions=(System.Collections.IEnumerator)Call(c,"ReactionReview");
            while(reactions.MoveNext())
            {
                if(reactions.Current is string shot)
                    foreach(int width in new[]{1280,1920})Capture(c,shot,width,width*9/16);
                yield return null;
            }
            foreach(var key in new[]{"duel","four","companions","eight","hover","selected","defense","attack","scholar","minister","knight","archaeologist","prodigal","gifts","orders","reactions"})
            {
                Call(c,"HudCase",key);
                int now=Time.frameCount;
                while(Time.frameCount<=now+3)yield return null;
                foreach(int width in new[]{1280,1920,2560})Capture(c,"hud-"+key,width,width*9/16);
                if(key is "knight" or "scholar" or "minister" or "archaeologist" or "prodigal")
                {
                    Call(c,"CheckHeroLayout",key,true);
                    yield return null;
                    Capture(c,"hero-"+key+"-arrange",1280,720);
                    Call(c,"CheckHeroLayout",key,false);
                    yield return null;
                }
            }
            var support=(System.Collections.IEnumerator)Call(c,"SupportPhaseCheck");
            while(support.MoveNext())yield return null;
            Call(c,"HudArrange",false);
            int start=Time.frameCount;
            while(Time.frameCount<=start+4)yield return null;
            Capture(c,"tactical-arrange",1920,1080);
            Call(c,"HudArrange",true);
            PlayerPrefs.DeleteKey(ReviewPrefs);SessionState.EraseBool(LayoutTest);
        }
        public static void CampaignCompanions()
        {
            SessionState.SetBool("IW.CompanionTest",true);
            CampaignTactical();
        }
        public static void CampaignTactical()
        {
            SessionState.SetBool("IW.CampaignTactical",true);
            Tactical();
        }
        public static void TacticalSmoke()
        {
            SessionState.SetBool("InvisibleWars.PlayConstruct",true);
            SessionState.SetBool("IW.TacticalSmoke",true);
            Tactical();
        }
        public static void WatchChainDemo(){
            SessionState.SetBool("IW.WatchChain",true);
            Tactical();
        }
        static System.Collections.IEnumerator WatchChainFrames(BoardPrototypeController c){
            var check=(System.Collections.IEnumerator)Call(c,"WatchChainCheck");
            int lastFrame=-1;
            while(true){
                if(lastFrame==Time.frameCount){yield return null;continue;}
                lastFrame=Time.frameCount;
                if(!check.MoveNext())break;
                if(check.Current is string stamp){
                    Capture(c,stamp,1280,720);
                    if(stamp.Contains("-four-")||stamp.Contains("Warning-0.0")){
                        Capture(c,stamp+"-classic",1024,768);
                        Capture(c,stamp+"-wide",2560,1080);
                        Capture(c,stamp+"-qhd",2560,1440);
                    }
                }
                yield return null;
            }
            SessionState.EraseBool("IW.WatchChain");
        }
        public static void Tactical(){SessionState.SetBool(TacKey,true);Run();}
        public static void WidowOilDemo(){SessionState.SetBool("IW.WidowOil",true);Tactical();}
        private const string GuideReviewKey = "IW.GuideReview";

        public static void GameGuideDemo()
        {
            SessionState.SetBool(LayoutTest, true);
            SessionState.SetBool(GuideReviewKey, true);
            Run();
        }

        private static System.Collections.IEnumerator ReviewGameGuide(BoardPrototypeController c)
        {
            Hide(Get(c, "occupationBackdrop"));
            Call(c, "RestoreBoardRenderers");
            ((GameObject)Get(c, "boardPanel")).SetActive(true);
            yield return null;

            void Check(bool condition, string description)
            {
                if (!condition) throw new Exception("Game guide: " + description);
            }

            var menu = (Button)Get(c, "exitButton");
            menu.onClick.Invoke();
            ((Button)Get(c, "guideMenuButton")).onClick.Invoke();
            var frame = (RectTransform)Get(c, "gameGuide");
            var body = (TMPro.TMP_Text)Get(c, "guideBody");
            var sections = (Button[])Get(c, "guideSections");
            var scroll = (ScrollRect)Get(c, "guideScroll");
            Check(frame.gameObject.activeInHierarchy, "Menu opens the guide.");
            Check(sections.Length == 12, "Five topics and seven heroes are available.");
            string[] expected = { "What is Invisible Wars?", "335,000 XP", "Soak", "Repair Kit", "Mount Nebo",
                "Cleave", "Breaking Strike", "Swinging Log", "Cast Out", "Chains of Judgment", "Grand Finale", "Burden Bearer" };
            for (int i = 0; i < sections.Length; i++)
            {
                sections[i].onClick.Invoke();
                Check(body.text.Contains(expected[i], StringComparison.Ordinal), $"Section {i + 1} displays its own article.");
                Check(scroll.verticalNormalizedPosition > .99f, $"Section {i + 1} starts at the top.");
                Check(UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject == sections[i].gameObject, "Section gets focus.");
                if (i is 0 or 9 or 11)
                    foreach (var size in new[] { new Vector2Int(1024, 768), new Vector2Int(1280, 720) })
                        Capture(c, "window-guide-" + i, size.x, size.y);
            }
            Check(scroll.content.rect.height > scroll.viewport.rect.height, "Long hero article extends into the scroll area.");
            scroll.verticalNormalizedPosition = 0f;
            Check(scroll.verticalNormalizedPosition < .01f, "The player can reach the last entry.");
            ((Button)Get(c, "guideBack")).onClick.Invoke();
            Check(!frame.gameObject.activeInHierarchy && (bool)Get(c, "MenuIsOpen"), "Back keeps the main menu open.");
            Check(UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject == ((Button)Get(c, "guideMenuButton")).gameObject,
                "Back restores focus to Game guide.");
            Call(c, "CloseExitMenu");

            var guidePart = Enum.Parse(typeof(BoardPrototypeController).GetNestedType("LayoutPart", F), "Guide");
            var layout = Get(c, "layout");
            var positions = (Vector2[])Get(layout, "positions");
            int index = Convert.ToInt32(guidePart);
            var old = new Vector2[positions.Length - 1];
            Array.Copy(positions, old, old.Length);
            old[3] = new Vector2(.21f, .63f);
            Set(layout, "positions", old);
            Call(c, "ReadLayout", JsonUtility.ToJson(layout));
            var migrated = (Vector2[])Get(Get(c, "layout"), "positions");
            Check(migrated.Length == positions.Length && migrated[3] == old[3], "Old positions survive layout migration.");
            Check(migrated[index] == Vector2.one * .5f, "New guide gets a centered default.");
            menu.onClick.Invoke();
            Set(c, "editingPart", guidePart);
            ((Button)Get(c, "arrangeButton")).onClick.Invoke();
            var guidePreview = ((RectTransform[])Get(c, "samples"))[index];
            Check(guidePreview.gameObject.activeInHierarchy, "Arrange UI shows the guide as its own window.");
            Capture(c, "window-guide-arrange", 1280, 720);
            Call(c, "CloseLayoutEditor");
            Call(c, "CloseExitMenu");
            Check(guidePreview.GetComponentsInChildren<Button>(true).Length >= sections.Length, "Arrange UI includes an inert guide preview.");

            var run = Get(c, "run");
            Set(run, "SimulationLevel", 6);
            Set(c, "occupation", HeroOccupation.BibleScholar);
            string scholar = (string)Call(c, "CharacterAbilities");
            Check(scholar.Contains("Chains of Judgment") && scholar.Contains("Word of Power"), "Scholar Character page includes both abilities.");
            Set(c, "occupation", HeroOccupation.Watchman);
            string watchman = (string)Call(c, "CharacterAbilities");
            Check(watchman.Contains("Greater Stand Firm") && watchman.Contains("Second Wind") && watchman.Contains("Lv 13 · Locked"),
                "Watchman Character page shows learned and future skills.");
            Debug.Log("PASS gameplay guide, seven hero pages, Character skills, focus, scroll, and Arrange UI migration.");
        }

        public static void WindowLayoutDemo()
        {
            SessionState.SetBool(LayoutTest,true);
            SessionState.SetBool("IW.WindowLayout",true);
            Tactical();
        }
        public static void InitiativeDemo(){SessionState.SetBool("IW.Initiative",true);Tactical();}
        public static void DefenseFaithDemo(){SessionState.SetBool("IW.DefenseFaith",true);Tactical();}
        public static void CampaignMigration(){SessionState.SetBool("IW.CampaignMigration",true);Tactical();}
        static System.Collections.IEnumerator TacticalFilm(BoardPrototypeController c)
        {
            int last=Time.frameCount;
            if(SessionState.GetBool("IW.JudgmentLayouts",false)){
                SessionState.EraseBool("IW.JudgmentLayouts");
                Time.captureFramerate=30;
                var series=(System.Collections.IEnumerator)Call(c,"JudgmentWindows");
                while(series.MoveNext())
                {
                    if(series.Current is string label)
                        foreach(int width in new[]{1024,1280,2560})Capture(c,"judgment-layout-"+label,width,width==1024?768:width==1280?720:1080);
                    yield return null;
                }
                SessionState.EraseBool(LayoutTest);
                yield break;
            }
            if(SessionState.GetBool("IW.Judgment",false)){
                var film=JudgmentFilm(c);
                while(film.MoveNext())yield return null;
                yield break;
            }
            if(SessionState.GetBool("IW.ManuscriptMotion",false))
            {
                SessionState.EraseBool("IW.ManuscriptMotion");
                var check=(System.Collections.IEnumerator)Call(c,"CheckManuscriptMotion");
                int previousRate=Time.captureFramerate;
                Time.captureFramerate=30;
                try
                {
                    using(movie=new UnityEditor.Media.MediaEncoder(Path.Combine(Folder,"Manuscript.mp4"),
                        new UnityEditor.Media.VideoTrackAttributes{width=1280,height=720,frameRate=new UnityEditor.Media.MediaRational(30),includeAlpha=false}))
                    {
                        while(check.MoveNext())
                        {
                            int frame=(int)check.Current;
                            Capture(c,"tactical-film",1280,720);
                            if(frame is 3 or 22 or 41 or 89 or 127 or 173)Capture(c,"motion-"+frame,1280,720);
                            last=Time.frameCount;
                            while(Time.frameCount==last)yield return null;
                        }
                    }
                }
                finally
                {
                    (check as IDisposable)?.Dispose();
                    Time.captureFramerate=previousRate;
                    SessionState.EraseBool(LayoutTest);
                }
                yield break;
            }
            if(SessionState.GetBool("IW.WindowLayout",false))
            {
                SessionState.EraseBool("IW.WindowLayout");
                var check=(System.Collections.IEnumerator)Call(c,"WindowLayoutCheck");
                while(check.MoveNext())
                {
                    if(check.Current is string shot)
                        foreach(var size in new[]{new Vector2Int(1024,768),new Vector2Int(1280,720),new Vector2Int(2560,1080)})
                            Capture(c,"window-"+shot,size.x,size.y);
                    yield return null;
                }
                PlayerPrefs.DeleteKey(ReviewPrefs);
                SessionState.EraseBool(LayoutTest);
                yield break;
            }
            if(SessionState.GetBool("IW.Initiative",false))
            {
                SessionState.EraseBool("IW.Initiative");
                var check=(System.Collections.IEnumerator)Call(c,"InitiativeCheck");
                while(check.MoveNext())
                {
                    if(check.Current is string shot)
                    {
                        Capture(c,"initiative-"+shot,1280,720);
                        Capture(c,"initiative-"+shot,1024,768);
                    }
                    yield return null;
                }
                yield break;
            }
            bool oil=SessionState.GetBool("IW.WidowOil",false);
            if(oil || SessionState.GetBool("IW.DefenseFaith",false))
            {
                SessionState.EraseBool(oil?"IW.WidowOil":"IW.DefenseFaith");
                var check=(System.Collections.IEnumerator)Call(c,oil?"WidowOilCheck":"DefenseFaithCheck");
                while(check.MoveNext())
                {
                    if(check.Current is string shot)Capture(c,"defense-faith-"+shot,1280,720);
                    yield return null;
                }
                yield break;
            }
            if(SessionState.GetBool("IW.CampaignMigration",false))
            {
                SessionState.EraseBool("IW.CampaignMigration");
                foreach(var method in new[]{"CampaignMigrationCheck","CampaignBossCheck"})
                {
                    var check=(System.Collections.IEnumerator)Call(c,method);
                    while(check.MoveNext())
                    {
                        if(check.Current is string shot)Capture(c,shot,1280,720);
                        yield return null;
                    }
                }
                yield break;
            }
            if(SessionState.GetBool("IW.ScriptureReview",false)){
                SessionState.EraseBool("IW.ScriptureReview");Time.captureFramerate=30;
                var check=(System.Collections.IEnumerator)Call(c,"ScriptureReviewCheck");
                while(check.MoveNext()){
                    if(check.Current is string shot)Capture(c,shot,1280,720);
                    int frame=Time.frameCount;while(Time.frameCount==frame)yield return null;
                }
                yield break;
            }

            if(SessionState.GetBool("IW.BookOrder",false)){
                SessionState.EraseBool("IW.BookOrder");Time.captureFramerate=30;
                var check=(System.Collections.IEnumerator)Call(c,"BookOrderCheck");
                while(check.MoveNext()){
                    if(check.Current is string shot)foreach(int width in new[]{1280,1920,2560})Capture(c,shot,width,width*9/16);
                    yield return null;
                }
                yield break;
            }
            if(SessionState.GetBool("IW.NightThief",false)){
                SessionState.EraseBool("IW.NightThief");
                Time.captureFramerate=30;
                var check=(System.Collections.IEnumerator)Call(c,"NightThiefCheck");
                while(check.MoveNext()){
                    if(check.Current is string shot){Capture(c,shot,1280,720);Capture(c,shot,1920,1080);Capture(c,shot,2560,1440);}
                    int frame=Time.frameCount;
                    while(Time.frameCount==frame)yield return null;
                }
                yield break;
            }
            if(SessionState.GetBool("IW.IdolSave",false))
            {
                SessionState.EraseBool("IW.IdolSave");
                Time.captureFramerate=30;
                var check=(System.Collections.IEnumerator)Call(c,"IdolSaveCheck");
                while(check.MoveNext()){
                    if(check.Current is string shot)Capture(c,shot,1280,720);
                    int frame=Time.frameCount;
                    while(Time.frameCount==frame)yield return null;
                }
                yield break;
            }
            if(SessionState.GetBool("IW.TradeSupport",false))
            {
                SessionState.EraseBool("IW.TradeSupport");
                var check=(System.Collections.IEnumerator)Call(c,"TradeSupportReview");
                while(check.MoveNext())
                {
                    if(check.Current is string shot)Capture(c,shot,1280,720);
                    yield return null;
                }
                yield break;
            }
            if(SessionState.GetBool("IW.BowReview",false))
            {
                SessionState.EraseBool("IW.BowReview");
                Time.captureFramerate=30;
                var check=(System.Collections.IEnumerator)Call(c,"CheckBow");
                while(check.MoveNext())
                {
                    if(check.Current is string shot)Capture(c,shot,1280,720);
                    yield return null;
                }
                Time.captureFramerate=0;
                yield break;
            }
            if(SessionState.GetBool("IW.SoloDecoy",false))
            {
                SessionState.EraseBool("IW.SoloDecoy");
                Time.captureFramerate=20;
                var test=(System.Collections.IEnumerator)Call(c,"CheckSoloDecoy");
                while(true)
                {
                    while(last==Time.frameCount)yield return null;
                    last=Time.frameCount;
                    if(!test.MoveNext())break;
                    if(test.Current is string shot)Capture(c,shot,1280,720);
                    yield return null;
                }
                yield break;
            }
            if(SessionState.GetBool("IW.BossHud",false))
            {
                SessionState.EraseBool("IW.BossHud");
                var boss=(System.Collections.IEnumerator)Call(c,"BossHudCheck");
                while(boss.MoveNext())
                {
                    if(boss.Current is string shot){
                        Capture(c,shot,1280,720);
                        Capture(c,shot,1920,1080);
                    }
                    yield return null;
                }
                var lash=(System.Collections.IEnumerator)Call(c,"CheckCampaignWhip");
                while(lash.MoveNext())
                {
                    if(lash.Current is string shot)Capture(c,shot,1280,720);
                    yield return null;
                }
                yield break;
            }
            if(SessionState.GetBool("IW.NightShadow",false))
            {
                SessionState.EraseBool("IW.NightShadow");
                var board=(BoardRun)Get(c,"run");
                Set(board,"EdenMinutes",21*60);
                Set(board,"SimulationLevel",2);
                Call(c,"UpdateNightLight");
                var watchers=Get(board,"Encounters");
                var available=board.Encounters.All.First(e=>!e.Defeated&&e!=(BoardEncounter)Get(watchers,"NightThief"));
                var location=available.Space;Call(available,"Defeat");
                Call(watchers,"PlaceDarkness",location,"RoaringLion",2);
                Call(c,"UpdateNightLight");
                var wanderer=Get(watchers,"NightShadow");
                Set(wanderer,"<Enemy>k__BackingField",BasicEnemy.FutureThug);
                var test=(System.Collections.IEnumerator)Call(c,"CheckNightShadow");
                while(test.MoveNext())
                {
                    if(test.Current is string shot)
                    {
                        last=Time.frameCount;
                        while(Time.frameCount<last+6)yield return null;
                        if(shot.StartsWith("hud-"))Capture(c,shot,2560,1440);
                        else if(!shot.StartsWith("lion-"))
                        {
                            var stage=Get(c,"battleStage");
                            foreach(string name in new[]{"playerShade","foeShade"})
                                if(!((RawImage)Get(stage,name)).isActiveAndEnabled)throw new Exception("Hidden "+name);
                        }
                        Capture(c,shot,1920,1080);
                    }
                    yield return null;
                }
                Prepare(c,"altar-siege");
                var siegeCheck=(System.Collections.IEnumerator)Call(c,"CheckDarknessSiege");
                while(siegeCheck.MoveNext()){
                    if(siegeCheck.Current is string shot)Capture(c,shot,1280,720);
                    yield return null;
                }
                yield break;
            }
            if(SessionState.GetBool("IW.Feedback",false))
            {
                Time.captureFramerate=20;
                bool guard=SessionState.GetBool("IW.ScholarBlock",false);
                SessionState.EraseBool("IW.ScholarBlock");
                bool scholarCampaign=SessionState.GetBool("IW.ScholarCampaign",false);SessionState.EraseBool("IW.ScholarCampaign");
                bool teamDemo=SessionState.GetBool("IW.TeamDemo",false);SessionState.EraseBool("IW.TeamDemo");
                bool castDemo=SessionState.GetBool("IW.CastOut",false);SessionState.EraseBool("IW.CastOut");
                bool ministerDemo=SessionState.GetBool("IW.Minister",false);SessionState.EraseBool("IW.Minister");
                bool bossDemo=SessionState.GetBool("IW.BossDemo",false);SessionState.EraseBool("IW.BossDemo");
                bool flurryDemo=SessionState.GetBool("IW.FlurryDemo",false);SessionState.EraseBool("IW.FlurryDemo");
                bool roarDemo=SessionState.GetBool("IW.RoarDemo",false);SessionState.EraseBool("IW.RoarDemo");
                bool combatDock=SessionState.GetBool("IW.CombatDock",false);SessionState.EraseBool("IW.CombatDock");
                bool travelRoll=SessionState.GetBool("IW.TravelRoll",false);SessionState.EraseBool("IW.TravelRoll");
                bool travelDebug=SessionState.GetBool("IW.TravelRollDebug",false);SessionState.EraseBool("IW.TravelRollDebug");
                bool stunDemo=SessionState.GetBool("IW.StunDemo",false);SessionState.EraseBool("IW.StunDemo");
                bool finaleDemo=SessionState.GetBool("IW.FinaleDemo",false);SessionState.EraseBool("IW.FinaleDemo");
                if(finaleDemo)Time.captureFramerate=30;
                bool cleaveProbe=SessionState.GetBool("IW.CleaveAudioProbe",false);
                bool cleaveDemo=SessionState.GetBool("IW.CleaveDemo",false);SessionState.EraseBool("IW.CleaveDemo");if(cleaveDemo)Time.captureFramerate=60;
                bool spearDemo=SessionState.GetBool("IW.SpearDemo",false);SessionState.EraseBool("IW.SpearDemo");
                bool swingingLog=SessionState.GetBool("IW.SwingingLog",false);SessionState.EraseBool("IW.SwingingLog");
                bool archaeologistDodge=SessionState.GetBool("IW.ArchaeologistDodge",false);SessionState.EraseBool("IW.ArchaeologistDodge");
                bool pilfererDemo=SessionState.GetBool("IW.PilfererDemo",false);SessionState.EraseBool("IW.PilfererDemo");
                bool waveDemo=SessionState.GetBool("IW.WaveDemo",false);SessionState.EraseBool("IW.WaveDemo");
                bool daniel=SessionState.GetBool("IW.DanielCampaign",false);SessionState.EraseBool("IW.DanielCampaign");
                bool escortDemo=SessionState.GetBool("IW.EscortDemo",false);SessionState.EraseBool("IW.EscortDemo");
                bool rollReview=SessionState.GetBool("IW.RollReview",false);SessionState.EraseBool("IW.RollReview");
                bool snake=SessionState.GetBool("IW.Serpent",false);SessionState.EraseBool("IW.Serpent");
                bool rain=SessionState.GetBool("IW.Rain",false);
                SessionState.EraseBool("IW.Rain");
                bool elior=SessionState.GetBool("IW.Elior",false);
                SessionState.EraseBool("IW.Elior");
                bool ward=SessionState.GetBool("IW.Ward",false);
                SessionState.EraseBool("IW.Ward");
                bool pit=SessionState.GetBool("IW.FaultLine",false);
                SessionState.EraseBool("IW.FaultLine");
                bool decoy=SessionState.GetBool("IW.Decoy",false);
                SessionState.EraseBool("IW.Decoy");
                var test=(System.Collections.IEnumerator)Call(c,finaleDemo?"FinaleCheck":castDemo?"CastOutCheck":ministerDemo?"MinisterCheck":bossDemo?"CampaignBossCheck":cleaveDemo?"CleaveCheck":stunDemo?"StunCheck":spearDemo?"SpearCheck":combatDock?"CombatDockCheck":travelDebug?"TravelRollDebugCheck":travelRoll?"TravelRollCheck":swingingLog?"SwingingLogCheck":archaeologistDodge?"ArchaeologistDodgeCheck":pilfererDemo?"PilfererCheck":roarDemo?"RoarCheck":teamDemo?"TeamCheck":flurryDemo?"FlurryCheck":waveDemo?"WaveCheck":daniel?"DanielCampaignCheck":escortDemo?"EscortCheck":rollReview?"CompanionDieCheck":scholarCampaign?"ScholarCampaignCheck":snake?"SerpentCheck":rain?"FireRainCheck":elior?"EliorCheck":ward?"WardCheck":pit?"PitCheck":decoy?"DecoyCheck":guard?"ScholarBlockCheck":"CommandFeedbackCheck");
                var format=new UnityEditor.Media.AudioTrackAttributes{sampleRate=new UnityEditor.Media.MediaRational(AudioSettings.outputSampleRate),channelCount=2,language="eng"};
                foreach(var source in UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
                    if(!spearDemo&&source.name!="Gameplay Sound Effects"&&source.name!="Battle Attack Sound")source.mute=true;
                using var spearMeter=spearDemo?new SpearAudioMeter(Folder):null;
                float peak=0;
                int recorded=0;
                float decayPeak=0;
                using var audition=decoy?new BinaryWriter(File.Create(Path.Combine(Folder,"DecoyMix.pcm"))):null;
                if(!AudioRenderer.Start())throw new Exception("Offline audio renderer did not start");
                try{
                    using(movie=new UnityEditor.Media.MediaEncoder(Path.Combine(Folder,finaleDemo?"GrandFinale.mp4":castDemo?"CastOut.mp4":ministerDemo?"MinisterRebuke.mp4":bossDemo?"CampaignBoss.mp4":cleaveProbe?"CleaveAudioProbe.mp4":cleaveDemo?"CleaveRupture.mp4":stunDemo?"StunRecovery.mp4":spearDemo?"SpearOfJesus.mp4":combatDock?"CombatDock.mp4":travelDebug?"CombatRollDebug.mp4":travelRoll?"CombatRoll.mp4":swingingLog?"SwingingLog.mp4":archaeologistDodge?"ArchaeologistDodge.mp4":pilfererDemo?"NightPilferer.mp4":roarDemo?"ProvokingRoar.mp4":teamDemo?"TeamUp.mp4":flurryDemo?"Flurry.mp4":waveDemo?"FearWave.mp4":daniel?"DanielCampaign.mp4":escortDemo?"EscortDemo.mp4":rollReview?"CompanionDice.mp4":scholarCampaign?"ScholarCampaign.mp4":snake?"WhiteSerpent.mp4":rain?"Brimstone.mp4":elior?"Elior.mp4":ward?"DarkShield.mp4":pit?"FaultLine.mp4":decoy?"Fieldcraft.mp4":guard?"StaffBlock.mp4":"Rebuke.mp4"),
                        new UnityEditor.Media.VideoTrackAttributes{width=1280,height=720,frameRate=new UnityEditor.Media.MediaRational(finaleDemo?30:cleaveDemo?60:20),includeAlpha=false},format))
                    while(true){
                        while(last==Time.frameCount)yield return null;
                        if(!test.MoveNext())break;
                        if(last!=Time.frameCount){
                            last=Time.frameCount;
                            if(!cleaveDemo||(bool)Get(c,"recordCleave"))Capture(c,"tactical-film",1280,720);
                            recorded++;
                            if(guard&&recorded==23)Capture(c,"staff-block",1280,720);
                            if((ward||pit||decoy)&&test.Current is string frame){Capture(c,frame,1280,720);if(cleaveDemo&&frame=="cleave-0-36"){Capture(c,frame,1920,1080);Capture(c,frame,1024,768);}}
                            if(!ward&&!pit&&!decoy&&!guard&&recorded==12){
                                if(!GameObject.Find("Spectral hand"))throw new Exception("Spectral hand missing during cast");
                                Capture(c,"spectral-hand",1280,720);
                            }
                            int samples=AudioRenderer.GetSampleCountForCaptureFrame()*2;
                            if(cleaveProbe&&recorded%30==0)Debug.Log($"Audio probe samples={samples} pause={AudioListener.pause} volume={AudioListener.volume}");
                            // Render even zero-length frames; skipping them prevents Unity from advancing offline audio.
                            using(var buffer=new Unity.Collections.NativeArray<float>(samples,Unity.Collections.Allocator.Temp)){
                                if(!AudioRenderer.Render(buffer))throw new Exception("Offline audio renderer rejected the frame");
                                for(int i=0;i<samples;i++)peak=Mathf.Max(peak,Mathf.Abs(buffer[i]));
                                if(decoy && recorded>=102 && recorded<=109)
                                    for(int i=0;i<samples;i++)decayPeak=Mathf.Max(decayPeak,Mathf.Abs(buffer[i]));
                                if(decoy && recorded>=87 && recorded<127)
                                    for(int i=0;i<samples;i+=2)audition.Write((short)(Mathf.Clamp(buffer[i],-1,1)*32767));
                                if(samples>0&&spearMeter!=null){var cinematic=Get(c,"spearCinematic") as UnityEngine.Object;spearMeter.Capture(buffer,recorded,cinematic?(string)Get(cinematic,"AudioPhase"):"between-casts");}
                                if(samples>0&&(!cleaveDemo||(bool)Get(c,"recordCleave")))movie.AddSamples(buffer);
                            }
                        }
                        yield return null;
                    }
                }
                finally{AudioRenderer.Stop();SessionState.EraseBool("IW.Feedback");}
                spearMeter?.RequireHeadroom();
                Debug.Log("Command audio peak "+peak+" recoil tail "+decayPeak+" sample rate "+AudioSettings.outputSampleRate);
                if(peak<.001f)throw new Exception("Silent recording");
                yield break;
            }
            if(SessionState.GetBool("IW.CampaignTactical",false))
            {
                SessionState.EraseBool("IW.CampaignTactical");
                bool boxer=SessionState.GetBool("IW.CompanionTest",false);
                SessionState.EraseBool("IW.CompanionTest");
                var test=(System.Collections.IEnumerator)Call(c,"CampaignHudCheck",boxer);
                bool seen=false;
                int filmed=-1;
                using(movie=new UnityEditor.Media.MediaEncoder(Path.Combine(Folder,boxer?"CompanionSkills.mp4":"TacticalSkills.mp4"),
                    new UnityEditor.Media.VideoTrackAttributes{width=1280,height=720,frameRate=new UnityEditor.Media.MediaRational(20),includeAlpha=false}))
                while(test.MoveNext())
                {
                    if(filmed!=Time.frameCount){Capture(c,"tactical-film",1280,720);filmed=Time.frameCount;}
                    if(!seen&&Get(c,"tactics")!=null&&Time.frameCount>last+3){Capture(c,boxer?"hud-campaign-four":"hud-campaign-formation",1920,1080);seen=true;}
                    yield return null;
                }
                yield break;
            }
            if(SessionState.GetBool("IW.TacticalSmoke",false))
            {
                SessionState.EraseBool("IW.TacticalSmoke");
                Set(c,"constructRules",4);
                Set(c,"constructHero",HeroOccupation.ProdigalSon);
                Set(c,"constructLevel",6);
                Set(c,"playtestQuestions",true);
                Call(c,"OpenConstructMenu");
                ((Button)Get(c,"constructStart")).onClick.Invoke();
                while(Time.frameCount<=last+4)yield return null;
                Capture(c,"tactical-planner",1280,720);
                Set(c,"constructFighting",true);
                Call(c,"StartConstructBattle");
                last=Time.frameCount;
                while(Time.frameCount<=last+4)yield return null;
                Call(c,"AskTactics",3);
                last=Time.frameCount;
                while(Time.frameCount<=last+4)yield return null;
                var q=(BibleQuestion)Get(c,"cardQuestion");
                if(!q||q.Choices.Count is not (4 or 6)||q.Difficulty!=QuestionDifficulty.Hard)
                    throw new Exception("Hard deck "+(q?q.Choices.Count+" "+q.Difficulty:"no question"));
                Capture(c,"tactical-trivia",1280,720);
                var answer=((RectTransform)Get(c,"control")).GetComponentsInChildren<Button>()
                    .First(b=>b.name==q.Choices.First(x=>x.Id==q.CorrectAnswerId).Text);
                answer.onClick.Invoke();
                while(!(bool)Get(c,"reviewing"))yield return null;
                Capture(c,"tactical-result",1280,720);
                Debug.Log("PASS real tactical setup, trivia and review");
                SessionState.EraseBool("InvisibleWars.PlayConstruct");
                yield break;
            }
            for(int n=1;n<=4;n++)
            {
                Call(c,"ReviewFormation",n);
                while(Time.frameCount<=last+4)yield return null;
                last=Time.frameCount;
                Capture(c,"tactics-"+n,1280,720);
            }
            // Record the complete fixture, including the final consolidated review.
            Time.captureFramerate=20;
            using(movie=new UnityEditor.Media.MediaEncoder(Path.Combine(Folder,"TacticalHUD.mp4"),
                new UnityEditor.Media.VideoTrackAttributes{width=1280,height=720,frameRate=new UnityEditor.Media.MediaRational(30),includeAlpha=false}))
            {
                int delay=12;
                bool ask=false,paused=false;
                for(int i=0;i<3000;i++)
                {
                    while(Time.frameCount==last)yield return null;
                    last=Time.frameCount;
                    Capture(c,"tactical-film",1280,720);
                    if(i%120==0)Capture(c,"tac-frame-"+i,1280,720);
                    if((bool)Get(c,"reviewing")&&!paused){paused=true;delay=18;}
                    if(!(bool)Get(c,"reviewing"))paused=false;
                    if(--delay>0)continue;
                    if(ask){Call(c,"AskTactics",4);ask=false;delay=13;continue;}
                    delay=(int)Call(c,"ReviewStep");
                    if(delay<0)yield break;
                    ask=delay==10;
                    if(delay==0)delay=(bool)Get(c,"reviewing")?15:1;
                    if((bool)Get(c,"reviewing"))delay=18;
                }
                throw new Exception("Film limit");
            }
        }
        public static void Run()
        {
            Directory.CreateDirectory(Folder);
            SessionState.SetBool(Key,true);
            Isolate();
            EditorSceneManager.OpenScene("Assets/Scenes/GeneratedBoardPrototype.unity");
            EditorApplication.EnterPlaymode();
        }
        static void Isolate()
        {
            Directory.CreateDirectory(Folder);
            typeof(BoardPrototypeController).GetField("QuestionHistoryTestDirectory",F).SetValue(null,Path.Combine(Folder,"isolated-saves"));
            typeof(BoardPrototypeController).GetField("triviaCoverageFile",F).SetValue(null,Path.Combine(Folder,"coverage.tsv"));
            typeof(BoardPrototypeController).GetField("genesisLogFile",F).SetValue(null,Path.Combine(Folder,"combat.tsv"));
        }
        static object Get(object target,string name)=>target.GetType().GetField(name,F)?.GetValue(target) ?? target.GetType().GetProperty(name,F)?.GetValue(target);
        static void Set(object target,string name,object value)
        {
            var field=target.GetType().GetField(name,F);
            if(field!=null) field.SetValue(target,value); else target.GetType().GetProperty(name,F).SetValue(target,value);
        }
        static object Call(object target,string name,params object[] args)=>target.GetType().GetMethod(name,F).Invoke(target,args);
        static void Hide(object item)
        {
            if(item is GameObject go) go.SetActive(false);
            else if(item is Component c) c.gameObject.SetActive(false);
        }
        static void Tick()
        {
            if(!SessionState.GetBool(Key,false)||!EditorApplication.isPlaying)return;
            try
            {
                if(started==0)started=EditorApplication.timeSinceStartup;
                if(EditorApplication.timeSinceStartup-started>(SessionState.GetBool(TacKey,false)?650:180))throw new Exception("Visual review timeout");
                var c=UnityEngine.Object.FindFirstObjectByType<BoardPrototypeController>();
                if(c==null||Get(c,"boardActors")==null)return;
                AudioListener.pause=!SessionState.GetBool("IW.Feedback",false)&&!SessionState.GetBool("IW.AtmosphereAudio",false);
                if(SessionState.GetBool(TacKey,false))
                {
                    playbackCheck??=SessionState.GetBool("IW.WatchChain",false)?WatchChainFrames(c):
                        SessionState.GetBool("IW.HudReview",false)?HudReview(c):
                        SessionState.GetBool(BurdenReviewKey,false)?RecordBurdenDemo(c):
                        SessionState.GetBool(WarningReviewKey,false)?RecordWarningDemo(c):TacticalFilm(c);
                    if(playbackCheck.MoveNext()){EditorApplication.QueuePlayerLoopUpdate();return;}
                    SessionState.EraseBool("IW.HudReview");SessionState.EraseBool(TacKey);SessionState.EraseBool(Key);EditorApplication.Exit(0);return;
                }
                if(SessionState.GetBool(ShopKey,false))
                {
                    playbackCheck??=SessionState.GetBool("IW.VictoryReview",false)?CheckRewards(c):CheckShop(c);
                    if(playbackCheck.MoveNext())return;
                    SessionState.EraseBool(ShopKey);SessionState.EraseBool(LayoutTest);
                    SessionState.EraseBool(Key);EditorApplication.Exit(0);return;
                }
                if(SessionState.GetBool(FearKey,false))
                {
                    playbackCheck??=CheckFearLighting(c);
                    if(playbackCheck.MoveNext())return;
                    SessionState.EraseBool(FearKey); SessionState.EraseBool(Key); EditorApplication.Exit(0); return;
                }
                if (SessionState.GetBool(GuideReviewKey, false))
                {
                    playbackCheck ??= ReviewGameGuide(c);
                    if (playbackCheck.MoveNext()) return;
                    SessionState.EraseBool(GuideReviewKey);
                    SessionState.EraseBool(LayoutTest);
                    SessionState.EraseBool(Key);
                    EditorApplication.Exit(0);
                    return;
                }
                if(SessionState.GetBool(InventoryKey,false)){ReviewInventory(c);return;}
                if(SessionState.GetBool(CastKey,false)){RecordCast(c);return;}
                if(SessionState.GetBool(GuardKey,false)){RecordGuard(c);return;}
                if(index>=Cases.Length)
                {
                    CheckWarnings(c);
                    Debug.Log("PASS rendered live UI review captures: "+Folder);
                    SessionState.EraseBool(Key);EditorApplication.Exit(0);return;
                }
                if(!prepared)
                {
                    Prepare(c,Cases[index]); prepared=true; ready=EditorApplication.timeSinceStartup+1.5;return;
                }
                if(EditorApplication.timeSinceStartup<ready)return;
                if (playbackCheck != null)
                {
                    if (playbackCheck.MoveNext()) return;
                    playbackCheck=null;
                    index++; prepared=false; return;
                }
                if (Cases[index]=="knight-melee")
                {
                    mouseCheck ??= CheckMouseReactions(c);
                    if (mouseCheck.MoveNext()) { ready=EditorApplication.timeSinceStartup+.3; return; }
                }
                Capture(c,Cases[index],1280,720);
                Capture(c,Cases[index],1920,1080);
                Capture(c,Cases[index],1024,768);
                var settings=Get(c,"layout");
                int oldSize=(int)Get(settings,"size");
                try
                {
                    Set(settings,"size",3);
                    Call(c,"RefreshBattleFrames");
                    Capture(c,Cases[index],2560,1440);
                }
                finally
                {
                    Set(settings,"size",oldSize);
                    Call(c,"RefreshBattleFrames");
                }
                Debug.Log("Captured "+Cases[index]);
                if (Cases[index]=="knight-angel")
                {
                    playbackCheck=CheckKnightSlash(c);
                    return;
                }
                if (Cases[index]=="altar-siege")
                {
                    playbackCheck=CheckSiegePlayback(c);
                    return;
                }
                index++;prepared=false;
            }
            catch(Exception ex){Debug.LogException(ex);SessionState.EraseBool(CastKey);SessionState.EraseBool(GuardKey);SessionState.EraseBool(Key);EditorApplication.Exit(1);}
        }
        static System.Collections.IEnumerator CheckKnightSlash(BoardPrototypeController c)
        {
            var stage=(BattleStage)Get(c,"battleStage");
            var actor=(RawImage)Get(stage,"hero");
            int hits=0;
            string frame=null;
            bool finished=false;
            System.Collections.IEnumerator Play()
            {
                yield return stage.Strike(true,false,false,()=>{
                    hits++;
                    frame=actor.texture.name;
                    foreach(int w in new[]{1280,1920,1024})
                        Capture(c,"melee-contact",w,w==1024 ? 768 : w*9/16);
                });
                finished=true;
            }
            stage.StartCoroutine(Play());
            while (!finished) yield return null;
            if(hits!=1 || frame==null || !frame.EndsWith("Attack_05"))
                throw new Exception($"Unexpected Knight contact {hits} {frame}");
            Debug.Log("PASS Elias slash lands once on "+frame);
        }

        static System.Collections.IEnumerator CheckSiegePlayback(BoardPrototypeController c)
        {
            var b=(TriviaBattle)Get(c,"battle");
            var stage=(BattleStage)Get(c,"battleStage");
            var bodies=(RectTransform[])Get(c,"bodies");
            for (int i=0;i<3;i++)
            {
                Set(b,"Target",i);
                Call(c,"HoldSiegeVisuals");
                Set(b,"EnemyHealth",b.EnemyHealth-4);
                bool impact=false, finished=false;
                System.Collections.IEnumerator Swing()
                {
                    yield return stage.Strike(true,false,i==2,()=>impact=true);
                    finished=true;
                    yield return null;
                }
                var playback=(System.Collections.IEnumerator)Call(c,"PlayThenReview",Swing(),false);
                try
                {
                    while (!finished && playback.MoveNext())
                    {
                        Call(c,"RefreshSiege");
                        if (!bodies[i].gameObject.activeInHierarchy)
                            throw new Exception("Spirit disappeared during strike "+i);
                        yield return null;
                    }
                }
                finally { (playback as IDisposable)?.Dispose(); }
                if (!impact || !finished) throw new Exception("Missing siege strike or impact");
                Call(c,"RefreshSiege");
                if (bodies[i].gameObject.activeSelf) throw new Exception("Defeated spirit persisted after playback");
            }
            Hide(Get(c,"playbackInputShield"));
            Debug.Log("PASS three spirit kills visible through impact and follow-through, including last spirit");
        }

        static System.Collections.IEnumerator CheckMouseReactions(BoardPrototypeController c)
        {
            var original=Get(c,"layout");
            var battle=(TriviaBattle)Get(c,"battle");
            var dock=(RectTransform)((GameObject)Get(c,"battlePanel")).transform;
            var help=(TMPro.TMP_Text)Get(c,"commandDetails");
            var events=EventSystem.current;
            var hits=new System.Collections.Generic.List<RaycastResult>();
            void Click(string field,string expected)
            {
                var button=(Button)Get(c,field);
                var rect=(RectTransform)button.transform;
                Canvas.ForceUpdateCanvases();
                Vector2 Center()=>RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center));
                var start=Center();
                var size=dock.rect.size;
                var data=new PointerEventData(events){position=start,button=PointerEventData.InputButton.Left};
                void VerifyHit()
                {
                    events.RaycastAll(data,hits);
                    if (hits.Count==0 || hits[0].gameObject.GetComponentInParent<Button>()!=button)
                        throw new Exception(field+" blocked at "+start+" by "+(hits.Count==0?"nothing":hits[0].gameObject.name));
                }
                VerifyHit();
                ExecuteEvents.Execute(button.gameObject,data,ExecuteEvents.pointerEnterHandler);
                Set(c,"pointerTooltips",true);
                Call(c,"UpdateCombatTooltip");
                Canvas.ForceUpdateCanvases();
                help.ForceMeshUpdate();
                if(!help.text.Contains(expected)||help.isTextOverflowing||help.text.Contains("Wrong:"))
                    throw new Exception("Unexpected reaction help: "+help.text);
                if(Vector2.Distance(start,Center())>.1f || size!=dock.rect.size)throw new Exception("Hover shifted "+field);
                VerifyHit();
                ExecuteEvents.Execute(button.gameObject,data,ExecuteEvents.pointerDownHandler);
                ExecuteEvents.Execute(button.gameObject,data,ExecuteEvents.pointerUpHandler);
                ExecuteEvents.Execute(button.gameObject,data,ExecuteEvents.pointerClickHandler);
                ExecuteEvents.Execute(button.gameObject,data,ExecuteEvents.pointerExitHandler);
                if ((bool)Get(battle,"TableParry")!=(field=="tabletopParry") || (bool)Get(battle,"TableDodge")!=(field=="tabletopDodge"))
                    throw new Exception("Failed pointer selection "+field);
            }
            void Exercise()
            {
                Click("tabletopParry","Parry");
                Click("tabletopDodge","Dodge");
                Click("tabletopReaction","Block");
                Call(c,"UpdateCombatTooltip");
            }
            Exercise();
            // Edit only an in-memory copy. Never persist test positions to PlayerPrefs.
            var copy=JsonUtility.FromJson(JsonUtility.ToJson(original),original.GetType());
            Set(c,"layout",copy);
            Call(c,"OpenExitMenu");
            Call(c,"OpenLayoutEditor");
            Set(copy,"locked",false);
            Set(copy,"size",0);
            Set(copy,"linked",false);
            var positions=(Vector2[])Get(copy,"positions");
            positions[0]=Vector2.right;
            Call(c,"RefreshLayoutEditor");
            var part=(Button)Get(c,"partButton");
            var names=new System.Collections.Generic.HashSet<string>();
            for(int i=0;i<6;i++)
            {
                names.Add(Get(c,"editingPart").ToString());
                part.onClick.Invoke();
            }
            if(names.Count!=6)throw new Exception("Missing panel in Arrange UI");
            Canvas.ForceUpdateCanvases();
            yield return null; // Allow newly enabled graphics to acquire raycast depths.
            var sample=((RectTransform[])Get(c,"samples"))[0];
            var drag=new PointerEventData(events){position=sample.TransformPoint(sample.rect.center),delta=new Vector2(-48,48)};
            events.RaycastAll(drag,hits);
            if (hits.Count==0 || ExecuteEvents.GetEventHandler<IDragHandler>(hits[0].gameObject)!=sample.gameObject)
                throw new Exception("Arrange UI sample is not draggable at "+drag.position+" hit "+(hits.Count==0?"nothing":hits[0].gameObject.name));
            ExecuteEvents.Execute(sample.gameObject,drag,ExecuteEvents.dragHandler);
            ((Button)Get(c,"sizeButton")).onClick.Invoke();
            Hide(Get(c,"layoutEditor"));
            Call(c,"CloseExitMenu");
            Call(c,"RefreshBattleFrames");
            if(positions[0].x>=1 || positions[0].y<=0 || dock.anchorMin!=positions[0] || dock.localScale.x<=1)
                throw new Exception("Arrange UI move/size did not reach the live command panel");
            yield return null;
            Exercise();
            Set(copy,"size",3);
            Call(c,"RefreshBattleFrames");
            yield return null;
            Exercise();
            if(dock.localScale.x>.751f || dock.rect.height>380) throw new Exception("Small did not compact the active reaction panel");
            Set(c,"layout",original);
            Call(c,"RefreshBattleFrames");
            Debug.Log("PASS pointer hover and click on Parry, Dodge and Block before and after Arrange UI move and resize");
        }

        static void CheckWarnings(BoardPrototypeController c)
        {
            var stage=(BattleStage)Get(c,"battleStage");
            int count=0;
            void Probe(BoardChapter chapter,BasicEnemy? foe,bool patrol=false,int level=1,bool angel=false,bool grove=false,int spirit=-1)
            {
                stage.Show(BoardSpace.Warrior,HeroOccupation.FutureWarrior,foe,chapter,angel,patrol,level,0,null,grove,spirit);
                var enemy=(RawImage)Get(stage,"enemy");
                if(Get(stage,"celestialIdle")==null)
                {
                    var loop=Get(stage,"foeGuard");
                    if(loop==null || Array.Exists((Texture2D[])Get(loop,"frames"),x=>!x)) throw new Exception("No guard for "+enemy.texture.name);
                }
                var mark=(Graphic)Get(stage,"warningMark");
                var normal=(bool)Get(stage,"enemyIsRanged")?"Projectile":"Melee";
                var kind=typeof(TriviaBattle).Assembly.GetType("InvisibleWars.TableAttackKind");
                void Warn(FearSpecial move,string attack,int damage,bool still,bool guard=false)
                {
                    Call(stage,"WarnIncoming",move,Enum.Parse(kind,attack),damage,still,guard);
                    var frames=(Texture2D[])Get(stage,"warningFrames");
                    int last=(int)Get(stage,"warningLast");
                    for(int i=0;i<=last;i++) if(!frames[i])throw new Exception("Missing warning art "+chapter+" "+foe+" "+i);
                    var first = enemy.texture;
                    Call(stage,"UpdateWarning",.9f);
                    if(still != (first == enemy.texture)) throw new Exception("Motion mismatch "+chapter+" "+foe);
                    if(!mark.isActiveAndEnabled || mark.raycastTarget || enemy.texture!=frames[last] || last<1)
                        throw new Exception("Warning pose failed "+chapter+" "+foe);
                    var held=enemy.texture;
                    Call(stage,"WarnIncoming",move,Enum.Parse(kind,attack),damage,still,guard);
                    if(enemy.texture!=held)throw new Exception("Warning rewound on reselect");
                    if (count==1 && move==FearSpecial.None && !still)
                    {
                        var strike=stage.Strike(false,false,false,()=>{});
                        if (!strike.MoveNext() || mark.gameObject.activeSelf || enemy.texture!=held)
                            throw new Exception("Bow lowered before release");
                        Call(stage,"ResetInterruptedPlayback");
                    }
                    else Call(stage,"EndWarning");
                    if(mark.gameObject.activeSelf || enemy.texture!=(Texture)Get(stage,"enemyIdle"))
                        throw new Exception("Warning leaked");
                }
                Warn(FearSpecial.None,normal,2,false);
                Warn(FearSpecial.None,normal,6,true);
                if(foe==BasicEnemy.Bowman)Warn(FearSpecial.RainingArrows,"Projectile",5,false);
                if(!foe.HasValue)Warn(FearSpecial.LightningStorm,"Area",5,false);
                if(chapter==BoardChapter.Genesis&&!foe.HasValue)Warn(FearSpecial.HailOfStones,"Projectile",5,false);
                if(chapter==BoardChapter.Wilderness&&foe==BasicEnemy.Warrior)Warn(FearSpecial.CoveringGuard,"Melee",0,false,true);
                count++;
            }
            foreach(BasicEnemy type in Enum.GetValues(typeof(BasicEnemy)))Probe(BoardChapter.Genesis,type);
            foreach(var type in new[]{BasicEnemy.Hewer,BasicEnemy.RopeCutter,BasicEnemy.ScaffoldWrecker})
                foreach(int level in new[]{1,4})Probe(BoardChapter.Noah,type,level:level);
            foreach(var chapter in new[]{BoardChapter.Genesis,BoardChapter.Noah,BoardChapter.Abraham,BoardChapter.Jacob,
                BoardChapter.Joseph,BoardChapter.Moses,BoardChapter.Wilderness}) Probe(chapter,null);
            Probe(BoardChapter.Jacob,null,angel:true);
            Probe(BoardChapter.Abraham,BasicEnemy.FalseGuide,grove:true);
            Probe(BoardChapter.Moses,BasicEnemy.Warrior);
            Probe(BoardChapter.Moses,BasicEnemy.Bowman);
            Probe(BoardChapter.Moses,BasicEnemy.ArmedInfiltrator,patrol:true);
            for(int i=0;i<3;i++)Probe(BoardChapter.Moses,BasicEnemy.RavineAmbusher,spirit:i);
            foreach(var type in (BasicEnemy[])typeof(BoardPrototypeController).GetField("WildFoes",F).GetValue(null))
                Probe(BoardChapter.Wilderness,type);
            Debug.Log("PASS enemy warnings on "+count+" stage configurations, pose hold, reduced motion and cleanup");
        }

        static void Prepare(BoardPrototypeController c,string name)
        {
            HeroOccupation hero=name.StartsWith("knight")?HeroOccupation.FutureWarrior:
                name.StartsWith("scholar")||name=="question"?HeroOccupation.BibleScholar:
                name.StartsWith("archaeologist")?HeroOccupation.Archaeologist:
                name.StartsWith("minister")?HeroOccupation.Minister:HeroOccupation.ProdigalSon;
            Hide(Get(c,"boardEffectPrompt"));Hide(Get(c,"questionPanel"));Hide(Get(c,"reviewDock"));
            Set(c,"trivia",null);Set(c,"saveId",null);
            bool hewer=name=="minister-hewer-ready";
            Set(c,"constructHero",hero);Set(c,"constructLevel",hewer?3:name.EndsWith("-power")?10:4);Set(c,"constructEnemyLevel",hewer?3:4);
            Set(c,"constructRules",3);Set(c,"skillChoice",1);Set(c,"constructFighting",true);
            var roster=(string[])Call(c,"ConstructRoster");
            Set(c,"opponentIndex",Array.IndexOf(roster,hewer?"Hewer":(name=="gather-attack" || name=="knight-boss-ready" || name.StartsWith("knight-angel"))?"Fallen Angel":name.StartsWith("altar-")?"Altar Siege":name is "scholar-projectile" or "scholar-ready"?"Bowman":name=="minister-ready"?"FalseProphet":name=="archaeologist-ready"?"FutureThug":"Warrior"));
            Call(c,"StartConstructBattle");
            Set(c,"constructFighting",false);
            Hide(Get(c,"constructConsole"));Hide(Get(c,"consoleOpener"));
            var battle=(TriviaBattle)Get(c,"battle");
            if(name=="knight-night" || name=="knight-four" || name=="knight-three" || name=="knight-rain")
            {
                var board=Get(c,"battleStage");
                Call(board,"SetField",name=="knight-rain"?BoardChapter.Noah:BoardChapter.Genesis,name=="knight-night");
                if(name=="knight-three") Call(board,"PreviewRanks",3);
                if(name=="knight-four") Call(board,"PreviewRanks",4);
                return;
            }
            if(name=="gather-attack" || name.StartsWith("knight-angel"))
            {
                if (name.StartsWith("knight-angel"))
                    Set(battle,"faithBalance",name.EndsWith("-low") ? 0 : name.EndsWith("-mid") ? battle.MaxFaith/2 : battle.MaxFaith);
                var run=Get(c,"run");
                Call(run,"AdjustConstructWorldFear",11);
                Set(battle,"RandomIndex",new Func<int,int>(_=>0));
                Set(battle,"localFear",3);
                Set(battle,"EnemyAction",true);
                Call(battle,"PrepareTableAction",run);
                Call(c,"ShowBattleTurn",new object[]{null});
                if (!(bool)Get(battle,"Gathering") || (bool)Get(battle,"EnemyAction") ||
                    battle.Turn!=BattleTurn.ChooseAction || ((Button)Get(c,"tabletopReaction")).gameObject.activeInHierarchy)
                    throw new Exception("Gather Dread must expose the attack menu");
                return;
            }
            if(name.StartsWith("altar-"))
            {
                if(name=="altar-charge")
                {
                    Set(battle,"EnemyAction",true);
                    Set(battle,"Turn",BattleTurn.AttackQuestion);
                    var frogs=(Array)Get(battle,"Frogs");
                    for(int i=0;i<3;i++)
                    {
                        Set(frogs.GetValue(i),"Fear",3);
                        Set(frogs.GetValue(i),"Altar",i==1);
                    }
                    Call(battle,"PrepareChorus");
                    Call(battle,"FrogAttack");
                    Call(Get(c,"run"),"HurtAltar",8);
                }
                Call(c,"ShowBattleTurn",new object[]{null});
                Call(c,"RefreshSiege");
                if(name=="altar-charge") Set(c,"chargeStart",Time.time-1f);
                return;
            }
            if(name=="prodigal-power" && (battle.Faith!=12 || battle.MaxFaith!=12))
                throw new Exception("Previous fixture carried into Prodigal's Faith");
            bool attack=name.EndsWith("-ready") || name is "prodigal-attack" or "prodigal-skills" or "aid-attack";
            Set(battle,"EnemyAction",!attack);Set(battle,"Turn",attack?BattleTurn.ChooseAction:BattleTurn.AttackQuestion);
            Set(battle,"TableMove",name=="scholar-projectile"?FearSpecial.RangingShot:name=="archaeologist-power"?FearSpecial.TwinCut:FearSpecial.None);
            Set(battle,"EnemyStrike",3);Set(battle,"IncomingWeapon",6);Set(battle,"TableDodge",false);
            Call(c,"ShowBattleTurn",new object[]{null});
            if(name.EndsWith("-power"))
            {
                var power=(Button)Get(c,"tabletopPower");
                if(!power || !power.gameObject.activeInHierarchy || !power.interactable)
                    throw new Exception("Missing powered reaction "+name);
            }
            if(name=="minister-shield") {Call(battle,"TryTableClassReaction");Call(c,"ShowBattleTurn",new object[]{null});}
            if(name=="prodigal-skills")Call(c,"SwitchSkillDrawer",true);
            if(name.StartsWith("aid-"))
            {
                battle=ParryAndAidQA.CreateAidFixture(attack);
                Set(c,"battle",battle);Hide(Get(c,"battlePanel"));
                if(attack)Call(c,"OpenAttackAidOffer",(Action<string>)(_=>{}));
                else Call(c,"OpenRescueAidOffer",(Action)(()=>{}));
            }
            if(name.StartsWith("question"))
            {
                Set(c,"constructFighting",true);
                Call(c,"ChooseAttackDifficulty",QuestionDifficulty.Hard);
                if(name!="question")
                {
                    bool verse=name=="question-verse";
                    ((TMPro.TMP_Text)Get(c,"questionHeading")).text=verse ? "Complete the verse | Genesis 1:1 (KJV) | Drag or select a word, then a blank" : "Very Hard | False Testimony added two choices";
                    ((TMPro.TMP_Text)Get(c,"questionPrompt")).text=verse ? "In the [1] God created the [2] and the [3]." : "Which answer describes what happened when the people listened to the warning and returned to the path through the valley?";
                    var buttons=(Button[])Get(c,"answerButtons");
                    for(int i=0;i<buttons.Length;i++)
                    {
                        buttons[i].gameObject.SetActive(true);
                        buttons[i].GetComponentInChildren<TMPro.TMP_Text>().text=verse ? new[]{"beginning","heaven","earth","morning","river","garden","mountain"}[i] : $"{i+1}. They listened to the warning and returned together along the path through the valley.";
                    }
                    var blanks=(Button[])Get(c,"verseBlanks");
                    for(int i=0;i<blanks.Length;i++){blanks[i].gameObject.SetActive(verse&&i<3);blanks[i].GetComponentInChildren<TMPro.TMP_Text>().text=$"{i+1}. ____";}
                    ((Button)Get(c,"verseSubmit")).gameObject.SetActive(verse);
                    ((Button)Get(c,"oilClockButton")).gameObject.SetActive(true);
                    ((Button)Get(c,"girdleClockButton")).gameObject.SetActive(true);
                    Call(c,"LayoutCombatAnswers",7,verse);
                }
            }
        }
        static void Capture(BoardPrototypeController c,string name,int width,int height)
        {
            var camera=(Camera)Get(c,"boardCamera");
            var canvas=((RectTransform)Get(c,"layoutScreen")).GetComponent<Canvas>();
            var scaler=canvas.GetComponent<CanvasScaler>();
            var target=new RenderTexture(width,height,24,RenderTextureFormat.ARGB32);
            var prior=camera.targetTexture; var mode=canvas.renderMode; var world=canvas.worldCamera;
            bool scaled=scaler.enabled; float scale=canvas.scaleFactor; float plane=canvas.planeDistance;
            int sorting=canvas.sortingOrder;
            try
            {
                camera.targetTexture=target;
                scaler.enabled=false;
                canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
                canvas.scaleFactor=Mathf.Sqrt((width/1920f)*(height/1080f));
                Canvas.ForceUpdateCanvases();Call(c,"UpdateLayoutSettings");
                for(int i=0;i<3;i++){Canvas.ForceUpdateCanvases();LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)canvas.transform);}
                // Match the overlay canvas above high-order scenery when rendering into a camera.
                if(name=="tactical-film"||name.StartsWith("motion-")||name.StartsWith("judgment-")){
                    Call(c,"TrackFlyout");
                    if(name.StartsWith("judgment-")||Get(c,"judgment")!=null){
                        Call(c,"ArrangePlates");
                        if(name.StartsWith("judgment-layout-")&&!name.EndsWith("-result")&&!name.EndsWith("-contact")){
                            Call(c,"CheckTacticalDockBounds");
                            Call(c,"CheckWindowBounds");
                        }
                        if(name.StartsWith("judgment-41")||name.StartsWith("judgment-133"))Call(c,"CheckTacticalDockBounds");
                        Canvas.ForceUpdateCanvases();
                        Call(c,"TickJudgment");
                    }
                    Canvas.ForceUpdateCanvases();
                }
                if(name.StartsWith("window-"))
                {
                    canvas.sortingOrder=short.MaxValue;
                    if (name.StartsWith("window-guide-") && !name.EndsWith("-arrange"))
                    {
                        var guide = (RectTransform)Get(c, "gameGuide");
                        var guideCorners = new Vector3[4];
                        guide.GetWorldCorners(guideCorners);
                        var screen = (RectTransform)canvas.transform;
                        foreach (var point in guideCorners)
                        {
                            var local = screen.InverseTransformPoint(point);
                            if (local.x < screen.rect.xMin - .1f || local.x > screen.rect.xMax + .1f ||
                                local.y < screen.rect.yMin - .1f || local.y > screen.rect.yMax + .1f)
                                throw new Exception("Game guide extends outside the canvas.");
                        }
                    }
                    else if (!name.EndsWith("-arrange")) Call(c, "CheckWindowBounds");
                }
                if(SessionState.GetBool("IW.WatchChain",false)||name.StartsWith("defense-faith-")||name.StartsWith("initiative-"))
                {
                    canvas.sortingOrder=short.MaxValue;
                    if(Get(c,"tactics")!=null)Call(c,"ArrangePlates");
                    Canvas.ForceUpdateCanvases();
                }
                if(name=="campaign-whip"){Call(c,"ArrangePlates");Call(Get(c,"battleStage"),"RefitLash");}
                if(name.StartsWith("snake-")||name.StartsWith("fire-")||name.StartsWith("elior-")||name=="heavenly-companions"||name=="tactical-film"&&Get(c,"tactics")!=null)
                {
                    Call(c,"ArrangePlates");
                    Canvas.ForceUpdateCanvases();
                }
                if(name is "boss-skills" or "boss-attack" or "boss-defense")Call(c,"CheckTacticalDockBounds");
                if(name=="initiative-skills")Call(c,"TrackFlyout");
                if(name=="initiative-skills")
                {
                    var menu=(RectTransform)Get(c,"flyout");
                    float view=((RectTransform)Get(c,"layoutScreen")).rect.width;
                    if(menu.anchoredPosition.x<.29f*view||menu.anchoredPosition.x+menu.rect.width*menu.localScale.x>.61f*view)
                        throw new Exception("Minister list obscures the hero or Bowman");
                }
                if(name.StartsWith("initiative-"))
                {
                    var ribbon=((RectTransform)Get(c,"tagLayer")).Find("Round");
                    foreach(var text in ribbon.GetComponentsInChildren<TMPro.TMP_Text>())
                    {
                        text.ForceMeshUpdate();
                        if(text.isTextOverflowing||text.textInfo.lineCount!=1)
                            throw new Exception("Initiative ribbon overflow at "+width+" "+text.text);
                    }
                }
                if(name.StartsWith("hud-"))Call(c,"CheckHud",name.Substring(4));
                if(name.StartsWith("status-"))Call(c,"UpdateEffectRows");
                if(name=="inventory-arrange" || name.EndsWith("-arrange"))
                {
                    Call(c,"RefreshLayoutEditor");
                    Canvas.ForceUpdateCanvases();
                }
                if(name.StartsWith("knight-angel") || name=="gather-attack")
                {
                    // The capture changes the canvas and camera between Update and Render.
                    Call(c,"RefreshSiege");
                    if(name.StartsWith("knight-angel"))
                    {
                        var stage=Get(c,"battleStage");
                        Call(stage,"DrawKnight");
                        var material=(Material)Get(stage,"faithArmor");
                        if(!material || !material.shader.isSupported || material.GetTexture("_Zones")==Texture2D.blackTexture)
                            throw new Exception("Missing knight Faith shader or pose mask");
                        float expected=name.EndsWith("-low") ? 0 : name.EndsWith("-mid") ? .5f : 1;
                        if(Mathf.Abs(material.GetFloat("_Faith")-expected)>.08f) throw new Exception("Unexpected Knight Faith level");
                    }
                }
                if(name.StartsWith("question"))
                {
                    var panel=(GameObject)Get(c,"questionPanel");
                    if(!panel.activeInHierarchy||((RectTransform)panel.transform).rect.height<200)throw new Exception("Question frame collapsed");
                    foreach(var label in panel.GetComponentsInChildren<TMPro.TMP_Text>())
                    {
                        label.ForceMeshUpdate();
                        if(label.isTextOverflowing)throw new Exception("Question text overflow: "+label.name+" at "+width);
                    }
                }
                if(name.StartsWith("book-order-")){
                    var panel=name.StartsWith("book-order-review-")?((RectTransform)Get(c,"learningPanel")).gameObject:(GameObject)Get(c,"questionPanel");
                    if(((GameObject)Get(c,"battlePanel")).activeInHierarchy)throw new Exception("Commands overlap book-order question");
                    var screen=(RectTransform)Get(c,"layoutScreen");var corners=new Vector3[4];
                    foreach(var button in panel.GetComponentsInChildren<Button>()){
                        ((RectTransform)button.transform).GetWorldCorners(corners);
                        foreach(var corner in corners){var point=screen.InverseTransformPoint(corner);if(!screen.rect.Contains(point))throw new Exception("Book-order control outside screen: "+button.name);}
                    }
                    foreach(var label in panel.GetComponentsInChildren<TMPro.TMP_Text>()){label.ForceMeshUpdate();if(label.isTextOverflowing)throw new Exception("Book-order label overflow: "+label.text);}
                }
                if(name.StartsWith("thief-") && !name.EndsWith("question"))Call(c,"CheckTacticalDockBounds");
                if(width==2560 && !SessionState.GetBool("IW.WatchChain",false) && !name.StartsWith("judgment-") && !name.StartsWith("window-") && !name.StartsWith("book-order-") && !name.StartsWith("thief-") && !name.StartsWith("aid-") && !name.StartsWith("hud-"))
                {
                    var frame=(RectTransform)((GameObject)Get(c,name.StartsWith("question")?"questionPanel":"battlePanel")).transform;
                    Vector2 pixels=frame.rect.size*frame.localScale.x*canvas.scaleFactor;
                    Debug.Log($"Small {name} {pixels} px");
                    if(Mathf.Abs(frame.localScale.x-.75f)>.001f)throw new Exception("Incorrect Small scale "+name);
                    foreach(var label in frame.GetComponentsInChildren<TMPro.TMP_Text>())
                    {
                        label.ForceMeshUpdate();
                        if(label.isTextOverflowing)throw new Exception("Small text overflow: "+name+" "+label.name+" "+label.text);
                    }
                }
                if(width==1280 && (name=="scholar-projectile" || name=="knight-melee" || name=="question"))
                {
                    var mark=(Graphic)Get(Get(c,"battleStage"),"warningMark");
                    Debug.Log($"Warning {name} active {mark.isActiveAndEnabled} bounds {mark.rectTransform.rect} depth {mark.depth} culled {mark.canvasRenderer.cull}");
                    if (!mark.isActiveAndEnabled || mark.canvasRenderer.cull) throw new Exception("Hidden warning "+name);
                }
                Call(Get(c,"battleStage"),"RefreshField");
                camera.Render();
                var active=RenderTexture.active;RenderTexture.active=target;
                bool recordFrame = name is "tactical-film" or "origin-film";
                var image=new Texture2D(width,height,recordFrame?TextureFormat.RGBA32:TextureFormat.RGB24,false);
                image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();
                if (name == "tactical-film" && burdenCloseup != null)
                {
                    burdenCrop.ReadPixels(new Rect(8, 72, burdenCrop.width, burdenCrop.height), 0, 0);
                    burdenCrop.Apply();
                    if (!burdenCloseup.AddFrame(burdenCrop)) throw new Exception("Watchman close-up frame rejected");
                }
                RenderTexture.active=active;
                if(recordFrame){if(!movie.AddFrame(image))throw new Exception("Frame rejected");}
                else File.WriteAllBytes(Path.Combine(Folder,$"{name}-{width}.png"),image.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(image);
            }
            finally
            {
                canvas.sortingOrder=sorting;
                camera.targetTexture=prior;canvas.renderMode=mode;canvas.worldCamera=world;canvas.planeDistance=plane;
                canvas.scaleFactor=scale;scaler.enabled=scaled;target.Release();UnityEngine.Object.DestroyImmediate(target);
            }
        }
    }
}
