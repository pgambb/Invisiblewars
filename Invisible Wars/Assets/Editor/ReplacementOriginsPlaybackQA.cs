namespace InvisibleWars.Editor
{
    // Preserve existing command-line entry points; origins now play before Genesis.
    public static class ReplacementOriginsPlaybackQA
    {
        public static void RunMinister() => OpeningOriginsPlaybackQA.RunMinister();
        public static void RunProdigal() => OpeningOriginsPlaybackQA.RunProdigal();
    }
}
