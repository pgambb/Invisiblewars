using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace InvisibleWars
{
    [Serializable]
    internal sealed class CampaignCheckpoint
    {
        public const int CurrentVersion = 5;
        public int version;
        public string id;
        public string name;
        public string chapter;
        public string occupation;
        public int health;
        public int faith;
        public int faithBlessing;
        public bool hipInjury;
        public int score;
        public bool expandedPouch;
        public string lastConsumedTreasure;
        public LootProgress lootProgress;
        public int encounterSeed;
        public long savedUtcTicks;
        public string[] usedQuestions;
        public ItemStack[] inventory;
        public int weaponUpgrade;
        public int armorUpgrade;
        public int lastUpgradeLevel;

        [Serializable]
        internal sealed class ItemStack
        {
            public string item;
            public int count;
        }

        public bool TryRead(out BoardChapter board, out HeroOccupation hero, out TreasureInventory items)
        {
            items = new TreasureInventory();
            bool validBoard = TryNamedValue(chapter, out board);
            bool validHero = TryNamedValue(occupation, out hero);
            int heroLevel = HeroOccupations.LevelForScore(score);
            if (version is < 1 or > CurrentVersion || !validBoard || !validHero ||
                !Guid.TryParseExact(id, "N", out _) || string.IsNullOrWhiteSpace(name) ||
                name.Length > CampaignSaveStore.MaxNameLength || faith < 0 || score < 0 ||
                health <= 0 || health > HeroOccupations.MaxHealth(hero, heroLevel) - (hipInjury ? 2 : 0) ||
                faithBlessing is < 0 or > 6 || hipInjury != (faithBlessing > 0) ||
                faith > HeroOccupations.MaxFaith(hero, heroLevel) + faithBlessing ||
                !new HeroGear(weaponUpgrade, armorUpgrade, lastUpgradeLevel).IsValid(heroLevel) || !lootProgress.IsValid ||
                inventory == null || inventory.Length > TreasureInventory.ExpandedMaxUnique + TreasureInventory.MaxTreasures || usedQuestions == null ||
                Array.Exists(usedQuestions, string.IsNullOrWhiteSpace))
                return false;

            if (expandedPouch)
                items.Expand();
            if (!string.IsNullOrEmpty(lastConsumedTreasure) && TryNamedValue(lastConsumedTreasure, out Treasure last))
                items.LastConsumed = last;
            foreach (var stack in inventory)
            {
                if (stack == null || !TryNamedValue(stack.item, out Treasure item) ||
                    !items.TryRestoreStack(item, stack.count))
                    return false;
            }
            return true;
        }

        private static bool TryNamedValue<T>(string name, out T value) where T : struct, Enum =>
            Enum.TryParse(name, out value) && Enum.IsDefined(typeof(T), value) && value.ToString() == name;
    }

    internal sealed class CampaignSaveStore
    {
        public const int MaxNameLength = 32;
        private readonly string directory;

        public CampaignSaveStore(string directory)
        {
            this.directory = directory;
        }

        public List<CampaignCheckpoint> List(out bool skippedFiles)
        {
            var saves = new List<CampaignCheckpoint>();
            skippedFiles = false;
            if (!Directory.Exists(directory))
                return saves;

            foreach (string path in Directory.EnumerateFiles(directory, "*.json"))
            {
                try
                {
                    var save = JsonUtility.FromJson<CampaignCheckpoint>(File.ReadAllText(path));
                    if (save == null || save.id != Path.GetFileNameWithoutExtension(path) ||
                        !save.TryRead(out _, out _, out _))
                        skippedFiles = true;
                    else
                        saves.Add(save);
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
                {
                    skippedFiles = true;
                }
            }
            saves.Sort((left, right) => right.savedUtcTicks.CompareTo(left.savedUtcTicks));
            return saves;
        }

        public void Delete(string id)
        {
            if (!Guid.TryParseExact(id, "N", out _))
                throw new ArgumentException("Invalid campaign save ID.", nameof(id));
            File.Delete(Path.Combine(directory, id + ".json"));
        }

        public void Write(CampaignCheckpoint save)
        {
            Directory.CreateDirectory(directory);
            string destination = Path.Combine(directory, save.id + ".json");
            string temporary = destination + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllText(temporary, JsonUtility.ToJson(save, true));
                if (File.Exists(destination))
                    File.Replace(temporary, destination, null);
                else
                    File.Move(temporary, destination);
            }
            finally
            {
                File.Delete(temporary);
            }
        }
    }
}
