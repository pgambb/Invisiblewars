using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        private EnemyWarningMark warningMark;
        private Texture2D[] readyFrames, skyReadyFrames, warningFrames;
        private int warningLast;
        private WarningShape warningShape;
        private FearSpecial warningMove;
        private bool warningActive, warningStill;
        private float warningElapsed;

        private void LoadEnemyWarnings(string clip, string skyClip)
        {
            readyFrames = PrototypeArt.ReadTexture(clip+"Ready_00") ? PrototypeArt.ReadFrames(clip+"Ready",6) : null;
            skyReadyFrames = skyBowFrames == null ? null : PrototypeArt.ReadFrames(skyClip+"Ready",6);
            if (warningMark) return;
            var node = new GameObject("Incoming attack warning",typeof(RectTransform),typeof(CanvasRenderer),typeof(EnemyWarningMark));
            warningMark = node.GetComponent<EnemyWarningMark>();
            warningMark.raycastTarget = false;
            var rect = warningMark.rectTransform;
            rect.SetParent(enemyFrame,false);
            rect.anchorMin=new Vector2(.155f,.60f);
            rect.anchorMax=new Vector2(.285f,.80f);
            rect.offsetMin=rect.offsetMax=Vector2.zero;
            node.SetActive(false);
        }

        internal void WarnIncoming(FearSpecial move, TableAttackKind kind, int damage, bool reduced, bool guard=false)
        {
            if (!warningMark || !cards.activeInHierarchy || striking) return;
            bool overhead = FearSpecials.IsOverhead(move);
            var shape = guard ? WarningShape.Guard : kind switch
            {
                TableAttackKind.Area => WarningShape.Area,
                TableAttackKind.Projectile => overhead ? WarningShape.Volley : WarningShape.Shot,
                _ => damage >= 5 || attackContact?.style is "charge" or "chop" or "pot" ||
                     opponent is BasicEnemy.Hewer or BasicEnemy.ScaffoldWrecker ? WarningShape.Heavy : WarningShape.Slash
            };
            // Switching defense or difficulty must not rewind the warning.
            CancelOverheadCue();
            if (warningActive && warningMove==move && warningShape==shape && warningStill==reduced) return;
            warningActive=true;
            warningElapsed=0;
            warningShape=shape;
            warningMove=move;
            warningStill=reduced;
            warningFrames=readyFrames ?? enemySwing;
            // Stop before contact/release. Equipment clips and paired captors have different timing.
            warningLast=readyFrames!=null ? readyFrames.Length-1 :
                equippedStrike.HasValue ? equippedStrike.Value.Frame(equippedStrike.Value.Impact-.01f)-1 :
                2;
            if (shape==WarningShape.Slash && readyFrames!=null && attackContact?.style=="cut")
                warningLast=3; // Compact sword lift. Reserve the full backswing for heavy blows.
            if (guard && captorGuard!=null) { warningFrames=captorGuard; warningLast=7; }
            else if (move==FearSpecial.RainingArrows && skyReadyFrames!=null)
            { warningFrames=skyReadyFrames; warningLast=5; }
            else if (overhead && edenLiftFrames!=null && kind==TableAttackKind.Projectile)
            { warningFrames=edenLiftFrames; warningLast=3; }
            if (celestialIdle!=null && (guard || overhead || shape==WarningShape.Heavy))
            {
                warningFrames=guard?enclosure:this.overhead;
                warningLast=guard?4:1;
            }
            warningMark.gameObject.SetActive(true);
            UpdateWarning(0f);
        }

        private void UpdateWarning(float delta)
        {
            if (!warningActive || striking || menuIsOpen?.Invoke()==true) return;
            if (!warningStill) warningElapsed+=delta;
            float duration=warningShape switch
            {
                WarningShape.Slash => .28f,
                WarningShape.Heavy => .65f,
                WarningShape.Area => .72f,
                _ => .52f
            };
            float draw=warningStill ? 1f : Mathf.Clamp01(warningElapsed/duration);
            float pulse=warningStill ? 1f : .5f-.5f*Mathf.Cos(warningElapsed*Mathf.PI/duration);
            int index=Mathf.Min(warningLast,(int)(draw*(warningLast+1)));
            enemy.texture=warningFrames[index] ?? enemyIdle;
            warningMark.Set(warningShape,pulse);
        }

        internal void EndWarning()
        {
            if (!warningActive) return;
            warningActive=false;
            warningMark.gameObject.SetActive(false);
            enemy.texture=enemyIdle;
            warningFrames=null;
        }
    }
}
