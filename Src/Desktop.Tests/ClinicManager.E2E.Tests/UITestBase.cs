using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using FlaUI.Core;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;
using FlaUI.TestUtilities;
using FlaUI.UIA3;

namespace ClinicManager.E2E.Tests;

public abstract class UITestBase : FlaUITestBase
{
    public static string ApplicationPath = BuildInfo.ApplicationPath;
    private const int ServerStartupTimeoutSeconds = 60;
    private const string ServerAddress = "https://localhost:5001";
    private Process? _serverProcess;
    private readonly StringBuilder _serverOutput = new();
    private readonly object _serverOutputLock = new();

    static UITestBase()
    {
        NativeMethods.SetProcessDPIAware();
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");

        Mouse.MovePixelsPerMillisecond = 2;
        Retry.DefaultTimeout = TimeSpan.FromSeconds(5);
        Retry.DefaultInterval = TimeSpan.FromMilliseconds(250);
    }

    protected override AutomationBase GetAutomation()
    {
        return new UIA3Automation();
    }

    protected override FlaUI.Core.Application StartApplication()
    {
        StartServer();

        var startInfo = new System.Diagnostics.ProcessStartInfo
        {
            FileName = ApplicationPath,
            WorkingDirectory = System.IO.Path.GetDirectoryName(ApplicationPath),
            UseShellExecute = false,
        };

        return FlaUI.Core.Application.Launch(startInfo);
    }

    [TearDown]
    protected void StopServer()
    {
        if (_serverProcess is not { } server)
        {
            return;
        }

        try
        {
            if (!server.HasExited)
            {
                try
                {
                    server.Kill(entireProcessTree: true);
                }
                catch (InvalidOperationException) when (server.HasExited)
                {
                }

                server.WaitForExit();
            }
        }
        finally
        {
            server.Dispose();
            _serverProcess = null;
        }
    }

    private void StartServer()
    {
        lock (_serverOutputLock)
        {
            _serverOutput.Clear();
        }

        var projectPath = BuildInfo.ServerProjectPath;
        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            WorkingDirectory = Path.GetDirectoryName(projectPath)!,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        startInfo.ArgumentList.Add("run");
        startInfo.ArgumentList.Add("--project");
        startInfo.ArgumentList.Add(projectPath);
        startInfo.ArgumentList.Add("--no-launch-profile");
        startInfo.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
        startInfo.Environment["ASPNETCORE_URLS"] = ServerAddress;

        _serverProcess = Process.Start(startInfo)
            ?? throw new InvalidOperationException($"Failed to start the server project at '{projectPath}'.");
        _serverProcess.OutputDataReceived += CaptureServerOutput;
        _serverProcess.ErrorDataReceived += CaptureServerOutput;
        _serverProcess.BeginOutputReadLine();
        _serverProcess.BeginErrorReadLine();

        var timeout = TimeSpan.FromSeconds(ServerStartupTimeoutSeconds);
        var stopwatch = Stopwatch.StartNew();
        while (stopwatch.Elapsed < timeout)
        {
            if (_serverProcess.HasExited)
            {
                throw new InvalidOperationException(
                    $"The server exited with code {_serverProcess.ExitCode} before becoming ready."
                    + Environment.NewLine
                    + GetServerOutput()
                );
            }

            if (GetServerOutput().Contains($"Now listening on: {ServerAddress}", StringComparison.Ordinal))
            {
                return;
            }

            Thread.Sleep(TimeSpan.FromMilliseconds(100));
        }

        throw new TimeoutException(
            $"The server did not start listening within {timeout}."
            + Environment.NewLine
            + GetServerOutput()
        );
    }

    private void CaptureServerOutput(object sender, DataReceivedEventArgs eventArgs)
    {
        if (eventArgs.Data is null)
        {
            return;
        }

        lock (_serverOutputLock)
        {
            _serverOutput.AppendLine(eventArgs.Data);
        }
    }

    private string GetServerOutput()
    {
        lock (_serverOutputLock)
        {
            return _serverOutput.ToString();
        }
    }

    private static class NativeMethods
    {
        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetProcessDPIAware();
    }
}
