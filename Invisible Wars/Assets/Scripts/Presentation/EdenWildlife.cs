using System;
using System.Collections.Generic;
using UnityEngine;

namespace InvisibleWars
{
    // Decorative actors only. No BoardRun, encounter, dice or movement-graph state.
    public sealed class EdenWildlife : MonoBehaviour
    {
        sealed class Animal
        {
            public AdventureHabitatRegion habitat;
            public System.Random random;
            public Transform root;
            public SpriteRenderer body, shadow;
            public Vector2 start, a, b, end;
            public float progress=1, duration=1, rest, clock;
            public bool bird, appeared;
            public float activationDelay, fade;
        }
        readonly List<Animal> animals=new();
        readonly List<Sprite> owned=new();
        Sprite[] walk,graze,flight;
        AdventureEnvironment environment;
        Texture2D shadowTexture;
        Sprite shadowSprite;
        [Serializable] sealed class Pivot { public float x,y; }
        public int Count=>animals.Count;
        public int VisibleCount { get { int n=0;foreach(var a in animals)if(!a.body.forceRenderingOff)n++;return n;} }
        public void Initialize(AdventureEnvironment source,int seed)
        {
            environment=source;
            var pivot=JsonUtility.FromJson<Pivot>(Resources.Load<TextAsset>("EdenWildlife/pivot").text);
            Sprite[] Load(string name)
            {
                var frames=new Sprite[12];
                for(int i=0;i<frames.Length;i++)
                {
                    var t=Resources.Load<Texture2D>($"EdenWildlife/{name}/{i:00}");
                    if(!t)throw new InvalidOperationException("Missing Eden wildlife frame: "+name+i);
                    frames[i]=Sprite.Create(t,new Rect(0,0,t.width,t.height),new Vector2(pivot.x,pivot.y),t.height,0,SpriteMeshType.FullRect);owned.Add(frames[i]);
                }
                return frames;
            }
            walk=Load("SheepWalk");graze=Load("SheepGraze");flight=Load("BirdFlight");
            shadowTexture=new Texture2D(32,16,TextureFormat.RGBA32,false);
            var pixels=new Color[512];
            for(int y=0;y<16;y++)for(int x=0;x<32;x++)
            {float r=new Vector2((x-15.5f)/16,(y-7.5f)/8).magnitude;pixels[y*32+x]=new Color(.12f,.10f,.08f,Mathf.Clamp01(1-r)*.3f);}
            shadowTexture.SetPixels(pixels);shadowTexture.Apply();
            shadowSprite=Sprite.Create(shadowTexture,new Rect(0,0,32,16),Vector2.one*.5f,64);owned.Add(shadowSprite);
            int index=0;
            foreach(var habitat in source.Definition.habitats)
            {
                if(habitat.domain==AmbientMovementDomain.Water)continue;
                bool bird=habitat.domain==AmbientMovementDomain.Air;
                // The first flock stays in authored grazing habitat. Drinking/bank behavior is deferred.
                if(!bird&&!Array.Exists(source.Definition.ambientAnchors,anchor=>anchor.kind==AmbientAnchorKind.Grazing&&Array.IndexOf(habitat.anchorIds,anchor.id)>=0))continue;
                int count=bird?3:6;
                var random=source.CreateAmbientRandom(habitat,seed);
                for(int i=0;i<count;i++)
                {
                    Vector2 pos=Vector2.zero;bool found=false;
                    var min=habitat.boundary[0];var max=min;
                    foreach(var p in habitat.boundary){min=Vector2.Min(min,p);max=Vector2.Max(max,p);}
                    for(int attempt=0;attempt<100&&!found;attempt++)
                    {
                        AdventureAmbientAnchor anchor=null;
                        if(habitat.anchorIds.Length>0)
                        {
                            string id=habitat.anchorIds[i%habitat.anchorIds.Length];
                            anchor=Array.Find(source.Definition.ambientAnchors,item=>item.id==id);
                        }
                        if(anchor!=null&&attempt<40)
                        {
                            float angle=(float)random.NextDouble()*Mathf.PI*2;
                            float range=.6f+(float)random.NextDouble()*2.2f;
                            pos=anchor.position+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*range;
                        }
                        else pos=new Vector2(Mathf.Lerp(min.x,max.x,(float)random.NextDouble()),Mathf.Lerp(min.y,max.y,(float)random.NextDouble()));
                        found=source.CanOccupy(habitat,pos,.4f);
                        if(found)foreach(var other in animals)if(other.bird==bird&&Vector2.Distance(pos,other.root.localPosition)<1f){found=false;break;}}
                    if(!found)continue;
                    var root=new GameObject(bird?"Eden dove":"Eden grazing sheep").transform;root.SetParent(transform,false);root.localPosition=pos;
                    var depth=root.gameObject.AddComponent<AdventureDepthSort>();depth.band=bird?AdventureDepthSort.DepthBand.Air:AdventureDepthSort.DepthBand.Ground;depth.Refresh();
                    SpriteRenderer Part(string name,Sprite sprite,int order)
                    {var r=new GameObject(name).AddComponent<SpriteRenderer>();r.transform.SetParent(root,false);r.sprite=sprite;r.sortingOrder=order;r.forceRenderingOff=true;return r;}
                    var body=Part("Articulated wildlife",bird?flight[0]:graze[0],1);
                    body.transform.localScale=Vector3.one*(bird?.85f:1.4f);
                    body.transform.localPosition=bird?new Vector3(0,.6f,0):Vector3.zero;
                    var shadow=Part("Contact shadow",shadowSprite,0);shadow.transform.localScale=new Vector3(bird?.7f:1.2f,bird?.5f:.7f,1);
                    if(bird){shadow.transform.SetParent(transform,false);shadow.transform.localPosition=pos;shadow.gameObject.AddComponent<AdventureDepthSort>();}
                    animals.Add(new Animal{habitat=habitat,random=source.CreateAmbientRandom(habitat,unchecked(seed+ ++index*7919)),root=root,body=body,shadow=shadow,bird=bird,rest=1+i*.6f,clock=i*.7f});
                }
            }
        }
        public static Vector2 Curve(Vector2 p,Vector2 a,Vector2 b,Vector2 q,float t)
        {float u=1-t;return u*u*u*p+3*u*u*t*a+3*u*t*t*b+t*t*t*q;}
        public static bool ValidCurve(AdventureEnvironment environment,AdventureHabitatRegion habitat,Vector2 p,Vector2 a,Vector2 b,Vector2 q)
        {
            float length=Vector2.Distance(p,a)+Vector2.Distance(a,b)+Vector2.Distance(b,q);
            int steps=Mathf.Max(8,Mathf.CeilToInt(length/.08f));var previous=p;
            for(int i=1;i<=steps;i++)
            {var next=Curve(p,a,b,q,i/(float)steps);if(!environment.CanTraverse(habitat,previous,next,.4f))return false;previous=next;}
            return true;
        }
        Bounds BoundsAt(Animal animal,Vector2 point)
        {
            // Conservative union includes all poses, elevation and ground shadow.
            Vector3 p=transform.TransformPoint(point);
            return new Bounds(p+Vector3.up*(animal.bird?.45f:.3f),animal.bird?new Vector3(1.1f,1.5f,.1f):new Vector3(1.5f,1.2f,.1f));
        }
        bool Clear(Animal animal,Vector2 point)
        {
            foreach(var other in animals)
                if(other!=animal&&other.bird==animal.bird&&Vector2.Distance(point,other.root.localPosition)<.95f)return false;
            return true;
        }
        bool Plan(Animal a,Camera camera)
        {
            Vector2 p=a.root.localPosition;
            for(int attempt=0;attempt<5;attempt++)
            {
                float angle=(float)a.random.NextDouble()*Mathf.PI*2, distance=(a.bird?1.4f:.5f)+(float)a.random.NextDouble()*(a.bird?2f:1f);
                var delta=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*distance;
                var bend=new Vector2(-delta.y,delta.x)*(.12f+(float)a.random.NextDouble()*.15f);
                var q=p+delta;var c1=p+delta*.3f+bend;var c2=p+delta*.7f+bend;
                if(!environment.CanActivate(BoundsAt(a,q),camera)||!ValidCurve(environment,a.habitat,p,c1,c2,q))continue;
                bool clear=true;
                for(int step=1;step<=24;step++)if(!Clear(a,Curve(p,c1,c2,q,step/24f))){clear=false;break;}
                if(!clear)continue;
                a.start=p;a.a=c1;a.b=c2;a.end=q;a.progress=0;a.duration=distance/(a.bird?.85f:.18f);return true;
            }
            return false;
        }
        public void Tick(bool visible,bool paused,bool reduced,Color tint,float dt,Camera camera)
        {
            foreach(var a in animals)
            {
                bool active=visible&&environment.CanActivate(BoundsAt(a,a.root.localPosition),camera);
                if(!a.appeared&&visible&&!paused&&camera&&!active&&(a.activationDelay-=dt)<=0)
                {
                    a.activationDelay=.5f;
                    // An unintroduced actor may spawn only inside already discovered, on-camera habitat.
                    // Once seen it keeps its identity/location; hidden wildlife never advances exploration.
                    for(int attempt=0;attempt<8;attempt++)
                    {
                        var world=camera.ViewportToWorldPoint(new Vector3(.15f+(float)a.random.NextDouble()*.7f,.15f+(float)a.random.NextDouble()*.7f,-camera.transform.position.z));
                        Vector2 candidate=transform.InverseTransformPoint(world);
                        if(!environment.CanOccupy(a.habitat,candidate,.4f)||!Clear(a,candidate)||!environment.CanActivate(BoundsAt(a,candidate),camera))continue;
                        a.root.localPosition=candidate;if(a.bird)a.shadow.transform.localPosition=candidate;active=true;break;
                    }
                }
                if(active)a.appeared=true;
                a.body.forceRenderingOff=a.shadow.forceRenderingOff=!active;
                if(active&&!paused)a.fade=Mathf.Min(1,a.fade+(reduced?1:dt*3));
                var color=tint;color.a*=a.fade;a.body.color=color;a.shadow.color=new Color(1,1,1,a.fade);
                if(!active||paused||reduced){if(reduced)a.body.sprite=a.bird?flight[0]:graze[0];continue;}
                a.clock+=Mathf.Min(dt,.1f);
                if(a.progress<1)
                {
                    float t=Mathf.Min(1,a.progress+Mathf.Min(dt,.1f)/a.duration);
                    var next=Curve(a.start,a.a,a.b,a.end,t);
                    if(environment.CanActivate(BoundsAt(a,next),camera)&&Clear(a,next))
                    {a.body.flipX=next.x<a.root.localPosition.x;a.root.localPosition=next;if(a.bird)a.shadow.transform.localPosition=next;a.progress=t;}
                    else {a.progress=1;a.rest=1;}
                    if(a.progress>=1)a.rest=a.bird?.25f:3+(float)a.random.NextDouble()*5;
                }
                else if((a.rest-=dt)<=0){Plan(a,camera);a.rest=1+(float)a.random.NextDouble()*2;}
                var frames=a.bird?flight:a.progress<1?walk:graze;
                a.body.sprite=frames[Mathf.FloorToInt(a.clock*(a.bird?12:a.progress<1?10:3))%frames.Length];
                a.root.GetComponent<AdventureDepthSort>().Refresh();
            }
        }
        void OnDestroy()
        {
            foreach(var sprite in owned)if(sprite){if(Application.isPlaying)Destroy(sprite);else DestroyImmediate(sprite);}
            if(shadowTexture){if(Application.isPlaying)Destroy(shadowTexture);else DestroyImmediate(shadowTexture);}
        }
    }
}
