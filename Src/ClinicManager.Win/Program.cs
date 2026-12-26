using System;
using System.Configuration;
using System.Windows.Forms;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Xpo;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.Win;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using System.Collections;
using DevExpress.ExpressApp.Security.ClientServer;
using DevExpress.ExpressApp.Security.ClientServer.Wcf;
using System.ServiceModel;
using System.Threading;
using System.Security.AccessControl;

namespace ClinicManager.Win
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
#if DEBUG
			DevExpress.ExpressApp.Win.EasyTest.EasyTestRemotingRegistration.Register();
#endif
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
			DevExpress.XtraEditors.WindowsFormsSettings.CompactUIMode =
            DevExpress.Utils.DefaultBoolean.True;

            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("WXI");
            EditModelPermission.AlwaysGranted = System.Diagnostics.Debugger.IsAttached;
            if (Tracing.GetFileLocationFromSettings() == DevExpress.Persistent.Base.FileLocation.CurrentUserApplicationDataFolder)
            {
                Tracing.LocalUserAppDataPath = Application.LocalUserAppDataPath;
            }
            Tracing.Initialize();

			Initialization.RunSecurityServer(args);
			
            ClinicManagerWinApp winApplication = new ClinicManagerWinApp();
			
			winApplication
              .CenterAllWindows()
              .CenterMainForm(85);
			
            // Refer to the https://documentation.devexpress.com/eXpressAppFramework/CustomDocument112680.aspx help article for more details on how to provide a custom splash form.
            //winApplication.SplashScreen = new DevExpress.ExpressApp.Win.Utils.DXSplashScreen("YourSplashImage.png");
            try
            {
				WaitForServer(TimeSpan.FromSeconds(120));
				
                string connectionString = "net.tcp://127.0.0.1:1451/DataServer";
                WcfSecuredClient wcfSecuredClient = new WcfSecuredClient(WcfDataServerHelper.CreateNetTcpBinding(), new EndpointAddress(connectionString));
                MiddleTierClientSecurity security = new MiddleTierClientSecurity(wcfSecuredClient);
                security.IsSupportChangePassword = true;
                winApplication.Security = security;
                winApplication.DatabaseUpdateMode = DatabaseUpdateMode.Never;
                winApplication.CreateCustomObjectSpaceProvider +=
                    delegate (object sender, CreateCustomObjectSpaceProviderEventArgs e)
                    {
                        e.ObjectSpaceProvider = new MiddleTierServerObjectSpaceProvider(wcfSecuredClient);
                    };
                winApplication.Setup();
                winApplication.Start();
                wcfSecuredClient.Dispose();
            }
            catch (Exception e)
            {
                winApplication.StopSplash();
            winApplication.HandleException(e);
        }
        finally {
            Initialization.KillServerProcess();
        }
        return 0;
        }

		private static void WaitForServer(TimeSpan timeout)
{
    var sw = System.Diagnostics.Stopwatch.StartNew();

    while (sw.Elapsed < timeout)
    {
        if (EventWaitHandle.TryOpenExisting(@"Global\ClinicManager.ServerReady",
                EventWaitHandleRights.Synchronize, out var handle))
        {
            using (handle)
            {
                if (handle.WaitOne(500)) return;
            }
        }
        else
        {
            Thread.Sleep(500); // server hasn't created the event yet
        }
    }

    throw new TimeoutException("Server did not start in time.");
		}
    }
}
