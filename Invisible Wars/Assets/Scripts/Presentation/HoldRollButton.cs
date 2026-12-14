using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace InvisibleWars
{
    internal sealed class HoldRollButton : Button
    {
        internal System.Func<bool> BeginHold;
        internal System.Action ReleaseHold;
        internal System.Action CancelHold;
        private int? pointer;

        public override void OnPointerDown(PointerEventData eventData)
        {
            base.OnPointerDown(eventData);
            if (eventData.button == PointerEventData.InputButton.Left && pointer == null && BeginHold?.Invoke() == true)
                pointer = eventData.pointerId;
        }

        public override void OnPointerUp(PointerEventData eventData)
        {
            base.OnPointerUp(eventData);
            if (eventData.button != PointerEventData.InputButton.Left || pointer != eventData.pointerId)
                return;
            pointer = null;
            ReleaseHold?.Invoke();
        }

        public override void OnPointerClick(PointerEventData eventData)
        {
            // Pointer releases are handled above, including releases outside the button.
        }

        // The held-input handler commits on release. Gamepad submit and programmatic clicks still work.
        public override void OnSubmit(BaseEventData eventData)
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.enterKey.isPressed || keyboard.numpadEnterKey.isPressed || keyboard.spaceKey.isPressed))
                return;
            base.OnSubmit(eventData);
        }

        protected override void OnDisable()
        {
            CancelPointer();
            base.OnDisable();
        }

        internal void CancelPointer()
        {
            if (pointer == null)
                return;
            pointer = null;
            CancelHold?.Invoke();
        }
    }
}
