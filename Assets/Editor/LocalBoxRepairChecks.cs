using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

[InitializeOnLoad]
internal static class LocalBoxRepairChecks
{
    const string Marker = "Temp/box-repair-request.txt";
    const string Key = "LocalBoxRepairChecks.Running";
    static readonly TestRunnerApi Runner;
    static string OutputDirectory => System.Environment.GetEnvironmentVariable("XR_BOX_QA_OUTPUT")
        ?? Path.GetFullPath("Logs/BoxRepair");
    static LocalBoxRepairChecks()
    {
        Runner = ScriptableObject.CreateInstance<TestRunnerApi>();
        Runner.RegisterCallbacks(new Results());
        EditorApplication.update += Poll;
    }
    static void Poll()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(Marker)) return;
        var command = File.ReadAllText(Marker).Trim();
        File.Delete(Marker);
        Directory.CreateDirectory(OutputDirectory);
        if (command == "build")
        {
            var report = BuildPipeline.BuildPlayer(EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(), Path.Combine(OutputDirectory, "XR_Discovery_GMS_Glass_All_Boxes.apk"), BuildTarget.Android, BuildOptions.None);
            File.WriteAllText(Path.Combine(OutputDirectory, "box-repair-build.txt"), report.summary.result.ToString());
            return;
        }
        SessionState.SetBool(Key,true);
        const string prefix = "XRDiscovery.Vocabulary.Tests.";
        Runner.Execute(new ExecutionSettings(new Filter { testMode = TestMode.PlayMode, testNames = new[] { prefix + "VocabularyGameTests.TruckCorrectHammerHitShatters", prefix + "VocabularyCatalogTests.EveryCatalogBoxPlaysBothGlassAnimations" } }));
    }
    sealed class Results : ICallbacks
    {
        public void RunStarted(ITestAdaptor t) {}
        public void TestStarted(ITestAdaptor t) {}
        public void TestFinished(ITestResultAdaptor t) {}
        public void RunFinished(ITestResultAdaptor t)
        {
            if (!SessionState.GetBool(Key,false)) return;
            SessionState.EraseBool(Key);
            TestRunnerApi.SaveResultToFile(t, Path.Combine(OutputDirectory, "box-repair-tests.xml"));
        }
    }
}
