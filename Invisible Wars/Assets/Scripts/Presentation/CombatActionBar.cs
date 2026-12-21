using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private sealed class CombatSlot
        {
            public Button Button;
            public TMP_Text Label;
            public GameObject Chains;
            public Action Use;
            public string Details;
            public bool Glowing;
            public string Title,Reason;
            public HeroAbility Ability;
            public bool Gift;
            public bool Learned;
        }

        private readonly List<CombatSlot> combatSlots = new();
        private RectTransform combatBar;
        private int combatSlotCount;
        private readonly Dictionary<Button,string> tabletopHelp = new();
        private bool pointerTooltips;
        private Button combatPickerSource;

        private void CreateCombatBar(RectTransform panel)
        {
            combatBar = new GameObject("Combat abilities", typeof(RectTransform)).GetComponent<RectTransform>();
            combatBar.SetParent(panel, false);
            RpgUi.Place(combatBar, .025f, .035f, .765f, .35f);
        }

        private void AddCombatSlot()
        {
            var slot = new CombatSlot();
            slot.Button = AddButton("Ability", combatBar, 0f, 1f, () =>
            {
                if (!MenuIsOpen && !AdvancementOpen && !pouchPanel.activeSelf && trivia == null &&
                    slot.Button.gameObject.activeInHierarchy && skillsOpen)
                {
                    InspectCombatSlot(slot);
                }
            });
            slot.Label = slot.Button.GetComponentInChildren<TMP_Text>(true);
            slot.Chains = DifficultyLockArt.CreateOverlay(slot.Button.transform);
            slot.Chains.SetActive(false);
            combatSlots.Add(slot);
            if (nativeSkillList)
            {
                NativeButton(slot.Button, nativeSkillList, 64);
                slot.Button.transform.SetAsFirstSibling();
            }
        }

        private void RefreshCombatBar(bool choosingAction, bool choosingDifficulty)
        {
            combatSlotCount = 0;
            tabletopHelp.Clear();
            bool show = choosingAction || choosingDifficulty;
            combatBar.gameObject.SetActive(show);
            if (!show)
                return;

            int level = run.HeroLevel;
            int actions = HeroOccupations.ActionCount(occupation, HeroOccupations.MaxLevel);
            for (int index = 1; index <= actions; index++)
            {
                int slot = index;
                int unlock = (occupation, slot) switch
                {
                    (HeroOccupation.ProdigalSon, 1) => 2,
                    (HeroOccupation.ProdigalSon, 2) or (HeroOccupation.BibleScholar, 3) => 4,
                    _ => 1
                };
                var ability = HeroOccupations.Action(occupation, slot, Mathf.Max(level, unlock));
                bool react = choosingDifficulty && occupation == HeroOccupation.BibleScholar && slot == 2 && battle.CanReactWithRebuke;
                PutCombatAbility(ability, CombatIcons.Action(occupation, slot), react || choosingAction &&
                    level >= unlock && battle.CanAffordAction(slot), () => { if (react) ReactWithRebuke(); else CommitFaith(slot); }, unlock,
                    react ? "Ready" : battle.CommittedActionSlot == slot ? "Committed" : null,
                    battle.IsAngelTrial && occupation == HeroOccupation.Archaeologist && slot == 1 ? "Disabled during the angel trial." : null);
            }

            if (battle.Tabletop && battle.Playtest && !battle.EnemyAction && !battle.IsAngelTrial)
            {
                void AddPower(bool disrupt)
                {
                    var skill = disrupt ? battle.Disruption : battle.PowerStrike;
                    PutCombatAbility(skill, CombatIcons.Action(occupation, 1), choosingAction && battle.CanPowerStrike(disrupt), () =>
                    {
                        if (!battle.TryPowerStrike(disrupt)) return;
                        LogGenesis("power", skill.Name);
                        UpdateBattleVitals();
                        battlePanel.SetActive(false);
                        StartCoroutine(ChargeAttackAbility());
                    }, disrupt ? (battle.OffensivePath ? 5 : 10) : battle.PowerLevel, null,
                        disrupt ? "Requires personal Fear." : "+3 to hit only. Pay on commitment.");
                }
                AddPower(false);
                if (battle.LeadershipCombat) AddPower(true);
            }

            if (occupation == HeroOccupation.ProdigalSon && battle.LeadershipCombat && !battle.Tabletop)
            {
                var call = new HeroAbility("Call for Aid", 1,
                    $"Passive: {battle.CallChance}% chance after a landed ordinary attack or failed Dodge. Ask to spend 1 Faith. Shield up to {battle.AllyShield} on a failed Dodge. " +
                    $"On a standard hit, the ally adds {battle.AllyDamage} damage.");
                PutCombatAbility(call, "ward", !battle.Tabletop && battle.CanCallAid, () =>
                {
                    if (!battle.TryCallAid()) return;
                    ShowBattleTurn("A man of valour answers your call.");
                    battleStage.SignalForAid();
                }, 1, battle.AidCalled ? "Called" : battle.CanCallAid ? "Ready" : null, null);
            }
            if (occupation != HeroOccupation.ProdigalSon)
                PutCombatAbility(HeroOccupations.MasterAbility(occupation), CombatIcons.Mastery(occupation),
                choosingAction && battle.CanUseMasterAbility(run), UseBattleMasterAbility, 3,
                battle.CommittedActionSlot == 4 ? "Committed" : null,
                occupation is HeroOccupation.Archaeologist or HeroOccupation.FutureWarrior && run.BoardAbilityUsed
                    ? "Already used on this board." : null);

            switch (occupation)
            {
                case HeroOccupation.FutureWarrior:
                    if (level >= 6)
                        PutCombatAbility(new HeroAbility("Double Strike", 8, "Offer a second strike after a hit."), "double", false,
                            null, 6, battle.Readied ? "Ready" : null, null);
                    else PutSustained(CombatTechnique.DoubleStrike, "double", 2,
                        battle.DoubleStrikeActive ? "Armed" : null);
                    break;
                case HeroOccupation.Archaeologist:
                    if (level >= 6)
                        PutCombatAbility(new HeroAbility("Expose Weakness II", 5, "Add 4 damage and ignore enemy guard. Earth Rampart absorbs damage first."),
                            CombatIcons.Action(occupation, 2), choosingAction && battle.Readied && battle.CanAffordAction(2) && battle.Faith >= 5,
                            () => CommitAttack(2, true), 6, battle.Readied ? "Ready" : null, null);
                    PutSustained(CombatTechnique.Fieldcraft, "field", 1,
                        battle.FieldcraftActive ? "Active" : null, battle.FieldcraftActive);
                    PutSustained(CombatTechnique.ImprovedFieldcraft, "field-plus", 4,
                        battle.FieldcraftImproved ? "Active" : null, unavailable: !battle.FieldcraftActive ? "Activate Fieldcraft first." : null);
                    break;
                case HeroOccupation.Minister:
                    PutSustained(CombatTechnique.DivineIntervention, "intervene", 1,
                        battle.InterventionActive ? "Armed" : battle.InterventionUsed ? "Used" : null);
                    break;
            }

            if (!battle.IsAngelTrial)
            {
                var pair = AdvancedSkills.For(occupation);
                PutAdvanced(pair.First);
                PutAdvanced(pair.Second);
                if (spiritGift == SpiritGift.DiscerningSpirits && !battle.Knows(AdvancedSkill.ScanWeakness))
                    PutScan();
                if (spiritGift != SpiritGift.None)
                {
                    var gift = new HeroAbility(SpiritGifts.Name(spiritGift), SpiritGifts.Cost(spiritGift), SpiritGifts.Description(spiritGift));
                    PutCombatAbility(gift, "gift-" + (int)spiritGift, battle.CanUseGift,
                        spiritGift == SpiritGift.DiscerningSpirits ? OpenFearChoices :
                            () => FinishCombatSkill(battle.UseGift(Random.Range(1, 5))), 1, battle.GiftActiveCue,
                        spiritGift == SpiritGift.WordOfWisdom ? "Use its button beside the open question." :
                        spiritGift == SpiritGift.DiversKindsOfTongues && battle.ArmedSpecial == FearSpecial.None ? "Wait for the enemy to ready a capturable Fear move." :
                        spiritGift == SpiritGift.DiversKindsOfTongues ? $"Readied move: {FearSpecials.Name(battle.ArmedSpecial)}." : null,
                        canDismiss: battle.MiracleActive);
                }
            }

            if (!battle.Tabletop && battle.Journey == TriviaBattle.JourneyQuiz.None && !battle.IsAngelTrial)
                PutCombatAbility(new HeroAbility(battle.DefenseName, 0, $"{DefenseHelp()} Correct answers earn Faith after protection resolves. Enemy critical chance: {battle.GuardCriticalChance}% for +1 incoming damage. A miss takes the attack."),
                    "ward", battle.CanDefendQuestion, () => { if (battle.TryDefendQuestion()) ShowBattleTurn(); },
                    1, battle.Defending ? "Defending" : null, occupation == HeroOccupation.Minister && battle.Faith == 0 && !FearSpecials.IsDirect(battle.ArmedSpecial) ? "Requires 1 available Faith." : null, canDismiss: true);

            if (battle.HasExposure && battle.Knows(AdvancedSkill.Deliverance))
                PutCombatAbility(new HeroAbility("Deliverance",4,"Clear Cold and Pitch; shelter from the environment for two questions."),
                    "ward",battle.CanCleanseExposure,OpenDeliverancePicker,4,null,null);
            if (level >= 8 && battle.Journey == TriviaBattle.JourneyQuiz.None && !battle.IsAngelTrial &&
                (battle.HasExposure || TriviaBattle.IsField(battle.ArmedSpecial) || battle.Believing || battle.ShelterPoints > 0))
                PutCombatAbility(new HeroAbility(battle.WeatherDefense, battle.WeatherCost,
                    occupation == HeroOccupation.Minister ? "Reserve 8 maximum Faith for environmental protection. Toggle to release." :
                    $"Absorb {battle.WeatherCost} environmental pulses. Armor applies first."),
                    "ward", battle.CanWeatherDefense, () => FinishCombatSkill(battle.UseWeatherDefense()), 8,
                    battle.Believing ? "Active" : null, null, canDismiss:true);

            void PutSustained(CombatTechnique technique, string icon, int unlock, string active, bool canDeactivate = false,
                string unavailable = null)
            {
                var ability = HeroOccupations.SustainedAbility(technique);
                PutCombatAbility(ability, icon, canDeactivate || battle.CanActivateSustained(technique),
                    canDeactivate ? () =>
                    {
                        if (battle.TryDeactivateFieldcraft())
                            ShowBattleTurn("Fieldcraft deactivated. Maximum Faith restored.");
                    } : () => ActivateSustained(technique), unlock, active,
                    canDeactivate ? "Select to end Fieldcraft and restore maximum Faith." : unavailable, canDismiss: canDeactivate);
            }

            void PutAdvanced(AdvancedSkill skill)
            {
                if (skill is AdvancedSkill.PressTheAttack or AdvancedSkill.HoldTheLine)
                {
                    if (battle.Tabletop || !battle.LeadershipCombat || !battle.Knows(skill)) return;
                    PutCombatAbility(new HeroAbility(AdvancedSkills.Name(skill), 1, AdvancedSkills.Description(skill)),
                        skill == AdvancedSkill.PressTheAttack ? "sword" : "ward", battle.CanGiveOrder(skill),
                        () => { if (battle.TryGiveOrder(skill)) ShowBattleTurn(AdvancedSkills.Name(skill) + " ordered."); },
                        2, battle.AidOrder == skill ? "Ordered" : null, "Choose one order after calling the ally.");
                    return;
                }
                if (skill is AdvancedSkill.Riposte or AdvancedSkill.CrossReference or AdvancedSkill.Deliverance)
                    return;
                if (!battle.Knows(skill))
                {
                    if (firstAdvancedSkill != AdvancedSkill.None)
                        PutCombatAbility(new HeroAbility(AdvancedSkills.Name(skill), 0, AdvancedSkills.Description(skill)),
                            "advanced-" + (int)skill, false, null, 4, null, null, learned: false);
                    return;
                }
                if (skill == AdvancedSkill.ScanWeakness)
                {
                    PutScan();
                    return;
                }
                var ability = new HeroAbility(AdvancedSkills.Name(skill), skill == AdvancedSkill.FaultLine ? 3 : 0,
                    skill == AdvancedSkill.ImprovisedWeapon ? AdvancedSkills.Description(skill) : $"{AdvancedSkills.Description(skill)} {battle.AdvancedChance(skill)}% at its trigger.");
                bool hasTier = skill != AdvancedSkill.DrivingStrike || TierAvailable(QuestionDifficulty.Hard) || TierAvailable(QuestionDifficulty.VeryHard);
                bool hasItem = skill != AdvancedSkill.ImprovisedWeapon ||
                    TreasureInventory.Pool.Any(item => treasures.Count(item) > 0 && AdvancedSkills.CanImprovise(item));
                PutCombatAbility(ability, "advanced-" + (int)skill, hasTier && hasItem && battle.CanArmAdvanced(skill),
                    skill == AdvancedSkill.ImprovisedWeapon ? OpenImprovisedItems :
                    () => FinishCombatSkill(battle.TryArmAdvanced(skill) ? $"{AdvancedSkills.Name(skill)} ready." : null),
                    1, battle.AdvancedActiveCue(skill), !hasTier ? "Requires an available Hard or Very Hard question." :
                    !hasItem ? "Requires a normal consumable from your pouch." :
                    skill == AdvancedSkill.FaultLine ? "Available before the first question against regular enemies." :
                    skill == AdvancedSkill.ImprovisedWeapon && battle.ItemsDisabled ? "Items are locked by enemy Fear." : null,
                    hardLock: skill == AdvancedSkill.ImprovisedWeapon && battle.ItemsDisabled);
            }

            void PutScan()
            {
                var ability = new HeroAbility("Scan Weakness", battle.ScanRequirement, AdvancedSkills.Description(AdvancedSkill.ScanWeakness));
                string scanNote = battle.ScanActive && battle.ScholarScan ? $"1.5x damage. {battle.ScanPrepaid} actions remaining. Select to end."
                    : battle.ScanActive ? $"{battle.ScanPrepaid} prepaid actions. Maximum Faith reduced by {battle.ScanRequirement}. Select to end the scan."
                    : battle.ScanMatchup == ScanMatchup.Immune ? "This enemy is immune." : battle.ScanUsed ? "Already activated this fight."
                    : battle.CanScan ? "Weakness spotted. Activate now to mark the target."
                    : $"{battle.ScanChance}% chance to spot a weakness before each question.";
                PutCombatAbility(ability, "advanced-3", battle.CanScan, ActivateScanWeakness, 1,
                    battle.ScanActive ? "Active" : battle.ScanUsed ? "Used" : battle.CanScan ? "Ready" : null, scanNote,
                    hardLock: battle.ScanMatchup == ScanMatchup.Immune, canDismiss: battle.ScanActive);
            }
        }

        private string DefenseHelp() => occupation switch
        {
            HeroOccupation.Minister => "Requires 1 Faith. Block half the question damage, rounded up. Remaining damage can spend 25% of starting Faith, rounded up, up to 3.",
            HeroOccupation.BibleScholar => "Avoid half the question damage, rounded up. Scan adds 2. Spend up to 2 Faith on the remainder.",
            HeroOccupation.Archaeologist => $"Take cover: {battle.HeroChance("Fieldcraft", HeroOccupations.FieldcraftChance + 20)}% chance to block 2 HP, or 3 with Improved Fieldcraft.",
            HeroOccupation.ProdigalSon => "Your shield bearer blocks 1 / 2 / 2 / 3 damage by question difficulty.",
            _ => "Brace your shield and block damage equal to the question tier."
        };

        private void PutCombatAbility(HeroAbility ability, string icon, bool ready, Action action,
            int unlock, string state, string note, bool hardLock = false, bool canDismiss = false, bool learned = true)
        {
            if (combatSlotCount == combatSlots.Count) AddCombatSlot();
            var slot = combatSlots[combatSlotCount++];
            bool levelLocked = run.HeroLevel < unlock;
            bool fearLocked = !canDismiss && battle.IsFaithAbilityLocked(ability.Name);
            bool locked = hardLock || levelLocked || fearLocked;
            slot.Glowing = state == "Ready" && !locked;
            slot.Use = ready && !locked && !battle.Defending ? action : null;
            bool dimmed = locked || slot.Use == null && (state == null || state == "Used");
            slot.Button.image.color = dimmed ? RpgUi.Deep :
                state != null ? new Color32(85, 76, 48, 255) : new Color32(101, 72, 44, 255);
            slot.Label.color = dimmed ? RpgUi.Muted : RpgUi.Ivory;
            slot.Label.fontSizeMin = 16f;
            slot.Label.fontSizeMax = 28f;
            string cost = ability.Name == battle.DefenseName ? (occupation == HeroOccupation.Minister ? (FearSpecials.IsDirect(battle.ArmedSpecial) ? "Free brace" : "1 Faith to ready") : occupation == HeroOccupation.BibleScholar ? "0-2 Faith" : "0 Faith") : canDismiss ? "Free to end" : ability.Cost > 0 ? $"{ability.Cost} Faith" : "";
            if (occupation == HeroOccupation.BibleScholar && ability.Name == "Scriptural Rebuke")
                cost += battle.Tabletop ? $" / {battle.RebukeChance}% interrupt" : $" / {battle.RebukeChance}%";
            string sublabel = state == "Ready" && cost.Length > 0 ? $"Ready - {cost}" : state ?? cost;
            slot.Label.text = ability.Name + (locked ? "" : $"\n{sublabel}");
            RpgUi.Icon(slot.Button, icon);
            if (nativeSkillList) NativeButton(slot.Button, nativeSkillList, 64);
            var symbol = slot.Button.transform.Find("Control icon").GetComponent<Image>();
            if (!nativeSkillList) symbol.rectTransform.sizeDelta = Vector2.one * 19f;
            symbol.color = dimmed ? new Color32(116, 107, 94, 255) : RpgUi.Gold;
            if (locked)
                RpgUi.Place(slot.Label.rectTransform, .035f, .67f, .965f, .99f);
            else
            {
                RpgUi.Place(slot.Label.rectTransform, 0f, .02f, 1f, .98f);
                if (!nativeSkillList)
                {
                    slot.Label.rectTransform.offsetMin = new Vector2(23f, 0f);
                    slot.Label.rectTransform.offsetMax = new Vector2(-4f, 0f);
                }
            }
            slot.Chains.transform.SetAsLastSibling();
            slot.Chains.SetActive(locked);
            slot.Chains.GetComponent<FearLockPulse>().Set(fearLocked && !levelLocked, reduceStoryMotion);
            string reason = levelLocked ? $"Unlocks at level {unlock}." : fearLocked ? "Locked by enemy Fear." :
                hardLock ? "This target is immune." : slot.Use == null && state == null && battle.Faith < ability.Cost ?
                $"Needs {ability.Cost} Faith. You have {battle.Faith}." :
                slot.Use == null && string.IsNullOrEmpty(note) && state == null ? "Unavailable at this point in the turn." : "";
            slot.Ability=ability;
            slot.Reason=reason;
            slot.Gift=icon!=null && icon.StartsWith("gift-");
            slot.Learned = !levelLocked && learned;
            slot.Title = ability.Name + "  \u00b7  " + (ability.Cost == 0 ? "0 Faith" : $"{ability.Cost} Faith");
            slot.Details = $"<b>{ability.Name}</b>{(cost.Length > 0 ? $" · {cost} (you have {battle.Faith})" : "")}   {state}\n{ability.Description}" +
                (string.IsNullOrEmpty(note) ? "" : $" {note}") + (reason.Length == 0 ? "" : $" {reason}");
        }

        private string DefaultTableHelp => battle?.EnemyAction == true && !battle.CounterCommitted
            ? "Choose a reaction, then a question difficulty."
            : "Choose a question difficulty to attack.";

        private void UpdateCombatTooltip()
        {
            if (!commandDetails || battle?.Tabletop != true || battle.IsFinished || !battlePanel.activeInHierarchy) return;
            if (skillsOpen || combatView != CombatView.Commands) return;
            string details = null;
            if (!MenuIsOpen && !AdvancementOpen && !pouchPanel.activeSelf && trivia == null)
            {
                var selected = EventSystem.current?.currentSelectedGameObject;
                var mouse = Mouse.current;
                if (mouse != null && (mouse.delta.ReadValue().sqrMagnitude > 0 || mouse.leftButton.wasPressedThisFrame))
                    pointerTooltips = true;
                if (Keyboard.current?.anyKey.wasPressedThisFrame == true ||
                    Gamepad.current?.wasUpdatedThisFrame == true && Gamepad.current.leftStick.ReadValue().sqrMagnitude > .1f ||
                    Gamepad.current?.dpad.ReadValue().sqrMagnitude > .1f)
                    pointerTooltips = false;
                foreach (var pair in tabletopHelp)
                {
                    if (!pair.Key.gameObject.activeInHierarchy) continue;
                    if (pointerTooltips ? pair.Key.GetComponent<RpgButtonFeedback>().Hovered : pair.Key.gameObject == selected)
                    {
                        details = pair.Value;
                        break;
                    }
                }
            }
            // Only the text changes. The pointer target must not move on hover or focus.
            commandDetails.text = details ?? DefaultTableHelp;
        }
    }
}
