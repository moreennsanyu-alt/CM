using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("InvoiceNumber")]
public class Invoice : EntityBase
{
    public Invoice(Session session) : base(session) { }

    string invoiceNumberValue;
    [RuleRequiredField]
    public string InvoiceNumber
    {
        get => invoiceNumberValue;
        set => SetPropertyValue(nameof(InvoiceNumber), ref invoiceNumberValue, value);
    }
    Patient patientValue;
    [RuleRequiredField]
    [Association("Patient-Invoices")]
    public Patient Patient
    {
        get => patientValue;
        set => SetPropertyValue(nameof(Patient), ref patientValue, value);
    }
    Consultation consultationValue;
    [Association("Consultation-Invoices")]
    public Consultation Consultation
    {
        get => consultationValue;
        set => SetPropertyValue(nameof(Consultation), ref consultationValue, value);
    }
    DateTime issuedOnValue;
    public DateTime IssuedOn
    {
        get => issuedOnValue;
        set => SetPropertyValue(nameof(IssuedOn), ref issuedOnValue, value);
    }
    DateTime dueDateValue;
    public DateTime DueDate
    {
        get => dueDateValue;
        set => SetPropertyValue(nameof(DueDate), ref dueDateValue, value);
    }
    InvoiceStatus statusValue;
    public InvoiceStatus Status
    {
        get => statusValue;
        set => SetPropertyValue(nameof(Status), ref statusValue, value);
    }
    PatientAccount accountValue;
    [Association("PatientAccount-Invoices")]
    public PatientAccount Account
    {
        get => accountValue;
        set => SetPropertyValue(nameof(Account), ref accountValue, value);
    }
    [Association("Invoice-Lines"), Aggregated]
    public XPCollection<InvoiceLine> Lines => GetCollection<InvoiceLine>(nameof(Lines));
    [Association("Invoice-Payments"), Aggregated]
    public XPCollection<Payment> Payments => GetCollection<Payment>(nameof(Payments));
    [Association("Invoice-AccountTransactions")]
    public XPCollection<AccountTransaction> AccountTransactions => GetCollection<AccountTransaction>(nameof(AccountTransactions));
    [PersistentAlias("Lines.Sum(Quantity * UnitPrice)")]
    public decimal Total => Convert.ToDecimal(EvaluateAlias(nameof(Total)) ?? 0m);
    [PersistentAlias("Total - Iif(Payments.Count = 0, 0, Payments.Sum(Amount))")]
    public decimal Balance => Convert.ToDecimal(EvaluateAlias(nameof(Balance)) ?? 0m);
}
