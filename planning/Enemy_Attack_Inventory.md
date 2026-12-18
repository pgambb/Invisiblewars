# Enemy attack inventory by board

| Board | Ordinary enemies and patrols | Boss or special encounter |
| --- | --- | --- |
| Genesis | Warrior (sword), Bowman (bow), False Prophet (scepter), Future Thug (shock baton) | Fallen Angel (sword) |
| Noah | Possessed Firebrand (torch), Pitch Bearer (vessel), Possessed Overseer (staff). The approved Possessed Hewer, Rope Cutter and Scaffold Wrecker use their two existing weapon sets each. | Cinder Herald (demolition axe) |
| Abraham | False Guide (crook), Camp Infiltrator (knife), Ravine Ambusher (axe) | False Witness (sword). Borrowed Face has a separate disguise reaction. |
| Jacob | Possessed Scout (work knife or rope hook), False Messenger (crook), Shepherd Ambusher (axe), Armed Infiltrator (sword and shield) | Sower of Strife shares the Cinder Herald rig. Wrestling the Angel is a question trial and has no damaging weapon strike. |
| Joseph | Possessed Scout, False Messenger, Shepherd Ambusher and Armed Infiltrator share Jacob’s four loadouts. | Grief Bearer shares the False Witness rig. |
| Moses | Egyptian Guard (spear and shield), Egyptian Archer (bow), Egyptian Chariot (mounted rush). Recruited patrols also fight from chariots. | Last Camp Commander (khopesh). Lucifer’s crossing strike is a story animation. |
| Wilderness Pursuit | Tablet Keeper (axe), Spring Runner (crook), Serpent Lookout (axe), Grape Porter (knife), Sandal Runner (knife), Striped Shield (sword and shield) | Twin Captors retain their paired strike and covering guard. The Accuser of Nebo shares the Fallen Angel rig. |

## How the rigs are shared

The Wilderness runners use the campaign bodies with colored baldrics, belts and carried gear. Their attack poses come from the same weapon motions as their base rigs. Jacob and Joseph use the same attack assets directly. The Scout reuses the approved Rope Cutter equipment, switching to the hook at level 3. The animation selection leaves each enemy’s encounter rules, Fear skills, rewards and HP under its existing definition.

The Blender render script reads each equipped model, poses its arms, and measures the striking edge in the contact frame. Unity uses that point to close the distance to the hero for a melee hit. Archers launch from the projected bow grip. Egyptian chariot contact uses the front of the horse while its legs and wheels move. Reduced motion suppresses the cross-screen rush. Hazard effects and the Twin Captors keep their own presentation.

The sources are [campaign_attacks.py](../art/blender/campaign_attacks.py), [wilderness_runners.py](../art/blender/wilderness_runners.py) and [hewer_equipment.py](../art/blender/hewer_equipment.py). To change an outfit, edit the dressed rig or its material and prop setup before rendering. Reuse a contact clip only when the new outfit keeps the same striking reach. Rerender after changing weapon length or grip position.

## Cast render quality

Campaign enemies, freed villagers and angels use 384-pixel Blender renders with eight-sample antialiasing for board and combat sprites. The Grove Spirit retains its 512-pixel frames with 32 lighting samples. The December cast pass checked 737 updated frames for visible silhouettes and framing, verified the campaign weapon-contact coordinates, and loaded every refreshed texture through Unity Resources before building the Windows player.

## Pending melee animation

- [ ] **Spirit of the Grove.** Move the spirit within arm's reach of the hero. On the backswing, lengthen its sharp nails into a demonic black claw, then rake the claw across the hero.

## Windows verification

The standalone combat-stage checks exercised 38 board and opponent combinations at 1280 × 720 and 2560 × 1080. Each strike had to load its frames, deliver one impact callback and return the attacker to its starting position. For the new melee clips, the check compared the rendered weapon contact coordinate with the hero at impact. Each board also ran a blocked attack with reduced motion. These checks cover ordinary strikes; individual Fear move combinations were outside this pass.
