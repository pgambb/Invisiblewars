using System;
using System.IO;
using System.Linq;
using System.Globalization;
using UnityEngine;
using Unity.Collections;
namespace InvisibleWars.Editor
{
    // Captures the actual mixed signal, not a peak inferred from source WAV amplitudes.
    internal sealed class SpearAudioMeter : IDisposable
    {
        readonly StreamWriter levels;readonly StreamWriter cues;readonly BinaryWriter samples;
        readonly int rate;long sampleCount;float maximum;long fullScale;
        readonly float[] sourceBuffer=new float[512];
        internal SpearAudioMeter(string folder){
            rate=AudioSettings.outputSampleRate;
            cues=new StreamWriter(Path.Combine(folder,"SpearAudioCues.csv"));
            cues.WriteLine("seconds,cue");
            PrototypeAudio.ReviewCue=cue=>cues.WriteLine(((double)sampleCount/(rate*2)).ToString("F4",CultureInfo.InvariantCulture)+","+cue);
            levels=new StreamWriter(Path.Combine(folder,"SpearAudioLevels.csv"));
            levels.WriteLine("frame,seconds,phase,peak,rms,full_scale_samples,playing_sources");
            samples=new BinaryWriter(File.Create(Path.Combine(folder,"SpearMix.f32")));
        }
        internal void Capture(NativeArray<float> buffer,int frame,string phase){
            float peak=0;double sum=0;int clipped=0;
            for(int i=0;i<buffer.Length;i++){
                float x=buffer[i];peak=Mathf.Max(peak,Mathf.Abs(x));sum+=(double)x*x;if(Mathf.Abs(x)>=.999f)clipped++;samples.Write(x);
            }
            string playing="";
            if(peak>=.95f)playing=string.Join(" | ",UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Where(s=>s.isPlaying&&!s.mute).Select(s=>{
                s.GetOutputData(sourceBuffer,0);float sourcePeak=sourceBuffer.Max(v=>Mathf.Abs(v));
                return s.name+":"+(s.clip?s.clip.name:"one-shots")+":"+s.volume.ToString("F3",CultureInfo.InvariantCulture)+":"+sourcePeak.ToString("F3",CultureInfo.InvariantCulture);
            }));
            levels.WriteLine(string.Format(CultureInfo.InvariantCulture,"{0},{1:F4},{2},{3:F6},{4:F6},{5},\"{6}\"",frame,(double)sampleCount/(rate*2),phase,peak,Math.Sqrt(sum/Math.Max(1,buffer.Length)),clipped,playing.Replace("\"","'")));
            sampleCount+=buffer.Length;maximum=Mathf.Max(maximum,peak);fullScale+=clipped;
        }
        internal void RequireHeadroom(){if(maximum>=.95f||fullScale>0)throw new InvalidOperationException($"Spear full-mix headroom failed: peak {maximum:F6}, full-scale samples {fullScale}");}
        public void Dispose(){PrototypeAudio.ReviewCue=null;cues.Dispose();levels.Dispose();samples.Dispose();Debug.Log($"SPEAR MIX: peak {maximum:F6}; full-scale samples {fullScale}; stereo float samples {sampleCount}; rate {rate}");}
    }
}
