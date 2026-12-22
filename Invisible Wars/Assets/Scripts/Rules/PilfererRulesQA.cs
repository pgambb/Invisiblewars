#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEngine;
namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        public static void PilfererRulesQA()
        {
            void Check(bool value,string label){if(!value)throw new Exception("Pilferer: "+label);}
            var run=new BoardRun(723,BoardChapter.Genesis);
            TriviaBattle Make(int enemyLevel=1,HeroOccupation hero=HeroOccupation.FutureWarrior){
                var b=new TriviaBattle(false,80,80,20,hero,enemyLevel);
                b.ConfigureFearRank(FearRank.Minion);b.MakePickpocket();
                int initiative=0;b.RandomIndex=sides=>sides==6?(initiative++%2==0?5:0):0;
                b.StartTabletop(true,run,true);return b;
            }
            foreach(int level in new[]{1,5,6,9,11,12,15}){
                var b=Make(level);Check(b.EnemySoak==0,"no armor at level "+level);
                Check(b.TableGuard==Math.Min(4,2+level/6),"dodge progression");
                Check(b.AssignedMoves.SequenceEqual(new[]{FearSpecial.CutTheSeconds,FearSpecial.PlayerStunFaith,FearSpecial.WordsOfDoubt}),"focused loadout");
            }
            foreach(var move in new[]{FearSpecial.CutTheSeconds,FearSpecial.PlayerStunFaith,FearSpecial.WordsOfDoubt}){
                TriviaBattle Ready(bool recovery=false,int fear=3){
                    var b=Make();b.EnemyAction=true;b.assignedFear=new[]{move};b.localFear=fear;b.minionRecovering=recovery;b.PrepareTableAction(run);return b;
                }
                var harmless=Ready();harmless.PreviewArmor=damage=>damage;Check(!harmless.HarmlessStrike,"status attack still offers defense through armor");
                var b=Ready();Check(b.TableMove==move,"naturally selected "+move);
                Check(b.localFear==3-b.GiftFearCost(move),"paid actual Fear "+move);
                b.EnemyStrike=4;b.IncomingWeapon=2;b.ResolveTabletop(false,QuestionDifficulty.Easy,run);
                Check(b.PilfererEffect==move,"landed effect "+move);
                b.EnemyAction=false;
                Check(b.FaithSkillsDisabled==(move==FearSpecial.PlayerStunFaith),"Faith restriction");
                Check(!b.ItemsDisabled,"items remain available");
                Check(b.TimerAcceleration==(move==FearSpecial.CutTheSeconds?20:0),"timer acceleration");
                Check(b.LocksTier(QuestionDifficulty.Easy,QuestionDifficulty.VeryHard)==(move==FearSpecial.WordsOfDoubt),"easy restriction");
                Check(b.LocksTier(QuestionDifficulty.Medium,QuestionDifficulty.VeryHard)==(move==FearSpecial.WordsOfDoubt),"medium restriction");
                Check(!b.LocksTier(QuestionDifficulty.Hard,QuestionDifficulty.VeryHard)&&!b.LocksTier(QuestionDifficulty.VeryHard,QuestionDifficulty.VeryHard),"hard counterplay");
                b.EnemyAction=true;Check(!b.FaithSkillsDisabled&&b.TimerAcceleration==0&&!b.LocksTier(QuestionDifficulty.Easy,QuestionDifficulty.VeryHard),"defense unaffected");
                b.TableMove=FearSpecial.None;b.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
                Check(b.PilfererEffect==move,"defense does not consume pressure");
                b.HarmfulStatuses(run).Single(s=>s.Name==b.PilfererStatus).Clear();Check(b.PilfererEffect==FearSpecial.None,"cleanse");
                b.PilfererEffect=move;b.EnemyAction=false;b.ResolveTabletop(false,QuestionDifficulty.VeryHard,run);
                Check(b.PilfererEffect==FearSpecial.None,"one offensive answer duration");
                Check(Ready(true).TableMove==FearSpecial.None,"recovery action");
                Check(Ready(false,0).TableMove==FearSpecial.None,"cannot borrow Fear");
                b=Ready();b.EnemyStrike=1;b.TableDodge=true;b.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
                Check(b.PilfererEffect==FearSpecial.None,"full defense prevents effect");
                b=Make();b.HasStolenItem=true;b.EnemyAction=true;b.localFear=3;b.PrepareTableAction(run);Check(b.TableMove==FearSpecial.None,"escape takes priority");
                b=Make();b.PilfererEffect=move;b.EnemyAction=true;b.localFear=3;b.PrepareTableAction(run);Check(b.TableMove==FearSpecial.None,"no overlapping pressure");
            }
            var dodge=Make();dodge.EnemyAction=false;dodge.TryCommitFaith(0);dodge.ResolveTabletop(true,QuestionDifficulty.Easy,run);
            Check(dodge.LastPilfererDodge&&dodge.LastEnemyHitDamage==0,"weak strike dodged");
            var hit=Make();hit.EnemyAction=false;hit.TryCommitFaith(0);hit.ResolveTabletop(true,QuestionDifficulty.Medium,run);
            Check(!hit.LastPilfererDodge&&hit.LastEnemyHitDamage>0,"stronger strike hits without soak: damage="+hit.LastEnemyHitDamage+" hp="+hit.EnemyHealth+" bonus="+hit.HitBonus);
            var stunned=Make(12);stunned.EnemyStunTurns=1;Check(stunned.TableGuard==0,"stun prevents dodge");
            var ordinary=new TriviaBattle(false,20,20,5,level:9);ordinary.ConfigureFearRank(FearRank.Minion);ordinary.StartTabletop(true,run,true);
            Check(ordinary.EnemySoak==1&&ordinary.EnemyDefenseLabel=="Guard","ordinary enemies unchanged");
            Debug.Log("PASS Pilferer rules: seven-level dodge/zero-soak profile, loadout, costs, natural selection, recovery, duration, defense immunity, cleanse, no stacking, theft priority and ordinary-enemy isolation");
            CampaignEscortQA();
        }
    }
}
#endif
