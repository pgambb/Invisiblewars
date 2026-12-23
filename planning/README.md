# Invisible Wars planning

Reviewed 21 December 2026 against campaign v0.0.0.60 (44139879). Start here for open work. The [archive](Archived/README.md) preserves earlier decisions, implementation notes and test results. Checkboxes in those records describe their original builds.

## Active delivery queue

See [current priorities and follow-ups](Delivery_Priorities_2026-12-22.md), including the [Swinging Log overhaul](Archaeologist_Log_Overhaul.md) and [Spear of Jesus overhaul](Spear_of_Jesus_Overhaul.md). Both new briefs are queued; the Spear request includes one-use consumption and +2 on the next hero attack.

## Decisions for Peter

| Priority | Decision | Suggested next step |
|---|---|---|
| Scholar review completed 22 December | [Scholar balance report](Scholar_Balance.html) covers 59,400 editor fights. Keep the live Scan cap for now. | Check the False Witness with real campaign gear and travel attrition. Reproduce with TriviaBattle.ScholarBossTrials, ScholarTrials and ScholarSupportQA, then run tools/scholar_trial_report.py. |
| Next progression pass | Which [class specialties](Hero_Specialties_and_Level_Choices.md) should become permanent choices? Should [gear](Equipment_and_Progression.md) receive traits at levels 5, 7 and 9? | Trial the Prodigal Son's defensive and offensive branches first. Keep existing +4 gear valid. Decide separately whether +5 should be cosmetic. |
| After an economy playtest | Should the merchant offer a [16-silver upgrade and additional consumables](Item_Drop_Rates.md)? | Compare silver after repairs, provisions and rest on fast and combat-heavy routes first. |
| Later | Which [Minister and Scholar altar abilities](Archived/World_Fear_and_Gather_Dread.md#class-ideas-for-later-review-only) should move forward? | Revisit after testing altar defense. The earlier boss pursuit idea was superseded by the spirit swarm. |

## Next playtests

- **Campaign combat.** Compare Trap at 6 Faith with normal attacks and Cleave across fresh Genesis routes. Check Bowman pressure and the Prodigal Son's survival, including the Fallen Angel. Test the shared flyouts, whip reach, reactions, controller focus and disabled reasons in formations, boss and special encounters. [Ability coverage](Tactical_Ability_Compatibility.md) ? [Construct scenarios](Tactical_Encounters.md) ? [earlier balance questions](Archived/Combat_Balance_Review.md)
- **Fear and defense.** Verify the False Prophet, higher-tier projectiles, Bleeding, interrupts, special effects, cleanse and captured abilities in the campaign. Confirm the Scholar can select a second Discernment target. Review [enemy moves](Enemy_Fear_Skills.md), the [earlier gap list](Archived/Enemy_Fear_Skills_Implementation.md), [odds and skill rules](Game_Master_Enemy_and_Skill_Guidelines.md) and [minion pacing](Minion_Fear_and_Progression.md). Check [Spirit of the Grove's claw attack](Enemy_Attack_Inventory.md) in motion.
- **Map and rewards.** Test [inn recovery, the merchant and equipment](Sanctuary_Items_Implementation.md) with mouse and controller, including an inn after a patrol fight, an exhausted quiz pool, a declined Fish Coin and a full-health visit. Recheck starter supplies on older saves, victory swaps and reloads. Verify [altar defense](Altar_Siege.md), swarm timing, sound and Gather Dread.
- **Campaign pacing.** Review [Noah](Noah_Valley_Exploration.md), [Abraham](Abraham_Valley_Exploration.md), [Jacob](Jacob_Valley_Exploration.md), [Egypt](Egypt_Through_the_Sea_Exploration.md) and [Wilderness](Wilderness_Art_and_Animation.md) routes, night pursuit, landmarks and audio. Test underleveled heroes and [later enemy mixes](Enemy_Spawns.md) before choosing dynamic scaling. Include Joseph's household debrief and Wilderness entrance in save tests.
- **Art and audio.** Watch [equipment variants](Battlefield_2_5D.md) and [combat stances](Combat_Guard.md) for clipping and contact. Use [Elias](Elias_Vale.md) and the Fallen Angel as references. Listen through the [five recorded stories](ElevenLabs_Voice_Direction.md) for pronunciation, emotional delivery and clip boundaries. Verify [prologue ? origin ? Genesis](Opening_Character_Stories.md) and Genesis ? Noah without replay or a blank screen.

## Release and references

- [Windows release and proposed installer](Release_Versioning.md) ? [Roadmap](Invisible_Wars_Plan.md). Before wider testing, check an unaided first run, tutorial needs, save upgrades and a fresh Windows launch. Keep automatic updates, signing and multiplayer as separate decisions.
- [Campaign growth to 15](Campaign_Growth_to_Level_15.md) ? [older comparison tool](Combat_Balance.html) ? [live tactical settings](TacticalBalance.json). Historical trial results predate the latest Trap price. Keep generated reports, simulation inputs and build settings at their tool paths.
- [Mandatory KJV standard](KJV_Trivia_Standard.md) ? [SQL library workflow](../tools/question_library/README.md) ? [bank audit](Question_Bank_Audit.md) ? [published expansion](KJV_Expansion_2026-12-20.md). Continue checking coverage by board, tier and format. Preserve the editable origin scripts and voice direction files used by the content tools.
- Deferred tooling includes the [Blender utility and UI authoring requests](Archived/Battle_UI_And_Asset_Improvements.md). Carry forward any unverified checks when that work resumes.

- [Character model and animation standard](Character_Model_Standard.md): shared requirements for all actors, including grounded battle stance loops and action transitions.

- [Adventure map standard](Adventure_Map_Standard.md) and [complete redesign brief](Adventure_Map_Architecture_Brief.md): standing guidance for future maps; deferred investigation, Genesis first, after Future Knight/Cleave refinement.
- [Genesis map architecture assessment](Genesis_Map_Architecture_Assessment.md): completed investigation, source findings, compatibility boundaries and proposed sandbox-to-Genesis implementation phases.
- [Genesis map implementation progress](Genesis_Map_Update.md): shared road geometry and current validation; remaining environment and layering work.
- [Eden ambient wildlife foundations](Eden_Wildlife_Architecture.md): terrain classifications, habitats, anchors, independent flight paths, depth and exploration-safe activation; full wildlife behavior remains deferred.
