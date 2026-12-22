using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicManager.Win.Configuration;

public static class ConfigurationServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationConfiguration(
        this IServiceCollection services,
        string[] args,
        Action<ApplicationConfiguration>? postConfigure = null
    )
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(args);

        // Later sources override earlier ones
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables()
            .AddCommandLine(args) // highest priority
            .Build();

        var applicationConfiguration = configuration
            .GetSection(ApplicationConfiguration.SectionName)
            .Get<ApplicationConfiguration>()
            ?? new ApplicationConfiguration();

        // Runs after binding, so it overrides every source
        postConfigure?.Invoke(applicationConfiguration);

        services.AddSingleton(configuration);
        services.AddSingleton(applicationConfiguration);

        return services;
    }
}
