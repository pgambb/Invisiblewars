using System.Collections.Generic;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        private Material faithArmor;
        private Texture2D[] knightRest, knightVictory;
        private readonly Dictionary<Texture,Texture2D> faithMasks = new();
        private float victoryClock, armorClock, faithFraction;
        private bool celebrating;

        private void EquipElias(string clip)
        {
            hero.material = null;
            faithMasks.Clear();
            knightRest = knightVictory = null;
            victoryClock = 0;
            celebrating = false;
            if (heroOccupation != HeroOccupation.FutureWarrior) return;
            knightRest = PrototypeArt.ReadFrames(clip+"Idle",6);
            knightVictory = PrototypeArt.ReadFrames(clip+"Victory",5);
            if (!faithArmor)
            {
                var shader = Resources.Load<Shader>("EliasFaith");
                if (!shader) return;
                faithArmor = new Material(shader);
            }
            foreach (var frames in new[]{heroShield,heroSwing,heroFall,heroHit,overheadKnight,knightRest,knightVictory})
                foreach (var pose in frames)
                {
                    if (!pose) continue;
                    pose.filterMode = FilterMode.Bilinear;
                    faithMasks[pose] = Resources.Load<Texture2D>("Elias/"+pose.name);
                }
            hero.material = faithArmor;
        }

        internal void SetKnightState(TriviaBattle battle)
        {
            if (knightRest == null || battle == null) return;
            faithFraction = Mathf.Clamp01(battle.Faith/(float)Mathf.Max(1,battle.MaxFaith));
            celebrating = battle.Turn == BattleTurn.Victory;
        }

        private void DrawKnight()
        {
            if (knightRest == null || !hero || !hero.isActiveAndEnabled) return;
            bool paused = menuIsOpen?.Invoke() == true || Time.timeScale == 0;
            if (!paused && !reducedElements) armorClock += Time.unscaledDeltaTime;
            if (!paused && !striking && !charging && !techniqueEffects.gameObject.activeSelf &&
                (heroGuard==null || celebrating) &&
                (heroGuard?.Showing(hero.texture)==true || hero.texture == heroIdle || System.Array.IndexOf<Texture>(knightRest,hero.texture)>=0 ||
                 System.Array.IndexOf<Texture>(knightVictory,hero.texture)>=0))
            {
                if (celebrating) victoryClock += Time.unscaledDeltaTime;
                else victoryClock = 0;
                hero.texture = celebrating ? knightVictory[reducedElements ? 4 : Mathf.Min(4,(int)(victoryClock*8))]
                    : reducedElements ? heroIdle : knightRest[(int)(armorClock*3.4f)%6];
            }
            if (!faithArmor || !hero.texture) return;
            if(!faithMasks.TryGetValue(hero.texture,out var mask) && heroGuard?.Showing(hero.texture)==true)
            {
                mask=Resources.Load<Texture2D>("Elias/"+hero.texture.name);
                faithMasks[hero.texture]=mask;
            }
            faithArmor.SetTexture("_Zones",mask ? mask : Texture2D.blackTexture);
            faithArmor.SetFloat("_Faith",faithFraction);
            faithArmor.SetFloat("_Clock",armorClock);
        }
    }
}
