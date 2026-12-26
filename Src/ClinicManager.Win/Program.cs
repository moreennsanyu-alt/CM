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
﻿
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Principal;
using Demos.Data;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.ApplicationBuilder;
using DevExpress.ExpressApp.Design;
using DevExpress.ExpressApp.Security.ClientServer;
using DevExpress.ExpressApp.Templates.ActionControls;
using DevExpress.ExpressApp.Updating;
using DevExpress.ExpressApp.Win.ApplicationBuilder;
using DevExpress.ExpressApp.Win.Templates;
using DevExpress.ExpressApp.Win.Templates.Bars.ActionControls;
using DevExpress.Persistent.BaseImpl.PermissionPolicy;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.Data.Utils;
using DevExpress.XtraEditors;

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
			winApplication.CustomizeTemplate += new EventHandler<CustomizeTemplateEventArgs>(WinApplication_CustomizeTemplate);
       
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
    
	private static void WinApplication_CustomizeTemplate(object sender, CustomizeTemplateEventArgs e) {
        if(e.Context == TemplateContext.ApplicationWindow || e.Context == TemplateContext.View) {
            var ribbonForm = e.Template as RibbonForm;
            var actionControlsSite = ribbonForm as IActionControlsSite;
            if((ribbonForm != null) && (actionControlsSite != null)) {
                var filtersActionControlContainer = actionControlsSite.ActionContainers.FirstOrDefault(x => x.ActionCategory == "Filters");
                if(filtersActionControlContainer is BarLinkActionControlContainer) {
                    BarLinkActionControlContainer barFiltersActionControlContainer = (BarLinkActionControlContainer)filtersActionControlContainer;
                    BarLinkContainerItem barFiltersItem = barFiltersActionControlContainer.BarContainerItem;
                    RibbonControl ribbonControl = ribbonForm.Ribbon;
                    foreach(RibbonPage page in ribbonControl.Pages) {
                        foreach(RibbonPageGroup group in page.Groups) {
                            var barFiltersItemLink = group.ItemLinks.FirstOrDefault(x => x.Item == barFiltersItem);
                            if(barFiltersItemLink != null) {
                                group.ItemLinks.Remove(barFiltersItemLink);
                            }
                        }
                    }
                    ribbonForm.Ribbon.PageHeaderItemLinks.Add(barFiltersItem);
                }

            }
        }
        else if((e.Context == TemplateContext.LookupControl) || (e.Context == TemplateContext.LookupWindow)) {
            var lookupControlTemplate = e.Template as LookupControlTemplate;
            if(lookupControlTemplate == null && e.Template is LookupForm) {
                lookupControlTemplate = ((LookupForm)e.Template).FrameTemplate;
            }
            if(lookupControlTemplate != null) {
                lookupControlTemplate.SearchActionContainer.ContainerId = "LookupFullTextSearch";
            }
        }
	}
}
}
