using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Xpo;

namespace ClinicManager.BO;

[DomainComponent]
[NonPersistentDc]
public interface IParty
{
    [Delayed(true)]
    [Size(SizeAttribute.Unlimited)]
    [ImageEditor(
        ListViewImageEditorMode = ImageEditorMode.PictureEdit,
        DetailViewImageEditorMode = ImageEditorMode.PictureEdit,
        ListViewImageEditorCustomHeight = 40,
        DetailViewImageEditorFixedWidth = 160,
        DetailViewImageEditorFixedHeight = 160)]
    byte[] Photo { get; set; }
}
