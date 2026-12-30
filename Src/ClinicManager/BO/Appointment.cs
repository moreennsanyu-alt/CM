using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("Reason")]
public class Appointment : EntityBase
{
    public Appointment(Session session) : base(session) { }

    Patient patientValue;
    [RuleRequiredField]
    [Association("Patient-Appointments")]
    public Patient Patient
    {
        get => patientValue;
        set => SetPropertyValue(nameof(Patient), ref patientValue, value);
    }
    Doctor doctorValue;
    [RuleRequiredField]
    [Association("Doctor-Appointments")]
    public Doctor Doctor
    {
        get => doctorValue;
        set => SetPropertyValue(nameof(Doctor), ref doctorValue, value);
    }
    Room roomValue;
    [Association("Room-Appointments")]
    public Room Room
    {
        get => roomValue;
        set => SetPropertyValue(nameof(Room), ref roomValue, value);
    }
    DateTime startsOnValue;
    [RuleRequiredField]
    public DateTime StartsOn
    {
        get => startsOnValue;
        set => SetPropertyValue(nameof(StartsOn), ref startsOnValue, value);
    }
    DateTime endsOnValue;
    public DateTime EndsOn
    {
        get => endsOnValue;
        set => SetPropertyValue(nameof(EndsOn), ref endsOnValue, value);
    }
    AppointmentStatus statusValue;
    public AppointmentStatus Status
    {
        get => statusValue;
        set => SetPropertyValue(nameof(Status), ref statusValue, value);
    }
    string reasonValue;
    public string Reason
    {
        get => reasonValue;
        set => SetPropertyValue(nameof(Reason), ref reasonValue, value);
    }
    DateTime checkedInOnValue;
    public DateTime CheckedInOn
    {
        get => checkedInOnValue;
        set => SetPropertyValue(nameof(CheckedInOn), ref checkedInOnValue, value);
    }
    [Association("Appointment-Consultations")]
    public XPCollection<Consultation> Consultations => GetCollection<Consultation>(nameof(Consultations));
    [Association("Appointment-Visits")]
    public XPCollection<Visit> Visits => GetCollection<Visit>(nameof(Visits));
}
