using ClinicManager.Core.Models;

namespace ClinicManager.Core.Tests;

[TestClass]
public sealed class ClinicTests
{
    [TestMethod]
    public void Constructor_TrimsClinicName()
    {
        var clinic = new Clinic("  Northside Clinic  ");

        Assert.AreEqual("Northside Clinic", clinic.Name);
    }

    [TestMethod]
    public void Constructor_RejectsMissingClinicName()
    {
        Assert.ThrowsExactly<ArgumentException>(() => new Clinic(" "));
    }
}
