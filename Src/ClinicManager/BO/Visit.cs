using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("VisitNumber")]
public class Visit : EntityBase
{
    public Visit(Session session) : base(session) { }

    string visitNumberValue;
    [RuleRequiredField]
    public string VisitNumber
    {
        get => visitNumberValue;
        set => SetPropertyValue(nameof(VisitNumber), ref visitNumberValue, value);
    }
    Patient patientValue;
    [RuleRequiredField]
    [Association("Patient-Visits")]
    public Patient Patient
    {
        get => patientValue;
        set => SetPropertyValue(nameof(Patient), ref patientValue, value);
    }
    DateTime visitDateValue;
    public DateTime VisitDate
    {
        get => visitDateValue;
        set => SetPropertyValue(nameof(VisitDate), ref visitDateValue, value);
    }
    VisitReason reasonValue;
    public VisitReason Reason
    {
        get => reasonValue;
        set => SetPropertyValue(nameof(Reason), ref reasonValue, value);
    }
    Appointment appointmentValue;
    [Association("Appointment-Visits")]
    public Appointment Appointment
    {
        get => appointmentValue;
        set => SetPropertyValue(nameof(Appointment), ref appointmentValue, value);
    }
    string notesValue;
    [Size(SizeAttribute.Unlimited)]
    public string Notes
    {
        get => notesValue;
        set => SetPropertyValue(nameof(Notes), ref notesValue, value);
    }
    [Association("Visit-Consultations")]
    public XPCollection<Consultation> Consultations => GetCollection<Consultation>(nameof(Consultations));
    [Association("Visit-PrescriptionsFilled")]
    public XPCollection<Prescription> PrescriptionsFilled => GetCollection<Prescription>(nameof(PrescriptionsFilled));
    [Association("Visit-LabOrders")]
    public XPCollection<LabOrder> LabOrders => GetCollection<LabOrder>(nameof(LabOrders));
    [Association("Visit-TreatmentSessions")]
    public XPCollection<TreatmentSession> TreatmentSessions => GetCollection<TreatmentSession>(nameof(TreatmentSessions));
}
