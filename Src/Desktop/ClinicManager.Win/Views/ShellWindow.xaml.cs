using System.Windows;
using ClinicManager.Core.Models;
using ClinicManager.Presentation.ViewModels;
using ClinicManager.Win.ViewModels;

namespace ClinicManager.Win.Views;

public partial class ShellWindow : Window
{
    public ShellWindow()
    {
        InitializeComponent();
        DataContext = new ShellWindowViewModel(
            new MainViewModel(new Clinic("Your Clinic")));
    }
}
