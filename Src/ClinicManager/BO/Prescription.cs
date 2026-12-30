using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("IssuedOn")]
public class Prescription : EntityBase
{
    public Prescription(Session session) : base(session) { }

    Consultation consultationValue;
    [Association("Consultation-Prescriptions")]
    public Consultation Consultation
    {
        get => consultationValue;
        set => SetPropertyValue(nameof(Consultation), ref consultationValue, value);
    }
    Visit filledAtVisitValue;
    [Association("Visit-PrescriptionsFilled")]
    public Visit FilledAtVisit
    {
        get => filledAtVisitValue;
        set => SetPropertyValue(nameof(FilledAtVisit), ref filledAtVisitValue, value);
    }
    DateTime issuedOnValue;
    public DateTime IssuedOn
    {
        get => issuedOnValue;
        set => SetPropertyValue(nameof(IssuedOn), ref issuedOnValue, value);
    }
    bool isDispensedValue;
    public bool IsDispensed
    {
        get => isDispensedValue;
        set => SetPropertyValue(nameof(IsDispensed), ref isDispensedValue, value);
    }
    string instructionsValue;
    [Size(SizeAttribute.Unlimited)]
    public string Instructions
    {
        get => instructionsValue;
        set => SetPropertyValue(nameof(Instructions), ref instructionsValue, value);
    }
    [Association("Prescription-Items"), Aggregated]
    public XPCollection<PrescriptionItem> Items => GetCollection<PrescriptionItem>(nameof(Items));
}
