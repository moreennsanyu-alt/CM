using ClinicManager.Core.Models;
using ClinicManager.Presentation.ViewModels;

namespace ClinicManager.Presentation.Tests;

[TestClass]
public sealed class MainViewModelTests
{
    [TestMethod]
    public void Constructor_UsesClinicNameInWelcomeMessage()
    {
        var viewModel = new MainViewModel(new Clinic("Northside Clinic"));

        Assert.AreEqual("Welcome to Northside Clinic", viewModel.WelcomeMessage);
    }

    [TestMethod]
    public void Constructor_RejectsNullClinic()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => new MainViewModel(null!));
    }
}
