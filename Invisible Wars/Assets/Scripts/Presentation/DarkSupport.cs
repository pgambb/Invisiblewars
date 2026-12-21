using UnityEngine;
using UnityEngine.UI;
using Move=InvisibleWars.TriviaBattle.Tactical.Move;

namespace InvisibleWars
{
    // Render once per cast in formation space so both ends follow the combatants.
    internal sealed class DarkSupport : MaskableGraphic
    {
        private Move spell;
        private Vector3 source,target;
        private float time;
        private bool still;

        internal void Draw(Move kind,Vector3 from,Vector3 to,float progress,bool reduced)
        {
            spell=kind;source=from;target=to;time=progress;still=reduced;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var bounds=rectTransform.rect;
            Vector2 Chest(Vector3 foot)=>bounds.min+new Vector2(foot.x*bounds.width,(foot.y+.088f*foot.z)*bounds.height);
            Vector2 a=Chest(source),b=Chest(target);
            float r=bounds.height*.075f*target.z;
            float fade=Mathf.SmoothStep(0,1,time*6)*Mathf.SmoothStep(0,1,(1-time)*4);
            float t=still?.49f:time;
            float burst=Mathf.SmoothStep(0,1,(t-.42f)*2);
            bool heal=spell==Move.Mend,clean=spell==Move.Cleanse;
            Color hue=heal?new Color(.72f,.06f,1):clean?new Color(.41f,.28f,1):new Color(1,.12f,.035f);
            Color hot=Color.Lerp(hue,Color.white,.72f);
            void Line(Vector2 p,Vector2 q,float width,Color ink,float alpha)
            {
                Vector2 d=Vector2.Perpendicular(q-p).normalized*r*width;
                ink.a=alpha*fade;
                int i=mesh.currentVertCount;
                mesh.AddVert(p-d,ink,Vector2.zero);mesh.AddVert(p+d,ink,Vector2.zero);
                mesh.AddVert(q+d,ink,Vector2.zero);mesh.AddVert(q-d,ink,Vector2.zero);
                mesh.AddTriangle(i,i+1,i+2);mesh.AddTriangle(i,i+2,i+3);
            }
            void Rune(Vector2 p,Vector2 q,float w)
            {
                Line(p,q,w*4,hue,.19f);Line(p,q,w*1.9f,hue,.93f);Line(p,q,w*.6f,hot,1);
            }
            Vector2 Rad(float angle)=>new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
            for(int k=0;k<3;k++)
            {
                Vector2 prev=a;
                for(int i=1;i<=48;i++)
                {
                    float u=i/48f;
                    var p=Vector2.Lerp(a,b,u)+Vector2.up*r*Mathf.Sin(u*Mathf.PI)*
                        (.9f+.27f*Mathf.Sin(10*u-14*t+k*2.094f));
                    float d=Mathf.Repeat(2*t-u+k/3f,1);
                    if(t<.65f && u<t*3 && u>t*4-1.65f)Rune(prev,p,.009f+.032f*(1-d));
                    prev=p;
                }
            }
            for(int i=0;i<32;i++)
            {
                float angle=i*2.4f;
                float f=Mathf.Repeat(t*1.6f+i*.283f,1);
                Vector2 dir=Rad(angle);
                Vector2 p=b+r*(heal?new Vector2(Mathf.Cos(angle+t*8)*(.98f-.58f*f),2*f-1):dir*(.38f+burst+f*.35f));
                Rune(p,p+r*.13f*(heal?Vector2.up:dir),.023f*(1-f));
            }
            if(clean||heal)
            {
                for(int j=-1;j<=1;j++)
                for(int i=0;i<64;i++)
                {
                    if(clean && i%8==7)continue;
                    Vector2 Band(float angle)=>b+r*new Vector2(Mathf.Cos(angle)*(1+burst*.45f),
                        j*.42f+.23f*Mathf.Sin(angle)+.16f*Mathf.Cos(angle)+(heal?t-.5f:0));
                    float angle=i*Mathf.PI/32+t*3;
                    var offset=clean?Rad(i/8*Mathf.PI/4+t*3)*r*burst:Vector2.zero;
                    Rune(Band(angle)+offset,Band(angle+Mathf.PI/32)+offset,.023f);
                }
                if(heal)
                {
                    Rune(b-Vector2.right*r*.3f,b+Vector2.right*r*.3f,.065f);
                    Rune(b-Vector2.up*r*.3f,b+Vector2.up*r*.3f,.065f);
                }
            }
            else
            {
                // Crossed blades flare above the recipient.
                foreach(int sign in new[]{-1,1})
                {
                    var d=new Vector2(.62f*sign,.8f)*r;
                    var g=Vector2.Perpendicular(d)*.24f;
                    Rune(b-d*.68f,b+d,.048f);
                    Rune(b-d*.33f-g,b-d*.33f+g,.052f);
                }
            }
        }
    }
}
