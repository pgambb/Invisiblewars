using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace InvisibleWars
{
    public sealed class PrototypeAudio : MonoBehaviour
    {
        private const float TravelVolume = 0.32f;
        private const float CombatVolume = 0.28f;
        private const float CrossfadeSeconds = 0.6f;

        private AudioSource travel;
        private AudioSource combat;
        private AudioSource effects;
        private AudioSource attack;
        private AudioSource outcome;
        private AudioSource dice;
        private AudioClip battleLoop;
        private AudioClip bossLoop;
        private AudioClip timerTick;
        private AudioClip fearCharge;
        private readonly Dictionary<CombatTechnique, AudioClip> techniqueClips = new Dictionary<CombatTechnique, AudioClip>();
        private AudioClip sword;
        private AudioClip staff;
        private AudioClip whip;
        private AudioClip lightning;
        private AudioClip bow;
        private AudioClip heavy;
        private AudioClip guard;
        private AudioClip victory;
        private AudioClip defeat;
        private AudioClip diceRattle;
        private AudioClip diceBounce;
        private AudioClip diceSettle;
        private Coroutine fade;
        private bool inCombat;
        private bool outcomePlayed;

        public void Initialize()
        {
            travel = CreateSource("Travel Music");
            combat = CreateSource("Battle Music");
            effects = CreateSource("Gameplay Sound Effects");
            attack = CreateSource("Battle Attack Sound");
            attack.volume = 0.46f;
            outcome = CreateSource("Battle Outcome Music");
            outcome.volume = 0.44f;
            dice = CreateSource("Dice Sound Effects");
            StartLoop(travel, "BoardTravel", TravelVolume);
            StartLoop(combat, "BattleAction", 0f);
            battleLoop = combat.clip;
            bossLoop = Load("BossAssault");

            timerTick = Load("TimerTick");
            fearCharge = Load("FearCharge");
            foreach (CombatTechnique technique in System.Enum.GetValues(typeof(CombatTechnique)))
            {
                if (technique != CombatTechnique.None)
                    techniqueClips[technique] = Load(technique.ToString());
            }
            sword = Load("SwordSwing");
            staff = Load("StaffSwing");
            whip = Load("WhipCrack");
            lightning = Load("BibleLightning");
            bow = Load("BowShot");
            heavy = Load("HeavySwing");
            guard = Load("GuardImpact");
            victory = Load("BattleVictory");
            defeat = Load("BattleDefeat");
            diceRattle = Load("DiceRattle");
            diceBounce = Load("DiceBounce");
            diceSettle = Load("DiceSettle");
        }

        public void SetCombat(bool active, bool boss = false)
        {
            if (inCombat == active)
                return;

            inCombat = active;
            if (active)
            {
                outcome.Stop();
                outcomePlayed = false;
                var loop = boss && bossLoop != null ? bossLoop : battleLoop;
                if (combat.clip != loop)
                {
                    combat.Stop();
                    combat.clip = loop;
                    combat.volume = 0f;
                    if (loop != null)
                        combat.Play();
                }
            }
            else
                StopAttack();
            SetMix(active ? 0f : TravelVolume, active ? CombatVolume : 0f, !active && outcome.isPlaying);
        }

        public void PlayOutcome(bool won)
        {
            if (!inCombat || outcomePlayed)
                return;
            var clip = won ? victory : defeat;
            if (clip == null)
                return;
            outcomePlayed = true;
            outcome.clip = clip;
            outcome.Play();
            SetMix(0f, 0f, false, 0.16f);
        }

        public void PlayDiceRoll() => Play(dice, diceRattle, 0.23f);

        public void PlayDiceBounce(int contact) => Play(dice, diceBounce, contact == 1 ? 0.33f : 0.21f);

        public void PlayDiceSettle() => Play(dice, diceSettle, 0.32f);

        public void PlayTimerTick() => Play(timerTick, 0.16f);

        public void PlayTechnique(CombatTechnique technique, bool casting = false)
        {
            if (techniqueClips.TryGetValue(technique, out var clip))
                Play(clip, casting ? 0.23f : 0.46f);
        }

        public void PlayFearCharge() => Play(fearCharge, 0.38f);

        public void PlayAttack(bool playerAttacks, HeroOccupation hero, BasicEnemy? enemy)
        {
            var clip = playerAttacks ? hero switch
            {
                HeroOccupation.BibleScholar => staff,
                HeroOccupation.Archaeologist => whip,
                HeroOccupation.Minister => lightning,
                _ => sword
            } : enemy switch
            {
                BasicEnemy.Warrior => sword,
                BasicEnemy.Bowman => bow,
                BasicEnemy.FalseProphet => staff,
                _ => heavy
            };
            attack.clip = clip;
            if (clip != null)
                attack.Play();
        }

        public void StopAttack() => attack.Stop();

        public void PlayBlock()
        {
            StopAttack();
            Play(guard, 0.28f);
        }

        private AudioSource CreateSource(string label)
        {
            var source = new GameObject(label).AddComponent<AudioSource>();
            source.transform.SetParent(transform, false);
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            return source;
        }

        private static void StartLoop(AudioSource source, string name, float volume)
        {
            source.clip = Load(name);
            source.loop = true;
            source.volume = volume;
            if (source.clip != null)
                source.Play();
        }

        private static AudioClip Load(string name) => Resources.Load<AudioClip>("PrototypeAudio/" + name);

        private void Play(AudioClip clip, float volume) => Play(effects, clip, volume);

        private static void Play(AudioSource source, AudioClip clip, float volume)
        {
            if (clip != null)
                source.PlayOneShot(clip, volume);
        }

        private void SetMix(float travelTarget, float combatTarget, bool waitForOutcome, float duration = CrossfadeSeconds)
        {
            if (fade != null)
                StopCoroutine(fade);
            fade = StartCoroutine(ChangeMix(travelTarget, combatTarget, waitForOutcome, duration));
        }

        private IEnumerator ChangeMix(float travelTarget, float combatTarget, bool waitForOutcome, float duration)
        {
            if (waitForOutcome)
            {
                yield return Crossfade(0f, 0f, 0.16f);
                while (outcome.isPlaying)
                    yield return null;
            }
            yield return Crossfade(travelTarget, combatTarget, duration);
            fade = null;
        }

        private IEnumerator Crossfade(float travelTarget, float combatTarget, float duration)
        {
            float travelStart = travel.volume;
            float combatStart = combat.volume;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                float progress = Mathf.SmoothStep(0f, 1f, elapsed / duration);
                travel.volume = Mathf.Lerp(travelStart, travelTarget, progress);
                combat.volume = Mathf.Lerp(combatStart, combatTarget, progress);
                yield return null;
            }

            travel.volume = travelTarget;
            combat.volume = combatTarget;
        }
    }
}
