# Invisible Wars — Project Plan

> **Campaign expansion · 28 December 2026.** The [Master Campaign Architecture](Master_Campaign_Architecture.md) is the ordered story and board roadmap. It records the shipped Nebo boundary, the proposed expansion, The Appointed Hour and The Final War, and the seven hero-specific endings that converge on Luke 21:28 (KJV). Individual board and production decisions remain subject to approval.

> **Campaign scope · 27 December 2026.** The seven developed boards reach Mount Nebo. Additional biblical adventures will follow. Preserve progression through level 15 for all present and future classes regardless of current route length. Follow [the shared scope and evidence rules](Campaign_Growth_to_Level_15.md) and [independent developer starts](CharacterTrials/README.md). The Watchman is the last class planned for now. Drubles joins the main campaign in Release 101.

> **Current planning status.** The seven playable chapters and their handoffs are in the Unity project. Use this roadmap for tutorial, release and future campaign or multiplayer planning. Earlier milestone checklists and prototype decisions describe prior builds. [Outstanding work](README.md)

## Approved combat plan, 26 December 2026

Peter approved this direction after the release 90 playtest. These are planned changes. The numbers below are starting values for testing. Existing mechanics and results are recorded in the [handoff](Current_Handoff.md) and [Jacob trials](Jacob_Solo_Trials.md). This section supersedes older combat proposals where they conflict.

**Keep the existing number of attackers.** Give solo heroes ways to interrupt, weaken, stun or temporarily remove one or more enemies. Preserve shared defense, Outnumbered, the player's target choice across turns, Taunt and its return to the prior valid target. Measure how much pressure players can prevent through their decisions.

**Implementation update, release 92.** The first cadence trial banks the strongest Parry reward and lets a qualifying Swinging Log win the next four-round block. See [Jacob results](Jacob_Solo_Trials.md#release-92-initiative-trial-26-december-2026) and [Peter's combat UI direction](Combat_UI_Consistency.md). Review the reusable illuminated manuscript art package before replacing the command interface for new skills. Performance modifiers and the remaining experiments are pending.

### 1. Initiative and turn order

- Roll at the start of rounds 1, 5, 9, 13, 17 and so on. A round includes both sides' phases. Count completed rounds even when a phase requires no question. Do not count individual actors, questions, follow-ups, menu actions or automatic effects as rounds.
- Hold the winning side's priority for four rounds. Show who goes next, when the next roll is due, and any banked bonuses. A change of priority at a boundary can still give either side consecutive actions. Test that case explicitly.
- Start with the existing opposed d6 rolls and reroll ties. Test the cadence alone before adding modifiers. Bank earned Parry initiative for the next roll. Preserve the Archaeologist's guaranteed initiative from a qualifying Swinging Log and test its interaction with the four-round order. Decide whether it should override one round or the next roll without silently losing its benefit.
- Next test speed **and** accuracy over the previous four rounds. Use each submitted answer's elapsed fraction of its allotted time so a 30-second ordering task is comparable with a 15-second question. Count attack and defense, exclude pauses, menus, animations and automatic actions. Check time extensions, shortened timers and accessibility. Track mean normalized time and accuracy separately.
- Trial scoring per question gives +2 for correct within 40%, +1 for correct above 40% through 70%, zero for later correct, −1 for wrong and −2 for timeout. A positive total gives the hero +1 on the next roll, a negative total gives the enemy group +1, and zero or no questions gives neither. Clear the total after that roll. Watch for incentives to farm Easy questions and excessive penalties for wrong answers.
- **Haste** is a proposed enemy Fear action. Trial 4 Fear for +1 to the next group roll, an eight-round cooldown, a visible warning and a chance to interrupt or suppress it. Prevent multiple enemies stacking it. Keep Choking Smoke's existing timer effect separate.
- **Quickened** gives the Prodigal Son a passive +1 initiative. Measure stacking with performance, Parry, Haste and Lightweight armor before choosing a total cap. With ties rerolled, net +1 already wins about 68% of rolls and +2 wins about 81%.

### 2. Solo crowd control and class identity

| Hero | Combat decision | First trial |
|---|---|---|
| Future Knight | **Zealous Heart** frightens enemies and creates breathing room. | Apply temporary attack penalties and roll for stun independently per eligible enemy. Make both penalty and stun chance depend on enemy type and rank. Show odds, duration and resistance. Test several simultaneous stuns. Keep this distinct from raising World Fear or feeding enemy Fear. |
| Archaeologist | Keep the Swinging Log's multi-target stun and automatic release. Add a deployable ranged device alongside the Fieldcraft concept. | Compare an automatic sling, small catapult or bolt launcher as alternatives for one device. It has HP, can be attacked and destroyed, automatically fires at a valid enemy and cannot dodge. Trial Soak as its only mitigation. Decide targeting, setup cost, rebuilding and whether it shares the decoy slot. Avoid extra trivia for each shot. |
| Prodigal Son | **Haymaker** deals moderate single-target damage, launches the foe off the battlefield, then shows it running back. | Trial level 4, 4 Faith, 3–6 damage, four-round cooldown and a correct answer. Preserve Flurry, Breaking Strike and team attacks as separate choices. Consider a combo-earned free punch after measuring normal use. |
| Minister | Control spiritual threats. | Compare Cast Out, Rebuke and protection. Keep existing immunity and host-release rules. |
| Bible Scholar | Anticipate and disrupt enemy moves. | Build on Discernment and the current interrupt options. Keep protected book placements intact. |

**Minister feedback, 26 December 2026.** Peter never uses **Offering** and feels it wastes a skill slot. It currently trades up to 2 Faith earned on a correct answer for the same amount of extra damage. Consider replacing it during the Minister skill review. No replacement has been chosen.

For Haymaker, count missed enemy phases. Trial three for ordinary minions, two for lieutenants and one for sub-bosses. Chapter bosses stay on the field and may stagger or have a move interrupted. Preview the target's actual response. Remove an absent foe's attacks, protection, healing and taunt, retain remaining HP and show a return countdown. If it is the only survivor, return it immediately. A defeated enemy stays defeated. Test return to a formation gap, simultaneous disables, last-enemy cases and repeated control. Follow the [character model standard](Character_Model_Standard.md) before animation work, including reduced motion.

### 3. Armor durability and traits

Test durability first while keeping current absorption unchanged. Ordinary hits currently consume one durability for each point absorbed. Several attacks can wear armor on a single correct defense. Enemy Soak has no equivalent wear. Preserve per-piece wear, inventory, vault, spare swaps, repairs, existing resistances and saves. Test migration explicitly so a broken piece cannot silently become usable. Keep the rank drop schedule and access to higher ranks a separate decision.

| Rank | Current armor HP | Trial armor HP |
|---|---:|---:|
| Starter | 8 | 10 |
| +1 | 12 | 15 |
| +2 | 16 | 20 |
| +3 | 20 | 26 |
| +4 | 24 | 32 |

Trial all seven properties independently of rank. Same-rank drops should offer meaningful choices.

| Armor property | Effect to evaluate |
|---|---|
| Reinforced | 25% more durability |
| Tempered | 25% chance to prevent wear when absorbing damage |
| Blessed | Recover 1 armor HP after four perfect rounds. Define eligibility for rounds without questions and broken pieces. |
| Lightweight | +1 initiative, subject to stacking tests |
| Heavy | Occasionally absorb one extra damage. Tune chance and wear separately after the durability trial. |
| Fire resistant | Retain existing fire protection |
| Poison resistant | Retain existing poison protection |

### 4. Later combat experiments

- Telegraph a strong enemy action and show how to weaken or cancel it. For example, one Medium-or-higher weapon hit and one Faith attack before the deadline could cancel it. One condition alone could halve its effect. Make requirements achievable by the current class in the available turns.
- Trial visible Guard depletion through successful attacks. A break temporarily lowers Guard or removes Soak. Keep permanent damage meaningful and make the vulnerability window clear.
- Trial a reward after three consecutive correct defenses. Compare a Knight retaliation, empowered Haymaker, Minister blessing, enhanced Discernment and improved trap deployment. Resolve rewards without another question.
- Explore smarter companion reactions, coordinated control, weakness follow-ups, and equipment perks. Keep transcript examples as inspiration. Defer real-time button prompts, turn borrowing, extra trivia for rewards and multiple new meters.

### 5. Evidence and acceptance checks

On Jacob the earlier Knight lost after 37 questions and 31 enemy strikes. Fresh +2 armor broke on question 27. In v90 a level 7 Knight with a +1 sword won in 33 questions, 19 offensive and 14 defensive. The first enemy fell on question 10. The group attempted 20 strikes, including four between attacks in rounds 4–5. Armor went from 16 to 2, with 10 wear on correct defenses. The two sword skills dealt 57 of 80 damage. Different builds, equipment and choices prevent a direct causal comparison.

Compare matched seeds and live runs by class, level, gear, opponent type and group size. Track consecutive phases, strikes between hero attacks, damaging hits, questions to first takedown and victory, Faith spent, skill usage when affordable, resisted control, enemy phases prevented, armor wear per correct and failed defense, break timing, repairs and swaps. Separate wins, losses and incomplete fights. Use the [skill report](../tools/analyze_skill_usage.py) with and without `--pace`. Preserve opt-in logging, settings, saves and the portable ZIP workflow.

## Historical project roadmap

## 1. Project goal

Invisible Wars is a 2D Bible trivia RPG played across illustrated,
board-game-style maps. It is a standalone Windows PC game built in Unity with C#.

The player rolls a six-sided die, moves their hero along connected
spaces, and encounters enemies, treasure, resting places, and story
events. Combat uses timed Bible questions, character abilities,
Faith points, and consumable treasure cards.

Version 1 is single-player. The player controls ONE hero, not a party.

Future versions will support LAN and online multiplayer, with one
hero per player and encounters that scale for additional players.
Support abilities target the hero in single-player and may target allies in multiplayer.

## 2. Guiding principles

- Teach the Bible accurately through trivia.
- Preserve recorded biblical history.
- Clearly distinguish fictional adventures from Scripture.
- Make each occupation enjoyable and viable alone.
- Reward knowledge, resource management, and tactical decisions.
- Build a small working game before expanding its content.
- Use short playtests to discover how the game should work. Build only what each playtest needs and keep experimental rules easy to change.
- Keep artwork, questions, and balance values separate from game rules.
- Prepare the architecture for multiplayer without building networking
  in version 1.

### Visual direction

- Retro pixel-art boards and characters inspired by 8-bit or 16-bit games, with animated environments, lighting, and atmospheric effects. Try 16-bit-style art first so the board spaces and combat poses are easy to read.
- Dedicated battle scenes with animated heroes and enemies, dramatic angel appearances, and combat effects.
- In battles, show the enemy in the upper card and the hero in the lower card beside the trivia. Both cards show current and maximum HP with a health bar. Play the attack and hit or block animations in the cards after the answer resolves.
- Give every enemy a portrait and a short in-character introduction when the encounter begins. Keep the introduction on screen until the player chooses Begin Battle. Start the question timer only after the first question and its choices appear.
- Polished dice, hero movement, treasure cards, menus, music, and sound.
- The game uses a mellow plucked travel loop during interludes. Starting battle crossfades into a faster percussion-led loop. Both are original tracks rendered by `art/generate_prototype_audio.py`.
- Each countdown dot plays a quiet, short tick as it goes dark. Answering freezes the dots and stops the ticks. Attacks play weapon or spell cues in sync with the sprites, and a successful block adds a separate impact sound.
- After the final impact and fall animation, play one victory or defeat theme. The battle loop fades out and travel music resumes after the cue on return to the board.
- Each map has an original instrumental arrangement of a public-domain hymn tune. Each pass restarts the full arrangement. After three passes, leave one minute of silence. Both playback and the break pause in combat and away from the map. All tracks use the existing music volume and mute controls. Render the three later arrangements with `python art/generate_board_hymns.py`.
  - **Genesis** uses Lewis E. Jones’s **Power in the Blood** (1899). [Hymnary score](https://hymnary.org/tune/power_in_the_blood_jones)
  - **Noah** uses John Bacchus Dykes’s **Eternal Father, Strong to Save**, set to MELITA (1861), with low strings, horn and sparse percussion. [Hymnary score](https://hymnary.org/tune/melita_dykes)
  - **Abraham** uses Russell Kelso Carter’s **Standing on the Promises** (1886), with plucked strings and a fuller refrain. [Timeless Truths score](https://library.timelesstruths.org/music/Standing_on_the_Promises/)
  - **Jacob** uses Lowell Mason’s **Nearer, My God, to Thee**, set to BETHANY (1856), with flute and soft accompaniment. [Open Hymnal score](https://openhymnal.org/Pdf/Nearer_My_God_To_Thee-Bethany.pdf)
  - **Joseph** uses **Great Is Thy Faithfulness**, set to William M. Runyan’s FAITHFULNESS (1923), with felt piano and low strings. [Open Hymnal score](https://openhymnal.org/Pdf/Great_Is_Thy_Faithfulness-Faithfulness_Runyan.pdf)
- The game menu has a music-volume slider and a separate mute toggle. These preferences persist across boards and control travel, battle, and victory or defeat music. Gameplay sound effects have their own levels.
- The die has a short rolling rattle, separate board-contact sounds at the two bounces, and a final settling sound.
- Show the six-sided die tumbling and bouncing on the board before it settles on the rolled number. Start hero movement after the result is visible.

Exploration follows connected board spaces with branching routes. Test the pixel-art look on a short board section and one animated battle character before choosing the production art pipeline. The prototype illustrations serve as art references during that test.

The first Blender pass uses an imported 3D die, pixel-rendered Warrior swing and block frames, and pixel-art board markers for the inn and treasure chest. The chest animates when the hero lands on it. The die animation displays the actual movement result before the hero moves. Editable Blender scenes and the art generator live under `art/blender/`.

The shared battle stage uses Blender-rendered hero and enemy sprites in regular battles, patrol interceptions, and the Fallen Angel battle. The Genesis Wilderness selects scenery for cultivated fields, meadow, stream crossing, thorn country, wooded foothills, or the rocky ridge based on the encounter square. Fighters animate inside their own cards. Arrows and lightning cross between cards. Health updates at the visible impact, and defeated fighters animate and fade. The board is hidden during the fight and reappears on return.

The current cast uses 112-pixel board sprites, 160-pixel battle sprites, and 384-pixel close-ups for class selection and encounter introductions. All hero classes and human enemy types have walk cycles. Patrols face their direction of travel, walk between their assigned tiles, and return to idle at their destination. The editable Blender sources preserve each class's equipment and include attack and hit poses, hero defense and defeat poses, and the Fallen Angel's wing animation. On a victory over a possessed human, the spirit rises from the enemy card and dissipates while the person returns in the simple wool, linen, and sandals of a worker in the valley.

## 3. Story premise

Before Christ's return, humanity learns to open gates into the past. The first travelers use them to observe history. Satan discovers that his servants can cross through the gates and sends them into biblical history to try to prevent Christ's birth or his death on the cross. They believe that if they can disrupt either event, they can deny humanity salvation.

God calls people from the future and sends them through the same gates to protect those threatened by the intrusions. The player chooses one of those people at the title screen. The Future Warrior, Bible Scholar, Archaeologist, and Minister answer the same call with different skills. An accompanying angel and additional angelic assistance remain planned.

The campaign follows the enemy's attempts against Christ's lineage, birth, and sacrifice. Each chapter has a local objective the hero can affect while the recorded biblical events unfold. Later chapter locations, playable missions, and the final confrontation remain open.

### Biblical accuracy requirement

Recorded biblical events cannot be prevented, replaced, or credited
to the player.

Fictional enemies attempt additional events that the hero must stop.

Trivia explanations must identify their Scripture references.
Fictional dialogue must not be presented as biblical teaching.

### First adventure — Genesis, The First Blood

1. **The Threshold.** A future observatory opens a time gate. The opening shows the invention and the cost of opening a path that can be crossed from the other side.
2. **The Enemy's Design.** A fallen angel stands before a broken gate. His taunts later explain why he chose an earlier target while other servants look for opportunities near the birth and the cross.
3. **Genesis.** The hero arrives after Cain has killed Abel. The Fallen Angel plots another act of violence against Adam and Eve before their family can continue. His servants scout the valley through the people they possess. One learns the fords through a shepherd, another uses a farmer's voice to lure Adam to the ridge, and another brings a future weapon through the gate. The hero frees those encountered on the way to the ridge.
4. **Beyond the Ridge.** The ambush fails after the boss battle. The people the hero freed return to their homes. Abel's family still mourns, and the gate signals that another servant has crossed.

The title screen offers **New game** and **Load game**. A new game asks for a unique save name before class selection. Class selection leads into an illustrated, scrolling prologue with pause, advance, and skip controls. The boss victory opens the closing scene. The opening and ending text live in `Assets/Content/Resources/Story/Genesis.json`. Enemy portraits and mission-specific dialogue are in the encounter resources.

<details>
<summary>Opening illustration prompts</summary>

**Threshold** — 16:9 cinematic 16-bit-era JRPG pixel-art background illustration, premium handcrafted chunky pixel clusters and limited colors, for original Bible-fantasy time-travel game Invisible Wars. Future observatory laboratory, view of concentric bronze and blue time gate with cool blue-white illumination, contemporary descendants looking tiny at bottom in silhouette, cables, stone and technological architecture, starry horizon outside. Awe and danger, blue teal gold palette. Center is elaborate and upper edges unobtrusive. Full bleed, no letters or text, no UI, no montage.

**Interference** — 16:9 cinematic 16-bit-era JRPG pixel-art background illustration, premium handcrafted chunky pixel clusters, for an original Bible-fantasy time travel game. An ominous fallen angel with plum feathered wings and a broken copper halo stands in silhouette before a broken ring of light suspended in dark violet geological space. Distant rifts suggest a humble ancient town and a hill beyond in restrained ember light. The image is about a threat to biblical history. No depictions of God or Christ, no violence, no letters or text, no UI, no montage.

**FirstGarden** — 16:9 cinematic 16-bit-era JRPG pixel-art background illustration, premium handcrafted chunky pixel clusters. Broad grassy wilderness of early Genesis in morning light. Foreground path, thornbush, sheep tracks, stream below foothills, a humble cultivated plot beyond and two modestly clothed tiny distant human figures tending it, large golden shafts of dawn ranging through clouds, a small subtle shadow among distant rocks. Chronological time traveler arrival, ancient and untamed, no modern objects, no letters or text, no UI, full bleed.

</details>

### Second adventure — Noah's Valley

The Genesis ending opens a gate to Noah's Valley. The chosen hero, HP, Faith, inventory, score, and used question IDs carry forward. Map Fear and temporary conditions start fresh. Class selection is available on the title screen at the start of a campaign. Resetting the Noah board restores the state the hero brought into the chapter.

The Future Innkeeper greets the hero at a waystation between the two boards. An injured hero can attempt one Easy, Medium, Hard, and Very Hard question in order from the unused campaign-wide pool. Each correct answer restores 1 HP up to the hero's maximum. The gate stays open if the hero skips the quiz or earns zero HP. A hero who arrives at full health receives a random KJV passage from the keeper and can continue immediately. The same full-health rule applies at the roadside inn and supply shelter.

The built-in ImageGen brief for `Assets/Content/Resources/Encounters/FutureWaystation.png` depicts a quiet future tavern in a wide 16-bit style. A dwarf innkeeper in a teal work apron cleans a brass cup beside a warmly lit time gate. The lower third leaves space for dialogue.

The 36-space board adds 12 spaces over Genesis. The Valley Approach winds through the Timber Yard and Supply Clearing. The clearing holds a rest shelter and a chest. The short Pitch Store route takes the hero past burning debris and the strongest concentration of fire-based saboteurs. The longer Stream Path crosses damaged timbers and offers a fork between following the bank and inspecting a supply cache. The two main routes meet at the Scaffold Walk. The final square is in the Ark Forecourt below the entrance ramp.

The ark remains on dry land throughout the board. The location, ramp, construction camp, weather, layout, and sabotage are fictional interpretations. The Flood has yet to begin. The ending preserves Noah's role as the builder who obeyed God. The hero stops the outside interference. [Genesis 6–9, KJV](https://www.biblegateway.com/passage/?search=Genesis%206-9&version=KJV)

| Encounter | Fear effect in the current playtest |
| --- | --- |
| Possessed Firebrand | Charges a fire attack that adds 2 HP of damage on a miss. |
| Possessed Hewer | Adds 1 HP of damage and prevents the Future Warrior from reacting with a shield on that hit. |
| Rope Cutter | Cuts 2 seconds from the following question after a miss. |
| Pitch Bearer | Marks the hero until the next Fear-powered fire hit adds 1 HP of damage. The mark carries between fights on this board. |
| Scaffold Wrecker | Threatens falling timber. An armed debris attack adds 2 HP of damage on a miss. |
| Possessed Overseer | Adds 2 Fear to the shared map pool after paying for the rally. The normal map-wide activation bonus also applies. |
| The Cinder Herald | A 26 HP boss outside the ark. Ember Brand inflicts Hard-tier Burning, Cinder Wave is a telegraphed strike, and Ash Mantle guards against correct-answer damage. Choking Smoke shortens the following question. |

Saboteurs gain the existing random levels and are freed when the possessing spirit is cast out. The dialogue identifies their actions and their master's orders. All balance values above are playtest settings.

The Noah deck has 102 questions, including 24 additional Medium and 24 additional Hard questions added after playtesting. Topics span the ark's construction, the Flood, the covenant, Noah's descendants, and later biblical references. If the chapter's Medium or Hard pool runs out, that difficulty draws from unused questions in the reviewed Bible-wide bank. Both pools share the run's used question IDs with item questions. The construction sabotage, geography, and other fictional scenes appear only in story and encounter dialogue. [Genesis 5–11, KJV](https://www.biblegateway.com/passage/?search=Genesis%205-11&version=KJV) [Later references to Noah, KJV](https://www.biblegateway.com/passage/?search=Isaiah%2054%3A9-10%3B%20Matthew%2024%3A37-39%3B%20Hebrews%2011%3A7%3B%201%20Peter%203%3A20-21&version=KJV)

The built-in ImageGen illustrations live in `Assets/Content/Resources/Story/`. The `NoahValley` brief uses a 16-bit-style panorama with the ark looming over traversable ground, timber heaps, pitch vessels, a stream, and a small lumber fire. The `NoahForecourt` brief uses a wide ground-level arena with the ark's open side entrance and ramp above the fighters, with broken carts, smoke, and small embers at the edges.

### Third adventure — Abraham, The Promised Son

The 48-space board takes place near a fictional encampment during Hagar's pregnancy in the Genesis 16 era. In **The Stolen Voice**, a fallen angel borrows Abram's face and voice, claims Hagar will take Sarai's place as his wife, and orders Sarai to leave before dawn. Abram questions the household while the hero follows the escort. Witnesses in the camp and grazing grounds, a water jar at an overturned cart, and restraints at an abandoned waystation lead to the dry basin. The long route offers rest and supplies, while the guarded ravine offers a shorter approach. False Guides, Camp Infiltrators, and Ravine Ambushers are freed when the possessing spirits are expelled.

The False Witness reveals himself when he admits he used Hagar's pregnancy to lure Sarai out of camp. His Accusing Voice is a telegraphed counter, Borrowed Face is a guard, and False Testimony locks one named Faith ability for the next turn. False Guides still use the six-choice version of False Testimony. Each enemy's Fear activation chance starts 10 percentage points higher on board 3 and remains subject to the existing cap.

Two deception spaces can send the hero back 1d6 spaces along the route they actually walked. The effect triggers on an exact landing and each deception can resolve once per board. A Jordan Memorial Stone is used automatically if carried. Retracing itself skips landing events.

The 56 new Abraham cards cover Genesis 12–21 and have two additional reviewed distractors for False Testimony. The chapter revisits earlier Genesis questions approximately 30% of the time when available, including Creation, Cain and Abel, Noah's descendants, and Babel. Questions already used in the campaign stay unavailable. The rest quiz at the waystation can draw from the campaign-wide pool. [Genesis 10–11, KJV](https://www.biblegateway.com/passage/?search=Genesis%2010-11&version=KJV) [Genesis 12–16, KJV](https://www.biblegateway.com/passage/?search=Genesis%2012-16&version=KJV) [Genesis 19–21, KJV](https://www.biblegateway.com/passage/?search=Genesis%2019-21&version=KJV)

The fictional ending reunites Sarai and Abram. It bridges to their later names, Abraham and Sarah, from Genesis 17. A separate Scripture page summarizes Genesis 21:1–3 and gives God credit for fulfilling his promise. Sarai's departure, the impersonation, and the ambush are fictional. The Genesis 21 episode in which Hagar is sent away happens after Isaac's birth. Mount Moriah is reserved for a later board. [Genesis 21:1–14, KJV](https://www.biblegateway.com/passage/?search=Genesis%2021%3A1-14&version=KJV)

Built-in ImageGen briefs and assets under `Assets/Content/Resources/Story/` include a sunlit limestone board with tents, scrub, an overturned cart, and a dry wadi in `AbrahamWilderness.png`, an open boss arena in `AbrahamBasin.png`, and the moment Sarai sees the cracked disguise in `AbrahamReveal.png`.

### Fourth adventure - Jacob, The False Charge

On the way to meet Esau, Jacob's household is threatened by a fallen angel trying to pass off a fictional attack as Jacob's order. The 60-space nighttime board branches through a guarded ravine or riverside pasture and reunites at a rocky ford for the boss fight. The longer branch offers the optional angel trial at Jabbok Bank. Esau and his men remain outside the encounter roster. The Genesis 33 reconciliation closes the chapter. See the [Jacob board plan](Archived/Jacob_The_False_Charge.md) for story beats, routes, encounters, and the cumulative Genesis 1-33 question pool.

### Map enemy visibility

Use the existing enemy sprites and connected hex paths on every board. Give enemies a thin high-contrast silhouette outline and a subtle backing or ground marker so each sprite reads over bright scenery and deep shadow. Keep level badges legible. Use a distinct small patrol marker and keep it attached during movement so players can distinguish roaming encounters from enemies that only trigger on landing. Check daylight boards and Jacob's night board at 720p and 1080p, especially where two enemies occupy nearby hexes.

### Hero progression

The five-board campaign is the progression target. The current build has four playable boards. Score thresholds for levels 2, 3, and 4 are **5,500**, **14,500**, and **28,500**. These are playtest targets, with level 4 intended to be reached by board 5 on a typical successful run. Heroes gain the same amount of current HP and maximum HP when they level up. The Future Warrior gains 4 per level, the Archaeologist gains 3, the Bible Scholar gains 2, and the Minister gains 1.

At level 5, the next playable map displays **Choose a Gift**. The hero previews the nine gifts and confirms one through a two-column window styled like the existing game menus. See the [gift selection flow](Archived/Gifts_of_the_Spirit.md#choosing-a-gift-on-the-map) and the [gift effects and costs](Archived/Gifts_of_the_Spirit.md#the-nine-proposals).

| Occupation | Level 3 ability | Limit |
| --- | --- | --- |
| Future Warrior | Lay on Hands immediately restores up to 4 HP for 4 Faith. | Once per board |
| Minister | Blessed grants 4 temporary HP for 4 Faith. Incoming damage removes temporary HP first. Any remaining temporary HP is cleared at the end of the fight. | Once per enemy |
| Bible Scholar | Discernment II costs 4 Faith and leaves the correct answer plus one distractor on the next question. | Once per enemy |
| Archaeologist | Summon Treasure generates one random treasure for 4 Faith and uses the normal pouch capacity rules. | Once per board |

## 4. Version 1 scope

Included:

- One player controlling one chosen hero.
- Illustrated 2D board exploration.
- Six-sided die movement.
- Branching routes.
- Timed, four-choice Bible questions.
- Four question difficulties.
- Faith-based attacks and abilities.
- Enemy Fear and special attacks.
- Treasure cards.
- Character health and progression.
- Save and resume.
- At least one complete adventure board.

Not included in the initial release:

- LAN or internet multiplayer.
- A player-controlled party.
- A freely explored 3D world.
- Every biblical book or period.
- Live AI-generated questions during play.

## 5. Board exploration

### Campaign map expansion standard

Expand each campaign board in turn into a 3×3 grid of nine connected, illustrated regions. Each region carries roughly an original board’s worth of landscape at the established scale. Preserve each chapter’s landmark proportions and paint adjoining terrain with aligned roads and waterways. Give players multiple traversable routes, patrol circuits, treasure sites, trapped chests and optional dead ends. Cloud fog reveals roads and encounters through committed travel. The player discovers the route to the boss.

**Proposed rolling fog of war.** Keep the existing soft cloud banks. Let broad swells drift slowly in one direction, with finer wisps moving slightly faster so the clouds seem to roll even when the hero stands still. Anchor the motion to the map through pans and zooms. Keep exploration clearings and concealment fixed to the board, including Noah's hidden worksite. Use the current still appearance for reduced motion. During a playtest, watch an unexplored fork from a stationary hero and check that cloud drift never discloses a route early.

Choose the entrance and destination individually for each chapter. The nine regions define the extent of the artwork. Travel follows roads, fords, passes and other connections that the player can see in that artwork. Two neighboring regions can be hours apart by road. A hero could start in the center, see a destination one region west across a gorge, and circle the valley to reach the only crossing. A descent into a crater could follow a spiral. Sketch the terrain and trace the playable route before assigning hexes. Use the chapter�s Scripture to choose the setting, and identify invented geography in its design notes.

Noah is the next conversion. Start in the southwest settlements and lead outward through towns and countryside to the family’s ark in the northeast. The active layout and acceptance tests are in the [Noah Valley exploration plan](Noah_Valley_Exploration.md).

### Established rules

- Each board represents a biblical period or event.
- The hero rolls a six-sided die and moves along connected spaces.
- Each valid movement roll adds 1 Fear to the shared map pool, regardless of distance or where the roll ends.
- Most encounter spaces contain enemies.
- Passing a stationary enemy uses one step and movement continues. Combat starts when the roll ends on that enemy's square.
- Stepping onto a roaming patrol's square ends the roll and immediately starts combat, even with moves left.
- After each valid hero roll, every active patrol chooses a new unoccupied square, including across trails. During a roll, the hero's square is unavailable. An exposed rest allows one patrol to reach the hero's square and interrupt recovery.
- On a roll or exposed rest, fill any vacancies in the board's original patrol count with surviving stationary enemies. First choose from the route behind the hero, then from reachable enemies ahead, then from any remaining stationary enemies. A recruit keeps their level and special. Their map marker switches to the patrol marker when they move.

### Field actions

After landing exactly on an empty ordinary space, **Search / Rest** appears beside the board controls. Search costs 4 Faith and has a 35% chance to find a treasure. Allow one search per eligible space per board. Search and rest each add 1 world Fear.

A rest costs no Faith and can restore 1 HP and 1 Faith. Allow up to four attempts per landing before requiring a roll. An exposed rest moves the patrols first. A patrol reaching the hero starts combat and the used attempt grants no recovery.

**Camping Gear** is reusable and can add 1 HP and 1 Faith to one successful rest per landing. If the player selects it, raise the tent, hold for five seconds, then move patrols and animate packing up the camp before recovery or combat. **Camouflage** is a single-use drop that skips patrol movement for one rest. The player can use both on the same rest. Camouflage is consumed when the player commits, and world Fear rises as usual.
- Other spaces provide treasure, rest, or story events.
- The board HUD shows the latest named landmark the hero passed or landed on. Dark hex outlines mark the playable spaces and reveal the local terrain illustration through their centers.
- Encounters can contain more than one enemy.
- The last square always contains a fallen-angel boss.
- Reaching the final square stops movement and immediately starts the fallen angel's trivia battle, even when the hero has moves left.

### Space types

- Start
- Enemy encounter
- Treasure chest
- Resting place / inn. Open the illustrated inn only when the roll ends on its square. The player answers four required questions in Easy, Medium, Hard, Very Hard order. The prototype uses 15 seconds per question. Each correct answer restores 1 HP up to maximum health. With zero correct answers the player is turned away. After the result, roll again to continue.
  - Show the inn first, then overlay a dwarven innkeeper drying a mug. His untimed dialogue explains how to earn a room before the player begins the questions.
- Story event
- Final boss

### Decisions still needed

- Exact board size and number of routes.
- How route selection works when a die roll crosses a fork.
- Whether cleared encounters remain cleared.
- Resting-place costs and how revisits work.
- Rules for retreating or revisiting spaces.
- What happens after losing a battle.

## 6. Heroes and occupations

See the [Character window implementation plan](Archived/Character_Window.md) for the Menu entry, Stats, Abilities, Equipment, Status Effects, and pause behavior.

Each occupation needs:

- Starting health and health growth.
- Starting Faith and maximum Faith.
- A basic offensive action.
- Active special abilities.
- Survival options.
- A randomly triggered angel-assisted passive.
- Equipment and progression.
- An accompanying angel.
- A distinct visual identity.

### Warrior from the Future

Established level 1 equipment:

- Sword of Truth
- Shield of Faith

Starting health is 12 HP. Earned Faith carries from battle to battle.

| Warrior action | Effect |
|---|---|
| Correct Easy attack answer | A 1 HP hit is available. |
| Sword of Truth, 2 Faith | Add 2 damage on a hit, increasing to 3 at level 3 for the same cost. |
| Shield of Faith, 2 Faith | React to a miss. Block half the incoming damage, rounded down with a minimum of 1. At level 3 the shield costs 3 Faith and a success leaves one-third of the damage, rounded down. |

Shield of Faith succeeds 100%, 70%, 55%, and 35% of the time on Easy through Very Hard. A failed block still costs Faith. Double Strike unlocks at level 2 for 8 Faith. It reserves 8 maximum Faith and has a 35% chance per hit to double the attack. The reservation lifts when it triggers or the battle ends, and it can be armed again after earning 8 Faith.

To design:

- Later equipment, including a possible holy railgun.
- Level progression.
- Michael the Archangel's role.

### Bible Scholar

Starts with 10 HP and attacks with a crooked walking stick. Discernment (3 Faith) hides one wrong answer on the next question. Scriptural Rebuke (3 Faith) rolls once per question, either as the initial action or as a reaction to a readied Fear move before difficulty selection. The reaction preserves Discernment. Success interrupts the pending move, prevents fresh Fear checks and adds 2 damage on a correct attack. Resistance spends the Faith and grants no bonus. Existing effects persist. Equal-level suppression starts at 90% against ordinary enemies, 75% against lieutenants and 55% against bosses. Add one percentage point per Scholar level beyond 1 and three per level advantage (matchup adjustment capped at +/-9), then cap at 95%. A resisted cast leaves the usual Fear roll available. The follow-up staff hit counts as melee. Its bonus rises to 3 at level 4 for the same cost. Steady Mind blocks 1 HP for 2 Faith at level 1, then 2 HP for 3 Faith at level 2. Call Fire Down unlocks at level 4 for 8 Faith. It doubles damage on a correct answer, with a 25% chance to triple it. A surviving enemy cannot ready Fear abilities for the next 1d4 questions. A special already readied for the hit resolves by its usual rules. During the stun, wrong answers still trigger normal attacks. Another hit refreshes the stun only if its roll lasts longer than the turns remaining.

### Archaeologist

Starts with 12 HP and attacks with a whip. Guided Survey (2 Faith) lowers the question by one tier when the lower tier is available. Expose Weakness (3 Faith) adds 2 damage on a correct answer and bypasses the enemy's guard. Fieldcraft costs 3 Faith to activate and has a 45% chance to block 2 HP on each incoming hit. The active skill reserves 3 maximum Faith. At level 4, spending 6 more Faith upgrades it to block 3 HP at the same odds and reserve 9 maximum Faith total. Deactivating it or ending the battle releases the reservation. Deactivation does not refund the spent Faith.

### Minister

Starts with 11 HP and casts lightning from an open Bible during an attack. Healing Prayer costs 4 Faith and restores up to 1 HP on a correct answer at levels 1 and 2. At level 3 it upgrades to 6 Faith and restores up to 2 HP. Rebuke Darkness (3 Faith) adds 2 damage on a correct answer. Divine Intervention costs 4 Faith to arm and reserves 4 maximum Faith until it triggers or the battle ends. It automatically leaves the Minister at 1 HP on the first lethal hit. It can trigger once per battle and cannot be manually deactivated. Future multiplayer permits targeting allies.

Choose a class at Start to preview its portrait, health, and skills. Confirm the class to begin playing it. Each class starts with an 8-Faith cap that grows with promotions. Faith committed before a question is spent even on a miss. The combat HUD shows the current cap after any active reservation.

## 7. Bible questions

### Established difficulties and Faith rewards

| Difficulty | Faith earned on a correct answer |
|------------|----------------------------------|
| Easy       | 0                                |
| Medium     | 1                                |
| Hard       | 2                                |
| Very Hard  | 3                                |

The player chooses difficulty for offensive questions unless an
enemy effect restricts the available choices.

The first map has 50 KJV questions across four tiers:

| Difficulty | Count | What the question asks for |
|------------|-------|---------------------------|
| Easy       | 13    | Recognize a familiar person, place, event, or detail in the main story. |
| Medium     | 13    | Recall a specific action, response, or consequence in the account. |
| Hard       | 12    | Recall a less familiar detail, name, or direct statement in a related passage. |
| Very Hard  | 12    | Distinguish related names, places, or details through closer reading and later references to Cain and Abel. |

Enemies determine difficulty for their attacks.

### Question records

Each question should contain:

- Unique question ID.
- Question text.
- Four choices with stable answer IDs.
- Correct answer ID.
- Difficulty.
- Biblical book and passage reference.
- Topic and event tags.
- Translation.
- Short explanation.
- Review status.

Stable answer IDs ensure that rearranging choices cannot change
which answer is correct.

### Content rules

- Use a reviewed question bank.
- Do not generate unverified questions during gameplay.
- Avoid ambiguous wording and multiple defensible answers.
- Difficulty should reflect knowledge depth.
- Separate biblical facts from fictional mission content.
- Review the question before allowing it into normal play.

The first map draws from Creation and Eden, Cain and Abel and their immediate family lines, and passages elsewhere in the Bible that refer to Cain or Abel. Question scope for later maps remains open.
- Question repetition rules.
- When explanations appear.
- Initial question-bank size.

## 8. Combat and Faith

### Established direction

- Correct answers generate Faith.
- Faith powers attacks, abilities, and treasure cards.
- Heroes can store Faith.
- Incorrect answers and timeouts fail.
- Random passives activate under defined conditions.
- Every occupation must function without other players.

### Proposed turn sequence — not yet finalized

1. Reveal the enemy with its portrait and a randomly selected taunt. Wait for Begin Battle.
2. If the hero has stored Faith, offer affordable abilities and a basic action. Pay for the chosen ability immediately. With zero Faith, go straight to difficulty selection.
3. Let the player choose a difficulty. Check whether the enemy uses an affordable Fear skill. Apply any effect on the chosen difficulty before drawing and displaying the question.
4. Start the countdown once the question and choices appear. Accept one answer or resolve a timeout.
5. Resolve the chosen action and any enemy effect. Spent Faith stays spent after a wrong answer or timeout. In the damage playtest, Easy, Medium, Hard, and Very Hard are worth 1, 2, 3, and 4 HP respectively. A correct answer deals that much base damage and earns Faith based on the difficulty shown.
6. A wrong answer or timeout triggers a readied offensive special or heal at full strength. A correct answer can interrupt or weaken a telegraphed special and may trigger an enemy guard. Apply an announced counterattack before offering the hero a reactive defense. See section 10.
7. Track Fear on actual player damage and advance the fight.

The current prototype commits attacking Faith before question selection. Faith earned on one question is available for later turns. Shield of Faith can react to an incoming hit, and the Fallen Angel has one Fear reaction in the boss playtest.

### Decisions still needed

- Which defenses react to an incoming hit and which are prepared as an action.
- The costs and effects of Parry and any other reactive defenses.
- Starting Faith and storage limits.
- Turn order when several enemies are present.
- Whether offensive failures cause immediate counterattacks.
- Critical-hit rules.
- Healing and defensive ability formulas.

Earlier energy-system proposals are superseded by the Faith system.
Do not implement them unless explicitly adopted again.

### Proposed reactive defenses

After a wrong answer or timeout, determine the incoming damage. If the hero has an applicable defense and enough Faith left to pay for it, offer one untimed choice before applying damage. Show the incoming damage, the effect and cost of each available defense, and an option to take the hit and save Faith. Use the remaining Faith after any pre-question expenditure. Apply the final damage and count only health actually lost toward map Fear.

- **Shield of Faith:** spend Faith for a tier-based chance to reduce the current hit. See the Warrior section for costs, odds, and damage reduction.
- **Parry:** offer it only to a hero who has the skill. Cost and effect are open.
- **Divine Intervention (Priest):** offer it only if the hit would reduce the hero to zero HP. Spend 4 Faith to survive that hit at exactly 1 HP.

## 9. Timers and speed bonuses

### Current baseline proposal

- Normal question deadline: 15 seconds.
- Start timing only after the question and all choices are visible.
- Display seconds and a dotted countdown along the bottom and side of the answer area. Show how many points a correct answer would currently earn.
- Timeout counts as an incorrect answer.
- Accept one final submitted answer.
- Lock the answer immediately after submission.

### Proposed speed damage

Original idea:

- Add 1 damage for each complete 5 seconds remaining.

Possible balancing adjustment:

- Speed bonus cannot exceed the Faith spent on the attack.

Neither the final formula nor its interaction with modified timers
has been approved.

### Enemy timer effects

- Enemies may shorten the deadline.
- Maximum proposed reduction: 7 seconds.
- With a 15-second baseline, this leaves 8 seconds.
- Display active timer modifiers clearly.

### Answer scrambling

An enemy may rearrange the same four choices at a specified
countdown point, such as 8 seconds remaining.

Implementation requirements:

- Preserve answer identities and correctness.
- Never alter an already submitted answer.
- Clearly signal the rearrangement.
- Prevent accidental submission while choices are moving.

To decide:

- Whether the countdown pauses during rearrangement.
- Whether scrambling and time reduction can stack.
- How accessibility settings affect timed gameplay.
- How bonus damage is calculated when the timer is modified.

## 10. Enemies and Fear

See [Boss Abilities](Archived/Boss_Abilities.md) for the boss encounters, difficulty-based interrupts, and Burning rules. See [Normal Enemy Specials](Archived/Normal_Enemy_Specials.md) for the current regular-enemy roster, Fear effects, and animation coverage.

### Enemy categories

- People from the biblical period.
- Future hunters and raiders.
- Possessed people.
- Demons.
- Fallen angels.

Every board's final boss is a fallen angel.

### Fear concept

Each valid movement roll grants 1 Fear to a shared map pool. Every 4 HP of
damage actually taken by the player grants 1 additional Fear. Carry partial
damage totals forward on the current map. Each point currently in the
shared pool adds 3 percentage points to the chance of a Fear special for
all enemies, including bosses. The bonus drops as shared Fear is spent
and resets with the pool when the map changes.

### Environmental Fear (future proposal)

**Implemented for playtesting.** Environmental Fear draws from the same
world Fear pool as enemy specials.
A board bane must cost between 10 and 14 world Fear. Only effects the
pool can afford and the current board supports are eligible. Start with
a 25% activation chance. Each point of world Fear above 14 adds 2
percentage points. After a board bane takes hold, reduce the base to 5%.
The 5% base lasts for the rest of that board, and the bonus above 14
still applies. The activation base resets to 25% on the next board.

Make one activation check per committed movement roll,
before determining movement distance, using the pool at the start of
the roll. Apply the normal +1 world Fear from the roll only once,
including when Slowed calls for two dice. Spend the selected cost and
lower the base only when the effect successfully applies. A failed
check or a ward that prevents the effect leaves the pool and boon intact.

Only one board effect can be active at a time. Skip activation checks
while a board bane is active. It persists across rolls and encounters
until a confirmed boon replaces it, the Alabaster Box clears it, or the
board ends. Clearing a bane resumes activation checks at the 5% base. When Fear takes
hold on a board with an active boon, it automatically cancels the boon.
Announce both changes. Canceled boons do not resume. Activating a boon
over a bane uses the same confirmation as replacing a boon. Individual
harmful statuses already applied by a bane follow their own cleanup
rules, subject to playtest.

| Board bane | Fear cost | Rule |
| --- | ---: | --- |
| Fear | 14 | On each occupied regular-enemy space the hero would normally pass through, roll an independent 20% chance to stop movement and begin combat. Continue the movement on a miss and check again at each eligible enemy. Exact landings, existing patrol interceptions and boss stops use their normal rules. |
| Poison Cloud | 12 | Every six spaces actually traveled, lose 1 HP and gain Poisoned. Track progress across rolls. Apply one Poisoned status that carries into the next fight, with no duplicate stacks. Each six-space trigger still deals its own 1 HP. |
| Doubt | 10 | Every six spaces actually traveled, lose 1 Faith, down to zero. Track progress across rolls. |
| Slowed | 10 | While active, each movement roll has a 30% chance to roll two d6 and use the lower result. Otherwise roll the normal single die. The 30% roll applies the penalty for that movement. It does not activate or spend Fear on the board bane again. |

For the six-space effects, start progress at zero when the bane applies.
Count forward spaces actually moved, including a partial roll before an
interception. Do not count resting, unused movement or forced setbacks.

#### Additional approved banes

| Board bane | Fear cost | Rule |
| --- | ---: | --- |
| Ashfall | 11 | Shorten only the first question of each encounter by 2 seconds while active. Start with Noah and other maps where the terrain supports ash. |
| Tangled Trails | 10 | A field search adds 1d4 voucher points instead of 1d8 while active. Keep the existing search base and saved voucher balance. |

An interruption chance of 20% on each eligible enemy means about a 49%
chance of at least one interruption when crossing three enemies. Test
that alongside a late-board roll after the Fear pool has built up.
Keep the first wave small and compare the loss of a boon and the cost
of each bane with the player's opportunities to replace it.

See [Recovery treasures and consumables](Item_Drop_Rates.md#recovery-treasures-and-consumables)
for effect replacement. See [Board boons and banes](Archived/Combat_Status_and_Fear_Visuals.md#board-boons-and-banes)
for visible cues and reduced-motion presentation.

### Established Fear timing

- A successful activation roll readies a special for that enemy. A rising sound and purple aura announce the charge. Readying it spends no Fear.
- A correct answer at the required tier cancels a readied offensive special without spending Fear. See the [dice and Fear rules](Archived/Dice_and_Fear_Proposals.md) for the Medium floor and partial counters. A readied guard only spends Fear when it absorbs damage. Later questions run a fresh activation check.
- A wrong answer or timeout triggers a readied offensive special or heal and spends its Fear cost if it takes effect. A cloak that prevents the move leaves the enemy's Fear unspent. A timeout follows the same damage, defense, and Fear rules as a wrong answer.
- Apply any immediate damage modifier before offering a reactive defense. The miss triggers the special even when a defense absorbs the resulting damage. Effects that change a timer, choice order, or difficulty apply to a later question because the miss that paid for them has already resolved.

**Pressure (8 Fear)** locks Easy and Medium on the following question after a miss or timeout. Hard and Very Hard remain available when their decks have questions. If both are exhausted, the game offers the hardest remaining tier. The False Witness, Possessed Overseer, and Camp Infiltrator can use Pressure in the current playtest. The Jordan Memorial Stone can clear it. The reusable Traveler's Cloak can remove it for 4 Faith when randomly selected from active harmful statuses.

### Approved enemy levels and Fear odds

Regular enemies can be levels 1–4. Roll a level independently of enemy type when the board places an encounter. Show the level with the enemy name and keep it fixed while a patrol moves. The opening Warrior remains a Warrior. The weights, HP increase, and level 4 starting Fear below are playtest settings.

| Level | Proposed chance to appear | Local starting Fear | Base activation chance | Bonus per Faith committed | Chance with 4 Faith committed, before map bonus |
|---|---:|---:|---:|---:|---:|
| 1 | 40% | 0 | 10% | +5 points | 30% |
| 2 | 30% | 1 | 13% | +8 points | 45% |
| 3 | 20% | 2 | 16% | +11 points | 60% |
| 4 | 10% | 3 | 19% | +14 points | 75% |

Each trail also has one randomly chosen camp with a minimum level of 2. Higher-level enemies show their level on the board and in their introduction.

Keep each type's current HP at level 1. Add 2 HP per level above 1 as a first balance test.

| Enemy | Level 1 HP | Level 2 HP | Level 3 HP | Level 4 HP |
|---|---:|---:|---:|---:|
| Warrior | 12 | 14 | 16 | 18 |
| Bowman | 10 | 12 | 14 | 16 |
| False Prophet | 8 | 10 | 12 | 14 |
| Future Thug | 4 | 6 | 8 | 10 |

#### Activation flow

1. Give each enemy its standard attack and one randomly selected special from its type's list. A standard hit still uses the question's 1–4 HP damage, based on difficulty.
2. Before each attack question, after the hero commits or saves Faith, check the equipped special if it is affordable and has neither been readied nor used. The chance is the level's base chance plus its bonus for each Faith committed this turn, plus 3 percentage points per current shared Fear, capped at 85%. For example, a level 2 foe facing a 2-Faith attack rolls at 29% before the map bonus.
3. Announce a readied special by name and show its cost. A failed activation check can be retried next turn. A correct answer at the announced counter tier clears the special without spending Fear. Later questions get a fresh activation roll.
4. On a wrong answer or timeout, spend local Fear first and cover the rest from the map pool. Spending shared Fear lowers the activation bonus for future checks. Credit any Fear from the current hit after paying for the special. A special can fire once per encounter.

### Approved enemy special moves

The [regular enemy reference](Archived/Normal_Enemy_Specials.md) documents the current timing for counters, guards, and other Fear moves. A queued effect applies only within that fight. Show its name at the affected choice or timer. If a move would restrict the next question, preserve at least one difficulty with unused questions. A scramble rearranges the choices while preserving their answer IDs and the correct answer.

#### Warrior

| Special | Fear cost | Proposed effect |
|---|---:|---|
| Shield Parry | 1 | Raise a guard that absorbs up to 1 HP from the hero's next successful hit. |
| Counter Strike | 2 | Add 1 HP to the current hit before the hero can react with a defense. |
| Ferocious Taunt | 3 | On the next turn, raise the selected question by one difficulty. If a two-step increase is available, give it a 25% chance. Show the final difficulty and risk before the timer starts. If no higher tier has a question, keep the selected tier. |
| Dirty Tricks | 2 | Block Easy on the next question if another tier still has an unused question. |

#### Bowman

| Special | Fear cost | Proposed effect |
|---|---:|---|
| Ranging Shot | 1 | Add 1 HP to the current hit. |
| Pinning Shot | 1 | Shorten the next question's timer by 2 seconds. |
| Shield Pin | 2 | Disable Shield of Faith for the next question only. The current hit still allows a defense. |
| Critical Shot | 3 | Double the current hit's base damage, capped at 2 extra HP. Apply any defense afterward. |

#### False Prophet

| Special | Fear cost | Proposed effect |
|---|---:|---|
| False Counsel | 1 | Shuffle the next question's four answers once at the halfway mark if it is still unanswered. Announce the pending shuffle when the question opens. |
| Counterfeit Reward | 2 | On the next question, reduce the Faith reward for a correct answer by 1, with a minimum of zero. Show the reduced reward before the player chooses. |
| Loaded Choice | 2 | Lock the highest tier that still has unused questions for the next turn, provided at least one other tier is available. |
| False Truce | 3 | Gain a 2 HP guard against the hero's next successful hit. |

#### Future Thug

| Special | Fear cost | Proposed effect |
|---|---:|---|
| Intimidation | 1 | Shorten the next question's timer by 2 seconds. |
| Cheap Shot | 2 | Add 1 HP to the current hit, or 2 HP if the hero committed Faith to that attack. |
| Shakedown | 2 | Take up to 2 uncommitted Faith in place of the normal HP hit. Medium or higher interrupts it. |
| Ambush | 3 | Add 1 HP to the current hit and shorten the next question's timer by 2 seconds. |

#### Fallen Angel

The Fallen Angel starts at 24 HP, above the level 4 Warrior's 18 HP, and starts with 5 local Fear under the Jacob playtest's board-based boss scaling. Its activation chance is 30%, plus 5 percentage points per committed Faith, the current map bonus, and up to 35 percentage points scaled to the share of its maximum HP it has lost. The final chance is capped at 85%. Dark Guard pays its cost when it absorbs damage. Dread Blade, Renewal, and Dread Cry round out the current loadout. The [boss reference](Archived/Boss_Abilities.md) records current effects and costs.

| Special | Fear cost | Proposed effect |
|---|---:|---|
| Dark Guard | 1 | Raise a guard that absorbs up to 1 HP from the next successful hit. |
| Dread Cry | 2 | Shorten the next question's timer by 3 seconds. |
| Fallen Blade | 2 | Add 2 HP to the current hit before the hero's reactive defense. |
| Veil of Doubt | 3 | Shuffle the next question's choices once halfway through and reduce its Faith reward by 1, with a minimum of zero. |

### Enemy targeting

Version 1 attacks target the single hero.

Future multiplayer targeting will use weighted rules based on
observable actions, such as damage dealt, healing, vulnerability,
and protective effects.

### Decisions still needed

- Review the HP curve, level weights, costs, activation cap, and whether late-map odds leave enough room for player choices.
- Confirm whether to begin with one special per enemy and the proposed local-Fear-first payment.
- Review readability for temporary restrictions, then define a distinct pose, effect, or animation for each approved move.
- Playtest the rules and add distinct enemy effects and poses as the move presentation develops.

## 11. Enemy attacks and defense

Planned model:

- A single-target attack presents the targeted hero with a question.
- Correct answer avoids the attack.
- Wrong answer or timeout allows the attack to hit.
- Protection and passive abilities modify the resulting damage.

Area attacks:

- In single-player, the hero answers once.
- In future multiplayer, each affected player answers independently.
- Each player's result determines whether their own hero is hit.

To finalize:

- Defense-question difficulty.
- Whether defense success grants Faith.
- Damage, critical chances, and status effects.
- Limits on repeated enemy attacks and question volume.

## 12. Treasure cards

See [Item Drop Rates and Loot Balance](Item_Drop_Rates.md) for class-specific combat and search vouchers, guaranteed chest items, weighted tables, and limited Waystation merchant stock.

### Chest and enemy drops

A chest or regular-enemy victory can offer a gear upgrade when the hero is eligible. Otherwise each chest draws one item from the pool, and regular victories have a 40% playtest chance to drop a consumable. An item drop shows a burst over the hero on the board and an acknowledgement before play resumes. The pouch displays the current number of unique item types. A later chest or encounter can award the same item again. Each copy is used once. The pouch holds up to three item types, four Hedge of Protection copies, and one Safe Passage. When a new item type would exceed the limit, choose a full stack to discard for it or pass on the offer. An extra copy of a capped stack is left behind. An item stays in the pouch if its effect is unavailable.

Battle items can be used from the pouch before opening a question. Use Safe Passage on the regular encounter's introduction to clear it without a fight or drop. The healing scroll is used from the board pouch before a roll. It asks one question at each difficulty in order and restores 1 HP per correct answer up to the class maximum. The scroll stays available at full HP or when any tier lacks an unused question.

Some cards are fictional keepsakes inspired by the passages below, including passages later than the Genesis setting.

| Treasure | Biblical reference | One-use game effect |
|---|---|---|
| Bronze Serpent Token | [Numbers 21:8–9](https://www.biblegateway.com/passage/?search=Numbers+21%3A8-9&version=KJV) | Remove Poisoned. |
| Jordan Memorial Stone | [Joshua 4:4–7](https://www.biblegateway.com/passage/?search=Joshua+4%3A4-7&version=KJV) | Clear all question-tier locks currently affecting the hero. |
| Samaritan's Oil and Wine | [Luke 10:33–35](https://www.biblegateway.com/passage/?search=Luke+10%3A33-35&version=KJV) | Recover up to 3 HP. |
| Manna Jar | [Exodus 16:32–34](https://www.biblegateway.com/passage/?search=Exodus+16%3A32-34&version=KJV) | Recover up to 2 Faith. |
| David's Smooth Stone | [1 Samuel 17:40, 49](https://www.biblegateway.com/passage/?search=1+Samuel+17%3A40%2C49&version=KJV) | Add 2 HP damage to the next question if the hero answers correctly. |
| Scroll of Healing | Fictional item | Start a four-question recovery quiz outside combat. |
| Hedge of Protection | Fictional prayer inspired by Job 1:10 | Absorb 1 HP on the next wrong answer or timeout. The prayer stays active after a correct answer. |
| Safe Passage | Fictional item | Skip a regular encounter. The final boss always fights. |
| Lamp Oil | Fictional item | Add 3 seconds to the next combat question. |
| Traveler's Cloak | Fictional item | Spend 4 Faith to remove one random active harmful status. The cloak stays in inventory for reuse. See the [cloak redesign](Archived/Boss_Abilities.md#travelers-cloak-redesign). |

### Enemy moves that apply conditions

These are additional moves in the Fear pools. The enemy readies them normally and pays on a miss or timeout. Conditions expire when combat ends. Tier locks always leave at least one tier with unused questions available.

| Enemy move | Fear cost | Condition | Treasure that removes it |
|---|---:|---|---|
| Bowman · Venom Arrow | 2 | Poisoned. Starting with the next question, each wrong answer or timeout adds 1 HP to the incoming hit. Poison damage can be blocked by the hero's normal defense. | Bronze Serpent Token |
| Warrior · Dirty Tricks | 2 | Blocks Easy for the next question. | Jordan Memorial Stone |
| False Prophet · Words of Doubt | 2 | Blocks Easy and Medium for the next question. | Jordan Memorial Stone |
| False Prophet · Loaded Choice | 2 | Blocks the highest available tier for the next question. | Jordan Memorial Stone |

### Later treasure concepts

Examples:

- Healing Potion
- Prayer of Defense
- Time Dilation
- Borrowed Moment
- Protective Ward

Each card needs:

- Unique ID.
- Description.
- Faith cost.
- Valid target.
- Effect and duration.
- Activation timing.
- Consumption rules.

Timer-card concept:

- Slow a countdown or add time.
- Activate immediately during a question.
- Do not require a second question to activate.

To decide:

- Whether other cards require a correct answer.
- Whether failed use consumes the card.
- Whether card use consumes the main action.
- Inventory limits.
- Timer-effect stacking limits.

## 13. Progression and saving

Planned systems:

- Experience and levels.
- Occupation-dependent health growth.
- Equipment upgrades.
- New or improved abilities.
- Adventure completion.
- Save and resume.

### Named campaign saves

New game requires a unique save name. Names are compared without regard to capitalization. The game writes the
first checkpoint when the hero enters the first playable board and updates
that same slot each time the hero enters another board, after any waystation
recovery. Returning to the title or quitting leaves the latest checkpoint
available under **Load game**. The player can permanently delete a selected checkpoint after confirming its name.

A versioned checkpoint records the board, occupation, entry HP, Faith,
cumulative score, gear upgrades, inventory, previously used question IDs, and encounter seed.
The hero's level follows from the saved score. Loading places the hero on the
saved board's starting space. Movement, encounters, and any gains or losses
after that checkpoint are replayed from the start of the board.

Exact progression and defeat penalties will be designed later.

See [Equipment, Enemy Health, and Levels 5–10](Equipment_and_Progression.md) for post-Jacob gear perks, enemy health targets, and trivia supply.

### Gear upgrades and Faith capacity

Gear upgrades are permanent for the current campaign and take effect as soon as the hero equips them. The player chooses where to apply each +1, using the equipment appropriate to their class. The first playtest permits one accepted upgrade at level 1 and one at level 3. A missed opportunity can be claimed later while still at that odd level. Slots can stack to +2. Playtest drop odds are 30% for a chest or cache and 25% for a regular enemy victory when eligible. Gear occupies no treasure-pouch slots.

A weapon upgrade can add its bonus on a correct answer. Armor can subtract its bonus on a miss or timeout before temporary HP and reactive defenses. Each has a percentage chance of 5 per hero level plus 3 per currently stored Faith point. Use the Faith present after the player pays for an action and before the current answer grants Faith. This lets armor occasionally block a 1 HP hit while keeping Easy misses risky.

All heroes start with capacity for 8 Faith. Each promotion adds 1 for the Future Warrior, 2 for the Archaeologist, 3 for the Bible Scholar, and 4 for the Minister.

The end credits roll after the last chapter's epilogue. Adding another chapter to the campaign sequence moves the credits to the new final chapter. The title screen's **Credits** button opens the same acknowledgments for manual reading. Boss battles use the dedicated Boss Assault loop.

### Contributor credits

Keep these acknowledgments in both credits views for future releases, alongside the existing creator, creative ideas, production and music credits.

**Creative Contributors & Playtesters**

- **Sarah Gamble** — Adventure board concepts, story development, character ability ideas, gameplay feedback and playtesting.
- **Drubles** — Creative direction, gameplay design and feedback, character development, spiritual themes, the Armor of God concept and playtesting. [YouTube](https://www.youtube.com/@drubles_1) · [Twitch](https://www.twitch.tv/drubles_64) · [TikTok](https://www.tiktok.com/@drubles4)

**Playtesters**

- **Kelly Dierker**
- **Josh Dierker**

Drubles' links open in the player's default browser. Close both credits views with special thanks to Jesus Christ for all He has done in our lives and for making this game possible.

## 14. Code architecture

### Platform and development tools

- **Unity Hub** manages Editor versions, install modules, and projects.
- **Unity Editor** handles scenes, graphics, animation, interface, audio, and game assembly. Use C# for gameplay and build a standalone Windows PC release.
- **Visual Studio or VS Code** provides C# editing and debugging with Unity integration.
- **Codex** helps with coding, explanations, and troubleshooting.
- **Blender** is optional for models, animations, and rendered assets.
- **Git** tracks changes and project history.

Before project creation, confirm Unity Hub access, a supported Unity LTS Editor, Windows standalone build support, an editor with C# and Unity integration, and access to the Git repository. Review the recommended latest patch of Unity 6.3 LTS and the Universal 2D template. The template configures Unity's 2D renderer for illustrated boards and lighting. Character art remains an open decision.

### Rules

Implement board movement, combat, resources, timers, effects, and progression in plain C# where practical. Unity presentation uses the session's command interface to request game actions.

### Content

Store questions, boards, heroes, enemies, abilities, equipment, and cards in structured content assets outside scenes. Use ScriptableObjects for shared definitions that benefit from Inspector editing and asset references. Use serializable C# data for nested or bulk records such as questions and answer choices. Preserve stable question and answer IDs for lookup and grading. Keep mutable runtime state separate from content definitions.

### Presentation

Unity scenes, prefabs, and components handle screens, controls, artwork, animation, sound, and feedback. They submit commands and display the resulting state.

### Persistence

Save runtime state as versioned serializable C# data. Resolve stable content IDs against their definitions on load and keep save-format upgrades separate from game rules.

### Session control

The local session owns authoritative runtime state, including health, Faith, inventory, position, and turns. It validates player commands and manages ownership. A future multiplayer host can use the same command boundary. Networking is deferred to Phases 10 and 11.

Use explicit commands such as:

- RollDie
- ChooseRoute
- ChooseDifficulty
- SubmitAnswer
- UseAbility
- UseCard
- EndTurn

Rules validate commands before changing the game state.

Use centrally controlled randomness for dice, enemy decisions,
question selection, and passive effects.

Keep correct answers out of any future multiplayer client data
until they can safely be revealed.

## 15. Development phases

### Phase 0 — Establish the foundation

1. Inspect the workspace and check Unity Hub, installed Editor versions, Git, and C# editor support.
2. Review the supported Unity LTS release and suggested template before project creation. Confirm any required installs or Editor modules in Hub.
3. After setup is confirmed, create the Unity project, prepare Git for Unity files, and set up folders for scenes, content, rules, and presentation under `Assets/`.
4. Create a placeholder title scene, run it in Unity Play mode, and build and launch the standalone Windows version using a Windows build profile.
5. Record the exact Editor version, launch steps, first playable scope, and open decisions.

#### First milestone

The Windows executable opens and displays an Invisible Wars title screen. The same scene runs in Unity Play mode for development.

Reached on December 7, 2026. The first standalone Windows x64 build launched and displayed the title screen. The project uses the Universal 2D template and Unity 6.3 LTS (6000.3.30f1). Open `Assets/Scenes/TitleScreen.unity` from the Unity project to edit the scene. To rerun this build, open `Invisible Wars/Builds/Invisible Wars.exe` from the workspace and keep the generated files beside it.

#### First playable target

- One player controls the level 1 Warrior on a compact practice board with one fork.
- The player rolls a six-sided die, chooses a route at the fork, and resolves the destination space. Movement ends at the final square.
- One complete fight demonstrates timed Bible trivia, Faith, Sword of Truth, enemy attacks, victory, and defeat. Use a small reviewed question set with Scripture references and explanations.
- Use placeholder spaces, characters, and encounter labels while prototyping. The illustrated Genesis adventure follows in Phase 5.

#### Proposed first fight rules for the prototype

- One Warrior fights one enemy. The Warrior starts at 12 health and carries Faith between encounters. The Fallen Angel has 24 HP. Starting Faith capacity is 8 and the test uses question-tier damage.
- Start with the Warrior. The player chooses a question difficulty. Display all four choices, then allow 15 seconds for one final answer. A timeout counts as a wrong answer.
- A correct offensive answer grants 0–3 Faith based on difficulty, up to the cap. The Warrior can spend 2 Faith to add 2 damage on a correct answer.
- A wrong offensive answer ends the Warrior's turn. Actual damage taken, including damage on a failed defense, builds shared map Fear under the rules in Section 10.
- On a wrong answer or timeout, apply the question's difficulty damage immediately. If the Warrior survives, start the next round.
- At 0 enemy health the player wins. At 0 Warrior health the player loses. End the encounter immediately on either result.

The boss health, starting Faith, Faith capacity, base damage, and defense difficulty are playtest settings. Board revisit and defeat recovery rules, Fear costs and payment priority, speed bonuses, accessibility settings, and the question bank's reference translation remain open.

### Phase 1 — Build the board prototype

Tasks:

- Create a Unity board scene with a small placeholder board.
- Add connected spaces and one fork.
- Implement the six-sided die.
- Animate hero movement.
- Resolve destination spaces.
- Stop at the final boss square.

Complete when:

The player can traverse the board and trigger different space types.

Open `Assets/Scenes/GeneratedBoardPrototype.unity` and press Play to roll a six-sided die and test the 24-space Genesis Wilderness layout. The shared approach includes a stationary Warrior who fights on an exact landing. At the fork, Pine Trail offers the inn and Ravine Trail offers the treasure chest. Both require an exact landing to activate. Both trails meet before the Fallen Angel, whose trivia battle starts even if the roll has steps left. The board shows current HP, Faith, and map Fear. Reset returns the hero to Start.

The illustrated map runs from the family’s cultivated fields through Abel’s grazing grounds, a shallow stone ford, thorn country, and wooded foothills. The dark soil and weedy field margins, wildflower meadows, stream reeds, thickets, and shaded rock outcrops distinguish the areas. The board spaces and paths sit above the illustration so their positions can be adjusted independently.

The Future Warrior uses a Blender-rendered walking sprite. Enemy sprites show the occupant of each encounter space before the roll. The shared opening Warrior is fixed. Each new run draws a Warrior, Bowman, False Prophet, or Future Thug independently for the other camps and two patrols. Camps require an exact landing. The patrols start on different trails and then roam across the board on each roll. Stepping onto a patrol ends the roll and starts combat immediately. Clearing a patrol that stopped the hero on a chest or supply cache gives access to that treasure. The inn still requires an exact landing. Defeated encounters clear for the rest of the run and their squares become available to wandering patrols. The four enemy types use the current trivia combat rules and start with 12, 10, 8, and 8 HP respectively.

### Phase 2 — Build the trivia system

The first trivia prototype presented one reviewed, four-choice question based on Genesis 4:8 (KJV). Submitting an answer locks the choices and shows the result and Scripture explanation before the player continues.

The prototype starts a 15-second countdown after the question and choices appear, adjusted by any active timer effects. Blue dots dim as time runs down. The points display follows the score available for a correct answer and locks to the result on submission. Players can click an answer or press its number on the keyboard or number pad. Reaching zero locks the choices, counts as a wrong answer, and displays the Scripture explanation.

A run draws random unused questions from one shared deck for battles and the inn. A question is used when shown, regardless of the answer or a timeout. Choices are shuffled and graded by stable answer ID. An exhausted difficulty is disabled in combat. The inn still requires one unused question at each difficulty so its quiz progresses from Easy to Very Hard. If the player needs another combat question after using the entire deck, the game offers a new run. Reset starts a fresh deck.

Item quizzes draw from a wider deck that includes the first map's 50 questions and 50 additional KJV questions from across the Bible, with 13 Easy, 13 Medium, 12 Hard, and 12 Very Hard in the new bank. Both decks share the set of questions already shown, so a question drawn by an item cannot reappear later at the inn or in combat.

Correct answers award 100, 200, 300, or 400 base score by difficulty, plus 5 points per second remaining rounded down, capped at 99 bonus points. Wrong answers and timeouts award zero. The score is visible on the board and in battle. It belongs to the current run and gives us a measure to use when class promotions are designed.

Tasks:

- Define the question content format and stable question and answer IDs.
- Maintain the first map's reviewed question bank across all four difficulties.
- Display choices and accept one answer.
- Add the countdown and timeout.
- Show the result and Scripture explanation.
- Track question usage.

Complete when:

Questions resolve correctly, including timeouts and repeat handling.

### Phase 3 — Build the first combat encounter

The first boss playtest runs on the practice board. Reaching the final square from either route opens the Fallen Angel's portrait and untimed taunt. On each attack, the player can commit stored Faith to Sword of Truth or save it before choosing a difficulty. With no Faith, the player goes straight to difficulty selection. The cost is paid immediately. The sword bonus lands only when the current question is answered correctly, and it adds to that question's base damage. A correct answer earns Faith by difficulty. A wrong answer or timeout spends the committed Faith and deals the question's base damage to the Warrior immediately.

The Future Warrior starts a new board run with 12 health and zero Faith. The Fallen Angel starts with 24 HP. The difficulty buttons show both the potential hit, including any committed sword bonus, and the HP the hero risks on a miss. The damage curve and Sword bonus are playtest choices.

Spending Faith on an attack ability plays a brief golden pulse. The hero's glowing outline remains through question selection and the countdown, then clears at impact on a hit or when the question resolves as a miss or timeout. A reactive defense triggers a blue pulse that clears at the incoming impact.

A regular fight opens with a portrait and an untimed taunt. A miss or timeout against either a regular enemy or the Fallen Angel deals 1, 2, 3, or 4 HP according to the question shown. With at least 2 Faith left, the Warrior can try Shield of Faith or take the hit and keep the Faith. Only HP actually lost contributes to damage-based Fear. On victory over a regular enemy, the hero rolls again and carries HP and Faith forward.

Tasks:

- Implement the level 1 Warrior and the first fight in a placeholder Unity battle scene.
- Add health and Faith.
- Implement Sword of Truth.
- Add one enemy with health and Fear.
- Implement turn order and defensive questions.
- Add victory and defeat.

Complete when:

A complete fight can be won or lost without manual intervention.

### Phase 4 — Add tactical combat systems

Tasks:

- Implement Shield of Faith.
- Add treasure cards.
- Playtest the special moves and level scaling in section 10 and develop the enemy animations.
- Add timer reduction and answer scrambling.
- Add multiple enemies and targeting.
- Add random passive effects.
- Add clear enemy intentions.

Complete when:

The player can make meaningful tactical choices in a multi-enemy fight.

### Phase 5 — Complete the first adventure

Tasks:

- Playtest the first 24-space Genesis wilderness layout. Compare the inn and treasure routes using HP, Faith, and Fear at the boss. Refine terrain, landmarks, and encounters after testing route balance. The chest awards a random consumable from the pool in section 12.
- Add resting places and treasure.
- Add fictional story scenes.
- Add the fallen-angel boss and connect the final square to its trivia battle.
- Connect the board scene, dedicated battle scenes, and rewards through the game session.
- Add saving and loading with versioned runtime data.

Complete when:

The adventure can be played from its opening through its ending.

### Phase 6 — Add the other occupations and progression

Tasks:

- Add Scholar, Archaeologist, and Minister.
- Design individual health and Faith values.
- Add their abilities and passives.
- Add experience, levels, and equipment progression.
- Unlock new player skills at level-ups and let the player swap them into the active loadout. Unlock levels, slots, and swap timing remain open.
- Test each occupation alone.

Complete when:

Every occupation can complete the first adventure independently.

### Phase 7 — Improve graphics, sound, and usability

Tasks:

- Prototype a pixel-art board section and a battle sprite. Confirm the style, then replace the placeholders with pixel-art boards, animated environments, and animated battle characters.
- Establish consistent character and environment designs.
- Add lighting, atmospheric effects, angel appearances, and combat effects.
- Animate weapon swings, impacts, and shield blocks when the corresponding combat action resolves. Animate health-bar changes alongside those hits, blocks, and healing effects. When a fighter is defeated, show their fall and fade them out before the outcome screen.
- Keep the Future Warrior and enemy names beside their health bars. Show Faith and map Fear in the same battle HUD.
- Add music and sound.
- Polish dice, hero movement, treasure cards, and menus. Improve readability and accessibility.
- Animate the die rolling, bouncing, and settling on the board. Verify that the face shown matches the movement roll.
- Add a tutorial.

Complete when:

The game is understandable to a new player and visually consistent.

### Phase 8 — Test and prepare version 1

Tasks:

- Review biblical questions and story boundaries.
- Test combat balance and encounter length.
- Test all occupations and failure conditions.
- Test saves and updates.
- Fix defects.
- The [Windows quick start](../Invisible%20Wars/WINDOWS-START.txt) ships in the standalone ZIP. Verify a new player can extract, launch and begin without assistance.

Complete when:

A new player can install or open the game and finish the adventure
without developer assistance.

### Phase 9 — Expand the content

Tasks:

- Add more period-based boards.
- Expand the reviewed question bank.
- Add enemies, bosses, cards, and equipment.
- Extend progression without invalidating older saves.

Plan this phase after version 1 is stable.

The proposed chapter after Joseph is [Moses — Through the Sea](Archived/Moses_Through_The_Sea.md), covering the departure from Egypt, the pillar of cloud and fire, and the Red Sea crossing.

### Phase 10 — Add LAN multiplayer

Tasks:

- Add a host-authoritative session.
- Assign one hero to each player.
- Synchronize movement, actions, timers, and results.
- Add simultaneous defensive questions.
- Scale encounters for player count.
- Handle disconnects and reconnects.

Plan detailed networking requirements when this phase begins.

### Phase 11 — Add online multiplayer

Tasks:

- Decide hosting and connection methods.
- Add lobbies and joining.
- Handle latency and interrupted sessions.
- Protect authoritative questions and game state.
- Test internet play and deployment.

Do not assume LAN support automatically solves internet connectivity.

## 16. Working process

For each phase:

1. Define a small, observable goal.
2. Explain the files and concepts being introduced.
3. Implement one manageable feature at a time.
4. Run and test it locally.
5. Record approved decisions.
6. Update this plan.
7. Commit the working changes to Git.

Use placeholders until the corresponding rules work.
Expand testing when a change affects combat correctness, saves,
timing, or existing behavior.

## 17. Immediate next steps

1. Verify the installed Unity, Git, and C# tools.
2. Review the Unity 6.3 LTS and Universal 2D recommendation. In Unity Hub, open **Installs → Install Editor** and locate the latest Unity 6.3 LTS patch.
3. Confirm the Editor and project setup before installing or creating the project.
4. After setup, verify the title scene in Unity and in a standalone Windows build.

## 18. Decision log

### Established

- Project title: Invisible Wars.
- Standalone Windows PC game built in Unity with C#.
- 2D board-game exploration.
- One hero per player.
- Single-player first.
- Future LAN and online multiplayer assigns one hero per player and scales encounters. Every occupation must be viable alone.
- Support abilities target the hero in single-player and may target allies in multiplayer.
- C# rules, structured content assets, and Unity presentation have separate responsibilities. The session owns authoritative runtime state and validates explicit commands. Saves are versioned.
- Illustrated boards, animated environments, and dedicated animated battle scenes.
- Period-based boards.
- Fallen-angel boss on the final square.
- Reaching the boss square always starts a trivia battle and ends board movement for that roll.
- Biblical history remains intact.
- Abel is already dead before the fictional Cain mission begins.
- Easy, Medium, Hard, and Very Hard earn 0, 1, 2, and 3 Faith on a correct answer, respectively.
- Level 1 Warrior uses Sword of Truth and Shield of Faith.
- The Future Warrior starts at 12 HP and Faith carries between fights.
- Basic encounters draw a random enemy, and regular enemies can be levels 1–4.
- A successful Fear roll readies a special for the current question. A correct answer avoids it without a charge. A miss or timeout spends Fear when the special takes effect.
- Damage taken builds a shared Fear pool. Each point currently in the pool adds 3 percentage points to special-ability odds for all enemies on the current map.
- Questions are timed.
- Enemy abilities can affect timers and answer positions.

### Proposed; not yet finalized

- Phase 0 Editor and template recommendation: Unity 6.3 LTS and Universal 2D.
- Production art pipeline: test 16-bit-style pixel-art boards and animated battle sprites before selecting a final style and workflow.
- Fifteen-second baseline timer.
- Maximum seven-second timer reduction.
- Speed-damage formula.
- Balance tuning for enemy HP, level weights, Fear costs, and activation odds. See section 10 for the current settings.
- Exact turn sequence.
- Starting health and Faith.
- Faith storage and persistence.
- Treasure-card activation and failure rules.
- Specific abilities for the other occupations.

## Bible-wide trivia backfill

The first backfill adds 54 multiple-choice questions to the shared reserve and 40 two-blank KJV memory passages. The Red Sea crossing draws from the multiple-choice pool. Regular encounters can draw both formats when the board's questions at the selected difficulty run out.

For subsequent batches, prioritize underrepresented chapters and Very Hard questions. Choose familiar wording for verse completions, with an ongoing mix of healing, sickness, comfort and overcoming. Check the fact being tested against existing prompts, verify the wording against a second KJV text, and check that filling both blanks reproduces the passage. The game ships the reviewed questions for offline play. [Verse dataset used for this batch](https://huggingface.co/datasets/DatadudeDev/Bible/tree/635ace5)

## Genesis exploration and passage of time

Design proposal for a Genesis playtest. Keep the d6 for the first trial so that map changes can be evaluated independently. A d4 remains an option if movement still feels too fast.

- Use an abbreviated 24-hour game clock. Charge 15, 30 or 45 game minutes for a short, ordinary or long road segment actually traveled. Scenic bends can extend beyond one screen without adding landing spaces.
- Charge a fixed 30 minutes for a minion encounter, 45 for a lieutenant, and 60 for a sub-boss or chapter boss. Reading Scripture and time spent choosing answers do not advance the clock. Show any lighting change on returning to the board.
- Rest advances four hours and camping eight. Preview the finishing time before the player commits. Set the starting hour and road lengths so most journeys see one sunset and several meaningful night moves. A direct journey might reach the angel near dusk and a longer journey the next morning.
- Follow the hero with the camera as on Sinai. Test a shorter ridge road with a view of an approaching patrol and a longer woodland route with a sheltered campsite. Use the daytime herd and nighttime eyes as cues. Extra road should create choices about encounters.
- Peter proposed two-way travel, fog over unexplored ground, and optional trails that require retracing steps. For a first trial, reveal nearby exits, remember discovered roads and landmarks, and show moving enemies only within sight. Compare one looping route with one short out-and-back spur. Test how players choose direction at forks, what makes a return trip worthwhile, and how revisits interact with encounter rewards, patrols and the day/night clock.

### Approved Genesis map direction

Start with Genesis and evaluate its travel time before applying the design to another board. Regenerate the landscape as adjoining map pieces. Align the road, terrain and scenery at each shared edge so the camera can follow a continuous journey across several screens. Lay out the main road, ridge and woodland loop, and spring spur together before making the finished art. Measure the direct route and an exploratory round trip with the d6 and game clock to check the sunset target above.

On reaching the inn in either direction, pause movement and offer Visit Inn or Keep Walking, even when the roll has movement left. Charge 4 silver only when the player confirms a stay. Show the price and wake-up time before payment. Players may enter to browse the existing inn services. On reaching an unopened treasure chest, offer Search Chest or Keep Walking. Declining either stop resumes remaining movement. Once the player receives the reward, remove the chest, its map marker and its prompt. Keep the road open for travel in either direction.

The first playable layout is the separate Genesis Route Study scene. It starts at 13:00. Traveling straight through without stops takes 21 steps and eight game hours on the ridge, or 26 steps and eleven hours forty-five minutes through the woods. A return trip from the woodland fork to the spring adds eight steps and six game hours. Test whether those distances merit the detour before drawing the adjoining landscape pieces. The preview uses eight sample silver, exploration and travel only. Campaign encounters, rewards, saves and the inn merchant still use the existing Genesis scene.

### Hidden and trapped chests for the next Genesis iteration

- Proposed first test: place two chests per new Genesis run on distinct eligible road spaces. Put one on the main route or loop and one on an optional branch. Pick their positions and trap state once, then preserve them on save/load. Keep the inn, junctions and boss pad clear.
- Reveal a chest within sight. If the hero walks past, remember its location through fog for a later visit. Walking past preserves the die steps and leaves any trap dormant.
- Proposed trap rate: give at most one of the two chests a 25% chance per board to be trapped. A loose wire or disturbed latch gives an observant player a clue. Choosing Search on a trapped chest starts one short, untimed disarm question. A correct answer opens it safely. A miss costs 1 HP and still opens it, subject to the normal defeat rules.
- Resolve each trap once. If a full pouch or a pending reward choice prevents collection, keep the opened chest available with its original reward. Record collection and remove the chest together so returning or reloading cannot duplicate or lose the prize.
- Playtest discovery from both directions, declining and returning after dark, a full pouch, and saving before and after collection. Check whether players notice the trap clue before selecting Search.

The second Genesis Route Study build replaces the fixed hollow-oak chest with two randomized chests. One lies on the shared road, and the other lies on the spring spur. Their preview rewards are silver (2-4 on the shared road, 3-6 on the spur). Searching a wired chest opens an untimed Easy question from the Genesis bank. A miss costs 1 HP. Collection awards silver and removes the marker. The preview remembers discoveries, opened chests, the current die roll and an unanswered trap question across launches. New Route resets only this preview journey. The map now has a continuous terrain underlay, with woods south of the ridge, a stream at Creek Bridge and fog beyond explored ground. Campaign item rewards, full-pouch collection and encounter integration remain future work.

### Eden campaign expansion

Peter's visual direction is to expand the original Eden board. Use the original Genesis Wilderness painting as one continuous landscape, divided into a three-by-three grid. Each section occupies the original board's world size. Preserve the campaign hero and enemy art, path hexes, dice, RPG controls, inn, chest and Fallen Angel. New routes can travel north, south, east and west, rejoin another trail, or reach a dead end and turn back. The separate schematic Route Study is a mechanics experiment. Use the campaign build to evaluate the expanded map's appearance.

The campaign expansion has 36 connected stops. Twelve new spaces extend the original routes into the orchard, northern meadow, southern fields and eastern gully. The fog, randomized trapped chests and elapsed-time rules from the separate study still need integration with campaign saves and rewards.

Eden campaign travel now starts at 13:00 and advances one hour for each road space, including a return step. Dusk begins at 18:00 and night at 20:00. A regular encounter victory adds 30 minutes, resting adds four hours and a completed camping-gear rest adds eight. The map dock shows the clock and offers four zoom distances. Roads and landmarks appear within two road spaces by day or one at night and remain discovered for the board run. Moving patrols are visible only in current sight. Four patrols cover Eden. Each normally moves one road space per patrol turn and pursues the hero from within three road spaces. A patrol can take one extra connected step through an occupied NPC hex to reach a free landing.

Eden opens at maximum zoom. Cloud banks cover unseen roads and clear along discovered corridors. Each roll grants movement points. Click a chain of adjoining hexes, including backtracking, then press Proceed. Gold shows the planned steps and pale blue shows the next choices. Undo removes the last step. Travel spends one point per step actually walked. With points left, plan another segment or end the turn. An unopened chest offers Stop and search or Keep walking on arrival. One chest spawns on a randomly selected empty road hex each time Eden loads. Searching ends the roll and leaves the open chest on that hex for the rest of the board. Passing preserves the chest and movement. A stationary enemy engages when the roll runs out on its space or the player presses End Turn there. A patrol intercepts even midway through the segment. Passing an inn or chest resumes the remaining committed steps. Inspecting Search / Rest preserves movement, while committing a field action or altar stage ends the turn. An inn stay costs 4 silver and ends movement. Passing is free, and a denied stay returns the fee.

Next layout pass: use the open terrain for additional connected roads and enemy encounters. Check the spacing at both the overview and walking zoom before placing more patrols.

### Eden hourly turns and discovery

Implemented in Eden for campaign playtesting. Sunrise runs 04:00–06:00, daylight 06:00–18:00, sunset 18:00–20:00, and night 20:00–04:00. Patrols move before the die becomes available, including the opening roll. This patrol phase covers the first hour walked on that roll. Later walking hours grant further patrol moves. When a route goes through an occupied NPC hex, a patrol gets one extra connected step if there is a free exit.

- Proceed walks the selected route and preserves unused moves. End Turn walks the selected route and forfeits unused moves, or ends immediately in place if no route is selected. Passing an inn or chest resumes the remaining route. Mandatory stops still interrupt movement. Arriving on a stationary enemy with points left lets the hero continue. End Turn on that enemy, or spend the last movement point there, to engage. A patrol intercepts immediately when the hero and patrol meet.
- Advance discovery only when the hero token actually reaches a hex. Drafting, undoing, or cancelling a route must reveal no hidden roads, junctions, occupants, or landmarks. The UI allows planning across visible roads up to the edge of sight, then let the player extend after walking there.
- Each hex walked costs one hour, including backtracking. Prayer, fasting, and searching each cost one hour. Allow one search per space per board run, even if the search finds nothing. Ordinary rest takes four hours. Tent camping takes eight.
- For each elapsed hour, give each patrol one movement opportunity and add one World Fear, or two during a night hour. Use the light phase at the beginning of each elapsed hour. Rolling adds no Fear. Planning and rolling take no time.
- Resolve rest and camping one hour at a time. Stop on the first interception, grant the fraction of normal recovery earned in completed hours (round down separately for HP and Faith), and start combat. Credit the elapsed hour, move patrols, then check for contact. Unused hours never accrue.
- Playtest the 13:00 start, rest recovery rounding, and patrol density before extending the rules to other maps. Keep combat and altar timing separate until their durations are decided.

#### Occasional movement by ordinary enemies

Implemented Eden playtest values. Every two elapsed board hours, randomly select one eligible ordinary enemy. At night, give a second eligible enemy a 25% chance to move in the same interval. Each selected enemy rolls its own 1d4 and follows connected roads, up to the rolled distance. Use the board clock across travel, prayer, searches, and rest. Rolling, planning, and cancelling a route do not trigger movement.

Resolve patrols and contact first. Ordinary enemies wander without pursuing or intercepting the hero. An ordinary enemy sharing the hero's space stays there until the hero leaves or ends the turn. Other wanderers stop before the hero, occupied spaces, and protected landmarks. Leave bosses, scripted guards, and encounter objectives in place. Show visible movement as a short walk along the road; hidden movement reveals nothing through fog. Ordinary movement adds no extra World Fear. During rest or camping, stop simulating later hours as soon as a patrol interrupts.


### Pending: visible release versions and ZIP naming

Requested December 18, 2026 as a future update; not implemented yet.

- Replace Peter Gamble with Tinmandesign in the start-page copyright: Copyright ? 2026 Tinmandesign. The shared copyright notice also appears at the end of the credits; keep that notice consistent. This request does not remove personal creator/design credits.
- Display only v followed by the release number (for example v0.1.1) in the lower-right corner of the intro/start page, on the same bottom line as the copyright at the left. Do not include a Game Version label.
- Use one authoritative release version for the displayed label, Unity player version, and ZIP filename. Current Unity bundleVersion is 1.0; adopt an explicit beta release/build sequence before the next packaged release so successive test builds are distinguishable.
- Include the version in every distributed ZIP, for example Invisible Wars - 0.1.1-beta.zip (illustrative, not an assigned release).
- Increment the release/build identifier whenever a changed playable build is distributed; record its date, commit when available, and brief changes. Verify the packaged executable displays the same version as its archive filename.
- Implementation entry points: Assets/Scripts/Presentation/BoardSaves.cs (CopyrightNotice and start-page footer), ProjectSettings/ProjectSettings.asset (bundleVersion), and the build/ZIP packaging workflow.
