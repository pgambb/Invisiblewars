namespace InvisibleWars
{
    internal static class HeroBiographies
    {
        internal static string For(HeroOccupation hero) => hero switch
        {
            HeroOccupation.FutureWarrior => "<b>Elias Vale</b>\n\nElias Vale can tell by the pitch of a patrol drone how long a street has before its lights sweep back. He still counts the seconds for people who cross beside him. Years of war have made a fine soldier of Elias and a light sleeper of anyone who loves him. These days, when he keeps watch, his prayers begin with the names of the people behind each darkened window.",
            HeroOccupation.BibleScholar => "<b>Màiri Fraser</b>\n\nIn Màiri Fraser’s Highland village, a question about Scripture can cost you an afternoon. She’ll put the kettle on, find the passage, and ask what you think you read. At fifty-eight, she remembers the sound of every pupil who ever read aloud in her little church. She knows how a frightened voice catches on a familiar word. She also knows how smoothly a lie can quote the Bible.",
            HeroOccupation.Archaeologist => "<b>Dr. Mateo Quispe</b>\n\nGive Dr. Mateo Quispe a handful of earth and he can tell you where a wall once stood. Ask the Peruvian archaeologist what he believes and he’ll want to know who’s asking. His mother, Elena, taught him the Scriptures long before he learned to date a burial jar. He can still hear her asking the one question that never made it into his field notes. What would it take, Mateo, to change your mind?",
            HeroOccupation.Watchman => "<b>Drubles  ·  The Burden Bearer</b>\n\nA husband, father, crane operator and online preacher. The man who spoke to fourteen viewers found a fifteenth listening. Michael’s message would take him farther from home than he had ever imagined.\n\nFour reasons to come home. One reason to go.",
            HeroOccupation.Psalmist => "<b>Selah Bennett  ·  The Voice of Praise</b>\n\nFor 117 days, Selah refused to betray the Church of Beginnings. Then a little girl named Hannah asked her to sing. At midnight the prisoners joined their voices in Psalm 23, the stones answered and every door flew open.\n\nA moving star led the survivors home. There Pastor Jonah Bell welcomed Selah, and Michael gave her a golden lyre with seven strings. She stepped through the archway to protect the promise of redemption.",
            HeroOccupation.Minister => "<b>Pastor Jonah Bell</b>\n\nBefore anyone called him Pastor, Jonah Bell worked railway signals. A man could die down the line because somebody in a warm booth mistook silence for an all-clear. Jonah carried that lesson into the pulpit. When he asks his congregation who needs prayer, he waits through the shuffle of coats and the first embarrassed cough. The voice he’s listening for usually speaks second.",
            HeroOccupation.ProdigalSon => "<b>Daniel Ríos</b>\n\nAt twenty-four, Daniel Ríos knows the border roads of southern Texas better than he knows the man he has become. He can slip through a checkpoint, win a bare-knuckle fight, and find a buyer for almost anything. Eight years have passed since he saw his mother. Her prayers still come back to him in the quiet, usually when he is trying hardest not to listen.",
            _ => "",
        };
    }
}
