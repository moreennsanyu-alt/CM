using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("FullName")]
public class Patient : EntityBase
{
    public Patient(Session session) : base(session) { }

    string patientNumberValue;
    [RuleRequiredField]
    public string PatientNumber
    {
        get => patientNumberValue;
        set => SetPropertyValue(nameof(PatientNumber), ref patientNumberValue, value);
    }
    string firstNameValue;
    [RuleRequiredField]
    public string FirstName
    {
        get => firstNameValue;
        set => SetPropertyValue(nameof(FirstName), ref firstNameValue, value);
    }
    string lastNameValue;
    [RuleRequiredField]
    public string LastName
    {
        get => lastNameValue;
        set => SetPropertyValue(nameof(LastName), ref lastNameValue, value);
    }
    DateTime dateOfBirthValue;
    public DateTime DateOfBirth
    {
        get => dateOfBirthValue;
        set => SetPropertyValue(nameof(DateOfBirth), ref dateOfBirthValue, value);
    }
    Gender genderValue;
    public Gender Gender
    {
        get => genderValue;
        set => SetPropertyValue(nameof(Gender), ref genderValue, value);
    }
    string nationalIdValue;
    public string NationalId
    {
        get => nationalIdValue;
        set => SetPropertyValue(nameof(NationalId), ref nationalIdValue, value);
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
    string addressValue;
    public string Address
    {
        get => addressValue;
        set => SetPropertyValue(nameof(Address), ref addressValue, value);
    }
    string bloodGroupValue;
    public string BloodGroup
    {
        get => bloodGroupValue;
        set => SetPropertyValue(nameof(BloodGroup), ref bloodGroupValue, value);
    }
    string emergencyContactValue;
    public string EmergencyContact
    {
        get => emergencyContactValue;
        set => SetPropertyValue(nameof(EmergencyContact), ref emergencyContactValue, value);
    }
    string emergencyPhoneValue;
    public string EmergencyPhone
    {
        get => emergencyPhoneValue;
        set => SetPropertyValue(nameof(EmergencyPhone), ref emergencyPhoneValue, value);
    }
    InsuranceProvider insurerValue;
    [Association("InsuranceProvider-Patients")]
    public InsuranceProvider Insurer
    {
        get => insurerValue;
        set => SetPropertyValue(nameof(Insurer), ref insurerValue, value);
    }
    string policyNumberValue;
    public string PolicyNumber
    {
        get => policyNumberValue;
        set => SetPropertyValue(nameof(PolicyNumber), ref policyNumberValue, value);
    }
    [Association("Patient-Allergies"), Aggregated]
    public XPCollection<Allergy> Allergies => GetCollection<Allergy>(nameof(Allergies));
    [Association("Patient-Appointments")]
    public XPCollection<Appointment> Appointments => GetCollection<Appointment>(nameof(Appointments));
    [Association("Patient-Consultations")]
    public XPCollection<Consultation> Consultations => GetCollection<Consultation>(nameof(Consultations));
    [Association("Patient-Invoices")]
    public XPCollection<Invoice> Invoices => GetCollection<Invoice>(nameof(Invoices));
    [Association("Patient-Visits")]
    public XPCollection<Visit> Visits => GetCollection<Visit>(nameof(Visits));
    [Association("Patient-OwnedAccounts")]
    public XPCollection<PatientAccount> OwnedAccounts => GetCollection<PatientAccount>(nameof(OwnedAccounts));
    [Association("Patient-Memberships")]
    public XPCollection<AccountBeneficiary> Memberships => GetCollection<AccountBeneficiary>(nameof(Memberships));
    [Association("Patient-TreatmentPlans")]
    public XPCollection<TreatmentPlan> TreatmentPlans => GetCollection<TreatmentPlan>(nameof(TreatmentPlans));
    [PersistentAlias("Concat([FirstName], ' ', [LastName])")]
    public string FullName => (string)EvaluateAlias(nameof(FullName));
}
