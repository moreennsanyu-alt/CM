using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using FlaUI.Core;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;
using FlaUI.TestUtilities;
using FlaUI.UIA3;

namespace ClinicManager.E2E.Tests;

public abstract class UITestBase : FlaUITestBase
{
    private const string ServerAddress = "https://localhost:5001";
    private static readonly TimeSpan ServerTimeout = TimeSpan.FromSeconds(60);

    public static string ApplicationPath = BuildInfo.ApplicationPath;
    private Process? _server;

    static UITestBase()
    {
        SetProcessDPIAware();
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");

        Mouse.MovePixelsPerMillisecond = 2;
        Retry.DefaultTimeout = TimeSpan.FromSeconds(5);
        Retry.DefaultInterval = TimeSpan.FromMilliseconds(250);
    }

    protected override AutomationBase GetAutomation() => new UIA3Automation();

    protected override FlaUI.Core.Application StartApplication()
    {
        StartServer();
        return FlaUI.Core.Application.Launch(CreateStartInfo(ApplicationPath));
    }

    [TearDown]
    protected void StopServer()
    {
        if (_server is null) return;

        _server.Kill(entireProcessTree: true);
        _server.WaitForExit();
        _server.Dispose();
        _server = null;
    }

    private void StartServer()
    {
        var startInfo = CreateStartInfo(BuildInfo.ServerProjectPath);
        startInfo.RedirectStandardOutput = true;
        startInfo.RedirectStandardError = true;
        startInfo.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
        startInfo.Environment["ASPNETCORE_URLS"] = ServerAddress;

        var output = new ConcurrentQueue<string>();
        var ready = new TaskCompletionSource();

        void Capture(object sender, DataReceivedEventArgs e)
        {
            if (e.Data is null) return;

            output.Enqueue(e.Data);
            if (e.Data.Contains($"Now listening on: {ServerAddress}"))
                ready.TrySetResult();
        }

        _server = new Process { StartInfo = startInfo };
        _server.OutputDataReceived += Capture;
        _server.ErrorDataReceived += Capture;
        _server.Start();
        _server.BeginOutputReadLine();
        _server.BeginErrorReadLine();

        var winner = Task.WaitAny(new[] { ready.Task, _server.WaitForExitAsync() }, ServerTimeout);
        if (winner == 0) return;

        var reason = winner == 1
            ? $"exited with code {_server.ExitCode}"
            : $"was not ready within {ServerTimeout}";

        throw new InvalidOperationException(
            $"The server {reason}.{Environment.NewLine}{string.Join(Environment.NewLine, output)}");
    }

    private static ProcessStartInfo CreateStartInfo(string exePath) => new(exePath)
    {
        WorkingDirectory = Path.GetDirectoryName(exePath)!,
        UseShellExecute = false
    };

    [DllImport("user32.dll")]
    private static extern bool SetProcessDPIAware();
}
