using System;
using UnityEngine;

namespace InvisibleWars
{
    // Two independent water profiles sampled along the actual seven crossing edges.
    // Only the profiles change. Every vertex and sediment UV stays fixed.
    internal sealed class RedSeaWater : MonoBehaviour
    {
        const int Samples=224;
        readonly Mesh[] strips=new Mesh[2];
        readonly Vector3[] path=new Vector3[Samples+1], normals=new Vector3[Samples+1];
        readonly Vector4[] profile=new Vector4[(Samples+1)*2];
        Material water;
        Texture2D ripples;
        float clock, wind, part, collapse, crash;
        AudioSource rush;
        AudioClip thunder;
        public float Part => part;
        public float Shade => wind*.26f;
        public float Shake => (.035f*wind*(1-part)+.115f*crash+.055f*Mathf.Sin(part*Mathf.PI))*Mathf.Sin(clock*57);
        public void Gather(float t)=>wind=t;
        public void Open(float t)=>part=t;
        public void Close(float t)
        {
            collapse=t;
            if(t>=.53f && !struck)
            {
                struck=true;
                if(thunder)rush.PlayOneShot(thunder,.7f);
            }
            wind=1-Ramp(.58f,1,t);
        }
        bool struck;
        static float Ramp(float a,float b,float x)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,x));

        public void Build(Transform[] spaces)
        {
            var waterShader=Resources.Load<Shader>("RedSeaWater");
            water=new Material(waterShader);
            water.SetTexture("_Bed",Resources.Load<Texture2D>("RedSeaSediment"));
            water.SetTexture("_Face",Resources.Load<Texture2D>("RedSeaCurrent"));
            water.SetTexture("_Coast",Resources.Load<Texture2D>("ExodusCoast"));
            ripples=RippleNormals();
            water.SetTexture("_Ripple",ripples);
            rush=gameObject.AddComponent<AudioSource>();
            rush.loop=true;
            rush.clip=Resources.Load<AudioClip>("PrototypeAudio/SkyRain");
            thunder=Resources.Load<AudioClip>("PrototypeAudio/SkyThunder");

            Vector3 Stop(int i)=>spaces[(int)ExodusRoute.Finale[5+Mathf.Clamp(i,0,7)]].position;
            for(int i=0;i<=Samples;i++)
            {
                float u=7f*i/Samples;
                int k=Mathf.Min(6,(int)u);
                float t=u-k;
                var a=Stop(k-1);var b=Stop(k);var c=Stop(k+1);var d=Stop(k+2);
                path[i]=b+.5f*t*(c-a+t*(2*a-5*b+4*c-d+t*(3*(b-c)+d-a)));
            }
            // Smooth normals over the route so outer samples never fold at a stop.
            for(int i=0;i<=Samples;i++)
            {
                var axis=(path[Math.Min(i+48,Samples)]-path[Math.Max(i-48,0)]).normalized;
                normals[i]=new Vector3(-axis.y,axis.x);
            }
            for(int side=0;side<2;side++)
            {
                int sign=side==0?1:-1;
                var vertices=new Vector3[profile.Length];
                var uv=new Vector2[profile.Length];
                var indices=new int[Samples*6];
                for(int i=0;i<=Samples;i++)
                {
                    int j=i*2;
                    vertices[j]=transform.InverseTransformPoint(path[i]);
                    vertices[j+1]=transform.InverseTransformPoint(path[i]+normals[i]*(sign*18));
                    uv[j]=new Vector2(sign,0);
                    uv[j+1]=new Vector2(sign,18);
                    if(i==Samples)break;
                    int n=i*6;
                    indices[n]=j;indices[n+1]=indices[n+3]=j+1;
                    indices[n+2]=indices[n+4]=j+2;indices[n+5]=j+3;
                }
                var root=new GameObject(side==0?"Northern water":"Southern water");
                root.transform.SetParent(transform,false);
                var mesh=strips[side]=new Mesh {name=root.name};
                mesh.MarkDynamic();
                mesh.vertices=vertices;mesh.uv=uv;mesh.triangles=indices;
                root.AddComponent<MeshFilter>().sharedMesh=mesh;
                var renderer=root.AddComponent<MeshRenderer>();
                renderer.sharedMaterial=water;renderer.sortingOrder=-2;
            }
            CreateSpray();
        }

        // Periodic gradients let the shader scroll two independent scales without seams.
        static Texture2D RippleNormals()
        {
            const int size=128;
            var tex=new Texture2D(size,size,TextureFormat.RGBA32,true,true);
            var pixels=new Color32[size*size];
            var rng=new System.Random(315);
            for(int wave=0;wave<24;wave++)
            {
                float dx=rng.Next(-14,15),dy=rng.Next(2,24),phase=(float)rng.NextDouble()*6.28f;
                var dir=new Vector2(dx,dy).normalized;
                for(int i=0;i<pixels.Length;i++)
                {
                    float s=29*Mathf.Sin((dx*(i%size)+dy*(i/size))*Mathf.PI*2/size+phase);
                    pixels[i]=new Color32((byte)Mathf.Clamp((wave==0?128:pixels[i].r)+dir.x*s,0,255),
                        (byte)Mathf.Clamp((wave==0?128:pixels[i].g)+dir.y*s,0,255),128,255);
                }
            }
            tex.SetPixels32(pixels);tex.Apply(true,true);
            return tex;
        }

        public void Tick(Color tint,bool paused,bool reduced)
        {
            if(paused)
            {
                if(rush.isPlaying)rush.Pause();
                foreach(var system in spray)if(system.isPlaying)system.Pause();
                return;
            }
            float dt=Time.deltaTime;
            clock+=dt*(reduced?.14f:1);
            crash=Ramp(.4f,.58f,collapse)*(1-Ramp(.63f,.97f,collapse));
            rush.volume=wind*(.12f+.19f*part+.18f*Mathf.Sin(part*Mathf.PI))+.47f*crash;
            if(rush.volume>0&&!rush.isPlaying&&rush.clip){rush.UnPause();if(!rush.isPlaying)rush.Play();}
            if(rush.volume==0&&rush.isPlaying)rush.Stop();
            water.SetColor("_Tint",tint);
            water.SetVector("_Phase",new Vector4(clock,wind,crash,collapse));
            foreach(var system in spray)if(system.isPaused)system.Play();
            for(int side=0;side<2;side++)
            {
                int sign=side==0?1:-1;
                for(int i=0;i<=Samples;i++)
                {
                    float u=(float)i/Samples,x=u*21,phase=side*13.37f;
                    float swell=Mathf.Sin(x*(side==0?1.1f:.88f)-clock*1.5f+phase)+.42f*Mathf.Sin(x*2.7f+clock*1.8f+phase*3);
                    float noise=Mathf.PerlinNoise(x*.79f+phase,clock*.76f)-.5f;
                    float arrival=part*1.32f-u+.019f*swell+.028f*noise;
                    float open=Ramp(0,.32f,arrival)*Ramp(0,.055f,part);
                    float delay=.046f*swell+.083f*noise;
                    float fold=Ramp(.08f,.54f,collapse+delay);
                    float impact=Ramp(.30f,.63f,collapse+delay);
                    float edge=Ramp(0,.082f,u)*Ramp(0,.076f,1-u);
                    float width=(1.72f+.095f*swell+.24f*noise)*open*(1-impact*impact);
                    float height=(side==0?3.54f:2.94f)+.24f*swell+.43f*noise;
                    height*=Mathf.Sqrt(open)*edge*(1+.28f*fold)*(1-impact);
                    float front=4*open*(1-open);
                    float foam=Mathf.Clamp01(front+crash+fold*(1-impact));
                    profile[i*2]=profile[i*2+1]=new Vector4(width,height,foam,fold);
                    if(!reduced&&wind>0)Emit(i,sign,width,height,foam,dt);
                }
                strips[side].SetUVs(1,profile);
            }
        }

        readonly System.Random random=new(1682);
        readonly ParticleSystem[] spray=new ParticleSystem[7];
        Material mist;
        Texture2D puff;
        void CreateSpray()
        {
            puff=new Texture2D(64,64,TextureFormat.RGBA32,false);
            for(int y=0;y<64;y++)
            for(int x=0;x<64;x++)
            {
                float r=Vector2.Distance(new Vector2(x,y),Vector2.one*31.5f)/32;
                puff.SetPixel(x,y,new Color(1,1,1,(1-Ramp(.05f,1,r))*(.4f+Mathf.PerlinNoise(x*.17f,y*.17f))));
            }
            puff.Apply(false,true);
            mist=new Material(Shader.Find("Sprites/Default")){mainTexture=puff};
            string[] labels={"Crest spray","Whitewater","Sea mist","Droplets","Shore foam","Sand","Drifting vapor"};
            for(int i=0;i<labels.Length;i++)
            {
                var go=new GameObject(labels[i]);
                go.transform.SetParent(transform,false);
                var ps=spray[i]=go.AddComponent<ParticleSystem>();
                ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
                var main=ps.main;
                main.simulationSpace=ParticleSystemSimulationSpace.World;
                main.maxParticles=650;
                main.gravityModifier=i is 0 or 3?.55f:0;
                var emission=ps.emission;emission.enabled=false;
                var shape=ps.shape;shape.enabled=false;
                var fade=ps.colorOverLifetime;fade.enabled=true;
                var colors=new Gradient();
                colors.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
                    new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(1,.09f),new GradientAlphaKey(0,1)});
                fade.color=colors;
                var renderer=go.GetComponent<ParticleSystemRenderer>();
                renderer.sharedMaterial=mist;renderer.sortingOrder=-1;
                ps.Play();
            }
        }
        float Rand()=>(float)random.NextDouble();
        void Emit(int i,int side,float width,float height,float foam,float dt)
        {
            var n=normals[i]*side;
            var foot=path[i]+n*width;
            var crest=foot+n*height;
            if(i<9 && Rand()<dt*wind*4)
            {
                Drop(5,path[0]-Vector3.right*Rand()*2+n*Rand()*2,3,.48f,.4f,.85f,.35f);
                Drop(4,path[0]+Vector3.right*.8f+n*Rand()*2,1,side*Rand(),.4f,.54f,.64f);
            }
            if(height>.15f)
            {
                if(Rand()<dt*(.77f+foam*4))Drop(0,crest,Rand()*1.4f,side*Rand()*2+1,.26f,.7f,.82f);
                if(Rand()<dt*(.7f+foam*3))Drop(1,foot,.42f,side*.21f,.36f,.66f,.7f);
                if(Rand()<dt*.16f)Drop(6,foot,.75f,-side*.38f,.84f,1.2f,.16f);
                if(Rand()<dt*(.6f+foam*7))Drop(3,crest,Rand()*2,side*Rand()*3,.069f,.72f,1);
            }
            if(Rand()<dt*(foam*1.55f+crash*1.4f))
                Drop(2,foot+n*(Rand()*height+crash*Rand()*1.6f),1.25f,side*Rand()*2+1,1.12f+crash,.94f,.39f);
            if(Rand()<dt*crash*3)Drop(0,path[i],Rand()*2-1,2+Rand()*5,.44f,1.1f,.93f);
        }
        void Drop(int kind,Vector3 pos,float dx,float dy,float size,float life,float opacity)
        {
            var color=kind==5?new Color(1,.78f,.46f,opacity):new Color(.87f,.98f,1,opacity);
            spray[kind].Emit(new ParticleSystem.EmitParams{
                position=pos,velocity=new Vector3(dx,dy),startColor=color,
                startSize=size*(.4f+Rand()),startLifetime=life*(.6f+.55f*Rand()),rotation=Rand()*360
            },1);
        }
        void OnDestroy()
        {
            foreach(var mesh in strips)Destroy(mesh);
            Destroy(water);Destroy(ripples);Destroy(mist);Destroy(puff);
        }
    }
}
