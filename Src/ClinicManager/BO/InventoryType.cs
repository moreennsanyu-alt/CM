using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("Name")]
public class InventoryType : EntityBase
{
    public InventoryType(Session session) : base(session) { }

    string nameValue;
    [RuleRequiredField]
    public string Name
    {
        get => nameValue;
        set => SetPropertyValue(nameof(Name), ref nameValue, value);
    }
    string descriptionValue;
    public string Description
    {
        get => descriptionValue;
        set => SetPropertyValue(nameof(Description), ref descriptionValue, value);
    }
    [Association("InventoryType-Drugs")]
    public XPCollection<Drug> Drugs => GetCollection<Drug>(nameof(Drugs));
    [Association("InventoryType-Items")]
    public XPCollection<InventoryItem> Items => GetCollection<InventoryItem>(nameof(Items));
}
