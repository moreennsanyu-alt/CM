using System;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;

namespace ClinicManager.BO
{
    public abstract class Party : BaseObject
    {
        protected Party(Session s) : base(s) { }

        byte[] photo;
        [Size(SizeAttribute.Unlimited)]
        [ImageEditor(ListViewImageEditorCustomHeight = 40, DetailViewImageEditorFixedHeight = 160)]
        [DetailViewLayout(LayoutColumnPosition.Left, "Photo", LayoutGroupType.SimpleEditorsGroup, 0)]
        public byte[] Photo { get => photo; set => SetPropertyValue(nameof(Photo), ref photo, value); }
    }
}
