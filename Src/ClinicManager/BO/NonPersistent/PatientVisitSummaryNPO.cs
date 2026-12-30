using System;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;

namespace ClinicManager.BO;

[DomainComponent]
public class PatientVisitSummaryNPO : NonPersistentBaseObject
{
    public string Patient { get; set; }
    public int Visits { get; set; }
    public DateTime LastVisit { get; set; }
    public string LastReason { get; set; }
}
