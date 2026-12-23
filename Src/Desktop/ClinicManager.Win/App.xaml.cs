using System.Globalization;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using ClinicManager.Win.Configuration;
using ClinicManager.Win.Views;
using DryIoc;
using DryIoc.Microsoft.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Prism.DryIoc;
using Prism.Ioc;
using Prism.Regions;
using Container = DryIoc.Container;
using Microsoft.Extensions.Logging;
using Serilog;

namespace ClinicManager.Win;

public partial class App : CMApplication
{
    private static readonly ServiceCollection Services = new();
    
    static App()
    {
        ProfileOptimization.SetProfileRoot(AppContext.BaseDirectory);
        ProfileOptimization.StartProfile("Startup.Profile");

        // ApplicationThemeHelper.ApplicationThemeName = Theme.Win11LightName;

        Services.AddApplicationConfiguration(
        Environment.GetCommandLineArgs().Skip(1).ToArray(),
        config =>
        {
            // Relative paths are resolved against the app folder
            config.LogDirectory = Path.Combine(
                AppContext.BaseDirectory,
                string.IsNullOrWhiteSpace(config.LogDirectory) ? "Log" : config.LogDirectory);

            config.TimeoutSeconds = Math.Max(config.TimeoutSeconds, 5);
        });

    using var provider = Services.BuildServiceProvider();
    var settings = provider.GetRequiredService<ApplicationConfiguration>();

    Log.Logger = new LoggerConfiguration()
        .MinimumLevel.Debug()
        .WriteTo.Debug()
        .WriteTo.File(
            Path.Combine(settings.LogDirectory, "log-.txt"),
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 30)
        .CreateLogger();

        PreloadThemes();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void PreloadThemes()
    {
        // SplashScreenManager.CreateThemed().ShowOnStartup();
        //  ApplicationThemeHelper.Preload(PreloadCategories.Grid, PreloadCategories.LayoutControl);
    }

    protected override Window CreateShell() => Container.Resolve<ShellWindow>();

    protected override void OnStartup(StartupEventArgs e)
    {
        SetupCulture();

        base.OnStartup(e);
    }

    protected override void OnInitialized()
    {
        var result = ButtonResult.None;
    Container.Resolve<IDialogService>()
             .ShowDialog(nameof(LoginView), null, r => result = r.Result);

    if (result != ButtonResult.OK)
    {
        Shutdown();
        return;
    }
        
        base.OnInitialized();

        var regions = Container.Resolve<IRegionManager>();
        regions.RequestNavigate(RegionNames.Content, nameof(MainView));
    }

    /// <summary>
    /// Prism's DryIoc container with the Microsoft.Extensions.DependencyInjection adapter,
    /// so anything registered on an IServiceCollection (HttpClientFactory, logging, options...) is resolvable by Prism too.
    /// </summary>
    protected override IContainerExtension CreateContainerExtension()
    {
        ConfigureServices(Services);

        var container = new Container(CreateContainerRules()).WithDependencyInjectionAdapter(
            services
        );

        return new DryIocContainerExtension(container);
    }

    private static void ConfigureServices(IServiceCollection services)
{
    services.AddLogging(builder =>
    {
        builder.ClearProviders();
        builder.SetMinimumLevel(LogLevel.Debug);
        builder.AddSerilog(Log.Logger);
    });

    services.AddSingleton(sp =>
    {
        var url = sp.GetRequiredService<ApplicationConfiguration>().ApiBaseUrl;
        if (string.IsNullOrWhiteSpace(url))
            throw new InvalidOperationException("ApiBaseUrl is not configured.");

        return new JsonApiClient(url);
    });
    }

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        containerRegistry.Register<ShellWindow>();
        containerRegistry.RegisterForNavigation<MainView, MainViewModel>();
        containerRegistry.RegisterSingleton<IAuthService, AuthService>();
        containerRegistry.RegisterDialog<LoginView, LoginViewModel>();
        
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
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(culture.IetfLanguageTag))
        );
    }

    protected override void OnExit(ExitEventArgs e)
{
    Log.CloseAndFlush();
    base.OnExit(e);
    }
}
