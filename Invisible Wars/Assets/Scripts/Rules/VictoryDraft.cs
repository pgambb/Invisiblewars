using System;
using System.Collections.Generic;
using System.Linq;

namespace InvisibleWars
{
    // Keep the actual inventory untouched until the player accepts the whole exchange.
    internal sealed class VictoryDraft
    {
        internal readonly TreasureInventory Original;
        internal TreasureInventory Result { get; private set; }
        internal readonly Dictionary<Treasure,int> Found=new();
        internal readonly Dictionary<Treasure,Treasure> Swaps=new();
        internal readonly Dictionary<Treasure,int> Excess=new();
        internal Treasure[] Owned => TreasureInventory.Pool.Where(x=>Original.Count(x)>0).ToArray();

        internal VictoryDraft(TreasureInventory inventory)
        {
            Original=inventory.Copy();
            Recalculate();
        }

        internal void Add(Treasure reward)
        {
            Found.TryGetValue(reward,out int count);
            Found[reward]=count+TreasureInventory.StartingCharges(reward);
            Recalculate();
        }

        internal bool CanTrade(Treasure reward,Treasure old)
        {
            return Found.ContainsKey(reward)&&Original.Count(reward)==0&&Original.Count(old)>0
                &&old!=Treasure.Fieldstone&&reward!=Treasure.Fieldstone
                &&TreasureInventory.IsTreasure(old)==TreasureInventory.IsTreasure(reward)
                &&(Excess.ContainsKey(reward)||Swaps.ContainsKey(reward));
        }

        internal void Trade(Treasure reward,Treasure old)
        {
            if(!CanTrade(reward,old))return;
            bool undo=Swaps.TryGetValue(reward,out var current)&&current==old;
            foreach(var key in Swaps.Where(x=>x.Value==old).Select(x=>x.Key).ToArray())Swaps.Remove(key);
            if(!undo)Swaps[reward]=old;
            Recalculate();
        }

        private readonly List<Treasure> preferred=new();
        internal bool CanPrioritize(Treasure reward) =>
            Excess.ContainsKey(reward)&&Result.Count(reward)==0&&Original.Count(reward)==0&&
            Found.Keys.Any(x=>Original.Count(x)==0&&Result.Count(x)>0&&!Swaps.ContainsKey(x)
                &&TreasureInventory.IsTreasure(x)==TreasureInventory.IsTreasure(reward));

        internal void Prioritize(Treasure reward)
        {
            if(!CanPrioritize(reward))return;
            preferred.Remove(reward);
            preferred.Insert(0,reward);
            Recalculate();
        }

        internal void Reset(){Swaps.Clear();preferred.Clear();Recalculate();}

        private void Recalculate()
        {
            Result=Original.Copy();
            Excess.Clear();
            foreach(var swap in Swaps)
                if(!Result.TryReplaceSet(swap.Value,swap.Key))
                    throw new InvalidOperationException("Incompatible reward slot");
            foreach(var pair in Found.OrderByDescending(x=>preferred.Contains(x.Key)?preferred.Count-preferred.IndexOf(x.Key):0))
            {
                var item=pair.Key;
                int remaining=pair.Value;
                if(Swaps.ContainsKey(item))remaining-=TreasureInventory.StartingCharges(item);
                if(!Swaps.ContainsValue(item)&&remaining>0)
                {
                    int add=Math.Min(remaining,TreasureInventory.StackLimit(item)-Result.Count(item));
                    if(add>0&&Result.AcceptStack(item,add))remaining-=add;
                }
                if(remaining>0)Excess[item]=remaining;
            }
        }

        internal static string Stack(Treasure item,int count)=>TreasureInventory.Name(item)+" ×"+count;
        internal IEnumerable<string> Changes()
        {
            foreach(var pair in Swaps)
                yield return "Leave "+Stack(pair.Value,Original.Count(pair.Value))+"   →   Take "+Stack(pair.Key,Result.Count(pair.Key));
            foreach(var pair in Excess)
                yield return "Leave behind   ·   "+Stack(pair.Key,pair.Value);
        }
    }
}