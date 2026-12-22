using UnityEngine;
using UnityEngine.UI;
namespace InvisibleWars
{
    // A short ground-contact puff, deliberately confined to the boot/shoulder area.
    internal sealed class EvasionDust:MaskableGraphic
    {
        float phase;
        internal void Draw(float u){phase=Mathf.Clamp01((u-.29f)/.37f);SetVerticesDirty();}
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();if(phase<=0||phase>=1)return;
            var r=rectTransform.rect;
            for(int i=0;i<7;i++){
                Vector2 center=r.center+new Vector2(Mathf.Cos(i*2.4f)*r.width*.38f*phase,Mathf.Abs(Mathf.Sin(i*1.7f))*r.height*.2f*phase);
                float radius=r.height*(.08f+.05f*(i%3))*(.3f+phase);
                var tint=new Color(.61f,.46f,.28f,.32f*(1-phase));
                int first=vh.currentVertCount;vh.AddVert(center,tint,Vector2.zero);
                for(int k=0;k<9;k++)vh.AddVert(center+new Vector2(Mathf.Cos(k*Mathf.PI/4),Mathf.Sin(k*Mathf.PI/4)) *radius,tint,Vector2.zero);
                for(int k=0;k<8;k++)vh.AddTriangle(first,first+k+1,first+k+2);
            }
        }
    }
}
