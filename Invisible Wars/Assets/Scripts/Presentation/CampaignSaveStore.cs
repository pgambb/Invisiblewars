using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace InvisibleWars
{
    [Serializable]
    internal sealed class CampaignCheckpoint
    {
        public const int CurrentVersion = 12;
        internal bool UpgradeVersion()
        {
            if (version == CurrentVersion) return true;
            if (version < 1 || version > CurrentVersion) return false;
            if (!gearStorage.UpgradeDurability(armorUpgrade, version)) return false;
            version = CurrentVersion;
            return true;
        }
        public PrayerProgress prayer;
        public int version;
        public bool genesisSupplied, defeatHistoryTracked;
        internal bool ResetAttemptQuestions()
        {
            // Joseph's post-battle checkpoint resumes the epilogue, not a new attempt.
            if (questionHistory == null || (chapter == nameof(BoardChapter.Joseph) && josephDialogue?.revealed == true))
                return false;
            var retained = Array.FindAll(questionHistory, row => row.board != chapter);
            if (retained.Length == questionHistory.Length) return false;
            questionHistory = retained;
            return true;
        }

        internal bool SupplyLegacyStart(BoardChapter board, HeroOccupation hero, TreasureInventory items)
        {
            // Earlier chapter checkpoints used the same schema as .32. Only match
            // untouched opening stats. An empty pouch alone never qualifies.
            if (genesisSupplied || board != BoardChapter.Genesis || score != 0 ||
                health != (hero == HeroOccupation.BibleScholar ? 10 : hero == HeroOccupation.Minister ? 11 : 12) ||
                faith != (hero == HeroOccupation.ProdigalSon ? 1 : 0)) return false;
            var supplies = new[] { Treasure.HearthCake, Treasure.ElijahWater };
            int missing = 0;
            foreach (var t in supplies) if (items.Count(t)==0) missing++;
            if (items.ItemCount + missing > items.ItemCapacity) return false;
            var stacks = new List<ItemStack>(inventory);
            foreach (var t in supplies)
            {
                int shortfall = 3 - items.Count(t);
                if (shortfall <= 0) continue;
                if (!items.AcceptStack(t,shortfall)) return false;
                var stack = stacks.Find(s=>s.item==t.ToString());
                if (stack==null) stacks.Add(new ItemStack { item=t.ToString(), count=3, backpack=items.InBackpack(t) });
                else stack.count=3;
            }
            inventory=stacks.ToArray();
            genesisSupplied=true;
            return true;
        }
        // Explicitly marked reproduction copies only; ordinary checkpoints default to false.
        public bool idolPlaytest;
        public string id;
        public string name;
        public string chapter;
        public string occupation;
        public int health;
        public int faith;
        public int faithBlessing;
        public string[] leadershipVictories;
        public bool hipInjury;
        public int score;
        public bool expandedPouch;
        public BackpackTier backpackTier;
        public string activeTent;
        public string lastConsumedTreasure;
        public LootProgress lootProgress;
        public int encounterSeed;
        public long savedUtcTicks;
        // Legacy/completed-board history; current-board records live in questionHistory.
        public string[] usedQuestions;
        public QuestionHistoryRecord[] questionHistory;
        public ItemStack[] inventory;
        public EquipmentLoadout knightLoadout;
        public GearStorage gearStorage;
        public int weaponUpgrade;
        public int armorUpgrade;
        public int lastUpgradeLevel;
        public int firstAdvancedSkill;
        public AngelCheckpoint angels;
        public int spiritGift;
        public JosephDialogueProgress josephDialogue;

        [Serializable]
        internal sealed class ItemStack
        {
            public string item;
            public int count;
            public bool backpack;
        }

        // Normalize old unlimited stacks on the in-memory checkpoint only.
        // Write through the normal save pipeline, never during save enumeration.
        private void NormalizeSupplies()
        {
            var owned = new HashSet<Treasure>();
            long extra = 0;
            int Normalize(Treasure item, int count)
            {
                if (count < 1) return count;
                int kept = TreasureInventory.IsTreasure(item) && !owned.Add(item)
                    ? 0 : Math.Min(count, TreasureInventory.StackLimit(item));
                extra += (long)(TreasureInventory.IsTreasure(item) ? (kept == 0 ? 1 : 0) : count-kept)
                    * CampaignLoot.ExcessItemSilver(item);
                return kept;
            }
            if (inventory != null)
                foreach (var s in inventory)
                    if (s != null && TryNamedValue(s.item, out Treasure item))
                        s.count = Normalize(item, s.count);
            if (gearStorage.supplies != null)
            {
                var kept = new List<StoredSupply>();
                foreach (var entry in gearStorage.supplies)
                {
                    var s = entry;
                    if (s.count > 0 && Enum.IsDefined(typeof(Treasure), s.item))
                    {
                        s.count = Normalize(s.item, s.count);
                        if (s.count == 0) continue;
                    }
                    kept.Add(s);
                }
                gearStorage.supplies = kept.ToArray();
            }
            lootProgress.silver = (int)Math.Min(int.MaxValue, lootProgress.silver + extra);
        }

        public bool TryRead(out BoardChapter board, out HeroOccupation hero, out TreasureInventory items)
        {
            NormalizeSupplies();
            items = new TreasureInventory();
            bool validBoard = TryNamedValue(chapter, out board);
            bool validHero = TryNamedValue(occupation, out hero);
            int heroLevel = HeroOccupations.LevelForScore(score);
            items.Configure(heroLevel, hero);
            if (expandedPouch) items.Expand();
            if (!UpgradeVersion() || !validBoard || !validHero || !items.RestoreBackpack(backpackTier) ||
                !Guid.TryParseExact(id, "N", out _) || string.IsNullOrWhiteSpace(name) ||
                name.Length > CampaignSaveStore.MaxNameLength || faith < 0 || score < 0 ||
                health <= 0 || health > HeroOccupations.MaxHealth(hero, heroLevel) - (hipInjury ? 2 : 0) ||
                faithBlessing is < 0 or > 6 || hipInjury != (faithBlessing > 0) ||
                (leadershipVictories?.Length ?? 0) > (hero == HeroOccupation.ProdigalSon ? 3 : 0) ||
                (leadershipVictories != null && (Array.Exists(leadershipVictories, string.IsNullOrWhiteSpace) ||
                    new HashSet<string>(leadershipVictories).Count != leadershipVictories.Length)) ||
                faith > HeroOccupations.SavedFaithLimit(hero, heroLevel) + faithBlessing + (leadershipVictories?.Length ?? 0) ||
                !new HeroGear(weaponUpgrade, armorUpgrade, lastUpgradeLevel, knightLoadout, gearStorage).IsValid(heroLevel) || !lootProgress.IsValid ||
                inventory == null || inventory.Length > items.MaximumSavedStacks || usedQuestions == null ||
                Array.Exists(usedQuestions, string.IsNullOrWhiteSpace) ||
                (questionHistory != null && Array.Exists(questionHistory, row => row == null ||
                    !TryNamedValue<BoardChapter>(row.board, out _) || string.IsNullOrWhiteSpace(row.questionId) ||
                    string.IsNullOrWhiteSpace(row.contentKey))))
                return false;

            var skills = AdvancedSkills.For(hero);
            if (firstAdvancedSkill != 0 && (heroLevel < 2 ||
                firstAdvancedSkill != (int)skills.First && firstAdvancedSkill != (int)skills.Second) ||
                spiritGift != 0 && (heroLevel < 5 || !Enum.IsDefined(typeof(SpiritGift), spiritGift)))
                return false;

            if (!string.IsNullOrEmpty(lastConsumedTreasure) && TryNamedValue(lastConsumedTreasure, out Treasure last))
                items.LastConsumed = last;
            foreach (var stack in inventory)
            {
                if (stack == null || !TryNamedValue(stack.item, out Treasure item) ||
                    !items.TryRestoreStack(item, stack.count, stack.backpack))
                    return false;
            }
            if (TryNamedValue(activeTent, out Treasure tent))
                items.SelectTent(tent);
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

        internal void UpdateQuestionHistory(string id, BoardChapter chapter, HeroOccupation hero, QuestionHistoryRecord[] records)
        {
            if (!Guid.TryParseExact(id, "N", out _))
                throw new ArgumentException("Invalid campaign save ID.", nameof(id));
            string path = Path.Combine(directory, id + ".json");
            if (!File.Exists(path)) throw new IOException("Campaign checkpoint is missing.");
            var checkpoint = JsonUtility.FromJson<CampaignCheckpoint>(File.ReadAllText(path));
            if (checkpoint == null || checkpoint.id != id || checkpoint.chapter != chapter.ToString() ||
                checkpoint.occupation != hero.ToString())
                throw new IOException("Question history does not match the campaign checkpoint.");
            checkpoint.questionHistory = records;
            checkpoint.defeatHistoryTracked = true;
            if (!checkpoint.UpgradeVersion()) throw new InvalidDataException("Unsupported or invalid campaign checkpoint.");
            Write(checkpoint);
        }

        internal void UpdateEquipmentLoadout(string id, BoardChapter chapter, EquipmentLoadout loadout)
        {
            if (!Guid.TryParseExact(id, "N", out _)) return;
            string path = Path.Combine(directory, id + ".json");
            if (!File.Exists(path)) return;
            var checkpoint = JsonUtility.FromJson<CampaignCheckpoint>(File.ReadAllText(path));
            if (checkpoint == null || checkpoint.id != id || checkpoint.chapter != chapter.ToString()) return;
            checkpoint.knightLoadout = loadout;
            Write(checkpoint);
        }

        internal void UpdatePrayer(string id, BoardChapter chapter, PrayerProgress progress)
        {
            if (!Guid.TryParseExact(id, "N", out _)) return;
            string path = Path.Combine(directory, id + ".json");
            if (!File.Exists(path)) return;
            var checkpoint = JsonUtility.FromJson<CampaignCheckpoint>(File.ReadAllText(path));
            if (checkpoint == null || checkpoint.id != id || checkpoint.chapter != chapter.ToString()) return;
            checkpoint.prayer = progress;
            Write(checkpoint);
        }

        internal void UpdateJosephDialogue(string id, JosephDialogueProgress progress)
        {
            if (!Guid.TryParseExact(id, "N", out _))
                throw new ArgumentException("Invalid campaign save ID.", nameof(id));
            string path = Path.Combine(directory, id + ".json");
            if (!File.Exists(path))
                return;
            var checkpoint = JsonUtility.FromJson<CampaignCheckpoint>(File.ReadAllText(path));
            if (checkpoint == null || checkpoint.id != id || checkpoint.chapter != nameof(BoardChapter.Joseph))
                return;
            checkpoint.josephDialogue = progress;
            if (!checkpoint.UpgradeVersion()) throw new InvalidDataException("Unsupported or invalid campaign checkpoint.");
            Write(checkpoint);
        }
    }
}
