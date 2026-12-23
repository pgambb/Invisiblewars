using System.Collections.Generic;
using UnityEngine;
namespace InvisibleWars
{
    public sealed partial class BoardActors
    {
        readonly Dictionary<BoardEncounter,(Vector3 start,Vector3 end,float elapsed)> darknessTravel=new();
        float darknessClock;
        void TickDarknessTravel()
        {
            if(IsPaused||boardEncounters==null)return;
            darknessClock+=Time.unscaledDeltaTime;
            foreach(var pair in markers){
                var e=pair.Key;var actor=pair.Value;
                if(e.Darkness==null||e.Defeated||!actor.gameObject.activeInHierarchy)continue;
                var end=Position(e.Space);
                if(!darknessTravel.TryGetValue(e,out var walk)||walk.end!=end)walk=(actor.transform.position,end,0);
                float duration=Mathf.Max(.4f,Vector3.Distance(walk.start,end)/2.4f);
                bool walking=Vector3.Distance(walk.start,end)>.001f&&walk.elapsed<duration;
                walk.elapsed=Mathf.Min(duration,walk.elapsed+Mathf.Min(Time.unscaledDeltaTime,.05f));
                float t=walk.elapsed/duration;
                actor.transform.position=Travel(walk.start,end,t);
                if(walking)actor.flipX=Travel(walk.start,end,Mathf.Min(1,t+.01f)).x>actor.transform.position.x;
                bool reduced=reducedMotion?.Invoke()==true;
                SetMarkerSprite(actor,DarknessCreatureArt.Sprite(e.Darkness,walking&&!reduced?"Walk":"Idle",reduced?0:(int)(darknessClock*20)%(walking?16:24),1.15f));
                darknessTravel[e]=walk;
            }
        }
    }
}
