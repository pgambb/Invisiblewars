using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace InvisibleWars.Editor
{
    public sealed class AutoVersionBuilder : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        public int callbackOrder => -10000;
        private const string AssetPath = "Assets/Resources/BuildVersion.txt";
        private static string builtLabel;

        public void OnPreprocessBuild(BuildReport report) => SyncVersion();

        public void OnPostprocessBuild(BuildReport report)
        {
            // Unity may still report Unknown while post-build callbacks run.
            if (report.summary.result == BuildResult.Failed || report.summary.result == BuildResult.Cancelled) return;
            string output = report.summary.outputPath;
            string directory = Directory.Exists(output) ? output : Path.GetDirectoryName(output);
            if (!string.IsNullOrEmpty(directory))
                File.WriteAllText(Path.Combine(directory, "release.txt"), builtLabel + "\n");
        }

        [MenuItem("Tools/Versioning/Sync Version Now")]
        public static void SyncVersion()
        {
            string version = PlayerSettings.bundleVersion;
            string hash = "";
            try
            {
                string cwd = Path.GetDirectoryName(Application.dataPath);
                string described = Git(cwd, "describe --tags --long --always");
                string countText = Git(cwd, "rev-list --count HEAD");
                if (!int.TryParse(countText, NumberStyles.None, CultureInfo.InvariantCulture, out int count) || count < 1)
                    throw new InvalidOperationException("Git returned an invalid commit count.");
                hash = Git(cwd, "rev-parse --short HEAD");
                if (!Regex.IsMatch(hash, @"\A[0-9a-fA-F]+\z"))
                    throw new InvalidOperationException("Git returned an invalid commit hash.");
                version = ResolveVersion(described, count);
                if (Git(cwd, "rev-parse --is-shallow-repository") == "true")
                    Debug.LogWarning("Versioning: shallow Git history may undercount commits; fetch full history and tags for releases.");
                PlayerSettings.bundleVersion = version;
                PlayerSettings.Android.bundleVersionCode = count;
                PlayerSettings.iOS.buildNumber = count.ToString(CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                version = PlayerSettings.bundleVersion;
                hash = ""; // Never pair a fallback version with stale Git metadata.
                Debug.LogWarning("Versioning: keeping existing version " + version + ". " + ex.Message);
            }
            string contents = version + "\n" + hash + "\n";
            string path = Path.Combine(Path.GetDirectoryName(Application.dataPath), AssetPath);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, contents);
            AssetDatabase.ImportAsset(AssetPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            builtLabel = GameVersion.Format(contents, version);
            Debug.Log("Versioning: " + builtLabel);
        }

        internal static string ResolveVersion(string described, int count)
        {
            var match = Regex.Match(described, @"\Av?(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)-([0-9]+)-g[0-9a-fA-F]+\z");
            if (match.Success)
                return match.Groups[1].Value + "." + match.Groups[2].Value + "." + match.Groups[3].Value + "." + match.Groups[4].Value;
            if (!Regex.IsMatch(described, @"\A[0-9a-fA-F]+\z"))
                Debug.LogWarning("Versioning: nearest tag is not vMAJOR.MINOR.PATCH; using commit-count fallback.");
            return "0.0.0." + count.ToString(CultureInfo.InvariantCulture);
        }

        internal static string Git(string cwd, string arguments, string executable = "git")
        {
            // Trust only the current project's enclosing repository for this process.
            // Avoid changing the user's global Git safe.directory configuration.
            for (var directory = new DirectoryInfo(cwd); directory != null; directory = directory.Parent)
                if (Directory.Exists(Path.Combine(directory.FullName, ".git")) || File.Exists(Path.Combine(directory.FullName, ".git")))
                {
                    string safe = directory.FullName.Replace('\\', '/').Replace("\"", "\\\"");
                    arguments = "-c safe.directory=\"" + safe + "\" " + arguments;
                    break;
                }
            using var process = new Process { StartInfo = new ProcessStartInfo {
                FileName = executable, Arguments = arguments, WorkingDirectory = cwd,
                UseShellExecute = false, CreateNoWindow = true,
                RedirectStandardOutput = true, RedirectStandardError = true
            }};
            process.Start();
            var output = process.StandardOutput.ReadToEndAsync();
            var error = process.StandardError.ReadToEndAsync();
            if (!process.WaitForExit(10000))
            {
                process.Kill();
                throw new TimeoutException("Git command timed out: " + arguments);
            }
            string stdout = output.GetAwaiter().GetResult().Trim();
            string stderr = error.GetAwaiter().GetResult().Trim();
            if (process.ExitCode != 0) throw new InvalidOperationException("git " + arguments + ": " + stderr);
            return stdout;
        }
    }
}
