# Character origin voice direction

## Creator recordings, December 19, 2026

[Listen to the 205 installed takes](../art/voice_direction/production/creator_v1/index.html). The five stories use distinct narrators and 23 voices overall. The complete set runs 26 minutes 9 seconds before Unity pauses and dissolves. The earlier audition and script preparation notes below describe the preceding stage.

The project uses paid Eleven v4 recordings throughout. Each scene was generated in context and split using speaker timestamps and nearby quiet gaps. Two page boundaries were corrected after comparing word timing with the cut audio. Daniel's mother's clip 51 uses a fresh take with a short pause after ?You've? to keep the contraction audible. Original text, subtitles, audio paths and Unity asset IDs were preserved.

All 26 batches passed the automated transcript thresholds. The recognizer varied the spelling of M?iri, and the replacement of clip 51 was separately transcribed. Listening spot checks covered M?iri, Mateo, the little girl and Daniel's mother. Full listening approval remains open. Iona has a Central Scottish accent, Emmaline a youthful British voice, and Mateo and Elena use Peruvian voices delivering English lines.

The original WAV backup is in `work/original-origin-voices-before-creator`. The release inventory is in `art/voice_direction/production/creator_v1/final_manifest.json`. The offline finishing script is `tools/finish_origin_voices.py`. Keep the cached paid takes and retake 51d when reproducing this selection. The automated import check compares each installed WAV against the finished recording.

## Historical preparation notes

December 19, 2026. Initial script preparation is complete. A subsequent authorized private audition pass generated nine samples using ten candidate voices; see [audition review](Archived/ElevenLabs_Audition_Review.md). No Unity audio or runtime was changed.

## Review scripts

All **205 existing passages** have explicit speaker identities, emotional cues and performance notes. Spoken wording and punctuation are preserved, including Scripture quotations. Bracketed cues appear only in synthesis text; game subtitles remain unchanged.

| Story | Passages | Production script |
| --- | ---: | --- |
| Elias — Bread for the Road | 34 | [Read annotated script](voice_direction/BreadForTheRoad.md) |
| Màiri — The Long Road to Beginnings | 33 | [Read annotated script](voice_direction/TheLongRoadToBeginnings.md) |
| Mateo — What the Earth Could Not Keep | 38 | [Read annotated script](voice_direction/WhatTheEarthCouldNotKeep.md) |
| Jonah — When the Shepherd Must Leave | 43 | [Read annotated script](voice_direction/WhenTheShepherdMustLeave.md) |
| Daniel — The One He Came Looking For | 57 | [Read annotated script](voice_direction/TheOneHeCameLookingFor.md) |

## Speaker assignments

The user selected **a different narrator for every story**. Proposed vocal casting is male for Elias, Mateo, Jonah and Daniel's narrators, and female for Màiri's narrator. These presentations are proposals, not selected ElevenLabs voices. Every narrator is separate from the hero they describe.

| Character role | Vocal presentation | Continuity |
| --- | --- | --- |
| Elias | Male adult | Whispered prayer and later resolve use the same actor |
| Elias's angel | Male | Separate from Michael |
| Michael | Male | Same actor across Elias and Daniel; includes Daniel's unnamed “Voice” |
| Màiri | Female, 58 | Natural Highland English; competent and perceptive |
| Former pupil | Male | Human-sounding despite possession |
| Màiri's guardian | Male | Separate from wounded angel |
| Wounded angel | Male | Same identity through both strained lines |
| Mateo | Male adult | Same voice from pride through grief and hope |
| Elena | Female, older adult | Mateo's mother; separate from Daniel's mother |
| Jesus | Male adult | Warm, personal certainty; no booming effect |
| Jonah | Male, 52 | Appalachian pastor; also reads Isaiah 6:8 |
| Jonah's rescuing angel | Male | Same actor as the “Unknown voice” on the telephone |
| Little girl | Female, young child | Earnest, understandable delivery |
| Officer | Male proposed | Script does not specify gender; casting proposal remains editable |
| Daniel | Male, 24 | Same actor through urgency, shame and returning humor |
| Daniel's mother | Female, older adult | Also reads Luke 15:20; no switching to Bible characters within the quotation |
| Staff guardian | Male | Daniel's unnamed “Stranger” |
| Shield bearer | Male | Separate from the staff guardian; affectionate dry humor |

The three ambiguous aliases above were explicitly confirmed by the user. Other unnamed angels are not merged merely because their source labels are similar. Silas, the young woman at Màiri's door, and Daniel's rescued boy have no spoken turns in these scripts; narration about them does not create dialogue for them.

`art/voice_direction/cast.json` holds the 23 casting roles, presentation, age/accent direction and identity notes. Every production `voice_id` is currently null. Ten roles now have separate `audition_candidate` records and await listening approval; the other roles remain uncast. The same character keeps the same ID when their emotion changes.

## How ElevenLabs receives the direction

The production format targets an expressive model, currently `eleven_v4`, using the documented square-bracket audio-tag syntax. Tags are natural-language delivery requests, not guaranteed switches or an exhaustive enum. Voice suitability and listening tests still determine whether the intended emotion lands. The documentation also supports this style of direction on `eleven_v3`. [Audio-tag guidance](https://elevenlabs.io/docs/overview/capabilities/text-to-speech/best-practices)

Each eventual dialogue input must contain only the tagged speech and the **real voice ID assigned to that speaker**. A male/female label or character name in a text block does not replace voice routing. Speaker headings, gender notes, scene descriptions and Direction paragraphs are production metadata and must not be read aloud. [Text to Dialogue quickstart](https://elevenlabs.io/docs/eleven-api/guides/cookbooks/text-to-dialogue)

The prepared JSON files are **production manifests, not API request bodies**. A future renderer must resolve the cast and map `tagged_text` to `inputs[].text` and the approved ID to `inputs[].voice_id`. A single combined scene file must not overwrite one indexed page clip: preserve the current `PrototypeAudio/<folder>/<page index>` contract, or explicitly split and validate scene output before import. Short turns such as “No,” “Go,” and “Home” need context-aware auditions. Dialogue batches should remain within the documented 2,000-character total text guidance.

## Performance choices already marked

- Narrators describe grief with restraint; they do not sob, laugh, scream, or change into characters merely because those actions appear in narration.
- Elias's prayer is whispered and depleted; strength returns gradually.
- Màiri is warm and perceptive. Her former pupil remains recognizably human; the wounded angel is strained but intelligible.
- Mateo's “Where were You?” is soft and hurt, matching the next line's explicit failed shout. Jesus answers intimately.
- Jonah projects during the rescue, resists from protective love, then comforts the girl through restrained tears. The telephone uses the rescuing angel's voice; any phone filtering belongs in separate audio processing.
- Daniel's confession progresses from trembling to a breaking voice. His mother's Scripture reading stays hers. Michael's “There are” is candid and gentle, not sarcastic. Humor returns only near departure.
- Longer passages contain cue changes at exact paragraph/text boundaries, such as warmth becoming gravity when Daniel's childhood gives way to betrayal. At most two simultaneous delivery cues are used.
- Existing non-spoken directions such as machinery, silver sliding, silence, looking down, and fades stay separate. The legacy Mateo narration “A twig breaks” and “She sets his coffee beside him” remains spoken because it is already part of the approved runtime narration; this pass does not silently recategorize or remove it.

## Editable files and validation

- `art/voice_direction/origin_direction.json`: source hashes, scene arcs, source-speaker mappings, per-page direction and inline cue anchors.
- `art/voice_direction/cast.json`: stable character keys and future voice IDs.
- `art/voice_direction/prepared/*.json`: generated exact text, tagged text, cast identity and existing audio index for each turn.
- `planning/voice_direction/*.md`: generated human-readable scripts linked above.
- `tools/prepare_elevenlabs_origins.py`: standard-library offline compiler/validator. It does not read `.env`, call ElevenLabs, install an SDK, or write into Unity assets.

```text
python tools/prepare_elevenlabs_origins.py
python tools/prepare_elevenlabs_origins.py --check
python tools/prepare_elevenlabs_origins.py --check --require-voices
```

The last command intentionally fails until actual, distinct voice IDs are assigned and marked audition-approved. The ordinary check passes for all five stories and 205 passages: source hashes, exact text after tag removal, scene/page ordering, alias mappings, known cast roles, cue anchors, request-length guidance and current generated files. If a source script changes, review/rebase the directions rather than quietly applying old page numbers.

## Historical pre-production checklist

The installed Creator recordings supersede these preparation tasks. Keep pronunciation and performance checks in the listening review.

- [x] Read all five scripts and annotate each passage.
- [x] Confirm the three ambiguous voice identities with the user.
- [x] Create five separate narrator roles and distinct character roles.
- [x] Preserve all original spoken prose and the existing page/audio mapping.
- [x] Validate offline; leave existing audio untouched.
- [ ] Select actual voices, including narrator presentations and the proposed male Officer voice.
- [ ] Audition emotional contrasts, a male/female exchange, the child's questions, wounded speech, brief replies, and both Scripture readings.
- [ ] Check pronunciation of Màiri, Quispe, Ríos, Mateo, Elias and Biblical names with the chosen voices; do not silently rewrite the approved spellings.
- [ ] Generate replacement clips only after the performance direction and voice choices are accepted, then review timing, loudness and transitions before importing.

Reference skill used: ElevenLabs `text-to-speech`, downloaded by the onboarding CLI to the system temporary skills folder. External SDK integration is deferred; this deliverable prepares the scripts first as requested.
