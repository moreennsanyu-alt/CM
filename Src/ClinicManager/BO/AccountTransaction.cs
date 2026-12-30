using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("Reference")]
public class AccountTransaction : EntityBase
{
    public AccountTransaction(Session session) : base(session) { }

    PatientAccount accountValue;
    [Association("PatientAccount-Transactions")]
    public PatientAccount Account
    {
        get => accountValue;
        set => SetPropertyValue(nameof(Account), ref accountValue, value);
    }
    DateTime transactionDateValue;
    public DateTime TransactionDate
    {
        get => transactionDateValue;
        set => SetPropertyValue(nameof(TransactionDate), ref transactionDateValue, value);
    }
    AccountTransactionType transactionTypeValue;
    public AccountTransactionType TransactionType
    {
        get => transactionTypeValue;
        set => SetPropertyValue(nameof(TransactionType), ref transactionTypeValue, value);
    }
    decimal amountValue;
    public decimal Amount
    {
        get => amountValue;
        set => SetPropertyValue(nameof(Amount), ref amountValue, value);
    }
    string referenceValue;
    public string Reference
    {
        get => referenceValue;
        set => SetPropertyValue(nameof(Reference), ref referenceValue, value);
    }
    Invoice invoiceValue;
    [Association("Invoice-AccountTransactions")]
    public Invoice Invoice
    {
        get => invoiceValue;
        set => SetPropertyValue(nameof(Invoice), ref invoiceValue, value);
    }
}
