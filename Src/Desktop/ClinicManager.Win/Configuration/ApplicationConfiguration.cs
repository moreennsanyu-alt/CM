namespace ClinicManager.Win.Configuration;

public sealed class ApplicationConfiguration
{
    public const string SectionName = "Application";

    // Sample settings: replace with your own
    public string Name { get; set; } = string.Empty;

    public string LogDirectory { get; set; } = string.Empty;

    public int TimeoutSeconds { get; set; } = 30;

    public string ApiBaseUrl { get; set; } = "";
}
