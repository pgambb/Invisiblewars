# Scripture learning and review - 22 December 2026

Campaign and formation answer results now retain the question, correct answer (including numbered verse-completion blanks), explanation and complete cited KJV passage. Correct answers, wrong answers and timeouts share the same scrollable presentation. Text uses a fixed readable size, with a visible scrollbar for long readings. Continue remains explicit; reading and browsing earlier resolved answers do not resolve another turn. Previous/next answer buttons revisit readings from the current application session. No player saves, question IDs, keys, wording, SQL revisions or question-history identities are changed.

The Construct retains its simulated-outcome controls without pretending a simulation has a Scripture passage; its real-question mode uses the reading panel. Follow-up attack choices remain available alongside the reading.

## Offline source

Uses the same 66-book KJV cache as the approved December 20 release: `work/question-library/KJV-f627b3c2.json`, copied from `IW-reviewed-kjv.json`. Source SHA-256: `f627b3c24a617013a4514ab24b6dd1bb305b09af237994c018f74cb9c7e71f41`. Earlier project provenance identifies the thiagobodruk/bible `json/en_kjv.json` dataset; this change uses the pinned local cache, not an unverified newer upstream copy. See KJV_Trivia_Review.md and KJV_Expansion_2026-12-20.md.

`tools/export_kjv_reading.py` exports all 31,102 verses into `Assets/Resources/KJV.txt`, retaining wording and punctuation and removing the source's brace annotations as the existing audit does. `--check` compares the packaged text byte-for-byte with that deterministic export. The runtime reader resolves verse lists, ranges, cross-chapter ranges, semicolon-separated citations and Psalm/Psalms aliases. The full text ships offline; no network request or SQL connection is needed during play.

## Verification

Unity 6000.3.30f1 `ScriptureReadingQA.Run` passed for all 951 approved cards, including correct-answer lookup for every verse-completion key. It is also a mandatory build preflight, so a future unsupported or missing citation prevents release.

`CombatVisualReview.ScriptureDemo` passed the three question formats with correct, incorrect and timeout outcomes, long-passage scrolling, session review navigation and formation review of the reported Psalms 104:5-6 card. Screenshots are under `work/balance-v2/visual-review/scripture-*`; the graphics log is `work/scripture-review.log`. This verifies source mapping and presentation, not a new editorial review of the question banks.
