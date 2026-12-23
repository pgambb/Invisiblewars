# Question-bank audit

10 banks; 1200 question assets; 1200 bank-linked assets; 0 duplicate ID groups; 12 duplicate content groups.

Question definitions are Unity ScriptableObject `.asset` files under `Invisible Wars/Assets/Content/Questions` and embedded in some `Assets/Content/Resources/*Questions.asset` banks. Reviewed exact duplicates/paraphrases share identities in `Assets/Content/Resources/QuestionRepeatGroups.json`. The audit fails for new unreviewed exact duplicates, ID collisions, or broken repeat groups. The JSON inventory is a generated audit/export, not a second runtime source.

## Reviewed repeat groups (blocked by shared identity)

- How old was Abram when he departed from Haran? -- `abraham.abram-age-haran`, `genesis.12.4.5.abram-departure`
- What was the former name of the city Jacob called Bethel? -- `genesis.28.18.19.bethel-name`, `jacob-025`
- How many stone waterpots were set out at Cana? -- `john.2.6.cana-vessels`, `crossingreserve-john-2-6`
- Which creature does Proverbs tell the sluggard to observe? -- `proverbs.6.6.8.consider-ant`, `seapassage-proverbs-6-6`
- What animal did Abraham offer in Isaac's place? -- `genesis.22.12.14.isaacs-ram`, `jacob-002`
- What did Jacob see angels going up and down in his dream? -- `genesis.28.11.15.jacobs-dream`, `jacob-008`
- Which bird did Noah send out before he sent the dove? -- `genesis.8.6.8.noah-first-bird`, `crossingreserve-genesis-8-7`
- On which street was Ananias told to look for Saul? -- `acts.9.10.12.paul-street`, `crossingreserve-acts-9-11`
- How many times did Naaman dip in Jordan? -- `crossingreserve-2-kings-5-14`, `fallback.2-kings-5-10-14`
- Which daughter of Job is named second after his restoration? -- `exodus-set1-job-42-14-choice`, `seapassage-job-42-14`
- Blessed are the [1]: for they shall be called the [2] of God. -- `exodus-set1-matthew-5-9-verse`, `kjv-backfill-matthew-5-9-verse`
- What did Elisha throw into the water before the borrowed axe head floated? -- `fallback.2-kings-6-5-7`, `seapassage-2-kings-6-6`

## Duplicate IDs (must be fixed)

None.

## Possible paraphrases for review

Same scripture reference and correct answer can indicate a duplicate fact, but does not prove identical meaning. These are review candidates, not automatic content deletions.

