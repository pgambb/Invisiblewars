# Original darkness pair — visual milestone

23 December 2026. Work started after release 80. Interrupted temporarily by Peter's map-walking defect and confusing Fear damage-label report; those take priority. Peter approved both designs after release 81. Subsequent local integration is described below.

## Original sources and scope

`art/blender/darkness_creatures.py` constructs two original rigid-weight armatures, with ten named editable actions each. Sources: `DarknessUncleanSpirit.blend` and `DarknessRoaringLion.blend`. Fixed 384×384 transparent frames use a shared orthographic ground origin. No existing human mesh is recolored or reused. Exports live in `Assets/Resources/DarknessCreatures`, with Unity metadata.

- **Unclean Spirit:** Revelation 16:13–14 is the supplied inspiration for the frog-like form. Obsidian/violet skin, angular ridges, orange eyes, throat energy and tongue choreography are artistic interpretations. Intended minion/lieutenant role: corruption, disruption and altar pressure. Existing altar siege already has three spirits, shared defense and altar damage rules; the new model must not independently change them.
- **Roaring Lion:** 1 Peter 5:8 supplies the adversary/lion comparison; this is a fictional manifestation, not a claim that Scripture describes this physical creature. Original feline skeleton, muscular shoulders, four paws, layered mane, crimson eyes and articulated tail. Intended lieutenant role: pursuit and physical pressure.

Clips: Idle, Walk, Attack, Roar, Pounce, Hit, Stun, Defeat, Appear and Vanish. Dissolution/arrival alpha and vapor are presentation effects to be layered in Unity. The initial art does not introduce damage, Fear prices, statuses, spawn thresholds or new AI rules.

## Initial review plan (completed before integration)

Review source/alpha/framing/ground-contact integrity, then produce the graphics-enabled Unity day/night and map-scale movie. Check action priority, paused/reduced-motion behavior, hit/stun interruptions and terminal defeat. Obtain visual review under Character_Model_Standard.md before live replacement. Then integrate the approved Unclean Spirit with altar/night encounters and the lion with a separately validated lieutenant encounter profile. Preserve Pilferer mechanics, saves, tactical limits and turn-based patrol movement.

## Completed verification before release 81

The graphics-enabled Unity review produced `work/darkness-creatures/DarknessPair.mp4` (1,212 frames), showing both creatures and all ten clips in day/night lighting and at map scale. Asset verification passed for 324 transparent frames, twenty editable actions and 192 planted idle-foot checks. This is isolated art playback, not live encounter integration. Action interruption, pause/reduced motion and terminal-state integration remain to be checked before activation.

The intervening Eden walking fix passed `work/eden-walking-acceptance.log`: a 3.79-unit road takes 1.60 seconds with six walking poses; pause, progressive visibility and Grove-to-boss presentation handoff passed. Fear spending no longer appears in the special-result sentence; powered damage uses the attack name instead of the misleading Fear label. No combat costs or damage calculations changed.

## Approved gameplay integration — 23 December 2026

Peter approved both visual designs, then approved independent RPG-style spawns during night, unnatural darkness and active Idol events. The released build remains 81; this integration is subsequent local work.

- One spawn check per completed board turn (not per space, clock tick, question or combat round). Night/unnatural darkness: 15%; active Idol: 25%, including daylight. Overlaps use 25%, not additional rolls. Maximum two active roaming darkness encounters, separate from existing altar spirits and theft/recovery.
- Spawn valid, unoccupied road nodes outside current graph detection range; exclude protected/story spaces, chests, traps and the altar. Creatures use their own encounter entries, not recolored residents. An isolated seed/turn stream avoids drawing combat or ordinary patrol RNG.
- Initial roster weights: two parts Unclean Spirit to one part Roaring Lion. The lion uses a lieutenant melee/brute baseline; the spirit uses a minion corruption baseline. Shared question handling and encounter damage budgets remain authoritative. The subsequent ability and audio pass is described below.
- The lion pursues along the graph and the spirit wanders one edge per completed turn. Presentation follows the committed path with authored walking frames; pause and reduced motion remain supported. Unengaged roamers retire when both darkness and the Idol are absent. Existing battles continue.
- Boss helpers can use the approved models with deterministic per-contact selection. Preserve exactly two helpers and their established ranks: lieutenant + minion, or two lieutenants. The Unclean Spirit can retain the existing support/healer role; no additional mid-battle spawn roll.
- Altar trio retains Dragon/Beast/False Prophet roles and existing altar calculations; all use the approved frog-like model. Arrival, attack and defeat playback remain separate from combat resolution.
- Existing saves remain chapter checkpoints. No save schema change or player-save rewrite is introduced; within-board creature positions are not added to those checkpoints.

Rules sample: 92/600 ordinary-night checks and 149/600 Idol checks spawned creatures. Duplicate completed-turn calls, cap, graph-distance exclusion, dawn retirement and 600 boss helper rank combinations passed. Graphics playback and CampaignEscortQA passed in `work/darkness-gameplay-verified.log`: continuous map travel, lion attack/stun/pause/reduced idle/terminal defeat, and three spirit defeat sequences. The altar frame scale was corrected against the approved human reference and visually checked. Tests use isolated fixtures and do not write player saves.


## Remaining work

Richer mixed darkness formations remain future work. Current initial playtest tuning includes the bespoke abilities below. Newly committed changes will need a new versioned build; build 81 predates this integration. A move that ends in combat queues its spawn check until exploration resumes; menus, inventory, advancement, story prompts and questions do not trigger the queued roll.

## Ability, audio and rank pass

- Unclean Spirit: Lashing Tongue is its ordinary physical strike. Corrupting Croak restores up to 2 Fear without a trivia question and waits two round advances. Unclean Influence costs 2 Fear, uses the shared defense question and applies the existing two-round Curse (one less Faith recovery) on an incorrect defense. Existing support-role healing, cleansing and empowerment retain priority.
- Roaring Lion: opening Stalk adds 1 Strike; it targets the living combatant with the lowest health fraction. Devour adds 1 base damage against targets at half health or below. Pounce costs 3 Fear and adds 2 damage within the existing shared damage budget. Roaring Fear costs 4 Fear and drains 1 Faith from each living party member only on an incorrect shared defense answer. It inflicts no HP damage. Paid abilities use the existing three-round wait; scripted Rebuke can interrupt them. No generic human weapon specials or shield-banging taunts are assigned to these creatures.
- Ten original synthesized audio cues are generated by `art/generate_darkness_audio.py`, with deterministic sources and matching Unity metadata. Attack, pounce, roar, hit and defeat use the existing effects-volume route. Audio dispatch was checked in gameplay playback; subjective sound quality remains a playtest item.
- Dark minions receive 115% of normal counterpart health. Lieutenants retain existing rank scaling. Fixed the campaign handoff overwriting the lion's lieutenant health. No blanket Guard/Soak increase. See [roster ranks](Darkness_Roster_Ranks.md) for planned Locust/Fallen Angel sub-boss roles and larger rank-2 presentation.

Unity 6000.3.30f1 graphics-enabled acceptance in `work/darkness-ranks-visual.log` passed spawn rules, dedicated combat/rank/resource/audio tests, CampaignEscortQA, continuous map movement, original lion attack/roar/stun/defeat and three altar spirit deaths. These are isolated fixtures and simulation checks, not a substitute for live balance feedback.
