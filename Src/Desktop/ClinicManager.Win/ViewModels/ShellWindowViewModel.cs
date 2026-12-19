using ClinicManager.Presentation.ViewModels;

namespace ClinicManager.Win.ViewModels;

public sealed class ShellWindowViewModel(MainViewModel mainViewModel)
{
    public string Title => "Clinic Manager";

    public MainViewModel MainViewModel { get; } =
        mainViewModel ?? throw new ArgumentNullException(nameof(mainViewModel));
}
