# Drubles · The Watchman

**The Burden Bearer | Main campaign | 27 December 2026**

## Release 101 decisions

Peter approved bringing the seven heroes together after private testing. The prototype restrictions and proposed mechanics below record earlier design stages. Keep Drubles in the main roster. Repeated Hold Ground below capacity can build Burden without additional Faith, Conviction or Second Wind deposits. A missed offensive question still suspends positive defensive income. A successful damaging Altar Call that leaves its primary alive can grant one Burden under the tested restrictions. It has no new stun roll.

> “The same God who gave me a voice to preach gave me the strength to stand.”

[Progression](#progression) · [Defense](#defense-and-conviction) · [Burden Bearer](#burden-bearer) · [Second Wind](#second-wind) · [Offense](#offensive-actions-and-support) · [Interface](#combat-interface) · [Power punch](#the-power-punch-is-block) · [Origin](#the-last-broadcast) · [Acceptance](#first-playable-review) · [Complete screenplay](#complete-screenplay)

## Approved decisions

| Area | Prototype baseline |
|---|---|
| Class | Solo physical counterfighter. No companion, party target, summon or required second opponent. Maximum 30 Faith at level 15. |
| Burden Bearer | Innate at level 1. Half of correct active prevention, including all eligible Stand Firm prevention. Chain limits 3, 4, 5 and 6. |
| Greater Stand Firm | At level 6 add 1 counter damage for completely blocking the selected attack. |
| Conviction | Whole damaging phase for the perfect-defense bonus. Two gross gains per round maximum. |
| Second Wind | Level 13. Reserve 6. Redirect half of active prevention. Recovery cap 25% rounded up. Two deposits per landed physical attack cycle. One release per battle. |
| Pillars of Strength | Targeted area. Primary 2/3/4/5, secondary 1/2/2/3, at most four targets. |
| Signature performances | Altar Call with “REPENT!” and a supernatural power punch for Block. The punch changes presentation only. |

The detailed defaults below carry forward the supplied brief and the tested interpretation. They make the rules reproducible for review. In particular, the three-HP floor remains unchanged. The release rehearsal, precise trigger for a first-view flag, status mappings and fallback handling for ambiguous effects are recommendations pending the playable review. Previous passes remain evidence only. This document controls where they differ.

## Campaign scope and developer starts

Drubles is the seventh and last class planned for now. The story continues beyond the seven boards developed through Mount Nebo. Keep the full level 1–15 progression. More boards will introduce later opportunities. The [shared campaign rules](../Campaign_Growth_to_Level_15.md) apply to every existing and future hero. Preserve the approved costs, thresholds and timings below.

Developers must be able to start any enabled hero at any level from 1 to 15 with legal abilities, appropriate gear, HP and Faith, independent of campaign progress. Use [the isolated test option](../CharacterTrials/README.md) now. After approval extend The Construct's existing level selector and roster, retaining Arrange UI and isolating settings and saves.

## Character and role

Use **Drubles** as in the supplied reference sheet and screenplay, **The Watchman** for class selection and **The Burden Bearer** as the title. Keep the internal edition key independent of display spelling. Moderate difficulty. His simplest lesson is to stop a blow, see stored force appear on his hook and choose where to send it. At level 13 the same force can help him return to his family.

Preserve the young Christian preacher, crane operator, husband, father of a son and daughter, gamer and broadcaster. His wife shares the decision. His family matters throughout. His humor is conversational and sometimes awkward. He would be astonished to find himself holding a boulder, and comfortable asking whether anyone clipped it. The strength belongs to God. Keep his proportions human and consistent. Samson informs the feats, Ezekiel informs why he stands watch.

Retain the reddish-brown beard, brown hair, tan cap with dark brim, cross-marked headphones, navy hoodie with ivory cross, striped undershirt, golden safety harness, gloves, worn jeans, heavy boots, olive pack, belt Bible and yellow hook. Match the illustrated campaign origins and illuminated-manuscript dock. Use midnight ink, worn gold, ivory and warm workwear tones. Keep the personal likeness and the cap silhouette readable at board scale. The reference sheet supplies appearance. The shared UI supplies typography, framing and layout.

The special edition preserves the developer's friend's identity, faith, occupation and family. Treat the supplied avatar sheet as the likeness and clothing reference. Build the future assets in the game's established style. All feats are personally performed with God-given strength. No ally supplies a lift or intercepts an attack. An altar is an objective. Future multiplayer may provide more actors without changing his eligibility rules.

| Protect this hero's specialty | Watchman boundary |
|---|---|
| Future Warrior, the Knight | Preserve shield reliability, higher HP and superior routine Block. Drubles physically counters after correct defense. |
| Prodigal Son, Daniel | Preserve single-target burst, combinations and initiative advantages. A slam and kick resolve once. |
| Archaeologist | Keep terrain tricks, traps and the active decoy distinct. Barricade is an inert shared pool. |
| Minister | Keep healing and spiritual authority distinct. Drubles can restore himself once after active prevention. No banishment or borrowed immunity. |
| Bible Scholar | Preserve information and sustained control. Warning only reveals an already selected hidden intention. |
| Psalmist, Selah | Preserve songs, group pressure and Crescendo. The chain discharges on one primary. |

The older [Scholar specialty idea](../Hero_Specialties_and_Level_Choices.md#what-each-hero-learns-today) uses Watchman for Observant Dodge and Scan. No shipped class or save needs renaming. Reserve this class name for Drubles. Observer is a possible future label for the old idea.

## Progression

Use the existing score ladder, level-ups, Gift choice and training. Maximum HP is 17 + 3 × (level − 1). Fresh Faith is level + 4. Maximum Faith is 8 + round(22 × (level − 1) / 14) before existing modifiers. Fresh values apply to a new start only. Normal encounters, travel, loads and level changes use campaign resource rules. Numbers beside skills are Faith costs unless otherwise specified. Slash-separated damage follows Easy, Medium, Hard and Very Hard.

| Level | HP | Fresh / max Faith | Chain cap | New or improved choice |
|---|---:|---:|---:|---|
| 1 | 17 | 5/8 | 3 | Hook Strike free, power-punch Block free, Stand Firm 2, innate Burden Bearer and Conviction |
| 2 | 20 | 6/10 | 3 | Altar Call 3. One physical slam and kick, combined base 3/4/5/6. Interrupt a surviving eligible preparation once. |
| 3 | 23 | 7/11 | 3 | Watchman's Warning 3 for three enemy phases. Reveal actual concealed intent, +1 check, shared reduction 1 each phase or 2 from three links. |
| 4 | 26 | 8/13 | 3 | Going Live 4. Hook on successful cast, three rounds including cast, one extra damage per correct offense and one extra eligible defensive Faith. Miss shortens duration. |
| 5 | 29 | 9/14 | 4 | Mighty Man of Valor 5. Solo 6 or paired 5/3 and resistance-aware stun. Preserve the shared Gift choice. |
| 6 | 32 | 10/16 | 4 | Greater Stand Firm, still 2. Add 1 to the counter when the selected attack is fully blocked. |
| 7 | 35 | 11/17 | 4 | Wrecking Ball 6. Deal 2/3/4/5 base damage to every eligible enemy. Each surviving hit can stun for one action. Lower Guard by one at three links. |
| 8 | 38 | 12/19 | 4 | Unshakeable costs 5 Conviction. Correct answer prevents up to 8 across the phase and returns up to 4 per source actually stopped by this pool. |
| 9 | 41 | 13/21 | 5 | Gates of Gaza 6. Shared 10 HP structure for three enemy phases or Hurl 5/3 with temporary shield removal. |
| 10 | 44 | 14/22 | 5 | Pillars of Strength 7. Targeted area, next available R+3. Damage below. |
| 11 | 47 | 15/24 | 5 | Iron Grip passive, 35% physical restraint resistance, 60% at four links. Verify real eligible effects before keeping it. |
| 12 | 50 | 16/25 | 5 | Greater Conviction. Sixth link adds 2 to the next landed Hook and spends one. Keep it distinct from offensive storage. |
| 13 | 53 | 17/27 | 6 | Second Wind. Reserve 6, redirect, release once or cancel. |
| 14 | 56 | 18/28 | 6 | Greater Altar Call, still 3. Add 1 slam damage, ignore one Guard for connection and refund up to 1 Faith once on a kill. |
| 15 | 59 | 19/30 | 6 | The Spirit of the Lord, 12 Faith and 5 links once. Three offensive actions and three enemy phases tracked separately. |

### Equipment

Start with the **Hook of Deliverance +0** and **Reinforced Workman's Jacket** at 10/10. Reinforced is part of its name. Equipping the existing Reinforced resistance trait would increase durability, so use the ordinary initial gear profile. Preserve normal durability, armor absorption, deterioration, repairs, upgrades and traits. Base rank durability is 10/15/20/26/32. Use existing weapon and armor slots. Keep the family photograph permanently inspectable, outside treasure, inventory, trade, drop and loot. The photograph shows his wife, son and daughter. The four-person household includes Drubles. Preserve “Four reasons to come home. One reason to go.”

Hook appearance progresses from worn yellow construction hook to polished steel and brass, then gold with an engraved cross, reinforced gold chain with illuminated engraving, and white gold with restrained particles. Preserve the jacket, hoodie, cap, harness and boots at every armor rank. A radiant ultimate appearance does not add a saved +5 gear rank.

## Shared resolution

1. Preserve production initiative rolls, four-round reevaluation, attacker budgets, enemy plans, targeting, pressure, taunt, positioning, turn order, difficulty, timers, armor, status locks and answers. No extra friendly combatant. Retain existing equipment and native Faith caps, suppression and recovery. Use a stable action and source identity so refreshing a view, replay or animation cannot settle an effect twice.
2. Choose a legal action, targets and costs before the question. Commit once, including on a miss. Every active attack, throw, setup or stance uses one offensive question unless explicitly identified as a free decision. The same shared defensive question resolves the real incoming actions in order. A phase without a question awards no answer benefits. No extra question for a second target, kick, counter, shockwave or ultimate effect.
3. Keep the ordinary Hook weapon resolver, training, armor edge and upgrade rules. Current base damage is 2 + training, with training 1 from level 9 and 2 from level 13. Ordinary strike uses tier plus training and eligible native modifiers. Printed physical skills replace weapon base. Retain one equipment upgrade roll per action, applied to the primary only. Determine hit, evasion, critical and Soak separately per recipient. Guard reduction or bypass alone never creates a critical. Preserve the original twice-Guard threshold and double only eligible base damage. Apply stored force once after native multipliers and Soak, before cover and wards. Flat returns, Live and level 12 link bonuses never multiply.
4. Use standard offensive recovery once per correct question, including eligible setup, subject to curse, suppression and remaining capacity. Use the production defense award once after the phase, subject to survival and eligibility. The sole extra answer award is Going Live. Greater Call has its own one-kill refund. No feedback into another counter, charge or attack. All ledgers and effect durations advance on game events, independent of playback.
5. All abilities retain a solo use. Do not redirect missing secondary damage onto the primary except Valor's explicit solo profile. Preserve native immunity, movement restrictions and boss exception checks. A terminal defeat cancels remaining inappropriate movement and effects.

## Defense and Conviction

**Block** costs zero. Use the ordinary default Block calculation and projectile rules. Dodge remains the normal legal alternative. The punch contributes no extra mitigation, hit chance, damage, reflection, Faith, Conviction, stun or interruption. Capture the real outcome per attacker for playback.

**Stand Firm** costs 2 Faith. Choose one eligible direct attacker on the shared defense. Apply normal Block to all. On a correct defense with positive Block prevention on the selected attack, return half of that prevention rounded down, minimum 1, maximum 4 before bonuses. Add 1 at two or more existing links. From level 6, add another 1 if that selected positive attack was entirely stopped by Block. Armor, the gate and unrelated effects never supply the missing prevention. Return once while alive to that source. Full active prevention across the phase is still available for storage. No automatic return on ordinary Block.

**Conviction** begins at zero. Maximum five links, rising to six at level 12. Correct shared defense gives +1. A correct answer that actively prevents all direct damage in the phase gives one additional link. Require a real positive damaging attack. An actual surviving eligible interrupt by Altar Call gives +1. An incorrect defense loses 1 down to zero. Offensive misses never remove links. At most two gross links are gained in a round, even if spent or lost. Reset the gain count on a new round, independent of initiative order. No bonus for a canceled plan, missed attack, harmless support, passive save or automatic immunity.

| Situation on a correct Stand Firm answer at level 6+ | Greater Stand Firm | Perfect-phase link |
|---|---|---|
| Selected swing stopped, a second leaks into armor | +1 damage | No |
| All incoming damaging attacks actively stopped | +1 damage | Yes, within the gain cap |
| Selected attack partly blocked and the gate takes the rest | No | No |

At one link show gold in the chain. At two, grant the Stand Firm bonus. At three, improve Warning and Ball. At four, prevent one point per enemy phase. At five, allow Unshakeable. At six, the next successful Hook adds a flat 2 once and consumes one link. The Hook within Live or Spirit qualifies if the sixth link is still present. A charged link and stored force are separate quantities.

**Unshakeable** costs five links, zero Faith, replacing the reaction for the shared phase. Debit before reading ongoing thresholds. On success prevent up to 8 remaining points across the phase. Return only the amount this pool actually stopped, at most 4 per source. On failure resolve a normal failed defense and keep the commitment spent. Its explicit exception suppresses other link changes during resolution. Never combine its return with Stand Firm or another counter. Its active prevention and the underlying ordinary Block can each count their own distinct points once.

**Protection order.** Resolve native direct defense, record active prevention before passive equipment, preserve treasure and shelter order, then shared barricade, Warning's phase pool, Spirit's applicable physical reduction, four-link protection and Unshakeable's remaining pool. Continue normal armor, rescue, status and lethal handling. The study uses nearest-integer 70% remaining for Spirit. Preserve per-source attribution. Environmental ticks, self-damage, automatic saves, armor, structures, passive barriers and gear reductions never feed storage.

**Altar defense.** Preserve the native protect/redirect control. Share one gate and one Warning pool between Drubles and the altar, hero first in the tested aggregate order. Count only the hero-facing or genuinely redirected direct damage actively prevented once. Unredirected altar damage defeats a perfect-phase claim even if the gate absorbs it. The swarm aggregates attackers. Use its single actual Block result and require true source attribution before enabling source-specific returns there. Never duplicate the aggregate per spirit. Keep standard protect and shared cover functional even without that attribution.

## Burden Bearer

**One prevention calculation. One destination.** Read each actual damaging enemy attack once on the shared answer. Count only the part actively stopped by a correct defense. Combine these amounts once for the whole phase. Send the result to the chain or the heart. An extra attacker can contribute real prevented force. It never supplies another question, award of ordinary Faith or independent Conviction roll.

| Incoming event | Active prevention | At 50% |
|---|---:|---:|
| An 8-point melee hit, ordinary correct Block, 7 remaining before other layers | 1 | 0.5 |
| A 6-point attack with 4 actively stopped, armor catches the final 2 | 4 | 2 |
| Two direct hits stopped for 1 and 3 on one correct answer | 4 total | 2 total |
| Eight points genuinely stopped by an active reaction | 8 | 4 |
| Incorrect answer, passive protection alone, automatic immunity, environment, self-damage or damage taken by the gate | 0 | 0 |

An 8-point swing that looks spectacular can still leave 7 before other protection. The campaign's ordinary melee Block cap is **1** for the default class, **3** for the Future Warrior. Projectiles use their own tier rule. Legal Dodge can avoid the whole blow. Count it as active defense, with the caveat that it may become the better charging move. Never increase Block strength to make a cinematic punch look successful.

**Offensive mode.** Always available from level 1, including at zero Faith. Store exact fractions up to 3/4/5/6 at levels 1/5/9/13. Release the whole amount automatically on the next successful physical primary, preserving any fractional remainder. A miss, evasion, zero damage or a secondary landing alone leaves the bank intact. Apply once after normal multipliers, Guard and Soak, before cover and wards. A critical never doubles stored damage. No new damage reduction, stance cost or timer. Clear at combat end.

Hook, the Hook within Live or Spirit, Call, Valor, Ball, Hurl and targeted Pillars qualify. Only their primary can receive the bonus. The slam and kick share a single amount. Stand Firm, Unshakeable, the ordinary punch, Live's extra point, reflected events, scenery and displaced characters cannot spend force or trigger another return.

## Second Wind

*Drubles must continue fighting to renew his strength.*

At level 13 redirect future deposits from the chain to recovery. This is an encounter-local choice. Reserve **6 current and maximum Faith** through the normal reservation infrastructure. Keep the offensive balance frozen and visible. A high charge and a low HP total do not trigger automatic recovery.

| State | Legal decision and result |
|---|---|
| Inactive | On a legal hero decision before commitment, require an unlocked, affordable reservation. No extra question, initiative change or action cost. Freeze current offensive force. |
| Charging | Future active prevention goes only to the heart. Preserve hundredths. Maximum is ceiling of one quarter of maximum HP. Attacks continue without releasing the frozen chain. At full charge excess is lost. |
| Available | At 3 whole HP and some missing health, offer release. Show the actual heal and the option to wait. A full heart is unnecessary. No release on a lethal hit, between attackers or after victory. |
| Released | Restore whole HP up to missing health. Drop surplus and fraction, free the reservation, resume the chain immediately and mark Used for the battle. No Faith grant, links, additional trivia or lost attack. |
| Canceled | Discard the heart, retain the frozen chain and restore capacity. A later activation pays again. No refund or retained partial recovery. |
| Exit | On victory, defeat, retreat or abort release held capacity and clear encounter state. No automatic heal or cross-battle charges. Keep other reservations and blessings intact. |

**The cost needs an honest preview.** [I Believe](../../Invisible%20Wars/Assets/Scripts/Rules/CombatEnvironment.cs) checks current Faith. [SpendTreasureFaith](../../Invisible%20Wars/Assets/Scripts/Rules/BattleTreasures.cs) subtracts the reservation from current Faith. [NormalFaithCapacity](../../Invisible%20Wars/Assets/Scripts/Rules/TriviaBattle.cs) removes the same amount from the maximum while active. Reuse that pattern with a distinct Watchman flag. Never give him the Minister's immunity. Respect current locks, commitments and existing utility timing.

At level 15, 19/30 becomes **13/24**. Immediate cancellation leaves 13/30. If current Faith has subsequently risen to 16, release leaves 16/30. A new activation requires another 6. At levels 13, 14 and 15 the healing ceilings are 14, 14 and 15 HP, respectively.

**Two deposits.** Begin the battle with two available. A successful shared defense adds 50% of unique active prevention, at most once per phase. Spend one allowance only for a positive deposit. Store fractions, cap at ceiling(max HP / 4) and discard overflow. While paused, keep the offensive bank frozen. No overflow to offense. The correct answer still resolves all normal defense effects. The restriction applies only to recovery.

**Renewal.** A successful player-initiated physical attack that deals positive enemy HP damage refreshes the allowance to two. Apply once even when several targets land. An eligible landed secondary may renew the allowance while only a successful primary can discharge Burden. A genuine Hook delivered with Live or Spirit qualifies. Wrong answers, evasion, fully negated attempts, passive damage, Live's extra point, reflected events, counters, self-damage, structures and environmental effects never refresh. A cancel or reactivation cannot reset the allowance. Track spent deposits outside the toggle. Restore no current Faith on release, cancellation or cleanup.

**Worked example.** Freeze 2.5 chain damage. Defend for 2 then 1, storing 1.5 HP across two phases. Another defense cannot charge until Drubles lands a physical attack. Land Hook, preserving 2.5. Actively prevent 4, bringing the heart to 3.5. Release up to 3 whole missing HP on the next decision and take the usual action. A landed primary now spends 2 and leaves 0.5 offensive force. The unused half HP is discarded. No revival, automatic heal at battle end or free resources.

**Staged tests using existing encounters.** In the historical wounded lone-boss sample, 576/576 reserved on the first choice. Six reached and released three HP or more. With the approved rules, four of 576 released in that duel and 427 of 576 against supported bosses. The current seven-board mixed route reaches Nebo around level 10. That route cannot predict Second Wind use across the expanded campaign. Keep the photograph meaningful in the origin. The Bowman permits a situational benefit from deliberately missing opening attacks even with the two-deposit safeguard. Preserve the approved baseline for hands-on review. See [the focused review](Pass4/Review.md) for the comparisons and bypass checks.

**Future encounter projections.** [Independent high-level tests](../CharacterTrials/README.md) vary rank, support and duration. These are synthetic projections independent of the current seven-board results. No unlock or tuning change follows from current campaign length.

## Offensive actions and support

| Ability | Faith | Primary base by tier | Additional targets |
|---|---:|---|---|
| Hook Strike | 0 | Standard ranged weapon hit | None |
| Altar Call | 3 | Slam 2/3/4/5 plus kick 1 | None |
| Greater Altar Call | 3 | Slam 3/4/5/6 plus kick 1 | None |
| Mighty Man of Valor | 5 | 6 solo or 5 when paired | One selected second enemy for 3 |
| Wrecking Ball | 6 | 2/3/4/5 per enemy | All eligible enemies, with an independent stun check for each surviving hit |
| Gates of Gaza, Hurl | 6 | 5 | One adjacent enemy for 3 |
| Pillars of Strength | 7 | 2/3/4/5 | Up to three others, each 1/2/2/3 |

- **Altar Call** is the signature attack. Resolve slam and kick as one strike. On a landed hit against a surviving eligible enemy with an actual prepared ranged or channel action, cancel that action once under existing interruption rules. Boss restrictions remain. No link from a kill or a plan already canceled. Upgrade in place at 14. Ignore one Guard for connection, add one to the slam and refund up to one eligible Faith on a kill. Preserve the single interruption link.
- **Watchman's Warning** costs 3, lasts three enemy phases and reveals existing concealed intent. Do not reroll. On a correct defense add 1 to the check without changing tier, Block capacity or eligibility. Reduce residual incoming damage by a shared 1 per enemy phase, or 2 at three links. Recasting replaces duration. No duplicated pool.
- **Going Live** costs 4. A correct cast includes Hook. Lasts through the casting round and the next two. On a correct offensive answer add one flat damage to a different living enemy if possible, otherwise the lone target. Award one additional eligible Faith per correct shared defense. Every miss shortens remaining duration by an additional round. Never stack. Suppress extra recovery wherever standard recovery is suppressed.
- **Mighty Man of Valor** resolves one attack against one or two legal targets. Base one-turn stun chance is 60/40/20/5% for minion, lieutenant, sub-boss and boss. **Pillars** uses half of each base rounded down. The study default adds 5 percentage points per tier above Hard or subtracts 5 per tier below, adds 2 per level of advantage, subtracts existing resistance and bounds the result to 0–95%. Respect immunity and existing legality. One independent check on each surviving landed target. Never extend a current stun or skip two actions for one application.
- **Wrecking Ball** uses one question and one Faith payment. Base stun starts at 15/20/25/30% from Easy to Very Hard. Apply the existing chain-stun rank caps, level adjustment, resistance, immunities and one-action duration. At three links, lower each affected target's Guard by one for the hit check and use the existing critical threshold. **Gates of Gaza** offers either Hurl or Barricade on the same 6-Faith action. Hurl and Pillars remove one eligible temporary shield on each connecting target before damage. No permanent Guard or Soak loss. Barricade creates one independent environmental object with 10 shared HP for three enemy phases or until destroyed. It occupies no formation slot and triggers no extra attacks. No simultaneous duplicate barricades.
- **Pillars** requires a primary. Preserve primary-only force. Track a three-round cooldown from commitment in round R, next available R+3. Maximum four-target printed totals are 5/9/10/14 before modifiers. Correct cast, miss and insufficient targets never generate another question.
- **Iron Grip** applies only to physical immobilization, forced displacement and disarm, 35% or 60% at four links. Verify actual eligible effect tags and preserve the shared resistance path. No blanket protection against spiritual effects, poison, silence, Fear or ability locks. Flag an empty eligibility set for review. A similarly named debuff alone is insufficient.
- **The Spirit of the Lord** costs 12 Faith and 5 links once per battle. Declare at the normal decision before the first Hook. Track the next three offensive actions including that Hook and three corresponding enemy phases separately through initiative changes. An incorrect attempt still counts. Basic Hook bypasses Guard for connection, retains Soak and gains 3 flat damage. Reduce paid physical costs for Call, Valor, Ball, Gates and Pillars by 2, minimum 1. Hook stays free. Reduce physical residual damage by 30% once. Native enemy type and effect tags determine eligibility. The study approximates physical attacks by excluding area effects. Check magical projectiles separately. For eligible physical hits on minions use at least 25% stun chance before resistance, a single roll integrated with existing chances. Normal link generation continues. No forced recovery turn.

## Combat interface

**Burden Bearer is the main teaching element.** Put the hook with current stored damage and level cap prominently in the existing combat dock from level 1. Show fractional fill and a numeric amount, such as 2.5/3. Show “+2 primary” on the targeted attack forecast, with the residual half still visible. Keep the five or six discrete Conviction links under Faith visually distinct from the storage display. The sixth link is white-gold. Distinguish a ready chain, an active heart, paused accumulation and an unavailable action by icon, shape and label. No color-only prompt.

**At full offensive charge the hook radiates gold even in idle.** Keep the highlight anchored to the hook mesh throughout idle and equipment swaps. Preserve the planted root, controlled breathing and attachment. Use a static gold rim for reduced motion. A suspended full chain retains the gold rim with a pause mark and no discharge forecast. Gold intensity on the fist follows Conviction independently. No loop, VFX or idle transition writes state.

Forecast incoming direct threat, the selected source's Stand Firm return, likely active prevention, the separate phase-perfect link condition and whether the next deposit goes to Burden or recovery. Preserve uncertainty where intent is concealed. Show the two available deposits as small marks by the heart. At zero show “Land a hit to keep charging.” Keep release and cancellation available according to their own rules. Include a concise explanation of the opportunity cost before reservation.

Show the destination of the next defense before the answer. A chain segment can light halfway. A frozen chain keeps its exact value and a pause mark. Give the small gold heart beside Conviction a progress ring, numerical detail on selection, a restrained pulse at full and a still alternative. Darken the reserved Faith span with a lock. Preview both current and maximum Faith.

Use one button in the existing Arrange UI dock. Show “Second Wind · Reserve 6 Faith”, then the charge. From 3 whole HP show “Release · Heal X” with actual healing even before the heart is full. At cap show “Ready” and the number. Offer Cancel separately with the loss of recovery and no current Faith refund clearly stated. Show “Used” after release.

When eligible force enters the heart, send a small gold trail from the interception to his jacket pocket. The photograph glows as the charge builds. Match actual deposits, including partial defenses. With several attackers present contributions in sequence and reconcile to one total. No deposit effect for armor, misses or a full heart. The punch remains cosmetic.

**First release.** Drubles kneels, lets the chain go slack and draws the family photograph. Soften the battle mix. His daughter asks softly, “Daddy? When are you coming home?” He closes his eyes. Gold light gathers in his hands. Quietly he answers, “I’m coming home, sweetheart.” He pockets the photo, grips the chain and rises into the restorative light. Use a short hand-to-pocket version in subsequent battles. Offer skip, captions, reduced motion and audio controls. Playback and replay never issue healing. No scene on cancellation, death or victory.

**Greater Altar Call at full offensive charge.** At level 14 or 15 snapshot six spendable points on a landed primary. Keep the lift, suspension, “REPENT!”, impact and kick. Add white-hot links, a brief camera push, fractures, a circular pressure wave and nearby enemies bracing. Keep other targets unharmed. Return surviving actors to formation. Suspended charge never triggers the variant. Preserve one question and one resolved strike.

## The power punch is Block

**The result exists before the animation starts.** Use the actual selected defense, attack kind, source, positive incoming damage, Block contribution, other protection, HP loss, outcome, contact frame, Conviction snapshot and ultimate state. Do not infer success from a single combat label. The current tactical event has a cue and ending HP, but armor or a barrier can explain a zero. Preserve a breakdown for playback. The shared defense question occurs once and the resulting hits are presented in their actual order.

| Resolved result | What the player sees |
|---|---|
| Correct Block and full interception | Meet the weapon at its authored contact frame. A visible backward deflection and enemy recovery sell the collision. No enemy HP loss. |
| Correct partial Block | His fist connects, his arm recoils, torso yields and boots scrape a short controlled distance. Display actual remaining HP damage after armor. If armor took the rest, show its contribution and zero HP damage. |
| Failed or mistimed Block | He starts the punch late. The attack lands and drives a normal hurt reaction. No successful golden collision, even if equipped armor prevented all HP loss. |
| Gate or other protection takes the blow | Let the relevant object or effect show its own contribution. Do not imply a perfect punch when the gate did the work. |
| Stand Firm or Unshakeable | Keep their own cues, damage attribution and return events. Never attach a second damaging punch. |
| Skipped, canceled, support-only or purely environmental event | Use the existing appropriate cue. No imaginary punch, foe or projectile. |

### Choreography and contact

For a future Blender proof, start with a fixed projected root and grounded articulated guard. Keep the rear foot planted, lower the pelvis through bent knees, load the hip and draw the fist back. Drive the hips first, then torso, shoulder, elbow and tightly closed fist. Peak velocity immediately before contact. Draw the fist back as gold gathers at the knuckles and moves down the forearm at the appropriate Conviction tier. Match maximum extension to the attacking weapon’s actual contact frame. A slight elbow reserve avoids an unnatural locked joint. Let the shoulder and chest recoil, then return weight to guard. Feet remain grounded on full success. A controlled scrape belongs only to the overwhelmed partial reaction.

The avatar carries the chain in his **right** hand. The left hook is the natural quick defense. Secure the hook and links visibly at his belt before a straight right or another right-handed variant. Restore the same grip afterward. Maintain a continuous hand or belt attachment, believable slack, tension, inertia and clearance. Never hide a hand swap with a mirrored sprite.

| Variant | Preferred incoming motion |
|---|---|
| Straight right | Centerline blade or frontal projectile with room to extend. Belt the hook in anticipation. |
| Left hook | Lateral weapon sweep, quick second contact or an attack arriving while the right hand retains the chain. |
| Rising uppercut | The fallen angel’s descending two-handed sword. Drive the blade up and away. |
| Downward ground punch | A low impact or final dense sequence. One radial visual wave illustrates the resolved contact. It does not hit the formation. |

Select by incoming direction, weapon height, available hand and previous clip. Alternate when the next valid contact allows it. Prioritize physical continuity over variety. Reset displaced surviving enemies to their original actor slots. A dead, escaped or departed actor never resumes guard. Recovery must yield to the next resolved action or defeat.

**Signature shot.** The angel bears down with both hands. The rear heel stays fixed as Drubles sinks slightly beneath the blade, then snaps an uppercut into its descending edge. The blade rebounds through the angel’s wrists, elbows and shoulders. The boots do not move. Only after the final threat passes, he nudges the brim straight with his free hand. Save this beat for a full, nonlethal defense with enough time before the next event.

### Effects, projectiles and accessibility

Scale from the Conviction visible at the start of that shared defense. The newly earned link lights once after the entire resolution. The ultimate overrides the cosmetic scale. A failed defense suppresses the success burst at every tier.

| State | Physical and light treatment |
|---|---|
| 0 | Weight, displaced boot dust and compressed air. A tiny neutral contact glint only. |
| 1–2 | Short directional gold sparks at the knuckles. |
| 3–4 | Light traveling along the forearm and a pronounced translucent pressure wave. |
| 5–6 | White-gold fist, tight impact flash, brief ground fractures and airborne fragments. |
| Ultimate | Broad concussive wave with radiating divine light. Preserve target readability. |

On a successful ranged interception, the air front begins at the fist and meets the projectile short of the body. Terminate the original projectile at contact. Splinter arrows, deflect thrown objects harmlessly away and disperse magical projectiles into particles. A partial sends residual force through the stance without drawing an intact projectile through the actor. A failed block permits the normal impact. Area attacks use their real area presentation. Never invent a missile for every magical action.

Use 60–80 ms local impact hold on a major full contact, around four frames at 60 fps. For a major full melee contact, synchronize the tight white-gold flash, expanding translucent pressure wave, directional sparks, dust beneath the boots and temporary fractures to the intensity table. Keep camera impulse local, short and bounded. Avoid stacking holds across rapid volleys. No delay to answer timing, initiative, combat RNG or control availability. Reduced motion uses still contact poses, brief localized highlights and legible result text with no shake, flash burst, moving chat, debris or forced hit-stop. Keep Menu, pause, effect volume and mute effective.

### Future video acceptance list

The requested preview is **deferred during discovery**. Before any live integration, show a real-time pass and slow contact replay. Use graphics-enabled Unity only after the isolated Blender proof receives approval.

| Test | Full | Partial | Failure |
|---|---|---|---|
| Fallen angel sword | Uppercut, deflection, recovery, hat | Arm collapse, scrape and actual loss | Late extension and ordinary hit |
| Arrow and thrown object | Splinter and safe deflection | Recoil and residual force | Normal projectile contact |
| Magical projectile | Fist-origin wave and dispersion | Light breaks, remaining damage shown | No interception flash |
| Several attackers | Different legal punches, one answer | Mixed outcomes and exact source order | No extra penalty per attacker |

Include zero, one, three, five, six and ultimate intensity examples. Supply a reduced-motion comparison, an armor-only save, a gate interception and a side-by-side with Stand Firm and Unshakeable. Compare identical resolver records with playback on and off. HP, Faith, links, targets, queued actions, status, armor wear and random state must match exactly.

## Other animation and equipment decisions

- Use editable Blender rigs, articulated silhouettes, fixed cameras, transparent renders, stable ground origins and synchronized audio. Inspect map and battle scale, day and night, loop seams, equipment changes and idle interruption. Use the shared planted guard and a still fallback. No whole-image stretching, rigid artwork rotation or translated stills as a substitute for weight.
- The hook swing and retraction start from the correct grip. Use independently animated links and a visible endpoint on the gripped object. For the 2.60-second Altar Call, retain the supplied beckon, launch at 0.35 s, wrap at 0.70, pull at 0.90, overhead lift at 1.10, golden eyes at 1.35, vocal onset around 1.45, stressed syllable at the 1.60 slam, kick at 2.15 and recovery at 2.60. A lethal exit has no return. Full choreography must remain one resolved attack.
- Wrecking Ball swings its chained boulder overhead and slams it at the center of the participating enemies’ ground positions. The ball stays connected through recovery. A ground shockwave cues the damage, reactions and stun feedback for each affected enemy. Valor uses a continuous whipping arc and localized contact on the two selected enemies. Both moves reuse the existing character frames and props. He uproots, carries and plants or hurls the gates himself. He binds and pulls both pillars inward. Separate debris, gate, boulder and pillar assets must restore the battlefield. No crane, winch, vehicle or modern lifting equipment in biblical environments.
- Burden illuminates chain segments on actual deposits. Use a distinct pulse and numeric charge so the bank cannot be mistaken for Conviction. Going Live raises the headphones and uses a quiet LIVE marker. The ultimate begins with his prayer, darkening sky and light, then the retrieval and tension of the hook. His exhaustion and cap adjustment cost no turn.
- Follow the normal +0 through +4 gear rules. Keep the supplied +5 radiant look as an optional ultimate appearance pending any project-wide gear expansion. Do not add a new saved rank. Preserve recognizable workwear across equipment changes.

### Ability choreography and sound

Use the [model standard](../Character_Model_Standard.md), [grounded guard](../Combat_Guard.md) and [combat UI standard](../Combat_UI_Consistency.md). No Watchman rig exists in Release 100. Build a new editable rig only after approval. Preserve feet, hand contacts, real link tension, wind-up, recovery, clothing and environmental reaction. Extraordinary strength shows through the work Drubles performs. Keep his human proportions. Match the available direction of motion and surviving enemy slots. Respect damage outcome timing. Power-punch intensity and reduced-motion rules take precedence over generic gold effects.

| Ability | Directed action |
|---|---|
| Hook | Load rear foot, swing a weighted arc, step, cast from the actual grip, extend the supernatural chain and pull it back under control. |
| Stand Firm / Unshakeable | Wrap the forearm and snap one return toward the chosen enemy. For Unshakeable pull links taut between both hands, eyes lit, feet braced through successive contacts. |
| Warning / Going Live | Indicate discernment with a restrained wave. For Live raise the headphones, show a small red LIVE marker and infrequent accessible, prewritten chat. Never connect to a real service. |
| Valor | Haul one enemy into another or execute the solo slam. Against an immovable boss pull Drubles forward for the shoulder charge. |
| Ball / Gates / Pillars | Tear the boulder from cracked ground, accelerate with hips and legs, release, break it and recover the hook. Lift the gates bodily and plant or hurl them. Tension the chain around independent pillars, pull them down and restore scenery afterward. |
| Spirit | Roughly four seconds. Duck the mix, remove headphones, let the hook fall and bow in prayer. Rotate clouds, descend golden light, lift stones and move straps. Raise illuminated eyes, retrieve and tension the chain, then emit a radial wave. At expiry kneel, breathe, retrieve headphones, straighten cap and rise. |

Keep speaker and performance direction separate from visible captions. Use established casting, pronunciation, asset names, cue sheets, volume buses, skip, mute, pause and replay conventions. Time dialogue to the physical beat. Cooldowns and variation use presentation randomness only. No generated recording, cloned voice or audio asset belongs to discovery.

| Event | Supplied line |
|---|---|
| First encounter | “Well, chat… this is different.” |
| Critical / miss / Dodge | “Did anybody clip that?” / “I actually knew that one.” / “Calculated.” |
| Treasure | “Oh, we're taking that.” |
| Call / Valor / Ball | “REPENT!” / “Up you go!” / “Heads up!” |
| Live | “Alright, we're live!” |
| Boss arrival / victory | “We might need to pray.” / “All glory to God.” |
| Spirit | “Lord… strengthen me, I pray thee.” |

## The Last Broadcast

Use the complete supplied screenplay at the end of this document. These are continuity notes for the established origin and Church of Beginnings flashback systems. They do not replace its dialogue.

| Beat | What carries the story |
|---|---|
| Fourteen Viewers | Third year of the Tribulation. Covered windows, lantern, drawings, packed bags, a family on its fourth move in eleven months. His small stream and intended Romans reading give the scene ordinary warmth. A modern crane cab belongs only to the occupation flashback. |
| A New Viewer | Michael joins as viewer fifteen. His knowledge of the shoes, the Psalms reading and a private prayer is frightening before it is comforting. Show and voice the gold chat messages for accessibility. |
| The Door | Preserve both interrupted escape attempts. Repeat the same computer fan and fourteen-viewer screen. Let “I have your attention” release the tension. |
| What Remains | The quiet correction “Fifteen” comes from beside him. Use the game’s established Michael. Keep the father’s fear of leaving his family credible. |
| A World Without Redemption | The older man, worn cap and damaged photograph are the emotional center. This is a vision of the enemy’s aim. The restored faces bring him home to the room. |
| Who Made Man’s Mouth? | Hold the two seconds of silence. Use sound, light, dust and Michael bowing. No human depiction of God. Treat the authored divine dialogue as fictional dramatization inspired by Scripture. Distinguish it from the final KJV quotation. |
| The Answer | Keep the wife’s challenge, the children’s goodnight and the voluntary “I’ll go.” Allow breathing room. No comedy over the farewell. |
| The Church of Beginnings | On the third opening, Jonah recognizes the broadcasts. Michael hands over the worn hook. Drubles personally lifts the boulder and wishes he were recording. The lesson is trust. Keep the church gateway and transition into Genesis. |
| Epilogue | Return to the empty chair. Michael leaves. Viewers rise from fourteen through fifteen, twenty-three, forty-seven and one hundred twelve. Let the recorded sermon end on “But God was.” Hold the supplied Ezekiel 33:7 KJV text in the established Scripture treatment, then the title card. |

Keep the mature compassionate narrator, the young conversational preacher, Michael’s restrained warmth, the wife’s courage and an authoritative divine voice free of sinister coloring. Performance directions stay outside captions and narration. Use the established character voice references, cue sheets, volume, pause, mute and skip behavior. No voice cloning or new recording is implied here. Pace the origin for reading, preserve scene order on replay, and verify skip, checkpoint, reload and chapter travel when implementation is authorized.

Reserve “REPENT!” for Altar Call and “I’m coming home” for Second Wind. “Did anybody clip that?” and the cap adjustment should be rare enough to keep their charm. Retain the original event lines, including the first encounter, Going Live, boss prayer and victory credit to God. A presentation-only cooldown and separate random stream keep repeated barks from disrupting questions or changing combat.

## Edition boundary and complexity

| Work | Complexity | Best fit |
|---|---|---|
| Stats, progression, prices, forecast | Lower | One optional class definition feeding the shared rules. Use the campaign level thresholds and existing unlock panels. |
| Conviction, Warning and Going Live | Moderate | One encounter-local state. Credit only at an actual question or validated interruption. Publish the same preview and result values. |
| Burden, Unshakeable and gates | High | Preserve per-source prevention, death and status order. Keep the gate outside the actor roster. Siege needs explicit handling because it aggregates incoming harm. |
| Hook, throws, punch variants and enemy response | High | Matched hero, enemy, weapon and environment contacts. Validate every direction, hand, displacement and interrupted return. |
| Optional edition and saves | High consequence | Include all exclusive references through a single edition-specific catalog. Test that the ordinary package excludes content as well as the menu entry. |

Keep the six existing serialized occupation IDs stable. Append any future special ID. Do not enumerate all possible IDs as selectable classes. Register an optional definition at build time and use the same resolver, character window, dock, origin player, flashback system, save format and campaign scenes. Keep special assets outside unconditional Resources and StreamingAssets inclusion. A hidden menu entry alone does not exclude files. Verify both package manifests and references. Use a separate edition save namespace for the new character. A normal build must leave an unavailable save intact and never silently load it as the Warrior.

Use the same illuminated renderer and saved layout for every instance of each window. Support **Menu → Arrange UI** for every new or modified window, including previews, progression, equipment, photograph, status, Gates selection and the ability replay. Preserve existing layout indices, drag, nudge, size, reset, persistence, 4:3 through ultrawide, keyboard, mouse and controller. Reuse the dock's status space and Specials or Reactions. Avoid permanent new command tabs.

Relevant production references are [TacticalActions](../../Invisible%20Wars/Assets/Scripts/Rules/TacticalActions.cs), [TacticalEncounter](../../Invisible%20Wars/Assets/Scripts/Rules/TacticalEncounter.cs), [AltarSiege](../../Invisible%20Wars/Assets/Scripts/Rules/AltarSiege.cs), [TacticalCommands](../../Invisible%20Wars/Assets/Scripts/Presentation/TacticalCommands.cs), [BattleStage](../../Invisible%20Wars/Assets/Scripts/Presentation/BattleStage.cs), [HeroGear](../../Invisible%20Wars/Assets/Scripts/Rules/HeroGear.cs) and [OpeningCharacterStories](../../Invisible%20Wars/Assets/Scripts/Presentation/OpeningCharacterStories.cs). Check [release versioning](../Release_Versioning.md) only when delivery is explicitly requested. No changes to the campaign release, portable alias or archived builds are part of discovery.

### Persistence and regression boundaries

Keep encounter state owned by the battle. Never persist active reservations, charge, spent deposits, linked bonuses, return eligibility, aura, gate, cooldown or partial cinematic in normal campaign saves. Settle the battle once and carry forward actual current HP, Faith and gear under existing rules. The board checkpoint restores the prior chapter-entry state and abandons combat. Preserve the post-Joseph exception. Never combine a restored resource total with a live encounter. Future mid-combat resume would require an atomic snapshot including spent deposits, use flags, both balances, payment, action identities and turn order.

Proposed playback default for review — use an edition-local presentation flag for the full first release within this character’s run. Do not change standard save files. An optional preview must be inert and leave first-release eligibility intact. Test a skipped scene, replay, re-entry and interrupted playback with the exact same HP and resource outcome. Keep the short subsequent version available. Any optional rehearsal stays separate from the level 13 unlock and remains a presentation decision for review.

Verify the existing six selection entries, saves, profiles, equipment, play logs, layout keys and standard package contents before and after enabling or excluding the optional catalog. Use isolated paths for future tests. Do not update Egypt encounters or alter historical releases.

## First playable review

**Await explicit production approval.** The next useful milestone is a private playable battle. The following is an acceptance plan, with no authorization to begin that work.

1. At level 1, zero Faith, let the player meet a heavy sword with the power punch. Verify the player can explain the difference between a half-charged hook and one Conviction link. Show the ordinary follow-up through Hook.
2. At level 2, earn force, change the target and deliver “REPENT!” on the slam. Verify one question, one payment, one primary bonus and no splash on the kick. Check critical, evasion, partial cover, death, interruption and an immovable boss.
3. At level 6, stop the selected attack with a second one leaking. Verify +1 Greater Stand Firm and no perfect-phase link. Repeat with all damaging attacks actively stopped. Check the two-gain round cap when Call interrupts before defense.
4. At levels 13–15 use a wounded supported boss and a lone Bowman. Freeze 2.5 force. Exhaust two deposits, deliberately miss, counter, cancel and reactivate. Keep the deposit limit intact until a qualifying landed physical attack. Test 2.5 versus 3 recovery, partial missing HP, no automatic heal at death, max charge, release followed by offense, Spirit affordability and every exit. Assess whether the player chooses to delay killing an archer for more recovery.
5. Verify native hero-first and enemy-first turns, consecutive phases across the initiative reroll, altar targeting, duration expiry, no-target states, reset, checkpoint and special-edition exclusion. Check reduced motion and Arrange UI on each modified surface. Test the full preview reel before integration.
6. Ask the player what felt powerful, what the hook stored, why the heart paused, when the photograph was worth seeing, and whether the hit, spoken word and enemy reaction felt simultaneous. Use those answers to guide the next design decision.

[Second Wind evidence](Pass4/Review.md) · [Matched encounters](Pass4/Tables.md) · [Opening exploit](Pass4/Opening.md) · [Earlier class comparison](Pass3/Comparisons.md) · [Prior discovery snapshot](Pass3Design.md)

## Complete screenplay

The supplied origin text follows in scene order. Speaker labels and bracketed performance notes are production directions. Newlines in dialogue allow performance pauses. Keep the same script for the character origin and Church flashback. No production work is implied by the directions below.

### Scene 1 — Fourteen Viewers

~~~text
Visual direction
A dark, modest house in an undisclosed location during the Tribulation.

The windows have been covered. A battery-powered lantern illuminates a small kitchen. Two children's drawings hang on the refrigerator. Packed bags sit beside the front door.

In a cramped bedroom, Drubles sits before an aging computer, wearing his familiar baseball cap and headphones.

A small photograph of his family rests beside his monitor.

The computer provides most of the room's illumination.
Narrator
[serious] By the third year of the Tribulation, preaching the Gospel had become a crime.

Churches had been closed. Bibles confiscated. Men and women who refused to renounce their faith had disappeared from their homes in the middle of the night.

Drubles had once operated a crane for a living.

On Sundays, he preached.

And whenever his children were asleep and his wife could spare him for an evening, he would sit down at his computer, play a few games and share the Word of God with whoever happened to be listening.

[brief pause]

The government considered him dangerous.

He found that somewhat difficult to believe.
Visual direction
Show an abandoned construction site. An empty crane cab. A government notice displaying Drubles' photograph.

Transition through images of his family hurriedly packing belongings and traveling under cover of darkness.
Narrator
They had seized his equipment, frozen his accounts and issued a warrant for his arrest.

His family had moved four times in eleven months.

Each time, he had found another way to reach the people who still needed to hear the Gospel.

Tonight, fourteen of them were listening.
Drubles
[cheerful] Alright, guys. We're gonna play for a little while tonight, and then I've got something out of Romans I really want to share with you.

[chuckles] Assuming I can actually get past this part of the game.
Narrator
For a little while, he could almost pretend the world outside had not changed.

Then a fifteenth viewer joined the broadcast.
On-screen notification
Michael has joined the chat.
~~~

### Scene 2 — A New Viewer

~~~text
Visual direction
Bring the camera closer to the computer monitor.

Several ordinary chat messages scroll upward before a new message appears from a user named Michael.

His messages appear in subtle gold lettering.
Michael — Chat
[calmly] Your son left his shoes beneath the kitchen table again.
Narrator
Drubles stopped playing.

He glanced through the bedroom doorway.

Beneath the kitchen table sat a small pair of shoes.
Drubles
[confused] Uh... who is this?
Michael — Chat
Your daughter is asleep. Your wife is sitting beside her, reading from the Book of Psalms.
Visual direction
Drubles immediately removes his headphones from one ear.

He looks toward the hallway.

His expression changes from confusion to alarm.
Narrator
He muted his microphone.
Drubles
[whispering] No. No, no, no.
Michael — Chat
You need not whisper, Drubles. I can hear you.
Narrator
His hand moved toward the network cable.

Another message appeared.
Michael — Chat
Do not be afraid. I have not come to harm you or your family.
Drubles
[angry, frightened] Yeah? Well, I've heard that one before.

Who are you working for?
Michael — Chat
The One you have spent so many evenings telling others about.
Drubles
[disbelieving] You've gotta be kidding me.
Michael — Chat
My name is Michael.

I have been sent to bring you a message.
Narrator
For a moment, Drubles considered the possibility that someone in his audience was playing a particularly cruel joke.

Then Michael addressed a prayer he had spoken that very morning.

Alone.

In a room without a single electronic device.
Michael — Chat
This morning, you asked whether your work had accomplished anything.

Whether fourteen people were worth the danger you had placed yourself in.
Drubles
[quietly] How do you know that?
Michael — Chat
You were heard.
Visual direction
The game's audio fades completely.

The computer screen reflects in Drubles' eyes.
Michael — Chat
The enemy has turned his attention toward the beginning.

His servants have entered the history of mankind. They seek to corrupt the events that prepared the way for the coming of Christ.

To prevent His birth.

His sacrifice.

And the redemption of mankind.

[brief pause]

The Lord has called you to stand against them.
Drubles
[shaken] What are you talking about?
Michael — Chat
You must leave this time behind and go where the enemy has gone.
Narrator
One final message appeared.
Michael — Chat
Will you go?
Visual direction
Drubles violently disconnects the network cable and switches off the computer.

The room goes dark.
~~~

### Scene 3 — The Door

~~~text
Visual direction
Drubles rushes down the hallway and wakes his wife.
Drubles
[urgent whisper] Honey. Get up. They found us.
Wife
[frightened] What? Are you sure?
Drubles
They know where we are. They know about the kids. We've gotta go. Right now.
Narrator
They had rehearsed this.

Two bags.

No lights.

Carry the children if necessary.

Leave everything else.
Visual direction
Drubles grabs the emergency bags, takes his son's hand and opens the front door.

Beyond it lies a dark, deserted street.

He steps across the threshold.

Instant cut to black.

The sound of a computer fan.
Narrator
He was sitting in his chair.

His headphones were on.

His hands rested upon the keyboard.

Fourteen people were watching.
On-screen notification
Michael has joined the chat.
Drubles
[confused] What?
Visual direction
He tears off his headphones and looks around the room.

The family photograph sits beside the computer.

The network cable is connected.

His son's shoes remain beneath the kitchen table.
Drubles
[panicking] No. No, that didn't just happen.
Narrator
This time, he didn't wake his wife.

He ran.
Visual direction
Drubles sprints through the hallway, knocks over a chair, throws open the front door and lunges outside.

Instant cut to black.

The computer fan.

Fourteen viewers.
On-screen notification
Michael has joined the chat.
Drubles
[shouting] STOP!

[breathing heavily] Whatever you're doing, just stop!
Michael — Chat
Then perhaps you will allow me to finish.
Narrator
Drubles stared at the screen.

His hands were trembling.

For the first time that evening, he began to consider the possibility that the government had absolutely nothing to do with this.
Drubles
[nervously] Are you... actually Michael?
Michael — Chat
Yes.
Drubles
Like... Michael the archangel?
Michael — Chat
Yes.
Drubles
[bewildered] And you've got Twitch?
Michael — Chat
[dryly] I have your attention.
~~~

### Scene 4 — What Remains

~~~text
Visual direction
The room grows unnaturally still.

The monitor's glow is gradually overtaken by a warm, golden light coming from beside Drubles.
Drubles
[overwhelmed] Look, I don't know what you think I can do about any of this.

I'm a crane operator.

I preach a little. I play video games.

I've got fourteen people watching me.
Michael
[calmly] Fifteen.
Narrator
The voice came from beside him.
Visual direction
Drubles slowly turns.

Michael stands in the narrow space between his chair and the wall.

Use Michael's established angelic appearance from Invisible Wars.

His wings extend beyond the apparent physical boundaries of the room. Golden light gathers along their edges.

Drubles instinctively stumbles backward out of his chair.
Michael
Do not be afraid.
Drubles
[breathless] You're a little late for that.
Michael
The Lord has heard your prayers, Drubles.

He has seen your faithfulness.

And He has appointed you a work to do.
Drubles
[emotional] What about my family?

You want me to leave them here? With everything that's happening?

What kind of father would I be if I just walked away?
Narrator
Michael looked toward the photograph beside the monitor.
Michael
A father who loves his children should understand what is at stake.
Visual direction
Michael gently places his hand upon Drubles' shoulder.

The room disappears.
~~~

### Scene 5 — A World Without Redemption

~~~text
Visual direction
Drubles receives a supernatural vision of the future the enemy is attempting to create.

A devastated city stretches beneath a blood-red sky.

Buildings burn. Smoke fills the streets. Abandoned vehicles rust beneath collapsed bridges.

There are no churches. No crosses. No evidence that the Gospel was ever preached.

People move through the ruins with hollow expressions.

The atmosphere should communicate profound spiritual emptiness.
Narrator
[solemnly] He saw a world in which the enemy had accomplished his purpose.

A world that had never heard the name of Jesus Christ.

There had been no manger in Bethlehem.

No empty tomb.

No Gospel carried to the nations.

There were no hymns sung in secret.

No congregations gathered beneath the earth.

No prayers whispered in the darkness by those awaiting their Savior's return.

[long pause]

There were no redeemed.
Visual direction
The camera moves through a devastated street toward a narrow alley.

An elderly man in a torn, faded hoodie sits beneath a collapsed building.

His baseball cap is worn and dirty.

His beard is gray.

He holds a battered photograph.
Narrator
In an alley beneath the remains of a collapsed building, an old man sat alone.

Drubles recognized the cap.

Then the jacket.

Then his own hands.
Visual direction
Reveal the elderly man's face.

It is Drubles.

His hands tremble as he unfolds a photograph that has been handled thousands of times.

The paper is torn. Water damage and age have almost completely erased the faces.
Elderly Drubles
[frail, confused] There were four of us.

[long pause]

I know there were four.
Narrator
He traced the spaces where three faces had once been.

He knew that he had loved them.

He could no longer remember their names.
Elderly Drubles
[crying softly] Please...

Just let me remember them.
Visual direction
The younger Drubles desperately reaches toward his older self.
Drubles
[shouting, devastated] NO!
Visual direction
The vision collapses.

Drubles returns to his bedroom.

He immediately reaches for the photograph beside his computer.

His wife.

His son.

His daughter.

Their faces are whole again.

He holds the photograph against his chest.
Michael
[softly] You have seen what the enemy intends.
Drubles
[broken] Is that going to happen?
Michael
You have seen the future he seeks to create.

You have also been shown why you are being called.
~~~

### Scene 6 — Who Made Man's Mouth?

~~~text
Visual direction
Drubles sits on the floor, holding the photograph.

Michael stands beside him.

The golden illumination softens.
Drubles
[quietly] Why me?

[brief pause]

There have gotta be better men.

Men who know more Scripture than I do.

Men who aren't afraid.

Men who can stand in front of a crowd and actually know what to say.
Narrator
He looked down at his hands.
Drubles
I stumble over my words half the time.

I forget what I'm talking about in the middle of a sermon.

Sometimes I finish a broadcast and wonder if anybody heard a single thing I was trying to tell them.

[voice breaking]

I'm nobody special.

I'm just a guy who operates a crane.
Visual direction
Michael lowers his head.

His wings fold.

The computer monitor goes completely black.

The ceiling light extinguishes.

Every sound in the room disappears.

Hold absolute silence for approximately two seconds.
The Voice of God
[thunderous] [commanding]

WHO MADE THE MOUTH WITH WHICH YOU SPEAK?
Visual direction
The words reverberate through the house.

The windows tremble.

Dust descends from the ceiling.

The camera pulls backward as brilliant white and golden light fills the room.

Drubles falls to his knees.

Michael remains bowed.

Do not visually depict God in human form.
The Voice of God
[powerful, reverberating]

WHO GAVE STRENGTH TO YOUR HANDS?

WHO FORMED YOU BEFORE YOU DREW YOUR FIRST BREATH?
Narrator
The voice seemed to come from every direction at once.

From beyond the heavens.

From beneath the foundations of the earth.

And from somewhere within his very soul.
The Voice of God
[firmly]

When you spoke to fourteen, did you suppose that I was counting the multitude?

When you labored and saw no fruit, did you suppose that I had not seen your labor?
Visual direction
Brief visions appear.

A lonely man listening to Drubles' broadcast in a dark room.

A frightened mother opening a Bible.

A young man kneeling beside his bed after hearing the Gospel.

People Drubles had never met.

Lives he never knew he had touched.
The Voice of God
You spoke My Word.

You warned those who would hear.

You continued when you were afraid.

And now you ask Me what use I have for you?
Drubles
[whispering, trembling] Lord...

I don't have the strength to do what You're asking.
The Voice of God
[thunderous, authoritative]

THEN I SHALL GIVE IT TO YOU.
Visual direction
Golden light gathers around Drubles' hands.

His fingers begin to glow.

Small objects around him rise momentarily from the floor.
The Voice of God
I did not call you because you were sufficient.

[long pause]

I called you because I am.
Narrator
Drubles bowed until his forehead touched the floor.
Drubles
[crying] But my family, Lord...
The Voice of God
[gentler, with absolute authority]

Were they ever beyond My keeping?
Visual direction
The light slowly recedes.

The room returns to normal.

The computer fan resumes.

Someone opens the bedroom door.
~~~

### Scene 7 — The Answer

~~~text
Visual direction
Drubles' wife stands in the doorway.

Tears run down her face.

She looks toward Michael, then toward her husband.
Wife
[softly] You heard Him too?
Narrator
Drubles looked up.
Drubles
You... you heard that?
Wife
[chuckles through tears] Honey, I think the whole house heard that.
Visual direction
She kneels beside him and takes his hands.
Drubles
He's asking me to leave.

I don't know where I'm going.

I don't know how long I'll be gone.

I don't even know if I'll...
Wife
[firmly] Don't.
Narrator
She reached for the photograph he was still holding.
Wife
How many nights have you sat in that chair telling people that they could trust God with everything?
Drubles
[quietly] A lot.
Wife
Did you mean it?
Narrator
He looked toward the hallway, where his children slept.
Drubles
Every word.
Wife
Then we have to trust Him with this, too.
Visual direction
They embrace.

Allow this moment to breathe.
Narrator
He went into his children's room.

He kissed his daughter's forehead.

He tucked the blanket around his son.

And for several minutes, he simply watched them sleep.
Drubles
[whispering] Daddy loves you.
Narrator
He returned to the bedroom.

Michael waited.
Michael
Will you go?
Visual direction
Drubles places the photograph inside his jacket.

He picks up his Bible.

He straightens his baseball cap.
Drubles
[deep breath]

Alright, Lord.

[resolute]

I'll go.
~~~

### Scene 8 — The Church of Beginnings

~~~text
Visual direction
Drubles approaches the front door for the third time.

He places his hand on the handle.

He hesitates.
Drubles
[suspiciously] I'm not gonna end up back in that chair again, am I?
Michael
[slightly amused] No.
Visual direction
Drubles opens the door.

Beyond it stands the Church of Beginnings.

Warm sunlight shines through its great windows.

The familiar temporal gateway glows beyond the sanctuary.

Pastor Jonah Bell waits beneath the entrance arch.
Narrator
This time, the door opened upon a place that existed beyond the reach of the government.

Beyond the reach of the world he had known.

And somewhere between the beginning of history and its end.
Jonah Bell
[welcoming] Brother, we've been expecting you.
Drubles
You know who I am?
Jonah Bell
I've watched a few of your broadcasts.
Drubles
[surprised] Really?
Jonah Bell
[amused] Although I never did understand why you kept trying to jump across that ravine.
Drubles
[defensively] That game has terrible controls.
Visual direction
Michael approaches carrying a heavy steel hook attached to a short length of chain.

The yellow paint is chipped and worn.
Narrator
Drubles recognized it immediately.
Drubles
That's from my crane.
Michael
Yes.
Drubles
Well, unless you've got the rest of it somewhere, I'm not sure what you expect me to do with that.
Visual direction
Michael gestures toward an enormous boulder resting beside the church steps.
Michael
Move it.
Drubles
[disbelieving] That's gotta weigh three tons.
Michael
Then you will need help.
Narrator
Drubles waited.

Michael made no attempt to assist him.
Drubles
You're serious?
Visual direction
Drubles reluctantly takes the hook.

The chain extends supernaturally as he wraps it around the boulder.

His eyes briefly illuminate with golden light.

He plants his boots and pulls.

The boulder tears free from the ground so suddenly that he nearly loses his footing.

He stands in stunned silence, holding several thousand pounds of granite above the earth with one hand.
Narrator
For once, Drubles had absolutely nothing to say.
Michael
You have spent much of your life trusting a machine to lift what you could not.
Visual direction
Michael places a hand upon his shoulder.
Michael
Now learn to trust the One who made you.
Narrator
Drubles looked at the boulder.

Then at his hand.

Then back at the boulder.
Drubles
[quietly, amazed] Man...

[brief pause]

I really wish I was recording this.
Visual direction
Jonah laughs.

Michael permits himself a small smile.

The temporal gateway begins opening behind them.

Through it, reveal the untouched wilderness of the earliest Genesis adventure.
Michael
There is one more thing, Watchman.
Drubles
Watchman?
Michael
You were faithful to warn those who would listen.

Now you must stand against those who would silence the truth before it is ever spoken.
Visual direction
Drubles lowers the boulder.

He gathers his chain, adjusts his headphones and takes one final look at the photograph inside his jacket.

He steps toward the gateway.

The screen fades to black.
~~~

### Epilogue — The Last Broadcast

~~~text
Visual direction
Return to the empty bedroom.

The chair sits vacant.

The computer monitor remains illuminated.

Fourteen viewers are still connected.

A final message appears in the chat.

Michael has left the chat.

A moment passes.

The screen flickers.

The viewer count begins increasing.

Fifteen.

Twenty-three.

Forty-seven.

One hundred and twelve.

A recording of one of Drubles' earlier sermons begins playing.
Drubles — Recorded Broadcast
[warmly, sincerely] You know, sometimes we get so caught up wondering whether we're making a difference that we forget whose work we're doing.

You might tell somebody about Jesus tomorrow and never see what comes of it.

You might spend your whole life thinking nobody was listening.

[brief pause]

But God was.
Visual direction
Fade slowly to black.

Display the following Scripture in the established Invisible Wars presentation style.
“So thou, O son of man, I have set thee a watchman unto the house of Israel; therefore thou shalt hear the word at my mouth, and warn them from me.”

Ezekiel 33:7 — KJV

Hold for reading.

Fade into the character title card.
~~~
