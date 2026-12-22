# Church of Beginnings — class flashbacks

Current placement (December 19, 2026): after the general opening prologue, the selected hero's origin explains how they first reached the arch. The existing Eden arrival briefing follows, then the Genesis board begins. All five heroes use this order. Completing Genesis now travels directly to Noah without replaying the origin. Existing saved games and board restarts bypass the opening sequence.

| Hero | Flashback | What the hero carries to the arch | Music |
| --- | --- | --- | --- |
| Future Warrior, Elias Vale | Bread for the Road | Grief for his family, a white-cross shield, and strength to stand again | God of Our Fathers |
| Bible Scholar, Màiri Fraser | The Long Road to Beginnings | Her late husband's register page, her staff, and the knowledge of Genesis she has taught for forty years | Be Thou My Vision |
| Archaeologist, Mateo Quispe | What the Earth Could Not Keep | His survey rod, the memory of Elena, and an eye for tracks at the riverbank | Abide with Me |
| Minister, Jonah Bell | When the Shepherd Must Leave | His rescued congregation and worn green Bible | Where He Leads Me |
| Prodigal Son, Daniel Rios | The One He Came Looking For | Confession, wrapped hands, and courage to ask for help | Just As I Am |

## Approved replacement scripts

- [Minister](../Minister_When_the_Shepherd_Must_Leave.md)
- [Prodigal Son](../Prodigal_The_One_He_Came_Looking_For.md)

These user-authored scripts replace The Answering Bell and The Borrowed Key. Preserve spoken prose verbatim. Stage directions are production instructions, not narration. Both now play before the first Genesis board, alongside the other three origins. Their approved prose, five stills, narration and hymns remain unchanged.

Jonah is 52, an Appalachian minister and former railway signalman: broad shoulders, weathered face, short brown hair graying at temples, trimmed gray beard, hazel eyes, cream armor, gold stole, navy underlayers, green Bible. His five stills depict the secret railway congregation, flood and telephone, rescued congregation in the Church of Beginnings, ancient valley vision, and departure through Michael's arch.

Daniel is 24, from southern Texas: muscular Latino brawler, dark hair, orange mantle, cream sleeveless tunic and hand wraps, teal trousers. His five stills depict the officer's payment, mother's embrace, lifting the shutter, confession beside silver on the pew, and departure with two guardian helpers. He has been away from his mother for eight years; avoid the superseded pantry-key story in biographies.

## Implementation

Five individual cinematic anime stills per hero, no embedded lettering. Existing image GUIDs retained. Lower portions reserved for separate caption and speaker UI. Narration regenerated using Windows synthetic voices, 43 Minister pages and 57 Prodigal pages; automatic audio-based advancement, manual Continue, still fades and final black transition preserved.

Editable scripts compile through `tools/compile_replacement_origins.py`; voice rendering through `tools/render_replacement_origins.ps1`. Text and audio manifests are in `art/`. Music is quiet original piano rendering of public-domain NORRIS and WOODWORTH, produced by `art/generate_replacement_origin_hymns.py`. Melody references: https://www.hymnsite.com/lyrics/umh338.sht and https://www.hymnsite.com/lyrics/umh357.sht. No downloaded recording is shipped.
