#if UNITY_EDITOR
using System;
using System.Collections;
using UnityEngine;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private IEnumerator CheckDarknessSiege()
        {
            saveId=null;RefreshSiege();
            if(battle?.Frogs==null)throw new Exception("Missing altar fixture");
            for(int i=0;i<3;i++)if(Array.IndexOf(DarknessCreatureArt.Frames("UncleanSpirit","Idle"),actors[i].sprite.texture)<0 && Array.IndexOf(DarknessCreatureArt.Frames("UncleanSpirit","Appear"),actors[i].sprite.texture)<0)throw new Exception("Old altar model");
            for(int i=0;i<3;i++){
                battle.Target=i;HoldSiegeVisuals();battle.Frogs[i].Hp=0;
                var sequence=SiegeOutcome(battle);bool defeat=false;
                while(sequence.MoveNext()){
                    RefreshSiege();defeat|=Array.IndexOf(DarknessCreatureArt.Frames("UncleanSpirit","Defeat"),actors[i].sprite.texture)>=0;
                    yield return null;
                }
                ReleaseSiegeVisuals(battle);RefreshSiege();
                if(!defeat||bodies[i].gameObject.activeSelf||shadows[i].gameObject.activeSelf)throw new Exception("Spirit terminal defeat "+i);
                yield return "unclean-defeat-"+i;
            }
            Debug.Log("DarknessSiege PASS: three original spirits, held defeat clips, shadows removed and no resumed idle. Isolated fixture; no saves.");
        }
    }
}
#endif
