using System;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;

namespace ClinicManager.BO;

[DomainComponent]
public class DoctorWorkloadNPO : NonPersistentBaseObject
{
    public string Doctor { get; set; }
    public string Specialty { get; set; }
    public int Today { get; set; }
    public int Completed { get; set; }
}
