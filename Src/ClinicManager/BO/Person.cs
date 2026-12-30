using System;
using DevExpress.Xpo;

namespace ClinicManager.BO;

[NonPersistent]
public abstract class Person : Party
{
    protected Person(Session session) : base(session) { }

    private string title;
    public string Title
    {
        get => title;
        set => SetPropertyValue(nameof(Title), ref title, value);
    }

    private string firstName;
    public string FirstName
    {
        get => firstName;
        set => SetPropertyValue(nameof(FirstName), ref firstName, value);
    }

    private string middleName;
    public string MiddleName
    {
        get => middleName;
        set => SetPropertyValue(nameof(MiddleName), ref middleName, value);
    }

    private string lastName;
    public string LastName
    {
        get => lastName;
        set => SetPropertyValue(nameof(LastName), ref lastName, value);
    }

    private DateTime? birthday;
    public DateTime? Birthday
    {
        get => birthday;
        set => SetPropertyValue(nameof(Birthday), ref birthday, value);
    }

    public int? Age
    {
        get
        {
            if (Birthday is not DateTime date) return null;
            var today = DateTime.Today;
            var age = today.Year - date.Year;
            return date.Date > today.AddYears(-age) ? age - 1 : age;
        }
    }
}
