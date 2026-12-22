using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace InvisibleWars.Editor
{
    // Do not ship unreviewed duplicate questions or broken repeat-group references.
    public sealed class QuestionBankBuildValidation : IPreprocessBuildWithReport
    {
        public static void VerifyAndBuildMain()
        {
            QuestionHistoryQA.Run();
            WindowsPlayers.BuildMainCampaign();
        }

        public int callbackOrder => -9000;
        public void OnPreprocessBuild(BuildReport report) { QuestionHistoryQA.Audit(); ScriptureReadingQA.Run(); }
    }
}
