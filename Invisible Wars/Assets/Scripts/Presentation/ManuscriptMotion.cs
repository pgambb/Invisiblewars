using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    internal enum InkCue { Brush, Light, Target, Unfold, Success, Error }

    // A transparent layer behind the label. Never change a control's transform,
    // navigation, hit area or visibility to animate the paint.
    [RequireComponent(typeof(CanvasRenderer))]
    internal sealed class ManuscriptMotion : MaskableGraphic
    {
        private BoardPrototypeController owner;
        private bool replay;
        private Coroutine animationRun;
        internal InkCue Cue { get; private set; }
        internal float Progress { get; private set; } = 1;
        private static readonly Color Gold=new Color32(255,191,47,255);
        private static readonly Color Shine=new Color32(255,249,193,255);
        private static readonly Color Ink=new Color32(6,14,36,255);

        internal static ManuscriptMotion Attach(BoardPrototypeController owner,RectTransform parent,
            InkCue cue,bool replay=false,float delay=0)
        {
            var obj=new GameObject("Manuscript light",typeof(RectTransform),typeof(CanvasRenderer),typeof(LayoutElement),typeof(ManuscriptMotion));
            var art=obj.GetComponent<ManuscriptMotion>();
            art.raycastTarget=false;
            obj.GetComponent<LayoutElement>().ignoreLayout=true;
            var rect=art.rectTransform;
            rect.SetParent(parent,false);
            rect.SetAsFirstSibling();
            RpgUi.Place(rect,0,0,1,1);
            art.owner=owner;
            art.replay=replay;
            art.Play(cue,delay);
            return art;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if(owner&&replay)Play(Cue);
        }

        protected override void OnDisable()
        {
            if(animationRun!=null)StopCoroutine(animationRun);
            animationRun=null;
            Progress=1;
            base.OnDisable();
        }

        internal void Play(InkCue cue,float delay=0)
        {
            Cue=cue;
            if(animationRun!=null)StopCoroutine(animationRun);
            animationRun=null;
            Progress=1;
            SetVerticesDirty();
            if(!isActiveAndEnabled||!owner||!owner.AllowManuscriptMotion)return;
            float duration=cue switch {
                InkCue.Light=>.15f,InkCue.Brush=>.17f,InkCue.Target=>.20f,
                InkCue.Unfold=>.22f,InkCue.Success=>.25f,_=>.20f};
            animationRun=StartCoroutine(Animate(owner.InkTime+delay,duration));
        }

        private IEnumerator Animate(double start,float duration)
        {
            while(owner&&owner.AllowManuscriptMotion)
            {
                Progress=Mathf.Clamp01((float)(owner.InkTime-start)/duration);
                if(Progress>=1)break;
                SetVerticesDirty();
                yield return null;
            }
            Progress=1;
            animationRun=null;
            SetVerticesDirty();
        }

        private static Color Alpha(Color c,float opacity)
        {
            c.a=Mathf.Clamp01(opacity);
            return c;
        }

        // A tapered strip, with separate colors on the two long edges.
        private static void Strip(VertexHelper mesh,Vector2 a,Vector2 b,Vector2 offset,Color from,Color to)
        {
            int i=mesh.currentVertCount;
            mesh.AddVert(a,from,Vector2.zero);
            mesh.AddVert(b,from,Vector2.zero);
            mesh.AddVert(b+offset,to,Vector2.zero);
            mesh.AddVert(a+offset,to,Vector2.zero);
            mesh.AddTriangle(i,i+1,i+2);
            mesh.AddTriangle(i,i+2,i+3);
        }

        private static void Glint(VertexHelper mesh,Vector2 p,float size)
        {
            // Long axial points and short intermediate rays.
            int first=mesh.currentVertCount;
            mesh.AddVert(p,Color.white,Vector2.zero);
            for(int i=0;i<=16;i++)
            {
                float angle=i*Mathf.PI/8;
                float radius=size*(i%2!=0 ? .14f:i%4==0?1:.48f);
                mesh.AddVert(p+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*radius,
                    i%2==0?Alpha(Gold,.12f):Shine,Vector2.zero);
                if(i>0)mesh.AddTriangle(first,first+i,first+i+1);
            }
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if(Progress<=0||Progress>=1)return;
            var r=rectTransform.rect;
            if(r.width<=0||r.height<=0)return;
            float t=Progress,fade=Mathf.Sin(t*Mathf.PI);
            float ease=Mathf.SmoothStep(0,1,t);
            if(Cue==InkCue.Target)
            {
                // Two traveling lights trace the existing ellipse from the back.
                Vector2 radius=new Vector2(.417f*r.width,.324f*r.height);
                for(int side=-1;side<=1;side+=2)
                {
                    Vector2 previous=default;
                    for(int i=0;i<=20;i++)
                    {
                        float u=i/20f;
                        float a=Mathf.PI*Mathf.Max(0,ease-.35f*(1-u));
                        Vector2 p=r.center+new Vector2(side*radius.x*Mathf.Sin(a),radius.y*Mathf.Cos(a));
                        if(i>0)Strip(mesh,previous,p,Vector2.up*(1+2*u),Alpha(Shine,u*fade),Alpha(Gold,u*fade));
                        previous=p;
                    }
                    Glint(mesh,previous,r.height*.33f*fade);
                }
                return;
            }
            if(Cue==InkCue.Unfold)
            {
                // The folds travel to the edges under the text. The full page
                // is readable from the first frame, including timed prompts.
                for(int side=-1;side<=1;side+=2)
                {
                    float y=r.center.y+side*r.height*.429f*ease;
                    var a=new Vector2(r.xMin+26,y);
                    var b=new Vector2(r.xMax-26,y);
                    var normal=Vector2.up*side;
                    Strip(mesh,a,b,normal*24,Alpha(new Color32(124,64,21,255),.26f*fade),Color.clear);
                    Strip(mesh,a,b,-normal*15,Alpha(Shine,.80f*fade),Color.clear);
                    Strip(mesh,a,b,normal*1.6f,Alpha(Gold,.78f*fade),Alpha(Shine,fade));
                }
                return;
            }

            float x=Mathf.Lerp(r.xMin+.07f*r.width,r.xMax-.18f*r.width,t);
            float half=r.height*.36f;
            var low=new Vector2(x-half*.28f,r.center.y-half);
            var high=new Vector2(x+half*.28f,r.center.y+half);
            if(Cue==InkCue.Error)
            {
                // A brief ink wash with an oxblood edge. No shake or flashing text.
                for(int i=0;i<7;i++)
                {
                    float y=r.center.y+(i-3)*half*.29f;
                    var a=new Vector2(r.xMin+r.width*(.055f+.008f*(i%3)),y);
                    var b=new Vector2(x+r.width*.015f*(i%4),y);
                    Strip(mesh,a,b,Vector2.up*half*.30f,Alpha(Ink,fade*.45f),Alpha(Ink,fade*.40f));
                }
                Strip(mesh,low,high,Vector2.left*6,Alpha(new Color32(165,40,28,255),fade*.85f),Color.clear);
                return;
            }
            bool brush=Cue==InkCue.Brush;
            float span=Mathf.Min(85,r.width*.24f);
            Strip(mesh,low,high,Vector2.left*span,Alpha(brush?Ink:Shine,fade*(brush ? .48f:.54f)),Color.clear);
            Strip(mesh,low,high,Vector2.right*span*.37f,Alpha(Gold,.42f*fade),Color.clear);
            var tip=Vector2.Lerp(low,high,.07f);
            Strip(mesh,tip,tip+Vector2.left*Mathf.Min(x-r.xMin-8,span*1.6f),Vector2.up*1.5f,Alpha(Gold,fade),Color.clear);
            Glint(mesh,tip,fade*Mathf.Min(19,half*.73f));
            if(Cue==InkCue.Success)Glint(mesh,high-Vector2.right*span*.36f,fade*13);
        }
    }

    public sealed partial class BoardPrototypeController
    {
        internal bool AllowManuscriptMotion=>!reduceStoryMotion&&!MenuIsOpen;
        internal double InkTime=>TriviaClock;
    }
}
