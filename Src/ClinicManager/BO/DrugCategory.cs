using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[XafDefaultProperty("Name")]
public class DrugCategory : EntityBase
{
    public DrugCategory(Session session) : base(session) { }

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
    [Association("DrugCategory-Drugs")]
    public XPCollection<Drug> Drugs => GetCollection<Drug>(nameof(Drugs));
}
