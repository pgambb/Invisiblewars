# ElevenLabs first audition review

December 19, 2026. User authorized casting/auditions and requested a credit check.

Open [the listening page](../../art/voice_direction/auditions/first_pass/index.html) in a browser. It has nine audio players, candidate names, and expandable exact scripts with delivery tags. The full-resolution originals are 24 kHz WAV files beside the page.

| Audition | Candidate | What to listen for |
| --- | --- | --- |
| Elias narrator | George | Restrained grief without sounding flat or melodramatic |
| Màiri narrator | Lily | Warm reflection and clear pronunciation of Màiri; narrator remains separate from Màiri herself |
| Mateo narrator | Eric | Regret carried naturally through the remembered coffee |
| Jonah narrator | Brian | Weariness shifting into tense counting and relief |
| Daniel narrator | Chris | Personal gravity rather than condemnation |
| Elias prayer | Roger | A believable whisper; enough clarity to understand every word |
| Jonah's reassurance | Bill | Comfort through tears, without loss of conviction |
| Daniel and Mother | Liam / Matilda | Clearly distinct male/female voices, vulnerable confession, Mother's own Scripture reading |
| Daniel and Michael | Liam / Daniel | Consistent Daniel character voice, separate compassionate authority for Michael, natural short replies |

“Daniel” in the final row is ElevenLabs' provider voice name used for Michael; the game character Daniel uses Liam in both exchanges. This naming coincidence does not merge their speaker IDs.

The batch submitted **2,362 tagged characters** across nine requests and produced **138 seconds** of audio. Every file passed WAV-format, duration and non-silence checks. Listening quality, pronunciation and emotional interpretation still require user review; structural audio checks do not prove performance quality. The desktop audio-inspection helper failed to initialize, and the chat runtime could not consume an emitted audio preview, so no human-style listening approval is claimed.

## Credits and release use

Before generation the authenticated account reported **Free**, **0 / 10,000 credits used**. The account balance endpoint updates with a delay; the manifest preserves before/after readings for each request. Submitted character counts are not presented as final billed usage.

The full five-story script is **26,907 tagged characters**, before retakes. The observed expressive-model cost factor was 1.0. The current Free allowance cannot cover the full batch. Current advertised paid allocations are Starter 30,000 credits and Creator 121,000; Starter is close to a single full pass, while Creator leaves substantially more room for auditions and corrections. [Plan details](https://elevenlabs.io/pricing)

These samples were generated on the Free plan for private evaluation. Generate accepted release takes under an appropriate paid plan before commercial game distribution; upgrading later does not change when these sample files were generated. [ElevenLabs publication guidance](https://elevenlabs.io/docs/help-center/legal/can-i-publish-the-content-i-generate-on-the-platform)

## Casting still open

Ten of the 23 roles have candidates with actual audition files; none is production-approved. The remaining roles need casting, including Màiri's Highland delivery, Mateo/Elena's Peruvian influence, and the little girl's childlike voice. Default voices are not adequate matches for all of them. Read-only Voice Library searches found Scottish candidates Iona (`r3jX8PdCqoCV8ddsyMEg`) and Anna (`uNrshbzdyxF1WMdteTyB`), but neither has been added or generated. Their descriptions suggest Central Scotland/Edinburgh rather than a verified Highland match, so audition before choosing.

`cast.json` stores audition candidates separately from production IDs. The production-readiness validator continues to reject the cast until actual choices are approved. Existing Unity narration, music, subtitles and player saves are untouched.

## Reproduction and duplicate-charge protection

`tools/elevenlabs_origin_auditions.py` uses the authenticated CLI and Windows credential manager. It never embeds or prints credentials. `audition_voices.json` records the API-observed candidate IDs and labels. The script checks gender-label consistency, distinct candidate IDs, script hashes and tagged-text limits; caps the planned batch at 3,500 characters; checks account allowance before each request; disables automatic API retries; and journals each pending request before generation. Completed requests are reused, while uncertain or changed requests require inspection before retrying. No automatic plan upgrade or purchase is performed.

Evidence: `art/voice_direction/auditions/first_pass/manifest.json` and the nine WAV files. Review the linked samples and identify voices or moments to keep/change before production generation.
