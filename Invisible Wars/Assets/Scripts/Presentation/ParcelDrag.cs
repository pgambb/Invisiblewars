using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    internal sealed class ParcelDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        internal Button Weapon, Armor;
        internal System.Action<bool> Equip;
        private Button source;
        private Vector2 home;

        public void OnBeginDrag(PointerEventData e)
        {
            source = GetComponent<Button>();
            if (!source.interactable) { source = null; return; }
            home = source.image.rectTransform.anchoredPosition;
            e.eligibleForClick = false;
        }

        public void OnDrag(PointerEventData e)
        {
            if (source) source.image.rectTransform.anchoredPosition += e.delta / source.image.canvas.scaleFactor;
        }

        private void OnDisable() => Restore();
        private void Restore()
        {
            if (source) source.image.rectTransform.anchoredPosition = home;
            source = null;
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (!source) return;
            Restore();
            foreach (var slot in new[] { Weapon, Armor })
                if (slot.interactable && RectTransformUtility.RectangleContainsScreenPoint(
                    (RectTransform)slot.transform, e.position, e.pressEventCamera)) Equip(slot == Weapon);
        }
    }
}
