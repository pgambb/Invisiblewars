using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private bool mosesArmed, jawboneArmed, hornMoving, jawboneHit, enemyWeakened;
        private RectTransform slingTargets;
        private Button aaronIntroButton, netIntroButton, shoesIntroButton;
        private bool shoesUsed, axeUsed;
        private readonly Dictionary<BoardEncounter, Button> slingButtons = new Dictionary<BoardEncounter, Button>();

        private void CreateArtifactControls(Transform screen)
        {
            slingTargets = AddPanel("Sling targets", screen, Vector2.zero, Vector2.one);
            slingTargets.GetComponent<Image>().color = new Color32(15, 11, 10, 72);
            AddText("Sling targeting", slingTargets, new Vector2(.2f, .87f), new Vector2(.8f, .96f)).text =
                "David’s Sling · select a regular enemy";
            AddButton("Cancel", slingTargets, .4f, .6f, HideSlingTargets, .05f, .14f);
            slingTargets.gameObject.SetActive(false);
        }

        private void ResetArtifacts()
        {
            mosesArmed = jawboneArmed = hornMoving = jawboneHit = enemyWeakened = false;
            shoesUsed = axeUsed = false;
            if (slingTargets != null) slingTargets.gameObject.SetActive(false);
        }

        private bool SlingEligible(BoardEncounter enemy) => !enemy.Defeated && !(run.Idol?.Standing == true && enemy == run.Idol.Bearer);

        private bool CanUseArtifact(Treasure item) => item switch
        {
            Treasure.MosesRod or Treasure.SamsonJawbone => warriorFaith >= 8 && !mosesArmed && !jawboneArmed,
            Treasure.DavidSling => warriorFaith >= 14 && run.Encounters.All.Any(SlingEligible),
            Treasure.JerichoHorn => warriorFaith >= 10,
            Treasure.FloatingAxe => warriorFaith >= 8 && !axeUsed && treasures.LastConsumed.HasValue && treasures.Count(treasures.LastConsumed.Value) == 0,
            _ => false
        };

        private bool UseArtifact(Treasure item)
        {
            if (!CanUseArtifact(item)) return false;
            switch (item)
            {
                case Treasure.MosesRod:
                    PayBoardFaith(8);
                    mosesArmed = true;
                    ReportBoardEffect("Moses’ Rod is ready for your next roll.");
                    break;
                case Treasure.SamsonJawbone:
                    jawboneArmed = true;
                    ReportBoardEffect("Samson’s Jawbone is ready. Faith is spent only if you meet a foe.");
                    break;
                case Treasure.JerichoHorn:
                    PayBoardFaith(10);
                    ClosePouch();
                    prototypeAudio.PlayTreasureTrumpet();
                    StartCoroutine(RollThenWalkExtended(Random.Range(1, 7), run.HeroLevel));
                    break;
                case Treasure.FloatingAxe:
                    var restored = treasures.LastConsumed.Value;
                    if (!treasures.TryReplaceSet(Treasure.FloatingAxe, restored))
                        return false;
                    treasures.LastConsumed = null;
                    axeUsed = true;
                    PayBoardFaith(8);
                    ReportBoardEffect($"The Floating Axe Head restored {TreasureInventory.Name(restored)}.");
                    break;
                case Treasure.DavidSling:
                    ClosePouch();
                    ShowSlingTargets();
                    break;
                default:
                    return false;
            }
            return true;
        }

        private void ShowSlingTargets()
        {
            foreach (var old in slingButtons.Values) Destroy(old.gameObject);
            slingButtons.Clear();
            slingTargets.gameObject.SetActive(true);
            foreach (var enemy in run.Encounters.All.Where(SlingEligible))
            {
                var target = enemy;
                var button = AddButton($"Target {enemy.Enemy}", slingTargets, 0, 0, () => ShootSling(target));
                button.GetComponentInChildren<TMP_Text>(true).text = $"Lv {enemy.Level}";
                var rect = (RectTransform)button.transform;
                rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
                rect.sizeDelta = new Vector2(68, 35);
                slingButtons.Add(enemy, button);
            }
            PositionSlingTargets();
            EventSystem.current?.SetSelectedGameObject(slingButtons.Values.First().gameObject);
        }

        private void PositionSlingTargets()
        {
            if (slingTargets == null || !slingTargets.gameObject.activeSelf) return;
            foreach (var entry in slingButtons)
            {
                var screenPoint = boardCamera.WorldToScreenPoint(spaces[(int)entry.Key.Space].position);
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(slingTargets, screenPoint, null, out Vector2 point))
                    ((RectTransform)entry.Value.transform).anchoredPosition = point + Vector2.up * 26f;
            }
        }

        private void HideSlingTargets()
        {
            slingTargets.gameObject.SetActive(false);
            UpdateControls();
            EventSystem.current?.SetSelectedGameObject(rollButton.gameObject);
        }

        private void ShootSling(BoardEncounter enemy)
        {
            if (MenuIsOpen || !slingTargets.gameObject.activeSelf || !SlingEligible(enemy) ||
                warriorFaith < 14 || !treasures.TryConsume(Treasure.DavidSling)) return;
            PayBoardFaith(14);
            HideSlingTargets();
            ShowArtifactResult(enemy, 100, "David’s Sling", ResumeBoard);
        }

        private IEnumerator SweepEnemy(BoardEncounter enemy)
        {
            bool continued = false;
            ShowArtifactResult(enemy, 0, "Moses’ Rod", result =>
            {
                message.text = result;
                boardPanel.SetActive(true);
                continued = true;
            });
            while (!continued) yield return null;
        }

        private void ShowArtifactResult(BoardEncounter enemy, int score, string source, Action<string> next)
        {
            enemy.Rewarded = true;
            int previous = run.HeroLevel;
            run.AddScore(score);
            string result = $"{source} cleared a level {enemy.Level} foe." +
                (score > 0 ? $" +{score} score." : "") + ApplyPromotion(previous);
            boardActors.Remove(enemy);
            enemy.Defeat();
            if (campaignLoot.RollVictory(enemy.Level, false, Random.Range(0, 100), awardSilver: false).Found)
                ShowItemReward(CampaignLoot.DrawRegularEnemy(chapter, enemy.Level, Random.Range(0, 100), Random.Range(0, 100)), result, next);
            else
                next(result);
        }

        private void UpdateEscapeChoices(bool normalEncounter)
        {
            bool canEscape = normalEncounter && run.EscapeRoute().Count > 0;
            netIntroButton.gameObject.SetActive(canEscape && treasures.Count(Treasure.FishingNet) > 0);
            shoesIntroButton.gameObject.SetActive(canEscape && !shoesUsed && warriorFaith >= 8 && treasures.Count(Treasure.RunningShoes) > 0);
        }

        private void TryEscape(bool useShoes)
        {
            if (altarDefense || MenuIsOpen || ItemRollInProgress || !enemyIntroPanel.activeSelf || activeEncounter == null || battle == null)
                return;
            var route = run.EscapeRoute();
            if (route.Count == 0)
                return;
            if (useShoes)
            {
                if (shoesUsed || warriorFaith < 8 || treasures.Count(Treasure.RunningShoes) == 0) return;
                shoesUsed = true;
                PayBoardFaith(8);
            }
            else if (!treasures.TryConsume(Treasure.FishingNet))
                return;
            enemyIntroPanel.SetActive(false);
            CloseBattleView();
            activeEncounter = null;
            battle = null;
            StartCoroutine(EscapeTo(route, useShoes ? "Elijah’s Running Shoes" : "Peter’s Fishing Net"));
        }

        private IEnumerator EscapeTo(List<BoardSpace> route, string name)
        {
            moving = true;
            foreach (var next in route)
            {
                run.EscapeStep(next);
                SyncAltar();
                if(race!=null){race.hero=(int)next;wildMap.SetVerticesDirty();}
                yield return boardActors.MoveHero(spaces[(int)next].position);
                boardPath.SetRoute(next, false, -1);
                ShowLocation(next);
                PlayItemRecovery(0, RecoverAltarFaith());
            }
            moving = false;
            if(race!=null)FinishWildEncounter($"{name} took you past the encounter.");
            else ResumeBoard($"{name} took you past the encounter.");
        }

        private void WeakenEnemy()
        {
            if (MenuIsOpen || ItemRollInProgress || !enemyIntroPanel.activeSelf || battle == null || activeEncounter == null ||
                enemyWeakened || warriorFaith < 6 || treasures.Count(Treasure.AaronSerpentRod) == 0) return;
            RollItemDice(Treasure.AaronSerpentRod, 6, 1, roll =>
            {
                PayBoardFaith(6);
                int reduced = battle.WeakenBeforeFight(roll + run.HeroLevel);
                enemyWeakened = true;
                aaronIntroButton.gameObject.SetActive(false);
                enemyTaunt.text += $"\nSerpent Rod weakened this enemy by {reduced} HP.";
                UpdateBattleVitals();
                EventSystem.current?.SetSelectedGameObject(beginBattleButton.gameObject);
            });
        }
    }
}
