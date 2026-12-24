using System;
using System.ServiceProcess;

namespace ClinicManager.Server
{
    // Keeps the Visual Studio component designer from opening this file
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class ClinicService : ServiceBase
    {
        public const string Name = "ClinicManagerServer";

        public ClinicService()
        {
            ServiceName = Name;
            CanStop = true;
            CanShutdown = true;
        }

        public void StartService(string[] args) => OnStart(args);

        public void StopService() => OnStop();

        protected override void OnStart(string[] args)
        {
            // Start your server here. Return quickly; do long work on a background task.
            if (Environment.UserInteractive) Console.WriteLine("Service started.");
        }

        protected override void OnStop()
        {
            // Stop your server and release resources here.
            if (Environment.UserInteractive) Console.WriteLine("Service stopped.");
        }

        protected override void OnShutdown() => OnStop();
    }
}
