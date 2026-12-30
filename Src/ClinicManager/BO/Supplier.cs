using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("Name")]
public class Supplier : EntityBase
{
    public Supplier(Session session) : base(session) { }

    string nameValue;
    [RuleRequiredField]
    public string Name
    {
        get => nameValue;
        set => SetPropertyValue(nameof(Name), ref nameValue, value);
    }
    string phoneValue;
    public string Phone
    {
        get => phoneValue;
        set => SetPropertyValue(nameof(Phone), ref phoneValue, value);
    }
    string emailValue;
    public string Email
    {
        get => emailValue;
        set => SetPropertyValue(nameof(Email), ref emailValue, value);
    }
    string addressValue;
    public string Address
    {
        get => addressValue;
        set => SetPropertyValue(nameof(Address), ref addressValue, value);
    }
    [Association("Supplier-Batches")]
    public XPCollection<StockBatch> Batches => GetCollection<StockBatch>(nameof(Batches));
}
