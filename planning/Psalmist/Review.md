# Selah Bennett · The Psalmist

> **[Campaign scope](../Campaign_Growth_to_Level_15.md).** This review covers the content and rules available at its review date. The seven developed boards reach Mount Nebo. High-level fixtures are staged tests. Later boards are planned and full-campaign usage remains unknown. Preserve unlocks through level 15.

> Historical first pass. See the [second design review](Pass2/Review.md) and [interactive results](Pass2/Trials.html) for the current rules and recommendations.

**The Voice of Praise** · Sixth hero design review · Release 98 baseline · No implementation approved

Selah is a 26-year-old worship leader with a seven-stringed golden lyre. Her signature decision should be felt in the very first round. Does she open with Refuge to survive, or risk an exposed turn to start Judgment? At five notes, does she keep the stronger song and protection or spend them to finish the fight?

Keep the auburn braids, ivory traveling dress, emerald mantle, rose-gold details and small wooden cross. Her hands stay on the strings. When she cannot sing, the stones answer for her. **Keep Rock Band.** It tells her story in a way a generic escape from stun never could.

[Original character brief](Character.txt) · [Original implementation brief, held for later](Scope.txt) · [Integration review](Integration.md) · [Reproducible damage test](pressure.py)

## What the numbers say

Base HP / maximum Faith from `HeroOccupation.cs`. All five existing curves include their actual level breakpoints. No equipment, blessings, temporary HP or reservations.

| Hero | L1 | L5 | L10 | L15 | Role to protect |
| --- | ---: | ---: | ---: | ---: | --- |
| Future Warrior (Knight) | 18 / 10 | 34 / 14 | 54 / 19 | 74 / 24 | Survivability |
| Prodigal Son | 16 / 1 | 29 / 7 | 44 / 12 | 59 / 17 | Single-target burst |
| Archaeologist | 14 / 8 | 26 / 16 | 41 / 26 | 56 / 36 | Evasion and terrain |
| Minister | 12 / 14 | 16 / 30 | 21 / 50 | 26 / 70 | Spiritual authority and recovery |
| Bible Scholar | 10 / 12 | 18 / 24 | 28 / 39 | 38 / 54 | Crowd control |
| **Psalmist, proposed** | **11 / 12** | **19 / 24** | **29 / 39** | **39 / 54** | **Sustained group damage** |

- Keep Selah's curves. She always has one more HP than the Scholar and the same Faith cap. She passes the Minister in HP at level 3. She lacks the Scholar's angel and the Minister's emergency recovery.
- Her proposed opening Faith at these levels is **6 / 10 / 15 / 20**. Genesis class selection normally fills available Faith. I would give her 6 there, use the proposed curve for fresh higher-level test starts, and preserve carried Faith on every ordinary battle and save load. Keep the existing capacity-growth rule on level-up. A saved zero must stay zero.
- I would start the Embroidered Traveling Mantle at the shared **10/10**. Six durability needs a special item rule or a visibly damaged 6/10 starting piece. “Light” can describe her outfit without granting the separate Lightweight initiative bonus. Test 6 against 10 before making the exception. Keep Shepherd’s Lyre +0.

## The four-enemy test

**Judgment and Chorus do most of the work.** Echo can only follow Resonance. Finale takes its own action. With no passive bonus notes, Selah can sing Judgment on round one, summon the choir on two, play Resonance on three and use Finale on four. Four separate enemies do not give her four defensive questions.

Cumulative share of trials with every target defeated by the end of each round. Each row uses the same 10,000 sampled Joseph formations and random draws. These are damage tests with no risk of Selah dying. Details and limits follow below.

| Level 10 sequence | Round 2 | Round 3 | Round 4 |
| --- | ---: | ---: | ---: |
| Judgment, Chorus, then Finale when ready or Resonance | 4.7% | 60.2% | 81.0% |
| Same, Echo disabled | 4.7% | 60.0% | 80.0% |
| Same, Finale disabled | 4.7% | 59.6% | 79.1% |
| Judgment without Chorus | 0% | 26.4% | 67.7% |
| Chorus without Judgment | 0% | 43.4% | 56.4% |
| **Choir first attacks on the next correct offense** | **0%** | **44.0%** | **75.4%** |
| Judgment then Restoration, 9 Faith total | 20.0% | 61.0% | 75.9% |
| Judgment then Restoration with Hard damage reduced to 2 | 4.7% | 50.2% | 71.1% |
| Original combination with perfect answers | 10.8% | 100% | 100% |
| Original combination at 60% offense / 50% defense | 1.8% | 27.6% | 47.0% |

The original sequence cleared 10.0%, 16.5%, 43.3% and 60.2% by round three against one, two, three and four targets respectively. Group size both adds targets and cuts individual HP. Release 98 scales ordinary minions to **100%, 65%, 45% and 35%**. Four Joseph enemies have only 6–8 HP each in this sample. At level 10 the Scholar's existing Call Fire Down already deals 8 on a correct Hard answer for 8 Faith against these unwarded enemies. A fast clear alone cannot establish that Selah outclasses the existing heroes.

**Can all four abilities combine?** I forced Resonance before Finale to give Echo a chance. Among ordinary four-enemy trials, zero saw all four effects successfully occur within four rounds. Successful groups of attacks often finished the fight before Finale. With four tougher 12-HP targets, all four effects occurred in 737 of 10,000 trials. Disabling Echo moved fourth-round clears from 44.6% to 44.2% there. With the original unforced sequence against those tougher targets, delaying the first choir attack reduced fourth-round clears from 46.2% to 31.5%. Avoid further cuts until a playable test includes incoming damage.

### Where I would make changes first

1. **Heavenly Chorus.** Keep the damage, healing and three-round duration. The casting question summons the choir. Only later questions can trigger it, once per question. Keep the casting round on the clock. Allow Finale to trigger the choir once. This leaves two possible offensive pulses and rewards the decision to keep performing.
2. **Psalm of Restoration.** It competes with Judgment as the best offense and can heal 6 HP on a single Hard answer against four healthy targets. Try 1/2/2/3 instead of 1/2/3/4. Keep its healing formula, sum actual enemy HP lost once, and cap healing at the lesser of missing HP and floor(40% max HP). Four foes on 1 HP each give only 2 healing. Check its one-target multiplier against bosses.
3. **Let Everything That Hath Breath.** Require three notes before selection. At 20 Faith the original ultimate erased all four targets on the opening action in 54.3% of trials, or 67.7% with perfect answers. Three notes eliminates opening casts in the hero-first test while leaving the full refill meaningful. Five notes would make the refill redundant. Keep the once-per-battle limit and 7 damage.
4. **Greater Rock Band.** At level 14 the draft already reaches the 95% chance cap, so a higher activation rate adds nothing. The damage is 7 to everyone, as strong as the ultimate, while Selah is disabled. Test keeping 7 against the source and limiting other targets to 3. Keep the 4-point barrier and remaining song time. This is a proposed variant. Trigger frequency and actual survival still need live tests.

### What I would keep

- **Echo** hits one different legal enemy for half the HP actually lost to Resonance, rounded down. No repeat, second roll for a critical, notes, extension or Faith.
- **Grand Finale** stays free and deals 3 to all plus 3 to the primary. On success spend the notes, restore 2 Faith and finish at zero before subsequent questions. On a miss apply the usual one-note loss, subject to Unbroken Praise. Finale costs her enhanced Judgment and fourth-note protection. Its timing matters.
- **Rock Band** keeps all three stones, her visible incapacitation and the three-round cooldown. A successful trigger preserves a song only while time remains. It gives no extra action.
- **One song at a time** keeps the opening choice consequential. Refuge and the fourth note share a finite protection pool across the enemy phase. At maximum strength they prevent up to four damage total, even against four attackers.

## How to interpret the experiment

Run `python -B planning/Psalmist/pressure.py` from the project root. The test reads the four enemy health assets. The roster and 50/35/15 level distribution follow Joseph's ordinary encounter rules. Additional enemies are one level below the leader. Profiles are sampled independently of a real board seed. The 12-HP fixture deliberately ignores campaign scaling.

Default level 10, +3 weapon, 15/39 Faith, Hard, 80% offense and 70% defense. Hero first, one shared defense question when enemies remain. The model also tries enemy first, no defense questions, zero Faith, full Faith and perfect play. Baseline Chorus attacks on cast. Each planned spell is attempted once as funds allow, paying on a miss. Fallback is Finale at five notes and Resonance otherwise. Successful Resonance grants 2 Faith, defense grants 1, and spells use only their stated refunds. Perfect Harmony checks once per correct answer. Judgment reads current notes at round end. Echo picks the healthiest other foe. A fixed seed pairs the trials. The script prints cumulative clears, successful Finale, successful Resonance plus Finale and all four effects (JCEF).

This is a four-round stationary damage model. No enemy attacks, incoming statuses, healing pressure, cover, wards, evasion, AI, ally actions, items, player response times or survival estimates. These enemy fixtures have Guard 1 and no Soak. All Hard Resonance hits crit under these conditions. Spell refunds, Echo rounding, Finale timing and the choir's first pulse are explicit design assumptions. The full six-hero campaign comparison remains a later prototype task.
