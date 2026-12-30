using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("ScheduledOn")]
public class TreatmentSession : EntityBase
{
    public TreatmentSession(Session session) : base(session) { }

    TreatmentPlan planValue;
    [Association("TreatmentPlan-Sessions")]
    public TreatmentPlan Plan
    {
        get => planValue;
        set => SetPropertyValue(nameof(Plan), ref planValue, value);
    }
    TreatmentType treatmentTypeValue;
    [RuleRequiredField]
    [Association("TreatmentType-Sessions")]
    public TreatmentType TreatmentType
    {
        get => treatmentTypeValue;
        set => SetPropertyValue(nameof(TreatmentType), ref treatmentTypeValue, value);
    }
    Doctor performedByValue;
    [Association("Doctor-Sessions")]
    public Doctor PerformedBy
    {
        get => performedByValue;
        set => SetPropertyValue(nameof(PerformedBy), ref performedByValue, value);
    }
    Visit visitValue;
    [Association("Visit-TreatmentSessions")]
    public Visit Visit
    {
        get => visitValue;
        set => SetPropertyValue(nameof(Visit), ref visitValue, value);
    }
    DateTime scheduledOnValue;
    public DateTime ScheduledOn
    {
        get => scheduledOnValue;
        set => SetPropertyValue(nameof(ScheduledOn), ref scheduledOnValue, value);
    }
    bool isCompletedValue;
    public bool IsCompleted
    {
        get => isCompletedValue;
        set => SetPropertyValue(nameof(IsCompleted), ref isCompletedValue, value);
    }
    string notesValue;
    [Size(SizeAttribute.Unlimited)]
    public string Notes
    {
        get => notesValue;
        set => SetPropertyValue(nameof(Notes), ref notesValue, value);
    }
}
