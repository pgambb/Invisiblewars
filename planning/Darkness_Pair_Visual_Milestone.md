# Original darkness pair — visual milestone

23 December 2026. Work started after release 80. Interrupted temporarily by Peter's map-walking defect and confusing Fear damage-label report; those take priority. Existing campaign creature selection remains unchanged pending review.

## Original sources and scope

`art/blender/darkness_creatures.py` constructs two original rigid-weight armatures, with ten named editable actions each. Sources: `DarknessUncleanSpirit.blend` and `DarknessRoaringLion.blend`. Fixed 384×384 transparent frames use a shared orthographic ground origin. No existing human mesh is recolored or reused. Exports live in `Assets/Resources/DarknessCreatures`, with Unity metadata.

- **Unclean Spirit:** Revelation 16:13–14 is the supplied inspiration for the frog-like form. Obsidian/violet skin, angular ridges, orange eyes, throat energy and tongue choreography are artistic interpretations. Intended minion/lieutenant role: corruption, disruption and altar pressure. Existing altar siege already has three spirits, shared defense and altar damage rules; the new model must not independently change them.
- **Roaring Lion:** 1 Peter 5:8 supplies the adversary/lion comparison; this is a fictional manifestation, not a claim that Scripture describes this physical creature. Original feline skeleton, muscular shoulders, four paws, layered mane, crimson eyes and articulated tail. Intended lieutenant role: pursuit and physical pressure.

Clips: Idle, Walk, Attack, Roar, Pounce, Hit, Stun, Defeat, Appear and Vanish. Dissolution/arrival alpha and vapor are presentation effects to be layered in Unity. The initial art does not introduce damage, Fear prices, statuses, spawn thresholds or new AI rules.

## Required next steps

Review source/alpha/framing/ground-contact integrity, then produce the graphics-enabled Unity day/night and map-scale movie. Check action priority, paused/reduced-motion behavior, hit/stun interruptions and terminal defeat. Obtain visual review under Character_Model_Standard.md before live replacement. Then integrate the approved Unclean Spirit with altar/night encounters and the lion with a separately validated lieutenant encounter profile. Preserve Pilferer mechanics, saves, tactical limits and turn-based patrol movement.

## Completed verification before release 81

The graphics-enabled Unity review produced `work/darkness-creatures/DarknessPair.mp4` (1,212 frames), showing both creatures and all ten clips in day/night lighting and at map scale. Asset verification passed for 324 transparent frames, twenty editable actions and 192 planted idle-foot checks. This is isolated art playback, not live encounter integration. Action interruption, pause/reduced motion and terminal-state integration remain to be checked before activation.

The intervening Eden walking fix passed `work/eden-walking-acceptance.log`: a 3.79-unit road takes 1.60 seconds with six walking poses; pause, progressive visibility and Grove-to-boss presentation handoff passed. Fear spending no longer appears in the special-result sentence; powered damage uses the attack name instead of the misleading Fear label. No combat costs or damage calculations changed.
