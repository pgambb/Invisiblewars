using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace InvisibleWars.Editor
{
    public static class GenesisRoutePreviewBuild
    {
        public const string Scene = "Assets/Scenes/GenesisRouteStudy.unity";

        [MenuItem("Invisible Wars/Build Windows/Genesis Route Study")]
        public static void Build()
        {
            string folder = Path.GetFullPath("Builds/Genesis Route Study");
            Directory.CreateDirectory(folder);
            var result = BuildPipeline.BuildPlayer(new[] { Scene }, Path.Combine(folder, "Genesis Route Study.exe"),
                BuildTarget.StandaloneWindows64, BuildOptions.None);
            if (result.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Genesis route study build failed.");
        }
    }
}
