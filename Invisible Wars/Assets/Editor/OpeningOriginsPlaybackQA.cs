using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace InvisibleWars.Editor
{
    // Exercises actual new-character, story, save-load, restart and chapter-travel handlers.
    [InitializeOnLoad]
    public static class OpeningOriginsPlaybackQA
    {
        const string Key = "InvisibleWars.OpeningOriginsQA";
        const BindingFlags F = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        static readonly string[] Heroes = { "FutureWarrior", "BibleScholar", "Archaeologist", "Minister", "ProdigalSon", "Psalmist" };
        static readonly string[] Stories = { "BreadForTheRoad", "TheLongRoadToBeginnings", "WhatTheEarthCouldNotKeep", "WhenTheShepherdMustLeave", "TheOneHeCameLookingFor", "TheSongTheyCouldNotSilence" };
        static readonly string[] Voices = { "BreadVoice", "MairiVoice", "MateoVoice", "MinisterVoice", "ProdigalVoice", "SelahVoice" };
        static readonly string[] Hymns = { "GodOfOurFathers", "BeThouMyVision", "AbideWithMe", "WhereHeLeadsMe", "JustAsIAm", "SelahLyre" };
        static int heroIndex, stage, previousController;
        static double started;
        static string id, checkpointBeforeLoad;
        static readonly HashSet<int> preludePages = new();
        static readonly HashSet<int> seen = new();
        static readonly HashSet<string> scenes = new();
        static OriginData data;
        [Serializable] class OriginData { public OriginPage[] epilogue; }
        [Serializable] class OriginPage { public string scene; }
        static string Folder => SessionState.GetString(Key + ".folder", "");
        static OpeningOriginsPlaybackQA()
        {
            if (SessionState.GetBool(Key, false)) Isolate();
            EditorApplication.update += Tick;
        }
        public static void Run() => Begin("");
        public static void RunRoute() => Begin("FutureWarrior");
        static BoardSpace firstStep;
        static int startMinute;
        public static void RunMinister() => Begin("Minister");
        public static void RunProdigal() => Begin("ProdigalSon");
        public static void RunPsalmist() => Begin("Psalmist");
        static void Begin(string only)
        {
            SessionState.SetString(Key + ".only", only);
            SessionState.SetString(Key + ".folder", Path.GetFullPath(Path.Combine(Application.dataPath, "../../work/opening-origins-qa", Guid.NewGuid().ToString("N"))));
            SessionState.SetBool(Key, true);
            heroIndex = only == "" ? 0 : Array.IndexOf(Heroes, only);
            stage = 0; started = 0;
            Isolate();
            EditorSceneManager.OpenScene("Assets/Scenes/GeneratedBoardPrototype.unity");
            EditorApplication.EnterPlaymode();
        }
        static void Isolate()
        {
            Directory.CreateDirectory(Folder);
            typeof(BoardPrototypeController).GetField("QuestionHistoryTestDirectory", F).SetValue(null, Folder);
            typeof(BoardPrototypeController).GetField("triviaCoverageFile", F).SetValue(null, Path.Combine(Folder, "coverage.tsv"));
            typeof(BoardPrototypeController).GetField("genesisLogFile", F).SetValue(null, Path.Combine(Folder, "combat.tsv"));
        }
        static object Get(object target, string name) => target.GetType().GetField(name, F)?.GetValue(target) ?? target.GetType().GetProperty(name, F)?.GetValue(target);
        static void Set(object target, string name, object value) => target.GetType().GetField(name, F).SetValue(target, value);
        static object Call(object target, string name, params object[] args) => target.GetType().GetMethod(name, F).Invoke(target, args);
        static bool Flag(object target, string name) => (bool)Get(target, name);
        static void Check(bool ok, string message) { if (!ok) throw new Exception(message); }
        static string[] PageScenes(BoardPrototypeController c) => ((Array)Get(c, "storyPages")).Cast<object>().Select(page => (string)Get(page, "scene")).ToArray();
        static void NewCharacter(BoardPrototypeController c)
        {
            id = Guid.NewGuid().ToString("N");
            Set(c, "saveId", id); Set(c, "saveName", "Opening QA " + Heroes[heroIndex]);
            Set(c, "checkpointAttempted", false);
            Set(c, "reduceStoryMotion", heroIndex != 0); // Exercise timed fades on the Knight and reduced motion on the other heroes.
            ((GameObject)Get(c, "occupationBackdrop")).SetActive(true);
            ((GameObject)Get(c, "classMenu")).SetActive(true);
            ((GameObject)Get(c, "boardPanel")).SetActive(false);
            Call(c, "SelectOccupation", Enum.Parse(typeof(HeroOccupation), Heroes[heroIndex]));
            Check(Flag(c, "storyRunning") && Flag(c,"campaignPrelude"), "New game must start with the narrated prelude");
            Check(PageScenes(c).Length == 4 && PageScenes(c).Last() == "FirstGarden", "Prelude requires the Genesis arrival");
        }
        static void BoardReady(BoardPrototypeController c)
        {
            Check(!Flag(c, "storyRunning") && !Flag(c, "breadPlaying") && !Flag(c, "breadTransition"), "Story remained active on board");
            Check(((GameObject)Get(c, "boardPanel")).activeInHierarchy, "Board not visible");
            Check(Get(c, "chapter").ToString() == "Genesis", "Origin skipped Genesis");
            Check(Flag(c, "checkpointAttempted") && File.Exists(Path.Combine(Folder, id + ".json")), "Genesis checkpoint not written");
            Check(Get(c, "occupation").ToString() == Heroes[heroIndex], "Wrong hero on board");
            Check(!((AudioSource)Get(c, "breadVoice")).isPlaying && !((AudioSource)Get(c, "breadMusic")).isPlaying, "Origin audio leaked into board");
        }
        static void Tick()
        {
            if (!SessionState.GetBool(Key, false) || !EditorApplication.isPlaying) return;
            try
            {
                if (started == 0) started = EditorApplication.timeSinceStartup;
                if (EditorApplication.timeSinceStartup - started > 360) throw new Exception("Opening origin QA timed out at stage " + stage);
                var c = UnityEngine.Object.FindFirstObjectByType<BoardPrototypeController>();
                if (!c || Get(c, "boardActors") == null) return;
                AudioListener.pause = true;
                switch (stage)
                {
                    case 0:
                        data = JsonUtility.FromJson<OriginData>(Resources.Load<TextAsset>("Story/" + Stories[heroIndex]).text);
                        seen.Clear(); scenes.Clear(); preludePages.Clear();
                        Set(c,"saveId",null);
                        Set(c,"checkpointAttempted",false);
                        Set(c,"reduceStoryMotion",heroIndex!=0);
                        ((GameObject)Get(c,"mainTitleMenu")).SetActive(false);
                        ((GameObject)Get(c,"occupationBackdrop")).SetActive(true);
                        ((GameObject)Get(c,"classMenu")).SetActive(true);
                        Set(c,"previewOccupation",Enum.Parse(typeof(HeroOccupation),Heroes[heroIndex]));
                        Call(c,"PreviewHeroStory");
                        Check(Flag(c,"previewingOrigin") && Flag(c,"breadPlaying"),"Origin preview did not open");
                        stage=1; break;
                    case 1:
                        if (!Flag(c,"breadPlaying"))
                        {
                            Check(seen.Count==data.epilogue.Length && scenes.SetEquals(data.epilogue.Select(p=>p.scene)),
                                "Missing optional voiced pages or stills: "+seen.Count);
                            Check(!Flag(c,"previewingOrigin") && ((GameObject)Get(c,"classMenu")).activeInHierarchy &&
                                !Flag(c,"checkpointAttempted"),"Origin preview created a checkpoint or missed class selection");
                            NewCharacter(c); stage=2; break;
                        }
                        if (Flag(c,"breadTransition")) break;
                        int line=(int)Get(c,"breadLine");
                        var voice=(AudioSource)Get(c,"breadVoice");
                        var music=(AudioSource)Get(c,"breadMusic");
                        Check(line>=0 && line<data.epilogue.Length,"Invalid optional origin page");
                        Check(voice.clip==Resources.Load<AudioClip>($"PrototypeAudio/{Voices[heroIndex]}/{line}"),"Wrong origin narration");
                        Check(music.clip && music.clip.name==Hymns[heroIndex],"Wrong origin hymn");
                        Check(((RawImage)Get(c,"storyImage")).texture==Resources.Load<Texture2D>("Story/"+data.epilogue[line].scene),
                            "Wrong origin still on page "+line);
                        seen.Add(line);scenes.Add(data.epilogue[line].scene);
                        Call(c,"AdvanceStory");break;
                    case 2:
                        if (!Flag(c,"storyRunning"))
                        {
                            Check(preludePages.Count==4,"Incomplete shared prelude");
                            stage=4;break;
                        }
                        if (Flag(c,"breadTransition")) break;
                        int preludeLine=(int)Get(c,"breadLine");
                        Check(Flag(c,"campaignPrelude") && !File.Exists(Path.Combine(Folder,id+".json")),
                            "Origin replay or checkpoint before the prelude ended");
                        Check(((AudioSource)Get(c,"breadVoice")).clip==
                            Resources.Load<AudioClip>($"PrototypeAudio/PreludeVoice/{preludeLine}"),"Wrong prelude clip");
                        preludePages.Add(preludeLine);
                        Call(c,"AdvanceStory");break;
                    case 5:
                        if (Flag(c,"storyRunning")) {Call(c,"SkipStory");break;}
                        stage=8;break;
                    case 4:
                        BoardReady(c);
                        Debug.Log($"PASS optional origin {Heroes[heroIndex]}: {seen.Count} voiced pages, {scenes.Count} stills, original hymn. Four-page prelude and Genesis checkpoint passed.");
                        if (SessionState.GetString(Key + ".only", "") != "FutureWarrior")
                        {
                            NewCharacter(c); stage = 5; break;
                        }
                        if (Flag(c,"moving") || !Flag(c,"EdenPatrolReady")) break;
                        var board = (BoardRun)Get(c,"run");
                        foreach (var enemy in board.Encounters.All) Call(enemy,"Defeat");
                        firstStep = ((IReadOnlyList<BoardSpace>)Get(board,"TravelOptions"))[0];
                        ((BoardSpace[])Get(board,"ChestSpaces"))[0] = firstStep;
                        startMinute = (int)Get(board,"EdenMinutes");
                        Check(board.TryRoll(5), "Test roll failed");
                        Call(c,"AppendEdenHex",firstStep);
                        Call(c,"AppendEdenHex",BoardSpace.Start);
                        Check(((IList)Get(c,"edenPlan")).Count == 2, "Path selection failed");
                        ((Button)Get(c,"edenEnd")).onClick.Invoke();
                        Check(Flag(c,"moving"), "End Turn discarded the queued path");
                        stage=12; break;
                    case 12:
                        if (Flag(c,"moving")) break;
                        Check(Flag(c,"edenChestOffer"), "Mid-route chest was bypassed");
                        Call(c,"ResolveEdenChestChoice",false);
                        stage=13; break;
                    case 13:
                        if (Flag(c,"moving")) break;
                        if (!Flag(c,"EdenPatrolReady")) break;
                        var routeBoard = (BoardRun)Get(c,"run");
                        Check(routeBoard.Position==BoardSpace.Start && routeBoard.CanRoll && routeBoard.LandedExactly
                            && (int)Get(routeBoard,"EdenMinutes")==startMinute+120, "End Turn failed to land after two steps");
                        ((BoardSpace[])Get(routeBoard,"ChestSpaces"))[0] = BoardSpace.Boss;
                        Check(routeBoard.TryRoll(5), "Second roll failed");
                        Call(c,"AppendEdenHex",firstStep);
                        ((Button)Get(c,"edenProceed")).onClick.Invoke();
                        stage=14; break;
                    case 14:
                        if (Flag(c,"moving")) break;
                        var partialBoard = (BoardRun)Get(c,"run");
                        Check(partialBoard.Position==firstStep && partialBoard.RemainingSteps==4, "Proceed lost moves");
                        ((Button)Get(c,"edenEnd")).onClick.Invoke();
                        Check(partialBoard.CanRoll && partialBoard.Position==firstStep && (int)Get(partialBoard,"EdenMinutes")==startMinute+180,
                            "Empty End Turn moved or consumed time");
                        Debug.Log("PASS queued End Turn, chest interruption and resume, Proceed and empty End Turn");
                        SessionState.EraseBool(Key); EditorApplication.Exit(0); return;
                    case 8:
                        BoardReady(c);
                        checkpointBeforeLoad = File.ReadAllText(Path.Combine(Folder, id + ".json"));
                        Call(c, "OpenLoadMenu");
                        var saves = (IList)Get(c, "savedCampaigns");
                        int selected = -1;
                        for (int i = 0; i < saves.Count; i++) if ((string)Get(saves[i], "id") == id) selected = i;
                        Check(selected >= 0, "Isolated opening checkpoint did not validate for load");
                        Set(c, "selectedSave", selected);
                        previousController = c.GetInstanceID(); stage = 9;
                        Call(c, "LoadSelectedSave"); break;
                    case 9:
                        if (c.GetInstanceID() == previousController) break;
                        Check(!Flag(c, "storyRunning") && !Flag(c, "breadPlaying"), "Load replayed the opening story");
                        Check(Get(c, "chapter").ToString() == "Genesis" && (string)Get(c, "saveId") == id, "Wrong save loaded");
                        Check(File.ReadAllText(Path.Combine(Folder, id + ".json")) == checkpointBeforeLoad, "Load rewrote checkpoint");
                        Call(c, "ResetBoard");
                        Check(!Flag(c, "storyRunning") && !Flag(c, "breadPlaying"), "Board restart replayed the origin");
                        previousController = c.GetInstanceID(); stage = 10;
                        Call(c, "TravelToNextChapter");
                        Check(!Flag(c, "breadPlaying"), "Origin replayed after Genesis"); break;
                    case 10:
                        if (c.GetInstanceID() == previousController) break;
                        Check(Get(c, "chapter").ToString() == "Noah", "Post-Genesis travel did not reach Noah");
                        Check(Get(c, "occupation").ToString() == Heroes[heroIndex] && (string)Get(c, "saveId") == id, "Travel lost hero/save identity");
                        Check(!Flag(c, "breadPlaying"), "Noah arrival replayed origin");
                        if (Flag(c, "storyRunning")) { Call(c, "AdvanceStory"); break; }
                        Debug.Log("PASS opening skip, unchanged save reload, board restart, direct Noah travel: " + Heroes[heroIndex]);
                        if (SessionState.GetString(Key + ".only", "") != "" || ++heroIndex >= Heroes.Length)
                        {
                            Debug.Log("PASS OpeningOriginsPlaybackQA. Isolated saves: " + Folder);
                            SessionState.EraseBool(Key); EditorApplication.Exit(0); return;
                        }
                        typeof(BoardPrototypeController).GetField("nextChapterEntry", F).SetValue(null, null);
                        typeof(BoardPrototypeController).GetField("resumeCheckpoint", F).SetValue(null, false);
                        previousController = c.GetInstanceID(); stage = 11;
                        SceneManager.LoadScene("GeneratedBoardPrototype"); break;
                    case 11:
                        if (c.GetInstanceID() != previousController) stage = 0;
                        break;
                }
            }
            catch (Exception ex)
            {
                Debug.LogException(ex); SessionState.EraseBool(Key); EditorApplication.Exit(1);
            }
        }
    }
}
