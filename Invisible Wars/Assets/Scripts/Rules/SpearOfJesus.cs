namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal bool SpearResolved { get; private set; }
        internal bool SpearSucceeded { get; private set; }
        private bool spearAttack;
        internal int SpearStrikeBonus=>piercingSpear?2:0;
        private void BeginSpearAttack(bool qualifying,bool correct){
            SpearResolved=qualifying&&piercingSpear;SpearSucceeded=SpearResolved&&correct;spearAttack=SpearResolved;
        }
        private void EndSpearAttack(){if(SpearResolved)piercingSpear=false;spearAttack=false;}
        internal sealed partial class Tactical
        {
            internal bool SpearAction;
            internal bool QualifiesForSpear(Skill s)=>!Defense&&s is not (Skill.Chains or Skill.Prayer or Skill.Trap or Skill.FaultLine or Skill.Fieldcraft);
            internal bool SpearReady(Skill s)=>Book?.PiercingSpear==true&&QualifiesForSpear(s);
        }
    }
}
