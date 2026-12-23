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
        private TMP_Text targetHint;
        private bool scouting;
        private bool ScoutEligible(BoardEncounter e) => run.Explores && !e.Defeated && run.CanDetect(e.Space) &&
            e != run.Encounters.NightThief && e != run.Idol?.Bearer;
        private int EnemyLoadoutSeed(BoardEncounter e, int bossLevel) =>
            encounterSeed ^ (e?.Level ?? bossLevel) ^ ((int)(e?.Origin ?? default) * 397) ^ (int)(e?.Enemy ?? default);
        private int OrdinaryHealth(EnemyIntro intro, BoardEncounter e, bool playtest, bool ordinary) =>
            playtest && ordinary && chapter == BoardChapter.Genesis && e.Level == 1 && e.Enemy == BasicEnemy.Warrior
                ? 16 : (intro?.health ?? 12) + 2 * (e.Level - 1);

        private void InspectEnemy(BoardEncounter e)
        {
            if (!scouting || !ScoutEligible(e) || MenuIsOpen) return;
            var id = chapter != BoardChapter.Moses ? e.Enemy.ToString() :
                e.IsPatrol ? "MosesChariot" : e.Enemy == BasicEnemy.Bowman ? "MosesArcher" : "MosesGuard";
            var asset = Resources.Load<TextAsset>("Encounters/" + id);
            var intro = asset ? JsonUtility.FromJson<EnemyIntro>(asset.text) : null;
            if (!e.Scouted)
            {
                int cost = HeroOccupations.Action(occupation, 1).Cost;
                if (e.ScoutedAtLevel == run.HeroLevel) { targetHint.text = "Resisted Discernment. Try again after leveling up."; return; }
                if (warriorFaith < cost) { targetHint.text = $"Discernment requires {cost} Faith."; return; }
                PayBoardFaith(cost);
                e.ScoutedAtLevel = run.HeroLevel;
                int resistance = intro?.skillResistances?.Where(r => string.Equals(r.skill, "MapDiscernment", StringComparison.OrdinalIgnoreCase))
                    .Select(r => r.points).DefaultIfEmpty(0).Max() ?? 0;
                int chance = TriviaBattle.SkillOdds(65, run.HeroLevel - 1, run.HeroLevel - BoardEncounters.TypicalLevel(chapter), 2, 95, resistance);
                if (new System.Random(encounterSeed ^ ((int)e.Origin * 397) ^ run.HeroLevel ^ 0x72DEA).Next(100) >= chance)
                { targetHint.text = "Resisted Discernment. Try again after leveling up."; return; }
                e.Scouted = true;
            }
            e.RevealProfile();
            boardActors.RevealScoutedLevel(e);
            int hp = OrdinaryHealth(intro, e, true, true);
            var profile = new TriviaBattle(false, hp, warriorHealth, warriorFaith, occupation, e.Level, e.Special,
                FearSpecials.Followups(e.Enemy, e.Special, e.Level));
            profile.ConfigureFearRank(TriviaBattle.FearRank.Minion);
            profile.AssignFearMoves(e.Enemy, chapter, EnemyLoadoutSeed(e, 0));
            targetHint.text = $"{intro?.displayName ?? id} | Lv {e.Level} | {hp} HP | {profile.PersonalFear} starting Fear\n" +
                string.Join(", ", profile.AssignedMoves.Select(FearSpecials.Name)) + (profile.HardenedResolve ? " | Hardened Resolve" : "");
        }
        private Button aaronIntroButton, netIntroButton, shoesIntroButton;
        private bool shoesUsed, axeUsed;
        private readonly Dictionary<BoardEncounter, Button> slingButtons = new Dictionary<BoardEncounter, Button>();

        private void CreateArtifactControls(Transform screen)
        {
            slingTargets = AddPanel("Sling targets", screen, Vector2.zero, Vector2.one);
            slingTargets.GetComponent<Image>().color = new Color32(15, 11, 10, 72);
            var hintPanel = AddPanel("Target information", slingTargets, new Vector2(.17f, .84f), new Vector2(.83f, .97f));
            RpgUi.Frame(hintPanel, RpgUi.Gold);
            targetHint = AddText("Target details", hintPanel, new Vector2(.025f, .03f), new Vector2(.975f, .97f));
            AddButton("Cancel", slingTargets, .4f, .6f, HideSlingTargets, .05f, .14f);
            slingTargets.gameObject.SetActive(false);
        }

        private void ResetArtifacts()
        {
            mosesArmed = jawboneArmed = hornMoving = jawboneHit = enemyWeakened = false;
            shoesUsed = axeUsed = false;
            if (slingTargets != null) slingTargets.gameObject.SetActive(false);
        }

        private bool SlingEligible(BoardEncounter enemy) => (chapter!=BoardChapter.Genesis||run.CanDetect(enemy.Space)) && !enemy.Defeated && !(run.Idol?.Standing == true && enemy == run.Idol.Bearer);

        private bool CanUseArtifact(Treasure item) => item switch
        {
            Treasure.MosesRod or Treasure.SamsonJawbone => warriorFaith >= 8 && !mosesArmed && !jawboneArmed,
            Treasure.DavidSling => warriorFaith >= 14 && run.Encounters.All.Any(SlingEligible),
            Treasure.JerichoHorn => warriorFaith >= 10,
            Treasure.FloatingAxe => warriorFaith >= 8 && !axeUsed && treasures.LastConsumed.HasValue && !treasures.OwnsArtifact(treasures.LastConsumed.Value, gear.Storage),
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

        private void ShowSlingTargets(bool inspect = false)
        {
            scouting = inspect;
            targetHint.text = inspect ? "Discernment | Choose a visible enemy | 3 Faith" : "David's Sling | Select a regular enemy";
            foreach (var old in slingButtons.Values) Destroy(old.gameObject);
            slingButtons.Clear();
            slingTargets.gameObject.SetActive(true);
            foreach (var enemy in run.Encounters.All.Where(e => inspect ? ScoutEligible(e) : SlingEligible(e)))
            {
                var target = enemy;
                var button = AddButton($"Target {enemy.Enemy}", slingTargets, 0, 0, () => { if (inspect) InspectEnemy(target); else ShootSling(target); });
                button.GetComponentInChildren<TMP_Text>(true).text = enemy.Scouted ? $"Lv {enemy.Level}" : inspect ? "Read" : "Target";
                var rect = (RectTransform)button.transform;
                rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
                rect.sizeDelta = new Vector2(68, 35);
                slingButtons.Add(enemy, button);
            }
            PositionSlingTargets();
            if (slingButtons.Count > 0) EventSystem.current?.SetSelectedGameObject(slingButtons.Values.First().gameObject);
        }

        private void PositionSlingTargets()
        {
            if (slingTargets == null || !slingTargets.gameObject.activeSelf) return;
            foreach (var entry in slingButtons)
            {
                entry.Value.gameObject.SetActive(scouting?ScoutEligible(entry.Key):SlingEligible(entry.Key));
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
            enemy.RevealProfile();
            enemy.Rewarded = true;
            int previous = run.HeroLevel;
            score = BoardRun.ProgressionAward(score);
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
