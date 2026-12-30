using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("Description")]
public class InvoiceLine : EntityBase
{
    public InvoiceLine(Session session) : base(session) { }

    Invoice invoiceValue;
    [Association("Invoice-Lines")]
    public Invoice Invoice
    {
        get => invoiceValue;
        set => SetPropertyValue(nameof(Invoice), ref invoiceValue, value);
    }
    string descriptionValue;
    [RuleRequiredField]
    public string Description
    {
        get => descriptionValue;
        set => SetPropertyValue(nameof(Description), ref descriptionValue, value);
    }
    int quantityValue;
    public int Quantity
    {
        get => quantityValue;
        set => SetPropertyValue(nameof(Quantity), ref quantityValue, value);
    }
    decimal unitPriceValue;
    public decimal UnitPrice
    {
        get => unitPriceValue;
        set => SetPropertyValue(nameof(UnitPrice), ref unitPriceValue, value);
    }
    [PersistentAlias("Quantity * UnitPrice")]
    public decimal Amount => Convert.ToDecimal(EvaluateAlias(nameof(Amount)) ?? 0m);
}
