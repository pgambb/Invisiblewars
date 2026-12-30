using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private const float RollSampleSeconds = .06f;
        private bool holdingRoll;
        private bool? slowedPreview;
        private int heldFirst, heldSecond;
        private float rollHoldStart, nextRollSample, heldVisualSeconds;
        private KeyControl rollKey;

        private bool RollInputAvailable => run != null && EdenPatrolReady && !edenChestOffer && !run.NeedsRoute && !moving && trivia == null && run.CanRoll &&
            !MenuIsOpen && !ItemRollInProgress && !AdvancementOpen && boardPanel.activeInHierarchy &&
            (slingTargets == null || !slingTargets.gameObject.activeSelf);

        private bool BeginHeldRoll()
        {
            if (holdingRoll || !RollInputAvailable || !rollButton.IsInteractable())
                return false;
            holdingRoll = true;
            rollHoldStart = Time.unscaledTime;
            heldVisualSeconds = 0f;
            SampleHeldRoll(rollHoldStart);
            if (boardEffects.Bane == BoardBane.Slowed)
                slowedPreview ??= Random.Range(0, 100) < run.WorldChance(30);
            prototypeArt.ShakeDice(0f, boardEffects.Bane == BoardBane.Slowed && slowedPreview == true, reduceStoryMotion);
            return true;
        }

        private void SampleHeldRoll(float now)
        {
            heldFirst = Random.Range(1, 7);
            heldSecond = Random.Range(1, 7);
            nextRollSample = now + RollSampleSeconds;
        }

        private void CommitHeldRoll()
        {
            if (!holdingRoll)
                return;
            if (!RollInputAvailable)
            {
                CancelHeldRoll();
                return;
            }
            int first = heldFirst, second = heldSecond;
            bool? preview = slowedPreview;
            holdingRoll = false;
            rollKey = null;
            slowedPreview = null;
            StartCoroutine(RollThenWalkExtended(first, 0, second, preview, heldVisualSeconds));
        }

        private void CancelHeldRoll()
        {
            bool wasHeld = holdingRoll;
            holdingRoll = false;
            rollKey = null;
            if (rollButton is HoldRollButton button)
                button.CancelPointer();
            if (wasHeld)
                prototypeArt?.EndDiceShake();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused)
            {
                CancelHeldRoll();
                CancelMapGesture();
            }
        }

        private void UpdateHeldRoll()
        {
            if (rollButton == null || run == null)
                return;
            if (holdingRoll)
            {
                if (!RollInputAvailable || rollKey != null && EventSystem.current?.currentSelectedGameObject != rollButton.gameObject)
                {
                    CancelHeldRoll();
                    return;
                }
                if (rollKey != null && !rollKey.isPressed)
                {
                    CommitHeldRoll();
                    return;
                }
                float now = Time.unscaledTime;
                if (now >= nextRollSample)
                    SampleHeldRoll(now);
                heldVisualSeconds = now - rollHoldStart;
                prototypeArt.ShakeDice(heldVisualSeconds, boardEffects.Bane == BoardBane.Slowed && slowedPreview == true,
                    reduceStoryMotion);
                return;
            }
            if (EventSystem.current?.currentSelectedGameObject != rollButton.gameObject)
                return;
            var keys = Keyboard.current;
            if (keys == null)
                return;
            var key = keys.enterKey.wasPressedThisFrame ? keys.enterKey :
                keys.numpadEnterKey.wasPressedThisFrame ? keys.numpadEnterKey :
                keys.spaceKey.wasPressedThisFrame ? keys.spaceKey : null;
            if (key != null && BeginHeldRoll())
                rollKey = key;
        }
    }
}
