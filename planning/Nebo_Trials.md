# Mount Nebo | Release 98

> **[Campaign scope](Campaign_Growth_to_Level_15.md).** This review covers the content and rules available at its review date. The seven developed boards reach Mount Nebo. High-level fixtures are staged tests. Later boards are planned and full-campaign usage remains unknown. Preserve unlocks through level 15.

Keep the encounter rules for this release. At 26/54 HP the Future Warrior won 116 of 128 trials targeting the Roaring Lion first and 57 targeting the Accuser first. The Lion dealt a total of 707 and 2,456 damage respectively across those two groups. Entering at full health greatly reduced the effect of target choice. Follow up with human play on the injured Archaeologist, especially after the chase.

## Wins out of 128 per cell

The first three columns of results use the health shown. The last three start at full health. Each heading identifies the first target.

| Hero | Starting HP | Lion | Spirit | Accuser | Full HP, Lion | Full HP, Spirit | Full HP, Accuser |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Future Warrior | 26/54 | 116 | 105 | 57 | 128 | 128 | 127 |
| Bible Scholar | 13/28 | 109 | 100 | 59 | 128 | 128 | 126 |
| Archaeologist | 20/41 | 61 | 60 | 8 | 126 | 122 | 109 |
| Minister | 10/21 | 121 | 117 | 111 | 128 | 127 | 128 |
| Prodigal Son | 21/44 | 99 | 94 | 56 | 127 | 128 | 127 |

## Reproduction and limits

Run `InvisibleWars.Editor.CombatVisualReview.NeboBalance` in Unity. Look for NEBO in the [local log](../work/title/title35.log). Focus 1 is the Lion, 2 the Unclean Spirit and 0 the Accuser. The script uses the last living foe after its first target dies. All 3,840 battles finished.

Each level 10 hero faces the level 11 boss at World Fear 23 with full base Faith, +3 weapon, +4 armor and four points of wear. The reduced starting HP uses the reported Future Warrior health fraction rounded for each class. The 128 matched seeds per condition hold the three-enemy lineup constant. The scripted player attempts Hard attacks at 80% accuracy and Very Hard defenses at 70%, with half the answer time used. It uses a limited skill priority, including Light for the Minister, and no consumables.

These trials compare tactics under controlled conditions. They do not reproduce a particular save, simulate resource use on the journey or predict player win rates.
