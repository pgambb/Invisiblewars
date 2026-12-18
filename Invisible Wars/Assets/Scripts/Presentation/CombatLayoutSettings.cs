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
        private enum LayoutPart { Commands, Question, Result, Hero, Enemy, Pouch }
        private const string LayoutKey = "CombatLayout.v1";
        [Serializable] private class LayoutSettings
        {
            public int size;
            public bool locked = true, linked = true;
            public Vector2[] positions = { new(.5f,0), new(.5f,0), new(.5f,0), new(0,1), new(1,1), new(.5f,.5f) };
        }

        private LayoutSettings layout = new();
        private RectTransform layoutScreen, layoutEditor, sampleScreen, sampleArea;
        private readonly RectTransform[] samples = new RectTransform[6];
        private Button arrangeButton, sizeButton, lockButton, linkButton, partButton, previewButton;
        private Button[] placementButtons;
        private TMP_Text layoutHint;
        private LayoutPart editingPart;
        private Vector2 lastLayoutSize;
        private float lastCanvasScale;
        private bool readingExpanded, largeCommandDock;
        private float previewStarted = -1;
        private RawImage previewHero, previewEnemy;
        private Texture heroIdlePreview, enemyIdlePreview;
        private Texture2D[] previewSwing, previewReaction;
        private bool Arranging => layoutEditor != null && layoutEditor.gameObject.activeSelf;
        private Canvas layoutCanvas;
        private bool UsesCombatFrames => onBattleStage || InMosesQuiz;
        private float LayoutScale => (layout.size == 2 ? 1.4f : layout.size == 1 ? 1.2f : layout.size == 3 ? .85f : 1f)
            / Mathf.Max(1f, layoutCanvas.scaleFactor / 1.35f);
        private static readonly string[] PartNames = { "Commands", "Question", "Result", "Hero nameplate", "Enemy nameplate", "Pouch" };

        private void LoadLayout()
        {
            try
            {
                var data = JsonUtility.FromJson<LayoutSettings>(PlayerPrefs.GetString(LayoutKey, "{}"));
                if (data?.positions?.Length == 5)
                {
                    Array.Resize(ref data.positions, 6);
                    data.positions[5] = Vector2.one * .5f;
                }
                if (data?.positions?.Length == samples.Length)
                {
                    data.size = Mathf.Clamp(data.size, 0, 3);
                    foreach (var pos in data.positions)
                        if (!float.IsFinite(pos.x) || !float.IsFinite(pos.y)) return;
                    layout = data;
                }
            }
            catch (ArgumentException) { layout = new LayoutSettings(); }
        }

        private void PersistLayout()
        {
            PlayerPrefs.SetString(LayoutKey, JsonUtility.ToJson(layout));
            PlayerPrefs.Save();
        }

        private int PositionIndex(LayoutPart part) => layout.linked && part <= LayoutPart.Result ? 0 : (int)part;

        // Work in canvas units. Position fractions describe the remaining travel after
        // subtracting the displayed panel size, so edge-aligned frames stay on screen.
        private Rect PanelBounds(LayoutPart part, Vector2 screenSize, out Vector2 travel)
        {
            bool plate = (part == LayoutPart.Hero || part == LayoutPart.Enemy);
            float width = part == LayoutPart.Pouch ? 740 : plate ? (part == LayoutPart.Hero ? 340 : 300) : layout.size == 2 ? 940 : layout.size == 1 ? 990 : 1040;
            float height = part switch
            {
                LayoutPart.Pouch => 370,
                LayoutPart.Commands => largeCommandDock || Arranging ? 236 : 212,
                LayoutPart.Question => layout.size == 2 ? 300 : layout.size == 1 ? 280 : 265,
                LayoutPart.Result => readingExpanded && !Arranging ? 265 : 145,
                _ => 80
            };
            Vector2 margin = new(14, 12);
            // Leave access to Menu and headroom for a status list below a moved hero.
            float top = part == LayoutPart.Pouch ? 0 : plate ? 38 : 36;
            float bottom = part == LayoutPart.Hero && heroStatusPlate && heroStatusPlate.gameObject.activeSelf
                ? -heroStatusPlate.anchorMin.y * 400 * LayoutScale : 0;
            var area = Vector2.Max(Vector2.one, screenSize - margin * 2 - new Vector2(0, top + bottom));
            var size = Vector2.Min(area, new Vector2(width, height) * LayoutScale);
            travel = area - size;
            var pos = layout.positions[PositionIndex(part)];
            pos = new Vector2(Mathf.Clamp01(pos.x), Mathf.Clamp01(pos.y));
            return new Rect(margin + new Vector2(0,bottom) + travel * pos, size);
        }

        private void PlaceCombatFrame(RectTransform rect, LayoutPart part, bool sample = false)
        {
            var screenSize = layoutScreen.rect.size;
            var bounds = PanelBounds(part, screenSize, out _);
            // The existing fighter card places its visible nameplate in its bottom fifth.
            bool card = !sample && (part == LayoutPart.Hero || part == LayoutPart.Enemy);
            var size = bounds.size;
            if (card) size.y *= 5;
            rect.anchorMin = rect.anchorMax = Vector2.zero;
            rect.pivot = Vector2.one * .5f;
            rect.sizeDelta = size / LayoutScale;
            rect.localScale = Vector3.one * LayoutScale;
            rect.anchoredPosition = bounds.min + size * .5f;
        }

        private void RefreshBattleFrames()
        {
            if (layoutScreen && vaultWindow && gearVault.activeSelf) PlaceCombatFrame(vaultWindow, LayoutPart.Pouch);
            if (layoutScreen && pouchWindow) PlaceCombatFrame(pouchWindow, LayoutPart.Pouch);
            if (!layoutScreen || !questionPanel || !reviewDock) return;
            PlaceCombatFrame((RectTransform)questionPanel.transform, LayoutPart.Question);
            PlaceCombatFrame(reviewDock, LayoutPart.Result);
            if (!UsesCombatFrames) return;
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

        private void OpenLayoutEditor()
        {
            if (!layoutEditor) BuildLayoutEditor();
            string clip = EquippedCombatClip;
            heroIdlePreview = PrototypeArt.ReadTexture(clip + "Guard_00");
            previewHero.texture = heroIdlePreview;
            previewSwing = PrototypeArt.ReadFrames(clip + "Attack", occupation == HeroOccupation.Minister ? 14 : 10);
            menuOptions.SetActive(false);
            layoutEditor.gameObject.SetActive(true);
            previewStarted = -1;
            RefreshLayoutEditor();
            EventSystem.current?.SetSelectedGameObject(lockButton.gameObject);
        }

        private void CloseLayoutEditor()
        {
            PersistLayout();
            layoutEditor.gameObject.SetActive(false);
            previewStarted = -1;
            menuOptions.SetActive(true);
            RefreshBattleFrames();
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
                RpgUi.Frame(frame,RpgUi.Gold);
                frame.gameObject.AddComponent<LayoutDragHandle>().Move = delta => MovePart(part,delta);
                PopulateSample(frame,part);
            }
            Button Control(string name,int col,int count,float y,Action click)
                => AddButton(name,layoutEditor,.02f+.96f*col/count,.02f+.96f*(col+1)/count-.005f,
                    ()=>click(),y,y+.065f);
            sizeButton = Control("Size",0,6,.095f,()=>{ layout.size=(layout.size+1)%4; RefreshLayoutEditor(); });
            lockButton = Control("Lock",1,6,.095f,()=>{ layout.locked=!layout.locked; RefreshLayoutEditor(); });
            partButton = Control("Panel",2,6,.095f,()=>{ editingPart=(LayoutPart)(((int)editingPart+1)%samples.Length); RefreshLayoutEditor(); });
            linkButton = Control("Link",3,6,.095f,()=>{
                if (layout.linked) layout.positions[1]=layout.positions[2]=layout.positions[0];
                else if (editingPart<=LayoutPart.Result) layout.positions[0]=layout.positions[(int)editingPart];
                layout.linked=!layout.linked; RefreshLayoutEditor();
            });
            previewButton = Control("Preview a turn",4,6,.095f,()=>{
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
            placementButtons[7]=Control("Restore defaults",7,8,.017f,()=>{ layout=new LayoutSettings(); editingPart=LayoutPart.Commands; RefreshLayoutEditor(); });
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
            if(part==LayoutPart.Pouch)
            {
                Label("Pouch",.04f,.80f,.35f,.96f,25);
                Label("Items 3/3    Treasures 1/2",.38f,.80f,.95f,.96f,17);
                Label("Lamp Oil      ×2      Use",.03f,.46f,.54f,.72f,18,true);
                Label("Lamp Oil\nAdd 3 seconds",.56f,.22f,.97f,.75f,19,true);
            }
            else if(part==LayoutPart.Question)
            {
                Label("Attack question    |    Hard",.035f,.84f,.96f,.97f,16);
                Label("Who built the ark?",.035f,.57f,.96f,.83f,28);
                string[] names={"Noah","Moses","David","Joshua"};
                for(int i=0;i<4;i++){float x=.03f+i%2*.47f,y=.29f-i/2*.25f;Label(names[i],x,y,x+.46f,y+.23f,22,true);}
            }
            else if(part==LayoutPart.Commands)
            {
                Label("Round 1   |   Your turn",.025f,.72f,.98f,.97f,18);
                string[] commands={"Attack","Skills","Pouch"};
                for(int i=0;i<commands.Length;i++){float top=.70f-.23f*i;Label(commands[i],.02f,top-.21f,.19f,top,16,true);}
                string[] tiers={"Easy","Medium","Hard","Very Hard"};
                for(int i=0;i<tiers.Length;i++){float x=.207f+.195f*i;Label(tiers[i],x,.13f,x+.185f,.64f,18,true);}
            }
            else if(part==LayoutPart.Result)
            {
                Label("Correct",.03f,.56f,.33f,.91f,24);Label("Enemy takes 3 damage",.03f,.13f,.35f,.51f,18);
                Label("Genesis 6:14\nGod instructed Noah to build the ark.",.37f,.10f,.75f,.9f,18);
                Label("Continue",.78f,.15f,.97f,.65f,20,true);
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
            PanelBounds(part,layoutScreen.rect.size,out var travel);
            int index=PositionIndex(part);
            var pos=layout.positions[index];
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
            Caption(sizeButton,new[]{"Normal","Large","Extra Large","Small"}[layout.size]);
            Caption(partButton,PartNames[(int)editingPart]);
            Caption(linkButton,layout.linked?"Docks linked":"Move separately");
            Caption(previewButton,playing?"Stop preview":"Preview a turn");
            linkButton.interactable=!layout.locked&&!playing;
            partButton.interactable=!playing;
            foreach(var button in placementButtons)button.interactable=!layout.locked&&!playing;
            layoutHint.text=playing?"Sample turn":layout.locked?"Positions locked. Unlock to arrange panels.":"Drag a panel or select its name and use the nudge controls.";
            var size=layoutScreen.rect.size;
            sampleScreen.sizeDelta=size;
            sampleScreen.localScale=Vector3.one*Mathf.Min(sampleArea.rect.width/size.x,sampleArea.rect.height/size.y);
            foreach(LayoutPart p in Enum.GetValues(typeof(LayoutPart))) PlaceCombatFrame(samples[(int)p],p,true);
            UpdateSampleTurn();
        }

        private void UpdateSampleTurn()
        {
            float elapsed=previewStarted<0?0:Time.unscaledTime-previewStarted;
            if(elapsed>6){previewStarted=-1;RefreshLayoutEditor();return;}
            int phase=previewStarted<0?(editingPart<=LayoutPart.Result?(int)editingPart:0):
                elapsed<1.3f?0:elapsed<3?1:elapsed<4.4f?-1:2;
            for(int i=0;i<3;i++)samples[i].gameObject.SetActive(i==phase);
            samples[(int)LayoutPart.Pouch].gameObject.SetActive(previewStarted<0 && editingPart==LayoutPart.Pouch);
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
