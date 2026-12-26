using System;
using System.Linq;

namespace InvisibleWars
{
    [Serializable]
    public sealed class WildernessRace
    {
        public const int Nebo = 45;
        public int hero, turns, pieces, nextMove, worldFear;
        public int calf = 3;
        public bool moses;
        public int[] runners = {20,7,17,27,37,10,30};
        public int Pieces => Enumerable.Range(0,4).Count(i => (pieces & (1<<i)) != 0);
        public bool ExitOpen => moses && Pieces == 4;
        public static readonly int[] CalfPath = {0,1,2,3,4,40};
        public bool Valid => runners != null && runners.Length == 7 && runners.All(x=>x>=-1 && x<44)
            && hero>=0 && hero<45 && pieces>=0 && pieces<16 && turns>=0 && calf>=0 && calf<6;

        public void ReplaceOrdinaryRunners()
        {
            const int circuit = 40;
            // Each shortcut joins the road four spaces ahead. Use its midpoint for lap position.
            int roadPosition = hero < circuit ? hero : hero < 44 ? (hero - circuit) * 10 + 2 : 10;
            int target = (roadPosition + circuit - 10) % circuit;
            for (int i = 5; i < runners.Length; i++)
            {
                if (runners[i] >= 0) continue;
                runners[i] = Enumerable.Range(0, circuit)
                    .Where(node => node != hero && !runners.Contains(node))
                    .OrderBy(node => {
                        int offset = Math.Abs(node - target);
                        return Math.Min(offset, circuit - offset);
                    }).First();
            }
        }

        public static int Step(int from,bool clockwise,bool cut)
        {
            if(from>=40) return (from-40)*10+(clockwise?4:0);
            if(cut && from%10==(clockwise?0:4)) return 40+from/10;
            return (from+(clockwise?1:39))%40;
        }

        private static readonly int[,] Distances = BuildDistances();
        private static int[,] BuildDistances()
        {
            var d=new int[44,44];
            for(int i=0;i<44;i++) for(int j=0;j<44;j++) d[i,j]=i==j?0:100;
            for(int i=0;i<44;i++) foreach(bool cut in new[]{false,true})
            {
                int j=Step(i,true,cut); d[i,j]=d[j,i]=1;
            }
            for(int k=0;k<44;k++) for(int i=0;i<44;i++) for(int j=0;j<44;j++)
                d[i,j]=Math.Min(d[i,j],d[i,k]+d[k,j]);
            return d;
        }
        public static int Distance(int a,int b)=>a>=0 && a<44 && b>=0 && b<44 ? Distances[a,b] : 100;
        public static bool Meet(int a,int b,int c,int d)=>b==d || (a==d && b==c);
    }
}