# Scripture learning and review - 22 December 2026

Campaign and formation answer results center the complete cited KJV passage. A single heading combines the green Correct/red Incorrect (or Time expired) indicator with the correct answer, including numbered verse-completion blanks. The reference appears once above the passage. The repeated question, explanation and combat result are omitted from this view; approved question data is unchanged.

Scripture uses fixed 28-point text, up from 21. Exact answer substrings are highlighted gold without changing source characters (possessive answer suffixes may be removed for matching only). When there is no exact answer phrase, including true/false facts, the full cited evidence is highlighted instead of inventing an excerpt. Compact arrows and an answer counter browse the current application session. The panel grows with its content up to 620 layout units; only overflow displays a scrollbar. Arrange UI retains its existing saved position and size controls. Continue and any follow-up/decline actions remain explicit. No player saves, question IDs, keys, wording, SQL revisions or question-history identities are changed.

The Construct retains its simulated-outcome controls without pretending a simulation has a Scripture passage; its real-question mode uses the reading panel. Follow-up attack choices remain available alongside the reading.

## Offline source

Uses the same 66-book KJV cache as the approved December 20 release: `work/question-library/KJV-f627b3c2.json`, copied from `IW-reviewed-kjv.json`. Source SHA-256: `f627b3c24a617013a4514ab24b6dd1bb305b09af237994c018f74cb9c7e71f41`. Earlier project provenance identifies the thiagobodruk/bible `json/en_kjv.json` dataset; this change uses the pinned local cache, not an unverified newer upstream copy. See KJV_Trivia_Review.md and KJV_Expansion_2026-12-20.md.

`tools/export_kjv_reading.py` exports all 31,102 verses into `Assets/Resources/KJV.txt`, retaining wording and punctuation and removing the source's brace annotations as the existing audit does. `--check` compares the packaged text byte-for-byte with that deterministic export. The runtime reader resolves verse lists, ranges, cross-chapter ranges, semicolon-separated citations and Psalm/Psalms aliases. The full text ships offline; no network request or SQL connection is needed during play.

## Verification

Unity 6000.3.30f1 `ScriptureReadingQA.Run` passed for all 951 approved cards, including correct-answer lookup for every verse-completion key. It is also a mandatory build preflight, so a future unsupported or missing citation prevents release.

`CombatVisualReview.ScriptureDemo` passed the three question formats with correct, incorrect and timeout outcomes, long-passage scrolling, session review navigation and formation review of the reported Psalms 104:5-6 card. Screenshots are under `work/balance-v2/visual-review/scripture-*`; the latest graphics log is `work/scripture-centered-final.log`. This verifies source mapping and presentation, not a new editorial review of the question banks.

The revised presentation checks strip only rich-text formatting and compare every character against the full source passage for all 951 cards. Graphics checks verify conditional scrollbar visibility, the compact Genesis 10:25 example, unchanged resolved attempts during history navigation and saved Arrange placement. Included in release 72.
