using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("Reference")]
public class Payment : EntityBase
{
    public Payment(Session session) : base(session) { }

    Invoice invoiceValue;
    [Association("Invoice-Payments")]
    public Invoice Invoice
    {
        get => invoiceValue;
        set => SetPropertyValue(nameof(Invoice), ref invoiceValue, value);
    }
    DateTime paidOnValue;
    public DateTime PaidOn
    {
        get => paidOnValue;
        set => SetPropertyValue(nameof(PaidOn), ref paidOnValue, value);
    }
    decimal amountValue;
    public decimal Amount
    {
        get => amountValue;
        set => SetPropertyValue(nameof(Amount), ref amountValue, value);
    }
    PaymentMethod methodValue;
    public PaymentMethod Method
    {
        get => methodValue;
        set => SetPropertyValue(nameof(Method), ref methodValue, value);
    }
    string referenceValue;
    public string Reference
    {
        get => referenceValue;
        set => SetPropertyValue(nameof(Reference), ref referenceValue, value);
    }
}
