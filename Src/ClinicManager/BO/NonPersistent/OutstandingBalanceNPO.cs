using System;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;

namespace ClinicManager.BO;

[DomainComponent]
public class OutstandingBalanceNPO : NonPersistentBaseObject
{
    public string Patient { get; set; }
    public string Phone { get; set; }
    public int OpenInvoices { get; set; }
    public decimal Balance { get; set; }
}
