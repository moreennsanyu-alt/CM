using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("Name")]
public class InventoryItem : EntityBase
{
    public InventoryItem(Session session) : base(session) { }

    string nameValue;
    [RuleRequiredField]
    public string Name
    {
        get => nameValue;
        set => SetPropertyValue(nameof(Name), ref nameValue, value);
    }
    InventoryType inventoryTypeValue;
    [Association("InventoryType-Items")]
    public InventoryType InventoryType
    {
        get => inventoryTypeValue;
        set => SetPropertyValue(nameof(InventoryType), ref inventoryTypeValue, value);
    }
    string unitValue;
    public string Unit
    {
        get => unitValue;
        set => SetPropertyValue(nameof(Unit), ref unitValue, value);
    }
    int quantityOnHandValue;
    public int QuantityOnHand
    {
        get => quantityOnHandValue;
        set => SetPropertyValue(nameof(QuantityOnHand), ref quantityOnHandValue, value);
    }
    int reorderLevelValue;
    public int ReorderLevel
    {
        get => reorderLevelValue;
        set => SetPropertyValue(nameof(ReorderLevel), ref reorderLevelValue, value);
    }
}
