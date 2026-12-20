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
        private Button parcelButton, weaponSlot, armorSlot;
        private readonly string[] characterTabNames = { "Stats", "Abilities", "Equipment", "Status Effects", "Pouch" };
        private readonly Button[] characterTabs = new Button[5];
        private readonly float[] characterScrollPositions = { 1f, 1f, 1f, 1f, 1f };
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
            var panel = AddPanel("Character window", overlay, Vector2.one * .5f, Vector2.one * .5f);
            panel.sizeDelta = new Vector2(768f, 478f);
            var backing = panel.GetComponent<Image>();
            backing.sprite = null;
            backing.type = Image.Type.Simple;
            backing.color = new Color32(31, 24, 20, 255);
            RpgUi.Frame(panel, RpgUi.Gold);
            characterWindow = panel.gameObject;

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

            for (int i = 0; i < characterTabs.Length; i++)
            {
                int tab = i;
                float left = .037f + .187f * i;
                characterTabs[i] = AddButton(characterTabNames[i], panel, left, left + .178f, () => SelectCharacterTab(tab), .635f, .719f);
            }

            weaponSlot = AddButton("Weapon",panel,.037f,.32f,()=> EquipParcel(true),.475f,.615f);
            armorSlot = AddButton("Armor",panel,.33f,.61f,()=> EquipParcel(false),.475f,.615f);
            parcelButton = AddButton("Carried",panel,.62f,.963f,()=> EquipParcel(gear.Storage.parcel.weapon),.475f,.615f);
            var drag = parcelButton.gameObject.AddComponent<ParcelDrag>();
            drag.Weapon = weaponSlot;
            drag.Armor = armorSlot;
            drag.Equip = EquipParcel;

            var frame = AddPanel("Character detail area", panel, new Vector2(.037f, .142f), new Vector2(.963f, .62f));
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
            characterDetails.fontSize = 17f;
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

            characterBack = AddButton("Back to menu", panel, .036f, .31f, CloseCharacterWindow, .042f, .117f);
            for (int i = 0; i < equipmentButtons.Length; i++)
            {
                int slot = i;
                float left = .325f + .215f * i;
                equipmentButtons[i] = AddButton("Equip", panel, left, left + .205f,
                    () => SwapEquipment(slot), .042f, .117f);
            }
            var hint = DockText("Character keyboard help", panel, .36f, .052f, .963f, .108f, 13, RpgUi.Muted);
            hint.alignment = TextAlignmentOptions.MidlineRight;
            hint.text = "Esc  Back";
            for (int i = 0; i < characterTabs.Length; i++)
                SetExitNavigation(characterTabs[i], characterBack, scrollbar,
                    characterTabs[(i + characterTabs.Length - 1) % characterTabs.Length], characterTabs[(i + 1) % characterTabs.Length]);
            SetExitNavigation(scrollbar, null, null, characterBack, null);
            SetExitNavigation(characterBack, characterTabs[0], characterTabs[0], null, scrollbar);
            characterWindow.SetActive(false);
        }

        private bool CanEquipParcel => battle == null && !moving && !betweenBoards &&
            gear.Storage.carrying && (boardPanel.activeSelf || pouchPanel.activeSelf || visitingSanctuary);

        private void EquipParcel(bool weapon)
        {
            if (!CanEquipParcel || gear.Storage.parcel.weapon != weapon) return;
            gear = gear.SwapParcel();
            boardActors?.SetOccupation(occupation, EquippedCombatClip);
            RefreshCharacter();
            if (visitingSanctuary && sanctuary.activeSelf) RefreshSanctuary();
        }

        private void InspectItemsTab(int tab)
        {
            if (PouchCovered || arranging) return;
            openedFromItems = true;
            characterTab = tab;
            OpenExitMenu();
            OpenCharacterWindow();
        }

        private void OpenCharacterWindow()
        {
            if (!MenuIsOpen || !menuOptions.activeSelf || run == null)
                return;
            menuOptions.SetActive(false);
            characterWindow.SetActive(true);
            RefreshCharacter();
            EventSystem.current?.SetSelectedGameObject(characterTabs[characterTab].gameObject);
        }

        private void CloseCharacterWindow()
        {
            if (!CharacterIsOpen)
                return;
            characterScrollPositions[characterTab] = Mathf.Clamp01(characterScroll.verticalNormalizedPosition);
            characterWindow.SetActive(false);
            menuOptions.SetActive(true);
            if (openedFromItems)
            {
                openedFromItems = false;
                CloseExitMenu();
                ShowPouch();
                return;
            }
            EventSystem.current?.SetSelectedGameObject(characterButton.gameObject);
        }

        private void SelectCharacterTab(int tab)
        {
            if (tab == 4)
            {
                bool fromItems = openedFromItems;
                CloseCharacterWindow();
                if (!fromItems) { CloseExitMenu(); ShowPouch(); }
                return;
            }
            if (tab == characterTab)
                return;
            characterScrollPositions[characterTab] = Mathf.Clamp01(characterScroll.verticalNormalizedPosition);
            characterTab = tab;
            EventSystem.current?.SetSelectedGameObject(characterTabs[tab].gameObject);
            RefreshCharacter();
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
            characterTabs[4].interactable = openedFromItems || pouchPanel.activeSelf && !ItemRollInProgress &&
                !statusPicker.activeSelf && !boardEffectPrompt.activeSelf ||
                (battle == null ? boardPouchButton && boardPouchButton.isActiveAndEnabled && boardPanel.activeInHierarchy :
                 trivia == null && pouchButton && pouchButton.isActiveAndEnabled && pouchButton.interactable);
            characterBack.GetComponentInChildren<TMP_Text>().text = openedFromItems ? "Back to Items" : "Back to menu";
            bool equipment = characterTab == 2;
            bool equipping = equipment && battle == null && EquipmentLoadout.Supports(occupation);
            var frame = (RectTransform)characterScroll.transform;
            frame.anchorMax = new Vector2(.963f, equipment ? .463f : .62f);
            foreach (var b in new[] { weaponSlot, armorSlot, parcelButton }) b.gameObject.SetActive(equipment);
            if (equipment)
            {
                var parcel = gear.Storage.parcel;
                weaponSlot.GetComponentInChildren<TMP_Text>().text = gear.Worn(true).Label(occupation);
                armorSlot.GetComponentInChildren<TMP_Text>().text = gear.Worn(false).Label(occupation) + $"  {gear.Worn(false).HP} HP";
                parcelButton.GetComponentInChildren<TMP_Text>().text = gear.Storage.carrying ?
                    (CanEquipParcel ? "Equip " : "Carried ") + parcel.Label(occupation) : "No carried gear";
                parcelButton.interactable = CanEquipParcel;
                weaponSlot.interactable = CanEquipParcel && parcel.weapon;
                armorSlot.interactable = CanEquipParcel && !parcel.weapon;
            }
            SetExitNavigation(characterTabs[2], characterBack, equipment && CanEquipParcel ? parcelButton : characterScroll.verticalScrollbar, characterTabs[1], characterTabs[3]);
            SetExitNavigation(parcelButton, characterTabs[2], characterBack, gear.Storage.parcel.weapon ? weaponSlot : armorSlot, characterBack);
            int slotCount = occupation == HeroOccupation.FutureWarrior ? 3 : 2;
            characterWindow.transform.Find("Character keyboard help").gameObject.SetActive(!equipping);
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
                SetExitNavigation(equipmentButtons[i], characterTabs[2], characterTabs[2],
                    i == 0 ? characterBack : equipmentButtons[i-1], i == slotCount - 1 ? characterBack : equipmentButtons[i+1]);
            }
            SetExitNavigation(characterBack, characterTabs[0], characterTabs[0],
                equipping ? equipmentButtons[slotCount - 1] : null, equipping ? equipmentButtons[0] : characterScroll.verticalScrollbar);
            characterPortrait.texture = equipping
                ? PrototypeArt.ReadTexture(EquippedCombatClip + "Guard_00")
                : boardHeroPortrait.texture;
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
            for (int i = 0; i < characterTabs.Length; i++)
                RpgUi.StyleButton(characterTabs[i], primary: i == characterTab);

            characterDetails.text = characterTab switch
            {
                1 => CharacterAbilities(),
                2 => CharacterEquipment(),
                3 => CharacterStatuses(),
                _ => CharacterStats()
            };
            Canvas.ForceUpdateCanvases();
            float width = Mathf.Max(1f, characterScroll.viewport.rect.width);
            characterContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,
                Mathf.Max(characterScroll.viewport.rect.height, characterDetails.GetPreferredValues(characterDetails.text, width, 0f).y + 14f));
            characterScroll.StopMovement();
            characterScroll.verticalNormalizedPosition = characterScrollPositions[characterTab];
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
            if (occupation is HeroOccupation.ProdigalSon or HeroOccupation.FutureWarrior) boardActors?.SetOccupation(occupation, EquippedCombatClip);
            if (chapterEntry != null) chapterEntry.Gear = chapterEntry.Gear.WithLoadout(loadout);
            try { SaveStore.UpdateEquipmentLoadout(saveId, chapter, loadout); }
            catch (System.Exception ex) when (ex is System.IO.IOException or System.UnauthorizedAccessException)
            { Debug.LogWarning("Could not save equipment selection: " + ex.Message); }
            RefreshCharacter();
        }

        private string CharacterEquipment()
        {
            var text = new StringBuilder();
            if (battle != null) text.AppendLine("Equipment locked in battle.");
            else if (gear.Storage.carrying)
            {
                var piece = gear.Storage.parcel;
                text.AppendLine($"Drag carried gear to its slot or select Equip. Rank change {piece.rank - gear.Worn(piece.weapon).rank:+0;-0;0}." +
                    (piece.weapon ? "" : $" Carried armor {piece.HP}/{piece.MaxHP} HP."));
            }
            if (EquipmentLoadout.Supports(occupation) && battle == null)
                text.AppendLine("Bottom buttons change appearance only.");
            CharacterRow(text, $"{HeroOccupations.WeaponName(occupation)} +{gear.Weapon}",
                gear.Weapon > 0 ? $"+{gear.Weapon} damage when the weapon upgrade triggers." : "Base weapon.");
            CharacterRow(text, "Armor HP", $"{gear.Worn(false).HP}/{gear.Worn(false).MaxHP} ({(gear.Storage.chestResistance == ChestResistance.None ? "Normal" : gear.Storage.chestResistance.ToString())})");
            CharacterRow(text, gear.Worn(false).Label(occupation),
                gear.Storage.chestResistance == ChestResistance.None ? "Absorbs 1 damage while Armor HP remains." :
                    $"Absorbs up to 2 {gear.Storage.chestResistance} damage or 1 physical damage.");
            if (occupation == HeroOccupation.FutureWarrior)
                CharacterRow(text, "Shield", $"Shield of Faith · {HeroOccupations.Defense(occupation, run.HeroLevel).Description}.");
            CharacterRow(text, "Pouch", $"Normal items {treasures.ItemCount}/{treasures.ItemCapacity} · Treasures {treasures.TreasureCount}/{treasures.TreasureCapacity}");
            foreach (var item in TreasureInventory.Pool)
                if ((TreasureInventory.IsTreasure(item) || treasures.InBackpack(item)) && treasures.Count(item) > 0)
                    CharacterRow(text, $"{TreasureInventory.Name(item)} ×{treasures.Count(item)}{(treasures.InBackpack(item) ? " (backpack)" : "")}", TreasureInventory.Label(item).Split('·', 2)[1].Trim());
            return text.ToString();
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
