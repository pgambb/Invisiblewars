using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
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
        private TMP_Text pouchDetails;
        private Button useSelected,convertSelected;
        private Button[] pouchRows;
        private static bool Convertible(Treasure item) => item is Treasure.WidowOil or Treasure.CanaWaterpot;
        private Treasure[] ownedItems = Array.Empty<Treasure>();
        private Treasure? inspectedItem;
        private float nextPouchUse;
        private bool PouchCovered => MenuIsOpen || ItemRollInProgress || statusPicker.activeSelf || boardEffectPrompt.activeSelf;
        private const float PouchRowHeight = 60;
        private string PouchLabel => $"Items {treasures.ItemCount}/{treasures.ItemCapacity}  ·  Treasures {treasures.TreasureCount}/{treasures.TreasureCapacity}";

        private void CreatePouch(Transform screen)
        {
            var overlay=AddPanel("Inventory backdrop",screen,Vector2.zero,Vector2.one);
            overlay.GetComponent<Image>().color=new Color(0,0,0,.24f);
            pouchPanel=overlay.gameObject;
            pouchWindow=GearPanel(overlay,"Pouch content",0,0,1,1,Color.clear);
            pouchHeading=GearText(pouchWindow,"Capacity",.314f,.774f,.612f,.85f,19);
            pouchHeading.color=RpgUi.Gold;
            var list=AddPanel("Items",pouchWindow,new Vector2(.315f,.113f),new Vector2(.613f,.76f));
            list.GetComponent<Image>().color=RpgUi.Deep;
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
            pouchIcon=PouchIcon(pouchWindow,.808f,.727f,139);
            pouchItemName=GearText(pouchWindow,"Item name",.64f,.52f,.984f,.605f,24);
            pouchItemName.fontStyle=FontStyles.Bold;
            detailScroll=InventoryReading(pouchWindow,"Description",.646f,.219f,.985f,.52f,out pouchDetails);
            useSelected=AddButton("Use Item",pouchWindow,.67f,.95f,()=>{
                if(inspectedItem is Treasure item) PressPouchUse(item);
            },.111f,.199f);
            RpgUi.StyleButton(useSelected,true);
            convertSelected=AddButton("Convert",pouchWindow,.82f,.978f,()=>{
                if(inspectedItem is Treasure item && Convertible(item)) ConvertHolyOil(item);
            },.111f,.199f);
            pouchRows=new Button[TreasureInventory.Pool.Length];
            foreach (var item in TreasureInventory.Pool)
            {
                int i = (int)item;
                var row = (PouchSelectButton)AddButton("Inspect "+item,pouchContent,0,1,()=>InspectStack(item),0,1,typeof(PouchSelectButton));
                pouchRows[i] = row;
                row.Selected = () => { InspectStack(item); RevealPouchRow(item); };
                var rect = (RectTransform)row.transform;
                var name = row.GetComponentInChildren<TMP_Text>();
                var icon = PouchIcon(rect,.074f,.5f,42);
                SupplyArt(icon,item);
                RpgUi.Place(name.rectTransform,.15f,.05f,.605f,.95f);
                name.fontSizeMax=18;
                name.alignment=TextAlignmentOptions.MidlineLeft;
                GearText(rect,"Quantity",.61f,.05f,.723f,.95f,17);
                GearText(rect,"Use context",.728f,.05f,.993f,.95f,16).color=RpgUi.Gold;
                rect.Find("Use context").GetComponent<TMP_Text>().text=PouchContext(item);
            }
            packButton=AddButton("Arrange backpack",pouchWindow,.32f,.608f,()=>{ arranging=!arranging; swapSource=null; RefreshPouch(); },.11f,.19f);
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
                Treasure.BoardManna or Treasure.WidowMeal or Treasure.WidowOil or Treasure.JerichoHorn or Treasure.GoliathSword => 10,
                Treasure.SeamlessCoat or Treasure.JosephCoat or Treasure.ElijahGirdle or Treasure.DavidSling or Treasure.GideonsTrumpet => 14,
                _ => 0
            };
        }

        // The rod can be switched off. Other boons keep their item until the effect ends.
        private bool ActivePouchBoon(Treasure item) => battle == null && item != Treasure.BuddingRod &&
            boardEffects.Boon != BoardBoon.None && ItemBoon(item) == boardEffects.Boon;

        private string UseBlocked(Treasure item)
        {
            if (treasures.Count(item) <= 0) return "No copies remaining.";
            if (ActivePouchBoon(item)) return ActiveBoardEffect;
            if (battle != null && PouchContext(item) == "Map") return "Map only.";
            if (item == Treasure.Fieldstone) return "Choose Improvised Weapon in an encounter to throw this stone.";
            if(tactics!=null && item is (Treasure.ScarletCord or Treasure.PaulApron))return "Activates when its condition occurs.";
            if(tactics!=null && !FormationSupply(item))return "This item has no action in the current battle.";
            if (battle != null && !battle.CanSpendItemAction(item) && PouchContext(item) != "Map")
                return "Use before choosing an attack. This spends your attack.";
            bool usable = battle != null ? battle.CanUseTreasure(item,run) || CanUseBattleCure(item) :
                CanUseBoardTreasure(item) || item == Treasure.HealingScroll && CanUseHealingScroll() ||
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
                Treasure.PiercingSpear when battle?.PiercingSpear==true => "Spear already charged for the next attack.",
                Treasure.RepairKit when gear.Storage.armorWear == 0 => "Armor is already fully repaired.",
                Treasure.Remedy or Treasure.PilgrimsSalve => "No eligible harmful condition to remove.",
                Treasure.HolyOil when battle?.BlessedAttacks == true => "Your attacks are already Blessed.",
                Treasure.ElishaOil when battle?.BlessedAttacks == true => "Your attacks are Blessed and Faith is full.",
                Treasure.Camouflage or Treasure.CampingGear or Treasure.MediumCampingGear or Treasure.LargeCampingGear => "Offered when resting.",
                Treasure.FishCoin => "Offered at the inn.",
                Treasure.HedgeOfProtection when battle == null => "Offered when a patrol trap would deal damage.",
                Treasure.TravelersPrayerCloth => "Recovery applies automatically as you travel.",
                Treasure.SmoothStone when battle == null => "Build at an empty rest space. Requires 4 Faith to begin, spending 1 per day.",
                Treasure.JordanStone when battle == null => "Triggers when a trail deception occurs.",
                Treasure.ElijahMantle or Treasure.PaulApron or Treasure.ScarletCord => "Triggers when its condition occurs.",
                Treasure.SafePassage or Treasure.FishingNet or Treasure.AaronSerpentRod or Treasure.RunningShoes => "Offered before a regular encounter.",
                Treasure.OilAndWine or Treasure.HearthCake or Treasure.RavensBread or Treasure.Bread or Treasure.FigPoultice when (battle?.WarriorHealth ?? warriorHealth) >= HeroMaxHealth => "Health is full.",
                Treasure.PrayerCloth or Treasure.PaulHandkerchief or Treasure.BrassSerpent or Treasure.AlabasterBox or Treasure.TravelersCloak => "No eligible harmful effect to remove.",
                Treasure.MannaJar or Treasure.ElijahWater or Treasure.WaterCruse or Treasure.CanaWaterpot or Treasure.ElishaOil when (battle?.Faith ?? warriorFaith) >= (battle?.MaxFaith ?? BoardMaxFaith) => "Faith is full.",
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
            Treasure.Bread => "Abraham offered bread to his visitors — Genesis 18:4–5",
            Treasure.WaterCruse => "A cruse of water was by Saul’s bolster — 1 Samuel 26:11–12",
            Treasure.LentilPottage => "Jacob gave Esau pottage of lentils — Genesis 25:29–34",
            Treasure.PilgrimsSalve => "Merchants carried balm from Gilead — Genesis 37:25",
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
            bool convert=occupation==HeroOccupation.Minister && Convertible(item) && !arranging;
            useSelected.gameObject.SetActive(true);
            convertSelected.gameObject.SetActive(convert);
            convertSelected.interactable=convert && OilConversionBlock(item)==null;
            RpgUi.Place((RectTransform)useSelected.transform,convert?.646f:.67f,.111f,convert?.811f:.95f,.199f);
            bool active = ActivePouchBoon(item);
            string blocked = UseBlocked(item);
            useSelected.interactable=arranging ? CanArrangeStack(item) : blocked.Length==0;
            useSelected.GetComponentInChildren<TMP_Text>().text=arranging ? (swapSource.HasValue?"Swap":"Move") : active ? "Active" : "Use Item";
            string kind = TreasureInventory.IsTreasure(item) ? "Treasure" : "Item";
            string storage = TreasureInventory.StartingCharges(item) > 1 && TreasureInventory.IsTreasure(item) ? "Charges" :
                item == Treasure.Fieldstone ? "Fieldstones (max 5)" : treasures.InBackpack(item) ? "In backpack" : "In pouch";
            pouchItemName.text = TreasureInventory.Name(item);
            SupplyArt(pouchIcon,item);
            pouchIcon.enabled = true;
            string status = active ? "Active" : $"Faith {PouchCost(item)}";
            string description = active ? ActiveBoardEffect : TreasureInventory.Description(item);
            pouchDetails.text=$"<color=#93DFD1>{kind} · {PouchContext(item)} · {status}</color>\n{storage}  ×{treasures.Count(item)}\n{description}";
            if(!active && blocked.Length>0) pouchDetails.text+="\n<color=#F3AD95>"+blocked+"</color>";
            if (occupation == HeroOccupation.Minister && Convertible(item))
                pouchDetails.text += "\nMake Holy Oil · " + (battle == null ? "4 Faith and one board round" : "8 Faith") +
                    ". " + OilConversionBlock(item);
            if (battle?.Tabletop == true && PouchContext(item) != "Map" && blocked.Length == 0)
                pouchDetails.text += battle.CostsAttack(item) ? "\nUses your attack." : "\nFree question aid.";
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

        private void UpdateItemsShortcut()
        {
            if (Keyboard.current?.iKey.wasPressedThisFrame != true || PouchCovered || AdvancementOpen ||
                GuideIsOpen || Arranging || holdingRoll ||
                EventSystem.current?.currentSelectedGameObject?.GetComponentInParent<TMP_InputField>() != null)
                return;

            if (CharacterIsOpen && openedFromItems)
            {
                if (characterTab == 1) CloseCharacterWindow();
                else SelectCharacterTab(1);
            }
            else if (journeyItems && journeyItems.isActiveAndEnabled && journeyItems.interactable)
                OpenJourneyItems();
            else if (CanOpenItems)
                ShowPouch();
        }

        private void ShowPouch() => OpenInventory(1);

        private void RefreshPouch()
        {
            int previous=inspectedItem.HasValue ? Array.IndexOf(ownedItems,inspectedItem.Value) : 0;
            ownedItems=TreasureInventory.Pool.Where(item=>treasures.Count(item)>0).OrderBy(treasures.InBackpack)
                .ThenBy(TreasureInventory.IsTreasure).ToArray();
            pouchHeading.text=PouchLabel;
            bool pack=treasures.HasBackpack && battle==null && !moving;
            packButton.gameObject.SetActive(pack);
            pouchScroll.viewport.anchorMin=new Vector2(.315f,pack?.209f:.113f);
            if(!pack) arranging=false;
            packButton.GetComponentInChildren<TMP_Text>(true).text = arranging ? "Done arranging"
                : $"Arrange {TreasureInventory.BackpackName(treasures.Backpack).ToLowerInvariant()}";
            gearHint.text=arranging ? swapSource.HasValue ? "Choose a matching stack to swap." : "Choose a stack to move." :
                (battle==null ? "On the map" : "In an encounter")+"   ·   Select an item to inspect it.";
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
            }
            if (ownedItems.Length==0)
            {
                inspectedItem=null;
                pouchItemName.text="Your pouch is empty.";
                pouchIcon.enabled=false;
                pouchDetails.text="";
                useSelected.gameObject.SetActive(false);
                convertSelected.gameObject.SetActive(false);
                gearHint.text="No items or treasures carried.";
                return;
            }
            var selected=inspectedItem.HasValue && ownedItems.Contains(inspectedItem.Value)
                ? inspectedItem.Value : ownedItems[Mathf.Clamp(previous,0,ownedItems.Length-1)];
            InspectStack(selected);
            RevealPouchRow(selected);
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
            gearHint.text=feedback;
        }
    }
}
