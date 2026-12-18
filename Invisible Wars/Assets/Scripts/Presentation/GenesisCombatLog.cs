using System;
using System.IO;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private bool GenesisPlaytest =>
#if GENESIS_TABLETOP_PLAYTEST
            !constructFighting && chapter == BoardChapter.Genesis;
#else
            false;
#endif
        private const string GenesisLogPreference = "GenesisCombatLogEnabled";
        private static string genesisLogFile;
        private bool GenesisLogging => PlayerPrefs.GetInt(GenesisLogPreference, 1) != 0;
        private string GenesisLoggingLabel => "Combat logging: " + (GenesisLogging ? "On" : "Off");

        private void ToggleGenesisLogging()
        {
            bool enabling = !GenesisLogging;
            if (!enabling) LogGenesis("logging-off", "");
            PlayerPrefs.SetInt(GenesisLogPreference, enabling ? 1 : 0);
            PlayerPrefs.Save();
            if (enabling) LogGenesis("logging-on", "");
        }

        private void LogGenesis(string kind, string detail)
        {
            if (!GenesisPlaytest || !GenesisLogging) return;
            try
            {
                if (genesisLogFile == null)
                {
                    string directory = Path.Combine(Application.persistentDataPath, "PlaytestLogs");
                    Directory.CreateDirectory(directory);
                    string path = Path.Combine(directory, $"Genesis-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.tsv");
                    File.WriteAllText(path, "utc\tevent\tsave\tclass\tlevel\tscore\tweapon\tarmor\theroHP\tfaith\tworldFear\tenemy\tenemyHP\tenemyFear\tdetail\n");
                    genesisLogFile = path;
                }
                string row = string.Join("\t", DateTime.UtcNow.ToString("O"), kind, saveId, occupation,
                    run?.HeroLevel, run?.Score, gear.Weapon, gear.Armor, battle?.WarriorHealth ?? warriorHealth,
                    battle?.Faith ?? warriorFaith, run?.Fear, battle == null ? "" : battleEnemyName,
                    battle?.EnemyHealth, run == null ? null : battle?.AvailableFear(run) - run.Fear, detail.Replace('\t',' ').Replace('\n',' ').Replace('\r',' '));
                File.AppendAllText(genesisLogFile, row + "\n");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Debug.LogWarning("Could not write Genesis combat log: " + ex.Message);
            }
        }
    }
}
