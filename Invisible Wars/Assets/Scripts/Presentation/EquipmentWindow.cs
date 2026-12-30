using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static InvisibleWars.HeroGear;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private sealed class GearCell
        {
            internal Button button;
            internal RawImage icon;
            internal Image rim;
            internal TMP_Text label;
        }

        private const int NoGear = -3;
        private readonly GearCell[] gearCells = new GearCell[GearStorage.CarryCapacity+2];
        private RectTransform gearPage, heroDrop, hpMeter, faithMeter;
        private TMP_Text gearTitle, gearHP, gearFaith, gearInfo, gearHint;
        private Button gearAction, discardSpareArmor;
        private bool confirmingArmorDiscard;
        private EquipmentPreview gearPreview;
        private RawImage gearGhost;
        private Image heroGlow;
        private int selectedGear = NoGear, draggedGear = NoGear;
        private static readonly Color Brass = new Color32(159,115,68,255);
        private static readonly Color Highlight = new Color32(255,208,97,255);
        private bool GearUnlocked => battle == null && !moving &&
            (betweenBoards ? merchantPanel && merchantPanel.activeInHierarchy :
                boardPanel.activeSelf || pouchPanel.activeSelf || visitingSanctuary);
        private GearCell Cell(int slot) => gearCells[slot+2];

        private static RectTransform GearPanel(Transform parent,string title,float x,float y,float right,float top,Color tint)
        {
            var rect=AddPanel(title,parent,new Vector2(x,y),new Vector2(right,top));
            var image=rect.GetComponent<Image>();
            image.color=tint;
            image.raycastTarget=false;
            return rect;
        }

        private TMP_Text GearText(RectTransform parent,string title,float x,float y,float right,float top,int size)
        {
            var label=AddText(title,parent,new Vector2(x,y),new Vector2(right,top));
            label.fontSizeMax=size;
            label.fontSizeMin=15;
            return label;
        }

        private void GearHeading(string title,float left,float right,out TMP_Text label)
        {
            label=GearText(gearPage,title,left,.887f,right,.98f,34);
            label.text=title;
            label.fontStyle=FontStyles.Bold;
            label.fontSizeMax=27;
            GearPanel(gearPage,"Rule",left,.87f,right,.873f,Brass);
            var diamond=GearPanel(gearPage,"Diamond",(left+right)/2,.871f,(left+right)/2,.871f,RpgUi.Gold);
            diamond.sizeDelta=new Vector2(12,12);
            diamond.localRotation=Quaternion.Euler(0,0,45);
        }

        private RectTransform GearMeter(string title,float y,Color color,out TMP_Text label)
        {
            label=GearText(gearPage,title,.029f,y,.143f,y+.06f,21);
            label.alignment=TextAlignmentOptions.MidlineLeft;
            var rail=GearPanel(gearPage,title+" rail",.153f,y+.016f,.276f,y+.04f,RpgUi.Deep);
            RpgUi.Frame(rail,Brass);
            return GearPanel(rail,title+" fill",.01f,.12f,.99f,.88f,color);
        }

        private static RawImage GearImage(Transform parent,string title)
        {
            var icon=new GameObject(title,typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            icon.transform.SetParent(parent,false);
            icon.raycastTarget=false;
            return icon;
        }

        private void CreateEquipment(RectTransform shell)
        {
            gearPage=GearPanel(shell,"Equipment",0,0,1,.875f,Color.clear);
            void TabIcon(Button b,string icon)
            {
                RpgUi.Icon(b,icon);
                var symbol=(RectTransform)b.transform.Find("Control icon");
                symbol.anchorMin=symbol.anchorMax=new Vector2(.145f,.5f);
                symbol.anchoredPosition=Vector2.zero;
                symbol.sizeDelta=Vector2.one*32;
                RpgUi.Place(b.GetComponentInChildren<TMP_Text>().rectTransform,.22f,.02f,.96f,.98f);
            }
            TabIcon(characterTabs[0],"profile");
            TabIcon(characterTabs[1],"satchel");
            TabIcon(characterTabs[2],"swords");
            TabIcon(characterBack,"dismiss");
            GearPanel(shell,"Tabs rule",.016f,.873f,.984f,.876f,Brass);
            foreach(float x in new[]{.302f,.624f}) GearPanel(gearPage,"Column divider",x,.12f,x+.001f,.967f,Brass);
            GearHeading("Hero",.045f,.266f,out gearTitle);
            GearHeading("Equipped",.33f,.596f,out middleTitle);
            GearHeading("Carried Gear",.652f,.966f,out rightTitle);
            heroDrop=GearPanel(gearPage,"Hero drop target",.016f,.242f,.295f,.855f,Color.clear);
            heroGlow=RpgUi.InterruptGlow(heroDrop);
            heroGlow.gameObject.SetActive(true);
            heroGlow.color=Color.clear;
            void Light(float y,float radius,Color color)
            {
                var glow=GearImage(heroDrop,"Portrait lighting");
                glow.texture=PrototypeArt.ReadTexture("MinisterRadiance");
                glow.color=color;
                RpgUi.Place(glow.rectTransform,0,y-radius,1,y+radius);
            }
            Light(.44f,.55f,new Color(1,.68f,.31f,.23f));
            Light(.10f,.12f,new Color(1,.67f,.22f,.65f));
            Light(.09f,.061f,new Color(0,0,0,.94f));
            gearPreview=heroDrop.gameObject.AddComponent<EquipmentPreview>();
            var actor=gearPreview.Actor=GearImage(heroDrop,"Hero stance");
            actor.uvRect=new Rect(1,0,-1,1);
            actor.gameObject.AddComponent<AspectRatioFitter>().aspectMode=AspectRatioFitter.AspectMode.FitInParent;
            hpMeter=GearMeter("HP",.178f,RpgUi.Health,out gearHP);
            faithMeter=GearMeter("Faith",.111f,RpgUi.Faith,out gearFaith);
            equipmentContent=GearPanel(gearPage,"Equipment slots",0,0,1,1,Color.clear);
            CreateCell(equipmentContent,WeaponSlot,.316f,.534f,.61f,.812f);
            CreateCell(equipmentContent,ArmorSlot,.316f,.196f,.61f,.502f);

            var area=GearPanel(equipmentContent,"Carried slots",.64f,.396f,.98f,.829f,Color.clear);
            var grid=GearPanel(area,"Grid",0,0,1,1,Color.clear);
            var fit=grid.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectRatio=2;
            fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;
            for(int i=0;i<GearStorage.CarryCapacity;i++)
            {
                float x=(i%4)*.25f, y=i<4 ? .5f : 0;
                CreateCell(grid,i,x+.01f,y+.02f,x+.24f,y+.48f);
            }
            GearPanel(equipmentContent,"Comparison rule",.651f,.371f,.967f,.374f,Brass);
            gearInfo=GearText(equipmentContent,"Comparison",.65f,.115f,.853f,.36f,20);
            gearInfo.alignment=TextAlignmentOptions.MidlineLeft;
            gearAction=AddButton("Equip",equipmentContent,.864f,.98f,UseSelectedGear,.19f,.285f);
            gearAction.GetComponentInChildren<TMP_Text>().fontSizeMax=21;
            RpgUi.StyleButton(gearAction,true);
            discardSpareArmor = AddButton("Leave spare", equipmentContent, .864f, .98f, LeaveSelectedSpare, .101f, .181f);
            GearPanel(gearPage,"Footer rule",.026f,.091f,.974f,.094f,Brass);
            gearHint=GearText(gearPage,"Gear hint",.028f,.009f,.972f,.084f,19);
            gearHint.fontStyle=FontStyles.Italic;
            gearHint.color=RpgUi.Muted;
            gearGhost=GearImage(gearPage,"Dragged gear");
            gearGhost.rectTransform.sizeDelta=Vector2.one*118;
            gearGhost.color=new Color(1,1,1,.8f);
            gearGhost.enabled=false;
        }

        private void CreateCell(RectTransform parent,int slot,float x,float y,float right,float top)
        {
            var cell=gearCells[slot+2]=new GearCell();
            var button=cell.button=AddButton("",parent,x,right,()=>SelectGear(slot),y,top);
            button.name=slot==WeaponSlot ? "Weapon" : slot==ArmorSlot ? "Armor" : "Carried "+(slot+1);
            button.image.color=slot<0 ? new Color32(54,38,26,255) : new Color32(41,30,22,255);
            var rect=(RectTransform)button.transform;
            cell.rim=RpgUi.InterruptGlow(rect);
            cell.rim.gameObject.SetActive(true);
            cell.icon=GearImage(rect,"Illustration");
            cell.icon.texture=Resources.Load<Texture2D>("GearAtlas");
            var frame=GearPanel(rect,"Icon bounds",.036f,.08f,slot<0?.388f:.94f,.92f,Color.clear);
            cell.icon.transform.SetParent(frame,false);
            cell.icon.color=Color.white;
            cell.icon.gameObject.AddComponent<AspectRatioFitter>().aspectMode=AspectRatioFitter.AspectMode.FitInParent;
            cell.label=button.GetComponentInChildren<TMP_Text>();
            cell.label.transform.SetAsLastSibling();
            cell.label.fontSizeMax=slot<0?22:19;
            if (slot<0)
            {
                GearPanel(rect,"Inset rule",.408f,.135f,.411f,.865f,Brass);
                RpgUi.Place(cell.label.rectTransform,.446f,.048f,.978f,.952f);
                cell.label.alignment=TextAlignmentOptions.MidlineLeft;
            }
            else
            {
                RpgUi.Place(cell.label.rectTransform,.53f,.035f,.932f,.34f);
                cell.label.alignment=TextAlignmentOptions.BottomRight;
                cell.label.fontStyle=FontStyles.Bold;
                var shadow=cell.label.gameObject.AddComponent<Shadow>();
                shadow.effectDistance=new Vector2(2,-2);
            }
            var drag=button.gameObject.AddComponent<ParcelDrag>();
            drag.Begin=e=>BeginGearDrag(slot,e);
            drag.Move=MoveGearGhost;
            drag.End=e=>EndGearDrag(slot,e);
            drag.Hover=over=>
            {
                if (draggedGear==NoGear) CompareGear(over && gear.Piece(slot).HasValue ? slot : selectedGear);
            };
        }

        private void ShowGearArt(RawImage icon,GearPiece piece)
        {
            if (occupation==HeroOccupation.Watchman)
            {
                icon.texture=Resources.Load<Texture2D>(piece.weapon?"WatchmanHookIcon":"WatchmanJacketIcon");
                icon.uvRect=new Rect(0,0,1,1);
                return;
            }
            bool custom=occupation==HeroOccupation.Psalmist&&(piece.weapon||piece.resistance is not (ChestResistance.Burn or ChestResistance.Poison));
            icon.texture=Resources.Load<Texture2D>(custom?(piece.weapon?"SelahLyreIcon":"SelahMantleIcon"):"GearAtlas");
            icon.uvRect=custom?new Rect(0,0,1,1):GearUV(piece);
        }

        private Rect GearUV(GearPiece piece)
        {
            int first=occupation switch
            {
                HeroOccupation.ProdigalSon=>0, HeroOccupation.Archaeologist=>2,
                HeroOccupation.BibleScholar=>4, HeroOccupation.Minister=>6, _=>8
            };
            int index=piece.weapon ? first : piece.resistance switch
            {
                ChestResistance.Burn=>10, ChestResistance.Poison=>11, _=>first+1
            };
            return new Rect(index%4*.25f,(2-index/4)/3f,.25f,1f/3);
        }

        private void RefreshHeroPreview()
        {
            gearTitle.text=$"{HeroOccupations.Name(occupation)}  ·  Lv {run.HeroLevel}";
            gearTitle.textWrappingMode=TextWrappingModes.NoWrap;
            bool boxer=occupation==HeroOccupation.ProdigalSon;
            // The combat sprites include different amounts of clear space for weapon swings.
            // Crop the fixed texture canvas, keeping the same framing through the full idle.
            var crop=occupation switch
            {
                HeroOccupation.ProdigalSon=>new Vector3(.5f,.442f,.70f),
                HeroOccupation.Archaeologist=>new Vector3(.348f,.453f,.60f),
                HeroOccupation.Psalmist=>new Vector3(.48f,.49f,1f),
                HeroOccupation.Minister=>new Vector3(.5f,.43f,.81f),
                HeroOccupation.BibleScholar=>new Vector3(.46f,.43f,.68f),
                _=>new Vector3(.51f,.484f,.72f)
            };
            gearPreview.Actor.uvRect=new Rect(1-crop.x+crop.z*.5f,crop.y-crop.z*.5f,-crop.z,crop.z);
            if(occupation==HeroOccupation.Watchman)gearPreview.Actor.uvRect=new Rect(.07f,.12f,.86f,.86f);
            gearPreview.Still=reduceStoryMotion;
            gearPreview.Show(EquippedCombatClip,boxer);
            gearHP.text=$"HP   {InspectedHealth}/{InspectedMaxHealth}";
            gearFaith.text=$"Faith   {InspectedFaith}/{InspectedMaxFaith}";
            hpMeter.anchorMax=new Vector2(.01f+.98f*Mathf.Clamp01((float)InspectedHealth/Mathf.Max(1,InspectedMaxHealth)),.88f);
            faithMeter.anchorMax=new Vector2(.01f+.98f*Mathf.Clamp01((float)InspectedFaith/Mathf.Max(1,InspectedMaxFaith)),.88f);
        }

        private void RefreshGear()
        {
            rightTitle.text = $"Spare armor {gear.Storage.CarriedArmorCount}/{GearStorage.SpareArmorLimit}";
            gearPreview.Show(EquippedCombatClip,occupation==HeroOccupation.ProdigalSon);
            int first=gear.Worn(false).HP==0?gear.SpareArmorSlot():NoGear;
            if(first<0)first=NoGear;
            for(int i=ArmorSlot;i<GearStorage.CarryCapacity;i++)
            {
                var cell=Cell(i);
                var piece=gear.Piece(i);
                cell.icon.enabled=piece.HasValue;
                cell.label.text="";
                if (piece is not GearPiece p) continue;
                if (first==NoGear && i>=0) first=i;
                ShowGearArt(cell.icon,p);
                string type=p.weapon?"Weapon":"Armor";
                if(i>=0)RpgUi.Place(cell.label.rectTransform,p.weapon?.53f:.04f,.035f,.932f,.34f);
                string condition=p.weapon?"":$"  {p.HP}/{p.MaxHP}";
                cell.label.text=i>=0 ? $"<mark=#241609EE> +{p.rank}{condition} </mark>" :
                    $"<color=#93DFD1><size=85%>{type}</size></color>\n<b>{GearName(p)}</b>" +
                    (p.weapon ? "" : $"\n<size=82%>Durability  {p.HP}/{p.MaxHP}</size>");
            }
            SelectGear(selectedGear==NoGear || !gear.Piece(selectedGear).HasValue ? first : selectedGear);
        }

        private string GearName(GearPiece piece) => piece.Label(occupation);

        private void SelectGear(int slot)
        {
            if (slot!=NoGear && !gear.Piece(slot).HasValue) return;
            selectedGear=slot;
            confirmingArmorDiscard = false;
            for(int i=ArmorSlot;i<GearStorage.CarryCapacity;i++)
            {
                var rim=Cell(i).rim;
                rim.color=i==slot ? Highlight : new Color32(144,102,56,110);
                rim.rectTransform.offsetMin=Vector2.one*(i==slot?-2:0);
                rim.rectTransform.offsetMax=-rim.rectTransform.offsetMin;
            }
            var item=slot==NoGear ? null : gear.Piece(slot);
            discardSpareArmor.gameObject.SetActive(slot >= 0 && item is GearPiece spare && !spare.weapon);
            discardSpareArmor.interactable = GearUnlocked;
            discardSpareArmor.GetComponentInChildren<TMP_Text>(true).text = "Leave spare";
            gearAction.gameObject.SetActive(item.HasValue);
            gearAction.GetComponentInChildren<TMP_Text>(true).text=slot<0?"Unequip":"Equip";
            gearAction.interactable=GearUnlocked && item.HasValue && (slot>=0 ||
                Removable(item.Value) && gear.Storage.FreeSlotFor(item.Value)>=0);
            gearHint.text=!GearUnlocked ? "Equipment changes are unavailable during this encounter." :
                gear.Worn(false).HP==0 && gear.SpareArmorSlot()>=0 ? "Armor broken. Select a spare in Carried Gear and choose Equip." :
                gear.Worn(false).HP==0 ? "Armor broken. Use a repair kit on the board or visit a merchant for repairs." :
                slot<0 && item.HasValue && !Removable(item.Value) ? "Starting equipment must stay equipped until replaced." :
                slot==ArmorSlot && gear.Storage.CarriedArmorCount>=GearStorage.SpareArmorLimit ? "You can carry two spare armor pieces. Equip a spare to swap." :
                gear.Storage.FreeSlot()<0 ? "Carried gear is full. Swap a piece with its matching slot." :
                "Drag gear to your hero or an equipment slot.";
            CompareGear(slot);
        }
        private void CompareGear(int slot)
        {
            if (slot==NoGear) { gearInfo.text="No carried gear"; return; }
            var item=gear.Piece(slot).Value;
            var old=gear.Worn(item.weapon);
            string Stat(string name,int value,int before,string suffix="")
            {
                string color=value>before ? "8DE39F" : value<before ? "FC9087" : "F5E7CF";
                string delta=value==before ? "" : $"  ({value-before:+0;-0})";
                return $"<color=#{color}>{name} {value}{suffix}{delta}</color>";
            }
            string result=$"<b>{GearName(item)}</b>\n";
            if (item.weapon) result+="<color=#93DFD1>Weapon</color>\n"+Stat("Trigger damage",item.rank,old.rank);
            else
            {
                string Soak(string name,ChestResistance kind) => Stat(name,item.Protection(2,kind),old.Protection(2,kind));
                result+=item.Trait+"\n"+Stat("Durability",item.HP,old.HP,"/"+item.MaxHP)+"\n"+Soak("Physical",ChestResistance.None)+
                    "\n"+Soak("Burn",ChestResistance.Burn)+"\n"+Soak("Poison",ChestResistance.Poison);
            }
            gearInfo.text=result;
        }

        private void UseSelectedGear()
        {
            if (!gearAction.interactable || selectedGear==NoGear) return;
            var item = gear.Piece(selectedGear).Value;
            int target=selectedGear<0 ? gear.Storage.FreeSlotFor(item) : item.weapon ? WeaponSlot : ArmorSlot;
            TransferGear(selectedGear,target);
        }

        private void LeaveSelectedSpare()
        {
            if (!GearUnlocked || selectedGear < 0 || gear.Storage.At(selectedGear) is not GearPiece piece || piece.weapon)
                return;
            if (!confirmingArmorDiscard)
            {
                confirmingArmorDiscard = true;
                discardSpareArmor.GetComponentInChildren<TMP_Text>(true).text = "Confirm leave";
                gearHint.text = $"Leave {GearName(piece)} behind permanently? Select another slot to cancel.";
                return;
            }
            var storage = gear.Storage;
            storage.Put(selectedGear, null);
            gear = gear.WithStorage(storage);
            selectedGear = NoGear;
            RefreshGear();
            RefreshArmorReminder();
        }

        private void TransferGear(int source,int target)
        {
            if (!TryMoveOwnedGear(source, target)) return;
            selectedGear=target;
            if (visitingSanctuary && sanctuary.activeSelf) RefreshSanctuary();
            RefreshGear();
        }

        private bool TryMoveOwnedGear(int source, int target)
        {
            if (!GearUnlocked || !gear.CanMove(source, target)) return false;
            gear = gear.Move(source, target);
            if (source < 0 || target < 0) boardActors?.SetOccupation(occupation, EquippedCombatClip);
            RefreshArmorReminder();
            return true;
        }

        private void BeginGearDrag(int source,PointerEventData e)
        {
            if (!GearUnlocked || gear.Piece(source) is not GearPiece item || source<0 && !Removable(item)) return;
            e.eligibleForClick=false;
            SelectGear(source);
            draggedGear=source;
            gearGhost.texture=Cell(source).icon.texture;
            gearGhost.uvRect=Cell(source).icon.uvRect;
            gearGhost.enabled=true;
            MoveGearGhost(e);
            var mutedRed=new Color32(175,87,75,255);
            heroGlow.color=source>=0 ? Highlight : mutedRed;
            for(int i=ArmorSlot;i<GearStorage.CarryCapacity;i++)
                Cell(i).rim.color=gear.CanMove(source,i) ? i<0 || source<0 ? Highlight : Brass : mutedRed;
            gearHint.text="Drop on gold to change equipment. Drop in the grid to rearrange.";
        }

        private void MoveGearGhost(PointerEventData e)
        {
            if (draggedGear==NoGear) return;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(gearPage,e.position,e.pressEventCamera,out var point))
                gearGhost.rectTransform.localPosition=point;
        }

        private void EndGearDrag(int source,PointerEventData e)
        {
            if (draggedGear!=source) return;
            CancelGearDrag();
            bool Contains(RectTransform rect) => RectTransformUtility.RectangleContainsScreenPoint(rect,e.position,e.pressEventCamera);
            if (source>=0 && Contains(heroDrop))
            {
                TransferGear(source,gear.Piece(source).Value.weapon ? WeaponSlot : ArmorSlot);
                return;
            }
            for(int i=ArmorSlot;i<GearStorage.CarryCapacity;i++)
                if (Contains((RectTransform)Cell(i).button.transform)) { TransferGear(source,i); return; }
        }

        private void CancelGearDrag()
        {
            if (draggedGear==NoGear) return;
            draggedGear=NoGear;
            gearGhost.enabled=false;
            heroGlow.color=Color.clear;
            SelectGear(selectedGear);
        }
    }
}
