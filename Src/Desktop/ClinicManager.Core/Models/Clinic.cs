namespace ClinicManager.Core.Models;

public sealed class Clinic
{
    public Clinic(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A clinic name is required.", nameof(name));
        }

        Name = name.Trim();
    }

    public string Name { get; }
}
