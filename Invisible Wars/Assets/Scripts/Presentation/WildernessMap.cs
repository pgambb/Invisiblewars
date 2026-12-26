using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    internal sealed class WildernessMap : MaskableGraphic
    {
        private Transform[] spaces;
        private WildernessRace race;
        private Vector3[] ascent;

        internal void Bind(Transform[] stops, WildernessRace state, Vector3[] trail)
        {
            spaces = stops;
            ascent=trail;
            race = state;
            raycastTarget = false;
            SetVerticesDirty();
        }

        private Vector2 Point(int node)=>Point(spaces[node].position);
        private Vector2 Point(Vector3 p)
        {
            var rect = rectTransform.rect;
            return rect.center + new Vector2(p.x * rect.width / 32f, p.y * rect.height / 18f);
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (race == null) return;
            var rect = rectTransform.rect;
            Quad(mesh, rect.min, new Vector2(rect.xMin,rect.yMax), rect.max,
                new Vector2(rect.xMax,rect.yMin), new Color32(37,26,18,212));
            var road = new Color32(190,151,92,255);
            for (int i=0; i<40; i++) Line(mesh,Point(i),Point((i+1)%40),road);
            for (int i=0; i<4; i++)
            {
                Line(mesh,Point(i*10),Point(40+i),road);
                Line(mesh,Point(40+i),Point(i*10+4),road);
                Pin(mesh,Point(i*10+2),2.5f, (race.pieces & (1<<i)) != 0 ? Color.white : road);
            }
            if(race.ExitOpen){
                var previous=Point(10);
                foreach(var pos in ascent){var next=Point(pos);Line(mesh,previous,next,Color.yellow);previous=next;}
            }
            for (int i=1; i<race.runners.Length; i++)
            {
                int node = race.runners[i];
                if (node<0 || WildernessRace.Distance(race.hero,node)>WildernessView.PursuitSight) continue;
                Pin(mesh,Point(node),2.5f,new Color32(236,118,92,255));
            }
            int mosesNode = race.moses ? race.hero : race.runners[0];
            if (mosesNode >= 0)
                Pin(mesh, Point(mosesNode), 6f, Color.yellow);
            Pin(mesh,Point(race.hero),4f,new Color32(118,253,229,255));
        }

        private static void Line(VertexHelper mesh,Vector2 a,Vector2 b,Color tint)
        {
            var v = Vector2.Perpendicular((b-a).normalized)*.85f;
            Quad(mesh,a-v,a+v,b+v,b-v,tint);
        }

        private static void Pin(VertexHelper mesh,Vector2 p,float r,Color tint) =>
            Quad(mesh,p+Vector2.down*r,p+Vector2.left*r,p+Vector2.up*r,p+Vector2.right*r,tint);

        private static void Quad(VertexHelper mesh,Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color tint)
        {
            int n=mesh.currentVertCount;
            mesh.AddVert(a,tint,Vector2.zero);
            mesh.AddVert(b,tint,Vector2.zero);
            mesh.AddVert(c,tint,Vector2.zero);
            mesh.AddVert(d,tint,Vector2.zero);
            mesh.AddTriangle(n,n+1,n+2);
            mesh.AddTriangle(n,n+2,n+3);
        }
    }
}
