using System.Diagnostics;
using System.IO;

// Refer to the following article for more information: https://docs.devexpress.com/eXpressAppFramework/403852/

namespace ClinicManager.E2E.Tests;

public class UITestBase : IDisposable {
    
    const string WinAppName = "ClinicManagerWin";
  
    EasyTestFixtureContext FixtureContext { get; } = new EasyTestFixtureContext();

    public UITestBase() {
        FixtureContext.RegisterApplications(
            new WinApplicationOptions(WinAppName, WinAppPath)
        );
        
    }
    public void Dispose() {
        try {
            FixtureContext.CloseRunningApplications();
            // Temporary fix for VS2022 17.14 because it doesn't execute Application.ApplicationExited event after process.CloseMainWindow()
            // and so we cannot stop the MiddleTier server after the test. The problem is reproduced only with xUnit.v3 and Microsoft.Testing.Platform.
            Process? existProc = Process.GetProcessesByName("ClinicMgrSvr").FirstOrDefault();
            if(existProc != null) {
                existProc.Kill();
                existProc.WaitForExit();
            }
        }
        finally {
            // the logs are copied and the context stops listening to the harness events (one context per test)
            // also when an application could not be closed
            try {
                CopyApplicationLogs();
            }
            finally {
                ((IDisposable)FixtureContext).Dispose();
            }
        }
    }
    
    // Called after the applications are closed, so the logs are complete
void CopyApplicationLogs() {
    CopyLogs(WinAppPath, $"{WinAppName}.Desktop");
    CopyLogs(ServerAppPath, "ClinicMgrSvr.Server");
}

static void CopyLogs(string appPath, string label) {
    string? appFolder = Path.GetDirectoryName(appPath);
    if(!Directory.Exists(appFolder)) {
        return;
    }

    string testName = string.Join("_",
        (TestContext.Current.Test?.TestDisplayName ?? "test")
            .Split(Path.GetInvalidFileNameChars()));
    string outputDirectory = BuildInfo.TestResultsDir;

    foreach(string log in Directory.GetFiles(appFolder, "eXpressAppFramework*.log")) {
        try {
            Directory.CreateDirectory(outputDirectory);
            File.Copy(log, Path.Combine(outputDirectory,
                $"{testName}.{label}.{Path.GetFileName(log)}"), true);
        }
        catch(IOException) {
            // A log that can't be copied must not fail the test
        }
    }
}
    

    [Fact]
    public void Test1()
    {
        var appContext = FixtureContext.CreateApplicationContext(WinAppName);
        appContext.RunApplication();

        appContext.GetForm().FillForm(("User Name", "Admin"));
        //appContext.GetForm().FillForm(("Password", ""));
        appContext.GetAction("Log In").Execute();
        
        
        Assert.True(appContext.Navigate("Default.Employee"));

        appContext.GetAction("New").Execute();
        
        System.Threading.Thread.Sleep(3000);
    }



    string WinAppPath {
        get {
            return @$"{Environment.CurrentDirectory}\..\..\ClinicManager.Win\debug\ClinicMgr.exe";
        }
    }

    string ServerAppPath {
        get {
            return @$"{Environment.CurrentDirectory}\..\..\ClinicManager.Server\debug\ClinicMgrSvr.exe";
        }
    }
}
