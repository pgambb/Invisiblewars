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
        private float detectionTravelProgress=-1;
        internal bool EdenTravelActive { get; private set; }
        internal BoardSpace EdenTravelFrom { get; private set; }
        internal BoardSpace EdenTravelTo { get; private set; }
        internal float EdenTravelProgress { get; private set; }
        private int[] travelFromDistances,travelToDistances;
        internal void BeginEdenPresentationTravel(BoardSpace from,BoardSpace to)
        {
            if(Chapter!=BoardChapter.Genesis)return;
            EdenTravelActive=true;EdenTravelFrom=from;EdenTravelTo=to;EdenTravelProgress=0;
            travelFromDistances=EdenDistances(from,Chapter);travelToDistances=EdenDistances(to,Chapter);
            detectionRange=-1;
        }
        internal void ProgressEdenPresentationTravel(float progress)
        {EdenTravelProgress=Math.Clamp(progress,0,1);}
        internal void EndEdenPresentationTravel()
        {EdenTravelActive=false;detectionRange=-1;RefreshEncounterDetection();}
        internal void RefreshEncounterDetection()
        {
            if(Chapter!=BoardChapter.Genesis)return;
            int radius=EdenVisibilityPolicy.Range();float progress=EdenTravelActive?EdenTravelProgress:-1;
            if(detectionPosition==Position&&detectionRange==radius&&detectionTravelProgress==progress)return;
            detectionPosition=Position;detectionRange=radius;detectionTravelProgress=progress;
            EdenDetected.Clear();var distances=EdenTravelActive?travelFromDistances:EdenDistances(Position,Chapter);
            for(int i=0;i<distances.Length;i++)
            {
                float distance=EdenTravelActive?Math.Min(travelFromDistances[i]+progress,travelToDistances[i]+1-progress):distances[i];
                if(distance<=radius+.0001f)EdenDetected.Add((BoardSpace)i);
            }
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
