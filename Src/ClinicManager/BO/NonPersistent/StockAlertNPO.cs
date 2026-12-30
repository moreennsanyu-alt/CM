using System;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;

namespace ClinicManager.BO;

[DomainComponent]
public class StockAlertNPO : NonPersistentBaseObject
{
    public string Drug { get; set; }
    public int OnHand { get; set; }
    public int ReorderLevel { get; set; }
    public int Shortfall { get; set; }
}
