using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private static readonly string[] GuideCategories =
        {
            "Getting started", "Questions & XP", "Combat & Faith", "Gear & repairs", "Exploration & saves"
        };

        private static readonly HeroOccupation[] GuideHeroes =
        {
            HeroOccupation.FutureWarrior, HeroOccupation.ProdigalSon, HeroOccupation.Archaeologist,
            HeroOccupation.Minister, HeroOccupation.BibleScholar, HeroOccupation.Psalmist, HeroOccupation.Watchman
        };

        private RectTransform gameGuide;
        private Button guideMenuButton, guideBack;
        private Button[] guideSections;
        private TMP_Text guideHeading, guideBody;
        private ScrollRect guideScroll;
        private int guideSection;

        private bool GuideIsOpen => gameGuide && gameGuide.gameObject.activeInHierarchy;

        private void CreateGameGuide(RectTransform overlay)
        {
            gameGuide = AddPanel("Game guide", overlay, Vector2.zero, Vector2.one);
            DrawGuide(gameGuide, false);
            gameGuide.gameObject.SetActive(false);
        }

        private void DrawGuideLayoutPreview(RectTransform frame)
        {
            DrawGuide(frame, true);
            MakePreviewInert(frame);
        }

        private void DrawGuide(RectTransform frame, bool preview)
        {
            frame.GetComponent<Image>().color = new Color32(36, 25, 17, 255);
            RpgUi.Frame(frame, RpgUi.Gold);
            GearText(frame, "Guide title", .035f, .90f, .76f, .985f, 30).text = "Game guide";
            var back = AddButton("Back to menu", frame, .775f, .97f, preview ? () => {} : CloseGameGuide, .91f, .974f);
            var sections = new Button[GuideCategories.Length + GuideHeroes.Length];
            GearText(frame, "Game topics", .027f, .843f, .279f, .895f, 18).text = "HOW TO PLAY";
            GearText(frame, "Hero topics", .027f, .461f, .279f, .506f, 18).text = "HEROES";
            for (int i = 0; i < sections.Length; i++)
            {
                int section = i;
                bool isHero = i >= GuideCategories.Length;
                int row = isHero ? i - GuideCategories.Length : i;
                float top = (isHero ? .458f : .833f) - .060f * row;
                string name = isHero ? HeroOccupations.Name(GuideHeroes[row]) : GuideCategories[row];
                sections[i] = AddButton(name, frame, .028f, .280f, () =>
                {
                    if (!preview) SelectGuideSection(section);
                }, top - .054f, top);
            }
            var heading = GearText(frame, "Article title", .31f, .817f, .966f, .896f, 26);
            var scroll = InventoryReading(frame, "Guide article", .32f, .051f, .961f, .801f, out var body);
            body.fontSize = 22;
            heading.text = GuideCategories[0];
            body.text = GuideArticle(0);
            if (preview) return;
            guideBack = back;
            guideSections = sections;
            guideHeading = heading;
            guideBody = body;
            guideScroll = scroll;
        }

        private void OpenGameGuide()
        {
            if (!MenuIsOpen || !menuOptions.activeSelf) return;
            menuOptions.SetActive(false);
            gameGuide.gameObject.SetActive(true);
            PlaceCombatFrame(gameGuide, LayoutPart.Guide);
            SelectGuideSection(guideSection);
        }

        private void CloseGameGuide()
        {
            gameGuide.gameObject.SetActive(false);
            menuOptions.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(guideMenuButton.gameObject);
        }

        private void SelectGuideSection(int section)
        {
            guideSection = section;
            guideHeading.text = section < GuideCategories.Length ? GuideCategories[section]
                : HeroOccupations.Name(GuideHeroes[section - GuideCategories.Length]);
            guideBody.text = GuideArticle(section);
            guideScroll.StopMovement();
            Canvas.ForceUpdateCanvases();
            guideScroll.verticalNormalizedPosition = 1f;
            var scrollbar = guideScroll.verticalScrollbar;
            bool canScroll = scrollbar.gameObject.activeInHierarchy;
            for (int i = 0; i < guideSections.Length; i++)
            {
                RpgUi.StyleButton(guideSections[i], primary: i == section);
                SetExitNavigation(guideSections[i], i > 0 ? guideSections[i - 1] : guideBack,
                    i + 1 < guideSections.Length ? guideSections[i + 1] : guideBack,
                    null, canScroll ? scrollbar : guideBack);
            }
            SetExitNavigation(scrollbar, null, null, guideSections[section], guideBack);
            SetExitNavigation(guideBack, null, canScroll ? scrollbar : guideSections[section], guideSections[section]);
            EventSystem.current?.SetSelectedGameObject(guideSections[section].gameObject);
        }

        private static string GuideArticle(int section)
        {
            if (section >= GuideCategories.Length)
                return HeroGuide(GuideHeroes[section - GuideCategories.Length]);

            return section switch
            {
                0 => "<b>What is Invisible Wars?</b>\nA solo campaign through biblical adventures. Roll and choose a road, explore, then answer KJV Bible questions to attack, defend and use skills. The developed campaign currently runs from Genesis to Mount Nebo.\n\n"
                    + "<b>What should I do first?</b>\nChoose a hero whose play style suits you. Enter a fight with HP, Faith and a usable piece of armor. Inspect an enemy before choosing which threat to remove. Choose the difficulty you can answer reliably.\n\n"
                    + "<b>Where are my abilities?</b>\nOpen Character to see your hero’s abilities, equipment and carried items. Specials and Reactions show the choices for the current phase. The hero pages in this guide cover future unlocks through level 15.\n\n"
                    + "<b>How do I move the windows?</b>\nOpen Menu → Arrange UI to select a window, drag its preview and adjust its size. The Game guide has its own entry.",
                1 => "<b>How do questions affect combat?</b>\nCorrect answers resolve your chosen action. Some attacks then check Guard, evasion or special accuracy. Harder tiers give stronger checks or effects and score more, but spending longer on a question lowers its time bonus.\n\n"
                    + "<b>How do I level up?</b>\nCampaign score is XP. Correct timed answers and qualifying victories are the main sources. Character shows your next threshold. Level 15 starts at 335,000 XP. A fast win typically uses fewer questions, while a drawn-out battle can cost HP and supplies.\n\n"
                    + "<b>Why is a difficulty or topic missing?</b>\nOrdinary combat seeks fresh cards from the current board first, earlier boards next and the general bank last. The chapter and question context determine eligibility. A card counts as seen when it appears, even if you answer incorrectly. Restarting a board can make cards from that attempt available again.",
                2 => "<b>Who acts next?</b>\nCheck the initiative ribbon and enemy intents. The order can change between rounds. One shared defense question normally resolves the incoming enemy phase. Removing a dangerous attacker or an enemy protecting others can save multiple later defenses.\n\n"
                    + "<b>Guard and Soak</b>\nGuard helps determine whether a physical attack connects. Soak subtracts damage after a hit. The Soak beside an enemy’s Guard is that opponent’s. Some powers bypass particular protections. Inspect the action to see which.\n\n"
                    + "<b>Block, Dodge and Parry</b>\nBlock reduces incoming damage. Dodge can avoid eligible strikes, and ordinary projectiles generally call for Block. Some heroes can Parry a selected melee attacker and try for a counter. A correct answer can still leave damage to take.\n\n"
                    + "<b>How do I regain Faith?</b>\nOrdinary correct attacks generally earn 0/1/2/3 Faith from Easy through Very Hard, and an eligible shared defense can earn 1. Costs, curse, skills and capacity can change that. Check the Pouch for recovery supplies. Reserve abilities can reduce current and maximum Faith.\n\n"
                    + "<b>What is Fear?</b>\nFear powers enemy specials, which can disrupt questions or skills. Inspect preparations and use interrupts, control or a quick takedown where applicable.",
                3 => "<b>Why is my armor wearing out?</b>\nOrdinary armor absorbs 1 damage from a hit while it has durability. Each point absorbed usually costs one durability. Several attackers can wear armor during one shared defense. " +
                    $"Starting durability by rank is {GearPiece.Durability(0)}/{GearPiece.Durability(1)}/{GearPiece.Durability(2)}/{GearPiece.Durability(3)}/{GearPiece.Durability(4)}.\n\n"
                    + "<b>How do backpacks work?</b>\nSmall, medium and large packs add 2, 4 or 6 slots for distinct regular item types. A larger pack replaces the old one and keeps all packed stacks. Merchants carry small packs from Genesis and medium packs from Jacob &amp; Esau. Large packs can rarely drop from Moses onward. Arrange stacks in the Pouch between encounters. The Bible Scholar starts with a small pack and keeps a separate pack slot for one treasure.\n\n"
                    + "<b>How do I keep my gear usable?</b>\nCarry up to two spare armor pieces and swap them in Equipment. If both spare slots are full, equip the armor you just found and leave the old piece, or pass on the find. A Repair Kit restores 6–12 durability on the map. In battle it restores half that amount, rounded up, and spends your attack. A settlement quotes a full repair for one piece at 2 durability per silver, rounded up. Examine armor traits for extra durability, reduced wear, resistance or initiative.\n\n"
                    + "<b>When should I use a supply?</b>\nPress I when Items are available to open the Pouch. Press I again to close it. The Pouch lists where each item works. Bread, Cruse of Water and Oil and Wine scale with your maximum HP or available Faith. Shops sell them one serving at a time. Using recovery in battle spends your attack.\n\n"
                    + "<b>How do I use a tent?</b>\nChoose your active tent in Search / Rest. One tent improves a rest at a time, and you keep the other tents you own. A successful full rest restores 25%, 50% or 85% HP and Faith by tier. Patrols can interrupt that recovery.",
                4 => "<b>How do I choose a route?</b>\nRoll, select a road at junctions and confirm your route. On exploration boards, double-click a discovered space to walk there within your remaining moves. Double-click the end of a planned route to follow it. Explore side paths for chests, resources and optional encounters. Patrols can interrupt travel. Chapter mechanics may change how you move or what you need to do next.\n\n"
                    + "<b>How do I look around the map?</b>\nHold the left mouse button and drag the map. Right-click the map to return to the hero. On exploration boards, use the mouse wheel to zoom.\n\n"
                    + "<b>What are inns and altars for?</b>\nVisit an inn for rest or services where available. An optional field altar can draw enemies and require defense. Check the objective and use the defense controls to decide what to protect.\n\n"
                    + "<b>What happens when I reload or reset?</b>\nCampaign saves normally resume at a board checkpoint. Reset Board restarts the current adventure from its entry and discards progress made since that checkpoint. The game can retain question history from completed boards and use it to avoid repeats."
                    + "\n\n<b>Is Mount Nebo the end?</b>\nIt is the end of the currently developed boards. The level 15 abilities are intended for later campaign content.",
                _ => throw new ArgumentOutOfRangeException(nameof(section))
            };
        }
    }
}
