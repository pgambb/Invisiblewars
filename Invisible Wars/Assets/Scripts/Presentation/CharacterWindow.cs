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
        private RectTransform equipmentContent;
        private TMP_Text middleTitle,rightTitle,characterProgress,characterDetails,abilityDetails;
        private ScrollRect characterScroll,abilityScroll;
        private GameObject characterWindow;
        private readonly Button[] equipmentButtons = new Button[3];
        private Button characterButton, characterBack;
        private int characterTab;

        private bool CharacterIsOpen => characterWindow != null && characterWindow.activeInHierarchy;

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
            CreateEquipment(shell);
            characterSheet=GearPanel(gearPage,"Character",0,0,1,1,Color.clear);
            characterProgress=GearText(characterSheet,"Experience",.024f,.249f,.289f,.316f,19);
            characterProgress.color=RpgUi.Gold;
            characterScroll=InventoryReading(characterSheet,"Combat stats",.318f,.255f,.611f,.842f,out characterDetails);
            abilityScroll=InventoryReading(characterSheet,"Abilities and effects",.641f,.117f,.981f,.842f,out abilityDetails);
            watchPhoto=AddButton("Family photograph",characterSheet,.656f,.963f,WatchPhoto,.018f,.108f);
            previewStones=AddButton("Preview Rock Band",characterSheet,.656f,.963f,ReplayStones,.018f,.108f);
            GearText(characterSheet,"Cosmetics",.318f,.187f,.61f,.246f,17).text="Appearance only";
            for(int i=0;i<equipmentButtons.Length;i++)
            {
                int slot=i;
                equipmentButtons[i]=AddButton("Appearance",characterSheet,0,1,()=>SwapEquipment(slot),.11f,.188f);
            }
            if (pouchWindow) pouchWindow.SetParent(gearPage,false);
            characterWindow.SetActive(false);
        }

        private ScrollRect InventoryReading(RectTransform parent,string name,float x,float y,float right,float top,out TMP_Text label)
        {
            var panel=AddPanel(name,parent,new Vector2(x,y),new Vector2(right,top));
            panel.GetComponent<Image>().color=Color.clear;
            var scroll=panel.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal=false;
            scroll.movementType=ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity=45;
            var view=GearPanel(panel,"Viewport",0,0,.948f,1,Color.clear);
            view.gameObject.AddComponent<RectMask2D>();
            scroll.viewport=view;
            label=AddText(name+" text",view,Vector2.up,Vector2.one);
            label.alignment=TextAlignmentOptions.TopLeft;
            label.enableAutoSizing=false;
            label.fontSize=18;
            label.lineSpacing=4;
            scroll.content=label.rectTransform;
            scroll.content.pivot=Vector2.up;
            label.gameObject.AddComponent<ContentSizeFitter>().verticalFit=ContentSizeFitter.FitMode.PreferredSize;
            var bar=AddPanel("Scroll",panel,new Vector2(.958f,0),Vector2.one);
            bar.GetComponent<Image>().color=RpgUi.Deep;
            var control=bar.gameObject.AddComponent<Scrollbar>();
            control.direction=Scrollbar.Direction.BottomToTop;
            control.handleRect=AddPanel("Handle",bar,Vector2.zero,Vector2.one);
            control.targetGraphic=control.handleRect.GetComponent<Image>();
            control.targetGraphic.color=RpgUi.Gold;
            scroll.verticalScrollbar=control;
            scroll.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.AutoHide;
            return scroll;
        }

        private bool CanOpenItems => pouchPanel && !ItemRollInProgress && !statusPicker.activeSelf && !boardEffectPrompt.activeSelf &&
            (pouchPanel.activeSelf || (battle == null ? boardPouchButton && boardPouchButton.isActiveAndEnabled && boardPanel.activeInHierarchy :
                trivia == null && pouchButton && pouchButton.isActiveAndEnabled && pouchButton.interactable));

        private void OpenCharacterWindow()
        {
            if (!MenuIsOpen || !menuOptions.activeSelf || run == null) return;
            if (CanOpenItems)
            {
                CloseExitMenu();
                OpenInventory(0);
                return;
            }
            // Keep the pause and item restrictions when inspecting during a question or event.
            openedFromItems=false;
            menuOptions.SetActive(false);
            characterWindow.transform.SetParent(exitMenu.transform,false);
            DisplaySheet(0);
        }

        private void OpenInventory(int tab)
        {
            if (PouchCovered) return;
            bool opening=!pouchPanel.activeSelf;
            openedFromItems=true;
            pouchPanel.SetActive(true);
            characterWindow.transform.SetParent(pouchPanel.transform,false);
            boardPanel.SetActive(false);
            battlePanel.SetActive(false);
            if(opening)
            {
                inspectedItem=null;
                pouchScroll.StopMovement();
                pouchContent.anchoredPosition=Vector2.zero;
                characterScroll.content.anchoredPosition=abilityScroll.content.anchoredPosition=Vector2.zero;
            }
            DisplaySheet(tab);
        }

        private void DisplaySheet(int tab)
        {
            characterTab=tab;
            characterWindow.SetActive(true);
            PlaceCombatFrame((RectTransform)characterWindow.transform,LayoutPart.Inventory);
            RefreshCharacter();
            EventSystem.current?.SetSelectedGameObject(characterTabs[tab].gameObject);
        }

        private void CloseCharacterWindow()
        {
            if (!CharacterIsOpen || openedFromItems && PouchCovered) return;
            CancelGearDrag();
            characterWindow.SetActive(false);
            if (openedFromItems) ClosePouch();
            else { menuOptions.SetActive(true); CloseExitMenu(); }
            openedFromItems=false;
        }

        private void SelectCharacterTab(int tab)
        {
            if (openedFromItems && PouchCovered || tab==1 && !openedFromItems) return;
            CancelGearDrag();
            arranging=false;
            swapSource=null;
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
            characterTabs[1].interactable=openedFromItems;
            characterSheet.Find("Cosmetics").gameObject.SetActive(battle==null);
            characterSheet.gameObject.SetActive(characterTab==0);
            watchPhoto.gameObject.SetActive(occupation==HeroOccupation.Watchman);
            RpgUi.Place(gearHint.rectTransform,.028f,.009f,
                occupation==HeroOccupation.Watchman && characterTab==0 ? .635f : .972f,.084f);
            if(photoPanel)photoPanel.gameObject.SetActive(false);
            previewStones.gameObject.SetActive(occupation==HeroOccupation.Psalmist&&level>=4);
            if(previewStage)Destroy(previewStage.gameObject);
            if(pouchWindow) pouchWindow.gameObject.SetActive(characterTab==1);
            equipmentContent.gameObject.SetActive(characterTab==2);
            middleTitle.text=characterTab switch {0=>"Combat",1=>"Pouch",_=>"Equipped"};
            rightTitle.text=characterTab switch {0=>"Abilities & Effects",1=>"Item Details",_=>"Carried Gear"};
            RpgUi.Place(heroDrop,.016f,characterTab==0?.32f:.242f,.295f,.855f);
            RefreshHeroPreview();
            for (int i=0;i<3;i++)
            {
                RpgUi.StyleButton(characterTabs[i], primary:i==characterTab);
                characterTabs[i].GetComponentInChildren<TMP_Text>().fontSizeMax=24;
            }
            characterBack.GetComponentInChildren<TMP_Text>().fontSizeMax=23;
            if (characterTab==2) { RefreshGear(); return; }
            if (characterTab==1) { RefreshPouch(); return; }
            bool equipping = battle == null && EquipmentLoadout.Supports(occupation);
            int slotCount = occupation == HeroOccupation.FutureWarrior ? 3 : 2;
            for (int i = 0; i < equipmentButtons.Length; i++)
            {
                equipmentButtons[i].gameObject.SetActive(equipping && i < slotCount);
                if (!equipping || i >= slotCount) continue;
                float width=.30f/slotCount;
                RpgUi.Place((RectTransform)equipmentButtons[i].transform,.315f+i*width,.11f,.31f+(i+1)*width,.188f);
                string piece = i switch
                {
                    0 when occupation == HeroOccupation.BibleScholar => gear.Loadout.Tempered(gear.Weapon) ? "Banded staff" : "Oak staff",
                    1 when occupation == HeroOccupation.BibleScholar => gear.Loadout.Bronze(gear.Armor) ? "Sage mantle" : "Scholar's robe",
                    0 when occupation == HeroOccupation.ProdigalSon => gear.Loadout.Tempered(gear.Weapon) ? "Hide bracers" : "Linen wraps",
                    1 when occupation == HeroOccupation.ProdigalSon => gear.Loadout.Bronze(gear.Armor) ? "Reinforced cloak" : "Patched cloak",
                    0 when occupation == HeroOccupation.Watchman => "Hook of Deliverance",
                1 when occupation == HeroOccupation.Watchman => "Workman’s jacket",
                0 when occupation == HeroOccupation.Psalmist => gear.Loadout.Tempered(gear.Weapon) ? "Olivewood lyre" : "Shepherd’s Lyre",
                    1 when occupation == HeroOccupation.Psalmist => gear.Loadout.Bronze(gear.Armor) ? "Gilded mantle" : "Traveling mantle",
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
            int next=HeroOccupations.ScoreForLevel(level+1);
            characterProgress.text=next>0 ? $"XP   {run.Score:N0} / {next:N0}" : $"XP   {run.Score:N0}   ·   Max level";
            characterDetails.text=CharacterStats();
            abilityDetails.text=CharacterAbilities()+"\n<b>Gifts of the Spirit</b>\n"+
                (spiritGift==SpiritGift.None ? "None" : $"{SpiritGifts.Name(spiritGift)} · {SpiritGifts.Cost(spiritGift)} Faith\n{SpiritGifts.Description(spiritGift)}")+
                "\n\n<b>Active effects</b>\n"+CharacterStatuses();
            gearHint.text=next>0 ? $"{next-run.Score:N0} XP to level {level+1}   ·   Scroll each column for details." : "Maximum level   ·   Scroll each column for details.";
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
            var armor=gear.Worn(false);
            int strike=battle?.TableStrikeBonus ?? TriviaBattle.TrainingAt(level);
            CharacterRow(text,$"Strike +{strike}  ·  Damage",string.Join(" / ",System.Array.ConvertAll(new[]{0,1,2,3},i=>TriviaBattle.QuestionDamage((QuestionDifficulty)i).ToString()))+
                $" HP  ·  Easy to Very Hard\n{gear.Worn(true).Label(occupation)}  ·  +{gear.Weapon} on trigger");
            int rate=battle?.ReactionChance ?? TriviaBattle.CounterRate(occupation,level,level,0);
            string defense=occupation switch
            {
                HeroOccupation.Minister=>"Parry unavailable",
                HeroOccupation.Archaeologist=>$"Disarm {rate}% · melee specials",
                _=>$"Parry {rate}% · melee only"
            };
            CharacterRow(text,"Defense",defense+(battle==null && rate>0 ? "\nAgainst a neutral, equal-level foe" : "")+
                $"\nDodge +{TriviaBattle.DodgeFor(occupation)} · no projectiles");
            CharacterRow(text,"Armor",armor.Label(occupation)+$"\nDurability {armor.HP}/{armor.MaxHP} · {armor.Trait}");
            if (treasures.HasBackpack)
                CharacterRow(text, TreasureInventory.BackpackName(treasures.Backpack),
                    $"+{treasures.BackpackItemSlots} regular item slots" +
                    (treasures.BackpackTreasureSlots > 0 ? $" · +{treasures.BackpackTreasureSlots} treasure slot" : ""));
            int temporary=battle?.TemporaryHealth ?? pendingTrialHealth;
            if (temporary>0) CharacterRow(text,"Temporary HP",temporary.ToString());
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
                "\nAttacks use the tiers above. A correct shared defense restores 1 Faith total, up to your cap. Curse and Joseph’s Coat block recovery.");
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
            if (occupation == HeroOccupation.Watchman)
            {
                AppendWatchmanAbilities(text, level);
                return text.ToString();
            }
            if(occupation==HeroOccupation.Psalmist)
            {
                CharacterRow(text,"Selah Bennett",Psalmist.Passives);
                foreach(var song in Psalmist.Songs)
                    CharacterRow(text,$"Lv {song.Level} · {song.Name} · {song.Cost} Faith",song.Hint+(song.Wait>0?$" Cooldown {song.Wait} rounds.":""));
                CharacterRow(text,"Lv 3 · Echo","30% chance to repeat half of Resonance on another enemy.");
                CharacterRow(text,"Lv 4 · Rock Band","After surviving a drop below 25% HP or being incapacitated, three stones may answer. Cooldown 3 rounds.");
                CharacterRow(text,"Lv 6 · Divine Reprisal","Absorb 4 damage with Refuge to add 2 to your next Resonance hit.");
                CharacterRow(text,"Resonance · 0 Faith","Strike at range. Two Crescendo notes add damage. Greater Resonance improves it at level 11.");
                for (int i = 7; i <= 15; i++)
                    if (i != 8 && i != 10 && i != 12 && i != 15)
                        CharacterRow(text, "Lv " + i + (level < i ? " · Locked" : ""), Psalmist.Growth[i]);
            }
            else CharacterRow(text, "Standard attack · 0 Faith", "Choose a difficulty and answer the question. Correct answers still have to overcome Guard or evasion.");
            int stoneChance = AdvancedSkills.FieldstoneChance(occupation, firstAdvancedSkill, level);
            if (stoneChance > 0)
                CharacterRow(text, "Eye for Stone", $"Each Search has a {stoneChance}% chance to find a Fieldstone. Carry up to five.");
            var advanced = AdvancedSkills.For(occupation);
            foreach (var skill in new[] { advanced.First, advanced.Second })
            {
                if(skill==AdvancedSkill.None)continue;
                int learned = AdvancedSkills.LearnedAt(occupation, firstAdvancedSkill, skill, level);
                string access = learned > 0 ? $"Learned at level {learned}"
                    : firstAdvancedSkill == AdvancedSkill.None ? "Choose one at level 2" : "Unlocks at level 4";
                CharacterRow(text, $"{AdvancedSkills.Name(skill)} · {access}", AdvancedSkills.Description(skill));
            }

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
                        "Reserves 3 maximum Faith until destroyed. Rebuild after two rounds.");
                    AddSustained(CombatTechnique.ImprovedFieldcraft, level >= 4, battle?.FieldcraftImproved == true,
                        "Available the round after deployment at level 4. Reserves 6 more maximum Faith.");
                    break;
                case HeroOccupation.Minister:
                    if (level >= 6) CharacterRow(text, "Resurrection", $"Once per encounter. Current chance {treasures.ResurrectionChance(spiritGift)}%. Rise at full HP, lose all carried items and Faith.");
                    AddSustained(CombatTechnique.DivineIntervention, true, battle?.InterventionActive == true,
                        "Reserves 4 maximum Faith. Once per encounter.");
                    break;
            }
            AppendFormationAbilities(text, occupation, level, firstAdvancedSkill);
            if (occupation == HeroOccupation.BibleScholar && level >= Brimstone.Rules.igniteLevel)
                CharacterRow(text,"Consuming Fire",Brimstone.Rules.Passive);
            if (occupation == HeroOccupation.ProdigalSon)
            {
                CharacterRow(text,"Traveling angels","Shamar can intercept one strike per volley. Azriel attacks with his sword. Each has separate HP and Faith. Correct answers restore spirit health until they can rejoin. Travel restores 4 HP per turn.");return text.ToString();
            }
            if(occupation==HeroOccupation.BibleScholar){
                if (level >= 6) CharacterRow(text, "Backpack defense", "When eligible, dodge a hit or sacrifice a random backpack item to avoid damage.");
                CharacterRow(text,TriviaBattle.InsightName(level)+" (passive)",TriviaBattle.InsightChance(level)+"% on Hard and Very Hard combat questions. "+(level>=7?"Leaves two answers.":"Removes one wrong answer. Upgrades at level 7."));
                return text.ToString();
            }
            if(occupation==HeroOccupation.Psalmist)return text.ToString();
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
