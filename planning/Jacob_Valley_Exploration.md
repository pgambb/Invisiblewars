# Jacob | The False Charge

## Eden and Noah exploration requirements

**Current status.** Jacob now uses the shared hourly exploration controller in the campaign. Nine new 1600 by 900 terrain paintings fill the three-column, three-row board. The numbered textures start with Region0 in the southwest and end with Region8 in the northeast.

| Feature | Check in the playable chapter |
| --- | --- |
| Terrain and camera | Build nine separately painted adjoining regions, each at original-board scale. Run a road across each used seam at game zoom. Start at maximum zoom-out, allow zoom in/out, and follow the hero. Choose the start, destination and terrain for each chapter individually. Jacob starts in the central household camp. |
| Exploration | Roll for movement, click adjacent road spaces in either direction, then press Proceed. Allow partial rolls and End Turn. Reveal cloudy road fog when the token actually travels. Previewing, undoing or zooming must preserve the fog. |
| Time and Fear | Advance one hour per traversed space. Dawn runs 04:00-06:00, daylight 06:00-18:00, dusk 18:00-20:00 and night 20:00-04:00. Accrue one World Fear per hour and two during night hours. Test both boundaries during multi-hour actions. |
| Field actions | Search once per space. Search, prayer and fasting take one hour and end movement. Rest takes four hours, tent camping eight. Resolve patrol movement hourly and award the earned fraction of interrupted rest, rounded down. Retain altar construction and interruptions. |
| Roads and encounters | Move patrols before the roll and let them intercept on roads. Allow a stationary enemy to be passed while movement remains. Engage it when the turn ends there. Verify limited wandering, nighttime encounters and thief pursuit on Jacob's road graph. |
| Discoveries | Offer Stay or Pass at the inn (four silver to stay). Randomize chest sites among eligible empty spaces at board setup. Offer Search or Pass, retain opened chests, and verify trapped-chest resolution. Hidden ground traps reveal and snap only when the hero ends the turn there. |
| Chapter continuity | Enter from Abraham, preserve the Jabbok offer and its permanent reward, defeat the Sower of Strife, and proceed to Joseph. Check restart and a pre-upgrade save. |

The first playable verification should cross a terrain seam, backtrack, and reach dusk and night by walking. A second check should camp across dawn and confirm the patrol and Fear results. Chapter-specific Fear effects and boss abilities keep their own eligibility rules.

## First route blockout

[Open the nine-region route drawing](Jacob_Route_Blockout.svg). North is at the top. Hover over a stop in a browser to see its existing campaign identifier. The drawing is a layout for painting and scene generation. It is independent of the Windows build currently under test.

The player begins among Jacob's tents near the center. Two parties passed through before dawn. One carefully separated its gift herds and left time between droves. The other moved armed people together and carried a threat. Let the player recognize the difference by seeing tracks, tether lines and the witnesses who used them. A distant party on the ridge belongs to Esau. Give it torchlight after dark and keep it outside the encounter pool.

Genesis describes the divided company, the gifts sent ahead, the family crossing the Jabbok, Jacob alone at night and Esau's embrace. It gives no surveyed road between our stops. The plotted trails, captive messenger and concealed ambush ford are game geography. Jacob's wrestling and the player's optional angel trial are distinct events. [Genesis 32 and 33](https://www.biblegateway.com/passage/?search=Genesis%2032-33&version=KJV)

## What the player discovers

- **Camp to messenger ridge.** Begin close enough to see the flocks, with a baggage train screening the route out. Two openings in the drove lanes make useful return shortcuts after exploration. A genuine drover gives the first clue. At the ridge, a witness repeats the forged threat.
- **The fork.** The northern ravine offers good sightlines across switchbacks and poor escape options once a patrol enters the cut. The southern pasture gives room to retreat, a paid night camp, and a choice at the reeds. A stone cistern and a broken crossing guide players back toward the bluffs. Both main routes reach the captive's trail.
- **The quiet spur.** From the reeds, three spaces lead through a shallow crossing and still pool to Jabbok Bank. Give the last approach water sounds and one lamp across the river. The player can decline the existing trial, retrace their steps, and finish the chapter. Preserve its questions and permanent reward.
- **The final approach.** From the bluffs, a low chalk descent turns back onto the basin rim. A torn standard and abandoned baggage identify the false company's ford. Jabbok Bank is geographically close on the map, but the bluff between them is impassable. Paint a visible cliff face so the player can understand why. Defeating the Sower of Strife frees the messenger and leads to the brothers' existing reunion.

## Art direction and integration

Paint nine adjoining regions at gameplay resolution. Use low tents, sparse terebinth-like trees, split herds, pack animals, limestone shelves and reed beds. Keep houses, clothing and tools consistent with a pastoral household. Use terrain relief and animal tracks to distinguish the two fords at night as well as by day. Keep crosses between road lines visually explicit, with fog revealing paths only through committed movement.

The route drawing retains all 60 existing Jacob space identifiers. Its 63 two-way links make every stop reachable. The shortest camp-to-boss route is 34 steps via the ravine and 35 via the pasture, before detours or encounters. The first trial visit is reachable in 17 steps. The extra risk on the ridge should come from patroller visibility and exposure rather than a long sequence of compulsory battles.

## Verification and player review

Unity play-mode checks covered entry from Abraham, nine distinct textures and adjoining renderer bounds, all sixty spaces reachable, the 34-step shortest route, three chests including one trapped chest, night thief selection, dawn, planning without advancing time, partial movement, backtracking, ending a turn, and searching a trapped chest. A staged check opened and declined the Jabbok offer, verified it remained available, defeated the Sower of Strife, collected the victory reward and entered Joseph. The checks did not run four angel questions or load a pre-upgrade player save.

Player review should compare the two complete journeys, the cliff separating the two fords, seeing spear lookouts from the roads, and the timing of the first night encounter.

## Terrain art record

Generated each region separately with the built-in image generator, then feathered adjoining edges. Shared prompt: 16:9 painterly biblical RPG terrain of premonarchic Gilead, high oblique bird's-eye camera, afternoon illumination from upper left, olive grasses, pale limestone, tiny landscape features, terrain edge-to-edge without sky, labels or borders. Regional subjects, southwest to northeast by row: chalk descent; wadi shelf and witness stones; two fords divided by a bluff; limestone river terraces; Jacob's household camp; gift droves in pasture; ravine lookout; messenger ridge with a solitary tree; drovers' heights. See [the nine Unity textures](../Invisible%20Wars/Assets/Content/Resources/JacobRegions/).

