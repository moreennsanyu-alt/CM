using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("OrderedOn")]
public class LabOrder : EntityBase
{
    public LabOrder(Session session) : base(session) { }

    Consultation consultationValue;
    [Association("Consultation-LabOrders")]
    public Consultation Consultation
    {
        get => consultationValue;
        set => SetPropertyValue(nameof(Consultation), ref consultationValue, value);
    }
    Visit visitValue;
    [Association("Visit-LabOrders")]
    public Visit Visit
    {
        get => visitValue;
        set => SetPropertyValue(nameof(Visit), ref visitValue, value);
    }
    LabTest testValue;
    [RuleRequiredField]
    [Association("LabTest-Orders")]
    public LabTest Test
    {
        get => testValue;
        set => SetPropertyValue(nameof(Test), ref testValue, value);
    }
    LabStatus statusValue;
    public LabStatus Status
    {
        get => statusValue;
        set => SetPropertyValue(nameof(Status), ref statusValue, value);
    }
    DateTime orderedOnValue;
    public DateTime OrderedOn
    {
        get => orderedOnValue;
        set => SetPropertyValue(nameof(OrderedOn), ref orderedOnValue, value);
    }
    DateTime completedOnValue;
    public DateTime CompletedOn
    {
        get => completedOnValue;
        set => SetPropertyValue(nameof(CompletedOn), ref completedOnValue, value);
    }
    string resultValue;
    [Size(SizeAttribute.Unlimited)]
    public string Result
    {
        get => resultValue;
        set => SetPropertyValue(nameof(Result), ref resultValue, value);
    }
    bool isAbnormalValue;
    public bool IsAbnormal
    {
        get => isAbnormalValue;
        set => SetPropertyValue(nameof(IsAbnormal), ref isAbnormalValue, value);
    }
}
