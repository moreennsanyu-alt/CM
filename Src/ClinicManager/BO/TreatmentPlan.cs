using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("Title")]
public class TreatmentPlan : EntityBase
{
    public TreatmentPlan(Session session) : base(session) { }

    string titleValue;
    [RuleRequiredField]
    public string Title
    {
        get => titleValue;
        set => SetPropertyValue(nameof(Title), ref titleValue, value);
    }
    Patient patientValue;
    [RuleRequiredField]
    [Association("Patient-TreatmentPlans")]
    public Patient Patient
    {
        get => patientValue;
        set => SetPropertyValue(nameof(Patient), ref patientValue, value);
    }
    Consultation consultationValue;
    [Association("Consultation-TreatmentPlans")]
    public Consultation Consultation
    {
        get => consultationValue;
        set => SetPropertyValue(nameof(Consultation), ref consultationValue, value);
    }
    DateTime startDateValue;
    public DateTime StartDate
    {
        get => startDateValue;
        set => SetPropertyValue(nameof(StartDate), ref startDateValue, value);
    }
    DateTime endDateValue;
    public DateTime EndDate
    {
        get => endDateValue;
        set => SetPropertyValue(nameof(EndDate), ref endDateValue, value);
    }
    TreatmentStatus statusValue;
    public TreatmentStatus Status
    {
        get => statusValue;
        set => SetPropertyValue(nameof(Status), ref statusValue, value);
    }
    string goalsValue;
    [Size(SizeAttribute.Unlimited)]
    public string Goals
    {
        get => goalsValue;
        set => SetPropertyValue(nameof(Goals), ref goalsValue, value);
    }
    [Association("TreatmentPlan-Sessions"), Aggregated]
    public XPCollection<TreatmentSession> Sessions => GetCollection<TreatmentSession>(nameof(Sessions));
}
