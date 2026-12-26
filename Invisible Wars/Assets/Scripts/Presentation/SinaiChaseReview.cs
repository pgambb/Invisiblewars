#if UNITY_EDITOR
using System;
using System.Collections;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        // Presentation-only lap. Script contacts without resolving combat or writing rewards.
        public IEnumerator SinaiChaseReview()
        {
            if(GetComponent<AdventureRoads>().Count!=49 || spaces.Length!=46 || !adventureScenery.Find("TabletCamp"))
                throw new Exception("Sinai route or scenery missing");
            for(int i=0;i<40;i+=10)
            {
                int cut=WildernessRace.Step(i,true,true);
                if(cut!=40+i/10 || WildernessRace.Step(cut,true,false)!=i+4 ||
                   WildernessRace.Step(i+4,false,true)!=cut || WildernessRace.Step(cut,false,false)!=i ||
                   !WildernessRace.Meet(i,cut,cut,i) || WildernessRace.Meet(i,cut,i+2,i+1))
                    throw new Exception("Sinai shortcut or contact rule failed");
            }
            moving=true;
            race.hero=0;
            race.runners[0]=2;
            hero.position=spaces[0].position;
            wildView.Refresh(race,hero.position,false);
            adventureScenery.Reveal(run,nightTerrain,true);
            boardCamera.transform.position=new Vector3(0,0,-10);
            boardCamera.orthographicSize=10.55f;
            for(int i=0;i<195;i++)
            {
                wildView.Ambience(false,hero.position,0);
                yield return i==182?"Sinai-Storm":null;
            }
            for(int i=0;i<60;i++)
            {
                float z=Mathf.SmoothStep(0,1,i/59f);
                boardCamera.orthographicSize=Mathf.Lerp(10.55f,4.45f,z);
                FollowWilderness(false);
                wildView.Ambience(false,hero.position,0);
                yield return null;
            }
            yield return "Sinai-Fork";
            // All four cuts in a continuous circuit, then the outer road to Struck Rock.
            for(int beat=0;beat<42;beat++)
            {
                int from=race.hero;
                int to=WildernessRace.Step(from,true,beat<32);
                var before=(int[])race.runners.Clone();
                for(int i=0;i<before.Length;i++)
                    if(before[i]>=0)race.runners[i]=WildernessRace.Step(before[i],i==0,false);
                int calf=WildernessRace.CalfPath[race.calf];
                race.calf=(race.calf+1)%6;
                race.hero=to;
                var walk=WildBeat(from,to,before,calf);
                var last=hero.position;
                while(walk.MoveNext())
                {
                    if(Vector3.Distance(hero.position,last)>.082f)throw new Exception("Sinai walk skipped");
                    last=hero.position;
                    FollowWilderness(false);
                    wildView.Ambience(false,hero.position,0);
                    yield return null;
                }
                if(hero.position!=spaces[to].position)throw new Exception("Sinai landing failed");
                if(beat==0)yield return "Sinai-Shortcut";
                if(beat==31&&race.hero!=0)throw new Exception("Sinai lap failed");
            }
            if(race.hero!=10)throw new Exception("Missed Struck Rock");
            race.moses=true;race.pieces=15;race.runners[0]=-1;
            wildView.Refresh(race,hero.position,false);
            var ascent=boardActors.MoveHero(spaces[45].position,wildView.AscendingTrail);
            while(ascent.MoveNext())
            {
                FollowWilderness(false);
                wildView.Ambience(false,hero.position,0);
                yield return null;
            }
            if(!race.ExitOpen||hero.position!=spaces[45].position)throw new Exception("Escort failed");
            yield return "Sinai-Nebo";
            wildView.Ambience(true,hero.position,0);
            Debug.Log("Sinai PASS: four shortcuts, contact rules, lap, outer road, staged escort and Nebo landing.");
        }
    }
}
#endif
