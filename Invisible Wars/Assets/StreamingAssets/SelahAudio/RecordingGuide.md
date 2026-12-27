# Selah Bennett • Recording guide

## Included performances

The campaign ships with 26 original 48 kHz stereo WAVs for 21 cues. Resonance and Block each have three takes. Discord has two. Each other slot has one. The numbered instrument files contain the full mix. Back up any custom recordings before replacing a file. The table gives target musical lengths, with room for a natural release and reverb. The delivered files include these tails.

The new music was made with Sound using Peter's recording as a tonal reference. The original WAV and MP3 are outside the game. The score uses edited harp, string, brass and percussion performances. Several brief defensive and follow-up cues reuse musical phrases from the main pieces. The score aligns contact and finger accents with each take.

## Deliverables

Supply original PCM WAV files at 48 kHz, 16-bit, mono or stereo. Export the complete natural decay and room tail. Keep the first attack close to the start of the file. Each row is a distinct performance. The first eleven durations are the requested composition lengths in seconds. The remaining timings are suggested starting points for existing in-game actions. Tails may run longer.

| First take | Seconds | Musical direction |
| --- | ---: | --- |
| `Resonance_01_Instrument.wav` | 1–1.5 | Rapid ascending lyre arpeggio |
| `Discord_01_Instrument.wav` | 0.8 | Sharp dramatic chord |
| `SongOfRefuge_01_Instrument.wav` | 4 | Gentle, reassuring melody |
| `SongOfJudgment_01_Instrument.wav` | 4 | Powerful minor-key progression |
| `PsalmOfRestoration_01_Instrument.wav` | 3 | Tender, uplifting melody |
| `MidnightPraise_01_Instrument.wav` | 5 | Triumphant worship arrangement |
| `RockBand_01_Instrument.wav` | 5 | Deep percussion and harmonizing stone resonances |
| `WallsOfJericho_01_Instrument.wav` | 6 | Seven building trumpet calls |
| `DavidsMelody_01_Instrument.wav` | 4 | Peaceful, delicate solo lyre |
| `HeavenlyChorus_01_Instrument.wav` | 6 | Lyre with celestial harmonies |
| `GrandFinale_01_Instrument.wav` | 4 | Rapid sweeping orchestral flourish |
| `SongOfMoses_01_Instrument.wav` | 4 | Song of Moses |
| `LetEverythingThatHathBreath_01_Instrument.wav` | 6 | Level 15 ultimate |
| `Block_01_Instrument.wav` | 0.8 | Bubble contact |
| `Reinforced_01_Instrument.wav` | 1 | Reinforced guard |
| `GracefulDodge_01_Instrument.wav` | 1 | Evasion |
| `Refrain_01_Instrument.wav` | 1.2 | Counter |
| `Echo_01_Instrument.wav` | 0.8 | Secondary hit |
| `DivineReprisal_01_Instrument.wav` | 0.8 | Emerald release |
| `JudgmentPulse_01_Instrument.wav` | 0.8 | Round-end Judgment |
| `ChorusPulse_01_Instrument.wav` | 0.8 | Delayed Chorus |

## Takes and stems

The table gives the complete filename for a single mixed recording. Use the Instrument slot for a full mix. To supply separate synchronized stems, export up to three files from a shared timeline, with silence retained at their starts as needed.

- `SongOfRefuge_01_Instrument.wav` carries the solo part.
- `SongOfRefuge_01_Orchestra.wav` carries the ensemble.
- `SongOfRefuge_01_Effects.wav` carries sound design.

Use 02 through 99 for additional takes. Numbers can have gaps. Any one stem can stand alone. Keep case and underscores as shown. Remove unused numbered takes if you want only a specific recording. The player selects a complete take and avoids an immediate repeat when two or more takes exist. Do not duplicate a mix in several stems. Leave room for simultaneous layers to sum cleanly.

Copy files beside `score.json` in `Invisible Wars_Data/StreamingAssets/SelahAudio` inside the extracted Windows campaign and restart it. Source files go under `Invisible Wars/Assets/StreamingAssets/SelahAudio`. No rebuild is needed to audition files in the extracted player. Missing recordings leave the slot silent. The supplied 15-second recording is a tone reference, excluded from the player.

## Timing and mix

All cue times are seconds from the performance start. The attack must resolve early enough to land during the existing gesture. For example, give Jericho a clear downbeat at 0.84 seconds, then let the seven calls build through the remainder. A six-second final chord cannot be the gameplay contact without extending the animation. The remaining music can continue into the next choice.

- `impact` marks the resolution and visual hit. Set it between 0.04 and 1.25. Block, Reinforced and Discord use the incoming hit clock and require 0.30 or earlier. The arrow or weapon meets the shield at the contact instant. Combat outcomes are already resolved.
- `accents` lists up to eight strictly increasing pluck times above zero, ending at or before impact. The 18-frame performance moves through even string-contact frames on these beats. Guard and stones use their existing separate animations. Reduced motion keeps the still pose.
- `gain` sets overall cue level. `instrument`, `orchestra` and `effects` set relative levels from 0 to 1. `instrumentDelay`, `orchestraDelay` and `effectsDelay` add 0 to 1 second. Default zero preserves aligned stems. Include delays when placing accents.
- Copy a complete cue object into the cues array and add a numeric `"take": 2` property to override timings or gains for just take 02. Keep the base entry. Save valid JSON.
- `duck` is the fraction of the existing battle mix retained during playback. `attack` and `release` are positive fade times. The live music volume and mute controls apply. A newer performance lowers the previous tail smoothly. Files play at recorded pitch. The game never waits for a tail to finish.

Song of Judgment and Heavenly Chorus have optional short follow-up cues. Greater Rock Band uses the Rock Band bank. Refrain uses the counterattack slot. Discord uses the parry contact. There is no generated fallback sound.
