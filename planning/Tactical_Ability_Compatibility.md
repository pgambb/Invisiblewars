# Campaign tactical ability audit

> **Campaign update through v0.0.0.63.** Eligible map contacts enter tactical combat directly. Chapter encounters retain their own resolution rules and share the command flyout. The Classic selector and paginated skills drawer were retired. Trap costs 6 Faith and requires an eligible non-boss target in tactical combat.

Baseline c42ff8c6 and 759f1426. Compared CombatActionBar, CombatAbilityControls, TabletopCombat, TabletopPowers, HeroOccupation, AdvancedHeroSkills, SpiritGifts, TabletopAid and TriviaBattle against TacticalActions.Options, Resolve and the tactical dock. Costs below are Faith. Unless specified, abilities have no separate cooldown and require a living eligible target. The normal action and shared defense each resolve once per phase.

## Before correction

The Scholar's first two actions were absent from the offensive list. The only offensive spell offered was Call Fire Down at level 4. Defense filtered Rebuke until level 2. The prototype never called the campaign utility, mastery, readiness or gift menus. Simply exposing their old callbacks would mutate a separate combatant and risk changing turns or charging twice.

| Class | Working in tactical combat | Missing, filtered or requiring an adapter |
|---|---|---|
| Future Knight | Sword of Truth 2, adjacent Cleave 4, shield Block, Parry, Brace 3 at 5 with next timer penalty | Lay on Hands 4 at 3 once per board, Double Strike 8 at 2 sustained then readiness at 6, Sword of Truth II 7 at 5, Riposte and Driving Strike |
| Bible Scholar | Staff Block, Steady Mind 2 then 3 at 2, defensive Rebuke 3 filtered, Call Fire Down 8 at 4 | Discernment 3 on either question, Scriptural Rebuke 3 on offense or incoming interruptible Fear, Discernment II 4 at 3 once per encounter, Scan Weakness, Cross-Reference, Word of Power 8 at 5 |
| Minister | Take hit, Dodge, Light Shield 1, Greater Shield 6 at 5, Rebuke Darkness 3 against dark foes, automatic lethal intervention and resurrection check | Healing Prayer 4 then 6 at 3, Blessed 4 at 3 once per fight, armed Divine Intervention 4 once, Deliverance, Offering, Prayers of the Righteous 12 at 10 once per fight |
| Archaeologist | Trap 6, melee Disarm, Fieldcraft 3, Whip Guard 4 at 5 | Guided Survey 2, Expose Weakness 3 and ready II 5 at 6, Summon Treasure 4 at 3 once per board, Improved Fieldcraft 6 at 4, Fault Line, Improvised Weapon, Shattering Lash 7 at 5 |
| Prodigal Son | Flurry 2, Braced Block, Parry, Shield Bearer 1, automatic Call for Aid offers, summons 1 once per round, no replacement, Sword orders, Shield assignments, Team Up 4 at 2, Triple Team Up 6 at 4, Faithful Servants at 15 once, Redirect 2 | Press the Attack and Hold the Line cost 2 total and were incorrectly gated by later power levels. Disrupting Blow 2 at 5 or 10, Breaking Strike 8 at 8 or 10. Redirect at 5 or 10 follows the defensive path. |

All classes retain basic strike, block or take hit, eligible dodge and counter. Melee parry restrictions come from TabletopParry. Companion combinations need living participants. Shared questions award Faith once. Tactical area actions already defined in Affected are distinct from ordinary single-target powers. Altar protection, scripted bosses, chapter trials and objective actions stay on their dedicated paths.

## Advanced choices

First choice at 2, counterpart at 4 via AdvancedSkills.LearnedAt. Riposte stores shield protection, Cross-Reference checks three distinct tiers, Deliverance follows a cure, and Eye for Stone is a search passive. Driving Strike requires Hard or Very Hard and risks 1 damage. Offering trades up to 2 earned Faith. Fault Line costs 3 before the first question. Improvised Weapon consumes eligible ammunition. Scan costs enemy level + 6 (boss 11), requires readiness and is once per encounter. Scholar prepays four actions. Other users reserve capacity. The two aid upgrades appear on the appropriate passive offer.

## Gifts and captures

One chosen gift from level 5. The prototype only offered a direct Miracle reaction. Word of Wisdom costs 10 on an open eligible question. Interpretation of Tongues costs 10 for one random effect. Each remaining gift costs 12. Knowledge and Healing last four questions, Faith suppresses offensive Fear, Prophecy permits one retry, and Working of Miracles reserves capacity until dismissed or triggered once. Discerning Spirits blocks one chosen move on the selected foe and enables scan. Divers Kinds of Tongues captures one eligible readied action once per encounter. SpiritGifts.CanCapture excludes None, Chain Snare, Water Wave, Gather Dread, both player stuns, Cover Weak Spot and Break Concentration. Reuse the existing capture damage, time, choice, Faith, healing and world-effect rules. No shared question should pay a multi-target award per enemy.

## Implemented in the tactical dock

The dock now has two rows regardless of skill count. Attack or the ordinary defensive response is ready by default. Select a learned action, select a model or plate, then choose a question. Cancel restores the ordinary action. Immediate abilities use their existing activation rules. Equipment and supply use still go through the campaign Pouch. The Construct does not spend campaign items.

| Class | Tactical access and targeting |
|---|---|
| Bible Scholar | Discernment and II modify a single question. Both use an eye emblem. Rebuke resolves against the chosen opponent. Fire affects the formation. Word of Power is single target. Scan is offered on readiness and Cross-Reference remains passive. |
| Future Knight | Sword of Truth and its power upgrade target one foe. Cleave adds an adjacent foe. Sustain Double Strike at early levels or accept a readied follow-up at later levels. Lay on Hands targets self. Brace modifies shared defense. Driving Strike and passive Riposte use the learned progression. |
| Archaeologist | Survey adjusts difficulty. Expose Weakness and its upgrade target one enemy. Trap costs 6 Faith once per question and targets eligible non-bosses. Damage cancels a pending action or stuns an enemy that already acted. The usual Faith reward applies once. Fieldcraft deploys a 6 HP decoy. A direct strike can be diverted at the usual adjusted 45% chance (65% on correct Block). At level 4 the same button offers a steel plate from the next round, reducing damage by 1 to a minimum of 1. Destruction releases the reservation. Two full rounds must pass before rebuilding. Summon Treasure uses campaign loot. Improvised Weapon consumes selected ammunition when starting the question. Fault Line costs 3 Faith once per tactical encounter. A correct answer rolls the displayed chance to make one non-boss target miss its next action. It deals no direct damage. Disarm, Whip Guard and Shattering Lash retain their distinct windows. |
| Minister | Prayer heals on a correct attack. Blessed grants temporary health. Intervention can be armed. Deliverance selects a condition. Offering spends earned Faith. Rebuke Darkness prioritizes dark enemies. Prayers of the Righteous targets one enemy. Light Shield and Greater Shield are defensive choices. |
| Prodigal Son | Call for Aid remains a passive trigger. Normal and upgraded offers appear in the skill list. Orders assign Sword and Shield. Team attacks require live companions. Flurry can split. Breaking Strike, Redirect and Disrupting Blow use the class paths. Faithful Servants remains automatic. |

The Gifts flyout uses the chosen gift. Wisdom is activated on an open campaign question. Discerning Spirits selects from the targeted combatant's loadout. Captures use the readied move. The plate shows locked Faith separately from usable Faith. Gift availability and ordinary costs come from the existing rules.

## Board checkpoints and tactical tests in v0.0.0.63

Loading a board-start save clears only that board's interrupted attempt before creating the question decks. Completed boards retain their exclusions. Joseph's post-battle epilogue checkpoint resumes without a reset. Cleanup runs on load even after an abnormal exit.

Fault Line starts at 40%, 55%, 70% or 85% by tier. Add three percentage points per hero level above the target or subtract three per level below it. Apply enemy role and rank modifiers and clamp to 10–95%. Construct checks covered both initiative orders across 40 seeds. Campaign pacing still needs player review.

## Verification

Unity Editor runs with isolated campaign fixtures and no player save selected. The review gallery is in work/balance-v2/visual-review/Commands.html.

- Checked 16 HUD scenarios at 1280x720, 1920x1080 and 2560x1440, including four against four, overlap, text overflow, highlighting, and model and plate selection.
- Verified flyout wheel scrolling, category replacement, repeat-button dismissal, bounds with the dock at opposite corners, and Arrange UI save and reload.
- Exercised nine skill cases across all five classes with cost and single reward assertions. Checked area versus single-target damage, both Discernment modifiers and Working of Miracles reservation and release.
- Recorded Minister and Prodigal Son campaign victories. Verified settlement of health, Faith, armor wear and exactly one map contact per encounter.
- Coverage is representative. It does not exhaust all combinations of advanced choices, captured moves, chapter-specific encounters or rare passive rolls. The recordings are automated editor playthroughs. Prior campaign balance data and player saves are unchanged.
