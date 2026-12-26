using System;
using UnityEngine;

namespace InvisibleWars
{
    // Title-only mix. BoardTravel and TheFirstGate retain their ordinary owners.
    public sealed class ThresholdAudio : MonoBehaviour
    {
        [Serializable]
        public class Levels
        {
            [Range(0,1)] public float sky=.24f, drive=.085f, surge=.14f, ignition=.34f,
                wind=.20f, metal=.17f, disturbance=.31f;
        }
        readonly AudioSource[] voices=new AudioSource[7];
        Levels levels;
        PrototypeAudio music;
        float previous=-1,oldOmen,oldSight;
        public void Init(Levels tuning)
        {
            levels=tuning;
            string[] paths={"Brimstone/Rumble","PrototypeAudio/FearCharge","PrototypeAudio/SpearLightning",
                "PrototypeAudio/IntroGate","PrototypeAudio/SeaWind","PrototypeAudio/KnightBrace","PrototypeAudio/IntroInterference"};
            for(int i=0;i<paths.Length;i++)
            {
                var source=voices[i]=gameObject.AddComponent<AudioSource>();
                source.playOnAwake=false;source.spatialBlend=0;
                source.loop=i==0||i==1||i==4;
                source.clip=Resources.Load<AudioClip>(paths[i]);
                source.pitch=i switch {0=>.36f,1=>.33f,4=>.83f,_=>1};
                source.volume=0;
                if(source.loop&&source.clip)source.Play();
            }
        }
        public void Bind(PrototypeAudio audio)=>music=audio;
        int triggered;
        public bool Triggered(int i)=>(triggered&(1<<i))!=0;
        void Play(int i){triggered|=1<<i;voices[i].Play();}
        public void Tick(float age,float omen,float sight,float menu)
        {
            triggered=0;
            float master=music?(music.MusicMuted?0:music.MusicVolume):
                (PlayerPrefs.GetInt("MusicMuted",0)!=0?0:Mathf.Clamp01(PlayerPrefs.GetFloat("MusicVolume",1)));
            master*=1-.65f*menu;
            voices[0].volume=levels.sky*master*Mathf.Lerp(1,.19f,Mathf.Clamp01((age-2)/4));
            voices[1].volume=levels.drive*master*Mathf.Clamp01((age-6)/2);
            voices[4].volume=levels.wind*master*Mathf.Clamp01((age-2)/3);
            voices[2].volume=levels.surge*master;
            voices[3].volume=levels.ignition*master;
            voices[5].volume=levels.metal*master;
            voices[6].volume=levels.disturbance*master;
            if(age-previous<1)
            {
                if(previous<4.2f&&age>=4.2f||sight>.1f&&oldSight<=.1f)Play(2);
                if(previous<6.15f&&age>=6.15f||omen>.55f&&oldOmen<=.55f)Play(5);
                if(previous<8.05f&&age>=8.05f)Play(3);
                if(omen>.02f&&oldOmen<=.02f)Play(6);
            }
            previous=age;oldOmen=omen;oldSight=sight;
        }
    }
}
