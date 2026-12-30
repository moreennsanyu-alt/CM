using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("TakenOn")]
public class VitalSign : EntityBase
{
    public VitalSign(Session session) : base(session) { }

    Consultation consultationValue;
    [Association("Consultation-VitalSigns")]
    public Consultation Consultation
    {
        get => consultationValue;
        set => SetPropertyValue(nameof(Consultation), ref consultationValue, value);
    }
    DateTime takenOnValue;
    public DateTime TakenOn
    {
        get => takenOnValue;
        set => SetPropertyValue(nameof(TakenOn), ref takenOnValue, value);
    }
    decimal temperatureCValue;
    public decimal TemperatureC
    {
        get => temperatureCValue;
        set => SetPropertyValue(nameof(TemperatureC), ref temperatureCValue, value);
    }
    int systolicValue;
    public int Systolic
    {
        get => systolicValue;
        set => SetPropertyValue(nameof(Systolic), ref systolicValue, value);
    }
    int diastolicValue;
    public int Diastolic
    {
        get => diastolicValue;
        set => SetPropertyValue(nameof(Diastolic), ref diastolicValue, value);
    }
    int pulseValue;
    public int Pulse
    {
        get => pulseValue;
        set => SetPropertyValue(nameof(Pulse), ref pulseValue, value);
    }
    decimal weightKgValue;
    public decimal WeightKg
    {
        get => weightKgValue;
        set => SetPropertyValue(nameof(WeightKg), ref weightKgValue, value);
    }
    decimal heightCmValue;
    public decimal HeightCm
    {
        get => heightCmValue;
        set => SetPropertyValue(nameof(HeightCm), ref heightCmValue, value);
    }
    int oxygenSaturationValue;
    public int OxygenSaturation
    {
        get => oxygenSaturationValue;
        set => SetPropertyValue(nameof(OxygenSaturation), ref oxygenSaturationValue, value);
    }
}
