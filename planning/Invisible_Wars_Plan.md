# Invisible Wars — Project Plan

Status: Planning
Current phase: Phase 2 — Build the trivia system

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

- Detailed illustrated boards with animated environments, lighting, and atmospheric effects.
- Dedicated battle scenes with animated heroes and enemies, dramatic angel appearances, and combat effects.
- Polished dice, hero movement, treasure cards, menus, music, and sound.
- Show the six-sided die tumbling and bouncing on the board before it settles on the rolled number. Start hero movement after the result is visible.

Exploration follows connected board spaces with branching routes. The choice between animated 2D characters and 3D characters against illustrated backgrounds remains open, along with the production art pipeline.

## 3. Story premise

Lucifer exploits future technology to send servants into biblical
history, attempting to prevent Christ from being born.

These servants include future raiders, possessed humans, demons,
and fallen angels. They may recruit or manipulate people from the
period.

The heroes travel through time to stop these intrusions and preserve
the timeline.

Each hero has an accompanying angel sent by God. Angelic assistance
provides special abilities and randomly triggered passive effects.

The fictional mission is part of how God's purposes unfold.

### Biblical accuracy requirement

Recorded biblical events cannot be prevented, replaced, or credited
to the player.

Fictional enemies attempt additional events that the hero must stop.

Trivia explanations must identify their Scripture references.
Fictional dialogue must not be presented as biblical teaching.

### First proposed adventure: Genesis — The First Blood

Cain has already killed Abel before the mission's central intrusion.

A future hunter then approaches Cain and attempts to persuade him
to kill Adam and Eve as well.

The hero must stop the hunter and his allies from completing this
additional attack.

The final square contains the fallen angel responsible for the
incursion.

The exact mission scenes and the identities of the hunter and fallen
angel remain to be designed.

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

### Established rules

- Each board represents a biblical period or event.
- The hero rolls a six-sided die and moves along connected spaces.
- Most encounter spaces contain enemies.
- Other spaces provide treasure, rest, or story events.
- Encounters can contain more than one enemy.
- The last square always contains a fallen-angel boss.
- Reaching the final square stops movement and immediately starts the fallen angel's trivia battle, even when the hero has moves left.

### Space types

- Start
- Enemy encounter
- Treasure chest
- Resting place / inn
- Story event
- Final boss

### Decisions still needed

- Exact board size and number of routes.
- Whether only the destination space activates.
- How route selection works when a die roll crosses a fork.
- Whether cleared encounters remain cleared.
- Resting-place costs and recovery rules.
- Rules for retreating or revisiting spaces.
- What happens after losing a battle.

## 6. Heroes and occupations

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

Established sword mechanic:

- Spend 1–4 Faith on a successful attack.
- Each Faith spent supplies 1 base damage.
- Maximum initial expenditure: 4 Faith per attack.

To design:

- Shield mechanics.
- Starting health and Faith capacity.
- Passive ability and activation chance.
- Later equipment, including a possible holy railgun.
- Level progression.
- Michael the Archangel's role.

### Bible Scholar — working concept

Identity:

- Historical and scriptural knowledge.
- Attacks through scriptural rebukes.

Possible abilities:

- Remove incorrect answers.
- Suppress an enemy skill.
- Gain additional Faith.

Needs enough offense and survival to work alone.

### Archaeologist — working concept

Identity:

- Exploration, discoveries, and enemy weaknesses.
- Uses a blessed walking stick or rod.

Possible abilities:

- Replace a difficult question with an easier one.
- Expose enemy weaknesses.
- Improve or preserve treasure-card use.

Needs enough offense and survival to work alone.

### Minister — working concept

Identity:

- Healing, protection, and rebuking darkness.

Possible abilities:

- Healing Prayer.
- Prayer of Defense.
- Remove harmful conditions.
- Random Mercy that prevents damage.

Healing and protection target the hero in single-player.
Future multiplayer permits targeting allies.

## 7. Bible questions

### Established difficulties and Faith rewards

| Difficulty | Faith earned on a correct answer |
|------------|----------------------------------|
| Easy       | 1                                |
| Medium     | 2                                |
| Hard       | 3                                |
| Very Hard  | 4                                |

The player chooses difficulty for offensive questions unless an
enemy effect restricts the available choices.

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

To confirm:

- Initial reference translation; KJV is the current proposal.
- Whether questions are limited to the board's period or drawn
  from the whole Bible.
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

1. Choose an enemy to confront.
2. Choose an available question difficulty.
3. Display the question and begin the countdown.
4. Submit an answer or reach the deadline.
5. Resolve Faith gain or Fear gain.
6. On success, choose an action, target, and Faith expenditure.
7. Resolve the action and any passive effects.
8. Advance the turn.

This sequence lets the hero spend newly earned Faith immediately
or save it.

### Decisions still needed

- Whether actions are selected before or after the question.
- Whether every successful answer must be followed by an action.
- Whether support actions use the same question sequence.
- Whether spending stored Faith always requires a correct answer.
- Starting Faith and storage limits.
- Whether Faith persists between encounters.
- Turn order when several enemies are present.
- Whether offensive failures cause immediate counterattacks.
- Critical-hit rules.
- Healing and defensive ability formulas.

Earlier energy-system proposals are superseded by the Faith system.
Do not implement them unless explicitly adopted again.

## 9. Timers and speed bonuses

### Current baseline proposal

- Normal question deadline: 15 seconds.
- Start timing only after the question and all choices are visible.
- Display a numeric countdown and a timer bar.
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

### Enemy categories

- People from the biblical period.
- Future hunters and raiders.
- Possessed people.
- Demons.
- Fallen angels.

Every board's final boss is a fallen angel.

### Fear concept

Failed answers give enemies Fear that they can spend on special
abilities.

Proposed offensive failure values:

- Easy: 1 Fear.
- Medium: 2 Fear.
- Hard: 3 Fear.
- Very Hard: 4 Fear.

These values remain subject to approval and testing.

### Possible enemy abilities

- Shorten a question timer.
- Scramble answer positions.
- Temporarily lock question difficulties.
- Deal increased or critical damage.
- Drain Faith.
- Guard another enemy.
- Strengthen or heal an ally.
- Charge an area attack.

### Enemy targeting

Version 1 attacks target the single hero.

Future multiplayer targeting will use weighted rules based on
observable actions, such as damage dealt, healing, vulnerability,
and protective effects.

### Decisions still needed

- Individual Fear meters or a shared encounter meter.
- Fear limits and whether Fear persists.
- Which enemy gains Fear after an offensive failure.
- Whether defensive failures also grant Fear.
- Special-attack costs.
- How far in advance specials are announced.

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

Treasure cards are consumable items collected during exploration.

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

Save data should include:

- Save-format version.
- Hero identity, occupation, and level.
- Health, Faith, equipment, and inventory.
- Current board and position.
- Cleared spaces.
- Story progress.
- Relevant random-generator state.

The first prototype can restrict saving to safe points between
encounters.

Exact progression and defeat penalties will be designed later.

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

- One Warrior fights one enemy. Start the Warrior at 10 health and 0 Faith and the enemy at 6 health. For this fight, cap stored Faith at 8 and use a 2-damage enemy attack.
- Start with the Warrior. The player chooses a question difficulty. Display all four choices, then allow 15 seconds for one final answer. A timeout counts as a wrong answer.
- A correct offensive answer grants 1–4 Faith based on difficulty, up to the cap. The player can spend 1–4 available Faith on Sword of Truth for 1 damage per point, or end the turn and save the Faith.
- A wrong offensive answer grants the enemy 1–4 Fear based on difficulty and ends the Warrior's turn. Track that Fear during this fight. Enemy specials arrive in Phase 4.
- A surviving enemy asks one Easy defense question. A correct answer avoids the attack. A wrong answer or timeout deals 2 damage. Then the Warrior starts a new turn if still alive.
- At 0 enemy health the player wins. At 0 Warrior health the player loses. End the encounter immediately on either result.

The sample values and turn flow are proposals for playtesting, including starting health and Faith, damage, Faith capacity, the timer, and defense behavior. Board revisit and defeat recovery rules, Faith carryover, enemy special costs, speed bonuses, timer modifiers, accessibility settings, and the question bank's reference translation remain open.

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

Prototype verified in Unity Play mode. Open `Assets/Scenes/GeneratedBoardPrototype.unity` and press Play to roll a six-sided die, choose a route when movement reaches the fork, and stop at the boss. Destination spaces display placeholder outcomes. Reset returns the hero to Start.

### Phase 2 — Build the trivia system

First milestone: reaching the lower route opens one reviewed, four-choice Bible question. The player submits one answer and sees the result and Scripture reference. Add timed questions and repeat handling after that flow works.

The lower route pauses movement for the prototype question even if the die roll would carry the hero farther. Continue uses any remaining moves. This is a prototype rule. The general rule for spaces passed during movement remains open. The question is based on Genesis 4:8 (KJV). Both correct and incorrect answers lock the choices and show the Scripture explanation before the player returns to the board.

Countdown verified in Unity Play mode. The prototype shows a 15-second countdown and timer bar after the question and choices appear. Submitting an answer stops the clock. Reaching zero locks the choices, counts as an incorrect result, and displays the same Scripture explanation. Each new attempt starts with the full time allowance.

Question rotation verified in Unity Play mode. The prototype uses four reviewed questions from Genesis 4 (KJV), one per difficulty, in Easy to Very Hard order so playtesters can compare them. Each shown question advances the rotation, including on timeout. Reset returns the hero to Start and keeps the question rotation for the current Play session. The fifth encounter starts the cycle again.

Tasks:

- Define the question content format and stable question and answer IDs.
- Add reviewed sample questions for all four difficulties.
- Display choices and accept one answer.
- Add the countdown and timeout.
- Show the result and Scripture explanation.
- Track question usage.

Complete when:

Questions resolve correctly, including timeouts and repeat handling.

### Phase 3 — Build the first combat encounter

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
- Add enemy specials.
- Add timer reduction and answer scrambling.
- Add multiple enemies and targeting.
- Add random passive effects.
- Add clear enemy intentions.

Complete when:

The player can make meaningful tactical choices in a multi-enemy fight.

### Phase 5 — Complete the first adventure

Tasks:

- Build the Genesis board.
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
- Test each occupation alone.

Complete when:

Every occupation can complete the first adventure independently.

### Phase 7 — Improve graphics, sound, and usability

Tasks:

- Confirm the character art approach and replace placeholders with detailed illustrated boards, animated environments, and animated battle characters.
- Establish consistent character and environment designs.
- Add lighting, atmospheric effects, angel appearances, and combat effects.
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
- Test and package the standalone Windows build and write launch instructions.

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
- Four difficulty levels earn 1, 2, 3, or 4 Faith.
- Level 1 Warrior uses Sword of Truth and Shield of Faith.
- Sword expenditure is initially limited to 1–4 Faith.
- Questions are timed.
- Enemy abilities can affect timers and answer positions.

### Proposed; not yet finalized

- Phase 0 Editor and template recommendation: Unity 6.3 LTS and Universal 2D.
- Production art pipeline: animated 2D characters or 3D characters against illustrated backgrounds.
- Fifteen-second baseline timer.
- Maximum seven-second timer reduction.
- Speed-damage formula.
- Fear gain equal to chosen difficulty.
- Exact turn sequence.
- Starting health and Faith.
- Faith storage and persistence.
- Treasure-card activation and failure rules.
- Specific abilities for the other occupations.
