using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("Name")]
public class Drug : EntityBase
{
    public Drug(Session session) : base(session) { }

    string codeValue;
    [RuleRequiredField]
    public string Code
    {
        get => codeValue;
        set => SetPropertyValue(nameof(Code), ref codeValue, value);
    }
    DrugCategory categoryValue;
    [Association("DrugCategory-Drugs")]
    public DrugCategory Category
    {
        get => categoryValue;
        set => SetPropertyValue(nameof(Category), ref categoryValue, value);
    }
    InventoryType inventoryTypeValue;
    [Association("InventoryType-Drugs")]
    public InventoryType InventoryType
    {
        get => inventoryTypeValue;
        set => SetPropertyValue(nameof(InventoryType), ref inventoryTypeValue, value);
    }
    bool requiresPrescriptionValue;
    public bool RequiresPrescription
    {
        get => requiresPrescriptionValue;
        set => SetPropertyValue(nameof(RequiresPrescription), ref requiresPrescriptionValue, value);
    }
    string nameValue;
    [RuleRequiredField]
    public string Name
    {
        get => nameValue;
        set => SetPropertyValue(nameof(Name), ref nameValue, value);
    }
    string genericNameValue;
    public string GenericName
    {
        get => genericNameValue;
        set => SetPropertyValue(nameof(GenericName), ref genericNameValue, value);
    }
    string formValue;
    public string Form
    {
        get => formValue;
        set => SetPropertyValue(nameof(Form), ref formValue, value);
    }
    string strengthValue;
    public string Strength
    {
        get => strengthValue;
        set => SetPropertyValue(nameof(Strength), ref strengthValue, value);
    }
    decimal unitPriceValue;
    public decimal UnitPrice
    {
        get => unitPriceValue;
        set => SetPropertyValue(nameof(UnitPrice), ref unitPriceValue, value);
    }
    int reorderLevelValue;
    public int ReorderLevel
    {
        get => reorderLevelValue;
        set => SetPropertyValue(nameof(ReorderLevel), ref reorderLevelValue, value);
    }
    [Association("Drug-Batches"), Aggregated]
    public XPCollection<StockBatch> Batches => GetCollection<StockBatch>(nameof(Batches));
    [Association("Drug-PrescriptionItems")]
    public XPCollection<PrescriptionItem> PrescriptionItems => GetCollection<PrescriptionItem>(nameof(PrescriptionItems));
}
