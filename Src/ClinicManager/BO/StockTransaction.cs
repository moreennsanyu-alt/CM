using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("TransactionDate")]
public class StockTransaction : EntityBase
{
    public StockTransaction(Session session) : base(session) { }

    StockBatch batchValue;
    [Association("StockBatch-Transactions")]
    public StockBatch Batch
    {
        get => batchValue;
        set => SetPropertyValue(nameof(Batch), ref batchValue, value);
    }
    StockTransactionType transactionTypeValue;
    public StockTransactionType TransactionType
    {
        get => transactionTypeValue;
        set => SetPropertyValue(nameof(TransactionType), ref transactionTypeValue, value);
    }
    int quantityValue;
    public int Quantity
    {
        get => quantityValue;
        set => SetPropertyValue(nameof(Quantity), ref quantityValue, value);
    }
    DateTime transactionDateValue;
    public DateTime TransactionDate
    {
        get => transactionDateValue;
        set => SetPropertyValue(nameof(TransactionDate), ref transactionDateValue, value);
    }
    string referenceValue;
    public string Reference
    {
        get => referenceValue;
        set => SetPropertyValue(nameof(Reference), ref referenceValue, value);
    }
}
