using System;
using DevExpress.Xpo;
using DevExpress.Persistent.Validation;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.BaseImpl;

namespace ClinicManager.BO;

[NonPersistent]
public abstract class EntityBase : BaseObject
{
    protected EntityBase(Session session) : base(session) { }

    DateTime createdOn;
    public DateTime CreatedOn
    {
        get => createdOn;
        set => SetPropertyValue(nameof(CreatedOn), ref createdOn, value);
    }

    public override void AfterConstruction()
    {
        base.AfterConstruction();
        CreatedOn = DateTime.Now;
    }
}
