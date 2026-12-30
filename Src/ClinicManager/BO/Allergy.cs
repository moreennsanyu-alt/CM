using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("Substance")]
public class Allergy : EntityBase
{
    public Allergy(Session session) : base(session) { }

    Patient patientValue;
    [Association("Patient-Allergies")]
    public Patient Patient
    {
        get => patientValue;
        set => SetPropertyValue(nameof(Patient), ref patientValue, value);
    }
    string substanceValue;
    [RuleRequiredField]
    public string Substance
    {
        get => substanceValue;
        set => SetPropertyValue(nameof(Substance), ref substanceValue, value);
    }
    Severity severityValue;
    public Severity Severity
    {
        get => severityValue;
        set => SetPropertyValue(nameof(Severity), ref severityValue, value);
    }
    string reactionValue;
    public string Reaction
    {
        get => reactionValue;
        set => SetPropertyValue(nameof(Reaction), ref reactionValue, value);
    }
}
