using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private EnvironmentalFear boardEffects = new EnvironmentalFear();
        private bool boardPoison, freezeNextPatrols, firstBattleQuestion;
        private int clothSteps, clothHeals;
        private BoardEncounter activeEncounter;
        private GameObject boardEffectPrompt, boardDefeatPanel;
        private TMP_Text effectText, boardStatusText;
        private Button effectOrder;
        private Action alternateBoardEffect;
        private GameObject statusPicker;
        private readonly Button[] statusButtons = new Button[5];
        private List<(string Name, Action Clear)> selectableStatuses;
        private Button effectAccept, innCoinButton;
        private bool innPaidWithCoin, robeActive;
        private (int Hp, int Faith) coinRecovery;
        private Action confirmBoardEffect, rejectBoardEffect;
        private RectTransform effectLayer;
        private readonly Image[] effectDots = new Image[30];
        private AudioClip trumpetCall;
        private float boardCue;
        private Treasure? activeBoonItem;

        private void CreateBoardEffects(Transform screen)
        {
            CreateArtifactControls(screen);
            effectLayer = AddPanel("Map effect particles", screen, Vector2.zero, Vector2.one);
            effectLayer.SetAsFirstSibling();
            effectLayer.GetComponent<Image>().enabled = false;
            for (int i = 0; i < effectDots.Length; i++)
            {
                var dot = new GameObject("Effect mote", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                dot.transform.SetParent(effectLayer, false);
                dot.rectTransform.sizeDelta = Vector2.one * 5f;
                dot.raycastTarget = false;
                effectDots[i] = dot;
            }
            effectLayer.gameObject.SetActive(false);
            var status = AddPanel("Board effect", screen, new Vector2(.02f, .88f), new Vector2(.48f, .97f));
            status.GetComponent<Image>().raycastTarget = false;
            boardStatusText = AddText("Board effect label", status, new Vector2(.03f, .02f), new Vector2(.97f, .98f));
            boardStatusText.fontSizeMax = 19;
            boardStatusText.raycastTarget = false;
            status.gameObject.SetActive(false);

            var panel = AddPanel("Board effect confirmation", screen, new Vector2(.24f, .32f), new Vector2(.76f, .67f));
            RpgUi.Frame(panel, RpgUi.Gold);
            boardEffectPrompt = panel.gameObject;
            effectText = AddText("Effect confirmation text", panel, new Vector2(.06f, .36f), new Vector2(.94f, .91f));
            effectAccept = AddButton("Confirm", panel, .53f, .91f, () => FinishBoardConfirmation(true), .08f, .29f);
            effectCancel = AddButton("Cancel", panel, .09f, .47f, () => FinishBoardConfirmation(false), .08f, .29f);
            effectOrder = AddButton("Aid order", panel, 0, 1, () => {
                if (!boardEffectPrompt.activeSelf || MenuIsOpen || alternateBoardEffect == null) return;
                confirmBoardEffect = alternateBoardEffect;
                FinishBoardConfirmation(true);
            });
            effectOrder.gameObject.SetActive(false);
            BuildAidConfirmationLayout(panel);
            boardEffectPrompt.SetActive(false);

            var picker = AddPanel("Pick a harmful status", screen, new Vector2(.23f, .18f), new Vector2(.77f, .82f));
            RpgUi.Frame(picker, RpgUi.Gold);
            statusPicker = picker.gameObject;
            curePickerTitle = AddText("Cure target", picker, new Vector2(.05f, .81f), new Vector2(.95f,.96f));
            for (int i = 0; i < statusButtons.Length; i++)
            {
                int selected = i;
                float top = .79f - i * .116f;
                statusButtons[i] = AddButton("Status", picker, .08f, .92f, () => SelectPrayerTarget(selected + curePage*statusButtons.Length), top - .102f, top);
            }
            curePrev = AddButton("Previous", picker,.04f,.25f, () => { curePage--; RefreshCureChoices(); },.04f,.14f);
            cureNext = AddButton("Next", picker,.75f,.96f, () => { curePage++; RefreshCureChoices(); },.04f,.14f);
            AddButton("Cancel", picker, .27f, .73f, () => statusPicker.SetActive(false), .04f, .14f);
            statusPicker.SetActive(false);

            var defeatPanel = AddPanel("Board defeat", screen, new Vector2(.27f, .34f), new Vector2(.73f, .66f));
            AddText("Board defeat message", defeatPanel, new Vector2(.06f, .40f), new Vector2(.94f, .93f)).text =
                "Your hero fell to the Poison Cloud.";
            AddButton("Retry board", defeatPanel, .20f, .80f, () =>
            {
                boardDefeatPanel.SetActive(false);
                ResetBoard();
            }, .08f, .34f);
            boardDefeatPanel = defeatPanel.gameObject;
            boardDefeatPanel.SetActive(false);
        }

        private void ResetBoardEffects()
        {
            boardEffects = run.WorldEffects;
            ResetAltarPresentation();
            activeBoonItem = null;
            ResetArtifacts();
            boardPoison = freezeNextPatrols = robeActive = false;
            clothSteps = clothHeals = 0;
            activeEncounter = null;
            boardCue = 0;
            if (boardEffectPrompt != null) boardEffectPrompt.SetActive(false);
            if (statusPicker != null) statusPicker.SetActive(false);
            if (boardDefeatPanel != null) boardDefeatPanel.SetActive(false);
            RefreshBoardEffects();
        }

        private string ActiveBoardEffect => boardEffects.Bane switch
        {
            BoardBane.UnnaturalNight => "Unnatural Night · night encounters and double hourly Fear",
            BoardBane.Fear => $"Fear · {run.WorldChance(20)}% chance a passed enemy stops you",
            BoardBane.PoisonCloud => "Poison Cloud · lose 1 HP and become poisoned every 6 spaces",
            BoardBane.Doubt => "Doubt · lose 1 Faith every 6 spaces",
            BoardBane.Slowed => $"Slowed · {run.WorldChance(30)}% chance to take the lower of two dice",
            BoardBane.Ashfall => "Ashfall · first battle question loses 2 seconds",
            BoardBane.TangledTrails => "Tangled Trails · searches add a d4 voucher",
            _ => boardEffects.Boon switch
            {
                BoardBoon.Manna => "Manna · restore 1 HP per space",
                BoardBoon.WidowOil => "Widow’s Cruse of Oil · restore 1 Faith per space",
                BoardBoon.WidowMeal => "Widow’s Barrel of Meal · restore 1 HP per space",
                BoardBoon.BuddingRod => "Aaron’s Budding Rod · restore 1 HP every 4 spaces",
                _ => ""
            }
        };

        private void RefreshBoardEffects()
        {
            if (boardStatusText == null)
                return;
            string status = ActiveBoardEffect;
            if (run?.Idol?.Bearer is BoardEncounter bearer && !bearer.Defeated)
                status += (status.Length > 0 ? "\n" : "") + (run.Idol.Standing
                    ? $"Idol bearer · {run.Idol.Visits} allies visited"
                    : $"Idol under construction · {run.Idol.Days}/4 days");
            if (idolDefeatNotice > Time.unscaledTime) status += "\nThe idol has fallen.";
            if (run?.AltarStanding == true) status += "\nAltar standing · +4 Faith per square · World Fear effects suspended";
            if (altarLossNoticeUntil > Time.unscaledTime) status += "\nA patrol knocked down your altar.";
            if (boardPoison) status += (status.Length > 0 ? "\n" : "") + "Poisoned";
            if (treasures != null && clothHeals < 2 && treasures.Count(Treasure.TravelersPrayerCloth) > 0)
                status += (status.Length > 0 ? "\n" : "") + $"Prayer Cloth · {clothSteps % 8}/8 spaces";
            if (freezeNextPatrols) status += (status.Length > 0 ? "\n" : "") + "Patrols frozen for the next roll";
            bool visible = boardPanel.activeSelf && !storyRunning && status.Length > 0;
            boardStatusText.transform.parent.gameObject.SetActive(visible);
            boardStatusText.text = status;
            boardStatusText.color = boardEffects.Bane == BoardBane.None ? RpgUi.Gold : new Color32(240, 193, 234, 255);
            effectLayer.gameObject.SetActive(visible && !reduceStoryMotion && !MenuIsOpen);
        }

        private void AnimateMapEffect()
        {
            PositionSlingTargets();
            RefreshBoardEffects();
            if (effectLayer == null || !effectLayer.gameObject.activeSelf)
                return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(effectLayer, boardCamera.WorldToScreenPoint(hero.position),
                null, out Vector2 center);
            float time = Time.unscaledTime;
            bool snow = boardEffects.Boon == BoardBoon.Manna;
            Color tint = boardEffects.Bane switch
            {
                BoardBane.PoisonCloud => new Color32(118, 202, 79, 160),
                BoardBane.Ashfall => new Color32(143, 130, 124, 165),
                BoardBane.Fear => new Color32(217, 79, 120, 175),
                BoardBane.TangledTrails => new Color32(130, 129, 66, 165),
                BoardBane.None => snow ? new Color32(253, 248, 227, 188) : new Color32(245, 186, 99, 160),
                _ => new Color32(178, 111, 225, 170)
            };
            boardCue = Mathf.Max(0, boardCue - Time.unscaledDeltaTime);
            for (int i = 0; i < effectDots.Length; i++)
            {
                float phase = Mathf.Repeat(time * (.12f + i % 3 * .035f) + i * .617f, 1);
                float width = snow ? 245f : 90f;
                float x = ((i * 31 % 61) / 60f - .5f) * width + Mathf.Sin(i + time) * 12f;
                float y = snow ? 150f - phase * 190f : -20f + phase * 65f;
                effectDots[i].rectTransform.anchoredPosition = center + new Vector2(x, y);
                effectDots[i].color = new Color(tint.r, tint.g, tint.b, tint.a * Mathf.Sin(phase * Mathf.PI));
                effectDots[i].rectTransform.sizeDelta = Vector2.one * (3 + i % 3 + boardCue * 8);
            }
        }

        private IEnumerator CheckBoardFear()
        {
            if (run.AltarStanding || chapter == BoardChapter.Moses && seaSequence) yield break;
            int chance = boardEffects.Chance(run.Fear, 1 + (int)chapter, run.HeroLevel);
            if (run.Fear < 10 || chance == 0 || Random.Range(0, 100) >= chance)
                yield break;
            var candidates = boardEffects.Candidates(chapter, run.Fear);
            if (candidates.Count == 0)
                yield break;
            BoardBane bane = candidates[Random.Range(0, candidates.Count)];
            if (treasures.Count(Treasure.ElijahMantle) > 0 && warriorFaith >= 8)
            {
                bool prevented = false;
                OpenBoardConfirmation($"Spend 8 Faith on Elijah’s Mantle to block {BaneTitle(bane)}?", () =>
                {
                    PayBoardFaith(8);
                    prevented = true;
                    message.text = "Elijah’s Mantle blocked board Fear.";
                    boardCue = .8f;
                });
                while (boardEffectPrompt.activeSelf) yield return null;
                if (prevented)
                    yield break;
            }

            string replaced = ActiveBoardEffect.Split('·')[0].Trim();
            run.RemoveWorldFear(EnvironmentalFear.Cost(bane));
            FinishBoardBoon();
            boardEffects.Apply(bane);
            message.text = replaced.Length > 0 ? $"{BaneTitle(bane)} ended {replaced}." : $"{BaneTitle(bane)} took hold.";
            prototypeAudio.PlayFearCharge();
            boardCue = .9f;
            RefreshBoardEffects();
            if (!reduceStoryMotion)
                yield return WaitWhilePlaying(.7f);
        }

        private static string BaneTitle(BoardBane bane) =>
            bane == BoardBane.PoisonCloud ? "Poison Cloud" : bane == BoardBane.TangledTrails ? "Tangled Trails" : bane.ToString();

        private int RecoverAltarFaith()
        {
            int amount = Mathf.Clamp(BoardMaxFaith - warriorFaith, 0, run.Transfer);
            run.Transfer = 0;
            warriorFaith += amount;
            return amount;
        }

        private bool ApplyBoardStep(BoardSpace destination)
        {
            int recoveredHp = 0;
            int recoveredFaith = RecoverAltarFaith();
            if (treasures.Count(Treasure.TravelersPrayerCloth) > 0 && clothHeals < 2 && ++clothSteps % 8 == 0 &&
                warriorHealth < HeroMaxHealth)
            {
                warriorHealth++;
                recoveredHp++;
                clothHeals++;
                message.text = "Traveler’s Prayer Cloth restored 1 HP.";
                boardCue = .5f;
            }

            if (boardEffects.Advance())
            {
                if (boardEffects.Bane == BoardBane.PoisonCloud && !(chapter == BoardChapter.Moses && seaSequence))
                {
                    int poisonDamage = 1 - AbsorbWithArmor(1, ChestResistance.Poison);
                    if (poisonDamage > 0) ShowDamageCue(poisonDamage, onBoard: true);
                    warriorHealth = Mathf.Max(0, warriorHealth - poisonDamage);
                    if (!robeActive) boardPoison = true;
                    run.RecordWarriorDamage(poisonDamage);
                    boardCue = .6f;
                    message.text = poisonDamage == 0 ? "Poison Cloud: coat resisted 1 damage." : "Poison Cloud: lost 1 HP.";
                    if (boardPoison) message.text += " Poisoned.";
                }
                if (boardEffects.Bane == BoardBane.Doubt)
                {
                    warriorFaith = Mathf.Max(0, warriorFaith - 1);
                    boardCue = .6f;
                    message.text = "Doubt · −1 Faith";
                }
                if ((boardEffects.Boon is BoardBoon.Manna or BoardBoon.WidowMeal or BoardBoon.BuddingRod) &&
                    warriorHealth < HeroMaxHealth)
                {
                    warriorHealth++;
                    recoveredHp++;
                }
                if (boardEffects.Boon == BoardBoon.WidowOil && warriorFaith < BoardMaxFaith)
                {
                    warriorFaith++;
                    recoveredFaith++;
                }
            }
            if (warriorHealth == 0)
            {
                run.FinishMovement();
                moving = false;
                boardPanel.SetActive(false);
                if (!TryCampaignMiracle("poison"))
                {
                    EndFailedBoardAttempt();
                    boardDefeatPanel.SetActive(true);
                }
                return false;
            }
            UpdateControls();
            PlayItemRecovery(recoveredHp, recoveredFaith);
            return true;
        }

        private double BoardQuestionPenalty()
        {
            if (battle == null || battle.IsAngelTrial || !firstBattleQuestion)
                return 0;
            firstBattleQuestion = false;
            return boardEffects.Bane == BoardBane.Ashfall ? 2 : 0;
        }

        private void OpenBoardConfirmation(string text, Action action, Action decline = null, string acceptLabel = "Confirm", string declineLabel = "Cancel")
        {
            alternateBoardEffect = null;
            effectOrder.gameObject.SetActive(false);
            effectCancel.gameObject.SetActive(true);
            effectAccept.GetComponentInChildren<TMP_Text>(true).text = acceptLabel;
            effectCancel.GetComponentInChildren<TMP_Text>(true).text = declineLabel;
            effectText.text = text;
            confirmBoardEffect = action;
            rejectBoardEffect = decline;
            boardEffectPrompt.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(effectAccept.gameObject);
        }

        private void FinishBoardConfirmation(bool accept)
        {
            if (!boardEffectPrompt.activeSelf || MenuIsOpen)
                return;
            var action = accept ? confirmBoardEffect : rejectBoardEffect;
            confirmBoardEffect = rejectBoardEffect = alternateBoardEffect = null;
            boardEffectPrompt.SetActive(false);
            action?.Invoke();
        }

        private static BoardBoon ItemBoon(Treasure item) => item switch
        {
            Treasure.BoardManna => BoardBoon.Manna,
            Treasure.WidowOil => BoardBoon.WidowOil,
            Treasure.WidowMeal => BoardBoon.WidowMeal,
            Treasure.BuddingRod => BoardBoon.BuddingRod,
            _ => BoardBoon.None
        };

        private int RepairArmor(int hp)
        {
            var armor = gear.Worn(false);
            int repaired = Mathf.Min(hp, armor.wear);
            armor.wear -= repaired;
            gear = gear.WithWear(armor.wear);
            return repaired;
        }

        private int AbsorbWithArmor(int damage, ChestResistance type)
        {
            var armor = gear.Worn(false);
            int blocked = armor.Protection(damage,type);
            armor.wear += blocked;
            gear = gear.WithWear(armor.wear);
            return blocked;
        }

        private bool CanUseBoardTreasure(Treasure item)
        {
            if (moving || !run.CanRoll)
                return false;
            return item switch
            {
                Treasure.RepairKit => gear.Storage.armorWear > 0,
                Treasure.PilgrimsSalve => boardPoison || run.PitchMarked || boardEffects.Bane != BoardBane.None,
                Treasure.GideonsTrumpet => warriorFaith >= 14 && run.Fear > 0,
                Treasure.OliveLeaf => run.Fear > 0,
                Treasure.GideonsFleece => warriorFaith >= 4 && !freezeNextPatrols,
                Treasure.ProvisionBasket => !treasures.Expanded,
                Treasure.JonathanRobe => robeActive || warriorFaith >= 6,
                Treasure.HearthCake or Treasure.RavensBread => warriorHealth < HeroMaxHealth,
                Treasure.ElijahWater or Treasure.CanaWaterpot => warriorFaith < BoardMaxFaith,
                Treasure.FiveLoaves or Treasure.HemToken => warriorHealth < HeroMaxHealth || warriorFaith < BoardMaxFaith,
                Treasure.AlabasterBox => boardEffects.Bane != BoardBane.None || boardPoison || run.PitchMarked,
                _ => CanUseArtifact(item) || ItemBoon(item) != BoardBoon.None &&
                    (ItemBoon(item) == boardEffects.Boon ? item == Treasure.BuddingRod :
                        warriorFaith >= (item == Treasure.BuddingRod ? 4 : 10))
            };
        }

        private bool UseBoardTreasure(Treasure item)
        {
            if (!CanUseBoardTreasure(item) || treasures.Count(item) == 0)
                return false;
            string name = TreasureInventory.Name(item);
            if (UseArtifact(item)) return true;
            var boon = ItemBoon(item);
            if (boon != BoardBoon.None)
            {
                if (boon == boardEffects.Boon)
                {
                    FinishBoardBoon();
                    boardEffects.ReplaceWith(BoardBoon.None);
                    ReportBoardEffect($"Ended {name}.");
                    return true;
                }
                void Activate()
                {
                    if (item == Treasure.BuddingRod) warriorFaith -= 4;
                    else PayBoardFaith(10);
                    FinishBoardBoon();
                    activeBoonItem = item;
                    boardEffects.ReplaceWith(boon);
                    warriorFaith = Mathf.Min(warriorFaith, BoardMaxFaith);

                    boardCue = .6f;
                    ReportBoardEffect($"{name} is active.");
                }
                if (ActiveBoardEffect.Length > 0)
                    OpenBoardConfirmation($"Activate {name}? This ends {ActiveBoardEffect.Split('·')[0].Trim()}.", Activate);
                else
                    Activate();
                return true;
            }

            switch (item)
            {
                case Treasure.PilgrimsSalve:
                    OpenPrayerPicker(item);
                    break;
                case Treasure.RepairKit:
                    int repaired = RepairArmor(6);
                    treasures.TryConsume(item);
                    ReportBoardEffect($"Restored {repaired} Armor HP.");
                    break;
                case Treasure.GideonsTrumpet:
                case Treasure.OliveLeaf:
                    if (item == Treasure.GideonsTrumpet) prototypeAudio.PlayTreasureTrumpet();
                    RollItemDice(item, 6, 1, roll =>
                    {
                        if (item == Treasure.GideonsTrumpet)
                            PayBoardFaith(14);
                        else
                            treasures.TryConsume(item);
                        int removed = run.RemoveWorldFear(roll + run.HeroLevel);
                        int gained = Mathf.Clamp(BoardMaxFaith - warriorFaith, 0, removed);
                        warriorFaith += gained;
                        ReportBoardEffect($"{name} · −{removed} World Fear, +{gained} Faith.");
                        PlayItemRecovery(0, gained);
                    });
                    break;
                case Treasure.HearthCake:
                case Treasure.ElijahWater:
                case Treasure.RavensBread:
                case Treasure.FiveLoaves:
                case Treasure.CanaWaterpot:
                case Treasure.HemToken:
                    UseRecoverySupply(item);
                    break;
                case Treasure.JonathanRobe:
                    robeActive = !robeActive;
                    if (robeActive)
                        warriorFaith = Mathf.Min(warriorFaith - 6, BoardMaxFaith);
                    ReportBoardEffect(robeActive ? "Jonathan’s Robe is active. 6 maximum Faith reserved." : "Jonathan’s Robe released its Faith reservation.");
                    break;
                case Treasure.GideonsFleece:
                    PayBoardFaith(4);
                    freezeNextPatrols = true;
                    ReportBoardEffect("Patrols will stay still on the next roll.");
                    break;
                case Treasure.ProvisionBasket:
                    treasures.Expand();
                    treasures.TryConsume(item);
                    ReportBoardEffect("Your pouch now holds five normal item types.");
                    break;
                case Treasure.AlabasterBox:
                    int dice = StatusTargets().Count + (boardEffects.Bane == BoardBane.None ? 0 : 1);
                    RollItemDice(item, 6, dice, roll =>
                    {
                        int cleared = ClearMapStatuses();
                        treasures.TryConsume(item);
                        RecoverOnBoard(roll, 0, $"Alabaster Box cleared {cleared} harmful effects.");
                    });
                    break;
                default:
                    return false;
            }
            return true;
        }

        private List<(string Name, Action Clear)> StatusTargets()
        {
            if (battle != null)
                return battle.HarmfulStatuses(run);
            var statuses = new List<(string, Action)>();
            if (boardPoison) statuses.Add(("Poisoned", () => boardPoison = false));
            if (run.PitchMarked) statuses.Add(("Pitch Mark", () => run.PitchMarked = false));
            return statuses;
        }

        private bool CanUseBattleCure(Treasure item) =>
            battle.CanSpendItemAction(item) && !battle.ItemsDisabled && !battle.IsAngelTrial && (item == Treasure.Remedy || item == Treasure.PrayerCloth && battle.Faith >= 4) && StatusTargets().Count > 0;

        private bool TryUseBattleCure(Treasure item)
        {
            if (!CanUseBattleCure(item) || treasures.Count(item) == 0)
                return false;
            OpenPrayerPicker(item);
            return true;
        }

        private bool deliverancePicker;
        private void OpenDeliverancePicker()
        {
            if (battle == null || !battle.CanCleanseExposure) return;
            OpenPrayerPicker();
            deliverancePicker = true;
        }
        private TMP_Text curePickerTitle;
        private Button curePrev, cureNext;
        private int curePage;
        private Treasure pickerItem;
        private void OpenPrayerPicker(Treasure item = Treasure.PrayerCloth)
        {
            deliverancePicker = false;
            pickerItem = item;
            curePickerTitle.text = item == Treasure.Remedy ? "Healing Herbs - choose a condition" : "Choose a condition - 4 Faith";
            selectableStatuses = StatusTargets();
            if (item == Treasure.PilgrimsSalve)
            {
                curePickerTitle.text = "Pilgrim's Salve - choose a map condition";
                if (boardEffects.Bane != BoardBane.None) selectableStatuses.Add((boardEffects.Bane.ToString(), () => boardEffects.ClearBane()));
            }
            curePage = 0;
            statusPicker.SetActive(true);
            RefreshCureChoices();
            EventSystem.current?.SetSelectedGameObject(statusButtons[0].gameObject);
        }
        private void RefreshCureChoices()
        {
            int pages = Mathf.Max(1, Mathf.CeilToInt((float)selectableStatuses.Count/statusButtons.Length));
            curePage = Mathf.Clamp(curePage,0,pages-1);
            curePrev.gameObject.SetActive(curePage > 0);
            cureNext.gameObject.SetActive(curePage+1 < pages);
            for (int i = 0; i < statusButtons.Length; i++)
            {
                int slot = curePage*statusButtons.Length+i;
                statusButtons[i].gameObject.SetActive(slot < selectableStatuses.Count);
                if (slot < selectableStatuses.Count)
                    statusButtons[i].GetComponentInChildren<TMP_Text>().text = selectableStatuses[slot].Name;
            }
        }

        private void SelectPrayerTarget(int index)
        {
            if (MenuIsOpen || !statusPicker.activeSelf || index >= selectableStatuses.Count)
                return;
            var condition = selectableStatuses[index];
            statusPicker.SetActive(false);
            if (pickerItem == Treasure.PilgrimsSalve)
            {
                if (battle != null || !treasures.TryConsume(pickerItem)) return;
                condition.Clear();
                ReportBoardEffect($"Removed {condition.Name}.");
                return;
            }
            if (pickerItem == Treasure.Remedy && (battle == null || !treasures.TryConsume(pickerItem))) return;
            if (deliverancePicker && battle != null)
            {
                if (!battle.CanCleanseExposure) return;
                if (condition.Name == "Environmental exposure") { FinishCombatSkill(battle.DeliverFromExposure()); return; }
                condition.Clear();
                battle.SpendTreasureFaith(4);
                battle.NoteStatusCured();
                FinishCombatSkill($"Deliverance removed {condition.Name}.");
                return;
            }
            condition.Clear();
            if (battle != null)
            {
                battle.NoteStatusCured();
                if (pickerItem != Treasure.Remedy) battle.SpendTreasureFaith(4);
                UpdateBattleVitals();
                battle.FinishItemAction(pickerItem, run);
                if (battle.CostsAttack(pickerItem)) { ClosePouch(); return; }
                RefreshUsedPouch($"{TreasureInventory.Name(pickerItem)} removed {condition.Name}.");
            }
            else
            {
                PayBoardFaith(4);
                ReportBoardEffect($"Prayer Cloth removed {condition.Name}.");
            }
        }

        private void FinishBoardBoon()
        {
            if (activeBoonItem is Treasure item && item != Treasure.BuddingRod)
                treasures.TryConsume(item);
            activeBoonItem = null;
        }

        private int ClearMapStatuses()
        {
            int cleared = (boardEffects.ClearBane() ? 1 : 0) + (boardPoison ? 1 : 0) + (run.PitchMarked ? 1 : 0);
            boardPoison = run.PitchMarked = false;
            return cleared;
        }

        private void ReportBoardEffect(string text)
        {
            if (pouchPanel.activeSelf) RefreshUsedPouch(text);
            else ClosePouch();
            message.text = text;
            RefreshBoardEffects();
        }

        private void UseRecoverySupply(Treasure item)
        {
            int sides = item switch
            {
                Treasure.HearthCake or Treasure.ElijahWater => 4,
                Treasure.RavensBread => 6,
                _ => 0
            };
            if (sides > 0)
                RollItemDice(item, sides, 1, roll => ApplyRecoverySupply(item, roll));
            else
                ApplyRecoverySupply(item, 0);
        }

        private void ApplyRecoverySupply(Treasure item, int roll)
        {
            int hp = item switch
            {
                Treasure.HearthCake => TreasureInventory.ProvisionRecovery(HeroMaxHealth, roll),
                Treasure.CakeAndWater or Treasure.RavensBread => roll,
                Treasure.HemToken => HeroMaxHealth,
                Treasure.FiveLoaves => 1,
                _ => 0
            };
            int faith = item switch
            {
                Treasure.ElijahWater => TreasureInventory.ProvisionRecovery(BoardMaxFaith, roll),
                Treasure.CakeAndWater => 2,
                Treasure.HemToken => BoardMaxFaith,
                Treasure.CanaWaterpot => (BoardMaxFaith + 1) / 2,
                Treasure.FiveLoaves => 1,
                _ => 0
            };
            treasures.TryConsume(item);
            RecoverOnBoard(hp, faith, TreasureInventory.Name(item));
        }

        private void RecoverOnBoard(int hp, int faith, string detail)
        {
            hp = Mathf.Clamp(HeroMaxHealth - warriorHealth, 0, hp);
            faith = Mathf.Clamp(BoardMaxFaith - warriorFaith, 0, faith);
            warriorHealth += hp;
            warriorFaith += faith;
            ReportBoardEffect($"{detail}  +{hp} HP, +{faith} Faith.");
            PlayItemRecovery(hp, faith);
        }

        private void UseFishCoin()
        {
            if (MenuIsOpen || !innPanel.activeSelf || betweenBoards || healingScroll || innPaidWithCoin ||
                (warriorHealth >= HeroMaxHealth && warriorFaith >= BoardMaxFaith) || !treasures.TryConsume(Treasure.FishCoin))
                return;
            coinRecovery = (Mathf.Min(4, HeroMaxHealth - warriorHealth), Mathf.Min(4, BoardMaxFaith - warriorFaith));
            warriorHealth += coinRecovery.Hp;
            warriorFaith += coinRecovery.Faith;
            innStay = null;
            innPaidWithCoin = true;
            innCoinButton.gameObject.SetActive(false);
            ShowInnPanel($"The coin paid for your stay. +{coinRecovery.Hp} HP, +{coinRecovery.Faith} Faith.", "Continue on board");
        }
    }
}
