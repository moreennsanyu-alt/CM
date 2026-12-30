using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[RuleCombinationOfPropertiesIsUnique("UniqueBeneficiary", DefaultContexts.Save, "Account, Patient")]
[XafDefaultProperty("AddedOn")]
public class AccountBeneficiary : EntityBase
{
    public AccountBeneficiary(Session session) : base(session) { }

    PatientAccount accountValue;
    [Association("PatientAccount-Beneficiaries")]
    public PatientAccount Account
    {
        get => accountValue;
        set => SetPropertyValue(nameof(Account), ref accountValue, value);
    }
    Patient patientValue;
    [RuleRequiredField]
    [Association("Patient-Memberships")]
    public Patient Patient
    {
        get => patientValue;
        set => SetPropertyValue(nameof(Patient), ref patientValue, value);
    }
    Relationship relationshipValue;
    public Relationship Relationship
    {
        get => relationshipValue;
        set => SetPropertyValue(nameof(Relationship), ref relationshipValue, value);
    }
    DateTime addedOnValue;
    public DateTime AddedOn
    {
        get => addedOnValue;
        set => SetPropertyValue(nameof(AddedOn), ref addedOnValue, value);
    }
    bool isActiveValue;
    public bool IsActive
    {
        get => isActiveValue;
        set => SetPropertyValue(nameof(IsActive), ref isActiveValue, value);
    }
}
