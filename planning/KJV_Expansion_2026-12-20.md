# KJV expansion · December 20, 2026

The approved edition has 951 cards in 10 banks. The previous [editorial review](KJV_Trivia_Review.html) is an archived comparison of the 375 revisions. See the [mandatory KJV standard](KJV_Trivia_Standard.md) for future work.

The 68 additions comprise 32 Very Hard multiple-choice questions, 16 Very Hard verse completions and 12 Hard multiple-choice questions for Genesis, plus 8 Very Hard multiple-choice questions for the Bible-wide item bank. Genesis includes direct references to creation, Eden and Adam's family elsewhere in Scripture. All 16 new excerpts were reconstructed from the keyed choices and checked against the local text, standardizing apostrophes and spacing before punctuation.

Source file in the local authoring workspace is work/question-library/KJV-f627b3c2.json, copied from the existing IW-reviewed-kjv.json cache. SHA-256 is `f627b3c24a617013a4514ab24b6dd1bb305b09af237994c018f74cb9c7e71f41`.

## Coverage after publication

| Bank | Format | Easy | Medium | Hard | Very Hard |
|---|---|---:|---:|---:|---:|
| Abraham Questions | Multiple choice | 13 | 17 | 18 | 8 |
| Bible-wide Fallback Questions | Multiple choice | 27 | 49 | 56 | 50 |
| Bible-wide Fallback Questions | True or false | 4 | 4 | 6 | 6 |
| Bible-wide Fallback Questions | Complete verse | 10 | 23 | 21 | 12 |
| Bible-wide Item Questions | Multiple choice | 18 | 16 | 12 | 12 |
| Crossing Reserve Questions | Multiple choice | 7 | 14 | 18 | 9 |
| Genesis Prototype Questions | Multiple choice | 24 | 40 | 65 | 51 |
| Genesis Prototype Questions | True or false | 1 | 2 | 0 | 1 |
| Genesis Prototype Questions | Complete verse | 1 | 1 | 2 | 16 |
| Jacob Questions | Multiple choice | 12 | 13 | 20 | 15 |
| Joseph Questions | Multiple choice | 7 | 9 | 11 | 5 |
| Moses Questions | Multiple choice | 6 | 7 | 15 | 20 |
| Moses Questions | True or false | 2 | 5 | 4 | 1 |
| Moses Questions | Complete verse | 0 | 1 | 2 | 3 |
| Noah Questions | Multiple choice | 16 | 33 | 40 | 13 |
| Wilderness Questions | Multiple choice | 10 | 22 | 23 | 19 |
| Wilderness Questions | True or false | 0 | 1 | 8 | 5 |
| Wilderness Questions | Complete verse | 0 | 0 | 5 | 3 |

## Verification

Unity reloaded all 951 cards and matched the SQL release. All 95 verse completions passed the KJV word check. The Genesis and Noah reserve tests passed, including the 50-card Genesis Very Hard multiple-choice minimum. Isolated history tests covered reloads, board transitions, explicit restarts, separate characters and save deletion. The Windows campaign test ZIP passed integrity checks.

## Next additions

- Give Genesis more headroom above the required 50 Very Hard multiple-choice cards. Prefer an unused fact over another question asking for an age. Verse completions are eligible for regular combat but do not count toward this specific minimum.
- Expand Joseph and Abraham Very Hard questions, where local pools remain small. Verify new subjects against previous chapters and the Bible-wide fallback.
- Review the possible overlaps in the earlier report before merging any concept identities. Re-run the coverage and history checks after grouping.

## New cards

Expand a question to see its key, alternatives and evidence.

<details><summary>After the birth of Enos, how many more years did Seth live?</summary>

**Very Hard · Genesis 5:6-8 · 807**

Options · 800 / 815 / 807 / 840

Seth lived 807 more years after the birth of Enos.

> And Seth lived an hundred and five years, and begat Enos: And Seth lived after he begat Enos eight hundred and seven years, and begat sons and daughters: And all the days of Seth were nine hundred and twelve years: and he died.

`eden.kjv.seth-years`

</details>

<details><summary>How old was Enos when Cainan was born?</summary>

**Very Hard · Genesis 5:9-11 · 90**

Options · 105 / 90 / 65 / 70

Enos was ninety when he begat Cainan.

> And Enos lived ninety years, and begat Cainan: And Enos lived after he begat Cainan eight hundred and fifteen years, and begat sons and daughters: And all the days of Enos were nine hundred and five years: and he died.

`eden.kjv.enos-age`

</details>

<details><summary>How many years did Cainan live altogether?</summary>

**Very Hard · Genesis 5:12-14 · 910**

Options · 912 / 910 / 895 / 905

Cainan lived seventy years before Mahalaleel was born and 840 years afterward.

> And Cainan lived seventy years, and begat Mahalaleel: And Cainan lived after he begat Mahalaleel eight hundred and forty years, and begat sons and daughters: And all the days of Cainan were nine hundred and ten years: and he died.

`eden.kjv.cainan-life`

</details>

<details><summary>Whom did Mahalaleel beget at the age of sixty-five?</summary>

**Very Hard · Genesis 5:15-17 · Jared**

Options · Cainan / Enos / Enoch / Jared

Mahalaleel begat Jared at sixty-five and lived another 830 years.

> And Mahalaleel lived sixty and five years, and begat Jared: And Mahalaleel lived after he begat Jared eight hundred and thirty years, and begat sons and daughters: And all the days of Mahalaleel were eight hundred ninety and five years: and he died.

`eden.kjv.mahalaleel-son`

</details>

<details><summary>At what age did Jared become the father of Enoch?</summary>

**Very Hard · Genesis 5:18-20 · 162**

Options · 182 / 130 / 162 / 187

Genesis gives Jared&#x27;s age as a hundred and sixty-two when he begat Enoch.

> And Jared lived an hundred sixty and two years, and he begat Enoch: And Jared lived after he begat Enoch eight hundred years, and begat sons and daughters: And all the days of Jared were nine hundred sixty and two years: and he died.

`eden.kjv.jared-age`

</details>

<details><summary>How long did Enoch walk with God after Methuselah was born?</summary>

**Very Hard · Genesis 5:21-24 · 300 years**

Options · 300 years / 400 years / 365 years / 350 years

Enoch walked with God for three hundred years after the birth of Methuselah.

> And Enoch lived sixty and five years, and begat Methuselah: And Enoch walked with God after he begat Methuselah three hundred years, and begat sons and daughters: And all the days of Enoch were three hundred sixty and five years: And Enoch walked with God: and he was not; for God took him.

`eden.kjv.enoch-walk`

</details>

<details><summary>Which patriarch was 187 years old when his son Lamech was born?</summary>

**Very Hard · Genesis 5:25-27 · Methuselah**

Options · Methuselah / Mahalaleel / Enoch / Jared

Methuselah begat Lamech at a hundred and eighty-seven.

> And Methuselah lived an hundred eighty and seven years, and begat Lamech: And Methuselah lived after he begat Lamech seven hundred eighty and two years, and begat sons and daughters: And all the days of Methuselah were nine hundred sixty and nine years: and he died.

`eden.kjv.methuselah-age`

</details>

<details><summary>How long did Lamech live after Noah was born?</summary>

**Very Hard · Genesis 5:28-31 · 595 years**

Options · 782 years / 777 years / 605 years / 595 years

Lamech lived another 595 years and had other sons and daughters.

> And Lamech lived an hundred eighty and two years, and begat a son: And he called his name Noah, saying, This same shall comfort us concerning our work and toil of our hands, because of the ground which the LORD hath cursed. And Lamech lived after he begat Noah five hundred ninety and five years, and begat sons and daughters: And all the days of Lamech were seven hundred seventy and seven years: and he died.

`eden.kjv.lamech-after`

</details>

<details><summary>After the birth of Seth, how many more years did Adam live?</summary>

**Very Hard · Genesis 5:3-5 · 800**

Options · 815 / 800 / 807 / 840

Adam lived eight hundred years after he begat Seth.

> And Adam lived an hundred and thirty years, and begat a son in his own likeness, after his image; and called his name Seth: And the days of Adam after he had begotten Seth were eight hundred years: and he begat sons and daughters: And all the days that Adam lived were nine hundred and thirty years: and he died.

`eden.kjv.adam-after`

</details>

<details><summary>Counting from Adam, what place does Jude give Enoch?</summary>

**Very Hard · Jude 1:14-15 · Seventh**

Options · Ninth / Seventh / Sixth / Eighth

Jude calls Enoch the seventh from Adam when recalling his prophecy.

> And Enoch also, the seventh from Adam, prophesied of these, saying, Behold, the Lord cometh with ten thousands of his saints, To execute judgment upon all, and to convince all that are ungodly among them of all their ungodly deeds which they have ungodly committed, and of all their hard speeches which ungodly sinners have spoken against him.

`eden.kjv.enoch-rank`

</details>

<details><summary>In Luke&#x27;s genealogy, who comes between Jared and Cainan?</summary>

**Very Hard · Luke 3:37-38 · Maleleel**

Options · Seth / Maleleel / Enos / Mathusala

Luke names Jared as the son of Maleleel and Maleleel as the son of Cainan.

> Which was the son of Mathusala, which was the son of Enoch, which was the son of Jared, which was the son of Maleleel, which was the son of Cainan, Which was the son of Enos, which was the son of Seth, which was the son of Adam, which was the son of God.

`eden.kjv.maleleel`

</details>

<details><summary>When the LORD spoke to Job about the sea, what did he call its garment?</summary>

**Very Hard · Job 38:8-11 · The cloud**

Options · The frost / The mist / The darkness / The cloud

God made the cloud the sea&#x27;s garment and thick darkness its swaddlingband.

> Or who shut up the sea with doors, when it brake forth, as if it had issued out of the womb? When I made the cloud the garment thereof, and thick darkness a swaddlingband for it, And brake up for it my decreed place , and set bars and doors, And said, Hitherto shalt thou come, but no further: and here shall thy proud waves be stayed?

`eden.kjv.job-cloud`

</details>

<details><summary>In Job 38, which constellation does the LORD describe as having bands to loose?</summary>

**Very Hard · Job 38:31-33 · Orion**

Options · Mazzaroth / Orion / Arcturus / Pleiades

The question about Orion&#x27;s bands follows the one about binding the sweet influences of Pleiades.

> Canst thou bind the sweet influences of Pleiades, or loose the bands of Orion? Canst thou bring forth Mazzaroth in his season? or canst thou guide Arcturus with his sons? Knowest thou the ordinances of heaven? canst thou set the dominion thereof in the earth?

`eden.kjv.job-bands`

</details>

<details><summary>In Job 38, who is named with his sons in God&#x27;s question about guiding the stars?</summary>

**Very Hard · Job 38:31-33 · Arcturus**

Options · Arcturus / Orion / Pleiades / Mazzaroth

The LORD asked Job whether he could guide Arcturus with his sons.

> Canst thou bind the sweet influences of Pleiades, or loose the bands of Orion? Canst thou bring forth Mazzaroth in his season? or canst thou guide Arcturus with his sons? Knowest thou the ordinances of heaven? canst thou set the dominion thereof in the earth?

`eden.kjv.job-sons`

</details>

<details><summary>When Job mentioned Adam, where did he speak of hiding his iniquity?</summary>

**Very Hard · Job 31:33 · In his bosom**

Options · In his tent / Behind his back / In his bosom / Under his tongue

Job spoke of covering transgressions as Adam by hiding iniquity in his bosom.

> If I covered my transgressions as Adam, by hiding mine iniquity in my bosom:

`eden.kjv.adam-bosom`

</details>

<details><summary>In Psalm 33, where does the LORD lay up the depth?</summary>

**Very Hard · Psalms 33:6-9 · In storehouses**

Options · In the valleys / In the clouds / In fountains / In storehouses

The psalm says the LORD gathers the sea in a heap and lays up the depth in storehouses.

> By the word of the LORD were the heavens made; and all the host of them by the breath of his mouth. He gathereth the waters of the sea together as an heap: he layeth up the depth in storehouses. Let all the earth fear the LORD : let all the inhabitants of the world stand in awe of him. For he spake, and it was done; he commanded, and it stood fast.

`eden.kjv.storehouses`

</details>

<details><summary>Which two mountains rejoice in God&#x27;s name in Psalm 89?</summary>

**Very Hard · Psalms 89:11-12 · Tabor and Hermon**

Options · Tabor and Hermon / Ebal and Gerizim / Sinai and Horeb / Carmel and Zion

Psalm 89 names Tabor and Hermon after speaking of the north and south.

> The heavens are thine, the earth also is thine: as for the world and the fulness thereof, thou hast founded them. The north and the south thou hast created them: Tabor and Hermon shall rejoice in thy name.

`eden.kjv.mountains`

</details>

<details><summary>Where does Psalm 104 say God lays the beams of his chambers?</summary>

**Very Hard · Psalms 104:2-3 · In the waters**

Options · In the clouds / In the waters / On the earth / On the mountains

The psalm places the beams in the waters and calls the clouds his chariot.

> Who coverest thyself with light as with a garment: who stretchest out the heavens like a curtain: Who layeth the beams of his chambers in the waters: who maketh the clouds his chariot: who walketh upon the wings of the wind:

`eden.kjv.beams`

</details>

<details><summary>In Psalm 104, what happens just before the lions gather and lie down in their dens?</summary>

**Very Hard · Psalms 104:20-23 · The sun rises**

Options · Thunder sounds / The moon appears / The sun rises / Darkness falls

The lions return to their dens as the sun rises and man goes out to work.

> Thou makest darkness, and it is night: wherein all the beasts of the forest do creep forth . The young lions roar after their prey, and seek their meat from God. The sun ariseth, they gather themselves together, and lay them down in their dens. Man goeth forth unto his work and to his labour until the evening.

`eden.kjv.lion-dens`

</details>

<details><summary>In Proverbs 3, by what does the LORD break up the depths?</summary>

**Very Hard · Proverbs 3:19-20 · His knowledge**

Options · His wisdom / His counsel / His understanding / His knowledge

The passage distinguishes wisdom in founding the earth, understanding in establishing the heavens and knowledge in breaking up the depths.

> The LORD by wisdom hath founded the earth; by understanding hath he established the heavens. By his knowledge the depths are broken up, and the clouds drop down the dew.

`eden.kjv.depths`

</details>

<details><summary>In Proverbs 8, what did God set upon the face of the depth when he prepared the heavens?</summary>

**Very Hard · Proverbs 8:27-29 · A compass**

Options · A line / A compass / A seal / A balance

The passage describes God setting a compass upon the face of the depth.

> When he prepared the heavens, I was there: when he set a compass upon the face of the depth: When he established the clouds above: when he strengthened the fountains of the deep: When he gave to the sea his decree, that the waters should not pass his commandment: when he appointed the foundations of the earth:

`eden.kjv.compass`

</details>

<details><summary>What measure does Isaiah say the LORD used to mete out heaven?</summary>

**Very Hard · Isaiah 40:12 · A span**

Options · A handbreadth / A cubit / A span / A reed

Isaiah describes heaven measured with the span and the waters in the hollow of God&#x27;s hand.

> Who hath measured the waters in the hollow of his hand, and meted out heaven with the span, and comprehended the dust of the earth in a measure, and weighed the mountains in scales, and the hills in a balance?

`eden.kjv.span`

</details>

<details><summary>In Isaiah&#x27;s description of creation, what did God weigh in a balance?</summary>

**Very Hard · Isaiah 40:12 · The hills**

Options · The hills / The waters / The dust / The mountains

Isaiah places the mountains in scales and the hills in a balance.

> Who hath measured the waters in the hollow of his hand, and meted out heaven with the span, and comprehended the dust of the earth in a measure, and weighed the mountains in scales, and the hills in a balance?

`eden.kjv.balance`

</details>

<details><summary>In Jeremiah 10, by what did God stretch out the heavens?</summary>

**Very Hard · Jeremiah 10:12 · His discretion**

Options · His strength / His power / His wisdom / His discretion

Jeremiah connects the earth with God&#x27;s power, the world with his wisdom and the heavens with his discretion.

> He hath made the earth by his power, he hath established the world by his wisdom, and hath stretched out the heavens by his discretion.

`eden.kjv.discretion`

</details>

<details><summary>What instruments does Ezekiel name after the precious stones in his lamentation for the king of Tyrus?</summary>

**Very Hard · Ezekiel 28:12-13 · Tabrets and pipes**

Options · Trumpets and cornets / Harps and organs / Tabrets and pipes / Psalteries and cymbals

Ezekiel names tabrets and pipes after listing the precious stones of Eden.

> Son of man, take up a lamentation upon the king of Tyrus, and say unto him, Thus saith the Lord GOD ; Thou sealest up the sum, full of wisdom, and perfect in beauty. Thou hast been in Eden the garden of God; every precious stone was thy covering, the sardius, topaz, and the diamond, the beryl, the onyx, and the jasper, the sapphire, the emerald, and the carbuncle, and gold: the workmanship of thy tabrets and of thy pipes was prepared in thee in the day that thou wast created.

`eden.kjv.eden-pipes`

</details>

<details><summary>In Ezekiel 31, which trees does the prophet compare with the branches of the great cedar?</summary>

**Very Hard · Ezekiel 31:3-9 · Chesnut trees**

Options · Olive trees / Fig trees / Chesnut trees / Palm trees

Ezekiel compares the fir trees with the boughs and the chesnut trees with the branches.

> Behold, the Assyrian was a cedar in Lebanon with fair branches, and with a shadowing shroud, and of an high stature; and his top was among the thick boughs. The waters made him great, the deep set him up on high with her rivers running round about his plants, and sent out her little rivers unto all the trees of the field. Therefore his height was exalted above all the trees of the field, and his boughs were multiplied, and his branches became long because of the multitude of waters, when he shot forth. All the fowls of heaven made their nests in his boughs, and under his branches did all the beasts of the field bring forth their young, and under his shadow dwelt all great nations. Thus was he fair in his greatness, in the length of his branches: for his root was by great waters. The cedars in the garden of God could not hide him: the fir trees were not like his boughs, and the chesnut trees were not like his branches; nor any tree in the garden of God was like unto him in his beauty. I have made him fair by the multitude of his branches: so that all the trees of Eden, that were in the garden of God, envied him.

`eden.kjv.eden-trees`

</details>

<details><summary>When Zion&#x27;s wilderness becomes like Eden, what voice does Isaiah say will be heard with thanksgiving?</summary>

**Very Hard · Isaiah 51:3 · The voice of melody**

Options · The voice of waters / The voice of melody / The voice of a watchman / The voice of thunder

Isaiah promises joy, gladness, thanksgiving and the voice of melody.

> For the LORD shall comfort Zion: he will comfort all her waste places; and he will make her wilderness like Eden, and her desert like the garden of the LORD ; joy and gladness shall be found therein, thanksgiving, and the voice of melody.

`eden.kjv.zion-song`

</details>

<details><summary>When the land becomes like Eden in Ezekiel 36, how do passersby describe the ruined cities?</summary>

**Very Hard · Ezekiel 36:34-35 · Fenced and inhabited**

Options · Enlarged and fortified / Filled with flocks / Built of hewn stone / Fenced and inhabited

The people say that the formerly ruined cities are fenced and inhabited.

> And the desolate land shall be tilled, whereas it lay desolate in the sight of all that passed by. And they shall say, This land that was desolate is become like the garden of Eden; and the waste and desolate and ruined cities are become fenced, and are inhabited.

`eden.kjv.eden-cities`

</details>

<details><summary>From Adam to whom does Paul say death reigned in Romans 5?</summary>

**Very Hard · Romans 5:12-14 · Moses**

Options · Abraham / Noah / Moses / David

Paul describes death reigning from Adam to Moses, even before the law.

> Wherefore, as by one man sin entered into the world, and death by sin; and so death passed upon all men, for that all have sinned: (For until the law sin was in the world: but sin is not imputed when there is no law. Nevertheless death reigned from Adam to Moses, even over them that had not sinned after the similitude of Adam’s transgression, who is the figure of him that was to come.

`eden.kjv.adam-reign`

</details>

<details><summary>Recalling Eve&#x27;s deception, what did Paul fear the Corinthians&#x27; minds might be drawn away from?</summary>

**Very Hard · 2 Corinthians 11:3 · The simplicity that is in Christ**

Options · The simplicity that is in Christ / The liberty of the gospel / The hope of the resurrection / The unity of the Spirit

Paul feared their minds might be corrupted from the simplicity that is in Christ.

> But I fear, lest by any means, as the serpent beguiled Eve through his subtilty, so your minds should be corrupted from the simplicity that is in Christ.

`eden.kjv.eve-minds`

</details>

<details><summary>When does Hebrews 4 say God&#x27;s works were finished?</summary>

**Very Hard · Hebrews 4:3-4 · From the foundation of the world**

Options · From the foundation of the world / From the building of the temple / From the giving of the law / From the days of Abraham

Hebrews refers to works finished from the foundation of the world before speaking of the seventh day.

> For we which have believed do enter into rest, as he said, As I have sworn in my wrath, if they shall enter into my rest: although the works were finished from the foundation of the world. For he spake in a certain place of the seventh day on this wise, And God did rest the seventh day from all his works.

`eden.kjv.works-finished`

</details>

<details><summary>According to the twenty-four elders in Revelation, why were all things created?</summary>

**Very Hard · Revelation 4:10-11 · For the Lord&#x27;s pleasure**

Options · For the honour of kings / For the glory of angels / For the service of man / For the Lord&#x27;s pleasure

The elders praise the Lord because all things were created for his pleasure.

> The four and twenty elders fall down before him that sat on the throne, and worship him that liveth for ever and ever, and cast their crowns before the throne, saying, Thou art worthy, O Lord, to receive glory and honour and power: for thou hast created all things, and for thy pleasure they are and were created.

`eden.kjv.created-pleasure`

</details>

<details><summary>When God gathered the waters into seas, what did he call the dry land?</summary>

**Hard · Genesis 1:9-10 · Earth**

Options · Field / Ground / Earth / World

God called the dry land Earth and the gathering of the waters Seas.

> And God said, Let the waters under the heaven be gathered together unto one place, and let the dry land appear: and it was so. And God called the dry land Earth; and the gathering together of the waters called he Seas: and God saw that it was good.

`eden.kjv.dry-land`

</details>

<details><summary>In which direction did the LORD God plant a garden in Eden?</summary>

**Hard · Genesis 2:8 · Eastward**

Options · Southward / Eastward / Westward / Northward

The LORD God planted the garden eastward in Eden and put the man there.

> And the LORD God planted a garden eastward in Eden; and there he put the man whom he had formed.

`eden.kjv.garden-direction`

</details>

<details><summary>What was the first question God asked Adam when he hid among the trees?</summary>

**Hard · Genesis 3:8-11 · Where art thou?**

Options · Who told thee that thou wast naked? / Where art thou? / Why art thou wroth? / What hast thou done?

God first asked Adam where he was. The question about his nakedness came later.

> And they heard the voice of the LORD God walking in the garden in the cool of the day: and Adam and his wife hid themselves from the presence of the LORD God amongst the trees of the garden. And the LORD God called unto Adam, and said unto him, Where art thou? And he said, I heard thy voice in the garden, and I was afraid, because I was naked; and I hid myself. And he said, Who told thee that thou wast naked? Hast thou eaten of the tree, whereof I commanded thee that thou shouldest not eat?

`eden.kjv.garden-question`

</details>

<details><summary>What did Adam and Eve make by sewing leaves together?</summary>

**Hard · Genesis 3:7 · Aprons**

Options · Coats / Girdles / Veils / Aprons

The two sewed fig leaves together and made themselves aprons.

> And the eyes of them both were opened, and they knew that they were naked; and they sewed fig leaves together, and made themselves aprons.

`eden.kjv.aprons`

</details>

<details><summary>What part of the serpent would the woman&#x27;s seed bruise?</summary>

**Hard · Genesis 3:14-15 · His head**

Options · His belly / His head / His heel / His tail

The woman&#x27;s seed would bruise the serpent&#x27;s head, and the serpent would bruise his heel.

> And the LORD God said unto the serpent, Because thou hast done this, thou art cursed above all cattle, and above every beast of the field; upon thy belly shalt thou go, and dust shalt thou eat all the days of thy life: And I will put enmity between thee and the woman, and between thy seed and her seed; it shall bruise thy head, and thou shalt bruise his heel.

`eden.kjv.serpent-head`

</details>

<details><summary>How did God describe the life Cain would lead after killing Abel?</summary>

**Hard · Genesis 4:11-12 · A fugitive and a vagabond**

Options · A fugitive and a vagabond / A stranger and a pilgrim / A shepherd and a keeper / A servant and a bondman

God said Cain would be a fugitive and a vagabond in the earth.

> And now art thou cursed from the earth, which hath opened her mouth to receive thy brother’s blood from thy hand; When thou tillest the ground, it shall not henceforth yield unto thee her strength; a fugitive and a vagabond shalt thou be in the earth.

`eden.kjv.cain-exile`

</details>

<details><summary>How many times would vengeance be taken on anyone who killed Cain?</summary>

**Hard · Genesis 4:13-15 · Sevenfold**

Options · Tenfold / Seventyfold / Sevenfold / Fourfold

When Cain feared for his life, the LORD promised sevenfold vengeance against anyone who killed him.

> And Cain said unto the LORD , My punishment is greater than I can bear. Behold, thou hast driven me out this day from the face of the earth; and from thy face shall I be hid; and I shall be a fugitive and a vagabond in the earth; and it shall come to pass, that every one that findeth me shall slay me. And the LORD said unto him, Therefore whosoever slayeth Cain, vengeance shall be taken on him sevenfold. And the LORD set a mark upon Cain, lest any finding him should kill him.

`eden.kjv.cain-vengeance`

</details>

<details><summary>What sang together when God laid the foundations of the earth, according to Job 38?</summary>

**Hard · Job 38:4-7 · The morning stars**

Options · The trees of the field / The seas / The hills / The morning stars

The morning stars sang together while the sons of God shouted for joy.

> Where wast thou when I laid the foundations of the earth? declare, if thou hast understanding. Who hath laid the measures thereof, if thou knowest? or who hath stretched the line upon it? Whereupon are the foundations thereof fastened? or who laid the corner stone thereof; When the morning stars sang together, and all the sons of God shouted for joy?

`eden.kjv.stars-sing`

</details>

<details><summary>When dust returns to the earth, where does Ecclesiastes say the spirit returns?</summary>

**Hard · Ecclesiastes 12:7 · To God who gave it**

Options · To God who gave it / To the wind / To the dust of the ground / To the waters of the deep

The dust returns to the earth and the spirit returns to God who gave it.

> Then shall the dust return to the earth as it was: and the spirit shall return unto God who gave it.

`eden.kjv.dust-spirit`

</details>

<details><summary>What does Paul call the last Adam in contrast to the first Adam&#x27;s living soul?</summary>

**Hard · 1 Corinthians 15:45 · A quickening spirit**

Options · A ministering spirit / A quickening spirit / A chosen vessel / A faithful witness

Paul contrasts the first Adam, a living soul, with the last Adam, a quickening spirit.

> And so it is written, The first man Adam was made a living soul; the last Adam was made a quickening spirit.

`eden.kjv.adam-spirit`

</details>

<details><summary>In Joel 2, what becomes of the land that looked like Eden before the people advanced?</summary>

**Hard · Joel 2:1-3 · A desolate wilderness**

Options · A fenced garden / A pool of water / A desolate wilderness / A fruitful field

Joel contrasts the garden of Eden before them with a desolate wilderness behind them.

> Blow ye the trumpet in Zion, and sound an alarm in my holy mountain: let all the inhabitants of the land tremble: for the day of the LORD cometh, for it is nigh at hand; A day of darkness and of gloominess, a day of clouds and of thick darkness, as the morning spread upon the mountains: a great people and a strong; there hath not been ever the like, neither shall be any more after it, even to the years of many generations. A fire devoureth before them; and behind them a flame burneth: the land is as the garden of Eden before them, and behind them a desolate wilderness; yea, and nothing shall escape them.

`eden.kjv.eden-joel`

</details>

<details><summary>How often does the tree of life yield its fruit in Revelation?</summary>

**Hard · Revelation 22:1-2 · Every month**

Options · Every year / Every seventh year / Every week / Every month

The tree bears twelve kinds of fruit and yields fruit every month.

> And he shewed me a pure river of water of life, clear as crystal, proceeding out of the throne of God and of the Lamb. In the midst of the street of it, and on either side of the river, was there the tree of life, which bare twelve manner of fruits, and yielded her fruit every month: and the leaves of the tree were for the healing of the nations.

`eden.kjv.fruit-month`

</details>

<details><summary>How many rings of gold did God command Israel to cast for the ark of shittim wood?</summary>

**Very Hard · Exodus 25:10-12 · Four**

Options · Two / Four / Six / Eight

One ring went at each corner, with two on each side of the ark.

> And they shall make an ark of shittim wood: two cubits and a half shall be the length thereof, and a cubit and a half the breadth thereof, and a cubit and a half the height thereof. And thou shalt overlay it with pure gold, within and without shalt thou overlay it, and shalt make upon it a crown of gold round about. And thou shalt cast four rings of gold for it, and put them in the four corners thereof; and two rings shall be in the one side of it, and two rings in the other side of it.

`items.kjv.ark-rings`

</details>

<details><summary>How was the pure gold of the tabernacle candlestick to be worked?</summary>

**Very Hard · Exodus 25:31 · Beaten work**

Options · Woven work / Graven work / Beaten work / Molten work

The candlestick was to be of beaten work, with its branches and ornaments of the same gold.

> And thou shalt make a candlestick of pure gold: of beaten work shall the candlestick be made: his shaft, and his branches, his bowls, his knops, and his flowers, shall be of the same.

`items.kjv.candlestick-work`

</details>

<details><summary>What hung between the pomegranates on the hem of Aaron&#x27;s robe?</summary>

**Very Hard · Exodus 28:31-35 · Bells of gold**

Options · Bells of gold / Chains of gold / Plates of gold / Rings of gold

A golden bell alternated with a pomegranate around the hem.

> And thou shalt make the robe of the ephod all of blue. And there shall be an hole in the top of it, in the midst thereof: it shall have a binding of woven work round about the hole of it, as it were the hole of an habergeon, that it be not rent. And beneath upon the hem of it thou shalt make pomegranates of blue, and of purple, and of scarlet, round about the hem thereof; and bells of gold between them round about: A golden bell and a pomegranate, a golden bell and a pomegranate, upon the hem of the robe round about. And it shall be upon Aaron to minister: and his sound shall be heard when he goeth in unto the holy place before the LORD , and when he cometh out, that he die not.

`items.kjv.robe-bells`

</details>

<details><summary>What colour cloth covered the vessels on the table of shewbread beneath the badgers&#x27; skins?</summary>

**Very Hard · Numbers 4:7-8 · Scarlet**

Options · White / Purple / Blue / Scarlet

A blue cloth went beneath the vessels. The cloth spread over them was scarlet.

> And upon the table of shewbread they shall spread a cloth of blue, and put thereon the dishes, and the spoons, and the bowls, and covers to cover withal: and the continual bread shall be thereon: And they shall spread upon them a cloth of scarlet, and cover the same with a covering of badgers’ skins, and shall put in the staves thereof.

`items.kjv.table-cover`

</details>

<details><summary>How much did the iron head of Goliath&#x27;s spear weigh?</summary>

**Very Hard · 1 Samuel 17:4-7 · 600 shekels**

Options · 600 shekels / 300 shekels / 500 shekels / 800 shekels

The spear&#x27;s head weighed six hundred shekels of iron.

> And there went out a champion out of the camp of the Philistines, named Goliath, of Gath, whose height was six cubits and a span. And he had an helmet of brass upon his head, and he was armed with a coat of mail; and the weight of the coat was five thousand shekels of brass. And he had greaves of brass upon his legs, and a target of brass between his shoulders. And the staff of his spear was like a weaver’s beam; and his spear’s head weighed six hundred shekels of iron: and one bearing a shield went before him.

`items.kjv.spear-weight`

</details>

<details><summary>What material did Hiram use for the pots, shovels and basons in Solomon&#x27;s temple?</summary>

**Very Hard · 1 Kings 7:45 · Bright brass**

Options · Pure gold / Polished iron / Bright brass / Beaten silver

The account lists these vessels together and says they were of bright brass.

> And the pots, and the shovels, and the basons: and all these vessels, which Hiram made to king Solomon for the house of the LORD , were of bright brass.

`items.kjv.hiram-brass`

</details>

<details><summary>Where did Elisha tell his servant to make pottage for the sons of the prophets during a famine?</summary>

**Very Hard · 2 Kings 4:38-40 · Gilgal**

Options · Jericho / Gilgal / Dothan / Bethel

Elisha had returned to Gilgal when he told his servant to set on the great pot.

> And Elisha came again to Gilgal: and there was a dearth in the land; and the sons of the prophets were sitting before him: and he said unto his servant, Set on the great pot, and seethe pottage for the sons of the prophets. And one went out into the field to gather herbs, and found a wild vine, and gathered thereof wild gourds his lap full, and came and shred them into the pot of pottage: for they knew them not. So they poured out for the men to eat. And it came to pass, as they were eating of the pottage, that they cried out, and said, O thou man of God, there is death in the pot. And they could not eat thereof .

`items.kjv.gilgal-pot`

</details>

<details><summary>What did those sailing with Paul throw overboard on the third day of the storm?</summary>

**Very Hard · Acts 27:17-19 · The tackling of the ship**

Options · The four anchors / The ship&#x27;s boat / The wheat / The tackling of the ship

The ship was lightened on the second day. On the third day they cast out the tackling.

> Which when they had taken up, they used helps, undergirding the ship; and, fearing lest they should fall into the quicksands, strake sail, and so were driven. And we being exceedingly tossed with a tempest, the next day they lightened the ship; And the third day we cast out with our own hands the tackling of the ship.

`items.kjv.ship-tackling`

</details>

<details><summary>And God said, Let there be a [1] in the [2] of the waters, and let it [3] the waters from the waters.</summary>

**Very Hard · Genesis 1:6 · firmament / midst / divide**

Options · firmament / place / divide / midst / heaven / gather

And God said, Let there be a firmament in the midst of the waters, and let it divide the waters from the waters.

> And God said, Let there be a firmament in the midst of the waters, and let it divide the waters from the waters.

`eden.kjv.verse-1-6`

</details>

<details><summary>He stretcheth out the [1] over the empty place, and [2] the earth upon nothing. He [3] up the waters in his thick clouds; and the cloud is not [4] under them.</summary>

**Very Hard · Job 26:7-8 · north / hangeth / bindeth / rent**

Options · hangeth / north / spreadeth / bindeth / setteth / east / rent

He stretcheth out the north over the empty place, and hangeth the earth upon nothing. He bindeth up the waters in his thick clouds; and the cloud is not rent under them.

> He stretcheth out the north over the empty place, and hangeth the earth upon nothing. He bindeth up the waters in his thick clouds; and the cloud is not rent under them.

`eden.kjv.verse-job-26-7-8`

</details>

<details><summary>And God said, Let us make man in our image, after our [1]: and let them have [2] over the fish of the [3], and over the fowl of the [4]</summary>

**Very Hard · Genesis 1:26 · likeness / dominion / sea / air**

Options · heaven / likeness / rule / dominion / air / waters / sea

And God said, Let us make man in our image, after our likeness: and let them have dominion over the fish of the sea, and over the fowl of the air

> And God said, Let us make man in our image, after our likeness: and let them have dominion over the fish of the sea, and over the fowl of the air, and over the cattle, and over all the earth, and over every creeping thing that creepeth upon the earth.

`eden.kjv.verse-1-26`

</details>

<details><summary>Who laid the [1] of the earth, that it should not be [2] for ever. Thou [3] it with the deep as with a garment: the waters stood above the [4].</summary>

**Very Hard · Psalms 104:5-6 · foundations / removed / coveredst / mountains**

Options · pillars / removed / coveredst / foundations / hills / shaken / mountains

Who laid the foundations of the earth, that it should not be removed for ever. Thou coveredst it with the deep as with a garment: the waters stood above the mountains.

> Who laid the foundations of the earth, that it should not be removed for ever. Thou coveredst it with the deep as with a garment: the waters stood above the mountains.

`eden.kjv.verse-psalms-104-5-6`

</details>

<details><summary>Thus the [1] and the earth were [2], and all the [3] of them.</summary>

**Very Hard · Genesis 2:1 · heavens / finished / host**

Options · work / heavens / ended / firmament / finished / host

Thus the heavens and the earth were finished, and all the host of them.

> Thus the heavens and the earth were finished, and all the host of them.

`eden.kjv.verse-2-1`

</details>

<details><summary>Mine hand also hath [1] the foundation of the earth, and my right hand hath [2] the heavens: when I [3] unto them, they stand up [4].</summary>

**Very Hard · Isaiah 48:13 · laid / spanned / call / together**

Options · opened / speak / call / made / laid / spanned / together

Mine hand also hath laid the foundation of the earth, and my right hand hath spanned the heavens: when I call unto them, they stand up together.

> Mine hand also hath laid the foundation of the earth, and my right hand hath spanned the heavens: when I call unto them, they stand up together.

`eden.kjv.verse-isaiah-48-13`

</details>

<details><summary>And the LORD God [1] the man, saying, Of every tree of the garden thou [2] [3] eat:</summary>

**Very Hard · Genesis 2:16 · commanded / mayest / freely**

Options · commanded / mayest / freely / called / surely / shalt

And the LORD God commanded the man, saying, Of every tree of the garden thou mayest freely eat:

> And the LORD God commanded the man, saying, Of every tree of the garden thou mayest freely eat:

`eden.kjv.verse-2-16`

</details>

<details><summary>And the LORD God [1] a deep sleep to [2] upon Adam, and he slept: and he took one of his ribs, and closed up the flesh [3] [4];</summary>

**Very Hard · Genesis 2:21 · caused / fall / instead / thereof**

Options · caused / made / come / therein / thereof / fall / instead

And the LORD God caused a deep sleep to fall upon Adam, and he slept: and he took one of his ribs, and closed up the flesh instead thereof;

> And the LORD God caused a deep sleep to fall upon Adam, and he slept: and he took one of his ribs, and closed up the flesh instead thereof;

`eden.kjv.verse-2-21`

</details>

<details><summary>For thou hast made him a little [1] than the angels, and hast [2] him with [3] and [4].</summary>

**Very Hard · Psalms 8:5 · lower / crowned / glory / honour**

Options · crowned / glory / might / clothed / lower / greater / honour

For thou hast made him a little lower than the angels, and hast crowned him with glory and honour.

> For thou hast made him a little lower than the angels, and hast crowned him with glory and honour.

`eden.kjv.verse-psalms-8-5`

</details>

<details><summary>The [1] of God hath made me, and the [2] of the [3] hath given me [4].</summary>

**Very Hard · Job 33:4 · Spirit / breath / Almighty / life**

Options · breath / word / power / Almighty / wisdom / Spirit / life

The Spirit of God hath made me, and the breath of the Almighty hath given me life.

> The Spirit of God hath made me, and the breath of the Almighty hath given me life.

`eden.kjv.verse-job-33-4`

</details>

<details><summary>cursed is the ground for thy [1]; in [2] shalt thou eat of it all the [3] of thy [4];</summary>

**Very Hard · Genesis 3:17 · sake / sorrow / days / life**

Options · life / sorrow / years / sin / labour / sake / days

cursed is the ground for thy sake; in sorrow shalt thou eat of it all the days of thy life;

> And unto Adam he said, Because thou hast hearkened unto the voice of thy wife, and hast eaten of the tree, of which I commanded thee, saying, Thou shalt not eat of it: cursed is the ground for thy sake; in sorrow shalt thou eat of it all the days of thy life;

`eden.kjv.verse-3-17`

</details>

<details><summary>So he drove out the man; and he [1] at the east of the garden of Eden Cherubims, and a [2] sword which [3] every way, to [4] the way of the tree of life.</summary>

**Very Hard · Genesis 3:24 · placed / flaming / turned / keep**

Options · guard / keep / placed / turned / set / moved / flaming

So he drove out the man; and he placed at the east of the garden of Eden Cherubims, and a flaming sword which turned every way, to keep the way of the tree of life.

> So he drove out the man; and he placed at the east of the garden of Eden Cherubims, and a flaming sword which turned every way, to keep the way of the tree of life.

`eden.kjv.verse-3-24`

</details>

<details><summary>And in [1] of time it came to [2], that Cain [3] of the fruit of the ground an [4] unto the LORD.</summary>

**Very Hard · Genesis 4:3 · process / pass / brought / offering**

Options · sacrifice / gave / offering / pass / process / brought / course

And in process of time it came to pass, that Cain brought of the fruit of the ground an offering unto the LORD.

> And in process of time it came to pass, that Cain brought of the fruit of the ground an offering unto the LORD .

`eden.kjv.verse-4-3`

</details>

<details><summary>And he shewed me a [1] river of water of life, clear as [2], [3] out of the [4] of God and of the Lamb.</summary>

**Very Hard · Revelation 22:1 · pure / crystal / proceeding / throne**

Options · clear / pure / crystal / flowing / proceeding / midst / throne

And he shewed me a pure river of water of life, clear as crystal, proceeding out of the throne of God and of the Lamb.

> And he shewed me a pure river of water of life, clear as crystal, proceeding out of the throne of God and of the Lamb.

`eden.kjv.verse-revelation-22-1`

</details>

<details><summary>And now art thou [1] from the earth, which hath [2] her mouth to [3] thy brother&#x27;s blood from thy [4];</summary>

**Very Hard · Genesis 4:11 · cursed / opened / receive / hand**

Options · cursed / opened / take / hand / driven / receive / lifted

And now art thou cursed from the earth, which hath opened her mouth to receive thy brother&#x27;s blood from thy hand;

> And now art thou cursed from the earth, which hath opened her mouth to receive thy brother’s blood from thy hand;

`eden.kjv.verse-4-11`

</details>

<details><summary>And Lamech said unto his wives, Adah and Zillah, Hear my [1]; ye wives of Lamech, hearken unto my [2]: for I have slain a man to my [3], and a young man to my [4].</summary>

**Very Hard · Genesis 4:23 · voice / speech / wounding / hurt**

Options · words / cry / speech / wounding / voice / grief / hurt

And Lamech said unto his wives, Adah and Zillah, Hear my voice; ye wives of Lamech, hearken unto my speech: for I have slain a man to my wounding, and a young man to my hurt.

> And Lamech said unto his wives, Adah and Zillah, Hear my voice; ye wives of Lamech, hearken unto my speech: for I have slain a man to my wounding, and a young man to my hurt.

`eden.kjv.verse-4-23`

</details>
