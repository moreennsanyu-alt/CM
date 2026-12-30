using System;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;

namespace ClinicManager.BO;

[DomainComponent]
public class ExpiringDrugNPO : NonPersistentBaseObject
{
    public string Drug { get; set; }
    public string BatchNumber { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int DaysLeft { get; set; }
    public int Quantity { get; set; }
    public decimal ValueAtRisk { get; set; }
}
