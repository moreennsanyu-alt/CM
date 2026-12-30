using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("ChiefComplaint")]
public class Consultation : EntityBase
{
    public Consultation(Session session) : base(session) { }

    Patient patientValue;
    [RuleRequiredField]
    [Association("Patient-Consultations")]
    public Patient Patient
    {
        get => patientValue;
        set => SetPropertyValue(nameof(Patient), ref patientValue, value);
    }
    Doctor doctorValue;
    [RuleRequiredField]
    [Association("Doctor-Consultations")]
    public Doctor Doctor
    {
        get => doctorValue;
        set => SetPropertyValue(nameof(Doctor), ref doctorValue, value);
    }
    Appointment appointmentValue;
    [Association("Appointment-Consultations")]
    public Appointment Appointment
    {
        get => appointmentValue;
        set => SetPropertyValue(nameof(Appointment), ref appointmentValue, value);
    }
    DateTime visitDateValue;
    public DateTime VisitDate
    {
        get => visitDateValue;
        set => SetPropertyValue(nameof(VisitDate), ref visitDateValue, value);
    }
    string chiefComplaintValue;
    public string ChiefComplaint
    {
        get => chiefComplaintValue;
        set => SetPropertyValue(nameof(ChiefComplaint), ref chiefComplaintValue, value);
    }
    string examinationNotesValue;
    [Size(SizeAttribute.Unlimited)]
    public string ExaminationNotes
    {
        get => examinationNotesValue;
        set => SetPropertyValue(nameof(ExaminationNotes), ref examinationNotesValue, value);
    }
    string managementNotesValue;
    [Size(SizeAttribute.Unlimited)]
    public string ManagementNotes
    {
        get => managementNotesValue;
        set => SetPropertyValue(nameof(ManagementNotes), ref managementNotesValue, value);
    }
    Visit visitValue;
    [Association("Visit-Consultations")]
    public Visit Visit
    {
        get => visitValue;
        set => SetPropertyValue(nameof(Visit), ref visitValue, value);
    }
    DateTime followUpDateValue;
    public DateTime FollowUpDate
    {
        get => followUpDateValue;
        set => SetPropertyValue(nameof(FollowUpDate), ref followUpDateValue, value);
    }
    [Association("Consultation-Diagnoses"), Aggregated]
    public XPCollection<Diagnosis> Diagnoses => GetCollection<Diagnosis>(nameof(Diagnoses));
    [Association("Consultation-VitalSigns"), Aggregated]
    public XPCollection<VitalSign> VitalSigns => GetCollection<VitalSign>(nameof(VitalSigns));
    [Association("Consultation-Prescriptions")]
    public XPCollection<Prescription> Prescriptions => GetCollection<Prescription>(nameof(Prescriptions));
    [Association("Consultation-LabOrders")]
    public XPCollection<LabOrder> LabOrders => GetCollection<LabOrder>(nameof(LabOrders));
    [Association("Consultation-Invoices")]
    public XPCollection<Invoice> Invoices => GetCollection<Invoice>(nameof(Invoices));
    [Association("Consultation-TreatmentPlans")]
    public XPCollection<TreatmentPlan> TreatmentPlans => GetCollection<TreatmentPlan>(nameof(TreatmentPlans));
}
