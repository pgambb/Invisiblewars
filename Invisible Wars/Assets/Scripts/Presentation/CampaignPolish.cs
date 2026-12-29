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
        private ScrollRect creditsScroll;
        private RectTransform creditsLinks;
        private Button creditsReturn;
        private Button creditsRollToggle;
        private bool creditsFromTitle;
        private bool creditsRolling;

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

            rewardPanel = CampaignPage(screen, LayoutPart.Found);
        }

        private bool TryOfferUpgrade(int chance, Action<string> next)
        {
            if (Random.Range(0, 100) >= chance) return false;
            int level = run.HeroLevel;
            bool weapon = Random.Range(0, 2) == 0;
            int ceiling = weapon ? (level >= 15 ? 4 : level >= 10 ? 3 : level >= 5 ? 2 : 1)
                : (level >= 10 ? 4 : level >= 6 ? 3 : level >= 3 ? 2 : 1);
            foundGear = new GearPiece { weapon = weapon, rank = Random.Range(1, ceiling + 1) };
            if (!weapon) foundGear.resistance = (ChestResistance)Random.Range(1, (int)ChestResistance.Heavy + 1);
            var worn = gear.Worn(weapon);
            if (worn.Equals(foundGear)) return false;
            rewardNext = next;
            acknowledgeReward = () => next("You passed up the equipment.");
            bool room = gear.Storage.FreeSlotFor(foundGear) >= 0;
            bool keep = HeroGear.Removable(worn);
            bool discard = !weapon && !room && keep;
            string outcome = discard ? "No spare armor space. Equipping this leaves your worn armor behind."
                : !room ? "No room to carry this piece." : keep ? "Your current piece will move to carried gear." : "Replaces your starting gear.";
            keepForInn.interactable = room;
            equipWeapon.interactable = room || !keep || discard;
            equipWeapon.GetComponentInChildren<TMP_Text>(true).text = discard ? "Equip & leave old" : "Equip";
            ShowGearArt(discoveryIcon,foundGear);
            discoveryName.text = foundGear.Label(occupation);
            ShowReward("Equipment found", $"{(weapon ? "" : $"{foundGear.MaxHP} HP · {foundGear.Trait}")}\nWearing: {worn.Label(occupation)}\n{outcome}", true);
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
            if (!treasures.OwnsArtifact(item)) return false;
            int silver = CampaignLoot.ExcessItemSilver(item);
            int before = campaignLoot.Silver;
            campaignLoot.ChangeSilver(silver);
            LogSilverChange("duplicate", before, $"item={item} position={run.Position}");
            reward = $"+{silver} silver";
            return true;
        }

        private void ShowItemReward(Treasure item, string source, Action<string> next = null)
        {
            next ??= ResumeBoard;
            if (ConvertDuplicate(item, out var reward)) { next($"{source} {reward}"); return; }
            LogGenesis("item-offered", $"{item} | {run.Position}");
            acknowledgeReward = () => OfferLoot(item, source, next, announced: true);
            SupplyArt(discoveryIcon, item);
            discoveryName.text = TreasureInventory.Name(item);
            if (TreasureInventory.IsBackpackUpgrade(item))
                ShowReward("Backpack found", $"{source}\n{TreasureInventory.Description(item)}", false);
            else
                ShowReward("Item found", source, false);
        }

        private void ShowReward(string heading, string details, bool upgrade)
        {
            SignalDiscovery();
            boardPanel.SetActive(false);
            rewardHeadline.text = heading;
            rewardDetails.text = details.Trim();
            discoveryCapacity.text = PouchLabel;
            if (upgrade && !foundGear.weapon)
                discoveryCapacity.text = $"Spare armor {gear.Storage.CarriedArmorCount}/{GearStorage.SpareArmorLimit}";
            discoveryIcon.enabled = discoveryIcon.texture != null;
            RpgUi.Place((RectTransform)rewardContinue.transform, upgrade ? .665f : .323f, .071f, upgrade ? .94f : .677f, .245f);
            equipWeapon.gameObject.SetActive(upgrade);
            keepForInn.gameObject.SetActive(upgrade);
            rewardContinue.GetComponentInChildren<TMP_Text>(true).text = upgrade ? "Pass" : "Continue";
            bool replacingAtCapacity = upgrade && !foundGear.weapon && gear.Storage.FreeSlotFor(foundGear) < 0
                && HeroGear.Removable(gear.Worn(false));
            StartCoroutine(BurstReward(upgrade && equipWeapon.interactable && !replacingAtCapacity ? equipWeapon : rewardContinue));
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
            bool leftWornArmor = false;
            if (!equip || HeroGear.Removable(worn))
            {
                int free = storage.FreeSlotFor(foundGear);
                if (free >= 0)
                {
                    storage.Put(free, equip ? worn : foundGear);
                    gear = gear.WithStorage(storage);
                }
                else if (equip && !foundGear.weapon) leftWornArmor = true;
                else return;
            }
            if (equip)
            {
                gear = gear.Equip(foundGear);
                boardActors?.SetOccupation(occupation, EquippedCombatClip);
            }
            var next = rewardNext;
            CloseReward();
            next((equip ? "Equipped " : "Packed: ") + foundGear.Label(occupation) + "." +
                (leftWornArmor ? " Left the previous armor behind." : ""));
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
            viewport.GetComponent<Image>().color = Color.clear;
            viewport.gameObject.AddComponent<RectMask2D>();
            var content = new GameObject("Credits content", typeof(RectTransform)).GetComponent<RectTransform>();
            content.SetParent(viewport, false);
            content.anchorMin = new Vector2(0.06f, 1f);
            content.anchorMax = new Vector2(0.94f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.sizeDelta = Vector2.zero;
            content.anchoredPosition = Vector2.zero;
            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(0, 0, 20, 32);
            layout.spacing = 16f;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            creditsScroll = viewport.gameObject.AddComponent<ScrollRect>();
            creditsScroll.viewport = viewport;
            creditsScroll.content = content;
            creditsScroll.horizontal = false;
            creditsScroll.movementType = ScrollRect.MovementType.Clamped;
            creditsScroll.inertia = false;
            creditsScroll.scrollSensitivity = 48f;

            var track = AddPanel("Credits scrollbar", panel, new Vector2(0.85f, 0.17f), new Vector2(0.85f, 0.94f));
            track.sizeDelta = new Vector2(14f, 0f);
            track.GetComponent<Image>().color = RpgUi.Deep;
            var thumb = AddPanel("Thumb", track, Vector2.zero, Vector2.one);
            thumb.GetComponent<Image>().color = RpgUi.Gold;
            var scrollbar = track.gameObject.AddComponent<Scrollbar>();
            scrollbar.handleRect = thumb;
            scrollbar.targetGraphic = thumb.GetComponent<Image>();
            scrollbar.direction = Scrollbar.Direction.BottomToTop;
            creditsScroll.verticalScrollbar = scrollbar;

            AddCreditsText(content, "Contributors",
                "<size=42><b>INVISIBLE WARS</b></size>\n\n\n" +
                "Created by\n<b>Peter Gamble</b>\n\n\n" +
                "Game concept and design\n<b>Peter Gamble</b>\n\n\n" +
                "<size=34><b>Creative Contributors & Playtesters</b></size>\n\n" +
                "<size=30><b>Sarah Gamble</b></size>\n" +
                "Adventure board concepts, story development, character ability ideas, gameplay feedback and playtesting.\n\n" +
                "<size=30><b>Drubles</b></size>\n" +
                "Creative direction, gameplay design and feedback, character development, spiritual themes, the Armor of God concept and playtesting.");

            creditsLinks = new GameObject("Drubles social links", typeof(RectTransform), typeof(LayoutElement))
                .GetComponent<RectTransform>();
            creditsLinks.SetParent(content, false);
            creditsLinks.GetComponent<LayoutElement>().preferredHeight = 48f;
            var youtube = AddCreditsLink("YouTube", "https://www.youtube.com/@drubles_1", 0.17f, 0.38f);
            var twitch = AddCreditsLink("Twitch", "https://www.twitch.tv/drubles_64", 0.395f, 0.605f);
            var tiktok = AddCreditsLink("TikTok", "https://www.tiktok.com/@drubles4", 0.62f, 0.83f);

            AddCreditsText(content, "Production credits",
                "<size=34><b>Playtesters</b></size>\n\n<b>Kelly Dierker</b>\n<b>Josh Dierker</b>\n\n\n" +
                "Creative Ideas\n<b>Drew Bowels</b>\n\n\n" +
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
                "Built with Unity\n\n\nThank you for playing!\n\n" + CopyrightNotice + "\n\n\n" +
                "<size=34><b>Special Thanks</b></size>\n\n<size=30><b>Jesus Christ</b></size>\n" +
                "For all He has done in our lives and for making this game possible.");
            creditsReturn = AddButton("Return to title", panel, 0.38f, 0.62f, CloseCredits, 0.045f, 0.13f);
            creditsRollToggle = AddButton("Pause roll", panel, 0.16f, 0.35f,
                () => SetCreditsRolling(!creditsRolling), 0.045f, 0.13f);
            SetExitNavigation(creditsReturn, youtube, null, creditsRollToggle, scrollbar);
            SetExitNavigation(creditsRollToggle, youtube, null, null, creditsReturn);
            SetExitNavigation(scrollbar, null, null, creditsReturn);
            SetExitNavigation(youtube, scrollbar, creditsReturn, null, twitch);
            SetExitNavigation(twitch, scrollbar, creditsReturn, youtube, tiktok);
            SetExitNavigation(tiktok, scrollbar, creditsReturn, twitch);
            creditsPanel.SetActive(false);
        }

        private void AddCreditsText(RectTransform content, string label, string copy)
        {
            var text = AddText(label, content, Vector2.zero, Vector2.one);
            text.enableAutoSizing = false;
            text.fontSize = 26;
            text.color = new Color32(242, 229, 204, 255);
            text.alignment = TextAlignmentOptions.Top;
            text.text = copy;
        }

        private Button AddCreditsLink(string label, string url, float left, float right)
        {
            return AddButton(label, creditsLinks, left, right, () =>
            {
                SetCreditsRolling(false);
                Application.OpenURL(url);
            }, 0f, 1f);
        }

        private void ShowCredits(bool fromTitle = false)
        {
            creditsFromTitle = fromTitle;
            if (fromTitle) mainTitleMenu.SetActive(false);
            creditsPanel.transform.SetAsLastSibling();
            creditsPanel.SetActive(true);
            creditsRollToggle.gameObject.SetActive(!fromTitle && !reduceStoryMotion);
            SetCreditsRolling(creditsRollToggle.gameObject.activeSelf);
            Canvas.ForceUpdateCanvases();
            creditsScroll.StopMovement();
            creditsScroll.verticalNormalizedPosition = 1f;
            EventSystem.current?.SetSelectedGameObject(creditsReturn.gameObject);
            StartCoroutine(ScrollCredits());
        }

        private void SetCreditsRolling(bool rolling)
        {
            creditsRolling = rolling;
            creditsRollToggle.GetComponentInChildren<TMP_Text>().text = rolling ? "Pause roll" : "Resume roll";
        }

        private void CloseCredits()
        {
            creditsPanel.SetActive(false);
            if (creditsFromTitle)
            {
                ShowTitleMenu();
                EventSystem.current?.SetSelectedGameObject(titleCreditsButton.gameObject);
            }
            else
                ReturnToTitle();
        }

        private IEnumerator ScrollCredits()
        {
            var content = creditsScroll.content;
            var viewport = creditsScroll.viewport;
            float closingHold = 0f;
            GameObject lastSelection = null;
            while (creditsPanel.activeSelf)
            {
                yield return null;
                if (!creditsPanel.activeSelf) yield break;
                var selected = EventSystem.current?.currentSelectedGameObject;
                if (selected != lastSelection)
                {
                    lastSelection = selected;
                    if (selected != null && selected.transform.IsChildOf(creditsLinks))
                    {
                        SetCreditsRolling(false);
                        float top = -(creditsLinks.localPosition.y + creditsLinks.rect.yMax);
                        float bottom = -(creditsLinks.localPosition.y + creditsLinks.rect.yMin);
                        float reveal = Mathf.Clamp(content.anchoredPosition.y, bottom - viewport.rect.height, top);
                        content.anchoredPosition = new Vector2(0f, Mathf.Max(0f, reveal));
                    }
                    else if (selected == creditsScroll.verticalScrollbar.gameObject)
                        SetCreditsRolling(false);
                }

                if (!creditsRolling || !Application.isFocused)
                {
                    closingHold = 0f;
                    continue;
                }

                float end = Mathf.Max(0f, content.rect.height - viewport.rect.height);
                float next = Mathf.Min(end, content.anchoredPosition.y + 54f * Time.unscaledDeltaTime);
                content.anchoredPosition = new Vector2(0f, next);
                closingHold = next >= end ? closingHold + Time.unscaledDeltaTime : 0f;
                if (closingHold >= 6f)
                {
                    CloseCredits();
                    yield break;
                }
            }
        }
    }
}
