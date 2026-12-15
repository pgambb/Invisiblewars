using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        private RawImage defenseProp, whipLine;
        private readonly RawImage[] stoneChips = new RawImage[4];
        private bool defensePoseActive, coverBraced;
        private bool raisedImprovedSlab;
        private bool UsesCoverProp => heroOccupation is HeroOccupation.Minister or HeroOccupation.Archaeologist;
        private Vector3 CoverContactPoint()
        {
            var stage = (RectTransform)cards.transform;
            Vector2 pos = Rect.NormalizedToPoint(stage.rect,new Vector2(.329f,.505f));
            float size = hero.rectTransform.rect.height;
            if (heroOccupation == HeroOccupation.Archaeologist)
            {
                pos = Rect.NormalizedToPoint(stage.rect,new Vector2(.318f,.484f));
                Vector3 face = Quaternion.Euler(0,0,-8) * new Vector3(.09f,.19f,0);
                return stage.TransformPoint((Vector3)pos + face * size * (raisedImprovedSlab ? 1.32f : 1f));
            }
            return stage.TransformPoint(pos + new Vector2(.11f,.21f)*size);
        }
        private Vector2 defenderHome, bearerHome;
        private Vector3 defenderScale, bearerScale;

        private void BeginDefensePose()
        {
            defensePoseActive = true;
            defenderHome = hero.rectTransform.anchoredPosition;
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

        private void DrawDefensePose(float t, float impact, bool reduced, bool caught, bool improved, bool scan)
        {
            float lift = reduced ? 1 : Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / Mathf.Max(.06f,impact)));
            float after = Mathf.Max(0,t-impact);
            float hold = reduced ? 1 : 1-Mathf.SmoothStep(0,1,Mathf.Clamp01((after-.07f)/.32f));
            float pose = lift*hold;
            float size = hero.rectTransform.rect.height;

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
                frame.anchoredPosition = bearerHome + Vector2.right*((RectTransform)cards.transform).rect.width*(.025f+.12f*pose);
                ally.texture = allyBlocks[Mathf.Clamp(Mathf.RoundToInt(4*pose),0,allyBlocks.Length-1)];
                hero.texture = FrameAt(heroShield,.22f);
                hero.rectTransform.anchoredPosition = defenderHome + Vector2.down * (size*.035f*pose);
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
            rect.anchorMin = rect.anchorMax = new Vector2(stone ? .318f : .329f,stone ? .484f : .505f);
            rect.anchoredPosition = Vector2.zero;
            rect.pivot = new Vector2(.5f,0);
            rect.sizeDelta = new Vector2(stone ? .22f : .25f,stone ? .25f : .38f)*size*(stone && improved ? 1.32f : 1);
            rect.localRotation = Quaternion.Euler(0,0,stone ? Mathf.Lerp(-80,-8,pose) : -8);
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

        private void HideExtendedWhip()
        {
            foreach (var segment in extendedLash)
                if (segment != null) segment.gameObject.SetActive(false);
        }

        private void DrawExtendedWhip(Vector3 worldTarget, float extension, bool reduced)
        {
            if (extension <= 0) { HideExtendedWhip(); return; }
            var stage = (RectTransform)cards.transform;
            Vector2 start = stage.InverseTransformPoint(weaponTip.WorldPoint(hero.rectTransform,true));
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
                Vector2 span = next-previous;
                line.localPosition = (next+previous)*.5f;
                line.sizeDelta = new Vector2(span.magnitude+1,Mathf.Max(1.4f,hero.rectTransform.rect.height*Mathf.Lerp(.010f,.004f,t)));
                line.localRotation = Quaternion.Euler(0,0,Mathf.Atan2(span.y,span.x)*Mathf.Rad2Deg);
                previous = next;
            }
        }

        private void ClearDefensePose()
        {
            if (!defensePoseActive) return;
            defensePoseActive = coverBraced = false;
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
