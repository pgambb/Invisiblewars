using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        private RawImage defenseProp, whipLine;
        private bool archaeologistDodgeActive;
        private ArchaeologistEvasion.Clip chapterDodgeClip;
        private float chapterDodgeEnd;
        private int rollHeroLayer,chapterRollStep;
        private CombatRollPath chapterRollPath;
        private EvasionDust chapterRollDust;
#if UNITY_EDITOR
        internal Vector2 ReviewHeroGround(){
            var field=(RectTransform)cards.transform;
            return Rect.PointToNormalized(field.rect,field.InverseTransformPoint(hero.rectTransform.TransformPoint(new Vector3(0,-.286f*hero.rectTransform.rect.height,0))));
        }
#endif
        private readonly RawImage[] stoneChips = new RawImage[4];
        private bool defensePoseActive, coverBraced;
        private bool overheadDefense, basicGuardPose;
        private RawImage overheadProp;
        private Texture2D[] overheadKnight, overheadBearer;
        private int bearerLayer;
        private Vector2 bearerSpriteHome;
        private bool raisedImprovedSlab;
        private bool UsesCoverProp => heroOccupation is HeroOccupation.Minister or HeroOccupation.Archaeologist ||
            heroOccupation == HeroOccupation.ProdigalSon && !basicGuardPose;
        private const float BearerAdvance = .145f;
        private static readonly Vector2 LightShieldAnchor = new Vector2(.329f,.505f);
        private static readonly Vector2 LightShieldSize = new Vector2(.25f,.38f);
        private const float LightShieldTilt = -8f;

        internal RawImage CreateTacticalLightShield(RawImage caster,bool overhead)
        {
            var ward=NewDefenseProp("Minister light shield", "WardKite");
            var rect=ward.rectTransform;
            rect.SetParent(caster.rectTransform,false);
            rect.anchorMin=rect.anchorMax=overhead?new Vector2(.5f,.84f):new Vector2(.87f,.52f);
            rect.pivot=new Vector2(.5f,.5f);
            rect.anchoredPosition=Vector2.zero;
            rect.sizeDelta=(overhead?new Vector2(.20f,.68f):new Vector2(.32f,.55f))*caster.rectTransform.rect.height;
            rect.localRotation=Quaternion.Euler(0,0,overhead?96:LightShieldTilt);
            ward.color=Color.clear;
            return ward;
        }
        private Vector3 CoverContactPoint()
        {
            if (overheadDefense && heroOccupation is (HeroOccupation.FutureWarrior or HeroOccupation.ProdigalSon))
                return hero.rectTransform.TransformPoint(Vector3.up * hero.rectTransform.rect.height*.30f);
            if (overheadDefense && overheadProp != null && overheadProp.gameObject.activeSelf)
                return overheadProp.rectTransform.position;
            var stage = (RectTransform)cards.transform;
            Vector2 pos = Rect.NormalizedToPoint(stage.rect,LightShieldAnchor);
            float size = hero.rectTransform.rect.height;
            if (heroOccupation == HeroOccupation.ProdigalSon)
            {
                var frame = (RectTransform)ally.transform.parent;
                Vector3 home = ally.rectTransform.position;
                Vector2 offset = bearerHome - frame.anchoredPosition + Vector2.right * stage.rect.width * BearerAdvance;
                return home + stage.TransformVector(offset) + ally.transform.TransformVector(Vector3.right * ally.rectTransform.rect.width * .15f);
            }
            if (heroOccupation == HeroOccupation.Archaeologist)
            {
                pos = Rect.NormalizedToPoint(stage.rect,new Vector2(.318f,.484f));
                Vector3 face = Quaternion.Euler(0,0,-8) * new Vector3(.09f,.19f,0);
                return stage.TransformPoint((Vector3)pos + face * size * (raisedImprovedSlab ? 1.32f : 1f));
            }
            // The ward pivots at its base. Meet its enemy-facing edge at mid-height.
            Vector3 rim = Quaternion.Euler(0,0,LightShieldTilt) * (LightShieldSize * (.5f * size));
            return stage.TransformPoint((Vector3)pos + rim);
        }
        private Vector2 defenderHome, bearerHome;
        private Vector3 defenderScale, bearerScale;

        private void BeginDefensePose()
        {
            defensePoseActive = true;
            bearerLayer = ally.transform.parent.GetSiblingIndex();
            bearerSpriteHome = ally.rectTransform.anchoredPosition;
            defenderHome = hero.rectTransform.anchoredPosition;
            rollHeroLayer=heroFrame.GetSiblingIndex();chapterRollStep=-1;
            var field=(RectTransform)cards.transform;
            var sole=field.InverseTransformPoint(hero.rectTransform.TransformPoint(new Vector3(0,-.286f*hero.rectTransform.rect.height,0)));
            var normalized=Rect.PointToNormalized(field.rect,sole);
            var home=new Vector3(normalized.x,normalized.y,1.14f);
            chapterRollPath=new CombatRollPath(home,home+Vector3.right*.092f,CombatRollPath.ScreenAspect(field));
            defenderScale = hero.rectTransform.localScale;
            bearerHome = ally.rectTransform.parent.GetComponent<RectTransform>().anchoredPosition;
            bearerScale = ally.rectTransform.localScale;
        }

        private RawImage NewDefenseProp(string label, string texture)
        {
            var prop = new GameObject(label, typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            prop.transform.SetParent(cards.transform, false);
            prop.texture = PrototypeArt.ReadTexture(texture);
            prop.raycastTarget = false;
            return prop;
        }

        // The seven equipment-specific frames go from ready to braced and back.
        // Keep frame 3 across contact so hit reactions cannot hide the catch.
        internal static Texture2D StaffGuardFrame(Texture2D[] frames,float time,float impact,bool reduced)
        {
            int index=reduced?3:time<impact
                ?Mathf.RoundToInt(3*Mathf.SmoothStep(0,1,time/Mathf.Max(.06f,impact)))
                :3+Mathf.RoundToInt(3*Mathf.SmoothStep(0,1,(time-impact-.10f)/.31f));
            return frames[Mathf.Min(index,frames.Length-1)]??frames[0];
        }

        private void DrawDefensePose(float t, float impact, bool reduced, bool caught, bool improved, bool scan)
        {
            float lift = reduced ? 1 : Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / Mathf.Max(.06f,impact)));
            float after = Mathf.Max(0,t-impact);
            float hold = reduced ? 1 : 1-Mathf.SmoothStep(0,1,Mathf.Clamp01((after-.07f)/.32f));
            float pose = lift*hold;
            float size = hero.rectTransform.rect.height;

            if(heroOccupation==HeroOccupation.Archaeologist && (scan||archaeologistDodgeActive)){
                float phase=t<=impact?.42f*t/Mathf.Max(.01f,impact):.42f+.58f*(t-impact)/Mathf.Max(.1f,chapterDodgeEnd-impact);
                hero.texture=ArchaeologistEvasion.Frame(heroShield[0].name,chapterDodgeClip,phase,reduced,heroIdle);
                hero.rectTransform.localScale=defenderScale;
                hero.rectTransform.anchoredPosition=defenderHome;
                if(archaeologistDodgeActive&&chapterDodgeClip==ArchaeologistEvasion.Clip.Roll&&!reduced){
                    var field=(RectTransform)cards.transform;
                    var path=chapterRollPath;
                    var ground=path.At(t);
                    if(!chapterRollDust){
                        chapterRollDust=new GameObject("Roll ground dust",typeof(RectTransform),typeof(CanvasRenderer),typeof(EvasionDust)).GetComponent<EvasionDust>();
                        chapterRollDust.rectTransform.SetParent(field,false);chapterRollDust.raycastTarget=false;
                    }
                    RpgUi.Place(chapterRollDust.rectTransform,ground.x-.09f,ground.y-.02f,ground.x+.09f,ground.y+.04f);
                    chapterRollDust.Draw(t<.85f?.3f+.35f*Mathf.Repeat(t*3,1):t<1.05f?.3f+(t-.85f)*1.8f:1);
                    int footfall=t<.15f?-1:t<1.2f?0:1+Mathf.FloorToInt((t-1.2f)/.14f);
                    if(footfall!=chapterRollStep){chapterRollStep=footfall;sound.PlayDodgeFoley(footfall==0);}
                    Vector3 offset=field.TransformVector(new Vector3((ground.x-path.Home.x)*field.rect.width,(ground.y-path.Home.y)*field.rect.height,0));
                    hero.rectTransform.anchoredPosition=defenderHome+(Vector2)hero.transform.parent.InverseTransformVector(offset);
                    hero.rectTransform.localScale=defenderScale*(ground.z/path.Home.z);
                    hero.texture=ArchaeologistEvasion.Frame(heroShield[0].name,chapterDodgeClip,t/1.95f,false,heroIdle);
                    if(t>.2f&&t<1.85f)heroFrame.SetSiblingIndex(Mathf.Max(0,enemyFrame.GetSiblingIndex()-1));
                    else heroFrame.SetSiblingIndex(rollHeroLayer);
                }
                coverBraced=false;
                return;
            }
            if (basicGuardPose && heroOccupation is (HeroOccupation.BibleScholar or HeroOccupation.ProdigalSon))
            {
                // Reuse the guard art without dodge travel or summoning an unpaid guardian.
                hero.texture = heroOccupation==HeroOccupation.BibleScholar ? StaffGuardFrame(heroShield,t,impact,reduced) : FrameAt(heroShield, .24f);
                hero.rectTransform.anchoredPosition = defenderHome;
                coverBraced = false;
                return;
            }
            if (overheadDefense && heroOccupation != HeroOccupation.BibleScholar)
            {
                bool hill = heroOccupation == HeroOccupation.Archaeologist;
                bool aid = heroOccupation == HeroOccupation.ProdigalSon;
                bool minister = heroOccupation == HeroOccupation.Minister;
                int step = Mathf.Clamp(Mathf.CeilToInt(pose*3)-1,0,2);
                if (heroOccupation == HeroOccupation.FutureWarrior)
                {
                    coverBraced = true;
                    hero.texture = pose < .08f ? heroIdle : overheadKnight[step];
                    return;
                }
                string texture = hill ? "OverheadHill" : "WardKite";
                if (overheadProp == null) overheadProp = NewDefenseProp("Overhead cover", texture);
                if (!overheadProp.gameObject.activeSelf) overheadProp.texture = PrototypeArt.ReadTexture(texture);
                overheadProp.gameObject.SetActive(!aid);
                var prop = overheadProp.rectTransform;
                coverBraced = true;
                if (aid)
                {
                    ally.transform.parent.SetSiblingIndex(Mathf.Max(0,heroFrame.GetSiblingIndex()-1));
                    ally.gameObject.SetActive(true);
                    ally.color = Color.white;
                    ally.transform.position = hero.transform.position + hero.transform.TransformVector(Vector3.right*size*.06f);
                    ally.texture = overheadBearer[step];
                }
                hero.texture = minister ? FrameAt(heroSwing,.13f+t*.32f) : FrameAt(heroShield,.22f);
                hero.rectTransform.localScale = Vector3.Scale(defenderScale,new Vector3(hill && pose > .5f ? -1 : 1,1-(minister ? .02f : .20f)*pose,1));
                hero.rectTransform.anchoredPosition = defenderHome + Vector2.down*size*(hill ? .18f : .09f)*pose;
                prop.position = heroFrame.TransformPoint((Vector3)defenderHome + Vector3.up*size*(hill ? -.12f : .18f+.13f*pose));
                prop.sizeDelta = new Vector2(hill ? .66f : .48f,hill ? .46f : .17f)*size;
                prop.localRotation = Quaternion.Euler(0,0,hill ? 0 : 7);
                prop.localScale = Vector3.one*Mathf.Lerp(.2f,1,pose);
                overheadProp.color = hill || !minister ? Color.white : new Color(.65f,.89f,1,pose);
                if (hill)
                {
                    prop.SetSiblingIndex(Mathf.Max(0,heroFrame.GetSiblingIndex()-1));
                    hero.enabled = pose < .76f;
                }
                return;
            }
            if (heroOccupation == HeroOccupation.FutureWarrior)
            {
                hero.texture = heroShield.Length >= 7 ? KnightGuardPose(t,impact,impact+.10f) : FrameAt(heroShield,t);
                return;
            }
            if (heroOccupation == HeroOccupation.ProdigalSon)
            {
                ally.gameObject.SetActive(true);
                ally.color = Color.white;
                var frame = (RectTransform)ally.rectTransform.parent;
                coverBraced = caught;
                frame.anchoredPosition = bearerHome + Vector2.right*((RectTransform)cards.transform).rect.width*Mathf.Lerp(.025f,BearerAdvance,pose);
                ally.texture = allyBlocks[Mathf.Clamp(Mathf.RoundToInt(4*pose),0,allyBlocks.Length-1)];
                hero.texture = FrameAt(heroShield,.22f);
                hero.rectTransform.anchoredPosition = defenderHome + new Vector2(-.12f,-.035f) * (size*pose);
                return;
            }
            if (heroOccupation == HeroOccupation.BibleScholar)
            {
                hero.texture = FrameAt(heroShield,.24f);
                hero.rectTransform.anchoredPosition = defenderHome + new Vector2(-.13f,-.024f)*size*(reduced ? .22f : pose);
                if (scan && scanLock != null && scanLock.gameObject.activeSelf && !reduced)
                    scanLock.rectTransform.localScale = Vector3.one*(1+.27f*pose);
                return;
            }
            bool stone = heroOccupation == HeroOccupation.Archaeologist;
            if (!stone && heroOccupation != HeroOccupation.Minister) return;
            coverBraced = caught;
            if (!stone)
            {

                hero.rectTransform.anchoredPosition = defenderHome + Vector2.left * size * (reduced ? .09f : .16f*pose);
            }
            int anim = Mathf.RoundToInt(lift*(stone ? 5 : 8));
            hero.texture = heroSwing[Mathf.Clamp(anim,0,heroSwing.Length-1)];
            if (stone)
            {
                hero.rectTransform.localScale = Vector3.Scale(defenderScale,new Vector3(1,1-.12f*pose,1));
                hero.rectTransform.anchoredPosition = defenderHome + new Vector2(reduced ? -.09f : -.19f*pose,-.045f*pose)*size;
                if (!caught) return;
            }
            if (defenseProp == null) defenseProp = NewDefenseProp("Defense at contact",stone ? "FieldSlab" : "WardKite");
            if (!defenseProp.gameObject.activeSelf)
                defenseProp.texture = PrototypeArt.ReadTexture(stone ? "FieldSlab" : "WardKite");
            defenseProp.gameObject.SetActive(true);
            var rect = defenseProp.rectTransform;
            rect.anchorMin = rect.anchorMax = stone ? new Vector2(.318f,.484f) : LightShieldAnchor;
            rect.anchoredPosition = Vector2.zero;
            rect.pivot = new Vector2(.5f,0);
            rect.sizeDelta = (stone ? new Vector2(.22f,.25f) : LightShieldSize)*size*(stone && improved ? 1.32f : 1);
            rect.localRotation = Quaternion.Euler(0,0,stone ? Mathf.Lerp(-80,-8,pose) : LightShieldTilt);
            rect.localScale = Vector3.one*(stone ? 1 : .55f+.45f*pose);
            float pulse = !reduced && !stone ? Mathf.Exp(-after*14)*Mathf.Sin(after*42) : 0;
            defenseProp.color = new Color(1,1,1,stone ? 1 : Mathf.Clamp01(pose+.18f*pulse));
            if (stone && !reduced && t < impact)
            {
                if (whipLine == null)
                {
                    whipLine = new GameObject("Whip hooked on slab", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
                    whipLine.transform.SetParent(cards.transform, false);
                    whipLine.color = new Color(.35f,.21f,.11f);
                    whipLine.raycastTarget = false;
                }
                var stage = (RectTransform)cards.transform;
                Vector2 grip = stage.InverseTransformPoint(hero.rectTransform.TransformPoint(new Vector2(size*.10f,-size*.045f)));
                Vector2 hook = stage.InverseTransformPoint(rect.TransformPoint(new Vector2(rect.rect.width*.30f,rect.rect.height*.80f)));
                var line = whipLine.rectTransform;
                line.localPosition = (grip+hook)*.5f;
                line.sizeDelta = new Vector2(Vector2.Distance(grip,hook),Mathf.Max(2,size*.009f));
                line.localRotation = Quaternion.Euler(0,0,Mathf.Atan2(hook.y-grip.y,hook.x-grip.x)*Mathf.Rad2Deg);
                whipLine.gameObject.SetActive(true);
            }
            else if (whipLine != null) whipLine.gameObject.SetActive(false);
            if (!stone || after == 0 || reduced) return;
            for (int i=0;i<stoneChips.Length;i++)
            {
                var chip=stoneChips[i];
                if (chip==null) chip=stoneChips[i]=NewDefenseProp("Stone chip","ImprovisedStone");
                chip.gameObject.SetActive(true);
                chip.rectTransform.anchorMin=chip.rectTransform.anchorMax=rect.anchorMin;
                chip.rectTransform.sizeDelta=Vector2.one*size*(.014f+i*.003f);
                chip.rectTransform.anchoredPosition=size*new Vector2(after*(.22f+.12f*i),.16f+(.66f-.08f*i)*after-2*after*after);
                chip.color=new Color(1,1,1,Mathf.Clamp01(1-after*3));
            }
        }

        private readonly RectTransform[] extendedLash = new RectTransform[12];

#if UNITY_EDITOR
        internal bool LashVisible => extendedLash[0] && extendedLash[0].gameObject.activeInHierarchy;
#endif
        private RawImage activeWielder;
        private RectTransform activeAim;
        private float activeExtension;
        private bool activeReduced;

        internal void TrackLash(RawImage source,RectTransform target,float strength,bool reduced)
        {
            activeWielder=source;activeAim=target;activeExtension=strength;activeReduced=reduced;
            RefitLash();
        }

        internal void RefitLash()
        {
            if(activeWielder && activeAim)
                DrawExtendedWhip(activeAim.TransformPoint(activeAim.rect.center),activeExtension,activeReduced,activeWielder);
        }

        internal void HideExtendedWhip()
        {
            activeWielder=null;activeAim=null;
            foreach (var segment in extendedLash)
                if (segment != null) segment.gameObject.SetActive(false);
        }

        internal void DrawExtendedWhip(Vector3 worldTarget, float extension, bool reduced, RawImage wielder=null)
        {
            if (extension <= 0) { HideExtendedWhip(); return; }
            var stage = (RectTransform)cards.transform;
            var source=(wielder?wielder:hero).rectTransform;
            Vector2 start = stage.InverseTransformPoint(weaponTip.WorldPoint(source,true));
            Vector2 end = Vector2.Lerp(start,stage.InverseTransformPoint(worldTarget),extension);
            Vector2 previous = start;
            float bow = Vector2.Distance(start,end)*(reduced ? .09f : .14f + .12f*(1-extension));
            for (int i=0;i<extendedLash.Length;i++)
            {
                float t = (i+1f)/extendedLash.Length;
                Vector2 next = Vector2.Lerp(start,end,t) + Vector2.up*(4*t*(1-t)*bow);
                var line = extendedLash[i];
                if (line == null)
                {
                    var image = new GameObject("Whip lash",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
                    image.transform.SetParent(stage,false);
                    image.color = Color.Lerp(new Color(.30f,.16f,.08f),new Color(.70f,.44f,.22f),t);
                    image.raycastTarget = false;
                    line = extendedLash[i] = image.rectTransform;
                }
                line.gameObject.SetActive(true);
                if(wielder)line.SetAsLastSibling();
                Vector2 span = next-previous;
                line.localPosition = (next+previous)*.5f;
                line.sizeDelta = new Vector2(span.magnitude+1,Mathf.Max(1.4f,source.rect.height*Mathf.Lerp(.010f,.004f,t)));
                line.localRotation = Quaternion.Euler(0,0,Mathf.Atan2(span.y,span.x)*Mathf.Rad2Deg);
                previous = next;
            }
        }

        private void ClearDefensePose()
        {
            if (!defensePoseActive) return;
            if(chapterRollDust){Destroy(chapterRollDust.gameObject);chapterRollDust=null;}
            if (overheadProp != null) overheadProp.gameObject.SetActive(false);
            if (overheadDefense)
            {
                ally.transform.parent.SetSiblingIndex(bearerLayer);
                ally.rectTransform.anchoredPosition = bearerSpriteHome;
            }
            hero.enabled = true;
            heroFrame.SetSiblingIndex(rollHeroLayer);
            overheadDefense = basicGuardPose = defensePoseActive = coverBraced = false;
            hero.rectTransform.anchoredPosition = defenderHome;
            hero.rectTransform.localScale = defenderScale;
            ((RectTransform)ally.rectTransform.parent).anchoredPosition = bearerHome;
            ally.rectTransform.localScale = bearerScale;
            ally.gameObject.SetActive(false);
            if (defenseProp != null) defenseProp.gameObject.SetActive(false);
            if (whipLine != null) whipLine.gameObject.SetActive(false);
            foreach (var chip in stoneChips) if (chip != null) chip.gameObject.SetActive(false);
            if (scanLock != null) scanLock.rectTransform.localScale = Vector3.one;
        }
    }
}
