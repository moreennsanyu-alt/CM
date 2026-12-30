using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("Name")]
public class InsuranceProvider : EntityBase
{
    public InsuranceProvider(Session session) : base(session) { }

    string nameValue;
    [RuleRequiredField]
    public string Name
    {
        get => nameValue;
        set => SetPropertyValue(nameof(Name), ref nameValue, value);
    }
    string contactPersonValue;
    public string ContactPerson
    {
        get => contactPersonValue;
        set => SetPropertyValue(nameof(ContactPerson), ref contactPersonValue, value);
    }
    string phoneValue;
    public string Phone
    {
        get => phoneValue;
        set => SetPropertyValue(nameof(Phone), ref phoneValue, value);
    }
    string emailValue;
    public string Email
    {
        get => emailValue;
        set => SetPropertyValue(nameof(Email), ref emailValue, value);
    }
    decimal coveragePercentValue;
    public decimal CoveragePercent
    {
        get => coveragePercentValue;
        set => SetPropertyValue(nameof(CoveragePercent), ref coveragePercentValue, value);
    }
    [Association("InsuranceProvider-Patients")]
    public XPCollection<Patient> Patients => GetCollection<Patient>(nameof(Patients));
}
