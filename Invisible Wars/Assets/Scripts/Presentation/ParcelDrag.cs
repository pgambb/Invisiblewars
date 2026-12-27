using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    internal sealed class ParcelDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler,
        IPointerEnterHandler, IPointerExitHandler
    {
        internal System.Action<PointerEventData> Begin, Move, End;
        internal System.Action<bool> Hover;
        public void OnBeginDrag(PointerEventData e) => Begin(e);
        public void OnDrag(PointerEventData e) => Move(e);
        public void OnEndDrag(PointerEventData e) => End(e);
        public void OnPointerEnter(PointerEventData e) => Hover(true);
        public void OnPointerExit(PointerEventData e) => Hover(false);
    }

    internal sealed class EquipmentPreview : MonoBehaviour
    {
        internal RawImage Actor;
        internal bool Still;
        private BattleStage.GuardLoop loop;
        private Texture neutral;
        private string clip;
        internal void Show(string prefix, bool boxer)
        {
            if (clip == prefix) return;
            clip=prefix;
            if (prefix.StartsWith("Watchman",System.StringComparison.Ordinal))
            {
                var frames=new Texture2D[12];
                for(int i=0;i<frames.Length;i++)
                    frames[i]=WatchAssets.Actor(prefix+"Guard_"+Mathf.Min(i,12-i).ToString("00"));
                Actor.texture=neutral=frames[0];
                loop=new BattleStage.GuardLoop(frames,5f);
                return;
            }
            loop=new BattleStage.GuardLoop(prefix,boxer ? 45 : 44);
            Actor.texture=neutral=Resources.Load<Texture2D>($"CombatGuard/{prefix}Stance_00");
        }
        private void Update() => loop?.Tick(Actor,neutral,Time.unscaledDeltaTime,Still);
    }
}
