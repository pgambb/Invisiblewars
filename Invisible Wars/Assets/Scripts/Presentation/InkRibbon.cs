using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    // A stretchable ink wash. Keep the gilded star circular at any aspect
    // ratio and leave the middle clear for live, independently scaled text.
    internal sealed class InkRibbon : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect=rectTransform.rect;
            Vector2 At(float x,float y)=>new(rect.xMin+rect.width*x,rect.yMin+rect.height*y);
            void Triangle(Vector2 a,Vector2 b,Vector2 c,Color32 ink)
            {
                int n=mesh.currentVertCount;
                mesh.AddVert(a,ink,Vector2.zero);
                mesh.AddVert(b,ink,Vector2.zero);
                mesh.AddVert(c,ink,Vector2.zero);
                mesh.AddTriangle(n,n+1,n+2);
            }
            Color32 blue=new(17,35,70,255),shadow=new(9,18,39,255);
            Color32 gold=new(237,174,64,255),light=new(255,234,157,255);
            // Split bristle tips with fixed lengths so a redraw never flickers.
            for(int i=0;i<48;i++)
            {
                float y=.08f+i*.0175f;
                float end=.91f+.044f*Mathf.Sin(y*Mathf.PI)+.038f*Mathf.PerlinNoise(i*.87f,2.7f);
                var ink=Color32.Lerp(shadow,blue,(i%5)*.035f+y*.67f);
                Vector2 a=At(0,y),b=At(0,y+.018f),c=At(end-.019f,y+.018f),d=At(end-.019f,y);
                Triangle(a,b,c,ink);Triangle(a,c,d,ink);
                Triangle(d,c,At(end+.015f*Mathf.Sin(i*17),y+.012f),ink);
            }
            foreach(int sign in new[]{1,-1})
            {
                Vector2 Edge(float x)=>At(x,.5f+sign*(.417f+.022f*Mathf.Sin(8*x)));
                var thickness=Vector2.up*rect.height*.021f;
                for(int j=0;j<36;j++)
                {
                    var a=Edge(j*.025f);var b=Edge((j+1)*.025f);
                    Triangle(a,b,a+thickness,gold);Triangle(a+thickness,b,b+thickness,light);
                }
                Triangle(Edge(.9f),Edge(.9f)+thickness,Edge(.991f),gold);
            }
            var center=At(.066f,.5f);
            for(int i=0;i<8;i++)
            {
                float angle=i*Mathf.PI/4;
                var axis=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                float length=i%2==1?.21f:i%4==0?.29f:.47f;
                var point=center+axis*rect.height*length;
                var edge=Vector2.Perpendicular(axis)*rect.height*.063f;
                Triangle(center,point,center+edge,light);
                Triangle(center,point,center-edge,gold);
            }
        }
    }
}
