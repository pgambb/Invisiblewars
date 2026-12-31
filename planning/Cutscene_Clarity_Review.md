# Cutscene narration and illustration review

**30 December 2026 · Review queue for the current campaign**

Drubles’ *The Last Broadcast* is the shipped reference pass for Release 109. Its new cues make both returns to the keyboard readable, show Michael opening the vision, reveal the almost erased family photo, and establish the large boulder before the command and lift. Its original performance provides the clock. [Motion comic review](Watchman/MotionComicPrototype.md)

The first review compared the current scripts, Unity image assignments, selected source paintings and WAV lengths. Page numbers below start at one. The WAV stem is one lower. Speech durations exclude holds and transitions. These are candidates for an interactive screening and individual scene approval.

Peter approved adding illustrations where they make the story easier to follow. Identify the exact narration cue and what the new picture lets the player understand. Match the established characters, setting, props and painted style.

## Approved local motion comic pass

Peter approved the screened cinematic pass on 30 December 2026. This covers the shared narrated prelude, the four full hero revisions, the screened board openings and endings through Mount Nebo, and the supplied Lucifer painting in its four appearances. The MP4 collection below is the approved visual reference.

[Open the twelve MP4s](../work/CinematicReview/FinalScreenings/Watch.html). The shared four-page prelude is the full automatic opening and ends at Genesis. It uses the existing campaign text, newly voiced by the narrator from Elias’s introduction. All seven hero origins replay from class selection. Jonah, Mateo, Màiri and Elias have new cues across their full stories. The four films use the existing performances and hymns. Drubles, Daniel and Selah retain their previously approved hero-specific sequences.

The seven board films cover the shipped linear openings and endings through Mount Nebo. The shared prelude includes the Genesis opening. The board films are captioned with review timings. The interactive NPC conversations and journal clues are outside this pass. The new Jacob, Joseph and Red Sea paintings show the events the existing captions describe. The Far Shore portraits add Selah and Drubles to the existing hero reverse shot. [Illustration record](../work/CinematicReview/Artwork.md)

All twelve MP4s passed full decoding. Unity verified all 184 new cues and both new Far Shore portraits. The opening playback test covered class replay, the new prelude, Genesis checkpoint creation, skip, save reload, restart and travel to Noah. [MP4 verification](../work/CinematicReview/mp4-verification.txt) · [Unity playback](../work/CinematicReview/opening-playback.log)

The new import sources total 36,111,525 bytes before Unity import and packaging. Twelve paintings account for 32,437,412 bytes, four WAVs for 3,529,272 bytes and eighteen cue files for 144,841 bytes. Compressed ZIP and installed-size deltas are pending a release candidate.

Peter supplied the final Lucifer painting for *The Enemy’s Design* around 0:23. The runtime texture is an exact copy of his PNG. A slightly wider prelude crop keeps both wings in view. Jonah, Mateo and Elias also use the supplied painting. Its source PNG is 169,368 bytes smaller than the original. [Art record](../work/CinematicReview/WingAnatomy/Artwork.md)

Peter flagged Mateo's missing legs in the closing threshold shot. The revised illustration shows his whole figure, both boots planted on the church flagstones and the field rod touching the floor. The final two crops retain that framing. [Illustration record](../work/CinematicReview/MateoThreshold/Artwork.md)

Peter also reviewed the Elias alley sequence. The visitor now matches his recorded male voice and wears contemporary military clothing. The entrance and kneeling action have distinct paintings. Elias stays in his field uniform before the armor reveal, and the bread insert shows the meal set on the stone. [Elias art record](../work/CinematicReview/EliasAlley/Artwork.md)

## Board narration and chapter travel

The campaign prelude already narrates the Genesis opening. The board narration pass voices the remaining 13 approved introductions and endings across Genesis, Noah, Abraham, Jacob, Joseph, the Red Sea Crossing and Mount Nebo. All 51 passages use the ElevenLabs narrator from the shared prelude and the existing captions and illustrations. The motion comic timings follow each recording. Passages advance between pages with the existing pause, Back, fast-forward and Continue controls. The last page leaves the handoff to the player.

The recordings total 18 minutes and 51,847,818 source WAV bytes. Unity verified all 62 board cues with the recordings in place, and all seven MP4s passed full playback decoding. [Narrated films](../work/BoardNarration/Screenings/Watch.html) · [Render log](../work/BoardNarration/screening.log) · [MP4 verification](../work/BoardNarration/mp4-verification.txt)

A playtest log measured 10.7 seconds from the Church of Beginnings departure to Noah’s board-start event. The chapter transition now shows the destination, a loading progress bar and a preparation message during activation. The Church artwork remains visible through the transition.

The live Unity transition verified the loading panel, the first narrated page, Pause and Resume, and carryover of silver and repaired armor. The extracted Windows playtest passed graphics startup. Its ZIP is 1,205,221,912 bytes and its installed payload is 3,512,172,764 bytes. Compared with Release 115, that is an increase of 23,285,387 and 6,630,165 bytes respectively across the local snapshot. Unity reported about 6,599,575 bytes for the 51 imported voice clips. [Windows playtest](<../Invisible Wars/Builds/Invisible Wars v0.0.0.115 (05e3b4d8) - narrated boards playtest.zip>) · [Travel acceptance](../work/BoardNarration/travel-recheck.log) · [Package verification](../work/BoardNarration/package-verification.json)

## Hero introductions

| Review order | Introduction | First sequence to screen | Candidate change |
|---|---|---|---|
| 1 | Daniel · *The One He Came Looking For* | Pages 34–57 use **ProdigalSonOrigin5** for about 122 seconds of speech. Its tableau already has Daniel at the arch. The narration first identifies the companions, then shows the earlier world, his mother gathering silver and embracing him, and finally his departure. | Keep the painting for the threshold. Reveal the companions as they are identified. Find a separate panel for the silver and embrace before Daniel crosses. Track the pouch and companion positions across the cut. |
| 2 | Selah · *The Song They Could Not Silence* | Pages 41–62 hold **SelahOrigin5**, the lyre handover, for about 182 seconds of speech. Jonah’s reunion with Selah starts the scene. Michael and the instrument are introduced several cues later. Hannah’s goodbye follows the contact and healing. | Start on Jonah and Selah, reveal the arch and lyre with the narration, and return to Hannah before the departure. Keep the established lyre timing and final Scripture. |
| 3 | Jonah · *When the Shepherd Must Leave* | Pages 5–14 hold **MinisterOrigin2**. The flooding station painting contains both the receiver and the lit way out while the dialogue is still establishing why a disconnected phone can ring. | Use the existing image in stages. Isolate the receiver for the call, then the group and the east platform when Jonah acts. Check that the opening reads as an escape route inside the mountain. |
| 4 | Mateo · *What the Earth Could Not Keep* | Pages 9–12 hold **Mateo2**, the dig. The narration moves to a crowded aid station and to a borrowed phone and failed calls. | Keep the dig for the bombing. Evaluate an aid station inset and phone close-up. Let the last unanswered call carry the pause before Peru. |
| 5 | Màiri · *The Long Road to Beginnings* | Pages 14–21 hold **Mairi3**, the bridge stop. The scene first covers months of travel, then settles into a conversation under the bridge and an open Bible. | Establish the route, use the existing bridge art for the stop, and cue a Bible detail when Màiri finds Genesis. Check that the next painting reads as arrival at the church. |
| 6 | Elias · *Bread for the Road* | Pages 7–16 hold **Bread2**, already showing the figure kneeling and tracing a line. The narration begins with his arrival and Elias reaching for his rifle, then introduces the line in the ash. Bread and water follow. | Delay the ash-line detail until the angel draws it. Use the existing composition where possible. Keep the bread reveal on the reply and check the church-to-FirstGarden transition. |

Review Jonah’s identity and the Church of Beginnings across the introductions that share him or the location. A familiar prop or landmark should retain the same appearance when it helps orient the player. Preserve each hero’s point of view.

## Shipped in Release 110 · Daniel at the arch

[Open the Unity preview notes, cue table and illustration sources](Prodigal_Farewell_Motion_Comic.md).

| Pages | Existing story beat | Picture change to try |
|---|---|---|
| 34 | Daniel recognizes the two companions from under the shutter. | Briefly recall the shutter rescue from **ProdigalSonOrigin3**, then frame the staff and shield bearers together in **ProdigalSonOrigin5**. Leave Daniel’s departing silhouette outside the crop. |
| 35–41 | Michael addresses Daniel. Daniel asks whether he is still wanted. | Hold the two sides of the exchange. Reuse the church and its existing characters so the scene reads as the same conversation. |
| 42–48 | The arch reveals the valley. Michael explains the threat and why Daniel was chosen. | Open the panel onto the river valley at page 42. Return to Daniel for his hesitation, without suggesting he enters yet. |
| 49–52 | His mother gathers the silver for the families. Daniel asks what happens if he fails. | Shift to her side of the church. Try the coins visible near her in **ProdigalSonOrigin4** as a brief detail. A new close-up can show the silver actually going into the pouch as she gathers it. |
| 53–56 | His mother embraces him. The two companions step up beside him. | Let Daniel and his mother share a final embrace inside the church before the companions step forward. If an existing view cannot establish this goodbye, use a new painting in the church. The earlier embrace provides a reference for their likenesses and clothing. |
| 57 | Daniel laughs and finally steps through. | Reveal the full **ProdigalSonOrigin5** tableau at departure. Hold long enough to register the crossing before the existing handoff. |

The existing images can cover the companion reveal, the valley and the final crossing. The pouch close-up is the strongest candidate for a new image because it connects the silver from earlier in the story to his mother’s promise to help the families. The final church embrace is a second candidate.

## Current board intros and outros

| Board sequence | Review focus |
|---|---|
| Genesis and Noah · opening, call to action and closing | Check FirstGarden-to-Genesis orientation, enemy interference versus recorded events, and the handoff through the Ark story. Screen both board endings with the actual music, captions and timings used in play. |
| Abraham, Jacob and Joseph · openings, clue or dialogue inserts, endings | Check whether a change of speaker or time is accompanied by a new view. Keep chapter transitions readable even when optional clues were skipped. Include Joseph’s question-dependent dialogue and ending variations. |
| Moses · opening and Far Shore | First priority among boards. Six opening pages share **MosesExodus**, a wide coastline. Narration moves through the fleeing families, Pharaoh’s army, false guides and Last Camp. Add visual emphasis at those beats, following the fictional threat. Check the Far Shore art, gate reveal and all seven hero overlays. Keep the Lord’s deliverance and the player’s mission distinct. |
| Mount Nebo · opening and ending | Review the staff handoff, Moses’ ascent and the separately timed gate appearance from the hero’s position below. Keep the biblical ascent clear and the fictional continuation in its own beat. Treat the finale after this board as campaign planning. |

## Review and acceptance

1. Play the current scene from its normal entry. Record cue, existing image, speaker, and what a first-time player might reasonably infer. Review with sound, with captions, and at the handoff.
2. Prioritize identity, place, time, cause and effect, prop changes and moments when the current picture anticipates a reveal. Hold stable imagery through dialogue when it helps. A change of speaker alone does not require a new painting.
3. Use an existing image or crop where it makes the action clear. Add a focused illustration when the player needs to see an action, prop, location or reaction the available paintings do not capture. Time the visual change against the existing recorded phrase. Use the shared cue and reduced-motion behavior where the story path supports it. Chapter scenes without a voice clock can instead follow caption or story beats.
4. Review the storyboard for each scene before any new final writing, art or voice. Keep existing narration where the art and timing can carry the meaning. Escalate script questions where the words themselves create ambiguity. Maintain the individual story approval requirement for campaign cinematics.
5. Screen each approved pass with sound on and off, at wide and narrow layouts, and with reduced motion. Exercise pause, advance, back or replay where available, skip, and normal gameplay continuation. Confirm that the player can identify who acted, what they did, and where the hero is going next. Measure packaged asset changes per cinematic.

Daniel’s church sequence is in the Windows campaign as of Release 110. [Selah’s church sequence](Selah_Farewell_Motion_Comic.md) ships in Release 112.
