using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private static string triviaCoverageFile;
        private string triviaRun = Guid.NewGuid().ToString("N");
        private void LogTriviaCoverage(string eventName, BibleQuestion card, string detail = "", QuestionDifficulty? tier = null, QuestionFormat? format = null)
        {
            if (constructFighting) return;
            try
            {
                if (triviaCoverageFile == null)
                {
                    string directory = Path.Combine(Application.persistentDataPath, "PlaytestLogs");
                    Directory.CreateDirectory(directory);
                    triviaCoverageFile = Path.Combine(directory, $"TriviaCoverage-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.tsv");
                    File.WriteAllText(triviaCoverageFile, "utc\trun\tsave\tboard\tclass\tevent\ttier\tformat\tid\tsource\tcontext\tdetail\tprompt\tcontentKey\n");
                }
                string key = card == null ? "" : QuestionHistory.Key(card);
                bool Contains(BibleQuestion[] cards) => cards != null && System.Array.Exists(cards, q => QuestionHistory.Key(q) == key);
                string source = card == null ? "pool" : Contains(chapterCards) ? "current-board" : Contains(reviewCards) ? "earlier-board" : IsCombatFallback(card) ? "bible-wide-fallback" : "outside-topic";
                string context = innStay != null ? (healingScroll ? "healing-scroll-exception" : "inn-exception") :
                    battle?.VeiledDefense == true ? "veil-exception" : InMosesQuiz ? "Moses-quiz" : StoryEnemy ? "enemy" : "board-event";
                string Clean(string value) => (value ?? "").Replace('\t',' ').Replace('\r',' ').Replace('\n',' ');
                File.AppendAllText(triviaCoverageFile, string.Join("\t", DateTime.UtcNow.ToString("O"), triviaRun,
                    saveId, chapter, occupation, eventName, card?.Difficulty ?? tier, card?.Format ?? format, Clean(card?.Id), source, context, Clean(detail), Clean(card?.Prompt), Clean(key)) + "\n");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            { Debug.LogWarning("Could not write trivia coverage: " + ex.Message); }
        }

        private bool GenesisPlaytest =>
#if GENESIS_TABLETOP_PLAYTEST
            !constructFighting && chapter == BoardChapter.Genesis;
#else
            false;
#endif
        private const string GenesisLogPreference = "GenesisCombatLogEnabled";
        private const string CampaignLogHeader = "utc\tevent\tsave\tclass\tlevel\tscore\tweapon\tarmor\theroHP\tfaith\tworldFear\tenemy\tenemyHP\tenemyFear\tboard\tremainingRegular\tarmorHP\tdetail";
        private static string genesisLogFile;
        private bool GenesisLogging => PlayerPrefs.GetInt(GenesisLogPreference, 1) != 0;
        private string GenesisLoggingLabel => "Combat logging: " + (GenesisLogging ? "On" : "Off");

        private void ToggleGenesisLogging()
        {
            bool enabling = !GenesisLogging;
            if (!enabling) LogGenesis("logging-off", "");
            PlayerPrefs.SetInt(GenesisLogPreference, enabling ? 1 : 0);
            PlayerPrefs.Save();
            if (enabling) LogGenesis("logging-on", $"silver={campaignLoot?.Silver}");
        }

        private void LogSilverChange(string source, int before, string detail)
        {
            int after = campaignLoot.Silver;
            if (before != after)
                LogGenesis("economy-silver", $"source={source} before={before} after={after} delta={after - before} | {detail}");
        }

        private void LogEconomyRecovery(string source, int health, int faith, string detail)
        {
            LogGenesis("economy-recovery", $"source={source} hp={health} faith={faith} | {detail}");
        }

        private void LogArmorWear(int before, string phase)
        {
            int after = gear.Worn(false).HP;
            if (after < before)
                LogGenesis("economy-wear", $"durability={before - after} before={before} after={after} | {phase}");
        }

        private void LogGenesis(string kind, string detail)
        {
            if (constructFighting || !GenesisLogging || (!GenesisPlaytest && string.IsNullOrEmpty(saveId))) return;
            try
            {
                if (genesisLogFile == null)
                {
                    string directory = Path.Combine(Application.persistentDataPath, "PlaytestLogs");
                    Directory.CreateDirectory(directory);
                    string path = Path.Combine(directory, $"{(GenesisPlaytest ? "Genesis" : "CampaignCombat")}-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.tsv");
                    File.WriteAllText(path, CampaignLogHeader + "\n");
                    genesisLogFile = path;
                }
                string row = string.Join("\t", DateTime.UtcNow.ToString("O"), kind, saveId, occupation,
                    run?.HeroLevel, run?.Score, gear.Weapon, gear.Armor, battle?.WarriorHealth ?? warriorHealth,
                    battle?.Faith ?? warriorFaith, run?.Fear, battle == null ? "" : battleEnemyName,
                    battle?.EnemyHealth, battle?.PersonalFear, chapter,
                    run?.Encounters.All.Count(e => !e.Defeated), gear.Worn(false).HP, detail.Replace('\t',' ').Replace('\n',' ').Replace('\r',' '));
                File.AppendAllText(genesisLogFile, row + "\n");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Debug.LogWarning("Could not write Genesis combat log: " + ex.Message);
            }
        }
    }
}
