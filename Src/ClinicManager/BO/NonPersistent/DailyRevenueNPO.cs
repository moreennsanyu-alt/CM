using System;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;

namespace ClinicManager.BO;

[DomainComponent]
public class DailyRevenueNPO : NonPersistentBaseObject
{
    public DateTime Date { get; set; }
    public decimal Cash { get; set; }
    public decimal MobileMoney { get; set; }
    public decimal CreditCard { get; set; }
    public decimal PayPal { get; set; }
    public decimal Total { get; set; }
}
