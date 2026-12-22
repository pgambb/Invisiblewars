# Character selection Bio tab

Status: implemented December 18, 2026. Bio uses the existing scrolling details pane, portrait and keyboard tab navigation. Actions remains the default on entry; switching heroes retains the current tab. No new ZIP requested. Visual resolution checks pending.

## Player experience

Add **Bio** beside **Actions** and **Passives & Growth** in the existing class details panel. Keep Actions selected on entry. Bio shows the selected hero’s name and introduction beside the existing portrait. While Bio is open, selecting another class updates the biography and portrait together and keeps Bio open so players can browse all five. Only **Begin story** starts the campaign.

## Implementation and checks

In `BoardPrototypeController`, replace the two-state `SetClassPreview` selector with three named views. Key each biography by the existing hero occupation. Reuse the details text area, tab styling, keyboard focus, and scrolling. Reset the text to the top on hero or tab change. Check all five classes at 1280×720 and 1920×1080, including keyboard access, accent rendering, tab order, and returning to Actions or Passives & Growth.

## Player-facing introductions

### Elias Vale — Future Warrior

Elias Vale can tell by the pitch of a patrol drone how long a street has before its lights sweep back. He still counts the seconds for people who cross beside him. Years of war have made a fine soldier of Elias and a light sleeper of anyone who loves him. These days, when he keeps watch, his prayers begin with the names of the people behind each darkened window.

### Màiri Fraser — Bible Scholar

In Màiri Fraser’s Highland village, a question about Scripture can cost you an afternoon. She’ll put the kettle on, find the passage, and ask what you think you read. At fifty-eight, she remembers the sound of every pupil who ever read aloud in her little church. She knows how a frightened voice catches on a familiar word. She also knows how smoothly a lie can quote the Bible.

### Dr. Mateo Quispe — Archaeologist

Give Dr. Mateo Quispe a handful of earth and he can tell you where a wall once stood. Ask the Peruvian archaeologist what he believes and he’ll want to know who’s asking. His mother, Elena, taught him the Scriptures long before he learned to date a burial jar. He can still hear her asking the one question that never made it into his field notes. What would it take, Mateo, to change your mind?

### Pastor Jonah Bell — Minister

Before anyone called him Pastor, Jonah Bell worked railway signals. A man could die down the line because somebody in a warm booth mistook silence for an all-clear. Jonah carried that lesson into the pulpit. When he asks his congregation who needs prayer, he waits through the shuffle of coats and the first embarrassed cough. The voice he’s listening for usually speaks second.

### Daniel Ríos — Prodigal Son

At twenty-four, Daniel Ríos knows the border roads of southern Texas better than he knows the man he has become. He can slip through a checkpoint, win a bare-knuckle fight, and find a buyer for almost anything. Eight years have passed since he saw his mother. Her prayers still come back to him in the quiet, usually when he is trying hardest not to listen.



Replacement continuity (2026-12-18): Daniel is 24, a southern Texas smuggler and prizefighter who has not seen his mother in eight years. Character-select copy reflects this without revealing the confession or guardians. Jonah remains a former railway signalman and Appalachian minister. Canonical scripts: Church_of_Beginnings_Flashbacks.md.
