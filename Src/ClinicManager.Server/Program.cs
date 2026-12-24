using System;
using System.Configuration.Install;
using System.Linq;
using System.Reflection;
using System.ServiceProcess;
using System.Threading;

namespace ClinicManager.Server
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            var command = args.FirstOrDefault()?.ToLowerInvariant();

            try
            {
                switch (command)
                {
                    case "--install":
                        ManagedInstallerClass.InstallHelper(new[] { Assembly.GetExecutingAssembly().Location });
                        return 0;

                    case "--uninstall":
                        ManagedInstallerClass.InstallHelper(new[] { "/u", Assembly.GetExecutingAssembly().Location });
                        return 0;

                    case "--console":
                        RunConsole(args);
                        return 0;
                }

                // Started by a user (double-click or F5) rather than the service manager
                if (Environment.UserInteractive)
                    RunConsole(args);
                else
                    System.ServiceProcess.ServiceBase.Run(new ClinicService());

                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
                return 1;
            }
        }

        private static void RunConsole(string[] args)
        {
            using (var service = new ClinicService())
            using (var exit = new ManualResetEventSlim())
            {
                ConsoleCancelEventHandler onCancel = (_, e) =>
                {
                    e.Cancel = true;
                    exit.Set();
                };
                Console.CancelKeyPress += onCancel;

                service.StartService(args);
                Console.WriteLine("Running in console mode. Press Ctrl+C to stop.");
                exit.Wait();
                service.StopService();

                Console.CancelKeyPress -= onCancel;
            }
        }
    }
}
