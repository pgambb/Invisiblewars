using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        // Use presentation-only randomness. Never advance the battle or Unity RNG.
        private static readonly System.Random PhaseSource = new System.Random();
        private GuardLoop boxerLoop, warriorLoop;

        private sealed class GuardLoop
        {
            private readonly Texture2D[] frames;
            private float frame;
            private readonly int cycle;
            private Texture last;
            internal GuardLoop(string prefix,int count)
            {
                cycle=count;
                frames=new Texture2D[count+5];
                frame=(float)PhaseSource.NextDouble()*count;
                for(int i=0;i<frames.Length;i++)
                    frames[i]=Resources.Load<Texture2D>($"CombatGuard/{prefix}Stance_{i:00}");
            }

            internal Texture WindUp(float elapsed,Texture fallback)
            {
                int index=4-(int)(elapsed*60f);
                return index>=0 ? frames[cycle+index] ?? fallback : fallback;
            }

            internal void Tick(RawImage actor,Texture neutral,float dt,bool still)
            {
                if(!actor.isActiveAndEnabled || actor.color.a<=0 || !neutral) return;
                // Hits, blocks, warnings, death and skills own any other texture.
                if(actor.texture!=neutral && actor.texture!=last) return;
                // Neutral was restored by an action. Ease back through five
                // authored samples without adding time to the combat turn.
                if(last && last!=neutral && actor.texture==neutral) frame=-5;
                int sample=frame<0 ? cycle+5+Mathf.FloorToInt(frame) : (int)frame;
                last=still ? neutral : frames[sample] ?? neutral;
                if(!still)frame=(frame+30f*dt)%cycle;
                actor.texture=last;
            }
        }

        internal void ConfigureGuards(bool construct)
        {
            boxerLoop=warriorLoop=null;
            if(!construct)return;
            if(heroOccupation==HeroOccupation.ProdigalSon && heroIdle && heroIdle.name.EndsWith("Guard_00"))
                boxerLoop=new GuardLoop(heroIdle.name.Substring(0,heroIdle.name.Length-8),36);
            if(opponent==BasicEnemy.Warrior && enemyIdle && enemyIdle.name=="BoardWarrior")
                warriorLoop=new GuardLoop("BoardWarrior",48);
        }
    }
}
