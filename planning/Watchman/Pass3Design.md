> **Historical discovery snapshot.** Superseded by [the approved prototype specification](Watchman.md).

> **[Campaign scope](../Campaign_Growth_to_Level_15.md).** This review covers the content and rules available at its review date. The seven developed boards reach Mount Nebo. High-level fixtures are staged tests. Later boards are planned and full-campaign usage remains unknown. Preserve unlocks through level 15.

# The Watchman · The Burden Bearer

**Drubles · Special Edition discovery · 27 December 2026 · Release 100 at a13f3475**

[Balance tables](Pass3/Comparisons.md) · [Delaying the last hit](Pass3/Delays.md) · [Method and reproduction](Pass3/Methods.md) · [Story and presentation](Presentation.md) · [Previous review](Pass2Design.md)

> “The same God who gave me a voice to preach gave me the strength to stand.”

## My recommendation

**Give him the chain at level 1.** The first time a brute attacks, the player should see the punch, see a link begin to glow and decide who will receive that force. It might be the brute. It might be the mender behind him. Against one enemy, the same choice becomes whether to spend Faith on an immediate counter or save it for the next strike.

At level 13 the photograph gives that familiar action a different purpose. The player can choose to come home alive at the expense of a stronger attack. That is the best reason to keep Second Wind. Let the photograph appear when the player makes the decision to get back up.

| Decision | My recommendation | Reason |
|---|---|---|
| Maximum Faith | **30 at level 15, approved** | Use this for all forecasts. 36 is historical. |
| Burden Bearer | **50% from level 1**, including Stand Firm | Two ordinary one-point Blocks make a usable point. 33% needs four, 40% needs three. |
| Greater Stand Firm | **Try +1 when the selected attack is completely blocked** | Raising the counter cap from 4 to 5 changed zero matched outcomes. |
| Second Wind | Keep the requested **8 Faith, 25%, 50%, minimum 3** as the reference. I favor **6 Faith** for the next review. | The shipped reservation also takes current Faith. At 8 the player often pays for a heart that never becomes usable. |
| Delaying combat | Test a maximum of **two healing deposits between landed attacks** with a visible prompt | Experienced players could profit by deliberately missing attacks. The limit reversed their average HP gain without changing the shared answer. |
| Conviction and Pillars | Adopt the supplied whole-phase test and 2/1, 3/2, 4/2, 5/3 damage pairs | These preserve the payoff for good defense and leave work for other classes. |

Only the Faith ceiling is marked approved. The other entries are design recommendations and proposed rules. This document supersedes the paid level 6 Burden, its mitigation and expiry, the automatic low-HP rescue, the Shout and any ally-dependent version. No implementation or production assets are authorized.

## How the chain works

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

**Example.** Drubles has 2.5 force when he reserves recovery. He can still attack and keeps the 2.5 frozen. Three correct defenses stop 2, 1 and 4 damage. The heart now holds 3.5. If wounded, he can restore up to 3 on his next decision and take his usual attack. A landed physical primary spends 2, leaving 0.5 on the chain. The half point remaining in the heart expires. A cancel would forfeit all 3.5 healing, restore only capacity and leave the once-per-battle release available.

## Second Wind at level 13

| State | Legal decision and result |
|---|---|
| Inactive | On a legal hero decision before commitment, require an unlocked, affordable reservation. No extra question, initiative change or action cost. Freeze current offensive force. |
| Charging | Future active prevention goes only to the heart. Preserve hundredths. Maximum is ceiling of one quarter of maximum HP. Attacks continue without releasing the frozen chain. At full charge excess is lost. |
| Available | At 3 whole HP and some missing health, offer release. Show the actual heal and the option to wait. A full heart is unnecessary. No release on a lethal hit, between attackers or after victory. |
| Released | Restore whole HP up to missing health. Drop surplus and fraction, free the reservation, resume the chain immediately and mark Used for the battle. No Faith grant, links, additional trivia or lost attack. |
| Canceled | Discard the heart, retain the frozen chain and restore capacity. A later activation pays again. No refund or retained partial recovery. |
| Exit | On victory, defeat, retreat or abort release held capacity and clear encounter state. No automatic heal or cross-battle charges. Keep other reservations and blessings intact. |

**The cost needs an honest preview.** [I Believe](../../Invisible%20Wars/Assets/Scripts/Rules/CombatEnvironment.cs) checks current Faith. [SpendTreasureFaith](../../Invisible%20Wars/Assets/Scripts/Rules/BattleTreasures.cs) subtracts the reservation from current Faith. [NormalFaithCapacity](../../Invisible%20Wars/Assets/Scripts/Rules/TriviaBattle.cs) removes the same amount from the maximum while active. Reuse that pattern with a distinct Watchman flag. Never give him the Minister's immunity. Respect current locks, commitments and existing utility timing.

With the approved ceiling, a fresh level 15 **19/30 becomes 11/22**. Cancel immediately and he has **11/30**. If he has built back to 16/22, release leaves **16/30**. At 6 Faith he starts at **13/24**, still able to afford a 12-Faith Spirit once he earns five links. An activation that only narrows the bar would be a separate exception to review.

| Level | HP | Fresh Faith | With 8 reserved | 20% cap | 25% cap | 30% cap |
|---|---:|---:|---:|---:|---:|---:|
| 13 | 53 | 17/27 | 9/19 | 11 | 14 | 16 |
| 14 | 56 | 18/28 | 10/20 | 12 | 14 | 17 |
| 15 | 59 | 19/30 | 11/22 | 12 | 15 | 18 |

## What the trials changed

The study used 2,121,984 main starts, 414,720 delay tests and 23,040 targeted Altar Call trials. The main run reproduced exactly by configuration. These are repeated synthetic starts, with 417 main attempts unfinished at 200 phases. Levels 13–15 repeat available Wilderness encounters. They estimate late-game pressures without assuming future chapter content. [Full protocol and limitations](Pass3/Methods.md).

### How often the photograph appears

Wounded at levels 13–15, Hard, regular 80% accuracy, mixed tactics, release as soon as eligible. Each row has 576 starts. Mean and median questions include offense and defense among wins. Heal per use excludes unreleased hearts.

| Encounter | Reserve | Wins | Mean / median questions | Released | HP per use |
|---|---:|---:|---:|---:|---:|
| One ordinary enemy | 8 | 100% | 5.53 / 5 | 8.7% | 3.30 |
| Four ordinary enemies | 8 | 100% | 7.37 / 7 | 39.4% | 3.42 |
| Lone boss | 8 | 100% | 9.73 / 9 | 1.0% | 3.33 |
| Boss with support | Off | 38.4% | 20.27 / 20 | — | — |
| Boss with support | 6 | 41.1% | 22.16 / 22 | 75.0% | 3.51 |
| Boss with support | 8 | 40.5% | 22.36 / 22 | 77.6% | 3.48 |
| Boss with support | 10 | 37.5% | 22.40 / 22 | 77.1% | 3.47 |

**The solo issue is real.** Ordinary Block often needs six successful contacts before recovery becomes available. A lone boss can die first. Favoring legal Dodge increased lone-boss use to **34.7%** at 8 Faith. This is a warning about how the character may actually play. Show the forecast per reaction and keep ordinary Block useful through the offensive chain. I would keep recovery optional in short encounters. If the photograph must appear frequently in duels, the next isolated comparison should be a 2 HP release floor against 3, with the delay test repeated.

Across all three profiles and five wounded fixtures, 8 Faith at 50% conversion yielded **26.5% releases and 0.92 HP per start**, versus **14.3% and 0.46** at 33%. Testing all 18 price, cap and rate combinations showed no impact from capacity at that early-release setting. Even while waiting with Dodge, at 8 Faith and 50% conversion the 20%, 25% and 30% caps filled in only 0.6%, 0.1% and 0.0% of starts after rounding. **Keep 25% and 50%.** Fifteen HP requires thirty actively prevented points. It is a rare ceiling.

Against supported bosses with damaged armor, wins were **91.3% off, 92.2% at 6, 90.3% at 8 and 89.9% at 10**. With zero starting Faith, the mixed script released in **72.7%, 1.4% and 0.2%** at 6, 8 and 10. It frequently spent Faith on other moves before reaching the higher prices. This is a stronger reason to consider 6 than small differences in win rates. At 8 in wounded supported fights, spending averaged 36.99 including the reservation, earning 25.87 including 7.09 from standard defenses. Offensive charge spent fell from 4.33 to 1.83. The lost retaliation is a meaningful cost of its own.

### Can the player profit from mistakes?

Across 8,640 matched wrong-versus-correct defenses with recovery active, **zero** wrong answers gave more immediate HP or charge. The mistake lost 237 victories and rescued 11. Forced wrong attacks lost 279 and rescued 67 across another 8,640 pairs. Some sequences still favored the miss later, including 45 defensive and 276 offensive pairs with higher exit HP and no extra questions, Faith loss or armor wear among common wins. The old instant incentive is gone. Future actions can still change the outcome.

**The more serious exploit is keeping one weak enemy alive.** The following pairs start wounded against one ordinary enemy, use 8 Faith and favor legal Dodge. The experienced profile answers Hard correctly 93% of the time. Each comparison uses the same waiting rule on both sides. Positive values favor the delay for HP and Faith. Positive question counts mean a longer fight.

| Up to six extra non-damaging attempts | Exit HP difference | Faith difference | Extra questions |
|---|---:|---:|---:|
| Deliberately miss attacks | +1.73 | +4.86 | 11.47 |
| Same, allow two deposits between hits | −0.97 | +4.86 | 11.48 |
| Refresh Warning instead of attacking | +8.60 | −2.03 | 11.40 |
| Same, allow two deposits between hits | +4.41 | −2.02 | 11.41 |

My preferred **optional safeguard** starts with two allowed healing deposits. One successful defensive phase uses at most one, regardless of incoming hits. A landed physical offensive attack replenishes the allowance to two. A miss, counter, setup, cancel or reactivation cannot refresh it. When paused, show “Land a hit to keep charging.” Keep existing healing, release, defense, Faith and Conviction intact. No new token bar.

This reduced the experienced miss exploit on average. It left a smaller benefit for spending turns and Faith on Warning. Across regular wounded supported bosses the rule changed release frequency from 77.6% to 76.9% and wins from 40.5% to 40.3%. A stricter single deposit reduced release to 68.4%. I would avoid that restriction. The two-deposit trial still allows outliers and the campaign's normal Faith recovery. [Delay comparisons](Pass3/Delays.md).

## Does one answer give too much?

**The full stack is possible.** In the deliberately aggressive Going Live plus Stand Firm test, all six rewards occurred on **1,814 of 122,041 correct defenses, about 1.5%**. At least five occurred on 58,585, about 48%. These are actual credits, after caps. A typical full stack pays 2 Faith for Stand Firm and recovers 1 ordinary plus 1 from Live. Live itself costs 4 and returned about 0.75 extra defensive Faith per activation. Neither award repeats per attacker. Present one concise defense summary and let the player inspect the breakdown.

| Force rate on Stand Firm | Supported by Live | Wins | Mean questions per win | Counter damage per start | Charge spent per start |
|---|---|---:|---:|---:|---:|
| Full | No | 93.3% | 12.96 | 6.33 | 2.92 |
| Half | No | 92.8% | 13.18 | 6.53 | 1.25 |
| None | No | 92.3% | 13.32 | 6.67 | 0.00 |
| Full | Yes | 93.3% | 12.26 | 5.55 | 2.81 |
| Half | Yes | 92.9% | 12.46 | 5.71 | 1.29 |
| None | Yes | 92.5% | 12.58 | 5.82 | 0.16 |

Each row pools 28,800 fresh starts across levels 6–15, five fixtures and three accuracies. A fallback Block can still charge if Stand Firm is unaffordable. The reduced-credit test discounts the entire Stand Firm phase. I would **keep full credit** for now. A special fraction gives up clarity for a small shift in wins. If later needed, reduce credit only on the specific countered source.

**Level 6 needs a visible benefit.** Across the two full-credit strategies, 328,607 Stand Firm commitments produced no opportunity to improve a base counter above 4. Caps 4 and 5 produced identical HP, Faith, victory, question and counter results for all 57,600 matched starts. Adding 1 for fully stopping the selected attack raised average counter damage from 6.33 to 6.63 without Live. With Live it moved from 5.55 to 5.84. I favor that narrower upgrade, with a visible cue on the chosen enemy. Another enemy leaking damage still denies the perfect-phase link.

### Conviction and protection

- One correct shared defense gives +1. Add one for completely stopping a positive damaging phase through active defense. Require at least one actual damaging threat. A miss, canceled action, inactive enemy, passive armor, immunity or empty phase cannot supply the perfect bonus. If one source leaks through to passive protection, the phase is imperfect even at zero HP loss.
- A real Altar Call interruption gives +1. An incorrect defense loses 1 down to zero. Maximum two gross gains per round across both initiative orders, including interruptions. Cap 5, then 6 at level 12. No additional credit for the photograph or Greater Call. The study retains Unshakeable's dedicated five-link payment and suppresses further link changes on that action. Confirm this exception before approval.
- Pay before sampling passive thresholds. Use normal Block or Dodge and existing controller order. Record active credit separately. After existing treasure and shelter, consume the shared gate, Warning's phase pool, Spirit's applicable physical reduction, one point of passive protection at four links, then Unshakeable's remaining pool and normal armor. Keep rescue, statuses and lethal checks intact. A correct Unshakeable contributes its own actual residual prevention once. Any return is terminal. No recursion or extra trivia.
- At an altar, keep the real redirect and targeting controls. Share defensive pools across Drubles and the objective, hero first in the study. Charge the hero's direct or redirected aggregate once. A passive save of the altar earns nothing. The swarm resolver lacks individual attribution. Defer source-specific returns there until there is a reliable source record.

### Offensive balance and the seven heroes

Against supported bosses at seven chapter stops, regular Hard accuracy and fresh starts, chain conversion of **0%, 33%, 40% and 50%** yielded **87.4%, 90.4%, 90.8% and 91.4% wins**. Mean winning questions fell from 24.59 to 23.82, 23.57 and 23.23. Chain bonuses spent averaged 0, 3.04, 3.99 and 5.13. Early on, the level 1 route already spent 2.01 on average at 50%.

More enemies do create more fuel. One ordinary foe produced 1.21 actively prevented points per correct defense versus 2.09 against four. Average force spent rose from 0.74 to 2.33. Four took 7.23 questions against 4.73 for one. Keep the true prevention total and the existing storage limits. Watch highly accurate Dodge play before adding another cap.

The following comparison equalizes starting Faith across classes. Each has 1,344 regular Hard supported-boss starts at the same seven stops through level 10. These comparisons isolate the chain before Second Wind unlocks. Question and HP figures describe wins.

| Hero | Wins | Mean / median questions | Ending HP | Role to preserve |
|---|---:|---:|---:|---|
| Future Warrior | 97.5% | 28.21 / 27 | 26.32 | Reliable tank and shield capacity |
| Prodigal Son | 99.3% | 18.43 / 17 | 21.76 | Combinations and fast brawling |
| Archaeologist | 53.0% | 28.97 / 28 | 9.07 | Active decoy and terrain tricks |
| Minister | 88.5% | 25.83 / 25 | 9.94 | Healing, banishment and spiritual authority |
| Bible Scholar | 100% | 16.18 / 14 | 18.04 | Information and sustained control |
| Psalmist | 74.4% | 19.55 / 19 | 7.57 | Songs and continuing group effects |
| Watchman | 89.7% | 23.75 / 23 | 14.76 | Delayed, directed retaliation |

These are scripted strategies. The Knight's durability and Daniel's speed remain distinct here. The table cannot establish that Drubles is the strongest counterfighter under expert play. Keep his expertise in choosing where to direct force. He is entirely solo, with no helper, travel companion or party targeting dependency. The [old Scholar proposal](../Hero_Specialties_and_Level_Choices.md#what-each-hero-learns-today) used Watchman for a possible Observant Dodge and Scan specialization. Reserve The Watchman for this class and consider Observer if that specialty returns. No shipped class needs renaming.

## Progression for discussion

| Level | HP | Fresh / max Faith | Chain cap | New or improved choice |
|---|---:|---:|---:|---|
| 1 | 17 | 5/8 | 3 | Hook Strike free, power-punch Block free, Stand Firm 2, innate Burden Bearer and Conviction |
| 2 | 20 | 6/10 | 3 | Altar Call 3. One physical slam and kick, combined base 3/4/5/6. Interrupt a surviving eligible preparation once. |
| 3 | 23 | 7/11 | 3 | Watchman's Warning 3 for three enemy phases. Reveal actual concealed intent, +1 check, shared reduction 1 each phase or 2 from three links. |
| 4 | 26 | 8/13 | 3 | Going Live 4. Hook on successful cast, three rounds including cast, one extra damage per correct offense and one extra eligible defensive Faith. Miss shortens duration. |
| 5 | 29 | 9/14 | 4 | Mighty Man of Valor 5. Solo 6 or paired 5/3 and resistance-aware stun. Preserve the shared Gift choice. |
| 6 | 32 | 10/16 | 4 | Greater Stand Firm, still 2. Consider the selected full-stop bonus above. |
| 7 | 35 | 11/17 | 4 | Wrecking Ball 6. Primary 3/4/5/6, adjacent 1/2/3/4, lower Guard by one at three links. |
| 8 | 38 | 12/19 | 4 | Unshakeable costs 5 Conviction. Correct answer prevents up to 8 across the phase and returns up to 4 per source actually stopped by this pool. |
| 9 | 41 | 13/21 | 5 | Gates of Gaza 6. Shared 10 HP structure for three enemy phases or Hurl 5/3 with temporary shield removal. |
| 10 | 44 | 14/22 | 5 | Pillars of Strength 7. Targeted area, next available R+3. Damage below. |
| 11 | 47 | 15/24 | 5 | Iron Grip passive, provisionally 35% physical restraint resistance, 60% at four links. Verify real eligible effects before keeping it. |
| 12 | 50 | 16/25 | 5 | Greater Conviction. Sixth link adds 2 to the next landed Hook and spends one. Keep it distinct from offensive storage. |
| 13 | 53 | 17/27 | 6 | Second Wind. Manually reserve, redirect, release once or cancel. |
| 14 | 56 | 18/28 | 6 | Greater Altar Call, still 3. Add 1 slam damage, ignore one Guard for connection and refund up to 1 Faith once on a kill. |
| 15 | 59 | 19/30 | 6 | The Spirit of the Lord, 12 Faith and 5 links once. Three offensive actions and three enemy phases tracked separately. |

**Stand Firm** uses normal Block. Return half the selected attack's actual Block prevention, rounded down, minimum 1 for positive prevention, maximum 4 before the two-link +1. **Hook** stays the free ranged weapon attack. All multi-hit moves use one question, one normal Faith award and a single primary upgrade. Retain per-target Guard, original critical thresholds, Soak, evasion, cover, wards and status resistance. Valor, Ball, Hurl and Pillars all function on a single enemy. Never redirect absent secondary damage to the primary.

| Pillars | Primary | Each secondary | Four-target printed total | First offensive action clears four |
|---|---:|---:|---:|---:|
| Easy | 2 | 1 | 5 | 0.0% |
| Medium | 3 | 2 | 9 | 0.0% |
| Hard | 4 | 2 | 10 | 0.0% |
| Very Hard | 5 | 3 | 14 | 0.4% |

These are base totals before gear, criticals and the single primary charge. Each row uses 1,152 regular starts at levels 10–15. Keep temporary barrier destruction and independent reduced stun checks on survivors. A 0% opening wipe still leaves a useful four-target shield breaker. Watch Valor competing with Altar Call in duels and Ball competing with Hurl. Give each forecast a clear purpose. Guard reduction, temporary barrier removal and interrupting a preparation should look different. If Iron Grip has no real targets for a reach fighter, fold the level into an existing move.

**Greater Altar Call.** The [dedicated level 14–15 comparison](Pass3/Call.md) found that favoring Call with Block shortened wins from 12.73 to 11.18 questions against Hook with Block, while average ending Faith fell from 28.09 to 15.18. The supported boss saved less than a question on average across profiles. Keep the 3-Faith price. A fully charged Call occurred in only 72 of 5,760 Call-first fights with Block and 205 of 5,760 with Dodge preferred. At regular accuracy against supported bosses the figures were 0 and 28 of 384 respectively. Put the voice, lift and satisfying impact in the standard version. Save the white-hot chain and surrounding reactions for a rare flourish. Never make intentional misses the only practical way to see the core animation.

**Spirit** declares before a normal Hook question. Keep +3 Hook, basic Guard bypass with Soak, −2 eligible physical costs to a minimum of 1, 30% physical reduction and the proposed minion stun chance. Its passive mitigation cannot fill either bank. In 192 fresh regular level 15 supported-boss starts, saving links and Faith reached Spirit **92.7%** without recovery and **92.2%** with 8 reserved. With 8 reserved, mixed spending reached it just **1.0%**. Show the choice when offering Unshakeable. A discount is unnecessary on this evidence.

## What to settle before building

1. Keep the 50% chain and full Stand Firm credit. Compare the selected full-stop upgrade against the proposed cap using player-facing examples.
2. Choose whether the reservation should be 6 or 8 and whether to adopt the two-deposit safeguard. Decide whether the photograph should remain rare in short duels.
3. Confirm active Dodge and Unshakeable credit, the post-spend four-link check and the swarm attribution rule. Then run targeted checks on failed primaries with landed secondaries, cover, consecutive phases across initiative changes, cancellation feedback, save boundaries and competing Faith reservations. Review the interrupted and lethal Altar Call cases separately.
4. Only after design approval consider a private prototype. Follow the [presentation and special-edition brief](Presentation.md). Preserve the supplied Christian preacher, crane operator, broadcaster, husband and father, his family photograph and the campaign art style. His God-given strength powers every feat. Keep the punch entirely cinematic. Every new or modified window supports Arrange UI. Register exclusive content through an optional catalog, retain the six serialized IDs and keep standard saves and packages separate from special content.

The prior campaign remains untouched. No art, model, voice, cinematic, build, save migration or release is part of this review. Egypt improvements remain on the backlog.
