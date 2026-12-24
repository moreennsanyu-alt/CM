using System.ComponentModel;
using System.Configuration.Install;
using System.ServiceProcess;

namespace ClinicManager.Server
{
    [RunInstaller(true)]
    [DesignerCategory("Code")]
    public sealed class ProjectInstaller : Installer
    {
        public ProjectInstaller()
        {
            Installers.Add(new ServiceProcessInstaller
            {
                Account = ServiceAccount.LocalService
            });

            Installers.Add(new ServiceInstaller
            {
                ServiceName = ClinicService.Name,
                DisplayName = "Clinic Manager Server",
                Description = "Clinic Manager server service.",
                StartType = ServiceStartMode.Automatic,
                DelayedAutoStart = true
            });
        }
    }
}
