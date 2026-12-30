using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("Name")]
public class Room : EntityBase
{
    public Room(Session session) : base(session) { }

    string nameValue;
    [RuleRequiredField]
    public string Name
    {
        get => nameValue;
        set => SetPropertyValue(nameof(Name), ref nameValue, value);
    }
    Department departmentValue;
    [Association("Department-Rooms")]
    public Department Department
    {
        get => departmentValue;
        set => SetPropertyValue(nameof(Department), ref departmentValue, value);
    }
    int capacityValue;
    public int Capacity
    {
        get => capacityValue;
        set => SetPropertyValue(nameof(Capacity), ref capacityValue, value);
    }
    bool isAvailableValue;
    public bool IsAvailable
    {
        get => isAvailableValue;
        set => SetPropertyValue(nameof(IsAvailable), ref isAvailableValue, value);
    }
    [Association("Room-Appointments")]
    public XPCollection<Appointment> Appointments => GetCollection<Appointment>(nameof(Appointments));
}
