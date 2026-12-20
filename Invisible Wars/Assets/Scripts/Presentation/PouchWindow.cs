using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    internal sealed class PouchSelectButton : Button
    {
        public Action Selected;
        public override void OnSelect(BaseEventData data)
        {
            base.OnSelect(data);
            Selected?.Invoke();
        }
    }

    public sealed partial class BoardPrototypeController
    {
        private RectTransform pouchWindow, pouchContent;
        private ScrollRect pouchScroll, detailScroll;
        private RawImage pouchIcon;
        private TMP_Text pouchItemName;
        private TMP_Text pouchContext, pouchDetails, pouchFeedback;
        private Button[] pouchRows;
        private readonly System.Collections.Generic.Dictionary<Treasure, Button> conversions = new();
        private Treasure[] ownedItems = Array.Empty<Treasure>();
        private Treasure? inspectedItem;
        private float nextPouchUse;
        private bool PouchCovered => MenuIsOpen || ItemRollInProgress || statusPicker.activeSelf || boardEffectPrompt.activeSelf;
        private const float PouchRowHeight = 46;
        private string PouchLabel => $"Items {treasures.ItemCount}/{treasures.ItemCapacity}  ·  Treasures {treasures.TreasureCount}/{treasures.TreasureCapacity}";

        private Button equipmentTab, statsTab;
        private void CreatePouch(Transform screen)
        {
            var overlay = AddPanel("Pouch backdrop", screen, Vector2.zero, Vector2.one);
            overlay.GetComponent<Image>().color = new Color(0,0,0,.24f);
            pouchPanel = overlay.gameObject;
            pouchWindow = AddPanel("Pouch", overlay, Vector2.zero, Vector2.one);
            RpgUi.Frame(pouchWindow, RpgUi.Gold);
            statsTab = AddButton("Character",pouchWindow,.018f,.18f,()=>InspectItemsTab(0),.865f,.973f);
            var activeTab = AddButton("Pouch",pouchWindow,.19f,.295f,()=>ShowPouch(),.865f,.973f);
            RpgUi.StyleButton(activeTab, primary:true);
            equipmentTab = AddButton("Equipment",pouchWindow,.305f,.48f,()=>InspectItemsTab(2),.865f,.973f);
            pouchHeading = DockText("Capacity",pouchWindow,.49f,.85f,.69f,.98f,16,RpgUi.Gold);
            pouchContext = DockText("Context",pouchWindow,.695f,.85f,.87f,.98f,15,RpgUi.Ivory);
            pouchBackButton = AddButton("Close",pouchWindow,.875f,.98f,()=> { if (!PouchCovered) ClosePouch(); },.87f,.965f);
            var list = AddPanel("Items",pouchWindow,new Vector2(.018f,.16f),new Vector2(.55f,.835f));
            list.gameObject.AddComponent<RectMask2D>();
            pouchScroll = list.gameObject.AddComponent<ScrollRect>();
            pouchScroll.horizontal = false;
            pouchScroll.movementType = ScrollRect.MovementType.Clamped;
            pouchScroll.scrollSensitivity = 30;
            pouchScroll.viewport = list;
            pouchContent = AddPanel("Stacks",list,Vector2.up,Vector2.one);
            pouchContent.GetComponent<Image>().enabled = false;
            pouchContent.pivot = new Vector2(.5f,1);
            pouchScroll.content = pouchContent;
            var details = AddPanel("Item details",pouchWindow,new Vector2(.56f,.16f),new Vector2(.982f,.835f));
            RpgUi.Frame(details,RpgUi.Gold);
            pouchIcon = PouchIcon(details, .14f, .815f, 48);
            pouchItemName = DockText("Item name",details,.27f,.68f,.96f,.96f,21,RpgUi.Ivory);
            pouchItemName.fontStyle = FontStyles.Bold;
            var viewport = AddPanel("Reading area",details,new Vector2(.045f,.035f),new Vector2(.955f,.67f));
            viewport.GetComponent<Image>().color = Color.clear;
            viewport.gameObject.AddComponent<RectMask2D>();
            detailScroll = viewport.gameObject.AddComponent<ScrollRect>();
            detailScroll.horizontal = false;
            detailScroll.viewport = viewport;
            detailScroll.scrollSensitivity = 28;
            detailScroll.movementType = ScrollRect.MovementType.Clamped;
            pouchDetails = AddText("Description",viewport,Vector2.up,Vector2.one);
            pouchDetails.rectTransform.pivot = Vector2.up;
            pouchDetails.enableAutoSizing = false;
            pouchDetails.fontSize = 15;
            detailScroll.content = pouchDetails.rectTransform;
            pouchDetails.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            pouchDetails.alignment = TextAlignmentOptions.TopLeft;
            treasureButtons = new Button[TreasureInventory.Pool.Length];
            pouchRows = new Button[treasureButtons.Length];
            foreach (var item in TreasureInventory.Pool)
            {
                int i = (int)item;
                var row = (PouchSelectButton)AddButton("Inspect "+item,pouchContent,0,1,()=>InspectStack(item),0,1,typeof(PouchSelectButton));
                pouchRows[i] = row;
                row.Selected = () => { InspectStack(item); RevealPouchRow(item); };
                var rect = (RectTransform)row.transform;
                var name = row.GetComponentInChildren<TMP_Text>();
                var icon = PouchIcon(rect,.053f,.5f,31);
                icon.texture = PrototypeArt.ReadTexture(item == Treasure.HolyOil ? "HolyOil" : "Improvised" + BattleStage.ImprovisedProp(item));
                RpgUi.Place(name.rectTransform,.105f,.04f,.49f,.96f);
                name.fontSizeMax = 15;
                name.alignment = TextAlignmentOptions.MidlineLeft;
                DockText("Quantity",rect,.49f,.05f,.595f,.95f,14,RpgUi.Ivory);
                DockText("Use context",rect,.595f,.05f,.79f,.95f,13,RpgUi.Gold).text = PouchContext(item);
                var use = treasureButtons[i] = AddButton("Use",rect,.80f,.99f,()=>PressPouchUse(item),.13f,.87f,typeof(PouchSelectButton));
                ((PouchSelectButton)use).Selected = () => RevealPouchRow(item);
                use.GetComponentInChildren<TMP_Text>().fontSizeMax = 15;
                if (item is Treasure.WidowOil or Treasure.CanaWaterpot)
                    conversions[item] = AddButton("Convert",rect,.77f,.995f,()=>ConvertHolyOil(item),.02f,.49f);
            }
            pouchFeedback = DockText("Feedback",pouchWindow,.025f,.015f,.73f,.145f,14,RpgUi.Gold);
            packButton = AddButton("Arrange backpack",pouchWindow,.74f,.98f,()=>
                { arranging = !arranging; swapSource = null; ShowPouch(); },.026f,.13f);
            pouchPanel.SetActive(false);
        }

        private static RawImage PouchIcon(RectTransform parent, float x, float y, float size)
        {
            var icon = new GameObject("Item illustration",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            icon.rectTransform.SetParent(parent,false);
            icon.rectTransform.anchorMin = icon.rectTransform.anchorMax = new Vector2(x,y);
            icon.rectTransform.sizeDelta = new Vector2(size,size);
            icon.raycastTarget = false;
            return icon;
        }

        private static string PouchContext(Treasure item) => TreasureInventory.UseLocation(item) switch
        {
            "Map or battle" => "Both",
            "Battle only" or "Before battle" => "Encounter",
            _ => "Map"
        };

        private int PouchCost(Treasure item)
        {
            if (item == Treasure.BuddingRod && boardEffects.Boon == BoardBoon.BuddingRod ||
                item == Treasure.JonathanRobe && robeActive ||
                item == Treasure.JosephCoat && battle?.JosephWard == true ||
                item == Treasure.PiercingSpear && battle?.PiercingSpear == true) return 0;
            return item switch
            {
                Treasure.TravelersCloak => TriviaBattle.CloakFaithCost,
                Treasure.BuddingRod or Treasure.GideonsFleece or Treasure.PrayerCloth or Treasure.BrassSerpent => 4,
                Treasure.ScarletCord or Treasure.PaulApron or Treasure.JonathanRobe or Treasure.AaronSerpentRod or Treasure.PaulHandkerchief => 6,
                Treasure.MosesRod or Treasure.SamsonJawbone or Treasure.ElijahMantle or Treasure.RunningShoes or Treasure.FloatingAxe => 8,
                Treasure.BoardManna or Treasure.WidowMeal or Treasure.WidowOil or Treasure.JerichoHorn or Treasure.GoliathSword or Treasure.PiercingSpear => 10,
                Treasure.SeamlessCoat or Treasure.JosephCoat or Treasure.ElijahGirdle or Treasure.DavidSling or Treasure.GideonsTrumpet => 14,
                _ => 0
            };
        }

        private string UseBlocked(Treasure item)
        {
            if (treasures.Count(item) <= 0) return "No copies remaining.";
            if (item == Treasure.Fieldstone) return "Choose Improvised Weapon in an encounter to throw this stone.";
            if (battle != null && !battle.CanSpendItemAction(item) && PouchContext(item) != "Map")
                return "Use before choosing an attack. This spends your attack.";
            bool usable = battle != null ? battle.CanUseTreasure(item,run) || CanUseBattleCure(item) :
                CanUseBoardTreasure(item) || item == Treasure.HealingScroll && CanUseHealingScroll() ||
                item == Treasure.CakeAndWater && CanUseCake() ||
                item == Treasure.TravelersCloak && run.PitchMarked && warriorFaith >= TriviaBattle.CloakFaithCost;
            if (usable) return "";
            if (battle?.ItemsDisabled == true) return "Items are disabled in this encounter.";
            string context = PouchContext(item);
            if (battle == null && context == "Encounter") return "Encounter only.";
            if (battle != null && context == "Map") return "Map only.";
            int faith = battle?.Faith ?? warriorFaith;
            if (faith < PouchCost(item)) return $"Requires {PouchCost(item)} Faith; you have {faith}.";
            return item switch
            {
                Treasure.RepairKit when gear.Storage.armorWear == 0 => "Armor is already fully repaired.",
                Treasure.Remedy or Treasure.PilgrimsSalve => "No eligible harmful condition to remove.",
                Treasure.HolyOil when battle?.BlessedAttacks == true => "Your attacks are already Blessed.",
                Treasure.ElishaOil when battle?.BlessedAttacks == true => "Your attacks are Blessed and Faith is full.",
                Treasure.Camouflage or Treasure.CampingGear => "Offered when resting.",
                Treasure.FishCoin => "Offered at the inn.",
                Treasure.HedgeOfProtection when battle == null => "Offered when a patrol trap would deal damage.",
                Treasure.TravelersPrayerCloth => "Recovery applies automatically as you travel.",
                Treasure.SmoothStone when battle == null => "Build at an empty rest space. Requires 4 Faith to begin, spending 1 per day.",
                Treasure.JordanStone when battle == null => "Triggers when a trail deception occurs.",
                Treasure.ElijahMantle or Treasure.PaulApron or Treasure.ScarletCord => "Triggers when its condition occurs.",
                Treasure.SafePassage or Treasure.FishingNet or Treasure.AaronSerpentRod or Treasure.RunningShoes => "Offered before a regular encounter.",
                Treasure.OilAndWine or Treasure.HearthCake or Treasure.RavensBread when (battle?.WarriorHealth ?? warriorHealth) >= HeroMaxHealth => "Health is full.",
                Treasure.PrayerCloth or Treasure.PaulHandkerchief or Treasure.BrassSerpent or Treasure.AlabasterBox or Treasure.TravelersCloak => "No eligible harmful effect to remove.",
                Treasure.MannaJar or Treasure.ElijahWater or Treasure.CanaWaterpot or Treasure.ElishaOil when (battle?.Faith ?? warriorFaith) >= (battle?.MaxFaith ?? BoardMaxFaith) => "Faith is full.",
                Treasure.GideonsTrumpet or Treasure.OliveLeaf when run.Fear == 0 => "There is no World Fear to convert.",
                Treasure.ProvisionBasket when treasures.Expanded => "Pouch capacity already expanded.",
                Treasure.BronzeSerpent => "Requires Poisoned.",
                Treasure.CakeAndWater or Treasure.HemToken or Treasure.FiveLoaves => "Requires missing HP or Faith before moving.",
                Treasure.HealingScroll => "Requires missing HP and unused rest questions before moving.",
                Treasure.LampOil or Treasure.ElijahGirdle => "Requires an eligible question and an available timer boost.",
                Treasure.GideonsFleece when freezeNextPatrols => "Patrols are already frozen for the next roll.",
                _ => "Unavailable at this stage of the turn."
            };
        }

        private static string PouchScripture(Treasure item) => item switch
        {
            Treasure.BronzeSerpent => "Numbers 21:8–9",
            Treasure.JordanStone => "Joshua 4:4–7",
            Treasure.OilAndWine => "Luke 10:33–35",
            Treasure.MannaJar => "Exodus 16:32–34",
            Treasure.SmoothStone => "1 Samuel 17:40, 49",
            Treasure.HedgeOfProtection => "Fictional prayer inspired by Job 1:10",
            Treasure.MosesRod => "Used when striking the rock for water; raised over the sea — Exodus 17:5–6; 14:16",
            Treasure.AaronSerpentRod => "Aaron’s rod became a serpent and swallowed the magicians’ rods — Exodus 7:10–12",
            Treasure.BuddingRod => "Produced buds, blossoms, and almonds — Numbers 17:8",
            Treasure.BrassSerpent => "Those bitten who looked upon it lived — Numbers 21:8–9",
            Treasure.SamsonJawbone => "Samson struck down a thousand men with a donkey’s jawbone — Judges 15:14–16",
            Treasure.DavidSling => "David defeated Goliath with a sling and stone — 1 Samuel 17:40–50",
            Treasure.GoliathSword => "David used it after bringing Goliath down — 1 Samuel 17:51",
            Treasure.GideonsTrumpet => "Trumpets, broken pitchers, and concealed lights accompanied the rout — Judges 7:16–22",
            Treasure.JerichoHorn => "Priests sounded ram’s-horn trumpets before the walls fell — Joshua 6",
            Treasure.PiercingSpear => "A soldier pierced Jesus’ side after His death — John 19:33–34",
            Treasure.PrayerCloth => "Inspired by the handkerchiefs and aprons in Acts 19:11–12",
            Treasure.ElijahMantle => "Elijah and later Elisha struck the Jordan with it, and the waters divided — 2 Kings 2:8, 13–14",
            Treasure.RunningShoes => "The Lord’s hand was upon Elijah; he girded his loins and ran before Ahab to Jezreel — 1 Kings 18:46",
            Treasure.ElijahGirdle => "Elijah girded his loins before running — 1 Kings 18:46",
            Treasure.JosephCoat => "Jacob’s special gift to Joseph — Genesis 37:3",
            Treasure.JonathanRobe => "Jonathan gave David his robe and equipment in their covenant — 1 Samuel 18:3–4",
            Treasure.SeamlessCoat => "Jesus’ coat was woven without a seam — John 19:23–24",
            Treasure.PaulHandkerchief => "God worked miracles associated with handkerchiefs and aprons brought from Paul — Acts 19:11–12",
            Treasure.PaulApron => "Acts 19:11–12",
            Treasure.HemToken => "A woman touched Jesus’ garment and was healed — Mark 5:25–34",
            Treasure.HearthCake => "The angel provided a cake baked on coals — 1 Kings 19:5–8",
            Treasure.ElijahWater => "Water accompanied the cake — 1 Kings 19:6",
            Treasure.RavensBread => "Ravens brought Elijah bread and meat — 1 Kings 17:4–6",
            Treasure.WidowOil => "Her oil did not fail during the famine — 1 Kings 17:12–16",
            Treasure.WidowMeal => "Her meal did not run out — 1 Kings 17:12–16",
            Treasure.ElishaOil => "A widow’s oil filled borrowed vessels — 2 Kings 4:1–7",
            Treasure.BoardManna => "God provided food in the wilderness — Exodus 16",
            Treasure.FiveLoaves => "Jesus fed the multitude — John 6:5–13",
            Treasure.CanaWaterpot => "Jesus turned water into wine — John 2:1–11",
            Treasure.FigPoultice => "A lump of figs was applied to his boil during his recovery — 2 Kings 20:7",
            Treasure.FloatingAxe => "Elisha caused a lost iron axe head to float — 2 Kings 6:1–7",
            Treasure.ScarletCord => "Marked the household to be spared — Joshua 2:18–21; 6:22–25",
            Treasure.GideonsFleece => "Used in the signs Gideon requested — Judges 6:36–40",
            Treasure.FishCoin => "Jesus instructed Peter to find money in a fish’s mouth — Matthew 17:24–27",
            Treasure.AlabasterBox => "Held precious ointment used to anoint Jesus — Mark 14:3–9",
            Treasure.FishingNet => "Associated with the miraculous catch — Luke 5:4–7",
            Treasure.OliveLeaf => "The dove returned with an olive leaf — Genesis 8:11",
            Treasure.TravelersPrayerCloth => "Inspired by the handkerchiefs and aprons in Acts 19:11–12.",
            _ => ""
        };

        private void InspectStack(Treasure item)
        {
            bool changed = inspectedItem != item;
            inspectedItem = item;
            string kind = TreasureInventory.IsTreasure(item) ? "Treasure" : "Item";
            string storage = TreasureInventory.StartingCharges(item) > 1 ? "Charges" :
                item == Treasure.Fieldstone ? "Fieldstones (max 5)" : treasures.InBackpack(item) ? "In backpack" : "In pouch";
            pouchItemName.text = TreasureInventory.Name(item);
            pouchIcon.texture = pouchRows[(int)item].GetComponentInChildren<RawImage>().texture;
            pouchIcon.enabled = true;
            pouchDetails.text = $"{kind}  ·  Usable in: {PouchContext(item)}\n\n{TreasureInventory.Description(item)}\n\nFaith cost: {PouchCost(item)}    {storage}: {treasures.Count(item)}\n\n{UseBlocked(item)}";
            if (occupation == HeroOccupation.Minister && conversions.ContainsKey(item))
                pouchDetails.text += "\nMake Holy Water · " + (battle == null ? "4 Faith and one board round" : "8 Faith") +
                    ". " + OilConversionBlock(item);
            if (battle?.Tabletop == true && PouchContext(item) != "Map" && UseBlocked(item) == "")
                pouchDetails.text += battle.CostsAttack(item) ? "Uses attack. Defend next." : "Free question aid.";
            string connection = PouchScripture(item);
            if (connection.Length > 0) pouchDetails.text += "\n<color=#DBC195>" + connection + "</color>";
            if (changed) { detailScroll.StopMovement(); pouchDetails.rectTransform.anchoredPosition = Vector2.zero; }
            foreach (var owned in ownedItems)
                pouchRows[(int)owned].GetComponent<Image>().color = owned == item ? new Color32(106,76,44,255) : new Color32(65,51,40,255);
        }

        private void RevealPouchRow(Treasure item)
        {
            int index = Array.IndexOf(ownedItems,item);
            if (index < 0) return;
            var offset = pouchContent.anchoredPosition;
            float top = index * PouchRowHeight;
            offset.y = Mathf.Clamp(offset.y, Mathf.Max(0,top+PouchRowHeight-pouchScroll.viewport.rect.height),top);
            pouchContent.anchoredPosition = offset;
        }

        private void ShowPouch()
        {
            bool opening = !pouchPanel.activeSelf;
            int previous = inspectedItem.HasValue ? Array.IndexOf(ownedItems,inspectedItem.Value) : 0;
            ownedItems = TreasureInventory.Pool.Where(item=>treasures.Count(item)>0).OrderBy(treasures.InBackpack).ToArray();
            pouchPanel.SetActive(true);
            PlaceCombatFrame(pouchWindow,LayoutPart.Pouch);
            pouchHeading.text = PouchLabel;
            pouchContext.text = battle == null ? "On the Map" : "In an Encounter";
            packButton.gameObject.SetActive(treasures.HasBackpack && battle == null && !moving);
            if (!packButton.gameObject.activeSelf) arranging = false;
            packButton.GetComponentInChildren<TMP_Text>().text = arranging ? "Done arranging" : "Arrange backpack";
            if (opening)
            {
                inspectedItem = null;
                pouchFeedback.text = "Select an item to inspect it.";
                pouchScroll.StopMovement();
                pouchContent.anchoredPosition = Vector2.zero;
            }
            pouchContent.sizeDelta = new Vector2(0,ownedItems.Length*PouchRowHeight);
            foreach (var item in TreasureInventory.Pool)
            {
                int i=(int)item, slot=Array.IndexOf(ownedItems,item);
                var row=pouchRows[i];
                row.gameObject.SetActive(slot>=0);
                if (slot<0) continue;
                var rect=(RectTransform)row.transform;
                rect.anchorMin=Vector2.up;
                rect.anchorMax=Vector2.one;
                rect.pivot=new Vector2(.5f,1);
                rect.sizeDelta=new Vector2(0,PouchRowHeight-3);
                rect.anchoredPosition=new Vector2(0,-slot*PouchRowHeight);
                row.GetComponentInChildren<TMP_Text>().text=TreasureInventory.Name(item)+(treasures.InBackpack(item)?"  [Pack]":"");
                rect.Find("Quantity").GetComponent<TMP_Text>().text=TreasureInventory.Quantity(item,treasures.Count(item));
                var use=treasureButtons[i];
                if (conversions.TryGetValue(item,out var convert))
                {
                    bool show = occupation == HeroOccupation.Minister && !arranging;
                    convert.gameObject.SetActive(show);
                    convert.interactable = show && OilConversionBlock(item) == null;
                    RpgUi.Place((RectTransform)use.transform,.80f,show ? .51f : .13f,.99f,show ? .98f : .87f);
                }
                use.interactable=arranging ? CanArrangeStack(item) : UseBlocked(item).Length==0;
                use.GetComponentInChildren<TMP_Text>().text=arranging ? (swapSource.HasValue?"Swap":"Move") : "Use";
            }
            ConfigurePouchNavigation();
            boardPanel.SetActive(false);
            battlePanel.SetActive(false);
            if (ownedItems.Length==0)
            {
                inspectedItem=null;
                pouchItemName.text="";
                pouchIcon.enabled=false;
                pouchDetails.text="Your pouch is empty.";
                EventSystem.current?.SetSelectedGameObject(pouchBackButton.gameObject);
                return;
            }
            var selected=opening ? ownedItems[0] : inspectedItem.HasValue && ownedItems.Contains(inspectedItem.Value)
                ? inspectedItem.Value : ownedItems[Mathf.Clamp(previous,0,ownedItems.Length-1)];
            InspectStack(selected);
            var focus=EventSystem.current?.currentSelectedGameObject;
            if (opening || !focus || !focus.activeInHierarchy)
                EventSystem.current?.SetSelectedGameObject(pouchRows[(int)selected].gameObject);
            if (arranging) pouchFeedback.text=swapSource.HasValue?"Choose a matching stack to swap.":"Choose a stack to move.";
        }

        private void ConfigurePouchNavigation()
        {
            Button end = packButton.gameObject.activeSelf ? packButton : pouchBackButton;
            Button Row(int index) => pouchRows[(int)ownedItems[index]];
            Button Action(int index) => treasureButtons[(int)ownedItems[index]].interactable
                ? treasureButtons[(int)ownedItems[index]] : Row(index);
            void Link(Button button, Button up, Button down, Button left, Button right)
            {
                button.navigation = new Navigation {mode=Navigation.Mode.Explicit,
                    selectOnUp=up,selectOnDown=down,selectOnLeft=left,selectOnRight=right};
            }
            int last = ownedItems.Length - 1;
            statsTab.interactable = equipmentTab.interactable = !arranging;
            Link(statsTab, end, last >= 0 ? Row(0) : pouchBackButton, pouchBackButton, equipmentTab);
            Link(equipmentTab, end, last >= 0 ? Row(0) : pouchBackButton, statsTab, pouchBackButton);
            Link(pouchBackButton, end, last >= 0 ? Row(0) : end, arranging ? end : equipmentTab, end);
            if (last < 0)
            {
                if (end != pouchBackButton) Link(end,pouchBackButton,pouchBackButton,pouchBackButton,pouchBackButton);
                return;
            }
            for (int i=0;i<=last;i++)
            {
                Button up = i==0 ? pouchBackButton : Row(i-1);
                Button down = i==last ? end : Row(i+1);
                Link(Row(i),up,down,Row(i),Action(i));
                if (Action(i)!=Row(i))
                    Link(Action(i),i==0?pouchBackButton:Action(i-1),i==last?end:Action(i+1),Row(i),Action(i));
            }
            foreach (var pair in conversions)
            {
                var convert = pair.Value;
                if (!convert.isActiveAndEnabled || !convert.interactable) continue;
                int index=Array.IndexOf(ownedItems,pair.Key);
                Button from=Action(index);
                var nav=from.navigation;
                nav.selectOnRight=convert;
                from.navigation=nav;
                Link(convert,from,index==last?end:Row(index+1),from,Row(index));
            }
            if (end!=pouchBackButton) Link(end,Row(last),pouchBackButton,Row(last),pouchBackButton);
        }

        private string OilConversionBlock(Treasure item)
        {
            if (occupation != HeroOccupation.Minister || arranging) return "Minister only.";
            if (battle == null ? moving || !run.CanRoll : battle.ItemsDisabled || battle.FaithSkillsDisabled ||
                battle.IsAngelTrial || battle.Journey != TriviaBattle.JourneyQuiz.None || trivia != null ||
                battle.Turn is not (BattleTurn.ChooseAction or BattleTurn.AttackQuestion)) return "Unavailable this turn.";
            if (battle != null && !battle.CanSpendItemAction(item)) return "Requires your attack.";
            if (item == activeBoonItem) return "This ingredient is sustaining a board effect.";
            if ((battle?.Faith ?? warriorFaith) < (battle == null ? 4 : 8)) return "Insufficient Faith.";
            return treasures.CanMakeOil(item) ? null : "A free normal item slot or an existing Holy Oil stack is required.";
        }

        private void ConvertHolyOil(Treasure item)
        {
            if (!pouchPanel.activeSelf || PouchCovered || Time.unscaledTime < nextPouchUse ||
                OilConversionBlock(item) != null || !treasures.MakeOil(item)) return;
            nextPouchUse = Time.unscaledTime + .45f;
            if (battle != null)
            {
                battle.SpendTreasureFaith(8);
                battle.FinishItemAction(item,run);
                if (battle.CostsAttack(item)) { ClosePouch(); return; }
                UpdateBattleVitals();
                RefreshUsedPouch("Made one Holy Oil. Select Use to bless your attacks.");
                return;
            }
            PayBoardFaith(4);
            run.SpendFieldDay();
            ClosePouch();
            StartCoroutine(race == null ? FinishOilDay() : RunWilderness(0,0,null,stationary:true));
        }

        private System.Collections.IEnumerator FinishOilDay()
        {
            moving = true;
            UpdateControls();
            var patrol = run.MoveFieldPatrols(false);
            yield return PresentPatrolMove();
            moving = false;
            if (patrol != null) { restInterception = true; StartBattle(patrol); }
            else ResumeBoard("Made one Holy Oil.");
        }

        private bool CanArrangeStack(Treasure item) => !swapSource.HasValue ||
            treasures.InBackpack(item)!=treasures.InBackpack(swapSource.Value) &&
            TreasureInventory.IsTreasure(item)==TreasureInventory.IsTreasure(swapSource.Value);

        private void PressPouchUse(Treasure item)
        {
            if (!pouchPanel.activeSelf || PouchCovered || Time.unscaledTime < nextPouchUse || treasures.Count(item)==0) return;
            if (arranging ? !CanArrangeStack(item) : UseBlocked(item).Length>0) return;
            nextPouchUse=Time.unscaledTime+.45f;
            UseTreasure(item);
        }

        private void RefreshUsedPouch(string feedback)
        {
            ShowPouch();
            pouchFeedback.text=feedback;
        }
    }
}