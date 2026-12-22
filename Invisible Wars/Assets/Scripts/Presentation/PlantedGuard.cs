using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        // Animation never consumes battle RNG.
        private static readonly System.Random PhaseSource = new System.Random();
        internal static float GuardPhase() => (float)PhaseSource.NextDouble();
        private GuardLoop heroGuard, foeGuard;
        internal sealed class GuardLoop
        {
            private readonly Texture2D[] frames;
            private readonly int cycle;
            private readonly float speed;
            private float frame;
            private Texture last;
            internal GuardLoop(string prefix,int count=44)
            {
                cycle=count;
                speed=count==44?20:30;
                frames=new Texture2D[count+(count==44?0:5)];
                frame=Mathf.Min(GuardPhase()*cycle,cycle-.001f);
                for(int i=0;i<frames.Length;i++)
                {
                    var path=$"CombatGuard/{prefix}Stance_{i:00}";
                    frames[i]=Resources.Load<Texture2D>(path);
                    if(!frames[i]) Debug.LogError("Missing stance "+path);
                }
            }
            internal GuardLoop(Texture2D[] poses,float framesPerSecond)
            {
                frames=poses;cycle=poses.Length;speed=framesPerSecond;frame=0;
            }
            internal Texture WindUp(float elapsed,Texture fallback)
            {
                int index=4-(int)(elapsed*60f);
                return index>=0 && frames.Length>cycle ? frames[cycle+index] ?? fallback : fallback;
            }
            internal bool Showing(Texture texture) => last && texture==last;
            internal void Tick(RawImage actor,Texture neutral,float dt,bool still)
            {
                if(!actor.isActiveAndEnabled || actor.color.a<=0 || !neutral)return;
                if(actor.texture!=neutral && !Showing(actor.texture))return;
                if(last && last!=neutral && actor.texture==neutral && frames.Length>cycle)frame=-5;
                int sample=frame<0 ? frames.Length+Mathf.FloorToInt(frame) : (int)frame;
                last=still ? neutral : frames[sample] ?? neutral;
                if(!still)frame=(frame+speed*dt)%cycle;
                actor.texture=last;
            }
        }

        private void EquipGuard()
        {
            heroGuard=null;
            if(!heroIdle || !heroIdle.name.EndsWith("Guard_00"))return;
            var prefix=heroIdle.name.Substring(0,heroIdle.name.Length-8);
            heroGuard=new GuardLoop(prefix,heroOccupation==HeroOccupation.ProdigalSon?45:44);
        }
        private void EquipFoeGuard()
        {
            foeGuard=null;
            if(!enemyIdle || celestialIdle!=null)return;
            var prefix=enemyIdle.name;
            foeGuard=new GuardLoop(prefix,prefix=="BoardWarrior"?66:44);
        }
    }
}
