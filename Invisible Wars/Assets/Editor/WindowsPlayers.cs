using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace InvisibleWars.Editor
{
    [InitializeOnLoad]
    public static class WindowsPlayers
    {
        private const string ConstructSession = "InvisibleWars.PlayConstruct";
        private const string EntryScene = "Assets/Scenes/GeneratedBoardPrototype.unity";

        static WindowsPlayers()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredEditMode)
                    SessionState.EraseBool(ConstructSession);
            };
        }

        [MenuItem("Invisible Wars/The Construct/Play in Editor")]
        public static void PlayConstruct()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode ||
                !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(EntryScene);
            SessionState.SetBool(ConstructSession, true);
            EditorApplication.EnterPlaymode();
        }

        [MenuItem("Invisible Wars/Build Windows/The Construct")]
        public static void BuildConstruct() => Build(true);

        [MenuItem("Invisible Wars/Build Windows/Campaign")]
        public static void BuildCampaign() => Build(false);

        [MenuItem("Invisible Wars/Build Windows/Genesis Tabletop Playtest")]
        public static void BuildGenesisPlaytest()
        {
            TabletopCombatQA.Run();
            Build(false, true);
        }

        public static void BuildMainCampaign() => Build(false, main: true);

        // Local balance playtests keep the campaign identity and leave release files in place.
        public static void BuildBalancePlaytest() => Build(false, main: true, playtest: true);

        public static void BuildWindowsRelease()
        {
            TabletopCombatQA.Run();
            BuildConstruct();
            BuildMainCampaign();
        }

        private static void Build(bool construct, bool genesis = false, bool main = false, bool playtest = false)
        {
            string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (scenes.FirstOrDefault() != EntryScene)
                throw new InvalidOperationException("The Genesis title scene must be first in Build Settings.");

            string root = Path.Combine(Path.GetDirectoryName(Application.dataPath), "Builds");
            string folder = playtest ? "Balance Playtest" : main ? "Main Campaign" : genesis ? "Genesis Tabletop Playtest" : construct ? "The Construct" : "WildernessPursuit";
            string executable = genesis ? "Genesis Tabletop Playtest.exe" : construct ? "The Construct.exe" : "Invisible Wars.exe";
            string previousName = PlayerSettings.productName;
            try
            {
                // The shipped campaign uses this Unity product identity for saves and preferences.
                PlayerSettings.productName = main ? "Invisible Wars" : genesis ? "Genesis Tabletop Playtest" : construct ? "The Construct" : "Invisible Wars Noah Weapons Trial";
                var options = new BuildPlayerOptions
                {
                    scenes = scenes,
                    target = BuildTarget.StandaloneWindows64,
                    locationPathName = Path.Combine(root, folder, executable),
                    extraScriptingDefines = genesis ? new[] { "GENESIS_TABLETOP_PLAYTEST" } : construct ? new[] { "INVISIBLE_WARS_CONSTRUCT" } : Array.Empty<string>()
                };
                var summary = BuildPipeline.BuildPlayer(options).summary;
                if (summary.result != BuildResult.Succeeded)
                    throw new InvalidOperationException(executable + " build failed: " + summary.result);
                if (construct || main)
                {
                    string repo = Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
                    string output = Path.Combine(root, folder, "Tactical");
                    Directory.CreateDirectory(output);
                    foreach(string file in Directory.GetFiles(Path.Combine(repo,"art","tactical"), "*.png"))
                        File.Copy(file, Path.Combine(output,Path.GetFileName(file)), true);
                    File.Copy(Path.Combine(repo,"planning","TacticalBalance.json"),Path.Combine(root,folder,"TacticalBalance.json"),true);
                }
                Debug.Log(executable + " built successfully. v" + PlayerSettings.bundleVersion);
            }
            finally
            {
                PlayerSettings.productName = previousName;
            }
        }
    }
}
