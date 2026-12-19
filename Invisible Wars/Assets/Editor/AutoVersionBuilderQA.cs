using System;
using System.IO;
using UnityEngine;

namespace InvisibleWars.Editor
{
    public static class AutoVersionBuilderQA
    {
        public static void Run()
        {
            void Check(bool condition, string message) { if (!condition) throw new Exception(message); }
            Check(AutoVersionBuilder.ResolveVersion("v0.2.0-5-ga1b2c3d", 30) == "0.2.0.5", "tag distance");
            Check(AutoVersionBuilder.ResolveVersion("v0.2.0-0-ga1b2c3d", 30) == "0.2.0.0", "exact tag");
            Check(AutoVersionBuilder.ResolveVersion("a1b2c3d", 30) == "0.0.0.30", "untagged");
            Check(AutoVersionBuilder.ResolveVersion("unrelated-tag-5-ga1b2c3d", 30) == "0.0.0.30", "invalid tag");
            Check(GameVersion.Format("0.2.0.5\na1b2c3d\n", "0001") == "v0.2.0.5 (a1b2c3d)", "runtime label");
            Check(GameVersion.Format(null, "0001") == "v0001", "missing resource");
            string temp = Path.Combine(Path.GetTempPath(), "Invisible Wars Version QA " + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(temp);
            bool outsideFailed = false, missingFailed = false;
            try { AutoVersionBuilder.Git(temp, "rev-parse --short HEAD"); } catch { outsideFailed = true; }
            try { AutoVersionBuilder.Git(temp, "--version", "invisible-wars-missing-git-qa"); } catch { missingFailed = true; }
            Check(outsideFailed && missingFailed, "Git failures must be reported to fallback handler");
            AutoVersionBuilder.Git(temp, "init");
            AutoVersionBuilder.Git(temp, "-c user.name=VersionQA -c user.email=qa@example.invalid commit --allow-empty -m initial");
            string desc = AutoVersionBuilder.Git(temp, "describe --tags --long --always");
            Check(AutoVersionBuilder.ResolveVersion(desc, 1) == "0.0.0.1", "real untagged repository");
            AutoVersionBuilder.Git(temp, "tag v0.2.0");
            Check(AutoVersionBuilder.ResolveVersion(AutoVersionBuilder.Git(temp, "describe --tags --long --always"), 1) == "0.2.0.0", "real exact tag");
            AutoVersionBuilder.Git(temp, "-c user.name=VersionQA -c user.email=qa@example.invalid commit --allow-empty -m next");
            Check(AutoVersionBuilder.ResolveVersion(AutoVersionBuilder.Git(temp, "describe --tags --long --always"), 2) == "0.2.0.1", "real tag distance");
            // Leave the isolated temporary repository for inspection; never mutate the project Git history.
            AutoVersionBuilder.SyncVersion();
            Debug.Log("AutoVersionBuilder QA passed. " + GameVersion.Current);
        }
    }
}
