using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class NoahWeaponTrialBuild
{
    [MenuItem("Invisible Wars/Build Noah Weapons Trial")]
    public static void Build()
    {
        string previous = PlayerSettings.productName;
        try
        {
            PlayerSettings.productName = "Invisible Wars Noah Weapons Trial";
            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/NoahValley.unity" },
                locationPathName = Path.Combine(Path.GetDirectoryName(Application.dataPath),
                    "Builds", "NoahWeaponsTrial", "Noah Weapons Trial.exe"),
                target = BuildTarget.StandaloneWindows64,
                extraScriptingDefines = new[] { "NOAH_WEAPON_TRIAL" }
            };
            if (BuildPipeline.BuildPlayer(options).summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Noah weapons trial build failed.");
        }
        finally { PlayerSettings.productName = previous; }
    }
}
