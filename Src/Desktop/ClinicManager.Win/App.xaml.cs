using System.Windows;
using System.Globalization;
using System.Windows;
using System.Windows.Markup;

namespace ClinicManager.Win;

public partial class App : CMApplication 
{ 
  protected override Window CreateShell() => Container.Resolve<ShellWindow>();
  
  protected override void OnStartup(StartupEventArgs e)
  {
        SetupCulture();
    
        base.OnStartup(e);
  }
  private void Application_Activated(object sender, EventArgs e)
        {
            // App came to the foreground
        }

        private void Application_Deactivated(object sender, EventArgs e)
        {
            // App moved to the background
        }
  protected override void OnExit(ExitEventArgs e)
    {
        // Perform your cleanup here (e.g., save user settings, dispose services)
        
        base.OnExit(e); // Raises the Application.Exit event for any external listeners
  }
  
  internal void SetupCulture()
  {
    var culture = new CultureInfo("en-US");

        // 1. Apply en-US to the UI thread and all future background threads
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;

        // 2. Force XAML StringFormat, dates, numbers, and currency to use en-US
        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(culture.IetfLanguageTag)));
    
  }
}
