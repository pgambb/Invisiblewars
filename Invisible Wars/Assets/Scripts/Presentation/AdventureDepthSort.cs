using UnityEngine;
using UnityEngine.Rendering;

namespace InvisibleWars
{
    // Ground anchors decide occlusion; the existing order inside an actor group is preserved.
    [DisallowMultipleComponent]
    public sealed class AdventureDepthSort : MonoBehaviour
    {
        public const int FogOrder = 3000;
        public enum DepthBand { Ground, Water, Air }
        public DepthBand band;
        SortingGroup group;
        public static int Order(float groundY,DepthBand band=DepthBand.Ground) => band==DepthBand.Water ? -2 : (band==DepthBand.Air?2000:1000)-Mathf.RoundToInt(groundY*20);
        void Awake()=>Refresh();
        void LateUpdate()=>Refresh();
        public void Refresh()
        {
            if(!group)group=GetComponent<SortingGroup>();
            if(!group)group=gameObject.AddComponent<SortingGroup>();
            group.sortingOrder=Order(transform.position.y,band);
        }
    }
}
