# Rock Band | Release 98 eligibility

[Review](Review.md) · [Filterable inventory](eligibility.csv) · [Contact counts by board and level](contacts.csv)

**No current qualifying source.** The deciding question is whether a hostile application takes away musical performance, actually costs Selah her offensive action, or forcibly breaks an active song. [Resonance](../Character.txt) is a zero-Faith, always-ranged lyre attack. A paid skill lock leaves her playing. The five current occupations have no Selah maintained-song state. These are consequence-based design rulings for a future sixth class, derived from Release 98 code.

## What can actually reach the player

The CSV covers all 75 named Fear entries apart from the empty value, all 17 tactical moves including Hold, and two scripted cases. Separate rows distinguish different casters and resolutions. The source and board columns for unrelated damage and support effects give representative assignments. A pool indicates a possible draw, subject to rank, budget, slots and combat path. The specific cases that can look like incapacitation are below. Every row **leaves normal ranged attacks and active songs intact and fails the trigger**.

| Enemy, rank and board | Ability | Status and window | Effect on music or reactions |
|---|---|---|---|
| Night Pilferer, night minion on Genesis, Noah, Abraham, Jacob, Joseph and Moses | Stun Faith Skills | Paid skills locked until next offensive question resolves or cleansed | Cannot start paid songs. Free lyre, free Finale if ready, Block and Dodge remain. |
| False Messenger, minion, Jacob and Joseph | Stun Faith Skills | Authored follow-up, alternate lock for one turn | Same paid restriction. No tactical delivery of this lock through ordinary weapon selection. |
| Sower of Strife, Jacob boss | Stun Faith Skills and Stun Items | Alternate locks of 1d4 turns per application | Paid actions or inventory only. Free defenses remain. Boss normally uses Invoker planning. |
| Shepherd Ambusher, minion, Jacob and Joseph | Stun Items | Alternate item lock for one turn | No effect on playing or free reactions. |
| False Witness, Abraham boss | False Testimony | One eligible skill for the next question window in alternate resolution | Other choices survive. Even a selected skill is unavailable only for activation. |
| False Guide, Abraham minion | False Testimony | More choices on the affected question | No skill lock on the nonboss branch. |
| Idol Bearer on the six exploration boards, Tablet Keeper at enemy level 5 in Wilderness, non-spirit lieutenants | Chain Snare | Signature, one targeted damaging paid skill for the next lock window in alternate resolution | Strike damage in ordinary tactics. No whole-hand bind, loss of defense or forced cancellation. |
| Sea sub-bosses Torrent Maw, The Riptide Croaker and Brine of the Deep on Moses, Twin Captors in Wilderness, Accuser of Nebo boss in Wilderness | Chain Snare | Possible pool draw, same single-skill limit | Captor cards are replaced by Pincer Strike and Covering Guard. No transfer to music through a generic strike. |
| Scaffold Wrecker, Noah minion | Cargo Net | Netted, consumed on next attack check | Zeroes a close hit only. Explicitly register the lyre as ranged when prototyping. |
| Bowman, Genesis and Moses archer | Shield Pin | Next defense check, Future Warrior only | No Selah restriction. |
| Opponents with shared scan counters where enabled | Break Concentration, Cover the Weak Spot | One prepaid scan turn or one scan bonus | Scan counters have no song target. |
| Genesis Fallen Angel boss, Noah Scaffold Wrecker | Hail of Stones, Falling Debris | Concussion can stun an ally for one action | Elior or the escort loses an action. The hero keeps hers. |
| Accuser of Nebo, Wilderness boss | Lightning Storm I/II, Storm Field | Allied shock stun for one action where delivered. Tabletop hero Shock restricts the next question | Very Hard or Hard plus Very Hard restricted. No lost hero action. Tier II fits Nebo's level. |
| Grief Bearer, Joseph boss, and Accuser at Nebo | Deep Freeze, plus Joseph's Chilling Rain I/II | Cold while field persists or faster clock while chilled | No complete freeze at 100% Cold. Timer accelerates. |
| Chapter bosses when alternate chapter trial rules apply | Veil of Confusion | Affected defense response | Can limit defense, never consumes offense. |
| Guardian, brute or commander with allies and sufficient Fear, including Warrior, Hewer and Overseer | Provoking Roar | Taunt for two offensive turns | Target changes. Selah still acts. |
| False Prophet, False Guide, False Messenger or Unclean Spirit | Curse or Unclean Influence | Counter set to two and reduced at round ends | Less Faith gain, defense reward suppressed. Reaction itself remains. |
| Rope Cutter, Scaffold Wrecker, Roaring Lion | Sabotage or Roaring Fear | Immediate Faith loss | No action or timer cancellation. |
| Night Pilferer | Cut the Seconds, Words of Doubt | Timer +20% or Easy/Medium unavailable on next offense | Question still offered. |

Altar spirits can damage the objective, deny a blessing or scramble answers. Jacob's trial has its own fixed choices. Encounter rules, an enemy moving first, attack cancellation against a foe, companion stuns, spending an item and expiry of a sustained benefit are distinct from an enemy incapacitating Selah. Cast Out, Chains of Judgment and other player control work in the other direction. Board banes and travel hazards do not interrupt a performance in battle.

## Why a listed Fear move may never apply

1. [BoardEncounters](../../../Invisible%20Wars/Assets/Scripts/Rules/BoardEncounters.cs) defines the rosters and night contacts. [BoardPrototypeController](../../../Invisible%20Wars/Assets/Scripts/Presentation/BoardPrototypeController.cs) around lines 2364–2452 creates fixed moves, ranks and boss pools. [EnemyFearLoadout](../../../Invisible%20Wars/Assets/Scripts/Rules/EnemyFearLoadout.cs) filters them for affordability and slots.
2. [CampaignFormation](../../../Invisible%20Wars/Assets/Scripts/Presentation/CampaignFormation.cs) and [TacticalEncounter](../../../Invisible%20Wars/Assets/Scripts/Rules/TacticalEncounter.cs) rebuild normal tactical actors. Scripted contacts and bosses can carry an authored leader card. Roles, cooldowns and Fear govern actual moves. The ordinary weapon filter in [TabletopCombat](../../../Invisible%20Wars/Assets/Scripts/Rules/TabletopCombat.cs) admits positive strike values except Dread Blade and Counter Strike, plus Venom Arrow. Selection alone never proves status delivery.
3. [TacticalActions](../../../Invisible%20Wars/Assets/Scripts/Rules/TacticalActions.cs) handles direct damage, role effects and Pilferer pressure. The generic strike does not run the entire [alternate resolver](../../../Invisible%20Wars/Assets/Scripts/Rules/EnemySpecialResolution.cs). [FearWave](../../../Invisible%20Wars/Assets/Scripts/Rules/FearWave.cs) targets allied units for stun. [TriviaBattle](../../../Invisible%20Wars/Assets/Scripts/Rules/TriviaBattle.cs) distinguishes close hits from ranged attacks.
4. [Pickpocket](../../../Invisible%20Wars/Assets/Scripts/Rules/Pickpocket.cs) gives one night enemy three disruptions. An eligible planning opportunity rolls 35%, then selects one affordable disruption. The minion starts with two Fear. The paid lock needs three. A surviving hit with positive HP loss, no stolen item, no pending pressure and no status rejection is required. [SpiritGifts](../../../Invisible%20Wars/Assets/Scripts/Rules/SpiritGifts.cs) and [TacticalAbilities](../../../Invisible%20Wars/Assets/Scripts/Rules/TacticalAbilities.cs) gate paid skills. A Pilferer sighting does not demonstrate even a paid lock.

## Campaign exposure under the accepted rule

Read-only aggregate of 69 historical combat logs dated December 19–26. Count one encounter-start or boss-contact record per contact. Earlier builds, restarts, repeated starts and different heroes are pooled. There are no Selah play logs. These counts describe where players fought. **Eligibility and application are structural zeroes from the code audit**, independent of the sample.

| Board | Hero level × contact count | Total | Pilferer sightings | Eligible enemy / application | Expected activations / damage / protection per board |
|---|---|---:|---|---|---|
| Genesis | 1 × 141, 2 × 102, 3 × 30 | 273 | 0 | 0% / 0% | 0 / 0 / 0 |
| Noah | 3 × 28, 4 × 23, 5 × 5 | 56 | 1 at L4 | 0% / 0% | 0 / 0 / 0 |
| Abraham | 5 × 11, 6 × 11 | 22 | 0 | 0% / 0% | 0 / 0 / 0 |
| Jacob | 6 × 5, 7 × 24, 8 × 6 | 35 | 0 | 0% / 0% | 0 / 0 / 0 |
| Joseph | 7 × 2, 8 × 10 | 12 | 1 at L8 | 0% / 0% | 0 / 0 / 0 |
| Moses | 9 × 13 | 13 | 0 | 0% / 0% | 0 / 0 / 0 |
| Wilderness | 9 × 1, 10 × 16 | 17 | 0 | 0% / 0% | 0 / 0 / 0 |

Two Pilferer contacts among 428 starts (0.47%). No direct rate of successful paid locks can be inferred. At levels 1–3 Rock Band is locked. At every level from 4 through 15 the existing roster supplies no qualifying effect. Levels 11–15 have no observed contacts in this sample. Expected campaign contribution remains **zero appearances, zero damage, zero absorbed HP and zero preserved song turns**. Earlier injected silence and stun runs measured the response if one occurs.

## Proposed trigger contract for review

- From level 4, inspect results after resistance, prevention and damage. Require a living Selah and a newly applied hostile result that stops performance, forcibly removes an offensive action, or interrupts a maintained song with time remaining. Explicit silence, stun, paralysis, sleep, petrification and complete incapacitation qualify when they have that consequence. Disarm and binding follow the same test.
- Deduplicate per hostile action. No roll for resisted or blocked effects, a refresh, extension, overlapping disable while already unable to play, voluntary cancellation, expiry, resource depletion, plain wrong answers or death. Damage over time, blindness, movement, knockback, armor damage, timers, difficulty, taunt and weaker damage do not qualify by themselves.
- **Optional additional event tested here** — first direct enemy HP hit per battle with 4 × HP before ≥ maximum HP and 0 < 4 × HP after < maximum HP. Exactly 25% does not count. Take damage after mitigation. No initial low-HP grant, lethal rescue, self-cost, map damage or repeated rolls after healing. No active song needed. An opening below threshold must first recover to the boundary or higher. Consume the first crossing even on a failed roll or cooldown. Resolve simultaneous status and threshold once, with the status taking precedence.
- Roll min(95%, 60% + 3% × level). Successful activation in round R allows another from R+4. Three full intervening rounds. No queued attempt. The emergency event shares the same cooldown. Keep the singer disabled if the status applies. Preserve only remaining song time. No song creation, cleanse, extra turn or occupied ally slot.
- Deal 3 to each eligible foe at 4–7, 4 at 8–11, 5 at 12–13. At 14–15 deal 5 plus 2 to the responsible enemy if still eligible. No bonus reassignment. Barrier absorbs 2, increasing to 4 at 14. The emergency test applies it after the crossing hit through the end of the next enemy phase.
- **Defer the introductory guarantee.** A genuine first opportunity would rise from 72% to 100% at 4, 84% to 100% at 8 and 95% to 100% from 12. The present roster gives no opportunity. If later approved, persist a consumed flag per character campaign, independently of combat cooldown. Consume atomically with the first valid ready activation after unlock. Never reset on reload, board change or level-up. Persist the encounter crossing flag and cooldown if mid-battle saves are supported. No flag or guarantee was implemented.
