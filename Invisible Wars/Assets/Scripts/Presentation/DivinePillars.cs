using UnityEngine;

namespace InvisibleWars
{
    // World-space theatrical layers. Path markers, actors and UI draw above them.
    internal sealed class DivinePillars : MonoBehaviour
    {
        internal const float Height=6.6f, BaseWidth=1.35f, CrownWidth=2.55f, LightRadius=4.2f;
        Material column, sparks;
        Mesh boundsMesh, motes;
        MeshRenderer face;
        float clock, fire, guard;
        Vector3 origin, camp;
        Vector2 direction;
        readonly AudioSource[] loops=new AudioSource[5];
        readonly AudioClip[] sounds=new AudioClip[5];

        public void Build(Vector3 shore,Vector3 lastCamp,Vector3 pursuit)
        {
            origin=shore;
            camp=lastCamp;
            transform.position=origin;
            direction=((Vector2)(shore-pursuit)).normalized;
            column=new Material(Resources.Load<Shader>("ExodusPresence"));
            sparks=new Material(Resources.Load<Shader>("ExodusSparks"));
            column.SetTexture("_CoastalArt",Resources.Load<Texture2D>("ExodusCoast"));
            column.SetTexture("_Cloud",Resources.Load<Texture2D>("ExodusCloud"));
            column.SetTexture("_Fire",Resources.Load<Texture2D>("ExodusFire"));
            column.SetVector("_Scale",new Vector4(Height,BaseWidth,CrownWidth,LightRadius));
            boundsMesh=new Mesh{name="Divine presence bounds"};
            boundsMesh.vertices=new[]{new Vector3(-5,-3),new Vector3(5,-3),new Vector3(-5,8),new Vector3(5,8)};
            boundsMesh.triangles=new[]{0,2,1,1,2,3};
            gameObject.AddComponent<MeshFilter>().sharedMesh=boundsMesh;
            face=gameObject.AddComponent<MeshRenderer>();
            face.sharedMaterial=column;
            face.sortingOrder=1;
            BuildMotes();
            BuildAudio();
        }
        public void BuildSummit(Vector3 summit)
        {
            Build(summit,summit,summit+Vector3.left);
            column.SetFloat("_Summit",1);
            transform.localScale=new Vector3(.95f,.64f,1);
        }

        public void MoveBehind(float progress)
        {
            guard=progress;
            transform.position=Vector3.Lerp(origin,camp,progress);
        }

        public void Tick(bool night,bool paused,bool reduced,float volume=1)
        {
            if(!paused)
            {
                clock+=Time.deltaTime*(reduced?.17f:1);
                fire=Mathf.MoveTowards(fire,night?1:0,Time.deltaTime*1.5f);
            }
            var cam=Camera.main;
            float detail=cam?Mathf.Clamp01(6/Mathf.Max(1,cam.orthographicSize)):1;
            var phase=new Vector4(clock,fire,guard,reduced?.18f:detail);
            var offset=camp+Vector3.left*.32f-transform.position;
            column.SetVector("_Phase",phase);
            column.SetVector("_Camp",new Vector4(offset.x,offset.y,direction.x,direction.y));
            sparks.SetVector("_Phase",phase);
            for(int i=0;i<loops.Length;i++)
            {
                var loop=loops[i];
                float gain=i switch {0=>.105f*fire,1=>.055f,2=>.07f*fire,3=>.07f*guard,_=>.088f*(1-fire+guard*.6f)};
                loop.volume=face.isVisible&&face.enabled&&!paused?gain*volume:0;
            }
        }

        // One fixed GPU pool. Each quad has an independent seed, age and orbit.
        void BuildMotes()
        {
            const int count=1536;
            var vertices=new Vector3[count*4];
            var data=new Vector4[vertices.Length];
            var indices=new int[count*6];
            var rng=new System.Random(1419);
            for(int i=0;i<count;i++)
            {
                var seed=new Vector4((float)rng.NextDouble(),(float)rng.NextDouble(),(float)rng.NextDouble(),i/(float)count);
                int j=i*4;
                for(int k=0;k<4;k++)
                {
                    vertices[j+k]=new Vector3((k&1)*2-1,(k&2)-1);
                    data[j+k]=seed;
                }
                int n=i*6;
                indices[n]=j;indices[n+1]=indices[n+3]=j+2;
                indices[n+2]=indices[n+4]=j+1;indices[n+5]=j+3;
            }
            motes=new Mesh{name="Exodus ember and dust pool",vertices=vertices,triangles=indices};
            motes.SetUVs(0,data);motes.bounds=boundsMesh.bounds;
            var child=new GameObject("Spiralling embers and dust");
            child.transform.SetParent(transform,false);
            child.AddComponent<MeshFilter>().sharedMesh=motes;
            var layer=child.AddComponent<MeshRenderer>();
            layer.sharedMaterial=sparks;layer.sortingOrder=2;
            sparks.SetFloat("_Height",Height);
        }

        // Quiet filtered noise beds generated once. Separate gains for each layer.
        void BuildAudio()
        {
            string[] names={"Flame roar","Rising wind","Ember crackle","Low rumble","Rolling cloud"};
            var rng=new System.Random(1321);
            const int rate=22050;
            var samples=new float[rate*4];
            for(int k=0;k<loops.Length;k++)
            {
                float low=0,high=0,snap=0;
                float cutoff=k switch {0=>.085f,1=>.14f,2=>.72f,3=>.014f,_=>.04f};
                for(int n=0;n<samples.Length;n++)
                {
                    float r=(float)rng.NextDouble()*2-1;
                    low+=cutoff*(r-low);
                    high+=(low-high)*cutoff*.24f;
                    snap=r>.998f?1:snap*.986f;
                    float amp=k==2?snap: .73f+.24f*Mathf.Sin(n*Mathf.PI*4/samples.Length+k);
                    samples[n]=Mathf.Clamp((low-high)*amp/Mathf.Sqrt(cutoff),-1,1)*Mathf.Clamp01(Mathf.Min(n,samples.Length-1-n)/200f);
                }
                var clip=sounds[k]=AudioClip.Create(names[k],samples.Length,1,rate,false);
                clip.SetData(samples,0);
                var source=loops[k]=gameObject.AddComponent<AudioSource>();
                source.clip=clip;source.volume=0;source.loop=true;source.Play();
            }
        }

        void OnDestroy()
        {
            Destroy(column);Destroy(sparks);Destroy(boundsMesh);Destroy(motes);
            foreach(var sound in sounds)Destroy(sound);
        }
    }
}
