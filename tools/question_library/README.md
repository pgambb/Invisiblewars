# Invisible Wars question library

SQL Server on localhost holds the authoring library in the InvisibleWars database under the Trivia schema. The Windows players continue to use their packaged Unity assets offline. The VS Code SQL connection is useful for queries. The desktop manager and publisher connect independently using the local iwars login.

**Required reading**  [KJV trivia standard](../../planning/KJV_Trivia_Standard.md) applies to every question and import.

## Edit and review

1. Open **Question Manager.cmd** in the repository root. Enter the SQL password when prompted. No password is saved by the manager.
2. Filter by bank, difficulty or review state. Search also matches IDs, answers and Scripture references. Select a card or click **New draft**. The two fields beside the format are the Scripture reference and translation.
3. Use four or six distinct answers for multiple choice, or two for true/false. Select the right answer using the round button. For verse completion insert numbered blanks such as [1] and [2] in the prompt, then put each matching number to the right of its answer. Use two to four blanks and one to three extra choices. Leave the distractors' numbers empty.
4. Choose one or more banks. Save a complete draft before switching questions or closing the window. A draft revision leaves the previous approved version available for publishing. A new draft stays out of the game. The manager shows the latest draft when present.
5. Review the wording, Scripture, explanation and correct response. Click **Approve saved draft** to promote it to the SQL library. Keep the same ID for corrections. Create a new card for a different fact so existing save histories remain meaningful.
6. **Check and export** writes approved.json and compare.csv under work/question-library. Candidate pairs are suggestions. Inspect both questions before grouping them. Similar answers alone do not establish equivalence.

## Publish

With Unity open, choose **Check and export** in the manager or run **Publish Approved Questions.cmd** to stage the approved cards. Leave Play Mode and use **Invisible Wars > Question library > Apply approved SQL export**. This checks for local edits, asks before saving changes and verifies the imported cards. The next SQL export records the verified editor receipt.

With Unity closed, run **Publish Approved Questions.cmd**. The command validates the approved data, checks the Unity snapshot against the last published release, records before.json, updates assets, reloads Unity in a fresh process and compares the result field by field. The release log only records changed snapshots. New cards receive new assets. Existing standalone and embedded cards keep their Unity identities. A withdrawn card is retained as a draft and unlinked from the banks.

If the local snapshot differs from both the last release and the proposed export, publication stops. Compare work/question-library/unity.json with the last Trivia.Releases snapshot and reconcile the edits before retrying. Unity file writes are not a SQL transaction. Inspect the logs and before.json if an editor run is interrupted. Keep project changes under version control.

Publishing updates source assets. Use the existing Windows build commands afterward to distribute new player builds. An installed or currently running player will not read SQL changes. Neither command writes player saves.

## SQL and QA

- Open queries.sql with the VS Code SQL extension. Refresh the object explorer to see Trivia.Catalog, Trivia.Coverage, Trivia.QuestionStatistics and the underlying tables. Coverage counts bank memberships. Questions reused across banks have one stable ID.
- Prefer the manager for normal edits. Direct writes to approved tables bypass the draft workflow. Trivia.Reviews records edits made through the manager. Trivia.Releases stores the full approved snapshots. The optional Trivia.QuestionTopics table supports multiple tags per question.
- Trivia.Equivalencies associates each question with at most one stable ConceptId. Use one distinct Position per member within a concept. A published group needs at least two approved members. Keep established identities stable for existing saves.
- The schema was seeded once from the 883 reviewed Unity questions. Never rerun schema.sql on an existing library. The seed command refuses to overwrite an existing Trivia schema.
- Dependencies are Python 3 with Tk, pyodbc, Microsoft ODBC Driver 17 or 18 and the project's Unity editor. UNITY_EDITOR_PATH can override the editor location. Connections use encryption and trust the local SQL instance's certificate. Keep this configuration local. Credentials are prompted or supplied by IWARS_SQL_PASSWORD for CLI automation. No database connection is included in a player.
- Use SQL Server backups to protect drafts and review history separately from Git.

Run from the repository root in PowerShell.

```powershell
python tools/question_library/library.py check
python tools/question_library/library.py export
python tools/question_library/library.py publish
python tools/question_library/verify.py
```

The verification script exercises the hidden form, approval, revisions, duplicate rejection and rollback on the local schema. SQL identity counters can have gaps. The optional command below aggregates recorded presentations and outcomes from local campaign coverage logs. It replaces each run's previous totals, excludes player names and save IDs, and stores no question text in the statistics table. It does not upload data externally.

```powershell
python tools/question_library/library.py stats
```


## KJV preflight

Read [the mandatory standard](../../planning/KJV_Trivia_Standard.md) first. Run the read-only check against a current export and the local 66-book KJV file. The working copy of the source is ignored by Git. On another machine supply the matching local dataset path.

```powershell
python tools/question_library/kjv_audit.py work/question-library/KJV-f627b3c2.json work/question-library/approved.json
```

The checker resolves ranges, split passages and cross-chapter citations. It verifies the translation label, structural rules and the words restored in verse completions. Read the passage to assess meaning, punctuation, options and ratings. The [December review](../../planning/KJV_Trivia_Review.html) is a static comparison. The latest SQL draft is authoritative.

The [December 20 KJV release](../../planning/KJV_Expansion_2026-12-20.md) records the approved expansion, tier counts and next coverage priorities. Run InvisibleWars.QuestionHistoryQA.CheckBattleReserve in Unity batch mode after publishing a batch to verify capacity and save history.

## Future campaign authoring

Continue from the [campaign coverage and database checkpoint](../../planning/CampaignTrivia/Campaign_Trivia_Coverage.md). The numbered candidate files and their hash-bound editorial manifests are in `planning/CampaignTrivia`. `campaign_trivia.py audit` reads the local SQL library with Windows authentication and regenerates the full CSVs under `work/CampaignTrivia`. `campaign_trivia.py review <batch.psv>` writes the inspected KJV passages and similarity candidates for that batch. After evaluating each keyed answer, distractor, difficulty and possible repeat, record the decision in `<batch>.review.json` before using `campaign_trivia.py insert <batch.psv>`.

Use a verified SQL copy-only backup before first insertion. The batch writer checks that the approved readout and bank membership match before and after its transaction. Prepared cards appear as Draft under **All banks** in Question Manager. Their SQL topic tags identify future adventure associations without renumbering existing IDs or introducing a new bank to the approved export. Do not attach them to live Unity banks or approve them until the relevant chapter's publication is explicitly authorized.

## Five-book order format

Select **Book order**, enter five canonical KJV book names, and assign positions 1?5 in their Bible order. Use `KJV book order` as the reference and `KJV` as the translation. There are no extra choices. The game supports dragging a book into a numbered position and swapping occupied positions, followed by Submit order. Review shows the correct sequence and canonical positions.

For an existing pre-format database, run `migrate_book_order.sql` once (also safe to repeat). It expands only the format/position constraints and Catalog view; it does not reseed or replace data. The seed schema already includes this format.
