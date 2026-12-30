using System;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;

namespace ClinicManager.BO;

[DomainComponent]
public class AccountStatementNPO : NonPersistentBaseObject
{
    public string AccountNumber { get; set; }
    public string Owner { get; set; }
    public int Beneficiaries { get; set; }
    public decimal Deposits { get; set; }
    public decimal Charges { get; set; }
    public decimal Balance { get; set; }
}
