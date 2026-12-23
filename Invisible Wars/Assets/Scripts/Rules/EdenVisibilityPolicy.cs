using System;
using System.Collections.Generic;
namespace InvisibleWars
{
    // Central prototype policy. Future bonuses are explicit inputs, not new class abilities.
    public static class EdenVisibilityPolicy
    {
        public static int DetectionSpaces=3;
        public static bool RememberDiscoveredChests=true;
        public const float FadeSeconds=.3f;
        public static int Range(int classBonus=0,int equipmentBonus=0,int timeBonus=0,int statusBonus=0)
            =>Math.Max(0,DetectionSpaces+classBonus+equipmentBonus+timeBonus+statusBonus);
    }
    public sealed partial class BoardRun
    {
        internal HashSet<BoardSpace> EdenDetected { get; }=new();
        internal HashSet<BoardSpace> EdenTerrainExplored { get; }=new();
        internal HashSet<BoardSpace> RememberedChests { get; }=new();
        private BoardSpace detectionPosition=(BoardSpace)(-1);
        private int detectionRange=-1;
        internal void RefreshEncounterDetection()
        {
            if(Chapter!=BoardChapter.Genesis)return;
            int radius=EdenVisibilityPolicy.Range();
            if(detectionPosition==Position&&detectionRange==radius)return;
            detectionPosition=Position;detectionRange=radius;
            EdenDetected.Clear();var distances=EdenDistances(Position,Chapter);
            for(int i=0;i<distances.Length;i++)if(distances[i]<=radius)EdenDetected.Add((BoardSpace)i);
            EdenTerrainExplored.UnionWith(EdenDetected);
            if(ChestSpaces!=null)foreach(var chest in ChestSpaces)if(EdenDetected.Contains(chest))RememberedChests.Add(chest);
        }
        internal bool CanDetect(BoardSpace space)
        {RefreshEncounterDetection();return Chapter==BoardChapter.Genesis?EdenDetected.Contains(space):EdenInSight.Contains(space);}
        internal bool ChestVisible(BoardSpace space)
        {
            if(Chapter!=BoardChapter.Genesis)return EdenSeen.Contains(space);
            RefreshEncounterDetection();
            return !ChestOpened(space)&&(EdenDetected.Contains(space)||EdenVisibilityPolicy.RememberDiscoveredChests&&RememberedChests.Contains(space));
        }
    }
}
