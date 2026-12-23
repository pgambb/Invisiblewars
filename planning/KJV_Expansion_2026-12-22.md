# KJV expansion and five-book ordering review - 22 December 2026

249 new cards: 34 Abraham, 91 Jacob, 24 Bible-wide multiple choice, 20 Bible-wide verse completion, 80 Bible-wide book-order sets. Existing 951 approved cards and established repeat identities are retained.

## Published coverage and verification

SQL approval and Unity source publication: **1,200 approved cards**, up from 951. New cards: 10 Easy, 34 Medium, 142 Hard, 63 Very Hard. Formats: 149 multiple choice, 20 exact KJV verse completions, 80 five-book ordering sets. All 951 previous cards retain their content, IDs, bank order and established repeat groups. Nine new Abraham explanations received a further evidence/capitalization edit through the same draft workflow.

| Bank | Easy | Medium | Hard | Very Hard | Total |
|---|---:|---:|---:|---:|---:|
| Abraham | 13 | 24 | 41 | 12 | 90 |
| Jacob | 12 | 26 | 84 | 29 | 151 |
| Bible-wide fallback (all formats) | 51 | 90 | 138 | 113 | 392 |

The latest Future Warrior Abraham run used 137 distinct questions (4 Easy, 21 Medium, 77 Hard, 35 Very Hard across all contexts). Jacob has a longer board and slightly more fixed encounters: plan for roughly 150?180 questions, with 200?220 as a reserve target and approximately 85?105 Hard. This is a planning estimate, not a guarantee for arbitrary repeated fights or unusually long runs.

An isolated draw test seeded from the current Jacob save's used-question history found **162 fresh Hard** (84 Jacob + 23 earlier-board + 55 fallback) and **174 fresh Very Hard** (29 + 39 + 106). It draws until exhaustion, checks source priority and tier, reloads decks during the sequence, and rejects repeats. These are actually reachable distinct questions, not raw asset counts. The fixture copies question history only; player saves are never edited.

Verification: `work/trivia-expansion26-qa.log` passes KJV resolution/highlighting for all 1,200 cards, history persistence, chapter/fallback exhaustion, canonical ordering rules and tabletop combat regressions. `work/book-order-review-final.log` passes five-slot placement/swapping and correct/incorrect/timeout reviews at 1280?720, 1920?1080 and 2560?1440. Captures: `work/balance-v2/visual-review/book-order-*.png`. SQL manager tests pass all-card form round trips, draft isolation, approval, duplicate rejection and rollback. Whole-library comparison candidates were reviewed: matching question structures describe different persons, events or facts; no additional equivalences were warranted.

Publication changes Unity source assets, not the already-installed Windows player. Build 75 does not contain this expansion. Include the verified combat-UI and stationary altar fixes with this work in the next Git-versioned Main Campaign build. No save resets, question recycling, cost changes or broad balance tuning were performed.

Next content follow-up: monitor actual Jacob consumption and later-board reserves (especially Joseph) before expanding the campaign further. Earlier high logged maxima may contain unmarked replay segments; they are not treated as verified single-run demand.

## Sources and review scope

KJV local source SHA256 `f627b3c24a617013a4514ab24b6dd1bb305b09af237994c018f74cb9c7e71f41`. API: https://bible.helloao.org/api/eng_kjv/GEN/25.json (and chapter-specific cached manifests). 588 Genesis verses cross-checked by normalized words against the local dataset; this is separate from passage/context, option and tier review. All new verse cards restore exact source strings, including punctuation and capitalization.

Book-order source: the 66-book KJV contents in tools/question_library/kjv_book_order.json. Five distinct books, canonical sequence, no chronological-writing claims. Distinct sets share no more than three books within the new batch. Tier rationale is preserved in SQL review notes.

Coverage inspiration: https://www.biblegateway.com/learn/bible-verses/most-read-bible-verses-2024/ . Its NIV quotations were not imported; popularity guided coverage only.

Screening: all existing approved/latest draft references and facts inspected for relevant narrative sections; high text-similarity Jacob candidates were different persons, numbers, places or events. Reversed Beth-el/Hai and derivative rebellion-year candidates excluded. Galatians 6:9 duplicate rejected before transaction commit. No existing drafts overwritten.

Source artifacts and complete before/proposed snapshots are under work/question-library. SQL review tickets retain candidate wording, choices, key, explanation, reference, tier and rationale.

## abraham.expansion26.abraham-prophet
Hard / Multiple choice / Genesis 20:7
What did God call Abraham when telling Abimelech to restore Sarah?
Choices: A prophet | A priest | A king | A judge
Key: A prophet
Genesis 20:7 identifies the answer as a prophet.
## abraham.expansion26.ally-portions
Very Hard / Multiple choice / Genesis 14:24
Which three allies did Abram name as entitled to their portion of the recovered goods?
Choices: Aner, Eshcol, and Mamre | Amraphel, Arioch, and Tidal | Bera, Birsha, and Shinab | Nahor, Haran, and Lot
Key: Aner, Eshcol, and Mamre
Abram named Aner, Eshcol, and Mamre as entitled to their portion of the goods.
## abraham.expansion26.amorite-iniquity
Hard / Multiple choice / Genesis 15:16
Whose iniquity did God say was not yet full when promising Abram's descendants would return?
Choices: The Amorites' | The Egyptians' | The Philistines' | The Moabites'
Key: The Amorites'
God said the iniquity of the Amorites was not yet full.
## abraham.expansion26.birds-pair
Hard / Multiple choice / Genesis 15:9
Which two birds did God tell Abram to bring for the covenant sacrifice?
Choices: A turtledove and a young pigeon | A raven and a young eagle | A sparrow and a swallow | A quail and a partridge
Key: A turtledove and a young pigeon
Genesis 15:9 identifies the answer as a turtledove and a young pigeon.
## abraham.expansion26.covenant-gift
Hard / Multiple choice / Genesis 21:27
Which animals did Abraham give Abimelech when they made a covenant?
Choices: Sheep and oxen | Goats and camels | Rams and asses | Heifers and pigeons
Key: Sheep and oxen
Genesis 21:27 identifies the answer as sheep and oxen.
## abraham.expansion26.door-blindness
Medium / Multiple choice / Genesis 19:10-11
What struck the men outside Lot's house when the angels protected him?
Choices: Blindness | Leprosy | Deafness | Paralysis
Key: Blindness
Genesis 19:10-11 identifies the answer as blindness.
## abraham.expansion26.elam-king
Very Hard / Multiple choice / Genesis 14:1-4
Which king of Elam had been served by the kings who later rebelled?
Choices: Chedorlaomer | Amraphel | Arioch | Tidal
Key: Chedorlaomer
Genesis 14 names Chedorlaomer as king of Elam.
## abraham.expansion26.euphrates-boundary
Hard / Multiple choice / Genesis 15:18
Which great river marked one boundary of the land promised to Abram's descendants?
Choices: Euphrates | Jordan | Hiddekel | Kishon
Key: Euphrates
The covenant named the river Euphrates as the great river at the boundary.
## abraham.expansion26.everlasting-name
Hard / Multiple choice / Genesis 21:33
What description of God accompanies Abraham's worship after planting the grove at Beer-sheba?
Choices: The everlasting God | The jealous God | The living God | The mighty God
Key: The everlasting God
After planting the grove at Beer-sheba, Abraham called on the LORD, the everlasting God.
## abraham.expansion26.fowls-away
Medium / Multiple choice / Genesis 15:11
What did Abram do when birds came down upon the sacrificial carcasses?
Choices: Drove them away | Caught them in a net | Fed them grain | Built cages for them
Key: Drove them away
Abram drove away the fowls that came down upon the carcases.
## abraham.expansion26.grove-location
Hard / Multiple choice / Genesis 21:33
Where did Abraham plant a grove and call on the everlasting God?
Choices: Beer-sheba | Hebron | Gerar | Bethel
Key: Beer-sheba
Abraham planted a grove in Beer-sheba.
## abraham.expansion26.healed-household
Medium / Multiple choice / Genesis 20:17-18
What did Abraham do before God healed Abimelech's household?
Choices: Prayed to God | Built a city | Dug a well | Sent away his servants
Key: Prayed to God
Abraham prayed to God, who healed Abimelech, his wife, and his maidservants.
## abraham.expansion26.hobah
Very Hard / Multiple choice / Genesis 14:15
To which place did Abram pursue the defeated captors of Lot?
Choices: Hobah | Ham | Hazezon-tamar | En-mishpat
Key: Hobah
After striking the captors by night, Abram pursued them to Hobah.
## abraham.expansion26.lot-bread
Hard / Multiple choice / Genesis 19:3
What kind of bread did Lot bake for the angels?
Choices: Unleavened bread | Leavened bread | Barley loaves | Mouldy bread
Key: Unleavened bread
Genesis 19:3 identifies the answer as unleavened bread.
## abraham.expansion26.lot-east
Hard / Multiple choice / Genesis 13:11
In which direction did Lot travel when he separated from Abram?
Choices: East | West | North | South
Key: East
Genesis 13:11 identifies the answer as east.
## abraham.expansion26.lot-gate
Medium / Multiple choice / Genesis 19:1
Where was Lot sitting when the two angels arrived in Sodom?
Choices: In the city gate | At his table | Beside a fountain | On his roof
Key: In the city gate
Genesis 19:1 identifies the answer as in the city gate.
## abraham.expansion26.meal-measures
Hard / Multiple choice / Genesis 18:6
How many measures of fine meal did Abraham tell Sarah to prepare for the visitors?
Choices: Three | Two | Five | Seven
Key: Three
Genesis 18:6 identifies the answer as three.
## abraham.expansion26.night-rescue
Hard / Multiple choice / Genesis 14:15
When did Abram divide his forces and attack Lot's captors?
Choices: By night | At noon | At sunrise | In the afternoon
Key: By night
Genesis 14:15 identifies the answer as by night.
## abraham.expansion26.perizzites
Hard / Multiple choice / Genesis 13:7
Which people lived in the land alongside the Canaanites when Abram's and Lot's herdsmen disputed?
Choices: Perizzites | Philistines | Moabites | Ammonites
Key: Perizzites
Genesis 13:7 names the Canaanite and the Perizzite as dwelling in the land.
## abraham.expansion26.rescue-dan
Hard / Multiple choice / Genesis 14:13-15
To which place did Abram first pursue the captors of Lot?
Choices: Dan | Gerar | Bethel | Hebron
Key: Dan
Abram first pursued the captors to Dan; after striking them, he pursued them to Hobah.
## abraham.expansion26.return-generation
Hard / Multiple choice / Genesis 15:16
In which generation did God say Abram's descendants would return to the land?
Choices: Fourth | Second | Sixth | Tenth
Key: Fourth
Genesis 15:16 identifies the answer as fourth.
## abraham.expansion26.sacrifice-age
Hard / Multiple choice / Genesis 15:9
How old were the heifer, she goat, and ram God told Abram to bring?
Choices: Three years | One year | Two years | Five years
Key: Three years
Genesis 15:9 identifies the answer as three years.
## abraham.expansion26.shared-father
Hard / Multiple choice / Genesis 20:12
Which parent did Abraham say he and Sarah shared?
Choices: Their father | Their mother | Both parents | Neither parent
Key: Their father
Abraham said Sarah was the daughter of his father, but not of his mother.
## abraham.expansion26.shinar-king
Very Hard / Multiple choice / Genesis 14:1
Who was king of Shinar during the war in which Lot was captured?
Choices: Amraphel | Arioch | Tidal | Chedorlaomer
Key: Amraphel
Genesis 14:1 names Amraphel as king of Shinar.
## abraham.expansion26.siddim-pits
Hard / Multiple choice / Genesis 14:8-10
What filled the vale of Siddim where the kings fought?
Choices: Slimepits | Wells of water | Piles of stones | Fields of barley
Key: Slimepits
Genesis 14:8-10 identifies the answer as slimepits.
## abraham.expansion26.silver-gift
Hard / Multiple choice / Genesis 20:16
How many pieces of silver did Abimelech say he had given Abraham?
Choices: One thousand | One hundred | Four hundred | Three thousand
Key: One thousand
Genesis 20:16 identifies the answer as one thousand.
## abraham.expansion26.sodom-persons
Hard / Multiple choice / Genesis 14:21
What did the king of Sodom ask Abram to return after the rescue?
Choices: The persons | The cattle | The silver | The weapons
Key: The persons
The king of Sodom asked Abram for the persons and offered him the goods.
## abraham.expansion26.southward
Medium / Multiple choice / Genesis 12:9
In which direction did Abram journey after building an altar near Beth-el?
Choices: South | North | East | West
Key: South
Genesis 12:9 identifies the answer as south.
## abraham.expansion26.under-tree
Medium / Multiple choice / Genesis 18:4-8
Where did Abraham stand while his visitors ate?
Choices: Under the tree | Inside the tent | Beside the well | At the city gate
Key: Under the tree
Genesis 18:4-8 identifies the answer as under the tree.
## abraham.expansion26.undivided-birds
Hard / Multiple choice / Genesis 15:9-10
Which animals did Abram leave undivided when preparing the covenant sacrifice?
Choices: The birds | The heifer | The she goat | The ram
Key: The birds
Abram divided the other animals, but did not divide the birds.
## abraham.expansion26.vision-shield
Medium / Multiple choice / Genesis 15:1
What did the LORD call himself when telling Abram not to fear?
Choices: His shield and reward | His shepherd and door | His rock and fortress | His vine and branch
Key: His shield and reward
The LORD told Abram that he was his shield and exceeding great reward.
## abraham.expansion26.visitor-dairy
Hard / Multiple choice / Genesis 18:8
Which two dairy foods did Abraham set before his visitors?
Choices: Butter and milk | Cheese and milk | Butter and cheese | Curds and whey
Key: Butter and milk
Abraham set butter and milk before the visitors along with the prepared calf.
## abraham.expansion26.well-taken
Hard / Multiple choice / Genesis 21:25
What had Abimelech's servants violently taken that Abraham complained about?
Choices: A well of water | A flock of sheep | A field of barley | A herd of camels
Key: A well of water
Genesis 21:25 identifies the answer as a well of water.
## abraham.expansion26.years-service
Hard / Multiple choice / Genesis 14:4
How many years had the kings served Chedorlaomer before their rebellion?
Choices: Twelve | Ten | Fourteen | Sixteen
Key: Twelve
Genesis 14:4 identifies the answer as twelve.
## bookorder26.1-19-40-43-66
Easy / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: John | Genesis | Revelation | Matthew | Psalms
Key: Genesis -> Psalms -> Matthew -> John -> Revelation
KJV positions: Genesis (1), Psalms (19), Matthew (40), John (43), Revelation (66).
## bookorder26.1-19-41-42-44
Easy / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Psalms | Luke | Genesis | Mark | Acts
Key: Genesis -> Psalms -> Mark -> Luke -> Acts
KJV positions: Genesis (1), Psalms (19), Mark (41), Luke (42), Acts (44).
## bookorder26.1-2-40-41-42
Easy / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Luke | Genesis | Mark | Exodus | Matthew
Key: Genesis -> Exodus -> Matthew -> Mark -> Luke
KJV positions: Genesis (1), Exodus (2), Matthew (40), Mark (41), Luke (42).
## bookorder26.1-2-41-44-66
Easy / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Acts | Mark | Genesis | Revelation | Exodus
Key: Genesis -> Exodus -> Mark -> Acts -> Revelation
KJV positions: Genesis (1), Exodus (2), Mark (41), Acts (44), Revelation (66).
## bookorder26.1-41-42-43-66
Easy / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Genesis | Revelation | Luke | Mark | John
Key: Genesis -> Mark -> Luke -> John -> Revelation
KJV positions: Genesis (1), Mark (41), Luke (42), John (43), Revelation (66).
## bookorder26.10-12-17-19-21
Medium / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Esther | Ecclesiastes | Psalms | 2 Kings | 2 Samuel
Key: 2 Samuel -> 2 Kings -> Esther -> Psalms -> Ecclesiastes
KJV positions: 2 Samuel (10), 2 Kings (12), Esther (17), Psalms (19), Ecclesiastes (21).
## bookorder26.11-12-16-19-21
Medium / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Nehemiah | Ecclesiastes | Psalms | 1 Kings | 2 Kings
Key: 1 Kings -> 2 Kings -> Nehemiah -> Psalms -> Ecclesiastes
KJV positions: 1 Kings (11), 2 Kings (12), Nehemiah (16), Psalms (19), Ecclesiastes (21).
## bookorder26.19-20-40-41-42
Easy / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Mark | Proverbs | Matthew | Luke | Psalms
Key: Psalms -> Proverbs -> Matthew -> Mark -> Luke
KJV positions: Psalms (19), Proverbs (20), Matthew (40), Mark (41), Luke (42).
## bookorder26.19-20-40-44-66
Easy / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Matthew | Proverbs | Revelation | Psalms | Acts
Key: Psalms -> Proverbs -> Matthew -> Acts -> Revelation
KJV positions: Psalms (19), Proverbs (20), Matthew (40), Acts (44), Revelation (66).
## bookorder26.2-19-20-42-66
Easy / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Luke | Proverbs | Revelation | Psalms | Exodus
Key: Exodus -> Psalms -> Proverbs -> Luke -> Revelation
KJV positions: Exodus (2), Psalms (19), Proverbs (20), Luke (42), Revelation (66).
## bookorder26.2-20-41-42-44
Easy / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Luke | Proverbs | Acts | Exodus | Mark
Key: Exodus -> Proverbs -> Mark -> Luke -> Acts
KJV positions: Exodus (2), Proverbs (20), Mark (41), Luke (42), Acts (44).
## bookorder26.2-42-43-44-66
Easy / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Luke | Revelation | Exodus | Acts | John
Key: Exodus -> Luke -> John -> Acts -> Revelation
KJV positions: Exodus (2), Luke (42), John (43), Acts (44), Revelation (66).
## bookorder26.28-29-30-35-37
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Haggai | Joel | Habakkuk | Hosea | Amos
Key: Hosea -> Joel -> Amos -> Habakkuk -> Haggai
KJV positions: Hosea (28), Joel (29), Amos (30), Habakkuk (35), Haggai (37).
## bookorder26.28-29-31-32-33
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Obadiah | Jonah | Hosea | Joel | Micah
Key: Hosea -> Joel -> Obadiah -> Jonah -> Micah
KJV positions: Hosea (28), Joel (29), Obadiah (31), Jonah (32), Micah (33).
## bookorder26.28-29-31-35-38
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Obadiah | Habakkuk | Hosea | Zechariah | Joel
Key: Hosea -> Joel -> Obadiah -> Habakkuk -> Zechariah
KJV positions: Hosea (28), Joel (29), Obadiah (31), Habakkuk (35), Zechariah (38).
## bookorder26.28-29-32-35-39
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Hosea | Malachi | Joel | Jonah | Habakkuk
Key: Hosea -> Joel -> Jonah -> Habakkuk -> Malachi
KJV positions: Hosea (28), Joel (29), Jonah (32), Habakkuk (35), Malachi (39).
## bookorder26.28-30-32-35-38
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Hosea | Habakkuk | Amos | Jonah | Zechariah
Key: Hosea -> Amos -> Jonah -> Habakkuk -> Zechariah
KJV positions: Hosea (28), Amos (30), Jonah (32), Habakkuk (35), Zechariah (38).
## bookorder26.28-30-34-36-37
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Haggai | Zephaniah | Nahum | Amos | Hosea
Key: Hosea -> Amos -> Nahum -> Zephaniah -> Haggai
KJV positions: Hosea (28), Amos (30), Nahum (34), Zephaniah (36), Haggai (37).
## bookorder26.28-31-33-34-37
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Nahum | Obadiah | Hosea | Micah | Haggai
Key: Hosea -> Obadiah -> Micah -> Nahum -> Haggai
KJV positions: Hosea (28), Obadiah (31), Micah (33), Nahum (34), Haggai (37).
## bookorder26.28-31-33-36-38
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Zechariah | Micah | Zephaniah | Hosea | Obadiah
Key: Hosea -> Obadiah -> Micah -> Zephaniah -> Zechariah
KJV positions: Hosea (28), Obadiah (31), Micah (33), Zephaniah (36), Zechariah (38).
## bookorder26.28-31-34-35-36
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Habakkuk | Zephaniah | Hosea | Nahum | Obadiah
Key: Hosea -> Obadiah -> Nahum -> Habakkuk -> Zephaniah
KJV positions: Hosea (28), Obadiah (31), Nahum (34), Habakkuk (35), Zephaniah (36).
## bookorder26.28-32-33-34-36
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Zephaniah | Micah | Nahum | Jonah | Hosea
Key: Hosea -> Jonah -> Micah -> Nahum -> Zephaniah
KJV positions: Hosea (28), Jonah (32), Micah (33), Nahum (34), Zephaniah (36).
## bookorder26.28-32-33-37-38
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Jonah | Hosea | Micah | Haggai | Zechariah
Key: Hosea -> Jonah -> Micah -> Haggai -> Zechariah
KJV positions: Hosea (28), Jonah (32), Micah (33), Haggai (37), Zechariah (38).
## bookorder26.28-32-35-36-37
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Haggai | Jonah | Hosea | Habakkuk | Zephaniah
Key: Hosea -> Jonah -> Habakkuk -> Zephaniah -> Haggai
KJV positions: Hosea (28), Jonah (32), Habakkuk (35), Zephaniah (36), Haggai (37).
## bookorder26.28-36-37-38-39
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Haggai | Zephaniah | Hosea | Zechariah | Malachi
Key: Hosea -> Zephaniah -> Haggai -> Zechariah -> Malachi
KJV positions: Hosea (28), Zephaniah (36), Haggai (37), Zechariah (38), Malachi (39).
## bookorder26.29-30-31-34-37
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Amos | Obadiah | Nahum | Haggai | Joel
Key: Joel -> Amos -> Obadiah -> Nahum -> Haggai
KJV positions: Joel (29), Amos (30), Obadiah (31), Nahum (34), Haggai (37).
## bookorder26.29-31-32-36-37
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Obadiah | Haggai | Joel | Jonah | Zephaniah
Key: Joel -> Obadiah -> Jonah -> Zephaniah -> Haggai
KJV positions: Joel (29), Obadiah (31), Jonah (32), Zephaniah (36), Haggai (37).
## bookorder26.29-31-33-34-35
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Habakkuk | Obadiah | Micah | Nahum | Joel
Key: Joel -> Obadiah -> Micah -> Nahum -> Habakkuk
KJV positions: Joel (29), Obadiah (31), Micah (33), Nahum (34), Habakkuk (35).
## bookorder26.29-32-33-37-39
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Micah | Malachi | Haggai | Jonah | Joel
Key: Joel -> Jonah -> Micah -> Haggai -> Malachi
KJV positions: Joel (29), Jonah (32), Micah (33), Haggai (37), Malachi (39).
## bookorder26.29-32-34-37-38
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Nahum | Jonah | Zechariah | Joel | Haggai
Key: Joel -> Jonah -> Nahum -> Haggai -> Zechariah
KJV positions: Joel (29), Jonah (32), Nahum (34), Haggai (37), Zechariah (38).
## bookorder26.29-33-35-36-39
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Malachi | Micah | Zephaniah | Habakkuk | Joel
Key: Joel -> Micah -> Habakkuk -> Zephaniah -> Malachi
KJV positions: Joel (29), Micah (33), Habakkuk (35), Zephaniah (36), Malachi (39).
## bookorder26.29-34-36-37-39
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Joel | Nahum | Zephaniah | Malachi | Haggai
Key: Joel -> Nahum -> Zephaniah -> Haggai -> Malachi
KJV positions: Joel (29), Nahum (34), Zephaniah (36), Haggai (37), Malachi (39).
## bookorder26.30-31-32-38-39
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Jonah | Malachi | Zechariah | Obadiah | Amos
Key: Amos -> Obadiah -> Jonah -> Zechariah -> Malachi
KJV positions: Amos (30), Obadiah (31), Jonah (32), Zechariah (38), Malachi (39).
## bookorder26.30-31-34-35-38
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Nahum | Amos | Habakkuk | Zechariah | Obadiah
Key: Amos -> Obadiah -> Nahum -> Habakkuk -> Zechariah
KJV positions: Amos (30), Obadiah (31), Nahum (34), Habakkuk (35), Zechariah (38).
## bookorder26.30-31-35-37-39
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Haggai | Malachi | Habakkuk | Amos | Obadiah
Key: Amos -> Obadiah -> Habakkuk -> Haggai -> Malachi
KJV positions: Amos (30), Obadiah (31), Habakkuk (35), Haggai (37), Malachi (39).
## bookorder26.30-32-33-35-36
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Habakkuk | Zephaniah | Jonah | Micah | Amos
Key: Amos -> Jonah -> Micah -> Habakkuk -> Zephaniah
KJV positions: Amos (30), Jonah (32), Micah (33), Habakkuk (35), Zephaniah (36).
## bookorder26.30-32-36-37-38
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Amos | Zechariah | Zephaniah | Haggai | Jonah
Key: Amos -> Jonah -> Zephaniah -> Haggai -> Zechariah
KJV positions: Amos (30), Jonah (32), Zephaniah (36), Haggai (37), Zechariah (38).
## bookorder26.30-35-36-38-39
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Habakkuk | Zechariah | Malachi | Amos | Zephaniah
Key: Amos -> Habakkuk -> Zephaniah -> Zechariah -> Malachi
KJV positions: Amos (30), Habakkuk (35), Zephaniah (36), Zechariah (38), Malachi (39).
## bookorder26.31-32-35-36-39
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Jonah | Zephaniah | Habakkuk | Obadiah | Malachi
Key: Obadiah -> Jonah -> Habakkuk -> Zephaniah -> Malachi
KJV positions: Obadiah (31), Jonah (32), Habakkuk (35), Zephaniah (36), Malachi (39).
## bookorder26.31-33-34-36-39
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Micah | Zephaniah | Nahum | Malachi | Obadiah
Key: Obadiah -> Micah -> Nahum -> Zephaniah -> Malachi
KJV positions: Obadiah (31), Micah (33), Nahum (34), Zephaniah (36), Malachi (39).
## bookorder26.33-34-35-36-37
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Micah | Haggai | Zephaniah | Habakkuk | Nahum
Key: Micah -> Nahum -> Habakkuk -> Zephaniah -> Haggai
KJV positions: Micah (33), Nahum (34), Habakkuk (35), Zephaniah (36), Haggai (37).
## bookorder26.33-34-37-38-39
Very Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Malachi | Micah | Zechariah | Haggai | Nahum
Key: Micah -> Nahum -> Haggai -> Zechariah -> Malachi
KJV positions: Micah (33), Nahum (34), Haggai (37), Zechariah (38), Malachi (39).
## bookorder26.45-46-47-48-52
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: 1 Corinthians | Galatians | 1 Thessalonians | Romans | 2 Corinthians
Key: Romans -> 1 Corinthians -> 2 Corinthians -> Galatians -> 1 Thessalonians
KJV positions: Romans (45), 1 Corinthians (46), 2 Corinthians (47), Galatians (48), 1 Thessalonians (52).
## bookorder26.45-46-51-56-58
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Titus | Hebrews | Colossians | Romans | 1 Corinthians
Key: Romans -> 1 Corinthians -> Colossians -> Titus -> Hebrews
KJV positions: Romans (45), 1 Corinthians (46), Colossians (51), Titus (56), Hebrews (58).
## bookorder26.45-47-48-54-55
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: 1 Timothy | Galatians | 2 Timothy | 2 Corinthians | Romans
Key: Romans -> 2 Corinthians -> Galatians -> 1 Timothy -> 2 Timothy
KJV positions: Romans (45), 2 Corinthians (47), Galatians (48), 1 Timothy (54), 2 Timothy (55).
## bookorder26.45-47-50-51-53
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Romans | 2 Thessalonians | Colossians | 2 Corinthians | Philippians
Key: Romans -> 2 Corinthians -> Philippians -> Colossians -> 2 Thessalonians
KJV positions: Romans (45), 2 Corinthians (47), Philippians (50), Colossians (51), 2 Thessalonians (53).
## bookorder26.45-47-50-54-57
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Romans | Philippians | Philemon | 2 Corinthians | 1 Timothy
Key: Romans -> 2 Corinthians -> Philippians -> 1 Timothy -> Philemon
KJV positions: Romans (45), 2 Corinthians (47), Philippians (50), 1 Timothy (54), Philemon (57).
## bookorder26.45-47-51-54-56
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Titus | 1 Timothy | 2 Corinthians | Romans | Colossians
Key: Romans -> 2 Corinthians -> Colossians -> 1 Timothy -> Titus
KJV positions: Romans (45), 2 Corinthians (47), Colossians (51), 1 Timothy (54), Titus (56).
## bookorder26.45-47-52-53-57
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: 2 Corinthians | 1 Thessalonians | 2 Thessalonians | Philemon | Romans
Key: Romans -> 2 Corinthians -> 1 Thessalonians -> 2 Thessalonians -> Philemon
KJV positions: Romans (45), 2 Corinthians (47), 1 Thessalonians (52), 2 Thessalonians (53), Philemon (57).
## bookorder26.45-48-53-54-57
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: 2 Thessalonians | Galatians | Philemon | Romans | 1 Timothy
Key: Romans -> Galatians -> 2 Thessalonians -> 1 Timothy -> Philemon
KJV positions: Romans (45), Galatians (48), 2 Thessalonians (53), 1 Timothy (54), Philemon (57).
## bookorder26.45-49-52-53-55
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: 2 Thessalonians | Romans | Ephesians | 2 Timothy | 1 Thessalonians
Key: Romans -> Ephesians -> 1 Thessalonians -> 2 Thessalonians -> 2 Timothy
KJV positions: Romans (45), Ephesians (49), 1 Thessalonians (52), 2 Thessalonians (53), 2 Timothy (55).
## bookorder26.45-50-52-57-58
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Philippians | Philemon | Hebrews | Romans | 1 Thessalonians
Key: Romans -> Philippians -> 1 Thessalonians -> Philemon -> Hebrews
KJV positions: Romans (45), Philippians (50), 1 Thessalonians (52), Philemon (57), Hebrews (58).
## bookorder26.45-53-54-56-58
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Romans | 2 Thessalonians | 1 Timothy | Hebrews | Titus
Key: Romans -> 2 Thessalonians -> 1 Timothy -> Titus -> Hebrews
KJV positions: Romans (45), 2 Thessalonians (53), 1 Timothy (54), Titus (56), Hebrews (58).
## bookorder26.45-54-55-57-58
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: 2 Timothy | Hebrews | Philemon | 1 Timothy | Romans
Key: Romans -> 1 Timothy -> 2 Timothy -> Philemon -> Hebrews
KJV positions: Romans (45), 1 Timothy (54), 2 Timothy (55), Philemon (57), Hebrews (58).
## bookorder26.46-47-49-57-58
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: 2 Corinthians | 1 Corinthians | Philemon | Ephesians | Hebrews
Key: 1 Corinthians -> 2 Corinthians -> Ephesians -> Philemon -> Hebrews
KJV positions: 1 Corinthians (46), 2 Corinthians (47), Ephesians (49), Philemon (57), Hebrews (58).
## bookorder26.46-48-51-55-58
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: 2 Timothy | Hebrews | Colossians | 1 Corinthians | Galatians
Key: 1 Corinthians -> Galatians -> Colossians -> 2 Timothy -> Hebrews
KJV positions: 1 Corinthians (46), Galatians (48), Colossians (51), 2 Timothy (55), Hebrews (58).
## bookorder26.46-48-52-55-57
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: 1 Corinthians | 2 Timothy | Philemon | 1 Thessalonians | Galatians
Key: 1 Corinthians -> Galatians -> 1 Thessalonians -> 2 Timothy -> Philemon
KJV positions: 1 Corinthians (46), Galatians (48), 1 Thessalonians (52), 2 Timothy (55), Philemon (57).
## bookorder26.46-48-54-57-58
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: 1 Corinthians | Philemon | Galatians | Hebrews | 1 Timothy
Key: 1 Corinthians -> Galatians -> 1 Timothy -> Philemon -> Hebrews
KJV positions: 1 Corinthians (46), Galatians (48), 1 Timothy (54), Philemon (57), Hebrews (58).
## bookorder26.46-49-51-53-57
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Philemon | Colossians | 2 Thessalonians | Ephesians | 1 Corinthians
Key: 1 Corinthians -> Ephesians -> Colossians -> 2 Thessalonians -> Philemon
KJV positions: 1 Corinthians (46), Ephesians (49), Colossians (51), 2 Thessalonians (53), Philemon (57).
## bookorder26.46-49-53-54-58
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: 1 Timothy | 2 Thessalonians | Ephesians | 1 Corinthians | Hebrews
Key: 1 Corinthians -> Ephesians -> 2 Thessalonians -> 1 Timothy -> Hebrews
KJV positions: 1 Corinthians (46), Ephesians (49), 2 Thessalonians (53), 1 Timothy (54), Hebrews (58).
## bookorder26.46-50-51-57-58
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Philippians | Hebrews | 1 Corinthians | Philemon | Colossians
Key: 1 Corinthians -> Philippians -> Colossians -> Philemon -> Hebrews
KJV positions: 1 Corinthians (46), Philippians (50), Colossians (51), Philemon (57), Hebrews (58).
## bookorder26.46-51-52-54-56
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Colossians | 1 Corinthians | 1 Timothy | 1 Thessalonians | Titus
Key: 1 Corinthians -> Colossians -> 1 Thessalonians -> 1 Timothy -> Titus
KJV positions: 1 Corinthians (46), Colossians (51), 1 Thessalonians (52), 1 Timothy (54), Titus (56).
## bookorder26.47-48-50-57-58
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Hebrews | Philippians | 2 Corinthians | Philemon | Galatians
Key: 2 Corinthians -> Galatians -> Philippians -> Philemon -> Hebrews
KJV positions: 2 Corinthians (47), Galatians (48), Philippians (50), Philemon (57), Hebrews (58).
## bookorder26.47-49-53-55-56
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Ephesians | 2 Thessalonians | 2 Timothy | Titus | 2 Corinthians
Key: 2 Corinthians -> Ephesians -> 2 Thessalonians -> 2 Timothy -> Titus
KJV positions: 2 Corinthians (47), Ephesians (49), 2 Thessalonians (53), 2 Timothy (55), Titus (56).
## bookorder26.47-50-51-52-56
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Titus | Philippians | 2 Corinthians | Colossians | 1 Thessalonians
Key: 2 Corinthians -> Philippians -> Colossians -> 1 Thessalonians -> Titus
KJV positions: 2 Corinthians (47), Philippians (50), Colossians (51), 1 Thessalonians (52), Titus (56).
## bookorder26.47-50-52-55-58
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: 2 Timothy | 1 Thessalonians | 2 Corinthians | Philippians | Hebrews
Key: 2 Corinthians -> Philippians -> 1 Thessalonians -> 2 Timothy -> Hebrews
KJV positions: 2 Corinthians (47), Philippians (50), 1 Thessalonians (52), 2 Timothy (55), Hebrews (58).
## bookorder26.48-49-51-53-55
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Colossians | Ephesians | Galatians | 2 Thessalonians | 2 Timothy
Key: Galatians -> Ephesians -> Colossians -> 2 Thessalonians -> 2 Timothy
KJV positions: Galatians (48), Ephesians (49), Colossians (51), 2 Thessalonians (53), 2 Timothy (55).
## bookorder26.48-50-54-56-57
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Philemon | Galatians | Philippians | Titus | 1 Timothy
Key: Galatians -> Philippians -> 1 Timothy -> Titus -> Philemon
KJV positions: Galatians (48), Philippians (50), 1 Timothy (54), Titus (56), Philemon (57).
## bookorder26.48-51-52-53-54
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: 2 Thessalonians | 1 Thessalonians | Colossians | 1 Timothy | Galatians
Key: Galatians -> Colossians -> 1 Thessalonians -> 2 Thessalonians -> 1 Timothy
KJV positions: Galatians (48), Colossians (51), 1 Thessalonians (52), 2 Thessalonians (53), 1 Timothy (54).
## bookorder26.50-52-53-54-55
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: 1 Thessalonians | 1 Timothy | Philippians | 2 Timothy | 2 Thessalonians
Key: Philippians -> 1 Thessalonians -> 2 Thessalonians -> 1 Timothy -> 2 Timothy
KJV positions: Philippians (50), 1 Thessalonians (52), 2 Thessalonians (53), 1 Timothy (54), 2 Timothy (55).
## bookorder26.51-52-53-55-58
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Hebrews | 1 Thessalonians | 2 Thessalonians | 2 Timothy | Colossians
Key: Colossians -> 1 Thessalonians -> 2 Thessalonians -> 2 Timothy -> Hebrews
KJV positions: Colossians (51), 1 Thessalonians (52), 2 Thessalonians (53), 2 Timothy (55), Hebrews (58).
## bookorder26.52-54-55-56-57
Hard / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: 1 Thessalonians | 2 Timothy | Philemon | 1 Timothy | Titus
Key: 1 Thessalonians -> 1 Timothy -> 2 Timothy -> Titus -> Philemon
KJV positions: 1 Thessalonians (52), 1 Timothy (54), 2 Timothy (55), Titus (56), Philemon (57).
## bookorder26.6-10-11-15-21
Medium / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Ecclesiastes | 2 Samuel | Ezra | 1 Kings | Joshua
Key: Joshua -> 2 Samuel -> 1 Kings -> Ezra -> Ecclesiastes
KJV positions: Joshua (6), 2 Samuel (10), 1 Kings (11), Ezra (15), Ecclesiastes (21).
## bookorder26.7-10-17-18-19
Medium / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Psalms | Esther | Job | Judges | 2 Samuel
Key: Judges -> 2 Samuel -> Esther -> Job -> Psalms
KJV positions: Judges (7), 2 Samuel (10), Esther (17), Job (18), Psalms (19).
## bookorder26.7-12-15-17-19
Medium / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Ezra | Judges | 2 Kings | Esther | Psalms
Key: Judges -> 2 Kings -> Ezra -> Esther -> Psalms
KJV positions: Judges (7), 2 Kings (12), Ezra (15), Esther (17), Psalms (19).
## bookorder26.7-15-16-19-20
Medium / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Nehemiah | Proverbs | Ezra | Psalms | Judges
Key: Judges -> Ezra -> Nehemiah -> Psalms -> Proverbs
KJV positions: Judges (7), Ezra (15), Nehemiah (16), Psalms (19), Proverbs (20).
## bookorder26.7-9-16-17-19
Medium / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Nehemiah | Judges | Psalms | 1 Samuel | Esther
Key: Judges -> 1 Samuel -> Nehemiah -> Esther -> Psalms
KJV positions: Judges (7), 1 Samuel (9), Nehemiah (16), Esther (17), Psalms (19).
## bookorder26.8-10-12-15-21
Medium / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Ecclesiastes | 2 Samuel | Ruth | 2 Kings | Ezra
Key: Ruth -> 2 Samuel -> 2 Kings -> Ezra -> Ecclesiastes
KJV positions: Ruth (8), 2 Samuel (10), 2 Kings (12), Ezra (15), Ecclesiastes (21).
## bookorder26.8-12-17-18-20
Medium / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: 2 Kings | Esther | Proverbs | Job | Ruth
Key: Ruth -> 2 Kings -> Esther -> Job -> Proverbs
KJV positions: Ruth (8), 2 Kings (12), Esther (17), Job (18), Proverbs (20).
## bookorder26.8-15-16-17-18
Medium / Book order / KJV book order
Put these five books in KJV Bible order.
Choices: Ezra | Esther | Ruth | Job | Nehemiah
Key: Ruth -> Ezra -> Nehemiah -> Esther -> Job
KJV positions: Ruth (8), Ezra (15), Nehemiah (16), Esther (17), Job (18).
## fallback.expansion26.acts-assos
Very Hard / Multiple choice / Acts 20:13-14
Where did Paul rejoin the ship after traveling on foot?
Choices: Assos | Chios | Samos | Miletus
Key: Assos
Acts 20:13-14 gives the answer: Assos.
## fallback.expansion26.acts-girdle
Hard / Multiple choice / Acts 21:10-11
What belonging of Paul did Agabus use to bind his own hands and feet?
Choices: His girdle | His cloak | His sandals | His staff
Key: His girdle
Acts 21:10-11 gives the answer: His girdle.
## fallback.expansion26.acts-mnason
Very Hard / Multiple choice / Acts 21:16
Which old disciple from Cyprus was to provide lodging for Paul's company?
Choices: Mnason | Silas | Titus | Apollos
Key: Mnason
Acts 21:16 gives the answer: Mnason.
## fallback.expansion26.acts-pentecost
Hard / Multiple choice / Acts 20:16
For which feast did Paul hope to reach Jerusalem after passing Ephesus?
Choices: Pentecost | Passover | Tabernacles | Dedication
Key: Pentecost
Acts 20:16 gives the answer: Pentecost.
## fallback.expansion26.acts-sopater
Very Hard / Multiple choice / Acts 20:4
Which companion of Paul is identified as coming from Berea?
Choices: Sopater | Secundus | Tychicus | Gaius
Key: Sopater
Acts 20:4 gives the answer: Sopater.
## fallback.expansion26.nehemiah-asaph
Very Hard / Multiple choice / Nehemiah 2:7-8
Who kept the king's forest when Nehemiah requested timber?
Choices: Asaph | Sanballat | Tobiah | Geshem
Key: Asaph
Nehemiah 2:7-8 gives the answer: Asaph.
## fallback.expansion26.nehemiah-escort
Hard / Multiple choice / Nehemiah 2:9
Whom did the king send with Nehemiah on his journey?
Choices: Army captains and horsemen | Priests and singers | Merchants and craftsmen | Scribes and treasurers
Key: Army captains and horsemen
Nehemiah 2:9 gives the answer: Army captains and horsemen.
## fallback.expansion26.nehemiah-geshem
Very Hard / Multiple choice / Nehemiah 2:19
Which Arabian joined Sanballat and Tobiah in mocking Nehemiah's rebuilding plans?
Choices: Geshem | Asaph | Hanani | Meshullam
Key: Geshem
Nehemiah 2:19 gives the answer: Geshem.
## fallback.expansion26.nehemiah-queen
Hard / Multiple choice / Nehemiah 2:6
Who was sitting beside the king when he asked Nehemiah about his journey?
Choices: The queen | The high priest | The army captain | The royal scribe
Key: The queen
Nehemiah 2:6 gives the answer: The queen.
## fallback.expansion26.nehemiah-three
Hard / Multiple choice / Nehemiah 2:11-13
How many days was Nehemiah in Jerusalem before his nighttime inspection?
Choices: Three | Five | Seven | Ten
Key: Three
Nehemiah 2:11-13 gives the answer: Three.
## fallback.expansion26.nehemiah-year
Hard / Multiple choice / Nehemiah 2:1
In which year of Artaxerxes did Nehemiah appear sad while serving wine?
Choices: Twentieth | Tenth | Fifteenth | Thirtieth
Key: Twentieth
Nehemiah 2:1 gives the answer: Twentieth.
## fallback.expansion26.ruth-ephah
Hard / Multiple choice / Ruth 2:17
About how much barley did Ruth glean on her first day in Boaz's field?
Choices: An ephah | A homer | A hin | An omer
Key: An ephah
Ruth 2:17 gives the answer: An ephah.
## fallback.expansion26.ruth-handfuls
Medium / Multiple choice / Ruth 2:15-16
What did Boaz tell his workers to leave deliberately for Ruth?
Choices: Handfuls of grain | Bundles of wood | Baskets of fruit | Jars of oil
Key: Handfuls of grain
Ruth 2:15-16 gives the answer: Handfuls of grain.
## fallback.expansion26.ruth-inheritance
Hard / Multiple choice / Ruth 4:5-6
Why did the nearer kinsman decline to redeem the property associated with Ruth?
Choices: He feared harming his own inheritance | He was forbidden to buy land | He had already left Bethlehem | He lacked witnesses at the gate
Key: He feared harming his own inheritance
Ruth 4:5-6 gives the answer: He feared harming his own inheritance.
## fallback.expansion26.ruth-mahlon
Very Hard / Multiple choice / Ruth 4:10
Which deceased husband of Ruth is named when Boaz announces their marriage?
Choices: Mahlon | Chilion | Elimelech | Obed
Key: Mahlon
Ruth 4:10 gives the answer: Mahlon.
## fallback.expansion26.ruth-midnight
Hard / Multiple choice / Ruth 3:7-8
When did Boaz discover Ruth lying at his feet?
Choices: At midnight | At sunrise | At noon | At sunset
Key: At midnight
Ruth 3:7-8 gives the answer: At midnight.
## fallback.expansion26.ruth-pharez
Very Hard / Multiple choice / Ruth 4:11-12
Whose house did the witnesses wish Boaz's house to resemble, naming Tamar's son?
Choices: Pharez | Zarah | Shelah | Onan
Key: Pharez
Ruth 4:11-12 gives the answer: Pharez.
## fallback.expansion26.ruth-shoe
Hard / Multiple choice / Ruth 4:7-8
What did the nearer kinsman remove to confirm the transaction with Boaz?
Choices: His shoe | His ring | His girdle | His mantle
Key: His shoe
Ruth 4:7-8 gives the answer: His shoe.
## fallback.expansion26.ruth-six
Hard / Multiple choice / Ruth 3:15-17
How many measures of barley did Boaz send home with Ruth?
Choices: Six | Four | Eight | Ten
Key: Six
Ruth 3:15-17 gives the answer: Six.
## fallback.expansion26.ruth-wheat
Hard / Multiple choice / Ruth 2:23
After barley harvest, through which harvest did Ruth continue gleaning with Boaz's maidens?
Choices: Wheat | Grape | Olive | Fig
Key: Wheat
Ruth 2:23 gives the answer: Wheat.
## fallback.expansion26.timothy-dalmatia
Very Hard / Multiple choice / 2 Timothy 4:10
Where had Titus gone when Paul wrote his final instructions to Timothy?
Choices: Dalmatia | Galatia | Thessalonica | Ephesus
Key: Dalmatia
2 Timothy 4:10 gives the answer: Dalmatia.
## fallback.expansion26.timothy-luke
Hard / Multiple choice / 2 Timothy 4:11
Who did Paul say was the only companion with him when writing his final instructions to Timothy?
Choices: Luke | Mark | Titus | Silas
Key: Luke
2 Timothy 4:11 gives the answer: Luke.
## fallback.expansion26.timothy-parchments
Hard / Multiple choice / 2 Timothy 4:13
Besides his cloak and books, what did Paul especially ask Timothy to bring?
Choices: The parchments | The silver | The tentcloth | The sandals
Key: The parchments
2 Timothy 4:13 gives the answer: The parchments.
## fallback.expansion26.timothy-winter
Hard / Multiple choice / 2 Timothy 4:21
Before which season did Paul urge Timothy to come?
Choices: Winter | Spring | Summer | Autumn
Key: Winter
2 Timothy 4:21 gives the answer: Winter.
## fallback.familiar26.1-corinthians-13-4
Very Hard / Complete verse / 1 Corinthians 13:4
Charity [1] long, and is kind; charity [2] not; charity [3] not itself, is not [4] up,
Choices: suffereth | envieth | vaunteth | puffed | endureth | boasteth | lifted
Key: suffereth -> envieth -> vaunteth -> puffed
The numbered words restore the exact KJV wording of 1 Corinthians 13:4.
## fallback.familiar26.1-corinthians-13-5
Very Hard / Complete verse / 1 Corinthians 13:5
Doth not behave itself [1], [2] not her own, is not easily [3], [4] no evil;
Choices: unseemly | seeketh | provoked | thinketh | proudly | desireth | angered
Key: unseemly -> seeketh -> provoked -> thinketh
The numbered words restore the exact KJV wording of 1 Corinthians 13:5.
## fallback.familiar26.colossians-3-23
Medium / Complete verse / Colossians 3:23
And whatsoever ye do, do it [1], as to the [2], and not unto men;
Choices: heartily | Lord | willingly | Father
Key: heartily -> Lord
The numbered words restore the exact KJV wording of Colossians 3:23.
## fallback.familiar26.ephesians-2-10
Hard / Complete verse / Ephesians 2:10
For we are his [1], [2] in Christ Jesus unto good works, which God hath before [3] that we should [4] in them.
Choices: workmanship | created | ordained | walk | creation | appointed | live
Key: workmanship -> created -> ordained -> walk
The numbered words restore the exact KJV wording of Ephesians 2:10.
## fallback.familiar26.jeremiah-29-11
Hard / Complete verse / Jeremiah 29:11
For I know the thoughts that I think toward you, saith the LORD , thoughts of [1], and not of [2], to give you an [3] end.
Choices: peace | evil | expected | hope | trouble | appointed
Key: peace -> evil -> expected
The numbered words restore the exact KJV wording of Jeremiah 29:11.
## fallback.familiar26.philippians-4-6
Hard / Complete verse / Philippians 4:6
Be careful for nothing; but in every thing by [1] and [2] with [3] let your requests be made known unto God.
Choices: prayer | supplication | thanksgiving | fasting | praise
Key: prayer -> supplication -> thanksgiving
The numbered words restore the exact KJV wording of Philippians 4:6.
## fallback.familiar26.philippians-4-8
Very Hard / Complete verse / Philippians 4:8
Finally, brethren, whatsoever things are true, whatsoever things are [1], whatsoever things are [2], whatsoever things are pure, whatsoever things are [3], whatsoever things are of good report; if there be any [4], and if there be any praise, think on these things.
Choices: honest | just | lovely | virtue | noble | righteous | honour
Key: honest -> just -> lovely -> virtue
The numbered words restore the exact KJV wording of Philippians 4:8.
## fallback.familiar26.psalms-23-2
Medium / Complete verse / Psalms 23:2
He maketh me to lie down in [1] pastures: he leadeth me beside the [2] waters.
Choices: green | still | deep | living
Key: green -> still
The numbered words restore the exact KJV wording of Psalms 23:2.
## fallback.familiar26.psalms-23-3
Hard / Complete verse / Psalms 23:3
He [1] my soul: he leadeth me in the paths of [2] for his name’s sake.
Choices: restoreth | righteousness | reneweth | wisdom
Key: restoreth -> righteousness
The numbered words restore the exact KJV wording of Psalms 23:3.
## fallback.familiar26.psalms-23-5
Hard / Complete verse / Psalms 23:5
Thou [1] a table before me in the presence of mine enemies: thou [2] my head with oil; my cup [3] over.
Choices: preparest | anointest | runneth | settest | poureth
Key: preparest -> anointest -> runneth
The numbered words restore the exact KJV wording of Psalms 23:5.
## fallback.familiar26.psalms-23-6
Medium / Complete verse / Psalms 23:6
Surely [1] and [2] shall follow me all the days of my life: and I will dwell in the house of the LORD for ever.
Choices: goodness | mercy | strength | honour
Key: goodness -> mercy
The numbered words restore the exact KJV wording of Psalms 23:6.
## fallback.familiar26.psalms-91-1
Hard / Complete verse / Psalms 91:1
He that dwelleth in the [1] place of the most High shall abide under the [2] of the [3].
Choices: secret | shadow | Almighty | holy | shelter
Key: secret -> shadow -> Almighty
The numbered words restore the exact KJV wording of Psalms 91:1.
## fallback.familiar26.psalms-91-13
Very Hard / Complete verse / Psalms 91:13
Thou shalt tread upon the lion and [1]: the young lion and the [2] shalt thou [3] under feet.
Choices: adder | dragon | trample | cobra | serpent | tread
Key: adder -> dragon -> trample
The numbered words restore the exact KJV wording of Psalms 91:13.
## fallback.familiar26.psalms-91-2
Hard / Complete verse / Psalms 91:2
I will say of the LORD , He is my [1] and my [2]: my God; in him will I [3].
Choices: refuge | fortress | trust | strength | hope
Key: refuge -> fortress -> trust
The numbered words restore the exact KJV wording of Psalms 91:2.
## fallback.familiar26.psalms-91-3
Very Hard / Complete verse / Psalms 91:3
Surely he shall deliver thee from the [1] of the [2], and from the [3] pestilence.
Choices: snare | fowler | noisome | net | deadly | hunter
Key: snare -> fowler -> noisome
The numbered words restore the exact KJV wording of Psalms 91:3.
## fallback.familiar26.psalms-91-4
Very Hard / Complete verse / Psalms 91:4
He shall cover thee with his [1], and under his [2] shalt thou trust: his truth shall be thy [3] and [4].
Choices: feathers | wings | shield | buckler | arms | sword | rampart
Key: feathers -> wings -> shield -> buckler
The numbered words restore the exact KJV wording of Psalms 91:4.
## fallback.familiar26.psalms-91-5
Hard / Complete verse / Psalms 91:5
Thou shalt not be afraid for the [1] by night; nor for the [2] that flieth by day;
Choices: terror | arrow | danger | spear
Key: terror -> arrow
The numbered words restore the exact KJV wording of Psalms 91:5.
## fallback.familiar26.psalms-91-6
Very Hard / Complete verse / Psalms 91:6
Nor for the [1] that walketh in [2]; nor for the [3] that wasteth at [4].
Choices: pestilence | darkness | destruction | noonday | sickness | midnight
Key: pestilence -> darkness -> destruction -> noonday
The numbered words restore the exact KJV wording of Psalms 91:6.
## fallback.familiar26.psalms-91-7
Hard / Complete verse / Psalms 91:7
A thousand shall fall at thy [1], and [2] thousand at thy right hand; but it shall not come [3] thee.
Choices: side | ten | nigh | left | five | near
Key: side -> ten -> nigh
The numbered words restore the exact KJV wording of Psalms 91:7.
## fallback.familiar26.romans-12-2
Hard / Complete verse / Romans 12:2
And be not [1] to this world: but be ye [2] by the [3] of your [4], that ye may prove what is that good, and acceptable, and perfect, will of God.
Choices: conformed | transformed | renewing | mind | fashioned | restoring | heart
Key: conformed -> transformed -> renewing -> mind
The numbered words restore the exact KJV wording of Romans 12:2.
## jacob.expansion26.abraham-age
Hard / Multiple choice / Genesis 25:7
How old was Abraham when he died?
Choices: 175 | 165 | 180 | 185
Key: 175
Genesis 25:7 gives the answer: 175.
## jacob.expansion26.abraham-buriers
Hard / Multiple choice / Genesis 25:9
Which two sons buried Abraham?
Choices: Isaac and Ishmael | Isaac and Midian | Ishmael and Jokshan | Midian and Shuah
Key: Isaac and Ishmael
Genesis 25:9 gives the answer: Isaac and Ishmael.
## jacob.expansion26.allon-bachuth
Very Hard / Multiple choice / Genesis 35:8
What was the oak beneath Bethel called after Deborah was buried there?
Choices: Allon-bachuth | El-elohe-Israel | Jegar-sahadutha | Beer-lahai-roi
Key: Allon-bachuth
Genesis 35:8 gives the answer: Allon-bachuth.
## jacob.expansion26.altar-name
Very Hard / Multiple choice / Genesis 33:20
What did Jacob call the altar he erected near Shechem?
Choices: El-elohe-Israel | El-beth-el | Jehovah-jireh | Jehovah-nissi
Key: El-elohe-Israel
Genesis 33:20 gives the answer: El-elohe-Israel.
## jacob.expansion26.asher-happy
Hard / Multiple choice / Genesis 30:12-13
Which son did Leah name after saying the daughters would call her blessed?
Choices: Asher | Gad | Issachar | Zebulun
Key: Asher
Genesis 30:12-13 gives the answer: Asher.
## jacob.expansion26.bashemath-father
Very Hard / Multiple choice / Genesis 26:34
Who was Bashemath's father in the account of Esau's marriages in Genesis 26?
Choices: Elon | Beeri | Laban | Hamor
Key: Elon
Genesis 26:34 gives the answer: Elon.
## jacob.expansion26.beersheba-altar
Hard / Multiple choice / Genesis 26:23-25
Where did Isaac build an altar after leaving the region of Rehoboth?
Choices: Beer-sheba | Bethel | Shechem | Dan
Key: Beer-sheba
Genesis 26:23-25 gives the answer: Beer-sheba.
## jacob.expansion26.beersheba-departure
Hard / Multiple choice / Genesis 28:10
From which place did Jacob depart on his journey toward Haran?
Choices: Beer-sheba | Shechem | Gerar | Dan
Key: Beer-sheba
Genesis 28:10 gives the answer: Beer-sheba.
## jacob.expansion26.ben-oni
Hard / Multiple choice / Genesis 35:18
What name did Rachel give her last son before Jacob called him Benjamin?
Choices: Ben-oni | Ben-ammi | Ben-hadad | Ben-hail
Key: Ben-oni
Genesis 35:18 gives the answer: Ben-oni.
## jacob.expansion26.bethuel
Hard / Multiple choice / Genesis 25:20
Who was Rebekah's father?
Choices: Bethuel | Nahor | Haran | Terah
Key: Bethuel
Genesis 25:20 gives the answer: Bethuel.
## jacob.expansion26.blessing-demand
Medium / Multiple choice / Genesis 32:26
What did Jacob insist on receiving before releasing the man he wrestled?
Choices: A blessing | A new flock | A weapon | A payment
Key: A blessing
Genesis 32:26 gives the answer: A blessing.
## jacob.expansion26.bread-raiment
Hard / Multiple choice / Genesis 28:20
Which two necessities did Jacob mention in his vow after the dream?
Choices: Bread and raiment | Silver and gold | Land and cattle | Water and weapons
Key: Bread and raiment
Genesis 28:20 gives the answer: Bread and raiment.
## jacob.expansion26.canaan-wife
Medium / Multiple choice / Genesis 28:1-2
From which people did Isaac forbid Jacob to take a wife?
Choices: The daughters of Canaan | The daughters of Laban | The household of Bethuel | His mother's relatives
Key: The daughters of Canaan
Genesis 28:1-2 gives the answer: The daughters of Canaan.
## jacob.expansion26.covenant-boundary
Hard / Multiple choice / Genesis 31:52
What were Jacob and Laban not to cross for the purpose of harming one another?
Choices: The heap and pillar | The river and bridge | The wall and gate | The field and well
Key: The heap and pillar
Genesis 31:52 gives the answer: The heap and pillar.
## jacob.expansion26.daughters-fear
Hard / Multiple choice / Genesis 31:31
What did Jacob fear Laban would take by force if told of the departure?
Choices: His daughters | His camels | His sheep | His servants
Key: His daughters
Genesis 31:31 gives the answer: His daughters.
## jacob.expansion26.deborah-nurse
Very Hard / Multiple choice / Genesis 35:8
Whose nurse was Deborah, who was buried beneath Bethel?
Choices: Rebekah's | Rachel's | Leah's | Sarah's
Key: Rebekah's
Genesis 35:8 gives the answer: Rebekah's.
## jacob.expansion26.dinah-mother
Medium / Multiple choice / Genesis 30:21
Who was Dinah's mother?
Choices: Leah | Rachel | Bilhah | Zilpah
Key: Leah
Genesis 30:21 gives the answer: Leah.
## jacob.expansion26.drove-spaces
Hard / Multiple choice / Genesis 32:16
How did Jacob tell his servants to arrange the animal droves sent to Esau?
Choices: Leave spaces between the droves | Combine them into one herd | Keep them beside his tent | Send them only after his family
Key: Leave spaces between the droves
Genesis 32:16 gives the answer: Leave spaces between the droves.
## jacob.expansion26.dust-promise
Hard / Multiple choice / Genesis 28:14
To what did God compare Jacob's descendants in the promise given during his dream?
Choices: The dust of the earth | The leaves of the trees | The drops of rain | The birds of the air
Key: The dust of the earth
Genesis 28:14 gives the answer: The dust of the earth.
## jacob.expansion26.east-gifts
Hard / Multiple choice / Genesis 25:6
In which direction did Abraham send the sons of his concubines away from Isaac?
Choices: Eastward | Westward | Northward | Southward
Key: Eastward
Genesis 25:6 gives the answer: Eastward.
## jacob.expansion26.edar
Very Hard / Multiple choice / Genesis 35:21
Beyond which tower did Israel pitch his tent after Rachel's burial?
Choices: Edar | Penuel | Shechem | Jezreel
Key: Edar
Genesis 35:21 gives the answer: Edar.
## jacob.expansion26.elder-custom
Hard / Multiple choice / Genesis 29:26
What local custom did Laban cite to explain giving Leah to Jacob first?
Choices: The elder married before the younger | A bride served seven years first | The younger chose her sister's husband | The father married off both daughters together
Key: The elder married before the younger
Genesis 29:26 gives the answer: The elder married before the younger.
## jacob.expansion26.elder-younger
Medium / Multiple choice / Genesis 25:23
What did God tell Rebekah about the relationship between the elder and younger sons?
Choices: The elder would serve the younger | The younger would serve the elder | Neither would have descendants | Both would rule the same nation
Key: The elder would serve the younger
Genesis 25:23 gives the answer: The elder would serve the younger.
## jacob.expansion26.eleven-sons
Hard / Multiple choice / Genesis 32:22
How many sons did Jacob take across the ford Jabbok before wrestling?
Choices: Eleven | Ten | Twelve | Thirteen
Key: Eleven
Genesis 32:22 gives the answer: Eleven.
## jacob.expansion26.esau-clothes
Medium / Multiple choice / Genesis 27:15
Whose clothing did Rebekah put on Jacob before he approached Isaac?
Choices: Esau's | Isaac's | Laban's | Ishmael's
Key: Esau's
Genesis 27:15 gives the answer: Esau's.
## jacob.expansion26.esau-marriage-age
Hard / Multiple choice / Genesis 26:34
How old was Esau when he married Judith and Bashemath?
Choices: Forty | Thirty | Fifty | Sixty
Key: Forty
Genesis 26:34 gives the answer: Forty.
## jacob.expansion26.esau-return
Hard / Multiple choice / Genesis 27:30
When did Esau return from hunting in relation to Jacob's departure from Isaac?
Choices: Just after Jacob left | Before Jacob entered | While Jacob was eating | Three days after Jacob left
Key: Just after Jacob left
Genesis 27:30 gives the answer: Just after Jacob left.
## jacob.expansion26.esau-seir
Hard / Multiple choice / Genesis 32:3
To which land did Jacob send messengers ahead to Esau?
Choices: Seir | Goshen | Shinar | Moab
Key: Seir
Genesis 32:3 gives the answer: Seir.
## jacob.expansion26.esau-sword
Hard / Multiple choice / Genesis 27:40
By what did Isaac tell Esau he would live?
Choices: His sword | His flocks | His fields | His trade
Key: His sword
Genesis 27:40 gives the answer: His sword.
## jacob.expansion26.family-camels
Hard / Multiple choice / Genesis 31:17
On which animals did Jacob place his wives and sons when leaving Laban?
Choices: Camels | Asses | Horses | Mules
Key: Camels
Genesis 31:17 gives the answer: Camels.
## jacob.expansion26.fear-isaac
Very Hard / Multiple choice / Genesis 31:53
By whose fear did Jacob swear when making his covenant with Laban?
Choices: His father Isaac's | His grandfather Abraham's | His uncle Laban's | His brother Esau's
Key: His father Isaac's
Genesis 31:53 gives the answer: His father Isaac's.
## jacob.expansion26.field-scent
Hard / Multiple choice / Genesis 27:27
To what did Isaac compare the smell of the clothing Jacob wore?
Choices: A field blessed by the LORD | A garden after rain | A cedar forest | An olive grove
Key: A field blessed by the LORD
Genesis 27:27 gives the answer: A field blessed by the LORD.
## jacob.expansion26.gad-troop
Hard / Multiple choice / Genesis 30:10-11
Which son did Leah name after saying that a troop had come?
Choices: Gad | Asher | Dan | Naphtali
Key: Gad
Genesis 30:10-11 gives the answer: Gad.
## jacob.expansion26.gilead-meeting
Hard / Multiple choice / Genesis 31:23-25
Where did Laban overtake Jacob after pursuing him?
Choices: Mount Gilead | Mount Seir | Mount Moriah | Mount Carmel
Key: Mount Gilead
Genesis 31:23-25 gives the answer: Mount Gilead.
## jacob.expansion26.hamor-purchase
Very Hard / Multiple choice / Genesis 33:19
From whose children did Jacob buy the field near Shechem?
Choices: Hamor's | Laban's | Abimelech's | Ephron's
Key: Hamor's
Genesis 33:19 gives the answer: Hamor's.
## jacob.expansion26.heel
Medium / Multiple choice / Genesis 25:26
What part of Esau did Jacob hold at birth?
Choices: His heel | His hand | His arm | His shoulder
Key: His heel
Genesis 25:26 gives the answer: His heel.
## jacob.expansion26.isaac-death-age
Hard / Multiple choice / Genesis 35:28
How old was Isaac when he died?
Choices: 180 | 175 | 170 | 185
Key: 180
Genesis 35:28 gives the answer: 180.
## jacob.expansion26.isaac-feast
Hard / Multiple choice / Genesis 26:30
What did Isaac provide for Abimelech and his companions before they exchanged oaths?
Choices: A feast | A flock of goats | A chest of silver | A new tent
Key: A feast
Genesis 26:30 gives the answer: A feast.
## jacob.expansion26.isaac-sister
Medium / Multiple choice / Genesis 26:7
What relationship did Isaac claim Rebekah had to him in Gerar?
Choices: She was his sister | She was his cousin | She was his niece | She was his servant
Key: She was his sister
Genesis 26:7 gives the answer: She was his sister.
## jacob.expansion26.isaac-trembled
Hard / Multiple choice / Genesis 27:33
How did Isaac react when he realized someone else had received Esau's blessing?
Choices: He trembled exceedingly | He laughed aloud | He fell asleep | He left the tent
Key: He trembled exceedingly
Genesis 27:33 gives the answer: He trembled exceedingly.
## jacob.expansion26.isaac-twins-age
Hard / Multiple choice / Genesis 25:26
How old was Isaac when Jacob and Esau were born?
Choices: Sixty | Forty | Fifty | Seventy
Key: Sixty
Genesis 25:26 gives the answer: Sixty.
## jacob.expansion26.isaac-wine
Hard / Multiple choice / Genesis 27:25
What drink did Jacob bring Isaac with the meal before the blessing?
Choices: Wine | Milk | Water | Vinegar
Key: Wine
Genesis 27:25 gives the answer: Wine.
## jacob.expansion26.issachar-hire
Hard / Multiple choice / Genesis 30:18
Which son did Leah name after saying God had given her hire?
Choices: Issachar | Zebulun | Simeon | Levi
Key: Issachar
Genesis 30:18 gives the answer: Issachar.
## jacob.expansion26.jacob-curse
Hard / Multiple choice / Genesis 27:12
What did Jacob fear receiving if Isaac discovered his deception?
Choices: A curse | A prison sentence | A fine | A burden of forced labor
Key: A curse
Genesis 27:12 gives the answer: A curse.
## jacob.expansion26.jacob-tents
Medium / Multiple choice / Genesis 25:27
Where does Genesis describe Jacob dwelling as he grew up?
Choices: In tents | In caves | In a palace | In a walled city
Key: In tents
Genesis 25:27 gives the answer: In tents.
## jacob.expansion26.joseph-departure
Hard / Multiple choice / Genesis 30:25
After whose birth did Jacob first ask Laban to let him return to his own country?
Choices: Joseph's | Dan's | Judah's | Benjamin's
Key: Joseph's
Genesis 30:25 gives the answer: Joseph's.
## jacob.expansion26.judith-father
Very Hard / Multiple choice / Genesis 26:34
Who was Judith's father when Esau married her?
Choices: Beeri | Elon | Bethuel | Nahor
Key: Beeri
Genesis 26:34 gives the answer: Beeri.
## jacob.expansion26.keturah
Hard / Multiple choice / Genesis 25:1
Which wife of Abraham is named at the beginning of Genesis 25?
Choices: Keturah | Milcah | Reumah | Timna
Key: Keturah
Genesis 25:1 gives the answer: Keturah.
## jacob.expansion26.keturah-mid-son
Very Hard / Multiple choice / Genesis 25:2
Which of these was a son of Abraham and Keturah?
Choices: Midian | Moab | Ammon | Edom
Key: Midian
Genesis 25:2 gives the answer: Midian.
## jacob.expansion26.laban-dream
Medium / Multiple choice / Genesis 31:24
How did God warn Laban not to speak to Jacob either good or bad?
Choices: In a dream by night | Through a priest | In a letter | Through an earthquake
Key: In a dream by night
Genesis 31:24 gives the answer: In a dream by night.
## jacob.expansion26.laban-shearing
Hard / Multiple choice / Genesis 31:19
What was Laban doing when Jacob's household secretly departed?
Choices: Shearing his sheep | Harvesting wheat | Digging a well | Trading in the city
Key: Shearing his sheep
Genesis 31:19 gives the answer: Shearing his sheep.
## jacob.expansion26.leah-elder
Medium / Multiple choice / Genesis 29:16
Which of Laban's two daughters was older?
Choices: Leah | Rachel | Bilhah | Zilpah
Key: Leah
Genesis 29:16 gives the answer: Leah.
## jacob.expansion26.leah-week
Hard / Multiple choice / Genesis 29:27-28
What period did Jacob complete for Leah before Laban gave him Rachel?
Choices: A week | A month | Forty days | A year
Key: A week
Genesis 29:27-28 gives the answer: A week.
## jacob.expansion26.lentiles
Hard / Multiple choice / Genesis 25:34
What ingredient is named in the pottage Jacob gave Esau?
Choices: Lentiles | Barley | Wheat | Millet
Key: Lentiles
Genesis 25:34 gives the answer: Lentiles.
## jacob.expansion26.mandrake-season
Hard / Multiple choice / Genesis 30:14
During which harvest did Reuben find mandrakes?
Choices: Wheat | Barley | Grape | Olive
Key: Wheat
Genesis 30:14 gives the answer: Wheat.
## jacob.expansion26.milch-camels
Very Hard / Multiple choice / Genesis 32:15
How many milk-giving camels, with their young, were included in Jacob's gift to Esau?
Choices: Thirty | Twenty | Forty | Fifty
Key: Thirty
Genesis 32:15 gives the answer: Thirty.
## jacob.expansion26.mizpah
Very Hard / Multiple choice / Genesis 31:49
Which name accompanied the request that the LORD watch between Jacob and Laban when apart?
Choices: Mizpah | Mahanaim | Peniel | Succoth
Key: Mizpah
Genesis 31:49 gives the answer: Mizpah.
## jacob.expansion26.month-laban
Hard / Multiple choice / Genesis 29:14
How long had Jacob stayed with Laban before they discussed his wages?
Choices: A month | A week | Three months | A year
Key: A month
Genesis 29:14 gives the answer: A month.
## jacob.expansion26.mourning-plan
Hard / Multiple choice / Genesis 27:41
When did Esau plan to kill Jacob after losing the blessing?
Choices: After the mourning for his father | At the next new moon | Before the next harvest | During the wedding feast
Key: After the mourning for his father
Genesis 27:41 gives the answer: After the mourning for his father.
## jacob.expansion26.naphtali
Hard / Multiple choice / Genesis 30:7-8
What name did Rachel give Bilhah's second son?
Choices: Naphtali | Dan | Gad | Asher
Key: Naphtali
Genesis 30:7-8 gives the answer: Naphtali.
## jacob.expansion26.nebajoth
Very Hard / Multiple choice / Genesis 25:13
Who was Ishmael's firstborn son?
Choices: Nebajoth | Kedar | Adbeel | Mibsam
Key: Nebajoth
Genesis 25:13 gives the answer: Nebajoth.
## jacob.expansion26.night-frost
Hard / Multiple choice / Genesis 31:40
What did Jacob say consumed him at night while tending Laban's flocks?
Choices: Frost | Drought | Hunger | Smoke
Key: Frost
Genesis 31:40 gives the answer: Frost.
## jacob.expansion26.oak-idols
Hard / Multiple choice / Genesis 35:4
Under what kind of tree did Jacob hide the household's strange gods and earrings?
Choices: An oak | A palm | A cedar | A fig tree
Key: An oak
Genesis 35:4 gives the answer: An oak.
## jacob.expansion26.pillar-oil
Medium / Multiple choice / Genesis 28:18
What did Jacob pour on the stone he set up after his dream?
Choices: Oil | Wine | Water | Milk
Key: Oil
Genesis 28:18 gives the answer: Oil.
## jacob.expansion26.quiver-bow
Hard / Multiple choice / Genesis 27:3
Which hunting equipment did Isaac tell Esau to take before receiving his blessing?
Choices: His quiver and bow | His spear and shield | His sling and stones | His sword and buckler
Key: His quiver and bow
Genesis 27:3 gives the answer: His quiver and bow.
## jacob.expansion26.rachel-bilhah
Hard / Multiple choice / Genesis 29:29
Whom did Laban give Rachel as her maid?
Choices: Bilhah | Zilpah | Deborah | Hagar
Key: Bilhah
Genesis 29:29 gives the answer: Bilhah.
## jacob.expansion26.rachel-burial
Hard / Multiple choice / Genesis 35:19
On the way to which place was Rachel buried?
Choices: Ephrath, which is Bethlehem | Luz, which is Bethel | Kirjath-arba, which is Hebron | Bela, which is Zoar
Key: Ephrath, which is Bethlehem
Genesis 35:19 gives the answer: Ephrath, which is Bethlehem.
## jacob.expansion26.rachel-last
Hard / Multiple choice / Genesis 33:2
Whom did Jacob place last in the family procession approaching Esau?
Choices: Rachel and Joseph | Leah and her children | The handmaids and their children | Laban and his sons
Key: Rachel and Joseph
Genesis 33:2 gives the answer: Rachel and Joseph.
## jacob.expansion26.rebekah-curse
Hard / Multiple choice / Genesis 27:13
Who offered to bear the curse Jacob feared from deceiving Isaac?
Choices: Rebekah | Laban | Esau | Bethuel
Key: Rebekah
Genesis 27:13 gives the answer: Rebekah.
## jacob.expansion26.rebekah-favorite
Medium / Multiple choice / Genesis 25:28
Which son did Rebekah love, while Isaac favored Esau?
Choices: Jacob | Joseph | Benjamin | Judah
Key: Jacob
Genesis 25:28 gives the answer: Jacob.
## jacob.expansion26.rods-troughs
Hard / Multiple choice / Genesis 30:38
Where did Jacob set his peeled rods before the flocks?
Choices: In the watering troughs | At the city gate | On the threshing floor | Inside the sleeping tents
Key: In the watering troughs
Genesis 30:38 gives the answer: In the watering troughs.
## jacob.expansion26.seven-pursuit
Hard / Multiple choice / Genesis 31:23
How many days' journey did Laban pursue Jacob before overtaking him?
Choices: Seven | Three | Five | Ten
Key: Seven
Genesis 31:23 gives the answer: Seven.
## jacob.expansion26.shebah-well
Very Hard / Multiple choice / Genesis 26:33
What did Isaac call the well reported by his servants after his covenant with Abimelech?
Choices: Shebah | Esek | Sitnah | Rehoboth
Key: Shebah
Genesis 26:33 gives the answer: Shebah.
## jacob.expansion26.shepherds-haran
Hard / Multiple choice / Genesis 29:4
From which place did the shepherds at the well say they came?
Choices: Haran | Gerar | Hebron | Shechem
Key: Haran
Genesis 29:4 gives the answer: Haran.
## jacob.expansion26.simeon-heard
Hard / Multiple choice / Genesis 29:33
Which son did Leah name after saying the LORD had heard that she was hated?
Choices: Simeon | Reuben | Issachar | Zebulun
Key: Simeon
Genesis 29:33 gives the answer: Simeon.
## jacob.expansion26.sitnah
Very Hard / Multiple choice / Genesis 26:21
What did Isaac call the second well over which the herdsmen disputed?
Choices: Sitnah | Shebah | Beer-lahai-roi | En-hakkore
Key: Sitnah
Genesis 26:21 gives the answer: Sitnah.
## jacob.expansion26.slow-travel
Hard / Multiple choice / Genesis 33:13
Why did Jacob propose traveling slowly after meeting Esau?
Choices: The children and nursing animals were vulnerable | His servants had lost the road | His camels carried too much silver | The river was flooding
Key: The children and nursing animals were vulnerable
Genesis 33:13 gives the answer: The children and nursing animals were vulnerable.
## jacob.expansion26.staff-jordan
Hard / Multiple choice / Genesis 32:10
What did Jacob say he had with him when he originally crossed the Jordan?
Choices: His staff | His sword | His bow | His harp
Key: His staff
Genesis 32:10 gives the answer: His staff.
## jacob.expansion26.stopped-wells
Hard / Multiple choice / Genesis 26:15
What did the Philistines use to fill Abraham's wells?
Choices: Earth | Timber | Thorns | Salt
Key: Earth
Genesis 26:15 gives the answer: Earth.
## jacob.expansion26.ten-wages
Hard / Multiple choice / Genesis 31:7
How many times did Jacob say Laban had changed his wages?
Choices: Ten | Seven | Twelve | Fourteen
Key: Ten
Genesis 31:7 gives the answer: Ten.
## jacob.expansion26.thigh-injury
Medium / Multiple choice / Genesis 32:25
What part of Jacob's body was put out of joint during the wrestling?
Choices: His thigh | His shoulder | His wrist | His ankle
Key: His thigh
Genesis 32:25 gives the answer: His thigh.
## jacob.expansion26.third-day-news
Hard / Multiple choice / Genesis 31:22
On which day was Laban told that Jacob had fled?
Choices: The third day | The first day | The fifth day | The seventh day
Key: The third day
Genesis 31:22 gives the answer: The third day.
## jacob.expansion26.three-day-gap
Hard / Multiple choice / Genesis 30:36
How far apart did Laban place the separated flocks and Jacob?
Choices: Three days' journey | One day's journey | Five days' journey | Seven days' journey
Key: Three days' journey
Genesis 30:36 gives the answer: Three days' journey.
## jacob.expansion26.three-flocks
Hard / Multiple choice / Genesis 29:2
How many flocks were lying near the well when Jacob arrived before meeting Rachel?
Choices: Three | Two | Four | Five
Key: Three
Genesis 29:2 gives the answer: Three.
## jacob.expansion26.torn-loss
Hard / Multiple choice / Genesis 31:39
Who bore the loss when beasts tore animals from Laban's flock under Jacob's care?
Choices: Jacob | Laban | Laban's sons | The other shepherds
Key: Jacob
Genesis 31:39 gives the answer: Jacob.
## jacob.expansion26.two-kids
Hard / Multiple choice / Genesis 27:9
How many young goats did Rebekah ask Jacob to bring for Isaac's meal?
Choices: Two | One | Three | Four
Key: Two
Genesis 27:9 gives the answer: Two.
## jacob.expansion26.valley-gerar
Hard / Multiple choice / Genesis 26:17
In which valley did Isaac pitch his tent after Abimelech sent him away?
Choices: Gerar | Siddim | Shaveh | Eshcol
Key: Gerar
Genesis 26:17 gives the answer: Gerar.
## jacob.expansion26.well-names
Hard / Multiple choice / Genesis 26:18
How did Isaac name the wells he reopened?
Choices: He used his father's names for them | He named them after his sons | He named them after the Philistines | He named them after the seasons
Key: He used his father's names for them
Genesis 26:18 gives the answer: He used his father's names for them.
## jacob.expansion26.window
Hard / Multiple choice / Genesis 26:8
From where did Abimelech observe Isaac with Rebekah?
Choices: A window | A city gate | A watchtower | A garden
Key: A window
Genesis 26:8 gives the answer: A window.
## jacob.expansion26.wives-field
Hard / Multiple choice / Genesis 31:4
Where did Jacob summon Rachel and Leah to discuss returning home?
Choices: To the field with his flock | To Laban's house | To the city gate | To the river crossing
Key: To the field with his flock
Genesis 31:4 gives the answer: To the field with his flock.
## jacob.expansion26.zebulun-sixth
Hard / Multiple choice / Genesis 30:20
Who was the sixth son Leah bore Jacob?
Choices: Zebulun | Issachar | Judah | Simeon
Key: Zebulun
Genesis 30:20 gives the answer: Zebulun.