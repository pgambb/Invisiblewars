namespace InvisibleWars {
public sealed partial class TriviaBattle {
 internal sealed partial class Tactical {
   internal void InitWatch(TriviaBattle book,int seed){
    if(book.IsAngelTrial)return;
    Init("Manual",seed);rule=new Policy("Manual",Cost:6);
    book.LabBody = damage => ApplyBurdenSoak(Barriers(damage, true), book.IncomingAttackKind);
    book.LabAltar = damage => Barriers(damage, false);
   }
 }
}
}
