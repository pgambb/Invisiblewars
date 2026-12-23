using UnityEngine;
namespace InvisibleWars
{
    [RequireComponent(typeof(Camera))]
    public sealed class EdenTerrainGrade : MonoBehaviour
    {
        internal EdenRoadFog source;
        void OnRenderImage(RenderTexture from,RenderTexture to)
        {
            if(!source||!source.MapVisible||!source.TerrainVisible){Graphics.Blit(from,to);return;}
            var camera=GetComponent<Camera>();
            Vector3 a=source.transform.InverseTransformPoint(camera.ViewportToWorldPoint(new Vector3(0,0,-camera.transform.position.z)));
            Vector3 b=source.transform.InverseTransformPoint(camera.ViewportToWorldPoint(new Vector3(1,1,-camera.transform.position.z)));
            var material=source.TerrainMaterial;
            material.SetVector("_ViewRect",new Vector4(a.x,a.y,b.x-a.x,b.y-a.y));
            Graphics.Blit(from,to,material);
        }
    }
}
