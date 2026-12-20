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
        private const int CacheUpgradeChance = 30;
        private const int DropUpgradeChance = 25;
        private HeroGear gear;
        private readonly HashSet<string> namedLocations = new HashSet<string>(StringComparer.Ordinal);
        private TMP_Text locationLabel;
        private TMP_Text pouchHeading;
        private GameObject rewardPanel;
        private RectTransform rewardEffects;
        private Image[] rewardSparks;
        private TMP_Text rewardHeadline;
        private TMP_Text rewardDetails;
        private Button rewardContinue;
        private Button equipWeapon;
        private Button keepForInn;
        private GearPiece foundGear;
        private Action<string> rewardNext;
        private Action acknowledgeReward;
        private GameObject creditsPanel;
        private RectTransform creditsText;
        private Button creditsReturn;

        private void CreateLocationDisplay(RectTransform controls)
        {
            foreach (var label in spaces[0].parent.GetComponentsInChildren<TextMeshPro>())
            {
                namedLocations.Add(label.text);
                var backing = label.transform.parent.Find(label.text + " Label Back");
                if (backing != null)
                    backing.gameObject.SetActive(false);
                label.gameObject.SetActive(false);
            }
            locationLabel = DockText("Current location", controls, 0.325f, 0.75f, 0.752f, 0.94f, 17f, RpgUi.Gold);
            locationLabel.alignment = TextAlignmentOptions.Midline;
        }

        private void ShowLocation(BoardSpace space)
        {
            string name = spaces[(int)space].name;
            if (BoardRun.UsesExploration(chapter))
            {
                locationLabel.text = System.Array.IndexOf(run.ChestSpaces, space) >= 0 ? (run.EdenChestAvailable ? "Treasure chest" : "Open chest")
                    : chapter == BoardChapter.Genesis && space == BoardSpace.Treasure ? "Trail" : name;
                locationLabel.gameObject.SetActive(true);
                return;
            }
            if (chapter is BoardChapter.Joseph or BoardChapter.Moses or BoardChapter.Wilderness)
            {
                locationLabel.text = chapter == BoardChapter.Moses && run.SeaOpened
                    ? $"{name} | {spiritsDefeated}/3 spirits defeated" : name;
                locationLabel.gameObject.SetActive(true);
                return;
            }
            if (chapter == BoardChapter.Jacob && space is (BoardSpace.Start or BoardSpace.Fork or BoardSpace.UpperRoute or
                BoardSpace.LowerRoute or BoardSpace.Rejoin or BoardSpace.JabbokBank or BoardSpace.Boss or BoardSpace.Inn or BoardSpace.Treasure) ||
                namedLocations.Contains(name))
                locationLabel.text = name;
            locationLabel.gameObject.SetActive(locationLabel.text.Length > 0);
        }

        private void CreateRewardPanel(Transform screen)
        {
            rewardEffects = AddPanel("Reward sparks", screen, Vector2.zero, Vector2.one);
            var effectsBackground = rewardEffects.GetComponent<Image>();
            effectsBackground.enabled = false;
            rewardSparks = new Image[24];
            for (int i = 0; i < rewardSparks.Length; i++)
            {
                var spark = new GameObject("Spark", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                spark.transform.SetParent(rewardEffects, false);
                spark.raycastTarget = false;
                rewardSparks[i] = spark;
            }
            rewardEffects.gameObject.SetActive(false);

            var overlay = AddPanel("Item found", screen, Vector2.zero, Vector2.one);
            overlay.GetComponent<Image>().color = new Color32(9, 14, 24, 110);
            rewardPanel = overlay.gameObject;
            var panel = AddPanel("Reward", overlay, new Vector2(0.22f, 0.27f), new Vector2(0.78f, 0.73f));
            rewardHeadline = AddText("Reward title", panel, new Vector2(0.06f, 0.73f), new Vector2(0.94f, 0.96f));
            rewardHeadline.color = new Color32(255, 214, 128, 255);
            rewardHeadline.fontStyle = FontStyles.Bold;
            rewardHeadline.fontSizeMax = 36;
            rewardDetails = AddText("Reward details", panel, new Vector2(0.06f, 0.29f), new Vector2(0.94f, 0.71f));
            equipWeapon = AddButton("Equip", panel, .05f, .48f, () => AcceptGear(true), .17f, .28f);
            keepForInn = AddButton("Take to inn", panel, .52f, .95f, () => AcceptGear(false), .17f, .28f);
            rewardContinue = AddButton("Continue", panel, 0.30f, 0.70f, ContinueReward, 0.035f, 0.145f);
            rewardPanel.SetActive(false);
        }

        private bool TryOfferUpgrade(int chance, Action<string> next)
        {
            if (Random.Range(0, 100) >= chance) return false;
            int level = run.HeroLevel;
            bool weapon = Random.Range(0, 2) == 0;
            int ceiling = weapon ? (level >= 15 ? 4 : level >= 10 ? 3 : level >= 5 ? 2 : 1)
                : (level >= 10 ? 4 : level >= 6 ? 3 : level >= 3 ? 2 : 1);
            foundGear = new GearPiece { weapon = weapon, rank = Random.Range(1, ceiling + 1) };
            if (!weapon && Random.Range(0, 2) == 0)
                foundGear.resistance = Random.Range(0, 2) == 0 ? ChestResistance.Burn : ChestResistance.Poison;
            var worn = gear.Worn(weapon);
            if (worn.Equals(foundGear)) return false;
            rewardNext = next;
            acknowledgeReward = () => next("You passed up the equipment.");
            bool saveOld = !gear.Storage.carrying && worn.rank > 0;
            string outcome = saveOld ? "Equip sends your old piece to the inn parcel." :
                "Equip replaces your current piece. The old piece is left behind.";
            if (gear.Storage.carrying) outcome += " Your inn parcel is full.";
            keepForInn.interactable = !gear.Storage.carrying;
            ShowReward("Equipment found", $"Found: {foundGear.Label(occupation)}\nWearing: {worn.Label(occupation)}\n{outcome}", true);
            return true;
        }

        private void ShowVictoryRewards(Treasure? item, string summary, int upgradeChance, Action<string> next)
        {
            void Finish(string gearResult)
            {
                string source = string.IsNullOrEmpty(gearResult) ? summary : $"{summary} {gearResult}";
                if (item.HasValue)
                    ShowItemReward(item.Value, source, next);
                else
                    next(source);
            }

            if (!TryOfferUpgrade(upgradeChance, Finish))
                Finish(string.Empty);
        }

        private bool ConvertDuplicate(Treasure item, out string reward)
        {
            reward = "";
            if (!treasures.OwnsArtifact(item, gear.Storage)) return false;
            int silver = CampaignLoot.SellPrice(item);
            campaignLoot.ChangeSilver(silver);
            reward = $"+{silver} silver";
            return true;
        }

        private void ShowItemReward(Treasure item, string source, Action<string> next = null)
        {
            next ??= ResumeBoard;
            if (ConvertDuplicate(item, out var reward)) { next($"{source} {reward}"); return; }
            LogGenesis("item-offered", $"{item} | {run.Position}");
            acknowledgeReward = () => OfferLoot(item, source, next, announced: true);
            ShowReward("Item found", TreasureInventory.Name(item) + "\n" + source, false);
        }

        private void ShowReward(string heading, string details, bool upgrade)
        {
            SignalDiscovery();
            boardPanel.SetActive(false);
            rewardHeadline.text = heading;
            rewardDetails.text = $"{details}\n\n{PouchLabel}";
            equipWeapon.gameObject.SetActive(upgrade);
            keepForInn.gameObject.SetActive(upgrade);
            rewardContinue.GetComponentInChildren<TMP_Text>(true).text = upgrade ? "Pass" : "Continue";
            StartCoroutine(BurstReward(upgrade ? equipWeapon : rewardContinue));
        }

        private IEnumerator BurstReward(Button focus)
        {
            rewardEffects.gameObject.SetActive(true);
            Vector3 point = boardCamera.WorldToScreenPoint(hero.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rewardEffects, point, null, out Vector2 center);
            for (float elapsed = 0; elapsed < 0.55f; elapsed += MenuIsOpen ? 0f : Time.unscaledDeltaTime)
            {
                float progress = elapsed / 0.55f;
                for (int i = 0; i < rewardSparks.Length; i++)
                {
                    var spark = rewardSparks[i];
                    float angle = i * 2.39996f;
                    float radius = (32f + i % 6 * 15f) * Mathf.Sqrt(progress);
                    var outward = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                    spark.rectTransform.anchoredPosition = center + outward * radius;
                    spark.rectTransform.localRotation = Quaternion.Euler(0f, 0f, i * 27f + progress * 120f);
                    spark.rectTransform.sizeDelta = Vector2.one * (4f + i % 4 * 3f) * (1f - progress * 0.8f);
                    spark.color = new Color(1f, i % 3 == 0 ? 0.43f : 0.84f, 0.25f, 1f - progress);
                }
                yield return null;
            }

            rewardEffects.gameObject.SetActive(false);
            rewardPanel.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(focus.gameObject);
        }

        private void AcceptGear(bool equip)
        {
            if (MenuIsOpen || !rewardPanel.activeSelf || rewardNext == null) return;
            var storage = gear.Storage;
            var worn = gear.Worn(foundGear.weapon);
            if (!equip && storage.carrying) return;
            if (!equip || !storage.carrying && worn.rank > 0)
            {
                storage.parcel = equip ? worn : foundGear;
                storage.carrying = true;
                gear = gear.WithStorage(storage);
            }
            if (equip)
            {
                gear = gear.Equip(foundGear);
                if (occupation is HeroOccupation.ProdigalSon or HeroOccupation.FutureWarrior) boardActors?.SetOccupation(occupation, EquippedCombatClip);
            }
            var next = rewardNext;
            CloseReward();
            next((equip ? "Equipped " : "Packed for the inn: ") + foundGear.Label(occupation) + ".");
        }

        private void ContinueReward()
        {
            var next = acknowledgeReward;
            CloseReward();
            next?.Invoke();
        }

        private void CloseReward()
        {
            rewardPanel.SetActive(false);
            rewardNext = null;
            acknowledgeReward = null;
        }

        private void CreateCredits(Transform screen)
        {
            var panel = AddPanel("Credits", screen, Vector2.zero, Vector2.one);
            panel.GetComponent<Image>().color = new Color32(16, 21, 35, 255);
            creditsPanel = panel.gameObject;
            var viewport = AddPanel("Credits window", panel, new Vector2(0.15f, 0.17f), new Vector2(0.85f, 0.94f));
            viewport.GetComponent<Image>().enabled = false;
            viewport.gameObject.AddComponent<RectMask2D>();
            var text = AddText("Game credits", viewport, new Vector2(0.06f, 0f), new Vector2(0.94f, 0f));
            text.enableAutoSizing = false;
            text.fontSize = 26;
            text.color = new Color32(242, 229, 204, 255);
            text.text = "<size=42><b>INVISIBLE WARS</b></size>\n\n\n" +
                "Created by\n<b>Peter Gamble</b>\n\n\n" +
                "Game concept and design\n<b>Peter Gamble</b>\n\n\n" +
                "Creative Ideas\n<b>Sarah Gamble</b>\n<b>Drew Bowels</b>\n\n\n" +
                "Development assistance\nCodex\n\n\n" +
                "<size=34><b>Voice Production</b></size>\n\n" +
                "<b>AI-Generated Voice Performances</b>\n" +
                "Character dialogue and narration generated using ElevenLabs.\n" +
                "www.elevenlabs.io\n\n\n" +
                "<size=34><b>Music</b></size>\n\n" +
                "Genesis\n<b>Power in the Blood</b>\nMusic by Lewis E. Jones\n\n" +
                "Noah\n<b>Eternal Father, Strong to Save</b>\nMusic by John Bacchus Dykes\n\n" +
                "Abraham\n<b>Standing on the Promises</b>\nMusic by Russell Kelso Carter\n\n" +
                "Jacob\n<b>Nearer, My God, to Thee</b>\nMusic by Lowell Mason\n\n" +
                "Joseph\n<b>Great Is Thy Faithfulness</b>\nMusic by William M. Runyan\n\n" +
                "Moses\n<b>Tell It to Jesus Alone</b>\nMusic by Edmund S. Lorenz\n\n" +
                "Wilderness Pursuit\n<b>On Jordan's Stormy Banks I Stand</b>\n" +
                "Promised Land tune, McIntosh setting\n\n" +
                "Where He Leads Me (NORRIS, John S. Norris) / Just As I Am (WOODWORTH, William B. Bradbury) - public-domain tunes; original instrumental arrangements\n" +
                "What the Earth Could Not Keep · Abide with Me (EVENTIDE) — William H. Monk, words by Henry Francis Lyte, instrumental arrangement\n" +
                "The Long Road to Beginnings · Be Thou My Vision (SLANE) — traditional Irish melody, instrumental arrangement\n\n" +
                "Bread for the Road · God of Our Fathers (NATIONAL HYMN) — George W. Warren, instrumental arrangement\n\n" +
                "Mount Nebo farewell (piano medley)\n<b>Come, Ye Sinners, Poor and Needy</b>\n" +
                "Restoration, from The Southern Harmony (1835)\n" +
                "<b>Nearer, My God, to Thee</b>\nMusic by Lowell Mason\n\n" +
                "Christmas board carols (instrumental arrangements)\nJoy to the World ? Away in a Manger\n" +
                "O Come, All Ye Faithful ? Silent Night\nThe First Noel ? We Three Kings ? Deck the Halls\n\n" +
                "Original game music\n<b>The First Gate</b>\nBoard Travel\nBattle Action\n" +
                "Bearer’s Lament (idol procession)\nBoss Assault\nBattle Victory\nBattle Defeat\n\n\n" +
                "Built with Unity\n\n\nThank you for playing!\n\n" + CopyrightNotice;
            creditsText = text.rectTransform;
            creditsText.pivot = new Vector2(0.5f, 1f);
            creditsReturn = AddButton("Return to title", panel, 0.38f, 0.62f, ReturnToTitle, 0.045f, 0.13f);
            creditsPanel.SetActive(false);
        }

        private void ShowCredits()
        {
            creditsText.anchoredPosition = Vector2.zero;
            creditsPanel.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(creditsReturn.gameObject);
            StartCoroutine(ScrollCredits());
        }

        private IEnumerator ScrollCredits()
        {
            var viewport = (RectTransform)creditsText.parent;
            Canvas.ForceUpdateCanvases();
            var text = creditsText.GetComponent<TMPro.TMP_Text>();
            float height = text.GetPreferredValues(text.text, creditsText.rect.width, Mathf.Infinity).y;
            creditsText.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height + 24f);
            float end = viewport.rect.height + creditsText.rect.height;
            while (creditsText.anchoredPosition.y < end)
            {
                if (!MenuIsOpen)
                    creditsText.anchoredPosition += Vector2.up * (54f * Time.unscaledDeltaTime);
                yield return null;
            }
            ReturnToTitle();
        }
    }
}
