using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("Name")]
public class TreatmentType : EntityBase
{
    public TreatmentType(Session session) : base(session) { }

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
    decimal priceValue;
    public decimal Price
    {
        get => priceValue;
        set => SetPropertyValue(nameof(Price), ref priceValue, value);
    }
    [Association("TreatmentType-Sessions")]
    public XPCollection<TreatmentSession> Sessions => GetCollection<TreatmentSession>(nameof(Sessions));
}
