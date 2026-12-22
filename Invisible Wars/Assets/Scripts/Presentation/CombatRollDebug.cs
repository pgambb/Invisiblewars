using UnityEngine;
using UnityEngine.UI;
namespace InvisibleWars
{
    internal sealed class CombatRollDebug:MaskableGraphic
    {
        internal CombatRollPath Path;
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();var r=rectTransform.rect;
            Vector2 Point(Vector3 p)=>r.min+Vector2.Scale(r.size,new Vector2(p.x,p.y));
            void Line(Vector2 a,Vector2 b,Color color,float width){
                var n=new Vector2(-(b-a).y,(b-a).x).normalized*width;
                int v=vh.currentVertCount;vh.AddVert(a-n,color,Vector2.zero);vh.AddVert(a+n,color,Vector2.zero);
                vh.AddVert(b+n,color,Vector2.zero);vh.AddVert(b-n,color,Vector2.zero);
                vh.AddTriangle(v,v+1,v+2);vh.AddTriangle(v,v+2,v+3);
            }
            for(int i=1;i<=78;i++)Line(Point(Path.At((i-1)*.025f)),Point(Path.At(i*.025f)),i<35?Color.yellow:Color.cyan,2);
            foreach(var p in new[]{Path.Home,Path.Landing}){
                var a=Point(p);Line(a-Vector2.right*10,a+Vector2.right*10,Color.white,2);Line(a-Vector2.up*10,a+Vector2.up*10,Color.white,2);
            }
        }
    }
}
