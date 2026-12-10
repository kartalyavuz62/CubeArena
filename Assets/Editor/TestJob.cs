using System.IO;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

// Editor tool (not part of the game): runs the EditMode tests and prints one
// "TESTS PASS" or "TESTS FAIL" line to the log.
// Start it from the menu (Cube Arena > Run Tests) or by creating Temp/run_tests.trigger.
[InitializeOnLoad]
public static class TestJob
{
    private const string TriggerFile = "Temp/run_tests.trigger";
    private static TestRunnerApi api;
    private static ResultLogger logger;

    static TestJob()
    {
        EditorApplication.update += CheckTrigger;
    }

    private static void CheckTrigger()
    {
        if (!File.Exists(TriggerFile) || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return;
        }
        File.Delete(TriggerFile);
        RunTests();
    }

    [MenuItem("Cube Arena/Run Tests")]
    public static void RunTests()
    {
        if (api == null)
        {
            api = ScriptableObject.CreateInstance<TestRunnerApi>();
            logger = new ResultLogger();
            api.RegisterCallbacks(logger);
        }

        Filter filter = new Filter();
        filter.testMode = TestMode.EditMode;
        api.Execute(new ExecutionSettings(filter));
    }

    private class ResultLogger : ICallbacks
    {
        public void RunStarted(ITestAdaptor testsToRun)
        {
        }

        public void TestStarted(ITestAdaptor test)
        {
        }

        public void TestFinished(ITestResultAdaptor result)
        {
            if (!result.HasChildren && result.TestStatus == TestStatus.Failed)
            {
                Debug.Log("TEST FAILED: " + result.Name + " - " + result.Message);
            }
        }

        public void RunFinished(ITestResultAdaptor result)
        {
            string status = result.FailCount == 0 ? "PASS" : "FAIL";
            Debug.Log("TESTS " + status + " passed=" + result.PassCount + " failed=" + result.FailCount + " #JOB_DONE_OK");
        }
    }
}
