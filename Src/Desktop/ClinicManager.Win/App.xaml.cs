using System.Windows;
using System.Globalization;
using System.Windows;
using System.Windows.Markup;

namespace ClinicManager.Win;

public partial class App : CMApplication 
{ 
  protected override void OnStartup(StartupEventArgs e)
  {
        SetupCulture();
    
        base.OnStartup(e);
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
