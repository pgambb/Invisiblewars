using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    // Combined low-poly toruses. Project the lit tube onto the same canvas as
    // the Blender actors, keeping a separate draw behind the formation.
    [RequireComponent(typeof(CanvasRenderer))]
    internal sealed class JudgmentMesh : MaskableGraphic
    {
        const int N=12,M=6;
        struct Vertex { internal Vector3 p,n; }
        static readonly Vertex[] tube=Build();
        static Vertex[] Build()
        {
            var v=new Vertex[N*M];
            for(int i=0;i<N;i++)
            {
                float a=i*Mathf.PI*2/N;
                var p=new Vector3(.65f*Mathf.Cos(a),.33f*Mathf.Sin(a));
                var outside=new Vector3(.33f*Mathf.Cos(a),.65f*Mathf.Sin(a)).normalized;
                for(int j=0;j<M;j++){
                    float b=j*Mathf.PI*2/M;
                    var n=outside*Mathf.Cos(b)+Vector3.forward*Mathf.Sin(b);
                    v[i*M+j]=new Vertex{p=p+n*.118f,n=n};
                }
            }
            return v;
        }
        internal struct Piece
        {
            public Vector2 p,axis;
            public float roll,flash;
        }
        readonly List<Piece> pieces=new(400);
        bool icon;
        internal static JudgmentMesh Layer(RectTransform parent,string title)
        {
            var g=new GameObject(title,typeof(RectTransform),typeof(CanvasRenderer),typeof(JudgmentMesh)).GetComponent<JudgmentMesh>();
            g.raycastTarget=false;
            g.rectTransform.SetParent(parent,false);
            RpgUi.Place(g.rectTransform,0,0,1,1);
            return g;
        }
        internal static void Icon(RectTransform parent,float x,float y,float right,float top)
        {
            var g=Layer(parent,"Gold links");g.icon=true;
            RpgUi.Place(g.rectTransform,x,y,right,top);
        }
        internal void ResetPieces(){pieces.Clear();SetVerticesDirty();}
        internal void Link(Vector2 p,Vector2 axis,float roll,float flash=0)
        {
            pieces.Add(new Piece{p=p,axis=axis,roll=roll,flash=flash});
        }
        internal void Spark(Vector2 p,float radius,float light=1)=>Link(p,new Vector2(radius,0),-99,light);
        static readonly Vector3 key=new Vector3(-.38f,.78f,.5f).normalized;
        static readonly Color shade=new Color32(107,46,8,255),gold=new Color32(255,182,24,255),shine=new Color32(255,253,192,255);
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if(icon){
                pieces.Clear();
                var r=rectTransform.rect;
                Vector2 axis=new Vector2(.8f,.6f)*Mathf.Min(r.width,r.height)*.41f;
                for(int i=-1;i<=1;i++)Link(r.center+axis*(i*.88f),axis,i==0?1.08f:-.12f);
            }
            foreach(var l in pieces)
            {
                int first=vh.currentVertCount;
                if(l.roll<-90)
                {
                    vh.AddVert(l.p,Alpha(shine,l.flash),Vector2.zero);
                    for(int i=0;i<=8;i++){
                        float a=i*Mathf.PI/4;
                        vh.AddVert(l.p+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*l.axis.x*(i%2==0?1:.26f),Alpha(gold,0),Vector2.zero);
                        if(i>0)vh.AddTriangle(first,first+i,first+i+1);
                    }
                    continue;
                }
                float c=Mathf.Cos(l.roll),s=Mathf.Sin(l.roll);
                var x=l.axis;var y=new Vector2(-x.y,x.x);
                var u=x.normalized;
                float lx=u.x*key.x+u.y*key.y,ly=u.x*key.y-u.y*key.x;
                foreach(var v in tube)
                {
                    var pos=l.p+x*v.p.x+y*(c*v.p.y-s*v.p.z);
                    float light=lx*v.n.x+ly*(c*v.n.y-s*v.n.z)+key.z*(s*v.n.y+c*v.n.z);
                    var col=light<.32f?Color.Lerp(shade,gold,(light+.62f)*1.07f):Color.Lerp(gold,shine,(light-.32f)*1.9f);
                    vh.AddVert(pos,Color.Lerp(col,Color.white,l.flash),Vector2.zero);
                }
                // Draw the nearer half last so each link keeps a visible hole.
                for(int h=0;h<N;h++)
                for(int j=0;j<M;j++)
                {
                    int i=(h+N/2)%N;
                    int a=first+i*M,b=first+(i+1)%N*M,k=(j+1)%M;
                    vh.AddTriangle(a+j,b+j,b+k);vh.AddTriangle(a+j,b+k,a+k);
                }
            }
        }
        static Color Alpha(Color c,float a){c.a=a;return c;}
    }
}
