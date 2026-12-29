using System;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace InvisibleWars.Editor
{
    public static class SanctuaryQA
    {
        public static void Run()
        {
            InventoryOnly();
            TriviaBattle.ReplaySanctuary();
            TabletopCombatQA.Run();
            Debug.Log("PASS tabletop suite");
            NativeBattleLayoutQA.Run();
        }

        public static void InventoryOnly() => InventoryOnly(null);

        private static void InventoryOnly(string walletLog)
        {
            var scene=EditorSceneManager.NewPreviewScene();
            const BindingFlags staticFields = BindingFlags.Static | BindingFlags.NonPublic;
            var logFile = typeof(BoardPrototypeController).GetField("genesisLogFile", staticFields);
            var previousLog = logFile.GetValue(null);
            const string logPreference = "GenesisCombatLogEnabled";
            bool hadPreference = PlayerPrefs.HasKey(logPreference);
            int previousPreference = PlayerPrefs.GetInt(logPreference, 1);
            try
            {
                var root=new GameObject("Sanctuary verification",typeof(RectTransform),typeof(Canvas));
                SceneManager.MoveGameObjectToScene(root,scene);
                root.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;
                ((RectTransform)root.transform).sizeDelta=new Vector2(1663,1247);
                var controller=root.AddComponent<BoardPrototypeController>(); controller.enabled=false;
                var type=typeof(BoardPrototypeController);
                const BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Instance;
                void Set(string name,object value)=>type.GetField(name,flags).SetValue(controller,value);
                T Get<T>(string name)=>(T)type.GetField(name,flags).GetValue(controller);
                object Call(string name,params object[] args)=>type.GetMethod(name,flags).Invoke(controller,args);
                void Check(bool ok,string message) { if(!ok) throw new Exception(message); }
                Set("font",TMP_Settings.defaultFontAsset);
                Set("occupation",HeroOccupation.ProdigalSon);
                var run = new BoardRun(991);
                Set("run",run);
                Call("CreateBoardEffects",root.transform);
                Set("layoutScreen",root.transform);
                Set("layoutCanvas",root.GetComponent<Canvas>());
                var board = new GameObject("Board",typeof(RectTransform),typeof(RawImage));
                board.transform.SetParent(root.transform,false);
                Set("boardPanel",board);
                Set("boardHeroPortrait",board.GetComponent<RawImage>());
                var battlePanel = new GameObject("Battle",typeof(RectTransform));
                battlePanel.transform.SetParent(root.transform,false);
                Set("battlePanel",battlePanel);
                var inventory = new TreasureInventory();
                Set("treasures",inventory);
                var loot = new CampaignLoot(HeroOccupation.ProdigalSon,new LootProgress{silver=30});
                Set("campaignLoot",loot);
                if (walletLog != null)
                {
                    var header = type.GetField("CampaignLogHeader", staticFields).GetRawConstantValue();
                    System.IO.File.WriteAllText(walletLog, header + "\n");
                    logFile.SetValue(null, walletLog);
                    PlayerPrefs.SetInt(logPreference, 1);
                    Set("saveId", "economy-review");
                    Call("LogGenesis", "board-start", $"silver={loot.Silver}");
                }
                Call("CreatePouch",root.transform);
                Call("CreateInnPanel",root.transform);
                Check(run.TryRoll(4), "begin a roll with moves available");
                Set("edenPausedRoute", new[] { BoardSpace.Reeds, BoardSpace.CreekBridge });
                Call("PromptEdenInn");
                Check(run.RemainingSteps == 4, "offering settlement services preserves the roll until the player chooses to stop");
                Get<Button>("sanctuaryShop").onClick.Invoke();
                Check(Get<GameObject>("merchantPanel").activeSelf,"shop opened");
                Check(run.CanRoll && run.RemainingSteps == 0 && Get<BoardSpace[]>("edenPausedRoute") == null,
                    "choosing a settlement service ends the roll and discards the paused route");
                for(int n=0;n<3;n++)
                {
                    Call("InspectMerchantItem",0,true);
                    Call("TradeMerchantSelection");
                }
                Check(inventory.Count(Treasure.Bread)==3 && loot.Silver==24,"three per-serving bread purchases");

                // Use through the ordinary board pouch entry, including the no-waste check at full health.
                const int injuredHP = 9;
                Set("warriorHealth", injuredHP);
                Check((bool)Call("CanUseBoardTreasure", Treasure.Bread), "wounded hero can use bread on the map");
                Set("warriorHealth", 16);
                Call("UseTreasure", Treasure.Bread);
                Check(inventory.Count(Treasure.Bread)==3,"full health leaves map bread alone");

                Call("CloseMerchant");
                Call("OpenMerchant");
                var stock=Get<System.Collections.Generic.List<Treasure>>("merchantStock");
                Check(!stock.Contains(Treasure.Bread),"reopening does not restock servings");
                if (walletLog != null)
                {
                    var clock = typeof(BoardRun).GetProperty("EdenMinutes", flags);
                    int restockAt = Get<int>("restockAt");
                    Call("CloseMerchant");
                    clock.SetValue(run, restockAt - 1);
                    Call("OpenMerchant");
                    Check(!Get<System.Collections.Generic.List<Treasure>>("merchantStock").Contains(Treasure.Bread),
                        "bread stays sold out until the restock boundary");
                    Call("CloseMerchant");
                    clock.SetValue(run, restockAt);
                    Call("OpenMerchant");
                    stock = Get<System.Collections.Generic.List<Treasure>>("merchantStock");
                    Check(stock.Count(item => item == Treasure.Bread) == 3 && loot.Silver == 24,
                        "first visit at the restock boundary restores the shelf without changing silver");
                }
                Check(!stock.Any(TreasureInventory.IsTreasure) && !stock.Contains(Treasure.MannaJar),
                    "settlement excludes relics and Manna");
                var rows = Get<System.Collections.Generic.List<Treasure>>("merchantRows");
                Call("InspectMerchantItem", rows.IndexOf(Treasure.SmallBackpack), true);
                int packBalance = loot.Silver;
                Call("TradeMerchantSelection");
                Check(inventory.HasBackpack && inventory.ItemCapacity == 5 &&
                    loot.Silver == packBalance - CampaignLoot.BuyPrice(Treasure.SmallBackpack), "buy and equip small pack from merchant");
                Check(!root.GetComponentsInChildren<Button>(true).Any(button =>
                    button.GetComponentInChildren<TMP_Text>(true)?.text.IndexOf("vault", StringComparison.OrdinalIgnoreCase) >= 0),
                    "inn and waystation have no vault action");
                Call("CloseMerchant");
                Check(Get<Button>("sanctuaryLeave").GetComponentInChildren<TMP_Text>().text == "Leave",
                    "a settled visit offers Leave instead of resuming the old roll");

                var gearField = type.GetField("gear", flags);
                var gearType = gearField.FieldType;
                var storageType = gearType.GetField("Storage").FieldType;
                var originalGear = gearField.GetValue(controller);
                object Gear() => gearField.GetValue(controller);
                object Storage() => gearType.GetField("Storage").GetValue(Gear());
                int Wear() => (int)storageType.GetField("armorWear").GetValue(Storage());
                int Rank() => (int)gearType.GetField("Armor").GetValue(Gear());
                var shopArmor = JsonUtility.FromJson(
                    "{\"armorWear\":5,\"carrying\":true,\"parcel\":{\"rank\":2,\"wear\":3},\"extra\":[{\"occupied\":true,\"piece\":{\"rank\":1,\"wear\":1}}]}",
                    storageType);
                var loadoutType = gearType.GetField("Loadout").FieldType;
                Set("gear", Activator.CreateInstance(gearType, 0, 1, 0, Activator.CreateInstance(loadoutType), shopArmor));
                Call("StopForMerchant", Enum.Parse(type.GetNestedType("TradeTab", BindingFlags.NonPublic), "Sell"));
                int firstSpare = Get<System.Collections.Generic.List<Treasure>>("merchantHeld").Count;
                Call("InspectMerchantItem", firstSpare, false);
                int beforeSwap = loot.Silver;
                var equip = Get<Button>("merchantEquip");
                Check(equip.isActiveAndEnabled && equip.interactable, "carried armor can be equipped in the settlement");
                equip.onClick.Invoke();
                Check(Rank() == 2 && Wear() == 3 && loot.Silver == beforeSwap && Get<int>("saleSlot") == 0,
                    "swap equips the carried piece for free and selects the previous armor, even at the spare limit");
                var sale = Get<Button>("merchantTrade");
                sale.onClick.Invoke();
                Check(loot.Silver == beforeSwap && !equip.interactable, "sale confirmation preserves the gear until confirmed");
                sale.onClick.Invoke();
                Check(loot.Silver == beforeSwap + 1 && Rank() == 2 && Wear() == 3 &&
                    !(bool)storageType.GetField("carrying").GetValue(Storage()),
                    "the old armor is sold and the newly equipped piece remains worn");
                Set("gear", originalGear);
                Call("CloseMerchant");
                Get<GameObject>("sanctuary").SetActive(false);
                Set("visitingSanctuary",false);

                Call("CreateCharacterWindow",root.transform);
                Call("ShowPouch");
                Check(Get<Button[]>("characterTabs")[2].interactable,"equipment link");
                Get<Button[]>("characterTabs")[2].onClick.Invoke();
                Button Cell(int i)
                {
                    var cell=Call("Cell",i);
                    return (Button)cell.GetType().GetField("button",flags).GetValue(cell);
                }
                Check(Cell(-1).isActiveAndEnabled && Cell(-2).isActiveAndEnabled,"gear slots");
                var data=JsonUtility.FromJson("{\"armorWear\":5,\"carrying\":true,\"parcel\":{\"rank\":2,\"wear\":3}}",storageType);
                Set("gear",gearType.GetMethod("WithStorage").Invoke(Gear(),new[]{data}));
                Call("RefreshCharacter");
                Cell(-1).onClick.Invoke();
                Check(!Get<Button>("gearAction").interactable,"starter locked");
                Check(Wear()==5,"incompatible slot");
                Cell(0).onClick.Invoke();
                Get<Button>("gearAction").onClick.Invoke();
                Check(Wear()==3,"equip carried armor");
                Canvas.ForceUpdateCanvases();
                var parcel = Cell(0);
                var pointer = new UnityEngine.EventSystems.PointerEventData(null);
                void Drop(int target)
                {
                    var rect=(RectTransform)Cell(target).transform;
                    pointer.position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center));
                    parcel.GetComponent<UnityEngine.EventSystems.IBeginDragHandler>().OnBeginDrag(pointer);
                    parcel.GetComponent<UnityEngine.EventSystems.IEndDragHandler>().OnEndDrag(pointer);
                }
                Drop(-1);
                Check(Wear()==3,"wrong drop ignored");
                Drop(-2);
                Check(Wear()==5,"drop equips armor");
                Cell(0).onClick.Invoke();
                Get<Button>("gearAction").onClick.Invoke();
                Cell(0).onClick.Invoke();
                Set("battle",new TriviaBattle(false,10,10,1,HeroOccupation.ProdigalSon,1,FearSpecial.None));
                Call("RefreshCharacter");
                Check(!Get<Button>("gearAction").interactable,"combat swap disabled");
                Set("battle",null);
                Get<GameObject>("characterWindow").SetActive(false);
                Get<GameObject>("pouchPanel").SetActive(false);
                Call("PromptEdenInn");
                int wallet=loot.Silver;
                Call("StopForMerchant", Enum.Parse(type.GetNestedType("TradeTab", BindingFlags.NonPublic), "Repair"));
                var repair = Get<Button>("merchantTrade");
                Set("gear", gearType.GetMethod("WithWear", flags).Invoke(Gear(), new object[] { 5 }));
                repair.onClick.Invoke();
                Check(Wear() == 5 && loot.Silver == wallet, "a changed repair quote is refreshed before payment");
                repair.onClick.Invoke();
                Check(Wear() == 0 && loot.Silver == wallet - 3, "a single payment fully repairs the armor");
                Check(!repair.interactable, "fully repaired armor cannot be charged again");
                repair.onClick.Invoke();
                Check(loot.Silver == wallet - 3, "repeated clicks cannot charge again");
                if (walletLog != null)
                {
                    Call("LogGenesis", "economy-exit", $"silver={loot.Silver} next=Noah");
                    Set("saveId", null);
                }
                Call("CloseMerchant");
                Get<GameObject>("sanctuary").SetActive(false);
                Set("visitingSanctuary", false);
                var twoSpares = JsonUtility.FromJson(
                    "{\"carrying\":true,\"parcel\":{\"rank\":1},\"extra\":[{\"occupied\":true,\"piece\":{\"rank\":2}}]}",
                    storageType);
                Set("gear", gearType.GetMethod("WithStorage").Invoke(Gear(), new[] { twoSpares }));
                Call("ShowPouch");
                Get<Button[]>("characterTabs")[2].onClick.Invoke();
                Cell(-2).onClick.Invoke();
                Check(!Get<Button>("gearAction").interactable, "equipment cannot pack a third spare armor");
                Cell(0).onClick.Invoke();
                var discard = Get<Button>("discardSpareArmor");
                discard.onClick.Invoke();
                Check(Cell(0).GetComponentInChildren<RawImage>(true).enabled, "first leave click only asks for confirmation");
                discard.onClick.Invoke();
                Check(!Cell(0).GetComponentInChildren<RawImage>(true).enabled, "second click leaves the chosen spare");
                Cell(-2).onClick.Invoke();
                Check(Get<Button>("gearAction").interactable, "space is available after leaving a spare");
                Get<GameObject>("characterWindow").SetActive(false);
                Get<GameObject>("pouchPanel").SetActive(false);
                Set("occupation", HeroOccupation.FutureWarrior);
                Set("gear", originalGear);
                var shoppingSilver = new CampaignLoot(HeroOccupation.FutureWarrior, new LootProgress { silver = 11 });
                Set("campaignLoot", shoppingSilver);
                Call("PromptEdenInn");
                Call("OpenMerchant");
                int armorOfferRow = Get<System.Collections.Generic.List<Treasure>>("merchantRows").Count;
                Call("InspectMerchantItem", armorOfferRow, true);
                Check(!Get<Button>("merchantTrade").interactable, "Genesis armor offer refuses an unaffordable purchase");
                Call("TradeMerchantSelection");
                Check(shoppingSilver.Silver == 11 && !(bool)storageType.GetField("carrying").GetValue(Storage()),
                    "rejected armor leaves silver and carried gear unchanged");

                shoppingSilver = new CampaignLoot(HeroOccupation.FutureWarrior, new LootProgress { silver = 25 });
                Set("campaignLoot", shoppingSilver);
                Call("InspectMerchantItem", armorOfferRow, true);
                Get<Button>("merchantTrade").onClick.Invoke();
                Check(shoppingSilver.Silver == 13 && Rank() == 0 && Get<int>("saleSlot") == 0 &&
                    Get<Button>("merchantEquip").isActiveAndEnabled, "one Genesis armor offer is bought and selected in carried gear");
                Get<Button>("merchantEquip").onClick.Invoke();
                Check(Rank() == 1 && Wear() == 0 && shoppingSilver.Silver == 13, "purchased armor can be equipped at full condition");
                Call("CloseMerchant");
                Call("OpenMerchant");
                Check(!(bool)type.GetProperty("HasCampArmorOffer", flags).GetValue(controller),
                    "merchant re-opening does not duplicate the armor offer");

                var oldPositions = Enumerable.Repeat(new Vector2(.5f,.5f),28).ToArray();
                oldPositions[7] = new Vector2(.25f,.75f);
                var layout = Get<object>("layout");
                var positions = layout.GetType().GetField("positions");
                positions.SetValue(layout, oldPositions);
                Call("ReadLayout", JsonUtility.ToJson(layout));
                var loaded = (Vector2[])positions.GetValue(Get<object>("layout"));
                Check(loaded.Length == 29 && loaded[7] == oldPositions[7] && loaded[28] == Vector2.one * .5f,
                    "settlement layout appends a default without moving the saved merchant frame");
                var preview = new GameObject("Settlement layout preview", typeof(RectTransform), typeof(Image));
                preview.transform.SetParent(root.transform, false);
                Call("DrawSettlement", (RectTransform)preview.transform, true);
                Check(preview.GetComponent<Image>().sprite != null &&
                    preview.GetComponentsInChildren<Button>(true).All(button => !button.enabled && !button.image.raycastTarget),
                    "settlement Arrange UI preview shares the styled panel and leaves drag input available");
                Check(inventory.TryAdd(Treasure.BuddingRod), "add the Rod for the merchant sale test");
                Call("SelectTradeTab", Enum.Parse(type.GetNestedType("TradeTab", BindingFlags.NonPublic), "Sell"), "");
                int rodRow = Get<System.Collections.Generic.List<Treasure>>("merchantHeld").IndexOf(Treasure.BuddingRod);
                Check(rodRow >= 0, "Rod is listed in the merchant sell tab");
                Set("activeBoonItem", Treasure.BuddingRod);
                Call("InspectMerchantItem", rodRow, false);
                var activeWallet = Get<CampaignLoot>("campaignLoot");
                int beforeRodSale = activeWallet.Silver;
                Check(!Get<Button>("merchantTrade").interactable, "active Rod cannot be sold");
                Call("TradeMerchantSelection");
                Check(activeWallet.Silver == beforeRodSale && inventory.Count(Treasure.BuddingRod) == 1,
                    "a blocked sale preserves the Rod and wallet");
                Set("activeBoonItem", null);
                Call("InspectMerchantItem", rodRow, false);
                Check(Get<TMP_Text>("merchantTradeLabel").text == "Sell for 16 Silver", "Rod shows its premium sale price");
                Call("TradeMerchantSelection");
                Check(activeWallet.Silver == beforeRodSale + 16 && inventory.Count(Treasure.BuddingRod) == 0,
                    "merchant applies the displayed price for the Rod");
                Debug.Log("PASS settlement UI, fresh roll, armor swap and sale, Genesis armor purchase, Arrange UI, backpack, Vault retirement, repair, and treasure resale");
            }
            finally
            {
                if (walletLog != null)
                {
                    logFile.SetValue(null, previousLog);
                    if (hadPreference) PlayerPrefs.SetInt(logPreference, previousPreference);
                    else PlayerPrefs.DeleteKey(logPreference);
                }
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        public static void EconomyValidation()
        {
            const string outputFolder = "work/EconomyPhase2D";
            var folder = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../..", outputFolder));
            var fixtures = System.IO.Path.Combine(folder, "fixtures");
            System.IO.Directory.CreateDirectory(fixtures);
            InventoryOnly(System.IO.Path.Combine(fixtures, "CampaignCombat-qa.tsv"));
            TriviaBattle.ReplaySuppliesAndTents();
            TriviaBattle.ReplayCampaignRewards();
            using var writer = System.IO.File.CreateText(System.IO.Path.Combine(folder, "rules.tsv"));
            writer.WriteLine("board\titem\tquantity\tprice");
            foreach (BoardChapter chapter in Enum.GetValues(typeof(BoardChapter)))
            {
                if (chapter == BoardChapter.Wilderness) continue;
                var stock = CampaignLoot.MerchantStock(1, chapter);
                if (!stock.SequenceEqual(CampaignLoot.MerchantStock(1, chapter)))
                    throw new Exception("Stock differs for the same seed and board");
                foreach (var group in stock.GroupBy(item => item))
                    writer.WriteLine($"{chapter}\t{group.Key}\t{group.Count()}\t{CampaignLoot.BuyPrice(group.Key)}");
            }
            const BindingFlags fees = BindingFlags.Static | BindingFlags.NonPublic;
            var controller = typeof(BoardPrototypeController);
            var innPrice = controller.GetField("EdenInnPrice", fees).GetRawConstantValue();
            var armorPrice = controller.GetField("CampArmorPrice", fees).GetRawConstantValue();
            writer.WriteLine($"Genesis\tCampArmor\t1\t{armorPrice}");
            writer.WriteLine($"*\tInn\t1\t{innPrice}");
            writer.WriteLine($"*\tLowContact\t0\t{CampaignLoot.SilverAward(1, false)}");
            writer.WriteLine($"*\tContact\t0\t{CampaignLoot.SilverAward(3, false)}");
            writer.WriteLine($"*\tClear\t0\t{CampaignLoot.SilverAward(0, true)}");
            Debug.Log("PASS Phase 2D: runtime stock, approved prices, per-serving purchases, full repair, pack and save compatibility");
        }

        public static void EquipmentProgression()
        {
            TriviaBattle.ReplayBackpackUpgrades();
            TriviaBattle.ReplaySuppliesAndTents();
            TriviaBattle.ReplayCampaignRewards();
            TriviaBattle.ArmorQA();
            TriviaBattle.CompanionQA();
            InventoryOnly();
            GenesisCampaignCompatibilityQA.Run();
        }
    }
}
