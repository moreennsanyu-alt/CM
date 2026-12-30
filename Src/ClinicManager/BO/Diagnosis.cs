using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("Description")]
public class Diagnosis : EntityBase
{
    public Diagnosis(Session session) : base(session) { }

    Consultation consultationValue;
    [Association("Consultation-Diagnoses")]
    public Consultation Consultation
    {
        get => consultationValue;
        set => SetPropertyValue(nameof(Consultation), ref consultationValue, value);
    }
    string icdCodeValue;
    public string IcdCode
    {
        get => icdCodeValue;
        set => SetPropertyValue(nameof(IcdCode), ref icdCodeValue, value);
    }
    string descriptionValue;
    [RuleRequiredField]
    public string Description
    {
        get => descriptionValue;
        set => SetPropertyValue(nameof(Description), ref descriptionValue, value);
    }
    bool isPrimaryValue;
    public bool IsPrimary
    {
        get => isPrimaryValue;
        set => SetPropertyValue(nameof(IsPrimary), ref isPrimaryValue, value);
    }
}
