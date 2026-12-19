using ClinicManager.Core.Models;
using ClinicManager.Presentation.ViewModels;
using ClinicManager.Win.ViewModels;

namespace ClinicManager.Win.Tests;

[TestClass]
public sealed class ShellWindowViewModelTests
{
    [TestMethod]
    public void Constructor_ExposesTitleAndMainViewModel()
    {
        var mainViewModel = new MainViewModel(new Clinic("Northside Clinic"));
        var viewModel = new ShellWindowViewModel(mainViewModel);

        Assert.AreEqual("Clinic Manager", viewModel.Title);
        Assert.AreSame(mainViewModel, viewModel.MainViewModel);
    }
}
