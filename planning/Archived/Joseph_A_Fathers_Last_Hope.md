# Joseph and Benjamin — A Father's Last Hope

Chapter five follows Jacob's return. The playtest implements the two routes, the Grief Bearer encounter, and the dialogue through the brothers' return.

## Story

Famine has emptied the fields of Canaan. In Israel’s household, the grain brought from Egypt is running out.

His sons must return to buy more. But Egypt’s ruler has commanded them to bring their youngest brother, Benjamin. Without him, they will not be received.

Israel—also known as Jacob—fears another loss. Years ago, he was shown Joseph’s bloodied coat and believed his beloved son had been devoured by a wild beast. Now Benjamin, Joseph’s younger brother, must travel into Egypt as well.

Israel has already warned that if harm comes to Benjamin, the sorrow will bring him down to his grave.

But hunger leaves the household little choice. Judah promises to bring Benjamin safely home, and their father reluctantly lets them depart.

What Israel does not know is that the ruler awaiting them is Joseph himself. The son he mourns is alive, governing Egypt beneath Pharaoh. Soon, Joseph will reveal himself to his brothers and send them home to bring their father to safety.

Years later, Israel will place his hands upon Joseph’s sons, Manasseh and Ephraim. Guided in his blessing, he will give the younger, Ephraim, the greater place.

A fallen angel sent from the future has come to prevent that moment.

Its servants move through Canaan in the bodies of possessed travelers, shepherds, and villagers. At wells and roadside shelters, they spread a carefully prepared lie:

“Benjamin is dead. The ruler of Egypt has killed Israel’s youngest son.”

Some claim to have witnessed the execution. Others pretend to have spoken with the brothers. Each repeats the same story, giving one false report the appearance of many independent witnesses.

Their purpose is to make Israel believe he has lost Benjamin as he once believed he lost Joseph. They hope to overwhelm the aging father with grief and bring him to his grave before his sons can return.

If Israel dies now, he will never embrace Joseph again. He will never meet Joseph’s children or speak his blessing over Ephraim and Manasseh.

You have been sent to stop the deception.

Follow the false reports toward Israel’s dwelling. Defeat the spirits holding these people captive, release those forced to spread the lie, and confront the fallen angel directing them.

Benjamin lives. Joseph lives. But their father does not yet know the joy that awaits him.

His sons must be allowed to bring him that truth.

Until they return, stand against the voices that would bury his hope—and silence the blessing yet to come.

## Story end after the boss is defeated
The fallen angel’s disguise breaks. Its borrowed voice falls silent, and the darkness holding the false witnesses releases its grip.

Along the road, frightened people awaken to what they have done. Some remember every accusation. Others recall only the terrible certainty that drove them toward Israel’s dwelling.

Now they turn back.

“The report was false,” they tell those who gathered to hear them. “We did not see Benjamin die.”

You have stopped the deception before its final witnesses could place their lie before his father.

Israel still waits. The famine remains, and his sons have not yet come home. But the enemy will not turn his fear into mourning.

Then, at last, figures appear upon the road from Egypt.

Benjamin is among them.

The brothers bring provisions, wagons—and news their father can scarcely believe.

Joseph is alive.

The son Israel thought lost now rules beneath Pharaoh in Egypt. As his sons repeat Joseph’s words and show him the wagons sent to carry him, their father’s spirit revives.

“It is enough; Joseph my son is yet alive: I will go and see him before I die.”

The household prepares to leave Canaan. In Egypt, father and son will embrace again.

Years later, when Israel’s strength is failing, Joseph will bring Manasseh and Ephraim to his bedside. Israel will cross his hands, placing his right hand upon the younger son, Ephraim, and speak the blessing the enemy sought to prevent.

That moment remains ahead of him.

Because the lie has been stopped, the road to it remains open.

Your work here is finished. Beyond the fading gate, another time awaits—and another place where darkness hopes to turn people from the truth.

## Board layout and artwork

Use a playable size between Noah and Jacob, roughly 36–60 spaces. Aim for approximately 48 in the first layout. Keep Jacob's board as the practical upper bound and vary the branch lengths to fit the scene.

Use an elevated three-quarter view in famine-stricken Canaan. Begin in the lower-left foreground and wind toward Jacob's household in the upper-right distance. Show pale limestone hills, dusty paths, sparse harvested fields, yellowed grass, hardy shrubs, and a streambed with a few shallow pools. The land should still read as farmland and pasture. Cluster stone-and-earth dwellings at the village well, with half-empty stalls, baskets, lightly loaded donkeys, and sheep searching for pasture. Farther along the road, woven tents, modest animal enclosures, and a sheltered courtyard mark Jacob's dwelling.

| Location | Visual and gameplay purpose |
| --- | --- |
| Southern Caravan Road · Start | Tracks from the direction of Egypt, a roadside shelter, and travelers carrying conflicting reports. |
| The Village Well | Worried villagers and water jars surround the first gathering place for false witnesses. |
| Famine Market | Bare stalls, sacks, and abandoned carts create narrow lanes for possessed rumor spreaders. |
| The Divided Road | An exposed field route and a rocky ravine route. The ravine has ambushers and hidden treasure. |
| Shepherds' Rest | A shaded enclosure, cooking fire, and recovery stop. Freed travelers begin correcting the rumor. |
| The Last Ridge | A rise overlooking the tents where false messengers gather before their final approach. |
| Israel's Outer Encampment · Final square | Open ground outside Jacob's household. The fallen angel intends to arrive among visitors offering sympathy. |

Place the boss arena outside the encampment with the tents behind the combatants. Frame the open ground with a low boundary wall, a water trough, scattered stones, and a few trees. Jacob stays out of the fight. Use dusty gold, faded green, warm brown, and pale stone under a hazy late-afternoon sky. Subtle unnatural shadows signal possession. As the hero frees people and corrects the rumor, use warmer light and calmer NPC poses.

## NPC dialogue and state

Author lines by role and state. Use short pages in the existing dialogue UI. Keep combat and styling as they are.

| State | Dialogue examples |
| --- | --- |
| Before rescue or correction | Frightened civilian · “A traveler swore Egypt's ruler had Benjamin put to death. How much more grief can Israel bear?” Frightened civilian · “Everyone at the well repeats it, but none of them saw it happen. Do you know whether the boy is alive?” Possessed attacker · “Carry the news to his father. Tell him Egypt has taken another son.” |
| After rescue or correction, before the revelation | Freed host · “That voice is gone. I remember the words it made me speak. Please, do not let them reach Israel.” Corrected civilian · “We mistook repetition for proof. I will tell the others the report of Benjamin's death was false.” |
| After the brothers return and testify | “Benjamin has returned, and Joseph lives! Thank you for clearing the road. Their father has heard his sons' own testimony.” “We feared Egypt had taken another son. Now we learn that Joseph has been providing the grain that kept this household alive.” |

- Track possession and rescue or rumor correction separately for each authored NPC, using stable IDs. Ordinary civilians can be corrected without being rescued from possession. Give repeat interactions shorter follow-up lines.
- Persist per-NPC states and a global revelation flag through the campaign save system. Unlock revelation dialogue only after an explicit event in which the returning brothers tell Jacob that Joseph lives. The boss victory alone leaves the flag off.
- Before development, inspect the existing encounter, rescue, story, and checkpoint systems. Use the existing presentation components. Test initial conversations, repeat interactions, rescue and correction, the boss victory before the revelation, the revelation event, and every relevant state after save/load.

## Playtest content

- The 48-space board branches into the exposed fields with a rest stop and the rocky ravine with treasure. Both routes meet before the climb to Israel's encampment.
- The chapter bank contains 32 KJV questions from Genesis 37–50, eight at each difficulty. After a tier runs out, the same-tier fallback can draw on earlier Genesis questions and the Bible-wide bank.
- Saves retain the authored NPC journal even when an unfinished chapter resumes at its board-start checkpoint. After the brothers' revelation, the same save resumes at the household debrief.

## Artwork prompts

Both backgrounds were generated with the built-in image generator.

**JosephCanaan.png**

Generate polished original in-game terrain artwork for Invisible Wars, a broad 16:9 elevated three-quarter perspective pixel-art RPG board. Ancient famine-stricken Canaan under hazy late-afternoon sunlight. Actual path composition for a playable board: a generous dusty road begins at bottom left (around 10% from left, 78% from top), winds toward a settlement and its masonry well at left-middle, through sparse market stalls at center-left, then splits. A spacious upper path goes through harvested pale fields around the center; a lower path curves through a rocky dry stream and ravine near the bottom-middle. Both converge on a ridge at middle-right and end at Jacob's dark woven tent encampment in the upper right, visible at 85% from left and 30% from top. A shaded shepherd shelter along the upper route, scattered olive-like trees, sparse sheep and lightly loaded donkeys, yellow dry grass, pale limestone, warm brown stone and plaster homes. Readable natural roads, designed to overlay hex tiles later. Detailed hand-pixelled 16-bit fantasy RPG scenery with coherent crisp clusters, muted dusty gold and faded green, no text, UI, drawn game tiles, overt fantasy structures, or modern elements. No sweeping sand dunes.

**JosephEncampment.png**

Generate original widescreen 16:9 16-bit hand-pixelled RPG battle background to match a historical famine-stricken Canaan landscape. A spacious flat empty dusty courtyard before Jacob's household during late afternoon. Dark woven tents and a modest livestock pen clearly visible behind the empty wide arena, low limestone boundary wall, wooden water trough, a few small olive-like trees, dry yellow grass and pale stone hills past the tents. Warm hazy sunlight, dusty gold and faded green, subtle very long shadows along the outer edge only. The central foreground is broad and unoccupied for combat sprites and UI. No text, no characters, no interfaces, no modern buildings, no magical scenery. Medium distance ground-level illustration, side-view battle composition, crisp refined 16-bit pixel clusters.
