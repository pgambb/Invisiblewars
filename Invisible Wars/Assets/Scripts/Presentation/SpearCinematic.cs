using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
namespace InvisibleWars
{
    // Presentation only. Rules resolve exactly once before this controller receives its impact callback.
    internal sealed class SpearCinematic : MonoBehaviour
    {
        internal Func<bool> Paused, Valid, Finished;
        internal bool Reduced, Busy;
        internal string AudioPhase="created";
        internal PrototypeAudio Audio;
        SpearHeroGesture gesture;
        RectTransform field;
        RawImage spear;
        AudioSource hum;bool humPaused;
        SpearWeather weather, energy;
        float clock;
        Vector2 home, aim;
        internal bool Charged { get; private set; }
        internal static SpearCinematic Create(RectTransform field, RawImage hero, PrototypeAudio audio, Func<bool> paused, Func<bool> valid, bool reduced, string heroPrefix)
        {
            var go=new GameObject("Heaven's Judgment",typeof(RectTransform),typeof(SpearCinematic));
            var c=go.GetComponent<SpearCinematic>();c.field=field;c.Audio=audio;c.Paused=paused;c.Valid=valid;c.Reduced=reduced;
            go.transform.SetParent(field,false);RpgUi.Place((RectTransform)go.transform,0,0,1,1);
            c.weather=c.Layer("Layered storm",field);c.weather.transform.SetAsFirstSibling();
            c.energy=c.Layer("Spear energy",(RectTransform)go.transform);c.energy.Foreground=true;
            var s=new GameObject("Roman spear",typeof(RectTransform),typeof(CanvasRenderer),typeof(RawImage));s.transform.SetParent(go.transform,false);
            c.spear=s.GetComponent<RawImage>();c.spear.raycastTarget=false;c.spear.texture=Resources.Load<Texture2D>("PrototypeArt/LegendaryProps/SpearOfJesus");
            c.gesture=new SpearHeroGesture(hero,heroPrefix,reduced);
            c.home=c.Point(hero.rectTransform)+new Vector2(0,.23f);c.home.y=Mathf.Min(.88f,c.home.y);c.Place(c.home,0,0);
            return c;
        }
        SpearWeather Layer(string name,RectTransform parent){
            var g=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(SpearWeather));g.transform.SetParent(parent,false);
            var v=g.GetComponent<SpearWeather>();RpgUi.Place(v.rectTransform,0,0,1,1);v.raycastTarget=false;return v;
        }
        Vector2 Point(RectTransform r){var p=field.InverseTransformPoint(r.TransformPoint(r.rect.center));var box=field.rect;return new Vector2((p.x-box.xMin)/box.width,(p.y-box.yMin)/box.height);}
        void Place(Vector2 p,float angle,float opacity){
            float h=.24f*field.rect.width/Mathf.Max(1,field.rect.height)/1.5f;
            RpgUi.Place(spear.rectTransform,p.x-.12f,p.y-h/2,p.x+.12f,p.y+h/2);spear.rectTransform.localRotation=Quaternion.Euler(0,0,angle);
            spear.color=new Color(1,1,1,opacity);energy.Spear=p;
        }
        void Update(){
            if(!Busy&&Finished?.Invoke()==true){Destroy(gameObject);return;}
            if(Valid!=null&&!Valid()){Destroy(gameObject);return;}
            bool paused=Paused?.Invoke()==true||Time.timeScale==0;
            if(hum&&paused!=humPaused){if(paused)hum.Pause();else hum.UnPause();humPaused=paused;}
            if(paused)return;
            clock+=Time.deltaTime;weather.Clock=energy.Clock=clock;
            if(Charged&&!Busy){Place(home+Vector2.up*(Reduced?0:.004f*Mathf.Sin(clock*1.6f)),0,1);energy.Glow=.45f;}
            weather.SetVerticesDirty();energy.SetVerticesDirty();
        }
        internal IEnumerator Summon(){
            AudioPhase="summon";Busy=true;Audio.PlayLegendary("SpearSummon");int strike=-1;
            for(float t=0;t<3;t+=Time.deltaTime){
                if(Paused?.Invoke()==true||Time.timeScale==0){yield return null;t-=Time.deltaTime;continue;}
                gesture.Apply(false,t/3f);
                float darkness=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.65f,1.8f,t));weather.Strength=darkness;
                Audio.SetCinematicMusicGain(Mathf.Lerp(1,.18f,darkness));
                Place(home,Reduced?0:Mathf.Sin(t*3)*2,Mathf.Clamp01(t/.8f));energy.Glow=Mathf.Clamp01(t/3);
                int hit=t<1.8f?-1:Mathf.Min(2,(int)((t-1.8f)/.4f));
                if(hit!=strike){strike=hit;AudioPhase="lightning-"+(hit+1);Audio.PlayLegendary("SpearLightning");}
                energy.Bolt=hit;energy.BoltAlpha=hit<0?0:Reduced?.18f:Mathf.Clamp01(1-(t-1.8f-hit*.4f)/.27f);energy.Reduced=Reduced;
                yield return null;
            }
            gesture.Restore();
            AudioPhase="charged";energy.BoltAlpha=0;Charged=true;Busy=false;hum=gameObject.AddComponent<AudioSource>();hum.playOnAwake=false;hum.loop=true;hum.spatialBlend=0;hum.volume=.12f;
            hum.clip=Resources.Load<AudioClip>("PrototypeAudio/SpearHum");hum.Play();
        }
        internal IEnumerator Release(RawImage target,bool success,Action impact,Action<float> react=null){
            AudioPhase=success?"aim":"dissipate";Busy=true;Charged=false;if(hum)hum.Stop();aim=Point(target.rectTransform);energy.Target=aim;
            Vector2 direction=(aim-home).normalized;
            float angle=Mathf.Atan2(direction.y*field.rect.height,direction.x*field.rect.width)*Mathf.Rad2Deg;
            bool applied=false,heard=false;Vector3 fieldHome=field.localPosition;
            if(!success)Audio.PlayLegendary("SpearDissipate");
            try{
                for(float t=0;t<1.8f;t+=Time.deltaTime){
                    if(Paused?.Invoke()==true||Time.timeScale==0){yield return null;t-=Time.deltaTime;continue;}
                    if(success)gesture.Apply(true,t/.9f);
                    float flight=Mathf.InverseLerp(.35f,.75f,t);
                    // At .55 seconds the projectile crosses the target; it continues offscreen.
                    Vector2 end=aim+(aim-home)*2.8f;
                    float travel=flight<.5f?flight*2/3.8f:1/3.8f+(flight-.5f)*2*(1-1/3.8f);
                    Vector2 p=success?Vector2.Lerp(home,end,travel):home;
                    Place(p,success?Mathf.Lerp(0,angle,Mathf.Clamp01(t/.35f)):0,success?(t<.75f?1:0):1-Mathf.Clamp01(t/.7f));
                    energy.Trail=success&&t>=.35f&&t<.8f?1:0;energy.Origin=home;
                    if(!Reduced&&success)field.localPosition=fieldHome+Vector3.right*(t>=.55f&&t<.70f?Mathf.Sin((t-.55f)*85)*3*(1-(t-.55f)/.15f):0);
                    energy.Impact=success?Mathf.Clamp01(1-(t-.55f)/.55f)*(t>=.55f?1:0):0;
                    energy.Glow=1-Mathf.Clamp01((t-.55f)/.8f);weather.Strength=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.75f,1.8f,t));
                    weather.Restore=success?1-weather.Strength:0;
                    Audio.SetCinematicMusicGain(t<.35f?0:Mathf.Lerp(.18f,1,1-weather.Strength));
                    if(!heard&&success&&t>=.35f){heard=true;AudioPhase="launch";Audio.PlayLegendary("SpearLaunch");}
                    if(!applied&&t>=.55f){applied=true;AudioPhase=success?"aftermath":"dissipate";impact?.Invoke();}
                    react?.Invoke(success?Mathf.Clamp01((t-.55f)/.65f):1);
                    yield return null;
                }
            }finally{gesture.Restore();if(field)field.localPosition=fieldHome;Audio.SetCinematicMusicGain(1);Destroy(gameObject);}
        }
        void OnDestroy(){gesture?.Restore();if(weather)Destroy(weather.gameObject);if(Audio)Audio.SetCinematicMusicGain(1);}
    }
    internal sealed class SpearWeather : MaskableGraphic
    {
        internal bool Foreground,Reduced;
        internal float Clock,Strength,Restore,Glow,BoltAlpha,Trail,Impact;
        internal int Bolt=-1;
        internal Vector2 Spear,Origin,Target;
        Vector2 P(Vector2 p)=>new(rectTransform.rect.xMin+p.x*rectTransform.rect.width,rectTransform.rect.yMin+p.y*rectTransform.rect.height);
        void Tri(VertexHelper v,Vector2 a,Vector2 b,Vector2 c,Color color){int n=v.currentVertCount;v.AddVert(P(a),color,Vector2.zero);v.AddVert(P(b),color,Vector2.zero);v.AddVert(P(c),color,Vector2.zero);v.AddTriangle(n,n+1,n+2);}
        void Line(VertexHelper v,Vector2 a,Vector2 b,float width,Color color){Vector2 d=(b-a).normalized;Vector2 n=new(-d.y*width*.56f,d.x*width);Tri(v,a+n,b+n,b-n,color);Tri(v,a+n,b-n,a-n,color);}
        void Cloud(VertexHelper v,Vector2 center,float x,float y,Color color){
            int n=v.currentVertCount;v.AddVert(P(center),color,Vector2.zero);
            for(int i=0;i<=28;i++){float a=i*Mathf.PI*2/28;v.AddVert(P(center+new Vector2(Mathf.Cos(a)*x,Mathf.Sin(a)*y)),new Color(color.r,color.g,color.b,0),Vector2.zero);if(i>0)v.AddTriangle(n,n+i,n+i+1);}
        }
        protected override void OnPopulateMesh(VertexHelper v){
            v.Clear();
            if(!Foreground){
                for(int row=0;row<3;row++)for(int i=0;i<9;i++){
                    float x=Mathf.Repeat(i*.17f+Clock*(Reduced?0:.008f)*(row%2==0?1:-1)+row*.08f,1.4f)-.2f;
                    Cloud(v,new Vector2(x,.98f-row*.13f),.24f,.22f,new Color(.025f+row*.018f,.035f,.09f+row*.025f,Strength*.92f));
                }
                for(int i=0;i<7;i++)Cloud(v,new Vector2(i*.19f,.38f),.28f,.45f,new Color(.05f,.06f,.19f,Strength*.22f));
                if(Restore>0)for(int i=0;i<5;i++)Tri(v,new Vector2(.3f+i*.12f,1),new Vector2(.08f+i*.16f,0),new Vector2(.18f+i*.16f,0),new Color(1,.85f,.5f,Mathf.Sin(Restore*Mathf.PI)*.10f));
                return;
            }
            Cloud(v,Spear,.18f,.04f,new Color(1,.77f,.25f,Glow*.4f));
            for(int i=0;i<16;i++){
                float x=Mathf.Sin(i*3.2f+Clock)*.16f;float y=Mathf.Repeat(i*.073f+Clock*.055f,.18f)-.09f;
                Cloud(v,Spear+new Vector2(x,y),.002f,.0035f,new Color(1,.86f,.4f,Glow*.65f));
            }
            if(BoltAlpha>0&&Bolt>=0){
                Vector2 prev=new(Mathf.Clamp01(Spear.x-.24f+Bolt*.16f),1.1f);
                for(int i=1;i<=12;i++){
                    float u=i/12f;Vector2 next=Vector2.Lerp(new Vector2(Mathf.Clamp01(Spear.x-.24f+Bolt*.16f),1.1f),Spear,u);
                    if(i<12)next.x+=Mathf.Sin(i*31.7f+Bolt*12.3f)*.037f;
                    Line(v,prev,next,.004f,new Color(1,.83f,.45f,BoltAlpha));Line(v,prev,next,.0014f,new Color(1,1,1,BoltAlpha));
                    if(i%3==0&&i<12)Line(v,next,next+new Vector2(.06f*(i%2==0?1:-1),-.05f),.001f,new Color(.8f,.85f,1,BoltAlpha*.6f));prev=next;
                }
                if(Bolt==2)Line(v,Spear+new Vector2(-.07f,.12f),Spear+new Vector2(.07f,.12f),.002f,new Color(1,.9f,.65f,BoltAlpha*.35f));
            }
            if(Trail>0){Line(v,Origin,Spear,.009f,new Color(1,.65f,.1f,.45f));Line(v,Origin,Spear,.002f,new Color(1,1,.9f,.95f));}
            if(Impact>0){
                float expand=1-Impact;
                for(int i=0;i<18;i++){
                    float a=i*Mathf.PI*2/18,b=(i+1)*Mathf.PI*2/18;
                    Vector2 d=new(Mathf.Cos(a)*.055f,Mathf.Sin(a)*.095f);
                    Vector2 e=new(Mathf.Cos(b)*.055f,Mathf.Sin(b)*.095f);
                    Line(v,Target+d*(1+expand),Target+e*(1+expand),.0015f,new Color(1,.85f,.5f,Impact));
                    if(i%2==0)Tri(v,Target+d*(1+expand*2),Target+(d+e)*.7f*(1+expand*2),Target+e*(1+expand*2),new Color(.75f,.9f,1,Impact*.5f));
                }
            }
        }
    }
}
