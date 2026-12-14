# Moses chapter build and verification

The Windows release is `Invisible Wars - Moses Through the Sea.zip` (historical package; the [chapter executable](../../Invisible%20Wars/Builds/MosesChapter/Invisible%20Wars.exe) is present). Extract the archive and run `Invisible Wars.exe`. The chapter follows Joseph through the waystation. A Moses checkpoint loads at Departure Road.

Unity 6000.3.30f1 generated and registered `Assets/Scenes/MosesExodus.unity` with 48 spaces and 48 connections. The standalone build succeeded with zero build errors. The ZIP passed integrity verification across all 200 files. Its SHA-256 is `c2af121e9a26f15db990a4b6302b25b0bcdd5802e5b2d9a6feebe1af2659a88c`.

## Chapter content

The six intro entries and thirteen epilogue entries reproduce [Peter?s story](Moses_Through_The_Sea.md) paragraph for paragraph. The content includes 16 reviewed early Exodus questions, 24 crossing reserve questions, and the chapter?s illustrated Egyptian commander, guards, archers, chariots, Moses poses and Lucifer. The ridge is two spaces shorter than the reed road. Last Camp?s commander starts at 18 HP. The shore gate awards normal question score and retries the current tier after a miss.

The 41-second stereo travel arrangement follows the verse and refrain of Edmund S. Lorenz?s DAYTON. Its melody is transcribed in `art/generate_board_hymns.py`. Moses uses the existing map music volume, mute and loop-break controls. Wind and surf take over at the shore. [DAYTON score](https://www.smallchurchmusic.com/Score_PDF/TellItToJesus-Dayton.pdf)

## Checks run

- Compared the scene references against project and Unity package assets. Checked scene components for missing scripts and question banks for missing references.
- Ran automated Unity Play Mode checks for Joseph-to-Moses travel, Last Camp interception and victory, chariot interception before hero movement, the shore gate and retry, all six consecutive crossing stops, menu opening and closing, and normal and reduced-motion endings.
- Played an archer volley through the warning, occupants taking cover, an exact landing, a 10-second timeout, damage, and restoration of the surviving camp.
- Checked that each crossing drew 24 distinct questions, that Lamp Oil changed one question from 12 to 15 seconds, and that the following question used 12 seconds.
- Played both threshold outcomes. Sixteen correct triggered defeat and a board-start restart. Seventeen opened the reward picker and the authored epilogue. Loaded a Moses checkpoint through the title menu.
- Checked all six light phases, both branches, 128 volley routes, chariot pursuit at eight spaces and random direction at nine, volley damage with and without armor at every tier, and the result rule for every score from zero through 24.
- Rendered the crossing at 1280?720 and 1920?1080. Launched the packaged Windows executable and checked startup. Gameplay checks ran in the editor using controlled starting positions and answers. Difficulty, audio balance and pacing still need human playtesting.

The verification project was a separate local copy so the live editor session could stay open. Unity?s editor search indexer logged an exception during batch Play Mode. The gameplay checks and player build completed. The earlier Combat Action Bar archive remains available separately.
