using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    // Only the sample frames in Arrange UI receive this component.
    internal sealed class LayoutDragHandle : MonoBehaviour, IDragHandler
    {
        public Action<Vector2> Move;
        public void OnDrag(PointerEventData e)
        {
            var parent = (RectTransform)transform.parent;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, e.position, e.pressEventCamera, out var current)
                && RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, e.position - e.delta, e.pressEventCamera, out var previous))
                Move?.Invoke(current - previous);
        }
    }

    public sealed partial class BoardPrototypeController
    {
        private enum LayoutPart { Commands, Question, Result, Hero, Enemy, RetiredVault, Inventory, Merchant, MapEffects, HeroEffects, EnemyEffects
            , PartyDock, IntentDock, ActionDock, Plates, Victory, TurnOrder, CombatList, TitleMenu,
            LoadGame, NameSave, DeleteSave, Found, Encounter, Journey, MenuButton, Defeat, Guide, Settlement

        }
        private static string LayoutKey =>
#if UNITY_EDITOR
            UnityEditor.SessionState.GetBool("InvisibleWars.TestInventoryLayout",false) ? "CombatLayout.v1.InventoryQA" :
#endif
            "CombatLayout.v1";
        [Serializable] private class LayoutSettings
        {
            public int size, inventorySteps, merchantSteps, mapSteps, heroSteps, enemySteps;
            public int partySize, intentSize, actionSize, plateSize, victorySteps, turnSize, listSize, titleSteps;
            public int loadSteps, nameSteps, deleteSteps, foundSteps, encounterSteps, journeySteps, menuSteps, defeatSteps, guideSteps, settlementSteps;

            public bool locked = true, linked = true;
            public Vector2[] positions = { new(1,0), new(1,0), new(1,0), new(0,0), new(.5f,1), new(.5f,.5f), new(.5f,.5f), new(.29f,.5f), -Vector2.one, -Vector2.one, -Vector2.one
                , new(.008f,.011f), new(.41f,.011f), new(.5f,.011f), new(.5f,.5f), new(.5f,.5f), new(0,1), -Vector2.one, new(.5f,.5f),
                new(.5f,.5f), new(.5f,.5f), new(.5f,.5f), new(.5f,.5f), new(.5f,.5f), new(.5f,.04f), new(.985f,.99f), new(.5f,.5f), new(.5f,.5f), new(.5f,.5f)

            };
        }

        private LayoutSettings layout = new();
        private RectTransform layoutScreen, layoutEditor, sampleScreen, sampleArea;
        private readonly RectTransform[] samples = new RectTransform[Enum.GetValues(typeof(LayoutPart)).Length];
        private Button arrangeButton, sizeButton, lockButton, linkButton, partButton, previewButton;
        private Button[] placementButtons;
        private TMP_Text layoutHint;
        private LayoutPart editingPart = LayoutPart.ActionDock;
        private Vector2 lastLayoutSize;
        private float lastCanvasScale;
        private bool readingExpanded;
        private float learningReviewHeight=300;
        private float previewStarted = -1;
        private RawImage previewHero, previewEnemy;
        private Texture heroIdlePreview, enemyIdlePreview;
        private Texture2D[] previewSwing, previewReaction;
        private bool Arranging => layoutEditor != null && layoutEditor.gameObject.activeSelf;
        private Canvas layoutCanvas;
        private bool UsesCombatFrames => onBattleStage || InMosesQuiz;
        private const float SmallFrameScale = .75f;
        private float LayoutScale => (layout.size == 2 ? 1.4f : layout.size == 1 ? 1.2f : layout.size == 3 ? SmallFrameScale : 1f)
            / Mathf.Max(1f, layoutCanvas.scaleFactor / 1.35f);
        private static readonly string[] PartNames = { "Commands", "Question", "Result", "Hero nameplate", "Enemy nameplate", "Unused", "Character & Inventory", "Merchant Window", "Map status icons", "Hero status icons", "Enemy status icons"
            , "Party information", "Tactical information", "Combat command dock", "Combatant nameplates", "Victory Rewards", "Turn order", "Combat lists", "Title menu",
            "Load game", "Name save", "Delete save", "Item found", "Encounter", "Journey challenges", "Menu button", "Defeat", "Game guide", "Settlement"

        };

        private void LoadLayout()
        {
            try
            {
                if (!PlayerPrefs.HasKey(LayoutKey)) return;
                ReadLayout(PlayerPrefs.GetString(LayoutKey, "{}"));
            }
            catch (ArgumentException) { layout = new LayoutSettings(); }
        }

        private void ReadLayout(string json)
        {
            var data = JsonUtility.FromJson<LayoutSettings>(json);
            if (data?.positions?.Length == 5)
            {
                Array.Resize(ref data.positions, 6);
                data.positions[5] = Vector2.one * .5f;
            }
            if (data?.positions?.Length == 6)
            {
                Array.Resize(ref data.positions,7);
                data.positions[6]=Vector2.one*.5f;
            }
            if(data?.positions?.Length is 7 or 11 or 15 or 16)
            {
                // Release 92 lists inherited the dock size, clamped to 85-125%.
                data.listSize=Mathf.Clamp(data.actionSize,-3,5);
                var extended=new LayoutSettings().positions;
                Array.Copy(data.positions,extended,data.positions.Length);
                data.positions=extended;
            }
            if (data?.positions?.Length is 18 or 19 or 26 or 27 or 28)
            {
                var extended = new LayoutSettings().positions;
                Array.Copy(data.positions, extended, data.positions.Length);
                data.positions = extended;
            }
            if (data?.positions?.Length == samples.Length)
            {
                data.inventorySteps=Mathf.Clamp(data.inventorySteps,-2,10);
                data.size = Mathf.Clamp(data.size, 0, 3);
                foreach (var pos in data.positions)
                    if (!float.IsFinite(pos.x) || !float.IsFinite(pos.y)) return;
                layout = data;
                for(var p=LayoutPart.Merchant;(int)p<samples.Length;p++)
                    Steps(p)=Mathf.Clamp(Steps(p),p==LayoutPart.Merchant?-2:-4,10);
            }
        }

        private void PersistLayout()
        {
            PlayerPrefs.SetString(LayoutKey, JsonUtility.ToJson(layout));
            PlayerPrefs.Save();
        }

        private int PositionIndex(LayoutPart part) => layout.linked && part <= LayoutPart.Result ? 0 : (int)part;

        // Work in canvas units. Position fractions describe the remaining travel after
        // subtracting the displayed panel size, so edge-aligned frames stay on screen.
        // Use the current encounter when it has more reactions than the standard six.
        private float CommandWidth
        {
            get
            {
                if (!nativeCommands || !battlePanel.activeSelf) return 1032;
                int count = 0;
                foreach (Transform child in nativeCommands)
                    if (child.gameObject.activeSelf) count++;
                var group = nativeCommands.GetComponent<HorizontalLayoutGroup>();
                return Mathf.Max(1032, 32 + count * NativeCommandWidth + Mathf.Max(0, count - 1) * group.spacing);
            }
        }

        private ref int Steps(LayoutPart part)
        {
            switch(part)
            {
                case LayoutPart.TurnOrder:return ref layout.turnSize;
                case LayoutPart.CombatList:return ref layout.listSize;
                case LayoutPart.Victory:return ref layout.victorySteps;
                case LayoutPart.TitleMenu:return ref layout.titleSteps;
                case LayoutPart.LoadGame:return ref layout.loadSteps;
                case LayoutPart.NameSave:return ref layout.nameSteps;
                case LayoutPart.DeleteSave:return ref layout.deleteSteps;
                case LayoutPart.Found:return ref layout.foundSteps;
                case LayoutPart.Encounter:return ref layout.encounterSteps;
                case LayoutPart.Journey:return ref layout.journeySteps;
                case LayoutPart.MenuButton:return ref layout.menuSteps;
                case LayoutPart.Defeat:return ref layout.defeatSteps;
                case LayoutPart.Guide:return ref layout.guideSteps;
                case LayoutPart.Settlement:return ref layout.settlementSteps;
                case LayoutPart.Merchant:return ref layout.merchantSteps;
                case LayoutPart.MapEffects:return ref layout.mapSteps;
                case LayoutPart.HeroEffects:return ref layout.heroSteps;
                case LayoutPart.EnemyEffects:return ref layout.enemySteps;
                case LayoutPart.PartyDock:return ref layout.partySize;
                case LayoutPart.IntentDock:return ref layout.intentSize;
                case LayoutPart.ActionDock:return ref layout.actionSize;
                case LayoutPart.Plates:return ref layout.plateSize;

                default:return ref layout.inventorySteps;
            }
        }

        private Vector2 SampleSize(LayoutPart part) => part switch
        {
            LayoutPart.TurnOrder => new(712,120),
            LayoutPart.CombatList => new(548,410),
            LayoutPart.Victory => new(1260,826),
            LayoutPart.TitleMenu => new(506,262),
            LayoutPart.LoadGame => new(960,548),
            LayoutPart.NameSave or LayoutPart.DeleteSave => new(800,418),
            LayoutPart.Found => new(880,484),
            LayoutPart.Encounter => new(952,532),
            LayoutPart.Journey => new(1190,316),
            LayoutPart.MenuButton => new(158,64),
            LayoutPart.Defeat => new(908,408),
            LayoutPart.Guide => new(1100,720),
            LayoutPart.Settlement => new(650,410),
            LayoutPart.Merchant => new(998,734),
            >= LayoutPart.MapEffects => new(178,40),
            LayoutPart.RetiredVault => new(740,370),
            LayoutPart.Inventory => new(1152,594),
            LayoutPart.Commands => new(CommandWidth, CommandPreviewHeight),
            LayoutPart.Question => new(1040,508),
            LayoutPart.Result => new(layout.size == 2 ? 940 : layout.size == 1 ? 990 : 1040, Arranging ? ReviewPreviewHeight : readingExpanded ? learningReviewHeight : 145),
            LayoutPart.Hero => new(360,200),
            _ => new(360,180)
        };

        private Vector2 FrameArea(LayoutPart part)
        {
            Vector2 screen = layoutScreen.rect.size;
            // Keep the Menu button accessible in the upper right.
            if (part < LayoutPart.RetiredVault || part is LayoutPart.TurnOrder or LayoutPart.CombatList)
                screen.y -= 76 * Mathf.InverseLerp(.5f, .8f, layout.positions[PositionIndex(part)].x);
            return Vector2.Max(Vector2.one, screen);
        }

        private float FrameScale(LayoutPart part, Vector2 natural)
        {
            var area = FrameArea(part);
            if(part is LayoutPart.TurnOrder or LayoutPart.CombatList)
            {
                var view=layoutScreen.rect.size;
                return Mathf.Min(view.x/1920f,view.y/1080f)*(1+.05f*Steps(part));
            }
            if (part>=LayoutPart.Inventory)
                return Mathf.Min(area.x/natural.x,area.y/natural.y,1f+.05f*Steps(part));
            float scale = Mathf.Min(LayoutScale, area.x / Mathf.Max(1, natural.x));
            scale = Mathf.Min(scale, area.y / Mathf.Max(1, natural.y));
            // Reserve room for the hero beside the dock on narrower screens.
            if (part is LayoutPart.Commands or LayoutPart.Question or LayoutPart.Result or LayoutPart.Hero)
            {
                float available = layoutScreen.rect.width;
                float shared = Mathf.Min(LayoutScale, available / (1040 + 360 + 16));
                scale = Mathf.Min(scale, shared);
                if (part == LayoutPart.Commands)
                    scale = Mathf.Min(scale, (available - 360 * shared - 16) / CommandWidth);
            }
            return scale;
        }

        // The same canvas-space rectangle drives the editor, both renderers
        // and the area that tactical nameplates must avoid.
        private Vector2 CombatWindowPosition(LayoutPart part)
        {
            var pos=layout.positions[(int)part];
            if(part==LayoutPart.CombatList&&pos.x<0)return new Vector2(.44f,.38f);
            return new Vector2(Mathf.Clamp01(pos.x),Mathf.Clamp01(pos.y));
        }
        private Rect CombatWindowBounds(LayoutPart part,Vector2 natural)
        {
            var extent=natural*FrameScale(part,natural);
            return new Rect(Vector2.Scale(FrameArea(part)-extent,CombatWindowPosition(part)),extent);
        }
        private void PlaceCombatFrame(RectTransform rect, LayoutPart part, bool sample = false)
        {
            if (!rect || !layoutScreen) return;
            Vector2 screen = layoutScreen.rect.size;
            if (screen.x <= 0 || screen.y <= 0) return;
            if(part is LayoutPart.TurnOrder or LayoutPart.CombatList)
            {
                var natural=SampleSize(part);
                rect.anchorMin=rect.anchorMax=rect.pivot=Vector2.zero;
                rect.sizeDelta=natural;
                rect.localScale=Vector3.one*FrameScale(part,natural);
                rect.anchoredPosition=CombatWindowBounds(part,natural).position;
                return;
            }
            if(part is >=LayoutPart.PartyDock and <=LayoutPart.Plates){PlaceTacticalPanel(rect,part);return;}

            if(part is >=LayoutPart.MapEffects and <=LayoutPart.EnemyEffects)
            {
                PlaceIcons(rect,part,4,true);
                return;
            }
            var pos = Vector2.Min(Vector2.one, Vector2.Max(Vector2.zero, layout.positions[PositionIndex(part)]));
            // ContentSizeFitter owns native dimensions. Matching pivots and anchors keep
            // the saved fraction of free travel as text or status lists change height.
            if (sample || !rect.GetComponent<BattleLayoutOwned>()) rect.sizeDelta = SampleSize(part);
            rect.anchorMin = rect.anchorMax = rect.pivot = pos;
            rect.localScale = Vector3.one * FrameScale(part, rect.rect.size);
            rect.anchoredPosition = (FrameArea(part) - screen) * pos;
            // Make room below a bottom-docked HUD only while its automatic strip is visible.
            if(part is LayoutPart.Hero or LayoutPart.Enemy)
            {
                var strip=part==LayoutPart.Hero?LayoutPart.HeroEffects:LayoutPart.EnemyEffects;
                var row=part==LayoutPart.Hero?heroRow:enemyRow;
                if(layout.positions[(int)strip].x<0 && (sample?editingPart==strip:row!=null && row.Frame.gameObject.activeSelf))
                {
                    float room=40*FrameScale(strip,SampleSize(strip))+6;
                    float available=screen.y-rect.rect.height*rect.localScale.y;
                    float bottom=available*pos.y+rect.anchoredPosition.y;
                    if(bottom<room && available>=room)rect.anchoredPosition+=Vector2.up*(room-bottom);
                }
            }
        }

        private void RefreshBattleFrames()
        {
            for (var p = LayoutPart.LoadGame; p <= LayoutPart.Defeat; p++)
                PlaceCombatFrame(campaignPages[p - LayoutPart.LoadGame], p);
            if (exitButton) PlaceCombatFrame((RectTransform)exitButton.transform, LayoutPart.MenuButton);
            if(titleActions&&layoutScreen)PlaceCombatFrame(titleActions,LayoutPart.TitleMenu);
            if(turnRibbon)PlaceCombatFrame(turnRibbon,LayoutPart.TurnOrder);
            if(tactics!=null&&control&&control.gameObject.activeSelf)
                PlaceCombatFrame(control,reviewing?LayoutPart.Result:cardQuestion?LayoutPart.Question:LayoutPart.ActionDock);
            if (lootWindow && lootPanel.activeSelf) PlaceCombatFrame(lootWindow,LayoutPart.Victory);
            if (victoryWindow && clearPanel.activeSelf) PlaceCombatFrame(victoryWindow,LayoutPart.Victory);
            if (merchantWindow && merchantPanel.activeSelf) PlaceCombatFrame(merchantWindow,LayoutPart.Merchant);
            if (settlementWindow && sanctuary.activeSelf) PlaceCombatFrame(settlementWindow, LayoutPart.Settlement);
            if (gameGuide) PlaceCombatFrame(gameGuide, LayoutPart.Guide);
            if (characterWindow) PlaceCombatFrame((RectTransform)characterWindow.transform,LayoutPart.Inventory);
            if (!layoutScreen || !questionPanel || !reviewDock) return;
            RefreshQuestionSizing();
            if(!Arranging&&readingExpanded)refreshReviewWidth?.Invoke();
            PlaceCombatFrame((RectTransform)questionPanel.transform, LayoutPart.Question);
            PlaceCombatFrame(reviewDock, LayoutPart.Result);
            if (!UsesCombatFrames) return;
            RefreshCommandSizing();
            PlaceCombatFrame((RectTransform)battlePanel.transform, LayoutPart.Commands);
            PlaceCombatFrame((RectTransform)heroHealthLabel.transform.parent, LayoutPart.Hero);
            PlaceCombatFrame((RectTransform)enemyHealthLabel.transform.parent, LayoutPart.Enemy);
        }

        private void CreateLayoutSettings(RectTransform screen, RectTransform options)
        {
            layoutScreen = screen;
            layoutCanvas = screen.GetComponent<Canvas>();
            LoadLayout();
            arrangeButton = AddButton("Arrange UI", options,.51f,.88f,OpenLayoutEditor,.43f,.53f);
            RpgUi.Place((RectTransform)resumeButton.transform,.12f,.43f,.49f,.53f);
        }

        private HeroOccupation? layoutSampleHero;

        private void OpenLayoutEditor()
        {
            if (!layoutEditor) BuildLayoutEditor();
            // A second campaign can open the same editor with a different hero.
            // Keep the draggable frames and their saved positions across switches.
            if(layoutSampleHero!=occupation)
            {
                foreach(var part in new[]{LayoutPart.ActionDock,LayoutPart.CombatList,LayoutPart.Journey})
                {
                    var frame=samples[(int)part];
                    for(int i=frame.childCount-1;i>=0;i--)
                    {
                        var child=frame.GetChild(i);
                        child.gameObject.SetActive(false);
                        child.SetParent(null,false);
                        Destroy(child.gameObject);
                    }
                    PopulateSample(frame,part);
                }
                layoutSampleHero=occupation;
            }
            string clip = EquippedCombatClip;
            heroIdlePreview = PrototypeArt.ReadTexture(clip + "Guard_00");
            previewHero.texture = heroIdlePreview;
            previewSwing = PrototypeArt.ReadFrames(clip + "Attack", occupation == HeroOccupation.Minister ? 14 : 10);
            menuOptions.SetActive(false);
            layoutEditor.gameObject.SetActive(true);
            BuildInventorySample();
            previewStarted = -1;
            RefreshLayoutEditor();
            EventSystem.current?.SetSelectedGameObject(lockButton.gameObject);
        }

        private GameObject inventorySample;

        // An inert copy lets the editor drag the frame without consuming items.
        private void BuildInventorySample()
        {
            if (inventorySample) { inventorySample.SetActive(false); Destroy(inventorySample); }
            bool visible=CharacterIsOpen;
            int previousTab=characterTab;
            if (!visible)
            {
                characterWindow.transform.SetParent(exitMenu.transform,false);
                characterWindow.SetActive(true);
                characterTab=2;
                RefreshCharacter();
            }
            inventorySample=Instantiate(characterWindow,samples[(int)LayoutPart.Inventory],false);
            inventorySample.AddComponent<CanvasGroup>().blocksRaycasts=false;
            foreach(var selectable in inventorySample.GetComponentsInChildren<Selectable>(true))
                selectable.enabled=false;
            var rect=(RectTransform)inventorySample.transform;
            rect.pivot=Vector2.one*.5f;
            rect.localScale=Vector3.one;
            RpgUi.Place(rect,0,0,1,1);
            if (!visible)
            {
                characterWindow.SetActive(false);
                characterTab=previousTab;
            }
        }

        private void CloseLayoutEditor()
        {
            PersistLayout();
            layoutEditor.gameObject.SetActive(false);
            previewStarted = -1;
            menuOptions.SetActive(true);
            RefreshBattleFrames();
            if(tactics!=null&&!playingMoves&&trivia==null&&!pouchPanel.activeSelf)DisplayTactics();

            EventSystem.current?.SetSelectedGameObject(arrangeButton.gameObject);
        }

        private void BuildLayoutEditor()
        {
            layoutEditor = AddPanel("Combat layout settings",exitMenu.transform,Vector2.zero,Vector2.one);
            sampleArea = AddPanel("Layout preview area",layoutEditor,new Vector2(.015f,.22f),new Vector2(.985f,.995f));
            sampleScreen = AddPanel("Sample battlefield",sampleArea,Vector2.one*.5f,Vector2.one*.5f);
            PreviewArt("Story/NoahForecourt",Vector2.zero,Vector2.one);
            previewHero = PreviewArt("PrototypeArt/KnightBladeGuard_00",new Vector2(.12f,.39f),new Vector2(.30f,.73f));
            previewEnemy = PreviewArt("PrototypeArt/BoardScaffoldWrecker",new Vector2(.69f,.39f),new Vector2(.87f,.73f));
            previewHero.uvRect = new Rect(1,0,-1,1);
            heroIdlePreview = previewHero.texture;
            enemyIdlePreview = previewEnemy.texture;
            previewReaction = PrototypeArt.ReadFrames("BoardScaffoldWreckerHit",3);
            for (int i = 0; i < samples.Length; i++)
            {
                var part = (LayoutPart)i;
                var frame = samples[i] = AddPanel(PartNames[i],sampleScreen,Vector2.zero,Vector2.one);
                // Retain indices for saved layouts. These slots have no separate campaign window.
                if(part is LayoutPart.Commands or LayoutPart.PartyDock or LayoutPart.IntentDock){frame.gameObject.SetActive(false);continue;}
                if(part is LayoutPart.Merchant or LayoutPart.Question or LayoutPart.Result or LayoutPart.TurnOrder or LayoutPart.CombatList or LayoutPart.ActionDock or >= LayoutPart.TitleMenu)frame.GetComponent<Image>().color=Color.clear;
                else RpgUi.Frame(frame,RpgUi.Gold);
                frame.gameObject.AddComponent<LayoutDragHandle>().Move = delta => MovePart(part,delta);
                if(part is not (LayoutPart.ActionDock or LayoutPart.CombatList or LayoutPart.Journey))PopulateSample(frame,part);
            }
            Button Control(string name,int col,int count,float y,Action click)
                => AddButton(name,layoutEditor,.02f+.96f*col/count,.02f+.96f*(col+1)/count-.005f,
                    ()=>click(),y,y+.065f);
            sizeButton = Control("Size",0,6,.095f,()=>{ if(editingPart>=LayoutPart.Inventory) Steps(editingPart)--; else layout.size=(layout.size+1)%4; RefreshLayoutEditor(); });
            lockButton = Control("Lock",1,6,.095f,()=>{ layout.locked=!layout.locked; RefreshLayoutEditor(); });
            partButton = Control("Panel",2,6,.095f,()=>{ editingPart=(LayoutPart)(((int)editingPart+1)%samples.Length); if(editingPart==LayoutPart.Commands)editingPart=LayoutPart.Question; if(editingPart==LayoutPart.RetiredVault)editingPart=LayoutPart.Inventory; if(editingPart==LayoutPart.PartyDock)editingPart=LayoutPart.ActionDock; RefreshLayoutEditor(); });
            linkButton = Control("Link",3,6,.095f,()=>{
                if(editingPart>=LayoutPart.Inventory) { Steps(editingPart)++; RefreshLayoutEditor(); return; }
                if (layout.linked) layout.positions[1]=layout.positions[2]=layout.positions[0];
                else if (editingPart<=LayoutPart.Result) layout.positions[0]=layout.positions[(int)editingPart];
                layout.linked=!layout.linked; RefreshLayoutEditor();
            });
            previewButton = Control("Preview question/result",4,6,.095f,()=>{
                if(editingPart>=LayoutPart.Inventory)
                {
                    Steps(editingPart)=0;
                    layout.positions[(int)editingPart]=new LayoutSettings().positions[(int)editingPart];
                    RefreshLayoutEditor();
                    return;
                }
                previewStarted=previewStarted<0?Time.unscaledTime:-1; RefreshLayoutEditor();
            });
            Control("Done",5,6,.095f,CloseLayoutEditor);
            placementButtons = new Button[8];
            for(int i=0;i<3;i++)
            {
                int corner=i;
                placementButtons[i]=Control(new[]{"Bottom left","Bottom center","Bottom right"}[i],i,8,.017f,()=>{
                    if(layout.locked) return;
                    layout.positions[PositionIndex(editingPart)]=new Vector2(corner*.5f,0); RefreshLayoutEditor();
                });
            }
            var moves=new[]{Vector2.left,Vector2.right,Vector2.up,Vector2.down};
            for(int i=0;i<moves.Length;i++)
            {
                var delta=moves[i]*16;
                placementButtons[i+3]=Control(new[]{"Nudge left","Nudge right","Nudge up","Nudge down"}[i],i+3,8,.017f,()=>MovePart(editingPart,delta));
            }
            placementButtons[7]=Control("Restore defaults",7,8,.017f,()=>{ layout=new LayoutSettings(); editingPart=LayoutPart.ActionDock; RefreshLayoutEditor(); });
            layoutHint=AddText("Layout instruction",layoutEditor,new Vector2(.02f,.162f),new Vector2(.98f,.216f));
        }

        private RawImage PreviewArt(string resource,Vector2 min,Vector2 max)
        {
            var obj=new GameObject(resource,typeof(RectTransform),typeof(RawImage));
            var img=obj.GetComponent<RawImage>();
            img.rectTransform.SetParent(sampleScreen,false);
            RpgUi.Place(img.rectTransform,min.x,min.y,max.x,max.y);
            img.texture=Resources.Load<Texture2D>(resource);
            img.raycastTarget=false;
            return img;
        }

        private void PopulateSample(RectTransform frame, LayoutPart part)
        {
            void Label(string title,float x,float y,float right,float top,int size,bool boxed=false)
            {
                var parent=boxed?AddPanel(title,frame,new Vector2(x,y),new Vector2(right,top)):frame;
                if(boxed) RpgUi.Frame(parent,RpgUi.Gold);
                var label=DockText(title,parent,boxed?.04f:x,boxed?.04f:y,boxed?.96f:right,boxed?.96f:top,size,RpgUi.Ivory);
                label.text=title;
            }
            if(part==LayoutPart.TurnOrder)
            {
                var ribbon=CreateRoundRibbon(frame,true);
                ribbon.Title.text=RoundTitle(4,3,5);
                ribbon.Phase.text=PhaseText(false,false,"Enemy");
                var sample=new TriviaBattle.InitiativeOrder();
                sample.BankParry(3);
                ribbon.Bonus.text=RollBonus(sample);
                return;
            }
            if(part==LayoutPart.CombatList){CombatListSample(frame);return;}
            if(part==LayoutPart.Victory){VictorySample(frame);return;}
            if(part==LayoutPart.TitleMenu){DrawTitleActions(frame,true);return;}
            if (part == LayoutPart.MenuButton) { Ribbon(frame, "Menu", 0, 0, 1, 1, OpenExitMenu, true, size:22); return; }
            if (part == LayoutPart.Guide) { DrawGuideLayoutPreview(frame); return; }
            if (part == LayoutPart.Settlement) { DrawSettlement(frame, true); return; }
            if (part >= LayoutPart.LoadGame) { DrawCampaignPage(frame, part, true); return; }
            if(part>=LayoutPart.PartyDock){TacticalSample(frame,part);return;}

            if(part==LayoutPart.Inventory) return;
            if(part==LayoutPart.Merchant) { DrawShop(frame, true); return; }
            if(part>=LayoutPart.MapEffects)
            {
                frame.GetComponent<Image>().color=Color.clear;
                for(int i=0;i<4;i++) CreateBadge(frame,new Effect("Sample",new[]{0,3,9,7}[i],(Tone)i,""),i);
                return;
            }
            if (part == LayoutPart.RetiredVault) return;
            if(part==LayoutPart.Question)
            {
                FixedQuestion(frame,"Attack question    |    Hard","Who built the ark?",preview:true).text="15s";
                string[] names={"Noah","Moses","David","Joshua"};
                for(int i=0;i<names.Length;i++)FixedAnswer(frame,names[i],i,2,()=>{});
                MakePreviewInert(frame);
            }
            else if(part==LayoutPart.Result)
            {
                CreateLearningReview(frame,"Enemy takes 3 damage",()=>{},sample:new LearningEntry{
                    Outcome="Correct",Answer="Noah",Reference="Genesis 6:14",
                    Reading="God instructed Noah to build the ark.",Correct=true});
                MakePreviewInert(frame);
            }
            else
            {
                bool hero=part==LayoutPart.Hero;
                Label(hero?"Champion of Faith":"Scaffold Wrecker",.05f,.54f,.96f,.93f,19);
                Label(hero?"24 / 27 HP       Faith 5 / 10":"12 / 15 HP       Fear 2",.05f,.08f,.96f,.52f,15);
            }
        }

        private void MovePart(LayoutPart part,Vector2 delta)
        {
            if (!Arranging || layout.locked || previewStarted>=0) return;
            editingPart=part;
            if(part is >=LayoutPart.PartyDock and <=LayoutPart.Plates)
            {
                var point=layout.positions[(int)part];
                var available=layoutScreen.rect.size-Vector2.Scale(samples[(int)part].rect.size,samples[(int)part].localScale);
                if(part!=LayoutPart.Plates)point.x=Mathf.Clamp01(point.x+delta.x/Mathf.Max(1,available.x));
                point.y=Mathf.Clamp01(point.y+delta.y/(part==LayoutPart.Plates?144:Mathf.Max(1,available.y)));
                layout.positions[(int)part]=point;RefreshLayoutEditor();return;
            }

            var travel = FrameArea(part) - SampleSize(part) * FrameScale(part, SampleSize(part));
            int index=PositionIndex(part);
            var pos=layout.positions[index];
            if(part==LayoutPart.CombatList)pos=CombatWindowPosition(part);
            if(part>=LayoutPart.MapEffects && pos.x<0)
                pos=IconFraction(part,true,travel);
            if(travel.x>0) pos.x=Mathf.Clamp01(pos.x+delta.x/travel.x);
            if(travel.y>0) pos.y=Mathf.Clamp01(pos.y+delta.y/travel.y);
            layout.positions[index]=pos;
            RefreshLayoutEditor();
        }

        private void RefreshLayoutEditor()
        {
            void Caption(Button b,string value)=>b.GetComponentInChildren<TMP_Text>().text=value;
            bool playing=previewStarted>=0;
            Caption(lockButton,layout.locked?"Unlock positions":"Lock positions");
            bool inventory=editingPart>=LayoutPart.Inventory;
            Caption(sizeButton,inventory ? "Smaller" : new[]{"Normal","Large","Extra Large","Small"}[layout.size]);
            Caption(partButton,PartNames[(int)editingPart]);
            Caption(linkButton,inventory ? "Larger" : layout.linked?"Docks linked":"Move separately");
            Caption(previewButton,inventory ? "Reset window" : playing?"Stop preview":"Preview question/result");
            sizeButton.interactable=!inventory || Steps(editingPart)>(editingPart<=LayoutPart.Merchant?-2:-4);
            linkButton.interactable=inventory ? Steps(editingPart)<10 : !layout.locked&&!playing;
            partButton.interactable=!playing;
            foreach(var button in placementButtons)button.interactable=!layout.locked&&!playing;
            layoutHint.text=playing?"Sample turn":layout.locked?"Unlock positions to move panels. Size changes all panels.":"Drag a panel or select its name and use the nudge controls.";
            if(inventory) layoutHint.text=$"{PartNames[(int)editingPart]}   |   {100+Steps(editingPart)*5}%   |   "+
                (layout.locked?"Unlock positions to drag.":"Drag the window or use the nudge controls.")+"   Done saves changes.";
            if(editingPart==LayoutPart.CombatList)
                layoutHint.text=$"Combat lists   |   {100+layout.listSize*5}%   |   Skills, Reactions, Gifts, Items and Orders. "+
                    (layout.positions[(int)editingPart].x<0?"Auto placement. Unlock and drag to pin.":"Reset window restores auto placement.");
            var size=layoutScreen.rect.size;
            sampleScreen.sizeDelta=size;
            sampleScreen.localScale=Vector3.one*Mathf.Min(sampleArea.rect.width/size.x,sampleArea.rect.height/size.y);
            foreach(LayoutPart p in Enum.GetValues(typeof(LayoutPart))) PlaceCombatFrame(samples[(int)p],p,true);
            samples[(int)editingPart].SetAsLastSibling();
            UpdateSampleTurn();
        }

        private void UpdateSampleTurn()
        {
            float elapsed=previewStarted<0?0:Time.unscaledTime-previewStarted;
            if(elapsed>6){previewStarted=-1;RefreshLayoutEditor();return;}
            int phase=previewStarted<0?(editingPart<=LayoutPart.Result?(int)editingPart:editingPart>=LayoutPart.RetiredVault?-2:0):
                elapsed<1.3f?0:elapsed<3?1:elapsed<4.4f?-1:2;
            for(int i=1;i<3;i++)samples[i].gameObject.SetActive(i==phase);
            samples[(int)LayoutPart.Hero].gameObject.SetActive(true);
            samples[(int)LayoutPart.Enemy].gameObject.SetActive(true);
            samples[(int)LayoutPart.RetiredVault].gameObject.SetActive(false);
            samples[(int)LayoutPart.Inventory].gameObject.SetActive(previewStarted<0 && editingPart==LayoutPart.Inventory);
            for(var p=LayoutPart.Merchant;p<=LayoutPart.EnemyEffects;p++)
                samples[(int)p].gameObject.SetActive(previewStarted<0 && editingPart==p);
            samples[(int)LayoutPart.Victory].gameObject.SetActive(previewStarted<0&&editingPart==LayoutPart.Victory);
            for (var p = LayoutPart.TitleMenu; p <= LayoutPart.Settlement; p++)
                samples[(int)p].gameObject.SetActive(previewStarted < 0 && editingPart == p);
            bool tacticalPreview=editingPart is LayoutPart.TurnOrder or LayoutPart.CombatList;
            bool previewDock=previewStarted>=0&&phase==0;
            samples[(int)LayoutPart.TurnOrder].gameObject.SetActive(previewDock||previewStarted<0&&
                (tacticalPreview||editingPart is LayoutPart.ActionDock or LayoutPart.Plates));
            samples[(int)LayoutPart.CombatList].gameObject.SetActive(previewStarted<0&&editingPart==LayoutPart.CombatList);
            bool tacticsPage=previewDock||(tacticalPreview||editingPart is >=LayoutPart.PartyDock and <=LayoutPart.Plates)&&previewStarted<0;
            for(var p=LayoutPart.PartyDock;p<=LayoutPart.Plates;p++)samples[(int)p].gameObject.SetActive(tacticsPage&&p>=LayoutPart.ActionDock);
            if (previewStarted < 0 && (editingPart == LayoutPart.Merchant || editingPart >= LayoutPart.TitleMenu))
            {
                samples[(int)LayoutPart.Hero].gameObject.SetActive(false);
                samples[(int)LayoutPart.Enemy].gameObject.SetActive(false);
            }
            if(tacticsPage)
            {
                samples[(int)LayoutPart.Hero].gameObject.SetActive(false);
                samples[(int)LayoutPart.Enemy].gameObject.SetActive(false);
                if(editingPart==LayoutPart.Plates)layoutHint.text="Nameplates   ·   "+(100+layout.plateSize*5)+"%   ·   Unlock and nudge up or down to adjust height.";
            }

            float swing = Mathf.Clamp01((elapsed - 3f) / 1.4f);
            bool attacking = phase == -1;
            float lunge = attacking && !reduceStoryMotion ? .46f * Mathf.Sin(Mathf.PI * swing) : 0;
            previewHero.texture = attacking ? previewSwing[Mathf.RoundToInt(swing * (previewSwing.Length - 1))] : heroIdlePreview;
            previewEnemy.texture = attacking && swing >= .45f && swing <= .85f
                ? previewReaction[Mathf.RoundToInt(Mathf.InverseLerp(.45f,.85f,swing) * (previewReaction.Length - 1))] : enemyIdlePreview;
            RpgUi.Place(previewHero.rectTransform,.12f+lunge,.39f,.30f+lunge,.73f);
        }

        private void UpdateLayoutSettings()
        {
            if(!layoutScreen)return;
            if(lastLayoutSize!=layoutScreen.rect.size || !Mathf.Approximately(lastCanvasScale,layoutCanvas.scaleFactor))
            {
                lastLayoutSize=layoutScreen.rect.size;
                lastCanvasScale=layoutCanvas.scaleFactor;
                RefreshBattleFrames();
                if(Arranging)RefreshLayoutEditor();
            }
            if(Arranging && previewStarted>=0) UpdateSampleTurn();
        }
    }
}
