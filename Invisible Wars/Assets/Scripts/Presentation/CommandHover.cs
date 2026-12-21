using UnityEngine;
using UnityEngine.EventSystems;
namespace InvisibleWars
{
    public sealed class CommandHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        internal System.Action<bool> Show;
        public void OnPointerEnter(PointerEventData e)=>Show?.Invoke(true);
        public void OnPointerExit(PointerEventData e)=>Show?.Invoke(false);
    }
}
