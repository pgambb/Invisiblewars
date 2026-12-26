using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace InvisibleWars
{
    internal sealed class WildernessView : MonoBehaviour
    {
        private Transform[] route;
        private TMP_FontAsset font;
        private readonly Dictionary<string,Sprite> sprites=new();
        private readonly SpriteRenderer[] people=new SpriteRenderer[7];
        private readonly Sprite[][] strides=new Sprite[7][];
        private readonly TMP_Text[] badges=new TMP_Text[7];
        private readonly string[] signs={"STAFF","I  TABLET","II  SPRING","III  SERPENT","IV  GRAPES","SANDAL","SHIELD"};
        private readonly SpriteRenderer[] pickups=new SpriteRenderer[4], snakes=new SpriteRenderer[2];
        private DivinePillars summit;
        private readonly int[] pickupNodes=new int[4],snakeNodes=new int[2];
        private SpriteRenderer calf,escort,exit;
        private Sprite[] calfFrames,escortFrames;
        private Sprite mist;
        internal Vector3[] AscendingTrail { get; private set; }
        private LineRenderer ascent;
        private SpriteRenderer gateStones;
        private readonly SpriteRenderer[] travelers=new SpriteRenderer[3];
        private readonly Sprite[][] travelerSteps=new Sprite[3][];
        private readonly SpriteRenderer[] gatherers = new SpriteRenderer[2], bundles = new SpriteRenderer[2];
        private Vector3 camp;
        private float gathering;
        private Vector3 gateRest;
        private bool gateOpened;
        private float gateProgress;
        private bool rescuing;
        private Texture2D mistTexture;
        private float clock;
        private readonly System.Random storm = new System.Random();
        private float nextStrike=6f, strikeAt=-20f;
        private bool thunderPending;
        private LineRenderer bolt;
        private Material boltMaterial;
        private AudioSource thunder;
        private AudioClip rumble;
        internal void Initialize(Transform[] spaces,WildernessRace race,TMP_FontAsset boardFont)
        {
            network=GetComponentInParent<AdventureRoads>();
            route=spaces;font=boardFont;
            mistTexture=new Texture2D(48,32,TextureFormat.RGBA32,false);
            var pixels=new Color[48*32];
            for(int y=0;y<32;y++)for(int x=0;x<48;x++){
                float dx=(x-23.5f)/24f,dy=(y-15.5f)/16f;
                pixels[y*48+x]=new Color(1,1,1,Mathf.Pow(Mathf.Clamp01(1-dx*dx-dy*dy),1.7f));}
            mistTexture.SetPixels(pixels);mistTexture.Apply();
            mist=Sprite.Create(mistTexture,new Rect(0,0,48,32),Vector2.one*.5f,48);
            string[] clips={"WildCarry","WildRunner1Walk","WildRunner2Walk","WildRunner3Walk","WildRunner4Walk","WildRunner5Walk","WildRunner6Walk"};
            for(int i=0;i<7;i++)
            {
                strides[i]=Frames(clips[i]);
                people[i]=Make(signs[i],strides[i][0],i==0?1.72f:1.14f,7);
                people[i].gameObject.AddComponent<AdventureDepthSort>();
                badges[i]=Label(signs[i],people[i].transform,.57f,1.55f);
            }
            calfFrames=Frames("WildCalf");escortFrames=Frames("WildEscort");
            calf=Make("Molten calf",calfFrames[0],1.32f,7);
            escort=Make("Moses",escortFrames[0],1.28f,8);
            calf.gameObject.AddComponent<AdventureDepthSort>();
            escort.gameObject.AddComponent<AdventureDepthSort>();
            string[] props={"WildTablets","WildSpring","WildPole","WildVine"};
            string[] names={"Broken Tablets","Struck Rock","Bronze Serpent","Eshcol"};
            for(int i=0;i<4;i++)
            {
                var prop=Make(names[i],Art(props[i]),2.05f,3);
                // Reserve the landing disc and the space above it for the arriving party.
                prop.transform.position=i switch {
                    0=>route[2].position+new Vector3(0,1.87f),
                    1=>route[10].position+new Vector3(1.52f,-.72f),
                    2=>route[22].position+new Vector3(0,-1.88f),
                    _=>route[32].position+new Vector3(-1.93f,.48f)
                };
                Label(names[i],prop.transform,.51f,1.38f);
            }
            for(int i=0;i<2;i++)snakes[i]=Make("Adder",Art("WildAdder"),.72f,5);
            for(int i=0;i<4;i++){
                pickups[i]=Make(i<2?"Fresh water":"Grapes",i<2?mist:Art("WildGrapes"),.70f,4);
                if(i<2)pickups[i].color=new Color(.26f,.98f,1,.95f);}
            exit=Make("Nebo gate",mist,2.7f,3);exit.color=new Color(1,.83f,.37f,.63f);
            exit.transform.position=route[WildernessRace.Nebo].position;Label("Mount Nebo",exit.transform,.52f,1.1f);
            var presence=new GameObject("Fire and cloud over Mount Sinai");
            presence.transform.SetParent(transform,false);
            summit=presence.AddComponent<DivinePillars>();
            summit.BuildSummit(new Vector3(0,-.94f,0));
            thunder=gameObject.AddComponent<AudioSource>();thunder.playOnAwake=false;
            var boltObject=new GameObject("Sinai lightning");
            boltObject.transform.SetParent(transform,false);
            bolt=boltObject.AddComponent<LineRenderer>();
            boltMaterial=new Material(Shader.Find("Sprites/Default"));
            bolt.sharedMaterial=boltMaterial;
            bolt.sortingOrder=3;
            bolt.startWidth=.068f;
            bolt.endWidth=.014f;
            bolt.startColor=new Color(.83f,.89f,1);
            bolt.endColor=Color.white;
            bolt.positionCount=6;
            bolt.enabled=false;
            AscendingTrail=new[]{route[10].position+new Vector3(.55f,.48f),new Vector3(13.75f,3.85f),
                new Vector3(12.8f,4.75f),new Vector3(11f,4.96f),new Vector3(11.5f,5.82f),
                new Vector3(10.1f,6.36f),route[44].position,route[WildernessRace.Nebo].position};
            var trail=new GameObject("Struck Rock trail to Nebo");trail.transform.SetParent(transform,false);
            ascent=trail.AddComponent<LineRenderer>();ascent.sharedMaterial=boltMaterial;ascent.sortingOrder=1;
            ascent.numCornerVertices=3;ascent.startWidth=ascent.endWidth=.13f;
            ascent.positionCount=AscendingTrail.Length+1;ascent.SetPosition(0,route[10].position);
            for(int i=0;i<AscendingTrail.Length;i++)ascent.SetPosition(i+1,AscendingTrail[i]);
            gateStones=Make("Fallen stones",Art("WildGateStones"),.73f,5);
            gateRest=AscendingTrail[0];gateStones.transform.position=gateRest;
            for(int i=0;i<3;i++){
                travelerSteps[i]=Frames("WildTravel"+i);
                travelers[i]=Make("Travelers "+i,travelerSteps[i][0],1.32f,3);
            }
            camp = Vector3.Lerp(route[40].position, route[4].position, .22f) + Vector3.down * 1.30f;
            var ground = Make("Trampled camp ground", mist, 1, 2);
            ground.transform.position = camp + Vector3.down * .24f;
            ground.transform.localScale = new Vector3(3.25f,.95f,1);
            ground.color = new Color(.34f,.21f,.12f,.68f);
            for (int i = 0; i < gatherers.Length; i++)
            {
                gatherers[i] = Make("Israelite gathering belongings", travelerSteps[i][0], 1.18f, 4);
                bundles[i] = Make("Rolled blanket", mist, .52f, 5);
                bundles[i].color = i == 0 ? new Color(.66f,.32f,.16f) : new Color(.33f,.58f,.62f);
                for (int tie = -1; tie <= 1; tie += 2)
                {
                    var cord = Make("Blanket binding", mist, 1, 6);
                    cord.transform.SetParent(bundles[i].transform, false);
                    cord.transform.localPosition = Vector3.right * (.20f * tie);
                    cord.transform.localScale = new Vector3(.09f, .88f, 1);
                    cord.color = new Color(.95f,.77f,.43f);
                }
            }
            PoseCamp(true);
            var noise=new System.Random(27);var samples=new float[44100];float wave=0;
            for(int i=0;i<samples.Length;i++){wave=.96f*wave+.04f*((float)noise.NextDouble()*2-1);
                float t=i/11025f;
                float envelope=Mathf.Min(t*22f,1f)*Mathf.Exp(-.9f*t)*Mathf.Clamp01(4f-t);
                samples[i]=envelope*(wave*1.7f+.29f*Mathf.Sin(t*310f+5f*Mathf.Sin(t*3f))+.15f*Mathf.Sin(t*545f));}
            rumble=AudioClip.Create("Sinai thunder",samples.Length,1,11025,false);rumble.SetData(samples,0);
        }
        private Sprite Art(string key)
        {
            if(sprites.TryGetValue(key,out var existing))return existing;
            var tex=Resources.Load<Texture2D>("PrototypeArt/"+key);
            if(tex==null)throw new System.InvalidOperationException("Missing wilderness art: "+key);
            return sprites[key]=Sprite.Create(tex,new Rect(0,0,tex.width,tex.height),Vector2.one*.5f,tex.width);
        }
        private Sprite[] Frames(string prefix)
        {
            var result=new Sprite[6];
            for(int i=0;i<6;i++)result[i]=Art(prefix+"_"+i.ToString("00"));
            return result;
        }
        private SpriteRenderer Make(string name,Sprite sprite,float size,int order)
        {
            var go=new GameObject(name);go.transform.SetParent(transform,false);go.transform.localScale=Vector3.one*size;
            var sr=go.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sortingOrder=order;return sr;
        }
        private TMP_Text Label(string text,Transform parent,float height,float size)
        {
            var go=new GameObject(text+" sign");go.transform.SetParent(parent,false);
            var label=go.AddComponent<TextMeshPro>();label.font=font;label.text=text;label.fontSize=size;
            label.alignment=TextAlignmentOptions.Center;label.textWrappingMode=TextWrappingModes.NoWrap;
            label.rectTransform.sizeDelta=new Vector2(2.5f,.36f);go.transform.localPosition=Vector3.up*height;
            label.sortingOrder=10;label.color=new Color(1,.92f,.67f);label.outlineWidth=.28f;return label;
        }
        internal bool IsSnake(int pos)=>System.Array.IndexOf(snakeNodes,pos)>=0;
        internal bool IsRecovery(int pos)=>System.Array.IndexOf(pickupNodes,pos)>=0;
        internal void Refresh(WildernessRace state,Vector3 hero,bool reduced)
        {
            rescuing=false;
            int n=state.turns;
            for(int i=0;i<2;i++){
                snakeNodes[i]=i==0?20+n%4:(n%2==0?42:24);
                snakes[i].transform.position=route[snakeNodes[i]].position;}
            pickupNodes[0]=10+n%4;pickupNodes[1]=n%2==0?41:14;
            pickupNodes[2]=30+(n+1)%4;pickupNodes[3]=n%2==0?34:43;
            for(int i=0;i<4;i++)pickups[i].transform.position=route[pickupNodes[i]].position;
            exit.gameObject.SetActive(state.ExitOpen);
            gateOpened=state.ExitOpen;
            ascent.startColor=ascent.endColor=gateOpened?new Color(1,.79f,.39f):new Color(.51f,.41f,.31f,.82f);
            Pose(state,state.runners,WildernessRace.CalfPath[state.calf],1,reduced,hero);
        }
        AdventureRoads network;
        internal const int PursuitSight=4;
        internal void Pose(WildernessRace s,int[] from,int oldCalf,float t,bool reduced,Vector3 hero)
        {
            int frame=reduced?0:Mathf.FloorToInt(Time.unscaledTime*12)%6;
            for(int i=0;i<7;i++)
            {
                int dest=s.runners[i];int d=WildernessRace.Distance(s.hero,dest);
                bool seen=dest>=0 && d<=PursuitSight;
                people[i].gameObject.SetActive(seen);
                if(dest<0)continue;
                Vector3 a=route[from[i]<0?dest:from[i]].position,b=route[dest].position;
                Vector3 pos=network?network.Between(a,b,t):Vector3.Lerp(a,b,t);
                people[i].transform.position=pos+Vector3.up*.20f;
                if(a.x!=b.x)people[i].flipX=b.x>a.x;
                people[i].sprite=strides[i][a!=b?frame:0];
                badges[i].text=signs[i]+(dest>=40?"  >":"");
            }
            calf.transform.position=network?network.At((BoardSpace)oldCalf,(BoardSpace)WildernessRace.CalfPath[s.calf],t):Vector3.Lerp(route[oldCalf].position,route[WildernessRace.CalfPath[s.calf]].position,t);
            calf.sprite=calfFrames[frame];escort.gameObject.SetActive(s.moses);
            escort.transform.position=hero+new Vector3(-.48f,.24f);escort.sprite=escortFrames[frame];
        }
        internal IEnumerator LowerMoses(Vector3 hero,bool reduced)
        {
            rescuing=true;
            var start=hero+Vector3.up*.92f;
            var ledge=hero+new Vector3(.75f,.36f);
            escort.gameObject.SetActive(true);
            people[0].sprite=Art("WildCaptors");
            for(float t=0;t<1;t+=Time.deltaTime/(reduced?.15f:.70f)){
                escort.transform.position=Vector3.Lerp(start,ledge,Mathf.SmoothStep(0,1,t));
                yield return null;
            }
            escort.transform.position=ledge;
        }
        internal IEnumerator Rescue(Vector3 hero,bool reduced)
        {
            for(float t=0;t<1;t+=Time.deltaTime/(reduced?.22f:.75f)){
                people[0].transform.position=hero+Vector3.up*(.30f-.22f*t);
                people[0].color=new Color(1,1,1,1-t);
                escort.gameObject.SetActive(true);escort.transform.position=hero+new Vector3(-.48f,.24f+.48f*(1-t));
                yield return null;
            }
        }
        private void PoseCamp(bool reduced)
        {
            float alarm = 1 - Mathf.InverseLerp(1.4f, 4.8f, Vector2.Distance(calf.transform.position, camp));
            gathering = reduced ? (alarm > .4f ? 1 : 0) : Mathf.MoveTowards(gathering, alarm > .4f ? 1 : 0, Time.deltaTime * .92f);
            for (int i = 0; i < gatherers.Length; i++)
            {
                float side = i == 0 ? -1 : 1;
                Vector3 home = camp + new Vector3(side * .60f, .12f * i);
                Vector3 loose = home + new Vector3(side * .40f, -.18f);
                float reach = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0, .42f, gathering));
                float retreat = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.55f, 1, gathering));
                Vector3 person = Vector3.Lerp(Vector3.Lerp(home,loose,reach), home + Vector3.up*.17f, retreat);
                gatherers[i].transform.position = person;
                gatherers[i].flipX = alarm > .5f ? calf.transform.position.x > person.x : side > 0;
                gatherers[i].sprite = travelerSteps[i][reduced || gathering <= 0 || gathering >= 1 ? 0 : (int)(clock * 6) % 6];
                gatherers[i].transform.localRotation = Quaternion.Euler(0,0, reduced ? 0 : -side * reach * (1-retreat) * 18);
                bundles[i].transform.position = Vector3.Lerp(loose + Vector3.down * .18f,
                    person + new Vector3(side * .22f,-.10f), Mathf.InverseLerp(.42f,.55f,gathering));
            }
        }

        internal void Ambience(bool reduced,Vector3 hero,float volume)
        {
            PoseCamp(reduced);
            thunder.volume=volume;
            clock+=Time.deltaTime;
            if(clock>=nextStrike)
            {
                strikeAt=clock;
                nextStrike=clock+storm.Next(18,36);
                thunderPending=true;
                float x=storm.Next(2)==0?-1.75f:1.29f;
                for(int i=0;i<6;i++)
                {
                    float kink=i==0 ? 0 : (float)storm.NextDouble()*.45f-.225f;
                    bolt.SetPosition(i,new Vector3(x+kink+i*.08f,3.05f-i*.62f,0));
                }
            }
            float age=clock-strikeAt;
            bool flash=!reduced && age<.24f;
            bolt.enabled=flash;
            if(thunderPending && age>=1.1f)
            {
                thunderPending=false;
                thunder.PlayOneShot(rumble,.72f);
            }
            summit.Tick(true,false,reduced,volume);
            gateProgress=Mathf.MoveTowards(gateProgress,gateOpened?1:0,reduced?1:Time.deltaTime*1.6f);
            gateStones.transform.position=gateRest+new Vector3(.5f,-.3f)*gateProgress;
            gateStones.color=new Color(1,1,1,1-gateProgress);
            for(int i=0;i<3;i++){
                float angle=(i*2.1f+.8f)+(reduced?0:.33f*Mathf.Sin(clock*.13f+i));
                travelers[i].transform.position=new Vector3(9.15f*Mathf.Sin(angle),4.65f*Mathf.Cos(angle));
                if(!reduced)travelers[i].flipX=Mathf.Cos(angle)*Mathf.Cos(clock*.13f+i)>0;
                travelers[i].sprite=travelerSteps[i][reduced?0:(int)(clock*7+i)%6];
            }
            if(!rescuing && escort.gameObject.activeSelf)escort.transform.position=hero+new Vector3(-.48f,.24f);
        }
        private void OnDestroy()
        {
            foreach(var s in sprites.Values)Destroy(s);Destroy(mist);Destroy(mistTexture);Destroy(rumble);Destroy(boltMaterial);
        }
    }
}