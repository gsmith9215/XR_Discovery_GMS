using System.IO;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

[InitializeOnLoad]
internal static class MenuQaRunner
{
    private static readonly TestRunnerApi Api;
    private const string Request = "Temp/MenuQa-request.txt";
    private const string ResultKey = "MenuQa.ResultPath";

    static MenuQaRunner()
    {
        Api = ScriptableObject.CreateInstance<TestRunnerApi>();
        Api.RegisterCallbacks(new Results());
        EditorApplication.update += Poll;
    }

    private static void Poll()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating ||
            EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(Request)) return;
        string command = File.ReadAllText(Request).Trim();
        File.Delete(Request);
        Directory.CreateDirectory("Logs/MenuQa");
        SessionState.SetString(ResultKey, Path.GetFullPath("Logs/MenuQa/" + command + ".xml"));
        var filter = new Filter { testMode = command == "edit" ? TestMode.EditMode : TestMode.PlayMode };
        if (command == "repro") filter.testNames = new[] { "XRDiscovery.Vocabulary.Tests.VocabularyNavigationTests.MainMenuLabelsRenderFullyAndButtonTextAlignsAfterNavigation" };
        else if (command == "study-layout") filter.testNames = new[] { "XRDiscovery.Vocabulary.Tests.VocabularyCatalogTests.EveryStudyObjectClearsTheWordArea" };
        else filter.assemblyNames = new[] { command == "edit" ? "XRDiscovery.Vocabulary.Core.EditorTests" : "XRDiscovery.Vocabulary.PlayModeTests" };
        Api.Execute(new ExecutionSettings(filter));
    }

    private sealed class Results : ICallbacks
    {
        public void RunStarted(ITestAdaptor tests) { }
        public void TestStarted(ITestAdaptor test) { }
        public void TestFinished(ITestResultAdaptor result) { }
        public void RunFinished(ITestResultAdaptor result)
        {
            string path = SessionState.GetString(ResultKey, "");
            if (string.IsNullOrEmpty(path)) return;
            TestRunnerApi.SaveResultToFile(result, path);
            SessionState.EraseString(ResultKey);
        }
    }
}
