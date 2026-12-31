using System;
using System.ServiceProcess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.ExpressApp.Security.ClientServer;
using System.Configuration;
using DevExpress.Persistent.Base;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.Security.Strategy;
using DevExpress.ExpressApp;
using System.Collections;
using DevExpress.ExpressApp.Xpo;
using System.ServiceModel;
using DevExpress.ExpressApp.Security.ClientServer.Wcf;
using DevExpress.Persistent.BaseImpl.PermissionPolicy;
using DevExpress.ExpressApp.Win.SystemModule;
using ClinicManager;
using ClinicManager.BO;
using DevExpress.ExpressApp.MiddleTier;
using System.Configuration;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;


namespace ClinicManager.Server
{
    // Keeps the Visual Studio component designer from opening this file
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class ClinicService : System.ServiceProcess.ServiceBase
    {
        public const string Name = "ClinicManagerServer";
        private const string Endpoint = "net.tcp://127.0.0.1:1451/DataServer";
        private WcfXafServiceHost _host;

      
        static ClinicService()
        {
            DevExpress.Persistent.Base.PasswordCryptographer.EnableRfc2898 = true;
            DevExpress.Persistent.Base.PasswordCryptographer.SupportLegacySha512 = false;
        }

        public const string ReadyEventName = @"Global\ClinicManager.ServerReady";
private EventWaitHandle _ready;

private static EventWaitHandle CreateReadyEvent()
{
    var security = new EventWaitHandleSecurity();
    security.AddAccessRule(new EventWaitHandleAccessRule(
        WindowsIdentity.GetCurrent().User,
        EventWaitHandleRights.FullControl, AccessControlType.Allow));
    security.AddAccessRule(new EventWaitHandleAccessRule(
        new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null),
        EventWaitHandleRights.Synchronize, AccessControlType.Allow));

    return new EventWaitHandle(false, EventResetMode.ManualReset,
        ReadyEventName, out _, security);
}
        
        public ClinicService()
        {
            ServiceName = Name;
            CanStop = true;
            CanShutdown = true;
        }

        private static void serverApplication_CreateCustomObjectSpaceProvider(object sender, CreateCustomObjectSpaceProviderEventArgs e)
        {
            e.ObjectSpaceProvider = new XPObjectSpaceProvider(e.ConnectionString, e.Connection);
        }
        public void StartService(string[] args) => OnStart(args);

        public void StopService() => OnStop();

        protected override void OnStart(string[] args)
        {
            try
            {
                // Database updates can exceed the default 30-second start limit
                if (!Environment.UserInteractive) RequestAdditionalTime(120000);

                SecurityAdapterHelper.Enable();
                ValueManager.ValueManagerType =
                    typeof(MultiThreadValueManager<>).GetGenericTypeDefinition();

                var connectionString = ConfigurationManager
                                           .ConnectionStrings["ConnectionString"].ConnectionString;
                
_ready = CreateReadyEvent();
_ready.Reset();              // clears a stale signal
                UpdateDatabase(connectionString);
                OpenHost(connectionString);
_ready.Set();                // server is now listening
                Tracing.Tracer.LogText($"Server started at {Endpoint}");
                var assemblies = string.Join(Environment.NewLine,
                                   AppDomain.CurrentDomain.GetAssemblies()
                                     .OrderBy(a => a.FullName)
                                     .Select(a => $"{a.FullName} [{a.GetName().ProcessorArchitecture}] " +
                                     (a.IsDynamic ? "(dynamic)" : a.Location)));

                Tracing.Tracer.LogText(assemblies);
               
            }
            catch (Exception ex)
            {
                Tracing.Tracer.LogError(ex);
                _host?.Abort();
                throw; // reports the failed start to Windows
            }
        }

        protected override void OnStop()
        {
            if (_host == null) return;

            try
            {
                Tracing.Tracer.LogText("Stopping server...");
                _host.Close();
                Tracing.Tracer.LogText("Server stopped.");
            }
            catch (Exception ex)
            {
                Tracing.Tracer.LogError(ex);
                _host.Abort();
            }
            finally
            {
                _host = null;
            }
        }

        protected override void OnShutdown() => OnStop();

        private static void UpdateDatabase(string connectionString)
        {
            using (var application = new ServerApplication())
            {
                application.ApplicationName = "PermissionPolicyExample";
                application.CheckCompatibilityType = CheckCompatibilityType.DatabaseSchema;

                    application.DatabaseUpdateMode = DatabaseUpdateMode.UpdateDatabaseAlways;
                application.Modules.BeginInit();
                application.Modules.Add(new SystemWindowsFormsModule());
                application.Modules.Add(new ClinicManagerModule());
                application.Modules.Add(new SecurityModule());
                application.Modules.EndInit();

                application.DatabaseVersionMismatch += (_, e) =>
                {
                    e.Updater.Update();
                    e.Handled = true;
                };
                application.CreateCustomObjectSpaceProvider += (_, e) =>
                    e.ObjectSpaceProvider =
                        new XPObjectSpaceProvider(e.ConnectionString, e.Connection);

                application.ConnectionString = connectionString;

                Tracing.Tracer.LogText("Setup...");
                application.Setup();
                Tracing.Tracer.LogText("CheckCompatibility...");
                application.CheckCompatibility();
            }
        }

        private void OpenHost(string connectionString)
        {
            Func<IDataServerSecurity> security = () => new SecurityStrategyComplex(
                typeof(ApplicationUser),
                typeof(PermissionPolicyRole),
                new AuthenticationStandard())
            {
                SupportNavigationPermissionsForTypes = false
            };

            _host = new WcfXafServiceHost(connectionString, security);
            _host.AddServiceEndpoint(
                typeof(IWcfXafDataServer),
                WcfDataServerHelper.CreateNetTcpBinding(),
                Endpoint);
            _host.Open();
        }
    }
}
