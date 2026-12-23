# Trivia demand and expansion priorities ? 22 December 2026

Initial SQL approved snapshot: 951 cards. Player saves were not modified. Counts below join sessions by save/class/board and split explicit board restarts. Older telemetry without restart markers can still include unmarked replays; observed maxima are planning bounds, not exact uninterrupted-run requirements. Menu exhaustion events are not summed as demand. Disabled choices may prevent failed-draw events, so zero failed draws does not mean adequate supply.

| Board | Tier | Local MC + verse | Largest logged board segment | Hero | Fallback in segment | Initial local target |
|---|---|---:|---:|---|---:|---:|
| Genesis | Easy | 25 | 13 | Minister | 0 | 25 |
| Genesis | Medium | 41 | 38 | BibleScholar | 0 | 50 |
| Genesis | Hard | 67 | 219 | Archaeologist | 86 | 290 |
| Genesis | VeryHard | 67 | 87 | ProdigalSon | 20 | 120 |
| Noah | Medium | 33 | 54 | Minister | 5 | 80 |
| Noah | Hard | 40 | 103 | FutureWarrior | 19 | 140 |
| Noah | VeryHard | 13 | 25 | Minister | 0 | 40 |
| Abraham | Medium | 17 | 45 | Minister | 28 | 60 |
| Abraham | Hard | 18 | 73 | FutureWarrior | 56 | 100 |
| Abraham | VeryHard | 8 | 33 | FutureWarrior | 0 | 50 |

Targets include 30% headroom rounded upward; revise after isolating any unmarked historical replays. Local banks should cover ordinary board demand without relying on fallback already spent on previous boards. Shared reserves need a separate whole-campaign budget.

Order: Abraham Hard and Medium first, then Noah Hard/Medium, then Genesis Hard/Very Hard and shared Hard reserve. Preserve tier meaning; no relabeling easy facts as Hard, recycling seen questions, or clearing save histories.

API: https://bibletrivia-api.salemwebnetwork.com/help . Public documentation inspected; GET /Questions?Page=1&PageSize=100&difficulty=3&random=false returned HTTP 401. No player data was sent. API candidates require the same passage and duplicate review as authored questions.

Working source API confirmed: https://bible.helloao.org/api/available_translations.json ; use eng_kjv, the 66-book King James (Authorized) Version. Cached Genesis 12-15 and 18-21; 206 verses match the existing reviewed KJV words after normalization (punctuation/case comparison is separate). No API trivia wording was imported.

Initial batch was 34 Abraham drafts. The completed 249-card expansion is now approved and published to Unity source; see KJV_Expansion_2026-12-22.md for the final 1,200-card inventory, reachable save-specific reserve, QA and packaging status.

## Completed Jacob readiness check

Latest verified Abraham run: 137 distinct questions, including 77 Hard across all contexts (73 in enemy combat). Jacob estimate: 150?180 total and 85?105 Hard; target 200?220 available. Current Jacob save now has 162 reachable fresh Hard and 174 fresh Very Hard across unlocked chapter and fallback banks, confirmed by gameplay draw logic rather than counts alone. Ordinary global fallback now includes 24 additional multiple-choice and 20 verse-completion cards, plus 80 canonical five-book ordering cards. Historical maxima above remain provisional replay-sensitive bounds. No player saves were modified.
