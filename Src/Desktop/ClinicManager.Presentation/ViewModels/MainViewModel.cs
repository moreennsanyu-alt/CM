using ClinicManager.Core.Models;

namespace ClinicManager.Presentation.ViewModels;

public sealed class MainViewModel
{
    public MainViewModel(Clinic clinic)
    {
        ArgumentNullException.ThrowIfNull(clinic);
        WelcomeMessage = $"Welcome to {clinic.Name}";
    }

    public string WelcomeMessage { get; }
}
