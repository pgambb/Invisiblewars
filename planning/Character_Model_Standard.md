# Character model and animation standard

Read this before creating, replacing, exporting or integrating any hero, companion, enemy or creature model. This is the shared acceptance standard; character-specific designs can vary without bypassing it.

## Shared presentation

Use class-specific visual signatures when authoring new abilities. Future Knight uses brilliant white and cyan cutting light and supernatural strength. Prodigal Son uses amber, physical impact and angelic intervention. Archaeologist uses earth, dust, mechanisms and terrain. Bible Scholar uses violet, white and gold biblical manifestations. Minister uses heavenly gold, radiant crosses, Scripture and spiritual authority. His Rebuke Darkness is a stationary declaration from the Bible with an outward palm.

- Keep editable Blender sources and reproducible export scripts. Preserve the approved character identity, equipment and proportions across map, battle, team-up and special-action clips.
- Use transparent actor renders with a consistent camera, reference scale and projected ground origin. Never recenter individual frames around their changing silhouette. Leave room for weapons, wings, sacks and effects.
- Scale creatures deliberately relative to the human reference. Check both battlefield and map-marker readability. A distinct creature needs its own appropriate anatomy and movement, not merely a recolored human.
- Keep every Unity asset with its matching metadata. Preserve existing GUIDs when updating assets.

## Battle bounce and idle stance

All combat actors need an intentional idle/guard presentation and a still fallback. The shared standard is grounded movement, not an identical animation for every character.

- Grounded actors transfer weight through articulated knees, hips, chest and arms. Keep planted feet in contact with the ground; use deliberate toe pivots where appropriate. Do not simulate the battle bounce by moving or stretching the entire sprite up and down.
- Match personality and equipment: boxer guard, shield-bearing weight transfer, staff stance or a creature's crouch. Flying actors use an appropriate flight loop instead of a planted stance.
- Preserve the approved timings documented in [Combat Guard](Combat_Guard.md). New actors may use a different justified cadence; they must loop cleanly without foot sliding, frame jumps or equipment popping.
- Integrate the idle through the shared battle playback system. A looping standalone art preview does not prove campaign integration.
- Attacks, warnings, hits, abilities, stun, defeat and departure take priority over idle. Resume the correct guard only when the action and actor state allow it. Dead, escaped or departed actors must not resume attacks or idle.
- Respect pause/menu behavior and reduced-motion settings. Reduced motion uses the still fallback. Animation must not draw combat RNG, consume turns or change damage timing.

## Action coverage and identity

- Supply the actions required by the actor's role: arrival, idle, travel, attack, hit/reaction, defeat or departure, plus applicable defense, skill and team-up clips.
- Use the same approved model and equipment in ordinary attacks, two-person and triple team-ups, defensive reactions and exit animations. Check every equipment variant that can select another clip set.
- Preserve authoritative contact events and combat outcomes. Choreography may illustrate an outcome but must not independently apply damage, theft, status effects or rewards.
- Shamar retains his normal shield bash with his stave across his back. Angel arrival/departure must use the approved beam presentation where applicable.

## Required review before live replacement

1. Inspect source/export integrity, frame counts, transparency, framing, ground contact and loop seams.
2. Review in graphics-enabled Unity at battle and map scale, in day and night lighting. Check contact shadows, facing, equipment clipping and formation overlap.
3. Exercise idle-to-action-to-idle transitions, hit and status interruptions, reduced motion, pause, death and departure. Check team-ups when applicable.
4. Verify rules with isolated data and preserve player saves/settings. Clearly distinguish a presentation demo from a live campaign integration.
5. Keep a review recording or screenshots and record remaining gaps. Obtain the requested visual review before rolling a new creature design out to the wider roster.

See [2.5D battlefield](Battlefield_2_5D.md) for stage and render conventions and [Combat Guard](Combat_Guard.md) for existing rigs, playback and reproduction commands.
