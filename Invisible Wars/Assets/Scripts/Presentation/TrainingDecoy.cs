using UnityEngine;
using UnityEngine.UI;
using TMPro;
using T=InvisibleWars.TriviaBattle.Tactical;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private TrainingDecoy dummy;
        private Figure dummyTarget;
        private void SyncDummy()
        {
            SyncField(theater,tactics.Decoy.HP,tactics.Book?.FieldcraftImproved==true);
        }
        private void SyncField(RectTransform stage,int hp,bool armor)
        {
            if(dummy && dummy.transform.parent!=stage){Destroy(dummy.gameObject);dummy=null;}
            if(hp<=0)return;
            if(!dummy || dummy.Broken)
            {
                var foot=new Vector3(.415f,.465f,1.03f);
                var root=new GameObject("Training decoy",typeof(RectTransform)).GetComponent<RectTransform>();
                root.SetParent(stage,false);
                root.anchorMin=root.anchorMax=new Vector2(foot.x,foot.y);
                root.pivot=new Vector2(.5f,0);root.sizeDelta=new Vector2(240,240);
                dummy=root.gameObject.AddComponent<TrainingDecoy>();
                dummy.Build(prototypeAudio,reduceStoryMotion);
                dummyTarget=new Figure{Foot=foot,Image=dummy.Torso};
                var label=GearPanel(root,"Decoy HP",.245f,1.16f,.755f,1.275f,Coffee);
                dummy.Bar=GearPanel(label,"Health",.02f,.08f,.98f,.92f,new Color(.02f,.56f,.52f));
                dummy.Label=ShopText(label,"Decoy",0,0,1,1,20,Color.white);
                foreach(var graphic in root.GetComponentsInChildren<Graphic>(true))graphic.raycastTarget=false;
            }
            dummy.Display(hp,armor);
        }
    }

    internal sealed class TrainingDecoy:MonoBehaviour
    {
        [Range(.1f,.5f)]public float swaySpeed=.24f;
        public float impactStrength=1,damping=2.15f;
        public float[] recovery={.8f,1.4f,1.8f,2.2f};
        public int[] stars={3,3,4,5};
        public RawImage Torso;
        public TMP_Text Label;
        public RectTransform Bar;
        public bool Broken{get;private set;}
        RectTransform upper,hat,shield,sword,scarf,straw,plate;
        SpringDrawing coil,fx;
        PrototypeAudio audioBus;
        float wind,age=10,period=1,amplitude,angle,speed,phase;
        bool critical,reduced;
        int hp;
        RectTransform Part(string key,Transform holder,float x,float y)
        {
            var image=new GameObject(key,typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            image.texture=Resources.Load<Texture2D>("Fieldcraft/"+key);
            var r=image.rectTransform;r.SetParent(holder,false);
            r.pivot=new Vector2((120+x)/240,(5+y)/240);r.sizeDelta=Vector2.one*240;
            r.localPosition=new Vector3(x,y-(holder==upper?54.5f:0),0);
            return r;
        }
        SpringDrawing Drawing(bool front)
        {
            var d=new GameObject(front?"Dizzy":"Iron coil",typeof(RectTransform),typeof(CanvasRenderer),typeof(SpringDrawing)).GetComponent<SpringDrawing>();
            d.rectTransform.SetParent(transform,false);d.rectTransform.localPosition=Vector3.zero;
            d.rectTransform.sizeDelta=Vector2.one*240;d.front=front;return d;
        }
        internal void Build(PrototypeAudio bus,bool calm)
        {
            audioBus=bus;reduced=calm;
            var shadow=Drawing(false);shadow.shadow=true;
            Part("Base",transform,0,0);
            coil=Drawing(false);
            upper=new GameObject("Post hinge",typeof(RectTransform)).GetComponent<RectTransform>();
            upper.SetParent(transform,false);
            straw=Part("Straw",upper,0,132);
            Torso=Part("Body",upper,0,54.5f).GetComponent<RawImage>();
            plate=Part("Plate",upper,0,125);
            scarf=Part("Scarf",upper,11,145.6f);
            sword=Part("Sword",upper,48.7f,131.5f);
            shield=Part("Shield",upper,-47.7f,125);
            hat=Part("Helmet",upper,0,181.5f);
            fx=Drawing(true);
            wind=Time.time;
        }
        internal void Display(int value,bool armor)
        {
            hp=value;plate.gameObject.SetActive(armor);
            Label.text=$"Decoy  {hp}/6";
            Bar.anchorMax=new Vector2(.02f+.96f*hp/6,.92f);
            Label.transform.parent.gameObject.SetActive(hp>0);
        }
        internal void Strike(int remaining,int raw,bool crit)
        {
            if(Broken||remaining>=hp)return;
            int grade=crit?3:raw>=4?2:raw<=1?0:1;
            int loss=hp-remaining;
            Display(remaining,plate.gameObject.activeSelf);
            Broken=remaining<=0;critical=crit;
            period=Broken?2.45f:recovery[grade];
            float peak=Broken?69:grade switch{0=>20,1=>40,2=>55,_=>70};
            float velocity=Mathf.Clamp(speed*.35f+peak*impactStrength*19.26f,100,1500);
            phase=Mathf.Atan2(angle*15.7f,velocity+damping*angle);
            amplitude=Mathf.Min(92,Mathf.Sqrt(angle*angle+Mathf.Pow((velocity+damping*angle)/15.7f,2)));
            age=0;fx.count=stars[grade];
            audioBus.DecoySound(Broken?3:loss);
        }
        void Update()
        {
            var parent=(RectTransform)transform.parent;
            transform.localScale=Vector3.one*(parent.rect.height*.263f/240);
            float dt=Time.deltaTime;wind+=dt;age+=dt;
            float u=Mathf.Clamp01(age/period);
            float wave=wind*6.283f*swaySpeed+.18f*Mathf.Sin(wind*1.27f);
            float fade=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.65f,1,u));
            float prev=angle;
            angle=Mathf.Clamp(amplitude*Mathf.Sin(phase+age*15.7f)*Mathf.Exp(-damping*age)*fade,-72,72);
            speed=dt>0?(angle-prev)/dt:0;
            float a=(angle+2.9f*Mathf.Sin(wave))*(reduced?.21f:1);
            float rad=a*Mathf.Deg2Rad;
            Vector2 tip=new Vector2(-19*Mathf.Sin(rad),16.5f+38*(.5f+.5f*Mathf.Cos(rad)));
            upper.localPosition=tip;upper.localRotation=Quaternion.Euler(0,0,a);
            float rattle=fade*Mathf.Exp(-3*age)*(reduced?.22f:1);
            float burst=Broken?Mathf.Max(0,age-.255f):0;
            void Shake(RectTransform p,float degrees,float x,float y,float vx,float vy)
            {
                p.localRotation=Quaternion.Euler(0,0,degrees+vx*burst*3);
                p.localPosition=new Vector3(x+vx*burst,y-54.5f+vy*burst-340*burst*burst,0);
            }
            float jump=Mathf.Clamp01(age/.58f);
            Shake(hat,13*rattle*Mathf.Sin(age*47)+2*Mathf.Pow(Mathf.Sin(wave*.5f),14),0,181.5f+(critical?37:6)*4*jump*(1-jump),115,235);
            Shake(shield,21*rattle*Mathf.Sin(age*58),-47.7f,125,-150,150);
            Shake(sword,30*rattle*Mathf.Sin(age*35),48.7f,131.5f,168,128);
            Shake(scarf,6*Mathf.Sin(wave*2)+angle*.42f,11,145.6f,-58,86);
            straw.localRotation=Quaternion.Euler(0,0,2*Mathf.Sin(wave*2.6f)+angle*.1f);
            Torso.color=age<.095f?new Color(1,.49f,.25f):Color.white;
            if(burst>0)
            {
                Torso.enabled=false;plate.gameObject.SetActive(false);straw.gameObject.SetActive(false);
                foreach(var p in new[]{shield,sword,scarf,hat})
                {
                    p.GetComponent<RawImage>().color=new Color(1,1,1,1-Mathf.InverseLerp(.4f,.93f,burst));
                    if(p.localPosition.y< -22)p.gameObject.SetActive(false);
                }
            }
            Vector2 head=(Vector3)tip+upper.localRotation*new Vector3(0,162,0);
            coil.Pose(tip,rad,age,u,Broken);
            fx.Pose(head,rad,age,u,Broken);
            if(Broken&&u>=1)Destroy(gameObject);
        }
    }

    internal sealed class SpringDrawing:MaskableGraphic
    {
        internal bool front,shadow;
        internal int count;
        Vector2 end;float angle,time,life;bool broken;
        internal void Pose(Vector2 p,float a,float age,float u,bool death)
        {
            end=p;angle=a;time=age;life=u;broken=death;SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper m)
        {
            m.Clear();
            Vector2 Dir(float a)=>new Vector2(Mathf.Cos(a),Mathf.Sin(a));
            void Line(Vector2 p,Vector2 q,float w,Color color)
            {
                var d=Vector2.Perpendicular(q-p).normalized*w;int n=m.currentVertCount;
                m.AddVert(p-d,color,Vector2.zero);m.AddVert(p+d,color,Vector2.zero);
                m.AddVert(q+d,color,Vector2.zero);m.AddVert(q-d,color,Vector2.zero);
                m.AddTriangle(n,n+1,n+2);m.AddTriangle(n,n+2,n+3);
            }
            if(shadow)
            {
                for(int j=1;j<=10;j++)
                for(int i=0;i<32;i++)
                {
                    int n=m.currentVertCount;
                    var c=new Color(.1f,.035f,.01f,.094f);
                    m.AddVert(Vector2.zero,c,Vector2.zero);
                    for(int h=i;h<=i+1;h++)m.AddVert(Vector2.Scale(Dir(h*Mathf.PI/16),new Vector2(34+3*j,5+j)),c,Vector2.zero);
                    m.AddTriangle(n,n+2,n+1);
                }
                return;
            }
            if(!front)
            {
                Vector2 last=new Vector2(10,16.5f);
                for(int i=1;i<=120;i++)
                {
                    float t=i/120f,v=t*10*Mathf.PI;
                    var p=new Vector2(end.x*t*t,16.5f+(end.y-16.5f)*t)+Dir(angle*t)*(10*Mathf.Cos(v))+Vector2.up*(2*Mathf.Sin(v));
                    float light=.34f+.16f*Mathf.Sin(v);
                    Line(last,p,3,new Color(.12f,.09f,.08f));
                    Line(last,p,2,new Color(light,light,light+.025f));
                    Line(last+Vector2.up,p+Vector2.up,.55f,new Color(.81f,.78f,.67f));
                    last=p;
                }
                return;
            }
            if(life>=1)return;
            float alpha=Mathf.Min(Mathf.Clamp01(time*17),Mathf.Clamp01((1-life)*4));
            float debris=time-(broken?.25f:0);
            for(int i=0;i<(broken?73:15)&&debris>=0&&debris<1;i++)
            {
                float seed=i*2.4f;
                var point=new Vector2(121*debris*Mathf.Cos(seed),124+debris*(80+112*Mathf.Sin(seed))-271*debris*debris);
                if(point.y>0)Line(point,point+Dir(seed+time*11)*(broken?15:8),broken?2:1,new Color(1,.67f,.18f,1-debris));
            }
            if(broken&&debris>=0)
            {
                for(int i=-1;i<=1;i+=2)
                {
                    Vector2 p=new Vector2(i*debris*75,Mathf.Max(6,82+debris*38-192*debris*debris));
                    Line(p,p+Dir(i*debris*11)*31,5,new Color(.48f,.23f,.09f,alpha));
                }
            }
            for(int i=0;i<count;i++)
            {
                float k=6.283f*i/count+time*7;
                Vector2 p=end+new Vector2(56*Mathf.Cos(k),13+9*Mathf.Sin(k)+4*Mathf.Cos(k));
                if(broken&&time>.38f)
                {
                    if(i>0)continue;
                    p=new Vector2(24*Mathf.Sin(time*4),Mathf.Max(11,194-106*(time-.38f)*(time-.38f)));
                }
                float radius=(10+1.6f*Mathf.Sin(k))*alpha;
                for(int j=0;j<10;j++)
                {
                    int n=m.currentVertCount;
                    m.AddVert(p,new Color(1,1,.67f,alpha),Vector2.zero);
                    for(int h=j;h<=j+1;h++)
                        m.AddVert(p+Dir(h*.628319f+time*3+i)*radius*(h%2==0?1:.46f),new Color(1,.72f,.035f,alpha),Vector2.zero);
                    m.AddTriangle(n,n+2,n+1);
                    Line(p,p+Dir(j*.628f)*radius*1.34f,radius*.28f,new Color(1,.79f,0,.055f*alpha));
                }
                for(int j=0;j<2;j++)
                {
                    var q=p+Dir(k*2)*15;
                    Line(q,q+Dir(j*1.57f)*4,1,new Color(1,1,.72f,alpha));
                }
            }
        }
    }
}
