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
    // The application's eXpressAppFramework.log explains a failed start, but the CI job uploads OUTPUT_DIRECTORY
    // only, and this class is not a BaseFixture, which copies the logs itself. Copied after the applications are
    // closed, so the log is complete.
    void CopyApplicationLogs() {
        string? outputDirectory = BuildInfo.TestResultsDir;
        
        string testName = TestContext.Current.Test?.TestDisplayName ?? "test";
        foreach(char invalid in Path.GetInvalidFileNameChars()) {
            testName = testName.Replace(invalid, '_');
        }
        (string application, string folder) info = (WinAppName, Path.GetDirectoryName(WinAppPath));
        
            if(Directory.Exists(info.folder)) 
            {
                
            
            foreach(string log in Directory.GetFiles(info.folder, "eXpressAppFramework*.log")) {
                try {
                    Directory.CreateDirectory(outputDirectory);
                    File.Copy(log, Path.Combine(outputDirectory, $"{testName}.{info.application}.Desktop.{Path.GetFileName(log)}"), true);
                }
                catch(IOException) {
                }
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
