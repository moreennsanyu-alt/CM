using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("BatchNumber")]
public class StockBatch : EntityBase
{
    public StockBatch(Session session) : base(session) { }

    Drug drugValue;
    [Association("Drug-Batches")]
    public Drug Drug
    {
        get => drugValue;
        set => SetPropertyValue(nameof(Drug), ref drugValue, value);
    }
    Supplier supplierValue;
    [Association("Supplier-Batches")]
    public Supplier Supplier
    {
        get => supplierValue;
        set => SetPropertyValue(nameof(Supplier), ref supplierValue, value);
    }
    string batchNumberValue;
    [RuleRequiredField]
    public string BatchNumber
    {
        get => batchNumberValue;
        set => SetPropertyValue(nameof(BatchNumber), ref batchNumberValue, value);
    }
    DateTime expiryDateValue;
    public DateTime ExpiryDate
    {
        get => expiryDateValue;
        set => SetPropertyValue(nameof(ExpiryDate), ref expiryDateValue, value);
    }
    int quantityOnHandValue;
    public int QuantityOnHand
    {
        get => quantityOnHandValue;
        set => SetPropertyValue(nameof(QuantityOnHand), ref quantityOnHandValue, value);
    }
    decimal costPriceValue;
    public decimal CostPrice
    {
        get => costPriceValue;
        set => SetPropertyValue(nameof(CostPrice), ref costPriceValue, value);
    }
    [Association("StockBatch-Transactions"), Aggregated]
    public XPCollection<StockTransaction> Transactions => GetCollection<StockTransaction>(nameof(Transactions));
}
