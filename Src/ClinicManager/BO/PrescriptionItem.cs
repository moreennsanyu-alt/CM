using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("Dosage")]
public class PrescriptionItem : EntityBase
{
    public PrescriptionItem(Session session) : base(session) { }

    Prescription prescriptionValue;
    [Association("Prescription-Items")]
    public Prescription Prescription
    {
        get => prescriptionValue;
        set => SetPropertyValue(nameof(Prescription), ref prescriptionValue, value);
    }
    Drug drugValue;
    [RuleRequiredField]
    [Association("Drug-PrescriptionItems")]
    public Drug Drug
    {
        get => drugValue;
        set => SetPropertyValue(nameof(Drug), ref drugValue, value);
    }
    int quantityDispensedValue;
    public int QuantityDispensed
    {
        get => quantityDispensedValue;
        set => SetPropertyValue(nameof(QuantityDispensed), ref quantityDispensedValue, value);
    }
    string dosageValue;
    public string Dosage
    {
        get => dosageValue;
        set => SetPropertyValue(nameof(Dosage), ref dosageValue, value);
    }
    string frequencyValue;
    public string Frequency
    {
        get => frequencyValue;
        set => SetPropertyValue(nameof(Frequency), ref frequencyValue, value);
    }
    int durationDaysValue;
    public int DurationDays
    {
        get => durationDaysValue;
        set => SetPropertyValue(nameof(DurationDays), ref durationDaysValue, value);
    }
    int quantityValue;
    public int Quantity
    {
        get => quantityValue;
        set => SetPropertyValue(nameof(Quantity), ref quantityValue, value);
    }
}
