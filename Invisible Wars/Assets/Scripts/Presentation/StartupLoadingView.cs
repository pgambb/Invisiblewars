using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.UI;

namespace InvisibleWars
{
    // One stage lives first above the loader, then beneath the ordinary campaign menus.
    public sealed class StartupLoadingView : MonoBehaviour
    {
        const float Duration=16f, Width=1672, Height=941;
        const int SeatedWatchman=6;
        const string MotionKey="Threshold.ReducedMotion";
        const string Prompt="PRESS ANY KEY TO BEGIN";
        static readonly string[] History={"FirstGarden","NoahValley","AbrahamBasin","JosephEncampment","MosesExodus","FarShoreDeliverance","WildernessNeboPromise"};
        static readonly string[] Creeds={
            "(For we walk by faith, not by sight:)   2 Corinthians 5:7  ·  KJV",
            "In the beginning God created the heaven and the earth.   Genesis 1:1  ·  KJV"
        };
        static readonly float[] Scales={184,190,238,205,186,207,169};
        static readonly float[] Positions={463,611,759,913,1209,1061,1359};
        static readonly float[] Ground={825,833,845,845,825,833,851};
        readonly RawImage[] heroes=new RawImage[Positions.Length], echoes=new RawImage[Positions.Length], shadows=new RawImage[Positions.Length];
        readonly List<int> historyBag=new();
        readonly List<ResourceRequest> preloads=new();
        // Same order as the campaign's full resource scan. TitleCatalog verifies the
        // index against all available banks without running a project scan at startup.
        public static readonly string[] BankPaths={"Abraham Questions","Bible-wide Fallback Questions",
            "Bible-wide Item Questions","Crossing Reserve Questions","Genesis Prototype Questions",
            "Jacob Questions","Joseph Questions","Moses Questions","Noah Questions","Wilderness Questions"};
        BibleQuestionBank[] banks;
        internal BibleQuestionBank[] TakeBanks()
        {
            var result=banks;
            banks=null;
            return result;
        }
        GameObject overlay;
        RectTransform stage;
        RawImage hall,logo;
        Texture2D shadow;
        Material environment,gold;
        TextMeshProUGUI tagline,prompt,verse,motion;
        TMP_FontAsset typeface;
        ResourceRequest nextVision;
        System.Random random;
        ThresholdAudio sound;
        float age,clock,visionStart,omenStart,cometStart,cometX,cometY,cometSide,menuAge;
        int lastVision=-1,scripture;
        bool ready,inMenu,reduced,failed,entering,forcedStill;
        string stageName="the gate";
        Action enter;
        IDisposable input;
        bool advanceRequested, motionRequested;
        CanvasGroup menuControls;
        public bool Ready=>ready;
        public bool InMenu=>inMenu;
        public bool Blocking=>!inMenu;
        public float Age=>age;
        public bool Reduced=>reduced;
        public float Vision {get;private set;}
        public float Omen {get;private set;}
#if UNITY_EDITOR
        public bool ReviewClock;
#endif
        public static StartupLoadingView Create(Transform owner,TMP_FontAsset font,string motto,bool still,ThresholdAudio.Levels levels)
        {
            var root=new GameObject("Threshold loading",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            root.transform.SetParent(owner,false);
            var canvas=root.GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=32760;
            var scaler=root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(Width,Height);
            scaler.matchWidthOrHeight=1;
            var rect=new GameObject("The first gate",typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(root.transform,false);
            rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;
            rect.offsetMin=rect.offsetMax=Vector2.zero;
            var view=rect.gameObject.AddComponent<StartupLoadingView>();
            view.overlay=root;view.typeface=font;
            view.forcedStill=still;
            view.reduced=still||PlayerPrefs.GetInt(MotionKey,0)!=0;
            view.Build(motto,levels);
            return view;
        }

        public void Bind(PrototypeAudio music)=>sound.Bind(music);
        void Build(string motto,ThresholdAudio.Levels levels)
        {
            random=new System.Random();
#if UNITY_EDITOR
            ReviewClock=UnityEditor.SessionState.GetBool("IW.ThresholdReview",false);
            if(ReviewClock){random=new System.Random(491);reduced=false;}
#endif
            scripture=random.Next(Creeds.Length);
            var block=gameObject.AddComponent<Image>();
            block.color=new Color(.008f,.013f,.036f);
            stage=new GameObject("Fixed perspective",typeof(RectTransform)).GetComponent<RectTransform>();
            stage.SetParent(transform,false);
            stage.sizeDelta=new Vector2(Width,Height);
            hall=Picture("Celestial observatory",836,470.5f,Width,Height);
            hall.enabled=false;
            shadow=new Texture2D(128,32,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            for(int y=0;y<32;y++)for(int x=0;x<128;x++){
                float d=Mathf.Pow((x-64)/29f,2)+Mathf.Pow((y-16)/6.8f,2);
                shadow.SetPixel(x,y,new Color(0,0,.04f,Mathf.Exp(-d)));
            }
            shadow.Apply(false,true);
            for(int i=0;i<heroes.Length;i++)
            {
                float s=Scales[i],feet=Ground[i];
                echoes[i]=Picture("Reflection "+i,Positions[i],feet+.38f*s*.64f,s,s*.64f);
                bool seated=i==SeatedWatchman;
                shadows[i]=Picture("Contact "+i,Positions[i],feet-1,s*(seated?.92f:1.14f),seated?31:40);
                shadows[i].texture=shadow;
                heroes[i]=Picture(seated?"Drubles seated at the pillar":"Watch "+i,Positions[i],feet-.401f*s,s,s);
            }
            logo=Picture("Engraved title",836,104,662,662/3f);
            tagline=Text("Motto",motto,190,25,new Color32(255,233,176,255));
            tagline.fontStyle=FontStyles.Italic;
            prompt=Text("Begin",Prompt,893,30,new Color32(255,221,139,255));
            prompt.fontStyle=FontStyles.Bold;prompt.characterSpacing=5;
            verse=Text("Scripture",Creeds[scripture],892,23,new Color32(249,232,194,255));
            motion=Text("Motion","",927,14,new Color32(172,202,224,255));
            sound=gameObject.AddComponent<ThresholdAudio>();
            sound.Init(levels);
            Schedule();
            // Queue the rising edge, even if a resource finishes between render frames.
            input=InputSystem.onAnyButtonPress.Call(button=>
            {
                if(inMenu||entering||failed)return;
                if(button==Keyboard.current?.f8Key)motionRequested=true;
                else if(button.device is Keyboard or Mouse or Gamepad or Touchscreen)advanceRequested=true;
            });
            Draw();
        }

        void Schedule()
        {
            visionStart=Duration+Between(15,25);
            omenStart=Duration+Between(60,90);
            cometStart=Between(4,9);
            PlanComet();
        }
        float Between(float lo,float hi)=>Mathf.Lerp(lo,hi,(float)random.NextDouble());
        void PlanComet()
        {
            cometSide=random.Next(2)==0?-1:1;
            cometX=cometSide>0?453:1220;
            cometY=Between(49,155);
        }

        RawImage Picture(string name,float x,float y,float w,float h)
        {
            var image=new GameObject(name,typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            image.transform.SetParent(stage,false);image.raycastTarget=false;
            image.rectTransform.sizeDelta=new Vector2(w,h);
            image.rectTransform.anchoredPosition=new Vector2(x-836,470.5f-y);
            return image;
        }
        TextMeshProUGUI Text(string name,string value,float y,float size,Color32 color)
        {
            var text=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            text.transform.SetParent(stage,false);text.raycastTarget=false;
            text.rectTransform.sizeDelta=new Vector2(1150,56);
            text.rectTransform.anchoredPosition=new Vector2(0,470.5f-y);
            text.font=typeface;text.fontSize=size;text.alignment=TextAlignmentOptions.Center;
            text.text=value;text.color=color;
            return text;
        }
        void Fit()
        {
            var size=((RectTransform)transform).rect.size;
            // 4:3 crops just the side bays. Ultrawide keeps the full floor and logo.
            float scale=Mathf.Min(size.y/Height,size.x/1190f);
            stage.localScale=new Vector3(scale,scale,1);
        }

        public IEnumerator LoadArtwork()
        {
            var bg=Resources.LoadAsync<Texture2D>("Threshold/Hall");
            var title=Resources.LoadAsync<Texture2D>("Threshold/Insignia");
            var actors=new ResourceRequest[heroes.Length];
            for(int i=0;i<heroes.Length;i++)actors[i]=Resources.LoadAsync<Texture2D>("Threshold/Watch"+i);
            foreach(string path in BankPaths)
                preloads.Add(Resources.LoadAsync<BibleQuestionBank>(path));
            yield return bg;
            if(!bg.asset)throw new InvalidOperationException("Missing title hall.");
            hall.texture=(Texture2D)bg.asset;
            environment=new Material(Resources.Load<Shader>("Threshold/HallLight"));
            hall.material=environment;hall.enabled=true;
            yield return title;
            if(!title.asset)throw new InvalidOperationException("Missing title insignia.");
            logo.texture=(Texture2D)title.asset;
            gold=new Material(Resources.Load<Shader>("Threshold/Gold"));
            logo.material=gold;
            for(int i=0;i<heroes.Length;i++)
            {
                yield return actors[i];
                if(!actors[i].asset)throw new InvalidOperationException("Missing title hero "+i);
                heroes[i].texture=echoes[i].texture=(Texture2D)actors[i].asset;
            }
            banks=new BibleQuestionBank[BankPaths.Length];
            for(int i=0;i<preloads.Count;i++)
            {
                stageName=BankPaths[i];
                yield return preloads[i];
                banks[i]=preloads[i].asset as BibleQuestionBank;
                if(!banks[i])throw new InvalidOperationException("Could not load "+stageName);
            }
            preloads.Clear();
            Draw();
        }
        public void SetStatus(string text)=>stageName=text;
        public void Failed()
        {
            failed=true;
            prompt.text="Could not load "+stageName+". Check the game files and restart.";
            prompt.characterSpacing=0;prompt.fontSize=23;prompt.alpha=1;
            verse.alpha=motion.alpha=0;
        }
        public void Complete(Action onEnter)
        {
            ready=true;enter=onEnter;
            Draw();
#if UNITY_EDITOR
            // Other automated scene tests begin at the interactive menu.
            if(Application.isBatchMode&&!ReviewClock){age=clock=Duration;menuAge=1;Begin();}
#endif
        }
        void Update()
        {
            if(failed)return;
#if UNITY_EDITOR
            if(ReviewClock)return;
#endif
            if(!inMenu&&!entering)
            {
                if(motionRequested)
                {
                    motionRequested=false;
                    if(!forcedStill)
                    {
                        SetReduced(!reduced);
                        PlayerPrefs.SetInt(MotionKey,reduced?1:0);
                    }
                }
                else if(Pressed())Advance();
            }
            Step(Mathf.Min(Time.unscaledDeltaTime,.1f));
        }
        bool Pressed()
        {
            bool value=advanceRequested;
            advanceRequested=false;
            return value;
        }
        public void SetReduced(bool value)
        {
            reduced=forcedStill||value;
            if(reduced){age=Mathf.Max(Duration,age);Vision=Omen=0;}
            visionStart=age+Between(15,25);omenStart=age+Between(60,90);Draw();
        }
        public void Advance()
        {
            if(failed||entering||inMenu)return;
            if(age<Duration){age=Duration;clock=Duration;Draw();}
            if(ready){entering=true;StartCoroutine(EnterAfterInput());}
        }
        IEnumerator EnterAfterInput(){yield return null;Begin();}
        void Begin()
        {
            input?.Dispose();input=null;
            inMenu=true;entering=false;
            enter?.Invoke();enter=null;
        }
        public void PlaceBehind(GameObject cover,GameObject controls)
        {
            transform.SetParent(cover.transform,false);
            transform.SetAsFirstSibling();
            GetComponent<Image>().raycastTarget=false;
            Destroy(overlay);overlay=null;
            menuControls=controls.AddComponent<CanvasGroup>();
            Draw();
        }
        void QueueVision()
        {
            if(historyBag.Count==0)for(int i=0;i<History.Length;i++)historyBag.Add(i);
            int pick=random.Next(historyBag.Count);
            if(historyBag[pick]==lastVision&&historyBag.Count>1)pick=(pick+1)%historyBag.Count;
            lastVision=historyBag[pick];historyBag.RemoveAt(pick);
            nextVision=Resources.LoadAsync<Texture2D>("Story/"+History[lastVision]);
        }
        public void Step(float dt)
        {
            age+=dt;
            if(inMenu)menuAge+=dt;
            if(reduced){age=Mathf.Max(age,Duration);Vision=Omen=0;}
            else
            {
                clock+=dt;
                if(age>=cometStart+1.5f){cometStart=age+Between(7,16);PlanComet();}
                if(!inMenu)
                {
                    if(age>=visionStart-6&&nextVision==null)QueueVision();
                    if(age>=visionStart&&nextVision?.isDone==true)
                    {
                        if(nextVision.asset)environment.SetTexture("_Vision",(Texture2D)nextVision.asset);
                        float v=age-visionStart;
                        Vision=nextVision.asset?Ease(v)*Ease(5-v):0;
                        if(v>=5)
                        {
                            nextVision=null;
                            visionStart+=Between(15,25);
                            if(Mathf.Abs(visionStart-omenStart)<6)visionStart=omenStart+6;
                        }
                    }
                    float u=age-omenStart;
                    Omen=Ease(u*.95f)*Ease((4.6f-u)*.95f);
                    if(u>=4.6f)omenStart=age+Between(60,90);
                }
                else {Vision=Mathf.MoveTowards(Vision,0,dt*2);Omen=Mathf.MoveTowards(Omen,0,dt*2);}
            }
            Draw();
        }
        static float Ease(float x)=>Mathf.SmoothStep(0,1,Mathf.Clamp01(x));

        static int WatchmanRestFrame(float time)
        {
            const float breath=1.8f, wait=7.2f, glance=2.5f;
            float elapsed=Mathf.Repeat(Mathf.Max(0,time-10),wait+glance+breath);
            if(elapsed>=wait&&elapsed<wait+glance)
                return 12+Mathf.Min(19,Mathf.FloorToInt((elapsed-wait)*8));
            if(elapsed>=wait+glance)elapsed-=wait+glance;
            return Mathf.Min(11,Mathf.FloorToInt(Mathf.Repeat(elapsed,breath)*12/breath));
        }
        void Draw()
        {
            if(!stage)return;
            Fit();
            float a=reduced?Duration:age;
            float t=reduced?18:clock;
            float brand=Ease((a-12)*.65f);
            float menu=inMenu?(reduced?1:Ease(menuAge*2.25f)):0;
            if(menuControls)menuControls.alpha=menu;
            if(environment)
            {
                environment.SetFloat("_Age",a);environment.SetFloat("_Clock",t);
                environment.SetFloat("_Omen",Omen);environment.SetFloat("_Sight",Vision);
                environment.SetFloat("_Menu",menu);environment.SetFloat("_Brand",brand);environment.SetFloat("_Still",reduced?1:0);
                float progress=ready?2:-1;
                if(preloads.Count>0)
                {
                    float total=0;
                    foreach(var job in preloads)total+=job.progress;
                    if(total>0&&total<preloads.Count)progress=total/preloads.Count;
                }
                environment.SetFloat("_Progress",progress);
                float elapsed=age-cometStart;
                environment.SetVector("_Comet",new Vector4(cometX-cometSide*elapsed*326,cometY+elapsed*174,cometSide,
                    reduced?0:Ease(6*elapsed)*Ease((1.35f-elapsed)*3)));
            }
            for(int i=0;i<heroes.Length;i++)
            {
                int rows=i==SeatedWatchman?4:i==2||i==3?8:6;
                float cycle=Mathf.Repeat(t/(4.4f+.41f*i)+i*.213f,1)*48;
                if(rows==8&&!reduced&&!inMenu)
                {
                    // Rest at the shared contact pose before the hand reaches the hilt.
                    float quiet=Ease((age-omenStart+1.35f)/1.35f)*Ease((omenStart+5.95f-age)/1.35f);
                    float anchor=age<omenStart?omenStart:omenStart+4.6f;
                    float unwrapped=(t/(4.4f+.41f*i)+i*.213f);
                    float destination=Mathf.Round(unwrapped+(anchor-age)/(4.4f+.41f*i));
                    cycle=Mathf.Repeat(Mathf.Lerp(unwrapped,destination,quiet),1)*48;
                }
                int frame=reduced?0:i==SeatedWatchman?WatchmanRestFrame(t):Mathf.Min(47,Mathf.FloorToInt(cycle));
                if(!reduced&&rows==8&&Omen>.01f)
                    frame=48+Mathf.RoundToInt(7.5f*Omen);
                float u=(frame%8)/8f,v=1-(frame/8+1)/(float)rows;
                var uv=new Rect(u,v,.125f,1f/rows);
                heroes[i].uvRect=uv;
                echoes[i].uvRect=new Rect(u,v+1f/rows,.125f,-1f/rows);
                float reveal=heroes[i].texture?Ease((a-10-.08f*(Mathf.Abs(Positions[i]-836f)/150f))*.64f):0;
                var tint=Color.Lerp(new Color(.94f,.97f,1f),new Color(.76f,.53f,.94f),Omen);
                tint.a=reveal;heroes[i].color=tint;
                echoes[i].color=new Color(.32f,.53f,.8f,.32f*reveal);
                shadows[i].color=new Color(1,1,1,.96f*reveal);
            }
            if(gold)gold.SetFloat("_Sweep",reduced?-1:Mathf.Repeat(t-13.2f,12f)*.82f-.22f);
            logo.color=new Color(1,1,1,logo.texture?brand:0);
            logo.rectTransform.localScale=Vector3.one*(1-.18f*menu);
            logo.rectTransform.anchoredPosition=new Vector2(0,366.5f+menu*18);
            tagline.alpha=(1-menu)*Ease((a-14)*.7f);
            prompt.alpha=!inMenu&&ready?Ease((a-2)*1.15f)*(reduced?1:.88f+.12f*Mathf.Sin(t*2.2f)):0;
            verse.alpha=ready?0:Ease((a-2)*1.4f);
            motion.text=reduced?"Reduced motion    ·    F8":"F8    ·    Reduce motion";
            motion.alpha=!inMenu&&a>=Duration&&!forcedStill ? .8f : 0;
            sound.Tick(a,Omen,Vision,menu);
        }
        void OnDisable()
        {
            if(inMenu)Destroy(gameObject);
        }
        void OnDestroy()
        {
            input?.Dispose();input=null;
            if(environment)Destroy(environment);
            if(gold)Destroy(gold);
            if(shadow)Destroy(shadow);
            if(overlay)Destroy(overlay);
        }
    }
}
