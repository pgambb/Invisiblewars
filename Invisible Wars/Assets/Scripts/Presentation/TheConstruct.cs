using System;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private static bool constructFighting;
        private static int constructRules;
        private const int PlaytestRules = 3;
        private static bool playtestQuestions;
        private static int fixtureSeedIndex;
        private static bool UseFixtureSeed => constructFighting && constructRules != 0 && fixtureSeedIndex != 0;
        private bool RealConstructQuestions => constructFighting && battle?.Playtest == true && playtestQuestions;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetConstructSession() => constructFighting = false;

#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
        private static bool ConstructPlayer =>
#if UNITY_EDITOR
            UnityEditor.SessionState.GetBool("InvisibleWars.PlayConstruct", false);
#else
            true;
#endif
#endif
        private static HeroOccupation constructHero;
        private static BoardChapter constructChapter;
        private static int constructLevel = 1, constructEnemyLevel = 1, opponentIndex;
        private static int shieldStyle;
        private static int weaponRank, armorRank, resistanceIndex, skillChoice, giftIndex, packItem;
        private RectTransform constructMenu;
        private readonly BibleQuestion[] simulatedQuestions = new BibleQuestion[4];
        private readonly System.Collections.Generic.List<Action> constructRefresh = new();
        private Button constructStart;
        private static readonly string[] ConstructBosses = { "Fallen Angel", "Cinder Herald", "False Witness", "Sower of Strife",
            "The Grief Bearer", "Last Camp Commander", "The Accuser of Nebo" };

        private static string[] ConstructRoster()
        {
            string[] normal = constructChapter switch
            {
                BoardChapter.Moses => new[] { "Egyptian Guard", "Egyptian Archer", "Egyptian Chariot" },
                BoardChapter.Wilderness => Enumerable.Range(0, WildNames.Length).Select(WildName).ToArray(),
                _ => BoardEncounters.RosterFor(constructChapter).Select(e => e.ToString()).ToArray()
            };
            if (constructChapter == BoardChapter.Noah) normal = normal.Concat(new[] { "Night Pickpocket" }).ToArray();
            return normal.Concat(new[] { ConstructBosses[(int)constructChapter], "Spirit of the Grove", "Idol Bearer", "Altar Siege" })
                .Concat(constructChapter == BoardChapter.Jacob ? new[] { "Jabbok Angel" } : Array.Empty<string>()).ToArray();
        }
        private static string constructOpponent => ConstructRoster()[opponentIndex];

#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
        private void CreateConstructMenu(RectTransform cover)
        {
            constructMenu = AddPanel("The Construct", cover, new Vector2(.10f, .08f), new Vector2(.90f, .92f));
            RpgUi.Frame(constructMenu, RpgUi.Gold);
            AddText("Room", constructMenu, new Vector2(.05f, .87f), new Vector2(.95f, .98f)).text = "The Construct";
            Row(0, 0, "Character", () => HeroOccupations.Name(constructHero), d => constructHero = (HeroOccupation)Cycle((int)constructHero, d, Enum.GetValues(typeof(HeroOccupation)).Length));
            Row(0, 1, "Hero level", () => constructLevel.ToString(), d => constructLevel = 1 + Cycle(constructLevel - 1, d, 15));
            Row(0, 2, "Weapon", () => HeroOccupations.WeaponName(constructHero) + " +" + weaponRank, d => weaponRank = Cycle(weaponRank, d, 5));
            Row(0, 3, "Armor", () => HeroOccupations.ArmorName(constructHero) + " +" + armorRank, d => armorRank = Cycle(armorRank, d, 5));
            Row(0, 4, "Chest resistance", () => ((ChestResistance)resistanceIndex).ToString(), d => resistanceIndex = Cycle(resistanceIndex, d, 3));
            Row(1, 0, "Chapter", () => constructChapter.ToString(), d => { constructChapter = (BoardChapter)Cycle((int)constructChapter, d, 7); opponentIndex = 0; });
            Row(1, 1, "Opponent", () => System.Text.RegularExpressions.Regex.Replace(constructOpponent, "(?<=[a-z])(?=[A-Z])", " "), d => opponentIndex = Cycle(opponentIndex, d, ConstructRoster().Length));
            Row(1, 2, "Enemy level", () => constructEnemyLevel.ToString(), d => constructEnemyLevel = 1 + Cycle(constructEnemyLevel - 1, d, 15));
            Row(1, 3, "First advanced skill", () => AdvancedSkills.Name(ConstructSkill()), d => skillChoice = Cycle(skillChoice, d, 3));
            Row(1, 4, "Gift", () => SpiritGifts.Name((SpiritGift)giftIndex), d => giftIndex = Cycle(giftIndex, d, Enum.GetValues(typeof(SpiritGift)).Length));
            Row(0, 5, "Items", () => packItem == 0 ? "None" : packItem > TreasureInventory.Pool.Length
                ? "Oil and Wine x" + (packItem - TreasureInventory.Pool.Length + 1)
                : TreasureInventory.Name(TreasureInventory.Pool[packItem - 1]), d => packItem = Cycle(packItem, d, TreasureInventory.Pool.Length + 5));
            Row(1, 5, "Shield style", () => constructHero == HeroOccupation.FutureWarrior ? (shieldStyle == 0 ? "Kite" : "Round") : "Class defense", d => shieldStyle = Cycle(shieldStyle, d, 2));
            var rules = AddButton("Rules", constructMenu, .33f, .61f, () => { constructRules = Cycle(constructRules, 1, 5); foreach (var refresh in constructRefresh) refresh(); }, .035f, .13f);
            constructRefresh.Add(() => rules.GetComponentInChildren<TMPro.TMP_Text>().text = new[] { "Rules: Legacy", "Rules: Tabletop", "Tabletop: board-only Faith", "Tabletop Playtest", "Tabletop — Tactical Encounters" }[constructRules]);
            var seed = AddButton("Fixture seed", constructMenu, .03f, .28f, () => {
                fixtureSeedIndex = Cycle(fixtureSeedIndex, 1, 4);
                foreach (var refresh in constructRefresh) refresh();
            }, .885f, .97f);
            constructRefresh.Add(() => {
                seed.gameObject.SetActive(constructRules != 0);
                seed.GetComponentInChildren<TMPro.TMP_Text>().text = fixtureSeedIndex == 0 ? "Seed: Random" : $"Seed: {33 + fixtureSeedIndex}";
            });
            var questions = AddButton("Questions", constructMenu, .69f, .97f, () => {
                playtestQuestions = !playtestQuestions;
                foreach (var refresh in constructRefresh) refresh();
            }, .885f, .97f);
            constructRefresh.Add(() => {
                questions.gameObject.SetActive(constructRules >= PlaytestRules);
                questions.GetComponentInChildren<TMPro.TMP_Text>().text = playtestQuestions ? "Questions: Real" : "Questions: Simulated";
            });
            AddButton("Exit", constructMenu, .08f, .32f, QuitGame, .035f, .13f);
            constructStart = AddButton("Start mock battle", constructMenu, .62f, .92f, () => { if(constructRules==4||constructHero is HeroOccupation.Watchman or HeroOccupation.Psalmist){constructRules=4; OpenTacticalSetup();} else LaunchConstruct(); }, .035f, .13f);
            constructMenu.gameObject.SetActive(false);
        }
#endif
        private static AdvancedSkill ConstructSkill()
        {
            var pair = AdvancedSkills.For(constructHero);
            return skillChoice == 0 ? AdvancedSkill.None : skillChoice == 1 ? pair.First : pair.Second;
        }
        private static int Cycle(int value, int delta, int count) => (value + delta + count) % count;
        private void Row(int col, int row, string label, Func<string> value, Action<int> change)
        {
            float x = .035f + .49f * col, y = .76f - row * .118f;
            var field = AddText(label, constructMenu, new Vector2(x + .055f, y), new Vector2(x + .389f, y + .105f));
            constructRefresh.Add(() => field.text = label + "\n" + value());
            void Move(int d) { change(d); foreach (var refresh in constructRefresh) refresh(); }
            AddButton("<", constructMenu, x, x + .048f, () => Move(-1), y + .015f, y + .091f);
            AddButton(">", constructMenu, x + .393f, x + .441f, () => Move(1), y + .015f, y + .091f);
        }
        private void OpenConstructMenu()
        {
            foreach (var refresh in constructRefresh) refresh();
            constructMenu.gameObject.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(constructStart.gameObject);
        }
        private static void LaunchConstruct()
        {
            constructFighting = true;
            SceneManager.LoadScene(ChapterScene(constructChapter));
        }
        private static void ReturnToConstruct()
        {
            constructFighting = false;
            SceneManager.LoadScene(ChapterScene(BoardChapter.Genesis));
        }
        private BibleQuestion SimulatedQuestion(QuestionDifficulty tier) =>
            simulatedQuestions[(int)tier] ??= BibleQuestion.ConstructOutcome(tier);

        private void StartConstructBattle()
        {
            occupationBackdrop?.SetActive(false);
            occupation = constructHero;
            run.SimulationLevel = constructLevel;
            firstAdvancedSkill = ConstructSkill();
            spiritGift = (SpiritGift)giftIndex;
            treasures.Configure(constructLevel, occupation);
            if (packItem > TreasureInventory.Pool.Length)
            {
                for (int i=0; i<=packItem-TreasureInventory.Pool.Length; i++) treasures.TryAdd(Treasure.OilAndWine);
            }
            else if (packItem != 0) treasures.TryAdd(TreasureInventory.Pool[packItem - 1]);
            gear = new HeroGear(weaponRank, armorRank, 0, new EquipmentLoadout { roundShield = shieldStyle == 1 }, new GearStorage { chestResistance = (ChestResistance)resistanceIndex });
            warriorHealth = HeroMaxHealth;
            warriorFaith = BaseBoardFaith;
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
            if(constructRules==4){BeginTactics();return;}
#endif
            string name = constructOpponent;
            if (name == "Altar Siege") { run.RaiseAltar(); OpenSiege(); return; }
            if (name == ConstructBosses[(int)chapter]) { StartBattle(null); return; }
            if (name == "Jabbok Angel")
            {
                boardPanel.SetActive(false);
                angelOffer.SetActive(true);
                acceptAngelTrial.interactable = true;
                BeginAngelTrial();
                return;
            }
            bool grove = name == "Spirit of the Grove";
            bool bearer = name == "Idol Bearer";
            bool chariot = name == "Egyptian Chariot";
            BasicEnemy enemy;
            if (name == "Night Pickpocket") enemy = BasicEnemy.RopeCutter;
            else if (grove || bearer) enemy = BasicEnemy.FalseGuide;
            else if (chapter == BoardChapter.Wilderness) { wildEnemy = opponentIndex; enemy = WildFoes[wildEnemy]; }
            else if (chapter == BoardChapter.Moses) enemy = chariot ? BasicEnemy.ArmedInfiltrator : opponentIndex == 1 ? BasicEnemy.Bowman : BasicEnemy.Warrior;
            else enemy = (BasicEnemy)Enum.Parse(typeof(BasicEnemy), name);
            var special = grove ? FearSpecial.DarkGuard : chapter == BoardChapter.Wilderness && !bearer
                ? wildEnemy == 0 ? FearSpecial.PincerStrike : wildEnemy % 2 == 0 ? FearSpecial.CounterStrike : FearSpecial.Intimidation
                : FearSpecials.Draw(enemy, new System.Random(encounterSeed));
            if (chapter == BoardChapter.Genesis && special == FearSpecial.VenomArrow) special = FearSpecial.CriticalShot;
            var foe = new BoardEncounter(BoardSpace.Warrior, enemy, constructEnemyLevel, special, chariot);
            pendingThief = null;
            threatenedItem = stolenItem = null;
            if (name == "Night Pickpocket")
            {
                pendingThief = foe;
                threatenedItem = Treasure.LampOil;
                if (treasures.Count(Treasure.LampOil)==0) treasures.TryAdd(Treasure.LampOil);
            }
            if (grove) { groveSummoned = true; groveOpponent = foe; }
            StartBattle(foe);
        }
        private void FinishConstructBattle()
        {
            OpenBoardConfirmation(battle.Turn == BattleTurn.Victory ? "Mock battle won." : "Mock battle lost.",
                LaunchConstruct, ReturnToConstruct, "Rematch", "Change setup");
        }
    }
}
