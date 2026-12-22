# Trivia history and incorrect-answer scoring review

Status: revised December 18, 2026 after a repeat-question report. See the persistent-history correction below; standalone human playtest remains pending.

## Reported issues

- The player has seen the same question multiple times on one board in the same campaign. Investigate whether the Legacy-to-Tabletop migration bypassed question-history filtering; do not assume this is the verified cause.
- Verify incorrect answers never receive timer/speed points. An incorrect answer or timeout must earn zero question-answer score, regardless of response speed. Preserve separately earned encounter/objective rewards.

## Requested question selection

- Board encounters prioritize questions about that board's subject matter.
- Unasked questions from completed earlier boards become eligible on later boards.
- Do not repeat a question already presented during the current board run, including questions answered incorrectly or timed out.
- Maintain question history separately for each saved hero/campaign, not globally across unrelated characters.
- Persist the question IDs used on completed boards so loading that character cannot reintroduce those questions on later boards.
- Only an explicit current-board restart/retry may repeat questions from that board's previous attempt. Loading a save preserves question history even though the existing map checkpoint system returns the hero to the board start. Earlier-board history must remain protected.
- Implementation model: completed-board compatibility history plus a persistent board-tagged presentation ledger embedded in each campaign save. Record immediately when shown; reload retains all rows. Only an explicit board restart removes rows belonging to that board. Returning from combat, opening a menu, or changing scenes within a board does not clear history.
- Mark a question as seen when actually presented, not when previewing difficulty or inspecting an ability. Stable IDs must survive answer shuffling. Audit duplicate wording under different IDs as another possible source of apparent repeats.
- History filtering should cover normal combat, defenses, replacements, and special quizzes. Preserve existing topic exceptions (inn/healing quizzes can draw Bible-wide; existing approved tier/Fear topic overrides remain separate from repeat eligibility).
- If eligible unseen questions are exhausted, do not silently recycle them. Identify the shortage and preserve topic/difficulty rules; expand the question pool or agree an explicit fallback before allowing repeats.

## Verification for eventual implementation

Check repeated combat and defense questions, failed answers, timeouts, question replacements, chapter transition, save/load on a later board, current-board restart, separate characters, duplicate-content IDs, and pool exhaustion. Verify correct-answer scoring remains normal while wrong answers submitted immediately or just before expiry and timeouts all award zero answer/timer points. Existing saves without question history cannot reconstruct unseen historical IDs reliably; document migration limitations.

## Implementation and coverage logging

The story pool previously recycled questions when exhausted. It now draws unseen current-board questions, then unseen earlier-board backlog, and returns unavailable instead of recycling. Shared history records both IDs and normalized prompt keys (case, punctuation and spacing ignored) to catch identical wording stored under different IDs. This does not identify semantic paraphrases. Old stored IDs are upgraded to content keys where their cards still exist.

The earlier implementation retained only chapter-entry history in checkpoints; current-board questions were lost on reload. The persistent-history correction below replaces that behavior. Saves lacking historical records cannot reconstruct past questions.

Incorrect-answer score was already guarded; an explicit resolved-answer scoring helper and regression now protect the zero-score requirement. Question timing uses a fresh per-question accumulator, advancing only while the question is visible and unpaused.

Campaign coverage is written locally to `Application.persistentDataPath/PlaytestLogs/TriviaCoverage-*.tsv`, independently of the Genesis combat-log toggle. It does not upload data. Each presentation records save, board, class, difficulty, format, question ID, current-board / earlier-board / outside-topic source, and context. Resolutions record correct/wrong/timeout and displayed score. Inn, healing-scroll and Veil exceptions are labeled separately. Construct simulations are excluded.

`pool-exhausted` records empty availability checks (including unpopulated formats); `draw-unavailable` records failed draw requests. `duplicate-blocked` is a snapshot of alternate IDs excluded by content history, not a cumulative shortage count.

Generate an editable summary after testing:

```powershell
python tools/summarize_trivia_coverage.py "<game persistent data folder>/PlaytestLogs" --output planning/TriviaCoverageReport.md
```

The report groups demand by board, difficulty, format and context. Outside-topic questions from approved exceptions are not counted as accidental fallbacks. Backlog use signals pressure on the current board's bank. Actual failed draws signal a shortage, but repeated menu checks are not equivalent to missing unique questions. Measure several routes before setting authoring batch sizes. No new player-run coverage totals are claimed in this implementation pass.

Verification: `InvisibleWars.TabletopCombatQA.Run` passed (see `work/aid-history-qa.log`). Coverage-summary synthetic fixture passed for current-topic, backlog, approved outside-topic exception, wrong result, and failed-draw aggregation. No human playthrough was run in this pass.

## Persistent-history correction - December 18, 2026

Confirmed gap: `WriteBoardCheckpoint` saved only the chapter-entry used-question set. Current-board presentations were not written to disk. A normal load therefore made current-board questions eligible again. The earlier plan also incorrectly treated reload as permission to reset history; the latest user requirement supersedes that interpretation.

Campaign schema v10 adds `questionHistory` to the existing `<save GUID>.json` file under `Application.persistentDataPath/CampaignSaves`. The save identifies the player campaign and selected character. Each ledger row stores `board`, `questionId`, `contentKey`, and `shownUtcTicks`:

```json
{
  "board": "Genesis",
  "questionId": "example-question-id",
  "contentKey": "content:normalized prompt or repeat:reviewed identity",
  "shownUtcTicks": 0
}
```

- All question-display paths share `OpenQuestion`; presentation immediately records and atomically writes history without changing the board-start checkpoint's health, inventory, score, or position semantics. Incorrect answers, timeouts, replacements, and abandoning an unanswered question remain tracked.
- Normal loads retain current and completed boards' records. Existing chapter-entry IDs remain supported and are upgraded against all banks before filtering.
- Explicit reset/retry removes only rows tagged with the current board, including Wilderness's scene-based reset. Completed-board history remains. A failed history write logs an error; a failed reset write prevents the reset from silently proceeding.
- Deleting a campaign deletes its embedded ledger with it. Diagnostic TSV logs are historical reports, not active save trackers.
- Save files from schema v1-v9 remain readable. Previously unrecorded presentations cannot be recovered reliably; no player saves are rewritten by validation.
- Construct simulations remain excluded.

## Question data and duplicate validation

Questions are Unity ScriptableObject assets in `Invisible Wars/Assets/Content/Questions`, with some older questions embedded in bank assets under `Assets/Content/Resources`. They are not primarily hardcoded C# or a single JSON question file.

The full audit currently covers 835 questions in 10 banks. Four exact-wording duplicate pairs and eight reviewed paraphrase pairs now share identities through `Assets/Content/Resources/QuestionRepeatGroups.json`. Original assets and IDs remain available for save compatibility and board/difficulty membership. Unrelated questions about the same verse or with the same answer are not automatically merged.

`InvisibleWars.QuestionHistoryQA.Audit` exports `work/question-inventory.json` and regenerates `planning/Question_Bank_Audit.md`. It rejects duplicate IDs, missing card references, duplicate bank entries, invalid repeat groups, missing answers, and new exact-wording duplicates without a reviewed repeat group. The same audit runs automatically before player builds. It checks that all members of each repeat group are blocked after loading a legacy ID. Novel paraphrases still require semantic review.

## Logging and verification

The existing `PlaytestLogs/TriviaCoverage-*.tsv` logger now includes prompt text and shared content identity, explicit board-restart events, repeat alerts, and persistence-failure events. `tools/summarize_trivia_coverage.py` checks repetitions across files/reloads by save + class + ID/content identity, and clears only current-board history on recorded restarts. Old logs without restart events can produce candidates requiring manual review.

Validation commands:

```text
Unity.exe -batchmode -nographics -projectPath "E:/InvisibleWars/Invisible Wars" -executeMethod InvisibleWars.QuestionHistoryQA.Run -quit -logFile "E:/InvisibleWars/work/question-history-qa.log"
Unity.exe -batchmode -nographics -projectPath "E:/InvisibleWars/Invisible Wars" -executeMethod InvisibleWars.QuestionHistoryPlaybackQA.Run -logFile "E:/InvisibleWars/work/question-history-playback.log"
python tools/summarize_trivia_coverage.py "<persistent data>/PlaytestLogs" --output planning/TriviaCoverageReport.md
```

The playback command exits itself; do not add `-quit`. Both test harnesses use isolated temporary saves. Scene playback sets a test-only directory override before scene `Awake`, so chapter-entry autosaves cannot touch player saves.

### Verification results for the correction

- `work/question-history-build.log`: final bank audit passed (835 assets, 10 banks, 12 reviewed repeat groups, no ID collisions or unreviewed exact duplicates); persistence/migration/pool regression passed; existing tabletop combat regression passed; Main Campaign Windows build succeeded, v0.0.0.30 (da4dc15).
- `work/question-history-playback.log`: real `OpenQuestion`, title-menu save load, scene initialization, Genesis and Noah resets, chapter transition, Wilderness scene-based reset, and deletion passed. Runtime tests used generated campaigns, not existing player saves.
- `work/question-log-fixture/report.md`: cross-file reload repeats, alias IDs, restart permissions, earlier-board retention, save/class isolation, and write-failure reporting passed.
- `git diff --check` passed for the changed tracked source files. No commit was made; pre-existing working-tree changes remain.
- The previous ZIP is preserved as `Builds/Archive/Invisible Wars v0.0.0.30 (da4dc15) before question history fix.zip`.

Keep repeat-group `identity` values stable after release. When authoring a genuinely new paraphrase of an existing question, add its ID to the existing group rather than assigning a new identity. The full question inventory JSON is generated, so edits belong in the Unity assets and the reviewed repeat-group catalog.

Release packaging: `tools/package_campaign.py` verified all 203 ZIP entries. The packaged runtime assembly contains the new tracker, and `Invisible Wars.zip` exactly matches the versioned ZIP. The unchanged version reflects uncommitted work.

## December 19 combat reserve

After a Minister exhausted Genesis Hard and Very Hard, the player approved a same-tier Bible-wide fallback following unseen current and prior chapter questions. This supersedes the earlier behavior of disabling the tier immediately after prior chapters run out. All three sources share one save history. See the [sanctuary checklist and coverage results](../Sanctuary_Items_Implementation.md#minister-question-shortage).
