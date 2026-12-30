using System;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;

namespace ClinicManager.BO;

[DomainComponent]
public class ClinicKpiNPO : NonPersistentBaseObject
{
    public string Indicator { get; set; }
    public decimal Value { get; set; }
    public string Period { get; set; }
}
