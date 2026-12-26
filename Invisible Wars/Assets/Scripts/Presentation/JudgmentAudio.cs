using UnityEngine;

namespace InvisibleWars
{
    internal enum ChainSound {Staff,Resonance,Manifest,Rattle,Tension,Strain,Break}

    public sealed partial class PrototypeAudio
    {
        readonly AudioClip[] chainClips=new AudioClip[7];
#if UNITY_EDITOR
        public static System.Action<AudioClip,float> JudgmentReviewAudio;
#endif
        internal void JudgmentSound(ChainSound cue)
        {
            int slot=(int)cue;
            if(!chainClips[slot])chainClips[slot]=ForgeSound(cue);
            float volume=cue switch{
                ChainSound.Strain=>.12f,ChainSound.Resonance=>.21f,ChainSound.Break=>.33f,_=>.47f};
#if UNITY_EDITOR
            JudgmentReviewAudio?.Invoke(chainClips[slot],volume);
#endif
            Play(chainClips[slot],volume);
        }
        // Damped, inharmonic metal impacts. No looping source or game RNG.
        static AudioClip ForgeSound(ChainSound cue)
        {
            const int rate=48000;
            var rng=new System.Random(8127+(int)cue);
            var (count,gap,bass,decay)=cue switch{
                ChainSound.Staff=>(1,0f,88f,.095f),
                ChainSound.Resonance=>(1,0f,521f,.35f),
                ChainSound.Manifest=>(6,.046f,366f,.075f),
                ChainSound.Rattle=>(14,.028f,251f,.041f),
                ChainSound.Tension=>(3,.019f,162f,.093f),
                ChainSound.Strain=>(4,.035f,430f,.047f),
                _=>(8,.017f,690f,.079f)};
            var data=new float[(int)(rate*(count*gap+decay*6))];
            for(int strike=0;strike<count;strike++)
            {
                int start=(int)(rate*gap*(strike+.35f*(float)rng.NextDouble()));
                float hz=bass*(1+.38f*(float)rng.NextDouble());
                for(int j=0;j<rate*decay*6&&j+start<data.Length;j++)
                {
                    float t=j/(float)rate,p=t*hz*Mathf.PI*2;
                    float noise=(float)rng.NextDouble()*2-1;
                    float body=Mathf.Sin(p)+.54f*Mathf.Sin(p*2.73f)+.47f*Mathf.Sin(p*4.29f)+.32f*Mathf.Sin(p*7.31f);
                    float attack=cue==ChainSound.Resonance?Mathf.Clamp01(t*8):1;
                    data[start+j]+=attack*(body*.35f+noise*Mathf.Exp(-t*175))*Mathf.Exp(-t/decay);
                }
            }
            float peak=.01f;
            foreach(float sample in data)peak=Mathf.Max(peak,Mathf.Abs(sample));
            for(int i=0;i<data.Length;i++)data[i]*=.91f/peak;
            var clip=AudioClip.Create("Judgment "+cue,data.Length,1,rate,false);
            clip.SetData(data,0);
            return clip;
        }
    }
}
