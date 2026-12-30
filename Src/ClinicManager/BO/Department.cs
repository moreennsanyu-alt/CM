using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("Name")]
public class Department : EntityBase
{
    public Department(Session session) : base(session) { }

    string nameValue;
    [RuleRequiredField]
    public string Name
    {
        get => nameValue;
        set => SetPropertyValue(nameof(Name), ref nameValue, value);
    }
    string locationValue;
    public string Location
    {
        get => locationValue;
        set => SetPropertyValue(nameof(Location), ref locationValue, value);
    }
    string phoneExtensionValue;
    public string PhoneExtension
    {
        get => phoneExtensionValue;
        set => SetPropertyValue(nameof(PhoneExtension), ref phoneExtensionValue, value);
    }
    [Association("Department-Doctors")]
    public XPCollection<Doctor> Doctors => GetCollection<Doctor>(nameof(Doctors));
    [Association("Department-Rooms")]
    public XPCollection<Room> Rooms => GetCollection<Room>(nameof(Rooms));
}
