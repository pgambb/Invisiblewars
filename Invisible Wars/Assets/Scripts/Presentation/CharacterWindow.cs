using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private bool openedFromItems;
        private RectTransform characterSheet;
        private readonly Button[] characterTabs = new Button[3];
        private float characterScrollPosition = 1;
        private GameObject characterWindow;
        private readonly Button[] equipmentButtons = new Button[3];
        private Button characterButton, characterBack;
        private RawImage characterPortrait;
        private TMP_Text characterIdentity, characterHealth, characterFaith, characterProgress, characterDetails;
        private ScrollRect characterScroll;
        private RectTransform characterContent;
        private int characterTab;

        private bool CharacterIsOpen => characterWindow != null && characterWindow.activeSelf;

        private void CreateCharacterWindow(RectTransform overlay)
        {
            var shell = AddPanel("Character window", overlay, Vector2.zero, Vector2.one);
            characterWindow = shell.gameObject;
            shell.GetComponent<Image>().color = new Color32(36,25,17,255);
            RpgUi.Frame(shell,RpgUi.Gold);
            characterTabs[0] = AddButton("Character",shell,.05f,.245f,()=>SelectCharacterTab(0),.897f,.975f);
            characterTabs[1] = AddButton("Pouch",shell,.26f,.455f,()=>SelectCharacterTab(1),.897f,.975f);
            characterTabs[2] = AddButton("Equipment",shell,.47f,.695f,()=>SelectCharacterTab(2),.897f,.975f);
            characterBack = AddButton("Close",shell,.84f,.967f,CloseCharacterWindow,.897f,.975f);
            var panel = characterSheet = AddPanel("Character summary",shell,Vector2.zero,new Vector2(1,.873f));
            panel.GetComponent<Image>().color = Color.clear;
            CreateEquipment(shell);

            var portraitFrame = AddPanel("Character portrait frame", panel, new Vector2(.037f, .745f), new Vector2(.169f, .959f));
            portraitFrame.GetComponent<Image>().color = RpgUi.Deep;
            RpgUi.Frame(portraitFrame, RpgUi.Gold);
            characterPortrait = new GameObject("Character portrait", typeof(RectTransform), typeof(RawImage), typeof(AspectRatioFitter))
                .GetComponent<RawImage>();
            characterPortrait.transform.SetParent(portraitFrame, false);
            characterPortrait.raycastTarget = false;
            RpgUi.Place(characterPortrait.rectTransform, .08f, .06f, .92f, .94f);
            characterPortrait.GetComponent<AspectRatioFitter>().aspectMode = AspectRatioFitter.AspectMode.FitInParent;

            characterIdentity = DockText("Character identity", panel, .195f, .874f, .95f, .966f, 28, RpgUi.Gold);
            characterIdentity.fontStyle = FontStyles.Bold;
            characterHealth = DockText("Character health", panel, .196f, .813f, .56f, .875f, 17, new Color32(239, 158, 157, 255));
            characterFaith = DockText("Character faith", panel, .566f, .813f, .96f, .875f, 17, new Color32(150, 214, 201, 255));
            characterProgress = DockText("Character score progress", panel, .196f, .748f, .96f, .811f, 16, RpgUi.Ivory);

            var appearance = DockText("Cosmetic changes",panel,.037f,.636f,.965f,.716f,17,RpgUi.Gold);
            appearance.text = "Appearance only";

            var frame = AddPanel("Character detail area", panel, new Vector2(.037f, .041f), new Vector2(.963f, .62f));
            frame.GetComponent<Image>().color = new Color32(26, 21, 17, 224);
            RpgUi.Frame(frame, new Color32(147, 108, 60, 180));
            characterScroll = frame.gameObject.AddComponent<ScrollRect>();
            characterScroll.horizontal = false;
            characterScroll.movementType = ScrollRect.MovementType.Clamped;
            characterScroll.scrollSensitivity = 29f;

            var viewport = AddPanel("Character viewport", frame, new Vector2(.025f, .034f), new Vector2(.948f, .966f));
            viewport.GetComponent<Image>().color = Color.clear;
            viewport.gameObject.AddComponent<RectMask2D>();
            characterScroll.viewport = viewport;

            characterContent = new GameObject("Character scroll content", typeof(RectTransform)).GetComponent<RectTransform>();
            characterContent.SetParent(viewport, false);
            characterContent.anchorMin = new Vector2(0, 1);
            characterContent.anchorMax = Vector2.one;
            characterContent.pivot = new Vector2(.5f, 1);
            characterContent.anchoredPosition = Vector2.zero;
            characterContent.sizeDelta = Vector2.zero;
            characterScroll.content = characterContent;
            characterDetails = AddText("Character details", characterContent, Vector2.zero, Vector2.one);
            characterDetails.alignment = TextAlignmentOptions.TopLeft;
            characterDetails.enableAutoSizing = false;
            characterDetails.fontSize = 21f;
            characterDetails.lineSpacing = 5f;
            characterDetails.raycastTarget = false;

            var bar = AddPanel("Character scrollbar", frame, new Vector2(.956f, .035f), new Vector2(.982f, .965f));
            bar.GetComponent<Image>().color = RpgUi.Deep;
            var scrollbar = bar.gameObject.AddComponent<Scrollbar>();
            scrollbar.direction = Scrollbar.Direction.BottomToTop;
            var handle = AddPanel("Scroll handle", bar, new Vector2(.18f, 0), new Vector2(.82f, 1));
            RpgUi.Skin(handle.GetComponent<Image>(), RpgUi.Gold);
            scrollbar.handleRect = handle;
            scrollbar.targetGraphic = handle.GetComponent<Image>();
            characterScroll.verticalScrollbar = scrollbar;

            for (int i = 0; i < equipmentButtons.Length; i++)
            {
                int slot = i;
                float left = .32f + .215f * i;
                equipmentButtons[i] = AddButton("Appearance", panel, left, left + .205f,
                    () => SwapEquipment(slot), .64f, .712f);
            }
            characterWindow.SetActive(false);
        }

        private void InspectItemsTab(int tab)
        {
            if (PouchCovered || arranging) return;
            openedFromItems = true;
            pouchWindow.gameObject.SetActive(false);
            characterWindow.transform.SetParent(pouchPanel.transform,false);
            DisplaySheet(tab);
        }

        private void OpenCharacterWindow()
        {
            if (!MenuIsOpen || !menuOptions.activeSelf || run == null) return;
            if (pouchPanel && pouchPanel.activeSelf && !ItemRollInProgress && !statusPicker.activeSelf && !boardEffectPrompt.activeSelf)
            {
                CloseExitMenu();
                arranging=false;
                swapSource=null;
                InspectItemsTab(0);
                return;
            }
            openedFromItems = false;
            menuOptions.SetActive(false);
            characterWindow.transform.SetParent(exitMenu.transform,false);
            DisplaySheet(0);
        }

        private void DisplaySheet(int tab)
        {
            characterTab = tab;
            characterWindow.SetActive(true);
            RefreshCharacter();
            EventSystem.current?.SetSelectedGameObject(characterTabs[tab].gameObject);
        }

        private void CloseCharacterWindow()
        {
            if (!CharacterIsOpen) return;
            HideSheet();
            if (openedFromItems) ClosePouch();
            else CloseExitMenu();
            openedFromItems=false;
        }

        private void HideSheet()
        {
            if (characterTab == 0) characterScrollPosition = Mathf.Clamp01(characterScroll.verticalNormalizedPosition);
            CancelGearDrag();
            characterWindow.SetActive(false);
            if (pouchWindow) pouchWindow.gameObject.SetActive(true);
            if (!openedFromItems) menuOptions.SetActive(true);
        }

        private void SelectCharacterTab(int tab)
        {
            if (tab == 1)
            {
                if (!characterTabs[1].interactable) return;
                HideSheet();
                if (!openedFromItems) CloseExitMenu();
                openedFromItems=false;
                ShowPouch();
                return;
            }
            if (characterTab == 0) characterScrollPosition = Mathf.Clamp01(characterScroll.verticalNormalizedPosition);
            CancelGearDrag();
            DisplaySheet(tab);
        }

        private int InspectedFaith => battle?.Faith ?? warriorFaith;
        private int InspectedMaxFaith => battle?.MaxFaith ?? BoardMaxFaith;
        private int InspectedHealth => battle?.WarriorHealth ?? warriorHealth;
        private int InspectedMaxHealth => battle?.HeroMaxHealth ?? HeroMaxHealth;

        private string EquippedCombatClip => gear.Loadout.Clip(gear.Weapon, gear.Armor, occupation, treasures?.HasBackpack == true);

        private void RefreshCharacter()
        {
            int level = run.HeroLevel;
            bool archaeologist = occupation == HeroOccupation.Archaeologist;
            characterTabs[1].interactable = openedFromItems || pouchPanel && pouchPanel.activeSelf && !ItemRollInProgress &&
                !statusPicker.activeSelf && !boardEffectPrompt.activeSelf ||
                (battle == null ? boardPouchButton && boardPouchButton.isActiveAndEnabled && boardPanel.activeInHierarchy :
                 trivia == null && pouchButton && pouchButton.isActiveAndEnabled && pouchButton.interactable);
            bool equipment = characterTab == 2;
            var shell = (RectTransform)characterWindow.transform;
            float inset = equipment ? .068f : .21f;
            shell.anchorMin = new Vector2(inset,.107f);
            shell.anchorMax = Vector2.one-shell.anchorMin;
            shell.offsetMin=shell.offsetMax=Vector2.zero;
            characterSheet.gameObject.SetActive(!equipment);
            gearPage.gameObject.SetActive(equipment);
            for (int i=0;i<3;i++)
            {
                RpgUi.StyleButton(characterTabs[i], primary:i==characterTab);
                characterTabs[i].GetComponentInChildren<TMP_Text>().fontSizeMax=30;
            }
            characterBack.GetComponentInChildren<TMP_Text>().fontSizeMax=28;
            if (equipment) { RefreshGear(); return; }
            bool equipping = battle == null && EquipmentLoadout.Supports(occupation);
            int slotCount = occupation == HeroOccupation.FutureWarrior ? 3 : 2;
            for (int i = 0; i < equipmentButtons.Length; i++)
            {
                equipmentButtons[i].gameObject.SetActive(equipping && i < slotCount);
                if (!equipping || i >= slotCount) continue;
                string piece = i switch
                {
                    0 when occupation == HeroOccupation.BibleScholar => gear.Loadout.Tempered(gear.Weapon) ? "Banded staff" : "Oak staff",
                    1 when occupation == HeroOccupation.BibleScholar => gear.Loadout.Bronze(gear.Armor) ? "Sage mantle" : "Scholar's robe",
                    0 when occupation == HeroOccupation.ProdigalSon => gear.Loadout.Tempered(gear.Weapon) ? "Hide bracers" : "Linen wraps",
                    1 when occupation == HeroOccupation.ProdigalSon => gear.Loadout.Bronze(gear.Armor) ? "Reinforced cloak" : "Patched cloak",
                    0 when occupation == HeroOccupation.Minister => gear.Loadout.Tempered(gear.Weapon) ? "Gilt Bible" : "Leather Bible",
                    1 when occupation == HeroOccupation.Minister => gear.Loadout.Bronze(gear.Armor) ? "Ivory vestment" : "Travel robe",
                    0 when archaeologist => gear.Loadout.Tempered(gear.Weapon) ? "Copper braid" : "Field whip",
                    1 when archaeologist => gear.Loadout.Bronze(gear.Armor) ? "Padded vest" : "Field gear",
                    0 => gear.Loadout.Tempered(gear.Weapon) ? "Tempered sword" : "Forged sword",
                    1 => gear.Loadout.Bronze(gear.Armor) ? "Bronze cuirass" : "Field plate",
                    _ => gear.Loadout.roundShield ? "Round shield" : "Kite shield"
                };
                equipmentButtons[i].GetComponentInChildren<TMP_Text>().text = piece;
            }
            characterPortrait.texture = PrototypeArt.ReadTexture(EquippedCombatClip + "Guard_00") ?? boardHeroPortrait.texture;
            if (characterPortrait.texture != null)
                characterPortrait.GetComponent<AspectRatioFitter>().aspectRatio =
                    (float)characterPortrait.texture.width / characterPortrait.texture.height;
            characterIdentity.text = $"{HeroOccupations.Name(occupation)} · Level {level}";
            int temporary = battle?.TemporaryHealth ?? pendingTrialHealth;
            characterHealth.text = $"HP  {InspectedHealth} / {InspectedMaxHealth}" +
                (temporary > 0 ? $"   +{temporary} temporary" : "");
            characterFaith.text = $"Faith  {InspectedFaith} / {InspectedMaxFaith}";
            int next = HeroOccupations.ScoreForLevel(level + 1);
            characterProgress.text = next > 0
                ? $"Score  {run.Score:N0} / {next:N0}   ·   {next - run.Score:N0} to level {level + 1}"
                : $"Score  {run.Score:N0}   ·   Maximum level in this build";
            characterDetails.text = "<b>Stats</b>\n" + CharacterStats() + "\n<b>Abilities and passives</b>\n" +
                CharacterAbilities() + "\n<b>Status effects</b>\n" + CharacterStatuses();
            Canvas.ForceUpdateCanvases();
            float width = Mathf.Max(1f, characterScroll.viewport.rect.width);
            characterContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,
                Mathf.Max(characterScroll.viewport.rect.height, characterDetails.GetPreferredValues(characterDetails.text, width, 0f).y + 14f));
            characterScroll.StopMovement();
            characterScroll.verticalNormalizedPosition = characterScrollPosition;
        }

        private static void CharacterRow(StringBuilder text, string title, string detail)
        {
            if (text.Length > 0) text.AppendLine();
            text.Append("<b><color=#E7BF7A>").Append(title).AppendLine("</color></b>");
            text.AppendLine(detail);
        }

        private string CharacterStats()
        {
            var text = new StringBuilder();
            int level = run.HeroLevel;
            int baseFaith = HeroOccupations.MaxFaith(occupation, level) + leadershipVictories.Count;
            int reserved = Mathf.Max(0, baseFaith + faithBlessing - InspectedMaxFaith);
            CharacterRow(text, "Health & Faith", $"Health {InspectedHealth}/{InspectedMaxHealth}" +
                (hipInjury ? " · Hip injury: −2 maximum HP" : "") +
                $"\nFaith {InspectedFaith}/{InspectedMaxFaith} · Base capacity {baseFaith}" +
                (faithBlessing > 0 ? $" · Blessing +{faithBlessing}" : "") +
                (reserved > 0 ? $" · Reserved {reserved}" : ""));
            var tiers = new List<string>();
            for (int i = 0; i <= (int)QuestionDifficulty.VeryHard; i++)
            {
                var tier = (QuestionDifficulty)i;
                int damage = TriviaBattle.QuestionDamage(tier);
                tiers.Add($"{DifficultyName(tier)} {damage} HP / +{TriviaBattle.FaithReward(tier)} Faith");
            }
            CharacterRow(text, "Question tiers", string.Join("    ·    ", tiers.GetRange(0, 2)) + "\n" + string.Join("    ·    ", tiers.GetRange(2, 2)) +
                "\nA correct answer deals damage and earns the listed Faith. A miss or timeout starts from the same damage tier before Fear or defenses.");
            double baseTime = mosesQuiz switch
            {
                TriviaBattle.JourneyQuiz.Volley => 10, TriviaBattle.JourneyQuiz.Crossing => 12,
                TriviaBattle.JourneyQuiz.Shore => 15, _ => TriviaAttempt.TimeLimitSeconds
            };
            double timer = trivia != null && !trivia.IsFinished ? questionTime :
                baseTime - (battle?.TimerPenalty ?? 0) + (battle?.BonusTreasureSeconds ?? 0) -
                (battle != null && !InMosesQuiz && !battle.IsAngelTrial && firstBattleQuestion && boardEffects.Bane == BoardBane.Ashfall ? 2 : 0);
            string clock = trivia != null && !trivia.IsFinished ? $" · {trivia.SecondsRemaining(AnswerClock):0.0}s remaining" : "";
            CharacterRow(text, "Question timer", $"Base {baseTime:0}s · Effective {timer:0.#}s{clock}");
            if (gear.Weapon + gear.Armor > 0)
                CharacterRow(text, "Gear activation", $"{TriviaBattle.UpgradeChance(level, InspectedFaith)}% at current Faith. " +
                    "An upgraded weapon can deal extra damage. Armor absorbs damage while it has durability.");
            CharacterRow(text, "Run Summary", $"{ChapterDisplayName(chapter)} · World Fear {run.Fear} · Silver {campaignLoot.Silver}\n" +
                $"Combat loot chance {campaignLoot.FightChance}% · Field search base with vouchers {campaignLoot.SearchChance}%");
            return text.ToString();
        }

        private string CharacterAbilities()
        {
            var text = new StringBuilder();
            int level = run.HeroLevel;
            CharacterRow(text, "Standard attack · 0 Faith", "Choose a difficulty and answer the question. A hit deals the tier’s base damage.");
            int stoneChance = AdvancedSkills.FieldstoneChance(occupation, firstAdvancedSkill, level);
            if (stoneChance > 0)
                CharacterRow(text, "Eye for Stone", $"Each Search has a {stoneChance}% chance to find a Fieldstone. Carry up to five.");
            var advanced = AdvancedSkills.For(occupation);
            foreach (var skill in new[] { advanced.First, advanced.Second })
            {
                int learned = AdvancedSkills.LearnedAt(occupation, firstAdvancedSkill, skill, level);
                string access = learned > 0 ? $"Learned at level {learned}"
                    : firstAdvancedSkill == AdvancedSkill.None ? "Choose one at level 2" : "Unlocks at level 4";
                CharacterRow(text, $"{AdvancedSkills.Name(skill)} · {access}", AdvancedSkills.Description(skill));
            }
            if (spiritGift != SpiritGift.None)
                CharacterRow(text, $"{SpiritGifts.Name(spiritGift)} · {SpiritGifts.Cost(spiritGift)} Faith", SpiritGifts.Description(spiritGift));
            for (int slot = 1; slot <= HeroOccupations.ActionCount(occupation, level); slot++)
            {
                var ability = HeroOccupations.Action(occupation, slot, level);
                AddAbility(text, ability, "Combat action", battle == null ? "Available in combat" :
                    battle.CanAffordAction(slot) && battle.Turn == BattleTurn.ChooseAction ? "Available" : AbilityRestriction(ability));
            }
            if (occupation is HeroOccupation.FutureWarrior or HeroOccupation.BibleScholar)
            {
                var defense = HeroOccupations.Defense(occupation, level);
                AddAbility(text, defense, "Reaction", battle?.CanDefend == true ? "Available" : InspectedFaith < defense.Cost
                    ? $"Requires {defense.Cost} Faith" : "Offered when a hit can be blocked",
                    occupation == HeroOccupation.FutureWarrior ? "Base chances: Easy 100% · Medium 70% · Hard 55% · Very Hard 35%" : null);
            }
            switch (occupation)
            {
                case HeroOccupation.FutureWarrior:
                    if (level >= 6) CharacterRow(text, "Double Strike", "35% base readiness per question. After a hit, spend 8 Faith to strike again.");
                    else AddSustained(CombatTechnique.DoubleStrike, level >= 2, battle?.DoubleStrikeActive == true,
                        "Reserves 8 maximum Faith until the strike triggers or combat ends. Unlocks at level 2.");
                    break;
                case HeroOccupation.Archaeologist:
                    if (level >= 6) CharacterRow(text, "Expose Weakness II", "35% base readiness. Spend 5 Faith for +4 damage through guard.");
                    AddSustained(CombatTechnique.Fieldcraft, true, battle?.FieldcraftActive == true,
                        "Reserves 3 maximum Faith. Can be switched off.");
                    AddSustained(CombatTechnique.ImprovedFieldcraft, level >= 4, battle?.FieldcraftImproved == true,
                        "Requires active Fieldcraft and reserves 6 more maximum Faith. Unlocks at level 4.");
                    break;
                case HeroOccupation.Minister:
                    if (level >= 6) CharacterRow(text, "Resurrection", $"Once per encounter. Current chance {treasures.ResurrectionChance(spiritGift)}%. Rise at full HP, lose all carried items and Faith.");
                    AddSustained(CombatTechnique.DivineIntervention, true, battle?.InterventionActive == true,
                        "Reserves 4 maximum Faith. Once per encounter.");
                    break;
            }
            if (occupation == HeroOccupation.BibleScholar && level >= 6)
                CharacterRow(text, "Dodge and backpack", "23% dodge. When defense is unavailable, sacrifice a random backpack item to avoid the hit.");
            if (occupation == HeroOccupation.ProdigalSon)
            {
                CharacterRow(text, "Call for Aid (passive)", $"Call chance {battle?.CallChance ?? TriviaBattle.BaseCallChance(level)}%. Landed ordinary hits and failed Dodges can offer aid for 1 Faith. Correct Blocks with damage left add 5/10/20/30 percentage points from Easy to Very Hard. Learned Press the Attack / Hold the Line orders appear in the relevant prompt for 2 Faith total. Braced Block is free; selected Shield Bearer costs 1 Faith and requires a correct answer. No passive hotbar activation.");
                CharacterRow(text, "Steadfast | Level 6", "Correct Medium, Hard and Very Hard answers add 2, 4 and 6 percentage points for this encounter, up to 55%.");
                return text.ToString();
            }
            var master = HeroOccupations.MasterAbility(occupation);
            bool boardSkill = occupation is HeroOccupation.FutureWarrior or HeroOccupation.Archaeologist;
            AddAbility(text, master, "Level 3 ability", level < 3 ? "Unlocks at level 3" :
                boardSkill && run.BoardAbilityUsed ? "Already used on this board" :
                battle?.CanUseMasterAbility(run) == true ? "Available" :
                battle == null && boardSkill && InspectedFaith >= master.Cost &&
                    (occupation != HeroOccupation.FutureWarrior || InspectedHealth < InspectedMaxHealth) ? "Available on the board" :
                battle == null && !boardSkill ? "Available in combat" : AbilityRestriction(master));
            return text.ToString();

            void AddSustained(CombatTechnique technique, bool unlocked, bool active, string detail)
            {
                var ability = HeroOccupations.SustainedAbility(technique);
                string state = !unlocked ? "Locked" : active ? "Active" :
                    battle == null ? "Available in combat" :
                    battle.CanActivateSustained(technique) ? "Available" : AbilityRestriction(ability);
                AddAbility(text, ability, "Sustained", state, detail);
            }
        }

        private string AbilityRestriction(HeroAbility ability) =>
            battle?.IsFaithAbilityLocked(ability.Name) == true ? "Locked by Fear" :
            InspectedFaith < ability.Cost ? $"Requires {ability.Cost} Faith" : "Unavailable in the current state";

        private static void AddAbility(StringBuilder text, HeroAbility ability, string kind, string state, string detail = null) =>
            CharacterRow(text, $"{ability.Name} · {ability.Cost} Faith",
                $"{kind} · {state}\n{ability.Description}" + (detail != null ? $"\n{detail}" : ""));

        private void SwapEquipment(int slot)
        {
            if (battle != null) return;
            var loadout = gear.Loadout;
            switch (slot)
            {
                case 0: loadout.sword = loadout.Tempered(gear.Weapon) ? 1 : 2; break;
                case 1: loadout.chest = loadout.Bronze(gear.Armor) ? 1 : 2; break;
                case 2: loadout.roundShield = !loadout.roundShield; break;
                default: return;
            }
            gear = gear.WithLoadout(loadout);
            boardActors?.SetOccupation(occupation, EquippedCombatClip);
            if (chapterEntry != null) chapterEntry.Gear = chapterEntry.Gear.WithLoadout(loadout);
            try { SaveStore.UpdateEquipmentLoadout(saveId, chapter, loadout); }
            catch (System.Exception ex) when (ex is System.IO.IOException or System.UnauthorizedAccessException)
            { Debug.LogWarning("Could not save equipment selection: " + ex.Message); }
            RefreshCharacter();
        }

        private string CharacterStatuses()
        {
            var text = new StringBuilder();
            if (boardEffects.Bane != BoardBane.None || boardEffects.Boon != BoardBoon.None)
                CharacterRow(text, boardEffects.Bane == BoardBane.None ? "Board boon" : "Environmental Fear",
                    ActiveBoardEffect + "\n" + (boardEffects.Bane == BoardBane.None ? "Active on this board until replaced or ended." :
                        "Persists until replaced by a boon, cleared by the Alabaster Box, or the board ends."));
            if (robeActive)
                CharacterRow(text, "Jonathan’s Robe", "Reserves 6 maximum Faith. Prevents newly applied harmful statuses and can be switched off from the board.");
            if (boardEffects.Boon == BoardBoon.BuddingRod)
                CharacterRow(text, "Aaron’s Budding Rod", "Reserves 4 maximum Faith. Can be switched off from the board.");
            if (freezeNextPatrols) CharacterRow(text, "Gideon’s Fleece", "Patrols stay still on the next committed roll.");
            if (mosesArmed) CharacterRow(text, "Moses’ Rod", "Removes eligible enemies along the next roll.");
            if (jawboneArmed) CharacterRow(text, "Samson’s Jawbone", "The next roll stops at the first eligible enemy.");
            if (run.PitchMarked) CharacterRow(text, "Pitch Mark", "The next qualifying fire attack deals 1 extra HP. A status cure can remove the mark.");
            if (battle == null)
            {
                if (boardPoison) CharacterRow(text, "Poisoned", "Carries into the next encounter and adds 1 HP of damage on a miss.");
                if (pendingTrialHealth > 0)
                    CharacterRow(text, "Trial blessing", $"+{pendingTrialHealth} temporary HP in the next encounter.");
            }
            else
                foreach (var effect in battle.DescribeHeroEffects())
                    CharacterRow(text, effect.Name, effect.Detail);
            if (faithBlessing > 0) CharacterRow(text, "Faith blessing", $"+{faithBlessing} maximum Faith for the campaign.");
            if (hipInjury) CharacterRow(text, "Hip injury", "−2 maximum HP for the campaign.");
            return text.Length == 0 ? "No active status effects" : text.ToString();
        }
    }
}
