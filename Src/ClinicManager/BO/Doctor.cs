using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("FullName")]
public class Doctor : EntityBase
{
    public Doctor(Session session) : base(session) { }

    string fullNameValue;
    [RuleRequiredField]
    public string FullName
    {
        get => fullNameValue;
        set => SetPropertyValue(nameof(FullName), ref fullNameValue, value);
    }
    Department departmentValue;
    [Association("Department-Doctors")]
    public Department Department
    {
        get => departmentValue;
        set => SetPropertyValue(nameof(Department), ref departmentValue, value);
    }
    string specialtyValue;
    public string Specialty
    {
        get => specialtyValue;
        set => SetPropertyValue(nameof(Specialty), ref specialtyValue, value);
    }
    string licenseNumberValue;
    [RuleRequiredField]
    public string LicenseNumber
    {
        get => licenseNumberValue;
        set => SetPropertyValue(nameof(LicenseNumber), ref licenseNumberValue, value);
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
    decimal consultationFeeValue;
    public decimal ConsultationFee
    {
        get => consultationFeeValue;
        set => SetPropertyValue(nameof(ConsultationFee), ref consultationFeeValue, value);
    }
    bool isActiveValue;
    public bool IsActive
    {
        get => isActiveValue;
        set => SetPropertyValue(nameof(IsActive), ref isActiveValue, value);
    }
    [Association("Doctor-Appointments")]
    public XPCollection<Appointment> Appointments => GetCollection<Appointment>(nameof(Appointments));
    [Association("Doctor-Consultations")]
    public XPCollection<Consultation> Consultations => GetCollection<Consultation>(nameof(Consultations));
    [Association("Doctor-Sessions")]
    public XPCollection<TreatmentSession> Sessions => GetCollection<TreatmentSession>(nameof(Sessions));
}
